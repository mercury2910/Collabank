using Abp.Dependency;
using Aspose.Cells;
using GSOFTcore.gAMSPro.Helpers;
using GSOFTcore.gAMSPro.Report.Dto;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace GSOFTcore.gAMSPro.Report
{
    public interface IReportExporter : ITransientDependency
    {
        Task<MemoryStream> GetReportFile(ReportInfo info);
        Task<MemoryStream> GetReportFileMultiSheet(ReportInfo info);
        MemoryStream GetReportFileFromHtml(ReportHtmlInfo info);
        Task<WorkbookDesigner> CreateExcelFileAndDesign(ReportInfo info);
        Task<MemoryStream> GetReportFileCustomFomart(ReportInfo info);
        Task<MemoryStream> GetReportFile_BCKH_CustomFomart(ReportInfo info);
    }
}
