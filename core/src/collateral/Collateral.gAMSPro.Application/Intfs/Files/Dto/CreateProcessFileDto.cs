using Abp.Domain.Entities.Auditing;
using System;

namespace Collateral.gAMSPro.Files.Dto
{
    /// <summary>
    /// <see cref="Collateral.gAMSPro.Models.TSDB_PROCESS_FILE"/>
    /// </summary>

    public class CreateProcessFileDto: IHasCreationTime, IHasModificationTime
    {
        public string FileId { get; set; }
        public int ProcessHistoryId { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? LastModificationTime { get; set; }
    }
}
