# NusantaraFPS — Server Deployment Pipeline, Build Automation & Infrastructure Cost Control Gate 2.7

**Status: architecture, release-security and cost-control contract only.** This gate defines how future Android clients and authoritative dedicated match servers should be built, verified, staged, deployed, monitored and rolled back. It does not create a CI workflow, build an artifact, provision cloud resources, select a provider, deploy a service or authorize spending.

## 1. Scope and authority boundaries

- Android client and dedicated match server are separate deliverables with separate build targets, release approvals, artifact identities and rollback plans.
- Matchmaking Authority (Gate 2.5) requests allocation; Match Authority (Gates 0.8/2.6) owns roster lock, trusted match lifecycle and finalization; dedicated server executes authoritative simulation.
- Deployment/orchestration may create and retire server instances but cannot alter match results, wallet, inventory, progression or tournament settlement.
- CI/CD proves an artifact passed defined checks; it does not prove live 5v5 gameplay, anti-cheat effectiveness or production readiness by itself.
- No deployment or paid infrastructure action may occur without explicit project-owner approval after provider, region, budget and billing controls are known.

## 2. Artifact separation and identity

Every artifact must be traceable to an immutable source revision and build configuration.

**Android client artifact**
- Build only for approved Android target/configuration; keep signing keys outside the repository and client source.
- Record application version, build number, Unity/editor version, Android SDK/NDK/toolchain versions, commit SHA, dependency lock state and build timestamp.
- Separate development, internal-test, closed-test and production release channels. Production signing and store submission require separate approval.

**Dedicated match server artifact**
- Build a dedicated/headless server target separately from the Android client; never treat an Android client binary, Relay connection or listen-host as an authoritative dedicated server.
- Verify Unity 6.3 LTS dedicated/headless target availability, licensing/terms, platform support and required modules before choosing an implementation.
- Record server executable/container image digest, source commit, build toolchain, runtime configuration schema, protocol version and compatible client protocol range.
- Server image must be immutable after release. Configuration and secrets are injected at runtime from an approved secret/configuration service, not baked into the image.
- Version compatibility, minimum supported client/server protocol and forced-update policy remain open decisions.

Build manifests must include artifact type, version, commit SHA, dependency inventory, build environment, checksum, signature/attestation where supported, and test results. Never reuse a version label for different bytes.

## 3. CI pipeline and release gates

Proposed pipeline, to be implemented only after repository/toolchain review:

1. Validate branch, pull request, commit provenance and required approvals.
2. Run formatting, static analysis, compile checks and unit/contract tests available for the affected component.
3. Resolve pinned dependencies and verify lockfiles; reject unreviewed dependency drift.
4. Build reproducible Android and/or dedicated-server artifacts in isolated workers.
5. Generate software bill of materials (SBOM); scan dependencies, licenses, known vulnerabilities and secrets.
6. Calculate checksums and create artifact provenance/attestation; sign artifacts where supported.
7. Publish to a restricted artifact registry with immutable version/digest.
8. Deploy only to isolated development/staging after approval; run smoke, integration, security, concurrency, load and recovery tests appropriate to the change.
9. Require explicit release approval and verified rollback artifact before production rollout.
10. Roll out progressively with health gates; stop rollout automatically on defined failure signals and restore the last known-good version.

A green pipeline must not skip manual security, legal, privacy, payment or product sign-off when those approvals are required. A failed or unavailable check is not a pass.

## 4. Environment separation and secret handling

- Maintain separate development, staging and production accounts/projects, databases, credentials, encryption keys, network boundaries and artifact permissions.
- Staging must not process real Google Play payments, real tournament entry fees or production wallet mutations.
- Never copy production personal data into development or staging unless a separately approved lawful process has minimized and protected it; prefer synthetic test data.
- Never commit API keys, service-account JSON, signing keys, database passwords, access tokens or provider credentials.
- Use a secret manager or equivalent protected injection, least privilege, scoped short-lived credentials, rotation, revocation and audited access.
- Secrets must not appear in Android packages, client-readable configuration, logs, crash reports, build artifacts or CI output.
- CI identities must have only the permissions needed for their job. Build workers must not automatically receive production deployment credentials.
- Rotate credentials after suspected exposure and invalidate affected sessions/keys under a documented incident procedure.

## 5. Infrastructure and deployment safety

- Keep infrastructure-as-code, server configuration, firewall/network policy and deployment manifests version-controlled and reviewed.
- Pin base images and dependencies; use minimal hardened images, non-root runtime where supported, read-only filesystem where practical, restricted egress and timely security patches.
- Separate control-plane services from real-time match-server data-plane traffic and permissions.
- Readiness must confirm that a server has loaded the correct build/configuration, authenticated its allocation, validated its roster and can safely accept a match. Liveness alone is not readiness.
- A deployment must stop new allocations to instances being drained. Existing matches should finish on the old healthy version where policy permits; do not migrate live authoritative simulation state unless a tested migration protocol exists.
- If a server fails before match start, reconcile allocation and ticket state safely. If it fails during a match, follow an explicit void/reconnect/recovery policy; never invent a winner or rewards.
- Rollback restores a known-good artifact and compatible configuration. Database migrations require expand/contract compatibility, backup, rollback/forward-fix plan and separate approval; binary rollback cannot assume schema rollback is safe.
- Autoscaling must respect provider limits, region capacity, queue backpressure and approved budget ceilings. No scale-up may bypass cost guardrails.

## 6. Capacity planning and cost controls

No concurrency, server size, region count, scaling floor/ceiling, budget amount or alert threshold is approved by this gate.

Before any paid deployment, obtain provider-specific estimates and measure:
- CPU, memory, network ingress/egress and storage per match server.
- Concurrent matches and players per region under realistic load.
- Allocation startup time, warm-pool cost, idle time and scale-to-zero feasibility.
- Control-plane/database/cache/queue costs, logs, metrics, traces, backups and artifact storage.
- Data transfer, NAT, public IP, registry, support, taxes, minimum commitments and overage charges.
- Cost per match-hour and player-hour under measured load, plus a conservative failure/traffic-spike scenario.

Required safeguards:
- Set a written monthly budget and per-service limits before provisioning; use provider hard quotas/caps where available.
- Configure billing alerts at owner-approved thresholds, with alerts routed to an actively monitored channel.
- Shut down idle development resources; prefer scale-to-zero or manual start for non-production environments where safe.
- Define autoscaling minimum/maximum and queue backpressure before enabling automatic scale-out.
- Limit log retention and sampling according to security/privacy needs; do not disable essential security/audit events to save cost.
- Review cost and usage after every load test and release; automatically stop nonessential test workloads after their approved window.
- If a hard cap is unavailable, use conservative manual deployment and explicit shutdown checks. Alerts alone are not a hard spending limit.
- No cloud resource, paid test, subscription, domain, certificate, marketplace add-on or provider commitment is to be purchased/activated without explicit approval.

The project owner has very limited funds and uses an Android phone without a PC. Prefer repository documentation and free/local validation first. Do not require a paid runner, cloud host or computer purchase as the next step.

## 7. Observability and release health gates

Each release must expose safe, actionable health signals without leaking credentials, chat content or personal data.

Candidate indicators:
- Build/deploy success and rollback frequency.
- Server allocation success/failure and startup/readiness duration.
- Match start failure, unexpected termination and completion/finalization reconciliation.
- Simulation tick health, CPU/memory pressure, network packet loss/jitter and latency percentiles.
- Queue depth/wait distribution and capacity saturation.
- Error rate, dependency health, database/outbox lag and event-processing retries.
- Cost per match-hour/player-hour and current budget consumption.

Define numeric SLOs, alert thresholds, retention and sampling only after provider selection, representative load tests and an approved operating budget. Health dashboards must distinguish client telemetry from authoritative server measurements. Monitoring is not authority to change match outcomes.

## 8. Data protection, backup and recovery

- Persisted identity, wallet ledger, inventory ownership, tournament settlement and progression records require tested backups, access controls, encryption and restore procedures.
- Match simulation state is ephemeral unless a separately designed recovery/snapshot mechanism is approved; do not claim that a process restart can transparently resume a live match.
- Define recovery point/time objectives with the provider and budget before launch; do not invent numerical guarantees.
- Test restore into an isolated environment and reconcile ledger/outbox/idempotency invariants before production recovery.
- Backups must be protected from the same compromised credentials and deletion path as primary data.
- Retention, deletion, data residency and incident notification rules require legal/privacy review.

## 9. Operational change, incident and rollback process

- Every production change has an owner, change record, commit/artifact digest, scope, risk assessment, approval, test evidence and rollback/forward-fix plan.
- Separate build approval, staging approval and production approval; use least-privilege roles and audit all privileged actions.
- Maintain incident severity definitions, on-call/escalation ownership, provider support route, communication templates and post-incident review.
- On suspected compromise: halt affected rollout, revoke credentials, preserve relevant audit evidence, isolate compromised workloads and assess user/data impact.
- On cost anomaly: stop nonessential workloads first, disable unapproved scale-out, preserve essential security and data-integrity services, and notify the owner.
- Do not silently discard queued players, active matches, wallet events or tournament settlements during maintenance. Reconcile durable state and communicate safe player-facing status.

## 10. Acceptance checklist — NOT RUN

- [ ] Android client and dedicated server are separate artifact types with immutable version/digest.
- [ ] Unity 6.3 LTS headless/dedicated build support and required modules are verified.
- [ ] Build manifest links artifact to commit, toolchain, dependencies, configuration and test evidence.
- [ ] CI validates source, compiles/tests, scans dependencies/licenses/secrets and records provenance.
- [ ] Signing keys and production credentials never enter repository, client package or build logs.
- [ ] Dev/staging/prod accounts, keys, databases and permissions are isolated.
- [ ] Staging cannot trigger real payments, wallet credits or paid tournament settlement.
- [ ] Artifact registry is restricted and immutable; deployment uses approved digest only.
- [ ] Staging smoke, security, load, soak, reconnect, failure and recovery tests pass.
- [ ] Production requires explicit approval, health gates and known-good rollback artifact.
- [ ] Server drain stops new allocations without disrupting existing matches outside approved policy.
- [ ] Database migration and rollback/forward-fix procedures are reviewed and restore-tested.
- [ ] Budget, hard limits where supported, alert routing, autoscaling bounds and idle shutdown are configured.
- [ ] Provider quote includes compute, bandwidth, storage, logs, backups, registry, support, tax and overage.
- [ ] Cost per match-hour/player-hour is measured under representative load.
- [ ] Monitoring distinguishes authoritative server health from untrusted client telemetry.
- [ ] Incident response, credential rotation and cost-anomaly procedures are documented.
- [ ] Unity compile, Android build, dedicated server build, staging deploy, load test and rollback are actually run and independently verified before release.

## 11. Open decisions

- CI provider/runner, artifact registry, infrastructure-as-code tool and deployment orchestrator.
- Dedicated server platform/OS/container model and Unity 6.3 headless support.
- Hosting provider, regions, network topology, data residency and provider exit strategy.
- Android signing/release ownership and version compatibility policy.
- Capacity, concurrency, scaling bounds, warm-pool strategy and queue backpressure.
- Monthly budget, hard cap availability, alert thresholds and cost approval workflow.
- SLOs, incident ownership, support coverage, backup RPO/RTO and retention.
- Production release cadence, maintenance policy and match drain/void/reconnect policy.

Do not choose a vendor, promise free hosting, invent a budget or enable deployment until these decisions are approved and verified.

## 12. Verified status

- [x] Client/server artifact separation, secure CI/CD, environment isolation, deployment safety, cost controls, observability and recovery requirements documented.
- [ ] CI workflow or build automation implemented — not done.
- [ ] Android client or dedicated server artifact built — not done.
- [ ] Provider, hosting region, CI runner or artifact registry selected — not done.
- [ ] Cloud infrastructure provisioned or deployed — not done.
- [ ] Budget/hard caps/alerts configured — not done.
- [ ] Load, soak, security, rollback, backup/restore or Android tests run — not run.

**Gate 2.7 is a deployment/build/cost-control design contract only. No build, CI pipeline, paid resource, provider selection, deployment or production readiness is claimed.**

## Addendum — Operational observability and recovery Gate 2.8

Deployment readiness must include actionable metrics/logs/traces, tested alert delivery, incident runbooks, responder ownership and safe rollback/recovery. Backups and restore drills must verify durable economy and identity invariants; match simulation restart must not fabricate a result. SLOs, alert thresholds, retention, RPO/RTO, provider and operating cost remain open pending benchmarks and approval. See `Docs/SERVER_OBSERVABILITY_SRE_INCIDENT_RESPONSE_CAPACITY_DISASTER_RECOVERY_GATE_2_8.md`. No monitoring, backup or recovery capability is implemented by this addendum.


## Addendum — CI/CD and release artifact certification Gate 5.13

A release dossier must bind source revision, immutable Android/server artifact digests, toolchain, dependencies/SBOM, environment/configuration, migration versions, test evidence, approvals and rollback artifact. Pipeline gates require reproducible build, source/security scans, automated suites, staging evidence and human production approval. Missing evidence means HOLD; no CI/CD provider or deployment is implemented by this addendum.


## Addendum — Cost sustainability and provider exit Gate 5.16

Any deployment/provider decision must include billing owner, variable-cost assumptions, approved ceiling, alerting, shutdown/cancellation and data export/exit plan. Free-tier availability, pricing and SLA are not assumed stable. Failover cannot create split-brain authority or duplicate wallet/match mutations. No paid resource is authorized by this addendum.
\n\n## Addendum — Build reproducibility dan biaya pada roadmap Gate 5.17\n\nWork package build/test Gate 5.17 harus mengunci Unity/toolchain/package, menyimpan build manifest dan menghindari rahasia dalam repo. Build automation atau cloud runner hanya dipilih setelah evaluasi biaya dan persetujuan eksplisit. Jika toolchain tidak tersedia, status pekerjaan tetap blocked; tidak boleh menandai build berhasil.\n