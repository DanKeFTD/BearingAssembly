using AttachMachine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static AttachMachine.Form_AutoCheckPhoto;

namespace AttachMachine
{
    public partial class Form_SemiAutomatic : DevComponents.DotNetBar.Metro.MetroForm
    {
        public Form_SemiAutomatic()
        {
            InitializeComponent();
            button1.BackColor = Color.Gray;
        }
        Thread Thread_PutAndCheck;
        public bool OneKeyPutCheckFlag = false;
        public void StopThread() 
        {
            try
            {
                OneKeyPutCheckFlag = false;
                if (Thread_PutAndCheck != null)
                {
                    Thread_PutAndCheck.Abort();
                    Thread_PutAndCheck = null;
                }
            }
            catch (Exception ex)
            {
            }
           
        }
        /// <summary>
        /// 空闲态按钮颜色是否已经复位过（避免定时器每个周期都重复设置 ColorTable 造成闪烁/无谓重绘）
        /// </summary>
        private bool m_bIdleButtonColorReset = true;

        /// <summary>
        /// 监控线程
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (Logic.MachineAutoMode == true)
            {
                this.Enabled = false;
                OneKeyPutCheckFlag = false;
            }
            else
            {
                this.Enabled = true;

            }


            button1.BackColor = OneKeyMoveProcess.MachinePauseFlag ? Color.Orange : Color.Gray;
            label9.Text = "流程名称:" + OneKeyMoveProcess.StepStr + " 流程步骤:" + OneKeyMoveProcess.ResultStr;

            // 原因1：各流程线程正常结束（把 OneKeyPutCheckFlag 置 false 后退出循环）时，并没有把 Thread_PutAndCheck 清空，
            //        原来的条件 "Thread_PutAndCheck == null" 永远不成立，按钮一直保持高亮、流程状态也不复位；
            //        这里在定时器里检测线程已退出就回收引用（按钮点击判断、以及下一次启动都依赖它）。
            if (Thread_PutAndCheck != null && !Thread_PutAndCheck.IsAlive)
            {
                Thread_PutAndCheck = null;
            }
            if (!OneKeyPutCheckFlag && Thread_PutAndCheck == null)
            {
                //只在 "运行 -> 空闲" 的跳变沿复位一次
                if (!m_bIdleButtonColorReset)
                {
                    ResetAllOneKeyButtonColor();
                    m_bIdleButtonColorReset = true;
                }
            }
            else
            {
                m_bIdleButtonColorReset = false;
            }


        }

        /// <summary>
        /// 复位所有"一键测试"按钮的高亮状态（ColorTable 恢复为默认蓝色）
        /// 注意：本方法只在 UI 线程（timer1_Tick）里调用；buttonX1/buttonX2 复用的点击处理器从来不给自己上高亮色，
        ///       Bt_NgChipPickFromstation / BtLensScan 的流程代码已整段注释，二者均不参与复位。
        /// </summary>
        private void ResetAllOneKeyButtonColor()
        {
            DevComponents.DotNetBar.eButtonColor Blue = DevComponents.DotNetBar.eButtonColor.Blue;

            //----- 上下料 -----
            btn_AutoShellpick.ColorTable = Blue;
            btn_AutoG2pick.ColorTable = Blue;
            btn_AutoG3pick.ColorTable = Blue;
            //===== 2026-12-23 修改：新增底盖一键取料按钮 btn_AutoCappick，纳入统一复位 =====
            btn_AutoCappick.ColorTable = Blue;
            btn_AutoShellFeed.ColorTable = Blue;
            btn_AutoShellADownPos.ColorTable = Blue;
            btn_AutoOKProMaterialPut.ColorTable = Blue;
            btn_AutoNGProMaterialPut.ColorTable = Blue;
            btn_B1FeedMat.ColorTable = Blue;

            //----- 左/右工位 -----
            BtA3Dispense.ColorTable = Blue;
            BtA4BallAttach.ColorTable = Blue;
            Bt_G2LensAttach.ColorTable = Blue;
            BtA6Dispense.ColorTable = Blue;
            btAtoBMove.ColorTable = Blue;
            BtB2CapFlip.ColorTable = Blue;
            BtB4BallAttach.ColorTable = Blue;
            BtB5CapAttach.ColorTable = Blue;
            BtB6Dispense.ColorTable = Blue;
            BtB7Baking.ColorTable = Blue;
            BtB8ProFlip.ColorTable = Blue;
        }

        /// <summary>
        /// 一键流程统一的"启动/停止"点击入口：
        ///   空闲时：弹确认 -> 按钮置高亮 -> 置运行标志/流程名称 -> 执行该工位起始初始化 -> 启动工作线程；
        ///   运行中：弹确认 -> 停线程、清状态、复位按钮颜色。
        /// 各工位只传自己的确认语、流程名、初始化动作和工作线程入口，不再各自复制一份 try/catch/线程管理代码。
        /// </summary>
        /// <param name="btn">本次点击的一键按钮（启动时高亮，停止时随全部按钮一起复位）</param>
        /// <param name="startConfirm">启动确认提示文字</param>
        /// <param name="stepName">流程名称（显示在 label9 上）</param>
        /// <param name="stopConfirm">结束确认提示文字</param>
        /// <param name="initBeforeStart">启动前的工位初始化（没有就传 null）</param>
        /// <param name="worker">工作线程入口方法</param>
        private void ToggleOneKeyFlow(DevComponents.DotNetBar.ButtonX btn, string startConfirm, string stepName, string stopConfirm, Action initBeforeStart, ThreadStart worker)
        {
            try
            {
                if (!OneKeyPutCheckFlag && Thread_PutAndCheck == null)
                {
                    if (MessageBox.Show(startConfirm, "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                    {
                        return;
                    }
                    btn.ColorTable = DevComponents.DotNetBar.eButtonColor.Office2007WithBackground;
                    OneKeyPutCheckFlag = true;
                    //设置起始步骤
                    OneKeyMoveProcess.StepStr = stepName;
                    OneKeyMoveProcess.ResultStr = "";
                    if (initBeforeStart != null)
                    {
                        initBeforeStart();
                    }
                    Thread_PutAndCheck = new Thread(worker);
                    Thread_PutAndCheck.Priority = ThreadPriority.Normal;
                    Thread_PutAndCheck.IsBackground = true;
                    Thread_PutAndCheck.Start();
                }
                else if (OneKeyPutCheckFlag || Thread_PutAndCheck != null)
                {
                    if (MessageBox.Show(stopConfirm, "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    {
                        //确定结束运动
                        return;
                    }
                    StopOneKeyFlow();
                }
            }
            catch
            {
                Form_Main.Instance().ShowMessage("程序出错catch!");
            }
        }

        /// <summary>
        /// 停止当前一键流程：清运行标志 -> 中止并释放工作线程 -> 复位全部一键按钮颜色。
        /// 说明：与重构前各处理器 else 分支的行为一致（Abort 后立刻清引用，可马上重新启动）；
        ///       原来只复位被点的那一个按钮，现在统一复位全部按钮，避免别处残留高亮。
        /// </summary>
        private void StopOneKeyFlow()
        {
            OneKeyPutCheckFlag = false;
            if (Thread_PutAndCheck != null)
            {
                Thread_PutAndCheck.Abort();
                Thread_PutAndCheck = null;
            }
            ResetAllOneKeyButtonColor();
            m_bIdleButtonColorReset = true;
        }

        private void Pause_Click(object sender, EventArgs e)
        {
            if (!OneKeyMoveProcess.MachinePauseFlag)
            {


                OneKeyMoveProcess.MachinePauseFlag = true;
            }
            else
            {
                if (MessageBox.Show("是否继续流程流程", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                    return;

                OneKeyMoveProcess.MachinePauseFlag = false;
            }
        }

        #region  上下料一键手动测试模式

        private void btn_AutoShellpick_Click(object sender, EventArgs e)
        {
            ToggleOneKeyFlow(
                btn_AutoShellpick,
                "是否启动取料？",
                "外壳取料",
                "确定结束外壳自动取料吗",
                () =>
                {
                    OneKeyMoveProcess.g_AutoTrayPickStep = OneKeyMoveProcess.AutoTrayPickMainStep.Step0;
                    MotPara.AShellTray.WrokingMatCount = iIn_LensCount.Value;
                    MotPara.AShellTray.FeedTray.Status生产盘[MotPara.AShellTray.WrokingMatCount] = (int)LFMapUserControl.LFStatus.Init;
                },
                OneKeyShellPickAttach);
        }
        //外壳取料
        public void OneKeyShellPickAttach()
        {
            while (OneKeyPutCheckFlag)
            {
                //供料
                 OneKeyMoveProcess.Logic_AManualTrayPickMain(TrayMat.Shell);
                bool LesnPickDone = OneKeyMoveProcess.g_AutoTrayPickStep == OneKeyMoveProcess.AutoTrayPickMainStep.StepDone;
                bool LesnPickNG = OneKeyMoveProcess.g_AutoTrayPickStep == OneKeyMoveProcess.AutoTrayPickMainStep.StepNG;
                if (LesnPickDone)
                {
                    OneKeyPutCheckFlag = false;
                    //===== 2026-12-23 修改：btn_SetPickPutButtonColor 已废弃（按钮颜色复位改由 timer1_Tick -> ResetAllOneKeyButtonColor 统一处理），调用注释保留 =====
                    //btn_SetPickPutButtonColor();
                    OneKeyMoveProcess.g_AutoTrayPickStep = OneKeyMoveProcess.AutoTrayPickMainStep.None;
                    Form_Main.Instance().ShowMessage("取料完成完成!");
                    System.Threading.Thread.Sleep(20);
                }
                else if(LesnPickNG)
                {
                    OneKeyPutCheckFlag = false;
                    //===== 2026-12-23 修改：同上，btn_SetPickPutButtonColor 已废弃 =====
                    //btn_SetPickPutButtonColor();
                    OneKeyMoveProcess.g_AutoTrayPickStep = OneKeyMoveProcess.AutoTrayPickMainStep.None;
                    Form_Main.Instance().ShowMessage("取料失败!");

                }
                System.Threading.Thread.Sleep(5);
            }
        }

 
        private void btn_AutoG2pick_Click(object sender, EventArgs e)
        {
            ToggleOneKeyFlow(
                btn_AutoG2pick,
                "是否启动G2取料？",
                "G2取料",
                "确定结束G2自动取料吗",
                () =>
                {
                    OneKeyMoveProcess.g_AutoTrayPickStep = OneKeyMoveProcess.AutoTrayPickMainStep.Step0;
                    MotPara.ALensTray.WrokingMatCount = iIn_ChipCount.Value;
                    MotPara.ALensTray.FeedTray.Status生产盘[MotPara.ALensTray.WrokingMatCount] = (int)LFMapUserControl.LFStatus.Init;
                },
                OneKeyG2PickAttach);
        }
        //G2取料
        public void OneKeyG2PickAttach()
        {
            while (OneKeyPutCheckFlag)
            {
                //供料
                OneKeyMoveProcess.Logic_AManualTrayPickMain(TrayMat.G2);
                bool LesnPickDone = OneKeyMoveProcess.g_AutoTrayPickStep == OneKeyMoveProcess.AutoTrayPickMainStep.StepDone;
                bool LesnPickNG = OneKeyMoveProcess.g_AutoTrayPickStep == OneKeyMoveProcess.AutoTrayPickMainStep.StepNG;
                if (LesnPickDone)
                {
                    OneKeyPutCheckFlag = false;
                    //===== 2026-12-23 修改：btn_SetPickPutButtonColor 已废弃（按钮颜色复位改由 timer1_Tick -> ResetAllOneKeyButtonColor 统一处理），调用注释保留 =====
                    //btn_SetPickPutButtonColor();
                    OneKeyMoveProcess.g_AutoTrayPickStep = OneKeyMoveProcess.AutoTrayPickMainStep.None;
                    Form_Main.Instance().ShowMessage("取料完成完成!");
                    System.Threading.Thread.Sleep(20);
                }
                else if (LesnPickNG)
                {
                    OneKeyPutCheckFlag = false;
                    //===== 2026-12-23 修改：同上，btn_SetPickPutButtonColor 已废弃 =====
                    //btn_SetPickPutButtonColor();
                    OneKeyMoveProcess.g_AutoTrayPickStep = OneKeyMoveProcess.AutoTrayPickMainStep.None;
                    Form_Main.Instance().ShowMessage("取料失败!");

                }
                System.Threading.Thread.Sleep(5);
            }
        }


        private void btn_AutoG3pick_Click(object sender, EventArgs e)
        {
            ToggleOneKeyFlow(
                btn_AutoG3pick,
                "是否启动G3取料？",
                "G3取料",
                "确定结束G3自动取料吗",
                () =>
                {
                    OneKeyMoveProcess.g_AutoTrayPickStep = OneKeyMoveProcess.AutoTrayPickMainStep.Step0;
                    MotPara.ALensTray.WrokingMatCount = iIn_G3Count.Value;
                    MotPara.ALensTray.FeedTray.Status生产盘[MotPara.ALensTray.WrokingMatCount] = (int)LFMapUserControl.LFStatus.Init;
                },
                OneKeyG3PickAttach);
        }
        //G3取料
        public void OneKeyG3PickAttach()
        {
            while (OneKeyPutCheckFlag)
            {
                //供料
                OneKeyMoveProcess.Logic_AManualTrayPickMain(TrayMat.G3);
                bool LesnPickDone = OneKeyMoveProcess.g_AutoTrayPickStep == OneKeyMoveProcess.AutoTrayPickMainStep.StepDone;
                bool LesnPickNG = OneKeyMoveProcess.g_AutoTrayPickStep == OneKeyMoveProcess.AutoTrayPickMainStep.StepNG;
                if (LesnPickDone)
                {
                    OneKeyPutCheckFlag = false;
                    //===== 2026-12-23 修改：btn_SetPickPutButtonColor 已废弃（按钮颜色复位改由 timer1_Tick -> ResetAllOneKeyButtonColor 统一处理），调用注释保留 =====
                    //btn_SetPickPutButtonColor();
                    OneKeyMoveProcess.g_AutoTrayPickStep = OneKeyMoveProcess.AutoTrayPickMainStep.None;
                    Form_Main.Instance().ShowMessage("取料完成完成!");
                    System.Threading.Thread.Sleep(20);
                }
                else if (LesnPickNG)
                {
                    OneKeyPutCheckFlag = false;
                    //===== 2026-12-23 修改：同上，btn_SetPickPutButtonColor 已废弃 =====
                    //btn_SetPickPutButtonColor();
                    OneKeyMoveProcess.g_AutoTrayPickStep = OneKeyMoveProcess.AutoTrayPickMainStep.None;
                    Form_Main.Instance().ShowMessage("取料失败!");

                }
                System.Threading.Thread.Sleep(5);
            }
        }


        //外壳下相机定位拍照
        public void OneKeyShellDownPositioning()
        {
            while (OneKeyPutCheckFlag)
            {
                TrayMat Mat = TrayMat.Shell;
                //供料
                OneKeyMoveProcess.Logic_AManualTrayPickMain(Mat);
                bool ActionDone = OneKeyMoveProcess.g_AutoTrayPickStep == OneKeyMoveProcess.AutoTrayPickMainStep.StepDone;
                if (ActionDone)
                {
                    OneKeyPutCheckFlag = false;
                    OneKeyMoveProcess.g_AutoTrayPickStep = OneKeyMoveProcess.AutoTrayPickMainStep.None;
                    if (Memory.ATipStatueArry[(int)Mat] == (int)TipStaute.DownPhotoOK)
                    {
                        Form_Main.Instance().ShowMessage($"{Mat.ToString()}拍照完成!");
                    }
                    else
                    {
                        Form_Main.Instance().ShowMessage($"{Mat.ToString()}拍照失败!");

                    }
                    System.Threading.Thread.Sleep(20);
                }
                
                System.Threading.Thread.Sleep(5);
            }
        
        }

      
        public void OneKeyOKProMaterialPik()
        {
            //while (OneKeyPutCheckFlag)
            //{
            //    //供料
            //    //OneKeyMoveProcess.Logic_OKProMaterialPik();
            //    bool LesnPickDone = OneKeyMoveProcess.g_AutoOKProMaterialPik == OneKeyMoveProcess.AutoOKProMaterialPik.StepDone;
            //    if (LesnPickDone)
            //    {
            //        OneKeyPutCheckFlag = false;
            //        btn_SetPickPutButtonColor();
            //        OneKeyMoveProcess.g_AutoOKProMaterialPik = OneKeyMoveProcess.AutoOKProMaterialPik.None;
            //        Form_Main.Instance().ShowMessage("OK成品治具取料完成!");
            //        System.Threading.Thread.Sleep(20);
            //    }
            //    System.Threading.Thread.Sleep(5);
            //}
        }


     

 
        public void OneKeyNGProMaterialPut()
        {
            //while (OneKeyPutCheckFlag)
            //{
            //    //供料
            //    //OneKeyMoveProcess.NGProMaterialPut();
            //   // bool LesnPickDone = OneKeyMoveProcess.g_AutoNGProMaterialPut == OneKeyMoveProcess.AutoNGProMaterialPut.StepDone;
            //    if (LesnPickDone)
            //    {
            //        OneKeyPutCheckFlag = false;
            //        btn_SetPickPutButtonColor();
            //        //OneKeyMoveProcess.g_AutoNGProMaterialPut = OneKeyMoveProcess.AutoNGProMaterialPut.None;
            //        Form_Main.Instance().ShowMessage("NG成品下料完成!");
            //        System.Threading.Thread.Sleep(20);
            //    }
            //    System.Threading.Thread.Sleep(5);
            //}
        }



        //===== 2026-12-23 修改：已废弃，不再需要。它唯一效果是把 btn_AutoShellpick.BackColor 刷成 DarkGray，
        //       本来是"取料结束清高亮"的土办法（且 G2/G3/底盖取料结束也会去刷外壳取料按钮，对象本来就是错的）。
        //       现在高亮/复位统一走 ToggleOneKeyFlow 设 ColorTable + timer1_Tick -> ResetAllOneKeyButtonColor 复位，
        //       留着它反而有害：BackColor 永久留在 DarkGray，外壳取料按钮下次高亮(Office2007WithBackground 以 BackColor 为底色)会发暗。
        //       旧代码整段注释保留在下方。
        //public void btn_SetPickPutButtonColor()
        //{
        //    if (InvokeRequired)
        //    {
        //        BeginInvoke(new UpdateBtnColorDelegate(btn_SetPickPutButtonColor), new object[] { });
        //        return;
        //    }
        //    btn_AutoShellpick.BackColor = Color.DarkGray;
        //}

        #region OK成品一键下料

        private void btn_AutoOKProMaterialPut_Click(object sender, EventArgs e)
        {
            ToggleOneKeyFlow(
                btn_AutoOKProMaterialPut,
                "是否启动OK成品下料？",
                "OK成品下料",
                "确定结束OK成品下料",
                   () =>
                  {

                      Memory.BTipStatueArry[0] = (int)TipStaute.ScaneOK;
                      Memory.BTipStatueArry[1] = (int)TipStaute.ScaneOK;
                      Memory.BTipStatueArry[2] = (int)TipStaute.ScaneOK;
                      MainProcess.g_AutoBTipScanMainStep = MainProcess.AutoTipScanMainStep.StepDone;
                      MainProcess.g_AutoBTrayUnloadStep = MainProcess.AutoTrayUnloadStep.Step0;
                      Memory.AAllTipScanDone = true;
                      MotPara.BProTray.WrokingMatCount = int_OKproCount.Value;
                      Memory.CruWorkingPlate[2] = 1;
                      Memory.CruWorkingWrokDone[2] = false;

                  },           
                OneKeyOKProMaterialPut);
        }
        public void OneKeyOKProMaterialPut()
        {
            while (OneKeyPutCheckFlag)
            {
                if (!OneKeyMoveProcess.MachinePauseFlag)
                {
                    MainProcess.Logic_BTrayProUnload();
                    if (MainProcess.g_AutoBTrayUnloadStep == MainProcess.AutoTrayUnloadStep.StepDone)
                    {
                        OneKeyPutCheckFlag = false;
                        Form_Main.Instance().ShowMessage("OK成品一键下料完成!");
                        System.Threading.Thread.Sleep(20);
                    }
                }
                System.Threading.Thread.Sleep(5);
            }
        }
        #endregion
        private void btn_AutoNGProMaterialPut_Click(object sender, EventArgs e)
        {
            ToggleOneKeyFlow(
                btn_AutoNGProMaterialPut,
                "是否启动NG成品下料？",
                "NG成品下料",
                "确定结束NG成品下料",
                null,
                OneKeyNGProMaterialPut);
        }

   
        private void btn_AutoShellDownPositioning_Click(object sender, EventArgs e)
        {
            ToggleOneKeyFlow(
                btn_AutoShellADownPos,
                "是否外壳下相机定位？",
                "外壳下相机定位",
                "确定结束芯片下相机定位吗",
                () =>
                {
                    Memory.ATipStatueArry[(int)TrayMat.Shell] = (int)TipStaute.ScaneOK;
                    MainProcess.g_AutoTipScanMainStep = MainProcess.AutoTipScanMainStep.StepDone;
                    Memory.AAllTipScanDone = true;
                    OneKeyMoveProcess.g_AutoTrayPickStep = OneKeyMoveProcess.AutoTrayPickMainStep.ShellPhotoStep50;
                },
                OneKeyShellDownPositioning);
        }

   

        private void Bt_NgChipPickFromstation_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    if (!OneKeyPutCheckFlag && Thread_PutAndCheck == null)
            //    {
            //        if (MessageBox.Show("是否启动芯片NG治具取料？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
            //        {
            //            return;
            //        }
            //        Bt_NgChipPickFromstation.ColorTable = DevComponents.DotNetBar.eButtonColor.Office2007WithBackground;
            //        OneKeyPutCheckFlag = true;
            //        //设置起始步骤
            //        OneKeyMoveProcess.StepStr = "芯片NG治具取料";
            //        OneKeyMoveProcess.ResultStr = "";
            //        OneKeyMoveProcess.g_AutoNGChipPickStation = OneKeyMoveProcess.AutoNGChipPickStation.Step0;

            //        Thread_PutAndCheck = new Thread(OneKeyNGChipPickStation);
            //        Thread_PutAndCheck.Priority = ThreadPriority.Normal;
            //        Thread_PutAndCheck.IsBackground = true;
            //        Thread_PutAndCheck.Start();
            //    }
            //    else if (OneKeyPutCheckFlag || Thread_PutAndCheck != null)
            //    {
            //        if (MessageBox.Show($"确定结束芯片NG治具取料", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            //        {
            //            //确定结束运动
            //            return;
            //        }
            //        OneKeyPutCheckFlag = false;
            //        if (Thread_PutAndCheck != null)
            //        {
            //            Thread_PutAndCheck.Abort();
            //            Thread_PutAndCheck = null;
            //        }
            //        Bt_NgChipPickFromstation.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            //    }

            //}
            //catch
            //{
            //    Form_Main.Instance().ShowMessage("程序出错catch!");
            //}
        }

   
        private void btn_AutoShellFeed_Click(object sender, EventArgs e)
        {
            ToggleOneKeyFlow(
                btn_AutoShellFeed,
                "确定A1一键上料？",
                "一键上料",
                "确定结束A1一键上料吗",
                () =>
                {
                    OneKeyMoveProcess.SetA1Memory();
                    MainProcess.g_AutoA1LoadStep = MainProcess.AutoStationStep.Step0;
                },
                OneKeyA1PutPos);
        }
        public void OneKeyA1PutPos()
        {
            while (OneKeyPutCheckFlag)
            {
                if (!OneKeyMoveProcess.MachinePauseFlag)
                {
                    MainProcess.Logic_AutoA1Load();

                    if (MainProcess.g_AutoA1LoadStep == MainProcess.AutoStationStep.StepWait)
                    {
                        OneKeyPutCheckFlag = false;
                        Form_Main.Instance().ShowMessage("A1工位上料完成!");
                        System.Threading.Thread.Sleep(20);
                    }

                }
                System.Threading.Thread.Sleep(5);
            }
        }

        #endregion




        #region A3点胶手动测试
 
        private void BtA3Dispense_Click(object sender, EventArgs e)
        {
            ToggleOneKeyFlow(
                BtA3Dispense,
                "确定A3一键点胶？",
                "一键点胶",
                "确定结束A3一键涂脂",
                () =>
                {
                    OneKeyMoveProcess.SetA3Memory();
                    MainProcess.g_AutoA3GlueStep = MainProcess.AutoStationStep.Step0;
                },
                OneKeyA3DispensePos);
        }


        public void OneKeyA3DispensePos()
        {
            while (OneKeyPutCheckFlag)
            {
                if (!OneKeyMoveProcess.MachinePauseFlag)
                {
                    MainProcess.Logic_AutoA3Glue();

                    if (MainProcess.g_AutoA3GlueStep == MainProcess.AutoStationStep.StepWait)
                    {
                        OneKeyPutCheckFlag = false;
                        Form_Main.Instance().ShowMessage("A3点胶完成!");
                        System.Threading.Thread.Sleep(20);
                    }

                }
                System.Threading.Thread.Sleep(5);
            }
        }


        #endregion

        #region A4装珠子手动测试
     
        private void BtA4BallAttach_Click(object sender, EventArgs e)
        {
            ToggleOneKeyFlow(
                BtA4BallAttach,
                "确定A4一键装珠子？",
                "一键装珠子",
                "确定结束A4一键装珠子",
                () =>
                {
                    OneKeyMoveProcess.SetA4Memory();
                    MainProcess.g_AutoA4BallStep = MainProcess.AutoStationStep.Step0;
                    MainProcess.g_AutoA4FeedBallStep = MainProcess.AutoFeedBallStep.Step0;
                },
                OneKeyA4BallAttachPos);
        }

        public void OneKeyA4BallAttachPos()
        {
            while (OneKeyPutCheckFlag)
            {
                if (!OneKeyMoveProcess.MachinePauseFlag)
                {
                    MainProcess.Logic_AutoA4FeedBall();
                    MainProcess.Logic_AutoA4Ball();
                    if (MainProcess.g_AutoA4BallStep == MainProcess.AutoStationStep.StepWait)
                    {
                        OneKeyPutCheckFlag = false;
                        Form_Main.Instance().ShowMessage("A4装珠子完成!");
                        System.Threading.Thread.Sleep(20);
                    }
                }
                System.Threading.Thread.Sleep(5);
            }
        }

        #endregion

        #region A5 G2镜头组装
        private void Bt_G2LensAttach_Click(object sender, EventArgs e)
        {
            ToggleOneKeyFlow(
                Bt_G2LensAttach,
                "确定A5一键G2镜头组装？",
                "一键组装G2",
                "确定结束A5 一键装G2镜头",
                () =>
                {
                    OneKeyMoveProcess.SetA5Memory();
                    MainProcess.g_AutoA5LensStep = MainProcess.AutoStationStep.Step0;
                },
                OneKeyA5G2AttachPos);
        }

        public void OneKeyA5G2AttachPos()
        {
            while (OneKeyPutCheckFlag)
            {
                if (!OneKeyMoveProcess.MachinePauseFlag)
                {
                    MainProcess.Logic_AutoA5Lens();
                    if (MainProcess.g_AutoA5LensStep == MainProcess.AutoStationStep.StepWait)
                    {
                        OneKeyPutCheckFlag = false;
                        Form_Main.Instance().ShowMessage("A5G3镜头组装完成完成!");
                        System.Threading.Thread.Sleep(20);
                    }
                }
                System.Threading.Thread.Sleep(5);
            }
        }

        #endregion

        #region  A6涂脂手动测试
        private void BtA6Dispense_Click(object sender, EventArgs e)
        {
            ToggleOneKeyFlow(
                BtA6Dispense,
                "确定A6一键涂脂？",
                "一键涂脂",
                "确定结束A6一键点胶",
                () =>
                {
                    OneKeyMoveProcess.SetA6Memory();
                    MainProcess.g_AutoA6GreaseStep = MainProcess.AutoStationStep.Step0;
                },
                OneKeyA6DispensePos);
        }
        public void OneKeyA6DispensePos()
        {
            while (OneKeyPutCheckFlag)
            {
                if (!OneKeyMoveProcess.MachinePauseFlag)
                {
                    MainProcess.Logic_AutoA6Grease();

                    if (MainProcess.g_AutoA6GreaseStep == MainProcess.AutoStationStep.StepWait)
                    {
                        OneKeyPutCheckFlag = false;
                        Form_Main.Instance().ShowMessage("A6点胶完成!");
                        System.Threading.Thread.Sleep(20);
                    }
                }
                System.Threading.Thread.Sleep(5);
            }
        }

        #endregion

        #region A7-B3搬运
        private void btAtoBMove_Click(object sender, EventArgs e)
        {
            ToggleOneKeyFlow(
                btAtoBMove,
                "确定A7-B3一键搬运？",
                "一键A7-B3一键搬运",
                "确定结束A7-B3一键搬运",
                () =>
                {
                    OneKeyMoveProcess.SetAToBMemory();
                    MainProcess.g_AutoAtoBFeedStep = MainProcess.AutoAtoBFeedStep.Step0;
                },
                OneKeyAtoBMove);
        }
        public void OneKeyAtoBMove()
        {
            while (OneKeyPutCheckFlag)
            {
                if (!OneKeyMoveProcess.MachinePauseFlag)
                {
                    MainProcess.Logic_AToBFeedSubStep();

                    if (MainProcess.g_AutoAtoBFeedStep == MainProcess.AutoAtoBFeedStep.StepWait)
                    {
                        OneKeyPutCheckFlag = false;
                        Form_Main.Instance().ShowMessage("A7-B3一键搬运完成!");
                        System.Threading.Thread.Sleep(20);
                    }
                }
                System.Threading.Thread.Sleep(5);
            }
        }
        #endregion



        #region  B2底盖一键翻转测试
        private void BtB2CapFlip_Click(object sender, EventArgs e)
        {
            ToggleOneKeyFlow(
                BtB2CapFlip,
                "确定B2一键翻转底盖？",
                "一键翻转底盖",
                "确定结束B2一键翻转底盖",
                () =>
                {
                    OneKeyMoveProcess.SetB2Memory();
                    MainProcess.g_AutoB2FlipStep = MainProcess.AutoStationStep.Step0;
                },
                OneKeyB2FlipCapPos);
        }

        public void OneKeyB2FlipCapPos()
        {
            while (OneKeyPutCheckFlag)
            {
                if (!OneKeyMoveProcess.MachinePauseFlag)
                {
                    MainProcess.Logic_AutoB2Flip();
                    if (MainProcess.g_AutoB2FlipStep == MainProcess.AutoStationStep.StepWait)
                    {
                        OneKeyPutCheckFlag = false;
                        Form_Main.Instance().ShowMessage("B2底盖翻转完成!");
                        System.Threading.Thread.Sleep(20);
                    }
                }
                System.Threading.Thread.Sleep(5);
            }
        }



        #endregion

        #region B4装珠子手动测试
        private void BtB4BallAttach_Click(object sender, EventArgs e)
        {
            ToggleOneKeyFlow(
                BtB4BallAttach,
                "确定B4一键装珠子？",
                "一键装珠子",
                "确定结束B4一键装珠子",
                () =>
                {
                    OneKeyMoveProcess.SetB4Memory();
                    MainProcess.g_AutoB4BallStep = MainProcess.AutoStationStep.Step0;
                    MainProcess.g_AutoB4FeedBallStep = MainProcess.AutoFeedBallStep.Step0;
                },
                OneKeyB4BallAttachPos);
        }

        public void OneKeyB4BallAttachPos()
        {
            while (OneKeyPutCheckFlag)
            {
                if (!OneKeyMoveProcess.MachinePauseFlag)
                {
                    MainProcess.Logic_AutoB4FeedBall();
                    MainProcess.Logic_AutoB4Ball();
                    if (MainProcess.g_AutoB4BallStep == MainProcess.AutoStationStep.StepWait)
                    {
                        OneKeyPutCheckFlag = false;
                        Form_Main.Instance().ShowMessage("B4装珠子完成!");
                        System.Threading.Thread.Sleep(20);
                    }
                }
                System.Threading.Thread.Sleep(5);
            }
        }




        #endregion

        #region B5 底盖组装测试
        private void BtB5CapAttach_Click(object sender, EventArgs e)
        {
            ToggleOneKeyFlow(
                BtB5CapAttach,
                "确定B5一键底盖组装？",
                "一键组装底盖",
                "确定结束B5一键底盖组装",
                () =>
                {
                    OneKeyMoveProcess.SetB5Memory();
                    MainProcess.g_AutoB5AssemblyStep = MainProcess.AutoStationStep.Step0;
                },
                OneKeyB5CapAttachPos);
        }

        public void OneKeyB5CapAttachPos()
        {
            while (OneKeyPutCheckFlag)
            {
                if (!OneKeyMoveProcess.MachinePauseFlag)
                {
                    MainProcess.Logic_AutoB5Assembly();
                    if (MainProcess.g_AutoB5AssemblyStep == MainProcess.AutoStationStep.StepWait)
                    {
                        OneKeyPutCheckFlag = false;
                        Form_Main.Instance().ShowMessage("B5底盖组装完成!");
                        System.Threading.Thread.Sleep(20);
                    }
                }
                System.Threading.Thread.Sleep(5);
            }
        }

        #endregion

        #region  B6涂胶手动测试

        private void BtB6Dispense_Click(object sender, EventArgs e)
        {
            
            ToggleOneKeyFlow(
                BtB6Dispense,
                "确定B6一键涂胶？",
                "一键涂胶",
                "确定结束B6一键涂胶",
                () =>
                {
                    OneKeyMoveProcess.SetB6Memory();
                    MainProcess.g_AutoB6GreaseStep = MainProcess.AutoStationStep.Step0;
                },
                OneKeyB6DispensePos);
        }
        public void OneKeyB6DispensePos()
        {
            while (OneKeyPutCheckFlag)
            {
                if (!OneKeyMoveProcess.MachinePauseFlag)
                {
                    MainProcess.Logic_AutoB6Grease();
                    if (MainProcess.g_AutoB6GreaseStep == MainProcess.AutoStationStep.StepWait)
                    {
                        OneKeyPutCheckFlag = false;
                        Form_Main.Instance().ShowMessage("B6点胶完成!");
                        System.Threading.Thread.Sleep(20);
                    }
                }
                System.Threading.Thread.Sleep(5);
            }
        }





        #endregion

        #region B7固化功能为
 
        private void BtB7Baking_Click(object sender, EventArgs e)
        {
            ToggleOneKeyFlow(
                BtB7Baking,
                "确定B7一键固化？",
                "一键固化",
                "确定结束B7一键固化",
                () =>
                {
                    OneKeyMoveProcess.SetB7Memory();
                    MainProcess.g_AutoB7BakingStep = MainProcess.AutoStationStep.Step0;
                },
                OneKeyB7BakingPos);
        }

        public void OneKeyB7BakingPos()
        {
            while (OneKeyPutCheckFlag)
            {
                if (!OneKeyMoveProcess.MachinePauseFlag)
                {
                    MainProcess.Logic_AutoB7Baking();
                    if (MainProcess.g_AutoB7BakingStep == MainProcess.AutoStationStep.StepWait)
                    {
                        OneKeyPutCheckFlag = false;
                        Form_Main.Instance().ShowMessage("B7固化完成!");
                        System.Threading.Thread.Sleep(20);
                    }
                }
                System.Threading.Thread.Sleep(5);
            }
        }




        #endregion

        #region B8 翻转工位
        private void BtB8ProFlip_Click(object sender, EventArgs e)
        {
            ToggleOneKeyFlow(
                BtB8ProFlip,
                "确定B8一键翻转？",
                "一键翻转", //===== 2026-12-23 修改：原代码流程名写成"一键固化"（从B7复制来的），B8是翻转工位，改为"一键翻转"（旧值见下方注释代码）=====
                "确定结束B8一键翻转",
                () =>
                {
                    OneKeyMoveProcess.SetB8Memory();
                    MainProcess.g_AutoB8FlipStep = MainProcess.AutoStationStep.Step0;
                },
                OneKeyB8ProFlip);
        }
        public void OneKeyB8ProFlip()
        {
            while (OneKeyPutCheckFlag)
            {
                if (!OneKeyMoveProcess.MachinePauseFlag)
                {
                    MainProcess.Logic_AutoB8Flip();
                    if (MainProcess.g_AutoB8FlipStep == MainProcess.AutoStationStep.StepWait)
                    {
                        OneKeyPutCheckFlag = false;
                        Form_Main.Instance().ShowMessage("B8翻转完成!");
                        System.Threading.Thread.Sleep(20);
                    }
                }
                System.Threading.Thread.Sleep(5);
            }
        }

        #endregion

        #region  底盖一键取料拍照
        private void btn_AutoCappick_Click(object sender, EventArgs e)
        {
            ToggleOneKeyFlow(
          btn_AutoCappick,
          "是否启动取料？",
          "底盖取料",
          "确定结束底盖自动取料吗",
          () =>
          {

              Memory.CruWorkingPlate[3] = 1;
              Memory.CruWorkingWrokDone[3] = false;
              MainProcess.g_AutoBCapTrayPickStep = MainProcess.AutoTrayPickMainStep.Step0;
              MotPara.BCapTray.WrokingMatCount = iIn_CapCount.Value - 1;
              MotPara.BCapTray.FeedTray.Status生产盘[MotPara.BCapTray.WrokingMatCount] = (int)LFMapUserControl.LFStatus.Init;
          },
          OneKeyCapPickAttach);
        }
        //底盖取料
        public void OneKeyCapPickAttach()
        {
            while (OneKeyPutCheckFlag)
            {
                if (!OneKeyMoveProcess.MachinePauseFlag)
                {
                //供料
                MainProcess.Logic_BCapTrayFeed();
                bool CapPickDone = MainProcess.g_AutoBCapTrayPickStep == MainProcess.AutoTrayPickMainStep.StepDone;
                if (CapPickDone)
                {
                    OneKeyPutCheckFlag = false;
                    Form_Main.Instance().ShowMessage("取料完成完成!");
                    System.Threading.Thread.Sleep(20);
                }
                }
                System.Threading.Thread.Sleep(5);
            }
        }

        #endregion

        #region B1上下料
        private void btn_B1FeedMat_Click(object sender, EventArgs e)
        {
            ToggleOneKeyFlow(
        btn_B1FeedMat,
        "是否启动B1上下料？",
        "B1上下料",
        "确定结束B1上下料吗",
        () =>
        {
            OneKeyMoveProcess.SetB1Memory();
            MainProcess.g_AutoB1LoadUnloadStep = MainProcess.AutoStationStep.Step0;
        },
        OneKeyB1Feed);
        }
        //底盖取料
        public void OneKeyB1Feed()
        {
            while (OneKeyPutCheckFlag)
            {
                //供料
                if (!OneKeyMoveProcess.MachinePauseFlag)
                {
                MainProcess.Logic_AutoB1LoadUnload();
                bool CapPickDone = MainProcess.g_AutoB1LoadUnloadStep == MainProcess.AutoStationStep.StepWait;
                if (CapPickDone)
                {
                    OneKeyPutCheckFlag = false;
                    MotPara.TempATray.FeedTray.G3CodeString[1] = "";
                    Form_Main.Instance().ShowMessage("B1上下料完成!");
                    System.Threading.Thread.Sleep(20);
                }
                }
                System.Threading.Thread.Sleep(5);
            }
        }





        #endregion

















    }
}
