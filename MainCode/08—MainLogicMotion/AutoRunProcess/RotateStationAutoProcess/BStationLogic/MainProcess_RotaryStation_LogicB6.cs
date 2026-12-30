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
        //===== 2026-12-07 整理：本行原来是孤立的文档注释结尾（只有 </summary> 没有开头），改成普通注释，避免编译告警 =====
        // </summary>
        /// <summary>B6 最近一次测高值（mm，基恩士 ID03）。多点测高时保留最后一个测点的实测值；多点数据暂不单独保存。</summary>
        public static double B6LastGlueHigh = 0;    // 最近一次测高值（辅助数据，暂只记录不判定）

        private static int _b6MeasureIdx = 0;            // 下一个要查找 / 当前正在测的测高点下标
        private static int _b6MeasureFailCount = 0;      // 当前测高点已失败次数（读取失败/超差）
        private static int _b6AlignFailCount = 0;        // 点胶引导拍照已失败次数（NG/超时）
        private static bool _b6MeasureWarned = false;

        //===== 2026-12-19 修改：参考 Logic_AutoA3Glue 重写 B6 涂胶流程（逐点测高 → 强制视觉引导 → 点胶 → 抬 Z 收尾 → 失败重试）；
        //      与 A3 的区别：① B6 必须走视觉引导，不设开关；② B6 无涂胶检测上相机（检测在 B7 固化后做），A3 的 Step20~24 检测段不适用；
        //      旧流程整体保留在下面注释里 =====
        /// <summary>
        /// B6 涂胶工位（状态 → 6 = GreaseDone），流程与 A3 对齐：
        ///   Step0 门控 → Step0_1 测高开关 → Step1~4 按 10 个测高点逐个测高（失败暂停重测/达到次数 NG）
        ///   → Step5 强制进视觉引导 → Step6~9_1 上相机拍照定位、重拍与 NG 处理
        ///   → Step10~16 点胶（YKGroupB6 + B6DispenseTeach + Output_右点胶开始）
        ///   → Step16/Step30 抬 Z、置状态 GreaseDone（B 侧涂胶检测由 B7 固化后 BCrueInspectCam 统一判）。
        /// </summary>
        public static void Logic_AutoB6Grease()
        {
            StationCost.Tick("B6涂胶", g_AutoB6GreaseStep);                              // 工位耗时统计(每拍一行)
            VisionAbstract InspectLocal = MainData.BDispenseCamDeal.ToolList[0];         //点胶上引导
            if (Logic.MachinePauseFlag && g_AutoB6GreaseStep != AutoStationStep.Step11) return;

            switch (g_AutoB6GreaseStep)
            {
                case AutoStationStep.StepWait:
                    break;

                case AutoStationStep.Step0:
                    {
                        if (StationGate(TableB[6], 6, ref g_AutoB6GreaseStep) != StationGateResult.Work)
                            break;
                        B6GriseTimer.ReSet();
                        g_AutoB6GreaseStep = AutoStationStep.Step0_1;
                    }
                    break;
                case AutoStationStep.Step0_1:
                    {
                        if (Para_System.bUseMeasureHigh)
                        {
                            _b6MeasureIdx = 0;
                            _b6MeasureFailCount = 0;
                            _b6AlignFailCount = 0;
                            g_AutoB6GreaseStep = AutoStationStep.Step1;
                        }
                        else
                        {
                            g_AutoB6GreaseStep = AutoStationStep.Step5;
                        }
                    }
                    break;
                #region 1. 测高（按 10 个测高点参数逐点测；点胶前记录基准高度）
                case AutoStationStep.Step1:     // 取下一个可用测高点 → Z 回安全高度 + XY 到该点测高位
                    {
                        if (!(MainData.RightGlueZ.m_bNormalStop && MainData.RightGlueX.m_bNormalStop && MainData.RightGlueY.m_bNormalStop))
                            break;

                        int iPoint = FindNextB6MeasurePoint(_b6MeasureIdx);
                        if (iPoint < 0)
                        {
                            // 只有“从一开始就没有可用点”才提示一次；测完最后一个点回到这里不提示
                            if (_b6MeasureIdx == 0 && !_b6MeasureWarned)
                            {
                                _b6MeasureWarned = true;
                                Logger.GetInstance().Warning("B6测高：HighMeasureList 里没有“启用且已示教”的测高点，本次跳过测高");
                            }
                            g_AutoB6GreaseStep = AutoStationStep.Step5;
                            break;
                        }
                        _b6MeasureWarned = false;
                        _b6MeasureIdx = iPoint;

                        MeasurePointPara ptMeasure = GetB6MeasurePoint(_b6MeasureIdx);
                        if (ptMeasure == null)
                        {
                            g_AutoB6GreaseStep = AutoStationStep.Step5;
                            break;
                        }
                        MainData.RightGlueZ.MoveAbsPosBaseAuto(BStaionPos.B6Grease.WaitZ);   // Z 先回安全高度，避免平移刮料
                        MainData.RightGlueX.MoveAbsPosBaseAuto(ptMeasure.MeasureX);
                        MainData.RightGlueY.MoveAbsPosBaseAuto(ptMeasure.MeasureY);
                        B6GriseTimer.ReSet();
                        g_AutoB6GreaseStep = AutoStationStep.Step2;
                    }
                    break;
                case AutoStationStep.Step2:
                    {
                        if (MainData.RightGlueX.m_bNormalStop && MainData.RightGlueY.m_bNormalStop
                            && MainData.RightGlueZ.m_bNormalStop && B6GriseTimer.DelayS(0.1))
                        {
                            MeasurePointPara ptMeasure = GetB6MeasurePoint(_b6MeasureIdx);
                            if (ptMeasure == null)
                            {
                                g_AutoB6GreaseStep = AutoStationStep.Step5;
                                break;
                            }
                            MainData.RightGlueZ.MoveAbsPosBaseAuto(ptMeasure.MeasureZ);
                            B6GriseTimer.ReSet();
                            g_AutoB6GreaseStep = AutoStationStep.Step3;
                        }
                    }
                    break;
                case AutoStationStep.Step3:     // 读测高值 → 与基准值/偏差值比较判定；失败暂停等人处理后原地重测
                    {
                        if (!(MainData.RightGlueZ.m_bNormalStop && B6GriseTimer.DelayS(0.3)))   // 停稳 + 等激光值稳定
                            break;

                        MeasurePointPara ptMeasure = GetB6MeasurePoint(_b6MeasureIdx);
                        if (ptMeasure == null)
                        {
                            g_AutoB6GreaseStep = AutoStationStep.Step4;
                            break;
                        }
                        int iNo = _b6MeasureIdx + 1;      // 界面上的点号（1 起）
                        //===== 2026-12-20 修改：空跑时忽略测高 NG（超差/读取失败都不报警、不计失败次数、不置 NG），
                        //                       实测值照常记录，直接进 Step4；原判定逻辑保持不变 =====
                        if (Para_System.bSimulaiton)
                        {
                            double dHighSim;
                            if (MainData.ReadHigh(2, out dHighSim))
                            {
                                B6LastGlueHigh = dHighSim;
                                Logger.GetInstance().Info($"B6空跑忽略测高判定，点{iNo} 实测={dHighSim:F3} 基准={ptMeasure.BaseMeasureZ:F3} 允许偏差={ptMeasure.MeasureZLimit:F3}");
                            }
                            else
                            {
                                Logger.GetInstance().Info($"B6空跑忽略测高读取失败，点{iNo}（基恩士 ID03 无有效值）");
                            }
                            _b6MeasureFailCount = 0;
                            g_AutoB6GreaseStep = AutoStationStep.Step4;
                            break;
                        }
                        double dHigh;
                        string strExtra = $" 点{iNo} 产品码：{TableB[6].Code}";
                        if (MainData.ReadHigh(2, out dHigh))            // 下标 2 = B6工位（基恩士 ID03）
                        {
                            B6LastGlueHigh = dHigh;

                            // 判定：|实测 - 基准值Z| > 偏差值Z → 超差（基准/偏差填 0 也照样按公式判定）
                            double dLimit = Math.Abs(ptMeasure.MeasureZLimit);
                            if (Math.Abs(dHigh - ptMeasure.BaseMeasureZ) > dLimit)
                            {
                                if (B6StepFail(ref _b6MeasureFailCount, 1, "测高超差", $"点{iNo} 实测{dHigh:F3}mm 基准{ptMeasure.BaseMeasureZ:F3}mm 允许偏差±{dLimit:F3}mm", strExtra))
                                    break;      // 未到上限：已报警卡流程，人工处理后原地重测本点
                                TableB[6].NG = true;    // 达到失败次数：输出 NG，继续走下一个点
                            }
                            else
                            {
                                _b6MeasureFailCount = 0;
                                Logger.GetInstance().Info($"B6测高通过，点{iNo} 实测={dHigh:F3} 基准={ptMeasure.BaseMeasureZ:F3} 允许偏差={dLimit:F3}");
                            }
                        }
                        else
                        {
                            if (B6StepFail(ref _b6MeasureFailCount, 1, "测高读取失败", "基恩士 ID03 无有效值", strExtra))
                                break;      // 未到上限：已报警卡流程，人工处理后原地重测本点
                            TableB[6].NG = true;        // 达到失败次数：输出 NG，继续走下一个点
                        }
                        g_AutoB6GreaseStep = AutoStationStep.Step4;
                    }
                    break;
                case AutoStationStep.Step4:     // Z 抬回安全高度 → 下一个测高点（没有则回 Step1 → Step5 进点胶）
                    {
                        if (!(MainData.RightGlueZ.m_bNormalStop && B6GriseTimer.DelayS(0.1))) break;
                        MainData.RightGlueZ.MoveAbsPosBaseAuto(BStaionPos.B6Grease.WaitZ);
                        _b6MeasureIdx++;
                        _b6MeasureFailCount = 0;    // 换到下一个测高点，失败次数重新计
                        B6GriseTimer.ReSet();
                        g_AutoB6GreaseStep = AutoStationStep.Step1;
                    }
                    break;
                #endregion

                #region 1.1 点胶引导（B6 必须走视觉引导，不是可选项）
                case AutoStationStep.Step5:     // 强制进入视觉引导（不判断 Para_System.bUseA3ImagAlign，也不走示教值兜底）
                    {
                        g_AutoB6GreaseStep = AutoStationStep.Step6;
                    }
                    break;
                case AutoStationStep.Step6:     // Z 回安全高度 + X 到拍照位（B6GreasePos 无 UpPhotoY，Y 保持不动）
                    {
                        if (!(MainData.RightGlueZ.m_bStop && MainData.RightGlueX.m_bStop && MainData.RightGlueY.m_bStop))
                            break;

                        MainData.RightGlueX.MoveAbsPosBaseAuto(BStaionPos.B6Grease.UpPhotoX);
                        MainData.RightGlueZ.MoveAbsPosBaseAuto(BStaionPos.B6Grease.WaitZ);
                        g_AutoB6GreaseStep = AutoStationStep.Step7;
                    }
                    break;
                case AutoStationStep.Step7:     // 等 X/Z 到位 → Z 下到拍照高度
                    {
                        if (MainData.RightGlueX.m_bNormalStop && MainData.RightGlueY.m_bStop
                            && MainData.RightGlueZ.m_bNormalStop && B6GriseTimer.DelayS(0.1))
                        {
                            MainData.RightGlueZ.MoveAbsPosBaseAuto(BStaionPos.B6Grease.UpPhotoZ);
                            g_AutoB6GreaseStep = AutoStationStep.Step8;
                        }
                    }
                    break;
                case AutoStationStep.Step8:     // 触发上相机拍照
                    {
                        if (MainData.RightGlueZ.m_bNormalStop && B6GriseTimer.DelayS(0.2))   // 停稳再拍，避免拖影
                        {
                            InspectLocal.ResetALgo();
                            MainData.SsetSingleCamPara(MainData.BDispenseCam, InspectLocal.CamPara);
                            MainData.BDispenseCam.SoftTrigger();
                            B6GriseTimer.ReSet();           // 从"触发拍照"开始计 3s 视觉超时（Step9 用）
                            g_AutoB6GreaseStep = AutoStationStep.Step9;
                        }
                    }
                    break;
                case AutoStationStep.Step9:     // 判定拍照结果；失败暂停等人处理后同位置重拍，达到次数输出NG
                    {
                        if (InspectLocal.AlgoDone)
                        {
                            if (!InspectLocal.AlgoOK)
                            {
                                if (B6StepFail(ref _b6AlignFailCount, 2, "涂胶引导拍照", "上相机NG", $" 产品码：{TableB[6].Code}"))
                                {
                                    g_AutoB6GreaseStep = AutoStationStep.Step8;     // 未到上限：回 Step8 重新拍照，暂停等人工处理
                                    break;
                                }
                                // 达到失败次数：输出 NG
                                TableB[6].B_GreaseOK = false;
                                TableB[6].NG = true;
                                AlarmManager.AddAlarm("B6涂胶引导（上相机NG）", level: 2, source: "B6涂胶模块");
                                Logger.GetInstance().Error($"B6涂胶引导NG，产品码：{TableB[6].Code}");
                                g_AutoB6GreaseStep = AutoStationStep.Step9_1;
                            }
                            else
                            {
                                _b6AlignFailCount = 0;
                                TableB[6].B_GreaseOK = true;
                                //计算结果
                                HHomMat2D hHomMat2D = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));
                                double ImageX = InspectLocal.AlgoReasult.Col[0];
                                double ImageY = InspectLocal.AlgoReasult.Row[0];
                                double Angle = InspectLocal.AlgoReasult.Rad[0];
                                hHomMat2D.VectorAngleToRigid(MainData.B6DispenseTeach.MarkImageY, MainData.B6DispenseTeach.MarkImageX, 0, ImageY, ImageX, Angle);
                                Logger.GetInstance().Info($"B6点胶引导识别图像坐标X/Y/Angle:{ImageX};{ImageY},{Angle}");
                                MainData.B6DispenseTeach.GetNewDispensPos(hHomMat2D);
                                MainData.B6DispenseTeach.GetNewWroldPos(MainData.BDispenseCam.dScale);    // 图像坐标换算机械坐标
                                g_AutoB6GreaseStep = AutoStationStep.Step9_1;
                            }
                        }
                        else if (B6GriseTimer.DelayS(3.0))          // 视觉超时也算拍照失败
                        {
                            if (B6StepFail(ref _b6AlignFailCount, 2, "涂胶引导拍照", "3s 内未返回结果", $" 产品码：{TableB[6].Code}"))
                            {
                                g_AutoB6GreaseStep = AutoStationStep.Step8;     // 未到上限：回 Step8 重新拍照，暂停等人工处理
                                break;
                            }
                            // 达到失败次数：输出 NG
                            TableB[6].B_GreaseOK = false;
                            TableB[6].NG = true;
                            AlarmManager.AddAlarm("B6涂胶引导拍照超时（3s 内未返回结果）", level: 2, source: "B6涂胶模块");
                            Logger.GetInstance().Error($"B6涂胶引导拍照超时，产品码：{TableB[6].Code}");
                            g_AutoB6GreaseStep = AutoStationStep.Step9_1;
                        }
                    }
                    break;
                case AutoStationStep.Step9_1:   // Z 抬回安全高度
                    {
                        if (MainData.RightGlueZ.m_bNormalStop && B6GriseTimer.DelayS(0.1))
                        {
                            MainData.RightGlueZ.MoveAbsPosBaseAuto(BStaionPos.B6Grease.WaitZ);
                            if (InspectLocal.AlgoOK)
                            {
                                g_AutoB6GreaseStep = AutoStationStep.Step10;
                            }
                            else
                            {
                                g_AutoB6GreaseStep = AutoStationStep.StepWait;
                            }
                        }
                    }
                    break;
                #endregion

                #region 2. 点胶（YKGroupB6 + B6DispenseTeach + Output_右点胶开始）
                case AutoStationStep.Step10:    // 启动点胶
                    {
                        if (!(MainData.RightGlueX.m_bStop && MainData.RightGlueY.m_bStop && MainData.RightGlueZ.m_bStop))
                            break;
                        g_AutoB6GreaseStep = AutoStationStep.Step11;
                    }
                    break;
                case AutoStationStep.Step11:
                    {
                        if (!(MainData.RightGlueX.m_bStop && MainData.RightGlueY.m_bStop && MainData.RightGlueZ.m_bStop))
                            break;

                        MainData.RightGlueX.MoveAbsPosBaseAuto(MainData.B6DispenseTeach.NewDispenMovePara[1].OutStartX);
                        MainData.RightGlueY.MoveAbsPosBaseAuto(MainData.B6DispenseTeach.NewDispenMovePara[1].OutStartY);
                        OneKeyMoveProcess.MachinePauseFlag = true;
                        g_AutoB6GreaseStep = AutoStationStep.Step12;
                    }
                    break;
                case AutoStationStep.Step12:
                    {
                        if (MainData.RightGlueX.m_bStop && MainData.RightGlueY.m_bStop && B6GriseTimer.DelayS(0.2))
                        {
                            MainData.YKGroupB6.Init(MainData.RightGlueX.m_AxisID, MainData.RightGlueY.m_AxisID, MainData.RightGlueZ.m_AxisID);
                            g_AutoB6GreaseStep = AutoStationStep.Step13;
                        }
                    }
                    break;
                case AutoStationStep.Step13:
                    {
                        if (B6GriseTimer.DelayS(0.2))
                        {
                            MainData.B6DispenseTeach.SetGlobalPos(MainData.YKGroupB6, MainData.Output_右点胶开始, Para_System.bSimulaiton);
                            g_AutoB6GreaseStep = AutoStationStep.Step14;
                        }
                    }
                    break;
                case AutoStationStep.Step14:
                    {
                        if (B6GriseTimer.DelayS(0.2))
                        {
                            MainData.YKGroupB6.Start();
                            g_AutoB6GreaseStep = AutoStationStep.Step15;
                        }
                    }
                    break;
                case AutoStationStep.Step15:
                    {
                        MainData.YKGroupB6.GetStatus();
                        if (MainData.YKGroupB6.点胶Status.Done != 0 && B6GriseTimer.DelayS(0.5))
                        {
                            g_AutoB6GreaseStep = AutoStationStep.Step16;
                        }
                    }
                    break;
                case AutoStationStep.Step16:    // 点胶结束：Z 抬回安全高度 → 收尾（B6 无涂胶检测上相机，A3 的 Step20~24 检测段跳过）
                    {
                        if (MainData.RightGlueZ.m_bStop)
                        {
                            MainData.RightGlueZ.MoveAbsPosBaseAuto( BStaionPos.B6Grease.WaitZ);
                            B6GriseTimer.ReSet();
                            g_AutoB6GreaseStep = AutoStationStep.Step17;
                        }
                    }
                    break;
                case AutoStationStep.Step17:    // 点胶结束：Z 抬回安全高度 → 收尾（B6 无涂胶检测上相机，A3 的 Step20~24 检测段跳过）
                    {
                        if (MainData.RightGlueZ.m_bStop&& MainData.RightGlueX.m_bStop&& MainData.RightGlueY.m_bStop)
                        {
                            MainData.RightGlueX.MoveAbsPosBaseAuto(BStaionPos.B6Grease.UpPhotoX);
                            MainData.RightGlueY.MoveAbsPosBaseAuto(0);
                            B6GriseTimer.ReSet();
                            g_AutoB6GreaseStep = AutoStationStep.Step30;
                        }
                    }
                    break;
                #endregion

                case AutoStationStep.Step30:    // 记录结果 → 状态 = 6
                    {
                        if (MainData.RightGlueX.m_bStop && MainData.RightGlueY.m_bStop&&MainData.RightGlueZ.m_bNormalStop && B6GriseTimer.DelayS(2.0))
                        {
                            // B_GreaseOK / NG 已在各分支写好，这里只推进穴位状态（下游工位据此判断能不能干活）
                            TableB[6].Status = BStat.GreaseDone;
                            g_AutoB6GreaseStep = AutoStationStep.StepWait;
                        }

    
                    }
                    break;
            }
        }


        /// <summary>
        /// B6 测高/拍照失败统一处理（2026-12-19 新增，写法同 A3StepFail）：
        ///   失败次数 +1；未达上限 → level 1 报警暂停（卡流程），由调用方把步骤号回退/停在原地；
        ///   达到上限 → 只记日志返回 false，由调用方输出 NG 并继续流程。
        /// 上限取系统参数「连续拍照NG上限次数」Para_System.PhotoContinueNGLimit（<=0 时按默认 2 次）。
        /// </summary>
        /// <param name="nFail">该类失败计数（ref 传入静态字段）</param>
        /// <param name="nHold">重试等待类型：1=测高、2=引导拍照（仅作标识保留）</param>
        /// <param name="strWhat">失败名称（用于报警/日志）</param>
        /// <param name="strReason">本次失败原因</param>
        /// <param name="strExtra">附加信息（点号/产品码）</param>
        /// <returns>true=未到上限，已报警卡流程等人工处理；false=达到上限，调用方输出 NG</returns>
        private static bool B6StepFail(ref int nFail, int nHold, string strWhat, string strReason, string strExtra)
        {
            nFail++;
            int nLimit = Para_System.PhotoContinueNGLimit;
            if (nLimit <= 0) nLimit = 2;
            if (nFail < nLimit)
            {
                AlarmManager.AddAlarm($"B6{strWhat}失败（第{nFail}次，{strReason}），请人工处理后重新启动重试", level: 1, source: "B6涂胶模块");
                Logger.GetInstance().Error($"B6{strWhat}失败（第{nFail}/{nLimit}次，{strReason}）{strExtra}");
                return true;
            }
            Logger.GetInstance().Error($"B6{strWhat}连续失败{nFail}次（{strReason}），输出NG{strExtra}");
            return false;
        }

        /// <summary>
        /// 找 fromIndex 起下一个“启用且已示教”的 B6 测高点，返回下标；没有返回 -1。
        /// ===== 2026-12-19 新增：配合按参数表 HighMeasureList 逐点测高（同 A3 FindNextA3MeasurePoint）=====
        /// 条件：UseMeasure(启用) && IsTaught(X/Y/Z 不全为 0)，避免带着 0 坐标动机构。
        /// </summary>
        private static int FindNextB6MeasurePoint(int fromIndex)
        {
            List<MeasurePointPara> list = BStaionPos.B6Grease.HighMeasureList;
            if (list == null) return -1;
            for (int i = Math.Max(0, fromIndex); i < list.Count; i++)
            {
                MeasurePointPara p = list[i];
                if (p != null && p.UseMeasure && p.IsTaught) return i;
            }
            return -1;
        }

        /// <summary>
        /// 取 B6 第 index 个测高点参数；越界/空返回 null。
        /// ===== 2026-12-19 新增：配合按参数表 HighMeasureList 逐点测高（同 A3 GetA3MeasurePoint）=====
        /// </summary>
        private static MeasurePointPara GetB6MeasurePoint(int index)
        {
            List<MeasurePointPara> list = BStaionPos.B6Grease.HighMeasureList;
            if (list == null || index < 0 || index >= list.Count) return null;
            return list[index];
        }

        /// <summary>
        /// B6 点胶工位回零（模板同 HomeA1）：
        ///   Z 先抬起 → 其它轴（需要回原的回原 / 不需要的直接走 0）→ 气缸回原点 + 输出全关 → HomeDone
        /// </summary>
        public static void HomeB6()
        {
            switch (g_B6Home)
            {
                case StationHomeStep.Step0:     // Z 轴先抬起
                    {
                        if (MainData.RightGlueZ.m_bStop)
                        {
                            //右点胶Z：不需要回零，直接走0位（抬起）
                            MainData.RightGlueZ.MoveAbsPosBaseManual(0);
                            g_B6Home = StationHomeStep.Step1;
                        }
                    }
                    break;
                case StationHomeStep.Step1:     // 等 Z 轴抬起到位
                    {
                        if (MainData.RightGlueZ.m_bNormalStop)
                        {
                            g_B6Home = StationHomeStep.Step2;
                        }
                    }
                    break;
                case StationHomeStep.Step2:     // 其它轴动作：需要回原的回原，不需要回原的直接走0位
                    {
                        if (MainData.RightGlueX.m_bStop && MainData.RightGlueY.m_bStop && MainData.RightWipeR.m_bStop)
                        {
                            //不需要回原的：直接走0位
                            MainData.RightGlueX.MoveAbsPosBaseManual(0);

                            //需要回原的：回零
                            MainData.RightGlueY.HomeMove();
                            MainData.RightWipeR.HomeMove();

                            g_B6Home = StationHomeStep.Step3;
                        }
                    }
                    break;
                case StationHomeStep.Step3:     // 等回零/到位完成
                    {
                        bool HomeDone1 = MainData.RightGlueX.m_bNormalStop;
                        bool HomeDone2 = MainData.RightGlueY.CheckHomeDone() && MainData.RightWipeR.CheckHomeDone();
                        if (HomeDone1 && HomeDone2)
                        {
                            g_B6Home = StationHomeStep.Step4;
                        }
                    }
                    break;
                case StationHomeStep.Step4:     // 气缸回原点 + 输出全关
                    {
                        MainData.DCyl_右擦胶.CylMoveToM(false);          //右擦胶：回原点
                        Logic.SetOutPutOff(MainData.Output_右点胶开始);   //停止点胶有问题
                        g_B6Home = StationHomeStep.Step5;
                    }
                    break;
                case StationHomeStep.Step5:     // 气缸回原点 + 输出全关
                    {
                        if (MainData.DCyl_右擦胶.CheckCylinderStsO())
                        {
                            g_B6Home = StationHomeStep.HomeDone;
                        }
                    }
                    break;
            }

        }


    }
}
