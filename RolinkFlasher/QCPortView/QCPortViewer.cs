using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NativeUsbLib;
using System.Threading;
using System.IO;

namespace xPlusProject.QCPortView
{
    public class QCPortViewer
    {
        #region members
        UsbBus usbBus;
        List<QCPort> qcPorts;
        WatchDeviceList wdl;
        const string watchDeviceListFile = "WatchDeviceList.xml";
        #endregion

        #region construct
        public QCPortViewer()
        {
            this.usbBus = new UsbBus();
            qcPorts = new List<QCPort>();

            //string wdlFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"TestModules", watchDeviceListFile);

            wdl = WatchDeviceListHelper.Load(watchDeviceListFile);
        }
        #endregion

        #region properties
        public List<QCPort> QCPorts
        {
            get { return this.qcPorts; }
        }
        #endregion

        #region private methods
        void CheckDevice(UsbController currentController,UsbHub currentHub,  Device device)
        {
            if (device != null)
            {
                if (device is UsbHub)
                {
                    CheckHub(currentController, (UsbHub)device);
                }
                else
                {
                    if (device.IsConnected)
                    {
                        if (string.IsNullOrEmpty(device.InstanceId))
                        {
                            return;
                        }
                        string deviceVID = device.DeviceDescriptor.idVendor.ToString("X4");
                        string devicePID = device.DeviceDescriptor.idProduct.ToString("X4");
                        DeviceHardwareID currentDeviceHardwareID = new DeviceHardwareID(deviceVID, devicePID);

                        if (wdl.DeviceIDs.Exists(x => x.HardwareID.Equals(currentDeviceHardwareID.HardwareID)))
                        {
                            AddQCPort(device, deviceVID, devicePID, currentHub, currentController);
                        }
                    }
                }
            }
        }

        private void AddQCPort(Device device, string deviceVID, string devicePID, UsbHub currentHub, UsbController currentController)
        {
            QCPort qcPort = new QCPort();
            qcPort.Description = device.DeviceDescription;
            qcPort.VID = deviceVID;
            qcPort.PID = devicePID;
            qcPort.IsConnected = true;
            qcPort.InstanceID = device.InstanceId;
            qcPort.SerialNum = device.SerialNumber;
            //if(devicePID == "90DB")
            //{

            //}
            //else if(devicePID == "A011")
            //{
            //    qcPort.FriendlyName = QCPortHelper.GetFriendlyNameByDeviceInstance(device.InstanceId);
            //}
            //else if(devicePID == "A012")
            //{
            //    qcPort.DiagComport = QCPortHelper.GetQCDiagComportByDeviceInstanceA012(device.InstanceId);
            //    qcPort.ModemComport = QCPortHelper.GetQCModemComportByDeviceInstanceA012(device.InstanceId);
            //    qcPort.FriendlyName = QCPortHelper.GetFriendlyNameByDeviceInstance(device.InstanceId);
            //}
            //else if(devicePID == "A019")
            //{
            //    qcPort.DiagComport = QCPortHelper.GetQCDiagComportByDeviceInstanceA019(device.InstanceId);
            //    qcPort.ModemComport = QCPortHelper.GetQCModemComportByDeviceInstanceA019(device.InstanceId);
            //    qcPort.FriendlyName = QCPortHelper.GetFriendlyNameByDeviceInstance(device.InstanceId);
            //}
            //else if(devicePID == "A009")
            //{
            //    qcPort.FriendlyName = QCPortHelper.GetFriendlyNameByDeviceInstance(device.InstanceId);
            //    qcPort.ModemComport = QCPortHelper.GetQCModemComportByDeviceInstanceA009(device.InstanceId);
            //}
            //else if(devicePID == "9008")
            //{
            //    qcPort.DiagComport = QCPortHelper.GetQCDiagComportByDeviceInstance(device.InstanceId);
            //}
            if (string.IsNullOrEmpty(device.SerialNumber))
            {
                qcPort.SerialNum = QCPortHelper.GetADBSNByDeviceInstance(device.InstanceId);
            }
            qcPort.DiagComport = QCPortHelper.GetQCDiagComportByDeviceInstance(device.InstanceId);
            qcPort.ModemComport = QCPortHelper.GetQCModemComportByDeviceInstance(device.InstanceId);
            qcPort.AppComport = QCPortHelper.GetQCAppComportByDeviceInstance(device.InstanceId);
            qcPort.TerminalPort = QCPortHelper.GetQCTerminalComportByDeviceInstance(device.InstanceId);
            qcPort.FriendlyName = QCPortHelper.GetFriendlyNameByDeviceInstance(device.InstanceId);
            string portIndex = string.Empty;
            //if (device.InterfaceDescriptor.Count > 2)
            //{
            //    portIndex = string.Format("D{0}", device.InterfaceDescriptor[1].bInterfaceNumber);
            //}
            //else
            //{
                portIndex = string.Format("D{0}", device.NodeConnectionInfo.ConnectionIndex);
            //}
            
            string hubIndex = string.Empty;
            if (currentHub != null && currentHub.IsRootHub)
            {
                hubIndex = "H2";
            }
            if (currentHub != null && currentHub.IsHub)
            {
                hubIndex = string.Format("H{0}", currentHub.AdapterNumber);
            }
            string controlIndex = string.Format("C{0}", currentController.AdapterNumber);
            if (string.IsNullOrEmpty(hubIndex))
            {
                qcPort.PortIndex = portIndex + controlIndex;
            }
            else
            {
                qcPort.PortIndex = portIndex + hubIndex + controlIndex;
            }
            //qcPort.PortIndex = device.DevicePath;
            this.qcPorts.Add(qcPort);
        }
        void CheckHub(UsbController curentController, UsbHub hub)
        {
            if (hub != null)
            {
                foreach (Device device in hub.Devices)
                {
                    if (device.IsHub)
                    {
                        CheckHub(curentController, device as UsbHub);
                    }
                    else
                    {
                        CheckDevice(curentController, hub, device);
                    }
                }
            }
        }

        void CheckController(UsbController controller)
        {
            if (controller != null)
            {
                foreach (UsbHub hub in controller.Hubs)
                {
                    CheckHub(controller, hub);
                }
                //foreach (UsbHub device in controller.Devices)
                //{
                //    if (!device.IsHub)
                //    {
                //        CheckDevice(controller, null, device);
                //    }
                    
                //}
            }
        }
        #endregion

        #region methods
        static object locker = new object();

        public void Refresh()
        {
            lock(locker)
            {
                this.qcPorts.Clear();
                usbBus.Refresh();
                foreach (UsbController controller in usbBus.Controller)
                {
                    CheckController(controller);
                }
            }
        }

        public QCPort GetQCPort(string portIndex)
        {
            if(QCPorts.Exists(x => x.PortIndex.Equals(portIndex)))
            {
                return QCPorts.Find(x => x.PortIndex.Equals(portIndex));
            }
            return null;
        }
        #endregion
    }
}
