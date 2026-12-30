using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    public static partial class MainProcess
    {
        /// <summary>A3 最近一次测高值（mm，基恩士 ID01）。多点测高时保留最后一个测点的实测值；多点数据暂不单独保存。</summary>
        public static double A3LastGlueHigh = 0;

        private static int _a3MeasureIdx = 0;            // 下一个要查找 / 当前正在测的测高点下标
        private static int _a3MeasureFailCount = 0;      // 当前测高点已失败次数（读取失败/超差）

        private static int _a3AlignFailCount = 0;        // 点胶引导拍照已失败次数（NG/超时）
        private static int _a3GlueCheckFailCount = 0;    // 涂脂检测拍照已失败次数（NG/超时）

        private static bool _a3MeasureWarned = false;

        public static void Logic_AutoA3Glue()
        {
            StationCost.Tick("A3涂脂", g_AutoA3GlueStep);                              // 工位耗时统计(每拍一行)
            VisionAbstract InspectLocal = MainData.AEndCapDispenCamCamDeal.ToolList[0];     //涂脂引导
            VisionAbstract InspectGlue = MainData.AEndCapDispenCamCamDeal.ToolList[1];      //涂脂检测
            if (Logic.MachinePauseFlag && g_AutoA3GlueStep != AutoStationStep.Step11) return;

            switch (g_AutoA3GlueStep)
            {
                case AutoStationStep.StepWait:
                    break;

                case AutoStationStep.Step0:
                    {
                        if (StationGate(TableA[3], 3, ref g_AutoA3GlueStep) != StationGateResult.Work)
                            break;
                        A3GlueAttachTime.ReSet();
                        g_AutoA3GlueStep = AutoStationStep.Step0_1;
                    }
                    break;
                case AutoStationStep.Step0_1:
                    {
                        if (Para_System.bUseMeasureHigh)
                        {
                            _a3MeasureIdx = 0;
                            _a3MeasureFailCount = 0;

                            _a3AlignFailCount = 0;
                            _a3GlueCheckFailCount = 0;

                            g_AutoA3GlueStep = AutoStationStep.Step1;
                        }
                        else
                        {
                            g_AutoA3GlueStep = AutoStationStep.Step5;
                        }
                    }
                    break;
                #region 1. 测高（按 10 个测高点参数逐点测；点胶前记录基准高度）
                case AutoStationStep.Step1:     // 取下一个可用测高点 → Z 回安全高度 + XY 到该点测高位
                    {
                        if (!(MainData.LeftDownGreaseZ.m_bNormalStop && MainData.LeftDownGreaseX.m_bNormalStop && MainData.LeftDownGreaseY.m_bNormalStop))
                            break;

                        int iPoint = FindNextA3MeasurePoint(_a3MeasureIdx);
                        if (iPoint < 0)
                        {
                            // 只有“从一开始就没有可用点”才提示一次；测完最后一个点回到这里不提示
                            if (_a3MeasureIdx == 0 && !_a3MeasureWarned)
                            {
                                _a3MeasureWarned = true;
                                Logger.GetInstance().Warning("A3测高：HighMeasureList 里没有“启用且已示教”的测高点，本次跳过测高");
                            }
                            g_AutoA3GlueStep = AutoStationStep.Step5;
                            break;
                        }
                        _a3MeasureWarned = false;
                        _a3MeasureIdx = iPoint;

                        MeasurePointPara ptMeasure = GetA3MeasurePoint(_a3MeasureIdx);
                        if (ptMeasure == null)
                        {
                            g_AutoA3GlueStep = AutoStationStep.Step5;
                            break;
                        }
                        MainData.LeftDownGreaseZ.MoveAbsPosBaseAuto(AStaionPos.A3Glue.WaitZ);   // Z 先回安全高度，避免平移刮料
                        MainData.LeftDownGreaseX.MoveAbsPosBaseAuto(ptMeasure.MeasureX);
                        MainData.LeftDownGreaseY.MoveAbsPosBaseAuto(ptMeasure.MeasureY);
                        A3GlueAttachTime.ReSet();
                        g_AutoA3GlueStep = AutoStationStep.Step2;
                    }
                    break;
                case AutoStationStep.Step2:     
                    {
                        if (MainData.LeftDownGreaseX.m_bNormalStop && MainData.LeftDownGreaseY.m_bNormalStop
                            && MainData.LeftDownGreaseZ.m_bNormalStop && A3GlueAttachTime.DelayS(0.1))
                        {
                            MeasurePointPara ptMeasure = GetA3MeasurePoint(_a3MeasureIdx);
                            if (ptMeasure == null)
                            {
                                g_AutoA3GlueStep = AutoStationStep.Step5;
                                break;
                            }
                            MainData.LeftDownGreaseZ.MoveAbsPosBaseAuto(ptMeasure.MeasureZ);
                            A3GlueAttachTime.ReSet();
                            g_AutoA3GlueStep = AutoStationStep.Step3;
                        }
                    }
                    break;
                case AutoStationStep.Step3:     // 读测高值 → 与基准值/偏差值比较判定；失败暂停等人处理后原地重测
                    {
                        if (!(MainData.LeftDownGreaseZ.m_bNormalStop && A3GlueAttachTime.DelayS(0.3)))   // 停稳 + 等激光值稳定
                            break;

                        MeasurePointPara ptMeasure = GetA3MeasurePoint(_a3MeasureIdx);
                        if (ptMeasure == null)
                        {
                            g_AutoA3GlueStep = AutoStationStep.Step4;
                            break;
                        }
                        int iNo = _a3MeasureIdx + 1;      // 界面上的点号（1 起）
                        //===== 2026-12-20 修改：空跑时忽略测高 NG（超差/读取失败都不报警、不计失败次数、不置 NG），
                        //                       实测值照常记录，直接进 Step4；原判定逻辑保持不变 =====
                        if (Para_System.bSimulaiton)
                        {
                            double dHighSim;
                            if (MainData.ReadHigh(0, out dHighSim))
                            {
                                A3LastGlueHigh = dHighSim;
                                Logger.GetInstance().Info($"A3空跑忽略测高判定，点{iNo} 实测={dHighSim:F3} 基准={ptMeasure.BaseMeasureZ:F3} 允许偏差={ptMeasure.MeasureZLimit:F3}");
                            }
                            else
                            {
                                Logger.GetInstance().Info($"A3空跑忽略测高读取失败，点{iNo}（基恩士 ID01 无有效值）");
                            }
                            _a3MeasureFailCount = 0;
                            g_AutoA3GlueStep = AutoStationStep.Step4;
                            break;
                        }
                        double dHigh;
                        string strExtra = $" 点{iNo} 产品码：{TableA[3].Code}";
                        if (MainData.ReadHigh(0, out dHigh))            // 下标 0 = A3工位（基恩士 ID01）
                        {
                            A3LastGlueHigh = dHigh;

                            // 判定：|实测 - 基准值Z| > 偏差值Z → 超差（基准/偏差填 0 也照样按公式判定）
                            double dLimit = Math.Abs(ptMeasure.MeasureZLimit);
                            if (Math.Abs(dHigh - ptMeasure.BaseMeasureZ) > dLimit)
                            {
                                if (A3StepFail(ref _a3MeasureFailCount, 1, "测高超差", $"点{iNo} 实测{dHigh:F3}mm 基准{ptMeasure.BaseMeasureZ:F3}mm 允许偏差±{dLimit:F3}mm", strExtra))
                                    break;      // 未到上限：已报警卡流程，人工处理后原地重测本点
                                TableA[3].NG = true;    // 达到失败次数：输出 NG，继续走下一个点
                            }
                            else
                            {
                                _a3MeasureFailCount = 0;
                                Logger.GetInstance().Info($"A3测高通过，点{iNo} 实测={dHigh:F3} 基准={ptMeasure.BaseMeasureZ:F3} 允许偏差={dLimit:F3}");
                            }
                        }
                        else
                        {
                            if (A3StepFail(ref _a3MeasureFailCount, 1, "测高读取失败", "基恩士 ID01 无有效值", strExtra))
                                break;      // 未到上限：已报警卡流程，人工处理后原地重测本点
                            TableA[3].NG = true;        // 达到失败次数：输出 NG，继续走下一个点
                        }
                        g_AutoA3GlueStep = AutoStationStep.Step4;
                    }
                    break;
                case AutoStationStep.Step4:     // Z 抬回安全高度 → 下一个测高点（没有则回 Step1 → Step5 进点胶）
                    {
                        if (!(MainData.LeftDownGreaseZ.m_bNormalStop && A3GlueAttachTime.DelayS(0.1))) break;
                        MainData.LeftDownGreaseZ.MoveAbsPosBaseAuto(AStaionPos.A3Glue.WaitZ);
                        _a3MeasureIdx++;
                        _a3MeasureFailCount = 0;    //===== 2026-12-19 修改：换到下一个测高点，失败次数重新计 =====
                        A3GlueAttachTime.ReSet();
                        g_AutoA3GlueStep = AutoStationStep.Step1;
                    }
                    break;
                #endregion

                #region 1.1 点胶引导
                case AutoStationStep.Step5:     //
                    {
                        if (Para_System.bUseA3ImagAlign)
                        {
                            g_AutoA3GlueStep = AutoStationStep.Step6;
                        }
                        else 
                        {
                            //不启用视觉引导
                            HHomMat2D hHomMat2D = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));
                            double ImageX = MainData.A3DispenseTeach.MarkImageX;
                            double ImageY = MainData.A3DispenseTeach.MarkImageY;
                            double Angle = 0;
                            hHomMat2D.VectorAngleToRigid(MainData.A3DispenseTeach.MarkImageY, MainData.A3DispenseTeach.MarkImageX, 0, ImageY, ImageX, Angle);
                            MainData.A3DispenseTeach.GetNewDispensPos(hHomMat2D);
                            MainData.A3DispenseTeach.GetNewWroldPos(MainData.AEndCapDispenCam.dScale);  //0.02237像素比例
                            g_AutoA3GlueStep = AutoStationStep.Step10;
                        }
                    }
                    break;
                case AutoStationStep.Step6:     
                    {
                        if (!(MainData.LeftDownGreaseZ.m_bStop && MainData.LeftDownGreaseX.m_bStop && MainData.LeftDownGreaseY.m_bStop))
                            break;

                        MainData.LeftDownGreaseX.MoveAbsPosBaseAuto(AStaionPos.A3Glue.UpPhotoX);
                        MainData.LeftDownGreaseY.MoveAbsPosBaseAuto(AStaionPos.A3Glue.UpPhotoY);
                        MainData.LeftDownGreaseZ.MoveAbsPosBaseAuto(AStaionPos.A3Glue.WaitZ);
                        g_AutoA3GlueStep = AutoStationStep.Step7;
                    }
                    break;
                case AutoStationStep.Step7:     
                    {
                        if (MainData.LeftDownGreaseX.m_bNormalStop && MainData.LeftDownGreaseY.m_bNormalStop
                          && MainData.LeftDownGreaseZ.m_bNormalStop && A3GlueAttachTime.DelayS(0.1))
                        {
                            MainData.LeftDownGreaseZ.MoveAbsPosBaseAuto(AStaionPos.A3Glue.UpPhotoZ);
                            g_AutoA3GlueStep = AutoStationStep.Step8;
                        }
                    }
                    break;
                case AutoStationStep.Step8:    // 触发上相机拍照
                    {
                        if (MainData.LeftDownGreaseZ.m_bNormalStop && A3GlueAttachTime.DelayS(0.2))   // 停稳再拍，避免拖影
                        {
                            InspectLocal.ResetALgo();
                            MainData.SsetSingleCamPara(MainData.AEndCapDispenCam, InspectLocal.CamPara);
                            MainData.AEndCapDispenCam.SoftTrigger();
                            A3GlueAttachTime.ReSet();           // 从"触发拍照"开始计 3s 视觉超时（Step23 用）
                            g_AutoA3GlueStep = AutoStationStep.Step9;
                        }
                    }
                    break;
                case AutoStationStep.Step9:    // 判定检测结果；失败暂停等人处理后同位置重拍，达到次数输出NG
                    {
                        if (InspectLocal.AlgoDone)
                        {
                            if (!InspectLocal.AlgoOK)
                            {
                                if (A3StepFail(ref _a3AlignFailCount, 2, "涂脂引导拍照", "上相机NG", $" 产品码：{TableA[3].Code}"))
                                {
                                    g_AutoA3GlueStep = AutoStationStep.Step8;
                                    break;      // 未到上限：已报警卡流程，人工处理后回 Step8 重拍
                                }
                                    
                                // 达到失败次数：输出 NG
                                TableA[3].A_GlueOK = false;
                                TableA[3].NG = true;
                                AlarmManager.AddAlarm("A3涂脂引导（上相机NG）", level: 2, source: "A3下层涂脂模块");
                                Logger.GetInstance().Error($"A3涂脂引导NG，产品码：{TableA[3].Code}");
                                g_AutoA3GlueStep = AutoStationStep.Step9_1;
                            }
                            else 
                            {
                                _a3AlignFailCount = 0;
                                TableA[3].A_GlueOK = true;
                                //计算结果
                                HHomMat2D hHomMat2D = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));
                                double ImageX = InspectLocal.AlgoReasult.Col[0];
                                double ImageY = InspectLocal.AlgoReasult.Row[0];
                                double Angle = InspectLocal.AlgoReasult.Rad[0];
                                hHomMat2D.VectorAngleToRigid(MainData.A3DispenseTeach.MarkImageY, MainData.A3DispenseTeach.MarkImageX, 0, ImageY, ImageX, Angle);
                                MainData.A3DispenseTeach.GetNewDispensPos(hHomMat2D);
                                //===== 2026-12-19 修改：补上世界坐标换算（与 Step5 关闭视觉分支一致）。
                                // GetNewDispensPos 只更新 NewDispenMovePara 里的新图像坐标，不调这行 OutStartX/OutStartY 还是上一片的旧值 =====
                                MainData.A3DispenseTeach.GetNewWroldPos(MainData.AEndCapDispenCam.dScale);
                                g_AutoA3GlueStep = AutoStationStep.Step9_1;
                            }
                        }
                        else if (A3GlueAttachTime.DelayS(3.0))          // 视觉超时也算拍照失败
                        {
                            if (A3StepFail(ref _a3AlignFailCount, 2, "涂脂引导拍照", "3s 内未返回结果", $" 产品码：{TableA[3].Code}"))
                            {
                                g_AutoA3GlueStep = AutoStationStep.Step8;
                                break;      // 未到上限：已报警卡流程，人工处理后回 Step8 重拍
                            }
                            // 达到失败次数：输出 NG
                            TableA[3].A_GlueOK = false;
                            TableA[3].NG = true;
                            AlarmManager.AddAlarm("A3涂脂引导拍照超时（3s 内未返回结果）", level: 2, source: "A3下层涂脂模块");
                            Logger.GetInstance().Error($"A3涂脂引导拍照超时，产品码：{TableA[3].Code}");
                            g_AutoA3GlueStep = AutoStationStep.Step9_1;
                        }
                    }
                    break;
                case AutoStationStep.Step9_1:    // Z 抬回安全高度
                    {
                        if (MainData.LeftDownGreaseZ.m_bNormalStop && A3GlueAttachTime.DelayS(0.1))
                        {
                            MainData.LeftDownGreaseZ.MoveAbsPosBaseAuto(AStaionPos.A3Glue.WaitZ);
                            if (InspectLocal.AlgoOK)
                            {
                                g_AutoA3GlueStep = AutoStationStep.Step10;
                            }
                            else
                            {
                                g_AutoA3GlueStep = AutoStationStep.StepWait;
                            }
                        }
                    }
                    break;


                #endregion

                #region 2. 点胶（通用点胶状态机：走线 + 到点开/关胶）
                case AutoStationStep.Step10:    // 启动点胶
                    {
                        if (!(MainData.LeftDownGreaseX.m_bStop && MainData.LeftDownGreaseY.m_bStop && MainData.LeftDownGreaseZ.m_bStop))
                            break;
                        g_AutoA3GlueStep = AutoStationStep.Step11;
                    }
                    break;
                case AutoStationStep.Step11:
                    {
                        if (!(MainData.LeftDownGreaseX.m_bStop && MainData.LeftDownGreaseY.m_bStop && MainData.LeftDownGreaseZ.m_bStop))
                            break;

                        MainData.LeftDownGreaseX.MoveAbsPosBaseAuto(MainData.A3DispenseTeach.NewDispenMovePara[1].OutStartX);
                        MainData.LeftDownGreaseY.MoveAbsPosBaseAuto(MainData.A3DispenseTeach.NewDispenMovePara[1].OutStartY);
                        g_AutoA3GlueStep = AutoStationStep.Step12;
                    }
                    break;
                case AutoStationStep.Step12:    
                    {
                        if (MainData.LeftDownGreaseX.m_bStop && MainData.LeftDownGreaseY.m_bStop&&A3GlueAttachTime.DelayS(0.2))
                        {
                            MainData.YKGroupA3.Init(MainData.LeftDownGreaseX.m_AxisID, MainData.LeftDownGreaseY.m_AxisID, MainData.LeftDownGreaseZ.m_AxisID);
                            g_AutoA3GlueStep = AutoStationStep.Step13;
                        }
                    }
                    break;
                case AutoStationStep.Step13:
                    {
                        if (A3GlueAttachTime.DelayS(0.2))
                        {
                            //MainData.A3DispenseTeach.SetGlobalPos(MainData.YKGroupA3, MainData.Output_左下层涂脂开始);
                            //===== 2026-12-20 修改：空跑时传 Para_System.bSimulaiton，点胶轨迹按 Z=0 动作且不下发开/关胶输出（不喷胶）=====
                            MainData.A3DispenseTeach.SetGlobalPos(MainData.YKGroupA3, MainData.Output_左下层涂脂开始, Para_System.bSimulaiton);
                            g_AutoA3GlueStep = AutoStationStep.Step14;
                        }
                    }
                    break;
                case AutoStationStep.Step14:
                    {
                        if (A3GlueAttachTime.DelayS(0.2))
                        {
                            MainData.YKGroupA3.Start();
                            g_AutoA3GlueStep = AutoStationStep.Step15;
                        }
                    }
                    break;
                case AutoStationStep.Step15:
                    {
                        MainData.YKGroupA3.GetStatus();
                        if (MainData.YKGroupA3.点胶Status.Done != 0&& A3GlueAttachTime.DelayS(0.5))
                        {
                            g_AutoA3GlueStep = AutoStationStep.Step16;
                        }
                    }
                    break;
                case AutoStationStep.Step16:
                    {
                        if (MainData.LeftDownGreaseZ.m_bStop)
                        {
                            MainData.LeftDownGreaseZ.MoveAbsPosBaseAuto(0);
                            g_AutoA3GlueStep = AutoStationStep.Step20;
                        }
                    }
                    break;
                #endregion

                #region 3. 涂脂检测（AEndCapDispenCam：拍照位 UpPhotoX / UpPhotoY / UpPhotoZ）
                case AutoStationStep.Step20:    // XY 到拍照位（Z 保持安全高度平移）
                    {
                        if (!(MainData.LeftDownGreaseZ.m_bStop && MainData.LeftDownGreaseX.m_bStop && MainData.LeftDownGreaseY.m_bStop))
                            break;

                        MainData.LeftDownGreaseX.MoveAbsPosBaseAuto(AStaionPos.A3Glue.UpPhotoX);
                        MainData.LeftDownGreaseY.MoveAbsPosBaseAuto(AStaionPos.A3Glue.UpPhotoY);
                        MainData.LeftDownGreaseZ.MoveAbsPosBaseAuto(AStaionPos.A3Glue.WaitZ);
                        g_AutoA3GlueStep = AutoStationStep.Step21;
                    }
                    break;
                case AutoStationStep.Step21:    // 等 XY 到位 → Z 下到拍照高度
                    {
                        if (MainData.LeftDownGreaseX.m_bNormalStop && MainData.LeftDownGreaseY.m_bNormalStop
                            && MainData.LeftDownGreaseZ.m_bNormalStop && A3GlueAttachTime.DelayS(0.1))
                        {
                            MainData.LeftDownGreaseZ.MoveAbsPosBaseAuto(AStaionPos.A3Glue.UpPhotoZ);
                            g_AutoA3GlueStep = AutoStationStep.Step22;
                        }
                    }
                    break;
                case AutoStationStep.Step22:    // 触发上相机拍照
                    {
                        if (MainData.LeftDownGreaseZ.m_bNormalStop && A3GlueAttachTime.DelayS(0.2))   // 停稳再拍，避免拖影
                        {
                            InspectGlue.ResetALgo();
                            MainData.SsetSingleCamPara(MainData.AEndCapDispenCam, InspectGlue.CamPara);
                            MainData.AEndCapDispenCam.SoftTrigger();
                            A3GlueAttachTime.ReSet();           // 从"触发拍照"开始计 3s 视觉超时（Step23 用）
                            g_AutoA3GlueStep = AutoStationStep.Step23;
                        }
                    }
                    break;
                case AutoStationStep.Step23:    // 判定检测结果；失败暂停等人处理后同位置重拍，达到次数输出NG
                    {
                        if (InspectGlue.AlgoDone)
                        {
                            if (InspectGlue.AlgoOK)
                            {
                                _a3GlueCheckFailCount = 0;
                                TableA[3].A_GlueOK = true;
                                g_AutoA3GlueStep = AutoStationStep.Step24;
                            }
                            else
                            {
                                if (A3StepFail(ref _a3GlueCheckFailCount, 3, "涂脂检测拍照", "上相机NG", $" 产品码：{TableA[3].Code}"))
                                {
                                    g_AutoA3GlueStep = AutoStationStep.Step22;  // 未到上限：回 Step22 重新拍照，暂停等人工处理
                                    break;
                                }
                                // 达到失败次数：输出 NG
                                TableA[3].A_GlueOK = false;
                                TableA[3].NG = true;
                                AlarmManager.AddAlarm("A3涂脂检测NG（上相机）", level: 2, source: "A3下层涂脂模块");
                                Logger.GetInstance().Error($"A3涂脂检测NG，产品码：{TableA[3].Code}");
                                g_AutoA3GlueStep = AutoStationStep.Step24;
                            }
                        }
                        else if (A3GlueAttachTime.DelayS(3.0))          // 视觉超时也算拍照失败
                        {
                            if (A3StepFail(ref _a3GlueCheckFailCount, 3, "涂脂检测拍照", "3s 内未返回结果", $" 产品码：{TableA[3].Code}"))
                            {
                                g_AutoA3GlueStep = AutoStationStep.Step22;  // 未到上限：回 Step22 重新拍照，暂停等人工处理
                                break;
                            }
                            // 达到失败次数：输出 NG
                            TableA[3].A_GlueOK = false;
                            TableA[3].NG = true;
                            AlarmManager.AddAlarm("A3涂脂检测超时（3s 内未返回结果）", level: 2, source: "A3下层涂脂模块");
                            Logger.GetInstance().Error($"A3涂脂检测拍照超时，产品码：{TableA[3].Code}");
                            g_AutoA3GlueStep = AutoStationStep.Step24;
                        }
                    }
                    break;
                case AutoStationStep.Step24:    // Z 抬回安全高度
                    {
                        if (MainData.LeftDownGreaseZ.m_bNormalStop && A3GlueAttachTime.DelayS(0.1))
                        {
                            MainData.LeftDownGreaseZ.MoveAbsPosBaseAuto(AStaionPos.A3Glue.WaitZ);
                            g_AutoA3GlueStep = AutoStationStep.Step30;
                        }
                    }
                    break;
                #endregion

                case AutoStationStep.Step30:    // 记录结果 → 状态 = 3
                    {
                        if (!(MainData.LeftDownGreaseZ.m_bNormalStop || A3GlueAttachTime.DelayS(2.0))) break;

                        TableA[3].Status = AStat.GlueDone;
                        g_AutoA3GlueStep = AutoStationStep.StepWait;
                    }
                    break;
            }
        }
        /// <summary>
        /// 测高/拍照失败统一处理（2026-12-19 新增）：
        ///   失败次数 +1；未达上限 → level 1 报警暂停（卡流程），由调用方把步骤号回退/停在原地，
        ///   人工处理并重新启动（暂停解除）后在同一点原地重测/重拍；
        ///   达到上限 → 只记日志返回 false，由调用方输出 NG 并继续流程。
        ///   （2026-12-19 修改：不再置 _a3RetryHold 标记，重试指向由调用方直接设步骤号；nHold 参数仅保留调用处不动）
        /// 上限取系统参数「连续拍照NG上限次数」Para_System.PhotoContinueNGLimit（<=0 时按默认 2 次）。
        /// </summary>
        /// <param name="nFail">该类失败计数（ref 传入静态字段）</param>
        /// <param name="nHold">重试等待类型：1=测高、2=引导拍照、3=检测拍照（仅作标识保留，不再写字段）</param>
        /// <param name="strWhat">失败名称（用于报警/日志）</param>
        /// <param name="strReason">本次失败原因</param>
        /// <param name="strExtra">附加信息（点号/产品码）</param>
        /// <returns>true=未到上限，已报警卡流程等人工处理；false=达到上限，调用方输出 NG</returns>
        private static bool A3StepFail(ref int nFail, int nHold, string strWhat, string strReason, string strExtra)
        {
            nFail++;
            int nLimit = Para_System.PhotoContinueNGLimit;
            if (nLimit <= 0) nLimit = 2;
            if (nFail < nLimit)
            {
                //_a3RetryHold = nHold;      //===== 2026-12-19 修改：去掉 _a3RetryHold 标记，由调用方直接回退步骤号 =====
                AlarmManager.AddAlarm($"A3{strWhat}失败（第{nFail}次，{strReason}），请人工处理后重新启动重试", level: 1, source: "A3下层涂脂模块");
                Logger.GetInstance().Error($"A3{strWhat}失败（第{nFail}/{nLimit}次，{strReason}）{strExtra}");
                return true;
            }
            Logger.GetInstance().Error($"A3{strWhat}连续失败{nFail}次（{strReason}），输出NG{strExtra}");
            return false;
        }

        /// <summary>
        /// 找 fromIndex 起下一个“启用且已示教”的 A3 测高点，返回下标；没有返回 -1。
        /// ===== 2026-12-19 新增：配合按参数表 HighMeasureList 逐点测高 =====
        /// 条件：UseMeasure(启用) && IsTaught(X/Y/Z 不全为 0)，避免带着 0 坐标动机构。
        /// </summary>
        private static int FindNextA3MeasurePoint(int fromIndex)
        {
            List<MeasurePointPara> list = AStaionPos.A3Glue.HighMeasureList;
            if (list == null) return -1;
            for (int i = Math.Max(0, fromIndex); i < list.Count; i++)
            {
                MeasurePointPara p = list[i];
                if (p != null && p.UseMeasure && p.IsTaught) return i;
            }
            return -1;
        }

        /// <summary>
        /// 取 A3 第 index 个测高点参数；越界/空返回 null。
        /// ===== 2026-12-19 新增：配合按参数表 HighMeasureList 逐点测高 =====
        /// </summary>
        private static MeasurePointPara GetA3MeasurePoint(int index)
        {
            List<MeasurePointPara> list = AStaionPos.A3Glue.HighMeasureList;
            if (list == null || index < 0 || index >= list.Count) return null;
            return list[index];
        }

        /// <summary>
        /// 三坐标全 0 = 未示教（与点胶参数里的 CheckPosTaught 同一约定）。
        /// 用于测高位 / 拍照位的防撞保护：没示教就跳过，不带着 0 坐标动机构。
        /// </summary>
        private static bool A3PosTaught(double x, double y, double z)
        {
            return Math.Abs(x) > 1e-6 || Math.Abs(y) > 1e-6 || Math.Abs(z) > 1e-6;
        }


        /// <summary>
        /// A3 涂脂工位回零（模板同 HomeA1）：
        ///   Z 先抬起 → 其它轴（需要回原的回原 / 不需要的直接走 0）→ 气缸回原点 + 输出全关 → HomeDone
        /// </summary>
        public static void HomeA3()
        {
            switch (g_A3Home)
            {
                case StationHomeStep.Step0:     // Z 轴先抬起
                    {
                        if (MainData.LeftDownGreaseZ.m_bStop)
                        {
                            //左下层涂脂Z：不需要回零，直接走0位（抬起）
                            MainData.LeftDownGreaseZ.MoveAbsPosBaseManual(0);
                            g_A3Home = StationHomeStep.Step1;
                        }
                      
                    }
                    break;
                case StationHomeStep.Step1:     // 等 Z 轴抬起到位
                    {
                        if (MainData.LeftDownGreaseZ.m_bNormalStop)
                        {
                            g_A3Home = StationHomeStep.Step2;
                        }
                    }
                    break;
                case StationHomeStep.Step2:     // 其它轴动作：需要回原的回原，不需要回原的直接走0位
                    {
                        if (MainData.LeftDownGreaseX.m_bStop && MainData.LeftDownGreaseY.m_bStop && MainData.LeftDownWipeR.m_bStop&& MainData.LeftDownGreaseZ.m_bInZeroPos)
                        {
                            //不需要回原的：直接走0位
                            MainData.LeftDownGreaseX.MoveAbsPosBaseManual(0);

                            //需要回原的：回零
                            MainData.LeftDownGreaseY.HomeMove();
                            MainData.LeftDownWipeR.HomeMove();

                            g_A3Home = StationHomeStep.Step3;
                        }
                    }
                    break;
                case StationHomeStep.Step3:     // 等回零/到位完成
                    {
                        bool HomeDone1 = MainData.LeftDownGreaseX.m_bNormalStop;
                        bool HomeDone2 = MainData.LeftDownGreaseY.CheckHomeDone() && MainData.LeftDownWipeR.CheckHomeDone();
                        if (HomeDone1 && HomeDone2)
                        {
                            g_A3Home = StationHomeStep.Step4;
                        }
                    }
                    break;
                case StationHomeStep.Step4:     // 气缸回原点 + 输出全关
                    {
                        MainData.DCyl_左下层擦脂.CylMoveToM(false);           //左下层擦脂：回原点
                        Logic.SetOutPutOff(MainData.Output_左下层涂脂开始);   //停止涂脂
                        g_A3Home = StationHomeStep.Step5;
                    }
                    break;
                case StationHomeStep.Step5:     // 气缸回原点 + 输出全关
                    {
                        if (MainData.DCyl_左下层擦脂.CheckCylinderStsO())
                        {
                            g_A3Home = StationHomeStep.HomeDone;
                        }
                    }
                    break;
            }


        }


    }
}
