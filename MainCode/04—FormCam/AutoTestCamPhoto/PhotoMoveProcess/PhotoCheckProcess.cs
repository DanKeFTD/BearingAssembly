using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyControl;

namespace AttachMachine
{
    public static partial class PhotoProcess
    {
        //========================Lens/BarryTray盘送料流程==========
        //*主要包含3个流程 镜片料仓  镜片料盘  Tray盘料盘  
        public static TimeDelay Timer_AutoLensTrayFeed = new TimeDelay();
        public static TimeDelay Timer_AutoBarryTrayFeed = new TimeDelay();

        public static bool MachinePauseFlag = false;
        public static bool Lens2Check = false;
        /// <summary>
        /// 镜筒定位
        /// </summary>
        //public static void Logic_AutoBarryTrayPhotoCheck()
        //{
        //    DealTrayUpAlgo l_InspectBarryTrayUp = (DealTrayUpAlgo)VisionPara.TrayUp_VToolList[0];
        //    if (PhotoProcess.MachinePauseFlag == true) return;
        //    switch (g_AutoBarryTrayFeedStep)
        //    {
        //        case AutoBarryTrayFeedStep.Step0:
        //            {
        //                if (!Logic.CheckZforXYSafeMove())
        //                {
        //                    PhotoProcess.MachinePauseFlag = true;
        //                }
        //                else 
        //                {
        //                    g_AutoBarryTrayFeedStep = AutoBarryTrayFeedStep.Step1;
        //                }
        //            }
        //            break;
        //        case AutoBarryTrayFeedStep.Step1:
        //            {
        //                if (true) 
        //                {
        //                    g_AutoBarryTrayFeedStep = AutoBarryTrayFeedStep.Step2;
        //                }
        //            }
        //            break;
        //        case AutoBarryTrayFeedStep.Step2:
        //            {
        //                if (true)
        //                {
        //                    MotPara.BarryTrayPara.WrokingMatCount++;
        //                    if ( MotPara.BarryTrayPara.WrokingMatCount >= 1 && MotPara.BarryTrayPara.WrokingMatCount <= MotPara.BarryTrayPara.BSilo.ColNo * MotPara.BarryTrayPara.BSilo.RowNo)
        //                    {
        //                        int PhotoIndex = MotPara.BarryTrayPara.WrokingMatCount;
        //                        if (MotPara.BarryTrayPara.BSilo.Status生产盘[PhotoIndex] != (int)LFMapUserControl.LFStatus.ManualNoMat &&
        //                            MotPara.BarryTrayPara.BSilo.Status生产盘[PhotoIndex] != (int)LFMapUserControl.LFStatus.ManualNoMat2)
        //                        {
        //                            // 计算拍照位置,并移动到目标位置
        //                            double PhotoX = 0;
        //                            double PhotoY = 0;
        //                            MotPara.BarryTrayPara.BSilo.FindBarryAttachTrayPhotoPos(MotPara.BarryTrayPara.WrokingMatCount, ref PhotoX, ref PhotoY);
        //                            MotPara.BarryTrayPara.outPhotoX = PhotoX;
        //                            MotPara.BarryTrayPara.outPhotoY = PhotoY;

        //                            g_AutoBarryTrayFeedStep = AutoBarryTrayFeedStep.Step2_1;
        //                        }
        //                    }
        //                    else if (MotPara.BarryTrayPara.WrokingMatCount > MotPara.BarryTrayPara.BSilo.ColNo * MotPara.BarryTrayPara.BSilo.RowNo)
        //                    {
        //                        //计数超过总数
        //                        g_AutoBarryTrayFeedStep = AutoBarryTrayFeedStep.PhotoCheckStepDone;  //料盘整体组立完成
        //                    }
        //                }
        //            }
        //            break;
        //        case AutoBarryTrayFeedStep.Step2_1:
        //            {
        //                if (MainData.AttachX1.m_bNormalStop && MainData.PhotoY.m_bNormalStop)
        //                {
        //                    if (Logic.CheckAttachXCanMove(MotPara.BarryTrayPara.outPhotoX))
        //                    {
        //                        g_AutoBarryTrayFeedStep = AutoBarryTrayFeedStep.Step3;
        //                    }
        //                }
        //            }
        //            break;
        //        case AutoBarryTrayFeedStep.Step3:
        //            {
        //                if (MainData.AttachX1.m_bNormalStop && MainData.PhotoY.m_bNormalStop)
        //                {
        //                    MainData.AttachX1.MoveAbsPosBaseAuto(MotPara.BarryTrayPara.outPhotoX);
        //                    MainData.PhotoY.MoveAbsPosBaseAuto(MotPara.BarryTrayPara.outPhotoY);
        //                    Logic.SetOutPutOn(MainData.Output_出料顶升气缸原点阀);
        //                    Logic.SetOutPutOff(MainData.Output_出料顶升气缸动点阀);
        //                    g_AutoBarryTrayFeedStep = AutoBarryTrayFeedStep.Step4;
        //                }
        //            }
        //            break;
        //        case AutoBarryTrayFeedStep.Step4:
        //            {
        //                if (MainData.AttachX1.m_bNormalStop && MainData.PhotoY.m_bNormalStop&&
        //                    MainData.AttachX1.m_bInTarPos && MainData.PhotoY.m_bInTarPos)  //加入组装Y轴位置
        //                {
        //                    if (Logic.LogicBarryTrayCanPhotoSignal()&& Timer_AutoBarryTrayFeed.DelayS(Para_DelayTime.BarryTrayPhotoDelayTime))
        //                    {
        //                        //2、标志参数
        //                        Logic.TrayUpCamAlgo[0] = true;
        //                        l_InspectBarryTrayUp.AlgoDone = false;
        //                        l_InspectBarryTrayUp.AlgoOK = false;
        //                        Logic.BarryTrayPhotoCheck = true;
        //                        //3、触发拍照后去结果
        //                        //MainData.TrayUpCam.StopGrab();
        //                        //MainData.TrayUpCam.SetTrigerMode(1);   //软件触发模式
        //                        //MainData.TrayUpCam.StartGrab();
        //                        MainData.TrayUpCam.SoftTrigger();
        //                        g_AutoBarryTrayFeedStep = AutoBarryTrayFeedStep.Step5;
        //                    }
        //                }
        //            }
        //            break;
        //        case AutoBarryTrayFeedStep.Step5:
        //            {

        //                if (l_InspectBarryTrayUp.AlgoDone && l_InspectBarryTrayUp.AlgoOK)
        //                {
        //                    Memory.TrayUpPhotoNgCount = 0;
        //                    MotPara.BarryTrayPara.outImageX = l_InspectBarryTrayUp.Col[0];
        //                    MotPara.BarryTrayPara.outImageY = l_InspectBarryTrayUp.Row[0];
        //                    MotPara.BarryTrayPara.outImagDeg = l_InspectBarryTrayUp.ResultDeg[0];


        //                    MotPara.BarryTrayPara.outDx = l_InspectBarryTrayUp.ResultDX[0];
        //                    MotPara.BarryTrayPara.outDy = l_InspectBarryTrayUp.ResultDY[0];

        //                    g_AutoBarryTrayFeedStep = AutoBarryTrayFeedStep.Step6;

        //                }
        //                else if (l_InspectBarryTrayUp.AlgoDone && !l_InspectBarryTrayUp.AlgoOK)
        //                {
        //                    PhotoProcess.MachinePauseFlag = true;
        //                    g_AutoBarryTrayFeedStep = AutoBarryTrayFeedStep.Step6;
        //                }
        //            }
        //            break;
        //        case AutoBarryTrayFeedStep.Step6:
        //            {
        //                if (true)
        //                {
        //                    g_AutoBarryTrayFeedStep = AutoBarryTrayFeedStep.Step1;
        //                }
        //            }
        //            break;
              
        //    }


        //}

        


    }
}
