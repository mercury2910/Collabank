using Abp.Application.Services.Dto;
using Abp.Authorization;
using System.Threading.Tasks;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Core.Authorization;
using Collateral.gAMSPro.Reasons.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;

namespace Collateral.gAMSPro.Reasons
{
    [AbpAuthorize]
    public class ReasonAppService : gAMSProCollateralAppServiceBase, IReasonAppService
    {
        private IReasonService _reasonService;

        public ReasonAppService(IReasonService reasonService)
        {
            _reasonService = reasonService;
        }

        #region Public Method

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Reason, gAMSProCorePermissions.Action.View)]
        public Task<ReasonDto> GetReasonById(int id)
        {
            return _reasonService.GetReasonById(id);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Reason, gAMSProCorePermissions.Action.View)]
        public Task<List<GetReasonDto>> GetReasonByActionId(int actionId)
        {
            return _reasonService.GetReasonByActionId(actionId);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Reason, gAMSProCorePermissions.Action.Search)]
        public Task<PagedResultDto<ReasonDto>> GetReasonListFilter(ReasonListFilterDto reasonFilter)
        {
            return _reasonService.GetReasonListFilter(reasonFilter);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Reason, gAMSProCorePermissions.Action.Create)]
        public Task<ResultDto> CreateReason(CreateReasonDto input)
        {
            return _reasonService.CreateReason(input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Reason, gAMSProCorePermissions.Action.Update)]
        public Task<ResultDto> UpdateReason(UpdateReasonDto input)
        {
            return _reasonService.UpdateReason(input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Reason, gAMSProCorePermissions.Action.Delete)]
        public Task<ResultDto> DeleteReasonById(int id)
        {
            return _reasonService.DeleteReasonById(id);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Reason, gAMSProCorePermissions.Action.Approve)]
        public Task<ResultDto> ApproveReason(int id)
        {
            return _reasonService.ApproveReason(id);
        }

        #endregion
    }
}
