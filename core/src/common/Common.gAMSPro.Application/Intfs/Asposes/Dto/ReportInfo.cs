using GSOFTcore.gAMSPro.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace GSOFTcore.gAMSPro.Report.Dto
{
    public class ReportInfo
    {
        public ReportInfo()
        {
            TypeExport = "";
            StoreName = "";
            PathName = null;
            Parameters = new List<ReportParameter>();
            Values = new List<ReportParameter>();
        }
        public string StoreName { get; set; }
        public string TypeExport { get; set; }
        public string PathName { get; set; }
        public string FileName { get; set; }
        public bool? ProcessMerge { get; set; }
        public List<ReportParameter> Parameters { get; set; }
        public List<ReportParameter> Values { get; set; }
    }
}
