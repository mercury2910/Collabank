using Abp.Application.Services;
using GSOFTcore.gAMSPro.MultiTenancy.Payments.Dto;
using GSOFTcore.gAMSPro.MultiTenancy.Payments.PayPal.Dto;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.MultiTenancy.Payments.PayPal
{
    public interface IPayPalPaymentAppService : IApplicationService
    {
        Task ConfirmPayment(long paymentId, string paypalPaymentId, string paypalPayerId);

        PayPalConfigurationDto GetConfiguration();

        Task CancelPayment(CancelPaymentDto input);
    }
}
