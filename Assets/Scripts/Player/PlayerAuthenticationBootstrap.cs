using System;
using System.Threading;
using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Core;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Serializes Unity Services initialization and player sign-in so room,
    /// profile, and wallet flows share one authenticated player session.
    /// This restores a cached session when available; it does not clear
    /// credentials or force-create a replacement identity.
    /// </summary>
    public sealed class PlayerAuthenticationBootstrap
    {
        private static readonly PlayerAuthenticationBootstrap shared =
            new PlayerAuthenticationBootstrap();

        /// <summary>Single shared bootstrap instance for all game systems.</summary>
        public static PlayerAuthenticationBootstrap Shared => shared;

        private readonly Func<Task> initializeServices;
        private readonly Func<bool> isAuthorized;
        private readonly Func<Task> signIn;
        private readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);

        /// <summary>
        /// Production bootstrap backed by Unity Gaming Services.
        /// </summary>
        public PlayerAuthenticationBootstrap()
            : this(
                () => UnityServices.State == ServicesInitializationState.Initialized
                    ? Task.CompletedTask
                    : UnityServices.InitializeAsync(),
                () => AuthenticationService.Instance.IsAuthorized,
                () => AuthenticationService.Instance.SignInAnonymouslyAsync())
        {
        }

        /// <summary>
        /// Injectable dependencies allow deterministic tests without live UGS.
        /// </summary>
        public PlayerAuthenticationBootstrap(
            Func<Task> initializeServices,
            Func<bool> isAuthorized,
            Func<Task> signIn)
        {
            this.initializeServices = initializeServices ??
                throw new ArgumentNullException(nameof(initializeServices));
            this.isAuthorized = isAuthorized ??
                throw new ArgumentNullException(nameof(isAuthorized));
            this.signIn = signIn ??
                throw new ArgumentNullException(nameof(signIn));
        }

        /// <summary>
        /// Ensures services are initialized and the current/cached player is
        /// authorized. UGS SignInAnonymouslyAsync restores a cached session
        /// when present; it can create a new anonymous account otherwise.
        /// </summary>
        public async Task EnsureSignedInAsync(CancellationToken cancellationToken = default)
        {
            await gate.WaitAsync(cancellationToken);
            try
            {
                cancellationToken.ThrowIfCancellationRequested();
                await initializeServices();
                cancellationToken.ThrowIfCancellationRequested();

                if (!isAuthorized())
                {
                    await signIn();
                    cancellationToken.ThrowIfCancellationRequested();
                }

                if (!isAuthorized())
                    throw new InvalidOperationException(
                        "Unity Authentication did not produce an authorized player session.");
            }
            finally
            {
                gate.Release();
            }
        }
    }
}
