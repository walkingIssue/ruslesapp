# Rustles architecture: start here

This is the current development application, not a production deployment. Start the stack with `./dev.sh` (resets and seeds `.dev`); use `./dev.sh --no-seed` to keep local data. See [setup](../../README.md) for prerequisites and sample accounts.

## Find a ticket in five minutes

| Ticket touches | Start here | Then inspect |
| --- | --- | --- |
| Message appearance, reactions, reply controls | [frontend catalog](frontend-files.md), `ChatMessageBubble` | `ChatTranscriptEntry`, component CSS |
| Scattered room placement / overlaps | [frontend](frontend.md), `src/room/placement.ts` | `layout.ts`, `placement.test.ts`, `ChatRoomCanvas` |
| Composer or pinned conversation | `ChatComposer` / `ChatSpotlight` in [frontend catalog](frontend-files.md) | `Chat.Actions`, `ChatMessages` |
| Location permission, joining, reconnecting | `Chat.Connection` → `ChatOrchestrator` | `Geolocation`, `RustlesGeoApi`, `MunipSession` |
| Message not saved / duplicate reactions / pin ranking | [backend](backend.md), `MunicipalityChatStore` | `MunicipalityHub`, store tests, infrastructure entities |
| Wrong municipality / stale assignment | [geospatial pipeline](core.md) | `PositionResolveQue` → batching → `CompletionSink` → `MunipDispatcher` |
| Login, registration, profile or recovery | [account pages](account-files.md) | `AccountLayout` for styling, page `@code` for behavior, Identity registration in server `Program` |
| Schema, relationships, migrations | [infrastructure](infrastructure.md) | `UsersDataContext`, models, migration catalog |
| Startup, seed, Mailpit, CI | [operations](operations.md) | `dev.sh`, `LocalDevelopment`, `.github/workflows/ci.yml` |
| Public privacy / terms wording | client `Pages/Privacy` and `Pages/Terms` | [data inventory](../data-inventory-and-privacy-impact.md), policy drafts |

## Runtime boundary

```mermaid
flowchart LR
  Browser[Blazor WASM client] -->|HTTP queue / moderation| Host[ASP.NET Core host]
  Browser <-->|SignalR| Hub[MunicipalityHub]
  Host --> Geo[Core GDAL resolution pipeline]
  Geo --> Dispatcher[MunipDispatcher]
  Dispatcher --> Hub
  Hub --> Store[MunicipalityChatStore]
  Store --> EF[UsersDataContext / SQLite]
  Identity[Server-rendered account pages] --> EF
  Identity --> SMTP[SMTP / local Mailpit]
```

The active host is `rustles_platform/rustles_platform`; its browser project is the sibling `rustles_platform.Client`. `rustles.Infrastructure` owns persistence, `rustles.core` owns geospatial resolution, and `rustles.contracts` is the shared wire contract. The old root host and `rustles.application.Web` host have been removed; Git history preserves them. The MAUI host and Shared Razor library remain as native-app infrastructure (see [MAUI](maui.md)). `rustles.sln` is the canonical active solution.

## Reading order

1. [Frontend boundaries and lifecycle](frontend.md)
2. [Server requests and contracts](backend.md)
3. [Database ownership](infrastructure.md)
4. [Location resolution](core.md)
5. [Build, checks and development operations](operations.md)

The linked catalogs list each first-party active source file, declared type and responsibility. Generated build output, bundled vendor libraries and binary data are described by ownership rather than copied into the catalog. Removed historical host source is available only in Git history. `python3 scripts/check-architecture.py` checks that new active source files are documented.
