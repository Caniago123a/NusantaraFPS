using System;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class AuthenticatedPlayerAccountSecurityTransportTests
    {
        private sealed class FakeTokenProvider : IPlayerAccessTokenProvider
        {
            public string Token;
            public int Calls;

            public Task<string> GetAccessTokenAsync(CancellationToken token)
            {
                Calls++;
                return Task.FromResult(Token);
            }
        }

        private sealed class FakeRequestTransport : IPlayerAccountSecurityRequestTransport
        {
            public string ReceivedToken;
            public PlayerAccountLinkState Response;
            public int Calls;

            public Task<PlayerAccountLinkState> GetMyAccountLinkStateAsync(
                string accessToken, CancellationToken token)
            {
                Calls++;
                ReceivedToken = accessToken;
                return Task.FromResult(Response);
            }
        }

        [Test]
        public async Task SendsCurrentAccessTokenAndReturnsServerState()
        {
            var expected = new PlayerAccountLinkState(
                PlayerAccountLinkStatus.Linked, "Provider");
            var tokens = new FakeTokenProvider { Token = "short-lived-token" };
            var requests = new FakeRequestTransport { Response = expected };
            var transport = new AuthenticatedPlayerAccountSecurityTransport(tokens, requests);

            var actual = await transport.GetMyAccountLinkStateAsync(CancellationToken.None);

            Assert.AreSame(expected, actual);
            Assert.AreEqual("short-lived-token", requests.ReceivedToken);
            Assert.AreEqual(1, tokens.Calls);
            Assert.AreEqual(1, requests.Calls);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("  ")]
        public void MissingToken_RejectsBeforeRequest(string token)
        {
            var requests = new FakeRequestTransport();
            var transport = new AuthenticatedPlayerAccountSecurityTransport(
                new FakeTokenProvider { Token = token }, requests);

            Assert.ThrowsAsync<UnauthorizedAccessException>(
                async () => await transport.GetMyAccountLinkStateAsync(CancellationToken.None));
            Assert.AreEqual(0, requests.Calls);
        }

        [Test]
        public void MissingDependencies_AreRejected()
        {
            var transport = new AuthenticatedPlayerAccountSecurityTransport(null, null);

            Assert.ThrowsAsync<InvalidOperationException>(
                async () => await transport.GetMyAccountLinkStateAsync(CancellationToken.None));
        }

        [Test]
        public void CancellationBeforeTokenRead_IsPropagated()
        {
            var tokens = new FakeTokenProvider { Token = "token" };
            var transport = new AuthenticatedPlayerAccountSecurityTransport(
                tokens, new FakeRequestTransport());
            using (var source = new CancellationTokenSource())
            {
                source.Cancel();

                Assert.ThrowsAsync<OperationCanceledException>(
                    async () => await transport.GetMyAccountLinkStateAsync(source.Token));
            }

            Assert.AreEqual(0, tokens.Calls);
        }

        [Test]
        public void CancellationAfterTokenRead_PreventsRequest()
        {
            var source = new CancellationTokenSource();
            var tokens = new CancellingTokenProvider(source);
            var requests = new FakeRequestTransport();
            var transport = new AuthenticatedPlayerAccountSecurityTransport(tokens, requests);

            Assert.ThrowsAsync<OperationCanceledException>(
                async () => await transport.GetMyAccountLinkStateAsync(source.Token));
            Assert.AreEqual(0, requests.Calls);
        }

        private sealed class CancellingTokenProvider : IPlayerAccessTokenProvider
        {
            private readonly CancellationTokenSource source;

            public CancellingTokenProvider(CancellationTokenSource source)
            {
                this.source = source;
            }

            public Task<string> GetAccessTokenAsync(CancellationToken token)
            {
                source.Cancel();
                return Task.FromResult("token");
            }
        }
    }
}
