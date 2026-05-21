using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Serialization;
using System.Xml;
using X55Flasher.VMs;
using static System.Net.WebRequestMethods;
using DotNetLicensing;
using System.Security.Cryptography.Xml;
using Utility;

namespace X55Flasher
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            this.DataContext = WorkSpaceVM.Instance;
            WorkSpaceVM.Instance.BindingView = this;
            WorkSpaceVM.Instance.UIDispatcher = this.Dispatcher;

            // license 验证相关
            string license = System.IO.File.OpenText("license.lic").ReadToEnd();
            string publicKey = GetResourceTextFile("public_key.xml");

            DateTime expireTime = DateTime.MinValue; ;
            int count = 0;
            List<string> cachineCodes = new List<string>();

            LicenseVerifyHelp.LicenseVerifyLibVerifyLicense(license, publicKey, 
                ref expireTime, ref count, ref cachineCodes);

            /** 
            // license 验证相关
            // 反序列化License
            ProAteLicense lic = XmlConfigHelper.DecryptAndDeserialize<ProAteLicense>("license.lic");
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

            string _sfile = "DataInfo.dll";

            if (!System.IO.File.Exists(_sfile))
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
            licInfo.LastUsedTime = DateTime.Now;
            XmlConfigHelper.EncryptAndSerialize(_sfile, licInfo);
            **/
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

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            WorkSpaceVM.Instance.Close();
            foreach (var process in Process.GetProcessesByName("X62Flasher"))
            {
                process.Kill();
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            /**
            string _sfile = AppDomain.CurrentDomain.BaseDirectory +  "DataInfo.dll";
            ProAteLicense lic = XmlConfigHelper.DecryptAndDeserialize<ProAteLicense>("license.lic");
            LicInfo licInfo = XmlConfigHelper.DecryptAndDeserialize<LicInfo>(_sfile);

            string message = $"License will expired on {lic.ExpireTime.ToString("yyyy-MM-dd")},Remain Quantity:{lic.ExecutionTimes - licInfo.ExecutedTimes}";
            **/
            string license = System.IO.File.OpenText("license.lic").ReadToEnd();
            string publicKey = GetResourceTextFile("public_key.xml");

            DateTime expireTime = DateTime.MinValue; ;
            int count = 0;
            List<string> cachineCodes = new List<string>();
            
            LicenseVerifyHelp.LicenseVerifyLibVerifyLicense(license, publicKey, ref expireTime, ref count, ref cachineCodes);

            string message = $"License will expired on {expireTime},Remain Quantity:{count}";
            MessageBox.Show(message, "License", MessageBoxButton.OK, MessageBoxImage.Question);
        }
    }
}
