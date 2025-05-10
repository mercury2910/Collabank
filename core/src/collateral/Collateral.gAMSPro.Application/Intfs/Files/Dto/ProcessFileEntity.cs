using System;

namespace Collateral.gAMSPro.Files.Dto
{
    /// <summary>
    /// <see cref="Collateral.gAMSPro.Models.TSDB_PROCESS_FILE"/>
    /// </summary>

    public class ProcessFileEntity
    {
        public int Id { get; set; }
        public string FileId { get; set; }
        public int ProcessHistoryId { get; set; }
        public DateTime CreationTime { get; set; }
        public DateTime? LastModificationTime { get; set; }
    }
}
