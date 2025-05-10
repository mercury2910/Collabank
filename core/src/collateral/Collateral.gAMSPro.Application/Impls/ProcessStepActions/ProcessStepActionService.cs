using Abp.Domain.Repositories;
using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.ProcessStepActions.Dto;
using Collateral.gAMSPro.Models;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.Utils;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Cache;
using System.Web.WebPages;
using Serilog;
using Collateral.gAMSPro.Exceptions;

namespace Collateral.gAMSPro.ProcessStepActions
{
    public class ProcessStepActionService : gAMSProCollateralAppServiceBase, IProcessStepActionService
    {
        private IRepository<TSDB_PROCESS_STEP_ACTION, int> _processStepActionRepository;
        private readonly ICacheService _cacheService;

        public ProcessStepActionService(
            IRepository<TSDB_PROCESS_STEP_ACTION, int> processStepActionRepository,
            ICacheService cacheService
        )
        {
            _processStepActionRepository = processStepActionRepository;
            _cacheService = cacheService;
        }

        #region Public Method

        public async Task<List<ProcessStepActionEntity>> GetProcessStepActionByStepId(int stepId)
        {
            var parameters = new { StepId = stepId };

            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetProcessStepActionByStepIdKey(stepId);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<List<ProcessStepActionEntity>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                result = await storeProcedureProvider
                    .GetDataFromStoredProcedure<ProcessStepActionEntity>(collateralStoreProcedureConsts.TSDB_PROCESS_STEP_ACTION_ByStepId, parameters);

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<bool> IsActionInProcessStep(int? actionId, int? processStepId)
        {
            if(actionId == null || processStepId == null)
            {
                return false;
            }
            var parameters = new { 
                ActionId = actionId,
                StepId = processStepId
            };
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_PROCESS_STEP_ACTION_ValidateByActionId, parameters)).FirstOrDefault();

            if(result.Result != "0")
            {
                return false;
            }

            return true;
        }

        public async Task<PagedResultDto<GetProcessStepActionDto>> GetProcessStepActionListFilter(ProcessStepActionFilterDto processStepActionFilter)
        {
            // Serialize the filter and log it
            string filter = JsonSerializer.Serialize(processStepActionFilter);
            Logger.Debug(filter);

            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetProcessStepActionListFilterKey(filter);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<PagedResultDto<GetProcessStepActionDto>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var processStepActions = await storeProcedureProvider
                    .GetDataFromStoredProcedure<GetProcessStepActionDto>(collateralStoreProcedureConsts.TSDB_PROCESS_STEP_ACTION_Search, processStepActionFilter);

                result = new PagedResultDto<GetProcessStepActionDto>
                {
                    TotalCount = processStepActions.Any() ? processStepActions.First().TotalCount : 0,
                    Items = processStepActions
                };

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<ResultDto> CreateProcessStepActions(List<CreateProcessStepActionDto> inputs)
        {
            // Serialize the filter and log it
            string mappedProcessStepActions = JsonSerializer.Serialize(inputs);
            var processStepActionListJson = new JsonDto()
            {
                Json = mappedProcessStepActions,
            };

            // Get the data from the stored procedure
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_PROCESS_STEP_ACTION_Ins, processStepActionListJson)).FirstOrDefault();

            if (result.Ids.IsEmpty())
            {
                Log.Error(result.ErrorDesc);
                return Result.Failure(ProcessStepActionErrors.InsertFailure);
            }

            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.PROCESS_STEP);

            return result;
        }


        public async Task<ResultDto> UpdateProcessStepActions(List<UpdateProcessStepActionDto> inputs)
        {
            // Serialize the filter and log it
            string mappedProcessStepActions = JsonSerializer.Serialize(inputs);
            var processStepActionListJson = new JsonDto()
            {
                Json = mappedProcessStepActions,
            };

            // Get the data from the stored procedure
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_PROCESS_STEP_ACTION_Upd, processStepActionListJson)).FirstOrDefault();

            if (result.Result != "0")
            {
                Log.Error(result.ErrorDesc);
                return Result.Failure(ProcessStepActionErrors.UpdateFailure);
            }

            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.PROCESS_STEP);
            return result;
        }

        public async Task<ResultDto> DeleteProcessStepActionsByIds(List<int> ids)
        {
            // Serialize the filter and log it
            string deleteProcessStepActions = JsonSerializer.Serialize(ids);
            var deleteProcessStepActionsListJson = new JsonDto()
            {
                Json = deleteProcessStepActions,
            };

            // Get the data from the stored procedure
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_PROCESS_STEP_ACTION_Del, deleteProcessStepActionsListJson)).FirstOrDefault();

            if (result.Result != "0")
            {
                Log.Error(result.ErrorDesc);
                return Result.Failure(ProcessStepActionErrors.DeleteFailure);
            }

            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.PROCESS_STEP);

            return result;
        }

        #endregion
    }
}