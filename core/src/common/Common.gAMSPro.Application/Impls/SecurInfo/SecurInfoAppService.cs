using Abp.Application.Services.Dto;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Core.Authorization;
using Common.gAMSPro.Intfs.SecurInfo;
using Common.gAMSPro.Intfs.SecurInfo.Dto;
using Core.gAMSPro;
using GSOFTcore.gAMSPro.Consts;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace Common.gAMSPro.Impls.SecurInfo
{
    public class SecurInfoAppService : gAMSProCoreAppServiceBase, ISecurInfoAppService
    {
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.SecurInfo, gAMSProCorePermissions.Action.Create)]
        public async Task<IDictionary<string, object>> CM_SECUR_INFO_Ins(CM_SECUR_INFO_ENTITY input)
        {
            return await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.CM_SECUR_INFO_Ins, input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.SecurInfo, gAMSProCorePermissions.Action.Update)]
        public async Task<IDictionary<string, object>> CM_SECUR_INFO_Upd(CM_SECUR_INFO_ENTITY input)
        {
            return await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.CM_SECUR_INFO_Upd, input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.SecurInfo, gAMSProCorePermissions.Action.Delete)]
        public async Task<IDictionary<string, object>> CM_SECUR_INFO_Del(string id)
        {
            return await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.CM_SECUR_INFO_Del, new
                { 
                    SECUR_INFO_ID = id
                });
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.SecurInfo, gAMSProCorePermissions.Action.Approve)]
        public async Task<IDictionary<string, object>> CM_SECUR_INFO_Appr(string id, string currentUserName)
        {
            return await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.CM_SECUR_INFO_Appr, new
                {
                    SECUR_INFO_ID = id,
                    CHECKER_ID = currentUserName,
                    APPROVE_DT = GetCurrentDateTime(),
                    AUTH_STATUS = ApproveStatusConsts.Approve
                });
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.SecurInfo, gAMSProCorePermissions.Action.Search)]

        public async Task<PagedResultDto<CM_SECUR_INFO_ENTITY>> CM_SECUR_INFO_Search(CM_SECUR_INFO_ENTITY input)
        {
            return await storeProcedureProvider
                .GetPagingData<CM_SECUR_INFO_ENTITY>(CommonStoreProcedureConsts.CM_SECUR_INFO_Search, input);
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.SecurInfo, gAMSProCorePermissions.Action.View)]

        public async Task<CM_SECUR_INFO_ENTITY> CM_SECUR_INFO_ById(string id)
        {
            return (await storeProcedureProvider
                 .GetDataFromStoredProcedure<CM_SECUR_INFO_ENTITY>(CommonStoreProcedureConsts.CM_SECUR_INFO_ById, new
                 {
                     SECUR_INFO_ID = id
                 })).FirstOrDefault();
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.SecurInfo, gAMSProCorePermissions.Action.Search)]

        public async Task<List<CM_SECUR_INFO_ENTITY>> CM_SECUR_INFO_List()
        {
            return await storeProcedureProvider
                .GetDataFromStoredProcedure<CM_SECUR_INFO_ENTITY>(CommonStoreProcedureConsts.CM_SECUR_INFO_List, null);
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.SecurInfo, gAMSProCorePermissions.Action.Search)]

        public async Task<List<CM_SECUR_INFO_ENTITY>> CM_SECUR_INFO_ListAvailable()
        {
            return await storeProcedureProvider
                .GetDataFromStoredProcedure<CM_SECUR_INFO_ENTITY>(CommonStoreProcedureConsts.CM_SECUR_INFO_ListAvailable, null);
        }
    }
}
