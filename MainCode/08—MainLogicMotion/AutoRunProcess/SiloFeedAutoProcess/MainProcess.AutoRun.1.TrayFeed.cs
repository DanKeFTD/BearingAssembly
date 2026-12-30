using MotionCardDll.YK;
using MyControl;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    public static partial class MainProcess
    {
        //该类种有三个自动流程： 四个料仓上料主流程,  4个检层子流程,4个下料子流程，4个上料子流程

        /// <summary>
        /// 料仓供料主流程，检层，把料盘运输到上下平台
        /// </summary>
        /// <param name="SiloIndex"></param>
        /// <param name="TrayPara"></param>
        public static void Logic_SiloFeed(int SiloIndex,ref SiloFeed TrayPara)
        {
            if (Logic.MachinePauseFlag) return;
            switch (g_AutoSiloFeed[SiloIndex])
            {
                case AutoStep_SiloFeed.Step0:
                    {
                        //===== 2026-12-29 新增：清料冻结仓不再检层/拉新盘，直接跳去"分配任务"只做还盘 =====
                        //  （左仓 0/1 清料一开始就冻结；右仓 2/3 到退盘阶段才冻结，见 IsSiloFrozenByClear）
                        if (IsSiloFrozenByClear(SiloIndex))
                        {
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.WaitTaskStep2;
                            break;
                        }

                        bool SiloLeftFeedSignal =  (SiloIndex == 0 || SiloIndex == 1) && Memory.LeftSiloFeedSignal;
                        bool SiloRightFeedSignal = (SiloIndex == 2 || SiloIndex == 3) && Memory.RightSiloFeedSignal;

                        if (SiloLeftFeedSignal|| SiloRightFeedSignal)
                        {
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step1;
                        }
                    }
                    break;
                case AutoStep_SiloFeed.Step1:
                    {
                        //===== 2026-12-29 新增：清料冻结仓跳过检层判断，直接去"分配任务"（只还盘）=====
                        //  上/下盘子流程做完后是从这里回来的(Step22/32/42/52→Step1)，不拦住的话会被拉去 Step10 检层，
                        //  空料仓还会报"无可用料盘"低级报警导致清料中途暂停。
                        if (IsSiloFrozenByClear(SiloIndex))
                        {
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.WaitTaskStep2;
                            break;
                        }

                        // 检层是否完成判断
                        if (Memory.SiloArryCheckDone[SiloIndex])//TrayPara.WorkPro.bSiloLyserCheckDone
                        {
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.WaitTaskStep2;                   //检层完成
                        }
                        else
                        {
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step10;
                        }
                    }
                    break;
                #region 0、分配任务

                case AutoStep_SiloFeed.WaitTaskStep2:
                    {

                        //===== 2026-12-29 新增：清料冻结仓只还盘、不拉新盘 =====
                        //  上盘/下盘已"工作完成"(WorkDone=true) → 走 Step40/50 收盘还料；
                        //  其余情况原地等待，不再走 Step20/30 去料仓拉新盘（等清料状态机把平台上的盘置工作完成）。
                        if (IsSiloFrozenByClear(SiloIndex))
                        {
                            if (Memory.UpPlateHaveMat[SiloIndex] && Memory.UpPlateHaveWorkDone[SiloIndex])        //上盘下料
                            {
                                g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step40;
                            }
                            else if (Memory.DownPlateHaveMat[SiloIndex] && Memory.DownPlateHaveWorkDone[SiloIndex])  //下盘下料
                            {
                                g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step50;
                            }
                            break;
                        }

                        if (!Memory.UpPlateHaveMat[SiloIndex] && !Memory.UpPlateHaveWorkDone[SiloIndex])           //上盘取料
                        {
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step20;
                        }
                        else if (!Memory.DownPlateHaveMat[SiloIndex] && !Memory.DownPlateHaveWorkDone[SiloIndex])  //下盘取料
                        {
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step30;
                        }
                        else if (Memory.UpPlateHaveMat[SiloIndex] && Memory.UpPlateHaveWorkDone[SiloIndex])        //上盘下料
                        {
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step40;
                        }
                        else if (Memory.DownPlateHaveMat[SiloIndex] && Memory.DownPlateHaveWorkDone[SiloIndex])    //下盘下料
                        {
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step50;
                        }
                    }
                    break;

                #endregion

                #region 1、 料仓检层
                case AutoStep_SiloFeed.Step10:
                    {
                        if (true)
                        {
                            g_SiloAutoCheck[SiloIndex] = AutoStep_CheckLyer.Step1;           //A检测流程
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step11;
                        }
                    }
                    break;
                case AutoStep_SiloFeed.Step11:
                    {
                        Logic_SiloCheck(SiloIndex, ref TrayPara);
                        if (g_SiloAutoCheck[SiloIndex] == AutoStep_CheckLyer.Done)
                        {
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step1;
                        }
                        else if (g_SiloAutoCheck[SiloIndex] == AutoStep_CheckLyer.StepChekNGStep)
                        {
                            //===== 2026-12-29 修改：清料中料仓已无料盘属正常情况，不报警、不清"上料请求信号"（旧代码保留在下面注释里）=====
                            //  旧代码在清料时一旦检层遇到空仓就会报低级报警(level 1) → 整机暂停，还要把 Left/RightSiloFeedSignal 清掉，
                            //  导致清料被卡住、下次启动还得重新按上料按钮。清料冻结仓直接转去"分配任务"等还盘即可。
                            //【修改前原文】
                            //AlarmManager.AddAlarm($"料仓[{SiloIndex}]无可用料盘", level: 1, "上料模块");
                            //if (SiloIndex == 0 || SiloIndex == 1) Memory.LeftSiloFeedSignal = false;
                            //if (SiloIndex == 2|| SiloIndex == 3) Memory.RightSiloFeedSignal = false;
                            //g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step0;
                            if (IsSiloFrozenByClear(SiloIndex))
                            {
                                g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.WaitTaskStep2;
                            }
                            else
                            {
                                AlarmManager.AddAlarm($"料仓[{SiloIndex}]无可用料盘", level: 1, "上料模块");
                                if (SiloIndex == 0 || SiloIndex == 1) Memory.LeftSiloFeedSignal = false;
                                if (SiloIndex == 2 || SiloIndex == 3) Memory.RightSiloFeedSignal = false;
                                g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step0;
                            }
                        }
                    }
                    break;
                #endregion

                #region 2、上层上料流程
                case AutoStep_SiloFeed.Step20:
                    {
                        if (true)
                        {
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step21;
                        }
                    }
                    break;
                case AutoStep_SiloFeed.Step21:
                    {
                        if (true)
                        {
                            g_TrayLoad[SiloIndex] = AutoStep_TrayFeed.Step0;
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step22;
                        }
                    }
                    break;
                case AutoStep_SiloFeed.Step22:
                    {
                        Logic_TrayLoad(SiloIndex, IsUp: true, TrayPara);
                        if (g_TrayLoad[SiloIndex] == AutoStep_TrayFeed.Done)
                        {
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step1;
                        }
                        else if (g_TrayLoad[SiloIndex] == AutoStep_TrayFeed.StepAllFull)
                        {
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step70;
                        }
                    }
                    break;
                #endregion

                #region 3、下层上料流程
                case AutoStep_SiloFeed.Step30:
                    {
                        if (true)
                        {
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step31;
                        }
                    }
                    break;
                case AutoStep_SiloFeed.Step31:
                    {
                        if (true)
                        {
                            g_TrayLoad[SiloIndex] = AutoStep_TrayFeed.Step0;
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step32;
                        }
                    }
                    break;
                case AutoStep_SiloFeed.Step32:
                    {
                        Logic_TrayLoad(SiloIndex, IsUp: false, TrayPara);
                        if (g_TrayLoad[SiloIndex] == AutoStep_TrayFeed.Done)
                        {
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step1;
                        }
                        else if (g_TrayLoad[SiloIndex] == AutoStep_TrayFeed.StepAllFull)
                        {
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step70;
                        }
                    }
                    break;
                #endregion

                #region 4、上层下料流程
                case AutoStep_SiloFeed.Step40:
                    {
                        if (true)
                        {
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step41;
                        }
                    }
                    break;
                case AutoStep_SiloFeed.Step41:
                    {
                        if (true)
                        {
                            g_TrayUnLoad[SiloIndex] = AutoStep_TrayFeed.Step0;
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step42;
                        }
                    }
                    break;
                case AutoStep_SiloFeed.Step42:
                    {
                        Logic_TrayUnLoad(SiloIndex, IsUp:true, TrayPara);
                        if (g_TrayUnLoad[SiloIndex] == AutoStep_TrayFeed.Done)
                        {
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step1;
                        }
                    }
                    break;
                #endregion

                #region 4、下层下料流程
                case AutoStep_SiloFeed.Step50:
                    {
                        if (true)
                        {
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step51;
                        }
                    }
                    break;
                case AutoStep_SiloFeed.Step51:
                    {
                        if (true)
                        {
                            g_TrayUnLoad[SiloIndex] = AutoStep_TrayFeed.Step0;
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step52;
                        }
                    }
                    break;
                case AutoStep_SiloFeed.Step52:
                    {
                        Logic_TrayUnLoad(SiloIndex, IsUp: false, TrayPara);
                        if (g_TrayUnLoad[SiloIndex] == AutoStep_TrayFeed.Done)
                        {
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step1;
                        }
                    }
                    break;
                    #endregion
                #region 满仓处理
                case AutoStep_SiloFeed.Step70:
                    {
                        if (MainData.SiloZArry[SiloIndex].m_bNormalStop)
                        {
                            MainData.SiloZArry[SiloIndex].MoveAbsPosBaseManual(0);

                            Memory.SiloArryCheckDone[SiloIndex] = false;
                            if ((SiloIndex == 0 || SiloIndex == 1))
                            {
                                Memory.LeftSiloFeedSignal = false;
                            }

                            if ((SiloIndex == 2 || SiloIndex == 3))
                            {
                                Memory.RightSiloFeedSignal = false;
                            }
                           
                            AlarmManager.AddAlarm($"料仓【{SiloIndex}】满料请求换料", level: 2);
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step71;
                        }
                    }
                    break;
                case AutoStep_SiloFeed.Step71:
                    {
                        if (MainData.SiloZArry[SiloIndex].m_bNormalStop)
                        {
                            g_AutoSiloFeed[SiloIndex] = AutoStep_SiloFeed.Step0;
                        }
                    }
                    break;
                    #endregion
            }






        }

        /// <summary>
        /// 检层自动子流程
        /// </summary>
        /// <param name="SiloIndex"></param>
        public static void Logic_SiloCheck(int SiloIndex,ref SiloFeed SiloPara)  //0，1，2，3(从左到右面)
        {
            if (Logic.MachinePauseFlag) return;
            switch (g_SiloAutoCheck[SiloIndex])
            {
                case AutoStep_CheckLyer.Step1:
                    {
                        if (Memory.SiloArryCheckDone[SiloIndex])
                        {
                            g_SiloAutoCheck[SiloIndex] = AutoStep_CheckLyer.Done;
                            return;
                        }
                        else
                        {
                            //1、检测该料仓检知
                            Global.CheckNum[SiloIndex] = 0;
                            g_SiloAutoCheck[SiloIndex] = AutoStep_CheckLyer.Step10;
                        }
                    }
                    break;
                case AutoStep_CheckLyer.Step2:
                    {
                
                    }
                    break;
                case AutoStep_CheckLyer.Step3:
                    {

                    }
                    break;
                case AutoStep_CheckLyer.Step10:
                    {

                        bool IsHaveSilo1 = !MainData.Input_料仓有无检测1[SiloIndex].Value || Para_System.bSimulaiton;   
                        bool IsHaveSilo2 = !MainData.Input_料仓有无检测2[SiloIndex].Value || Para_System.bSimulaiton;
                        if (IsHaveSilo1 && IsHaveSilo2)
                        {
                      
                            g_SiloAutoCheck[SiloIndex] = AutoStep_CheckLyer.Step13;
                        }
                        else
                        {
                            //1、无料仓提示，同时启动上料按钮灯
                            AlarmManager.AddAlarm($"料仓【{SiloIndex}】感应有无报警{MainData.Input_料仓有无检测1[SiloIndex].Value}{MainData.Input_料仓有无检测2[SiloIndex].Value}", level: 1);
                            g_SiloAutoCheck[SiloIndex] = AutoStep_CheckLyer.Step11;
                        }

                    }
                    break;
                case AutoStep_CheckLyer.Step11:
                    {
                        if (true)
                        {
                            //if (config.Input_FeedConfirm.Value) //判断是否按下确认键
                            //{
                            //    Logic.SetOutPutOff(config.Output_ButtonLight); //料仓按钮灯灭
                            //    g_左料仓检层[nAB料仓] = AutoStep_检层.Step12;
                            //}
                        }
                    }
                    break;
                case AutoStep_CheckLyer.Step12:
                    {
                        //if (!config.Input_FeedConfirm.Value) //判断是否按下确认键，回到流程
                        //{

                        //    g_左料仓检层[nAB料仓] = AutoStep_检层.Step10;
                        //}
                    }
                    break;
                case AutoStep_CheckLyer.Step13:  //防撞检测
                    {
                        if (Global.CheckNum[SiloIndex] < SiloPara.MovePar.SiloNum)
                        {
                            g_SiloAutoCheck[SiloIndex] = AutoStep_CheckLyer.Step14;
                        }
                        else
                        {
                            g_SiloAutoCheck[SiloIndex] = AutoStep_CheckLyer.Step18;
                        }
                    }
                    break;
                case AutoStep_CheckLyer.Step14:
                    {
                        if (MainData.SiloZArry[SiloIndex].m_bNormalStop)
                        {
                            double targetZ = SiloPara.MovePar.SiloCheckFirstZ - Global.CheckNum[SiloIndex] * SiloPara.MovePar.SiloDis;
                            MainData.SiloZArry[SiloIndex].MoveAbsPosBaseAuto(targetZ);
                            g_SiloAutoCheck[SiloIndex] = AutoStep_CheckLyer.Step15;
                        }
                    }
                    break;
                case AutoStep_CheckLyer.Step15:
                    {
                        if (MainData.SiloZArry[SiloIndex].m_bNormalStop && SileTimeArry[SiloIndex].DelayMs(1500))
                        {
                            bool LayerHaveMat = (MainData.Input_料仓检层[SiloIndex].Value || Para_System.bSimulaiton);

                            SiloPara.WorkPro.EachLyerStatue[Global.CheckNum[SiloIndex]] = LayerHaveMat
                                    ? (int)SiloStatueUseControl.SiloStatus.HaveTray
                                    : (int)SiloStatueUseControl.SiloStatus.NoTray;

                            Global.CheckNum[SiloIndex]++;
                            g_SiloAutoCheck[SiloIndex] = AutoStep_CheckLyer.Step10;

                        }
                    }
                    break;
                case AutoStep_CheckLyer.Step18:
                    {
                        if (true)
                        {
                            Global.CheckNum[SiloIndex] = 0;
                            bool isNoMaterial = true;
                            //遍历【当前选中料仓】的每层状态
                            foreach (var status in SiloPara.WorkPro.EachLyerStatue)
                            {
                                if (status == (int)SiloStatueUseControl.SiloStatus.HaveTray)
                                {
                                    isNoMaterial = false;
                                    break;
                                }
                            }

                            if (isNoMaterial)
                            {
                                Memory.SiloArryCheckDone[SiloIndex] = false;
                             
                                g_SiloAutoCheck[SiloIndex] = AutoStep_CheckLyer.StepChekNGStep;
                            }
                            else
                            {
                                Memory.SiloArryCheckDone[SiloIndex] = true;
                                g_SiloAutoCheck[SiloIndex] = AutoStep_CheckLyer.Step19;
                            }
                        }
                    }
                    break;
                case AutoStep_CheckLyer.Step19:
                    {
                        g_SiloAutoCheck[SiloIndex] = AutoStep_CheckLyer.Done;
                    }
                    break;
            }



        }

        /// <summary>
        /// 料仓上料子流程
        /// </summary>
        /// <param name="SiloIndex"></param>
        /// <param name="IsUp"></param>
        /// <param name="SiloPara"></param>
        public static void Logic_TrayLoad(int SiloIndex,bool IsUp, SiloFeed SiloPara)
        {
            if (Logic.MachinePauseFlag) return;
            YKAxis SiloZ = MainData.SiloZArry[SiloIndex];
            YKAxis FeedY = IsUp? MainData.FeedUpYArry[SiloIndex] : MainData.FeedDownYArry[SiloIndex];
            switch (g_TrayLoad[SiloIndex])
            {
                case AutoStep_TrayFeed.Step0:
                    {
                        bool IsHaveSilo1 = !MainData.Input_料仓有无检测1[SiloIndex].Value || Para_System.bSimulaiton;
                        bool IsHaveSilo2 = !MainData.Input_料仓有无检测2[SiloIndex].Value || Para_System.bSimulaiton;
                        if (IsHaveSilo1 && IsHaveSilo2)
                        {
                            g_TrayLoad[SiloIndex] = AutoStep_TrayFeed.Step1;
                        }
                        else
                        {
                            //1、无料仓提示，同时启动上料按钮灯
                            AlarmManager.AddAlarm($"料仓【{SiloIndex}】感应有无报警{MainData.Input_料仓有无检测1[SiloIndex].Value}{MainData.Input_料仓有无检测2[SiloIndex].Value}", level: 1);
                            g_TrayLoad[SiloIndex] = AutoStep_TrayFeed.Step1;
                        }
                    }
                    break;
                case AutoStep_TrayFeed.Step1:
                    {
                        if (!SiloPara.CheckNeedLoadTrayNum())  
                        {
                            AlarmManager.AddAlarm($"料仓【{SiloIndex}】没有可以拉的料盘失败", level: 1);
                            g_TrayLoad[SiloIndex] = AutoStep_TrayFeed.StepAllFull;
                            return;
                        }
                        g_TrayLoad[SiloIndex] = AutoStep_TrayFeed.Step2;
                    }
                    break;
                case AutoStep_TrayFeed.Step2:
                    {
                        if (SiloZ.m_bNormalStop&&true)//检测Y轴是否在安全位置
                        {
                            double BaseFirstZ = IsUp ? SiloPara.MovePar.SiloUpFirstZ : SiloPara.MovePar.SiloDownFirstZ;
                            double TargetMovePos = BaseFirstZ - SiloPara.WorkPro.WorkingSiloNum * SiloPara.MovePar.SiloDis;

                            SiloZ.MoveAbsPosBaseAuto(TargetMovePos);
                            g_TrayLoad[SiloIndex] = AutoStep_TrayFeed.Step3;
                        }
                    }
                    break;
                case AutoStep_TrayFeed.Step3:
                    {
                        if (SiloZ.m_bNormalStop&&FeedY.m_bNormalStop&& (DownCanMove(SiloIndex)||IsUp))
                        {
                            double TargetPickY = IsUp ? SiloPara.MovePar.TrayPickUpY : SiloPara.MovePar.TrayPickDownY;
                            FeedY.MoveAbsPosBaseAuto(TargetPickY);
                            g_TrayLoad[SiloIndex] = AutoStep_TrayFeed.Step4;
                        }
                    }
                    break;
                case AutoStep_TrayFeed.Step4:
                    {
                        if (SiloZ.m_bNormalStop && FeedY.m_bNormalStop&& FeedTimeArry[SiloIndex].DelayS(0.5))
                        {
                            double BaseFirstZ = IsUp ? SiloPara.MovePar.SiloUpFirstZ : SiloPara.MovePar.SiloDownFirstZ;
                            double TargetMovePos = BaseFirstZ - SiloPara.WorkPro.WorkingSiloNum * SiloPara.MovePar.SiloDis-SiloPara.MovePar.SiloFeedOffsetZ;
                            SiloZ.MoveAbsPosBaseAuto(TargetMovePos);
                            g_TrayLoad[SiloIndex] = AutoStep_TrayFeed.Step5;
                        }

                    }
                    break;
                case AutoStep_TrayFeed.Step5:
                    {
                        if (SiloZ.m_bNormalStop && FeedY.m_bNormalStop&& FeedTimeArry[SiloIndex].DelayS(0.5))
                        {
                            double TargetWaitY = IsUp ? SiloPara.MovePar.TrayPickWaitUpY : SiloPara.MovePar.TrayPickWaitDownY;
                            FeedY.MoveAbsPosBaseAuto(TargetWaitY);
                            g_TrayLoad[SiloIndex] = AutoStep_TrayFeed.Step6;
                        }
                    }
                    break;
                case AutoStep_TrayFeed.Step6:
                    {
                        if (SiloZ.m_bNormalStop && FeedY.m_bNormalStop)
                        {
                            SiloPara.WorkPro.EachLyerStatue[SiloPara.WorkPro.WorkingSiloNum] = (int)SiloStatueUseControl.SiloStatus.NoTray;
                            if (IsUp)
                            {
                                Memory.UpPlateHaveMat[SiloIndex] = true;
                                Memory.UpPlateHaveWorkDone[SiloIndex] = false;

                            }
                            else
                            {
                                Memory.DownPlateHaveMat[SiloIndex] = true;
                                Memory.DownPlateHaveWorkDone[SiloIndex] = false;

                            }
                            g_TrayLoad[SiloIndex] = AutoStep_TrayFeed.Done;
                        }

                    }
                    break;
            }







            }

        /// <summary>
        /// 料仓下料子流程
        /// </summary>
        /// <param name="SiloIndex"></param>
        /// <param name="IsUp"></param>
        /// <param name="SiloPara"></param>
        public static void Logic_TrayUnLoad(int SiloIndex, bool IsUp, SiloFeed SiloPara)
        {
            if (Logic.MachinePauseFlag) return;
            YKAxis SiloZ = MainData.SiloZArry[SiloIndex];
            YKAxis FeedY = IsUp ? MainData.FeedUpYArry[SiloIndex] : MainData.FeedDownYArry[SiloIndex];
            switch (g_TrayUnLoad[SiloIndex])
            {
                case AutoStep_TrayFeed.Step0:
                    {
                        bool IsHaveSilo1 = !MainData.Input_料仓有无检测1[SiloIndex].Value || Para_System.bSimulaiton;
                        bool IsHaveSilo2 = !MainData.Input_料仓有无检测2[SiloIndex].Value || Para_System.bSimulaiton;
                        if (IsHaveSilo1 && IsHaveSilo2)
                        {
                            g_TrayUnLoad[SiloIndex] = AutoStep_TrayFeed.Step1;
                        }
                        else
                        {
                            //1、无料仓提示，同时启动上料按钮灯
                            AlarmManager.AddAlarm($"料仓【{SiloIndex}】感应有无报警{MainData.Input_料仓有无检测1[SiloIndex].Value}{MainData.Input_料仓有无检测2[SiloIndex].Value}", level: 1);
                            g_TrayUnLoad[SiloIndex] = AutoStep_TrayFeed.Step1;
                        }
                    }
                    break;
                case AutoStep_TrayFeed.Step1:
                    {
                        if (!SiloPara.CheckNeedBackTrayNum())
                        {
                            AlarmManager.AddAlarm($"料仓【{SiloIndex}】没有找到可以还盘的位置", level: 1);
                            return;
                        }
                        g_TrayUnLoad[SiloIndex] = AutoStep_TrayFeed.Step2;
                    }
                    break;
                case AutoStep_TrayFeed.Step2:
                    {
                        if (SiloZ.m_bNormalStop && true)//检测Y轴是否在安全位置
                        {
                            double BaseFirstZ =  SiloPara.MovePar.SiloCheckFirstZ;
                            double TargetMovePos = BaseFirstZ - SiloPara.WorkPro.WorkingSiloNum * SiloPara.MovePar.SiloDis;
                            SiloZ.MoveAbsPosBaseAuto(TargetMovePos);
                            g_TrayUnLoad[SiloIndex] = AutoStep_TrayFeed.Step3;
                        }
                    }
                    break;
                case AutoStep_TrayFeed.Step3:
                    {
                        if (SiloZ.m_bNormalStop && UnFeedTimeArry[SiloIndex].DelayS(0.5))//检测Y轴是否在安全位置
                        {
                            bool LayerHaveMat =!MainData.Input_料仓检层[SiloIndex].Value; //无信号代表该层有料
                            if (LayerHaveMat)
                            {
                                //***************有料报警*************************************
                            }
                            else
                            {
                                g_TrayUnLoad[SiloIndex] = AutoStep_TrayFeed.Step4;
                            }
            
                        }
                    }
                    break;
                case AutoStep_TrayFeed.Step4:
                    {
                        if (SiloZ.m_bNormalStop && FeedY.m_bNormalStop)
                        {
                            double BaseFirstZ = IsUp ? SiloPara.MovePar.SiloUpFirstZ : SiloPara.MovePar.SiloDownFirstZ;
                            double TargetMovePos = BaseFirstZ - SiloPara.WorkPro.WorkingSiloNum * SiloPara.MovePar.SiloDis - SiloPara.MovePar.SiloFeedOffsetZ;
                            SiloZ.MoveAbsPosBaseAuto(TargetMovePos);
                            g_TrayUnLoad[SiloIndex] = AutoStep_TrayFeed.Step5;
                        }
                    }
                    break;
                case AutoStep_TrayFeed.Step5:
                    {
                        if (SiloZ.m_bNormalStop && FeedY.m_bNormalStop&& DownCanMove(SiloIndex))
                        {
                            double TargetPickY = IsUp ? SiloPara.MovePar.TrayPickUpY : SiloPara.MovePar.TrayPickDownY;
                            FeedY.MoveAbsPosBaseAuto(TargetPickY);
                            g_TrayUnLoad[SiloIndex] = AutoStep_TrayFeed.Step6;
                        }
                    }
                    break;
                case AutoStep_TrayFeed.Step6:
                    {
                        if (SiloZ.m_bNormalStop && FeedY.m_bNormalStop && UnFeedTimeArry[SiloIndex].DelayS(0.5))
                        {
                            double BaseFirstZ = IsUp ? SiloPara.MovePar.SiloUpFirstZ : SiloPara.MovePar.SiloDownFirstZ;
                            double TargetMovePos = BaseFirstZ - SiloPara.WorkPro.WorkingSiloNum * SiloPara.MovePar.SiloDis;
                            SiloZ.MoveAbsPosBaseAuto(TargetMovePos);
                            g_TrayUnLoad[SiloIndex] = AutoStep_TrayFeed.Step7;
                        }
                    }
                    break;
                case AutoStep_TrayFeed.Step7:
                    {
                        if (SiloZ.m_bNormalStop && FeedY.m_bNormalStop && UnFeedTimeArry[SiloIndex].DelayS(0.5))
                        {
                            double TargetWaitY = IsUp ? SiloPara.MovePar.TrayPickWaitUpY : SiloPara.MovePar.TrayPickWaitDownY;
                            FeedY.MoveAbsPosBaseAuto(TargetWaitY);
                            g_TrayUnLoad[SiloIndex] = AutoStep_TrayFeed.Step8;
                        }
                    }
                    break;
                case AutoStep_TrayFeed.Step8:
                    {
                        if (SiloZ.m_bNormalStop && FeedY.m_bNormalStop)
                        {
                            SiloPara.WorkPro.EachLyerStatue[SiloPara.WorkPro.WorkingSiloNum] = (int)SiloStatueUseControl.SiloStatus.WorkDone;
                            if (IsUp)
                            {
                                Memory.UpPlateHaveMat[SiloIndex] = false;
                                Memory.UpPlateHaveWorkDone[SiloIndex] = false;

                            }
                            else
                            {
                                Memory.DownPlateHaveMat[SiloIndex] = false;
                                Memory.DownPlateHaveWorkDone[SiloIndex] = false;
                            }
                            g_TrayUnLoad[SiloIndex] = AutoStep_TrayFeed.Done;
                        }

                    }
                    break;
            }







        }





















    }
}
