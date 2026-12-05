# Tests and fixtures

[Start here](README.md) · [Operations and checks](operations.md)

Paths are relative to the repository root. Razor files compile to components named after the file; nested InputModel types bind and validate that page’s form. CSS files own only their named component unless explicitly described as global. Generated migration designers are metadata, not runtime services.

| File | Types / component | Responsibility |
| --- | --- | --- |
| [rustles_platform.tests/Components/Account/SmtpEmailSenderTests.cs](../../rustles_platform.tests/Components/Account/SmtpEmailSenderTests.cs) | `SmtpEmailSenderTests`, `TestSmtpServer` | SMTP option and Identity email delivery behavior tests. |
| [rustles_platform.tests/Hubs/MunicipalityHubTests.cs](../../rustles_platform.tests/Hubs/MunicipalityHubTests.cs) | `MunicipalityHubTests` | Hub command authorization, assignment and broadcast behavior with test doubles. |
| [rustles_platform.tests/RateLimiting/RustlesRateLimitingTests.cs](../../rustles_platform.tests/RateLimiting/RustlesRateLimitingTests.cs) | `RustlesRateLimitingTests` | Rate-limit partition/threshold behavior regressions. |
| [rustles_platform.tests/Services/ChatMessagesTests.cs](../../rustles_platform.tests/Services/ChatMessagesTests.cs) | `ChatMessagesTests` | Regression tests for state projection, reaction synchronization and reply/deletion handling. |
| [rustles_platform.tests/Services/ChatOrchestratorTests.cs](../../rustles_platform.tests/Services/ChatOrchestratorTests.cs) | `ChatOrchestratorTests` | Fake-transport tests for location/queue/hub ordering and command forwarding. |
| [rustles_platform.tests/Services/ChatStoreFixture.cs](../../rustles_platform.tests/Services/ChatStoreFixture.cs) | `ChatStoreFixture`, `ContextScope` | SQLite-backed store test fixture and sample account setup. |
| [rustles_platform.tests/Services/LocalDevelopmentTests.cs](../../rustles_platform.tests/Services/LocalDevelopmentTests.cs) | `LocalDevelopmentTests` | Local database safety and deterministic seed behavior regressions. |
| [rustles_platform.tests/Services/MunicipalityChatStoreTests.cs](../../rustles_platform.tests/Services/MunicipalityChatStoreTests.cs) | `MunicipalityChatStoreTests` | Persistence tests for messages, replies, reactions, pin ranking, deletion and bans. |
| [rustles_platform.tests/Services/TestClock.cs](../../rustles_platform.tests/Services/TestClock.cs) | `TestClock` | Mutable deterministic IClock test implementation. |
| [rustles_platform.tests/rustles_platform.tests.csproj](../../rustles_platform.tests/rustles_platform.tests.csproj) | — | Project target framework, package/project references and build inputs; see operations.md for the active build boundary. |
| [rustles.core.tests/ResolutionQue/BatchFlusherBehaviorTests.cs](../../rustles.core.tests/ResolutionQue/BatchFlusherBehaviorTests.cs) | `BatchFlusherBehaviorTests` | Flushing snapshots and correct request identities through queued work. |
| [rustles.core.tests/ResolutionQue/BatchedTilingBehaviorTests.cs](../../rustles.core.tests/ResolutionQue/BatchedTilingBehaviorTests.cs) | `BatchedTilingBehaviorTests` | Tile grouping, cancellation and current-request materialization behavior. |
| [rustles.core.tests/ResolutionQue/BatcherBehaviorTests.cs](../../rustles.core.tests/ResolutionQue/BatcherBehaviorTests.cs) | `BatcherBehaviorTests` | Hot-cache enqueue/dequeue and replacement behavior. |
| [rustles.core.tests/ResolutionQue/RequestIdentityTests.cs](../../rustles.core.tests/ResolutionQue/RequestIdentityTests.cs) | `RequestIdentityTests` | Request identity propagation/replacement regressions in the location pipeline. |
| [rustles.core.tests/rustles.core.tests.csproj](../../rustles.core.tests/rustles.core.tests.csproj) | — | Project target framework, package/project references and build inputs; see operations.md for the active build boundary. |
