using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Common.gAMSPro.Reject.Dto;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using System.Threading.Tasks;

namespace Common.gAMSPro.Reject
{
    public interface IRejectAppService : IApplicationService
    {
        Task<PagedResultDto<CM_REJECT_LOG_ENTITY>> CM_REJECT_LOG_Search(CM_REJECT_LOG_ENTITY input);
        Task<InsertResult> CM_REJECT_LOG_Ins(CM_REJECT_LOG_ENTITY input);
        Task<CM_REJECT_LOG_ENTITY> CM_REJECT_LOG_ById(string trd_id,string stage);
    }
}
