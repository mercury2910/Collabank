using Collateral.gAMSPro.Consts;
using System.Collections.Generic;

namespace Collateral.gAMSPro.Notifications.Dto
{
    public class RequestNotificationTemplateDto
    {
        public string OneSignalAppId { get; set; }
        public string ReqCode { get; set; }
        public string ReqTypeName { get; set; }
        public string StatusRack { get; set; }
        public List<string> ExternalIds { get; set; }
        public NotificationType NotificationType { get; set; }
    }
}
