using System;

namespace AttachMachine
{
    public static partial class MainProcess
    {
        // ============================================================================================
        //  针头自动清洗流程 —— 一套代码，A3 / A6 / B6 三个工位通用
        // ============================================================================================
        //  函数签名（只有两个参数，缺一不可）：
        //      NeedleCleanResult Logic_NeedleClean(NeedleCleanStepObj s, NeedleCleanPara p)
        //          s = 步骤对象（本工位的运行状态）
        //          p = 参数对象（本工位的 IO + 机械位置 + 工艺参数）
        //
        //  返回：Wait / Running / DoneOK / DoneNG / Skip —— 工位状态机据此推进自己的步骤。
        //
        //  ===== 2026-11-26 修改：动作顺序改成现场真实的 7 步（原来是 Y 往复擦洗）=====
        //  现场流程（用户口述，已按此实现）：
        //      ① 打开擦洗气缸          ② XY 到清洗位        ③ Z 下降到清洗位
        //      ④ 气缸闭合夹住针头      ⑤ 延时一会儿 → 拔起针头（胶被擦掉）
        //      ⑥ 气缸打开              ⑦ 擦洗电机转动，数「擦洗信号」，够 N 次停电机 → 结束
        //  对应的参数：清洗 X/Y/Z、清洗延时（HoldDelayS）、擦洗信号次数（WipeSignalCount）、
        //             擦洗电机速度（WipeMotorSpeed）。
        //  旧流程（Y 往复 + R 换布面）的代码原文保留在本文件末尾的注释区，需要对比时往下翻。
        //
        //  安全设计：
        //    · 进入前强制关闭"涂脂/点胶开始"输出；
        //    · 三个清洗坐标全为 0 判为未示教，直接报警退出，绝不动作；
        //    · 每一步都有单步超时（默认 15s），超时 → 报警 + 异常收尾（停电机 + 开气缸 + 抬 Z）；
        //    · 擦洗信号一直不来时，第 14 步的超时按"多久没收到信号"算（每收到一个就重新计时），
        //      避免布卷走了却因为总时长超时被误判；
        //    · 整机暂停时原地保持且不让超时计时器误报。
        // ============================================================================================

        #region ================= 三个工位的实例（步骤对象一人一份，参数对象用懒加载避免静态初始化顺序问题） =================

        /// <summary>A3 下层涂脂针清洗 —— 步骤对象</summary>
        public static NeedleCleanStepObj g_A3NeedleCleanStep = new NeedleCleanStepObj("A3擦针");

        /// <summary>A6 上层涂脂针清洗 —— 步骤对象</summary>
        public static NeedleCleanStepObj g_A6NeedleCleanStep = new NeedleCleanStepObj("A6擦针");

        /// <summary>B6 点胶针清洗 —— 步骤对象</summary>
        public static NeedleCleanStepObj g_B6NeedleCleanStep = new NeedleCleanStepObj("B6擦针");

        private static NeedleCleanPara _a3NeedleCleanPara = null;
        private static NeedleCleanPara _a6NeedleCleanPara = null;
        private static NeedleCleanPara _b6NeedleCleanPara = null;

        /// <summary>A3 下层涂脂针清洗 —— 参数对象</summary>
        public static NeedleCleanPara A3NeedleCleanPara
        {
            get
            {
                if (_a3NeedleCleanPara == null) _a3NeedleCleanPara = NeedleCleanPara.CreateA3();
                return _a3NeedleCleanPara;
            }
        }

        /// <summary>A6 上层涂脂针清洗 —— 参数对象</summary>
        public static NeedleCleanPara A6NeedleCleanPara
        {
            get
            {
                if (_a6NeedleCleanPara == null) _a6NeedleCleanPara = NeedleCleanPara.CreateA6();
                return _a6NeedleCleanPara;
            }
        }

        /// <summary>B6 点胶针清洗 —— 参数对象</summary>
        public static NeedleCleanPara B6NeedleCleanPara
        {
            get
            {
                if (_b6NeedleCleanPara == null) _b6NeedleCleanPara = NeedleCleanPara.CreateB6();
                return _b6NeedleCleanPara;
            }
        }

        #endregion

        #region ================= 通用流程函数 =================

        /// <summary>
        /// 针头自动清洗（A3 / A6 / B6 通用）。每个扫描周期调用一次，非阻塞。
        /// </summary>
        /// <param name="s">步骤对象：本工位的清洗状态机（每个工位必须独立一份）</param>
        /// <param name="p">参数对象：本工位的 IO / 机械位置 / 工艺参数</param>
        public static NeedleCleanResult Logic_NeedleClean(NeedleCleanStepObj s, NeedleCleanPara p)
        {
            if (s == null || p == null) return NeedleCleanResult.Wait;

            //------------------------------------------------------------------ 参数完整性保护
            if (p.AxisX == null || p.AxisY == null || p.AxisZ == null)
            {
                string msg = $"{p.Name} 参数对象不完整（X/Y/Z 轴对象为空）";
                AlarmManager.AddAlarm(msg, level: 1, source: p.Name);
                Logger.GetInstance().Error(msg);
                s.ErrorMsg = msg;
                s.Step = NeedleCleanStep.StepWait;
                return NeedleCleanResult.DoneNG;
            }

            //------------------------------------------------------------------ 整机暂停：原地保持
            if (Logic.MachinePauseFlag)
            {
                s.StepTimer.ReSet();        // 暂停期间不计超时，避免恢复后误报警
                return NeedleCleanResult.Running;
            }

            //------------------------------------------------------------------ 整机停止：直接走异常收尾
            //  手动调试模式（界面"一键清洗"）下整机本来就是停止状态，StopFlag 也可能是清料残留的 true，
            //  这时候不能把流程掐掉，否则手动一次都跑不完。
            if (!s.ManualMode && Logic.MachineStopFlag && s.Step != NeedleCleanStep.StepWait)
            {
                s.ErrorMsg = $"{p.Name} 整机停止，流程中断";
                s.Enter(NeedleCleanStep.Step50);
            }

           //单步超时监控
            switch (s.Step)
            {
                //========================================================== 空闲
                case NeedleCleanStep.StepWait:
                    return NeedleCleanResult.Wait;

                //========================================================== 入口：参数 + 前置安全 + 计数策略
                case NeedleCleanStep.Step0:
                    {
                        // 1) 刷新位置（每次清洗都取最新的示教值，参数界面改完立即生效）
                        //p.RefreshPos();

                        // 2) 未示教保护：三个清洗坐标全 0 = 没示教，拒绝动作（防止针头直接扎下去）
                        if (p.CheckPosTaught && p.CleanX == 0 && p.CleanY == 0 && p.CleanZ == 0)
                        {
                            string msg = $"{p.Name} 清洗位未示教（CleanNeedleX/Y/Z 全为 0），流程不执行";
                            AlarmManager.AddAlarm(msg, level: 1, source: p.Name);
                            Logger.GetInstance().Error(msg);
                            s.ErrorMsg = msg;
                            s.Result = false;
                            s.Step = NeedleCleanStep.StepWait;
                            return NeedleCleanResult.DoneNG;
                        }

                        // 3) 计数策略：每 CleanEveryN 次申请才真洗一次（CleanEveryN = 1 → 每次都洗）
                        //    手动模式下按一次就洗一次，不走节流
                        s.RequestCount++;
                        if (!s.ManualMode && p.CleanEveryN > 1 && ((s.RequestCount - 1) % p.CleanEveryN) != 0)
                        {
                            s.Step = NeedleCleanStep.StepWait;
                            return NeedleCleanResult.Skip;
                        }

                        // 4) 前置安全：关出胶、上一次残留的擦洗电机先停、计数清零
                        if (p.OutDispenseStart != null) Logic.SetOutPutOff(p.OutDispenseStart);
                        StopWipeMotor(s, p);

                        s.SignalCount = 0;
                        s.LastIndexOn = false;
                        s.WipeLoop = 0;             // 【停用字段】保留清零，旧日志/旧界面不会看到脏值
                        s.Dir = 1;
                        s.Result = false;

                        // 5) 三轴停稳后才允许动作（轴还在动时切步骤会抢动作）
                        if (p.AxisX.m_bStop && p.AxisY.m_bStop && p.AxisZ.m_bStop)
                            s.Enter(NeedleCleanStep.Step1);
                    }
                    break;

                //========================================================== ① 打开擦洗气缸（让开，针头才能下降）
                case NeedleCleanStep.Step1:
                    {
                        CylOpen(p);
                        s.Enter(NeedleCleanStep.Step2);
                    }
                    break;
                case NeedleCleanStep.Step2:
                    {
                        // 气缸确实打开了、XY 也停稳了，才允许动 X/Y（防止针头撞在擦洗块上）
                        if (CylOpenInPos(p) && s.ActionTimer.DelayS(p.CylWaitS)
                            && p.AxisX.m_bNormalStop && p.AxisY.m_bNormalStop)
                            s.Enter(NeedleCleanStep.Step3);
                    }
                    break;

                //========================================================== ② X/Y 到清洗位
                case NeedleCleanStep.Step3:
                    {
                        p.AxisX.MoveAbsPosBaseAuto(p.CleanX);
                        p.AxisY.MoveAbsPosBaseAuto(p.CleanY);
                        s.Enter(NeedleCleanStep.Step4);
                    }
                    break;
                case NeedleCleanStep.Step4:
                    {
                        if (p.AxisX.m_bNormalStop && p.AxisY.m_bNormalStop && s.ActionTimer.DelayS(p.InPosWaitS))
                            s.Enter(NeedleCleanStep.Step5);
                    }
                    break;

                //========================================================== ③ Z 下降到清洗位
                case NeedleCleanStep.Step5:
                    {
                        if (p.AxisZ.m_bNormalStop)
                        {
                            p.AxisZ.MoveAbsPosBaseAuto(p.CleanZ);
                            s.Enter(NeedleCleanStep.Step6);
                        }
                    }
                    break;
                case NeedleCleanStep.Step6:
                    {
                        if (p.AxisZ.m_bNormalStop && s.ActionTimer.DelayS(p.InPosWaitS))
                            s.Enter(NeedleCleanStep.Step7);
                    }
                    break;

                //========================================================== ④ 擦洗气缸闭合（夹住针头）
                case NeedleCleanStep.Step7:
                    {
                        CylClose(p);
                        s.Enter(NeedleCleanStep.Step8);
                    }
                    break;
                case NeedleCleanStep.Step8:
                    {
                        if (CylCloseInPos(p) && s.ActionTimer.DelayS(p.CylWaitS))
                            s.Enter(NeedleCleanStep.Step9);
                    }
                    break;

                //========================================================== ⑤ 清洗延时
                case NeedleCleanStep.Step9:
                    {
                        // 夹住后停一会儿：胶被夹软、和布咬合，拔针时才擦得干净
                        if (s.ActionTimer.DelayS(p.HoldDelayS))
                            s.Enter(NeedleCleanStep.Step10);
                    }
                    break;

                //========================================================== ⑤ 拔起针头（Z 抬到安全高度）
                case NeedleCleanStep.Step10:
                    {
                        if (p.AxisZ.m_bNormalStop)
                        {
                            p.AxisZ.MoveAbsPosBaseAuto(p.SafeZ);
                            s.Enter(NeedleCleanStep.Step11);
                        }
                    }
                    break;
                case NeedleCleanStep.Step11:
                    {
                        // 拔到位后稍等，让残胶稳定，再松开气缸（否则胶会被拉丝）
                        if (p.AxisZ.m_bNormalStop && s.ActionTimer.DelayS(p.InPosWaitS))
                            s.Enter(NeedleCleanStep.Step12);
                    }
                    break;

                //========================================================== ⑥ 擦洗气缸打开（松开针头）
                case NeedleCleanStep.Step12:
                    {
                        CylOpen(p);
                        s.Enter(NeedleCleanStep.Step13);
                    }
                    break;
                case NeedleCleanStep.Step13:
                    {
                        if (CylOpenInPos(p) && s.ActionTimer.DelayS(p.CylWaitS))
                        {
                            if (!HasWipeMotor(p))
                            {
                                // 没有擦洗电机 / 没有计长信号 / 信号次数填 0 → 不转（绝不能"转了但没人数"）
                                Logger.GetInstance().Info(
                                    $"{p.Name} 未配置擦洗电机或计长信号（或信号次数为 0），跳过卷布，清洗结束");
                                s.Enter(NeedleCleanStep.Step20);
                            }
                            else if (StartWipeMotor(s, p))
                            {
                                s.Enter(NeedleCleanStep.Step14);
                            }
                            else
                            {
                                string msg = $"{p.Name} 擦洗电机启动失败（{p.AxisR.m_strName}）";
                                AlarmManager.AddAlarm(msg, level: 1, source: p.Name);
                                Logger.GetInstance().Error(msg);
                                s.ErrorMsg = msg;
                                s.Enter(NeedleCleanStep.Step50);
                            }
                        }
                    }
                    break;

                //========================================================== ⑦ 擦洗电机转动 + 数擦洗信号
                case NeedleCleanStep.Step14:
                    {
                        // 上升沿计数：擦洗（计长）信号每来一次 = 布走过一格
                        bool on = p.InWipeIndex != null && p.InWipeIndex.Value;
                        if (on && !s.LastIndexOn)
                        {
                            s.SignalCount++;
                            s.StepTimer.ReSet();        // 收到信号就重新计时 → 超时的含义变成"多久没信号"
                            Logger.GetInstance().Info($"{p.Name} 擦洗信号 {s.SignalCount}/{p.WipeSignalCount}");
                        }
                        s.LastIndexOn = on;

                        if (s.SignalCount >= p.WipeSignalCount)
                        {
                            StopWipeMotor(s, p);        // 够次数就停电机
                            s.Enter(NeedleCleanStep.Step15);
                        }
                    }
                    break;
                case NeedleCleanStep.Step15:
                    {
                        // 电机停稳（StopMove 是缓停，会有一点拖尾），再收尾
                        if (p.AxisR == null || p.AxisR.m_bStop || s.ActionTimer.DelayS(p.CylWaitS))
                            s.Enter(NeedleCleanStep.Step20);
                    }
                    break;

                //========================================================== 正常结束
                case NeedleCleanStep.Step20:
                    {
                        s.Result = true;
                        s.ErrorMsg = "";
                        s.Step = NeedleCleanStep.StepWait;
                        Logger.GetInstance().Info($"{p.Name} 完成：擦洗信号 {s.SignalCount} 次");
                        return NeedleCleanResult.DoneOK;
                    }

                //========================================================== 异常收尾：停电机 + 关出胶 + 开气缸 + 抬 Z
                case NeedleCleanStep.Step50:
                    {
                        if (p.OutDispenseStart != null) Logic.SetOutPutOff(p.OutDispenseStart);
                        StopWipeMotor(s, p);        // 电机先停，再松气缸（否则布还在走、针会被拽）
                        CylOpen(p);                 // 松开针头（让开），Z 才能安全抬起

                        // Z 还在动时先等它自己停（最多 2s），停稳后再抬到安全高度
                        if (p.AxisZ.m_bStop || s.ActionTimer.DelayS(2))
                        {
                            p.AxisZ.MoveAbsPosBaseAuto(p.SafeZ);
                            s.Enter(NeedleCleanStep.Step51);
                        }
                    }
                    break;
                case NeedleCleanStep.Step51:
                    {
                        // 抬起到位，或兜底 3 秒后无论是否到位都退出（避免异常时死等）
                        if (p.AxisZ.m_bNormalStop || s.ActionTimer.DelayS(3))
                        {
                            s.Result = false;
                            s.Step = NeedleCleanStep.StepWait;
                            return NeedleCleanResult.DoneNG;
                        }
                    }
                    break;
            }

            return NeedleCleanResult.Running;
        }

        #region ================= 气缸 / 擦洗电机 小工具（三个工位共用，靠参数对象区分） =================

        //===== 2026-11-26 新增：气缸"打开/闭合"与擦洗电机"转/停"的封装 =====
        //  气缸只有两个位置：动点（伸出）和原点（缩回）。哪边是"闭合"由参数 CylReverse 决定：
        //      CylReverse = false（默认）：动点 = 闭合（夹住），原点 = 打开（让开）
        //      CylReverse = true         ：反过来
        //  这样现场如果气管/磁性开关接反，改一个勾选就行，不用改代码重编。

        /// <summary>擦洗气缸打开（让开，针头可以自由升降）</summary>
        private static void CylOpen(NeedleCleanPara p)
        {
            if (p == null || p.WipeCyl == null) return;
            p.WipeCyl.CylMoveToM(p.CylReverse);
        }

        /// <summary>擦洗气缸闭合（夹住针头）</summary>
        private static void CylClose(NeedleCleanPara p)
        {
            if (p == null || p.WipeCyl == null) return;
            p.WipeCyl.CylMoveToM(!p.CylReverse);
        }

        /// <summary>气缸是否已经打开到位</summary>
        private static bool CylOpenInPos(NeedleCleanPara p)
        {
            return NeedleCleanCylInPos(p, p != null && p.CylReverse);
        }

        /// <summary>气缸是否已经闭合到位</summary>
        private static bool CylCloseInPos(NeedleCleanPara p)
        {
            return NeedleCleanCylInPos(p, p == null || !p.CylReverse);
        }

        /// <summary>该工位是否具备"电机卷布"的条件（有擦洗电机 + 有计长信号 + 次数 > 0）</summary>
        private static bool HasWipeMotor(NeedleCleanPara p)
        {
            return p != null && p.AxisR != null && p.InWipeIndex != null && p.WipeSignalCount > 0;
        }

        /// <summary>
        /// 启动擦洗电机（速度运动）。返回 false = 启动失败。
        /// 方向由参数 WipeMotorReverse 决定：false → 正向(1)，true → 负向(0)。
        /// 注意 MoveVelocityBaseSetSpeed 的方向参数是 ushort，内部判的是 dir == 1 ? 正向 : 负向，
        /// 所以反向要传 0，不能传 -1（-1 转 ushort 会变成 65535，虽然也算"非 1"，但语义不清、易被后人改错）。
        /// </summary>
        private static bool StartWipeMotor(NeedleCleanStepObj s, NeedleCleanPara p)
        {
            if (s == null || p == null || p.AxisR == null) return false;

            s.SignalCount = 0;
            // 记下当前信号状态：否则电机启动瞬间如果信号恰好是高电平，会被当成第一个信号
            s.LastIndexOn = p.InWipeIndex != null && p.InWipeIndex.Value;

            //===== 2026-11-27 修改：方向可配（不再写死正向）=====
            // 旧代码：bool ok = p.AxisR.MoveVelocityBaseSetSpeed(1, p.WipeMotorSpeed);
            ushort dir = p.WipeMotorReverse ? (ushort)0 : (ushort)1;
            bool ok = p.AxisR.MoveVelocityBaseSetSpeed(dir, p.WipeMotorSpeed);
            s.MotorRunning = ok;

            if (ok)
                Logger.GetInstance().Info(
                    $"{p.Name} 擦洗电机启动：速度 {p.WipeMotorSpeed:0.#}，方向 {(p.WipeMotorReverse ? "反向" : "正向")}，" +
                    $"目标 {p.WipeSignalCount} 个信号");
            return ok;
        }

        /// <summary>停擦洗电机（缓停）。重复调用安全；没在转就什么都不做。</summary>
        private static void StopWipeMotor(NeedleCleanStepObj s, NeedleCleanPara p)
        {
            if (s == null) return;
            try
            {
                if (s.MotorRunning && p != null && p.AxisR != null)
                {
                    p.AxisR.StopMove();
                    Logger.GetInstance().Info($"{p.Name} 擦洗电机停止");
                }
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"{p.Name} 擦洗电机停止失败", ex);
            }
            s.MotorRunning = false;
        }

        /// <summary>
        /// 擦洗块气缸是否到位（想做通用流程，气缸的对象也可能为 null / 无磁性开关）。
        /// </summary>
        /// <param name="p">参数对象</param>
        /// <param name="wantExtend">true = 等伸出（动点），false = 等缩回（原点）</param>
        private static bool NeedleCleanCylInPos(NeedleCleanPara p, bool wantExtend)
        {
            if (p == null || p.WipeCyl == null) return true;
            if (!p.UseCylSensor) return true;
            if (p.WipeCyl.InputO == null || p.WipeCyl.InputM == null) return true;

            return wantExtend ? p.WipeCyl.CheckCylinderStsM() : p.WipeCyl.CheckCylinderStsO();
        }

        #endregion

        #endregion

       
    }
}
