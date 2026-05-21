using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace xPlusProject.QMSL_NET
{
    public class SWFileInfo
    {
        #region properties
        public string SectorSize
        {
            get;
            set;
        }

        public string SectorOffset
        {
            get;
            set;
        }

        public string FileName
        {
            get;
            set;
        }

        public string Label
        {
            get;
            set;
        }

        public string NumPartitionSectors
        {
            get;
            set;
        }

        public string PhysicalPartitionNumber
        {
            get;
            set;
        }

        public string SizeInKB
        {
            get;
            set;
        }

        public string Sparse
        {
            get;
            set;
        }

        public string StartByteHex
        {
            get;
            set;
        }

        public string StartSector
        {
            get;
            set;
        }
        #endregion

    }
}
