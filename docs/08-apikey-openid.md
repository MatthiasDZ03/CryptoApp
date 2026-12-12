# Aufgabe 8 – Absicherung mit API-Key

Den Vergleich API-Key vs. OpenID beschreibt [08b-apikey-openid.md](08b-apikey-openid.md). Dieses Dokument zeigt unsere Umsetzung.

## Was ist abgesichert?

| Methode | Route |
|---|---|
| Einzahlen | `POST /api/v1/accounts/{id}/deposit` |
| Auszahlen | `POST /api/v1/accounts/{id}/withdraw` |

Nur diese beiden Methoden bewegen Geld. Lesen, Anlegen, Ändern, Löschen und die Kaufkraft-Abfrage bleiben ohne Key erreichbar.

## Aufruf

Der Client schickt den Key in jedem Request im Header mit:

```
POST /api/v1/accounts/11111111-1111-1111-1111-111111111111/deposit
X-Api-Key: campus02-dev-key
Content-Type: application/json

{ "amount": 100 }
```

Header-Name und gültiger Key stehen in der `appsettings.json` (Sektion `ApiKey`, siehe [07-appsettings.md](07-appsettings.md)).

## Umsetzung: Action Filter als Attribut

Die Prüfung steckt in einer eigenen Klasse `ApiKeyAttribute`. Sie ist gleichzeitig ein **Attribut** (kann mit `[ApiKey]` über eine Methode geschrieben werden) und ein **Action Filter** (ASP.NET führt sie vor der Methode aus):

```csharp
public class ApiKeyAttribute : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var settings = context.HttpContext.RequestServices
            .GetRequiredService<IOptions<ApiKeySettings>>().Value;

        var headerFound = context.HttpContext.Request.Headers
            .TryGetValue(settings.HeaderName, out var providedKey);

        if (!headerFound || providedKey != settings.Key)
        {
            context.Result = new UnauthorizedResult();   // 401, Methode läuft nicht
            return;
        }

        await next();                                     // Key ok, Methode läuft
    }
}
```

Verwendung im Controller:

```csharp
[HttpPost("{id:guid}/deposit")]
[ApiKey]
public async Task<ActionResult<Account>> Deposit(Guid id, AmountRequest request)
```

```
Request ──► Routing ──► [ApiKey]-Filter ──┬── Key fehlt/falsch ──► 401 Unauthorized
                                          └── Key ok ──► Deposit / Withdraw
```

## Ergebnis

| Aufruf | Antwort |
|---|---|
| ohne Header `X-Api-Key` | `401 Unauthorized` |
| mit falschem Key | `401 Unauthorized` |
| mit richtigem Key | `200 OK` mit dem aktualisierten Konto |

**Warum 401 und nicht 403?** `401 Unauthorized` bedeutet „nicht ausgewiesen“ (kein oder falscher Key). `403 Forbidden` würde bedeuten „bekannt, aber keine Berechtigung“.

**Hinweis:** Swagger UI schickt den Header nicht mit. Die abgesicherten Methoden testet man daher mit `curl` oder über unseren Client, der den Key automatisch mitsendet.
