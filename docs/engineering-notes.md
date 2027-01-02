# Engineering notes

Dated findings, decisions and verified gotchas. Notes are not scope approval or proof of
live-server or installed-app behavior. Wire behavior is in [PROTOCOL.md](PROTOCOL.md).

## Testing and evidence

- The test project references Core only. View-layer code is unreachable, not just untested;
  move decisions into Core (`ToastActivationRouter` is the model).
- `dotnet test` once ran a stale Core assembly after a mutation, so the mutant "survived"
  (2026-08-23). Build the mutated project explicitly; filter to the test and read its duration.
- In-memory SQLite awaits complete synchronously, so not awaiting a task does not reproduce a
  race. Snapshot before the call and assert on the snapshot (BUG-10).
- Fixed `Task.Delay` waits sized just above a production delay are the main flake source. Await
  `Task.WhenAny(tcs.Task, Task.Delay(5000))`; to prove a delay exists, assert nothing fired below
  it. CI runs Release; a Debug-only pass can still fail there (first 0.24.0 release attempt).
- A green test can be hollow through a too-kind fixture: a median test with 50 at both sorted and
  unsorted index 2; dedupe fixtures where a pre-filter masked the wrong identity; group payloads
  that always stated `hasUnreadMessage`.
- Characterize refactors against the pre-refactor code first, then mutate.
- Commit before mutating: `git checkout -- <file>` once destroyed an uncommitted refactor.
- Check the branch is the deliverable: a green run once included an uncommitted deletion.
- Never validate a pattern matcher with invented data (OTP: 9/10 invented strings, 4/6 real
  clusters).
- A throwaway xunit test with `Microsoft.Data.Sqlite` can read the real cache to settle data
  questions. Delete it afterwards and never copy values out.
- `PerfStats.Session` is process-wide: a test using the facade must `Session.Reset()` and restore
  `AppLog.MinLevel` in a `finally`.
- CryptoJS decryption has no integrity check: a wrong password passes PKCS7 padding about 1 time
  in 250 and returns noise. A test that expects a throw needs a fixed ciphertext (2027-01-01).
- To run many product-code breaks, gate each behind an environment variable in a disposable
  clone and loop `dotnet test --no-build`: one build per side, no stale-assembly risk
  (2027-01-01).

## Build and tooling

- Incremental XAML builds keep stale `.xbf`; only a full clean build is evidence for UI work.
- Debug builds are framework-dependent and use the installed Windows App Runtime (2.7.2 or
  later); `publish.ps1` output is self-contained.
- The app's Debug build loads no files from Visual Studio or the installed Windows SDK
  (diagnostic log, 2027-01-01; publish not logged, no clean machine tried). The maintainer does
  not use Visual Studio; the C++ tools, CMake and Windows SDK on the dev machine are for other
  work, so a passing build there does not show this project can do without them.
- Dependency shortlist for CHORE-8, not yet proven on a clean machine (2027-01-01): the .NET SDK
  from `global.json`; Windows App Runtime 2.7.2 or later (Debug runs only); Windows PowerShell
  5.1 or later; NuGet access; Inno Setup 6 for the installer (release CI pins 6.7.1); Git; `gh`
  for the PR workflow.
- Inno Setup copies over an old install and deletes nothing: a file dropped from the payload
  stays unless `[InstallDelete]` lists it. The in-app updater passes no arguments, so its wizard
  shows.
- Release manifests for 0.22.5 to 0.25.0 list two files that 0.25.1's does not: the 8.0
  `mscordaccore_*` DLL and the Insights resource DLL, both in `[InstallDelete]`. The 10.0
  `mscordaccore_*` name is not covered, so it will stay behind at the next runtime patch
  (2027-01-02).
- `UseArtifactsOutput` can drop XAML subfolder paths from `resources.pri`, so a green build
  crashes at launch (dotnet/sdk#53556, reported for UWP; closed, fix version not checked; read
  2027-01-02, not reproduced here). Compare resource names before relying on it.
- Deleting only `BlueBubbles.Core/obj` breaks the next app build with CS1705 (EF Core asset
  mismatch). Clean everything through `build-and-run.ps1`.
- `build-and-run.ps1` ends in `dotnet run`: killing the app makes the script exit 1, and it can
  exit 0 without the app staying up. Check for `Session start` with no `[ERROR]`, or `HasExited`.
- Windows PowerShell 5.1 `Get-Content`/`Set-Content` round-trips and `Add-Content` corrupt UTF-8.
- `[System.IO.File]` resolves relative paths against the process directory, not `Set-Location`.
- The VS Code terminal tool can drop a leading `cd`/`Set-Location`; put a statement first and
  print `$PWD.Path`.
- C# Dev Kit can add scratch projects to `BlueBubbles.Windows.slnx`; check `git status`.
- An edit to a file with unsaved editor changes can stay in the buffer; verify on disk.
- To launch a build without touching real data, start it with `USERPROFILE` pointing at an empty
  folder that contains `AppData\Local` and `AppData\Roaming` (verified on .NET 10, 2026-12-31).
  Toast registration still writes `HKCU\Software\Classes` keys for that exe path, and a
  `PushNotifications\Backup` entry under `HKCU\...\CurrentVersion`; remove them.
- UI Automation can drive the app from Windows PowerShell (list items support Invoke). The save
  picker is hosted by `PickerHost.exe` and lists real folders: read only the controls you need.
- `reg delete` given an empty path variable removes the parent key. Before deleting, check each
  path is non-empty and names your own leaf key (learned 2027-01-01). `publish.ps1` wipes `bin`,
  so resolve exe paths before running it.

## Platform facts (measured)

- Toasts allow 5 actions and 5 inputs independently; a reply box's Send button uses an action.
- Windows 11's OTP "Copy code" pill is outside the action budget and needs a code noun; our own
  button would appear twice (2026-08-11 sweeps).
- `BadgeUpdateManager` needs package identity. The badge uses `ITaskbarList3.SetOverlayIcon` with
  a GDI+ icon built via `CreateIconIndirect` (`Bitmap.GetHicon` drops alpha).
- `DecodePixelType.Logical` yields `PixelWidth = N * scale`; constrain media containers or images
  render too large.
- `ListViewBase` applies click selection after `ItemClick`; defer a deselect.
- `Window.Activated` is unreliable for focus here: missed at launch and bypassed by Win32 tray
  show.
- The WinRT clipboard works unpackaged (UI thread only).
- A self-contained publish on Windows App SDK 2.7.2 includes no
  `Microsoft.WindowsAppRuntime.Insights.Resource.dll`, and toast registration succeeds without it
  (microsoft/WindowsAppSDK#6725); on 2.0.1, removing it made registration fail. Toasts on the
  installed 0.25.1 build passed the maintainer's check (2027-01-01).
- Setting `ToggleSwitch.IsOn` in code raises `Toggled`, even in a page constructor (BUG-24).
- `Windows.Foundation.Uri` refuses some values `System.Uri` accepts (the property set or call
  throws `COMException`) and truncates at NUL (probed 2026-12-31).
- Server-scheduled sends are a server queue, not Apple's "Send Later"; the client is CRUD only.
- For unpackaged apps the single-instance key is hashed per exe path (WindowsAppSDK
  `ComputeAppId`), so a dev build runs beside the installed app and shares its data (source read,
  2026-12-31).
- A toast action on a closed app still shows the window: inherent to unpackaged
  single-instancing. Mark as read is local-only when the Private API is unavailable.

## Data facts (measured on a real cache, 2026-08-29)

- `MessageEntity.HasAttachments` is false even when attachment rows exist; use the navigation.
- `OldestSyncedMessageDate`: `0` reached the beginning, `>0` partial, `null` never paged (most
  chats). `FetchOlderMessagesFromServerAsync` treats `null` like `0`, so never read either as
  "complete".
- `LoadMessagesAsync` excludes associated messages; reactions need their own query.
- System events have `itemType != 0` and no text; type 2 carries `GroupTitle`.
- For human-readable JSON use `UnsafeRelaxedJsonEscaping`; the default escapes `+` and quotes.

## Decisions and history

- **2026-06-08, MSIX removed.** MSIX signing had broken toast activation. Removing
  `EnableMsixTooling` along with it made the installed app crash on launch (`0xc000027b`). It was
  restored, and `release.yml` now fails if `BlueBubbles.Windows.pri` is missing. The original
  verification built and published but never launched. A vendored Insights DLL, no longer
  needed, was removed in CHORE-3.
- **2026-08-11, no app-side OTP button** (maintainer). The objection is permanent ownership, not
  detector quality.
- **2026-08-23, no rewrite.** An architecture audit (at `34f439f`) found specific, measurable
  fragility (many writers per entity) and small portability debt (about 10 files). The fix was one
  writer per entity (REFACTOR-1). Do not reopen without new measurements, and do not quote audit
  counts as settled: its enumerations were repeatedly wrong.
- **2026-08-23,** a BUG-7 cache repair ran against the maintainer's live cache during an agent's
  build-and-run. Never run data repairs or migrations on live data before review.
- **2026-08-29,** BUG-8 deliberately over-signals: any pruned row reloads the list. Comparing the
  newest message before and after would cost two extra queries on every reconcile, so do not
  "optimize" it without new measurements.
- **2026-08-29,** FaceTime and Find My scaffolding deleted (REFACTOR-3), including the unused
  `imessage-aliases-removed` chain (a small revert if wanted).
- **2026-10-23,** a Windows rustpush feasibility audit (PR 18) was blocked: no reproducible
  Windows x64 input set. Its `imessage-win` branch was deleted 2026-12-31; the same files,
  `docs/NOTES.md` included, remain at `refs/pull/18/head`.
- **2026-12-31,** docs consolidated; `CLAUDE.md` replaced by `.github/copilot-instructions.md`;
  instruction files moved to `.github/instructions/` so Copilot loads them.
- **2026-12-31,** toolchain audit. 0.25.0 ships .NET 8.0.30 (its `coreclr.dll` hash matches that
  runtime pack) and SQLite 3.53.3, which is affected by CVE-2026-119371, -119372, -119373 and
  -145577 (fixed in 3.54.0). An earlier version of this note said no advisory was found; NuGet
  audit does not flag these, so check sqlite.org/cves.html as well. A self-contained publish
  bundles the runtime patch its SDK knows, so the SDK used in CI decides what users run; the
  runtime is not a declared package, so do not rely on package alerts to catch a stale one. SEC-2
  targets .NET 10, not 11: both end support on 2028-11-14, and 10 is LTS.
- **2026-12-31,** .NET 10 merged (PR 20). EF Core 10 sends each element of a `Contains` list as
  its own SQLite parameter and fails past 32,766 (`too many SQL variables`), so
  `BlueBubblesDbContext` keeps the single JSON parameter (`ParameterTranslationMode.Parameter`).
  EF 8 and EF 10 create identical schemas, and client-only fields seeded by EF 8 survived under
  EF 10 (invented data).
- **2026-12-31,** security review of `708790d` (SEC-3). The repository is public, so findings stay
  private until the release that fixes them ships. Checked clean: git history of all branches
  (invented fixtures only), NuGet audit, no TLS validation overrides, updater digest and host
  checks, bundled SQLite 3.54.0, vendored DLL signature.
- **2026-12-31,** the maintainer set a phased plan ([roadmap.md](roadmap.md)) with readable IDs and
  decided to remove archiving (CLEANUP-4).
- **2026-12-31,** maintainer: 0.25.1 is routine security patching, without detailed public
  disclosure; GitHub private vulnerability reporting stays off; phases 2 and 3 ship as 0.30.0.
- **2026-12-31,** the server (source on `master`) answers 401 to a request with no password and
  does not count it as a failed login; a wrong password is counted and can get the client a 429.
- **2027-01-01,** maintainer: 0.25.1 was routine maintenance, not a breach or incident, so it has
  no GitHub Security Advisory; `SECURITY.md` no longer promises one for every fix.
