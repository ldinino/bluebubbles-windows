---
description: 'xUnit conventions for the test project'
applyTo: 'BlueBubbles.Windows.Tests/**/*.cs'
---

# Tests

- xUnit with hand-written stubs; the project references `BlueBubbles.Core` only. Name tests
  `Method_Scenario_Expected`.
- Use `TestDbContextFactory`. Its awaits complete synchronously, so not awaiting a task does not
  reproduce a race.
- Extend a shared double (`MockApiService`, `MockChatsService`, `RecordingMessagesService`,
  `RecordingNotificationService`, `MockHandler` and the like) before writing another.
- To prove a queued processor did nothing, send a later event and await its effect.
- No fixed `Task.Delay` waits: use `Task.WhenAny(tcs.Task, Task.Delay(5000))`. CI runs Release.
- Logs are redirected by a `[ModuleInitializer]`; never touch the real `%LOCALAPPDATA%`.
- Invented data only.
- Add focused tests that fail without the change; don't chase coverage or test trivia. Never
  weaken an existing assertion.
- Run `dotnet test .\BlueBubbles.Windows.Tests\BlueBubbles.Windows.Tests.csproj -c Debug`, with
  `--filter "FullyQualifiedName~Name"` to narrow.
