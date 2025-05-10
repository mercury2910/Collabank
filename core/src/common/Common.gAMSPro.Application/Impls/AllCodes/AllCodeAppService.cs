using Abp.Application.Services.Dto;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Common.gAMSPro.AllCodes.Dto;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Core.Authorization;
using Common.gAMSPro.Models;
using Core.gAMSPro;
using Core.gAMSPro.Utils;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace Common.gAMSPro.AllCodes
{
	[AbpAuthorize]
    public class AllCodeAppService : gAMSProCoreAppServiceBase, IAllCodeAppService
    {
        readonly IRepository<CM_ALLCODE> allCodeRepository;

        public AllCodeAppService(IRepository<CM_ALLCODE> allCodeRepository)
        {
            this.allCodeRepository = allCodeRepository;
        }

        public async Task<List<CM_ALLCODE_ENTITY>> CM_ALLCODE_GetByCDNAME(string cdName, string cdType)
        {
            var result = await storeProcedureProvider.GetDataFromStoredProcedure<CM_ALLCODE_ENTITY>(CommonStoreProcedureConsts.CM_ALLCODE_GETBYCDNAME,
                new
                {
                    CD_NAME = cdName,
                    CDTYPE = cdType
                });
            return result;
        }

        public async Task<PagedResultDto<CM_ALLCODE_ENTITY>> CM_ALLCODE_Search(CM_ALLCODE_ENTITY input)
        {
            return await storeProcedureProvider.GetPagingData<CM_ALLCODE_ENTITY>(CommonStoreProcedureConsts.CM_ALLCODE_SEARCH, input);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.AllCode, gAMSProCorePermissions.Action.Create)]
        public async Task<InsertResult> CM_ALLCODE_Ins(CM_ALLCODE_ENTITY input)
        {
            var result = (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_ALLCODE_INS, input)).FirstOrDefault();
            return result;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.AllCode, gAMSProCorePermissions.Action.Update)]
        public async Task<InsertResult> CM_ALLCODE_Upd(CM_ALLCODE_ENTITY input)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<InsertResult>(CommonStoreProcedureConsts.CM_ALLCODE_UPD, input)).FirstOrDefault();
        }
        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.AllCode, gAMSProCorePermissions.Action.View)]
        public async Task<CM_ALLCODE_ENTITY> CM_ALLCODE_ById(int id)
        {
            var model = (await storeProcedureProvider.GetDataFromStoredProcedure<CM_ALLCODE>(CommonStoreProcedureConsts.CM_ALLCODE_BYID, new
            {
                ALL_CODE_ID = id
            })).FirstOrDefault();
            if (model == null)
            {
                return null;
            }
            var input = ObjectMapper.Map<CM_ALLCODE_ENTITY>(model);
            input.Id = id;
            return input;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.AllCode, gAMSProCorePermissions.Action.Delete)]
        public async Task<CommonResult> CM_ALLCODE_Del(int id)
        {
            return (await storeProcedureProvider
                .GetDataFromStoredProcedure<CommonResult>(CommonStoreProcedureConsts.CM_ALLCODE_DEL, new
                {
                    ALL_CODE_ID = id
                })).FirstOrDefault();
        }

    }
}
