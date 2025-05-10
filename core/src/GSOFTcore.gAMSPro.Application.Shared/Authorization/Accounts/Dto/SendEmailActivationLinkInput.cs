using System.ComponentModel.DataAnnotations;

namespace GSOFTcore.gAMSPro.Authorization.Accounts.Dto
{
    public class SendEmailActivationLinkInput
    {
        [Required]
        public string EmailAddress { get; set; }
    }
}