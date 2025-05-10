using Microsoft.AspNetCore.Mvc;
using Collateral.gAMSPro.Reports;
using System.Threading.Tasks;
using GSOFTcore.gAMSPro.Dto;
using Collateral.gAMSPro.Reports.Dto;

namespace Collateral.gAMSPro.Web.Controllers
{
    [Route("api/[controller]/[action]")]

    public class ReportController : CollateralControllerBase
    {
        private readonly IReportAppService _reportAppService;
        public ReportController(IReportAppService reportAppService)
        {
            _reportAppService = reportAppService;
        }

        [HttpGet]
        public Task<FileDto> GetExecRequestReport(ReportExecRequestFilter filter)
        {
            return _reportAppService.GetExecRequestReport(filter);
        }

        [HttpGet]
        public Task<FileDto> GetProductivityReport(ReportProductivityFilter filter)
        {
            return _reportAppService.GetProductivityReport(filter);
        }

        [HttpGet]
        public Task<FileDto> GetProductivityProportionReport(ReportProductivityProportionFilter filter)
        {
            return _reportAppService.GetProductivityProportionReport(filter);
        }

        [HttpGet]
        public Task<FileDto> GetSLAReport(ReportSLAFilter filter)
        {
            return _reportAppService.GetSLAReport(filter);
        }
    }
}
