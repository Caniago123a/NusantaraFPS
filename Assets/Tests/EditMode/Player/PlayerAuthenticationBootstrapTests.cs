using System;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class PlayerAuthenticationBootstrapTests
    {
        [Test]
        public async Task AlreadyAuthorizedPlayer_DoesNotSignInAgain()
        {
            int initializeCalls = 0;
            int signInCalls = 0;
            var bootstrap = new PlayerAuthenticationBootstrap(
                () => { initializeCalls++; return Task.CompletedTask; },
                () => true,
                () => { signInCalls++; return Task.CompletedTask; });

            await bootstrap.EnsureSignedInAsync();

            Assert.AreEqual(1, initializeCalls);
            Assert.AreEqual(0, signInCalls);
        }

        [Test]
        public async Task UnauthorizedPlayer_InitializesThenSignsIn()
        {
            bool authorized = false;
            int signInCalls = 0;
            var bootstrap = new PlayerAuthenticationBootstrap(
                () => Task.CompletedTask,
                () => authorized,
                () => { signInCalls++; authorized = true; return Task.CompletedTask; });

            await bootstrap.EnsureSignedInAsync();

            Assert.AreEqual(1, signInCalls);
            Assert.IsTrue(authorized);
        }

        [Test]
        public void FailedSignIn_DoesNotReportSuccess()
        {
            var bootstrap = new PlayerAuthenticationBootstrap(
                () => Task.CompletedTask,
                () => false,
                () => Task.CompletedTask);

            Assert.ThrowsAsync<InvalidOperationException>(
                async () => await bootstrap.EnsureSignedInAsync());
        }

        [Test]
        public void CancelledBeforeStart_DoesNotInitializeServices()
        {
            int initializeCalls = 0;
            var bootstrap = new PlayerAuthenticationBootstrap(
                () => { initializeCalls++; return Task.CompletedTask; },
                () => true,
                () => Task.CompletedTask);
            using (var source = new CancellationTokenSource())
            {
                source.Cancel();

                Assert.ThrowsAsync<OperationCanceledException>(
                    async () => await bootstrap.EnsureSignedInAsync(source.Token));
            }

            Assert.AreEqual(0, initializeCalls);
        }

        [Test]
        public void NullDependencies_AreRejected()
        {
            Assert.Throws<ArgumentNullException>(
                () => new PlayerAuthenticationBootstrap(null, () => true, () => Task.CompletedTask));
            Assert.Throws<ArgumentNullException>(
                () => new PlayerAuthenticationBootstrap(() => Task.CompletedTask, null, () => Task.CompletedTask));
            Assert.Throws<ArgumentNullException>(
                () => new PlayerAuthenticationBootstrap(() => Task.CompletedTask, () => true, null));
        }
    }
}
