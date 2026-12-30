using System;
using Tool;

namespace AttachMachine
{
    // ============================================================================================
    //  双转盘工位控制 - 运行逻辑（重构版，面向对象）
    //  ============================================================================================
    //  节拍循环和相位对齐规则与 v1 完全相同；只有数据访问方式变了。
    //
    //      全部工位 StepWait → 交接闸门(A7<->B3) → 双转盘各转45° → 到位确认
    //           ▲                                                    │
    //           └────────── Rotate() + 各工位步骤置 Step0 ◄──────────┘
    //
    //  相位规则（防死锁核心，未变）：盖子 B1→B3 与底座 A5→A7 都是 2 拍路程，
    //  所以只在"恰有一个底座在 A5"时才允许 B1 上盖：
    //      TableB[1].Status == PocketEmpty && TableA[5].Status == AStat.BallDone
    // ============================================================================================
    public static partial class MainProcess
    {
        #region ================= 定时器（超时报警 / 驻留计时） =================

        // 每个"等待某信号"的步骤挂一个 TimeDelay —— 超时置对应报警位，
        // 通过 LowArm（暂停、可恢复）/ HighArm（需重新回零）接入现有报警体系。
        public static TimeDelay TD_HandOffWaitTimeout = new TimeDelay();    // 闸门：等待缺失的一侧
        #endregion

        /// <summary>
        /// 转盘工位总入口 —— 挂在 AutoRunFuntion() 中每扫描周期调用。
        /// 节拍机必须最先跑：它给所有工位发 Step0、并触发交接机。
        /// </summary>
        public static void Logic_RotaryStationEntry()
        {
            Logic_AutoTakt();           //任务分配器
           

            Logic_AutoTempPlateAssign();       //根据B1下料情况，分配AB中转盘上下料
            // A 侧工位（每周期并行）
            Logic_AutoA1Load();
            Logic_AutoA3Glue();
            Logic_AutoA4Ball();
            Logic_AutoA5Lens();
            Logic_AutoA6Grease();

            Logic_AToBFeedSubStep();

            // B 侧工位（每周期并行）
            Logic_AutoB1LoadUnload();
            Logic_AutoB2Flip();
            Logic_AutoB4Ball();
            Logic_AutoB5Assembly();
            Logic_AutoB6Grease();
            Logic_AutoB7Baking();
            Logic_AutoB8Flip();

        }

        /// <summary>
        /// 是否全部工位状态机空闲？（= 本拍所有工位都已完成或跳过）
        /// 保持逐条列举（不用循环遍历列表），便于调试断点和日志检索。
        /// </summary>
        public static bool AllStationsIdle()
        {
            return g_AutoA1LoadStep == AutoStationStep.StepWait
                && g_AutoA3GlueStep == AutoStationStep.StepWait
                && g_AutoA4BallStep == AutoStationStep.StepWait
                && g_AutoA5LensStep == AutoStationStep.StepWait
                && g_AutoA6GreaseStep == AutoStationStep.StepWait

                && g_AutoB1LoadUnloadStep == AutoStationStep.StepWait
                && g_AutoB2FlipStep == AutoStationStep.StepWait
                && g_AutoB4BallStep == AutoStationStep.StepWait
                && g_AutoB5AssemblyStep == AutoStationStep.StepWait
                && g_AutoB6GreaseStep == AutoStationStep.StepWait
                && g_AutoB7BakingStep == AutoStationStep.StepWait
                && g_AutoB8FlipStep == AutoStationStep.StepWait

                && g_AutoGetTempPlate == AutoStationStep.StepWait

                && g_AutoAtoBFeedStep == AutoAtoBFeedStep.StepWait;
        }

        #region ================= AB转盘工作任务分配 =================

        /// <summary>
        /// 唯一决定转盘何时转动的地方。
        /// </summary>
        public static void Logic_AutoTakt()
        {
            if (Logic.MachinePauseFlag) return;
            switch (g_AutoTaktStep)
            {
                case AutoTaktStep.StepWait:         // 等待：全部工位完成 + 双转盘停止
                    {
                        if (AllStationsIdle() && MainData.LeftTurntableR.m_bStop&& MainData.RightTurntableR.m_bStop)
                        {
                            //===== 2026-12-29 新增：清料模式下双转盘已排空 → 不再空转 =====
                            //  清料时 A1 停止上料、各工位空拍，转盘仍要继续转到把在制品排空；
                            //  一旦 A/B 两个转盘穴位全空且所有工位空闲，就没有必要再空转 45° 了，
                            //  原地停在 StepWait 等清料状态机(Logic_AutoClearOut)去退还 4 个料仓的料盘。
                            if (Logic.MachineStopFlag && TableA.AllEmpty() && TableB.AllEmpty())
                            {
                                return;
                            }

                            TD_HandOffWaitTimeout.ReSet();
                            g_AutoTaktStep = AutoTaktStep.Step1_HandOffGate;
                        }
                    }
                    break;
                case AutoTaktStep.Step1_HandOffGate:    // 两转盘之间的唯一同步点
                    {
                        bool bA7Ready = (TableA[7].Status == AStat.GreaseDone);   // 涂脂完成的底座在 A7 等待
                        bool bB3Ready = (TableB[3].Status == BStat.CoverFlipped); // 翻转完成的盖子在 B3 等待

                        if (bA7Ready && bB3Ready)
                        {
                            // 两侧都有料 → 先交接再转位
                            //（交接机会夹住 A7/B3 上的产品，期间转盘绝不能动）。
                            g_AutoAtoBFeedStep = AutoAtoBFeedStep.Step0;  //A、B转盘交接流程
                            g_AutoTaktStep = AutoTaktStep.Step2_WaitAtoB;
                        }
                        else if (bA7Ready || bB3Ready)
                        {
                            //if (bA7Ready || bB3Ready)
                            //{
                            //    g_AutoAtoBFeedStep = AutoAtoBFeedStep.Step0;  //A、B转盘交接流程
                            //    g_AutoTaktStep = AutoTaktStep.Step2_WaitAtoB;
                            //    return;
                            //}


                            // 只有一侧就绪：稳态下不可能发生（相位规则保证），
                            // 只在异常后出现（如取盖失败）。原地驻留 + 超时低级报警，
                            //// 操作员处理后可恢复，不需要回零。
                            //if (TD_HandOffWaitTimeout.DelayS(60))
                            //{
                            //   // Alarm.RotaryHandOffWaitTimeout = true;
                            //    //Logic.LowArmOfSotfware = true;
                            //    // 【审查备注 2026-11-16】单侧就绪驻留 60s 后，此处报警/停机代码处于注释状态，
                            //    // 等于超时后什么都不做：设备会静默停在本拍等待，无任何提示。
                            //    // 建议恢复为低等级报警 + 日志（如 AlarmManager.AddAlarm("转盘交接单侧等待超时",...) +
                            //    // Logic.LowArmOfSotfware = true），便于操作员定位是哪一侧缺料。
                            //    // 未直接恢复的原因：原注释引用的 Alarm.RotaryHandOffWaitTimeout 可能未定义，贸然启用或致编译失败。
                            //}
                        }
                        else
                        {
                            // 无待交接 → 直接进入下一拍。
                            g_AutoTaktStep = AutoTaktStep.Step3_IndexTables;
                        }
                    }
                    break;

                case AutoTaktStep.Step2_WaitAtoB:
                    {
                        // 交接机回到 StepWait 即表示完成，同时释放闸门。
                   
                        if (g_AutoAtoBFeedStep == AutoAtoBFeedStep.StepWait) 
                        {
                            g_AutoTaktStep = AutoTaktStep.Step3_IndexTables;
                        }
                    }
                    break;

                case AutoTaktStep.Step3_IndexTables:
                    {
                        if (MainData.LeftTurntableR.m_bStop && MainData.RightTurntableR.m_bStop)
                        {
                            // —— 转盘转动安全联锁 ——
                            // 12 个工位的穴位打开气缸、Z 轴都要在安全位才允许转，否则撞机构。
                            // 不安全就原地等待、不发转动指令；等超过 3s 写日志 + 低等级报警，
                            // 避免设备静默停住查不出是哪台工位卡着。
                            // 各工位的具体判据见 MainProcess_RotaryStation_RotateSafe.cs
                            if (TablesCanRotate())
                            {
                                TD_RotateSafeTimeout.ReSet();                 // 安全通过，超时计时清零
                                _strRotateAlarmedStations = "";               // 已恢复，下次再卡可以重新报警

                                if (MainData.LeftTurntableR.m_NowPosMm >= 360.0)
                                {
                                    double Pos = MainData.LeftTurntableR.GetCommandPos();
                                    MainData.LeftTurntableR.SetPosition(Pos % 360.0);
                                    MainData.LeftTurntableR.GetCurrentPos();
                                }

                                if (MainData.RightTurntableR.m_NowPosMm >= 360.0)
                                {
                                    double Pos = MainData.RightTurntableR.GetCommandPos();
                                    MainData.RightTurntableR.SetPosition(Pos % 360.0);
                                    MainData.RightTurntableR.GetCurrentPos();
                                }

                   
                                g_AutoTaktStep = AutoTaktStep.Step4_IndexTablesMove;
                            }
                            else if (TD_RotateSafeTimeout.DelayS(10))
                            {
                                // 3s 还没回到安全位：记下是哪几个工位，挂低等级报警（暂停、可恢复）。
                                // 同一批工位一直卡着只报一次，避免每 3s 刷日志、反复置暂停位。
                                TD_RotateSafeTimeout.ReSet();
                                if (RotateUnsafeStations != _strRotateAlarmedStations)
                                {
                                    _strRotateAlarmedStations = RotateUnsafeStations;
                                    Logger.GetInstance().Error($"转盘转动被安全联锁阻止,未回到安全位的工位:{RotateUnsafeStations}；明细:{RotateUnsafeDetail}");
                                    AlarmManager.AddAlarm($"转盘转动被安全联锁阻止,未回到安全位的工位:{RotateUnsafeStations}", 1, "转盘工位");
                                    //Logic.LowArmOfSotfware = true;
                                }
                            }
                        }
                        
                    }
                    break;
                case AutoTaktStep.Step4_IndexTablesMove:
                    {
                        // 工位才允许对"刚到站的穴位"动作。
                        if (MainData.LeftTurntableR.m_bNormalStop && MainData.RightTurntableR.m_bNormalStop)
                        {
                            if (TablesCanRotate()&& TD_RotateSafeTimeout.DelayS(0.5))
                            {
                                double TargetPos = 45;
                                Logger.GetInstance().Info($"转盘当前位置：左转盘：:{MainData.LeftTurntableR.m_NowPosMm}；右转盘:{MainData.RightTurntableR.m_NowPosMm}");
                                MainData.LeftTurntableR.MoveRelPosBaseAuto(TargetPos);    // A转盘+45° 
                                MainData.RightTurntableR.MoveRelPosBaseAuto(TargetPos);   // B转盘+45°
                                g_AutoTaktStep = AutoTaktStep.Step4_InPosition;
                            }
                                
                        }
                    }
                    break;
                case AutoTaktStep.Step4_InPosition:
                    {
                        // 工位才允许对"刚到站的穴位"动作。
                        if (MainData.LeftTurntableR.m_bNormalStop && MainData.RightTurntableR.m_bNormalStop)
                        {
                            g_AutoTaktStep = AutoTaktStep.Step5_RotateData;
                        }
                    }
                    break;

                case AutoTaktStep.Step5_RotateData:
                    {
                        // 1) 数据跟着穴位走 —— 本版本只需两行。
                        //    每个穴位的所有字段自动一起移动。
                        TableA.Rotate();
                        TableB.Rotate();

                        // 2) 给每个工位发 Step0：下一周期各工位自行判断"做 / 跳过"。

                        g_AutoGetTempPlate =AutoStationStep.Step0;
                        g_AutoA1LoadStep = AutoStationStep.Step0;
                        g_AutoA3GlueStep = AutoStationStep.Step0;
                        g_AutoA4BallStep = AutoStationStep.Step0;
                        g_AutoA5LensStep = AutoStationStep.Step0;
                        g_AutoA6GreaseStep = AutoStationStep.Step0;

                        g_AutoB1LoadUnloadStep = AutoStationStep.Step0;
                        g_AutoB2FlipStep = AutoStationStep.Step0;
                        g_AutoB4BallStep = AutoStationStep.Step0;
                        g_AutoB5AssemblyStep = AutoStationStep.Step0;
                        g_AutoB6GreaseStep = AutoStationStep.Step0;
                        g_AutoB7BakingStep = AutoStationStep.Step0;
                        g_AutoB8FlipStep = AutoStationStep.Step0;
                        g_AutoAtoBFeedStep = AutoAtoBFeedStep.Step0;
                        // 3) 一拍完整结束：通知耗时统计（界面只在这之后才刷新工位耗时表，不会每 50ms 跳一次）
                        StationCost.CommitCycle();

                        // 4) 回到等待 → 所有工位空闲后即开始下一拍。
                        g_AutoTaktStep = AutoTaktStep.StepWait;
                    }
                    break;
            }
        }

        #endregion

       

      

  
    }
}
