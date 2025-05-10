using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Collateral.gAMSPro.RequestTypes.Dto;
using Collateral.gAMSPro.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Domain.Entities;
using GSOFTcore.gAMSPro.Consts;
using Collateral.gAMSPro.Utils;
using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.Process.Dto;
using System.Text.Json;
using Collateral.gAMSPro.Exceptions;
using Collateral.gAMSPro.Cache;
using Serilog;
using System;
using EntityFramework.Exceptions.Common;
using System.Web.WebPages;

namespace Collateral.gAMSPro.RequestTypes
{
    [AbpAuthorize]
    public class RequestTypeService : gAMSProCollateralAppServiceBase, IRequestTypeService
    {
        private IRepository<TSDB_REQUESTTYPE, int> _requestTypeRepository;
        private readonly ICacheService _cacheService;

        public RequestTypeService(
            IRepository<TSDB_REQUESTTYPE, int> requestTypeRepository,
            ICacheService cacheService
        )
        {
            _requestTypeRepository = requestTypeRepository;
            _cacheService = cacheService;
        }

        #region Public Method

        public async Task<RequestTypeEntity> GetRequestTypeById(int id)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetRequestTypeEntityByIdKey(id);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<RequestTypeEntity>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var requestType = await _requestTypeRepository.GetAsync(id);

                result = ObjectMapper.Map<RequestTypeEntity>(requestType);

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<List<string>> GetRequestTypeNameList()
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetRequestTypeNameListKey();

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<List<string>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                result = await _requestTypeRepository
                    .GetAll()
                    .AsNoTracking()
                    .Where(r => r.RecordStatus == "1" && r.AuthStatus == "A")
                    .Select(r => r.ReqTypeName)
                    .ToListAsync();

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }
            return result;
        }

        public async Task<PagedResultDto<RequestTypeEntity>> GetRequestTypeListFilter(RequestTypeFilterDto requestTypeFilter)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetRequestTypeEntityListFilterKey(JsonSerializer.Serialize(requestTypeFilter));

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<PagedResultDto<RequestTypeEntity>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var requestTypes = await storeProcedureProvider.GetDataFromStoredProcedure<RequestTypeEntity>(collateralStoreProcedureConsts.TSDB_REQUESTTYPE_Search, requestTypeFilter);
                result = new PagedResultDto<RequestTypeEntity>
                {
                    TotalCount = requestTypes.Any() ? requestTypes.First().TotalCount : 0,
                    Items = requestTypes
                };

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<ResultDto> CreateRequestType(CreateRequestTypeDto input)
        {
            SetAuditForCreateDto(input);
            if (input.ProcessSteps.Count != input.ProcessSteps.Select(step => step.StepId).Distinct().Count())
            {
                return Result.Failure(RequestTypeErrors.InvalidSteps);
            }
            SetExecTime(input);

            Log.Debug("Create request type with input: {@CreateRequestTypeInput}", input);

            var result = await ExecuteCreateStoredProcedure(input);

            if (result.Id.IsEmpty())
            {
                return Result.Failure(RequestTypeErrors.InsertFailure);
            }

            // After creating, remove the related cache
            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.REQUEST_TYPE);

            return result;
        }

        public async Task<ResultDto> UpdateRequestType(UpdateRequestTypeDto input)
        {
            try
            {
                var requestType = await _requestTypeRepository.GetAsync(input.Id);

                if (requestType == null)
                {
                    Log.Error("No request type found with Id: {@RequestTypeId}", input.Id);
                    return Result.Failure(RequestTypeErrors.UpdateFailure);
                }

                ObjectMapper.Map(input, requestType);

                SetAuditForUpdate(requestType);
                await _requestTypeRepository.UpdateAsync(requestType);

                // After updating, remove the related cache
                await _cacheService.RemoveByPrefixAsync(CacheKeysConst.REQUEST_TYPE);

                return Result.Success(requestType.Id);
            }
            catch (EntityNotFoundException ex)
            {
                Log.Error(ex, "An error occurred while updating the requestType with Id: {@RequestTypeId}", input.Id);
                return Result.Failure(RequestTypeErrors.NotExist);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred while updating the requestType with Id: {@RequestTypeId}", input.Id);
                return Result.Failure(RequestTypeErrors.UpdateFailure);
            }
        }

        public async Task<ResultDto> DeleteRequestTypeById(int id)
        {
            try
            {
                var requestType = await _requestTypeRepository.GetAsync(id);

                SetAuditForDelete(requestType);

                if (requestType.RecordStatus != ApproveStatusConsts.Approve)
                {
                    await _requestTypeRepository.DeleteAsync(requestType);
                    await CurrentUnitOfWork.SaveChangesAsync();

                    // After delete, remove the related cache
                    await _cacheService.RemoveByPrefixAsync(CacheKeysConst.REQUEST_TYPE);
                }

                return Result.Success();
            }
            catch (EntityNotFoundException ex)
            {
                Log.Error(ex, "An error occurred while deleting the request type with Id: {@RequestTypeId}", id);
                return Result.Failure(RequestTypeErrors.NotExist);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "An error occurred while deleting the request type with Id: {@RequestTypeId}", id);
                return Result.Failure(RequestTypeErrors.DeleteFailure);
            }
        }

        public async Task<ResultDto> ApproveRequestType(int id)
        {
            try
            {
                var requestType = await _requestTypeRepository.GetAsync(id);

                if (requestType.AuthStatus != ApproveStatusConsts.Approve)
                {
                    SetAuditForApprove(requestType);
                    await _requestTypeRepository.UpdateAsync(requestType);

                    // After updating the requestType, remove the related cache
                    await _cacheService.RemoveByPrefixAsync(CacheKeysConst.REQUEST_TYPE);
                }

                return Result.Success();
            }
            catch (EntityNotFoundException ex)
            {
                Log.Error(ex, "An error occurred while deleting the request type with Id: {@RequestTypeId}", id);
                return Result.Failure(RequestTypeErrors.NotExist);
            }
            catch (DbUpdateException ex)
            {
                Log.Error(ex, "An error occurred while approving the request type with Id: {@RequestTypeId}", id);
                return Result.Failure(RequestTypeErrors.ApproveFailure);
            }
        }

        #endregion

        #region Private Method
        private void SetExecTime(CreateRequestTypeDto requestDto)
        {
            var totalTimeInProvince = 0;
            var totalTimeOutProvince = 0;
            var requiredCommitInProvince = true;
            var requiredCommitOutProvince = true;

            foreach (var step in requestDto.ProcessSteps)
            {
                if (step.TimeInProvince.HasValue)
                {
                    totalTimeInProvince += step.TimeInProvince.Value;
                }
                else
                {
                    requiredCommitInProvince = false;
                    if (!requiredCommitOutProvince) break;
                }

                if (step.TimeOutProvince.HasValue)
                {
                    totalTimeOutProvince += step.TimeOutProvince.Value;
                }
                else
                {
                    requiredCommitOutProvince = false;
                    if (!requiredCommitInProvince) break;
                }
            }

            requestDto.TotalTimeInProvince = totalTimeInProvince;
            requestDto.TotalTimeOutProvince = totalTimeOutProvince;
            requestDto.RequiredCommitInProvince = requiredCommitInProvince;
            requestDto.RequiredCommitOutProvince = requiredCommitOutProvince;
        }

        private async Task<ResultDto> ExecuteCreateStoredProcedure(CreateRequestTypeDto input)
        {
            try
            {
                var requestTypeJson = new JsonDto { Json = JsonSerializer.Serialize(input) };

                var result = (await storeProcedureProvider
                    .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_REQUESTTYPE_Ins, requestTypeJson)).FirstOrDefault();

                return result;
            }
            catch (CannotInsertNullException ex)
            {
                Log.Error("An error occurred while creating request type: {@RequestTypeError}", ex);
                return Result.Failure(RequestTypeErrors.InsertFailure);
            }
            catch (DbUpdateException ex)
            {
                Log.Error("An error occurred while creating request type: {@RequestTypeError}", ex);
                return Result.Failure(RequestTypeErrors.InsertFailure);
            }
        }
        #endregion
    }
}
