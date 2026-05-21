using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Win32;

namespace xPlusProject.QCPortView
{
    public class QCPortHelper
    {
        #region private methods
        
        #endregion
        #region static methods
        public static bool IsSystemWinXP()
        {
            //获取系统信息
            System.OperatingSystem osInfo = System.Environment.OSVersion;
            //获取操作系统ID
            System.PlatformID platformID = osInfo.Platform;
            //获取主版本号
            int versionMajor = osInfo.Version.Major;
            //获取副版本号
            int versionMinor = osInfo.Version.Minor;

            if (versionMajor == 5)
            {
                return true;
            }
            return false;
        }
        //public static string GetADBSNByDeviceInstance(string deviceIns)
        //{
        //    string adbsn = deviceIns.Substring(deviceIns.LastIndexOf("\\") + 1);
        //    return adbsn;
        //}

        public static string GetADBSNByDeviceInstance(string deviceIns)
        {
            // get comport directly
            // deviceIns = USB\VID_05C6&PID_9008\5&1C7A8B9F&0&5
            string deviceRegPath = string.Format(@"SYSTEM\CurrentControlSet\Enum\{0}", deviceIns);
            RegistryKey deviceRegKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            deviceRegKey = deviceRegKey.OpenSubKey("Device Parameters");
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            object comportString = deviceRegKey.GetValue("PortName");
            if (comportString != null)
            {
                return comportString.ToString();
            }

            // get comport by containerID
            // deviceIns = USB\VID_267A&PID_180E\0123456789ABCDEF
            string ParentIdPrefix = GetParentIdPrefix(deviceIns);
            if (string.IsNullOrEmpty(ParentIdPrefix))
            {
                return string.Empty;
            }
            string driverKey = string.Empty;
            string path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_00\\" + ParentIdPrefix + "&0000";
            deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}", path);
            RegistryKey regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (regKey == null)
            {
                path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_02\\" + ParentIdPrefix + "&0002";
                deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}", path);
                regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            }
            object obj = regKey.GetValue("Driver");
            if (obj != null)
            {
                string adbSn = GetADBSNByDriverKey(obj.ToString());
                if(!string.IsNullOrEmpty(adbSn))
                {
                    return adbSn;
                }
            }
            path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_02\\" + ParentIdPrefix + "&0002";
            deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}", path);
            regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (regKey == null)
            {
                return string.Empty;
            }
            obj = regKey.GetValue("Driver");
            if (obj != null)
            {
                string adbSn = GetADBSNByDriverKey(obj.ToString());
                if (!string.IsNullOrEmpty(adbSn))
                {
                    return adbSn;
                }
            }
            return string.Empty;
        }

        public static string GetADBSNByDriverKey(string driverKey)
        {
            string regPath = $"SYSTEM\\CurrentControlSet\\Control\\Class\\{driverKey}";
            RegistryKey regDriverKey = Registry.LocalMachine.OpenSubKey(regPath);
            if (regDriverKey == null)
            {
                return string.Empty;
            }

            object adbsnObj = regDriverKey.GetValue("QCDeviceSerialNumber");
            if (adbsnObj == null)
            {
                return string.Empty;
            }

            return adbsnObj.ToString();

        }

        public static string GetQCDiagComportByDeviceInstance(string deviceIns)
        {
            // get comport directly
            // deviceIns = USB\VID_05C6&PID_9008\5&1C7A8B9F&0&5
            string deviceRegPath = string.Format(@"SYSTEM\CurrentControlSet\Enum\{0}", deviceIns);
            RegistryKey deviceRegKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            deviceRegKey = deviceRegKey.OpenSubKey("Device Parameters");
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            object comportString = deviceRegKey.GetValue("PortName");
            if (comportString != null)
            {
                return comportString.ToString();
            }

            // get comport by containerID
            // deviceIns = USB\VID_267A&PID_180E\0123456789ABCDEF
            string ParentIdPrefix = GetParentIdPrefix(deviceIns);
            if (string.IsNullOrEmpty(ParentIdPrefix))
            {
                return string.Empty;
            }

            string path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_00\\" + ParentIdPrefix + "&0000";
            deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
            RegistryKey regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (regKey == null)
            {
                path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_02\\" + ParentIdPrefix + "&0002";
                deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
                regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            }
            object obj = regKey.GetValue("PortName");
            if (obj != null)
            {
                return obj.ToString();
            }
            path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_02\\" + ParentIdPrefix + "&0002";
            deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
            regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (regKey ==null)
            {
                return string.Empty;
            }
            obj = regKey.GetValue("PortName");
            if (obj != null)
            {
                return obj.ToString();
            }
            return string.Empty;
        }

        public static string GetQCDiagComportByDeviceInstanceA012(string deviceIns)
        {
            // get comport directly
            // deviceIns = USB\VID_05C6&PID_9008\5&1C7A8B9F&0&5
            string deviceRegPath = string.Format(@"SYSTEM\CurrentControlSet\Enum\{0}", deviceIns);
            RegistryKey deviceRegKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            deviceRegKey = deviceRegKey.OpenSubKey("Device Parameters");
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            object comportString = deviceRegKey.GetValue("PortName");
            if (comportString != null)
            {
                return comportString.ToString();
            }

            // get comport by containerID
            // deviceIns = USB\VID_267A&PID_180E\0123456789ABCDEF
            string ParentIdPrefix = GetParentIdPrefix(deviceIns);
            if (string.IsNullOrEmpty(ParentIdPrefix))
            {
                return string.Empty;
            }

            string path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_00\\" + ParentIdPrefix + "&0000";
            deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
            RegistryKey regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (regKey == null)
            {
                path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_02\\" + ParentIdPrefix + "&0002";
                deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
                regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            }
            object obj = regKey.GetValue("PortName");
            if (obj != null)
            {
                return obj.ToString();
            }
            path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_02\\" + ParentIdPrefix + "&0002";
            deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
            regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (regKey == null)
            {
                return string.Empty;
            }
            obj = regKey.GetValue("PortName");
            if (obj != null)
            {
                return obj.ToString();
            }
            return string.Empty;
        }
        public static string GetQCDiagComportByDeviceInstanceA019(string deviceIns)
        {
            // get comport directly
            // deviceIns = USB\VID_05C6&PID_9008\5&1C7A8B9F&0&5
            string deviceRegPath = string.Format(@"SYSTEM\CurrentControlSet\Enum\{0}", deviceIns);
            RegistryKey deviceRegKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            deviceRegKey = deviceRegKey.OpenSubKey("Device Parameters");
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            object comportString = deviceRegKey.GetValue("PortName");
            if (comportString != null)
            {
                return comportString.ToString();
            }

            // get comport by containerID
            // deviceIns = USB\VID_267A&PID_180E\0123456789ABCDEF
            string ParentIdPrefix = GetParentIdPrefix(deviceIns);
            if (string.IsNullOrEmpty(ParentIdPrefix))
            {
                return string.Empty;
            }

            string path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_00\\" + ParentIdPrefix + "&0000";
            deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
            RegistryKey regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (regKey == null)
            {
                path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_02\\" + ParentIdPrefix + "&0002";
                deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
                regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            }
            object obj = regKey.GetValue("PortName");
            if (obj != null)
            {
                return obj.ToString();
            }
            path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_02\\" + ParentIdPrefix + "&0002";
            deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
            regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (regKey == null)
            {
                return string.Empty;
            }
            obj = regKey.GetValue("PortName");
            if (obj != null)
            {
                return obj.ToString();
            }
            return string.Empty;
        }

        public static string GetQCDiagComportByDeviceInstance341E(string deviceIns)
        {
            // get comport directly
            // deviceIns = USB\VID_05C6&PID_9008\5&1C7A8B9F&0&5
            string deviceRegPath = string.Format(@"SYSTEM\CurrentControlSet\Enum\{0}", deviceIns);
            RegistryKey deviceRegKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            deviceRegKey = deviceRegKey.OpenSubKey("Device Parameters");
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            object comportString = deviceRegKey.GetValue("PortName");
            if (comportString != null)
            {
                return comportString.ToString();
            }

            // get comport by containerID
            // deviceIns = USB\VID_267A&PID_180E\0123456789ABCDEF
            string ParentIdPrefix = GetParentIdPrefix(deviceIns);
            if (string.IsNullOrEmpty(ParentIdPrefix))
            {
                return string.Empty;
            }

            string path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_03\\" + ParentIdPrefix + "&0000";
            deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
            RegistryKey regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (regKey == null)
            {
                path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_03\\" + ParentIdPrefix + "&0003";
                deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
                regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            }
            object obj = regKey.GetValue("PortName");
            if (obj != null)
            {
                return obj.ToString();
            }
            path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_02\\" + ParentIdPrefix + "&0002";
            deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
            regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (regKey == null)
            {
                return string.Empty;
            }
            obj = regKey.GetValue("PortName");
            if (obj != null)
            {
                return obj.ToString();
            }
            return string.Empty;
        }

        public static string GetQCModemComportByDeviceInstance(string deviceIns)
        {
            // get comport directly
            // deviceIns = USB\VID_05C6&PID_9008\5&1C7A8B9F&0&5
            string deviceRegPath = string.Format(@"SYSTEM\CurrentControlSet\Enum\{0}", deviceIns);
            RegistryKey deviceRegKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            deviceRegKey = deviceRegKey.OpenSubKey("Device Parameters");
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            object comportString = deviceRegKey.GetValue("PortName");
            if (comportString != null)
            {
                return comportString.ToString();
            }

            // get comport by containerID
            // deviceIns = USB\VID_267A&PID_180E\0123456789ABCDEF
            string ParentIdPrefix = GetParentIdPrefix(deviceIns);
            if (string.IsNullOrEmpty(ParentIdPrefix))
            {
                return string.Empty;
            }

            string path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_01\\" + ParentIdPrefix + "&0001";
            deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
            RegistryKey regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (regKey != null)
            {
                object obj = regKey.GetValue("PortName");
                if (obj != null)
                {
                    return obj.ToString();
                }
            }
            else
            {
                path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_02\\" + ParentIdPrefix + "&0002";
                deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
                regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
                if (regKey == null)
                {
                    return string.Empty;
                }
                object obj = regKey.GetValue("PortName");
                if (obj != null)
                {
                    return obj.ToString();
                }
            }
            
            return string.Empty;
        }
        public static string GetQCModemComportByDeviceInstanceA002(string deviceIns) 
        {
            string deviceRegPath = string.Format(@"SYSTEM\CurrentControlSet\Enum\{0}", deviceIns);
            RegistryKey deviceRegKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            deviceRegKey = deviceRegKey.OpenSubKey("Device Parameters");
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            object comportString = deviceRegKey.GetValue("PortName");
            if (comportString != null)
            {
                return comportString.ToString();
            }

            string ParentIdPrefix = GetParentIdPrefix(deviceIns);
            if (string.IsNullOrEmpty(ParentIdPrefix))
            {
                return string.Empty;
            }

            string path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_01\\" + ParentIdPrefix + "&0001";
            deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
            RegistryKey regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            object obj = null;
            if (regKey != null)
            {
                obj = regKey.GetValue("PortName");
                if (obj != null)
                {
                    return obj.ToString();
                }
            }
            return string.Empty;
        }
        public static string GetQCModemComportByDeviceInstanceA009(string deviceIns)
        {
            // get comport directly
            // deviceIns = USB\VID_05C6&PID_9008\5&1C7A8B9F&0&5
            string deviceRegPath = string.Format(@"SYSTEM\CurrentControlSet\Enum\{0}", deviceIns);
            RegistryKey deviceRegKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            deviceRegKey = deviceRegKey.OpenSubKey("Device Parameters");
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            object comportString = deviceRegKey.GetValue("PortName");
            if (comportString != null)
            {
                return comportString.ToString();
            }

            // get comport by containerID
            // deviceIns = USB\VID_267A&PID_180E\0123456789ABCDEF
            string ParentIdPrefix = GetParentIdPrefix(deviceIns);
            if (string.IsNullOrEmpty(ParentIdPrefix))
            {
                return string.Empty;
            }

            string path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_05\\" + ParentIdPrefix + "&0005";
            deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
            RegistryKey regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            object obj = null;
            if (regKey != null)
            {
                obj = regKey.GetValue("PortName");
                if (obj != null)
                {
                    return obj.ToString();
                }
            }

            path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_04\\" + ParentIdPrefix + "&0004";
            deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
            regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (regKey != null)
            {
                obj = regKey.GetValue("PortName");
                if (obj != null)
                {
                    return obj.ToString();
                }
            }
            return string.Empty;
        }

        public static string GetQCModemComportByDeviceInstanceA012(string deviceIns)
        {
            // get comport directly
            // deviceIns = USB\VID_05C6&PID_9008\5&1C7A8B9F&0&5
            string deviceRegPath = string.Format(@"SYSTEM\CurrentControlSet\Enum\{0}", deviceIns);
            RegistryKey deviceRegKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            deviceRegKey = deviceRegKey.OpenSubKey("Device Parameters");
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            object comportString = deviceRegKey.GetValue("PortName");
            if (comportString != null)
            {
                return comportString.ToString();
            }

            // get comport by containerID
            // deviceIns = USB\VID_267A&PID_180E\0123456789ABCDEF
            string ParentIdPrefix = GetParentIdPrefix(deviceIns);
            if (string.IsNullOrEmpty(ParentIdPrefix))
            {
                return string.Empty;
            }

            string path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_01\\" + ParentIdPrefix + "&0001";
            deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
            RegistryKey regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (regKey != null)
            {
                object obj = regKey.GetValue("PortName");
                if (obj != null)
                {
                    return obj.ToString();
                }
            }
            else
            {
                path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_02\\" + ParentIdPrefix + "&0002";
                deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
                regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
                if (regKey == null)
                {
                    return string.Empty;
                }
                object obj = regKey.GetValue("PortName");
                if (obj != null)
                {
                    return obj.ToString();
                }
            }

            return string.Empty;
        }

        public static string GetQCModemComportByDeviceInstanceA019(string deviceIns)
        {
            // get comport directly
            // deviceIns = USB\VID_05C6&PID_9008\5&1C7A8B9F&0&5
            string deviceRegPath = string.Format(@"SYSTEM\CurrentControlSet\Enum\{0}", deviceIns);
            RegistryKey deviceRegKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            deviceRegKey = deviceRegKey.OpenSubKey("Device Parameters");
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            object comportString = deviceRegKey.GetValue("PortName");
            if (comportString != null)
            {
                return comportString.ToString();
            }

            // get comport by containerID
            // deviceIns = USB\VID_267A&PID_180E\0123456789ABCDEF
            string ParentIdPrefix = GetParentIdPrefix(deviceIns);
            if (string.IsNullOrEmpty(ParentIdPrefix))
            {
                return string.Empty;
            }

            string path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_05\\" + ParentIdPrefix + "&0005";
            deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
            RegistryKey regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (regKey == null)
            {
                return string.Empty;
            }
            object obj = regKey.GetValue("PortName");
            if (obj != null)
            {
                return obj.ToString();
            }
            path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_05\\" + ParentIdPrefix + "&0005";
            deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
            regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (regKey == null)
            {
                return string.Empty;
            }
            obj = regKey.GetValue("PortName");
            if (obj != null)
            {
                return obj.ToString();
            }
            return string.Empty;
        }

        public static string GetQCModemComportByDeviceInstance341E(string deviceIns)
        {
            // get comport directly
            // deviceIns = USB\VID_05C6&PID_9008\5&1C7A8B9F&0&5
            string deviceRegPath = string.Format(@"SYSTEM\CurrentControlSet\Enum\{0}", deviceIns);
            RegistryKey deviceRegKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            deviceRegKey = deviceRegKey.OpenSubKey("Device Parameters");
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            object comportString = deviceRegKey.GetValue("PortName");
            if (comportString != null)
            {
                return comportString.ToString();
            }

            // get comport by containerID
            // deviceIns = USB\VID_267A&PID_180E\0123456789ABCDEF
            string ParentIdPrefix = GetParentIdPrefix(deviceIns);
            if (string.IsNullOrEmpty(ParentIdPrefix))
            {
                return string.Empty;
            }

            string path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_02\\" + ParentIdPrefix + "&0002";
            deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
            RegistryKey regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (regKey == null)
            {
                return string.Empty;
            }
            object obj = regKey.GetValue("PortName");
            if (obj != null)
            {
                return obj.ToString();
            }
            path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_02\\" + ParentIdPrefix + "&0002";
            deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
            regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (regKey == null)
            {
                return string.Empty;
            }
            obj = regKey.GetValue("PortName");
            if (obj != null)
            {
                return obj.ToString();
            }
            return string.Empty;
        }
        public static string GetQCAppComportByDeviceInstance(string deviceIns)
        {
            string deviceRegPath = string.Format(@"SYSTEM\CurrentControlSet\Enum\{0}", deviceIns);
            RegistryKey deviceRegKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            deviceRegKey = deviceRegKey.OpenSubKey("Device Parameters");
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            object comportString = deviceRegKey.GetValue("PortName");
            if (comportString != null)
            {
                return comportString.ToString();
            }

            // get comport by containerID
            // deviceIns = USB\VID_267A&PID_180E\0123456789ABCDEF
            string ParentIdPrefix = GetParentIdPrefix(deviceIns);
            if (string.IsNullOrEmpty(ParentIdPrefix))
            {
                return string.Empty;
            }

            string path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_02\\" + ParentIdPrefix + "&0002";
            deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
            RegistryKey regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (regKey == null)
            {
                return string.Empty;
            }
            object obj = regKey.GetValue("PortName");
            if (obj != null)
            {
                return obj.ToString();
            }
            return string.Empty;
        }

        public static string GetQCTerminalComportByDeviceInstance(string deviceIns)
        {
            string deviceRegPath = string.Format(@"SYSTEM\CurrentControlSet\Enum\{0}", deviceIns);
            RegistryKey deviceRegKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            deviceRegKey = deviceRegKey.OpenSubKey("Device Parameters");
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            object comportString = deviceRegKey.GetValue("PortName");
            if (comportString != null)
            {
                return comportString.ToString();
            }

            // get comport by containerID
            // deviceIns = USB\VID_267A&PID_180E\0123456789ABCDEF
            string ParentIdPrefix = GetParentIdPrefix(deviceIns);
            if (string.IsNullOrEmpty(ParentIdPrefix))
            {
                return string.Empty;
            }

            string path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_03\\" + ParentIdPrefix + "&0003";
            deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}\\Device Parameters", path);
            RegistryKey regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (regKey == null)
            {
                return string.Empty;
            }
            object obj = regKey.GetValue("PortName");
            if (obj != null)
            {
                return obj.ToString();
            }
            return string.Empty;
        }

        public static string GetFriendlyNameByDeviceInstance(string deviceIns)
        {
            // get comport directly
            // deviceIns = USB\VID_05C6&PID_9008\5&1C7A8B9F&0&5
            string deviceRegPath = string.Format(@"SYSTEM\CurrentControlSet\Enum\{0}", deviceIns);
            RegistryKey deviceRegKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            // get comport by containerID
            // deviceIns = USB\VID_267A&PID_180E\0123456789ABCDEF
            string ParentIdPrefix = GetParentIdPrefix(deviceIns);
            if (string.IsNullOrEmpty(ParentIdPrefix))
            {
                return string.Empty;
            }

            string path = deviceIns.Remove(deviceIns.LastIndexOf('\\')) + "&MI_00\\" + ParentIdPrefix + "&0000";

            deviceRegPath = string.Format("SYSTEM\\CurrentControlSet\\Enum\\{0}", path);
            RegistryKey regKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (regKey == null)
            {
                return string.Empty;
            }

            object obj = regKey.GetValue("FriendlyName");
            if (obj != null)
            {
                return obj.ToString();
            }

            return string.Empty;
        }

        public static string GetContainerID(string deviceInstance)
        {
            // deviceIns = USB\VID_05C6&PID_9008\5&1C7A8B9F&0&5
            // deviceIns = USB\VID_267A&PID_180E\0123456789ABCDEF
            string deviceRegPath = string.Format(@"SYSTEM\CurrentControlSet\Enum\{0}", deviceInstance);
            RegistryKey deviceRegKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            string containerID = string.Empty;
            object obj = deviceRegKey.GetValue("ContainerID");
            if (obj != null)
            {
                containerID = obj.ToString();
                return containerID;
            }
            else
            {
                return string.Empty;
            }
        }
        public static string GetParentIdPrefix(string deviceInstance)
        {
            // deviceIns = USB\VID_05C6&PID_9008\5&1C7A8B9F&0&5
            // deviceIns = USB\VID_267A&PID_180E\0123456789ABCDEF
            string deviceRegPath = string.Format(@"SYSTEM\CurrentControlSet\Enum\{0}", deviceInstance);
            RegistryKey deviceRegKey = Registry.LocalMachine.OpenSubKey(deviceRegPath);
            if (deviceRegKey == null)
            {
                return string.Empty;
            }

            string ParentIdPrefix = string.Empty;
            object obj = deviceRegKey.GetValue("ParentIdPrefix");
            if (obj != null)
            {
                ParentIdPrefix = obj.ToString();
                return ParentIdPrefix;
            }
            else
            {
                return string.Empty;
            }
        }
        private static bool IsComportPresent(string devicePath)
        {
            devicePath = devicePath.Replace("\\", "#");
            devicePath = "SYSTEM\\CurrentControlSet\\Control\\DeviceClasses\\{a5dcbf10-6530-11d2-901f-00c04fb951ed}\\" + devicePath;
            devicePath += "\\{a5dcbf10-6530-11d2-901f-00c04fb951ed}";
            RegistryKey rsg = Registry.LocalMachine.OpenSubKey(devicePath);
            if (rsg != null)
            {
                rsg = rsg.OpenSubKey("#\\Control");
                //rsg = rsg.OpenSubKey("Control");
                if (rsg == null)
                {
                    return false;
                }
                int linked = (int)rsg.GetValue("Linked");
                if (linked == 1)
                {
                    return true;
                }
                return false;
            }
            return false;
        }
        #endregion
    }
}
