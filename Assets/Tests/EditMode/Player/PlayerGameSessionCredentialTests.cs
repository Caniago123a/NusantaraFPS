using System;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class PlayerGameSessionCredentialTests
    {
        private sealed class FakeCredentialProvider :
            IPlayerGameSessionCredentialProvider
        {
            public PlayerGameSessionCredential Credential;

            public Task<PlayerGameSessionCredential> GetCredentialAsync(
                CancellationToken cancellationToken)
            {
                cancellationToken.ThrowIfCancellationRequested();
                return Task.FromResult(Credential);
            }
        }

        [Test]
        public void Constructor_RejectsNullOrWhitespace()
        {
            Assert.Throws<ArgumentException>(
                () => new PlayerGameSessionCredential(null));
            Assert.Throws<ArgumentException>(
                () => new PlayerGameSessionCredential("  "));
        }

        [Test]
        public void ToString_NeverRevealsCredential()
        {
            const string secret = "nusantara-session-secret";
            var credential = new PlayerGameSessionCredential(secret);

            Assert.AreNotEqual(secret, credential.ToString());
            StringAssert.DoesNotContain(secret, credential.ToString());
            StringAssert.Contains("REDACTED", credential.ToString());
        }

        [Test]
        public async Task ProviderContract_ReturnsTypedGameSessionCredential()
        {
            var expected = new PlayerGameSessionCredential("game-session-value");
            var provider = new FakeCredentialProvider { Credential = expected };

            PlayerGameSessionCredential actual =
                await provider.GetCredentialAsync(CancellationToken.None);

            Assert.AreSame(expected, actual);
            Assert.AreEqual("game-session-value", actual.Value);
        }

        [Test]
        public void ProviderContract_PropagatesCancellation()
        {
            var provider = new FakeCredentialProvider
            {
                Credential = new PlayerGameSessionCredential("unused")
            };
            using (var source = new CancellationTokenSource())
            {
                source.Cancel();

                Assert.ThrowsAsync<OperationCanceledException>(
                    async () => await provider.GetCredentialAsync(source.Token));
            }
        }
    }
}
