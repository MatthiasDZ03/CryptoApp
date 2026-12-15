# Aufgabe 9 – Team und Aufwand

## Aufgabenbereiche

| Name | Aufgabenbereich | Aufgaben | Ergebnisse im Repo |
|---|---|---|---|
| Moritz Klamminger | API-Kern: Datenmodell, DTOs mit Validierung, Datenbank (EF Core InMemory), Controller mit CRUD, Ein- und Auszahlung, Kaufkraft-Route, Seed-Daten | 2, 6 | `Models/`, `Dtos/`, `Data/`, `Controller/AccountsController.cs`, `docs/02-rest.md`, `docs/06-routing.md` |
| Matthias Draxler-Zenz | Infrastruktur: Projektaufsetzung, Price Service per Dependency Injection (Simulation und CoinGecko), appsettings.json, API-Key-Absicherung; Zusammenführen der Teile, Anbindung des Clients an die API, README | 4, 7, 8 | `Services/`, `Settings/`, `Auth/`, `appsettings.json`, `Program.cs` (Infrastruktur), `docs/04-dependency-injection.md`, `docs/07-appsettings.md`, `docs/08-apikey-openid.md` |
| Mohamed Mohideen Packeer Jaasim | Domain Driven Design (3 Services, Context Map), Client-Applikation (Python, Streamlit), Beschreibung der OpenAPI-Spec | 1, 3, 5 | `docs/01-services-ddd.md`, `CryptoClient/`, `docs/03-openapi.md`, `docs/openapi.json` |
| Sidhu Lovepreet | Theorie: IDL/WSDL/OpenAPI, Routing im Allgemeinen, API-Key im Vergleich zu OpenID; Aufwandsübersicht | 3, 6, 8, 9 | `docs/03b-idl-wsdl-openapi.md`, `docs/06b-routing-allgemein.md`, `docs/08b-apikey-openid.md`, `docs/09-team-aufwand.md` |

## Aufwand pro Person

Jedes Teammitglied trägt seine Zeiten selbst ein. Die Angaben sind grob geschätzt.

### Moritz Klamminger

| Datum | Tätigkeit | Aufgabe | Stunden |
|---|---|---|---|
| 14.10.2026 | Angabe gelesen, Datenmodell Account, AccountDbContext (EF Core InMemory), Request-Klassen mit Validierung | 2 | 3,5 |
|15.10.2026 | AccountsController: CRUD, Mindestalter 18, E-Mail eindeutig, Löschen nur bei Guthaben 0, in Swagger getestet | 2 | 2,5 |
| 29.11.2026| Einzahlen und Auszahlen (Statuscodes 404 und 422), Zusammenspiel mit dem API-Key von Matthias | 2 | 1 |
| 7.12.2026| Kaufkraft-Route: Constraints, Anbindung an IPriceService, BuyingPowerResponse, Branch und Test | 6 | 2 |
| 9.12.2026 | Seed-Daten (3 Testkonten), alle Routen in Swagger getestet, Trade-Route ausprobiert und wieder entfernt (gehört zum Trading Service), Branches aufgeräumt | 2, 6 | 1,5 |
| 11.12.2026 |docs/02-rest.md und docs/06-routing.md |2, 6 | 2 |
| **Summe** | | | 12,5 |

### Matthias Draxler-Zenz

| Datum | Tätigkeit | Aufgabe | Stunden |
|---|---|---|---|
| 14.10.2026 | Projektplanung und Aufteilung, Projekt und Repo aufgesetzt, appsettings und Settings-Klassen, Price Service mit Simulation | 4, 7 | 4 |
| 05.12.2026 | CoinGecko-Anbindung, Umschalten per appsettings, API-Key-Attribut, Ein- und Auszahlung abgesichert, getestet | 4, 7, 8 | 3 |
| 08.12.2026 | Kaufkraft-Route und Client zusammengeführt, Client auf echte API umgestellt, Seed-Daten korrigiert, README | 5, 6 | 2,5 |
| 11.12.2026 | Dokumentation (DI, appsettings, API-Key), Doku überarbeitet, Einarbeitung für die Präsentation | 4, 7, 8 | 4 |
| 12.12.2026 | Pull Requests geprüft und zusammengeführt, Abgleich mit der Angabe | 9 | 1 |
| **Summe** | | | **14,5** |

### Mohamed Mohideen Packeer Jaasim

| Datum | Tätigkeit | Aufgabe | Stunden |
|---|---|---|---|
| 14.10.2026 | Angabe lesen, DDD-Konzept (3 Services, Context Map, Datenmodell, Validierung), in docs/ ablegen | 1 | 1,5 |
| 14.10.2026 | Streamlit-Client: Projekt-Setup, API-Modul mit Mock, 4 Seiten, Test | 5 | 2,5 |
| 11.12.2026 | OpenAPI-Spec erzeugen, 03-openapi.md schreiben, PR | 3 | 1,5 |
| 11.12.2026 | Team-Call, Abstimmung der kleinen Aufgaben | 9 | 0,5 |
| 14.12.2026 | Präsentation: Folie 4 und Demo-Probe | 9 | 1 |
| **Summe** | | | **7** |

### Sidhu Lovepreet

| Datum | Tätigkeit | Aufgabe | Stunden |
|---|---|---|---:|
| 06.12.2026 | Einarbeitung in die Projektaufgaben | – | 1,0 |
| 07.12.2026 | Recherche und Vergleich von IDL, WSDL und OpenAPI | 3 | 2,0 |
| 08.12.2026 | Theoretische Ausarbeitung zu Routing | 6 | 1,0 |
| 09.12.2026 | Recherche zu API-Key und OpenID Connect | 8 | 1,0 |
| 09.12.2026 | Dokumentation und GitHub-Commits | – | 1,0 |
| 14.12.2026 | Erstellung der Präsentation und Diagramme | 9 | 3,0 |
| 15.12.2026 | Zusammenführung und Überarbeitung der Gesamtpräsentation | 9 | 1,0 |
| **Summe** | | | **10** |

## Gesamt

| Name | Stunden |
|---|---|
| Moritz Klamminger | 12,5 |
| Matthias Draxler-Zenz | 14,5 |
| Mohamed Mohideen Packeer Jaasim | 7 |
| Sidhu Lovepreet | 10|
| **Gesamt** | **44** |
