using Abp.Auditing;
using GSOFTcore.gAMSPro.Configuration.Dto;
using GSOFTcore.gAMSPro.Configuration.Host.Dto;
using System.ComponentModel.DataAnnotations;

namespace GSOFTcore.gAMSPro.Install.Dto
{
    public class InstallDto
    {
        [Required]
        [DisableAuditing]
        public string ConnectionString { get; set; }

        [Required]
        [DisableAuditing]
        public string AdminPassword { get; set; }

        [Required]
        public string WebSiteUrl { get; set; }

        public string ServerUrl { get; set; }

        [Required]
        public string DefaultLanguage { get; set; }

        public EmailSettingsEditDto SmtpSettings { get; set; }

        public HostBillingSettingsEditDto BillInfo { get; set; }
    }
}