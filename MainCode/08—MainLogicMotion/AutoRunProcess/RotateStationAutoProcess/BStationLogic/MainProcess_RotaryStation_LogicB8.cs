using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    public static partial class MainProcess
    {

        /// <summary>B8 最终翻转（状态 → 8 = 成品，下一站 B1 下料）。</summary>
        public static void Logic_AutoB8Flip()
        {
            if (Logic.MachinePauseFlag) return;
            StationCost.Tick("B8翻转", g_AutoB8FlipStep);          // 工位耗时统计(每拍一行)
            switch (g_AutoB8FlipStep)
            {
                case AutoStationStep.StepWait:
                    break;
                case AutoStationStep.Step0:
                    {
                        // 不做 NG 跳站：NG 品也要翻转 —— B1 按 NG 标志分拣，不按朝向。
                        if (TableB[8].Status > PocketEmpty && TableB[8].Status < BStat.FlipDone)
                            g_AutoB8FlipStep = AutoStationStep.Step1;
                        else
                            g_AutoB8FlipStep = AutoStationStep.StepWait;
                    }
                    break;
                case AutoStationStep.Step1:
                    {
                        if (MainData.RightSemiFlipZ.m_bNormalStop)
                        {
                            MainData.RightSemiFlipZ.MoveAbsPosBaseAuto(BStaionPos.B8Filp.WaitZ);
                            g_AutoB8FlipStep = AutoStationStep.Step2;
                        }
                    }
                    break;
                case AutoStationStep.Step2:
                    {
                        if (MainData.RightSemiFlipZ.m_bNormalStop && MainData.RightSemiFlipX.m_bNormalStop && MainData.RightSemiFlipY.m_bNormalStop && MainData.RightSemiFlipGripper.m_bNormalStop && MainData.RightSemiFlipGripperR.m_bNormalStop)
                        {
                            MainData.RightSemiFlipX.MoveAbsPosBaseAuto(BStaionPos.B8Filp.PickX);
                            MainData.RightSemiFlipY.MoveAbsPosBaseAuto(BStaionPos.B8Filp.PickY);
                            MainData.RightSemiFlipGripper.MoveAbsPosBaseAuto(BStaionPos.B8Filp.GripOpenPos);
                            MainData.RightSemiFlipGripperR.MoveAbsPosBaseAuto(BStaionPos.B8Filp.GripPickR);

                            Logic.SetOutPutOff(MainData.Output_右半成品翻转松夹原点阀);
                            Logic.SetOutPutOn(MainData.Output_右半成品翻转松夹动点阀);

                            g_AutoB8FlipStep = AutoStationStep.Step3;
                        }
                    }
                    break;
                case AutoStationStep.Step3:
                    {
                        if (MainData.RightSemiFlipX.m_bNormalStop && MainData.RightSemiFlipY.m_bNormalStop && MainData.RightSemiFlipGripper.m_bNormalStop && MainData.RightSemiFlipGripperR.m_bNormalStop)
                        {
                            g_AutoB8FlipStep = AutoStationStep.Step4;
                        }
                    }
                    break;
                case AutoStationStep.Step4:
                    {
                        bool CylOpen = MainData.Input_右半成品翻转松夹动点.Value;
                        if (CylOpen && B8FillpTimer.DelayS(0.5) && MainData.RightSemiFlipZ.m_bNormalStop)
                        {
                            MainData.RightSemiFlipZ.MoveAbsPosBaseAuto(BStaionPos.B8Filp.PickZ);
                            g_AutoB8FlipStep = AutoStationStep.Step5;
                        }
                    }
                    break;
                case AutoStationStep.Step5:
                    {
                        if (MainData.RightSemiFlipZ.m_bNormalStop && MainData.RightSemiFlipGripper.m_bNormalStop && B8FillpTimer.DelayS(0.5))
                        {
                            MainData.RightSemiFlipGripper.MoveAbsPosBaseAuto(BStaionPos.B8Filp.GripClosePos);
                            g_AutoB8FlipStep = AutoStationStep.Step6;
                        }
                    }
                    break;
                case AutoStationStep.Step6:
                    {
                        if (MainData.RightSemiFlipZ.m_bNormalStop && MainData.RightSemiFlipGripper.m_bNormalStop && B8FillpTimer.DelayS(0.5))
                        {
                            MainData.RightSemiFlipZ.MoveAbsPosBaseAuto(BStaionPos.B8Filp.WaitZ);
                            g_AutoB8FlipStep = AutoStationStep.Step7;
                        }
                    }
                    break;
                case AutoStationStep.Step7:
                    {
                        if (MainData.RightSemiFlipZ.m_bNormalStop && MainData.RightSemiFlipY.m_bNormalStop&& MainData.RightSemiFlipGripperR.m_bNormalStop && B8FillpTimer.DelayS(0.5))
                        {
                            MainData.RightSemiFlipGripperR.MoveAbsPosBaseAuto(BStaionPos.B8Filp.GripPutR);
                            MainData.RightSemiFlipY.MoveAbsPosBaseAuto(BStaionPos.B8Filp.PutY);
                            g_AutoB8FlipStep = AutoStationStep.Step8;
                        }
                    }
                    break;
                case AutoStationStep.Step8:
                    {
                        if (MainData.RightSemiFlipZ.m_bNormalStop && MainData.RightSemiFlipY.m_bNormalStop && MainData.RightSemiFlipGripperR.m_bNormalStop && B8FillpTimer.DelayS(0.5))
                        {
                            MainData.RightSemiFlipZ.MoveAbsPosBaseAuto(BStaionPos.B8Filp.PutZ);
                            g_AutoB8FlipStep = AutoStationStep.Step9;

                        }
                    }
                    break;
                case AutoStationStep.Step9:
                    {
                        if (MainData.RightSemiFlipZ.m_bNormalStop && MainData.RightSemiFlipGripper.m_bNormalStop && B8FillpTimer.DelayS(0.5))
                        {
                            MainData.RightSemiFlipGripper.MoveAbsPosBaseAuto(BStaionPos.B8Filp.GripOpenPos);
                            g_AutoB8FlipStep = AutoStationStep.Step10;

                        }
                    }
                    break;
                case AutoStationStep.Step10:
                    {
                        if (MainData.RightSemiFlipZ.m_bNormalStop && MainData.RightSemiFlipGripper.m_bNormalStop && B8FillpTimer.DelayS(0.5))
                        {
                            MainData.RightSemiFlipZ.MoveAbsPosBaseAuto(BStaionPos.B8Filp.WaitZ);
                            g_AutoB8FlipStep = AutoStationStep.Step11;
                        }
                    }
                    break;
                case AutoStationStep.Step11:
                    {
                        if (MainData.RightSemiFlipZ.m_bNormalStop && MainData.RightSemiFlipGripperR.m_bNormalStop)
                        {
                            MainData.RightSemiFlipGripperR.MoveAbsPosBaseAuto(BStaionPos.B8Filp.GripPickR);

                            Logic.SetOutPutOn(MainData.Output_右半成品翻转松夹原点阀);
                            Logic.SetOutPutOff(MainData.Output_右半成品翻转松夹动点阀);

                            g_AutoB8FlipStep = AutoStationStep.Step12;
                        }
                    }
                    break;
                case AutoStationStep.Step12:
                    {
                        bool CylOpen = MainData.Input_右半成品翻转松夹原点.Value;
                        if (CylOpen && MainData.RightSemiFlipGripperR.m_bNormalStop && B8FillpTimer.DelayS(0.5))
                        {


                            g_AutoB8FlipStep = AutoStationStep.Step30;
                        }
                    }
                    break;
                case AutoStationStep.Step30:
                    {
                        TableB[8].Status = BStat.FlipDone;  // 成品完成，下一站 B1 下料
                        g_AutoB8FlipStep = AutoStationStep.StepWait;
                    }
                    break;
            }
        }

        /// <summary>
        /// B8 成品翻转工位回零（模板同 HomeA1）：
        ///   Z 先抬起 → 其它轴（需要回原的回原 / 不需要的直接走 0）→ 气缸回原点 → HomeDone
        /// </summary>
        public static void HomeB8()
        {
            switch (g_B8Home)
            {
                case StationHomeStep.Step0:     // Z 轴先抬起
                    {
                        if (MainData.RightSemiFlipZ.m_bStop)
                        {
                            //右半成品翻转Z：不需要回零，直接走0位（抬起）
                            MainData.RightSemiFlipZ.MoveAbsPosBaseManual(0);
                            g_B8Home = StationHomeStep.Step1;
                        }
                    }
                    break;
                case StationHomeStep.Step1:     // 等 Z 轴抬起到位
                    {
                        if (MainData.RightSemiFlipZ.m_bNormalStop)
                        {
                          MainData.RightSemiFlipGripper.Initialize();
                          g_B8Home = StationHomeStep.Step2;
                        }
                    }
                    break;
                case StationHomeStep.Step2:     // 其它轴动作：需要回原的回原，不需要回原的直接走0位
                    {
                        if (MainData.RightSemiFlipX.m_bStop && MainData.RightSemiFlipY.m_bStop && MainData.RightSemiFlipZ.m_bInZeroPos&&
                            MainData.RightSemiFlipGripper.IsInitOK)
                        {
                            //需要回原的：回零
                            MainData.RightSemiFlipX.HomeMove();
                            MainData.RightSemiFlipY.HomeMove();

                            //不需要回原的：直接走0位（电抓张开位）
                            MainData.RightSemiFlipGripper.MoveAbsPosBaseManual(1000);
                            MainData.RightSemiFlipGripperR.MoveAbsPosBaseManual(0);
                            g_B8Home = StationHomeStep.Step3;
                        }
                    }
                    break;
                case StationHomeStep.Step3:     // 等回零/到位完成
                    {
                        bool HomeDone1 = MainData.RightSemiFlipX.CheckHomeDone() && MainData.RightSemiFlipY.CheckHomeDone();
                       // bool HomeDone2 = MainData.RightSemiFlipGripper.m_bNormalStop && MainData.RightSemiFlipGripperR.m_bNormalStop;
                        if (HomeDone1)
                        {
                            g_B8Home = StationHomeStep.Step4;
                        }
                    }
                    break;
                case StationHomeStep.Step4:     // 气缸回原点
                    {
                        MainData.DCyl_右半成品翻转松夹.CylMoveToM(false);   //右半成品翻转松夹：回原点（松开）

                        g_B8Home = StationHomeStep.Step5;
                    }
                    break;
                case StationHomeStep.Step5:     // 气缸回原点
                    {
                        if (MainData.DCyl_右半成品翻转松夹.CheckCylinderStsO())
                        {
                            g_B8Home = StationHomeStep.HomeDone;
                        }
                    }
                    break;
            }


        }


    }
}
