using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    public static partial class MainProcess
    {

        /// <summary>B2 底盖翻转 180°（状态 → 2 = 在 B3 等待接收底座）。</summary>
        public static void Logic_AutoB2Flip22()
        {
            if (Logic.MachinePauseFlag) return;
            StationCost.Tick("B2翻转", g_AutoB2FlipStep);          // 工位耗时统计(每拍一行)
            switch (g_AutoB2FlipStep)
            {
                case AutoStationStep.StepWait:
                    break;
                case AutoStationStep.Step0:
                    {
                        if (StationGate(TableB[2], 2, ref g_AutoB2FlipStep) != StationGateResult.Work)
                            break;
                        g_AutoB2FlipStep = AutoStationStep.Step1;
                    }
                    break;
                case AutoStationStep.Step1:
                    {
                        if (MainData.RightBackCoverFlipZ.m_bNormalStop)
                        {
                            MainData.RightBackCoverFlipZ.MoveAbsPosBaseAuto(BStaionPos.B2Filp.WaitZ);
                            MainData.DCyl_右后盖翻转松夹.CylMoveToM(true);
                            g_AutoB2FlipStep = AutoStationStep.Step2;
                        }
                    }
                    break;
                case AutoStationStep.Step2:
                    {
                        bool CylOpen = MainData.DCyl_右后盖翻转松夹.CheckCylinderStsM() && MainData.DCyl_右后盖翻转进退.CheckCylinderStsO();
                        if (CylOpen && MainData.RightBackCoverFlipZ.m_bNormalStop && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            MainData.DCyl_右后盖翻转旋转.CylMoveToM(false);
                            g_AutoB2FlipStep = AutoStationStep.Step3;
                        }
                    }
                    break;
                case AutoStationStep.Step3:
                    {
                        bool CylOpen = MainData.DCyl_右后盖翻转旋转.CheckCylinderStsO();
                        if (CylOpen && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {

                            MainData.DCyl_右后盖翻转上下.CylMoveToM(false);  //原点在上方
                            g_AutoB2FlipStep = AutoStationStep.Step4;
                        }
                    }
                    break;
                case AutoStationStep.Step4:
                    {
                        bool CylOpen = MainData.DCyl_右后盖翻转上下.CheckCylinderStsO();
                        if (CylOpen && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            MainData.DCyl_右后盖翻转进退.CylMoveToM(true);
                            g_AutoB2FlipStep = AutoStationStep.Step5;
                        }
                    }
                    break;
                case AutoStationStep.Step5:
                    {
                        bool CylOpen = MainData.DCyl_右后盖翻转进退.CheckCylinderStsM();
                        if (CylOpen && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            MainData.DCyl_右后盖翻转旋转.CylMoveToM(true);
                            g_AutoB2FlipStep = AutoStationStep.Step5_1;
                        }
                    }
                    break;
                case AutoStationStep.Step5_1:
                    {
                        bool CylOpen = MainData.DCyl_右后盖翻转旋转.CheckCylinderStsM();
                        if (CylOpen && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            MainData.DCyl_右后盖翻转上下.CylMoveToM(true);
                            g_AutoB2FlipStep = AutoStationStep.Step6;
                        }
                    }
                    break;
                case AutoStationStep.Step6:
                    {
                        bool CylOpen = MainData.DCyl_右后盖翻转上下.CheckCylinderStsM();
                        if (CylOpen && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            Logic.SetOutPutOn(MainData.Output_右后盖翻转下吸真空);     //开始吸料
                            Logic.SetOutPutOff(MainData.Output_右后盖翻转下破真空);
                            g_AutoB2FlipStep = AutoStationStep.Step7;
                        }
                    }
                    break;
                case AutoStationStep.Step7:
                    {
                        if (B2FilpTimer.DelayS(0.5))
                        {
                            MainData.DCyl_右后盖翻转上下.CylMoveToM(false);
                            g_AutoB2FlipStep = AutoStationStep.Step8;
                        }
                    }
                    break;
                case AutoStationStep.Step8:
                    {
                        bool CylOpen = MainData.DCyl_右后盖翻转上下.CheckCylinderStsO();
                        if (CylOpen && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            MainData.DCyl_右后盖翻转旋转.CylMoveToM(false);
                            g_AutoB2FlipStep = AutoStationStep.Step9;
                        }
                    }
                    break;
                case AutoStationStep.Step9:
                    {
                        bool CylOpen = MainData.DCyl_右后盖翻转旋转.CheckCylinderStsO();
                        if (CylOpen && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            g_AutoB2FlipStep = AutoStationStep.Step10;
                        }
                    }
                    break;
                case AutoStationStep.Step10:
                    {
                        if (MainData.RightBackCoverFlipZ.m_bNormalStop)
                        {
                            MainData.RightBackCoverFlipZ.MoveAbsPosBaseAuto(BStaionPos.B2Filp.GetMatZ);  //Z轴下降到接料位置
                            g_AutoB2FlipStep = AutoStationStep.Step11;
                        }
                    }
                    break;
                case AutoStationStep.Step11:
                    {
                        if (MainData.RightBackCoverFlipZ.m_bNormalStop && B2FilpTimer.DelayS(0.5))
                        {
                            Logic.SetOutPutOn(MainData.Output_右后盖翻转上吸真空);
                            Logic.SetOutPutOff(MainData.Output_右后盖翻转上破真空);

                            Logic.SetOutPutOff(MainData.Output_右后盖翻转下吸真空);
                            Logic.SetOutPutOff(MainData.Output_右后盖翻转下破真空);

                            g_AutoB2FlipStep = AutoStationStep.Step12;
                        }
                    }
                    break;
                case AutoStationStep.Step12:
                    {
                        if (MainData.RightBackCoverFlipZ.m_bNormalStop && B2FilpTimer.DelayS(1))
                        {
                            MainData.RightBackCoverFlipZ.MoveAbsPosBaseAuto(BStaionPos.B2Filp.WaitZ); //接料之后Z轴移动到安全位置
                            g_AutoB2FlipStep = AutoStationStep.Step13;
                        }
                    }
                    break;
                case AutoStationStep.Step13:
                    {
                        if (MainData.RightBackCoverFlipZ.m_bNormalStop)
                        {
                            MainData.DCyl_右后盖翻转旋转.CylMoveToM(false);
                            g_AutoB2FlipStep = AutoStationStep.Step14;
                        }
                    }
                    break;
                case AutoStationStep.Step14:
                    {
                        bool CylOpen = MainData.DCyl_右后盖翻转旋转.CheckCylinderStsO();
                        if (CylOpen && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            MainData.DCyl_右后盖翻转进退.CylMoveToM(false);
                            g_AutoB2FlipStep = AutoStationStep.Step15;
                        }
                    }
                    break;
                case AutoStationStep.Step15:
                    {
                        bool CylOpen = MainData.DCyl_右后盖翻转进退.CheckCylinderStsO();
                        if (CylOpen && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            MainData.DCyl_右后盖翻转上下.CylMoveToM(false);
                            g_AutoB2FlipStep = AutoStationStep.Step16;
                        }
                    }
                    break;
                case AutoStationStep.Step16:
                    {
                        bool CylOpen = MainData.DCyl_右后盖翻转上下.CheckCylinderStsO();
                        if (CylOpen&&MainData.RightBackCoverFlipZ.m_bNormalStop)
                        {
                            MainData.RightBackCoverFlipZ.MoveAbsPosBaseAuto(BStaionPos.B2Filp.PutZ);  //Z轴下降到放料位置
                            g_AutoB2FlipStep = AutoStationStep.Step17;
                        }
                    }
                    break;
                case AutoStationStep.Step17:
                    {
                        if (MainData.RightBackCoverFlipZ.m_bNormalStop && B2FilpTimer.DelayS(0.5))
                        {
                            Logic.SetOutPutOff(MainData.Output_右后盖翻转上吸真空);
                            Logic.SetOutPutOff(MainData.Output_右后盖翻转上破真空);
                            g_AutoB2FlipStep = AutoStationStep.Step18;
                        }
                    }
                    break;
                case AutoStationStep.Step18:
                    {
                        if (MainData.RightBackCoverFlipZ.m_bNormalStop && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            MainData.DCyl_右后盖翻转松夹.CylMoveToM(false);
                            g_AutoB2FlipStep = AutoStationStep.Step19;
                        }
                    }
                    break;
                case AutoStationStep.Step19:
                    {
                        bool CylOpen = MainData.DCyl_右后盖翻转松夹.CheckCylinderStsO();
                        if (CylOpen && MainData.RightBackCoverFlipZ.m_bNormalStop && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            MainData.RightBackCoverFlipZ.MoveAbsPosBaseAuto(BStaionPos.B2Filp.WaitZ);  //Z轴移动到待料位置
                            g_AutoB2FlipStep = AutoStationStep.Step20;
                        }
                    }
                    break;
                case AutoStationStep.Step20:
                    {
                        if (MainData.RightBackCoverFlipZ.m_bNormalStop && B2FilpTimer.DelayS(0.2))
                        {
                            g_AutoB2FlipStep = AutoStationStep.Step21;
                        }
                    }
                    break;
                case AutoStationStep.Step21:        
                    {
                        if ( MainData.RightBackCoverFlipZ.m_bNormalStop && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            g_AutoB2FlipStep = AutoStationStep.Step50;
                        }
                    }
                    break;
                case AutoStationStep.Step50:
                    {
                        TableB[2].Status = BStat.CoverFlipped;  // 可交接（在 B3 等待接收底座）
                        g_AutoB2FlipStep = AutoStationStep.StepWait;
                    }
                    break;
            }
        }


        public static void Logic_AutoB2Flip()
        {
            if (Logic.MachinePauseFlag) return;
            StationCost.Tick("B2翻转", g_AutoB2FlipStep);          // 工位耗时统计(每拍一行)
            switch (g_AutoB2FlipStep)
            {
                case AutoStationStep.StepWait:
                    break;
                case AutoStationStep.Step0:
                    {
                        if (StationGate(TableB[2], 2, ref g_AutoB2FlipStep) != StationGateResult.Work)
                            break;
                        g_AutoB2FlipStep = AutoStationStep.Step1;
                    }
                    break;
                case AutoStationStep.Step1:
                    {
                        if (MainData.RightBackCoverFlipZ.m_bNormalStop)
                        {
                            MainData.RightBackCoverFlipZ.MoveAbsPosBaseAuto(BStaionPos.B2Filp.WaitZ);
                            g_AutoB2FlipStep = AutoStationStep.Step2;
                        }
                    }
                    break;
                case AutoStationStep.Step2:
                    {
                        bool CylOpen =  MainData.DCyl_右后盖翻转进退.CheckCylinderStsO();
                        if (CylOpen && MainData.RightBackCoverFlipZ.m_bNormalStop && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            MainData.RightBackCoverFlipZ.MoveAbsPosBaseAuto(BStaionPos.B2Filp.GetMatZ);
                            g_AutoB2FlipStep = AutoStationStep.Step3;
                        }
                    }
                    break;
                case AutoStationStep.Step3:
                    {
                        if (MainData.RightBackCoverFlipZ.m_bNormalStop && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            Logic.SetOutPutOn(MainData.Output_右后盖翻转上吸真空);
                            Logic.SetOutPutOff(MainData.Output_右后盖翻转上破真空);
                            g_AutoB2FlipStep = AutoStationStep.Step3_1;
                        }
                    }
                    break;
                case AutoStationStep.Step3_1:
                    {
                        if (MainData.RightBackCoverFlipZ.m_bNormalStop && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            MainData.DCyl_右后盖翻转松夹.CylMoveToM(true);
                            g_AutoB2FlipStep = AutoStationStep.Step4;
                        }
                    }
                    break;
                case AutoStationStep.Step4:
                    {
                        bool condtion1 = MainData.DCyl_右后盖翻转松夹.CheckCylinderStsM();
                        if (MainData.RightBackCoverFlipZ.m_bNormalStop &&condtion1 && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            MainData.RightBackCoverFlipZ.MoveAbsPosBaseAuto(BStaionPos.B2Filp.WaitZ);
                            g_AutoB2FlipStep = AutoStationStep.Step5;
                        }
                    }
                    break;
                case AutoStationStep.Step5:
                    {
                        if (MainData.RightBackCoverFlipZ.m_bNormalStop && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            MainData.DCyl_右后盖翻转上下.CylMoveToM(false);
                            g_AutoB2FlipStep = AutoStationStep.Step6;
                        }
                    }
                    break;
                case AutoStationStep.Step6:
                    {
                        bool condition=MainData.DCyl_右后盖翻转上下.CheckCylinderStsO();
                        if (condition&& B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            MainData.DCyl_右后盖翻转旋转.CylMoveToM(false);
                            g_AutoB2FlipStep = AutoStationStep.Step7;
                        }
                    }
                    break;
                case AutoStationStep.Step7:
                    {
                        bool condition = MainData.DCyl_右后盖翻转旋转.CheckCylinderStsO();
                        if (condition && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            MainData.DCyl_右后盖翻转进退.CylMoveToM(true);
                            g_AutoB2FlipStep = AutoStationStep.Step8;
                        }
                    }
                    break;
                case AutoStationStep.Step8:
                    {
                        bool condition = MainData.DCyl_右后盖翻转进退.CheckCylinderStsM();
                        if (condition && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            g_AutoB2FlipStep = AutoStationStep.Step9;
                        }
                    }
                    break;
                case AutoStationStep.Step9:
                    {
                        if (MainData.RightBackCoverFlipZ.m_bNormalStop && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            MainData.RightBackCoverFlipZ.MoveAbsPosBaseAuto(BStaionPos.B2Filp.PutZ);
                            g_AutoB2FlipStep = AutoStationStep.Step10;
                        }
                    }
                    break;
                case AutoStationStep.Step10:
                    {
                        if (MainData.RightBackCoverFlipZ.m_bNormalStop && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            Logic.SetOutPutOff(MainData.Output_右后盖翻转上吸真空);
                            Logic.SetOutPutOff(MainData.Output_右后盖翻转上破真空);

                            Logic.SetOutPutOn(MainData.Output_右后盖翻转下吸真空);
                            Logic.SetOutPutOff(MainData.Output_右后盖翻转下破真空);
                            g_AutoB2FlipStep = AutoStationStep.Step11;
                        }
                    }
                    break;
                case AutoStationStep.Step11:
                    {
                        if (MainData.RightBackCoverFlipZ.m_bNormalStop&&B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            MainData.RightBackCoverFlipZ.MoveAbsPosBaseAuto(BStaionPos.B2Filp.WaitZ);
                            g_AutoB2FlipStep = AutoStationStep.Step12;
                        }
                    }
                    break;
                case AutoStationStep.Step12:
                    {
                        if (MainData.RightBackCoverFlipZ.m_bNormalStop)
                        {
                            MainData.DCyl_右后盖翻转旋转.CylMoveToM(true);
                            g_AutoB2FlipStep = AutoStationStep.Step13;
                        }
                    }
                    break;
                case AutoStationStep.Step13:
                    {
                        bool condition = MainData.DCyl_右后盖翻转旋转.CheckCylinderStsM();
                        if (condition && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            MainData.DCyl_右后盖翻转上下.CylMoveToM(true);
                            g_AutoB2FlipStep = AutoStationStep.Step14;
                        }
                    }
                    break;
                case AutoStationStep.Step14:
                    {
                        bool condition = MainData.DCyl_右后盖翻转上下.CheckCylinderStsM();
                        if (condition && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            Logic.SetOutPutOff(MainData.Output_右后盖翻转下吸真空);
                            Logic.SetOutPutOn(MainData.Output_右后盖翻转下破真空);
                            g_AutoB2FlipStep = AutoStationStep.Step15;
                        }
                    }
                    break;
                case AutoStationStep.Step15:
                    {
                        if ( B2FilpTimer.DelayS(0.3))
                        {
                            Logic.SetOutPutOff(MainData.Output_右后盖翻转下吸真空);
                            Logic.SetOutPutOff(MainData.Output_右后盖翻转下破真空);
                            g_AutoB2FlipStep = AutoStationStep.Step16;
                        }
                    }
                    break;
                case AutoStationStep.Step16:
                    {
                        if (true)
                        {
                            MainData.DCyl_右后盖翻转上下.CylMoveToM(false);
                            g_AutoB2FlipStep = AutoStationStep.Step17;
                        }
                    }
                    break;
                case AutoStationStep.Step17:
                    {
                        if (MainData.DCyl_右后盖翻转上下.CheckCylinderStsO() && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            MainData.DCyl_右后盖翻转旋转.CylMoveToM(false);
                            g_AutoB2FlipStep = AutoStationStep.Step18;
                        }
                    }
                    break;
                case AutoStationStep.Step18:
                    {
                        if (MainData.DCyl_右后盖翻转旋转.CheckCylinderStsO() && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            MainData.DCyl_右后盖翻转进退.CylMoveToM(false);
                            g_AutoB2FlipStep = AutoStationStep.Step19;
                        }
                    }
                    break;
                case AutoStationStep.Step19:
                    {
                        if (MainData.DCyl_右后盖翻转进退.CheckCylinderStsO() && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            MainData.DCyl_右后盖翻转松夹.CylMoveToM(false);
                            g_AutoB2FlipStep = AutoStationStep.Step20;
                        }
                    }
                    break;
                case AutoStationStep.Step20:
                    {
                        bool CylOpen = MainData.DCyl_右后盖翻转松夹.CheckCylinderStsO();
                        if (CylOpen && MainData.RightBackCoverFlipZ.m_bNormalStop && B2FilpTimer.DelayS(BStaionPos.B2Filp.CylDelay))
                        {
                            g_AutoB2FlipStep = AutoStationStep.Step50;
                        }
                    }
                    break;
                case AutoStationStep.Step50:
                    {
                        TableB[2].Status = BStat.CoverFlipped;  // 可交接（在 B3 等待接收底座）
                        g_AutoB2FlipStep = AutoStationStep.StepWait;
                    }
                    break;
            }
        }

        public static TimeDelay HomeB2TimeDelay = new TimeDelay();
        /// <summary>
        /// B2 后盖翻转工位回零（模板同 HomeA1）：
        ///   Z 先抬起 → （本工位无其它伺服轴）→ 各气缸回原点 + 真空全关 → HomeDone
        /// </summary>
        public static void HomeB2()
        {
            switch (g_B2Home)
            {
                case StationHomeStep.Step0:     // Z 轴先抬起
                    {
                        if (MainData.RightBackCoverFlipZ.m_bStop)
                        {
                            //右后盖翻转Z：不需要回零，直接走0位（抬起）
                            HomeB2TimeDelay.ReSet();
                            MainData.RightBackCoverFlipZ.MoveAbsPosBaseManual(0);
                            g_B2Home = StationHomeStep.Step1;
                        }
                    }
                    break;
                case StationHomeStep.Step1:     // 等 Z 轴抬起到位
                    {
                        if (MainData.RightBackCoverFlipZ.m_bNormalStop&& MainData.RightBackCoverFlipZ.m_bInZeroPos)
                        {
                            MainData.DCyl_右后盖翻转上下.CylMoveToM(false);
                            g_B2Home = StationHomeStep.Step2;
                        }
                    }
                    break;
                case StationHomeStep.Step2:     
                    {
                        if (MainData.DCyl_右后盖翻转上下.CheckCylinderStsO()&& HomeB2TimeDelay.DelayS(1))
                        {
                            MainData.DCyl_右后盖翻转进退.CylMoveToM(false);
                            g_B2Home = StationHomeStep.Step3;
                        }
                        
                    }
                    break;
                case StationHomeStep.Step3:
                    {
                        if (MainData.DCyl_右后盖翻转进退.CheckCylinderStsO() && HomeB2TimeDelay.DelayS(1))
                        {
                            MainData.DCyl_右后盖翻转旋转.CylMoveToM(false);
                            g_B2Home = StationHomeStep.Step4;
                        }
                    }
                    break;
                case StationHomeStep.Step4:
                    {
                        if (MainData.DCyl_右后盖翻转旋转.CheckCylinderStsO() && HomeB2TimeDelay.DelayS(1))
                        {
                            MainData.DCyl_右后盖翻转松夹.CylMoveToM(false);
                            g_B2Home = StationHomeStep.Step5;
                        }
                    }
                    break;
                case StationHomeStep.Step5:
                    {
                        if (MainData.DCyl_右后盖翻转松夹.CheckCylinderStsO() && HomeB2TimeDelay.DelayS(1))
                        {
                            g_B2Home = StationHomeStep.Step6;
                        }
                    }
                    break;
                case StationHomeStep.Step6:     // 气缸回原点 + 真空全部关闭
                    {

                        Logic.SetOutPutOff(MainData.Output_右后盖翻转下吸真空);
                        Logic.SetOutPutOff(MainData.Output_右后盖翻转下破真空);
                        Logic.SetOutPutOff(MainData.Output_右后盖翻转上吸真空);
                        Logic.SetOutPutOff(MainData.Output_右后盖翻转上破真空);

                        g_B2Home = StationHomeStep.HomeDone;
                    }
                    break;
            }

        }
    }
}
