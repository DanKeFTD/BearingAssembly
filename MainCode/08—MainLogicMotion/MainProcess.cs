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
    public static partial class MainProcess
    {        
        //线程：：自动逻辑线程（单线程）
        public static Thread AutoLogicThread;            //设备逻辑运行线程
        public static TimeDelay AutoTimeoutExitTimer = new TimeDelay();    //自动权限超时退出

        //===== 2026-11-27 修改：新增优雅退出标志，替代 Thread.Abort（Abort 撞在 native IOCTL 上会 failfast 0xc000041d）=====
        public static volatile bool bAutoLogicExit = false;
        /// <summary>
        /// 初始化变量
        /// </summary>
        public static void Initial()
        {
            Logic.MachineRunStep = Logic.MachineStatus.WaitHome;
            //主逻辑运动线程
            MainProcess.CreateMainProcess();
        }

        /// <summary>
        /// 创建 设备主线程
        /// </summary>
        public static void CreateMainProcess()
        {
            bAutoLogicExit = false;
            AutoLogicThread = new Thread(MachineStatusFuntion);
            AutoLogicThread.Priority = ThreadPriority.Highest;   
            AutoLogicThread.IsBackground = true;     //设置为 后台线程
            AutoLogicThread.Start();
        }
        /// <summary>
        ///  设备主线程 运行函数
        /// </summary>
        public static void MachineStatusFuntion()
        {
         AutoAttachStr:
            try
            {
                //设备复位完成以后，开始计算扫描周期
                if (Logic.MachineRunStep != Logic.MachineStatus.WaitHome)
                {
                    //程序扫描周期
                    Global.MainLogic_EndTime = TimeDelay.GetCurrentTimeUsStatic();
                    if (Global.MainLogic_EndTime > Global.MainLogic_StartTime && Global.MainLogic_StartTime != 0)
                    {
                        Global.MainLogic_CurrentCircleTime = Global.MainLogic_EndTime - Global.MainLogic_StartTime;
                    }
                    Global.MainLogic_MaxCircleTime = Global.MainLogic_MaxCircleTime >= Global.MainLogic_CurrentCircleTime ? Global.MainLogic_MaxCircleTime : Global.MainLogic_CurrentCircleTime;
                    Global.MainLogic_StartTime = TimeDelay.GetCurrentTimeUsStatic();
                }

                if (MainData.MotionCard0.m_bInitOK)
                {
                    MachineStatusCheck();
                }

                LogicSignalTransfer();
                switch (Logic.MachineRunStep)
                {
                    case Logic.MachineStatus.Arm:  
                        {
                            ArmFuntion();
                            AutoRunFuntion();
                        }
                        break;
                    case Logic.MachineStatus.AutoRun:
                        {
                            AutoRunFuntion();
                        }
                        break;
                    case Logic.MachineStatus.Homing:  
                        {
                            HomeFunction();
                        }
                        break;

                    case Logic.MachineStatus.Standby: 
                        {
                            StandbyFuntion();
                        }
                        break;
                    case Logic.MachineStatus.WaitHome:   
                        {
                        }
                        break;
                    default:
                        {
                        }
                        break;
                }

                DateTime time3 = DateTime.Now;
                string str3 = time3.ToString("hh:mm:ss:fff");
            }
            catch (Exception ex)
            {
                //Form_Main.Instance().ShowMessage($"主逻辑运行线程执行报错{ex.ToString()}！");
                //===== 2026-11-27 修改：原从后台逻辑线程弹模态框，本循环不等它，异常持续时会每周期 BeginInvoke 一次，
                //对话框叠罗汉且堵死 UI；改为只落日志（旧代码保留在下面注释里）=====
                //Form_Main.Instance().ShowMessage($"主逻辑运行线程执行报错{ex.ToString()}！");
                Program.Write软件运行异常日志("主逻辑运行线程执行报错：" + ex.ToString());
            }
            //===== 2026-11-27 修改：原循环无 Sleep 且线程为最高优先级，
            //长期空转吃满一个核；补 1ms 让出，并支持优雅退出（旧代码保留在下面注释里）=====
            //goto AutoAttachStr;
            if (bAutoLogicExit)
            {
                return;
            }
            System.Threading.Thread.Sleep(1);
            goto AutoAttachStr;
        }



        //======================== 主运行逻辑函数=======================
        public static void StandbyFuntion()
        {
        }
        public static void ArmFuntion()
        {
        }

        public static void MachineStatusCheck()
        {
            //1、读取input,output
            ReadDigitalIO();

            //2、轴状态检测
            AxisIOStatusCheck();

            //3、检测启动，暂停，停止信号
            CheckLogicSignal();

            //4、检查气缸到位报警,，真空报警
            CheckCylinderVacuumArm();

            //5、设备运行状态切换
            MachineStatusTransfer();

            //6、写output
            MainData.WriteAllOutput();

            ////自动运行,自动切换为操作者
            //if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun)
            //{
            //    //设备操作权限 自动登出
            //    if (User.UserLevel == (int)User.UserLevelEnum.EquipEngineer || User.UserLevel == (int)User.UserLevelEnum.Manager)
            //    {
            //        if (AutoTimeoutExitTimer.DelayS(Para_DelayTime.AutoExitTime))
            //        {
            //            User.UserLevel = (int)User.UserLevelEnum.Operator;
            //        }
            //    }
            //}
            //else
            //{
            //    //AutoTimeoutExitTimer.ReSet();
            //}
        }

        /// <summary>
        /// 1 读取普通 输入输出点 状态
        /// </summary>
        public static void ReadDigitalIO()
        {
       
            //IO模块输入信号
            for (uint portNo = 0; portNo <= Logic.Card0DiPort.Length - 1; portNo++)
            {
                MainData.MotionCard0.YKReadDI(portNo, out Logic.Card0DiPort[portNo]);
                for (int iobit = 0; iobit <= 7; iobit++)
                {
                    Logic.Card0DiBit[portNo, iobit] = ((Logic.Card0DiPort[portNo] >> iobit) & 1);

                    uint index = (uint)(portNo * 10 + iobit);
                    if (YKInput.InputDic.ContainsKey(index))
                    {
                        YKInput.InputDic[index].Value = Logic.Card0DiBit[portNo, iobit] == 0 ? false : true;
                    }

                }
            }
            //IO模块输出信号
            for (uint portNo = 0; portNo <= Logic.Card0DoPort.Length - 1; portNo++)
            {
                MainData.MotionCard0.YKReadD0(portNo,out Logic.Card0DoPort[portNo]);
                for (int iobit = 0; iobit <= 7; iobit++)
                {
                    Logic.Card0DoBit[portNo, iobit] = ((Logic.Card0DoPort[portNo] >> iobit) & 1);
                    uint index = (uint)(portNo * 10 + iobit);
                    if (YKOutput.OutputDic.ContainsKey(index))
                    {
                        YKOutput.OutputDic[index].Value = Logic.Card0DoBit[portNo, iobit] == 0 ? false : true;
                    }
                }
            }
        }

        /// <summary>
        /// 2 轴状态检测
        /// </summary>
        public static void AxisIOStatusCheck()
        {
            double CurPos = MainData.LeftTurntableR.GetCurrentPos();

            //=================获取 轴当前位置===========================================
            for (int index = 0; index <= MainData.vAxis.Length -1; index++)
            {
                //=======获取 轴当前位置=====
                MainData.vAxis[index].GetCurrentPos();
                //======获取 轴目标位置
                MainData.vAxis[index].GetTargetPos();
                //====== 获取 轴当前状态status(需要用到上面的位置信息) ======
                MainData.vAxis[index].GetStatus();
                //// =================获取 轴 IO Status，显示轴报警=======================
                MainData.vAxis[index].GetIOStatus();

            
                //任何情况下，都会 判断轴的报警信号
                if (MainData.vAxis[index].GetAlarmRise())
                {
                    Alarm.Axis报警[index] = true;
                    //Logic.MachineHomeDone = false;
                    //Logic.HighArmOfSotfware = true;    //发出报警信号
                    Logic.LowArmOfSotfware = true;       //轴报警，设备暂停，清除轴报警可以继续启动
                }
            }

            //=================电爪状态（电爪不是轴，不在 vAxis 里，单独刷新）============
            //电爪没有使能/限位/点动，只需要：读 G100/G101/G102/G105（或旋转 G109/G106-107），
            //把 Grip State 映射成 m_bNormalStop / m_bStop，供流程判断“开合到位 / 已夹住”。
            for (int i = 0; i < MainData.vGripper.Length; i++)
            {
                MainData.vGripper[i].Update();

                //电爪错误码上升沿 = 报警，同样暂停设备（Axis报警 数组长度 100，编号 63~70 不越界）
                if (MainData.vGripper[i].GetAlarmRise())
                {
                    Alarm.Axis报警[MainData.vGripper[i].m_AxisID] = true;
                    Logic.LowArmOfSotfware = true;
                }
            }

            //只在自动运行流程中，才会 判断限位信号进行报警
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun)
            {
                for (int index = 0; index <= MainData.vAxis.Length - 1; index++)
                {
                    if (MainData.vAxis[index].GetPELRise())
                    {
                        Alarm.Axis正限位报警[index] = true;
                    }
                    if (MainData.vAxis[index].GetNELRise())
                    {
                        Alarm.Axis负限位报警[index] = true;
                    }
                }
            }
        }

        /// <summary>
        /// 3  检测Start，Pause，Stop信号
        /// </summary>
        public static void CheckLogicSignal()
        {
            //气压检测报警
            if ((Logic.MachineRunStep == Logic.MachineStatus.AutoRun && Logic.MachinePauseFlag == false)|| Logic.MachineRunStep == Logic.MachineStatus.Homing)
            {
                //if (!MainData.Input_气压检测1.Value)
                //{
                //    Alarm.气压检测报警 = true;
                //    Logic.LowArmOfSotfware = true;   //安全门打开，导致设备报警
                //}
            }

            //急停信号判断
            if (!MainData.Input_急停按钮.Value &&  Logic.Input_EmgLock == false)
            {
                Logic.Input_EmgLock = true;
                //1、轴断使能
                MainData.ServeOffAllAxis();
                //2、自动，回零步骤清零

                //3、输出报警信息
                AlarmManager.AddAlarm("急停按钮被按下",level:1,"急停按钮开关");
                //4、状态切换
                Logic.MachineHomeDone = false;
                Logic.HighArmOfSotfware = true;     //发出报警信号
                //附带：高等级报警标志
                Logic.MachineHighArmFlag = true;
                //直接转为报警状态
                Logic.MachineRunStep = Logic.MachineStatus.Arm;
                //Alarm.Emg报警 = true;
                g_HomeAttachStep = HomeAttachStep.None;
                ////清除自动步骤
                ResetAutoStep();
            }
            else if (MainData.Input_急停按钮.Value)
            {
                Logic.Input_EmgLock = false;
            }

            if (MainData.Input_左上料.Value && Logic.Input_LeftSiloFeedLock == false)
            {
                Logic.Input_LeftSiloFeedLock = true;
                Memory.LeftSiloFeedSignal = true;
            }
            else if(!MainData.Input_左上料.Value)
            {
                Logic.Input_LeftSiloFeedLock = false;
            }
            if (MainData.Input_不良下料.Value && Logic.Input_NgTrayFeedLock == false)
            {
                Logic.Input_NgTrayFeedLock = true;
                Memory.NGTrayFeedSignal = true;
            }
            else if (!MainData.Input_不良下料.Value)
            {
                Logic.Input_NgTrayFeedLock = false;
            }

            if (MainData.Input_右上料.Value && Logic.Input_RightSiloFeedLock == false)
            {
                Logic.Input_RightSiloFeedLock = true;
                Memory.RightSiloFeedSignal = true;
            }
            else if (!MainData.Input_右上料.Value)
            {
                Logic.Input_RightSiloFeedLock = false;
            }


            //开始信号
            if (MainData.Input_启动按钮.Value && Logic.Input_StartLock == false)
            {
                if (!Logic.MachineAutoMode)
                {
                    OneKeyMoveProcess.MachinePauseFlag = false;
                    return;
                }
                
                
                AlarmManager.WarnSoft = false;
                //Lock信号
                Logic.Input_StartLock = true;


                //if (!Para_System.b屏蔽安全门 && !MainData.Input_安全门.Value)
                //{
                //    Form_Main.Instance().ShowMessage("前侧安全门 未关上！");
                //    return;
                //}
                if (!MainData.MotionCard0.m_bInitOK)
                {
                    Form_Main.Instance().ShowMessage("运动控制卡未初始化!");
                    return;
                }
                if (Logic.MachineRunStep == Logic.MachineStatus.Homing)
                {
                    Form_Main.Instance().ShowMessage("设备正在回零中！");
                    return;
                }
                if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && Logic.MachinePauseFlag == false)
                {
                    Form_Main.Instance().ShowMessage("设备正在自动运行中！");
                    return;
                }
                if (Logic.MachineRunStep == Logic.MachineStatus.Arm)
                {
                    Form_Main.Instance().ShowMessage("设备正在报警中！");
                    return;
                }
                if (Logic.MachineHomeDone == false)
                {
                    Form_Main.Instance().ShowMessage("设备未复位，无法自动运行！");
                    return;
                }
                if (!MainData.CheckAllCamIsOpen())
                {
                    Form_Main.Instance().ShowMessage("相机未全部连接，请检查！");
                    return;
                }
                if (!MainData.CheckAllAxisIsServe())
                {
                    Form_Main.Instance().ShowMessage("轴未全部使能！");
                    return;
                }
                if (!MainData.CheckAllAxisIsInPos())
                {
                    Form_Main.Instance().ShowMessage("至少有一个轴不在不在目标位置，请手动处理！");
                    return;
                }
                if (MainProcess.StationInitialing)
                {
                    Form_Main.Instance().ShowMessage("工位处于初始化流程中");
                    return;
                }
                if (MainProcess.StationInitialError)
                {
                    Form_Main.Instance().ShowMessage("工位初始化失败,无法启动");
                    return;
                }

                Logic.StartOfSotfware = true;      //启动信号
                Form_Main.Instance().EnableOpeButton(start:true, pause:true, stop:true, home:true);
            }
            else if (!MainData.Input_启动按钮.Value)
            {
                Logic.Input_StartLock = false;
            }

            //暂停信号
            if (MainData.Input_暂停按钮.Value && Logic.Input_PauseLock == false)
            {

                OneKeyMoveProcess.MachinePauseFlag = true;

                Logic.Input_PauseLock = true;
                if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun || Logic.MachineRunStep == Logic.MachineStatus.Homing)
                {
                    Logic.PauseOfSotfware = true;
                }
                if (Logic.MachineRunStep == Logic.MachineStatus.Homing)
                {
                    Logic.MachinePauseFlag = false;
                    Logic.MachineStopFlag = false;
                    Logic.MachineRunStep = Logic.MachineStatus.WaitHome;
                    return;
                }

            }
            else if (!MainData.Input_暂停按钮.Value)
            {
                Logic.Input_PauseLock = false;

            }

         
            //bool FronSafedoorAlarm = !MainData.Input_前安全门1.Value || !MainData.Input_前安全门2.Value;
            //bool LeftSafedoorAlarm = !MainData.Input_左安全移门1.Value || !MainData.Input_左安全移门2.Value || !MainData.Input_左中安全门1.Value || !MainData.Input_左中安全门1.Value;
            //bool RightSafedoorAlarm =   !MainData.Input_右中安全门1.Value || !MainData.Input_右中安全门2.Value || !MainData.Input_右前安全门1.Value || !MainData.Input_右前安全门2.Value;

            //bool SafeDoorAlarm = FronSafedoorAlarm || LeftSafedoorAlarm || RightSafedoorAlarm;
            //bool LeftRightDoorAlarm = LeftSafedoorAlarm || RightSafedoorAlarm;
            //bool AutoRun = Logic.MachineRunStep == Logic.MachineStatus.AutoRun && Logic.MachinePauseFlag == false;
            //bool Homing = Logic.MachineRunStep == Logic.MachineStatus.Homing;
            //if (!Para_System.b屏蔽安全门&&(AutoRun|| Homing))
            //{
            //    if (SafeDoorAlarm && Logic.Input_SafeDoorCheckLock == false)
            //    {
            //        Logic.Input_SafeDoorCheckLock = true;
            //        if (LeftRightDoorAlarm)
            //        {
            //            Memory.IsCheckBaffleDone = false;
            //        }
            //        AlarmManager.AddAlarm($"安全门检测报警：前{FronSafedoorAlarm}；左{LeftSafedoorAlarm}；右{RightSafedoorAlarm}", level: 1, source: "安全门检测模块");
            //    }
            //    else if (!SafeDoorAlarm)
            //    {
            //        Logic.Input_SafeDoorCheckLock = false;
            //    }
            //}

            // 设备整机复位信号（长按 复位按钮）
            if (MainData.Input_复位按钮.Value&& Logic.Input_HomeLock == false)
            {
                if (Timer_复位按钮长按3秒.DelayMs(3000))
                {
                    Logic.Input_HomeLock = true;
                    if (!User.CheckUserIsLogin())
                    {
                        Form_Main.Instance().ShowMessage("请先登录！");
                        return;
                    }
                    if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)   //管理员 模式下， 如果处于暂停中，可以复位
                    {
                        Form_Main.Instance().ShowMessage("设备在自动运行中，不能整机复位！");
                        return;
                    }
                    if (Logic.MachineRunStep == Logic.MachineStatus.Homing)
                    {
                        Form_Main.Instance().ShowMessage("设备正在复位中！");
                        return;
                    }
                    if (Logic.MachineRunStep == Logic.MachineStatus.Arm)
                    {
                        Form_Main.Instance().ShowMessage("设备报警中，无法复位，请先清除报警！");
                        return;
                    }
                    if (!MainData.CheckAllCamIsOpen())
                    {
                        Form_Main.Instance().ShowMessage("相机未全部连接，请检查！");
                        return;
                    }
                    if (!MainData.CheckAllAxisIsServe())
                    {
                        Form_Main.Instance().ShowMessage("轴未全部使能！");
                        return;
                    }
                    if (CPath.ProductName == "")
                    {
                        Form_Main.Instance().ShowMessage("工程未加载，请打开一个工程!");
                        return;
                    }
                    //不能在此处清理这些信号，需要等进入复位状态以后再清理
                    Logic.HomeOfSotfware = true;
                }
            }
            else if (Logic.Card0DiBit[MainData.Input_复位按钮.m_byteIndex, MainData.Input_复位按钮.m_bitOffset] == Constant.IoOff)
            {
                Timer_复位按钮长按3秒.ReSet();
                Logic.Input_HomeLock = false;
            }

            //设备清除报警信号（短按 复位按钮）
            if (MainData.Input_复位按钮.Value&& Logic.Input_ClearAlarmLock == false)
            {
                Logic.Input_ClearAlarmLock = true;
                Logic.Input_EmgLock = false;
                Logic.Input_SafeDoorCheckLock = false;
                AlarmManager.WarnSoft = false;
                Form_Main.Instance().ClearAlarmMessage();
                Logic.SetOutPutOff(MainData.Output_蜂鸣器);
                if (Logic.MachineRunStep != Logic.MachineStatus.Arm)
                {
                    Form_Main.Instance().EnableOpeButton(start: true, pause: true, stop: true, home: true);
                }
                else if (Logic.MachineRunStep == Logic.MachineStatus.Arm && Logic.MachineLowArmFlag == true)  //机器低级报警 状态
                {
                    Logic.MachineLowArmFlag = false;
                    //使能按钮
                    Form_Main.Instance().EnableOpeButton(start: true, pause: true, stop: true, home: true);
                    Logic.MachineRunStep = Logic.MachineStatus.AutoRun;
                    Logic.MachinePauseFlag = true;
                }
                else if (Logic.MachineRunStep == Logic.MachineStatus.Arm && Logic.MachineHighArmFlag == true)//机器高等级报警 状态
                {
                    Logic.MachineHighArmFlag = false;
                    //使能按钮
                    Form_Main.Instance().EnableOpeButton(start: false, pause: false, stop: true, home: true);
                    Logic.MachineRunStep = Logic.MachineStatus.WaitHome;//机器先进入待复位模式
                    Logic.MachinePauseFlag = false;
                    Logic.MachineStopFlag = false;
                }
            }
            else if(!MainData.Input_复位按钮.Value)
            {
                Logic.Input_ClearAlarmLock = false;
            } 
        }

        /// <summary>
        /// 4 检测气缸 、真空 的报警
        /// </summary>
        public static void CheckCylinderVacuumArm()
        {
            b自动或回零 = (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag || Logic.MachineRunStep == Logic.MachineStatus.Homing);
            b自动过程中 = Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag;

            LogicArm_DCylA站();
            LogicArm_DCylB站();
            LogicArm_DCyl左右上下料();
       
            LogicArm_轴未到位报警();
        }

        /// <summary>
        /// 5 设备状态转换
        /// </summary>
        public static void MachineStatusTransfer()
        {
            #region ======================自动运行逻辑转换================

            if (AlarmManager.LowAlarmSoftAlarm == true)
            {
                AlarmManager.LowAlarmSoftAlarm = false;
                Logic.LowArmOfSotfware = true;
            }

            //收到“低等级报警信号”
            if (Logic.LowArmOfSotfware == true )
            {
                Logic.LowArmOfSotfware = false;
                if (Logic.MachineRunStep == Logic.MachineStatus.Homing)   //回零
                {

                    Logic.SetOutPutOn(MainData.Output_蜂鸣器);
                    //清除整机复位完成标志
                    Logic.MachineHomeDone = false;
                    //直接转为 待复位状态
                    Logic.MachineRunStep = Logic.MachineStatus.WaitHome;
                    //给出报警
                    
                }
                else if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun)  //自动运行中
                {
                
                    //附带：暂停标志（设备已经报警，暂停信号可以提前给出）
                    Logic.MachinePauseFlag = true;
                    //附带：低等级报警标志
                    Logic.MachineLowArmFlag = true;
                    //转为报警状态
                    Logic.MachineRunStep = Logic.MachineStatus.Arm;
                }
            
                Form_Main.Instance().EnableOpeButton(start: false, pause: false, stop: false, home: false);
            }
            //收到“高等级报警信号”
            else if (Logic.HighArmOfSotfware == true)
            {

                Form_Main.Instance().StopOneKeyMoveAllThread();

                Logic.HighArmOfSotfware = false;

                //清除回零标志
                Logic.MachineHomeDone = false;
                //清除软信号
                Logic.StartOfSotfware = false;
                Logic.PauseOfSotfware = false;
                Logic.StopOfSotfware = false;
                Logic.HomeOfSotfware = false;
                   
                //附带：高等级报警标志
                Logic.MachineHighArmFlag = true;
                //转为报警状态
                Logic.MachineRunStep = Logic.MachineStatus.Arm;
                Form_Main.Instance().EnableOpeButton(start: false, pause: false, stop: false, home: false);
            }
            //收到“清料 信号”
            else if (Logic.StopOfSotfware == true)
            {
                if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun)      //如果正在自动运行中
                {
                    //清除信号
                    Logic.StopOfSotfware = false;
                    //设备有了 清料标志，转入结束生产状态
                    Logic.MachineStopFlag = true;
                }
                else if (Logic.MachineRunStep == Logic.MachineStatus.Homing)      //如果正在复位中
                {
                    //清除信号
                    Logic.StopOfSotfware = false;
                    Logic.MachineRunStep = Logic.MachineStatus.WaitHome;
                }

                Form_Main.Instance().EnableOpeButton(start: true, pause: true, stop: false, home: false);
            }
            //收到“暂停/停止 信号” :只有自动运行状态下 才进入暂停/停止
            else if (Logic.PauseOfSotfware == true)
            {

                Logic.PauseOfSotfware = false;
                if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun)
                {
                    Form_Main.Instance().AddOperateRecond("设备整机暂停！");
                    //清除信号
                    Logic.PauseOfSotfware = false;
                    //设备有了暂停标志，转入暂停状态
                    Logic.MachinePauseFlag = true;
                }
                else if (Logic.MachineRunStep == Logic.MachineStatus.Homing)         //如果正在回零过程中，按下“暂停”按钮，即结束回零流程
                {
                    Form_Main.Instance().AddOperateRecond("设备整机回零过程中，停止了！");

                    //清除信号
                    Logic.PauseOfSotfware = false;
                    //处理变量
                    Logic.MachineHomeDone = false;
                    ////转换运行状态
                    Logic.MachineRunStep = Logic.MachineStatus.WaitHome;
                    return;
                }
            }
            //收到“复位信号”
            else if (Logic.HomeOfSotfware == true)
            {
                Form_Main.Instance().AddOperateRecond("设备整机复位！");
                Form_Main.Instance().StopOneKeyMoveAllThread();

                //设置软限位无效
                MainData.DisableSoftLimit();
                //清除信号
                Logic.MachineLowArmFlag = false;
                Logic.MachineHighArmFlag = false;
                Logic.MachineHomeDone = false;
                Logic.MachineAllReady = false;
                Logic.MachineAutoMode = false;

                //清除信号
                Logic.StartOfSotfware = false;
                Logic.PauseOfSotfware = false;
                Logic.StopOfSotfware = false;
                Logic.HomeOfSotfware = false;
                Logic.LowArmOfSotfware = false;
                Logic.HighArmOfSotfware = false;
                ResetAutoStep();


                MainProcess.g_HomeAttachStep = HomeAttachStep.Step0;
                Logic.MachineRunStep = Logic.MachineStatus.Homing;


                //清除信号
                Logic.MachinePauseFlag = false;
                Logic.MachineStopFlag = false;
                Form_Main.Instance().EnableOpeButton(start: false, pause: false, stop: true, home: true);
              
            }
            //收到“开始信号”
            else if (Logic.StartOfSotfware == true )
            {
              
                Form_Main.Instance().StopOneKeyMoveAllThread();
                Form_Main.Instance().AddOperateRecond("设备整机启动！");
                Logic.StartOfSotfware = false;

  
                ////设置相机参数
                //MainData.SetAllCameraPara();     //先暂时这样吧
                //由"非暂停状态"转为"自动运行状态"
                if (Logic.MachineRunStep == Logic.MachineStatus.Standby)//Logic.MachineRunStep != Logic.MachineStatus.AutoRun
                {
                    SetAutoStartStep();
                    Logic.MachineRunStep = Logic.MachineStatus.AutoRun;   
                }
                //由"暂停状态"转为"自动运行状态"
                else if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && Logic.MachinePauseFlag == true)
                {
                    //清除暂停标志
                    Logic.MachinePauseFlag = false;

                }  
            }
            #endregion
        }





















        #region ================= 搬运机构自动运行前置条件（2026-12-18 新增） =================
        //  左搬运三个吸头 Z：外壳夹爪 LeftCarryZ2 / G2吸头 LeftCarryZ3 / 镜片吸头 LeftCarryZ4
        //  右搬运三个吸头 Z：成品夹爪 RightCarryZ2 / 镜片吸头 RightCarryZ1 / 底盖吸头 RightCarryZ3
        //  安全高度在「A/B 转盘公共参数」页示教，存 AStaionPos / BStaionPos 小节
        //  （GripLeftSafeZ / G2TipSafeZ / LensTipSafeZ、GripSafeZ / LensTipSafeZ / CapTipSafeZ）。
        //  判据：每个吸头 Z 的当前位置 >= 各自的安全高度。这台机 Z 轴往下走是负方向（示教等待位都在 0 附近），
        //        所以数值越大 = 抬得越高。
        //  只有返回 true（reason 为空）时，该搬运机构才允许自动运行。

        /// <summary>「Z 高于安全高度」判定容差(mm)：安全高度是示教值，轴停在上面有伺服抖动，留一点死区避免刚好停在安全高度被误判成不安全</summary>
        public static double CarrySafeZTol = 0.05;

        /// <summary>单支吸头 Z 是否高于（已达到）安全高度：高于返回 ""，否则返回原因（可直接写日志 / 弹窗）</summary>
        private static string CheckCarryZAboveSafe(YKAxis axis, double dSafeZ, string strShowName)
        {
            if (axis == null) return "";                                 //没配这支轴就不拦
            if (axis.m_NowPosMm >= dSafeZ - CarrySafeZTol) return "";
            return $"{strShowName}未高于安全高度（当前 {axis.m_NowPosMm:0.000}，安全高度 {dSafeZ:0.000}）";
        }

        /// <summary>
        /// 左搬运机构能否自动运行：外壳夹爪(LeftCarryZ2)、G2吸头(LeftCarryZ3)、镜片吸头(LeftCarryZ4)
        /// 三支 Z 轴都要高于各自的安全高度；任一支不够高就返回 false，reason 说明是哪一支。
        /// </summary>
        public static bool CanLeftCarryAutoRun(out string reason)
        {
            reason = CheckCarryZAboveSafe(MainData.LeftCarryZ2, AStaionPos.GripLeftSafeZ, "左搬运外壳夹爪Z(Z2)");
            if (reason == "") reason = CheckCarryZAboveSafe(MainData.LeftCarryZ3, AStaionPos.G2TipSafeZ, "左搬运G2吸头Z(Z3)");
            if (reason == "") reason = CheckCarryZAboveSafe(MainData.LeftCarryZ4, AStaionPos.LensTipSafeZ, "左搬运镜片吸头Z(Z4)");
            return reason == "";
        }

        /// <summary>左搬运机构能否自动运行（不需要原因时用这个重载）</summary>
        public static bool CanLeftCarryAutoRun()
        {
            string strReason;
            return CanLeftCarryAutoRun(out strReason);
        }

        /// <summary>
        /// 右搬运机构能否自动运行：成品夹爪(RightCarryZ2)、镜片吸头(RightCarryZ1)、底盖吸头(RightCarryZ3)
        /// 三支 Z 轴都要高于各自的安全高度；任一支不够高就返回 false，reason 说明是哪一支。
        /// </summary>
        public static bool CanRightCarryAutoRun(out string reason)
        {
            reason = CheckCarryZAboveSafe(MainData.RightCarryZ2, BStaionPos.GripSafeZ, "右搬运成品夹爪Z(Z2)");
            if (reason == "") reason = CheckCarryZAboveSafe(MainData.RightCarryZ1, BStaionPos.LensTipSafeZ, "右搬运镜片吸头Z(Z1)");
            if (reason == "") reason = CheckCarryZAboveSafe(MainData.RightCarryZ3, BStaionPos.CapTipSafeZ, "右搬运底盖吸头Z(Z3)");
            return reason == "";
        }

        /// <summary>右搬运机构能否自动运行（不需要原因时用这个重载）</summary>
        public static bool CanRightCarryAutoRun()
        {
            string strReason;
            return CanRightCarryAutoRun(out strReason);
        }

        #endregion

    }
}
