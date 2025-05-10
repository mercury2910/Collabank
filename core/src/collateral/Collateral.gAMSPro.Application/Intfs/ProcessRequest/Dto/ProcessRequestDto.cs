using System;

namespace Collateral.gAMSPro.ProcessRequests.Dto
{
    public class ProcessRequestDto
    {
        public int Id { get; set; }
        public string ReqCode { get; set; }
        public string StatusName { get; set; }
        public string ReqTypeName { get; set; }
        public string Customer { get; set; }
        public string PhoneNumber { get; set; }
        public string Collateral { get; set; }
        public string ReqUnitName { get; set; }
        public string RecordManagerName { get; set; }
        public string ExecUnitName { get; set; }
        public string ExecEmployeeName { get; set; }
        public string LocationName { get; set; }
        public string ExecArea { get; set; }
        public string Address { get; set; }
        public string Coordinates { get; set; }
        public DateTime ReceivingTime { get; set; }
        public DateTime ExecTime { get; set; }
        public DateTime RequiredCompletionTime { get; set; }
    }
}
