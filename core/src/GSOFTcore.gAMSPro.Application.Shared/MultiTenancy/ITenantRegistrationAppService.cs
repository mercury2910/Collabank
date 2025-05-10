using Abp.Application.Services;
using GSOFTcore.gAMSPro.Editions.Dto;
using GSOFTcore.gAMSPro.MultiTenancy.Dto;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.MultiTenancy
{
    public interface ITenantRegistrationAppService : IApplicationService
    {
        Task<RegisterTenantOutput> RegisterTenant(RegisterTenantInput input);

        Task<EditionsSelectOutput> GetEditionsForSelect();

        Task<EditionSelectDto> GetEdition(int editionId);
    }
}