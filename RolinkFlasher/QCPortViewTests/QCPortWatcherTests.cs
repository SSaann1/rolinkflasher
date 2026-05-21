using Microsoft.VisualStudio.TestTools.UnitTesting;
using xPlusProject.QCPortView;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Threading;

namespace xPlusProject.QCPortView.Tests
{
    [TestClass()]
    public class QCPortWatcherTests
    {
        [TestMethod()]
        public void StartWatchingTest()
        {
            QCPortWatcher qpw = QCPortWatcher.Instance;
            qpw.QCPortAdded += Qpw_QCPortAdded;
            qpw.QCPortRemoved += Qpw_QCPortRemoved;
            qpw.StartWatching();
            Thread.Sleep(60000);
            qpw.StopWatching();
        }

        private void Qpw_QCPortRemoved(object sender, QCPortWatcherEventArgs e)
        {
            MessageBox.Show("removed:" + e.PortIndex + " " + e.FirendlyName);
        }

        private void Qpw_QCPortAdded(object sender, QCPortWatcherEventArgs e)
        {
            MessageBox.Show("add:" + e.PortIndex + " " + e.FirendlyName);
        }
    }
}