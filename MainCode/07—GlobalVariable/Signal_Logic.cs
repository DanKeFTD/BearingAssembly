using MotionCardDll.YK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    public class Logic
    {
        public enum MachineStatus : int
        {
            Arm = 1,             //标志：报警(设备运行状态)
            AutoRun = 2,         //标志：正在自动运行中（设备运行状态）   自动中  
            Homing = 6,          //标志：正在复位 (设备运行状态)
            Standby = 7,         //标志：待机（设备运行状态）
            WaitHome = 8,        //标志：待复位（设备运行状态）   
        }
        //信号：打开项目OK，保存项目OK
        public static bool SaveProjectSucess = false;
        public static bool OpenProjectSucess = false;

        #region ========================运动控制卡的IO信号读写======================

        //===============YK 读取“输入信号”=============
        public static byte[] Card0DiPort = new byte[20];            
        public static int[,] Card0DiBit = new int[20,8];
        //===============YK 读取“输出信号”=============
        public static byte[] Card0DoPort = new byte[20];            
        public static int[,] Card0DoBit = new int[20,8];
        //===============YK 写入“输出信号”=============        
        public static uint[] nOldOutputPort = new uint[20];
        public static uint[] nOutputPort = new uint[20];
        public static uint[,] OutputBit = new uint[20, 8];

        public static void SetOutPutOn(YKOutput OutPut)
        {
            Logic.OutputBit[OutPut.m_byteIndex, OutPut.m_bitOffset] = Constant.IoOn;
        }

        public static void SetOutPutOff(YKOutput OutPut)
        {
            Logic.OutputBit[OutPut.m_byteIndex, OutPut.m_bitOffset] = Constant.IoOff;
        }

        public static void Initial()
        {
            //初始化变量

            //2个 32输出模块
            for (int port = 0; port <= Logic.nOldOutputPort.Length - 1; port++)
            {
                Logic.nOldOutputPort[port] = 0xFF;
                Logic.nOutputPort[port] = 0xFF;
                for (int iobit = 0; iobit <= 7; iobit++)
                {
                    Logic.OutputBit[port, iobit] = Constant.IoOff;
                }
            }

        }

        #endregion 运动控制卡的信号读写


        #region=====================设备 主运行逻辑 相关变量================================================
        public static MachineStatus MachineRunStep = MachineStatus.WaitHome;

        public static bool MachinePauseFlag = false;          //标志：整机暂停标志(）
        public static bool MachineStopFlag = false;           //标志：整机结束运行标志(）

        public static bool MachineLowArmFlag = false;         //标志：整机普通报警标志（状态：普通报警状态）
        public static bool MachineHighArmFlag = false;        //标志：整机严重报警标志（状态：严重报警状态）
        public static bool MachineHomeDone = false;           //标志：整机 复位完成,可以自动运行（信号）  
        public static bool MachineAllReady = false;           //标志：待料（信号）
        public static bool MachineAutoMode = false;           //标志：手动/自动模式 切换
 
        //=============信号传递=====================
        public static bool StartOfSotfware = false;    //启动 (信号传递)
        public static bool PauseOfSotfware = false;    //暂停 (信号传递)
        public static bool StopOfSotfware = false;     //停止 (信号传递)  清料信号
        public static bool HomeOfSotfware = false;     //回零 (信号传递) 长按：回零， 短按：清除报警
        public static bool LowArmOfSotfware = false;   //低等级报警(信号传递),比如 气缸报警，门开关报警，生产数量达到设置值
        public static bool HighArmOfSotfware = false;  //高等级报警(信号传递),比如 轴驱动器报警，轴限位报警 （一般都是 撞机造成的）
        public static bool HomeArm = false;            //整机复位报警
        #endregion===
        //============================硬件按钮锁信号========================================== 
        public static bool Input_StartLock = false;      //信号锁:  锁住Card0DiArray[MotPara.Input_Start]信号 
        public static bool Input_PauseLock = false;      //信号锁:  锁住Card0DiArray[MotPara.Input_Pause]信号 
        public static bool Input_StopLock = false;       //信号锁:  锁住Card0DiArray[MotPara.Input_Stop]信号 
        public static bool Input_HomeLock = false;       //信号锁:  锁住Card0DiArray[MotPara.Input_Home]信号 
        public static bool Input_ClearAlarmLock = false;

        public static bool Input_EmgLock = false;


        public static bool Input_LeftSiloFeedLock = false;
        public static bool Input_NgTrayFeedLock = false;
        public static bool Input_RightSiloFeedLock = false;

        public static bool Input_SafeDoorCheckLock = false;    //安全门检测 信号锁
        public static bool Input_LightLock = false;
        //=======================================================================================

        #region  ======================轴安全移动条件=================================

        public static bool CheckZforXYSafeMove()
        {
            try
            {
                bool condition1 = true;
                bool condition2 = true;//MotPara.PickPut.PhotoZ>MotPara.PickPut.Z3ProSafePos;
                if ( condition1 && condition2)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
                return false;
               
            }
        }

        #endregion 


 



    }
}
