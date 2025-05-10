using Abp.Application.Services.Dto;
using Abp.Authorization;
using System.Collections.Generic;
using System.Threading.Tasks;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Core.Authorization;
using Collateral.gAMSPro.Status.Dto;
using Collateral.gAMSPro.Utils;

namespace Collateral.gAMSPro.Status
{
    [AbpAuthorize]
    public class StatusAppService : gAMSProCollateralAppServiceBase, IStatusAppService
    {
        private IStatusService _statusService;

        public StatusAppService(IStatusService statusService)
        {
            _statusService = statusService;
        }

        #region Public Method

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Status, gAMSProCorePermissions.Action.View)]
        public Task<StatusEntity> GetStatusById(int id)
        {
            return _statusService.GetStatusById(id);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Status, gAMSProCorePermissions.Action.View)]
        public Task<List<string>> GetStatusNameList()
        {
            return _statusService.GetStatusNameList();    
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Status, gAMSProCorePermissions.Action.Search)]
        public Task<PagedResultDto<StatusEntity>> GetStatusListFilter(StatusListFilterDto statusFilter)
        {
            return _statusService.GetStatusListFilter(statusFilter);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Status, gAMSProCorePermissions.Action.Create)]
        public Task<ResultDto> CreateStatus(CreateStatusDto input)
        {
            return _statusService.CreateStatus(input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Status, gAMSProCorePermissions.Action.Update)]
        public Task<ResultDto> UpdateStatus(UpdateStatusDto input)
        {
            return _statusService.UpdateStatus(input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Status, gAMSProCorePermissions.Action.Delete)]
        public Task<ResultDto> DeleteStatusById(int id)
        {
            return _statusService.DeleteStatusById(id);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Status, gAMSProCorePermissions.Action.Approve)]
        public Task<ResultDto> ApproveStatus(int id)
        {
            return _statusService.ApproveStatus(id);
        }

        #endregion
    }
}
