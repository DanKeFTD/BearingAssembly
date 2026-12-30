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
        /// A5 装镜头工位（状态 → 5）。
        /// </summary>
        public static void Logic_AutoA5Lens()
        {
            if (Logic.MachinePauseFlag) return;
            StationCost.Tick("A5组装", g_AutoA5LensStep);          // 工位耗时统计(每拍一行)

            VisionAbstract InspectUp = MainData.AG2PutUpCamDeal.ToolList[0];
            VisionAbstract InspectDown = MainData.AG2PutDownCamDeal.ToolList[0];

            switch (g_AutoA5LensStep)
            {
                case AutoStationStep.StepWait:
                    break;
                case AutoStationStep.Step0:
                    {
                        if (StationGate(TableA[5], 5, ref g_AutoA5LensStep) != StationGateResult.Work)
                            break;
                        g_AutoA5LensStep = AutoStationStep.Step1;
                    }
                    break;
                case AutoStationStep.Step1:
                    {
                        if (true)
                        {
                            MainData.DCyl_左组装旋转.CylMoveToM(false);  //原点是立起来
                            g_AutoA5LensStep = AutoStationStep.Step2;

                        }
                    }
                    break;
                #region 转盘穴位取G2镜头
                case AutoStationStep.Step2:
                    {
                        if (MainData.DCyl_左组装旋转.CheckCylinderStsO()&&MainData.LeftAssembleX.m_bNormalStop && MainData.LeftAssembleY.m_bNormalStop) //判断Z轴以及，气缸
                        {
                            MainData.LeftAssembleX.MoveAbsPosBaseAuto(AStaionPos.A5Lens.PickX);
                            MainData.LeftAssembleY.MoveAbsPosBaseAuto(AStaionPos.A5Lens.PickWaitY);
                            g_AutoA5LensStep = AutoStationStep.Step3;
                        }
                    }
                    break;
                case AutoStationStep.Step3:
                    {
                        if (MainData.LeftAssembleX.m_bNormalStop && MainData.LeftAssembleY.m_bNormalStop && MainData.LeftAssembleZ.m_bNormalStop && A5LensAttachTime.DelayS(0.2))
                        {
                            MainData.LeftAssembleZ.MoveAbsPosBaseAuto(AStaionPos.A5Lens.PickZ);
                            g_AutoA5LensStep = AutoStationStep.Step4;
                        }
                    }
                    break;
                case AutoStationStep.Step4:
                    {
                        if (MainData.LeftAssembleZ.m_bNormalStop && MainData.LeftAssembleY.m_bNormalStop && A5LensAttachTime.DelayS(0.2))
                        {
                            MainData.LeftAssembleY.MoveAbsPosBaseAuto(AStaionPos.A5Lens.PickY);
                            g_AutoA5LensStep = AutoStationStep.Step5;
                        }
                    }
                    break;
                case AutoStationStep.Step5:
                    {
                        if (MainData.LeftAssembleY.m_bNormalStop && A5LensAttachTime.DelayS(0.2))
                        {
                            Logic.SetOutPutOn(MainData.Output_左组装吸真空);
                            Logic.SetOutPutOff(MainData.Output_左组装破真空);
                            g_AutoA5LensStep = AutoStationStep.Step6;
                        }
                    }
                    break;
                case AutoStationStep.Step6:
                    {
                        if (A5LensAttachTime.DelayS(0.4))
                        {
                            MainData.DCyl_左组装松夹.CylMoveToM(true);
                            g_AutoA5LensStep = AutoStationStep.Step7;
                        }
                    }
                    break;
                case AutoStationStep.Step7:
                    {
                        if (MainData.DCyl_左组装松夹.CheckCylinderStsM() && MainData.LeftAssembleZ.m_bNormalStop && A5LensAttachTime.DelayS(0.4))
                        {
                            MainData.LeftAssembleZ.MoveAbsPosBaseAuto(AStaionPos.A5Lens.WaitZ);
                            g_AutoA5LensStep = AutoStationStep.Step8;
                        }
                    }
                    break;
                case AutoStationStep.Step8:
                    {
                        if (MainData.LeftAssembleZ.m_bNormalStop)
                        {
                            MainData.DCyl_左组装松夹.CylMoveToM(false);
                            MainData.DCyl_左组装旋转.CylMoveToM(true);
                            g_AutoA5LensStep = AutoStationStep.Step9;

                        }
                    }
                    break;
                #endregion
                #region 上方相机拍照外壳
                case AutoStationStep.Step9:
                    {
                        bool CylInpos = MainData.Input_左组装松夹原点.Value && MainData.DCyl_左组装旋转.CheckCylinderStsM();
                        if (MainData.LeftAssembleX.m_bNormalStop && MainData.LeftAssembleY.m_bNormalStop && CylInpos && A5LensAttachTime.DelayS(0.2))
                        {
                            MainData.LeftAssembleX.MoveAbsPosBaseAuto(AStaionPos.A5Lens.UpPhotoX);
                            MainData.LeftAssembleY.MoveAbsPosBaseAuto(AStaionPos.A5Lens.UpPhotoY);
                            g_AutoA5LensStep = AutoStationStep.Step10;
                        }
                    }
                    break;
                case AutoStationStep.Step10:
                    {
                        if (MainData.LeftAssembleX.m_bNormalStop && MainData.LeftAssembleY.m_bNormalStop && MainData.LeftAssembleZ.m_bNormalStop)
                        {
                            MainData.LeftAssembleZ.MoveAbsPosBaseAuto(AStaionPos.A5Lens.UpPhotoZ);
                            g_AutoA5LensStep = AutoStationStep.Step11;
                        }
                    }
                    break;
                case AutoStationStep.Step11:
                    {
                        if (MainData.LeftAssembleZ.m_bNormalStop && A5LensAttachTime.DelayS(0.2))
                        {
                            //上方相机开始定位拍照
                            InspectUp.ResetALgo();
                            MainData.SsetSingleCamPara(MainData.AG2PutUpCam, InspectUp.CamPara);
                            MainData.AG2PutUpCam.SoftTrigger();
                            g_AutoA5LensStep = AutoStationStep.Step12;

                        }
                    }
                    break;
                case AutoStationStep.Step12:
                    {
                        if (InspectUp.AlgoDone && InspectUp.AlgoOK)
                        {
                            MainData.AttachG2.UpPhotoX = AStaionPos.A5Lens.UpPhotoX;
                            MainData.AttachG2.UpPhotoY = AStaionPos.A5Lens.UpPhotoY;

                            MainData.AttachG2.UpImageX = InspectUp.AlgoReasult.Col[0];
                            MainData.AttachG2.UpImageY = InspectUp.AlgoReasult.Row[0];
                            MainData.AttachG2.UpImageR = InspectUp.AlgoReasult.ResultDeg[0];

                            g_AutoA5LensStep = AutoStationStep.Step20;
                        }
                        else if (InspectUp.AlgoDone && !InspectUp.AlgoOK)
                        {
                            AlarmManager.AddAlarm($"G2镜头组装上相机NG", level: 1, source: $"G2镜头组装模块");
                            //g_AutoA5LensStep = AutoStationStep.Step30;
                        }
                    }
                    break;
                #endregion
                #region  下相机拍照
                case AutoStationStep.Step20:
                    {
                        if (MainData.DCyl_左组装旋转.CheckCylinderStsM()&&MainData.LeftAssembleX.m_bNormalStop && MainData.LeftAssembleX.m_bNormalStop && MainData.LeftAssembleY.m_bNormalStop && A5LensAttachTime.DelayS(0.2))
                        {
                            MainData.LeftAssembleX.MoveAbsPosBaseAuto(AStaionPos.A5Lens.DownPhotoX);
                            MainData.LeftAssembleY.MoveAbsPosBaseAuto(AStaionPos.A5Lens.DownPhotoY);
                            g_AutoA5LensStep = AutoStationStep.Step21;
                        }
                    }
                    break;
                case AutoStationStep.Step21:
                    {
                        if (MainData.LeftAssembleX.m_bNormalStop && MainData.LeftAssembleY.m_bNormalStop && MainData.LeftAssembleZ.m_bNormalStop && A5LensAttachTime.DelayS(0.2))
                        {
                            MainData.LeftAssembleZ.MoveAbsPosBaseAuto(AStaionPos.A5Lens.DownPhotoZ);
                            g_AutoA5LensStep = AutoStationStep.Step22;
                        }
                    }
                    break;
                case AutoStationStep.Step22:
                    {
                        if (MainData.LeftAssembleZ.m_bNormalStop && A5LensAttachTime.DelayS(0.2))
                        {
                            InspectDown.ResetALgo();
                            MainData.SsetSingleCamPara(MainData.AG2PutDownCam, InspectDown.CamPara);
                            MainData.AG2PutDownCam.SoftTrigger();
                            g_AutoA5LensStep = AutoStationStep.Step23;
                        }
                    }
                    break;
                case AutoStationStep.Step23:
                    {
                        if (InspectDown.AlgoDone && InspectDown.AlgoOK)
                        {
                            MainData.AttachG2.DownPhotoX = AStaionPos.A5Lens.DownPhotoX;
                            MainData.AttachG2.DownPhotoY = AStaionPos.A5Lens.DownPhotoY;

                            MainData.AttachG2.DownImageX = InspectDown.AlgoReasult.Col[0];
                            MainData.AttachG2.DownImageY = InspectDown.AlgoReasult.Row[0];
                            MainData.AttachG2.DownImageR = InspectDown.AlgoReasult.ResultDeg[0];

                            MainData.AttachG2.UpScale = MainData.AG2PutUpCam.dScale;
                            MainData.AttachG2.DownScale = MainData.AG2PutDownCam.dScale;

                            MainData.AttachG2.UpDownRalte = MainData.AG2AttachUpDonwPara;

                            MainData.AttachG2.FindPutPos();  
                            //===== 2026-12-21 修改：把占位注释“//log输出”替换为正式放料位置日志（视觉计算 + A5 放料补偿）=====
                            Logger.GetInstance().Info($"A5组装 G2放料定位  {MainData.AttachG2.m_Name}  "
                                + $"上方图像:({MainData.AttachG2.UpImageX:F3},{MainData.AttachG2.UpImageY:F3})  上拍照位:({MainData.AttachG2.UpPhotoX:F3},{MainData.AttachG2.UpPhotoY:F3})  上视偏差:({MainData.AttachG2.UpWorldDX:F3},{MainData.AttachG2.UpWorldDY:F3})  "
                                + $"下方图像:({MainData.AttachG2.DownImageX:F3},{MainData.AttachG2.DownImageY:F3})  下拍照位:({MainData.AttachG2.DownPhotoX:F3},{MainData.AttachG2.DownPhotoY:F3})  下视偏差:({MainData.AttachG2.DownWorldDX:F3},{MainData.AttachG2.DownWorldDY:F3})  "
                                + $"【放料位置(X-Y):({MainData.AttachG2.OutTaregtX + AStaionPos.A5Lens.PutOffsetX:F3},{MainData.AttachG2.OutTaregtY + AStaionPos.A5Lens.PutOffsetY:F3})】  "
                                + $"视觉计算:({MainData.AttachG2.OutTaregtX:F3},{MainData.AttachG2.OutTaregtY:F3})  放料补偿:({AStaionPos.A5Lens.PutOffsetX:F3},{AStaionPos.A5Lens.PutOffsetY:F3})");

                            g_AutoA5LensStep = AutoStationStep.Step30;
                        }
                        else if (InspectDown.AlgoDone && !InspectDown.AlgoOK)
                        {
                            AlarmManager.AddAlarm($"G2镜头组装下相机NG", level: 1, source: $"G2镜头组装模块");
                        }
                    }
                    break;
                #endregion]
                #region  G2镜头组装在外壳内部
                case AutoStationStep.Step30:
                    {
                        if (MainData.LeftAssembleX.m_bNormalStop && MainData.LeftAssembleY.m_bNormalStop && MainData.LeftAssembleZ.m_bNormalStop)
                        {
                            MainData.LeftAssembleZ.MoveAbsPosBaseAuto(AStaionPos.A5Lens.WaitZ);
                            g_AutoA5LensStep = AutoStationStep.Step31;
                        }
                    }
                    break;
                case AutoStationStep.Step31:
                    {
                        if (MainData.LeftAssembleX.m_bNormalStop && MainData.LeftAssembleY.m_bNormalStop && MainData.LeftAssembleZ.m_bNormalStop)
                        {
                            MainData.LeftAssembleX.MoveAbsPosBaseAuto(MainData.AttachG2.OutTaregtX+AStaionPos.A5Lens.PutOffsetX);
                            MainData.LeftAssembleY.MoveAbsPosBaseAuto(MainData.AttachG2.OutTaregtY+AStaionPos.A5Lens.PutOffsetY);

                            g_AutoA5LensStep = AutoStationStep.Step32;
                        }
                    }
                    break;
                case AutoStationStep.Step32:
                    {
                        if (MainData.LeftAssembleX.m_bNormalStop && MainData.LeftAssembleY.m_bNormalStop && MainData.LeftAssembleZ.m_bNormalStop && A5LensAttachTime.DelayS(0.2))
                        {
                            MainData.LeftAssembleZ.MoveAbsPosBaseAuto(AStaionPos.A5Lens.PutZ);
                            g_AutoA5LensStep = AutoStationStep.Step33;
                        }
                    }
                    break;
                case AutoStationStep.Step33:
                    {
                        if (MainData.LeftAssembleZ.m_bNormalStop && A5LensAttachTime.DelayS(0.2))
                        {
                            Logic.SetOutPutOff(MainData.Output_左组装吸真空);
                            Logic.SetOutPutOn(MainData.Output_左组装破真空);
                            g_AutoA5LensStep = AutoStationStep.Step34;
                        }
                    }
                    break;
                case AutoStationStep.Step34:
                    {
                        if (MainData.LeftAssembleZ.m_bNormalStop && A5LensAttachTime.DelayS(0.4))
                        {
                            Logic.SetOutPutOff(MainData.Output_左组装破真空);
                            g_AutoA5LensStep = AutoStationStep.Step35;
                        }
                    }
                    break;
                case AutoStationStep.Step35:
                    {
                        if (MainData.LeftAssembleZ.m_bNormalStop)
                        {
                            MainData.LeftAssembleZ.MoveAbsPosBaseAuto(AStaionPos.A5Lens.WaitZ);
                            g_AutoA5LensStep = AutoStationStep.Step36;
                        }
                    }
                    break;
                case AutoStationStep.Step36:
                    {
                        if (MainData.LeftAssembleZ.m_bNormalStop)
                        {
                            MainData.DCyl_左组装旋转.CylMoveToM(false);
                            g_AutoA5LensStep = AutoStationStep.Step37;
                        }
                    }
                    break;
                case AutoStationStep.Step37:
                    {
                        bool CylInpos = MainData.DCyl_左组装松夹.CheckCylinderStsO() && MainData.DCyl_左组装旋转.CheckCylinderStsO();
                        if (CylInpos)
                        {
                            g_AutoA5LensStep = AutoStationStep.Step40;
                        }
                    }
                    break;
                #endregion
                case AutoStationStep.Step40:     // TODO: 放入 + 确认
                    {
                        // TODO: TableA[5].A_LensOK = 结果; if (!OK) TableA[5].NG = true;
                        TableA[5].Status = AStat.LensDone;
                        g_AutoA5LensStep = AutoStationStep.StepWait;
                    }
                    break;
            }
        }

        /// <summary>
        /// A5 G2镜头组装工位回零（模板同 HomeA1）：
        ///   Z 先抬起 → 其它轴（需要回原的回原 / 不需要的直接走 0）→ 气缸回原点 + 真空全关 → HomeDone
        /// </summary>
        public static void HomeA5()
        {
            switch (g_A5Home)
            {
                case StationHomeStep.Step0:     // Z 轴先抬起
                    {
                        if (MainData.LeftAssembleZ.m_bStop)
                        {
                            //左组装Z：不需要回零，直接走0位（抬起）
                            MainData.LeftAssembleZ.MoveAbsPosBaseManual(0);
                            g_A5Home = StationHomeStep.Step1;
                        }
                    }
                    break;
                case StationHomeStep.Step1:     // 等 Z 轴抬起到位
                    {
                        if (MainData.LeftAssembleZ.m_bNormalStop)
                        {
                            g_A5Home = StationHomeStep.Step2;
                        }
                    }
                    break;
                case StationHomeStep.Step2:     // 其它轴动作：需要回原的回原，不需要回原的直接走0位
                    {
                        if (MainData.LeftAssembleX.m_bStop && MainData.LeftAssembleY.m_bStop)
                        {
                            //不需要回原的：直接走0位
                            MainData.LeftAssembleX.MoveAbsPosBaseManual(0);
                            //需要回原的：回零
                            MainData.LeftAssembleY.HomeMove();
                            g_A5Home = StationHomeStep.Step3;
                        }
                    }
                    break;
                case StationHomeStep.Step3:     // 等回零/到位完成
                    {
                        bool HomeDone1 = MainData.LeftAssembleX.m_bNormalStop;
                        bool HomeDone2 = MainData.LeftAssembleY.CheckHomeDone();
                        if (HomeDone1 && HomeDone2)
                        {
                            g_A5Home = StationHomeStep.Step4;
                        }
                    }
                    break;
                case StationHomeStep.Step4:     // 气缸回原点 + 真空全关
                    {
                        MainData.DCyl_左组装松夹.CylMoveToM(false);      //左组装松夹：回原点（松开）
                        MainData.DCyl_左组装旋转.CylMoveToM(false);      //左组装旋转：回原点

                        Logic.SetOutPutOff(MainData.Output_左组装吸真空);
                        Logic.SetOutPutOff(MainData.Output_左组装破真空);

                        g_A5Home = StationHomeStep.Step5;
                    }
                    break;
                case StationHomeStep.Step5:     // 气缸回原点 + 真空全关
                    {

                        if (MainData.DCyl_左组装松夹.CheckCylinderStsO() && MainData.DCyl_左组装旋转.CheckCylinderStsO())
                        {
                            g_A5Home = StationHomeStep.HomeDone;
                        }
                       
                    }
                    break;
            }


        }

    }
}
