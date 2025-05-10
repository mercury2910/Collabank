using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Security
{
    public interface IPasswordComplexitySettingStore
    {
        Task<PasswordComplexitySetting> GetSettingsAsync();
    }
}
