using Abp.Application.Services.Dto;
using Common.gAMSPro.Intfs.Area.Dto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Common.gAMSPro.Intfs.Area
{
    public interface IAreaAppService
    {
        Task<PagedResultDto<CM_AREAS_ENTITY>> AREAS_Search(CM_AREAS_ENTITY input);
        Task<CM_AREAS_ENTITY> AREAS_ById(string id);
        Task<IDictionary<string, object>> AREAS_Ins(CM_AREAS_ENTITY input);
        Task<IDictionary<string, object>> AREAS_Del(string id);
        Task<IDictionary<string, object>> AREAS_Upd(CM_AREAS_ENTITY input);
        Task<IDictionary<string, object>> AREAS_App(string id, string currentUserName);
    }
}
