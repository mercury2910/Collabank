using Abp.Authorization;
using System.Threading.Tasks;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Core.Authorization;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Rules;

namespace Collateral.gAMSPro.Process
{
    [AbpAuthorize]
    public class ProcessAppService : gAMSProCollateralAppServiceBase, IProcessAppService
    {
        private readonly IProcessService _processService;
        private readonly IDistributeProcessService _distributeProcessService;
        private readonly IRuleAppService _ruleAppService;

        public ProcessAppService(
            IProcessService processService,
            IDistributeProcessService distributeProcessService,
            IRuleAppService ruleAppService
        )
        {
            _processService = processService;
            _distributeProcessService = distributeProcessService;
            _ruleAppService = ruleAppService;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.Create)]
        public Task<ResultDto> CreateProcesses(List<CreateProcessDto> inputs)
        {
            return _processService.CreateProcesses(inputs);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.Search)]
        public Task<PagedResultDto<GetProcessDto>> GetProcessListFilter(ProcessListFilterDto processFilter)
        {
            return _processService.GetProcessListFilter(processFilter);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.Update)]
        public Task<ResultDto> UpdateProcess(List<UpdateProcessDto> inputs)
        {
            return _processService.UpdateProcess(inputs);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.Delete)]
        public Task<ResultDto> DeleteProcessByIds(List<int> ids)
        {
            return _processService.DeleteProcessByIds(ids);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.PerformAction)]
        public Task<ResultDto> HandleProcess(HandleProcessDto input)
        {
            input.Isprivileged = true;
            return _ruleAppService.ApplyRules(input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.Create)]
        public Task<ResultDto> DistributeProcesses(List<int> processIds)
        {
            return _distributeProcessService.DistributeProcess(processIds);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.Delete)]
        public Task<ResultDto> CancelDistributeProcesses(List<int> processIds)
        {
            return _distributeProcessService.CancelDistributeProcess(processIds);
        }
    }
}