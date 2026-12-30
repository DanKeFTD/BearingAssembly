using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tool;

namespace AttachMachine
{
    public class ProductData
    {

        //==============================时间统计===============================
        public TimeSpan OpenSoftTime = new TimeSpan();
        public TimeSpan SteadyTime = new TimeSpan();
        public TimeSpan AutoRunTime = new TimeSpan();
        public TimeSpan PauseTime = new TimeSpan();
        public TimeSpan AlarmTime = new TimeSpan();

        //==============================生产统计=================================

        public int MatSum = 0;   
        public int BoxSum = 0;   
        //public int ProTrayNum  = 0;   
        //public int LensUseCount = 0;  //
        //public int ChipUseCount = 0;  //
        public int BaffleSum = 0;        //
        public int UPNgThrowCount = 0; 
        public int DownNgThrowCount = 0; 
        //public int NGProSum = 0;           //NG产品计数

        //============================生产效率计算CT==============================

        public  DateTime CTStartTime;
        public  DateTime CTEndTime;
        public  TimeSpan CTUseTime;
        public  void GetAssmblyCTTime()
        {
            CTEndTime = DateTime.Now;
            if (CTEndTime > CTStartTime && CTStartTime.Ticks != 0)
            {
                CTUseTime = CTEndTime - CTStartTime;
            }
            //重新开始计数
            CTStartTime = DateTime.Now;
        }


        public void ChangeTime(TimeSpan TimeGap)
        {
            //开机时间
            OpenSoftTime += TimeGap;

            //待机时间
            if (Logic.MachineRunStep == Logic.MachineStatus.Standby || Logic.MachineRunStep == Logic.MachineStatus.WaitHome)
            {
                SteadyTime += TimeGap;
            }
            //自动运行中,结束生产中 时间
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
            {
                AutoRunTime += TimeGap;
            }
            //暂停时间
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && Logic.MachinePauseFlag)
            {
                PauseTime += TimeGap;
            }
            //报警时间
            if (Logic.MachineRunStep == Logic.MachineStatus.Arm)
            {
                AlarmTime += TimeGap;

            }

        }

        public void ResetProData()
        {

            MatSum = 0;
            BoxSum = 0;
            BaffleSum = 0;

            UPNgThrowCount = 0;
            DownNgThrowCount = 0;

            OpenSoftTime = new TimeSpan(0);
            SteadyTime = new TimeSpan(0);
            AutoRunTime = new TimeSpan(0);
            PauseTime = new TimeSpan(0);
            AlarmTime = new TimeSpan(0);
            WriteProductData(CPath.ProductionDataPath);

        }


        public  void WriteProductData(string strPath)
        {
            try
            {
                IniOperate.Write("ProductData", "生产总数", MatSum.ToString(), strPath);
                IniOperate.Write("ProductData", "箱体总数", BoxSum.ToString(), strPath);

                IniOperate.Write("ProductData", "隔板总数", BaffleSum.ToString(), strPath);

                IniOperate.Write("ProductData", "上方抛料", UPNgThrowCount.ToString(), strPath);
                IniOperate.Write("ProductData", "下方抛料", DownNgThrowCount.ToString(), strPath);

                IniOperate.Write("ProductData", "待机持续时", SteadyTime.ToString(), strPath);
                IniOperate.Write("ProductData", "自动运行持续时间", AutoRunTime.ToString(), strPath);
                IniOperate.Write("ProductData", "暂停持续时间", PauseTime.ToString(), strPath);
                IniOperate.Write("ProductData", "报警持续时间", AlarmTime.ToString(), strPath);
            }
            catch (Exception ex)
            {

                throw;
            }

        

        }

        public  bool ReadProcuctData(string strPath)
        {
            try
            {
                MatSum = IniOperate.Read_int("ProductData", "生产总数", strPath);
                BoxSum = IniOperate.Read_int("ProductData", "箱体总数", strPath);
                BaffleSum = IniOperate.Read_int("ProductData", "隔板总数", strPath);

                UPNgThrowCount = IniOperate.Read_int("ProductData", "上方抛料", strPath);
                DownNgThrowCount = IniOperate.Read_int("ProductData", "下方抛料", strPath);
                

                SteadyTime = TimeSpan.Parse(IniOperate.Read_string("ProductData", "待机持续时", strPath));
                AutoRunTime = TimeSpan.Parse(IniOperate.Read_string("ProductData", "自动运行持续时间", strPath));
                PauseTime = TimeSpan.Parse(IniOperate.Read_string("ProductData", "暂停持续时间", strPath));
                AlarmTime = TimeSpan.Parse(IniOperate.Read_string("ProductData", "报警持续时间", strPath));


            }
            catch
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 保存每天的生产数据（白班 、、晚班）
        /// </summary>
        public  void SaveEveryDayProData()
        {
            try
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
                string ProductData = "生产总数 ：" + MatSum.ToString() + "\r\n"
                                   + "箱体总数 ：" + BoxSum.ToString() + "\r\n"
                                   + "隔板总数 ：" + BaffleSum.ToString() + "\r\n"

                                   + "上方抛料 ：" + UPNgThrowCount.ToString() + "\r\n"
                                   + "下方抛料 ：" + DownNgThrowCount.ToString() + "\r\n";


                string ProductTime = "待机时间：" + SteadyTime.Hours.ToString() + "时" + SteadyTime.Minutes.ToString() + "分" + SteadyTime.Seconds.ToString() + "秒" + "\r\n"
                                   + "自动运行时间：" + AutoRunTime.Hours.ToString() + "时" + AutoRunTime.Minutes.ToString() + "分" + AutoRunTime.Seconds.ToString() + "秒" + "\r\n"
                                   + "暂停时间：" + PauseTime.Hours.ToString() + "时" + PauseTime.Minutes.ToString() + "分" + PauseTime.Seconds.ToString() + "秒" + "\r\n"
                                   + "报警时间：" + AlarmTime.Hours.ToString() + "时" + AlarmTime.Minutes.ToString() + "分" + AlarmTime.Seconds.ToString() + "秒";

                LogOperate.WriteProductData(filePath, ProductData + "\r\n" + ProductTime);

                ResetProData();
            }
            catch (Exception ex)
            {

              
            }
         
        }










    }
}
