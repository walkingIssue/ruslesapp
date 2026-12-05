using rustles.contracts;
using rustles_platform.Client.Features.Chat;
using rustles_platform.Client.Features.Chat.State;

namespace rustles_platform.tests.Services;

public sealed class ChatMessagesTests
{
    [Fact]
    public void Pinning_hides_duplicate_and_deleting_clears_reply_and_pin()
    {
        var state = new ChatMessages();
        var entry = new ChatTranscriptEntry(ChatEntryKind.Message, "Mira", "Hello", MessageId: Guid.NewGuid());
        state.Entries.Add(entry);
        state.Pinned.Add(entry);
        state.SelectReply(entry.MessageId);
        Assert.Empty(state.Visible);
        Assert.Equal(entry, state.ReplyTarget);
        state.Remove(entry.MessageId!.Value);
        Assert.Empty(state.Entries);
        Assert.Empty(state.Pinned);
        Assert.Null(state.ReplyTarget);
    }

    [Fact]
    public void Reactions_update_both_room_and_spotlight()
    {
        var state = new ChatMessages();
        var id = Guid.NewGuid();
        var entry = new ChatTranscriptEntry(ChatEntryKind.Message, "Mira", "Hello", MessageId: id);
        state.Entries.Add(entry);
        state.Pinned.Add(entry);
        state.React(new MunipReactionUpdate(id, [new MunipReactionSummary("❤️", 3)]));
        Assert.Equal(3, Assert.Single(state.Entries[0].Reactions!).Count);
        Assert.Equal(3, Assert.Single(state.Pinned[0].Reactions!).Count);
    }
}
