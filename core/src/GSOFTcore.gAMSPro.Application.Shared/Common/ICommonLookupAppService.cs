using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GSOFTcore.gAMSPro.Common.Dto;
using GSOFTcore.gAMSPro.Editions.Dto;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Common
{
    public interface ICommonLookupAppService : IApplicationService
    {
        Task<ListResultDto<SubscribableEditionComboboxItemDto>> GetEditionsForCombobox(bool onlyFreeItems = false);

        Task<PagedResultDto<NameValueDto>> FindUsers(FindUsersInput input);

        GetDefaultEditionNameOutput GetDefaultEditionName();
    }
}