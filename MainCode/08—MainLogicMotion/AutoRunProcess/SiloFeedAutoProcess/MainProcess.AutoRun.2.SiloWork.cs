using MotionCardDll.YK;
using MyControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    public static partial class MainProcess
    {
        //本文件只有一个自动流程（四个料仓各跑一份实例）：工作盘上下料流程 Logic_SiloWork(SiloIndex)
        //    分配上下盘 → 上盘/下盘运动到工作位交给 Tray 取料流程 → 取料完成 → 退回等待位 → 置还盘标志让供料流程收盘
        //===== 2026-12-07 整理：补充自动流程注释（仅加注释，未改动任何代码）=====

        /// <summary>位置比较容差(mm)：伺服停在等待位会有微小跟随误差，避免误判把流程卡死；要求严格比较时改成 0。</summary>
        public const double WaitPosTolMm = 0.1;

        public static TimeDelay SiloWorkTime1 { get; set; } = new TimeDelay();
        public static TimeDelay SiloWorkTime2 { get; set; } = new TimeDelay();
        public static TimeDelay SiloWorkTime3 { get; set; } = new TimeDelay();
        public static TimeDelay SiloWorkTime4 { get; set; } = new TimeDelay();
        public static TimeDelay[] SiloWorkTimeArry = new TimeDelay[] { SiloWorkTime1, SiloWorkTime2, SiloWorkTime3, SiloWorkTime4 };

        public static int[] g_TrayWorkPocket = new int[4];                             //子流程当前取料穴位号
        public static int[] g_TrayWorkScanRetry = new int[4];                          //子流程扫码重试计数
  
        /// <summary>
        /// 料仓工作盘上下料流程（四个料仓各一份，靠 SiloIndex 区分）
        /// 作用：把料仓里备好的"上盘/下盘"送到工作位，交给 Tray 取料流程干活；干完再退回等待位，让供料流程收盘还盘。
        /// 上盘（上板）与下盘（下板）共用一台载板顶升气缸，所以动作前都要做安全互锁判断（见文件末尾三个 DownCan* / UpCan*）。
        /// </summary>
        /// <param name="SiloIndex">料仓号 0~3（0/1=左料仓 外壳/镜头，2/3=右料仓 成品/底盖）</param>
        /// <param name="TrayPara">该料仓的料盘参数（等待位 Y / 工作位 Y / 料层间距等）</param>
        public static void Logic_SiloWork(int SiloIndex, ref SiloFeed TrayPara)
        {
            if (Logic.MachinePauseFlag) return;
            switch (g_AutoSiloWork[SiloIndex])
            {
                #region 空闲：分配控制工作盘
                case AutoStep_SiloWork.Step0:
                    {
                        if (Memory.CruWorkingPlate[SiloIndex] == 0 && !Memory.CruWorkingWrokDone[SiloIndex])
                        {
                            //===== 2026-12-29 新增：清料冻结仓不再把"备好的盘"送工作位 =====
                            //  平台上的盘由清料状态机置"工作完成"后直接走还盘(SiloFeed Step40/50)，
                            //  这里不再分配到 Step1 → Step10/20 上工作位。
                            if (IsSiloFrozenByClear(SiloIndex))
                            {
                                break;
                            }

                            //======================分配上下盘  上料盘==============================================
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step1;
                        }
                        else if (Memory.CruWorkingPlate[SiloIndex] != 0 && Memory.CruWorkingWrokDone[SiloIndex])
                        {
                            //======================分配上下盘  下料盘============================================
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step2;
                        }
                   
                    }
                    break;
                #endregion
                case AutoStep_SiloWork.Step1:    
                    {
                        //===== 2026-12-29 新增：清料冻结仓撤销本次分配，回 Step0 待命（不再上工作位）=====
                        if (IsSiloFrozenByClear(SiloIndex))
                        {
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step0;
                            break;
                        }

                        //1、上盘备好且未完成 → 上盘工作
                        if (Memory.UpPlateHaveMat[SiloIndex] && !Memory.UpPlateHaveWorkDone[SiloIndex])
                        {
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step10;
                        }
                        //2、下盘备好且未完成 → 下盘工作
                        else if (Memory.DownPlateHaveMat[SiloIndex] && !Memory.DownPlateHaveWorkDone[SiloIndex])
                        {
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step20;
                        }
                    }
                    break;
                case AutoStep_SiloWork.Step2:
                    {
                        //1、上盘工作  → 上盘完成  下料
                        if (Memory.CruWorkingPlate[SiloIndex] == 1 && Memory.CruWorkingWrokDone[SiloIndex])
                        {
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step5;
                        }
                        //2、下盘工作  → 下盘完成  下料
                        else if (Memory.CruWorkingPlate[SiloIndex]==2 && Memory.CruWorkingWrokDone[SiloIndex])
                        {
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step7;
                        }
                    }
                    break;
                #region   上板Tray盘下料
                case AutoStep_SiloWork.Step5:
                    {
                        if (MainData.FeedUpYArry[SiloIndex].m_bNormalStop &&DownCanMove(SiloIndex))
                        {
                            MainData.FeedUpYArry[SiloIndex].MoveAbsPosBaseAuto(TrayPara.MovePar.TrayPickWaitUpY);
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step6;
                        }
                    }
                    break;
                case AutoStep_SiloWork.Step6:
                    {
                        if (MainData.FeedUpYArry[SiloIndex].m_bNormalStop)
                        {
                            Memory.UpPlateHaveMat[SiloIndex] = true;        //调用还料
                            Memory.UpPlateHaveWorkDone[SiloIndex] = true;

                            Memory.CruWorkingPlate[SiloIndex] = 0;          //复位
                            Memory.CruWorkingWrokDone[SiloIndex] = false;

                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step0;
                        }
                    }
                    break;
                #endregion

                #region 下盘Tray盘下料
                case AutoStep_SiloWork.Step7:
                    {
                        if (true)//判断位置
                        {
                            Logic.SetOutPutOn(MainData.Output_载板顶升原位阀[SiloIndex]);
                            Logic.SetOutPutOff(MainData.Output_载板顶升动点阀[SiloIndex]);
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step8;
                        }
                    }
                    break;
                case AutoStep_SiloWork.Step8:
                    {
                        if (MainData.Input_载板顶升原位[SiloIndex].Value && SiloWorkTimeArry[SiloIndex].DelayS(0.5))
                        {

                            Memory.DownPlateHaveMat[SiloIndex] = true;        //调用还料
                            Memory.DownPlateHaveWorkDone[SiloIndex] = true;

                            Memory.CruWorkingPlate[SiloIndex] = 0;            //复位
                            Memory.CruWorkingWrokDone[SiloIndex] = false;

                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step0;
                        }
                    }
                    break;
                #endregion

                #region 上板Tray上料
                case AutoStep_SiloWork.Step10:      //上盘移动到工作位置Y
                    {
                        if (MainData.FeedUpYArry[SiloIndex].m_bNormalStop&& MainData.Input_载板顶升原位[SiloIndex].Value&& UpCanMoveToWorkPos(SiloIndex) && SiloWorkTimeArry[SiloIndex].DelayS(0.5))
                        {
                            MainData.FeedUpYArry[SiloIndex].MoveAbsPosBaseAuto(TrayPara.MovePar.TrayPickWorkUpY);
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step11;
                        }
                    }
                    break;
                case AutoStep_SiloWork.Step11:       //到位后启动取料子流程
                    {
                        if (MainData.FeedUpYArry[SiloIndex].m_bNormalStop)
                        {
                            g_TrayWorkPocket[SiloIndex] = 0;
                            g_TrayWorkScanRetry[SiloIndex] = 0;
                               
                            Memory.CruWorkingPlate[SiloIndex] = 1;            //输出可以工作信号
                            Memory.CruWorkingWrokDone[SiloIndex] = false;

                            MotPara.TrayForSiloArry[SiloIndex].InitialTrayData();  //初始话Tray盘
                            //===== 2026-12-29 修改：清料(结束生产)期间这盘是刚上工作位就要被退盘还料的，不算"生产已使用盘数"（旧行保留在下面注释里）=====
                            if (!Logic.MachineStopFlag)
                            {
                                MainData.ProductOpe.CountTrayUsed(SiloIndex);          //===== 2026-12-29 新增：该料仓一盘料上到工作位开始使用 → 对应使用盘数+1 =====
                            }
                            //【修改前原文】MainData.ProductOpe.CountTrayUsed(SiloIndex);        //该料仓一盘料上到工作位开始使用 → 对应使用盘数+1
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step0;
                            
                        }
                    }
                    break;
                #endregion

                #region 下板Tray上料 
                case AutoStep_SiloWork.Step20:
                    {
                        if (MainData.FeedDownYArry[SiloIndex].m_bNormalStop&& DownCanUpToWorkPos(SiloIndex)&& DownCanMove(SiloIndex) && MainData.Input_载板顶升原位[SiloIndex].Value) 
                        {
                            MainData.FeedDownYArry[SiloIndex].MoveAbsPosBaseAuto(TrayPara.MovePar.TrayPickWorkDownY);
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step21;
                        }
                    }
                    break;
                case AutoStep_SiloWork.Step21:      //顶升气缸升到工作位（动点）
                    {
                        if (MainData.FeedDownYArry[SiloIndex].m_bNormalStop && DownCanUpToWorkPos(SiloIndex)&&MainData.Input_载板顶升原位[SiloIndex].Value && SiloWorkTimeArry[SiloIndex].DelayS(0.5)) 
                        {
                            Logic.SetOutPutOff(MainData.Output_载板顶升原位阀[SiloIndex]);
                            Logic.SetOutPutOn(MainData.Output_载板顶升动点阀[SiloIndex]);
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step22;
                        }
                    }
                    break;
                case AutoStep_SiloWork.Step22:      //等待气缸动点到位
                    {
                        if (MainData.Input_载板顶升动点[SiloIndex].Value && SiloWorkTimeArry[SiloIndex].DelayS(0.5))
                        {
                            g_TrayWorkPocket[SiloIndex] = 0;
                            g_TrayWorkScanRetry[SiloIndex] = 0;

                            Memory.CruWorkingPlate[SiloIndex] = 2;            //输出可以工作信号
                            Memory.CruWorkingWrokDone[SiloIndex] = false;

                            MotPara.TrayForSiloArry[SiloIndex].InitialTrayData();
                            //===== 2026-12-29 修改：清料(结束生产)期间这盘是刚上工作位就要被退盘还料的，不算"生产已使用盘数"（旧行保留在下面注释里）=====
                            if (!Logic.MachineStopFlag)
                            {
                                MainData.ProductOpe.CountTrayUsed(SiloIndex);          //===== 2026-12-29 新增：该料仓一盘料上到工作位开始使用 → 对应使用盘数+1 =====
                            }
                            //【修改前原文】MainData.ProductOpe.CountTrayUsed(SiloIndex);        //该料仓一盘料上到工作位开始使用 → 对应使用盘数+1
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step0;
                        }
                    }
                    break;
                #endregion
                
            }
        }




        //====================================================================================
        // 上下板工位安全判断（料仓供料：上盘=上板，下盘=下板，两者共用同一个"载板顶升气缸"）
        //   气缸原位(下方) = MainData.Input_载板顶升原位[SiloIndex].Value
        //   气缸动点(提起) = MainData.Input_载板顶升动点[SiloIndex].Value
        //   上盘 Y 轴      = MainData.FeedUpYArry[SiloIndex]    （等待位=0 → 工作位≈300，Y 越大越深入工作区）
        //====================================================================================

       

        /// <summary>料仓索引是否合法（四个料仓 0~3）</summary>
        private static bool IsSiloIndexValid(int SiloIndex)
        {
            return SiloIndex >= 0 && SiloIndex < SiloWorkTimeArry.Length;
        }

        /// <summary>下板顶升气缸是否在原位(下方)：原位信号为 1 才认为真的落到底。</summary>
        private static bool IsLiftCylinderHome(int SiloIndex)
        {
            if (!IsSiloIndexValid(SiloIndex)) return false;
            //如需"原位/动点双信号互斥"更保险，再追加：&& !MainData.Input_载板顶升动点[SiloIndex].Value
            return MainData.Input_载板顶升原位[SiloIndex].Value;
        }

        /// <summary>
        /// 【判断1】上盘运动到工作位置：下板的气缸必须在原点(下方)。
        /// 气缸还没落回就去动上盘 Y，会撞下板 / 撞顶升机构。
        /// </summary>
        public static bool UpCanMoveToWorkPos(int SiloIndex)
        {
            try
            {
                return IsLiftCylinderHome(SiloIndex);
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        /// <summary>
        /// 【判断2】下盘气缸提起工作：上盘的目标位置和当前位置都必须 &lt;= 工作等待位置。
        ///   目标位置 —— 防"上盘已经下发去工作位的指令、但轴还没动"（只看当前位置会误判为安全）；
        ///   当前位置 —— 防"上盘还压在工作位上"。
        /// 本机 Y 轴：等待位=0、工作位≈300，Y 越大越深入工作区，所以"&lt;= 等待位"就是安全侧。
        /// </summary>
        public static bool DownCanUpToWorkPos(int SiloIndex)
        {
            try
            {
                if (!IsSiloIndexValid(SiloIndex)) return false;

                double waitUpY = MotPara.SiloParaArry[SiloIndex].MovePar.TrayPickWaitUpY;
                double limitY = waitUpY + WaitPosTolMm;

                YKAxis upY = MainData.FeedUpYArry[SiloIndex];
                if (upY == null) return false;

                //1、上盘目标位置
                if (upY.GetTargetPos() > limitY) return false;

                //2、上盘当前位置
                double curY = upY.GetCurrentPos();
                if (curY < -900) return false;                  //读位置异常返回 -999，按"不安全"处理
                if (curY > limitY) return false;

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        /// <summary>
        /// 【判断3】下盘移动(去工作位)：下板的气缸必须在原点(下方)。
        /// 气缸没落回就带着顶升件横移 → 与工位 / 上盘机构干涉。
        /// </summary>
        public static bool DownCanMove(int SiloIndex)
        {
            try
            {
                return IsLiftCylinderHome(SiloIndex);
            }
            catch (Exception ex)
            {
                return false;
            }

        }


    }
}
