using Abp.Application.Services.Dto;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Core.Authorization;
using Common.gAMSPro.CoreModule.Consts;
using Common.gAMSPro.Intfs.Khoi;
using Common.gAMSPro.Khois.Dto;
using Core.gAMSPro;
using Core.gAMSPro.CoreModule.Utils;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Consts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;



namespace Common.gAMSPro.Impls.Khoi
{
    public class KhoiAppService : gAMSProCoreAppServiceBase, IKhoiAppService
    {
        public KhoiAppService()
        {
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, KhoiConsts.KHOI, gAMSProCorePermissions.Action.Approve)]
        public async Task<CommonResult> CM_KHOI_App(string id, string currentUserName)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_KHOI_APP, new
                {
                    P_KHOI_ID = id,
                    P_AUTH_STATUS = ApproveStatusConsts.Approve,
                    P_CHECKER_ID = currentUserName,
                    P_APPROVE_DT = GetCurrentDateTime()
                })).FirstOrDefault();
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, KhoiConsts.KHOI, gAMSProCorePermissions.Action.View)]

        public async Task<CM_KHOI_ENTITY> CM_KHOI_ById(string id)
        {
            CM_KHOI_ENTITY model = new CM_KHOI_ENTITY();
            await storeProcedureProvider.GetMultiData2(CommonStoreProcedureConsts.CM_KHOI_BYID, new { P_KHOI_ID = id }, (result) =>
            {
                model = result.Read<CM_KHOI_ENTITY>().FirstOrDefault();
                model.CM_KHOI_DTs = result.Read<CM_KHOI_DT_ENTITY>().ToList();
                return true;
            });
            return model;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, KhoiConsts.KHOI, gAMSProCorePermissions.Action.Delete)]
        public async Task<CommonResult> CM_KHOI_Del(string id)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_KHOI_DEL, new
                {
                    P_KHOI_ID = id
                })).FirstOrDefault();
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, KhoiConsts.KHOI, gAMSProCorePermissions.Action.Create)]
        public async Task<InsertResult> CM_KHOI_Ins(CM_KHOI_ENTITY input)
        {
            input.CM_KHOI_XML = XmlHelper.ToXmlFromList(input.CM_KHOI_DTs);
            input.CREATE_DT = System.DateTime.Now;
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_KHOI_INS, input)).FirstOrDefault();
            return result;
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, KhoiConsts.KHOI, gAMSProCorePermissions.Action.Search)]

        public async Task<PagedResultDto<CM_KHOI_ENTITY>> CM_KHOI_Search(CM_KHOI_ENTITY input)
        {
            return await storeProcedureProvider.GetPagingData<CM_KHOI_ENTITY>(CommonStoreProcedureConsts.CM_KHOI_SEARCH, input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, KhoiConsts.KHOI, gAMSProCorePermissions.Action.Update)]
        public async Task<InsertResult> CM_KHOI_Upd(CM_KHOI_ENTITY input)
        {
            SetAuditForUpdate(input);
            input.CM_KHOI_XML = XmlHelper.ToXmlFromList(input.CM_KHOI_DTs);
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_KHOI_UPD, input)).FirstOrDefault();
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, KhoiConsts.KHOI, gAMSProCorePermissions.Action.Search)]

        public async Task<PagedResultDto<CM_KHOI_DT_ENTITY>> CM_KHOI_DT_Search(CM_KHOI_DT_ENTITY input)
        {
            try
            {
                var result = await storeProcedureProvider.GetPagingData<CM_KHOI_DT_ENTITY>(CommonStoreProcedureConsts.CM_KHOI_DT_SEARCH, input);
                return result;

            }
            catch (Exception e)
            {
                return null;
            }
            //return null;
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, KhoiConsts.KHOI, gAMSProCorePermissions.Action.Search)]

        public async Task<List<CM_KHOI_ENTITY>> CM_KHOI_Lst()
        {
            return await storeProcedureProvider
                  .GetDataFromStoredProcedure<CM_KHOI_ENTITY>(CommonStoreProcedureConsts.CM_KHOI_LST, null);
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, KhoiConsts.KHOI, gAMSProCorePermissions.Action.Search)]

        public async Task<List<CM_KHOI_DT_ENTITY>> CM_KHOI_DT_Lst()
        {
            return await storeProcedureProvider
                  .GetDataFromStoredProcedure<CM_KHOI_DT_ENTITY>(CommonStoreProcedureConsts.CM_KHOI_DT_LST, null);
        }
    }
}
