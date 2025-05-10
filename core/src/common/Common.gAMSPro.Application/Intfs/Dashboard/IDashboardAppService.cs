using Abp.Application.Services;
using Common.gAMSPro.Intfs.Dashboard.Dto;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace Common.gAMSPro.Intfs.Dashboard
{
    public interface IDashboardAppService : IApplicationService
    {
        Task<DataSet> GetDashboardData(DashboarDto dashboardDto);
        Task<List<InvestChartDto>> GetInvestTable(IDictionary<string, object> parameters);

        //TienLee 21/01/2022
        Task<IDictionary<string, object>> GetValue_Dashboard_01(string userLogin, string toDay);
        Task<List<DASBOARD_05>> GetValue_Dashboard_05(string userLogin, string toDay);
        Task<IDictionary<string, object>> GetValue_Dashboard_03(string userLogin, string toDay);
        Task<List<DASBOARD_02>> GetValue_Dashboard_02(string userLogin, string toDay);
        Task<List<DASBOARD_06>> GetValue_Dashboard_06(string userLogin, string toDay);
    }
}
