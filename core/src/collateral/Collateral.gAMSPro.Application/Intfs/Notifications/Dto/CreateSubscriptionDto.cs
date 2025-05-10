using OneSignalApi.Model;

namespace Collateral.gAMSPro.Notifications.Dto
{
    public class CreateSubscriptionDto
    {
        public string ExternalId { get; set; }
        public CreateSubscriptionRequestBody Subscription { get; set; }
    }
}
