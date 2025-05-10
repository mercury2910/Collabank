using Newtonsoft.Json;

namespace Collateral.gAMSPro.Process.Dto
{
    public class GetProcessDto: ProcessEntity
    {
        public string ReqTypeName { get; set; }
        public string ReqCode { get; set; }
        public string ExecUnitName { get; set; }
        public string ExecEmployeeName { get; set; }
        public string Username { get; set; }
        public string ProgressName { get; set; }
        public string LocationName { get; set; }
        public string Address { get; set; }
        public string StatusName { get; set; }
        public string StatusRack { get; set; }
        public bool RequiredImage { get; set; }
        public bool RequiredCommit { get; set; }
        public bool RequiredPosition { get; set; }
        public int AllowableRadius { get; set; }


        [JsonIgnore]
        public int TotalCount { get; set; }
    }
}
