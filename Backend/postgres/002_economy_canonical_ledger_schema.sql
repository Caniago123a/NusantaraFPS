-- NusantaraFPS Economy canonical ledger schema — migration 002
-- STATUS: DESIGN DRAFT ONLY. NOT DEPLOYED OR EXECUTED.
-- Review against the selected PostgreSQL version and the live schema before use.
-- Keep migration 001 immutable if it has ever been applied. This file is additive.
-- All writes must be issued by a trusted backend transaction, never Android clients.
-- IDENTITY NOTE: legacy column name player_id below must store the stable internal Nusantara Account ID,
-- never the Unity Authentication Player ID. Rename to account_id only in a reviewed additive migration
-- before deployment; do not edit an already-applied migration in place.

-- Canonical internal vocabulary:
-- top_up = Purchased / TopUp provenance
-- tournament_reward = TournamentPrize / TournamentReward provenance
-- API adapters may expose legacy names, but storage uses only these values.

CREATE TYPE economy_bucket AS ENUM ('top_up', 'tournament_reward');
CREATE TYPE economy_operation AS ENUM (
    'top_up_credit',
    'tournament_reward_credit',
    'player_transfer',
    'store_purchase',
    'refund_reversal',
    'chargeback_reversal',
    'admin_adjustment'
);
CREATE TYPE economy_direction AS ENUM ('credit', 'debit');
CREATE TYPE economy_transaction_status AS ENUM ('pending', 'posted', 'reversed', 'rejected');

-- A transaction is the idempotency and audit envelope for one logical command.
CREATE TABLE economy_transactions (
    transaction_id       UUID PRIMARY KEY,
    actor_player_id      TEXT NOT NULL,
    operation            economy_operation NOT NULL,
    idempotency_key      TEXT NOT NULL CHECK (length(idempotency_key) BETWEEN 1 AND 128),
    payload_sha256       CHAR(64) NOT NULL CHECK (payload_sha256 ~ '^[0-9a-f]{64}$'),
    status               economy_transaction_status NOT NULL DEFAULT 'pending',
    source_reference     TEXT,
    policy_version       TEXT NOT NULL,
    created_at           TIMESTAMPTZ NOT NULL DEFAULT now(),
    posted_at            TIMESTAMPTZ,
    UNIQUE (actor_player_id, operation, idempotency_key),
    CHECK ((status = 'posted' AND posted_at IS NOT NULL) OR
           (status <> 'posted' AND posted_at IS NULL))
);

CREATE INDEX economy_transactions_actor_created_idx
    ON economy_transactions (actor_player_id, created_at DESC);

-- Balance rows are projections for fast reads, not the sole financial history.
CREATE TABLE economy_wallet_balances (
    player_id            TEXT NOT NULL,
    bucket               economy_bucket NOT NULL,
    balance              BIGINT NOT NULL DEFAULT 0 CHECK (balance >= 0),
    revision             BIGINT NOT NULL DEFAULT 0 CHECK (revision >= 0),
    updated_at           TIMESTAMPTZ NOT NULL DEFAULT now(),
    PRIMARY KEY (player_id, bucket)
);

-- Append-only postings. Reversals add compensating rows; never edit/delete history.
CREATE TABLE economy_ledger_entries (
    entry_id             BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    transaction_id       UUID NOT NULL REFERENCES economy_transactions(transaction_id),
    line_number          SMALLINT NOT NULL CHECK (line_number > 0),
    player_id            TEXT NOT NULL,
    bucket               economy_bucket NOT NULL,
    direction            economy_direction NOT NULL,
    amount               BIGINT NOT NULL CHECK (amount > 0),
    source_reference     TEXT,
    created_at           TIMESTAMPTZ NOT NULL DEFAULT now(),
    UNIQUE (transaction_id, line_number)
);

CREATE INDEX economy_ledger_player_history_idx
    ON economy_ledger_entries (player_id, created_at DESC, entry_id DESC);
CREATE INDEX economy_ledger_source_reference_idx
    ON economy_ledger_entries (source_reference)
    WHERE source_reference IS NOT NULL;

-- Google Play receipt registry: persist hashes/identifiers, not reusable secrets.
CREATE TABLE verified_store_purchases (
    purchase_record_id   UUID PRIMARY KEY,
    player_id            TEXT NOT NULL,
    provider             TEXT NOT NULL CHECK (provider = 'google_play'),
    package_name         TEXT NOT NULL,
    product_id           TEXT NOT NULL,
    purchase_token_hash  CHAR(64) NOT NULL UNIQUE
                         CHECK (purchase_token_hash ~ '^[0-9a-f]{64}$'),
    provider_order_id    TEXT UNIQUE,
    quantity             INTEGER NOT NULL CHECK (quantity > 0),
    diamond_amount       BIGINT NOT NULL CHECK (diamond_amount > 0),
    provider_state       TEXT NOT NULL,
    verification_version TEXT NOT NULL,
    transaction_id       UUID UNIQUE REFERENCES economy_transactions(transaction_id),
    purchased_at         TIMESTAMPTZ,
    verified_at          TIMESTAMPTZ NOT NULL DEFAULT now(),
    revoked_at           TIMESTAMPTZ
);

-- Server-issued tournament award inbox. Unique award prevents duplicate credits.
CREATE TABLE verified_tournament_awards (
    award_id              TEXT PRIMARY KEY CHECK (length(award_id) BETWEEN 1 AND 128),
    tournament_id         TEXT NOT NULL,
    finalized_match_ref   TEXT NOT NULL,
    player_id             TEXT NOT NULL,
    diamond_amount        BIGINT NOT NULL CHECK (diamond_amount > 0),
    policy_version        TEXT NOT NULL,
    issuer_service        TEXT NOT NULL,
    verified_at           TIMESTAMPTZ NOT NULL DEFAULT now(),
    transaction_id        UUID UNIQUE REFERENCES economy_transactions(transaction_id)
);

-- Store purchase envelope. The trusted catalog revision and price are server-resolved.
CREATE TABLE economy_store_orders (
    order_id               UUID PRIMARY KEY,
    player_id              TEXT NOT NULL,
    catalog_item_id        TEXT NOT NULL,
    catalog_revision       TEXT NOT NULL,
    price_diamonds         BIGINT NOT NULL CHECK (price_diamonds > 0),
    spend_bucket           economy_bucket NOT NULL,
    transaction_id         UUID UNIQUE REFERENCES economy_transactions(transaction_id),
    created_at             TIMESTAMPTZ NOT NULL DEFAULT now()
);

-- Transactional outbox for notifications/projections. Consumers must deduplicate event_id.
CREATE TABLE economy_outbox (
    event_id               UUID PRIMARY KEY,
    transaction_id         UUID NOT NULL REFERENCES economy_transactions(transaction_id),
    event_type             TEXT NOT NULL,
    payload_version        TEXT NOT NULL,
    payload_json           JSONB NOT NULL,
    created_at             TIMESTAMPTZ NOT NULL DEFAULT now(),
    published_at           TIMESTAMPTZ,
    attempt_count          INTEGER NOT NULL DEFAULT 0 CHECK (attempt_count >= 0)
);

CREATE INDEX economy_outbox_pending_idx
    ON economy_outbox (created_at)
    WHERE published_at IS NULL;

-- REQUIRED BACKEND TRANSACTION RULES (not implemented by DDL):
-- A. Authenticate/verify caller and derive internal player ID server-side.
-- B. Canonicalize operation + actor + key + payload; compare hash on idempotent retry.
--    Same key/same payload returns original outcome; same key/different payload rejects.
-- C. Lock all affected (player_id,bucket) balance rows in deterministic order.
-- D. In one DB transaction: create transaction envelope, validate source reference,
--    write all ledger lines, update balance projections/revisions, mark posted,
--    and insert outbox event. Any failure rolls back every write.
-- E. Transfer: exactly one debit and one credit of identical amount in identical bucket.
--    Both top_up and tournament_reward buckets are transferable.
-- F. TopUp credit only after provider-side purchase verification; never trust client receipt claims.
-- G. Tournament credit only after authenticated award verification and finalization/dispute gates.
-- H. Store debit and inventory grant must share an atomic/recoverable transaction boundary.
-- I. Refund/chargeback/admin adjustment are compensating postings referencing original entries;
--    no historical ledger row is updated or deleted.
-- J. Reconciliation recomputes balances from posted ledger rows and alerts on mismatch.
-- K. DB roles, RLS/privileges, triggers/procedures, backup, retention, and restore are separate
--    reviewed deployment work. This schema alone does not enforce the full contract.
