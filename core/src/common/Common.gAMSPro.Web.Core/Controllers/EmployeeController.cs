using Abp.Application.Services.Dto;
using Common.gAMSPro.Employees;
using Common.gAMSPro.Employees.Dto;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class EmployeeController : CoreAmsProControllerBase
    {
        readonly IEmployeeAppService employeeAppService;

        public EmployeeController(IEmployeeAppService employeeAppService)
        {
            this.employeeAppService = employeeAppService;
        }

        [HttpPost]
        public async Task<PagedResultDto<CM_EMPLOYEE_ENTITY>> CM_EMPLOYEE_Search([FromBody]CM_EMPLOYEE_ENTITY input)
        {
            return await employeeAppService.CM_EMPLOYEE_Search(input);
        }

        [HttpPost]
        public async Task<InsertResult> CM_EMPLOYEE_Ins([FromBody]CM_EMPLOYEE_ENTITY input)
        {
            return await employeeAppService.CM_EMPLOYEE_Ins(input);
        }

        [HttpPost]
        public async Task<InsertResult> CM_EMPLOYEE_Upd([FromBody]CM_EMPLOYEE_ENTITY input)
        {
            return await employeeAppService.CM_EMPLOYEE_Upd(input);
        }

        [HttpGet]
        public async Task<CM_EMPLOYEE_ENTITY> CM_EMPLOYEE_ById(string id)
        {
            return await employeeAppService.CM_EMPLOYEE_ById(id);
        }

        [HttpDelete]
        public async Task<CommonResult> CM_EMPLOYEE_Del(string id)
        {
            return await employeeAppService.CM_EMPLOYEE_Del(id);
        }

        [HttpPost]
        public async Task<CommonResult> CM_EMPLOYEE_App(string id, string currentUserName)
        {
            return await employeeAppService.CM_EMPLOYEE_App(id, currentUserName);
        }

        [HttpPost]
        public async Task<InsertResult> CM_EMPLOYEE_Ins_Mul([FromBody]List<CM_EMPLOYEE_ENTITY> input)
        {
            return await employeeAppService.CM_EMPLOYEE_Ins_Mul(input);
        }

        [HttpPost]
        public async Task<InsertResult> CM_EMPLOYEE_Upd_Mul([FromBody]List<CM_EMPLOYEE_ENTITY> input)
        {
            return await employeeAppService.CM_EMPLOYEE_Upd_Mul(input);
        }

        [HttpDelete]
        public async Task<CommonResult> CM_EMPLOYEE_Del_Mul(string ids)
        {
            return await employeeAppService.CM_EMPLOYEE_Del_Mul(ids);
        }
    }
}
