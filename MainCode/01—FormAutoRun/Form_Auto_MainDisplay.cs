using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;
using System.Threading;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using DevComponents.DotNetBar;
using System.Diagnostics;
using ViewROI;
using Tool;
using BrightIdeasSoftware;
using MyControl;

namespace AttachMachine
{
    public partial class Form_Auto_MainDisplay : DevComponents.DotNetBar.Metro.MetroForm
    {

        public delegate void BtnDelegate(bool bEnable);

        public delegate void ButtonEnble(bool start, bool pause, bool stop, bool home);

        public delegate void FeedButtonEnable(bool endable);

        public delegate void ClearAlarmDelegate();

        Stopwatch m_Stw = new Stopwatch();


        [DllImport("User32.dll")]
        private static extern Int32 SendMessage(IntPtr hWnd, int Msg, int wParam, int Param);
        public const int WM_VSCroll = 0x0115;
        public const int SB_Bottom = 7;

        public Form_Auto_MainDisplay()
        {
            InitializeComponent();
        }

        private void Form_AutoRun_Load(object sender, EventArgs e)
        {
           
            this.BackColor = Color.WhiteSmoke;
            //===== 2026-12-29 修改：旧生产统计框已停用，底色改给新统计标签（旧行注释保留在下面）=====
            foreach (Control ctl in new Control[] { lab_ShellSum, lab_ShellTray, lab_G2Sum, lab_G3Sum, lab_G23Tray,
                                                    lab_CapSum, lab_CapTray, lab_OKSum, lab_OKTray, lab_NGSum })
            {
                ctl.BackColor = Color.Aquamarine;
            }
            //【2026-12-29 修改前原文】
            //lab_MatSum.BackColor = Color.Aquamarine;
            //lab_BoxSum.BackColor = Color.Aquamarine;
            //lab_BaffleSum.BackColor = Color.Aquamarine;
            //lab_UpThrowCount.BackColor = Color.Aquamarine;
            //lab_DownThrowCount.BackColor = Color.Aquamarine;


            lab_CT.BackColor = Color.Aquamarine;
            lab_UPH.BackColor = Color.Aquamarine;

            lab_待机时间.BackColor = Color.PaleTurquoise;
            lab_自动运行时间.BackColor = Color.PaleTurquoise;
            lab_暂停时间.BackColor = Color.PaleTurquoise;
            lab_报警时间.BackColor = Color.PaleTurquoise;

        }

        //1秒钟显示一次
        public void ShowAutoRunData()
        {
            TimeSpan ts时间间隔 = m_Stw.Elapsed;
            m_Stw.Restart();

            MainData.ProductOpe.ChangeTime(ts时间间隔);

            //显示生产数据
            //===== 2026-12-29 修改：生产统计改显示 外壳/G2/G3(共用盘数)/底盖/OK成品+OK盘数/NG成品（旧显示注释保留在下面）=====
            lab_ShellSum.Text = "外壳计数" + "\r\n" + "\r\n" + MainData.ProductOpe.ShellSum.ToString();
            lab_ShellTray.Text = "外壳盘数" + "\r\n" + "\r\n" + MainData.ProductOpe.ShellTrayNum.ToString();
            lab_G2Sum.Text = "G2计数" + "\r\n" + "\r\n" + MainData.ProductOpe.G2Sum.ToString();
            lab_G3Sum.Text = "G3计数" + "\r\n" + "\r\n" + MainData.ProductOpe.G3Sum.ToString();
            lab_G23Tray.Text = "G2G3盘数(共用)" + "\r\n" + "\r\n" + MainData.ProductOpe.G23TrayNum.ToString();
            lab_CapSum.Text = "底盖计数" + "\r\n" + "\r\n" + MainData.ProductOpe.CapSum.ToString();
            lab_CapTray.Text = "底盖盘数" + "\r\n" + "\r\n" + MainData.ProductOpe.CapTrayNum.ToString();
            lab_OKSum.Text = "OK成品计数" + "\r\n" + "\r\n" + MainData.ProductOpe.OKProSum.ToString();
            lab_OKTray.Text = "OK盘数" + "\r\n" + "\r\n" + MainData.ProductOpe.OKTrayNum.ToString();
            lab_NGSum.Text = "NG成品计数" + "\r\n" + "\r\n" + MainData.ProductOpe.NGProSum.ToString();
            //【2026-12-29 修改前原文】
            //lab_MatSum.Text = "生产总数" + "\r\n" + "\r\n" + MainData.ProductOpe.MatSum.ToString();
            //lab_BoxSum.Text = "生产箱数" + "\r\n" + "\r\n" + MainData.ProductOpe.BoxSum.ToString();
            //lab_BaffleSum.Text = "纸板计数" + "\r\n" + "\r\n" + MainData.ProductOpe.BaffleSum.ToString();
            //lab_UpThrowCount.Text = "上方NG抛料" + "\r\n" + "\r\n" + MainData.ProductOpe.UPNgThrowCount.ToString();
            //lab_DownThrowCount.Text = "下方NG抛料" + "\r\n" + "\r\n" + MainData.ProductOpe.DownNgThrowCount.ToString();
            lab_CT.Text = "送料CT(PCs)" + "\r\n" + "\r\n" + MainData.ProductOpe.CTUseTime.TotalSeconds.ToString("0.00");

            double Uph = 0;
            if (MainData.ProductOpe.CTUseTime.TotalSeconds != 0)
            {
                Uph = 3600 / MainData.ProductOpe.CTUseTime.TotalSeconds;
            }
            lab_UPH.Text = "送料UPH" + "\r\n" + "\r\n" + Uph.ToString("0");

            lab_待机时间.Text = "待机时间" + "\r\n" + "\r\n" + MainData.ProductOpe.SteadyTime.Hours.ToString() + "时" + MainData.ProductOpe.SteadyTime.Minutes.ToString() + "分" + MainData.ProductOpe.SteadyTime.Seconds.ToString() + "秒";
            lab_自动运行时间.Text = "自动运行时间" + "\r\n" + "\r\n" + MainData.ProductOpe.AutoRunTime.Hours.ToString() + "时" + MainData.ProductOpe.AutoRunTime.Minutes.ToString() + "分" + MainData.ProductOpe.AutoRunTime.Seconds.ToString() + "秒";
            lab_暂停时间.Text = "暂停时间" + "\r\n" + "\r\n" + MainData.ProductOpe.PauseTime.Hours.ToString() + "时" + MainData.ProductOpe.PauseTime.Minutes.ToString() + "分" + MainData.ProductOpe.PauseTime.Seconds.ToString() + "秒";
            lab_报警时间.Text = "报警时间" + "\r\n" + "\r\n" + MainData.ProductOpe.AlarmTime.Hours.ToString() + "时" + MainData.ProductOpe.AlarmTime.Minutes.ToString() + "分" + MainData.ProductOpe.AlarmTime.Seconds.ToString() + "秒";

            groupBox3.BackColor = Color.Silver;
            groupBox4.BackColor = Color.Silver;

        }

        //启动
        private void btnStart_Click(object sender, EventArgs e)
        {


             if (Logic.MachineHomeDone == false)
            {
                Form_Main.Instance().ShowMessage("设备未复位，无法自动运行！");
                return;
            }
            //if (!Para_System.b屏蔽安全门 && Logic.Card0DiBit[MainData.Input_安全门.m_byteIndex, MainData.Input_安全门.m_bitOffset] == Constant.IoOff)
            //{
            //    Form_Main.Instance().ShowMessage("安全门 未关上!");
            //    return;
            //}
            if (MainData.MotionCard0.m_bInitOK == false)
            {
                Form_Main.Instance().ShowMessage("运动控制卡 未初始化!");
                return;
            }
            if (Logic.MachineRunStep == Logic.MachineStatus.Homing)
            {
                Form_Main.Instance().ShowMessage("设备正在回零中！");
                return;
            }
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && Logic.MachinePauseFlag == false)
            {
                Form_Main.Instance().ShowMessage("设备正在自动运行中！");
                return;
            }
            if (Logic.MachineRunStep == Logic.MachineStatus.Arm || Logic.MachineLowArmFlag || Logic.MachineHighArmFlag)
            {
                Form_Main.Instance().ShowMessage("设备正在报警中！");
                return;
            }
            if (!MainData.CheckAllCamIsOpen())
            {
                Form_Main.Instance().ShowMessage("相机未全部连接，请检查！");
                return;
            }
            if (!MainData.CheckAllAxisIsServe())
            {
                Form_Main.Instance().ShowMessage("轴未全部使能！");
                return;
            }
            if (!MainData.CheckAllAxisIsInPos())
            {
                Form_Main.Instance().ShowMessage("至少有一个轴不在不在目标位置，请手动处理！");
                return;
            }

            if (MessageBox.Show(Form_Main.Instance(), "确定要启动么？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            Logic.StartOfSotfware = true;      //启动信号
        }

        //暂停按钮（操作面板显示为“停止”）
        private void btnPause_Click(object sender, EventArgs e)
        {
            if (Logic.MachineRunStep != Logic.MachineStatus.AutoRun && Logic.MachineRunStep != Logic.MachineStatus.Homing)
            {
                Form_Main.Instance().ShowMessage("设备不在自动运行中，无需停止！");
                return;
            }
            if (Logic.MachinePauseFlag == true)
            {
                Form_Main.Instance().ShowMessage("设备已经处于暂停状态，无需暂停！");
                return;
            }
            Logic.PauseOfSotfware = true;
        }

        //===== 2026-12-29 新增：主界面「清料」按钮（清料/结束生产）=====
        //  这里只发清料信号 Logic.StopOfSotfware（MainProcess 状态转换里会转成 Logic.MachineStopFlag），
        //  真正的流程由 MainProcess.Logic_AutoClearOut（清料状态机）执行：
        //    左工位停止上料（A1 在途这一轮上料做完后不再取料）
        //    → A/B 转盘继续转，把在制品排空
        //    → 退还 4 个料仓（外壳/镜头/成品/底盖）的上下料盘
        //    → 结束生产，设备进入【待复位】。
        //  只允许在自动运行、未暂停、且还没开始清料时触发。
        private void btnClearOut_Click(object sender, EventArgs e)
        {
            if (Logic.MachineRunStep != Logic.MachineStatus.AutoRun || Logic.MachinePauseFlag)
            {
                Form_Main.Instance().ShowMessage("设备不在自动运行中，无法清料！");
                return;
            }
            if (Logic.MachineStopFlag)
            {
                Form_Main.Instance().ShowMessage("设备已经在清料中，请等待清料完成！");
                return;
            }
            if (MessageBox.Show(Form_Main.Instance(),
                "确定要清料（结束生产）吗？\r\n\r\n" +
                "1、左工位停止上料（在途这一轮上料做完后不再取料）；\r\n" +
                "2、A/B 转盘继续旋转，把机上在制品全部做完排空；\r\n" +
                "3、排空后把 4 个料仓的上下料盘全部退还料仓；\r\n" +
                "4、清料结束设备进入【待复位】，需重新复位后才能再启动。",
                "清料确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }
            Logic.StopOfSotfware = true;      // 清料信号 → MainProcess 状态转换里置 Logic.MachineStopFlag
        }

        private void btnHome_Click(object sender, EventArgs e)
        {

            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
            {
                Form_Main.Instance().ShowMessage("设备在自动运行中，不能复位！");
                return;
            }

            if (User.CheckUserIsLogin())
            {
                if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)   //管理员 模式下， 如果处于暂停中，可以复位
                {
                    Form_Main.Instance().ShowMessage("设备在自动运行中，不能复位！");
                    return;
                }
            }
            else
            {
                Form_Main.Instance().ShowMessage("请先登录！");
                return;
            }
            if (!MainData.CheckAllCamIsOpen())
            {
                Form_Main.Instance().ShowMessage("相机未全部连接，请检查！");
                return;
            }
            if (!MainData.CheckAllAxisIsServe())
            {
                Form_Main.Instance().ShowMessage("轴未全部使能！");
                return;
            }
            
            if (Logic.MachineAutoMode == true)
            {
                Form_Main.Instance().ShowMessage("设备在自动运行中，不能复位！");
                return;
            }
            if (Logic.MachineRunStep == Logic.MachineStatus.Homing)
            {
                Form_Main.Instance().ShowMessage("设备正在复位中！");
                return;
            }
            if (Logic.MachineRunStep == Logic.MachineStatus.Arm)
            {
                Form_Main.Instance().ShowMessage("设备报警中，无法复位，请先清除报警！");
                return;
            }
            if (CPath.ProductName == "")
            {
                Form_Main.Instance().ShowMessage("工程未加载，请打开一个工程!");
                return;
            }

            if (MessageBox.Show("确定要复位么？", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1) != DialogResult.OK)
            {
                return;
            }
            Logic.StartOfSotfware = false;
            Logic.PauseOfSotfware = false;
            Logic.MachinePauseFlag = false;
            Logic.HomeOfSotfware = true;
        }
        

        public void EnableBtn(bool start, bool pause, bool stop, bool home)         
        {
            try
            {
                if (this.InvokeRequired)
                {
                    ButtonEnble d = new ButtonEnble(EnableBtn);
                    this.BeginInvoke(d, new object[] { start, pause, stop, home });
                    return;
                }
                btnStart.Enabled = start;
                if (start == true)
                {
                    btnStart.SymbolColor = Color.Black;
                    btnStart.TextColor = Color.Black;
                }
                else
                {
                    btnStart.SymbolColor = Color.Gray;
                    btnStart.TextColor = Color.Gray;
                }
                btnPause.Enabled = pause;
                if (pause == true)
                {
                    btnPause.SymbolColor = Color.Black;
                    btnPause.TextColor = Color.Black;
                }
                else
                {
                    btnPause.SymbolColor = Color.Gray;
                    btnPause.TextColor = Color.Gray;
                }
            }
            catch
            {

            }
        }

        private void btn_Clear生产数据_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"需要清除生产数据吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            MainData.ProductOpe.ResetProData();

           // Global.n生产总数_白 = 0;
            //Global.n生产盘数_白 = 0;
            //Global.n吸嘴定位NG数_白 = 0;
            //Global.n料盘定位NG数_白 = 0;
            //Global.n实际产出数_白 = 0;

            //Global.待机持续时间_白 = new TimeSpan(0);
            //Global.自动运行持续时间_白 = new TimeSpan(0);
            //Global.暂停持续时间_白 = new TimeSpan(0);
            //Global.报警持续时间_白 = new TimeSpan(0);
            //Global.料仓换料时间 = new TimeSpan(0);

            //Global.WriteProductData(CPath.ProductionDataPath);
        }
    
        public void FeedButtonEnableBtn(bool enable)
        {
            try
            {
                if (this.InvokeRequired)
                {
                    FeedButtonEnable d = new FeedButtonEnable(FeedButtonEnableBtn);
                    this.BeginInvoke(d, new object[] { enable });
                    return;
                }
                //bt_initialSilo.Enabled = enable;
            }
            catch
            {

            }
        }






      
        private void Bt_ConfirmFeeMat_Click(object sender, EventArgs e)
        {
            if (Memory.SingleMatFeedDone)
            {
                if (MessageBox.Show(Form_Main.Instance(), "确认重新单颗上料吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
                {
                    return;
                }
                Memory.SingleMatFeedDone = false;
                Memory.SingleMatFeedHoleNum = (int)dSingleConut.Value;
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            Bt_ConfirmFeeMat.BackColor = Memory.SingleMatFeedDone ? Color.Green : Color.Gray;

            if (Para_System.bManualSingleFeed)
            {
                group_test.Visible = true;
            }
            else
            {
                Memory.SingleMatFeedDone = false;
                group_test.Visible = false;
            }

        }

        private void richTextBoxEx1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
