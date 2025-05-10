using Abp.Domain.Repositories;
using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.ActionRoles.Dto;
using Collateral.gAMSPro.Models;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.Utils;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Cache;
using Serilog;
using Microsoft.EntityFrameworkCore;
using EntityFramework.Exceptions.Common;
using System.Web.WebPages;
using Collateral.gAMSPro.Exceptions;
using System;

namespace Collateral.gAMSPro.ActionRoles
{
    public class ActionRoleService : gAMSProCollateralAppServiceBase, IActionRoleService
    {
        private readonly IRepository<TSDB_ACTION_ROLE, int> _actionRoleRepository;
        private readonly ICacheService _cacheService;

        public ActionRoleService(
            IRepository<TSDB_ACTION_ROLE, int> actionRoleRepository,
            ICacheService cacheService
        )
        {
            _actionRoleRepository = actionRoleRepository;
            _cacheService = cacheService;
        }

        #region Public Method

        public async Task<PagedResultDto<GetActionRoleDto>> GetActionRoleListFilter(ActionRoleFilterDto actionRoleFilter)
        {
            Log.Debug("Fetched Action Roles by filter {@ActionRoleFilter}", actionRoleFilter);

            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetActionRoleListFilterKey(JsonSerializer.Serialize(actionRoleFilter));
            
            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<PagedResultDto<GetActionRoleDto>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                result = await FetchFromStoredProcedure(actionRoleFilter, cacheKey);
            }

            return result;
        }

        public async Task<ResultDto> CreateActionRoles(List<CreateActionRoleDto> inputs)
        {
            var result = await ExecuteCreateStoredProcedure(inputs);

            if (result.Ids.IsEmpty())
            {
                return Result.Failure(ActionRoleErrors.InsertFailure);
            }

            // After creating the action, remove the related cache
            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.ACTION_ROLE);

            return result;
        }

        public async Task<ResultDto> UpdateActionRoles(List<UpdateActionRoleDto> inputs)
        {
            var result = await ExecuteUpdateStoredProcedure(inputs);

            if (result.Id.IsEmpty())
            {
                return Result.Failure(ActionRoleErrors.UpdateFailure);
            }

            // After updating the action, remove the related cache
            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.ACTION_ROLE);

            return result;
        }

        public async Task<ResultDto> DeleteActionRoleByIds(List<int> ids)
        {
            var result = await ExecuteDeleteStoredProcedure(ids);

            if (result.Result != "0")
            {
                return Result.Failure(ActionRoleErrors.DeleteFailure);
            }

            // After deleting the action, remove the related cache
            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.ACTION_ROLE);

            return Result.Success();
        }
        #endregion

        #region Private Method
        private async Task<PagedResultDto<GetActionRoleDto>> FetchFromStoredProcedure(ActionRoleFilterDto actionRoleFilter, string cacheKey)
        {
            var actionRoles = await storeProcedureProvider.GetDataFromStoredProcedure<GetActionRoleDto>(collateralStoreProcedureConsts.TSDB_ACTION_ROLE_Search, actionRoleFilter);
            var result = new PagedResultDto<GetActionRoleDto>
            {
                TotalCount = actionRoles.Any() ? actionRoles.First().TotalCount : 0,
                Items = actionRoles
            };

            // Store the result in the cache
            await _cacheService.SetAsync(cacheKey, result);

            return result;
        }

        private async Task<ResultDto> ExecuteCreateStoredProcedure(List<CreateActionRoleDto> inputs)
        {
            try
            {
                var actionRoleListJson = new JsonDto() { Json = JsonSerializer.Serialize(inputs) };

                var result = (await storeProcedureProvider
                    .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_ACTION_ROLE_Ins, actionRoleListJson)).FirstOrDefault();

                return result;
            }
            catch (CannotInsertNullException ex)
            {
                Log.Error("An error occurred while creating Action Roles: {Message}", ex.Message);
                return Result.Failure(ActionRoleErrors.InsertFailure);
            }
            catch (DbUpdateException ex)
            {
                Log.Error("An error occurred while creating Action Roles: {Message}", ex.Message);
                return Result.Failure(ActionRoleErrors.InsertFailure);
            }
        }

        private async Task<ResultDto> ExecuteUpdateStoredProcedure(List<UpdateActionRoleDto> inputs)
        {
            try
            {
                var actionRoleListJson = new JsonDto() { Json = JsonSerializer.Serialize(inputs) };

                var result = (await storeProcedureProvider
                    .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_ACTION_ROLE_Upd, actionRoleListJson)).FirstOrDefault();

                return result;
            }
            catch (ReferenceConstraintException ex)
            {
                Log.Error("An error occurred while updating action roles: {Message}", ex.Message);
                return Result.Failure(ActionRoleErrors.UpdateFailure);
            }
            catch (DbUpdateException ex)
            {
                Log.Error("An error occurred while updating action roles: {Message}", ex.Message);
                return Result.Failure(ActionRoleErrors.UpdateFailure);
            }
        }

        private async Task<ResultDto> ExecuteDeleteStoredProcedure(List<int> ids)
        {
            try
            {
                var deleteActionRolesListJson = new JsonDto()
                {
                    Json = JsonSerializer.Serialize(ids)
                };

                var result = (await storeProcedureProvider
                    .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_ACTION_ROLE_Del, deleteActionRolesListJson)).FirstOrDefault();

                return result;
            }
            catch (Exception ex)
            {
                Log.Error("An error occurred while deleting action roles: {Message}", ex.Message);
                return Result.Failure(ActionRoleErrors.DeleteFailure);
            }
        }
        #endregion
    }
}