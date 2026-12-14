# KChait local setup (Windows)

## Requirements

- .NET 8 SDK
- Node.js 20+
- SQL Server LocalDB (or another SQL Server instance)
- Visual Studio 2022 with ASP.NET and JavaScript/TypeScript workloads (optional with CLI)

## 1. Configure

From the repository root:

```powershell
if (!(Test-Path KChait.Server/appsettings.Development.json)) { Copy-Item KChait.Server/appsettings.Development.example.json KChait.Server/appsettings.Development.json }
```

Open the existing `KChait.Server/appsettings.Development.json` and add/update `ConnectionStrings:DefaultConnection`, `Jwt:Issuer`, `Jwt:Audience`, and `Jwt:Key` from the example. Use a private random JWT secret of at least 32 characters. Do not overwrite any existing local settings; keep secrets uncommitted.

## 2. Database migrations

EF Core now belongs to **KChait.Server**. From the repository root:

```powershell
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef migrations add InitialCreate --project KChait.Server/KChait.Server.csproj
dotnet ef database update --project KChait.Server/KChait.Server.csproj
```

If your local Server project already contains an `InitialCreate` migration, do not add it again; run only the database update command. Keep any existing local migrations.

To override the LocalDB connection string for EF commands, set `KCHAIT_CONNECTION_STRING` in PowerShell.

## 3. Run

```powershell
dotnet dev-certs https --trust
dotnet run --project KChait.Server/KChait.Server.csproj
```

SpaProxy starts the React client automatically.

- React: http://localhost:5173
- Swagger: https://localhost:7217/swagger
- Health: https://localhost:7217/health

Only two application projects are in the solution: `KChait.Server` and `kchait.client`.

## 4. Push notifications

Create a VAPID key pair. Put only the public key in `kchait.client/.env.local` as `VITE_VAPID_PUBLIC_KEY`; set the matching private key and subject in `KChait.Server/appsettings.Development.json`. Never expose the private key through a `VITE_*` variable or commit it.

## 5. Production notes

Configure exact HTTPS CORS origins and strong JWT/VAPID secrets. Use a TURN server for reliable WebRTC, durable private object storage for uploads, and test authentication, messaging, receipts, forwarding, attachments, push notifications and calls with two users before production.
