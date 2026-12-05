namespace rustles_platform.Client.Features.Chat.State;

public enum ChatPhase
{
    RequestingLocation,
    Queueing,
    QueueRetrying,
    Connecting,
    CatchingUp,
    Connected,
    Reconnecting,
    Disconnected,
    LocationDenied,
    QueueFailed,
    Error
}
