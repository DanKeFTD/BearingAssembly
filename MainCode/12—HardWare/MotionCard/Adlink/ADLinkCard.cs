using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using APS_Define_W32;
using APS168_W32;


namespace MotionCardDll.Adlink
{
    public enum CardName
    {
        PCI_8392 = 00,
        PCI_825x = 01,
        PCI_8154 = 02,
        PCI_785X = 03,
        PCI_8158 = 04,
        PCI_7856 = 05,
        ISA_DPAC1000 = 06,
        ISA_DPAC3000 = 07,
        PCI_8144 = 08,
        PCI_8258 = 09,         //8258
        PCI_8102 = 10,
        PCI_V8258 = 11,
        PCI_V8254 = 12,
        PCI_8158A = 13,
        PCI_20408C = 14,      //204.208
        PCI_8353 = 15,
        PCI_8392F = 16,
        PCI_C154 = 17,
        PCI_C154_PLUS = 18,
        PCI_8353_RTX = 19,
        PCIe_8338 = 20,
        PCIe_8154 = 21,
        PCIE_8158 = 22,
        ENET_EMX100 = 23,
        PCIe_8334 = 24,
        PCIe_8332 = 25,
        PCIe_8331 = 26,
        PCIE_7856 = 27
    }

    //AMP200 系列板卡
    public class ADLinkCard
    {
        public Int32 m_Mode = 0;
        public Int32 m_BoardId = -1;
        public Int32 m_Card_name = -1;
        public Int32 m_StartAxisID = -1;
        public Int32 m_TotalAxisNum = -1;

        //
        //public Axis[] m_Axis;                   //1张卡可能4轴，可能8轴
        //public Input[] m_Input;               //1张卡16个输入
        //public Output[] m_Output;              //1张卡16个输出
        //public Trig[] m_Trig;                     //1张卡最多4个触发
        //public BufferMove[] m_BufferMove;   //1张卡最多2个点表运动
        //

        public ADLinkCard(Int32 Mode, Int32 BoardId, Int32 Card_Name, Int32 StartAxisID, Int32 TotalAxisNum)
        {
            m_Mode = Mode;
            m_BoardId = BoardId;
            m_Card_name = Card_Name;
            m_StartAxisID = StartAxisID;
            m_TotalAxisNum = TotalAxisNum;
        }

        /// <summary>
        /// 初始化运动控制卡PCI_20408C,PCI_8258
        /// </summary>
        /// <param name="Mode">连接模式：0自动，1自动</param>
        /// <param name="BoardId">板卡ID：0,1,2,3,4,。。。。。</param>
        /// <param name="Card_Name">板卡名称：204,208,8254,8258</param>
        /// <param name="StartAxisID">起始轴号</param>
        /// <param name="TotalAxisNum">全部轴数量</param>
        /// <param name="strPath">文件路径</param>
        /// <returns></returns>
        public bool MotionCardInitial(string strPath)
        {
            Int32 l_boardID_InBits = 0;
            Int32 l_card_name = 0;
            Int32 l_StartAxisID = 0;
            Int32 l_TotalAxisNum = 0;
            try
            {
                //板卡初始化
                Int32 ret = APS168.APS_initial(ref l_boardID_InBits, m_Mode);
                if (ret != 0)
                {
                    return false;
                }
                //判断m_BoardId
                ret = (l_boardID_InBits >> m_BoardId) & 1;
                if (ret == 0)
                {
                    return false;
                }

                //判断 卡名称 PCI_20408C,PCI_8258
                ret = APS168.APS_get_card_name(m_BoardId, ref l_card_name);
                if (m_Card_name != l_card_name)
                {
                    return false;
                }
                //判断 起始轴号
                ret = APS168.APS_get_first_axisId(m_BoardId, ref l_StartAxisID, ref  l_TotalAxisNum);
                if (m_StartAxisID != l_StartAxisID || m_TotalAxisNum != l_TotalAxisNum)
                {
                    return false;
                }
                //读取配置文件
                ret = APS168.APS_load_param_from_file(strPath);
                if (ret != 0)
                {
                    return false;
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        public static int MotionClose()
        {
            int ret = -1;
            try
            {
                ret = APS168.APS_close();
            }
            catch
            {

            }
            return ret;
        }

        /// <summary>
        /// 获取全部输入信号
        /// </summary>
        /// <param name="BoardId"></param>
        /// <param name="Di"></param>
        /// <returns></returns>
        public int MotionGetDi(ref Int32 Di)
        {
            int ret = -1;
            try
            {
                ret = APS168.APS_read_d_input(m_BoardId, 0, ref Di);//input输入获取
            }
            catch { }
            return ret;
        }
        /// <summary>
        /// 获取全部输出信号
        /// </summary>
        /// <param name="BoardId">卡号</param>
        /// <param name="Do">IO状态</param>
        /// <returns></returns>
        public int MotionGetDo(ref Int32 Do)
        {
            int ret = -1;
            try
            {
                ret = APS168.APS_read_d_output(m_BoardId, 0, ref Do);//获取卡的输出
            }
            catch { }
            return ret;
        }

        /// <summary>
        /// 写入全部输出信号
        /// </summary>
        /// <param name="nValue"></param>
        /// <returns></returns>
        public int MotionWriteDo(int nValue)
        {
            int ret = -1;
            try
            {
                ret = APS168.APS_write_d_output(m_BoardId, 0, nValue);  //write one bit  check ok
            }
            catch { }
            return ret;
        }

        //使能4个触发通道
        public int EnableTrigger()
        {
            int ret = -1;
            try
            {
                ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TRG_EN, 15);    //15=1111开启   触发TRG0~3   输出开关： 开
            }
            catch
            {
            }
            return ret;
        }

        /// <summary>
        /// 设置线性比较的参数
        /// </summary>
        /// <param name="LCmpCh">线性比较通道0：LCMP0，1：LCMP1</param>
        /// <param name="StartPoint"></param>
        /// <param name="RepeatTimes"></param>
        /// <param name="Interval"></param>
        /// <returns></returns>
        public int SetTrigerLine(Int32 LCmpCh, Int32 StartPoint, Int32 RepeatTimes, Int32 Interval)
        {
            int ret = -1;
            try
            {
                ret = APS168.APS_set_trigger_linear(m_BoardId, LCmpCh, StartPoint, RepeatTimes, Interval);    //配置指定的比较参数
            }
            catch
            {
            }
            return ret;
        }

        /// <summary>
        /// 设置表格比较的位置，数量参数
        /// </summary>
        /// <param name="TCmpCh">表格比较通道0：TCMP0，1：TCMP1</param>
        /// <param name="PosArray"></param>
        /// <param name="Size"></param>
        /// <returns></returns>
        public int SetTrigerTable(Int32 TCmpCh, Int32[] PosArray, Int32 Size)
        {
            int ret = -1;
            try
            {
                ret = APS168.APS_set_trigger_table(m_BoardId, TCmpCh, PosArray, Size);    //配置指定的比较表
            }
            catch
            { }
            return ret;
        }

        /// <summary>
        /// 初始化运动控制卡EMX100
        /// </summary>
        /// <returns></returns>
        public bool EMXInitial()
        {
            Int32 emx_online = 0;
            Int32 option = 0;
            try
            {
                Int32 ret = APS168.APS_register_emx(emx_online, option);
            }
            catch (Exception e)
            { }
            return true;
        }

        public class Axis
        {
            public Int32 m_BoardId = 0;
            public Int32 m_AxisID = -1;
            public string m_strName = "";
            public double m_Scale = 10;               //轴比例系数：？？Pulse/mm
            public string m_strSpeedMode = "低速";

            //需要保存的数据
            public double m_AccTime = 0.01;               //加速度时间  
            public double m_DecTime = 0.01;		         //减速度时间
            public double m_AutoRunSpeed = 1.0;
            public double m_AutoRunSpeedHigh = 1.0;	         //自动运行速度 mm/s
            public double m_AutoRunSpeedMid = 1.0;	         //自动运行速度 mm/s
            public double m_AutoRunSpeedSlow = 1.0;	         //自动运行速度 mm/s
            public double m_ManualRunSpeed = 1.0;	       //手动运行速度 mm/s
            public double m_JogSpeed = 1.0;	               //点动速度 mm/s
            public double m_WaitPosMm = 0.0;

            public double m_NegSoftLimit;		         //软负极限
            public double m_PosSoftLimit;	       	     //软正极限
            //。。。。

            public double m_VS = 0.0;                 //启动速度mm/s
            public double m_VE = 0.0;                 //停止速度mm/s

            public double m_MaxSpeed = 2000;          //最大速度 mm/s 
            public double m_MaxJogSpeed = 500;		  //Jog最大速度mm/s

            public double m_NowPosMm = 0.0;          //轴 当前位置
            public double m_TarPosMm = 0.0;          //轴 目标位置
            public double m_AllowDeviation = 0.005;  //允许偏差
            public bool m_bInTarPos = false;       //标志位：在目标位置
            public bool m_bInWaitPos = false;      //标志位：在等待位置
            

            public int m_AlmNo = -1;                   //报警代码
            public int m_EncoderMode = 0;		        //解码模式


            //Motion Status（凌华卡的运动状态）
            public bool CSP = false;               //0指令停止 command stopped
            public bool VM = false;                //1处于最大速度  In maximum velocity
            public bool ACC = false;               //2加速中  In acceleration
            public bool DEC = false;               //3减速中  In deceleration
            public bool DIR = false;               //4方向    Move direction.  1:Positive direction, 0:Negative direction
            public bool MDN = false;               //5运动停止 Motion done,  0: In motion, 1: Motion done ( It could be abnormal stop)
            public bool HMV = false;               //6回零中   In homing

            public bool PTB = false;               //11点表运动中
            public bool JOG = false;               //15 点动中  in jogging
            public bool ASTP = false;              //16 停止信号  0:Stop normally, 1: abnormal stop, When axis in motion, this bit will be clear.

            ////Motion IO Status （IO状态）
            public bool ALM = false;     //0报警
            public bool PEL = false;     //1硬件正限位异常  0：未碰到 1：碰到极限
            public bool NEL = false;     //2硬件软限位异常
            public bool ORG = false;     //3硬件原点      
            public bool EMG = false;     //4急停信号
            public bool EZ = false;      //5 Z向信号
            public bool INP = false;     //6到位信号
            public bool SVON = false;    //7使能   0:Disable 1:Enable
            public bool SPEL = false;    //11软正限位
            public bool SMEL = false;    //12软负限位

            //外部逻辑流程中使用
            public bool m_bStopStatus = false;   //CSP 与 MDN 的综合


            //定义常量
            public const int SOn = 1;
            public const int SOff = 0;

            public Axis()
            { }

            public Axis(int nAxisID)
            {
                m_AxisID = nAxisID;
                m_MaxSpeed = 2000;
                m_MaxJogSpeed = 200;
                m_VS = 0.0;
                m_VE = 0.0;
            }

            public Axis(int nCardId, int nAxisID, string strName, double dScale, double dAllowDeviation)
            {
                m_BoardId = nCardId;
                m_AxisID = nAxisID;
                m_strName = strName;
                m_Scale = dScale;
                m_AllowDeviation = dAllowDeviation;

                m_MaxSpeed = 2000;
                m_MaxJogSpeed = 200;
                m_VS = 0.0;
                m_VE = 0.0;
            }


            /// <summary>
            /// 设置参数到板卡
            /// </summary>
            /// <param name="AccTime"></param>
            /// <param name="DecTime"></param>
            /// <param name="RunSpeed"></param>
            /// <param name="JogSpeed"></param>
            /// <param name="JogDirection"></param>
            public void SetParaToCard()
            {
                double Acc = 0, Dec = 0, Vs = 0, MaxSpeed = 0, VE = 0, MaxJog = 0;
                Acc = 1000 * m_Scale / m_AccTime;        //1000代表1000mm/s
                Dec = 1000 * m_Scale / m_AccTime;
                Vs = 0.0;
                MaxSpeed = m_MaxSpeed * m_Scale;
                VE = 0.0;
                MaxJog = 0;

                APS168.APS_set_axis_param_f(m_AxisID, (Int32)APS_Define.PRA_ACC, Acc);
                APS168.APS_set_axis_param_f(m_AxisID, (Int32)APS_Define.PRA_DEC, Dec);
                APS168.APS_set_axis_param_f(m_AxisID, (Int32)APS_Define.PRA_VS, Vs);
                APS168.APS_set_axis_param_f(m_AxisID, (Int32)APS_Define.PRA_VM, MaxSpeed);
                APS168.APS_set_axis_param_f(m_AxisID, (Int32)APS_Define.PRA_VE, VE);

                APS168.APS_set_axis_param_f(m_AxisID, (Int32)APS_Define.PRA_JG_VM, MaxJog);
            }
            public void GetParaFromCard()
            {
                double Acc = 0, Dec = 0, Vs = 0, MaxSpeed = 0, VE = 0, MaxJog = 0;
                APS168.APS_get_axis_param_f(m_AxisID, (Int32)APS_Define.PRA_ACC, ref Acc);
                APS168.APS_get_axis_param_f(m_AxisID, (Int32)APS_Define.PRA_DEC, ref Dec);
                APS168.APS_get_axis_param_f(m_AxisID, (Int32)APS_Define.PRA_VS, ref Vs);
                APS168.APS_get_axis_param_f(m_AxisID, (Int32)APS_Define.PRA_VM, ref MaxSpeed);
                APS168.APS_get_axis_param_f(m_AxisID, (Int32)APS_Define.PRA_VE, ref VE);

                APS168.APS_get_axis_param_f(m_AxisID, (Int32)APS_Define.PRA_JG_VM, ref MaxJog);

                m_AccTime = Acc / (1000 * m_Scale);
                m_DecTime = Dec / (1000 * m_Scale);
                m_VS = Vs;
                m_MaxSpeed = MaxSpeed / m_Scale;
                m_VE = VE;

                m_MaxJogSpeed = MaxJog / m_Scale;
            }

            //移动到目标位置（自动运行中使用）
            public void MoveToTarPos()
            {
                if (m_strSpeedMode == "高速")
                {
                    APS168.APS_absolute_move(m_AxisID, (Int32)(m_TarPosMm * m_Scale), (Int32)(m_AutoRunSpeedHigh * m_Scale));
                }
                else if (m_strSpeedMode == "中速")
                {
                    APS168.APS_absolute_move(m_AxisID, (Int32)(m_TarPosMm * m_Scale), (Int32)(m_AutoRunSpeedMid * m_Scale));
                }
                else if (m_strSpeedMode == "低速")
                {
                    APS168.APS_absolute_move(m_AxisID, (Int32)(m_TarPosMm * m_Scale), (Int32)(m_AutoRunSpeedSlow * m_Scale));
                }
            }

            //绝对运动：基于自动速度
            public void MoveAbsPosBaseAuto(double TargetPosMm)
            {
                m_TarPosMm = TargetPosMm;
                if (m_strSpeedMode == "高速")
                {
                    m_AutoRunSpeed = m_AutoRunSpeedHigh;          
                }
                else if (m_strSpeedMode == "中速")
                {
                    m_AutoRunSpeed = m_AutoRunSpeedMid;   
                }
                else if (m_strSpeedMode == "低速")
                {
                    m_AutoRunSpeed = m_AutoRunSpeedSlow; 
                }
                APS168.APS_absolute_move(m_AxisID, (Int32)(m_TarPosMm * m_Scale), (Int32)(m_AutoRunSpeed * m_Scale));
            }

            //相对运动：基于自动速度
            public void MoveRelPosBaseAuto(double Distance)
            {
                if (m_strSpeedMode == "高速")
                {
                    m_AutoRunSpeed = m_AutoRunSpeedHigh;
                }
                else if (m_strSpeedMode == "中速")
                {
                    m_AutoRunSpeed = m_AutoRunSpeedMid;
                }
                else if (m_strSpeedMode == "低速")
                {
                    m_AutoRunSpeed = m_AutoRunSpeedSlow;
                }
                APS168.APS_absolute_move(m_AxisID, (Int32)(m_TarPosMm * m_Scale), (Int32)(m_AutoRunSpeed * m_Scale));
            }

            //绝对运动：基于手动速度
            public void MoveAbsPosBaseManual(double TargetPosMm)
            {
                m_TarPosMm = TargetPosMm;
                APS168.APS_absolute_move(m_AxisID, (Int32)(TargetPosMm * m_Scale), (Int32)(m_ManualRunSpeed * m_Scale));
            }

            //相对运动：基于手动速度
            public void MoveRelPosBaseManual(double Distance)
            {
                APS168.APS_relative_move(m_AxisID, (Int32)(Distance * m_Scale), (Int32)(m_ManualRunSpeed * m_Scale));
            }

            // 设置轴当前位置
            public int SetPosition(double PosMm)
            {
                int ret = -1;
                double PosPulse = 0;
                try
                {
                    PosPulse = PosMm * m_Scale;
                    ret = APS168.APS_set_position(m_AxisID, (Int32)PosPulse); //设置轴当前位置
                }
                catch
                { }
                return ret;
            }

            // 获取轴当前位置
            public double GetCurrentPos()
            {
                int ret = -1;
                int PosPulse = 0;
                try
                {
                    ret = APS168.APS_get_position(m_AxisID, ref PosPulse); //获取轴当前位置
                    m_NowPosMm = PosPulse / m_Scale;

                    if (Math.Abs(m_NowPosMm - m_TarPosMm) <= m_AllowDeviation && m_bStopStatus)
                    {
                        m_bInTarPos = true;
                    }
                    else
                    {
                        m_bInTarPos = false;
                    }

                    if (Math.Abs(m_NowPosMm - m_WaitPosMm) <= m_AllowDeviation && m_bStopStatus)
                    {
                        m_bInWaitPos = true;
                    }
                    else
                    {
                        m_bInWaitPos = false;
                    }
                }
                catch
                {
                    m_bInTarPos = false;
                    m_bInWaitPos = false;
                }
                return m_NowPosMm;
            }
            public double GetTargetPos()
            {
                return m_TarPosMm;
            }


            /// <summary>
            /// 停止
            /// </summary>
            /// <returns></returns>
            public int StopMove()
            {
                int ret = -1;
                try
                {
                    ret = APS168.APS_stop_move(m_AxisID);
                }
                catch { }
                return ret;
            }
            /// <summary>
            /// 急停
            /// </summary>
            /// <returns></returns>
            public int EMGStop()
            {
                int ret = -1;
                try
                {
                    ret = APS168.APS_emg_stop(m_AxisID);
                }
                catch { }
                return ret;
            }
            /// <summary>
            /// 伺服 使能
            /// </summary>
            /// <returns></returns>
            public int ServoOn()
            {
                int ret = -1;
                try
                {
                    ret = APS168.APS_set_servo_on(m_AxisID, SOn);   //激磁电机
                }
                catch { }
                return ret;
            }
            /// <summary>
            /// 伺服 掉使能
            /// </summary>
            /// <returns></returns>
            public int ServoOff()
            {
                int ret = -1;
                try
                {
                    ret = APS168.APS_set_servo_on(m_AxisID, SOff); //电机 掉使能
                }
                catch { }
                return ret;
            }
            /// <summary>
            /// 回零
            /// </summary>
            /// <returns></returns>
            public int HomeMove()
            {
                int ret = -1;
                try
                {
                    ret = APS168.APS_home_move(m_AxisID);
                    m_TarPosMm = 0;
                }
                catch
                { 
                }
                return ret;
            }
            /// <summary>
            /// 获取轴的IO状态
            /// </summary>
            /// <returns></returns>
            public int GetIOStatus()
            {
                int ret = -1;
                try
                {
                    int IOstatus = APS168.APS_motion_io_status(m_AxisID) >= 0 ? APS168.APS_motion_io_status(m_AxisID) : 0; //获取轴的IO状态信号
                    ALM = ((IOstatus >> 0) & 1) == 1 ? true : false;    // 1:true(ON,有输入信号)  0：无输入信号
                    PEL = ((IOstatus >> 1) & 1) == 1 ? true : false;
                    NEL = ((IOstatus >> 2) & 1) == 1 ? true : false;
                    ORG = ((IOstatus >> 3) & 1) == 1 ? true : false;
                    EMG = ((IOstatus >> 4) & 1) == 1 ? true : false;
                    EZ = ((IOstatus >> 5) & 1) == 1 ? true : false;
                    INP = ((IOstatus >> 6) & 1) == 1 ? true : false;
                    SVON = ((IOstatus >> 7) & 1) == 1 ? true : false;
                }
                catch { }
                return ret;
            }
            /// <summary>
            /// 获取轴的当前运行状态
            /// </summary>
            /// <returns></returns>
            public int GetStatus()
            {
                int ret = -1;
                try
                {
                    int Status = APS168.APS_motion_status(m_AxisID) >= 0 ? APS168.APS_motion_status(m_AxisID) : 0;     //获取轴的状态信号
                    CSP = ((Status >> 0) & 1) == 0 ? false : true;
                    MDN = ((Status >> 5) & 1) == 0 ? false : true;
                    HMV = ((Status >> 6) & 1) == 0 ? false : true;
                    ASTP = ((Status >> 16) & 1) == 0 ? true : false;

                    m_bStopStatus = CSP && MDN;
                }
                catch
                {

                }
                return ret;
            }

            public void DisableSoftLimit()
            {
                APS168.APS_set_axis_param(m_AxisID, (Int32)APS_Define.PRA_SPEL_EN, 0);		//先禁止 软正限位
                APS168.APS_set_axis_param(m_AxisID, (Int32)APS_Define.PRA_SMEL_EN, 0);		//先禁止 软负限位
            }
            public void EnableSoftLimit()
            {
                APS168.APS_set_axis_param(m_AxisID, (Int32)APS_Define.PRA_SPEL_EN, 1);		//先禁止 软正限位
                APS168.APS_set_axis_param(m_AxisID, (Int32)APS_Define.PRA_SMEL_EN, 1);		//先禁止 软负限位
            }

            public bool ReadPara(string strpath)
            {
                m_AutoRunSpeedHigh = IniOperate.Read_double(m_strName, "AutoRunSpeedHigh", strpath);
                m_AutoRunSpeedMid = IniOperate.Read_double(m_strName, "AutoRunSpeedMid", strpath);
                m_AutoRunSpeedSlow = IniOperate.Read_double(m_strName, "AutoRunSpeedSlow", strpath);
                m_strSpeedMode = IniOperate.Read_string(m_strName, "SpeedMode", strpath);

                m_ManualRunSpeed = IniOperate.Read_double(m_strName, "ManualRunSpeed", strpath);
                m_JogSpeed = IniOperate.Read_double(m_strName, "JogSpeed", strpath);
                m_AccTime = IniOperate.Read_double(m_strName, "AccTime", strpath);
                m_DecTime = IniOperate.Read_double(m_strName, "DecTime", strpath);
                m_WaitPosMm = IniOperate.Read_double(m_strName, "WaitPosMm", strpath);
                return true;
            }
            public bool WritePara(string strpath)
            {
                try
                {
                    IniOperate.Write(m_strName, "AutoRunSpeedHigh", m_AutoRunSpeedHigh.ToString(), strpath);
                    IniOperate.Write(m_strName, "AutoRunSpeedMid", m_AutoRunSpeedMid.ToString(), strpath);
                    IniOperate.Write(m_strName, "AutoRunSpeedSlow", m_AutoRunSpeedSlow.ToString(), strpath);
                    IniOperate.Write(m_strName, "SpeedMode", m_strSpeedMode.ToString(), strpath);

                    IniOperate.Write(m_strName, "ManualRunSpeed", m_ManualRunSpeed.ToString(), strpath);
                    IniOperate.Write(m_strName, "JogSpeed", m_JogSpeed.ToString(), strpath);
                    IniOperate.Write(m_strName, "AccTime", m_AccTime.ToString(), strpath);
                    IniOperate.Write(m_strName, "DecTime", m_DecTime.ToString(), strpath);
                    IniOperate.Write(m_strName, "WaitPosMm", m_WaitPosMm.ToString(), strpath);
                    return true;
                }
                catch
                {
                    return false;
                }

            }

        }

        public class Input
        {
            public int m_BoardId = -1;
            public int m_nChanel = -1;

            public Input()
            {

            }
            public Input(int cardId, int chanel)
            {
                m_BoardId = cardId;
                m_nChanel = chanel;
            }
            public int ReadInput()
            {
                int ret = -1;
                int value = -1;
                try
                {
                    ret = APS168.APS_read_d_channel_input(m_BoardId, 0, m_nChanel, ref value);  //write one bit  check ok
                    return value;
                }
                catch
                {
                    return -1;
                }
            }
        }

        public class Output
        {
            private int m_BoardId = -1;

            public int m_nChanel = -1;
            //定义常量
            public const int OutputOn = 1;
            public const int OutputOff = 0;

            public Output()
            {

            }
            public Output(int cardId, int chanel)
            {
                m_BoardId = cardId;
                m_nChanel = chanel;
            }

            public int WriteOutputOn()
            {
                int ret = -1;
                try
                {
                    ret = APS168.APS_write_d_channel_output(m_BoardId, 0, m_nChanel, OutputOn);  //write one bit  check ok
                }
                catch { }
                return ret;
            }
            public int WriteOutputOff()
            {
                int ret = -1;
                try
                {
                    ret = APS168.APS_write_d_channel_output(m_BoardId, 0, m_nChanel, OutputOff);  //write one bit  check ok
                }
                catch { }
                return ret;
            }
            public int ReadOutput()
            {
                int ret = -1;
                int value = -1;
                try
                {
                    ret = APS168.APS_read_d_channel_output(m_BoardId, 0, m_nChanel, ref value);  //write one bit  check ok
                    return value;
                }
                catch
                {
                    return -1;
                }
            }
        }

        public class Trig
        {
            int m_BoardId = -1;       //卡号
            int m_nChanel = -1;       //通道号
            // int m_nCompareSource = -1;   //比较源（编码器）

            public Trig()
            {

            }

            public Trig(int cardId, int chanel)
            {
                m_BoardId = cardId;
                m_nChanel = chanel;
            }

            //手动触发
            public int ManualTriger()
            {
                int ret = -1;
                try
                {
                    ret = APS168.APS_set_trigger_manual(m_BoardId, m_nChanel);  //手动触发
                }
                catch
                {
                    ret = -2;
                }
                return ret;
            }


            /// <summary>
            /// 
            /// </summary>
            /// <param name="CMP_Source">比较源</param> 
            /// <param name="TCMP_DIR">表格比较方向</param>
            /// <param name="TRG_SRC_inBit">触发源参数</param>
            public void SetTrigerPara(Int32 CMP_Source, Int32 TCMP_DIR, Int32 TRG_SRC_inBit)
            {
                //位置触发修改
                int ret = -1;
                try
                {
                    // ret = APS168.APS_set_trigger_param(m_CardId, (Int32)APS_Define.TGR_TRG_EN, 15);    //15=1111开启   触发TRG0~3   输出开关： 开
                    switch (m_nChanel)
                    {
                        case 0:
                            {
                                //set ch0 to manual mode & table
                                ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TRG0_SRC, TRG_SRC_inBit);    //设定触发来源 Bit0:Manual  Bit1:Reserved  Bit2:FCMP0(Table0)  Bit3:FCMP1  Bit4:LCMP0 Bit5:LCMP1  Bit6:MCMP1
                                ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TRG0_LOGIC, 0x00);           //设定触发逻辑：not inverse
                                ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TRG0_TGL, 0x00);             //设定脉冲输出方式  1：Toggle out，0：pulse out  准位切换输出
                                ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TRG0_PWD, 500000);           //设定10ms宽度     //脉冲宽度(n-1)*20ns=10ms=10000us=10000000ns   n-1=10000000ns/20=500000
                            }
                            break;
                        case 1:
                            {
                                //set ch1 to manual mode & table
                                ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TRG1_SRC, TRG_SRC_inBit);
                                ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TRG1_LOGIC, 0x00);
                                ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TRG1_TGL, 0x00);
                                ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TRG1_PWD, 500000);

                            }
                            break;
                        case 2:
                            {
                                //set ch0 to manual mode & table
                                ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TRG2_SRC, TRG_SRC_inBit);
                                ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TRG2_LOGIC, 0x00);
                                ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TRG2_TGL, 0x00);
                                ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TRG2_PWD, 500000);
                            }
                            break;
                        case 3:
                            {
                                //set ch0 to manual mode & table
                                ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TRG3_SRC, TRG_SRC_inBit);
                                ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TRG3_LOGIC, 0x00);
                                ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TRG3_TGL, 0x00);
                                ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TRG3_PWD, 500000);
                            }
                            break;
                        default:
                            break;
                    }
                    //Compare source: encoder
                    if (((TRG_SRC_inBit >> 2) & 1) == 1)
                    {
                        ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TCMP0_DIR, TCMP_DIR);   //  表格比较方向  
                        ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TCMP0_SRC, CMP_Source);  // 表格比较器 （TCMP0）比较源    
                    }
                    else if (((TRG_SRC_inBit >> 3) & 1) == 1)
                    {
                        ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TCMP1_DIR, TCMP_DIR);   //表格比较方向  
                        ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TCMP1_SRC, CMP_Source);  //表格比较器 （TCMP1）比较源     
                    }
                    if (((TRG_SRC_inBit >> 4) & 1) == 1)
                    {
                        ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_LCMP0_SRC, CMP_Source);    //线性比较器 （LCMP0）比较源        
                    }
                    else if (((TRG_SRC_inBit >> 5) & 1) == 1)
                    {
                        ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_LCMP1_SRC, CMP_Source);    //线性比较器 （LCMP1）比较源       
                    }
                }
                catch { }
            }

            /// <summary>
            /// 失能：线性比较、表格比较
            /// </summary>
            /// <param name="CmpSource"></param>
            public void DisabelTrigCompare()
            {
                int ret = -1;
                switch (m_nChanel)
                {
                    case 0:
                        {
                            ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TCMP0_SRC, 9);   //  线性比较0，
                        }
                        break;
                    case 1:
                        {
                            ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_TCMP1_SRC, 9);   //  线性比较1，   
                        }
                        break;
                    case 2:
                        {
                            ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_LCMP0_SRC, 9);   //  线性比较0
                        }
                        break;
                    case 3:
                        {
                            ret = APS168.APS_set_trigger_param(m_BoardId, (Int32)APS_Define.TGR_LCMP1_SRC, 9);   //  线性比较1   
                        }
                        break;
                }
            }

            /// <summary>
            /// 获取触发次数
            /// </summary>
            /// <param name="trgCnt"></param>
            /// <returns></returns>
            public int GetTrigerCnt(ref Int32 trgCnt)
            {
                int ret = -1;
                try
                {
                    ret = APS168.APS_get_trigger_count(m_BoardId, m_nChanel, ref trgCnt);//获取触发的计数值
                }
                catch
                {
                }
                return ret;
            }

            /// <summary>
            /// 复位触发计数
            /// </summary>
            /// <param name="boardID">卡号</param>
            /// <param name="ch">触发输出通道</param>
            /// <returns></returns>
            public int ResteTrigerCnt()
            {
                int ret = -1;
                try
                {
                    ret = APS168.APS_reset_trigger_count(m_BoardId, m_nChanel);//复位触发计数
                }
                catch { }
                return ret;
            }

        }

        public class BufferMove
        {
            public int m_BoardId = -1;
            public Int32 m_BufID = -1;

            public BufferMove()
            { }

            public BufferMove(int cardId, int nID)
            {
                m_BoardId = cardId;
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
            public int MotionSetMoveBuf(Int32 dimension, ref Int32[] PosArr, Int32 Ve, Int32 Vm, Int32 Acc, Int32 Dec, bool IsOutput, Int32 doChannel, Int32 doOn)
            {
                int ret = -1;
                try
                {
                    PTSTS Status = new PTSTS();

                    PTLINE Line = new PTLINE();
                    PTA2CA Arc2 = new PTA2CA();

                    Int32[] P = PosArr;
                    APS168.APS_get_pt_status(m_BoardId, m_BufID, ref Status);
                    if ((Status.BitSts & 0x02) == 0) //Buffer is not Full
                    {
                        ret = APS168.APS_pt_set_acc(m_BoardId, m_BufID, Acc);  //Set acc
                        ret = APS168.APS_pt_set_dec(m_BoardId, m_BufID, Dec);  //Set dec
                        ret = APS168.APS_pt_set_vm(m_BoardId, m_BufID, Vm);    //Set vm to 10000
                        ret = APS168.APS_pt_set_ve(m_BoardId, m_BufID, Ve);    //Set ve to 5000
                        if (IsOutput == true)
                        {
                            //Set do command to sync with 1st point
                            ret = APS168.APS_pt_ext_set_do_ch(m_BoardId, m_BufID, doChannel, doOn);  //Set Do channel 0 to on
                        }
                        //Set pt line data
                        Line.Dim = dimension;
                        if (dimension == 2)
                        {
                            Line.Pos = new double[] { PosArr[0], PosArr[1], 0, 0, 0, 0 };
                        }
                        if (dimension == 3)
                        {
                            Line.Pos = new double[] { PosArr[0], PosArr[1], PosArr[2], 0, 0, 0 };
                        }
                        if (dimension == 4)
                        {
                            Line.Pos = new double[] { PosArr[0], PosArr[1], PosArr[2], PosArr[3], 0, 0 };
                        }

                        //Push a point to buffer
                        ret = APS168.APS_pt_line(m_BoardId, m_BufID, ref Line, ref Status);   //将一个点推入点表的点缓冲区。
                    }
                }
                catch { }
                return ret;
            }
            // 点表使能
            /// <summary>
            /// 贴合点表参数设置
            /// </summary>
            /// <param name="dimension"></param>
            /// <param name="axisArr"></param>
            /// <param name="Vs"></param>
            /// <param name="Sfactor"></param>
            /// <returns></returns>
            public int MotionSetEnbleBuffer(Int32 dimension, ref Int32[] AxisArr, Int32 Vs, double Sfactor)
            {
                int ret = -1;
                try
                {
                    //Enable point table
                    ret = APS168.APS_pt_disable(m_BoardId, m_BufID);                           //Disable point table.
                    ret = APS168.APS_pt_enable(m_BoardId, m_BufID, dimension, AxisArr);        //Enable point table/// dimension 几维插补
                    ret = APS168.APS_pt_set_absolute(m_BoardId, m_BufID);                      //Set absolute profile to profilr buffer
                    ret = APS168.APS_pt_set_trans_blend_pcnt(m_BoardId, m_BufID, 0.1);         //将剩余距离设置为过渡到混合模式,配置文件缓冲区中的百分比
                    ret = APS168.APS_pt_set_vs(m_BoardId, m_BufID, Vs);                        //该功能用于设置点位表的启动速度（Vs）。当点表移动时，Vs仅适用于第一点。
                    ret = APS168.APS_pt_set_s(m_BoardId, m_BufID, Sfactor);                    //Set S-factor profile into profile buffer.   0.5：   S值越大速度曲线越平滑，S=1则为S曲线，S=0则为T曲线
                }
                catch { }
                return ret;
            }
            //点表运动开始
            /// <summary>
            ///点表运动开始
            /// </summary>
            /// <param name="BufID">两组点表buffid</param>
            /// <returns></returns>
            public int MotionBufMoveStart()
            {
                int ret = -1;
                try
                {
                    ret = APS168.APS_pt_start(m_BoardId, m_BufID);               //开始点表运动
                }
                catch { }
                return ret;
            }
            //获取点表状态
            /// <summary>
            /// 获取点表状态
            /// </summary>
            /// <param name="BoardID">卡号</param>
            /// <param name="BufID">两组点表buffid</param>
            /// <param name="status">点表运动状态</param>
            /// <param name="usgSpace">点表buff已用的空间buffer</param>
            /// <returns></returns>
            public int MotionBufWorkDone(ref Int32 status, ref Int32 usgSpace)
            {
                int ret = -1;
                try
                {
                    PTSTS ptStatus = new PTSTS();
                    ret = APS168.APS_get_pt_status(m_BoardId, m_BufID, ref ptStatus); //Get status of point table
                    status = ptStatus.BitSts & 0x01;                                         //判断点表运动是否完成
                    usgSpace = ptStatus.PntBufUsageSpace;
                }
                catch { }
                return ret;
            }
            //停止点表运动
            /// <summary>
            /// 停止点表运动
            /// </summary>
            /// <param name="BoardID">卡号</param>
            /// <param name="BufID">两组点表运动Buffid</param>
            /// <returns></returns>
            public int MotionStopBuf()
            {
                int ret = -1;
                try
                {
                    ret = APS168.APS_pt_stop(m_BoardId, m_BufID);                 //停止点表
                }
                catch { }
                return ret;
            }

            //重置BufferMove
            public int ResetBuf()
            {
                int ret = -1;
                try
                {
                    ret = APS168.APS_reset_pt_buffer(m_BoardId, m_BufID);      //重置buffer
                }
                catch
                { }
                return ret;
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
            public int Arc2MotionSetMoveBuf(ref Int32[] AxisArr, double IAngle, double CenterY, double CenterX, ref Int32[] PosArr, Int32 Ve, Int32 Vm, Int32 Acc, Int32 Dec, bool IsOutput, Int32 doChannel, Int32 doOn)
            {
                int ret = -1;
                try
                {
                    PTSTS Status = new PTSTS();
                    PTA2CA Arc2 = new PTA2CA();

                    Int32[] P = PosArr;
                    APS168.APS_get_pt_status(m_BoardId, m_BufID, ref Status);
                    if ((Status.BitSts & 0x02) == 0) //Buffer is not Full
                    {
                        ret = APS168.APS_pt_set_acc(m_BoardId, m_BufID, Acc);  //Set acc
                        ret = APS168.APS_pt_set_dec(m_BoardId, m_BufID, Dec);  //Set dec
                        ret = APS168.APS_pt_set_vm(m_BoardId, m_BufID, Vm);    //Set vm to 10000
                        ret = APS168.APS_pt_set_ve(m_BoardId, m_BufID, Ve);     //Set ve to 5000
                        if (IsOutput == true)
                        {
                            //Set do command to sync with 1st point
                            ret = APS168.APS_pt_ext_set_do_ch(m_BoardId, m_BufID, doChannel, doOn); //Set Do channel 0 to on
                        }
                        Arc2.Center = new double[] { CenterX, CenterY };
                        Arc2.Angle = (IAngle) * 3.14159265 / 180.0;   //180 degree
                        for (int i = 0; i < 2; i++)
                        {
                            Arc2.Index[i] = (Byte)PosArr[i];
                        }
                        //Push 1st point to buffer
                        ret = APS168.APS_pt_arc2_ca(m_BoardId, m_BufID, ref Arc2, ref Status);//圆弧插补

                    }
                }
                catch { }
                return ret;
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
            public int A2CEMotionSetMoveBuf(ref Int32[] AxisArr, double CenterY, double CenterX, ref Int32[] PosArr, Int32 Dir, Int32 Ve, Int32 Vm, Int32 Acc, Int32 Dec, bool IsOutput, Int32 doChannel, Int32 doOn)
            {
                int ret = -1;
                try
                {
                    PTSTS Status = new PTSTS();
                    PTA2CE A2CE = new PTA2CE();

                    APS168.APS_get_pt_status(m_BoardId, m_BufID, ref Status);
                    //==========================设定运动参数====================================================
                    if ((Status.BitSts & 0x02) == 0) //Buffer is not Full                            
                    {
                        ret = APS168.APS_pt_set_acc(m_BoardId, m_BufID, Acc);  //Set acc
                        ret = APS168.APS_pt_set_dec(m_BoardId, m_BufID, Dec);  //Set dec
                        ret = APS168.APS_pt_set_vm(m_BoardId, m_BufID, Vm);    //Set vm to 10000
                        ret = APS168.APS_pt_set_ve(m_BoardId, m_BufID, Ve);    //Set ve to 5000
                        //==========================设定命令指令====================================================
                        if (IsOutput == true)
                        {
                            //Set do command to sync with 1st point
                            ret = APS168.APS_pt_ext_set_do_ch(m_BoardId, m_BufID, doChannel, doOn); //Set Do channel 0 to on
                        }
                        //===========================设定运动指令到电表中==============================================
                        A2CE.Center = new double[] { CenterX, CenterY };
                        A2CE.End = new double[] { PosArr[0], PosArr[1] };
                        A2CE.Dir = (short)Dir;
                        for (int i = 0; i < 2; i++)
                        {
                            A2CE.Index[i] = (Byte)AxisArr[i];
                        }
                        //Push 1st point to buffer
                        ret = APS168.APS_pt_arc2_ce(m_BoardId, m_BufID, ref A2CE, ref Status);//圆弧插补
                    }
                }
                catch { }
                return ret;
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
            public int DispenseMotionSetEnbleBuffer(Int32 dimension, ref Int32[] axisArr, Int32 Vs, double Sfactor, double BlendDist)
            {
                int ret = -1;
                try
                {
                    //Enable point table
                    ret = APS168.APS_pt_disable(m_BoardId, m_BufID);                           //Disable point table.
                    ret = APS168.APS_pt_enable(m_BoardId, m_BufID, dimension, axisArr);        //Enable point table/// dimension 几维插补
                    ret = APS168.APS_pt_set_absolute(m_BoardId, m_BufID);                      //Set absolute profile to profilr buffer 
                    ret = APS168.APS_pt_set_trans_blend_dist(m_BoardId, m_BufID, BlendDist);   //10：残留距离单位是脉冲
                    ret = APS168.APS_pt_set_vs(m_BoardId, m_BufID, Vs);                        //该功能用于设置点位表的启动速度（Vs）。当点表移动时，Vs仅适用于第一点。
                    ret = APS168.APS_pt_set_s(m_BoardId, m_BufID, Sfactor);                    //Set S-factor profile into profile buffer.   0.5：   S值越大速度曲线越平滑，S=1则为S曲线，S=0则为T曲线
                }
                catch { }
                return ret;
            }

        }
    }

}
