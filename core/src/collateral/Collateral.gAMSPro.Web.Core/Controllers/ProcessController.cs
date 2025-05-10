using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Process;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.Utils;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]

    public class ProcessController : CollateralControllerBase
    {
        private readonly IProcessAppService _processAppService;
        public ProcessController(IProcessAppService processAppService)
        {
            _processAppService = processAppService;
        }

        [HttpGet]
        public Task<PagedResultDto<GetProcessDto>> GetProcessListFilter(ProcessListFilterDto processFilter)
        {
            return _processAppService.GetProcessListFilter(processFilter);
        }

        [HttpPost]
        public Task<ResultDto> CreateProcess([FromBody] List<CreateProcessDto> inputs)
        {
            return _processAppService.CreateProcesses(inputs);
        }

        [HttpPost]
        public Task<ResultDto> UpdateProcess([FromBody] List<UpdateProcessDto> inputs)
        {
            return _processAppService.UpdateProcess(inputs);
        }

        [HttpDelete]
        public Task<ResultDto> DeleteProcess([FromBody] List<int> ids)
        {
            return _processAppService.DeleteProcessByIds(ids);
        }

        [HttpPost]
        public async Task<ResultDto> HandleProcess([FromBody] HandleProcessDto input)
        {
            return await _processAppService.HandleProcess(input);
        }

        [HttpPatch]
        public async Task<ResultDto> DistributeProcesses([FromBody] List<int> processIds)
        {
            return await _processAppService.DistributeProcesses(processIds);
        }

        [HttpPatch]
        public async Task<ResultDto> CancelDistributeProcesses([FromBody] List<int> processIds)
        {
            return await _processAppService.CancelDistributeProcesses(processIds);
        }
    }
}
