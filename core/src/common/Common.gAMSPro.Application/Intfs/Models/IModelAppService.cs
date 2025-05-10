using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Common.gAMSPro.Models.Dto;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using System.Threading.Tasks;

namespace Common.gAMSPro.Models
{
    public interface IModelAppService : IApplicationService
    {
        Task<PagedResultDto<CM_MODEL_ENTITY>> CM_MODEL_Search(CM_MODEL_ENTITY input);
        Task<InsertResult> CM_MODEL_Ins(CM_MODEL_ENTITY input);
        Task<InsertResult> CM_MODEL_Upd(CM_MODEL_ENTITY input);
        Task<CommonResult> CM_MODEL_Del(string id);
        Task<CommonResult> CM_MODEL_App(string id, string currentUserName);
        Task<CM_MODEL_ENTITY> CM_MODEL_ById(string id);
    }
}
