using Microsoft.VisualStudio.TestTools.UnitTesting;
using xPlusProject.QMSL_NET;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace xPlusProject.QMSL_NET.Tests
{
    [TestClass()]
    public class QCPhoneTests
    {
        [TestMethod()]
        public void ConnectServerTest()
        {
            QCPhone qCPhone= new QCPhone();
            qCPhone.ConnectServer(5);
            qCPhone.DisConnectServer();
        }
    }
}