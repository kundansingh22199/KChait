# KChait

Real-time chat application rebuilt with **ASP.NET Core 8 Web API + React**.

## Architecture
- **Backend:** ASP.NET Core Web API, JWT bearer authentication, EF Core, SQL Server.
- **Real-time:** SignalR chat, presence and call hubs.
- **Calling:** WebRTC with SignalR signaling.
- **Frontend:** React + Vite, Axios, SignalR client.
- **Notifications:** Web Push service worker and VAPID support.
- **Time:** UTC persistence, Asia/Kolkata display.

The original Visual Studio template folders `KChait.Server/` and `kchait.client/` are not the active implementation. Use the new `backend/` and `frontend/` folders below.

## Repository layout
- `backend/KChait.Api` — API, data models, controllers and SignalR hubs.
- `frontend` — React single-page application.
- `docs/SETUP.md` — local development instructions.
- `docs/FEATURE-MIGRATION.md` — migrated features and remaining work.

## Start here
Follow [docs/SETUP.md](docs/SETUP.md). Never commit connection strings, JWT signing keys or VAPID private keys.

**Status:** Initial API + React implementation pass. The legacy [ConnectHub repository](https://github.com/kundansingh22199/ConnectHub) is unchanged and remains the reference. Review the migration tracker and run CI/local end-to-end tests before production use.
