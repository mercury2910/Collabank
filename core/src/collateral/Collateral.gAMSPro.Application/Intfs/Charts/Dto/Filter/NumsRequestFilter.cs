using System;

namespace Collateral.gAMSPro.Charts.Dto
{
    public class NumsRequestFilter
    {
        public int? ReqTypeId { get; set; }
        public DateTime? ReceivingTimeMin { get; set; }
        public DateTime? ReceivingTimeMax { get; set; }
    }
}
