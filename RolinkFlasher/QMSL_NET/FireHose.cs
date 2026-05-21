using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

namespace xPlusProject.QMSL_NET
{
    public class FireHose
    {
        private static string[] SplitXml(string xml)
        {
            string splitOpt = "<?xml";
            xml += splitOpt;
            string[] xmls = new string[10];
            string strTemp = string.Empty;
            int pos = 0;
            int startPos = 0;
            int i = 0;
            int totalLen = xml.Length;
            while ((pos = xml.IndexOf(splitOpt, startPos)) != -1)
            {
                startPos += 5;
                pos = xml.IndexOf(splitOpt, startPos);
                if (pos == -1)
                {
                    break;
                }
                xmls[i] = xml.Substring(startPos - 5, pos - startPos + 5);
                startPos = pos;
                i++;
            }
            return xmls;
        }
        #region methods


        public static byte[] ResetSendXml()
        {
            XmlDocument xmlDoc = new XmlDocument();
            XmlDeclaration xmldecl = xmlDoc.CreateXmlDeclaration("1.0", null, null);
            xmlDoc.AppendChild(xmldecl);

            XmlNode dataXml = xmlDoc.CreateElement("data");
            XmlNode powerXml = xmlDoc.CreateElement("power");
            XmlAttribute powerAtt = xmlDoc.CreateAttribute("value");
            powerAtt.Value = "reset";
            powerXml.Attributes.Append(powerAtt);
            dataXml.AppendChild(powerXml);
            xmlDoc.AppendChild(dataXml);
            return Encoding.UTF8.GetBytes(xmlDoc.OuterXml);
        }

        public static bool IsResponseXmlOK(byte[] xml)
        {
            string strXml = Encoding.UTF8.GetString(xml);
            string[] xmls = SplitXml(strXml);

            for (int i = 0; i < xmls.Length; i++)
            {
                if (string.IsNullOrEmpty(xmls[i]))
                {
                    continue;
                }
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.InnerXml = xmls[i];

                try
                {
                    XmlNode dataXml = xmlDoc.SelectSingleNode("data");
                    XmlNode resXml = dataXml.SelectSingleNode("response");
                    if (resXml == null)
                    {
                        continue;
                    }

                    XmlAttribute retValueAttr = resXml.Attributes["value"];
                    if (retValueAttr.Value.ToLower() == "ack")
                    {
                        return true;
                    }
                }
                catch (System.Exception ex)
                {
                    return false;
                }
            }
            return false;
        }

        //         public static byte[] ResetSendXml()
        //         {
        //             //strSendXml = "<?xml version=\"1.0\" ?><data><power value="reset"></data>" ;
        //             XmlDocument xmlDoc = new XmlDocument();
        //             XmlDeclaration xmldecl = xmlDoc.CreateXmlDeclaration("1.0", null, null);
        //             xmlDoc.AppendChild(xmldecl);
        // 
        //             XmlNode dataXml = xmlDoc.CreateElement("data");
        //             XmlNode resetXml = xmlDoc.CreateElement("power");
        //             XmlAttribute resetAtt = xmlDoc.CreateAttribute("value");
        //             resetAtt.Value = "reset";
        //             resetXml.Attributes.Append(resetAtt);
        //             dataXml.AppendChild(resetXml);
        //             xmlDoc.AppendChild(dataXml);
        //             return Encoding.UTF8.GetBytes(xmlDoc.OuterXml);
        //         }

        public static bool ResetRecviceXml(byte[] xml)
        {
            return NopReceviceXml(xml);
        }

        public static byte[] NOPSendXml()
        {
            XmlDocument xmlDoc = new XmlDocument();
            XmlDeclaration xmldecl = xmlDoc.CreateXmlDeclaration("1.0", null, null);
            xmlDoc.AppendChild(xmldecl);

            XmlNode dataXml = xmlDoc.CreateElement("data");
            XmlNode nopXml = xmlDoc.CreateElement("nop");
            XmlAttribute nopAtt = xmlDoc.CreateAttribute("value");
            nopAtt.Value = "ping";
            nopXml.Attributes.Append(nopAtt);
            dataXml.AppendChild(nopXml);
            xmlDoc.AppendChild(dataXml);
            return Encoding.UTF8.GetBytes(xmlDoc.OuterXml);
        }



        public static bool NopReceviceXml(byte[] xml)
        {
            string strXml = Encoding.UTF8.GetString(xml);
            strXml = strXml.Substring(0, 76);
            XmlDocument xmlDoc = new XmlDocument();
            
            try
            {
                xmlDoc.InnerXml = strXml;
                XmlNode dataXml = xmlDoc.SelectSingleNode("data");
                XmlNode resXml = dataXml.SelectSingleNode("response");
                if (resXml == null)
                {
                    return false;
                }

                XmlAttribute retValueAttr = resXml.Attributes["value"];
                if (retValueAttr.Value.ToLower() == "ack")
                {
                    return true;
                }
            }
            catch (System.Exception ex)
            {
                return false;
            }
            return false;
        }

        public static byte[] ConfigureSendXml(FireHoseConfigureReq fireHoseConfigureReq)
        {
            XmlDocument xmlDoc = new XmlDocument();
            XmlDeclaration xmldecl = xmlDoc.CreateXmlDeclaration("1.0", null, null);
            xmlDoc.AppendChild(xmldecl);
            XmlNode dataXml = xmlDoc.CreateElement("data");

            XmlNode confXml = xmlDoc.CreateElement("configure");
            XmlAttribute confAtt = xmlDoc.CreateAttribute("MaxPayloadSizeToTargetInBytes");
            confAtt.Value = fireHoseConfigureReq.maxPayloadSizeInBytes.ToString();
            confXml.Attributes.Append(confAtt);
            dataXml.AppendChild(confXml);
            xmlDoc.AppendChild(dataXml);
            return Encoding.UTF8.GetBytes(xmlDoc.OuterXml);
        }

        public static bool ConfigureReceiveXml(byte[] xml, ref FireHoseConfigureRsp rsp)
        {
            //<?xml version="1.0" encoding="UTF-8" ?><data><response value="NAK" MinVersionSupported="1" MemoryName="eMMC" MaxPayloadSizeFromTargetInBytes="4096" 
            //MaxPayloadSizeToTargetInBytes="49152" MaxPayloadSizeToTargetInBytesSupported="49152" MaxXMLSizeInBytes="4096" Version="1" TargetName="8x10"/></data>
            //<?xml version="1.0" encoding="UTF-8" ?><data><log value="****"></data>
            string strXml = Encoding.UTF8.GetString(xml);
            string[] xmls = SplitXml(strXml);

            for (int i = 0; i < xmls.Count<string>(); i++)
            {
                if (string.IsNullOrEmpty(xmls[i]))
                {
                    continue;
                }
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.InnerXml = xmls[i].ToLower();

                string responseValue = string.Empty;
                try
                {
                    XmlNode dataXml = xmlDoc.SelectSingleNode("data");
                    XmlNode rspXml = dataXml.SelectSingleNode("response");
                    if (rspXml == null)
                    {
                        continue;
                    }
                    responseValue = rspXml.Attributes["value"].Value;
                    rsp.minVersionSupported = Encoding.UTF8.GetBytes(rspXml.Attributes["minversionsupported"].Value);
                    rsp.maxPayloadSizeFromTargetInBytes = int.Parse(rspXml.Attributes["maxpayloadsizefromtargetinbytes"].Value);
                    rsp.maxPayloadSizeToTargetInBytes = int.Parse(rspXml.Attributes["maxpayloadsizetotargetinbytes"].Value);
                    rsp.maxPayloadSizeToTargetInBytesSupported = int.Parse(rspXml.Attributes["maxpayloadsizetotargetinbytessupported"].Value);
                    rsp.maxXMLSizeInBytes = int.Parse(rspXml.Attributes["maxxmlsizeinbytes"].Value);
                    rsp.memoryName = Encoding.UTF8.GetBytes(rspXml.Attributes["memoryname"].Value);
                    rsp.TargetName = Encoding.UTF8.GetBytes(rspXml.Attributes["targetname"].Value);
                    rsp.Version = Encoding.UTF8.GetBytes(rspXml.Attributes["version"].Value);
                }
                catch (System.Exception ex)
                {
                    return false;
                }
                if (responseValue == "ack")
                {
                    return true;
                }
            }
            return false;
        }

        public static byte[] ProgramImageStartSendXml(RawProgramInfo rawProgramInfo)
        {
            //<?xml version="1.0" ?><data><program SECTOR_SIZE_IN_BYTES="512" num_partition_sectors="33" 
            //start_sector="NUM_DISK_SECTORS-33." physical_partition_number="0"/></data>
            XmlDocument xmlDoc = new XmlDocument();
            XmlDeclaration xmldecl = xmlDoc.CreateXmlDeclaration("1.0", null, null);
            xmlDoc.AppendChild(xmldecl);
            XmlNode dataXml = xmlDoc.CreateElement("data");

            XmlNode progXml = xmlDoc.CreateElement("program");
            XmlAttribute sectorSizeAttr = xmlDoc.CreateAttribute("SECTOR_SIZE_IN_BYTES");
            sectorSizeAttr.Value = rawProgramInfo.size_in_bytes.ToString();

            XmlAttribute numPartitionSectorsAttr = xmlDoc.CreateAttribute("num_partition_sectors");
            numPartitionSectorsAttr.Value = rawProgramInfo.num_sectors.ToString();

            XmlAttribute startSectorAttr = xmlDoc.CreateAttribute("start_sector");
            startSectorAttr.Value = new string(rawProgramInfo.firehose_start_sector);

            XmlAttribute physicalPartitionNumberAttr = xmlDoc.CreateAttribute("physical_partition_number");
            physicalPartitionNumberAttr.Value = rawProgramInfo.physical_partition_number.ToString();

            progXml.Attributes.Append(sectorSizeAttr);
            progXml.Attributes.Append(numPartitionSectorsAttr);
            progXml.Attributes.Append(startSectorAttr);
            progXml.Attributes.Append(physicalPartitionNumberAttr);
            dataXml.AppendChild(progXml);

            xmlDoc.AppendChild(dataXml);
            return Encoding.UTF8.GetBytes(xmlDoc.OuterXml);
        }

        public static bool ProgramImageStartReceiveXml(byte[] xml)
        {
            //<?xml version="1.0" encoding="UTF-8" ?><data><log value="start 7733215, num 33" /></data>
            //<?xml version="1.0" encoding="UTF-8" ?><data><response value="ACK" rawmode="true" /></data>
            string strXml = Encoding.UTF8.GetString(xml);
            string[] xmls = SplitXml(strXml);

            for (int i = 0; i < xmls.Count<string>(); i++)
            {
                if (string.IsNullOrEmpty(xmls[i]))
                {
                    continue;
                }
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.InnerXml = xmls[i];

                XmlNode dataXml = xmlDoc.SelectSingleNode("data");
                XmlNode respXml = dataXml.SelectSingleNode("response");
                if (respXml == null)
                {
                    continue;
                }
                XmlAttribute retValueAttr = respXml.Attributes["value"];
                string retValue = retValueAttr.Value;

                XmlAttribute rawmodeAttr = respXml.Attributes["rawmode"];
                if (rawmodeAttr != null)
                {
                    string rawmode = rawmodeAttr.Value;
                }

                if (retValue.ToLower() == "ack")
                {
                    return true;
                }
            }
            return false;
        }

        public static bool ProgramImageEndReceiveXml(byte[] xml)
        {
            //<?xml version="1.0" encoding="UTF-8" ?><data><log value="Finished sector address 7733248" /></data>
            //<?xml version="1.0" encoding="UTF-8" ?><data><response value="ACK" rawmode="false" /></data>
            string strXml = Encoding.UTF8.GetString(xml);
            string[] xmls = SplitXml(strXml);

            for (int i = 0; i < xmls.Count<string>(); i++)
            {
                if (string.IsNullOrEmpty(xmls[i]))
                {
                    continue;
                }
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.InnerXml = xmls[i];

                XmlNode dataXml = xmlDoc.SelectSingleNode("data");
                XmlNode respXml = dataXml.SelectSingleNode("response");
                if (respXml == null)
                {
                    continue;
                }

                XmlAttribute retValueAttr = respXml.Attributes["value"];
                XmlAttribute rawmodeAttr = respXml.Attributes["rawmode"];
                if (retValueAttr.Value.ToLower() == "ack")
                {
                    return true;
                }
            }
            return false;
        }

        public static byte[] PatchImageSendXml(FireHosePatchInfo fireHosePathInfo)
        {
            //<?xml version="1.0" ?><data><patch SECTOR_SIZE_IN_BYTES="512" byte_offset="40" filename="DISK" 
            //physical_partition_number="0" size_in_bytes="8" start_sector="7"  value="NUM_DISK_SECTORS-34." 
            //what="Update"/></data>
            XmlDocument xmlDoc = new XmlDocument();
            XmlDeclaration xmldecl = xmlDoc.CreateXmlDeclaration("1.0", null, null);
            xmlDoc.AppendChild(xmldecl);
            XmlNode dataXml = xmlDoc.CreateElement("data");

            XmlNode patchXml = xmlDoc.CreateElement("patch");
            XmlAttribute sectorSizeAttr = xmlDoc.CreateAttribute("SECTOR_SIZE_IN_BYTES");
            sectorSizeAttr.Value = fireHosePathInfo.SECTOR_SIZE_IN_BYTES.ToString();

            XmlAttribute byteOffsetAttr = xmlDoc.CreateAttribute("byte_offset");
            byteOffsetAttr.Value = fireHosePathInfo.byte_offset.ToString();

            XmlAttribute fileNameAttr = xmlDoc.CreateAttribute("filename");
            fileNameAttr.Value = new string(fireHosePathInfo.filename);

            XmlAttribute physicalPartitionNumberAttr = xmlDoc.CreateAttribute("physical_partition_number");
            physicalPartitionNumberAttr.Value = fireHosePathInfo.physical_partition_number.ToString();

            XmlAttribute sizeInBytesAttr = xmlDoc.CreateAttribute("size_in_bytes");
            sizeInBytesAttr.Value = fireHosePathInfo.size_in_bytes.ToString();

            XmlAttribute startSectorAttr = xmlDoc.CreateAttribute("start_sector");
            startSectorAttr.Value = fireHosePathInfo.start_sector.ToString();

            XmlAttribute valueAttr = xmlDoc.CreateAttribute("value");
            valueAttr.Value = new string(fireHosePathInfo.value);

            XmlAttribute whatAttr = xmlDoc.CreateAttribute("what");
            whatAttr.Value = new string(fireHosePathInfo.what);

            patchXml.Attributes.Append(sectorSizeAttr);
            patchXml.Attributes.Append(byteOffsetAttr);
            patchXml.Attributes.Append(fileNameAttr);
            patchXml.Attributes.Append(physicalPartitionNumberAttr);
            patchXml.Attributes.Append(sizeInBytesAttr);
            patchXml.Attributes.Append(startSectorAttr);
            patchXml.Attributes.Append(valueAttr);
            patchXml.Attributes.Append(whatAttr);

            dataXml.AppendChild(patchXml);
            xmlDoc.AppendChild(dataXml);
            return Encoding.UTF8.GetBytes(xmlDoc.OuterXml);
        }

        public static bool PatchImageReceiveXml(byte[] xml)
        {
            //<?xml version="1.0" encoding="UTF-8" ?><data><log value="Patched sector 7 with 0075FFDE" /></data> 
            //<?xml version="1.0" encoding="UTF-8" ?><data><response value="ACK" /></data>
            string strXml = Encoding.UTF8.GetString(xml);
            string[] xmls = SplitXml(strXml);

            for (int i = 0; i < xmls.Count<string>(); i++)
            {
                if (string.IsNullOrEmpty(xmls[i]))
                {
                    continue;
                }
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.InnerXml = xmls[i];

                XmlNode dataXml = xmlDoc.SelectSingleNode("data");
                XmlNode respXml = dataXml.SelectSingleNode("response");
                if (respXml == null)
                {
                    continue;
                }

                XmlAttribute retValueAttr = respXml.Attributes["value"];
                XmlAttribute rawmodeAttr = respXml.Attributes["rawmode"];
                if (retValueAttr.Value.ToLower() == "ack")
                {
                    return true;
                }
            }
            return false;
        }
        #endregion
    }
}
