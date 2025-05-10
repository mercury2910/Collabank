using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Collateral.gAMSPro.Models;
using System.Threading.Tasks;
using Abp.Domain.Entities;
using Collateral.gAMSPro.Reasons.Dto;
using Collateral.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Consts;
using Collateral.gAMSPro.Consts;
using System.Text.Json;
using System.Linq;
using System.Collections.Generic;
using Collateral.gAMSPro.Cache;
using Serilog;

namespace Collateral.gAMSPro.Reasons
{
    public class ReasonService : gAMSProCollateralAppServiceBase, IReasonService
    {
        private IRepository<TSDB_REASON, int> _reasonRepository;
        private readonly ICacheService _cacheService;

        public ReasonService(
            IRepository<TSDB_REASON, int> reasonRepository,
            ICacheService cacheService
        )
        {
            _reasonRepository = reasonRepository;
            _cacheService = cacheService;
        }

        #region Public Method

        public async Task<ReasonDto> GetReasonById(int id)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetReasonByIdKey(id);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<ReasonDto>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                result = (await storeProcedureProvider
                    .GetDataFromStoredProcedure<ReasonDto>(collateralStoreProcedureConsts.TSDB_REASON_ById, new
                    {
                        Id = id
                    })).FirstOrDefault();

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }
            return result ?? throw new EntityNotFoundException($"No record found with Id:{id}");
        }

        public async Task<List<GetReasonDto>> GetReasonByActionId(int actionId)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetReasonByActionIdKey(actionId);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<List<GetReasonDto>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                result = await storeProcedureProvider
                    .GetDataFromStoredProcedure<GetReasonDto>(collateralStoreProcedureConsts.TSDB_REASON_ByActionId, new
                    {
                        ActionId = actionId
                    });

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }
            return result ?? throw new EntityNotFoundException($"No record found with Id:{actionId}");
        }

        public async Task<PagedResultDto<ReasonDto>> GetReasonListFilter(ReasonListFilterDto reasonFilter)
        {
            // Serialize the filter and log it
            string filter = JsonSerializer.Serialize(reasonFilter);
            Logger.Debug(filter);

            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetReasonListFilterKey(filter);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<PagedResultDto<ReasonDto>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var reasons = await storeProcedureProvider
                    .GetDataFromStoredProcedure<ReasonDto>(collateralStoreProcedureConsts.TSDB_REASON_Search, reasonFilter);
                result = new PagedResultDto<ReasonDto>
                {
                    TotalCount = reasons.Any() ? reasons.First().TotalCount : 0,
                    Items = reasons
                };

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<ResultDto> CreateReason(CreateReasonDto input)
        {
            var mappedReason = ObjectMapper.Map<TSDB_REASON>(input);

            SetAuditForCreate(mappedReason);

            var newReasonId = await _reasonRepository.InsertAndGetIdAsync(mappedReason);

            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.REASON);

            return new ResultDto()
            {
                Id = newReasonId.ToString()
            };
        }

        public async Task<ResultDto> UpdateReason(UpdateReasonDto input)
        {
            var reason = await _reasonRepository.GetAsync(input.Id) ?? throw new EntityNotFoundException($"No record found with Id:{input.Id}");

            ObjectMapper.Map(input, reason);

            SetAuditForUpdate(reason);
            await _reasonRepository.UpdateAsync(reason);

            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.REASON);

            return new ResultDto()
            {
                Id = reason.Id.ToString()
            };
        }

        public async Task<ResultDto> DeleteReasonById(int id)
        {
            var reason = await _reasonRepository.GetAsync(id) ?? throw new EntityNotFoundException($"No record found with Id:{id}"); ;
            SetAuditForDelete(reason);

            if (reason.RecordStatus != ApproveStatusConsts.Approve)
            {
                await _reasonRepository.DeleteAsync(reason);
                await _cacheService.RemoveByPrefixAsync(CacheKeysConst.REASON);
            }

            return new ResultDto()
            {
                Result = reason.RecordStatus
            };
        }

        public async Task<ResultDto> ApproveReason(int id)
        {
            var reason = await _reasonRepository.GetAsync(id) ?? throw new EntityNotFoundException($"No record found with Id:{id}");
            

            if (reason.AuthStatus != ApproveStatusConsts.Approve)
            {
                SetAuditForApprove(reason);
                await _reasonRepository.UpdateAsync(reason);
                await _cacheService.RemoveByPrefixAsync(CacheKeysConst.REASON);
            }

            return new ResultDto()
            {
                Id = reason.Id.ToString()
            };
        }

        #endregion
    }
}
