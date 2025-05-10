using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Collateral.gAMSPro.Reasons;
using Collateral.gAMSPro.Reasons.Dto;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;

namespace Collateral.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]

    public class ReasonController : CollateralControllerBase
    {
        private readonly IReasonAppService _reasonAppService;
        public ReasonController(IReasonAppService reasonAppService)
        {
            _reasonAppService = reasonAppService;
        }

        [HttpGet]
        public Task<ReasonDto> GetReasonById(int id)
        {
            return _reasonAppService.GetReasonById(id);
        }

        [HttpGet]
        public Task<List<GetReasonDto>> GetReasonByActionId(int actionId)
        {
            return _reasonAppService.GetReasonByActionId(actionId);
        }

        [HttpGet]
        public Task<PagedResultDto<ReasonDto>> GetReasonListFilter(ReasonListFilterDto input)
        {
            return _reasonAppService.GetReasonListFilter(input);
        }

        [HttpPost]
        public Task<ResultDto> CreateReason([FromBody] CreateReasonDto input)
        {
            return _reasonAppService.CreateReason(input);
        }

        [HttpPut]
        public Task<ResultDto> UpdateReason([FromBody] UpdateReasonDto input)
        {
            return _reasonAppService.UpdateReason(input);
        }

        [HttpDelete]
        public Task<ResultDto> DeleteReasonById(int id)
        {
            return _reasonAppService.DeleteReasonById(id);
        }

        [HttpPatch]
        public Task<ResultDto> ApproveReason(int id)
        {
            return _reasonAppService.ApproveReason(id);
        }
    }
}
