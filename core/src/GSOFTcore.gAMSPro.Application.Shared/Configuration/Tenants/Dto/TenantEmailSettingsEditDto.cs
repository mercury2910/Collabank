using GSOFTcore.gAMSPro.Configuration.Dto;

namespace GSOFTcore.gAMSPro.Configuration.Tenants.Dto
{
    public class TenantEmailSettingsEditDto : EmailSettingsEditDto
    {
        public bool UseHostDefaultEmailSettings { get; set; }
    }
}