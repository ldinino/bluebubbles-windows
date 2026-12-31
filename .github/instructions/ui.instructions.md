---
description: 'WinUI 3 views and view models: bindings, theming, recycling, accessibility'
applyTo: '**/*.xaml, BlueBubbles.Windows/**/*.cs'
---

# WinUI UI

- Prefer `x:Bind`. MVVM with CommunityToolkit (`ObservableObject`, `[ObservableProperty]`,
  `[RelayCommand]`).
- Theme resources only, no hard-coded colors; light, dark and high contrast must work. Fluent
  type ramp and 4 px spacing.
- Long lists virtualize (`ListView`); heavy work stays off the UI thread; marshal with
  `DispatcherQueue`.
- Async image loads in recycled containers: null the source and bump a generation counter before
  the await, then check it after.
- Icon-only controls need `AutomationProperties.Name`; actions stay keyboard-reachable; never
  rely on color alone.
- Strings are English literals (no `.resw` today). Format dates and times culture-aware and
  honor the 24-hour setting.
- A XAML change is proven only by a clean `./build-and-run.ps1` plus a launch; incremental builds
  keep stale `.xbf`. Visual checks are human-only.
