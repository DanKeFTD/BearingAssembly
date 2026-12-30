using AttachMachine.HardWare;
using MotionCardDll.YK;
using System;

namespace AttachMachine
{
    public static partial class MainProcess
    {

        public const int BCapSiloIndex = 3;
        public const int BProSiloIndex = 2;
        ///// <summary>TODO(示教0)：各动作之间的稳定延时(s)</summary>
        public const double BTrayMoveDelay = 0.2;
        public const double BTrayGripDelay = 0.5;
        public const double BTrayPutDelay = 0.2;

        /// <summary>扫码：R 轴起始角 / 转一圈角度 / 结果等待 / 重试次数</summary>
        public const double BTrayScanStartDeg = 0;
        public const double BTrayScanRotateDeg = 0;
        public const double BTrayScanResultWait = 0.5;
        public const int BTrayScanRetryLimit = 3;

        private const int BHeadG3 = 0;          // 1号吸头：G3吸头（Z1，从中转盘取）
        private const int BHeadGrip = 1;        // 2号吸头：夹爪（Z2，成品下料）
        private const int BHeadCap = 2;         // 3号吸头：盖子吸嘴（Z3，底盖上料）


        public static string g_BG3Code = "";              // 扫出来的 G3 码
        public static bool g_BG3ScanOK = false;
        public static int g_BG3ScanRetry = 0;
        public static bool g_BProDownOK = false;          // G3 下相机结果
        public static bool g_BUnloadCodeMatched = false;  // G3 码与中转盘记录是否一致

        // ---- 成品扫码（成品夹在 Z2 夹爪上，参数用 UnFeedScan 的第 2 组）----
        public static int g_BTrayProScanStage = 0;        // 成品扫码子流程
        public static string g_BProCode = "";             // 扫出来的成品码
        public static bool g_BProScanOK = false;
        public static int g_BProScanRetry = 0;
        public static bool g_BProCodeMatched = false;     // 成品码与 B1 写入的 StringUnlodeLensCode 是否一致


        public static TrayPara CurTempTray = null;
        public static int CurTempIndex = 0;

        public static TimeDelay BTrayTimer { get; set; } = new TimeDelay();
        public static TimeDelay BTemplatePickTimer { get; set; } = new TimeDelay();

        public static TimeDelay BTrayDownPhotoTimer { get; set; } = new TimeDelay();
        public static TimeDelay BTrayProPutTimer { get; set; } = new TimeDelay();

        public static TimeDelay BTrayProScaneTimer { get; set; } = new TimeDelay();
        public static TimeDelay BTrayG3ScaneTimer { get; set; } = new TimeDelay();

        public static TimeDelay BTrayPickPhotoTimer { get; set; } = new TimeDelay();
        public static TimeDelay BTrayPickTimer { get; set; } = new TimeDelay();


        public static TimeDelay BNgTrayTimer { get; set; } = new TimeDelay();
        public static TimeDelay BNgFeedTimer { get; set; } = new TimeDelay();
        /// <summary>
        /// B搬运工位流程控制 重点信号 Memory.BFeedTipPutReady
        /// </summary>
        public static void Logic_BTrayMainWork()
        {
            if (Logic.MachinePauseFlag) return;

            switch (g_AutoBTrayStep)
            {
                case AutoBTrayStep.Step0:
                    {

                        //下料优先：成品已经夹在 Z2 夹爪上，先把它放掉
                        if (Memory.BUnloadGripHaveMat && !Memory.BFeedTipPutReady)       //下料成品夹爪有料+
                        {
                            g_AutoBTrayUnloadStep = AutoTrayUnloadStep.Step0;
                            g_AutoBTrayStep = AutoBTrayStep.Step10;
                        }
                        else if (!Memory.BLoadCapTipHaveMat && !Memory.BFeedTipPutReady)  //上料底盖吸嘴空着才去补
                        {
                            g_AutoBCapTrayPickStep = AutoTrayPickMainStep.Step0;
                            g_AutoBTrayStep = AutoBTrayStep.Step50;
                        }
                        else if (Memory.BLoadCapTipHaveMat && !Memory.BFeedTipPutReady)
                        {
                            Memory.BFeedTipPutReady = true;
                            g_AutoBTrayStep = AutoBTrayStep.Step0;
                        }
                    }
                    break;
                case AutoBTrayStep.Step10:
                    {
                        Logic_BTrayProUnload();
                        if (g_AutoBTrayUnloadStep == AutoTrayUnloadStep.StepDone)
                        {
                            g_AutoBTrayStep = AutoBTrayStep.Step0;
                        }
                    }
                    break;

                case AutoBTrayStep.Step50:
                    {
                        Logic_BCapTrayFeed();
                        if (g_AutoBCapTrayPickStep == AutoTrayPickMainStep.StepDone)
                        {
                            Memory.BFeedTipPutReady = true;
                            g_AutoBTrayStep = AutoBTrayStep.Step0;
                        }


                    }

                    break;
            }
        }

        /// <summary>
        /// 底盖取料流程
        /// </summary>
        public static void Logic_BCapTrayFeed()
        {
            switch (g_AutoBCapTrayPickStep)
            {
                case AutoTrayPickMainStep.Step0:     // 拍底盖盘，定穴位
                    {
                        if (IsBTrayReady(BCapSiloIndex))
                        {
                            MotPara.BCapTray.WrokingMatCount++;
                            g_AutoSubBTrayPhoto = AutoStepTrayPhoto.Step0;
                            g_AutoBCapTrayPickStep = AutoTrayPickMainStep.Step1;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.Step1:     // 拍底盖盘，定穴位
                    {
                        int PhotoIndex = MotPara.BCapTray.WrokingMatCount;
                        Logic_SubBTrayPhoto(BTrayMat.Cap, PhotoIndex);
                        if (g_AutoSubBTrayPhoto == AutoStepTrayPhoto.StepDone)
                        {
                            g_AutoBCapTrayPickStep = AutoTrayPickMainStep.Step5;
                        }
                        else if (g_AutoSubBTrayPhoto == AutoStepTrayPhoto.StepAllNgDone)
                        {
                            AlarmManager.AddAlarm("B底盖盘已无可用穴位", level: 2, source: "B侧料盘模块");
                            Memory.CruWorkingWrokDone[BCapSiloIndex] = true;   // 让 SiloWork 退盘换盘
                            OneKeyMoveProcess.MachinePauseFlag = true;
                            OneKeyMoveProcess.StepStr = "B底盖盘已无可用穴位";
                            g_AutoBCapTrayPickStep = AutoTrayPickMainStep.Step0;
                        }
                        else if (g_AutoSubBTrayPhoto == AutoStepTrayPhoto.StepSingleDone)
                        {
                            OneKeyMoveProcess.MachinePauseFlag = true;
                            OneKeyMoveProcess.StepStr = "定位拍照失败";
                            g_AutoBCapTrayPickStep = AutoTrayPickMainStep.Step0;
                        }
                    }
                    break;

                case AutoTrayPickMainStep.Step5:
                    {
                        g_AutoSubBCapTrayPick = AutoStepTrayPick.Step0;
                        g_AutoBCapTrayPickStep = AutoTrayPickMainStep.Step6;
                    }
                    break;
                case AutoTrayPickMainStep.Step6:     // Z3 取盖
                    {
                        Logic_SubBCapTrayPick();
                        if (g_AutoSubBCapTrayPick == AutoStepTrayPick.StepDone)
                        {
                            Memory.BLoadCapTipHaveMat = true;

                            OnBPickedStatue(BTrayMat.Cap);
                            MainData.ProductOpe.CountCap();      //===== 2026-12-29 新增：生产统计 —— 底盖从Tray盘取到吸嘴(取料完成) → 底盖计数+1 =====

                            g_AutoBCapTrayPickStep = AutoTrayPickMainStep.Step10;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.Step10:
                    {
                        g_AutoSubBTipPhoto = AutoStepTipPhoto.Step0;
                        g_AutoBCapTrayPickStep = AutoTrayPickMainStep.Step11;
                    }
                    break;
                case AutoTrayPickMainStep.Step11:     // 下相机拍盖：偏差给放料做引导
                    {
                        Logic_SubBTipPhoto(BTrayMat.Cap);
                        if (g_AutoSubBTipPhoto == AutoStepTipPhoto.StepDone)
                        {
                            Memory.BFeedTipPutReady = true;    // 盖已备好，B1 可以来放
                            g_AutoBCapTrayPickStep = AutoTrayPickMainStep.StepDone;

                        }
                        else if(g_AutoSubBTipPhoto == AutoStepTipPhoto.StepPhotoNg)
                        {
                            AlarmManager.AddAlarm("B底盖下方相机拍照失败", level: 2, source: "B侧料盘底盖模块");
                            if (true) //超过次数
                            {
                                OneKeyMoveProcess.MachinePauseFlag = true;
                                OneKeyMoveProcess.StepStr = "下方定位拍照失败";

                                Memory.BTipStatueArry[(int)BTrayMat.Cap] = (int)TipStaute.DownPhotoNG;

                                g_AutoBCapTrayPickStep = AutoTrayPickMainStep.Step10; //进入抛料流程

                                //=============进入抛料流程================================


                            }
                        }
                    }
                    break;
            }
        }

        /// <summary>
        /// 成品下料流程
        /// </summary>
        public static void Logic_BTrayProUnload()
        {
            switch (g_AutoBTrayUnloadStep)
            {
                case AutoTrayUnloadStep.Step0:
                    {
                        if (true)    // 分配中转盘：用成品码反查 G3 在哪个盘
                        {
                            g_AutoBTrayUnloadStep = AutoTrayUnloadStep.Step1;
                        }
                    }
                    break;
                case AutoTrayUnloadStep.Step1:
                    {
                        if (true)
                        {
                           // g_AutoBTrayUnloadStep = AutoTrayUnloadStep.Step2;
                            g_AutoBTrayUnloadStep = AutoTrayUnloadStep.Step10;
                        }
                    }
                    break;
                case AutoTrayUnloadStep.Step2:
                    {
                        bool IsScaneDone = g_AutoBTipScanMainStep == AutoTipScanMainStep.StepDone; //扫码完成
                        if (IsScaneDone&&Memory.BUnloadGripMatOK)//判断扫码OK  并且成品是OK品
                        {
                            g_AutoSubBTipPhoto = AutoStepTipPhoto.Step0;
                            g_AutoBTrayUnloadStep = AutoTrayUnloadStep.Step5;
                        }
                        else
                        {
                            //NG成品下料流程
                        }
                    }
                    break;
                case AutoTrayUnloadStep.Step5:
                    {
                        Logic_SubBTipPhoto(BTrayMat.G3);       // G3 下相机拍照
                        if (g_AutoSubBTipPhoto == AutoStepTipPhoto.StepDone)
                        {
                            g_AutoBTrayUnloadStep = AutoTrayUnloadStep.Step6;
                        }
                        else if (g_AutoSubBTipPhoto == AutoStepTipPhoto.StepPhotoNg)
                        {
                            OneKeyMoveProcess.MachinePauseFlag = true;
                            OneKeyMoveProcess.StepStr = "G3下方拍照NG";
                            g_AutoBTrayUnloadStep = AutoTrayUnloadStep.Step2;
                        }
                    }
                    break;
                case AutoTrayUnloadStep.Step6:
                    {
                        if (true)
                        {
                            g_AutoSubBTipPhoto = AutoStepTipPhoto.Step0;
                            g_AutoBTrayUnloadStep = AutoTrayUnloadStep.Step7;
                        }
                    }
                    break;
                case AutoTrayUnloadStep.Step7:
                    {
                        Logic_SubBTipPhoto(BTrayMat.Pro);                  // 成品 下相机拍照
                        if (g_AutoSubBTipPhoto == AutoStepTipPhoto.StepDone)
                        {
                            g_AutoBTrayUnloadStep = AutoTrayUnloadStep.Step10;
                        }
                        else if (g_AutoSubBTipPhoto == AutoStepTipPhoto.StepPhotoNg)
                        {
                            OneKeyMoveProcess.MachinePauseFlag = true;
                            OneKeyMoveProcess.StepStr = "成品下方拍照NG";
                            g_AutoBTrayUnloadStep = AutoTrayUnloadStep.Step6;
                        }
                    }
                    break;
                case AutoTrayUnloadStep.Step10:
                    {
                        if (Memory.BUnloadGripMatOK)
                        {
                            if (IsBNGTrayReady())
                            {
                                MotPara.BNgTray.WrokingMatCount++;
                                g_AutoNgPlatePutStep = AutoNgPlatePutStep.Step0;
                                g_AutoBTrayUnloadStep = AutoTrayUnloadStep.Step10_1;
                            }

                        }
                        else
                        {
                            if (IsBTrayReady(BProSiloIndex))
                            {
                                MotPara.BProTray.WrokingMatCount++;
                                g_AutoSubBTrayPhoto = AutoStepTrayPhoto.Step0;
                                g_AutoBTrayUnloadStep = AutoTrayUnloadStep.Step11;
                            }

                        }
                    }
                    break;
                case AutoTrayUnloadStep.Step10_1:
                    {
                        int PutIndex = MotPara.BNgTray.WrokingMatCount;
                        NGTrayPutSubStep(PutIndex);     //NG 成品料盘放来哦
                        if (g_AutoNgPlatePutStep == AutoNgPlatePutStep.StepDone)
                        {
                            Memory.BAllTipScanDone = false;
                            Array.Clear(Memory.BTipStatueArry, 0, Memory.BTipStatueArry.Length);
                            g_AutoBTrayUnloadStep = AutoTrayUnloadStep.StepDone;
                        }
                        else if (g_AutoNgPlatePutStep == AutoNgPlatePutStep.StepAllNgDone)
                        {
                            AlarmManager.AddAlarm("NG料盘已无可用穴位", level: 2, source: "B侧料盘模块");
                            Memory.NgTrayWorkDone = true;
                            OneKeyMoveProcess.MachinePauseFlag = true;
                            OneKeyMoveProcess.StepStr = "NG料盘已无可用穴位";
                            g_AutoBTrayUnloadStep = AutoTrayUnloadStep.Step10;
                        }
                        else if (g_AutoNgPlatePutStep == AutoNgPlatePutStep.StepSingleDone)
                        {
                            OneKeyMoveProcess.MachinePauseFlag = true;
                            OneKeyMoveProcess.StepStr = "该穴位不容许放料";
                            g_AutoBTrayUnloadStep = AutoTrayUnloadStep.Step10;
                        }
                    }
                    break;
                case AutoTrayUnloadStep.Step11:
                    {
                        int Photoindex = MotPara.BProTray.WrokingMatCount;
                        Logic_SubBTrayPhoto(BTrayMat.Pro, Photoindex);     //成品料仓穴位拍照
                        if (g_AutoSubBTrayPhoto == AutoStepTrayPhoto.StepDone)
                        {
                            g_AutoBTrayUnloadStep = AutoTrayUnloadStep.Step15;
                        }
                        else if (g_AutoSubBTrayPhoto == AutoStepTrayPhoto.StepAllNgDone)
                        {
                            AlarmManager.AddAlarm("B成品料仓已无可用穴位", level: 2, source: "B侧料盘模块");
                            Memory.CruWorkingWrokDone[BProSiloIndex] = true;

                            OneKeyMoveProcess.MachinePauseFlag = true;
                            OneKeyMoveProcess.StepStr = "B成品穴位拍照NG";

                            g_AutoBTrayUnloadStep = AutoTrayUnloadStep.Step10;
                        }
                        else if (g_AutoSubBTrayPhoto == AutoStepTrayPhoto.StepSingleDone)
                        {
                            OneKeyMoveProcess.MachinePauseFlag = true;
                            OneKeyMoveProcess.StepStr = "B成品穴位拍照NG";
                            g_AutoBTrayUnloadStep = AutoTrayUnloadStep.Step10;
                        }
                    }
                    break;
                case AutoTrayUnloadStep.Step15:
                    {

                        if (true)
                        {
                            g_AutoSubBTrayPhoto = AutoStepTrayPhoto.Step0;
                            g_AutoBTrayUnloadStep = AutoTrayUnloadStep.Step16;
                        }
                    }
                    break;
                case AutoTrayUnloadStep.Step16:
                    {
                        int Photoindex = MotPara.BProTray.WrokingMatCount;
                        Logic_SubBTrayPhoto(BTrayMat.G3, Photoindex);         //G3成品穴位拍照
                        if (g_AutoSubBTrayPhoto == AutoStepTrayPhoto.StepDone)
                        {
                            g_AutoBTrayUnloadStep = AutoTrayUnloadStep.Step20;
                        }
                        else if (g_AutoSubBTrayPhoto == AutoStepTrayPhoto.StepAllNgDone)
                        {
                            AlarmManager.AddAlarm("B成品料仓已无可用穴位", level: 2, source: "B侧料盘模块");
                            Memory.CruWorkingWrokDone[BProSiloIndex] = true;   // 让 SiloWork 退盘换盘

                            OneKeyMoveProcess.MachinePauseFlag = true;
                            OneKeyMoveProcess.StepStr = "BG3穴位拍照NG";

                            g_AutoBTrayUnloadStep = AutoTrayUnloadStep.Step10;
                        }
                        else if (g_AutoSubBTrayPhoto == AutoStepTrayPhoto.StepSingleDone)
                        {
                            OneKeyMoveProcess.MachinePauseFlag = true;
                            OneKeyMoveProcess.StepStr = "BG3穴位拍照NG";

                            g_AutoBTrayUnloadStep = AutoTrayUnloadStep.Step10;
                        }
                    }
                    break;
                case AutoTrayUnloadStep.Step20:
                    {
                        if (true)
                        {
                            g_AutoProTrayPutStep = AutoProTrayPutStep.Step0;
                            g_AutoBTrayUnloadStep = AutoTrayUnloadStep.Step21;
                        }
                    }
                    break;
                case AutoTrayUnloadStep.Step21:
                    {
                        BTrayPutStep();
                        if (g_AutoProTrayPutStep == AutoProTrayPutStep.StepDone)
                        {
                            Memory.BAllTipScanDone = false;
                            Array.Clear(Memory.BTipStatueArry, 0, Memory.BTipStatueArry.Length);
                            g_AutoBTrayUnloadStep = AutoTrayUnloadStep.StepDone;
                        }
                    }
                    break;

            }


        }

        /// <summary>
        /// Tray盘上方拍照流程
        /// </summary>
        /// <param name="mat">拍哪一盘：Cap 底盖盘 / Pro 成品盘</param>
        /// <param name="PhotoIndex">本次要拍的穴位号（1 起）</param>
        public static void Logic_SubBTrayPhoto(BTrayMat mat, int PhotoIndex)
        {
            PickPutPos PickPosWork = GetBPickPutPara(mat);
            TrayPara trayPara = GetBTrayPara(mat);
            VisionAbstract InspectPick = null;
            int BasePhotoPosIndex = 0; //基准拍照位置序号
            int matIdx = (int)mat;
            if (mat == BTrayMat.Cap)
            {
                InspectPick = MainData.BTrayUpCamDeal.ToolList[0];
                BasePhotoPosIndex = 0;
            }
            else if (mat == BTrayMat.Pro)
            {
                InspectPick = MainData.BTrayUpCamDeal.ToolList[1];
                BasePhotoPosIndex =1;

            }
            else if (mat == BTrayMat.G3)
            {
                InspectPick = MainData.BTrayUpCamDeal.ToolList[2];
                BasePhotoPosIndex = 0;
            }
            int totalNum = trayPara.FeedTray.RowNo * trayPara.FeedTray.ColNo;

            switch (g_AutoSubBTrayPhoto)
            {
                case AutoStepTrayPhoto.Step0:
                    {
                        g_AutoSubBTrayPhoto = AutoStepTrayPhoto.Step1;
                    }
                    break;
                case AutoStepTrayPhoto.Step1:
                    {
                        //盘参数没配，计数超限
                        if (totalNum <= 0 || PhotoIndex > totalNum)
                        {
                            g_AutoSubBTrayPhoto = AutoStepTrayPhoto.StepAllNgDone;
                            return;
                        }
                        //状态盘不是 Init（已经拍过/取走/无料）→ 换下一个穴位
                        if (trayPara.FeedTray.Status生产盘[PhotoIndex] != (int)LFMapUserControl.LFStatus.Init)
                        {
                            g_AutoSubBTrayPhoto = AutoStepTrayPhoto.StepSingleDone;
                            return;
                        }
                        //计算拍照位置
                        if (!trayPara.FindTrayTargetPos(PhotoIndex, BasePhotoPosIndex))
                        {
                            g_AutoSubBTrayPhoto = AutoStepTrayPhoto.StepAllNgDone;
                            return;
                        }
                        g_AutoSubBTrayPhoto = AutoStepTrayPhoto.Step2;
                    }
                    break;
                case AutoStepTrayPhoto.Step2:
                    {
                        //===== 2026-12-18 修改：XY 移动前增加必要条件「右搬运三个吸头Z都高于安全高度」CanRightCarryAutoRun()（旧条件保留在下面注释里）=====
                        //【修改前原文】if (AllRightCarryStop())
                        if (AllRightCarryStop() && CanRightCarryAutoRun())
                        {

                            double PhotoX = trayPara.FeedTray.TargetXArry[BasePhotoPosIndex];
                            double PhotoY = trayPara.FeedTray.TargetYArry[BasePhotoPosIndex];

                            MainData.RightCarryX.MoveAbsPosBaseAuto(PhotoX);
                            MainData.RightCarryY.MoveAbsPosBaseAuto(PhotoY);

                            PickPosWork.UpPhotoX = PhotoX;
                            PickPosWork.UpPhotoY = PhotoY;

                            g_AutoSubBTrayPhoto = AutoStepTrayPhoto.Step3;
                        }
                    }
                    break;
                case AutoStepTrayPhoto.Step3:
                    {
                        if (AllRightCarryStop())
                        {
                            MainData.RightCarryZ4.MoveAbsPosBaseAuto(trayPara.BasePosList[BasePhotoPosIndex].PosZ);
                            g_AutoSubBTrayPhoto = AutoStepTrayPhoto.Step4;
                        }

                    }
                    break;
                case AutoStepTrayPhoto.Step4:
                    {
                        if (AllRightCarryStop() && BTrayPickPhotoTimer.DelayS(0.2))
                        {
                            InspectPick.ResetALgo();
                            MainData.SsetSingleCamPara(MainData.BTrayUpCam, InspectPick.CamPara);
                            MainData.BTrayUpCam.SoftTrigger();
                            g_AutoSubBTrayPhoto = AutoStepTrayPhoto.Step5;
                        }
                    }
                    break;
                case AutoStepTrayPhoto.Step5:
                    {
                        if (InspectPick.AlgoDone && InspectPick.AlgoOK)
                        {
                            g_AutoSubBTrayPhoto = AutoStepTrayPhoto.Step6;
                        }
                        else if (InspectPick.AlgoDone && !InspectPick.AlgoOK)
                        {
                            g_AutoSubBTrayPhoto = AutoStepTrayPhoto.Step5_1;
                        }
                    }
                    break;
                case AutoStepTrayPhoto.Step6:
                    {
                        PickPosWork.UpImageX = InspectPick.AlgoReasult.Col[0];
                        PickPosWork.UpImageY = InspectPick.AlgoReasult.Row[0];

                        PickPosWork.UpPoint = MainData.BTrayUpNpoint;
                        PickPosWork.DownPoint = MainData.BTrayDownNpoint;

                        PickPosWork.DownPhotoX = PickPosWork.RotatePara.RPhototX;
                        PickPosWork.DownPhotoY = PickPosWork.RotatePara.RPhototY;

                        PickPosWork.OutPutOffsetR = InspectPick.AlgoReasult.ResultDR[0];

                        string PickString = "";
                        if (mat == BTrayMat.Cap)
                        {
                            PickPosWork.DownImageX = PickPosWork.RotatePara.RCenterX;
                            PickPosWork.DownImageY = PickPosWork.RotatePara.RCenterY;
                            PickPosWork.FindPickPos();
                            PickString = $"BTray【{BMatName(mat)}】取料定位  "
                              + $"{BMatName(mat)}  穴位:{PhotoIndex}/{totalNum}  基准拍照位:{BasePhotoPosIndex}  "
                              //1、上方图像信息（实测图像坐标 + 实际拍照位置 + 9点标定换算后的世界偏差）
                              + $"上方图像:({PickPosWork.UpImageX:F2},{PickPosWork.UpImageY:F2})  "
                              + $"上拍照位:({PickPosWork.UpPhotoX:F3},{PickPosWork.UpPhotoY:F3})  "
                              + $"上视偏差:({PickPosWork.UpWorldDX:F3},{PickPosWork.UpWorldDY:F3})  "
                              //2、下方图像信息（本流程未用下相机：实测值为0，真正参与计算的是示教基准）
                              + $"下方图像:({PickPosWork.DownImageX:F2},{PickPosWork.DownImageY:F2})  "
                              + $"下方基准:({PickPosWork.UpDownRalte.DownImageX:F2},{PickPosWork.UpDownRalte.DownImageY:F2})  "
                              + $"下视偏差:({PickPosWork.DownWorldDX:F3},{PickPosWork.DownWorldDY:F3})  "
                              //3、取料位置（FindPickPos 算出来的最终 X/Y，以及取料角度）
                              + $"【取料位置(X-Y-R):({PickPosWork.OutTaregtX:F3},{PickPosWork.OutTaregtY:F3},  "
                              + $"R:{PickPosWork.OutTargetDeg:F2})】";
                        }
                        else
                        {
                           // PickPosWork.FindPutPlatePos();

                            PickPosWork.DownImageX = PickPosWork.RotatePara.RCenterX;
                            PickPosWork.DownImageY = PickPosWork.RotatePara.RCenterY;
                            PickPosWork.FindPickPos();

                            PickString = $"BTray【{BMatName(mat)}】放料定位  "
                             + $"{BMatName(mat)}  穴位:{PhotoIndex}/{totalNum}  基准拍照位:{BasePhotoPosIndex}  "
                             //1、上方图像信息（实测图像坐标 + 实际拍照位置 + 9点标定换算后的世界偏差）
                             + $"上方图像:({PickPosWork.UpImageX:F2},{PickPosWork.UpImageY:F2})  "
                             + $"上拍照位:({PickPosWork.UpPhotoX:F3},{PickPosWork.UpPhotoY:F3})  "
                             + $"上视偏差:({PickPosWork.UpWorldDX:F3},{PickPosWork.UpWorldDY:F3})  "
                             //2、下方图像信息（本流程未用下相机：实测值为0，真正参与计算的是示教基准）
                             + $"下方图像:({PickPosWork.DownImageX:F3},{PickPosWork.DownImageY:F3})  "
                             + $"下方基准:({PickPosWork.UpDownRalte.DownImageX:F2},{PickPosWork.UpDownRalte.DownImageY:F2})  "
                             + $"下视偏差:({PickPosWork.DownWorldDX:F3},{PickPosWork.DownWorldDY:F3})  "
                             //3、取料位置（FindPickPos 算出来的最终 X/Y，以及取料角度）
                             + $"【放料位置(X-Y-R):({PickPosWork.OutTaregtX:F3},{PickPosWork.OutTaregtY:F3}, "
                             + $"R:{PickPosWork.OutTargetDeg:F2})】";
                        }

                        Logger.GetInstance().Info(PickString);
                        if (mat != BTrayMat.Pro)
                        {
                            trayPara.FeedTray.Status生产盘[trayPara.WrokingMatCount] = (int)LFMapUserControl.LFStatus.PhotoOK;
                        }
                        g_AutoSubBTrayPhoto = AutoStepTrayPhoto.StepDone;

                    }
                    break;
                case AutoStepTrayPhoto.Step5_1:   //NG处理
                    {
                        Memory.g_BTrayPhotoFail[matIdx]++;
                        if (Memory.g_BTrayPhotoFail[matIdx] > Para_System.i上方相机定位NG次数)
                        {
                            Memory.g_BTrayPhotoFail[matIdx] = 0;
                            trayPara.FeedTray.Status生产盘[trayPara.WrokingMatCount] = (int)LFMapUserControl.LFStatus.PhotoNg;
                            AlarmManager.AddAlarm($"{BMatName(mat)} 取料定位拍照连续NG", level: 1, source: "BTray盘取料(放料)模块");
                            g_AutoSubBTrayPhoto = AutoStepTrayPhoto.StepSingleDone;
                        }
                        else
                        {
                            AlarmManager.AddAlarm($"{BMatName(mat)} 取料定位拍照连续NG", level: 1, source: "BTray盘取料(放料)模块");
                            g_AutoSubBTrayPhoto = AutoStepTrayPhoto.Step4;      //重拍
                        }
                    }
                    break;

            }

        }

        /// <summary>
        /// B中转Tray盘取料
        /// </summary>
        private static void LogicSubBTempTrayG3Pick()
        {
            switch (g_AutoSubTempPlatePickStep)
            {
                case AutoTempPlatePickStep.Step0:     // XY 到中转盘穴位
                    {
                        if (AllRightCarryStop() && CanRightCarryAutoRun())
                        {
                            if (Memory.CurPickTemplate != 0 && Memory.CurPickTemplate != 1) return;

                            if (Memory.CurPickTemplate == 0)
                            {
                                CurTempTray = MotPara.TempATray;
                            }
                            if (Memory.CurPickTemplate == 1)
                            {
                                CurTempTray = MotPara.TempBTray;
                            }

                            if (CurTempTray.FindTempPickNum(ref CurTempIndex, Memory.StringUnlodeLensCode))
                            {
                                CurTempTray.FindTrayTargetPos(CurTempIndex, 1);
                                MainData.RightCarryX.MoveAbsPosBaseAuto(CurTempTray.FeedTray.TargetXArry[1]);
                                MainData.RightCarryY.MoveAbsPosBaseAuto(CurTempTray.FeedTray.TargetYArry[1]);
                                MainData.RightCarryR1.MoveAbsPosBaseAuto(0);
                                BTemplatePickTimer.ReSet();
                                g_AutoSubTempPlatePickStep = AutoTempPlatePickStep.Step1;
                                //===== 2026-12-21 修改：把占位注释“//日志输出”替换为正式取料位置日志（中转盘穴位计算位置）=====
                                Logger.GetInstance().Info($"B中转Tray G3取料  {(Memory.CurPickTemplate == 0 ? "TempATray" : "TempBTray")}  穴位:{CurTempIndex}  基准位:1  【取料位置(X-Y):({CurTempTray.FeedTray.TargetXArry[1]:F3},{CurTempTray.FeedTray.TargetYArry[1]:F3})】");
                            }
                        }
                    }
                    break;

                case AutoTempPlatePickStep.Step1:     // Z1 下探
                    {
                        if (RightXYRStop() && MainData.RightCarryZ1.m_bNormalStop && BTemplatePickTimer.DelayS(BTrayMoveDelay))
                        {
                            MainData.RightCarryZ1.MoveAbsPosBaseAuto(CurTempTray.BasePosList[1].PosZ);
                            BTrayTimer.ReSet();
                            g_AutoSubTempPlatePickStep = AutoTempPlatePickStep.Step2;
                        }
                    }
                    break;

                case AutoTempPlatePickStep.Step2:     // 开 R1 真空
                    {
                        if (MainData.RightCarryZ1.m_bNormalStop && BTrayTimer.DelayS(BTrayMoveDelay))
                        {
                            Logic.SetOutPutOn(MainData.Output_右搬运R1吸真空);
                            Logic.SetOutPutOff(MainData.Output_右搬运R1破真空);
                            BTrayTimer.ReSet();
                            g_AutoSubTempPlatePickStep = AutoTempPlatePickStep.Step3;
                        }
                    }
                    break;

                case AutoTempPlatePickStep.Step3:     // 吸稳 → 提到等待高度
                    {
                        if (MainData.RightCarryZ1.m_bNormalStop && BTrayTimer.DelayS(BTrayGripDelay))
                        {
                            MainData.RightCarryZ1.MoveAbsPosBaseAuto(BStaionPos.LensTipWaitZ);
                            g_AutoSubTempPlatePickStep = AutoTempPlatePickStep.Step4;
                        }
                    }
                    break;

                case AutoTempPlatePickStep.Step4:     // 取完：穴位置 Done、清码
                    {
                        if (MainData.RightCarryZ1.m_bNormalStop)
                        {
                            Memory.BG3TipHaveMat = true;
                            CurTempTray.ReSetTempPickDone(CurTempIndex);
                            g_AutoSubTempPlatePickStep = AutoTempPlatePickStep.StepDone;
                        }
                    }
                    break;
            }
        }

       /// <summary>
      /// 底盖取料流程
      /// </summary>
        public static void Logic_SubBCapTrayPick()
        {
            YKAxis headZ = MainData.RightCarryZ3;
            PickPutPos PickPosWork = MainData.PickCapPro;

            switch (g_AutoSubBCapTrayPick)
            {
                case AutoStepTrayPick.Step0:
                    {
                        if (AllCarryAxisStop())
                        {
                            Logic.SetOutPutOff(MainData.Output_右搬运R3吸真空);
                            Logic.SetOutPutOff(MainData.Output_右搬运R3破真空);
                            g_AutoSubBCapTrayPick = AutoStepTrayPick.Step0_1;
                        }
                    }
                    break;
                case AutoStepTrayPick.Step0_1:     //Z 下探到取料高度（= 该料基准点的 PosZ）
                    {
                        //===== 2026-12-18 修改：XY 移动前增加必要条件「右搬运三个吸头Z都高于安全高度」CanRightCarryAutoRun()（旧条件保留在下面注释里）=====
                        //【修改前原文】if (AllRightCarryStop())
                        if (AllRightCarryStop() && CanRightCarryAutoRun())
                        {
                            double PickX = PickPosWork.OutTaregtX;
                            double PickY = PickPosWork.OutTaregtY;
                            double PickR = BPickPutPara.PickCapR+ PickPosWork.OutPutOffsetR;
                            //===== 2026-12-28 修改：B 侧底盖 Tray 取料移动前补日志：记录最终取料位置 X/Y/R、视觉定位值、取料R基点(PickCapR)与R补偿，方便现场核对 =====
                            Logger.GetInstance().Info($"BTray取料 {BMatName(BTrayMat.Cap)}  穴位:{GetBTrayPara(BTrayMat.Cap).WrokingMatCount}  【取料位置(X-Y-R):({PickX:F3},{PickY:F3},{PickR:F3})】  视觉位置(X-Y):({PickPosWork.OutTaregtX:F3},{PickPosWork.OutTaregtY:F3})  取料R基点:{BPickPutPara.PickCapR:F3}  R补偿:{PickPosWork.OutPutOffsetR:F3}");

                            MainData.RightCarryX.MoveAbsPosBaseAuto(PickX);
                            MainData.RightCarryY.MoveAbsPosBaseAuto(PickY);
                            MainData.RightCarryR3.MoveAbsPosBaseAuto(PickR);

                            g_AutoSubBCapTrayPick = AutoStepTrayPick.Step1;
                        }
                    }
                    break;
                case AutoStepTrayPick.Step1:     //Z 下探到取料高度（= 该料基准点的 PosZ）
                    {
                        if (AllRightCarryStop() && headZ.m_bNormalStop)
                        {
                            BTrayPickTimer.ReSet();
                            headZ.MoveAbsPosBaseAuto(BPickPutPara.PickCapZ);
                            g_AutoSubBCapTrayPick = AutoStepTrayPick.Step2;
                        }
                    }
                    break;
                case AutoStepTrayPick.Step2:     //抓 / 吸：外壳电动夹爪夹紧，G2/G3 开真空（Z 停稳并过了起速延时后才动作）
                    {
                        if (headZ.m_bNormalStop && BTrayPickTimer.DelayS(MoveStartDelay))
                        {
                            Logic.SetOutPutOn(MainData.Output_右搬运R3吸真空);
                            Logic.SetOutPutOff(MainData.Output_右搬运R3破真空);
                            g_AutoSubBCapTrayPick = AutoStepTrayPick.Step3;
                        }
                    }
                    break;
                case AutoStepTrayPick.Step3:     //抓稳延时后 Z 提到该料的等待高度
                    {
                        if (headZ.m_bNormalStop && BTrayPickTimer.DelayS(PickGripDelay))
                        {
                            headZ.MoveAbsPosBaseAuto(BStaionPos.CapTipWaitZ);
                            g_AutoSubBCapTrayPick = AutoStepTrayPick.Step4;
                        }
                    }
                    break;
                case AutoStepTrayPick.Step4:     //料已提到等待高度 → 本件取完
                    {
                        if (headZ.m_bNormalStop)
                        {
                            Memory.BLoadCapTipHaveMat = true;
                            MotPara.BCapTray.FeedTray.Status生产盘[MotPara.BCapTray.WrokingMatCount] = (int)LFMapUserControl.LFStatus.Done;    //该穴位已取走
                            g_AutoSubBCapTrayPick = AutoStepTrayPick.StepDone;
                        }
                    }
                    break;
            }


        }

        /// <summary>
        /// B工位吸头拍照子流程
        /// </summary>
        /// <param name="mat"></param>
        public static void Logic_SubBTipPhoto(BTrayMat mat)
        {
            int matIdx = (int)mat;
            YKAxis headZ = GetBHeadZ(mat);
            VisionAbstract InspectDonwn = null;
            PickPutPos PickPosWork = GetBPickPutPara(mat);
            if (mat == BTrayMat.G3)
            {
                InspectDonwn = MainData.BTrayDonwCamDeal.ToolList[2];
            }
            else if (mat == BTrayMat.Pro)
            {
                InspectDonwn = MainData.BTrayDonwCamDeal.ToolList[1];
            }
            else if (mat == BTrayMat.Cap)
            {
                InspectDonwn = MainData.BTrayDonwCamDeal.ToolList[0];
            }

            switch (g_AutoSubBTipPhoto)
            {
                case AutoStepTipPhoto.Step0:     //XY 移到下相机上方（Z 保持当前高度）
                    {
                        if (AllRightCarryStop() && CanRightCarryAutoRun())
                        {
                            if (mat != BTrayMat.Cap && Memory.BTipStatueArry[(int)mat] != (int)TipStaute.ScaneOK)  //不是扫码OK状态
                            {
                                g_AutoSubBTipPhoto = AutoStepTipPhoto.StepDone;
                                return;
                            }
                            if (mat != BTrayMat.G3)
                            {
                                double TargetX = GetDownPhotoX(mat);
                                double TargetY = GetDownPhotoY(mat);
                                MainData.RightCarryX.MoveAbsPosBaseAuto(TargetX);
                                MainData.RightCarryY.MoveAbsPosBaseAuto(TargetY);
                                MoveBHeadR(mat, GetDownPhotoR(mat));
                                BTrayDownPhotoTimer.ReSet();
                                g_AutoSubBTipPhoto = AutoStepTipPhoto.Step1;
                            }
                            else
                            {
                                double TargetX = GetDownPhotoX(mat);
                                MainData.RightCarryX.MoveAbsPosBaseAuto(GetDownPhotoX(mat));
                                g_AutoSubBTipPhoto = AutoStepTipPhoto.Step0_1;
                            }

                        }
                    }
                    break;
                case AutoStepTipPhoto.Step0_1:     //XY 到位后 Z 下到拍照高度
                    {
                        if (AllRightCarryStop() && CanRightCarryAutoRun())
                        {
                            MainData.RightCarryY.MoveAbsPosBaseAuto(GetDownPhotoY(mat));
                            MoveBHeadR(mat, GetDownPhotoR(mat));
                            BTrayDownPhotoTimer.ReSet();
                            g_AutoSubBTipPhoto = AutoStepTipPhoto.Step1;
                        }
                    }
                    break;
                case AutoStepTipPhoto.Step1:     //XY 到位后 Z 下到拍照高度
                    {
                        if (AllRightCarryStop() && BTrayDownPhotoTimer.DelayS(BTrayMoveDelay))
                        {
                            Memory.SencondBPhotoFlag = false;
                            headZ.MoveAbsPosBaseAuto(GetDownPhotoZ(mat));
                            BTrayDownPhotoTimer.ReSet();
                            g_AutoSubBTipPhoto = AutoStepTipPhoto.Step2;
                        }
                    }
                    break;
                case AutoStepTipPhoto.Step2:     //Z 停稳 → 触发下相机
                    {
                        if (headZ.m_bNormalStop && BTrayDownPhotoTimer.DelayS(BTrayMoveDelay))
                        {
                        
                            InspectDonwn.ResetALgo();
                            MainData.SsetSingleCamPara(MainData.BTrayDownCam, InspectDonwn.CamPara);
                            MainData.BTrayDownCam.SoftTrigger();
                            g_AutoSubBTipPhoto = AutoStepTipPhoto.Step3;
                        }
                    }
                    break;
                case AutoStepTipPhoto.Step3:     //等下方拍照结果
                    {
                        if (InspectDonwn.AlgoDone)
                        {
                            if (InspectDonwn.AlgoOK)
                            {
                                PickPosWork.DownImageX = InspectDonwn.AlgoReasult.Col[0];
                                PickPosWork.DownImageY = InspectDonwn.AlgoReasult.Row[0];

                                PickPosWork.OutPutOffsetX = InspectDonwn.AlgoReasult.ResultDX[0];
                                PickPosWork.OutPutOffsetY = InspectDonwn.AlgoReasult.ResultDY[0];
                                PickPosWork.OutPutOffsetR = InspectDonwn.AlgoReasult.ResultDR[0];
                                if (mat == BTrayMat.Cap)
                                {
                                    if (Para_System.bUseSencondPhoto && Memory.SencondBPhotoFlag)
                                    {
                                        Memory.SencondBPhotoFlag = true;
                                        g_AutoSubBTipPhoto = AutoStepTipPhoto.Step3_1;
                                        return;
                                    }
                                }
                                g_AutoSubBTipPhoto = AutoStepTipPhoto.Step4;
                            }
                            else
                            {
                                g_AutoSubBTipPhoto = AutoStepTipPhoto.Step4;
                            }
                        }
                    }
                    break;
                case AutoStepTipPhoto.Step3_1:     
                    {
                        if (AllRightCarryStop())
                        {
                            MoveBHeadR(mat, GetDownPhotoR(mat)+ PickPosWork.OutPutOffsetR);
                            g_AutoSubBTipPhoto = AutoStepTipPhoto.Step2;
                        }
                    }
                    break;
                case AutoStepTipPhoto.Step4:     //等结果
                    {
                        if (headZ.m_bNormalStop)
                        {
                            if (mat == BTrayMat.G3)
                            {
                                headZ.MoveAbsPosBaseAuto(BStaionPos.LensTipWaitZ);
                            }
                            if (mat == BTrayMat.Pro)
                            {
                                headZ.MoveAbsPosBaseAuto(BStaionPos.GripWaitZ);
                            }
                            if (mat == BTrayMat.Cap)
                            {
                                headZ.MoveAbsPosBaseAuto(BStaionPos.CapTipWaitZ);
                            }

                            if (InspectDonwn.AlgoOK)
                            {
                                Memory.BTipStatueArry[matIdx] = (int)TipStaute.DownPhotoOK;
                                g_AutoSubBTipPhoto = AutoStepTipPhoto.StepDone;
                            }
                            else
                            {
                                g_AutoSubBTipPhoto = AutoStepTipPhoto.StepPhotoNg;
                            }
                            
                        }
                    }
                    break;
            }

        }


        public static void Logic_BTipScanMain()
        {

            if (Logic.MachinePauseFlag) return;

            switch (g_AutoBTipScanMainStep)
            {
                case AutoTipScanMainStep.Step0:
                    {
                        if (Memory.BAllTipScanDone || Memory.BFeedTipPutReady) return;

                        if (!Para_System.bUseScaneCheck)//是否启用扫码枪
                        {
                            Memory.BAllTipScanDone = true;
                            Memory.BTipStatueArry[(int)BTrayMat.G3] = (int)TipStaute.ScaneOK;
                            Memory.BTipStatueArry[(int)BTrayMat.Pro] = (int)TipStaute.ScaneOK;
                            g_AutoBTipScanMainStep = AutoTipScanMainStep.StepDone;
                            return;
                        }
                        g_AutoBTipScanMainStep = AutoTipScanMainStep.Step1;

                    }
                    break;
                #region 1、 成品夹爪开始扫码
                case AutoTipScanMainStep.Step1:
                    {
                        if (Memory.BUnloadGripHaveMat)
                        {
                            g_AutoSubBProScan = AutoTipScanSubStep.Step0;
                         
                            g_AutoBTipScanMainStep = AutoTipScanMainStep.Step2;
                        }
                    }
                    break;
                case AutoTipScanMainStep.Step2:
                    {
                        BTrayProScanStep();
                        if (g_AutoSubBProScan == AutoTipScanSubStep.StepDone)
                        {
                            g_AutoBTipScanMainStep = AutoTipScanMainStep.Step5;
                        }
                    }
                    break;

                #endregion

                #region  2、G3开始扫码
                case AutoTipScanMainStep.Step5:
                    {
                        if (Memory.BG3TipHaveMat)
                        {
                            g_AutoSubG3ProScan = AutoTipScanSubStep.Step0;
                            g_AutoBTipScanMainStep = AutoTipScanMainStep.Step6;
                        }
                    }
                    break;
                case AutoTipScanMainStep.Step6:
                    {
                        BTrayG3ScanStep();
                        if (g_AutoSubG3ProScan == AutoTipScanSubStep.StepDone)
                        {
                            g_AutoBTipScanMainStep = AutoTipScanMainStep.Step10;
                        }
                    }
                    break;

                #endregion
                case AutoTipScanMainStep.Step10:
                    {
                        if (true)
                        {
                            Memory.BAllTipScanDone = true;
                            g_AutoBTipScanMainStep = AutoTipScanMainStep.StepDone;
                        }
                    }
                    break;


            }

        }



        /// <summary>
        /// G3扫码流程
        /// </summary>
        private static void BTrayG3ScanStep()
        {
            YKAxis rotAxis = MainData.RightCarryR1;

            switch (g_AutoSubG3ProScan)
            {
                case AutoTipScanSubStep.Step0:     // 枪走到 G3 扫码位 + Z1 降到扫码高度 + R 回起始角
                    {
                        if (MainData.RightScanX.m_bNormalStop && MainData.RightScanY.m_bNormalStop
                            && MainData.RightCarryZ1.m_bNormalStop && rotAxis.m_bNormalStop)
                        {
                            //扫码位读参数页「下料扫码位」的 G3 那一组（PickPutPara.ini 的 UnFeedScanX/Y/Z[1]）：
                            //   X/Y = 扫码枪 RightScanX/RightScanY 的绝对坐标；Z = Z1 下探到的扫码高度
                            MainData.RightScanX.MoveAbsPosBaseAuto(GetScanX(BHeadG3));
                            MainData.RightScanY.MoveAbsPosBaseAuto(GetScanY(BHeadG3));
                            MainData.RightCarryZ1.MoveAbsPosBaseAuto(GetScanZ(BHeadG3));
                            rotAxis.MoveAbsPosBaseAuto(BTrayScanStartDeg);
                            g_AutoSubG3ProScan = AutoTipScanSubStep.Step1;
                        }
                    }
                    break;

                case AutoTipScanSubStep.Step1:     // 触发扫码枪，R 开始转一圈
                    {
                        if (MainData.RightScanX.m_bNormalStop && MainData.RightScanY.m_bNormalStop
                            && MainData.RightCarryZ1.m_bNormalStop
                            && rotAxis.m_bNormalStop && BTrayG3ScaneTimer.DelayS(BTrayMoveDelay))
                        {
                            if (!rotAxis.MoveRelPosBaseAuto(BTrayScanRotateDeg)) break;
                            MainData.UnFeedScanner.ScannerDone = false;
                            MainData.UnFeedScanner.ScannerOK = false;
                            MainData.UnFeedScanner.SoftTrigger();
                            g_AutoSubG3ProScan = AutoTipScanSubStep.Step2;
                        }
                    }
                    break;

                case AutoTipScanSubStep.Step2:     // 转圈中：读到就停
                    {
                        if (BTrayReadCode())
                        {
                            BTrayG3ScaneTimer.ReSet();
                            g_BG3Code = MainData.UnFeedScanner.OutCodeStr[0];
                            g_BG3ScanRetry = 0;
                            g_BG3ScanOK = true;
                            g_AutoSubG3ProScan = AutoTipScanSubStep.Step4;
                        }
                        else if (BTrayG3ScaneTimer.DelayS(BTrayMoveDelay) && rotAxis.m_bNormalStop)
                        {
                            g_AutoSubG3ProScan = AutoTipScanSubStep.Step3;
                        }
                    }
                    break;
                case AutoTipScanSubStep.Step3:     // 一圈转完，等枪的最终结果
                    {
                        if (BTrayReadCode())
                        {
                            g_BG3Code = MainData.UnFeedScanner.OutCodeStr[0];
                            g_BG3ScanRetry = 0;
                            g_BG3ScanOK = true;

                       
                            g_AutoSubG3ProScan = AutoTipScanSubStep.Step4;
                        }
                        else if (BTrayTimer.DelayS(BTrayScanResultWait))
                        {
                            g_BG3ScanRetry++;
                            if (g_BG3ScanRetry < BTrayScanRetryLimit)
                            {
                                g_AutoSubG3ProScan = AutoTipScanSubStep.Step0;
                            }
                            else
                            {
                                g_BG3Code = "";
                                g_BG3ScanOK = false;

                                Memory.BTipStatueArry[(int)BTrayMat.G3] = (int)TipStaute.ScaneNG;
                                g_AutoSubG3ProScan = AutoTipScanSubStep.Step4;
                            }
                        }
                    }
                    break;

                case AutoTipScanSubStep.Step4:     // R 停稳 → 回起始角；Z1 同时提回等待高度
                    {
                        if (!rotAxis.m_bNormalStop)
                        {
                            rotAxis.StopMove();
                            break;
                        }
                        Memory.BTipStatueArry[(int)BTrayMat.G3] = (int)TipStaute.ScaneOK;
                        rotAxis.MoveAbsPosBaseAuto(BTrayScanStartDeg);
                        MainData.RightCarryZ1.MoveAbsPosBaseAuto(BStaionPos.LensTipWaitZ);   //扫完提回，别带着料走 XY
                        BTrayTimer.ReSet();
                        g_AutoSubG3ProScan = AutoTipScanSubStep.Step5;
                    }
                    break;

                case AutoTipScanSubStep.Step5:     // R 回位、Z1 提回等待高度 → 完成
                    {
                        if (rotAxis.m_bNormalStop && MainData.RightCarryZ1.m_bNormalStop)
                        {
                            g_AutoSubG3ProScan = AutoTipScanSubStep.StepDone;
                        }
                    }
                    break;
            }
        }

        /// <summary>
        /// 成品扫码流程
        /// </summary>
        private static void BTrayProScanStep()
        {
            YKGripperRot rotAxis = MainData.RightCarryGripperR;

            switch (g_AutoSubBProScan)
            {
                case AutoTipScanSubStep.Step0:     // 枪走到成品扫码位 + Z2 降到扫码高度 + R 回起始角
                    {
                        if (MainData.RightScanX.m_bNormalStop && MainData.RightScanY.m_bNormalStop
                            && MainData.RightCarryZ2.m_bNormalStop && rotAxis.m_bNormalStop)
                        {
                            MainData.RightScanX.MoveAbsPosBaseAuto(GetScanX(BTrayMat.Pro));
                            MainData.RightScanY.MoveAbsPosBaseAuto(GetScanY(BTrayMat.Pro));
                            MainData.RightCarryZ2.MoveAbsPosBaseAuto(GetScanZ(BTrayMat.Pro));
                            rotAxis.MoveAbsPosBaseAuto(BTrayScanStartDeg);
                            BTrayProScaneTimer.ReSet();
                            g_AutoSubBProScan = AutoTipScanSubStep.Step1;
                        }
                    }
                    break;

                case AutoTipScanSubStep.Step1:     // 触发扫码枪，R 开始转一圈
                    {
                        if (MainData.RightScanX.m_bNormalStop && MainData.RightScanY.m_bNormalStop
                            && MainData.RightCarryZ2.m_bNormalStop
                            && rotAxis.m_bNormalStop && BTrayProScaneTimer.DelayS(BTrayMoveDelay))
                        {
                            if (!rotAxis.MoveAbsPosBaseAuto(BTrayScanRotateDeg)) break;

                            MainData.UnFeedScanner.ScannerDone = false;
                            MainData.UnFeedScanner.ScannerOK = false;
                            MainData.UnFeedScanner.SoftTrigger();
                            g_AutoSubBProScan = AutoTipScanSubStep.Step2;
                        }
                    }
                    break;

                case AutoTipScanSubStep.Step2:     // 转圈中：读到就停
                    {
                        if (BTrayReadCode())
                        {
                            g_BProCode = MainData.UnFeedScanner.OutCodeStr[0];
                            g_BProScanRetry = 0;
                            g_BProScanOK = true;
                            g_AutoSubBProScan = AutoTipScanSubStep.Step4;
                        }
                        else if (BTrayTimer.DelayS(BTrayMoveDelay) && rotAxis.m_bNormalStop)
                        {
                            BTrayTimer.ReSet();
                            g_AutoSubBProScan = AutoTipScanSubStep.Step3;
                        }
                    }
                    break;

                case AutoTipScanSubStep.Step3:     // 一圈转完，等枪的最终结果
                    {
                        if (BTrayReadCode())
                        {
                            g_BProCode = MainData.UnFeedScanner.OutCodeStr[0];
                            g_BProScanRetry = 0;
                            g_BProScanOK = true;
                          
                            g_AutoSubBProScan = AutoTipScanSubStep.Step4;
                        }
                        else if (BTrayProScaneTimer.DelayS(BTrayScanResultWait))
                        {
                            g_BProScanRetry++;
                            if (g_BProScanRetry < BTrayScanRetryLimit)
                            {
                                g_AutoSubBProScan = AutoTipScanSubStep.Step0;           // 重扫
                            }
                            else
                            {
                                g_BProCode = "";
                                g_BProScanOK = false;
                                Memory.BTipStatueArry[(int)BTrayMat.Pro] = (int)TipStaute.ScaneNG;
                                g_AutoSubBProScan = AutoTipScanSubStep.Step4;
                            }
                        }
                    }
                    break;

                case AutoTipScanSubStep.Step4:     // R 停稳 → 回起始角；Z2 同时提回等待高度
                    {
                        if (!rotAxis.m_bNormalStop)
                        {
                            rotAxis.StopMove();
                            break;
                        }
                        Memory.BTipStatueArry[(int)BTrayMat.Pro] = (int)TipStaute.ScaneOK;
                        rotAxis.MoveAbsPosBaseAuto(BTrayScanStartDeg);
                        MainData.RightCarryZ2.MoveAbsPosBaseAuto(BStaionPos.GripWaitZ);      //扫完提回，别带着成品走 XY
                        g_AutoSubBProScan = AutoTipScanSubStep.Step5;
                    }
                    break;

                case AutoTipScanSubStep.Step5:     // R 回位、Z2 提回等待高度 → 完成
                    {
                        if (rotAxis.m_bNormalStop && MainData.RightCarryZ2.m_bNormalStop)
                        {
                            g_AutoSubBProScan = AutoTipScanSubStep.StepDone;
                        }
                    }
                    break;
            }
        }

        /// <summary>
        /// 成品Tray盘下料中
        /// </summary>
        private static void BTrayPutStep()
        {
            //TrayPara tray = MotPara.BProTray;
            switch (g_AutoProTrayPutStep)
            {
                case AutoProTrayPutStep.Step0:     // 有 G3 就先放 G3
                    {
                        //===== 2026-12-18 修改：XY 移动前增加必要条件「右搬运三个吸头Z都高于安全高度」CanRightCarryAutoRun()（旧条件保留在下面注释里）=====
                        //【修改前原文】if (AllRightCarryStop())
                        if (AllRightCarryStop() && CanRightCarryAutoRun())
                        {
                            double TargetX = MainData.PutG3ToTray.OutTaregtX;
                            double TargetY = MainData.PutG3ToTray.OutTaregtY;

                            MainData.RightCarryX.MoveAbsPosBaseAuto(TargetX);
                            MainData.RightCarryY.MoveAbsPosBaseAuto(TargetY);
                            //===== 2026-12-18 新增：放料R = 该吸头的下拍照R（G3吸头=UnFeedDownPhotoR[0]），放料前把 R 转回拍照姿态
                            MainData.RightCarryR1.MoveAbsPosBaseAuto(GetDownPhotoR(BTrayMat.G3));

                            BTrayProPutTimer.ReSet();
                            g_AutoProTrayPutStep = AutoProTrayPutStep.Step1;
                        }
                    }
                    break;

                case AutoProTrayPutStep.Step1:     // Z1 下探到 G3 基准点
                    {
                        if (AllRightCarryStop() && BTrayProPutTimer.DelayS(BTrayMoveDelay))
                        {
                            MainData.RightCarryZ1.MoveAbsPosBaseAuto(BPickPutPara.G3PutZ);
                            g_AutoProTrayPutStep = AutoProTrayPutStep.Step2;
                        }
                    }
                    break;

                case AutoProTrayPutStep.Step2:     // 破真空放掉 G3
                    {
                        if (MainData.RightCarryZ1.m_bNormalStop && BTrayProPutTimer.DelayS(BTrayMoveDelay))
                        {
                            Logic.SetOutPutOn(MainData.Output_右搬运R1破真空);
                            Logic.SetOutPutOff(MainData.Output_右搬运R1吸真空);
                            g_AutoProTrayPutStep = AutoProTrayPutStep.Step3;
                        }
                    }
                    break;

                case AutoProTrayPutStep.Step3:     // 关破真空、Z1 提起
                    {
                        if (BTrayProPutTimer.DelayS(BTrayPutDelay))
                        {
                            Logic.SetOutPutOff(MainData.Output_右搬运R1破真空);
                            MainData.RightCarryZ1.MoveAbsPosBaseAuto(BStaionPos.LensTipWaitZ);
                            g_AutoProTrayPutStep = AutoProTrayPutStep.Step4;
                        }
                    }
                    break;
                case AutoProTrayPutStep.Step4:     // 关破真空、Z1 提起
                    {
                        if (MainData.RightCarryZ1.m_bNormalStop)
                        {
                            Memory.BG3TipHaveMat = false;
                            g_AutoProTrayPutStep = AutoProTrayPutStep.Step10;
                        }
                    }
                    break;

                case AutoProTrayPutStep.Step10:    // 成品：定位（OK 走成品盘，NG 走抛料位）
                    {
                        //===== 2026-12-18 修改：XY 移动前增加必要条件「右搬运三个吸头Z都高于安全高度」CanRightCarryAutoRun()（旧条件保留在下面注释里）=====
                        //【修改前原文】if (AllRightCarryStop())
                        if (AllRightCarryStop() && CanRightCarryAutoRun())
                        {
                            double TargetX = MainData.PutProToTray.OutTaregtX;
                            double TargetY = MainData.PutProToTray.OutTaregtY;

                            MainData.RightCarryX.MoveAbsPosBaseAuto(TargetX);
                            MainData.RightCarryY.MoveAbsPosBaseAuto(TargetY);
                            //===== 2026-12-18 新增：放料R = 该吸头的下拍照R（成品夹爪=UnFeedDownPhotoR[1]），放料前把电爪 R 转回拍照姿态
                            MainData.RightCarryGripperR.MoveAbsPosBaseAuto(GetDownPhotoR(BTrayMat.Pro));
                            g_AutoProTrayPutStep = AutoProTrayPutStep.Step11;
                        }
                    }
                    break;

                case AutoProTrayPutStep.Step11:    // Z2 下探
                    {
                        if (AllRightCarryStop() && BTrayProPutTimer.DelayS(BTrayMoveDelay))
                        {
                            MainData.RightCarryZ2.MoveAbsPosBaseAuto(BPickPutPara.ProPutZ);
                            BTrayTimer.ReSet();
                            g_AutoProTrayPutStep = AutoProTrayPutStep.Step12;
                        }
                    }
                    break;

                case AutoProTrayPutStep.Step12:    // 松夹爪放料
                    {
                        if (MainData.RightCarryZ2.m_bNormalStop && BTrayProPutTimer.DelayS(BTrayMoveDelay))
                        {
                            MainData.RightCarryGripper.MoveAbsPosBaseAuto(BStaionPos.B1Feed.GripOpenPos);
                            g_AutoProTrayPutStep = AutoProTrayPutStep.Step13;
                        }
                    }
                    break;

                case AutoProTrayPutStep.Step13:    // Z2 提起
                    {
                        if (MainData.RightCarryZ2.m_bNormalStop && MainData.RightCarryGripper.m_bNormalStop && BTrayProPutTimer.DelayS(BTrayPutDelay))
                        {
                            MainData.RightCarryZ2.MoveAbsPosBaseAuto(BStaionPos.GripWaitZ);
                            g_AutoProTrayPutStep = AutoProTrayPutStep.Step14;
                        }
                    }
                    break;

                case AutoProTrayPutStep.Step14:    // 放完：穴位写 Done、穴位号计数
                    {
                        if (MainData.RightCarryZ2.m_bNormalStop)
                        {
                            OnBPickedStatue(BTrayMat.Pro);
                            Memory.BUnloadGripHaveMat = false;
                            g_AutoProTrayPutStep = AutoProTrayPutStep.StepDone;
                        }
                    }
                    break;
            }
        }


        public static void Logic_NGTrayFeedMainStep()
        {
            switch (g_AutoNgPlateFeedStep)
            {
                case AutoNgPlateFeedStep.Step0:
                    {
                        if (Memory.NgTrayHaveTray && Memory.NgTrayWorkDone&& Memory.NGTrayFeedSignal)  //满料
                        {
                            g_AutoNgPlateFeedStep = AutoNgPlateFeedStep.Step1;  //下料NG盘
                        }
                        if (!Memory.NgTrayHaveTray && !Memory.NgTrayWorkDone && Memory.NGTrayFeedSignal)
                        {
                            g_AutoNgPlateFeedStep = AutoNgPlateFeedStep.Step10;  //上料NG盘
                        }
                    }
                    break;
                #region 1、NG盘下料盘
                case AutoNgPlateFeedStep.Step1:
                    {
                        if (true)
                        {
                            MainData.DCyl_NG搬运.CylMoveToM(false);
                            g_AutoNgPlateFeedStep = AutoNgPlateFeedStep.Step2;
                        }
                    }
                    break;
                case AutoNgPlateFeedStep.Step2:
                    {
                        if (MainData.DCyl_NG搬运.CheckCylinderStsO()&& BNgFeedTimer.DelayS(0.5))
                        {
                            Memory.NgTrayWorkDone = false;
                            Memory.NGTrayFeedSignal = false;
                            AlarmManager.AddAlarm("NG搬运盘满料报警", level: 1, source: "NG盘供料模块");
                            g_AutoNgPlateFeedStep = AutoNgPlateFeedStep.Step1;
                        }
                    }
                    break;
                #endregion

                #region 2、上NG盘
                case AutoNgPlateFeedStep.Step10:
                    {
                        if (true)
                        {
                            MainData.DCyl_NG搬运.CylMoveToM(true);
                            g_AutoNgPlateFeedStep = AutoNgPlateFeedStep.Step11;
                        }
                    }
                    break;
                case AutoNgPlateFeedStep.Step11:
                    {
                        if (MainData.DCyl_NG搬运.CheckCylinderStsM() && BNgFeedTimer.DelayS(0.5))
                        {
                            Memory.NgTrayWorkDone =false;
                            Memory.NgTrayHaveTray = true;
                            //MotPara.BNgTray.InitialTrayData();
                            g_AutoNgPlateFeedStep = AutoNgPlateFeedStep.Step1;
                        }
                    }
                    break;
                    #endregion 
            }







        }



        public static void NGTrayPutSubStep(int PutIndex)
        {
            int TotlaTraySum = MotPara.BNgTray.FeedTray.RowNo * MotPara.BNgTray.FeedTray.ColNo;
            switch (g_AutoNgPlatePutStep)
            {
                #region  G3Ng盘下料
                case AutoNgPlatePutStep.Step0:
                    {
                        if (AllRightCarryStop() && CanRightCarryAutoRun())
                        {
                            if (PutIndex <= 0 || PutIndex > TotlaTraySum)
                            {
                                g_AutoNgPlatePutStep = AutoNgPlatePutStep.StepAllNgDone;
                                return;
                            }
                            if(MotPara.BNgTray.FeedTray.Status生产盘[PutIndex]!= (int)LFMapUserControl.LFStatus.Init)
                            {
                                g_AutoNgPlatePutStep = AutoNgPlatePutStep.StepSingleDone;
                                return;

                            }
                            MotPara.BNgTray.FindTrayTargetPos(PutIndex, 0);
                            //===== 2026-12-21 新增：NG盘G3放料位由 BNgTray 穴位计算得出，移动前输出日志便于追溯=====
                            Logger.GetInstance().Info($"B NG盘 G3放料  BNgTray  穴位:{PutIndex}/{TotlaTraySum}  基准位:0  【放料位置(X-Y):({MotPara.BNgTray.FeedTray.TargetXArry[0]:F3},{MotPara.BNgTray.FeedTray.TargetYArry[0]:F3})】");
                            MainData.RightCarryX.MoveAbsPosBaseAuto(MotPara.BNgTray.FeedTray.TargetXArry[0]);
                            MainData.RightCarryY.MoveAbsPosBaseAuto(MotPara.BNgTray.FeedTray.TargetYArry[0]);
                            MainData.RightCarryR1.MoveAbsPosBaseAuto(0);
              
                        }
                    }
                    break;
                case AutoNgPlatePutStep.Step0_1:
                    {
                        bool NGTrayReadyOK = Memory.NgTrayHaveTray && !Memory.NgTrayWorkDone && Memory.NGTrayFeedSignal;

                        if (NGTrayReadyOK)
                        {
                            g_AutoNgPlatePutStep = AutoNgPlatePutStep.Step0;
                        }
                    }
                    break;
                case AutoNgPlatePutStep.Step1:     // Z1 下探
                    {
                        if (RightXYRStop() && MainData.RightCarryZ1.m_bNormalStop && BTemplatePickTimer.DelayS(BTrayMoveDelay))
                        {
                            MainData.RightCarryZ1.MoveAbsPosBaseAuto(MotPara.BNgTray.BasePosList[0].PosZ);
                            g_AutoNgPlatePutStep = AutoNgPlatePutStep.Step2;
                        }
                    }
                    break;

                case AutoNgPlatePutStep.Step2:     // 开 R1 真空
                    {
                        if (MainData.RightCarryZ1.m_bNormalStop && BNgTrayTimer.DelayS(BTrayMoveDelay))
                        {
                            Logic.SetOutPutOff(MainData.Output_右搬运R1吸真空);
                            Logic.SetOutPutOn(MainData.Output_右搬运R1破真空);
                            g_AutoNgPlatePutStep = AutoNgPlatePutStep.Step3;
                        }
                    }
                    break;

                case AutoNgPlatePutStep.Step3:     // 吸稳 → 提到等待高度
                    {
                        if (MainData.RightCarryZ1.m_bNormalStop && BTrayTimer.DelayS(BTrayGripDelay))
                        {
                            Logic.SetOutPutOff(MainData.Output_右搬运R1吸真空);
                            Logic.SetOutPutOff(MainData.Output_右搬运R1破真空);
                            g_AutoNgPlatePutStep = AutoNgPlatePutStep.Step4;
                        }
                    }
                    break;
                case AutoNgPlatePutStep.Step4:     // 吸稳 → 提到等待高度
                    {
                        if (MainData.RightCarryZ1.m_bNormalStop && BTrayTimer.DelayS(BTrayGripDelay))
                        {
                            MainData.RightCarryZ1.MoveAbsPosBaseAuto(BStaionPos.LensTipWaitZ);
                            g_AutoNgPlatePutStep = AutoNgPlatePutStep.Step5;
                        }
                    }
                    break;
                case AutoNgPlatePutStep.Step5:     // 取完：穴位置 Done、清码
                    {
                        if (MainData.RightCarryZ1.m_bNormalStop)
                        {
                            Memory.BG3TipHaveMat = false;
                            g_AutoNgPlatePutStep = AutoNgPlatePutStep.Step10;
                        }
                    }
                    break;
                #endregion
                #region  NG成品下料
                case AutoNgPlatePutStep.Step10:     // 取完：穴位置 Done、清码
                    {
                        if (AllRightCarryStop() && CanRightCarryAutoRun())
                        {
                            MotPara.BNgTray.FindTrayTargetPos(PutIndex, 1);
                            Logger.GetInstance().Info($"B NG盘 成品放料  BNgTray  穴位:{PutIndex}/{TotlaTraySum}  基准位:1  【放料位置(X-Y):({MotPara.BNgTray.FeedTray.TargetXArry[1]:F3},{MotPara.BNgTray.FeedTray.TargetYArry[1]:F3})】");
                            MainData.RightCarryX.MoveAbsPosBaseAuto(MotPara.BNgTray.FeedTray.TargetXArry[1]);
                            MainData.RightCarryY.MoveAbsPosBaseAuto(MotPara.BNgTray.FeedTray.TargetYArry[1]);
                            MainData.RightCarryGripperR.MoveAbsPosBaseAuto(0);
                            g_AutoNgPlatePutStep = AutoNgPlatePutStep.Step11;
                        }
                    }
                    break;
                case AutoNgPlatePutStep.Step11:
                    {
                        if (RightXYRStop() && MainData.RightCarryGripperR.m_bNormalStop && MainData.RightCarryZ2.m_bNormalStop && BTemplatePickTimer.DelayS(BTrayMoveDelay))
                        {
                            MainData.RightCarryZ2.MoveAbsPosBaseAuto(MotPara.BNgTray.BasePosList[1].PosZ);
                            g_AutoNgPlatePutStep = AutoNgPlatePutStep.Step12;
                        }
                    }
                    break;
                case AutoNgPlatePutStep.Step12:
                    {
                        if (MainData.RightCarryZ2.m_bNormalStop && MainData.RightCarryGripper.m_bNormalStop && BTemplatePickTimer.DelayS(BTrayMoveDelay))
                        {
                            MainData.RightCarryGripper.MoveAbsPosBaseAuto(BStaionPos.B1Feed.GripOpenPos);
                            g_AutoNgPlatePutStep = AutoNgPlatePutStep.Step12;
                        }
                    }
                    break;
                case AutoNgPlatePutStep.Step13:
                    {
                        if (MainData.RightCarryZ2.m_bNormalStop && MainData.RightCarryGripper.m_bNormalStop && BTemplatePickTimer.DelayS(BTrayMoveDelay))
                        {
                            MainData.RightCarryZ2.MoveAbsPosBaseAuto(BStaionPos.GripWaitZ);
                            g_AutoNgPlatePutStep = AutoNgPlatePutStep.Step14;
                        }
                    }
                    break;
                case AutoNgPlatePutStep.Step14:
                    {
                        if (MainData.RightCarryZ2.m_bNormalStop && MainData.RightCarryGripper.m_bNormalStop && BTemplatePickTimer.DelayS(BTrayMoveDelay))
                        {
                            Memory.BUnloadGripHaveMat = false;
                            Memory.BUnloadGripMatOK = false;

                            OnBNgTraytatue();
                            g_AutoNgPlatePutStep = AutoNgPlatePutStep.StepDone;
                        }
                    }
                    break;
                    #endregion


            }








        }



        //===== 2026-12-18 修改：下相机拍照 X/Y 统一取旋转中心页 RPhototX/Y（C_RotateCenter）；
        //      Z/R 与下料扫码位都挪到 BPickPutPara（[BPickPutPara] 段），A 侧 UnFeed*/UnFeedScan* 已注释掉。
        //【修改前原文】
        //private static double GetDownPhotoX(BTrayMat mat) { return APickPutPara.UnFeedDownPhotoX[(int)mat]; }
        //private static double GetDownPhotoY(BTrayMat mat) { return APickPutPara.UnFeedDownPhotoY[(int)mat]; }
        //private static double GetDownPhotoZ(BTrayMat mat) { return APickPutPara.UnFeedDownPhotoZ[(int)mat]; }
        //private static double GetScanX(BTrayMat mat) { return APickPutPara.UnFeedScanX[(int)mat]; }
        //private static double GetScanY(BTrayMat mat) { return APickPutPara.UnFeedScanY[(int)mat]; }
        //private static double GetScanZ(BTrayMat mat) { return APickPutPara.UnFeedScanZ[(int)mat]; }
        private static double GetDownPhotoX(BTrayMat mat) { return GetBPickPutPara(mat).RotatePara.RPhototX; }
        private static double GetDownPhotoY(BTrayMat mat) { return GetBPickPutPara(mat).RotatePara.RPhototY; }
        private static double GetDownPhotoZ(BTrayMat mat) { return BPickPutPara.UnFeedDownPhotoZ[(int)mat]; }
        /// <summary>下相机拍照 R（2026-12-18 新增）：拍照前 R 走到该吸头的 拍照R（PickPutPara.ini 的 UnFeedDownPhotoR[1..3]）</summary>
        private static double GetDownPhotoR(BTrayMat mat) { return BPickPutPara.UnFeedDownPhotoR[(int)mat]; }

        private static double GetScanX(BTrayMat mat) { return BPickPutPara.UnFeedScanX[(int)mat]; }
        private static double GetScanY(BTrayMat mat) { return BPickPutPara.UnFeedScanY[(int)mat]; }
        private static double GetScanZ(BTrayMat mat) { return BPickPutPara.UnFeedScanZ[(int)mat]; }

        /// <summary>下料吸头 R 执行器（2026-12-18 新增）：G3=右搬运R1、成品夹爪=右搬运电爪R、底盖=右搬运R3
        /// （与 PickPutTeachConfig 里 BG3TeachPut/BProTeachPut/BCapTeachPick 的 R 配置一致）</summary>
        private static void MoveBHeadR(BTrayMat mat, double pos)
        {
            switch (mat)
            {
                case BTrayMat.G3: MainData.RightCarryR1.MoveAbsPosBaseAuto(pos); break;
                case BTrayMat.Pro: MainData.RightCarryGripperR.MoveAbsPosBaseAuto(pos); break;
                default: MainData.RightCarryR3.MoveAbsPosBaseAuto(pos); break;
            }
        }


        #region ================= 底盖上料 =================

        private static string BMatName(BTrayMat mat)
        {
            switch (mat)
            {
                case BTrayMat.G3: return "G3镜头";
                case BTrayMat.Pro: return "成品";
                default: return "底盖";
            }
        }
        private static TrayPara GetBTrayPara(BTrayMat mat)
        {
            return mat == BTrayMat.Cap ? MotPara.BCapTray : MotPara.BProTray;
        }


        private static int GetBSiloIndex(BTrayMat mat)
        {
            return mat == BTrayMat.Cap ? BCapSiloIndex : BProSiloIndex;
        }

        private static PickPutPos GetBPickPutPara(BTrayMat mat)
        {
            if (mat == BTrayMat.G3)
            {
                return MainData.PutG3ToTray;
            }

            if (mat == BTrayMat.Pro)
            {
                return MainData.PutProToTray;
            }

            if (mat == BTrayMat.Cap)
            {
                return MainData.PickCapPro;
            }
            return MainData.PickCapPro;
        }
        private static YKAxis GetBHeadZ(BTrayMat mat)
        {
            switch (mat)
            {
                case BTrayMat.G3: return MainData.RightCarryZ1;
                case BTrayMat.Pro: return MainData.RightCarryZ2;
                default: return MainData.RightCarryZ3;
            }
        }

        #endregion


        #region ================= 公用小工具 =================

        /// <summary>右搬运全部轴（X/Y/Z1~Z4/R1/R3/夹爪/GripperR）停稳</summary>
        private static bool AllRightCarryStop()
        {
            return MainData.RightCarryX.m_bNormalStop && MainData.RightCarryY.m_bNormalStop
                && MainData.RightCarryZ1.m_bNormalStop && MainData.RightCarryZ2.m_bNormalStop
                && MainData.RightCarryZ3.m_bNormalStop && MainData.RightCarryZ4.m_bNormalStop
                && MainData.RightCarryR1.m_bNormalStop && MainData.RightCarryR3.m_bNormalStop
                && MainData.RightCarryGripper.m_bNormalStop && MainData.RightCarryGripperR.m_bNormalStop;
        }

        /// <summary>右搬运 X/Y + R1 + R3 停稳（取放料的 XY 判定）</summary>
        private static bool RightXYRStop()
        {
            return MainData.RightCarryX.m_bNormalStop && MainData.RightCarryY.m_bNormalStop
                && MainData.RightCarryR1.m_bNormalStop && MainData.RightCarryR3.m_bNormalStop;
        }

        /// <summary>该料仓是否在工作位且未完成</summary>
        private static bool IsBTrayReady(int siloIndex)
        {
            return Memory.CruWorkingPlate[siloIndex] != 0 && !Memory.CruWorkingWrokDone[siloIndex];
        }


        /// <summary>该料仓是否在工作位且未完成</summary>
        private static bool IsBNGTrayReady()
        {
            return Memory.NgTrayHaveTray && Memory.NGTrayFeedSignal&&!Memory.NgTrayWorkDone;
        }


        /// <summary>下料枪是否读到码</summary>
        private static bool BTrayReadCode()
        {
            return (MainData.UnFeedScanner.ScannerDone && MainData.UnFeedScanner.ScannerOK && !string.IsNullOrEmpty(MainData.UnFeedScanner.OutCodeStr[0]))||Para_System.bSimulaiton;
        }

        ///// <summary>在成品下料盘里找第一个可放料的穴位（Init），没有返回 -1</summary>
        //private static int BTrayFindProPocket()
        //{
        //    TrayPara tray = MotPara.BProTray;
        //    int total = tray.FeedTray.RowNo * tray.FeedTray.ColNo;
        //    for (int i = 1; i <= total; i++)
        //    {
        //        if (tray.FeedTray.Status生产盘[i] == (int)LFMapUserControl.LFStatus.Init)
        //            return i;
        //    }
        //    return -1;
        //}

        #endregion

        #region ================= 复位 =================

        /// <summary>B 侧料盘模块复位（挂到 ResetAutoStep）</summary>
        public static void Logic_ResetSignal_BTray()
        {
            g_AutoBTrayStep = AutoBTrayStep.StepWait;
            g_BG3Code = "";
            g_BG3ScanOK = false;
            g_BG3ScanRetry = 0;
            g_BProDownOK = false;
            g_BUnloadCodeMatched = false;

            g_BTrayProScanStage = 0;
            g_BProCode = "";
            g_BProScanOK = false;
            g_BProScanRetry = 0;
            g_BProCodeMatched = false;

            Memory.BFeedTipPutReady = false;

            Memory.BG3TipHaveMat = false;
            Memory.BUnloadGripHaveMat = false;
            Memory.BLoadCapTipHaveMat = false;

            Memory.BUnloadGripMatOK = false;
            
        }

        #endregion


        private static void OnBPickedStatue(BTrayMat mat)
        {
            int i = (int)mat;
            TrayPara para = GetBTrayPara(mat);
            int siloIndex = GetBSiloIndex(mat);
            if (para == null) return;

            int pocket = para.WrokingMatCount;

            if (pocket >= 1 && pocket < para.FeedTray.Status生产盘.Length && mat != BTrayMat.G3)
            {
                para.FeedTray.Status生产盘[pocket] = (int)LFMapUserControl.LFStatus.Done;    //该穴位已取走
                Logger.GetInstance().Info($"{BMatName(mat)} 取料完成 → 穴位{pocket} 状态置 Done");
            }
            //整盘是否取空，只在这一组料「取完」的那一件上判：
            //  G3 放完时 Pro 还要从同一组穴位里放 → 这时不能退盘，等Pro放完再判段
            if (mat != BTrayMat.G3 && IsTrayPickedOut(para))
            {
                SetTrayWorkdong(siloIndex);
                Logger.GetInstance().Info($"{BMatName(mat)} 料盘已取空(放满) → {siloIndex}号仓 置 workDone（等退盘/换盘）");
            }
        }


        private static void OnBNgTraytatue()
        {
            TrayPara para =MotPara.BNgTray;
            //int siloIndex = GetBSiloIndex(mat);
            int pocket = para.WrokingMatCount;
            if (pocket >= 1 && pocket < para.FeedTray.Status生产盘.Length)
            {
                para.FeedTray.Status生产盘[pocket] = (int)LFMapUserControl.LFStatus.Done;    //该穴位已取走
                Logger.GetInstance().Info($" NG料盘取料完成 → 穴位{pocket} 状态置 Done");
            }
            //整盘是否取空，只在这一组料「取完」的那一件上判：
            //  G3 放完时 Pro 还要从同一组穴位里放 → 这时不能退盘，等Pro放完再判段
            if (IsTrayPickedOut(para))
            {
                Memory.NgTrayWorkDone = true;
                Logger.GetInstance().Info($"NG料盘已放满 →料盘状态置为True（等退盘/换盘）");
            }
        }









    }
}
