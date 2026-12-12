# Rechnungsarchiv-API

Kleine REST-API für ein Rechnungsarchiv: Kunden und Rechnungen anlegen, offene Rechnungen abfragen, offene Beträge pro Kunde auswerten.
Übungsprojekt, um ASP.NET Core, Entity Framework Core und Microsoft SQL Server kennenzulernen.

## Technik
- .NET 10, ASP.NET Core mit Controllern
- Entity Framework Core 10 mit Microsoft SQL Server 2022 (lokal in Docker)
- Aufbau: Controller → Service → DbContext, nach außen nur DTOs
- xUnit-Integrationstests mit Testcontainers (eigener SQL Server pro Testlauf)
- GitHub Actions: bauen und testen bei jedem Push

## Schnittstellen
| Methode | Adresse | Antwort |
|---|---|---|
| GET | `/api/kunden` | alle Kunden |
| GET | `/api/kunden/{id}` | ein Kunde oder 404 |
| POST | `/api/kunden` | 201, bei ungültigen Daten 400 |
| GET | `/api/rechnungen?bezahlt=false&kundeId=1` | Rechnungen, optional gefiltert |
| GET | `/api/rechnungen/{id}` | eine Rechnung oder 404 |
| POST | `/api/rechnungen` | 201; 400 ungültig, 404 Kunde fehlt, 409 Nummer vergeben |
| POST | `/api/rechnungen/{id}/bezahlt` | 204 oder 404 |
| GET | `/api/rechnungen/offen-pro-kunde?mindestens=100` | offene Summe pro Kunde |

Doppelte Rechnungsnummern verhindert neben der Prüfung im Service ein eindeutiger Index in der Datenbank. So gibt es auch bei gleichzeitigen Anfragen 409 statt 500.

## Lokal starten
1. `.env` anlegen mit `MSSQL_SA_PASSWORD=<eigenes sicheres Passwort>`
2. `docker compose up -d`
3. Verbindung als User Secret setzen:
   `dotnet user-secrets set "ConnectionStrings:Rechnungsarchiv" "Server=localhost,1433;Database=Rechnungsarchiv;User Id=sa;Password=<Passwort>;TrustServerCertificate=True" --project src/Rechnungsarchiv.Api`
4. `dotnet tool restore` und `dotnet ef database update --project src/Rechnungsarchiv.Api`
5. `dotnet run --project src/Rechnungsarchiv.Api`, dann http://localhost:5048/swagger öffnen

Tests: `dotnet test` (Docker muss laufen)

## Noch nicht umgesetzt
Die API ist nicht abgesichert. Im echten Einsatz würde sie mit Microsoft Entra ID geschützt (App-Registrierung, Rollen, `[Authorize]`).
