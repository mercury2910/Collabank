using Collateral.gAMSPro.ModelHelpers;
using Newtonsoft.Json;
using System;

namespace Collateral.gAMSPro.Units.Dto
{
    public class GetUnitDto : UnitEntity
    {
        public string ClusterName { get; set; }
        public int ClusterId { get; set; }

        [JsonIgnore]
        public int TotalCount { get; set; }
    }
}
