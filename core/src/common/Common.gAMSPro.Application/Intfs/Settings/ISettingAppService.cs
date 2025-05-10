using Common.gAMSPro.Settings.Dto;
using System.Threading.Tasks;

namespace Common.gAMSPro.Settings
{
    public interface ISettingAppService
    {
        Task<SettingDto> GetAllAppSetting();
    }
}
