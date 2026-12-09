# Aufgabe 6 – Routing im Allgemeinen

## 1. Was ist Routing?
Routing ordnet eine eingehende HTTP-Anfrage dem zuständigen Endpunkt zu. Dabei werden insbesondere URL-Pfad und HTTP-Methode berücksichtigt. Beispielsweise soll `GET /api/v1/accounts/3fa85f64-5717-4562-b3fc-2c963f66afa6` im AccountService die zuständige Methode zum Lesen eines Kontos aufrufen.

## 2. Endpoint Routing in ASP.NET Core
Eine Anfrage durchläuft die Middleware-Pipeline, also eine Reihe von Verarbeitungsschritten. Das Endpoint Routing ermittelt anhand der registrierten Routen den passenden Endpunkt. `UseRouting()` übernimmt die Routenauswahl; anschließend können weitere Middleware-Schritte folgen, bevor der Endpunkt ausgeführt wird. Bei modernen ASP.NET-Core-Anwendungen kann die Routing-Middleware automatisch eingebunden werden. `app.MapControllers()` registriert die attributbasierten Controller-Endpunkte und ist laut Projektanleitung für unseren AccountService vorgesehen.

## 3. Conventional Routing
Beim Conventional Routing wird ein gemeinsames Routenmuster zentral definiert, etwa in `Program.cs`:

```csharp
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

Das Muster bestimmt Controller und Action (zuständige Methode) anhand der URL. Diese Variante ist typisch für MVC-Webseiten (Model-View-Controller).

## 4. Attribute Routing
Beim Attribute Routing werden Pfade direkt am Controller oder an seinen Methoden angegeben. Diese Variante ist typisch für Web-APIs und für unseren AccountService vorgesehen. Beispiel passend zum API-Vertrag:

```csharp
[Route("api/v1/[controller]")]
// Am AccountsController
[HttpGet("{id:guid}")]
// An der Methode zum Lesen eines Kontos
```

Der Controller-Präfix wird mit dem Methodenpfad kombiniert. Das Ergebnis ist `GET /api/v1/accounts/{id}`. Die GUID-Einschränkung sorgt dafür, dass der Platzhalter nur passende Konto-IDs akzeptiert. Die beiden Attribute stehen im tatsächlichen Code an unterschiedlichen Stellen.

## 5. Route-Templates
Ein Route-Template ist ein Muster für einen URL-Pfad.

| Bestandteil | Beispiel | Bedeutung |
|---|---|---|
| Literal | `api` | Fester Bestandteil |
| Platzhalter | `{id}` | Veränderlicher Wert |
| Optional | `{id?}` | Wert kann fehlen |
| Standardwert | `{page=1}` | Wert 1, falls nicht angegeben |
| Token | `[controller]` | Controllername ohne Suffix Controller |
| Catch-all | `{*pfad}` | Erfasst den restlichen Pfad |

## 6. Route-Constraints
Constraints sind Bedingungen für Routenparameter. Ein nicht passender Parameter schließt die betreffende Route aus.

| Constraint | Beispiel | Passt auf |
|---|---|---|
| `int` | `{id:int}` | Ganzzahl |
| `guid` | `{id:guid}` | GUID |
| `bool` | `{aktiv:bool}` | true / false |
| `decimal` | `{preis:decimal}` | Dezimalzahl |
| `datetime` | `{datum:datetime}` | Datum/Uhrzeit |
| `alpha` | `{symbol:alpha}` | Buchstaben A–Z bzw. a–z |
| `minlength(n)` / `maxlength(n)` | `{symbol:minlength(2)}` | Mindest-/Maximallänge |
| `length(a,b)` | `{code:length(2,3)}` | Länge zwischen a und b |
| `min(n)` / `max(n)` / `range(a,b)` | `{alter:range(18,120)}` | Zahlenbereich |
| `regex(...)` | `{code:regex(^[A-Z]+$)}` | Regulärer Ausdruck |

Für unser Projekt sind laut Anleitung `guid` für Konto-IDs und `alpha` für Coin-Symbole vorgesehen. Constraints ersetzen keine fachliche Validierung: Ob ein Konto existiert oder ein Coin unterstützt wird, muss separat geprüft werden.

## 7. Reihenfolge und Vorrang
Bei gleichem Routing-Vorrang sind spezifische Muster allgemeiner gehaltenen vorzuziehen. Beispielsweise ist `/accounts/new` spezifischer als `/accounts/{id}`; ein Parameter mit Constraint ist spezifischer als einer ohne Constraint. Ein expliziter Order-Wert kann die Priorität beeinflussen. Gleichwertige passende Endpunkte können zu einer Mehrdeutigkeit führen.

## 8. Was passiert, wenn keine Route passt?
- `404 Not Found`: Kein passender Endpunkt, beispielsweise bei einem unbekannten Pfad. Auch ein nicht erfüllter Constraint kann dazu führen.
- `405 Method Not Allowed`: Der Pfad passt, aber die verwendete HTTP-Methode wird nicht unterstützt.

Ein 404 kann auch von einer korrekt ausgewählten Methode zurückgegeben werden, wenn das gesuchte Konto nicht existiert.

## 9. Minimal APIs
Minimal APIs ermöglichen die direkte Definition eines Endpunkts ohne Controller, beispielsweise `app.MapGet("/hello", () => "Hi");` in `Program.cs`.

## 10. Routing in einer Microservice-Architektur
In einer Microservice-Architektur werden fachliche Aufgaben auf eigenständige Services verteilt (Fowler und Lewis). Ein API-Gateway kann als gemeinsamer Einstiegspunkt Anfragen an den zuständigen Service weiterleiten, beispielsweise `/accounts/*` an den AccountService und `/trades/*` an den Trading Service. Das ist ein mögliches Architekturkonzept für unsere drei beschriebenen Services Account, Market Data und Trading. Ein implementiertes Gateway wird damit nicht behauptet; laut Aufgabenanleitung ist nur der AccountService implementiert.

Unsere konkreten Routen und die Nicht-Standard-Route `/kaufkraft/{symbol}/{accountId}` werden in [06-routing.md](06-routing.md) beschrieben.

## Quellen
- [Microsoft Learn – Routing in ASP.NET Core (.NET 10)](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/routing?view=aspnetcore-10.0)
- [Microsoft Learn – Routing to controller actions](https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/routing?view=aspnetcore-10.0)
- [Martin Fowler und James Lewis – Microservices](https://martinfowler.com/articles/microservices.html)
