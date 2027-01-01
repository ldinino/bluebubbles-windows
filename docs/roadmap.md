# Roadmap

Plan and status. Defect records are in [bugs.md](bugs.md).

**IDs** are a kind and a number: BUG, FEAT, SEC, TEST, DOC, CHORE, REFACTOR, CLEANUP, UX,
STRETCH. Numbers are never reused. Older code comments and commits use short forms with the same
numbers: `B7` is BUG-7, `F5` FEAT-5, `A2` CLEANUP-2, `W1` REFACTOR-1, `H3` CHORE-3, `T1`
TEST-1, `UX1` UX-1, `S1` STRETCH-1, `SEC2` SEC-2, and `U1` is the in-app updater.

**Every change** keeps the docs and [`.github/`](../.github) current.

## Pick up here

As of 2027-01-01. In a new Head Engineer chat, say "pick up from the roadmap".

1. SEC-2: SEC-3 and CHORE-3 are merged (`a1c7596`). The maintainer tests the installer from dry
   run 53155241369 (same code as `main`; expires 2027-01-08). If it passes, release 0.25.1.
2. Work down phase 1.

Private SEC-3 notes are on the maintainer's machine, not in the repo, under
`%USERPROFILE%\.copilot\session-state\`: `d32ac4bc-955a-472f-bdd2-547acbcdb426\files\` (brief and
review), `1eca4514-7ce1-453d-8fde-b5f78aa9fe80\files\sec-3-handoff.md` and
`ddceab45-5a6b-477e-b9b1-c9b48e3e6fec\files\sec-3-merge.md` (what to record after 0.25.1 ships,
and an open decision).

## Release state

Latest release: **0.25.0** (`v0.25.0`, 2026-08-29). `main` is at 0.25.1, unreleased.

| Next releases | Contents |
|---|---|
| 0.25.1 | Phase 1 security update: .NET 10, security fixes and toolchain update (all merged) |
| 0.30.0 | Phases 2 and 3 (requested as "0.3"; 0.3.0 would sort below 0.25.1, so agreed as 0.30.0) |

## Phase 0: branch pruning

- **CHORE-5** Done 2026-12-31. Local has only `main`, one worktree, no stashes. Deleted
  `imessage-win` and closed Dependabot PR 19 (obsolete). The one other remote branch is Dependabot
  PR 21's: superseded by CHORE-3, do not merge.

## Phase 1: security update (0.25.1) and project hygiene

In working order. Only SEC-2 is left before 0.25.1.

1. **SEC-3** Done 2026-12-31 (PR 22). Security review fixes: 758/758 Debug and Release, clean
   build, and in-app checks on invented data. Routine patching: public text stays brief and
   findings stay out of the repo.
2. **CHORE-3** Done 2027-01-01 (PR 23). Windows App SDK 2.7.2, CommunityToolkit.WinUI 8.3, SDK
   BuildTools, vendored Insights DLL removed (upgrades delete it) and release workflow hardening.
   Clean build, 758/758, dry run, launches and a simulated toast activation. A real toast click
   and the installer upgrade are checked under SEC-2. The `publish_release=true` job has never
   run.
3. **SEC-2** Release 0.25.1 (maintainer, 2026-12-31: the hardening and the toolchain update ship
   together). Until then 0.25.0 installs stay on unsupported .NET 8 and System.Text.Json 10.0.8
   (two high advisories). Before releasing, install the dry-run Setup.exe over 0.25.0 and check:
   - upgrade: settings, pins and mutes survive, and
     `Microsoft.WindowsAppRuntime.Insights.Resource.dll` and `mscordaccore_amd64_amd64_8.0.*.dll`
     are gone from the install folder;
   - toasts: click with the app running and closed, reply and react;
   - tray, taskbar badge, and light, dark and high contrast;
   - Google sign-in with a real account, a link card and a text link, opening a video, audio
     file, PDF and an image from a thread, completing a save, and the local connection at home.

   Record the updater's first real run (the 0.24.0 -> 0.25.0 hop has no recorded result).
4. **TEST-2** Evaluate the tests and condense what we don't need.
5. **CHORE-6** Remove Claude Code remnants.
6. **CHORE-7** Check the dev machine's installed dependencies; uninstall what the project doesn't
   need, after the maintainer approves the list.
7. **CHORE-8** Clone and build on any machine: drop unneeded local files (`.TRASH/`), commit what
   is needed, document the dependency shortlist.
8. **CHORE-9** Review the build, build-and-run and publish scripts with the updated toolchain:
   clear, portable, consistent, secure, one-click, and documented where not one-click. Also stop
   upgrades keeping files a newer payload dropped: the versioned `mscordaccore` DLL stays behind
   at each .NET patch.
9. **REFACTOR-4** Organize folders (source, tests, core, debug builds) and update scripts,
   dependencies and docs. Move short IDs in code, script and workflow comments to the new form.
10. **DOC-1** One build and install document, replacing INSTALL.md.
11. **DOC-2** Merge WRITING-GUIDE.md and release-notes.md.
12. **DOC-3** Merge scope.md, DESIGN.md and PROTOCOL.md.
13. **DOC-4** Readable IDs. Done in the docs 2026-12-31; comments follow with REFACTOR-4.

## Phase 2: fixtures, README, logging, settings, sync (0.30.0)

- **FEAT-7** Reusable fixture mode with invented data, for debugging and hero shots. It needs its
  own data folder: dev builds share `%LOCALAPPDATA%\BlueBubbles` with the installed app.
- **DOC-5** Rewrite the README for users, with hero shots, following the writing guide. Today it
  is far too dense and developer-minded.
- **FEAT-8** Better, opt-in logging; better server log retrieval (find out whether debug logs can
  be enabled or parsed remotely).
- **CLEANUP-4** Clean up settings and remove the archive feature (archived chats must reappear in
  the list). No persistent notices that cannot be dismissed (Backup export and Private API pages).
- **REFACTOR-5** Threading and conversation list: performance, flicker, BUG-23.
- **REFACTOR-6** Database: drift after long periods forces resyncs. Remote delete sync-down and
  true-ups. Includes BUG-21, BUG-20 (fix BUG-21 with or before it) and BUG-22.

## Phase 3: attachments, look and feel (0.30.0)

- **FEAT-9** Attachment UX: copy and paste, drag and drop, videos, preview labels, thread grid
  history.
- **UX-2** Chrome, responsiveness, frame rate, resource use and bubble appearance (color, shape,
  texture and finish, spacing).
- **BUG-24** LAN detection fails in setup and when switching connection method in Settings. Also
  takes the SEC-3 leftovers (private notes).
- **UX-3** Whole-project UX pass, including the UX-1 copy pass.
- **BUG-25** Avatars look crunchy when scaled down and flicker on first render.
- **BUG-26** Context menu is offset from the pointer on short sent messages.
- **FEAT-10** Unread badges: check them, and see whether Windows can draw them without changing
  packaging or signing (`BadgeUpdateManager` needs package identity).

## Backlog (no phase)

- **FEAT-2** Audio messages: record and send voice memos. Inbound audio already plays.
- **FEAT-4** Scheduled send: recurring schedules (wire format already supports
  `{ type: "recurring", interval, intervalType }`) and scheduling a reply (plumbed, no UI).
- **REFACTOR-2** (deferred) Wire DTOs double as the domain model (the real portability debt);
  `BackupSettingsPage` and `AboutSettingsPage` resolve services in constructors;
  `NewChatViewModel` and `SetupViewModel` hold `ISocketService` directly.
- **REFACTOR-1** (watch) Measure whether unlocked `SaveChangesAsync` calls actually collide before
  touching locking.
- **TEST-1** Some network and UI-thread services (for example `SocketService`, `FirebaseService`,
  `LinkPreviewService`) have no dedicated tests. Add seams when one regresses.
- **UX-1** Align existing strings with [WRITING-GUIDE.md](WRITING-GUIDE.md), starting with its
  copy-edit table. The unfocused-chats notification label and the setup-complete text are
  inaccurate, not just off-style (source read, 2026-12-31).
- **CHORE-2** Decide which internal and agent docs to polish for public readers.
- **CHORE-4** Upgrades with no known advisory: SocketIOClient 4.x (wire behavior), xunit v3 (2.x
  is deprecated), Inno Setup 6.7.4 (not yet in winget or Chocolatey) and 7.x.
- **CHORE-10** Reference only the Windows App SDK component packages the app uses. The 2.7.2
  metapackage adds AI and Search binaries the app does not call (installer about 4 MB larger in a
  local build).
- **STRETCH-1** ARM64: validate the installed build on real ARM hardware. `publish.ps1` blocks
  ARM64 until then.

Follow-ups on closed work:

- **BUG-10** Local add or remove participant refreshes from cache with no payload; check the
  details pane.
- **BUG-12** `OnNewMessageReceived` de-duplicates bubbles only, so a double-delivered group event
  could render twice; the tile preview may look odd when the newest row is a system event.
- **FEAT-6** The export attachment-copy path is unverified against real cached photos.
- **BUG-2g** Watch fast scrolling now that downloads follow the viewport.

## Done

| Release | Date | Contents |
|---|---|---|
| 0.25.0 | 2026-08-29 | REFACTOR-1b, 1c, 1a-2, 2, 3 (one writer per entity, transport cleanup, dead scaffolding, single announcer); BUG-2b draw timing; BUG-2c, 2n, 8, 10, 11, 12; FEAT-6 export; BUG-2d, 9 closed by investigation |
| 0.24.0 | 2026-08-23 | BUG-7 duplicate attachments; FEAT-5 toast actions; in-app updater |
| 0.23.0 | 2026-08-13 | BUG-1, BUG-2 family, BUG-4 to 6; CLEANUP-1 to 3 removed unused settings; REFACTOR-1a message writer; BUG-3 won't fix |
| 0.22.5 | 2026-07-28 | SEC-1 server password no longer written to `settings.json` |
| 0.21.0-0.21.2 | 2026-06 | BUG-11 to 19 (earlier numbering); FEAT-1 scheduled send; FEAT-3 taskbar badge; server-authoritative sync |
| 0.20.2-0.20.4 | 2026-06 | BUG-1 to 10 (earlier numbering) and DP1-DP5 |
| up to 0.20.1 | 2026-06 | original phased build (foundation through settings and polish), notifications, sync, avatars, in-app video, release workflow |
