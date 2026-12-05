# Contract files

[Start here](README.md) · [Operations and checks](operations.md)

Paths are relative to the repository root. Razor files compile to components named after the file; nested InputModel types bind and validate that page’s form. CSS files own only their named component unless explicitly described as global. Generated migration designers are metadata, not runtime services.

| File | Types / component | Responsibility |
| --- | --- | --- |
| [rustles.contracts/Class1.cs](../../rustles.contracts/Class1.cs) | `MunipReactionSummary`, `MunipChatMessage`, `ConnectMunipAck`, `MunipMessageRequest`, `MunipReactionRequest`, `MunipReactionUpdate`, `MunipPinnedMessages`, `MunipMessageDeleted`, `MunipChatError`, `ActionResult`, `ClientAction`, `MunipChatRequestResult`, `ChatErrorMessage`, `IMunipServerMethods`, `IMunipClientMethods` | Shared hub commands/callbacks and all message, reply, reaction, pin, deletion and result payload records; see backend.md for individual contract responsibilities. |
| [rustles.contracts/ConnectionFault.cs](../../rustles.contracts/ConnectionFault.cs) | `ConnectionFault` | Shared connection failure enum used by hub error/result contracts. |
| [rustles.contracts/rustles.contracts.csproj](../../rustles.contracts/rustles.contracts.csproj) | — | Project target framework, package/project references and build inputs; see operations.md for the active build boundary. |
