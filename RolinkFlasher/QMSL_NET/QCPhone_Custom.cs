using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace xPlusProject.QMSL_NET
{
    public partial class QCPhone
    {
        #region methods
        public bool ReadAPOutsideVersion(ref string version)
        {
            byte[] reqBuffer = new byte[] { 0x4B, 0xCD, 0x1F, 0 };
            byte[] respBuffer = new byte[512];
            short resSize = 0;
            try
            {
                bool result = this.SendSync((Int16)reqBuffer.Length, reqBuffer, ref resSize, respBuffer);
                if (!result)
                {
                    msg = string.Format("Read ap outside version failed.");
                    OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                    return false;
                }
            }
            catch (System.Exception ex)
            {
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(ex.Message));
                return false;
            }

            version = Encoding.Default.GetString(respBuffer, 4, resSize - 4);
            version = version.TrimEnd('\0');
            msg = string.Format("Get AP Outside version:{0}", version);
            OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
            return true;
        }

        /// <summary>
        /// for E180 seriers
        /// </summary>
        /// <param name="wifiConfigData"></param>
        /// <returns></returns>
        public bool BackupWifiConfig(ref string wifiConfigData)
        {
            Byte[] reqBuffer = new Byte[] { 0x4B, 0xCD, 0x70, 0 };
            byte[] resqBuffer = new byte[2048];
            short resSize = 0;

            try
            {
                bool result = this.SendSync((short)reqBuffer.Length, reqBuffer, ref resSize, resqBuffer);
                if (!result)
                {
                    msg = string.Format("Backup WifiConfig failed.");
                    OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                    return false;
                }
            }
            catch (System.Exception ex)
            {
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(ex.Message));
                return false;
            }

            if (resqBuffer[4] == 0x01)
            {
                msg = string.Format("Backup WifiConfig response error.");
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                return false;
            }
            wifiConfigData = Encoding.Default.GetString(resqBuffer, 5, 1024);
            msg = string.Format("Get wifi data:{0}", wifiConfigData);
            OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
            return true;
        }
        public bool RestoreWifiConfig(string wifiConfigData)
        {
            byte[] reqBuffer = new byte[1028];
            byte[] resqBuffer = new byte[4096];
            short resSize = 0;

            reqBuffer[0] = 0x4B;
            reqBuffer[1] = 0xCD;
            reqBuffer[2] = 0x71;
            reqBuffer[3] = 0x00;

            byte[] wifiConfigBytes = Encoding.Default.GetBytes(wifiConfigData);
            wifiConfigBytes.CopyTo(reqBuffer, 4);
            try
            {
                bool result = this.SendSync((short)reqBuffer.Length, reqBuffer, ref resSize, resqBuffer);
                if (!result)
                {
                    msg = string.Format("Restore Wifi Config data:{0} failed.", wifiConfigData);
                    OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                    return false;
                }
            }
            catch (System.Exception ex)
            {
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(ex.Message));
                return false;
            }

            if (resqBuffer[4] == 0x01)
            {
                msg = string.Format("Restore Wifi Config response error.");
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                return false;
            }
            msg = string.Format("Restore Wifi Config response OK.");
            OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
            return true;
        }
        public bool BackupSNandTestbits(ref string snData)
        {
            byte[] reqBuffer = new byte[] { 0x4B, 0xCD, 0x32, 0 };
            byte[] respBuffer = new byte[512];
            short resSize = 0;
            try
            {
                bool result = this.SendSync((Int16)reqBuffer.Length, reqBuffer, ref resSize, respBuffer);
                if (!result)
                {
                    msg = string.Format("Backup SN and Testbits failed.");
                    OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                    return false;
                }
            }
            catch (System.Exception ex)
            {
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(ex.Message));
                return false;
            }
            if (respBuffer[4] == 0x01)
            {
                msg = string.Format("BackupSNandTestbits response error.");
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                return false;
            }
            snData = Encoding.Default.GetString(respBuffer, 5, 128);
            msg = string.Format("Get SN data:{0}", snData);
            OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
            return true;
        }
        public bool RestoreSNandTestBits(string snData)
        {
            byte[] reqBuffer = new byte[512];
            byte[] respBuffer = new byte[512];
            short resSize = 0;

            reqBuffer[0] = 0x4B;
            reqBuffer[1] = 0xCD;
            reqBuffer[2] = 0x31;
            reqBuffer[3] = 0x00;

            byte[] snBytes = Encoding.Default.GetBytes(snData);
            snBytes.CopyTo(reqBuffer, 4);

            try
            {
                bool result = this.SendSync(132, reqBuffer, ref resSize, respBuffer);
                if (!result)
                {
                    msg = string.Format("RestoreSNandTestBits failed.");
                    OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                    return false;
                }
            }
            catch (System.Exception ex)
            {
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(ex.Message));
                return false;
            }
            if (respBuffer[4] == 0x01)
            {
                msg = string.Format("RestoreSNandTestBits response error.");
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                return false;
            }
            msg = string.Format("RestoreSNandTestBits OK.");
            OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
            return true;
        }

        public bool SwitchToMassStorageMode()
        {
            //this.qcPhone.ModeControl(mode_enum_type.MODE_OFFLINE_D_F, 500);
            byte[] cmd = new byte[] { 0x3a, 0xa1, 0x61, 0x7e };
            byte[] respBuffer = new byte[512];
            short resSize = 0;
            try
            {
                bool result = this.SendSync((short)cmd.Length, cmd, ref resSize, respBuffer);
                Thread.Sleep(500);
                if (!result)
                {
                    msg = string.Format("SwitchToMassStorageMode failed.");
                    OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                    return false;
                }
            }
            catch (System.Exception ex)
            {
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(ex.Message));
                return false;
            }
            this.DisConnectServer();
            msg = string.Format("SwitchToMassStorageMode.");
            OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
            return true;
        }

        public bool SwitchToFireHoseMode()
        {
            byte[] cmd = new byte[] { 0x4B, 0x65, 0x01, 0x00 };
            byte[] respBuffer = new byte[512];
            short resSize = 0;
            try
            {
                bool result = this.SendSync((short)cmd.Length, cmd, ref resSize, respBuffer);
                if (!result)
                {
                    msg = string.Format("SwitchToFireHoseMode failed.");
                    OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
                    return false;
                }
            }
            catch (System.Exception ex)
            {
                OnQCPhoneOperation(new QCPhoneOperationEventArgs(ex.Message));
                return false;
            }
            this.DisConnectServer();
            msg = string.Format("SwitchFireHoseMode OK.");
            OnQCPhoneOperation(new QCPhoneOperationEventArgs(msg));
            return true;
        }
        #endregion
    }
}
