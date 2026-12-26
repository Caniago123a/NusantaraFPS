using System;

namespace NusantaraFPS.Economy
{
    /// <summary>
    /// Identifies the origin of a diamond balance. The backend must preserve
    /// this provenance when diamonds are transferred between players.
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
            switch (bucket)
            {
                case DiamondBucket.TopUp:
                    return topUpBalance;
                case DiamondBucket.TournamentReward:
                    return tournamentRewardBalance;
                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(bucket), bucket, "Unknown diamond bucket.");
            }
        }

        /// <summary>
        /// Returns false for invalid negative balances or integer overflow.
        /// This is display/data validation, not an authority to spend diamonds.
        /// </summary>
        public bool TryGetTotalBalance(out long total)
        {
            total = 0;

            if (topUpBalance < 0 || tournamentRewardBalance < 0)
                return false;

            try
            {
                total = checked(topUpBalance + tournamentRewardBalance);
                return true;
            }
            catch (OverflowException)
            {
                total = 0;
                return false;
            }
        }
    }

    /// <summary>
    /// Transfer request sent by an authenticated client.
    /// Deliberately contains no senderPlayerId: the backend must derive the
    /// sender identity from the verified authentication token/session.
    /// </summary>
    [Serializable]
    public sealed class DiamondTransferRequest
    {
        public string requestId;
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
        public const int MaxRequestIdLength = 128;
        public const int MaxRecipientPlayerIdLength = 128;

        /// <summary>
        /// Performs basic client-side input checks only. This is not a security
        /// boundary; the backend must repeat validation and derive the sender
        /// identity from the authenticated session.
        /// </summary>
        public static bool TryValidate(
            DiamondTransferRequest request,
            out string errorCode)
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

            if (request.requestId.Length > MaxRequestIdLength)
            {
                errorCode = "request_id_too_long";
                return false;
            }

            if (string.IsNullOrWhiteSpace(request.recipientPlayerId))
            {
                errorCode = "recipient_player_id_missing";
                return false;
            }

            if (request.recipientPlayerId.Length > MaxRecipientPlayerIdLength)
            {
                errorCode = "recipient_player_id_too_long";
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
