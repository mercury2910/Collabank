using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Collateral.gAMSPro.TimeOffs;
using Collateral.gAMSPro.TimeOffs.Dto;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;

namespace Collateral.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]

    public class TimeOffController : CollateralControllerBase
    {
        private readonly ITimeOffAppService _timeOffAppService;
        public TimeOffController(ITimeOffAppService timeOffAppService)
        {
            _timeOffAppService = timeOffAppService;
        }

        [HttpGet]
        public Task<TimeOffDto> GetTimeOffById(int id)
        {
            return _timeOffAppService.GetTimeOffById(id);
        }

        // [HttpGet]
        // public Task<List<GetTimeOffDto>> GetTimeOffByEmployeeId(int employeeId)
        // {
        //     return _timeOffAppService.GetTimeOffByEmployeeId(employeeId);
        // }

        [HttpGet]
        public Task<PagedResultDto<TimeOffDto>> GetTimeOffListFilter(TimeOffListFilterDto input)
        {
            return _timeOffAppService.GetTimeOffListFilter(input);
        }

        [HttpPost]
        public Task<ResultDto> CreateTimeOff([FromBody] CreateTimeOffDto input)
        {
            return _timeOffAppService.CreateTimeOff(input);
        }

        [HttpPut]
        public Task<ResultDto> UpdateTimeOff([FromBody] UpdateTimeOffDto input)
        {
            return _timeOffAppService.UpdateTimeOff(input);
        }

        [HttpDelete]
        public Task<ResultDto> DeleteTimeOffById(int id)
        {
            return _timeOffAppService.DeleteTimeOffById(id);
        }

        [HttpPatch]
        public Task<ResultDto> ApproveTimeOff(int id)
        {
            return _timeOffAppService.ApproveTimeOff(id);
        }
    }
}
