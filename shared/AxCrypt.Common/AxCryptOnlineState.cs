using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AxCrypt.Common
{
    public class AxCryptOnlineState
    {
        private bool? _isOnline;

        public event EventHandler OnlineStateChanged;

        public bool IsFirstSignIn { get; set; } = true;

        public bool IsOnline
        {
            get
            {
                return _isOnline.GetValueOrDefault(true);
            }
            set
            {
                bool? wasOnline = _isOnline;
                _isOnline = value;
                if (wasOnline != _isOnline)
                {
                    OnOnlineStateChanged(new EventArgs());
                }
            }
        }

        public bool IsOffline
        {
            get
            {
                return !_isOnline.GetValueOrDefault(true);
            }
            set
            {
                bool? wasOnline = _isOnline;
                _isOnline = !value;
                if (wasOnline != _isOnline)
                {
                    OnOnlineStateChanged(new EventArgs());
                }
            }
        }

        /// <summary>
        /// API timeouts in a row before the app switches offline. One slow call keeps the app online; if the server
        /// stays slow, going offline avoids every following call waiting for the full timeout as well.
        /// </summary>
        public const int ApiTimeoutsBeforeOffline = 2;

        private int _consecutiveApiTimeouts;

        /// <summary>
        /// Records an API call that timed out, and switches the app offline when <see cref="ApiTimeoutsBeforeOffline"/>
        /// calls in a row have timed out.
        /// </summary>
        public void RegisterApiTimeout()
        {
            if (System.Threading.Interlocked.Increment(ref _consecutiveApiTimeouts) < ApiTimeoutsBeforeOffline)
            {
                return;
            }

            System.Threading.Interlocked.Exchange(ref _consecutiveApiTimeouts, 0);
            IsOnline = false;
        }

        /// <summary>
        /// Records that the server answered an API call, which ends a run of timeouts.
        /// </summary>
        public void RegisterApiResponse()
        {
            System.Threading.Interlocked.Exchange(ref _consecutiveApiTimeouts, 0);
        }

        public void RaiseOnlineStateChanged()
        {
            OnOnlineStateChanged(new EventArgs());
        }

        protected virtual void OnOnlineStateChanged(EventArgs e)
        {
            OnlineStateChanged?.Invoke(this, e);
        }
    }
}