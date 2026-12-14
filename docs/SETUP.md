# KChait setup

Requirements: .NET 8 SDK, SQL Server LocalDB (or SQL Server), and Node.js 20+.

## API and local SQL Server LocalDB

Open PowerShell in `backend/KChait.Api`.

1. Copy the example settings file:
   ```powershell
   Copy-Item appsettings.Development.example.json appsettings.Development.json
   ```
2. The example is preconfigured for Windows SQL Server LocalDB using database `KChaitDB`. If using another SQL Server instance, change only the connection string. Keep the JSON backslash escaped as `\\MSSQLLocalDB`.
3. Change the JWT key to a private random value of at least 32 characters. Keep `appsettings.Development.json` local; it is ignored by Git.
4. Restore packages and install the EF tool version matching the .NET 8 EF runtime:
   ```powershell
   dotnet restore
   dotnet tool uninstall --global dotnet-ef
   dotnet tool install --global dotnet-ef --version 8.0.11
   dotnet ef --version
   ```
   If the tool is not installed, the uninstall command may report that; continue with the install command.
5. Create and apply the database migration:
   ```powershell
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```
   The design-time factory uses LocalDB by default and can be overridden with the `KCHAIT_CONNECTION_STRING` environment variable.
6. Run the API:
   ```powershell
   dotnet dev-certs https --trust
   dotnet run
   ```

Swagger is enabled in Development; health check: `/health`.

## React

From `frontend`: run `npm install`, copy `.env.example` to `.env.local`, then set `VITE_API_URL=https://localhost:7001/api`, `VITE_SIGNALR_URL=https://localhost:7001` and `VITE_VAPID_PUBLIC_KEY`. Start with `npm run dev`.

All timestamps are persisted as UTC; display in Asia/Kolkata. Generate a matching VAPID public/private key pair for the API and React app; set the private key only in backend environment secrets and the public key as `VITE_VAPID_PUBLIC_KEY`. Configure exact CORS origins and HTTPS for deployments. Add a TURN server for reliable WebRTC across restrictive networks. File storage currently uses local private App_Data and needs durable storage for production.

## Important status

The first React/API pass includes authentication, one-to-one and group conversations, live chat and presence, read/delivered receipts, message edit/delete/forward/reaction/star actions, attachment upload/download, a basic WebRTC voice/video calling flow, call-history timeline, ringtone/message tones and Web Push plumbing. It still needs local builds, generated EF migration, two-user end-to-end tests, TURN configuration, VAPID key setup, production-grade durable file storage, security hardening and automated tests. See `FEATURE-MIGRATION.md` for the detailed checklist. The legacy ConnectHub repository remains unchanged.
