using DotNetLicensing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Serialization;
using System.Xml;
using xPlus.Utility;
using xPlusProject.QCPortView;
using System.Security.Cryptography.Xml;
using System.Diagnostics;
using Utility;

namespace QFILNET
{
    public class DLMgr
    {
        #region members
        Config config;
        QCPortViewer qcPortViewer;
        List<DLThread> dlThreads = new List<DLThread>();
        List<int> threadIDs = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8 };
        string licPath = AppDomain.CurrentDomain.BaseDirectory + "license.lic";
        string _sfile = AppDomain.CurrentDomain.BaseDirectory + "DataInfo.dll";
        #endregion

        private DLMgr()
        {
            foreach (var process in Process.GetProcessesByName("adb"))
            {
                process.Kill();
            }
            config = Config.Load();
            qcPortViewer = new QCPortViewer();
            ADB.StartServer();
        }
        static DLMgr instance = new DLMgr();
        public static DLMgr Instance
        {
            get
            {
                return instance;
            }
        }

        #region props
        public List<QCPort> QCPorts
        {
            get 
            {
                return qcPortViewer.QCPorts;
            }
        }
        public string VersionPath
        {
            get { return config.SWPath; }
            set { config.SWPath = value; config.Save(); }
        }

        public DLMethod DLMethod
        {
            get { return config.DLMethod; }
            set { config.DLMethod = value; config.Save(); }
        }

        public bool SaveLog
        {
            get { return config.SaveLog; }
            set { config.SaveLog = value; config.Save(); }
        }

        public bool IsAutoStart
        {
            get { return config.IsAutoStart; }
            set { config.IsAutoStart = value; config.Save(); }
        }

        public List<DLThread> DLThreads
        {
            get { return dlThreads; }
        }

        public bool IsRunning
        {
            get
            {
                foreach (var dlthread in dlThreads)
                {
                    if (dlthread.State == DLState.Downloading)
                        return true;
                }
                return false;
            }
        }

        bool soloMode = false;
        public bool SoloMode
        {
            get { return soloMode; }
            set { soloMode = value; }
        }
        #endregion

        #region events
        public delegate void DeviceChangedHandler(object sender, DeviceChangedEventArgs e);
        public event DeviceChangedHandler DeviceAdded;
        void OnDeviceAdded(DLThread thread)
        {
            if (DeviceAdded != null)
            {
                DeviceAdded(this, new DeviceChangedEventArgs(thread));
            }
        }

        public event DeviceChangedHandler DeviceRemoved;
        void OnDeviceRemoved(DLThread thread)
        {
            if (DeviceRemoved != null)
            {
                DeviceRemoved(this, new DeviceChangedEventArgs(thread));
            }
        }
        #endregion

        public void ClearPortMap()
        {
            config.PortMap.Clear();
            config.Save();
            dlThreads.Clear();
        }

        volatile bool isWatching = false;
        Thread t;
        public void StartWatching()
        {
            if (isWatching)
            {
                return;
            }
            isWatching = true;
            //ADB.StartServer();
            t = new Thread(WatchingProcess);
            t.IsBackground = true;
            t.Start();
        }

        public void StopWatching()
        {
            isWatching = false;
            t.Join();
        }

        public string GetResourceTextFile(string filename)
        {
            string result = string.Empty;

            using (Stream stream = this.GetType().Assembly.
                       GetManifestResourceStream("QFILNET." + filename))
            {
                using (StreamReader sr = new StreamReader(stream))
                {
                    result = sr.ReadToEnd();
                }
            }
            return result;
        }

        public void Initialize()
        {
            foreach (var port in config.PortMap)
            {
                DLThread dlThread = new DLThread(port.ThreadID, port.PortIndex);
                dlThreads.Add(dlThread);
            }

            // license 验证相关
            string license = System.IO.File.OpenText("license.lic").ReadToEnd();
            string publicKey = GetResourceTextFile("public_key.xml");

            DateTime expireTime = DateTime.MinValue; ;
            int count = 0;
            List<string> cachineCodes = new List<string>();

            LicenseVerifyHelp.LicenseVerifyLibVerifyLicense(license, publicKey,
                ref expireTime, ref count, ref cachineCodes);

            /** 
            // 反序列化License
            ProAteLicense lic = XmlConfigHelper.DecryptAndDeserialize<ProAteLicense>(licPath);
            // 读公钥
            //string xmlString = new LicenseAdmin().LoadKeyPairs("public.xml");
            string xmlString = GetResourceTextFile("public.xml");
            RSA rSA = RSA.Create();
            rSA.FromXmlString(xmlString);

            // 验证公钥签名
            XmlElement signatureXmlElement = lic.SignatureXmlElement;
            lic.SignatureXmlElement = null;
            using (MemoryStream memoryStream = new MemoryStream())
            {
                new XmlSerializer(lic.GetType()).Serialize(memoryStream, lic);
                memoryStream.Position = 0L;
                XmlDocument xmlDocument = new XmlDocument();
                xmlDocument.Load(memoryStream);
                SignedXml signedXml = new SignedXml(xmlDocument);
                signedXml.LoadXml(signatureXmlElement);
                if (!signedXml.CheckSignature(rSA))
                {
                    MessageBox.Show("Lic Invalid!");
                    Environment.Exit(0);
                }
            }

            if (!File.Exists(_sfile))
            {
                LicInfo _l = new LicInfo();
                _l.LastUsedTime = DateTime.Now;
                _l.ExecutedTimes = 0;
                XmlConfigHelper.EncryptAndSerialize(_sfile, _l);
            }

            // 反序列化使用记录文件
            LicInfo licInfo = XmlConfigHelper.DecryptAndDeserialize<LicInfo>(_sfile);
            if (licInfo.LastUsedTime > lic.ExpireTime)
            {
                MessageBox.Show("Lic out of date!");
                Environment.Exit(0);
            }

            if(lic.ExecutionTimes != 0 && licInfo.ExecutedTimes > lic.ExecutionTimes)
            {
                MessageBox.Show("Lic out of times!");
                Environment.Exit(0);
            }

            licInfo.LastUsedTime = DateTime.Now;
            XmlConfigHelper.EncryptAndSerialize(_sfile, licInfo);
            **/
        }

        List<QCPort> tempPorts = new List<QCPort>();
        static object locker = new object();
        void WatchingProcess()
        {
            while (isWatching)
            {
                try
                {
                    lock (locker)
                    {
                        qcPortViewer.Refresh();
                        Thread.Sleep(500);


                        List<QCPort> leftPorts = qcPortViewer.QCPorts.Except(tempPorts).ToList();
                        List<QCPort> removedPorts = tempPorts.Except(qcPortViewer.QCPorts).ToList();

                        //Port Added
                        foreach (var qcport in leftPorts)
                        {
                            if (!tempPorts.Contains(qcport))
                            {
                                tempPorts.Add(qcport);
                            }

                            DLThread t = GetThreadByPort(qcport);
                            if (t == null)
                            {
                                int threadID = DistributeThreadID();
                                if (threadID == 0)
                                {
                                    continue;
                                }
                                DLThread dlThread = new DLThread(threadID, qcport.PortIndex);
                                OnDeviceAdded(dlThread);
                                dlThread.QCPortInstance = qcport;
                                dlThread.ConnectPort();
                                dlThreads.Add(dlThread);
                                PortThreadPair ptp = new PortThreadPair() { ThreadID = threadID, PortIndex = qcport.PortIndex };
                                if (!config.PortMap.Contains(ptp))
                                {
                                    config.PortMap.Add(ptp);
                                }
                                config.Save();
                                if (IsAutoStart)
                                {
                                    dlThread.StartDownload();
                                }
                            }
                            else if (t.State == DLState.Disconnect)
                            {
                                OnDeviceAdded(t);
                                t.QCPortInstance = qcport;
                                t.ConnectPort();
                                if (IsAutoStart)
                                {
                                    t.StartDownload();
                                }
                            }
                        }

                        Thread.Sleep(200);
                        // port removed
                        foreach (var qcport in removedPorts)
                        {
                            DLThread t = GetThreadByPort(qcport);
                            if (t != null && t.State != DLState.Downloading)
                            {
                                OnDeviceRemoved(t);
                                t.Disconnect();
                            }
                            tempPorts.Remove(qcport);
                        }
                        Thread.Sleep(500);
                    }
                }
                catch (Exception)
                {
                    continue;
                }
                
            }
        }

        bool IsQCPortInMap(QCPort qcport)
        {
            for (int i = 0; i < config.PortMap.Count; i++)
            {
                if (qcport.PortIndex == config.PortMap[i].PortIndex)
                {
                    return true;
                }
            }
            return false;
        }

        int DistributeThreadID()
        {
            List<int> currThreadIDs = new List<int>();
            foreach (var tid in dlThreads)
            {
                currThreadIDs.Add(tid.ThreadID);
            }
            currThreadIDs.Sort();
            if (currThreadIDs.Count == 8)
            {
                return 0;
            }
            List<int> unusedThreadids = threadIDs.Except(currThreadIDs).ToList();
            return unusedThreadids.Min();
        }

        DLThread GetThreadByPort(QCPort qcport)
        {
            foreach (var t in dlThreads)
            {
                if (t.PortIndex == qcport.PortIndex)
                {
                    return t;
                }
            }
            return null;
        }

        public string GetComPortByInstanceID(string instanceID)
        {
            QCPort qcport = qcPortViewer.QCPorts.Find(x => x.InstanceID == instanceID);
            if (qcport != null)
            {
                return QCPortHelper.GetQCDiagComportByDeviceInstance(qcport.InstanceID);
            }
            return string.Empty;
        }

        public void LoadConfig()
        {
            config = Config.Load();
        }
    }

    public class DeviceChangedEventArgs : EventArgs
    {
        public DLThread DLThread { get; set; }
        public DeviceChangedEventArgs(DLThread dlThread)
        {
            this.DLThread = dlThread;
        }

    }

    public enum DLMethod
    {
        [Description("Full Erase")]
        FullErase,
        [Description("Update")]
        BackupRestore,
    }
}
