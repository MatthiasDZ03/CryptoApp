# Aufgabe 8 – API-Key im Vergleich zu OpenID

## 1. Authentifizierung und Autorisierung
Authentifizierung beantwortet die Frage „Wer bist du?“ und prüft die Identität. Autorisierung beantwortet die Frage „Was darfst du?“ und prüft die Berechtigung für eine bestimmte Aktion. Eine erfolgreiche Anmeldung bedeutet daher nicht automatisch, dass alle Funktionen genutzt werden dürfen.

## 2. API-Key
Ein API-Key ist ein geheimer Schlüssel, den ein Client bei geschützten Anfragen an eine API mitsendet. Der Server prüft den Schlüssel und entscheidet, ob der Zugriff erlaubt ist. In unserem API-Vertrag wird dafür der Header `X-Api-Key` verwendet. Geschützt sind die Ein- und Auszahlungsrouten `POST /api/v1/accounts/{id}/deposit` und `POST /api/v1/accounts/{id}/withdraw`. Bei fehlendem oder ungültigem Schlüssel ist HTTP 401 vorgesehen.

**Vorteile:** Einfache Umsetzung, geringer Verwaltungsaufwand bei wenigen Clients und unkomplizierte Kommunikation zwischen Anwendungen.

**Nachteile:** Ein geteilter Schlüssel weist keinen einzelnen Benutzer nach. Wer ihn besitzt, kann ihn verwenden. Ohne zusätzliche Verwaltung hat er keine automatische Ablaufzeit und keine feingranularen Rechte. Bei einem kompromittierten gemeinsamen Schlüssel müssen alle betroffenen Clients einen neuen Schlüssel erhalten. Individuelle Keys können dagegen einzeln widerrufen und mit Berechtigungen versehen werden. In produktiven Anwendungen ist HTTPS notwendig; die lokale HTTP-URL unseres Projekts dient nur der Entwicklung.

## 3. OAuth 2.0
OAuth 2.0 ist ein Rahmenwerk für delegierte Autorisierung. Ein Client erhält ein Access Token (Zugriffstoken), um auf erlaubte Ressourcen zuzugreifen, ohne das Benutzerpasswort an die API weitergeben zu müssen. Tokens haben typischerweise eine begrenzte Gültigkeit.

Die vier Rollen sind Resource Owner (z. B. Benutzer), Client (Anwendung), Authorization Server (stellt Tokens aus) und Resource Server (geschützte API).

- **Authorization Code mit PKCE:** Ein Autorisierungscode wird gegen Tokens getauscht. PKCE (Proof Key for Code Exchange) bindet den Code an den anfragenden Client und schützt vor Missbrauch abgefangener Codes. Der Ablauf eignet sich zusammen mit OpenID Connect für Benutzeranmeldungen.
- **Client Credentials:** Eine Anwendung authentifiziert sich selbst beim Authorization Server und erhält ein Access Token für Server-zu-Server-Kommunikation, ohne Benutzeranmeldung.

## 4. OpenID Connect (OIDC)
Mit OpenID ist hier OpenID Connect gemeint, nicht das ältere OpenID-2.0-Protokoll. OIDC ergänzt OAuth 2.0 um eine standardisierte Benutzerauthentifizierung. Ein Identity Provider (Identitätsanbieter), etwa Google, Microsoft Entra ID oder Keycloak, führt die Anmeldung durch. Ein bekanntes Beispiel ist „Mit Google anmelden“.

Der Client erhält ein ID-Token, typischerweise ein signiertes JWT (JSON Web Token). Es enthält Claims, also Aussagen über die Anmeldung und Identität, beispielsweise Benutzerkennung (`sub`), Aussteller (`iss`), Empfänger (`aud`) und Ablaufzeit (`exp`). Name und E-Mail können zusätzlich übermittelt werden, sofern verfügbar und freigegeben. Der Client prüft unter anderem Signatur, Aussteller, Empfänger und Gültigkeit des Tokens. Für den API-Zugriff wird das Access Token verwendet, nicht das ID-Token.

### Vereinfachter Anmeldeablauf

```text
Benutzer → App → Identity Provider (Login)
                      │ Benutzer meldet sich an
App ← Autorisierungscode ─────┘
App ↔ Token-Endpunkt (Code + PKCE gegen Tokens)
App → API (Authorization: Bearer <Access Token>)
```

Der Client verwendet das ID-Token zur Feststellung der Benutzeridentität. Die API prüft das Access Token und die für die Aktion benötigten Berechtigungen.

## 5. Vergleich
| Merkmal | API-Key | OpenID Connect (mit OAuth 2.0) |
|---|---|---|
| Zweck | Zugriff eines Clients absichern | Benutzer authentifizieren; API-Zugriff über OAuth |
| Identität | Client bzw. Schlüsselinhaber | Angemeldeter Benutzer |
| Übermittelte Daten | Geheimer Schlüssel, z. B. im Header | ID-Token an Client, Access Token an API |
| Ablauf | Nur falls vorgesehen | Tokens zeitlich begrenzt |
| Widerruf | Key deaktivieren oder ersetzen | Zentral verwaltbar; bereits ausgegebene Tokens können bis zum Ablauf gültig bleiben |
| Rechte | Je nach Key-Verwaltung; bei gemeinsamem Key grob | API-Rechte über Scopes und passende Claims/Regeln |
| Aufwand | Gering | Höher, Identity Provider nötig |
| Typischer Einsatz | Einfache Client-/Service-Zugriffe | Benutzeranmeldung in Web- und Mobile-Apps |

Scopes beschreiben den Umfang eines erlaubten Zugriffs. Claims liefern Angaben, die bei Berechtigungsprüfungen berücksichtigt werden können. Die API muss diese Rechte selbst durchsetzen.

## 6. Bezug zu unserer Crypto-Brokerage-Plattform
Für einen späteren Kunden-Login wäre OpenID Connect sinnvoll, da einzelne Kunden identifiziert werden müssen und der Identity Provider beispielsweise eine Zwei-Faktor-Anmeldung unterstützen kann. Für die interne Kommunikation, etwa vom geplanten Trading Service zum AccountService, kämen API-Keys oder OAuth Client Credentials infrage.

Im Rahmen der Lehrveranstaltung genügt der API-Key als Demonstration der geforderten Absicherung. Er ersetzt keine individuelle Benutzerverwaltung oder vollständige Sicherheitsarchitektur einer produktiven Brokerage-Plattform. Die konkrete Umsetzung beschreibt Matthias in [08-apikey-openid.md](08-apikey-openid.md).

## Quellen
- [OWASP – REST Security Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/REST_Security_Cheat_Sheet.html)
- [RFC 6749 – OAuth 2.0 Authorization Framework](https://www.rfc-editor.org/rfc/rfc6749)
- [RFC 9700 – Best Current Practice for OAuth 2.0 Security](https://www.rfc-editor.org/rfc/rfc9700.html)
- [OpenID Foundation – OpenID Connect Core 1.0](https://openid.net/specs/openid-connect-core-1_0.html)
