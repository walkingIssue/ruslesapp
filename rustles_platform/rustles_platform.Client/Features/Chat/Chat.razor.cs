using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using rustles_platform.Client.Features.Chat.State;
using rustles_platform.Client.Features.Chat.Services.Abstractions;
using rustles_platform.Client.Shared.Http;

namespace rustles_platform.Client.Features.Chat;

public partial class Chat
{
    private ChatMessages Messages { get; } = new();
    [Inject] private IChatOrchestrator Service { get; set; } = null!;
    [Inject] private NavigationManager Navigation { get; set; } = null!;
    [Inject] private AuthenticatedApi Api { get; set; } = null!;
    [Inject] private AuthenticationStateProvider AuthenticationStateProvider { get; set; } = null!;


    private bool _started;
    private bool _subscriptionsAttached;
    private bool _isHydrating;
    private bool _isSending;
    private bool _canModerate;
    private string _draft = string.Empty;
    private string? _chatNotice;

    private ChatPhase _phase = ChatPhase.RequestingLocation;
    private string _headline = "Requesting your location";
    private string _detail = "The browser needs to hand us a real coordinate before anything else can move.";
    private string _connectionHint = "We have not opened the live room yet.";
    private string? _queueProgress;

    private bool HasLiveShell =>
        _phase is ChatPhase.CatchingUp
            or ChatPhase.Connected
            or ChatPhase.Reconnecting
            or ChatPhase.Disconnected;

    private bool CanCompose =>
        _phase == ChatPhase.Connected && !_isSending && !_isHydrating;

    private bool CanSend =>
        CanCompose && !string.IsNullOrWhiteSpace(_draft);

    private bool ShowRecoveryActions =>
        _phase is ChatPhase.LocationDenied or ChatPhase.QueueFailed or ChatPhase.Disconnected or ChatPhase.Error;


    protected override async Task OnInitializedAsync()
    {
        var authenticationState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
        _canModerate = authenticationState.User.IsInRole("TrustedTester");
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && !_started)
        {
            _started = true;
            await BootstrapExperienceAsync();
        }


    }

    public async ValueTask DisposeAsync()
    {
        await Service.DisposeAsync();
    }

    private sealed record ModerationRequest(string? Reason, DateTimeOffset? ExpiresAt = null);
}
