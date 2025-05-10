using Abp.Domain.Repositories;
using Collateral.gAMSPro.Models;
using System.Threading.Tasks;
using System.Linq;
using System.Linq.Dynamic.Core;
using Collateral.gAMSPro.Utils;
using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.Process.Dto;

using Collateral.gAMSPro.Clusters.Dto;
using Abp.Domain.Entities;
using GSOFTcore.gAMSPro.Consts;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Units;
using Collateral.gAMSPro.Employee;
using Collateral.gAMSPro.Cache;
using Serilog;
using Collateral.gAMSPro.Exceptions;
using CacheKeys = Collateral.gAMSPro.Cache.CacheKeys;
using System.Text.Json;

namespace Collateral.gAMSPro.Clusters
{
    public class ClusterService : gAMSProCollateralAppServiceBase, IClusterService
    {
        private IRepository<TSDB_CLUSTER, int> _clusterRepository;
        private IUnitService _unitService;
        private IEmployeeService _employeeService;
        private readonly ICacheService _cacheService;

        public ClusterService(
            IRepository<TSDB_CLUSTER, int> clusterRepository,
            IUnitService unitService,
            IEmployeeService employeeService,
            ICacheService cacheService
        )
        {
            _clusterRepository = clusterRepository;
            _unitService = unitService;
            _employeeService = employeeService;
            _cacheService = cacheService;
        }

        #region Public Method

        public async Task<ClusterEntity> GetClusterEntityById(int id)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetClusterEntityByIdKey(id);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<ClusterEntity>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var clusterEntity = await _clusterRepository.GetAsync(id) ?? throw new EntityNotFoundException($"No record found with Id:{id}");

                result = ObjectMapper.Map<ClusterEntity>(clusterEntity);

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }
           
            return result;
        }

        public async Task<GetClusterDto> GetClusterById(int id)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetClusterByIdKey(id);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<GetClusterDto>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var cluster = await GetClusterEntityById(id);
                var units = await _unitService.GetUnitsByClusterId(id);
                var employee = await _employeeService.GetEmployeesByClusterId(id);

                result = new GetClusterDto(cluster, units, employee); 


                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<PagedResultDto<ClusterEntity>> GetClusterListFilter(ClusterFilterDto clusterFilter)
        {
            // Serialize the filter and log it
            string filter = JsonSerializer.Serialize(clusterFilter);

            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetClusterListFilterKey(filter);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<PagedResultDto<ClusterEntity>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var clusters = await storeProcedureProvider.GetDataFromStoredProcedure<ClusterEntity>(collateralStoreProcedureConsts.TSDB_CLUSTER_Search, clusterFilter);
                result = new PagedResultDto<ClusterEntity>
                {
                    TotalCount = clusters.Any() ? clusters.First().TotalCount : 0,
                    Items = clusters
                };

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<ResultDto> CreateCluster(CreateClusterDto input)
        {
            SetAuditForCreateDto(input);

            // Serialize the filter and log it
            string cluster = JsonSerializer.Serialize(input);

            var clusterJson = new JsonDto()
            {
                Json = cluster
            };

            // Get the data from the stored procedure
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_CLUSTER_Ins, clusterJson)).FirstOrDefault();

            if (result.Result != "0")
            {
                Log.Error(result.ErrorDesc);
                return Result.Failure(ClusterErrors.InsertFailure);
            }

            // After creating, remove the related cache
            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.CLUSTER);

            return result;
        }

        public async Task<ResultDto> UpdateCluster(UpdateClusterDto input)
        {
            var cluster = await _clusterRepository.GetAsync(input.Id) ?? throw new EntityNotFoundException($"No record found with Id:{input.Id}");
            ObjectMapper.Map(input, cluster);

            SetAuditForUpdate(cluster);
            await _clusterRepository.UpdateAsync(cluster);

            // After updating, remove the related cache
            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.CLUSTER);

            return Result.Success(input.Id);
        }

        public async Task<ResultDto> DeleteClusterById(int id)
        {
            var cluster = await _clusterRepository.GetAsync(id) ?? throw new EntityNotFoundException($"No record found with Id:{id}"); ;
            SetAuditForDelete(cluster);

            // After delete, remove the related cache
            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.CLUSTER);

            return Result.Success();
        }

        public async Task<ResultDto> ApproveCluster(int id)
        {
            var cluster = await _clusterRepository.GetAsync(id) ?? throw new EntityNotFoundException($"No record found with Id:{id}");

            if (cluster.AuthStatus != ApproveStatusConsts.Approve)
            {
                SetAuditForApprove(cluster);
                await _clusterRepository.UpdateAsync(cluster);
            }

            // After delete, remove the related cache
            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.CLUSTER);

            return Result.Success(cluster.Id);
        }

        public async Task<ResultDto> AddUnitAndEmployeeToCluster(AddUnitAndEmployeeDto input)
        {
            var parameter = new
            {
                ClusterId = input.ClusterId,
                UnitIds = input.UnitIds == null ? "[]" : JsonSerializer.Serialize(input.UnitIds),
                EmployeeIds = input.EmployeeIds == null ? "[]" : JsonSerializer.Serialize(input.EmployeeIds),
                CreationTime = input.CreationTime,
            };

            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<ResultDto>(collateralStoreProcedureConsts.TSDB_CLUSTER_AddUnitAndEmployee, parameter)).FirstOrDefault();

            if (result.Result != "0")
            {
                Log.Error(result.ErrorDesc);
                return Result.Failure(ClusterErrors.InsertFailure);
            }
            return result;
        }
        #endregion
    }
}
