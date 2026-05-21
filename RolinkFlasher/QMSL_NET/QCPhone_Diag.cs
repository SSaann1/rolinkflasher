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
        #region dllImport
        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_GetPhoneOperatingMode(IntPtr hResourceContext, ref ulong piPhoneMode);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_IsFTM_Mode(IntPtr hResourceContext, byte[] isFTMMode);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_DIAG_CONTROL_F(IntPtr hResourceContext, int mode);

        [DllImport(qmslDllName, CallingConvention = CallingConvention.Cdecl)]
        static extern byte QLIB_DIAG_DLOAD_F(IntPtr hResourceContext);
        #endregion

        #region methods
        public bool GetPhoneOperationMode(ref ulong phoneMode)
        {
            bool result = false;
            try
            {
                if (QLIB_GetPhoneOperatingMode(phoneHandle, ref phoneMode) == 0)
                {
                    msg = string.Format("Get operating mode failed.");
                    result = false;
                }
                else
                {
                    string mode = ConvertPhoneModeString(phoneMode);
                    msg = string.Format("Get operating mode{0}", mode);
                    result = true;
                }
            }
            catch (System.Exception ex)
            {
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(ex.Message));
                return false;
            }
            OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
            return result;
        }
        public string ConvertPhoneModeString(ulong phoneMode)
        {
            switch (phoneMode)
            {
                case (ulong)PhoneOperatingMode.SYS_OPRT_MODE_FTM:
                    return PhoneOperatingMode.SYS_OPRT_MODE_FTM.ToString();
                case (ulong)PhoneOperatingMode.SYS_OPRT_MODE_LPM:
                    return PhoneOperatingMode.SYS_OPRT_MODE_LPM.ToString();
                case (ulong)PhoneOperatingMode.SYS_OPRT_MODE_ONLINE:
                    return PhoneOperatingMode.SYS_OPRT_MODE_ONLINE.ToString();
                case (ulong)PhoneOperatingMode.SYS_OPRT_MODE_PWROFF:
                    return PhoneOperatingMode.SYS_OPRT_MODE_PWROFF.ToString();
                default:
                    return "Unknow phone mode";
            }
        }
        public bool IsFTMMode()
        {
            byte[] FTMMode = new byte[1];
            bool result = false;
            try
            {
                QLIB_IsFTM_Mode(phoneHandle, FTMMode);
            }
            catch (System.Exception ex)
            {
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(ex.Message));
            }
            if (FTMMode[0] == 1)
            {
                result = true;
            }
            else
            {
                result = false;
            }
            return result;
        }
        public bool SetFTMMode()
        {
            if (this.IsFTMMode())
            {
                return true;
            }
            try
            {
                if (QLIB_DIAG_CONTROL_F(phoneHandle, (int)mode_enum_type.MODE_FTM_F) == 0)
                {
                    msg = string.Format("Set FTM mode failed.");
                    OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                    return false;
                }
                msg = string.Format("Set FTM mode OK");
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                return true;
            }
            catch (System.Exception ex)
            {
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(ex.Message));
                return false;
            }
        }
        public bool SetOnlineMode()
        {
            try
            {
                if (QLIB_DIAG_CONTROL_F(phoneHandle, (int)mode_enum_type.MODE_ONLINE_F) == 0)
                {
                    msg = string.Format("Set Online mode failed.");
                    OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                    return false;
                }
                msg = string.Format("Set Online mode OK.");
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                return true;
            }
            catch (System.Exception ex)
            {
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(ex.Message));
                return false;
            }
        }
        public bool SetOfflineMode()
        {
            try
            {
                if (QLIB_DIAG_CONTROL_F(phoneHandle, (int)mode_enum_type.MODE_OFFLINE_D_F) == 0)
                {
                    msg = string.Format("Set Offline mode failed.");
                    OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                    return false;
                }
                msg = string.Format("Set Offline mode OK.");
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                return true;
            }
            catch (System.Exception ex)
            {
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(ex.Message));
                return false;
            }
        }
        public bool SwitchToDownloadMode()
        {
            try
            {
                if (QLIB_DIAG_DLOAD_F(phoneHandle) == 0)
                {
                    msg = string.Format("Switch to download mode failed.");
                    OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                    return false;
                }
                msg = string.Format("Switch to download mode OK.");
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                return true;
            }
            catch (System.Exception ex)
            {
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(ex.Message));
                return false;
            }
        }
        #endregion
    }
}
