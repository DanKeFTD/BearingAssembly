using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace AttachMachine
{
    //==半自动流程==
    public static partial class OneKeyMoveProcess
    {
        // A侧Tray盘供料流程
        public static AutoTrayPickMainStep g_AutoTrayPickStep = AutoTrayPickMainStep.None; //A侧Tray盘供料主流程

        public enum AutoTrayPickMainStep
        {
            StepDone = -2,
            None = -1,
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
            Step26,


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

            ShellPhotoStep50,
            Step51,
            G2PhotoStep52,
            Step53,
            G3PhotoStep54,
            Step55,
            Step56,


            Step60,
            Step61,
            Step62,
            Step63,
            Step64,
            Step65,
            Step66,


            TipThrowStep70,
            ShellThrowStep71,
            Step72,
            Step73,

            Step75,
            G2ThrowStep76,
            G3ThrowStep77,

            Step80,
            Step81,
            Step82,

            StepNG,

        }

 





    }
}
