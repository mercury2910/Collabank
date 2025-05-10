using Collateral.gAMSPro.Charts.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Collateral.gAMSPro.Charts;
using System.Collections.Generic;

namespace Collateral.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]

    public class ChartController : CollateralControllerBase
    {
        private readonly IChartAppService _chartAppService;
        public ChartController(IChartAppService chartAppService)
        {
            _chartAppService = chartAppService;
        }

        [HttpGet]
        public Task<List<RequestColumnChartDto>> GetColumnChart(NumsRequestFilter chartFilter)
        {
            return _chartAppService.GetColumnChart(chartFilter);
        }

        [HttpGet]
        public Task<List<RequestTypePieChartDto>> GetPieChart(NumsRequestTypeFilter chartFilter)
        {
            return _chartAppService.GetPieChart(chartFilter);
        }
    }
}