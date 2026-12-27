using System.Reflection;
using NUnit.Framework;
using NusantaraFPS.Economy;

namespace NusantaraFPS.Economy.Tests
{
    public sealed class DiamondWalletV2ContractsTests
    {
        [Test]
        public void Snapshot_ValidatesSeparateBucketsAndTotal()
        {
            var snapshot = new DiamondWalletV2Snapshot
            {
                topUpBalance = 25,
                tournamentRewardBalance = 40,
                revision = "rev_2"
            };

            Assert.IsTrue(snapshot.TryValidate(out var error));
            Assert.IsNull(error);
            Assert.IsTrue(snapshot.TryGetTotalBalance(out var total));
            Assert.AreEqual(65, total);
        }

        [Test]
        public void Snapshot_RejectsNegativeBalancesOverflowAndMissingRevision()
        {
            var snapshot = ValidSnapshot();
            snapshot.topUpBalance = -1;
            Assert.IsFalse(snapshot.TryValidate(out _));

            snapshot.topUpBalance = long.MaxValue;
            snapshot.tournamentRewardBalance = 1;
            Assert.IsFalse(snapshot.TryValidate(out _));

            snapshot.topUpBalance = 1;
            snapshot.tournamentRewardBalance = 1;
            snapshot.revision = " ";
            Assert.IsFalse(snapshot.TryValidate(out _));

            snapshot.revision = new string('r', 257);
            Assert.IsFalse(snapshot.TryValidate(out _));
        }

        [TestCase(DiamondBucket.TopUp)]
        [TestCase(DiamondBucket.TournamentReward)]
        public void Request_AcceptsBothTransferableProvenanceBuckets(DiamondBucket bucket)
        {
            var request = ValidRequest();
            request.sourceBucket = bucket;

            Assert.IsTrue(request.TryValidate(out var error));
            Assert.IsNull(error);
            Assert.IsTrue(request.TryValidateIdempotencyHeader("request_001", out error));
            Assert.IsNull(error);
        }

        [Test]
        public void Request_RejectsMissingPublicRecipientAndInvalidAmount()
        {
            var request = ValidRequest();
            request.recipientPublicPlayerId = " ";
            Assert.IsFalse(request.TryValidate(out var error));
            Assert.AreEqual("recipient_public_player_id_invalid", error);

            request.recipientPublicPlayerId = new string('P', 129);
            Assert.IsFalse(request.TryValidate(out error));
            Assert.AreEqual("recipient_public_player_id_invalid", error);

            request = ValidRequest();
            request.amount = 0;
            Assert.IsFalse(request.TryValidate(out error));
            Assert.AreEqual("amount_must_be_positive", error);

            request.amount = -1;
            Assert.IsFalse(request.TryValidate(out error));
            Assert.AreEqual("amount_must_be_positive", error);
        }

        [Test]
        public void Request_RejectsIdempotencyHeaderMismatch()
        {
            var request = ValidRequest();
            Assert.IsFalse(request.TryValidateIdempotencyHeader("different_key", out var error));
            Assert.AreEqual("idempotency_key_mismatch", error);
        }

        [Test]
        public void TransferResult_RejectsMalformedServerResponses()
        {
            var result = new DiamondTransferV2Result
            {
                accepted = true,
                transactionId = "txn_001",
                senderWallet = ValidSnapshot()
            };

            Assert.IsTrue(result.TryValidate(out var error));
            Assert.IsNull(error);

            result.transactionId = new string('t', 257);
            Assert.IsFalse(result.TryValidate(out error));
            Assert.AreEqual("transfer_success_payload_invalid", error);

            result.transactionId = "txn_001";
            result.senderWallet = null;
            Assert.IsFalse(result.TryValidate(out error));
            Assert.AreEqual("transfer_success_payload_invalid", error);

            result.senderWallet = ValidSnapshot();
            result.accepted = false;
            Assert.IsFalse(result.TryValidate(out error));
            Assert.AreEqual("transfer_success_payload_invalid", error);
        }

        [TestCase("unauthorized")]
        [TestCase("recipient_not_found")]
        [TestCase("request_id_reused_with_different_payload")]
        public void Error_AcceptsKnownV2Codes(string code)
        {
            var response = new DiamondWalletV2Error
            {
                errorCode = code,
                message = "Safe message"
            };

            Assert.IsTrue(response.TryValidate(out var error));
            Assert.IsNull(error);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("unknown_internal_error")]
        public void Error_RejectsUnknownCodes(string code)
        {
            var response = new DiamondWalletV2Error { errorCode = code };
            Assert.IsFalse(response.TryValidate(out var error));
            Assert.AreEqual("wallet_error_payload_invalid", error);
        }

        [Test]
        public void V2WireDtos_DoNotExposeInternalOrV1RecipientIdentifiers()
        {
            AssertNoField(typeof(DiamondWalletV2Snapshot), "accountId", "game_account_id", "playerId");
            AssertNoField(typeof(DiamondTransferV2Request), "accountId", "game_account_id",
                "senderAccountId", "recipientAccountId", "recipientPlayerId");
            AssertNoField(typeof(DiamondTransferV2Result), "accountId", "game_account_id",
                "recipientWallet");
        }

        private static void AssertNoField(System.Type type, params string[] forbiddenNames)
        {
            foreach (string name in forbiddenNames)
                Assert.IsNull(type.GetField(name, BindingFlags.Instance | BindingFlags.Public));
        }

        private static DiamondWalletV2Snapshot ValidSnapshot()
        {
            return new DiamondWalletV2Snapshot
            {
                topUpBalance = 10,
                tournamentRewardBalance = 20,
                revision = "rev_2"
            };
        }

        private static DiamondTransferV2Request ValidRequest()
        {
            return new DiamondTransferV2Request
            {
                requestId = "request_001",
                recipientPublicPlayerId = "NUS-PLAYER-002",
                sourceBucket = DiamondBucket.TopUp,
                amount = 5
            };
        }
    }
}
