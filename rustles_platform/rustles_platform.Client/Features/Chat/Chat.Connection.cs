using rustles_platform.Client.Features.Chat.State;
using QueueProgress = rustles_platform.Client.Features.Chat.Services.Api.Progress;

namespace rustles_platform.Client.Features.Chat;

public partial class Chat
{
    private async Task BootstrapExperienceAsync()
    {
        AttachConnectionObservers();
        Messages.Entries.Clear();
        Messages.Pinned.Clear();
        Messages.ReplyTarget = null;
        _queueProgress = null;
        Messages.SignedInAs = null;
        Messages.MunicipalityName = null;

        SetPhase(
            ChatPhase.RequestingLocation,
            "Requesting your location",
            "The municipality handshake starts with the browser. Once we have a real coordinate, the backend can resolve the room.",
            "Checking device access",
            "Waiting on the browser permission gate.");
        await InvokeAsync(StateHasChanged);

        var locationResult = await Service.RequestClientLocation();

        if (!locationResult.ContextValue.Consented)
        {
            SetPhase(
                ChatPhase.LocationDenied,
                "Location permission was denied",
                "This feature is intentionally locked behind device location, so the room can be assigned server-side without trusting the client to pick one.",
                "Permission blocked",
                "Reload the page and allow location access to continue.");
            await InvokeAsync(StateHasChanged);
            return;
        }

        if (!locationResult.ContextValue.Resolvable)
        {
            SetPhase(
                ChatPhase.Error,
                "We got consent but not coordinates",
                "The browser allowed the API, but the device did not provide a usable position. A stronger signal or a retry usually fixes it.",
                "Coordinate unresolved",
                "No municipality can be assigned until the browser yields real coordinates.");
            await InvokeAsync(StateHasChanged);
            return;
        }

        SetPhase(
            ChatPhase.Queueing,
            "Queueing municipality lookup",
            "Coordinates are on the wire. Rustles is resolving the municipality and preparing the room.",
            "Queued for resolution",
            "The platform is working through the first handshake.");
        await InvokeAsync(StateHasChanged);

        var queueResult = await Service.EnqueClient(HandleQueueProgressAsync, Retry: true);

        if (!queueResult.ContextValue.Enqued)
        {
            ApplyQueueFailure(queueResult.ContextValue.Resolution);
            await InvokeAsync(StateHasChanged);
            return;
        }

        SetPhase(
            ChatPhase.Connecting,
            "Opening the live channel",
            "Queueing succeeded. We are bringing up the SignalR connection now.",
            "Opening socket",
            "The room is almost live.");
        await InvokeAsync(StateHasChanged);

        Service.AssignMunipHandlers(
            HandleIncomingMessageAsync,
            HandleConnectAckAsync,
            HandleReactionUpdateAsync,
            HandlePinnedMessagesAsync,
            HandleMessageDeletedAsync,
            HandleChatErrorAsync);

        var connectionResult = await Service.ConnectHub();
        if (!connectionResult.ContextValue)
        {
            SetPhase(
                ChatPhase.Error,
                "The live channel did not come up",
                "Geolocation and queueing both worked, but the hub session itself refused to initialize.",
                "Connection failed",
                "A clean reload should be the next move.");
            await InvokeAsync(StateHasChanged);
            return;
        }

        SetPhase(
            ChatPhase.CatchingUp,
            "Channel open, waiting on room catchup",
            "The socket is established. We are waiting for the municipality assignment to push the room greeting and recent messages.",
            "Listening for room assignment",
            "The transcript will hydrate as soon as the server confirms the municipality.");
        await InvokeAsync(StateHasChanged);
    }

    private void AttachConnectionObservers()
    {
        if (_subscriptionsAttached)
            return;

        Service.SubscribeToDisconnect(args =>
        {
            _ = InvokeAsync(() =>
            {
                SetPhase(
                    ChatPhase.Disconnected,
                    "The room dropped offline",
                    $"The hub disconnected with reason '{args.Reason}'. Your transcript is still here, but sending is paused.",
                    "Disconnected",
                    "Automatic recovery is over. Reload to rejoin the municipality room.");
                StateHasChanged();
                return Task.CompletedTask;
            });
        });

        Service.SubscribeToReconnecting(args =>
        {
            _ = InvokeAsync(() =>
            {
                SetPhase(
                    ChatPhase.Reconnecting,
                    "Trying to stitch the room back together",
                    $"SignalR is reconnecting after {Math.Ceiling(args.TimeLapsed.TotalSeconds)} seconds away from the wire.",
                    "Reconnecting",
                    "The composer is paused until the hub returns.");
                StateHasChanged();
                return Task.CompletedTask;
            });
        });

        Service.SubscribeToReconnected(() =>
        {
            _ = InvokeAsync(() =>
            {
                SetPhase(
                    ChatPhase.Connected,
                    "Connection restored",
                    "The socket is back and the room is live again.",
                    "Live again",
                    "You can keep talking.");
                StateHasChanged();
                return Task.CompletedTask;
            });
        });

        _subscriptionsAttached = true;
    }

    private Task HandleQueueProgressAsync(QueueProgress progress)
    {
        _queueProgress = progress switch
        {
            QueueProgress.Retry30 => "High load detected. Backing off for roughly 30 seconds.",
            QueueProgress.Retry60 => "Still busy. Stretching the retry window to about 60 seconds.",
            QueueProgress.Retry120 => "Load is staying high. We are making one longer retry pass.",
            QueueProgress.Failed => "The retry ladder has been exhausted.",
            _ => "Retrying municipality assignment."
        };

        SetPhase(
            ChatPhase.QueueRetrying,
            "The resolver is under pressure",
            "We are still in the queue path, but the backend asked the client to back off instead of hammering the endpoint.",
            "Retrying queue request",
            _queueProgress);

        return InvokeAsync(StateHasChanged);
    }

}
