# KChait local setup (Windows)

## Requirements

- .NET 8 SDK
- Node.js 20+
- SQL Server LocalDB (or another SQL Server instance)
- Visual Studio 2022 with the ASP.NET and JavaScript/TypeScript workloads (optional if using the CLI)

## 1. Configure the application

From the repository root:

```powershell
Copy-Item KChait.Server/appsettings.Development.example.json KChait.Server/appsettings.Development.json
```

Open `KChait.Server/appsettings.Development.json` and:
- Keep the LocalDB connection string or replace it with your SQL Server connection string.
- Replace `Jwt:Key` with a private random secret of at least 32 characters.
- Keep this file local; it is ignored by Git.

## 2. Create/update the database

The EF Core project and design-time DbContext factory are in `backend/KChait.Api`. From the repository root:

```powershell
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef migrations add InitialCreate --project backend/KChait.Api/KChait.Api.csproj
dotnet ef database update --project backend/KChait.Api/KChait.Api.csproj
```

If an `InitialCreate` migration already exists in your local project, do **not** create it again; run only `dotnet ef database update --project backend/KChait.Api/KChait.Api.csproj`.

The design-time factory uses LocalDB by default. To use another connection for EF commands, set `KCHAIT_CONNECTION_STRING` in the current PowerShell session.

## 3. Run KChait

Open `KChait.sln` and set **KChait.Server** as the startup project, or run:

```powershell
dotnet dev-certs https --trust
dotnet run --project KChait.Server/KChait.Server.csproj
```

The ASP.NET Core SpaProxy starts the React client from `kchait.client` automatically.

- React: http://localhost:5173
- Swagger: https://localhost:7217/swagger
- Health: https://localhost:7217/health

Do not run `backend/KChait.Api` separately while using the integrated host; its controllers and hubs are already compiled into `KChait.Server`.

## 4. Push notifications (optional)

Create a VAPID key pair. Set the public key in `kchait.client/.env.local` as `VITE_VAPID_PUBLIC_KEY`, and set the matching private key and subject in `KChait.Server/appsettings.Development.json`. Never expose the private key in a `VITE_*` variable or commit it.

## 5. Production notes

- Configure exact HTTPS CORS origins and strong JWT/VAPID secrets.
- Use a TURN server for reliable WebRTC across restrictive networks.
- Move uploaded files from local App_Data to durable private object storage.
- Run two-user end-to-end tests for authentication, chat, receipts, forwarding, attachments, push notifications and calls before production use.

All timestamps are stored as UTC and displayed in Asia/Kolkata.
