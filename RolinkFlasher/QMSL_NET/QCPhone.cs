using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.Threading;

namespace xPlusProject.QMSL_NET
{
    public partial class QCPhone
    {
        #region dllimport
        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_SendSync(IntPtr hResourceContext,
                short requestSize,
                byte[] requestBytes,
                ref short responseSize,
                byte[] responseBytes,
                ulong timeout
                );
        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern void QLIB_SetLibraryMode(byte useQPST);

        #region connection
        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern IntPtr QLIB_ConnectServer(uint comPort);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern UInt32 QLIB_ConnectServerWithWait(uint comPort, ulong wait_ms);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_GetComPortNumber(IntPtr hResourceContext, ushort[] physicalPort);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_IsPhoneConnected(IntPtr hResourceContext);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_FlushRxBuffer(IntPtr hResourceContext);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern void QLIB_DisconnectServer(IntPtr hResourceContext);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern void QLIB_DisconnectAllServers();

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_GetAvailablePhonesPortList(ushort[] iNumPorts, ushort[] pPortList, ushort[] iNumIgnorePorts, ushort[] pIgnorePortList);
        #endregion

        #region phoneMode

        #endregion

        #endregion

        #region members
        const string qmslDllName = "QMSL_MSVC10R.dll";
        IntPtr phoneHandle;
        string msg = string.Empty;
        #endregion

        #region construct
        public QCPhone()
        {
//             swdlCB = swdownloademmcLogHandlerCallBack;
//             GC.KeepAlive(swdlCB);
        }
        #endregion

        #region methods
        public void SetLibraryModeQMSL()
        {
            try
            {
                QLIB_SetLibraryMode((byte)LibraryModeEnum.QPhoneMS);
            }
            catch (System.Exception ex)
            {
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(ex.Message));
                return;
            }
        }
        public void SetLibraryModeQPST()
        {
            try
            {
                QLIB_SetLibraryMode((byte)LibraryModeEnum.QPST);
            }
            catch (System.Exception ex)
            {
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(ex.Message));
                return;
            }
        }
        public bool SendSync(short requestSize, byte[] reqBuffer, ref short resSize, byte[] respBuff)
        {
            //resSize =0 gives error while sending the packet and hence set it to
            //non-zero if its zero
            if (resSize == 0)
            {
                resSize = PhoneConstants.DefaultRespSize;
            }
            try
            {
                byte result = QLIB_SendSync(phoneHandle, requestSize, reqBuffer, ref resSize, respBuff, 8000);
                if (result == 0)
                {
                    msg = string.Format("Send sync failed.");
                    OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                    return false;
                }
                msg = string.Format("Send sync OK.");
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                return true;
            }
            catch (System.Exception ex)
            {
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(ex.Message));
                return false;
            }
        }

        #region connection
        public bool IsPhoneConnected()
        {
            byte connectStatus = 0;
            try
            {
                connectStatus = QLIB_IsPhoneConnected(phoneHandle);
            }
            catch (System.Exception ex)
            {
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(ex.Message));
                return false;
            }
            if (connectStatus == 1)
            {
                msg = string.Format("Phone connected.");
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                return true;
            }
            else
            {
                msg = string.Format("Phone not connected.");
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                return false;
            }  
        }
        public bool ConnectServer(string portName)
        {
            // portName = "COM5"
            uint comport = uint.Parse(portName.Remove(0, 3));
            return ConnectServer(comport);
        }
        public bool ConnectServer(string portName, int tryTimes)
        {
            bool result = false;
            for (int i = 0; i < tryTimes; i++ )
            {
                result = ConnectServer(portName);
                if (result)
                {
                    return true;
                }
                Thread.Sleep(1000);
            }
            return false;
        }
        public bool ConnectServer(uint comport)
        {
            try
            {
                phoneHandle = QLIB_ConnectServer(comport);
            }
            catch (System.Exception ex)
            {
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(ex.Message));
                return false;
            }
            msg = string.Format("Phone connected,port:COM{0}", comport);
            OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
            //return this.IsPhoneConnected();
            if (this.IsPhoneConnected())
            {
                //return this.FlushRxBuffer();
                return true;
            }
            msg = string.Format("Phone connected,port:COM{0} failed.", comport);
            OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
            return false;
        }
        public void DisConnectServer()
        {
            try
            {
                QLIB_DisconnectServer(phoneHandle);
                phoneHandle = IntPtr.Zero;
                Marshal.FreeCoTaskMem(phoneHandle);
                isNVdefLoaded = false;
                GC.Collect();
            }
            catch (System.Exception ex)
            {
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(ex.Message));
                return;
            }
        }
        public bool FlushRxBuffer()
        {
            byte result = 0;
            try
            {
                result = QLIB_FlushRxBuffer(phoneHandle);
                if (result == 0)
                {
                    msg = string.Format("Flush RX buffer failed.");
                    OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                    return false;
                }
                return true;
            }
            catch (System.Exception ex)
            {
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(ex.Message));
                return false;
            }
        }
        #endregion



        #endregion

        #region QCPhone operation event
        public event EventHandler<QCPhoneOperationEventArgs> QcPhoneCallback;
        protected void OnQCPhoneOperation(QCPhoneOperationEventArgs e)
        {
            EventHandler<QCPhoneOperationEventArgs> handler = QcPhoneCallback;
            if (handler != null)
            {
                handler(this, e);
            }
        }
        #endregion
    }

    public class QCPhoneOperationEventArgs : EventArgs
    {
        public QCPhoneOperationEventArgs(string msg)
        {
            this.msg = msg;
            this.IsLogToFile = true;
        }
        public QCPhoneOperationEventArgs(string msg, bool isLogToFile)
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
            get;set;
        }
    }
}
