# Aufgabe 7 – Einträge aus der appsettings.json

## Wozu?

Werte, die sich ändern können (URLs, Schlüssel, Preise, Umschalter), gehören nicht fest in den Code, sondern in die Konfiguration. So kann man das Verhalten ändern, ohne neu zu programmieren.

## Unsere Einträge

```json
"Market": {
  "Provider": "Simulated",
  "CoinGeckoBaseUrl": "https://api.coingecko.com/api/v3/",
  "CoinGeckoIds": { "BTC": "bitcoin", "ETH": "ethereum", "SOL": "solana" },
  "SimulatedPricesEur": { "BTC": 95000, "ETH": 3200, "SOL": 150 }
},
"ApiKey": {
  "HeaderName": "X-Api-Key",
  "Key": "campus02-dev-key"
}
```

| Eintrag | Verwendung |
|---|---|
| `Market:Provider` | wählt die Kursquelle: `Simulated` oder `CoinGecko` (siehe [04-dependency-injection.md](04-dependency-injection.md)) |
| `Market:CoinGeckoBaseUrl` | Basis-URL der CoinGecko-API |
| `Market:CoinGeckoIds` | übersetzt unsere Symbole (`BTC`) in CoinGecko-IDs (`bitcoin`) |
| `Market:SimulatedPricesEur` | Basispreise für die Simulation; zugleich die Liste der unterstützten Coins |
| `ApiKey:HeaderName`, `ApiKey:Key` | Name des Headers und gültiger Schlüssel für die abgesicherten Methoden (siehe [08-apikey-openid.md](08-apikey-openid.md)) |

## Wie der Code die Werte liest

**1. Einzelner Wert direkt** – mit `:` für verschachtelte Einträge:

```csharp
builder.Configuration["Market:Provider"]
```

**2. Ganze Sektion als Klasse (Options-Pattern)** – jede Sektion wird auf eine Klasse abgebildet, deren Property-Namen den JSON-Schlüsseln entsprechen:

```csharp
public class MarketSettings
{
    public string Provider { get; set; } = "Simulated";
    public string CoinGeckoBaseUrl { get; set; } = "";
    public Dictionary<string, string> CoinGeckoIds { get; set; } = new();
    public Dictionary<string, decimal> SimulatedPricesEur { get; set; } = new();
}
```

Registriert in `Program.cs`:

```csharp
builder.Services.Configure<MarketSettings>(builder.Configuration.GetSection("Market"));
builder.Services.Configure<ApiKeySettings>(builder.Configuration.GetSection("ApiKey"));
```

Danach kann jede Klasse die Werte per Dependency Injection anfordern, z. B. `SimulatedPriceService` über `IOptions<MarketSettings>`.

## Konfigurationsquellen

ASP.NET Core liest mehrere Quellen; spätere überschreiben frühere:

`appsettings.json` → `appsettings.Development.json` → User Secrets (nur Development) → Umgebungsvariablen → Kommandozeile

Beispiel: Mit der Umgebungsvariable `Market__Provider=CoinGecko` (doppelter Unterstrich statt `:`) schaltet man auf einem Server auf echte Kurse um, ohne eine Datei zu ändern. Der Wert wird beim Start gelesen, nach einer Änderung ist also ein Neustart nötig.

**Hinweis:** Der API-Key steht bei uns zur Vereinfachung in der `appsettings.json` und damit im Repository. In einem echten System gehören Geheimnisse nicht ins Repository, sondern lokal in die User Secrets (`dotnet user-secrets`) und auf dem Server in Umgebungsvariablen.
