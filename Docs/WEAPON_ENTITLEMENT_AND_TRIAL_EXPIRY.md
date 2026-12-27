# Weapon entitlement records and trial expiry

## Scope

This document defines the account inventory record for progression weapon rewards. It is a data contract, not a live inventory, randomizer, or backend implementation.

## Entitlement rules

- Every grant has a unique server-generated `grantId`, account `playerId`, catalog `weaponId`, source progression tier, ownership type, and UTC grant timestamp.
- Rank tiers 1–16 grant `Trial` entitlements. The server sets expiry to exactly 72 hours after the server-side grant timestamp.
- Commendation tiers 17–21 grant `Permanent` entitlements. Permanent records have no expiry timestamp.
- A trial expiry is never extended by reopening the app, reconnecting, reinstalling, or replaying a claim request.
- A permanent entitlement must never be downgraded to a trial entitlement.
- The same tier can produce at most one successful reward grant per player, enforced by a unique database constraint on (player_id, source_tier).
- Repeated claim requests return the original grant record. They must not trigger another random weapon roll.
- The weapon pool and random selection are server-owned. Do not accept a client-supplied weapon ID as the reward result.
- Client clocks are display hints only. The server decides whether an entitlement is active.

## Suggested persistence constraints

1. Unique `grant_id`.
2. Unique (`player_id`, `source_tier`) for progression rewards.
3. Trial: `expires_at_utc = granted_at_utc + interval '72 hours'`.
4. Permanent: `expires_at_utc IS NULL`.
5. Check source tier type matches ownership type: tiers 1–16 are trial; tiers 17–21 are permanent.
6. Foreign key to the server's approved weapon catalog.
7. Store all timestamps in UTC; do not calculate expiry from Android device time.

## Claim transaction

1. Verify the player's authentication token and derive account ID from the verified subject.
2. Verify all three linked campaign routes are complete and the requested tier is the next eligible tier.
3. Lock the player's progression row and check whether a grant already exists for that tier.
4. If it exists, return the existing grant unchanged.
5. Select an eligible weapon from the server-side pool using a server-controlled random process.
6. Insert the entitlement and progression update in one atomic transaction.
7. Return the persisted entitlement. On any error, roll back the whole transaction.

## Client responsibilities

The client can render a list of server-issued entitlements and show remaining trial time using server time information. It cannot mint rewards, change expiry, set permanent ownership, or decide the random result. When offline, show the last known state as unverified rather than granting access.

## Current implementation status

`NusantaraWeaponEntitlement.cs` provides a local validation/display model for server-issued records. It validates identifiers, tier-to-ownership mapping, UTC timestamps, exact 72-hour trial expiry, and permanent records without expiry. It does not contact a backend, store inventory, run a randomizer, or grant/equip weapons. It has not been compiled or tested in Unity.
