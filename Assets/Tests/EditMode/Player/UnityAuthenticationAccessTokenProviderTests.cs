using System;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class UnityAuthenticationAccessTokenProviderTests
    {
        [Test]
        public async Task AuthorizedPlayer_ReturnsCurrentAccessToken()
        {
            var provider = new UnityAuthenticationAccessTokenProvider(
                () => true, () => "short-lived-id-token");

            string token = await provider.GetAccessTokenAsync(CancellationToken.None);

            Assert.AreEqual("short-lived-id-token", token);
        }

        [Test]
        public async Task UnauthorizedPlayer_ReturnsNullWithoutReadingToken()
        {
            int tokenReads = 0;
            var provider = new UnityAuthenticationAccessTokenProvider(
                () => false,
                () => { tokenReads++; return "must-not-be-read"; });

            string token = await provider.GetAccessTokenAsync(CancellationToken.None);

            Assert.IsNull(token);
            Assert.AreEqual(0, tokenReads);
        }

        [Test]
        public async Task AuthorizedPlayerWithEmptyToken_ReturnsNull()
        {
            var provider = new UnityAuthenticationAccessTokenProvider(
                () => true, () => " ");

            string token = await provider.GetAccessTokenAsync(CancellationToken.None);

            Assert.IsNull(token);
        }

        [Test]
        public void CancelledRequest_DoesNotCheckAuthentication()
        {
            int checks = 0;
            var provider = new UnityAuthenticationAccessTokenProvider(
                () => { checks++; return true; }, () => "unused");
            using (var source = new CancellationTokenSource())
            {
                source.Cancel();

                Assert.ThrowsAsync<OperationCanceledException>(
                    async () => await provider.GetAccessTokenAsync(source.Token));
            }

            Assert.AreEqual(0, checks);
        }

        [Test]
        public void NullDependencies_AreRejected()
        {
            Assert.Throws<ArgumentNullException>(
                () => new UnityAuthenticationAccessTokenProvider(null, () => "token"));
            Assert.Throws<ArgumentNullException>(
                () => new UnityAuthenticationAccessTokenProvider(() => true, null));
        }
    }
}
