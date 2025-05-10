using Abp.Application.Services;
using GSOFTcore.gAMSPro.Configuration.Tenants.Dto;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Configuration.Tenants
{
    public interface ITenantSettingsAppService : IApplicationService
    {
        Task<TenantSettingsEditDto> GetAllSettings();

        Task UpdateAllSettings(TenantSettingsEditDto input);

        Task ClearLogo();

        Task ClearCustomCss();
    }
}
