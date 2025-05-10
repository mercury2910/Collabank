using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Collateral.gAMSPro.Actions.Dto;
using Collateral.gAMSPro.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.Linq.Dynamic.Core;
using GSOFTcore.gAMSPro.Consts;
using Collateral.gAMSPro.Utils;
using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.Process.Dto;
using System.Text.Json;
using Collateral.gAMSPro.Cache;
using Serilog;
using Microsoft.EntityFrameworkCore;
using Collateral.gAMSPro.Exceptions;
using EntityFramework.Exceptions.Common;
using System.Web.WebPages;

namespace Collateral.gAMSPro.Actions
{
    public class ActionService : gAMSProCollateralAppServiceBase, IActionService
    {
        private IRepository<TSDB_ACTION, int> _actionRepository;
        private readonly ICacheService _cacheService;

        public ActionService(
            IRepository<TSDB_ACTION, int> actionRepository,
            ICacheService cacheService
        )
        {
            _actionRepository = actionRepository;
            _cacheService = cacheService;
        }

        #region Public Method
        public async Task<ActionEntity> GetActionById(int id)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetActionEntityByIdKey(id);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<ActionEntity>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var action = await _actionRepository.GetAsync(id);

                result = ObjectMapper.Map<ActionEntity>(action);

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<List<GetActionDto>> GetActionByProcessId(int processId, string role)
        {
            var parameters = new
            {
                ProcessId = processId,
                Role = role
            };

            string jsonString = JsonSerializer.Serialize(parameters);

            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetActionByProcessIdKey(jsonString);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<List<GetActionDto>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                result = await storeProcedureProvider
                    .GetDataFromStoredProcedure<GetActionDto>(collateralStoreProcedureConsts.TSDB_ACTION_ByProcessId, parameters);

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<PagedResultDto<ActionEntity>> GetActionListFilter(ActionFilterDto actionFilter)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetActionEntityListFilterKey(JsonSerializer.Serialize(actionFilter));

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<PagedResultDto<ActionEntity>>(cacheKey);


            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var actions = await storeProcedureProvider.GetDataFromStoredProcedure<ActionEntity>(collateralStoreProcedureConsts.TSDB_ACTION_Search, actionFilter);
                result = new PagedResultDto<ActionEntity>
                {
                    TotalCount = actions.Any() ? actions.First().TotalCount : 0,
                    Items = actions
                };

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }
            
            return result;
        }

        public async Task<ResultDto> CreateAction(CreateActionDto input)
        {
            SetAuditForCreateDto(input);

            var result = await ExecuteCreateStoredProcedure(input);

            if (result.Id.IsEmpty())
            {
                return Result.Failure(ActionErrors.InsertFailure);
            }

            // After creating, remove the related cache
            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.ACTION);

            return result;
        }

        public async Task<ResultDto> UpdateAction(UpdateActionDto input)
        {
            var action = await _actionRepository.GetAsync(input.Id);

            ObjectMapper.Map(input, action);

            SetAuditForUpdate(action);
            await _actionRepository.UpdateAsync(action);

            // After updating, remove the related cache
            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.ACTION);

            return Result.Success(action.Id);
        }

        public async Task<ResultDto> DeleteActionById(int id)
        {
            var result = await ExecuteDeleteStoredProcedure(id);

            if (!result.ErrorDesc.IsEmpty())
            {
                return Result.Failure(ActionErrors.DeleteFailure);
            }

            // After deleting, remove the related cache
            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.ACTION);

            return Result.Success();
        }

        public async Task<ResultDto> ApproveAction(int id)
        {
            var action = await _actionRepository.GetAsync(id);

            if (action.AuthStatus != ApproveStatusConsts.Approve)
            {
                SetAuditForApprove(action);
                await _actionRepository.UpdateAsync(action);

                // After updating, remove the related cache
                await _cacheService.RemoveByPrefixAsync(CacheKeysConst.ACTION);
            }

            return Result.Success();
        }

        #endregion

        #region Private Method
        private async Task<ResultDto> ExecuteCreateStoredProcedure(CreateActionDto input)
        {
            try
            {
                var actionJson = new JsonDto()
                {
                    Json = JsonSerializer.Serialize(input)
                };

                var result = (await storeProcedureProvider
                    .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_ACTION_Ins, actionJson)).FirstOrDefault();

                return result;
            }
            catch (CannotInsertNullException ex)
            {
                Log.Error("An error occurred while creating action: {@ActionError}", ex);
                return Result.Failure(ActionErrors.InsertFailure);
            }
            catch (DbUpdateException ex)
            {
                Log.Error("An error occurred while creating action: {@ActionError}", ex);
                return Result.Failure(ActionErrors.InsertFailure);
            }
        }

        private async Task<ResultDto> ExecuteDeleteStoredProcedure(int actionId)
        {
            try
            {
                var result = (await storeProcedureProvider
                    .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_ACTION_Del, new
                    {
                        ActionId = actionId,
                    })).FirstOrDefault();

                return result;
            }
            catch (ReferenceConstraintException ex)
            {
                Log.Error("Error deleting action with Id: {@ActionId} - {@ActionError}", actionId, ex);
                return Result.Failure(ActionErrors.DeleteFailure);
            }
            catch (DbUpdateException ex)
            {
                Log.Error("Error deleting action with Id: {@ActionId} - {@ActionError}", actionId, ex);
                return Result.Failure(ActionErrors.DeleteFailure);
            }
        }
        #endregion
    }
}
