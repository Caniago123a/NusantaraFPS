using System;

namespace NusantaraFPS.Economy
{
    /// <summary>
    /// Identifies the origin of a diamond balance. Keep these buckets separate
    /// in the authoritative backend ledger even when the UI shows a combined total.
    /// </summary>
    public enum DiamondBucket
    {
        TopUp = 0,
        TournamentReward = 1
    }

    public enum DiamondLedgerOperation
    {
        PurchaseCredit = 0,
        TournamentAward = 1,
        TransferDebit = 2,
        TransferCredit = 3,
        RefundReversal = 4,
        AdminAdjustment = 5
    }

    /// <summary>
    /// Read-only-by-convention wallet snapshot returned by the trusted backend.
    /// The client must never treat this DTO as permission to edit a balance.
    /// </summary>
    [Serializable]
    public sealed class DiamondWalletSnapshot
    {
        public string playerId;
        public long topUpBalance;
        public long tournamentRewardBalance;
        public string revision;

        public long GetBalance(DiamondBucket bucket)
        {
            return bucket == DiamondBucket.TopUp
                ? topUpBalance
                : tournamentRewardBalance;
        }
    }

    /// <summary>
    /// Request to transfer diamonds between players. This is only a request
    /// contract; the server must authenticate, validate, and commit it atomically.
    /// </summary>
    [Serializable]
    public sealed class DiamondTransferRequest
    {
        public string requestId;
        public string senderPlayerId;
        public string recipientPlayerId;
        public DiamondBucket sourceBucket;
        public long amount;
    }

    [Serializable]
    public sealed class DiamondTransferResult
    {
        public bool accepted;
        public string transactionId;
        public string errorCode;
        public DiamondWalletSnapshot senderWallet;
        public DiamondWalletSnapshot recipientWallet;
    }

    /// <summary>
    /// Audit record for one ledger posting. Amount is always a positive integer;
    /// operation determines whether it credits or debits the selected bucket.
    /// </summary>
    [Serializable]
    public sealed class DiamondLedgerEntry
    {
        public string transactionId;
        public string idempotencyKey;
        public string playerId;
        public DiamondBucket bucket;
        public DiamondLedgerOperation operation;
        public long amount;
        public string referenceId;
        public string createdAtUtc;
        public string status;
    }

    public static class DiamondTransferRequestValidator
    {
        /// <summary>
        /// Performs basic client-side input checks only. This is not a security
        /// boundary and must be repeated by the authoritative backend.
        /// </summary>
        public static bool TryValidate(DiamondTransferRequest request, out string errorCode)
        {
            errorCode = null;

            if (request == null)
            {
                errorCode = "request_missing";
                return false;
            }

            if (string.IsNullOrWhiteSpace(request.requestId))
            {
                errorCode = "request_id_missing";
                return false;
            }

            if (string.IsNullOrWhiteSpace(request.senderPlayerId) ||
                string.IsNullOrWhiteSpace(request.recipientPlayerId))
            {
                errorCode = "player_id_missing";
                return false;
            }

            if (string.Equals(
                request.senderPlayerId.Trim(),
                request.recipientPlayerId.Trim(),
                StringComparison.Ordinal))
            {
                errorCode = "same_sender_and_recipient";
                return false;
            }

            if (request.amount <= 0)
            {
                errorCode = "amount_must_be_positive";
                return false;
            }

            if (request.sourceBucket != DiamondBucket.TopUp &&
                request.sourceBucket != DiamondBucket.TournamentReward)
            {
                errorCode = "invalid_source_bucket";
                return false;
            }

            return true;
        }
    }
}
