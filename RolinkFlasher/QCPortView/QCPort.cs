using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace xPlusProject.QCPortView
{
    public class QCPort
    {
        #region properties
        public string PortIndex
        {
            get;
            set;
        }

        public string VID
        {
            get;
            set;
        }

        public string PID
        {
            get;
            set;
        }

        public bool IsConnected
        {
            get;
            set;
        }

        public string InstanceID
        {
            get;
            set;
        }

        public string Description
        {
            get;
            set;
        }

        public string SerialNum
        {
            get;
            set;
        }

        public string DiagComport { get; set; }
        public string ModemComport { get; set; }
        public string AppComport { get; set; }
        public string TerminalPort { get; set; }

        public string FriendlyName { get; set; }
        #endregion

        public override int GetHashCode()
        {
            return PortIndex.GetHashCode() ^ VID.GetHashCode() ^ PID.GetHashCode() ^ IsConnected.GetHashCode() ^ InstanceID.GetHashCode() ^
                Description.GetHashCode() ^ SerialNum.GetHashCode() ^ DiagComport.GetHashCode() ^ ModemComport.GetHashCode() ^ AppComport.GetHashCode() ^
                TerminalPort.GetHashCode() ^ FriendlyName.GetHashCode();
        }

        public override bool Equals(object obj)
        {
            return obj.GetHashCode() == this.GetHashCode() ? true : false;
        }

        public override string ToString()
        {
            return $"Diagnostic:{DiagComport}";
        }
    }
}
