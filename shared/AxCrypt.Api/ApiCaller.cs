using AxCrypt.Abstractions;
using AxCrypt.Abstractions.Rest;
using AxCrypt.Api.Response;
using AxCrypt.Common;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using static AxCrypt.Abstractions.TypeResolve;

namespace AxCrypt.Api
{
    public class ApiCaller
    {
        public ApiCaller()
        {
        }

        public async Task<RestResponse> RestAsync(RestIdentity identity, RestRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            RestResponse response;
            try
            {
                response = await RestCaller.SendAsync(identity, request).Free();
            }
            catch (OfflineApiException oex) when (oex.IsTimeout)
            {
                // Server slow, network fine: stays online unless the server keeps timing out.
                TrackOnlineState(state => state.RegisterApiTimeout());
                throw;
            }
            catch (OperationCanceledException ex)
            {
                TrackOnlineState(state => state.RegisterApiTimeout());
                throw OfflineApiException.Timeout(ApiCallMessage(request, ex), ex);
            }
            catch (TimeoutException ex)
            {
                TrackOnlineState(state => state.RegisterApiTimeout());
                throw OfflineApiException.Timeout(ApiCallMessage(request, ex), ex);
            }
            catch (Exception ex) when (!(ex is OfflineApiException))
            {
                throw new ApiException(ApiCallMessage(request, ex), ex);
            }

            TrackOnlineState(state => state.RegisterApiResponse());
            return response;
        }

        // ApiCaller is also used where no AxCryptOnlineState is registered (unit tests, server-side code). There is no
        // online state to track then, and the API call itself must not fail because of it.
        private static void TrackOnlineState(Action<AxCryptOnlineState> track)
        {
            AxCryptOnlineState onlineState;
            try
            {
                onlineState = New<AxCryptOnlineState>();
            }
            catch (ArgumentException)
            {
                return;
            }
            track(onlineState);
        }

        public static void EnsureStatusOk(RestResponse restResponse)
        {
            if (restResponse == null)
            {
                throw new ArgumentNullException(nameof(restResponse));
            }

            if (restResponse.StatusCode == HttpStatusCode.Unauthorized)
            {
                throw new UnauthorizedException(restResponse.Content, ErrorStatus.ApiHttpResponseError);
            }
            if (restResponse.StatusCode == HttpStatusCode.ServiceUnavailable)
            {
                // The server is down: go offline, as the exception's constructor used to do.
                TrackOnlineState(state => state.IsOnline = false);
                throw new OfflineApiException("Service unavailable.");
            }
            if (restResponse.StatusCode == HttpStatusCode.BadRequest)
            {
                throw new BadRequestApiException(string.IsNullOrEmpty(restResponse.Content) ? "Malformed API request." : restResponse.Content, restResponse.StatusCode);
            }
            if (restResponse.StatusCode != HttpStatusCode.OK && restResponse.StatusCode != HttpStatusCode.Created && restResponse.StatusCode != HttpStatusCode.NoContent)
            {
                throw new ApiException(restResponse.Content, restResponse.StatusCode);
            }
        }

        private static string ApiCallMessage(RestRequest request, Exception exception)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0} {1} failed: {2}", request.Method, request.Url, exception.Message);
        }

        public static void EnsureStatusOk(ResponseBase apiResponse)
        {
            if (apiResponse == null)
            {
                throw new ArgumentNullException(nameof(apiResponse));
            }

            if (apiResponse.Status != 0)
            {
                throw new ApiException(apiResponse.Message, ErrorStatus.ApiError);
            }
        }

        private static IRestCaller RestCaller
        {
            get
            {
                return New<IRestCaller>();
            }
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1055:UriReturnValuesShouldNotBeStrings")]
        public static string UrlEncode(string value)
        {
            return RestCaller.UrlEncode(value);
        }

        public static string PathSegmentEncode(string value)
        {
            return UrlEncode(value).Replace("%2B", "+").Replace("%40", "@");
        }

        public static string EncodePathParams(string pathParams)
        {
            return pathParams.Replace("+", "%2B");
        }
    }
}
