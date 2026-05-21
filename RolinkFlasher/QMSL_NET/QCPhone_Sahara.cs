using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO.Ports;
using System.Threading;
using System.IO;
using System.Xml;
using System.Runtime.InteropServices;

namespace xPlusProject.QMSL_NET
{
    public class QCPhone_Sahara
    {
        #region members
        QCPhone_DLPort dlPort;

        protected const int IO_TRY_TIMES = 3;
        protected const int IO_WAIT_TIME = 50;
        //private const int MAXPAYLOADSIZEINBYTES = 131072; //128k
        private const int MAXPAYLOADSIZEINBYTES = 16384;
        private int maxPayloadSizeToTargetInBytes = 0;
        uint firehoseSeg = 0;
        #endregion

        #region construct
        #endregion

        #region properties
        public string Version
        {
            get { return "Sahara Mode"; }
        }

        public string SWFolderPath
        {
            get;
            set;
        }
        public uint FireHoseSendSegment
        {
            get { return this.firehoseSeg; }
            set { this.firehoseSeg = value; }
        }
        #endregion

        #region private methods
        private bool FireHoseConfigure()
        {
            FireHoseConfigureReq fhReq = new FireHoseConfigureReq(0);
            fhReq.maxPayloadSizeInBytes = MAXPAYLOADSIZEINBYTES;

            FireHoseConfigureRsp fhRsp = new FireHoseConfigureRsp(0);
            if (FireHoseConfigTarget(ref fhReq, ref fhRsp))
            {
                if (fhRsp.maxPayloadSizeToTargetInBytesSupported > fhReq.maxPayloadSizeInBytes)
                {
                    fhReq.maxPayloadSizeInBytes = fhRsp.maxPayloadSizeToTargetInBytesSupported;

                    if (FireHoseConfigTarget(ref fhReq, ref fhRsp))
                    {
                        maxPayloadSizeToTargetInBytes = fhRsp.maxPayloadSizeToTargetInBytes;
                        return true;
                    }
                    maxPayloadSizeToTargetInBytes = fhRsp.maxPayloadSizeToTargetInBytes;
                    return true;
                }
                else
                {
                    maxPayloadSizeToTargetInBytes = fhRsp.maxPayloadSizeToTargetInBytes;
                }
            }

            if (fhRsp.maxPayloadSizeToTargetInBytesSupported <= 0)
            {
                string msg = "maxPayloadSizeToTargetInBytesSupported = 0";
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return false;
            }

            fhReq.maxPayloadSizeInBytes = fhRsp.maxPayloadSizeToTargetInBytesSupported;
            if (FireHoseConfigTarget(ref fhReq, ref fhRsp))
            {
                maxPayloadSizeToTargetInBytes = fhRsp.maxPayloadSizeToTargetInBytes;
                return true;
            }
            return false;

        }
        private bool FireHoseConfigTarget(ref FireHoseConfigureReq fireHoseConfigureReq, ref FireHoseConfigureRsp fireHoseConfigureRsp)
        {
            string msg;

            byte[] wBuffer = FireHose.ConfigureSendXml(fireHoseConfigureReq);
            byte[] rBuffer = new byte[1024];
            if (!this.dlPort.SendRead(wBuffer, wBuffer.Length, ref rBuffer, IO_TRY_TIMES, IO_WAIT_TIME))
            {
                msg = "Fire hose config target send Failed!";
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return false;
            }
            if (!FireHose.ConfigureReceiveXml(rBuffer, ref fireHoseConfigureRsp))
            {
                msg = "Fire hose config target receive Failed!";
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return false;
            }
            msg = "Fire hose config target receive OK!";
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            return true;
        }
        private bool FireHoseProgramImages(EMMCFileList swFileList)
        {
            foreach (SWFileInfo fileInfo in swFileList.FileInfos)
            {
                if (string.IsNullOrEmpty(fileInfo.FileName))
                {
                    continue;
                }

                RawProgramInfo rawProgramInfo = new RawProgramInfo(0);
                rawProgramInfo.size_in_bytes = uint.Parse(fileInfo.SectorSize);
                rawProgramInfo.offset = uint.Parse(fileInfo.SectorOffset);
                rawProgramInfo.filename = fileInfo.FileName.ToCharArray();
                rawProgramInfo.num_sectors = uint.Parse(fileInfo.NumPartitionSectors);
                rawProgramInfo.physical_partition_number = uint.Parse(fileInfo.PhysicalPartitionNumber);
                //rawProgramInfo.start_sector = uint.Parse(fileInfo.StartSector);
                rawProgramInfo.firehose_start_sector = fileInfo.StartSector.ToCharArray();
                if (!FireHoseProgramImage(ref rawProgramInfo))
                {
                    return false;
                }
            }
            return true;
        }
        private bool FireHoseProgramImage(ref RawProgramInfo rawProgramInfo)
        {
            string strInfo = string.Format("DL,Filename:{0}", new string(rawProgramInfo.filename));
            OnSaharaMessageUpdate(new SaharaEventArgs(strInfo));

            //0.program xml
            Thread.Sleep(10);
            if (!FireHoseProgramImageStart(rawProgramInfo))
            {
                return false;
            }

            Thread.Sleep(10);
            ////1.send raw data
            if (!FireHoseSendRawData(rawProgramInfo))
            {
                return false;
            }

            Thread.Sleep(10);
            //2.confirm write data success xml
            if (!FireHoseProgramImageEnd())
            {
                if (!FireHoseProgramImageEnd())
                {
                    return false;
                }
            }
            strInfo = "ProgramImage OK.";
            OnSaharaMessageUpdate(new SaharaEventArgs(strInfo));
            return true;
        }
        private bool FireHoseProgramImageStart(RawProgramInfo rawProgramInfo)
        {
            string msg;
            if (!ModifyNumSector(ref rawProgramInfo))
            {
                return false;
            }

            byte[] wBuffer = FireHose.ProgramImageStartSendXml(rawProgramInfo);
            string info = string.Format("Send program image start");
            OnSaharaMessageUpdate(new SaharaEventArgs(info));
            byte[] rBuffer = new byte[1024];
            if (!this.dlPort.SendRead(wBuffer, wBuffer.Length, ref rBuffer, IO_TRY_TIMES, IO_WAIT_TIME))
            {
                msg = string.Format("DL,{0}, Send program image start failed!", rawProgramInfo.filename);
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return false;
            }

            if (!FireHose.ProgramImageStartReceiveXml(rBuffer))
            {
                msg = string.Format("DL,{0}, Receive program image start failed!", rawProgramInfo.filename);
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                msg = Encoding.UTF8.GetString(rBuffer);
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return false;
            }
            return true;
        }
        private bool FireHoseSendRawData(RawProgramInfo rawProgramInfo)
        {
            string msg;
            uint SectorSize = rawProgramInfo.size_in_bytes; // 512
            if (SectorSize <= 0)
            {
                msg = string.Format("File: {0} sector: {1} error", rawProgramInfo.filename, SectorSize);
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return false;
            }

            if (string.IsNullOrEmpty(this.SWFolderPath))
            {
                msg = string.Format("OS images path is empty.");
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return false;
            }
            string filePath = string.Format("{0}\\{1}", this.SWFolderPath, new string(rawProgramInfo.filename));
            FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);

            uint fileSize = (uint)fs.Length;
            uint totalSize = fileSize;
            if (fileSize <= 0)
            {
                msg = string.Format("File: {0}, file size error", rawProgramInfo.filename);
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                fs.Close();
                return false;
            }

            uint fileSectors = fileSize / SectorSize;
            if (fileSize % SectorSize != 0)
            {
                fileSectors++;
            }

            if (fileSectors > rawProgramInfo.num_sectors)
            {
                string info = string.Format("File Sector error, Need:{0}, Xml config:{1}",
                    fileSectors, rawProgramInfo.num_sectors);
                OnSaharaMessageUpdate(new SaharaEventArgs(info));
                fs.Close();
                return false;
            }

            uint maxWriteSize = (uint)Math.Min(rawProgramInfo.num_sectors * SectorSize, maxPayloadSizeToTargetInBytes);

            uint writtened = 0;
            uint writeBlock = 0;
            uint rBuffLen = 0;
            byte[] wBuffer;
            bool more = false;

            msg = string.Format("Start download file: {0}", new string(rawProgramInfo.filename));
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            do
            {
                if (fileSize > maxWriteSize)
                {
                    writeBlock = maxWriteSize;
                    rBuffLen = writeBlock;
                    more = true;
                }
                else
                {
                    uint sector = fileSize % SectorSize;
                    if (sector == 0)
                    {
                        writeBlock = fileSize;
                    }
                    else
                    {
                        writeBlock = (fileSize / SectorSize + 1) * SectorSize;
                    }
                    rBuffLen = fileSize;
                    more = false;
                }

/*                var watch = System.Diagnostics.Stopwatch.StartNew();*/
                wBuffer = new byte[writeBlock];
                fs.Read(wBuffer, 0, (int)rBuffLen);
                if (!this.dlPort.FastWrite(wBuffer))
                {
                    msg = string.Format("Sending raw data failed!");
                    OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                    return false;
                }
                this.dlPort.FastWrite(Encoding.Default.GetBytes(""));
//                 this.dlPort.DiscardInBuffer();
//                 this.dlPort.DiscardOutBuffer();
//                 watch.Stop();
//                 var elapsedMs = watch.ElapsedMilliseconds;

                writtened += writeBlock;
                fileSize -= writeBlock;
                msg = string.Empty;
                SaharaEventArgs e = new SaharaEventArgs(msg, false);
                e.BytesWrittened = writeBlock;
                OnSaharaMessageUpdate(e);
                Thread.Sleep((int)this.firehoseSeg);
            } while (more);
            msg = string.Format("Download file: {0} finish.", new string(rawProgramInfo.filename));
            SaharaEventArgs e1 = new SaharaEventArgs(msg, false);
            e1.BytesWrittened = 0;
            OnSaharaMessageUpdate(e1);
            fs.Close();
            return true;
        }
        private bool FireHoseProgramImageEnd()
        {
            string msg;
            byte[] rBuffer = new byte[1024];

            int i = 0;
            for (; i < 3; i++)
            {
                Thread.Sleep(200);
                if (this.dlPort.Read(ref rBuffer))
                {
                    break;
                }
            }
            if (i == 3)
            {
                msg = string.Format("No data response");
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return false;
            }

            if (!FireHose.ProgramImageEndReceiveXml(rBuffer))
            {
                return false;
            }
            return true;
        }
        private bool FireHosePatchImages(string xmlFile)
        {
            string filePath = string.Format("{0}\\{1}", this.SWFolderPath, xmlFile);
            if (!File.Exists(filePath))
            {
                string info = string.Format("File: {0} not exists.", filePath);
                OnSaharaMessageUpdate(new SaharaEventArgs(info));
                return false;
            }

            XmlDocument xmlDoc = new XmlDocument();
            try
            {
                xmlDoc.Load(filePath);
                XmlNode patchesXml = xmlDoc.SelectSingleNode("patches");
                XmlNodeList patchesListXml = patchesXml.SelectNodes("patch");
                foreach (XmlNode patchXml in patchesListXml)
                {
                    FireHosePatchInfo fhPatchInfo = new FireHosePatchInfo(0);
                    if (!FillPatchInfo(patchXml, ref fhPatchInfo))
                    {
                        return false;
                    }

                    if (new string(fhPatchInfo.filename) != "DISK")
                    {
                        continue;
                    }

                    if (!FireHosePatchImage(fhPatchInfo))
                    {
                        return false;
                    }
                    Thread.Sleep(50);
                }
            }
            catch (System.Exception ex)
            {
                OnSaharaMessageUpdate(new SaharaEventArgs(ex.Message));
                return false;
            }

            return true;
        }
        private bool FillPatchInfo(XmlNode patchXml, ref FireHosePatchInfo fhPatchInfo)
        {
            try
            {
                XmlAttribute sectorSizeInBytesAttr = patchXml.Attributes["SECTOR_SIZE_IN_BYTES"];
                XmlAttribute byteOffsetAttr = patchXml.Attributes["byte_offset"];
                XmlAttribute fileNameAttr = patchXml.Attributes["filename"];
                XmlAttribute physicalPartitionNumberAttr = patchXml.Attributes["physical_partition_number"];
                XmlAttribute sizeInBytesAttr = patchXml.Attributes["size_in_bytes"];
                XmlAttribute startSectorAttr = patchXml.Attributes["start_sector"];
                XmlAttribute valueAttr = patchXml.Attributes["value"];
                XmlAttribute whatAttr = patchXml.Attributes["what"];

                fhPatchInfo.SECTOR_SIZE_IN_BYTES = uint.Parse(sectorSizeInBytesAttr.Value);
                fhPatchInfo.byte_offset = uint.Parse(byteOffsetAttr.Value);
                fhPatchInfo.filename = fileNameAttr.Value.ToCharArray();
                fhPatchInfo.size_in_bytes = uint.Parse(sizeInBytesAttr.Value);

                if (startSectorAttr.Value.ToUpper().Contains("SECTORS"))
                {
                    fhPatchInfo.start_sector = 0;
                }
                else
                {
                    fhPatchInfo.start_sector = uint.Parse(startSectorAttr.Value);
                }
                fhPatchInfo.value = valueAttr.Value.ToCharArray();
                fhPatchInfo.what = whatAttr.Value.ToCharArray();
            }
            catch (System.Exception ex)
            {
                OnSaharaMessageUpdate(new SaharaEventArgs(ex.Message));
                return false;
            }
            return true;
        }
        private bool FireHosePatchImage(FireHosePatchInfo fhPatchInfo)
        {
            string msg;
            msg = string.Format("Start patch {0}", new string(fhPatchInfo.filename));
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            byte[] wBuffer = FireHose.PatchImageSendXml(fhPatchInfo);
            byte[] rBuffer = new byte[1024];
            msg = Encoding.Default.GetString(wBuffer);
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            if (!this.dlPort.SendRead(wBuffer, wBuffer.Length, ref rBuffer, IO_TRY_TIMES, IO_WAIT_TIME))
            {
                return false;
            }

            msg = Encoding.Default.GetString(rBuffer);
            msg.Trim();
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            if (!FireHose.PatchImageReceiveXml(rBuffer))
            {
                return false;
            }
            return true;
        }
        private bool ModifyNumSector(ref RawProgramInfo rawProgramInfo)
        {
            string msg;
            uint SECTOR_SIZE = rawProgramInfo.size_in_bytes; // 512
            string filePath = string.Format("{0}\\{1}", this.SWFolderPath, new string(rawProgramInfo.filename));
            FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);

            uint fileSize = (uint)fs.Length;
            if (fileSize == 0)
            {
                fs.Close();
                msg = string.Format("{0} File len is 0");
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return false;
            }

            uint fileSectors = fileSize / SECTOR_SIZE;
            if (fileSize % SECTOR_SIZE != 0)
            {
                fileSectors++;
            }

            if (fileSectors > rawProgramInfo.num_sectors)
            {
                string info = string.Format("File Sector error, Need:{0}, Xml config:{1}",
                    fileSectors, rawProgramInfo.num_sectors);
                OnSaharaMessageUpdate(new SaharaEventArgs(info));
                fs.Close();
                return false;
            }
            else
            {
                rawProgramInfo.num_sectors = fileSectors;
            }
            string info_ = string.Format("Modify file: {0} Sector:{1}", new string(rawProgramInfo.filename), fileSectors);
            OnSaharaMessageUpdate(new SaharaEventArgs(info_));
            fs.Close();
            return true;
        }
        private bool NoNeedDownloadInUpgrade(string p)
        {
            if (p.Contains("persist_") || p.Contains("fs_image.tar.gz.mbn.img") || p.Contains("st1") || p.Contains("st2"))
            {
                return true;
            }
            return false;
        }
        #endregion

        #region methods
        public bool Open(uint comport)
        {
            dlPort = new QCPhone_DLPort();

            try
            {
                this.dlPort.Open(comport);
            }
            catch (System.Exception ex)
            {
                string msg = string.Format(ex.Message);
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return false;
            }

            if (!this.dlPort.IsOpen())
            {
                string msg = string.Format("Comport {0} open failed.", comport);
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return false;
            }
            string msg2 = string.Format("Comport {0} open success.", comport);
            OnSaharaMessageUpdate(new SaharaEventArgs(msg2));
            return true;
        }
        public bool Open(string comportName)
        {
            uint comport = uint.Parse(comportName.Remove(0,3));
            return Open(comport);
        }
        public void Close()
        {
            this.dlPort.Close();
        }
        public void Dispose()
        {
            this.dlPort.Dispose();
        }
        public bool FireHoseReset()
        {
            string msg;
            byte[] wBuffer = FireHose.ResetSendXml();
            byte[] rBuffer = new byte[1024];
            msg = Encoding.Default.GetString(wBuffer);
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            
            if (!this.dlPort.SendRead(wBuffer, wBuffer.Length, ref rBuffer, IO_TRY_TIMES, 100))
            {
                return false;
            }
            
            msg = Encoding.Default.GetString(rBuffer);
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            if (!FireHose.ResetRecviceXml(rBuffer))
            {
                return false;
            }
            return true;
        }
        public bool NOP()
        {
            byte[] bytes = new byte[3];
            int count = 0;
            bytes[count++] = 0x7e;
            bytes[count++] = 0x09;
            bytes[count++] = 0x11;
            byte[] rBuffer = this.dlPort.SendReceiveWithHead(bytes, 500);
            if (null == rBuffer)
            {
                string msg = string.Format("Nop response is null");
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return false;
            }

            if (rBuffer[0] == 0x0a && rBuffer[1] == 0x11)
            {
                string msg = string.Format("Nop response OK.");
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return true;
            }
            string msg_ = string.Format("Nop response is failed.");
            OnSaharaMessageUpdate(new SaharaEventArgs(msg_));
            return false;
        }
        public bool GotoFlashProgrammer()
        {
            byte[] wBuffer = { 0x05, 0x00, 0x00, 0x00, 0x08, 0x00, 0x00, 0x00 };
            byte[] rBuffer = new byte[64];

            if (!this.dlPort.SendRead(wBuffer, wBuffer.Length, ref rBuffer, IO_TRY_TIMES, IO_WAIT_TIME))
            {
                string msg = string.Format("Goto Flash Programmer failed.");
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return false;
            }
            string msg_ = string.Format("Goto Flash Programmer OK.");
            OnSaharaMessageUpdate(new SaharaEventArgs(msg_));
            return true;
        }
        public bool Hello()
        {
            string msg = string.Format("Hand shaking with programmer.");
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            byte[] bytes = new byte[37];
            int count = 0;
            bytes[count++] = 0x7E;
            bytes[count++] = 0x01;
            byte[] _BytesHostHello = Encoding.Default.GetBytes("QCOM fast download protocol host");
            //byte[] _BytesHostHello = StringConverter.StringToBytes("QCOM fast download protocol host");
            for (int i = 0; i < _BytesHostHello.Length; i++)
            {
                bytes[count++] = _BytesHostHello[i];
            }
            bytes[count++] = 0x02;
            bytes[count++] = 0x02;
            bytes[count++] = 0x03;

            byte[] rBuffer = null;
            try
            {
                rBuffer = this.dlPort.SendReceiveWithHead(bytes, 500);
                if (null == rBuffer)
                {
                    msg = string.Format("Hand shaking return null");
                    OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                    return false;
                }
            }
            catch (System.Exception ex)
            {
                OnSaharaMessageUpdate(new SaharaEventArgs(ex.Message));
                return false;
            }

            count = 0;
            if (rBuffer[count++] == 0x02)
            {
                byte[] _BytesHelloResponse = new byte[32];
                for (int i = 0; i < 32; i++)
                {
                    _BytesHelloResponse[i] = rBuffer[count++];
                }
                string response = Encoding.Default.GetString(_BytesHelloResponse);
                if (0 != response.CompareTo("QCOM fast download protocol targ"))
                {
                    return false;
                }
                byte _ByteVersionNumber = rBuffer[count++];
                byte _ByteCompatibleVersion = rBuffer[count++];
                byte[] _BytesMaxBlockSize = new byte[4];
                for (int i = 0; i < 4; i++)
                {
                    _BytesMaxBlockSize[i] = rBuffer[count++];
                }
                msg = string.Format("Hand shaking OK");
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return true;
            }
            msg = string.Format("Hand shaking failed.");
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            return false;
        }
        public bool Security()
        {
            string msg = string.Format("Set Security mode.");
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));

            byte[] bytes = new byte[3];
            bytes[0] = 0x7e;
            bytes[1] = 0x17;
            bytes[2] = 0x01;

            byte[] rBuffer = null;
            try
            {
                rBuffer = this.dlPort.SendReceiveWithHead(bytes, 500);
                if (null == rBuffer)
                {
                    msg = string.Format("Set security return null");
                    OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                    return false;
                }
            }
            catch (System.Exception ex)
            {
                OnSaharaMessageUpdate(new SaharaEventArgs(ex.Message));
                return false;
            }

            if (rBuffer[0] == 0x18)
            {
                msg = string.Format("Set security OK.");
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return true;
            }
            msg = string.Format("Set security failed.");
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            return false;
        }
        public bool OpenMultiImage()
        {
            string msg = string.Format("Open multi image.");
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            byte[] bytes = new byte[6];
            bytes[0] = 0x7e;
            bytes[1] = 0x1B;
            bytes[2] = 0x21;
            bytes[3] = 0xf5;
            bytes[4] = 0x4e;
            bytes[5] = 0x7e;
            byte[] rBuffer = new byte[64];

            try
            {
                if (!this.dlPort.SendRead(bytes, bytes.Length, ref rBuffer, IO_TRY_TIMES, IO_WAIT_TIME))
                {
                    msg = string.Format("Open multi image no response");
                    OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                    return false;
                }
            }
            catch (System.Exception ex)
            {
                OnSaharaMessageUpdate(new SaharaEventArgs(ex.Message));
                return false;
            }
            
            //byte[] rBuffer = SendReceiveWithHead(bytes, 2500);

            if (rBuffer[1] == 0x1c && rBuffer[2] == 0x00)
            {
                msg = string.Format("Open multi image OK.");
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return true;
            }
            msg = string.Format("Open multi image failed.");
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            return false;
        }
        public bool ClosePacket()
        {
            string msg = string.Format("ClosePacket.");
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));

            byte[] bytes = new byte[2];
            int count = 0;
            bytes[count++] = 0x7e;
            bytes[count++] = 0x15;
            byte[] rBuffer = null;

            try
            {
                rBuffer = this.dlPort.SendReceiveWithHead(bytes, 500);
                if (null == rBuffer)
                {
                    msg = string.Format("ClosePacket return null.");
                    OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                    return false;
                }
            }
            catch (System.Exception ex)
            {
                OnSaharaMessageUpdate(new SaharaEventArgs(ex.Message));
                return false;
            }
            

            if (rBuffer[0] == 0x16)
            {
                msg = string.Format("ClosePacket OK.");
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return true;
            }
            msg = string.Format("ClosePacket failed.");
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            return false;
        }
        public bool DownloadForeDocThree()
        {
            string msg = string.Format("DownloadForeDocThree.");
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            byte[] wBuffer = new byte[6];
            int i = 0;
            wBuffer[i++] = 0x7e;
            wBuffer[i++] = 0x0b;
            wBuffer[i++] = 0xab;
            wBuffer[i++] = 0x4e;
            wBuffer[i++] = 0x7e;
            wBuffer[i] = 0x00;

            byte[] checkBuffer = new byte[5];
            i = 0;
            checkBuffer[i++] = 0x7e;
            checkBuffer[i++] = 0x0c;
            checkBuffer[i++] = 0x14;
            checkBuffer[i++] = 0x3a;
            checkBuffer[i++] = 0x7e;

            byte[] rBuffer = new byte[20];

            try
            {
                this.dlPort.DiscardInBuffer();
                this.dlPort.DiscardOutBuffer();
                if (!this.dlPort.SendRead(wBuffer, wBuffer.Length, ref rBuffer, 1, 10))
                //if(!this.dlPort.Send(wBuffer, wBuffer.Length))
                {
                    msg = string.Format("DownloadForeDocThree no response.");
                    OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                    return false;
                }
                //                 this.comport.Write(wBuffer, 0, wBuffer.Length);
                //                 this.comport.Read(rBuffer, 0, rBuffer.Length);
            }
            catch (System.Exception ex)
            {
                OnSaharaMessageUpdate(new SaharaEventArgs(ex.Message));
                return false;
            }
            if (rBuffer[1] == 0x0c && rBuffer[2] == 0x14)
            {
                msg = string.Format("DownloadForeDocThree OK.");
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return true;
            }
            //             if (!CheckDownloadForeDocThree(rBuffer, checkBuffer))
            //             {
            //                 logFile.Log("DownloadForeDocThree Check Error.", "DownloadForeDocThree");
            //                 return false;
            //             }
            msg = string.Format("DownloadForeDocThree failed.");
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            return false;
        }
        public bool DownloadForeDocThreeWithOutCheck()
        {
            string msg = string.Format("DownloadForeDocThree.");
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            byte[] wBuffer = new byte[6];
            int i = 0;
            wBuffer[i++] = 0x7e;
            wBuffer[i++] = 0x0b;
            wBuffer[i++] = 0xab;
            wBuffer[i++] = 0x4e;
            wBuffer[i++] = 0x7e;
            wBuffer[i] = 0x00;

            try
            {
                this.dlPort.DiscardInBuffer();
                this.dlPort.DiscardOutBuffer();
                if(!this.dlPort.Send(wBuffer, wBuffer.Length))
                {
                    msg = string.Format("DownloadForeDocThree no response.");
                    OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                    return false;
                }
            }
            catch (System.Exception ex)
            {
                OnSaharaMessageUpdate(new SaharaEventArgs(ex.Message));
                return false;
            }
            msg = string.Format("DownloadForeDocThree OK.");
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            return true;
        }
        public bool CheckDownloadForeDocThree(byte[] rBuffer, byte[] checkBuffer)
        {
            for (int i = 0; i < checkBuffer.Length; i++)
            {
                if (rBuffer[i] != checkBuffer[i])
                {
                    return false;
                }
            }
            return true;
        }
        public bool SaharaHelloPC(ref int imageLength, ref int offset)
        {
            string msg = string.Format("SaharaHelloPC.");
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            if (!this.dlPort.IsOpen())
            {
                return false;
            }
            SaharaHelloHostPacket saharaHelloHostPacket = new SaharaHelloHostPacket();
            saharaHelloHostPacket.command = 0x02;
            saharaHelloHostPacket.length = 0x30;
            saharaHelloHostPacket.version_number = 0x02;
            saharaHelloHostPacket.version_compatible = 0x01;

            byte[] wBuffer = CommandTypes.StructToBytes(saharaHelloHostPacket);

            try
            {
                this.dlPort.DiscardInBuffer();
                this.dlPort.DiscardOutBuffer();
                if (!this.dlPort.Send(wBuffer, wBuffer.Length))
                {
                    msg = string.Format("SaharaHelloPC no response.");
                    OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                    return false;
                }
            }
            catch (System.Exception ex)
            {
                OnSaharaMessageUpdate(new SaharaEventArgs(ex.Message));
            }
            

            SaharaReadDataPacket saharaReadDataPacket = new SaharaReadDataPacket();
            byte[] rBuffer = CommandTypes.StructToBytes(saharaReadDataPacket);

            Thread.Sleep(100);
            try
            {
                this.dlPort.Read(ref rBuffer);
            }
            catch (System.Exception ex)
            {
                OnSaharaMessageUpdate(new SaharaEventArgs(ex.Message));
                return false;
            }

            saharaReadDataPacket = (SaharaReadDataPacket)CommandTypes.BytesToStuct(rBuffer, saharaReadDataPacket.GetType());
            if (saharaReadDataPacket.command != 0x03 || saharaReadDataPacket.length != 0x14)
            {
                msg = string.Format("SaharaHelloPC return error.");
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return false;
            }
            imageLength = saharaReadDataPacket.data_length;
            offset = saharaReadDataPacket.dataoffset;
            msg = string.Format("SaharaHelloPC  OK.");
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            return true;
        }

        // need some time, progress should change in this functionu
        public bool DownloadProgrammer(string flashProgrammerPath, ref uint progress)
        {
            string msg = string.Format("DownloadProgrammer {0}.", flashProgrammerPath);
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            if (!File.Exists(flashProgrammerPath))
            {
                msg = string.Format("File not exists {0}.", flashProgrammerPath);
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return false;
            }

            int imageLength = 0;
            int offset = 0;

            if (!this.SaharaHelloPC(ref imageLength, ref offset))
            {
                return false;
            }
            Thread.Sleep(500);
            FileStream fs = new FileStream(flashProgrammerPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            if (fs.Length < 0)
            {
                fs.Close();
                return false;
            }

            long totalLength = fs.Length;
            long writtenLength = 0;
            long blockLength = 0;
            const long bufferSize = 4096;
            byte[] wBuffer = new byte[4096];
            bool isMore = false;
            int blockNum = (int)(totalLength / bufferSize);

            msg = string.Format("Start download flash programmer, total size: {0}", totalLength);
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            long maxLength = bufferSize;
            do
            {
                blockLength = totalLength - writtenLength;
                if (imageLength != bufferSize)
                {
                    maxLength = imageLength;
                }
                else
                {
                    maxLength = bufferSize;
                }

                if (blockLength > maxLength)
                {
                    blockLength = maxLength;
                    isMore = true;
                }
                else
                {
                    isMore = false;
                }

                fs.Seek(offset, SeekOrigin.Begin);
                fs.Read(wBuffer, 0, (int)blockLength);
                //fs.Read(wBuffer, 0, 80);
                byte[] rBuffer = new byte[bufferSize];

                try
                {
                    if (!this.dlPort.SendRead(wBuffer, (int)blockLength, ref rBuffer, IO_TRY_TIMES, IO_WAIT_TIME*4))
                    {
                        msg = string.Format("Send Data failed");
                        OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                        return false;
                    }
                }
                catch (System.Exception ex)
                {
                    OnSaharaMessageUpdate(new SaharaEventArgs(ex.Message));
                    return false;
                }
                
                SaharaReadDataPacket saharaReadDataPacket = new SaharaReadDataPacket();
                saharaReadDataPacket = (SaharaReadDataPacket)CommandTypes.BytesToStuct(rBuffer, saharaReadDataPacket.GetType());
                imageLength = saharaReadDataPacket.data_length;
                offset = saharaReadDataPacket.dataoffset;
                if (saharaReadDataPacket.command == 0x04 && saharaReadDataPacket.dataoffset == 0)
                {
                    fs.Close();
                    msg = string.Format("Download programmer OK");
                    OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                    return true;
                }

                if (saharaReadDataPacket.command == 0x03 && imageLength == bufferSize)
                {

                }
                writtenLength += blockLength;
                msg = string.Format("Downloaded: {0}, total size: {1}", writtenLength, totalLength);
                progress += (uint)blockLength;
                OnSaharaMessageUpdate(new SaharaEventArgs(msg,false));
            } while (isMore);
            msg = string.Format("Download programmer OK");
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            fs.Close();
            return true;
        }
        // need some time, progress should change in this function
        public bool DownloadBootImage(string bootImagePath, ref uint progress)
        {
            string msg = string.Format("DownloadBootImage {0}.", bootImagePath);
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));

            const int FLASH_WRITE_BLOCK_SIZE = 1024;
            long nTotalLen;							//要写的文件总长度
            long nBeginAddress = 0x00000000L;		//起始地址
            long nWrittenLen = 0;						//已写长度
            long nBlockLen = 0;						//各块的大小
            long TotalBlock = 0;                     //总块数
            byte[] wBuffer = new byte[FLASH_WRITE_BLOCK_SIZE];	//按块写，块的大小
            bool bMore = false;

            if (!OpenMultiImage())
            {
                return false;
            }

            FileStream fs = new FileStream(bootImagePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            nTotalLen = fs.Length;

            TotalBlock = nTotalLen / FLASH_WRITE_BLOCK_SIZE;
            msg = string.Format("Total block size: {0}.", TotalBlock);
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            do
            {
                nBlockLen = nTotalLen - nWrittenLen;
                if (nBlockLen > FLASH_WRITE_BLOCK_SIZE)
                {
                    nBlockLen = FLASH_WRITE_BLOCK_SIZE;
                    bMore = true;
                }
                else
                {
                    bMore = false;
                }

                try
                {
                    fs.Read(wBuffer, 0, (int)nBlockLen);
                    byte[] byteOffset = BitConverter.GetBytes((int)(nBeginAddress + nWrittenLen));
                    if (!this.dlPort.StreamWrite(byteOffset, wBuffer))
                    {
                        msg = string.Format("Write data block failed");
                        OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                        return false;
                    }
                }
                catch (System.Exception ex)
                {
                    OnSaharaMessageUpdate(new SaharaEventArgs(ex.Message));
                    return false;
                }
                nWrittenLen += nBlockLen;
                msg = string.Format("Downloaded: {0}, total: {1}", nWrittenLen / FLASH_WRITE_BLOCK_SIZE, TotalBlock);
                progress += (uint)nBlockLen;
                OnSaharaMessageUpdate(new SaharaEventArgs(msg, false));
            } while (bMore);

            if (!ClosePacket())
            {
                return false;
            }
            msg = string.Format("DownloadBootImage OK.");
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            return true;
        }

        public bool DownloadImages(EMMCFileList emmcFileList)
        {
            string msg = "DownLoadImageByFireHose";
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            if (!FireHoseConfigure())
            {
                return false;
            }

            if (!FireHoseProgramImages(emmcFileList))
            {
                return false;
            }

            if (!FireHosePatchImages("patch0.xml"))
            {
                return false;
            }
            //this.Close();
            msg = "Write Emmc Finish.";
            OnSaharaMessageUpdate(new SaharaEventArgs(msg));
            return true;
        }
        public bool FireHoseNop()
        {
            string msg;
            byte[] wBuffer = FireHose.NOPSendXml();
            byte[] rBuffer = new byte[1024];
            if (!this.dlPort.SendRead(wBuffer, wBuffer.Length, ref rBuffer, IO_TRY_TIMES, IO_WAIT_TIME))
            {
                msg = string.Format("Firehose nop failed.Info:{0}", Encoding.Default.GetString(rBuffer));
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return false;
            }
            if (!FireHose.NopReceviceXml(rBuffer))
            {
                msg = string.Format("Firehose nop received failed.");
                OnSaharaMessageUpdate(new SaharaEventArgs(msg));
                return false;
            }
            return true;
        }
        #endregion

        #region Sahara protocol event
        public event EventHandler<SaharaEventArgs> SaharaCallback;
        protected void OnSaharaMessageUpdate(SaharaEventArgs e)
        {
            EventHandler<SaharaEventArgs> handler = SaharaCallback;
            if (handler != null)
            {
                handler(this, e);
            }
        }
        #endregion
    }

    public class SaharaEventArgs : EventArgs
    {
        public SaharaEventArgs(string msg)
        {
            this.msg = msg;
            this.IsLogTofile = true;
            this.BytesWrittened = 0;
        }

        public SaharaEventArgs(string msg, bool isLogTofile)
        {
            this.msg = msg;
            this.IsLogTofile = isLogTofile;
            this.BytesWrittened = 0;
        }

        public string msg
        {
            get;
            set;
        }
        public bool IsLogTofile
        {
            get;
            set;
        }
        public uint BytesWrittened
        {
            get;
            set;
        }
    }

#region sahara defines
    public struct FireHoseConfigureReq
    {
        public int maxPayloadSizeInBytes;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public byte[] memoryName;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public byte[] targetName;
        public FireHoseConfigureReq(int i)
        {
            maxPayloadSizeInBytes = 0;
            memoryName = new byte[64];
            targetName = new byte[64];
        }
    }

    public struct FireHoseConfigureRsp
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public byte[] minVersionSupported;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public byte[] memoryName;
        public int maxPayloadSizeFromTargetInBytes;
        public int maxPayloadSizeToTargetInBytes;
        public int maxPayloadSizeToTargetInBytesSupported;
        public int maxXMLSizeInBytes;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public byte[] Version;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public byte[] TargetName;

        public FireHoseConfigureRsp(int i)
        {
            minVersionSupported = new byte[64];
            memoryName = new byte[64];
            maxPayloadSizeFromTargetInBytes = 0;
            maxPayloadSizeToTargetInBytes = 0;
            maxPayloadSizeToTargetInBytesSupported = 0;
            maxXMLSizeInBytes = 0;
            Version = new byte[64];
            TargetName = new byte[64];
        }
    }

    public struct RawProgramInfo
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
        public char[] filename;
        public uint start_sector;
        public uint physical_partition_number;
        public uint num_sectors;
        public uint offset;
        public uint byte_offset;
        public uint size_in_bytes;
        public uint value;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
        public char[] function;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
        public uint[] arg;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
        public char[] what;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 64)]
        public char[] firehose_start_sector;

        public RawProgramInfo(int i)
        {
            filename = new char[255];
            start_sector = 0;
            physical_partition_number = 0;
            num_sectors = 0;
            offset = 0;
            byte_offset = 0;
            size_in_bytes = 0;
            value = 0;
            function = new char[255];
            arg = new uint[2];
            what = new char[1024];
            firehose_start_sector = new char[64];
        }
    }

    public struct FireHosePatchInfo
    {
        public uint SECTOR_SIZE_IN_BYTES;
        public uint byte_offset;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
        public char[] filename;
        public uint physical_partition_number;
        public uint size_in_bytes;
        public uint start_sector;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
        public char[] value;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
        public char[] what;

        public FireHosePatchInfo(int i)
        {
            SECTOR_SIZE_IN_BYTES = 0;
            byte_offset = 0;
            filename = new char[255];
            physical_partition_number = 0;
            size_in_bytes = 0;
            start_sector = 0;
            value = new char[255];
            what = new char[1024];
        }
    }
#endregion

}
