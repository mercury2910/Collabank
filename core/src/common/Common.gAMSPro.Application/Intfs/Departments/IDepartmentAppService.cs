using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Common.gAMSPro.Departments.Dto;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Common.gAMSPro.Departments
{
    public interface IDepartmentAppService : IApplicationService
    {
        Task<PagedResultDto<CM_DEPARTMENT_ENTITY>> CM_DEPARTMENT_Search(CM_DEPARTMENT_ENTITY input);
        Task<FileDto> CM_DEPARTMENT_ToExcel(CM_DEPARTMENT_ENTITY input);
        Task<InsertResult> CM_DEPARTMENT_Ins(CM_DEPARTMENT_ENTITY input);
        Task<InsertResult> CM_DEPARTMENT_Upd(CM_DEPARTMENT_ENTITY input);
        Task<CommonResult> CM_DEPARTMENT_Del(string id);
        Task<CommonResult> CM_DEPARTMENT_App(string id, string currentUserName);
        Task<List<CM_DEPARTMENT_ENTITY>> CM_DEPARTMENT_By_BRANCH_ID(string BRANCH_ID, string USER_LOGIN);
        Task<CM_DEPARTMENT_ENTITY> CM_DEPARTMENT_ById(string id);
    }
}
