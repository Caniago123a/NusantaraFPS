using NUnit.Framework;
using NusantaraFPS.Economy;

namespace NusantaraFPS.Economy.Tests
{
    public sealed class DiamondWalletV1ContractsTests
    {
        [Test]
        public void WalletSnapshot_AcceptsCanonicalAccountIdAndSeparateBalances()
        {
            var snapshot = new DiamondWalletV1Snapshot
            {
                accountId = "account_001",
                topUpBalance = 25,
                tournamentRewardBalance = 40,
                revision = "rev_1"
            };

            Assert.IsTrue(snapshot.TryValidate(out var error));
            Assert.IsNull(error);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase(" account_001")]
        [TestCase("account 001")]
        public void WalletSnapshot_RejectsInvalidAccountId(string accountId)
        {
            var snapshot = new DiamondWalletV1Snapshot
            {
                accountId = accountId,
                topUpBalance = 1,
                tournamentRewardBalance = 2,
                revision = "rev_1"
            };

            Assert.IsFalse(snapshot.TryValidate(out var error));
            Assert.AreEqual("wallet_snapshot_invalid", error);
        }

        [Test]
        public void WalletSnapshot_RejectsNegativeBalancesAndOverflow()
        {
            var snapshot = new DiamondWalletV1Snapshot
            {
                accountId = "account_001",
                topUpBalance = -1,
                tournamentRewardBalance = 0,
                revision = "rev_1"
            };
            Assert.IsFalse(snapshot.TryValidate(out _));

            snapshot.topUpBalance = long.MaxValue;
            snapshot.tournamentRewardBalance = 1;
            Assert.IsFalse(snapshot.TryValidate(out _));
        }

        [TestCase(DiamondBucket.TopUp)]
        [TestCase(DiamondBucket.TournamentReward)]
        public void TransferRequest_AcceptsBothTransferableBuckets(DiamondBucket bucket)
        {
            var request = new DiamondTransferV1Request
            {
                requestId = "request_001",
                recipientAccountId = "account_002",
                sourceBucket = bucket,
                amount = 10
            };

            Assert.IsTrue(request.TryValidate(out var error));
            Assert.IsNull(error);
        }

        [Test]
        public void TransferRequest_RejectsUnityStyleWhitespaceOrMissingRecipient()
        {
            var request = new DiamondTransferV1Request
            {
                requestId = "request_001",
                recipientAccountId = " ",
                sourceBucket = DiamondBucket.TopUp,
                amount = 10
            };

            Assert.IsFalse(request.TryValidate(out var error));
            Assert.AreEqual("recipient_account_id_invalid", error);
        }

        [Test]
        public void TransferRequest_RejectsInvalidAmountAndBucket()
        {
            var request = new DiamondTransferV1Request
            {
                requestId = "request_001",
                recipientAccountId = "account_002",
                sourceBucket = DiamondBucket.TopUp,
                amount = 0
            };
            Assert.IsFalse(request.TryValidate(out var error));
            Assert.AreEqual("amount_must_be_positive", error);

            request.amount = 1;
            request.sourceBucket = (DiamondBucket)99;
            Assert.IsFalse(request.TryValidate(out error));
            Assert.AreEqual("invalid_source_bucket", error);
        }

        [Test]
        public void TransferResult_RequiresAcceptedSenderSnapshotAndTransactionId()
        {
            var result = new DiamondTransferV1Result
            {
                accepted = true,
                transactionId = "txn_001",
                senderWallet = new DiamondWalletV1Snapshot
                {
                    accountId = "account_001",
                    topUpBalance = 10,
                    tournamentRewardBalance = 20,
                    revision = "rev_2"
                }
            };

            Assert.IsTrue(result.TryValidate(out var error));
            Assert.IsNull(error);

            result.senderWallet = null;
            Assert.IsFalse(result.TryValidate(out error));
            Assert.AreEqual("transfer_success_payload_invalid", error);
        }

        [TestCase("insufficient_balance")]
        [TestCase("unauthorized")]
        [TestCase("transfer_temporarily_unavailable")]
        public void TransferResult_AcceptsDocumentedBusinessRejectionCodes(string code)
        {
            var result = new DiamondTransferV1Result
            {
                accepted = false,
                errorCode = code
            };

            Assert.IsTrue(result.TryValidate(out var error));
            Assert.IsNull(error);
        }

        [TestCase("made_up_error")]
        [TestCase("internal_stack_trace")]
        [TestCase("")]
        [TestCase(null)]
        public void TransferResult_RejectsUnknownOrEmptyRejectionCodes(string code)
        {
            var result = new DiamondTransferV1Result
            {
                accepted = false,
                errorCode = code
            };

            Assert.IsFalse(result.TryValidate(out var error));
            Assert.AreEqual("transfer_rejection_payload_invalid", error);
        }

        [Test]
        public void TransferResult_RejectsWalletSnapshotOnBusinessRejection()
        {
            var result = new DiamondTransferV1Result
            {
                accepted = false,
                errorCode = "insufficient_balance",
                senderWallet = new DiamondWalletV1Snapshot
                {
                    accountId = "account_1",
                    topUpBalance = 0,
                    tournamentRewardBalance = 10,
                    revision = "rev_2"
                }
            };

            Assert.IsFalse(result.TryValidate(out var error));
            Assert.AreEqual("transfer_rejection_payload_invalid", error);
        }
    }
}
