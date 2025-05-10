using Abp.Authorization;
using System.Threading.Tasks;
using Collateral.gAMSPro.ActionRoles.Dto;
using Collateral.gAMSPro.Utils;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Core.Authorization;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Actions.Dto;

namespace Collateral.gAMSPro.ActionRoles
{
    [AbpAuthorize]
    public class ActionRoleAppService : gAMSProCollateralAppServiceBase, IActionRoleAppService
    {
        private readonly IActionRoleService _actionRoleService;

        public ActionRoleAppService(IActionRoleService actionRoleService)
        {
            _actionRoleService = actionRoleService;
        }

        #region Public Method

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Action, gAMSProCorePermissions.Action.Search)]
        public Task<PagedResultDto<GetActionRoleDto>> GetActionRoleListFilter(ActionRoleFilterDto actionRoleFilter)
        {
            return _actionRoleService.GetActionRoleListFilter(actionRoleFilter);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Action, gAMSProCorePermissions.Action.Create)]
        public Task<ResultDto> CreateActionRoles(List<CreateActionRoleDto> inputs)
        {
            return _actionRoleService.CreateActionRoles(inputs);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Action, gAMSProCorePermissions.Action.Update)]
        public Task<ResultDto> UpdateActionRoles(List<UpdateActionRoleDto> inputs)
        {
            return _actionRoleService.UpdateActionRoles(inputs);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Action, gAMSProCorePermissions.Action.Delete)]
        public Task<ResultDto> DeleteActionRoleByIds(List<int> ids)
        {
            return _actionRoleService.DeleteActionRoleByIds(ids);
        }

        #endregion
    }


}
