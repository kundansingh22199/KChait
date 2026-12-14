# KChait

KChait is a real-time chat application with exactly two application projects:

- **KChait.Server** — ASP.NET Core 8 API, JWT authentication, SQL Server/EF Core, SignalR hubs, file endpoints and push notifications.
- **kchait.client** — React + Vite user interface.

There is no separate API project. Controllers, models, hubs, data context, migrations and services live in `KChait.Server`.

## Run locally

1. Open `KChait.sln` in Visual Studio.
2. Set **KChait.Server** as the startup project. SpaProxy starts the React client automatically.
3. Create `KChait.Server/appsettings.Development.json` from `KChait.Server/appsettings.Development.example.json`, then configure a private JWT key of at least 32 characters.
4. Apply EF Core migrations from the server project (see [docs/SETUP.md](docs/SETUP.md)).
5. Run `KChait.Server`.

Development URLs:
- React: `http://localhost:5173`
- Swagger: `https://localhost:7217/swagger`
- Health: `https://localhost:7217/health`

Do not commit local connection strings, JWT signing keys or VAPID private keys.

## Project status

CI verifies the server and React builds. Local SQL migration, two-user end-to-end chat/call testing, TURN configuration, VAPID setup, production storage and security hardening remain to be tested/configured.
