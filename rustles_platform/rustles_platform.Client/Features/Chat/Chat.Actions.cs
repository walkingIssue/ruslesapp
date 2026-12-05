namespace rustles_platform.Client.Features.Chat;

public partial class Chat
{
    private async Task SendDraftAsync()
    {
        if (!CanSend)
            return;

        _isSending = true;
        _connectionHint = "Delivering your message to the room.";
        var draft = _draft.Trim();

        try
        {
            await Service.SendMessage(draft, Messages.ReplyTarget?.MessageId);
            _draft = string.Empty;
            _chatNotice = null;
            Messages.ReplyTarget = null;
            _connectionHint = "Message handed off to the live hub.";
        }
        catch (Exception)
        {
            _chatNotice = "Your message could not be sent. Please try again.";
            _connectionHint = "Sending failed. If the room is reconnecting, give it a beat and try again.";
        }
        finally
        {
            _isSending = false;
            await InvokeAsync(StateHasChanged);
        }
    }

    private void ReloadExperience()
    {
        Navigation.NavigateTo(Navigation.Uri, forceLoad: true);
    }

    private async Task ReactToMessageAsync(Guid? messageId, string emoji)
    {
        if (messageId is null || string.IsNullOrWhiteSpace(emoji))
            return;

        try
        {
            await Service.ReactToMessage(messageId.Value, emoji);
        }
        catch
        {
            _connectionHint = "Reaction failed. The room may be reconnecting.";
            await InvokeAsync(StateHasChanged);
        }
    }

    private Task HandleReactionSelectedAsync(ChatReactionSelection selection)
    {
        return ReactToMessageAsync(selection.MessageId, selection.Emoji);
    }

    private void StartReply(ChatTranscriptEntry entry)
    {
        if (entry.MessageId is null)
            return;

        Messages.ReplyTarget = entry;
    }

    private void ClearReplyTarget()
    {
        Messages.ReplyTarget = null;
    }

    private void FocusReplyTarget(Guid? messageId)
    {
        Messages.SelectReply(messageId);
    }

    private async Task DeleteMessageAsync(ChatTranscriptEntry entry)
    {
        if (!_canModerate || entry.MessageId is null)
            return;

        await SendModerationRequestAsync(
            $"api/municipality-chat/moderation/messages/{entry.MessageId}/delete",
            "Message deleted.",
            entry.MessageId.Value);
    }

    private async Task BanAuthorAsync(ChatTranscriptEntry entry)
    {
        if (!_canModerate || entry.MessageId is null)
            return;

        await SendModerationRequestAsync(
            $"api/municipality-chat/moderation/messages/{entry.MessageId}/ban-author",
            "Message author banned.",
            null);
    }

    private async Task SendModerationRequestAsync(
        string path,
        string successMessage,
        Guid? locallyDeletedMessageId)
    {
        try
        {
            using var response = await Api.PostAsync(path, new ModerationRequest("Trusted tester action from chat."));
            if (!response.IsSuccessStatusCode)
            {
                _connectionHint = $"Moderation failed with HTTP {(int)response.StatusCode}.";
                await InvokeAsync(StateHasChanged);
                return;
            }

            if (locallyDeletedMessageId is not null)
                Messages.Remove(locallyDeletedMessageId.Value);

            _connectionHint = successMessage;
            await InvokeAsync(StateHasChanged);
        }
        catch
        {
            _connectionHint = "Moderation failed before the server could respond.";
            await InvokeAsync(StateHasChanged);
        }
    }

}
