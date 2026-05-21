using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using Utility;
using xPlus.Utility;
using xPlusProject.QCPortView;
using xPlusProject.QMSL_NET;

namespace QFILNET
{
    public class DLThread
    {
        #region members
        Logfile logfile;
        ProcessAsyncHelper pah;
        Config config;
        ProjectType projectType = ProjectType.Current;
        //static object tryConnectLocker = new object();
        //static object tryRebootLocker = new object();
        static object qcportViewerLocker = new object();
        static object resetPortLocker = new object();
        static object switchToEDLLocker = new object();
        static object tryConnectDiagLocker = new object();

        string[] hlosPIDs = new string[]
        {
            "0104",
            "1101",
            "1109",
            "901F",
            "9091",
            "90B8",
            "90DB",
            "9057",
            "9059",
            "902D",
            "A012",
            "A011",
            "A019",
            "A009",
            "A002",
        };
        #endregion

        public DLThread(int threadID, string portIndex)
        {
            this.ThreadID = threadID;
            this.PortIndex = portIndex;
            logfile = new Logfile(string.Format("DL_Log_{0}.txt", ThreadID), true);
            config = Config.Load();
            pah = new ProcessAsyncHelper();
            pah.OutputReceived += ProcessAsyncHelper_OutputReceived;
        }

        #region props
        public int ThreadID { get; set; }

        public Logfile LogFile { get { return logfile; } }
        public string PortIndex
        {
            get; set;
        }

        QCPort qcport;
        public QCPort QCPortInstance
        {
            get { return qcport; }
            set
            {
                qcport = value;
            }
        }

        string comport = string.Empty;
        public string Comport
        {
            get
            {
                return comport;
            }
            set
            {
                comport = value;
            }
        }

        string atPort = string.Empty;
        public string ATPort
        {
            get
            {
                return atPort;
            }
            set
            {
                atPort = value;
            }
        }

        string adbSN = string.Empty;
        public string ADBSN
        {
            get
            {
                return adbSN;
            }
            set
            {
                adbSN = value;
            }
        }

        DLState state = DLState.Disconnect;
        public DLState State
        {
            get
            {
                return state;
            }
            set { state = value; OnDLStateChanged(state); }
        }

        #endregion

        #region events
        public delegate void DLThreadStateChangedEventHandler(object sender, DLThreadStateEventArgs e);
        public event DLThreadStateChangedEventHandler DLThreadStateChanged;
        void OnDLStateChanged(DLState state)
        {
            if (DLThreadStateChanged != null)
            {
                DLThreadStateChanged(this, new DLThreadStateEventArgs(state));
            }
        }
        #endregion
        public void ConnectPort()
        {
            logfile.Log(string.Format("Port connected at {0}", QCPortInstance.PortIndex), "");
            if (qcport.InstanceID.Contains("341E") && qcport.InstanceID.Contains("1109"))
            {
                this.Comport = QCPortHelper.GetQCDiagComportByDeviceInstance341E(qcport.InstanceID);
            }
            else
            {
                this.Comport = QCPortHelper.GetQCDiagComportByDeviceInstance(qcport.InstanceID);
            }

            if (QCPortInstance.PID == "9008")
            {
                State = DLState.EDL;
            }
            else if (hlosPIDs.Contains(QCPortInstance.PID))
            {
                State = DLState.HLOS;
            }

            projectType = ProjectType.Old;

            try
            {
                if (qcport.InstanceID.Contains("341E") && qcport.InstanceID.Contains("1109"))
                {
                    comport = QCPortHelper.GetQCDiagComportByDeviceInstance341E(qcport.InstanceID);
                    logfile.Log("Get Diag Port: " + comport);
                    atPort = QCPortHelper.GetQCModemComportByDeviceInstance341E(qcport.InstanceID);
                    logfile.Log("Get AT Port: " + atPort);
                }
                else if (qcport.InstanceID.Contains("A019"))
                {
                    comport = QCPortHelper.GetQCDiagComportByDeviceInstance(qcport.InstanceID);
                    logfile.Log("Get Diag Port: " + comport);
                    atPort = QCPortHelper.GetQCModemComportByDeviceInstanceA019(qcport.InstanceID);
                    logfile.Log("Get AT Port: " + atPort);
                }
                else if (qcport.InstanceID.Contains("A009"))
                {
                    comport = QCPortHelper.GetQCDiagComportByDeviceInstance(qcport.InstanceID);
                    logfile.Log("Get Diag Port: " + comport);
                    atPort = QCPortHelper.GetQCModemComportByDeviceInstanceA009(qcport.InstanceID);
                    logfile.Log("Get AT Port: " + atPort);
                }
                else if (qcport.InstanceID.Contains("A002"))
                {
                    comport = QCPortHelper.GetQCDiagComportByDeviceInstance(qcport.InstanceID);
                    logfile.Log("Get Diag Port: " + comport);
                    atPort = QCPortHelper.GetQCModemComportByDeviceInstanceA002(qcport.InstanceID);
                    logfile.Log("Get AT Port: " + atPort);
                }
                else
                {
                    comport = QCPortHelper.GetQCDiagComportByDeviceInstance(qcport.InstanceID);
                    logfile.Log("Get Diag Port: " + comport);
                    atPort = QCPortHelper.GetQCModemComportByDeviceInstance(qcport.InstanceID);
                    logfile.Log("Get AT Port: " + atPort);
                }
                //adbSN = QCPortHelper.GetADBSNByDeviceInstance(qcport.InstanceID);
                //logfile.Log("Get ADB SN: " + adbSN);
            }
            catch (Exception ex)
            {
                logfile.Log(ex.Message);
                return;
            }
        }

        public void Disconnect()
        {
            logfile.Log(string.Format("Port disconnected at {0}", QCPortInstance.PortIndex), "");
            State = DLState.Disconnect;
        }

        public void StartDownload()
        {
            logfile.Clear();
            if (string.IsNullOrEmpty(DLMgr.Instance.VersionPath))
            {
                logfile.Log("Version path not set.", "");
                State = DLState.Fail;
                return;
            }

            if (!Directory.Exists(DLMgr.Instance.VersionPath))
            {
                logfile.Log("Version path not exists.", "");
                State = DLState.Fail;
                return;
            }

            string[] files = Directory.GetFiles(DLMgr.Instance.VersionPath, "*firehose*.mbn");
            if (files.Count() == 0)
            {
                files = Directory.GetFiles(DLMgr.Instance.VersionPath, "*firehose*.elf");
                if (files.Count() == 0)
                {
                    files = Directory.GetFiles(DLMgr.Instance.VersionPath, "xbl_s_devprg_ns.melf");
                    if (files.Count() == 0)
                    {
                        logfile.Log("Firehose programmer not exists", "");
                        State = DLState.Fail;
                        return;
                    }
                }
            }

            string[] rawXml;
            if (DLMgr.Instance.DLMethod == DLMethod.FullErase)
            {
                rawXml = Directory.GetFiles(DLMgr.Instance.VersionPath, config.EraseRawXmlName);
            }
            else
            {
                rawXml = Directory.GetFiles(DLMgr.Instance.VersionPath, config.UpdateRawXmlName);
            }

            if (rawXml.Length == 0)
            {
                this.logfile.Log("Not Found RawProgram file");
                State = DLState.Fail;
                pah.OutputReceived -= ProcessAsyncHelper_OutputReceived;
                return;
            }

            logfile.Log("Starting download");


            if (string.IsNullOrEmpty(comport))
            {
                logfile.Log(string.Format("Can't get comport of {0}", qcport.PortIndex), "");
                State = DLState.Fail;
                return;
            }

            config = Config.Load();

            Task.Factory.StartNew(() =>
            {
                DownloadProcess();
            });
            //Thread.Sleep(1000);
        }

        string imei = string.Empty;
        void DownloadProcess()
        {
            QCPortViewer qcPortViewer = new QCPortViewer();
            if (State == DLState.HLOS)
            {
                if (DLMgr.Instance.DLMethod == DLMethod.FullErase)
                {
                    State = DLState.Fail;
                    logfile.Log("Can not perform Erase Download in HLOS Mode!");
                    return;
                    State = DLState.Downloading;
                    logfile.Log("Waiting for port stable...");
                    Thread.Sleep(25000);
                    try
                    {
                        //if (projectType == ProjectType.Old)
                        //{
                        //    bool isQcConnected = false;
                        //    for (int i = 10; i > 0; i--)
                        //    {
                        //        logfile.Log("Connect to diag port: " + comport);
                        //        isQcConnected = qcphone.ConnectServer(comport);
                        //        if (isQcConnected)
                        //        {
                        //            break;
                        //        }
                        //        Thread.Sleep(1000);
                        //    }
                        //    if (!isQcConnected)
                        //    {
                        //        logfile.Log(string.Format("Can't connect to port {0}", comport), "");
                        //        State = DLState.Fail;
                        //        return;
                        //    }
                        //    logfile.Log(string.Format("Connect to comport {0} OK.", comport), "");
                        //    logfile.Log("Switch to EDL...");
                        //    Thread.Sleep(20000);
                        //    if (!qcphone.SwitchToEDL())
                        //    {
                        //        logfile.Log(string.Format("Can't switch to EDL"), "");
                        //        State = DLState.Fail;
                        //        return;
                        //    }
                        //    Thread.Sleep(500);
                        //    qcphone.SwitchToEDL();
                        //    qcphone.DisConnectServer();

                        //    for (int j = 0; j < DLMgr.Instance.QCPorts.Count; j++)
                        //    {
                        //        QCPort port = DLMgr.Instance.QCPorts[j];
                        //        if (port.PortIndex == this.PortIndex &&
                        //            port.IsConnected == true && port.PID == "0104")
                        //        {
                        //            Thread.Sleep(15000);
                        //            if (!qcphone.SwitchToEDL())
                        //            {
                        //                logfile.Log(string.Format("Can't switch to EDL"), "");
                        //                State = DLState.Fail;
                        //                return;
                        //            }
                        //            break;
                        //        }
                        //    }
                        //}
                        //else if(projectType == ProjectType.Current)
                        //{
                        //    bool isQcConnected = false;
                        //    for (int i = 10; i > 0; i--)
                        //    {
                        //        logfile.Log("Check ADB Connect: " + adbSN);
                        //        isQcConnected = ADB.CheckADBConnect(adbSN);
                        //        if (isQcConnected)
                        //        {
                        //            break;
                        //        }
                        //        Thread.Sleep(1000);
                        //    }
                        //    if (!isQcConnected)
                        //    {
                        //        logfile.Log(string.Format($"ADB:{adbSN} not connected."), "");
                        //        State = DLState.Fail;
                        //        return;
                        //    }
                        //    logfile.Log(string.Format("ADB Connect OK."), "");
                        //    logfile.Log("Switch to EDL...");
                        //    ADB.SwitchToEDL(adbSN);
                        //}

                        //using (SerialPort atPort = new SerialPort(ATPort))
                        //{
                        //    try
                        //    {
                        //        logfile.Log("Connect to AT Port " + ATPort);
                        //        atPort.Open();
                        //        logfile.Log("Connect ok");
                        //        logfile.Log("Switch to EDL...");
                        //        atPort.Write("at+syscmd=sys_reboot edl\r\n");
                        //        Thread.Sleep(100);
                        //        atPort.Close();
                        //    }
                        //    catch (Exception ex)
                        //    {
                        //        logfile.Log(ex.Message);
                        //    }
                        //}


                        Thread.Sleep(2000);
                        #region wait edl connect
                        bool isELDConnected = false;
                        for (int i = 360; i >= 0; i--)
                        {
                            lock (qcportViewerLocker)
                            {
                                qcPortViewer.Refresh();
                            }


                            logfile.Log(string.Format("Waiting for EDL Connect in {0} seconds", i));
                            for (int j = 0; j < qcPortViewer.QCPorts.Count; j++)
                            {
                                if (qcPortViewer.QCPorts[j].PortIndex == this.PortIndex &&
                                    qcPortViewer.QCPorts[j].IsConnected == true && qcPortViewer.QCPorts[j].PID == "9008")
                                {
                                    QCPortInstance = qcPortViewer.QCPorts[j];
                                    isELDConnected = true;
                                    break;
                                }
                            }
                            if (isELDConnected)
                            {
                                break;
                            }
                            Thread.Sleep(1000);
                        }
                        if (!isELDConnected)
                        {
                            logfile.Log("Not find EDL connected");
                            State = DLState.Fail;
                            return;
                        }
                        #endregion
                        logfile.Log(string.Format("Found 9008 connect start download"));
                        EDLFullEraseDownload(true, false);
                        if (State == DLState.Fail)
                        {
                            return;
                        }
                        if (config.IsResetAfterEDL)
                        {
                            ResetAfterEDL(qcPortViewer);
                        }
                        //State = DLState.Pass;
                        SetDLState(DLState.Pass);
                        return;
                    }
                    catch (Exception ex)
                    {
                        logfile.Log(ex.Message);
                        State = DLState.Fail;
                        return;
                    }
                }
                else if (DLMgr.Instance.DLMethod == DLMethod.BackupRestore)
                {
                    State = DLState.Downloading;
                    if (config.SwitchEDLMethod == SwitchEDLMethod.X35)
                    {
                        logfile.Log("Switch to EDL of X35");
                        bool isConnected = false;
                        if (!DLMgr.Instance.SoloMode)
                        {
                            if (string.IsNullOrEmpty(qcport.SerialNum))
                            {
                                logfile.Log("ADB SN is empty!");
                                State = DLState.Fail;
                                return;
                            }
                            logfile.Log("Check ADB Connect...");
                            for (int i = 10; i >= 0; i--)
                            {
                                logfile.Log($"Check ADB:{qcport.SerialNum} device connect in {i} secs");
                                if (ADB.CheckADBConnect(qcport.SerialNum))
                                {
                                    isConnected = true;
                                    break;
                                }
                                Thread.Sleep(1000);
                            }
                        }
                        else
                        {
                            logfile.Log("Check ADB Connect...");
                            for (int i = 10; i >= 0; i--)
                            {
                                logfile.Log($"Check ADB device connect in {i} secs");
                                if (ADB.CheckADBConnect())
                                {
                                    isConnected = true;
                                    break;
                                }
                                Thread.Sleep(1000);
                            }
                        }

                        if (!isConnected)
                        {
                            logfile.Log("ADB not connected");
                            State = DLState.Fail;
                            return;
                        }

                        if (DLMgr.Instance.SoloMode)
                        {
                            logfile.Log($"ADB Device connected, Switch to edl...");
                            ADB.SwitchToEDLX35();
                        }
                        else
                        {
                            logfile.Log($"ADB Device{qcport.SerialNum} connected, Switch to edl...");
                            ADB.SwitchToEDLX35(qcport.SerialNum);
                        }


                    }
                    else if (config.UseADBSwitch)
                    {
                        if (string.IsNullOrEmpty(qcport.SerialNum))
                        {
                            logfile.Log("ADB SN is empty!");
                            State = DLState.Fail;
                            return;
                        }
                        logfile.Log("Check ADB Connect...");
                        bool isConnected = false;
                        for (int i = 10; i >= 0; i--)
                        {
                            logfile.Log($"Check ADB:{qcport.SerialNum} device connect in {i} secs");
                            if (ADB.CheckADBConnect(qcport.SerialNum))
                            {
                                isConnected = true;
                                break;
                            }
                            Thread.Sleep(1000);
                        }

                        if (!isConnected)
                        {
                            logfile.Log("ADB not connected");
                            State = DLState.Fail;
                            return;
                        }

                        logfile.Log($"ADB Device{qcport.SerialNum} connected, Switch to edl...");
                        ADB.SwitchToEDL(qcport.SerialNum);
                    }
                    else
                    {
                        string sn = string.Empty;
                        string testInf = string.Empty;

                        using (SerialPort atPort = new SerialPort(ATPort) { BaudRate = 115200, DataBits = 8, StopBits = StopBits.One, DtrEnable = true, RtsEnable = true })
                        {
                            try
                            {

                                logfile.Log("Connect to AT Port " + ATPort);
                                atPort.Open();
                                Thread.Sleep(10);
                                logfile.Log("Connect ok");
                                string ret = string.Empty;

                                // wait for AT port ready
                                logfile.Log("Wait for AT Port ready...");
                                bool isReady = false;
                                for (int i = 0; i < 90; i++)
                                {
                                    try
                                    {
                                        atPort.DiscardOutBuffer();
                                        atPort.DiscardInBuffer();
                                        atPort.Write("at\r\n");
                                        Thread.Sleep(200);
                                        ret = atPort.ReadExisting();
                                        if (ret.Contains("OK"))
                                        {
                                            isReady = true;
                                            break;
                                        }
                                        Thread.Sleep(1000);
                                    }
                                    catch (Exception)
                                    {
                                    }
                                }

                                if (!isReady)
                                {
                                    logfile.Log("AT Port not ready");
                                    State = DLState.Fail;
                                    return;
                                }


                                logfile.Log("Try read IMEI...");
                                atPort.Write("at+rsn=0,7\r\n");
                                Thread.Sleep(200);
                                logfile.Log("Read return form AT Port...");
                                ret = atPort.ReadExisting();
                                logfile.Log(ret);
                                ret = ret.Replace("at+rsn=0,7", "").Replace("\r", "").Replace("\n", "").Replace("+RSN:", "").Replace("OK", "").Replace("\"", "").Replace(" ", "");
                                imei = ret;
                                logfile.Log($"Read IMEI:{imei}");
                                logfile.Log("Switch to EDL...");
                                atPort.Write("at+syscmd=sys_reboot edl\r\n");
                                atPort.Close();
                            }
                            catch (Exception ex)
                            {
                                logfile.Log(ex.Message);
                                logfile.Log("Try to Switch to edl failed");
                                State = DLState.Fail;
                                return;
                            }
                        }
                    }


                    #region wait edl connect
                    bool isELDConnected = false;
                    Thread.Sleep(2000);
                    comport = string.Empty;
                    for (int i = 360; i >= 0; i--)
                    {
                        lock (qcportViewerLocker)
                        {
                            qcPortViewer.Refresh();
                        }
                        logfile.Log(string.Format("Waiting for EDL Connect in {0} seconds", i));
                        try
                        {
                            for (int j = 0; j < qcPortViewer.QCPorts.Count; j++)
                            {
                                if (qcPortViewer.QCPorts[j].PortIndex == this.PortIndex &&
                                    qcPortViewer.QCPorts[j].IsConnected == true && qcPortViewer.QCPorts[j].PID == "9008")
                                {
                                    QCPortInstance = qcPortViewer.QCPorts[j];
                                    comport = QCPortHelper.GetQCDiagComportByDeviceInstance(QCPortInstance.InstanceID);
                                    if (string.IsNullOrEmpty(comport))
                                    {
                                        continue;
                                    }
                                    isELDConnected = true;
                                    break;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            logfile.Log(ex.Message);
                            continue;
                        }

                        if (isELDConnected)
                        {
                            break;
                        }
                        Thread.Sleep(1000);
                    }
                    if (!isELDConnected)
                    {
                        logfile.Log("Not find EDL connected");
                        State = DLState.Fail;
                        GenerateDLLogResult(imei, State, "Not find EDL connected");
                        return;
                    }

                    #endregion
                    Thread.Sleep(2000);
                    EDLFullEraseDownload(false, false);

                    if (State == DLState.Fail)
                    {
                        State = DLState.Fail;
                        return;
                    }

                    if (config.IsResetAfterEDL)
                    {
                        lock (resetPortLocker)
                        {
                            QCPhone_Sahara qcSahara = new QCPhone_Sahara();
                            qcSahara.FireHoseSendSegment = 0;
                            try
                            {
                                logfile.Log("Switch to OS on comport: " + comport);
                                qcSahara.Open(comport);
                                qcSahara.FireHoseReset();
                                qcSahara.Close();
                                qcSahara.Dispose();
                                Thread.Sleep(500);
                            }
                            catch (Exception ex)
                            {
                                logfile.Log(ex.Message);
                                State = DLState.Fail;
                                GenerateDLLogResult(imei, State, ex.Message);
                                return;
                            }
                        }
                        #region restoreData

                        if (config.IsWaitReset)
                        {
                            Thread.Sleep(5000);
                            bool isConnected = false;
                            for (int i = 360; i >= 0; i--)
                            {
                                qcPortViewer.Refresh();
                                logfile.Log(string.Format("Waiting for QC Port Connect in {0} seconds", i));
                                for (int j = 0; j < qcPortViewer.QCPorts.Count; j++)
                                {
                                    if (qcPortViewer.QCPorts[j].PortIndex == this.PortIndex &&
                                        qcPortViewer.QCPorts[j].IsConnected == true &&
                                        (hlosPIDs.Contains(qcPortViewer.QCPorts[j].PID)) &&
                                        !string.IsNullOrEmpty(qcPortViewer.QCPorts[j].InstanceID))
                                    {
                                        QCPortInstance = qcPortViewer.QCPorts[j];
                                        isConnected = true;
                                        break;
                                    }
                                }
                                if (isConnected)
                                {
                                    break;
                                }
                                Thread.Sleep(1000);
                            }
                            if (!isConnected)
                            {
                                logfile.Log("Not find QC Port connected");
                                State = DLState.Fail;
                                GenerateDLLogResult(imei, State, "Not find QC Port connected");
                                return;
                            }
                        }


                    }


                    //State = DLState.Pass;
                    SetDLState(DLState.Pass);
                    logfile.Log("Update finished");
                    GenerateDLLogResult(imei, State, "Update finished");
                    #endregion
                }

            }
            else if (State == DLState.EDL)
            {
                Config config = Config.Load();
                if (DLMgr.Instance.DLMethod == DLMethod.FullErase)
                {
                    State = DLState.Downloading;
                    try
                    {
                        EDLFullEraseDownload(true,config.IsBackupPartition);
                        if (State == DLState.Fail)
                        {
                            return;
                        }
                        //
                        if (config.IsResetAfterEDL)
                        {
                            if (!ResetAfterEDL(qcPortViewer))
                            {
                                State = DLState.Fail;
                                return;
                            }
                        }

                        //State = DLState.Pass;
                        SetDLState(DLState.Pass);
                        return;
                    }
                    catch (Exception ex)
                    {
                        logfile.Log(ex.Message);
                        State = DLState.Fail;
                        return;
                    }
                }
                else
                {
                    //logfile.Log("Can not perform BackupRestore in EDL Mode!");
                    //State = DLState.Fail;
                    State = DLState.Downloading;
                    try
                    {
                        EDLFullEraseDownload(false, false);
                        if (State == DLState.Fail)
                        {
                            return;
                        }
                        if (config.IsResetAfterEDL)
                        {
                            if (!ResetAfterEDL(qcPortViewer))
                            {
                                State = DLState.Fail;
                                return;
                            }
                        }


                        //State = DLState.Pass;
                        SetDLState(DLState.Pass);
                        return;
                    }
                    catch (Exception ex)
                    {
                        logfile.Log(ex.Message);
                        State = DLState.Fail;
                        return;
                    }
                }
            }

        }

        private void SetDLState(DLState state)
        {
            State = state;
            if (state == DLState.Pass)
            {
                string errMsg = string.Empty;
                bool ret = LicenseVerifyHelp.LicenseVerifyLibCapacityCountDown(ref errMsg);
                if (!ret)
                {
                    MessageBox.Show("Toast: " + errMsg);
                }
            }
        }

        void GenerateDLLogResult(string imei, DLState state, string info)
        {
            string passOrFail = state == DLState.Pass ? "PASS" : "FAIL";
            string fileName = $"{imei}_{passOrFail}_{DateTime.Now.ToString("yyyyMMdd_hhmmss")}.txt";
            Directory.CreateDirectory("DLResultLog");
            string filePath = Path.Combine("DLResultLog", fileName);
            File.WriteAllText(filePath, info);
        }

        bool ResetAfterEDL(QCPortViewer qcPortViewer)
        {
            bool isELDConnected = false;
            comport = string.Empty;
            for (int i = 360; i >= 0; i--)
            {
                lock (qcportViewerLocker)
                {
                    qcPortViewer.Refresh();
                }
                logfile.Log(string.Format("Waiting for EDL Connect in {0} seconds", i));
                try
                {
                    for (int j = 0; j < qcPortViewer.QCPorts.Count; j++)
                    {
                        if (qcPortViewer.QCPorts[j].PortIndex == this.PortIndex &&
                            qcPortViewer.QCPorts[j].IsConnected == true && qcPortViewer.QCPorts[j].PID == "9008")
                        {
                            QCPortInstance = qcPortViewer.QCPorts[j];
                            comport = xPlusProject.QCPortView.QCPortHelper.GetQCDiagComportByDeviceInstance(QCPortInstance.InstanceID);
                            if (string.IsNullOrEmpty(comport))
                            {
                                continue;
                            }
                            isELDConnected = true;
                            break;
                        }
                    }
                }
                catch (Exception ex)
                {
                    logfile.Log(ex.Message);
                    continue;
                }

                if (isELDConnected)
                {
                    break;
                }
                Thread.Sleep(1000);
            }
            if (!isELDConnected)
            {
                logfile.Log("Not find EDL connected");
                State = DLState.Fail;
                return false;
            }
            QCPhone_Sahara qcSahara = new QCPhone_Sahara();
            qcSahara.FireHoseSendSegment = 0;
            try
            {
                logfile.Log("Switch to OS on comport: " + comport);
                qcSahara.Open(comport);
                qcSahara.FireHoseReset();
                qcSahara.Close();
                qcSahara.Dispose();
            }
            catch (Exception ex)
            {
                logfile.Log(ex.Message);
                State = DLState.Fail;
                return false;
            }

            if (config.IsWaitReset)
            {
                Thread.Sleep(5000);
                bool isConnected = false;
                for (int i = 360; i >= 0; i--)
                {
                    qcPortViewer.Refresh();
                    logfile.Log(string.Format("Waiting for QC Port Connect in {0} seconds", i));
                    for (int j = 0; j < qcPortViewer.QCPorts.Count; j++)
                    {
                        if (qcPortViewer.QCPorts[j].PortIndex == this.PortIndex &&
                            qcPortViewer.QCPorts[j].IsConnected == true &&
                            hlosPIDs.Contains(qcPortViewer.QCPorts[j].PID) &&
                            !string.IsNullOrEmpty(qcPortViewer.QCPorts[j].InstanceID))
                        {
                            QCPortInstance = qcPortViewer.QCPorts[j];
                            isConnected = true;
                            break;
                        }
                    }
                    if (isConnected)
                    {
                        break;
                    }
                    Thread.Sleep(1000);
                }
                if (!isConnected)
                {
                    logfile.Log("Not find QC Port connected");
                    State = DLState.Fail;
                    return false;
                }
            }

            return true;
        }

        private void Qcphone_NVOperationCallback(object sender, NVOperationEventArgs e)
        {
            logfile.Log(e.msg);
        }

        string nvBackupPath = string.Empty;
        string nvEfsBackupFolder = string.Empty;
        bool QCPhoneBackupNV(QCPhone qcPhone)
        {
            string nvBackupFolder = Directory.GetCurrentDirectory() + string.Format("\\Backup{0}", this.ThreadID);
            nvEfsBackupFolder = nvBackupFolder + string.Format("\\{0}{1}{2}-{3}{4}{5}",
                DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);
            Directory.CreateDirectory(nvBackupFolder);
            Directory.CreateDirectory(nvEfsBackupFolder);
            // nv backup file: 20160124-112546.xml
            nvBackupPath = nvBackupFolder + string.Format("\\{0}{1}{2}-{3}{4}{5}.nv",
                DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, DateTime.Now.Second);

            string nvFilterPath = "NV_BackupRF_filter.xml";

            if (!qcPhone.NVBackupToFile(nvFilterPath, nvBackupPath, nvEfsBackupFolder))
            {
                return false;
            }
            return true;
        }

        bool QCPhoneRestoreNV(QCPhone qcPhone)
        {
            //qcPhone.SendSPC(Encoding.Default.GetBytes("000000"));
            if (!qcPhone.NVRestoreFromFile(nvBackupPath, nvEfsBackupFolder))
            {
                return false;
            }
            return true;
        }

        bool isProcessOK = true;
        private void EDLFullEraseDownload(bool isFullErase, bool isBackupRestorePartition)
        {
            string[] rawXml;
            if (isFullErase)
            {
                rawXml = Directory.GetFiles(DLMgr.Instance.VersionPath, config.EraseRawXmlName);
            }
            else
            {
                rawXml = Directory.GetFiles(DLMgr.Instance.VersionPath, config.UpdateRawXmlName);
            }

            string partXmlPath = rawXml[0];

            if(isFullErase && isBackupRestorePartition)
            {
                string errMsg = string.Empty;
                bool ret = GenerateRawProgramReadXml(partXmlPath, ref errMsg);
                if(!ret)
                {
                    logfile.Log(errMsg);
                    State = DLState.Fail;
                    GenerateDLLogResult(imei, State, errMsg);
                    return;
                }
            }

            if (rawXml.Length == 0)
            {
                this.logfile.Log("Not Found RawProgram file");
                State = DLState.Fail;
                GenerateDLLogResult(imei, State, "Not Found RawProgram file");
                return;
            }
            string[] patchXml = Directory.GetFiles(DLMgr.Instance.VersionPath, "patch*.xml");
            if (patchXml.Length == 0)
            {
                this.logfile.Log("Not Found Patch file");
                State = DLState.Fail;
                GenerateDLLogResult(imei, State, "Not Found Patch file");
                return;
            }


            isProcessOK = true;
            comport = xPlusProject.QCPortView.QCPortHelper.GetQCDiagComportByDeviceInstance(QCPortInstance.InstanceID);
            logfile.Log(string.Format("Find EDL connected {0}", comport));
            string[] files = Directory.GetFiles(DLMgr.Instance.VersionPath, "*firehose*.mbn");
            if (files.Length == 0)
            {
                files = Directory.GetFiles(DLMgr.Instance.VersionPath, "*firehose*.elf");
                if (files.Length == 0)
                {
                    files = Directory.GetFiles(DLMgr.Instance.VersionPath, "xbl_s_devprg_ns.melf");
                }
            }
            logfile.Log(string.Format("Get Firehose Programmer: {0}", files[0]));

            string sahara = string.Format("QSaharaServer.exe", ThreadID);
            int portNum = int.Parse(comport.Replace("COM", ""));
            string args = string.Format("-u {0} -s 13:{1}", portNum, files[0]);

            var x = pah.RunProcessAsync(sahara, args, 60000 * 5);
            x.Wait(10000);
            if (!x.IsCompleted || !isProcessOK)
            {
                logfile.Log("Sahara Error!");
                State = DLState.Fail;
                GenerateDLLogResult(imei, State, "Sahara Error!");
                return;
            }

            Thread.Sleep(3000);

            string memoryName = "nand";
            switch (config.StorageType)
            {
                case StorageType.nand:
                    memoryName = "nand";
                    break;
                case StorageType.emmc:
                    memoryName = "emmc";
                    break;
                case StorageType.ufs:
                    memoryName = "ufs";
                    break;
            }



            string backupFolder = AppDomain.CurrentDomain.BaseDirectory;
            string fhLoader = string.Format("fh_loader.exe", ThreadID);

            //read storage info
            args = $"--port=\\\\.\\COM{portNum} --getstorageinfo=0 --noprompt --showpercentagecomplete --zlpawarehost=1 --memoryname={memoryName}";
            x = pah.RunProcessAsync(fhLoader, args, 60000 * 5);
            x.Wait(30000);
            if (!x.IsCompleted || !isProcessOK)
            {
                logfile.Log($"Backup fh_gpt_header_0 Error!");
                State = DLState.Fail;
                GenerateDLLogResult(imei, State, "Backup fh_gpt_header_0 Error!");
                return;
            }

            if (isFullErase)
            {
                if (isBackupRestorePartition)
                {
                    // backup fh_gpt_header_0
                    args = $"--port=\\\\.\\COM{portNum} --search_path={backupFolder} --convertprogram2read --sendimage=fh_gpt_header_0 --start_sector=1 --lun=0 --num_sectors=1 --noprompt --showpercentagecomplete --zlpawarehost=1 --memoryname={memoryName}";
                    x = pah.RunProcessAsync(fhLoader, args, 60000 * 5);
                    x.Wait(30000);
                    if (!x.IsCompleted || !isProcessOK)
                    {
                        logfile.Log($"Backup fh_gpt_header_0 Error!");
                        State = DLState.Fail;
                        GenerateDLLogResult(imei, State, "Backup fh_gpt_header_0 Error!");
                        return;
                    }

                    // backup fh_gpt_entries_0
                    args = $"--port=\\\\.\\COM{portNum} --search_path={backupFolder} --convertprogram2read --sendimage=fh_gpt_entries_0 --start_sector=2 --lun=0 --num_sectors=7 --sectorsizeinbytes=512 --noprompt --showpercentagecomplete --zlpawarehost=1 --memoryname={memoryName}";
                    x = pah.RunProcessAsync(fhLoader, args, 60000 * 5);
                    x.Wait(30000);
                    if (!x.IsCompleted || !isProcessOK)
                    {
                        logfile.Log($"Backup fh_gpt_entries_0 Error!");
                        State = DLState.Fail;
                        GenerateDLLogResult(imei, State, "Backup fh_gpt_entries_0 Error!");
                        return;
                    }

                    // backup partitions
                    args = $"--port=\\\\.\\COM{portNum} --sendxml=rawprogramRead.xml --search_path={backupFolder} --convertprogram2read --noprompt --showpercentagecomplete --zlpawarehost=1 --memoryname={memoryName}";
                    x = pah.RunProcessAsync(fhLoader, args, 60000 * 5);
                    x.Wait(30000);
                    if (!x.IsCompleted || !isProcessOK)
                    {
                        logfile.Log($"Backup partitions Error!");
                        State = DLState.Fail;
                        GenerateDLLogResult(imei, State, "Backup partitions Error!");
                        return;
                    }

                    string backupModem1FilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "0_modemst1");
                    string backupModem2FilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "0_modemst2");
                    string backupfsgFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "0_fsg");

                    if(!File.Exists(backupModem1FilePath) || !File.Exists(backupModem2FilePath) || !File.Exists(backupfsgFilePath))
                    {
                        logfile.Log("Backup partition file not exists!");
                        State = DLState.Fail;
                        GenerateDLLogResult(imei, State, "Backup partition file not exists!");
                        return;
                    }
                } // end of isBackupRestorePartition

                args = string.Format(@"--port=\\.\COM{0} --sendxml=FHLoaderErase.xml --search_path={1} --noprompt --showpercentagecomplete --zlpawarehost=1 --memoryname=" + memoryName,
                    portNum, Directory.GetCurrentDirectory());
                x = pah.RunProcessAsync(fhLoader, args, 60000 * 5);
                x.Wait(30000);
                if (!x.IsCompleted || !isProcessOK)
                {
                    logfile.Log("FHLoader Erase Error!");
                    State = DLState.Fail;
                    GenerateDLLogResult(imei, State, "FHLoader Erase Error!");
                    return;
                }

                Thread.Sleep(1000);
                args = string.Format(@"--port=\\.\COM{0} --erase=0 --noprompt --showpercentagecomplete --zlpawarehost=1 --memoryname=" + memoryName, portNum);
                x = pah.RunProcessAsync(fhLoader, args, 60000 * 5);
                x.Wait(30000);
                if (!x.IsCompleted || !isProcessOK)
                {
                    logfile.Log("Erase Error!");
                    State = DLState.Fail;
                    GenerateDLLogResult(imei, State, "Erase Error!");
                    return;
                }

                // restore partitions
                if(isBackupRestorePartition)
                {
                    args = $"--port=\\\\.\\COM{portNum} --sendxml=rawprogramRead.xml --search_path={backupFolder} --noprompt --showpercentagecomplete --zlpawarehost=1 --memoryname={memoryName}";
                    x = pah.RunProcessAsync(fhLoader, args, 60000 * 5);
                    x.Wait(30000);
                    if (!x.IsCompleted || !isProcessOK)
                    {
                        logfile.Log("restore partitions Error!");
                        State = DLState.Fail;
                        GenerateDLLogResult(imei, State, "restore partitions Error!");
                        return;
                    }

                }
            } // end of erase process

            Thread.Sleep(1000);

            // burn images
            args = string.Format(@"--port=\\.\COM{0} --sendxml={1} --search_path={2} --noprompt --showpercentagecomplete --zlpawarehost=1 --memoryname=" + memoryName, portNum, partXmlPath, DLMgr.Instance.VersionPath);
            if(isFullErase && isBackupRestorePartition)
            {
                args = string.Format(@"--port=\\.\COM{0} --sendxml={1} --search_path={2} --notlabels=0/modemst1,0/modemst2,0/fsg --noprompt --showpercentagecomplete --zlpawarehost=1 --memoryname=" + memoryName, portNum, partXmlPath, DLMgr.Instance.VersionPath);
            }

            x = pah.RunProcessAsync(fhLoader, args, 60000 * 10);
            x.Wait(300000);
            if (!x.IsCompleted || !isProcessOK)
            {
                logfile.Log("Download Image Error!");
                State = DLState.Fail;
                GenerateDLLogResult(imei, State, "Download Image Error!");
                return;
            }

            Thread.Sleep(1000);

            // patch
            args = string.Format(@"--port=\\.\COM{0} --sendxml={1} --search_path={2} --noprompt --showpercentagecomplete --zlpawarehost=1 --memoryname=" + memoryName, portNum, patchXml[0], DLMgr.Instance.VersionPath);
            x = pah.RunProcessAsync(fhLoader, args, 60000 * 5);
            x.Wait(20000);
            if (!x.IsCompleted || !isProcessOK)
            {
                logfile.Log("Patch Error!");
                State = DLState.Fail;
                GenerateDLLogResult(imei, State, "Patch Error!");
                return;
            }

            Thread.Sleep(1000);
            args = string.Format(@"--port=\\.\COM{0} --setactivepartition=0 --noprompt --showpercentagecomplete --zlpawarehost=1 --memoryname=" + memoryName, portNum);
            x = pah.RunProcessAsync(fhLoader, args, 60000 * 5);
            x.Wait(20000);
            if (!x.IsCompleted || !isProcessOK)
            {
                logfile.Log("SetActive Partition Error!");
                State = DLState.Fail;
                GenerateDLLogResult(imei, State, "SetActive Partition Error!");
                return;
            }

            return;
        }

        private void ProcessAsyncHelper_OutputReceived(OutputEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.Data))
            {
                logfile.Log(e.Data);
                if (e.Data.Contains("ERROR") && !e.Data.Contains("Bootable") && !e.Data.Contains("1329"))
                {
                    State = DLState.Fail;
                    isProcessOK = false;
                }
            }

        }

        bool GenerateRawProgramReadXml(string rawProgramXml,ref string errMsg)
        {
            if (!File.Exists(rawProgramXml))
            {
                errMsg = "RawProgram file not exists";
                logfile.Log(errMsg);
                return false;
            }
            List<string> lines = new List<string>(File.ReadAllLines(rawProgramXml));
            List<string> newLines = new List<string>();
            foreach (var line in lines)
            {
                if(line.Contains("<?xml"))
                {
                    newLines.Add(line);
                }

                if(line.Contains("<data>"))
                {
                    newLines.Add(line);
                }

                if(line.Contains("label=\"modemst1\""))
                {
                    string newLine = line.Replace("filename=\"\"", "filename=\"0_modemst1\"");
                    newLines.Add(newLine);
                }

                if(line.Contains("label=\"modemst2\""))
                {
                    string newLine = line.Replace("filename=\"\"", "filename=\"0_modemst2\"");
                    newLines.Add(newLine);
                }

                if(line.Contains("label=\"fsg\""))
                {
                    string newLine = line.Replace("filename=\"fs_image.tar.gz.mbn.img\"", "filename=\"0_fsg\"");
                    newLines.Add(newLine);
                }

                if(line.Contains("</data>"))
                {
                    newLines.Add(line);
                }
            }

            if(newLines.Count != 6)
            {
                errMsg = "Parse RawProgram file error";
                logfile.Log(errMsg);
                return false;
            }

            string newXml = "rawprogramRead.xml";
            File.WriteAllLines(newXml, newLines.ToArray());
            logfile.Log("Generate RawProgramRead file: " + newXml);
            return true;
        }
    }

    public class DLThreadStateEventArgs : EventArgs
    {
        public DLState State { get; set; }
        public DLThreadStateEventArgs(DLState state)
        {
            this.State = state;
        }
    }
}
