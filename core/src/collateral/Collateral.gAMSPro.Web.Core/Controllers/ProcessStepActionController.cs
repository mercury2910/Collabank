using Abp.Application.Services.Dto;
using Collateral.gAMSPro.ProcessStepActions;
using Collateral.gAMSPro.ProcessStepActions.Dto;
using Collateral.gAMSPro.Utils;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]

    public class ProcessStepActionController : CollateralControllerBase
    {
        private readonly IProcessStepActionAppService _processStepActionAppService;
        public ProcessStepActionController(IProcessStepActionAppService processStepActionAppService)
        {
            _processStepActionAppService = processStepActionAppService;
        }

        [HttpGet]
        public Task<PagedResultDto<GetProcessStepActionDto>> GetProcessStepActionListFilter(ProcessStepActionFilterDto input)
        {
            return _processStepActionAppService.GetProcessStepActionListFilter(input);
        }

        [HttpPost]
        public Task<ResultDto> CreateProcessStepActions([FromBody] List<CreateProcessStepActionDto> inputs)
        {
            return _processStepActionAppService.CreateProcessStepActions(inputs);
        }

        [HttpPost]
        public Task<ResultDto> UpdateProcessStepActions([FromBody] List<UpdateProcessStepActionDto> inputs)
        {
            return _processStepActionAppService.UpdateProcessStepActions(inputs);
        }

        [HttpDelete]
        public Task<ResultDto> DeleteProcessStepActionsByIds([FromBody] List<int> ids)
        {
            return _processStepActionAppService.DeleteProcessStepActionsByIds(ids);
        }
    }
}