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
        /// A4 装珠工位（状态 → 4）。结构与 A3 相同。
        /// 
        /// 【审查备注 2026-11-16 — 以下疑点未擅自改动，需现场确认】
        /// 1) Step7(约97行)供料复检拍照后、Step16(约188行)装后检测触发后，均跳回 Step2，
        ///    导致 Step8(取完判定)、Step17(装后OK/NG结果处理)无入口；应确认是否改跳 Step8/Step17。
        /// 2) Step16 触发的是 InspectBallPucCheck，但 Step17(约194行)判定用 InspectPickBallCheck，
        ///    算法对象不一致（B4 的 Step32 有同样问题），会读到无关相机结果。
        /// 3) 多处 NG 分支只报警不改步骤，存在报警风暴 + 工位卡死风险。
        /// </summary>
        public static void Logic_AutoA4Ball()
        {
            if (Logic.MachinePauseFlag) return;
            StationCost.Tick("A4装珠", g_AutoA4BallStep);          // 工位耗时统计(每拍一行)
            //按"谁触发相机"取实例:算法对象与触发相机同属一个 CamImageDeal,不再强转具体算法类
            VisionAbstract InspectPickBallCheck = MainData.ABallFeedCheckCamDeal.ToolList[1];   //取完复检,触发 ABallPutCheckCam
            VisionAbstract InspectBallPucCheck = MainData.ABallPutCheckCamDeal.ToolList[0];    //装后检测,触发 BBallPutCheckCam
            switch (g_AutoA4BallStep)
            {
                case AutoStationStep.StepWait:
                    break;
                case AutoStationStep.Step0:
                    {
                        if (StationGate(TableA[4], 4, ref g_AutoA4BallStep) != StationGateResult.Work)
                            break;
                        g_AutoA4BallStep = AutoStationStep.Step1;
                    }
                    break;
                case AutoStationStep.Step1:
                    {
                        if (Memory.A4BallFeedDone)
                        {
                            g_AutoA4BallStep = AutoStationStep.Step2;
                        }
                    }
                    break;
                #region 珠子上料盘取料
                case AutoStationStep.Step2:
                    {
                        if (MainData.LeftBallX.m_bNormalStop && MainData.LeftBallZ.m_bNormalStop)
                        {
                            MainData.LeftBallX.MoveAbsPosBaseAuto(AStaionPos.A4Ball.PickX);
                            g_AutoA4BallStep = AutoStationStep.Step3;
                        }
                    }
                    break;
                case AutoStationStep.Step3:
                    {
                        if (MainData.LeftBallX.m_bNormalStop && MainData.LeftBallZ.m_bNormalStop && A4BallAttachTime.DelayS(0.4))
                        {
                            MainData.LeftBallZ.MoveAbsPosBaseAuto(AStaionPos.A4Ball.PickZ);
                            g_AutoA4BallStep = AutoStationStep.Step4;
                        }
                    }
                    break;
                case AutoStationStep.Step4:
                    {
                        if (MainData.LeftBallX.m_bNormalStop && MainData.LeftBallZ.m_bNormalStop && A4BallAttachTime.DelayS(0.4))
                        {
                            Logic.SetOutPutOn(MainData.Output_左装珠上吸真空);
                            Logic.SetOutPutOff(MainData.Output_左装珠上破真空);

                            Logic.SetOutPutOff(MainData.Output_左装珠下吸真空);
                            Logic.SetOutPutOff(MainData.Output_左装珠下破真空);

                            g_AutoA4BallStep = AutoStationStep.Step5;
                        }
                    }
                    break;
                case AutoStationStep.Step5:
                    {
                        if (MainData.LeftBallX.m_bNormalStop && MainData.LeftBallZ.m_bNormalStop && A4BallAttachTime.DelayS(0.4))
                        {
                            MainData.LeftBallZ.MoveAbsPosBaseAuto(AStaionPos.A4Ball.WaitZ);
                            g_AutoA4BallStep = AutoStationStep.Step6;
                        }
                    }
                    break;
                case AutoStationStep.Step6:
                    {
                        if (MainData.LeftBallX.m_bNormalStop && MainData.LeftBallZ.m_bNormalStop)
                        {
                            MainData.LeftBallX.MoveAbsPosBaseAuto(AStaionPos.A4Ball.FeedPhotoAvoidX);
                            g_AutoA4BallStep = AutoStationStep.Step7;
                        }
                    }
                    break;
                #endregion

                #region 2、复检供料器的料是否取完
                case AutoStationStep.Step7:
                    {
                        if (MainData.LeftBallX.m_bNormalStop && MainData.LeftBallZ.m_bNormalStop && A4BallAttachTime.DelayS(0.3))
                        {
                            InspectPickBallCheck.ResetALgo();
                            MainData.SsetSingleCamPara(MainData.ABallFeedCheckCam, InspectPickBallCheck.CamPara);
                            MainData.ABallFeedCheckCam.SoftTrigger();
                            g_AutoA4BallStep = AutoStationStep.Step8;
                        }
                    }
                    break;
                case AutoStationStep.Step8:
                    {
                        if (InspectPickBallCheck.AlgoDone && InspectPickBallCheck.AlgoOK)
                        {
                            //Memory.A4BallFeedNGCont = 0;
                            Memory.A4BallFeedDone = false;   //继续供料
                            g_AutoA4BallStep = AutoStationStep.Step10;
                        }
                        else if (InspectPickBallCheck.AlgoDone && !InspectPickBallCheck.AlgoOK)
                        {
                            //Memory.A4BallFeedNGCont++;
                            //if (Memory.A4BallFeedNGCont > 5)
                            //{
                            AlarmManager.AddAlarm($"A4珠子是否取完料检测报警", level: 2, source: $"珠子取料模块");
                            //}
                            g_AutoA4BallStep = AutoStationStep.Step20;
                        }
                    }
                    break;
                #endregion

                #region 3、开始装珠子
                case AutoStationStep.Step10:
                    {
                        if (MainData.LeftBallX.m_bNormalStop && MainData.LeftBallZ.m_bNormalStop)
                        {
                            MainData.LeftBallX.MoveAbsPosBaseAuto(AStaionPos.A4Ball.PutX);
                            g_AutoA4BallStep = AutoStationStep.Step11;
                        }
                    }
                    break;
                case AutoStationStep.Step11:
                    {
                        if (MainData.LeftBallX.m_bNormalStop && MainData.LeftBallZ.m_bNormalStop && A4BallAttachTime.DelayS(0.3))
                        {
                            MainData.LeftBallZ.MoveAbsPosBaseAuto(AStaionPos.A4Ball.PutZ);
                            g_AutoA4BallStep = AutoStationStep.Step12;
                        }
                    }
                    break;
                case AutoStationStep.Step12:
                    {
                        if (MainData.LeftBallZ.m_bNormalStop && A4BallAttachTime.DelayS(0.3))
                        {
                            Logic.SetOutPutOff(MainData.Output_左装珠上吸真空);
                            Logic.SetOutPutOn(MainData.Output_左装珠上破真空);
                            g_AutoA4BallStep = AutoStationStep.Step13;
                        }
                    }
                    break;
                case AutoStationStep.Step13:
                    {
                        if (MainData.LeftBallZ.m_bNormalStop && A4BallAttachTime.DelayS(0.5))
                        {
                            Logic.SetOutPutOff(MainData.Output_左装珠上破真空);
                            g_AutoA4BallStep = AutoStationStep.Step14;
                        }
                    }
                    break;
                case AutoStationStep.Step14:
                    {
                        if (MainData.LeftBallZ.m_bNormalStop && A4BallAttachTime.DelayS(0.2))
                        {
                            MainData.LeftBallZ.MoveAbsPosBaseAuto(AStaionPos.A4Ball.WaitZ);
                            g_AutoA4BallStep = AutoStationStep.Step15;
                        }
                    }
                    break;
                #endregion

                #region 4、珠子装后检测是否OK
                case AutoStationStep.Step15:
                    {
                        if (MainData.LeftBallZ.m_bNormalStop && MainData.LeftBallX.m_bNormalStop)
                        {
                            MainData.LeftBallX.MoveAbsPosBaseAuto(AStaionPos.A4Ball.CheckPhotoX);
                            g_AutoA4BallStep = AutoStationStep.Step16;
                        }
                    }
                    break;
                case AutoStationStep.Step16:
                    {
                        if (MainData.LeftBallZ.m_bNormalStop && MainData.LeftBallX.m_bNormalStop && A4BallAttachTime.DelayS(0.2))
                        {
                            InspectBallPucCheck.ResetALgo();
                            MainData.SsetSingleCamPara(MainData.ABallPutCheckCam, InspectBallPucCheck.CamPara);
                            MainData.ABallPutCheckCam.SoftTrigger();
                            g_AutoA4BallStep = AutoStationStep.Step17;
                        }
                    }
                    break;
                case AutoStationStep.Step17:
                    {
                        if (InspectPickBallCheck.AlgoDone && InspectPickBallCheck.AlgoOK)
                        {
                            TableA[4].A_BallOK = true;
                            g_AutoA4BallStep = AutoStationStep.Step30;
                        }
                        else if (InspectPickBallCheck.AlgoDone && !InspectPickBallCheck.AlgoOK)
                        {
                            TableA[4].NG = true;
                            AlarmManager.AddAlarm($"珠子供料多次NG报警", level: 1, source: $"珠子供料模块");
                            g_AutoA4BallStep = AutoStationStep.Step30;
                        }
                    }

                    break;
                #endregion

                #region 2==>>1 复检供料器取料NG(没有全部取完)
                case AutoStationStep.Step20:
                    {
                        if (MainData.LeftBallZ.m_bNormalStop && MainData.LeftBallX.m_bNormalStop)
                        {
                            MainData.LeftBallX.MoveAbsPosBaseAuto(AStaionPos.A4Ball.PickX);
                            g_AutoA4BallStep = AutoStationStep.Step21;
                        }
                    }
                    break;
                case AutoStationStep.Step21:
                    {
                        if (MainData.LeftBallZ.m_bNormalStop && MainData.LeftBallX.m_bNormalStop)
                        {
                            Logic.SetOutPutOff(MainData.Output_左装珠上吸真空);
                            Logic.SetOutPutOn(MainData.Output_左装珠上破真空);
                            g_AutoA4BallStep = AutoStationStep.Step22;
                        }
                    }
                    break;
                case AutoStationStep.Step22:
                    {
                        if (A4BallAttachTime.DelayS(0.5))
                        {
                            Logic.SetOutPutOff(MainData.Output_左装珠上破真空);
                            g_AutoA4BallStep = AutoStationStep.Step23;
                        }
                    }
                    break;
                case AutoStationStep.Step23:
                    {
                        if (MainData.LeftBallZ.m_bNormalStop && MainData.LeftBallX.m_bNormalStop)
                        {
                            MainData.LeftBallX.MoveAbsPosBaseAuto(AStaionPos.A4Ball.FeedPhotoAvoidX);
                            Memory.A4BallFeedDone = false;
                            g_AutoA4BallStep = AutoStationStep.Step24;
                        }
                    }
                    break;
                case AutoStationStep.Step24:
                    {
                        if (MainData.LeftBallZ.m_bNormalStop && MainData.LeftBallX.m_bNormalStop)
                        {
                            g_AutoA4BallStep = AutoStationStep.Step1;  //重新等待上料完成信号
                        }
                    }
                    break;
                #endregion
                case AutoStationStep.Step30:
                    {
                        if (MainData.LeftBallX.m_bNormalStop&& MainData.LeftBallZ.m_bNormalStop)
                        {
                            MainData.LeftBallX.MoveAbsPosBaseAuto(AStaionPos.A4Ball.FeedPhotoAvoidX);
                            TableA[4].Status = AStat.BallDone;
                            g_AutoA4BallStep = AutoStationStep.StepWait;
                        }


                      
                    }
                    break;
            }
        }
        /// <summary>
        /// 珠子自动供料流程
        /// </summary>
        public static void Logic_AutoA4FeedBall()
        {
            bool SafePhotoPos = MainData.LeftBallX.m_NowPosMm > AStaionPos.A4Ball.FeedPhotoAvoidX - 0.5 ||
                                        MainData.LeftBallX.m_TarPosMm > AStaionPos.A4Ball.FeedPhotoAvoidX - 0.5;
            if (Logic.MachinePauseFlag || !SafePhotoPos) return;
            //按"谁触发相机"取实例:算法对象与触发相机同属一个 CamImageDeal,不再强转具体算法类
            VisionAbstract InspectFeedCheck = MainData.ABallFeedCheckCamDeal.ToolList[0];      //供料检测,触发 ABallFeedCheckCam

            switch (g_AutoA4FeedBallStep)
            {
                case AutoFeedBallStep.Step0:
                    {

                        if (!Memory.A4BallFeedDone)
                        {
                            g_AutoA4FeedBallStep = AutoFeedBallStep.Step1;
                        }
                    }
                    break;
                #region 1、气缸下降获取珠子
                case AutoFeedBallStep.Step1:
                    if (true)
                    {
                        Logic.SetOutPutOn(MainData.Output_左供珠上下原点阀);
                        Logic.SetOutPutOff(MainData.Output_左供珠上下动点阀);
                        g_AutoA4FeedBallStep = AutoFeedBallStep.Step2;
                    }
                    break;
                case AutoFeedBallStep.Step2:
                    if (MainData.Input_左供珠上下原点.Value && A4FeedBallTime.DelayS(0.5))
                    {
                        Logic.SetOutPutOn(MainData.Output_左装珠下吸真空);
                        Logic.SetOutPutOff(MainData.Output_左装珠下破真空);
                        g_AutoA4FeedBallStep = AutoFeedBallStep.Step3;
                    }
                    break;
                case AutoFeedBallStep.Step3:
                    if (A4FeedBallTime.DelayS(0.5))
                    {
                        Logic.SetOutPutOff(MainData.Output_左供珠上下原点阀);
                        Logic.SetOutPutOn(MainData.Output_左供珠上下动点阀);
                        g_AutoA4FeedBallStep = AutoFeedBallStep.Step3_1;
                    }
                    break;
                case AutoFeedBallStep.Step3_1:
                    if (MainData.Input_左供珠上下动点.Value && A4FeedBallTime.DelayS(0.2))
                    {
                        Logic.SetOutPutOn(MainData.Output_左供珠吹气);
                        g_AutoA4FeedBallStep = AutoFeedBallStep.Step3_2;
                    }
                    break;
                case AutoFeedBallStep.Step3_2:
                    if (A4FeedBallTime.DelayS(1))
                    {
                        Logic.SetOutPutOff(MainData.Output_左供珠吹气);
                        g_AutoA4FeedBallStep = AutoFeedBallStep.Step4;
                    }
                    break;
                #endregion
                #region 2、相机检测供料是否成功
                case AutoFeedBallStep.Step4:

                    if (MainData.Input_左供珠上下动点.Value && A4FeedBallTime.DelayS(0.2))
                    {
                        InspectFeedCheck.ResetALgo();
                        MainData.SsetSingleCamPara(MainData.ABallFeedCheckCam, InspectFeedCheck.CamPara);
                        MainData.ABallFeedCheckCam.SoftTrigger();
                        g_AutoA4FeedBallStep = AutoFeedBallStep.Step5;
                    }
                    break;
                case AutoFeedBallStep.Step5:
                    if (InspectFeedCheck.AlgoDone && InspectFeedCheck.AlgoOK)
                    {
                        Memory.A4BallFeedNGCont = 0;
                        Memory.A4BallFeedDone = true;
                        g_AutoA4FeedBallStep = AutoFeedBallStep.Step0;
                    }
                    else if (InspectFeedCheck.AlgoDone && !InspectFeedCheck.AlgoOK)
                    {
                        Memory.A4BallFeedNGCont++;
                        if (Memory.A4BallFeedNGCont > 5)
                        {
                            AlarmManager.AddAlarm($"珠子供料多次NG报警", level: 1, source: $"珠子供料模块");  //多次拍照
                        }
                        g_AutoA4FeedBallStep = AutoFeedBallStep.Step20;
                    }
                    break;
                #endregion
                #region 3、珠子供料NG处理
                case AutoFeedBallStep.Step20:
                    if (true)
                    {
                        Logic.SetOutPutOff(MainData.Output_左装珠下吸真空);
                        Logic.SetOutPutOn(MainData.Output_左装珠下破真空);
                        g_AutoA4FeedBallStep = AutoFeedBallStep.Step21;
                    }
                    break;
                case AutoFeedBallStep.Step21:
                    {
                        if (A4FeedBallTime.DelayS(0.5))
                        {
                            Logic.SetOutPutOff(MainData.Output_左装珠下破真空);
                            g_AutoA4FeedBallStep = AutoFeedBallStep.Step1; //返回继续供料
                        }
                    }
                    break;
                    #endregion
            }








        }


        /// <summary>
        /// A4 装珠工位回零（模板同 HomeA1）：
        ///   Z 先抬起 → 其它轴（需要回原的回原 / 不需要的直接走 0）→ 气缸回原点 + 真空/吹气全关 → HomeDone
        /// </summary>
        public static void HomeA4()
        {
            switch (g_A4Home)
            {
                case StationHomeStep.Step0:     // Z 轴先抬起
                    {
                        if (MainData.LeftBallZ.m_bStop)
                        {
                            //左装珠Z：需要回零，先回零（回零方向按轴参数设置，应为安全抬起方向）
                            MainData.LeftBallZ.HomeMove();
                            g_A4Home = StationHomeStep.Step1;
                        }
                    }
                    break;
                case StationHomeStep.Step1:     // 等 Z 轴抬起/回零完成
                    {
                        if (MainData.LeftBallZ.CheckHomeDone() && MainData.LeftBallZ.m_bStop)
                        {
                            g_A4Home = StationHomeStep.Step2;
                        }
                    }
                    break;
                case StationHomeStep.Step2:     // 其它轴动作：需要回原的回原，不需要回原的直接走0位
                    {
                        if (MainData.LeftBallX.m_bStop)
                        {
                            //左装珠X：不需要回零，直接走0位
                            MainData.LeftBallX.MoveAbsPosBaseManual(0);

                            g_A4Home = StationHomeStep.Step3;
                        }
                    }
                    break;
                case StationHomeStep.Step3:     // 等到位完成
                    {
                        if (MainData.LeftBallX.m_bNormalStop)
                        {
                            g_A4Home = StationHomeStep.Step4;
                        }
                    }
                    break;
                case StationHomeStep.Step4:     // 气缸回原点 + 真空/吹气全关
                    {
                        MainData.DCyl_左供珠上下.CylMoveToM(false);      //左供珠上下：回原点

                        Logic.SetOutPutOff(MainData.Output_左装珠下吸真空);
                        Logic.SetOutPutOff(MainData.Output_左装珠下破真空);

                        Logic.SetOutPutOff(MainData.Output_左装珠上吸真空);
                        Logic.SetOutPutOff(MainData.Output_左装珠上破真空);

                        Logic.SetOutPutOff(MainData.Output_左供珠吹气);   //供珠吹气关闭

                        g_A4Home = StationHomeStep.Step5;
                    }
                    break;
                case StationHomeStep.Step5:     // 气缸回原点 + 真空/吹气全关
                    {
                        if (MainData.DCyl_左供珠上下.CheckCylinderStsO())
                        {
                            g_A4Home = StationHomeStep.HomeDone;
                        }
                    }
                    break;
            }


        }

    }
}
