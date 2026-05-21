using System;
using System.Collections.Generic;
using System.Windows;


namespace Utility
{
    public class LicenseVerifyHelp
    {
        public static void LicenseVerifyLibVerifyLicense(string licContent, string publicKey,
            ref DateTime expireTime,
            ref int count,
            ref List<string> machineCodes) 
        {
            ulong id = 0;
            string errMsg = string.Empty;

            bool licenseVerify = LicenseVerifyLibWrapper.LicenseVerifyLibVerifyLicense(
                licContent,
                publicKey,
                out id,
                out expireTime,
                out count,
                out machineCodes,
                ref errMsg
                );
            if (!licenseVerify) 
            {
                MessageBox.Show("ERROR: " + errMsg);
                Environment.Exit(0);
            }
            //Console.WriteLine("expireTime: " + expireTime + "  count:" + count);
            //return licenseVerify;
        }

        public static bool LicenseVerifyLibCapacityCountDown(ref string errMsg) 
        {
            //string errMsg = string.Empty;
            bool isCountDown = LicenseVerifyLibWrapper.LicenseVerifyLibCapacityCountDown(ref errMsg);
            return isCountDown;
        }

        public static string LicenseVerifyLibGenerateMachineCode() 
        {
            string machineCode = string.Empty;
            LicenseVerifyLibWrapper.LicenseVerifyLibGenerateMachineCode(out machineCode);
            return machineCode;
        }
    }
}
