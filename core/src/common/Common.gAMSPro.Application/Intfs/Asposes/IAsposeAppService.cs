using Abp.Application.Services;
using GSOFTcore.gAMSPro.Dto;
using GSOFTcore.gAMSPro.Report.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Common.gAMSPro.Intfs.AsposeSample
{
    public interface IAsposeAppService : IApplicationService
    {
        Task<FileDto> GetReport(ReportInfo info);
        Task<FileDto> GetReportMultiSheet(ReportInfo info);
        FileDto GetReportFromHTML(ReportHtmlInfo info);
        //Tu begin
        Task<List<ReportTable>> GetDataFromStore(ReportInfo store);
        //Tu end

        //truong nv begin
        Task<FileDto> GetReportCustomFomart(ReportInfo info);
        Task<FileDto> GetReport_BCKH_CustomFomart(ReportInfo info);
        //truong nv end
        //luatndv begin
        Task<byte[]> GetFileFromStore(ReportInfo store);
        //luatndv end
    }
}
