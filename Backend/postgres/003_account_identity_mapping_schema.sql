-- NusantaraFPS canonical account and Unity Authentication identity mapping.
-- STATUS: DESIGN DRAFT ONLY. NOT DEPLOYED, NOT EXECUTED, NOT SECURITY-REVIEWED.
-- This migration is additive design work. Review PostgreSQL version, naming,
-- retention, RLS/privileges, and all existing wallet references before deployment.
-- The Android client must never connect directly to this database.
-- Only a trusted backend may create, resolve, link, or revoke identity mappings.

CREATE TYPE nusantara_account_status AS ENUM (
    'active',
    'restricted',
    'recovery_required',
    'closed'
);

CREATE TYPE unity_identity_environment AS ENUM (
    'development',
    'staging',
    'production'
);

CREATE TABLE nusantara_accounts (
    account_id       UUID PRIMARY KEY,
    status           nusantara_account_status NOT NULL DEFAULT 'active',
    created_at       TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at       TIMESTAMPTZ NOT NULL DEFAULT now(),
    closed_at        TIMESTAMPTZ,
    CHECK ((status = 'closed' AND closed_at IS NOT NULL) OR
           (status <> 'closed' AND closed_at IS NULL))
);

-- Store only the verified Unity Authentication principal, never bearer tokens.
-- The backend derives unity_player_id from verified provider claims; it must
-- never trust a separate Player ID supplied by the client.
CREATE TABLE unity_account_identities (
    identity_id          UUID PRIMARY KEY,
    account_id           UUID NOT NULL REFERENCES nusantara_accounts(account_id),
    unity_project_id     TEXT NOT NULL CHECK (length(unity_project_id) BETWEEN 1 AND 128),
    environment          unity_identity_environment NOT NULL,
    unity_player_id      TEXT NOT NULL CHECK (length(unity_player_id) BETWEEN 1 AND 256),
    linked_at            TIMESTAMPTZ NOT NULL DEFAULT now(),
    revoked_at           TIMESTAMPTZ,
    linked_by            TEXT NOT NULL CHECK (length(linked_by) BETWEEN 1 AND 64),
    revocation_reason    TEXT,
    CHECK ((revoked_at IS NULL AND revocation_reason IS NULL) OR
           (revoked_at IS NOT NULL AND revocation_reason IS NOT NULL))
);

-- A Unity principal can resolve to at most one active Nusantara account
-- within a Unity project/environment.
CREATE UNIQUE INDEX unity_account_identities_active_principal_uq
    ON unity_account_identities (unity_project_id, environment, unity_player_id)
    WHERE revoked_at IS NULL;

CREATE INDEX unity_account_identities_account_idx
    ON unity_account_identities (account_id, linked_at DESC);

-- Append-only audit envelope for link/revoke/recovery operations.
-- Do not store provider credentials, tokens, email addresses, or raw secrets.
CREATE TABLE account_identity_audit (
    audit_id             BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    identity_id          UUID NOT NULL REFERENCES unity_account_identities(identity_id),
    account_id           UUID NOT NULL REFERENCES nusantara_accounts(account_id),
    action               TEXT NOT NULL CHECK (action IN (
                             'identity_linked',
                             'identity_revoked',
                             'identity_recovery_reviewed'
                         )),
    actor_type           TEXT NOT NULL CHECK (actor_type IN (
                             'trusted_backend',
                             'support_admin',
                             'system'
                         )),
    actor_reference      TEXT,
    correlation_id       UUID NOT NULL,
    reason_code          TEXT NOT NULL CHECK (length(reason_code) BETWEEN 1 AND 128),
    created_at           TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX account_identity_audit_account_created_idx
    ON account_identity_audit (account_id, created_at DESC, audit_id DESC);

-- Deployment/security requirements (not enforced by this DDL alone):
-- 1. Create/resolve account + identity in one transaction after verifying the
--    Unity Authentication credential server-side and extracting its subject.
-- 2. On unique conflict, resolve the existing active mapping; never create a
--    second account or automatically move the identity to another account.
-- 3. Linking an identity already attached to a different account must fail and
--    enter an explicit recovery/conflict workflow.
-- 4. Revocation is an audited state transition; do not delete account, wallet,
--    inventory, tournament history, or ledger records.
-- 5. Only backend roles may INSERT/UPDATE identity state. Runtime clients get
--    no direct database role. Audit rows are append-only via privileges/triggers.
-- 6. Separate project/environment configuration and credentials. A staging
--    Unity Player ID must never resolve against production identity mappings.
-- 7. Account status restrictions must be checked by backend authorization on
--    every protected operation; this schema does not implement API middleware.
-- 8. Before deployment, reconcile wallet player_id/playerId columns to this
--    account_id UUID representation in a separately reviewed additive migration.
-- 9. Define backup/restore, privacy retention/deletion, staff access, monitoring,
--    rate limits, replay protection, and recovery approval procedures.
--
-- No HTTP endpoint, token verifier, backend runtime, secrets, or live database
-- are supplied by this file. Do not treat this draft as deployable production SQL.
