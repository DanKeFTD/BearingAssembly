using MotionCardDll.YK;
using System;

namespace AttachMachine
{
    public static partial class MainProcess
    {
        // ============================================================================================
        //  针头自动对针流程（XY 对中 + Z 找针尖）
        // ============================================================================================
        //  三个函数除了"用哪组轴 / 哪两路光纤 / 哪个工位的示教值"之外，步骤完全一样：
        //      ① Z 抬到安全高度 → ② XY 先走到对针位置 → ③ Z 降到对针下降位
        //      → ④ X 方向找中心（粗扫 → 二分 → 归中）→ ⑤ Y 方向找中心
        //  【2026-12-24 修改（小步找边界）】X/Y 找中心的边界精化不再用二分：
        //      粗扫找到连续“挡住”的一段后，从这段的起点向左、终点向右按 FineStep 小步走，
        //      走到第一次“不挡”为止；最后一个“挡”点和这个“不挡”点的中点就是边界。
        //      步骤号沿用旧编号：Step15/16（Y 为 Step30/31）做小步精化，Step17/32 不再使用，
        //      二分法旧代码在各自 case 内注释保留。
        //
        //      → ⑥ 中心之后向上抬 Z 找针尖（两路光纤都脱离的那一点就是针尖 Z）
        //      → ⑦ Z 抬回安全高度 → ⑧ 算基准/偏差并落盘
        //
        //  安全设计（三条函数各自都带）：
        //    · 对针位置 X/Y 全为 0 判为未示教，直接报警退出，绝不动作；
        //    · 对针下降位 Z 比安全高度低不到 0.5mm（按 ZDownSign 判方向）判为未示教，拒绝下降；
        //    · 找针尖时上抬行程受 MaxProbeDistance 限制，抬到位还不脱离就报 NG，不会一直往上顶；
        //    · 每一步都有单步超时（默认 15s），超时 → 报警 + 异常收尾（抬 Z）；
        //    · 整机暂停时原地保持且不计超时；整机停止走异常收尾（手动模式下不受整机停止标志影响）。
        //
        //  结果怎么拿（界面 / 以后的工位状态机都读这几个）：
        //      g_A3NeedleAlign.ResultCode      Wait / Running / DoneOK / DoneNG
        //      g_A3NeedleAlign.Result / ErrorMsg
        //      g_A3NeedleAlign.NeedleX/Y/Z     本次针尖基准（mm）
        //      g_A3NeedleAlign.BaselineX/Y/Z   上一次保存的基准
        //      g_A3NeedleAlign.OffsetX/Y/Z     本次 - 基准（第一次对针时全 0）
        //      g_A3NeedleAlign.OutOfTolerance  偏差是否超阈值（只提示，不中断）
        //  （A6 / B6 把 g_A3 换成 g_A6 / g_B6）
        // ============================================================================================

        #region ================= A3 左下层涂脂针 =================

        /// <summary>A3 左下层涂脂针对针 —— 步骤变量（StepWait = 空闲）</summary>
        public static NeedleAlignStep g_AutoA3NeedleAlignStep = NeedleAlignStep.StepWait;

        /// <summary>A3 对针的运行状态（扫描缓存 / 本次结果 / 基准值）</summary>
        public static NeedleAlignState g_A3NeedleAlign = new NeedleAlignState("A3对针");

        private static NeedleAlignPara _a3NeedleAlignPara = null;

        /// <summary>A3 对针工艺参数（懒加载，避免静态初始化顺序问题）</summary>
        public static NeedleAlignPara A3NeedleAlignPara
        {
            get
            {
                if (_a3NeedleAlignPara == null) _a3NeedleAlignPara = NeedleAlignPara.CreateA3();
                return _a3NeedleAlignPara;
            }
        }

        //------------------------------------------------------------------------------ 本工位的轴 / 光纤 / 示教位置
        //  与 Logic_AutoA3Glue 同一口径：直接引用 MainData 与 AStaionPos，参数只有一处来源。
        private static double A3SafeZ { get { return AStaionPos.A3Glue.WaitZ; } }            // 安全高度（等待 Z）
        private static double A3StartX { get { return AStaionPos.A3Glue.CalbNeedleX; } }     // 对针位置 X
        private static double A3StartY { get { return AStaionPos.A3Glue.CalbNeedleY; } }     // 对针位置 Y
        private static double A3DropZ { get { return AStaionPos.A3Glue.CalbNeedleZ; } }      // 对针下降位 Z

        /// <summary>X 对针光纤：true = 针挡住光（SensorReverse 处理常闭型光纤）</summary>
        private static bool A3SensorX
        {
            get
            {
                return MainData.Input_左下层擦脂X对针 != null
                       && (MainData.Input_左下层擦脂X对针.Value != A3NeedleAlignPara.SensorReverse);
            }
        }

        /// <summary>Y 对针光纤：true = 针挡住光</summary>
        private static bool A3SensorY
        {
            get
            {
                return MainData.Input_左下层擦脂Y对针 != null
                       && (MainData.Input_左下层擦脂Y对针.Value != A3NeedleAlignPara.SensorReverse);
            }
        }

        /// <summary>两路光纤都压住针（对中前必须是这个状态，否则说明 Z 没降够 / 针不在工装内）</summary>
        private static bool A3AllOn { get { return A3SensorX && A3SensorY; } }

        /// <summary>两路光纤都脱离（找针尖时以这个状态作为"针尖已到光路以上"）</summary>
        private static bool A3AllOff { get { return !A3SensorX && !A3SensorY; } }

        /// <summary>
        /// A3 左下层涂脂针 —— 自动对针。每个扫描周期调一次（非阻塞），步骤见 g_AutoA3NeedleAlignStep。
        /// </summary>
        public static void Logic_AutoA3NeedleAlign()
        {
            NeedleAlignPara p = A3NeedleAlignPara;      // 工艺参数（搜索范围/步距/超时/阈值）
            NeedleAlignState s = g_A3NeedleAlign;       // 运行状态（扫描缓存/结果/基准）

            //------------------------------------------------------------------ 整机暂停：原地保持
            if (Logic.MachinePauseFlag)
            {
                s.StepTimer.ReSet();        // 暂停期间不计超时，避免恢复后误报警
                return;
            }

            //------------------------------------------------------------------ 整机停止：走异常收尾
            //  手动调试模式（界面【一键对针】）下整机本来就是停止状态，StopFlag 也可能是清料残留的 true，
            //  这时候不能把流程掐掉，否则手动一次都跑不完。
            if (!s.ManualMode && Logic.MachineStopFlag && g_AutoA3NeedleAlignStep != NeedleAlignStep.StepWait)
            {
                s.ErrorMsg = p.Name + " 整机停止，流程中断";
                AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step60);
            }

            //------------------------------------------------------------------ 单步超时监控
            if (g_AutoA3NeedleAlignStep != NeedleAlignStep.StepWait
                && g_AutoA3NeedleAlignStep != NeedleAlignStep.Step50
                && g_AutoA3NeedleAlignStep != NeedleAlignStep.Step60
                && g_AutoA3NeedleAlignStep != NeedleAlignStep.Step61
                && s.StepTimer.DelayS(p.StepTimeoutS))
            {
                AlignFail(ref g_AutoA3NeedleAlignStep, s, p.Name,
                    "超时：卡在 " + (int)g_AutoA3NeedleAlignStep + " 步（>" + p.StepTimeoutS.ToString("0.#") + "s）");
            }

            switch (g_AutoA3NeedleAlignStep)
            {
                //========================================================== 空闲
                case NeedleAlignStep.StepWait:
                    return;

                //========================================================== 入口：参数 + 安全检查
                case NeedleAlignStep.Step0:
                    {
                        s.StartX = A3StartX;
                        s.StartY = A3StartY;
                        s.DropZTarget = A3DropZ;

                        // 2) 未示教保护：对针位置 X/Y 全 0 = 没示教，拒绝动作
                        if (p.CheckPosTaught && s.StartX == 0 && s.StartY == 0)
                        {
                            AlignReject(ref g_AutoA3NeedleAlignStep, s, p.Name,"对针位置未示教（CalbNeedleX/Y 全为 0），流程不执行");
                            return;
                        }

                        // 3) 对针下降位保护：必须比安全高度明显低（按 ZDownSign 判方向），否则视为没示教
                        //    没这一条时，CalbNeedleZ 默认 0 会让 Z 一路跑到最高位，光纤永远压不住针。
                        if (p.CheckPosTaught && (s.DropZTarget - A3SafeZ) * p.ZDownSign < 0.5)
                        {
                            AlignReject(ref g_AutoA3NeedleAlignStep, s, p.Name,
                                "对针下降 Z 未示教或方向不对（CalbNeedleZ=" + s.DropZTarget.ToString("0.000")
                                + "，安全高度 WaitZ=" + A3SafeZ.ToString("0.000") + "，应比安全高度低 ≥0.5mm）");
                            return;
                        }

                        // 4) 清本次结果（基准值保留）+ 置结束码为"执行中"
                        s.Result = false;
                        s.ErrorMsg = "";
                        s.ClearResult();
                        s.ClearScan();
                        s.ResultCode = NeedleAlignResult.Running;

                        // 5) 三轴停稳后才允许动作
                        if (MainData.LeftDownGreaseX.m_bStop && MainData.LeftDownGreaseY.m_bStop
                            && MainData.LeftDownGreaseZ.m_bStop)
                        {
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step1);
                        }
                    }
                    break;

                //========================================================== 1. Z 抬到安全高度
                case NeedleAlignStep.Step1:
                    {
                        if (MainData.LeftDownGreaseZ.m_bNormalStop && MainData.LeftDownGreaseX.m_bNormalStop
                            && MainData.LeftDownGreaseY.m_bNormalStop)
                        {
                            MainData.LeftDownGreaseZ.MoveAbsPosBaseAuto(A3SafeZ);
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step2);
                        }
                    }
                    break;
                case NeedleAlignStep.Step2:
                    {
                        if (MainData.LeftDownGreaseZ.m_bNormalStop && s.ActionTimer.DelayS(0.2))
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step3);
                    }
                    break;

                //========================================================== 2. 先 XY 到对针位置
                case NeedleAlignStep.Step3:
                    {
                        if (MainData.LeftDownGreaseX.m_bNormalStop && MainData.LeftDownGreaseY.m_bNormalStop)
                        {
                            MainData.LeftDownGreaseX.MoveAbsPosBaseAuto(s.StartX);
                            MainData.LeftDownGreaseY.MoveAbsPosBaseAuto(s.StartY);
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step4);
                        }
                    }
                    break;
                case NeedleAlignStep.Step4:
                    {
                        if (MainData.LeftDownGreaseX.m_bNormalStop && MainData.LeftDownGreaseY.m_bNormalStop
                            && AlignInPos(MainData.LeftDownGreaseX, s.StartX, p.PosDeviation)
                            && AlignInPos(MainData.LeftDownGreaseY, s.StartY, p.PosDeviation)
                            && s.ActionTimer.DelayS(p.InPosWaitS))
                        {
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step5);
                        }
                    }
                    break;

                //========================================================== 3. 再降 Z 到对针下降位
                case NeedleAlignStep.Step5:
                    {
                        if (MainData.LeftDownGreaseZ.m_bNormalStop)
                        {
                            MainData.LeftDownGreaseZ.MoveAbsPosBaseAuto(s.DropZTarget);
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step6);
                        }
                    }
                    break;
                case NeedleAlignStep.Step6:
                    {
                        if (!(MainData.LeftDownGreaseZ.m_bNormalStop
                              && AlignInPos(MainData.LeftDownGreaseZ, s.DropZTarget, p.PosDeviation)
                              && s.ActionTimer.DelayS(p.InPosWaitS)))
                            break;

                        // 降到对针位后必须至少有一路光纤压住针，两路都没信号说明针不在工装里 / Z 降得不够
                        if (A3AllOff)
                        {
                            AlignFail(ref g_AutoA3NeedleAlignStep, s, p.Name,
                                "Z 已降到对针位 " + s.DropZTarget.ToString("0.000")
                                + "，但 X/Y 两路光纤都没有信号（对针下降 Z 不够深，或针头不在对针工装内）");
                            break;
                        }
                        if (!A3AllOn)
                        {
                            Logger.GetInstance().Warning(
                                p.Name + " 降到对针位 " + s.DropZTarget.ToString("0.000") + " 时只有一路光纤有信号（X="
                                + A3SensorX + "，Y=" + A3SensorY + "），继续按单侧对中");
                        }

                        s.ScanAxis = 0;                 // 先跑 X 方向
                        AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step10);
                    }
                    break;

                //===== 2026-12-24 修改：标题由“二分精化”改为“小步精化”（原注释保留在下一行）=====
                // 原注释：//========================================================== 4. X 方向：粗扫 + 二分精化 + 归中
                //========================================================== 4. X 方向：粗扫 + 小步精化 + 归中
                case NeedleAlignStep.Step10:
                    {
                        if (p.XSearchRange <= 0)
                        {
                            AlignFail(ref g_AutoA3NeedleAlignStep, s, p.Name, "X 搜索范围必须大于 0");
                            break;
                        }
                        s.ScanStep = p.CoarseStep > 0 ? p.CoarseStep : 0.1;
                        s.ScanLo = s.StartX - p.XSearchRange;
                        s.ScanHi = s.StartX + p.XSearchRange;
                        s.ScanPos = s.ScanLo;
                        s.ClearScan();
                        AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step11);
                    }
                    break;
                case NeedleAlignStep.Step11:
                    {
                        if (MainData.LeftDownGreaseX.m_bNormalStop)
                        {
                            MainData.LeftDownGreaseX.MoveAbsPosBaseAuto(s.ScanPos);
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step12);
                        }
                    }
                    break;
                case NeedleAlignStep.Step12:
                    {
                        if (MainData.LeftDownGreaseX.m_bNormalStop
                            && AlignInPos(MainData.LeftDownGreaseX, s.ScanPos, p.PosDeviation))
                        {
                            s.Poses.Add(s.ScanPos);
                            s.Trigs.Add(A3SensorX);
                            s.ScanIndex++;
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step13);
                        }
                    }
                    break;
                case NeedleAlignStep.Step13:
                    {
                        double next = s.ScanLo + s.ScanIndex * s.ScanStep;
                        if (next > s.ScanHi + 1e-9)
                        {
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step14);
                        }
                        else
                        {
                            s.ScanPos = next;
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step11);
                        }
                    }
                    break;
                case NeedleAlignStep.Step14:
                    {
                        int runStart, runEnd;
                        if (!AlignFindRun(s, s.StartX, "X", out runStart, out runEnd))
                        {
                            AlignFail(ref g_AutoA3NeedleAlignStep, s, p.Name, "X 方向扫描范围内未检测到针（全程无遮挡）");
                            break;
                        }
                        s.RunStart = runStart;
                        s.RunEnd = runEnd;

                        //===== 2026-12-24 修改（小步找边界）：初始化改成“从遮挡段起点向左/终点向右小步走” =====
                        //  旧二分法初始化（保留原文）：
                        // s.RefineEdge = 0;
                        // s.RefineIter = 0;
                        // s.RefA = s.RunStart > 0 ? s.Poses[s.RunStart - 1] : s.Poses[s.RunStart] - s.ScanStep;
                        // s.RefB = s.Poses[s.RunStart];
                        s.FineDir = -1;                                 // -1 = 向左：从第一个“挡住”的粗扫点往外走，找左边界
                        s.FinePos = s.Poses[s.RunStart];                // 起点一定是挡住的粗扫点
                        s.FineLastOn = s.FinePos;                      // 上一个仍挡住的位置
                        s.FineIter = 0;                                 // 当前边界已连续走的步数
                        AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step15);
                    }
                    break;
                //===== 2026-12-24 修改（小步找边界）：本段原二分法 Step15~17 已停用，旧代码原文保留在下方注释里 =====
                //  新做法：从“挡住”的粗扫点出发，每次沿 FineDir 走一个 FineStep；
                //          还挡着就记住位置继续走，第一次不挡时，取“上一个挡点 + 这个不挡点”的中点为边界；
                //          左边界（FineDir=-1）走完后自动换成右边界（FineDir=+1），从遮挡段终点继续往右走。
                case NeedleAlignStep.Step15:
                    {
                        if (MainData.LeftDownGreaseX.m_bNormalStop)
                        {
                            double fine = p.FineStep > 0 ? p.FineStep : 0.01;
                            s.FinePos += s.FineDir * fine;               // 朝感应区外走一个小步
                            MainData.LeftDownGreaseX.MoveAbsPosBaseAuto(s.FinePos);
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step16);
                        }
                    }
                    break;
                case NeedleAlignStep.Step16:
                    {
                        if (MainData.LeftDownGreaseX.m_bNormalStop
                            && AlignInPos(MainData.LeftDownGreaseX, s.FinePos, p.PosDeviation))
                        {
                            bool on = A3SensorX;
                            if (on)
                            {
                                // 还挡住：记住这个挡点，继续往外走
                                s.FineLastOn = s.FinePos;
                                s.FineIter++;
                                // 保护：粗扫已确认遮挡段外一格是不挡的；走完粗扫一个步距再多 2 步仍不脱离，判异常
                                double fine = p.FineStep > 0 ? p.FineStep : 0.01;
                                int maxIter = (int)Math.Ceiling(s.ScanStep / fine) + 2;
                                if (s.FineIter > maxIter)
                                {
                                    AlignFail(ref g_AutoA3NeedleAlignStep, s, p.Name,
                                        "X 边界精化 " + maxIter + " 步后仍未脱离光纤（光纤常挡或针超出扫描范围）");
                                    break;
                                }
                                AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step15);
                                break;
                            }

                            // 不挡：上一个挡点和这个不挡点的中点就是边界
                            double edge = (s.FineLastOn + s.FinePos) / 2;
                            if (s.FineDir < 0)
                            {
                                s.NegEdge = edge;                         // 左边界完成
                                s.FineDir = 1;                            // 换右边界：从遮挡段最后一点往右走
                                s.FinePos = s.Poses[s.RunEnd];
                                s.FineLastOn = s.FinePos;
                                s.FineIter = 0;
                                AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step15);
                            }
                            else
                            {
                                s.PosEdge = edge;                         // 右边界完成
                                s.Width = s.PosEdge - s.NegEdge;
                                s.Center = (s.NegEdge + s.PosEdge) / 2;
                                AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step18);
                            }
                        }
                    }
                    break;
                //                 case NeedleAlignStep.Step15:
                //                     {
                //                         if (MainData.LeftDownGreaseX.m_bNormalStop)
                //                         {
                //                             s.RefMid = (s.RefA + s.RefB) / 2;
                //                             MainData.LeftDownGreaseX.MoveAbsPosBaseAuto(s.RefMid);
                //                             AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step16);
                //                         }
                //                     }
                //                     break;
                //                 case NeedleAlignStep.Step16:
                //                     {
                //                         if (MainData.LeftDownGreaseX.m_bNormalStop
                //                             && AlignInPos(MainData.LeftDownGreaseX, s.RefMid, p.PosDeviation))
                //                         {
                //                             bool on = A3SensorX;
                //                             if (s.RefineEdge == 0)          // 左边界：未遮挡 → 遮挡
                //                             {
                //                                 if (on) s.RefB = s.RefMid;
                //                                 else s.RefA = s.RefMid;
                //                             }
                //                             else                            // 右边界：遮挡 → 未遮挡
                //                             {
                //                                 if (on) s.RefA = s.RefMid;
                //                                 else s.RefB = s.RefMid;
                //                             }
                //                             s.RefineIter++;
                //                             AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step17);
                //                         }
                //                     }
                //                     break;
                //                 case NeedleAlignStep.Step17:
                //                     {
                //                         double fine = p.FineStep > 0 ? p.FineStep : 0.01;
                //                         if (Math.Abs(s.RefB - s.RefA) > fine && s.RefineIter < p.RefineMaxIter)
                //                         {
                //                             AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step15);
                //                             break;
                //                         }
                //
                //                         double edge = (s.RefA + s.RefB) / 2;
                //                         if (s.RefineEdge == 0)
                //                         {
                //                             s.NegEdge = edge;
                //                             s.RefineEdge = 1;
                //                             s.RefineIter = 0;
                //                             s.RefA = s.Poses[s.RunEnd];
                //                             s.RefB = s.RunEnd < s.Poses.Count - 1
                //                                 ? s.Poses[s.RunEnd + 1]
                //                                 : s.Poses[s.RunEnd] + s.ScanStep;
                //                             AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step15);
                //                         }
                //                         else
                //                         {
                //                             s.PosEdge = edge;
                //                             s.Width = s.PosEdge - s.NegEdge;
                //                             s.Center = (s.NegEdge + s.PosEdge) / 2;
                //                             AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step18);
                //                         }
                //                     }
                //                     break;

                case NeedleAlignStep.Step18:
                    {
                        if (MainData.LeftDownGreaseX.m_bNormalStop)
                        {
                            MainData.LeftDownGreaseX.MoveAbsPosBaseAuto(s.Center);
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step19);
                        }
                    }
                    break;
                case NeedleAlignStep.Step19:
                    {
                        if (MainData.LeftDownGreaseX.m_bNormalStop
                            && AlignInPos(MainData.LeftDownGreaseX, s.Center, p.PosDeviation))
                        {
                            s.NeedleX = s.Center;
                            s.NeedleWidthX = s.Width;
                            s.ScanAxis = 1;                 // 切 Y 方向
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step25);
                        }
                    }
                    break;

                //===== 2026-12-24 修改：标题由“二分精化”改为“小步精化”（原注释保留在下一行）=====
                // 原注释：//========================================================== 5. Y 方向：粗扫 + 二分精化 + 归中
                //========================================================== 5. Y 方向：粗扫 + 小步精化 + 归中
                case NeedleAlignStep.Step25:
                    {
                        if (p.YSearchRange <= 0)
                        {
                            AlignFail(ref g_AutoA3NeedleAlignStep, s, p.Name, "Y 搜索范围必须大于 0");
                            break;
                        }
                        s.ScanStep = p.CoarseStep > 0 ? p.CoarseStep : 0.1;
                        s.ScanLo = s.StartY - p.YSearchRange;
                        s.ScanHi = s.StartY + p.YSearchRange;
                        s.ScanPos = s.ScanLo;
                        s.ClearScan();
                        AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step26);
                    }
                    break;
                case NeedleAlignStep.Step26:
                    {
                        if (MainData.LeftDownGreaseY.m_bNormalStop)
                        {
                            MainData.LeftDownGreaseY.MoveAbsPosBaseAuto(s.ScanPos);
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step27);
                        }
                    }
                    break;
                case NeedleAlignStep.Step27:
                    {
                        if (MainData.LeftDownGreaseY.m_bNormalStop
                            && AlignInPos(MainData.LeftDownGreaseY, s.ScanPos, p.PosDeviation))
                        {
                            s.Poses.Add(s.ScanPos);
                            s.Trigs.Add(A3SensorY);
                            s.ScanIndex++;
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step28);
                        }
                    }
                    break;
                case NeedleAlignStep.Step28:
                    {
                        double next = s.ScanLo + s.ScanIndex * s.ScanStep;
                        if (next > s.ScanHi + 1e-9)
                        {
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step29);
                        }
                        else
                        {
                            s.ScanPos = next;
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step26);
                        }
                    }
                    break;
                case NeedleAlignStep.Step29:
                    {
                        int runStart, runEnd;
                        if (!AlignFindRun(s, s.StartY, "Y", out runStart, out runEnd))
                        {
                            AlignFail(ref g_AutoA3NeedleAlignStep, s, p.Name, "Y 方向扫描范围内未检测到针（全程无遮挡）");
                            break;
                        }
                        s.RunStart = runStart;
                        s.RunEnd = runEnd;

                        //===== 2026-12-24 修改（小步找边界）：初始化改成“从遮挡段起点向左/终点向右小步走” =====
                        //  旧二分法初始化（保留原文）：
                        // s.RefineEdge = 0;
                        // s.RefineIter = 0;
                        // s.RefA = s.RunStart > 0 ? s.Poses[s.RunStart - 1] : s.Poses[s.RunStart] - s.ScanStep;
                        // s.RefB = s.Poses[s.RunStart];
                        s.FineDir = -1;                                 // -1 = 向左：从第一个“挡住”的粗扫点往外走，找左边界
                        s.FinePos = s.Poses[s.RunStart];                // 起点一定是挡住的粗扫点
                        s.FineLastOn = s.FinePos;                      // 上一个仍挡住的位置
                        s.FineIter = 0;                                 // 当前边界已连续走的步数
                        AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step30);
                    }
                    break;
                //===== 2026-12-24 修改（小步找边界）：本段原二分法 Step30~32 已停用，旧代码原文保留在下方注释里 =====
                //  新做法：从“挡住”的粗扫点出发，每次沿 FineDir 走一个 FineStep；
                //          还挡着就记住位置继续走，第一次不挡时，取“上一个挡点 + 这个不挡点”的中点为边界；
                //          左边界（FineDir=-1）走完后自动换成右边界（FineDir=+1），从遮挡段终点继续往右走。
                case NeedleAlignStep.Step30:
                    {
                        if (MainData.LeftDownGreaseY.m_bNormalStop)
                        {
                            double fine = p.FineStep > 0 ? p.FineStep : 0.01;
                            s.FinePos += s.FineDir * fine;               // 朝感应区外走一个小步
                            MainData.LeftDownGreaseY.MoveAbsPosBaseAuto(s.FinePos);
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step31);
                        }
                    }
                    break;
                case NeedleAlignStep.Step31:
                    {
                        if (MainData.LeftDownGreaseY.m_bNormalStop
                            && AlignInPos(MainData.LeftDownGreaseY, s.FinePos, p.PosDeviation))
                        {
                            bool on = A3SensorY;
                            if (on)
                            {
                                // 还挡住：记住这个挡点，继续往外走
                                s.FineLastOn = s.FinePos;
                                s.FineIter++;
                                // 保护：粗扫已确认遮挡段外一格是不挡的；走完粗扫一个步距再多 2 步仍不脱离，判异常
                                double fine = p.FineStep > 0 ? p.FineStep : 0.01;
                                int maxIter = (int)Math.Ceiling(s.ScanStep / fine) + 2;
                                if (s.FineIter > maxIter)
                                {
                                    AlignFail(ref g_AutoA3NeedleAlignStep, s, p.Name,
                                        "Y 边界精化 " + maxIter + " 步后仍未脱离光纤（光纤常挡或针超出扫描范围）");
                                    break;
                                }
                                AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step30);
                                break;
                            }

                            // 不挡：上一个挡点和这个不挡点的中点就是边界
                            double edge = (s.FineLastOn + s.FinePos) / 2;
                            if (s.FineDir < 0)
                            {
                                s.NegEdge = edge;                         // 左边界完成
                                s.FineDir = 1;                            // 换右边界：从遮挡段最后一点往右走
                                s.FinePos = s.Poses[s.RunEnd];
                                s.FineLastOn = s.FinePos;
                                s.FineIter = 0;
                                AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step30);
                            }
                            else
                            {
                                s.PosEdge = edge;                         // 右边界完成
                                s.Width = s.PosEdge - s.NegEdge;
                                s.Center = (s.NegEdge + s.PosEdge) / 2;
                                AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step33);
                            }
                        }
                    }
                    break;
                //                 case NeedleAlignStep.Step30:
                //                     {
                //                         if (MainData.LeftDownGreaseY.m_bNormalStop)
                //                         {
                //                             s.RefMid = (s.RefA + s.RefB) / 2;
                //                             MainData.LeftDownGreaseY.MoveAbsPosBaseAuto(s.RefMid);
                //                             AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step31);
                //                         }
                //                     }
                //                     break;
                //                 case NeedleAlignStep.Step31:
                //                     {
                //                         if (MainData.LeftDownGreaseY.m_bNormalStop
                //                             && AlignInPos(MainData.LeftDownGreaseY, s.RefMid, p.PosDeviation))
                //                         {
                //                             bool on = A3SensorY;
                //                             if (s.RefineEdge == 0)
                //                             {
                //                                 if (on) s.RefB = s.RefMid;
                //                                 else s.RefA = s.RefMid;
                //                             }
                //                             else
                //                             {
                //                                 if (on) s.RefA = s.RefMid;
                //                                 else s.RefB = s.RefMid;
                //                             }
                //                             s.RefineIter++;
                //                             AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step32);
                //                         }
                //                     }
                //                     break;
                //                 case NeedleAlignStep.Step32:
                //                     {
                //                         double fine = p.FineStep > 0 ? p.FineStep : 0.01;
                //                         if (Math.Abs(s.RefB - s.RefA) > fine && s.RefineIter < p.RefineMaxIter)
                //                         {
                //                             AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step30);
                //                             break;
                //                         }
                //
                //                         double edge = (s.RefA + s.RefB) / 2;
                //                         if (s.RefineEdge == 0)
                //                         {
                //                             s.NegEdge = edge;
                //                             s.RefineEdge = 1;
                //                             s.RefineIter = 0;
                //                             s.RefA = s.Poses[s.RunEnd];
                //                             s.RefB = s.RunEnd < s.Poses.Count - 1
                //                                 ? s.Poses[s.RunEnd + 1]
                //                                 : s.Poses[s.RunEnd] + s.ScanStep;
                //                             AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step30);
                //                         }
                //                         else
                //                         {
                //                             s.PosEdge = edge;
                //                             s.Width = s.PosEdge - s.NegEdge;
                //                             s.Center = (s.NegEdge + s.PosEdge) / 2;
                //                             AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step33);
                //                         }
                //                     }
                //                     break;

                case NeedleAlignStep.Step33:
                    {
                        if (MainData.LeftDownGreaseY.m_bNormalStop)
                        {
                            MainData.LeftDownGreaseY.MoveAbsPosBaseAuto(s.Center);
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step34);
                        }
                    }
                    break;
                case NeedleAlignStep.Step34:
                    {
                        if (MainData.LeftDownGreaseY.m_bNormalStop
                            && AlignInPos(MainData.LeftDownGreaseY, s.Center, p.PosDeviation))
                        {
                            s.NeedleY = s.Center;
                            s.NeedleWidthY = s.Width;
                            // XY 都归中 → 开始向上抬 Z 找针尖
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step35);
                        }
                    }
                    break;

                //========================================================== 6. 中心之后：向上抬 Z 找针尖
                //  原理：针尖已经对在两路光纤的交叉点上，慢慢往上抬，针尖退出光路时
                //        两路光纤同时恢复 → 这个高度就是针尖 Z。抬的过程中还没脱离就继续抬。
                case NeedleAlignStep.Step35:
                    {
                        if (!MainData.LeftDownGreaseZ.m_bNormalStop) break;

                        s.ZProbeStart = MainData.LeftDownGreaseZ.m_NowPosMm;
                        s.ZProbeLastBlocked = s.ZProbeStart;
                        s.ZProbeCount = 0;

                        // 还没抬光纤就全脱离了：说明针尖本来就高于光路，直接取当前 Z 并提示
                        if (A3AllOff)
                        {
                            s.NeedleZ = s.ZProbeStart;
                            Logger.GetInstance().Warning(
                                p.Name + " 归中后光纤已经全部脱离（当前Z=" + s.ZProbeStart.ToString("0.000")
                                + "），针尖可能高于光路，请检查对针下降 Z");
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step40);
                            break;
                        }

                        AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step36);
                    }
                    break;
                case NeedleAlignStep.Step36:
                    {
                        if (!MainData.LeftDownGreaseZ.m_bNormalStop) break;

                        double step = p.ProbeStep > 0 ? p.ProbeStep : 0.05;
                        double next = p.ZUpTarget(s.ZProbeStart, step * (s.ZProbeCount + 1));

                        // 上抬行程保护：抬了 MaxProbeDistance 还脱离不了，说明针太长 / 光路卡住，报 NG
                        if (p.ZUpTravel(s.ZProbeStart, next) > Math.Abs(p.MaxProbeDistance))
                        {
                            AlignFail(ref g_AutoA3NeedleAlignStep, s, p.Name,
                                "向上抬 Z " + Math.Abs(p.MaxProbeDistance).ToString("0.00")
                                + "mm 后两路光纤仍未脱离（针尖没有退出光路）");
                            break;
                        }

                        s.ZProbeTarget = next;
                        MainData.LeftDownGreaseZ.MoveAbsPosBaseAuto(next);
                        AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step37);
                    }
                    break;
                case NeedleAlignStep.Step37:
                    {
                        if (!(MainData.LeftDownGreaseZ.m_bNormalStop
                              && AlignInPos(MainData.LeftDownGreaseZ, s.ZProbeTarget, p.PosDeviation)))
                            break;

                        if (A3AllOff)
                        {
                            // 针尖 Z = "上一处还挡着" 与 "这一处已脱离" 的中点
                            s.NeedleZ = (s.ZProbeLastBlocked + s.ZProbeTarget) / 2;
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step40);
                        }
                        else
                        {
                            s.ZProbeLastBlocked = s.ZProbeTarget;
                            s.ZProbeCount++;
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step36);
                        }
                    }
                    break;

                //========================================================== 7. 收尾：Z 抬回安全高度
                case NeedleAlignStep.Step40:
                    {
                        if (MainData.LeftDownGreaseZ.m_bNormalStop)
                        {
                            MainData.LeftDownGreaseZ.MoveAbsPosBaseAuto(A3SafeZ);
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step41);
                        }
                    }
                    break;
                case NeedleAlignStep.Step41:
                    {
                        if (MainData.LeftDownGreaseZ.m_bNormalStop && s.ActionTimer.DelayS(p.InPosWaitS))
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step50);
                    }
                    break;

                //========================================================== 8. 正常结束：算基准与偏差
                case NeedleAlignStep.Step50:
                    {
                        s.Result = true;
                        s.ErrorMsg = "";

                        // 第一次对针：本次测量值直接成为基准，偏差全 0
                        bool firstTime = !s.HasBaseline;
                        if (firstTime)
                        {
                            s.BaselineX = s.NeedleX;
                            s.BaselineY = s.NeedleY;
                            s.BaselineZ = s.NeedleZ;
                            s.HasBaseline = true;
                            s.OffsetX = 0;
                            s.OffsetY = 0;
                            s.OffsetZ = 0;
                            s.OutOfTolerance = false;

                            NeedlePara.SaveBaseline(p.Station, s);       // 落盘，断电/重启后还在
                            Logger.GetInstance().Info(
                                p.Name + " 首次对针：已保存基准 X=" + s.BaselineX.ToString("0.000")
                                + " Y=" + s.BaselineY.ToString("0.000") + " Z=" + s.BaselineZ.ToString("0.000")
                                + "，偏差全部为 0");
                        }
                        else
                        {
                            s.OffsetX = s.NeedleX - s.BaselineX;
                            s.OffsetY = s.NeedleY - s.BaselineY;
                            s.OffsetZ = s.NeedleZ - s.BaselineZ;

                            s.OutOfTolerance = p.CheckOffsetTolerance
                                && (Math.Abs(s.OffsetX) > p.OffsetTolerance
                                 || Math.Abs(s.OffsetY) > p.OffsetTolerance
                                 || Math.Abs(s.OffsetZ) > p.OffsetTolerance);
                        }

                        Logger.GetInstance().Info(
                            p.Name + " 完成：针尖 X=" + s.NeedleX.ToString("0.000")
                            + " Y=" + s.NeedleY.ToString("0.000") + " Z=" + s.NeedleZ.ToString("0.000")
                            + "；基准 X=" + s.BaselineX.ToString("0.000")
                            + " Y=" + s.BaselineY.ToString("0.000") + " Z=" + s.BaselineZ.ToString("0.000")
                            + "；偏差 X=" + s.OffsetX.ToString("+0.000;-0.000;0.000")
                            + " Y=" + s.OffsetY.ToString("+0.000;-0.000;0.000")
                            + " Z=" + s.OffsetZ.ToString("+0.000;-0.000;0.000")
                            + "；遮挡宽度 X=" + s.NeedleWidthX.ToString("0.000")
                            + " / Y=" + s.NeedleWidthY.ToString("0.000")
                            + (s.OutOfTolerance ? "（超差 >" + p.OffsetTolerance.ToString("0.000") + "）" : ""));

                        if (s.OutOfTolerance)
                        {
                            string msg = p.Name + " 对针偏差超差：X=" + s.OffsetX.ToString("0.000")
                                         + " Y=" + s.OffsetY.ToString("0.000") + " Z=" + s.OffsetZ.ToString("0.000")
                                         + "（阈值 " + p.OffsetTolerance.ToString("0.000") + "mm），请确认针头是否装偏/机构是否松动";
                            AlarmManager.AddAlarm(msg, level: 2, source: p.Name);
                            Logger.GetInstance().Warning(msg);
                        }

                        s.ResultCode = NeedleAlignResult.DoneOK;
                        s.StepTimer.ReSet();
                        s.ActionTimer.ReSet();
                        g_AutoA3NeedleAlignStep = NeedleAlignStep.StepWait;
                    }
                    break;

                //========================================================== 9. 异常收尾：抬 Z
                case NeedleAlignStep.Step60:
                    {
                        // Z 还在动时先等它自己停（最多 2s），停稳后再抬到安全高度
                        if (MainData.LeftDownGreaseZ.m_bStop || s.ActionTimer.DelayS(2))
                        {
                            MainData.LeftDownGreaseZ.MoveAbsPosBaseAuto(A3SafeZ);
                            AlignEnter(ref g_AutoA3NeedleAlignStep, s, NeedleAlignStep.Step61);
                        }
                    }
                    break;
                case NeedleAlignStep.Step61:
                    {
                        // 抬起到位，或兜底 3 秒后无论是否到位都退出（避免异常时死等）
                        if (MainData.LeftDownGreaseZ.m_bNormalStop || s.ActionTimer.DelayS(3))
                        {
                            s.Result = false;
                            s.ResultCode = NeedleAlignResult.DoneNG;
                            s.StepTimer.ReSet();
                            s.ActionTimer.ReSet();
                            g_AutoA3NeedleAlignStep = NeedleAlignStep.StepWait;
                        }
                    }
                    break;
            }
        }

        #endregion
        #region ================= A6 左上层涂脂针 =================

        /// <summary>A6 左上层涂脂针对针 —— 步骤变量（StepWait = 空闲）</summary>
        public static NeedleAlignStep g_AutoA6NeedleAlignStep = NeedleAlignStep.StepWait;

        /// <summary>A6 对针的运行状态（扫描缓存 / 本次结果 / 基准值）</summary>
        public static NeedleAlignState g_A6NeedleAlign = new NeedleAlignState("A6对针");

        private static NeedleAlignPara _a6NeedleAlignPara = null;

        /// <summary>A6 对针工艺参数（懒加载，避免静态初始化顺序问题）</summary>
        public static NeedleAlignPara A6NeedleAlignPara
        {
            get
            {
                if (_a6NeedleAlignPara == null) _a6NeedleAlignPara = NeedleAlignPara.CreateA6();
                return _a6NeedleAlignPara;
            }
        }

        //------------------------------------------------------------------------------ 本工位的轴 / 光纤 / 示教位置
        //  与 Logic_AutoA6Grease 同一口径：直接引用 MainData 与 AStaionPos，参数只有一处来源。
        private static double A6SafeZ { get { return AStaionPos.A6Grease.WaitZ; } }            // 安全高度（等待 Z）
        private static double A6StartX { get { return AStaionPos.A6Grease.CalbNeedleX; } }     // 对针位置 X
        private static double A6StartY { get { return AStaionPos.A6Grease.CalbNeedleY; } }     // 对针位置 Y
        private static double A6DropZ { get { return AStaionPos.A6Grease.CalbNeedleZ; } }      // 对针下降位 Z

        /// <summary>X 对针光纤：true = 针挡住光（SensorReverse 处理常闭型光纤）</summary>
        private static bool A6SensorX
        {
            get
            {
                return MainData.Input_左上层擦脂X对针 != null
                       && (MainData.Input_左上层擦脂X对针.Value != A6NeedleAlignPara.SensorReverse);
            }
        }

        /// <summary>Y 对针光纤：true = 针挡住光</summary>
        private static bool A6SensorY
        {
            get
            {
                return MainData.Input_左上层擦脂Y对针 != null
                       && (MainData.Input_左上层擦脂Y对针.Value != A6NeedleAlignPara.SensorReverse);
            }
        }

        /// <summary>两路光纤都压住针（对中前必须是这个状态，否则说明 Z 没降够 / 针不在工装内）</summary>
        private static bool A6AllOn { get { return A6SensorX && A6SensorY; } }

        /// <summary>两路光纤都脱离（找针尖时以这个状态作为"针尖已到光路以上"）</summary>
        private static bool A6AllOff { get { return !A6SensorX && !A6SensorY; } }

        /// <summary>
        /// A6 左上层涂脂针 —— 自动对针。每个扫描周期调一次（非阻塞），步骤见 g_AutoA6NeedleAlignStep。
        /// </summary>
        public static void Logic_AutoA6NeedleAlign()
        {
            NeedleAlignPara p = A6NeedleAlignPara;      // 工艺参数（搜索范围/步距/超时/阈值）
            NeedleAlignState s = g_A6NeedleAlign;       // 运行状态（扫描缓存/结果/基准）

            //------------------------------------------------------------------ 整机暂停：原地保持
            if (Logic.MachinePauseFlag)
            {
                s.StepTimer.ReSet();        // 暂停期间不计超时，避免恢复后误报警
                return;
            }

            //------------------------------------------------------------------ 整机停止：走异常收尾
            //  手动调试模式（界面【一键对针】）下整机本来就是停止状态，StopFlag 也可能是清料残留的 true，
            //  这时候不能把流程掐掉，否则手动一次都跑不完。
            if (!s.ManualMode && Logic.MachineStopFlag && g_AutoA6NeedleAlignStep != NeedleAlignStep.StepWait)
            {
                s.ErrorMsg = p.Name + " 整机停止，流程中断";
                AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step60);
            }

            //------------------------------------------------------------------ 单步超时监控
            if (g_AutoA6NeedleAlignStep != NeedleAlignStep.StepWait
                && g_AutoA6NeedleAlignStep != NeedleAlignStep.Step50
                && g_AutoA6NeedleAlignStep != NeedleAlignStep.Step60
                && g_AutoA6NeedleAlignStep != NeedleAlignStep.Step61
                && s.StepTimer.DelayS(p.StepTimeoutS))
            {
                AlignFail(ref g_AutoA6NeedleAlignStep, s, p.Name,
                    "超时：卡在 " + (int)g_AutoA6NeedleAlignStep + " 步（>" + p.StepTimeoutS.ToString("0.#") + "s）");
            }

            switch (g_AutoA6NeedleAlignStep)
            {
                //========================================================== 空闲
                case NeedleAlignStep.StepWait:
                    return;

                //========================================================== 入口：参数 + 安全检查
                case NeedleAlignStep.Step0:
                    {
                        // 0) 工艺参数：已在打开项目时由 MotPara.ReadStationPara → NeedlePara.ReadPara() 统一读过，
                        //    流程里不再重复读文件（旧两行注释保留）。
                        //===== 2026-12-24 修改：参数读取统一到项目读取入口，流程内不再调用 =====
                        // // 0) 工艺参数只读一次（重复调用无副作用）：保证自动流程没打开过参数页时，
                        // //    用的也是 NeedlePara.ini 里的值，而不是代码里的默认值。
                        // NeedlePara.EnsureLoaded();
                        // 1) 取本工位当前示教值（每次对针都取最新值，参数页改完立即生效）
                        s.StartX = A6StartX;
                        s.StartY = A6StartY;
                        s.DropZTarget = A6DropZ;

                        // 2) 未示教保护：对针位置 X/Y 全 0 = 没示教，拒绝动作
                        if (p.CheckPosTaught && s.StartX == 0 && s.StartY == 0)
                        {
                            AlignReject(ref g_AutoA6NeedleAlignStep, s, p.Name,
                                "对针位置未示教（CalbNeedleX/Y 全为 0），流程不执行");
                            return;
                        }

                        // 3) 对针下降位保护：必须比安全高度明显低（按 ZDownSign 判方向），否则视为没示教
                        //    没这一条时，CalbNeedleZ 默认 0 会让 Z 一路跑到最高位，光纤永远压不住针。
                        if (p.CheckPosTaught && (s.DropZTarget - A6SafeZ) * p.ZDownSign < 0.5)
                        {
                            AlignReject(ref g_AutoA6NeedleAlignStep, s, p.Name,
                                "对针下降 Z 未示教或方向不对（CalbNeedleZ=" + s.DropZTarget.ToString("0.000")
                                + "，安全高度 WaitZ=" + A6SafeZ.ToString("0.000") + "，应比安全高度低 ≥0.5mm）");
                            return;
                        }

                        // 4) 清本次结果（基准值保留）+ 置结束码为"执行中"
                        s.Result = false;
                        s.ErrorMsg = "";
                        s.ClearResult();
                        s.ClearScan();
                        s.ResultCode = NeedleAlignResult.Running;

                        // 5) 三轴停稳后才允许动作
                        if (MainData.LeftUpGreaseX.m_bStop && MainData.LeftUpGreaseY.m_bStop
                            && MainData.LeftUpGreaseZ.m_bStop)
                        {
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step1);
                        }
                    }
                    break;

                //========================================================== 1. Z 抬到安全高度
                case NeedleAlignStep.Step1:
                    {
                        if (MainData.LeftUpGreaseZ.m_bNormalStop && MainData.LeftUpGreaseX.m_bNormalStop
                            && MainData.LeftUpGreaseY.m_bNormalStop)
                        {
                            MainData.LeftUpGreaseZ.MoveAbsPosBaseAuto(A6SafeZ);
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step2);
                        }
                    }
                    break;
                case NeedleAlignStep.Step2:
                    {
                        if (MainData.LeftUpGreaseZ.m_bNormalStop && s.ActionTimer.DelayS(0.2))
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step3);
                    }
                    break;

                //========================================================== 2. 先 XY 到对针位置
                case NeedleAlignStep.Step3:
                    {
                        if (MainData.LeftUpGreaseX.m_bNormalStop && MainData.LeftUpGreaseY.m_bNormalStop)
                        {
                            MainData.LeftUpGreaseX.MoveAbsPosBaseAuto(s.StartX);
                            MainData.LeftUpGreaseY.MoveAbsPosBaseAuto(s.StartY);
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step4);
                        }
                    }
                    break;
                case NeedleAlignStep.Step4:
                    {
                        if (MainData.LeftUpGreaseX.m_bNormalStop && MainData.LeftUpGreaseY.m_bNormalStop
                            && AlignInPos(MainData.LeftUpGreaseX, s.StartX, p.PosDeviation)
                            && AlignInPos(MainData.LeftUpGreaseY, s.StartY, p.PosDeviation)
                            && s.ActionTimer.DelayS(p.InPosWaitS))
                        {
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step5);
                        }
                    }
                    break;

                //========================================================== 3. 再降 Z 到对针下降位
                case NeedleAlignStep.Step5:
                    {
                        if (MainData.LeftUpGreaseZ.m_bNormalStop)
                        {
                            MainData.LeftUpGreaseZ.MoveAbsPosBaseAuto(s.DropZTarget);
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step6);
                        }
                    }
                    break;
                case NeedleAlignStep.Step6:
                    {
                        if (!(MainData.LeftUpGreaseZ.m_bNormalStop
                              && AlignInPos(MainData.LeftUpGreaseZ, s.DropZTarget, p.PosDeviation)
                              && s.ActionTimer.DelayS(p.InPosWaitS)))
                            break;

                        // 降到对针位后必须至少有一路光纤压住针，两路都没信号说明针不在工装里 / Z 降得不够
                        if (A6AllOff)
                        {
                            AlignFail(ref g_AutoA6NeedleAlignStep, s, p.Name,
                                "Z 已降到对针位 " + s.DropZTarget.ToString("0.000")
                                + "，但 X/Y 两路光纤都没有信号（对针下降 Z 不够深，或针头不在对针工装内）");
                            break;
                        }
                        if (!A6AllOn)
                        {
                            Logger.GetInstance().Warning(
                                p.Name + " 降到对针位 " + s.DropZTarget.ToString("0.000") + " 时只有一路光纤有信号（X="
                                + A6SensorX + "，Y=" + A6SensorY + "），继续按单侧对中");
                        }

                        s.ScanAxis = 0;                 // 先跑 X 方向
                        AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step10);
                    }
                    break;

                //===== 2026-12-24 修改：标题由“二分精化”改为“小步精化”（原注释保留在下一行）=====
                // 原注释：//========================================================== 4. X 方向：粗扫 + 二分精化 + 归中
                //========================================================== 4. X 方向：粗扫 + 小步精化 + 归中
                case NeedleAlignStep.Step10:
                    {
                        if (p.XSearchRange <= 0)
                        {
                            AlignFail(ref g_AutoA6NeedleAlignStep, s, p.Name, "X 搜索范围必须大于 0");
                            break;
                        }
                        s.ScanStep = p.CoarseStep > 0 ? p.CoarseStep : 0.1;
                        s.ScanLo = s.StartX - p.XSearchRange;
                        s.ScanHi = s.StartX + p.XSearchRange;
                        s.ScanPos = s.ScanLo;
                        s.ClearScan();
                        AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step11);
                    }
                    break;
                case NeedleAlignStep.Step11:
                    {
                        if (MainData.LeftUpGreaseX.m_bNormalStop)
                        {
                            MainData.LeftUpGreaseX.MoveAbsPosBaseAuto(s.ScanPos);
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step12);
                        }
                    }
                    break;
                case NeedleAlignStep.Step12:
                    {
                        if (MainData.LeftUpGreaseX.m_bNormalStop
                            && AlignInPos(MainData.LeftUpGreaseX, s.ScanPos, p.PosDeviation))
                        {
                            s.Poses.Add(s.ScanPos);
                            s.Trigs.Add(A6SensorX);
                            s.ScanIndex++;
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step13);
                        }
                    }
                    break;
                case NeedleAlignStep.Step13:
                    {
                        double next = s.ScanLo + s.ScanIndex * s.ScanStep;
                        if (next > s.ScanHi + 1e-9)
                        {
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step14);
                        }
                        else
                        {
                            s.ScanPos = next;
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step11);
                        }
                    }
                    break;
                case NeedleAlignStep.Step14:
                    {
                        int runStart, runEnd;
                        if (!AlignFindRun(s, s.StartX, "X", out runStart, out runEnd))
                        {
                            AlignFail(ref g_AutoA6NeedleAlignStep, s, p.Name, "X 方向扫描范围内未检测到针（全程无遮挡）");
                            break;
                        }
                        s.RunStart = runStart;
                        s.RunEnd = runEnd;

                        //===== 2026-12-24 修改（小步找边界）：初始化改成“从遮挡段起点向左/终点向右小步走” =====
                        //  旧二分法初始化（保留原文）：
                        // s.RefineEdge = 0;
                        // s.RefineIter = 0;
                        // s.RefA = s.RunStart > 0 ? s.Poses[s.RunStart - 1] : s.Poses[s.RunStart] - s.ScanStep;
                        // s.RefB = s.Poses[s.RunStart];
                        s.FineDir = -1;                                 // -1 = 向左：从第一个“挡住”的粗扫点往外走，找左边界
                        s.FinePos = s.Poses[s.RunStart];                // 起点一定是挡住的粗扫点
                        s.FineLastOn = s.FinePos;                      // 上一个仍挡住的位置
                        s.FineIter = 0;                                 // 当前边界已连续走的步数
                        AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step15);
                    }
                    break;
                //===== 2026-12-24 修改（小步找边界）：本段原二分法 Step15~17 已停用，旧代码原文保留在下方注释里 =====
                //  新做法：从“挡住”的粗扫点出发，每次沿 FineDir 走一个 FineStep；
                //          还挡着就记住位置继续走，第一次不挡时，取“上一个挡点 + 这个不挡点”的中点为边界；
                //          左边界（FineDir=-1）走完后自动换成右边界（FineDir=+1），从遮挡段终点继续往右走。
                case NeedleAlignStep.Step15:
                    {
                        if (MainData.LeftUpGreaseX.m_bNormalStop)
                        {
                            double fine = p.FineStep > 0 ? p.FineStep : 0.01;
                            s.FinePos += s.FineDir * fine;               // 朝感应区外走一个小步
                            MainData.LeftUpGreaseX.MoveAbsPosBaseAuto(s.FinePos);
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step16);
                        }
                    }
                    break;
                case NeedleAlignStep.Step16:
                    {
                        if (MainData.LeftUpGreaseX.m_bNormalStop
                            && AlignInPos(MainData.LeftUpGreaseX, s.FinePos, p.PosDeviation))
                        {
                            bool on = A6SensorX;
                            if (on)
                            {
                                // 还挡住：记住这个挡点，继续往外走
                                s.FineLastOn = s.FinePos;
                                s.FineIter++;
                                // 保护：粗扫已确认遮挡段外一格是不挡的；走完粗扫一个步距再多 2 步仍不脱离，判异常
                                double fine = p.FineStep > 0 ? p.FineStep : 0.01;
                                int maxIter = (int)Math.Ceiling(s.ScanStep / fine) + 2;
                                if (s.FineIter > maxIter)
                                {
                                    AlignFail(ref g_AutoA6NeedleAlignStep, s, p.Name,
                                        "X 边界精化 " + maxIter + " 步后仍未脱离光纤（光纤常挡或针超出扫描范围）");
                                    break;
                                }
                                AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step15);
                                break;
                            }

                            // 不挡：上一个挡点和这个不挡点的中点就是边界
                            double edge = (s.FineLastOn + s.FinePos) / 2;
                            if (s.FineDir < 0)
                            {
                                s.NegEdge = edge;                         // 左边界完成
                                s.FineDir = 1;                            // 换右边界：从遮挡段最后一点往右走
                                s.FinePos = s.Poses[s.RunEnd];
                                s.FineLastOn = s.FinePos;
                                s.FineIter = 0;
                                AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step15);
                            }
                            else
                            {
                                s.PosEdge = edge;                         // 右边界完成
                                s.Width = s.PosEdge - s.NegEdge;
                                s.Center = (s.NegEdge + s.PosEdge) / 2;
                                AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step18);
                            }
                        }
                    }
                    break;
                //                 case NeedleAlignStep.Step15:
                //                     {
                //                         if (MainData.LeftUpGreaseX.m_bNormalStop)
                //                         {
                //                             s.RefMid = (s.RefA + s.RefB) / 2;
                //                             MainData.LeftUpGreaseX.MoveAbsPosBaseAuto(s.RefMid);
                //                             AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step16);
                //                         }
                //                     }
                //                     break;
                //                 case NeedleAlignStep.Step16:
                //                     {
                //                         if (MainData.LeftUpGreaseX.m_bNormalStop
                //                             && AlignInPos(MainData.LeftUpGreaseX, s.RefMid, p.PosDeviation))
                //                         {
                //                             bool on = A6SensorX;
                //                             if (s.RefineEdge == 0)          // 左边界：未遮挡 → 遮挡
                //                             {
                //                                 if (on) s.RefB = s.RefMid;
                //                                 else s.RefA = s.RefMid;
                //                             }
                //                             else                            // 右边界：遮挡 → 未遮挡
                //                             {
                //                                 if (on) s.RefA = s.RefMid;
                //                                 else s.RefB = s.RefMid;
                //                             }
                //                             s.RefineIter++;
                //                             AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step17);
                //                         }
                //                     }
                //                     break;
                //                 case NeedleAlignStep.Step17:
                //                     {
                //                         double fine = p.FineStep > 0 ? p.FineStep : 0.01;
                //                         if (Math.Abs(s.RefB - s.RefA) > fine && s.RefineIter < p.RefineMaxIter)
                //                         {
                //                             AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step15);
                //                             break;
                //                         }
                //
                //                         double edge = (s.RefA + s.RefB) / 2;
                //                         if (s.RefineEdge == 0)
                //                         {
                //                             s.NegEdge = edge;
                //                             s.RefineEdge = 1;
                //                             s.RefineIter = 0;
                //                             s.RefA = s.Poses[s.RunEnd];
                //                             s.RefB = s.RunEnd < s.Poses.Count - 1
                //                                 ? s.Poses[s.RunEnd + 1]
                //                                 : s.Poses[s.RunEnd] + s.ScanStep;
                //                             AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step15);
                //                         }
                //                         else
                //                         {
                //                             s.PosEdge = edge;
                //                             s.Width = s.PosEdge - s.NegEdge;
                //                             s.Center = (s.NegEdge + s.PosEdge) / 2;
                //                             AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step18);
                //                         }
                //                     }
                //                     break;

                case NeedleAlignStep.Step18:
                    {
                        if (MainData.LeftUpGreaseX.m_bNormalStop)
                        {
                            MainData.LeftUpGreaseX.MoveAbsPosBaseAuto(s.Center);
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step19);
                        }
                    }
                    break;
                case NeedleAlignStep.Step19:
                    {
                        if (MainData.LeftUpGreaseX.m_bNormalStop
                            && AlignInPos(MainData.LeftUpGreaseX, s.Center, p.PosDeviation))
                        {
                            s.NeedleX = s.Center;
                            s.NeedleWidthX = s.Width;
                            s.ScanAxis = 1;                 // 切 Y 方向
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step25);
                        }
                    }
                    break;

                //===== 2026-12-24 修改：标题由“二分精化”改为“小步精化”（原注释保留在下一行）=====
                // 原注释：//========================================================== 5. Y 方向：粗扫 + 二分精化 + 归中
                //========================================================== 5. Y 方向：粗扫 + 小步精化 + 归中
                case NeedleAlignStep.Step25:
                    {
                        if (p.YSearchRange <= 0)
                        {
                            AlignFail(ref g_AutoA6NeedleAlignStep, s, p.Name, "Y 搜索范围必须大于 0");
                            break;
                        }
                        s.ScanStep = p.CoarseStep > 0 ? p.CoarseStep : 0.1;
                        s.ScanLo = s.StartY - p.YSearchRange;
                        s.ScanHi = s.StartY + p.YSearchRange;
                        s.ScanPos = s.ScanLo;
                        s.ClearScan();
                        AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step26);
                    }
                    break;
                case NeedleAlignStep.Step26:
                    {
                        if (MainData.LeftUpGreaseY.m_bNormalStop)
                        {
                            MainData.LeftUpGreaseY.MoveAbsPosBaseAuto(s.ScanPos);
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step27);
                        }
                    }
                    break;
                case NeedleAlignStep.Step27:
                    {
                        if (MainData.LeftUpGreaseY.m_bNormalStop
                            && AlignInPos(MainData.LeftUpGreaseY, s.ScanPos, p.PosDeviation))
                        {
                            s.Poses.Add(s.ScanPos);
                            s.Trigs.Add(A6SensorY);
                            s.ScanIndex++;
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step28);
                        }
                    }
                    break;
                case NeedleAlignStep.Step28:
                    {
                        double next = s.ScanLo + s.ScanIndex * s.ScanStep;
                        if (next > s.ScanHi + 1e-9)
                        {
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step29);
                        }
                        else
                        {
                            s.ScanPos = next;
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step26);
                        }
                    }
                    break;
                case NeedleAlignStep.Step29:
                    {
                        int runStart, runEnd;
                        if (!AlignFindRun(s, s.StartY, "Y", out runStart, out runEnd))
                        {
                            AlignFail(ref g_AutoA6NeedleAlignStep, s, p.Name, "Y 方向扫描范围内未检测到针（全程无遮挡）");
                            break;
                        }
                        s.RunStart = runStart;
                        s.RunEnd = runEnd;

                        //===== 2026-12-24 修改（小步找边界）：初始化改成“从遮挡段起点向左/终点向右小步走” =====
                        //  旧二分法初始化（保留原文）：
                        // s.RefineEdge = 0;
                        // s.RefineIter = 0;
                        // s.RefA = s.RunStart > 0 ? s.Poses[s.RunStart - 1] : s.Poses[s.RunStart] - s.ScanStep;
                        // s.RefB = s.Poses[s.RunStart];
                        s.FineDir = -1;                                 // -1 = 向左：从第一个“挡住”的粗扫点往外走，找左边界
                        s.FinePos = s.Poses[s.RunStart];                // 起点一定是挡住的粗扫点
                        s.FineLastOn = s.FinePos;                      // 上一个仍挡住的位置
                        s.FineIter = 0;                                 // 当前边界已连续走的步数
                        AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step30);
                    }
                    break;
                //===== 2026-12-24 修改（小步找边界）：本段原二分法 Step30~32 已停用，旧代码原文保留在下方注释里 =====
                //  新做法：从“挡住”的粗扫点出发，每次沿 FineDir 走一个 FineStep；
                //          还挡着就记住位置继续走，第一次不挡时，取“上一个挡点 + 这个不挡点”的中点为边界；
                //          左边界（FineDir=-1）走完后自动换成右边界（FineDir=+1），从遮挡段终点继续往右走。
                case NeedleAlignStep.Step30:
                    {
                        if (MainData.LeftUpGreaseY.m_bNormalStop)
                        {
                            double fine = p.FineStep > 0 ? p.FineStep : 0.01;
                            s.FinePos += s.FineDir * fine;               // 朝感应区外走一个小步
                            MainData.LeftUpGreaseY.MoveAbsPosBaseAuto(s.FinePos);
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step31);
                        }
                    }
                    break;
                case NeedleAlignStep.Step31:
                    {
                        if (MainData.LeftUpGreaseY.m_bNormalStop
                            && AlignInPos(MainData.LeftUpGreaseY, s.FinePos, p.PosDeviation))
                        {
                            bool on = A6SensorY;
                            if (on)
                            {
                                // 还挡住：记住这个挡点，继续往外走
                                s.FineLastOn = s.FinePos;
                                s.FineIter++;
                                // 保护：粗扫已确认遮挡段外一格是不挡的；走完粗扫一个步距再多 2 步仍不脱离，判异常
                                double fine = p.FineStep > 0 ? p.FineStep : 0.01;
                                int maxIter = (int)Math.Ceiling(s.ScanStep / fine) + 2;
                                if (s.FineIter > maxIter)
                                {
                                    AlignFail(ref g_AutoA6NeedleAlignStep, s, p.Name,
                                        "Y 边界精化 " + maxIter + " 步后仍未脱离光纤（光纤常挡或针超出扫描范围）");
                                    break;
                                }
                                AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step30);
                                break;
                            }

                            // 不挡：上一个挡点和这个不挡点的中点就是边界
                            double edge = (s.FineLastOn + s.FinePos) / 2;
                            if (s.FineDir < 0)
                            {
                                s.NegEdge = edge;                         // 左边界完成
                                s.FineDir = 1;                            // 换右边界：从遮挡段最后一点往右走
                                s.FinePos = s.Poses[s.RunEnd];
                                s.FineLastOn = s.FinePos;
                                s.FineIter = 0;
                                AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step30);
                            }
                            else
                            {
                                s.PosEdge = edge;                         // 右边界完成
                                s.Width = s.PosEdge - s.NegEdge;
                                s.Center = (s.NegEdge + s.PosEdge) / 2;
                                AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step33);
                            }
                        }
                    }
                    break;
                //                 case NeedleAlignStep.Step30:
                //                     {
                //                         if (MainData.LeftUpGreaseY.m_bNormalStop)
                //                         {
                //                             s.RefMid = (s.RefA + s.RefB) / 2;
                //                             MainData.LeftUpGreaseY.MoveAbsPosBaseAuto(s.RefMid);
                //                             AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step31);
                //                         }
                //                     }
                //                     break;
                //                 case NeedleAlignStep.Step31:
                //                     {
                //                         if (MainData.LeftUpGreaseY.m_bNormalStop
                //                             && AlignInPos(MainData.LeftUpGreaseY, s.RefMid, p.PosDeviation))
                //                         {
                //                             bool on = A6SensorY;
                //                             if (s.RefineEdge == 0)
                //                             {
                //                                 if (on) s.RefB = s.RefMid;
                //                                 else s.RefA = s.RefMid;
                //                             }
                //                             else
                //                             {
                //                                 if (on) s.RefA = s.RefMid;
                //                                 else s.RefB = s.RefMid;
                //                             }
                //                             s.RefineIter++;
                //                             AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step32);
                //                         }
                //                     }
                //                     break;
                //                 case NeedleAlignStep.Step32:
                //                     {
                //                         double fine = p.FineStep > 0 ? p.FineStep : 0.01;
                //                         if (Math.Abs(s.RefB - s.RefA) > fine && s.RefineIter < p.RefineMaxIter)
                //                         {
                //                             AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step30);
                //                             break;
                //                         }
                //
                //                         double edge = (s.RefA + s.RefB) / 2;
                //                         if (s.RefineEdge == 0)
                //                         {
                //                             s.NegEdge = edge;
                //                             s.RefineEdge = 1;
                //                             s.RefineIter = 0;
                //                             s.RefA = s.Poses[s.RunEnd];
                //                             s.RefB = s.RunEnd < s.Poses.Count - 1
                //                                 ? s.Poses[s.RunEnd + 1]
                //                                 : s.Poses[s.RunEnd] + s.ScanStep;
                //                             AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step30);
                //                         }
                //                         else
                //                         {
                //                             s.PosEdge = edge;
                //                             s.Width = s.PosEdge - s.NegEdge;
                //                             s.Center = (s.NegEdge + s.PosEdge) / 2;
                //                             AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step33);
                //                         }
                //                     }
                //                     break;

                case NeedleAlignStep.Step33:
                    {
                        if (MainData.LeftUpGreaseY.m_bNormalStop)
                        {
                            MainData.LeftUpGreaseY.MoveAbsPosBaseAuto(s.Center);
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step34);
                        }
                    }
                    break;
                case NeedleAlignStep.Step34:
                    {
                        if (MainData.LeftUpGreaseY.m_bNormalStop
                            && AlignInPos(MainData.LeftUpGreaseY, s.Center, p.PosDeviation))
                        {
                            s.NeedleY = s.Center;
                            s.NeedleWidthY = s.Width;
                            // XY 都归中 → 开始向上抬 Z 找针尖
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step35);
                        }
                    }
                    break;

                //========================================================== 6. 中心之后：向上抬 Z 找针尖
                //  原理：针尖已经对在两路光纤的交叉点上，慢慢往上抬，针尖退出光路时
                //        两路光纤同时恢复 → 这个高度就是针尖 Z。抬的过程中还没脱离就继续抬。
                case NeedleAlignStep.Step35:
                    {
                        if (!MainData.LeftUpGreaseZ.m_bNormalStop) break;

                        s.ZProbeStart = MainData.LeftUpGreaseZ.m_NowPosMm;
                        s.ZProbeLastBlocked = s.ZProbeStart;
                        s.ZProbeCount = 0;

                        // 还没抬光纤就全脱离了：说明针尖本来就高于光路，直接取当前 Z 并提示
                        if (A6AllOff)
                        {
                            s.NeedleZ = s.ZProbeStart;
                            Logger.GetInstance().Warning(
                                p.Name + " 归中后光纤已经全部脱离（当前Z=" + s.ZProbeStart.ToString("0.000")
                                + "），针尖可能高于光路，请检查对针下降 Z");
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step40);
                            break;
                        }

                        AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step36);
                    }
                    break;
                case NeedleAlignStep.Step36:
                    {
                        if (!MainData.LeftUpGreaseZ.m_bNormalStop) break;

                        double step = p.ProbeStep > 0 ? p.ProbeStep : 0.05;
                        double next = p.ZUpTarget(s.ZProbeStart, step * (s.ZProbeCount + 1));

                        // 上抬行程保护：抬了 MaxProbeDistance 还脱离不了，说明针太长 / 光路卡住，报 NG
                        if (p.ZUpTravel(s.ZProbeStart, next) > Math.Abs(p.MaxProbeDistance))
                        {
                            AlignFail(ref g_AutoA6NeedleAlignStep, s, p.Name,
                                "向上抬 Z " + Math.Abs(p.MaxProbeDistance).ToString("0.00")
                                + "mm 后两路光纤仍未脱离（针尖没有退出光路）");
                            break;
                        }

                        s.ZProbeTarget = next;
                        MainData.LeftUpGreaseZ.MoveAbsPosBaseAuto(next);
                        AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step37);
                    }
                    break;
                case NeedleAlignStep.Step37:
                    {
                        if (!(MainData.LeftUpGreaseZ.m_bNormalStop
                              && AlignInPos(MainData.LeftUpGreaseZ, s.ZProbeTarget, p.PosDeviation)))
                            break;

                        if (A6AllOff)
                        {
                            // 针尖 Z = "上一处还挡着" 与 "这一处已脱离" 的中点
                            s.NeedleZ = (s.ZProbeLastBlocked + s.ZProbeTarget) / 2;
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step40);
                        }
                        else
                        {
                            s.ZProbeLastBlocked = s.ZProbeTarget;
                            s.ZProbeCount++;
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step36);
                        }
                    }
                    break;

                //========================================================== 7. 收尾：Z 抬回安全高度
                case NeedleAlignStep.Step40:
                    {
                        if (MainData.LeftUpGreaseZ.m_bNormalStop)
                        {
                            MainData.LeftUpGreaseZ.MoveAbsPosBaseAuto(A6SafeZ);
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step41);
                        }
                    }
                    break;
                case NeedleAlignStep.Step41:
                    {
                        if (MainData.LeftUpGreaseZ.m_bNormalStop && s.ActionTimer.DelayS(p.InPosWaitS))
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step50);
                    }
                    break;

                //========================================================== 8. 正常结束：算基准与偏差
                case NeedleAlignStep.Step50:
                    {
                        s.Result = true;
                        s.ErrorMsg = "";

                        // 第一次对针：本次测量值直接成为基准，偏差全 0
                        bool firstTime = !s.HasBaseline;
                        if (firstTime)
                        {
                            s.BaselineX = s.NeedleX;
                            s.BaselineY = s.NeedleY;
                            s.BaselineZ = s.NeedleZ;
                            s.HasBaseline = true;
                            s.OffsetX = 0;
                            s.OffsetY = 0;
                            s.OffsetZ = 0;
                            s.OutOfTolerance = false;

                            NeedlePara.SaveBaseline(p.Station, s);       // 落盘，断电/重启后还在
                            Logger.GetInstance().Info(
                                p.Name + " 首次对针：已保存基准 X=" + s.BaselineX.ToString("0.000")
                                + " Y=" + s.BaselineY.ToString("0.000") + " Z=" + s.BaselineZ.ToString("0.000")
                                + "，偏差全部为 0");
                        }
                        else
                        {
                            s.OffsetX = s.NeedleX - s.BaselineX;
                            s.OffsetY = s.NeedleY - s.BaselineY;
                            s.OffsetZ = s.NeedleZ - s.BaselineZ;

                            s.OutOfTolerance = p.CheckOffsetTolerance
                                && (Math.Abs(s.OffsetX) > p.OffsetTolerance
                                 || Math.Abs(s.OffsetY) > p.OffsetTolerance
                                 || Math.Abs(s.OffsetZ) > p.OffsetTolerance);
                        }

                        Logger.GetInstance().Info(
                            p.Name + " 完成：针尖 X=" + s.NeedleX.ToString("0.000")
                            + " Y=" + s.NeedleY.ToString("0.000") + " Z=" + s.NeedleZ.ToString("0.000")
                            + "；基准 X=" + s.BaselineX.ToString("0.000")
                            + " Y=" + s.BaselineY.ToString("0.000") + " Z=" + s.BaselineZ.ToString("0.000")
                            + "；偏差 X=" + s.OffsetX.ToString("+0.000;-0.000;0.000")
                            + " Y=" + s.OffsetY.ToString("+0.000;-0.000;0.000")
                            + " Z=" + s.OffsetZ.ToString("+0.000;-0.000;0.000")
                            + "；遮挡宽度 X=" + s.NeedleWidthX.ToString("0.000")
                            + " / Y=" + s.NeedleWidthY.ToString("0.000")
                            + (s.OutOfTolerance ? "（超差 >" + p.OffsetTolerance.ToString("0.000") + "）" : ""));

                        if (s.OutOfTolerance)
                        {
                            string msg = p.Name + " 对针偏差超差：X=" + s.OffsetX.ToString("0.000")
                                         + " Y=" + s.OffsetY.ToString("0.000") + " Z=" + s.OffsetZ.ToString("0.000")
                                         + "（阈值 " + p.OffsetTolerance.ToString("0.000") + "mm），请确认针头是否装偏/机构是否松动";
                            AlarmManager.AddAlarm(msg, level: 2, source: p.Name);
                            Logger.GetInstance().Warning(msg);
                        }

                        s.ResultCode = NeedleAlignResult.DoneOK;
                        s.StepTimer.ReSet();
                        s.ActionTimer.ReSet();
                        g_AutoA6NeedleAlignStep = NeedleAlignStep.StepWait;
                    }
                    break;

                //========================================================== 9. 异常收尾：抬 Z
                case NeedleAlignStep.Step60:
                    {
                        // Z 还在动时先等它自己停（最多 2s），停稳后再抬到安全高度
                        if (MainData.LeftUpGreaseZ.m_bStop || s.ActionTimer.DelayS(2))
                        {
                            MainData.LeftUpGreaseZ.MoveAbsPosBaseAuto(A6SafeZ);
                            AlignEnter(ref g_AutoA6NeedleAlignStep, s, NeedleAlignStep.Step61);
                        }
                    }
                    break;
                case NeedleAlignStep.Step61:
                    {
                        // 抬起到位，或兜底 3 秒后无论是否到位都退出（避免异常时死等）
                        if (MainData.LeftUpGreaseZ.m_bNormalStop || s.ActionTimer.DelayS(3))
                        {
                            s.Result = false;
                            s.ResultCode = NeedleAlignResult.DoneNG;
                            s.StepTimer.ReSet();
                            s.ActionTimer.ReSet();
                            g_AutoA6NeedleAlignStep = NeedleAlignStep.StepWait;
                        }
                    }
                    break;
            }
        }

        #endregion
        #region ================= B6 右点胶针 =================

        /// <summary>B6 右点胶针对针 —— 步骤变量（StepWait = 空闲）</summary>
        public static NeedleAlignStep g_AutoB6NeedleAlignStep = NeedleAlignStep.StepWait;

        /// <summary>B6 对针的运行状态（扫描缓存 / 本次结果 / 基准值）</summary>
        public static NeedleAlignState g_B6NeedleAlign = new NeedleAlignState("B6对针");

        private static NeedleAlignPara _b6NeedleAlignPara = null;

        /// <summary>B6 对针工艺参数（懒加载，避免静态初始化顺序问题）</summary>
        public static NeedleAlignPara B6NeedleAlignPara
        {
            get
            {
                if (_b6NeedleAlignPara == null) _b6NeedleAlignPara = NeedleAlignPara.CreateB6();
                return _b6NeedleAlignPara;
            }
        }

        //------------------------------------------------------------------------------ 本工位的轴 / 光纤 / 示教位置
        //  与 Logic_AutoB6Grease 同一口径：直接引用 MainData 与 AStaionPos，参数只有一处来源。
        private static double B6SafeZ { get { return BStaionPos.B6Grease.WaitZ; } }            // 安全高度（等待 Z）
        private static double B6StartX { get { return BStaionPos.B6Grease.CalbNeedleX; } }     // 对针位置 X
        private static double B6StartY { get { return BStaionPos.B6Grease.CalbNeedleY; } }     // 对针位置 Y
        private static double B6DropZ { get { return BStaionPos.B6Grease.CalbNeedleZ; } }      // 对针下降位 Z

        /// <summary>X 对针光纤：true = 针挡住光（SensorReverse 处理常闭型光纤）</summary>
        private static bool B6SensorX
        {
            get
            {
                return MainData.Input_右点胶X对针 != null
                       && (MainData.Input_右点胶X对针.Value != B6NeedleAlignPara.SensorReverse);
            }
        }

        /// <summary>Y 对针光纤：true = 针挡住光</summary>
        private static bool B6SensorY
        {
            get
            {
                return MainData.Input_右点胶Y对针 != null
                       && (MainData.Input_右点胶Y对针.Value != B6NeedleAlignPara.SensorReverse);
            }
        }

        /// <summary>两路光纤都压住针（对中前必须是这个状态，否则说明 Z 没降够 / 针不在工装内）</summary>
        private static bool B6AllOn { get { return B6SensorX && B6SensorY; } }

        /// <summary>两路光纤都脱离（找针尖时以这个状态作为"针尖已到光路以上"）</summary>
        private static bool B6AllOff { get { return !B6SensorX && !B6SensorY; } }

        /// <summary>
        /// B6 右点胶针 —— 自动对针。每个扫描周期调一次（非阻塞），步骤见 g_AutoB6NeedleAlignStep。
        /// </summary>
        public static void Logic_AutoB6NeedleAlign()
        {
            NeedleAlignPara p = B6NeedleAlignPara;      // 工艺参数（搜索范围/步距/超时/阈值）
            NeedleAlignState s = g_B6NeedleAlign;       // 运行状态（扫描缓存/结果/基准）

            //------------------------------------------------------------------ 整机暂停：原地保持
            if (Logic.MachinePauseFlag)
            {
                s.StepTimer.ReSet();        // 暂停期间不计超时，避免恢复后误报警
                return;
            }

            //------------------------------------------------------------------ 整机停止：走异常收尾
            //  手动调试模式（界面【一键对针】）下整机本来就是停止状态，StopFlag 也可能是清料残留的 true，
            //  这时候不能把流程掐掉，否则手动一次都跑不完。
            if (!s.ManualMode && Logic.MachineStopFlag && g_AutoB6NeedleAlignStep != NeedleAlignStep.StepWait)
            {
                s.ErrorMsg = p.Name + " 整机停止，流程中断";
                AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step60);
            }

            //------------------------------------------------------------------ 单步超时监控
            if (g_AutoB6NeedleAlignStep != NeedleAlignStep.StepWait
                && g_AutoB6NeedleAlignStep != NeedleAlignStep.Step50
                && g_AutoB6NeedleAlignStep != NeedleAlignStep.Step60
                && g_AutoB6NeedleAlignStep != NeedleAlignStep.Step61
                && s.StepTimer.DelayS(p.StepTimeoutS))
            {
                AlignFail(ref g_AutoB6NeedleAlignStep, s, p.Name,
                    "超时：卡在 " + (int)g_AutoB6NeedleAlignStep + " 步（>" + p.StepTimeoutS.ToString("0.#") + "s）");
            }

            switch (g_AutoB6NeedleAlignStep)
            {
                //========================================================== 空闲
                case NeedleAlignStep.StepWait:
                    return;

                //========================================================== 入口：参数 + 安全检查
                case NeedleAlignStep.Step0:
                    {
                        // 0) 工艺参数：已在打开项目时由 MotPara.ReadStationPara → NeedlePara.ReadPara() 统一读过，
                        //    流程里不再重复读文件（旧两行注释保留）。
                        //===== 2026-12-24 修改：参数读取统一到项目读取入口，流程内不再调用 =====
                        // // 0) 工艺参数只读一次（重复调用无副作用）：保证自动流程没打开过参数页时，
                        // //    用的也是 NeedlePara.ini 里的值，而不是代码里的默认值。
                        // NeedlePara.EnsureLoaded();
                        // 1) 取本工位当前示教值（每次对针都取最新值，参数页改完立即生效）
                        s.StartX = B6StartX;
                        s.StartY = B6StartY;
                        s.DropZTarget = B6DropZ;

                        // 2) 未示教保护：对针位置 X/Y 全 0 = 没示教，拒绝动作
                        if (p.CheckPosTaught && s.StartX == 0 && s.StartY == 0)
                        {
                            AlignReject(ref g_AutoB6NeedleAlignStep, s, p.Name,
                                "对针位置未示教（CalbNeedleX/Y 全为 0），流程不执行");
                            return;
                        }

                        // 3) 对针下降位保护：必须比安全高度明显低（按 ZDownSign 判方向），否则视为没示教
                        //    没这一条时，CalbNeedleZ 默认 0 会让 Z 一路跑到最高位，光纤永远压不住针。
                        if (p.CheckPosTaught && (s.DropZTarget - B6SafeZ) * p.ZDownSign < 0.5)
                        {
                            AlignReject(ref g_AutoB6NeedleAlignStep, s, p.Name,
                                "对针下降 Z 未示教或方向不对（CalbNeedleZ=" + s.DropZTarget.ToString("0.000")
                                + "，安全高度 WaitZ=" + B6SafeZ.ToString("0.000") + "，应比安全高度低 ≥0.5mm）");
                            return;
                        }

                        // 4) 清本次结果（基准值保留）+ 置结束码为"执行中"
                        s.Result = false;
                        s.ErrorMsg = "";
                        s.ClearResult();
                        s.ClearScan();
                        s.ResultCode = NeedleAlignResult.Running;

                        // 5) 三轴停稳后才允许动作
                        if (MainData.RightGlueX.m_bStop && MainData.RightGlueY.m_bStop
                            && MainData.RightGlueZ.m_bStop)
                        {
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step1);
                        }
                    }
                    break;

                //========================================================== 1. Z 抬到安全高度
                case NeedleAlignStep.Step1:
                    {
                        if (MainData.RightGlueZ.m_bNormalStop && MainData.RightGlueX.m_bNormalStop
                            && MainData.RightGlueY.m_bNormalStop)
                        {
                            MainData.RightGlueZ.MoveAbsPosBaseAuto(B6SafeZ);
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step2);
                        }
                    }
                    break;
                case NeedleAlignStep.Step2:
                    {
                        if (MainData.RightGlueZ.m_bNormalStop && s.ActionTimer.DelayS(0.2))
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step3);
                    }
                    break;

                //========================================================== 2. 先 XY 到对针位置
                case NeedleAlignStep.Step3:
                    {
                        if (MainData.RightGlueX.m_bNormalStop && MainData.RightGlueY.m_bNormalStop)
                        {
                            MainData.RightGlueX.MoveAbsPosBaseAuto(s.StartX);
                            MainData.RightGlueY.MoveAbsPosBaseAuto(s.StartY);
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step4);
                        }
                    }
                    break;
                case NeedleAlignStep.Step4:
                    {
                        if (MainData.RightGlueX.m_bNormalStop && MainData.RightGlueY.m_bNormalStop
                            && AlignInPos(MainData.RightGlueX, s.StartX, p.PosDeviation)
                            && AlignInPos(MainData.RightGlueY, s.StartY, p.PosDeviation)
                            && s.ActionTimer.DelayS(p.InPosWaitS))
                        {
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step5);
                        }
                    }
                    break;

                //========================================================== 3. 再降 Z 到对针下降位
                case NeedleAlignStep.Step5:
                    {
                        if (MainData.RightGlueZ.m_bNormalStop)
                        {
                            MainData.RightGlueZ.MoveAbsPosBaseAuto(s.DropZTarget);
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step6);
                        }
                    }
                    break;
                case NeedleAlignStep.Step6:
                    {
                        if (!(MainData.RightGlueZ.m_bNormalStop
                              && AlignInPos(MainData.RightGlueZ, s.DropZTarget, p.PosDeviation)
                              && s.ActionTimer.DelayS(p.InPosWaitS)))
                            break;

                        // 降到对针位后必须至少有一路光纤压住针，两路都没信号说明针不在工装里 / Z 降得不够
                        if (B6AllOff)
                        {
                            AlignFail(ref g_AutoB6NeedleAlignStep, s, p.Name,
                                "Z 已降到对针位 " + s.DropZTarget.ToString("0.000")
                                + "，但 X/Y 两路光纤都没有信号（对针下降 Z 不够深，或针头不在对针工装内）");
                            break;
                        }
                        if (!B6AllOn)
                        {
                            Logger.GetInstance().Warning(
                                p.Name + " 降到对针位 " + s.DropZTarget.ToString("0.000") + " 时只有一路光纤有信号（X="
                                + B6SensorX + "，Y=" + B6SensorY + "），继续按单侧对中");
                        }

                        s.ScanAxis = 0;                 // 先跑 X 方向
                        AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step10);
                    }
                    break;

                //===== 2026-12-24 修改：标题由“二分精化”改为“小步精化”（原注释保留在下一行）=====
                // 原注释：//========================================================== 4. X 方向：粗扫 + 二分精化 + 归中
                //========================================================== 4. X 方向：粗扫 + 小步精化 + 归中
                case NeedleAlignStep.Step10:
                    {
                        if (p.XSearchRange <= 0)
                        {
                            AlignFail(ref g_AutoB6NeedleAlignStep, s, p.Name, "X 搜索范围必须大于 0");
                            break;
                        }
                        s.ScanStep = p.CoarseStep > 0 ? p.CoarseStep : 0.1;
                        s.ScanLo = s.StartX - p.XSearchRange;
                        s.ScanHi = s.StartX + p.XSearchRange;
                        s.ScanPos = s.ScanLo;
                        s.ClearScan();
                        AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step11);
                    }
                    break;
                case NeedleAlignStep.Step11:
                    {
                        if (MainData.RightGlueX.m_bNormalStop)
                        {
                            MainData.RightGlueX.MoveAbsPosBaseAuto(s.ScanPos);
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step12);
                        }
                    }
                    break;
                case NeedleAlignStep.Step12:
                    {
                        if (MainData.RightGlueX.m_bNormalStop
                            && AlignInPos(MainData.RightGlueX, s.ScanPos, p.PosDeviation))
                        {
                            s.Poses.Add(s.ScanPos);
                            s.Trigs.Add(B6SensorX);
                            s.ScanIndex++;
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step13);
                        }
                    }
                    break;
                case NeedleAlignStep.Step13:
                    {
                        double next = s.ScanLo + s.ScanIndex * s.ScanStep;
                        if (next > s.ScanHi + 1e-9)
                        {
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step14);
                        }
                        else
                        {
                            s.ScanPos = next;
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step11);
                        }
                    }
                    break;
                case NeedleAlignStep.Step14:
                    {
                        int runStart, runEnd;
                        if (!AlignFindRun(s, s.StartX, "X", out runStart, out runEnd))
                        {
                            AlignFail(ref g_AutoB6NeedleAlignStep, s, p.Name, "X 方向扫描范围内未检测到针（全程无遮挡）");
                            break;
                        }
                        s.RunStart = runStart;
                        s.RunEnd = runEnd;

                        //===== 2026-12-24 修改（小步找边界）：初始化改成“从遮挡段起点向左/终点向右小步走” =====
                        //  旧二分法初始化（保留原文）：
                        // s.RefineEdge = 0;
                        // s.RefineIter = 0;
                        // s.RefA = s.RunStart > 0 ? s.Poses[s.RunStart - 1] : s.Poses[s.RunStart] - s.ScanStep;
                        // s.RefB = s.Poses[s.RunStart];
                        s.FineDir = -1;                                 // -1 = 向左：从第一个“挡住”的粗扫点往外走，找左边界
                        s.FinePos = s.Poses[s.RunStart];                // 起点一定是挡住的粗扫点
                        s.FineLastOn = s.FinePos;                      // 上一个仍挡住的位置
                        s.FineIter = 0;                                 // 当前边界已连续走的步数
                        AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step15);
                    }
                    break;
                //===== 2026-12-24 修改（小步找边界）：本段原二分法 Step15~17 已停用，旧代码原文保留在下方注释里 =====
                //  新做法：从“挡住”的粗扫点出发，每次沿 FineDir 走一个 FineStep；
                //          还挡着就记住位置继续走，第一次不挡时，取“上一个挡点 + 这个不挡点”的中点为边界；
                //          左边界（FineDir=-1）走完后自动换成右边界（FineDir=+1），从遮挡段终点继续往右走。
                case NeedleAlignStep.Step15:
                    {
                        if (MainData.RightGlueX.m_bNormalStop)
                        {
                            double fine = p.FineStep > 0 ? p.FineStep : 0.01;
                            s.FinePos += s.FineDir * fine;               // 朝感应区外走一个小步
                            MainData.RightGlueX.MoveAbsPosBaseAuto(s.FinePos);
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step16);
                        }
                    }
                    break;
                case NeedleAlignStep.Step16:
                    {
                        if (MainData.RightGlueX.m_bNormalStop
                            && AlignInPos(MainData.RightGlueX, s.FinePos, p.PosDeviation))
                        {
                            bool on = B6SensorX;
                            if (on)
                            {
                                // 还挡住：记住这个挡点，继续往外走
                                s.FineLastOn = s.FinePos;
                                s.FineIter++;
                                // 保护：粗扫已确认遮挡段外一格是不挡的；走完粗扫一个步距再多 2 步仍不脱离，判异常
                                double fine = p.FineStep > 0 ? p.FineStep : 0.01;
                                int maxIter = (int)Math.Ceiling(s.ScanStep / fine) + 2;
                                if (s.FineIter > maxIter)
                                {
                                    AlignFail(ref g_AutoB6NeedleAlignStep, s, p.Name,
                                        "X 边界精化 " + maxIter + " 步后仍未脱离光纤（光纤常挡或针超出扫描范围）");
                                    break;
                                }
                                AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step15);
                                break;
                            }

                            // 不挡：上一个挡点和这个不挡点的中点就是边界
                            double edge = (s.FineLastOn + s.FinePos) / 2;
                            if (s.FineDir < 0)
                            {
                                s.NegEdge = edge;                         // 左边界完成
                                s.FineDir = 1;                            // 换右边界：从遮挡段最后一点往右走
                                s.FinePos = s.Poses[s.RunEnd];
                                s.FineLastOn = s.FinePos;
                                s.FineIter = 0;
                                AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step15);
                            }
                            else
                            {
                                s.PosEdge = edge;                         // 右边界完成
                                s.Width = s.PosEdge - s.NegEdge;
                                s.Center = (s.NegEdge + s.PosEdge) / 2;
                                AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step18);
                            }
                        }
                    }
                    break;
                //                 case NeedleAlignStep.Step15:
                //                     {
                //                         if (MainData.RightGlueX.m_bNormalStop)
                //                         {
                //                             s.RefMid = (s.RefA + s.RefB) / 2;
                //                             MainData.RightGlueX.MoveAbsPosBaseAuto(s.RefMid);
                //                             AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step16);
                //                         }
                //                     }
                //                     break;
                //                 case NeedleAlignStep.Step16:
                //                     {
                //                         if (MainData.RightGlueX.m_bNormalStop
                //                             && AlignInPos(MainData.RightGlueX, s.RefMid, p.PosDeviation))
                //                         {
                //                             bool on = B6SensorX;
                //                             if (s.RefineEdge == 0)          // 左边界：未遮挡 → 遮挡
                //                             {
                //                                 if (on) s.RefB = s.RefMid;
                //                                 else s.RefA = s.RefMid;
                //                             }
                //                             else                            // 右边界：遮挡 → 未遮挡
                //                             {
                //                                 if (on) s.RefA = s.RefMid;
                //                                 else s.RefB = s.RefMid;
                //                             }
                //                             s.RefineIter++;
                //                             AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step17);
                //                         }
                //                     }
                //                     break;
                //                 case NeedleAlignStep.Step17:
                //                     {
                //                         double fine = p.FineStep > 0 ? p.FineStep : 0.01;
                //                         if (Math.Abs(s.RefB - s.RefA) > fine && s.RefineIter < p.RefineMaxIter)
                //                         {
                //                             AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step15);
                //                             break;
                //                         }
                //
                //                         double edge = (s.RefA + s.RefB) / 2;
                //                         if (s.RefineEdge == 0)
                //                         {
                //                             s.NegEdge = edge;
                //                             s.RefineEdge = 1;
                //                             s.RefineIter = 0;
                //                             s.RefA = s.Poses[s.RunEnd];
                //                             s.RefB = s.RunEnd < s.Poses.Count - 1
                //                                 ? s.Poses[s.RunEnd + 1]
                //                                 : s.Poses[s.RunEnd] + s.ScanStep;
                //                             AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step15);
                //                         }
                //                         else
                //                         {
                //                             s.PosEdge = edge;
                //                             s.Width = s.PosEdge - s.NegEdge;
                //                             s.Center = (s.NegEdge + s.PosEdge) / 2;
                //                             AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step18);
                //                         }
                //                     }
                //                     break;

                case NeedleAlignStep.Step18:
                    {
                        if (MainData.RightGlueX.m_bNormalStop)
                        {
                            MainData.RightGlueX.MoveAbsPosBaseAuto(s.Center);
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step19);
                        }
                    }
                    break;
                case NeedleAlignStep.Step19:
                    {
                        if (MainData.RightGlueX.m_bNormalStop
                            && AlignInPos(MainData.RightGlueX, s.Center, p.PosDeviation))
                        {
                            s.NeedleX = s.Center;
                            s.NeedleWidthX = s.Width;
                            s.ScanAxis = 1;                 // 切 Y 方向
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step25);
                        }
                    }
                    break;

                //===== 2026-12-24 修改：标题由“二分精化”改为“小步精化”（原注释保留在下一行）=====
                // 原注释：//========================================================== 5. Y 方向：粗扫 + 二分精化 + 归中
                //========================================================== 5. Y 方向：粗扫 + 小步精化 + 归中
                case NeedleAlignStep.Step25:
                    {
                        if (p.YSearchRange <= 0)
                        {
                            AlignFail(ref g_AutoB6NeedleAlignStep, s, p.Name, "Y 搜索范围必须大于 0");
                            break;
                        }
                        s.ScanStep = p.CoarseStep > 0 ? p.CoarseStep : 0.1;
                        s.ScanLo = s.StartY - p.YSearchRange;
                        s.ScanHi = s.StartY + p.YSearchRange;
                        s.ScanPos = s.ScanLo;
                        s.ClearScan();
                        AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step26);
                    }
                    break;
                case NeedleAlignStep.Step26:
                    {
                        if (MainData.RightGlueY.m_bNormalStop)
                        {
                            MainData.RightGlueY.MoveAbsPosBaseAuto(s.ScanPos);
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step27);
                        }
                    }
                    break;
                case NeedleAlignStep.Step27:
                    {
                        if (MainData.RightGlueY.m_bNormalStop
                            && AlignInPos(MainData.RightGlueY, s.ScanPos, p.PosDeviation))
                        {
                            s.Poses.Add(s.ScanPos);
                            s.Trigs.Add(B6SensorY);
                            s.ScanIndex++;
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step28);
                        }
                    }
                    break;
                case NeedleAlignStep.Step28:
                    {
                        double next = s.ScanLo + s.ScanIndex * s.ScanStep;
                        if (next > s.ScanHi + 1e-9)
                        {
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step29);
                        }
                        else
                        {
                            s.ScanPos = next;
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step26);
                        }
                    }
                    break;
                case NeedleAlignStep.Step29:
                    {
                        int runStart, runEnd;
                        if (!AlignFindRun(s, s.StartY, "Y", out runStart, out runEnd))
                        {
                            AlignFail(ref g_AutoB6NeedleAlignStep, s, p.Name, "Y 方向扫描范围内未检测到针（全程无遮挡）");
                            break;
                        }
                        s.RunStart = runStart;
                        s.RunEnd = runEnd;

                        //===== 2026-12-24 修改（小步找边界）：初始化改成“从遮挡段起点向左/终点向右小步走” =====
                        //  旧二分法初始化（保留原文）：
                        // s.RefineEdge = 0;
                        // s.RefineIter = 0;
                        // s.RefA = s.RunStart > 0 ? s.Poses[s.RunStart - 1] : s.Poses[s.RunStart] - s.ScanStep;
                        // s.RefB = s.Poses[s.RunStart];
                        s.FineDir = -1;                                 // -1 = 向左：从第一个“挡住”的粗扫点往外走，找左边界
                        s.FinePos = s.Poses[s.RunStart];                // 起点一定是挡住的粗扫点
                        s.FineLastOn = s.FinePos;                      // 上一个仍挡住的位置
                        s.FineIter = 0;                                 // 当前边界已连续走的步数
                        AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step30);
                    }
                    break;
                //===== 2026-12-24 修改（小步找边界）：本段原二分法 Step30~32 已停用，旧代码原文保留在下方注释里 =====
                //  新做法：从“挡住”的粗扫点出发，每次沿 FineDir 走一个 FineStep；
                //          还挡着就记住位置继续走，第一次不挡时，取“上一个挡点 + 这个不挡点”的中点为边界；
                //          左边界（FineDir=-1）走完后自动换成右边界（FineDir=+1），从遮挡段终点继续往右走。
                case NeedleAlignStep.Step30:
                    {
                        if (MainData.RightGlueY.m_bNormalStop)
                        {
                            double fine = p.FineStep > 0 ? p.FineStep : 0.01;
                            s.FinePos += s.FineDir * fine;               // 朝感应区外走一个小步
                            MainData.RightGlueY.MoveAbsPosBaseAuto(s.FinePos);
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step31);
                        }
                    }
                    break;
                case NeedleAlignStep.Step31:
                    {
                        if (MainData.RightGlueY.m_bNormalStop
                            && AlignInPos(MainData.RightGlueY, s.FinePos, p.PosDeviation))
                        {
                            bool on = B6SensorY;
                            if (on)
                            {
                                // 还挡住：记住这个挡点，继续往外走
                                s.FineLastOn = s.FinePos;
                                s.FineIter++;
                                // 保护：粗扫已确认遮挡段外一格是不挡的；走完粗扫一个步距再多 2 步仍不脱离，判异常
                                double fine = p.FineStep > 0 ? p.FineStep : 0.01;
                                int maxIter = (int)Math.Ceiling(s.ScanStep / fine) + 2;
                                if (s.FineIter > maxIter)
                                {
                                    AlignFail(ref g_AutoB6NeedleAlignStep, s, p.Name,
                                        "Y 边界精化 " + maxIter + " 步后仍未脱离光纤（光纤常挡或针超出扫描范围）");
                                    break;
                                }
                                AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step30);
                                break;
                            }

                            // 不挡：上一个挡点和这个不挡点的中点就是边界
                            double edge = (s.FineLastOn + s.FinePos) / 2;
                            if (s.FineDir < 0)
                            {
                                s.NegEdge = edge;                         // 左边界完成
                                s.FineDir = 1;                            // 换右边界：从遮挡段最后一点往右走
                                s.FinePos = s.Poses[s.RunEnd];
                                s.FineLastOn = s.FinePos;
                                s.FineIter = 0;
                                AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step30);
                            }
                            else
                            {
                                s.PosEdge = edge;                         // 右边界完成
                                s.Width = s.PosEdge - s.NegEdge;
                                s.Center = (s.NegEdge + s.PosEdge) / 2;
                                AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step33);
                            }
                        }
                    }
                    break;
                //                 case NeedleAlignStep.Step30:
                //                     {
                //                         if (MainData.RightGlueY.m_bNormalStop)
                //                         {
                //                             s.RefMid = (s.RefA + s.RefB) / 2;
                //                             MainData.RightGlueY.MoveAbsPosBaseAuto(s.RefMid);
                //                             AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step31);
                //                         }
                //                     }
                //                     break;
                //                 case NeedleAlignStep.Step31:
                //                     {
                //                         if (MainData.RightGlueY.m_bNormalStop
                //                             && AlignInPos(MainData.RightGlueY, s.RefMid, p.PosDeviation))
                //                         {
                //                             bool on = B6SensorY;
                //                             if (s.RefineEdge == 0)
                //                             {
                //                                 if (on) s.RefB = s.RefMid;
                //                                 else s.RefA = s.RefMid;
                //                             }
                //                             else
                //                             {
                //                                 if (on) s.RefA = s.RefMid;
                //                                 else s.RefB = s.RefMid;
                //                             }
                //                             s.RefineIter++;
                //                             AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step32);
                //                         }
                //                     }
                //                     break;
                //                 case NeedleAlignStep.Step32:
                //                     {
                //                         double fine = p.FineStep > 0 ? p.FineStep : 0.01;
                //                         if (Math.Abs(s.RefB - s.RefA) > fine && s.RefineIter < p.RefineMaxIter)
                //                         {
                //                             AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step30);
                //                             break;
                //                         }
                //
                //                         double edge = (s.RefA + s.RefB) / 2;
                //                         if (s.RefineEdge == 0)
                //                         {
                //                             s.NegEdge = edge;
                //                             s.RefineEdge = 1;
                //                             s.RefineIter = 0;
                //                             s.RefA = s.Poses[s.RunEnd];
                //                             s.RefB = s.RunEnd < s.Poses.Count - 1
                //                                 ? s.Poses[s.RunEnd + 1]
                //                                 : s.Poses[s.RunEnd] + s.ScanStep;
                //                             AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step30);
                //                         }
                //                         else
                //                         {
                //                             s.PosEdge = edge;
                //                             s.Width = s.PosEdge - s.NegEdge;
                //                             s.Center = (s.NegEdge + s.PosEdge) / 2;
                //                             AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step33);
                //                         }
                //                     }
                //                     break;

                case NeedleAlignStep.Step33:
                    {
                        if (MainData.RightGlueY.m_bNormalStop)
                        {
                            MainData.RightGlueY.MoveAbsPosBaseAuto(s.Center);
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step34);
                        }
                    }
                    break;
                case NeedleAlignStep.Step34:
                    {
                        if (MainData.RightGlueY.m_bNormalStop
                            && AlignInPos(MainData.RightGlueY, s.Center, p.PosDeviation))
                        {
                            s.NeedleY = s.Center;
                            s.NeedleWidthY = s.Width;
                            // XY 都归中 → 开始向上抬 Z 找针尖
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step35);
                        }
                    }
                    break;

                //========================================================== 6. 中心之后：向上抬 Z 找针尖
                //  原理：针尖已经对在两路光纤的交叉点上，慢慢往上抬，针尖退出光路时
                //        两路光纤同时恢复 → 这个高度就是针尖 Z。抬的过程中还没脱离就继续抬。
                case NeedleAlignStep.Step35:
                    {
                        if (!MainData.RightGlueZ.m_bNormalStop) break;

                        s.ZProbeStart = MainData.RightGlueZ.m_NowPosMm;
                        s.ZProbeLastBlocked = s.ZProbeStart;
                        s.ZProbeCount = 0;

                        // 还没抬光纤就全脱离了：说明针尖本来就高于光路，直接取当前 Z 并提示
                        if (B6AllOff)
                        {
                            s.NeedleZ = s.ZProbeStart;
                            Logger.GetInstance().Warning(
                                p.Name + " 归中后光纤已经全部脱离（当前Z=" + s.ZProbeStart.ToString("0.000")
                                + "），针尖可能高于光路，请检查对针下降 Z");
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step40);
                            break;
                        }

                        AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step36);
                    }
                    break;
                case NeedleAlignStep.Step36:
                    {
                        if (!MainData.RightGlueZ.m_bNormalStop) break;

                        double step = p.ProbeStep > 0 ? p.ProbeStep : 0.05;
                        double next = p.ZUpTarget(s.ZProbeStart, step * (s.ZProbeCount + 1));

                        // 上抬行程保护：抬了 MaxProbeDistance 还脱离不了，说明针太长 / 光路卡住，报 NG
                        if (p.ZUpTravel(s.ZProbeStart, next) > Math.Abs(p.MaxProbeDistance))
                        {
                            AlignFail(ref g_AutoB6NeedleAlignStep, s, p.Name,
                                "向上抬 Z " + Math.Abs(p.MaxProbeDistance).ToString("0.00")
                                + "mm 后两路光纤仍未脱离（针尖没有退出光路）");
                            break;
                        }

                        s.ZProbeTarget = next;
                        MainData.RightGlueZ.MoveAbsPosBaseAuto(next);
                        AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step37);
                    }
                    break;
                case NeedleAlignStep.Step37:
                    {
                        if (!(MainData.RightGlueZ.m_bNormalStop
                              && AlignInPos(MainData.RightGlueZ, s.ZProbeTarget, p.PosDeviation)))
                            break;

                        if (B6AllOff)
                        {
                            // 针尖 Z = "上一处还挡着" 与 "这一处已脱离" 的中点
                            s.NeedleZ = (s.ZProbeLastBlocked + s.ZProbeTarget) / 2;
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step40);
                        }
                        else
                        {
                            s.ZProbeLastBlocked = s.ZProbeTarget;
                            s.ZProbeCount++;
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step36);
                        }
                    }
                    break;

                //========================================================== 7. 收尾：Z 抬回安全高度
                case NeedleAlignStep.Step40:
                    {
                        if (MainData.RightGlueZ.m_bNormalStop)
                        {
                            MainData.RightGlueZ.MoveAbsPosBaseAuto(B6SafeZ);
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step41);
                        }
                    }
                    break;
                case NeedleAlignStep.Step41:
                    {
                        if (MainData.RightGlueZ.m_bNormalStop && s.ActionTimer.DelayS(p.InPosWaitS))
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step50);
                    }
                    break;

                //========================================================== 8. 正常结束：算基准与偏差
                case NeedleAlignStep.Step50:
                    {
                        s.Result = true;
                        s.ErrorMsg = "";

                        // 第一次对针：本次测量值直接成为基准，偏差全 0
                        bool firstTime = !s.HasBaseline;
                        if (firstTime)
                        {
                            s.BaselineX = s.NeedleX;
                            s.BaselineY = s.NeedleY;
                            s.BaselineZ = s.NeedleZ;
                            s.HasBaseline = true;
                            s.OffsetX = 0;
                            s.OffsetY = 0;
                            s.OffsetZ = 0;
                            s.OutOfTolerance = false;

                            NeedlePara.SaveBaseline(p.Station, s);       // 落盘，断电/重启后还在
                            Logger.GetInstance().Info(
                                p.Name + " 首次对针：已保存基准 X=" + s.BaselineX.ToString("0.000")
                                + " Y=" + s.BaselineY.ToString("0.000") + " Z=" + s.BaselineZ.ToString("0.000")
                                + "，偏差全部为 0");
                        }
                        else
                        {
                            s.OffsetX = s.NeedleX - s.BaselineX;
                            s.OffsetY = s.NeedleY - s.BaselineY;
                            s.OffsetZ = s.NeedleZ - s.BaselineZ;

                            s.OutOfTolerance = p.CheckOffsetTolerance
                                && (Math.Abs(s.OffsetX) > p.OffsetTolerance
                                 || Math.Abs(s.OffsetY) > p.OffsetTolerance
                                 || Math.Abs(s.OffsetZ) > p.OffsetTolerance);
                        }

                        Logger.GetInstance().Info(
                            p.Name + " 完成：针尖 X=" + s.NeedleX.ToString("0.000")
                            + " Y=" + s.NeedleY.ToString("0.000") + " Z=" + s.NeedleZ.ToString("0.000")
                            + "；基准 X=" + s.BaselineX.ToString("0.000")
                            + " Y=" + s.BaselineY.ToString("0.000") + " Z=" + s.BaselineZ.ToString("0.000")
                            + "；偏差 X=" + s.OffsetX.ToString("+0.000;-0.000;0.000")
                            + " Y=" + s.OffsetY.ToString("+0.000;-0.000;0.000")
                            + " Z=" + s.OffsetZ.ToString("+0.000;-0.000;0.000")
                            + "；遮挡宽度 X=" + s.NeedleWidthX.ToString("0.000")
                            + " / Y=" + s.NeedleWidthY.ToString("0.000")
                            + (s.OutOfTolerance ? "（超差 >" + p.OffsetTolerance.ToString("0.000") + "）" : ""));

                        if (s.OutOfTolerance)
                        {
                            string msg = p.Name + " 对针偏差超差：X=" + s.OffsetX.ToString("0.000")
                                         + " Y=" + s.OffsetY.ToString("0.000") + " Z=" + s.OffsetZ.ToString("0.000")
                                         + "（阈值 " + p.OffsetTolerance.ToString("0.000") + "mm），请确认针头是否装偏/机构是否松动";
                            AlarmManager.AddAlarm(msg, level: 2, source: p.Name);
                            Logger.GetInstance().Warning(msg);
                        }

                        s.ResultCode = NeedleAlignResult.DoneOK;
                        s.StepTimer.ReSet();
                        s.ActionTimer.ReSet();
                        g_AutoB6NeedleAlignStep = NeedleAlignStep.StepWait;
                    }
                    break;

                //========================================================== 9. 异常收尾：抬 Z
                case NeedleAlignStep.Step60:
                    {
                        // Z 还在动时先等它自己停（最多 2s），停稳后再抬到安全高度
                        if (MainData.RightGlueZ.m_bStop || s.ActionTimer.DelayS(2))
                        {
                            MainData.RightGlueZ.MoveAbsPosBaseAuto(B6SafeZ);
                            AlignEnter(ref g_AutoB6NeedleAlignStep, s, NeedleAlignStep.Step61);
                        }
                    }
                    break;
                case NeedleAlignStep.Step61:
                    {
                        // 抬起到位，或兜底 3 秒后无论是否到位都退出（避免异常时死等）
                        if (MainData.RightGlueZ.m_bNormalStop || s.ActionTimer.DelayS(3))
                        {
                            s.Result = false;
                            s.ResultCode = NeedleAlignResult.DoneNG;
                            s.StepTimer.ReSet();
                            s.ActionTimer.ReSet();
                            g_AutoB6NeedleAlignStep = NeedleAlignStep.StepWait;
                        }
                    }
                    break;
            }
        }

        #endregion

        #region ================= 共用工具函数（三个工位同一套，只做纯计算 / 统一收尾） =================

        /// <summary>
        /// 切步骤：同时复位两个定时器（所有步骤跳转都必须走这里，等价于原来的 s.Enter）。
        /// 步骤变量是 static 字段，所以用 ref 传进来。
        /// </summary>
        private static void AlignEnter(ref NeedleAlignStep step, NeedleAlignState s, NeedleAlignStep next)
        {
            step = next;
            s.StepTimer.ReSet();
            s.ActionTimer.ReSet();
        }

        /// <summary>轴位置到位判定（反馈位置与指令位置之差在允许偏差内）</summary>
        private static bool AlignInPos(YKAxis axis, double target, double dev)
        {
            return Math.Abs(axis.m_NowPosMm - target) <= Math.Abs(dev);
        }

        /// <summary>
        /// 分析粗扫采样，找离标称值最近的遮挡区间。
        /// 找到 → true 并给出区间下标；没找到 → false（由调用方报 NG 原因，本函数不发报警）。
        /// </summary>
        private static bool AlignFindRun(NeedleAlignState s, double nominal, string axisName,
                                         out int runStart, out int runEnd)
        {
            runStart = -1;
            runEnd = -1;
            double bestDist = double.MaxValue;

            int i = 0;
            while (i < s.Trigs.Count)
            {
                if (!s.Trigs[i])
                {
                    i++;
                    continue;
                }
                int st = i;
                while (i < s.Trigs.Count && s.Trigs[i])
                {
                    i++;
                }
                int ed = i - 1;

                double mid = (s.Poses[st] + s.Poses[ed]) / 2;
                double dist = Math.Abs(mid - nominal);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    runStart = st;
                    runEnd = ed;
                }
            }

            return runStart >= 0;
        }

        /// <summary>
        /// 对针失败统一处理：报警 + 记日志 + 进异常收尾（Step60 抬 Z）。
        /// </summary>
        private static void AlignFail(ref NeedleAlignStep step, NeedleAlignState s, string name, string reason)
        {
            string msg = name + " 对针失败：" + reason;
            AlarmManager.AddAlarm(msg, level: 1, source: name);
            Logger.GetInstance().Error(msg);
            s.ErrorMsg = msg;
            s.Result = false;
            AlignEnter(ref step, s, NeedleAlignStep.Step60);
        }

        /// <summary>
        /// 入口条件不满足（未示教 / 参数不对）：一根轴都不动，直接判 NG 回空闲。
        /// 与 AlignFail 的区别：这里不能走 Step60，因为流程还没开始动，抬 Z 反而多一个动作。
        /// </summary>
        private static void AlignReject(ref NeedleAlignStep step, NeedleAlignState s, string name, string reason)
        {
            string msg = name + " 对针未执行：" + reason;
            AlarmManager.AddAlarm(msg, level: 1, source: name);
            Logger.GetInstance().Error(msg);
            s.ErrorMsg = msg;
            s.Result = false;
            s.ResultCode = NeedleAlignResult.DoneNG;
            step = NeedleAlignStep.StepWait;
        }

        #endregion
    }
}
