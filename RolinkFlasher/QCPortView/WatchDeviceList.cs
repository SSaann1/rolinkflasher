using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Serialization;

namespace xPlusProject.QCPortView
{
    public class WatchDeviceList
    {
        #region members
        List<DeviceHardwareID> deviceIds = new List<DeviceHardwareID>();
        #endregion

        #region props
        [XmlArray]
        public List<DeviceHardwareID> DeviceIDs
        {
            get { return deviceIds; }
        }
        #endregion
    }

    public class WatchDeviceListHelper
    {
        public static WatchDeviceList Load(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                throw new ArgumentNullException("filePath");
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(filePath);
            }



            XmlSerializer serializer = new XmlSerializer(typeof(WatchDeviceList));
            FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);

            WatchDeviceList wdl = (WatchDeviceList)serializer.Deserialize(fs);

            return wdl;
        }

        public static void Save(WatchDeviceList wdl, string filePath)
        {
            XmlSerializer ser = new XmlSerializer(typeof(WatchDeviceList));
            XmlWriter xmlwrite = XmlWriter.Create(filePath, new XmlWriterSettings { Indent = true });
            ser.Serialize(xmlwrite, wdl);
            xmlwrite.Close();
        }
    }
}
