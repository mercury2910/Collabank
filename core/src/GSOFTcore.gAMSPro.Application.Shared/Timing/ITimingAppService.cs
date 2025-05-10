using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GSOFTcore.gAMSPro.Timing.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Timing
{
    public interface ITimingAppService : IApplicationService
    {
        Task<ListResultDto<NameValueDto>> GetTimezones(GetTimezonesInput input);

        Task<List<ComboboxItemDto>> GetTimezoneComboboxItems(GetTimezoneComboboxItemsInput input);
    }
}
