using Collateral.gAMSPro.Reports.Dto;
using GSOFTcore.gAMSPro.Dto;
using System.Threading.Tasks;

namespace Collateral.gAMSPro.Reports
{
    public interface IExecRequestReportService
    {
        Task<FileDto> GetExecRequestReport(ReportExecRequestFilter filter);
    }
}
