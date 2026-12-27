using System;
using System.Threading;
using System.Threading.Tasks;

namespace NusantaraFPS.Player
{
    /// <summary>
    /// Owns the lifetime of account-overview reads for one screen/session.
    /// A newer load supersedes the previous load, and disposed owners reject
    /// future work. It does not own or mutate authentication state.
    /// </summary>
    public sealed class PlayerAccountOverviewLoadCoordinator : IDisposable
    {
        private readonly object sync = new object();
        private readonly PlayerAccountOverviewService service;
        private CancellationTokenSource activeLoad;
        private bool disposed;

        public PlayerAccountOverviewLoadCoordinator(PlayerAccountOverviewService service)
        {
            this.service = service ??
                throw new ArgumentNullException(nameof(service));
        }

        /// <summary>
        /// Starts the latest account overview read. Starting another read
        /// cancels this coordinator's previous read. Caller cancellation is
        /// linked with coordinator cancellation.
        /// </summary>
        public async Task<PlayerAccountScreenSnapshot> LoadLatestAsync(
            CancellationToken cancellationToken = default)
        {
            CancellationTokenSource previous;
            CancellationTokenSource current;

            lock (sync)
            {
                ThrowIfDisposed();
                previous = activeLoad;
                current = CancellationTokenSource.CreateLinkedTokenSource(
                    cancellationToken);
                activeLoad = current;
            }

            // Cancel outside the lock so arbitrary cancellation callbacks
            // cannot re-enter this coordinator while its state is locked.
            if (previous != null)
                previous.Cancel();

            try
            {
                PlayerAccountScreenSnapshot snapshot =
                    await service.LoadAsync(current.Token);

                lock (sync)
                {
                    if (disposed || !ReferenceEquals(activeLoad, current))
                        throw new OperationCanceledException(current.Token);
                }

                return snapshot;
            }
            finally
            {
                lock (sync)
                {
                    if (ReferenceEquals(activeLoad, current))
                        activeLoad = null;
                }

                current.Dispose();
            }
        }

        public void Dispose()
        {
            CancellationTokenSource pending;

            lock (sync)
            {
                if (disposed)
                    return;

                disposed = true;
                pending = activeLoad;
                activeLoad = null;
            }

            if (pending != null)
                pending.Cancel();
        }

        private void ThrowIfDisposed()
        {
            if (disposed)
                throw new ObjectDisposedException(
                    nameof(PlayerAccountOverviewLoadCoordinator));
        }
    }
}
