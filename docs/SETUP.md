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
From `frontend`: `npm install`, then create `.env.local` with `VITE_API_URL=https://localhost:7001/api` and `VITE_SIGNALR_URL=https://localhost:7001`, then `npm run dev`.

All timestamps are persisted as UTC; display in Asia/Kolkata. Configure exact CORS origins and HTTPS for deployments. File storage currently uses local private App_Data and needs durable storage for production.

## Migration checklist
This is the initial API/React foundation, not a production-complete port. Remaining work includes robust WebRTC peer negotiation/UI, call history UX, push subscriptions and service worker, notification/ringtone lifecycle, groups, reactions/starred messages, message-per-user deletion, durable attachment storage, API validation/rate limits, and automated end-to-end tests. Legacy ConnectHub remains unchanged as reference.
