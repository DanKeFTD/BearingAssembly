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
        /// B4 装珠工位（状态 → 4），本文件有两个自动流程：
        ///   ① Logic_AutoB4Ball()     ：珠子上料盘取珠 → 供料复检 → 引导相机拍照定位 → 装珠 → 装后检测 → 置 BallDone
        ///   ② Logic_AutoB4FeedBall() ：珠子供料器供珠（气缸下降取珠 → 相机检测供料是否成功 → NG 重试/抛料）
        /// </summary>
        public static void Logic_AutoB4Ball()
        {
            if (Logic.MachinePauseFlag) return;
            StationCost.Tick("B4装珠", g_AutoB4BallStep);          // 工位耗时统计(每拍一行)

            VisionAbstract InspectPickBallCheck = MainData.BBallFeedCheckCamDeal.ToolList[1];   // 珠子取料后检测
            VisionAbstract InspectBallPut = MainData.BBallPutCheckCamDeal.ToolList[0];          // 装珠子检引导
            VisionAbstract InspectBallPucCheck = MainData.BBallPutCheckCamDeal.ToolList[1];     // 装珠后检测

            switch (g_AutoB4BallStep)
            {
                case AutoStationStep.StepWait:
                    break;
                case AutoStationStep.Step0:
                    {
                        if (StationGate(TableB[4], 4, ref g_AutoB4BallStep) != StationGateResult.Work)
                        {
                            break;
                        }
                        g_AutoB4BallStep = AutoStationStep.Step1;
                    }
                    break;
                case AutoStationStep.Step1:     // TODO: 取珠 → 放入
                    {
                        if (Memory.B4BallFeedDone)
                        {
                            g_AutoB4BallStep = AutoStationStep.Step2;
                        }
                    }
                    break;
                #region 珠子上料盘取料
                case AutoStationStep.Step2:
                    {
                        if (MainData.RightBallX.m_bNormalStop && MainData.RightBallZ.m_bNormalStop)
                        {
                            MainData.RightBallX.MoveAbsPosBaseAuto(BStaionPos.B4Ball.PickX);
                            g_AutoB4BallStep = AutoStationStep.Step3;
                        }
                    }
                    break;
                case AutoStationStep.Step3:
                    {
                        if (MainData.RightBallX.m_bNormalStop && MainData.RightBallZ.m_bNormalStop && B4BallAttachTimer.DelayS(0.3))
                        {
                            MainData.RightBallZ.MoveAbsPosBaseAuto(BStaionPos.B4Ball.PickZ);
                            g_AutoB4BallStep = AutoStationStep.Step4;
                        }
                    }
                    break;
                case AutoStationStep.Step4:
                    {
                        if (MainData.RightBallX.m_bNormalStop && MainData.RightBallZ.m_bNormalStop && B4BallAttachTimer.DelayS(0.2))
                        {
                            Logic.SetOutPutOn(MainData.Output_右装珠上吸真空);
                            Logic.SetOutPutOff(MainData.Output_右装珠上破真空);

                            Logic.SetOutPutOff(MainData.Output_右装珠下吸真空);
                            Logic.SetOutPutOff(MainData.Output_右装珠下破真空);

                            g_AutoB4BallStep = AutoStationStep.Step5;
                        }
                    }
                    break;
                case AutoStationStep.Step5:
                    {
                        if (MainData.RightBallX.m_bNormalStop && MainData.RightBallZ.m_bNormalStop && B4BallAttachTimer.DelayS(0.3))
                        {
                            MainData.RightBallZ.MoveAbsPosBaseAuto(BStaionPos.B4Ball.WaitZ);
                            g_AutoB4BallStep = AutoStationStep.Step6;
                        }
                    }
                    break;
                case AutoStationStep.Step6:
                    {
                        if (MainData.RightBallX.m_bNormalStop && MainData.RightBallZ.m_bNormalStop)
                        {
                            MainData.RightBallX.MoveAbsPosBaseAuto(BStaionPos.B4Ball.FeedPhotoAvoidX);
                            g_AutoB4BallStep = AutoStationStep.Step7;
                        }
                    }
                    break;
                #endregion

                #region 2、复检供料器的料是否取完
                case AutoStationStep.Step7:
                    {
                        if (MainData.RightBallX.m_bNormalStop && MainData.RightBallZ.m_bNormalStop && B4BallAttachTimer.DelayS(0.3))
                        {
                            InspectPickBallCheck.ResetALgo();
                            MainData.SsetSingleCamPara(MainData.BBallFeedCheckCam, InspectPickBallCheck.CamPara);
                            MainData.BBallFeedCheckCam.SoftTrigger();
                            g_AutoB4BallStep = AutoStationStep.Step8;
                        }
                    }
                    break;
                case AutoStationStep.Step8:
                    {
                        if (InspectPickBallCheck.AlgoDone && InspectPickBallCheck.AlgoOK)
                        {
                            Memory.B4BallFeedDone = false;   //继续供料
                            g_AutoB4BallStep = AutoStationStep.Step10;
                        }
                        else if (InspectPickBallCheck.AlgoDone && !InspectPickBallCheck.AlgoOK)
                        {
                            //if (Memory.A4BallFeedNGCont > 5)
                            //{
                            AlarmManager.AddAlarm($"B4珠子是否取完料检测报警", level: 2, source: $"B4珠子取料模块");
                            //}
                            g_AutoB4BallStep = AutoStationStep.Step20;
                        }
                    }
                    break;
                #endregion
                #region 3、开始引导相机拍照
                case AutoStationStep.Step10:
                    {
                        if (MainData.RightBallX.m_bNormalStop && MainData.RightBallZ.m_bNormalStop)
                        {
                            MainData.RightBallX.MoveAbsPosBaseAuto(BStaionPos.B4Ball.GuidPhotoX);
                            g_AutoB4BallStep = AutoStationStep.Step11;
                        }
                    }
                    break;
                case AutoStationStep.Step11:
                    {
                        if (MainData.RightBallX.m_bNormalStop && MainData.RightBallZ.m_bNormalStop && B4BallAttachTimer.DelayS(0.3))
                        {
                            MainData.RightBallZ.MoveAbsPosBaseAuto(BStaionPos.B4Ball.GuidPhotoZ);
                            g_AutoB4BallStep = AutoStationStep.Step12;
                        }
                    }
                    break;

                case AutoStationStep.Step12:
                    {
                        if (MainData.RightBallZ.m_bNormalStop && B4BallAttachTimer.DelayS(0.3))
                        {
                            InspectBallPut.ResetALgo();
                            MainData.SsetSingleCamPara(MainData.BBallPutCheckCam, InspectBallPut.CamPara);
                            MainData.BBallPutCheckCam.SoftTrigger();
                            g_AutoB4BallStep = AutoStationStep.Step13;
                        }
                    }
                    break;
                case AutoStationStep.Step13:
                    {
                        if (InspectBallPut.AlgoDone && InspectBallPut.AlgoOK)
                        {
                            g_AutoB4BallStep = AutoStationStep.Step14;
                        }
                        else if (InspectBallPut.AlgoDone && !InspectBallPut.AlgoOK)
                        {
                            AlarmManager.AddAlarm($"B4珠子放料引导相机报警", level: 2, source: $"B4珠子放料模块");
                            g_AutoB4BallStep = AutoStationStep.Step40;
                        }
                    }
                    break;
                case AutoStationStep.Step14:
                    {
                        if (MainData.RightBallX.m_bNormalStop && MainData.RightBallZ.m_bNormalStop && B4BallAttachTimer.DelayS(0.3))
                        {
                            MainData.RightBallZ.MoveAbsPosBaseAuto(BStaionPos.B4Ball.WaitZ);
                            g_AutoB4BallStep = AutoStationStep.Step15;
                        }
                    }
                    break;
                case AutoStationStep.Step15:
                    {
                        if (MainData.RightBallX.m_bNormalStop && MainData.RightBallZ.m_bNormalStop && B4BallAttachTimer.DelayS(0.3))
                        {
                            g_AutoB4BallStep = AutoStationStep.Step20;
                        }
                    }
                    break;
                #endregion
                #region 3、开始装珠子
                case AutoStationStep.Step20:
                    {
                        if (MainData.RightBallX.m_bNormalStop && MainData.RightBallZ.m_bNormalStop)
                        {
                            double TargetX = BStaionPos.B4Ball.PutX + InspectBallPut.AlgoReasult.ResultDX[0];
                            Logger.GetInstance().Info($"B4装珠子 放料定位  【放料位置(X):({TargetX:F3})】  基准PutX:{BStaionPos.B4Ball.PutX:F3}  视觉偏差DX:{InspectBallPut.AlgoReasult.ResultDX[0]:F3}  图像坐标:({InspectBallPut.AlgoReasult.Col[0]:F3},{InspectBallPut.AlgoReasult.Row[0]:F3})");
                            MainData.RightBallX.MoveAbsPosBaseAuto(TargetX);
                            g_AutoB4BallStep = AutoStationStep.Step21;
                        }
                    }
                    break;
                case AutoStationStep.Step21:
                    {
                        if (MainData.RightBallX.m_bNormalStop && MainData.RightBallZ.m_bNormalStop && B4BallAttachTimer.DelayS(0.3))
                        {
                            MainData.RightBallZ.MoveAbsPosBaseAuto(BStaionPos.B4Ball.PutZ);
                            g_AutoB4BallStep = AutoStationStep.Step22;
                        }
                    }
                    break;
                case AutoStationStep.Step22:
                    {
                        if (MainData.RightBallZ.m_bNormalStop && B4BallAttachTimer.DelayS(0.3))
                        {
                            Logic.SetOutPutOff(MainData.Output_右装珠上吸真空);
                            Logic.SetOutPutOn(MainData.Output_右装珠上破真空);
                            g_AutoB4BallStep = AutoStationStep.Step23;
                        }
                    }
                    break;
                case AutoStationStep.Step23:
                    {
                        if (MainData.RightBallZ.m_bNormalStop && B4BallAttachTimer.DelayS(0.5))
                        {
                            Logic.SetOutPutOff(MainData.Output_右装珠上破真空);
                            g_AutoB4BallStep = AutoStationStep.Step24;
                        }
                    }
                    break;
                case AutoStationStep.Step24:
                    {
                        if (MainData.RightBallZ.m_bNormalStop && B4BallAttachTimer.DelayS(0.2))
                        {
                            MainData.RightBallZ.MoveAbsPosBaseAuto(BStaionPos.B4Ball.WaitZ);
                            g_AutoB4BallStep = AutoStationStep.Step30;
                        }
                    }
                    break;
                #endregion
                #region 4、珠子装后检测是否OK
                case AutoStationStep.Step30:
                    {
                        if (MainData.RightBallZ.m_bNormalStop && MainData.RightBallX.m_bNormalStop)
                        {
                            MainData.RightBallX.MoveAbsPosBaseAuto(BStaionPos.B4Ball.CheckPhotoX);
                            g_AutoB4BallStep = AutoStationStep.Step31;
                        }
                    }
                    break;
                case AutoStationStep.Step31:
                    {
                        if (MainData.RightBallZ.m_bNormalStop && MainData.RightBallX.m_bNormalStop && B4BallAttachTimer.DelayS(0.2))
                        {
                            InspectBallPucCheck.ResetALgo();
                            MainData.SsetSingleCamPara(MainData.BBallPutCheckCam, InspectBallPucCheck.CamPara);
                            MainData.BBallPutCheckCam.SoftTrigger();
                            g_AutoB4BallStep = AutoStationStep.Step32;
                        }
                    }
                    break;
                case AutoStationStep.Step32:
                    {
                        if (InspectBallPucCheck.AlgoDone && InspectBallPucCheck.AlgoOK)
                        {
                            TableB[4].B_BallOK = true;
                            g_AutoB4BallStep = AutoStationStep.Step50;
                        }
                        else if (InspectBallPucCheck.AlgoDone && !InspectBallPucCheck.AlgoOK)
                        {
                            TableB[4].NG = true;
                            AlarmManager.AddAlarm($"B4珠子装后检测报警", level: 1, source: $"B4珠子组装模块");
                            g_AutoB4BallStep = AutoStationStep.Step50;
                        }
                    }

                    break;
                #endregion
                #region 2==>>1 复检供料器取料NG(没有全部取完)
                case AutoStationStep.Step40:
                    {
                        if (MainData.RightBallZ.m_bNormalStop && MainData.RightBallX.m_bNormalStop)
                        {
                            g_AutoB4BallStep = AutoStationStep.Step20;
                        }
                    }
                    break;
                case AutoStationStep.Step41:
                    {
                        if (MainData.RightBallZ.m_bNormalStop && MainData.RightBallX.m_bNormalStop)
                        {
                            Logic.SetOutPutOff(MainData.Output_右装珠上吸真空);
                            Logic.SetOutPutOn(MainData.Output_右装珠上破真空);
                            g_AutoB4BallStep = AutoStationStep.Step22;
                        }
                    }
                    break;
                case AutoStationStep.Step42:
                    {
                        if (B4BallAttachTimer.DelayS(0.5))
                        {
                            Logic.SetOutPutOff(MainData.Output_右装珠上破真空);
                            g_AutoB4BallStep = AutoStationStep.Step23;
                        }
                    }
                    break;
                case AutoStationStep.Step43:
                    {
                        if (MainData.RightBallZ.m_bNormalStop && MainData.RightBallX.m_bNormalStop)
                        {
                            MainData.RightBallX.MoveAbsPosBaseAuto(BStaionPos.B4Ball.FeedPhotoAvoidX);

                            Memory.B4BallFeedDone = false;
                            g_AutoB4BallStep = AutoStationStep.Step24;
                        }
                    }
                    break;
                case AutoStationStep.Step44:
                    {
                        if (MainData.RightBallZ.m_bNormalStop && MainData.RightBallX.m_bNormalStop)
                        {
                            g_AutoB4BallStep = AutoStationStep.Step1;  //重新等待上料完成信号
                        }
                    }
                    break;
                #endregion


                case AutoStationStep.Step50:
                    {
                        if (MainData.RightBallX.m_bNormalStop && MainData.RightBallZ.m_bNormalStop)
                        {
                            MainData.RightBallX.MoveAbsPosBaseAuto(BStaionPos.B4Ball.FeedPhotoAvoidX);
                            TableB[4].Status = BStat.BallDone;
                            g_AutoB4BallStep = AutoStationStep.StepWait;
                        }
                      
                    }
                    break;
            }
        }
        /// <summary>
        /// 珠子自动供料流程（供料器侧）：气缸下降取珠 → 相机检测供料是否成功 → NG 处理（重试/抛料）。
        /// 抓珠 X 轴只在"不挡供料检测相机"的一侧（当前位置与目标位置都 &lt; FeedPhotoAvoidX）才允许动作，
        /// 已经走到会挡相机的位置就原地停手，等 A4/B4 装珠流程把它挪开。
        /// </summary>
        public static void Logic_AutoB4FeedBall()
        {
            bool SafePhotoPos = MainData.RightBallX.m_NowPosMm > BStaionPos.B4Ball.FeedPhotoAvoidX - 0.5 ||
                                        MainData.RightBallX.m_TarPosMm > BStaionPos.B4Ball.FeedPhotoAvoidX - 0.5;
            if (Logic.MachinePauseFlag || !SafePhotoPos) return;
            VisionAbstract InspectFeedCheck = MainData.BBallFeedCheckCamDeal.ToolList[0];
            switch (g_AutoB4FeedBallStep)
            {
                case AutoFeedBallStep.Step0:
                    {
                        if (!Memory.B4BallFeedDone)
                        {
                            g_AutoB4FeedBallStep = AutoFeedBallStep.Step1;
                        }
                    }
                    break;
                #region 1、气缸下降获取珠子
                case AutoFeedBallStep.Step1:
                    if (true)
                    {
                        Logic.SetOutPutOn(MainData.Output_右供珠上下原点阀);
                        Logic.SetOutPutOff(MainData.Output_右供珠上下动点阀);
                        g_AutoB4FeedBallStep = AutoFeedBallStep.Step2;
                    }
                    break;
                case AutoFeedBallStep.Step2:
                    if (MainData.Input_右供珠上下原点.Value && B4FeedBallTimer.DelayS(0.5))
                    {
                        Logic.SetOutPutOn(MainData.Output_右装珠下吸真空);
                        Logic.SetOutPutOff(MainData.Output_右装珠下破真空);
                        g_AutoB4FeedBallStep = AutoFeedBallStep.Step3;
                    }
                    break;
                case AutoFeedBallStep.Step3:
                    if (B4FeedBallTimer.DelayS(0.5))
                    {
                        Logic.SetOutPutOff(MainData.Output_右供珠上下原点阀);
                        Logic.SetOutPutOn(MainData.Output_右供珠上下动点阀);
                        g_AutoB4FeedBallStep = AutoFeedBallStep.Step3_1;
                    }
                    break;
                case AutoFeedBallStep.Step3_1:
                    if (MainData.Input_右供珠上下动点.Value && B4FeedBallTimer.DelayS(0.2))
                    {
                        Logic.SetOutPutOn(MainData.Output_右供珠吹气);
                        g_AutoB4FeedBallStep = AutoFeedBallStep.Step3_2;
                    }
                    break;
                case AutoFeedBallStep.Step3_2:
                    if (MainData.Input_右供珠上下动点.Value && B4FeedBallTimer.DelayS(0.2))
                    {
                        Logic.SetOutPutOff(MainData.Output_右供珠吹气);
                        g_AutoB4FeedBallStep = AutoFeedBallStep.Step4;
                    }
                    break;
                #endregion
                #region 2、相机检测供料是否成功
                case AutoFeedBallStep.Step4:

                    if (MainData.Input_右供珠上下动点.Value && B4FeedBallTimer.DelayS(0.2))
                    {
                        InspectFeedCheck.ResetALgo();
                        MainData.SsetSingleCamPara(MainData.BBallFeedCheckCam, InspectFeedCheck.CamPara);
                        MainData.BBallFeedCheckCam.SoftTrigger();
                        g_AutoB4FeedBallStep = AutoFeedBallStep.Step5;
                    }
                    break;
                case AutoFeedBallStep.Step5:
                    if (InspectFeedCheck.AlgoDone && InspectFeedCheck.AlgoOK)
                    {
                        Memory.B4BallFeedNGCont = 0;
                        Memory.B4BallFeedDone = true;
                        g_AutoB4FeedBallStep = AutoFeedBallStep.Step0;
                    }
                    else if (InspectFeedCheck.AlgoDone && !InspectFeedCheck.AlgoOK)
                    {
                        Memory.B4BallFeedNGCont++;
                        if (Memory.B4BallFeedNGCont > 5)
                        {
                            AlarmManager.AddAlarm($"B4珠子供料多次NG报警", level: 1, source: $"B4珠子供料模块");  //多次拍照
                        }
                        g_AutoB4FeedBallStep = AutoFeedBallStep.Step20;
                    }
                    break;
                #endregion
                #region 3、珠子供料NG处理
                case AutoFeedBallStep.Step20:
                    if (true)
                    {
                        Logic.SetOutPutOff(MainData.Output_右装珠下吸真空);
                        Logic.SetOutPutOn(MainData.Output_右装珠下破真空);
                        g_AutoB4FeedBallStep = AutoFeedBallStep.Step21;
                    }
                    break;
                case AutoFeedBallStep.Step21:
                    {
                        if (B4FeedBallTimer.DelayS(0.5))
                        {
                            Logic.SetOutPutOff(MainData.Output_右装珠下破真空);
                            g_AutoB4FeedBallStep = AutoFeedBallStep.Step1; //返回继续供料
                        }
                    }
                    break;
                    #endregion
            }


        }


        /// <summary>
        /// B4 装珠工位回零（模板同 HomeA1）：
        ///   Z 先抬起 → 其它轴（需要回原的回原 / 不需要的直接走 0）→ 气缸回原点 + 真空全关 → HomeDone
        /// </summary>
        public static void HomeB4()
        {
            switch (g_B4Home)
            {
                case StationHomeStep.Step0:     // Z 轴先抬起
                    {
                        if (MainData.RightBallZ.m_bStop)
                        {
                            //右装珠Z：需要回零，先回零（回零方向按轴参数设置，应为安全抬起方向）
                            MainData.RightBallZ.HomeMove();
                            g_B4Home = StationHomeStep.Step1;
                        }
                    }
                    break;
                case StationHomeStep.Step1:     // 等 Z 轴抬起/回零完成
                    {
                        if (MainData.RightBallZ.CheckHomeDone() && MainData.RightBallZ.m_bStop)
                        {
                            g_B4Home = StationHomeStep.Step2;
                        }
                    }
                    break;
                case StationHomeStep.Step2:     // 其它轴动作：需要回原的回原，不需要回原的直接走0位
                    {
                        if (MainData.RightBallX.m_bStop)
                        {
                            //右装珠X：不需要回零，直接走0位
                            MainData.RightBallX.MoveAbsPosBaseManual(0);

                            g_B4Home = StationHomeStep.Step3;
                        }
                    }
                    break;
                case StationHomeStep.Step3:     // 等到位完成
                    {
                        if (MainData.RightBallX.m_bNormalStop)
                        {
                            g_B4Home = StationHomeStep.Step4;
                        }
                    }
                    break;
                case StationHomeStep.Step4:     // 气缸回原点 + 真空全部关闭
                    {
                        MainData.DCyl_右供珠上下.CylMoveToM(false);      //右供珠上下：回原点

                        Logic.SetOutPutOff(MainData.Output_右装珠下吸真空);
                        Logic.SetOutPutOff(MainData.Output_右装珠下破真空);
                        Logic.SetOutPutOff(MainData.Output_右装珠上吸真空);
                        Logic.SetOutPutOff(MainData.Output_右装珠上破真空);

                        g_B4Home = StationHomeStep.Step5;
                    }
                    break;
                case StationHomeStep.Step5:     // 气缸回原点 + 真空全部关闭
                    {
                        if(MainData.DCyl_右供珠上下.CheckCylinderStsO())
                        {

                            g_B4Home = StationHomeStep.HomeDone;
                        }
                     

                        
                    }
                    break;
            }

        }

    }
}
