using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    public static partial class MainProcess
    {

        /// <summary>
        /// B1工位的上下料，重点逻辑信号  Memory.BFeedTipPutReady
        /// </summary>
        public static void Logic_AutoB1LoadUnload()
        {
            if (Logic.MachinePauseFlag) return;
            StationCost.Tick("B1上下料", g_AutoB1LoadUnloadStep);  // 工位耗时统计(每拍一行)
            switch (g_AutoB1LoadUnloadStep)
            {
                case AutoStationStep.StepWait:
                    break;

                case AutoStationStep.Step0:         // 先下料，后上料
                    {
                        bool TableBStatueOK = TableA[5].Status >= AStat.BallDone;  //  A5装镜头工位判断： A4工位(前一工位)装珠子是否完成

          
                        if (TableB[1].Status == BStat.FlipDone && !Memory.BUnloadGripHaveMat && Memory.BFeedTipPutReady)//成品到站
                        {
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step1;     // 下料成品
                        }
                        else if (TableB[1].Status == PocketEmpty && TableBStatueOK && Memory.BLoadCapTipHaveMat && Memory.BFeedTipPutReady)
                        {
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step20;     // 直接上盖
                        }
                        else if (TableB[1].Status == PocketEmpty && !TableBStatueOK && Memory.BUnloadGripHaveMat && Memory.BFeedTipPutReady)
                        {
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step30;     // 中转取料
                        }
                        else if (TableB[1].Status == PocketEmpty && !TableBStatueOK)
                        {
                            g_AutoB1LoadUnloadStep = AutoStationStep.StepWait;
                            return;
                        }

                    }
                    break;

                #region 穴位取成品
                case AutoStationStep.Step1:
                    {
                        if (true)
                        {
                            Memory.BUnloadGripMatOK = TableB[1].NG ? false : true;
                            //===== 2026-12-29 新增：生产统计 —— 成品出站（B1 取成品）按该穴 NG 标志分拣计数：OK→OK成品+1，NG→NG成品+1 =====
                            if (Memory.BUnloadGripMatOK) MainData.ProductOpe.CountOKPro();
                            else MainData.ProductOpe.CountNGPro();
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step2;
                        }
                    }
                    break;
                case AutoStationStep.Step2:
                    {
                        if (MainData.RightCarryX.m_bNormalStop && MainData.RightCarryY.m_bNormalStop && MainData.RightCarryGripper.m_bNormalStop && MainData.RightCarryGripperR.m_bNormalStop && CanRightCarryAutoRun())
                        {
                            MainData.RightCarryX.MoveAbsPosBaseAuto(BStaionPos.B1Feed.OKProPickX);
                            MainData.RightCarryY.MoveAbsPosBaseAuto(BStaionPos.B1Feed.OKProPickY);

                            MainData.RightCarryGripper.MoveAbsPosBaseAuto(BStaionPos.B1Feed.GripOpenPos);
                            MainData.RightCarryGripperR.MoveAbsPosBaseAuto(BStaionPos.B1Feed.OKProPickR);

                            MainData.DCyl_右上下料松夹.CylMoveToM(true);
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step3;
                        }
                    }
                    break;
                case AutoStationStep.Step3:
                    {
                        bool CylOpen = MainData.DCyl_右上下料松夹.CheckCylinderStsM();
                        if (CylOpen && MainData.RightCarryX.m_bNormalStop && MainData.RightCarryY.m_bNormalStop && MainData.RightCarryGripper.m_bNormalStop && MainData.RightCarryGripperR.m_bNormalStop && B1LoadTimer.DelayS(0.3))
                        {
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step4;
                        }
                    }
                    break;
                case AutoStationStep.Step4:
                    {
                        if (MainData.RightCarryZ2.m_bNormalStop)
                        {
                            MainData.RightCarryZ2.MoveAbsPosBaseAuto(BStaionPos.B1Feed.OKProPickZ);
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step5;
                        }
                    }
                    break;
                case AutoStationStep.Step5:
                    {
                        if (MainData.RightCarryZ2.m_bNormalStop && MainData.RightCarryGripper.m_bNormalStop && B1LoadTimer.DelayS(0.4))
                        {
                            MainData.RightCarryGripper.MoveAbsPosBaseAuto(BStaionPos.B1Feed.GripClosePos);
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step6;
                        }
                    }
                    break;
                case AutoStationStep.Step6:
                    {
                        if (MainData.RightCarryZ2.m_bNormalStop && MainData.RightCarryGripper.m_bNormalStop && B1LoadTimer.DelayS(0.4))
                        {
                            MainData.RightCarryZ2.MoveAbsPosBaseAuto(BStaionPos.GripWaitZ);
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step7;
                        }
                    }
                    break;
                case AutoStationStep.Step7:
                    {
                        if (MainData.RightCarryZ2.m_bNormalStop)
                        {
                            Memory.BUnloadGripHaveMat = true;
                            Memory.StringUnlodeLensCode = TableB[1].Code;
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step10;
                        }
                    }
                    break;
                case AutoStationStep.Step8:
                    {
                        if (true)
                        {
                            //g_AutoB1LoadUnloadStep = AutoStationStep.Step4;
                        }
                    }
                    break;
                case AutoStationStep.Step10:         // 分拣：NG 抛料 / OK 收料 + 上传
                    {
                        bool TemplateFindOK = g_AutoGetTempPlate == AutoStationStep.StepWait;  //等待中转分配流程结束：完成平台分配
                        if (TemplateFindOK)
                        {
                            TableB[1].Clear();                                   // 穴位数据复位
                            g_AutoBTipScanMainStep = AutoTipScanMainStep.Step0;  // 触发扫码流程;
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step0;    
                        }
                    }
                    break;
                #endregion

                #region 穴位上盖子 
                case AutoStationStep.Step20:
                    {
                        if (MainData.RightCarryX.m_bNormalStop && MainData.RightCarryY.m_bNormalStop && MainData.RightCarryR3.m_bNormalStop
                            && Memory.BLoadCapTipHaveMat && Memory.BFeedTipPutReady && CanRightCarryAutoRun())
                        {
                            double TargetX = BStaionPos.B1Feed.CapPutX + MainData.PickCapPro.OutPutOffsetX;
                            double TargetY = BStaionPos.B1Feed.CapPutY + MainData.PickCapPro.OutPutOffsetY;
                            double TragetR = 0;

                            MainData.RightCarryX.MoveAbsPosBaseAuto(TargetX);
                            MainData.RightCarryY.MoveAbsPosBaseAuto(TargetY);

                            if (Memory.SencondBPhotoFlag)
                            {
                                TragetR = MainData.RightCarryR3.m_NowPosMm;
                            }
                            else
                            {
                                TragetR = BPickPutPara.UnFeedDownPhotoR[2] + MainData.PickCapPro.OutPutOffsetR;
                                MainData.RightCarryR3.MoveAbsPosBaseAuto(TragetR);
                            }

                            //===== 2026-12-28 修改：穴位上盖子（B1 底盖放料）补输出日志：记录本拍算出的放料位置 X/Y/R、基准、放料补偿、拍照R 与是否二次拍照（R 走当前值），方便现场核对位置 =====
                            Logger.GetInstance().Info($"B1上料 穴位上盖子  【放料位置(X-Y-R):({TargetX:F3},{TargetY:F3},{TragetR:F3})】  基准:({BStaionPos.B1Feed.CapPutX:F3},{BStaionPos.B1Feed.CapPutY:F3})  放料补偿:({MainData.PickCapPro.OutPutOffsetX:F3},{MainData.PickCapPro.OutPutOffsetY:F3},{MainData.PickCapPro.OutPutOffsetR:F3})  拍照R:{BPickPutPara.UnFeedDownPhotoR[2]:F3}  二次拍照:{Memory.SencondBPhotoFlag}");

                            Logic.SetOutPutOff(MainData.Output_右上下料松夹原点阀);
                            Logic.SetOutPutOn(MainData.Output_右上下料松夹动点阀);

                            g_AutoB1LoadUnloadStep = AutoStationStep.Step21;
                        }
                    }
                    break;
                case AutoStationStep.Step21:
                    {
                        bool CylOpen = MainData.DCyl_右上下料松夹.CheckCylinderStsM();
                        if (CylOpen && MainData.RightCarryX.m_bNormalStop && MainData.RightCarryY.m_bNormalStop && MainData.RightCarryR3.m_bNormalStop && B1LoadTimer.DelayS(0.4))
                        {
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step22;
                        }
                    }
                    break;
                case AutoStationStep.Step22:
                    {
                        if (MainData.RightCarryZ3.m_bNormalStop)
                        {
                            MainData.RightCarryZ3.MoveAbsPosBaseAuto(BStaionPos.B1Feed.CapPutZ);
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step23;
                        }
                    }
                    break;
                case AutoStationStep.Step23:
                    {
                        if (MainData.RightCarryZ3.m_bNormalStop && B1LoadTimer.DelayS(0.2))
                        {
                            Logic.SetOutPutOff(MainData.Output_右搬运R3吸真空);
                            Logic.SetOutPutOn(MainData.Output_右搬运R3破真空);
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step24;
                        }
                    }
                    break;
                case AutoStationStep.Step24:
                    {
                        if (B1LoadTimer.DelayS(0.2))
                        {
                            Logic.SetOutPutOff(MainData.Output_右搬运R3破真空);

                            Logic.SetOutPutOn(MainData.Output_右上下料松夹原点阀);
                            Logic.SetOutPutOff(MainData.Output_右上下料松夹动点阀);
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step25;
                        }
                    }
                    break;
                case AutoStationStep.Step25:
                    {
                        bool CylOpen = MainData.Input_右上下料松夹原点.Value;
                        if (CylOpen && B1LoadTimer.DelayS(0.4) && MainData.RightCarryZ3.m_bNormalStop)
                        {
                            MainData.RightCarryZ3.MoveAbsPosBaseAuto(BStaionPos.CapTipWaitZ);
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step26;
                        }
                    }
                    break;
                case AutoStationStep.Step26:
                    {
                        if (MainData.RightCarryZ3.m_bNormalStop)
                        {
                            TableB[1].Status = BStat.CoverLoaded;
                            Memory.BLoadCapTipHaveMat = false;
                            //Memory.BFeedTipPutReady = false;                //上料准备置为false
                            MainData.DCyl_右上下料松夹.CylMoveToM(false);
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step30;
                        }
                    }
                    break;
                #endregion

                #region 中转取料
                case AutoStationStep.Step30:
                    {
                        if (Memory.BUnloadGripHaveMat)
                        {
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step31;
                        }
                        else
                        {
                            Memory.BFeedTipPutReady = false;
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step50;
                        }
                    }
                    break;
                case AutoStationStep.Step31:
                    {
                        bool TemplatePickPosFindOK = g_AutoGetTempPlate == AutoStationStep.StepWait;
                        if (TemplatePickPosFindOK)
                        {
                            g_AutoSubTempPlatePickStep = AutoTempPlatePickStep.Step0;
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step32;
                        }
                    }
                    break;
                case AutoStationStep.Step32:
                    {
                        LogicSubBTempTrayG3Pick();//G3中转取料
                        if (g_AutoSubTempPlatePickStep == AutoTempPlatePickStep.StepDone)
                        {
                            Memory.BFeedTipPutReady = false;
                            MainData.DCyl_右上下料松夹.CylMoveToM(false);
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step50;
                        }
                    }
                    break;
                #endregion
                case AutoStationStep.Step50:         
                    {
                        if (MainData.DCyl_右上下料松夹.CheckCylinderStsO())
                        {
                              // 盖子已上料，B1上料结束
                            g_AutoB1LoadUnloadStep = AutoStationStep.StepWait;
                        }
                    
                    }
                    break;
            }
        }


        /// <summary>
        /// B1 上下料工位回零（模板同 HomeA1）：
        ///   Z 先抬起 → 其它轴（需要回原的回原 / 不需要的直接走 0）→ 气缸回原点 + 真空全关 → HomeDone
        /// </summary>
        public static void HomeB1()
        {
            switch (g_B1Home)
            {
                case StationHomeStep.Step0:     // Z 轴先抬起
                    {
                        if (MainData.RightCarryZ1.m_bStop && MainData.RightCarryZ2.m_bStop && MainData.RightCarryZ3.m_bStop && MainData.RightCarryZ4.m_bStop)
                        {
                            //右搬运Z1~Z4：不需要回零，直接走0位（抬起）
                            MainData.RightCarryZ1.MoveAbsPosBaseManual(0);
                            MainData.RightCarryZ2.MoveAbsPosBaseManual(0);
                            MainData.RightCarryZ3.MoveAbsPosBaseManual(0);
                            MainData.RightCarryZ4.MoveAbsPosBaseManual(0);
                            g_B1Home = StationHomeStep.Step1;
                        }
                    }
                    break;
                case StationHomeStep.Step1:     // 等 Z 轴抬起到位
                    {
                        if (MainData.RightCarryZ1.m_bNormalStop && MainData.RightCarryZ2.m_bNormalStop && MainData.RightCarryZ3.m_bNormalStop && MainData.RightCarryZ4.m_bNormalStop)
                        {
                            MainData.RightCarryGripper.Initialize();
                            g_B1Home = StationHomeStep.Step2;
                        }
                    }
                    break;
                case StationHomeStep.Step2:     // 其它轴动作：需要回原的回原，不需要回原的直接走0位
                    {
                        if (MainData.RightCarryX.m_bStop && MainData.RightCarryY.m_bStop &&
                            MainData.RightCarryR1.m_bStop && MainData.RightCarryR3.m_bStop &&
                            MainData.RightScanX.m_bStop && MainData.RightScanY.m_bStop &&
                            MainData.RightCarryGripper.IsInitOK
                            )//MainData.RightCarryGripper.m_bStop && MainData.RightCarryGripperR.m_bStop
                        {
                            //需要回原的：回零
                            MainData.RightCarryX.HomeMove();
                            MainData.RightCarryY.HomeMove();

                            MainData.RightCarryR1.HomeMove();
                            MainData.RightCarryR3.HomeMove();

                            MainData.RightScanX.HomeMove();
                            MainData.RightScanY.HomeMove();

                            //不需要回原的：直接走0位（电抓张开位）
                            MainData.RightCarryGripper.MoveAbsPosBaseManual(1000);
                            MainData.RightCarryGripperR.MoveAbsPosBaseManual(0);

                            g_B1Home = StationHomeStep.Step3;
                        }
                    }
                    break;
                case StationHomeStep.Step3:     // 等回零/到位完成
                    {
                        bool HomeDone1 = MainData.RightCarryX.CheckHomeDone() && MainData.RightCarryY.CheckHomeDone();
                        bool HomeDone2 = MainData.RightCarryR1.CheckHomeDone() && MainData.RightCarryR3.CheckHomeDone();
                        bool HomeDone3 = MainData.RightScanX.CheckHomeDone() && MainData.RightScanY.CheckHomeDone();
                        //bool HomeDone4 = MainData.RightCarryGripper.m_bNormalStop && MainData.RightCarryGripperR.m_bNormalStop;
                        if (HomeDone1 && HomeDone2 && HomeDone3)//&& HomeDone4
                        {

                            MainData.RightCarryR1.SetPosition(0);
                            MainData.RightCarryR3.SetPosition(0);
                            g_B1Home = StationHomeStep.Step4;
                        }
                    }
                    break;
                case StationHomeStep.Step4:     // 气缸回原点 + 真空全部关闭
                    {
                        MainData.DCyl_右上下料松夹.CylMoveToM(false);    //右上下料松夹：回原点

                        Logic.SetOutPutOff(MainData.Output_右搬运R1吸真空);
                        Logic.SetOutPutOff(MainData.Output_右搬运R1破真空);
                        Logic.SetOutPutOff(MainData.Output_右搬运R3吸真空);
                        Logic.SetOutPutOff(MainData.Output_右搬运R3破真空);

                        g_B1Home = StationHomeStep.Step5;
                    }
                    break;
                case StationHomeStep.Step5:     // 气缸回原点 + 真空全部关闭
                    {
                        if (MainData.DCyl_右上下料松夹.CheckCylinderStsO())
                        {
                            g_B1Home = StationHomeStep.HomeDone;
                        }
                      
                    }
                    break;
            }

        }


    }
}
