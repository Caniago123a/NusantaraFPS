# NusantaraFPS — Voice Chat, Audio Safety & Push-to-Talk Integration Gate 2.3

**Status: design/security contract only.** This gate defines voice-channel authorization, microphone controls, push-to-talk, audio privacy, abuse handling and mobile lifecycle. It does not claim a voice provider, backend, voice UI, deployed service or tested voice session.

## 1. Scope and channel model

Candidate voice channels:
- Party/room voice for currently authorized members.
- Team voice for GARUDA or RAJAWALI players in an active match, derived from the locked authoritative roster.
- Private-room voice only for members authorized by the room service.
- Optional lobby/social voice only after a separate product decision.

Voice channel membership is server-authorized. Client-selected team, room ID, player ID, display name or channel token is not proof of membership. Spectator, substitute, reconnect, post-match and cross-faction voice permissions remain explicit product decisions.

Voice chat is communication only. It cannot determine match outcomes, kills, assists, XP, tournament awards, wallet balance, store ownership or player identity.

## 2. Push-to-talk and microphone controls

- Provide a clear, reachable push-to-talk control suitable for Android touch screens; the UI must visibly distinguish transmitting, muted, unavailable and permission-denied states.
- Push-to-talk transmits only while the control is actively held and the session/channel remains authorized. Release, focus loss, app interruption, disconnect, channel exit, match end or revocation must stop transmission safely.
- Provide an explicit mute/unmute control and clear microphone permission status. Local mute must stop capture/transmission on the device; server-side mute/suspension must also be enforced where applicable.
- Do not treat a hidden UI state as authority. Server authorization and provider-side room permissions must prevent unauthorized publishing.
- Prevent accidental stuck-to-talk after touch cancellation, screen rotation, Android system dialog, incoming call, app backgrounding or network loss.
- Avoid placing push-to-talk over movement, aim, fire or jump controls; exact HUD location, dimensions and accessibility behavior require device usability testing.
- Default transmission mode (push-to-talk versus open mic), persistence of mute preference, voice activation, and per-player volume controls remain product decisions.

## 3. Authentication, membership and revocation

- Voice join/publish/subscribe requires a verified account session and short-lived, server-issued, channel-scoped credentials.
- Credentials must be bound to the resolved account, permitted channel, role and expiry. Never embed provider secrets in the client or accept client-chosen identity/role.
- Revalidate current membership, Gate 2.1 block/privacy policy, Gate 2.2 communication restrictions, match/room lifecycle and account sanctions before issuing or renewing access.
- A kicked, blocked (for applicable scope), suspended, removed or disconnected participant must lose the relevant publish/subscribe permission promptly; token expiry and server/provider revocation limit stale access.
- Reconnect must obtain fresh authorization. A previous room token, channel ID or cached client roster cannot grant access after state changes.
- Team voice is determined by Match Authority roster lock. Client faction selection, HUD labels and team chat membership alone are insufficient proof.
- Voice provider, token format, revocation SLA and hosting topology are not selected in this gate.

## 4. Audio privacy and consent

- Request Android microphone permission only when the user enters a feature that needs microphone access, with a clear explanation.
- If permission is denied or revoked, voice remains unavailable without blocking ordinary gameplay or text chat.
- Show when microphone capture/transmission is active; provide a reliable immediate mute/leave control.
- Do not record, store, transcribe, analyze for unrelated purposes or reuse voice audio by default.
- Any future recording, transcription, automated voice analysis or evidence capture requires a separate explicit product/legal/privacy review, clear notice and consent where required, strict purpose limitation, retention/deletion rules and access audit.
- Do not expose raw IP, device identifiers, provider credentials, account tokens or private voice metadata to other players.
- Define age/parental safety, jurisdiction, consent, privacy notice, data export/deletion and incident response before release.

## 5. Audio safety and moderation

- Support local mute and report flows, and server-enforced voice restrictions/suspensions where authorized.
- Reports should identify the channel, reported account and relevant server time/session context; client claims are signals, not conclusive proof.
- Do not silently record a voice conversation to create report evidence. Any optional evidence mechanism must be separately designed with notice, consent/legal basis, minimization, security and retention.
- Report count alone must not trigger irreversible automatic sanctions. Moderation actions need policy version, reason, authorized role, audit trail and appeal path.
- Address harassment, threats, hate, sexual exploitation, scams, impersonation, disruptive noise and attempts to disclose personal data.
- Voice moderation may include human review and user controls; do not claim automatic detection is perfect or that speech-to-text is available.
- Block and mute semantics must be explicit across party, room, team, match and any future lobby voice. A local mute is not a global block or a server sanction.
- Staff access to voice metadata or any approved evidence is least-privilege and audited.

## 6. Android audio lifecycle and reliability

- Handle runtime microphone permission, permission revocation, audio focus changes, incoming calls, alarms, Bluetooth headset connect/disconnect, wired headset changes, speaker/earpiece routing, device sleep and app background/foreground transitions.
- On loss of audio focus or interruption, fail safe: stop transmission until the user explicitly resumes where appropriate.
- Handle echo, feedback, clipping, noise suppression and audio routing without assuming every Android device supports identical capabilities.
- Provide a clear fallback to text communication when microphone, network, provider or audio route is unavailable.
- Voice transport degradation must not freeze gameplay or change authoritative match state. Voice service failure cannot create a win/loss, reward or penalty.
- Quality targets, codec, bitrate, region, latency budget, concurrency and provider cost require measured device/network tests; no values are invented here.

## 7. Security and abuse controls

- Use encrypted transport and provider-supported authenticated room controls.
- Never accept client-supplied participant lists as authoritative. Validate channel scope on every join, publish and subscribe action.
- Protect token issuance against replay, cross-account use, stale membership, room hopping and privilege escalation.
- Rate-limit join/leave/token refresh and report actions; exact thresholds remain open.
- Keep credentials and sensitive provider responses out of logs and crash reports.
- Test malicious clients attempting to publish to another faction, subscribe to private rooms, retain access after kick/block, or reuse expired tokens.
- Do not allow voice controls or provider callbacks to call wallet, inventory, progression, leaderboard or tournament reward APIs.

## 8. Integration boundaries

- Gate 2.1 supplies canonical friendship, block, privacy and report state.
- Gate 2.2 supplies communication restriction, moderation policy and text/voice safety coordination; voice-specific evidence policy remains separate.
- Gate 0.8 Match Authority supplies authoritative match lifecycle and locked team roster.
- Gate 2.0 notification pipeline may send only minimal approved metadata for voice invitations or missed party events. Push payload must not contain audio, transcripts, private room credentials or sensitive moderation evidence.
- Notifications cannot auto-join a voice room or grant microphone permission; the app must reauthorize the user and obtain fresh channel credentials.
- Voice service outages cannot affect match, tournament, wallet, XP, store or inventory authorities.

## 9. Proposed service boundaries — not deployed

Illustrative routes only:
- POST /v1/voice/channels/{channelId}/join — server validates session, membership and policy; returns short-lived scoped provider credentials.
- POST /v1/voice/channels/{channelId}/refresh — revalidates current membership before credential renewal.
- POST /v1/voice/channels/{channelId}/leave — revoke/close server-side membership where supported.
- POST /v1/voice/reports — create a report referencing server-resolved channel/session context.
- Internal moderation endpoints for authorized voice restrictions and audit.

These are design proposals, not active APIs. Provider credentials must never be issued directly by an untrusted client or stored as permanent client secrets.

## 10. Acceptance tests — NOT RUN

- [ ] Microphone permission is requested contextually; denial/revocation leaves gameplay and text chat usable.
- [ ] UI clearly shows microphone, mute, push-to-talk and permission states.
- [ ] Push-to-talk stops on release, touch cancellation, focus loss, interruption, backgrounding, disconnect, channel exit and match end.
- [ ] No stuck transmission after Android dialogs, screen rotation, incoming call, device sleep or network loss.
- [ ] Server rejects unauthenticated, expired, revoked, cross-account and wrong-channel join/publish/subscribe attempts.
- [ ] Client cannot spoof player identity, team, room membership, moderator role or participant roster.
- [ ] GARUDA/RAJAWALI voice access derives from locked Match Authority roster.
- [ ] Kick, block (for approved scope), suspension, room closure and match lifecycle changes revoke relevant access.
- [ ] Old/expired/replayed provider credentials cannot restore access after membership changes.
- [ ] Local mute stops device capture/transmission; server mute/restriction cannot be bypassed by client UI changes.
- [ ] No recording/transcription occurs by default; any optional evidence path passes separate consent, legal, privacy and retention review.
- [ ] Reports are auditable, privacy-scoped and do not auto-ban solely from report volume.
- [ ] Bluetooth, wired headset, speaker routing, audio focus, incoming calls and Android lifecycle transitions are tested on supported devices.
- [ ] Network/provider outage degrades voice safely and never alters authoritative match/economy/progression state.
- [ ] Logs/crash reports contain no provider secrets, session tokens or unnecessary personal data.
- [ ] Notifications contain no audio/transcript/room credential and cannot auto-join or bypass reauthorization.
- [ ] Automated token, membership, replay, abuse, privacy and outage tests are run before release.
- [ ] Unity compile, Play Mode, Android device, multi-device voice, 10-player online and accessibility/usability tests are run before release.

Tests use synthetic accounts and controlled sessions. No real user audio recording or public voice rollout is required for this gate.

## 11. Open decisions

- Which voice channels launch first: party, private room, team, match or lobby.
- Push-to-talk default versus open microphone; mute preference persistence and per-player volume.
- Block/mute scope across channels, cross-faction voice and spectator/substitute access.
- Voice provider, transport, hosting, region, data processing terms, costs and operational owner.
- Audio quality/latency targets, codecs, bandwidth policy and supported Android device matrix.
- Moderation staffing, sanction policy, appeals and any optional evidence mechanism.
- Recording/transcription policy (default remains off), consent, retention and legal review.
- Age/parental safety, accessibility, privacy notice and regional compliance.

Do not invent provider, costs, performance guarantees, recording policy exceptions or numeric sanction/retention limits.

## 12. Verified status

- [x] Gate 2.1 social/block/report, Gate 2.2 chat/moderation, Gate 2.0 notification privacy and Gate 0.8 match authority boundaries reviewed.
- [x] Voice channel authorization, team roster access, push-to-talk safety, Android lifecycle, privacy, moderation and provider token boundaries specified.
- [ ] Voice provider selected or configured — not done.
- [ ] Voice backend/token broker/revocation and realtime service implemented — not done.
- [ ] Android microphone, push-to-talk, mute and voice UI implemented — not done.
- [ ] Moderation workflow, reporting and any optional evidence mechanism implemented — not done.
- [ ] Automated security, audio lifecycle, abuse, privacy and outage tests run — not run.
- [ ] Unity compile, Play Mode, Android device and multi-device/10-player online voice tests — not run.

**Gate 2.3 is a voice-system design/security contract only. No live voice chat, provider integration, recording, production deployment or successful Android voice test is claimed.**


## Addendum — Party voice membership lifecycle Gate 2.4

Party voice membership must follow canonical Party service state and Gate 2.3 server-issued channel credentials. Leave, kick, party closure, block/privacy restrictions and session revocation require revalidation/revocation; party ID or invite token alone cannot grant voice access. Team voice remains controlled by locked Match Authority roster. See `Docs/PARTY_SQUAD_TEAM_INVITATION_LIFECYCLE_GATE_2_4.md`. No party/voice integration is implemented by this addendum.


## Addendum — Voice safety report evidence Gate 3.7

Gate 3.7 tidak mengaktifkan recording atau transcription voice. Report voice concern hanya dapat memakai evidence yang secara sah tersedia dengan consent, privacy/legal approval, minimization, retention dan access audit. Tidak boleh menyiratkan bahwa voice conversation direkam. Voice channel authorization/revocation tetap mengikuti Gate 2.3; block/moderation enforcement harus dipropagasikan oleh authority terkait. Lihat `Docs/PLAYER_SAFETY_BLOCK_REPORT_MODERATION_APPEAL_GATE_3_7.md`. Tidak ada voice evidence/moderation runtime yang dibuat.
