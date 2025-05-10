using System;
using System.Collections.Generic;
using System.Text;

namespace GSOFTcore.gAMSPro.EntityFrameworkCore.ProcedureHelpers
{
    public class Object
    {
        private string key;

        public string Key
        {
            get { return key; }
            set { key = value; }
        }
        private string value;

        public string Value
        {
            get { return value; }
            set { value = this.value; }
        }

        public Object(string key, string value)
        {
            this.key = key;
            this.value = value;
        }
    }
}
