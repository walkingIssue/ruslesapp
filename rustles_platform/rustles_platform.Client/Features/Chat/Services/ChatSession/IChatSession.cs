using rustles.contracts;
using rustles_platform.Client.Features.Chat.Services.Api;

namespace rustles_platform.Client.Features.Chat.Services.ChatSession
{
    public enum ErrorType { Chat, Connection, SignIn, ClientGeoDenied, ServerGeoDenied }
    public enum DisconnectedReason { Network, RateLimited, PositionInvalid }
    public class DisconnectedEventArgs : EventArgs
    {
        public DisconnectedReason Reason { get; set; }
        public DisconnectedEventArgs(DisconnectedReason reason) : base()
        {
            Reason = reason;
        }
    }

    public class ReconnectingEventArgs : EventArgs
    {
        public TimeSpan TimeLapsed { get; set; }
        public int Attempts { get; set; }
        public const int MaxAttempts = 4;
        readonly TimeSpan MaxTimeBeforeDisconnect = TimeSpan.FromSeconds(32);
        public ReconnectingEventArgs(TimeSpan timelapsed)
        {
            TimeLapsed = timelapsed;
        }
    }

    public interface IChatSession : IAsyncDisposable
    {
        //Intializes the hub
        public Task InitializeUserSessionAsync(RustlesGeoResponse response);

        public void RegisterHandler(
            Func<MunipChatMessage, Task> OnMessge,
            Func<ConnectMunipAck, Task> OnConnect,
            Func<MunipReactionUpdate, Task> OnReaction,
            Func<MunipPinnedMessages, Task> OnPinnedMessages,
            Func<MunipMessageDeleted, Task> OnMessageDeleted,
            Func<MunipChatError, Task> error);

        public Task SendMessageAsync(MunipMessageRequest request);
        public Task ReactToMessageAsync(MunipReactionRequest request);

        public delegate void DisconnectedHandler(DisconnectedEventArgs eventArgs);
        public delegate void ReconnectedHandler();
        public delegate void ReconnectingHandler(ReconnectingEventArgs eventArgs);

        public event DisconnectedHandler? OnDisconnected;
        public event ReconnectedHandler? OnReconnected;
        public event ReconnectingHandler? Reconnecting;
    }


}
