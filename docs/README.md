# Documentation

Start with the [root README](../README.md) for launching and testing, then read only what the task needs:

- [Architecture guide](architecture/README.md): five-minute ticket map, runtime flows, and file/class catalogs.
- [Chat persistence and moderation](municipality-chat-reactions-pinning-and-replies.md): existing messages, replies and reactions.
- [Chat room direction](chat-room-direction.md): proposed next UI, not implemented.
- [Mail configuration](mail-sender-configuration.md): SMTP integration; local setup uses Mailpit.
- [Data inventory](data-inventory-and-privacy-impact.md): data-handling context requiring review as features change.
- [MVP specifications](../spec/mvp/README.md): intended behavior; verify implementation before relying on a scenario.

## Historical and specialist references

The detailed `architecture-rustles-application*` notes describe removed hosts preserved in Git history, not the active `rustles_platform` application. Core/infrastructure notes, engineering scorecards and broader capability plans are snapshots, not ongoing checklists. Geospatial design, ADRs and benchmarks remain useful background, but some depend on an external scratch project and uncommitted 5m rasters. The launcher prefers an installed original 5m raster; its generated 100m fallback is not equivalent to those benchmark inputs.

Privacy, operational-policy and terms documents remain **drafts**, not approved public policy. Existing devlog entries and templates are retained as historical content; nothing in this repository automatically publishes them.

The former AI closeout scripts, generated reviews and publishing workflows have been removed. Update the relevant source document directly when behavior changes; routine work does not need another summary or generated document.
