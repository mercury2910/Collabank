using GSOFTcore.gAMSPro.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Common.gAMSPro.Intfs.Dashboard.Dto
{
    public class DashboarDto
    {
        public string ProcName { get; set; }
        public List<ReportParameter> Parameters { get; set; }
    }

    public class DASBOARD_05
    {
        public string lbl { get; set; }
        public string color { get; set; }
        public string sum_value { get; set; }
    }
    public class DASBOARD_06
    {
        public string VALUE { get; set; }
        public string CRDR { get; set; }
        public int MONTH { get; set; }
    }
    public class DASBOARD_02
    {
        public string GROUP_ID { get; set; }
        public decimal VALUES { get; set; }
        public string GROUP_NAME { get; set; }
    }
}
