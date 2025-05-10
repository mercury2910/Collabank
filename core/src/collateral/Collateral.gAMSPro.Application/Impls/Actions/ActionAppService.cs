using Abp.Application.Services.Dto;
using Abp.Authorization;
using Collateral.gAMSPro.Actions.Dto;
using System.Threading.Tasks;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Core.Authorization;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;

namespace Collateral.gAMSPro.Actions
{
    [AbpAuthorize]
    public class ActionAppService : gAMSProCollateralAppServiceBase, IActionAppService
    {
        private readonly IActionService _actionService;

        public ActionAppService(IActionService actionService)
        {
            _actionService = actionService;
        }

        #region Public Method

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Action, gAMSProCorePermissions.Action.View)]
        public Task<ActionEntity> GetActionById(int id)
        {
            return _actionService.GetActionById(id);
        }

        public Task<List<GetActionDto>> GetActionByProcessId(int processId)
        {
            var user = GetCurrentUser();
            var role = user.RoleName;
            return _actionService.GetActionByProcessId(processId, role);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Action, gAMSProCorePermissions.Action.Search)]
        public Task<PagedResultDto<ActionEntity>> GetActionListFilter(ActionFilterDto actionFilter)
        {
            return _actionService.GetActionListFilter(actionFilter);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Action, gAMSProCorePermissions.Action.Create)]
        public Task<ResultDto> CreateAction(CreateActionDto input)
        {
            return _actionService.CreateAction(input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Action, gAMSProCorePermissions.Action.Update)]
        public Task<ResultDto> UpdateAction(UpdateActionDto input)
        {
            return _actionService.UpdateAction(input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Action, gAMSProCorePermissions.Action.Delete)]
        public Task<ResultDto> DeleteActionById(int id)
        {
            return _actionService.DeleteActionById(id);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Action, gAMSProCorePermissions.Action.Approve)]
        public Task<ResultDto> ApproveAction(int id)
        {
            return _actionService.ApproveAction(id);
        }

        #endregion
    }
}
