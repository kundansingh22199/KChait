# KChait setup

Requirements: .NET 8 SDK, SQL Server, Node.js 20+.

## API
Inside `backend/KChait.Api`, copy `appsettings.Development.example.json` to `appsettings.Development.json`. Set a private random JWT key (32+ chars), SQL Server connection string and VAPID values. Keep this local file out of Git. From that folder run:
```powershell
dotnet restore
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```
Swagger is enabled in Development; health check: `/health`.

## React
From `frontend`: `npm install`, copy `.env.example` to `.env.local`, then set `VITE_API_URL=https://localhost:7001/api`, `VITE_SIGNALR_URL=https://localhost:7001` and `VITE_VAPID_PUBLIC_KEY`. Start with `npm run dev`. Trust the local HTTPS development certificate with `dotnet dev-certs https --trust` if needed.

All timestamps are persisted as UTC; display in Asia/Kolkata. Generate a matching VAPID public/private key pair for the API and React app; set the private key only in backend environment secrets and the public key as `VITE_VAPID_PUBLIC_KEY`. Configure exact CORS origins and HTTPS for deployments. Add a TURN server for reliable WebRTC across restrictive networks. File storage currently uses local private App_Data and needs durable storage for production.

## Important status
The first React/API pass includes authentication, one-to-one and group conversations, live chat and presence, read/delivered receipts, message edit/delete/forward/reaction/star actions, attachment upload/download, a basic WebRTC voice/video calling flow, call-history timeline, ringtone/message tones and Web Push plumbing. It still needs local builds, generated EF migration, two-user end-to-end tests, TURN configuration, VAPID key setup, production-grade durable file storage, security hardening and automated tests. See `FEATURE-MIGRATION.md` for the detailed checklist. The legacy ConnectHub repository remains unchanged.
