using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Common.gAMSPro.TlUsers.Dto;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Common.gAMSPro.TlUsers
{
    public interface ITlUserAppService : IApplicationService
    {
        Task<PagedResultDto<TL_USER_ENTITY>> TL_USER_Search(TL_USER_ENTITY input);
        Task<PagedResultDto<TL_USER_ENTITY>> TLUSER_MANAGER_SEARCH(TL_USER_ENTITY input);
        Task<IDictionary<string,object>> TL_USER_Ins(TL_USER_ENTITY input);
        Task<IDictionary<string, object>> TL_USER_Upd(TL_USER_ENTITY input);
        Task<IDictionary<string, object>> TL_USER_Del(string id);
        Task<IDictionary<string, object>> TL_USER_App(string id, string currentUserName);
        Task<TL_USER_ENTITY> TL_USER_ById(string id);
        Task<PagedResultDto<TL_USER_ENTITY>> TL_USER_REPORT_SEARCH(TL_USER_ENTITY input);

    }
}
