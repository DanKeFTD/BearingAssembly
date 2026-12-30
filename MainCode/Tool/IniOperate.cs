using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace Tool
{
    class IniOperate
    {
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string defVal, StringBuilder retVal, int size, string filePath);
        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);


        /// <summary>
        /// 读取,返回值string
        /// </summary>
        /// <param name="section">节点名</param>
        /// <param name="key"> 键名 </param>
        /// <param name="path"> 路径</param>
        /// <returns></returns>
        public static string Read_string(string section, string key, string filePath)
        {
            StringBuilder temp = new StringBuilder(255);
            GetPrivateProfileString(section, key, "", temp, 255, filePath);
            return temp.ToString();
        }
        /// <summary>
        /// 读取,返回值bool
        /// </summary>
        /// <param name="section">节点名</param>
        /// <param name="key">键名</param>
        /// <param name="path">路径</param>
        /// <returns></returns>
        public static bool Read_bool(string section, string key, string filePath)
        {
            StringBuilder temp = new StringBuilder(255);
            GetPrivateProfileString(section, key, "", temp, 255, filePath);
            if(temp.ToString() == "")
            {
                return false;
            }
            return Convert.ToBoolean(temp.ToString());
        }
        /// <summary>
        /// 读取,返回值int
        /// </summary>
        /// <param name="section">节点名</param>
        /// <param name="key">键名</param>
        /// <param name="path">路径</param>
        /// <returns></returns>
        public static int Read_int(string section, string key, string filePath)
        {
            StringBuilder temp = new StringBuilder(255);
            GetPrivateProfileString(section, key, "", temp, 255, filePath);
            if (temp.ToString() == "")
            {
                return 0;
            }
            return Convert.ToInt32(temp.ToString());
        }
        /// <summary>
        /// 读取,返回值double
        /// </summary>
        /// <param name="section">节点名</param>
        /// <param name="key">键名</param>
        /// <param name="path">路径</param>
        /// <returns></returns>
        public static double Read_double(string section, string key, string filePath)
        {
            StringBuilder temp = new StringBuilder(255);
            GetPrivateProfileString(section, key, "", temp, 255, filePath);
            if (temp.ToString() == "")
            {
                return 0;
            }
            return Convert.ToDouble(temp.ToString());
        }

        /// <summary>
        /// 写入
        /// </summary>
        /// <param name="section">节点名</param>
        /// <param name="key">键名 </param>
        /// <param name="value">键值</param>
        /// <param name="path">路径</param>
        /// <returns></returns>
        public static string Write(string section, string key, string value, string filePath)
        {
            StringBuilder temp = new StringBuilder(255);
            WritePrivateProfileString(section, key, value, filePath);
            return temp.ToString();
        }

        /// <summary>
        /// 写入并返回真实结果（上面那个 Write 恒返回空串，拿不到成功/失败）。
        /// WritePrivateProfileString 返回 0 一般就是失败：目录不存在、文件只读、磁盘满、路径非法等。
        /// </summary>
        /// <returns>true = 写成功</returns>
        public static bool WriteEx(string section, string key, string value, string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return false;
            }
            return WritePrivateProfileString(section, key, value, filePath) != 0;
        }


    }
}
