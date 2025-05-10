using System;
using System.Collections.Generic;
using System.IO;

namespace GSOFTcore.gAMSPro.Core.Authorization.EmailInfo
{
    public class ReportWeek
    {
        public int stt { get; set; }
        public string Keyword { get; set; }
        public Dictionary<string, int> DateRank { get; set; }
    }

    public class EmailInfo
    {
        public List<string> ToEmail { get; set; }

        public List<string> CcEmail { get; set; }
        public List<string> BCCEmail { get; set; }
        public string Subj { get; set; }
        public string Message { get; set; }
        public MemoryStream dataAttach { get; set; }
        public string nameAttach { get; set; }
        public bool isAttach { get; set; }
        public AttachFile dataMultiAttachs { get; set; }
    }
    public class AttachFile
    {
        public AttachFile()
        {
            this.names = new List<string>();
            this.dataAttachs = new List<MemoryStream>();
        }
        public List<string> names { get; set; }
        public bool isMulti { get; set; }
        public List<MemoryStream> dataAttachs { get; set; }
    }
    public class AttachEmail
    {
        public string fileName { get; set; }
        public long size { get; set; }
        public DateTime CreateDT { get; set; }
        public int request { get; set; }
    }
}
