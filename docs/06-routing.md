# Routing im AccountService

Den allgemeinen Teil (Was ist Routing, Conventional vs. Attribute Routing,
Route-Templates, Constraints, 404/405) beschreibt Love in
[06b-routing-allgemein.md](06b-routing-allgemein.md). Dieses Dokument enthält nur
die Routen unseres Services.

## 5. Unsere Routing-Tabelle

Wir nutzen **Attribute Routing**: Der `AccountsController` trägt
`[Route("api/v1/accounts")]`, die einzelnen Methoden ergänzen ihr Template
(z. B. `[HttpGet("{id:guid}")]`). Der Constraint `:guid` lässt nur gültige GUIDs
als Id zu. Alles andere findet keine Route (404).

Routen mit 🔑 verlangen den API-Key im Header.

| Methode | Route | Aktion | Erfolg | Fehler |
|---|---|---|---|---|
| GET | /api/v1/accounts | alle Konten | 200 | - |
| GET | /api/v1/accounts/{id:guid} | ein Konto | 200 | 404 |
| POST | /api/v1/accounts | Konto anlegen | 201 | 400, 409 |
| PUT | /api/v1/accounts/{id:guid} | Konto ändern | 200 | 400, 404, 409 |
| DELETE | /api/v1/accounts/{id:guid} | Konto löschen | 204 | 404, 409 |
| POST 🔑 | /api/v1/accounts/{id:guid}/deposit | einzahlen | 200 | 400, 401, 404, 422 |
| POST 🔑 | /api/v1/accounts/{id:guid}/withdraw | auszahlen | 200 | 400, 401, 404, 422 |
| GET | /kaufkraft/{symbol}/{accountId:guid} | Kaufkraft berechnen | 200 | 404 |

Bedeutung der Statuscodes:

- **400**: ungültige Eingabe (Validierung, z. B. Kunde unter 18)
- **401**: API-Key fehlt oder ist falsch
- **404**: Konto nicht gefunden bzw. keine passende Route
- **409**: E-Mail bereits vergeben, oder Löschen eines Kontos mit Guthaben
- **422**: Konto nicht aktiv oder zu wenig Guthaben

## 6. Nicht-Standard-Route: Kaufkraft

`GET /kaufkraft/{symbol}/{accountId}`

**Idee:** Die Route beantwortet die Frage *"Wie viel von einem Coin kann sich dieses
Konto mit seinem Guthaben aktuell leisten?"*

**Parameter**

| Teil | Constraint | Bedeutung |
|---|---|---|
| `{symbol}` | `alpha`, `minlength(2)`, `maxlength(10)` | Coin-Symbol, z. B. `BTC` (Groß-/Kleinschreibung egal) |
| `{accountId}` | `guid` | Id des Kontos |

**Ablauf**

1. Konto über `accountId` laden. Gibt es keins, antwortet die Route mit 404.
2. Symbol in Großbuchstaben umwandeln.
3. Aktuellen Kurs in Euro über den `IPriceService` holen (Simulation oder CoinGecko,
   umschaltbar in der `appsettings.json`). Ist der Coin unbekannt, antwortet die
   Route mit 404 und einer Fehlerbeschreibung.
4. Kaufkraft berechnen: `Quantity = Guthaben ÷ Kurs`, gerundet auf 8 Nachkommastellen.

**Beispiel-Antwort (200 OK)**

```json
{
  "accountId": "11111111-1111-1111-1111-111111111111",
  "symbol": "BTC",
  "priceEur": 60000,
  "balanceEur": 10000,
  "quantity": 0.16666667
}
```

**Fehlerfälle**

| Situation | Antwort |
|---|---|
| Konto existiert nicht | 404 |
| Coin dem Preisservice unbekannt | 404 mit `detail` ("Coin '…' ist unbekannt.") |
| Symbol mit Ziffern oder nicht 2 bis 10 Zeichen lang, oder `accountId` keine GUID | 404 (keine Route passt, siehe Constraints) |

**Warum eine Nicht-Standard-Route?**

- Sie ist keine CRUD-Operation auf einer Ressource, sondern eine **berechnete
  Auskunft**, die zwei Quellen verbindet: das Konto und den Marktpreis.
- Sie liegt bewusst **außerhalb** des Pfads `/api/v1/accounts`. Im Code steht dafür
  `~/` am Anfang des Templates, das die Controller-Route überschreibt.
- Sie verwendet GET, weil sie nichts verändert (safe und idempotent). Deshalb braucht
  sie auch keinen API-Key.
- Den Kontostatus prüft sie nicht, denn sie gibt nur Auskunft und bucht nichts. Auch
  ein gesperrtes Konto bekommt also eine Antwort.