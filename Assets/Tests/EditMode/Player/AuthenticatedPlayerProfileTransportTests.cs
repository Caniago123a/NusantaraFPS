using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class AuthenticatedPlayerProfileTransportTests
    {
        private sealed class FakeTokenProvider : IPlayerAccessTokenProvider
        {
            public string Token;

            public Task<string> GetAccessTokenAsync(CancellationToken cancellationToken)
            {
                return Task.FromResult(Token);
            }
        }

        private sealed class FakeRequestTransport : IPlayerProfileRequestTransport
        {
            public string ReceivedToken;
            public int Calls;

            public Task<PlayerProfileSummary> GetMyProfileSummaryAsync(
                string accessToken,
                CancellationToken cancellationToken)
            {
                ReceivedToken = accessToken;
                Calls++;
                return Task.FromResult<PlayerProfileSummary>(null);
            }
        }

        [Test]
        public async Task GetMyProfileSummaryAsync_WithToken_ForwardsToken()
        {
            FakeTokenProvider provider = new FakeTokenProvider { Token = "short-lived-token" };
            FakeRequestTransport request = new FakeRequestTransport();
            AuthenticatedPlayerProfileTransport transport =
                new AuthenticatedPlayerProfileTransport(provider, request);

            await transport.GetMyProfileSummaryAsync(CancellationToken.None);

            Assert.AreEqual("short-lived-token", request.ReceivedToken);
            Assert.AreEqual(1, request.Calls);
        }

        [Test]
        public void GetMyProfileSummaryAsync_WithoutToken_RejectsBeforeRequest()
        {
            FakeTokenProvider provider = new FakeTokenProvider { Token = null };
            FakeRequestTransport request = new FakeRequestTransport();
            AuthenticatedPlayerProfileTransport transport =
                new AuthenticatedPlayerProfileTransport(provider, request);

            Assert.ThrowsAsync<System.UnauthorizedAccessException>(
                async () => await transport.GetMyProfileSummaryAsync(CancellationToken.None));
            Assert.AreEqual(0, request.Calls);
        }

        [Test]
        public async Task GetMyProfileSummaryAsync_CancelledToken_DoesNotRequestToken()
        {
            FakeTokenProvider provider = new FakeTokenProvider { Token = "unused" };
            FakeRequestTransport request = new FakeRequestTransport();
            AuthenticatedPlayerProfileTransport transport =
                new AuthenticatedPlayerProfileTransport(provider, request);
            CancellationTokenSource source = new CancellationTokenSource();
            source.Cancel();

            Assert.ThrowsAsync<System.OperationCanceledException>(
                async () => await transport.GetMyProfileSummaryAsync(source.Token));
            Assert.AreEqual(0, request.Calls);
            source.Dispose();
        }
    }
}
