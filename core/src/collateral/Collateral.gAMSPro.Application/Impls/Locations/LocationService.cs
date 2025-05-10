using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Collateral.gAMSPro.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Dynamic.Core;
using Collateral.gAMSPro.Utils;
using Collateral.gAMSPro.Consts;
using System.Text.Json;
using Collateral.gAMSPro.Locations.Dto;
using GSOFTcore.gAMSPro.Consts;
using Collateral.gAMSPro.Cache;
using Serilog;

namespace Collateral.gAMSPro.Locations
{
    public class LocationService : gAMSProCollateralAppServiceBase, ILocationService
    {
        private IRepository<TSDB_LOCATION, int> _locationRepository;
        private readonly ICacheService _cacheService;

        public LocationService(
            IRepository<TSDB_LOCATION, int> locationRepository,
            ICacheService cacheService
        )
        {
            _locationRepository = locationRepository;
            _cacheService = cacheService;
        }

        #region Public Method
        public async Task<List<LocationEntity>> GetAllLocation()
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetAllLocationEntityKey();

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<List<LocationEntity>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var locations = await _locationRepository.GetAllListAsync();

                result = new List<LocationEntity>();
                foreach (var location in locations)
                {
                    result.Add(ObjectMapper.Map<LocationEntity>(location));
                }

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<LocationEntity> GetLocationById(int id)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetLocationEntityByIdKey(id);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<LocationEntity>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var location = await _locationRepository.GetAsync(id);

                result = ObjectMapper.Map<LocationEntity>(location);

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<List<string>> GetLocationNameList()
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetLocationNameListKey();

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<List<string>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                result = await _locationRepository
                    .GetAll()
                    .AsNoTracking()
                    .Where(r => r.RecordStatus == "1" && r.AuthStatus == "A")
                    .Select(r => r.LocationName)
                    .ToListAsync();

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }
            return result;
        }

        public async Task<PagedResultDto<LocationEntity>> GetLocationListFilter(LocationFilterDto locationFilter)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetLocationListFilterKey(JsonSerializer.Serialize(locationFilter));

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<PagedResultDto<LocationEntity>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var locations = await storeProcedureProvider.GetDataFromStoredProcedure<LocationEntity>(collateralStoreProcedureConsts.TSDB_LOCATION_Search, locationFilter);
                result = new PagedResultDto<LocationEntity>
                {
                    TotalCount = locations.Any() ? locations.First().TotalCount : 0,
                    Items = locations
                };

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<ResultDto> CreateLocation(CreateLocationDto input)
        {
            var mappedLocation = ObjectMapper.Map<TSDB_LOCATION>(input);

            SetAuditForCreate(mappedLocation);

            var newLocationId = await _locationRepository.InsertAndGetIdAsync(mappedLocation);

            // After creating, remove the related cache
            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.LOCATION);

            return Result.Success(newLocationId);
        }

        public async Task<ResultDto> UpdateLocation(UpdateLocationDto input)
        {
            var location = await _locationRepository.GetAsync(input.Id);

            ObjectMapper.Map(input, location);

            SetAuditForUpdate(location);
            await _locationRepository.UpdateAsync(location);

            // After updating, remove the related cache
            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.LOCATION);

            return Result.Success(input.Id);
        }

        public async Task<ResultDto> DeleteLocationById(int id)
        {
            var location = await _locationRepository.GetAsync(id);

            SetAuditForDelete(location);
            if (location.RecordStatus != ApproveStatusConsts.Approve)
            {
                await _locationRepository.DeleteAsync(location);

                // After delete, remove the related cache
                await _cacheService.RemoveByPrefixAsync(CacheKeysConst.LOCATION);
            }
            return Result.Success();
        }

        public async Task<ResultDto> ApproveLocation(int id)
        {
            var location = await _locationRepository.GetAsync(id);

            if (location.AuthStatus != ApproveStatusConsts.Approve)
            {
                SetAuditForApprove(location);
                await _locationRepository.UpdateAsync(location);

                // After updating, remove the related cache
                await _cacheService.RemoveByPrefixAsync(CacheKeysConst.LOCATION);
            }

            return Result.Success();
        }

        #endregion
    }
}
