using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Security.Recaptcha
{
    public interface IRecaptchaValidator
    {
        Task ValidateAsync(string captchaResponse);
    }
}