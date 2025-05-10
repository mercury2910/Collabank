using Abp.Application.Services.Dto;
using Collateral.gAMSPro.ActionRoles;
using Collateral.gAMSPro.ActionRoles.Dto;
using Collateral.gAMSPro.Actions.Dto;
using Collateral.gAMSPro.Utils;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]

    public class ActionRoleController : CollateralControllerBase
    {
        private readonly IActionRoleAppService _actionRoleAppService;
        public ActionRoleController(IActionRoleAppService actionRoleAppService)
        {
            _actionRoleAppService = actionRoleAppService;
        }

        [HttpGet]
        public Task<PagedResultDto<GetActionRoleDto>> GetActionRoleListFilter(ActionRoleFilterDto input)
        {
            return _actionRoleAppService.GetActionRoleListFilter(input);
        }

        [HttpPost]
        public Task<ResultDto> CreateActionRoles([FromBody] List<CreateActionRoleDto> inputs)
        {
            return _actionRoleAppService.CreateActionRoles(inputs);
        }

        [HttpPost]
        public Task<ResultDto> UpdateActionRoles([FromBody] List<UpdateActionRoleDto> inputs)
        {
            return _actionRoleAppService.UpdateActionRoles(inputs);
        }

        [HttpDelete]
        public Task<ResultDto> DeleteActionRoleByIds([FromBody] List<int> ids)
        {
            return _actionRoleAppService.DeleteActionRoleByIds(ids);
        }
    }
}