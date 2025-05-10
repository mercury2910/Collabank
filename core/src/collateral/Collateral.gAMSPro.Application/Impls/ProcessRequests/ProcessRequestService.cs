using Abp.Application.Services.Dto;
using System.Threading.Tasks;
using Collateral.gAMSPro.Consts;
using System.Linq;
using Collateral.gAMSPro.ProcessRequests.Dto;
using Collateral.gAMSPro.Actions;
using Collateral.gAMSPro.ProcessSteps;
using System.Collections.Generic;
using Collateral.gAMSPro.ProcessHistory;
using Collateral.gAMSPro.ProcessHistory.Dto;
using Collateral.gAMSPro.Cache;
using System.Text.Json;
using System;

namespace Collateral.gAMSPro.ProcessRequests
{
    public class ProcessRequestService : gAMSProCollateralAppServiceBase, IProcessRequestService
    {
        private readonly IActionService _actionService;
        private readonly IProcessStepService _processStepService;
        private readonly IProcessHistoryService _processHistoryService;
        private readonly ICacheService _cacheService;

        public ProcessRequestService(
            IActionService actionService,
            IProcessStepService processStepService,
            IProcessHistoryService processHistoryService,
            ICacheService cacheService
        )
        {
            _actionService = actionService;
            _processStepService = processStepService;
            _processHistoryService = processHistoryService;
            _cacheService = cacheService;
        }
        public async Task<List<NumberOfRequestDto>> GetProcessRequestNumber(string username, string access)
        {
            var parameters = new
            {
                Username = username,
                Access = access
            };
            string jsonString = JsonSerializer.Serialize(parameters);

            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetProcessRequestNumberKey(jsonString);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<List<NumberOfRequestDto>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                result = await storeProcedureProvider.GetDataFromStoredProcedure<NumberOfRequestDto>(collateralStoreProcedureConsts.TSDB_PROCESS_REQUEST_Nums, parameters);

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<GetProcessRequestDto> GetProcessRequestById(int id, string role)
        {
            var parameters = new
            {
                Id = id,
                Role = role
            };
            string jsonString = JsonSerializer.Serialize(parameters);

            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetProcessRequestByIdKey(jsonString);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<GetProcessRequestDto>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var request = (await storeProcedureProvider
                    .GetDataFromStoredProcedure<ProcessRequestDto>(collateralStoreProcedureConsts.TSDB_PROCESS_REQUEST_ById, new
                    {
                        Id = id
                    })).FirstOrDefault();

                var progress = await _processStepService.GetProcessStepByProcessId(id);
                var actions = await _actionService.GetActionByProcessId(id, role);

                // Action can not be given if it's not time to execute
                if (request.ExecTime > DateTime.Now)
                {
                    actions = null;
                }

                result = new GetProcessRequestDto(request, progress, actions);

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }
            else if (result.Request.ExecTime > DateTime.Now && !result.Actions.Any())
            {
                var actions = await _actionService.GetActionByProcessId(id, role);
                result.Actions = actions;
                await _cacheService.RemoveByPrefixAsync(CacheKeysConst.PROCESS_REQUEST);
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public Task<List<GetProcessRequestHistoryDto>> GetHistoryByProcessId(int processId)
        {
            return _processHistoryService.GetHistoryByProcessId(processId);
        }

        public async Task<PagedResultDto<ProcessRequestListDto>> GetProcessRequestListFilter(GetProcessRequestListFilterDto getProcessRequestFilter)
        {
            string filter = JsonSerializer.Serialize(getProcessRequestFilter);

            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetProcessRequestListFilterKey(filter);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<PagedResultDto<ProcessRequestListDto>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var request = await storeProcedureProvider.GetDataFromStoredProcedure<ProcessRequestListDto>(collateralStoreProcedureConsts.TSDB_PROCESS_REQUEST_Search, getProcessRequestFilter);

                // Not display period in specific Status Rack
                foreach (var item in request)
                {
                    if (item.StatusRack == StatusRackConsts.REJECT || item.StatusRack == StatusRackConsts.PROCESSED)
                    {
                        item.DisplayPeriod = false;
                    }
                }

                result = new PagedResultDto<ProcessRequestListDto>
                {
                    TotalCount = request.Any() ? request.First().TotalCount : 0,
                    Items = request
                };

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }
    }
}