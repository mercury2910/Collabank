using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Consts.RecordStatuss;
using Common.gAMSPro.Core.Authorization;
using Common.gAMSPro.Models.Dto;
using Core.gAMSPro;
using Core.gAMSPro.Consts;
using Core.gAMSPro.CoreModule.Utils;
using Core.gAMSPro.Utils;
using GSOFTcore.gAMSPro.Consts;
using GSOFTcore.gAMSPro.Dto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace Common.gAMSPro.Models
{
	[AbpAuthorize]
    public class ModelAppService : gAMSProCoreAppServiceBase, IModelAppService
    {
        private IRepository<CM_MODEL, string> modelRepository;
        private IRepository<CM_ALLCODE> allCodeRepository;
        private IRepository<CM_AUTH_STATUS, string> authStatusRepository;
        private IRepository<CM_CAR_TYPE, string> carTypeRepository;

        public ModelAppService(IRepository<CM_MODEL, string> modelRepository,
            IRepository<CM_ALLCODE> allCodeRepository,
            IRepository<CM_CAR_TYPE, string> carTypeRepository,
            IRepository<CM_AUTH_STATUS, string> authStatusRepository)
        {
            this.modelRepository = modelRepository;
            this.allCodeRepository = allCodeRepository;
            this.authStatusRepository = authStatusRepository;
            this.carTypeRepository = carTypeRepository;
        }

        #region Public Method

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Model, gAMSProCorePermissions.Action.Search)]

        public async Task<PagedResultDto<CM_MODEL_ENTITY>> CM_MODEL_Search(CM_MODEL_ENTITY input)
        {
            return await storeProcedureProvider.GetPagingData<CM_MODEL_ENTITY>(CommonStoreProcedureConsts.CM_MODEL_SEARCH, input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Model, gAMSProCorePermissions.Action.Create)]
        public async Task<InsertResult> CM_MODEL_Ins(CM_MODEL_ENTITY input)
        {
            SetAuditForInsert(input);
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_MODEL_INS, input)).FirstOrDefault();
            return result;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Model, gAMSProCorePermissions.Action.Update)]
        public async Task<InsertResult> CM_MODEL_Upd(CM_MODEL_ENTITY input)
        {
            SetAuditForUpdate(input);
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_MODEL_UPD, input)).FirstOrDefault();
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Model, gAMSProCorePermissions.Action.View)]

        public async Task<CM_MODEL_ENTITY> CM_MODEL_ById(string id)
        {
            return (await storeProcedureProvider.GetDataFromStoredProcedure<CM_MODEL_ENTITY>(CommonStoreProcedureConsts.CM_MODEL_BYID, new
            {
                MO_ID = id
            })).FirstOrDefault();
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Model, gAMSProCorePermissions.Action.Approve)]
        public async Task<CommonResult> CM_MODEL_App(string id, string currentUserName)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_MODEL_APP, new
                {
                    P_MO_ID = id,
                    P_AUTH_STATUS = ApproveStatusConsts.Approve,
                    P_CHECKER_ID = currentUserName,
                    P_APPROVE_DT = GetCurrentDateTime()
                })).FirstOrDefault();
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Model, gAMSProCorePermissions.Action.Delete)]
        public async Task<CommonResult> CM_MODEL_Del(string id)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_MODEL_DEL, new
                {
                    MO_ID = id
                })).FirstOrDefault();
        }

        #endregion

        #region Private Method

        #endregion


    }
}
