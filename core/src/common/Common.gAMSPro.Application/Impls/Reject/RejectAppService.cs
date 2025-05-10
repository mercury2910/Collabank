using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Linq.Extensions;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Consts.RecordStatuss;
using Common.gAMSPro.Core.Authorization;
using Common.gAMSPro.Models;
using Common.gAMSPro.Reject.Dto;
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

namespace Common.gAMSPro.Reject
{
    public class RejectAppService : gAMSProCoreAppServiceBase, IRejectAppService
    {
        private IRepository<CM_REGION, string> regionRepository;
        private IRepository<CM_ALLCODE> allCodeRepository;
        private IRepository<CM_AUTH_STATUS, string> authStatusRepository;

        public RejectAppService(IRepository<CM_REGION, string> regionRepository,
                                IRepository<CM_ALLCODE> allCodeRepository,
                                IRepository<CM_AUTH_STATUS, string> authStatusRepository)
        {
            this.regionRepository = regionRepository;
            this.allCodeRepository = allCodeRepository;
            this.authStatusRepository = authStatusRepository;
        }

        #region Public Method


        public async Task<PagedResultDto<CM_REJECT_LOG_ENTITY>> CM_REJECT_LOG_Search(CM_REJECT_LOG_ENTITY input)
        {
            return await storeProcedureProvider.GetPagingData<CM_REJECT_LOG_ENTITY>(CommonStoreProcedureConsts.CM_REJECT_LOG_SEARCH, input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Region, gAMSProCorePermissions.Action.Create)]
        public async Task<InsertResult> CM_REJECT_LOG_Ins(CM_REJECT_LOG_ENTITY input)
        {
            //SetAuditForInsert(input);
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_REJECT_LOG_INS, input)).FirstOrDefault();
            return result;
        }


        public async Task<CM_REJECT_LOG_ENTITY> CM_REJECT_LOG_ById(string trn_id,string stage)
        {
            var model = (await storeProcedureProvider.GetDataFromStoredProcedure<CM_REJECT_LOG_ENTITY>(CommonStoreProcedureConsts.CM_REJECT_LOG_ByID, new
            {
                TRN_ID = trn_id,
                STAGE= stage
            })).FirstOrDefault();

            return model;
        }

     

        #endregion

        #region Private Method

        #endregion

    }
}
