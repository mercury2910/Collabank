using System;
using System.Collections.Generic;
using System.Text;
using Common.gAMSPro.Intfs.SecurInfo.Dto;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;

namespace Common.gAMSPro.Intfs.SecurInfo
{
    public interface ISecurInfoAppService
    {
        Task<IDictionary<string, object>> CM_SECUR_INFO_Ins(CM_SECUR_INFO_ENTITY input);
        Task<IDictionary<string, object>> CM_SECUR_INFO_Upd(CM_SECUR_INFO_ENTITY input);
        Task<IDictionary<string, object>> CM_SECUR_INFO_Del(string id);
        Task<IDictionary<string, object>> CM_SECUR_INFO_Appr(string id, string currentUserName);
        Task<PagedResultDto<CM_SECUR_INFO_ENTITY>> CM_SECUR_INFO_Search(CM_SECUR_INFO_ENTITY input);
        Task<CM_SECUR_INFO_ENTITY> CM_SECUR_INFO_ById(string id);
        Task<List<CM_SECUR_INFO_ENTITY>> CM_SECUR_INFO_ListAvailable();
        Task<List<CM_SECUR_INFO_ENTITY>> CM_SECUR_INFO_List();
    }
}
