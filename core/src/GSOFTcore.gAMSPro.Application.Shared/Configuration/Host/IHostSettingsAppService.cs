using Abp.Application.Services;
using GSOFTcore.gAMSPro.Configuration.Host.Dto;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Configuration.Host
{
    public interface IHostSettingsAppService : IApplicationService
    {
        Task<HostSettingsEditDto> GetAllSettings();

        Task<HostSettingResultDto> UpdateAllSettings(HostSettingsEditDto input);

        Task SendTestEmail(SendTestEmailInput input);
    }
}
