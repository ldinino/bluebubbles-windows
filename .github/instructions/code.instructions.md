---
description: 'C# conventions and design rules'
applyTo: '**/*.cs'
---

# C# code

- File-scoped namespaces, nullable enabled, `_camelCase` private fields, no `this.`, `Async`
  suffix on async methods.
- Prefer the smallest change. No speculative options, single-caller abstractions or interfaces
  "for later". Search for an existing helper before writing one.
- One writer per cached entity: use `MessagePersistenceHelper`, `ChatFieldMerge` and
  `HandlePersistenceHelper`; don't copy server fields onto entities elsewhere.
- Put testable decisions in `BlueBubbles.Core` as pure functions; Core never references UI.
- Constructor injection; register services in `App.xaml.cs`.
- No silent `catch`: log with `AppLog` and a category. No `.Result` or
  `.GetAwaiter().GetResult()` on the UI thread. No `async void` outside event handlers.
- Delete dead code and unused `using`s; comment only non-obvious constraints.
- For a WinAppSDK or Windows SDK API not used here before, confirm it works without package
  identity and check WindowsAppSDK-Samples or WinUI-Gallery rather than guessing.
