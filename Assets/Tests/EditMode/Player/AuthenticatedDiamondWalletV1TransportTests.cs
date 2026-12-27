using System;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using NusantaraFPS.Economy;

namespace NusantaraFPS.Player.Tests
{
    public sealed class AuthenticatedDiamondWalletV1TransportTests
    {
        private sealed class FakeTokenProvider : IPlayerAccessTokenProvider
        {
            public string Token;
            public int Calls;

            public Task<string> GetAccessTokenAsync(CancellationToken cancellationToken)
            {
                Calls++;
                return Task.FromResult(Token);
            }
        }

        private sealed class FakeRequestTransport : IDiamondWalletV1RequestTransport
        {
            public string ReceivedToken;
            public DiamondTransferV1Request ReceivedRequest;
            public int WalletCalls;
            public int TransferCalls;

            public Task<DiamondWalletV1Snapshot> GetWalletAsync(
                string accessToken, CancellationToken cancellationToken)
            {
                ReceivedToken = accessToken;
                WalletCalls++;
                return Task.FromResult<DiamondWalletV1Snapshot>(null);
            }

            public Task<DiamondTransferV1Result> TransferAsync(
                string accessToken,
                DiamondTransferV1Request request,
                CancellationToken cancellationToken)
            {
                ReceivedToken = accessToken;
                ReceivedRequest = request;
                TransferCalls++;
                return Task.FromResult<DiamondTransferV1Result>(null);
            }
        }

        [Test]
        public async Task GetWalletAsync_ForwardsCurrentShortLivedToken()
        {
            var provider = new FakeTokenProvider { Token = "session-token" };
            var request = new FakeRequestTransport();
            var transport = new AuthenticatedDiamondWalletV1Transport(provider, request);

            await transport.GetWalletAsync(CancellationToken.None);

            Assert.AreEqual("session-token", request.ReceivedToken);
            Assert.AreEqual(1, provider.Calls);
            Assert.AreEqual(1, request.WalletCalls);
        }

        [Test]
        public void GetWalletAsync_WithoutToken_RejectsBeforeNetworkRequest()
        {
            var provider = new FakeTokenProvider { Token = " " };
            var request = new FakeRequestTransport();
            var transport = new AuthenticatedDiamondWalletV1Transport(provider, request);

            Assert.ThrowsAsync<UnauthorizedAccessException>(
                async () => await transport.GetWalletAsync(CancellationToken.None));

            Assert.AreEqual(0, request.WalletCalls);
        }

        [Test]
        public async Task TransferAsync_ForwardsExactRequestAndToken()
        {
            var provider = new FakeTokenProvider { Token = "session-token" };
            var requestTransport = new FakeRequestTransport();
            var transport = new AuthenticatedDiamondWalletV1Transport(provider, requestTransport);
            var transfer = new DiamondTransferV1Request
            {
                requestId = "request_123456",
                recipientAccountId = "account_123456",
                amount = 5,
                sourceBucket = DiamondWalletV1Bucket.TopUp
            };

            await transport.TransferAsync(transfer, CancellationToken.None);

            Assert.AreSame(transfer, requestTransport.ReceivedRequest);
            Assert.AreEqual("session-token", requestTransport.ReceivedToken);
            Assert.AreEqual(1, requestTransport.TransferCalls);
        }

        [Test]
        public void TransferAsync_InvalidRequest_RejectsBeforeTokenOrNetwork()
        {
            var provider = new FakeTokenProvider { Token = "session-token" };
            var requestTransport = new FakeRequestTransport();
            var transport = new AuthenticatedDiamondWalletV1Transport(provider, requestTransport);

            Assert.ThrowsAsync<ArgumentException>(
                async () => await transport.TransferAsync(null, CancellationToken.None));

            Assert.AreEqual(0, provider.Calls);
            Assert.AreEqual(0, requestTransport.TransferCalls);
        }

        [Test]
        public void CancelledRequest_DoesNotAcquireToken()
        {
            var provider = new FakeTokenProvider { Token = "unused" };
            var requestTransport = new FakeRequestTransport();
            var transport = new AuthenticatedDiamondWalletV1Transport(provider, requestTransport);
            using (var source = new CancellationTokenSource())
            {
                source.Cancel();

                Assert.ThrowsAsync<OperationCanceledException>(
                    async () => await transport.GetWalletAsync(source.Token));
            }

            Assert.AreEqual(0, provider.Calls);
            Assert.AreEqual(0, requestTransport.WalletCalls);
        }
    }
}
