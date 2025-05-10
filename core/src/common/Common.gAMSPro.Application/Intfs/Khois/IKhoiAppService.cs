using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Dependency;
using Common.gAMSPro.Khois.Dto;
using Core.gAMSPro.Utils;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace Common.gAMSPro.Intfs.Khoi
{
    public interface IKhoiAppService
    {
        Task<PagedResultDto<CM_KHOI_ENTITY>> CM_KHOI_Search(CM_KHOI_ENTITY input);
        Task<InsertResult> CM_KHOI_Ins(CM_KHOI_ENTITY input);
        Task<InsertResult> CM_KHOI_Upd(CM_KHOI_ENTITY input);
        Task<CommonResult> CM_KHOI_App(string id, string currentUserName);
        Task<CommonResult> CM_KHOI_Del(string id);
        Task<CM_KHOI_ENTITY> CM_KHOI_ById(string id);
        Task<List<CM_KHOI_ENTITY>> CM_KHOI_Lst();
        Task<List<CM_KHOI_DT_ENTITY>> CM_KHOI_DT_Lst();
        Task<PagedResultDto<CM_KHOI_DT_ENTITY>> CM_KHOI_DT_Search(CM_KHOI_DT_ENTITY input);
    }
}
