using Abp.Application.Services.Dto;
using Abp.Authorization;
using Collateral.gAMSPro.RequestTypes.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Core.Authorization;
using Collateral.gAMSPro.Utils;

namespace Collateral.gAMSPro.RequestTypes
{
    [AbpAuthorize]
    public class RequestTypeAppService : gAMSProCollateralAppServiceBase, IRequestTypeAppService
    {
        private readonly IRequestTypeService _requestTypeService;

        public RequestTypeAppService(IRequestTypeService requestTypeService)
        {
            _requestTypeService = requestTypeService;
        }

        #region Public Method

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.RequestType, gAMSProCorePermissions.Action.View)]
        public Task<RequestTypeEntity> GetRequestTypeById(int id)
        {
            return _requestTypeService.GetRequestTypeById(id);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.RequestType, gAMSProCorePermissions.Action.View)]
        public Task<List<string>> GetRequestTypeNameList()
        {
            return _requestTypeService.GetRequestTypeNameList();
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.RequestType, gAMSProCorePermissions.Action.Search)]
        public Task<PagedResultDto<RequestTypeEntity>> GetRequestTypeListFilter(RequestTypeFilterDto requestTypeFilter)
        {
            return _requestTypeService.GetRequestTypeListFilter(requestTypeFilter);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.RequestType, gAMSProCorePermissions.Action.Create)]
        public Task<ResultDto> CreateRequestType(CreateRequestTypeDto input)
        {
            return _requestTypeService.CreateRequestType(input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.RequestType, gAMSProCorePermissions.Action.Update)]
        public Task<ResultDto> UpdateRequestType(UpdateRequestTypeDto input)
        {
            return _requestTypeService.UpdateRequestType(input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.RequestType, gAMSProCorePermissions.Action.Delete)]
        public Task<ResultDto> DeleteRequestTypeById(int id)
        {
            return _requestTypeService.DeleteRequestTypeById(id);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.RequestType, gAMSProCorePermissions.Action.Approve)]
        public Task<ResultDto> ApproveRequestType(int id)
        {
            return _requestTypeService.ApproveRequestType(id);
        }

        #endregion
    }
}
