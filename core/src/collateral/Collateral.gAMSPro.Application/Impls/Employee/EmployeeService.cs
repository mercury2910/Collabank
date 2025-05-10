using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Collateral.gAMSPro.Consts;
using Collateral.gAMSPro.Employee.Dto;
using Collateral.gAMSPro.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text.Json;
using System.Linq;
using Abp.Domain.Entities;
using Collateral.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Consts;
using Collateral.gAMSPro.Process.Dto;
using Collateral.gAMSPro.Cache;
using Collateral.gAMSPro.Locations.Dto;

namespace Collateral.gAMSPro.Employee
{
    public class EmployeeService : gAMSProCollateralAppServiceBase, IEmployeeService
    {
        private IRepository<TSDB_EMPLOYEE, int> _employeeRepository;
        private readonly ICacheService _cacheService;

        public EmployeeService(
            IRepository<TSDB_EMPLOYEE, int> employeeRepository,
            ICacheService cacheService
        )
        {
            _employeeRepository = employeeRepository;
            _cacheService = cacheService;
        }

        #region Public Method

        public async Task<List<EmployeeEntity>> GetAllEmployee()
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetALLEmployeeEntityKey();

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<List<EmployeeEntity>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var employees = await _employeeRepository.GetAllListAsync();

                result = new List<EmployeeEntity>();
                foreach (var employee in employees)
                {
                    result.Add(ObjectMapper.Map<EmployeeEntity>(employee));
                }

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<EmployeeEntity> GetEmployeeById(int id)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetEmployeeEntityByIdKey(id);

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<EmployeeEntity>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var employee = await _employeeRepository.GetAsync(id);

                result = ObjectMapper.Map<EmployeeEntity>(employee);

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<List<EmployeeEntity>> GetEmployeesByClusterId(int clusterId)
        {
            var result = await storeProcedureProvider
                .GetDataFromStoredProcedure<TSDB_EMPLOYEE>(collateralStoreProcedureConsts.TSDB_EMPLOYEE_ByClusterId, new
                {
                    ClusterId = clusterId
                });
            var employee = new List<EmployeeEntity>();
            foreach (var entity in result)
            {
                employee.Add(ObjectMapper.Map<EmployeeEntity>(entity));
            }
            return employee;
        }

        public async Task<PagedResultDto<GetEmployeeDto>> GetEmployeeListFilter(EmployeeListFilterDto employeeFilter)
        {
            // Generate a unique cache key for this request
            string cacheKey = CacheKeys.GetEmployeeListFilterKey(JsonSerializer.Serialize(employeeFilter));

            // Try to get the result from the cache
            var result = await _cacheService.GetAsync<PagedResultDto<GetEmployeeDto>>(cacheKey);

            if (result == null)
            {
                // If the result was not in the cache, get it from the stored procedure
                var employees = await storeProcedureProvider.GetDataFromStoredProcedure<GetEmployeeDto>(collateralStoreProcedureConsts.TSDB_EMPLOYEE_Search, employeeFilter);
                result = new PagedResultDto<GetEmployeeDto>
                {
                    TotalCount = employees.Any() ? employees.First().TotalCount : 0,
                    Items = employees
                };

                // Store the result in the cache
                await _cacheService.SetAsync(cacheKey, result);
            }

            return result;
        }

        public async Task<List<string>> GetUserNameByEmployeeIds(List<int> ids)
        {
            var employeeIdsJson = new JsonDto()
            {
                Json = JsonSerializer.Serialize(ids)
            };
            var result = await storeProcedureProvider
                .GetDataFromStoredProcedure<string>(collateralStoreProcedureConsts.TSDB_EMPLOYEE_GetUsername, employeeIdsJson);

            return result;
        }

        public async Task<ResultDto> CreateEmployee(CreateEmployeeDto input)
        {
            var mappedEmployee = ObjectMapper.Map<TSDB_EMPLOYEE>(input);

            SetAuditForCreate(mappedEmployee);

            var newEmployeeId = await _employeeRepository.InsertAndGetIdAsync(mappedEmployee);

            // After creating, remove the related cache
            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.EMPLOYEE);

            return Result.Success(newEmployeeId);
        }

        public async Task<ResultDto> UpdateEmployee(UpdateEmployeeDto input)
        {
            var employee = await _employeeRepository.GetAsync(input.Id);
            if (employee == null)
            {
                throw new EntityNotFoundException($"No record found with Id:{input.Id}");
            }

            ObjectMapper.Map(input, employee);

            SetAuditForUpdate(employee);
            await _employeeRepository.UpdateAsync(employee);

            // After updating, remove the related cache
            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.EMPLOYEE);

            return Result.Success(employee.Id);
        }

        public async Task<ResultDto> DeleteEmployeeById(int id)
        {
            var employee = await _employeeRepository.GetAsync(id) ?? throw new EntityNotFoundException($"No record found with Id:{id}"); ;
            SetAuditForDelete(employee);

            if (employee.RecordStatus != ApproveStatusConsts.Approve)
            {
                await _employeeRepository.DeleteAsync(employee);
            }

            // After deleting, remove the related cache
            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.EMPLOYEE);

            return Result.Success();
        }

        public async Task<ResultDto> ApproveEmployee(int id)
        {
            var employee = await _employeeRepository.GetAsync(id) ?? throw new EntityNotFoundException($"No record found with Id:{id}");

            if (employee.AuthStatus != ApproveStatusConsts.Approve)
            {
                SetAuditForApprove(employee);
                await _employeeRepository.UpdateAsync(employee);
            }

            // After approve, remove the related cache
            await _cacheService.RemoveByPrefixAsync(CacheKeysConst.EMPLOYEE);

            return Result.Success(employee.Id);
        }

        #endregion

    }
}
