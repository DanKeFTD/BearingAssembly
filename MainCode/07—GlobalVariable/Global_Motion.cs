using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Tool;

namespace AttachMachine
{
    public static partial class Global
    {
        //记录主逻辑线程的扫描周期时间
        public static double MainLogic_StartTime = 0;
        public static double MainLogic_EndTime = 0;
        public static double MainLogic_CurrentCircleTime = 0;
        public static double MainLogic_MaxCircleTime = 0;

        #region  ===========产能以及效率计算
        public static TimeSpan 开机运行时间 = new TimeSpan();
        //=======自动生产数据
        public static int n生产总数_白 = 0;    //白班数据（如果是晚上6点，则将数据转移到白班数据 ；如果是早上6点，则将数据转移到昨天）
        public static int n生产盘数_白 = 0;    //白班数据
        public static int n吸嘴定位NG数_白 = 0;  //白班数据
        public static int n料盘定位NG数_白 = 0;  //白班数据
        public static int n实际产出数_白 = 0;  //白班数据
        public static TimeSpan 待机持续时间_白 = new TimeSpan();          //当前班次数据
        public static TimeSpan 自动运行持续时间_白 = new TimeSpan();
        public static TimeSpan 暂停持续时间_白 = new TimeSpan();
        public static TimeSpan 报警持续时间_白 = new TimeSpan();
        public static TimeSpan 料仓换料时间 = new TimeSpan();
        public static TimeSpan 组立时间 = new TimeSpan();
       

        //=====生产效率计算(组立)

        public static DateTime CTStartTime;    
        public static DateTime CTEndTime;
        public static TimeSpan CTUseTime;
        public static void GetAssmblyCTTime()
        {

            Global.CTEndTime = DateTime.Now;
            if (Global.CTEndTime > Global.CTStartTime && Global.CTStartTime.Ticks != 0)
            {
                Global.CTUseTime = Global.CTEndTime - Global.CTStartTime;
            }
            //重新开始计数
            Global.CTStartTime = DateTime.Now;

        }

        //生产效率计算(保压)
        public static DateTime PressCTStartTime;
        public static DateTime PressCTEndTime;
        public static TimeSpan PressCTUseTime;
        public static void GetPressCTTime()
        {

            Global.PressCTEndTime = DateTime.Now;
            if (Global.PressCTEndTime > Global.PressCTStartTime && Global.PressCTStartTime.Ticks != 0)
            {
                Global.PressCTUseTime = Global.PressCTEndTime - Global.PressCTStartTime;
            }
            //重新开始计数
            Global.PressCTStartTime = DateTime.Now;

        }



        #endregion  产能以及效率计算




        public static void WriteProductData(string strPath)
        {
            //今天
            IniOperate.Write("ProductData", "n生产总数_白", Global.n实际产出数_白.ToString(), strPath);
            IniOperate.Write("ProductData", "n生产盘数_白", Global.n生产盘数_白.ToString(), strPath);
            IniOperate.Write("ProductData", "n上料抛料数_白", Global.n吸嘴定位NG数_白.ToString(), strPath);

            IniOperate.Write("ProductData", "待机持续时间_白", Global.待机持续时间_白.ToString(), strPath);
            IniOperate.Write("ProductData", "自动运行持续时间_白", Global.自动运行持续时间_白.ToString(), strPath);
            IniOperate.Write("ProductData", "暂停持续时间_白", Global.暂停持续时间_白.ToString(), strPath);
            IniOperate.Write("ProductData", "报警持续时间_白", Global.报警持续时间_白.ToString(), strPath);
            IniOperate.Write("ProductData", "料仓换料时间", Global.料仓换料时间.ToString(), strPath);
            IniOperate.Write("ProductData", "组立时间", Global.组立时间.ToString(), strPath);



        }

        public static bool ReadProcuctData(string strPath)
        {
            try
            {
                Global.n实际产出数_白 = IniOperate.Read_int("ProductData", "n生产总数_白", strPath);
                Global.n生产盘数_白 = IniOperate.Read_int("ProductData", "n生产盘数_白", strPath);
                Global.n吸嘴定位NG数_白 = IniOperate.Read_int("ProductData", "n上料抛料数_白", strPath);

                Global.待机持续时间_白 = TimeSpan.Parse(IniOperate.Read_string("ProductData", "待机持续时间_白", strPath));
                Global.自动运行持续时间_白 = TimeSpan.Parse(IniOperate.Read_string("ProductData", "自动运行持续时间_白", strPath));
                Global.暂停持续时间_白 = TimeSpan.Parse(IniOperate.Read_string("ProductData", "暂停持续时间_白", strPath));
                Global.报警持续时间_白 = TimeSpan.Parse(IniOperate.Read_string("ProductData", "报警持续时间_白", strPath));
                Global.料仓换料时间 = TimeSpan.Parse(IniOperate.Read_string("ProductData", "料仓换料时间", strPath));
                Global.组立时间 = TimeSpan.Parse(IniOperate.Read_string("ProductData", "组立时间", strPath));
            }
            catch
            {
                return false;
            }
            return true;
        }



        public static bool b保存生产数据Lock = false; 
        /// <summary>
        /// 保存每天的生产数据（白班 、、晚班）
        /// </summary>
        public static void Save每天的生产数据()
        {
            string str一级文件夹 = Para_System.strPath_保存日志路径;
            if (Directory.Exists(str一级文件夹) == false)
            {
                Directory.CreateDirectory(str一级文件夹);
            }
            string str二级文件夹 = Para_System.strPath_保存日志路径 + "\\生产数据";
            if (Directory.Exists(str二级文件夹) == false)
            {
                Directory.CreateDirectory(str二级文件夹);
            }

            string filename = DateTime.Now.ToString("yyyyMMddHH");
            if (DateTime.Now.Hour == Para_System.n早班开始时间)
            {
                filename = DateTime.Now.ToString("yyyyMMdd") + "晚班";
            }
            else if (DateTime.Now.Hour == Para_System.n晚班开始时间)
            {
                filename = DateTime.Now.ToString("yyyyMMdd") + "白班";
            }
            string filePath = str二级文件夹 + "\\" + filename + ".ini";
            if (File.Exists(filePath) == false)
            {
                File.Create(filePath).Dispose();
            }
            string ProductData = "生产总数 ：" + Global.n实际产出数_白.ToString() + "\r\n"
                               + "生产盘数 ：" + Global.n生产盘数_白.ToString() + "\r\n"
                               + "抛料数 ：" + Global.n吸嘴定位NG数_白.ToString() + "\r\n";


            string ProductTime = "待机时间：" + Global.待机持续时间_白.Hours.ToString() + "时" + Global.待机持续时间_白.Minutes.ToString() + "分" + Global.待机持续时间_白.Seconds.ToString() + "秒"
                      + "\r\n" + "自动运行时间：" + Global.自动运行持续时间_白.Hours.ToString() + "时" + Global.自动运行持续时间_白.Minutes.ToString() + "分" + Global.自动运行持续时间_白.Seconds.ToString() + "秒"
                      + "\r\n" + "暂停时间：" + Global.暂停持续时间_白.Hours.ToString() + "时" + Global.暂停持续时间_白.Minutes.ToString() + "分" + Global.暂停持续时间_白.Seconds.ToString() + "秒"
                      + "\r\n" + "报警时间：" + Global.报警持续时间_白.Hours.ToString() + "时" + Global.报警持续时间_白.Minutes.ToString() + "分" + Global.报警持续时间_白.Seconds.ToString() + "秒"
                      + "\r\n" + "换料时间：" + Global.料仓换料时间.Hours.ToString() + "时" + Global.料仓换料时间.Minutes.ToString() + "分" + Global.报警持续时间_白.Seconds.ToString() + "秒"
                      + "\r\n" + "组立时间：" + Global.组立时间.Hours.ToString() + "时" + Global.组立时间.Minutes.ToString() + "分" + Global.组立时间.Seconds.ToString() + "秒";
                      
            LogOperate.WriteProductData(filePath, ProductData + "\r\n" + ProductTime);

            //保存完成以后，需要清除所有数据
            Global.n实际产出数_白 = 0;
            Global.n生产盘数_白 = 0;
            Global.n吸嘴定位NG数_白 = 0;
            Global.n料盘定位NG数_白 = 0;
            Global.n实际产出数_白 = 0;

           
            Global.待机持续时间_白 = new TimeSpan(0);
            Global.自动运行持续时间_白 = new TimeSpan(0);
            Global.暂停持续时间_白 = new TimeSpan(0);
            Global.报警持续时间_白 = new TimeSpan(0);
            Global.料仓换料时间 = new TimeSpan(0);
            Global.组立时间 = new TimeSpan(0);
        }

    }
}
