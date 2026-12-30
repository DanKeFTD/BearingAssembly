using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    public static partial class PhotoProcess
    {
        //========================自动流程  EnumStep  枚举变量=======================

        public static AutoLensTrayFeedStep g_AutoLensTrayFeedStep = new AutoLensTrayFeedStep();         //3、LensTray盘供料流程
        public static AutoBarryTrayFeedStep g_AutoBarryTrayFeedStep = new AutoBarryTrayFeedStep();        //4、BarryTray盘供料流程

        public static void ResetAutoStep()
        {
            g_AutoLensTrayFeedStep = AutoLensTrayFeedStep.None;
            g_AutoBarryTrayFeedStep = AutoBarryTrayFeedStep.None;
        }

        public static void SetAutoStartStep()
        {
            g_AutoLensTrayFeedStep = AutoLensTrayFeedStep.Step0;
            g_AutoBarryTrayFeedStep = AutoBarryTrayFeedStep.Step0;
        }

        //=========================输送线流程=======================
        //*主要包含3个流程  入料  保压  暂存

        //========================Lens/BarryTray盘送料流程==========
        //*主要包含3个流程 镜片料仓  镜片料盘  Tray盘料盘  

        //==================Lens组立、打压流程=======================
        //主要包含2个流程   镜片组立、打压

        public enum AutoLensTrayFeedStep : int
        {
            None = -1,
            Step0 = 0,    // 
            Step1 = 1,    //
            Step2,
            Step3,        //          
            Step3_1,        //       
            Step4,        // 
            Step5,        //
            Step6,        // 
            Step7,        //          
            Step8,        // 
            Step9,        //
            Step10,    // 
            Step11,    //
            Step12,        // 
            Step13,        //          
            Step14,        // 
            Step15,        //
            Step16,        // 
            Step17,        //          
            Step18,        // 
            Step19,        //
            PhotoCheckStepDone,
        }


        public enum AutoBarryTrayFeedStep : int
        {
            None = -1,
            Step0 = 0,    // 
            Step1 = 1,    //
            Step2,
            Step2_1,     
            Step3,        //  
            Step4,        // 
            Step5,        //
            Step6,        // 
            Step7,        //          
            Step8,        // 
            Step9,        //
            Step10,    // 
            Step11,    //
            Step12,        // 
            Step13,        //          
            Step14,        // 
            Step15,        //
            Step16,        // 
            Step17,        //          
            Step18,        // 
            Step19,        //

            PhotoCheckStepDone,
        }

 


    }
}
