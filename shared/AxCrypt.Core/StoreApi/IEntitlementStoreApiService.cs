using AxCrypt.Api.Model.Entitlement;

namespace AxCrypt.Core.StoreApi
{
    public interface IEntitlementStoreApiService
    {
        Task<EntitlementApiModel> GetUserCountDetailsAsync(EntitlementUsageRequestModel featureUsageModel);

        Task<bool> InsertUserUsageCountAsync(EntitlementUsageRequestModel featureUsageModel);
    }
}
