using System;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.Notifications.Dto
{
    public class NotificationListFilterDto
    {
        [Required]
        public string OneSignalId { get; set; }

        public string? OneSignalNotificationId { get; set; }
        public string? Heading { get; set; }
        public string? Content { get; set; }
        public bool? IsRead { get; set; }
        public DateTime? CreationTimeMin { get; set; }
        public DateTime? CreationTimeMax { get; set; }
        public int SkipCount { get; set; }

        [Required, Range(1, int.MaxValue)]
        public int MaxResultCount { get; set; }

        public string Sorting { get; set; }
    }
}
