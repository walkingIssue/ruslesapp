# Development, checks and maintenance

[Start here](README.md) · [Root setup](../../README.md) · [Tests catalog](test-files.md)

## Entrypoints and files

| File / directory | Responsibility |
| --- | --- |
| `dev.sh` | Validates prerequisites, prepares local raster/database, starts Mailpit, builds and launches the active host, manages lock and cleanup; default reset/seed, `-ns`/`--no-seed` preserves data |
| `stop.sh` | Checkout-scoped kill switch: stops launchers, .NET/Node processes and children, removes labeled containers; preserves SQLite data. Every new background service must be added here in the same change. |
| `.dev/` (ignored) | Dedicated local SQLite data and launcher runtime state; not production data |
| `rustles_platform/rustles_platform/Services/LocalDevelopment.cs` | Local config, isolated database checks, migrations and sample accounts/messages |
| `.github/workflows/ci.yml` | .NET10/Node22 setup, frontend lint/tests, launcher syntax, platform/core tests |
| `.github/pull_request_template.md` | Reviewer-facing change/validation prompts |
| `.editorconfig` | Shared text/C# indentation and whitespace |
| `AGENTS.md` | Short repository working rules, active host and scope boundaries |
| client `package.json` / `package-lock.json` | Reproducible browser compiler, bundler, linter, formatter and TS tests |
| client `tsconfig.json` | Strict DOM/TypeScript checking with no direct emit |
| client `eslint.config.mjs` | Recommended JS/TypeScript static checks |
| client `stylelint.config.mjs` | CSS checks; permits Blazor `::deep` syntax |
| client `.prettierignore` | Excludes generated dependencies/output from formatting |
| client `.csproj` | .NET browser references; incremental npm install and browser bundle build |
| server `.csproj` | Active host project references and asset delivery |
| server `appsettings*.json` / `Properties/launchSettings.json` | Host defaults and IDE profiles; do not put secrets here |
| core `Assets/` | Municipality vector data and optional local rasters; large generated/original rasters are ignored |
| server `wwwroot/lib/` | Vendored Bootstrap styles used by account forms; not first-party source |
| client `wwwroot/js/geolocation.js` | Generated browser bundle; edit `src/`, not this output |
| `scripts/check-architecture.py` | Catalog completeness guard for first-party active source files |

## Checks

From the repository root:

```sh
cd rustles_platform/rustles_platform.Client
npm ci
npm run lint
npm test
npm run build
cd ../..
dotnet test rustles_platform.tests/rustles_platform.tests.csproj
dotnet test rustles.core.tests/rustles.core.tests.csproj
python3 scripts/check-architecture.py
```

`npm run format` formats browser modules and client component CSS. Account CSS can be checked with the same Stylelint configuration (the lint script includes it). Generated EF files are outside frontend formatting. Keep each new feature focused; component extraction is useful only when the resulting responsibility is clear. The architecture checker also guards frontend files above 350 lines so a large component does not quietly grow back.

## Manual regression path

Launch locally, log in with a seeded account, allow location, wait for catchup, open the tester menu and switch municipality. Check pins, reply selection/cancel, keyboard send, moderation controls, resize and mobile overflow. Validate login errors, register required acknowledgments, password recovery, and authenticated account navigation after changing layouts. Passkeys need a suitable secure browser/device; local styling checks are not end-to-end authenticator verification.

## Known limits to keep visible

- The application is not deployed. No production publish pipeline is enabled; deployment needs an explicit future task.
- The current UI is scattered placement, not the full attention/motion prototype.
- Core and host retain historical large files/stubs because this refactor is limited to frontend code.
- Current .NET restores report existing vulnerable package versions (WebAssembly.Server/SignalR.Common 10.0.6 and SQLitePCLRaw.lib.e_sqlite3 2.1.11). A dependency-update ticket should select patched versions and run backend regressions; the frontend cleanup does not upgrade them.
- Connection recovery and queue retry classification have pre-existing edge cases. The room ledger is process-local; reconnecting a socket is not proof that durable room membership has been restored. Do not infer production readiness from local tests.
- Existing policy/retention documents are drafts. The source catalog is an implementation map, not a privacy audit.

Obsolete web hosts have been removed and remain in Git history. MAUI and its Shared Razor library remain; their separate solution requires native workloads. Generated architecture snapshots, scorecards and older devlogs remain reference material. Use this guide and active source when they disagree; update the focused page and catalog when moving files. There is no mandatory generated closeout or devlog step.

## Stop the stack

Run `./stop.sh` to stop the launcher and standalone previews/workers, including labeled local containers. See [stopping services](../../README.md#stopping-services) for the registration convention. Any new background service must be included in this script; shutdown support is part of adding a service.
