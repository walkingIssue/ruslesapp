using rustles.contracts;
using rustles_platform.Client.Features.Chat.State;

namespace rustles_platform.Client.Features.Chat;

public partial class Chat
{
    private async Task HandleConnectAckAsync(ConnectMunipAck ack)
    {
        _isHydrating = true;
        Messages.SignedInAs = ack.UserName;
        Messages.MunicipalityName = ack.MunipName;

        SetPhase(
            ChatPhase.CatchingUp,
            "Municipality assigned",
            $"You were routed into {ack.MunipName}.",
            "Hydrating transcript",
            $"Recent room history from {ack.MunipName} is being folded into the chat.");

        Messages.Entries.Clear();

        foreach (var item in ack.Catchup)
            Messages.Entries.Add(Messages.FromMessage(item));

        Messages.Pinned.Clear();
        if (ack.PinnedMessages is not null)
            Messages.Pinned.AddRange(ack.PinnedMessages.Select(Messages.FromMessage));

        _isHydrating = false;

        SetPhase(
            ChatPhase.Connected,
            $"You are live in {ack.MunipName}",
            $"The catchup for {ack.MunipName} landed cleanly. New messages will stream directly into the transcript from here.",
            "Live",
            $"You are connected to the real {ack.MunipName} room now.");

        await InvokeAsync(StateHasChanged);
    }

    private async Task HandleIncomingMessageAsync(MunipChatMessage message)
    {
        Messages.Entries.Add(Messages.FromMessage(message));

        if (_phase is ChatPhase.CatchingUp or ChatPhase.Reconnecting or ChatPhase.Disconnected)
        {
            SetPhase(
                ChatPhase.Connected,
                "Messages are flowing again",
                "The transcript is receiving fresh room traffic.",
                "Live",
                "The municipality channel is active.");
        }

        await InvokeAsync(StateHasChanged);
    }

    private Task HandleReactionUpdateAsync(MunipReactionUpdate update)
    {
        Messages.React(update);
        return InvokeAsync(StateHasChanged);
    }

    private Task HandlePinnedMessagesAsync(MunipPinnedMessages pinnedMessages)
    {
        Messages.Pinned.Clear();
        Messages.Pinned.AddRange(pinnedMessages.Messages.Select(Messages.FromMessage));
        return InvokeAsync(StateHasChanged);
    }

    private Task HandleMessageDeletedAsync(MunipMessageDeleted deletion)
    {
        Messages.Remove(deletion.MessageId);
        return InvokeAsync(StateHasChanged);
    }

    private async Task HandleChatErrorAsync(MunipChatError error)
    {
        var errorText = error.ErrorMessage switch
        {
            ChatErrorMessage.clientDenied => "The server believes location access was denied or invalid for this session.",
            ChatErrorMessage.length => "That message was rejected because it did not fit the server-side length rules.",
            ChatErrorMessage.forbiddenSymbols => "The message was rejected for containing disallowed characters.",
            _ when error.Fault == ConnectionFault.OutofOrder => "The room reported an out-of-order connection problem.",
            _ => "The room reported a server-side chat error."
        };

        _connectionHint = errorText;
        _chatNotice = errorText;

        await InvokeAsync(StateHasChanged);
    }

}
