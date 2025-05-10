using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Common.gAMSPro.SupplierTypes.Dto;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using System.Threading.Tasks;

namespace Common.gAMSPro.SupplierTypes
{
    public interface ISupplierTypeAppService : IApplicationService
    {
        Task<PagedResultDto<CM_SUPPLIERTYPE_ENTITY>> CM_SUPPLIERTYPE_Search(CM_SUPPLIERTYPE_ENTITY input);
        Task<InsertResult> CM_SUPPLIERTYPE_Ins(CM_SUPPLIERTYPE_ENTITY input);
        Task<InsertResult> CM_SUPPLIERTYPE_Upd(CM_SUPPLIERTYPE_ENTITY input);
        Task<CommonResult> CM_SUPPLIERTYPE_Del(string id);
        Task<CommonResult> CM_SUPPLIERTYPE_App(string id, string currentUserName);
        Task<CM_SUPPLIERTYPE_ENTITY> CM_SUPPLIERTYPE_ById(string id);
    }
}
