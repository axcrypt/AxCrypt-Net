using Newtonsoft.Json;
using System;

namespace AxCrypt.Api.Model.Reseller
{
    /// <summary>
    /// Counts shown on the reseller dashboard.
    /// </summary>
    public class ResellerDashboardApiModel
    {
        [JsonProperty("resellerId")]
        public Guid ResellerId { get; set; }

        [JsonProperty("businesscount")]
        public int BusinessCount { get; set; }

        [JsonProperty("membercount")]
        public int MemberCount { get; set; }

        [JsonProperty("rolecount")]
        public int RoleCount { get; set; }
    }
}
