using System.ComponentModel.DataAnnotations;

namespace GSOFTcore.gAMSPro.Localization.Dto
{
    public class CreateOrUpdateLanguageInput
    {
        [Required]
        public ApplicationLanguageEditDto Language { get; set; }
    }
}