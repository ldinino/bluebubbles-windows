# Roadmap

Item IDs are stable; code comments cite them. Defect records are in [bugs.md](bugs.md).

## Release state

Latest release: **0.25.0** (`v0.25.0`, 2026-08-29). `main` is at 0.25.1, unreleased (SEC2).

## Next

1. **SEC2** Release 0.25.1; on hold by the maintainer (2026-12-31). The move to .NET 10 LTS is
   merged (PR 20, `c639adb`; 648 tests pass on `main`; Dependabot alerts 1 and 2 fixed). Until it
   ships, 0.25.0 installs stay on unsupported .NET 8 and System.Text.Json 10.0.8 (two high
   advisories). Before releasing: run a fresh dry run (its artifact lasts 7 days), install that
   Setup.exe over 0.25.0, and check settings, pins, mutes and toast click, reply and reaction.
2. **H3** Windows App SDK 2.0.1 -> 2.7.x (support requires the latest patch), with
   CommunityToolkit.WinUI 8.3 and Windows SDK BuildTools. 2.6.4 fixes the missing Insights
   resource DLL, so the vendored copy should go, which may unblock S1. Needs a toast-click check.
   Until then, do not merge a Dependabot group PR that bumps the Windows App SDK.
3. **B21, B20, B22** (launch sync and read state; see [bugs.md](bugs.md)). Fix B21 with or before
   B20.
4. Record the updater's first real run (U1). The 0.24.0 -> 0.25.0 hop (download, digest verify,
   launch, SmartScreen) has no recorded result. The SEC2 release is the next chance. Needs the
   maintainer.

## Ahead

**Features**

- **F2** Audio messages: record and send voice memos. Inbound audio already plays.
- **F4** Scheduled send: recurring schedules (wire format already supports
  `{ type: "recurring", interval, intervalType }`) and scheduling a reply (plumbed, no UI).

**Structure**

- **W2 (deferred):** wire DTOs double as the domain model (the real portability debt);
  `BackupSettingsPage` and `AboutSettingsPage` resolve services in constructors; `NewChatViewModel`
  and `SetupViewModel` hold `ISocketService` directly.
- **W1 (watch):** measure whether unlocked `SaveChangesAsync` calls actually collide before
  touching locking.
- **T1** Test gaps: some network and UI-thread services (for example `SocketService`,
  `FirebaseService`, `LinkPreviewService`) have no dedicated tests. Add seams when one regresses.

**Small follow-ups**

- **UX1:** copy pass to align existing strings with [WRITING-GUIDE.md](WRITING-GUIDE.md), starting
  with its copy-edit table. The unfocused-chats notification label and the setup-complete text are
  inaccurate, not just off-style (source read, 2026-12-31).
- **B10:** local add/remove participant refreshes from cache with no payload; check the details
  pane.
- **B12:** `OnNewMessageReceived` de-duplicates bubbles only, so a double-delivered group event
  could render twice; the tile preview may look odd when the newest row is a system event.
- **F6:** the export attachment-copy path is unverified against real cached photos.
- **B2g:** watch fast scrolling now that downloads follow the viewport.

**Hygiene and release**

- **H2:** decide which internal and agent docs to polish for public readers.
- **H4:** upgrades with no known advisory, deferred: SocketIOClient 4.x (wire behavior), xunit v3
  (2.x is deprecated), Inno Setup 6.7.4 (not yet in winget or Chocolatey) and 7.x.
- **S1** (stretch) ARM64: re-vendor `Microsoft.WindowsAppRuntime.Insights.Resource.dll` per RID
  and validate the installed build on real ARM hardware. `publish.ps1` blocks ARM64 until then.

## Done

| Release | Date | Contents |
|---|---|---|
| 0.25.0 | 2026-08-29 | W1b, W1c, W1a-2, W2, W3 (one writer per entity, transport cleanup, dead scaffolding, single announcer); B2b draw timing; B2c, B2n, B8, B10, B11, B12; F6 export; B2d, B9 closed by investigation |
| 0.24.0 | 2026-08-23 | B7 duplicate attachments; F5 toast actions; U1 in-app updater |
| 0.23.0 | 2026-08-13 | B1, B2 family, B4-B6; A1-A3 removed unused settings; W1a message writer; B3 won't fix |
| 0.22.5 | 2026-07-28 | SEC1 server password no longer written to `settings.json` |
| 0.21.0-0.21.2 | 2026-06 | B11-B19; F1 scheduled send; F3 taskbar badge; server-authoritative sync |
| 0.20.2-0.20.4 | 2026-06 | B1-B10 and DP1-DP5 |
| up to 0.20.1 | 2026-06 | original phased build (foundation through settings and polish), notifications, sync, avatars, in-app video, release workflow |
