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
        /// B7 UV 固化工位（状态 → 7 = 已固化，下一站 B8 翻转、B1 下料），本文件只有一个自动流程：
        ///   固化检验气缸退到原点 → 开 UV 灯 → 按 BStaionPos.CurTime 驻留计时 → 关 UV 灯 → 气缸推出
        ///   → 检验相机 / 正常放行 → 气缸回原点 → 置状态 7。
        /// 固化时间没设（CurTime &lt;= 0）会报警：否则产品照常往下流，但实际没有固化。
        /// </summary>
        public static void Logic_AutoB7Baking()
        {
            if (Logic.MachinePauseFlag) return;
            StationCost.Tick("B7固化", g_AutoB7BakingStep);        // 工位耗时统计(每拍一行)
            VisionAbstract InspectUp = MainData.BCrueInspectCamDeal.ToolList[0];
            switch (g_AutoB7BakingStep)
            {
                case AutoStationStep.StepWait:
                    break;
                case AutoStationStep.Step0:
                    {
                        if (StationGate(TableB[7], 7, ref g_AutoB7BakingStep) != StationGateResult.Work)
                            break;
                        g_AutoB7BakingStep = AutoStationStep.Step1;
                    }
                    break;
                case AutoStationStep.Step1:
                    {
                        if (true)
                        {
                            if (BStaionPos.CurTime <= 0)
                            {
                                AlarmManager.AddAlarm("B7固化时间未设置（BStaionPos.CurTime <= 0），本产品实际未固化", level: 1, source: "B7固化工位");
                            }
                            Logic.SetOutPutOn(MainData.Output_右固化检验进退原点阀);
                            Logic.SetOutPutOff(MainData.Output_右固化检验进退动点阀);
                            g_AutoB7BakingStep = AutoStationStep.Step2;
                        }
                    }
                    break;
                case AutoStationStep.Step2:
                    {
                        bool CylInOPos = MainData.Input_右固化检验进退原点.Value;
                        if (CylInOPos && B7BankTimer.DelayS(0.5))
                        {
                            Logic.SetOutPutOn(MainData.Output_UV灯开关);
                            g_AutoB7BakingStep = AutoStationStep.Step3;
                        }
                    }
                    break;
                case AutoStationStep.Step3:
                    {
                        if (B7BankTimer.DelayS(BStaionPos.CurTime))//固化时间
                        {
                            Logic.SetOutPutOff(MainData.Output_UV灯开关);

                            Logic.SetOutPutOff(MainData.Output_右固化检验进退原点阀);
                            Logic.SetOutPutOn(MainData.Output_右固化检验进退动点阀);
                            g_AutoB7BakingStep = AutoStationStep.Step4;
                        }
                    }
                    break;
                case AutoStationStep.Step4:
                    {
                        bool CylInOPos = MainData.Input_右固化检验进退动点.Value;
                        if (CylInOPos && B7BankTimer.DelayS(1))
                        {
                            if (Para_System.bSimulaiton)
                            {
                                g_AutoB7BakingStep = AutoStationStep.Step10;
                                return;
                            }

                            Logic.SetOutPutOff(MainData.Output_右固化顶升动点阀);
                            Logic.SetOutPutOn(MainData.Output_右固化顶升原点阀);

                            g_AutoB7BakingStep = AutoStationStep.Step5;
                        }
                    }
                    break;
                case AutoStationStep.Step5:
                    {
                        bool CylInOPos = MainData.Input_右固化顶升原点.Value;
                        if (CylInOPos && B7BankTimer.DelayS(1))
                        {
                            Logic.SetOutPutOff(MainData.Output_右固化松夹原点阀);
                            Logic.SetOutPutOn(MainData.Output_右固化松夹动点阀);

                            g_AutoB7BakingStep = AutoStationStep.Step6;
                        }
                    }
                    break;
                case AutoStationStep.Step6:
                    {
                        bool CylInOPos = MainData.Input_右固化松夹动点.Value;
                        if (CylInOPos && B7BankTimer.DelayS(1))
                        {
                            Logic.SetOutPutOn(MainData.Output_右固化顶升动点阀);
                            Logic.SetOutPutOff(MainData.Output_右固化顶升原点阀);

                            g_AutoB7BakingStep = AutoStationStep.Step7;
                        }
                    }
                    break;
                case AutoStationStep.Step7:
                    {
                        bool CylInOPos = MainData.Input_右固化顶升动点.Value;
                        if (CylInOPos && B7BankTimer.DelayS(1))
                        {
                            Logic.SetOutPutOn(MainData.Output_右固化松夹原点阀);
                            Logic.SetOutPutOff(MainData.Output_右固化松夹动点阀);

                            g_AutoB7BakingStep = AutoStationStep.Step8;
                        }
                    }
                    break;
                case AutoStationStep.Step8:
                    {
                        bool CylInOPos = MainData.Input_右固化松夹原点.Value;
                        if (CylInOPos && B7BankTimer.DelayS(1))
                        {
                            Logic.SetOutPutOff(MainData.Output_右固化顶升动点阀);
                            Logic.SetOutPutOn(MainData.Output_右固化顶升原点阀);

                            g_AutoB7BakingStep = AutoStationStep.Step9;
                        }
                    }
                    break;
                case AutoStationStep.Step9:
                    {
                        bool CylInOPos = MainData.Input_右固化顶升原点.Value;
                        if (CylInOPos && B7BankTimer.DelayS(1))
                        {
                            g_AutoB7BakingStep = AutoStationStep.Step10;
                        }
                    }
                    break;
                case AutoStationStep.Step10:
                    {
                        bool CylInOPos = MainData.Input_右固化检验进退动点.Value;
                        if (CylInOPos && B7BankTimer.DelayS(1))
                        {
                            InspectUp.ResetALgo();
                            MainData.SsetSingleCamPara(MainData.BCrueInspectCam, InspectUp.CamPara);
                            MainData.BCrueInspectCam.SoftTrigger();
                            g_AutoB7BakingStep = AutoStationStep.Step11;
                        }
                    }
                    break;
                case AutoStationStep.Step11:
                    {
                        if (InspectUp.AlgoDone && InspectUp.AlgoOK)
                        {
                            g_AutoB7BakingStep = AutoStationStep.Step12;
                        }
                        else if (InspectUp.AlgoDone && !InspectUp.AlgoOK)
                        {
                            AlarmManager.AddAlarm($"B7固化检测报警", level: 2, source: $"B7固化工位");
                            TableB[7].NG = true;
                            g_AutoB7BakingStep = AutoStationStep.Step12;
                        }
                    }
                    break;
                case AutoStationStep.Step12:
                    {
                        if (true)
                        {
                            g_AutoB7BakingStep = AutoStationStep.Step13;
                        }
                    }
                    break;
                case AutoStationStep.Step13:     
                    {
                        Logic.SetOutPutOff(MainData.Output_右固化检验进退动点阀);
                        Logic.SetOutPutOn(MainData.Output_右固化检验进退原点阀);

                        bool CylInOPos = MainData.Input_右固化检验进退原点.Value && !MainData.Input_右固化检验进退动点.Value;
                        if (CylInOPos && B7BankTimer.DelayS(0.5))
                        {
                            g_AutoB7BakingStep = AutoStationStep.Step30;
                        }
                    }
                    break;
                case AutoStationStep.Step30:     // 加热关，加热头抬起
                    {
                        TableB[7].Status = BStat.BakingDone;
                        g_AutoB7BakingStep = AutoStationStep.StepWait;
                    }
                    break;
            }
        }
        public static TimeDelay HomeB7TimeDelay = new TimeDelay();
        /// <summary>
        /// B7 固化工位回零（模板同 HomeA1）：
        ///   本工位没有伺服/步进轴，只有气缸与输出 —— 直接各气缸回原点、无真空输出，置 HomeDone。
        /// </summary>
        public static void HomeB7()
        {
            switch (g_B7Home)
            {
                case StationHomeStep.Step0:     // 气缸回原点
                    {
                        MainData.DCyl_右固化顶升.CylMoveToM(false);       //右固化顶升：回原点
                        g_B7Home = StationHomeStep.Step1;
                    }
                    break;
                case StationHomeStep.Step1:     // 气缸回原点
                    {
                        if (MainData.DCyl_右固化顶升.CheckCylinderStsO()&& HomeB7TimeDelay.DelayS(1))
                        {
                            MainData.DCyl_右固化松夹.CylMoveToM(false);       //右固化松夹：回原点（松开）
                            g_B7Home = StationHomeStep.Step2;
                        }
                    }
                    break;
                case StationHomeStep.Step2:     // 气缸回原点
                    {
                        if (MainData.DCyl_右固化松夹.CheckCylinderStsO() && HomeB7TimeDelay.DelayS(1))
                        {
                            MainData.DCyl_右固化检验进退.CylMoveToM(false);       //右固化松夹：回原点（松开）
                            g_B7Home = StationHomeStep.Step3;
                        }
                    }
                    break;
                case StationHomeStep.Step3:     // 气缸回原点
                    {
                        if (MainData.DCyl_右固化检验进退.CheckCylinderStsO() && HomeB7TimeDelay.DelayS(1))
                        {
                            MainData.DCyl_右固化检验进退.CylMoveToM(false);       //右固化松夹：回原点（松开）
                            g_B7Home = StationHomeStep.HomeDone;
                        }
                    }
                    break;

            }

        }


    }
}
