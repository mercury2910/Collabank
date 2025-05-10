using System;

namespace Collateral.gAMSPro.Charts.Dto
{
    public class NumsRequestTypeFilter
    {
        public int? ClusterId { get; set; }
        public DateTime? ReceivingTimeMin { get; set; }
        public DateTime? ReceivingTimeMax { get; set; }
    }
}
