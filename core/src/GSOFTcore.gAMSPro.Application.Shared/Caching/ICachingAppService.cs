using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GSOFTcore.gAMSPro.Caching.Dto;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Caching
{
    public interface ICachingAppService : IApplicationService
    {
        ListResultDto<CacheDto> GetAllCaches();

        Task ClearCache(EntityDto<string> input);

        Task ClearAllCaches();

        void ClearTmpFolderUpload();

        void ClearPermissionAndRole();
    }
}
