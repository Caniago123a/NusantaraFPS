using System;
using System.Threading;
using System.Threading.Tasks;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Ensures the shared UGS player session is ready before exposing its
    /// short-lived access token to authenticated profile or wallet transports.
    /// </summary>
    public sealed class BootstrappedPlayerAccessTokenProvider : IPlayerAccessTokenProvider
    {
        private readonly PlayerAuthenticationBootstrap bootstrap;
        private readonly IPlayerAccessTokenProvider tokenProvider;

        public BootstrappedPlayerAccessTokenProvider()
            : this(
                PlayerAuthenticationBootstrap.Shared,
                new UnityAuthenticationAccessTokenProvider())
        {
        }

        public BootstrappedPlayerAccessTokenProvider(
            PlayerAuthenticationBootstrap bootstrap,
            IPlayerAccessTokenProvider tokenProvider)
        {
            this.bootstrap = bootstrap ??
                throw new ArgumentNullException(nameof(bootstrap));
            this.tokenProvider = tokenProvider ??
                throw new ArgumentNullException(nameof(tokenProvider));
        }

        public async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await bootstrap.EnsureSignedInAsync(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();

            string token = await tokenProvider.GetAccessTokenAsync(cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();

            return string.IsNullOrWhiteSpace(token) ? null : token;
        }
    }
}
