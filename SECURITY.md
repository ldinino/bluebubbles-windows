# Security Policy

This is an independent, non-commercial hobby project maintained by one person. It is **not**
affiliated with Apple, Microsoft, or the BlueBubbles team. There is no security team and no
guaranteed response window — but security reports are taken seriously and handled as a priority
over everything else on the roadmap.

## Supported versions

Only the **latest release** is supported. There are no backported fixes; the remedy for any
issue is always "update to the newest version."

| Version | Supported |
| ------- | --------- |
| Latest release | Yes |
| Anything older | No |

## Reporting a vulnerability

**Do not post the details of a security problem in public.**

[**Open an issue**](https://github.com/ldinino/bluebubbles-windows/issues/new) asking for a private
contact, with no details: no description of the problem, no steps and no logs. The maintainer
will reply with a way to send them privately.

Helpful things to send privately, if you have them: the affected version, what an attacker gains,
the steps to reproduce, and whether you want to be credited.

Please give a reasonable window to ship a fix before disclosing publicly. Fixes ship in a normal
release. Routine maintenance and hardening are not announced separately; a
[GitHub Security Advisory](https://github.com/ldinino/bluebubbles-windows/security/advisories) is
published when a breach or security incident calls for one.

## Scope

**In scope** — this Windows client: how it stores your server credentials, what it writes to disk
or to logs, how it talks to your BlueBubbles server, and the installer.

**Out of scope** — the [BlueBubbles macOS server](https://github.com/BlueBubblesApp/bluebubbles-server)
and the [BlueBubbles mobile app](https://github.com/BlueBubblesApp/bluebubbles-app); report those
to the BlueBubbles project. Also out of scope: the unsigned-binary SmartScreen prompt (a known,
documented consequence of not paying for a code-signing certificate — see [INSTALL.md](INSTALL.md))
and anything that requires an attacker to already have administrator rights on your PC.

## How this app stores your credentials

Your BlueBubbles server password is encrypted with **Windows DPAPI**
(`DataProtectionScope.CurrentUser`) and stored in `%LOCALAPPDATA%\BlueBubbles\credential.bin`.
It can only be decrypted by your Windows user account on that machine. It is **never** written to
`settings.json`, never written to the log files, and never included in a URL that gets logged.

Note that DPAPI protects the password from *other user accounts* on the same PC, not from malware
already running as *you*. Nothing on a desktop OS can protect a stored secret from that.

## Past advisories

- **[GHSA-7r7p-r4ph-w8m5](https://github.com/ldinino/bluebubbles-windows/security/advisories/GHSA-7r7p-r4ph-w8m5)**
  — *Server password stored in cleartext in `settings.json`*. Affects 0.19.4 through 0.22.4;
  **fixed in 0.22.5**, which removes the plaintext copy automatically. No users were affected:
  this repository and its releases were private for the entire lifetime of the affected versions
  and were made public only after the fix shipped. The old installers were taken down anyway, and
  the advisory published, so the record is complete.
