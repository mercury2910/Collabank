using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Employee;
using Collateral.gAMSPro.Employee.Dto;
using Collateral.gAMSPro.Utils;

namespace Collateral.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]

    public class EmployeeController : CollateralControllerBase
    {
        private readonly IEmployeeAppService _employeeAppService;
        public EmployeeController(IEmployeeAppService employeeAppService)
        {
            _employeeAppService = employeeAppService;
        }

        [HttpGet]
        public Task<PagedResultDto<GetEmployeeDto>> GetEmployeeListFilter(EmployeeListFilterDto employeeFilter)
        {
            return _employeeAppService.GetEmployeeListFilter(employeeFilter);
        }

        [HttpPost]
        public Task<ResultDto> CreateEmployee([FromBody] CreateEmployeeDto input)
        {
            return _employeeAppService.CreateEmployee(input);
        }
       
        [HttpPut]
        public Task<ResultDto> UpdateEmployee([FromBody] UpdateEmployeeDto input)
        {
            return _employeeAppService.UpdateEmployee(input);
        }

        [HttpDelete]
        public Task<ResultDto> DeleteEmployeeById(int id)
        {
            return _employeeAppService.DeleteEmployeeById(id);
        }

        [HttpPatch]
        public Task<ResultDto> ApproveEmployee(int id)
        {
            return _employeeAppService.ApproveEmployee(id);
        }
    }
}
