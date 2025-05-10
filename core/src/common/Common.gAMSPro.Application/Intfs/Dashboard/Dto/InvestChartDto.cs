using System;
using System.Collections.Generic;
using System.Text;

namespace Common.gAMSPro.Intfs.Dashboard.Dto
{
    public class InvestChartDto
    {
        public string TARGET { get; set; }
        public int? QUANTITY { get; set; }
        public decimal? ARISE_VALUE { get; set; }
        public decimal? ACCUMULATED_VALUE { get; set; }
        public decimal? KH2020 { get; set; }
        public decimal? KH2020_PERCENT { get; set; }
    }
}
