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
        public static TimeDelay SiloWorkTime1 { get; set; } = new TimeDelay();
        public static TimeDelay SiloWorkTime2 { get; set; } = new TimeDelay();
        public static TimeDelay SiloWorkTime3 { get; set; } = new TimeDelay();
        public static TimeDelay SiloWorkTime4 { get; set; } = new TimeDelay();
        public static TimeDelay[] SiloWorkTimeArry = new TimeDelay[] { SiloWorkTime1, SiloWorkTime2, SiloWorkTime3, SiloWorkTime4 };



        public static int[] g_TrayWorkPocket = new int[4];                             //子流程当前取料穴位号
        public static int[] g_TrayWorkScanRetry = new int[4];                          //子流程扫码重试计数
  

        //--------------- 占位参数（审核后接入盘参数 / 示教位，消灭占位值） ---------------
        /// <summary>TODO(审核点1)：载板穴位总数 —— 应从盘参数(TraySetPara 行×列)获取。</summary>
        public const int TrayPocketCount = 4;
        /// <summary>TODO(审核点2)：扫码重试上限。</summary>
        public const int ScanRetryLimit = 3;


 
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
                        //1、上盘备好且未完成 → 上盘工作
                        if (Memory.UpPlateHaveMat[SiloIndex] && !Memory.UpPlateHaveWorkDone[SiloIndex])
                        {
                            g_TrayWork[SiloIndex] = AutoStep_TrayWork.None;
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step10;
                        }
                        //2、下盘备好且未完成 → 下盘工作
                        else if (Memory.DownPlateHaveMat[SiloIndex] && !Memory.DownPlateHaveWorkDone[SiloIndex])
                        {
                            g_TrayWork[SiloIndex] = AutoStep_TrayWork.None;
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
                        if (MainData.FeedUpYArry[SiloIndex].m_bNormalStop)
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
                        if (true)
                        {
                            Logic.SetOutPutOn(MainData.Output_载板顶升原位阀[SiloIndex]);
                            Logic.SetOutPutOff(MainData.Output_载板顶升动点阀[SiloIndex]);
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step6;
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
                        if (MainData.FeedUpYArry[SiloIndex].m_bNormalStop&& MainData.Input_载板顶升原位[SiloIndex].Value&& SiloWorkTimeArry[SiloIndex].DelayS(0.5))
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
                          
                            g_TrayWork[SiloIndex] = AutoStep_TrayWork.Step0;
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step0;
                            
                        }
                    }
                    break;
                #endregion

                #region 下板Tray上料
                case AutoStep_SiloWork.Step20:
                    {
                        if (MainData.FeedDownYArry[SiloIndex].m_bNormalStop && MainData.Input_载板顶升原位[SiloIndex].Value) //判断MainData.FeedUpYArry[SiloIndex]在安全位置
                        {
                            MainData.FeedDownYArry[SiloIndex].MoveAbsPosBaseAuto(TrayPara.MovePar.TrayPickWorkDownY);
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step21;
                        }
                    }
                    break;
                case AutoStep_SiloWork.Step21:      //顶升气缸升到工作位（动点）
                    {
                        if (MainData.FeedDownYArry[SiloIndex].m_bNormalStop && MainData.Input_载板顶升原位[SiloIndex].Value && SiloWorkTimeArry[SiloIndex].DelayS(0.5)) 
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
                            g_TrayWork[SiloIndex] = AutoStep_TrayWork.Step0;
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step0;
                        }
                    }
                    break;
                #endregion
                



            }
        }


        #region ================= 4、Tray盘取料主流程（外壳 + 镜头 G2/G3） =================

        //-------------------------------------------------------------------------------------
        // 本机机构（与 A1 上料工位 Logic_AutoA1Load 的放料头一一对应）：
        //   外壳：LeftCarryZ2 + LeftCarryGripper(电动夹爪) + LeftCarryGripperR
        //   G2  ：LeftCarryZ3 + LeftCarryR3 + 吸/破真空(Output_左搬运R3吸真空 / 破真空)
        //   G3  ：LeftCarryZ4 + LeftCarryR4 + 吸/破真空(Output_左搬运R4吸真空 / 破真空)
        //   搬运：LeftCarryX / LeftCarryY      扫码：LeftScanX / LeftScanY + MainData.FeedScanner
        //   上相机：ATrayUpCam（装在左搬运上，眼在手上）；下相机：ATrayDonwnCam
        //   两盘：0 号仓 = 外壳盘 MotPara.AShellTray；1 号仓 = 镜头盘 MotPara.ALensTray（G2/G3 各一个基准点）
        //   上相机/下相机 ToolList[0]=外壳 ToolList[1]=G2 ToolList[2]=G3（与 TrayMat 下标一致）
        //-------------------------------------------------------------------------------------

        public const int ShellSiloIndex = 0;        // 0 号仓 = 外壳仓
        public const int LensSiloIndex = 1;         // 1 号仓 = 镜头仓


        public static int ShellIndex = 0;
        public static int LensIndex = 0;

        /// <summary>三类料（下标 = 上/下相机 ToolList 的下标）</summary>
        public enum TrayMat
        {
            Shell = 0,      // 外壳（夹爪）
            G2 = 1,         // G2 镜头（Z3 吸头）
            G3 = 2,         // G3 镜头（Z4 吸头）
        }

        /// <summary>取料主流程步骤</summary>
        public enum AutoTrayPickMainStep
        {
            StepIdle = 0,       // 空闲：等两盘就绪、上一拍放完料
            StepMatReset,       // 三头复位（抬起 / 张爪 / 关真空）+ 清本拍数据
            StepPhoto,          // 拍照定位：外壳 → G2 → G3（子流程 LensTrayPhoto）
            StepLensJudge,      // G2/G3 绑定判定：两个都拍照 OK 才允许取料
            StepPick,           // 取料：外壳(夹爪) → G2(吸头) → G3(吸头)
            StepLiftForScan,    // 提到扫码高度、走到扫码待机位
            StepScan,           // 逐个扫码
            StepDownPhoto,      // 依次到下方相机拍照
            StepDone,           // 本拍完成：把料交给 A1 上料工位
            StepTrayEnd,        // 本盘本拍异常结束：报警 + 置完成让供料流程还盘

            Step0 = 0,         
            Step1,             
            Step2,              
            Step3,              
            Step5,
            Step6,
            Step7,
            Step8,
            Step9,
            Step10,
            Step11,
            Step12,
            Step13,
            Step14,
            Step15,
            Step16,

            Step20,
            Step21,
            Step22,
            Step23,
            Step24,
            Step25,


            Step30,
            Step31,
            Step32,
            Step33,
            Step34,
            Step35,

            Step40,
            Step41,
            Step42,
            Step43,

        }
        public static AutoTrayPickMainStep g_AutoTrayPickStep = AutoTrayPickMainStep.StepIdle;

        /// <summary>取料拍照子流程步骤（LensTrayPhoto 用）</summary>
        public enum AutoLensTrayPhoto
        {
            None = -1,
            Step0 = 0,          // 起步（第一次拍照前要确认三头都在安全高度）
            Step1,              // 找穴位 + 算拍照位置
            Step2,              // XY 移动到拍照位
            Step3,              // 触发上相机拍照
            Step4,              // 等视觉结果
            Step5,              // OK：算取料位置
            Step5_1,            // NG：重拍 / 换穴位
            Step6,              // OK：算取料位置
            Step7,              // OK：算取料位置
            Step8,              
            Step10,              
            Step11,              
            Step12,              
            Step13,              
            Step14,              
            Step15,              
            Step15_1,              
            Step20,             // 本盘该料已无可用穴位
            StepDone = 90,      // 本料拍照完成（主流程读走后复位）
            StepAllNgDone = 91, // 本盘该料取不到（主流程报警退盘）
        }
        public static AutoLensTrayPhoto g_AutoLensTrayPhoto = AutoLensTrayPhoto.None;

        public static TimeDelay TrayPickTimer { get; set; } = new TimeDelay();

        public static int g_CurPhotoMat = 0;                                  // 当前拍照的料
        public static int g_CurPickMat = 0;                                   // 当前取料的料
        public static int g_CurScanMat = 0;                                   // 当前扫码的料
        public static int g_CurDownPhotoMat = 0;                              // 当前下相机拍照的料
        public static int g_TrayPickStage = 0;                                // 取料子步骤
        public static int g_TrayScanStage = 0;                                // 扫码子步骤
        public static int g_TrayDownStage = 0;                                // 下相机子步骤
        public const int TrayPickStageDone = 90;                              // 取料子流程：本件料已取完（主流程读走后复位）
        public const int TrayScanStageDone = 90;                              // 扫码子流程：本件料已扫完（主流程读走后复位）
        public static int[] g_TrayPocket = new int[3] { 1, 1, 1 };            // 三类料各自当前穴位号(1 起)
        public static bool[] g_TrayPhotoOK = new bool[3];                     // 三类料拍照是否 OK
        public static double[] g_TrayPhotoX = new double[3];                  // 拍照位置 X/Y
        public static double[] g_TrayPhotoY = new double[3];
        public static double[] g_TrayPickX = new double[3];                   // 取料位置 = 拍照位 + 视觉偏差
        public static double[] g_TrayPickY = new double[3];
        public static double[] g_TrayPickR = new double[3];                   // 取料角度
        public static int[] g_TrayPhotoFail = new int[3];                     // 拍照重试计数
        public static int[] g_TrayScanRetry = new int[3];                     // 扫码重试计数
        public static string[] g_TrayCode = new string[3] { "", "", "" };     // 三类料的码号

        /// <summary>
        /// 取料主流程（一个节拍 = 1 个外壳 + 1 个 G2 + 1 个 G3）:
        /// 1、外壳是一个独立的盘子（外壳仓 / AShellTray），G2 和 G3 是同一个镜头盘（镜头仓 / ALensTray）上的不同穴位，各有一个拍照基准点
        /// 2、取料流程：先按穴位算出拍照位置 → XY 移动到拍照位 → 上相机拍照 → 视觉偏差修正出取料位 → Z 下探取料
        /// 3、G2、G3 是绑定的：两个必须都拍照成功才可以取料，任一拍 NG 本拍整组作废
        /// 4、外壳用夹爪取（Z2 + 电动夹爪），G2 用 Z3 吸头吸，G3 用 Z4 吸头吸
        /// 5、三个料都取完：Z 提到扫码高度，ScanX/ScanY 带着扫码枪逐个扫码
        /// 6、然后依次到下方相机（ATrayDonwnCam）下面拍照，各用各的算法
        /// 7、全部完成：置 AFeedTipPickDone / AShellGapHaveMat / AG2TipHaveMat / AG3TipHaveMat 交给 A1 上料工位
        /// </summary>
        /// 

        public static void Logic_TrayPickMain()
        {
            if (Logic.MachinePauseFlag) return;

            switch (g_AutoTrayPickStep)
            {
               
                case AutoTrayPickMainStep.Step0:
                    {
                        if (!Memory.AFeedTipPutReady)//放料ready信号
                        {
                            if (IsTrayReady(ShellSiloIndex) && !Memory.AShellGapHaveMat)
                            {
                                g_AutoTrayPickStep = AutoTrayPickMainStep.Step10;  //外壳取料
                            }
                            else if (IsTrayReady(LensSiloIndex)&& !Memory.AG2TipHaveMat && !Memory.AG3TipHaveMat)
                            {
                                g_AutoTrayPickStep = AutoTrayPickMainStep.Step12;  //镜头取料
                            }

                        }
                    }
                    break;
                #region 2、三头复位：抬到等待高度 / 张爪 / 关真空 / 清本拍数据
                case AutoTrayPickMainStep.StepMatReset:
                    {
                        if (!AllCarryAxisStop()) break;

                        MainData.LeftCarryZ2.MoveAbsPosBaseAuto(AStaionPos.GripLeftWaitZ);
                        MainData.LeftCarryZ3.MoveAbsPosBaseAuto(AStaionPos.G2TipWaitZ);
                        MainData.LeftCarryZ4.MoveAbsPosBaseAuto(AStaionPos.LensTipWaitZ);
                        MainData.LeftCarryGripper.MoveAbsPosBaseAuto(AStaionPos.A1Feed.ShellOpenPos);

                        SetTipVacuum(TrayMat.G2, false);
                        SetTipVacuum(TrayMat.G3, false);

                        for (int i = 0; i < 3; i++)
                        {
                            g_TrayPhotoOK[i] = false;
                            g_TrayPhotoFail[i] = 0;
                            g_TrayScanRetry[i] = 0;
                            g_TrayPickR[i] = TrayPickRArry[i];
                            g_TrayCode[i] = "";
                        }
                        Memory.AShellGapHaveMat = false;
                        Memory.AG2TipHaveMat = false;
                        Memory.AG3TipHaveMat = false;
                        Memory.AFeedTipPutReady = false;

                        g_CurPhotoMat = (int)TrayMat.Shell;
                        g_CurPickMat = (int)TrayMat.Shell;
                        g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step0;
                        LensTrayPhotoCount = 0;
                        IsFirstPhoto = true;
                        TrayPickTimer.ReSet();

                        g_AutoTrayPickStep = AutoTrayPickMainStep.StepPhoto;
                    }
                    break;
                #endregion

                #region 3、拍照定位：外壳 → G2 → G3
                case AutoTrayPickMainStep.Step10:
                    {
                        g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step0;
                        g_AutoTrayPickStep = AutoTrayPickMainStep.Step11;

                    }
                    break;
                case AutoTrayPickMainStep.Step11:
                    {
                        TrayPhotoStep(TrayMat.Shell,IsLens:false);
                        if (g_AutoLensTrayPhoto == AutoLensTrayPhoto.StepDone)
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step12;
                            break;
                        }
                        if (g_AutoLensTrayPhoto == AutoLensTrayPhoto.StepAllNgDone)
                        {
                            SetTrayWorkdong(0);
                            AlarmManager.AddAlarm($"{MatName(TrayMat.Shell)} 料盘已无可用穴位，本拍取料终止", level: 1, source: "Tray盘取料模块");
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step0;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.Step12:
                    {
                        if (IsTrayReady(LensSiloIndex))
                        {
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step0;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step13;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.Step13:
                    {
                        TrayPhotoStep(TrayMat.G2, IsLens:true);
                        if (g_AutoLensTrayPhoto == AutoLensTrayPhoto.StepDone)
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step20;      //拍照完 → 开始逐件取料（Step20~Step31）
                            break;
                        }
                        if (g_AutoLensTrayPhoto == AutoLensTrayPhoto.StepAllNgDone)
                        {
                            SetTrayWorkdong(1);
                            AlarmManager.AddAlarm($"{MatName(TrayMat.G2)} 料盘已无可用穴位，本拍取料终止", level: 1, source: "Tray盘取料模块");
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step12;
                        }
                    }
                    break;
                #endregion

                #region 开始取料
                case AutoTrayPickMainStep.Step20:
                    {
                        if (!Memory.AShellGapHaveMat)
                        {
                            g_TrayPickStage = 0;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step21;
                        }
                        else 
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step25;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.Step21:  //取外壳
                    {
                        TrayPickStep(TrayMat.Shell);
                        if (g_TrayPickStage == TrayPickStageDone)  
                        {
                            Memory.AShellGapHaveMat = true;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step25;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.Step25:
                    {
                        if (!Memory.AG2TipHaveMat)//取G2
                        {
                            g_TrayPickStage = 0;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step23;
                        }
                        else
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step30;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.Step23:
                    {
                        TrayPickStep(TrayMat.G2);
                        if (g_TrayPickStage == TrayPickStageDone)
                        {
                            Memory.AG2TipHaveMat = true;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step30;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.Step30:
                    {
                        if (!Memory.AG3TipHaveMat) //取G3
                        {
                            g_TrayPickStage = 0;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step31;
                        }
                        else
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step40;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.Step31:
                    {
                        TrayPickStep(TrayMat.G3);
                        if (g_TrayPickStage == TrayPickStageDone)
                        {
                            Memory.AG3TipHaveMat = true;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step40;
                        }
                    }
                    break;
                #endregion
                #region  开始扫码（三件料取完 → 逐件送到扫码枪下扫；写法同取料：子流程置 Done，主流程换下一件）
                case AutoTrayPickMainStep.Step40:   //扫码准备：三个头都已在等待高度，只需把扫码枪回到工作位
                    {
                        if (!AllCarryAxisStop()) break;
                        //扫码枪装在 LeftScanX / LeftScanY 两轴上，逐个扫码时靠搬运 X/Y 把料送到枪下面
                        MainData.LeftScanX.MoveAbsPosBaseAuto(ScanGunX);
                        MainData.LeftScanY.MoveAbsPosBaseAuto(ScanGunY);
                        TrayPickTimer.ReSet();

                        g_CurScanMat = (int)TrayMat.Shell;
                        g_TrayScanStage = 0;
                        g_AutoTrayPickStep = AutoTrayPickMainStep.Step41;
                    }
                    break;
                case AutoTrayPickMainStep.Step41:   //外壳扫码（这件没取到就跳过）
                    {
                        if (!Memory.AShellGapHaveMat)
                        {
                            g_TrayScanStage = 0;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step42;
                            break;
                        }

                        TrayPickScan(TrayMat.Shell);
                        if (g_TrayScanStage == TrayScanStageDone)
                        {
                            g_TrayScanStage = 0;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step42;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.Step42:   //G2 扫码（这件没取到就跳过）
                    {
                        if (!Memory.AG2TipHaveMat)
                        {
                            g_TrayScanStage = 0;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step43;
                            break;
                        }

                        TrayPickScan(TrayMat.G2);
                        if (g_TrayScanStage == TrayScanStageDone)
                        {
                            g_TrayScanStage = 0;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step43;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.Step43:   //G3 扫码 → 扫码结束，转下相机
                    {
                        if (Memory.AG3TipHaveMat)
                        {
                            TrayPickScan(TrayMat.G3);
                            if (g_TrayScanStage != TrayScanStageDone) break;
                            g_TrayScanStage = 0;
                        }

                        //码号落日志（g_TrayCode[0]=外壳 [1]=G2 [2]=G3，空串代表这次没扫到）
                        Logger.GetInstance().Info(
                            $"Tray取料扫码完成  外壳:{TrayCodeText(TrayMat.Shell)}  G2:{TrayCodeText(TrayMat.G2)}  G3:{TrayCodeText(TrayMat.G3)}");

                        g_CurDownPhotoMat = (int)TrayMat.Shell;      //扫码完了 → 依次到下相机拍照
                        g_TrayDownStage = 0;
                        g_AutoTrayPickStep = AutoTrayPickMainStep.StepDownPhoto;
                    }
                    break;
                #endregion

                //----------------------------------------------------------------------------------------------------
                //注意：下面 StepPick / StepLiftForScan / StepScan 是“上一版内联实现”，本流程已经不经过它们了
                //      （取料走 Step21/23/31 调 TrayPickStep，扫码走 Step40~43 调 TrayPickScan）
                //      保留仅作对照参考，要清理可以直接整块删掉，不影响流程
                //----------------------------------------------------------------------------------------------------
                #region 5、取料：外壳(夹爪) → G2(吸头) → G3(吸头)
                case AutoTrayPickMainStep.StepPick:
                    {
                        TrayMat mat = (TrayMat)g_CurPickMat;
                        YKAxis headZ = GetHeadZ(mat);
                        YKAxis headR = GetHeadR(mat);

                        switch (g_TrayPickStage)
                        {
                            case 0:     //XY + R 到取料位上方（三头保持等待高度）
                                if (!AllCarryAxisStop()) break;
                                MainData.LeftCarryX.MoveAbsPosBaseAuto(g_TrayPickX[g_CurPickMat]);
                                MainData.LeftCarryY.MoveAbsPosBaseAuto(g_TrayPickY[g_CurPickMat]);
                                if (headR != null) headR.MoveAbsPosBaseAuto(g_TrayPickR[g_CurPickMat]);
                                TrayPickTimer.ReSet();
                                g_TrayPickStage = 1;
                                break;
                            case 1:     //Z 下探到取料高度（= 该料基准点的 PosZ）
                                if (!XYRStop(mat)) break;
                                headZ.MoveAbsPosBaseAuto(GetPickZ(mat));
                                TrayPickTimer.ReSet();
                                g_TrayPickStage = 2;
                                break;
                            case 2:     //抓 / 吸（Z 到位后再计时，保证动作前 Z 已经停稳）
                                if (!headZ.m_bNormalStop) { TrayPickTimer.ReSet(); break; }
                                if (!TrayPickTimer.DelayS(PickGripDelay)) break;
                                if (mat == TrayMat.Shell) MainData.LeftCarryGripper.MoveAbsPosBaseAuto(ShellGripClosePos);
                                else SetTipVacuum(mat, true);
                                TrayPickTimer.ReSet();
                                g_TrayPickStage = 3;
                                break;
                            case 3:     //抓稳延时后提起
                                if (!GripActionDone(mat)) { TrayPickTimer.ReSet(); break; }
                                if (!TrayPickTimer.DelayS(PickGripDelay)) break;
                                headZ.MoveAbsPosBaseAuto(GetWaitZ(mat));
                                g_TrayPickStage = 4;
                                break;
                            case 4:     //料已提起 → 记本料完成，换下一个料
                                if (!headZ.m_bNormalStop) break;
                                OnMatPicked(mat);
                                g_TrayPickStage = 0;
                                g_CurPickMat++;
                                if (g_CurPickMat > (int)TrayMat.G3)
                                {
                                    g_CurScanMat = (int)TrayMat.Shell;
                                    g_TrayScanStage = 0;
                                    g_AutoTrayPickStep = AutoTrayPickMainStep.StepLiftForScan;
                                }
                                break;
                        }
                    }
                    break;
                #endregion

                #region 6、提到扫码高度 → 走到扫码待机位
                case AutoTrayPickMainStep.StepLiftForScan:
                    {
                        if (!AllCarryAxisStop()) break;

                        //三个料取完时各头都已经提到等待高度（见 StepPick case4），这里只需把扫码枪回到工作位
                        //扫码枪装在 LeftScanX / LeftScanY 两轴上，逐个扫码时靠搬运 X/Y 把料送到枪下面
                        MainData.LeftScanX.MoveAbsPosBaseAuto(ScanGunX);
                        MainData.LeftScanY.MoveAbsPosBaseAuto(ScanGunY);
                        TrayPickTimer.ReSet();
                        g_AutoTrayPickStep = AutoTrayPickMainStep.StepScan;
                    }
                    break;
                #endregion

                #region 7、逐个扫码（外壳 → G2 → G3，没取到的料跳过）
                case AutoTrayPickMainStep.StepScan:
                    {
                        if (g_CurScanMat > (int)TrayMat.G3)
                        {
                            g_CurDownPhotoMat = (int)TrayMat.Shell;
                            g_TrayDownStage = 0;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.StepDownPhoto;
                            break;
                        }
                        if (!MatHave(g_CurScanMat))
                        {
                            g_CurScanMat++;
                            g_TrayScanStage = 0;
                            break;
                        }

                        TrayMat mat = (TrayMat)g_CurScanMat;
                        YKAxis headR = GetHeadR(mat);

                        switch (g_TrayScanStage)
                        {
                            case 0:     //把该料送到扫码枪下面 + R 转到扫码起始角
                                if (!AllCarryAxisStop() || !MainData.LeftScanX.m_bNormalStop || !MainData.LeftScanY.m_bNormalStop) break;
                                MainData.LeftCarryX.MoveAbsPosBaseAuto(ScanMatX[g_CurScanMat]);
                                MainData.LeftCarryY.MoveAbsPosBaseAuto(ScanMatY[g_CurScanMat]);
                                if (headR != null) headR.MoveAbsPosBaseAuto(ScanMatR[g_CurScanMat]);
                                TrayPickTimer.ReSet();
                                g_TrayScanStage = 1;
                                break;
                            case 1:     //触发扫码
                                if (!AllCarryAxisStop()) { TrayPickTimer.ReSet(); break; }
                                if (!TrayPickTimer.DelayS(0.2)) break;
                                MainData.FeedScanner.ScannerDone = false;
                                MainData.FeedScanner.ScannerOK = false;
                                MainData.FeedScanner.SoftTrigger();
                                TrayPickTimer.ReSet();
                                g_TrayScanStage = 2;
                                break;
                            case 2:     //等结果
                                if (!MainData.FeedScanner.ScannerDone) break;
                                if (MainData.FeedScanner.ScannerOK && MainData.FeedScanner.OutCodeNum > 0)
                                {
                                    g_TrayCode[g_CurScanMat] = MainData.FeedScanner.OutCodeStr[0];
                                    g_TrayScanRetry[g_CurScanMat] = 0;
                                    g_CurScanMat++;
                                    g_TrayScanStage = 0;
                                }
                                else
                                {
                                    g_TrayScanRetry[g_CurScanMat]++;
                                    if (g_TrayScanRetry[g_CurScanMat] >= ScanRetryLimit)
                                    {
                                        AlarmManager.AddAlarm($"{MatName(mat)} 连续扫码失败{ScanRetryLimit}次", level: 1, source: "Tray盘取料模块");
                                        g_TrayCode[g_CurScanMat] = "";
                                        g_CurScanMat++;             //失败也往下走，由 A1 侧决定丢料
                                        g_TrayScanStage = 0;
                                    }
                                    else
                                    {
                                        g_TrayScanStage = 1;        //重试
                                    }
                                }
                                break;
                        }
                    }
                    break;
                #endregion

                #region 8、依次到下方相机拍照（外壳 / G2 / G3 各用各的算法）
                case AutoTrayPickMainStep.StepDownPhoto:
                    {
                        if (g_CurDownPhotoMat > (int)TrayMat.G3)
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.StepDone;
                            break;
                        }
                        if (!MatHave(g_CurDownPhotoMat))
                        {
                            g_CurDownPhotoMat++;
                            g_TrayDownStage = 0;
                            break;
                        }

                        TrayMat mat = (TrayMat)g_CurDownPhotoMat;
                        YKAxis headZ = GetHeadZ(mat);
                        DealPosAlgo tool = (DealPosAlgo)MainData.ATrayDonwCamDeal.ToolList[g_CurDownPhotoMat];

                        switch (g_TrayDownStage)
                        {
                            case 0:     //移动到下相机上方
                                if (!AllCarryAxisStop()) break;
                                MainData.LeftCarryX.MoveAbsPosBaseAuto(DownPhotoXArry[g_CurDownPhotoMat]);
                                MainData.LeftCarryY.MoveAbsPosBaseAuto(DownPhotoYArry[g_CurDownPhotoMat]);
                                TrayPickTimer.ReSet();
                                g_TrayDownStage = 1;
                                break;
                            case 1:     //Z 到拍照高度
                                if (!XYRStop(mat) || !TrayPickTimer.DelayS(0.2)) break;
                                headZ.MoveAbsPosBaseAuto(DownPhotoZArry[g_CurDownPhotoMat]);
                                TrayPickTimer.ReSet();
                                g_TrayDownStage = 2;
                                break;
                            case 2:     //触发下相机
                                if (!headZ.m_bNormalStop) { TrayPickTimer.ReSet(); break; }
                                if (!TrayPickTimer.DelayS(Para_DelayTime.TipDownPhotoDelayTime)) break;
                                tool.ResetALgo();
                                MainData.SsetSingleCamPara(MainData.ATrayDonwnCam, tool.CamPara);
                                MainData.ATrayDonwnCam.SoftTrigger();
                                TrayPickTimer.ReSet();
                                g_TrayDownStage = 3;
                                break;
                            case 3:     //结果
                                if (!tool.AlgoDone) break;
                                if (tool.AlgoOK)
                                {
                                    OnDownPhotoOK(mat, tool);
                                }
                                else
                                {
                                    AlarmManager.AddAlarm($"{MatName(mat)} 下方相机拍照NG", level: 1, source: "Tray盘取料模块");
                                }
                                g_CurDownPhotoMat++;
                                g_TrayDownStage = 0;
                                break;
                        }
                    }
                    break;
                #endregion

                #region 9、本拍完成：把料交给 A1 上料工位
                case AutoTrayPickMainStep.StepDone:
                    {
                        if (!AllCarryAxisStop()) break;

                        //三个料都在手上 → 通知 A1 上料（A1 放完料会在 StepIdle 里把这些标志清掉）
                        Memory.AFeedTipPutReady = Memory.AShellGapHaveMat && Memory.AG2TipHaveMat && Memory.AG3TipHaveMat;

                        //盘内进度：整盘取完 → 置完成，让供料流程还盘
                        CheckTrayAllPicked();

                        g_AutoTrayPickStep = AutoTrayPickMainStep.StepIdle;
                    }
                    break;
                #endregion

                #region 10、本盘本拍异常结束：报警已出，置完成让供料流程还盘
                case AutoTrayPickMainStep.StepTrayEnd:
                    {
                        if (!AllCarryAxisStop()) break;

                        //TODO(审核点8)：按实际策略决定退哪个盘（目前一套料缺一件就整组退盘）
                        Memory.CruWorkingWrokDone[ShellSiloIndex] = true;
                        Memory.CruWorkingWrokDone[LensSiloIndex] = true;
                        g_AutoTrayPickStep = AutoTrayPickMainStep.StepIdle;
                    }
                    break;
                    #endregion
            }
        }


        public static void Logic_AutoProcessMain()
        {
            if (Logic.MachinePauseFlag) return;

            switch (g_AutoTrayPickStep)
            {
                #region 1、空闲：上一拍放完料 + 两盘都就绪 才开工
                case AutoTrayPickMainStep.StepIdle:
                    {
                        //上一拍已经由 A1 放到转盘（A1 置了穴位状态）→ 交接标志清掉
                        if (Memory.AFeedTipPutReady )//&& TableA[1].Status != PocketEmpty 取料是独立流程上完料之后直接取料
                        {
                            Memory.AShellGapHaveMat = false;   //
                            Memory.AG2TipHaveMat = false;
                            Memory.AG3TipHaveMat = false;
                            Memory.AFeedTipPutReady = false;
                        }
                        bool TipHaveMat = Memory.AShellGapHaveMat && Memory.AG2TipHaveMat &&Memory.AG3TipHaveMat;
                        if (!Memory.AFeedTipPutReady)//&& TableA[1].Status != PocketEmpty 取料是独立流程上完料之后直接取料
                        {
                            //手上还压着料 → 不重复取料
                            if (Memory.AShellGapHaveMat || Memory.AG2TipHaveMat || Memory.AG3TipHaveMat) return;

                            ////A1 穴位必须空，否则取回来也放不下
                            //if (TableA[1].Status != PocketEmpty) break;

                            //外壳盘、镜头盘都在工作位且未完成才开工（有一个OK就可以取料盘，不然浪费时间）
                            if (!IsTrayReady(ShellSiloIndex) && !IsTrayReady(LensSiloIndex)) return;

                            g_AutoTrayPickStep = AutoTrayPickMainStep.StepMatReset;
                        }
                       
                    }
                    break;
                #endregion

                #region 2、三头复位：抬到等待高度 / 张爪 / 关真空 / 清本拍数据
                case AutoTrayPickMainStep.StepMatReset:
                    {
                        if (!AllCarryAxisStop()) break;

                        MainData.LeftCarryZ2.MoveAbsPosBaseAuto(AStaionPos.GripLeftWaitZ);
                        MainData.LeftCarryZ3.MoveAbsPosBaseAuto(AStaionPos.G2TipWaitZ);
                        MainData.LeftCarryZ4.MoveAbsPosBaseAuto(AStaionPos.LensTipWaitZ);
                        MainData.LeftCarryGripper.MoveAbsPosBaseAuto(AStaionPos.A1Feed.ShellOpenPos);

                        SetTipVacuum(TrayMat.G2, false);
                        SetTipVacuum(TrayMat.G3, false);

                        for (int i = 0; i < 3; i++)
                        {
                            g_TrayPhotoOK[i] = false;
                            g_TrayPhotoFail[i] = 0;
                            g_TrayScanRetry[i] = 0;
                            g_TrayPickR[i] = TrayPickRArry[i];
                            g_TrayCode[i] = "";
                        }
                        Memory.AShellGapHaveMat = false;
                        Memory.AG2TipHaveMat = false;
                        Memory.AG3TipHaveMat = false;
                        Memory.AFeedTipPutReady = false;

                        g_CurPhotoMat = (int)TrayMat.Shell;
                        g_CurPickMat = (int)TrayMat.Shell;
                        g_CurScanMat = (int)TrayMat.Shell;
                        g_CurDownPhotoMat = (int)TrayMat.Shell;
                        g_TrayPickStage = 0;
                        g_TrayScanStage = 0;
                        g_TrayDownStage = 0;
                        g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step0;
                        LensTrayPhotoCount = 0;
                        IsFirstPhoto = true;
                        TrayPickTimer.ReSet();

                        g_AutoTrayPickStep = AutoTrayPickMainStep.StepPhoto;
                    }
                    break;
                #endregion

                #region 3、拍照定位：外壳 → G2 → G3（逐穴位眼在手上拍）
                case AutoTrayPickMainStep.StepPhoto:
                    {
                        if (g_CurPhotoMat > (int)TrayMat.G3)
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.StepLensJudge;
                            break;
                        }

                        TrayMat mat = (TrayMat)g_CurPhotoMat;
                        TrayPhotoStep(mat);

                        if (g_AutoLensTrayPhoto == AutoLensTrayPhoto.StepDone)
                        {
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step0;
                            g_CurPhotoMat++;
                            break;
                        }
                        if (g_AutoLensTrayPhoto == AutoLensTrayPhoto.StepAllNgDone)
                        {
                            //这类料在这盘里已经没有可取的穴位
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step0;
                            AlarmManager.AddAlarm($"{MatName(mat)} 料盘已无可用穴位，本拍取料终止", level: 1, source: "Tray盘取料模块");
                            g_AutoTrayPickStep = AutoTrayPickMainStep.StepTrayEnd;
                        }
                    }
                    break;
                #endregion

                #region 4、G2/G3 绑定判定：两个都拍照成功才允许取料
                case AutoTrayPickMainStep.StepLensJudge:
                    {
                        if (!g_TrayPhotoOK[(int)TrayMat.Shell])
                        {
                            AlarmManager.AddAlarm("外壳取料定位失败，本拍不取料", level: 1, source: "Tray盘取料模块");
                            g_AutoTrayPickStep = AutoTrayPickMainStep.StepTrayEnd;
                            break;
                        }
                        //G2、G3 是绑定料：必须两个都拍照成功
                        if (!g_TrayPhotoOK[(int)TrayMat.G2] || !g_TrayPhotoOK[(int)TrayMat.G3])
                        {
                            AlarmManager.AddAlarm("G2/G3 未同时定位成功（绑定料），本拍不取料", level: 1, source: "Tray盘取料模块");
                            g_AutoTrayPickStep = AutoTrayPickMainStep.StepTrayEnd;
                            break;
                        }

                        g_CurPickMat = (int)TrayMat.Shell;
                        g_TrayPickStage = 0;
                        g_CurScanMat = (int)TrayMat.Shell;
                        g_TrayScanStage = 0;
                        g_AutoTrayPickStep = AutoTrayPickMainStep.StepPick;
                    }
                    break;
                #endregion

                #region 5、取料：外壳(夹爪) → G2(吸头) → G3(吸头)（逐件调用 TrayPickStep，用法同 TrayPhotoStep）
                case AutoTrayPickMainStep.StepPick:
                    {
    
                        TrayPickStep(TrayMat.Shell);                          
                        if (g_TrayPickStage == TrayPickStageDone)   
                        {
                            g_TrayPickStage = 0;
                            g_CurPickMat++;
                        }
                    }
                    break;
                #endregion

                #region 6、提到扫码高度 → 走到扫码待机位
                case AutoTrayPickMainStep.StepLiftForScan:
                    {
                        if (!AllCarryAxisStop()) break;

                        //三个料取完时各头都已经提到等待高度（见 StepPick case4），这里只需把扫码枪回到工作位
                        //扫码枪装在 LeftScanX / LeftScanY 两轴上，逐个扫码时靠搬运 X/Y 把料送到枪下面
                        MainData.LeftScanX.MoveAbsPosBaseAuto(ScanGunX);
                        MainData.LeftScanY.MoveAbsPosBaseAuto(ScanGunY);
                        TrayPickTimer.ReSet();
                        g_AutoTrayPickStep = AutoTrayPickMainStep.StepScan;
                    }
                    break;
                #endregion

                #region 7、逐个扫码（外壳 → G2 → G3，没取到的料跳过）（逐件调用 TrayPickScan，用法同 TrayPhotoStep）
                case AutoTrayPickMainStep.StepScan:
                    {
                        if (g_CurScanMat > (int)TrayMat.G3)
                        {
                            g_CurDownPhotoMat = (int)TrayMat.Shell;
                            g_TrayDownStage = 0;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.StepDownPhoto;
                            break;
                        }
                        if (!MatHave(g_CurScanMat))
                        {
                            g_CurScanMat++;                         //这件料没取到，不用扫
                            g_TrayScanStage = 0;
                            break;
                        }

                        TrayMat mat = (TrayMat)g_CurScanMat;
                        TrayPickScan(mat);                          //本件料：送到枪下 → 触发 → 收码
                        if (g_TrayScanStage == TrayScanStageDone)   //本件扫完 → 复位子流程，换下一件
                        {
                            g_TrayScanStage = 0;
                            g_CurScanMat++;
                        }
                    }
                    break;
                #endregion

                #region 8、依次到下方相机拍照（外壳 / G2 / G3 各用各的算法）
                case AutoTrayPickMainStep.StepDownPhoto:
                    {
                        if (g_CurDownPhotoMat > (int)TrayMat.G3)
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.StepDone;
                            break;
                        }
                        if (!MatHave(g_CurDownPhotoMat))
                        {
                            g_CurDownPhotoMat++;
                            g_TrayDownStage = 0;
                            break;
                        }

                        TrayMat mat = (TrayMat)g_CurDownPhotoMat;
                        YKAxis headZ = GetHeadZ(mat);
                        DealPosAlgo tool = (DealPosAlgo)MainData.ATrayDonwCamDeal.ToolList[g_CurDownPhotoMat];

                        switch (g_TrayDownStage)
                        {
                            case 0:     //移动到下相机上方
                                if (!AllCarryAxisStop()) break;
                                MainData.LeftCarryX.MoveAbsPosBaseAuto(DownPhotoXArry[g_CurDownPhotoMat]);
                                MainData.LeftCarryY.MoveAbsPosBaseAuto(DownPhotoYArry[g_CurDownPhotoMat]);
                                TrayPickTimer.ReSet();
                                g_TrayDownStage = 1;
                                break;
                            case 1:     //Z 到拍照高度
                                if (!XYRStop(mat) || !TrayPickTimer.DelayS(0.2)) break;
                                headZ.MoveAbsPosBaseAuto(DownPhotoZArry[g_CurDownPhotoMat]);
                                TrayPickTimer.ReSet();
                                g_TrayDownStage = 2;
                                break;
                            case 2:     //触发下相机
                                if (!headZ.m_bNormalStop) { TrayPickTimer.ReSet(); break; }
                                if (!TrayPickTimer.DelayS(Para_DelayTime.TipDownPhotoDelayTime)) break;
                                tool.ResetALgo();
                                MainData.SsetSingleCamPara(MainData.ATrayDonwnCam, tool.CamPara);
                                MainData.ATrayDonwnCam.SoftTrigger();
                                TrayPickTimer.ReSet();
                                g_TrayDownStage = 3;
                                break;
                            case 3:     //结果
                                if (!tool.AlgoDone) break;
                                if (tool.AlgoOK)
                                {
                                    OnDownPhotoOK(mat, tool);
                                }
                                else
                                {
                                    AlarmManager.AddAlarm($"{MatName(mat)} 下方相机拍照NG", level: 1, source: "Tray盘取料模块");
                                }
                                g_CurDownPhotoMat++;
                                g_TrayDownStage = 0;
                                break;
                        }
                    }
                    break;
                #endregion

                #region 9、本拍完成：把料交给 A1 上料工位
                case AutoTrayPickMainStep.StepDone:
                    {
                        if (!AllCarryAxisStop()) break;

                        //三个料都在手上 → 通知 A1 上料（A1 放完料会在 StepIdle 里把这些标志清掉）
                        Memory.AFeedTipPutReady = Memory.AShellGapHaveMat && Memory.AG2TipHaveMat && Memory.AG3TipHaveMat;

                        //盘内进度：整盘取完 → 置完成，让供料流程还盘
                        CheckTrayAllPicked();

                        g_AutoTrayPickStep = AutoTrayPickMainStep.StepIdle;
                    }
                    break;
                #endregion

                #region 10、本盘本拍异常结束：报警已出，置完成让供料流程还盘
                case AutoTrayPickMainStep.StepTrayEnd:
                    {
                        if (!AllCarryAxisStop()) break;

                        //TODO(审核点8)：按实际策略决定退哪个盘（目前一套料缺一件就整组退盘）
                        Memory.CruWorkingWrokDone[ShellSiloIndex] = true;
                        Memory.CruWorkingWrokDone[LensSiloIndex] = true;
                        g_AutoTrayPickStep = AutoTrayPickMainStep.StepIdle;
                    }
                    break;
                #endregion
            }
        }

        #region ---------- 主流程 / 拍照子流程 公用小工具 ----------

        /// <summary>料在不在指定头上（0 外壳 1 G2 2 G3）</summary>
        private static bool MatHave(int matIndex)
        {
            switch ((TrayMat)matIndex)
            {
                case TrayMat.Shell: return Memory.AShellGapHaveMat;
                case TrayMat.G2: return Memory.AG2TipHaveMat;
                default: return Memory.AG3TipHaveMat;
            }
        }

        /// <summary>该料盘是否在工作位且未完成</summary>
        private static bool IsTrayReady(int siloIndex)
        {
            return Memory.CruWorkingPlate[siloIndex] != 0 && !Memory.CruWorkingWrokDone[siloIndex];
        }
        private static void SetTrayWorkdong(int siloIndex)
        {
            Memory.CruWorkingWrokDone[siloIndex] = true;
            
        }
        /// <summary>左搬运全部轴（X/Y/Z2~Z4/夹爪/R3/R4）都停稳</summary>
        private static bool AllCarryAxisStop()
        {
            return MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop&&
                   MainData.LeftCarryZ1.m_bNormalStop && MainData.LeftCarryZ2.m_bNormalStop && MainData.LeftCarryZ3.m_bNormalStop && MainData.LeftCarryZ4.m_bNormalStop
                && MainData.LeftCarryR3.m_bNormalStop && MainData.LeftCarryR4.m_bNormalStop
                && MainData.LeftCarryGripper.m_bNormalStop && MainData.LeftCarryGripperR.m_bNormalStop;
        }

        /// <summary>该料的 X/Y + R 停稳</summary>
        private static bool XYRStop(TrayMat mat)
        {
            YKAxis headR = GetHeadR(mat);
            return MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop
                && (headR == null || headR.m_bNormalStop);
        }

        /// <summary>取放动作（夹爪闭合 / 吸真空）是否完成</summary>
        private static bool GripActionDone(TrayMat mat)
        {
            if (mat == TrayMat.Shell) return MainData.LeftCarryGripper.m_bNormalStop;
            return true;    //真空阀没有到位反馈，靠延时
        }

        /// <summary>取料头 Z 轴</summary>
        private static YKAxis GetHeadZ(TrayMat mat)
        {
            switch (mat)
            {
                case TrayMat.Shell: return MainData.LeftCarryZ2;
                case TrayMat.G2: return MainData.LeftCarryZ3;
                default: return MainData.LeftCarryZ4;
            }
        }

        /// <summary>取料头 R 轴（外壳=夹爪旋转）</summary>
        private static YKAxis GetHeadR(TrayMat mat)
        {
            switch (mat)
            {
                case TrayMat.Shell: return MainData.LeftCarryGripperR;
                case TrayMat.G2: return MainData.LeftCarryR3;
                default: return MainData.LeftCarryR4;
            }
        }

        /// <summary>取料头等待高度</summary>
        private static double GetWaitZ(TrayMat mat)
        {
            switch (mat)
            {
                case TrayMat.Shell: return AStaionPos.GripLeftWaitZ;
                case TrayMat.G2: return AStaionPos.G2TipWaitZ;
                default: return AStaionPos.LensTipWaitZ;
            }
        }

        /// <summary>该料对应的料盘参数（外壳盘 / 镜头盘）</summary>
        private static TrayPara GetTrayPara(TrayMat mat)
        {
            return mat == TrayMat.Shell ? MotPara.AShellTray : MotPara.ALensTray;
        }

        /// <summary>该料在该盘上的基准点下标（镜头盘：G2=0，G3=1）</summary>
        private static int GetBaseIdx(TrayMat mat)
        {
            return mat == TrayMat.G3 ? 1 : 0;
        }

        /// <summary>取料 Z = 该料基准点的示教 Z</summary>
        private static double GetPickZ(TrayMat mat)
        {
            TrayPara para = GetTrayPara(mat);
            int idx = GetBaseIdx(mat);
            if (idx < 0 || idx >= para.BasePosList.Count) return 0;
            return para.BasePosList[idx].PosZ;
        }

        /// <summary>吸头真空开关</summary>
        private static void SetTipVacuum(TrayMat mat, bool on)
        {
            if (mat == TrayMat.G2)
            {
                Logic.SetOutPutOn(on ? MainData.Output_左搬运R3吸真空 : MainData.Output_左搬运R3破真空);
                Logic.SetOutPutOff(on ? MainData.Output_左搬运R3破真空 : MainData.Output_左搬运R3吸真空);
            }
            else if (mat == TrayMat.G3)
            {
                Logic.SetOutPutOn(on ? MainData.Output_左搬运R4吸真空 : MainData.Output_左搬运R4破真空);
                Logic.SetOutPutOff(on ? MainData.Output_左搬运R4破真空 : MainData.Output_左搬运R4吸真空);
            }
        }

        /// <summary>料的显示名（报警/日志用）</summary>
        private static string MatName(TrayMat mat)
        {
            switch (mat)
            {
                case TrayMat.Shell: return "外壳";
                case TrayMat.G2: return "G2G3镜头";
                default: return "G3镜头";
            }
        }

 
    

        /// <summary>某料取到手上后：置有料标志、穴位状态置 Done、穴位号往后走</summary>
        private static void OnMatPicked(TrayMat mat)
        {
            int i = (int)mat;
            TrayPara para = GetTrayPara(mat);

            switch (mat)
            {
                case TrayMat.Shell:
                    Memory.AShellGapHaveMat = true;
                    break;
                case TrayMat.G2:
                    Memory.AG2TipHaveMat = true;
                    break;
                default:
                    Memory.AG3TipHaveMat = true;
                    break;
            }

            para.FeedTray.Status生产盘[g_TrayPocket[i]] = (int)LFMapUserControl.LFStatus.Done;    //该穴位已取走
            para.WrokingMatCount++;
            g_TrayPocket[i]++;
        }

        /// <summary>下方相机拍照 OK 的记录（放料定位数据，交给 A1 / 后续工位用）</summary>
        private static void OnDownPhotoOK(TrayMat mat, DealPosAlgo tool)
        {
            //TODO(审核点10)：下相机结果目前只做记录，等 A1 放料需要补偿时接入 PutLesToPalte 之类的结构
            Logger.GetInstance().Info($"{MatName(mat)} 下方相机拍照OK：Col{tool.Col[0]} Row{tool.Row[0]} Deg{tool.ResultDeg[0]}");
        }

        /// <summary>整盘取完 → 置工作完成，让供料流程还盘</summary>
        private static void CheckTrayAllPicked()
        {
            int shellTotal = MotPara.AShellTray.FeedTray.RowNo * MotPara.AShellTray.FeedTray.ColNo;
            if (shellTotal > 0 && MotPara.AShellTray.WrokingMatCount >= shellTotal)
            {
                Memory.CruWorkingWrokDone[ShellSiloIndex] = true;
            }

            int lensTotal = MotPara.ALensTray.FeedTray.RowNo * MotPara.ALensTray.FeedTray.ColNo;
            if (lensTotal > 0 && MotPara.ALensTray.WrokingMatCount >= lensTotal)
            {
                Memory.CruWorkingWrokDone[LensSiloIndex] = true;
            }
        }

        #endregion

        #region ---------- 占位示教参数（示教后替换，TODO 与审核点对应） ----------

        /// <summary>TODO(审核点11)：取料抓/吸稳定延时(s)。</summary>
        public const double PickGripDelay = 0.2;

        /// <summary>TODO(审核点12)：扫码枪工作位（LeftScanX / LeftScanY 轴坐标）。</summary>
        public const double ScanGunX = 0;
        public const double ScanGunY = 0;

        /// <summary>TODO(审核点13)：把外壳 / G2 / G3 分别送到扫码枪下面的搬运坐标 + R 起始角。</summary>
        public static readonly double[] ScanMatX = new double[3] { 0, 0, 0 };
        public static readonly double[] ScanMatY = new double[3] { 0, 0, 0 };
        public static readonly double[] ScanMatR = new double[3] { 0, 0, 0 };

        /// <summary>TODO(审核点14)：下方相机拍照位（搬运 X/Y + 各头 Z）。</summary>
        public static readonly double[] DownPhotoXArry = new double[3] { 0, 0, 0 };
        public static readonly double[] DownPhotoYArry = new double[3] { 0, 0, 0 };
        public static readonly double[] DownPhotoZArry = new double[3] { 0, 0, 0 };

        /// <summary>TODO(审核点15)：取料基础角度（外壳 / G2 / G3）。</summary>
        public static readonly double[] TrayPickRArry = new double[3] { 0, 0, 0 };

        /// <summary>TODO(审核点9)：视觉偏差的方向系数（±1，按相机与机器人轴向实测确认）。</summary>
        public static readonly double[] VisionDirX = new double[3] { 1, 1, 1 };
        public static readonly double[] VisionDirY = new double[3] { 1, 1, 1 };
        public static readonly double[] VisionDirR = new double[3] { 1, 1, 1 };

        /// <summary>TODO(审核点16)：相机中心 → 夹爪/吸头中心的工具偏移（示教）。</summary>
        public static readonly double[] ToolOffsetX = new double[3] { 0, 0, 0 };
        public static readonly double[] ToolOffsetY = new double[3] { 0, 0, 0 };

        #endregion
        public static void TrayPhotoStep(TrayMat mat, bool IsLens = false)
        {
            TrayPara trayPara = GetTrayPara(mat);
            VisionAbstract InspectPick1;
            VisionAbstract InspectPick2 = null;
            int matIdx = (int)mat;
            //分配视觉算法
            if (!IsLens)
            {
                InspectPick1 = MainData.ATrayUpCamDeal.ToolList[0];
            }
            else
            {
                InspectPick1 = MainData.ATrayUpCamDeal.ToolList[1];
                InspectPick2 = MainData.ATrayUpCamDeal.ToolList[2];
            }
            int totalNum = trayPara.FeedTray.RowNo * trayPara.FeedTray.ColNo;
            switch (g_AutoLensTrayPhoto)
            {
                case AutoLensTrayPhoto.Step0:
                    {
                        trayPara.WrokingMatCount++;
                        g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step1;
                    }
                    break;
                case AutoLensTrayPhoto.Step1:
                    {
                        if (totalNum <= 0)
                        {
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.StepAllNgDone;          //盘参数没配
                            return;
                        }
                        if (trayPara.WrokingMatCount > totalNum)
                        {
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.StepAllNgDone;         //本盘该料拍完了
                            return;
                        }
                        //状态盘不是 Init（已经拍过/取走/无料）→ 换下一个穴位
                        if (trayPara.FeedTray.Status生产盘[PhotoIndex] != (int)LFMapUserControl.LFStatus.Init)
                        {
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step0;

                        }
                        if (!trayPara.FindPhtoPos())
                        {
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.StepAllNgDone;
                            return;
                        }
                        g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step2;
                    }
                    break;
                case AutoLensTrayPhoto.Step2:
                    {
                        if (!AllCarryAxisStop())
                        {
                            MainData.LeftCarryX.MoveAbsPosBaseAuto(trayPara.OutPhotoX[0]);
                            MainData.LeftCarryY.MoveAbsPosBaseAuto(trayPara.OutPhotoY[0]);
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step3;
                        }
                    }
                    break;
                case AutoLensTrayPhoto.Step3:
                    {
                        if (!AllCarryAxisStop())
                        {
                            MainData.LeftCarryZ1.MoveAbsPosBaseAuto(trayPara.BasePosList[0].PosZ);
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step4;
                        }

                    }
                    break;
                case AutoLensTrayPhoto.Step4:
                    {
                        if (!AllCarryAxisStop() && TrayPickTimer.DelayS(0.2))
                        {
                            InspectPick1.ResetALgo();
                            MainData.SsetSingleCamPara(MainData.ATrayUpCam, InspectPick1.CamPara);
                            MainData.ATrayUpCam.SoftTrigger();
                            TrayPickTimer.ReSet();
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step5;
                        }
                    }
                    break;
                case AutoLensTrayPhoto.Step5:
                    {
                        if (InspectPick1.AlgoDone && InspectPick1.AlgoOK)
                        {
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step6;
                        }
                        else if (InspectPick1.AlgoDone && !InspectPick1.AlgoOK)
                        {
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step5_1;
                        }
                    }
                    break;
                case AutoLensTrayPhoto.Step6:
                    {
                        if (!IsLens)
                        {
                            //计算取料位置
                            trayPara.FeedTray.Status生产盘[trayPara.WrokingMatCount] = (int)LFMapUserControl.LFStatus.PhotoOK;
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.StepDone;
                        }
                        else
                        {
                            //计算第二个拍照
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step10;
                        }
                    }
                    break;
                case AutoLensTrayPhoto.Step5_1:   //NG处理
                    {
                        g_TrayPhotoFail[matIdx]++;
                        if (g_TrayPhotoFail[matIdx] > Para_System.i上方相机定位NG次数)
                        {
                            g_TrayPhotoFail[matIdx] = 0;
                            trayPara.FeedTray.Status生产盘[PhotoIndex] = (int)LFMapUserControl.LFStatus.PhotoNg;
                            AlarmManager.AddAlarm($"{MatName(mat)} 取料定位拍照连续NG", level: 1, source: "Tray盘取料模块");
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step0;
                        }
                        else
                        {
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step4;      //重拍
                        }
                    }
                    break;
                case AutoLensTrayPhoto.Step10:
                    {
                        if (!trayPara.FindPhtoPos(1))
                        {
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.StepAllNgDone;
                            return;
                        }
                        g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step11;
                    }
                    break;
                case AutoLensTrayPhoto.Step11:
                    {
                        if (!AllCarryAxisStop())
                        {
                            MainData.LeftCarryX.MoveAbsPosBaseAuto(trayPara.OutPhotoX[1]);
                            MainData.LeftCarryY.MoveAbsPosBaseAuto(trayPara.OutPhotoY[1]);
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step12;
                        }
                    }
                    break;
                case AutoLensTrayPhoto.Step12:
                    {
                        if (!AllCarryAxisStop())
                        {
                            MainData.LeftCarryZ1.MoveAbsPosBaseAuto(trayPara.BasePosList[1].PosZ);
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step13;
                        }

                    }
                    break;
                case AutoLensTrayPhoto.Step13:
                    {
                        if (!AllCarryAxisStop() && TrayPickTimer.DelayS(0.2))
                        {
                            if (InspectPick2 != null)
                            {
                                InspectPick2.ResetALgo();
                                MainData.SsetSingleCamPara(MainData.ATrayUpCam, InspectPick2.CamPara);
                                MainData.ATrayUpCam.SoftTrigger();
                                TrayPickTimer.ReSet();
                                g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step14;
                            }
                        }
                    }
                    break;
                case AutoLensTrayPhoto.Step14:
                    {
                        if (InspectPick1.AlgoDone && InspectPick1.AlgoOK)
                        {
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step15;
                        }
                        else if (InspectPick1.AlgoDone && !InspectPick1.AlgoOK)
                        {
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step15_1;
                        }
                    }
                    break;
                case AutoLensTrayPhoto.Step15:
                    {
                        trayPara.FeedTray.Status生产盘[trayPara.WrokingMatCount] = (int)LFMapUserControl.LFStatus.PhotoOK;
                        g_AutoLensTrayPhoto = AutoLensTrayPhoto.StepDone;

                    }
                    break;
                case AutoLensTrayPhoto.Step15_1:   //NG处理
                    {
                        g_TrayPhotoFail[matIdx]++;
                        if (g_TrayPhotoFail[matIdx] > Para_System.i上方相机定位NG次数)
                        {
                            g_TrayPhotoFail[matIdx] = 0;
                            trayPara.FeedTray.Status生产盘[PhotoIndex] = (int)LFMapUserControl.LFStatus.PhotoNg;
                            AlarmManager.AddAlarm($"{MatName(mat)} 取料定位拍照连续NG", level: 1, source: "Tray盘取料模块");
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step0;
                        }
                        else
                        {
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step13;      //重拍
                        }
                    }
                    break;
            }
        }

        /// <summary>码号显示用：没扫到(null/空)返回 "-"</summary>
        private static string TrayCodeText(TrayMat mat)
        {
            string code = g_TrayCode[(int)mat];
            return string.IsNullOrEmpty(code) ? "-" : code;
        }

        /// <summary>
        /// 取料子流程（单个料：一次调用只处理 mat 这一件，三件料由主流程循环调用，用法与 TrayPhotoStep 一致）:
        /// Step0  XY + R 走到取料位上方（各头保持等待高度，不碰 Z）
        /// Step1  Z 下探到取料高度（= 该料基准点 PosZ）
        /// Step2  抓 / 吸：外壳电动夹爪夹紧，G2/G3 开真空（Z 停稳后再计时）
        /// Step3  抓稳延时后 Z 提到该料的等待高度
        /// Step4  料已在等待高度 → 置 g_TrayPickStage = TrayPickStageDone，主流程读走后复位并换下一件
        /// </summary>
        public static void TrayPickStep(TrayMat mat)
        {
            int matIdx = (int)mat;
            YKAxis headZ = GetHeadZ(mat);
            YKAxis headR = GetHeadR(mat);
            switch (g_TrayPickStage)
            {
                case 0:     //XY + R 到取料位上方（三头保持等待高度）
                    {
                        if (AllCarryAxisStop())
                        {
                            MainData.LeftCarryX.MoveAbsPosBaseAuto(g_TrayPickX[matIdx]);
                            MainData.LeftCarryY.MoveAbsPosBaseAuto(g_TrayPickY[matIdx]);
                            if (headR != null) headR.MoveAbsPosBaseAuto(g_TrayPickR[matIdx]);
                            TrayPickTimer.ReSet();
                            g_TrayPickStage = 1;
                        }
                    }
                    break;
                case 1:     //Z 下探到取料高度（= 该料基准点的 PosZ）
                    if (XYRStop(mat)&& headZ.m_bNormalStop) 
                    {
                        headZ.MoveAbsPosBaseAuto(GetPickZ(mat));
                        g_TrayPickStage = 2;
                    }
                    break;
                case 2:     //抓 / 吸（Z 到位后再计时，保证动作前 Z 已经停稳）
                    if (headZ.m_bNormalStop)
                    {
                        if (mat == TrayMat.Shell&&GripActionDone(mat))
                        {
                            MainData.LeftCarryGripper.MoveAbsPosBaseAuto(ShellGripClosePos);
                        }
                        else
                        {
                            SetTipVacuum(mat, true);
                        }
                        g_TrayPickStage = 3;
                    }
                    break;
                case 3:     //抓稳延时后提起

                    if (mat == TrayMat.Shell)
                    {
                        if (headZ.m_bNormalStop&&GripActionDone(mat) && TrayPickTimer.DelayS(PickGripDelay))
                        {
                            headZ.MoveAbsPosBaseAuto(GetWaitZ(mat));
                            g_TrayPickStage = 4;
                        } 
                    }
                    else
                    {
                        if (headZ.m_bNormalStop&&TrayPickTimer.DelayS(PickGripDelay))
                        {
                            headZ.MoveAbsPosBaseAuto(GetWaitZ(mat));
                            g_TrayPickStage = 4;
                        }

                    }
                    break;
                case 4:     //料已提到等待高度 → 本件取完
                    if (!headZ.m_bNormalStop) break;
                    OnMatPicked(mat);
                    g_TrayPickStage = TrayPickStageDone;
                    break;
            }
        }

        /// <summary>
        /// 扫码子流程（单个料：一次调用只处理 mat 这一件，三件料由主流程循环调用，用法与 TrayPhotoStep 一致）:
        /// Step0  搬运 X/Y 把该料送到扫码枪下面 + R 转到该料的扫码角
        /// Step1  停稳延时后触发扫码枪（FeedScanner.SoftTrigger）
        /// Step2  等结果：读到码就记下来；读不到重扫，超过 ScanRetryLimit 次报警并当空码跳过
        /// StepDone（g_TrayScanStage = TrayScanStageDone）本件扫完，主流程读走后复位并换下一件
        /// </summary>
        public static void TrayPickScan(TrayMat mat)
        {
            int matIdx = (int)mat;
            YKAxis headR = GetHeadR(mat);

            switch (g_TrayScanStage)
            {
                case 0:     //把该料送到扫码枪下面 + R 转到扫码起始角
                    if (!AllCarryAxisStop() || !MainData.LeftScanX.m_bNormalStop || !MainData.LeftScanY.m_bNormalStop) break;
                    MainData.LeftCarryX.MoveAbsPosBaseAuto(ScanMatX[matIdx]);
                    MainData.LeftCarryY.MoveAbsPosBaseAuto(ScanMatY[matIdx]);
                    if (headR != null) headR.MoveAbsPosBaseAuto(ScanMatR[matIdx]);
                    TrayPickTimer.ReSet();
                    g_TrayScanStage = 1;
                    break;
                case 1:     //触发扫码
                    if (!AllCarryAxisStop()) { TrayPickTimer.ReSet(); break; }
                    if (!TrayPickTimer.DelayS(0.2)) break;
                    MainData.FeedScanner.ScannerDone = false;
                    MainData.FeedScanner.ScannerOK = false;
                    MainData.FeedScanner.SoftTrigger();
                    TrayPickTimer.ReSet();
                    g_TrayScanStage = 2;
                    break;
                case 2:     //等结果
                    if (!MainData.FeedScanner.ScannerDone) break;
                    if (MainData.FeedScanner.ScannerOK && MainData.FeedScanner.OutCodeNum > 0)
                    {
                        g_TrayCode[matIdx] = MainData.FeedScanner.OutCodeStr[0];
                        g_TrayScanRetry[matIdx] = 0;
                    }
                    else
                    {
                        g_TrayScanRetry[matIdx]++;
                        if (g_TrayScanRetry[matIdx] < ScanRetryLimit)
                        {
                            g_TrayScanStage = 1;        //重扫
                            break;
                        }
                        AlarmManager.AddAlarm($"{MatName(mat)} 连续扫码失败{ScanRetryLimit}次", level: 1, source: "Tray盘取料模块");
                        g_TrayCode[matIdx] = "";        //失败也往下走，由 A1 侧决定丢料
                    }
                    g_TrayScanStage = TrayScanStageDone;
                    break;
            }
        }

        #region ================= 4L、旧版取料流程（从其它项目拷贝，暂留做参考，未接入本机机构） =================

        public static int PhotoIndex;          //拍照零时计数
        public static bool IsFirstPhoto;       //是否是第一次拍照，保证第一次拍照需要判断Z轴是否安全

        #region ------ 取料拍照子流程（外壳 / G2 / G3 通用，按穴位逐个拍） ------

        /// <summary>
        /// 取料拍照子流程（上相机装在左搬运上：眼在手上，逐穴位拍）:
        /// Step0  起步：第一次拍照前三个头必须都在等待高度（IsFirstPhoto）
        /// Step1  找穴位：穴位号取 g_TrayPocket，状态盘不是 Init(有料未拍) 就跳到下一个；按"基准点 + 行列表"算拍照位置
        /// Step2  XY 移动到拍照位（Z 保持等待高度）
        /// Step3  稳定后触发上相机（ToolList 下标 == 料号）
        /// Step4  OK → Step5 换算取料位并置 PhotoOK；NG → Step5_1 重拍，超限标 PhotoNg 并换下一个穴位
        /// Step20 本盘该料已无可用穴位 → StepAllNgDone，由主流程报警退盘
        /// 注意：StepDone / StepAllNgDone 是"结果态"，停在那里等主流程读走再复位到 Step0。
        /// </summary>


        #endregion

        /// <summary>
        /// 【旧版·仅参考，不要调用】取料拍照子流程（原工程：BarryFeed 盘 + 芯片吸头 Z + UpCam 单工具）
        /// </summary>
        public static void LensTrayPhoto_Legacy()
        {
            DealUpAlgo InspectPickLens = (DealUpAlgo)VisionPara.Up_VToolList[0];
            int totalNum = MotPara.BarryFeed.FeedTray.ColNo * MotPara.BarryFeed.FeedTray.RowNo;
            switch (g_AutoLensTrayPhoto)
            {
                case AutoLensTrayPhoto.Step0:
                    {
                        LensTrayPhotoCount++;
                        g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step1;
                    }
                    break;
                case AutoLensTrayPhoto.Step1:
                    {
                        if (true)
                        {
                            if (LensTrayPhotoCount >= 1 && LensTrayPhotoCount <= totalNum)
                            {
                                int PhotoIndex = LensTrayPhotoCount;
                                if (MotPara.BarryFeed.FeedTray.Status生产盘[PhotoIndex] == (int)LFMapUserControl.LFStatus.Init)
                                {
                                    // 计算拍照位置,并移动到目标位置
                                    double PhotoX = 0;
                                    double PhotoY = 0;
                                    MotPara.BarryFeed.FeedTray.FindTrayPhotoPos(PhotoIndex, ref PhotoX, ref PhotoY);
                                    //拍照位置写入变量中
                                    MotPara.BarryFeed.outPhotoX = PhotoX;
                                    MotPara.BarryFeed.outPhotoY = PhotoY;
                                    g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step2;
                                }
                                else
                                {
                                    g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step0;  //生产盘如果不是生产盘状态直接切换Step0
                                }
                            }
                            else if (LensTrayPhotoCount > totalNum)
                            {
                                //计数超过总数
                                g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step20;  //料盘整体组立完成 //料盘取料完成
                            }
                        }
                    }
                    break;
                case AutoLensTrayPhoto.Step2:
                    {
                        if (MainData.TransferX.m_bNormalStop && MainData.TransferY.m_bNormalStop && (CheackAxisXYIsMove() || !IsFirstPhoto)) //XY移动
                        {
                            IsFirstPhoto = false;  //后面的拍照不需要判断Z轴是否在待料位
                            //xy移动至拍照位置上方
                            MainData.TransferX.MoveAbsPosBaseAuto(MotPara.BarryFeed.outPhotoX);
                            MainData.TransferY.MoveAbsPosBaseAuto(MotPara.BarryFeed.outPhotoY);
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step3;
                        }
                    }
                    break;
                case AutoLensTrayPhoto.Step3:
                    {
                        if (MainData.TransferX.m_bNormalStop && MainData.TransferY.m_bNormalStop && MainData.ChipTipZ2.m_bNormalStop)
                        {
                            //Z移动至拍照高度
                            MainData.ChipTipZ2.MoveAbsPosBaseAuto(MotPara.BarryFeed.FeedTray.FirstPhotoZ);
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step4;
                        }
                    }
                    break;
                case AutoLensTrayPhoto.Step4:
                    {
                        if (MainData.ChipTipZ2.m_bNormalStop && Timer_AutoMainProcess.DelayS(Para_DelayTime.TipUpPhotoDelayTime))//拍照延时
                        {
                            Timer_AutoMainProcess.ReSet();
                            //设置相机参数 触发上相机拍照
                            InspectPickLens.ResetALgo();
                            MainData.SsetSingleCamPara(MainData.UpCam, InspectPickLens.CamPara);
                            MainData.UpCam.SoftTrigger();
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step5;
                        }
                    }
                    break;
                case AutoLensTrayPhoto.Step5:
                    {
                        //接受done信号
                        if (InspectPickLens.AlgoDone && InspectPickLens.AlgoOK)
                        {
                            Global.n相机定位失败计数 = 0;
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step6;
                        }
                        else if (InspectPickLens.AlgoDone && !InspectPickLens.AlgoOK)
                        {
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step5_1;
                        }
                    }
                    break;
                #region 镜头取料定位拍照NG
                case AutoLensTrayPhoto.Step5_1:
                    {
                        Global.n相机定位失败计数++;
                        if (Global.n相机定位失败计数 > Para_System.i上方相机定位NG次数)
                        {
                            Global.n相机定位失败计数 = 0;
                            int PhotoIndex = LensTrayPhotoCount;
                            MotPara.BarryFeed.FeedTray.Status生产盘[PhotoIndex] = (int)LFMapUserControl.LFStatus.PhotoNg;

                            AddCurrentLensPhotoRes(false, InspectPickLens); //写入NG数据
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step0;
                            return;
                        }
                        else
                        {
                            AlarmManager.AddAlarm($"镜头取料定位拍照NG", level: 1, source: $"镜头取料模块");  //多次拍照
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step4;
                        }
                    }
                    break;
                #endregion
                case AutoLensTrayPhoto.Step6:
                    {
                        if (true)
                        {
                            int PhotoIndex = LensTrayPhotoCount;
                            MotPara.BarryFeed.FeedTray.Status生产盘[PhotoIndex] = (int)LFMapUserControl.LFStatus.PhotoOK;
                            //图像数据写入集合中
                            AddCurrentLensPhotoRes(true, InspectPickLens); //写入OK数据
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step0;
                        }
                    }
                    break;
                case AutoLensTrayPhoto.Step20:  //拍照计数超限，也就是说拍照结束
                    {
                        if (MainData.ChipTipZ2.m_bNormalStop) //Z轴提升至待料高度
                        {
                            MainData.ChipTipZ2.MoveAbsPosBaseAuto(MotPara.FixtureFeed.Z2Ready);
                            g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step21;
                        }
                    }
                    break;
                case AutoLensTrayPhoto.Step21:  //拍照计数超限
                    {
                        if (MainData.ChipTipZ2.m_bNormalStop)
                        {
                            // 判断：集合中至少有1个数据是 PhotoOK = true
                            bool hasAnyOkPhoto = Memory.LensPhotoResList.Any(p => p.PhotoOK);
                            if (hasAnyOkPhoto)
                            {
                                // 至少有一个OK → 正常逻辑
                                Memory.LensPickPhotoDone = true;
                                g_AutoLensTrayPhoto = AutoLensTrayPhoto.StepDone;
                            }
                            else
                            {
                                // 整盘全NG → 报警/异常处理
                                Memory.LensPickPhotoDone = false;
                                AlarmManager.AddAlarm("整盘镜头拍照全部NG", level: 1, source: "镜头料盘模块");
                                g_AutoLensTrayPhoto = AutoLensTrayPhoto.StepAllNgDone;
                            }
                        }

                    }
                    break;
            }





        }



        /// <summary>
        /// 载板取料子流程：按穴位循环【取料 → 扫码 → 拍照 → 放到A1放料位】。
        /// 机器人 = 左搬运机构（X/Y/Z2/夹爪），扫码枪 = 左扫码X/Y + FeedScanner。
        /// 当前针对 0 号外壳仓（夹爪取外壳）；拓展其它料仓时按物料类型替换取放手段。
        /// </summary>
        /// <param name="SiloIndex">料仓号</param>
        /// <param name="IsUp">true=上盘 / false=下盘</param>
        /// <param name="TrayPara">对应料仓参数</param>
        /// 







        public static void Logic_TrayWork(int SiloIndex, bool IsUp, SiloFeed TrayPara)
        {
            YKAxis CarryX = MainData.LeftCarryX;
            YKAxis CarryY = MainData.LeftCarryY;
            YKAxis CarryZ2 = MainData.LeftCarryZ2;
            YKAxis Gripper = MainData.LeftCarryGripper;
            YKAxis ScanX = MainData.LeftScanX;
            YKAxis ScanY = MainData.LeftScanY;

            switch (g_TrayWork[SiloIndex])
            {
                case AutoStep_TrayWork.Step0:       //载板就绪判断
                    {
                        bool PlateReady = IsUp
                            ? Memory.UpPlateHaveMat[SiloIndex]
                            : Memory.DownPlateHaveMat[SiloIndex];

                        if (PlateReady)
                        {
                            g_TrayWork[SiloIndex] = AutoStep_TrayWork.Step1;
                        }
                    }
                    break;

                case AutoStep_TrayWork.Step1:       //取下一个穴位；整盘取完 → Done
                    {
                        if (g_TrayWorkPocket[SiloIndex] >= TrayPocketCount)
                        {
                            g_TrayWork[SiloIndex] = AutoStep_TrayWork.Done;
                        }
                        else
                        {
                            g_TrayWork[SiloIndex] = AutoStep_TrayWork.Step2;
                        }
                    }
                    break;

                case AutoStep_TrayWork.Step2:       //左搬运移动到穴位上方（保持安全高度）
                    {
                        if (CarryX.m_bNormalStop && CarryY.m_bNormalStop && CarryZ2.m_bNormalStop)
                        {
                            double PktX, PktY, PktZ;
                            if (!GetTrayPocketPos(SiloIndex, IsUp, g_TrayWorkPocket[SiloIndex], out PktX, out PktY, out PktZ))
                            {
                                g_TrayWork[SiloIndex] = AutoStep_TrayWork.Done;
                                break;
                            }
                            CarryX.MoveAbsPosBaseAuto(PktX);
                            CarryY.MoveAbsPosBaseAuto(PktY);
                            CarryZ2.MoveAbsPosBaseAuto(AStaionPos.GripLeftWaitZ);   //安全高度
                            g_TrayWork[SiloIndex] = AutoStep_TrayWork.Step3;
                        }
                    }
                    break;

                case AutoStep_TrayWork.Step3:       //拍照定位
                    {
                        //TODO(审核点3)：调用下相机/上方相机拍照定位，用视觉结果修正取料坐标；
                        //v1 先直接放行，按示教坐标取料。
                        if (CarryX.m_bNormalStop && CarryY.m_bNormalStop && CarryZ2.m_bNormalStop
                            && SiloWorkTimeArry[SiloIndex].DelayS(0.2))
                        {
                            g_TrayWork[SiloIndex] = AutoStep_TrayWork.Step4;
                        }
                    }
                    break;

                case AutoStep_TrayWork.Step4:       //Z2下探到取料高度
                    {
                        if (CarryX.m_bNormalStop && CarryY.m_bNormalStop && CarryZ2.m_bNormalStop)
                        {
                            double PktX, PktY, PktZ;
                            GetTrayPocketPos(SiloIndex, IsUp, g_TrayWorkPocket[SiloIndex], out PktX, out PktY, out PktZ);
                            CarryZ2.MoveAbsPosBaseAuto(PktZ);
                            g_TrayWork[SiloIndex] = AutoStep_TrayWork.Step5;
                        }
                    }
                    break;

                case AutoStep_TrayWork.Step5:       //夹爪闭合取料
                    {
                        if (CarryZ2.m_bNormalStop && SiloWorkTimeArry[SiloIndex].DelayS(0.2))
                        {
                            //TODO(审核点4)：夹爪闭合取料位置 —— 示教后填入（ShellOpenPos 为张开位）
                            Gripper.MoveAbsPosBaseAuto(ShellGripClosePos);
                            g_TrayWork[SiloIndex] = AutoStep_TrayWork.Step6;
                        }
                    }
                    break;

                case AutoStep_TrayWork.Step6:       //夹紧延时后提升
                    {
                        if (Gripper.m_bNormalStop && SiloWorkTimeArry[SiloIndex].DelayS(0.3))
                        {
                            CarryZ2.MoveAbsPosBaseAuto(AStaionPos.GripLeftWaitZ);
                            g_TrayWork[SiloIndex] = AutoStep_TrayWork.Step7;
                        }
                    }
                    break;

                case AutoStep_TrayWork.Step7:       //移动到扫码位
                    {
                        if (CarryZ2.m_bNormalStop && ScanX.m_bNormalStop && ScanY.m_bNormalStop)
                        {
                            ScanX.MoveAbsPosBaseAuto(ShellScanX);       //TODO(审核点5)：扫码枪示教位
                            ScanY.MoveAbsPosBaseAuto(ShellScanY);
                            g_TrayWork[SiloIndex] = AutoStep_TrayWork.Step8;
                        }
                    }
                    break;

                case AutoStep_TrayWork.Step8:       //触发扫码
                    {
                        if (ScanX.m_bNormalStop && ScanY.m_bNormalStop && SiloWorkTimeArry[SiloIndex].DelayS(0.2))
                        {
                            MainData.FeedScanner.ScannerDone = false;
                            MainData.FeedScanner.ScannerOK = false;
                            MainData.FeedScanner.SoftTrigger();
                            g_TrayWork[SiloIndex] = AutoStep_TrayWork.Step9;
                        }
                    }
                    break;

                case AutoStep_TrayWork.Step9:       //等待扫码结果
                    {
                        if (!MainData.FeedScanner.ScannerDone) break;

                        if (MainData.FeedScanner.ScannerOK && MainData.FeedScanner.OutCodeNum > 0)
                        {
                            //码号绑定到 A1 号穴位（产品全生命周期身份）
                            TableA[1].Code = MainData.FeedScanner.OutCodeStr[0];
                            g_TrayWorkScanRetry[SiloIndex] = 0;
                            g_TrayWork[SiloIndex] = AutoStep_TrayWork.Step10;
                        }
                        else
                        {
                            g_TrayWorkScanRetry[SiloIndex]++;
                            if (g_TrayWorkScanRetry[SiloIndex] >= ScanRetryLimit)
                            {
                                AlarmManager.AddAlarm($"料仓【{SiloIndex}】穴位【{g_TrayWorkPocket[SiloIndex]}】连续扫码失败{ScanRetryLimit}次", level: 1, "供料模块");
                                g_TrayWork[SiloIndex] = AutoStep_TrayWork.Done;     //扫码连续失败：终止本盘流程，等人工处理
                            }
                            else
                            {
                                g_TrayWork[SiloIndex] = AutoStep_TrayWork.Step8;    //重试
                            }
                        }
                    }
                    break;

                case AutoStep_TrayWork.Step10:      //取料后拍照（追溯/确认）
                    {
                        //TODO(审核点6)：调用相机拍照；v1 直接放行。
                        if (SiloWorkTimeArry[SiloIndex].DelayS(0.2))
                        {
                            g_TrayWork[SiloIndex] = AutoStep_TrayWork.Step11;
                        }
                    }
                    break;

                case AutoStep_TrayWork.Step11:      //移动到A1放料位
                    {
                        if (CarryX.m_bNormalStop && CarryY.m_bNormalStop && CarryZ2.m_bNormalStop)
                        {
                            CarryX.MoveAbsPosBaseAuto(AStaionPos.A1Feed.ShellPutX);
                            CarryY.MoveAbsPosBaseAuto(AStaionPos.A1Feed.ShellPutY);
                            CarryZ2.MoveAbsPosBaseAuto(AStaionPos.A1Feed.ShellPutZ);
                            g_TrayWork[SiloIndex] = AutoStep_TrayWork.Step12;
                        }
                    }
                    break;

                case AutoStep_TrayWork.Step12:      //夹爪打开放料，提升
                    {
                        if (CarryZ2.m_bNormalStop && SiloWorkTimeArry[SiloIndex].DelayS(0.2))
                        {
                            Gripper.MoveAbsPosBaseAuto(AStaionPos.A1Feed.ShellOpenPos);
                            g_TrayWork[SiloIndex] = AutoStep_TrayWork.Step13;
                        }
                    }
                    break;

                case AutoStep_TrayWork.Step13:
                    {
                        if (Gripper.m_bNormalStop && SiloWorkTimeArry[SiloIndex].DelayS(0.3))
                        {
                            CarryZ2.MoveAbsPosBaseAuto(AStaionPos.GripLeftWaitZ);
                            g_TrayWork[SiloIndex] = AutoStep_TrayWork.Step14;
                        }
                    }
                    break;

                case AutoStep_TrayWork.Step14:      //本穴位完成 → 下一穴位
                    {
                        if (CarryZ2.m_bNormalStop)
                        {
                            g_TrayWorkPocket[SiloIndex]++;
                            g_TrayWork[SiloIndex] = AutoStep_TrayWork.Step1;
                        }
                    }
                    break;

            }
        }

        /// <summary>
        /// 获取载板上指定穴位的取料坐标。
        /// TODO(审核点7)：穴位坐标应从盘参数(TraySetPara 行列间距)按 PocketIndex 计算，
        /// v1 先返回占位坐标(0,0,0)，接入盘参数后替换本函数。
        /// </summary>
        private static bool GetTrayPocketPos(int SiloIndex, bool IsUp, int PocketIndex, out double X, out double Y, out double Z)
        {
            X = 0; Y = 0; Z = 0;
            if (PocketIndex < 0 || PocketIndex >= TrayPocketCount) return false;

            //TODO(审核点7)：按盘参数计算第 PocketIndex 个穴位坐标（X/Y/Z）
            return true;
        }

        #endregion

        #region ================= 5、步骤枚举与复位 =================

        /// <summary>料仓取料工作并行流程步骤。</summary>
        public enum AutoStep_SiloWork
        {
            None = -1,
            Step0 = 0,    
            Step1 ,         
            Step2 ,         
            Step3 ,         
            Step4 ,    
            Step5 ,    
            Step6 ,    
            Step7 ,    
            Step8 ,    
            
            Step10, Step11, Step12, Step13, Step14,     //上盘工作
            Step20, Step21, Step22, Step23, Step24, Step25, Step26, Step27, Step28,   //下盘工作（等上盘让位+顶升气缸）
        }

        /// <summary>载板取料扫码拍照子流程步骤。</summary>
        public enum AutoStep_TrayWork
        {
            Done=-2,
            None = -1,
            Step0 = 0,      //载板就绪判断
            Step1,          //穴位循环门控
            Step2,          //移动到穴位上方
            Step3,          //拍照定位
            Step4,          //Z2下探取料
            Step5,          //夹爪闭合
            Step6,          //提升
            Step7,          //移动到扫码位
            Step8,          //触发扫码
            Step9,          //等待扫码结果
            Step10,         //取料后拍照
            Step11,         //移动到A1放料位
            Step12,         //放料
            Step13,         //提升
            Step14,         //穴位完成
        }

        /// <summary>
        /// 复位本模块步骤变量（回零/清料时由 ResetAutoStep 调用）。
        /// 工作流程回到 Step0 空闲，只根据 Memory 料盘标志决定是否工作。
        /// </summary>
        public static void Logic_ResetSignal_SiloWork()
        {
            for (int i = 0; i < 4; i++)
            {
                g_AutoSiloWork[i] = AutoStep_SiloWork.Step0;
                g_TrayWork[i] = AutoStep_TrayWork.None;
                g_TrayWorkPocket[i] = 0;
                g_TrayWorkScanRetry[i] = 0;
            }
        }

        #endregion




        #region ================= 6、占位示教参数（审核后接入参数界面） =================

        /// <summary>TODO(审核点4)：外壳夹爪闭合取料位置。</summary>
        public const double ShellGripClosePos = 0;
        /// <summary>TODO(审核点5)：扫码枪扫码位 X / Y。</summary>
        public const double ShellScanX = 0;
        public const double ShellScanY = 0;

        #endregion

    }
}
