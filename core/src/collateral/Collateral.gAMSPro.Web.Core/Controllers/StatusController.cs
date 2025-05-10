using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Collateral.gAMSPro.Status;
using Collateral.gAMSPro.Status.Dto;
using Abp.Application.Services.Dto;
using System.Collections.Generic;
using Collateral.gAMSPro.Utils;

namespace Collateral.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]

    public class StatusController : CollateralControllerBase
    {
        private readonly IStatusAppService _statusAppService;
        public StatusController(IStatusAppService statusAppService)
        {
            _statusAppService = statusAppService;
        }

        [HttpGet]
        public Task<StatusEntity> GetStatusById(int id)
        {
            return _statusAppService.GetStatusById(id);
        }

        [HttpGet]
        public Task<List<string>> GetStatusNameList()
        {
            return _statusAppService.GetStatusNameList();
        }

        [HttpGet]
        public Task<PagedResultDto<StatusEntity>> GetStatusListFilter(StatusListFilterDto input)
        {
            return _statusAppService.GetStatusListFilter(input);
        }

        [HttpPost]
        public Task<ResultDto> CreateStatus([FromBody] CreateStatusDto input)
        {
            return _statusAppService.CreateStatus(input);
        }

        [HttpPut]
        public Task<ResultDto> UpdateStatus([FromBody] UpdateStatusDto input)
        {
            return _statusAppService.UpdateStatus(input);
        }

        [HttpDelete]
        public Task<ResultDto> DeleteStatusById(int id)
        {
            return _statusAppService.DeleteStatusById(id);
        }

        [HttpPatch]
        public Task<ResultDto> ApproveStatus(int id)
        {
            return _statusAppService.ApproveStatus(id);
        }
    }
}
