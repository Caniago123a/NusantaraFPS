# NusantaraFPS — Tournament Mobile UX, Accessibility, Performance & Low-Bandwidth Optimization Gate 5.12

**Status: mobile product and technical design contract only. No Unity UI, Android build, performance benchmark, network optimization implementation or device validation is claimed.**

## 1. Purpose and scope

Gate 5.12 defines an Android-first experience for tournament discovery, registration, team dashboard, Tournament Pass, announcements, onboarding, check-in, lobby guidance, match status and post-match information. The goal is clear operation on a range of Android devices, including constrained memory/storage, smaller screens, touch-only use, intermittent connectivity and limited data plans.

This gate sets engineering budgets as proposals to be measured on representative devices; it does not claim that current builds meet them. Existing domain authorities and security rules remain unchanged.

## 2. Design principles

- Mobile-first portrait layouts by default; landscape support where the gameplay/match surface requires it.
- Critical actions are visually distinct, reachable with one hand where practical, and never depend on color alone.
- Use progressive disclosure: show next required action and essential status first; move secondary detail behind expandable sections.
- Prefer text-first interfaces, compressed/lazy-loaded media and explicit user-initiated downloads.
- Avoid unnecessary animations, background polling, autoplay media, large image carousels and blocking startup work.
- Preserve user-entered drafts locally only when safe; never cache credentials, payment secrets, private evidence or privileged authorization tokens.
- Network loss must produce honest stale/offline state; do not imply a server action succeeded until confirmed.
- Accessibility is part of acceptance, not a cosmetic enhancement.

## 3. Authority and security boundaries

Tournament Authority remains authoritative for event state, registration, consent, roster, check-in, schedule, lobby eligibility and bracket. Match Authority finalizes results. Identity Authority authenticates. Notification Authority delivers inbox/push. Social, Chat, Voice, Moderation, Wallet, Inventory, Progression and Support retain their respective ownership.

Offline cache, local storage, screenshots, Tournament Pass image, QR image, client clock, push delivery and UI animation are never proof of identity, consent, check-in, lobby admission, result or reward. Every privileged action requires authenticated server validation, current revision and idempotency where applicable.

## 4. Mobile information architecture

### 4.1 Tournament home

Show a compact list of published events with server-provided state, time zone label, eligibility summary and current action. Use pagination or incremental loading. Do not load full brackets, media or participant directories until requested.

### 4.2 Event detail

Prioritize event status, official rule revision, registration state, schedule/timezone, roster status, check-in instructions, match-day notices and support path. Distinguish server-current data from cached data with last-updated time.

### 4.3 Team dashboard and Tournament Pass

Use a compact roster list, explicit participant acceptance states and accessible status labels. Tournament Pass is a visual summary/navigation aid only; a screenshot or cached pass cannot authorize entry. Avoid dense QR dependence; any future QR use requires separate anti-replay and server validation design.

### 4.4 Inbox and onboarding

Provide a text-first announcement/inbox list with category labels, unread state and safe deep links. Tutorial is resumable and versioned. Reading a notice or tutorial never performs consent, check-in, admission or reward claim.

### 4.5 Match day

Show only actionable current information: check-in state, authorized match/lobby status, schedule revision and permitted instructions. Do not poll aggressively. Reconnect by fetching authoritative state and revisions; do not assume a previous button press succeeded if its response was lost.

## 5. Responsive layout and touch ergonomics

- Support narrow Android viewport widths and system display/font scaling without clipping critical actions.
- Respect safe areas, gesture navigation and keyboard insets.
- Use consistent touch target sizing; proposed minimum 48dp for primary interactive targets, subject to device/accessibility validation.
- Avoid placing destructive/irreversible actions adjacent to routine actions.
- Use confirmation and clear consequence text for withdrawal, cancellation or other irreversible actions where policy permits.
- Ensure status is conveyed by text/icon plus color; maintain readable contrast in light/dark themes if both are supported.
- Avoid fixed-height containers for text-heavy rule, support and dispute content.
- Provide scroll position continuity and preserve context when returning from a detail screen.
- Support Android back navigation predictably and do not discard unsaved non-sensitive drafts silently.

## 6. Accessibility

- Screen-reader labels and logical focus order for every control and status.
- Scalable text; layouts must reflow instead of clipping at large font sizes.
- Adequate contrast and no color-only communication.
- Reduced-motion behavior; no flashing or essential information conveyed only through animation.
- Captions/transcripts for any future instructional video; no autoplay.
- Plain Bahasa Indonesia baseline, with locale metadata and reviewed translations.
- Clear validation errors near the affected control and announced to assistive technology.
- Keyboard/switch navigation where platform supports it; touch is not the only possible interaction for essential flows.
- Accessibility accommodations must not require public disclosure of a diagnosis or unnecessary health data.

## 7. Low-bandwidth and intermittent connectivity

### 7.1 Data loading

- Fetch compact list/read models first; paginate long rosters, history, announcements and bracket views.
- Lazy-load optional images and media; use thumbnails and responsive variants.
- Compress text/media and honor Android Data Saver where possible.
- Avoid duplicate API calls through request coalescing and revision-aware cache.
- Use conditional requests/ETag or equivalent server revision validation where supported.
- No automatic video, voice stream or large asset download in tournament portal.

### 7.2 Cache policy

Cache only data approved for the current authenticated account and privacy scope. Cache entries carry schema/content revision, fetch time and expiry policy. On account switch/logout, clear private account-scoped cache. Do not cache session secrets, payment tokens, recovery material, private moderation evidence or staff-only content.

Public event information may be cached according to policy. Private roster, inbox and account details require short, explicit freshness policy and must be reauthorized on access. A stale cache must be visibly marked and cannot authorize any state transition.

### 7.3 Retry and offline behavior

- Retry transient reads with bounded exponential backoff and jitter.
- Mutations use idempotency keys and query/reconcile status after timeout; never blindly duplicate payments, registration, check-in or claims.
- Do not retry permanent validation/authentication failures without user action.
- Provide offline read-only view for safe cached content.
- Disable or clearly defer server-authoritative actions while offline.
- After reconnect, refresh identity/session, event revision, roster revision and action status before enabling next step.
- Never show “success” optimistically for a mutation that has not been confirmed.

## 8. Performance and resource budgets — proposed targets, not verified

The following are engineering targets to validate on a defined Android device matrix, not claims about current performance:
- Cold entry to a lightweight tournament home: target p95 ≤ 3 seconds on agreed reference devices/network conditions.
- Cached screen transition: target p95 ≤ 500 ms.
- Standard text/list read response: target p95 ≤ 2 seconds on agreed test network, excluding server outage.
- Avoid blocking main-thread work; UI frame budget follows Android refresh rate (for 60 Hz, approximately 16.7 ms/frame).
- No uncontrolled memory growth during long roster/history scrolling; use virtualized/paginated lists.
- Image thumbnails have explicit maximum dimensions and cache budgets approved after profiling.
- Background refresh frequency, API payload limits, cache TTL, image byte caps and memory budgets must be benchmarked before numeric production limits are approved.

Do not optimize based on invented device assumptions. Record device model/class, Android version, RAM, screen density, network profile, app version, test sample and percentile in every benchmark.

## 9. Battery, storage and background work

- No continuous high-frequency polling while app is backgrounded.
- Use push as a best-effort hint, then fetch authoritative state when user opens the app.
- Respect Android lifecycle and network constraints; cancel obsolete requests when screen closes.
- Keep optional tutorial/media downloads user initiated and show approximate data size when known.
- Bound image/cache storage and provide safe cache eviction.
- No persistent microphone/camera access for tournament portal.
- Do not keep voice or match simulation running in background unless its owning subsystem explicitly supports and authorizes it.

## 10. Error handling and trust-preserving UI

Every state should distinguish loading, current, cached/stale, empty, offline, unauthorized, validation error, server unavailable and action pending. Use plain language and a recovery action. Do not expose stack traces, secrets, internal risk scores or staff-only data.

For a timed-out mutation, show “status being checked” until server reconciliation confirms success/failure. For stale schedule/roster, require refresh before critical action. If a session expires, use Identity Authority recovery/refresh flow; do not silently create a different guest identity and show the wrong account's private data.

## 11. Privacy and account isolation

- Bind cache and UI state to authenticated internal account identity, not public player ID alone.
- Clear private data on logout/account switch and invalidate it when authorization scope changes.
- Use minimum necessary analytics; no keystroke capture, contact upload, precise location or device fingerprint for UX optimization.
- Telemetry should avoid message content, private evidence, payment tokens, session credentials and unnecessary PII.
- Do not expose blocked users, private profiles, hidden roster data or staff notes through cached views.
- Screenshots/clipboard behavior for sensitive screens requires separate policy review; never display secrets.

## 12. Proposed test matrix

Test representative low/mid/high Android device classes selected by project owner, OS versions still supported, small/large screens, font scaling, TalkBack, light/dark theme if offered, gesture navigation, low storage, memory pressure, Data Saver, slow/high-latency network, packet loss, offline transition, reconnect, background/foreground, app kill/relaunch, account switch and expired session.

Scenarios include:
- list pagination and long roster virtualization;
- repeated navigation without memory growth;
- stale event/roster revision before check-in;
- mutation timeout followed by status reconciliation;
- duplicate retry/idempotency;
- push disabled or delayed;
- private cache clearing on account switch;
- screen reader and large text;
- no clipped buttons or color-only statuses;
- no privileged action while offline;
- no false success for failed/unknown server action.

## 13. Proposed telemetry and release gates

Collect privacy-minimized technical metrics such as screen load duration, crash-free sessions, ANR, request latency/error class, payload bytes, cache hit ratio, memory trend and battery impact. Do not collect private content or use telemetry as authority for tournament results.

Release thresholds, device matrix, crash/ANR SLO, network profile, accessibility acceptance, data budget, image limits, cache TTL, API rate limits and rollout percentage remain open until actual baseline measurements and owner approval. A release must include reproducible benchmark reports and regression comparisons.

## 14. Acceptance criteria

1. Core tournament flows are usable on supported Android viewport sizes and font scales.
2. Critical actions have accessible labels, logical focus and adequate touch targets.
3. Status is not conveyed by color alone.
4. Lists paginate/virtualize and do not load unnecessary media.
5. Data Saver and slow network do not trigger uncontrolled downloads or polling.
6. Safe read-only cache is clearly marked stale and isolated per account.
7. Offline mode cannot complete consent, registration, check-in, admission, dispute or reward mutation.
8. Mutation timeout is reconciled idempotently; UI does not claim unconfirmed success.
9. Account switch/logout clears private cached data.
10. Push denial does not block event participation.
11. Screen reader, large text, reduced motion and low-bandwidth tests pass.
12. Benchmarks are documented on an approved device/network matrix before any performance claim.
13. No client cache, screenshot, QR, local clock or Tournament Pass grants authority.
14. No change to wallet transfer, provenance, tournament reward or competitive fairness rules.

## 15. Open decisions

Supported Android OS range, device matrix, minimum memory/storage, landscape scope, exact performance percentiles, cache TTL, payload/image budgets, API refresh cadence, analytics consent, data retention, accessibility conformance target, localization roadmap, offline content scope, release thresholds, crash/ANR SLO and budget remain open. Proposed 48dp touch target and performance values require validation and approval.

## 16. Implementation status

Documentation and engineering contract only. No Unity UI implementation, Android APK, profiler run, device matrix test, network simulation, accessibility audit, benchmark, optimization patch, CI gate or production rollout is completed or verified.

## 17. Cross-gate dependencies

- Gate 2.0: inbox, outbox and push delivery.
- Gate 3.0–3.8: identity, profile privacy, social safety, support and appeals.
- Gate 4.1: profile presentation and cosmetic assets.
- Gate 5.9: participant portal, team dashboard and Tournament Pass.
- Gate 5.10: official announcements and participant communication.
- Gate 5.11: onboarding/tutorial and rules education.
- Gate 2.6–2.8: authoritative server, deployment, observability and reliability.


## Addendum — QA and release readiness Gate 5.13

Gate 5.12 mobile UX requirements must be validated against the exact Android artifact and approved device/OS/network matrix. Accessibility, low-bandwidth, cache isolation, account switching, offline mutation rejection, timeout reconciliation, crash/ANR, memory, battery and startup performance require recorded reproducible evidence. Proposed targets remain provisional until benchmarked and approved. No Android benchmark or device certification is claimed.
