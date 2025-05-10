using Abp.Authorization;
using System.Threading.Tasks;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Core.Authorization;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.ProcessRequests.Dto;
using System.Collections.Generic;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.Rules;
using Collateral.gAMSPro.Utils;
using Collateral.gAMSPro.ProcessHistory.Dto;
using Collateral.gAMSPro.Requests.Dto;

namespace Collateral.gAMSPro.ProcessRequests
{
    [AbpAuthorize]
    public class ProcessRequestAppService : gAMSProCollateralAppServiceBase, IProcessRequestAppService
    {
        private readonly IProcessRequestService _processRequestService;
        private readonly IRuleAppService _ruleAppService;

        public ProcessRequestAppService(
            IProcessRequestService processRequestService,
            IRuleAppService ruleAppService
        )
        {
            _processRequestService = processRequestService;
            _ruleAppService = ruleAppService;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.View)]
        public Task<List<NumberOfRequestDto>> GetProcessRequestNumber()
        {
            var user = GetCurrentUser();
            var role = user.RoleName;
            var username = user.UserName;
            string access;

            switch (role)
            {
                case RoleConsts.ADMIN:
                    access = AccessConsts.ALL;
                    break;

                case RoleConsts.UNITHEAD:
                case RoleConsts.MANAGER:
                case RoleConsts.COORDINATOR:
                    access = AccessConsts.CURRENT_CLUSTER;
                    break;

                case RoleConsts.ITINERANT:
                    access = AccessConsts.INDIVIDUAL;
                    break;

                default:
                    access = AccessConsts.INDIVIDUAL;
                    break;
            };

            return _processRequestService.GetProcessRequestNumber(username, access);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.View)]
        public Task<GetProcessRequestDto> GetProcessRequestById(int id)
        {
            var user = GetCurrentUser();
            var role = user.RoleName;
            return _processRequestService.GetProcessRequestById(id, role);
        }

        
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.View)]
        public Task<List<GetProcessRequestHistoryDto>> GetHistoryByProcessId(int processId)
        {
            return _processRequestService.GetHistoryByProcessId(processId);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.Search)]
        public Task<PagedResultDto<ProcessRequestListDto>> GetProcessRequestListFilter(ProcessRequestFilterDto processRequestFilter)
        {
            var user = GetCurrentUser();
            var role = user.RoleName;
            var username = user.UserName;

            var filter = ObjectMapper.Map<GetProcessRequestListFilterDto>(processRequestFilter);

            string access;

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
            
            return _processRequestService.GetProcessRequestListFilter(filter);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.PerformAction)]
        public Task<ResultDto> HandleRequest(HandleProcessDto input)
        {
            return _ruleAppService.ApplyRules(input);
        }
    }
}