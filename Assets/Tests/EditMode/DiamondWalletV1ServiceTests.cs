using System;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using NusantaraFPS.Economy;

namespace NusantaraFPS.Economy.Tests
{
    public sealed class DiamondWalletV1ServiceTests
    {
        [Test]
        public void Constructor_RejectsMissingTransport()
        {
            Assert.Throws<ArgumentNullException>(
                () => new DiamondWalletV1Service(null));
        }

        [Test]
        public async Task LoadWalletAsync_RejectsMalformedSnapshot()
        {
            var service = new DiamondWalletV1Service(new FakeTransport
            {
                Wallet = new DiamondWalletV1Snapshot
                {
                    accountId = "account_1",
                    topUpBalance = -1,
                    tournamentRewardBalance = 0,
                    revision = "rev_1"
                }
            });

            Assert.ThrowsAsync<InvalidOperationException>(
                async () => await service.LoadWalletAsync(CancellationToken.None));
        }

        [Test]
        public async Task LoadWalletAsync_ReturnsValidSnapshot()
        {
            var expected = ValidWallet();
            var service = new DiamondWalletV1Service(
                new FakeTransport { Wallet = expected });

            var actual = await service.LoadWalletAsync(CancellationToken.None);
            Assert.AreSame(expected, actual);
        }

        [Test]
        public void TransferAsync_RejectsInvalidRequestBeforeTransport()
        {
            var transport = new FakeTransport();
            var service = new DiamondWalletV1Service(transport);

            Assert.ThrowsAsync<ArgumentException>(
                async () => await service.TransferAsync(null, CancellationToken.None));
            Assert.AreEqual(0, transport.TransferCalls);
        }

        [Test]
        public async Task TransferAsync_PreservesExactRequestAndIdempotencyKey()
        {
            var request = ValidRequest();
            var expected = new DiamondTransferV1Result
            {
                accepted = true,
                transactionId = "txn_1",
                senderWallet = ValidWallet()
            };
            var transport = new FakeTransport { TransferResult = expected };
            var service = new DiamondWalletV1Service(transport);

            var actual = await service.TransferAsync(request, CancellationToken.None);

            Assert.AreSame(request, transport.LastRequest);
            Assert.AreEqual("request_1", transport.LastRequest.requestId);
            Assert.AreSame(expected, actual);
        }

        [Test]
        public async Task TransferAsync_ReturnsWellFormedBusinessRejection()
        {
            var rejected = new DiamondTransferV1Result
            {
                accepted = false,
                errorCode = "insufficient_balance"
            };
            var service = new DiamondWalletV1Service(
                new FakeTransport { TransferResult = rejected });

            var actual = await service.TransferAsync(
                ValidRequest(), CancellationToken.None);

            Assert.IsFalse(actual.accepted);
            Assert.AreEqual("insufficient_balance", actual.errorCode);
        }

        [Test]
        public void TransferAsync_RejectsMalformedBackendResponse()
        {
            var service = new DiamondWalletV1Service(
                new FakeTransport
                {
                    TransferResult = new DiamondTransferV1Result
                    {
                        accepted = true,
                        transactionId = "txn_1"
                        // Missing authoritative sender wallet snapshot.
                    }
                });

            Assert.ThrowsAsync<InvalidOperationException>(
                async () => await service.TransferAsync(
                    ValidRequest(), CancellationToken.None));
        }

        private static DiamondWalletV1Snapshot ValidWallet()
        {
            return new DiamondWalletV1Snapshot
            {
                accountId = "account_1",
                topUpBalance = 20,
                tournamentRewardBalance = 30,
                revision = "rev_1"
            };
        }

        private static DiamondTransferV1Request ValidRequest()
        {
            return new DiamondTransferV1Request
            {
                requestId = "request_1",
                recipientAccountId = "account_2",
                sourceBucket = DiamondBucket.TopUp,
                amount = 5
            };
        }

        private sealed class FakeTransport : IDiamondWalletV1Transport
        {
            public DiamondWalletV1Snapshot Wallet;
            public DiamondTransferV1Result TransferResult;
            public DiamondTransferV1Request LastRequest;
            public int TransferCalls;

            public Task<DiamondWalletV1Snapshot> GetWalletAsync(
                CancellationToken cancellationToken)
            {
                return Task.FromResult(Wallet);
            }

            public Task<DiamondTransferV1Result> TransferAsync(
                DiamondTransferV1Request request,
                CancellationToken cancellationToken)
            {
                TransferCalls++;
                LastRequest = request;
                return Task.FromResult(TransferResult);
            }
        }
    }
}
