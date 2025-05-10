using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Employee.Dto;
using Collateral.gAMSPro.Utils;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Employee
{
    public interface IEmployeeAppService : IApplicationService
    {
        Task<PagedResultDto<GetEmployeeDto>> GetEmployeeListFilter(EmployeeListFilterDto employeeFilter);
        Task<ResultDto> CreateEmployee(CreateEmployeeDto input);
        Task<ResultDto> UpdateEmployee(UpdateEmployeeDto input);
        Task<ResultDto> DeleteEmployeeById(int id);
        Task<ResultDto> ApproveEmployee(int id);
    }
}
