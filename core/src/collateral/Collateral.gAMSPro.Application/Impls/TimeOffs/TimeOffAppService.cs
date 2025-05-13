using Abp.Application.Services.Dto;
using Abp.Authorization;
using System.Threading.Tasks;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Core.Authorization;
using Collateral.gAMSPro.TimeOffs.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;

namespace Collateral.gAMSPro.TimeOffs
{
    [AbpAuthorize]
    public class TimeOffAppService : gAMSProCollateralAppServiceBase, ITimeOffAppService
    {
        private ITimeOffService _timeOffService;

        public TimeOffAppService(ITimeOffService timeOffService)
        {
            _timeOffService = timeOffService;
        }

        #region Public Method

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.TimeOff, gAMSProCorePermissions.Action.View)]
        public Task<TimeOffDto> GetTimeOffById(int id)
        {
            return _timeOffService.GetTimeOffById(id);
        }

        // [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.TimeOff, gAMSProCorePermissions.Action.View)]
        // public Task<List<GetTimeOffDto>> GetTimeOffByEmployeeId(int employeeId)
        // {
        //     return _timeOffService.GetTimeOffByEmployeeId(employeeId);
        // }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.TimeOff, gAMSProCorePermissions.Action.Search)]
        public Task<PagedResultDto<TimeOffDto>> GetTimeOffListFilter(TimeOffListFilterDto timeOffFilter)
        {
            return _timeOffService.GetTimeOffListFilter(timeOffFilter);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.TimeOff, gAMSProCorePermissions.Action.Create)]
        public Task<ResultDto> CreateTimeOff(CreateTimeOffDto input)
        {
            return _timeOffService.CreateTimeOff(input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.TimeOff, gAMSProCorePermissions.Action.Update)]
        public Task<ResultDto> UpdateTimeOff(UpdateTimeOffDto input)
        {
            return _timeOffService.UpdateTimeOff(input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.TimeOff, gAMSProCorePermissions.Action.Delete)]
        public Task<ResultDto> DeleteTimeOffById(int id)
        {
            return _timeOffService.DeleteTimeOffById(id);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.TimeOff, gAMSProCorePermissions.Action.Approve)]
        public Task<ResultDto> ApproveTimeOff(int id)
        {
            return _timeOffService.ApproveTimeOff(id);
        }

        #endregion
    }
}
