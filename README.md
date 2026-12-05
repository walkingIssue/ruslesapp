# Rustles

Local municipality chat built with ASP.NET Core, Blazor WebAssembly, SignalR and SQLite. Development is active; the application is not currently deployed.

## Start development

On Linux (or WSL), install the .NET 10 SDK, Node.js/npm, Bash, curl, util-linux (`flock`), and a working Podman or Docker installation. No MAUI workload or separate database server is needed.

```sh
./dev.sh             # reset the local database and seed sample data
./dev.sh -ns         # preserve data; apply migrations without seeding
./dev.sh --no-seed   # same as -ns
./stop.sh            # stop all development services for this checkout
```

The launcher restores/builds the active platform (including TypeScript), prepares geodata, applies EF migrations, starts Mailpit and the web server, and waits for readiness. Ctrl-C stops its server and mail container. Initial setup requires internet access for NuGet, npm and the Mailpit image.

- App: http://localhost:5298
- Captured email: http://localhost:8025 (SMTP on localhost:1025; mail is never forwarded)
- Seeded login: `mira@rustles.local` / `RustlesDev123!`. Sam, Alex, Jo, Liv, Eli, Max and Noor have equivalent addresses and the same password. All are confirmed trusted testers.
- Seed: eight Jönköping messages, two replies, and reactions. Use the existing trusted-tester room selector to enter Jönköping without depending on your real location.

**Default launch deletes only the dedicated development database** at `rustles_platform/rustles_platform/.dev/rustles.db`. `--no-seed` preserves it; on a fresh checkout it creates an empty migrated database. The launcher overrides connection settings, binds services to loopback, and refuses concurrent launches in the same checkout. Mail is temporary and disappears when the launcher stops.

If you have the original `Municipality_5m_3006.tif`, copy it into `rustles.core/Assets/`. The build copies it into the app output and the launcher prefers it automatically, even if a coarse raster was generated previously. The raster remains git-ignored. The municipality GeoPackage is already committed.

Without that asset, the ignored `.dev/municipalities-100m.tif` is generated once from the committed GeoPackage. This coarse fallback makes a fresh checkout practical, but is unsuitable for validating precise municipal borders or reproducing the 5m benchmarks. Startup logs identify the selected raster. Geodata is not deleted when reseeding.

## Check changes

```sh
dotnet test rustles_platform.tests/rustles_platform.tests.csproj
dotnet test rustles.core.tests/rustles.core.tests.csproj
```

The web build invokes npm automatically. Restart `dev.sh --no-seed` after code edits; the launcher does not run hot reload. The root `rustles.sln` contains the active projects and both test suites; the obsolete web template hosts have been removed.

## Where to work

- `rustles_platform/rustles_platform`: active server, identity, persistence services and SignalR hubs.
- `rustles_platform/rustles_platform.Client`: active client and TypeScript.
- `rustles.Infrastructure`: EF Core models and migrations.
- `rustles.core`: municipality/geospatial pipeline.
- `rustles.contracts`: shared server/client contracts.
- `rustles.application`: retained MAUI BlazorWebView host and Shared Razor library; see [native scaffold](docs/architecture/maui.md).
- `rustles.sln`: canonical web solution for the active projects. Removed template hosts remain available in Git history.

See [docs](docs/README.md) for the reduced reading path and historical references. CI builds and tests; AI documentation reviews, generated publishing PRs and website dispatches have been retired. There is no supported production deployment script. Deployment will be designed again after the next feature/integration work.

## Code navigation and frontend checks

Start with the [architecture guide](docs/architecture/README.md) for a ticket-to-code map and file/class responsibilities. Run `npm run lint` and `npm test` in `rustles_platform/rustles_platform.Client`; run `python3 scripts/check-architecture.py` from the repository root.

### Stopping services

Run `./stop.sh` from this checkout (or invoke it by absolute path). It stops the launcher, .NET servers/previews, Node/npm workers and their children, then removes this checkout’s labeled Podman/Docker containers. It allows five seconds for graceful process shutdown before forcing exit. The SQLite database is preserved; temporary container data such as captured mail is removed. Python 3 is required. Repeating the command is safe.

Every new background service, preview, worker or supporting container must be added to `stop.sh` in the same change that introduces it. Launch processes from within this checkout; extend its process selection for additional runtimes. Label containers `dev.rustles.checkout=<absolute checkout path>` (as `dev.sh` does). Do not stop services by port alone or use broad system-wide process matches. Verify the stop command leaves no project services running.
