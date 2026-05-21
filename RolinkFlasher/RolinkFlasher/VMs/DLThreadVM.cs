using DotNetLicensing;
using MVVM.VMBase;
using QFILNET;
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
using Utility;

namespace X55Flasher.VMs
{
    class DLThreadVM : ViewModelBase
    {
        string licPath = AppDomain.CurrentDomain.BaseDirectory + "license.lic";
        string _sfile = AppDomain.CurrentDomain.BaseDirectory + "DataInfo.dll";

        #region props
        DLThread dlThread;
        public DLThread DLThread
        {
            get { return dlThread; }
            set
            {
                dlThread = value;
                NotifyPropertyChanged("DLThread");
                NotifyPropertyChanged("PortIndex");
                NotifyPropertyChanged("State");
                NotifyPropertyChanged("StateColor");
            }
        }

        public string PortIndex
        { 
            get
            {
                if (dlThread == null)
                {
                    return "Disconnect";
                }
                return dlThread.PortIndex;
            }
        }

        public string Comport
        {
            get
            {
                if (dlThread == null)
                {
                    return "NULL";
                }
                return dlThread.Comport;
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
                switch(dlThread.State)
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

        public Dispatcher UIDispacher { get; set; }
        #endregion

        public void LoadThread(DLThread thread)
        {
            this.DLThread = thread;
            this.DLThread.DLThreadStateChanged += DLThread_DLThreadStateChanged;
            this.DLThread.LogFile.Logged += LogFile_Logged;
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

        private void DLThread_DLThreadStateChanged(object sender, DLThreadStateEventArgs e)
        {
            NotifyPropertyChanged("DLThread");
            NotifyPropertyChanged("State");
            NotifyPropertyChanged("StateColor");
            NotifyPropertyChanged("Comport");
            if (this.UIDispacher != null)
            {
                this.UIDispacher.Invoke(() => { CommandManager.InvalidateRequerySuggested(); });
            }
            if (State == DLState.Disconnect)
            {
                this.ProgressValue = 0;
            }
            /**
            if(State == DLState.Pass)
            {
                lock(lockObj)
                {   // 反序列化使用记录文件
                    LicInfo licInfo = XmlConfigHelper.DecryptAndDeserialize<LicInfo>(_sfile);
                    licInfo.ExecutedTimes += 1;
                    XmlConfigHelper.EncryptAndSerialize(_sfile, licInfo);
                }
                
            }
            **/
        }

        public void UnloadThread()
        {
            if (DLThread != null)
            {
                this.DLThread.DLThreadStateChanged -= DLThread_DLThreadStateChanged;
                this.DLThread.LogFile.Logged -= LogFile_Logged;
                this.DLThread = null;
                this.ProgressValue = 0;
                this.CurrentInfo = String.Empty;
            }
        }

        #region commands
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
            string license = System.IO.File.OpenText("license.lic").ReadToEnd();
            string publicKey = GetResourceTextFile("public_key.xml");

            DateTime expireTime = DateTime.MinValue; ;
            int count = 0;
            List<string> cachineCodes = new List<string>();

            LicenseVerifyHelp.LicenseVerifyLibVerifyLicense(license, publicKey,
                ref expireTime, ref count, ref cachineCodes);

            string machineCode = LicenseVerifyHelp.LicenseVerifyLibGenerateMachineCode();

            if (cachineCodes.Count > 0) 
            {
                bool IsUse = false;
                for (int i = 0; i < cachineCodes.Count; i++) 
                {
                    string str = cachineCodes[i];
                    if (str == machineCode) 
                    {
                        IsUse = true;
                        return;
                    }
                }

                if (!IsUse) 
                {
                    MessageBox.Show("Prohibit the use of this device!");
                    return;
                }
            }

            /** 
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
            **/
            DLThread.StartDownload();
        }

        public string GetResourceTextFile(string filename)
        {
            string result = string.Empty;

            using (Stream stream = this.GetType().Assembly.
                       GetManifestResourceStream("X55Flasher." + filename))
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
