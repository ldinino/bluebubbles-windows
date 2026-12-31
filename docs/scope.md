# Scope

Status: consolidated 2026-12-31 from the design spec, plan and punchlist; awaiting maintainer
review.

## Purpose

A native, first-class Windows client for a user's own BlueBubbles server: fast, reliable
iMessage on the desktop, at home on Windows 11. Free and non-commercial.

## In scope

- Messaging: text, attachments, tapbacks, replies, edit, unsend, delete, typing indicators, read
  state, scheduled send.
- Conversations: pin, archive, search, merged contacts, groups (create, rename, participants,
  photo, leave).
- Connection: Firebase discovery or manual URL, reconnect, LAN shortcut.
- Windows integration: toasts with actions, tray, taskbar badge, launch at sign-in, in-app
  updater, x64 installer.
- Conversation export for archival.

## Non-goals

- FaceTime and Find My (decided 2026-08-29). Answering never yields media (the server returns a
  browser link), and relayed cellular calls are indistinguishable from FaceTime Audio, so
  "Answer" could silently take a phone call on the Mac. Revisit only if upstream forwards the
  `is_conversation` flag.
- Code signing. The SmartScreen prompt is accepted.
- MSIX or Store packaging.
- AppleScript send paths.
- An app-side OTP "Copy code" button (the platform's job; see bugs B3).
- Server changes: this repository is a client only.

## Deferred

- Sticker and Digital Touch rendering, message and screen effects.
- ARM64 builds (blocked; roadmap S1).

## Acceptance criteria

A change is done when it is merged to `main` and:

- Core logic has tests that fail without the change.
- UI, resource, startup or build changes pass a full clean build and an actual launch.
- Visual, toast-click, tray and installer behavior has human verification before it is called
  verified.
- The hard rules in [copilot-instructions.md](../.github/copilot-instructions.md) hold.

## Open decisions

- **B2n:** should auto-download force-download iCloud-purged attachments on a 500?
  Recommendation: no, because the Mac would fetch photos nobody looked at. Middle ground: force
  only on full-screen open.
- **Send outbox:** a durable outbox (retry, survives a crash) was built and then deferred; it
  needs a live-server pass.
- **Localization:** the old instruction files required `.resw` for every string, but none exist.
  Adopt it or drop it.
- **Writing guide:** the maintainer's current guide is to be adapted in
  [WRITING-GUIDE.md](WRITING-GUIDE.md).
