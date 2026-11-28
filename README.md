# Rustles

Local municipality chat built with ASP.NET Core, Blazor WebAssembly, SignalR and SQLite. Development is active; the application is not currently deployed.

## Start development

On Linux (or WSL), install the .NET 10 SDK, Node.js/npm, Bash, curl, util-linux (`flock`), and a working Podman or Docker installation. No MAUI workload or separate database server is needed.

```sh
./dev.sh             # reset the local database and seed sample data
./dev.sh -ns         # preserve data; apply migrations without seeding
./dev.sh --no-seed   # same as -ns
```

The launcher restores/builds the active platform (including TypeScript), prepares geodata, applies EF migrations, starts Mailpit and the web server, and waits for readiness. Ctrl-C stops its server and mail container. Initial setup requires internet access for NuGet, npm and the Mailpit image.

- App: http://localhost:5298
- Captured email: http://localhost:8025 (SMTP on localhost:1025; mail is never forwarded)
- Seeded login: `mira@rustles.local` / `RustlesDev123!`. Sam, Alex, Jo, Liv, Eli, Max and Noor have equivalent addresses and the same password. All are confirmed trusted testers.
- Seed: eight Jönköping messages, two replies, and reactions. Use the existing trusted-tester room selector to enter Jönköping without depending on your real location.

**Default launch deletes only the dedicated development database** at `rustles_platform/rustles_platform/.dev/rustles.db`. `--no-seed` preserves it; on a fresh checkout it creates an empty migrated database. The launcher overrides connection settings, binds services to loopback, and refuses concurrent launches in the same checkout. Mail is temporary and disappears when the launcher stops.

The ignored `.dev/municipalities-100m.tif` is generated once from the committed GeoPackage. This coarse development raster makes checkout setup practical; it is not the 5m raster used in earlier benchmarks and is unsuitable for validating precise municipal borders. The normal application configuration still expects the original 5m asset. Geodata is not deleted when reseeding.

## Check changes

```sh
dotnet test rustles_platform.tests/rustles_platform.tests.csproj
dotnet test rustles.core.tests/rustles.core.tests.csproj
```

The web build invokes npm automatically. Restart `dev.sh --no-seed` after code edits; the launcher does not run hot reload. Avoid building the entire solution on Linux: it includes legacy templates and a MAUI host.

## Where to work

- `rustles_platform/rustles_platform`: active server, identity, persistence services and SignalR hubs.
- `rustles_platform/rustles_platform.Client`: active client and TypeScript.
- `rustles.Infrastructure`: EF Core models and migrations.
- `rustles.core`: municipality/geospatial pipeline.
- `rustles.contracts`: shared server/client contracts.
- `rustles.application`, root `rustles_solution.csproj`, and `core`: older hosts/prototypes; not required by the launcher.

See [docs](docs/README.md) for the reduced reading path and historical references. CI builds and tests; AI documentation reviews, generated publishing PRs and website dispatches have been retired. There is no supported production deployment script. Deployment will be designed again after the next feature/integration work.
