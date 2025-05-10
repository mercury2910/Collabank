using Abp.Domain.Entities.Auditing;
using Collateral.gAMSPro.Utils;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Collateral.gAMSPro.Actions.Dto
{
    public class CreateActionDto : IHasCreationTime
    {
        [Required, ValidString]
        public string ActionCode { get; set; }

        [Required, ValidString]
        public string ActionName { get; set; }

        [Required]
        public bool RequiredReason { get; set; }

        [Required, ValidString]
        public string Result { get; set; }

        public string Notes { get; set; }

        [Required, ValidRecordStatus]
        public string RecordStatus { get; set; }

        [JsonIgnore]
        public string AuthStatus { get; set; }

        public string MakerId { get; set; }

        public DateTime CreationTime { get; set; } = DateTime.Now;

        public List<RoleAction> Permissions { get; set; }
    }

    public class RoleAction : IHasCreationTime
    {
        public int RoleId { get; set; }
        public string Description { get; set; }
        public DateTime CreationTime { get; set; } = DateTime.Now;
    }
}
