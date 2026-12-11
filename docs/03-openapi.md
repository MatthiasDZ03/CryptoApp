# Aufgabe 3 – OpenAPI-Spec des AccountService

Dieses Dokument beschreibt die OpenAPI-Spec unseres implementierten Service (AccountService). Der allgemeine Vergleich von IDL, WSDL und OpenAPI steht in [03b-idl-wsdl-openapi.md](03b-idl-wsdl-openapi.md). Die vollständige, automatisch erzeugte Spec liegt in [openapi.json](openapi.json).

## 1. Wie die Spec entsteht

Wir gehen **code-first** vor: Die Spec wird nicht von Hand geschrieben, sondern von **Swashbuckle.AspNetCore** (Version 10.3.0) beim Start aus dem Code erzeugt. Swashbuckle liest die Controller, die Routen-Attribute, die DTO-Klassen und deren Validierungsattribute (`[Required]`, `[StringLength]`, `[RegularExpression]`, `[Range]`).

| Was | Wo |
|---|---|
| Spec als JSON | `http://localhost:5219/swagger/v1/swagger.json` |
| Swagger UI (Testoberfläche) | `http://localhost:5219/swagger` |
| Gespeicherte Kopie im Repo | [openapi.json](openapi.json) |

Beides ist nur im Modus `Development` aktiv (`if (app.Environment.IsDevelopment())` in `Program.cs`). Die Kopie in `docs/openapi.json` stammt vom laufenden Service (Profil `http`).

## 2. Aufbau der Spec

Die Spec ist ein JSON-Dokument nach **OpenAPI 3.0.4** mit drei Hauptteilen:

| Abschnitt | Inhalt bei uns |
|---|---|
| `info` | Titel `AccountService`, Version `1.0` |
| `paths` | 5 Pfade mit insgesamt 8 Operationen (siehe Abschnitt 3) |
| `components/schemas` | 7 Datentypen (siehe Abschnitt 4) |

Alle Operationen tragen das Tag `Accounts`, weil sie im `AccountsController` liegen. Swagger UI gruppiert danach.

## 3. Pfade und Operationen

| Methode | Pfad | Request-Body | Zweck |
|---|---|---|---|
| `GET` | `/api/v1/accounts` | – | alle Konten |
| `POST` | `/api/v1/accounts` | `CreateAccountRequest` | Konto anlegen |
| `GET` | `/api/v1/accounts/{id}` | – | ein Konto lesen |
| `PUT` | `/api/v1/accounts/{id}` | `UpdateAccountRequest` | Konto ändern |
| `DELETE` | `/api/v1/accounts/{id}` | – | Konto löschen |
| `POST` | `/api/v1/accounts/{id}/deposit` | `AmountRequest` | einzahlen |
| `POST` | `/api/v1/accounts/{id}/withdraw` | `AmountRequest` | auszahlen |
| `GET` | `/kaufkraft/{symbol}/{accountId}` | – | Kaufkraft für einen Coin |

Der letzte Pfad ist unsere Nicht-Standard-Route (Aufgabe 6). Er liegt bewusst außerhalb von `/api/v1/accounts`.

**Pfadparameter:** `id` und `accountId` sind als `string` mit `format: uuid` beschrieben. `symbol` hat zusätzlich die Einschränkung `minLength: 2`, `maxLength: 10` und `pattern: ^[A-Za-z]*$`. Das stammt aus der Routen-Einschränkung `{symbol:alpha:minlength(2):maxlength(10)}` im Code.

**Ausschnitt** (gekürzt aus `openapi.json`, `GET /api/v1/accounts/{id}`):

```json
"/api/v1/accounts/{id}": {
  "get": {
    "tags": ["Accounts"],
    "parameters": [
      { "name": "id", "in": "path", "required": true,
        "schema": { "type": "string", "format": "uuid" } }
    ],
    "responses": {
      "200": {
        "description": "OK",
        "content": {
          "application/json": {
            "schema": { "$ref": "#/components/schemas/Account" }
          }
        }
      }
    }
  }
}
```

Die Antworten verweisen mit `$ref` auf ein Schema unter `components`. So wird `Account` einmal definiert und mehrfach verwendet.

## 4. Schemas (Datentypen)

| Schema | Verwendet für | Besonderheiten |
|---|---|---|
| `Account` | Antwort bei Lesen, Anlegen, Ändern, Ein- und Auszahlen | enthält `id`, Stammdaten, `kycStatus`, `status`, `balance`, `createdAt` |
| `CreateAccountRequest` | Body bei `POST /api/v1/accounts` | 7 Pflichtfelder mit Regeln (siehe unten) |
| `UpdateAccountRequest` | Body bei `PUT /api/v1/accounts/{id}` | ohne Geburtsdatum, Steuernummer, Staatsbürgerschaft (Identitätsdaten sind nicht änderbar) |
| `AmountRequest` | Body bei `deposit` und `withdraw` | `amount` zwischen `0.01` und `1000000` |
| `BuyingPowerResponse` | Antwort der Kaufkraft-Route | `accountId`, `symbol`, `priceEur`, `balanceEur`, `quantity` |
| `KycStatus` | Enum | `Pending`, `Verified`, `Rejected` |
| `AccountStatus` | Enum | `Active`, `Suspended`, `Closed` |

Die Enums erscheinen als Text (`type: string` mit `enum`), weil im Code der `JsonStringEnumConverter` registriert ist.

**Validierungsregeln, die in der Spec stehen** (`CreateAccountRequest`):

| Feld | Regel in der Spec |
|---|---|
| `firstName`, `lastName` | Pflicht, `maxLength: 50` |
| `email` | Pflicht, `format: email` |
| `phoneNumber` | Pflicht, `pattern: ^\+[1-9]\d{6,14}$` (E.164) |
| `birthDate` | Pflicht, `format: date` |
| `taxNumber` | Pflicht, `pattern: ^\d{9}$` (genau 9 Ziffern) |
| `citizenship` | Pflicht, `pattern: ^[A-Z]{2}$` (ISO-3166, z. B. `AT`) |

Alle Objekt-Schemas setzen `additionalProperties: false`, unbekannte Felder im Body sind also nicht Teil des Vertrags.

**Ausschnitt** (gekürzt, Schema `CreateAccountRequest`):

```json
"CreateAccountRequest": {
  "required": ["birthDate", "citizenship", "email", "firstName",
               "lastName", "phoneNumber", "taxNumber"],
  "type": "object",
  "properties": {
    "email":       { "minLength": 1, "type": "string", "format": "email" },
    "phoneNumber": { "minLength": 1, "pattern": "^\\+[1-9]\\d{6,14}$", "type": "string" },
    "taxNumber":   { "minLength": 1, "pattern": "^\\d{9}$", "type": "string" },
    "citizenship": { "minLength": 1, "pattern": "^[A-Z]{2}$", "type": "string" }
  },
  "additionalProperties": false
}
```

## 5. Wozu wir die Spec nutzen

- **Dokumentation und Test:** Swagger UI erzeugt aus der Spec eine Oberfläche, in der man jede Operation direkt ausprobieren kann.
- **Vertrag für den Client:** Unser Streamlit-Client (`CryptoClient/api.py`) ruft genau diese Pfade, Feldnamen und Enum-Werte auf. Die Spec zeigt, was die API tatsächlich anbietet.
- **Code-Generierung (möglich):** Aus `openapi.json` könnten Werkzeuge wie der OpenAPI Generator automatisch einen Client erzeugen. Wir haben `api.py` von Hand geschrieben, weil der Client klein ist.

## 6. Grenzen der erzeugten Spec

Beim Vergleich mit dem Code fallen Punkte auf, die die Spec **nicht** abbildet. Die Ursache ist, dass Swashbuckle nur aus dem Code ableitet, was dort explizit steht:

| Punkt | In der Spec | Tatsächliches Verhalten |
|---|---|---|
| Statuscodes | bei jeder Operation nur `200` | `POST` liefert `201 Created`, `DELETE` liefert `204 No Content`, dazu `400`, `401`, `404`, `409`, `422` |
| API-Key | nicht erwähnt (kein `securitySchemes`, kein `security`) | `deposit` und `withdraw` verlangen den Header `X-Api-Key`, sonst `401` |
| Fachregeln | nicht erwähnt | Mindestalter 18, eindeutige E-Mail, Konto muss `Active` sein, genug Guthaben, Löschen nur bei Guthaben `0` |
| Geldbeträge | `type: number`, `format: double` | im C#-Code ist `balance` ein `decimal` |
| Antwortformate | zusätzlich `text/plain` und `text/json` | wir nutzen nur `application/json` |

Der Grund für die fehlenden Statuscodes ist, dass im Controller keine `[ProducesResponseType]`-Attribute stehen. Eine Verbesserung wäre, diese Attribute zu ergänzen und in `AddSwaggerGen` ein Sicherheitsschema für den API-Key zu definieren. Dann würde Swagger UI auch einen „Authorize"-Knopf anbieten, und die Fehlerfälle stünden in der Spec. Die tatsächlichen Statuscodes beschreibt [02-rest.md](02-rest.md), den API-Key [08-apikey-openid.md](08-apikey-openid.md).
