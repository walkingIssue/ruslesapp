using rustles.contracts;

using rustles_platform.Client.Features.Chat.Services.Api;
using rustles_platform.Client.Features.Chat.Services.ChatSession;

namespace rustles_platform.Client.Features.Chat.Services.Abstractions
{
    [Flags]
    public enum ServiceState
    {
        Success = 0, Error = 1, Loading = 2, Retry = 4,
        ClientGeo = 8, RustlesApi = 16, RustlesHub = 32, Disconnected = 64
    }


    public record ServiceResponse<T>(ServiceState? Systemstate, T ContextValue);
    public record Consent(bool Consented, bool Resolvable);
    public enum ApiResolution { Ok, Unauthorized, Highload, Malformed, Ratelimited, InternalError, NetworkError, Fail }
    public record ApiResponse(bool Enqued, ApiResolution Resolution);

    public interface IChatOrchestrator : IAsyncDisposable
    {
        Task<ServiceResponse<Consent>> RequestClientLocation();
        Task<ServiceResponse<ApiResponse>> EnqueClient(Func<Progress, Task>? progressReport, bool Retry = false);
        Task<ServiceResponse<bool>> ConnectHub();

        Task SendMessage(string message, Guid? replyToMessageId = null);
        Task ReactToMessage(Guid messageId, string emoji);

        public void AssignMunipHandlers(
            Func<MunipChatMessage, Task> recieveMessageHandler,
            Func<ConnectMunipAck, Task> receiveCatchupHandler,
            Func<MunipReactionUpdate, Task> reactionHandler,
            Func<MunipPinnedMessages, Task> pinnedMessagesHandler,
            Func<MunipMessageDeleted, Task> messageDeletedHandler,
            Func<MunipChatError, Task> chatErrorHandler);
        public void SubscribeToDisconnect(Action<DisconnectedEventArgs> Action);
        public void SubscribeToReconnecting(Action<ReconnectingEventArgs> Action);
        public void SubscribeToReconnected(Action Reconnected);
        public void UnsubscribeAll();
    }

}
