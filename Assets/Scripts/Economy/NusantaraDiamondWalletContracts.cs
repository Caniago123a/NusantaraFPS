using System;
using System.Collections.Generic;
using System.Globalization;

namespace NusantaraFPS.Economy
{
    public enum NusantaraDiamondBucket
    {
        Purchased = 0,
        TournamentPrize = 1
    }

    public enum NusantaraDiamondTransactionSource
    {
        TopUp = 0,
        TournamentPrize = 1,
        StorePurchase = 2,
        TournamentTransfer = 3
    }

    public enum NusantaraDiamondTransactionDirection
    {
        Credit = 0,
        Debit = 1
    }

    /// <summary>
    /// Server-provided wallet snapshot. Purchased diamonds and tournament
    /// prize diamonds remain separate so transfer rules can be enforced.
    /// This DTO is not a wallet service or proof of a trusted response.
    /// </summary>
    [Serializable]
    public sealed class NusantaraDiamondWalletSnapshot
    {
        public string revision;
        public long purchasedDiamondBalance;
        public long tournamentPrizeDiamondBalance;

        public bool TryGetTotalBalance(out long total)
        {
            total = 0;
            if (purchasedDiamondBalance < 0 || tournamentPrizeDiamondBalance < 0 ||
                purchasedDiamondBalance > long.MaxValue - tournamentPrizeDiamondBalance)
                return false;

            total = purchasedDiamondBalance + tournamentPrizeDiamondBalance;
            return true;
        }

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;
            if (!IsIdentifier(revision) || !TryGetTotalBalance(out _))
            {
                errorCode = "diamond_wallet_snapshot_invalid";
                return false;
            }

            return true;
        }

        private static bool IsIdentifier(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 80)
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

    /// <summary>
    /// Read-only ledger entry returned by the trusted wallet service.
    /// Tournament transfers are restricted to the tournament-prize bucket.
    /// </summary>
    [Serializable]
    public sealed class NusantaraDiamondTransaction
    {
        public string transactionId;
        public string createdAtUtc;
        public NusantaraDiamondBucket bucket;
        public NusantaraDiamondTransactionSource source;
        public NusantaraDiamondTransactionDirection direction;
        public long amount;
        public string counterpartyPlayerId;

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;
            if (!IsIdentifier(transactionId) || amount <= 0 ||
                !Enum.IsDefined(typeof(NusantaraDiamondBucket), bucket) ||
                !Enum.IsDefined(typeof(NusantaraDiamondTransactionSource), source) ||
                !Enum.IsDefined(typeof(NusantaraDiamondTransactionDirection), direction))
            {
                errorCode = "diamond_transaction_fields_invalid";
                return false;
            }

            DateTimeOffset parsedTime;
            if (string.IsNullOrWhiteSpace(createdAtUtc) ||
                !DateTimeOffset.TryParse(createdAtUtc, CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind, out parsedTime) ||
                parsedTime.Offset != TimeSpan.Zero)
            {
                errorCode = "diamond_transaction_timestamp_invalid";
                return false;
            }

            if (source == NusantaraDiamondTransactionSource.TopUp &&
                (bucket != NusantaraDiamondBucket.Purchased ||
                 direction != NusantaraDiamondTransactionDirection.Credit))
            {
                errorCode = "diamond_topup_bucket_or_direction_invalid";
                return false;
            }

            if (source == NusantaraDiamondTransactionSource.TournamentPrize &&
                (bucket != NusantaraDiamondBucket.TournamentPrize ||
                 direction != NusantaraDiamondTransactionDirection.Credit))
            {
                errorCode = "diamond_tournament_prize_bucket_or_direction_invalid";
                return false;
            }

            if (source == NusantaraDiamondTransactionSource.StorePurchase &&
                direction != NusantaraDiamondTransactionDirection.Debit)
            {
                errorCode = "diamond_store_purchase_direction_invalid";
                return false;
            }

            if (source == NusantaraDiamondTransactionSource.TournamentTransfer)
            {
                if (bucket != NusantaraDiamondBucket.TournamentPrize ||
                    string.IsNullOrWhiteSpace(counterpartyPlayerId) ||
                    counterpartyPlayerId.Length > 80)
                {
                    errorCode = "diamond_tournament_transfer_invalid";
                    return false;
                }
            }
            else if (!string.IsNullOrWhiteSpace(counterpartyPlayerId))
            {
                errorCode = "diamond_transaction_counterparty_unexpected";
                return false;
            }

            return true;
        }

        private static bool IsIdentifier(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 100)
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

    [Serializable]
    public sealed class NusantaraDiamondTransactionHistory
    {
        public string revision;
        public List<NusantaraDiamondTransaction> transactions =
            new List<NusantaraDiamondTransaction>();

        public bool TryValidate(out string errorCode)
        {
            errorCode = null;
            if (string.IsNullOrWhiteSpace(revision) || revision.Length > 80 ||
                transactions == null || transactions.Count > 500)
            {
                errorCode = "diamond_transaction_history_invalid";
                return false;
            }

            for (int i = 0; i < transactions.Count; i++)
            {
                NusantaraDiamondTransaction transaction = transactions[i];
                if (transaction == null || !transaction.TryValidate(out _))
                {
                    errorCode = "diamond_transaction_entry_invalid";
                    return false;
                }

                for (int j = 0; j < i; j++)
                {
                    if (string.Equals(transactions[j].transactionId,
                        transaction.transactionId, StringComparison.Ordinal))
                    {
                        errorCode = "diamond_transaction_duplicate_id";
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
