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
        //   搬运：LeftCarryX / LeftCarryY      扫码：LeftScanX / LeftScanY 两轴带着扫码枪走动 + MainData.FeedScanner
        //         （扫码是「枪动、料不动」：搬运停住不动，由枪轴走到每件料的扫码位）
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
    
            StepDone=-2, 
            None=-1,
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
            Step44,
           
            Step50,
            Step60,

            Step70,
            Step71,

        }
        public static AutoTrayPickMainStep g_AutoTrayPickStep = AutoTrayPickMainStep.None;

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
        public const int TrayDownStageDone = 90;                              // 下相机子流程：本件料已拍完（主流程读走后复位）
        public const int TrayRejectStageDone = 90;                            // 抛料子流程：本件料已抛完（主流程读走后复位）

        public static int g_CurRejectMat = 0;                                 // 当前抛料的料
        public static int g_TrayRejectStage = 0;                              // 抛料子步骤

        // 子流程只往这里写"结果"，判定/抛料由主流程统一做（见 JudgeTrayResult）
        public static bool[] g_TrayScanOKFlag = new bool[3];                  // 扫码结果（子流程输出）
        public static bool[] g_TrayDownPhotoOKFlag = new bool[3];             // 下相机结果（子流程输出）
        public static bool[] g_TrayRejectFlag = new bool[3];                  // 主流程判定：这件要抛料
        public static bool[] g_TrayResultOKFlag = new bool[3];                // 主流程判定：这件 OK，结果已输出
        public static bool g_TrayResultJudged = false;                        // 本拍结果是否已判定过（每拍只判一次）
        public static bool g_TraySetBrokenAlarmed = false;                    // 本拍"缺件报警"只报一次，防止报警风暴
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
                            if (IsTrayReady(ShellSiloIndex) &&!Memory.AShellGapHaveMat)
                            {
                                g_AutoTrayPickStep = AutoTrayPickMainStep.Step10;  //外壳拍照
                            }
                            else if (IsTrayReady(LensSiloIndex)&& !Memory.AG2TipHaveMat && !Memory.AG3TipHaveMat)
                            {
                                g_AutoTrayPickStep = AutoTrayPickMainStep.Step12;  //G2G3拍照
                            }
                        }
                    }
                    break;
   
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

                #region  开始扫码（三件料取完 → 逐件扫码；写法同取料：子流程置 Done，主流程换下一件）
                case AutoTrayPickMainStep.Step40:   //扫码准备：三个头都已在等待高度，搬运停住不动，等枪轴复位状态
                    {
                        if (!AllCarryAxisStop() || !ScanAxisStop()) break;
                        //扫码枪装在 LeftScanX / LeftScanY 两轴上：枪动、料不动
                        //（枪直接走到每件料的扫码位，见 TrayPickScan 的 Step0，不需要先回待机位）
                        TrayPickTimer.ReSet();

                        g_CurScanMat = (int)TrayMat.Shell;
                        g_TrayScanStage = 0;
                        g_AutoTrayPickStep = AutoTrayPickMainStep.Step41;
                    }
                    break;
                case AutoTrayPickMainStep.Step41:   //外壳扫码（没取到 / 已经扫过的料跳过）
                    {
                        if (!MatHave((int)TrayMat.Shell) || g_TrayScanOKFlag[(int)TrayMat.Shell])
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
                case AutoTrayPickMainStep.Step42:   //G2 扫码（没取到 / 已经扫过的料跳过）
                    {
                        if (!MatHave((int)TrayMat.G2) || g_TrayScanOKFlag[(int)TrayMat.G2])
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
                        if (MatHave((int)TrayMat.G3) && !g_TrayScanOKFlag[(int)TrayMat.G3])
                        {
                            TrayPickScan(TrayMat.G3);
                            if (g_TrayScanStage != TrayScanStageDone) break;
                            g_TrayScanStage = 0;
                        }
                        //码号落日志（g_TrayCode[0]=外壳 [1]=G2 [2]=G3，空串代表这次没扫到）
                        Logger.GetInstance().Info(
                            $"Tray取料扫码完成  外壳:{TrayCodeText(TrayMat.Shell)}  G2:{TrayCodeText(TrayMat.G2)}  G3:{TrayCodeText(TrayMat.G3)}");
                        g_AutoTrayPickStep = AutoTrayPickMainStep.Step44;
                    }
                    break;
                case AutoTrayPickMainStep.Step44:                    //G3 扫码 → 扫码结束，转下相机
                    {
                        g_CurDownPhotoMat = (int)TrayMat.Shell;      //扫码完了 → 依次到下相机拍照
                        g_TrayDownStage = 0;
                        g_AutoTrayPickStep = AutoTrayPickMainStep.Step50;
                    }
                    break;
                #endregion

                //----------------------------------------------------------------------------------------------------
                #region 8、依次到下方相机拍照（外壳 / G2 / G3 各用各的算法）（逐件调用 TrayDownPhotoStep，用法同 TrayPhotoStep）
                case AutoTrayPickMainStep.Step50:
                    {
                        if (g_CurDownPhotoMat > (int)TrayMat.G3)
                        {
                            g_CurRejectMat = (int)TrayMat.Shell;        //拍完 → 交给 StepReject 统一判定 + 抛料
                            g_TrayRejectStage = 0;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step60;
                            break;
                        }
                        if (!MatHave(g_CurDownPhotoMat))
                        {
                            g_CurDownPhotoMat++;                        //这件没取到，不用拍
                            g_TrayDownStage = 0;
                            break;
                        }

                        TrayMat mat = (TrayMat)g_CurDownPhotoMat;
                        TrayDownPhotoStep(mat);                     //本件料：XY → Z 拍照高度 → 触发下相机 → 收结果
                        if (g_TrayDownStage == TrayDownStageDone)   //本件拍完 → 复位子流程，换下一件
                        {
                            g_TrayDownStage = 0;
                            g_CurDownPhotoMat++;
                        }
                    }
                    break;
                #endregion

                #region 9、判定 + 抛料：主流程统一判定（NG → 抛料；OK → 输出结果，料照常交给 A1）
                case AutoTrayPickMainStep.Step60:
                    {
                        if (!g_TrayResultJudged)                    //扫码 / 下相机都拍完 → 先统一判定一次
                        {
                            JudgeTrayResult();                      //NG 的打个抛料标记，OK 的把结果输出掉
                            g_TrayResultJudged = true;
                        }
                        if (g_CurRejectMat > (int)TrayMat.G3)
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.StepDone;
                            break;
                        }
                        //只抛判定 NG 的那件（外壳只抛外壳；G2/G3 已在 CheckIsNg 里绑成两个都抛）
                        if (!g_TrayRejectFlag[g_CurRejectMat] || !MatHave(g_CurRejectMat))
                        {
                            g_CurRejectMat++;               //判定 OK（结果已输出）或本来就没取到 → 不抛
                            g_TrayRejectStage = 0;
                            break;
                        }

                        TrayRejectStep((TrayMat)g_CurRejectMat);        //本件：到抛料位 → 松料 → 提回等待高度
                        if (g_TrayRejectStage == TrayRejectStageDone)   //本件抛完 → 复位子流程，换下一件
                        {
                            g_TrayRejectStage = 0;
                            g_CurRejectMat++;
                        }
                    }
                    break;
                #endregion

                #region 10、本拍完成：三件齐才交给 A1（外壳 / G2 上转盘，G3 上中转盘、随产品进下料盘）
                case AutoTrayPickMainStep.StepDone:
                    {
                        if (!AllCarryAxisStop()) break;

                        if (!CheckTrayHandOff())                        //凑不成套 → 剩下的料补抛一轮
                        {
                            g_CurRejectMat = (int)TrayMat.Shell;
                            g_TrayRejectStage = 0;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step60;
                            break;
                        }

                        g_AutoTrayPickStep = AutoTrayPickMainStep.Step0;
                    }
                    break;
                #endregion

            }
        }

        #region ================= 4V2、Tray盘取料主流程 V2（抛料后可续取；旧版 Logic_TrayPickMain 保留不动） =================
        // 与旧版的区别（旧版一行没改）：
        //   旧版：一个节拍固定走 拍照→取料→扫码→下相机→判定→抛料→交接，抛完料这一拍就作废；
        //   V2  ：把"缺什么补什么"做成循环，一个节拍可以反复补料，直到三件齐再交接：
        //     ① 有料的绝不重取 —— 取料前判断 MatHave，手里有料就跳过；
        //     ② 扫过码的绝不重扫 —— 扫码前判断 g_TrayScanOKFlag[件]；
        //     ③ 下相机每轮重排队列 —— 只拍"有料且还没有有效结果"的件，新补的料自动进队列，拍过的不重拍；
        //     ④ 抛完料复位该件全部绑定状态 —— 有料标志 / 码号 / 扫码结果 / 下相机结果 / 判定结果 / 取料角度，
        //        然后回 StepCheck 把缺的这件重新拍照、重新取料，旧的两件结果原样保留。
        //   交接：外壳 + G2 + G3 三件齐且都判定 OK → 置 AFeedTipPutReady 交给 A1
        //        （外壳 / G2 上转盘组装，G3 上中转盘，最后随产品一起放进下料盘穴位）。
        // 说明：子流程（TrayPhotoStep / TrayPickStep / TrayPickScan / TrayDownPhotoStep / TrayRejectStep）与旧版共用。

        /// <summary>V2 取料主流程步骤</summary>
        public enum AutoTrayPickV2Step
        {
            StepCheck = 0,      // 决策：三件齐就交接；缺料就补料；都齐了就扫码→下相机→判定
            StepPhotoShell,     // 外壳拍照（一次只拍一件：算下一个 Init 穴位）
            StepPhotoLens,      // 镜头拍照（一次拍两个基准点：同时算出 G2 / G3 的位置）
            StepPickShell,      // 取外壳（夹爪）
            StepPickG2,         // 取 G2（Z3 吸头）
            StepPickG3,         // 取 G3（Z4 吸头）
            StepScan,           // 逐件扫码（跳没料 / 已扫过）
            StepDownPhoto,      // 逐件下相机（跳没料 / 已拍过，队列每轮重排）
            StepJudge,          // 统一判定：OK → 输出结果；NG → 报警 + 打抛料标记
            StepReject,         // 抛料（只抛标记的件）+ 抛完复位该件绑定状态
            StepHandOff,        // 三件齐 → 通知 A1 上料
            StepWaitA1,         // 等 A1 上完料（TableA[1] 有产品）→ 清手上状态，进下一拍
            StepEnd,            // 缺件且料盘已无可用穴位：报警后停住等人工，换盘后自动续跑
        }
        public static AutoTrayPickV2Step g_TrayPickV2Step = AutoTrayPickV2Step.StepCheck;

        public static bool[] g_TrayJudgedFlag = new bool[3];   // 该件是否已判定过（抛料后单件复位，新料重新判）
        public static int g_V2Mat = 0;                          // V2 通用件游标（扫码 / 下相机 / 抛料共用）
        public static bool g_V2EndAlarmed = false;              // StepEnd 报警只报一次
        public static bool g_V2LensPosReady = false;            // 镜头这一组位置是否已拍好（G2/G3 共用一次拍照的结果）

        /// <summary>
        /// 取料主流程 V2：可续取版本（抛料后不会把这一拍废掉，而是把缺的那件补回来）。
        /// </summary>
        public static void Logic_TrayPickMainV2()
        {
            if (Logic.MachinePauseFlag) return;

            switch (g_TrayPickV2Step)
            {
                #region 1、决策：三件齐 → 交接；缺料 → 补料；都齐 → 扫码 / 下相机 / 判定
                case AutoTrayPickV2Step.StepCheck:
                    {
                        if (!AllCarryAxisStop()) break;

                        // ① 三件齐 + 每件都判定 OK → 交给 A1
                        if (IsSetComplete())
                        {
                            g_TrayPickV2Step = AutoTrayPickV2Step.StepHandOff;
                            break;
                        }

                        // ② 缺外壳 → 外壳盘还有料就重新拍照取料（有料就不进来）
                        if (!Memory.AShellGapHaveMat)
                        {
                            if (IsTrayReady(ShellSiloIndex))
                            {
                                g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step0;
                                g_TrayPickV2Step = AutoTrayPickV2Step.StepPhotoShell;
                                break;
                            }
                            if (IsTrayChanging(ShellSiloIndex)) break;      //本盘已取空/正在换盘 → 安静等新盘，不报警
                            StopForMissingMat("外壳盘已无可用穴位，缺外壳无法成套，需换盘/人工处理");
                            break;
                        }

                        // ③ 缺 G2 或 G3（绑定，一般两个一起缺）→ 没拍位置就先拍，位置有了就直接取
                        if (!Memory.AG2TipHaveMat || !Memory.AG3TipHaveMat)
                        {
                            //镜头盘已经换过（取空退盘 / 新盘上来）→ 上一组拍照位置作废，必须按新盘重新拍
                            if (g_V2LensPosReady && !IsTrayReady(LensSiloIndex)) g_V2LensPosReady = false;

                            if (!g_V2LensPosReady)              //这一组镜头位置还没拍 → 先拍照
                            {
                                if (IsTrayReady(LensSiloIndex))
                                {
                                    g_AutoLensTrayPhoto = AutoLensTrayPhoto.Step0;
                                    g_TrayPickV2Step = AutoTrayPickV2Step.StepPhotoLens;
                                    break;
                                }
                                if (IsTrayChanging(LensSiloIndex)) break;       //本盘已取空/正在换盘 → 安静等新盘，不报警
                                StopForMissingMat("镜头盘已无可用穴位，缺 G2/G3 无法成套，需换盘/人工处理");
                                break;
                            }
                            //位置已经拍好 → 直接取缺的那件（G2 先、G3 后）
                            g_TrayPickStage = 0;
                            g_TrayPickV2Step = !Memory.AG2TipHaveMat
                                ? AutoTrayPickV2Step.StepPickG2
                                : AutoTrayPickV2Step.StepPickG3;
                            break;
                        }

                        // ④ 三件都在手上了 → 依次：扫码（跳已扫）→ 下相机（跳已拍）→ 判定
                        if (HasUnscannedMat())
                        {
                            g_V2Mat = 0;
                            g_TrayScanStage = 0;
                            g_TrayPickV2Step = AutoTrayPickV2Step.StepScan;
                            break;
                        }
                        if (HasUnphotoMat())
                        {
                            g_V2Mat = 0;
                            g_TrayDownStage = 0;
                            g_TrayPickV2Step = AutoTrayPickV2Step.StepDownPhoto;
                            break;
                        }
                        g_TrayPickV2Step = AutoTrayPickV2Step.StepJudge;
                    }
                    break;
                #endregion

                #region 2、拍照定位（缺哪件拍哪件；子流程内部自己找下一个穴位，拍不到会换穴位/报无料）
                case AutoTrayPickV2Step.StepPhotoShell:
                    {
                        TrayPhotoStep(TrayMat.Shell, IsLens: false);
                        if (g_AutoLensTrayPhoto == AutoLensTrayPhoto.StepDone)
                        {
                            //记下这次拍的穴位号（取完料要按这个穴位回写 Done）
                            g_TrayPocket[(int)TrayMat.Shell] = GetTrayPara(TrayMat.Shell).WrokingMatCount;
                            g_TrayPickStage = 0;
                            g_TrayPickV2Step = AutoTrayPickV2Step.StepPickShell;
                            break;
                        }
                        if (g_AutoLensTrayPhoto == AutoLensTrayPhoto.StepAllNgDone)
                        {
                            SetTrayWorkdong(ShellSiloIndex);            //本盘该料已取不到 → 退盘
                            StopForMissingMat("外壳盘已无可用穴位，缺外壳无法成套，需换盘/人工处理");
                        }
                    }
                    break;
                case AutoTrayPickV2Step.StepPhotoLens:
                    {
                        //一次调用拍两个基准点：基准点0 = G2 的穴位，基准点1 = G3 的穴位
                        TrayPhotoStep(TrayMat.G2, IsLens: true);
                        if (g_AutoLensTrayPhoto == AutoLensTrayPhoto.StepDone)
                        {
                            //记下这一组穴位号：G2/G3 一次拍照算两个基准点，取完后都按这个穴位回写 Done
                            int lensPocket = GetTrayPara(TrayMat.G2).WrokingMatCount;
                            g_TrayPocket[(int)TrayMat.G2] = lensPocket;
                            g_TrayPocket[(int)TrayMat.G3] = lensPocket;
                            g_V2LensPosReady = true;                            //这一组位置有效，接下来取 G2 / G3 都用它
                            g_TrayPickStage = 0;
                            g_TrayPickV2Step = AutoTrayPickV2Step.StepCheck;
                            break;
                        }
                        if (g_AutoLensTrayPhoto == AutoLensTrayPhoto.StepAllNgDone)
                        {
                            SetTrayWorkdong(LensSiloIndex);
                            StopForMissingMat("镜头盘已无可用穴位，缺 G2/G3 无法成套，需换盘/人工处理");
                        }
                    }
                    break;
                #endregion

                #region 3、取料（有料的直接跳过，绝不重取）
                case AutoTrayPickV2Step.StepPickShell:
                    {
                        TrayPickStep(TrayMat.Shell);
                        if (g_TrayPickStage == TrayPickStageDone)
                        {
                            g_TrayPickStage = 0;
                            Memory.AShellGapHaveMat = true;
                            OnPickedV2(TrayMat.Shell);          //穴位置Done；整盘取空 → 该仓置 workDone
                            g_TrayPickV2Step = AutoTrayPickV2Step.StepCheck;
                        }
                    }
                    break;
                case AutoTrayPickV2Step.StepPickG2:
                    {
                        TrayPickStep(TrayMat.G2);
                        if (g_TrayPickStage == TrayPickStageDone)
                        {
                            g_TrayPickStage = 0;
                            Memory.AG2TipHaveMat = true;
                            OnPickedV2(TrayMat.G2);             //穴位置Done；整盘取空 → 该仓置 workDone
                            g_TrayPickV2Step = AutoTrayPickV2Step.StepCheck;
                        }
                    }
                    break;
                case AutoTrayPickV2Step.StepPickG3:
                    {
                        TrayPickStep(TrayMat.G3);
                        if (g_TrayPickStage == TrayPickStageDone)
                        {
                            g_TrayPickStage = 0;
                            Memory.AG3TipHaveMat = true;
                            OnPickedV2(TrayMat.G3);             //穴位置Done；整盘取空 → 该仓置 workDone
                            g_V2LensPosReady = false;           //一组镜头都取完了，这组拍照位置用完作废
                            g_TrayPickV2Step = AutoTrayPickV2Step.StepCheck;
                        }
                    }
                    break;
                #endregion

                #region 4、逐件扫码（没料 / 已经扫到过码的件直接跳过）
                case AutoTrayPickV2Step.StepScan:
                    {
                        if (g_V2Mat > (int)TrayMat.G3)
                        {
                            Logger.GetInstance().Info(
                                $"Tray取料扫码完成  外壳:{TrayCodeText(TrayMat.Shell)}  G2:{TrayCodeText(TrayMat.G2)}  G3:{TrayCodeText(TrayMat.G3)}");
                            g_V2Mat = 0;
                            g_TrayPickV2Step = AutoTrayPickV2Step.StepCheck;
                            break;
                        }
                        if (!MatHave(g_V2Mat) || g_TrayScanOKFlag[g_V2Mat])
                        {
                            g_TrayScanStage = 0;            //这件没料 / 已经扫过 → 不重复扫
                            g_V2Mat++;
                            break;
                        }
                        TrayPickScan((TrayMat)g_V2Mat);
                        if (g_TrayScanStage == TrayScanStageDone)
                        {
                            g_TrayScanStage = 0;
                            g_V2Mat++;
                        }
                    }
                    break;
                #endregion

                #region 5、逐件下相机（队列每轮重排：只拍"有料且还没有有效结果"的件）
                case AutoTrayPickV2Step.StepDownPhoto:
                    {
                        if (g_V2Mat > (int)TrayMat.G3)
                        {
                            g_V2Mat = 0;
                            g_TrayPickV2Step = AutoTrayPickV2Step.StepCheck;
                            break;
                        }
                        if (!MatHave(g_V2Mat) || g_TrayDownPhotoOKFlag[g_V2Mat])
                        {
                            g_TrayDownStage = 0;            //这件没料 / 已经拍好 → 不重复拍
                            g_V2Mat++;
                            break;
                        }
                        TrayDownPhotoStep((TrayMat)g_V2Mat);
                        if (g_TrayDownStage == TrayDownStageDone)
                        {
                            g_TrayDownStage = 0;
                            g_V2Mat++;
                        }
                    }
                    break;
                #endregion

                #region 6、统一判定（只判"有料且还没判过"的件；OK → 输出结果；NG → 报警 + 打抛料标记）
                case AutoTrayPickV2Step.StepJudge:
                    {
                        JudgeTrayResultV2();
                        g_V2Mat = 0;
                        g_TrayRejectStage = 0;
                        g_TrayPickV2Step = AutoTrayPickV2Step.StepReject;
                    }
                    break;
                #endregion

                #region 7、抛料（只抛标记的件；抛完复位该件全部绑定状态，回决策去补这件）
                case AutoTrayPickV2Step.StepReject:
                    {
                        if (g_V2Mat > (int)TrayMat.G3)
                        {
                            g_V2Mat = 0;
                            g_TrayPickV2Step = AutoTrayPickV2Step.StepCheck;
                            break;
                        }
                        if (!g_TrayRejectFlag[g_V2Mat] || !MatHave(g_V2Mat))
                        {
                            g_TrayRejectStage = 0;
                            g_V2Mat++;                      //这件判定 OK（结果已输出）或本来就没料 → 不抛
                            break;
                        }
                        TrayRejectStep((TrayMat)g_V2Mat);
                        if (g_TrayRejectStage == TrayRejectStageDone)
                        {
                            g_TrayRejectStage = 0;
                            ResetMatStatusAfterReject((TrayMat)g_V2Mat);    //复位这件绑定的所有状态
                            g_V2Mat++;
                        }
                    }
                    break;
                #endregion

                #region 8、交接 + 等 A1 取走
                case AutoTrayPickV2Step.StepHandOff:
                    {
                        if (!AllCarryAxisStop()) break;
                        if (TableA[1].Status != PocketEmpty) break;   //A1 穴位上还有产品 → 等它腾出来再交

                        Memory.AFeedTipPutReady = true;      //三件齐且都 OK → 交给 A1（外壳/G2 上转盘，G3 上中转盘）
                        Logger.GetInstance().Info(
                            $"Tray取料成套完成，通知A1上料  外壳:{TrayCodeText(TrayMat.Shell)}  G2:{TrayCodeText(TrayMat.G2)}  G3:{TrayCodeText(TrayMat.G3)}");
                        g_TrayPickV2Step = AutoTrayPickV2Step.StepWaitA1;
                    }
                    break;
                case AutoTrayPickV2Step.StepWaitA1:
                    {
                        //A1 把这一套料放完（Step20 置 BaseLoaded，穴位变非空）→ 清手上状态，开下一拍
                        if (TableA[1].Status == PocketEmpty) break;

                        ResetAllMatStatus();
                        Memory.AFeedTipPutReady = false;
                        g_V2Mat = 0;
                        g_TrayPickV2Step = AutoTrayPickV2Step.StepCheck;
                    }
                    break;
                #endregion

                #region 9、缺件停机点：报警后停住，人工换盘后自动续跑
                case AutoTrayPickV2Step.StepEnd:
                    {
                        if (!AllCarryAxisStop()) break;
                        if (MissingTrayReadyAgain())             //人工换盘后，缺的这件盘又就绪 → 自动续跑
                        {
                            g_V2EndAlarmed = false;
                            g_TrayPickV2Step = AutoTrayPickV2Step.StepCheck;
                        }
                    }
                    break;
                #endregion
            }
        }

        /// <summary>三件齐且每件都判定 OK（可以交给 A1）</summary>
        private static bool IsSetComplete()
        {
            for (int i = 0; i <= (int)TrayMat.G3; i++)
            {
                if (!MatHave(i) || !g_TrayResultOKFlag[i]) return false;
            }
            return true;
        }

        /// <summary>还有"手上有料但没扫过码"的件</summary>
        private static bool HasUnscannedMat()
        {
            for (int i = 0; i <= (int)TrayMat.G3; i++)
            {
                if (MatHave(i) && !g_TrayScanOKFlag[i]) return true;
            }
            return false;
        }

        /// <summary>还有"手上有料但下相机没有有效结果"的件（新补的料会落到这里，拍过的不重复拍）</summary>
        private static bool HasUnphotoMat()
        {
            for (int i = 0; i <= (int)TrayMat.G3; i++)
            {
                if (MatHave(i) && !g_TrayDownPhotoOKFlag[i]) return true;
            }
            return false;
        }

        /// <summary>缺的那件料，对应料盘是否已经重新就绪（人工换盘后自动续跑）</summary>
        private static bool MissingTrayReadyAgain()
        {
            if (!Memory.AShellGapHaveMat && IsTrayReady(ShellSiloIndex)) return true;
            if ((!Memory.AG2TipHaveMat || !Memory.AG3TipHaveMat) && IsTrayReady(LensSiloIndex)) return true;
            return false;
        }

        /// <summary>缺件且盘已无料：报警一次并停到 StepEnd</summary>
        private static void StopForMissingMat(string msg)
        {
            if (!g_V2EndAlarmed)
            {
                g_V2EndAlarmed = true;
                AlarmManager.AddAlarm(msg, level: 1, source: "Tray盘取料模块");
            }
            g_TrayPickV2Step = AutoTrayPickV2Step.StepEnd;
        }

        /// <summary>
        /// V2 判定：只判"有料且还没判过"的件（g_TrayJudgedFlag），这样补料后老件不会被重判、结果不会被冲掉。
        ///   OK → 置 g_TrayResultOKFlag + 输出结果（码号留档）；
        ///   NG → 报警 + 打抛料标记（外壳单抛，G2/G3 绑定两个都抛）。
        /// </summary>
        private static void JudgeTrayResultV2()
        {
            for (int i = 0; i <= (int)TrayMat.G3; i++)
            {
                if (!MatHave(i) || g_TrayJudgedFlag[i]) continue;

                TrayMat mat = (TrayMat)i;
                bool scanOK = g_TrayScanOKFlag[i];
                bool photoOK = g_TrayDownPhotoOKFlag[i];
                g_TrayJudgedFlag[i] = true;

                if (scanOK && photoOK)
                {
                    g_TrayResultOKFlag[i] = true;
                    OutputTrayResult(mat);
                }
                else
                {
                    string reason = (!scanOK && !photoOK) ? "扫码NG+下相机NG" : (!scanOK ? "扫码NG" : "下相机NG");
                    AlarmManager.AddAlarm($"{MatName(mat)} 判定NG({reason})", level: 1, source: "Tray盘取料模块");
                    CheckIsNg(mat, reason);
                }
            }

            Logger.GetInstance().Info("Tray取料判定(V2)  "
                + $"外壳:{(g_TrayResultOKFlag[0] ? "OK" : "NG/未判")}  "
                + $"G2:{(g_TrayResultOKFlag[1] ? "OK" : "NG/未判")}  "
                + $"G3:{(g_TrayResultOKFlag[2] ? "OK" : "NG/未判")}");
        }

        /// <summary>
        /// 抛完一件 → 复位这件绑定的所有状态，让下一轮可以干干净净地重新取料：
        ///   有料标志、码号、扫码结果/重试、下相机结果、判定结果、抛料标记、取料角度。
        /// </summary>
        private static void ResetMatStatusAfterReject(TrayMat mat)
        {
            int i = (int)mat;

            ClearHaveMatStatue(mat);        //清有料标志 + 抛料标记（清完 StepCheck 就会去补这件）

            g_TrayCode[i] = "";
            g_TrayScanOKFlag[i] = false;
            g_TrayScanRetry[i] = 0;
            g_TrayDownPhotoOKFlag[i] = false;
            g_TrayResultOKFlag[i] = false;
            g_TrayJudgedFlag[i] = false;
            g_TrayPickR[i] = TrayPickRArry[i];     //取料角度回默认，下次取料重新按默认角度来

            if (mat != TrayMat.Shell) g_V2LensPosReady = false;   //镜头这组拍照位置作废，下一轮重新拍

            Logger.GetInstance().Info($"{MatName(mat)} 抛料后状态已复位，下一轮重新拍照/取料/扫码/下相机");
        }

        /// <summary>交接完成后清手上三件的全部状态（准备下一拍）</summary>
        private static void ResetAllMatStatus()
        {
            Memory.AShellGapHaveMat = false;
            Memory.AG2TipHaveMat = false;
            Memory.AG3TipHaveMat = false;

            for (int i = 0; i <= (int)TrayMat.G3; i++)
            {
                g_TrayCode[i] = "";
                g_TrayScanOKFlag[i] = false;
                g_TrayScanRetry[i] = 0;
                g_TrayDownPhotoOKFlag[i] = false;
                g_TrayRejectFlag[i] = false;
                g_TrayResultOKFlag[i] = false;
                g_TrayJudgedFlag[i] = false;
                g_TrayPickR[i] = TrayPickRArry[i];
            }
            g_TrayResultJudged = false;
            g_TraySetBrokenAlarmed = false;
            g_V2EndAlarmed = false;
            g_V2LensPosReady = false;
        }
        #endregion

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

        /// <summary>该料属于哪个料仓（外壳 = 0 号仓，G2/G3 = 1 号仓）</summary>
        private static int GetSiloIndex(TrayMat mat)
        {
            return mat == TrayMat.Shell ? ShellSiloIndex : LensSiloIndex;
        }

        /// <summary>该料仓是否正在退盘/换盘（工作盘已腾空，或本盘已置 workDone）→ 这时候不该报警，安静等新盘上来</summary>
        private static bool IsTrayChanging(int siloIndex)
        {
            if (Memory.CruWorkingPlate[siloIndex] == 0) return true;      //旧盘已退走，新盘还没到位
            return Memory.CruWorkingWrokDone[siloIndex];                  //本盘已取空，正在走退盘流程
        }

        /// <summary>
        /// 该料盘是否已经取空：剩下的穴位里再没有 Init（可拍可取）的了。
        /// 人工屏蔽（ManualNoMat）、拍照NG（PhotoNg）、已取（Done）都不算还能取。
        /// </summary>
        private static bool IsTrayPickedOut(TrayPara para)
        {
            if (para == null) return true;

            int totalNum = para.FeedTray.RowNo * para.FeedTray.ColNo;
            if (totalNum <= 0) return true;                    //盘参数没配，别在这儿把人卡住
            if (para.WrokingMatCount > totalNum) return true;   //穴位号已经走过整盘

            for (int p = para.WrokingMatCount; p <= totalNum; p++)
            {
                if (para.FeedTray.Status生产盘[p] == (int)LFMapUserControl.LFStatus.Init) return false;
            }
            return true;
        }

        /// <summary>
        /// 取完一件料之后收尾（状态回写）：
        ///   ① 该件所在穴位 → 状态盘置 Done（界面 Tray 盘上该穴位变「完成」，下次拍照也不会再拍它）；
        ///   ② 整盘已取空 → 该料仓置 workDone（Memory.CruWorkingWrokDone），SiloWork 据此走 Step2 退盘 / 换盘。
        /// 说明：WrokingMatCount 在 TrayPhotoStep.Step0 里已经自增过，这里不再加，避免穴位号翻倍。
        /// </summary>
        private static void OnPickedV2(TrayMat mat)
        {
            int i = (int)mat;
            TrayPara para = GetTrayPara(mat);
            int siloIndex = GetSiloIndex(mat);
            if (para == null) return;

            int pocket = g_TrayPocket[i];
            if (pocket < 1 || pocket >= para.FeedTray.Status生产盘.Length) pocket = para.WrokingMatCount;

            if (pocket >= 1 && pocket < para.FeedTray.Status生产盘.Length)
            {
                para.FeedTray.Status生产盘[pocket] = (int)LFMapUserControl.LFStatus.Done;    //该穴位已取走
                Logger.GetInstance().Info($"{MatName(mat)} 取料完成 → 穴位{pocket} 状态置 Done");
            }

            //整盘是否取空，只在这一组料「取完」的那一件上判：
            //  G2 取完时 G3 还要从同一组穴位里取 → 这时不能退盘，等 G3 取完再判
            if (mat != TrayMat.G2 && IsTrayPickedOut(para))
            {
                SetTrayWorkdong(siloIndex);
                Logger.GetInstance().Info(
                    $"{MatName(mat)} 料盘已取空 → {siloIndex}号仓 置 workDone（等退盘/换盘）");
            }
        }
        /// <summary>左搬运全部轴（X/Y/Z2~Z4/夹爪/R3/R4）都停稳</summary>
        private static bool AllCarryAxisStop()
        {
            return MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop&&
                   MainData.LeftCarryZ1.m_bNormalStop && MainData.LeftCarryZ2.m_bNormalStop && MainData.LeftCarryZ3.m_bNormalStop && MainData.LeftCarryZ4.m_bNormalStop
                && MainData.LeftCarryR3.m_bNormalStop && MainData.LeftCarryR4.m_bNormalStop
                && MainData.LeftCarryGripper.m_bNormalStop && MainData.LeftCarryGripperR.m_bNormalStop;
        }

        /// <summary>扫码枪 X/Y 两轴停稳</summary>
        private static bool ScanAxisStop()
        {
            return MainData.LeftScanX.m_bNormalStop && MainData.LeftScanY.m_bNormalStop;
        }

        /// <summary>该料的 X/Y + R 停稳</summary>
        private static bool XYRStop(TrayMat mat)
        {
            YKAxis headR = GetHeadR(mat);
            return MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop && (headR == null || headR.m_bNormalStop);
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

        /// <summary>取料坐标 X = 该料的拍照位（基准点 + 行列表算出的 OutPhotoX）+ 视觉偏差</summary>
        private static double GetPickPosX(TrayMat mat)
        {
            TrayPara para = GetTrayPara(mat);
            int idx = GetBaseIdx(mat);
            if (para == null || idx < 0 || idx >= para.OutPhotoX.Length) return 0;
            //TODO(审核点9)：视觉 OK 后叠加 ResultDX * VisionDirX；v1 直接取拍照位
            return para.OutPhotoX[idx];
        }

        /// <summary>取料坐标 Y = 该料的拍照位（OutPhotoY）+ 视觉偏差</summary>
        private static double GetPickPosY(TrayMat mat)
        {
            TrayPara para = GetTrayPara(mat);
            int idx = GetBaseIdx(mat);
            if (para == null || idx < 0 || idx >= para.OutPhotoY.Length) return 0;
            //TODO(审核点9)：视觉 OK 后叠加 ResultDY * VisionDirY；v1 直接取拍照位
            return para.OutPhotoY[idx];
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

        /// <summary>该料的 R 轴是否停稳（没有 R 轴的料视为停稳）</summary>
        private static bool RStopped(TrayMat mat)
        {
            YKAxis headR = GetHeadR(mat);
            return headR == null || headR.m_bNormalStop;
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

        /// <summary>
        /// 【主流程统一判定】扫码 / 下相机两个子流程只把结果写进 g_TrayScanOKFlag、g_TrayDownPhotoOKFlag，
        /// 判定规则放在这里（每拍只判一次，判完置 g_TrayResultJudged）：
        ///   1) 两项都 OK  → 输出结果（码号 / 下相机坐标留档给 A1 上料用），不抛料，料照常交给 A1；
        ///   2) 任一项 NG   → 报警 + 打抛料标记，随后由 StepReject 抛掉；
        ///   3) 外壳 NG 只抛外壳；G2 / G3 是绑定的一套镜头，任意一个 NG 两个都抛。
        /// </summary>
        private static void JudgeTrayResult()
        {
            for (int i = 0; i <= (int)TrayMat.G3; i++)
            {
                g_TrayRejectFlag[i] = false;
                g_TrayResultOKFlag[i] = false;
                if (!MatHave(i)) continue;                  //这件没取到 → 没有结果可判

                TrayMat mat = (TrayMat)i;
                bool scanOK = g_TrayScanOKFlag[i];
                bool photoOK = g_TrayDownPhotoOKFlag[i];

                if (scanOK && photoOK)
                {
                    g_TrayResultOKFlag[i] = true;           //判定 OK
                    OutputTrayResult(mat);                  //→ 输出结果
                }
                else
                {
                    string reason = (!scanOK && !photoOK) ? "扫码NG+下相机NG" : (!scanOK ? "扫码NG" : "下相机NG");
                    AlarmManager.AddAlarm($"{MatName(mat)} 判定NG({reason})", level: 1, source: "Tray盘取料模块");
                    CheckIsNg(mat, reason);                 //→ 打抛料标记，后面 StepReject 抛掉
                }
            }

            Logger.GetInstance().Info("Tray取料判定完成  "
                + $"外壳:{(g_TrayResultOKFlag[0] ? "OK" : "NG")}  "
                + $"G2:{(g_TrayResultOKFlag[1] ? "OK" : "NG")}  "
                + $"G3:{(g_TrayResultOKFlag[2] ? "OK" : "NG")}");
        }

        /// <summary>
        /// 判定 OK → 输出结果：码号（g_TrayCode）+ 下相机定位结果一起留档，
        /// 供 A1 上料时绑码 / 放料补偿取用（g_TrayResultOKFlag[i] 即"这件结果有效"）。
        /// TODO(审核点12)：A1 上料绑码时从这里取码号写 TableA[1].Code（参考 Logic_AutoA1Load / PocketA1BindCodeExample）。
        /// </summary>
        private static void OutputTrayResult(TrayMat mat)
        {
            int i = (int)mat;
            string code = string.IsNullOrEmpty(g_TrayCode[i]) ? "无" : g_TrayCode[i];
            Logger.GetInstance().Info($"{MatName(mat)} 判定OK → 输出结果  码号:{code}  下相机OK:{g_TrayDownPhotoOKFlag[i]}");
        }

        /// <summary>
        /// 判定 NG → 打抛料标记（只打标记，不在这里动作；动作由 StepReject 里的 TrayRejectStep 做）。
        /// G2 / G3 是绑定的一套镜头：任意一个 NG，另一个也要一起抛（否则装出来的组件不成套）。
        /// </summary>
        private static void CheckIsNg(TrayMat mat, string reason)
        {
            int i = (int)mat;
            g_TrayRejectFlag[i] = true;

            if (mat == TrayMat.G2 || mat == TrayMat.G3)
            {
                g_TrayRejectFlag[(int)TrayMat.G2] = true;
                g_TrayRejectFlag[(int)TrayMat.G3] = true;
            }

            Logger.GetInstance().Info($"{MatName(mat)} 判定NG({reason}) → 本件需抛料"
                + (mat == TrayMat.G2 || mat == TrayMat.G3 ? "，G2/G3 绑定同抛" : ""));
        }

        /// <summary>
        /// 本拍收尾：判定 OK 的料能不能交给 A1 上料。
        /// 【必须三件都有料】外壳 + G2 + G3 一件都不能少：
        ///   - 外壳、G2 参与转盘组装（见 Logic_AutoA1Load Step1~Step10）；
        ///   - G3 不参与转盘组装，但 G2 / G3 是配对的一套，G3 由 A1 放到中转盘（TempATray），
        ///     最终与转盘上做好的产品一起放进下料盘的同一个穴位 —— 少一只 G3，这条产品就配不成套。
        /// 所以：三件齐 → 置 AFeedTipPutReady 交给 A1；
        ///       缺件（有料被判 NG 已抛）→ 手上剩下的料也配不成套，
        ///       报警 + 给剩下的料补打抛料标记，让主流程回 StepReject 再抛一轮，避免流程卡在 StepDone。
        /// 返回 true = 可以往下走（已交接，或手上本来就没料）；false = 需要补抛剩下的料。
        /// </summary>
        private static bool CheckTrayHandOff()
        {
            if (Memory.AShellGapHaveMat && Memory.AG2TipHaveMat && Memory.AG3TipHaveMat)
            {
                Memory.AFeedTipPutReady = true;                 //三件齐 → 交给 A1（外壳/G2 上转盘，G3 上中转盘）
                return true;
            }

            Memory.AFeedTipPutReady = false;
            bool leftover = Memory.AShellGapHaveMat || Memory.AG2TipHaveMat || Memory.AG3TipHaveMat;
            if (!leftover) return true;                          //手上没料（都抛掉了）→ 正常收尾

            if (!g_TraySetBrokenAlarmed)
            {
                g_TraySetBrokenAlarmed = true;
                AlarmManager.AddAlarm("Tray取料本组缺件（NG 料已抛），剩余料配不成套，一并抛掉", level: 1, source: "Tray盘取料模块");
            }
            for (int i = 0; i <= (int)TrayMat.G3; i++) g_TrayRejectFlag[i] = true;
            return false;
        }

        /// <summary>抛完一件：清该料的有料标志，后续 A1 不再等它</summary>
        private static void ClearHaveMatStatue(TrayMat mat)
        {
            int i = (int)mat;
            switch (mat)
            {
                case TrayMat.Shell: Memory.AShellGapHaveMat = false; break;
                case TrayMat.G2: Memory.AG2TipHaveMat = false; break;
                default: Memory.AG3TipHaveMat = false; break;
            }
            g_TrayRejectFlag[i] = false;

            Logger.GetInstance().Info($"{MatName(mat)} 抛料完成  扫码OK:{g_TrayScanOKFlag[i]}  下相机OK:{g_TrayDownPhotoOKFlag[i]}");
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
        public const double PickGripDelay = 0.2;                             // 抓/吸动作后的稳定延时
        public const double MoveStartDelay = 0.2;                            // MoveAbs 后等待轴起速的延时（防止刚发指令就判成已停稳）

        /// <summary>TODO(审核点12)：扫码枪待机位（LeftScanX / LeftScanY 轴坐标）。
        /// 当前流程未用到：扫码时枪直接走到每件料的扫码位；以后若要在扫码前移动搬运，先把枪缩回这里避免撞料。</summary>
        public const double ScanGunX = 0;
        public const double ScanGunY = 0;

        /// <summary>TODO(审核点13)：三件料各自的<b>扫码枪偏移</b>（枪走位 + 料自转一圈，搬运 X/Y 不动）：
        /// 枪实际走到的坐标 = 该料的取料坐标(g_TrayPickX/Y) + 本偏移。
        /// 这样搬运停在哪里都能对准（料的位置随穴位变，偏移不变），示教方法：把料停住 → 手动把枪摇到该料扫码点 → 
        /// 读出枪坐标 - 该料的取料坐标 = 偏移；三件料可以各填各的（不同头的机械偏置不同）。</summary>
        public static readonly double[] ScanMatX = new double[3] { 0, 0, 0 };
        public static readonly double[] ScanMatY = new double[3] { 0, 0, 0 };

        /// <summary>扫码起始角：每件料扫码前先把该料的 R 轴回到这个角，再从它起转一圈（回 0 度）。</summary>
        public const double ScanRotateStartDeg = 0;

        /// <summary>扫码时 R 轴旋转角度：转满一圈让扫码枪找码（R 轴坐标单位 = 度，与转盘 R 轴 MoveRelPosBaseAuto(45) 一致）。</summary>
        public const double ScanRotateDeg = 360;

        /// <summary>R 轴转完一圈后，等扫码枪回最终结果的时间（秒）。</summary>
        public const double ScanResultWait = 0.5;


        /// <summary>TODO(审核点14)：下方相机拍照位（搬运 X/Y + 各头 Z）。</summary>
        public static readonly double[] DownPhotoXArry = new double[3] { 0, 0, 0 };
        public static readonly double[] DownPhotoYArry = new double[3] { 0, 0, 0 };
        public static readonly double[] DownPhotoZArry = new double[3] { 0, 0, 0 };

        /// <summary>TODO(审核点17)：抛料位（搬运 X/Y + 各头抛料高度）。三个料可以填同一个废料盒点，也可以各填各的。</summary>
        public static readonly double[] RejectXArry = new double[3] { 0, 0, 0 };
        public static readonly double[] RejectYArry = new double[3] { 0, 0, 0 };
        public static readonly double[] RejectZArry = new double[3] { 0, 0, 0 };

        /// <summary>抛料时松爪 / 破真空后的稳定延时(s)。</summary>
        public const double RejectDelay = 0.2;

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
                        if (trayPara.FeedTray.Status生产盘[trayPara.WrokingMatCount] != (int)LFMapUserControl.LFStatus.Init)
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
                            trayPara.FeedTray.Status生产盘[trayPara.WrokingMatCount] = (int)LFMapUserControl.LFStatus.PhotoNg;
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
                            trayPara.FeedTray.Status生产盘[trayPara.WrokingMatCount] = (int)LFMapUserControl.LFStatus.PhotoNg;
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
                            //取料坐标 = 该料的拍照位（基准点+行列表算出的 OutPhotoX/Y，以后叠加视觉偏差）
                            //落回 g_TrayPickX/Y：取料、扫码（枪坐标 = 取料坐标 + 枪偏移）都用这一组
                            g_TrayPickX[matIdx] = GetPickPosX(mat);
                            g_TrayPickY[matIdx] = GetPickPosY(mat);
                            MainData.LeftCarryX.MoveAbsPosBaseAuto(g_TrayPickX[matIdx]);
                            MainData.LeftCarryY.MoveAbsPosBaseAuto(g_TrayPickY[matIdx]);
                            if (headR != null) headR.MoveAbsPosBaseAuto(g_TrayPickR[matIdx]);
                            TrayPickTimer.ReSet();
                            g_TrayPickStage = 1;
                        }
                    }
                    break;
                case 1:     //Z 下探到取料高度（= 该料基准点的 PosZ）
                    {
                        if (XYRStop(mat) && headZ.m_bNormalStop)
                        {
                            headZ.MoveAbsPosBaseAuto(GetPickZ(mat));
                            TrayPickTimer.ReSet();
                            g_TrayPickStage = 2;
                        }
                    }
                    break;
                case 2:     //抓 / 吸：外壳电动夹爪夹紧，G2/G3 开真空（Z 停稳并过了起速延时后才动作）
                    {
                        if (headZ.m_bNormalStop && TrayPickTimer.DelayS(MoveStartDelay))
                        {
                            if (mat == TrayMat.Shell)
                            {
                                MainData.LeftCarryGripper.MoveAbsPosBaseAuto(ShellGripClosePos);
                            }
                            else
                            {
                                SetTipVacuum(mat, true);
                            }
                            TrayPickTimer.ReSet();      //抓稳延时从这一刻开始算，供 case3 使用
                            g_TrayPickStage = 3;
                        }
                    }
                    break;
                case 3:     //抓稳延时后 Z 提到该料的等待高度
                    {
                        if (headZ.m_bNormalStop && GripActionDone(mat) && TrayPickTimer.DelayS(PickGripDelay))
                        {
                            headZ.MoveAbsPosBaseAuto(GetWaitZ(mat));
                            g_TrayPickStage = 4;
                        }
                    }
                    break;
                case 4:     //料已提到等待高度 → 本件取完
                    {
                        if (headZ.m_bNormalStop)
                        {
                            OnMatPicked(mat);
                            g_TrayPickStage = TrayPickStageDone;
                        }
                    }
                    break;
            }
        }

        /// <summary>
        /// 扫码子流程（单个料：一次调用只处理 mat 这一件，三件料由主流程循环调用，写法与 TrayPhotoStep / TrayPickStep 一致）:
        /// 机构说明：扫码是「枪走位 + 料自身转一圈」：
        ///           1) 扫码枪装在 LeftScanX / LeftScanY 两轴上 —— 枪走到该料的扫码位（搬运 X/Y/Z 一律不动）；
        ///           2) 该料的 R 轴（外壳 LeftCarryGripperR / G2 LeftCarryR3 / G3 LeftCarryR4）先回起始角，
        ///              再转满 360°，边转边扫（码在料的外圆上，转到对应角度才读得到）；
        ///           3) 扫到码后立刻把 R 停住，再回 0 度，等下一件。
        ///           ScanMatX / ScanMatY 是「枪相对该料的偏移」，枪坐标 = 该料取料坐标 + 偏移。
        /// Step0  枪 X/Y 走到扫码位，同时把该料 R 轴回起始角（0°）
        /// Step1  枪与 R 都停稳 → 触发扫码枪，R 相对转 +360°（边转边扫）
        /// Step2  转圈中：读到码 → Step4
        /// Step3  一圈转完还没读到 → 再给枪 ScanResultWait 秒：读到 → Step4；否则重扫（回 Step0 再来一圈），
        ///        超过 ScanRetryLimit 次记空码（结果 NG）→ Step4
        /// Step4  R 还在转就缓停，停稳后回 0 度
        /// Step5  R 回到 0 度 → 置 g_TrayScanStage = TrayScanStageDone，主流程读走后复位并换下一件
        /// 注意：本函数只"输出结果"（g_TrayScanOKFlag / g_TrayCode），不判定、不抛料——
        ///       判定与抛料由主流程 JudgeTrayResult / StepReject 统一做。
        /// </summary>
        public static void TrayPickScan(TrayMat mat)
        {
            int matIdx = (int)mat;

            //已经扫到过码的料，不再重复扫（重入/回环时直接算本件已完成）
            if (g_TrayScanOKFlag[matIdx] && g_TrayScanStage == 0)
            {
                g_TrayScanStage = TrayScanStageDone;
                return;
            }

            YKAxis headR = GetHeadR(mat);
            switch (g_TrayScanStage)
            {
                case 0:     //枪 X/Y 走到该料的扫码位 + 该料 R 轴回起始角（搬运 X/Y/Z 不动）
                    {
                        if (ScanAxisStop() && RStopped(mat))
                        {
                            //枪坐标 = 该料的取料坐标 + 枪偏移。料的实际位置就是它自己的取料坐标（料还挂在那个头上，Z/R 动不影响 XY），
                            //所以搬运停在哪里都能对准；ScanMatX/Y 里填的是"枪相对该料的偏移"，与穴位无关，示教一次即可。
                            MainData.LeftScanX.MoveAbsPosBaseAuto(g_TrayPickX[matIdx] + ScanMatX[matIdx]);
                            MainData.LeftScanY.MoveAbsPosBaseAuto(g_TrayPickY[matIdx] + ScanMatY[matIdx]);
                            if (headR != null) headR.MoveAbsPosBaseAuto(ScanRotateStartDeg);
                            TrayPickTimer.ReSet();
                            g_TrayScanStage = 1;
                        }
                    }
                    break;
                case 1:     //枪 + R 都到位 → 触发扫码枪，R 开始转一圈（边转边扫）
                    {
                        if (ScanAxisStop() && RStopped(mat) && TrayPickTimer.DelayS(0.2))
                        {
                            if (headR != null)
                            {
                                //转一圈的速度用该轴自己的自动速度（m_SpeedScale）。读码不稳时把该 R 轴速度调慢，别在这里改。
                                if (!headR.MoveRelPosBaseAuto(ScanRotateDeg)) { break; } //轴忙，下一拍再试
                            }
                            MainData.FeedScanner.ScannerDone = false;
                            MainData.FeedScanner.ScannerOK = false;
                            MainData.FeedScanner.SoftTrigger();                         //边转边扫，转一圈内读到就算成功
                            TrayPickTimer.ReSet();
                            g_TrayScanStage = 2;
                        }
                    }
                    break;
                case 2:     //转圈中：读到码就停
                    {
                        if (ScanOK())
                        {
                            g_TrayCode[matIdx] = MainData.FeedScanner.OutCodeStr[0];
                            g_TrayScanRetry[matIdx] = 0;
                            g_TrayScanOKFlag[matIdx] = true;    //输出结果：扫码 OK
                            g_TrayScanStage = 4;                //扫到 → 停 R，回 0 度
                        }
                        else if (TrayPickTimer.DelayS(MoveStartDelay) && RStopped(mat))
                        {
                            TrayPickTimer.ReSet();
                            g_TrayScanStage = 3;                //一圈转完还没读到 → 给枪一点时间回结果
                        }
                    }
                    break;
                case 3:     //一圈转完，等枪的最终结果
                    {
                        if (ScanOK())
                        {
                            g_TrayCode[matIdx] = MainData.FeedScanner.OutCodeStr[0];
                            g_TrayScanRetry[matIdx] = 0;
                            g_TrayScanOKFlag[matIdx] = true;    //输出结果：扫码 OK
                            g_TrayScanStage = 4;
                        }
                        else if (TrayPickTimer.DelayS(ScanResultWait))
                        {
                            g_TrayScanRetry[matIdx]++;
                            if (g_TrayScanRetry[matIdx] < ScanRetryLimit)
                            {
                                g_TrayScanStage = 0;            //重扫：R 回起始角后再转一圈
                            }
                            else
                            {
                                g_TrayCode[matIdx] = "";
                                g_TrayScanOKFlag[matIdx] = false;   //输出结果：扫码 NG（判定/抛料由主流程做）
                                g_TrayScanStage = 4;
                            }
                        }
                    }
                    break;
                case 4:     //R 还在转就缓停，停稳后回 0 度
                    {
                        if (headR != null)
                        {
                            if (!headR.m_bNormalStop)
                            {
                                headR.StopMove();               //缓停（内部等 200ms），下一拍再判停稳
                                break;
                            }
                            headR.MoveAbsPosBaseAuto(ScanRotateStartDeg);
                        }
                        TrayPickTimer.ReSet();
                        g_TrayScanStage = 5;
                    }
                    break;
                case 5:     //R 已回 0 度 → 本件扫完
                    {
                        if (RStopped(mat))
                        {
                            g_TrayScanStage = TrayScanStageDone;
                        }
                    }
                    break;
            }
        }

        /// <summary>
        /// 下相机拍照子流程（单个料：一次调用只处理 mat 这一件，三件料由主流程循环调用，写法与 TrayPhotoStep / TrayPickStep / TrayPickScan 一致）:
        /// 机构说明：下相机固定在机架上，料还挂在各自头上 —— 搬运 X/Y 把料移到相机上方，该料的 Z 下到拍照高度，
        ///           然后切该料自己的算法（ATrayDonwCamDeal.ToolList[料号]）拍照。
        /// Step0  XY 移到下相机上方（Z 保持当前高度）
        /// Step1  XY 到位后 Z 下到拍照高度（DownPhotoZArry）
        /// Step2  Z 停稳 + 拍照延时 → 切相机参数、ResetALgo、SoftTrigger
        /// Step3  等结果：OK / NG 都只写进 g_TrayDownPhotoOKFlag（输出结果）；判定与抛料由主流程统一做
        /// StepDone（g_TrayDownStage = TrayDownStageDone）本件拍完，主流程读走后复位并换下一件
        /// </summary>
        public static void TrayDownPhotoStep(TrayMat mat)
        {
            int matIdx = (int)mat;
            YKAxis headZ = GetHeadZ(mat);

            //该料自己的算法：外壳/G2/G3 各用各的（ToolList[0/1/2]）
            DealPosAlgo tool = null;
            if (MainData.ATrayDonwCamDeal != null && MainData.ATrayDonwCamDeal.ToolList != null
                && matIdx < MainData.ATrayDonwCamDeal.ToolList.Count)
            {
                tool = MainData.ATrayDonwCamDeal.ToolList[matIdx] as DealPosAlgo;
            }

            switch (g_TrayDownStage)
            {
                case 0:     //XY 移到下相机上方（Z 保持当前高度）
                    {
                        if (AllCarryAxisStop())
                        {
                            MainData.LeftCarryX.MoveAbsPosBaseAuto(DownPhotoXArry[matIdx]);
                            MainData.LeftCarryY.MoveAbsPosBaseAuto(DownPhotoYArry[matIdx]);
                            TrayPickTimer.ReSet();
                            g_TrayDownStage = 1;
                        }
                    }
                    break;
                case 1:     //XY 到位后 Z 下到拍照高度
                    {
                        if (XYRStop(mat) && TrayPickTimer.DelayS(MoveStartDelay))
                        {
                            headZ.MoveAbsPosBaseAuto(DownPhotoZArry[matIdx]);
                            TrayPickTimer.ReSet();
                            g_TrayDownStage = 2;
                        }
                    }
                    break;
                case 2:     //Z 停稳 → 触发下相机
                    {
                        if (headZ.m_bNormalStop && TrayPickTimer.DelayS(Para_DelayTime.TipDownPhotoDelayTime))
                        {
                            if (tool == null)
                            {
                                g_TrayDownPhotoOKFlag[matIdx] = false;   //输出结果：没算法 → 本件无有效结果
                                AlarmManager.AddAlarm($"{MatName(mat)} 下相机算法未配置", level: 1, source: "Tray盘取料模块");
                                g_TrayDownStage = TrayDownStageDone;
                                break;
                            }
                            tool.ResetALgo();
                            MainData.SsetSingleCamPara(MainData.ATrayDonwnCam, tool.CamPara);
                            MainData.ATrayDonwnCam.SoftTrigger();
                            TrayPickTimer.ReSet();
                            g_TrayDownStage = 3;
                        }
                    }
                    break;
                case 3:     //等结果
                    {
                        if (tool != null && tool.AlgoDone)
                        {
                            if (tool.AlgoOK)
                            {
                                g_TrayDownPhotoOKFlag[matIdx] = true;    //输出结果：下相机 OK
                                OnDownPhotoOK(mat, tool);                //结果给 A1 放料补偿用
                            }
                            else
                            {
                                g_TrayDownPhotoOKFlag[matIdx] = false;   //输出结果：下相机 NG（判定/抛料由主流程做）
                            }
                            g_TrayDownStage = TrayDownStageDone;
                        }
                    }
                    break;
            }
        }

        /// <summary>
        /// 抛料子流程（单个料：一次调用只处理 mat 这一件，三件料由主流程循环调用，写法与另外几个子流程一致）:
        /// 触发来源：主流程 JudgeTrayResult 判定 NG 后打的 g_TrayRejectFlag（本函数只执行动作，不判定）。
        /// 注意：外壳 NG 只抛外壳；G2 / G3 是绑定的一套镜头，一个 NG 两个都抛（CheckIsNg 里已经把两个都打了标记）。
        /// Step0  Z 先提到该料的等待高度（下相机拍完 Z 在低位，直接横移会撞）
        /// Step1  X/Y 到抛料位上方
        /// Step2  Z 下到抛料高度（RejectZArry）
        /// Step3  松料：外壳张开夹爪，G2 / G3 破真空
        /// Step4  Z 提回等待高度
        /// Step5  清该料的有料标志、记日志 → 置 g_TrayRejectStage = TrayRejectStageDone
        /// </summary>
        public static void TrayRejectStep(TrayMat mat)
        {
            int matIdx = (int)mat;
            YKAxis headZ = GetHeadZ(mat);
            switch (g_TrayRejectStage)
            {
                case 0:     //Z 先提到等待高度
                    {
                        if (headZ.m_bNormalStop && TrayPickTimer.DelayS(MoveStartDelay))
                        {
                            headZ.MoveAbsPosBaseAuto(GetWaitZ(mat));
                            TrayPickTimer.ReSet();
                            g_TrayRejectStage = 1;
                        }
                    }
                    break;
                case 1:     //X/Y 到抛料位上方
                    {
                        if (AllCarryAxisStop() && headZ.m_bNormalStop)
                        {
                            MainData.LeftCarryX.MoveAbsPosBaseAuto(RejectXArry[matIdx]);
                            MainData.LeftCarryY.MoveAbsPosBaseAuto(RejectYArry[matIdx]);
                            TrayPickTimer.ReSet();
                            g_TrayRejectStage = 2;
                        }
                    }
                    break;
                case 2:     //Z 下到抛料高度
                    {
                        if (XYRStop(mat) && headZ.m_bNormalStop && TrayPickTimer.DelayS(MoveStartDelay))
                        {
                            headZ.MoveAbsPosBaseAuto(RejectZArry[matIdx]);
                            TrayPickTimer.ReSet();
                            g_TrayRejectStage = 3;
                        }
                    }
                    break;
                case 3:     //松料：外壳张爪 / G2·G3 破真空
                    {
                        if (headZ.m_bNormalStop && TrayPickTimer.DelayS(MoveStartDelay))
                        {
                            if (mat == TrayMat.Shell)
                            {
                                MainData.LeftCarryGripper.MoveAbsPosBaseAuto(AStaionPos.A1Feed.ShellOpenPos);
                            }
                            else
                            {
                                SetTipVacuum(mat, false);
                            }
                            TrayPickTimer.ReSet();
                            g_TrayRejectStage = 4;
                        }
                    }
                    break;
                case 4:     //松完延时 → Z 提回等待高度
                    {
                        if (GripActionDone(mat) && TrayPickTimer.DelayS(RejectDelay))
                        {
                            headZ.MoveAbsPosBaseAuto(GetWaitZ(mat));
                            TrayPickTimer.ReSet();
                            g_TrayRejectStage = 5;
                        }
                    }
                    break;
                case 5:     //已提起 → 清该料标志，本件抛完
                    {
                        if (headZ.m_bNormalStop)
                        {
                            ClearHaveMatStatue(mat);
                            g_TrayRejectStage = TrayRejectStageDone;
                        }
                    }
                    break;
            }
        }

        /// <summary>扫码枪是否读到码</summary>
        private static bool ScanOK()
        {
            return MainData.FeedScanner.ScannerDone && MainData.FeedScanner.ScannerOK && MainData.FeedScanner.OutCodeNum > 0;
        }

        #region ================= 4L、旧版取料流程（从其它项目拷贝，暂留做参考，未接入本机机构） =================

 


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
        #endregion
    }
}
