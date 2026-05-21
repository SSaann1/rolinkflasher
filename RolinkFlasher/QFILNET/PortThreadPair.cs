using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace QFILNET
{
    public class PortThreadPair
    {
        [XmlAttribute]
        public int ThreadID { get; set; }

        [XmlAttribute]
        public string PortIndex { get; set; }

        public override bool Equals(object obj)
        {
            PortThreadPair ptp = obj as PortThreadPair;
            return ptp.GetHashCode() == this.GetHashCode() ? true : false;
        }

        public override int GetHashCode()
        {
            int hash = this.ThreadID.GetHashCode();
            hash ^= this.PortIndex.GetHashCode();
            return hash;
        }
    }
}
