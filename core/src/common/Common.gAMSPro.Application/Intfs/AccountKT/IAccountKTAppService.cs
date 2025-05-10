using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Common.gAMSPro.Intfs.AccountKT.Dto;

namespace Common.gAMSPro.Intfs.AccountKT
{
    public interface IAccountKTAppService : IApplicationService
    {
        Task<IDictionary<string, object>> CM_ACCOUNT_KT_Ins (CM_ACCOUNT_KT_ENTITY input);
        Task<IDictionary<string, object>> CM_ACCOUNT_KT_Upd (CM_ACCOUNT_KT_ENTITY input);
        Task<IDictionary<string, object>> CM_ACCOUNT_KT_Del (string id);
        Task<IDictionary<string, object>> CM_ACCOUNT_KT_Appr (string id, string currentUserName);
        Task<PagedResultDto<CM_ACCOUNT_KT_ENTITY>> CM_ACCOUNT_KT_Search (CM_ACCOUNT_KT_ENTITY input);
        Task<CM_ACCOUNT_KT_ENTITY> CM_ACCOUNT_KT_ById (string id);
    }
}
