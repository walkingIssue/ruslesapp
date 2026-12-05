# Frontend

[File and type catalog](frontend-files.md) · [Account pages](account-files.md) · [Start here](README.md)

## Composition

The browser is Blazor WebAssembly. Server `Components/App.razor` selects rendering mode: chat runs interactively without prerendering; Identity account pages opt out of interactive routing and use server forms. Do not convert Identity forms to client event handlers: their cookies, antiforgery and redirects depend on HTTP requests.

`Routes.razor` owns authorized route rendering. `RedirectToLogin` preserves the return URL. `MainLayout` gives chat a full room and hamburger navigation; other client pages use the general shell. `NavMenu` is shared navigation, including the trusted-tester switch. Removing a link does not remove a route: Counter, Weather and Auth demo route files have been removed entirely.

The feature lives in `Features/Chat`. `Chat.razor` composes header, notices, spotlight, room canvas and composer. Its partial files separate lifecycle/DI (`Chat.razor.cs`), connection progression (`Chat.Connection`), incoming events (`Chat.Events`), user actions (`Chat.Actions`) and status copy (`Chat.Presentation`). These partials share one component instance; they are not independent services.

`ChatMessages` owns the transcript, pins and reply target. It updates reactions in both collections and clears a deleted reply target. Visible messages exclude system entries and pinned duplicates. The server still owns persistence and pin ranking. `ChatTranscriptEntry` adapts contracts into UI data. This state object does not call HTTP, JS or SignalR.

| Component | Owns | Receives / emits |
| --- | --- | --- |
| ChatMessageBubble | One message, reply preview, reaction controls, moderation menu | Entry + callbacks; no transport calls |
| ChatSpotlight | Prominent pinned messages | Pin entries → select reply |
| ChatRoomCanvas | Transcript DOM and layout observer lifecycle | Visible entries + callbacks; JS layout/disposal |
| ChatComposer | Draft input, reply preview, send state | Two-way value + send/cancel callbacks |
| TrustedTesterSwitch | Role-gated municipality override form | Authenticated HTTP request; server broadcasts new room acknowledgment |

CSS is colocated with the component. Shared room colors are custom properties on the feature shell. Avoid reaching into sibling component internals. `::deep` is reserved for deliberate child styling (notably Identity forms under AccountLayout).

## Services and lifetime

Client `Program.cs` registers scoped HttpClient (same-origin base address), AuthenticatedApi, HubConnectionBuilder, IGeolocation/Geolocation and IRustlesGeoApi/RustlesGeoApi. IChatOrchestrator/ChatOrchestrator and IChatSession/MunipSession are transient: each chat component owns a session and disposes it. In WASM, scoped services live for the browser app lifetime; do not put room-specific mutable transcript state in those services.

The orchestration sequence is browser consent → position queue HTTP → register hub handlers → start hub → receive assignment/catchup → allow sending. Assign handlers before starting the hub to avoid missing early events. Connection events marshal UI updates through `InvokeAsync`. Chat disposal unsubscribes and disposes the session. `AuthenticatedApi` centralizes POST antiforgery headers; callers own and dispose responses.

## Browser modules

`src/browser.ts` publishes the existing `RustlesGeo` and `RustlesChat` interop names. `src/location/geolocation.ts` translates the browser location API to a consent/result object. `src/room/placement.ts` is pure deterministic packing from message IDs and measured sizes; it knows nothing about the DOM. `layout.ts` measures bubbles, applies positions and manages ResizeObservers. The canvas grows vertically when required to avoid overlaps. Appended messages preserve prior placements when dimensions stay unchanged.

This implements scattered placement, not the full proposed attention/motion design. Reaction-driven drift, conversation freezing and history navigation remain product work; see [direction](../chat-room-direction.md). Keep chronology in message data even when visual order differs.

## Reuse rules

Put feature-specific code under its feature. Extract a shared service only when more than one caller needs its behavior (AuthenticatedApi serves queueing, moderation and tester tools). Keep transport contracts in `rustles.contracts`, not copied client DTOs. Presentational components receive data and callbacks. Move domain-independent algorithms out of JS interop so they can be tested without a browser. Prefer files under 350 lines; split by responsibility rather than arbitrary numbered partials. Account form code stays near its form unless a shared flow genuinely exists.

This organization follows [Microsoft component/code-behind guidance](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/?view=aspnetcore-10.0) and [CSS isolation](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/css-isolation?view=aspnetcore-10.0). Lint configuration follows [typescript-eslint flat configuration](https://typescript-eslint.io/getting-started/) and [Stylelint setup](https://stylelint.io/user-guide/get-started/).
