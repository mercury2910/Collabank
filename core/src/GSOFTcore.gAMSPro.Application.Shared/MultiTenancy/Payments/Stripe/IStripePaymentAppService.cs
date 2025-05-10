using Abp.Application.Services;
using GSOFTcore.gAMSPro.MultiTenancy.Payments.Stripe.Dto;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.MultiTenancy.Payments.Stripe
{
    public interface IStripePaymentAppService : IApplicationService
    {
        Task ConfirmPayment(StripeConfirmPaymentInput input);

        Task CreateSubscription(StripeCreateSubscriptionInput input);

        Task UpdateSubscription(StripeUpdateSubscriptionInput input);

        StripeConfigurationDto GetConfiguration();
    }
}