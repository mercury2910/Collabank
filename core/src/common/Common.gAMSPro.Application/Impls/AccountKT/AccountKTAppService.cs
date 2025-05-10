using Core.gAMSPro;
using System.Collections.Generic;
using System.Threading.Tasks;
using Common.gAMSPro.Intfs.AccountKT.Dto;
using Common.gAMSPro.Intfs.AccountKT;
using Abp.Application.Services.Dto;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Core.Authorization;
using Common.gAMSPro.Authorization;
using GSOFTcore.gAMSPro.Consts;
using System.Linq;

namespace Common.gAMSPro.Impls.AccountKT
{
    public class AccountKTAppService : gAMSProCoreAppServiceBase, IAccountKTAppService
    {
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.AccountKT, gAMSProCorePermissions.Action.Create)]
        public async Task<IDictionary<string, object>> CM_ACCOUNT_KT_Ins (CM_ACCOUNT_KT_ENTITY input)
        {
            return await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.CM_ACCOUNT_KT_Ins, input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.AccountKT, gAMSProCorePermissions.Action.Approve)]
        public async Task<IDictionary<string, object>> CM_ACCOUNT_KT_Appr(string id, string currentUserName)
        {
            return await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.CM_ACCOUNT_KT_Appr, new
                { 
                    ACCOUNT_KT_ID = id,
                    CHECKER_ID = currentUserName,
                    APPROVE_DT = GetCurrentDateTime(),
                    AUTH_STATUS = ApproveStatusConsts.Approve
                });
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.AccountKT, gAMSProCorePermissions.Action.Update)]
        public async Task<IDictionary<string, object>> CM_ACCOUNT_KT_Upd(CM_ACCOUNT_KT_ENTITY input)
        {
            return await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.CM_ACCOUNT_KT_Upd, input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.AccountKT, gAMSProCorePermissions.Action.Delete)]
        public async Task<IDictionary<string, object>> CM_ACCOUNT_KT_Del(string id)
        {
            return await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.CM_ACCOUNT_KT_Del, new
                { 
                    ACCOUNT_KT_ID = id
                });
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.AccountKT, gAMSProCorePermissions.Action.Search)]
        public async Task<PagedResultDto<CM_ACCOUNT_KT_ENTITY>> CM_ACCOUNT_KT_Search(CM_ACCOUNT_KT_ENTITY input)
        {
            return await storeProcedureProvider
                .GetPagingData<CM_ACCOUNT_KT_ENTITY>(CommonStoreProcedureConsts.CM_ACCOUNT_KT_Search, input);
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.AccountKT, gAMSProCorePermissions.Action.View)]

        public async Task<CM_ACCOUNT_KT_ENTITY> CM_ACCOUNT_KT_ById(string id)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CM_ACCOUNT_KT_ENTITY>(CommonStoreProcedureConsts.CM_ACCOUNT_KT_ById, new
                {
                    ACCOUNT_KT_ID = id
                })).FirstOrDefault();
        }
    }
}
