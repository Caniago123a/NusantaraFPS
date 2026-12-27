using System;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class BootstrappedPlayerAccessTokenProviderTests
    {
        private sealed class FakeTokenProvider : IPlayerAccessTokenProvider
        {
            public int Calls;
            public string Token;

            public Task<string> GetAccessTokenAsync(CancellationToken cancellationToken)
            {
                Calls++;
                return Task.FromResult(Token);
            }
        }

        [Test]
        public async Task EnsuresAuthenticationBeforeReadingToken()
        {
            bool authorized = false;
            var bootstrap = new PlayerAuthenticationBootstrap(
                () => Task.CompletedTask,
                () => authorized,
                () => { authorized = true; return Task.CompletedTask; });
            var tokenProvider = new FakeTokenProvider { Token = "current-access-token" };
            var provider = new BootstrappedPlayerAccessTokenProvider(bootstrap, tokenProvider);

            string token = await provider.GetAccessTokenAsync(CancellationToken.None);

            Assert.AreEqual("current-access-token", token);
            Assert.AreEqual(1, tokenProvider.Calls);
            Assert.IsTrue(authorized);
        }

        [Test]
        public void FailedAuthentication_DoesNotReadToken()
        {
            var bootstrap = new PlayerAuthenticationBootstrap(
                () => Task.CompletedTask,
                () => false,
                () => Task.CompletedTask);
            var tokenProvider = new FakeTokenProvider { Token = "must-not-be-read" };
            var provider = new BootstrappedPlayerAccessTokenProvider(bootstrap, tokenProvider);

            Assert.ThrowsAsync<InvalidOperationException>(
                async () => await provider.GetAccessTokenAsync(CancellationToken.None));
            Assert.AreEqual(0, tokenProvider.Calls);
        }

        [Test]
        public async Task EmptyToken_IsReturnedAsNull()
        {
            var bootstrap = new PlayerAuthenticationBootstrap(
                () => Task.CompletedTask,
                () => true,
                () => Task.CompletedTask);
            var provider = new BootstrappedPlayerAccessTokenProvider(
                bootstrap, new FakeTokenProvider { Token = " " });

            string token = await provider.GetAccessTokenAsync(CancellationToken.None);

            Assert.IsNull(token);
        }

        [Test]
        public void NullDependencies_AreRejected()
        {
            var fake = new FakeTokenProvider();
            var bootstrap = new PlayerAuthenticationBootstrap(
                () => Task.CompletedTask, () => true, () => Task.CompletedTask);

            Assert.Throws<ArgumentNullException>(
                () => new BootstrappedPlayerAccessTokenProvider(null, fake));
            Assert.Throws<ArgumentNullException>(
                () => new BootstrappedPlayerAccessTokenProvider(bootstrap, null));
        }
    }
}
