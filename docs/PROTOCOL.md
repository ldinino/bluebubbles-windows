# BlueBubbles server protocol, as this client uses it

The server ([bluebubbles-server](https://github.com/BlueBubblesApp/bluebubbles-server)) defines
the contract; the official Flutter client
([bluebubbles-app](https://github.com/BlueBubblesApp/bluebubbles-app)) is the reference for how
to use it. This file records what this client sends and relies on. Copy wire behavior
faithfully; do not copy the Flutter client's design.

## Reference sources (Flutter)

| Purpose | Path |
|---|---|
| HTTP API | `lib/services/network/http_service.dart` |
| Socket.IO state | `lib/services/network/socket_service.dart` |
| Event dispatch and message matching | `lib/services/backend/action_handler.dart` |
| Message fields | `lib/database/io/message.dart` |
| AES for encrypted payloads | `lib/utils/crypto_utils.dart` |
| Desktop Google OAuth | `lib/helpers/ui/oauth_helpers.dart` |
| Firebase URL lookup | `lib/services/network/firebase/firebase_database_service.dart` |
| Full sync | `lib/services/backend/sync/full_sync_manager.dart` |
| LAN detection | `lib/helpers/network/network_tasks.dart` |

When hunting a socket event, search for the constant identifier as well as the wire string; they
can differ.

## Transport

- Base URL `{origin}/api/v1`, where `origin` is the configured server URL or the LAN override.
- Every request carries `?guid={server password}`, except the discovery reachability ping.
- The automatic URL refresh never replaces an `https` server URL with a non-`https` one.
- Envelope `{ "status", "message", "data" }`; errors add `"error": { "type", "error" }`.
- Timeouts: the `ApiTimeout` setting (default 30 s), 12x that for downloads and multipart
  uploads, and 15 s for the socket connect.
- Headers (HTTP and socket): `ngrok-skip-browser-warning: true` for ngrok hosts,
  `skip_zrok_interstitial: true` for zrok, plus the user's custom headers.
- One retry on HTTP 502 for `trycloudflare` hosts.
- Address sanitizing: strip quotes and trailing slashes; without a scheme use `https` for ngrok,
  trycloudflare and zrok, else `http`; keep only scheme and authority.

## Private API rule

Endpoints with a `method` field (`message/text`, `message/attachment`, `chat/new`, scheduled
payloads) always send `"private-api"`. `message/multipart`, `message/react`, edit and unsend take
no method field. Never send `apple-script`. The server's `private_api` flag only drives warnings.

## REST endpoints

Implemented in `BlueBubblesApiService`. Paths are under `/api/v1/`.

**Server and FCM**

| Call | Notes |
|---|---|
| `GET ping` | reachability and heartbeat |
| `GET server/info` | versions, `private_api`, `proxy_service`, `local_ipv4s`, `local_ipv6s`; cached 1 min |
| `GET server/restart/soft`, `.../hard` | |
| `GET server/update/check`, `POST server/update/install` | |
| `GET server/statistics/totals`, `.../media`, `.../media/chat` | |
| `GET server/logs?count=` | |
| `POST mac/lock`, `POST mac/imessage/restart` | |
| `POST fcm/device` `{ name, identifier }`, `GET fcm/client` | client returns `google-services.json` shape |

**Attachments**

| Call | Notes |
|---|---|
| `GET attachment/{guid}` | |
| `GET attachment/{guid}/download?original=` | bytes |
| `GET attachment/{guid}/download/force` | Mac pulls from iCloud first (Private API) |
| `GET attachment/{guid}/live`, `.../blurhash`, `attachment/count` | |

**Chats**

| Call | Notes |
|---|---|
| `POST chat/query` | `{ with, offset, limit, sort }`; full sync uses `with: ["participants","lastmessage"]` |
| `GET chat/{guid}?with=` | |
| `GET chat/{guid}/message` | `with`, `sort`, `before`, `after`, `offset`, `limit` |
| `GET chat/count` | |
| `POST chat/new` | `{ addresses, message, service, method }` |
| `PUT chat/{guid}` | `{ displayName }` |
| `DELETE chat/{guid}`, `DELETE chat/{guid}/{messageGuid}` | |
| `POST chat/{guid}/read`, `.../unread`, `.../leave` | |
| `GET`, `POST` (multipart `icon`), `DELETE chat/{guid}/icon` | |
| `POST chat/{guid}/participant/add`, `.../remove` | `{ address }` |

**Messages**

| Call | Notes |
|---|---|
| `POST message/query` | `{ with, where, sort, before, after, chatGuid, offset, limit, convertAttachments }` |
| `GET message/{guid}?with=`, `.../embedded-media` | |
| `GET message/count`, `.../count/updated`, `.../count/me` | `after`, `before` in Unix ms |
| `POST message/text` | `{ chatGuid, tempGuid, message, method, effectId?, subject?, selectedMessageGuid?, partIndex?, ddScan? }`; an empty message with a subject is sent as `" "` |
| `POST message/attachment` | multipart: `attachment`, `chatGuid`, `tempGuid`, `name`, `method`, optional `effectId`, `subject`, `selectedMessageGuid`, `partIndex`, `isAudioMessage` |
| `POST message/multipart` | `{ chatGuid, tempGuid, parts, effectId?, subject?, selectedMessageGuid?, partIndex?, ddScan? }` |
| `POST message/react` | `{ chatGuid, selectedMessageText, selectedMessageGuid, reaction, partIndex? }`; `-type` removes |
| `POST message/{guid}/edit` | `{ editedMessage, backwardsCompatibilityMessage, partIndex }` |
| `POST message/{guid}/unsend` | `{ partIndex }` |
| `POST message/{guid}/notify` | |
| `GET`, `POST message/schedule`; `PUT`, `DELETE message/schedule/{id}` | `{ type: "send-message", payload: { chatGuid, message, method, ... }, scheduledFor (ms), schedule: { type: "once" or "recurring" } }`; `schedule.type` is required |

Replies need only `selectedMessageGuid` and `partIndex` on a normal send; the server derives the
thread and returns `threadOriginatorGuid`/`threadOriginatorPart` (bare GUID).

**Handles, iCloud and backup**

| Call | Notes |
|---|---|
| `POST handle/query`, `GET handle/{guid}`, `handle/count` | |
| `GET handle/{address}/focus`, `handle/availability/imessage?address=` | |
| `GET icloud/account`, `icloud/contact`; `POST icloud/account/alias` | |
| `GET`, `POST`, `DELETE backup/settings` | `{ name, data }` |

There is no server endpoint for pin, mute or archive. Contacts come from a local vCard, not the
server. FaceTime and Find My are not implemented.

## Socket.IO

WebSocket transport only, with query `guid={password}`. The client disables library reconnection
and runs its own. A payload of `{ "encrypted": true, "data": "..." }` is AES-decrypted
(CryptoJS-compatible, server password as key; `CryptoUtils`).

| Event (server to client) | Payload | Effect |
|---|---|---|
| `new-message` | message with `chats` | persist, update list, notify; tapbacks are routed separately |
| `updated-message` | message | delivery/read state, edits and unsends |
| `typing-indicator` | `{ display, guid }` | typing bubble |
| `chat-read-status-changed` | `{ chatGuid, read }` | unread badge |
| `group-name-change`, `participant-added`, `participant-removed`, `participant-left` | serialized message whose `chats[0]` carries participants (may be wrapped in `data`) | chat upsert |
| `scheduled-message-created`, `-updated`, `-deleted`, `-sent`, `-error` | object, or array for deleted | pending bubbles |

Client to server: `started-typing` and `stopped-typing` `{ chatGuid }`, with ack.

## Server discovery

1. **Google OAuth** (implicit flow, `response_type=token`, in the system browser with a loopback
   listener). Desktop client ID
   `500464701389-18rfq995s6dqo3e5d3n2e7i3ljr0uc9i.apps.googleusercontent.com` (from the official
   project), redirect `http://localhost:8641/oauth/callback`, scopes `cloudplatformprojects`,
   `firebase` and `datastore`. Each attempt sends a random `state`. The callback page clears the
   URL fragment and POSTs the token and `state` to `/oauth/complete`, which accepts only a
   matching `state`.
2. **Projects:** `GET https://firebase.googleapis.com/v1beta1/projects` (bearer token).
3. **Server URL per project:** Realtime Database `config/serverUrl.json` first, else Firestore
   `projects/{id}/databases/(default)/documents/server/config` (`fields.serverUrl.stringValue`).
4. Ping each URL without a password (tunnel skip headers only); 200, 401 or 429 means reachable.
   The user then picks one and enters the password.

After connecting, `GET fcm/client` supplies the project ID, API key and database URL, which are
stored in settings. On reconnect the URL is re-read from those sources, with an anonymous Firebase
ID token (`identitytoolkit.googleapis.com/v1/accounts:signUp`) when available.

## LAN detection

With "Use Local Connection" on, probe the server-reported IPv6 (if enabled) and then IPv4
addresses on the configured port (default 1234), `https` then `http`, with a 3 s ping timeout.
Only addresses on a subnet of an active, non-loopback local adapter are probed, and link-local
addresses are not. The first 200 sets the origin override, and nothing sets it before an address
passes. A network change or resume drops the override at once, ends a running probe before its
next ping, then probes again.

## Field ownership

`ChatFieldMerge` is the only place that decides it:

- **Server-owned:** `ChatIdentifier`, `DisplayName`, `Service`, `Style`,
  `AutoSendReadReceipts`, `AutoSendTypingIndicators`, `DateDeleted`, `LockChatName`,
  `LockChatIcon`, `LastReadMessageGuid`.
- **Server-owned only when present:** `HasUnreadMessage` (group events omit it; silence means "no
  opinion"). Any field the server sometimes omits belongs here.
- **Client-only, never written from a payload:** `IsArchived`, `IsPinned`, `PinIndex`,
  `MuteType`, `MuteArgs`, `CustomAvatarPath`, `OldestSyncedMessageDate`; message `IsBookmarked`
  is set on insert only.
- A new message that creates a chat marks it unread and not deleted (`InsertForLiveMessage`).

## Observed server behavior

- `message.text` has U+FFFC stripped; the placeholder lives only in the attributed body.
- `hasAttachments` is not populated; use the attachment list.
- Apple rewrites an attachment's GUID while it transfers (UUID to `at_<n>_<messageGuid>`).
  Identity is `(message, originalROWID)`.
- `attachment/{guid}/download` returns 500 "does not exist in disk" when the file is purged to
  iCloud; `download/force` fixes it.
- The server converts HEIC/TIFF to JPEG only when `original` is false and macOS `sips`
  succeeds; otherwise it serves raw HEIC, which needs the Windows HEIF extension.
- `associatedMessageType` also takes `2006`, `4000` and `sticker`; key on the presence of
  `associatedMessageGuid`.
- Group events arrive as messages with `itemType` or `groupActionType` non-zero and no text.
- A chat delete emits no event and appears in no message delta.
- An edit or unsend does not change ROWID. An edit arrives as new `text` with `dateEdited`; an
  unsend lists the part in `messageSummaryInfo[0].retractedParts`.
- `message/query` `where` clauses run against chat.db, whose dates are nanoseconds since
  2001-01-01.
- Link previews carry no public image URL; the image is the `pluginPayloadAttachment`.
