using System;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;

namespace NusantaraFPS.Player.Tests
{
    public sealed class PlayerAccountSecurityServiceTests
    {
        private sealed class FakeTransport : IPlayerAccountSecurityTransport
        {
            public PlayerAccountLinkState State;
            public Exception Error;
            public int Calls;

            public Task<PlayerAccountLinkState> GetMyAccountLinkStateAsync(
                CancellationToken cancellationToken)
            {
                Calls++;
                if (Error != null) throw Error;
                return Task.FromResult(State);
            }
        }

        [Test]
        public async Task GuestState_IsReturnedAsAuthoritativeDisplaySnapshot()
        {
            var expected = new PlayerAccountLinkState(PlayerAccountLinkStatus.GuestUnlinked);
            var transport = new FakeTransport { State = expected };
            var service = new PlayerAccountSecurityService(transport);

            var result = await service.LoadMyAccountLinkStateAsync(CancellationToken.None);

            Assert.AreEqual(PlayerAccountSecurityLoadStatus.Success, result.Status);
            Assert.AreSame(expected, result.AccountLink);
            Assert.IsNull(result.ErrorCode);
        }

        [Test]
        public async Task LinkedState_PreservesProviderDisplayName()
        {
            var expected = new PlayerAccountLinkState(PlayerAccountLinkStatus.Linked, "Google");
            var service = new PlayerAccountSecurityService(new FakeTransport { State = expected });

            var result = await service.LoadMyAccountLinkStateAsync(CancellationToken.None);

            Assert.AreEqual(PlayerAccountSecurityLoadStatus.Success, result.Status);
            Assert.AreEqual("Google", result.AccountLink.ProviderDisplayName);
        }

        [Test]
        public async Task MissingTransport_ReturnsNotConfigured()
        {
            var service = new PlayerAccountSecurityService(null);

            var result = await service.LoadMyAccountLinkStateAsync(CancellationToken.None);

            Assert.AreEqual(PlayerAccountSecurityLoadStatus.NotConfigured, result.Status);
            Assert.IsNull(result.AccountLink);
        }

        [Test]
        public async Task EmptyResponse_IsNotTreatedAsGuest()
        {
            var service = new PlayerAccountSecurityService(new FakeTransport());

            var result = await service.LoadMyAccountLinkStateAsync(CancellationToken.None);

            Assert.AreEqual(PlayerAccountSecurityLoadStatus.EmptyResponse, result.Status);
            Assert.IsNull(result.AccountLink);
        }

        [Test]
        public async Task Unauthorized_IsReturnedWithoutGuestFallback()
        {
            var service = new PlayerAccountSecurityService(new FakeTransport
            {
                Error = new UnauthorizedAccessException()
            });

            var result = await service.LoadMyAccountLinkStateAsync(CancellationToken.None);

            Assert.AreEqual(PlayerAccountSecurityLoadStatus.Unauthorized, result.Status);
            Assert.IsNull(result.AccountLink);
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task ServiceOutage_IsNotTreatedAsUnlinkedGuest(bool timeout)
        {
            var error = timeout
                ? (Exception)new TimeoutException()
                : new PlayerAccountSecurityUnavailableException("Unavailable");
            var service = new PlayerAccountSecurityService(new FakeTransport { Error = error });

            var result = await service.LoadMyAccountLinkStateAsync(CancellationToken.None);

            Assert.AreEqual(PlayerAccountSecurityLoadStatus.ServiceUnavailable, result.Status);
            Assert.IsNull(result.AccountLink);
        }

        [Test]
        public void Cancellation_IsPropagated()
        {
            var transport = new FakeTransport
            {
                State = new PlayerAccountLinkState(PlayerAccountLinkStatus.GuestUnlinked)
            };
            var service = new PlayerAccountSecurityService(transport);
            using (var source = new CancellationTokenSource())
            {
                source.Cancel();

                Assert.ThrowsAsync<OperationCanceledException>(
                    async () => await service.LoadMyAccountLinkStateAsync(source.Token));
            }

            Assert.AreEqual(0, transport.Calls);
        }
    }
}
