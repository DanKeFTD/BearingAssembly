using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using APS168_W32;
using System.Windows.Forms;
using HalconDotNet;
using System.Diagnostics;
using Tool;
using csLTDMC;
using MotionCardDll.YK;
using System.Drawing;

namespace AttachMachine
{
    public static partial class MainProcess
    {

        public static TimeDelay HomeTimeDelay = new TimeDelay();
        public static TimeDelay PressInitialNoMatTimeDelay = new TimeDelay();

        
        public static void HomeFunction()
        {
            //回零流程
            Logic_HomeAttach();
            //全部回零完成
            if (g_HomeAttachStep == HomeAttachStep.Done)
            {
                MainProcess.StationInitialError = false;

                Memory.HomeResetLogicalMemory();     //逻辑变量复位

                MotPara.HomResetSiloWorkStaute();    //料仓状态复位

                MotPara.HomResetTrayWorkStaute();    //Tray盘状态复位

                MainData.EnableSoftLimit();  //软限位复位
                
                Logic.MachineHomeDone = true;//置位“HomeDone”
               
                Logic.MachineRunStep = Logic.MachineStatus.Standby; //设备状态转化
                C_MessageBoxTimeOut.Show("设备复位完成", "提示", 800);
                Logger.GetInstance().Info("设备复位完成");
                Form_Main.Instance().EnableOpeButton(start: true, pause: true, stop: true, home: true);

            }
        }
        /// <summary>
        /// 整机回零总流程（每扫描周期调用一次）。
        /// 顺序（安全互锁）：
        ///   Step0 : 复位所有步骤变量
        ///   Step1 : ① 各工位机构回零（并行，Z 先抬 → 其它轴 → 气缸/真空）
        ///   Step2 : ② 双转盘上所有穴位（松夹/顶升/翻转/擦脂/旋转）气缸回到原点＝松开，确认到位
        ///   Step3 : ③ 穴位全部松开后才允许双转盘 R 轴回零
        ///   Step4 : ④ 料仓载板顶升先降下去（下层拉盘被顶起时 Y 轴不能动）
        ///   Step5 : ⑤ 料仓上下层拉盘 Y 轴回原（无需回零 → 走 0 位）
        ///   Step6 : ⑥ 料仓 Z 轴最后走 0 位 → Done
        ///
        /// 【审查备注 2026-11-16 — 共性风险，未擅自改动】
        /// 本流程 Step1~Step6 及各工位 HomeXxx() 的等待步，普遍缺少"等待超时"保护：
        /// 若某轴报警/断使能、气缸感应器断线、气管脱落，对应到位标志将永远不成立，
        /// 回零会静默卡死且无任何报警（仅 HomeAtoB 的 Step0 有 3s 兜底）。
        /// 建议：为每个等待步配置【独立】TimeDelay 超时（切勿共用 HomeTimeDelay，
        /// 该实例已被 Step0 与 AtoB 复用，共用一个会互相清计时导致失效），超时后置低等级报警并中止回零。
        /// 另外 CheckHomeDone()/m_bStop 不含报警判断，轴回零中途报警可能误判完成，
        /// 关键处建议改用 m_bNormalStop 或叠加 !GetAlarmRise()。
        /// </summary>
        public static void Logic_HomeAttach()
        {

            switch (g_HomeAttachStep)
            {
                case HomeAttachStep.Step0:      // 回零初始化：各工位步骤 + AtoB 节拍流程全部复位
                    {
                        HomeStationStepReset();
                        HomeTimeDelay.ReSet();
                        g_HomeAttachStep = HomeAttachStep.Step1;
                    }
                    break;

                case HomeAttachStep.Step1:      // ① 各工位机构回零（并行执行，全部 HomeDone 才往下走）
                    {
                        if (HomeAllStationRun()&& TableACanRotate()&& TableBCanRotate())
                        {
                            g_HomeAttachStep = HomeAttachStep.Step2;
                        }
                    }
                    break;

                case HomeAttachStep.Step2:      // ② 等全部穴位气缸回到原点（松开）
                    {
                        if (MainData.LeftTurntableR.m_bStop&& MainData.RightTurntableR.m_bStop)
                    {
                            //③ 双转盘回零（DD 轴，真正需要回零的轴）
                            MainData.LeftTurntableR.HomeMove();
                            MainData.RightTurntableR.HomeMove();
                            g_HomeAttachStep = HomeAttachStep.Step3;
                        }
                    }
                    break;

                case HomeAttachStep.Step3:      // ③ 等双转盘回零完成
                    {
                        if (MainData.LeftTurntableR.CheckHomeDone() && MainData.RightTurntableR.CheckHomeDone())
                        {
                            MainData.LeftTurntableR.SetPosition(0);
                            MainData.RightTurntableR.SetPosition(0);
                            //④ 料仓：载板顶升先降到底（下层拉盘顶起时拉盘 Y 轴一动就撞）
                            MoveCylsToOrigin(SiloPlateCyls);
                            g_HomeAttachStep = HomeAttachStep.Step4;
                        }
                    }
                    break;

                case HomeAttachStep.Step4:      // ④ 等载板顶升全部降到底
                    {
                        if (AllCylsAtOrigin(SiloPlateCyls))
                        {
                            //⑤ 料仓上下层拉盘 Y 轴回原：这四个料仓的 Y 轴不需要回零，直接走 0 位
                            for (int i = 0; i < MainData.FeedUpYArry.Length; i++)
                            {
                                if (MainData.FeedUpYArry[i].m_bStop && MainData.FeedDownYArry[i].m_bStop)
                                {
                                    MainData.FeedUpYArry[i].MoveAbsPosBaseManual(0);
                                    MainData.FeedDownYArry[i].MoveAbsPosBaseManual(0);
                                }
                            }
                            g_HomeAttachStep = HomeAttachStep.Step5;
                        }
                    }
                    break;

                case HomeAttachStep.Step5:      // ⑤ 等上下层拉盘 Y 轴到位 → 最后一个动料仓 Z
                    {
                        bool bYInPos = true;
                        for (int i = 0; i < MainData.FeedUpYArry.Length; i++)
                        {
                            if (!MainData.FeedUpYArry[i].m_bNormalStop || !MainData.FeedDownYArry[i].m_bNormalStop)
                            {
                                bYInPos = false;
                                break;
                            }
                        }
                        if (bYInPos)
                        {
                            //⑥ 料仓 Z 轴最后回原（不需要回零 → 走 0 位）
                            for (int i = 0; i < MainData.SiloZArry.Length; i++)
                            {
                                if (MainData.SiloZArry[i].m_bStop)
                                {
                                    MainData.SiloZArry[i].MoveAbsPosBaseManual(0);
                                }
                                
                            }
                            g_HomeAttachStep = HomeAttachStep.Step6;
                        }
                    }
                    break;

                case HomeAttachStep.Step6:      // ⑥ 等料仓 Z 轴到位 → 整机回零完成
                    {
                        bool bZInPos = true;
                        for (int i = 0; i < MainData.SiloZArry.Length; i++)
                        {
                            if (!MainData.SiloZArry[i].m_bNormalStop)
                            {
                                bZInPos = false;
                                break;
                            }
                        }
                        if (bZInPos)
                        {
                            g_HomeAttachStep = HomeAttachStep.Done;
                        }
                    }
                    break;
            }

        }

        #region 整机回零用到的气缸分组
        /// <summary>
        /// A/B 双转盘上各工位的穴位气缸（含 A7→B3 交接）。
        /// 回原点即：松夹→松开、顶升/上下→下降、擦脂/进退→缩回、旋转→正转。
        /// 这些气缸不在原点时转盘不能转，所以转盘回零前排在这一步统一确认。
        /// </summary>
        private static readonly DoubleOutPutCylOpe[] TurntablePocketCyls = new DoubleOutPutCylOpe[]
        {
            //A 转盘工位
            MainData.DCyl_左上料松夹,                                       //A1 上料穴位松夹
            MainData.DCyl_左下层擦脂,                                       //A3 下层擦脂
            MainData.DCyl_左供珠上下,                                       //A4 供珠上下
            MainData.DCyl_左组装松夹, MainData.DCyl_左组装旋转,             //A5 组装穴位松夹/旋转
            MainData.DCyl_左上层擦脂,                                       //A6 上层擦脂

            //B 转盘工位
            MainData.DCyl_右上下料松夹,                                     //B1 上下料穴位松夹
            MainData.DCyl_右后盖翻转松夹, MainData.DCyl_右后盖翻转进退,     //B2 后盖翻转
            MainData.DCyl_右后盖翻转上下, MainData.DCyl_右后盖翻转旋转,
            MainData.DCyl_右接左松夹,                                       //B3 接 A7 底座穴位松夹
            MainData.DCyl_右供珠上下,                                       //B4 供珠上下
            MainData.DCyl_右组装顶升, MainData.DCyl_右组装松夹,             //B5 底盖组装
            MainData.DCyl_右组装后盖松夹,
            MainData.DCyl_右擦胶,                                           //B6 点胶擦胶
            MainData.DCyl_右固化顶升, MainData.DCyl_右固化松夹,             //B7 固化
            MainData.DCyl_右固化检验进退,
            MainData.DCyl_右半成品翻转松夹,                                 //B8 成品翻转松夹

            //A7→B3 交接搬运机构
            MainData.DCyl_左搬右上下, MainData.DCyl_左搬右松夹,
        };

        /// <summary>
        /// 上料 / 下料侧的搬运气缸（G1 前/后、NG 抛料）：回原点＝缩回。
        /// 不在原点时拉盘 Y 轴进出会撞，所以在转盘回零前一起复位。
        /// </summary>
        private static readonly DoubleOutPutCylOpe[] UpLoadCarryCyls = new DoubleOutPutCylOpe[]
        {
            MainData.DCyl_G1前搬运, MainData.DCyl_G1后搬运, MainData.DCyl_NG搬运,
        };

        /// <summary>
        /// 四个料仓的载板顶升气缸：回原点＝下降。
        /// 下层拉盘是顶起状态，拉盘 Y 轴动作前必须先降到底。
        /// </summary>
        private static readonly DoubleOutPutCylOpe[] SiloPlateCyls = new DoubleOutPutCylOpe[]
        {
            MainData.DCyl_左外壳载板上下, MainData.DCyl_左镜头载板上下,
            MainData.DCyl_右半成品载板上下, MainData.DCyl_右后盖载板上下,
        };

        /// <summary>把一组气缸全部打到原点（松夹→松开、顶升→下降、搬运→缩回）</summary>
        private static void MoveCylsToOrigin(DoubleOutPutCylOpe[] cyls)
        {
            for (int i = 0; i < cyls.Length; i++)
            {
                cyls[i].CylMoveToM(false);
            }
        }

        /// <summary>
        /// 判断一组气缸是否全部回到原点。只认原点感应（InputO），
        /// 不叠加动点判断：动点感应受机械调整影响容易抖动，会造成回零死等。
        /// </summary>
        private static bool AllCylsAtOrigin(DoubleOutPutCylOpe[] cyls)
        {
            for (int i = 0; i < cyls.Length; i++)
            {
                if (cyls[i].InputO == null || !cyls[i].InputO.Value)
                {
                    return false;
                }
            }
            return true;
        }
        #endregion

        #region A/B 各工位回零：复位 + 并行执行
        /// <summary>
        /// 各工位回零步骤复位。开始一次新的回零前调用一次（只调用一次，不要放在循环里）。
        /// </summary>
        public static void HomeStationStepReset()
        {
            //A 侧工位
            g_A1Home = StationHomeStep.Step0;
            g_A3Home = StationHomeStep.Step0;
            g_A4Home = StationHomeStep.Step0;
            g_A5Home = StationHomeStep.Step0;
            g_A6Home = StationHomeStep.Step0;

            //B 侧工位
            g_B1Home = StationHomeStep.Step0;
            g_B2Home = StationHomeStep.Step0;
            g_B4Home = StationHomeStep.Step0;
            g_B5Home = StationHomeStep.Step0;
            g_B6Home = StationHomeStep.Step0;
            g_B7Home = StationHomeStep.Step0;
            g_B8Home = StationHomeStep.Step0;

            //A7→B3 交接搬运机构
            g_AtoBHome = StationHomeStep.Step0;

            g_AutoAtoBFeedStep = AutoAtoBFeedStep.StepWait;
            AToBMoveTime.ReSet();

            //AtoBFeedStepReset();        //节拍流程回空闲态
        }

        /// <summary>
        /// A/B 各工位回零并行执行：每个扫描周期调用一次，全部工位完成返回 true。
        /// 各工位内部顺序统一为：Z 先抬起 → 其它轴（需要回原的回原 / 不需要回原的走 0）
        ///   → 气缸回原点 + 真空 IO 全关 → HomeDone。
        /// 注意：B3（A7/B3 交接工位）由 AtoB 搬运机构负责，其回零见 HomeAtoB()。
        /// </summary>
        public static bool HomeAllStationRun()
        {
            HomeA1();
            HomeA3();
            HomeA4();
            HomeA5();
            HomeA6();

            HomeB1();
            HomeB2();


            HomeB4();
            HomeB5();
            HomeB6();
            HomeB7();
            HomeB8();

            HomeAtoB();

            return g_A1Home == StationHomeStep.HomeDone
                && g_A3Home == StationHomeStep.HomeDone
                && g_A4Home == StationHomeStep.HomeDone
                && g_A5Home == StationHomeStep.HomeDone
                && g_A6Home == StationHomeStep.HomeDone
                && g_B1Home == StationHomeStep.HomeDone
                && g_B2Home == StationHomeStep.HomeDone
                && g_B4Home == StationHomeStep.HomeDone
                && g_B5Home == StationHomeStep.HomeDone
                && g_B6Home == StationHomeStep.HomeDone
                && g_B7Home == StationHomeStep.HomeDone
                && g_B8Home == StationHomeStep.HomeDone
                && g_AtoBHome == StationHomeStep.HomeDone;
        }
        #endregion











    }
}
