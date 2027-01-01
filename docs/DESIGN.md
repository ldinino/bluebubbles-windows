# BlueBubbles for Windows - Design

Architecture, data model and behavior of the client. Wire details live in
[PROTOCOL.md](PROTOCOL.md), which wins when the two differ. Hard rules live in
[copilot-instructions.md](../.github/copilot-instructions.md).

## Principles

- **Protocol: copy faithfully.** The server and the upstream Flutter client define what to send.
- **Architecture: build it right.** Don't port Flutter's structure, settings tangle or conditional
  logic; when it has complexity, ask whether the protocol needs it.
- **UX: be a Windows app.** Fluent 2, Mica, system theme, tray and toasts. No cross-platform
  imitation.
- **One path.** Private API only, one writer per cached entity, one source of truth (the server).

## Platform and distribution

- WinUI 3 (Windows App SDK), .NET 10, C#, CommunityToolkit.Mvvm. Windows 10 19041 or later.
- Unpackaged and self-contained, wrapped by Inno Setup (`installer/BlueBubbles.iss`): per-user,
  no UAC, installs to `%LocalAppData%\Programs\BlueBubbles` and upgrades in place. Unsigned, so
  first launch shows SmartScreen. x64 only.
- Single instance per exe path (`AppInstance` key, custom `Program.cs`).
- Local data lives in `%LOCALAPPDATA%\BlueBubbles`: `bluebubbles.db` (cache), `settings.json`,
  `credential.bin` (DPAPI server password), `attachments\` and `logs\`.

## Solution

| Project | Contents |
|---|---|
| `BlueBubbles.Core` | `Configuration`, `Data` (EF entities and context), `Models` (wire DTOs), `Services` (API, socket, sync, chats, messages, contacts, outgoing, discovery, updates), `Export`, `Diagnostics`, `Utils` |
| `BlueBubbles.Windows` | `Views` (with `Settings` and `Setup`), `ViewModels`, `Controls`, `Converters`, `Helpers`, `Services` (Windows-only: DPAPI, tray, badge, toasts, startup, theme) |
| `BlueBubbles.Windows.Tests` | xUnit; references Core only |

Layering is Views -> ViewModels -> Services -> Models. DI uses
`Microsoft.Extensions.DependencyInjection` in `App.xaml.cs`; services and most view models are
singletons. Socket and background work marshals to the UI thread.

Logic worth testing goes into Core as a pure decision (for example `ToastActivationRouter`,
`NotificationPolicy`, `SystemEventDescriber`, `DetailsParticipants`) and the view renders it.

Known portability debt: view models bind directly to wire DTOs (`Core/Models`).

## Data and sync

The SQLite cache is a disposable copy of server data, except for client-only fields that exist
nowhere else (pins, mute, archive, custom avatar, bookmarks, paging watermark; see
[field ownership](PROTOCOL.md#field-ownership)). The schema comes from `EnsureCreatedAsync`;
there are no migrations, and added columns are applied with `ALTER TABLE` in `SyncService`.

**Writers.** One per entity, in Core:

- Messages: `MessagePersistenceHelper` (`ApplyServerFields`; attachments via
  `SaveAttachmentsAsync`).
- Chats: `ChatFieldMerge` (`InsertFromServer`, `InsertForLiveMessage`,
  `ApplyServerOwnedFields`).
- Handles and participants: `HandlePersistenceHelper`.

**Announcements.** Message persistence raises `MessagesPersisted` with a `MessagePersistKind`;
`AffectsConversationList` is the single definition of whether a tile can change. The component
that owns the committed transaction raises the event.

**Convergence.** The server pushes no chat delete, and the ROWID delta misses edits, so:

- Full sync at setup, with progress.
- Incremental delta (after the last `originalROWID`, else by timestamp) at launch, on socket
  connect, on resume and on network change.
- Updated-since sweep for edits and unsends, gated by `message/count/updated`.
- `MessageWindowReconciler` treats a fetched window as authoritative for its range: rows the
  server omitted are soft-deleted, while un-acked local mutations are protected.
- Chat-list reconcile soft-deletes chats the server no longer lists. Any failed page aborts it,
  and an empty list counts only if `chat/count` agrees. It also runs every 60 s while the window
  is focused, on focus and on tray restore.
- A one-time heal runs after an upgrade that changes the sync model (`SyncModelVersion`).
- Older history pages in on scroll, up to `MaxSyncHistoryDays` (365).

## Connection

- Setup: Google sign-in (Firebase discovery) or manual URL and password
  ([server discovery](PROTOCOL.md#server-discovery)). The password is stored with DPAPI only.
- Socket states are Disconnected, Connecting, Connected and Error, shown in an `InfoBar`. The
  client owns reconnection (the library's is off): backoff from 5 s doubling to 60 s, refreshing
  the server URL from Firebase before each attempt (never from `https` to a non-`https` URL),
  plus a 30 s heartbeat ping.
- Optional "Use Local Connection" probes the server's reported LAN IPs on this PC's subnets and
  overrides the origin until the network changes.

## Sending

`OutgoingMessageService` is a single sequential queue: temp GUID (`temp-...`), optimistic bubble
and tile bump, optional send delay (0-10 s, cancellable), then `private-api`. Echoes are matched
by temp and server GUID to avoid duplicates. There is no durable outbox, so a send still queued
when the app exits is lost.

## UI

**Global:** Mica, custom title bar, theme resources only (no hard-coded colors), Fluent type
ramp, 4 px spacing grid, light, dark and high contrast, subtle motion, `SettingsCard` for
settings. UI strings are English literals; there is no localization.

**Shell:** two-column master-detail, not a hamburger app. Left pane 320 px (280-400 px,
draggable); single pane below 768 px. Ctrl+N new chat, Ctrl+F search, Escape closes the chat.
The last open chat is restored.

- **Conversation list:** search, pinned grid and tiles (avatar, name, time, preview, unread).
  Tile menu: Pin/Unpin, Mark as Read, Archive/Unarchive, Delete (server-side, confirmed).
- **Merged conversations:** 1:1 chats whose participant resolves to the same contact show as one
  thread (`ConversationMerger`, a client-only projection). Sends go to the most recent one.
- **Thread:** virtualized and bottom-anchored with date separators. Bubbles group into tail runs;
  group chats show sender names. Tapbacks (pills and picker), reply quotes with jump, edit
  ("Edited"), unsend placeholder, delete (server-side, confirmed), link preview cards (web links
  only, always naming the destination host; on demand for bare links), inline images, video and
  audio playback, fullscreen viewer. Group and system events are centred timeline lines, not
  bubbles. A photo with a caption is one message drawn as two bubbles, attachment first, because
  the server strips the position marker.
- **Opening files:** downloads carry the internet-zone mark. Every open goes through
  `ExternalFileOpener`, which shows risky types (`FileLaunchPolicy`) in their folder instead of
  launching them.
- **Composer:** multi-line, Enter to send (setting), Shift+Enter for a new line, photo and file
  staging, reply and edit bars, typing indicators, scheduled send (dashed pending bubbles; the
  server owns timing).
- **Chat details:** rename, mute, add and remove participants, group photo, leave, shared media.
- **New chat:** contact search, multiple recipients, iMessage availability check.
- **Contacts:** names and photos come only from an imported vCard, processed locally.

## Settings

A full-window view with a left `NavigationView`; changes save automatically
(`SettingsAutoSave`).

| Page | Contents |
|---|---|
| Connection | status, URL, fetch latest URL, proxy, LAN shortcut, vCard import |
| General | launch at sign-in, start minimized, minimize and close to tray |
| Notifications | unfocused chats, reactions, sound, unknown senders |
| Appearance | theme, colorful avatars, 24-hour time |
| Messaging | auto-download, send with Enter, delivery timestamps, send delay |
| Private API (only if the server reports it) | typing indicators, read receipts, manual mark-read |
| Server Management | info, statistics, restarts, server update, logs |
| Backup & Restore | settings backup on the server, conversation export |
| About | version, app update, diagnostics, reset app |

## Notifications, tray and badge

- A toast for every new message while the window is unfocused. When focused, never for the chat
  on screen; other chats notify, and the chat list does too if opted in (`NotificationPolicy`).
- Reaction toasts are optional, unknown senders can be filtered, and the sound is selectable.
- Message toast: reply box, Send, Love, Like, Mark as read. Reaction toast: Send, Mark as read.
  Mark as read does not raise the window.
- Cold-start and running-instance toast activation both deep-link to the chat.
- Tray menu Show / Settings / Quit; minimize-to-tray and close-to-tray; survives Explorer
  restarts.
- Unread count as a taskbar overlay icon (`ITaskbarList3`; the badge API needs package identity).
- Optional launch at sign-in, optionally minimized.

## Updates, diagnostics and export

- **Updater:** one GitHub `releases/latest` check per launch. It downloads only when the release
  publishes a SHA-256 digest, verifies before launching, allowlists hosts and uses its own
  `HttpClient` so server credentials never reach GitHub.
- **Logging:** `AppLog` files, a verbose toggle and a draw-timing rollup ("Perf Summary", also
  dumped on close). Never log secrets or personal data.
- **Export:** selected conversations as JSONL plus an optional readable transcript, with a
  manifest and deterministic filenames. It copies only already-cached attachments and reports
  history coverage honestly: unknown is not complete.
