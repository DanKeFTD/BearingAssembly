using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using csLTDMC;

namespace MotionCardDll.DMCE
{
    public class DmcECard : IMotionCard
    {
        public bool m_bInitOK = false;  //初始化成功 标志位

        static short nRet = -1;  //函数返回值

        static ushort Channel = 2;       //EtherCat端口号，固定为2 

        public DmcECard()
            : base()
        {
        }

        /// <summary>
        /// 初始化运动控制卡
        /// </summary>
        /// <param name="Mode">连接模式：0手动，1自动</param>
        /// <param name="BoardId">板卡ID：0,1,2,3,4,。。。。。</param>
        /// <param name="Card_Name">板卡名称：204,208,8254,8258</param>
        /// <param name="StartAxisID">起始轴号</param>
        /// <param name="TotalAxisNum">全部轴数量</param>
        /// <param name="strPath">文件路径</param>
        /// <returns></returns>
        public DmcECard(Int32 Mode, Int32 BoardId, string CardName, Int32 StartAxisID, Int32 TotalAxisNum)
            : base(Mode, BoardId, CardName, StartAxisID, TotalAxisNum)
        {
            m_Mode = Mode;
            m_CardId = BoardId;
            m_CardName = CardName;
            m_StartAxisID = StartAxisID;
            m_TotalAxisNum = TotalAxisNum;
        }

        public override bool MotionCardInitial(string strPath)
        {
            //失败
            return true;
        }


        /// <summary>
        /// 初始化板卡
        /// </summary>
        /// <param name="strAxisParaCongPath">轴参数文件路径</param>
        /// <param name="strINIPath">总线配置文件1路径</param>
        /// <param name="strENIPath">总线配置文件2路径</param>
        /// <returns></returns>
        public bool MotionCardInitial(string strAxisParaCongPath,string strINIPath,string strENIPath, string strDebugLogPath)
        {
            try
            {
                short ret = 0;
                ushort err = 0;
                UInt32[] CardTypeList = new UInt32[8];
                UInt16[] CardIdList = new UInt16[8];
                UInt16 CardNum = 0;
                UInt32 TotalAxisNum = 0;
                //初始化之前 "复位板卡"，"关闭板卡"
                LTDMC.dmc_board_reset();    //总线卡“硬件复位”
                LTDMC.dmc_board_close();
                for (int i = 0; i < 10; i++) //总线卡“硬件复位”耗时15s左右（官方例程推荐15秒）
                {
                    Thread.Sleep(500);
                }

                short num = LTDMC.dmc_board_init();   //板卡初始化，得到板卡数量
                if (num <= 0 || num > 8)
                {
                    m_bInitOK = false;
                    return false;
                }
                ret = LTDMC.dmc_get_CardInfList(ref CardNum, CardTypeList, CardIdList);
                if (ret != 0)
                {
                    m_bInitOK = false;
                    return false;
                }
                int _cardtype = (int)CardTypeList[m_CardId];
                _cardtype = _cardtype & 0xfffff;
                if (_cardtype != 0x13032)      //查找第一张E35032或E3032卡
                {
                    m_bInitOK = false;
                    return false;
                }
                if (CardIdList[m_CardId] != m_CardId)  //如果CardId列表中，没有对应的预设id，则初始化失败
                {
                    m_bInitOK = false;
                    return false;
                }

                //先下载 “总线配置文件”
                //（1）下载ini配置文件
                FileStream fs = File.Open(strINIPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                StreamReader sr = new StreamReader(fs);
                string str = sr.ReadToEnd();
                sr.Close();
                fs.Close();
                byte[] buffer = Encoding.UTF8.GetBytes(str);
                byte[] fileincontrol = Encoding.UTF8.GetBytes("");
                ushort filetype = 201;
                ret = LTDMC.dmc_download_memfile((ushort)m_CardId, buffer, (uint)buffer.Length, fileincontrol, filetype);     //下载配置文件
                if (ret != 0)
                {
                    //失败
                    return false;
                }

                //（2）下载ENI配置文件
                FileStream fs2 = File.Open(strENIPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                StreamReader sr2 = new StreamReader(fs2);
                string str2 = sr2.ReadToEnd();
                sr2.Close();
                fs2.Close();
                byte[] buffer2 = Encoding.UTF8.GetBytes(str2);
                byte[] fileincontrol2 = Encoding.UTF8.GetBytes("");
                ushort filetype2 = 200;
                ret = LTDMC.dmc_download_memfile((ushort)m_CardId, buffer2, (uint)buffer2.Length, fileincontrol2, filetype2);     //下载ENI文件
                if (ret != 0)
                {
                    //失败
                    return false;
                }

                //设置总线循环周期500us(在配置文件下载完成以后，修改总线周期)
                ret = LTDMC.nmc_set_cycletime((ushort)m_CardId, 2, 500);   //同步周期必须设置为 500us,不能设置为1000us
                // ret = LTDMC.nmc_set_cmdcycletime((ushort)m_CardId, 2, 500);   //设置RTEX总线周期

                //然后再 获取总线状态
                ret = LTDMC.nmc_get_errcode((ushort)m_CardId, 2, ref err); //获取总线状态,channel为2
                if (ret == 0)
                {
                    if (err != 0) //如果总线状态有 错误，则需要 总线热复位
                    {
                        DateTime dt_start = DateTime.Now;
                        ret = LTDMC.dmc_soft_reset((ushort)m_CardId);  //总线 热复位（有错误，就进行“热复位”；没有错误，就不用“热复位”）
                        if (ret != 0)
                        {
                            m_bInitOK = false;
                            return false;
                        }
                        while (true)
                        {
                            if ((DateTime.Now - dt_start).TotalMilliseconds >= 10000.0) //超时退出循环，时间为10s
                            {
                                return false;
                            }
                            ret = LTDMC.nmc_get_errcode((ushort)m_CardId, 2, ref err);  //获取 总线状态
                            if (ret == 0)
                            {
                                if (err == 0)  //总线状态正常
                                {
                                    break;
                                }
                            }
                            else
                            {
                                return false;
                            }
                        }
                    }
                }

                //获取轴的总数量
                ret = LTDMC.nmc_get_total_axes((UInt16)m_CardId, ref TotalAxisNum);
                if (ret != 0 ||TotalAxisNum <=0 )
                {
                    return false;
                }

                ////设置轴脉冲当量(脉冲当量为1pulse/unit,unit可以是mm,可以是 度，设置为1，后面重新计算脉冲个数)
                //for (int i = 0; i < TotalAxisNum; i++)
                //{
                //    ret = LTDMC.dmc_set_equiv((UInt16)m_CardId, (ushort)i, 1);
                //}

                //最后 下载“参数配置文件”
                ret = LTDMC.dmc_download_configfile((UInt16)m_CardId, strAxisParaCongPath);
                if (ret != 0)
                {
                    m_bInitOK = false;
                    return false;
                }
                //设置打印路径（0：禁止，1：使能，2：全部不打印）
                ret = LTDMC.dmc_set_debug_mode(0, strDebugLogPath);


                ////板卡初始值复位
                //LTDMC.dmc_original_reset((ushort)m_CardId);
                //for (int i = 0; i < 2; i++)//总线卡初始复位耗时2s左右
                //{
                //    //Application.DoEvents();
                //    Thread.Sleep(1000);
                //}
                //LTDMC.dmc_board_reset();
                //LTDMC.dmc_board_close();
                //for (int i = 0; i < 15; i++)//总线卡硬件复位耗时15s左右
                //{
                //    //Application.DoEvents();
                //    Thread.Sleep(1000);
                //}

                ////热复位（总线卡 软件复位）
                //short res = LTDMC.dmc_soft_reset((ushort)m_CardId);
                //if (res != 0)
                //{
                //    // MessageBox.Show("dmc_soft_reset == " + res.ToString());
                //    return false;
                //}

                //冷复位
                //short res = LTDMC.dmc_cool_reset((ushort)m_CardId);
                //if (res != 0)
                //{
                //    // MessageBox.Show("dmc_cool_reset == " + res.ToString());
                //    return false;
                //}
                m_bInitOK = true;
                return true;
            }
            catch (Exception ex)
            {
                m_bInitOK = false;
                return false;
            }
        }

        /// <summary>
        ///热复位： 重启控制卡应用程序，重新连接从站，复位速度快 (从站 意外断开的时候使用)
        ///执行复位操作后，必须关闭控制卡，等待 15 秒方可执行初始化控制卡
        /// </summary>
        /// <returns></returns>
        public bool CardSoftReset()
        {
            try
            {
                nRet = LTDMC.dmc_soft_reset((UInt16)m_CardId);
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        /// <summary>
        /// 冷复位：重启控制卡操作系统，控制卡内部所有程序重启，复位速度较慢。
        /// 执行复位操作后，必须关闭控制卡，等待 15 秒方可执行初始化控制卡
        /// </summary>
        /// <returns></returns>
        public bool CardCoolReset()
        {
            try
            {
                nRet = LTDMC.dmc_cool_reset((UInt16)m_CardId);
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        public static bool MotionClose()
        {
            try
            {
                nRet = LTDMC.dmc_board_reset();
                nRet = LTDMC.dmc_board_close();
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        /// <summary>
        /// 清除总线报警
        /// </summary>
        /// <returns></returns>
        public bool ClearErrCode()
        {
            try
            {
                nRet = LTDMC.nmc_clear_errcode((UInt16)m_CardId, 2);//清除总线错误
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        /// <summary>
        /// 使能 全部轴
        /// </summary>
        /// <returns></returns>
        public  bool ServoOnAllAxis()
        {
            try
            {
                if (m_CardName == "DMC")
                {
                   //无
                }
                else if (m_CardName == "DMCE")
                {
                    nRet = LTDMC.nmc_set_axis_enable((UInt16)m_CardId, 255);
                }
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        /// <summary>
        ///失能 全部轴（总线控制卡）
        /// </summary>
        /// <returns></returns>
        public bool ServoOffAllAxis()
        {
            int nResult = 0;
            try
            {
                nResult = LTDMC.nmc_set_axis_disable((UInt16)m_CardId, 255);
            }
            catch
            {
                return false;
            }
            return nResult == 0;
        }


        /// <summary>
        /// 获取全部输入信号,   0:有输入信号  1：没有输入信号
        /// </summary>
        /// <param name="BoardId">  </param>
        /// <param name="Di">  </param>
        /// <returns></returns>
        public bool MotionGetLocalDi(ref UInt32 DiValue)
        {
            try
            {
                uint TemValue;        //函数返回值
                ushort portno = 0;    //组号：为0 
                TemValue = LTDMC.dmc_read_inport((UInt16)m_CardId, portno);
                DiValue = TemValue;
            }
            catch
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 获取PM模块的输入信号,   0:有输入信号  1：没有输入信号
        /// </summary>
        /// <param name="DiValue">输入值</param>
        /// <param name="NoteID">模块节点号</param>
        /// <param name="PortNo">端口号</param>
        /// <returns></returns>
        public bool MotionGetPMDi(ref UInt32 DiValue, ushort NoteID, ushort PortNo)
        {
            try
            {
                uint TemValue = 0;        //函数返回值
                nRet = LTDMC.nmc_read_inport_extern((UInt16)m_CardId, Channel, NoteID, PortNo ,ref TemValue);
                DiValue = TemValue;
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        /// <summary>
        /// 获取全部输出信号   DoValue中的 0:无输出信号 ，1：有输出信号   TemValue中的 0：有输出信号 ，1：无输出信号
        /// </summary>
        /// <param name="BoardId">卡号</param>
        /// <param name="Do">IO状态</param>
        /// <returns></returns>
        public bool MotionGetLocalDo(ref UInt32 DoValue)
        {
            try
            {
                uint TemValue;         //函数返回值
                ushort portno = 0;               //通用输出IO读取，组号为0
                TemValue = LTDMC.dmc_read_outport((UInt16)m_CardId, portno);
                DoValue = TemValue;
            }
            catch
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 获取全部输出信号  DoValue中的 0:无输出信号 ，1：有输出信号   TemValue中的 0：有输出信号 ，1：无输出信号
        /// </summary>
        /// <param name="DoValue"></param>
        /// <param name="NoteID"></param>
        /// <param name="PortNo">端口号</param>
        /// <returns></returns>
        public bool MotionGetPMDo(ref UInt32 DoValue, ushort NoteID, ushort PortNo)
        {
            try
            {
                uint TemValue = 0;       //函数返回值
                nRet = LTDMC.nmc_read_outport_extern((UInt16)m_CardId, Channel, NoteID, PortNo, ref TemValue);
                DoValue = TemValue;
            }
            catch
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// 写入全部输出信号，DoValue中的 0:无输出信号 ，1：有输出信号    TemValue中的 0：有输出信号 ，1：无输出信号
        /// </summary>
        /// <param name="nValue"></param>
        /// <returns></returns>
        public bool MotionWriteLocalDo(UInt32 DoValue)
        {
            try
            {
                UInt32 TemValue = DoValue;
                if (TemValue < 0)
                {
                    int a = 0;
                }
                ushort portno = 0;     //通用输出IO读取，组号为0   
                nRet = LTDMC.dmc_write_outport((UInt16)m_CardId, portno, TemValue);  
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        /// <summary>
        /// 远程IO
        /// </summary>
        /// <param name="DoValue"></param>
        /// <param name="NoteID"></param>
        /// <param name="PortNo">模块IO组号，组号默认为0</param>
        /// <returns></returns>
        public bool MotionWritePMDo(UInt32 DoValue, ushort NoteID, ushort PortNo)
        {
            try
            {
                UInt32 TemValue = DoValue;
                ushort Channel = 2;      //EtherCat端口号，固定为2 
                if (TemValue < 0)
                {
                    int a = 0;
                }
                nRet = LTDMC.nmc_write_outport_extern((UInt16)m_CardId, Channel, NoteID, PortNo, TemValue);
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        public bool GetErrorCode(ref ushort errorcode)
        {
            try
            {
                nRet = csLTDMC.LTDMC.nmc_get_errcode((UInt16)m_CardId, 2, ref errorcode);
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

    }
                                                           
    public class DmcEAxis : IAxis
    {
        private static DmcECard m_MotionCard = new DmcECard();

        public double m_AutoRunSpeedHigh = 1.0;          //自动运行速度 mm/s
        public double m_AutoRunSpeedMid = 1.0;           //自动运行速度 mm/s
        public double m_AutoRunSpeedSlow = 1.0;          //自动运行速度 mm/s
        public string m_strSpeedMode = "";

        //Motion Status  （雷赛卡的运动状态）
        public short Stop = -1;               //检测轴运动状态： 0 正在运行  ，1 停止运行
        public int StopReason = -1;           //检测轴停止原因   0:正常停止，1：保留，2：保留，3： LTC 外部触发立即停止，

        //StateMachine 轴状态机
        ushort m_StateMachine = 0;  //总线轴状态机  0：未启动状态 1：启动禁止状态 2：准备启动状态 3：

        short nRet = -1;     //函数返回值
        public DmcEAxis()
            : base()
        {

        }

        public DmcEAxis(int nAxisID)
            : base(nAxisID)
        {
        }

        public DmcEAxis(DmcECard Card, int nAxisID,int AxisType, string strName, double dScale, double dAllowDeviation, double dMaxSpeed)
        {
            m_MotionCard = Card;
            m_AxisID = nAxisID;
            m_AxisType = AxisType;
            m_strName = strName;
            m_Scale = dScale;
            m_AllowDeviation = dAllowDeviation;     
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
            return true;
        }

        /// <summary>
        /// 从 板卡 获取参数
        /// </summary>
        /// <returns></returns>
        public override bool GetParaFromCard()
        {
            return true;
        }

        /// <summary>
        /// 偏移值设为零，使用驱动器实际位置
        /// </summary>
        /// <param name="Pos"></param>
        /// <returns></returns>
        public bool NmcSetOffsetPos(double Pos)
        {
            nRet = LTDMC.nmc_set_offset_pos((ushort)m_MotionCard.m_CardId, (ushort)m_AxisID, Pos);
            return nRet == 0;
        }


        /// <summary>
        /// 绝对运动：基于自动速度
        /// </summary>
        /// <param name="TargetPosMm"></param>
        /// <returns></returns>
        public override bool MoveAbsPosBaseAuto(double TargetPosMm)
        {
            try
            {
                //更新目标位置
                m_TarPosMm = TargetPosMm;
                //清除信号
                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;

                double MinSpeed = 0;
                double MaxSpeed;
                if(m_AxisID == 15)    //DD马达，速度不变
                {
                    MaxSpeed = m_AutoRunSpeed * m_Scale;
                }
                else
                {
                    MaxSpeed = m_AutoRunSpeed * m_Scale * m_SpeedScale;
                }
                double Tacc = m_AccTime / 1000;
                double Tdec = m_DecTime / 1000;
                double VE = 0;
                double S_Para = Tacc * 0.25;   //S段时间 0.005s
                ushort posi_mode = 1;// 运动模式，0：相对坐标模式，1：绝对坐标模式

                nRet = LTDMC.dmc_clear_stop_reason((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);  //先清除停止原因，运动完成以后才能获取到正确的数据
                //nRet = LTDMC.dmc_set_profile_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, MinSpeed, MaxSpeed, Tacc, Tdec, VE);  //设置速度参数
                //nRet = LTDMC.dmc_set_s_profile((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, 0, S_Para);  //设置S段速度参数
                //nRet = LTDMC.dmc_pmove_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, (Int32)(m_TarPosMm * m_Scale), posi_mode);

                nRet = LTDMC.dmc_pmove_extern_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, (Int32)(m_TarPosMm * m_Scale), MinSpeed, MaxSpeed, Tacc, Tdec, VE, S_Para, posi_mode);
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        /// <summary>
        /// 相对运动：基于自动速度
        /// </summary>
        /// <param name="Distance"></param>
        /// <returns></returns>
        public override bool MoveRelPosBaseAuto(double Distance)
        {
            try
            {
                //更新目标位置
                m_TarPosMm = m_NowPosMm + Distance;
                //清除信号
                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;
               
                double MinSpeed = 0;
                double MaxSpeed;
                if (m_AxisID == 20 || m_AxisID == 21)    //DD马达，速度不变
                {
                    MaxSpeed = m_AutoRunSpeed * m_Scale;
                }
                else
                {
                    MaxSpeed = m_AutoRunSpeed * m_Scale * m_SpeedScale;
                }
                double dist = Distance * m_Scale;
                double Tacc = m_AccTime / 1000;
                double Tdec = m_DecTime / 1000;
                double VE = 0;
                double S_Para = Tacc * 0.25 ;   //S段时间 0.005s
                ushort posi_mode = 0;      // 运动模式，0：相对坐标模式，1：绝对坐标模式

                nRet = LTDMC.dmc_clear_stop_reason((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);  //先清除停止原因，运动完成以后才能获取到正确的数据
                //nRet = LTDMC.dmc_set_profile_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, MinSpeed, MaxSpeed, Tacc, Tdec, VE);  //设置速度参数
                //nRet = LTDMC.dmc_set_s_profile((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, 0, S_Para);  //设置S段速度参数
                //nRet = LTDMC.dmc_pmove_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, (Int32)dist, posi_mode);

                nRet = LTDMC.dmc_pmove_extern_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, (Int32)dist, MinSpeed, MaxSpeed, Tacc, Tdec, VE, S_Para, posi_mode);
            }
            catch
            {
                return true;
            }
            return nRet == 0;
        }

        /// <summary>
        /// 绝对运动：基于手动速度
        /// </summary>
        /// <param name="TargetPosMm"></param>
        /// <returns></returns>
        public override bool MoveAbsPosBaseManual(double TargetPosMm)
        {
            try
            {
                //更新目标位置
                m_TarPosMm = TargetPosMm;
                //清除信号
                m_bStop = false;
                m_bInTarPos = false;
                m_bNormalStop = false;
                m_bInZeroPos = false;

                double MinSpeed = 0;
                double MaxSpeed = m_ManualRunSpeed * m_Scale;
                double Tacc = m_AccTime / 1000;
                double Tdec = m_DecTime / 1000;
                double VE = 0;
                double S_factor = Tacc * 0.25;   //S段时间 0.005s
                ushort posi_mode = 1;// 运动模式，0：相对坐标模式，1：绝对坐标模式

                nRet = LTDMC.dmc_clear_stop_reason((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);  //先清除停止原因，运动完成以后才能获取到正确的数据
                nRet = LTDMC.dmc_set_profile_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, MinSpeed, MaxSpeed, Tacc, Tdec, VE);//设置速度参数
                nRet = LTDMC.dmc_set_s_profile((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, 0, S_factor);  //设置S段速度参数
                nRet = LTDMC.dmc_pmove_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, (Int32)(m_TarPosMm * m_Scale), posi_mode);
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        /// <summary>
        /// 相对运动：基于手动速度
        /// </summary>
        /// <param name="Distance"></param>
        /// <returns></returns>
        public override bool MoveRelPosBaseManual(double Distance)
        {
            try
            {
                //更新目标位置
                m_TarPosMm = m_NowPosMm + Distance;
                //清除信号
                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;

                ushort CardNo = (ushort)m_MotionCard.m_CardId;
                ushort AxisNo = (ushort)m_AxisID;
                double dist = Distance * m_Scale;
                double Tacc = m_AccTime/1000;
                double Tdec = m_DecTime / 1000;
                double MinSpeed = 0;
                double MaxSpeed = m_ManualRunSpeed * m_Scale;
                double VE = 0;
                double s_para = Tacc * 0.25;   //S段时间
                ushort posi_mode = 0;  // 运动模式，0：相对坐标模式，1：绝对坐标模式

                nRet = LTDMC.dmc_clear_stop_reason((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);  //先清除停止原因，运动完成以后才能获取到正确的数据
                nRet = LTDMC.dmc_set_profile_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, MinSpeed, MaxSpeed, Tacc, Tdec, VE);//设置速度参数
                nRet = LTDMC.dmc_set_s_profile((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, 0, s_para);  //设置S段时间
                nRet = LTDMC.dmc_pmove_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, dist, posi_mode);
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        public bool MoveAbsPosBaseSetSpeed(double TargetPosMm,double Speed)
        {
            try
            {
                //更新目标位置
                m_TarPosMm = TargetPosMm;
                //清除信号
                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;

                double MinSpeed = 0;
                double MaxSpeed = Speed * m_Scale;
                double Tacc = m_AccTime / 1000;
                double Tdec = m_DecTime / 1000;
                double VE = 0;
                double S_factor = Tacc * 0.25;   //S段时间 0.005s
                ushort posi_mode = 1;// 运动模式，0：相对坐标模式，1：绝对坐标模式

                nRet = LTDMC.dmc_clear_stop_reason((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);  //先清除停止原因，运动完成以后才能获取到正确的数据
                nRet = LTDMC.dmc_set_profile_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, MinSpeed, MaxSpeed, Tacc, Tdec, VE);  //设置速度参数
                nRet = LTDMC.dmc_set_s_profile((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, 0, S_factor);  //设置S段速度参数

                nRet = LTDMC.dmc_pmove_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, (Int32)(m_TarPosMm * m_Scale), posi_mode);
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        public bool MoveAbsPosBaseSetSpeed(double TargetPosMm, double Speed,double AccTime)
        {
            try
            {
                //更新目标位置
                m_TarPosMm = TargetPosMm;
                //清除信号
                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;

                double MinSpeed = 0;
                double MaxSpeed = Speed * m_Scale;
                double Tacc = AccTime / 1000;
                double Tdec = AccTime / 1000;
                double VE = 0;
                double S_factor = Tacc * 0.25;   //S段时间 0.005s
                ushort posi_mode = 1;// 运动模式，0：相对坐标模式，1：绝对坐标模式

                nRet = LTDMC.dmc_clear_stop_reason((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);  //先清除停止原因，运动完成以后才能获取到正确的数据
                nRet = LTDMC.dmc_set_profile_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, MinSpeed, MaxSpeed, Tacc, Tdec, VE);  //设置速度参数
                nRet = LTDMC.dmc_set_s_profile((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, 0, S_factor);  //设置S段速度参数

                nRet = LTDMC.dmc_pmove_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, (Int32)(m_TarPosMm * m_Scale), posi_mode);
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        public bool MoveAbsBaseFlySpeed(double TargetPosMm, double Speed)
        {
            try
            {
                //更新目标位置
                m_TarPosMm = TargetPosMm;
                //清除信号
                m_bNormalStop = false;
                m_bInTarPos = false;

                double MinSpeed = 0;
                double MaxSpeed = Speed * m_Scale;
                double Tacc = m_AccTime / 1000;
                double Tdec = m_DecTime / 1000;
                double VE = 0;
                double S_factor = Tacc * 0.1;   //S段时间 0.005s
                ushort posi_mode = 1;// 运动模式，0：相对坐标模式，1：绝对坐标模式

                nRet = LTDMC.dmc_clear_stop_reason((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);  //先清除停止原因，运动完成以后才能获取到正确的数据
                nRet = LTDMC.dmc_set_profile_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, MinSpeed, MaxSpeed, Tacc, Tdec, VE);  //设置速度参数
                nRet = LTDMC.dmc_set_s_profile((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, 0, S_factor);  //设置S段速度参数
                nRet = LTDMC.dmc_pmove_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, (Int32)(m_TarPosMm * m_Scale), posi_mode);
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dir">运动方向 0：负方向 1：正方向</param>
        /// <returns></returns>
        public bool MoveJog(ushort dir)
        {
            try
            {
                //清除信号
                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;

                ushort CardNo = (ushort)m_MotionCard.m_CardId;
                ushort AxisNo = (ushort)m_AxisID;
                double Tacc = m_AccTime / 1000;
                double Tdec = m_DecTime / 1000;
                double MinSpeed = 0;
                double MaxSpeed = m_ManualRunSpeed * m_Scale;
                double VE = 0;
                double s_para = 0.005;

                nRet = LTDMC.dmc_set_profile_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, MinSpeed, MaxSpeed, Tacc, Tdec, VE);//设置速度参数
                nRet = LTDMC.dmc_set_s_profile((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, 0, s_para);  //设置S段速度参数
                nRet = LTDMC.dmc_vmove((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, dir);
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        public bool MoveJog(ushort dir,double speed)
        {
            try
            {
                //清除信号
                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;

                ushort CardNo = (ushort)m_MotionCard.m_CardId;
                ushort AxisNo = (ushort)m_AxisID;
                double Tacc = m_AccTime / 1000;
                double Tdec = m_DecTime / 1000;
                double MinSpeed = 0;
                double MaxSpeed = speed * m_Scale;
                double VE = 0;
                double s_para = 0.005;

                nRet = LTDMC.dmc_set_profile_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, MinSpeed, MaxSpeed, Tacc, Tdec, VE);//设置速度参数
                nRet = LTDMC.dmc_set_s_profile((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, 0, s_para);  //设置S段速度参数
                nRet = LTDMC.dmc_vmove((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, dir);
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        /// <summary>
        /// 清除轴停止原因
        /// </summary>
        /// <returns></returns>
        public override bool ResetAxisStopReason()
        {
            try
            {
                //清除指定轴的停止原因
                nRet = LTDMC.dmc_clear_stop_reason((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);
            }
            catch
            {
                return false;
            }
            return nRet == 0;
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
                if (m_MotionCard.m_CardName == "DMC" )  //3000系列脉冲卡
                {
                    nRet = LTDMC.dmc_set_position((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, (int)(PosMm / m_Scale)); //设置指定轴的当前 指令位置值
                    nRet = LTDMC.dmc_set_encoder((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, (int)(PosMm / m_Scale));  //设置指定轴的当前 反馈位置值
                }
                else if (m_MotionCard.m_CardName =="DMCE") //5000系列脉冲卡，总线卡
                {
                    nRet = LTDMC.dmc_set_position_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, (int)(PosMm / m_Scale)); //设置指定轴的当前 指令位置值
                    nRet = LTDMC.dmc_set_encoder_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, (int)(PosMm / m_Scale));  //设置指定轴的当前 反馈位置值
                }
            }
            catch
            {
                return false;
            }
            return nRet == 0;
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
                if (m_AxisType == 1)   //闭环
                {
                    //获取轴的反馈脉冲 当前位置(编码器反馈)
                    nRet = LTDMC.dmc_get_encoder_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID,ref PosPulse);
                    m_NowPosMm = PosPulse / m_Scale;
                }
                else if(m_AxisType == 0)  //开环
                {
                    //获取轴的指令脉冲 当前位置(步进轴)
                    nRet = LTDMC.dmc_get_position_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID,ref PosPulse);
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
            //double PosPulse = 0;
            //try
            //{
            //    if (m_MotionCard.m_CardName == "DCM")  //3000系列脉冲卡
            //    {
            //        PosPulse = LTDMC.dmc_get_target_position((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);
            //    }
            //    else if (m_MotionCard.m_CardName == "DCME")  
            //    {
            //        nRet = LTDMC.dmc_get_target_position_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID,ref PosPulse);
            //    }
            //}
            //catch
            //{
            //    return 0;
            //}
            //m_TarPosMm = PosPulse / m_Scale;
            return m_TarPosMm;
        }

        /// <summary>
        /// 停止
        /// </summary>
        /// <returns></returns>
        public override bool StopMove()
        {
            try
            {
                //清除信号
                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;

                ushort stop_mode = 0; //制动方式，0：减速停止，1：紧急停止
                //清除指定轴的停止原因
                nRet = LTDMC.dmc_clear_stop_reason((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);

                nRet = LTDMC.dmc_set_dec_stop_time((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, 0.1);//设置减速停止时间
                nRet = LTDMC.dmc_stop((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, stop_mode);
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        /// <summary>
        /// 急停
        /// </summary>
        /// <returns></returns>
        public override bool EMGStop()
        {
            try
            {
                ushort stop_mode = 1; //制动方式，0：减速停止，1：紧急停止
                nRet = LTDMC.dmc_stop((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, stop_mode);
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        /// <summary>
        /// 伺服 使能
        /// </summary>
        /// <returns></returns>
        public override bool ServoOn()
        {
            try
            {
                nRet = LTDMC.nmc_set_axis_enable((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        /// <summary>
        /// 伺服 掉使能
        /// </summary>
        /// <returns></returns>
        public override bool ServoOff()
        {
            try
            {
                nRet = LTDMC.nmc_set_axis_disable((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }


        /// <summary>
        /// 读取使能状态 0：使能状态  1：失能状态 
        /// </summary>
        /// <returns></returns>
        public bool IsServoOn()
        {
            try
            {
                nRet = LTDMC.nmc_get_axis_state_machine((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, ref m_StateMachine);
            }
            catch
            {
                return false;
            }
            return nRet == 0 && m_StateMachine == (int)LTDMC.Axis_StateMachine.OP_ENABLE;
        }

        /// <summary>
        /// 设置绝对值伺服 零点位置
        /// </summary>
        /// <returns></returns>
        public bool SetHomePos()
        {
            try
            {
                //设置目标位置
                m_TarPosMm = 0;

                //清除信号
                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;

                ushort homeMode = 0;
                double Low_Vel = 0;
                double High_Vel = 0;
                double Tacc = 0;
                double Tdec = 0;
                double offsetpos = 0;
                nRet = LTDMC.nmc_get_home_profile((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, ref homeMode, ref Low_Vel, ref High_Vel, ref Tacc, ref Tdec, ref offsetpos);
                m_HomeMode = homeMode;
                m_HomeAccTime = Tacc;
                m_HomeDecTime = Tdec;

                double HomeLowVel = m_HomeLowSpeed * m_Scale;
                double HomeHighVel = m_HomeHighSpeed * m_Scale;
                UInt16 CardNo = (UInt16)m_MotionCard.m_CardId;    //卡号
                UInt16 Axis = (UInt16)m_AxisID;                   //轴号
                double HomeOfffset = - m_HomeOffset * m_Scale;
                nRet = LTDMC.nmc_set_home_profile((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, 35, HomeLowVel, HomeHighVel, m_HomeAccTime, m_HomeDecTime, HomeOfffset);   //模式设置为35，然后执行回零
                nRet = LTDMC.nmc_home_move((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);//启动回零
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        /// <summary>
        /// 回零
        /// </summary>
        /// <returns></returns>
        public override bool HomeMove()
        {
            try
            {
                //设置目标位置
                m_TarPosMm = 0;

                //清除信号
                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;

                ushort homeMode = 0;
                double Low_Vel = 0;
                double High_Vel = 0;
                double Tacc = 0;
                double Tdec = 0;
                double offsetpos = 0;
                //nRet = LTDMC.nmc_get_home_profile((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, ref homeMode, ref Low_Vel, ref High_Vel, ref Tacc, ref Tdec, ref offsetpos);
                //m_HomeMode = homeMode;
                m_HomeAccTime = 0.5;
                m_HomeDecTime = 0.5;

                double HomeLowVel = m_HomeLowSpeed * m_Scale;
                double HomeHighVel = m_HomeHighSpeed * m_Scale;
                UInt16 CardNo = (UInt16)m_MotionCard.m_CardId;  //卡号
                UInt16 Axis = (UInt16)m_AxisID;                   //轴号
                double HomeOfffset = - m_HomeOffset * m_Scale;
                nRet = LTDMC.dmc_clear_stop_reason((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);  //先清除停止原因，运动完成以后才能获取到正确的数据
                nRet = LTDMC.nmc_set_home_profile((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, (UInt16)m_HomeMode, HomeLowVel, HomeHighVel, m_HomeAccTime , m_HomeDecTime, HomeOfffset);
                nRet = LTDMC.nmc_home_move((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);//启动回零
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        /// <summary>
        /// 获取回零参数，存储到 系统变量中
        /// </summary>
        /// <returns></returns>
        public bool GetHomeParaFromCard()
        {
            try
            {
                ushort homeMode = 0;
                double Low_Vel = 0;
                double High_Vel = 0;
                double Tacc = 0;
                double Tdec = 0;
                double offsetpos = 0;
                nRet = LTDMC.nmc_get_home_profile((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, ref homeMode, ref Low_Vel, ref High_Vel,ref Tacc, ref Tdec, ref offsetpos);
                m_HomeMode = homeMode;
                m_HomeAccTime = Tacc;
                m_HomeDecTime = Tdec;
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        //在非主线程中使用
        public bool CheckDone()
        {
            short ret = -1;
            Int32 StopReason = -1;
            try
            {
                ret = LTDMC.dmc_check_done((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);   //读取运动状态    返回值为1 表示运动完成
                LTDMC.dmc_get_stop_reason((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, ref StopReason);
            }
            catch
            {
                return false;
            }
            return ret == 1 && StopReason == (int)LTDMC.StopReason.NormalStop;
        }

        //在非主线程中使用
        public bool CheckInTarPos()
        {
            double CurrentPosPulse = 0;
            short ret;
            Int32 StopReason = -1;
            try
            {
                if (m_AxisType == 1)   //闭环
                {
                    //获取轴的反馈脉冲 当前位置(编码器反馈)
                    nRet = LTDMC.dmc_get_encoder_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, ref CurrentPosPulse);
                    m_NowPosMm = CurrentPosPulse / m_Scale;
                }
                else if (m_AxisType == 0)  //开环
                {
                    //获取轴的指令脉冲 当前位置(步进轴)
                    nRet = LTDMC.dmc_get_position_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, ref CurrentPosPulse);
                    m_NowPosMm = CurrentPosPulse / m_Scale;
                }
                ret = LTDMC.dmc_check_done((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);   //读取运动状态    返回值为1 表示运动完成
                LTDMC.dmc_get_stop_reason((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, ref StopReason);
            }
            catch
            {
                return false;
            }
            return Math.Abs(m_NowPosMm - m_TarPosMm) <= m_AllowDeviation && ret == 1 && StopReason == (int)LTDMC.StopReason.NormalStop;
        }

        /// <summary>
        /// state 回零执行状态，1：回零完成，0：回零未完成
        /// </summary>
        /// <returns></returns>
        public bool CheckHomeDone()
        {
            short ret = -1;
            UInt16 TemState = 0;
            try
            {
                ret = LTDMC.dmc_check_done((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);                      //读取运动状态    返回值为1 表示运动完成
                nRet = LTDMC.dmc_get_home_result((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, ref TemState);  //读取回零执行状态     TemState=1 表示回零完成
            }
            catch
            {
                return false;
            }
            return ret == 1 && (nRet == 0 && TemState == 1);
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
                IOstatus = LTDMC.dmc_axis_io_status((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);
                ALM = ((IOstatus >> 0) & 00000001) == 1 ? true : false;    // 不报警 为false ，报警为 true   1：表示伺服报警信号 ALM 为 ON； 0： OFF
                PEL = ((IOstatus >> 1) & 00000001) == 1 ? true : false;    // 常态为false                    1：表示正硬限位信号 +EL 为 ON； 0： OFF
                NEL = ((IOstatus >> 2) & 00000001) == 1 ? true : false;    // 常态为false                    1：表示负硬限位信号–EL 为 ON； 0：OFF
                EMG = ((IOstatus >> 3) & 00000001) == 1 ? true : false;    // 常态为false ，不用             1：表示急停信号 EMG 为 ON； 0：OFF
                ORG = ((IOstatus >> 4) & 00000001) == 1 ? true : false;    // 常态为false                    1：表示原点信号 ORG 为 ON； 0： OFF
                SPEL = ((IOstatus >> 6) & 00000001) == 1 ? true : false;   // 常态为false                    1：表示正软限位信号+SL 为 ON； 0： OFF
                SNEL = ((IOstatus >> 7) & 00000001) == 1 ? true : false;   // 常态为false                    1：表示负软件限位信号-SL 为 ON； 0： OFF
                //其他位保留

                nRet = LTDMC.nmc_get_axis_state_machine((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, ref m_StateMachine);
                SVON = m_StateMachine == (int)LTDMC.Axis_StateMachine.OP_ENABLE ? true : false;  
            }
            catch
            {
                return false;
            }
            return nRet == 0;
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
                //停止原因
                nRet = LTDMC.dmc_get_stop_reason((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, ref StopReason);
                //综合得出：正常停止信号
                m_bNormalStop = (m_bStop && StopReason == (int)LTDMC.StopReason.NormalStop) ? true : false;
            }
            catch
            {
                m_bStop = false;
                m_bNormalStop = false;
            }

            if (Math.Abs(m_NowPosMm - m_TarPosMm) <= m_AllowDeviation && m_bNormalStop && m_bHomeDone && SVON)
            {
                m_bInTarPos = true;
            }
            else
            {
                m_bInTarPos = false;
            }

            if (Math.Abs(m_NowPosMm - 0) <= m_AllowDeviation && m_bNormalStop && m_bHomeDone && SVON )
            {
                m_bInZeroPos = true;
            }
            else
            {
                m_bInZeroPos = false;
            }
            return nRet == 0;
        }

        public bool GetAxisStop()
        {
            int nRet = -1;
            try
            {
                //返回值为1：停止中 ， 0：运动中 
                nRet = LTDMC.dmc_check_done((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);
            }
            catch
            {
                nRet = -1;
            }
            return nRet == 1;
        }

        public ushort GetAxisStateMachine()
        {
            try
            {
                short ret = LTDMC.nmc_get_axis_state_machine((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, ref m_StateMachine);
                return m_StateMachine;
            }
            catch
            {
                return (ushort)LTDMC.Axis_StateMachine.FAULT;
            }
        }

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
            else if (SPEL != OldSPEL)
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
                UInt16 enable = 0;                               //软限位使能： 0 禁止  1使能
                UInt16 source_sel = 0;                           //计数器选择，0：指令位置计数器，1：编码器计数器
                UInt16 SL_action = 1;                            //限位停止方式，0：减速停止，1：立即停止
                Int32 N_limit = (Int32)(m_SNELPos * m_Scale);    //负限位  pulse
                Int32 P_limit = (Int32)(m_SPELPos * m_Scale);    //正限位  pulse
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
                UInt16 source_sel = 0;                   //计数器选择，0：指令位置计数器，1：编码器计数器
                UInt16 SL_action = 1;                    //限位停止方式，0：减速停止，1：立即停止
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
        /// 设置脉冲当量（需在轴未使能的状态下设置）
        /// </summary>
        /// <param name="equiv"></param>
        /// <returns></returns>

        public bool SetEquiv(double equiv)
        {
            try
            {
                LTDMC.dmc_set_equiv((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, equiv);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool ClearAxisErr()
        {
            short res = -1;
            try
            {
                res = LTDMC.nmc_clear_axis_errcode((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID);//清除轴错误
                return res ==0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 在线变位
        /// </summary>
        /// <param name="dNewPos">新位置</param>
        /// <returns></returns>
        public bool MoveToNewTargetPos(double dNewPos)
        {
            short res = -1;
            try
            {
                //更新目标位置
                m_TarPosMm = dNewPos;
                //清除信号
                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;

                //res = LTDMC.dmc_reset_target_position_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, dNewPos * m_Scale); //在线变位

                res = LTDMC.dmc_update_target_position_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, dNewPos * m_Scale); //强制变位

                return res == 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 在线变速
        /// </summary>
        /// <param name="dNewVel">新的速度</param>
        /// <param name="dTAccDec">新的位置</param>
        /// <returns></returns>
        public bool ChangeNewVel(double dNewVel, double dTAccDec)
        {
            short res = -1;
            try
            {
                res = LTDMC.dmc_change_speed_unit((UInt16)m_MotionCard.m_CardId, (UInt16)m_AxisID, dNewVel * m_Scale, dTAccDec); //在线变速
                return res == 0;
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
            try
            {
                m_AllowDeviation = IniOperate.Read_double(m_strName, "AllowDeviation", strpath);
                m_AutoRunSpeed = IniOperate.Read_double(m_strName, "AutoRunSpeed", strpath);
                m_ManualRunSpeed = IniOperate.Read_double(m_strName, "ManualRunSpeed", strpath);
                m_AccTime = IniOperate.Read_double(m_strName, "AccTime", strpath);
                m_DecTime = IniOperate.Read_double(m_strName, "DecTime", strpath);
                m_HomeOffset = IniOperate.Read_double(m_strName, "HomeOffset", strpath);
                m_SPELPos = IniOperate.Read_double(m_strName, "m_SPELPos", strpath);
                m_SNELPos = IniOperate.Read_double(m_strName, "m_SNELPos", strpath);
                m_HomeHighSpeed = IniOperate.Read_double(m_strName, "m_HomeHighSpeed", strpath);
                m_HomeLowSpeed = IniOperate.Read_double(m_strName, "m_HomeLowSpeed", strpath);

                m_SpeedScale = IniOperate.Read_double(m_strName, "m_SpeedScale", strpath);

                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 保存轴参数
        /// </summary>
        /// <param name="strpath"></param>
        /// <returns></returns>
        public override bool WritePara(string strpath)
        {
            IniOperate.Write(m_strName, "AllowDeviation", m_AllowDeviation.ToString(), strpath);
            IniOperate.Write(m_strName, "AutoRunSpeed", m_AutoRunSpeed.ToString(), strpath);
            IniOperate.Write(m_strName, "ManualRunSpeed", m_ManualRunSpeed.ToString(), strpath);
            IniOperate.Write(m_strName, "AccTime", m_AccTime.ToString(), strpath);
            IniOperate.Write(m_strName, "DecTime", m_DecTime.ToString(), strpath);
            IniOperate.Write(m_strName, "HomeOffset", m_HomeOffset.ToString(), strpath);
            IniOperate.Write(m_strName, "m_SPELPos", m_SPELPos.ToString(), strpath);
            IniOperate.Write(m_strName, "m_SNELPos", m_SNELPos.ToString(), strpath);
            IniOperate.Write(m_strName, "m_HomeHighSpeed", m_HomeHighSpeed.ToString(), strpath);
            IniOperate.Write(m_strName, "m_HomeLowSpeed", m_HomeLowSpeed.ToString(), strpath);

            IniOperate.Write(m_strName, "m_SpeedScale", m_SpeedScale.ToString(), strpath);

            ////写入回零模式
            //IniOperate.Write(m_strName, "m_HomeMode", m_HomeMode.ToString(), strpath);
            return true;
        }
    }

    /// <summary>
    /// 本地输入点
    /// </summary>
    public class DmcInput : IInput
    {
        private static DmcECard m_MotionCard = new DmcECard();
        public int m_nIOBit = 0;
        public DmcInput()
            : base()
        {

        }

        public DmcInput(DmcECard MotionCard, int chanel)
        {
            m_MotionCard = MotionCard;
            m_nIOBit = chanel;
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

    /// <summary>
    /// 扩展模块的输入点
    /// </summary>
    public class DmcEInput : IInput
    {
        private static DmcECard m_MotionCard = new DmcECard();
        //EtherCat 从站节点号（1032）
        public ushort m_NoteID = 0;
        //通道号，一般为 2 (demo中为2)
        private ushort m_nChanel = 0;

        //端口号 
        public ushort m_PortID = 0;
        //
        public int m_nIOBit = 0;

        public DmcEInput()
            : base()
        {

        }

        /// <summary>
        /// 构造函数 
        /// </summary>
        /// <param name="MotionCard">卡</param>
        /// <param name="chanel"> 通道号 为2 </param>
        /// <param name="nodenum">节点</param>
        /// <param name="portnum">端口</param>
        /// <param name="IoBit"> 位号</param>
        public DmcEInput(DmcECard MotionCard, ushort chanel, ushort nodenum, ushort portnum, ushort IoBit)
        {
            m_MotionCard = MotionCard;
            m_nChanel = chanel;
            m_NoteID = nodenum;
            m_PortID = portnum;
            m_nIOBit = IoBit;
        }

        /// <summary>
        /// 读取单通道参数
        /// </summary>
        /// <returns></returns>
        public override int ReadInput()
        {
            int ret = -1;
            ushort iovalue = 0;
            try
            {
                ushort index = Convert.ToUInt16((ushort)m_nIOBit + m_PortID * 32);
                ret = LTDMC.nmc_read_inbit_extern((ushort)m_MotionCard.m_CardId, m_nChanel, m_NoteID, (ushort)m_nIOBit,ref iovalue);
                if (iovalue == 1)
                {
                    ret = 0;
                }
                else if (iovalue == 0)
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

    /// <summary>
    /// 本地 输出点
    /// </summary>
    public class DmcOutput : IOutput
    {
        private static DmcECard m_MotionCard = new DmcECard();
        public int m_nIOBit = 0;

        public DmcOutput()
            : base()
        {

        }

        public DmcOutput(DmcECard MotionCard, int chanel)
        {
            m_MotionCard = MotionCard;
            m_nIOBit = chanel;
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

    /// <summary>
    /// 扩展模块的输出点
    /// </summary>
    public class DmcEOutput : IOutput
    {
        private static DmcECard m_MotionCard = new DmcECard();
        //EtherCat 从站节点号 （1032）
        public ushort m_NoteID = 0;
        //通道号，一般为 2 (demo中为2)
        private ushort m_Chanel = 0;
        //端口号 
        public ushort m_PortID = 0;
        //位
        public int m_nIOBit = 0;

        public DmcEOutput()
            : base()
        {

        }

        public DmcEOutput(DmcECard MotionCard, ushort chanel, ushort nodenum, ushort portnum, ushort IoBit)
        {
            m_MotionCard = MotionCard;
            m_Chanel = chanel;
            m_NoteID = nodenum;
            m_PortID = portnum;
            m_nIOBit = IoBit;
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
                ushort index = Convert.ToUInt16((ushort)m_nIOBit + m_PortID * 32);
                ret = LTDMC.nmc_write_outbit_extern((ushort)m_MotionCard.m_CardId, m_Chanel, m_NoteID, index, OuputOn);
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
                ushort index = Convert.ToUInt16((ushort)m_nIOBit + m_PortID * 32);
                ret = LTDMC.nmc_write_outbit_extern((ushort)m_MotionCard.m_CardId, m_Chanel, m_NoteID, index, OuputOff);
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
            ushort iovalue = 0;
            try
            {
                ushort index = Convert.ToUInt16((ushort)m_nIOBit + m_PortID * 32);
                ret = LTDMC.nmc_read_outbit_extern((ushort)m_MotionCard.m_CardId, (ushort)m_Chanel, m_NoteID, index, ref iovalue);
                if (iovalue == 1)
                {
                    ret = 0;
                }
                else if (iovalue == 0)
                {
                    ret = 1;
                }
                return ret;
            }
            catch { return -1; }
        }

    }

    /// <summary>
    /// 比较触发
    /// </summary>
    public class DmcETrig : ITrig
    {
        private DmcECard m_MotionCard = new DmcECard();

        private ushort m_hcmp = 0;          //高速比较器，取值范围：0~5（对应硬件 OUT2~OUT7 端口）
        private ushort m_Axis = 0;          //辅助编码器通道号 0-1
        private ushort m_Cmp_source = 1;    //比较位置源，固定值 1：辅助编码器计数器
        private ushort m_Cmp_logic = 0;     //有效电平：0：低电平，1：高电平
        private ushort m_Time = 1000;         //脉冲宽度(单位us),只有比较模式为 4 或 5 时起作用 (只对队列和线性比较模式起作用)

        short nRet = -1;

        public DmcETrig()
            : base()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="MotionCard"></param>
        /// <param name="chanel">高速比较 硬件输出通道0，1，2，3，4，5</param>
        /// <param name="Myaxis">0：:辅助编码器通道0，1：辅助编码器通道1</param>
        /// <param name="CmpSource">//固定值 1：辅助编码器计数器</param>
        /// <param name="CmpLogic">低电平有效</param>
        /// <param name="Time">通道打开持续时间</param>
        public DmcETrig(DmcECard MotionCard, ushort chanel,ushort Myaxis, ushort CmpSource, ushort CmpLogic, ushort Time)
        {
            m_MotionCard = MotionCard;
            m_hcmp = chanel;
            m_Axis = Myaxis;
            m_Cmp_source = CmpSource;   //固定值 1：辅助编码器计数器
            m_Cmp_logic = CmpLogic;     //低电平有效
            m_Time = Time;
        }

        /// <summary>
        /// 手动触发(先关闭比较功能，然后再手动触发)
        /// </summary>
        public override void ManualTriger()
        {
            try
            {
                UInt16 Trig_OutOn = 1;         //写入信号，执行触发

                //设置比较模式
                nRet = LTDMC.dmc_hcmp_set_mode((UInt16)m_MotionCard.m_CardId, m_hcmp, (ushort)LTDMC.Mycmp_mode.CmpMode_Disable);
                //配置比较器
                nRet = LTDMC.dmc_hcmp_set_config((UInt16)m_MotionCard.m_CardId, m_hcmp, m_Axis, m_Cmp_source, m_Cmp_logic, m_Time);

                //控制指定 CMP 端口的输出(该函数只在 CMP 禁止功能的状态下起作用，输出会自动关闭)
                nRet = LTDMC.dmc_write_cmp_pin((UInt16)m_MotionCard.m_CardId, m_hcmp, 0);
                //Thread.Sleep(50);
                //ret = LTDMC.dmc_write_cmp_pin((UInt16)m_MotionCard.m_CardId, m_nChanel, Trig_Outff);

                return;
            }
            catch
            {
                return;
            }
        }

        /// <summary>
        /// 关闭比较功能
        /// </summary>
        public void DisableCmpTrig()
        {
            try
            {
                //先清除 比较点
                nRet = LTDMC.dmc_hcmp_clear_points((UInt16)m_MotionCard.m_CardId, m_hcmp);//清除已添加的所有高速位置比较点
                //关闭触发模式
                nRet = LTDMC.dmc_hcmp_set_mode((UInt16)m_MotionCard.m_CardId, m_hcmp, (ushort)LTDMC.Mycmp_mode.CmpMode_Disable);
            }
            catch
            {

            }
        }

        /// <summary>
        /// 设置单点比较触发
        /// </summary>
        /// <param name="CmpPos"></param>
        /// <param name="TimeUs">  脉冲宽度（单位us）注意：time 参数（脉冲宽度）只对队列和线性比较模式起作用 </param>
        /// <returns></returns>
        public bool SetTrigSingle(Int32 CmpPos)
        {
            try
            {
                //int currentPos = -1;
                //nRet = LTDMC.dmc_set_extra_encoder((UInt16)m_MotionCard.m_CardId, m_hcmp, 0);     //在轴零点位置清零，测试使用
                //nRet = LTDMC.dmc_get_extra_encoder((UInt16)m_MotionCard.m_CardId, m_hcmp, ref currentPos);

                //设置比较模式
                nRet = LTDMC.dmc_hcmp_set_mode((UInt16)m_MotionCard.m_CardId, m_hcmp, (ushort)LTDMC.Mycmp_mode.CmpMode_GreaterThan);
                //配置比较器
                nRet = LTDMC.dmc_hcmp_set_config((UInt16)m_MotionCard.m_CardId, m_hcmp, m_Axis, m_Cmp_source, m_Cmp_logic, m_Time);
                //设置单点位置比较触发(先清除之前点，然后设置新点)
                nRet = LTDMC.dmc_hcmp_clear_points((UInt16)m_MotionCard.m_CardId, m_hcmp);
                //添加单点
                nRet = LTDMC.dmc_hcmp_add_point((UInt16)m_MotionCard.m_CardId, m_hcmp, CmpPos);
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        /// <summary>
        /// 设置“表格(队列)比较触发”的触发比较通道，位置，数量
        /// </summary>
        /// <param name="TCmpCh"></param>
        /// <param name="PosArray">比较位置</param>
        /// <param name="TimeUs">  脉冲宽度（单位us）注意：time 参数（脉冲宽度）只对队列和线性比较模式起作用 </param>
        /// <returns></returns>
        public bool SetTrigerQueue(Int32[] PosArray)
        {   
            try
            {
                //先清除 比较点位置
                nRet = LTDMC.dmc_hcmp_clear_points((UInt16)m_MotionCard.m_CardId, m_hcmp);
                //设置比较模式
                nRet = LTDMC.dmc_hcmp_set_mode((UInt16)m_MotionCard.m_CardId, m_hcmp, (ushort)LTDMC.Mycmp_mode.CmpMode_Queue);
                //配置比较器
                nRet = LTDMC.dmc_hcmp_set_config((UInt16)m_MotionCard.m_CardId, m_hcmp, m_Axis, m_Cmp_source, 0, m_Time);
                //添加 比较点位置
                for (int i = 0; i <= PosArray.Length - 1; i++)
                {
                    LTDMC.dmc_hcmp_add_point((UInt16)m_MotionCard.m_CardId, m_hcmp, PosArray[i]);
                }
            }
            catch
            {
                return false;
            }
            return nRet == 0; 
        }

        /// <summary>
        /// 设置“线性比较触发”的触发比较通道，开始点，触发次数，间隔
        /// </summary>
        /// <param name="LCmpCh"></param>
        /// <param name="StartPoint"></param>
        /// <param name="RepeatTimes"></param>
        /// <param name="Interval"></param>
        /// <returns></returns>
        public bool SetTrigerLine(Int32 StartPoint, Int32 RepeatTimes, Int32 Interval)
        {
            try
            {
                //int currentPos = -1;
                //nRet = LTDMC.dmc_set_extra_encoder((UInt16)m_MotionCard.m_CardId, m_hcmp, 0);     //在轴零点位置清零，测试使用
                //nRet = LTDMC.dmc_get_extra_encoder((UInt16)m_MotionCard.m_CardId, m_hcmp, ref currentPos);

                //先清除 比较点位置
                nRet = LTDMC.dmc_hcmp_clear_points((UInt16)m_MotionCard.m_CardId, m_hcmp);

                //设置比较模式
                nRet = LTDMC.dmc_hcmp_set_mode((UInt16)m_MotionCard.m_CardId, (UInt16)m_hcmp, (ushort)LTDMC.Mycmp_mode.CmpMode_Line);
                //配置比较器
                nRet = LTDMC.dmc_hcmp_set_config((UInt16)m_MotionCard.m_CardId, (UInt16)m_hcmp, m_Axis, m_Cmp_source, m_Cmp_logic, m_Time);
                //添加起始点
                nRet = LTDMC.dmc_hcmp_add_point((UInt16)m_MotionCard.m_CardId, (UInt16)m_hcmp, StartPoint);
                //设置高速比较 "线性模式"参数
                nRet = LTDMC.dmc_hcmp_set_liner((UInt16)m_MotionCard.m_CardId, (UInt16)m_hcmp, Interval, RepeatTimes);
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        /// <summary>
        /// 获取触发次数
        /// </summary>
        /// <param name="trgCnt"></param>
        /// <returns></returns>
        public override bool GetTrigerCnt(ref Int32 trgCnt)
        {
            try
            {
                int remain_Points = 0, current_Point = 0, runned_Points = 0;
                //未查到获取触发此时
                nRet = LTDMC.dmc_hcmp_get_current_state((UInt16)m_MotionCard.m_CardId, (UInt16)m_hcmp, ref remain_Points, ref current_Point,ref runned_Points);
                trgCnt = runned_Points;
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        /// <summary>
        /// 设置辅助反馈编码器的数值
        /// </summary>
        /// <param name="ExtraEncoder"></param>
        /// <returns></returns>
        public bool SetExtraEncoder(int ExtraEncoder)
        {
            try
            {
                nRet = LTDMC.dmc_set_extra_encoder((UInt16)m_MotionCard.m_CardId, (UInt16)m_Axis, ExtraEncoder);
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        public bool GetExtraEncoder(ref Int32 ExtraEncoder)
        {
            try
            {
                nRet = LTDMC.dmc_get_extra_encoder((UInt16)m_MotionCard.m_CardId, (UInt16)m_Axis, ref ExtraEncoder);
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }

        /// <summary>
        /// 复位触发计数
        /// </summary>
        /// <param name="boardID">卡号</param>
        /// <param name="ch">触发输出通道</param>
        /// <returns></returns>
        public override bool ResetTrigerCnt()
        {
            try
            {
                //未查到获取触发此时
            }
            catch
            {
                return false;
            }
            return nRet == 0;
        }
    }

    public class DmcEBufferMove : IBufferMove
    {
        private DmcECard m_MotionCard = new DmcECard();
        private IntPtr m_GpHand = IntPtr.Zero;
        private Int32[] m_AxisIDArr;
        private uint m_MotionAxisCount = 0;

        public DmcEBufferMove()
            : base()
        {
        }

        public DmcEBufferMove(DmcECard MotionCard, int nID)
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

    public class PVTEMove
    {
        private DmcECard m_MotionCard = new DmcECard();
        public PVTEMove(DmcECard MotionCard)
        {
            m_MotionCard = MotionCard;

        }
        public PVTEMove()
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
                    RelTarPos[i] = pPos[i - 1] - PosPulse;
                    RelPTime[i] = pTime[i - 1];
                }

                ret = LTDMC.dmc_PvtsTable((ushort)m_MotionCard.m_CardId, AxisID, (uint)RelTarPos.Length, RelPTime, RelTarPos, velBegin, velEnd);
                return ret == 0;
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

    public class MEMove
    {
        private static DmcECard m_MotionCard = new DmcECard();
        public MEMove()
            : base()
        {

        }
        public MEMove(DmcECard MotionCard)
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


