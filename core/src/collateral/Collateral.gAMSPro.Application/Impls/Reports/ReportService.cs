using Collateral.gAMSPro.Reports.Dto;
using GSOFTcore.gAMSPro.Dto;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Reports
{
    public class ReportService : gAMSProCollateralAppServiceBase, IReportService
    {
        private readonly IExecRequestReportService _execRequestReportService;
        private readonly IProductivityReportService _productivityReportService;
        private readonly IProductivityProportionReportService _productivityProportionReportService;
        private ISLAReportService _slaReportService;
        public ReportService(
            IExecRequestReportService execRequestReportService, 
            IProductivityReportService productivityReportService, 
            IProductivityProportionReportService productivityProportionReportService,
            ISLAReportService slaReportService)
        {
            _execRequestReportService = execRequestReportService;
            _productivityReportService = productivityReportService;
            _productivityProportionReportService = productivityProportionReportService;
            _slaReportService = slaReportService;
        }

        public async Task<FileDto> GetExecRequestReport(ReportExecRequestFilter filter)
        {
            return await _execRequestReportService.GetExecRequestReport(filter);
        }

        public async Task<FileDto> GetProductivityReport(ReportProductivityFilter filter)
        {
            return await _productivityReportService.GetProductivityReport(filter);
        }

        public async Task<FileDto> GetProductivityProportionReport(ReportProductivityProportionFilter filter)
        {
            return await _productivityProportionReportService.GetProductivityProportionReport(filter);
        }

        public async Task<FileDto> GetSLAReport(ReportSLAFilter filter)
        {
            return await _slaReportService.GetSLAReport(filter);
        }
    }
}
