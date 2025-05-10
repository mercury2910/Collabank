using Common.gAMSPro.Consts;
using Common.gAMSPro.CoreModule.Helper;
using Common.gAMSPro.Intfs.Dashboard;
using Common.gAMSPro.Intfs.Dashboard.Dto;
using Core.gAMSPro;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace Common.gAMSPro.Impls.Dashboard
{
    public class DashboardAppService : gAMSProCoreAppServiceBase, IDashboardAppService
    {
        public async Task<DataSet> GetDashboardData(DashboarDto dashboardDto)
        {
            return await storeProcedureProvider.GetMultiDataFromStoredProcedure(dashboardDto.ProcName, dashboardDto.Parameters);
        }

        public async Task<List<InvestChartDto>> GetInvestTable(IDictionary<string, object> parameters)
        {
            return await storeProcedureProvider.GetDataFromStoredProcedure<InvestChartDto>("DAB_INVEST_TABLE", DataTableHelper.GetReportParametersFromDic(parameters));
        }

        //TienLee 21/01/2022
        public async Task<IDictionary<string, object>> GetValue_Dashboard_01(string useLogin, string toDay)
        {
            return await storeProcedureProvider.GetResultValueFromStore(CommonStoreProcedureConsts.DASH_BOARD_01_SUMARY_REMAIN, new {
                USER_LOGIN = useLogin,
                TODATE = toDay
            });
        }
        public async Task<List<DASBOARD_02>> GetValue_Dashboard_02(string useLogin, string toDay)
        {
            return await storeProcedureProvider.GetDataFromStoredProcedure<DASBOARD_02>(CommonStoreProcedureConsts.DASH_BOARD_02_COST_CENTER_GROUP, new
            {
                USER_LOGIN = useLogin,
                TODATE = toDay
            });
        }
        public async Task<IDictionary<string, object>> GetValue_Dashboard_03(string useLogin, string toDay)
        {
            return await storeProcedureProvider.GetResultValueFromStore(CommonStoreProcedureConsts.DASH_BOARD_03_RATING_BY_BRANCH_CODE, new
            {
                USER_LOGIN = useLogin,
                TODATE = toDay
            });
        }
        public async Task<List<DASBOARD_05>> GetValue_Dashboard_05(string useLogin, string toDay)
        {
            return await storeProcedureProvider.GetDataFromStoredProcedure<DASBOARD_05>(CommonStoreProcedureConsts.DASH_BOARD_05_SUMARY_BY_GROUP_CODE, new
            {
                USER_LOGIN = useLogin,
                TODATE = toDay
            });
        }
        public async Task<List<DASBOARD_06>> GetValue_Dashboard_06(string useLogin, string toDay)
        {
            return await storeProcedureProvider.GetDataFromStoredProcedure<DASBOARD_06>(CommonStoreProcedureConsts.DASH_BOARD_06_NBV_OF_DEP, new
            {
                USER_LOGIN = useLogin,
                TODATE = toDay
            });
        }
    }
}
