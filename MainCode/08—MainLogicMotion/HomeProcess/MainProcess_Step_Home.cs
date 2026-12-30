using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    public static partial class MainProcess
    {

        public static HomeAttachStep g_HomeAttachStep = HomeAttachStep.None;
        public enum HomeAttachStep
        {
            Done = -2,  //回零完成
            None = -1,
            Step0 = 0,
            Step0_1,
            Step0_2,
            Step0_3,
            Step0_4,
            Step0_5,
            Step1,
            Step2,
            Step3,
            Step4,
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
            Step17,
            Step18,
            Step19,
            Step20,
            Step21,
            Step22,
            Step23,
            Step24,
            Step25,
            Step26,
            Step27,
            Step28,
            Step29,
            Step30,
            Step31,
            Step32,
            Step33,
            Step34,
            Step35,
            Step36,
            Step37,
           
        }

        #region 各个工位初始化流程
        public static bool StationInitialing = false;            //工位正在初始化标志

        public static bool StationInitialError = false;

        public static PickStationInitial g_PickStationInitial = PickStationInitial.None;

        public static LensGripInitialNoMatStep g_LensGripInitialNoMatStep = LensGripInitialNoMatStep.None;

        public static ChipTipInitialNoMatStep g_ChipTipInitialNoMatStep = ChipTipInitialNoMatStep.None;

        public static ProGripInitialNoMatStep g_ProGripInitialNoMatStep = ProGripInitialNoMatStep.None;

        public static ReverseGripInitialNoMatStep g_ReverseGripInitialNoMatStep = ReverseGripInitialNoMatStep.None;


        public static void LensGripInitialNoMatReset()
        {
            //////信号清除
            //Memory.A1TipHaveMat = false;         //镜头夹爪拍照OK复位(拍照+扫码)
            //Memory.A2TipHaveMat = false;         //镜头夹爪有料信号清除

            //Memory.A1HasRemainMat = false;  //不容许上料
            //Memory.A2HasRemainMat = false; ////取料阶段，镜头夹爪NG料需要抛料


            //Memory.PlateHaveMat = false;

            //Memory.UpCheckDone = false;


            //步骤复位
            //g_MatFeedProcessStep = MatFeedProcessStep.Step0;
            //g_RobotWorkStep = RobotWorkStep.Step0;
        }


        public static void ChipTipInitialNoMatReset()
        {
            //信号清除
            //Memory.ChipDownPhotoOK = false;         //镜头夹爪拍照OK复位(拍照+扫码)
            //Memory.ChipTipHaveMat = false;          //镜头夹爪有料信号清除

            //Memory.NeedMaterialChangeover = false;  //不容许上料

            //Memory.ChipTipPickMatNeedThrow = false; ////取料阶段，镜头夹爪NG料需要抛料

            //Memory.LensDownPhotoOK = false;

            //步骤复位
        }

        public static void ProGripInitialNoMatReset()
        {
            ////信号清除
            //Memory.ProGripHaveMat = false;          //成品夹爪有料信号复位
            //Memory.NeedMaterialChangeover = false;  //不容许上料
        }


        public static void RevreseGripInitialNoMatReset()
        {
            ////信号清除
            //Memory.ReversGripHaveMat = false;         //翻转夹爪有料信号复位
            //Memory.NeedMaterialChangeover = false;    //不容许上料
            //步骤复位
        }

        public enum PickStationInitial
        {
            Error = -3,  //错误
            Done = -2,  //初始化结束
            None = -1,
            Step0 = 0,
            Step1,
            Step2,
            Step3,
            Step4,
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
            Step17,
            Step20,
            Step21,
            Step22,
            Step23,
            Step24,
            Step25,
            Step26,
            Step27,
            Step28,
            Step29,
            Step30,
            Step31,
            Step32,
            Step33,
            Step34,
            Step35,
            Step36,
            Step37,
        }



        public enum LensGripInitialNoMatStep
        {
            Done = -2,  //初始化结束
            None = -1,
            Step0 = 0,
            Step1,
            Step2,
            Step3,
            Step4,
            Step5,
            Step6,
            Step7,
            Step8,
        }

        public enum ChipTipInitialNoMatStep
        {
            Done = -2,  //初始化结束
            None = -1,
            Step0 = 0,
            Step1,
            Step2,
            Step3,
            Step4,
            Step5,
            Step6,
            Step7,
            Step8,
        }
        public enum ProGripInitialNoMatStep
        {
            Done = -2,  //初始化结束
            None = -1,
            Step0 = 0,
            Step1,
            Step2,
            Step3,
            Step4,
            Step5,
            Step6,
            Step7,
            Step8,
        }
        public enum ReverseGripInitialNoMatStep
        {
            Done = -2,  //初始化结束
            None = -1,
            Step0 = 0,
            Step1,
            Step2,
            Step3,
            Step4,
            Step5,
            Step6,
            Step7,
            Step8,
        }
        #endregion
       

    }
}
