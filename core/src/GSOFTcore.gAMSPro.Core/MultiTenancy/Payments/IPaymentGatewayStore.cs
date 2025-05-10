using System.Collections.Generic;

namespace GSOFTcore.gAMSPro.MultiTenancy.Payments
{
    public interface IPaymentGatewayStore
    {
        List<PaymentGatewayModel> GetActiveGateways();
    }
}
