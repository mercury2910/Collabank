using Abp.Authorization;
using Collateral.gAMSPro.Requests.Dto;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Core.Authorization;
using System.Threading.Tasks;
using Collateral.gAMSPro.Utils;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.ProcessHistory.Dto;
using System.Collections.Generic;
using Collateral.gAMSPro.Consts;

namespace Collateral.gAMSPro.Requests
{
    [AbpAuthorize]
    public class RequestAppService : gAMSProCollateralAppServiceBase, IRequestAppService
    {
        private readonly IRequestService _requestService;

        public RequestAppService(IRequestService requestService) 
        {
            _requestService = requestService;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.View)]
        public Task<GetRequestDto> GetRequestById(int id)
        {
            return _requestService.GetRequestById(id);  
        }

        public Task<List<GetRequestInfoDto>> GetRequestByReqCode(string reqCode)
        {
            return _requestService.GetRequestByReqCode(reqCode);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.Search)]
        public Task<PagedResultDto<GetRequestDto>> GetRequestListFilter(RequestFilterDto input)
        {
            var user = GetCurrentUser();
            var role = user.RoleName;
            var username = user.UserName;
            string access;

            var filter = ObjectMapper.Map<GetRequestListFilterDto>(input);

            switch (role)
            {
                case RoleConsts.ADMIN:
                    access = AccessConsts.ALL;
                    break;

                case RoleConsts.UNITHEAD:
                case RoleConsts.MANAGER:
                    access = AccessConsts.CURRENT_CLUSTER;
                    break;

                case RoleConsts.COORDINATOR:
                case RoleConsts.ITINERANT:
                    access = AccessConsts.INDIVIDUAL;
                    break;

                default:
                    access = AccessConsts.INDIVIDUAL;
                    break;
            };

            filter.Username = username;
            filter.Access = access;

            return _requestService.GetRequestListFilter(filter);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.Create)]
        public async Task<ResultDto> CreateRequest(CreateRequestDto input)
        {
            return await _requestService.CreateRequest(input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.Approve)]
        public async Task<ResultDto> ApproveRequest(int id)
        {
            return await _requestService.ApproveRequest(id);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.View)]
        public async Task<PagedResultDto<GetProcessHistoryDto>> GetRequestHistory(ProcessHistoryFilterDto input)
        {
            return await _requestService.GetRequestHistory(input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.Update)]
        public async Task<ResultDto> UpdateRequest(UpdateRequestDto input)
        {
            return await _requestService.UpdateRequest(input);
        }
    }
}
