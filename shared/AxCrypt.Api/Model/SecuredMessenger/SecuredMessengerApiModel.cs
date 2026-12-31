using Newtonsoft.Json;

namespace AxCrypt.Api.Model.SecuredMessenger
{
    [JsonObject(MemberSerialization.OptIn)]
    public class SecuredMessengerApiModel : BaseApiModel
    {
        public SecuredMessengerApiModel()
        {
        }

        [JsonProperty("id")]
        public long Id { get; set; }

        [JsonProperty("messageId")]
        public Guid MessageId { get; set; }

        [JsonProperty("sender")]
        public string Sender { get; set; } = string.Empty;

        [JsonProperty("receiver")]
        public IEnumerable<MessengerReceiverApiModel> Receiver { get; set; } = new List<MessengerReceiverApiModel>();

        [JsonProperty("visibility")]
        public string Visibility { get; set; } = string.Empty;

        [JsonProperty("visibleuntil")]
        public DateTime VisibleUntil { get; set; }

        [JsonProperty("encryptedMessage")]
        public string EncryptedMessage { get; set; } = string.Empty;

        [JsonProperty("parentid")]
        public Guid ParentId { get; set; }

        /// <summary>
        /// The topic's subject, encrypted by the client for the same people as the message (the server never sees it
        /// in plain text). Null for older messages, which may carry it in the message text instead.
        /// </summary>
        [JsonProperty("encryptedSubject")]
        public string? EncryptedSubject { get; set; }

        /// <summary>The Business group a group conversation was sent to; null for one-to-one conversations.</summary>
        [JsonProperty("groupId")]
        public long? GroupId { get; set; }

        /// <summary>Read only: the group's current name, filled in by the server. Not sent when posting.</summary>
        [JsonProperty("groupName")]
        public string? GroupName { get; set; }

        /// <summary>
        /// Read only, conversation lists only: messages in this conversation the user received and hasn't read.
        /// Each list row is one conversation, shown by its newest message in that folder.
        /// </summary>
        [JsonProperty("unreadCount")]
        public int UnreadCount { get; set; }

        /// <summary>Read only, conversation lists only: messages in this conversation the user can see.</summary>
        [JsonProperty("messageCount")]
        public int MessageCount { get; set; }

        /// <summary>Read only, conversation lists only: who wrote the newest message in this conversation.</summary>
        [JsonProperty("latestSender")]
        public string? LatestSender { get; set; }
    }
}