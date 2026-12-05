# Infrastructure and persistence

[Every infrastructure file and type](infrastructure-files.md) · [Start here](README.md)

There is no separate active deployment `infra/` directory. The code project named `rustles.Infrastructure` owns EF Core/SQLite persistence. Development orchestration and CI are described in [operations](operations.md). Production deployment is intentionally disabled.

`UsersDataContext` extends IdentityDbContext<User>. Identity tables store authentication; User adds permanent username, age metadata and navigation collections. AddSqlLite registers this context with a SQLite connection string. The host selects the development database; the infrastructure project does not select environments itself.

| Entity | Responsibility / relationships |
| --- | --- |
| User | Identity principal plus Rustles account metadata; distinct from the unused core.Entities.User prototype |
| MunicipalityChatMessage | GUID message, room, author/display name, body, sent time, soft-delete audit, optional parent and replies |
| MunicipalityMessageReaction | Message/user/emoji/time event; counts are computed, not stored on messages |
| MunicipalityUserBan | Room/user/moderator/reason, created time and optional expiry |
| PlatformPolicy | Versioned policy definition; unique key + version |
| UserPolicyAcceptance | User-policy join plus accepted timestamp; unique user + policy |
| UserAgeSelfAttestation | User-linked timestamped age attestation |
| UserCookiePolicyConsent | User-linked timestamped cookie-policy consent; browser notice localStorage is a separate UI mechanism |

Message and reaction author relationships cascade on user deletion. Replies use SetNull. Bans cascade from the banned user but restrict moderator deletion. Message lookup indexes municipality/time; reactions index message/emoji/time; bans index municipality/user/expiry. Review these rules before changing moderation or account removal.

## Migration sequence

`00000000000000_CreateIdentitySchema` creates Identity's baseline. `20260419155347_AddRustlesUserMetadata` adds account metadata and attestation/consent storage. `20260419155550_AddPlatformPolicyAcceptance` adds versioned policy acceptance. `20260605081731_AddMunicipalityChatMessages` adds chat and reactions. `20260605094101_AddMunicipalityModeration` adds moderation state. The two Align*ModelSnapshot migrations have empty Up/Down and align model metadata. Each `.Designer.cs` records that migration's target model; `ApplicationDbContextModelSnapshot` is the latest model snapshot despite its older class name.

Do not edit applied migration history for a new feature. Add a migration and test against an existing database as well as a new one. Plain `dev.sh` resets only its dedicated development database, migrates and seeds it; `--no-seed` preserves local rows. There is no external database container in this stack: SQLite is embedded. Mailpit is the external local service.
