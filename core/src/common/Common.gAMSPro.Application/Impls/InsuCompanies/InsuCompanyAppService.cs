using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Consts.RecordStatuss;
using Common.gAMSPro.Core.Authorization;
using Common.gAMSPro.InsuCompanies.Dto;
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

namespace Common.gAMSPro.InsuCompanies
{
	[AbpAuthorize]
    public class InsuCompanyAppService : gAMSProCoreAppServiceBase, IInsuCompanyAppService
    {
        private IRepository<CM_INSU_COMPANY, string> insuCompanyRepository;
        private IRepository<CM_ALLCODE> allCodeRepository;
        private IRepository<CM_AUTH_STATUS, string> authStatusRepository;

        public InsuCompanyAppService(IRepository<CM_INSU_COMPANY, string> insuCompanyRepository,
            IRepository<CM_ALLCODE> allCodeRepository,
            IRepository<CM_AUTH_STATUS, string> authStatusRepository)
        {
            this.insuCompanyRepository = insuCompanyRepository;
            this.allCodeRepository = allCodeRepository;
            this.authStatusRepository = authStatusRepository;
        }

        #region Public Method

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.InsuCompany, gAMSProCorePermissions.Action.Search)]

        public async Task<PagedResultDto<CM_INSU_COMPANY_ENTITY>> CM_INSU_COMPANY_Search(CM_INSU_COMPANY_ENTITY input)
        {
            return await storeProcedureProvider.GetPagingData<CM_INSU_COMPANY_ENTITY>(CommonStoreProcedureConsts.CM_INSU_COMPANY_SEARCH, input);
        }
        
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.InsuCompany, gAMSProCorePermissions.Action.Create)]
        public async Task<InsertResult> CM_INSU_COMPANY_Ins(CM_INSU_COMPANY_ENTITY input)
        {
            SetAuditForInsert(input);
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_INSU_COMPANY_INS, input)).FirstOrDefault();
            return result;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.InsuCompany, gAMSProCorePermissions.Action.Update)]
        public async Task<InsertResult> CM_INSU_COMPANY_Upd(CM_INSU_COMPANY_ENTITY input)
        {
            SetAuditForUpdate(input);
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_INSU_COMPANY_UPD, input)).FirstOrDefault();
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.InsuCompany, gAMSProCorePermissions.Action.View)]

        public async Task<CM_INSU_COMPANY_ENTITY> CM_INSU_COMPANY_ById(string id)
        {
            var model = (await storeProcedureProvider.GetDataFromStoredProcedure<CM_INSU_COMPANY_ENTITY>(CommonStoreProcedureConsts.CM_INSU_COMPANY_BYID, new
            {
                INSU_COMPANY_ID = id
            })).FirstOrDefault();

            return model;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.InsuCompany, gAMSProCorePermissions.Action.Approve)]
        public async Task<CommonResult> CM_INSU_COMPANY_App(string id, string currentUserName)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_INSU_COMPANY_APP, new
                {
                    P_INSU_COMPANY_ID = id,
                    P_AUTH_STATUS = ApproveStatusConsts.Approve,
                    P_CHECKER_ID = currentUserName,
                    P_APPROVE_DT = GetCurrentDateTime()
                })).FirstOrDefault();
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.InsuCompany, gAMSProCorePermissions.Action.Delete)]
        public async Task<CommonResult> CM_INSU_COMPANY_Del(string id)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_INSU_COMPANY_DEL, new
                {
                    INSU_COMPANY_ID = id
                })).FirstOrDefault();
        }

        #endregion

        #region Private Method

        #endregion
    }
}
