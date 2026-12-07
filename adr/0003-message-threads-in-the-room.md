# ADR 0003: Render conversations as room threads

- Status: Proposed — lightweight implementation guide
- Date: 2026-12-07

## Context

The room currently positions each message independently. Replies should instead gather around their original message, making conversations readable without filling the room with separate bubbles. A top-level message means one without a reply parent; empty message bodies remain invalid.

## Proposed decision

Position one container per root message. Render its replies inside that container. Keep message timestamps and chronological data independent of visual placement.

Add `ChatThread.razor` and colocated CSS to own thread interaction. Reuse `ChatMessageBubble` for individual messages rather than making it responsible for the whole conversation. This is a focused change to the existing rendering stack, not a new frontend architecture.

### Interaction

- Show a reply-count icon on the root, including replies to replies in the same thread.
- Hover, tap or keyboard focus expands a preview of up to five replies. Start with the latest five, displayed chronologically; popularity ranking can follow once its rules are chosen.
- While expanded, allow scrolling through loaded replies in a bounded area. Hover must remain active while moving between the root and replies; touch needs an explicit toggle and keyboard users need an accessible expanded state and close action.
- New replies appear beneath the root inside its container with a short upward entrance animation. Mark their arrival when collapsed. Respect reduced-motion preferences.
- Keep the focused thread's room position stable. Do not let resize-driven placement move it away from the pointer. An expanded overlay above neighboring threads is acceptable initially; avoid re-packing the room on every scroll or animation frame.
- Do not force-scroll readers who are browsing older replies; show an unread/new-reply cue instead.

### Thread identity and lifetime

Resolve `ReplyToMessageId` recursively to the original root. A reply to a reply belongs to that same thread. Guard against missing parents and cycles; never silently promote an unresolved reply into a new root.

Track visual expiry at the root. A genuinely new reply extends that root's lifetime; expiring the root removes the entire thread from the room. Base activity on message timestamps, not the time catchup is rendered. Duplicate delivery, rerenders and history loading must not extend lifetime or replay entrance animations.

For this iteration, expiry means disappearing from the room, not deleting stored messages. Keep chronology for future retrieval. Duration, extension amount/cap, and whether focus temporarily postpones removal remain tuning decisions. Keep these rules centralized rather than scattered through components.

## Implementation map

Paths below are relative to `rustles_platform/rustles_platform.Client/`.

| File | Responsibility for this change |
| --- | --- |
| `Features/Chat/State/ChatMessages.cs` | Derive roots, descendants, reply counts and preview collections from the canonical message entries. Preserve chronological data. Extract a thread projection/state type only if this becomes unwieldy. |
| `Features/Chat/Components/ChatThread.razor` + CSS (new) | Root/reply composition, expansion, scroll area, reply indicator and arrival animation. |
| `Features/Chat/Components/ChatRoomCanvas.razor` | Render one thread per root; keep the root ID on the positioned wrapper. |
| `Features/Chat/Components/ChatMessageBubble.razor` | Continue rendering one message and emitting reaction/reply/moderation actions. |
| `Features/Chat/Chat.Events.cs` | Distinguish catchup from live arrivals, deduplicate IDs, and apply reply/deletion events to thread state. |
| `src/room/layout.ts` and `src/room/placement.ts` | Measure/place thread containers and preserve focused-thread position. |
| `Features/Chat/Components/ChatSpotlight.razor` | Reuse thread interaction for pinned roots, without rendering a second independent copy of the conversation. |

## Data boundary and consequences

Current backend catchup returns the latest 20 messages, not complete threads. Replies can arrive without their root; frontend grouping alone cannot solve this. Keep unresolved replies pending and define thread-aware root/history loading before claiming complete conversation browsing. Scrolling initially covers loaded replies only.

Root deletion should remove the thread from the visible room. Child deletion should remove that reply and update its count without losing unrelated replies. Existing server deletion clears reply references, so deletion behavior and event handling need explicit review before relying solely on reconstructed parent links. Pin changes must not duplicate or orphan a thread.

No database deletion, retention-policy change or backend contract migration is authorized by this rendering decision alone.

## First implementation slice

1. Group loaded messages by root and render `ChatThread` with a reply count.
2. Add latest-five expansion and bounded reply scrolling, including tap and keyboard controls.
3. Keep the focused container still; add new-reply animation and unread indication.
4. Add visual lifetime rules after grouping and event identity are reliable.
5. Address missing-root/history loading with a separate backend change.

Check nested replies, missing parents, duplicate delivery, catchup without animations, stable focus during resize, root/child deletion, pinned roots and mobile scrolling. Keep the implementation flexible; this ADR records the direction, not a requirement to build every interaction at once.
