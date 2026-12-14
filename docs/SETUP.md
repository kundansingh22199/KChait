# KChait setup

Requirements: .NET 8 SDK, SQL Server, Node.js 20+.

## API
Copy `backend/KChait.Api/appsettings.Development.example.json` to `appsettings.Development.json`. Set a private random JWT key (32+ chars) and SQL Server connection string. From the API folder run:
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

## Migration checklist
This is the initial API/React foundation, not a production-complete port. Remaining work includes robust WebRTC peer negotiation/UI, call history UX, push subscriptions and service worker, notification/ringtone lifecycle, groups, reactions/starred messages, message-per-user deletion, durable attachment storage, API validation/rate limits, and automated end-to-end tests. Legacy ConnectHub remains unchanged as reference.
