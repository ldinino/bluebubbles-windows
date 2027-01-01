# Bugs

Defect records and the evidence that closed them. Code comments cite short forms (`B7`,
`PUNCHLIST B7`), which are BUG-7 here; ID kinds are listed in [roadmap.md](roadmap.md). The full
investigation text is in git history (`docs/PUNCHLIST.md` and `docs/PUNCHLIST-ARCHIVE.md`,
removed 2026-12-31).

**IDs:** releases before 0.23.0 reused numbers, so entries are grouped by series. Never reuse an
ID; the next new bug is **BUG-31**.

## Open and watching

### BUG-23: deleting a conversation leaves it open
The list updates but the conversation stays selected and readable, so it looks as if nothing was
deleted. Reported by the maintainer, 2026-12-31; not yet reproduced or traced.

### BUG-24: LAN detection fails in setup and when switching method
It does not work in first-run setup, or in Settings when changing connection method. Reported by
the maintainer, 2026-12-31. Deferred to a later release (maintainer, 2027-01-01).

**Settings, reproduced 2027-01-01** (0.25.1 Debug build, throwaway profile): with "Use Local
Connection" on, opening Settings saves an empty port and stays on "Probing local network..." with
a disabled "Testing..." button. `ConnectionSettingsPage` sets the toggle before it fills the port
box, so `Toggled` copies the empty box into the settings and runs a test before the page listens
for the result. From source: that test also drops the local connection, and the next launch falls
back to port 1234, losing a custom one. The page code is unchanged since 0.25.0. The setup half is
not yet traced.

### BUG-25: avatars look crunchy and flicker
Scaled-down avatars look jagged, and they flicker on first render. Reported by the maintainer,
2026-12-31; not yet reproduced or traced.

### BUG-26: context menu offset on short sent messages
The menu opens skewed from the pointer. Reported by the maintainer, 2026-12-31; not yet
reproduced or traced.

### BUG-27: a failed reply from a toast disappears without a trace
A toast reply goes straight to `OutgoingMessageService`, so there is no bubble to mark as failed,
nothing is logged and the chat's toasts are already cleared. The typed text is lost. Reproduced
2027-01-01 with no server configured, using a simulated activation.

### BUG-28: the About page hangs the app
Reported by the maintainer on 0.25.x, 2027-01-01: opening Settings > About hangs the app, and so
does checking for updates there.

Reproduced 2027-01-01 (0.25.1 Debug build, throwaway profile): with about 290 log lines and About
open, each new line freezes the window for about 1 s, and an update check writes a line. With a
near-empty log nothing stalled, and opening About stayed quick in both cases. From source:
`AboutSettingsPage` rewrites its whole log `TextBox` for every line, and
`SettingsViewModel.LogText` grows for the whole session, past the 500-line `AppLog` cap.

### BUG-29: a chat that fails to open fails again at every launch
The last open chat is restored at launch, so anything that goes wrong while opening it repeats
until that chat changes. In 0.25.0 certain message content closed the app this way (fixed in
0.25.1, SEC-3); the restore itself is unchanged. Source read and the 0.25.1 audit, 2026-12-31.

### BUG-30: a message with hundreds of addresses renders very slowly
About 40 s, roughly 15 s of it even without links. Measured in the 0.25.1 audit, 2026-12-31; not
retested.

### BUG-20: the one-time sync heal runs on every launch
`SettingsService` neither saves nor loads `SyncModelVersion` or `LastUpdatedSync`, so every launch
runs a full sync. That sync also restarts the updated-since watermark at "now", so an edit or unsend
made while the app was closed is picked up only if it is in a chat's newest 100 messages. Source
read, 2026-12-31; PR 20 reports the heal in 42 of 42 logged .NET 8 sessions. Fix BUG-21 with or
before it.

### BUG-21: the launch full sync and the socket-connect delta can collide
Only delta against delta is guarded (`_isIncrementalSyncing`). Both can insert the same new
message; the full sync then fails that chat with `UNIQUE constraint failed: Messages.Guid` and
skips its window reconcile and paging watermark. BUG-20's every-launch heal is what retries it
today. Missing guard: source read, 2026-12-31. PR 20 reports the forced interleaving failing on
EF 8 and EF 10 alike.

### BUG-22: restoring the last chat marks it read without focus
`OnSelectedConversationChanged` calls `MarkChatReadAsync` with no focus check, and launch restores
the last chat, so a start-minimized sign-in launch would likely send a read receipt. Source read,
2026-12-31; not reproduced.

### BUG-2j: four avatar decodes are discarded per launch
Deliberate. Two queued relayouts 10-20 ms apart defeat the one-tick coalescer. Closing it needs
in-flight tracking across three fields on the recycled path, where a wrong face would show.
Reopen only if the remaining 21% of decode work matters.

### BUG-2k: idle avatar relayouts
One sighting (`gen=13` in 90 s idle), then two clean non-reproductions. Do not hunt it without a
new sighting; the `avatar.relayout.by:<names>` rollup bucket will name the trigger.

### BUG-2m: slow avatar decodes, not yet repeatable
Totals of 6530, 6096 and 3939 ms per launch across three captures. Find what varies (visible
chats, contacts, OS file cache) before optimizing against it. `Loaded`-triggered relayouts are
25-46% of the total.

### BUG-9: photo doubling (closed, not reproducible)
Closed on field evidence across several machines. If photos double again, first check Class B:
two real server rows for the same file with distinct `OriginalRowId`s (41 such groups exist).
The fix would be server-side, not another client identity rule. Still unexplained: the Class A
duplicates (BUG-7) began abruptly at `OriginalRowId` 9022 (2026-06-08).

## Fixed: 0.23.0-0.25.0 series

| ID | Defect and fix | Regression evidence |
|---|---|---|
| BUG-1 | New and updated messages never reached the conversation list: six event-contract breaks | `UpdateMessage_ReturnsOwningChatGuid_NotJustTheFirstChat` |
| BUG-2 | Inbound images never rendered: the live save path wrote no attachment rows. One writer (`SaveAttachmentsAsync`) | `MessagesServiceTests` (BUG-2); confirmed live 2026-08-11 |
| BUG-2a | Verbose logging was dead code; restored, off by default | |
| BUG-2b | UI behavior could not be measured: added draw timing (`Core/Diagnostics`) | `DurationSeries_MedianOfOddCountIsTheMiddleSample`, `Facade_IsInertWhileVerboseLoggingIsOff` |
| BUG-2c | `GetMessagesByGuidsAsync` omitted `.Include(Attachments)` (latent) | `GetMessagesByGuids_IncludesAttachments` |
| BUG-2d | Not a bug: `_renderedContentForVm` deliberately survives `Unloaded`; nulling it brings back flicker | |
| BUG-2e | Removed temporary `[attach-diag]` tracing | |
| BUG-2f | Attachment images decoded twice: `_loadingMediaPath` guard. 10 starts / 5 stranded -> 4 / 0 | log counts |
| BUG-2g | Images decoded oldest-first: download on container realization | cold-cache log measurement |
| BUG-2h | Avatars decoded twice: `OnLoaded` queues the relayout. Discarded decodes 50% -> 21% | log counts |
| BUG-2i | `build-common.ps1` crashed with exactly one running instance (`@($procs).Count`) | reproduced before fix |
| BUG-2n | Failed attachment downloads were never logged (cause: iCloud purge 500; UI already offers Retry) | |
| BUG-3 | **Won't fix:** no OTP "Copy code" button. Windows covers most cases; owning a detector is the objection | |
| BUG-4 | `OnChatUpdated` was `async void` with an unthrottled reload | |
| BUG-5 | Tests wrote to the real log folder: `[ModuleInitializer]` redirect | `AppLogRedirectTests` |
| BUG-6 | `chat-updated` events never persisted. Also: absent `hasUnreadMessage` must mean "no opinion" | `ChatUpdate_WithASilentPayload_KeepsTheStoredUnreadFlag` |
| BUG-7 | Photos rendered twice: identity is `(MessageId, OriginalRowId)`; cache repair pass | `Collapse_MessageWithBothADuplicateAndADistinctRow_CollapsesOnlyTheDuplicate` |
| BUG-8 | Deleting the newest message left a stale list preview | `DeleteMessage_AnnouncesAListAffectingKind`, `FullSync_WindowReconcile_AnnouncesServerTrueUp`; human-verified |
| BUG-10 | Details pane raced persistence on participant changes: prefer the payload (`DetailsParticipants`) | `Resolve_ReusesCachedEntity_ForKnownAddress`; human-verified |
| BUG-11 | Reply previews of attachment-only messages read "Message" (`HasAttachments` is always false) | covered by `MessagePreview` tests; wiring untested (view layer) |
| BUG-12 | Group and system events drew as empty bubbles: centred timeline line | `NonZeroGroupActionTypeAloneIsASystemEvent`; human-verified, including paging |

Also fixed in 0.23.0-0.25.0 by structure work: REFACTOR-1b found that a payload naming a
participant twice threw on a composite key
(`PayloadNamingTheSameParticipantTwice_LinksItOnce`); REFACTOR-1c closed two chat insert paths
that skipped server fields.

## Fixed: earlier series (0.19.4-0.22.5)

- **SEC-1** (0.22.5): server password persisted in cleartext in `settings.json`; migrated to DPAPI
  (GHSA-7r7p-r4ph-w8m5). `SettingsServiceTests`.
- **BUG-17 to 19** (0.21.2): client-only pin/mute/archive wiped by sync (BUG-17); remote edits and
  deletes never synced (BUG-18); delete reconcile only at launch (BUG-19). `SyncServiceTests`,
  `MessagesServiceTests`.
- **BUG-16** (0.21.1): chats deleted elsewhere never disappeared; chat-list reconcile with
  mass-wipe guards. `SyncServiceTests`.
- **BUG-11 to 15** (0.21.0): reset left stale caches (BUG-11); scroll-to-bottom button stuck
  (BUG-12); sent image vanished, now seeded into the cache under the server GUID (**BUG-13**);
  blank preview for attachment-only message (**BUG-14**); tray icon lost after Explorer restart
  (BUG-15).
- **BUG-10** (0.20.4): drafting to a deleted chat failed silently; falls back to `chat/new`.
- **BUG-5 to 9** (0.20.4): deselect highlight; deletes now server-first; new-chat "To" text;
  stacked new-chat pages; composer placeholder by service.
- **DP1-DP5** (0.20.3) and **BUG-1 to 4** (0.20.2): contact reload blanking, preview hero race,
  silent `catch`es, tooltip, Back clicks, avatar flicker, installer not closing the app.
- **N1**: the selected chat never notified while the window was unfocused (`NotificationPolicy`).
- **S1/S3** (sync reliability, not STRETCH-1): long-idle chats missed by a 7-day floor.
  `SyncServiceTests`.
- **AT2**: in-app video playback with external fallback; no bundled decoders.
