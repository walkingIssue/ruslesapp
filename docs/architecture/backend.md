# Backend and wire contracts

[Server catalog](backend-files.md) · [Contracts catalog](contract-files.md) · [Start here](README.md)

## Composition and requests

Server `Program.cs` registers Identity, EF SQLite, Razor/WASM rendering, SignalR, SMTP, rate limiting, the geospatial pipeline and the hosted municipality dispatcher. `UserHubManager` is singleton process-local connection state; `MunipDispatcher` is hosted. `IMunicipalityChatStore` is scoped because it uses UsersDataContext; `IClock`/SystemClock is singleton. The dispatcher creates a scope when reading persisted catchup. Never capture a scoped EF context in a singleton.

| Entry point | Authorization / responsibility | Downstream |
| --- | --- | --- |
| POST `/api/ConnectMunip` | Authenticated position queue; replaces current request identity in ledger | IRequestPostion / core pipeline |
| `/hubs/municipality` | Authenticated typed hub; track connection, send messages/reactions | UserHubManager + IMunicipalityChatStore |
| POST `/api/fbb0a13f-2a4a-477c-84a5-e5f18232b00e` | TrustedTester room override, requires a live connection | Rejoin group, update ledger, send catchup/pins |
| POST `/api/municipality-chat/moderation/messages/{id}/delete` | TrustedTester; soft-delete and broadcast | Chat store, MessageDeleted, updated pins |
| POST `/api/municipality-chat/moderation/messages/{id}/ban-author` | TrustedTester; municipality-scoped author ban | Chat store |
| `/Account/*` | Server-rendered Identity forms and auxiliary POST endpoints | UserManager, SignInManager, SMTP, EF |

`RustlesRateLimiting` limits POSTs by authenticated actor or IP. Registration/login/account buckets are deliberately looser in Development. Queue and tester endpoints have their own limits; other POSTs use the default bucket. A 429 includes retry guidance. These are process-local limits, not a distributed deployment solution.

## Joining and messages

Queue requests carry user ID and a fresh request ID through core. Completion must still match the ledger's current request to assign the room. `MunipDispatcher` joins the SignalR group, retrieves recent messages and pins, and sends `ConnectMunipAck`. `MunicipalityHub` validates identity, assigned room and bans before accepting writes. Display names come from UserDisplayName's permanent username fallback, not a client-supplied display name.

`MunicipalityChatStore` trims surrounding whitespace and rejects message bodies longer than 500 characters and validates replies belong to the same municipality. It stores reactions (emoji text max 24 characters), then emits aggregate counts. Repeated reactions by a user are currently allowed. Catchup returns the latest 20 visible messages in chronological order, but currently loads the room's visible history before trimming; paging is future work.

Pins are the top two messages with more than one reaction, ranked by reaction count divided by the span between first and last reaction (with a minimum denominator). This is not an age-decay algorithm. Soft deletion records moderator/time/reason and clears reply references; a ban is municipality-scoped with optional expiry. Store tests cover these behaviors using a controllable clock.

## Contracts in Class1.cs

The historical filename is misleading but active. `MunipChatMessage` is the complete delivered message (author/body/time/reply/reactions/pin). `ConnectMunipAck` carries assignment, catchup and pins. `MunipMessageRequest` and `MunipReactionRequest` are browser commands. `MunipReactionSummary` is an emoji/count pair; `MunipReactionUpdate`, `MunipPinnedMessages` and `MunipMessageDeleted` are incremental broadcasts. `MunipChatError` combines ConnectionFault and ChatErrorMessage. `IMunipServerMethods` defines hub commands; `IMunipClientMethods` defines hub callbacks. `ClientAction<T>`, `MunipChatRequestResult<T>` and ActionResult are generic result wrappers retained in the contract project.

## Identity boundaries

[Account catalog](account-files.md) locates every form. Registration creates Identity users, immutable display-name metadata, age attestation and policy acceptance records. Email confirmation/password recovery use token links sent by SmtpEmailSender. Passkeys have a Razor component, colocated JS and options POST endpoints. Logout is POST with antiforgery. Manage pages require authorization; destructive actions and recovery flows retain their form validation and Identity calls.

Personal-data export is assembled in IdentityComponentsEndpointRouteBuilderExtensions: Identity personal-data fields plus permanent username/email, linked login/authenticator information, consent/acceptance records, messages and reactions. Do not assume it covers every database table. Policy documents remain drafts. Retention and deletion semantics must be checked against EF relationships before changing account deletion.

The frontend cleanup does not refactor backend services, schema or hub contracts. Existing .NET package audit warnings and reconnect/queue edge cases are recorded in [operations](operations.md).
