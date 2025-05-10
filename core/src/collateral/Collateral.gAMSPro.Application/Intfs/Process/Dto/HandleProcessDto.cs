using Newtonsoft.Json;
using System.Collections.Generic;

namespace Collateral.gAMSPro.Process.Dto
{
    public class HandleProcessDto
    {
        public int ProcessId { get; set; }
        public int ActionId { get; set; }
        public int? ReasonId { get; set; }
        public string ReasonContent { get; set; }
        public string Coordinates { get; set; }

        public List<string> Images = new List<string>();

        [JsonIgnore]
        public string Updater { get; set; }

        [JsonIgnore]
        public bool Isprivileged { get; set; } = false;
    }
}
