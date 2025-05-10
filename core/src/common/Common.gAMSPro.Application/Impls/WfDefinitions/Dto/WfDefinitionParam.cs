using System;
using System.Collections.Generic;
using System.Text;

namespace Common.gAMSPro.Impls.WfDefinitions.Dto
{
    public class WfDefinitionParam
    {
        public string FUNCTION_ID { get; set; }
        public string REF_ID { get; set; }
		public int? MENU_ID { get; set; }
		public decimal? AMT { get; set; }
        public string WF_VALUE { get; set; }
        public string USER_ID { get; set; }
    }
}
