using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Common.gAMSPro.InsuCompanies.Dto;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using System.Threading.Tasks;

namespace Common.gAMSPro.InsuCompanies
{
    public interface IInsuCompanyAppService : IApplicationService
    {
        Task<PagedResultDto<CM_INSU_COMPANY_ENTITY>> CM_INSU_COMPANY_Search(CM_INSU_COMPANY_ENTITY input);
        Task<InsertResult> CM_INSU_COMPANY_Ins(CM_INSU_COMPANY_ENTITY input);
        Task<InsertResult> CM_INSU_COMPANY_Upd(CM_INSU_COMPANY_ENTITY input);
        Task<CommonResult> CM_INSU_COMPANY_Del(string id);
        Task<CommonResult> CM_INSU_COMPANY_App(string id, string currentUserName);
        Task<CM_INSU_COMPANY_ENTITY> CM_INSU_COMPANY_ById(string id);
    }
}
