using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using xPlus.Utility;

namespace xPlusProject.QCPortView
{
    public class QCPortWatcher : IDisposable
    {
        #region ctor
        private QCPortWatcher()
        {
            InitialLog();
        }

        static QCPortWatcher instance = new QCPortWatcher();
        public static QCPortWatcher Instance { get { return instance; } }
        #endregion

        #region members
        Thread watchingThread;
        AutoResetEvent are = new AutoResetEvent(false);
        QCPortViewer qcPortViewer = new QCPortViewer();
        Logfile logFile;
        List<QCPort> preQCPorts = new List<QCPort>();
        #endregion

        #region methods
        public void StartWatching()
        {
            watchingThread = new Thread(new ThreadStart(WatchingProgress));
            watchingThread.Start();
            Thread.Sleep(1);
        }

        public void StopWatching()
        {
            are.Set();
            watchingThread.Join();
        }

        void WatchingProgress()
        {
            while(!are.WaitOne(500))
            {
                qcPortViewer.Refresh();
                // found port add
                foreach (var item in qcPortViewer.QCPorts)
                {
                    if (!preQCPorts.Exists(x => x.InstanceID.Equals(item.InstanceID)))
                    {
                        QCPortWatcherEventArgs e = new QCPortWatcherEventArgs(item);
                        OnQCPortAdded(this, e);
                        string foundLog = string.Format("Found port added, PortIndex: {0}",e.PortIndex);
                        logFile.Log(foundLog, "WatchingProgress");
                    }
                }

                // found port removed
                foreach (var item in preQCPorts)
                {
                    if (!qcPortViewer.QCPorts.Exists(x => x.InstanceID.Equals(item.InstanceID)))
                    {
                        QCPortWatcherEventArgs e = new QCPortWatcherEventArgs(item);
                        OnQCPortRemoved(this, e);
                        logFile.Log(string.Format("Found port removed, PortIndex: {0}", e.PortIndex), "WatchingProgress");
                    }
                }

                preQCPorts = new List<QCPort>(qcPortViewer.QCPorts.ToArray()); // make copy
            }
        }

        public void Dispose()
        {
            if (watchingThread != null)
            {
                watchingThread.Abort();
                watchingThread.Join();
            }
        }
        #endregion

        #region private methods
        void InitialLog()
        {
            string logDir = Path.Combine(Directory.GetCurrentDirectory(), "Log_PortWatcher");
            Directory.CreateDirectory(logDir);
            string logFilePath = Path.Combine(logDir, string.Format("{0}.txt", DateTime.Now.ToString("yyyyMMdd")));
            logFile = new Logfile(logFilePath, true);
            logFile.Logged += LogFile_Logged;
        }

        private void LogFile_Logged(object sender, LogEventArgs e)
        {
            OnLogged(this, new QCPortWatcherLogEventArgs(e.LogContent));
        }

        #endregion

        #region event
        public delegate void QCPortWatcherEventHandler(object sender, QCPortWatcherEventArgs e);

        public event QCPortWatcherEventHandler QCPortAdded;
        void OnQCPortAdded(object sender, QCPortWatcherEventArgs e)
        {
            if (QCPortAdded != null)
            {
                QCPortAdded(sender, e);
            }
        }

        public event QCPortWatcherEventHandler QCPortRemoved;
        void OnQCPortRemoved(object sender, QCPortWatcherEventArgs e)
        {
            if (QCPortRemoved != null)
            {
                QCPortRemoved(sender, e);
            }
        }

        public delegate void QCPortWatcherLogEventHandler(object sender, QCPortWatcherLogEventArgs e);
        public event QCPortWatcherLogEventHandler Logged;
        void OnLogged(object sender, QCPortWatcherLogEventArgs e)
        {
            if (Logged != null)
            {
                Logged(sender, e);
            }
        }

        #endregion
    }

    public class QCPortWatcherEventArgs : EventArgs
    {
        public QCPortWatcherEventArgs(QCPort qcPort)
        {
            this.qcPort = qcPort;
        }

        QCPort qcPort;

        #region props
        public QCPort QCPort
        {
            get { return qcPort; }
        }
        public string DiagPort {
            get
            {
                return qcPort.DiagComport;
            }
        }

        public string ModemPort
        {
            get { return qcPort.ModemComport; }
        }

        public string SerialNumber
        {
            get { return qcPort.SerialNum; }
        }

        public string PortIndex
        {
            get { return qcPort.PortIndex; }
        }

        public string Description
        {
            get { return qcPort.Description; }
        }

        public string InstanceID
        {
            get { return qcPort.InstanceID; }
        }

        public string FirendlyName
        {
            get { return qcPort.FriendlyName; }
        }

        public string PID
        {
            get { return qcPort.PID; }
        }

        public string VID
        {
            get { return qcPort.VID; }
        }
        #endregion
    }

    public class QCPortWatcherLogEventArgs
    {
        public QCPortWatcherLogEventArgs(string log)
        {
            this.LogContext = log;
        }

        public string LogContext
        {
            get;
        }
    }
}
