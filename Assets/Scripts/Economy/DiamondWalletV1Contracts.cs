using System;

namespace NusantaraFPS.Economy
{
    /// <summary>
    /// Canonical /v1 wallet wire snapshot. AccountId is the stable Nusantara
    /// Account ID returned by the trusted backend, never a Unity Player ID.
    /// </summary>
    [Serializable]
    public sealed class DiamondWalletV1Snapshot
    {
        public string accountId;
        public long topUpBalance;
        public long tournamentRewardBalance;
        public string revision;

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;
            if (!DiamondWalletV1ContractValidation.IsIdentifier(accountId, 128) ||
                !DiamondWalletV1ContractValidation.IsIdentifier(revision, 128) ||
                topUpBalance < 0 || tournamentRewardBalance < 0 ||
                topUpBalance > long.MaxValue - tournamentRewardBalance)
            {
                errorCode = "wallet_snapshot_invalid";
                return false;
            }

            return true;
        }
    }

    /// <summary>
    /// Canonical /v1 transfer body. Sender identity is intentionally absent:
    /// the backend derives it from the verified authentication credential.
    /// RecipientAccountId is a Nusantara Account ID, not a Unity Player ID.
    /// </summary>
    [Serializable]
    public sealed class DiamondTransferV1Request
    {
        public string requestId;
        public string recipientAccountId;
        public DiamondBucket sourceBucket;
        public long amount;

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;
            if (!DiamondWalletV1ContractValidation.IsIdentifier(requestId, 128))
            {
                errorCode = "request_id_invalid";
                return false;
            }

            if (!DiamondWalletV1ContractValidation.IsIdentifier(recipientAccountId, 128))
            {
                errorCode = "recipient_account_id_invalid";
                return false;
            }

            if (amount <= 0)
            {
                errorCode = "amount_must_be_positive";
                return false;
            }

            if (sourceBucket != DiamondBucket.TopUp &&
                sourceBucket != DiamondBucket.TournamentReward)
            {
                errorCode = "invalid_source_bucket";
                return false;
            }

            return true;
        }
    }

    /// <summary>
    /// Successful /v1 response. Recipient balances are deliberately omitted
    /// to prevent disclosure of another player's private wallet snapshot.
    /// </summary>
    [Serializable]
    public sealed class DiamondTransferV1Result
    {
        public bool accepted;
        public string transactionId;
        public string errorCode;
        public DiamondWalletV1Snapshot senderWallet;

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;

            if (accepted)
            {
                if (!DiamondWalletV1ContractValidation.IsIdentifier(transactionId, 128) ||
                    !string.IsNullOrWhiteSpace(this.errorCode) ||
                    senderWallet == null ||
                    !senderWallet.TryValidate(out _))
                {
                    errorCode = "transfer_success_payload_invalid";
                    return false;
                }

                return true;
            }

            if (!DiamondWalletV1ContractValidation.IsKnownErrorCode(this.errorCode) ||
                !string.IsNullOrWhiteSpace(transactionId))
            {
                errorCode = "transfer_rejection_payload_invalid";
                return false;
            }

            if (senderWallet != null && !senderWallet.TryValidate(out _))
            {
                errorCode = "transfer_rejection_wallet_invalid";
                return false;
            }

            return true;
        }
    }

    internal static class DiamondWalletV1ContractValidation
    {
        internal static bool IsKnownErrorCode(string value)
        {
            switch (value)
            {
                case "malformed_request":
                case "idempotency_key_mismatch":
                case "unauthorized":
                case "request_id_reused_with_different_payload":
                case "recipient_not_found":
                case "recipient_unavailable":
                case "self_transfer_not_allowed":
                case "insufficient_balance":
                case "transfer_limit_exceeded":
                case "transfer_cooldown_active":
                case "account_restricted":
                case "rate_limited":
                case "transfer_temporarily_unavailable":
                    return true;
                default:
                    return false;
            }
        }

        internal static bool IsIdentifier(string value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value) ||
                value.Length > maxLength ||
                !string.Equals(value, value.Trim(), StringComparison.Ordinal))
                return false;

            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (!((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') ||
                      (c >= '0' && c <= '9') || c == '_' || c == '-'))
                    return false;
            }

            return true;
        }
    }
}
