using rustles.contracts;

namespace rustles_platform.Client.Features.Chat.State;

public sealed class ChatMessages
{
    public List<ChatTranscriptEntry> Entries { get; } = [];
    public List<ChatTranscriptEntry> Pinned { get; } = [];
    public ChatTranscriptEntry? ReplyTarget { get; set; }
    public string? SignedInAs { get; set; }
    public string? MunicipalityName { get; set; }
    public IEnumerable<ChatTranscriptEntry> Visible => Entries.Where(entry =>
        entry.Kind == ChatEntryKind.Message && !Pinned.Any(pin => pin.MessageId == entry.MessageId));

    public ChatTranscriptEntry FromMessage(MunipChatMessage message) => new(
        string.Equals(message.DisplayName, "rustles", StringComparison.OrdinalIgnoreCase)
            ? ChatEntryKind.System : ChatEntryKind.Message,
        message.DisplayName, message.Message, message.SentAt,
        string.Equals(message.DisplayName, SignedInAs, StringComparison.Ordinal),
        message.MessageId, message.ReplyToMessageId, message.ReplyToDisplayName,
        message.ReplyToPreview, message.Reactions ?? [], message.IsPinned);

    public void React(MunipReactionUpdate update)
    {
        Update(Entries, update);
        Update(Pinned, update);
    }

    public void Remove(Guid messageId)
    {
        Entries.RemoveAll(entry => entry.MessageId == messageId);
        Pinned.RemoveAll(entry => entry.MessageId == messageId);
        if (ReplyTarget?.MessageId == messageId) ReplyTarget = null;
    }

    public void SelectReply(Guid? messageId)
    {
        if (messageId is null) return;
        ReplyTarget = Entries.FirstOrDefault(entry => entry.MessageId == messageId)
            ?? Pinned.FirstOrDefault(entry => entry.MessageId == messageId);
    }

    private static void Update(List<ChatTranscriptEntry> entries, MunipReactionUpdate update)
    {
        var index = entries.FindIndex(entry => entry.MessageId == update.MessageId);
        if (index >= 0) entries[index] = entries[index] with { Reactions = update.Reactions };
    }
}
