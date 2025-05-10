using Abp.Application.Services.Dto;
using Abp.Authorization;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Consts;
using Common.gAMSPro.Core.Authorization;
using Common.gAMSPro.Intfs.Area;
using Common.gAMSPro.Intfs.Area.Dto;
using Core.gAMSPro;
using GSOFTcore.gAMSPro.Consts;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
namespace Common.gAMSPro.Impls.Area
{
    public class AreaAppService : gAMSProCoreAppServiceBase, IAreaAppService
    {
        public async Task<IDictionary<string, object>> AREAS_App(string id, string currentUserName)
        {
            return (await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.Area_App, new
                {
                    @P_AREA_ID = id,
                    @P_AUTH_STATUS = ApproveStatusConsts.Approve,
                    @P_CHECKER_ID = currentUserName,
                    @P_APPROVE_DT = GetCurrentDateTime()
                }));
        }

        public async Task<CM_AREAS_ENTITY> AREAS_ById(string id)
        {
            var result = await storeProcedureProvider.GetDataFromStoredProcedure<CM_AREAS_ENTITY>(CommonStoreProcedureConsts.Area_ById, new { @AREA_ID = id });
            return result.FirstOrDefault();
        }

        public async Task<IDictionary<string, object>> AREAS_Del(string id)
        {
            return (await storeProcedureProvider
                 .GetResultValueFromStore(CommonStoreProcedureConsts.Area_Del, new
                 {
                     @AREA_ID = id
                 }));
        }

        public async Task<PagedResultDto<CM_AREAS_ENTITY>> AREAS_Search(CM_AREAS_ENTITY input)
        {
            var data = await storeProcedureProvider.GetDataFromStoredProcedure<CM_AREAS_ENTITY>(CommonStoreProcedureConsts.Area_Search, new
            {
                @p_AREA_ID = input.AREA_ID,
                @p_AREA_CODE = input.AREA_CODE,
                @p_AREA_NAME = input.AREA_NAME,
                @p_NOTES = input.NOTES,
                @p_RECORD_STATUS = input.RECORD_STATUS,
                @p_MAKER_ID = input.MAKER_ID,
                @p_CREATE_DT = input.CREATE_DT,
                @p_AUTH_STATUS = input.AUTH_STATUS,
                @p_CHECKER_ID = input.CHECKER_ID,
                @p_APPROVE_DT = input.APPROVE_DT,

            });
            return new PagedResultDto<CM_AREAS_ENTITY>()
            {
                Items = data,
                TotalCount = data.Count(),
            };
        }

        public async Task<IDictionary<string, object>> AREAS_Ins(CM_AREAS_ENTITY input)
        {
            input.CREATE_DT = System.DateTime.Now;
            var result = (await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.Area_Ins, new
                {
                    @AREA_CODE = input.AREA_CODE,
                    @AREA_NAME=input.AREA_NAME,
                    @NOTES = input.NOTES,
                    @RECORD_STATUS = input.RECORD_STATUS,
                    @MAKER_ID = input.MAKER_ID,
                    @CREATE_DT = input.CREATE_DT,
                    @AUTH_STATUS = input.AUTH_STATUS,
                    @CHECKER_ID = input.CHECKER_ID,
                    @APPROVE_DT = input.APPROVE_DT
                }));
            return result;
        }
        public async Task<IDictionary<string, object>> AREAS_Upd(CM_AREAS_ENTITY input)
        {
            SetAuditForUpdate(input);
            return (await storeProcedureProvider
                .GetResultValueFromStore(CommonStoreProcedureConsts.Area_Upd, input));
        }
    }
}
