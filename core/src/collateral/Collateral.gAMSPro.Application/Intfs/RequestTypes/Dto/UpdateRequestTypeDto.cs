using Abp.Domain.Entities.Auditing;
using Collateral.gAMSPro.Utils;
using System;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.RequestTypes.Dto
{
    public class UpdateRequestTypeDto : IHasCreationTime, IHasModificationTime
    {
        [Required]
        public int Id { get; set; }

        [Required, ValidString]
        public string ReqTypeCode { get; set; }

        [Required, ValidString]
        public string ReqTypeName { get; set; }

        [Required, ValidResultType]
        public string ResultType { get; set; }

        public string Notes { get; set; }

        [Required, ValidRecordStatus]
        public string RecordStatus { get; set; }

        public string MakerId { get; set; }
        public DateTime CreationTime { get; set; } = DateTime.Now;
        public DateTime? LastModificationTime { get; set; } = DateTime.Now;

    }
}
