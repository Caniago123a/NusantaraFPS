using System;
using System.Threading;
using System.Threading.Tasks;
using Unity.Services.Authentication;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Reads the current short-lived Unity Authentication ID/access token.
    /// Does not sign in, refresh credentials, or expose the long-lived session token.
    /// </summary>
    public sealed class UnityAuthenticationAccessTokenProvider : IPlayerAccessTokenProvider
    {
        private readonly Func<bool> isAuthorized;
        private readonly Func<string> getAccessToken;

        /// <summary>
        /// Creates a provider backed by the active Unity Authentication singleton.
        /// Unity Services must be initialized and the player must already be signed in.
        /// </summary>
        public UnityAuthenticationAccessTokenProvider()
            : this(
                () => AuthenticationService.Instance.IsAuthorized,
                () => AuthenticationService.Instance.AccessToken)
        {
        }

        /// <summary>
        /// Injectable constructor for deterministic tests and composition roots.
        /// </summary>
        public UnityAuthenticationAccessTokenProvider(
            Func<bool> isAuthorized,
            Func<string> getAccessToken)
        {
            this.isAuthorized = isAuthorized ??
                throw new ArgumentNullException(nameof(isAuthorized));
            this.getAccessToken = getAccessToken ??
                throw new ArgumentNullException(nameof(getAccessToken));
        }

        public Task<string> GetAccessTokenAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!isAuthorized())
                return Task.FromResult<string>(null);

            string token = getAccessToken();
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(
                string.IsNullOrWhiteSpace(token) ? null : token);
        }
    }
}
