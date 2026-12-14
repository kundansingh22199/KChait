# KChait

KChait is a real-time chat application built with **ASP.NET Core 8 Web API, React and SQL Server**.

## Active application

- **ASP.NET Core host:** `KChait.Server` — API controllers, JWT authentication, EF Core/SQL Server, Swagger and SignalR hubs.
- **React client:** `kchait.client` — the Visual Studio generated React/Vite project, now populated with the KChait UI.
- **API source and EF tooling:** `backend/KChait.Api` — shared C# API source is compiled into `KChait.Server`; this project remains available for EF Core migrations.
- **Real-time:** SignalR chat, presence, delivery/read receipts and call signaling.
- **Calling:** WebRTC voice/video calling (a TURN server is still recommended for production).
- **Notifications:** Web Push service worker and VAPID configuration.
- **Database:** SQL Server LocalDB by default.

## Run locally

1. Open `KChait.sln` in Visual Studio.
2. Set **KChait.Server** as the startup project. Do not start the separate `KChait.Api` project at the same time.
3. Create `KChait.Server/appsettings.Development.json` from `KChait.Server/appsettings.Development.example.json`, then set a private JWT key of at least 32 characters.
4. Apply the database migration as described in [docs/SETUP.md](docs/SETUP.md).
5. Run `KChait.Server`. SpaProxy starts the React Vite client automatically.

Development URLs:
- React: `http://localhost:5173`
- API/Swagger: `https://localhost:7217/swagger`
- Health: `https://localhost:7217/health`

Never commit local connection strings, JWT signing keys or VAPID private keys.

## Project status

The repository contains the first integrated API + React implementation. CI verifies .NET and React builds; local SQL migration, two-user end-to-end chat/call testing, TURN configuration, VAPID setup, production storage and security hardening remain deployment/test tasks. See [docs/FEATURE-MIGRATION.md](docs/FEATURE-MIGRATION.md).
