using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace xPlusProject.QMSL_NET
{
    public partial class QCPhone
    {
        #region dllimport
        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_QPHONEMS_SwitchToEDL(IntPtr hResourceContext);

        #region sahara
        delegate void swdlQPHONEMSCB(IntPtr hQMSLContext, string sMsg, ushort iMsgSize);
        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern IntPtr QLIB_QPHONEMS_ConnectServer_Sahara(uint iComport, ref UInt64 version, ref UInt64 serno,
            ref UInt64 msmid, ref string pkhash, byte bGetInfo, int mode, UInt64 timeout, IntPtr swdlCBPtr);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern void QLIB_DisconnectServer_Sahara(IntPtr hResourceContext);
        #endregion

        #region DMSS
        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_QPHONEMS_DLoad_SendNop(IntPtr hResourceContext, int timeOut);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_QPHONEMS_DLoad_Reset(IntPtr hResourceContext, int timeoutSeconds);
        #endregion

        #endregion

        #region members
        swdlQPHONEMSCB swdlCB;
        IntPtr saharaPhoneHandle;
        #endregion


        #region methods
        public bool SwitchToEDL()
        {
            try
            {
                if (QLIB_QPHONEMS_SwitchToEDL(phoneHandle) == 0)
                {
                    return false;
                }
                return true;
            }
            catch (System.Exception ex)
            {
                throw ex;
            }
        }
        public bool ConnectServer_Sahara(UInt32 iComport, ref UInt64 version, ref UInt64 serno,
            ref UInt64 msmid, ref string pkhash, byte bGetInfo, int mode, UInt64 timeout)
        {
            try
            {
                IntPtr funptr = Marshal.GetFunctionPointerForDelegate(swdlCB);
                saharaPhoneHandle = QLIB_QPHONEMS_ConnectServer_Sahara(iComport, ref version, ref serno, ref msmid, ref pkhash, bGetInfo, mode, timeout, funptr);
                return true;
            }
            catch (System.Exception ex)
            {
                throw ex;
            }

        }
        public bool DLoad_SendNop(int timeOut)
        {
            try
            {
                byte result = QLIB_QPHONEMS_DLoad_SendNop(saharaPhoneHandle, timeOut);
                if (result == 0)
                {
                    return false;
                }
                return true;
            }
            catch (System.Exception ex)
            {
                throw ex;
            }
        }
        public bool DLoad_Reset(int timeOutSecs)
        {
            try
            {
                byte result = QLIB_QPHONEMS_DLoad_Reset(saharaPhoneHandle, timeOutSecs);
                if (result == 0)
                {
                    return false;
                }
                return true;
            }
            catch (System.Exception ex)
            {
                throw ex;
            }
        }
        public void DisconnectServer_Sahara()
        {
            try
            {
                QLIB_DisconnectServer_Sahara(saharaPhoneHandle);
            }
            catch (System.Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        void swdownloademmcLogHandlerCallBack(IntPtr saharaPhoneHandle, string msgPtr, ushort MsgSize)
        {
            try
            {
                UpdateSwDownloadClient(msgPtr);
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        #region events
        /// <summary>
        /// During software download, messages are received dictating the progress, success and failure of the download. 
        /// these messages are parsed and then raised as events which can be handled by the client of the software download methods.
        /// following delegates and event declaration describes the 
        /// </summary>        
        public delegate void SwDownloadEventHandler(object sender, string information);
        public event SwDownloadEventHandler OnSwDownloadEvent;

        /// <summary>
        /// raises the event with string that is passed into the method.
        /// </summary>
        /// <param name="information"></param>
        public void UpdateSwDownloadClient(string information)
        {
            if (OnSwDownloadEvent != null)
            {
                OnSwDownloadEvent(this, information);
            }
        }
        #endregion
    }
}
