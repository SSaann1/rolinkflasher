using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace Utility
{
    public class LicenseVerifyLibWrapper
    {
        #region dllImport
        [DllImport("LicenseVerifyLib.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "LicenseVerifyLibVerifyLicense", CharSet = CharSet.Ansi)]
        static extern bool _LicenseVerifyLibVerifyLicense(
            string license_content,
            string public_key_content,
            ref ulong id,
            ref long expireTime,
            ref int count,
            [Out] StringBuilder machineCodesBuffer,
            int bufferSize,
            [Out] StringBuilder errMsg);

        [DllImport("LicenseVerifyLib.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "LicenseVerifyLibCapacityCountDown", CharSet = CharSet.Ansi)]
        static extern bool _LicenseVerifyLibCapacityCountDown([Out] StringBuilder errMsg);

        [DllImport("LicenseVerifyLib.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "LicenseVerifyLibGenerateMachineCode", CharSet = CharSet.Ansi)]
        static extern void _LicenseVerifyLibGenerateMachineCode([Out] StringBuilder machineCodeBuffer);
        #endregion

        #region methods
        public static bool LicenseVerifyLibVerifyLicense(
            string licenseContent,
            string publicKeyContent,
            out ulong id,
            out DateTime expireTime,
            out int count,
            out List<string> machineCodes,
            ref string errMsg)
        {
            id = 0;
            expireTime = DateTime.MinValue;
            count = 0;
            machineCodes = new List<string>();

            StringBuilder machineCodesBuffer = new StringBuilder(1024);
            StringBuilder _errMsg = new StringBuilder(100);
            long _expireTime = 0;

            bool result = false;
            result = _LicenseVerifyLibVerifyLicense(
                licenseContent,
                publicKeyContent,
                ref id,
                ref _expireTime,
                ref count,
                machineCodesBuffer,
                machineCodesBuffer.Capacity,
                _errMsg);

            errMsg = _errMsg.ToString();
            if (!string.IsNullOrEmpty(machineCodesBuffer.ToString()))
                machineCodes.AddRange(machineCodesBuffer.ToString().Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries));

            expireTime = DateTimeOffset.FromUnixTimeSeconds(_expireTime).DateTime;
            return result;
        }
        public static bool LicenseVerifyLibCapacityCountDown(ref string errMsg)
        {
            StringBuilder _errMsg = new StringBuilder(100);
            bool result = _LicenseVerifyLibCapacityCountDown(_errMsg);
            errMsg = _errMsg.ToString();
            return result;
        }
        public static void LicenseVerifyLibGenerateMachineCode(out string machineCode)
        {
            StringBuilder machineCodeBuffer = new StringBuilder(1024);
            _LicenseVerifyLibGenerateMachineCode(machineCodeBuffer);
            machineCode = machineCodeBuffer.ToString();
        }
        #endregion
    }
}
