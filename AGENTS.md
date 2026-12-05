# Working on Rustles

Read README.md for setup and the active project map. The app is in development and is not deployed.

- Work in `rustles_platform` for the active web app. The root and old `rustles.application.Web` hosts were removed. Preserve the MAUI host and Shared Razor library under `rustles.application`.
- Use `./dev.sh --no-seed` when existing local data matters. Plain `./dev.sh` intentionally resets and seeds the dedicated `.dev` database.
- Build/test the affected projects or the canonical root `rustles.sln`. Normal checks are the platform and core test projects listed in README.md.
- Keep changes focused. Open issues and design proposals are context, not permission to implement unrelated features.
- Update documentation only when the change makes it inaccurate. No generated docs closeout, devlog, scorecard or changelog is required for routine work.
- Keep historical design notes distinguishable from implemented behavior. Verify claims against the active code.
- Do not commit credentials, local databases, generated rasters, build output or captured mail.
- Describe changes to personal data, retention, authentication, external services or public policy in the PR. Keep policy/terms drafts marked as drafts; public devlogs remain human-authored.
- Do not deploy or restore publishing automation unless explicitly requested.

- Start code navigation at `docs/architecture/README.md`; update the relevant file catalog when adding or moving active source.
- Frontend features belong under `Features/`; keep rendering, transport and pure browser algorithms separate. Run client `npm run lint`, `npm test`, and `python3 scripts/check-architecture.py` after frontend changes.

- Every background service, preview, worker or container introduced for development must be covered by `stop.sh` in the same change. Use the checkout container label and extend process selection for new runtimes. Run `./stop.sh` when asked to shut down the project; preserve local database files.
