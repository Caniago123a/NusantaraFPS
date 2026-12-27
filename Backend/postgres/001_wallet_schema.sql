-- NusantaraFPS diamond wallet: PostgreSQL schema draft
-- STATUS: DESIGN ONLY. Not deployed, not connected to Unity, and not security-reviewed.
-- Apply once through a reviewed migration after choosing a hosting provider.
-- Authentication must be verified by a trusted server before any wallet operation.
-- IDENTITY NOTE: legacy column name player_id below must store the stable internal Nusantara Account ID,
-- never the Unity Authentication Player ID. Rename to account_id only in a reviewed additive migration
-- before deployment; do not edit an already-applied migration in place.
-- Never expose database credentials or direct database access to the Android client.

CREATE TYPE diamond_bucket AS ENUM ('top_up', 'tournament_reward');
CREATE TYPE diamond_ledger_entry_type AS ENUM ('transfer_debit', 'transfer_credit');

-- One balance row per player and source bucket. Keep provenance separate.
CREATE TABLE wallet_balances (
    player_id       TEXT NOT NULL,
    bucket          diamond_bucket NOT NULL,
    balance         BIGINT NOT NULL DEFAULT 0 CHECK (balance >= 0),
    revision        BIGINT NOT NULL DEFAULT 0 CHECK (revision >= 0),
    updated_at      TIMESTAMPTZ NOT NULL DEFAULT now(),
    PRIMARY KEY (player_id, bucket)
);

-- A transfer row is also the idempotency record.
-- Insert it and both ledger rows in the SAME database transaction as balance updates.
CREATE TABLE wallet_transfers (
    request_id       UUID PRIMARY KEY,
    sender_player_id TEXT NOT NULL,
    recipient_player_id TEXT NOT NULL,
    source_bucket    diamond_bucket NOT NULL,
    amount           BIGINT NOT NULL CHECK (amount > 0),
    payload_sha256   CHAR(64) NOT NULL
                     CHECK (payload_sha256 ~ '^[0-9a-f]{64}$'),
    created_at       TIMESTAMPTZ NOT NULL DEFAULT now(),
    CHECK (sender_player_id <> recipient_player_id)
);

CREATE INDEX wallet_transfers_sender_created_idx
    ON wallet_transfers (sender_player_id, created_at DESC);
CREATE INDEX wallet_transfers_recipient_created_idx
    ON wallet_transfers (recipient_player_id, created_at DESC);

-- Append-only by application/DB permissions: do not UPDATE or DELETE ledger rows.
CREATE TABLE wallet_ledger (
    ledger_id        BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    transfer_id      UUID NOT NULL REFERENCES wallet_transfers(request_id),
    player_id        TEXT NOT NULL,
    bucket           diamond_bucket NOT NULL,
    entry_type       diamond_ledger_entry_type NOT NULL,
    amount           BIGINT NOT NULL CHECK (amount > 0),
    created_at       TIMESTAMPTZ NOT NULL DEFAULT now(),
    UNIQUE (transfer_id, player_id, entry_type)
);

CREATE INDEX wallet_ledger_player_created_idx
    ON wallet_ledger (player_id, created_at DESC, ledger_id DESC);

-- Required trusted-server transaction contract:
-- 1. Verify the caller's auth token server-side; derive sender_player_id from it.
--    Never accept sender_player_id as trusted input from the Android client.
-- 2. Validate recipient, positive amount, permitted bucket, account restrictions,
--    and a server-defined transfer limit. Reject self-transfers.
-- 3. Compute payload_sha256 from canonical sender, recipient, bucket and amount.
-- 4. Begin a DB transaction. Attempt to insert wallet_transfers(request_id, ...).
--    If request_id already exists, compare sender and payload hash:
--      - exact match: return the original committed result without applying again;
--      - mismatch: reject as an idempotency-key conflict.
-- 5. Lock the sender and recipient wallet_balances rows in deterministic
--    (player_id, bucket) order using SELECT ... FOR UPDATE. Ensure both rows exist.
-- 6. Confirm sender balance >= amount. Debit sender and credit recipient in the
--    SAME source bucket; increment both revisions. Use checked BIGINT arithmetic.
-- 7. Insert exactly two ledger rows (debit and credit), then COMMIT.
--    Any error must ROLLBACK the transfer row, balance changes and ledger rows.
-- 8. Return success only after commit. On timeout/unknown outcome, retry with the
--    SAME request_id and identical payload; never generate a new ID to retry.
--
-- Additional production requirements not implemented by this schema:
-- server-side auth integration, row/table privileges, rate limits, audit alerts,
-- backup/restore, monitoring, privacy controls, operational procedures and review.
