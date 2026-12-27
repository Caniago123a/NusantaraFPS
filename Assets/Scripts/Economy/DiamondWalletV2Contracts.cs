using System;

namespace NusantaraFPS.Economy
{
    /// <summary>
    /// Client wire contracts for the separate /v2 wallet draft.
    /// These DTOs intentionally contain no internal account identifier or
    /// recipientAccountId. They are not compatible with v1 DTOs.
    /// </summary>
    [Serializable]
    public sealed class DiamondWalletV2Snapshot
    {
        public long topUpBalance;
        public long tournamentRewardBalance;
        public string revision;

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;
            if (topUpBalance < 0 || tournamentRewardBalance < 0 ||
                topUpBalance > long.MaxValue - tournamentRewardBalance ||
                string.IsNullOrWhiteSpace(revision) || revision.Length > 256)
            {
                errorCode = "wallet_snapshot_invalid";
                return false;
            }

            return true;
        }

        public bool TryGetTotalBalance(out long total)
        {
            total = 0;
            if (!TryValidate(out _))
                return false;

            total = topUpBalance + tournamentRewardBalance;
            return true;
        }
    }

    /// <summary>
    /// /v2/wallet/transfers request body. Sender identity is derived by the
    /// server from the verified Nusantara game-session credential.
    /// recipientPublicPlayerId is a public lookup key, never an owner key.
    /// </summary>
    [Serializable]
    public sealed class DiamondTransferV2Request
    {
        public string requestId;
        public string recipientPublicPlayerId;
        public DiamondBucket sourceBucket;
        public long amount;

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;
            if (string.IsNullOrWhiteSpace(requestId) || requestId.Length > 128)
            {
                errorCode = "request_id_invalid";
                return false;
            }

            if (string.IsNullOrWhiteSpace(recipientPublicPlayerId) || recipientPublicPlayerId.Length > 128)
            {
                errorCode = "recipient_public_player_id_invalid";
                return false;
            }

            if (sourceBucket != DiamondBucket.TopUp &&
                sourceBucket != DiamondBucket.TournamentReward)
            {
                errorCode = "invalid_source_bucket";
                return false;
            }

            if (amount <= 0)
            {
                errorCode = "amount_must_be_positive";
                return false;
            }

            return true;
        }

        /// <summary>
        /// The v2 draft requires Idempotency-Key to exactly equal requestId.
        /// </summary>
        public bool TryValidateIdempotencyHeader(
            string idempotencyKey,
            out string errorCode)
        {
            errorCode = null;
            if (!TryValidate(out errorCode))
                return false;

            if (!string.Equals(requestId, idempotencyKey, StringComparison.Ordinal))
            {
                errorCode = "idempotency_key_mismatch";
                return false;
            }

            return true;
        }
    }

    /// <summary>
    /// Successful /v2 response. Only the sender wallet is returned.
    /// The v2 draft has no recipient wallet or internal account identifier.
    /// </summary>
    [Serializable]
    public sealed class DiamondTransferV2Result
    {
        public bool accepted;
        public string transactionId;
        public DiamondWalletV2Snapshot senderWallet;

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;
            if (!accepted ||
                string.IsNullOrWhiteSpace(transactionId) ||
                transactionId.Length > 256 ||
                senderWallet == null ||
                !senderWallet.TryValidate(out _))
            {
                errorCode = "transfer_success_payload_invalid";
                return false;
            }

            return true;
        }
    }

    /// <summary>
    /// Stable machine-readable errors from the v2 OpenAPI draft.
    /// Unknown codes are rejected rather than silently reinterpreted.
    /// </summary>
    [Serializable]
    public sealed class DiamondWalletV2Error
    {
        public string errorCode;
        public string message;

        public bool TryValidate(out string validationErrorCode)
        {
            validationErrorCode = null;
            if (!IsKnownErrorCode(errorCode) ||
                (message != null && message.Length > 256))
            {
                validationErrorCode = "wallet_error_payload_invalid";
                return false;
            }

            return true;
        }

        public static bool IsKnownErrorCode(string value)
        {
            switch (value)
            {
                case "malformed_request":
                case "idempotency_key_mismatch":
                case "request_id_reused_with_different_payload":
                case "recipient_not_found":
                case "recipient_unavailable":
                case "self_transfer_not_allowed":
                case "insufficient_balance":
                case "transfer_limit_exceeded":
                case "transfer_cooldown_active":
                case "account_restricted":
                case "unauthorized":
                case "rate_limited":
                case "transfer_temporarily_unavailable":
                    return true;
                default:
                    return false;
            }
        }
    }
}
