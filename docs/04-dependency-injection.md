# Aufgabe 4 – Service-Klasse mit Dependency Injection

## Was ist Dependency Injection?

Bei Dependency Injection (DI) erzeugt eine Klasse ihre Abhängigkeiten nicht selbst mit `new`, sondern bekommt sie **von außen über den Konstruktor** übergeben. ASP.NET Core bringt dafür einen eingebauten **DI-Container** mit:

1. **Registrieren** in `Program.cs`: „Wenn jemand X braucht, gib ihm Y.“
2. **Anfordern** im Konstruktor: Die Klasse nennt nur, was sie braucht. Der Container liefert es.

Vorteil: Die Klasse hängt nur von einer **Schnittstelle** ab, nicht von einer konkreten Implementierung. Die Implementierung lässt sich austauschen, ohne die Klasse zu ändern.

## Unsere Umsetzung: `IPriceService`

Die Kaufkraft-Route (`GET /kaufkraft/{symbol}/{accountId}`) braucht den aktuellen Kurs eines Coins. Dafür gibt es das Interface:

```csharp
public interface IPriceService
{
    // Aktueller Preis in EUR, oder null wenn der Coin unbekannt ist
    Task<decimal?> GetPriceEurAsync(string symbol);
}
```

Es gibt zwei Implementierungen:

| Klasse | Kursquelle |
|---|---|
| `SimulatedPriceService` | feste Preise aus der `appsettings.json` mit ±2 % Zufallsschwankung |
| `CoinGeckoPriceService` | echte Kurse über die öffentliche CoinGecko-API |

Der `AccountsController` fordert nur das Interface an:

```csharp
public AccountsController(AccountDbContext db, IPriceService priceService)
```

Welche Implementierung er bekommt, entscheidet allein die Registrierung in `Program.cs`, gesteuert über die Konfiguration:

```csharp
if (builder.Configuration["Market:Provider"] == "CoinGecko")
{
    builder.Services.AddHttpClient<IPriceService, CoinGeckoPriceService>(client => { … });
}
else
{
    builder.Services.AddSingleton<IPriceService, SimulatedPriceService>();
}
```

```
appsettings.json ──► Provider ──► SimulatedPriceService ─┐
                                  oder                   ├──► IPriceService ──► AccountsController
                                  CoinGeckoPriceService ─┘       (per DI)        (Kaufkraft-Route)
```

Der Controller bleibt beim Umschalten **unverändert**. Genau das macht die Architektur austauschbar und erweiterbar: Eine weitere Kursquelle wäre nur eine neue Klasse, die `IPriceService` implementiert, plus eine Zeile Registrierung.

## Lebensdauer der Services

| Registrierung | Lebensdauer | Bei uns |
|---|---|---|
| `AddSingleton` | ein Objekt für die gesamte Laufzeit | `SimulatedPriceService` (merkt sich nichts pro Anfrage) |
| `AddScoped` | ein Objekt pro HTTP-Anfrage | `AccountDbContext` (über `AddDbContext`) |
| `AddTransient` | bei jeder Anforderung neu | `CoinGeckoPriceService` (über `AddHttpClient`) |

`AddHttpClient` registriert den Service und übergibt ihm automatisch einen fertig konfigurierten `HttpClient` (Basis-URL, User-Agent-Header). ASP.NET verwaltet die Verbindungen dabei selbst.
