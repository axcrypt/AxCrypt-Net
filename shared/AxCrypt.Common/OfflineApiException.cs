using AxCrypt.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AxCrypt.Common
{
    /// <summary>
    /// An API call could not be completed: no network, the server unavailable, or (when <see cref="IsTimeout"/> is
    /// true) the server did not answer in time.
    /// </summary>
    /// <remarks>
    /// Creating this exception no longer changes <see cref="AxCryptOnlineState"/>. The code that detects a real
    /// network failure switches the app offline before throwing (RestCaller, ApiCaller), and
    /// HandleApiExceptionAsync does it for any other OfflineApiException, so those flows end offline exactly as
    /// before. A timeout only means the server is slow: the app stays online, see
    /// <see cref="AxCryptOnlineState.RegisterApiTimeout"/>.
    /// </remarks>
    public class OfflineApiException : ApiException
    {
        public OfflineApiException()
            : base()
        {
        }

        public OfflineApiException(string message)
            : base(message, ErrorStatus.ApiOffline)
        {
        }

        public OfflineApiException(string message, Exception innerException)
            : base(message, ErrorStatus.ApiOffline, innerException)
        {
        }

        /// <summary>
        /// True when the server did not answer within the API timeout. The network works, the server is slow.
        /// </summary>
        public bool IsTimeout { get; private set; }

        /// <summary>
        /// Creates the exception for an API call that timed out.
        /// </summary>
        public static OfflineApiException Timeout(string message, Exception innerException)
        {
            return new OfflineApiException(message, innerException) { IsTimeout = true };
        }
    }
}
