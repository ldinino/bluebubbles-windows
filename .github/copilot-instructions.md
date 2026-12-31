# BlueBubbles for Windows

Repository-wide instructions for GitHub Copilot: hard rules and pointers only. Details live in
[`/docs`](../docs).

## What this is

A native **WinUI 3 (.NET 10, C#)** iMessage client for Windows, ported from the BlueBubbles
Flutter app. It talks only to a **BlueBubbles macOS server** over REST + Socket.IO; the server
bridges to iMessage. The repository is **public**.

Read tech facts from `BlueBubbles.Windows/BlueBubbles.Windows.csproj`, not from docs: target
framework, minimum Windows version, platforms and the single `<Version>`.

- `BlueBubbles.Core`: protocol, services, models, EF Core (SQLite) cache. No UI references.
- `BlueBubbles.Windows`: views, view models (CommunityToolkit.Mvvm), controls; custom
  `Program.cs` entry point for single-instancing.
- `BlueBubbles.Windows.Tests`: xUnit; references Core only.

Dependencies flow one way: Views -> ViewModels -> Services -> Models. Marshal socket events to
the UI thread.

## Hard rules

- **Ships unpackaged**: a self-contained publish wrapped by Inno Setup. No MSIX,
  `Package.appxmanifest` or signing certificate, and no package-identity APIs
  (`Package.Current`, `PasswordVault`, `Windows.ApplicationModel.StartupTask`,
  `Windows.Storage.ApplicationData.Current`); they throw. Use `CredentialService` (DPAPI),
  `StartupTaskService` (`HKCU\...\Run`), `SettingsService` (JSON), `AppInfo` and
  `Environment.GetFolderPath(LocalApplicationData)`.
- **Keep `<EnableMsixTooling>true</EnableMsixTooling>`.** Despite the name it stages
  `resources.pri`; without it the installed app crashes on launch (`0xc000027b`). A green build
  does not prove launch: run the exe after touching build or packaging config.
- **Private API is the only API.** Endpoints with a `method` field always get `"private-api"`;
  `message/multipart`, `message/react`, edit and unsend take no method field. No `apple-script`
  fallback and no enable booleans. `ServerPrivateAPI` is for capability warnings only.
- **The server is the source of truth; the cache has zero authority.** A mutation is not done
  until the server confirms it, and server changes (deletes included) apply locally. Chat upserts
  go through `ChatFieldMerge.ApplyServerOwnedFields`. A server payload never writes the
  client-only fields: `IsArchived`, `IsPinned`, `PinIndex`, `MuteType`, `MuteArgs`,
  `CustomAvatarPath`, `OldestSyncedMessageDate` and message `IsBookmarked`.
- **Async image loads in recycled containers need a generation counter**: clear the source and
  bump the counter before the await, then check it after.
- **Flutter is a protocol reference only** (`BlueBubblesApp/bluebubbles-app`): copy wire
  behavior, not architecture, settings or UX.
- **Publishing wipes `obj`/`bin` first** (incremental XAML builds keep stale `.xbf`; see
  `build-common.ps1`). `.ps1` files stay pure ASCII (PowerShell 5.1 misparses no-BOM UTF-8).
- **Never commit real data**: server URL or password, tokens, phone numbers, emails, names,
  message text, attachments or the cache database. Fixtures are invented.
- **Notification activation:** a toast click launches a new process that redirects to the
  primary via `AppInstance.RedirectActivationToAsync`. Keep the `AppInstance` from
  `FindOrRegisterForKey` in a `static` field (`Program.cs` `_keyInstance`), or toast clicks die
  silently. Deep-link through `ShellPage.OpenChat` -> `ConversationListPage.SelectChatByGuid`;
  setting `SelectedConversation` does not open a thread.

## Build, test, release

```powershell
./build-and-run.ps1            # clean build, tests, launch
./build-and-run.ps1 -Fast      # incremental; not valid after XAML edits
./publish.ps1                  # self-contained publish + installer -> dist\
dotnet test .\BlueBubbles.Windows.Tests\BlueBubbles.Windows.Tests.csproj -c Debug
```

Building needs the .NET SDK pinned in `global.json`. The only version is `<Version>` in the app
csproj: patch for a fix, minor for a small feature, major never without permission. Releases are
cut with the manual `release.yml` workflow (x64 only) and ship the CI build, with a body that
follows [release-notes.md](../docs/release-notes.md).

## Docs

| File | Holds |
|---|---|
| [DESIGN.md](../docs/DESIGN.md) | Architecture, data and sync model, UI and behavior |
| [PROTOCOL.md](../docs/PROTOCOL.md) | Server REST + Socket.IO contract as we use it |
| [scope.md](../docs/scope.md) | Scope, non-goals, acceptance criteria, open decisions |
| [roadmap.md](../docs/roadmap.md) | Next / Ahead / Done and release state |
| [bugs.md](../docs/bugs.md) | Defect records and regression evidence |
| [engineering-notes.md](../docs/engineering-notes.md) | Dated findings, decisions, verified gotchas |
| [WRITING-GUIDE.md](../docs/WRITING-GUIDE.md) | User-facing copy and UX writing |
| [release-notes.md](../docs/release-notes.md) | GitHub Release body format |

Update the relevant existing document; never create parallel notes or plan files. Who may edit
what is defined by the agents in [`.github/agents/`](agents).
