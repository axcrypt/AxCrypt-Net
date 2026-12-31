using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

using AxCrypt.Abstractions;
using AxCrypt.Abstractions.Rest;
using AxCrypt.Api.Model;
using AxCrypt.Common;

using static AxCrypt.Abstractions.TypeResolve;

namespace AxCrypt.Api
{
    public class GlobalApiClient
    {
        private ApiCaller Caller { get; } = new ApiCaller();

        private Uri BaseUrl { get; }

        private TimeSpan Timeout { get; }

        private static IStringSerializer Serializer
        {
            get
            {
                return New<IStringSerializer>();
            }
        }

        public GlobalApiClient(Uri baseUrl, TimeSpan timeout)
        {
            BaseUrl = baseUrl;
            Timeout = timeout;
        }

        public async Task<ApiVersion> ApiVersionAsync(string appPlatform, string appVersion)
        {
            Uri resource = BaseUrl.PathCombine($"global/apiversion?AppPlatform={appPlatform ?? ""}&AppVersion={appVersion ?? ""}&UserCulture={CultureInfo.CurrentUICulture.Name}");

            RestResponse restResponse;
            if (New<AxCryptOnlineState>().IsOnline)
            {
                restResponse = await Caller.RestAsync(new RestIdentity(), new RestRequest(resource, Timeout)).Free();
                ApiCaller.EnsureStatusOk(restResponse);
                ApiVersion apiVersion = Serializer.Deserialize<ApiVersion>(restResponse.Content);
                return apiVersion;
            }
            return ApiVersion.Zero;
        }

        /// <summary>
        /// Checks whether the AxCrypt server answers, regardless of the app's online state. Unlike
        /// <see cref="ApiVersionAsync"/>, this sends the request even while the app is marked offline, so it can be used
        /// to detect that the server is reachable again. Never throws: any failure means "not responding".
        /// </summary>
        /// <returns>true if the server answered with 200 OK.</returns>
        public async Task<bool> IsServerRespondingAsync()
        {
            Uri resource = BaseUrl.PathCombine("global/apiversion");

            // Debug builds use no API timeout (TimeSpan.Zero = wait forever); a check must always give up eventually.
            TimeSpan timeout = Timeout > TimeSpan.Zero ? Timeout : TimeSpan.FromSeconds(15);
            try
            {
                RestResponse restResponse = await Caller.RestAsync(new RestIdentity(), new RestRequest(resource, timeout)).Free();
                return restResponse.StatusCode == System.Net.HttpStatusCode.OK;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<IList<CultureInfo>> GetCultureInfoListAsync()
        {
            Uri resource = BaseUrl.PathCombine("global/support/cultures");

            if (New<AxCryptOnlineState>().IsOnline)
            {
                RestResponse restResponse = await Caller.RestAsync(new RestIdentity(), new RestRequest(resource, Timeout)).Free();
                ApiCaller.EnsureStatusOk(restResponse);
                return DeserialieWorkAroundForCultureInfoPclFrameworkProblems(restResponse);
            }

            return await Task.FromResult((IList<CultureInfo>)null); ;
        }

        private static IList<CultureInfo> DeserialieWorkAroundForCultureInfoPclFrameworkProblems(RestResponse restResponse)
        {
            IList<string> cultureInfoStrings = Serializer.Deserialize<IList<string>>(restResponse.Content);
            return cultureInfoStrings.Select(cit => new CultureInfo(cit)).ToList();
        }
    }
}