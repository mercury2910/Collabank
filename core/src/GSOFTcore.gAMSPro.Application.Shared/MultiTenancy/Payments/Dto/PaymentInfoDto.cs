using GSOFTcore.gAMSPro.Editions.Dto;

namespace GSOFTcore.gAMSPro.MultiTenancy.Payments.Dto
{
    public class PaymentInfoDto
    {
        public EditionSelectDto Edition { get; set; }

        public decimal AdditionalPrice { get; set; }
    }
}
