using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Utils;
using Collateral.gAMSPro.ProcessSteps.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;
using Collateral.gAMSPro.ProcessSteps;

namespace Collateral.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]

    public class ProcessStepController : CollateralControllerBase
    {
        private readonly IProcessStepAppService _processStepAppService;
        public ProcessStepController(IProcessStepAppService processStepAppService)
        {
            _processStepAppService = processStepAppService;
        }

        [HttpGet]
        public Task<ProcessStepDto> GetProcessStepById(int id)
        {
            return _processStepAppService.GetProcessStepById(id);
        }

        [HttpGet]
        public Task<List<string>> GetProcessStepNameList()
        {
            return _processStepAppService.GetProcessStepNameList();
        }

        [HttpGet]
        public Task<PagedResultDto<ProcessStepDto>> GetProcessStepListFilter(ProcessStepFilterDto input)
        {
            return _processStepAppService.GetProcessStepListFilter(input);
        }

        [HttpPost]
        public Task<ResultDto> CreateProcessStep([FromBody] CreateProcessStepDto input)
        {
            return _processStepAppService.CreateProcessStep(input);
        }

        [HttpPut]
        public Task<ResultDto> UpdateProcessStep([FromBody] UpdateProcessStepDto input)
        {
            return _processStepAppService.UpdateProcessStep(input);
        }

        [HttpDelete]
        public Task<ResultDto> DeleteProcessStepById(int id)
        {
            return _processStepAppService.DeleteProcessStepById(id);
        }

        [HttpPatch]
        public Task<ResultDto> ApproveProcessStep(int id)
        {
            return _processStepAppService.ApproveProcessStep(id);
        }
    }
}