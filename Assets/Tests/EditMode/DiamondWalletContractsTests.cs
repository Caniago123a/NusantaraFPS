using System;
using NUnit.Framework;
using NusantaraFPS.Economy;

namespace NusantaraFPS.Economy.Tests
{
    public sealed class DiamondWalletContractsTests
    {
        [Test]
        public void Validator_RejectsNullRequest()
        {
            Assert.IsFalse(
                DiamondTransferRequestValidator.TryValidate(null, out var error));
            Assert.AreEqual("request_missing", error);
        }

        [Test]
        public void Validator_AcceptsValidTopUpTransferRequest()
        {
            var request = new DiamondTransferRequest
            {
                requestId = "request-001",
                recipientPlayerId = "player-002",
                sourceBucket = DiamondBucket.TopUp,
                amount = 10
            };

            Assert.IsTrue(
                DiamondTransferRequestValidator.TryValidate(request, out var error));
            Assert.IsNull(error);
        }

        [TestCase("", "request_id_missing")]
        [TestCase("   ", "request_id_missing")]
        public void Validator_RejectsMissingRequestId(string requestId, string expectedError)
        {
            var request = ValidRequest();
            request.requestId = requestId;

            Assert.IsFalse(
                DiamondTransferRequestValidator.TryValidate(request, out var error));
            Assert.AreEqual(expectedError, error);
        }

        [Test]
        public void Validator_RejectsRequestIdLongerThanLimit()
        {
            var request = ValidRequest();
            request.requestId = new string('r',
                DiamondTransferRequestValidator.MaxRequestIdLength + 1);

            Assert.IsFalse(
                DiamondTransferRequestValidator.TryValidate(request, out var error));
            Assert.AreEqual("request_id_too_long", error);
        }

        [Test]
        public void Validator_RejectsMissingRecipient()
        {
            var request = ValidRequest();
            request.recipientPlayerId = " ";

            Assert.IsFalse(
                DiamondTransferRequestValidator.TryValidate(request, out var error));
            Assert.AreEqual("recipient_player_id_missing", error);
        }

        [Test]
        public void Validator_RejectsNonPositiveAmount()
        {
            var request = ValidRequest();
            request.amount = 0;

            Assert.IsFalse(
                DiamondTransferRequestValidator.TryValidate(request, out var error));
            Assert.AreEqual("amount_must_be_positive", error);

            request.amount = -1;
            Assert.IsFalse(
                DiamondTransferRequestValidator.TryValidate(request, out error));
            Assert.AreEqual("amount_must_be_positive", error);
        }

        [Test]
        public void Validator_RejectsUnknownBucket()
        {
            var request = ValidRequest();
            request.sourceBucket = (DiamondBucket)99;

            Assert.IsFalse(
                DiamondTransferRequestValidator.TryValidate(request, out var error));
            Assert.AreEqual("invalid_source_bucket", error);
        }

        [Test]
        public void WalletSnapshot_ReturnsSeparateBucketBalances()
        {
            var wallet = new DiamondWalletSnapshot
            {
                topUpBalance = 25,
                tournamentRewardBalance = 40
            };

            Assert.AreEqual(25, wallet.GetBalance(DiamondBucket.TopUp));
            Assert.AreEqual(40, wallet.GetBalance(DiamondBucket.TournamentReward));
        }

        [Test]
        public void WalletSnapshot_RejectsNegativeBalancesAndOverflow()
        {
            var wallet = new DiamondWalletSnapshot
            {
                topUpBalance = -1,
                tournamentRewardBalance = 10
            };

            Assert.IsFalse(wallet.TryGetTotalBalance(out var total));
            Assert.AreEqual(0, total);

            wallet.topUpBalance = long.MaxValue;
            wallet.tournamentRewardBalance = 1;

            Assert.IsFalse(wallet.TryGetTotalBalance(out total));
            Assert.AreEqual(0, total);
        }

        [Test]
        public void WalletSnapshot_CalculatesValidTotal()
        {
            var wallet = new DiamondWalletSnapshot
            {
                topUpBalance = 25,
                tournamentRewardBalance = 40
            };

            Assert.IsTrue(wallet.TryGetTotalBalance(out var total));
            Assert.AreEqual(65, total);
        }

        private static DiamondTransferRequest ValidRequest()
        {
            return new DiamondTransferRequest
            {
                requestId = "request-001",
                recipientPlayerId = "player-002",
                sourceBucket = DiamondBucket.TournamentReward,
                amount = 5
            };
        }
    }
}
