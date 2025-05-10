using Abp.Application.Services.Dto;
using Abp.Authorization;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Core.Authorization;
using Common.gAMSPro.Intfs.Terms;
using Common.gAMSPro.Intfs.Terms.Dto;
using Core.gAMSPro;
using GSOFTcore.gAMSPro.Consts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.gAMSPro.Impls.Terms
{
	[AbpAuthorize]
    public class TermAppService : gAMSProCoreAppServiceBase, ITermAppService
    {
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.CommonTerm, gAMSProCorePermissions.Action.Search)]

        public async Task<PagedResultDto<CM_TERM_ENTITY>> CM_TERM_Search(CM_TERM_ENTITY input)
        {
            var items = await storeProcedureProvider
                              .GetDataFromStoredProcedure<CM_TERM_ENTITY>(CommonStoreProcedureConsts.CM_TERM_SEARCH, input);

            return new PagedResultDto<CM_TERM_ENTITY>()
            {
                Items = items,
                TotalCount = items.FirstOrDefault()?.TotalCount ?? 0
            };
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.CommonTerm, gAMSProCorePermissions.Action.Create)]
        public async Task<IDictionary<string, object>> CM_TERM_Ins(CM_TERM_ENTITY input)
        {
            // input.CREATE_DT = System.DateTime.Now;
            var result = (await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.CM_TERM_INS, input));
            return result;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.CommonTerm, gAMSProCorePermissions.Action.Update)]
        public async Task<IDictionary<string, object>> CM_TERM_Upd(CM_TERM_ENTITY input)
        {
            SetAuditForUpdate(input);
            return (await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.CM_TERM_UPD, input));
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.CommonTerm, gAMSProCorePermissions.Action.View)]

        public async Task<CM_TERM_ENTITY> CM_TERM_ById(string id)
        {
            var projectList = await storeProcedureProvider
                .GetDataFromStoredProcedure<CM_TERM_ENTITY>(CommonStoreProcedureConsts.CM_TERM_BYID, new
                {
                    TERM_ID = id
                });
            return projectList.FirstOrDefault();
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.CommonTerm, gAMSProCorePermissions.Action.Approve)]
        public async Task<IDictionary<string, object>> CM_TERM_App(string id, string currentUserName)
        {
            return (await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.CM_TERM_APPR, new
                {
                    TERM_ID = id,
                    AUTH_STATUS = ApproveStatusConsts.Approve,
                    CHECKER_ID = currentUserName,
                    APPROVE_DT = GetCurrentDateTime()
                }));
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.CommonTerm, gAMSProCorePermissions.Action.Delete)]
        public async Task<IDictionary<string, object>> CM_TERM_Del(string id)
        {
            return (await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.CM_TERM_DEL, new
                {
                    TERM_ID = id
                }));
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.CommonTerm, gAMSProCorePermissions.Action.Search)]

        public async Task<PagedResultDto<CM_TERM_ENTITY>> CM_TERM_SearchParam (CM_TERM_ENTITY input)
        {
            return await storeProcedureProvider
                .GetPagingData<CM_TERM_ENTITY>(CommonStoreProcedureConsts.CM_TERM_SEARCHPARAM, input);
        }
    }
}
