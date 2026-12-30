using MotionCardDll.YK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    public static partial class MainProcess
    {
        //本文件有七个自动流程（主流程挂在 AutoRunFuntion 里每拍调用，子流程由主流程按需启动）
        //    主流程①：吸头扫码主流程       Logic_ATipScanMain   外壳/G2/G3 依次扫码
        //    主流程②：Tray盘取料主流程     Logic_TrayPickMain   分配任务：拍照定位取料 → 下相机 → 抛料
        //    子流程③：吸头扫码子流程       Logic_SubTipAscane   R 轴转一圈读码，读不到重试
        //    子流程④：Tray盘拍照子流程     Logic_SubTrayPhoto   上相机拍照 + 视觉定位，算出取料坐标
        //    子流程⑤：Tray盘取料子流程     Logic_SubTrayPick    搬运 XY/R 到位，Z 下探，夹爪/真空取料
        //    子流程⑥：吸头下方相机拍照     Logic_SubTipPhoto    下相机看清料的正反面/位置
        //    子流程⑦：吸头抛料             Logic_SubTipThrow    扫不到码或下相机 NG 的料丢废料盒
        //===== 2026-12-07 整理：补充自动流程注释（仅加注释，未改动任何代码）=====

        /// <summary>TODO(审核点2)：扫码重试上限。</summary>
        public const int ScanRetryLimit = 3;
        public const int ShellSiloIndex = 0;        // 0 号仓 = 外壳仓
        public const int LensSiloIndex = 1;         // 1 号仓 = 镜头仓
   
        /// <summary>取料主流程步骤</summary>

        public static TimeDelay TrayPickTimer { get; set; } = new TimeDelay();
        public static TimeDelay TrayPickPhotoTimer { get; set; } = new TimeDelay();
        public static TimeDelay TrayDownPhotoTimer { get; set; } = new TimeDelay();
        public static TimeDelay TipScannerTimer { get; set; } = new TimeDelay();
        public static TimeDelay TipThrowTimer { get; set; } = new TimeDelay();


        #region ================= ATray盘取料流程 =================
     
        public static bool[] g_TrayJudgedFlag = new bool[3];
        /// <summary>
        /// Tray盘取料主流程：一次只干一件事，按"手上缺什么"分配任务。
        ///   外壳缺口 → 外壳盘拍照 → 取外壳；G2/G3 缺料 → 镜头盘拍照 → 取 G2/G3；
        ///   三件都有料 → 下相机逐件拍 → 全部 OK 置 AFeedTipPutReady，有 NG 就走抛料流程。
        /// 内部各动作都交给子流程（Logic_SubTrayPhoto / Logic_SubTrayPick / Logic_SubTipPhoto / Logic_SubTipThrow）。
        /// </summary>
        public static void Logic_ATrayPickMain()
        {
            if (Logic.MachinePauseFlag) return;

            switch (g_AutoTrayPickStep)
            {
                case AutoTrayPickMainStep.Step0:
                    {
                        //===== 2026-12-29 新增：清料中左取料冻结（不再发起新的取料任务）=====
                        //  A1 不在"有一轮上料在途"时（空闲/停拍），清料后就彻底不取新料；
                        //  A1 本轮上料还没做完（等在 Step1 凑齐三件料、或刚取好的料还没放完）时照常补料，
                        //  否则 A1 永远凑不齐 → 工位不空闲 → 节拍机停转 → 清料死等。
                        if (Logic.MachineStopFlag && !IsA1InLoadRound())
                        {
                            break;
                        }

                        if (!AllCarryAxisStop()) return;

                        if (Memory.AFeedTipPutReady) return;

                        if (Memory.SingleMatFeedDone) return;

                        if (!Memory.AShellGapHaveMat && IsTrayReady(ShellSiloIndex)) //外壳夹爪无料+料仓准备OK
                        {
                            if (g_AutoTipScanMainStep == AutoTipScanMainStep.None || g_AutoTipScanMainStep == AutoTipScanMainStep.StepDone)
                            {
                                g_AutoTipScanMainStep = AutoTipScanMainStep.Step0; //开启扫码步骤
                            }

                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step10;
                        }
                        else if (!Memory.AG2TipHaveMat && !Memory.AG3TipHaveMat && IsTrayReady(LensSiloIndex))//G2镜头和G3镜头吸嘴无料+料仓准备OK
                        {
                            if (g_AutoTipScanMainStep == AutoTipScanMainStep.None || g_AutoTipScanMainStep == AutoTipScanMainStep.StepDone)
                            {
                                g_AutoTipScanMainStep = AutoTipScanMainStep.Step0;//开启扫码步骤
                            }

                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step20;
                        }
                        else if (Memory.AShellGapHaveMat && Memory.AG2TipHaveMat && Memory.AG3TipHaveMat)//开始下方拍照
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step50;
                        }
                    }
                    break;

                #region 1、拍照定位 取料：外壳
                case AutoTrayPickMainStep.Step10:
                    {
                        MotPara.AShellTray.WrokingMatCount++;
                        g_AutoSubATrayPhoto = AutoStepTrayPhoto.Step0;
                        g_AutoTrayPickStep = AutoTrayPickMainStep.Step11;
                    }
                    break;
                case AutoTrayPickMainStep.Step11:   //外壳拍照
                    {
                        int PhotoIndex = MotPara.AShellTray.WrokingMatCount;
                        Logic_SubTrayPhoto(TrayMat.Shell, PhotoIndex);
                        if (g_AutoSubATrayPhoto == AutoStepTrayPhoto.StepDone)
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step15;  //开始取料
                            break;
                        }
                        else if (g_AutoSubATrayPhoto == AutoStepTrayPhoto.StepSingleDone)//单次NG重新计数增减，重新拍照
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step10;
                            break;
                        }
                        if (g_AutoSubATrayPhoto == AutoStepTrayPhoto.StepAllNgDone)
                        {
                            SetTrayWorkdong(ShellSiloIndex);            //本盘取不到料了 → 退盘
                            AlarmManager.AddAlarm($"{MatName(TrayMat.Shell)} 料盘已无可用穴位，本拍取料终止", level: 1, source: "Tray盘取料模块");
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step0;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.Step15:   //外壳取料
                    {
                        if (!Memory.AShellGapHaveMat)
                        {
                            g_AutoSubATrayPick = AutoStepTrayPick.Step0;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step16;
                        }
                    }
                    break;

                case AutoTrayPickMainStep.Step16:
                    {
                        Logic_SubTrayPick(TrayMat.Shell);
                        if (g_AutoSubATrayPick == AutoStepTrayPick.StepDone)
                        {
                            Memory.AShellGapHaveMat = true;
                            OnPickedStatue(TrayMat.Shell);
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step0;   //回到第一步分配任务
                        }
                    }
                    break;
                #endregion

                #region 2、 G2 G3 拍照定位 取料：G2  G3

                case AutoTrayPickMainStep.Step20:
                    {
                        MotPara.ALensTray.WrokingMatCount++;
                        g_AutoSubATrayPhoto = AutoStepTrayPhoto.Step0;
                        g_AutoTrayPickStep = AutoTrayPickMainStep.Step21;
                    }
                    break;
                case AutoTrayPickMainStep.Step21:   //G2拍照
                    {
                        int PhotoIndex = MotPara.ALensTray.WrokingMatCount;
                        Logic_SubTrayPhoto(TrayMat.G2, PhotoIndex);
                        if (g_AutoSubATrayPhoto == AutoStepTrayPhoto.StepDone)
                        {
                            g_AutoSubATrayPhoto = AutoStepTrayPhoto.Step0;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step25;  //G3拍照
                            break;
                        }
                        else if (g_AutoSubATrayPhoto == AutoStepTrayPhoto.StepSingleDone)//单次NG重新计数增减，重新拍照
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step20;
                            break;
                        }
                        if (g_AutoSubATrayPhoto == AutoStepTrayPhoto.StepAllNgDone)
                        {
                            SetTrayWorkdong(LensSiloIndex);            //本盘取不到料了 → 退盘
                            AlarmManager.AddAlarm($"{MatName(TrayMat.G2)} 料盘已无可用穴位，本拍取料终止", level: 1, source: "Tray盘取料模块");
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step0;
                        }
                    }
                    break;

                case AutoTrayPickMainStep.Step25:   //G3拍照
                    {
                        int PhotoIndex = MotPara.ALensTray.WrokingMatCount;
                        Logic_SubTrayPhoto(TrayMat.G3, PhotoIndex);
                        if (g_AutoSubATrayPhoto == AutoStepTrayPhoto.StepDone)
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step30;  //开始取料
                            break;
                        }
                        else if (g_AutoSubATrayPhoto == AutoStepTrayPhoto.StepSingleDone)//单次NG重新计数增减，重新拍照
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step20;  //G2重新拍照
                            break;
                        }
                        if (g_AutoSubATrayPhoto == AutoStepTrayPhoto.StepAllNgDone)
                        {
                            SetTrayWorkdong(LensSiloIndex);            //本盘取不到料了 → 退盘
                            AlarmManager.AddAlarm($"{MatName(TrayMat.G3)} 料盘已无可用穴位，本拍取料终止", level: 1, source: "Tray盘取料模块");
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step0;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.Step30:   //G2取料
                    {
                        if (!Memory.AG2TipHaveMat)
                        {
                            g_AutoSubATrayPick = AutoStepTrayPick.Step0;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step31;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.Step31:
                    {
                        Logic_SubTrayPick(TrayMat.G2);
                        if (g_AutoSubATrayPick == AutoStepTrayPick.StepDone)
                        {
                            Memory.AG2TipHaveMat = true;
                            OnPickedStatue(TrayMat.G2);

                            g_AutoSubATrayPick = AutoStepTrayPick.Step0;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step35;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.Step35:
                    {
                        Logic_SubTrayPick(TrayMat.G3);
                        if (g_AutoSubATrayPick == AutoStepTrayPick.StepDone)
                        {
                            Memory.AG3TipHaveMat = true;
                            OnPickedStatue(TrayMat.G3);
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step0;
                        }
                    }
                    break;

                #endregion

                #region 3、下相机（逐件；每轮重排，只拍有料的）
                case AutoTrayPickMainStep.Step50:
                    {
                        //bool ConditionScaneDone = g_AutoTipScanMainStep == AutoTipScanMainStep.StepDone; //判断扫码结束
                        if (true)
                        {
                            g_AutoSubATipPhoto = AutoStepTipPhoto.Step0;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step51;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.Step51:
                    {
                        Logic_SubTipPhoto(TrayMat.Shell);
                        if (g_AutoSubATipPhoto == AutoStepTipPhoto.StepDone)
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step52;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.Step52:
                    {
                        g_AutoSubATipPhoto = AutoStepTipPhoto.Step0;
                        g_AutoTrayPickStep = AutoTrayPickMainStep.Step53;
                    }
                    break;
                case AutoTrayPickMainStep.Step53:
                    {
                        Logic_SubTipPhoto(TrayMat.G2);
                        if (g_AutoSubATipPhoto == AutoStepTipPhoto.StepDone)
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step54;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.Step54:
                    {
                        g_AutoSubATipPhoto = AutoStepTipPhoto.Step0;
                        g_AutoTrayPickStep = AutoTrayPickMainStep.Step55;
                    }
                    break;
                case AutoTrayPickMainStep.Step55:
                    {
                        Logic_SubTipPhoto(TrayMat.G3);
                        if (g_AutoSubATipPhoto == AutoStepTipPhoto.StepDone)
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step60;
                        }
                    }
                    break;
                #endregion

                case AutoTrayPickMainStep.Step60:
                    {
                        if (Memory.ChckATipStatueOK())
                        {
                            Memory.AFeedTipPutReady = true;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step0;
                        }
                        else
                        {
                            //抛料流程
                            g_AutoTrayPickStep = AutoTrayPickMainStep.TipThrowStep70;
                        }
                    }
                    break;
                #region 4、抛料流程
                case AutoTrayPickMainStep.TipThrowStep70:
                    {
                        if (Memory.ATipStatueArry[(int)TrayMat.Shell] == (int)TipStaute.DownPhotoOK)
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step75;
                            return;
                        }
                        g_AutoTipThrowSubStep = AutoTipThrowSubStep.Step0;
                        g_AutoTrayPickStep = AutoTrayPickMainStep.ShellThrowStep71;

                    }
                    break;
                case AutoTrayPickMainStep.ShellThrowStep71:
                    {
                        Logic_SubTipThrow(TrayMat.Shell);
                        if (g_AutoTipThrowSubStep == AutoTipThrowSubStep.StepDone)
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step75;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.Step75:
                    {
                        if (Memory.ATipStatueArry[(int)TrayMat.G2] == (int)TipStaute.DownPhotoOK && Memory.ATipStatueArry[(int)TrayMat.G3] == (int)TipStaute.DownPhotoOK)
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step0;
                            return;
                        }
                        g_AutoTipThrowSubStep = AutoTipThrowSubStep.Step0;
                        g_AutoTrayPickStep = AutoTrayPickMainStep.G2ThrowStep76;

                    }
                    break;
                case AutoTrayPickMainStep.G2ThrowStep76:
                    {
                        Logic_SubTipThrow(TrayMat.G2);
                        if (g_AutoTipThrowSubStep == AutoTipThrowSubStep.StepDone)
                        {
                            g_AutoTipThrowSubStep = AutoTipThrowSubStep.Step0;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.G3ThrowStep77;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.G3ThrowStep77:
                    {
                        Logic_SubTipThrow(TrayMat.G3);
                        if (g_AutoTipThrowSubStep == AutoTipThrowSubStep.StepDone)
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step0;
                        }
                    }
                    break;
                    #endregion



            }
        }
        /// <summary>
        /// 吸头扫码主流程：按 外壳 → G2 → G3 的顺序，把手上每件还没扫码的料依次扫一遍。
        /// 每件料内部走一遍扫码子流程 Logic_SubTipAscane；全部扫完置 AAllTipScanDone，供取料/抛料流程使用。
        /// 参数页关掉扫码枪（bUseScaneCheck=false）时，直接按"扫码OK"处理，不动作。
        /// </summary>
        public static void Logic_ATipScanMain()
        {

            if (Logic.MachinePauseFlag) return;

            switch (g_AutoTipScanMainStep)
            {
                case AutoTipScanMainStep.Step0:
                    {
                        if (Memory.AAllTipScanDone || Memory.AFeedTipPutReady)
                        {
                            g_AutoTipScanMainStep = AutoTipScanMainStep.StepDone;
                            return;
                        } 
                        if (!Para_System.bUseScaneCheck)//是否启用扫码枪
                        {
                            Memory.AAllTipScanDone = true;
                            Memory.ATipStatueArry[(int)TrayMat.Shell] = (int)TipStaute.ScaneOK;
                            Memory.ATipStatueArry[(int)TrayMat.G2] = (int)TipStaute.ScaneOK;
                            Memory.ATipStatueArry[(int)TrayMat.G3] = (int)TipStaute.ScaneOK;
                            g_AutoTipScanMainStep = AutoTipScanMainStep.StepDone;
                            return;
                        }
                        if (Memory.AShellGapHaveMat)
                        {
                            g_AutoTipScanMainStep = AutoTipScanMainStep.Step1;
                        }
                        else if (Memory.AG2TipHaveMat || Memory.AG3TipHaveMat)
                        {
                            g_AutoTipScanMainStep = AutoTipScanMainStep.Step5;
                        }
                        
                    }
                    break;
                #region 1、 Shell外壳开始扫码
                case AutoTipScanMainStep.Step1:
                    {
                        if (Memory.AShellGapHaveMat)
                        {
                            if (Memory.ATipStatueArry[(int)TrayMat.Shell] == (int)TipStaute.intial)
                            {
                                //开始扫码
                                g_AutoTipScanSubStep = AutoTipScanSubStep.Step0;
                                g_AutoTipScanMainStep = AutoTipScanMainStep.Step2;
                            }
                            else 
                            {

                                g_AutoTipScanMainStep = AutoTipScanMainStep.Step5;
                            }
                        }
                    }
                    break;
                case AutoTipScanMainStep.Step2:
                    {
                        Logic_SubTipAscane(TrayMat.Shell);
                        if (g_AutoTipScanSubStep ==AutoTipScanSubStep.StepDone)
                        {
                            g_AutoTipScanMainStep = AutoTipScanMainStep.Step5;
                        }
                    }
                    break;

                #endregion

                #region  2、G2开始扫码
                case AutoTipScanMainStep.Step5:
                    {
                        if (Memory.AG2TipHaveMat)
                        {
                            if (Memory.ATipStatueArry[(int)TrayMat.G2] == (int)TipStaute.intial)
                            {
                                //开始扫码
                                g_AutoTipScanSubStep = AutoTipScanSubStep.Step0;
                                g_AutoTipScanMainStep = AutoTipScanMainStep.Step6;
                            }
                            else
                            {
                                g_AutoTipScanMainStep = AutoTipScanMainStep.Step10;
                            }

                        }
                    }
                    break;
                case AutoTipScanMainStep.Step6:
                    {
                        Logic_SubTipAscane(TrayMat.G2);
                        if (g_AutoTipScanSubStep == AutoTipScanSubStep.StepDone)
                        {
                            g_AutoTipScanMainStep = AutoTipScanMainStep.Step10;
                        }
                    }
                    break;

                #endregion

                #region  3、G3开始扫码
                case AutoTipScanMainStep.Step10:
                    {
                        if (Memory.AG3TipHaveMat)
                        {
                            if (Memory.ATipStatueArry[(int)TrayMat.G3] == (int)TipStaute.intial)
                            {
                                //开始扫码
                                g_AutoTipScanSubStep = AutoTipScanSubStep.Step0;
                                g_AutoTipScanMainStep = AutoTipScanMainStep.Step11;
                            }
                            else
                            {

                                g_AutoTipScanMainStep = AutoTipScanMainStep.Step20;
                            }

                        }
                    }
                    break;
                case AutoTipScanMainStep.Step11:
                    {
                        Logic_SubTipAscane(TrayMat.G3);
                        if (g_AutoTipScanSubStep == AutoTipScanSubStep.StepDone)
                        {
                            g_AutoTipScanMainStep = AutoTipScanMainStep.Step20;
                        }
                    }
                    break;
                #endregion

                case AutoTipScanMainStep.Step20:
                    {
                        bool ShellScaneDone = Memory.ATipStatueArry[(int)TrayMat.Shell] != (int)TipStaute.intial;
                        bool G2ScaneDone = Memory.ATipStatueArry[(int)TrayMat.G2] != (int)TipStaute.intial;
                        bool G3ScaneDone = Memory.ATipStatueArry[(int)TrayMat.G3] != (int)TipStaute.intial;

                        if (ShellScaneDone && G2ScaneDone && G3ScaneDone)
                        {
                            Memory.AAllTipScanDone = true;
                            g_AutoTipScanMainStep = AutoTipScanMainStep.StepDone;
                        }
                        else
                        {
                            g_AutoTipScanMainStep = AutoTipScanMainStep.Step0;
                        }
                    }
                    break;


            }

        }


        /// <summary>
        /// 扫码子流程
        /// </summary>
        /// <param name="mat"></param>
        public static void Logic_SubTipAscane(TrayMat mat)
        {
            int matIdx = (int)mat;

            //不是初始状态的料，不进行扫码处理
            if (Memory.ATipStatueArry[(int)mat]!= (int)TipStaute.intial)
            {
                g_AutoTipScanSubStep = AutoTipScanSubStep.StepDone;
                return;
            }
            HeadR headR = GetHeadR(mat);
            YKAxis headZ = GetHeadZ(mat);
            switch (g_AutoTipScanSubStep)
            {
                case AutoTipScanSubStep.Step0:     //枪 X/Y 走到该吸头的扫码位 + 搬运头降到扫码高度 + R 轴回起始角
                    {
                        if (ScanAxisStop() && headZ.m_bNormalStop && RStopped(mat))
                        {
                
                            MainData.LeftScanX.MoveAbsPosBaseAuto(APickPutPara.FeedScanX[matIdx]);
                            MainData.LeftScanY.MoveAbsPosBaseAuto(APickPutPara.FeedScanY[matIdx]);
                            headZ.MoveAbsPosBaseAuto(APickPutPara.FeedScanZ[matIdx]);
                            if (headR.Valid) 
                                headR.MoveAbs(ScanRotateStartDeg);
                            TipScannerTimer.ReSet();
                            g_AutoTipScanSubStep = AutoTipScanSubStep.Step1;
                        }
                    }
                    break;
                case AutoTipScanSubStep.Step1:     //枪 + 头 Z + R 都到位 → 触发扫码枪，R 开始转一圈（边转边扫）
                    {
                        if (ScanAxisStop() && headZ.m_bNormalStop && RStopped(mat) && TipScannerTimer.DelayS(0.2))
                        {
                            if (headR.Valid)
                            {
                                //转一圈的速度用该轴自己的自动速度（m_SpeedScale）。读码不稳时把该 R 轴速度调慢，别在这里改。
                                if (!headR.MoveRel(ScanRotateDeg)) { break; } //轴忙，下一拍再试
                            }
                            MainData.FeedScanner.ScannerDone = false;
                            MainData.FeedScanner.ScannerOK = false;
                            MainData.FeedScanner.SoftTrigger();                         //边转边扫，转一圈内读到就算成功
                            g_AutoTipScanSubStep = AutoTipScanSubStep.Step2;
                        }
                    }
                    break;
                case AutoTipScanSubStep.Step2:     //转圈中：读到码就停
                    {
                        if (ScanOK())
                        {
                            g_AutoTipScanSubStep = AutoTipScanSubStep.Step3;
                        }
                        else if (RStopped(mat)&&TipScannerTimer.DelayS(MoveStartDelay))
                        {
                            g_AutoTipScanSubStep = AutoTipScanSubStep.Step3;                //一圈转完还没读到 → 给枪一点时间回结果
                        }
                    }
                    break;
                case AutoTipScanSubStep.Step3:     //一圈转完，等枪的最终结果
                    {
                        if (ScanOK())
                        {
                            Memory.g_TrayCode[matIdx] = MainData.FeedScanner.OutCodeStr[0];
                            Memory.ATipStatueArry[matIdx] = (int)TipStaute.ScaneOK;
                            g_AutoTipScanSubStep = AutoTipScanSubStep.Step4;
                        }
                        else if (TrayPickTimer.DelayS(ScanResultWait))
                        {
                            Memory.g_TrayScanRetry[matIdx]++;
                            if (Memory.g_TrayScanRetry[matIdx] < ScanRetryLimit)
                            {
                                g_AutoTipScanSubStep = AutoTipScanSubStep.Step0;           //重扫：R 回起始角后再转一圈
                            }
                            else
                            {
                                Memory.g_TrayCode[matIdx] = "";
                                Memory.ATipStatueArry[matIdx] = (int)TipStaute.ScaneNG;
                                g_AutoTipScanSubStep = AutoTipScanSubStep.Step4;
                            }
                        }
                    }
                    break;
                case AutoTipScanSubStep.Step4:     //R 还在转就缓停，停稳后回 0 度；同时把料提回该头的等待高度
                    {
                        if (headR.Valid)
                        {
                            if (!headR.NormalStop)
                            {
                                headR.Stop();                   //缓停（内部等 200ms），下一拍再判停稳
                                break;
                            }
                            headR.MoveAbs(ScanRotateStartDeg);
                        }

                        if (headZ.m_bNormalStop)
                        {
                            headZ.MoveAbsPosBaseAuto(GetWaitZ(mat));     //扫完必须提回去，否则下一步 XY 会带着料刮枪
                            g_AutoTipScanSubStep = AutoTipScanSubStep.Step5;
                        }
                        
                    }
                    break;
                case AutoTipScanSubStep.Step5: 
                    {
                        if (RStopped(mat) && headZ.m_bNormalStop)
                        {
                            g_AutoTipScanSubStep = AutoTipScanSubStep.StepDone;
                        }
                    }
                    break;
            }
        }

     
        /// <summary>
        /// Tray盘拍照------子流程
        /// </summary>
        /// <param name="mat"></param>
        /// <param name="PhotoIndex">Tray拍照计数</param>
        public static void Logic_SubTrayPhoto(TrayMat mat, int PhotoIndex)
        {
            PickPutPos PickPosWork = GetPickPutPara(mat);
            TrayPara trayPara = GetTrayPara(mat);
            VisionAbstract InspectPick = null;
            int BasePhotoPosIndex = 0; //基准拍照位置序号
            int matIdx = (int)mat;
            if (mat == TrayMat.Shell)
            {
                InspectPick = MainData.ATrayUpCamDeal.ToolList[0];
                BasePhotoPosIndex = 0;
            }
            else if (mat == TrayMat.G2)
            {
                InspectPick = MainData.ATrayUpCamDeal.ToolList[1];
                BasePhotoPosIndex = 0;

            }
            else if (mat == TrayMat.G3)
            {
                InspectPick = MainData.ATrayUpCamDeal.ToolList[2];
                BasePhotoPosIndex = 1;
            }
            int totalNum = trayPara.FeedTray.RowNo * trayPara.FeedTray.ColNo;

            switch (g_AutoSubATrayPhoto)
            {
                case AutoStepTrayPhoto.Step0:
                    {
                        g_AutoSubATrayPhoto = AutoStepTrayPhoto.Step1;
                    }
                    break;
                case AutoStepTrayPhoto.Step1:
                    {
                        //盘参数没配，计数超限
                        if (totalNum <= 0 || PhotoIndex > totalNum)
                        {
                            g_AutoSubATrayPhoto = AutoStepTrayPhoto.StepAllNgDone;
                            return;
                        }
                        //状态盘不是 Init（已经拍过/取走/无料）→ 换下一个穴位
                        if (trayPara.FeedTray.Status生产盘[PhotoIndex] != (int)LFMapUserControl.LFStatus.Init)
                        {
                            g_AutoSubATrayPhoto = AutoStepTrayPhoto.StepSingleDone;
                            return;
                        }
                        //计算拍照位置
                        if (!trayPara.FindTrayTargetPos(PhotoIndex, BasePhotoPosIndex))
                        {
                            g_AutoSubATrayPhoto = AutoStepTrayPhoto.StepAllNgDone;
                            return;
                        }
                        g_AutoSubATrayPhoto = AutoStepTrayPhoto.Step2;
                    }
                    break;
                case AutoStepTrayPhoto.Step2:
                    {
                        //===== 2026-12-18 修改：XY 移动前增加必要条件「左搬运三个吸头Z都高于安全高度」CanLeftCarryAutoRun()（旧条件保留在下面注释里）=====
                        //【修改前原文】if (AllCarryAxisStop())
                        if (AllCarryAxisStop() && CanLeftCarryAutoRun())
                        {

                            double PhotoX = trayPara.FeedTray.TargetXArry[BasePhotoPosIndex];
                            double PhotoY = trayPara.FeedTray.TargetYArry[BasePhotoPosIndex];

                            MainData.LeftCarryX.MoveAbsPosBaseAuto(PhotoX);
                            MainData.LeftCarryY.MoveAbsPosBaseAuto(PhotoY);

                            PickPosWork.UpPhotoX = PhotoX;
                            PickPosWork.UpPhotoY = PhotoY;

                            g_AutoSubATrayPhoto = AutoStepTrayPhoto.Step3;
                        }
                    }
                    break;
                case AutoStepTrayPhoto.Step3:
                    {
                        if (AllCarryAxisStop())
                        {
                            MainData.LeftCarryZ1.MoveAbsPosBaseAuto(trayPara.BasePosList[BasePhotoPosIndex].PosZ);
                            g_AutoSubATrayPhoto = AutoStepTrayPhoto.Step4;
                        }

                    }
                    break;
                case AutoStepTrayPhoto.Step4:
                    {
                        if (AllCarryAxisStop() && TrayPickPhotoTimer.DelayS(0.02))
                        {
                            InspectPick.ResetALgo();
                            MainData.SsetSingleCamPara(MainData.ATrayUpCam, InspectPick.CamPara);
                            MainData.ATrayUpCam.SoftTrigger();
                            g_AutoSubATrayPhoto = AutoStepTrayPhoto.Step5;
                        }
                    }
                    break;
                case AutoStepTrayPhoto.Step5:
                    {
                        if (InspectPick.AlgoDone && InspectPick.AlgoOK)
                        {
                            g_AutoSubATrayPhoto = AutoStepTrayPhoto.Step6;
                        }
                        else if (InspectPick.AlgoDone && !InspectPick.AlgoOK)
                        {
                            g_AutoSubATrayPhoto = AutoStepTrayPhoto.Step5_1;
                        }
                    }
                    break;
                case AutoStepTrayPhoto.Step6:
                    {
                        PickPosWork.UpImageX = InspectPick.AlgoReasult.Col[0];
                        PickPosWork.UpImageY = InspectPick.AlgoReasult.Row[0];

                        PickPosWork.UpPoint = MainData.ATrayUpNpoint;
                        PickPosWork.DownPoint = MainData.ATrayDownNpoint;
                        

                        PickPosWork.DownPhotoX = PickPosWork.RotatePara.RPhototX;
                        PickPosWork.DownPhotoY = PickPosWork.RotatePara.RPhototY;

                        PickPosWork.DownImageX = PickPosWork.RotatePara.RRotateCenterX;
                        PickPosWork.DownImageY = PickPosWork.RotatePara.RRotateCenterY;

                        PickPosWork.OutPutOffsetR = InspectPick.AlgoReasult.ResultDR[0];

                        PickPosWork.FindPickPos();        //计算取料位置

                        //===== 2026-12-07 修改：补齐取料信息日志（料名/穴位 + 上方图像 + 下方图像 + 最终取料位置）（旧代码保留在下面注释里）=====
                        string PickString = "Tray取料定位  "
                            + $"{MatName(mat)}  穴位:{PhotoIndex}/{totalNum}  基准拍照位:{BasePhotoPosIndex}  "
                            //1、上方图像信息（实测图像坐标 + 实际拍照位置 + 9点标定换算后的世界偏差）
                            + $"上方图像:({PickPosWork.UpImageX:F2},{PickPosWork.UpImageY:F2})  "
                            + $"上拍照位:({PickPosWork.UpPhotoX:F2},{PickPosWork.UpPhotoY:F2})  "
                            + $"上视偏差:({PickPosWork.UpWorldDX:F3},{PickPosWork.UpWorldDY:F3})  "
                            //2、下方图像信息（本流程未用下相机：实测值为0，真正参与计算的是示教基准）
                            + $"下方图像:({PickPosWork.DownImageX:F2},{PickPosWork.DownImageY:F2})  "
                            + $"下方基准:({PickPosWork.UpDownRalte.DownImageX:F2},{PickPosWork.UpDownRalte.DownImageY:F2})  "
                            + $"下视偏差:({PickPosWork.DownWorldDX:F3},{PickPosWork.DownWorldDY:F3})  "
                            //3、取料位置（FindPickPos 算出来的最终 X/Y，以及取料角度）
                            + $"【取料位置(X-Y-R):({PickPosWork.OutTaregtX:F3},{PickPosWork.OutTaregtY:F3},  "
                            + $"R:{PickPosWork.OutTargetDeg:F2})】";
                        Logger.GetInstance().Info(PickString);
                        if (mat != TrayMat.G2)
                        {
                            trayPara.FeedTray.Status生产盘[trayPara.WrokingMatCount] = (int)LFMapUserControl.LFStatus.PhotoOK;
                        }
                        g_AutoSubATrayPhoto = AutoStepTrayPhoto.StepDone;

                    }
                    break;
                case AutoStepTrayPhoto.Step5_1:   //NG处理
                    {
                        Memory.g_TrayPhotoFail[matIdx]++;
                        if (Memory.g_TrayPhotoFail[matIdx] > Para_System.i上方相机定位NG次数)
                        {
                            Memory.g_TrayPhotoFail[matIdx] = 0;
                            trayPara.FeedTray.Status生产盘[trayPara.WrokingMatCount] = (int)LFMapUserControl.LFStatus.PhotoNg;
                            AlarmManager.AddAlarm($"{MatName(mat)} 取料定位拍照连续NG", level: 1, source: "Tray盘取料模块");
                            g_AutoSubATrayPhoto = AutoStepTrayPhoto.StepSingleDone;
                        }
                        else
                        {
                            AlarmManager.AddAlarm($"{MatName(mat)} 取料定位拍照连续NG", level: 1, source: "Tray盘取料模块");
                            g_AutoSubATrayPhoto = AutoStepTrayPhoto.Step4;      //重拍
                        }
                    }
                    break;

            }

        }

        /// <summary>
        /// Tray盘拍照取料子流程：按拍照算出的坐标，搬运 XY + R 到位 → Z 下探 → 夹爪夹紧/开真空 → 提回等待高度。
        /// 由主流程 Step15/Step30/Step35 启动，完成置 StepDone。
        /// </summary>
        /// <param name="mat">料的种类：Shell 外壳（电动夹爪）/ G2、G3 镜头（真空吸头）</param>
        public static void Logic_SubTrayPick(TrayMat mat)
        {
            int matIdx = (int)mat;
            YKAxis headZ = GetHeadZ(mat);
            HeadR headR = GetHeadR(mat);
            PickPutPos PickPosWork = GetPickPutPara(mat);

            switch (g_AutoSubATrayPick)
            {
                case AutoStepTrayPick.Step0:
                    {
                        if (AllCarryAxisStop())
                        {

                            if (mat == TrayMat.Shell)    //判断Z轴的安全位置
                            {
                                MainData.LeftCarryGripper.MoveAbsPosBaseAuto(AStaionPos.A1Feed.ShellOpenPos);
                            }
                            else
                            {
                                SetTipVacuum0ff(mat);
                            }
                            g_AutoSubATrayPick = AutoStepTrayPick.Step0_1;
                        }
                    }
                    break;
                case AutoStepTrayPick.Step0_1:     //Z 下探到取料高度（= 该料基准点的 PosZ）
                    {
                        //===== 2026-12-18 修改：XY 移动前增加必要条件「左搬运三个吸头Z都高于安全高度」CanLeftCarryAutoRun()（旧条件保留在下面注释里）=====
                        //【修改前原文】if (AllCarryAxisStop() && MainData.LeftCarryGripper.m_bStop)
                        if (AllCarryAxisStop() && CanLeftCarryAutoRun() && MainData.LeftCarryGripper.m_bStop)
                        {
                            double PickX = PickPosWork.OutTaregtX;
                            double PickY = PickPosWork.OutTaregtY;
                            double PickR = GetPickR(mat)+ PickPosWork.OutPutOffsetR;
                            //===== 2026-12-28 修改：Tray取料移动前补日志：记录最终取料位置 X/Y/R、视觉定位值、取料R基点与R补偿、R轴是否有效，方便现场核对 =====
                            Logger.GetInstance().Info($"Tray取料 {MatName(mat)}  穴位:{GetTrayPara(mat).WrokingMatCount}  【取料位置(X-Y-R):({PickX:F3},{PickY:F3},{PickR:F3})】  视觉位置(X-Y):({PickPosWork.OutTaregtX:F3},{PickPosWork.OutTaregtY:F3})  取料R基点:{GetPickR(mat):F3}  R补偿:{PickPosWork.OutPutOffsetR:F3}  R轴有效:{headR.Valid}");

                            MainData.LeftCarryX.MoveAbsPosBaseAuto(PickX);
                            MainData.LeftCarryY.MoveAbsPosBaseAuto(PickY);
                            if (headR.Valid) headR.MoveAbs(PickR);

                            OneKeyMoveProcess.MachinePauseFlag = true;
                            g_AutoSubATrayPick = AutoStepTrayPick.Step1;
                        }
                    }
                    break;
                case AutoStepTrayPick.Step1:     //Z 下探到取料高度（= 该料基准点的 PosZ）
                    {
                        if (XYRStop(mat) && headZ.m_bNormalStop)
                        {

                            headZ.MoveAbsPosBaseAuto(GetPickZ(mat));
                            g_AutoSubATrayPick = AutoStepTrayPick.Step2;
                        }
                    }
                    break;
                case AutoStepTrayPick.Step2:     //抓 / 吸：外壳电动夹爪夹紧，G2/G3 开真空（Z 停稳并过了起速延时后才动作）
                    {
                        if (headZ.m_bNormalStop && TrayPickTimer.DelayS(MoveStartDelay))
                        {
                            if (mat == TrayMat.Shell)
                            {
                                MainData.LeftCarryGripper.MoveAbsPosBaseAuto(AStaionPos.A1Feed.ShellClosePos);
                            }
                            else
                            {
                                SetTipVacuum(mat, true);
                            }
                            g_AutoSubATrayPick = AutoStepTrayPick.Step3;
                        }
                    }
                    break;
                case AutoStepTrayPick.Step3:     //抓稳延时后 Z 提到该料的等待高度
                    {
                        if (headZ.m_bNormalStop && GripActionDone(mat) && TrayPickTimer.DelayS(PickGripDelay))
                        {
                            headZ.MoveAbsPosBaseAuto(GetWaitZ(mat));
                            g_AutoSubATrayPick = AutoStepTrayPick.Step4;
                        }
                    }
                    break;
                case AutoStepTrayPick.Step4:     //料已提到等待高度 → 本件取完
                    {
                        if (headZ.m_bNormalStop)
                        {
                            OnMatPicked(mat);
                            g_AutoSubATrayPick = AutoStepTrayPick.StepDone;
                        }
                    }
                    break;
            }


        }

        /// <summary>
        /// 吸头下方相机拍照子流程：XY 移到下相机上方 → Z 下到拍照高度 → 触发下相机 → 记录 OK/NG。
        /// 只有"扫码OK"的料才拍；扫不到码的料直接结束（后面由主流程判抛料）。
        /// </summary>
        /// <param name="mat">料的种类：Shell 外壳 / G2、G3 镜头（三者各用下相机的一个算法工具）</param>
        public static void Logic_SubTipPhoto(TrayMat mat)
        {
            PickPutPos PickPosWork = GetPickPutPara(mat);
            int matIdx = (int)mat;
            YKAxis headZ = GetHeadZ(mat);
            VisionAbstract InspectDonwn = null;
            if (mat == TrayMat.Shell)
            {
                InspectDonwn = MainData.ATrayDonwCamDeal.ToolList[0];
            }
            else if (mat == TrayMat.G2)
            {
                InspectDonwn = MainData.ATrayDonwCamDeal.ToolList[1];
            }
            else if (mat == TrayMat.G3)
            {
                InspectDonwn = MainData.ATrayDonwCamDeal.ToolList[2];
            }

            switch (g_AutoSubATipPhoto)
            {
                case AutoStepTipPhoto.Step0:     //XY 移到下相机上方（Z 保持当前高度）
                    {
                        //===== 2026-12-18 修改：XY 移动前增加必要条件「左搬运三个吸头Z都高于安全高度」CanLeftCarryAutoRun()（旧条件保留在下面注释里）=====
                        //【修改前原文】if (AllCarryAxisStop())
                        if (AllCarryAxisStop() && CanLeftCarryAutoRun())
                        {
                            MainData.LeftCarryX.MoveAbsPosBaseAuto(GetDownPhotoX(mat));
                            MainData.LeftCarryY.MoveAbsPosBaseAuto(GetDownPhotoY(mat));
                            //===== 2026-12-18 新增：拍照前把 R 也转到该吸头的 拍照R（原先只动 XY/Z，R 停在上一动作的角度，拍出来的料角度是随机的）
                            HeadR headPhotoR = GetHeadR(mat);
                            if (headPhotoR.Valid) headPhotoR.MoveAbs(GetDownPhotoR(mat));
                            TrayDownPhotoTimer.ReSet();
                            g_AutoSubATipPhoto = AutoStepTipPhoto.Step1;
                        }
                    }
                    break;
                case AutoStepTipPhoto.Step1:     //XY 到位后 Z 下到拍照高度
                    {
                        bool ConditionScaneDone = g_AutoTipScanMainStep == AutoTipScanMainStep.StepDone; //判断扫码结束

                        if (ConditionScaneDone && Memory.AAllTipScanDone)
                        {
                            if (Memory.ATipStatueArry[(int)mat] != (int)TipStaute.ScaneOK)  //不是扫码OK状态
                            {
                                g_AutoSubATipPhoto = AutoStepTipPhoto.StepDone;
                                return;
                            }

                            if (XYRStop(mat) && TrayDownPhotoTimer.DelayS(MoveStartDelay)) //扫码完成
                            {
                                Memory.SencondAPhotoFlag = false;
                                headZ.MoveAbsPosBaseAuto(GetDownPhotoZ(mat));
                                g_AutoSubATipPhoto = AutoStepTipPhoto.Step2;
                            }
                        }

                    }
                    break;
                case AutoStepTipPhoto.Step2:     //Z 停稳 → 触发下相机
                    {
                        if (headZ.m_bNormalStop && TrayDownPhotoTimer.DelayS(Para_DelayTime.TipDownPhotoDelayTime))
                        {
                            if (InspectDonwn == null)
                            {
                                AlarmManager.AddAlarm($"{MatName(mat)} 下相机算法未配置", level: 1, source: "Tray盘取料模块");
                                break;
                            }
                            InspectDonwn.ResetALgo();
                            MainData.SsetSingleCamPara(MainData.ATrayDonwnCam, InspectDonwn.CamPara);
                            MainData.ATrayDonwnCam.SoftTrigger();
                            g_AutoSubATipPhoto = AutoStepTipPhoto.Step3;
                        }
                    }
                    break;
                case AutoStepTipPhoto.Step3:     //等下方拍照结果
                    {
                        if (InspectDonwn.AlgoDone)
                        {
                            if (InspectDonwn.AlgoOK)
                            {
                                PickPosWork.OutPutOffsetX = InspectDonwn.AlgoReasult.ResultDX[0];
                                PickPosWork.OutPutOffsetY = InspectDonwn.AlgoReasult.ResultDY[0];
                                PickPosWork.OutPutOffsetR = InspectDonwn.AlgoReasult.ResultDR[0];

                                if (mat == TrayMat.Shell)
                                {
                                    if (Para_System.bUseSencondPhoto && !Memory.SencondAPhotoFlag)
                                    {
                                        Memory.SencondAPhotoFlag = true;
                                        g_AutoSubATipPhoto = AutoStepTipPhoto.Step3_1;
                                        return ;
                                    }
                                }
                                Memory.ATipStatueArry[matIdx] = (int)TipStaute.DownPhotoOK;
                                g_AutoSubATipPhoto = AutoStepTipPhoto.Step4;
                            }
                            else
                            {
                                OneKeyMoveProcess.MachinePauseFlag = true;
                                Memory.ATipStatueArry[matIdx] = (int)TipStaute.DownPhotoNG;
                                g_AutoSubATipPhoto = AutoStepTipPhoto.Step4;
                            }
                        }
                    }
                    break;
                #region 二次拍照
                case AutoStepTipPhoto.Step3_1:     
                    {
                        if (AllCarryAxisStop())
                        {
                            HeadR headPhotoR = GetHeadR(mat);
                            double taregetR = GetDownPhotoR(mat) + PickPosWork.OutPutOffsetR;
                            if (headPhotoR.Valid) headPhotoR.MoveAbs(taregetR);
                            TrayDownPhotoTimer.ReSet();
                            g_AutoSubATipPhoto = AutoStepTipPhoto.Step2;
                        }

                    }
                    break;
                #endregion
                case AutoStepTipPhoto.Step4:     //等结果
                    {
                        if (headZ.m_bNormalStop)
                        {
                            if (mat == TrayMat.Shell)
                            {
                                headZ.MoveAbsPosBaseAuto(AStaionPos.GripLeftWaitZ);
                            }
                            if (mat == TrayMat.G2)
                            {
                                headZ.MoveAbsPosBaseAuto(AStaionPos.G2TipWaitZ);
                            }
                            if (mat == TrayMat.G3)
                            {
                                headZ.MoveAbsPosBaseAuto(AStaionPos.LensTipWaitZ);
                            }
                            g_AutoSubATipPhoto = AutoStepTipPhoto.StepDone;
                        }
                    }
                    break;
            }



        }


        /// <summary>
        /// 吸头抛料子流程：Z 先提到等待高度 → XY 到抛料位上方 → Z 下到抛料高度 → 松爪/破真空 → 提回等待高度。
        /// 抛完清该料的有料标志与扫码状态，等主流程重新取料。
        /// </summary>
        /// <param name="mat">要抛掉的料：Shell 外壳 / G2、G3 镜头（各自一个抛料位与抛料高度）</param>
        public static void Logic_SubTipThrow(TrayMat mat)
        {
            int matIdx = (int)mat;
            YKAxis headZ = GetHeadZ(mat);
            switch (g_AutoTipThrowSubStep)
            {
                case AutoTipThrowSubStep.Step0:     //Z 先提到等待高度
                    {
                        if (headZ.m_bNormalStop && TipThrowTimer.DelayS(0.2))
                        {
                            headZ.MoveAbsPosBaseAuto(GetWaitZ(mat));
                            g_AutoTipThrowSubStep = AutoTipThrowSubStep.Step1;
                        }
                    }
                    break;
                case AutoTipThrowSubStep.Step1:     //X/Y 到抛料位上方
                    {
                        //===== 2026-12-18 修改：XY 移动前增加必要条件「左搬运三个吸头Z都高于安全高度」CanLeftCarryAutoRun()（旧条件保留在下面注释里）=====
                        //【修改前原文】if (AllCarryAxisStop() && headZ.m_bNormalStop)
                        if (AllCarryAxisStop() && headZ.m_bNormalStop && CanLeftCarryAutoRun())
                        {
                            MainData.LeftCarryX.MoveAbsPosBaseAuto(RejectXArry[matIdx]);
                            MainData.LeftCarryY.MoveAbsPosBaseAuto(RejectYArry[matIdx]);
                            g_AutoTipThrowSubStep = AutoTipThrowSubStep.Step2;
                        }
                    }
                    break;
                case AutoTipThrowSubStep.Step2:     //Z 下到抛料高度
                    {
                        if (XYRStop(mat) && headZ.m_bNormalStop && TipThrowTimer.DelayS(0.2))
                        {
                            headZ.MoveAbsPosBaseAuto(RejectZArry[matIdx]);
                            g_AutoTipThrowSubStep = AutoTipThrowSubStep.Step3;
                        }
                    }
                    break;
                case AutoTipThrowSubStep.Step3:     //松料：外壳张爪 / G2·G3 破真空
                    {
                        if (headZ.m_bNormalStop && TipThrowTimer.DelayS(MoveStartDelay))
                        {
                            if (mat == TrayMat.Shell)
                            {
                                MainData.LeftCarryGripper.MoveAbsPosBaseAuto(AStaionPos.A1Feed.ShellOpenPos);
                            }
                            else
                            {
                                SetTipVacuum(mat, false);
                            }
                            g_AutoTipThrowSubStep = AutoTipThrowSubStep.Step4;
                        }
                    }
                    break;
                case AutoTipThrowSubStep.Step4:     //松完延时 → Z 提回等待高度
                    {
                        if (GripActionDone(mat) && TipThrowTimer.DelayS(2))
                        {
                            headZ.MoveAbsPosBaseAuto(GetWaitZ(mat));
                            g_AutoTipThrowSubStep = AutoTipThrowSubStep.Step5;
                        }
                    }
                    break;
                case AutoTipThrowSubStep.Step5:     //已提起 → 清该料标志，本件抛完
                    {
                        if (headZ.m_bNormalStop)
                        {
                            ClearHaveMatStatue(mat);
                            g_AutoTipThrowSubStep = AutoTipThrowSubStep.StepDone;
                        }
                    }
                    break;
            }
        }


        #endregion

        #region ---------- 公用小工具 ----------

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

        /// <summary>
        /// 该料盘是否已经取空：剩下的穴位里再没有 Init（可拍可取）的了。
        /// 人工屏蔽（ManualNoMat）、拍照NG（PhotoNg）、已取（Done）都不算还能取。
        /// </summary>
        private static bool IsTrayPickedOut(TrayPara para)
        {
            if (para == null) return true;

            int totalNum = para.FeedTray.RowNo * para.FeedTray.ColNo;
            if (totalNum <= 0) return true;                    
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
        private static void OnPickedStatue(TrayMat mat)
        {
            int i = (int)mat;
            TrayPara para = GetTrayPara(mat);
            int siloIndex = GetSiloIndex(mat);
            if (para == null) return;

            //===== 2026-12-29 新增：生产统计计数 —— 外壳/G2/G3 从Tray盘取到料才算（取料完成才计，拍照NG/抛料不计）=====
            switch (mat)
            {
                case TrayMat.Shell: MainData.ProductOpe.CountShell(); break;
                case TrayMat.G2: MainData.ProductOpe.CountG2(); break;
                default: MainData.ProductOpe.CountG3(); break;
            }

            int pocket = para.WrokingMatCount;

            if (pocket >= 1 && pocket < para.FeedTray.Status生产盘.Length&& mat != TrayMat.G2)
            {
                para.FeedTray.Status生产盘[pocket] = (int)LFMapUserControl.LFStatus.Done;    //该穴位已取走
                Logger.GetInstance().Info($"{MatName(mat)} 取料完成 → 穴位{pocket} 状态置 Done");
            }
            //整盘是否取空，只在这一组料「取完」的那一件上判：
            //  G2 取完时 G3 还要从同一组穴位里取 → 这时不能退盘，等 G3 取完再判
            if (mat != TrayMat.G2 && IsTrayPickedOut(para))
            {
                SetTrayWorkdong(siloIndex);
                Logger.GetInstance().Info($"{MatName(mat)} 料盘已取空 → {siloIndex}号仓 置 workDone（等退盘/换盘）");
            }
        }
        /// <summary>左搬运全部轴（X/Y/Z2~Z4/夹爪/R3/R4）都停稳</summary>
        private static bool AllCarryAxisStop()
        {
            return MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop &&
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
            HeadR headR = GetHeadR(mat);
            return MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop && (!headR.Valid || headR.NormalStop);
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

        /// <summary>
        /// 取料头 R 的统一入口：外壳的 R 是电爪旋转（YKGripperRot，不是轴），G2/G3 是真正的 R 轴。
        /// 包成同一套调用，上层不用到处 if 判断。
        /// </summary>
        private struct HeadR
        {
            public YKAxis Axis;
            public YKGripperRot Grip;

            public bool Valid { get { return Axis != null || Grip != null; } }

            public bool NormalStop
            {
                get { return Axis != null ? Axis.m_bNormalStop : (Grip != null && Grip.m_bNormalStop); }
            }

            public bool MoveAbs(double pos)
            {
                return Axis != null ? Axis.MoveAbsPosBaseAuto(pos) : (Grip != null && Grip.MoveAbsPosBaseAuto(pos));
            }

            /// <summary>相对运动：轴走 MoveRel，电爪旋转没有相对字第，用“当前角度 + 增量”走绝对</summary>
            public bool MoveRel(double delta)
            {
                if (Axis != null) return Axis.MoveRelPosBaseAuto(delta);
                if (Grip != null) return Grip.MoveAbsPosBaseAuto(Grip.m_NowPosMm + delta);
                return false;
            }

            public bool Stop()
            {
                return Axis != null ? Axis.StopMove() : (Grip != null && Grip.StopMove());
            }
        }

        /// <summary>取料头 R（外壳=电爪旋转，G2/G3=R 轴）</summary>
        private static HeadR GetHeadR(TrayMat mat)
        {
            switch (mat)
            {
                case TrayMat.Shell: return new HeadR { Grip = MainData.LeftCarryGripperR };
                case TrayMat.G2: return new HeadR { Axis = MainData.LeftCarryR3 };
                default: return new HeadR { Axis = MainData.LeftCarryR4 };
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

        private static PickPutPos GetPickPutPara(TrayMat mat)
        {
            if (mat == TrayMat.Shell)
            {
                return MainData.PickShell;
            }

            if (mat == TrayMat.G2)
            {
                return MainData.PickG2;
            }

            if (mat == TrayMat.G3)
            {
                return MainData.PickG3;
            }
            return MainData.PickShell;
        }

        /// <summary>该料在该盘上的基准点下标（镜头盘：G2=0，G3=1）</summary>
        private static int GetBaseIdx(TrayMat mat)
        {
            return mat == TrayMat.G3 ? 1 : 0;
        }

        /// <summary>取料 Z = 该料基准点的示教 Z</summary>
        private static double GetPickZ(TrayMat mat)
        {
            if (mat == TrayMat.Shell)
            {
                return APickPutPara.PickShellZ;
            }
            if (mat== TrayMat.G2)
            {
                return APickPutPara.PickG2Z;
            }
            if (mat == TrayMat.G3)
            {
                return APickPutPara.PickG3Z;
            }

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


        private static void SetTipVacuum0ff(TrayMat mat)
        {
            if (mat == TrayMat.G2)
            {
                Logic.SetOutPutOff(MainData.Output_左搬运R3吸真空);
                Logic.SetOutPutOff(MainData.Output_左搬运R3破真空);
            }
            else if (mat == TrayMat.G3)
            {
                Logic.SetOutPutOff( MainData.Output_左搬运R4吸真空);
                Logic.SetOutPutOff(MainData.Output_左搬运R4破真空 );
            }
        }



        /// <summary>该料的 R 轴是否停稳（没有 R 轴的料视为停稳）</summary>
        private static bool RStopped(TrayMat mat)
        {
            HeadR headR = GetHeadR(mat);
            return !headR.Valid || headR.NormalStop;
        }

        /// <summary>料的显示名（报警/日志用）</summary>
        private static string MatName(TrayMat mat)
        {
            switch (mat)
            {
                case TrayMat.Shell: return "外壳";
                case TrayMat.G2: return "G2镜头";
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
            para.FeedTray.Status生产盘[para.WrokingMatCount] = (int)LFMapUserControl.LFStatus.Done;    //该穴位已取走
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
            Memory.ATipStatueArry[i] = (int)TipStaute.intial;
            Memory.g_TrayCode[i] = "";
            Memory.AAllTipScanDone = false;
            Logger.GetInstance().Info($"{MatName(mat)} 抛料完成");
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


        //===== 2026-12-07 整理：本行原来是孤立的文档注释（只有结尾 </summary> 没有开头），改成普通注释，避免编译告警 =====
        /// 不再用"取料坐标 + 偏移"算枪的位置；这里保留说明，避免以后有人再加回来。

        /// <summary>扫码起始角：每件料扫码前先把该料的 R 轴回到这个角，再从它起转一圈（回 0 度）。</summary>
        public const double ScanRotateStartDeg = 0;

        /// <summary>扫码时 R 轴旋转角度：转满一圈让扫码枪找码（R 轴坐标单位 = 度，与转盘 R 轴 MoveRelPosBaseAuto(45) 一致）。</summary>
        public const double ScanRotateDeg = 1;

        /// <summary>R 轴转完一圈后，等扫码枪回最终结果的时间（秒）。</summary>
        public const double ScanResultWait = 0.5;


        private static double GetDownPhotoX(TrayMat mat) { return GetPickPutPara(mat).RotatePara.RPhototX; }
        private static double GetDownPhotoY(TrayMat mat) { return GetPickPutPara(mat).RotatePara.RPhototY; }
        private static double GetDownPhotoZ(TrayMat mat) { return APickPutPara.FeedDownPhotoZ[(int)mat]; }
        private static double GetDownPhotoR(TrayMat mat) { return APickPutPara.FeedDownPhotoR[(int)mat]; }
        private static double GetPickR(TrayMat mat)
        {
            switch (mat)
            {
                case TrayMat.Shell: return APickPutPara.PickShellR;
                case TrayMat.G2: return APickPutPara.PickG2R;
                default: return APickPutPara.PickG3R;
            }
        }

        /// <summary>TODO(审核点17)：抛料位（搬运 X/Y + 各头抛料高度）。三个料可以填同一个废料盒点，也可以各填各的。</summary>
        public static readonly double[] RejectXArry = new double[3] { 0, 0, 0 };
        public static readonly double[] RejectYArry = new double[3] { 0, 0, 0 };
        public static readonly double[] RejectZArry = new double[3] { 0, 0, 0 };

        /// <summary>抛料时松爪 / 破真空后的稳定延时(s)。</summary>
        public const double RejectDelay = 0.2;

        #endregion
 
        /// <summary>扫码枪是否读到码</summary>
        private static bool ScanOK()
        {
            return (MainData.FeedScanner.ScannerDone && MainData.FeedScanner.ScannerOK && MainData.FeedScanner.OutCodeNum > 0)||Para_System.bSimulaiton;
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
            }
        }

    }




}
