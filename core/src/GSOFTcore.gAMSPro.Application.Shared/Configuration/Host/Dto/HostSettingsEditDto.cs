using GSOFTcore.gAMSPro.Configuration.Dto;
using System.ComponentModel.DataAnnotations;

namespace GSOFTcore.gAMSPro.Configuration.Host.Dto
{
    public class HostSettingsEditDto
    {
        [Required]
        public GeneralSettingsEditDto General { get; set; }

        [Required]
        public HostUserManagementSettingsEditDto UserManagement { get; set; }

        [Required]
        public EmailSettingsEditDto Email { get; set; }

        [Required]
        public TenantManagementSettingsEditDto TenantManagement { get; set; }

        [Required]
        public SecuritySettingsEditDto Security { get; set; }

        public HostBillingSettingsEditDto Billing { get; set; }

        public OtherSettingsEditDto OtherSettings { get; set; }

        public UserLoginSettingEditDto UserLoginSettingEditDto { get; set; }

        public CommonSettingEditDto CommonSettingEditDto { get; set; }
        public LogoCompanySettingDto LogoCompanySettingDto { get; set; }
        public SftpSettingEditDto SftpSettingEditDto { get; set; }
    }
}