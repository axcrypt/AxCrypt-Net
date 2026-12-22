using Newtonsoft.Json;

namespace AxCrypt.Api.Model.Migration
{
    [JsonObject(MemberSerialization.OptIn)]
    public class NewsLetterApiModel
    {
        public NewsLetterApiModel()
        {
        }

        public NewsLetterApiModel(string id, string uniqueName, string subject, string tag,
            string twoLetterisolanguagename, DateTime firstUtc, DateTime lastUtc, string userFilter,
            string newsletterLanguage, string subscriptionLevels, int emailLimit, string emailFilter,
            int accountsolderthanindaysfilter, bool isReseller, DateTime createddate, DateTime sentdate, bool excludeTrialOrPaidUsers)
        {
            Id = id;
            UniqueName = uniqueName;
            Subject = subject;
            Tag = tag;
            TwoLetterISOLanguageName = twoLetterisolanguagename;
            FirstUtc = firstUtc;
            LastUtc = lastUtc;
            UserFilter = userFilter;
            NewsletterLanguage = newsletterLanguage;
            SubscriptionLevels = subscriptionLevels;
            EmailLimit = emailLimit;
            EmailFilter = emailFilter;
            AccountsOlderThanInDaysFilter = accountsolderthanindaysfilter;
            IsReseller = isReseller;
            CreatedDate = createddate;
            SentDate = sentdate;
            ExcludeTrialOrPaidUsers = excludeTrialOrPaidUsers;
        }

        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("uniqueName")]
        public string UniqueName { get; set; }

        [JsonProperty("subject")]
        public string Subject { get; set; }

        [JsonProperty("tag")]
        public string Tag { get; set; }

        [JsonProperty("twoLetterISOLanguageName")]
        public string TwoLetterISOLanguageName { get; set; }

        [JsonProperty("firstDate")]
        public DateTime FirstUtc { get; set; }

        [JsonProperty("lastDate")]
        public DateTime LastUtc { get; set; }

        [JsonProperty("userFilter")]
        public string UserFilter { get; set; }

        [JsonProperty("languageFilter")]
        public string NewsletterLanguage { get; set; }

        [JsonProperty("subscriptionLevel")]
        public string SubscriptionLevels { get; set; }

        [JsonProperty("emailSendLimit")]
        public int EmailLimit { get; set; }

        [JsonProperty("emailFilter")]
        public string EmailFilter { get; set; }

        [JsonProperty("accountsOlderThanFilter")]
        public int AccountsOlderThanInDaysFilter { get; set; }

        [JsonProperty("isReseller")]
        public bool IsReseller { get; set; }

        [JsonProperty("createdDate")]
        public DateTime CreatedDate { get; set; }

        [JsonProperty("sentDate")]
        public DateTime SentDate { get; set; }

        [JsonProperty("excludePaidTrialUsers")]
        public bool ExcludeTrialOrPaidUsers { get; set; }
    }
}