using Common.gAMSPro.Intfs.Dashboard;
using Common.gAMSPro.Intfs.Dashboard.Dto;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Threading.Tasks;

namespace Common.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]
    public class DashboardController : CoreAmsProControllerBase
    {
        readonly IDashboardAppService dashboardAppService;

        public DashboardController(IDashboardAppService dashboardAppService)
        {
            this.dashboardAppService = dashboardAppService;
        }

        [HttpPost]
        public async Task<DataSet> GetDashboardData([FromBody] DashboarDto input)
        {
            return await this.dashboardAppService.GetDashboardData(input);
        }

        [HttpPost]
        public async Task<List<InvestChartDto>> GetInvestTable([FromBody] IDictionary<string, object> parameters)
        {
            return await this.dashboardAppService.GetInvestTable(parameters);
        }

        [HttpPost] 
        public async Task<IDictionary<string, object>> GetValue_Dashboard_01(string userLogin, string toDay)
        {
            return await dashboardAppService.GetValue_Dashboard_01(userLogin,toDay);
        }
        [HttpPost]
        public async Task<List<DASBOARD_02>> GetValue_Dashboard_02(string userLogin, string toDay)
        {
            return await dashboardAppService.GetValue_Dashboard_02(userLogin, toDay);
        }
        [HttpPost]
        public async Task<IDictionary<string, object>> GetValue_Dashboard_03(string userLogin, string toDay)
        {
            return await dashboardAppService.GetValue_Dashboard_03(userLogin, toDay);
        }
        [HttpPost]
        public async Task<List<DASBOARD_05>> GetValue_Dashboard_05(string userLogin, string toDay)
        {
            return await dashboardAppService.GetValue_Dashboard_05(userLogin, toDay);
        }
        [HttpPost]
        public async Task<List<DASBOARD_06>> GetValue_Dashboard_06(string userLogin, string toDay)
        {
            return await dashboardAppService.GetValue_Dashboard_06(userLogin, toDay);
        }
    }
}
