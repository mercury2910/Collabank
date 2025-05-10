using Abp.Domain.Entities.Auditing;
using Collateral.gAMSPro.Utils;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.RequestTypes.Dto
{
    public class CreateRequestTypeDto : IHasCreationTime
    {
        [Required, ValidString]
        public string ReqTypeCode { get; set; }

        [Required, ValidString]
        public string ReqTypeName { get; set; }

        [Required, ValidString]
        public string ResultType { get; set; }

        [JsonIgnore]
        public int TotalTimeInProvince { get; set; } = 0;

        [JsonIgnore]
        public int TotalTimeOutProvince { get; set; } = 0;

        [JsonIgnore]
        public bool RequiredCommitInProvince { get; set; } 

        [JsonIgnore]
        public bool RequiredCommitOutProvince { get; set; }

        public string Notes { get; set; }

        [Required, ValidRecordStatus]
        public string RecordStatus { get; set; }

        public string MakerId { get; set; }

        public DateTime CreationTime { get; set; } = DateTime.Now;

        public List<ProcessStepInRequestType> ProcessSteps { get; set; }
    }

    public class ProcessStepInRequestType : IHasCreationTime
    {
        public int StepId { get; set; }
        public int? TimeInProvince { get; set; }
        public int? TimeOutProvince { get; set; }
        public DateTime CreationTime { get; set; } = DateTime.Now;
    }
}
