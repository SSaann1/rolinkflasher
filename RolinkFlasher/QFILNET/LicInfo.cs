using System;
using System.Xml.Serialization;

namespace DotNetLicensing
{

	public class LicInfo
	{
		[XmlElement]
		public DateTime LastUsedTime { get; set; } = DateTime.Now;
        [XmlElement]
        public uint ExecutedTimes { get; set; }
    }
}
