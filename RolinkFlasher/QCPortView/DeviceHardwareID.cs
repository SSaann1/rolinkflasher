using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace xPlusProject.QCPortView
{
    [XmlRoot]
    public class DeviceHardwareID
    {
        #region ctor
        public DeviceHardwareID()
        {

        }

        public DeviceHardwareID(string vid, string pid)
        {
            this.HardwareID = string.Format("VID_{0}&PID_{1}", vid, pid);
        }
        #endregion

        #region props
        [XmlAttribute]
        public string HardwareID { get; set; }
        #endregion
    }
}
