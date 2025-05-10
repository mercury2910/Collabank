using Collateral.gAMSPro.Reports.Dto;
using GSOFTcore.gAMSPro.Dto;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Reports
{
    public interface IReportAppService
    {
        Task<FileDto> GetExecRequestReport(ReportExecRequestFilter filter);
        Task<FileDto> GetProductivityReport(ReportProductivityFilter filter);
        Task<FileDto> GetProductivityProportionReport(ReportProductivityProportionFilter filter);
        Task<FileDto> GetSLAReport(ReportSLAFilter filter);
    }
}
