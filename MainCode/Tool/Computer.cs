using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Management;
using Microsoft.Win32;

namespace AttachMachine
{
    /// Computer Information 
    public class Computer
    {
        //public string CpuID; //1.cpu序列号
        //public string MacAddress; //2.mac序列号
        //public string DiskID; //3.硬盘id
        //public string IpAddress; //4.ip地址
        //public string LoginUserName; //5.登录用户名
        //public string ComputerName; //6.计算机名
        //public string SystemType; //7.系统类型
        //public string TotalPhysicalMemory; //8.内存量 单位：M

        //public Computer()
        //{
        //    CpuID = GetCpuID();
        //    MacAddress = GetMacAddress();
        //    DiskID = GetDiskID();
        //    IpAddress = GetIPAddress();
        //    LoginUserName = GetUserName();
        //    SystemType = GetSystemType();
        //    TotalPhysicalMemory = GetTotalPhysicalMemory();
        //    ComputerName = GetComputerName();
        //}
        //1.获取CPU序列号代码 

        public static string GetCpuID()
        {
            try
            {
                string cpuInfo = "";//cpu序列号 
                ManagementClass mc = new ManagementClass("Win32_Processor");
                ManagementObjectCollection moc = mc.GetInstances();
                foreach (ManagementObject mo in moc)
                {
                    cpuInfo = mo.Properties["ProcessorId"].Value.ToString();
                }
                moc = null;
                mc = null;
                return cpuInfo;
            }
            catch
            {
                return "unknow";
            }
            finally
            {
            }

        }

        //2.获取网卡硬件地址 

        public static string GetMacAddress()
        {
            try
            {
                string mac = "";
                ManagementClass mc = new ManagementClass("Win32_NetworkAdapterConfiguration");
                ManagementObjectCollection moc = mc.GetInstances();
                foreach (ManagementObject mo in moc)
                {
                    if ((bool)mo["IPEnabled"] == true)
                    {
                        mac = mo["MacAddress"].ToString();
                        break;
                    }
                }
                moc = null;
                mc = null;
                return mac;
            }
            catch
            {
                return "unknow";
            }
            finally
            {
            }

        }

        //3.获取硬盘ID 
        public static string GetDiskID()
        {
            try
            {
                String HDid = "";
                ManagementClass mc = new ManagementClass("Win32_DiskDrive");
                ManagementObjectCollection moc = mc.GetInstances();
                foreach (ManagementObject mo in moc)
                {
                    HDid = (string)mo.Properties["Model"].Value;
                }
                moc = null;
                mc = null;
                return HDid;
            }
            catch
            {
                return "unknow";
            }
            finally
            {
            }

        }


        //4.获取IP地址 

        public static string GetIPAddress()
        {
            try
            {
                string st = "";
                ManagementClass mc = new ManagementClass("Win32_NetworkAdapterConfiguration");
                ManagementObjectCollection moc = mc.GetInstances();
                foreach (ManagementObject mo in moc)
                {
                    if ((bool)mo["IPEnabled"] == true)
                    {
                        //st=mo["IpAddress"].ToString(); 
                        System.Array ar;
                        ar = (System.Array)(mo.Properties["IpAddress"].Value);
                        st = ar.GetValue(0).ToString();
                        break;
                    }
                }
                moc = null;
                mc = null;
                return st;
            }
            catch
            {
                return "unknow";
            }
            finally
            {
            }

        }



        /// 5.操作系统的登录用户名 
        public static string GetUserName()
        {
            try
            {
                string un = "";
                un = Environment.UserName;
                return un;
            }
            catch
            {
                return "unknow";
            }
            finally
            {
            }

        }

        //6.获取计算机名
        public static string GetComputerName()
        {
            try
            {
                return System.Environment.MachineName;
            }
            catch
            {
                return "unknow";
            }
            finally
            {
            }
        }
        ///7 PC类型 
        public static string GetSystemType()
        {
            try
            {
                string st = "";
                ManagementClass mc = new ManagementClass("Win32_ComputerSystem");
                ManagementObjectCollection moc = mc.GetInstances();
                foreach (ManagementObject mo in moc)
                {

                    st = mo["SystemType"].ToString();

                }
                moc = null;
                mc = null;
                return st;
            }
            catch
            {
                return "unknow";
            }
            finally
            {
            }
        }

        /// 8.物理内存 

        public static string GetTotalPhysicalMemory()
        {
            try
            {

                string st = "";
                ManagementClass mc = new ManagementClass("Win32_ComputerSystem");
                ManagementObjectCollection moc = mc.GetInstances();
                foreach (ManagementObject mo in moc)
                {

                    st = mo["TotalPhysicalMemory"].ToString();

                }
                moc = null;
                mc = null;
                return st;
            }
            catch
            {
                return "unknow";
            }
        }
    }


    //注册表操作
    public class RegistryOp
    {
        public static void SetRegistryValue(string Path, string Key, string Value)
        {
            //1.向注册表中写信息
            RegistryKey key = Registry.LocalMachine.CreateSubKey(Path);
            key.SetValue(Key, Value, RegistryValueKind.String);
            key.Close();
        }


        //2.读取信息(IIS也可以正常读取)

        public static string GetRegistryValue(string Path, string Key)
        {
            string value = "";
            RegistryKey rk = Registry.LocalMachine.OpenSubKey(Path, true);
            if (rk != null)
            {
                value = (string)rk.GetValue(Key, null);
                rk.Close();
            }
            return value;
        }

    }
}
