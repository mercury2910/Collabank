using Abp.Domain.Entities.Auditing;
using System;

namespace Collateral.gAMSPro.ModelHelpers
{
    public interface IAuditDto: IHasCreationTime, IHasModificationTime
    {
        string RecordStatus { get; set; }
        string MakerId { get; set; }
        string AuthStatus { get; set; }
        string CheckerId { get; set; }
        DateTime? ApprovalTime { get; set; }
    }
}
