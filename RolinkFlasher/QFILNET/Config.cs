using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using xPlus.Utility;

namespace QFILNET
{
    public class Config
    {
        static string path = "config.xml";

        [XmlElement]
        public string SWPath { get; set; } = string.Empty;
        [XmlElement]
        public DLMethod DLMethod { get; set; } = DLMethod.FullErase;
        [XmlElement]
        public StorageType StorageType { get; set; } = StorageType.nand;
        [XmlElement]
        public bool SaveLog { get; set; } = true;
        [XmlElement]
        public bool UseADBSwitch { get; set; } = false;
        [XmlElement]
        public SwitchEDLMethod SwitchEDLMethod { get; set; } = SwitchEDLMethod.Normal;
        [XmlElement]
        public bool IsAutoStart { get; set; } = false;
        [XmlElement]
        public bool IsBackupPartition { get; set; } = false;
        [XmlElement]
        public bool IsResetAfterEDL { get; set; } = false;
        [XmlElement]
        public bool IsWaitReset { get; set; } = true;
        [XmlElement]
        public string EraseRawXmlName { get; set; } = "rawprogram_nand_p4K_b256K_erase.xml";
        [XmlElement]
        public string UpdateRawXmlName { get; set; } = "rawprogram_nand_p4K_b256K.xml";
        [XmlArray]
        public List<PortThreadPair> PortMap { get; set; } = new List<PortThreadPair>();

        public void Save()
        {
            XmlConfigHelper.Save(this, path);
        }

        public static Config Load()
        {
            if (File.Exists(path))
            {
                return XmlConfigHelper.Load<Config>(path);
            }
            else
            {
                Config config = new Config();
                XmlConfigHelper.Save(config, path);
                return config;
            }
        }
    }
}
