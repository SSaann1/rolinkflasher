using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Xml;

namespace xPlusProject.QMSL_NET
{
    public class EMMCFileList
    {
        #region members
        private static string xmlFileList = "rawprogram0.xml";
        private List<SWFileInfo> fileInfos = new List<SWFileInfo>();
        private long totalSizeInKB = 0;
        private int fileNum = 0;
        #endregion

        #region properties
        public List<SWFileInfo> FileInfos
        {
            get { return this.fileInfos; }
        }

        public long TotalSizeInKB
        {
            get
            {
                return this.totalSizeInKB;
            }
        }

        public int FileNum
        {
            get { return this.fileNum; }
        }
        #endregion

        #region methods
        public static EMMCFileList Load(string folderPath)
        {
            string filePath = folderPath + "\\" + xmlFileList;
            if (!File.Exists(filePath))
            {
                return null;
            }

            EMMCFileList fileList = new EMMCFileList();
            long totalSizeInKB = 0;
            int fileNum = 0;

            XmlDocument xmlDoc = new XmlDocument();
            try
            {
                xmlDoc.Load(filePath);
            }
            catch (System.Exception ex)
            {
                throw ex;
            }

            XmlNode root = xmlDoc.SelectSingleNode("data");

            XmlNodeList xmlFileInfos = root.SelectNodes("program");
            foreach (XmlNode xmlFileInfo in xmlFileInfos)
            {
                SWFileInfo fileInfo = new SWFileInfo();
                fileInfo.SectorSize = xmlFileInfo.Attributes["SECTOR_SIZE_IN_BYTES"].Value;
                fileInfo.SectorOffset = xmlFileInfo.Attributes["file_sector_offset"].Value;
                fileInfo.FileName = xmlFileInfo.Attributes["filename"].Value;
                fileInfo.Label = xmlFileInfo.Attributes["label"].Value;
                fileInfo.NumPartitionSectors = xmlFileInfo.Attributes["num_partition_sectors"].Value;
                fileInfo.PhysicalPartitionNumber = xmlFileInfo.Attributes["physical_partition_number"].Value;
                fileInfo.StartSector = xmlFileInfo.Attributes["start_sector"].Value;

                if (xmlFileInfo.Attributes["size_in_KB"] != null)
                {
                    fileInfo.SizeInKB = xmlFileInfo.Attributes["size_in_KB"].Value;
                }
                if (xmlFileInfo.Attributes["sparse"] != null)
                {
                    fileInfo.Sparse = xmlFileInfo.Attributes["sparse"].Value;
                }
                if (xmlFileInfo.Attributes["start_byte_hex"] != null)
                {
                    fileInfo.StartByteHex = xmlFileInfo.Attributes["start_byte_hex"].Value;
                }                

                if (!string.IsNullOrEmpty(fileInfo.FileName))
                {
                    FileInfo fi = new FileInfo(folderPath + "\\" + fileInfo.FileName);
                    totalSizeInKB += fi.Length / 1024 +1;
                    fileNum += 1;
                }
                
                fileList.fileInfos.Add(fileInfo);
            }
            fileList.totalSizeInKB = totalSizeInKB;
            fileList.fileNum = fileNum;
            return fileList;
        }

        /// <summary>
        /// 查找指定文件夹下指定后缀名的文件
        /// </summary>
        /// <param name="directory">文件夹</param>
        /// <param name="pattern">后缀名</param>
        /// <returns>文件路径</returns>
        public static List<string> GetFiles(DirectoryInfo directory, string pattern)
        {
            List<string> result = new List<string>();
            if (directory.Exists || pattern.Trim() != string.Empty)
            {
                try
                {
                    foreach (FileInfo info in directory.GetFiles(pattern))
                    {
                        result.Add(info.FullName.ToString());
                    }
                    foreach (DirectoryInfo info in directory.GetDirectories())
                    {
                        GetFiles(info, pattern);
                    }
                }
                catch { }
                
            }
            return result;
        }
        #endregion
    }
}
