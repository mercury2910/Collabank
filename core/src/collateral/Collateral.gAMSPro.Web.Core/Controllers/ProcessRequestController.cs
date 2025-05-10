using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.ProcessHistory.Dto;
using Collateral.gAMSPro.ProcessRequests;
using Collateral.gAMSPro.ProcessRequests.Dto;
using Collateral.gAMSPro.Utils;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]

    public class ProcessRequestController : CollateralControllerBase
    {
        private readonly IProcessRequestAppService _processRequestAppService;
        public ProcessRequestController(IProcessRequestAppService processRequestAppService)
        {
            _processRequestAppService = processRequestAppService;
        }

        [HttpGet]
        public async Task<List<NumberOfRequestDto>> GetProcessRequestNumber()
        {
            return await _processRequestAppService.GetProcessRequestNumber();
        }

        [HttpGet]
        public async Task<GetProcessRequestDto> GetProcessRequestById(int id)
        {
            return await _processRequestAppService.GetProcessRequestById(id);
        }

        [HttpGet]
        public async Task<List<GetProcessRequestHistoryDto>> GetHistoryByProcessId(int processId)
        {
            return await _processRequestAppService.GetHistoryByProcessId(processId);
        }

        [HttpGet]
        public async Task<PagedResultDto<ProcessRequestListDto>> GetProcessRequestListFilter(ProcessRequestFilterDto input)
        {
            return await _processRequestAppService.GetProcessRequestListFilter(input);
        }

        [HttpPost]
        public async Task<ResultDto> HandleProcess([FromBody] HandleProcessDto input)
        {
            return await _processRequestAppService.HandleRequest(input);
        }
    }
}
