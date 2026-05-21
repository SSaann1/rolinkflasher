using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.IO;
using System.IO.Ports;
using Microsoft.Win32;
using System.Runtime.InteropServices;
using System.Diagnostics;
using Microsoft.Win32.SafeHandles;


namespace xPlusProject.QMSL_NET
{
    public class QCPhone_MassStorageDL
    {
        #region dllimport
        const string removeDiskDLL = "RemoveDisk.dll";
        [DllImport(removeDiskDLL, EntryPoint = "RemoveDisk", CallingConvention = CallingConvention.Cdecl)]
        static extern void RemoveDisk();

        [DllImport("DiskSectors.dll", EntryPoint = "GetDiskAllSector", CallingConvention = CallingConvention.Cdecl)]
        static extern int GetDiskAllSector(IntPtr uDiskDevice);

        [DllImport("DiskSectors.dll", EntryPoint = "myFileSeek", CallingConvention = CallingConvention.Cdecl)]
        static extern Int64 MyFileSeek(IntPtr uDiskDevice, Int64 distance, int moveMethod);

        [DllImport("DiskSectors.dll", EntryPoint = "ResetByMassStorage", CallingConvention = CallingConvention.Cdecl)]
        static extern bool _ResetByMassStorage(IntPtr uDiskDevice);
        #endregion

        #region construct
        public QCPhone_MassStorageDL()
        {
        }
        #endregion

        #region members
        private IntPtr udiskDevice;
        private EMMCFileList swFileList;
        QCPhone_DLPort dlPort;
        int SectorSize;
        string imagesPath;
        string msg = string.Empty;
        string comportName = string.Empty;
        //static Mutex locker = new Mutex();
        #endregion

        #region properties
        public string ComportName
        {
            get { return this.comportName; }
        }
        public string Version
        {
            get { return "Mass Storage Mode"; }
        }
        #endregion

        #region privatemethods
        private string FindUdiskPathByComportUsingParentID(string portInstance, string serialNum)
        {
            // find composite device parentID
            string compositeDeviceParentID = string.Empty;
            string reg9006PortPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}", portInstance);
            RegistryKey reg9006Port = Registry.LocalMachine.OpenSubKey(reg9006PortPath);
            if (reg9006Port == null)
            {
                msg = string.Format("Regkey:{0} is null.", reg9006PortPath);
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                return string.Empty;
            }

            object obj = reg9006Port.GetValue("ParentIdPrefix");
            if (obj == null)
            {
                msg = string.Format("Get parentIDPrefix failed.", reg9006PortPath);
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                return string.Empty;
            }
            compositeDeviceParentID = obj.ToString();

            // find udisk device parentID
            string udiskDeviceParentID = string.Empty;
            string udiskDeviceInstance = string.Format("USB\\VID_05C6&PID_9006&MI_14\\{0}&0014", compositeDeviceParentID);
            string reg9006MI14PortPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}", udiskDeviceInstance);
            RegistryKey reg9006MI14Port = Registry.LocalMachine.OpenSubKey(reg9006MI14PortPath);
            if (reg9006MI14Port == null)
            {
                msg = string.Format("Regkey:{0} is null.", reg9006MI14PortPath);
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                return string.Empty;
            }

            object obj2 = reg9006MI14Port.GetValue("ParentIdPrefix");
            if (obj2 == null)
            {
                msg = string.Format("Get parentIDPrefix failed.", reg9006MI14PortPath);
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                return string.Empty;
            }
            udiskDeviceParentID = obj2.ToString();

            // Check udisk present
            string massStorgeGUID = "#{53f56307-b6bf-11d0-94f2-00a0c91efb8b}";
            string regQCEmmcDisksPath = "SYSTEM\\CurrentControlSet\\Enum\\USBSTOR\\Disk&Ven_Qualcomm&Prod_MMC_Storage&Rev_1.00";
            RegistryKey qcEmmcDisksKey = Registry.LocalMachine.OpenSubKey(regQCEmmcDisksPath);
            if (qcEmmcDisksKey == null)
            {
                msg = string.Format("Regkey {0} is null", regQCEmmcDisksPath);
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                return string.Empty;
            }

            string[] udiskDevices = qcEmmcDisksKey.GetSubKeyNames();
            if (udiskDevices == null)
            {
                msg = string.Format("No udiskdevices in regKey{0}", regQCEmmcDisksPath);
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                return string.Empty;
            }
            foreach (string uDisk in udiskDevices)
            {
                string uDiskPath = string.Format("{0}\\{1}", regQCEmmcDisksPath, uDisk);
                RegistryKey uDiskKey = Registry.LocalMachine.OpenSubKey(uDiskPath);
                if (uDiskKey == null)
                {
                    continue;
                }
                if (uDisk.Contains(udiskDeviceParentID))
                {
                    string diskPath = "\\\\?\\usbstor#disk&ven_qualcomm&prod_mmc_storage&rev_1.00#" + uDisk + massStorgeGUID;
                    //string serialNum = instanceID.Substring(instanceID.LastIndexOf("\\")+1);
                    if (IsUDiskPresent(diskPath, serialNum))
                    {
                        msg = string.Format("Find udisk device {0}", diskPath);
                        OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                        return diskPath;
                    }
                }
            }
            msg = string.Format("Not Find udisk device");
            OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
            return string.Empty;
        }
        private string FindUdiskPathByComport(string portName, string serialNum)
        {
            string containerID = GetContainerID(portName);
            if (string.IsNullOrEmpty(containerID))
            {
                msg = string.Format("Not find containerID of comport: {0}", portName);
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                return string.Empty;
            }
            string uDiskPath = FindUdiskPathByContainerID(containerID, serialNum);
            if (string.IsNullOrEmpty(uDiskPath))
            {
                msg = string.Format("Not find Udisk path of comport: {0}", portName);
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                return string.Empty;
            }
            msg = string.Format("Find Udisk: {0}", uDiskPath);
            OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
            return uDiskPath;
        }
        private bool IsUDiskPresent(string diskPath, string serialNum)
        {
            diskPath = diskPath.Replace("\\", "#");
            diskPath = "SYSTEM\\CurrentControlSet\\Control\\DeviceClasses\\{53f56307-b6bf-11d0-94f2-00a0c91efb8b}\\" + diskPath;
            RegistryKey rsg = Registry.LocalMachine.OpenSubKey(diskPath);
            if (rsg != null)
            {
                rsg = rsg.OpenSubKey("#\\Control");
                //rsg = rsg.OpenSubKey("Control");
                if (rsg == null)
                {
                    RegistryKey rsglower = Registry.LocalMachine.OpenSubKey(diskPath);
                    object diskInstance = rsglower.GetValue("DeviceInstance");
                    if (diskInstance != null)
                    {
                        if (diskInstance.ToString().Contains(serialNum))
                        {
                            return true;
                        }
                    }

                    msg = string.Format("Regkey:{0} is null.", diskPath + "#\\Control");
                    OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                    return false;
                }
                int linked = (int)rsg.GetValue("Linked");
                if (linked == 1)
                {
                    msg = string.Format("Find udisk linked, {0}", diskPath);
                    OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                    return true;
                }
                msg = string.Format("Find udisk not linked, {0}", diskPath);
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                return false;
            }
            msg = string.Format("udisk not linked, {0}", diskPath);
            OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
            return false;
        }
        private string GetContainerID(string portname)
        {
            string reg9006PortsPath = "SYSTEM\\CurrentControlSet\\Enum\\USB\\VID_05C6&PID_9006&MI_00";
            RegistryKey reg9006Ports = Registry.LocalMachine.OpenSubKey(reg9006PortsPath);
            if (reg9006Ports == null)
            {
                msg = string.Format("Regkey:{1} is null.", reg9006PortsPath);
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                return string.Empty;
            }
            string[] ports = reg9006Ports.GetSubKeyNames();
            if (ports == null)
            {
                msg = string.Format("No ports find in {0}", reg9006PortsPath);
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                return string.Empty;
            }

            foreach (string port in ports)
            {
                string portParametersPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\USB\\VID_05C6&PID_9006&MI_00\\{0}\\Device Parameters", port);
                RegistryKey portParametersKey = Registry.LocalMachine.OpenSubKey(portParametersPath);
                if (portParametersKey == null)
                {
                    continue;
                }
                object findPortName = portParametersKey.GetValue("PortName");
                if (findPortName == null)
                {
                    continue;
                }

                // find matched comport
                if (portname.Equals(findPortName.ToString()))
                {
                    string portPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\USB\\VID_05C6&PID_9006&MI_00\\{0}", port);
                    RegistryKey portKey = Registry.LocalMachine.OpenSubKey(portPath);
                    object containerID = portKey.GetValue("ContainerID");
                    if (containerID == null)
                    {
                        msg = string.Format("Get containerID failed. {0}", portPath);
                        OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                        return string.Empty;
                    }
                    return containerID.ToString();
                }
            }
            msg = string.Format("Not find containerID");
            OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
            return string.Empty;
        }
        private string FindUdiskPathByContainerID(string containerID, string serialNum)
        {
            string massStorgeGUID = "#{53f56307-b6bf-11d0-94f2-00a0c91efb8b}";
            string regQCEmmcDisksPath = "SYSTEM\\CurrentControlSet\\Enum\\USBSTOR\\Disk&Ven_Qualcomm&Prod_MMC_Storage&Rev_1.00";
            RegistryKey qcEmmcDisksKey = Registry.LocalMachine.OpenSubKey(regQCEmmcDisksPath);
            if (qcEmmcDisksKey == null)
            {
                msg = string.Format("Regkey {0} is null", regQCEmmcDisksPath);
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                return string.Empty;
            }

            string[] udiskDevices = qcEmmcDisksKey.GetSubKeyNames();
            if (udiskDevices == null)
            {
                msg = string.Format("No udiskdevices in regKey{0}", regQCEmmcDisksPath);
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                return string.Empty;
            }
            foreach (string uDisk in udiskDevices)
            {
                string uDiskPath = string.Format("{0}\\{1}", regQCEmmcDisksPath, uDisk);
                RegistryKey uDiskKey = Registry.LocalMachine.OpenSubKey(uDiskPath);
                if (uDiskKey == null)
                {
                    continue;
                }
                object findDiskContainerID = uDiskKey.GetValue("ContainerID");
                if (findDiskContainerID == null)
                {
                    continue;
                }
                if (containerID.Equals(findDiskContainerID.ToString()))
                {
                    string diskPath = "\\\\?\\usbstor#disk&ven_qualcomm&prod_mmc_storage&rev_1.00#" + uDisk + massStorgeGUID;
                    //string serialNum = instanceID.Substring(instanceID.LastIndexOf("\\")+1);
                    if (IsUDiskPresent(diskPath, serialNum))
                    {
                        msg = string.Format("Find udisk device {0}", diskPath);
                        OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                        return diskPath;
                    }
                }
            }
            msg = string.Format("Not Find udisk device");
            OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
            return string.Empty;
        }
        private bool UpdateGptPatch(string gptMainFileName, int gptMainSectors,string gptBackupFileName, int gptBackupSectors)
        {
            string gptMainFilePath = string.Format("{0}\\{1}", this.imagesPath, gptMainFileName);
            string gptBackupFilePath = string.Format("{0}\\{1}", this.imagesPath, gptBackupFileName);
            msg = string.Format("Start update GPT");
            OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));

            if (!File.Exists(gptMainFilePath) || !File.Exists(gptBackupFilePath))
            {
                msg = string.Format("File not exists? {0}", gptMainFilePath);
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                msg = string.Format("File not exists? {0}", gptBackupFilePath);
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                return false;
            }
            DotNetParserPartition parserPartition = new DotNetParserPartition(gptMainFilePath, gptBackupFilePath, SectorSize);
            try
            {
            	bool result = parserPartition.LoadPatchFile();
                if (!result)
                {
                    OnMassStorageMessageUpdate(new MassStorageEventArgs(parserPartition.ErrMsg));
                    return false;
                }
                result = parserPartition.PatchGPTPartition();
                if (!result)
                {
                    OnMassStorageMessageUpdate(new MassStorageEventArgs(parserPartition.ErrMsg));
                    return false;
                }
            }
            catch (System.Exception ex)
            {
                OnMassStorageMessageUpdate(new MassStorageEventArgs(ex.Message));
                return false;
            }

            byte[] mainGPTBuffer = parserPartition.GetMainGPTImage();
            byte[] backupGPTBuffer = parserPartition.GetBackupGPTImage();

            if (mainGPTBuffer == null || backupGPTBuffer == null)
            {
                msg = string.Format("GPT buffer is null");
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                return false;
            }
            int mainGPTLength = mainGPTBuffer.Length;
            int backupGPTLength = backupGPTBuffer.Length;

            #region calucate headerCRC
            // calucate header crc
            int headercrc = 0;
            byte[] headbytes = new byte[4];
            for (int i = 0; i < 3; i++)
            {
                headbytes[i] = mainGPTBuffer[528 + i];
            }
            headercrc = BitConverter.ToInt32(headbytes, 0);
            string gptMainHeadCRC = headercrc.ToString("X");
            msg = string.Format("GPT main header CRC:{0}", gptMainHeadCRC);
            OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
            for (int i = 0; i < 3; i++)
            {
                headbytes[i] = mainGPTBuffer[600 + i];
            }
            headercrc = BitConverter.ToInt32(headbytes, 0);
            string gptMainArrayCRC = headercrc.ToString("X");
            msg = string.Format("GPT main array CRC:{0}", gptMainArrayCRC);
            OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));

            // crc
            for (int i = 0; i < 3; i++)
            {
                headbytes[i] = backupGPTBuffer[backupGPTLength - 512 + 16 + i];
            }
            headercrc = BitConverter.ToInt32(headbytes, 0);
            string gptBackupHeadCRC = headercrc.ToString("X");
            msg = string.Format("GPT backup header CRC:{0}", gptBackupHeadCRC);
            OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));

            for (int i = 0; i < 3; i++)
            {
                headbytes[i] = backupGPTBuffer[backupGPTLength - 512 + 88 + i];
            }
            headercrc = BitConverter.ToInt32(headbytes, 0);
            string gptBackupArrayCRC = headercrc.ToString("X");
            msg = string.Format("GPT backup array CRC:{0}", gptBackupArrayCRC);
            OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));

            #endregion

            try
            {
                bool result = WriteGpt(mainGPTBuffer, mainGPTLength, 0, gptMainSectors, udiskDevice);
                if (!result)
                {
                    return false;
                }
                result = WriteGpt(backupGPTBuffer, backupGPTLength, SectorSize - gptBackupSectors, gptBackupSectors, udiskDevice);
                if (!result)
                {
                    return false;
                }
                return true;
            }
            catch (System.Exception ex)
            {
                OnMassStorageMessageUpdate(new MassStorageEventArgs(ex.Message));
                return false;
            }
        }

        private bool WriteGpt(byte[] buffer, long length, Int64 startSector, int sectors, IntPtr uDiskDeviceHandle)
        {
            if (length > sectors * 512)
            {
                msg = string.Format("GPT buffer length:{0} is bigger than sectors size:{1}", length, sectors * 512);
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                return false;
            }

            const int BLOCK_SIZE = 0x200;
            int fileSectors = (int)length / BLOCK_SIZE;
            int remainder = (int)length % BLOCK_SIZE;

            if (remainder != 0)
            {
                fileSectors++;
            }
            msg = string.Format("GPT file secotrs:{0}", fileSectors);
            OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));

            Int64 pos = (Int64)startSector * 512;
            Int64 ret = MyFileSeek(uDiskDeviceHandle, pos, 0);

            if (ret == 0xFFFFFFFF)
            {
                msg = string.Format("Seek position:{0} on udisk returns:{1}", pos, ret);
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                return false;
            }

            byte[] copyBuffer = new byte[fileSectors * 512];
            buffer.CopyTo(copyBuffer, 0);

            int writtenLength = 0;
            //NativeOverlapped overlapped = new NativeOverlapped();
            try
            {
                bool result = Kernel32.WriteFile(uDiskDeviceHandle, copyBuffer, fileSectors * 512, out writtenLength, IntPtr.Zero);
                if (!result)
                {
                    msg = string.Format("Write GPT file failed");
                    OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                    return false;
                }
                msg = string.Format("Write GPT file: {0}, Total:{1}", writtenLength/512, fileSectors);
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                return true;
            }
            catch (System.Exception ex)
            {
                OnMassStorageMessageUpdate(new MassStorageEventArgs(ex.Message));
                return false;
            }
        }

        private bool WriteSingleFile(IntPtr udiskDeviceHandle, SWFileInfo fileInfo, ref uint porgress)
        {
            const int BLOCK_SIZE = 0x200;
            string filePath = this.imagesPath + "\\" + fileInfo.FileName;
            if (!File.Exists(filePath))
            {
                msg = string.Format("File not exists:{0}", filePath);
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                return false;
            }
            msg = string.Format("Start write file: {0}", fileInfo.FileName);
            OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
            FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);

            long fileSize = fs.Length;
            long fileSectors = fileSize / BLOCK_SIZE;
            long remainder = fileSize % BLOCK_SIZE;
            if (remainder != 0)
            {
                fileSectors++;
            }
            msg = string.Format("Total blocks:{0}", fileSectors);
            OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));

            if (fileSectors < long.Parse(fileInfo.NumPartitionSectors) || long.Parse(fileInfo.NumPartitionSectors) == 0)
            {
                fileInfo.NumPartitionSectors = fileSectors.ToString();
            }

            try
            {
                fs.Seek(long.Parse(fileInfo.SectorOffset) * 512, SeekOrigin.Begin);
                fileSize -= long.Parse(fileInfo.SectorOffset) * 512;
            }
            catch (System.Exception ex)
            {
                OnMassStorageMessageUpdate(new MassStorageEventArgs(ex.Message));
                return false;
            }
            fileSectors = long.Parse(fileInfo.NumPartitionSectors) * 512;

            const int MAX_WRITE_SIZE = 1 * 1024 * 1024;
            int nWritened = 0;
            int writeLength = 0;
            long nWriteBlock = 0;
            long nReadBufLen = 0;
            Byte[] szWriteBuf = new Byte[MAX_WRITE_SIZE];
            bool bMore = false;

            do
            {
                if (fileSize > MAX_WRITE_SIZE)
                {
                    nWriteBlock = MAX_WRITE_SIZE;
                    nReadBufLen = nWriteBlock;
                    bMore = true;
                }
                else
                {
                    long nSectors = fileSize % 512;
                    if (nSectors == 0)
                    {
                        nWriteBlock = fileSize;
                    }
                    else
                    {
                        nWriteBlock = (fileSize / 512 + 1) * 512;
                    }
                    nReadBufLen = fileSize;
                    bMore = false;
                }

                szWriteBuf = new Byte[nWriteBlock + 1];
                fs.Seek(writeLength, SeekOrigin.Begin);
                fs.Read(szWriteBuf, 0, (int)nReadBufLen);

                Int64 pos = Int64.Parse(fileInfo.StartSector) * 512 + writeLength;
                Int64 ret = MyFileSeek(udiskDeviceHandle, pos, 0);
                if (ret == 0xFFFFFFFF)
                {
                    msg = string.Format("Seek position:{0} on udisk returns:{1}", pos, ret);
                    OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                    fs.Close();
                    return false;
                }

                //NativeOverlapped overlapped = new NativeOverlapped();
                //bool result = Kernel32.WriteFile(udiskDevice, szWriteBuf, (int)nWriteBlock, out nWritened,ref overlapped);
                bool result = false;

                try
                {
                    Thread.Sleep(10);
                    result = Kernel32.WriteFile(udiskDeviceHandle, szWriteBuf, (int)nWriteBlock, out nWritened, IntPtr.Zero);
                    if (!result)
                    {
                        Thread.Sleep(10);
                        result = Kernel32.WriteFile(udiskDeviceHandle, szWriteBuf, (int)nWriteBlock, out nWritened, IntPtr.Zero);
                        if (!result)
                        {
                            msg = string.Format("Write file failed.");
                            OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                            fs.Close();
                            return false;
                        }
                        
                    }
                }
                catch (System.Exception ex)
                {
                    OnMassStorageMessageUpdate(new MassStorageEventArgs(ex.Message));
                    return false;
                }
                
                fileSize -= nWriteBlock;
                writeLength += (int)nWriteBlock;
                msg = string.Format("File: {2}, Data {0} bytes writtend, Total:{1}", writeLength, fileSectors,fileInfo.FileName);
                porgress += (uint)nWriteBlock;
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg,false));
                Thread.Sleep(10);
            } while (bMore);
            Thread.Sleep(50);
            fs.Close();
            msg = string.Format("Write File: {0}, Start Sector:{1} OK", fileInfo.FileName, fileInfo.StartSector);
            OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
            return true;
        }
        #endregion

        #region methods
        public static bool IsSystemWinXP()
        {
            //获取系统信息
            System.OperatingSystem osInfo = System.Environment.OSVersion;
            //获取操作系统ID
            System.PlatformID platformID = osInfo.Platform;
            //获取主版本号
            int versionMajor = osInfo.Version.Major;
            //获取副版本号
            int versionMinor = osInfo.Version.Minor;

            if (versionMajor == 5)
            {
                return true;
            }
            return false;
        }
        public void RemoveUDisk()
        {
            bool result = File.Exists(removeDiskDLL);
            if (!IsSystemWinXP())
            {
                RemoveDisk();
                Thread.Sleep(2000);
            }
        }

        delegate void RemoveDiskFunc();
        public void RemoveUDiskDync()
        {
            if (!File.Exists(removeDiskDLL))
            {
                return;
            }
            //1. 动态加载C++ Dll
            int hModule = Kernel32.LoadLibrary(removeDiskDLL);
            if (hModule == 0) return;

            //2. 读取函数指针
            IntPtr intPtr = Kernel32.GetProcAddress(hModule, "RemoveDisk");

            //3. 将函数指针封装成委托
            RemoveDiskFunc removeDiskFunc = (RemoveDiskFunc)Marshal.GetDelegateForFunctionPointer(intPtr, typeof(RemoveDiskFunc));

            //4. 测试
            try
            {
                removeDiskFunc();
            }
            catch (System.Exception ex)
            {
                ;
            }
            Kernel32.FreeLibrary(hModule);
        }
        public bool Open(uint comport)
        {
            dlPort = new QCPhone_DLPort();
            if (!this.dlPort.Open(comport, 5))
            {
                msg = string.Format("Open port:{0}, failed", comport);
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                return false;
            }
            this.comportName = string.Format("COM{0}", comport);
            msg = string.Format("Open port:{0}, OK", comport);
            OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
            return true;
        }
        public bool Open(string comportName)
        {
            uint comport = uint.Parse(comportName.Remove(0, 3));
            return Open(comport);
        }
        public void Close()
        {
            if (this.dlPort == null)
            {
                return;
            }
            this.dlPort.Close();
        }

        public void CloseMassStorage()
        {
            Kernel32.CloseHandle(udiskDevice);
        }

        public bool Reset()
        {
            this.CloseMassStorage();
            this.ResetByMassStorage();
            Thread.Sleep(2000);
            this.ResetBySerial();
            return true;
        }

        public bool ResetBySerial()
        {
            byte[] wBuff = new byte[] { 0x07, 0x00, 0x00, 0x00, 0x08, 0x00, 0x00, 0x00 };
            byte[] rBuff = new byte[1024];
            try
            {
                bool result = this.dlPort.Send(wBuff, wBuff.Length);
                if (!result)
                {
                    msg = string.Format("Send reset command failed");
                    OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                    return false;
                }
                Thread.Sleep(500);
                this.dlPort.Close();
                this.dlPort.Dispose();
                msg = string.Format("Send reset command OK");
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                return true;
            }
            catch (System.Exception ex)
            {
                OnMassStorageMessageUpdate(new MassStorageEventArgs(ex.Message));
                return false;
            }
        }
        public bool ResetByMassStorage()
        {
            bool result = false;
            try
            {
                result = _ResetByMassStorage(udiskDevice);
            }
            catch (System.Exception ex)
            {
                OnMassStorageMessageUpdate(new MassStorageEventArgs(ex.Message));
                return false;
            }

            if (!result)
            {
                OnMassStorageMessageUpdate(new MassStorageEventArgs("Reset SCSI Fail."));
            }
            else
            {
                OnMassStorageMessageUpdate(new MassStorageEventArgs("Reset SCSI Pass."));
            }
            return result;
        }
        public bool LoadImages(string imagesFolderPath)
        {
            this.imagesPath = imagesFolderPath;
            this.swFileList = new EMMCFileList();
            try
            {
                this.swFileList = EMMCFileList.Load(imagesPath);
                if (this.swFileList == null)
                {
                    msg = string.Format("LoadImages:{0} fail", imagesPath);
                    OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                    return false;
                }
                return true;
            }
            catch (System.Exception ex)
            {
                OnMassStorageMessageUpdate(new MassStorageEventArgs(ex.Message));
                return false;
            }
        }
        public bool InitialMassStorageDevice(string portInstance, string serialNum)
        {
            string msg = string.Empty;
            string massStorageDevicePath = FindUdiskPathByComportUsingParentID(portInstance, serialNum);
            if (string.IsNullOrEmpty(massStorageDevicePath))
            {
                return false;
            }

            udiskDevice = IntPtr.Zero;
            try
            {
                RemoveUDiskDync();
                //RemoveDisk();
                udiskDevice = Kernel32.CreateFile(massStorageDevicePath,
                    NativeFileAccess.GENERIC_READ | NativeFileAccess.GENERIC_WRITE,
                    NativeFileShare.FILE_SHARE_READ | NativeFileShare.FILE_SHARE_WRITE,
                    IntPtr.Zero,
                    NativeFileMode.OPEN_EXISTING,
                    NativeFileFlag.FILE_FLAG_NO_BUFFERING | NativeFileFlag.FILE_FLAG_WRITE_THROUGH,
                    IntPtr.Zero);
            }
            catch (System.Exception ex)
            {
                OnMassStorageMessageUpdate(new MassStorageEventArgs(ex.Message));
                return false;
            }
            if (udiskDevice == IntPtr.Zero)
            {
                msg = string.Format("Create udisk handle failed.");
                OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                return false;
            }
            this.SectorSize = GetDiskAllSector(udiskDevice);
            return true;
        }
        public bool InitialMassStorageDeviceWithDevIns(string deviceIns)
        {
            return false;
        }
        public bool DownloadImages(string downloadMethod, ref uint progress)
        {
            if (this.swFileList.FileInfos.Count <= 0)
            {
                return false;
            }
            if (udiskDevice == IntPtr.Zero)
            {
                return false;
            }

            int gptMainSectors = 0;
            int gptBackupSectors = 0;
            string gptMainFileName = string.Empty;
            string gptBackupFileName = string.Empty;
            foreach (SWFileInfo fileInfo in this.swFileList.FileInfos)
            {
                if (fileInfo.FileName.Length == 0)
                {
                    continue;
                }

                if (int.Parse(fileInfo.PhysicalPartitionNumber) > 0)
                {
                    continue;
                }

                if (fileInfo.FileName.Contains(""))
                {
                }

                if (downloadMethod == DLMethod.BackupUserdata)
                {
                    if (fileInfo.FileName.ToLower().Contains("userdata"))
                    {
                        msg = string.Format("Upgrade mode skip file: {0}", fileInfo.FileName);
                        OnMassStorageMessageUpdate(new MassStorageEventArgs(msg));
                        continue;
                    }
                }

                #region program gpt 
                if (fileInfo.FileName.Contains("gpt_main"))
                {
                    gptMainFileName = fileInfo.FileName;
                    gptMainSectors = int.Parse(fileInfo.NumPartitionSectors);
                    if (gptBackupSectors == 0)
                    {
                        continue;
                    }
                }

                if (fileInfo.FileName.Contains("gpt_backup"))
                {
                    gptBackupFileName = fileInfo.FileName;
                    gptBackupSectors = int.Parse(fileInfo.NumPartitionSectors);
                    if (gptMainSectors == 0)
                    {
                        continue;
                    }
                }

                if (gptBackupSectors != 0 && gptMainSectors != 0)
                {
                    if (!UpdateGptPatch(gptMainFileName, gptMainSectors, gptBackupFileName, gptBackupSectors))
                    {
                        Kernel32.CloseHandle(udiskDevice);
                        return false;
                    }
                    gptMainSectors = 0;
                    gptBackupSectors = 0;
                    continue;
                }
                #endregion

                #region program image sectors
                if (!WriteSingleFile(udiskDevice, fileInfo, ref progress))
                {
                    Kernel32.CloseHandle(udiskDevice);
                    return false;
                }
                #endregion
            }
            return true;
        }
        #endregion

        #region mass stroage event
        public event EventHandler<MassStorageEventArgs> MassStorageCallback;
        protected void OnMassStorageMessageUpdate(MassStorageEventArgs e)
        {
            EventHandler<MassStorageEventArgs> handler = MassStorageCallback;
            if (handler != null)
            {
                handler(this, e);
            }
        }
        #endregion
    }


    public class MassStorageEventArgs : EventArgs
    {
        public MassStorageEventArgs(string msg)
        {
            this.msg = msg;
            this.IsLogToFile = true;
        }

        public MassStorageEventArgs(string msg, bool isLogToFile)
        {
            this.msg = msg;
            this.IsLogToFile = isLogToFile;
        }

        public string msg
        {
            get;
            set;
        }

        public bool IsLogToFile
        {
            get;
            set;
        }
    }

    public static class DLMethod
    {
        const string fullErase = "Erase All(Initial Download)";
        const string backupRF = "Backup/Restore Factory info,RF parameters";
        const string backupRFandID = "Backup/Restore factory info,RF,product ID(IMEI,MEID...)";
        const string backupUserdata = "Backup/Restore factory info,RF,product ID(IMEI,MEID...) and User Data";

        public static string FullErase
        {
            get { return fullErase; }
        }
        public static string BackupRF
        {
            get { return backupRF; }
        }
        public static string BackupRFandID
        {
            get { return backupRFandID; }
        }
        public static string BackupUserdata
        {
            get { return backupUserdata; }
        }
    }
}
