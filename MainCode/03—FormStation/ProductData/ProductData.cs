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
        //  ---- 物料投入计数 + 使用盘数 ----
        public int ShellSum = 0;        // 外壳 计数（外壳盘取料完成 +1）
        public int ShellTrayNum = 0;    // 外壳 使用盘数（0号仓 外壳仓：每上一盘到工作位开始用 +1）
        public int G2Sum = 0;           // G2 计数（镜头盘取料完成 +1）
        public int G3Sum = 0;           // G3 计数（镜头盘取料完成 +1）
        public int G23TrayNum = 0;      // G2/G3 共用盘数（G2、G3 是同一个镜头盘 → 只记一份盘数；1号仓 镜头仓：每上一盘 +1）
        public int CapSum = 0;          // 底盖 计数（底盖盘取料完成 +1）
        public int CapTrayNum = 0;      // 底盖 使用盘数（3号仓 B盖子仓：每上一盘 +1）
        //  ---- 成品计数 ----
        public int OKProSum = 0;        // OK成品 计数（B1 取成品、该穴 NG=false 时 +1）
        public int OKTrayNum = 0;       // OK成品 使用盘数（2号仓 B成品仓：每上一盘到工作位 +1）
        public int NGProSum = 0;        // NG成品 计数（B1 取成品、该穴 NG=true 时 +1）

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

        //===== 2026-12-29 新增：生产统计计数入口（自动流程在动作真正完成后调用，统一在这里 ++，方便以后调整口径）=====
        /// <summary>外壳取料完成（外壳盘取到料）→ 外壳计数 +1</summary>
        public void CountShell() { ShellSum++; }
        /// <summary>G2 取料完成（镜头盘取到料）→ G2 计数 +1</summary>
        public void CountG2() { G2Sum++; }
        /// <summary>G3 取料完成（镜头盘取到料）→ G3 计数 +1</summary>
        public void CountG3() { G3Sum++; }
        /// <summary>底盖取料完成（底盖盘取到料）→ 底盖计数 +1</summary>
        public void CountCap() { CapSum++; }
        /// <summary>B1 取成品：该穴 OK → OK成品计数 +1</summary>
        public void CountOKPro() { OKProSum++; }
        /// <summary>B1 取成品：该穴 NG → NG成品计数 +1</summary>
        public void CountNGPro() { NGProSum++; }
        /// <summary>
        /// 某料仓有一盘料送上工作位开始使用 → 对应盘数 +1（SiloWork Step11 上盘 / Step22 下盘 到位调 InitialTrayData 时调用）。
        /// siloIndex 与 MainProcess 料仓号一致：0=外壳仓(ShellSiloIndex)、1=镜头仓(LensSiloIndex，G2/G3 同一个盘子)、
        /// 2=B成品仓(BProSiloIndex，OK成品盘)、3=B盖子仓(BCapSiloIndex，底盖盘)。
        /// </summary>
        public void CountTrayUsed(int siloIndex)
        {
            switch (siloIndex)
            {
                case 0: ShellTrayNum++; break;
                case 1: G23TrayNum++; break;      // G2、G3 同一个盘子，共用一份盘数
                case 2: OKTrayNum++; break;
                case 3: CapTrayNum++; break;
            }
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

            ShellSum = 0; ShellTrayNum = 0;
            G2Sum = 0; G3Sum = 0; G23TrayNum = 0;
            CapSum = 0; CapTrayNum = 0;
            OKProSum = 0; OKTrayNum = 0;
            NGProSum = 0;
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
                //===== 2026-12-29 修改：写入新生产统计字段（旧键 生产总数/箱体总数/隔板总数/上方抛料/下方抛料 注释保留在下面）=====
                IniOperate.Write("ProductData", "外壳计数", ShellSum.ToString(), strPath);
                IniOperate.Write("ProductData", "外壳盘数", ShellTrayNum.ToString(), strPath);
                IniOperate.Write("ProductData", "G2计数", G2Sum.ToString(), strPath);
                IniOperate.Write("ProductData", "G3计数", G3Sum.ToString(), strPath);
                IniOperate.Write("ProductData", "G2G3盘数", G23TrayNum.ToString(), strPath);
                IniOperate.Write("ProductData", "底盖计数", CapSum.ToString(), strPath);
                IniOperate.Write("ProductData", "底盖盘数", CapTrayNum.ToString(), strPath);
                IniOperate.Write("ProductData", "OK成品计数", OKProSum.ToString(), strPath);
                IniOperate.Write("ProductData", "OK盘数", OKTrayNum.ToString(), strPath);
                IniOperate.Write("ProductData", "NG成品计数", NGProSum.ToString(), strPath);

     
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
                ShellSum = IniOperate.Read_int("ProductData", "外壳计数", strPath);
                ShellTrayNum = IniOperate.Read_int("ProductData", "外壳盘数", strPath);
                G2Sum = IniOperate.Read_int("ProductData", "G2计数", strPath);
                G3Sum = IniOperate.Read_int("ProductData", "G3计数", strPath);
                G23TrayNum = IniOperate.Read_int("ProductData", "G2G3盘数", strPath);
                CapSum = IniOperate.Read_int("ProductData", "底盖计数", strPath);
                CapTrayNum = IniOperate.Read_int("ProductData", "底盖盘数", strPath);
                OKProSum = IniOperate.Read_int("ProductData", "OK成品计数", strPath);
                OKTrayNum = IniOperate.Read_int("ProductData", "OK盘数", strPath);
                NGProSum = IniOperate.Read_int("ProductData", "NG成品计数", strPath);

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
                //===== 2026-12-29 修改：班次存档内容改为新生产统计字段（旧内容注释保留在下面）=====
                string ProductData = "外壳计数 ：" + ShellSum.ToString() + "   外壳盘数 ：" + ShellTrayNum.ToString() + "\r\n"
                                   + "G2计数 ：" + G2Sum.ToString() + "   G3计数 ：" + G3Sum.ToString() + "   G2G3盘数(共用) ：" + G23TrayNum.ToString() + "\r\n"
                                   + "底盖计数 ：" + CapSum.ToString() + "   底盖盘数 ：" + CapTrayNum.ToString() + "\r\n"
                                   + "OK成品计数 ：" + OKProSum.ToString() + "   OK盘数 ：" + OKTrayNum.ToString() + "\r\n"
                                   + "NG成品计数 ：" + NGProSum.ToString() + "\r\n";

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
