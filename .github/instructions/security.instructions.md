---
description: 'Secrets, privacy and untrusted input'
applyTo: '**/*.cs'
---

# Security and privacy

- Secrets at rest only through DPAPI (`CredentialService`): never `PasswordVault`, never
  `settings.json`, never logs. Request URLs carry the server password, so never log them.
- **The maintainer's local cache is real personal data.** Reading
  `%LOCALAPPDATA%\BlueBubbles\bluebubbles.db` to settle a question is fine, but fixtures, samples
  and commit messages use invented values, and anything pasted into a PR, issue or report is
  redacted, chat titles and display names included. The repository is public; a PR body is as
  exposed as the code.
- Treat server, socket, link-preview and file content as untrusted. Never weaken TLS validation,
  and never pass unsanitized input to `Process.Start`.
- The updater verifies the SHA-256 digest before launching and uses its own `HttpClient`; keep
  server credentials and headers away from third-party hosts.
- The app ships unsigned; don't add signing or MSIX.
