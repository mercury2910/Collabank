using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Consts.RecordStatuss;
using Common.gAMSPro.Core.Authorization;
using Common.gAMSPro.TlUsers.Dto;
using Common.gAMSPro.Models;
using Core.gAMSPro;
using Core.gAMSPro.CoreModule.Utils;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Consts;
using GSOFTcore.gAMSPro.Dto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using System.Collections.Generic;
using Abp.Authorization;

namespace Common.gAMSPro.TlUsers
{
	[AbpAuthorize]
    public class TlUserAppService : gAMSProCoreAppServiceBase, ITlUserAppService
    {

        public TlUserAppService()
        {
        }

        #region Public Method

        public async Task<PagedResultDto<TL_USER_ENTITY>> TL_USER_Search(TL_USER_ENTITY input)
        {
            var a =  await storeProcedureProvider.GetPagingData<TL_USER_ENTITY>(CommonStoreProcedureConsts.TL_USER_SEARCH, input);
            return a;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.TlUser, gAMSProCorePermissions.Action.Create)]
        public async Task<IDictionary<string, object>> TL_USER_Ins(TL_USER_ENTITY input)
        {
            SetAuditForInsert(input);
            return (await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.TL_USER_INS, input));
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.TlUser, gAMSProCorePermissions.Action.Update)]
        public async Task<IDictionary<string, object>> TL_USER_Upd(TL_USER_ENTITY input)
        {
            SetAuditForUpdate(input);
            return (await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.TL_USER_UPD, input));
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.TlUser, gAMSProCorePermissions.Action.View)]


        public async Task<TL_USER_ENTITY> TL_USER_ById(string id)
        {
            var model = (await storeProcedureProvider.GetDataFromStoredProcedure<TL_USER_ENTITY>(CommonStoreProcedureConsts.TL_USER_BYID, new
            {
                USER_ID = id
            })).FirstOrDefault();

            return model;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.TlUser, gAMSProCorePermissions.Action.Approve)]
        public async Task<IDictionary<string, object>> TL_USER_App(string id, string currentUserName)
        {
            return (await storeProcedureProvider
                                .GetResultValueFromStore(CommonStoreProcedureConsts.TL_USER_APP, new
                                {
                                    USER_ID = id,
                                    CHECKER_ID = currentUserName,
                                    AUTH_STATUS = ApproveStatusConsts.Approve,
                                    APPROVE_DT = GetCurrentDateTime()
                                }));
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.TlUser, gAMSProCorePermissions.Action.Delete)]
        public async Task<IDictionary<string, object>> TL_USER_Del(string id)
        {
            return (await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.TL_USER_UPD, new
                {
                    USER_ID = id
                }));
        }

        public async Task<PagedResultDto<TL_USER_ENTITY>> TLUSER_MANAGER_SEARCH(TL_USER_ENTITY input)
        {
            var a = await storeProcedureProvider.GetPagingData<TL_USER_ENTITY>(CommonStoreProcedureConsts.TLUSER_MANAGER_SEARCH, input);
            return a;
        }

        public async Task<PagedResultDto<TL_USER_ENTITY>> TL_USER_REPORT_SEARCH(TL_USER_ENTITY input)
        {
            return await storeProcedureProvider.GetPagingData<TL_USER_ENTITY>(CommonStoreProcedureConsts.TL_USER_REPORT_SEARCH, input);
        }

        #endregion

        #region Private Method

        #endregion


    }
}
