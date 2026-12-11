# REST-Prinzipien am AccountService

Dieses Dokument zeigt, wie die REST-Prinzipien in unserer API umgesetzt sind. Die
Routen selbst stehen in [06-routing.md](06-routing.md).

## 1. Ressourcen und URIs

Die zentrale Ressource ist das Konto (`Account`). Jedes Konto hat eine eindeutige URI:

`/api/v1/accounts/{id}`

- Die URIs bestehen aus **Nomen im Plural** (`accounts`), nicht aus Verben.
- Die **Version** steht im Pfad (`v1`). Spätere Änderungen können als `v2` erscheinen,
  ohne bestehende Clients zu brechen.
- Als Id verwenden wir eine **GUID**. Sie ist nicht erratbar und lässt sich ohne
  zentrale Zählung vergeben.

## 2. Einheitliche Schnittstelle: HTTP-Methoden

| Methode | Route | Bedeutung | Sicher | Idempotent |
|---|---|---|---|---|
| GET | /api/v1/accounts | alle Konten lesen | ja | ja |
| GET | /api/v1/accounts/{id} | ein Konto lesen | ja | ja |
| POST | /api/v1/accounts | Konto anlegen | nein | nein |
| PUT | /api/v1/accounts/{id} | Konto ändern | nein | ja |
| DELETE | /api/v1/accounts/{id} | Konto löschen | nein | ja |
| POST | /api/v1/accounts/{id}/deposit | einzahlen | nein | nein |
| POST | /api/v1/accounts/{id}/withdraw | auszahlen | nein | nein |
| GET | /kaufkraft/{symbol}/{accountId} | Kaufkraft berechnen | ja | ja |

- **Sicher** heißt: Die Methode verändert keine Daten. GET tut das nie.
- **Idempotent** heißt: Mehrfaches Ausführen ergibt denselben Endzustand. Bei DELETE
  antwortet der zweite Aufruf zwar mit 404, das Konto ist aber in beiden Fällen weg.
- **POST** ist nicht idempotent: Zwei Einzahlungen erhöhen das Guthaben zweimal.

## 3. Statuscodes

| Code | Verwendung bei uns |
|---|---|
| 200 OK | Lesen, Ändern (PUT liefert das geänderte Konto), Einzahlen, Auszahlen, Kaufkraft |
| 201 Created | Konto angelegt, mit `Location`-Header auf das neue Konto |
| 204 No Content | Konto gelöscht |
| 400 Bad Request | Ungültige Eingabe, z. B. Pflichtfeld fehlt oder Kunde unter 18 |
| 401 Unauthorized | API-Key fehlt oder ist falsch (Einzahlen, Auszahlen) |
| 404 Not Found | Konto nicht gefunden, unbekannter Coin oder keine passende Route |
| 409 Conflict | E-Mail schon vergeben, oder Löschen eines Kontos mit Guthaben |
| 422 Unprocessable Entity | Konto nicht aktiv oder zu wenig Guthaben |

Bei 422 ist die Eingabe formal gültig, aber der Zustand der Ressource erlaubt die Aktion nicht.
Das ist der Unterschied zwischen **400** (Anfrage fehlerhaft) und **422** (Anfrage
verständlich, fachlich abgelehnt).

## 4. Einheitliches Fehlerformat

Fehler kommen als `ProblemDetails`-JSON (RFC 9457) mit den Feldern `type`, `title`,
`status`, `detail` und `traceId`. Clients müssen so nur ein Fehlerformat verstehen.

## 5. Zustandslosigkeit (stateless)

Der Server speichert keine Sitzung. Jede Anfrage enthält alles, was er braucht, zum
Beispiel den **API-Key im Header** bei geschützten Routen. Dadurch kann jede Anfrage von
jeder Instanz bearbeitet werden, und der Service lässt sich leicht skalieren.

## 6. Repräsentation

- Daten werden als **JSON** ausgetauscht (`application/json`).
- Enums wie `Status` und `KycStatus` erscheinen als **Text** (z. B. `Active`) und nicht als
  Zahl. Das macht die Antworten lesbar und unabhängig von der Reihenfolge im Code.
- Die Datenbank-Entität wird derzeit direkt ausgeliefert. Für das Projekt reicht das,
  in einem größeren System würde man eigene Antwort-DTOs verwenden.

## 7. Client-Server-Trennung und Schichten

Client (Streamlit-App) und Service sind getrennt und sprechen nur über die HTTP-Schnittstelle.
Der Client kennt weder die Datenbank noch die Implementierung. Der Kurs kommt über eine
Schnittstelle (`IPriceService`) von einer simulierten oder externen Quelle, ohne dass
der Client davon etwas merkt (Layered System).

## 8. Cache-Fähigkeit

GET-Antworten sind grundsätzlich cache-fähig, weil GET sicher und idempotent ist. Wir
setzen aktuell keine Cache-Header. Die Kaufkraft hängt vom Kurs ab und ändert sich
laufend, sie sollte also höchstens kurz gecacht werden.

## 9. Bewusste Abweichungen

- **Aktionen statt reinem CRUD:** `deposit` und `withdraw` sind Vorgänge auf einem Konto
  und passen nicht in das reine CRUD-Schema. Wir modellieren sie als POST auf eine
  Unterressource. Das ist eine gängige Lösung, sie ist aber kein reines REST.
- **Kaufkraft-Route außerhalb von `/api/v1/accounts`:** Sie ist eine berechnete Auskunft
  über zwei Quellen (Konto und Kurs) und keine Ressource im engeren Sinn.
- **Reifegrad:** Nach dem Richardson-Modell erreichen wir **Stufe 2** (Ressourcen und
  HTTP-Verben mit passenden Statuscodes). **HATEOAS** (Stufe 3) ist nur ansatzweise
  über den `Location`-Header beim Anlegen umgesetzt. Die Antworten enthalten keine
  weiteren Links.