using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace DotNetLicensing
{
    public sealed class ProAteLicense
    {
        [XmlElement]
        public DateTime ExpireTime { get; set; }

        [XmlElement]
        public int ExecutionTimes { get; set; }

        [XmlElement]
        public string MachineCode { get; set; }

        [XmlElement]
        public XmlElement SignatureXmlElement { get; set; }

    }
}
