using System;
using Collateral.gAMSPro.ModelHelpers;
using Newtonsoft.Json;

namespace Collateral.gAMSPro.Employee.Dto
{
    public class GetEmployeeDto : EmployeeEntity
    {
        public string BranchName { get; set; }
        public string DepName { get; set; }
        public string UnitName { get; set; }
        public string RoleName { get; set; }


        [JsonIgnore]
        public int TotalCount { get; set; }
    }
}
