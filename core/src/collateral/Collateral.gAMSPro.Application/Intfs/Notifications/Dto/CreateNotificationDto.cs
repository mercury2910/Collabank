using Abp.Domain.Entities.Auditing;
using System;

namespace Collateral.gAMSPro.Notifications.Dto
{
    public class CreateNotificationDto: IHasCreationTime
    {
        public string OneSignalId { get; set; }
        public string OneSignalNotificationId { get; set; }
        public string Heading { get; set; }
        public string Content { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreationTime { get; set; } = DateTime.Now;
    }
}
