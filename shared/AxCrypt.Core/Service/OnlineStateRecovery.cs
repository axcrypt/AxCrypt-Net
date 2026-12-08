using AxCrypt.Abstractions;
using AxCrypt.Api;
using AxCrypt.Common;
using AxCrypt.Core.UI;
using System.Net.NetworkInformation;

using static AxCrypt.Abstractions.TypeResolve;

namespace AxCrypt.Core.Service
{
    /// <summary>
    /// Brings the app back online after it was switched offline although the device still has a network connection,
    /// for example because one API call timed out or the server was briefly unavailable.
    /// </summary>
    /// <remarks>
    /// A network error, a 503 or repeated API timeouts switch the whole app offline, and while offline no service
    /// contacts the server, so nothing would ever switch it back except a new sign-in. This service checks the server
    /// on its own and sets <see cref="AxCryptOnlineState.IsOnline"/> again as soon as it answers.
    ///
    /// It is opt-in and changes nothing until <see cref="Start"/> is called. It never acts when the user chose
    /// "Always offline" (<see cref="UserSettings.OfflineMode"/>) or when the device has no network connection; normal
    /// offline mode applies then. It shows no UI: apps subscribe to the events to inform the user.
    /// </remarks>
    public class OnlineStateRecovery
    {
        // Wait before each check; the last value repeats until the server answers.
        private static readonly TimeSpan[] CheckDelays =
        {
            TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(15), TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(60),
        };

        private int _started;
        private int _recovering;

        /// <summary>Raised when the app is offline unexpectedly and checking the server starts.</summary>
        public event EventHandler? RecoveryStarted;

        /// <summary>Raised once per recovery when the server has still not answered after the second check.</summary>
        public event EventHandler? ServerNotResponding;

        /// <summary>Raised after the server answered and the app was switched back online.</summary>
        public event EventHandler? Recovered;

        /// <summary>Starts watching the online state and the network. Safe to call more than once.</summary>
        public void Start()
        {
            if (Interlocked.Exchange(ref _started, 1) == 1)
            {
                return;
            }

            New<AxCryptOnlineState>().OnlineStateChanged += (sender, e) => TryRecover();

            try
            {
                // The network coming back does not change the online state by itself, so watch it as well.
                NetworkChange.NetworkAvailabilityChanged += (sender, e) => TryRecover();
            }
            catch (Exception ex) when (ex is PlatformNotSupportedException || ex is System.Net.Sockets.SocketException)
            {
                New<IReport>().Exception(ex);
            }
        }

        // Offline, although the user did not choose "Always offline" and the device has a network connection.
        private static bool IsUnexpectedlyOffline()
        {
            return New<AxCryptOnlineState>().IsOffline
                && !New<UserSettings>().OfflineMode
                && New<IInternetState>().Clear().Connected;
        }

        private void TryRecover()
        {
            try
            {
                if (!IsUnexpectedlyOffline())
                {
                    return;
                }

                // One recovery loop at a time, however many calls failed.
                if (Interlocked.CompareExchange(ref _recovering, 1, 0) != 0)
                {
                    return;
                }

                _ = Task.Run(RecoverAsync);
            }
            catch (Exception ex)
            {
                New<IReport>().Exception(ex);
            }
        }

        private async Task RecoverAsync()
        {
            try
            {
                RecoveryStarted?.Invoke(this, EventArgs.Empty);

                for (int attempt = 0; ; attempt++)
                {
                    await Task.Delay(CheckDelays[Math.Min(attempt, CheckDelays.Length - 1)]).Free();

                    // Stop when it is no longer ours to fix: back online some other way, the user chose
                    // "Always offline", or the device really lost its connection.
                    if (!IsUnexpectedlyOffline())
                    {
                        return;
                    }

                    if (await New<GlobalApiClient>().IsServerRespondingAsync().Free())
                    {
                        New<AxCryptOnlineState>().IsOnline = true;
                        Recovered?.Invoke(this, EventArgs.Empty);
                        return;
                    }

                    if (attempt == 1)
                    {
                        ServerNotResponding?.Invoke(this, EventArgs.Empty);
                    }
                }
            }
            catch (Exception ex)
            {
                New<IReport>().Exception(ex);
            }
            finally
            {
                Interlocked.Exchange(ref _recovering, 0);
            }
        }
    }
}
