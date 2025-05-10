using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Consts.RecordStatuss;
using Common.gAMSPro.Core.Authorization;
using Common.gAMSPro.Intfs.Manager.Dto;
using Common.gAMSPro.Models;
using Common.gAMSPro.Regions.Dto;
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

namespace Common.gAMSPro.Regions
{
	[AbpAuthorize]
    public class RegionAppService : gAMSProCoreAppServiceBase, IRegionAppService
    {
        private IRepository<CM_REGION, string> regionRepository;
        private IRepository<CM_ALLCODE> allCodeRepository;
        private IRepository<CM_AUTH_STATUS, string> authStatusRepository;

        public RegionAppService(IRepository<CM_REGION, string> regionRepository,
                                IRepository<CM_ALLCODE> allCodeRepository,
                                IRepository<CM_AUTH_STATUS, string> authStatusRepository)
        {
            this.regionRepository = regionRepository;
            this.allCodeRepository = allCodeRepository;
            this.authStatusRepository = authStatusRepository;
        }

        #region Public Method


        public async Task<PagedResultDto<CM_REGION_ENTITY>> CM_REGION_Search(CM_REGION_ENTITY input)
        {
            return await storeProcedureProvider.GetPagingData<CM_REGION_ENTITY>(CommonStoreProcedureConsts.CM_REGIONS_SEARCH, input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Region, gAMSProCorePermissions.Action.Create)]
        public async Task<InsertResult> CM_REGION_Ins(CM_REGION_ENTITY input)
        {
            SetAuditForInsert(input);
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_REGION_INS, input)).FirstOrDefault();
            return result;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Region, gAMSProCorePermissions.Action.Update)]
        public async Task<InsertResult> CM_REGION_Upd(CM_REGION_ENTITY input)
        {
            SetAuditForUpdate(input);
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_REGION_UPD, input)).FirstOrDefault();
        }

        public async Task<CM_REGION_ENTITY> CM_REGION_ById(string id)
        {
            var model = (await storeProcedureProvider.GetDataFromStoredProcedure<CM_REGION_ENTITY>(CommonStoreProcedureConsts.CM_REGION_BYID, new
            {
                REGION_ID = id
            })).FirstOrDefault();

            if (model != null)
            {
                model.CmManagerEntity = await storeProcedureProvider.GetDataFromStoredProcedure<CM_MANAGER_REGION_ENTITY>(CommonStoreProcedureConsts.CM_MANAGER_REGION_ById, new
                {
                    REGION_ID = id
                });
            }

            return model;
        }

        public async Task<CM_REGION_ENTITY> CM_REGION_DISPLAY_ById(string id)
        {
            var model = (await storeProcedureProvider.GetDataFromStoredProcedure<CM_REGION_ENTITY>(CommonStoreProcedureConsts.CM_REGION_BYID, new
            {
                REGION_ID = id
            })).FirstOrDefault();

            if (model != null)
            {
                model.CmManagerEntity = await storeProcedureProvider.GetDataFromStoredProcedure<CM_MANAGER_REGION_ENTITY>(CommonStoreProcedureConsts.CM_MANAGER_REGION_DISPLAY_ById, new
                {
                    REGION_ID = id
                });
            }

            return model;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Region, gAMSProCorePermissions.Action.Approve)]
        public async Task<CommonResult> CM_REGION_App(string id, string currentUserName)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_REGION_APP, new
                {
                    P_REGION_ID = id,
                    P_AUTH_STATUS = ApproveStatusConsts.Approve,
                    P_CHECKER_ID = currentUserName,
                    P_APPROVE_DT = GetCurrentDateTime()
                })).FirstOrDefault();
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Region, gAMSProCorePermissions.Action.Delete)]
        public async Task<CommonResult> CM_REGION_Del(string id)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_REGION_DEL, new
                {
                    REGION_ID = id
                })).FirstOrDefault();
        }

        public async Task<PagedResultDto<CM_MANAGER_REGION_ENTITY>> CM_MANAGER_Search(CM_MANAGER_REGION_ENTITY input)
        {
            var a = await storeProcedureProvider.GetPagingData<CM_MANAGER_REGION_ENTITY>(CommonStoreProcedureConsts.CM_MANAGER_REGION_Search, input);
            return a;
        }
        public async Task<PagedResultDto<CM_REGION_ENTITY>> CM_REGION_User_Search(CM_REGION_ENTITY input)
        {
            var a = await storeProcedureProvider.GetPagingData<CM_REGION_ENTITY>(CommonStoreProcedureConsts.CM_REGION_User_Search, input);
            return a;
        }
        #endregion

        #region Private Method

        #endregion

    }
}
