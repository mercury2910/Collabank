using GSOFTcore.gAMSPro.UiCustomization.Dto;
using System.Collections.Generic;

namespace GSOFTcore.gAMSPro.Sessions.Dto
{
    public class GetCurrentLoginInformationsOutput
    {
        public UserLoginInfoDto User { get; set; }

        public TenantLoginInfoDto Tenant { get; set; }

        public ApplicationInfoDto Application { get; set; }

        public UiCustomizationSettingsDto Theme { get; set; }
        public List<string> RoleKeys { get; set; }
    }
}