using System;
using Tool;

namespace AttachMachine
{
    //===== 2026-12-29 新增：清料（结束生产）状态机 =====
    //  触发：主界面「清料」按钮 → Logic.StopOfSotfware = true → MainProcess 里置 Logic.MachineStopFlag = true
    //  要求（与现场确认的口径一致）：
    //    1、左转盘上料侧在最近的一次上料完成之后就不再去取料（A1 本轮放完就停，吸嘴/夹爪上没有余料）；
    //    2、左转盘不再上料，但节拍机照常转，空穴位自动空拍，A/B 双转盘一路把在制品排空；
    //    3、B 转盘上料本来就跟 A5 的状态走（B1 只有 TableA[5]==BallDone 才上底盖），A 排空后 B 自然停止上新料；
    //    4、双盘都空后，把 4 个料仓（0/1 左外壳/镜头，2/3 右成品/底盖）的上下料盘全部退还料仓，
    //       清料结束 → 设备进入「待复位」(WaitHome)，需要重新复位后才能再次启动。
    //
    //  三个阶段：
    //    Step10_Drain      左仓冻结、A1 停上料 → 等 A/B 双盘排空
    //    Step20_ReturnTray 冻结全部 4 个料仓 → 工作位上的盘退盘 + 平台上的盘直接还盘，直到 4 仓上下料全部还完
    //    Step30_Finish     清标志、复位自动步骤 → MachineRunStep = WaitHome（待复位）
    //
    //  冻结规则（其它模块里通过 IsSiloFrozenByClear 判断，不要另起一套标志）：
    //    左仓 0/1：清料一开始就冻结（不检层、不拉新盘、不把备好的盘送工作位），只允许还盘；
    //    右仓 2/3：排空期间照常工作（B 侧还要底盖上料、成品下料），到 Step20_ReturnTray 才冻结并退盘。

    public static partial class MainProcess
    {
        /// <summary>清料状态机当前步骤（ResetAutoStep 里复位为 StepWait）</summary>
        public static AutoClearStep g_AutoClearStep = AutoClearStep.StepWait;

        /// <summary>排空条件连续满足计时：避免在节拍转位/瞬时状态上误判"已排空"</summary>
        public static TimeDelay ClearDrainDoneTimer = new TimeDelay();
        /// <summary>排空等待超时计时：只写日志提醒，不报警、不强制中断（现场可人工判断）</summary>
        public static TimeDelay ClearDrainTimeoutTimer = new TimeDelay();
        private static bool _bClearDrainTimeoutLogged = false;

        /// <summary>
        /// 清料自动流程（由 AutoRunFuntion 末尾每拍调用一次）。
        /// 只在 AutoRun 且未暂停时运行；暂停时跟随整机暂停（各流程都判 MachinePauseFlag）。
        /// </summary>
        public static void Logic_AutoClearOut()
        {
            if (Logic.MachinePauseFlag) return;
            if (Logic.MachineRunStep != Logic.MachineStatus.AutoRun) return;
            if (!Logic.MachineStopFlag) return;

            switch (g_AutoClearStep)
            {
                #region 入口：收到清料信号
                case AutoClearStep.StepWait:
                    {
                        Logger.GetInstance().Info("[清料] 收到清料信号：左工位停止上料，等待 A/B 转盘排空（左取料/A1 在途的这一轮照常做完）");
                        Form_Main.Instance().AddOperateRecond("设备开始清料（结束生产）！");
                        ClearDrainDoneTimer.ReSet();
                        ClearDrainTimeoutTimer.ReSet();
                        _bClearDrainTimeoutLogged = false;
                        g_AutoClearStep = AutoClearStep.Step10_Drain;
                    }
                    break;
                #endregion

                #region Step10：等排空
                case AutoClearStep.Step10_Drain:
                    {
                        if (IsClearDrainFinished())
                        {
                            // 条件连续满足 1s 才算排空（节拍机在双盘全空 + 清料时会原地保持不再空转，见 Logic_AutoTakt StepWait）
                            if (ClearDrainDoneTimer.DelayS(1.0))
                            {
                                ClearDrainDoneTimer.ReSet();
                                Logger.GetInstance().Info("[清料] A/B 转盘已排空 → 冻结 4 个料仓，开始把上下料盘退还料仓");
                                g_AutoClearStep = AutoClearStep.Step20_ReturnTray;
                            }
                        }
                        else
                        {
                            ClearDrainDoneTimer.ReSet();

                            if (!_bClearDrainTimeoutLogged && ClearDrainTimeoutTimer.DelayS(180))
                            {
                                _bClearDrainTimeoutLogged = true;
                                Logger.GetInstance().Info($"[清料] 等待排空已超过 180s，当前状态：节拍步骤={g_AutoTaktStep}，A盘空={TableA.AllEmpty()}，B盘空={TableB.AllEmpty()}，" +
                                    $"工位全空闲={AllStationsIdle()}，左取料步骤={g_AutoTrayPickStep}，B侧料盘步骤={g_AutoBTrayStep}，B搬运夹爪有料={Memory.BUnloadGripHaveMat}");
                            }
                        }
                    }
                    break;
                #endregion

                #region Step20：退盘还料
                case AutoClearStep.Step20_ReturnTray:
                    {
                        NormalizeSiloPlateForReturn();

                        if (IsClearReturnTrayDone())
                        {
                            g_AutoClearStep = AutoClearStep.Step30_Finish;
                        }
                    }
                    break;
                #endregion

                #region Step30：结束生产 → 待复位
                case AutoClearStep.Step30_Finish:
                    {
                        Logger.GetInstance().Info("[清料] 清料完成：4 个料仓上下料盘已全部退还料仓，设备进入待复位状态");
                        Form_Main.Instance().AddOperateRecond("清料完成，设备进入待复位！");

                        // 清信号（与高等级报警转待复位保持同样的收尾方式）
                        Logic.StartOfSotfware = false;
                        Logic.PauseOfSotfware = false;
                        Logic.StopOfSotfware = false;
                        Logic.MachineStopFlag = false;
                        Logic.MachinePauseFlag = false;

                        // 步骤变量全部复位（含本状态机 g_AutoClearStep → StepWait）
                        ResetAutoStep();

                        Logic.MachineHomeDone = false;
                        Logic.MachineRunStep = Logic.MachineStatus.WaitHome;
                        Form_Main.Instance().EnableOpeButton(start: false, pause: false, stop: false, home: false);
                    }
                    break;
                #endregion
            }
        }

        /// <summary>
        /// 清料模式下该料仓是否已被冻结（不检层、不拉新盘、不把备好的盘送工作位，只允许还盘）。
        /// 左仓 0/1：清料一开始就冻结；右仓 2/3：到退盘阶段(Step20_ReturnTray)才冻结。
        /// 其它模块（SiloFeed / SiloWork）只调用这一个判断，不要在别处再写一套清料判断。
        /// </summary>
        public static bool IsSiloFrozenByClear(int SiloIndex)
        {
            if (!Logic.MachineStopFlag) return false;

            if (SiloIndex == 0 || SiloIndex == 1) return true;

            return g_AutoClearStep == AutoClearStep.Step20_ReturnTray || g_AutoClearStep == AutoClearStep.Step30_Finish;
        }

        /// <summary>左搬运吸嘴/夹爪上是否还有已取的料（外壳夹爪 / G2吸头 / 镜片吸头 任一个有料）</summary>
        public static bool IsA1NozzleHaveMat()
        {
            return Memory.AFeedTipPutReady || Memory.AShellGapHaveMat || Memory.AG2TipHaveMat || Memory.AG3TipHaveMat;
        }

        /// <summary>
        /// A1 是否正在"有一轮上料在途"：
        ///   Step1~Step40           ：本轮上料进行中 → 在途；
        ///   Step0                  ：本拍还没开工，但如果吸嘴/夹爪上已有料（清料前已取好的），也要把它放完才算清干净 → 算在途；
        ///   StepWait 或 Step0 无料 ：空闲 → 不在途（清料时左取料就冻结在这种状态）。
        /// 用途：ATrayPickMain 判"清料时还要不要继续给 A1 补料"。
        /// </summary>
        public static bool IsA1InLoadRound()
        {
            if (g_AutoA1LoadStep == AutoStationStep.StepWait) return false;
            if (g_AutoA1LoadStep == AutoStationStep.Step0) return IsA1NozzleHaveMat();
            return true;
        }

        /// <summary>
        /// 排空是否完成（A/B 双盘穴位全空 + 所有工位空闲 + 节拍机停等待不再转 + 左右搬运/下料流程都停稳）。
        /// 注意：不要把 BLoadCapTipHaveMat / BG3TipHaveMat / A 侧吸嘴余料 这类"吸嘴上可能残留的单件"判进去，
        ///       否则尾料永远为 true 会死等；真正影响退盘的是"夹爪上有成品没放掉"（BUnloadGripHaveMat）。
        /// </summary>
        private static bool IsClearDrainFinished()
        {
            // 1) 双转盘穴位全空 + 12 个工位 / 交接机 / 中转盘分配全部空闲
            if (!TableA.AllEmpty() || !TableB.AllEmpty()) return false;
            if (!AllStationsIdle()) return false;

            // 2) 节拍机停在等待态、双转盘停稳（双盘全空 + 清料时节拍机在 StepWait 原地保持，不再空转）
            if (g_AutoTaktStep != AutoTaktStep.StepWait) return false;
            if (!MainData.LeftTurntableR.m_bStop || !MainData.RightTurntableR.m_bStop) return false;

            // 3) 左取料已冻结在 Step0（A1 不上料后不再取新料）
            if (g_AutoTrayPickStep != AutoTrayPickMainStep.Step0 && g_AutoTrayPickStep != AutoTrayPickMainStep.None) return false;

            // 4) B 侧下料/成品放置空闲：右夹爪上不能还有成品，成品下料与成品/G3 放盘子流程都收尾
            if (Memory.BUnloadGripHaveMat) return false;
            if (g_AutoBTrayStep == AutoBTrayStep.Step10) return false;
            if (g_AutoBTrayUnloadStep != AutoTrayUnloadStep.StepDone && g_AutoBTrayUnloadStep != AutoTrayUnloadStep.None) return false;
            if (g_AutoProTrayPutStep != AutoProTrayPutStep.StepDone && g_AutoProTrayPutStep != AutoProTrayPutStep.None) return false;

            // 5) 左右搬运轴都停稳（底盖补料等单件取料可能还在做，等它停在稳定态）
            if (!AllCarryAxisStop() || !AllRightCarryStop()) return false;

            return true;
        }

        /// <summary>
        /// 退盘阶段每拍做"状态归一"（幂等，重复调用无副作用）：
        ///   ① 工作位上有盘（CruWorkingPlate!=0）：置"工作完成" → SiloWork 走 Step2→Step5/7 把盘退回等待位；
        ///   ② 平台上备好了但还没上工作位的盘（Up/DownPlateHaveMat 且 WorkDone=false，CruWorkingPlate==0、
        ///      SiloWork 处于空闲 Step0）：直接置"工作完成" → SiloFeed 走 Step40/50 直接还盘，不再上工作位。
        /// </summary>
        private static void NormalizeSiloPlateForReturn()
        {
            for (int i = 0; i < 4; i++)
            {
                if (Memory.CruWorkingPlate[i] != 0)
                {
                    if (!Memory.CruWorkingWrokDone[i])
                    {
                        Memory.CruWorkingWrokDone[i] = true;
                        Logger.GetInstance().Info($"[清料] 料仓[{i}] 工作位{(Memory.CruWorkingPlate[i] == 1 ? "上盘" : "下盘")}置“工作完成” → 退盘还料");
                    }
                }
                else if (g_AutoSiloWork[i] == AutoStep_SiloWork.Step0)
                {
                    // 只在上下料板流程空闲时处理平台上的盘，避免打扰正在上/下盘的轴动作
                    if (Memory.UpPlateHaveMat[i] && !Memory.UpPlateHaveWorkDone[i])
                    {
                        Memory.UpPlateHaveWorkDone[i] = true;
                        Logger.GetInstance().Info($"[清料] 料仓[{i}] 上盘未上工作位（停在平台等待位）→ 直接还料");
                    }
                    if (Memory.DownPlateHaveMat[i] && !Memory.DownPlateHaveWorkDone[i])
                    {
                        Memory.DownPlateHaveWorkDone[i] = true;
                        Logger.GetInstance().Info($"[清料] 料仓[{i}] 下盘未上工作位（停在平台等待位）→ 直接还料");
                    }
                }
            }
        }

        /// <summary>4 个料仓的上下料盘是否全部还完、相关轴/气缸都回到稳定空闲态</summary>
        private static bool IsClearReturnTrayDone()
        {
            for (int i = 0; i < 4; i++)
            {
                if (Memory.CruWorkingPlate[i] != 0) return false;
                if (Memory.UpPlateHaveMat[i] || Memory.UpPlateHaveWorkDone[i]) return false;
                if (Memory.DownPlateHaveMat[i] || Memory.DownPlateHaveWorkDone[i]) return false;

                if (g_AutoSiloWork[i] != AutoStep_SiloWork.Step0) return false;
                if (g_AutoSiloFeed[i] != AutoStep_SiloFeed.WaitTaskStep2 && g_AutoSiloFeed[i] != AutoStep_SiloFeed.Step0) return false;

                if (!MainData.SiloZArry[i].m_bNormalStop) return false;
                if (!MainData.FeedUpYArry[i].m_bNormalStop || !MainData.FeedDownYArry[i].m_bNormalStop) return false;
                if (!MainData.Input_载板顶升原位[i].Value) return false;
            }

            if (!AllCarryAxisStop() || !AllRightCarryStop()) return false;

            return true;
        }
    }

    /// <summary>清料（结束生产）状态机步骤</summary>
    public enum AutoClearStep
    {
        StepWait = -1,          // 空闲（未清料 / 已结束）
        Step10_Drain = 10,      // 左仓冻结、A1 停止新上料 → 等 A/B 双盘排空
        Step20_ReturnTray = 20, // 冻结 4 个料仓 → 4 仓上下料盘全部退还料仓
        Step30_Finish = 30,     // 收尾：清标志、复位步骤、进入待复位
    }
}
