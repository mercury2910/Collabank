using System;
using System.Text.Json.Serialization;

namespace Collateral.gAMSPro.Notifications.Dto
{
    /// <summary>
    /// <see cref="Collateral.gAMSPro.Models.TSDB_NOTIFICATION"/>
    /// </summary>

    public class NotificationEntity
    {
        public int Id { get; set; }
        public string OneSignalId { get; set; }
        public string OneSignalNotificationId { get; set; }
        public string Heading { get; set; }
        public string Content { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? LastModificationTime { get; set; }

        [JsonIgnore]
        public int TotalCount { get; set; }
    }
}
