using DotNetLicensing;
using MVVM.VMBase;
using QFILNET;
using RolinkSoloFlasher.Properties;
using RolinkSoloFlasher.View;
using RolinkSoloFlasher.VM;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using System.Xml.Serialization;
using System.Xml;
using xPlus.Utility;

namespace RolinkSoloFlasher
{
    public class WorkSpaceVM : ViewModelBase
    {
        #region singleton
        private static WorkSpaceVM instance;
        public static WorkSpaceVM Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new WorkSpaceVM();
                }
                return instance;
            }
        }
        private WorkSpaceVM()
        {
            DLMgr.Instance.SoloMode = true;
            DLMgr.Instance.DeviceAdded += Instance_DeviceAdded;
            DLMgr.Instance.DeviceRemoved += Instance_DeviceRemoved;
            DLMgr.Instance.ClearPortMap();
            DLMgr.Instance.Initialize();
            DLMgr.Instance.StartWatching();
        }
        #endregion

        #region members
        DLThread dlThread;
        string licPath = AppDomain.CurrentDomain.BaseDirectory + "license.lic";
        string _sfile = AppDomain.CurrentDomain.BaseDirectory + "DataInfo.dll";
        #endregion

        #region DlMgr CB
        private void Instance_DeviceAdded(object sender, DeviceChangedEventArgs e)
        {
            switch(e.DLThread.ThreadID)
            {
                case 1:
                    LoadThread(e.DLThread);
                    break;
                default:
                    MessageBox.Show("Connect one device at a time.","Caution!",MessageBoxButton.OK, MessageBoxImage.Warning);
                    break;
            }
        }

        private void Instance_DeviceRemoved(object sender, DeviceChangedEventArgs e)
        {
            switch (e.DLThread.ThreadID)
            {
                case 1:
                    UnloadThread(e.DLThread);
                    break;
                default:
                    break;
            }
        }
        #endregion

        #region props
        public string SWPath
        {
            get
            {
                return DLMgr.Instance.VersionPath;
            }
        }

        public Window BindingView { get; set; }
        public Dispatcher UIDispatcher { get; set; }

        string portIndex = "";
        public string PortIndex
        {
            get { return portIndex; }
            set
            {
                portIndex = value;
                NotifyPropertyChanged();
            }
        }

        public DLState State
        {
            get
            {
                if (dlThread == null)
                {
                    return DLState.Disconnect;
                }
                return dlThread.State;
            }
            set { }
        }

        public string StateColor
        {
            get
            {
                if (dlThread == null)
                {
                    return "Gray";
                }
                switch (dlThread.State)
                {
                    case DLState.Disconnect:
                        return "Gray";
                    case DLState.Downloading:
                        return "Yellow";
                    case DLState.EDL:
                        return "LightBlue";
                    case DLState.HLOS:
                        return "LightBlue";
                    case DLState.Pass:
                        return "Green";
                    case DLState.Fail:
                        return "Red";
                }
                return "Gray";
            }
        }

        int progressValue = 0;
        public int ProgressValue
        {
            get { return progressValue; }
            set { progressValue = value; NotifyPropertyChanged("ProgressValue"); }
        }

        string currentInfo = string.Empty;
        public string CurrentInfo
        {
            get { return currentInfo; }
            set { currentInfo = value; NotifyPropertyChanged("CurrentInfo"); }
        }
        #endregion

        #region methods
        public void Close()
        {
            DLMgr.Instance.DeviceAdded -= Instance_DeviceAdded;
            DLMgr.Instance.DeviceRemoved -= Instance_DeviceRemoved;
            DLMgr.Instance.StopWatching();
        }

        void LoadThread(DLThread dlt)
        {
            this.dlThread = dlt;
            PortIndex = dlThread.PortIndex;
            dlThread.DLThreadStateChanged += DlThread_DLThreadStateChanged;
            dlThread.LogFile.Logged += LogFile_Logged;
        }

        private void LogFile_Logged(object sender, LogEventArgs e)
        {
            this.CurrentInfo = e.LogContent;
            if (e.LogContent.Contains("percent files transferred"))
            {
                string str = e.LogContent.Substring(e.LogContent.IndexOf("transferred"), 20);
                str = Regex.Replace(str, @"[^\d.\d]", "");
                this.ProgressValue = (int)double.Parse(str);
            }
        }

        static object lockObj = new object();
        private void DlThread_DLThreadStateChanged(object sender, DLThreadStateEventArgs e)
        {
            NotifyPropertyChanged("State");
            NotifyPropertyChanged("StateColor");
            UpdateUI();
            if (State == DLState.Disconnect)
            {
                this.ProgressValue = 0;
            }
            if (State == DLState.Pass)
            {
                lock (lockObj)
                {   // 反序列化使用记录文件
                    LicInfo licInfo = XmlConfigHelper.DecryptAndDeserialize<LicInfo>(_sfile);
                    licInfo.ExecutedTimes += 1;
                    XmlConfigHelper.EncryptAndSerialize(_sfile, licInfo);
                }

            }
        }

        void UnloadThread(DLThread dlt)
        {
            if (dlThread != null)
            {
                this.dlThread.DLThreadStateChanged -= DlThread_DLThreadStateChanged;
                this.dlThread.LogFile.Logged -= LogFile_Logged;
                this.dlThread = null;
                this.ProgressValue = 0;
                this.CurrentInfo = String.Empty;
                NotifyPropertyChanged("State");
                NotifyPropertyChanged("StateColor");
                UpdateUI();
            }
        }

        void UpdateUI()
        {
            this.UIDispatcher.Invoke(() =>
            {
                CommandManager.InvalidateRequerySuggested();
            });
        }
        #endregion

        #region command
        RelayCommand enterSettingsCommand;
        public ICommand EnterSettingsCommand
        {
            get
            {
                return enterSettingsCommand ?? (enterSettingsCommand = new RelayCommand(OnEnterSettings, CanEnterSettings));
            }
        }

        void OnEnterSettings()
        {
            SettingsView view = new SettingsView();
            view.Owner = BindingView;
            view.DataContext = new SettingsVM();
            view.Closing += View_Closing;
            view.ShowDialog();
        }

        private void View_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            DLMgr.Instance.LoadConfig();
            //NotifyPropertyChanged("DLMethod");
            //NotifyPropertyChanged("DLMethodColor");
            NotifyPropertyChanged("SWPath");
        }

        bool CanEnterSettings()
        {
            return !DLMgr.Instance.IsRunning;
        }

        RelayCommand startDownloadCommand;
        public ICommand StartDownloadCommand
        {
            get
            {
                if (startDownloadCommand == null)
                {
                    startDownloadCommand = new RelayCommand(OnStartDownload, CanStartDownload);
                }
                return startDownloadCommand;
            }
        }

        void OnStartDownload()
        {
            //license 验证相关
            // 反序列化License
            ProAteLicense lic = XmlConfigHelper.DecryptAndDeserialize<ProAteLicense>(licPath);
            // 读公钥
            //string xmlString = new LicenseAdmin().LoadKeyPairs(publickeyPath);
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
                    MessageBox.Show("License Check Error!", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);
                    Environment.Exit(0);
                }
            }

            //反序列化使用记录文件
            LicInfo licInfo = XmlConfigHelper.DecryptAndDeserialize<LicInfo>(_sfile);
            if (licInfo.LastUsedTime > lic.ExpireTime)
            {
                MessageBox.Show("License Expired!", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);
                Environment.Exit(0);
            }

            if (lic.ExecutionTimes != 0 && licInfo.ExecutedTimes > lic.ExecutionTimes)
            {
                MessageBox.Show("Out of available stock!", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);
                Environment.Exit(0);
            }
            dlThread.StartDownload();
        }

        public string GetResourceTextFile(string filename)
        {
            string result = string.Empty;

            using (Stream stream = this.GetType().Assembly.
                       GetManifestResourceStream("RolinkSoloFlasher." + filename))
            {
                using (StreamReader sr = new StreamReader(stream))
                {
                    result = sr.ReadToEnd();
                }
            }
            return result;
        }

        bool CanStartDownload()
        {
            if (State == DLState.EDL || State == DLState.HLOS)
            {
                return true;
            }
            return false;
        }
        #endregion
    }
}
