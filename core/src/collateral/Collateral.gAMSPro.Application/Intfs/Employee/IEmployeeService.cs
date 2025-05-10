using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Employee.Dto;
using Collateral.gAMSPro.Locations.Dto;
using Collateral.gAMSPro.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Employee
{
    public interface IEmployeeService : IApplicationService
    {
        Task<List<EmployeeEntity>> GetAllEmployee();
        Task<PagedResultDto<GetEmployeeDto>> GetEmployeeListFilter(EmployeeListFilterDto employeeFilter);
        Task<List<EmployeeEntity>> GetEmployeesByClusterId(int clusterId);
        Task<EmployeeEntity> GetEmployeeById(int id);
        Task<ResultDto> CreateEmployee(CreateEmployeeDto input);
        Task<ResultDto> UpdateEmployee(UpdateEmployeeDto input);
        Task<ResultDto> DeleteEmployeeById(int id);
        Task<ResultDto> ApproveEmployee(int id);
    }
}
