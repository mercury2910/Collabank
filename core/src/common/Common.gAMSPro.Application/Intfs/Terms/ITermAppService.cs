using Abp.Application.Services.Dto;
using Common.gAMSPro.Intfs.Terms.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Common.gAMSPro.Intfs.Terms
{
    public interface ITermAppService
    {
        Task<PagedResultDto<CM_TERM_ENTITY>>CM_TERM_Search(CM_TERM_ENTITY input);
        Task<IDictionary<string, object>> CM_TERM_Ins(CM_TERM_ENTITY input);
        Task<IDictionary<string, object>> CM_TERM_Upd(CM_TERM_ENTITY input);
        Task<IDictionary<string, object>> CM_TERM_Del(string id);
        Task<IDictionary<string, object>> CM_TERM_App(string id, string currentUserName);
        Task<CM_TERM_ENTITY> CM_TERM_ById(string id);
        Task<PagedResultDto<CM_TERM_ENTITY>> CM_TERM_SearchParam(CM_TERM_ENTITY input);
    }
}
