using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using csLTDMC;
using System.Threading;

namespace MotionCardDll.DMC
{
    public class DmcCard : IMotionCard
    {
        private bool m_bInit = false;

        public DmcCard()
            : base()
        {
        }
    
        /// <summary>
        /// 构造函数：运动控制卡
        /// </summary>
        /// <param name="Mode">连接模式：0手动，1自动</param>
        /// <param name="BoardId">板卡ID：0,1,2,3,4,。。。。。</param>
        /// <param name="Card_Name">板卡名称：204,208,8254,8258</param>
        /// <param name="StartAxisID">起始轴号</param>
        /// <param name="TotalAxisNum">全部轴数量</param>
        /// <param name="strPath">文件路径</param>
        /// <returns></returns>
        public DmcCard(Int32 Mode, Int32 BoardId, string CardName, Int32 StartAxisID, Int32 TotalAxisNum)
            : base(Mode, BoardId, CardName, StartAxisID, TotalAxisNum)
        {
        }

        public override bool MotionCardInitial(string strPath)
        {
            return true;
        }
        public bool MotionCardInitial(string strPath,string strPath2)
        {
            try
            {
                short ret = 0;
                UInt32[] CardTypeList = new UInt32[8];
                UInt16[] CardIdList = new UInt16[8];
                UInt16 CardNum = 0;
                UInt32 TotalAxisNum = 0;
                //初始化之前复位板卡，关闭办卡
                LTDMC.dmc_board_reset();
                LTDMC.dmc_board_close();
                short num = LTDMC.dmc_board_init();   //板卡初始化，得到板卡数量
                if (num <= 0 || num > 8)
                {
                    m_bInit = false;
                    return false;
                }
                ret = LTDMC.dmc_get_CardInfList(ref CardNum, CardTypeList, CardIdList);
                if (ret != 0)
                {
                    m_bInit = false;
                    return false;
                }
                if (CardIdList[m_CardId] != m_CardId)  //如果CardId列表中，没有对应的预设id，则初始化失败
                {
                    m_bInit = false;
                    return false;
                }
                ret = LTDMC.dmc_get_total_axes((UInt16)m_CardId, ref TotalAxisNum);
                if (m_TotalAxisNum != (Int32)TotalAxisNum)
                {
                    return false;
                }
                ret = LTDMC.dmc_download_configfile((UInt16)m_CardId, strPath);
                if (ret != 0)
                {
                    m_bInit = false;
                    return false;
                }
                ret = LTDMC.dmc_set_debug_mode(1, strPath2);
       
                m_bInit = true;
                return true;
            }
            catch (Exception ex)
            {
                m_bInit = false;
                return false;
            }
        }
        public static bool MotionClose()
        {
            int ret = -1;
            try
            {
                ret = LTDMC.dmc_board_close();
            }
            catch
            {
                return false;
            }
            return ret == 0;

        }

        /// <summary>
        /// 获取全部输入信号,   0:有输入信号  1：没有输入信号
        /// </summary>
        /// <param name="BoardId">  </param>
        /// <param name="Di">  </param>
        /// <returns></returns>
        public int MotionGetDi(ref Int32 DiValue)
        {
            try
            {
                uint TemValue;        //函数返回值
                ushort portno = 0;    //组号：为0 
                TemValue = LTDMC.dmc_read_inport((UInt16)m_CardId, portno);
                DiValue = ~(Int32)TemValue;
                return 1;
            }
            catch
            {
                return -1;
            }
        }

        /// <summary>
        /// 获取全部输出信号   DoValue中的 0:无输出信号 ，1：有输出信号   TemValue中的 0：有输出信号 ，1：无输出信号
        /// </summary>
        /// <param name="BoardId">卡号</param>
        /// <param name="Do">IO状态</param>
        /// <returns></returns>
        public int MotionGetDo(ref Int32 DoValue)
        {
            try
            {
                uint TemValue;         //函数返回值
                ushort portno = 0;               //通用输出IO读取，组号为0
                TemValue = LTDMC.dmc_read_outport((UInt16)m_CardId, portno);
                DoValue = ~(Int32)TemValue;
                return 1;
            }
            catch
            {
                return -1;
            }
        }

        /// <summary>
        /// 写入全部输出信号，DoValue中的 0:无输出信号 ，1：有输出信号    TemValue中的 0：有输出信号 ，1：无输出信号
        /// </summary>
        /// <param name="nValue"></param>
        /// <returns></returns>
        public int MotionWriteDo(int DoValue)
        {
            short Ret = -1;
            try
            {
                uint TemValue = ~(uint)DoValue;
                if(TemValue < 0)
                {
                    int a = 0;
                }
                ushort portno = 0;               //通用输出IO读取，组号为0   
                Ret = LTDMC.dmc_write_outport_16X((UInt16)m_CardId, portno, TemValue);
                return Ret;
            }
            catch
            {
                return -1;
            }
        }

    }

    public class DmcAxis : IAxis
    {
        private static DmcCard m_MotionCard = new DmcCard();

        public double m_AutoRunSpeedHigh = 1.0;          //自动运行速度 mm/s
        public double m_AutoRunSpeedMid = 1.0;           //自动运行速度 mm/s
        public double m_AutoRunSpeedSlow = 1.0;          //自动运行速度 mm/s
        public string m_strSpeedMode ="";

        //Motion Status  （雷赛卡的运动状态）
        public short Stop = -1;               //检测轴运动状态： 0 正在运行  ，1 停止运行
        public int StopReason = -1;           //检测轴停止原因 

        short nRet = -1; //函数返回值
        public DmcAxis()
            : base()
        {

        }

        public DmcAxis(int nAxisID)
            : base(nAxisID)
        {
        }

        public DmcAxis(DmcCard Card, int nAxisID, string strName, double dScale, double dAllowDeviation, double dMaxSpeed)
        {
            m_MotionCard = Card;
            m_strName = strName;
            m_Scale = dScale;
            m_AllowDeviation = dAllowDeviation;
            m_AxisID = nAxisID;
            m_MaxSpeed = dMaxSpeed;
            m_MaxJogSpeed = 200;
            m_VS = 0.0;
            m_VE = 0.0;
        }

        /// <summary>
        /// 设置“加速时间，减速时间，S段速度参数，容许误差”等参数 到板卡
        /// </summary>
        /// <param name="AccTime"></param>
        /// <param name="DecTime"></param>
        /// <param name="RunSpeed"></param>
        /// <param name="JogSpeed"></param>
        /// <param name="JogDirection"></param>
        public override bool SetParaToCard()
        {
            try
            {
                //double MinSpeed = 0;
                //double MaxSpeed = m_AutoRunSpeed * m_Scale;
                double Tacc = m_AccTime/1000;
                double Tdec = m_DecTime/1000;
                //double VE = 0;
                double s_para = 0.005;
                double factor = 0.01;
               // LTDMC.dmc_set_profile((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, MinSpeed, MaxSpeed, m_AccTime, m_AccTime, VE);//设置速度参数
                LTDMC.dmc_set_s_profile((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, 0, s_para);//设置S段速度参数
                LTDMC.dmc_set_dec_stop_time((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, Tdec); //设置减速停止时间
                LTDMC.dmc_set_factor_error((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, factor, (Int32)(m_AllowDeviation * m_Scale));   //设置轴容许误差
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 从 板卡 获取参数
        /// </summary>
        /// <returns></returns>
        public override bool GetParaFromCard()
        {
            try
            {
                double Acc = 0, Dec = 0, Vs = 0, MinSpeed = 0, MaxSpeed = 0, VE = 0, stop_vel = 0;
                LTDMC.dmc_get_profile((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, ref MinSpeed, ref MaxSpeed, ref Acc, ref Dec, ref stop_vel);
                m_AccTime = Acc;
                m_DecTime = Dec;
                m_VS = 0;
                m_MaxSpeed = MaxSpeed / m_Scale;
                m_VE = stop_vel / m_Scale;
                return true;
            }
            catch
            {
                return false;
            }

        }

        /// <summary>
        /// 设置自动运行参数（主要是提前单独设置“速度”）
        /// </summary>
        /// <returns></returns>
        public bool SetAutoMovePara()
        {
            double MinSpeed = 0;
            double MaxSpeed = m_AutoRunSpeed * m_Scale;
            double Tacc = m_AccTime/1000;
            double Tdec = m_DecTime/1000;
            double VE = 0;
            try
            {
                LTDMC.dmc_set_profile((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, MinSpeed, MaxSpeed, Tacc, Tdec, VE);  //设置速度参数
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 设置手动运行参数（主要是提前设置“速度”）
        /// </summary>
        /// <returns></returns>
        public bool SetManualMovePara()
        {
            double MinSpeed = 0;
            double MaxSpeed = m_ManualRunSpeed * m_Scale;
            double Tacc = m_AccTime/1000;
            double Tdec = m_AccTime/1000;
            double VE = 0;
            double S_factor = 0.005;   //S段时间 0.005s
            try
            {
                LTDMC.dmc_set_profile((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, MinSpeed, MaxSpeed, Tacc, Tdec, VE);//设置速度参数
                LTDMC.dmc_set_s_profile((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, 0, S_factor);  //设置S段速度参数
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 设置回零运行参数（主要是提前设置“速度”,因为没有单独的回零速度）
        /// </summary>
        /// <param name="Min_Vel"></param>
        /// <param name="Max_Vel"></param>
        /// <param name="Tacc"></param>
        /// <param name="Tdec"></param>
        /// <param name="stop_vel"></param>
        /// <param name="s_para"></param>
        /// <returns></returns>
        public bool SetHomePara(double Min_Vel, double Max_Vel, double Tacc, double Tdec, double stop_vel ,double s_para)
        {
            try
            {
                double MinVel = Min_Vel * m_Scale;
                double MaxVel = Max_Vel * m_Scale;
                UInt16 CardNo = (UInt16)m_MotionCard.m_CardId;  //卡号
                UInt16 Axis = (UInt16)m_AxisID;                   //轴号

                //设置原点信号的有效电平(读取文件参数)
                ushort org_logic = 0;   //原点有效电平逻辑   0：低电平有效（全部设置为 低有效）
                double filter = 0;      //保留参数
                // LTDMC.dmc_set_home_pin_logic(CardNo, Axis, org_logic, filter);
                //设置回零模式(读取文件参数)
                UInt16 home_dir = 0;     //回零方向：    0负方向回零   1正方向回零
                double vel_mode = 1.0;   //回零速度模式： 0低速回零 1高速回零
                ushort home_mode = 0;    //回零模式： 0，1，2 
                ushort EZ_count = 0;     //保留参数
                //LTDMC.dmc_set_homemode(CardNo, Axis, home_dir, vel_mode, home_mode, EZ_count);

                //设置梯形速度曲线
                LTDMC.dmc_set_profile((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, Min_Vel, MaxVel, Tacc, Tdec, stop_vel);//设置速度参数

                LTDMC.dmc_set_s_profile((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, 0, s_para);  //设置S段速度参数
                LTDMC.dmc_set_dec_stop_time((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, 0.005);  //设置减速停止时间
                return true;
            }
            catch
            {
                return false;
            }


        }

        /// <summary>
        /// 绝对运动：基于自动速度
        /// </summary>
        /// <param name="TargetPosMm"></param>
        /// <returns></returns>
        public override bool MoveAbsPosBaseAuto(double TargetPosMm)
        {
            int ret = -1;
            try
            {
                //更新目标位置
                m_TarPosMm = TargetPosMm;
                //清除信号
                m_bNormalStop = false;
                m_bInTarPos = false;

                ushort posi_mode = 1;// 运动模式，0：相对坐标模式，1：绝对坐标模式
                SetAutoMovePara();
                ret = LTDMC.dmc_pmove((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, (Int32)(m_TarPosMm * m_Scale), posi_mode);
                return ret==0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 相对运动：基于自动速度
        /// </summary>
        /// <param name="Distance"></param>
        /// <returns></returns>
        public override bool MoveRelPosBaseAuto(double Distance)
        {
            int ret = -1;
            try
            {
                //更新目标位置
                m_TarPosMm = m_NowPosMm + Distance;
                //清除信号
                m_bNormalStop = false;
                m_bInTarPos = false;

                ushort posi_mode = 0;// 运动模式，0：相对坐标模式，1：绝对坐标模式
                SetAutoMovePara();
                ret = LTDMC.dmc_pmove((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, (Int32)(Distance * m_Scale), posi_mode);
                return true;
            }
            catch
            {
                return true;
            }
        }

        /// <summary>
        /// 绝对运动：基于手动速度
        /// </summary>
        /// <param name="TargetPosMm"></param>
        /// <returns></returns>
        public override bool MoveAbsPosBaseManual(double TargetPosMm)
        {
            int ret = -1;
            try
            {
                //更新目标位置
                m_TarPosMm = TargetPosMm;
                //清除信号
                m_bInTarPos = false;
                m_bNormalStop = false;

                ushort CardNo = (ushort)m_MotionCard.m_CardId;
                ushort AxisNo = (ushort)m_AxisID;
         
                double Tacc = m_AccTime/1000;
                double Tdec = m_AccTime/1000;
                double Min_Vel = 0;
                double Max_Vel = m_ManualRunSpeed * m_Scale;
                double stop_vel = 0;
                double s_para = 0.5;
                ushort posi_mode = 1;// 运动模式，0：相对坐标模式，1：绝对坐标模式
                SetManualMovePara();
                ret = LTDMC.dmc_pmove((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, (Int32)(m_TarPosMm * m_Scale), posi_mode);
                //ret = LTDMC.dmc_pmove_extern(CardNo, AxisNo, dist, Tacc, Tdec, Min_Vel, Max_Vel, stop_vel, s_para, posi_mode);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 相对运动：基于手动速度
        /// </summary>
        /// <param name="Distance"></param>
        /// <returns></returns>
        public override bool MoveRelPosBaseManual(double Distance)
        {
            short ret = -1;
            try
            {
                //更新目标位置
                m_TarPosMm = m_NowPosMm + Distance;
                //清除信号
                m_bNormalStop = false;
                m_bInTarPos = false;

                ushort CardNo = (ushort)m_MotionCard.m_CardId;
                ushort AxisNo = (ushort)m_AxisID;
                double dist = Distance * m_Scale;
                double Tacc = m_AccTime/1000;
                double Tdec = m_AccTime/1000;
                double Min_Vel = 0;
                double Max_Vel = m_ManualRunSpeed * m_Scale;
                double stop_vel = 0;
                double s_para = 0.005;
                ushort posi_mode = 0;// 运动模式，0：相对坐标模式，1：绝对坐标模式
                SetManualMovePara();
                ret = LTDMC.dmc_pmove((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, (Int32)(Distance * m_Scale), posi_mode);
                //ret = LTDMC.dmc_pmove_extern(CardNo, AxisNo, dist, Tacc, Tdec, Min_Vel, Max_Vel, stop_vel, s_para, posi_mode);
                return ret == 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 清除轴报警
        /// </summary>
        /// <returns></returns>
        public override bool ResetAxisStopReason()
        {
            try
            {
                //清除指定轴的停止原因
                LTDMC.dmc_clear_stop_reason((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);
                return true;
            }
            catch
            {
                return true;
            }
        }

        /// <summary>
        ///  设置轴当前位置
        /// </summary>
        /// <param name="PosMm"></param>
        /// <returns></returns>
        public override bool SetPosition(double PosMm)
        {
            try
            {
                m_TarPosMm = PosMm;
                LTDMC.dmc_set_position((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, (int)(PosMm / m_Scale)); //设置指定轴的当前指令位置值
                LTDMC.dmc_set_encoder((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, (int)(PosMm / m_Scale));
                return true;
            }
            catch
            {

                return false;
            }

        }

        /// <summary>
        /// 获取轴的当前位置
        /// </summary>
        /// <returns></returns>
        public override double GetCurrentPos()
        {
            double PosPulse = 0;
            try
            {
                if (0 <= m_AxisID && m_AxisID <= 7)
                {
                    //获取轴的反馈脉冲 当前位置(编码器反馈)
                    PosPulse = LTDMC.dmc_get_encoder((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);
                    m_NowPosMm = PosPulse / m_Scale;
                }
                else
                {
                    //获取轴的指令脉冲 当前位置
                    PosPulse = LTDMC.dmc_get_position((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);
                    m_NowPosMm = PosPulse / m_Scale;
                }
            }
            catch
            {

            }
            return m_NowPosMm;
        }

        /// <summary>
        /// 获取轴的目标位置
        /// </summary>
        /// <returns></returns>
        public override double GetTargetPos()
        {
            return m_TarPosMm;
        }

        /// <summary>
        /// 停止
        /// </summary>
        /// <returns></returns>
        public override bool StopMove()
        {
            short ret = -1;
            try
            {
                ushort stop_mode = 0; //制动方式，0：减速停止，1：紧急停止
                ret = LTDMC.dmc_set_dec_stop_time((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, 0.05);//设置减速停止时间
                ret = LTDMC.dmc_stop((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, stop_mode);
                //ret = LTDMC.dmc_emg_stop((UInt16)m_MotionCard.m_CardId);
                return ret == 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 急停
        /// </summary>
        /// <returns></returns>
        public override bool EMGStop()
        {
            short ret = -1;
            try
            {
                ushort stop_mode = 1; //制动方式，0：减速停止，1：紧急停止
                ret = LTDMC.dmc_set_dec_stop_time((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, 0.05);//设置减速停止时间
                ret = LTDMC.dmc_stop((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, stop_mode);

                return true;
            }
            catch
            {
                return false;
            }

        }

        /// <summary>
        /// 伺服 使能
        /// </summary>
        /// <returns></returns>
        public override bool ServoOn()
        {
            try
            {
                ushort SvOn = 0;
                short ret = LTDMC.dmc_write_sevon_pin((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, SvOn);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 伺服 掉使能
        /// </summary>
        /// <returns></returns>
        public override bool ServoOff()
        {
            try
            {
                ushort SvOff = 1;
                short ret = LTDMC.dmc_write_sevon_pin((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, SvOff);
                return true;
            }
            catch
            {
                return false;
            }
        }


        /// <summary>
        /// 读取使能状态 0：使能状态  1：失能状态 
        /// </summary>
        /// <returns></returns>
        public bool IsServoOn()
        {
            try
            {
                short ret = LTDMC.dmc_read_sevon_pin((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);
                if(ret == 0)
                {
                    return true;
                }  
                return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 回零
        /// </summary>
        /// <returns></returns>
        public override bool HomeMove()
        {
            short ret = -1;
            UInt16 home_dir = 0; double vel = 0; UInt16 home_mode = 0; UInt16 EZ_count = 0;
            try
            {
                m_bNormalStop = false;
                m_bInTarPos = false;

                ret = LTDMC.dmc_home_move((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);//启动回零
                ret = LTDMC.dmc_get_homemode((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, ref home_dir, ref vel, ref home_mode, ref EZ_count);
                return ret == 0;
            }
            catch
            {

                return false;
            }

        }

        /// <summary>
        /// state 回零执行状态，1：回零完成，0：回零未完成
        /// </summary>
        /// <returns></returns>
        public bool CheckHomeDone()
        {
            short ret2 ;
            UInt16 TemState = 0 ;
            try
            {  
                nRet = LTDMC.dmc_get_home_result((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, ref TemState);//读取回零执行状态
                ret2 = LTDMC.dmc_check_done((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);
            }
            catch
            {
                return false;
            }
            return nRet == 0 && TemState == 1  && ret2 == 1;
        }

        /// <summary>
        /// 获取轴的IO状态
        /// </summary>
        /// <returns></returns>
        public override bool GetIOStatus()
        {
            try
            {
                UInt32 IOstatus = 0;
                long TempSevOn = -1;
                IOstatus = LTDMC.dmc_axis_io_status((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);

                ALM = ((IOstatus >> 0) & 1) == 1 ? true : false;    // 不报警 为false ，报警为 true  1：表示伺服报警信号 ALM 为 ON； 0：OFF
                PEL = ((IOstatus >> 1) & 1) == 1 ? true : false;    // 常态为false                   1：表示正硬限位信号 +EL 为 ON； 0：OFF
                NEL = ((IOstatus >> 2) & 1) == 1 ? true : false;    // 常态为false                   1：表示负硬限位信号–EL 为 ON； 0：OFF
                EMG = ((IOstatus >> 3) & 1) == 1 ? true : false;    // 不用                          1：表示急停信号 EMG 为 ON； 0：OFF
                ORG = ((IOstatus >> 4) & 1) == 1 ? true : false;    // 常态为false                   1：表示原点信号 ORG 为 ON； 0：OFF
                SPEL = ((IOstatus >> 6) & 1) == 1 ? true : false;   //                               1：表示正软限位信号+SL 为 ON； 0：OFF
                SNEL = ((IOstatus >> 7) & 1) == 1 ? true : false;   //                               1：表示负软件限位信号-SL 为 ON； 0：OFF
                INP = ((IOstatus >> 8) & 1) == 1 ? true : false;    //常态为false
                EZ = ((IOstatus >> 9) & 1) == 1 ? true : false;     //常态为false

                TempSevOn = LTDMC.dmc_read_sevon_pin((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);
                SVON = (TempSevOn == 0) ? true : false;      //有使能为true ，无使能为false

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 获取轴的当前运行状态
        /// </summary>
        /// <returns></returns>
        public override bool GetStatus()
        {
            try
            {
                //返回值为1：停止中 ， 0：运动中 
                m_bStop = LTDMC.dmc_check_done((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID) == 1 ? true : false; 
                LTDMC.dmc_get_stop_reason((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, ref StopReason);
                m_bNormalStop = (Stop == 1 && StopReason == (int)LTDMC.StopReason.NormalStop) ? true : false;
            }
            catch
            {
                m_bStop = false;
                m_bNormalStop = false;
            }

            if (Math.Abs(m_NowPosMm - m_TarPosMm) <= m_AllowDeviation && m_bNormalStop && m_bHomeDone)
            {
                m_bInTarPos = true;
            }
            else
            {
                m_bInTarPos = false;
            }

            if (Math.Abs(m_NowPosMm - 0) <= m_AllowDeviation && m_bNormalStop && m_bHomeDone)
            {
                m_bInZeroPos = true;
            }
            else
            {
                m_bInZeroPos = false;
            }

            //检查编码器到位  0 误差范围之外  1误差范围之内
            //注意：函数调用后会等待轴到位后返回，如果调用函数 100ms 内未到位，函数超时返回认为不到位
            //if (LTDMC.dmc_check_success_encoder((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID) == 1)
            //{
            //    m_bInTarPos = true;
            //}
            //else
            //{
            //    m_bInTarPos = false;
            //}
            //检查指令到位
            //if(LTDMC.dmc_check_success_pulse((UInt16)m_MotionCard.m_CardId,(UInt16)m_AxisID)==1)
            //{

            //    m_bInTarPos = true;
            //}                  

            return true;
        }

        /// <summary>
        /// 获取正限位的上升沿
        /// </summary>
        /// <returns></returns>
        public override bool GetPELRise()
        {
            if (PEL != OldPEL)
            {
                OldPEL = PEL;
                if (PEL)
                {
                    return true;
                }
            }
            else if(SPEL != OldSPEL)
            {
                OldPEL = PEL;
                if (SPEL)
                {
                    return true;
                }
            }
            return false;
        }

        public override bool GetNELRise()
        {
            if (NEL != OldNEL)
            {
                OldNEL = NEL;
                if (NEL)
                {
                    return true;
                }
            }
            else if (SNEL != OldSNEL)
            {
                OldSNEL = SNEL;
                if (SNEL)
                {
                    return true;
                }
            }
            return false;
        }

        public override bool GetAlarmRise()
        {
            if (ALM != OldAlarm)
            {
                OldAlarm = ALM;
                if (ALM)
                {
                    return true;
                }
            }
            return false;
        }

        public override bool GetSvOnFall()
        {
            if (SVON != OldSvOn)
            {
                OldSvOn = SVON;
                if (!SVON)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 软限位设置
        /// </summary>
        /// <returns></returns>
        public override bool DisableSoftLimit()
        {
            try
            {
                UInt16 enable = 0;                             //软限位使能： 0 禁止  1使能
                UInt16 source_sel = 1;                         //计数器选择，0：指令位置计数器，1：编码器计数器
                UInt16 SL_action = 1;                          //限位停止方式，0：减速停止，1：立即停止
                Int32 N_limit = (Int32)(m_SNELPos * m_Scale);  //负限位  pulse
                Int32 P_limit = (Int32)(m_SPELPos * m_Scale);   //正限位  pulse
                LTDMC.dmc_set_softlimit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, enable, source_sel, SL_action, N_limit, P_limit);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 软限位设置
        /// </summary>
        /// <returns></returns>
        public override bool EnableSoftLimit()
        {
            try
            {
                UInt16 enable = 1;                       //软限位使能：0 禁止  1使能
                UInt16 source_sel = 1;                   //计数器选择，0：指令位置计数器，1：编码器计数器
                UInt16 SL_action = 1;                    //限位停止方式，0：减速停止，1：立即停止
                Int32 N_limit = (Int32)(m_SNELPos * m_Scale);  //负限位  pulse
                Int32 P_limit = (Int32)(m_SPELPos * m_Scale);   //正限位  pulse
                LTDMC.dmc_set_softlimit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, enable, source_sel, SL_action,  N_limit,  P_limit);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 硬限位设置    //硬限位使能： 0 正负禁止  1正负允许  2正禁止负允许  3正允许负禁止
        /// </summary>
        /// <returns></returns>
        public bool DisableHardLimit(ushort enable)
        {
            try
            {
                ushort logic = 0;
                ushort mode = 0;
                Int32 N_limit = (Int32)(m_SNELPos * m_Scale);  //负限位  pulse
                Int32 P_limit = (Int32)(m_SPELPos * m_Scale);   //正限位  pulse
                LTDMC.dmc_set_el_mode((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, enable, logic, mode);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 硬限位设置   硬限位使能： 0 正负禁止  1正负允许  2正禁止负允许  3正允许负禁止
        /// </summary>
        /// <returns></returns>
        public bool EnableHardLimit(ushort enable)
        {
            try
            {
                ushort logic = 0;
                ushort mode = 0;
                Int32 N_limit = (Int32)(m_SNELPos * m_Scale);  //负限位  pulse
                Int32 P_limit = (Int32)(m_SPELPos * m_Scale);   //正限位  pulse
                LTDMC.dmc_set_el_mode((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, enable, logic, mode);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool EnableSoftLimit(int source)
        {
            try
            {
                UInt16 enable = 1;                        //软限位使能：0 禁止  1使能
                UInt16 source_sel = (UInt16)source;       //计数器选择，0：指令位置计数器，1：编码器计数器
                UInt16 SL_action = 1;                     //限位停止方式，0：减速停止，1：立即停止
                Int32 N_limit = (Int32)(m_SNELPos * m_Scale);  //负限位  pulse
                Int32 P_limit = (Int32)(m_SPELPos * m_Scale);   //正限位  pulse
                LTDMC.dmc_set_softlimit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, enable, source_sel, SL_action, N_limit, P_limit);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 读取轴参数
        /// </summary>
        /// <param name="strpath"></param>
        /// <returns></returns>
        public override bool ReadPara(string strpath)
        {
            // try
            //{
            m_AutoRunSpeed = IniOperate.Read_double(m_strName, "AutoRunSpeed", strpath);
            m_ManualRunSpeed = IniOperate.Read_double(m_strName, "ManualRunSpeed", strpath);
            m_AccTime = IniOperate.Read_double(m_strName, "AccTime", strpath);
            m_DecTime = IniOperate.Read_double(m_strName, "DecTime", strpath);
            m_HomeOffset = IniOperate.Read_double(m_strName, "HomeOffset", strpath);
            m_SPELPos = IniOperate.Read_double(m_strName, "SPELPos", strpath);
            m_SNELPos = IniOperate.Read_double(m_strName, "SNELPos", strpath);
            return true;
            //}
           // catch
            //{
                //return false;
            //}
        }

        /// <summary>
        /// 保存轴参数
        /// </summary>
        /// <param name="strpath"></param>
        /// <returns></returns>
        public override bool WritePara(string strpath)
        {
            IniOperate.Write(m_strName, "AutoRunSpeed", m_AutoRunSpeed.ToString(), strpath);
            IniOperate.Write(m_strName, "ManualRunSpeed", m_ManualRunSpeed.ToString(), strpath);

            IniOperate.Write(m_strName, "AccTime", m_AccTime.ToString(), strpath);
            IniOperate.Write(m_strName, "DecTime", m_DecTime.ToString(), strpath);
            IniOperate.Write(m_strName, "HomeOffset", m_HomeOffset.ToString(), strpath);
            IniOperate.Write(m_strName, "SPELPos", m_SPELPos.ToString(), strpath);
            IniOperate.Write(m_strName, "SNELPos", m_SNELPos.ToString(), strpath);

            return true;
        }
    }

    public class DmcInput : IInput
    {
        private static DmcCard m_MotionCard = new DmcCard();
        //
        public int m_nIOBit = 0;
        public DmcInput()
            : base()
        {

        }

        public DmcInput(DmcCard MotionCard, int bit)
        {
            m_MotionCard = MotionCard;
            m_nIOBit = bit;
        }

        /// <summary>
        /// 读取单通道参数
        /// </summary>
        /// <returns></returns>
        public override int ReadInput()
        {
            int ret = -1;
            try
            {
                ret = LTDMC.dmc_read_inbit((UInt16)m_MotionCard.m_CardId, (UInt16)m_nIOBit);
                if (ret == 1)
                {
                    ret = 0;
                }
                else if (ret == 0)
                {
                    ret = 1;
                }

                return ret;
            }
            catch
            {
                return -1;
            }
        }

    }

    public class DmcOutput : IOutput
    {
        //
        private static DmcCard m_MotionCard = new DmcCard();
        //IO位
        public int m_nIOBit = -1;

        public DmcOutput()
            : base()
        {

        }

        public DmcOutput(DmcCard MotionCard, int bit)
        {
            m_MotionCard = MotionCard;
            m_nIOBit = bit;
        }

        /// <summary>
        /// 打开 单通道输出（使得“输出”有信号）
        /// </summary>
        /// <returns></returns>
        public override bool WriteOutputOn()
        {
            int ret = -1;
            try
            {
                ushort OuputOn = 0;
                ret = LTDMC.dmc_write_outbit((UInt16)m_MotionCard.m_CardId, (UInt16)m_nIOBit, OuputOn);
                return ret == 0;
            }
            catch 
            {
                return false; 
            }
        }

        /// <summary>
        ///  关闭 单通道输出（使得“输出”无信号）
        /// </summary>
        /// <returns></returns>
        public override bool WriteOutputOff()
        {
            int ret = -1;
            try
            {
                ushort OuputOff = 1;
                ret = LTDMC.dmc_write_outbit((UInt16)m_MotionCard.m_CardId, (UInt16)m_nIOBit, OuputOff);
                return ret == 0;
            }
            catch { return false; }
        }

        /// <summary>
        /// 读取 单通道输出状态
        /// </summary>
        /// <returns></returns>
        public override int ReadOutput()
        {
            int ret = -1;
            try
            {
                ret = LTDMC.dmc_read_outbit((UInt16)m_MotionCard.m_CardId, (UInt16)m_nIOBit);
                if (ret == 1)
                {
                    ret = 0;
                }
                else if (ret == 0)
                {
                    ret = 1;
                }
                return ret;
            }
            catch { return -1; }
        }

    }

    public class DmcTrig : ITrig
    {
        private DmcCard m_MotionCard = new DmcCard();

        private ushort m_nChanel = 0;   //通道号

        private ushort m_MyAxis = 0;     //比较轴号



        public DmcTrig()
            : base()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="MotionCard"></param>
        /// <param name="chanel">4个CMP通道</param>
        public DmcTrig(DmcCard MotionCard, ushort chanel, ushort MyAxis)
        {
            m_MotionCard = MotionCard;
            m_nChanel = chanel;
            m_MyAxis = MyAxis;
        }

        // 触发通道 手动触发
        public override void ManualTriger()
        {
            int ret = -1;
            try
            {
                UInt16 CmpTrig_Disable = 0;  //触发通道CMP禁止
                UInt16 CmpTrig_OutOn = 1;
                UInt16 CmpTrig_OutOff = 0;
                ret = LTDMC.dmc_hcmp_set_mode((UInt16)m_MotionCard.m_CardId, (UInt16)m_nChanel, CmpTrig_Disable);
                //该函数只在 CMP 禁止功能的状态下起作用
                //控制指定 CMP 端口的输出
                ret = LTDMC.dmc_write_cmp_pin((UInt16)m_MotionCard.m_CardId, (UInt16)m_nChanel, CmpTrig_OutOn);
                Thread.Sleep(1);
                ret = LTDMC.dmc_write_cmp_pin((UInt16)m_MotionCard.m_CardId, (UInt16)m_nChanel, CmpTrig_OutOff);
                return;
            }
            catch
            {
                return;
            }
        }

        /// <summary>
        /// 获取触发次数 不支持该函数
        /// </summary>
        /// <param name="trgCnt"></param>
        /// <returns></returns>
        public override bool GetTrigerCnt(ref Int32 trgCnt)
        {
            int ret = -1;
            try
            {
                //未查到获取触发此时
                trgCnt = 0;
            }
            catch
            {
            }
            return ret == 0;
        }

        /// <summary>
        /// 复位触发计数 不支持该函数
        /// </summary>
        /// <param name="boardID">卡号</param>
        /// <param name="ch">触发输出通道</param>
        /// <returns></returns>
        public override bool ResetTrigerCnt()
        {
            int ret = -1;
            try
            {
                //先清除之前点
                ret = LTDMC.dmc_hcmp_clear_points((UInt16)m_MotionCard.m_CardId, (UInt16)m_nChanel);
            }
            catch
            {
                return false;
            }
            return ret == 0;
        }
    }

    public class DmcBufferMove : IBufferMove
    {
        private DmcCard m_MotionCard = new DmcCard();
        private IntPtr m_GpHand = IntPtr.Zero;
        private Int32[] m_AxisIDArr;
        private uint m_MotionAxisCount = 0;

        public DmcBufferMove()
            : base()
        {
        }

        public DmcBufferMove(DmcCard MotionCard, int nID)
        {
            m_MotionCard = MotionCard;
            m_BufID = nID;
        }

        //点表运动参数设置
        /// <summary>
        /// 点表运动参数设置
        /// </summary>
        /// <param name="BoardID">轴号</param>
        /// <param name="BufID">两组点表BufferID</param>
        /// <param name="dimension">几维插补最多六轴</param>
        /// <param name="PosArr">压入点表的点数</param>
        /// <param name="Ve">结束速度</param>
        /// <param name="Vm">最大速度</param>
        /// <param name="Acc">加速度</param>
        /// <param name="Dec">减速度</param>
        /// <returns></returns>
        public override bool MotionSetMoveBuf(Int32 dimension, ref Int32[] PosArr, Int32 Ve, Int32 Vm, Int32 Acc, Int32 Dec, bool IsOutput, Int32 doChannel, Int32 doOn)
        {
            try
            {

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 添加结束点
        /// </summary>
        public bool AddEndPath(Int32 Ve, Int32 Vm)
        {
            try
            {

                return true;
            }
            catch
            {
                return false;
            }
        }

        // 点表使能
        /// <summary>
        /// 贴合点表参数设置
        /// </summary>
        /// <param name="dimension"></param>
        /// <param name="axisArr">轴数组</param>
        /// <param name="Vs"></param>
        /// <param name="Sfactor"></param>
        /// <returns></returns>
        public override bool MotionEnbleBuffer(Int32 dimension, ref Int32[] AxisIDArr, Int32 Vs, double Sfactor)
        {

            try
            {

                return true;

            }
            catch { return false; }

        }

        //点表运动开始
        /// <summary>
        ///点表运动开始
        /// </summary>
        /// <param name="BufID">两组点表buffid</param>
        /// <returns></returns>
        public override bool MotionBufMoveStart()
        {
            try
            {

                return true;
            }
            catch
            {
                return false;
            }
        }
        //获取点表状态
        /// <summary>
        /// 获取点表状态,运动完成时status=0
        /// </summary>
        /// <param name="BoardID">卡号</param>
        /// <param name="BufID">两组点表buffid</param>
        /// <param name="status">点表运动状态</param>
        /// <param name="usgSpace">点表buff已用的空间buffer</param>
        /// <returns></returns>
        public override bool MotionBufWorkDone(ref Int32 status, ref Int32 usgSpace)
        {
            try
            {

                return true;
            }
            catch
            {
                return false;
            }
        }
        //停止点表运动
        /// <summary>
        /// 停止点表运动
        /// </summary>
        /// <param name="BoardID">卡号</param>
        /// <param name="BufID">两组点表运动Buffid</param>
        /// <returns></returns>
        public override bool MotionBufMoveStop()
        {
            try
            {

                return true;

            }
            catch
            {
                return false;
            }
        }
        public bool MotionEmgStopBuf()
        {
            try
            {

                return true;
            }
            catch
            {
                return false;
            }
        }

        //重置BufferMove
        public override bool ResetBuf()
        {
            try
            {
                return true;
            }
            catch
            {
                return false;
            }
        }


        //已知圆心和角度进行点表参设设置
        /// <summary>
        /// 已知圆心和角度进行点表参设设置
        /// </summary>
        /// <param name="BoardID"></param>
        /// <param name="BufID"></param>
        /// <param name="Angle"></param>
        /// <param name="CenterY"></param>
        /// <param name="CenterX"></param>
        /// <param name="PosArr"></param>
        /// <param name="Ve"></param>
        /// <param name="Vm"></param>
        /// <param name="Acc"></param>
        /// <param name="Dec"></param>
        /// <param name="IsOutput"></param>
        /// <param name="doChannel"></param>
        /// <param name="doOn"></param>
        /// <returns></returns>
        public override bool Arc2MotionSetMoveBuf(ref Int32[] AxisArr, double IAngle, double CenterY, double CenterX, ref Int32[] PosArr, Int32 Ve, Int32 Vm, Int32 Acc, Int32 Dec, bool IsOutput, Int32 doChannel, Int32 doOn)
        {
            return false;
        }
        //已知圆心和终止点，圆弧插补
        /// <summary>
        /// 已知圆心和终止点，圆弧插补
        /// </summary>
        /// <param name="IAngle"></param>
        /// <param name="CenterY"></param>
        /// <param name="CenterX"></param>
        /// <param name="EndX"></param>
        /// <param name="EndY"></param>
        /// <param name="Dir"></param>
        /// <param name="PosArr"></param>
        /// <param name="Ve"></param>
        /// <param name="Vm"></param>
        /// <param name="Acc"></param>
        /// <param name="Dec"></param>
        /// <param name="IsOutput"></param>
        /// <param name="doChannel"></param>
        /// <param name="doOn"></param>
        /// <returns></returns>
        /// ref Int32[] PosArr
        public override bool A2CEMotionSetMoveBuf(ref Int32[] AxisArr, double CenterY, double CenterX, ref Int32[] PosArr, Int32 Dir, Int32 Ve, Int32 Vm, Int32 Acc, Int32 Dec, bool IsOutput, Int32 doChannel, Int32 doOn)
        {
            try
            {
                return true;
            }
            catch { return false; }
        }
        //点胶点表运动功能并进行相关参数设置
        /// <summary>
        /// 点胶点表运动功能并进行相关参数设置
        /// </summary>
        /// <param name="BoardID">卡号</param>
        /// <param name="BufID">两组点表buffId</param>
        /// <param name="dimension">几维插补</param>
        /// <param name="axisArr">点的数组</param>
        /// <param name="Vs">点表运动的起始速度</param>
        /// <param name="Sfactor">S速度因子</param>
        /// <param name="BlendDist">混合距离</param>
        /// <returns></returns>
        public override int DispenseMotionSetEnbleBuffer(Int32 dimension, ref Int32[] axisArr, Int32 Vs, double Sfactor, double BlendDist)
        {
            int ret = -1;
            try
            {
                ////Enable point table
                //ret = APS168.APS_pt_disable(m_CardId, m_BufID);                           //Disable point table.
                //ret = APS168.APS_pt_enable(m_CardId, m_BufID, dimension, axisArr);        //Enable point table/// dimension 几维插补
                //ret = APS168.APS_pt_set_absolute(m_CardId, m_BufID);                      //Set absolute profile to profilr buffer 
                //ret = APS168.APS_pt_set_trans_blend_dist(m_CardId, m_BufID, BlendDist);   //10：残留距离单位是脉冲
                //ret = APS168.APS_pt_set_vs(m_CardId, m_BufID, Vs);                        //该功能用于设置点位表的启动速度（Vs）。当点表移动时，Vs仅适用于第一点。
                //ret = APS168.APS_pt_set_s(m_CardId, m_BufID, Sfactor);                    //Set S-factor profile into profile buffer.   0.5：   S值越大速度曲线越平滑，S=1则为S曲线，S=0则为T曲线
            }
            catch { }
            return ret;
        }
    }

    public class PVTMove
    {
        private DmcCard m_MotionCard = new DmcCard();
        public PVTMove(DmcCard MotionCard)
        {
            m_MotionCard = MotionCard;

        }
        public PVTMove()
        { }

        /// <summary>
        /// 向指定数据表传送数据，采用 PVT 模式
        /// </summary>
        /// <param name="pTime">数据点时间数组，单位：s（精度：ms）</param>
        /// <param name="pPos">数据点位置数组，单位：pulse</param>
        /// <param name="pVel">数据点速度数组，单位：pulse/s</param>
        /// <returns></returns>
        public bool SetParaPVT(UInt16 AxisID, double[] pTime, Int32[] pPos, double[] pVel)
        {
            try
            {
                LTDMC.dmc_PvtTable((ushort)m_MotionCard.m_CardId, AxisID, (uint)pPos.Length, pTime, pPos, pVel);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool SetParaPVTS(UInt16 AxisID, double[] pTime, Int32[] pPos, double velBegin, double velEnd)
        {
            Int32 PosPulse = 0;
            int nCount = pPos.Length + 1;
            Int32[] RelTarPos = new Int32[nCount];
            double[] RelPTime = new double[nCount];
            int ret = -1;

            try
            {
                PosPulse = LTDMC.dmc_get_position((UInt16)m_MotionCard.m_CardId, (UInt16)AxisID);
                RelTarPos[0] = 0;
                RelPTime[0] = 0;
                for (int i = 1; i <= pPos.Length; i++)
                {
                    RelTarPos[i] = pPos[i-1]-PosPulse;
                    RelPTime[i] = pTime[i-1];
                }

                ret=LTDMC.dmc_PvtsTable((ushort)m_MotionCard.m_CardId, AxisID, (uint)RelTarPos.Length, RelPTime, RelTarPos, velBegin, velEnd);
                return ret==0;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// 启动 PVT 运动
        /// </summary>
        /// <param name="AxisNum">轴数</param>
        /// <param name="AxisList">轴列表</param>
        /// <returns></returns>
        public bool PVTStartMove(UInt16 AxisNum, UInt16[] AxisList)
        {
            try
            {
                LTDMC.dmc_PvtMove((ushort)m_MotionCard.m_CardId, AxisNum, AxisList);
                return true;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// 读取pvt剩余空间
        /// </summary>
        /// <param name="AxisID">轴号</param>
        /// <returns></returns>
        public int PVTGetRemainSpace(UInt16 AxisID)
        {
            int RemainSpace = 0;
            try
            {
                RemainSpace = LTDMC.dmc_pvt_get_remain_space((ushort)m_MotionCard.m_CardId, AxisID);
                return RemainSpace;
            }
            catch
            {
                return -1;
            }

        }

    }

    public class MMove
    {
        private static DmcCard m_MotionCard = new DmcCard();
        public MMove()
            : base()
        {

        }
        public MMove(DmcCard MotionCard)
        {
            m_MotionCard = MotionCard;
        }


        //=============DMC8000门型运动设置相关函数============

        #region============ 打开/关闭门型运动缓冲区============
        /// <summary>
        /// 打开门型运动缓冲区
        /// </summary>
        /// <param name="group">组号 0 or 1</param>
        /// <param name="axis_num">轴数</param>
        /// <param name="axis_list">轴号列表</param>
        /// <returns></returns>
        public int M_OpenList(ushort group, ushort axis_num, ushort[] axis_list)
        {
            int ret = -1;
            try
            {
                ret = LTDMC.dmc_m_open_list((ushort)m_MotionCard.m_CardId, group, axis_num, axis_list);
                return ret;
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// 关闭门型运动缓冲区
        /// </summary>
        /// <param name="group">组号 0 or 1</param>
        /// <returns></returns>
        public int M_CloseList(ushort group)
        {
            int ret = -1;
            try
            {
                LTDMC.dmc_emg_stop((ushort)m_MotionCard.m_CardId);
                ret = LTDMC.dmc_m_close_list((ushort)m_MotionCard.m_CardId, group);
                return ret;
            }
            catch
            {
                return -1;
            }
        }
        #endregion

        #region============ 开始  暂停  停止 门型运动===========
        /// <summary>
        /// 开始启动缓存区运动指令
        /// </summary>
        /// <param name="group">组号0 or 1</param>
        /// <returns></returns>
        public int M_StartMoveList(ushort group)
        {
            int ret = -1;
            try
            {
                ret = LTDMC.dmc_m_start_list((ushort)m_MotionCard.m_CardId, group);
                return ret;
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// 停止缓存区运动指令
        /// </summary>
        /// <param name="group">组号 0 or 1</param>
        /// <param name="stopMode">停止模式： 0：减速stop  1：立即stop</param>
        /// <returns></returns>
        public int M_StopMoveList(ushort group, ushort stopMode)
        {

            int ret = -1;
            try
            {
                ret = LTDMC.dmc_m_stop_list((ushort)m_MotionCard.m_CardId, group, stopMode);
                return ret;
            }
            catch
            {
                return -1;
            }
        }

        /// <summary>
        /// 暂停缓存区运动指令
        /// </summary>
        /// <param name="group">组号0 or 1</param>
        /// <param name="stopMode">停止模式： 0：减速stop  1：立即stop</param>
        /// <returns></returns>
        public int M_PauseMoveList(ushort group, ushort stopMode)
        {
            int ret = -1;
            try
            {
                //  ret = LTDMC.dmc_m_pause_list((ushort)m_MotionCard.m_CardId, group);
                return ret;
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// 延时指令
        /// </summary>
        /// <param name="group">组号 0 or 1</param>
        /// <param name="delay_time">延时时间 s</param>
        /// <param name="mark">段号</param>
        /// <returns></returns>
        #endregion

        #region ===============指令延时时间=================
        public int M_DelayTime(ushort group, double delay_time, uint mark)
        {
            int ret = -1;
            try
            {
                ret = LTDMC.dmc_m_delay_time((ushort)m_MotionCard.m_CardId, group, delay_time, mark);
                return ret;
            }
            catch
            {
                return -1;
            }
        }
        #endregion

        #region ==============缓冲区IO操作==================
        /// <summary>
        /// 缓冲区立即 IO 输出
        /// </summary>
        /// <param name="group"></param>
        /// <param name="bitno">输出口号，取值范围：0~31</param>
        /// <param name="on_off">电平状态，0：低电平，1：高电平</param>
        /// <param name="mark">备用</param>
        /// <returns></returns>
        public int M_InTimerWriteOutput(ushort group, ushort bitno, ushort on_off, uint mark)
        {
            int ret = -1;
            try
            {
                ret = LTDMC.dmc_m_immediate_write_outbit((ushort)m_MotionCard.m_CardId, group, bitno, on_off, mark);
                return ret;
            }
            catch
            {
                return -1;
            }

        }
        /// <summary>
        /// 缓冲区单轴位置触发 IO 输出
        /// </summary>
        /// <param name="group"></param>
        /// <param name="bitno">输出口号，取值范围：0~31</param>
        /// <param name="on_off">电平状态，0：低电平，1：高电平</param>
        /// <param name="ahead_axis">触发轴号</param>
        /// <param name="ahead_value">触发位置</param>
        /// <param name="ahead_PosType">触发位置类型，0 指令位置，1 反馈位置</param>
        /// <param name="ahead_Mode">置触发方式，0 大于等于触发，1 小于等于触发，2 等于</param>
        /// <param name="mark">段号</param>
        /// <returns></returns>
        public int M_PosTrigWritOutput(ushort group, ushort bitno, ushort on_off, ushort ahead_axis, double ahead_value, ushort ahead_PosType, ushort ahead_Mode, uint mark)
        {
            int ret = -1;
            try
            {
                ret = LTDMC.dmc_m_posTrig_outbit((ushort)m_MotionCard.m_CardId, group, bitno, on_off, ahead_axis, ahead_value, ahead_PosType, ahead_Mode, mark);
                return ret;
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// 缓冲区等待输入指令
        /// </summary>
        /// <param name="group"></param>
        /// <param name="bitno"></param>
        /// <param name="on_off"></param>
        /// <param name="time_out"></param>
        /// <param name="mark"></param>
        /// <returns></returns>
        public int M_WaitInput(ushort group, ushort bitno, ushort on_off, double time_out, uint mark)
        {
            int ret = -1;
            try
            {
                ret = LTDMC.dmc_m_wait_input((ushort)m_MotionCard.m_CardId, group, bitno, on_off, time_out, mark);
                return ret;
            }
            catch
            {
                return -1;
            }




        }

        #endregion

        #region==============速度函数设置==================
        /// <summary>
        /// 设置门型运动单轴速度
        /// </summary>
        /// <param name="group">组号 0 or 1</param>
        /// <param name="axis">目标轴号</param>
        /// <param name="start_vel">开始速度</param>
        /// <param name="max_vel">最大速度</param>
        /// <param name="tacc">加速时间s</param>
        /// <param name="tdec">减速时间s</param>
        /// <param name="stop_vel">结束速度</param>
        /// <returns></returns>
        public int M_OneAxisVelPara(ushort group, ushort axis, double start_vel, double max_vel, double tacc, double tdec, double stop_vel)
        {
            int ret = -1;
            try
            {
                ret = LTDMC.dmc_m_set_profile_unit((ushort)m_MotionCard.m_CardId, group, axis, start_vel, max_vel, tacc, tdec, stop_vel);
                return ret;
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// 设置多轴速度参数(最多设置两轴，大于两轴设置调用多次设置)
        /// </summary>
        /// <param name="group">组号 0 or 1</param>
        /// <param name="axis_num">轴数</param>
        /// <param name="axis_list">轴数组</param>
        /// <param name="start_vel">启动速度数组</param>
        /// <param name="max_vel">结束运动速度数组</param>
        /// <param name="tacc">加速时间</param>
        /// <param name="tdec">减速时间</param>
        /// <param name="stop_vel">停止速度</param>
        /// <returns></returns>
        public int M_TwoAxisVelPara(ushort group, ushort axis_num, ushort[] axis_list, double[] start_vel, double[] max_vel, double[] tacc, double[] tdec, double[] stop_vel)
        {

            int ret = -1;
            try
            {
                ret = LTDMC.dmc_m_set_muti_profile_unit((ushort)m_MotionCard.m_CardId, group, axis_num, axis_list, start_vel, max_vel, tacc, tdec, stop_vel);
                return ret;
            }
            catch
            {
                return -1;
            }
        }
        #endregion
        /// <summary>
        /// 通用单轴运动
        /// </summary>
        /// <param name="group"></param>
        /// <param name="axis"></param>
        /// <param name="Target_pos"></param>
        /// <param name="process_mode"></param>
        /// <param name="mark"></param>
        /// <returns></returns>
        public int M_AddAxisMovePara(ushort group, ushort axis, double Target_pos, ushort process_mode, uint mark)
        {
            int ret = -1;
            try
            {
                ret = LTDMC.dmc_m_add_sigaxis_moveseg_data((ushort)m_MotionCard.m_CardId, group, axis, Target_pos, process_mode, mark);
                return ret;
            }
            catch
            {
                return -1;
            }

        }
        /// <summary>
        /// 通用多轴运动
        /// </summary>
        /// <returns></returns>
        public int M_AddTwoAxisMovePara(ushort group, ushort axisnum, ushort[] axis_list, double[] Target_pos, ushort process_mode, uint mark)
        {
            int ret = -1;
            try
            {
                ret = LTDMC.dmc_m_add_mutiaxis_moveseg_data((ushort)m_MotionCard.m_CardId, group, axisnum, axis_list, Target_pos, process_mode, mark);
                return ret;
            }
            catch
            {
                return -1;
            }
        }

        public int M_AddTwoAxisTrigPara(ushort group, ushort axis, double Target_pos, ushort process_mode, ushort trigaxisNum, ushort[] trigAxisList, double[] trigPos, ushort[] trigPosType, ushort[] trigMode, uint mark)
        {
            int ret = -1;
            try
            {
                ret = LTDMC.dmc_m_add_mutiposTrig_movseg_data((ushort)m_MotionCard.m_CardId, group, axis, Target_pos, process_mode, trigaxisNum, trigAxisList, trigPos, trigPosType, trigMode, mark);
                return ret;
            }
            catch
            {
                return -1;
            }
        }
        #region==============门型运动------上升段运动参数--------
        //说明：上升段总共有二种运动方式设置：1、直接到目标位置  2、在1的基础上加入二段目标位置
        /// <summary>
        /// 上升段运动参数设置(一次运动)
        /// </summary>
        /// <param name="group">组号 0 or 1</param>
        /// <param name="axis">目标轴号</param>
        /// <param name="Target_pos">目标位置</param>
        /// <param name="mark">段号</param>
        /// <returns></returns>
        public int M_AddUpOneMovePara(ushort group, ushort axis, double Target_pos, uint mark)
        {
            int ret = -1;
            try
            {
                ret = LTDMC.dmc_m_add_upseg_data((ushort)m_MotionCard.m_CardId, group, axis, Target_pos, mark);
                return ret;
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// 两段速度规划，可实现轴软启动。
        /// </summary>
        /// <param name="group">组号</param>
        /// <param name="axis">轴号</param>
        /// <param name="Target_pos">第一段目标位置</param>
        /// <param name="second_pos">第二段目标位置</param>
        /// <param name="second_vel">第二段速度</param>
        /// <param name="second_endvel">第二段技术速度</param>
        /// <param name="mark"></param>
        /// <returns></returns>
        public int M_AddUpTwoMovePara(ushort group, ushort axis, double Target_pos, double second_pos, double second_vel, double second_endvel, uint mark)
        {
            int ret = -1;
            try
            {
                ret = LTDMC.dmc_m_add_up_twoseg_data((ushort)m_MotionCard.m_CardId, group, axis, Target_pos, second_pos, second_vel, second_endvel, mark);
                return ret;
            }
            catch
            {
                return -1;
            }
        }

        #endregion

        #region==============门型运动-------移动段运动参数-------

        //说明：水平段总共有二种运动方式设置：1、位置检测(单轴位置触发)+IO检测  2、位置检测(多轴(Max:3)位置触发)
        //说明：三种运动方式每种根据速度分为两种运动：1、一段位置(多轴直接移动到目标位置) 2、二段目标位置（CCD校准后的位置）
        /// <summary>
        /// 单轴移动位置触发
        /// 多轴(最多两轴，大于两轴调用两次)开始移动到=====一段=======目标位置
        /// </summary>
        /// <param name="group">组号 0 or 1</param>
        /// <param name="axisNum">轴数</param>
        /// <param name="axisList">轴号列表</param>
        /// <param name="Target_pos">多轴目标位置数组</param>
        /// <param name="process_mode">处理方式 0：非阻塞  1：阻塞</param>
        /// <param name="trigAxis">单轴目标位置</param>
        /// <param name="trigPos">单轴触发位置</param>
        /// <param name="trigPosType">检测的轴位置类型：0 指令位置，1 反馈位置 </param>
        /// <param name="trigMode">检测的轴位置方式：0 大于等于触发，1 小于等于触发，2 等于</param>
        /// <param name="mark">段号</param>
        /// <returns></returns>
        public int M_AddLateralOneMovePraa(ushort group, ushort axisNum, ushort[] axisList, double[] Target_pos, ushort process_mode, ushort trigAxis, double trigPos, ushort trigPosType, ushort trigMode, uint mark)
        {
            int ret = -1;
            try
            {
                ret = LTDMC.dmc_m_add_posTrig_movseg_data((ushort)m_MotionCard.m_CardId, group, axisNum, axisList, Target_pos, process_mode, trigAxis, trigPos, trigPosType, trigMode, mark);
                return ret;
            }
            catch
            {
                return -1;
            }
        }

        /// <summary>
        /// 单轴移动位置触发
        /// 多轴(最多两轴，大于两轴调用两次)开始移动=====两段=====目标位置
        /// 没有相机触发拍照校准贴合位置
        /// </summary>
        /// <param name="group">组号 0 or 1</param>
        /// <param name="axisNum"></param>
        /// <param name="axisList"></param>
        /// <param name="Target_pos"></param>
        /// <param name="second_pos"></param>
        /// <param name="second_vel"></param>
        /// <param name="second_endvel"></param>
        /// <param name="process_mode"></param>
        /// <param name="trigAxis"></param>
        /// <param name="trigPos"></param>
        /// <param name="trigPosType"></param>
        /// <param name="trigMode"></param>
        /// <param name="mark"></param>
        /// <returns></returns>
        public int M_AddLateralTwoMovePraa(ushort group, ushort axisNum, ushort[] axisList, double[] Target_pos, double[] second_pos, double[] second_vel, double[] second_endvel, ushort process_mode, ushort trigAxis, double trigPos, ushort trigPosType, ushort trigMode, uint mark)
        {
            int ret = -1;
            try
            {
                ret = LTDMC.dmc_m_add_posTrig_mov_twoseg_data((ushort)m_MotionCard.m_CardId, group, axisNum, axisList, Target_pos, second_pos, second_vel, second_endvel, process_mode, trigAxis, trigPos, trigPosType, trigMode, mark);
                return ret;
            }
            catch
            {
                return -1;
            }
        }

        #endregion

        #region==============门型运动------下降段运动参数--------

        //说明：下降段总共有三种运动方式设置：1、位置检测(多轴(Max:3)位置触发)+IO检测  2、位置检测(自动规划)3、位置检测(多轴(Max:3)位置触发)
        //说明：三种运动方式每种根据速度分为两种运动：1、一段速度(直接下降到目标位置) 2、二段速度（软着陆）
        /// <summary>
        /// 1、添加下降段运动数据
        /// 2、位置检测方式
        /// 3、单段速度规划指令
        /// 5、按指令位置=====自动=======规划 Z下降时机，保证 Z 到达安全位置，检测的轴已运动到位
        /// </summary>
        /// <param name="group"></param>
        /// <param name="axis"></param>
        /// <param name="safePos">单轴安全位置</param>
        /// <param name="Target_pos">单轴目标位置</param>
        /// <param name="trigAxisNum">检测轴数(最大为3)</param>
        /// <param name="trigAxisList">检测轴号列表</param>
        /// <param name="mark">段号</param>
        /// <returns></returns>
        public int M_AddDownOneMovePara(ushort group, ushort axis, double safePos, double Target_pos, ushort trigAxisNum, ushort[] trigAxisList, uint mark)
        {
            int ret = -1;
            try
            {
                ret = LTDMC.dmc_m_add_posTrig_down_seg_cmd_data((ushort)m_MotionCard.m_CardId, group, axis, safePos, Target_pos, trigAxisNum, trigAxisList, mark);
                return ret;
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// 1、添加下降段运动数据，
        /// 2、位置检测方式，
        /// 3、二段速度规划指令。
        /// 4、按指令位置=====自动=======规划 Z 下降时机，保证 Z 到达安全位置，检测的轴已运动到位
        /// </summary>
        /// <param name="group"></param>
        /// <param name="axis"></param>
        /// <param name="safePos"></param>
        /// <param name="Target_pos"></param>
        /// <param name="second_pos">二段目标位置</param>
        /// <param name="second_vel">二段速度</param>
        /// <param name="second_endvel">二段结束速度</param>
        /// <param name="trigAxisNum"></param>
        /// <param name="trigAxisList"></param>
        /// <param name="mark"></param>
        /// <returns></returns>
        public int M_AddDownTwoMovePara(ushort group, ushort axis, double safePos, double Target_pos, double second_pos, double second_vel, double second_endvel, ushort trigAxisNum, ushort[] trigAxisList, uint mark)
        {
            int ret = -1;
            try
            {
                ret = LTDMC.dmc_m_add_posTrig_down_twoseg_cmd_data((ushort)m_MotionCard.m_CardId, group, axis, safePos, Target_pos, second_pos, second_vel, second_endvel, trigAxisNum, trigAxisList, mark);
                return ret;
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        ///1、添加下降段运动数据，
        ///2、位置检测方式，
        ///3、单段速度规划指令,
        ///4、按设置的====检测轴位置======规划Z 下降时机，保证 Z 到达安全位置时，检测的轴都已运动到设置的位置。
        /// </summary>
        /// <param name="group"></param>
        /// <param name="axis"></param>
        /// <param name="safePos"></param>
        /// <param name="Target_pos"></param>
        /// <param name="trigAxisNum">最多三个轴</param>
        /// <param name="trigAxisList"></param>
        /// <param name="trigPos"></param>
        /// <param name="trigPosType"></param>
        /// <param name="trigMode"></param>
        /// <param name="mark"></param>
        /// <returns></returns>
        public int M_AddDownOneMoveDoPara(ushort group, ushort axis, double safePos, double Target_pos, ushort trigAxisNum, ushort[] trigAxisList, double[] trigPos, ushort[] trigPosType, ushort[] trigMode, uint mark)
        {
            int ret = -1;
            try
            {
                ret = LTDMC.dmc_m_add_posTrig_down_seg_data((ushort)m_MotionCard.m_CardId, group, axis, safePos, Target_pos, trigAxisNum, trigAxisList, trigPos, trigPosType, trigMode, mark);
                return ret;
            }
            catch
            {
                return -1;
            }
        }

        /// <summary>
        ///1、添加下降段运动数据，
        ///2、位置检测方式，
        ///3、二段速度规划指令,
        ///4、按设置的====检测轴位置======规划Z 下降时机，保证 Z 到达安全位置时，检测的轴都已运动到设置的位置。
        /// </summary>
        /// <param name="group"></param>
        /// <param name="axis"></param>
        /// <param name="safePos"></param>
        /// <param name="Target_pos"></param>
        /// <param name="second_pos">二段位置</param>
        /// <param name="second_vel">二段运动速度</param>
        /// <param name="second_endvel">二段结束速度</param>
        /// <param name="trigAxisNum"></param>
        /// <param name="trigAxisList"></param>
        /// <param name="trigPos"></param>
        /// <param name="trigPosType"></param>
        /// <param name="trigMode"></param>
        /// <param name="mark"></param>
        /// <returns></returns>
        public int M_AddDonwTwoMoveDoPara(ushort group, ushort axis, double safePos, double Target_pos, double second_pos, double second_vel, double second_endvel, ushort trigAxisNum, ushort[] trigAxisList, double[] trigPos, ushort[] trigPosType, ushort[] trigMode, uint mark)
        {
            int ret = -1;
            try
            {
                ret = LTDMC.dmc_m_add_posTrig_down_twoseg_data((ushort)m_MotionCard.m_CardId, group, axis, safePos, Target_pos, second_pos, second_vel, second_endvel, trigAxisNum, trigAxisList, trigPos, trigPosType, trigMode, mark);
                return ret;
            }
            catch
            {
                return -1;
            }
        }
        #endregion

        #region ==============门型运动-------运动状态获取---------
        enum MmoveState     //当前指令状态
        {
            Free = 0,
            Start_Command = 1,
            Pmove_Command = 2,
            IO_Command = 3,
            DelayTime_Command = 4,
            Wait_Command = 10,
            Errio = 100
        }
        enum StopReason     //停止原因
        {
            NomalStop = 0,
            Out_CommandStop = 1,
            Out_EmgStop = 2,
            Abnormal_TrigStop = 3
        }
        enum CurCommandWaitTrigPro //当前指令等待触发的过程
        {
            NoTriger_Waite = 0,
            IOTriger_Waite = 1,
            PosTriger_Waite = 2,
            TimeerTriger_Waite = 3
        }
        enum GroupState
        {
            Group_Disable = 0,
            Group_Enable = 1

        }

        /// <summary>
        /// 门型运动读取运动状态
        /// </summary>
        /// <param name="group"></param>
        /// <param name="state">当前指令的运行状态</param>
        /// <param name="enable">Group 打开</param>
        /// <param name="stop_reason">停止原因</param>
        /// <param name="trig_phase">当前指令等待触发的过程</param>
        /// <param name="mark">当前执行段的段号</param>
        /// <returns></returns>
        public int M_GetRunState(ushort group, ref ushort state, ref ushort enable, ref uint stop_reason, ref ushort trig_phase, ref uint mark)
        {
            int ret = -1;
            try
            {
                ret = LTDMC.dmc_m_get_run_state((ushort)m_MotionCard.m_CardId, group, ref state, ref enable, ref stop_reason, ref trig_phase, ref mark);
                return ret;
            }
            catch
            {
                return -1;
            }
        }

        #endregion

    }

}

