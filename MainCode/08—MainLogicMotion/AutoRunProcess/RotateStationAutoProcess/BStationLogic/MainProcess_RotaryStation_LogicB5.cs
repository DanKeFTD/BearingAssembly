using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    public static partial class MainProcess
    {
        /// <summary>B5 底盖压装工位（状态 → 5），</summary>
        public static void Logic_AutoB5Assembly()
        {
            if (Logic.MachinePauseFlag) return;
            StationCost.Tick("B5组装", g_AutoB5AssemblyStep);      // 工位耗时统计(每拍一行)

            VisionAbstract InspectDown = MainData.BTopCapDownCamDeal.ToolList[0];
            VisionAbstract InspectUp = MainData.BTopCapUpCamDeal.ToolList[0];

            switch (g_AutoB5AssemblyStep)
            {
                case AutoStationStep.StepWait:
                    break;
                case AutoStationStep.Step0:
                    {
                        if (StationGate(TableB[5], 5, ref g_AutoB5AssemblyStep) != StationGateResult.Work)
                            break;
                        g_AutoB5AssemblyStep = AutoStationStep.Step1;
                    }
                    break;
                #region  上相机拍照
                case AutoStationStep.Step1:
                    {
                        if (MainData.RightAssembleX.m_bNormalStop && MainData.RightAssembleY.m_bNormalStop && MainData.RightAssembleZ.m_bNormalStop)
                        {
                            MainData.RightAssembleX.MoveAbsPosBaseAuto(BStaionPos.B5Assembly.UpPhotoX);
                            MainData.RightAssembleY.MoveAbsPosBaseAuto(BStaionPos.B5Assembly.UpPhotoY);

                            MainData.DCyl_右组装后盖松夹.CylMoveToM(true);
                            g_AutoB5AssemblyStep = AutoStationStep.Step2;
                        }
                    }
                    break;
                case AutoStationStep.Step2:
                    {
                        bool CylOpen = MainData.DCyl_右组装后盖松夹.CheckCylinderStsM();
                        if (CylOpen && MainData.RightAssembleX.m_bNormalStop && MainData.RightAssembleY.m_bNormalStop && MainData.RightAssembleZ.m_bNormalStop && B5AssmblyTimer.DelayS(0.5))
                        {
                            MainData.RightAssembleZ.MoveAbsPosBaseAuto(BStaionPos.B5Assembly.UpPhotoZ);
                            g_AutoB5AssemblyStep = AutoStationStep.Step3;
                        }
                    }
                    break;
                case AutoStationStep.Step3:
                    {
                        if (MainData.RightAssembleZ.m_bNormalStop && B5AssmblyTimer.DelayS(0.5))
                        {
                            InspectUp.ResetALgo();
                            MainData.SsetSingleCamPara(MainData.BTopCapUpCam, InspectUp.CamPara);
                            MainData.BTopCapUpCam.SoftTrigger();
                            g_AutoB5AssemblyStep = AutoStationStep.Step4;
                        }
                    }
                    break;
                case AutoStationStep.Step4:
                    {
                        if (InspectUp.AlgoDone && InspectUp.AlgoOK)
                        {
                            MainData.AttachCap.UpPhotoX = BStaionPos.B5Assembly.UpPhotoX;
                            MainData.AttachCap.UpPhotoY = BStaionPos.B5Assembly.UpPhotoY;

                            MainData.AttachCap.UpImageX = InspectUp.AlgoReasult.Col[0];
                            MainData.AttachCap.UpImageY = InspectUp.AlgoReasult.Row[0];
                            MainData.AttachCap.UpImageR = InspectUp.AlgoReasult.ResultDeg[0];

                            g_AutoB5AssemblyStep = AutoStationStep.Step20;
                        }
                        else if (InspectUp.AlgoDone && !InspectUp.AlgoOK)
                        {
                            AlarmManager.AddAlarm($"B5组装上相机拍照失败", level: 1, source: $"B5底盖组装模块");
                            //TableB[5].NG = true;
                            g_AutoB5AssemblyStep = AutoStationStep.Step3;
                        }
                    }
                    break;
                #endregion
                #region 吸头开始取底盖
                case AutoStationStep.Step20:
                    {
                        if (MainData.RightAssembleX.m_bNormalStop && MainData.RightAssembleY.m_bNormalStop && MainData.RightAssembleZ.m_bNormalStop && B5AssmblyTimer.DelayS(0.5))
                        {
                            MainData.RightAssembleZ.MoveAbsPosBaseAuto(BStaionPos.B5Assembly.WaitZ);
                            g_AutoB5AssemblyStep = AutoStationStep.Step21;
                        }
                    }
                    break;
                case AutoStationStep.Step21:
                    {
                        if (MainData.RightAssembleX.m_bNormalStop && MainData.RightAssembleY.m_bNormalStop && MainData.RightAssembleR.m_bNormalStop && MainData.RightAssembleZ.m_bNormalStop)
                        {
                            MainData.RightAssembleX.MoveAbsPosBaseAuto(BStaionPos.B5Assembly.CapPickX);
                            MainData.RightAssembleY.MoveAbsPosBaseAuto(BStaionPos.B5Assembly.CapPickY);
                            MainData.RightAssembleR.MoveAbsPosBaseAuto(BStaionPos.B5Assembly.CapPickR);
                            g_AutoB5AssemblyStep = AutoStationStep.Step22;
                        }
                    }
                    break;
                case AutoStationStep.Step22:
                    {
                        bool CylOpen = MainData.DCyl_右组装后盖松夹.CheckCylinderStsM();
                        if (CylOpen && MainData.RightAssembleX.m_bNormalStop && MainData.RightAssembleY.m_bNormalStop && MainData.RightAssembleR.m_bNormalStop && MainData.RightAssembleZ.m_bNormalStop && B5AssmblyTimer.DelayS(0.5))
                        {
                            MainData.RightAssembleZ.MoveAbsPosBaseAuto(BStaionPos.B5Assembly.CapPickZ);
                            g_AutoB5AssemblyStep = AutoStationStep.Step23;
                        }
                    }
                    break;
                case AutoStationStep.Step23:
                    {
                        if (MainData.RightAssembleZ.m_bNormalStop && B5AssmblyTimer.DelayS(0.3))
                        {
                            Logic.SetOutPutOff(MainData.Output_右组装破真空);
                            Logic.SetOutPutOn(MainData.Output_右组装吸真空);
                            g_AutoB5AssemblyStep = AutoStationStep.Step24;
                        }
                    }
                    break;
                case AutoStationStep.Step24:
                    {
                        if (MainData.RightAssembleZ.m_bNormalStop && B5AssmblyTimer.DelayS(0.5))
                        {
                            MainData.RightAssembleZ.MoveAbsPosBaseAuto(BStaionPos.B5Assembly.WaitZ);
                            g_AutoB5AssemblyStep = AutoStationStep.Step25;
                        }
                    }
                    break;
                case AutoStationStep.Step25:
                    {
                        if (MainData.RightAssembleZ.m_bNormalStop)
                        {
                            MainData.RightAssembleZ.MoveAbsPosBaseAuto(BStaionPos.B5Assembly.WaitZ);
                            g_AutoB5AssemblyStep = AutoStationStep.Step30;
                        }
                    }
                    break;
                #endregion
                #region 下相机拍照
                case AutoStationStep.Step30:
                    {
                        if (MainData.RightAssembleX.m_bNormalStop && MainData.RightAssembleY.m_bNormalStop && MainData.RightAssembleR.m_bNormalStop && MainData.RightAssembleZ.m_bNormalStop)
                        {
                            MainData.RightAssembleX.MoveAbsPosBaseAuto(BStaionPos.B5Assembly.DownPhotoX);
                            MainData.RightAssembleY.MoveAbsPosBaseAuto(BStaionPos.B5Assembly.DownPhotoY);
                            MainData.RightAssembleR.MoveAbsPosBaseAuto(BStaionPos.B5Assembly.DownPhotoR);
                            g_AutoB5AssemblyStep = AutoStationStep.Step31;
                        }
                    }
                    break;
                case AutoStationStep.Step31:
                    {
                        if (MainData.RightAssembleX.m_bNormalStop && MainData.RightAssembleY.m_bNormalStop && MainData.RightAssembleR.m_bNormalStop && MainData.RightAssembleZ.m_bNormalStop)
                        {
                            MainData.RightAssembleZ.MoveAbsPosBaseAuto(BStaionPos.B5Assembly.DownPhotoZ);
                            g_AutoB5AssemblyStep = AutoStationStep.Step32;
                        }
                    }
                    break;
                case AutoStationStep.Step32:
                    {
                        if (MainData.RightAssembleZ.m_bNormalStop && B5AssmblyTimer.DelayS(0.5))
                        {
                            InspectDown.ResetALgo();
                            MainData.SsetSingleCamPara(MainData.BTopCapDownCam, InspectDown.CamPara);
                            MainData.BTopCapDownCam.SoftTrigger();
                            g_AutoB5AssemblyStep = AutoStationStep.Step33;
                        }
                    }
                    break;
                case AutoStationStep.Step33:
                    {

                        if (InspectDown.AlgoDone && InspectDown.AlgoOK)
                        {
                            MainData.AttachCap.DownPhotoX = BStaionPos.B5Assembly.DownPhotoX;
                            MainData.AttachCap.DownPhotoY = BStaionPos.B5Assembly.DownPhotoY;

                            MainData.AttachCap.DownImageX = InspectDown.AlgoReasult.Col[0];
                            MainData.AttachCap.DownImageY = InspectDown.AlgoReasult.Row[0];

                            MainData.AttachCap.DownImageR = InspectDown.AlgoReasult.ResultDeg[0];

                            MainData.AttachCap.UpDownRalte = MainData.BCapAttachUpDonwPara;

                            MainData.AttachCap.DownScale = MainData.BTopCapUpCam.dScale;
                            MainData.AttachCap.UpScale = MainData.BTopCapDownCam.dScale;



                            MainData.AttachCap.FindPutPos();
                            //===== 2026-12-21 修改：把占位注释“//日志输出”替换为正式放料位置日志（视觉计算 + B5 放料补偿）=====
                            Logger.GetInstance().Info($"B5组装 底盖放料定位  {MainData.AttachCap.m_Name}  "
                                + $"上方图像:({MainData.AttachCap.UpImageX:F3},{MainData.AttachCap.UpImageY:F3})  上拍照位:({MainData.AttachCap.UpPhotoX:F3},{MainData.AttachCap.UpPhotoY:F3})  上视偏差:({MainData.AttachCap.UpWorldDX:F3},{MainData.AttachCap.UpWorldDY:F3})  "
                                + $"下方图像:({MainData.AttachCap.DownImageX:F3},{MainData.AttachCap.DownImageY:F3})  下拍照位:({MainData.AttachCap.DownPhotoX:F3},{MainData.AttachCap.DownPhotoY:F3})  下视偏差:({MainData.AttachCap.DownWorldDX:F3},{MainData.AttachCap.DownWorldDY:F3})  "
                                + $"【放料位置(X-Y-R):({MainData.AttachCap.OutTaregtX + BStaionPos.B5Assembly.PutOffsetX:F3},{MainData.AttachCap.OutTaregtY + BStaionPos.B5Assembly.PutOffsetY:F3},{MainData.AttachCap.OutTargetDeg + BStaionPos.B5Assembly.PutOffsetR:F3})】  "
                                + $"视觉计算:({MainData.AttachCap.OutTaregtX:F3},{MainData.AttachCap.OutTaregtY:F3},{MainData.AttachCap.OutTargetDeg:F3})  放料补偿:({BStaionPos.B5Assembly.PutOffsetX:F3},{BStaionPos.B5Assembly.PutOffsetY:F3},{BStaionPos.B5Assembly.PutOffsetR:F3})");
                            g_AutoB5AssemblyStep = AutoStationStep.Step34;
                        }
                        else if (InspectDown.AlgoDone && !InspectDown.AlgoOK)
                        {
                            AlarmManager.AddAlarm($"B5组装下相机拍照失败", level: 1, source: $"B5底盖组装模块");
                            g_AutoB5AssemblyStep = AutoStationStep.Step32;
                        }
                    }
                    break;
                case AutoStationStep.Step34:
                    {
                        if (true)
                        {

                            g_AutoB5AssemblyStep = AutoStationStep.Step50;
                        }
                    }
                    break;
                #endregion
                #region  开始组装底盖
                case AutoStationStep.Step50:
                    {
                        if (MainData.RightAssembleX.m_bNormalStop && MainData.RightAssembleY.m_bNormalStop && MainData.RightAssembleR.m_bNormalStop && MainData.RightAssembleZ.m_bNormalStop)
                        {
                            MainData.RightAssembleX.MoveAbsPosBaseAuto(MainData.AttachCap.OutTaregtX + BStaionPos.B5Assembly.PutOffsetX);
                            MainData.RightAssembleY.MoveAbsPosBaseAuto(MainData.AttachCap.OutTaregtY + BStaionPos.B5Assembly.PutOffsetY);
                            MainData.RightAssembleR.MoveAbsPosBaseAuto(MainData.AttachCap.OutTargetDeg + BStaionPos.B5Assembly.PutOffsetR);
                            g_AutoB5AssemblyStep = AutoStationStep.Step51;
                        }
                    }
                    break;
                case AutoStationStep.Step51:
                    {
                        if (MainData.RightAssembleX.m_bNormalStop && MainData.RightAssembleY.m_bNormalStop && MainData.RightAssembleR.m_bNormalStop && MainData.RightAssembleZ.m_bNormalStop)
                        {
                            MainData.RightAssembleZ.MoveAbsPosBaseAuto(BStaionPos.B5Assembly.PutZ);
                            g_AutoB5AssemblyStep = AutoStationStep.Step52;
                        }
                    }
                    break;
                case AutoStationStep.Step52:
                    {
                        bool CylInDown = MainData.Input_右组装顶升原点.Value;
                        if (CylInDown && MainData.RightAssembleZ.m_bNormalStop && B5AssmblyTimer.DelayS(0.5))
                        {
                            Logic.SetOutPutOn(MainData.Output_右组装松夹原点阀);
                            Logic.SetOutPutOff(MainData.Output_右组装松夹动点阀);
                            g_AutoB5AssemblyStep = AutoStationStep.Step53;
                        }
                    }
                    break;
                case AutoStationStep.Step53:
                    {
                        bool CylInPos = MainData.Input_右组装松夹原点.Value;
                        if (CylInPos && B5AssmblyTimer.DelayS(0.5))
                        {
                            Logic.SetOutPutOn(MainData.Output_右组装顶升动点阀);
                            Logic.SetOutPutOff(MainData.Output_右组装顶升原点阀);
                            g_AutoB5AssemblyStep = AutoStationStep.Step54;
                        }
                    }
                    break;
                case AutoStationStep.Step54:
                    {
                        bool CylInUpPos = MainData.Input_右组装顶升动点.Value;
                        if (CylInUpPos && B5AssmblyTimer.DelayS(0.5))
                        {
                            Logic.SetOutPutOn(MainData.Output_右组装松夹动点阀);
                            Logic.SetOutPutOff(MainData.Output_右组装松夹原点阀);
                            g_AutoB5AssemblyStep = AutoStationStep.Step55;
                        }
                    }
                    break;
                case AutoStationStep.Step55:
                    {
                        bool CylInPos = MainData.Input_右组装松夹动点.Value;
                        if (CylInPos && B5AssmblyTimer.DelayS(0.5))
                        {
                            Logic.SetOutPutOff(MainData.Output_右组装顶升动点阀);
                            Logic.SetOutPutOn(MainData.Output_右组装顶升原点阀);
                            g_AutoB5AssemblyStep = AutoStationStep.Step56;
                        }
                    }
                    break;
                case AutoStationStep.Step56:
                    {
                        bool CylInUpPos = MainData.Input_右组装顶升原点.Value;
                        if (CylInUpPos && MainData.RightAssembleZ.m_bNormalStop&& B5AssmblyTimer.DelayS(0.5))
                        {
                            Logic.SetOutPutOff(MainData.Output_右组装松夹动点阀);
                            Logic.SetOutPutOn(MainData.Output_右组装松夹原点阀);

                            Logic.SetOutPutOn(MainData.Output_右组装后盖松夹原点阀);
                            Logic.SetOutPutOff(MainData.Output_右组装后盖松夹动点阀);

                            g_AutoB5AssemblyStep = AutoStationStep.Step57;
                        }
                    }
                    break;
                case AutoStationStep.Step57:
                    {
                        bool CylInPos = MainData.Input_右组装松夹原点.Value && MainData.Input_右组装后盖松夹原点.Value;
                        if (CylInPos && B5AssmblyTimer.DelayS(0.5))
                        {
                            g_AutoB5AssemblyStep = AutoStationStep.Step58;
                        }
                    }
                    break;
                case AutoStationStep.Step58:
                    {
                        if (true)
                        {
                            Logic.SetOutPutOff(MainData.Output_右组装吸真空);
                            Logic.SetOutPutOff(MainData.Output_右组装破真空);
                            g_AutoB5AssemblyStep = AutoStationStep.Step59;
                        }
                    }
                    break;
                case AutoStationStep.Step59:
                    {
                        if (MainData.RightAssembleZ.m_bNormalStop && B5AssmblyTimer.DelayS(0.5))
                        {
                            MainData.RightAssembleZ.MoveAbsPosBaseAuto(BStaionPos.B5Assembly.WaitZ);
                            g_AutoB5AssemblyStep = AutoStationStep.Step70;
                        }
                    }
                    break;
                #endregion 
                case AutoStationStep.Step70:
                    {
                        TableB[5].Status = BStat.AssemblyDone;
                        g_AutoB5AssemblyStep = AutoStationStep.StepWait;
                    }
                    break;
            }
        }
        public static TimeDelay HomeB5TimeDelay = new TimeDelay();
        /// <summary>
        /// B5 底盖组装工位回零（模板同 HomeA1）：
        ///   Z 先抬起 → 其它轴（需要回原的回原 / 不需要的直接走 0）→ 气缸回原点 + 真空全关 → HomeDone
        /// </summary>
        public static void HomeB5()
        {
            switch (g_B5Home)
            {
                case StationHomeStep.Step0:     // Z 轴先抬起
                    {
                        if (MainData.RightAssembleZ.m_bStop)
                        {
                            //右组装Z：不需要回零，直接走0位（抬起）
                            MainData.RightAssembleZ.MoveAbsPosBaseManual(0);
                            g_B5Home = StationHomeStep.Step1;
                        }
                    }
                    break;
                case StationHomeStep.Step1:     // 等 Z 轴抬起到位
                    {
                        if (MainData.RightAssembleZ.m_bNormalStop)
                        {
                            g_B5Home = StationHomeStep.Step2;
                        }
                    }
                    break;
                case StationHomeStep.Step2:     // 其它轴动作：需要回原的回原，不需要回原的直接走0位
                    {
                        if (MainData.RightAssembleX.m_bStop && MainData.RightAssembleY.m_bStop && MainData.RightAssembleR.m_bStop)
                        {
                            //不需要回原的：直接走0位
                            MainData.RightAssembleX.MoveAbsPosBaseManual(0);
                            //需要回原的：回零
                            MainData.RightAssembleY.HomeMove();
                            MainData.RightAssembleR.HomeMove();

                            g_B5Home = StationHomeStep.Step3;
                        }
                    }
                    break;
                case StationHomeStep.Step3:     // 等回零/到位完成
                    {
                        bool HomeDone1 = MainData.RightAssembleX.m_bNormalStop;
                        bool HomeDone2 = MainData.RightAssembleY.CheckHomeDone() && MainData.RightAssembleR.CheckHomeDone();
                        if (HomeDone1 && HomeDone2)
                        {
                            MainData.RightAssembleR.SetPosition(0);
                            g_B5Home = StationHomeStep.Step4;
                        }
                     }
                    break;
                case StationHomeStep.Step4:     // 气缸回原点 + 真空全部关闭
                    {
                        MainData.DCyl_右组装顶升.CylMoveToM(false);      //右组装顶升：回原点
                        Logic.SetOutPutOff(MainData.Output_右组装吸真空);
                        Logic.SetOutPutOff(MainData.Output_右组装破真空);

                        g_B5Home = StationHomeStep.Step5;
                    }
                    break;
                case StationHomeStep.Step5:     // 气缸回原点 + 真空全部关闭
                    {
                        if (MainData.DCyl_右组装顶升.CheckCylinderStsO()&&HomeB5TimeDelay.DelayS(1))
                        {
                            MainData.DCyl_右组装松夹.CylMoveToM(false);      //右组装松夹：回原点（松开）
                            g_B5Home = StationHomeStep.Step6;
                        }
                    }
                    break;
                case StationHomeStep.Step6:     // 气缸回原点 + 真空全部关闭
                    {
                        if (MainData.DCyl_右组装松夹.CheckCylinderStsO() && HomeB5TimeDelay.DelayS(1))
                        {
                            MainData.DCyl_右组装后盖松夹.CylMoveToM(false);      //右组装松夹：回原点（松开）
                            g_B5Home = StationHomeStep.Step7;
                        }
                    }
                    break;
                case StationHomeStep.Step7:     // 气缸回原点 + 真空全部关闭
                    {
                        if (MainData.DCyl_右组装后盖松夹.CheckCylinderStsO() && HomeB5TimeDelay.DelayS(1))
                        {
                            g_B5Home = StationHomeStep.HomeDone;
                        }
                    }
                    break;
        
            }

        }





    }
}
