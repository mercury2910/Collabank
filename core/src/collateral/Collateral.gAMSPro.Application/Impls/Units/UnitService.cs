using Abp.Domain.Entities;
using Abp.Domain.Repositories;
using Collateral.gAMSPro.Units.Dto;
using Collateral.gAMSPro.Models;
using System.Threading.Tasks;
using Collateral.gAMSPro.Consts;
using System.Collections.Generic;
using Collateral.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Consts;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Abp.Application.Services.Dto;
using System.Text.Json;
using Collateral.gAMSPro.Cache;

namespace Collateral.gAMSPro.Units
{
    public class UnitService : gAMSProCollateralAppServiceBase, IUnitService
    {
        private IRepository<TSDB_UNIT, int> _unitRepository;
        private readonly ICacheService _cacheService;

        public UnitService(IRepository<TSDB_UNIT, int> unitRepository, ICacheService cacheService)
        {
            _unitRepository = unitRepository;
            _cacheService = cacheService;
        }

        #region Public Method
        public async Task<List<UnitEntity>> GetUnitsByClusterId(int clusterId)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetUnitEntityByClusterIdKey(clusterId);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<List<UnitEntity>>(cacheKey);

            if (result == null)
            {
                var units = await storeProcedureProvider
                    .GetDataFromStoredProcedure<TSDB_UNIT>(collateralStoreProcedureConsts.TSDB_UNIT_ByClusterId, new
                    {
                        ClusterId = clusterId
                    });
                
                result = new List<UnitEntity>();
                foreach (var entity in units)
                {
                    result.Add(ObjectMapper.Map<UnitEntity>(entity));
                }

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<List<string>> GetUnitNameList()
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetUnitNameListKey();

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<List<string>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                result = await _unitRepository
                    .GetAll()
                    .AsNoTracking()
                    .Where(r => r.RecordStatus == "1" && r.AuthStatus == "A")
                    .Select(r => r.UnitName)
                    .ToListAsync();

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }
            return result;
        }

        public async Task<PagedResultDto<GetUnitDto>> GetUnitListFilter(UnitListFilterDto unitFilter)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetUnitListFilterKey(JsonSerializer.Serialize(unitFilter));

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<PagedResultDto<GetUnitDto>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var units = await storeProcedureProvider.GetDataFromStoredProcedure<GetUnitDto>(collateralStoreProcedureConsts.TSDB_UNIT_Search, unitFilter);
                result = new PagedResultDto<GetUnitDto>
                {
                    TotalCount = units.Any() ? units.First().TotalCount : 0,
                    Items = units
                };

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<ResultDto> CreateUnit(CreateUnitDto input)
        {
            var mappedUnit = ObjectMapper.Map<TSDB_UNIT>(input);

            SetAuditForCreate(mappedUnit);

            var newUnitId = await _unitRepository.InsertAndGetIdAsync(mappedUnit);

            // After creating, remove the related cache
            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.UNIT);

            return Result.Success(newUnitId);
        }

        public async Task<ResultDto> UpdateUnit(UpdateUnitDto input)
        {
            var unit = await _unitRepository.GetAsync(input.Id) ?? throw new EntityNotFoundException($"No record found with Id:{input.Id}");

            ObjectMapper.Map(input, unit);

            SetAuditForUpdate(unit);
            await _unitRepository.UpdateAsync(unit);

            // After updating, remove the related cache
            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.UNIT);

            return Result.Success(input.Id);
        }

        public async Task<ResultDto> DeleteUnitById(int id)
        {
            var unit = await _unitRepository.GetAsync(id);

            SetAuditForDelete(unit);
            if (unit.RecordStatus != ApproveStatusConsts.Approve)
            {
                await _unitRepository.DeleteAsync(unit);

                // After delete, remove the related cache
                await _cacheService.RemoveByPrefixAsync(CacheKeysConst.UNIT);
            }
            return Result.Success();
        }

        public async Task<ResultDto> ApproveUnit(int id)
        {
            var unit = await _unitRepository.GetAsync(id) ?? throw new EntityNotFoundException($"No record found with Id:{id}");

            if (unit.AuthStatus != ApproveStatusConsts.Approve)
            {
                SetAuditForApprove(unit);
                await _unitRepository.UpdateAsync(unit);

                // After updating, remove the related cache
                await _cacheService.RemoveByPrefixAsync(CacheKeysConst.UNIT);
            }

            return Result.Success();
        }
        #endregion
    }
}
