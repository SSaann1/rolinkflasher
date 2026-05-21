using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.IO;
using System.Threading;
using System.Xml;
using System.Collections;
using System.Runtime.Serialization.Formatters.Binary;

namespace xPlusProject.QMSL_NET
{
    public partial class QCPhone
    {
        #region dllimport
        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_NV_LoadNVDefinitionFile(IntPtr hResourceContext, string sNV_Def_XML_Path, ref Int32 piNumNVDefLoaded, ref Int32 piResultCode);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_NV_LoadNVDataTypeDictinary(IntPtr hResourceContext, string sNV_Def_XML_Path, ref Int32 piNumNVDefLoaded, ref Int32 piResultCode);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_NV_LoadReadFilter(IntPtr hResourceContext, string sNV_Filter_XML_Path, ref Int32 piResultCode);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_NV_LoadNVsFromMobile(IntPtr hResourceContext, ref Int32 iNumOfNVItemValuesLoaded, ref Int32 piResultCode);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_NV_WriteNVsToSource(IntPtr hResourceContext, string sNV_Filter_XML_Path, ref Int32 piResultCode);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_NV_LoadWriteFilter(IntPtr hResourceContext, string sNV_Filter_XML_Path, ref Int32 piResultCode);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_NV_LoadNVsFromSource(IntPtr hResourceContext, string nvSourcePath, ref Int32 iNumOfNVItemValuesLoaded, ref Int32 piResultCode);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_NV_WriteNVsToMobile(IntPtr hResourceContext, ref Int32 piResultCode);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_DIAG_SPC_F(IntPtr hResourceContext, byte[] iSPC, ref ushort piSPC_Result);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_EFS2_SyncWithWait(IntPtr hResourceContext, ref byte FilePath, uint SyncTimeOut, ref byte Status);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_DIAG_NV_READ_F(IntPtr hResourceContext, ushort nvItemID, byte[] nvItemData, int length, ref ushort status);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_DIAG_NV_READ_EXT_F(IntPtr hResourceContext, ushort nvItemID, ref byte[] nvItemData, ushort contextID, int length, ref ushort status);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_DIAG_NV_WRITE_F(IntPtr hResourceContext, ushort nvItemID, ref byte[] nvItemData, int length, ref ushort status);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_DIAG_NV_WRITE_EXT_F(IntPtr hResourceContext, ushort nvItemID, ref byte[] nvItemData, ushort contextID, int length, ref ushort status);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_EfsRead(IntPtr hResourceContext, string sEFS_File, string sLocalFile);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_EfsWrite(IntPtr hResourceContext, string sLocalFile, string sEFS_File);

        [DllImport(qmslDllName, SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_NV_SetTargetSupportMultiSIM(IntPtr handle, bool gTargetSupportMultiSim);
        #endregion

        #region members
        string NV_ErrorMsg = string.Empty;
        bool isNVdefLoaded = false;
        //static Mutex locker = new Mutex();
        List<ushort> nvItemIDs = new List<ushort>();
        Hashtable nvBackupTable = new Hashtable();

        const ushort NV_IMEI_1_INDEX = 60550;
        const ushort NV_IMEI_2_INDEX = 60551;
        #endregion

        #region privatemethods
        private bool LoadNVDataTypeDictinary(string nvDefFile)
        {
            string msg;
            if (!File.Exists(nvDefFile))
            {
                msg = string.Format("File not exists: {0}", nvDefFile);
                OnNVOperation(new NVOperationEventArgs(msg));
                return false;
            }

            msg = string.Format("Loading NV DataTypeDictinary: {0}", nvDefFile);
            OnNVOperation(new NVOperationEventArgs(msg));
            int piNumNVDefLoaded = -1;
            int piResultCode = -1;
            try
            {
                byte result = QLIB_NV_LoadNVDataTypeDictinary(phoneHandle, nvDefFile, ref piNumNVDefLoaded, ref piResultCode);
                if (result == 0)
                {
                    QMSL_NV_RESULT_CODE code = (QMSL_NV_RESULT_CODE)piResultCode;
                    NV_ErrorMsg = "Failed LoadNVDataTypeDictinary: " + code.ToString();
                    OnNVOperation(new NVOperationEventArgs(NV_ErrorMsg));
                    return false;
                }
                msg = string.Format("NVDataTypeDictinary {0} loaded.", piNumNVDefLoaded);
                OnNVOperation(new NVOperationEventArgs(msg));
                return true;
            }
            catch (System.Exception ex)
            {
                OnNVOperation(new NVOperationEventArgs(ex.Message));
                return false;
            }
        }
        private bool LoadNVDefinitionFile(string nvDefFile)
        {
            string msg;
            if (!File.Exists(nvDefFile))
            {
                msg = string.Format("File not exists: {0}", nvDefFile);
                OnNVOperation(new NVOperationEventArgs(msg));
                return false;
            }

            msg = string.Format("Loading NVDefinitionFile: {0}", nvDefFile);
            OnNVOperation(new NVOperationEventArgs(msg));
            if (this.isNVdefLoaded)
            {
                return true;
            }

            int piNumNVDefLoaded = -1;
            int piResultCode = -1;
            try
            {
                byte result = QLIB_NV_LoadNVDefinitionFile(phoneHandle, nvDefFile, ref piNumNVDefLoaded, ref piResultCode);
                if (result == 0)
                {
                    QMSL_NV_RESULT_CODE code = (QMSL_NV_RESULT_CODE)piResultCode;
                    NV_ErrorMsg = "Failed LoadNVDefinitionFile: " + code.ToString();
                    OnNVOperation(new NVOperationEventArgs(NV_ErrorMsg));
                    return false;
                }
                msg = string.Format("NVDefinition {0} loaded.", piNumNVDefLoaded);
                OnNVOperation(new NVOperationEventArgs(msg));
                this.isNVdefLoaded = true;
                return true;
            }
            catch (System.Exception ex)
            {
                OnNVOperation(new NVOperationEventArgs(ex.Message));
                return false;
            }
        }
        private bool LoadReadFilter(string nvFilterPath)
        {
            string msg;
            if (!File.Exists(nvFilterPath))
            {
                msg = string.Format("File not exists: {0}", nvFilterPath);
                OnNVOperation(new NVOperationEventArgs(msg));
                return false;
            }

            msg = string.Format("LoadReadFilter: {0}", nvFilterPath);
            int piResultCode = -1;
            try
            {
                byte result = QLIB_NV_LoadReadFilter(phoneHandle, nvFilterPath, ref piResultCode);
                if (result == 0)
                {
                    QMSL_NV_RESULT_CODE code = (QMSL_NV_RESULT_CODE)piResultCode;
                    NV_ErrorMsg = "Failed LoadReadFilter: " + code.ToString();
                    OnNVOperation(new NVOperationEventArgs(NV_ErrorMsg));
                    return false;
                }
                msg = string.Format("ReadFilter loaded.");
                OnNVOperation(new NVOperationEventArgs(msg));
                return true;
            }
            catch (System.Exception ex)
            {
                OnNVOperation(new NVOperationEventArgs(ex.Message));
                return false;
            }
        }
        private bool LoadNVsFromMobile()
        {
            string msg;
            msg = string.Format("Load NVs From Mobile");
            OnNVOperation(new NVOperationEventArgs(msg));
            Int32 iNumOfNVItemValuesLoaded = -1;
            Int32 piResultCode = -1;
            try
            {
                byte result = QLIB_NV_LoadNVsFromMobile(phoneHandle, ref iNumOfNVItemValuesLoaded, ref piResultCode);
                if (result == 0)
                {
                    QMSL_NV_RESULT_CODE code = (QMSL_NV_RESULT_CODE)piResultCode;
                    NV_ErrorMsg = "Failed LoadNVDefinitionFile: " + code.ToString();
                    OnNVOperation(new NVOperationEventArgs(NV_ErrorMsg));
                    return false;
                }
                msg = string.Format("NVDefinNVItemValues {0} loaded.", iNumOfNVItemValuesLoaded);
                OnNVOperation(new NVOperationEventArgs(msg));
                return true;
            }
            catch (System.Exception ex)
            {
                OnNVOperation(new NVOperationEventArgs(ex.Message));
                return false;
            }
        }
        private bool WriteNVsToSource(string nvBackupPath)
        {
            string msg;
            msg = string.Format("Write NVs To Source");
            OnNVOperation(new NVOperationEventArgs(msg));
            int piResultCode = -1;
            try
            {
                byte result = QLIB_NV_WriteNVsToSource(phoneHandle, nvBackupPath, ref piResultCode);
                if (result == 0)
                {
                    QMSL_NV_RESULT_CODE code = (QMSL_NV_RESULT_CODE)piResultCode;
                    NV_ErrorMsg = "Failed LoadReadFilter: " + code.ToString();
                    OnNVOperation(new NVOperationEventArgs(NV_ErrorMsg));
                    return false;
                }

                msg = string.Format("WriteNVsToSource {0} OK.", nvBackupPath);
                OnNVOperation(new NVOperationEventArgs(msg));
                return true;
            }
            catch (System.Exception ex)
            {
                OnNVOperation(new NVOperationEventArgs(ex.Message));
                return false;
            }
        }
        private bool LoadWriteFilter(string nvFilterPath)
        {
            if (!File.Exists(nvFilterPath))
            {
                string msg = string.Format("File not exists: {0}", nvFilterPath);
                OnNVOperation(new NVOperationEventArgs(msg));
                return false;
            }

            int piResultCode = -1;
            try
            {
                byte result = QLIB_NV_LoadWriteFilter(phoneHandle, nvFilterPath, ref piResultCode);
                if (result == 0)
                {
                    QMSL_NV_RESULT_CODE code = (QMSL_NV_RESULT_CODE)piResultCode;
                    NV_ErrorMsg = "Failed LoadWriteFilter: " + code.ToString();
                    OnNVOperation(new NVOperationEventArgs(NV_ErrorMsg));
                    return false;
                }
                string msg = string.Format("WriteFilter loaded.");
                OnNVOperation(new NVOperationEventArgs(msg));
                return true;
            }
            catch (System.Exception ex)
            {
                OnNVOperation(new NVOperationEventArgs(ex.Message));
                return false;
            }
        }
        private bool LoadNVsFromSource(string nvSrouceFile)
        {
            string msg;
            if (!File.Exists(nvSrouceFile))
            {
                msg = string.Format("File not exists: {0}", nvSrouceFile);
                OnNVOperation(new NVOperationEventArgs(msg));
                return false;
            }
            
            msg = string.Format("Load NVs From Source");
            OnNVOperation(new NVOperationEventArgs(msg));

            Int32 iNumOfNVItemValuesLoaded = -1;
            Int32 piResultCode = -1;
            try
            {
                byte result = QLIB_NV_LoadNVsFromSource(phoneHandle,nvSrouceFile, ref iNumOfNVItemValuesLoaded, ref piResultCode);
                if (result == 0)
                {
                    QMSL_NV_RESULT_CODE code = (QMSL_NV_RESULT_CODE)piResultCode;
                    NV_ErrorMsg = "Failed LoadNVDefinitionFile: " + code.ToString();
                    OnNVOperation(new NVOperationEventArgs(NV_ErrorMsg));
                    return false;
                }
                msg = string.Format("NV from source {0} loaded.", iNumOfNVItemValuesLoaded);
                OnNVOperation(new NVOperationEventArgs(msg));
                return true;
            }
            catch (System.Exception ex)
            {
                OnNVOperation(new NVOperationEventArgs(ex.Message));
                return false;
            }
        }
        private bool WriteNVsToMobile()
        {
            int piResultCode = -1;
            string msg;
            msg = string.Format("Write NVs To Mobile");
            OnNVOperation(new NVOperationEventArgs(msg));
            try
            {
                byte result = QLIB_NV_WriteNVsToMobile(phoneHandle, ref piResultCode);
                if (result == 0)
                {
                    QMSL_NV_RESULT_CODE code = (QMSL_NV_RESULT_CODE)piResultCode;
                    NV_ErrorMsg = "Failed LoadReadFilter: " + code.ToString();
                    OnNVOperation(new NVOperationEventArgs(NV_ErrorMsg));
                    return false;
                }
                msg = string.Format("Write NVs To Mobile OK");
                OnNVOperation(new NVOperationEventArgs(msg));
                return true;
            }
            catch (System.Exception ex)
            {
                OnNVOperation(new NVOperationEventArgs(ex.Message));
                return false;
            }
        }
        private List<ushort> LoadNVFilter(string nvFileterPath)
        {
            string msg;
            if (!File.Exists(nvFileterPath))
            {
                msg = string.Format("{0} not exists.", nvFileterPath);
                OnNVOperation(new NVOperationEventArgs(msg));
                return null;
            }

            XmlDocument xmlDoc = new XmlDocument();
            try
            {
                xmlDoc.Load(nvFileterPath);
            }
            catch (System.Exception ex)
            {
                OnNVOperation(new NVOperationEventArgs(ex.Message));
                return null;
            }

            List<ushort> list = new List<ushort>();

            XmlNode root = xmlDoc.SelectSingleNode("NvFilter");
            XmlNodeList xmlNVNodes = root.SelectNodes("NV");
            foreach (XmlNode node in xmlNVNodes)
            {
                string strNVs = node.InnerText;
                string[] strNVIDs = strNVs.Split(',');

                foreach (string strNVID in strNVIDs)
                {
                    ushort nvID = ushort.Parse(strNVID);
                    list.Add(nvID);
                }
            }
            return list;
        }
        private bool SaveNVItemsData(string path, Hashtable table)
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.CreateXmlDeclaration("1.0", null, null);
            XmlNode nvSourceXml = xmlDoc.CreateElement("NvSource");

            foreach (DictionaryEntry di in table)
            {
                ushort nvID = (ushort)di.Key;
                XmlNode NvItemXml = xmlDoc.CreateElement("NvItem");
                XmlAttribute idAttr = xmlDoc.CreateAttribute("id");
                idAttr.Value = nvID.ToString();
                NvItemXml.Attributes.Append(idAttr);
                if (nvID <20000)
                {
                    NvItemXml.InnerText = Encoding.UTF8.GetString((byte[])di.Value);
                }
                else
                {
                    NvItemXml.InnerText = (string)di.Value;
                }
                nvSourceXml.AppendChild(NvItemXml);
            }
            xmlDoc.AppendChild(nvSourceXml);
            try
            {
                xmlDoc.Save(path);
                return true;
            }
            catch (System.Exception ex)
            {
                OnNVOperation(new NVOperationEventArgs(ex.Message));
                return false;
            }
        }
        private bool SaveNVItemsDataBin(string path, Hashtable table)
        {
            FileStream fs = new FileStream(path, FileMode.Create);
            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(fs, table);
            fs.Close();
            return true;
        }
        private bool LoadNVItemsData(string path)
        {
            string msg = string.Format("Load Nv data from file");
            if (!File.Exists(path))
            {
                msg = string.Format("File  not exists :{0}", path);
                OnNVOperation(new NVOperationEventArgs(msg));
                return false;
            }
            this.nvBackupTable.Clear();
            XmlDocument xmlDoc = new XmlDocument();
            try
            {
                xmlDoc.Load(path);
            }
            catch (System.Exception ex)
            {
                OnNVOperation(new NVOperationEventArgs(ex.Message));
                return false;
            }

            XmlNode nvSourceNode = xmlDoc.SelectSingleNode("NvSource");
            XmlNodeList nvItemNodes = nvSourceNode.SelectNodes("NvItem");
            foreach (XmlNode nvItemNode in nvItemNodes)
            {
                XmlAttribute idAttr = nvItemNode.Attributes["id"];
                ushort nvId = ushort.Parse(idAttr.Value);
                if (nvId < 20000)
                {
                    this.nvBackupTable.Add(nvId, Encoding.UTF8.GetBytes(nvItemNode.InnerText));
                }
                else
                {
                    this.nvBackupTable.Add(nvId, nvItemNode.InnerText);
                }
            }
            return true;
        }
        private bool LoadNVItemsDataBin(string path)
        {
            this.nvBackupTable.Clear();
            FileStream fs = new FileStream(path, FileMode.OpenOrCreate);
            BinaryFormatter bf = new BinaryFormatter();
            this.nvBackupTable = (Hashtable)bf.Deserialize(fs);
            fs.Close();
            return true;
        }
        #endregion

        #region methods
        /// <summary>
        /// Phone must in FTM mode before execute this function
        /// </summary>
        /// <param name="nvDefPath"></param>
        /// <param name="nvFilterPath"></param>
        /// <param name="nvBackupPath"></param>
        /// <returns></returns>
        public bool BackupNVToXML(string nvDefPath, string nvFilterPath, string nvBackupPath)
        {
            if (!this.SendSPC(Encoding.Default.GetBytes("000000")))
            {
                return false;
            }
            Thread.Sleep(100);
            if (!this.LoadNVDataTypeDictinary(nvDefPath))
            {
                return false;
            }
            Thread.Sleep(300);
            if (!this.LoadNVDefinitionFile(nvDefPath))
            {
                return false;
            }
            Thread.Sleep(1000);
            if (!this.LoadReadFilter(nvFilterPath))
            {
                return false;
            }
            Thread.Sleep(200);
            if (!this.LoadNVsFromMobile())
            {
                return false;
            }
            Thread.Sleep(200);
            if (!this.WriteNVsToSource(nvBackupPath))
            {
                return false;
            }
            return true;
        }

        public bool RestoreNVFromXML(string nvDefPath, string nvFilterPath, string nvSourcePath)
        {
            if (!this.SendSPC(Encoding.Default.GetBytes("000000")))
            {
                return false;
            }
            Thread.Sleep(100);
            if (!this.LoadNVDataTypeDictinary(nvDefPath))
            {
                return false;
            }
            Thread.Sleep(300);
            if (!this.LoadNVDefinitionFile(nvDefPath))
            {
                return false;
            }
            Thread.Sleep(1000);
            if (!this.LoadReadFilter(nvFilterPath))
            {
                return false;
            }
            Thread.Sleep(200);
            if (!this.LoadNVsFromSource(nvSourcePath))
            {
                return false;
            }
            Thread.Sleep(200);
            if (!this.WriteNVsToMobile())
            {
                return false;
            }
            return true;
        }

        public string GetNVOperationErrorMsg()
        {
            return NV_ErrorMsg;
        }

        public bool SendSPC(byte[] spcBytes)
        {
            ushort _eStatus = (ushort)nv_stat_enum_type.NV_FAIL_S;
            byte[] spcCode = new byte[6];
            byte _ok = 0x0;

            _ok = QLIB_DIAG_SPC_F(phoneHandle, spcBytes, ref _eStatus);

            //            if (_eStatus == (ushort)nv_stat_enum_type.NV_DONE_S || _eStatus == (ushort)nv_stat_enum_type.NV_NOTACTIVE_S)
            if (_ok == 0x1)
            {
                msg = string.Format("Send SPC:{0} OK", Encoding.Default.GetString(spcBytes));
                OnNVOperation(new NVOperationEventArgs(msg));
                return true;
            }
            else
            {
                msg = string.Format("Failed to set SPC.  Error Code = {0}", _eStatus.ToString());
                OnNVOperation(new NVOperationEventArgs(msg));
                return false;
            }
        }
        public bool EFS_SyncWithWait(int SyncTimeout)
        {
            uint timeOut = (uint)SyncTimeout;
            byte FilePath = new byte();
            byte Status = new byte();

            // by select EFS root, syncs all of EFS
            FilePath = 0x2f;
            Status = (byte)nv_stat_enum_type.NV_FAIL_S;


            ushort ret_val = 0;

            try
            {
                ret_val = QLIB_EFS2_SyncWithWait(phoneHandle, ref FilePath, timeOut, ref Status);

                if (Status == (byte)nv_stat_enum_type.NV_BADCMD_S)
                {
                    //will assume EFS Sync is not supported in this type device, and as such, must be a NAND based device
                    // QMSL Diag_FTM::EFS2_SyncWithWait() has check for Error code = 306 (ALREADY_IN_SYNC) but code is not reached
                    // so this is a patch for that.
                    //Any other reason for failure falls thru and caught by other checks.
                    return false;
                }

                if (ret_val == 0)
                {
                    msg = string.Format("Error syncing NV");
                    OnNVOperation(new NVOperationEventArgs(msg));
                    return false;
                }

                if (Status != (byte)nv_stat_enum_type.NV_DONE_S && Status != (byte)nv_stat_enum_type.NV_NOTACTIVE_S)
                {
                    msg = string.Format("NV status error");
                    OnNVOperation(new NVOperationEventArgs(msg));
                    return false;
                }
            }
            catch (Exception e)
            {
                msg = string.Format("Error in EFS_syncWithWait :{0}", e.Message);
                OnNVOperation(new NVOperationEventArgs(msg));
                return false;
            }
            msg = string.Format("syncing NV OK");
            OnNVOperation(new NVOperationEventArgs(msg));
            return true;
        }
        public bool NVReadItem(ushort nvItemID, ref byte[] nvItemData)
        {
            string msg = string.Format("Read NV Item {0}", nvItemID);
            OnNVOperation(new NVOperationEventArgs(msg));
            if (nvItemID >= 20000)
            {
                msg = string.Format("NV item is bigger than 20000");
                OnNVOperation(new NVOperationEventArgs(msg));
                return false;
            }

            byte[] bID = BitConverter.GetBytes(nvItemID);
            
            byte[] reqBuffer = new byte[512];
            byte[] respBuffer = new byte[512];

            int index = 0;
            reqBuffer[index++] = 0x26;
            for (int i = 0; i < bID.Length; i++ )
            {
                reqBuffer[index++] = bID[i];
            }
            int headSize = index;

            short resSize = 0;
            try
            {
                bool result = this.SendSync((short)reqBuffer.Length, reqBuffer, ref resSize, respBuffer);
                if (!result)
                {
                    msg = string.Format("Get NV Item value: Failed.");
                    OnNVOperation(new NVOperationEventArgs(msg));
                    return false;
                }

                if (!(respBuffer[1 + bID.Length + 128 + 0] == 0x00 && respBuffer[1 + bID.Length + 128 + 1] == 0x00))
                {
                    if (respBuffer[1 + bID.Length + 128 + 0] == 0x05)
                    {
                        msg = string.Format("Get NV Item value Failed, NV not actived.");
                    }
                    else if (respBuffer[1 + bID.Length + 128 + 0] == 0x07)
                    {
                        msg = string.Format("Get NV Item value Failed, NV is Ready Only.");
                    }
                    else
                    {
                        msg = string.Format("Get NV Item value Failed.");
                    }
                    OnNVOperation(new NVOperationEventArgs(msg));
                    return false;
                }

                nvItemData = new byte[resSize];
                for (int i = headSize; i < resSize; i++)
                {
                    nvItemData[i - headSize] = respBuffer[i];
                }
                msg = string.Format("Get NV Item value: OK");
                OnNVOperation(new NVOperationEventArgs(msg));
                return true;
            }
            catch (System.Exception ex)
            {
                OnNVOperation(new NVOperationEventArgs(ex.Message));
                return false;
            }
            
        }

        public bool QLIBReadNV(ushort nvItemID, ref byte[] nvItemData)
        {
            string msg = string.Format("Read NV Item {0}", nvItemID);
            OnNVOperation(new NVOperationEventArgs(msg));
            if (nvItemID >= 20000)
            {
                msg = string.Format("NV item is bigger than 20000");
                OnNVOperation(new NVOperationEventArgs(msg));
                return false;
            }

            byte[] bID = BitConverter.GetBytes(nvItemID);

            byte[] reqBuffer = new byte[512];
            byte[] respBuffer = new byte[512];

            int index = 0;
            reqBuffer[index++] = 0x26;
            for (int i = 0; i < bID.Length; i++)
            {
                reqBuffer[index++] = bID[i];
            }
            int headSize = index;

            short resSize = 0;
            try
            {
                ushort status = 0;
                byte res = QLIB_DIAG_NV_READ_EXT_F(phoneHandle,nvItemID, ref respBuffer, 0, 512, ref status);
                if (res == 1)
                {
                    msg = string.Format("Get NV Item value: Failed.");
                    OnNVOperation(new NVOperationEventArgs(msg));
                    return false;
                }

                if (!(respBuffer[1 + bID.Length + 128 + 0] == 0x00 && respBuffer[1 + bID.Length + 128 + 1] == 0x00))
                {
                    if (respBuffer[1 + bID.Length + 128 + 0] == 0x05)
                    {
                        msg = string.Format("Get NV Item value Failed, NV not actived.");
                    }
                    else if (respBuffer[1 + bID.Length + 128 + 0] == 0x07)
                    {
                        msg = string.Format("Get NV Item value Failed, NV is Ready Only.");
                    }
                    else
                    {
                        msg = string.Format("Get NV Item value Failed.");
                    }
                    OnNVOperation(new NVOperationEventArgs(msg));
                    return false;
                }

                nvItemData = new byte[resSize];
                for (int i = headSize; i < resSize; i++)
                {
                    nvItemData[i - headSize] = respBuffer[i];
                }
                msg = string.Format("Get NV Item value: OK");
                OnNVOperation(new NVOperationEventArgs(msg));
                return true;
            }
            catch (System.Exception ex)
            {
                OnNVOperation(new NVOperationEventArgs(ex.Message));
                return false;
            }
        }

        public bool NVRead(ushort nvItemID, ref byte[] nvdata)
        {
            string msg = string.Format("Read NV Item {0}", nvItemID);
            OnNVOperation(new NVOperationEventArgs(msg));
            if (nvItemID >= 20000)
            {
                msg = string.Format("NV item is bigger than 20000");
                OnNVOperation(new NVOperationEventArgs(msg));
                return false;
            }

            byte[] data = new byte[128];
            ushort status = 0;
            try
            {
                byte res = QLIB_DIAG_NV_READ_F(phoneHandle, nvItemID, data, data.Length, ref status);
                nvdata = data;
                return true;
            }
            catch (Exception ex)
            {
                OnNVOperation(new NVOperationEventArgs(ex.Message));
                return false;
            }
        }

        public bool NVWrite(ushort nvItemID, byte[] data)
        {
            if (nvItemID >= 20000)
            {
                msg = string.Format("NV item is bigger than 20000");
                OnNVOperation(new NVOperationEventArgs(msg));
                return false;
            }
            ushort status = 0;
            try
            {
                byte res = QLIB_DIAG_NV_WRITE_F(phoneHandle, nvItemID, ref data, data.Length, ref status);
                if (status == 0)
                {
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                OnNVOperation(new NVOperationEventArgs(ex.Message));
                return false;
            }
        }

        public bool NVReadItemEx(ushort nvItemID,ushort SubScription, ref byte[] nvItemData)
        {
            string msg = string.Format("Read NV Item EX {0}, SubScription{1}", nvItemID, SubScription);
            OnNVOperation(new NVOperationEventArgs(msg));
            if (nvItemID >= 20000)
            {
                msg = string.Format("NV item is bigger than 20000");
                OnNVOperation(new NVOperationEventArgs(msg));
                return false;
            }

            byte[] bID = BitConverter.GetBytes(nvItemID);
            byte[] bSub = BitConverter.GetBytes(SubScription);

            byte[] reqBuffer = new byte[512];
            byte[] respBuffer = new byte[512];

            int index = 0;
            reqBuffer[index++] = 0x4B;
            reqBuffer[index++] = 0x30;
            reqBuffer[index++] = 0x01;
            reqBuffer[index++] = 0x00;
            for (int i = 0; i < bID.Length; i++)
            {
                reqBuffer[index++] = bID[i];
            }

            for (int i = 0; i < bSub.Length; i++)
            {
                reqBuffer[index++] = bSub[i];
            }

            int headSize = index;

            short resSize = 0;
            try
            {
                bool result = this.SendSync((short)reqBuffer.Length, reqBuffer, ref resSize, respBuffer);
                if (!result)
                {
                    msg = string.Format("Get NV Item value: Failed.");
                    OnNVOperation(new NVOperationEventArgs(msg));
                    return false;
                }

                int retCheckIndex1 = 4 + bID.Length + bSub.Length + 128 + 0;
                int retCheckIndex2 = 4 + bID.Length + bSub.Length + 128 + 1;
                if (!(respBuffer[retCheckIndex1] == 0x00 && respBuffer[retCheckIndex2] == 0x00))
                {
                    if (respBuffer[retCheckIndex1] == 0x05)
                    {
                        msg = string.Format("Get NV Item value Failed, NV not actived.");
                    }
                    else if (respBuffer[retCheckIndex1] == 0x07)
                    {
                        msg = string.Format("Get NV Item value Failed, NV is Ready Only.");
                    }
                    else
                    {
                        msg = string.Format("Get NV Item value Failed.");
                    }
                    OnNVOperation(new NVOperationEventArgs(msg));
                    return false;
                }

                nvItemData = new byte[resSize];
                for (int i = headSize; i < resSize; i++)
                {
                    nvItemData[i - headSize] = respBuffer[i];
                }
                msg = string.Format("Get NV Item value: OK");
                OnNVOperation(new NVOperationEventArgs(msg));
                return true;
            }
            catch (System.Exception ex)
            {
                OnNVOperation(new NVOperationEventArgs(ex.Message));
                return false;
            }
        }
        public bool NVReadEFSItem(ushort nvItemID, string localPath)
        {
            string msg = string.Format("Read NV EFS Item {0}", nvItemID);
            OnNVOperation(new NVOperationEventArgs(msg));
            if (nvItemID < 20000)
            {
                msg = string.Format("NV item is smaller than 20000");
                OnNVOperation(new NVOperationEventArgs(msg));
                return false;
            }

            string efsPath = string.Format("nv//item_files//rfnv//000{0}", nvItemID);

            byte res = 0;
            try
            {
                res = QLIB_EfsRead(phoneHandle, efsPath, localPath);
                if (res == 0)
                {
                    msg = string.Format("Read efs NV Item Failed.");
                    OnNVOperation(new NVOperationEventArgs(msg));
                    return false;
                }
                msg = string.Format("Read efs NV Item OK.");
                OnNVOperation(new NVOperationEventArgs(msg));
                return true;
            }
            catch (System.Exception ex)
            {
                OnNVOperation(new NVOperationEventArgs(ex.Message));
                return false;
            }
        }
        public bool NVWriteItem(ushort nvItemID, byte[] nvItemData)
        {
            string msg = string.Format("Write NV Item {0}", nvItemID);
            OnNVOperation(new NVOperationEventArgs(msg));
            if (nvItemID >= 20000)
            {
                msg = string.Format("NV item is bigger than 20000");
                OnNVOperation(new NVOperationEventArgs(msg));
                return false;
            }

            byte[] bID = BitConverter.GetBytes(nvItemID);

            byte[] reqBuffer = new byte[512];
            byte[] respBuffer = new byte[512];

            int index = 0;
            reqBuffer[index++] = 0x27;
            for (int i = 0; i < bID.Length; i++)
            {
                reqBuffer[index++] = bID[i];
            }
            for (int i = 0; i < nvItemData.Length; i++)
            {
                reqBuffer[index++] = nvItemData[i];
            }

            int sendSize = 1 + bID.Length + nvItemData.Length;
            short resSize = 0;
            try
            {
                bool result = this.SendSync((short)sendSize, reqBuffer, ref resSize, respBuffer);
                if (!result)
                {
                    msg = string.Format("Write NV Item value: Fail");
                    OnNVOperation(new NVOperationEventArgs(msg));
                    return false;
                }
                msg = string.Format("Write NV Item value: OK");
                OnNVOperation(new NVOperationEventArgs(msg));
                return true;
            }
            catch (System.Exception ex)
            {
                OnNVOperation(new NVOperationEventArgs(ex.Message));
                return false;
            }

        }
        public bool NVWriteItemEx(ushort nvItemID, ushort subScription, byte[] nvItemData)
        {
            string msg = string.Format("Write NV Item EX {0}, SubScription: {1}", nvItemID, subScription);
            OnNVOperation(new NVOperationEventArgs(msg));
            if (nvItemID >= 20000)
            {
                msg = string.Format("NV item is bigger than 20000");
                OnNVOperation(new NVOperationEventArgs(msg));
                return false;
            }

            byte[] bID = BitConverter.GetBytes(nvItemID);
            byte[] bSub = BitConverter.GetBytes(subScription);

            byte[] reqBuffer = new byte[512];
            byte[] respBuffer = new byte[512];

            int index = 0;
            reqBuffer[index++] = 0x4B;
            reqBuffer[index++] = 0x30;
            reqBuffer[index++] = 0x02;
            reqBuffer[index++] = 0x00;
            for (int i = 0; i < bID.Length; i++)
            {
                reqBuffer[index++] = bID[i];
            }

            for (int i = 0; i < bSub.Length; i++)
            {
                reqBuffer[index++] = bSub[i];
            }

            for (int i = 0; i < nvItemData.Length; i++)
            {
                reqBuffer[index++] = nvItemData[i];
            }

            int sendSize = 4 + bID.Length + bSub.Length +  nvItemData.Length;
            short resSize = 0;
            try
            {
                bool result = this.SendSync((short)sendSize, reqBuffer, ref resSize, respBuffer);
                if (!result)
                {
                    msg = string.Format("Write NV Item value: Fail");
                    OnNVOperation(new NVOperationEventArgs(msg));
                    return false;
                }

                int retCheckIndex1 = 4 + bID.Length + bSub.Length + 128 + 0;
                int retCheckIndex2 = 4 + bID.Length + bSub.Length + 128 + 1;
                if (!(respBuffer[retCheckIndex1] == 0x00 && respBuffer[retCheckIndex2] == 0x00))
                {
                    if (respBuffer[retCheckIndex1] == 0x05)
                    {
                        msg = string.Format("Write NV Item value Failed, NV not actived.");
                    }
                    else if (respBuffer[retCheckIndex1] == 0x07)
                    {
                        msg = string.Format("Write NV Item value Failed, NV is Ready Only.");
                    }
                    else
                    {
                        msg = string.Format("Write NV Item value Failed.");
                    }
                    OnNVOperation(new NVOperationEventArgs(msg));
                    return false;
                }
                msg = string.Format("Write NV Item value: OK");
                OnNVOperation(new NVOperationEventArgs(msg));
                return true;
            }
            catch (System.Exception ex)
            {
                OnNVOperation(new NVOperationEventArgs(ex.Message));
                return false;
            }
        }
        public bool NVWriteEFSItem(ushort nvItemID, string localPath)
        {
            string msg = string.Format("Write NV EFS Item {0}", nvItemID);
            OnNVOperation(new NVOperationEventArgs(msg));
            if (nvItemID < 20000)
            {
                msg = string.Format("NV item is smaller than 20000");
                OnNVOperation(new NVOperationEventArgs(msg));
                return false;
            }

            string efsPath = string.Format("nv//item_files//rfnv//000{0}", nvItemID);
            byte res = 0;
            try
            {
                res = QLIB_EfsWrite(phoneHandle,localPath, efsPath);
                if (res == 0)
                {
                    msg = string.Format("Read efs NV Item Failed.");
                    OnNVOperation(new NVOperationEventArgs(msg));
                    return false;
                }
                msg = string.Format("Read efs NV Item OK.");
                OnNVOperation(new NVOperationEventArgs(msg));
                return true;
            }
            catch (System.Exception ex)
            {
                OnNVOperation(new NVOperationEventArgs(ex.Message));
                return false;
            }

        }

        public bool NVBackupToFile(string nvFilterPath, string nvItemBackupPath, string nvEfsBackupFolder)
        {
            string msg = string.Format("Backup NV to file: {0}", nvItemBackupPath);
            OnNVOperation(new NVOperationEventArgs(msg));
            nvItemIDs.Clear();
            nvItemIDs = this.LoadNVFilter(nvFilterPath);
            nvItemIDs.Sort();
            if (nvItemIDs == null)
            {
                msg = string.Format("Load NV Filter failed.");
                OnNVOperation(new NVOperationEventArgs(msg));
                return false;
            }

            this.SendSPC(Encoding.Default.GetBytes("000000"));
            QLIB_NV_SetTargetSupportMultiSIM(phoneHandle, true);

            nvBackupTable.Clear();
            foreach (ushort nvid in nvItemIDs)
            {
                if (!this.IsPhoneConnected())
                {
                    return false;
                }
                if (nvid == 550)
                {
                    byte[] nvItemData = new byte[512];
                    if (this.NVReadItemEx(nvid, 0, ref nvItemData))
                    {
                        nvBackupTable.Add(NV_IMEI_1_INDEX, nvItemData);
                    }
                    if (this.NVReadItemEx(nvid, 1, ref nvItemData))
                    {
                        nvBackupTable.Add(NV_IMEI_2_INDEX, nvItemData);
                    }
                }

                if (nvid < 20000)
                {
                    byte[] nvItemData = new byte[512];
                    if (!this.NVReadItem(nvid,ref nvItemData))
                    {
                        continue;
                    }
                    //nvBackupTable.Add(nvid, Encoding.UTF8.GetString(nvItemData));
                    nvBackupTable.Add(nvid, nvItemData);
                }
                else if (nvid >= 20000 && nvid < 60000)
                {
                    string backupPath = string.Format("{0}\\{1}.efs", nvEfsBackupFolder, nvid);
                    if (!this.NVReadEFSItem(nvid, backupPath))
                    {
                        continue;
                    }
                    nvBackupTable.Add(nvid, backupPath);
                }
            }

//             if (!this.SaveNVItemsData(nvItemBackupPath, nvBackupTable))
//             {
//                 return false;
//             }
            if (!this.SaveNVItemsDataBin(nvItemBackupPath, nvBackupTable))
            {
                return false;
            }
            
            return true;
        }
        public bool NVRestoreFromFile(string nvItemBackupPath, string nvEfsBackupFolder)
        {
            string msg = string.Format("Restore NV from file: {0}", nvItemBackupPath);
            OnNVOperation(new NVOperationEventArgs(msg));

//             if (!this.LoadNVItemsData(nvItemBackupPath))
//             {
//                 return false;
//             }
            if (!this.LoadNVItemsDataBin(nvItemBackupPath))
            {
                return false;
            }

            this.SendSPC(Encoding.Default.GetBytes("000000"));
            QLIB_NV_SetTargetSupportMultiSIM(phoneHandle, true);

            foreach (DictionaryEntry di in this.nvBackupTable)
            {
                if (!this.IsPhoneConnected())
                {
                    return false;
                }
                ushort nvId = (ushort)di.Key;
                if (nvId == NV_IMEI_1_INDEX)
                {
                    byte[] nvData = (byte[])di.Value;
                    this.NVWriteItemEx(550, 0, nvData);
                }
                if (nvId == NV_IMEI_2_INDEX)
                {
                    byte[] nvData = (byte[])di.Value;
                    this.NVWriteItemEx(550, 1, nvData);
                }
                if (nvId < 20000)
                {
                    byte[] nvData = (byte[])di.Value;
                    this.NVWriteItem(nvId, nvData);
                }
                else if (nvId >= 20000 && nvId< 60000)
                {
                    string efsFile = (string)di.Value;
                    this.NVWriteEFSItem(nvId, efsFile);
                }
            }

            return true;
        }
        #endregion

        #region nv operation event
        public event EventHandler<NVOperationEventArgs> NVOperationCallback;
        protected void OnNVOperation(NVOperationEventArgs e)
        {
            EventHandler<NVOperationEventArgs> handler = NVOperationCallback;
            if (handler != null)
            {
                handler(this, e);
            }
        }
        #endregion
    }

    public class NVOperationEventArgs : EventArgs
    {
        public NVOperationEventArgs(string msg)
        {
            this.msg = msg;
        }

        public string msg
        {
            get;
            set;
        }
    }

    public enum QMSL_NV_RESULT_CODE
    {
        // copy from Qlib qlib_defines.h
        ERROR_FREE,								//!<' No error
        MSXML_FAILED_TO_INSTANTIATE,			//!<' Check MSMXL6 is installed on target machine
        MSXML_FAILED_TO_LOAD_SRC,				//!<' Check that source file exists and is well formatted
        MSXML_FAILED_TO_SAVE_SRC,				//!<' Check that target path exists
        MSXML_FAILED_TO_LOAD_DEF,				//!<' Check that definition file exists and is well formatted
        SOURCE_XML_VALIDATION_FAILED,           //!<' Failed to validate source xml
        DEF_XML_VALIDATION_FAILED,              //!<' Failed to validate definition xml
        FAILED_TO_OPEN_QCN,                     //!<' Check that QCN exists or path is valid.  QCN file may be opened by other application
        INDEX_OUT_OF_BOUND,						//!<' Check index
        NV_ITEM_NOT_DEFINED,	                //!<' The NV item doesn't have an definition
        NV_ITEM_NO_VALUE,						//!<' The NV item doesn't not have any values
        NV_ITEM_FAILED_TO_SET_VALUE,			//!<' Failed to set the item value
        NV_ITEM_FAILED_TO_GET_VALUE,			//!<' Failed to get the item value
        NV_ITEM_REDEFINED,						//!<' A NV Item has been defined by a previous load.  The NV item definition is overwritten
        FAILED_TO_OPEN_SRC,						//!<' Failed to open source file
        FAILED_TO_OPEN_QDF,						//!<' Failed to open a file for writing QDF
        FAILED_TO_CONNECT_TO_MOBILE,			//!<' Failed to read/write NVs from/to mobile.  Check phone connection
        FAILED_TO_OPEN_HTML,					//!<' Failed to open HTML file for write access
        FAILED_TO_OPEN_QCN_STORAGE,				//!<' Failed to open a QCN file because QMSL can't get a valid storage
        NVTool_UNKNOWN						    //!<' Unknown
    } ;
}
