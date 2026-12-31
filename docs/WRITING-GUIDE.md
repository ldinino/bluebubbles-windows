# Writing and interface guide

**Adopted 2026-12-31** from the maintainer's reusable writing guide. The shared standards are
unchanged. The project appendix was written for this client and awaits maintainer review.

[DESIGN.md](DESIGN.md) | [PROTOCOL.md](PROTOCOL.md) | [scope.md](scope.md) | [roadmap.md](roadmap.md) | [engineering-notes.md](engineering-notes.md) | [bugs.md](bugs.md) | [release-notes.md](release-notes.md)

The shared writing standards below are reusable. Replace the project appendix when adopting
this guide elsewhere. Examples illustrate writing choices, not promises about a product.

## Scope

Apply this guide to words intended for users: interface labels, help, alerts, status
messages, tutorials, setup instructions, user-facing README sections, release notes,
and notices about bugs or security incidents. Explanations beside user-editable settings
are help text and belong in scope.

Code comments and engineering communication are out of scope. That includes design
records, developer diagnostics, API documentation, build instructions, code reviews,
and internal task reports. Apply the guide only to user-facing portions of mixed documents.
Do not change literal commands or input syntax for style.

## Voice

Be clear, courteous, and restrained. Friendliness comes from useful information and
respect for the reader's time. The reader does not need to notice the writer.

- Say what the product does, what happened, or what the person can do next.
- Use ordinary, natural English. Contractions are welcome when they sound natural.
- Keep enough detail to make the message useful. A short familiar term can be sufficient;
  a necessary explanation should not be cut merely to reduce the word count.
- Avoid conversational padding, rhetorical questions, exaggerated enthusiasm, and vague
  reassurance. Avoid "just" or "simply" when they make light of the effort involved.
- Prefer concrete descriptions to claims such as "seamless," "powerful," or "intuitive."
  Name the benefit rather than telling the reader how to feel about it.
- Judge the whole passage. Repeated sentence patterns, elaborate transitions, unnecessary
  asides, and repeated conclusions can make correct sentences feel stilted.

Product information, help, and release notes are straightforward by default. Humor is an
occasional exception for low-stakes places, such as loading text. It must not obscure a
problem, imply unconfirmed progress, or make fun of the reader. Avoid humor in failures,
recovery instructions, or security notices.

## Tasks and terminology

Organize documentation around what people want to accomplish. Explain how to complete
a task, not every capability or internal component in the product. Give prerequisites
before the step that needs them and mention consequences before an irreversible action.

Use the same names in the interface and documentation. Use familiar terminology without
explaining it repeatedly. Define a necessary, unfamiliar term on first use; add a glossary
when there are enough specialized terms to make one useful.

Documentation is part of the product, not a repair for a confusing interface. Flag an
unclear control for improvement rather than accepting more help text as the permanent fix.

## Write for the situation

### Product information

State what the product does, who it is for, and relevant requirements. Distinguish current
capabilities from plans and limitations. Avoid sales language in setup or usage instructions.

### Labels and instructions

Name commands with direct verbs, such as "Save" or "Print." Name settings and choices
consistently. Preserve established interface labels when documenting an existing product.

For instructions, usually give the goal and then the action: "To resize the window,
drag its corner." Prefer active voice when it makes the instruction clearer. Passive
voice is not forbidden; "The document could not be saved" puts the affected item first.

### Help and unavailable controls

Answer the question the person is likely to have at that point. Explain a control's
effect, necessary conditions, or a distinction that its label cannot convey. Do not
repeat the label in a longer sentence.

When an action is unavailable, explain the relevant current condition. "Select some
text before using Copy" is more useful than "This command is unavailable." If a label
or brief statement is sufficient, leave it brief.

Use examples for unfamiliar input and easily confused choices. Put an optional hint on
a separate line at the end. Include only useful hints, not obscure features or a list of tips.

### Errors and recovery

Explain what failed, the known cause when useful, and a practical next step. Include
the affected document, location, or operation when that helps identify the problem.
For example:

> "Notes" could not be saved because the disk "Work" is full. Try saving to another disk.

Use that shape when the facts support it, not as a mandatory template. Do not guess at
causes or promise that data is safe without evidence. Distinguish unsaved changes from
lost data and a failed action from a partially completed one.

Give a relevant, available next step, not an automatic recommendation to restart or retry.
State any risk of discarding settings or data before the instruction. Do not blame the
person. An apology may be appropriate, but it does not replace an explanation.

### Release notes and incident notices

Release notes describe what changed and what it means for the user. Make required action,
compatibility changes, and limitations easy to find. Avoid jokes, victory announcements,
and stories about the development process.

For serious bugs and security incidents, lead with the impact and required action. Identify
affected versions or users when known. Separate facts from ongoing investigation. State
what a fix addresses and any remaining risk. Provide dated updates for an ongoing incident.
Do not minimize the problem, speculate about causes, or offer unsupported assurances.

## Mechanics and layout

- Use American spelling. Use sentence case for prose headings and new labels unless the
  product's established conventions require otherwise. Match proper names and existing
  on-screen labels exactly.
- Start complete messages with a capital letter and end them with appropriate punctuation.
  Labels and short fragments usually do not need a final period. Keep similar lists parallel.
- Use a colon after a complete list introduction, such as `Choose a format:`. Omit it
  when the choices complete the sentence, such as `Draw each line with` followed by
  `A pencil` or `A brush`. The punctuation follows the grammar, not the layout.
- An em dash must earn its place. Use it for a meaningful interruption, an aside, or
  deliberate emphasis. Use a comma, colon, parentheses, or a separate sentence when that
  is the more natural construction. Do not use dashes to join unrelated thoughts or
  manufacture drama. Do not mechanically replace every dash with another punctuation mark;
  revise the sentence. Several dashes close together are a reason to reread, not a quota.
- Use a real em dash when the display supports it, not two hyphens as a substitute. If the
  display cannot render it reliably, recast the sentence. Preserve hyphens in literal input.
- Use "please" for a courteous request, not automatically in every instruction. Avoid
  unnecessary exclamation marks and all-capital emphasis.
- Review text as it appears together: a popup, a group of settings, or a whole section.
  Several good sentences can still make an unnecessary or overwhelming block.
- Break lines and paragraphs at meaningful boundaries. Keep compact help readable without
  stretching across the screen. Do not depend on the line wrapping of one window size.
- Use emphasis to make a small number of terms or actions easier to find, not to decorate
  sentences. Where formatting is unavailable, use structure and spacing. Never sacrifice
  a necessary warning to make text fit.

## Editing examples

These are alternatives, not phrases to paste into every situation.

| Less useful | Prefer | Reason |
| --- | --- | --- |
| The operation has completed successfully. | Changes saved. | Name the result. |
| Simply click the Save button in order to save your changes. | Click Save to save your changes. | Remove padding and the claim that the task is easy. |
| This feature provides the ability to export documents in PDF format. | You can export documents as PDFs. | Use a direct description. |
| Copy is currently unavailable. | Select some text before using Copy. | Explain the relevant condition and action. |
| Something went wrong. Don't worry! | The file could not be opened. | Give the known failure; add a useful cause or next step if one is known. |

## Review checklist

- Does this passage answer a useful question or help complete a task? Does it need to exist?
- Are the claims correct for the current product and the current state?
- Do names match the interface, and are unfamiliar terms explained where needed?
- Are the result, important consequence, and next step clear where relevant?
- Can padding be removed without losing meaning? Does the sentence sound natural aloud?
- Does each aside, joke, and em dash contribute enough to keep?
- Is the whole block readable in its intended setting, including longer names and messages?
- Would someone facing a failure or risk get useful information without having to find it
  underneath reassurance, humor, or an account of the team's effort?

## Reference

The primary reference is Apple's classic [Macintosh Human Interface Guidelines,
Chapter 11: Language](https://dev.os9.ca/techpubs/mac/HIGuidelines/HIGuidelines-226.html).
Use its task orientation, consistent terminology, and practical treatment of messages
as references, not its historical product details as instructions for another platform.
This guide is an adaptation of those principles and the agreed reference samples below,
not a reproduction of Apple's guidelines or a requirement to imitate an individual author.

## Project appendix: BlueBubbles for Windows

### Audience and terminology

Write for someone using iMessage on a Windows 10 or 11 PC through a BlueBubbles server on their
own Mac. Assume they know how to use a messaging app and that they, or someone helping them, set
up the server. Do not assume they know about sockets, Firebase projects, message GUIDs, or how
the local cache works.

Use these names consistently across the interface and user documentation:

- **BlueBubbles for Windows** for the product in documentation, release notes, and About.
  **BlueBubbles** is enough elsewhere in the app.
- **BlueBubbles server** for the software on the Mac, then **the server**. **Your Mac** is the
  computer it runs on; **this PC** is the one running the app.
- **Conversation** for a thread with one person or a group, and **group** when the difference
  matters. Some existing labels say "chat"; use "conversation" in new copy.
- **Reaction** for a tapback.
- **Reply**, **Edit**, **Undo send**, and **Delete** for message commands. Undo send retracts a
  message you sent. Delete does not retract it from the other person.
- **Send later** for the command and **scheduled message** for the result.
- **Pin**, **Archive**, **Mute**, and **Leave group** for conversation commands.
- **Export** for saving conversations to files on this PC, and **backup** only for settings saved
  to the server. An export cannot be imported.
- **Notification**, not "toast," and **system tray** for the notification area.
- **Private API** only where it affects what the person can do. It is the server's own name for
  the feature.

Keep implementation terms out of ordinary interface copy:

- Do not show GUIDs, row IDs, Apple item types, socket events, or internal terms such as
  "fallback avatar" in labels, descriptions, or the thread. Exception: Connection, Server
  Management, and the diagnostic log may show addresses, ports, versions, and error details that
  the person needs to fix a problem.
- Do not use an exception message as the whole explanation. Say what failed in plain words, then
  keep any technical detail after it or in the log.
- Write for a PC: "click" or "select," not "tap."

### Selected voice samples

These are tone references. Those marked *(proposed)* are not in the product yet.

- **Product information:** "Send and receive iMessages from your PC through a BlueBubbles server
  on your Mac." *(proposed)*
- **Status:** "Syncing new messages…"
- **Empty state:** "Select a conversation to start messaging"
- **Error and recovery:** "This attachment isn't on the Mac yet. Retry to pull it down from
  iCloud."
- **Consequence before acting:** "The message won't be sent and its text will be discarded."
- **Limitation:** "Exports contain only what this PC has already downloaded"
- **Unavailable action:** "Scheduled messages can't include attachments. Remove the attachment to
  send later." *(proposed)*
- **Independence notice:** "Independent, non-commercial project. Not affiliated with Apple,
  Microsoft, or the BlueBubbles team."

### Copy edits for current surfaces

Found in source on 2026-12-31. This is a sample, not a full audit. Tests assert some of these
strings, so change the tests with them.

| Current wording | Prefer | Reason |
| --- | --- | --- |
| Notify for messages in unfocused chats | Notify while no conversation is open, described as "Applies only while BlueBubbles is the active window." | The switch controls only that case, not messages in other conversations. |
| Show a toast when someone reacts to a message | Show a notification when someone reacts to a message | "Toast" is a developer term. |
| Download incoming media automatically instead of on tap | Download attachments automatically instead of waiting for a click | Drop the touch wording. The setting covers files too. |
| Tint fallback avatars with a per-contact color | Give contacts without a photo their own color | Say what the person sees. |
| Your messages have been synced and you're ready to go. | Your recent messages are ready. Scroll back in a conversation to load older ones. | Setup fetches up to 100 messages per conversation, not the whole history. |
| This will delete all local data … This cannot be undone. | Keep the warning and add: "Pins, mutes, and archived conversations exist only on this PC and won't come back." | Name what the server cannot restore. |
| Failed to rename group | Couldn't rename the group. Check the server connection and try again. | Say what failed and what to do next. |
| Unrecognised system event from Sam (itemType 4, groupActionType 0). | Unrecognized system event from Sam. | American spelling. Field numbers belong in the diagnostic log. |
| Me left the conversation. *(export transcript)* | You left the conversation. | "Me" is the export's sender label, not the subject of a sentence. The thread already says "You". |
| Checksum verification FAILED - nothing was run | The download didn't match its checksum, so nothing was run | No capitals for emphasis or hyphen as a dash. Keep the fact that nothing ran. |
| You're All Set! · Check for Updates · SHARED MEDIA | You're all set · Check for updates · Shared media | Sentence case, without exclamation marks or all-capital emphasis. |
| This is only compatible with the Private API used in your BlueBubbles server. Applescript methods have been deprecated. *(README)* | Requires the Private API on your BlueBubbles server. AppleScript sending isn't supported. | State the requirement and the limit, and spell the name correctly. |

### Interface and interaction standards

The same restraint that governs our words governs our screens. An interface should show what it
does through familiar structure and iconography rather than narrating itself.

#### Show, don't narrate

- Do not put explanatory paragraphs above self-evident controls. Give a settings card a
  description only when it adds a condition, consequence, or distinction the header cannot.
- Do not restate what the product is in headers, footers, or empty states once setup is done.
- Keep the connection banner and info bars for real, current state.

#### Glyphs, icons, and button labels

- Use Segoe Fluent Icons for familiar actions. Give every icon-only control a tooltip and an
  accessible name.
- Keep push button labels to one or two words where possible (`Connect`, `Restore`, `Retry`).
- Use the `…` character on commands that ask for more before acting (`Send later…`, `Browse…`)
  and on progress text (`Connecting…`).
- Use emoji only in reactions and message content, not as interface icons or in release notes.

#### Windows conventions

The app should feel like a Windows app, not a mobile client on a desktop (see
[DESIGN.md](DESIGN.md)).

- Support light, dark, and high contrast with theme resources, the Fluent type ramp, and 4 px
  spacing.
- Confirm destructive actions. Name the action in the title, state the consequence, repeat the
  verb on the primary button (`Delete`, `Leave`, `Remove`), and make the safe choice the default.
  When the action is itself a cancellation, label the buttons `Cancel send` and `Keep`.
- Offer item actions in right-click menus on conversations, messages, and scheduled messages.
- Keep the established shortcuts: `Ctrl+N` new conversation, `Ctrl+F` search, `Escape` close the
  conversation, `Enter` send (a setting), and `Shift+Enter` new line. Keep new common actions
  reachable from the keyboard.

#### Layout economy

- Give the thread most of the window. The conversation list is 320 px by default (280–400 px),
  and the app shows one pane below 768 px.
- Do not offer the same destination twice on one screen.
- Before calling a UI change done, check labels, wrapping, icons, and spacing at single-pane
  width, in all three themes, and with long contact and group names.

#### Match the interface to the user's mental model

- **Conversations:** Present a chronological transcript with sender names in groups, reactions
  attached to their messages, and quoted replies. Group and system events are timeline lines, not
  bubbles.
- **Server confirmation:** Show pending work as pending ("Sending…", "Scheduled"). Do not report
  an action as done until the server confirms it. If it fails, say so and leave the item as it
  was.
- **History:** The Mac holds the history and this PC holds a copy. Where completeness matters,
  such as in an export, say what the copy covers.
- **Settings and setup:** Settings apply as they change, so do not add a save step. Offer Google
  sign-in and a manual URL as alternatives; neither is a prerequisite for the other.
- **Notifications:** Sender as the title, message as the body, and only actions that work from
  there. No status or promotional text.

### Other user-facing documents

- Release bodies follow the structure in [release-notes.md](release-notes.md); this guide governs
  their wording.
- In `README.md`, `INSTALL.md`, and `SECURITY.md`, apply the guide to the parts written for users,
  not to build or maintainer instructions.
- This repository is public. Use invented names, numbers, and messages in examples and
  screenshots.

### Transition note

Most current surfaces predate this guide. Apply it to all new and changed user-facing text. Align
existing strings as screens change, or in the copy pass tracked as UX-1 in
[roadmap.md](roadmap.md). Interface strings are English literals; localization is still an open
decision in [scope.md](scope.md).
