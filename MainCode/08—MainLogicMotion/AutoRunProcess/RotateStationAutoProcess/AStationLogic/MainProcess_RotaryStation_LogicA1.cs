using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tool;

namespace AttachMachine
{
    public static partial class MainProcess
    {

        public static TimeDelay A1Timer { get; set; } = new TimeDelay();
        /// <summary>TODO: 替换为实际的码号规则 / 扫码枪握手。</summary>
        private static void PocketA1BindCodeExample()
        {
            TableA[1].Code = DateTime.Now.ToString("yyMMddHHmmssfff");
        }
        /// <summary>
        /// A1 上料工位（状态 0 → 1）。只往"空"的 1 号穴位放底座，并绑定追溯码
        /// —— 产品整个生命周期的身份。
        /// 注意：A1 不用 StationGate()，因为它的条件就是简单的"穴位为空"。
        /// </summary>
        public static void Logic_AutoA1Load()
        {
            if (Logic.MachinePauseFlag) return;
            StationCost.Tick("A1上料", g_AutoA1LoadStep);          // 工位耗时统计(每拍一行)
            switch (g_AutoA1LoadStep)
            {
                case AutoStationStep.StepWait:
                    break;

                case AutoStationStep.Step0:
                    {
                        //===== 2026-12-29 新增：清料中 A1 不再开新的一轮上料 =====
                        //  清料口径：A1 在最近的一轮上料做完之后才停止取料，所以：
                        //   - 吸嘴/夹爪上已经没有料（清料开始前没取料）→ 直接空拍，不再上料；
                        //   - 吸嘴/夹爪上还留着已经取好的料（含清料瞬间刚取到料的）→ 照常走完这一轮把料放完，
                        //     保证清料结束时吸嘴、夹爪上不压料；这一轮进行中 ATrayPickMain 也会继续补料（见 IsA1InLoadRound）。
                        if (Logic.MachineStopFlag && !IsA1NozzleHaveMat())
                        {
                            g_AutoA1LoadStep = AutoStationStep.StepWait;
                            break;
                        }
                        if (TableA[1].Status == PocketEmpty)
                        {
                            if (Para_System.bManualSingleFeed)  //单个物料上料测试功能
                            {
                                if (Memory.SingleMatFeedDone)
                                {
                                    g_AutoA1LoadStep = AutoStationStep.StepWait;
                                    return;
                                }

                                if (Memory.CurSingleMatFeedCount < Memory.SingleMatFeedHoleNum)
                                {
                                    Memory.CurSingleMatFeedCount++;
                                    g_AutoA1LoadStep = AutoStationStep.StepWait;
                                     return;
                                }
                            }
                            g_AutoA1LoadStep = AutoStationStep.Step1;
                        }
                        else
                        {
                            g_AutoA1LoadStep = AutoStationStep.StepWait;    // 有料，空拍
                        }
                    }
                    break;
                #region 1、G2镜头上料
                case AutoStationStep.Step1:
                    {
                        bool TipReadyPutMat = Memory.AFeedTipPutReady && Memory.AShellGapHaveMat && Memory.AG2TipHaveMat && Memory.AG3TipHaveMat;
                        if (TipReadyPutMat&& MainData.LeftCarryR3.m_bNormalStop && MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop && CanLeftCarryAutoRun())
                        {
                            MainData.ProductOpe.GetAssmblyCTTime();  //统计CT时间

                            if (Para_System.bManualSingleFeed)
                            {
                                Memory.CurSingleMatFeedCount = 0;
                                Memory.SingleMatFeedDone = true;
                            }

                            Logic.SetOutPutOn(MainData.Output_左上料松夹原点阀);
                            Logic.SetOutPutOff(MainData.Output_左上料松夹动点阀);
                            Memory.CodeSum++;
                            TableA[1].Code = Memory.CodeSum.ToString() + RandomStrUtil.GetFixedLenCode(5);
                            MainData.DCyl_左上料松夹.CylMoveToM(true);

                            double TargetX = AStaionPos.A1Feed.G2PutX+MainData.PickG2.OutPutOffsetX;
                            double TargetY=  AStaionPos.A1Feed.G2PutY+MainData.PickG2.OutPutOffsetY;
                            double TargetR= APickPutPara.FeedDownPhotoR[1]+ MainData.PickG2.OutPutOffsetR;

                            Logger.GetInstance().Info($"A1上料 G2放料  【放料位置(X-Y-R):({TargetX:F3},{TargetY:F3},{TargetR:F2})】  基准:({AStaionPos.A1Feed.G2PutX:F2},{AStaionPos.A1Feed.G2PutY:F2})  放料补偿:({MainData.PickG2.OutPutOffsetX:F2},{MainData.PickG2.OutPutOffsetY:F2},{MainData.PickG2.OutPutOffsetR:F2})  拍照R:{APickPutPara.FeedDownPhotoR[1]:F3}");

                            MainData.LeftCarryX.MoveAbsPosBaseAuto(TargetX);
                            MainData.LeftCarryY.MoveAbsPosBaseAuto(TargetY);
                            MainData.LeftCarryR3.MoveAbsPosBaseAuto(TargetR);

                            OneKeyMoveProcess.MachinePauseFlag = true;
                            g_AutoA1LoadStep = AutoStationStep.Step2;
                        }
                    }
                    break;
                case AutoStationStep.Step2:
                    {
                        if (MainData.DCyl_左上料松夹.CheckCylinderStsM()&&MainData.LeftCarryZ3.m_bNormalStop && MainData.LeftCarryR3.m_bNormalStop && MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop && A1Timer.DelayS(0.05))
                        {
                            MainData.LeftCarryZ3.MoveAbsPosBaseAuto(AStaionPos.A1Feed.G2PutZ);
                            g_AutoA1LoadStep = AutoStationStep.Step3;
                        }
                    }
                    break;
                case AutoStationStep.Step3:
                    {
                        if (MainData.LeftCarryZ3.m_bNormalStop && A1Timer.DelayS(0.1))
                        {
                            MainData.LeftCarryZ3.MoveAbsPosBaseAuto(AStaionPos.A1Feed.G2PutZ);
                            Logic.SetOutPutOn(MainData.Output_左搬运R3破真空);
                            Logic.SetOutPutOff(MainData.Output_左搬运R3吸真空);
                            g_AutoA1LoadStep = AutoStationStep.Step4;
                        }
                    }
                    break;
                case AutoStationStep.Step4:
                    {
                        if (MainData.LeftCarryZ3.m_bNormalStop && A1Timer.DelayS(0.15))
                        {
                            Logic.SetOutPutOff(MainData.Output_左搬运R3破真空);
                            g_AutoA1LoadStep = AutoStationStep.Step5;
                        }
                    }
                    break;
                case AutoStationStep.Step5:
                    {
                        if (MainData.LeftCarryZ3.m_bNormalStop && A1Timer.DelayS(0.1))
                        {
                            MainData.LeftCarryZ3.MoveAbsPosBaseAuto(AStaionPos.G2TipWaitZ);
                            g_AutoA1LoadStep = AutoStationStep.Step6;
                        }
                    }
                    break;
                case AutoStationStep.Step6:
                    {
                        if (MainData.LeftCarryZ3.m_bNormalStop && A1Timer.DelayS(0.05))
                        {
                            Memory.AG2TipHaveMat = false;
                            g_AutoA1LoadStep = AutoStationStep.Step7;
                        }
                    }
                    break;
                #endregion

                #region 2、外壳上料
                case AutoStationStep.Step7:
                    {
                        if (true) //&&MainData.LeftCarryZ2.m_bInZeroPos && MainData.LeftCarryZ2.m_bNormalStop &&
                        {
                            //夹爪，G2吸头都有料 开始上料
                            g_AutoA1LoadStep = AutoStationStep.Step8;
                        }
                    }
                    break;
                case AutoStationStep.Step8:     // 等待取料完成
                    {
                        if (MainData.DCyl_左上料松夹.CheckCylinderStsM()&&MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryGripperR.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop && CanLeftCarryAutoRun()) //Z安全判断
                        {
                            //夹爪，G2吸头都有料 开始上料
                            double TargetX = AStaionPos.A1Feed.ShellPutX + MainData.PickShell.OutPutOffsetX;
                            double TargetY = AStaionPos.A1Feed.ShellPutY + MainData.PickShell.OutPutOffsetY;
                            double TargetR = 0;
                            if (!Para_System.bUseSencondPhoto)  //是否启用二次拍照
                            {
                                TargetR = APickPutPara.FeedDownPhotoR[0] + MainData.PickShell.OutPutOffsetR;
                                MainData.LeftCarryGripperR.MoveAbsPosBaseAuto(TargetR);
                            }
                            else
                            {
                                TargetR = MainData.LeftCarryGripperR.m_NowPosMm;
                            }
                            Logger.GetInstance().Info($"A1上料 外壳放料  【放料位置(X-Y-R):({TargetX:F3},{TargetY:F3},{TargetR:F3})】  基准:({AStaionPos.A1Feed.ShellPutX:F3},{AStaionPos.A1Feed.ShellPutY:F3})  放料补偿:({MainData.PickShell.OutPutOffsetX:F3},{MainData.PickShell.OutPutOffsetY:F3},{MainData.PickShell.OutPutOffsetR:F3})  拍照R:{APickPutPara.FeedDownPhotoR[0]:F3}");
                            MainData.LeftCarryX.MoveAbsPosBaseAuto(TargetX);
                            MainData.LeftCarryY.MoveAbsPosBaseAuto(TargetY);
                          
                         
                            OneKeyMoveProcess.MachinePauseFlag = true;
                            g_AutoA1LoadStep = AutoStationStep.Step9;
                        }
                    }
                    break;

                case AutoStationStep.Step9:
                    {
                        if (MainData.LeftCarryGripperR.m_bNormalStop && MainData.LeftCarryZ2.m_bNormalStop && MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop && A1Timer.DelayS(0.05))
                        {
                            MainData.LeftCarryZ2.MoveAbsPosBaseAuto(AStaionPos.A1Feed.ShellPutZ);
                            g_AutoA1LoadStep = AutoStationStep.Step10;
                        }
                    }
                    break;
                case AutoStationStep.Step10:
                    {
                        if (MainData.LeftCarryZ2.m_bNormalStop && MainData.LeftCarryGripper.m_bNormalStop && A1Timer.DelayS(0.05))
                        {
                            MainData.LeftCarryGripper.MoveAbsPosBaseAuto(AStaionPos.A1Feed.ShellOpenPos);
                            g_AutoA1LoadStep = AutoStationStep.Step11;
                        }
                    }
                    break;
                case AutoStationStep.Step11:
                    {
                        if (MainData.LeftCarryZ2.m_bNormalStop && MainData.LeftCarryGripper.m_bNormalStop && A1Timer.DelayS(0.5))
                        {
                            Memory.AShellGapHaveMat = false;
                            MainData.LeftCarryZ2.MoveAbsPosBaseAuto(AStaionPos.GripLeftWaitZ);
                            MainData.DCyl_左上料松夹.CylMoveToM(false);
                            g_AutoA1LoadStep = AutoStationStep.Step11_1;
                        }
                    }
                    break;
                #endregion

                #region 3、Lens中转上料
                case AutoStationStep.Step11_1:
                    {
                        bool StepDone = g_AutoGetTempPlate == AutoStationStep.StepWait;
                        if (StepDone&&MainData.LeftCarryZ2.m_bNormalStop && MainData.DCyl_左上料松夹.CheckCylinderStsO() && A1Timer.DelayS(0.2))
                        {
                            if (Memory.CurPutTemplate==0)       //A开始供料
                            {
                                int FindeIndeX = 0;
                                if (MainData.DCyl_G1前搬运.CheckCylinderStsO()&&MotPara.TempATray.FindTempPutNum(ref FindeIndeX))
                                {
                                    MotPara.TempATray.WrokingMatCount = FindeIndeX;
                                    g_AutoA1LoadStep = AutoStationStep.Step12;
                                }

                            }
                            else if (Memory.CurPutTemplate == 1)   //B开始供料
                            {
                                int FindeIndeX = 0;
                                if (MainData.DCyl_G1后搬运.CheckCylinderStsO() && MotPara.TempBTray.FindTempPutNum(ref FindeIndeX))
                                {
                                    MotPara.TempBTray.WrokingMatCount = FindeIndeX;
                                    g_AutoA1LoadStep = AutoStationStep.Step20;
                                }
                            }
                            
                        }
                    }
                    break;
                #region A 中转上料
                case AutoStationStep.Step12:
                    {
                        int totalNum = MotPara.TempATray.FeedTray.ColNo * MotPara.TempATray.FeedTray.RowNo;
                        if (MotPara.TempATray.WrokingMatCount >= 1 && MotPara.TempATray.WrokingMatCount <= totalNum)
                        {
                            int PhotoIndex = MotPara.TempATray.WrokingMatCount;
                            if (MotPara.TempATray.FeedTray.Status生产盘[PhotoIndex] == (int)LFMapUserControl.LFStatus.Init)
                            {
                                // 计算拍照位置,并移动到目标位置
                                double PhotoX = 0;
                                double PhotoY = 0;
                                MotPara.TempATray.FindTrayTargetPos(PhotoIndex, 0);
                                g_AutoA1LoadStep = AutoStationStep.Step13;
                            }
                            else
                            {
                                g_AutoA1LoadStep = AutoStationStep.Step11_1;
                            }
                        }
                        else if (MotPara.TempATray.WrokingMatCount > totalNum)
                        {
                            //计数超过总数
                            //g_AutoA1LoadStep = AutoStationStep.Step15;           //中转等待
                        }
                    }
                    break;
                case AutoStationStep.Step13:
                    {
                        if (MainData.LeftCarryZ4.m_bNormalStop && MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop && A1Timer.DelayS(0.1) && CanLeftCarryAutoRun())
                        {
                            double TargetX = MotPara.TempATray.FeedTray.TargetXArry[0] + MainData.PickG3.OutPutOffsetX;
                            double TargetY = MotPara.TempATray.FeedTray.TargetYArry[0] + MainData.PickG3.OutPutOffsetY;
                            //===== 2026-12-21 新增：G3中转取料位由「中转盘穴位计算位置 + PickG3 取料补偿」得到，移动前输出日志便于追溯=====
                            Logger.GetInstance().Info($"A1上料 G3中转取料  TempATray  穴位:{MotPara.TempATray.WrokingMatCount}  基准位:0  【取料位置(X-Y):({TargetX:F3},{TargetY:F3})】  料盘位:({MotPara.TempATray.FeedTray.TargetXArry[0]:F3},{MotPara.TempATray.FeedTray.TargetYArry[0]:F3})  取料补偿:({MainData.PickG3.OutPutOffsetX:F3},{MainData.PickG3.OutPutOffsetY:F3})");

                            MainData.LeftCarryX.MoveAbsPosBaseAuto(TargetX);
                            MainData.LeftCarryY.MoveAbsPosBaseAuto(TargetY);
                            g_AutoA1LoadStep = AutoStationStep.Step14;
                        }
                    }
                    break;
                case AutoStationStep.Step14:
                    {
                        if (MainData.LeftCarryZ4.m_bNormalStop && MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop && A1Timer.DelayS(0.1))
                        {
                            MainData.LeftCarryZ4.MoveAbsPosBaseAuto(MotPara.TempATray.BasePosList[0].PosZ);
                            g_AutoA1LoadStep = AutoStationStep.Step15;
                        }
                    }
                    break;
              
                case AutoStationStep.Step15:
                    {
                        if (MainData.LeftCarryZ4.m_bNormalStop && MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop && A1Timer.DelayS(0.1))
                        {
                            Logic.SetOutPutOn(MainData.Output_左搬运R4破真空);
                            Logic.SetOutPutOff(MainData.Output_左搬运R4吸真空);
                            g_AutoA1LoadStep = AutoStationStep.Step16;
                        }
                    }
                    break;
                case AutoStationStep.Step16:
                    {
                        if (MainData.LeftCarryZ4.m_bNormalStop && A1Timer.DelayS(0.1))
                        {
                            Logic.SetOutPutOff(MainData.Output_左搬运R4破真空);
                            g_AutoA1LoadStep = AutoStationStep.Step17;
                        }
                    }
                    break;
                case AutoStationStep.Step17:
                    {
                        if (MainData.LeftCarryZ4.m_bNormalStop && A1Timer.DelayS(0.05))
                        {
                            MainData.LeftCarryZ4.MoveAbsPosBaseAuto(AStaionPos.LensTipWaitZ);
                            g_AutoA1LoadStep = AutoStationStep.Step18;
                        }
                    }
                    break;
                case AutoStationStep.Step18:
                    {
                        if (MainData.LeftCarryZ4.m_bNormalStop)
                        {
                            MotPara.TempATray.SetTempPutDone(MotPara.TempATray.WrokingMatCount, TableA[1].Code);
                            g_AutoA1LoadStep = AutoStationStep.Step40;
                        }
                    }
                    break;
                #endregion

                #region B 中转上料
                case AutoStationStep.Step20:
                    {
                        int totalNum = MotPara.TempBTray.FeedTray.ColNo * MotPara.TempBTray.FeedTray.RowNo;
                        if (MotPara.TempBTray.WrokingMatCount >= 1 && MotPara.TempBTray.WrokingMatCount <= totalNum)
                        {
                            int PhotoIndex = MotPara.TempBTray.WrokingMatCount;
                            if (MotPara.TempBTray.FeedTray.Status生产盘[PhotoIndex] == (int)LFMapUserControl.LFStatus.Init)
                            {
                                // 计算拍照位置,并移动到目标位置
                                double PhotoX = 0;
                                double PhotoY = 0;
                                MotPara.TempBTray.FindTrayTargetPos(PhotoIndex, 0);
                                g_AutoA1LoadStep = AutoStationStep.Step21;
                            }
                        }
                        else if (MotPara.TempBTray.WrokingMatCount > totalNum)
                        {
                            //计数超过总数
                            //g_AutoA1LoadStep = AutoStationStep.Step15;           //中转等待
                        }
                    }
                    break;
                case AutoStationStep.Step21:
                    {
                        //===== 2026-12-18 修改：XY 移动前增加必要条件「左搬运三个吸头Z都高于安全高度」CanLeftCarryAutoRun()（旧条件保留在下面注释里）=====
                        //【修改前原文】if (MainData.LeftCarryZ4.m_bNormalStop && MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop && A1Timer.DelayS(0.05))
                        if (MainData.LeftCarryZ4.m_bNormalStop && MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop && A1Timer.DelayS(0.05) && CanLeftCarryAutoRun())
                        {
                            //===== 2026-12-21 新增：G3中转取料位由 TempBTray 穴位计算得出，移动前输出日志便于追溯=====
                            Logger.GetInstance().Info($"A1上料 G3中转取料  TempBTray  穴位:{MotPara.TempBTray.WrokingMatCount}  基准位:0  【取料位置(X-Y):({MotPara.TempBTray.FeedTray.TargetXArry[0]:F3},{MotPara.TempBTray.FeedTray.TargetYArry[0]:F3})】");
                            MainData.LeftCarryX.MoveAbsPosBaseAuto(MotPara.TempBTray.FeedTray.TargetXArry[0]);
                            MainData.LeftCarryY.MoveAbsPosBaseAuto(MotPara.TempBTray.FeedTray.TargetYArry[0]);
                            g_AutoA1LoadStep = AutoStationStep.Step22;
                        }
                    }
                    break;
                case AutoStationStep.Step22:
                    {
                        if (MainData.LeftCarryZ4.m_bNormalStop && MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop && A1Timer.DelayS(0.02))
                        {
                            MainData.LeftCarryZ4.MoveAbsPosBaseAuto(MotPara.TempBTray.BasePosList[0].PosZ);
                            g_AutoA1LoadStep = AutoStationStep.Step23;
                        }
                    }
                    break;

                case AutoStationStep.Step23:
                    {
                        if (MainData.LeftCarryZ4.m_bNormalStop && MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop && A1Timer.DelayS(0.1))
                        {
                            Logic.SetOutPutOn(MainData.Output_左搬运R4破真空);
                            Logic.SetOutPutOff(MainData.Output_左搬运R4吸真空);
                            g_AutoA1LoadStep = AutoStationStep.Step24;
                        }
                    }
                    break;
                case AutoStationStep.Step24:
                    {
                        if (MainData.LeftCarryZ4.m_bNormalStop && A1Timer.DelayS(0.1))
                        {
                            Logic.SetOutPutOff(MainData.Output_左搬运R4破真空);
                            g_AutoA1LoadStep = AutoStationStep.Step25;
                        }
                    }
                    break;
                case AutoStationStep.Step25:
                    {
                        if (MainData.LeftCarryZ4.m_bNormalStop && A1Timer.DelayS(0.02))
                        {
                            MainData.LeftCarryZ4.MoveAbsPosBaseAuto(AStaionPos.LensTipWaitZ);
                            g_AutoA1LoadStep = AutoStationStep.Step26;
                        }
                    }
                    break;
                case AutoStationStep.Step26:
                    {
                        if (MainData.LeftCarryZ4.m_bNormalStop)
                        {
                            MotPara.TempBTray.SetTempPutDone(MotPara.TempBTray.WrokingMatCount, TableA[1].Code);
                            g_AutoA1LoadStep = AutoStationStep.Step40;
                        }
                    }
                    break;
                #endregion
                #endregion
                case AutoStationStep.Step40:     // 绑定码号 → 状态 = 1
                    {
                        Memory.AG3TipHaveMat = false;
                        Memory.AFeedTipPutReady = false;
                        Memory.AAllTipScanDone = false;
                        Array.Clear(Memory.ATipStatueArry, 0, Memory.ATipStatueArry.Length);

                        TableA[1].Status = AStat.BaseLoaded;                                 // 底座已上料 —— 产品生命周期从这里开始
                        g_AutoA1LoadStep = AutoStationStep.StepWait;
                    }
                    break;
            }
        }


        /// <summary>
        /// 中转平台分配
        /// </summary>
        public static void Logic_AutoTempPlateAssign()
        {
            if (Logic.MachinePauseFlag) return;
            switch (g_AutoGetTempPlate)
            {
                case AutoStationStep.StepWait:
                    break;
                case AutoStationStep.Step0:
                    {
                        if (TableB[1].Status == BStat.FlipDone)  //B1站下料
                        {
                            g_AutoGetTempPlate = AutoStationStep.Step1;
                        }
                        else
                        {
                            if (MotPara.TempATray.FindTempEmptyNum() < MotPara.TempBTray.FindTempEmptyNum())
                            {
                                //B上料  A下料
                                Memory.CurPutTemplate = 1;
                                Memory.CurPickTemplate = 0;
                                MainData.DCyl_G1前搬运.CylMoveToM(true);
                                MainData.DCyl_G1后搬运.CylMoveToM(false);
                                g_AutoGetTempPlate = AutoStationStep.Step5;
                            }
                            else
                            {
                                //B下料  A上料
                                Memory.CurPutTemplate = 0;
                                Memory.CurPickTemplate = 1;

                                MainData.DCyl_G1前搬运.CylMoveToM(false);
                                MainData.DCyl_G1后搬运.CylMoveToM(true);
                                g_AutoGetTempPlate = AutoStationStep.Step10;
                            }
                           
                        }
                    }
                    break;
               
                case AutoStationStep.Step1:
                    {
                        if (true)
                        {
                            int PickIndex = 0;
                            if (MotPara.TempATray.FindTempPickNum(ref PickIndex, TableB[1].Code))
                            {
                                //B上料  A下料
                                Memory.CurPutTemplate = 1;
                                Memory.CurPickTemplate = 0;
                                MainData.DCyl_G1前搬运.CylMoveToM(true);
                                MainData.DCyl_G1后搬运.CylMoveToM(false);
                                g_AutoGetTempPlate = AutoStationStep.Step5;
                            }
                            else if (MotPara.TempBTray.FindTempPickNum(ref PickIndex, TableB[1].Code))
                            {
                                //B下料  A上料
                                Memory.CurPutTemplate = 0;
                                Memory.CurPickTemplate = 1;

                                MainData.DCyl_G1前搬运.CylMoveToM(false);
                                MainData.DCyl_G1后搬运.CylMoveToM(true);
                                g_AutoGetTempPlate = AutoStationStep.Step10;
                            }
                            else
                            {
                                AlarmManager.AddAlarm($"中转盘找不到与成品码[{Memory.StringUnlodeLensCode}]配对的 G3，成品判 NG", level: 1, source: "B侧料盘模块");
                            }
                        }
                    }
                    break;
                case AutoStationStep.Step5:     //B上料  A下料
                    {
                        if (MainData.DCyl_G1前搬运.CheckCylinderStsM()&& MainData.DCyl_G1后搬运.CheckCylinderStsO())
                        {
                            g_AutoGetTempPlate = AutoStationStep.StepWait;
                        }
                    }
                    break;
                case AutoStationStep.Step10:    //B下料  A上料  
                    {
                        if (MainData.DCyl_G1前搬运.CheckCylinderStsO() && MainData.DCyl_G1后搬运.CheckCylinderStsM())
                        {
                            g_AutoGetTempPlate = AutoStationStep.StepWait;
                        }
                    }
                    break;
            }
        }


        /// <summary>
        /// A1 上料工位回零（各工位回零的统一模板）。
        /// 动作顺序：
        ///   Step0/Step1 : Z 轴先抬起（不需要回零的直接走 0 位，需要回零的先回零）——其它轴才能安全移动
        ///   Step2/Step3 : 其它轴再动：需要回原的回原(HomeMove)，不需要回原的直接走 0 位
        ///   Step4       : 各气缸回原点，真空/破真空输出全部关闭，置回零完成
        /// </summary>
        public static void HomeA1()
        {
            
            switch (g_A1Home)
            {
                case StationHomeStep.Step0:     // Z 轴先抬起
                    {
                        if (MainData.LeftCarryZ1.m_bStop&& MainData.LeftCarryZ2.m_bStop&& MainData.LeftCarryZ3.m_bStop&& MainData.LeftCarryZ4.m_bStop)
                        {
                            //左搬运Z1~Z4：不需要回零，直接走0位（抬起）
                            MainData.LeftCarryZ1.MoveAbsPosBaseManual(0);
                            MainData.LeftCarryZ2.MoveAbsPosBaseManual(0);
                            MainData.LeftCarryZ3.MoveAbsPosBaseManual(0);
                            MainData.LeftCarryZ4.MoveAbsPosBaseManual(0);
                            g_A1Home = StationHomeStep.Step1;
                        }
                        
                    }
                    break;
                case StationHomeStep.Step1:     // 等 Z 轴抬起到位
                    {
                        if (MainData.LeftCarryZ1.m_bNormalStop && MainData.LeftCarryZ2.m_bNormalStop && MainData.LeftCarryZ3.m_bNormalStop && MainData.LeftCarryZ4.m_bNormalStop)
                        {
                            MainData.LeftCarryGripper.Initialize(); //初始化
                           g_A1Home = StationHomeStep.Step2;
                        }
                    }
                    break;
                case StationHomeStep.Step2:     // 其它轴动作：需要回原的回原，不需要回原的直接走0位
                    {
                        if (MainData.LeftCarryX.m_bStop && MainData.LeftCarryY.m_bStop && 
                            MainData.LeftCarryR3.m_bStop && MainData.LeftCarryR4.m_bStop&&
                            MainData.LeftScanX.m_bStop   && MainData.LeftScanY.m_bStop &&
                            MainData.LeftCarryGripper.IsInitOK)
                        {
                            //需要回原的：回零
                            MainData.LeftCarryX.HomeMove();
                            MainData.LeftCarryY.HomeMove();

                            MainData.LeftCarryR3.HomeMove();
                            MainData.LeftCarryR4.HomeMove();

                            MainData.LeftScanX.HomeMove();
                            MainData.LeftScanY.HomeMove();

                           
                           //设置位置
                            MainData.LeftCarryGripper.MoveAbsPosBaseManual(1000);
                            MainData.LeftCarryGripperR.MoveAbsPosBaseManual(0);


                            g_A1Home = StationHomeStep.Step3;
                        }
                    }
                    break;
                case StationHomeStep.Step3:     // 等回零/到位完成
                    {
                        bool HomeDone1 = MainData.LeftCarryX.CheckHomeDone() && MainData.LeftCarryY.CheckHomeDone();
                        bool HomeDone2 = MainData.LeftCarryR3.CheckHomeDone() && MainData.LeftCarryR4.CheckHomeDone();
                        bool HomeDone3 = MainData.LeftScanX.CheckHomeDone() && MainData.LeftScanY.CheckHomeDone();
                        if (HomeDone1 && HomeDone2 && HomeDone3)//&& HomeDone4
                        {
                            MainData.LeftCarryR3.SetPosition(0);
                            MainData.LeftCarryR4.SetPosition(0);
                            g_A1Home = StationHomeStep.Step4;
                        }
                    }
                    break;
                case StationHomeStep.Step4:     // 气缸回原点 + 真空全部关闭
                        {
                            MainData.DCyl_左上料松夹.CylMoveToM(false);      //左上料松夹：回原点
                            g_A1Home = StationHomeStep.Step5;
                        }
                    break;
                case StationHomeStep.Step5:     // 气缸回原点 + 真空全部关闭
                    {
                        if (MainData.DCyl_左上料松夹.CheckCylinderStsO())
                        {
                            g_A1Home = StationHomeStep.HomeDone;
                        }
                    }
                    break;
            }
                    

        }




    }
}
