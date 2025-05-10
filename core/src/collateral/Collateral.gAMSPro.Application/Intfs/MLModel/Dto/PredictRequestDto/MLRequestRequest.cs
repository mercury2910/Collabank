using System.Collections.Generic;

namespace Collateral.gAMSPro.MLModel.Dto
{
    public class MLRequestRequest
    {
        public int ClusterId { get; set; }
        public int? ReqTypeId { get; set; }
        public int Year { get; set; }
        public List<int> Months { get; set; }
    }
}
