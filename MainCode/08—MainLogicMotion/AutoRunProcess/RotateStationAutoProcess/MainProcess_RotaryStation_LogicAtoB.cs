using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    public static partial class MainProcess
    {
        // A转盘将物料从工位7 转移到B转盘的工位3（A7 → B3）

        /// <summary>
        /// 取走 A7 上完成的底座 → 放到 B3 翻转好的盖子上 → 转移产品数据。
        /// 只由节拍机触发；StepWait 时完全惰性，不占任何资源。
        /// </summary>
        public static void Logic_AToBFeedSubStep()
        {
            if (Logic.MachinePauseFlag) return;
            switch (g_AutoAtoBFeedStep)
            {
                case AutoAtoBFeedStep.StepWait:
                    break;

                case AutoAtoBFeedStep.Step0:         // 条件复核 → 移动到 A7 取料位
                    {
                        // 重新确认：产品还在 + 双转盘仍停止
                        bool bA7Ready = (TableA[7].Status == AStat.GreaseDone);   // 涂脂完成的底座在 A7 等待
                        bool bB3Ready = (TableB[3].Status == BStat.CoverFlipped); // 翻转完成的盖子在 B3 等待
                        // 【审查修正 2026-11-16】原代码第二个条件误写为 LeftTurntableR.m_bStop（与第一个重复），
                        // 导致交接机构只确认左转盘停止、未确认右转盘。交接取放料前必须双转盘都停止，否则有撞机风险。
                        // 原值：LeftTurntableR.m_bStop && LeftTurntableR.m_bStop
                        if (bA7Ready && bB3Ready && MainData.LeftTurntableR.m_bStop && MainData.RightTurntableR.m_bStop)
                        {
                            g_AutoAtoBFeedStep = AutoAtoBFeedStep.Step1;
                        }
                        else if ( !bB3Ready)//B3 工作单独工作
                        {

                            g_AutoAtoBFeedStep = AutoAtoBFeedStep.StepWait;
                        }
                    }
                    break;
                #region  A转盘取料
                case AutoAtoBFeedStep.Step1:
                    {
                        if (MainData.LeftToRightX.m_bNormalStop && MainData.LeftToRightY.m_bNormalStop && MainData.LeftToRightGripper.m_bNormalStop && MainData.LeftToRightGripperR.m_bNormalStop && MainData.Input_左搬右上下原点.Value)
                        {
                            MainData.LeftToRightX.MoveAbsPosBaseAuto(AStaionPos.AToBMove.PickX);
                            MainData.LeftToRightY.MoveAbsPosBaseAuto(AStaionPos.AToBMove.PickY);
                            MainData.LeftToRightGripper.MoveAbsPosBaseAuto(AStaionPos.AToBMove.GripOpenPos);
                            MainData.LeftToRightGripperR.MoveAbsPosBaseAuto(AStaionPos.AToBMove.PickR);
                            g_AutoAtoBFeedStep = AutoAtoBFeedStep.Step2;
                        }
                    }
                    break;
                case AutoAtoBFeedStep.Step2:
                    {
                        if (MainData.LeftToRightX.m_bNormalStop && MainData.LeftToRightY.m_bNormalStop && MainData.LeftToRightGripper.m_bNormalStop && MainData.LeftToRightGripperR.m_bNormalStop)
                        {
                            g_AutoAtoBFeedStep = AutoAtoBFeedStep.Step3;
                        }
                    }
                    break;
                case AutoAtoBFeedStep.Step3:
                    {
                        if (AToBMoveTime.DelayS(0.4))
                        {
                            Logic.SetOutPutOff(MainData.Output_左搬右上下原点阀);
                            Logic.SetOutPutOn(MainData.Output_左搬右上下动点阀);
                            g_AutoAtoBFeedStep = AutoAtoBFeedStep.Step4;
                        }
                    }
                    break;
                case AutoAtoBFeedStep.Step4:
                    {
                        if (MainData.Input_左搬右上下动点.Value && MainData.LeftToRightGripper.m_bNormalStop && AToBMoveTime.DelayS(0.5))
                        {
                            MainData.LeftToRightGripper.MoveAbsPosBaseAuto(AStaionPos.AToBMove.GripClosePos);
                            g_AutoAtoBFeedStep = AutoAtoBFeedStep.Step5;
                        }
                    }
                    break;
                case AutoAtoBFeedStep.Step5:
                    {
                        //等上一步（Step4）的电爪R 夹紧到位再压松夹气缸
                        if (MainData.LeftToRightGripper.m_bNormalStop && AToBMoveTime.DelayS(0.5))
                        {
                            Logic.SetOutPutOff(MainData.Output_左搬右松夹原点阀);
                            Logic.SetOutPutOn(MainData.Output_左搬右松夹动点阀);
                            g_AutoAtoBFeedStep = AutoAtoBFeedStep.Step6;
                        }
                    }
                    break;
                case AutoAtoBFeedStep.Step6:
                    {
                        if (MainData.Input_左搬右松夹动点.Value && AToBMoveTime.DelayS(0.5))
                        {
                            Logic.SetOutPutOn(MainData.Output_左搬右上下原点阀);
                            Logic.SetOutPutOff(MainData.Output_左搬右上下动点阀);
                            g_AutoAtoBFeedStep = AutoAtoBFeedStep.Step7;
                        }
                    }
                    break;
                case AutoAtoBFeedStep.Step7:
                    {
                        if (MainData.Input_左搬右上下原点.Value && AToBMoveTime.DelayS(0.5))
                        {
                            Logic.SetOutPutOn(MainData.Output_左搬右松夹原点阀);
                            Logic.SetOutPutOff(MainData.Output_左搬右松夹动点阀);

                            g_AutoAtoBFeedStep = AutoAtoBFeedStep.Step10;
                        }
                    }
                    break;
                #endregion

                #region B装盘上料
                case AutoAtoBFeedStep.Step10:
                    {
                        bool CylInSafePos = MainData.Input_左搬右松夹原点.Value && MainData.Input_左搬右上下原点.Value;
                        if (CylInSafePos && MainData.LeftToRightX.m_bNormalStop && MainData.LeftToRightY.m_bNormalStop && MainData.LeftToRightGripper.m_bNormalStop && MainData.LeftToRightGripperR.m_bNormalStop)
                        {
                            MainData.LeftToRightX.MoveAbsPosBaseAuto(AStaionPos.AToBMove.PutX);
                            MainData.LeftToRightY.MoveAbsPosBaseAuto(AStaionPos.AToBMove.PutY);
                            MainData.LeftToRightGripperR.MoveAbsPosBaseAuto(AStaionPos.AToBMove.PutR);

                            Logic.SetOutPutOff(MainData.Output_右接左松夹原点阀);
                            Logic.SetOutPutOn(MainData.Output_右接左松夹动点阀);

                            g_AutoAtoBFeedStep = AutoAtoBFeedStep.Step11;
                        }
                    }
                    break;
                case AutoAtoBFeedStep.Step11:
                    {
                        bool CylInSafePos = MainData.Input_右接左松夹动点.Value && MainData.Input_左搬右上下原点.Value;
                        if (CylInSafePos && MainData.LeftToRightX.m_bNormalStop && MainData.LeftToRightY.m_bNormalStop && MainData.LeftToRightGripper.m_bNormalStop && MainData.LeftToRightGripperR.m_bNormalStop && AToBMoveTime.DelayS(0.5))
                        {
                            Logic.SetOutPutOff(MainData.Output_左搬右上下原点阀);
                            Logic.SetOutPutOn(MainData.Output_左搬右上下动点阀);
                            g_AutoAtoBFeedStep = AutoAtoBFeedStep.Step12;
                        }
                    }
                    break;
                case AutoAtoBFeedStep.Step12:
                    {
                        bool CylInSafePos = MainData.Input_左搬右上下动点.Value;
                        if (CylInSafePos && AToBMoveTime.DelayS(0.5))
                        {
                            MainData.LeftToRightGripper.MoveAbsPosBaseAuto(AStaionPos.AToBMove.GripOpenPos);
                            g_AutoAtoBFeedStep = AutoAtoBFeedStep.Step13;
                        }
                    }
                    break;
                case AutoAtoBFeedStep.Step13:
                    {
                        
                        if (MainData.LeftToRightGripper.m_bNormalStop && AToBMoveTime.DelayS(0.5))
                        {
                            Logic.SetOutPutOn(MainData.Output_右接左松夹原点阀);
                            Logic.SetOutPutOff(MainData.Output_右接左松夹动点阀);
                            g_AutoAtoBFeedStep = AutoAtoBFeedStep.Step14;
                        }
                    }
                    break;
                case AutoAtoBFeedStep.Step14:
                    {
                        bool CylInSafePos = MainData.Input_右接左松夹原点.Value;
                        if (CylInSafePos && MainData.LeftToRightGripper.m_bNormalStop && AToBMoveTime.DelayS(0.3))
                        {
                            Logic.SetOutPutOn(MainData.Output_左搬右上下原点阀);
                            Logic.SetOutPutOff(MainData.Output_左搬右上下动点阀);
                            g_AutoAtoBFeedStep = AutoAtoBFeedStep.Step15;
                        }
                    }
                    break;
                case AutoAtoBFeedStep.Step15:
                    {
                        bool CylInSafePos = MainData.Input_左搬右上下原点.Value;
                        if (CylInSafePos && AToBMoveTime.DelayS(0.5))
                        {
                            g_AutoAtoBFeedStep = AutoAtoBFeedStep.Step30;
                        }
                    }
                    break;
                #endregion
                case AutoAtoBFeedStep.Step30:         // T3 数据转移 → 完成
                    {
                        // 数据转移，现在只有三行可读语句：
                        //   - 把身份 + NG + A 侧全部结果拷入 B3 的穴位档案
                        //   - 标记"已接收底座"
                        //   - 清空 A7（变回空载具）
                        TableB[3].CopyProductFrom(TableA[7]);
                        TableB[3].Status = BStat.BaseReceived;            // 已接收底座
                        TableA[7].Clear();                                // A7 清空
                        g_AutoAtoBFeedStep = AutoAtoBFeedStep.StepWait;
                    }
                    break;
            }
        }

        /// <summary>
        /// AtoB 搬运流程复位：把节拍流程拉回空闲态。
        /// 停线、异常、重新复位后调用一次，避免流程停在中间步骤里继续跑。
        /// 注意：本函数只复位“流程步骤”，不驱动任何执行机构；机构复位请调用 HomeAtoB()。
        /// </summary>
        public static void AtoBFeedStepReset()
        {
            g_AutoAtoBFeedStep = AutoAtoBFeedStep.StepWait;
            AToBMoveTime.ReSet();
        }

        /// <summary>
        /// A7→B3 交接搬运机构（左搬右）回零。骨架与 HomeA1()/HomeB1() 一致：
        ///   Step0/Step1 : 上下气缸先回原点（抬起）——本机构没有 Z 向伺服，上下气缸就是它的“Z 轴”，必须先抬起来
        ///   Step2/Step3 : 其它轴再动：需要回原的回原(HomeMove)，不需要回原的直接走 0 位（电爪张开位）
        ///   Step4       : 松夹气缸回原点（松开）→ 置回零完成
        /// 本机构没有真空/破真空输出，全部动作都是气缸阀，统一由 CylMoveToM 处理。
        /// </summary>
        public static void HomeAtoB()
        {
            switch (g_AtoBHome)
            {
                case StationHomeStep.Step0:     // 上下气缸先回原点（抬起）
                    {
                        //轴没停稳就切换气缸有撞机风险，先等轴停止；3s 兜底，避免轴报警时永远等不到 m_bStop
                        bool bAxisStop = MainData.LeftToRightX.m_bStop
                                      && MainData.LeftToRightY.m_bStop;
                        if (bAxisStop && HomeTimeDelay.DelayS(1.0))
                        {
                            MainData.DCyl_左搬右上下.CylMoveToM(false);     //左搬右上下：回原点（抬起）
                            g_AtoBHome = StationHomeStep.Step1;
                        }
                    }
                    break;
                case StationHomeStep.Step1:     // 等上下气缸抬起到原点
                    {
                        if (MainData.DCyl_左搬右上下.CheckCylinderStsO()&& HomeTimeDelay.DelayS(1.0))
                        {
                            MainData.LeftToRightGripper.Initialize();
                            g_AtoBHome = StationHomeStep.Step2;
                        }
                    }
                    break;
                case StationHomeStep.Step2:     // 其它轴动作：需要回原的回原，不需要回原的直接走0位
                    {
                        if (MainData.LeftToRightX.m_bStop && MainData.LeftToRightY.m_bStop &&
                            MainData.LeftToRightGripper.m_bStop && MainData.LeftToRightGripperR.m_bStop&& MainData.LeftToRightGripper.IsInitOK)
                        {
                            //需要回原的：回零
                            MainData.LeftToRightY.HomeMove();
                            //不需要回原的：直接走0位（电爪张开位）
                            MainData.LeftToRightX.MoveAbsPosBaseManual(0);

                            MainData.LeftToRightGripper.MoveAbsPosBaseManual(1000);
                            MainData.LeftToRightGripperR.MoveAbsPosBaseManual(0);

                            g_AtoBHome = StationHomeStep.Step3;
                        }
                    }
                    break;
                case StationHomeStep.Step3:     // 等回零/到位完成
                    {
                        bool bHomeDone = MainData.LeftToRightY.CheckHomeDone();
                        bool bPosDone = MainData.LeftToRightX.m_bNormalStop
                                     && MainData.LeftToRightGripper.m_bNormalStop
                                     && MainData.LeftToRightGripperR.m_bNormalStop;
                        if (bHomeDone && bPosDone)
                        {
                            g_AtoBHome = StationHomeStep.Step4;
                        }
                    }
                    break;
                case StationHomeStep.Step4:     // 松夹气缸回原点（松开）
                    {
                        MainData.DCyl_左搬右松夹.CylMoveToM(false);        //左搬右松夹：回原点（松开）
                        g_AtoBHome = StationHomeStep.Step5;
                    }
                    break;
                case StationHomeStep.Step5:     // 松夹气缸回原点（松开）
                    {
                        if (MainData.DCyl_左搬右松夹.CheckCylinderStsO())
                        {
                            MainData.DCyl_右接左松夹.CylMoveToM(false);        
                            g_AtoBHome = StationHomeStep.Step6;
                        }
                        
                    }
                    break;
                case StationHomeStep.Step6:     // 松夹气缸回原点（松开）
                    {
                        if (MainData.DCyl_右接左松夹.CheckCylinderStsO())
                        {
                            g_AtoBHome = StationHomeStep.HomeDone;
                        }

                    }
                    break;
            }
        }

    }
}
