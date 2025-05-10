using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Consts.RecordStatuss;
using Common.gAMSPro.Core.Authorization;
using Common.gAMSPro.Models;
using Common.gAMSPro.SupplierTypes.Dto;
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

namespace Common.gAMSPro.SupplierTypes
{
	[AbpAuthorize]
    public class SupplierTypeAppService : gAMSProCoreAppServiceBase, ISupplierTypeAppService
    {
        private IRepository<CM_SUPPLIERTYPE, string> supplierTypeRepository;
        private IRepository<CM_ALLCODE> allCodeRepository;
        private IRepository<CM_AUTH_STATUS, string> authStatusRepository;

        public SupplierTypeAppService(IRepository<CM_SUPPLIERTYPE, string> supplierTypeRepository,
            IRepository<CM_ALLCODE> allCodeRepository,
            IRepository<CM_AUTH_STATUS, string> authStatusRepository)
        {
            this.supplierTypeRepository = supplierTypeRepository;
            this.allCodeRepository = allCodeRepository;
            this.authStatusRepository = authStatusRepository;
        }

        #region Public Method

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.SupplierType, gAMSProCorePermissions.Action.Search)]

        public async Task<PagedResultDto<CM_SUPPLIERTYPE_ENTITY>> CM_SUPPLIERTYPE_Search(CM_SUPPLIERTYPE_ENTITY input)
        {
            return await storeProcedureProvider.GetPagingData<CM_SUPPLIERTYPE_ENTITY>(CommonStoreProcedureConsts.CM_SUPPLIERTYPE_SEARCH, input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.SupplierType, gAMSProCorePermissions.Action.Create)]
        public async Task<InsertResult> CM_SUPPLIERTYPE_Ins(CM_SUPPLIERTYPE_ENTITY input)
        {
            SetAuditForInsert(input);
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_SUPPLIERTYPE_INS, input)).FirstOrDefault();
            return result;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.SupplierType, gAMSProCorePermissions.Action.Update)]
        public async Task<InsertResult> CM_SUPPLIERTYPE_Upd(CM_SUPPLIERTYPE_ENTITY input)
        {
            SetAuditForUpdate(input);
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_SUPPLIERTYPE_UPD, input)).FirstOrDefault();
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.SupplierType, gAMSProCorePermissions.Action.View)]

        public async Task<CM_SUPPLIERTYPE_ENTITY> CM_SUPPLIERTYPE_ById(string id)
        {
            var model = (await storeProcedureProvider.GetDataFromStoredProcedure<CM_SUPPLIERTYPE_ENTITY>(CommonStoreProcedureConsts.CM_SUPPLIERTYPE_BYID, new
            {
                SUP_TYPE_ID = id
            })).FirstOrDefault();

            return model;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.SupplierType, gAMSProCorePermissions.Action.Approve)]
        public async Task<CommonResult> CM_SUPPLIERTYPE_App(string id, string currentUserName)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_SUPPLIERTYPE_APP, new
                {
                    P_SUP_TYPE_ID = id,
                    P_AUTH_STATUS = ApproveStatusConsts.Approve,
                    P_CHECKER_ID = currentUserName,
                    P_APPROVE_DT = GetCurrentDateTime()
                })).FirstOrDefault();
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.SupplierType, gAMSProCorePermissions.Action.Delete)]
        public async Task<CommonResult> CM_SUPPLIERTYPE_Del(string id)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_SUPPLIERTYPE_DEL, new
                {
                    SUP_TYPE_ID = id
                })).FirstOrDefault();
        }

        #endregion

        #region Private Method


        #endregion


    }
}
