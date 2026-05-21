using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Runtime.InteropServices;

namespace xPlusProject.QMSL_NET
{
    internal class DotNetParserPartition
    {
        #region dllimport
        [DllImport("ParserPartition.dll", EntryPoint = "PatchGPTPartition", CallingConvention = CallingConvention.Cdecl)]
        internal static extern bool _PatchGPTPartition(byte[] gptImage, Int64 sectorSize);
        #endregion

        #region members
        string errMsg = string.Empty;
        long m_gptmain_file_len = 0;
        long m_gptbackup_file_len = 0;
        string m_str_gptmain_filepath = string.Empty;
        string m_str_gptbackup_filepath = string.Empty;
        string m_str_gptmain_outfilepath;
        string m_str_gptbackup_outfilepath;
        bool m_outfile_flag = false;
        byte[] m_imagebuffer = null;
        Int64 m_sector_size = 0;

        const int PROTECTIVE_MBR_SIZE = 0x200;
        #endregion

        #region construct
        public DotNetParserPartition(string gptMainFilePath, string gptBackupFilePath, Int64 sectorSize)
        {
            this.m_str_gptmain_filepath = gptMainFilePath;
            this.m_str_gptbackup_filepath = gptBackupFilePath;
            this.m_sector_size = sectorSize;
        }
        #endregion

        #region properties
        public string ErrMsg
        {
            get { return this.errMsg; }
        }
        #endregion

        #region methods
        public bool LoadPatchFile()
        {
            if (string.IsNullOrEmpty(this.m_str_gptbackup_filepath))
            {
                this.errMsg = "GPT Backup file path is null.";
                return false;
            }

            if (string.IsNullOrEmpty(this.m_str_gptmain_filepath))
            {
                this.errMsg = "GPT Main file path is null.";
                return false;
            }

            FileStream mainFs;
            FileStream backupFs;
            try
            {
                mainFs = File.OpenRead(m_str_gptmain_filepath);
                backupFs = File.OpenRead(m_str_gptbackup_filepath);
            }
            catch (System.Exception ex)
            {
                this.errMsg = ex.Message;
                return false;
            }

            this.m_gptmain_file_len = mainFs.Length;
            this.m_gptbackup_file_len = backupFs.Length;
            long totalLen = this.m_gptmain_file_len + this.m_gptbackup_file_len +1;
            this.m_imagebuffer = new byte[totalLen];

            try
            {
                mainFs.Read(this.m_imagebuffer, 0, (int)this.m_gptmain_file_len);
                backupFs.Read(this.m_imagebuffer, (int)this.m_gptmain_file_len, (int)this.m_gptbackup_file_len);
            }
            catch (System.Exception ex)
            {
                this.errMsg = ex.Message;
                return false;
            }
            return true;
        }

        public bool PatchGPTPartition()
        {
            try
            {
                bool result = _PatchGPTPartition(m_imagebuffer, this.m_sector_size);
                if (result)
                {
                    return true;
                }
                return false;
            }
            catch (System.Exception ex)
            {
                return false;
            }
            
        }

//         public bool PatchGPTPartition()
//         {
//             if (m_imagebuffer == null)
//             {
//                 this.errMsg = "gpt Image is null";
//                 return false;
//             }
// 
//             byte[] gptImage = this.m_imagebuffer;
// //             byte[] gptImage = new byte[this.m_imagebuffer.Length];
// //             this.m_imagebuffer.CopyTo(gptImage, 0);
// 
//             uint ret = 1;
// 	        uint header_size;
// 	        UInt64 first_usable_lba;
// 	        uint max_partition_count = 0;
// 	        uint partition_entry_size;
// 	        byte[] primary_gpt_header;
// 	        byte[] secondary_gpt_header;
// 	        uint offset;
//             uint partition_entry_array_size;
// 	        Int64 device_density;
// 
//             device_density = this.m_sector_size;
// 
//             return true;
//         }

        public byte[] GetMainGPTImage()
        {
            if (this.m_imagebuffer == null)
            {
                return null;
            }
            byte[] mainGPTBuffer = new byte[m_gptmain_file_len];
            try
            {
                Array.Copy(this.m_imagebuffer, mainGPTBuffer, m_gptmain_file_len);
                return mainGPTBuffer;
            }
            catch (System.Exception ex)
            {
                return null;
            }
            
        }

        public byte[] GetBackupGPTImage()
        {
            if (this.m_imagebuffer == null)
            {
                return null;
            }
            byte[] backupGPTBuffer = new byte[m_gptbackup_file_len];
            try
            {
                Array.Copy(this.m_imagebuffer, m_gptmain_file_len, backupGPTBuffer,0, m_gptbackup_file_len);
                return backupGPTBuffer;
            }
            catch (System.Exception ex)
            {
                return null;
            }
        }
        #endregion
    }
}
