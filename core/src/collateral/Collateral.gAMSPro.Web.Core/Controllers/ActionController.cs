using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Utils;
using Collateral.gAMSPro.Actions.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Collateral.gAMSPro.Actions;
using System.Collections.Generic;

namespace Collateral.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]

    public class ActionController : CollateralControllerBase
    {
        private readonly IActionAppService _actionAppService;
        public ActionController(IActionAppService actionAppService)
        {
            _actionAppService = actionAppService;
        }

        [HttpGet]
        public Task<ActionEntity> GetActionById(int id)
        {
            return _actionAppService.GetActionById(id);
        }

        [HttpGet]
        public Task<List<GetActionDto>> GetActionByProcessId(int processId)
        {
            return _actionAppService.GetActionByProcessId(processId);
        }

        [HttpGet]
        public Task<PagedResultDto<ActionEntity>> GetActionListFilter(ActionFilterDto input)
        {
            return _actionAppService.GetActionListFilter(input);
        }

        [HttpPost]
        public Task<ResultDto> CreateAction([FromBody] CreateActionDto input)
        {
            return _actionAppService.CreateAction(input);
        }

        [HttpPut]
        public Task<ResultDto> UpdateAction([FromBody] UpdateActionDto input)
        {
            return _actionAppService.UpdateAction(input);
        }

        [HttpDelete]
        public Task<ResultDto> DeleteActionById(int id)
        {
            return _actionAppService.DeleteActionById(id);
        }

        [HttpPatch]
        public Task<ResultDto> ApproveAction(int id)
        {
            return _actionAppService.ApproveAction(id);
        }
    }
}