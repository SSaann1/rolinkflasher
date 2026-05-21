using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;

namespace QFILNET
{
    public class ADB
    {
        static string adbPath = @"adb.exe";

        public static void StartServer()
        {
            List<string> ret = RunADBCmd(adbPath, "start-server", 5000);
        }
        static bool CheckADBDeviceConnect()
        {
            if (!File.Exists(adbPath))
            {
                MessageBox.Show("Adb.exe not exists!");
            }

            List<string> ret = RunADBCmd(adbPath, "devices", 5000);
            foreach (var str in ret)
            {
                if (str.Contains("device"))
                {
                    return true;
                }
            }

            return false;
        }

        public static bool CheckADBConnect(string sn)
        {
            List<string> ret = RunADBCmd(adbPath, "devices", 200,5000);
            foreach (var str in ret)
            {
                if (str.ToUpper().Contains(sn.ToUpper()))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool CheckADBConnect(int tryTimes = 3)
        {
            for (int i = 0; i < tryTimes; i++)
            {
                if (CheckADBDeviceConnect())
                {
                    return true;
                }
            }
            return false;
        }

        public static bool SwitchToEDL()
        {
            RunADBCmd(adbPath, "shell sys_reboot edl", 2000);
            return true;
        }

        public static void SwitchToEDL(string sn)
        {
            List<string> ret = RunADBCmd(adbPath, $"-s {sn.ToLower()} shell  sys_reboot edl", 200,5000);
            ret = RunADBCmd(adbPath, $"-s {sn.ToLower()} reboot edl", 200, 5000);
        }

        public static void SwitchToEDLX35()
        {
            List<string> ret = RunADBCmd(adbPath, $"shell  \"dd if=/dev/zero of=/dev/mtdblock0\"", 2000);
            ret = RunADBCmd(adbPath, $"shell sys_reboot", 2000);
        }

        public static void SwitchToEDLX35(string sn)
        {
            List<string> ret = RunADBCmd(adbPath, $"-s {sn.ToLower()} shell  \"dd if=/dev/zero of=/dev/mtdblock0\"", 2000);
            ret = RunADBCmd(adbPath, $"-s {sn.ToLower()} shell  sys_reboot", 2000);
        }



        public static bool LoadWLANDriver()
        {
            List<string> ret = RunADBCmd(adbPath, "shell rmmod wlan");
            ret = RunADBCmd(adbPath, "shell insmod /usr/lib/modules/3.18.48/extra/wlan.ko con_mode=5", 5000);
            ret = RunADBCmd(adbPath, "shell ifconfig wlan0 up;ftmdaemon -n -dd", 3000);
            foreach (var str in ret)
            {
                if (str.Contains("LSM init"))
                {
                    return true;
                }
            }
            return false;
        }

        static List<string> outputs = new List<string>();
        public static bool LoadWLANDriverX55()
        {
            outputs.Clear();
            List<string> ret = RunADBCmd(adbPath, "shell rmmod wlan");
            ret = RunADBCmd(adbPath, "shell insmod /usr/lib/modules/4.14.117/extra/wlan.ko con_mode=5");
            RunADBCmdAsync(adbPath, "shell ifconfig wlan0 up;ftmdaemon -n -dd", 1000);
            Thread.Sleep(2000);
            foreach (var str in outputs)
            {
                if (str.Contains("LSM init"))
                {
                    return true;
                }
            }
            return false;
        }

        public static bool ShutDownWlanDeamon()
        {
            if (p != null)
            {
                try
                {
                    p.Kill();
                }
                catch (Exception)
                {
                }
            }
            p = null;
            return true;
        }

        public static bool KillServer()
        {
            RunADBCmd(adbPath, "kill-server");
            return true;
        }

        static bool StartServer(string adbPath, int timeOutMilSecs)
        {
            Process p = new Process();
            p.StartInfo.FileName = adbPath;           //设定程序名  
            p.StartInfo.Arguments = "devices";    //设定程式执行參數  
            p.StartInfo.UseShellExecute = false;        //关闭Shell的使用  
            p.StartInfo.RedirectStandardInput = true;   //重定向标准输入  
            p.StartInfo.RedirectStandardOutput = true;  //重定向标准输出  
            p.StartInfo.RedirectStandardError = true;   //重定向错误输出  
            p.StartInfo.CreateNoWindow = true;          //设置不显示窗口  
            p.Start();

            p.Close();
            return true;
        }

        static Process p;
        static void RunADBCmdAsync(string filePath, string args, int timeSleepMilSecs = 100)
        {
            p = new Process();
            p.StartInfo.FileName = filePath;           //设定程序名  
            p.StartInfo.Arguments = args;    //设定程式执行參數  
            p.StartInfo.UseShellExecute = false;        //关闭Shell的使用  
            p.StartInfo.RedirectStandardInput = true;   //重定向标准输入  
            p.StartInfo.RedirectStandardOutput = true;  //重定向标准输出  
            p.StartInfo.RedirectStandardError = true;   //重定向错误输出  
            p.StartInfo.CreateNoWindow = true;          //设置不显示窗口 

            p.OutputDataReceived += P_OutputDataReceived;
            p.Start();
            p.BeginOutputReadLine();
            Thread.Sleep(timeSleepMilSecs);
        }



        private static void P_OutputDataReceived(object sender, DataReceivedEventArgs e)
        {
            outputs.Add(e.Data);
        }

        static List<string> RunADBCmd(string filePath, string args, int timeSleepMilSecs = 100, int timeOutMilSecs = 1000)
        {
            List<string> rets = new List<string>();
            Process p = new Process();
            p.StartInfo.FileName = filePath;           //设定程序名  
            p.StartInfo.Arguments = args;    //设定程式执行參數  
            p.StartInfo.UseShellExecute = false;        //关闭Shell的使用  
            p.StartInfo.RedirectStandardInput = true;   //重定向标准输入  
            p.StartInfo.RedirectStandardOutput = true;  //重定向标准输出  
            p.StartInfo.RedirectStandardError = true;   //重定向错误输出  
            p.StartInfo.CreateNoWindow = true;          //设置不显示窗口  
            p.Start();
            var output = new List<string>();
            Thread.Sleep(timeSleepMilSecs);
            while (p.StandardOutput.Peek() > -1)
            {
                output.Add(p.StandardOutput.ReadLine());
                //Thread.Sleep(10);
            }

            p.WaitForExit(timeOutMilSecs);
            p.Close();
            output.RemoveAll(x => x.Equals(""));
            return output;
        }
    }
}
