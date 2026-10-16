using AxCrypt.Abstractions;
using AxCrypt.Api.Model;
using AxCrypt.Api.Model.MFA;
using AxCrypt.Core.StoreApi;
using static AxCrypt.Abstractions.TypeResolve;

namespace AxCrypt.Core.UI
{
    public static class UserMultiFactorAuthHandler
    {
        public static async Task<MultiFactorAuthType> GetMultiFactorStatusAsync(string userEmail, string currentDeviceInfo)
        {
            MultiFactorAuthApiModel authStatusApiModel = await New<IMultiFactorStoreApiService>().GetMultiFactorAuthStatusAsync(userEmail);
            if (authStatusApiModel == null || string.IsNullOrEmpty(authStatusApiModel.MfaEnabledTypes))
            {
                return MultiFactorAuthType.None;
            }

            if (!Enum.TryParse(authStatusApiModel.MfaEnabledTypes, out MultiFactorAuthType selectedMultiFactorAuthType))
            {
                return MultiFactorAuthType.None;
            }

            if (string.IsNullOrEmpty(authStatusApiModel.UserDevice))
            {
                return selectedMultiFactorAuthType;
            }

            if (!CheckUserDeviceExpiry(authStatusApiModel, currentDeviceInfo))
            {
                return MultiFactorAuthType.None;
            }

            return selectedMultiFactorAuthType;
        }

        private static bool CheckUserDeviceExpiry(MultiFactorAuthApiModel authStatusApiModel, string currentDeviceInfo)
        {
            if (authStatusApiModel.RememberUntil == default || string.IsNullOrEmpty(authStatusApiModel.UserDevice))
            {
                return false;
            }

            if (New<INow>().Utc > authStatusApiModel.RememberUntil)
            {
                return true;
            }

            byte[] encodedDeviceInfo = Convert.FromBase64String(authStatusApiModel.UserDevice);
            string decodeUserDevice = System.Text.Encoding.UTF8.GetString(encodedDeviceInfo, 0, encodedDeviceInfo.Length);
            if (decodeUserDevice != currentDeviceInfo)
            {
                return true;
            }

            return false;
        }
    }
}