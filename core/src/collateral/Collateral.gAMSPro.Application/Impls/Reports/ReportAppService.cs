using Collateral.gAMSPro.Reports.Dto;
using Common.gAMSPro.Authorization;
using Common.gAMSPro.Core.Authorization;
using GSOFTcore.gAMSPro.Dto;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Reports
{
    public class ReportAppService : gAMSProCollateralAppServiceBase, IReportAppService
    {
        private IReportService _reportService;

        public ReportAppService(IReportService reportService)
        {
            _reportService = reportService;
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.Search)]
        public Task<FileDto> GetExecRequestReport(ReportExecRequestFilter filter)
        {
            return _reportService.GetExecRequestReport(filter);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.Search)]
        public Task<FileDto> GetProductivityReport(ReportProductivityFilter filter)
        {
            return _reportService.GetProductivityReport(filter);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.Search)]
        public Task<FileDto> GetProductivityProportionReport(ReportProductivityProportionFilter filter)
        {
            return _reportService.GetProductivityProportionReport(filter);
        }

        [CoreAuthorize(gAMSProCorePermissions.Prefix.Administration, gAMSProCorePermissions.Page.Request, gAMSProCorePermissions.Action.Search)]
        public Task<FileDto> GetSLAReport(ReportSLAFilter filter)
        {
            return _reportService.GetSLAReport(filter);
        }
    }
}
