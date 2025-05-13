using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Collateral.gAMSPro.Models;
using System.Threading.Tasks;
using Abp.Domain.Entities;
using Collateral.gAMSPro.TimeOffs.Dto;
using Collateral.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Consts;
using Collateral.gAMSPro.Consts;
using System.Text.Json;
using System.Linq;
using System.Collections.Generic;
using Collateral.gAMSPro.Cache;
using Serilog;

namespace Collateral.gAMSPro.TimeOffs
{
    public class TimeOffService : gAMSProCollateralAppServiceBase, ITimeOffService
    {
        private IRepository<TSDB_TIME_OFF, int> _timeOffRepository;
        private readonly ICacheService _cacheService;

        public TimeOffService(
            IRepository<TSDB_TIME_OFF, int> timeOffRepository,
            ICacheService cacheService
        )
        {
            _timeOffRepository = timeOffRepository;
            _cacheService = cacheService;
        }

        #region Public Method

        public async Task<TimeOffDto> GetTimeOffById(int id)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetTimeOffByIdKey(id);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<TimeOffDto>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                result = (await storeProcedureProvider
                    .GetDataFromStoredProcedure<TimeOffDto>(collateralStoreProcedureConsts.TSDB_TIME_OFF_ById, new
                    {
                        Id = id
                    })).FirstOrDefault();

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }
            return result ?? throw new EntityNotFoundException($"No record found with Id:{id}");
        }

        // public async Task<List<GetTimeOffDto>> GetTimeOffByEmployeeId(int employeeId)
        // {
        //     // Generate a unique cache key for this request
        //     string cacheKey = CacheKeys.GetTimeOffByEmployeeIdKey(employeeId);

        //     // Try to get the result from the cache
        //     var result = await _cacheService.GetAsync<List<GetTimeOffDto>>(cacheKey);

        //     if (result == null)
        //     {
        //         // If the result was not in the cache, get it from the stored procedure
        //         result = await storeProcedureProvider
        //             .GetDataFromStoredProcedure<GetTimeOffDto>(collateralStoreProcedureConsts.TSDB_TIME_OFF_ByEmployeeId, new
        //             {
        //                 EmployeeId = employeeId
        //             });

        //         // Store the result in the cache
        //         await _cacheService.SetAsync(cacheKey, result);
        //     }
        //     return result ?? throw new EntityNotFoundException($"No record found with Id:{actionId}");
        // }

        public async Task<PagedResultDto<TimeOffDto>> GetTimeOffListFilter(TimeOffListFilterDto timeOffFilter)
        {
            // Serialize the filter and log it
            string filter = JsonSerializer.Serialize(timeOffFilter);
            Logger.Debug(filter);

            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetTimeOffListFilterKey(filter);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<PagedResultDto<TimeOffDto>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var timeOffs = await storeProcedureProvider
                    .GetDataFromStoredProcedure<TimeOffDto>(collateralStoreProcedureConsts.TSDB_TIME_OFF_Search, timeOffFilter);
                result = new PagedResultDto<TimeOffDto>
                {
                    TotalCount = timeOffs.Any() ? timeOffs.First().TotalCount : 0,
                    Items = timeOffs
                };

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<ResultDto> CreateTimeOff(CreateTimeOffDto input)
        {
            var mappedTimeOff = ObjectMapper.Map<TSDB_TIME_OFF>(input);

            SetAuditForCreate(mappedTimeOff);

            var newTimeOffId = await _timeOffRepository.InsertAndGetIdAsync(mappedTimeOff);

            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.TIME_OFF);

            return new ResultDto()
            {
                Id = newTimeOffId.ToString()
            };
        }

        public async Task<ResultDto> UpdateTimeOff(UpdateTimeOffDto input)
        {
            var timeOff = await _timeOffRepository.GetAsync(input.Id) ?? throw new EntityNotFoundException($"No record found with Id:{input.Id}");

            ObjectMapper.Map(input, timeOff);

            SetAuditForUpdate(timeOff);
            await _timeOffRepository.UpdateAsync(timeOff);

            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.TIME_OFF);

            return new ResultDto()
            {
                Id = timeOff.Id.ToString()
            };
        }

        public async Task<ResultDto> DeleteTimeOffById(int id)
        {
            var timeOff = await _timeOffRepository.GetAsync(id) ?? throw new EntityNotFoundException($"No record found with Id:{id}"); ;
            SetAuditForDelete(timeOff);

            if (timeOff.RecordStatus != ApproveStatusConsts.Approve)
            {
                await _timeOffRepository.DeleteAsync(timeOff);
                await _cacheService.RemoveByPrefixAsync(CacheKeysConst.TIME_OFF);
            }

            return new ResultDto()
            {
                Result = timeOff.RecordStatus
            };
        }

        public async Task<ResultDto> ApproveTimeOff(int id)
        {
            var timeOff = await _timeOffRepository.GetAsync(id) ?? throw new EntityNotFoundException($"No record found with Id:{id}");
            

            if (timeOff.AuthStatus != ApproveStatusConsts.Approve)
            {
                SetAuditForApprove(timeOff);
                await _timeOffRepository.UpdateAsync(timeOff);
                await _cacheService.RemoveByPrefixAsync(CacheKeysConst.TIME_OFF);
            }

            return new ResultDto()
            {
                Id = timeOff.Id.ToString()
            };
        }

        #endregion
    }
}
