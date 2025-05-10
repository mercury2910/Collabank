using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Abp.Domain.Entities.Auditing;
using Collateral.gAMSPro.Utils;
using Newtonsoft.Json;

namespace Collateral.gAMSPro.Requests.Dto
{
    public class UpdateRequestDto : IHasCreationTime, IHasModificationTime
    {
        [Required]
        public int Id { get; set; }

        [Required, ValidString]
        public string ReqCode { get; set; }

        [Required]
        public int ReqUnitId { get; set; }

        public int? RecordManagerId { get; set; }

        [Required]
        public int ExecUnitId { get; set; }

        [Required]
        public DateTime ReceivingTime { get; set; }

        public string Collateral { get; set; }

        [Required, ValidExecArea]
        public string ExecArea { get; set; }

        [Required, ValidString]
        public string Customer { get; set; }

        public string PhoneNumber { get; set; }

        public string AttachedFileId { get; set; }

        public string Notes { get; set; }

        [Required, ValidRecordStatus]
        public string RecordStatus { get; set; }

        public string MakerId { get; set; }
        public DateTime CreationTime { get; set; } = DateTime.Now;
        public DateTime? LastModificationTime { get; set; } = DateTime.Now;
    }
}
