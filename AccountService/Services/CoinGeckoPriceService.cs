using AccountService.Settings;
using Microsoft.Extensions.Options;

namespace AccountService.Services;

public class CoinGeckoPriceService : IPriceService
{
    private readonly HttpClient _http;
    private readonly MarketSettings _settings;

    public CoinGeckoPriceService(HttpClient http, IOptions<MarketSettings> options)
    {
        _http = http;
        _settings = options.Value;
    }

    public async Task<decimal?> GetPriceEurAsync(string symbol)
    {
        if (!_settings.CoinGeckoIds.TryGetValue(symbol.ToUpperInvariant(), out var coinId))
        {
            return null;
        }

        // Antwort sieht so aus: { "bitcoin": { "eur": 95123.45 } }
        var response = await _http.GetFromJsonAsync<Dictionary<string, Dictionary<string, decimal>>>($"simple/price?ids={coinId}&vs_currencies=eur");

        if (response != null
            && response.TryGetValue(coinId, out var prices)
            && prices.TryGetValue("eur", out var price))
        {
            return price;
        }

        return null;
    }
}