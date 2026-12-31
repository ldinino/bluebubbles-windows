# Bugs

Defect records and the evidence that closed them. Code comments that cite `PUNCHLIST <id>` or a
bare ID refer to entries here or in [roadmap.md](roadmap.md). The full investigation text is in
git history (`docs/PUNCHLIST.md` and `docs/PUNCHLIST-ARCHIVE.md`, removed 2026-12-31).

**IDs:** older releases reused numbers, so entries are grouped by series. Never reuse an ID; the
next new bug is **B23**.

## Open and watching

### B20: the one-time sync heal runs on every launch
`SettingsService` neither saves nor loads `SyncModelVersion` or `LastUpdatedSync`, so every launch
runs a full sync. That sync also restarts the updated-since watermark at "now", so an edit or unsend
made while the app was closed is picked up only if it is in a chat's newest 100 messages. Source
read, 2026-12-31; PR 20 reports the heal in 42 of 42 logged .NET 8 sessions. Fix B21 with or before
it.

### B21: the launch full sync and the socket-connect delta can collide
Only delta against delta is guarded (`_isIncrementalSyncing`). Both can insert the same new
message; the full sync then fails that chat with `UNIQUE constraint failed: Messages.Guid` and
skips its window reconcile and paging watermark. B20's every-launch heal is what retries it today.
Missing guard: source read, 2026-12-31. PR 20 reports the forced interleaving failing on EF 8 and
EF 10 alike.

### B22: restoring the last chat marks it read without focus
`OnSelectedConversationChanged` calls `MarkChatReadAsync` with no focus check, and launch restores
the last chat, so a start-minimized sign-in launch would likely send a read receipt. Source read,
2026-12-31; not reproduced.

### B2j: four avatar decodes are discarded per launch
Deliberate. Two queued relayouts 10-20 ms apart defeat the one-tick coalescer. Closing it needs
in-flight tracking across three fields on the recycled path, where a wrong face would show.
Reopen only if the remaining 21% of decode work matters.

### B2k: idle avatar relayouts
One sighting (`gen=13` in 90 s idle), then two clean non-reproductions. Do not hunt it without a
new sighting; the `avatar.relayout.by:<names>` rollup bucket will name the trigger.

### B2m: slow avatar decodes, not yet repeatable
Totals of 6530, 6096 and 3939 ms per launch across three captures. Find what varies (visible
chats, contacts, OS file cache) before optimizing against it. `Loaded`-triggered relayouts are
25-46% of the total.

### B9: photo doubling (closed, not reproducible)
Closed on field evidence across several machines. If photos double again, first check Class B:
two real server rows for the same file with distinct `OriginalRowId`s (41 such groups exist).
The fix would be server-side, not another client identity rule. Still unexplained: the Class A
duplicates (B7) began abruptly at `OriginalRowId` 9022 (2026-06-08).

## Fixed: 0.23.0-0.25.0 series

| ID | Defect and fix | Regression evidence |
|---|---|---|
| B1 | New and updated messages never reached the conversation list: six event-contract breaks | `UpdateMessage_ReturnsOwningChatGuid_NotJustTheFirstChat` |
| B2 | Inbound images never rendered: the live save path wrote no attachment rows. One writer (`SaveAttachmentsAsync`) | `MessagesServiceTests` (B2); confirmed live 2026-08-11 |
| B2a | Verbose logging was dead code; restored, off by default | |
| B2b | UI behavior could not be measured: added draw timing (`Core/Diagnostics`) | `DurationSeries_MedianOfOddCountIsTheMiddleSample`, `Facade_IsInertWhileVerboseLoggingIsOff` |
| B2c | `GetMessagesByGuidsAsync` omitted `.Include(Attachments)` (latent) | `GetMessagesByGuids_IncludesAttachments` |
| B2d | Not a bug: `_renderedContentForVm` deliberately survives `Unloaded`; nulling it brings back flicker | |
| B2e | Removed temporary `[attach-diag]` tracing | |
| B2f | Attachment images decoded twice: `_loadingMediaPath` guard. 10 starts / 5 stranded -> 4 / 0 | log counts |
| B2g | Images decoded oldest-first: download on container realization | cold-cache log measurement |
| B2h | Avatars decoded twice: `OnLoaded` queues the relayout. Discarded decodes 50% -> 21% | log counts |
| B2i | `build-common.ps1` crashed with exactly one running instance (`@($procs).Count`) | reproduced before fix |
| B2n | Failed attachment downloads were never logged (cause: iCloud purge 500; UI already offers Retry) | |
| B3 | **Won't fix:** no OTP "Copy code" button. Windows covers most cases; owning a detector is the objection | |
| B4 | `OnChatUpdated` was `async void` with an unthrottled reload | |
| B5 | Tests wrote to the real log folder: `[ModuleInitializer]` redirect | `AppLogRedirectTests` |
| B6 | `chat-updated` events never persisted. Also: absent `hasUnreadMessage` must mean "no opinion" | `ChatUpdate_WithASilentPayload_KeepsTheStoredUnreadFlag` |
| B7 | Photos rendered twice: identity is `(MessageId, OriginalRowId)`; cache repair pass | `Collapse_MessageWithBothADuplicateAndADistinctRow_CollapsesOnlyTheDuplicate` |
| B8 | Deleting the newest message left a stale list preview | `DeleteMessage_AnnouncesAListAffectingKind`, `FullSync_WindowReconcile_AnnouncesServerTrueUp`; human-verified |
| B10 | Details pane raced persistence on participant changes: prefer the payload (`DetailsParticipants`) | `Resolve_ReusesCachedEntity_ForKnownAddress`; human-verified |
| B11 | Reply previews of attachment-only messages read "Message" (`HasAttachments` is always false) | covered by `MessagePreview` tests; wiring untested (view layer) |
| B12 | Group and system events drew as empty bubbles: centred timeline line | `NonZeroGroupActionTypeAloneIsASystemEvent`; human-verified, including paging |

Also fixed in 0.23.0-0.25.0 by structure work: W1b found that a payload naming a participant twice
threw on a composite key (`PayloadNamingTheSameParticipantTwice_LinksItOnce`); W1c closed two chat
insert paths that skipped server fields.

## Fixed: earlier series (0.19.4-0.22.5)

- **SEC1** (0.22.5): server password persisted in cleartext in `settings.json`; migrated to DPAPI
  (GHSA-7r7p-r4ph-w8m5). `SettingsServiceTests`.
- **B17-B19** (0.21.2): client-only pin/mute/archive wiped by sync (B17); remote edits and deletes
  never synced (B18); delete reconcile only at launch (B19). `SyncServiceTests`,
  `MessagesServiceTests`.
- **B16** (0.21.1): chats deleted elsewhere never disappeared; chat-list reconcile with
  mass-wipe guards. `SyncServiceTests`.
- **B11-B15** (0.21.0): reset left stale caches (B11); scroll-to-bottom button stuck (B12); sent
  image vanished, now seeded into the cache under the server GUID (**B13**); blank preview for
  attachment-only message (**B14**); tray icon lost after Explorer restart (B15).
- **B10** (0.20.4): drafting to a deleted chat failed silently; falls back to `chat/new`.
- **B5-B9** (0.20.4): deselect highlight; deletes now server-first; new-chat "To" text; stacked
  new-chat pages; composer placeholder by service.
- **DP1-DP5** (0.20.3) and **B1-B4** (0.20.2): contact reload blanking, preview hero race, silent
  `catch`es, tooltip, Back clicks, avatar flicker, installer not closing the app.
- **N1**: the selected chat never notified while the window was unfocused (`NotificationPolicy`).
- **S1/S3** (sync reliability, not roadmap S1): long-idle chats missed by a 7-day floor.
  `SyncServiceTests`.
- **AT2**: in-app video playback with external fallback; no bundled decoders.
