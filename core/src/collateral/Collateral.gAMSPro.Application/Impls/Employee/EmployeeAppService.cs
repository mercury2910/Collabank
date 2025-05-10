using System.Threading.Tasks;
using Abp.Authorization;
using Abp.Application.Services.Dto;
using Collateral.gAMSPro.Employee;
using Collateral.gAMSPro.Employee.Dto;
using Collateral.gAMSPro.Utils;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Core.Authorization;

namespace Collateral.gAMSPro.Employees
{
    [AbpAuthorize]
    public class EmployeeAppService : gAMSProCollateralAppServiceBase, IEmployeeAppService
    {
        private readonly IEmployeeService _employeeService;
        public EmployeeAppService(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        #region Public Method

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Employee, gAMSProCorePermissions.Action.Search)]
        public Task<PagedResultDto<GetEmployeeDto>> GetEmployeeListFilter(EmployeeListFilterDto employeeFilter)
        {
            return _employeeService.GetEmployeeListFilter(employeeFilter);
        }

        
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Employee, gAMSProCorePermissions.Action.Create)]
        public Task<ResultDto> CreateEmployee(CreateEmployeeDto input)
        {
            return _employeeService.CreateEmployee(input);
        }
        

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Employee, gAMSProCorePermissions.Action.Update)]
        public Task<ResultDto> UpdateEmployee(UpdateEmployeeDto input)
        {
            return _employeeService.UpdateEmployee(input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Employee, gAMSProCorePermissions.Action.Delete)]
        public Task<ResultDto> DeleteEmployeeById(int id)
        {
            return _employeeService.DeleteEmployeeById(id);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Employee, gAMSProCorePermissions.Action.Approve)]
        public Task<ResultDto> ApproveEmployee(int id)
        {
            return _employeeService.ApproveEmployee(id);
        }

        #endregion
    }
}
