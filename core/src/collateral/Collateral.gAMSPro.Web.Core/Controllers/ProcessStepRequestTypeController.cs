using Abp.Application.Services.Dto;
using Collateral.gAMSPro.ProcessStepRequestTypes;
using Collateral.gAMSPro.ProcessStepRequestTypes.Dto;
using Collateral.gAMSPro.Utils;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]

    public class ProcessStepRequestTypeController : CollateralControllerBase
    {
        private readonly IProcessStepRequestTypeAppService _processStepRequestTypeAppService;
        public ProcessStepRequestTypeController(IProcessStepRequestTypeAppService processStepRequestTypeAppService)
        {
            _processStepRequestTypeAppService = processStepRequestTypeAppService;
        }

        [HttpGet]
        public Task<ProcessStepRequestTypeEntity> GetProcessStepRequestTypeById(int id)
        {
            return _processStepRequestTypeAppService.GetProcessStepRequestTypeById(id);
        }

        [HttpGet]
        public Task<PagedResultDto<GetProcessStepRequestTypeDto>> GetProcessStepRequestTypeListFilter(ProcessStepRequestTypeFilterDto input)
        {
            return _processStepRequestTypeAppService.GetProcessStepRequestTypeListFilter(input);
        }

        [HttpPost]
        public Task<ResultDto> CreateProcessStepRequestTypes([FromBody] List<CreateProcessStepRequestTypeDto> inputs)
        {
            return _processStepRequestTypeAppService.CreateProcessStepRequestTypes(inputs);
        }

        [HttpPost]
        public Task<ResultDto> UpdateProcessStepRequestTypes([FromBody] List<UpdateProcessStepRequestTypeDto> inputs)
        {
            return _processStepRequestTypeAppService.UpdateProcessStepRequestTypes(inputs);
        }

        [HttpDelete]
        public Task<ResultDto> DeleteProcessStepRequestTypesByIds([FromBody] List<int> ids)
        {
            return _processStepRequestTypeAppService.DeleteProcessStepRequestTypesByIds(ids);
        }
    }
}