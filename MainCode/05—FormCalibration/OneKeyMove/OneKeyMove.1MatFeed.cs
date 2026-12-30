using MotionCardDll.YK;
using NPOI.XWPF.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Tool;
using static AttachMachine.MainProcess;

namespace AttachMachine
{
    public static partial class OneKeyMoveProcess
    {
     

        public static bool MachinePauseFlag = false;          //标志：半自动流程暂停标志

        public static string ResultStr = "";
        public static string StepStr = "";

        public static void Logic_AManualTrayPickMain(TrayMat trayMat)
        {
            if (MachinePauseFlag) return;
            switch (g_AutoTrayPickStep)
            {
                case AutoTrayPickMainStep.Step0:
                    {
                        if (!AllCarryAxisStop()) return;
                        if (trayMat== TrayMat.Shell) //外壳夹爪无料+料仓准备OK
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step10;
                        }
                        else if (trayMat == TrayMat.G2)//G2镜头和G3镜头吸嘴无料+料仓准备OK
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step20;
                        }
                        else if ( trayMat == TrayMat.G3)//G2镜头和G3镜头吸嘴无料+料仓准备OK
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step30;
                        }
                    }
                    break;

                #region 1、拍照定位 取料：外壳
                case AutoTrayPickMainStep.Step10:
                    {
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
                            MachinePauseFlag = true;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step15;  //开始取料
                            break;
                        }
                        else if (g_AutoSubATrayPhoto == AutoStepTrayPhoto.StepSingleDone || g_AutoSubATrayPhoto == AutoStepTrayPhoto.StepAllNgDone)//单次NG重新计数增减，重新拍照
                        {
                            MachinePauseFlag = true;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.StepNG;
                            break;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.Step15:   //外壳取料
                    {
                        if (true)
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
                            g_AutoTrayPickStep = AutoTrayPickMainStep.StepDone;   //回到第一步分配任务
                        }
                    }
                    break;
                #endregion

                #region 2、 G2 拍照定位 取料

                case AutoTrayPickMainStep.Step20:
                    {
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
                            MachinePauseFlag = true;
                            g_AutoSubATrayPick = AutoStepTrayPick.Step0;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step22;
                            break;
                        }
                        if (g_AutoSubATrayPhoto == AutoStepTrayPhoto.StepSingleDone || g_AutoSubATrayPhoto == AutoStepTrayPhoto.StepAllNgDone)
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.StepNG;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.Step22:
                    {
                        Logic_SubTrayPick(TrayMat.G2);
                        if (g_AutoSubATrayPick == AutoStepTrayPick.StepDone)
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.StepDone;
                        }
                    }
                    break;
                #endregion

                #region 2、 G3 拍照定位 取料
                case AutoTrayPickMainStep.Step30:
                    {
                        g_AutoSubATrayPhoto = AutoStepTrayPhoto.Step0;
                        g_AutoTrayPickStep = AutoTrayPickMainStep.Step31;
                    }
                    break;
                case AutoTrayPickMainStep.Step31:   //G3拍照
                    {
                        int PhotoIndex = MotPara.ALensTray.WrokingMatCount;
                        Logic_SubTrayPhoto(TrayMat.G3, PhotoIndex);
                        if (g_AutoSubATrayPhoto == AutoStepTrayPhoto.StepDone)
                        {
                            MachinePauseFlag = true;
                            g_AutoSubATrayPick = AutoStepTrayPick.Step0;
                            g_AutoTrayPickStep = AutoTrayPickMainStep.Step32;  //开始取料
                            break;
                        }
                        if (g_AutoSubATrayPhoto == AutoStepTrayPhoto.StepSingleDone || g_AutoSubATrayPhoto == AutoStepTrayPhoto.StepAllNgDone)
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.StepNG;
                        }
                    }
                    break;

                case AutoTrayPickMainStep.Step32:
                    {
                        Logic_SubTrayPick(TrayMat.G3);
                        if (g_AutoSubATrayPick == AutoStepTrayPick.StepDone)
                        {
                            g_AutoTrayPickStep = AutoTrayPickMainStep.StepDone;
                        }
                    }
                    break;

                #endregion

                #region 3、下相机（逐件；每轮重排，只拍有料的）
                case AutoTrayPickMainStep.ShellPhotoStep50:
                    {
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
                            g_AutoTrayPickStep = AutoTrayPickMainStep.StepDone;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.G2PhotoStep52:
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
                            g_AutoTrayPickStep = AutoTrayPickMainStep.StepDone;
                        }
                    }
                    break;
                case AutoTrayPickMainStep.G3PhotoStep54:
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
                            g_AutoTrayPickStep = AutoTrayPickMainStep.StepDone;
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

 
        private static bool AllCarryAxisStop()
        {
            return MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop &&
                   MainData.LeftCarryZ1.m_bNormalStop && MainData.LeftCarryZ2.m_bNormalStop && MainData.LeftCarryZ3.m_bNormalStop && MainData.LeftCarryZ4.m_bNormalStop
                && MainData.LeftCarryR3.m_bNormalStop && MainData.LeftCarryR4.m_bNormalStop
                && MainData.LeftCarryGripper.m_bNormalStop && MainData.LeftCarryGripperR.m_bNormalStop;
        }


        public static void SetA1Memory()
        {
            TableA[1].Status = PocketEmpty;

            Memory.CurPutTemplate = 0;
            Memory.AFeedTipPutReady = true;
            Memory.AShellGapHaveMat = true;
            Memory.AG2TipHaveMat = true;
            Memory.AG3TipHaveMat = true;

            g_AutoGetTempPlate = AutoStationStep.StepWait;
        }

        public static void SetA3Memory()
        {
            TableA[3].Status = 1;
            TableA[3].NG = false;
        }
        public static void SetA4Memory()
        {
            Memory.A4BallFeedDone = false;
            TableA[4].Status = 3;
            TableA[4].NG = false;
        }
        public static void SetA5Memory()
        {
            TableA[5].Status = 4;
            TableA[5].NG = false;
        }

        public static void SetA6Memory()
        {
            TableA[6].Status = 5;
            TableA[6].NG = false;
        }

        public static void SetAToBMemory()
        {

            TableA[7].Status = AStat.GreaseDone;
            TableA[7].NG = false;

            TableB[3].Status = BStat.CoverFlipped;
            TableB[3].NG = false;
        }

        public static void SetB1Memory()
        {

            g_AutoGetTempPlate = AutoStationStep.StepWait;
            Memory.BUnloadGripHaveMat = false;
            Memory.BFeedTipPutReady = true;
            Memory.BLoadCapTipHaveMat = true;

            MotPara.TempATray.FeedTray.G3CodeString[1] = "123";
            MotPara.TempATray.FeedTray.Status生产盘[1] = (int)LFMapUserControl.LFStatus.Done;
            Memory.CurPickTemplate = 0;

            TableA[5].Status = AStat.BallDone;
            TableB[1].Status = BStat.FlipDone;
            TableB[1].NG = false;
            TableB[1].Code = "123";
        }
        public static void SetB2Memory()
        {
            TableB[2].Status = 1;
            TableB[2].NG = false;
        }
        public static void SetB4Memory()
        {
            Memory.B4BallFeedDone = false;
            TableB[4].Status = 3;
            TableB[4].NG = false;
        }
        public static void SetB5Memory()
        {
            TableB[5].Status = 4;
            TableB[5].NG = false;
        }

        public static void SetB6Memory()
        {
            TableB[6].Status = 5;
            TableB[6].NG = false;
        }

        public static void SetB7Memory()
        {
            TableB[7].Status = 6;
            TableB[7].NG = false;
        }

        public static void SetB8Memory()
        {
            TableB[8].Status = 7;
            TableB[8].NG = false;
        }



    }
}
