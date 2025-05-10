using System.ComponentModel.DataAnnotations;

namespace GSOFTcore.gAMSPro.Authorization.Users.Dto
{
    public class ChangeUserLanguageDto
    {
        [Required]
        public string LanguageName { get; set; }
    }
}
