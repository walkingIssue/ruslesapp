using rustles_platform.Client.Features.Chat.State;
using rustles_platform.Client.Features.Chat.Services.Abstractions;

namespace rustles_platform.Client.Features.Chat;

public partial class Chat
{
    private void ApplyQueueFailure(ApiResolution resolution)
    {
        var (headline, detail, pulse, hint) = resolution switch
        {
            ApiResolution.Unauthorized => (
                "The API rejected the authenticated session",
                "The browser made it to the backend, but the server would not accept the user identity for this queue request.",
                "Authorization required",
                "Sign in again and retry."),
            ApiResolution.Highload => (
                "The resolver is saturated",
                "The municipality lookup service reported heavy load and could not finish the assignment in time.",
                "High load",
                "A reload will restart the queue flow."),
            ApiResolution.Malformed => (
                "The queue payload was rejected",
                "The request reached the backend, but the payload failed validation on the server side.",
                "Payload rejected",
                "You might be near a border or inside a large body of water which doesnt resolve to a municipality."),
            ApiResolution.Ratelimited => (
                "The queue path asked us to slow down",
                "The resolver refused to keep serving this client right now, which usually means a temporary cool-down.",
                "Rate limited",
                "Give it a little time, then try again."),
            ApiResolution.InternalError => (
                "The queue path blew up on the server",
                "This is the branch where the backend did something it really should not have done.",
                "Server error",
                "A reload is worth one attempt. After that, inspect the logs."),
            ApiResolution.NetworkError => (
                "The client could not reach Rustles",
                "The browser never completed the request cleanly, so this looks more like a network failure than an application failure.",
                "Network break",
                "Check connectivity and retry."),
            _ => (
                "The queue flow ended without a room",
                "Something failed in a way the client could not classify more precisely.",
                "Queue failed",
                "A clean reload is the safest next step.")
        };

        SetPhase(ChatPhase.QueueFailed, headline, detail, pulse, hint);
    }

    private void SetPhase(ChatPhase phase, string headline, string detail, string pulse, string hint)
    {
        _phase = phase;
        _headline = headline;
        _detail = detail;
        _connectionHint = hint;
    }

    private string GetPhaseLabel() => _phase switch
    {
        ChatPhase.RequestingLocation => "Finding you",
        ChatPhase.Queueing => "Queueing",
        ChatPhase.QueueRetrying => "Retrying",
        ChatPhase.Connecting => "Connecting",
        ChatPhase.CatchingUp => "Joining",
        ChatPhase.Connected => "Live",
        ChatPhase.Reconnecting => "Reconnecting",
        ChatPhase.Disconnected => "Offline",
        ChatPhase.LocationDenied => "Permission Needed",
        ChatPhase.QueueFailed => "Queue Failed",
        _ => "Error"
    };

    private string GetToneClass() => _phase switch
    {
        ChatPhase.Connected => "tone-live",
        ChatPhase.CatchingUp => "tone-warm",
        ChatPhase.QueueRetrying or ChatPhase.Reconnecting => "tone-amber",
        ChatPhase.LocationDenied or ChatPhase.QueueFailed or ChatPhase.Disconnected or ChatPhase.Error => "tone-danger",
        _ => "tone-calm"
    };

    private string GetComposerPlaceholder() => CanCompose
        ? string.IsNullOrWhiteSpace(Messages.MunicipalityName)
            ? "Write into the municipality room..."
            : $"Write into {Messages.MunicipalityName}..."
        : _phase switch
        {
            ChatPhase.Reconnecting => "Hold for reconnect before sending again...",
            ChatPhase.Disconnected => "The room is offline. Reload before sending...",
            ChatPhase.CatchingUp => "Catchup is still landing...",
            _ => "The composer unlocks when the room goes live..."
        };


}
