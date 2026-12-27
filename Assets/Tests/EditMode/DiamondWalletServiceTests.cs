using System;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using NusantaraFPS.Economy;

namespace NusantaraFPS.Economy.Tests
{
    public sealed class DiamondWalletServiceTests
    {
        [Test]
        public void Constructor_RejectsMissingTransport()
        {
            Assert.Throws<ArgumentNullException>(
                () => new DiamondWalletService(null));
        }

        [Test]
        public void CreateTransferRequest_GeneratesRequestIdAndKeepsBucket()
        {
            var request = DiamondWalletService.CreateTransferRequest(
                "player-002", DiamondBucket.TopUp, 15);

            Assert.IsFalse(string.IsNullOrWhiteSpace(request.requestId));
            Assert.AreEqual("player-002", request.recipientPlayerId);
            Assert.AreEqual(DiamondBucket.TopUp, request.sourceBucket);
            Assert.AreEqual(15, request.amount);
        }

        [Test]
        public void CreateTransferRequest_RejectsInvalidInput()
        {
            Assert.Throws<ArgumentException>(
                () => DiamondWalletService.CreateTransferRequest(
                    " ", DiamondBucket.TopUp, 15));

            Assert.Throws<ArgumentException>(
                () => DiamondWalletService.CreateTransferRequest(
                    "player-002", DiamondBucket.TopUp, 0));
        }

        [Test]
        public async Task LoadWalletAsync_ReturnsBackendSnapshot()
        {
            var expected = new DiamondWalletSnapshot
            {
                topUpBalance = 20,
                tournamentRewardBalance = 30
            };
            var transport = new FakeTransport { Wallet = expected };
            var service = new DiamondWalletService(transport);

            var actual = await service.LoadWalletAsync(
                CancellationToken.None);

            Assert.AreSame(expected, actual);
        }

        [Test]
        public void LoadWalletAsync_RejectsNullBackendResponse()
        {
            var service = new DiamondWalletService(new FakeTransport());

            Assert.ThrowsAsync<InvalidOperationException>(
                async () => await service.LoadWalletAsync(
                    CancellationToken.None));
        }

        [Test]
        public async Task TransferAsync_PassesOriginalRequestToTransport()
        {
            var request = new DiamondTransferRequest
            {
                requestId = "stable-id-001",
                recipientPlayerId = "player-002",
                sourceBucket = DiamondBucket.TournamentReward,
                amount = 7
            };
            var expected = new DiamondTransferResult { accepted = true };
            var transport = new FakeTransport { TransferResult = expected };
            var service = new DiamondWalletService(transport);

            var actual = await service.TransferAsync(
                request, CancellationToken.None);

            Assert.AreSame(request, transport.LastTransferRequest);
            Assert.AreSame(expected, actual);
        }

        [Test]
        public void LoadWalletAsync_RejectsNegativeBackendBalance()
        {
            var service = new DiamondWalletService(new FakeTransport
            {
                Wallet = new DiamondWalletSnapshot
                {
                    topUpBalance = -1,
                    tournamentRewardBalance = 5
                }
            });

            Assert.ThrowsAsync<InvalidOperationException>(
                async () => await service.LoadWalletAsync(
                    CancellationToken.None));
        }

        [Test]
        public void LoadWalletAsync_RejectsOverflowingBackendBalance()
        {
            var service = new DiamondWalletService(new FakeTransport
            {
                Wallet = new DiamondWalletSnapshot
                {
                    topUpBalance = long.MaxValue,
                    tournamentRewardBalance = 1
                }
            });

            Assert.ThrowsAsync<InvalidOperationException>(
                async () => await service.LoadWalletAsync(
                    CancellationToken.None));
        }

        [Test]
        public void TransferAsync_RejectsInvalidRequestBeforeCallingTransport()
        {
            var transport = new FakeTransport();
            var service = new DiamondWalletService(transport);

            Assert.ThrowsAsync<ArgumentException>(
                async () => await service.TransferAsync(
                    null, CancellationToken.None));

            Assert.AreEqual(0, transport.TransferCalls);
        }

        [Test]
        public void TransferAsync_RejectsNullBackendResponse()
        {
            var transport = new FakeTransport();
            var service = new DiamondWalletService(transport);
            var request = DiamondWalletService.CreateTransferRequest(
                "player-002", DiamondBucket.TopUp, 1);

            Assert.ThrowsAsync<InvalidOperationException>(
                async () => await service.TransferAsync(
                    request, CancellationToken.None));
        }

        private sealed class FakeTransport : IDiamondWalletTransport
        {
            public DiamondWalletSnapshot Wallet;
            public DiamondTransferResult TransferResult;
            public DiamondTransferRequest LastTransferRequest;
            public int TransferCalls;

            public Task<DiamondWalletSnapshot> GetWalletAsync(
                CancellationToken cancellationToken)
            {
                return Task.FromResult(Wallet);
            }

            public Task<DiamondTransferResult> TransferAsync(
                DiamondTransferRequest request,
                CancellationToken cancellationToken)
            {
                TransferCalls++;
                LastTransferRequest = request;
                return Task.FromResult(TransferResult);
            }
        }
    }
}
