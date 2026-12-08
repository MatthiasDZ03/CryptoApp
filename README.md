# CryptoApp

Projektarbeit **Web Services** (CAMPUS 02, WS 2026/27): eine Microservice-Architektur für eine Krypto-Brokerage-Plattform, entwickelt mit ASP.NET Core.

## Services

| Service | Verantwortung | Status |
|---|---|---|
| **Account Service** | Kundenkonten, Guthaben (EUR), Kaufkraft | implementiert |
| **Market Data Service** | Krypto-Kurse (lesend) | beschrieben |
| **Trading Service** | Kauf/Verkauf, Depot | beschrieben |

Bounded Contexts, Context Map und Datenmodelle: [`docs/01-services-ddd.md`](docs/01-services-ddd.md)

## Projektstruktur

```
CryptoProjekt/
├── CryptoApp.slnx      Solution
├── AccountService/     ASP.NET Core Web API
├── CryptoClient/       Client (Python + Streamlit)
└── docs/               Ausarbeitungen zu den Aufgaben
```

## Voraussetzungen

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- Python ≥ 3.11 und [uv](https://docs.astral.sh/uv/) (für den Client)

## Starten

**API** (Terminal 1):

```bash
cd AccountService
dotnet run --launch-profile http
```

Swagger UI: <http://localhost:5219/swagger>. Beim Start werden drei Testkonten angelegt (z. B. `11111111-1111-1111-1111-111111111111`).

**Client** (Terminal 2):

```bash
cd CryptoClient
uv venv --python 3.12
uv pip install -r requirements.txt
uv run streamlit run app.py
```

Client: <http://localhost:8501>

**Hinweise:**
- Ein- und Auszahlungen brauchen den Header `X-Api-Key: campus02-dev-key`.
- Kursquelle in `AccountService/appsettings.json` unter `Market:Provider`: `Simulated` (Standard) oder `CoinGecko` (echte Kurse).

## Dokumentation

| Aufgabe | Datei |
|---|---|
| 1 – Services, DDD | [01-services-ddd.md](docs/01-services-ddd.md) |
| 2 – CRUD & REST | [02-rest.md](docs/02-rest.md) |
| 3 – OpenAPI, IDL, WSDL | [03-openapi.md](docs/03-openapi.md), [03b-idl-wsdl-openapi.md](docs/03b-idl-wsdl-openapi.md), [openapi.json](docs/openapi.json) |
| 4 – Dependency Injection | [04-dependency-injection.md](docs/04-dependency-injection.md) |
| 5 – Client | [`CryptoClient/`](CryptoClient/) |
| 6 – Routing | [06-routing.md](docs/06-routing.md), [06b-routing-allgemein.md](docs/06b-routing-allgemein.md) |
| 7 – appsettings.json | [07-appsettings.md](docs/07-appsettings.md) |
| 8 – API-Key & OpenID | [08-apikey-openid.md](docs/08-apikey-openid.md), [08b-apikey-openid.md](docs/08b-apikey-openid.md) |
| 9 – Team & Aufwand | [09-team-aufwand.md](docs/09-team-aufwand.md), [Präsentation](docs/praesentation.pdf) |

## Team

| Name | Aufgabenbereich |
|---|---|
| Mo | API-Kern: Controller, CRUD, Validierung, Routing |
| Matthias | Infrastruktur: Dependency Injection, appsettings, API-Key |
| Jaasim | DDD, Client (Streamlit), OpenAPI |
| Love | Theorie (IDL/WSDL/OpenAPI, Routing, API-Key vs. OpenID), Präsentation, Aufwand |
