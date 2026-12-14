# ConnectHub to KChait migration tracker

The source of truth for the old implementation is `kundansingh22199/ConnectHub` branch `feature/media-attachments`. This repository is a new API + React implementation; the old repository has not been modified.

## Added in this first implementation pass
- [x] ASP.NET Core 8 Web API project, JWT authentication and password hashing
- [x] SQL Server / EF Core model foundation and fresh-database migration instructions
- [x] React + Vite application with register/login, users, conversation list and message composer
- [x] SignalR chat hub with join, typing, delivered and read events
- [x] User presence hub with multi-connection tracking
- [x] Message send/edit/delete-for-me/delete-for-everyone/forward API foundations
- [x] Message reactions, starred messages, group creation and call history APIs
- [x] Attachment upload/download authorization (local storage; 25 MB allow-list)
- [x] WebRTC signaling hub and React voice/video call UI with incoming call prompt, ringtone and end-call flow
- [x] Browser push subscription API, service worker and Web Push delivery service
- [x] India time-zone formatting in React; timestamps persisted as UTC
- [x] CI workflow for API and React builds

## Still required before calling it feature-complete / production-ready
- [ ] Run CI and resolve any build errors; run the API and React app locally
- [ ] Generate and commit the first EF Core migration after reviewing the model
- [ ] End-to-end test two-user chat, multiple tabs/devices, read receipts and reconnect behavior
- [ ] Test voice/video negotiation, ICE/TURN relay, permissions, reject/missed/timeout and ringtone cleanup on real browsers
- [x] Add initial React UI for group creation, message edit/delete/forward, reactions/star toggles, clear chat and call history timeline (advanced starred-message browsing and richer call controls remain)
- [ ] Configure valid VAPID keys and test push delivery while the browser is closed/backgrounded
- [ ] Replace local upload storage with durable private storage; add malware scanning, content-signature validation and retention policies
- [ ] Add API rate limiting, request validation, audit logging, account recovery, profile image upload and security review
- [ ] Add automated API integration and browser tests

The initial scaffold is a working direction and code foundation, not a verified production release. No database migration has been generated or applied by this commit series.
