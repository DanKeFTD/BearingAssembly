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
        /// <summary>A6 最近一次测高值（mm，基恩士 ID02）。多点测高时保留最后一个测点的实测值；多点数据暂不单独保存。</summary>
        public static double A6LastGlueHigh = 0;

        private static int _a6MeasureIdx = 0;            // 下一个要查找 / 当前正在测的测高点下标
        private static int _a6MeasureFailCount = 0;      // 当前测高点已失败次数（读取失败/超差）
        private static int _a6AlignFailCount = 0;        // 点胶引导拍照已失败次数（NG/超时）
        private static int _a6GlueCheckFailCount = 0;    // 涂脂检测拍照已失败次数（NG/超时）
        private static bool _a6MeasureWarned = false;

        //===== 2026-12-19 修改：参考 Logic_AutoA3Glue 重写 A6 涂脂流程（逐点测高 → 强制视觉引导 → 点胶 → 涂脂检测 → 失败重试）；
        //      与 A3 唯一区别：A6 必须走视觉引导，不设开关；旧流程整体保留在下面注释里 =====
        /// <summary>
        /// A6 上层涂脂工位（状态 → 6 = GreaseDone），流程与 A3 对齐：
        ///   Step0 门控 → Step0_1 测高开关 → Step1~4 按 10 个测高点逐个测高（失败暂停重测/达到次数 NG）
        ///   → Step5 强制进视觉引导 → Step6~9_1 上相机拍照定位、重拍与 NG 处理
        ///   → Step10~16 点胶（YKGroupA6 + A6DispenseTeach）
        ///   → Step20~24 涂脂检测上相机拍照（重拍与 NG 处理）
        ///   → Step30 Z 抬回安全高度、置状态 GreaseDone。
        /// </summary>
        public static void Logic_AutoA6Grease()
        {
            StationCost.Tick("A6涂脂", g_AutoA6GreaseStep);                              // 工位耗时统计(每拍一行)
            VisionAbstract InspectLocal = MainData.AG2DispnesCamDeal.ToolList[0];        //涂脂引导
            VisionAbstract InspectGlue = MainData.AG2DispnesCamDeal.ToolList[1];         //涂脂检测
            if (Logic.MachinePauseFlag && g_AutoA6GreaseStep != AutoStationStep.Step11) return;

            switch (g_AutoA6GreaseStep)
            {
                case AutoStationStep.StepWait:
                    break;

                case AutoStationStep.Step0:
                    {
                        if (StationGate(TableA[6], 6, ref g_AutoA6GreaseStep) != StationGateResult.Work)
                            break;
                        A6GressTime.ReSet();
                        g_AutoA6GreaseStep = AutoStationStep.Step0_1;
                    }
                    break;
                case AutoStationStep.Step0_1:
                    {
                        if (Para_System.bUseMeasureHigh)
                        {
                            _a6MeasureIdx = 0;
                            _a6MeasureFailCount = 0;
                            _a6AlignFailCount = 0;
                            _a6GlueCheckFailCount = 0;
                            g_AutoA6GreaseStep = AutoStationStep.Step1;
                        }
                        else
                        {
                            g_AutoA6GreaseStep = AutoStationStep.Step5;
                        }
                    }
                    break;
                #region 1. 测高（按 10 个测高点参数逐点测；点脂前记录基准高度）
                case AutoStationStep.Step1:     // 取下一个可用测高点 → Z 回安全高度 + XY 到该点测高位
                    {
                        if (!(MainData.LeftUpGreaseZ.m_bNormalStop && MainData.LeftUpGreaseX.m_bNormalStop && MainData.LeftUpGreaseY.m_bNormalStop))
                            break;

                        int iPoint = FindNextA6MeasurePoint(_a6MeasureIdx);
                        if (iPoint < 0)
                        {
                            // 只有“从一开始就没有可用点”才提示一次；测完最后一个点回到这里不提示
                            if (_a6MeasureIdx == 0 && !_a6MeasureWarned)
                            {
                                _a6MeasureWarned = true;
                                Logger.GetInstance().Warning("A6测高：HighMeasureList 里没有“启用且已示教”的测高点，本次跳过测高");
                            }
                            g_AutoA6GreaseStep = AutoStationStep.Step5;
                            break;
                        }
                        _a6MeasureWarned = false;
                        _a6MeasureIdx = iPoint;

                        MeasurePointPara ptMeasure = GetA6MeasurePoint(_a6MeasureIdx);
                        if (ptMeasure == null)
                        {
                            g_AutoA6GreaseStep = AutoStationStep.Step5;
                            break;
                        }
                        MainData.LeftUpGreaseZ.MoveAbsPosBaseAuto(AStaionPos.A6Grease.WaitZ);   // Z 先回安全高度，避免平移刮料
                        MainData.LeftUpGreaseX.MoveAbsPosBaseAuto(ptMeasure.MeasureX);
                        MainData.LeftUpGreaseY.MoveAbsPosBaseAuto(ptMeasure.MeasureY);
                        A6GressTime.ReSet();
                        g_AutoA6GreaseStep = AutoStationStep.Step2;
                    }
                    break;
                case AutoStationStep.Step2:
                    {
                        if (MainData.LeftUpGreaseX.m_bNormalStop && MainData.LeftUpGreaseY.m_bNormalStop
                            && MainData.LeftUpGreaseZ.m_bNormalStop && A6GressTime.DelayS(0.1))
                        {
                            MeasurePointPara ptMeasure = GetA6MeasurePoint(_a6MeasureIdx);
                            if (ptMeasure == null)
                            {
                                g_AutoA6GreaseStep = AutoStationStep.Step5;
                                break;
                            }
                            MainData.LeftUpGreaseZ.MoveAbsPosBaseAuto(ptMeasure.MeasureZ);
                            A6GressTime.ReSet();
                            g_AutoA6GreaseStep = AutoStationStep.Step3;
                        }
                    }
                    break;
                case AutoStationStep.Step3:     // 读测高值 → 与基准值/偏差值比较判定；失败暂停等人处理后原地重测
                    {
                        if (!(MainData.LeftUpGreaseZ.m_bNormalStop && A6GressTime.DelayS(0.3)))   // 停稳 + 等激光值稳定
                            break;

                        MeasurePointPara ptMeasure = GetA6MeasurePoint(_a6MeasureIdx);
                        if (ptMeasure == null)
                        {
                            g_AutoA6GreaseStep = AutoStationStep.Step4;
                            break;
                        }
                        int iNo = _a6MeasureIdx + 1;      // 界面上的点号（1 起）
                        //===== 2026-12-20 修改：空跑时忽略测高 NG（超差/读取失败都不报警、不计失败次数、不置 NG），
                        //                       实测值照常记录，直接进 Step4；原判定逻辑保持不变 =====
                        if (Para_System.bSimulaiton)
                        {
                            double dHighSim;
                            if (MainData.ReadHigh(1, out dHighSim))
                            {
                                A6LastGlueHigh = dHighSim;
                                Logger.GetInstance().Info($"A6空跑忽略测高判定，点{iNo} 实测={dHighSim:F3} 基准={ptMeasure.BaseMeasureZ:F3} 允许偏差={ptMeasure.MeasureZLimit:F3}");
                            }
                            else
                            {
                                Logger.GetInstance().Info($"A6空跑忽略测高读取失败，点{iNo}（基恩士 ID02 无有效值）");
                            }
                            _a6MeasureFailCount = 0;
                            g_AutoA6GreaseStep = AutoStationStep.Step4;
                            break;
                        }
                        double dHigh;
                        string strExtra = $" 点{iNo} 产品码：{TableA[6].Code}";
                        if (MainData.ReadHigh(1, out dHigh))            // 下标 1 = A6工位（基恩士 ID02）
                        {
                            A6LastGlueHigh = dHigh;

                            // 判定：|实测 - 基准值Z| > 偏差值Z → 超差（基准/偏差填 0 也照样按公式判定）
                            double dLimit = Math.Abs(ptMeasure.MeasureZLimit);
                            if (Math.Abs(dHigh - ptMeasure.BaseMeasureZ) > dLimit)
                            {
                                if (A6StepFail(ref _a6MeasureFailCount, 1, "测高超差", $"点{iNo} 实测{dHigh:F3}mm 基准{ptMeasure.BaseMeasureZ:F3}mm 允许偏差±{dLimit:F3}mm", strExtra))
                                    break;      // 未到上限：已报警卡流程，人工处理后原地重测本点
                                TableA[6].NG = true;    // 达到失败次数：输出 NG，继续走下一个点
                            }
                            else
                            {
                                _a6MeasureFailCount = 0;
                                Logger.GetInstance().Info($"A6测高通过，点{iNo} 实测={dHigh:F3} 基准={ptMeasure.BaseMeasureZ:F3} 允许偏差={dLimit:F3}");
                            }
                        }
                        else
                        {
                            if (A6StepFail(ref _a6MeasureFailCount, 1, "测高读取失败", "基恩士 ID02 无有效值", strExtra))
                                break;      // 未到上限：已报警卡流程，人工处理后原地重测本点
                            TableA[6].NG = true;        // 达到失败次数：输出 NG，继续走下一个点
                        }
                        g_AutoA6GreaseStep = AutoStationStep.Step4;
                    }
                    break;
                case AutoStationStep.Step4:     // Z 抬回安全高度 → 下一个测高点（没有则回 Step1 → Step5 进点胶）
                    {
                        if (!(MainData.LeftUpGreaseZ.m_bNormalStop && A6GressTime.DelayS(0.1))) break;
                        MainData.LeftUpGreaseZ.MoveAbsPosBaseAuto(AStaionPos.A6Grease.WaitZ);
                        _a6MeasureIdx++;
                        _a6MeasureFailCount = 0;    // 换到下一个测高点，失败次数重新计
                        A6GressTime.ReSet();
                        g_AutoA6GreaseStep = AutoStationStep.Step1;
                    }
                    break;
                #endregion

                #region 1.1 点胶引导（A6 必须走视觉引导，不是可选项）
                case AutoStationStep.Step5:     // 强制进入视觉引导（不判断 Para_System.bUseA3ImagAlign，也不走示教值兜底）
                    {
                        g_AutoA6GreaseStep = AutoStationStep.Step6;
                    }
                    break;
                case AutoStationStep.Step6:     // Z 回安全高度 + X 到拍照位（A6GreasePos 无 UpPhotoY，Y 保持不动）
                    {
                        if (!(MainData.LeftUpGreaseZ.m_bStop && MainData.LeftUpGreaseX.m_bStop && MainData.LeftUpGreaseY.m_bStop))
                            break;

                        MainData.LeftUpGreaseX.MoveAbsPosBaseAuto(AStaionPos.A6Grease.UpPhotoX);
                        MainData.LeftUpGreaseZ.MoveAbsPosBaseAuto(AStaionPos.A6Grease.WaitZ);
                        g_AutoA6GreaseStep = AutoStationStep.Step7;
                    }
                    break;
                case AutoStationStep.Step7:     // 等 X/Z 到位 → Z 下到拍照高度
                    {
                        if (MainData.LeftUpGreaseX.m_bNormalStop && MainData.LeftUpGreaseY.m_bNormalStop
                            && MainData.LeftUpGreaseZ.m_bNormalStop && A6GressTime.DelayS(0.1))
                        {
                            MainData.LeftUpGreaseZ.MoveAbsPosBaseAuto(AStaionPos.A6Grease.UpPhotoZ);
                            g_AutoA6GreaseStep = AutoStationStep.Step8;
                        }
                    }
                    break;
                case AutoStationStep.Step8:     // 触发上相机拍照
                    {
                        if (MainData.LeftUpGreaseZ.m_bNormalStop && A6GressTime.DelayS(0.2))   // 停稳再拍，避免拖影
                        {
                            InspectLocal.ResetALgo();
                            MainData.SsetSingleCamPara(MainData.AG2DispenseCam, InspectLocal.CamPara);
                            MainData.AG2DispenseCam.SoftTrigger();
                            A6GressTime.ReSet();           // 从"触发拍照"开始计 3s 视觉超时（Step9 用）
                            g_AutoA6GreaseStep = AutoStationStep.Step9;
                        }
                    }
                    break;
                case AutoStationStep.Step9:     // 判定拍照结果；失败暂停等人处理后同位置重拍，达到次数输出NG
                    {
                        if (InspectLocal.AlgoDone)
                        {
                            if (!InspectLocal.AlgoOK)
                            {
                                if (A6StepFail(ref _a6AlignFailCount, 2, "涂脂引导拍照", "上相机NG", $" 产品码：{TableA[6].Code}"))
                                {
                                    g_AutoA6GreaseStep = AutoStationStep.Step8;     // 未到上限：回 Step8 重新拍照，暂停等人工处理
                                    break;
                                }
                                // 达到失败次数：输出 NG
                                TableA[6].A_GreaseOK = false;
                                TableA[6].NG = true;
                                AlarmManager.AddAlarm("A6涂脂引导（上相机NG）", level: 2, source: "A6上层涂脂模块");
                                Logger.GetInstance().Error($"A6涂脂引导NG，产品码：{TableA[6].Code}");
                                g_AutoA6GreaseStep = AutoStationStep.Step9_1;
                            }
                            else
                            {
                                _a6AlignFailCount = 0;
                                TableA[6].A_GreaseOK = true;
                                //计算结果
                                HHomMat2D hHomMat2D = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));
                                double ImageX = InspectLocal.AlgoReasult.Col[0];
                                double ImageY = InspectLocal.AlgoReasult.Row[0];
                                double Angle = InspectLocal.AlgoReasult.Rad[0];
                                hHomMat2D.VectorAngleToRigid(MainData.A6DispenseTeach.MarkImageY, MainData.A6DispenseTeach.MarkImageX, 0, ImageY, ImageX, Angle);
                                MainData.A6DispenseTeach.GetNewDispensPos(hHomMat2D);
                                MainData.A6DispenseTeach.GetNewWroldPos(MainData.AG2DispenseCam.dScale);    // 图像坐标换算机械坐标
                                g_AutoA6GreaseStep = AutoStationStep.Step9_1;
                            }
                        }
                        else if (A6GressTime.DelayS(3.0))          // 视觉超时也算拍照失败
                        {
                            if (A6StepFail(ref _a6AlignFailCount, 2, "涂脂引导拍照", "3s 内未返回结果", $" 产品码：{TableA[6].Code}"))
                            {
                                g_AutoA6GreaseStep = AutoStationStep.Step8;     // 未到上限：回 Step8 重新拍照，暂停等人工处理
                                break;
                            }
                            // 达到失败次数：输出 NG
                            TableA[6].A_GreaseOK = false;
                            TableA[6].NG = true;
                            AlarmManager.AddAlarm("A6涂脂引导拍照超时（3s 内未返回结果）", level: 2, source: "A6上层涂脂模块");
                            Logger.GetInstance().Error($"A6涂脂引导拍照超时，产品码：{TableA[6].Code}");
                            g_AutoA6GreaseStep = AutoStationStep.Step9_1;
                        }
                    }
                    break;
                case AutoStationStep.Step9_1:   // Z 抬回安全高度
                    {
                        if (MainData.LeftUpGreaseZ.m_bNormalStop && A6GressTime.DelayS(0.1))
                        {
                            MainData.LeftUpGreaseZ.MoveAbsPosBaseAuto(AStaionPos.A6Grease.WaitZ);
                            if (InspectLocal.AlgoOK)
                            {
                                g_AutoA6GreaseStep = AutoStationStep.Step10;
                            }
                            else
                            {
                                g_AutoA6GreaseStep = AutoStationStep.StepWait;
                            }
                        }
                    }
                    break;
                #endregion

                #region 2. 点胶（YKGroupA6 + A6DispenseTeach + Output_左上层涂脂开始）
                case AutoStationStep.Step10:    // 启动点胶
                    {
                        if (!(MainData.LeftUpGreaseX.m_bStop && MainData.LeftUpGreaseY.m_bStop && MainData.LeftUpGreaseZ.m_bStop))
                            break;
                        g_AutoA6GreaseStep = AutoStationStep.Step11;
                    }
                    break;
                case AutoStationStep.Step11:
                    {
                        if (!(MainData.LeftUpGreaseX.m_bStop && MainData.LeftUpGreaseY.m_bStop && MainData.LeftUpGreaseZ.m_bStop))
                            break;

                        MainData.LeftUpGreaseX.MoveAbsPosBaseAuto(MainData.A6DispenseTeach.NewDispenMovePara[1].OutStartX);
                        MainData.LeftUpGreaseY.MoveAbsPosBaseAuto(MainData.A6DispenseTeach.NewDispenMovePara[1].OutStartY);
                        g_AutoA6GreaseStep = AutoStationStep.Step12;
                    }
                    break;
                case AutoStationStep.Step12:
                    {
                        if (MainData.LeftUpGreaseX.m_bStop && MainData.LeftUpGreaseY.m_bStop && A6GressTime.DelayS(0.2))
                        {
                            MainData.YKGroupA6.Init(MainData.LeftUpGreaseX.m_AxisID, MainData.LeftUpGreaseY.m_AxisID, MainData.LeftUpGreaseZ.m_AxisID);
                            g_AutoA6GreaseStep = AutoStationStep.Step13;
                        }
                    }
                    break;
                case AutoStationStep.Step13:
                    {
                        if (A6GressTime.DelayS(0.2))
                        {
                            //MainData.A6DispenseTeach.SetGlobalPos(MainData.YKGroupA6, MainData.Output_左上层涂脂开始);
                            //===== 2026-12-20 修改：空跑时传 Para_System.bSimulaiton，点胶轨迹按 Z=0 动作且不下发开/关胶输出（不喷胶）=====
                            MainData.A6DispenseTeach.SetGlobalPos(MainData.YKGroupA6, MainData.Output_左上层涂脂开始, Para_System.bSimulaiton);
                            g_AutoA6GreaseStep = AutoStationStep.Step14;
                        }
                    }
                    break;
                case AutoStationStep.Step14:
                    {
                        if (A6GressTime.DelayS(0.2))
                        {
                            MainData.YKGroupA6.Start();
                            g_AutoA6GreaseStep = AutoStationStep.Step15;
                        }
                    }
                    break;
                case AutoStationStep.Step15:
                    {
                        MainData.YKGroupA6.GetStatus();
                        if (MainData.YKGroupA6.点胶Status.Done != 0 && A6GressTime.DelayS(0.5))
                        {
                            g_AutoA6GreaseStep = AutoStationStep.Step16;
                        }
                    }
                    break;
                case AutoStationStep.Step16:
                    {
                        if (MainData.LeftUpGreaseZ.m_bStop)
                        {
                            MainData.LeftUpGreaseZ.MoveAbsPosBaseAuto(0);
                            g_AutoA6GreaseStep = AutoStationStep.Step20;
                        }
                    }
                    break;
                #endregion

                #region 3. 涂脂检测（AG2DispenseCam：拍照位 UpPhotoX / UpPhotoZ）
                case AutoStationStep.Step20:    // XY 到拍照位（Z 保持安全高度平移）
                    {
                        if (!(MainData.LeftUpGreaseZ.m_bStop && MainData.LeftUpGreaseX.m_bStop && MainData.LeftUpGreaseY.m_bStop))
                            break;

                        MainData.LeftUpGreaseX.MoveAbsPosBaseAuto(AStaionPos.A6Grease.UpPhotoX);   // A6 无 UpPhotoY，Y 保持不动
                        MainData.LeftUpGreaseY.MoveAbsPosBaseAuto(0);   // A6 无 UpPhotoY，Y 保持不动
                        MainData.LeftUpGreaseZ.MoveAbsPosBaseAuto(AStaionPos.A6Grease.WaitZ);
                        g_AutoA6GreaseStep = AutoStationStep.Step21;
                    }
                    break;
                case AutoStationStep.Step21:    // 等 XY 到位 → Z 下到拍照高度
                    {
                        if (MainData.LeftUpGreaseX.m_bNormalStop && MainData.LeftUpGreaseY.m_bNormalStop
                            && MainData.LeftUpGreaseZ.m_bNormalStop && A6GressTime.DelayS(0.1))
                        {
                            MainData.LeftUpGreaseZ.MoveAbsPosBaseAuto(AStaionPos.A6Grease.UpPhotoZ);
                            g_AutoA6GreaseStep = AutoStationStep.Step22;
                        }
                    }
                    break;
                case AutoStationStep.Step22:    // 触发上相机拍照
                    {
                        if (MainData.LeftUpGreaseZ.m_bNormalStop && A6GressTime.DelayS(0.2))   // 停稳再拍，避免拖影
                        {
                            InspectGlue.ResetALgo();
                            MainData.SsetSingleCamPara(MainData.AG2DispenseCam, InspectGlue.CamPara);
                            MainData.AG2DispenseCam.SoftTrigger();
                            A6GressTime.ReSet();           // 从"触发拍照"开始计 3s 视觉超时（Step23 用）
                            g_AutoA6GreaseStep = AutoStationStep.Step23;
                        }
                    }
                    break;
                case AutoStationStep.Step23:    // 判定检测结果；失败暂停等人处理后同位置重拍，达到次数输出NG
                    {
                        if (InspectGlue.AlgoDone)
                        {
                            if (InspectGlue.AlgoOK)
                            {
                                _a6GlueCheckFailCount = 0;
                                TableA[6].A_GreaseOK = true;
                                g_AutoA6GreaseStep = AutoStationStep.Step24;
                            }
                            else
                            {
                                if (A6StepFail(ref _a6GlueCheckFailCount, 3, "涂脂检测拍照", "上相机NG", $" 产品码：{TableA[6].Code}"))
                                {
                                    g_AutoA6GreaseStep = AutoStationStep.Step22;  // 未到上限：回 Step22 重新拍照，暂停等人工处理
                                    break;
                                }
                                // 达到失败次数：输出 NG
                                TableA[6].A_GreaseOK = false;
                                TableA[6].NG = true;
                                AlarmManager.AddAlarm("A6涂脂检测NG（上相机）", level: 2, source: "A6上层涂脂模块");
                                Logger.GetInstance().Error($"A6涂脂检测NG，产品码：{TableA[6].Code}");
                                g_AutoA6GreaseStep = AutoStationStep.Step24;
                            }
                        }
                        else if (A6GressTime.DelayS(3.0))          // 视觉超时也算拍照失败
                        {
                            if (A6StepFail(ref _a6GlueCheckFailCount, 3, "涂脂检测拍照", "3s 内未返回结果", $" 产品码：{TableA[6].Code}"))
                            {
                                g_AutoA6GreaseStep = AutoStationStep.Step22;  // 未到上限：回 Step22 重新拍照，暂停等人工处理
                                break;
                            }
                            // 达到失败次数：输出 NG
                            TableA[6].A_GreaseOK = false;
                            TableA[6].NG = true;
                            AlarmManager.AddAlarm("A6涂脂检测超时（3s 内未返回结果）", level: 2, source: "A6上层涂脂模块");
                            Logger.GetInstance().Error($"A6涂脂检测拍照超时，产品码：{TableA[6].Code}");
                            g_AutoA6GreaseStep = AutoStationStep.Step24;
                        }
                    }
                    break;
                case AutoStationStep.Step24:    // Z 抬回安全高度
                    {
                        if (MainData.LeftUpGreaseZ.m_bNormalStop && A6GressTime.DelayS(0.1))
                        {
                            MainData.LeftUpGreaseZ.MoveAbsPosBaseAuto(AStaionPos.A6Grease.WaitZ);
                            g_AutoA6GreaseStep = AutoStationStep.Step30;
                        }
                    }
                    break;
                #endregion

                case AutoStationStep.Step30:    // 记录结果 → 状态 = 6
                    {
                        if (!(MainData.LeftUpGreaseZ.m_bNormalStop || A6GressTime.DelayS(2.0))) break;

                        // A_GreaseOK / NG 已在各分支写好，这里只推进穴位状态（下游工位据此判断能不能干活）
                        TableA[6].Status = AStat.GreaseDone;    // 涂脂完成 == 可交接
                        g_AutoA6GreaseStep = AutoStationStep.StepWait;
                    }
                    break;
            }
        }


        /// <summary>
        /// A6 测高/拍照失败统一处理（2026-12-19 新增，写法同 A3StepFail）：
        ///   失败次数 +1；未达上限 → level 1 报警暂停（卡流程），由调用方把步骤号回退/停在原地；
        ///   达到上限 → 只记日志返回 false，由调用方输出 NG 并继续流程。
        /// 上限取系统参数「连续拍照NG上限次数」Para_System.PhotoContinueNGLimit（<=0 时按默认 2 次）。
        /// </summary>
        /// <param name="nFail">该类失败计数（ref 传入静态字段）</param>
        /// <param name="nHold">重试等待类型：1=测高、2=引导拍照、3=检测拍照（仅作标识保留）</param>
        /// <param name="strWhat">失败名称（用于报警/日志）</param>
        /// <param name="strReason">本次失败原因</param>
        /// <param name="strExtra">附加信息（点号/产品码）</param>
        /// <returns>true=未到上限，已报警卡流程等人工处理；false=达到上限，调用方输出 NG</returns>
        private static bool A6StepFail(ref int nFail, int nHold, string strWhat, string strReason, string strExtra)
        {
            nFail++;
            int nLimit = Para_System.PhotoContinueNGLimit;
            if (nLimit <= 0) nLimit = 2;
            if (nFail < nLimit)
            {
                AlarmManager.AddAlarm($"A6{strWhat}失败（第{nFail}次，{strReason}），请人工处理后重新启动重试", level: 1, source: "A6上层涂脂模块");
                Logger.GetInstance().Error($"A6{strWhat}失败（第{nFail}/{nLimit}次，{strReason}）{strExtra}");
                return true;
            }
            Logger.GetInstance().Error($"A6{strWhat}连续失败{nFail}次（{strReason}），输出NG{strExtra}");
            return false;
        }

        /// <summary>
        /// 找 fromIndex 起下一个“启用且已示教”的 A6 测高点，返回下标；没有返回 -1。
        /// ===== 2026-12-19 新增：配合按参数表 HighMeasureList 逐点测高（同 A3 FindNextA3MeasurePoint）=====
        /// 条件：UseMeasure(启用) && IsTaught(X/Y/Z 不全为 0)，避免带着 0 坐标动机构。
        /// </summary>
        private static int FindNextA6MeasurePoint(int fromIndex)
        {
            List<MeasurePointPara> list = AStaionPos.A6Grease.HighMeasureList;
            if (list == null) return -1;
            for (int i = Math.Max(0, fromIndex); i < list.Count; i++)
            {
                MeasurePointPara p = list[i];
                if (p != null && p.UseMeasure && p.IsTaught) return i;
            }
            return -1;
        }

        /// <summary>
        /// 取 A6 第 index 个测高点参数；越界/空返回 null。
        /// ===== 2026-12-19 新增：配合按参数表 HighMeasureList 逐点测高（同 A3 GetA3MeasurePoint）=====
        /// </summary>
        private static MeasurePointPara GetA6MeasurePoint(int index)
        {
            List<MeasurePointPara> list = AStaionPos.A6Grease.HighMeasureList;
            if (list == null || index < 0 || index >= list.Count) return null;
            return list[index];
        }

        /// <summary>
        /// A6 上层涂脂工位回零（模板同 HomeA1）：
        ///   Z 先抬起 → 其它轴（需要回原的回原 / 不需要的直接走 0）→ 气缸回原点 + 输出全关 → HomeDone
        /// </summary>
        public static void HomeA6()
        {
            switch (g_A6Home)
            {
                case StationHomeStep.Step0:     // Z 轴先抬起
                    {
                        if (MainData.LeftUpGreaseZ.m_bStop)
                        {
                            //左上层涂脂Z：不需要回零，直接走0位（抬起）
                            MainData.LeftUpGreaseZ.MoveAbsPosBaseManual(0);
                            g_A6Home = StationHomeStep.Step1;
                        }
                    }
                    break;
                case StationHomeStep.Step1:     // 等 Z 轴抬起到位
                    {
                        if (MainData.LeftUpGreaseZ.m_bNormalStop)
                        {
                            g_A6Home = StationHomeStep.Step2;
                        }
                    }
                    break;
                case StationHomeStep.Step2:     // 其它轴动作：需要回原的回原，不需要回原的直接走0位
                    {
                        if (MainData.LeftUpGreaseX.m_bStop && MainData.LeftUpGreaseY.m_bStop && MainData.LeftUpWipeR.m_bStop)
                        {
                            //不需要回原的：直接走0位
                            MainData.LeftUpGreaseX.MoveAbsPosBaseManual(0);

                            //需要回原的：回零
                            MainData.LeftUpGreaseY.HomeMove();
                            MainData.LeftUpWipeR.HomeMove();

                            g_A6Home = StationHomeStep.Step3;
                        }
                    }
                    break;
                case StationHomeStep.Step3:     // 等回零/到位完成
                    {
                        bool HomeDone1 = MainData.LeftUpGreaseX.m_bNormalStop;
                        bool HomeDone2 = MainData.LeftUpGreaseY.CheckHomeDone() && MainData.LeftUpWipeR.CheckHomeDone();
                        if (HomeDone1 && HomeDone2)
                        {
                            g_A6Home = StationHomeStep.Step4;
                        }
                    }
                    break;
                case StationHomeStep.Step4:     // 气缸回原点 + 输出全关
                    {
                        MainData.DCyl_左上层擦脂.CylMoveToM(false);            //左上层擦脂：回原点
                        Logic.SetOutPutOff(MainData.Output_左上层涂脂开始);   //停止涂脂

                        g_A6Home = StationHomeStep.HomeDone;
                    }
                    break;
                case StationHomeStep.Step5:     // 气缸回原点 + 输出全关
                    {
                        if (MainData.DCyl_左上层擦脂.CheckCylinderStsO())
                        {
                            Logic.SetOutPutOff(MainData.Output_左上层涂脂开始);   //停止涂脂
                            g_A6Home = StationHomeStep.HomeDone;
                        }
                    }
                    break;
            }

        }


    }
}
