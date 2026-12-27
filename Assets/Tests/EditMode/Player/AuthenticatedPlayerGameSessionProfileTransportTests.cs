using System;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class AuthenticatedPlayerGameSessionProfileTransportTests
    {
        private sealed class FakeCredentialProvider :
            IPlayerGameSessionCredentialProvider
        {
            public PlayerGameSessionCredential Credential;
            public int Calls;

            public Task<PlayerGameSessionCredential> GetCredentialAsync(
                CancellationToken cancellationToken)
            {
                Calls++;
                return Task.FromResult(Credential);
            }
        }

        private sealed class FakeRequestTransport :
            IPlayerGameSessionProfileRequestTransport
        {
            public PlayerGameSessionCredential ReceivedCredential;
            public int Calls;

            public Task<PlayerProfileSummary> GetMyProfileSummaryAsync(
                PlayerGameSessionCredential credential,
                CancellationToken cancellationToken)
            {
                ReceivedCredential = credential;
                Calls++;
                return Task.FromResult<PlayerProfileSummary>(null);
            }
        }

        [Test]
        public async Task GetMyProfileSummaryAsync_ForwardsTypedGameSessionCredential()
        {
            PlayerGameSessionCredential credential =
                new PlayerGameSessionCredential("nusantara-session-secret");
            FakeCredentialProvider provider =
                new FakeCredentialProvider { Credential = credential };
            FakeRequestTransport request = new FakeRequestTransport();
            AuthenticatedPlayerGameSessionProfileTransport transport =
                new AuthenticatedPlayerGameSessionProfileTransport(provider, request);

            await transport.GetMyProfileSummaryAsync(CancellationToken.None);

            Assert.AreSame(credential, request.ReceivedCredential);
            Assert.AreEqual(1, provider.Calls);
            Assert.AreEqual(1, request.Calls);
        }

        [Test]
        public void GetMyProfileSummaryAsync_WithoutGameSession_RejectsBeforeRequest()
        {
            FakeCredentialProvider provider =
                new FakeCredentialProvider { Credential = null };
            FakeRequestTransport request = new FakeRequestTransport();
            AuthenticatedPlayerGameSessionProfileTransport transport =
                new AuthenticatedPlayerGameSessionProfileTransport(provider, request);

            Assert.ThrowsAsync<UnauthorizedAccessException>(
                async () => await transport.GetMyProfileSummaryAsync(CancellationToken.None));

            Assert.AreEqual(1, provider.Calls);
            Assert.AreEqual(0, request.Calls);
        }

        [Test]
        public void GetMyProfileSummaryAsync_CancelledToken_DoesNotRequestCredential()
        {
            FakeCredentialProvider provider = new FakeCredentialProvider
            {
                Credential = new PlayerGameSessionCredential("unused-session-secret")
            };
            FakeRequestTransport request = new FakeRequestTransport();
            AuthenticatedPlayerGameSessionProfileTransport transport =
                new AuthenticatedPlayerGameSessionProfileTransport(provider, request);
            CancellationTokenSource source = new CancellationTokenSource();
            source.Cancel();

            Assert.ThrowsAsync<OperationCanceledException>(
                async () => await transport.GetMyProfileSummaryAsync(source.Token));

            Assert.AreEqual(0, provider.Calls);
            Assert.AreEqual(0, request.Calls);
            source.Dispose();
        }

        [Test]
        public void GetMyProfileSummaryAsync_MissingDependencies_FailsClosed()
        {
            AuthenticatedPlayerGameSessionProfileTransport transport =
                new AuthenticatedPlayerGameSessionProfileTransport(null, null);

            Assert.ThrowsAsync<InvalidOperationException>(
                async () => await transport.GetMyProfileSummaryAsync(CancellationToken.None));
        }
    }
}
