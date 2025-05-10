using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Common.gAMSPro.Employees.Dto;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Common.gAMSPro.Employees
{
    public interface IEmployeeAppService : IApplicationService
    {
        Task<PagedResultDto<CM_EMPLOYEE_ENTITY>> CM_EMPLOYEE_Search(CM_EMPLOYEE_ENTITY input);
        Task<InsertResult> CM_EMPLOYEE_Ins(CM_EMPLOYEE_ENTITY input);
        Task<InsertResult> CM_EMPLOYEE_Upd(CM_EMPLOYEE_ENTITY input);
        Task<CommonResult> CM_EMPLOYEE_Del(string id);

        Task<InsertResult> CM_EMPLOYEE_Ins_Mul(List<CM_EMPLOYEE_ENTITY> input);
        Task<InsertResult> CM_EMPLOYEE_Upd_Mul(List<CM_EMPLOYEE_ENTITY> input);
        Task<CommonResult> CM_EMPLOYEE_Del_Mul(string id);

        Task<CommonResult> CM_EMPLOYEE_App(string id, string currentUserName);
        Task<CM_EMPLOYEE_ENTITY> CM_EMPLOYEE_ById(string id);

    }
}
