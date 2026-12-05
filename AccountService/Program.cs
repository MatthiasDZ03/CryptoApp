using System.Text.Json.Serialization;
using AccountService.Settings;
using AccountService.Services;
using AccountService.Models;

using AccountService.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- API-Kern (Mo) ----------
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AccountDbContext>(options =>
    options.UseInMemoryDatabase("AccountDb"));

// -------- Infrastruktur (Matthias) ----------
builder.Services.Configure<MarketSettings>(builder.Configuration.GetSection("Market"));
builder.Services.Configure<ApiKeySettings>(builder.Configuration.GetSection("ApiKey"));

if (builder.Configuration["Market:Provider"] == "CoinGecko")
{
    builder.Services.AddHttpClient<IPriceService, CoinGeckoPriceService>(client =>
    {
        client.BaseAddress = new Uri(builder.Configuration["Market:CoinGeckoBaseUrl"]!);
        client.DefaultRequestHeaders.UserAgent.ParseAdd("CryptoApp/1.0");
    });
}
else
{
    builder.Services.AddSingleton<IPriceService, SimulatedPriceService>();
}



var app = builder.Build();

// ---------- Seed-Daten (Mo, nur Entwicklung) ----------
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AccountDbContext>();

    db.Accounts.AddRange(
        // 1) Normales Konto mit Guthaben: für Trades, Deposit, Withdraw
        new Account
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            FirstName = "Manuell",
            LastName = "Eintragen",
            Email = "anna@example.com",
            PhoneNumber = "+43 660 1111111",
            BirthDate = new DateOnly(1995, 5, 17),
            TaxNumber = "AT-100001",
            Citizenship = "AT",
            KycStatus = KycStatus.Verified,
            Status = AccountStatus.Active,
            Balance = 10000m
        },
        // 2) Aktives Konto mit Guthaben 0: darf gelöscht werden
        new Account
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            FirstName = "Ben",
            LastName = "Beispiel",
            Email = "ben@example.com",
            PhoneNumber = "+43 660 2222222",
            BirthDate = new DateOnly(1990, 1, 3),
            TaxNumber = "AT-100002",
            Citizenship = "AT",
            KycStatus = KycStatus.Pending,
            Status = AccountStatus.Active,
            Balance = 0m
        },
        // 3) Gesperrtes Konto: für die 422-Fälle (nicht aktiv)
        new Account
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            FirstName = "Clara",
            LastName = "Gesperrt",
            Email = "clara@example.com",
            PhoneNumber = "+43 660 3333333",
            BirthDate = new DateOnly(1988, 9, 30),
            TaxNumber = "AT-100003",
            Citizenship = "DE",
            KycStatus = KycStatus.Rejected,
            Status = AccountStatus.Suspended,
            Balance = 500m
        });

    db.SaveChanges();
}
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();