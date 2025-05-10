using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace GSOFTcore.gAMSPro.Dto
{
    [XmlType("ImageDetail")]

    public class FileUploadDto
    {
        public string FILE_NAME { get; set; }
        public string URL { get; set; }

        [XmlIgnore]

        public string FILE_TYPE { get; set; }
        [XmlIgnore]
        public string BASE64 { get; set; }

    }
}
