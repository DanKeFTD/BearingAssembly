using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.Design;
using System.Windows.Documents;
using System.Windows.Forms;
using static AttachMachine.Memory;

namespace AttachMachine
{

    public enum TipStaute  //A侧吸头(夹爪)物料状态
    {
        ScaneNG = -1,
        DownPhotoNG = -2,
        intial =0,
        ScaneOK=1,
        DownPhotoOK=2,
    }
    public enum TrayMat
    {
        Shell = 0,      // 外壳（夹爪）
        G2 = 1,         // G2 镜头（Z3 吸头）
        G3 = 2,         // G3 镜头（Z4 吸头）
    }
    public enum BTrayMat
    {
        G3= 0,      
        Pro = 1,      // 成品（夹爪）   
        Cap = 2,         
    }

    public static class Memory
    {

        public static bool Test = true;


        //=================================料仓供料模块(A/B共用)==================================================
        public static bool[] SiloArryCheckDone = new bool[4] { false, false, false, false };//各个料仓层完成

        public static bool LeftSiloFeedSignal = false;   //左侧料仓确认供料

        public static bool RightSiloFeedSignal = false;  //右侧料仓确认供料

        public static bool[] UpPlateHaveMat = new bool[4] { false, false, false, false };         //上平台有料信号
        public static bool[] UpPlateHaveWorkDone = new bool[4] { false, false, false, false };    //上平台工作完成


        public static bool[] DownPlateHaveMat = new bool[4] { false, false, false, false };       //下平台有料信号
        public static bool[] DownPlateHaveWorkDone = new bool[4] { false, false, false, false };  //下平台工作完成



        public static int[]   CruWorkingPlate = new int[4] { 0, 0, 0, 0 };                    //当前工位的料盘没有 0  上盘1  下盘 2
        public static bool [] CruWorkingWrokDone = new bool [4] { false, false, false, false};//当前工位的料盘是否工作完成


   
        //================================A转盘上料模块============================================================

        public static bool[] CurPlateIsDown = new bool[4] { false, false, false, false };  //当前平台是否是下平台

        public static bool[] PlateFeedReadyOK = new bool[4] { false, false, false, false }; //平台备料OK;


        //=================上料模块=================================
        public static bool AFeedTipPutReady = false;   //上料吸头放料准备OK
        public static bool AShellGapHaveMat = false;   //夹爪有料
        public static bool AG2TipHaveMat = false;      //G2镜头吸头有料
        public static bool AG3TipHaveMat = false;    //镜头吸头有料

        //================================吸头物料结果==============
        public static bool AAllTipScanDone = false;                   //A侧面吸头扫码完成
        public static int[] ATipStatueArry = new int[3] { 0, 0, 0 };  //吸头物料状态       0初始  -1扫码NG  1扫码 OK   2下方拍照  -2下方拍照NG

        public static int[] g_TrayScanRetry = new int[3] { 0, 0, 0 };  //扫码重复扫码次数

        public static int[] g_TrayPhotoFail = new int[3] { 0, 0, 0 };  //拍照nG上限

       

        public static string[] g_TrayCode = new string[3] { "", "", "" };     // 三类料的码号

        //============================B工位===========================
        public static int[] g_BTrayPhotoFail = new int[3] { 0, 0, 0 };  //拍照nG上限


        public static bool  BAllTipScanDone = false;                   //B侧面吸头扫码完成
        public static int[] BTipStatueArry = new int[3] { 0, 0, 0 };  //吸头物料状态       0初始  -1扫码NG  1扫码 OK   2下方拍照  -2下方拍照NG
        
        //================A4装珠子工位===============================
        public static bool A4BallFeedDone = false;  //   A4珠子供料完成
        public static int A4BallFeedNGCont = 0;     //   珠子连续供料NG计数
        public static bool A4TipHaveBall = false;   //   A4珠子吸嘴有料


        //================当前取放料的中转盘==========================
        public static int CurPutTemplate = 0;             //0:A 1:B
        public static int CurPickTemplate = 0;            //0:A 1:B



        //=================下料模块===================================

        public static bool BFeedTipPutReady = false;       //B侧底盖已备在吸嘴上，B1 可以来放（对应 A 侧的 AFeedTipPutReady）
        public static bool BG3TipHaveMat = false;          //B侧 Z1 吸嘴上有 G3（中转盘取出来的）

        public static bool BUnloadGripHaveMat = false;     //下料夹爪有料
        public static bool BLoadCapTipHaveMat = false;     //盖子上料吸嘴有料


        public static bool BUnloadGripMatOK = false;       //下料夹爪料NG;

        public static string StringUnlodeLensCode = "12345678";  //下料的二维码字符串，为了寻转中转盘里的Lens镜头

        public static int CodeSum = 0;   //二维码计数




        public static bool NgTrayWorkDone = false;
        public static bool NgTrayHaveTray = false;

        public static bool NGTrayFeedSignal = false;

        //public static bool NGTrayInitial = false;

        //=================中转盘分配（一个上料、一个下料）===================
        /// <summary>上料中转盘：0=TempATray，1=TempBTray。由 MainProcess.TempTrayAlloc() 唯一决定</summary>
        public static int G3FeedTip = 0;

        /// <summary>下料中转盘：恒为 G3FeedTip 的反值，保证同一个盘不会同时被两边占用</summary>
        public static int G3UnFeedTip = 1;

        /// <summary>分配结果对应的穴位号（1 起），失败为 -1</summary>
        public static int G3AllocPocket = -1;

        /// <summary>有成品待下料，需要重算中转盘分配（=Version.cs 里的 G3NeedUnfeed）</summary>
        public static bool G3NeedUnfeed = false;


        //================B4装珠子工位===============================
        public static bool B4BallFeedDone = false;  //   B4珠子供料完成
        public static int B4BallFeedNGCont = 0;     //   B4珠子连续供料NG计数
        public static bool B4TipHaveBall = false;   //   B4珠子吸嘴有料




        //=================单个物料生产================================

        public static bool SingleMatFeedDone = false;   //单个物料送料完成

        public static int  SingleMatFeedHoleNum = 1;   //单个物料供料穴位

        public static int CurSingleMatFeedCount = 0;   //当前供料穴位



        //=================穴位高度测量屏蔽============================

        public static bool TempMeasureHeigh = false;

        public static bool SencondAPhotoFlag = false;

        public static bool SencondBPhotoFlag = false;



        /// <summary>
        /// 回零完成（或复位）时清除全部逻辑记忆变量，恢复到类的初始状态。
        /// 注意：数组用 Array.Clear 清元素而不是重新 new，避免别处缓存的数组引用失效。
        /// </summary>
        public static void HomeResetLogicalMemory()
        {
            //---------------------------------料仓供料模块---------------------------------
            Array.Clear(SiloArryCheckDone, 0, SiloArryCheckDone.Length);   //各料仓层完成
            LeftSiloFeedSignal = false;                                   //左侧料仓确认供料
            RightSiloFeedSignal = false;                                  //右侧料仓确认供料

            Array.Clear(UpPlateHaveMat, 0, UpPlateHaveMat.Length);        //上平台有料
            Array.Clear(UpPlateHaveWorkDone, 0, UpPlateHaveWorkDone.Length);
            Array.Clear(DownPlateHaveMat, 0, DownPlateHaveMat.Length);    //下平台有料
            Array.Clear(DownPlateHaveWorkDone, 0, DownPlateHaveWorkDone.Length);

            Array.Clear(CruWorkingPlate, 0, CruWorkingPlate.Length);      //当前工位料盘：0=无 1=上盘 2=下盘
            Array.Clear(CruWorkingWrokDone, 0, CruWorkingWrokDone.Length);//当前工位料盘工作完成

            //---------------------------------A转盘上料模块---------------------------------
            Array.Clear(CurPlateIsDown, 0, CurPlateIsDown.Length);        //当前平台是否是下平台
            Array.Clear(PlateFeedReadyOK, 0, PlateFeedReadyOK.Length);    //平台备料OK


            //=============================A吸头物料状态============================
            Array.Clear(ATipStatueArry, 0, ATipStatueArry.Length);        //A上料吸头状态

            Array.Clear(g_TrayScanRetry, 0, g_TrayScanRetry.Length);      //A侧 扫码重试次数（外壳/G2/G3）
            Array.Clear(g_TrayPhotoFail, 0, g_TrayPhotoFail.Length);      //A侧 上方相机定位NG计数（外壳/G2/G3）
            for (int i = 0; i < g_TrayCode.Length; i++)
            {
                g_TrayCode[i] = "";                                       //A侧 三类料码号（外壳/G2/G3）
            }
            //===== 2026-12-12 修改 结束 =====

            //---------------------------------上料模块---------------------------------
            AFeedTipPutReady = false;    //上料吸头放料准备OK
            AShellGapHaveMat = false;    //夹爪有料
            AG2TipHaveMat = false;       //G2镜头吸头有料
            AG3TipHaveMat = false;       //镜头吸头有料

            //---------------------------------A4装珠子工位---------------------------------
            A4BallFeedDone = false;      //A4珠子供料完成
            A4BallFeedNGCont = 0;        //珠子连续供料NG计数
            A4TipHaveBall = false;       //A4珠子吸嘴有料

            //---------------------------------当前取放料的中转盘---------------------------------
            CurPutTemplate = 0;          //0:A 1:B
            CurPickTemplate = 0;         //0:A 1:B

            //---------------------------------下料模块---------------------------------
            //BFeedTipDone = false;            //下料吸嘴取料放料完成

            BFeedTipPutReady = false;        //B侧底盖已备在吸嘴上
            BG3TipHaveMat = false;           //B侧 Z1 吸嘴上有 G3
            BUnloadGripHaveMat = false;      //下料夹爪有料
            BLoadCapTipHaveMat = false;      //盖子上料吸嘴有料

            BUnloadGripMatOK = false;        //下料夹爪料NG

            BAllTipScanDone = false;

   
            Array.Clear(BTipStatueArry, 0, BTipStatueArry.Length);        //B侧 吸头物料状态（下标即 BTrayMat：0=G3 1=成品 2=底盖）
            Array.Clear(g_BTrayPhotoFail, 0, g_BTrayPhotoFail.Length);    //B侧 拍照定位NG计数（G3/成品/底盖）
            //===== 2026-12-12 修改 结束 =====

            SingleMatFeedDone = false;


            CodeSum = 0;                             //二维码计数

            //---------------------------------中转盘分配---------------------------------
            G3FeedTip = 0;               //上料中转盘：0=TempATray
            G3UnFeedTip = 1;             //下料中转盘：G3FeedTip 的反值
            G3AllocPocket = -1;          //分配穴位号，-1=未分配
            G3NeedUnfeed = false;        //有成品待下料，需重算分配

            StringUnlodeLensCode = "12345678";   //下料二维码字符串（初始值，用于在中转盘里找 Lens 镜头）
            //===== 2026-12-12 修改 结束 =====
            //---------------------------------B4装珠子工位---------------------------------
            B4BallFeedDone = false;      //B4珠子供料完成
            B4BallFeedNGCont = 0;        //B4珠子连续供料NG计数
            B4TipHaveBall = false;       //B4珠子吸嘴有料

            AAllTipScanDone = false;
        }

        /// <summary>
        /// 检测A侧面上料三个吸嘴的物料状态
        /// </summary>
        /// <returns></returns>
        public static bool ChckATipStatueOK()
        {
            bool ShellTipOK = ATipStatueArry[0] == (int)TipStaute.DownPhotoOK;
            bool G2TipOK    = ATipStatueArry[1] == (int)TipStaute.DownPhotoOK;
            bool G3TipOK    = ATipStatueArry[2] == (int)TipStaute.DownPhotoOK;

            return ShellTipOK && G2TipOK && G3TipOK;
        }



    }
}
