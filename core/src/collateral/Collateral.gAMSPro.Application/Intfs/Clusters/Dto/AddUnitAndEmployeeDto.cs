using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;

namespace Collateral.gAMSPro.Clusters.Dto
{
    public class AddUnitAndEmployeeDto: IHasCreationTime
    {
        public int ClusterId { get; set; }
        public List<int> UnitIds { get; set; }
        public List<int> EmployeeIds { get; set; }
        public DateTime CreationTime { get; set; }
    }
}
