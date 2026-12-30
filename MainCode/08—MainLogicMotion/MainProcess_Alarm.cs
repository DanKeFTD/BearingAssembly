using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Diagnostics;
using MotionCardDll.YK;
using HalconDotNet;
using AttachMachine.HardWare;

namespace AttachMachine
{
    /// <summary>
    /// 自动运行中的报警检查类，包含：气缸报警,轴状态报警
    /// </summary>
    public static partial class MainProcess
    {
        public static bool b自动或回零 = (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag || Logic.MachineRunStep == Logic.MachineStatus.Homing);
        public static bool b自动过程中 = Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag;
        /// <summary>
        /// A站（左转盘）所有双头气缸的感应超时报警
        /// </summary>
        public static void LogicArm_DCylA站()
        {
            //A1 左上料松夹
            MainData.DCyl_左上料松夹.CheckCylAlarm(b自动或回零);
            //A3 左下层擦脂
            MainData.DCyl_左下层擦脂.CheckCylAlarm(b自动或回零);
            //A4 左供珠上下
            MainData.DCyl_左供珠上下.CheckCylAlarm(b自动或回零);
            //A5 左组装松夹 / 旋转
            MainData.DCyl_左组装松夹.CheckCylAlarm(b自动或回零);
            MainData.DCyl_左组装旋转.CheckCylAlarm(b自动或回零);
            //A6 左上层擦脂
            MainData.DCyl_左上层擦脂.CheckCylAlarm(b自动或回零);
            //A7→B3 交接搬运
            MainData.DCyl_左搬右上下.CheckCylAlarm(b自动或回零);
            MainData.DCyl_左搬右松夹.CheckCylAlarm(b自动或回零);
        }

        /// <summary>
        /// B站（右转盘）所有双头气缸的感应超时报警
        /// </summary>
        public static void LogicArm_DCylB站()
        {
            //B1 右上下料松夹
            MainData.DCyl_右上下料松夹.CheckCylAlarm(b自动或回零);
            //B2 右后盖翻转
            MainData.DCyl_右后盖翻转松夹.CheckCylAlarm(b自动或回零);
            MainData.DCyl_右后盖翻转进退.CheckCylAlarm(b自动或回零);
            MainData.DCyl_右后盖翻转上下.CheckCylAlarm(b自动或回零);
            MainData.DCyl_右后盖翻转旋转.CheckCylAlarm(b自动或回零);
            //B3 右接左松夹
            MainData.DCyl_右接左松夹.CheckCylAlarm(b自动或回零);
            //B4 右供珠上下
            MainData.DCyl_右供珠上下.CheckCylAlarm(b自动或回零);
            //B5 右组装
            MainData.DCyl_右组装顶升.CheckCylAlarm(b自动或回零);
            MainData.DCyl_右组装松夹.CheckCylAlarm(b自动或回零);
            MainData.DCyl_右组装后盖松夹.CheckCylAlarm(b自动或回零);
            //B6 右擦胶
            MainData.DCyl_右擦胶.CheckCylAlarm(b自动或回零);
            //B7 右固化
            MainData.DCyl_右固化顶升.CheckCylAlarm(b自动或回零);
            MainData.DCyl_右固化松夹.CheckCylAlarm(b自动或回零);
            MainData.DCyl_右固化检验进退.CheckCylAlarm(b自动或回零);
            //B8 右半成品翻转松夹
            MainData.DCyl_右半成品翻转松夹.CheckCylAlarm(b自动或回零);
        }

        /// <summary>
        /// 左右上/下料机构（料仓载板 + G1/NG 搬运）所有双头气缸的感应超时报警
        /// </summary>
        public static void LogicArm_DCyl左右上下料()
        {
            //料仓载板上下
            MainData.DCyl_左外壳载板上下.CheckCylAlarm(b自动或回零);
            MainData.DCyl_左镜头载板上下.CheckCylAlarm(b自动或回零);
            MainData.DCyl_右半成品载板上下.CheckCylAlarm(b自动或回零);
            MainData.DCyl_右后盖载板上下.CheckCylAlarm(b自动或回零);
            //上/下料搬运
            MainData.DCyl_G1前搬运.CheckCylAlarm(b自动或回零);
            MainData.DCyl_G1后搬运.CheckCylAlarm(b自动或回零);
            MainData.DCyl_NG搬运.CheckCylAlarm(b自动或回零);
        }

        public static void LogicArm_轴未到位报警()
        {
            for (int i = 0; i < MainData.vAxis.Length; i++)
            {

                if (MainData.vAxis[i].m_bInTarPos == false)
                {
                    if (b自动过程中)
                    {
                        if (MainData.vAxis[i].AxisInPosAlarmTime.DelayS(Para_DelayTime.AutoRunStopAbnormalOverTime))
                        {
                            if (true)
                            {
                                Alarm.轴未到位报警[i] = true;
                                Alarm.轴未到位报警内容[i] = $"{MainData.vAxis[i].m_strName}[{MainData.vAxis[i].m_AxisID}] 自动运行到位 超时报警";
                                Logic.LowArmOfSotfware = true;
                                MainData.vAxis[i].AxisInPosAlarmTime.ReSet();

                            }

                     
                        }
                    }
                }
                else
                {
                    MainData.vAxis[i].AxisInPosAlarmTime.ReSet();
                }

            }
        }


    



    }
    
}
