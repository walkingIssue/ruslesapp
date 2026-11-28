# Architecture overview

The active host is `rustles_platform/rustles_platform` (.NET 10). It serves the Blazor WebAssembly client, account pages, API endpoints and `/hubs/municipality` SignalR hub in one process.

```text
Platform server -> Platform client -> shared contracts
               -> Infrastructure (SQLite + Identity + EF migrations)
               -> Core (GDAL municipality resolution + background workers)
```

The server registers the geospatial pipeline and municipality dispatcher, Identity cookies/roles, SMTP sender, rate limits, and persistent chat services. Infrastructure stores users, consent/policy records, messages, replies, reactions and moderation records. Core resolves coordinates using a municipality raster and GeoPackage.

`dev.sh` builds this dependency tree, initializes an isolated local SQLite database, prepares a cached development raster, starts Mailpit, and runs the server. SQLite runs in process. There is no separate frontend server or database container.

`rustles.application` contains the earlier MAUI/shared/web hosts; the root app and `core` are older scaffolding. They are not required for active web development. Their detailed architecture notes are historical references, not the current platform map.

The current UI is still the existing chat implementation. The [attention-based room concept](chat-room-direction.md) describes future work.
