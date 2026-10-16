using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AxCrypt.Abstractions.Rest
{
    public class RestRequest
    {
        public RestContent Content { get; private set; }

        public RestHeaders Headers { get; private set; }

        public TimeSpan Timeout { get; private set; }

        public string Method { get; private set; }

        public Uri Url { get; private set; }

        public RestAuthMode AuthMode { get; set; } = RestAuthMode.Bearer;

        /// <summary>
        /// Set on requests to endpoints that decrypt or re-encrypt the user's keys on the server, which the JWT alone cannot
        /// unlock. The password is then sent in the X-AxCrypt-Passphrase header. Leave it off everywhere else, so the
        /// password travels only where it is needed. Applies to <see cref="RestAuthMode.Bearer"/> requests only.
        /// </summary>
        public bool SendsPassphrase { get; set; }

        public RestRequest(string method, Uri url, TimeSpan timeout, RestContent content)
        {
            Method = method;
            Url = url;
            Content = content;

            Headers = new RestHeaders();
            Timeout = timeout;
        }

        public RestRequest(string method, Uri url, TimeSpan timeout)
            : this(method, url, timeout, new RestContent())
        {
        }

        public RestRequest(Uri url, TimeSpan timeout) : this("GET", url, timeout)
        {
        }
    }
}