using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YKCat2;
using MotionCardDll;
using AttachMachine;
using System.Threading;

namespace MotionCardDll.YK
{
   public  class YKCard: IMotionCard
    {
       public bool m_bInitOK = false;                  //初始化成功 标志位
       public UInt32 axis_num = 0;
       public int  AppHeartTimeout=1000;               //软件心跳超时 

        public YKCard()
           : base()
        {
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="TotalAxisNum">总轴数</param>
        public YKCard(Int32 TotalAxisNum)
        {
            m_TotalAxisNum = TotalAxisNum;
        }
        /// <summary>
        /// 退出系统调用
        /// </summary>
        public void UnloadYKM()
        {
            if(m_bInitOK==true)
            ProCon.YKM_UnloadLib();
        }
        
        //库加载
        public override bool MotionCardInitial(string strPath)
        {
            try
            {
                RetCode result;
                //初始化函数，所有函数使用前必须要先初始化一次
                result = ProCon.YKM_LoadLib();
                if (result != RetCode.RET_OK)//加载出错
                {
                    m_bInitOK = false;
                    return false;
                }
                //启动日志
                bool bUseLog = false;
                if (bUseLog)
                {
                    result = ProCon.YKM_SetLogLevel(1);
                    Byte[] filename = System.Text.Encoding.Default.GetBytes(strPath);
                    result = ProCon.YKM_SetLogFile(filename);
                }
                //或者总线配置信息
                YKM_SysConfig config = new YKM_SysConfig();
                ProCon.YKM_GetSysConfig(out config);
                axis_num = config.config_axis_num;
                if (m_TotalAxisNum == axis_num)
                {
                    m_bInitOK = true;
                }
                return m_bInitOK;
            }
            catch (Exception ex)
            {

                return false;
            }
   
        }

        /// <summary>
        /// 按照字节读数字输出
        /// </summary>
        /// <param name="byteindex">字节</param>
        /// <param name="DoValue">值</param>
        /// <returns></returns>
        public bool YKReadD0(uint byteindex,out byte DoValue)
        {
            DoValue = 0;
            RetCode result;
            bool ret = true;
            try
            {
                result = ProCon.YKM_ReadDigitalOutputByte(byteindex, out DoValue);
                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;
            }
            catch 
            {
                return false;
            }      
        }
        /// <summary>
        /// 按字节读数字输入
        /// </summary>
        /// <returns></returns>
        public bool YKReadDI(uint byteindex, out byte DiValue)
        {
            DiValue = 0;
            RetCode result;
            bool ret = true;
            try
            {
                result = ProCon.YKM_ReadDigitalInputByte(byteindex, out DiValue);
                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;
            }
            catch
            {
                return false;
            }



        }
        /// <summary>
        /// 按字节写数字输出
        /// </summary>
        /// <param name="byteindex"></param>
        /// <param name="DoValue"></param>
        /// <returns></returns>
        public bool YkWriteDO(uint byteindex,  byte DoValue)
        {
            RetCode result;
            bool ret = true;
            try
            {
                result = ProCon.YKM_WriteDigitalOutputByte(byteindex, DoValue);
                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="byteindex"></param>
        /// <param name="DoValue"></param>
        /// <returns></returns>
        public bool YkWriteDOMask(uint byteindex, byte Mask, byte DoValue)
        {
            RetCode result;
            bool ret = true;
            try
            {
                result = ProCon.YKM_WriteDigitalOutputMask(byteindex, Mask, DoValue);
                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// /设置应用程序心跳超时时间
		/// 可用于上位机异常关闭时自动停止轴运动及输出
        /// </summary>
        /// <returns></returns>
        public bool SetHeartTimeout(int Timeout)
        {
            try
            {
                AppHeartTimeout = Timeout;
                RetCode result;
                result = ProCon.YKM_SetAppTimeout((uint)AppHeartTimeout);
                if (result != RetCode.RET_OK)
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
        /// <summary>
        /// 冷复位，此动作会重启实时系统和Runtime
        /// </summary>
        /// <returns></returns>
        public bool ColdReset()
        {
            try
            {
                RetCode result;
                result = ProCon.YKM_ColdReset();
                if (result != RetCode.RET_OK)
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
        /// <summary>
        ///  热复位节点A。复位runtime，轴运动停止，关输出。
        /// </summary>
        /// <returns></returns>
        public bool WarmReset()
        {
            try
            {
                RetCode result;
                result = ProCon.YKM_WarmReset();
                if (result != RetCode.RET_OK)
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
        /// <summary>
        /// 写PDO数据
        /// </summary>
        /// <param name="uIndex"></param>
        /// <param name="gIndex"></param>
        /// <param name="ptr"></param>
        /// <param name="len"></param>
        /// <returns></returns>
        public bool WritePDOData(UInt32 uIndex, UInt32 gIndex, UInt16[] ptr, UInt32 len)
        {
            try
            {
                RetCode result;
                result = ProCon.YKM_WritePDO( uIndex,  gIndex,  ptr,  len);
                if (result != RetCode.RET_OK)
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
        /// <summary>
        /// 读取PDO数据
        /// </summary>
        /// <param name="uIndex"></param>
        /// <param name="gIndex"></param>
        /// <param name="ptr"></param>
        /// <param name="len"></param>
        /// <returns></returns>
        public bool ReadPDOData(UInt32 uIndex, UInt32 gIndex, UInt16[] ptr, UInt32 len)
        {
             try
                {
                    RetCode result;
                    result = ProCon.YKM_ReadPDO(uIndex, gIndex, ptr, len);
                    if (result != RetCode.RET_OK)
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

    }
    public class YKAxis : IAxis
    {


        public  TimeDelay AxisInPosAlarmTime = new TimeDelay();  //轴到位报警
        //轴移动类型
        public enum MovStyle
        { 
        
            LeftOrRight=0,
            UpOrDown=1,
            Rotate=2

        }
        public MovStyle movStyle = 0;

        public bool NeedHome = true;
        public bool m_HomeNeedHm = false;         //标志位：是否需要HM模式回零
        /// <summary>
        /// 加速曲线
        /// </summary>
        public int MotionCureType { get; set; }
        /// <summary>
        /// 启动速度
        /// </summary>
        public double start_velocity { get; set; } = 0;
        /// <summary>
        /// 停止速度
        /// </summary>
        public double stop_velocity { get; set; } = 0;
        /// <summary>
        /// 最大速度
        /// </summary>
        public double max_velocity { get; set; } = 0;
        /// <summary>
        /// 最大加速度
        /// </summary>
        public double max_acceleration { get; set; } = 0;
        /// <summary>
        /// 最大变加速度
        /// </summary>
        public double max_jerk { get; set; }

        private static YKCard m_MotionCard = new YKCard();
        public YKAxis() : base()
        { }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="nAxisID">轴号，和从站顺序一致</param>
        /// <param name="strName">轴名</param>
        public YKAxis(int nAxisID,string strName)
        {
            m_AxisID = nAxisID;
            m_strName = strName;

        }
        /// <summary>
        /// 普通需要回零模式的轴的实例构造
        /// </summary>
        /// <param name="nAxisID"></param>
        /// <param name="strName"></param>
        /// <param name="_moveStyle"></param>
        /// <param name="_needHome"></param>
        public YKAxis(int nAxisID, string strName, MovStyle _moveStyle,bool _needHome)
        {
            m_AxisID = nAxisID;
            m_strName = strName;
            movStyle = _moveStyle;
            NeedHome = _needHome;

            if (!NeedHome)
            {
                m_bHomeDone = true;
            }

        }

        /// <summary>
        /// 针对需要HM回零模式的轴的实例构造--针对直线电机(限位+Z相回零)
        /// </summary>
        /// <param name="strName"></param>
        /// <param name="nAxisID"></param>
        /// <param name="needHMModel"></param>
        public YKAxis(string strName, int nAxisID, MovStyle _moveStyle, bool needHMModel = true)
        {
            m_AxisID = nAxisID;
            m_strName = strName;
            movStyle = _moveStyle;
            m_HomeNeedHm = needHMModel;
        }



        public bool SetManualPara()
        {

            try
            {
                RetCode result;
                bool ret = true;
                UInt32 axisid = (UInt32)m_AxisID;
                YKM_AxisProfile AxisPara;
                ProCon.YKM_GetAxisProfile(axisid, out AxisPara);
                AxisPara.curve_type = MotionCureType == 0 ? YKM_MotionCurveType.YKM_MOTION_CURVE_S7 : YKM_MotionCurveType.YKM_MOTION_CURVE_T7;
                AxisPara.max_acceleration = 100000;    //最大加速度100m/s2，类似10G）
                AxisPara.max_jerk = 1000000;
                AxisPara.start_velocity = 0;
                AxisPara.stop_velocity = 0;
                AxisPara.max_velocity = max_velocity;
                AxisPara.stop_dec_emg = 40000;    //急停减速度
                AxisPara.stop_dec_smooth = 20000;  //缓停减速度

                AxisPara.stop_dec_limitsoft = 40000;  //软限位有效的减速度
                AxisPara.stop_dec_dinput = 40000;    //停止信号有效的减速度
                AxisPara.stop_dec_jerk = 1000000;    //停止时的变加速度unit

                result = ProCon.YKM_SetAxisProfile(axisid, AxisPara);
                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;
            }
            catch
            {

                return false;
            }



        }

        /// <summary>
        /// 设置轴公共参数
        /// </summary>
        /// <returns></returns>
        public bool SetAxisPara()
        {
            try
            {
                RetCode result;
                bool ret = true;
                UInt32 axisid = (UInt32)m_AxisID;
                YKM_AxisProfile AxisPara ;
                ProCon.YKM_GetAxisProfile(axisid, out AxisPara);
                AxisPara.curve_type = MotionCureType==0 ? YKM_MotionCurveType.YKM_MOTION_CURVE_S7: YKM_MotionCurveType.YKM_MOTION_CURVE_T7;
                AxisPara.max_acceleration = 100000;    //最大加速度100m/s2，类似10G）
                AxisPara.max_jerk = 50000000;
                AxisPara.start_velocity = start_velocity;
                AxisPara.stop_velocity = stop_velocity;
                AxisPara.max_velocity = max_velocity;
                AxisPara.stop_dec_emg = 40000;    //急停减速度
                AxisPara.stop_dec_smooth = 20000;  //缓停减速度

                AxisPara.stop_dec_limitsoft = 40000;  //软限位有效的减速度
                AxisPara.stop_dec_dinput = 40000;    //停止信号有效的减速度
                AxisPara.stop_dec_jerk = 2000000;    //停止时的变加速度unit

                result = ProCon.YKM_SetAxisProfile(axisid, AxisPara);
                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;
            }
            catch
            {

                return false;
            }

        }
        /// <summary>
        /// 设置轴公共参数(回零公共参数)
        /// </summary>
        /// <returns></returns>
        public bool SetAxisHomePara()
        {
            try
            {
                RetCode result;
                bool ret = true;
                UInt32 axisid = (UInt32)m_AxisID;
                YKM_AxisProfile AxisPara = new YKM_AxisProfile();
                //ProCon.YKM_GetAxisProfile(axisid, out AxisPara);
                AxisPara.curve_type = YKM_MotionCurveType.YKM_MOTION_CURVE_S7;//MotionCureType == 0 ? YKM_MotionCurveType.YKM_MOTION_CURVE_S7 : YKM_MotionCurveType.YKM_MOTION_CURVE_T7
                AxisPara.max_acceleration = 100000;     //最大加速度100m/s2，类似10G）
                AxisPara.max_jerk = 1000000;   //变加速度
                AxisPara.start_velocity = 0;
                AxisPara.stop_velocity = 0;
                AxisPara.inp = 0.1;
                AxisPara.max_velocity = max_velocity;
                AxisPara.stop_dec_emg = 40000;    //急停减速度
                AxisPara.stop_dec_smooth = 20000;  //缓停减速度

                AxisPara.stop_dec_limitsoft = 100000;  //软限位有效的减速度
                AxisPara.stop_dec_dinput = 400000;     //停止信号有效的减速度
                AxisPara.stop_dec_jerk = 1000000;      //停止时的变加速度unit

                result = ProCon.YKM_SetAxisProfile(axisid, AxisPara);
                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;
            }
            catch
            {

                return false;
            }

        }

        public override bool SetParaToCard()
        {
            return true;
        }
        public override bool GetParaFromCard()
        {
            return true;
        }


     

        public bool CheckHomeDone()
        {
            try
            {
                RetCode result;
                UInt32 axisid = (UInt32)m_AxisID;

                YKM_AxisStatus sta;
                result = ProCon.YKM_ReadAxisInfo(axisid, out sta);
                m_bHomeDone = sta.IsHomed != 0 ? true : false;
                if (m_bHomeDone == true && m_HomeNeedHm)
                {
                    if (GetAxisMode() == 6)  //将HM模式修改为CSP模式
                    {
                        System.Threading.Thread.Sleep(500);
                        SetCSPMode();
                        System.Threading.Thread.Sleep(200);
                    }

                }
                return m_bHomeDone;
            }
            catch
            {
                return false;
            }
        }
        public bool SetHomeDone()
        {
            try
            {
                RetCode result;
                bool ret = true;
                UInt32 axisid = (UInt32)m_AxisID;
                result = ProCon.YKM_SetAxisHome(axisid);
                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;
            }
            catch
            {

                return false;
            }


        }

        public void SetHMMode()
        {
            try
            {
                RetCode result;
                UInt32 axisid = (UInt32)m_AxisID;
                result = ProCon.YKM_SetAxisMode(axisid, YKM_CIA402Mode.YKM_CIA402_MODE_HM);
            }
            catch (Exception ex)
            {


            }
        }
        public void SetCSPMode()
        {
            try
            {
                RetCode result;
                UInt32 axisid = (UInt32)m_AxisID;
                result = ProCon.YKM_SetAxisMode(axisid, YKM_CIA402Mode.YKM_CIA402_MODE_CSP);
            }
            catch (Exception ex)
            {


            }
        }
        public int GetAxisMode()
        {
            try
            {
                RetCode result;
                UInt32 axisid = (UInt32)m_AxisID;
                YKM_CIA402Mode mode = new YKM_CIA402Mode();
                result = ProCon.YKM_GetAxisMode(axisid, out mode);

                return (int)mode;
            }
            catch (Exception ex)
            {

                return -1;
            }
        }




        public bool MoveAbsPosBaseFly(double TargetPosMm, double FlyVcc)
        {

            try
            {
                SetAxisPara();

                RetCode result;
                bool ret = true;
                m_TarPosMm = TargetPosMm;

                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;

                YKM_MoveAbsoluteConfig axis_abs = new YKM_MoveAbsoluteConfig();
                UInt32 axisid = (UInt32)m_AxisID;

                //判断轴是否在忙中，忙的时候不可以调用别的运动指令
                YKM_AxisStatus sta;
                ProCon.YKM_ReadAxisInfo(axisid, out sta);
                if (0 != sta.Active)
                    return false;
                //设置位置，速度，加速度
                axis_abs.position = TargetPosMm;
                axis_abs.acceleration = Math.Round(FlyVcc / m_AccTime, 2);
                axis_abs.deceleration = Math.Round(FlyVcc / m_DecTime, 2);
                axis_abs.jerk = max_jerk;//10* Math.Round(m_AutoRunSpeed / m_AccTime,2)
                axis_abs.velocity = FlyVcc;
                //启动定位
                result = ProCon.YKM_MoveAbsolute(axisid, axis_abs);

                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;
            }
            catch
            {

                return false;
            }
        }

        public override bool MoveAbsPosBaseAuto(double TargetPosMm)
        {      
            try
            {
                SetAxisPara();

                RetCode result;
                bool ret = true;

                UInt32 axisid = (UInt32)m_AxisID;
                //判断轴是否在忙中，忙的时候不可以调用别的运动指令
                YKM_AxisStatus sta;
                ProCon.YKM_ReadAxisInfo(axisid, out sta);
                if (0 != sta.Active)
                    return false;


                m_TarPosMm = TargetPosMm;        
                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;


                //设置位置，速度，加速度
                YKM_MoveAbsoluteConfig axis_abs = new YKM_MoveAbsoluteConfig();
                axis_abs.position = TargetPosMm;
                axis_abs.acceleration = Math.Round(m_AutoRunSpeed / m_AccTime,2);
                axis_abs.deceleration = Math.Round( m_AutoRunSpeed / m_DecTime,2);
                axis_abs.jerk =max_jerk ;//10* Math.Round(m_AutoRunSpeed / m_AccTime,2)
                axis_abs.velocity = m_AutoRunSpeed* m_SpeedScale;
                //启动定位
                result = ProCon.YKM_MoveAbsolute(axisid, axis_abs);

                if (result != RetCode.RET_OK)
                {
                    ret = false ;
                }
                return ret;
            }
            catch 
            {

                return false;
            }
        }
        public override bool MoveRelPosBaseAuto(double Distance)
        {
            try
            {
                SetAxisPara();

                RetCode result;
                bool ret = true;
                UInt32 axisid = (UInt32)m_AxisID;
                //判断轴是否在忙中，忙的时候不可以调用别的运动指令
                YKM_AxisStatus sta;
                ProCon.YKM_ReadAxisInfo(axisid, out sta);
                if (0 != sta.Active)
                    return false;

                m_TarPosMm = m_NowPosMm + Distance;
                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;

                //#region   //设置位置，速度，加速度利用绝对位置走
                //YKM_MoveAbsoluteConfig axis_abs = new YKM_MoveAbsoluteConfig();
                //axis_abs.position = Distance;
                //axis_abs.acceleration = Math.Round(m_AutoRunSpeed / m_AccTime, 2);
                //axis_abs.deceleration = Math.Round(m_AutoRunSpeed / m_DecTime, 2);
                //axis_abs.jerk = 10 * Math.Round(m_AutoRunSpeed / m_AccTime, 2);
                //axis_abs.velocity = m_AutoRunSpeed* m_SpeedScale;
                ////启动定位
                //result = ProCon.YKM_MoveAbsolute(axisid, axis_abs);

                //if (result != RetCode.RET_OK)
                //{
                //    ret = false;
                //}
                //#endregion

                #region 利用自带相对位置函数
                m_TarPosMm = m_NowPosMm + Distance;
                YKM_MoveRelativeConfig axis_real = new YKM_MoveRelativeConfig();
                axis_real.distance = Distance;
                axis_real.acceleration = Math.Round(m_AutoRunSpeed / m_AccTime, 2);
                axis_real.deceleration = Math.Round(m_AutoRunSpeed / m_DecTime, 2);
                axis_real.jerk = 10 * Math.Round(m_AutoRunSpeed / m_AccTime, 2);
                axis_real.velocity = m_AutoRunSpeed* m_SpeedScale;
                result = ProCon.YKM_MoveRelative(axisid, axis_real);

                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                #endregion
                return ret;
            }
            catch 
            {

                return false;
            }
        }



        public  bool MoveRelDDPosBaseAuto(double Distance)
        {
            try
            {
                SetAxisPara();

                RetCode result;
                bool ret = true;
                UInt32 axisid = (UInt32)m_AxisID;
                //判断轴是否在忙中，忙的时候不可以调用别的运动指令
                YKM_AxisStatus sta;
                ProCon.YKM_ReadAxisInfo(axisid, out sta);
                if (0 != sta.Active)
                    return false;

                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;

                //#region   //设置位置，速度，加速度利用绝对位置走
                //YKM_MoveAbsoluteConfig axis_abs = new YKM_MoveAbsoluteConfig();
                //axis_abs.position = Distance;
                //axis_abs.acceleration = Math.Round(m_AutoRunSpeed / m_AccTime, 2);
                //axis_abs.deceleration = Math.Round(m_AutoRunSpeed / m_DecTime, 2);
                //axis_abs.jerk = 10 * Math.Round(m_AutoRunSpeed / m_AccTime, 2);
                //axis_abs.velocity = m_AutoRunSpeed* m_SpeedScale;
                ////启动定位
                //result = ProCon.YKM_MoveAbsolute(axisid, axis_abs);

                //if (result != RetCode.RET_OK)
                //{
                //    ret = false;
                //}
                //#endregion

                #region 利用自带相对位置函数
                m_TarPosMm = m_NowPosMm + Distance;
                YKM_MoveRelativeConfig axis_real = new YKM_MoveRelativeConfig();
                axis_real.distance = Distance;
                axis_real.acceleration = Math.Round(m_AutoRunSpeed / m_AccTime, 2);
                axis_real.deceleration = Math.Round(m_AutoRunSpeed / m_DecTime, 2);
                axis_real.jerk = 10 * Math.Round(m_AutoRunSpeed / m_AccTime, 2);
                axis_real.velocity = m_AutoRunSpeed * m_SpeedScale;

                result = ProCon.YKM_MoveRelative(axisid, axis_real);

                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                #endregion
                return ret;
            }
            catch
            {

                return false;
            }
        }
        public override bool MoveAbsPosBaseManual(double TargetPosMm)
        {
            try
            {
                SetAxisHomePara();
                RetCode result;
                bool ret = true;
          
                UInt32 axisid = (UInt32)m_AxisID;
                //判断轴是否在忙中，忙的时候不可以调用别的运动指令
                YKM_AxisStatus sta;
                ProCon.YKM_ReadAxisInfo(axisid, out sta);
                if (0 != sta.Active)
                    return false;


                m_TarPosMm = TargetPosMm;
                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;

                //设置位置，速度，加速度
                YKM_MoveAbsoluteConfig axis_abs = new YKM_MoveAbsoluteConfig();
                axis_abs.position = TargetPosMm;
                axis_abs.acceleration = Math.Round(m_ManualRunSpeed / m_AccTime, 2);
                axis_abs.deceleration = Math.Round(m_ManualRunSpeed / m_DecTime, 2);
                axis_abs.jerk = 10 * Math.Round(m_ManualRunSpeed / m_AccTime, 2);
                axis_abs.velocity = m_ManualRunSpeed;
                //启动定位
                result = ProCon.YKM_MoveAbsolute(axisid, axis_abs);

                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;
            }
            catch 
            {

                return false;
            }
        }

        public bool MoveRealManual(double Distance, int scale)
        {
            try
            {
                if (scale <= 0 || scale >= 100)
                {
                    scale = 100;
                }


                SetManualPara();

                RetCode result;
                bool ret = true;
                UInt32 axisid = (UInt32)m_AxisID;
                //判断轴是否在忙中，忙的时候不可以调用别的运动指令
                YKM_AxisStatus sta;
                ProCon.YKM_ReadAxisInfo(axisid, out sta);
                if (0 != sta.Active)
                    return false;

                m_TarPosMm = m_NowPosMm + Distance;
                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;
                #region 利用自带相对位置函数
                m_TarPosMm = m_NowPosMm + Distance;
                YKM_MoveRelativeConfig axis_real = new YKM_MoveRelativeConfig();
                axis_real.distance = Distance;
                axis_real.acceleration = Math.Round(m_ManualRunSpeed / m_AccTime, 2);
                axis_real.deceleration = Math.Round(m_ManualRunSpeed / m_DecTime, 2);
                axis_real.jerk = 10 * Math.Round(m_ManualRunSpeed / m_AccTime, 2);
                axis_real.velocity = m_ManualRunSpeed*(scale*0.01);
                result = ProCon.YKM_MoveRelative(axisid, axis_real);
                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                #endregion

                return ret;
            }
            catch
            {

                return false;
            }




        }

        public bool MoveRealManualSetZeroPosition(double Distance, int scale)
        {
            //SetPosition(0);
            try
            {
                if (scale <= 0 || scale >= 100)
                {
                    scale = 100;
                }


                SetManualPara();

                RetCode result;
                bool ret = true;
                UInt32 axisid = (UInt32)m_AxisID;
                //判断轴是否在忙中，忙的时候不可以调用别的运动指令
                YKM_AxisStatus sta;
                ProCon.YKM_ReadAxisInfo(axisid, out sta);
                if (0 != sta.Active)
                    return false;

               
                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;
                #region 利用自带相对位置函数
                m_TarPosMm = m_NowPosMm + Distance;
                YKM_MoveRelativeConfig axis_real = new YKM_MoveRelativeConfig();
                axis_real.distance = Distance;
                axis_real.acceleration = Math.Round(m_ManualRunSpeed / m_AccTime, 2);
                axis_real.deceleration = Math.Round(m_ManualRunSpeed / m_DecTime, 2);
                axis_real.jerk = 10 * Math.Round(m_ManualRunSpeed / m_AccTime, 2);
                axis_real.velocity = m_ManualRunSpeed * (scale * 0.01);
                result = ProCon.YKM_MoveRelative(axisid, axis_real);
                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                #endregion

                return ret;
            }
            catch
            {

                return false;
            }



        }

        public override bool MoveRelPosBaseManual(double Distance)
        {
            try
            {
                SetManualPara();

                RetCode result;
                bool ret = true;
                UInt32 axisid = (UInt32)m_AxisID;
                //判断轴是否在忙中，忙的时候不可以调用别的运动指令
                YKM_AxisStatus sta;
                ProCon.YKM_ReadAxisInfo(axisid, out sta);
                if (0 != sta.Active)
                    return false;

                m_TarPosMm = m_NowPosMm + Distance;
                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;

                //设置位置，速度，加速度
                #region 利用绝对位置走 
                //YKM_MoveAbsoluteConfig axis_abs = new YKM_MoveAbsoluteConfig();
                //axis_abs.position = m_TarPosMm;
                //axis_abs.acceleration = Math.Round(m_ManualRunSpeed / m_AccTime, 2);
                //axis_abs.deceleration = Math.Round(m_ManualRunSpeed / m_DecTime, 2);
                //axis_abs.jerk = 10 * Math.Round(m_ManualRunSpeed / m_AccTime, 2);
                //axis_abs.velocity = m_ManualRunSpeed;
                ////启动定位
                //result = ProCon.YKM_MoveAbsolute(axisid, axis_abs);

                //if (result != RetCode.RET_OK)
                //{
                //    ret = false;
                //}
                #endregion

                #region 利用自带相对位置函数
                m_TarPosMm = m_NowPosMm + Distance;
                YKM_MoveRelativeConfig axis_real = new YKM_MoveRelativeConfig();
                axis_real.distance = Distance;
                axis_real.acceleration = Math.Round(m_ManualRunSpeed / m_AccTime, 2);
                axis_real.deceleration = Math.Round(m_ManualRunSpeed / m_DecTime, 2);
                axis_real.jerk = 10 * Math.Round(m_ManualRunSpeed / m_AccTime, 2);
                axis_real.velocity = m_ManualRunSpeed;
                result = ProCon.YKM_MoveRelative(axisid, axis_real);
                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                #endregion

                return ret;
            }
            catch 
            {

                return false;
            }
        }

        public bool MoveAbsPosBaseSetSpeed(double TargetPosMm, double Speed)
        {
            try
            {
               // SetAxisPara();
                SetManualPara();
                RetCode result;
                bool ret = true;

                m_TarPosMm = TargetPosMm;
                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;

                YKM_MoveAbsoluteConfig axis_abs = new YKM_MoveAbsoluteConfig();
                UInt32 axisid = (UInt32)m_AxisID;

                //判断轴是否在忙中，忙的时候不可以调用别的运动指令
                YKM_AxisStatus sta;
                ProCon.YKM_ReadAxisInfo(axisid, out sta);
                if (0 != sta.Active)
                    return false;
                //设置位置，速度，加速度
                axis_abs.position = TargetPosMm;
                axis_abs.acceleration = Math.Round((m_AutoRunSpeed*0.8) / m_AccTime, 2);
                axis_abs.deceleration = Math.Round((m_AutoRunSpeed*0.6) / m_DecTime, 2);
                axis_abs.jerk = max_jerk*0.5;//10* Math.Round(m_AutoRunSpeed / m_AccTime,2)
                axis_abs.velocity = Speed;//m_SpeedScale
                //启动定位
                result = ProCon.YKM_MoveAbsolute(axisid, axis_abs);

                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;
            }
            catch
            {

                return false;
            }
        }


        public bool MoveAbsPosBaseSetScale1000(double TargetPosMm, int Scale)
        {
            try
            {
                if (Scale <= 0 || Scale > 100)
                {
                    Scale = 50;
                }
                double RunScale = Scale * 0.001;
                //SetAxisPara();

                SetManualPara();
                RetCode result;
                bool ret = true;

                m_TarPosMm = TargetPosMm;
                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;

                YKM_MoveAbsoluteConfig axis_abs = new YKM_MoveAbsoluteConfig();
                UInt32 axisid = (UInt32)m_AxisID;

                //判断轴是否在忙中，忙的时候不可以调用别的运动指令
                YKM_AxisStatus sta;
                ProCon.YKM_ReadAxisInfo(axisid, out sta);
                if (0 != sta.Active)
                    return false;
                //设置位置，速度，加速度
                axis_abs.position = TargetPosMm;
                axis_abs.acceleration = Math.Round(m_AutoRunSpeed / m_AccTime, 2);
                axis_abs.deceleration = Math.Round(m_AutoRunSpeed / m_DecTime, 2);
                axis_abs.jerk = max_jerk;//10* Math.Round(m_AutoRunSpeed / m_AccTime,2)
                axis_abs.velocity = RunScale * m_AutoRunSpeed;//m_SpeedScale
                //启动定位
                result = ProCon.YKM_MoveAbsolute(axisid, axis_abs);

                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;
            }
            catch
            {

                return false;
            }



        }

        public bool MoveAbsPosBaseSetScale(double TargetPosMm, int Scale)
        {
            try
            {
                if (Scale <= 0 || Scale > 100)
                {
                    Scale = 50;
                }
                double RunScale = Scale * 0.01;
                SetAxisPara();
                RetCode result;
                bool ret = true;

                m_TarPosMm = TargetPosMm;
                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;

                YKM_MoveAbsoluteConfig axis_abs = new YKM_MoveAbsoluteConfig();
                UInt32 axisid = (UInt32)m_AxisID;

                //判断轴是否在忙中，忙的时候不可以调用别的运动指令
                YKM_AxisStatus sta;
                ProCon.YKM_ReadAxisInfo(axisid, out sta);
                if (0 != sta.Active)
                    return false;
                //设置位置，速度，加速度
                axis_abs.position = TargetPosMm;
                axis_abs.acceleration = Math.Round(m_AutoRunSpeed / m_AccTime, 2);
                axis_abs.deceleration = Math.Round(m_AutoRunSpeed / m_DecTime, 2);
                axis_abs.jerk = max_jerk;//10* Math.Round(m_AutoRunSpeed / m_AccTime,2)
                axis_abs.velocity = RunScale * m_AutoRunSpeed;//m_SpeedScale
                //启动定位
                result = ProCon.YKM_MoveAbsolute(axisid, axis_abs);

                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;
            }
            catch
            {

                return false;
            }



        }

        public bool MoveVelocityBaseSetSpeed(ushort dir, double Speed)
        {
            try
            {
                SetAxisPara();
                RetCode result;
                bool ret = true;

                UInt32 axisid = (UInt32)m_AxisID;
                //判断轴是否在忙中，忙的时候不可以调用别的运动指令
                YKM_AxisStatus sta;
                ProCon.YKM_ReadAxisInfo(axisid, out sta);
                if (0 != sta.Active)
                    return false;

                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;

                //设置方向，速度，加速度
                YKM_MoveVelocityConfig vel_abs = new YKM_MoveVelocityConfig();
                YKM_DIRECTION yk_dir = dir == 1 ? YKM_DIRECTION.YKM_DIRECTION_POSITIVE : YKM_DIRECTION.YKM_DIRECTION_NEGATIVE;
                vel_abs.direction = yk_dir;
                vel_abs.acceleration = Math.Round(m_AutoRunSpeed / m_AccTime, 2);
                vel_abs.deceleration = Math.Round(m_AutoRunSpeed / m_DecTime, 2);
                vel_abs.jerk = max_jerk;
                vel_abs.velocity = Speed;
                //启动 速度运动
                result = ProCon.YKM_MoveVelocity(axisid, vel_abs);

                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;

                return true;
            }
            catch
            {

                return false;
            }
        }


        public void SetSpeeScale(int SpeedScale)
        {

            if (SpeedScale <= 0 || SpeedScale >= 100) SpeedScale = 100;

            this.m_SpeedScale = SpeedScale * 0.01;

        }

        /// <summary>
        /// Jog正向移动
        /// </summary>
        /// <param name="dir"></param>
        /// <returns></returns>
        public virtual bool MoveJogP(ushort dir=1)
        {
            try
            {
                SetManualPara();
                RetCode result;
                bool ret = true;
                UInt32 axisid = (UInt32)m_AxisID;
                //判断轴是否在忙中，忙的时候不可以调用别的运动指令
                YKM_AxisStatus sta;
                ProCon.YKM_ReadAxisInfo(axisid, out sta);
                if (0 != sta.Active)
                    return false;
                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;
                //设置方向，速度，加速度
                YKM_MoveVelocityConfig vel_abs = new YKM_MoveVelocityConfig();
                YKM_DIRECTION yk_dir = dir == 1 ? YKM_DIRECTION.YKM_DIRECTION_POSITIVE : YKM_DIRECTION.YKM_DIRECTION_NEGATIVE;
                vel_abs.direction = yk_dir;
                vel_abs.acceleration = Math.Round(m_AutoRunSpeed / m_AccTime, 2);
                vel_abs.deceleration = Math.Round(m_AutoRunSpeed / m_DecTime, 2);
                vel_abs.jerk = max_jerk;
                vel_abs.velocity = m_ManualRunSpeed;
                //启动 速度运动
                result = ProCon.YKM_MoveVelocity(axisid, vel_abs);
                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;


                return true;
            }
            catch
            {

                return false;
            }

        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="dir">运动方向 0：负方向 1：正方向</param>
        /// <returns></returns>
        public virtual bool MoveJog(ushort dir)
        {
            try
            {
                SetManualPara();
                RetCode result;
                bool ret = true;
 
                UInt32 axisid = (UInt32)m_AxisID;
                //判断轴是否在忙中，忙的时候不可以调用别的运动指令
                YKM_AxisStatus sta;
                ProCon.YKM_ReadAxisInfo(axisid, out sta);
                if (0 != sta.Active)
                    return false;

                m_bStop = false;
                m_bNormalStop = false;
                m_bInTarPos = false;
                m_bInZeroPos = false;

                //设置方向，速度，加速度
                YKM_MoveVelocityConfig vel_abs = new YKM_MoveVelocityConfig();
                YKM_DIRECTION yk_dir = dir == 1 ? YKM_DIRECTION.YKM_DIRECTION_POSITIVE : YKM_DIRECTION.YKM_DIRECTION_NEGATIVE;
                vel_abs.direction = yk_dir;
                vel_abs.acceleration = Math.Round(m_AutoRunSpeed / m_AccTime, 2);
                vel_abs.deceleration = Math.Round(m_AutoRunSpeed / m_DecTime, 2);
                vel_abs.jerk = max_jerk;
                vel_abs.velocity = m_ManualRunSpeed;
                //启动 速度运动
                result = ProCon.YKM_MoveVelocity(axisid, vel_abs);

                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;


                return true;
            }
            catch 
            {

                return false;
            }
        
        }
        /// <summary>
        /// 复位轴,清除报警
        /// </summary>
        /// <returns></returns>
        public override bool ResetAxisStopReason()
        {
            try
            {
                RetCode result;
                bool ret = true;
                UInt32 axisid = (UInt32)m_AxisID;
                result= ProCon.YKM_ClearAxisWarn(axisid);
                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;
            }
            catch 
            {

                return false;
            }
        }
        /// <summary>
        /// 驱动器报警复位
        /// </summary>
        public bool ResetDriveWarn()
        {

            try
            {
                RetCode result;
                bool ret = true;
                UInt32 axisid = (UInt32)m_AxisID;
                result = ProCon.YKM_ClearDrvWarn(axisid);
                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;
            }
            catch
            {

                return false;
            }
           

        }
        /// <summary>
        /// 设置当前位置，将当前位置设置为指定值
        /// </summary>
        /// <param name="PosMm"></param>
        /// <returns></returns>
        public override bool SetPosition(double PosMm)
        {
            try
            {
                ///轴为跟随主轴的时候禁止使用该函数
                ///轴为电子凸轮主轴的时候禁止使用该函数
                ///轴当前在限位的时候禁止使用该函数
                RetCode result;
                bool ret = true;
                UInt32 axisid = (UInt32)m_AxisID;
                result = ProCon.YKM_SetPosition(axisid,PosMm);
                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;
            }
            catch 
            {

                return false;
            }
        }

        public override bool StopMove()
        {
            try
            {
                SetAxisPara();

                RetCode result;
                bool ret = true;
                UInt32 axisid = (UInt32)m_AxisID;
                UInt32 StopMode = 0;     //0=缓停   1=急停;
                result = ProCon.YKM_StopAxis(axisid, StopMode);
                Thread.Sleep(200);
                m_TarPosMm = GetCurrentPos();
                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;
            }
            catch 
            {

                return false;
            }
        }

        public bool EmgStop(int StopStyle)
        {
            try
            {
                SetAxisPara();

                RetCode result;
                bool ret = true;
                UInt32 axisid = (UInt32)m_AxisID;
                UInt32 StopMode = (UInt32)StopStyle; //0=缓停 1=急停;
                result = ProCon.YKM_StopAxis(axisid, StopMode);
                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;
            }
            catch
            {

                return false;
            }



        }


        public override bool EMGStop()
        {
            try
            {
                SetAxisPara();

                RetCode result;
                bool ret = true;
                UInt32 axisid = (UInt32)m_AxisID;
                UInt32 StopMode = 1; //0=缓停 1=急停;
                result = ProCon.YKM_StopAxis(axisid, StopMode);
                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;
            }
            catch 
            {

                return false;
            }
        }
        public override bool ServoOn()
        {
            try
            {
                RetCode result;
                bool ret = true;
                UInt32 axisid = (UInt32)m_AxisID;
                result = ProCon.YKM_PowerOn(axisid);
                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;
            }
            catch 
            {

                return false;
            }
        }
        public override bool ServoOff()
        {
            try
            {
                RetCode result;
                bool ret = true;
                UInt32 axisid = (UInt32)m_AxisID;
                result = ProCon.YKM_PowerOff(axisid);
                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;
            }
            catch 
            {

                return false;
            }
        }
        public bool GetServeStatue()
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
        public bool SetHomePos()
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
        /// 执行回零
        /// </summary>
        /// <returns></returns>
        public override bool HomeMove()
        {
            try
            {
                RetCode result;
                bool ret = true;
                UInt32 axisid = (UInt32)m_AxisID;
                
                //清除轴的回原点状态
                ProCon.YKM_ClearAxisHome(axisid);
                YKM_HomeConfig home_config = new YKM_HomeConfig();
                SetAxisHomePara();
                //设置目标位置
                m_TarPosMm = 0;
                //判断是否需要HM回零
                if (m_HomeNeedHm)
                {
                    SetHMMode();
                    System.Threading.Thread.Sleep(200);
                }
                //清除信号
                m_bStop = false;
                m_bNormalStop = false;
                m_bInZeroPos = false;
                m_bHomeDone = false;  //清除回零完成标志
                m_bInTarPos = false;

                //判断轴是否在忙中，忙的时候不可以调用别的运动指令
                YKM_AxisStatus sta;
                ProCon.YKM_ReadAxisInfo(axisid, out sta);
                if (0 != sta.Active)
                    return false;

                home_config.mode = (YKM_HOME_MODE)m_HomeMode;
                home_config.acceleration = 10000;// Math.Round(m_HomeHighSpeed/m_HomeAccTime,3);
                home_config.offset = m_HomeOffset;
                home_config.probelMove = 5000;
                home_config.velHigh = m_HomeHighSpeed;
                home_config.velLow = m_HomeLowSpeed;
                home_config.switchMove = 5000;

                result = ProCon.YKM_StartHome(axisid, home_config);
                if (result != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;

                
            }
            catch 
            {

                return false;
            }
        }

        public override double GetCurrentPos()
        {
            double NowPos = -999;
            try
            {
                //if (ALM || !SVON)
                //{
                //    return -999;
                //}

                RetCode result;
                UInt32 axisid = (UInt32)m_AxisID;
                result = ProCon.YKM_ReadActualPosition(axisid, out NowPos);
                if (result == RetCode.RET_OK)
                {
                    m_NowPosMm = NowPos;
                }
                return m_NowPosMm;
            }
            catch
            {

                return -999;
            }
        }
        public override double GetTargetPos()
        {
            return m_TarPosMm;
        }
        public double GetCommandPos()
        {
            double TarPos = 0;
            try
            {
                RetCode result;
                UInt32 axisid = (UInt32)m_AxisID;
                result = ProCon.YKM_ReadCommandPosition(axisid, out TarPos);
                m_CommandPosMm = TarPos;
            }
            catch
            {
                m_CommandPosMm = -1;
            }
            return m_CommandPosMm;
        }


        public override bool GetIOStatus()
        {
            try
            {
                RetCode result;
                UInt32 axisid = (UInt32)m_AxisID;
                YKM_AxisStatus sta;
                result = ProCon.YKM_ReadAxisInfo(axisid, out sta);
                if(result!=RetCode.RET_OK)
                {
                    return false;
                }
                bool await= sta.Warnning != 0 ? true : false;
                
                ALM = sta.Warnning != 0 ? true : false;          // 不报警 为false ，报警为 true   1：表示伺服报警信号 ALM 为 ON； 0： OFF
                PEL = sta.LimitSwitchPos != 0 ? true : false;    // 常态为false                    1：表示正硬限位信号 +EL 为 ON； 0： OFF
                NEL = sta.LimitSwitchNeg != 0 ? true : false;    // 常态为false                    1：表示负硬限位信号–EL 为 ON； 0：OFF
                EMG = sta.PowerOn != 0 ? true : false;           // 常态为false ，不用             1：表示急停信号 EMG 为 ON； 0：OFF
                ORG = sta.HomeSwitch != 0  ? true : false;       // 常态为false                    1：表示原点信号 ORG 为 ON； 0： OFF
                SPEL = sta.LimitSoftPos != 0 ? true : false;     // 常态为false                    1：表示正软限位信号+SL 为 ON； 0： OFF
                SNEL = sta.LimitSoftNeg != 0 ? true : false;     // 常态为false                    1：表示负软件限位信号-SL 为 ON； 0： OFF
                //其他位保
                SVON = sta.PowerOn != 0 ? true : false;
                //m_bHomeDone = sta.IsHomed != 0 ? true : false;
                m_bNormalStop =(sta.Active == 0 && sta.Done != 0 && sta.Warnning == 0) ? true : false;  //轴运动状态 0=未运动  非0:运动中"
                m_bStop = (sta.Active == 0) ? true : false; //轴运动状态 0=未运动  非0:运动中"// && sta.Done != 0
                INP = sta.Done != 0 ? true : false;
                return true;
            }
            catch 
            {
                return false;
            }
        }
        /// <summary>
        /// 获取轴的当前状态
        /// </summary>
        /// <returns></returns>
        public override bool GetStatus()
        {
            try
            {
                
                if (Math.Abs(m_NowPosMm - m_TarPosMm) <= m_AllowDeviation
                    && m_bStop && m_bHomeDone && SVON )
                {
                    m_bInTarPos = true;
                }
                else
                {
                    m_bInTarPos = false;
                }

                if (Math.Abs(m_NowPosMm - 0) <= m_AllowDeviation
                   && m_bStop && m_bHomeDone && SVON )
                {
                    m_bInZeroPos = true;
                }
                else
                {
                    m_bInZeroPos = false;
                }

                if (Math.Abs(m_NowPosMm - m_CommandPosMm) <= m_AllowDeviation
                   && m_bStop && m_bHomeDone && SVON)
                {
                    m_bInCommandPos = true;   //针对DD马达一直转动，编码器会清零的情况，只能判断“是否在指令位置”
                }
                else
                {
                    m_bInCommandPos = false;
                }

                return true;
            }
            catch 
            {

                return false;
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
            try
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
            catch 
            {

                return false ;
            }
        }
        public override bool GetAlarmRise()
        {
            try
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
            catch 
            {

                return false;
            }
        }
        public override bool GetSvOnFall()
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
        /// 失能软限位
        /// </summary>
        /// <returns></returns>
        public override bool DisableSoftLimit()
        {
            try
            {
                uint enable = 0;//禁用
                RetCode result;
                YKM_SoftLimitConfig SoftLimit = new YKM_SoftLimitConfig();
                SoftLimit.positive = m_SPELPos;
                SoftLimit.negative = m_SNELPos;
                SoftLimit.enable = enable;
                UInt32 axisid = (UInt32)m_AxisID;
                result = ProCon.YKM_SetSoftLimitEx(axisid, SoftLimit);
                if (result != RetCode.RET_OK)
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
        /// <summary>
        /// 设置软限位
        /// </summary>
        /// <returns></returns>
        public override bool EnableSoftLimit()
        {
            try
            {
                uint enable = 1;//启用
                RetCode result;
                YKM_SoftLimitConfig SoftLimit = new YKM_SoftLimitConfig();
                SoftLimit.positive = m_SPELPos;
                SoftLimit.negative = m_SNELPos;
                SoftLimit.enable = enable;
                UInt32 axisid = (UInt32)m_AxisID;
                result=ProCon.YKM_SetSoftLimitEx(axisid, SoftLimit);
                if (result != RetCode.RET_OK)
                {
                    return false;
                }
                return true ;

            }
            catch 
            {

                return false;
            }
        }
        /// <summary>
        /// 获取设置的软限位值
        /// </summary>
        /// <returns></returns>
        public bool GetSoftLimit()
        {
            try
            {
                RetCode result;
                UInt32 axisid = (UInt32)m_AxisID;
                result = ProCon.YKM_GetSoftLimit(axisid, out m_SPELPos, out m_SNELPos);
                if (result != RetCode.RET_OK)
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

        public bool DisableHardLimit()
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
        public bool EnableHardLimit()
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

        //在线变速
        public bool ChangeSpeedOnline(double Speed)
        {
            try
            {
                RetCode result;
                UInt32 axisid = (UInt32)m_AxisID;

                result = ProCon.YKM_GetSoftLimit(axisid, out m_SPELPos, out m_SNELPos);
                if (result != RetCode.RET_OK)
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

        public override bool ReadPara(string strpath)
        {
            try
            {
                try
                {
                    m_AllowDeviation = IniOperate.Read_double(m_strName, "AllowDeviation", strpath);
                    start_velocity = IniOperate.Read_double(m_strName, "start_velocity", strpath);
                    stop_velocity = IniOperate.Read_double(m_strName, "stop_velocity", strpath);
                    max_jerk = IniOperate.Read_double(m_strName, "max_jerk", strpath);
                    m_AutoRunSpeed = IniOperate.Read_double(m_strName, "AutoRunSpeed", strpath);
                    m_ManualRunSpeed = IniOperate.Read_double(m_strName, "ManualRunSpeed", strpath);
                    m_AccTime = IniOperate.Read_double(m_strName, "AccTime", strpath);
                    m_DecTime = IniOperate.Read_double(m_strName, "DecTime", strpath);
                    MotionCureType = IniOperate.Read_int(m_strName, "MotionCureType", strpath);

                    m_HomeMode = (ushort)IniOperate.Read_int(m_strName, "m_HomeMode", strpath);
                    m_HomeHighSpeed = IniOperate.Read_double(m_strName, "m_HomeHighSpeed", strpath);
                    m_HomeLowSpeed = IniOperate.Read_double(m_strName, "m_HomeLowSpeed", strpath);
                    m_HomeOffset = IniOperate.Read_double(m_strName, "HomeOffset", strpath);

                    m_SPELPos = IniOperate.Read_double(m_strName, "m_SPELPos", strpath);
                    m_SNELPos = IniOperate.Read_double(m_strName, "m_SNELPos", strpath);

                    m_SpeedScale = IniOperate.Read_double(m_strName, "m_SpeedScale", strpath);

                    max_velocity = IniOperate.Read_double(m_strName, "max_velocity", strpath);

                    return true;
                }
                catch
                {
                    return false;
                }
               
            }
            catch 
            {

                return false;
            }
        }
        public override bool WritePara(string strpath)
        {
            try
            {
                IniOperate.Write(m_strName, "AllowDeviation", m_AllowDeviation.ToString(), strpath);
                IniOperate.Write(m_strName, "start_velocity", start_velocity.ToString(), strpath);
                IniOperate.Write(m_strName, "stop_velocity", stop_velocity.ToString(), strpath);
                IniOperate.Write(m_strName, "max_jerk", max_jerk.ToString(), strpath);
                IniOperate.Write(m_strName, "AutoRunSpeed", m_AutoRunSpeed.ToString(), strpath);
                IniOperate.Write(m_strName, "ManualRunSpeed", m_ManualRunSpeed.ToString(), strpath);
                IniOperate.Write(m_strName, "AccTime", m_AccTime.ToString(), strpath);
                IniOperate.Write(m_strName, "DecTime", m_DecTime.ToString(), strpath);
                IniOperate.Write(m_strName, "MotionCureType", MotionCureType.ToString(), strpath);

                IniOperate.Write(m_strName, "m_HomeMode", m_HomeMode.ToString(), strpath);
                IniOperate.Write(m_strName, "m_HomeHighSpeed", m_HomeHighSpeed.ToString(), strpath);
                IniOperate.Write(m_strName, "m_HomeLowSpeed", m_HomeLowSpeed.ToString(), strpath);
                IniOperate.Write(m_strName, "HomeOffset", m_HomeOffset.ToString(), strpath);

                IniOperate.Write(m_strName, "m_SPELPos", m_SPELPos.ToString(), strpath);
                IniOperate.Write(m_strName, "m_SNELPos", m_SNELPos.ToString(), strpath);
               
                IniOperate.Write(m_strName, "m_SpeedScale", m_SpeedScale.ToString(), strpath);

                IniOperate.Write(m_strName, "max_velocity", max_velocity.ToString(), strpath);

                return true;
            }
            catch 
            {

                return false;
            }
        }

    }

    public class FlyObject_1D
    {
        //适用总线卡飞拍参数的设定情况：由驱动器位置比较输出触发飞拍
        //所以驱动器会设置触发参数
        //控制器通过写PDO数据到驱动器，来控制飞拍
        /// <summary>
        /// 飞拍个数
        /// </summary>
        /// <param name="AxisID">飞拍设置从站点</param>
        /// <param name="DisplacementUnint">位移当量</param>
        /// <param name="PulseUnit">脉冲当量</param>
        public FlyObject_1D(int AxisID,int DisplacementUnint, int PulseUnit)
        {
            m_StationID = AxisID;
            m_DisplacementUnit = DisplacementUnint;
            m_PulseUnit = PulseUnit;
        }
        /// <summary>
        /// 位移当量
        /// </summary>
        public int m_DisplacementUnit { get; set; }
        /// <summary>
        /// 脉冲当量
        /// </summary>
        public int m_PulseUnit { get; set; }
       
        /// <summary>
        /// 飞拍触发轴序号(站点)
        /// </summary>
        public int m_StationID { get; set; }

        /// <summary>
        ///飞拍触发位置个数(位置比较的终止点)
        /// </summary>
        public int m_FlyPosNum { get; set; }

        /// <summary>
        /// 飞拍使能设置 PDO映射索引   功能码：H18.00 ， 主索引：2018， 子索引：01H ，数据类型：无符号16位
        /// </summary>
        public int m_FlyEnable_gIndex { get; set; } = 4;

        /// <summary>
        /// 飞拍0点 PDO映射索引   功能码：H18.04 ， 主索引：2018， 子索引：05H ，数据类型：无符号16位
        /// </summary>
        public int m_FlyOrig_gIndex { get; set; } = 5;

        /// <summary>
        /// 起始点序号  PDO映射索引     功能码：H18.07 ， 主索引：2018， 子索引：08H，数据类型：无符号16位, 配合PDO使用
        /// </summary>
        public int m_FlyStartPos_gIndex { get; set; } = 0;   //未配置

        /// <summary>
        /// 终止点序号 PDO映射索引     功能码：H18.08 ， 主索引：2018， 子索引：09H，数据类型：无符号16位, 配合PDO使用
        /// </summary>
        public int m_FlyEndPos_gIndex { get; set; } = 10;    //G10

        /// <summary>
        /// 位置比较当前状态 PDO映射索引  功能码：H18.09 ， 主索引：2018， 子索引：0AH ，数据类型：无符号16位
        /// </summary>
        public int m_FlyCount_gIndex { get; set; } = 11;   //G11

        /// <summary>
        /// 位置比较实时位置 PDO映射索引    功能码：H18.10 ， 主索引：2018， 子索引：0BH，数据类型：有符号32位
        /// </summary>
        public int m_FlyCurrentPulse_gIndex { get; set; } = 12;  //G12

 


        /// <summary>
        /// 飞拍触发触发位置 PDO映射索引(从8开始，10，12，14，16，18),,通过外部设置
        /// </summary>
        public int[] m_FlyPosArryIndex = new int[20];

        /// <summary>
        /// 飞拍触发位置 设置(默认20)
        /// </summary>
        public double[] m_FlyPosArry = new double[20];

        /// <summary>
        /// 飞拍零点基准设置:
        /// </summary>
        /// <param name="val">"1"使能,"0"缺省值</param>
        /// <returns></returns>
        public bool FlyZeroSet(int val)
        {
            try
            {
                UInt16[] ret = new UInt16[2];
                UInt32 u32 = (UInt32)val;
                ret[0] = (UInt16)(u32 & 0xFFFF);
                RetCode result;
                result = ProCon.YKM_WritePDO((uint)m_StationID, (uint)m_FlyOrig_gIndex, ret, 1);
                if (result != RetCode.RET_OK)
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
        /// <summary>
        /// 飞拍使能设置
        /// </summary>
        /// <param name="val">"1"使能,"0"失能</param>
        /// <returns></returns>
        public bool FlyEnableSet(int val)
        {
            try
            {
                RetCode result;

                UInt16[] ret = new UInt16[2];
                UInt32 u32 = (UInt32)val;
                ret[0] = (UInt16)(u32 & 0xFFFF);

                result = ProCon.YKM_WritePDO((uint)m_StationID, (uint)m_FlyEnable_gIndex, ret, 1);
                if (result != RetCode.RET_OK)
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
       
        /// <summary>
        /// 飞拍位置写入驱动器
        /// </summary>
        /// <param name="pos">位置数组单位mm</param>
        /// <param name="PosNum">比较位置个数</param>
        /// <returns></returns>
        public bool FlySetPosSet_BasePDO(double[] pos,int PosNum)
        {
            try
            {
                UInt16[] ret = new UInt16[2];
                RetCode result;
                //设置位置比较的起始点（起始点固定为1，不进行设置）
                //ret[0] = (UInt16)(1 & 0xFFFF);
                //ret[1] = (UInt16)((1 >> 16) & 0xFFFF);
                //result = ProCon.YKM_WritePDO((uint)m_StationID, (uint)m_FlyStartPos_gIndex, ret, 1);
                //设置位置比较的终止点
                ret[0] = (UInt16)(PosNum & 0xFFFF);
                ret[1] = (UInt16)((PosNum >> 16) & 0xFFFF);
                result = ProCon.YKM_WritePDO((uint)m_StationID, (uint)m_FlyEndPos_gIndex, ret, 1);
                //g根据映射写参数
                for (int i = 0; i < PosNum; i++)
                {
                    int val = (int)(pos[i] * (m_PulseUnit / m_DisplacementUnit) * 32);  //差32倍，需要乘以32
                    UInt32 u32 = (UInt32)val;
                    ret[0] = (UInt16)(u32 & 0xFFFF);
                    ret[1] = (UInt16)((u32 >> 16) & 0xFFFF); 
                    result = ProCon.YKM_WritePDO((uint)m_StationID, (uint)m_FlyPosArryIndex[i], ret, 2);    
                    Array.Clear(ret, 0, ret.Length);
                    if (result != RetCode.RET_OK)
                    {
                        return false;
                        
                    }
                }
                return true;
            }
            catch
            {

                return false;
            }
        }


        public bool FlySetPosSet_BaseSDO(double[] pos, int PosNum)
        {
            try
            {
                UInt16[] ret = new UInt16[2];
                RetCode result;
                //设置位置比较的起始点（起始点固定为1，不进行设置）
                //ret[0] = (UInt16)(1 & 0xFFFF);
                //ret[1] = (UInt16)((1 >> 16) & 0xFFFF);
                //result = ProCon.YKM_WritePDO((uint)m_StationID, (uint)m_FlyStartPos_gIndex, ret, 1);
                //if (result != RetCode.RET_OK)
                //{
                //    return false;
                //}
                //设置位置比较的终止点
                ret[0] = (UInt16)(PosNum & 0xFFFF);
                ret[1] = (UInt16)((PosNum >> 16) & 0xFFFF);
                result = ProCon.YKM_WritePDO((uint)m_StationID, (uint)m_FlyEndPos_gIndex, ret, 1);
                Array.Clear(ret, 0, ret.Length);
                if (result!= RetCode.RET_OK)
                {
                    return false;
                }
                //根据主索引，子索引，直接写参数
                for (int i = 0; i < PosNum; i++)
                {
                    UInt32 mainIndex = 0x2019;  //主索引
                    UInt32 subIndex = 1 + (uint)(i * 3);     //子索引
                    UInt32 byteNum = 4;
                    Int32 temVal = (int)(pos[i] * (m_PulseUnit / m_DisplacementUnit) * 32);   //差32倍，需要乘以32
                    UInt32 val = (UInt32)temVal;   //有符号整数 转化为 无符号整数
                    UInt32 sdoIndex;

                    result = ProCon.YKM_WriteSDOCmd((uint)m_StationID, mainIndex, subIndex, byteNum, val, out sdoIndex);
                    if (result != RetCode.RET_OK)
                    {
                        return false;
                    }
                }
                return true;
            }
            catch
            {

                return false;
            }
        }
    }
    public class YKInput
    {
        //全局变量
        public static Dictionary<UInt32, YKInputObject> InputDic = new Dictionary<uint, YKInputObject>();


        public UInt32 m_byteIndex = 0;
        public UInt32 m_bitOffset = 0;
        public UInt32 Index = 0;
        public string Name = "";
        YKInputObject Input = null;

        public int OverTime
        {
            get
            {
                return Input.SignalOverTime<7000?7000: Input.SignalOverTime;
            }
        } 

        public bool Value
        {
            get
            {
                return Input.Value;
            }
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="byteIndex">字节起始位(与Pron软件配置一致)</param>
        /// <param name="bitOffset">字节偏移</param>
        public YKInput(UInt32 byteIndex, UInt32 bitOffset,string name="")
        {
            if (byteIndex < 0 || bitOffset < 0)
            {
                throw new ArgumentException("byteIndex 和 bitOffset 不能为负数。");
            }
            m_byteIndex = byteIndex;
            m_bitOffset = bitOffset;
            Name = $"[{byteIndex},{bitOffset}]"+ name;
            Index = m_byteIndex * 10 + m_bitOffset;
            Input = new YKInputObject(m_byteIndex, m_bitOffset);
            Input.Index = Index;
            Input.name = Name;
            Input.SaveName = name+$"_{byteIndex}_{bitOffset}";
            
            if (!InputDic.ContainsKey(Index))
            {
                InputDic.Add(Index, Input);
            }
            else
            {
                // 处理键已存在的情况，例如记录日志或抛出特定异常
                throw new ArgumentException($"键 {Index} 已存在于 InputDic 中。");
            }
        }


        public static  bool ReadPara(string strpath)
        {
            try
            {
                try
                {
                    foreach (KeyValuePair< UInt32, YKInputObject> item in InputDic)
                    {
                        string m_strName =item.Value.SaveName;
                        item.Value.SignalShield = IniOperate.Read_bool(m_strName, "SignalShield", strpath);
                        item.Value.SignalOverTime = IniOperate.Read_int(m_strName, "SignalOverTime", strpath);
                    }
          
                    return true;
                }
                catch(Exception ex)
                {
                    return false;
                }

            }
            catch
            {

                return false;
            }
        }
        public  static bool WritePara(string strpath)
        {
            try
            {
                foreach (KeyValuePair<UInt32, YKInputObject> item in InputDic)
                {
                    string m_strName = item.Value.SaveName;
                    IniOperate.Write(m_strName, "SignalShield", item.Value.SignalShield.ToString(), strpath);
                    IniOperate.Write(m_strName, "SignalOverTime", item.Value.SignalOverTime.ToString(), strpath);
                }
                return true;
            }
            catch
            {

                return false;
            }
        }







    }

    public class YKInputObject:IInput
    {

        public  bool Value = false;     //输入信号
        public  UInt32 m_byteIndex = 0;
        public  UInt32 m_bitOffset = 0;
        public   UInt32 Index = 0;
        public string name = "";
        public string SaveName = "";
        //===================需要保存参数====================
        public bool SignalShield = false;  //信号是否屏蔽
        public int SignalOverTime = 7000;  //信号超时报警时间(ms)
        public TimeDelay CheckSignal = new TimeDelay();   //信号超时报警器
        /// <summary>
        /// 
        /// </summary>
        /// <param name="byteIndex">字节起始位(与Pron软件配置一致)</param>
        /// <param name="bitOffset">字节偏移</param>
        public YKInputObject(UInt32 byteIndex, UInt32 bitOffset)
        {
            m_byteIndex = byteIndex;
            m_bitOffset = bitOffset;
            name = $"输入[{byteIndex},{bitOffset}]";
        }
        public override int ReadInput()
        {
            try
            {
                RetCode reusult;
                UInt32 ReadInput ;
                reusult = ProCon.YKM_ReadDigitalInputBit(m_byteIndex, m_bitOffset, out ReadInput);
                if (reusult != RetCode.RET_OK)
                {
                    return -1;
                }
                return (int)ReadInput;
            }
            catch 
            {

                return -1;
            }
        }

    }
    public class YKOutput
    {

        public UInt32 m_byteIndex = 0;
        public UInt32 m_bitOffset = 0;
        public string Name = "";

        public static Dictionary<UInt32, YKOutputObject> OutputDic = new Dictionary<uint, YKOutputObject>();
        YKOutputObject OutPut = null;
        public bool Value
        {
            get
            {
                return OutPut.Value;
            }
        }
        public bool IsMark = false;
        public YKOutput(UInt32 byteIndex, UInt32 bitOffset, string name = "", bool _IsMark = false)
        {
            if (byteIndex < 0 || bitOffset < 0)
            {
                throw new ArgumentException("byteIndex 和 bitOffset 不能为负数。");
            }
            IsMark = _IsMark;
            m_byteIndex = byteIndex;
            m_bitOffset = bitOffset;
            Name = $"[{byteIndex},{bitOffset}]" + name;
            UInt32 Index = m_byteIndex * 10 + m_bitOffset;
            OutPut = new YKOutputObject(m_byteIndex, m_bitOffset);
            OutPut.name = Name;
            if (!OutputDic.ContainsKey(Index))
            {
                OutputDic.Add(Index, OutPut);
            }
            else
            {
                // 处理键已存在的情况，例如记录日志或抛出特定异常
                throw new ArgumentException($"键 {Index} 已存在于 OutputDic 中。");
            }
        }

        public  bool WriteOutputOn()
        {
            try
            {
                bool ret = true;
                ret = OutPut.WriteOutputOn();
                return ret;
            }
            catch
            {

                return false;
            }
        }
        public  bool WriteOutputOff()
        {
            try
            {
                bool ret = true;
                ret = OutPut.WriteOutputOff();
                return ret;
            }
            catch
            {

                return false;
            }
        }
        public  int ReadOutput()
        {
            try
            {
                int ret = OutPut.ReadOutput();
                return ret;
            }
            catch
            {

                return -1;
            }
        }


    }



    public class YKOutputObject : IOutput
    {
        public string name = " ";
        public bool Value = false;
        private static YKCard m_MotionCard = new YKCard();
        public  UInt32 m_byteIndex = 0;
        public  UInt32 m_bitOffset = 0;
        public YKOutputObject() : base() { }
        public YKOutputObject(YKCard MotionCard , int bit)
        {
            m_MotionCard = MotionCard;
        }
        public YKOutputObject(UInt32 byteIndex, UInt32 bitOffset)
        {
            m_byteIndex = byteIndex;
            m_bitOffset = bitOffset;
        }
        public override bool WriteOutputOn()
        {
            try
            {
                /// <summary>
                /// 按位写数字输出
                /// </summary>
                /// <param name="byteIndex">字节编号</param>
                /// <param name="bitOffset">位偏移 0~7</param>
                /// <param name="value">写入值： 0=关  1：开</param>
                /// <returns></returns>
                RetCode reusult;
                bool ret = true;
                reusult=ProCon.YKM_WriteDigitalOutputBit(m_byteIndex, m_bitOffset, OutputOn);
                if (reusult != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;
            }
            catch 
            {

                return false;
            }
        }
        public override bool WriteOutputOff()
        {
            try
            {
                RetCode reusult;
                bool ret = true;
                reusult = ProCon.YKM_WriteDigitalOutputBit(m_byteIndex, m_bitOffset, OutputOff);
                if (reusult != RetCode.RET_OK)
                {
                    ret = false;
                }
                return ret;  
            }
            catch 
            {

                return false;
            }
        }
        public override int ReadOutput()
        {
            try
            {
                RetCode reusult;
                uint ReadOutput ;
                reusult = ProCon.YKM_ReadDigitalOutputBit(m_byteIndex, m_bitOffset,  out ReadOutput);
                if (reusult != RetCode.RET_OK)
                {
                    return -1;
                }
                return (int)ReadOutput;
            }
            catch 
            {

                return -1;
            }
        }
    }

    public class YKTrig : ITrig
    {
        private static YKCard m_MotionCard = new YKCard();
        private ushort m_nChanel = 0;    //通道号
        private ushort m_MyAxis = 0;     //比较轴号
        public YKTrig()
           : base()
        {
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="MotionCard"></param>
        /// <param name="chanel">4个CMP通道</param>
        public YKTrig(YKCard MotionCard, ushort chanel, ushort MyAxis)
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
              
            }
            catch
            {
                return false;
            }
            return ret == 0;
        }


    }


    public class CutYAxis
    {

        /// <summary>
        /// 站号
        /// </summary>
        int m_StationID = -1;
        /// <summary>
        /// 开始计数    PDO映射索引   ， 主索引：0x7000， 子索引：9 10   映射地址 8 9 ===》》设置从0到1，清零开始计数
        /// </summary>
        public int m_CountEndPos_gIndex { get; set; } = 10;    //G8   //G9  

        /// <summary>
        /// 位置实时位置 PDO映射索引   ， 主索引：0x6000， 子索引：1 2   映射地址 113 115 ==》读取当前位置参数
        /// </summary>
        public int m_CurrentPulse_gIndex { get; set; } = 12;  //G113  G115



        public int m_ZeroPulse_gIndex { get; set; } = 11;    //G11   G13;


        public const int ZeroPlux = 80000;    //2000*40  设置0点的基准为 40mm距离，这样可以显示负值


        public double Scale { get; set; } = 2000.0;  //转换比例

        public double NowPos { get; set; }

        public double NowPulPos { get; set; }



        public bool  IsUseOperate { get; set; } = true;  //是否启用该功能


        /// <summary>
        /// 
        /// </summary>
        /// <param name="station">  站点</param>
        /// <param name="CuntIndex">计数器：0 1</param>
        public CutYAxis(int station, int CuntIndex, bool IsUse = true)
        {
            IsUseOperate = IsUse;
            m_StationID = station;
            if (CuntIndex == 0)
            {
                m_CountEndPos_gIndex = 8;
                m_CurrentPulse_gIndex = 113;
                m_ZeroPulse_gIndex = 11;

            }
            else if (CuntIndex == 1)
            {
                m_CountEndPos_gIndex = 9;
                m_CurrentPulse_gIndex = 115;
                m_ZeroPulse_gIndex = 13;
            }
        }
   

        /// <summary>
        /// 开始清零计数
        /// </summary>
        /// <param name="EnableValue"></param>
        /// <returns></returns>
        public bool EnableCout(int EnableValue)
        {

            try
            {
                if (!IsUseOperate)
                {
                    return true;
                }

                UInt16[] ret = new UInt16[2];
                UInt32 u32 = (UInt32)EnableValue;
                ret[0] = (UInt16)(u32 & 0xFFFF);
                RetCode result;
                result = ProCon.YKM_WritePDO((uint)m_StationID, (uint)m_CountEndPos_gIndex, ret, 1);
                if (result != RetCode.RET_OK)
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
        /// <summary>
        /// 获取当前位置
        /// </summary>
        /// <returns></returns>
        public double GetCutPos()
        {
            if (!IsUseOperate)
            {
                return 0;
            }
            int Pos = 0;
            ReadValue(out Pos);
            NowPulPos = Pos;
            NowPos = -(NowPulPos - ZeroPlux) / Scale;
            return NowPos;
        }
        public bool ReadValue(out int Value)
        {
            try
            {
                if (!IsUseOperate)
                {
                    Value = 0;
                    return true;
                }
                ushort[] ret = new ushort[2];
                RetCode result;
                result = ProCon.YKM_ReadPDO((uint)m_StationID, (uint)m_CurrentPulse_gIndex, ret, 2);
                Value = ConvertShortArrayToInteger(ret);
                return result == RetCode.RET_OK;
            }
            catch
            {
                Value = 0;
                return false;
            }
        }
        public int ConvertShortArrayToInteger(ushort[] shortArray)
        {
            int result = 0;
            for (int i = 0; i < shortArray.Length; i++)
            {
                result |= shortArray[i] << (i * 16); // 将每个short左移对应的位数，然后按位或
            }
            return result;
        }


        public bool SetZeroPulus()
        {
            try
            {
                if (!IsUseOperate)
                {
               
                    return true;
                }
                UInt16[] ret = new UInt16[2];
                UInt32 u32 = (UInt32)ZeroPlux;
                ret[0] = (UInt16)(u32 & 0xFFFF);
                ret[1] = (UInt16)((u32 >> 16) & 0xFFFF);
                RetCode result;
                result = ProCon.YKM_WritePDO((uint)m_StationID, (uint)m_ZeroPulse_gIndex, ret, 2);
                if (result != RetCode.RET_OK)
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


    }





    public class YKGroup
    {
        #region 点胶
        public YKM_GroupStatus 点胶Status = new YKM_GroupStatus();
        public uint byte_index;
        public uint bit_offset;
        //1、到达后立即输出    2、 到达下一段终点后立即输出
        public YKM_CrdCmpareMode cmp_mode = new YKM_CrdCmpareMode();
        public uint nOnOff = 1;

        //速度
        public double Velocity;
        //过渡模式：0：无约束   1：弃用 启动速度约束   2：弃用 固定速度约束   3 ：拐角距离   4 ：最大拐角误差   5 ：最大路径偏移
        public YKM_TransitionMode transMode = new YKM_TransitionMode();
        //过渡参数
        public double transParaX = 1;
        public double transParaY = 1;
        public double transParaZ = 1;
        //缓冲模式： 0：无效  1：缓冲   2：以低速平滑   3：以前段速平滑   4; 以后段速平滑   5: 以高速平滑
        public YKM_BufferMode bufferMode = new YKM_BufferMode();
        //终止点/距离
        public double endPosX = 1;
        public double endPosY = 1;
        public double endPosZ = 1;
        //辅助点
        public double auxPosX = 1;
        public double auxPosY = 1;
        public double auxPosZ = 1;
        //方向选择
        public YKM_CircularPathChoice CircularPathChoice = new YKM_CircularPathChoice();
        //辅助模式
        public YKM_CircularAuxMode AuxMode = new YKM_CircularAuxMode();

        //位置（直线运动）
        public double PosX;  //绝对位置
        public double PosY;  //绝对位置
        public double PosZ;  //绝对位置
        //位置
        public double disX;  //相对距离
        public double disY;  //相对距离
        public double disZ;  //相对距离

        #endregion 点胶



        public uint m_Index = 0;

        public int Axis0Index = 0;
        public int Axis1Index = 0;

        YKM_GroupProfile groupProfile = new YKM_GroupProfile();
        YKM_GroupConfig groupConfig = new YKM_GroupConfig();

        YKM_MoveLinearAbsoluteConfig moveLinearAbsoluteConfig = new YKM_MoveLinearAbsoluteConfig();
        YKM_MoveLinearRelativeConfig moveLinearRelativeConfig = new YKM_MoveLinearRelativeConfig();
        YKM_MoveCircularAbsoluteConfig moveCircularAbsoluteConfig = new YKM_MoveCircularAbsoluteConfig();
        YKM_MoveCircularRelativeConfig moveCircularRelativeConfig = new YKM_MoveCircularRelativeConfig();

        YKM_CrdDoConfig yKM_CrdDoConfig = new YKM_CrdDoConfig();

        RetCode ret;

        public YKGroup(uint index)
        {
            m_Index = index;
        }

        /// <summary>
        /// 绑定
        /// </summary>
        /// <param name="axis0Index"></param>
        /// <param name="axis1Index"></param>
        public bool Init(int axis0Index, int axis1Index)
        {
            try
            {
                //坐标系参数配置
                groupProfile.start_velocity = 1;
                groupProfile.max_velocity = 1000;
                groupProfile.stop_dec_emg = (double)1 * 10.0;
                groupProfile.stop_dec_smooth = (double)1 * 10.0;
                groupProfile.stop_dec_jerk = (double)1 * 100.0;
                ret = ProCon.YKM_SetGroupProfile(m_Index, groupProfile);
                //坐标系轴绑定
                groupConfig.axisIndex0 = (uint)axis0Index;
                groupConfig.axisIndex1 = (uint)axis1Index;
                groupConfig.axisNum = 2;
                ret = ProCon.YKM_InitGroup(m_Index, groupConfig);
                return ret == RetCode.RET_OK;
            }
            catch
            {
                return false;
            }
        }

        public bool Init(int axis0Index, int axis1Index, int axis2Index)
        {
            try
            {
                //坐标系参数配置
                groupProfile.start_velocity = 0;
                groupProfile.stop_velocity = 0;
                groupProfile.max_velocity = 1000;
                groupProfile.stop_dec_emg = (double)1 * 10.0;
                groupProfile.stop_dec_smooth = (double)1 * 10.0;
                groupProfile.stop_dec_jerk = (double)1 * 100.0;
                ret = ProCon.YKM_SetGroupProfile(m_Index, groupProfile);
                //坐标系轴绑定
                groupConfig.axisIndex0 = (uint)axis0Index;
                groupConfig.axisIndex1 = (uint)axis1Index;
                groupConfig.axisIndex2 = (uint)axis2Index;
                groupConfig.axisNum = 3;
                ret = ProCon.YKM_InitGroup(m_Index, groupConfig);
                return ret == RetCode.RET_OK;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 解绑（将轴从坐标系移出）
        /// </summary>
        public bool DeInit()
        {
            try
            {
                ret = ProCon.YKM_DeInitGroup(m_Index);
                return ret == RetCode.RET_OK;
            }
            catch
            {
                return false;
            }
        }

        public bool GetStatus()
        {
            try
            {
                ret = ProCon.YKM_GetGroupStatus(m_Index, out 点胶Status);
                return ret == RetCode.RET_OK;
            }
            catch
            {
                return false;
            }
        }

        //绝对直线运动（配置运动参数，并写入缓冲区）
        public bool SetAbsMoveBase3轴()
        {
            try
            {
                moveLinearAbsoluteConfig.acceleration = Velocity * 4000.0;
                moveLinearAbsoluteConfig.velocity = Velocity;
                moveLinearAbsoluteConfig.transMode = transMode;
                moveLinearAbsoluteConfig.transPara.x = transParaX;
                moveLinearAbsoluteConfig.transPara.y = transParaY;
                moveLinearAbsoluteConfig.transPara.z = transParaZ;
                moveLinearAbsoluteConfig.bufferMode = bufferMode;
                moveLinearAbsoluteConfig.jerk = Velocity * 400000.0;
                moveLinearAbsoluteConfig.position.x = PosX;
                moveLinearAbsoluteConfig.position.y = PosY;
                moveLinearAbsoluteConfig.position.z = PosZ;
                ret = ProCon.YKM_MoveLinearAbsolute(m_Index, moveLinearAbsoluteConfig);
                return ret == RetCode.RET_OK;
            }
            catch
            {
                return false;
            }
        }

        //相对直线运动（配置运动参数，并写入缓冲区）
        public bool SetRelMove()
        {
            try
            {
                moveLinearRelativeConfig.acceleration = Velocity * 4000.0;
                moveLinearRelativeConfig.velocity = Velocity;
                moveLinearRelativeConfig.transMode = transMode;
                moveLinearRelativeConfig.transPara.x = transParaX;
                moveLinearRelativeConfig.transPara.y = transParaY;
                moveLinearRelativeConfig.bufferMode = bufferMode;
                moveLinearRelativeConfig.jerk = Velocity * 400000.0;
                moveLinearRelativeConfig.distance.x = disX;
                moveLinearRelativeConfig.distance.y = disY;
                ret = ProCon.YKM_MoveLinearRelative(m_Index, moveLinearRelativeConfig);
                return ret == RetCode.RET_OK;
            }
            catch
            {
                return false;
            }
        }


        public bool SetAbsCircleMoveBase3轴()
        {
            try
            {
                moveCircularAbsoluteConfig.acceleration = Velocity * 4000.0;
                moveCircularAbsoluteConfig.velocity = Velocity;
                moveCircularAbsoluteConfig.transMode = transMode;
                moveCircularAbsoluteConfig.transPara.x = transParaX;
                moveCircularAbsoluteConfig.transPara.y = transParaY;
                moveCircularAbsoluteConfig.transPara.z = transParaZ;
                moveCircularAbsoluteConfig.bufferMode = bufferMode;
                moveCircularAbsoluteConfig.jerk = Velocity * 400000.0;
                moveCircularAbsoluteConfig.endPoint.x = endPosX;
                moveCircularAbsoluteConfig.endPoint.y = endPosY;
                moveCircularAbsoluteConfig.endPoint.z = endPosZ;
                moveCircularAbsoluteConfig.auxPoint.x = auxPosX;
                moveCircularAbsoluteConfig.auxPoint.y = auxPosY;
                moveCircularAbsoluteConfig.auxPoint.z = auxPosZ;
                moveCircularAbsoluteConfig.pathChoice = CircularPathChoice;
                moveCircularAbsoluteConfig.auxMode = AuxMode;

                ret = ProCon.YKM_MoveCircularAbsolute(m_Index, moveCircularAbsoluteConfig);
                return ret == RetCode.RET_OK;
            }
            catch
            {
                return false;
            }
        }

        public bool SetRelCircleMoveBase3轴()
        {
            try
            {
                moveCircularRelativeConfig.acceleration = Velocity * 4000.0;
                moveCircularRelativeConfig.velocity = Velocity;
                moveCircularRelativeConfig.transMode = transMode;
                moveCircularRelativeConfig.transPara.x = transParaX;
                moveCircularRelativeConfig.transPara.y = transParaY;
                moveCircularRelativeConfig.transPara.y = transParaZ;
                moveCircularRelativeConfig.bufferMode = bufferMode;
                moveCircularRelativeConfig.jerk = Velocity * 400000.0;
                moveCircularRelativeConfig.distance.x = endPosX;
                moveCircularRelativeConfig.distance.y = endPosY;
                moveCircularRelativeConfig.distance.z = endPosZ;
                moveCircularRelativeConfig.auxPoint.x = auxPosX;
                moveCircularRelativeConfig.auxPoint.y = auxPosY;
                moveCircularRelativeConfig.auxPoint.z = auxPosZ;
                moveCircularRelativeConfig.pathChoice = CircularPathChoice;
                moveCircularRelativeConfig.auxMode = AuxMode;

                ret = ProCon.YKM_MoveLinearRelative(m_Index, moveLinearRelativeConfig);
                return ret == RetCode.RET_OK;
            }
            catch
            {
                return false;
            }
        }

        //输出
        public bool SetOutPut()
        {
            try
            {
                yKM_CrdDoConfig.byte_index = byte_index;
                yKM_CrdDoConfig.bit_offset = bit_offset;
                yKM_CrdDoConfig.cmp_mode = cmp_mode; //YKM_CrdCmpareMode.;
                yKM_CrdDoConfig.value = nOnOff;
                yKM_CrdDoConfig.time_dist_rate = 0;   //不知道如何设置时间
                yKM_CrdDoConfig.out_mode = YKM_CrdDoMode.YKM_CRD_DO_SINGLE;
                yKM_CrdDoConfig.span = 1;
                yKM_CrdDoConfig.cmp_src = YKM_AxisCmpType.YKM_CMP_CMD_POS;  //实际位置
                ret = ProCon.YKM_GroupDigitalOutput(m_Index, yKM_CrdDoConfig);
                return ret == RetCode.RET_OK;
            }
            catch
            {
                return false;
            }
        }

        public bool Start()
        {
            try
            {
                ret = ProCon.YKM_StartGroup(m_Index);
                return ret == RetCode.RET_OK;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 停止坐标系运动（缓冲里剩余的点位一并丢弃）。
        /// 点胶中途需要"停"时用这个：只 Stop 不 DeInit，坐标系还能继续用。
        /// </summary>
        public bool Stop()
        {
            try
            {
                ret = ProCon.YKM_StopGroup(m_Index);
                return ret == RetCode.RET_OK;
            }
            catch
            {
                return false;
            }
        }

        public bool ClearWarn()
        {
            try
            {
                //先停止group运动
                ret = ProCon.YKM_StopGroup(m_Index);
                //再来清除报警
                ret = ProCon.YKM_ClearGroupWarn(m_Index);
                return ret == RetCode.RET_OK;
            }
            catch
            {
                return false;
            }
        }

    }




    public class YKCncGrop
    {

        const uint m_GroupIndex = 0;  //6个轴建立在一个坐标系中，所以GroupIndex==0;
        YKM_MoveLinearAbsoluteConfigEx moveLinearAbsoluteConfig = new YKM_MoveLinearAbsoluteConfigEx();
        YKM_MoveCircularAbsoluteConfigEx moveCirAbsoluteConfig = new YKM_MoveCircularAbsoluteConfigEx();
        RetCode ret;

        public YKCncGrop()
        {


        }

        /// <summary>
        /// 初始化坐标系运动
        /// </summary>
        /// <param name="AxiaArry">参与CNC运动学的轴数组(工位1和工位2总共6个轴)</param>
        /// <param name="maxSize">支持最大32轴,默认32</param>
        /// <returns></returns>
        public bool Initial(uint[] AxiaArry, int maxSize = 32)
        {
            try
            {
                if (AxiaArry.Length == 0 || AxiaArry.Length > 32)
                    return false;
                //1、设置坐标系参数配置
                YKM_GroupProfile groupProfile = new YKM_GroupProfile();
                groupProfile.start_velocity = 0;
                groupProfile.stop_velocity = 0;
                groupProfile.max_velocity = 1000;
                groupProfile.stop_dec_emg = (double)1 * 10.0;
                groupProfile.stop_dec_smooth = (double)1 * 10.0;
                groupProfile.stop_dec_jerk = (double)1 * 100.0;
                ret = ProCon.YKM_SetGroupProfile(m_GroupIndex, groupProfile); //设置坐标系参数


                //3、坐标系轴绑定(X1,Y,Z1,R1,X2,R2)
                YKM_GroupConfigEx groupConfig = new YKM_GroupConfigEx();
                groupConfig.axisNum = 6;

                groupConfig.axisList = new UInt32[32];

                groupConfig.axisList[0] = AxiaArry[0];
                groupConfig.axisList[1] = AxiaArry[1];
                groupConfig.axisList[2] = AxiaArry[2];
                groupConfig.axisList[3] = AxiaArry[3];
                groupConfig.axisList[4] = AxiaArry[4];
                groupConfig.axisList[5] = AxiaArry[5];
                groupConfig.bufferDepth = 4096; //缓冲区深度
                ret = ProCon.YKM_InitGroupEx(m_GroupIndex, groupConfig);
                return ret == RetCode.RET_OK;
            }
            catch (Exception ex)
            {

                return false;
            }


        }

        /// <summary>
        /// 设置CNC参数,主要设置相对与工位1的旋转中心，工位2的旋转中心机械坐标偏移
        // 2、设置CNC参数
        // cncProfile.enable = 1;
        // cncProfile.offset_x = 0;  //x旋转中心偏移距离
        // cncProfile.offset_y = 0;  //y旋转中心偏移距离
        // cncProfile.offset_z = 0;
        /// </summary>
        /// <param name="cncProfile"></param>
        /// <returns></returns>
        public bool SetCncpara(YKM_CncProfile cncProfile)
        {
            try
            {
                ret = ProCon.YKM_SetCncProfile(m_GroupIndex, cncProfile);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// 开启运动学转换,在坐标系运动设置之前打开
        /// </summary>
        /// <returns></returns>
        public bool CncMotionON()
        {
            try
            {
                YKM_CrdKinematicConfig crdKinamaticConfig = new YKM_CrdKinematicConfig();
                crdKinamaticConfig.id = 34;
                ret = ProCon.YKM_GroupKinematicOn(m_GroupIndex, crdKinamaticConfig);
                return ret == RetCode.RET_OK;
            }
            catch (Exception ex)
            {

                return false;
            }

        }
        /// <summary>
        ///运动学转换关闭，在坐标系运动设置最后挂壁
        /// </summary>
        /// <returns></returns>
        public bool CncMotionOff()
        {
            try
            {
                ret = ProCon.YKM_GroupKinematicOff(m_GroupIndex);
                return ret == RetCode.RET_OK;
            }
            catch (Exception ex)
            {

                return false;
            }

        }

        /// <summary>
        /// 坐标系内直线插补，绝对模式
        /// </summary>
        /// <param name="Velocity"></param>
        /// <param name="transMode"></param>
        /// <param name="transParaX"></param>
        /// <param name="transParaY"></param>
        /// <param name="bufferMode"></param>
        /// <param name="PosArry"></param>
        /// <returns></returns>
        public bool SetAbsLineMove(double Velocity, YKM_TransitionMode transMode, double transParaX, double transParaY, YKM_BufferMode bufferMode, double[] PosArry)
        {
            try
            {
                moveLinearAbsoluteConfig.axis_num = 4;

                moveLinearAbsoluteConfig.axis_list = new UInt32[4];
                moveLinearAbsoluteConfig.axis_list[0] = 0;
                moveLinearAbsoluteConfig.axis_list[1] = 1;
                moveLinearAbsoluteConfig.axis_list[2] = 2;
                moveLinearAbsoluteConfig.axis_list[3] = 3;

                moveLinearAbsoluteConfig.velocity = Velocity;
                moveLinearAbsoluteConfig.acceleration = Velocity * 10.0;
                moveLinearAbsoluteConfig.deceleration = Velocity * 10.0;
                moveLinearAbsoluteConfig.jerk = (double)moveLinearAbsoluteConfig.acceleration * 100.0;
                moveLinearAbsoluteConfig.bufferMode = bufferMode;
                moveLinearAbsoluteConfig.transMode = transMode;

                moveLinearAbsoluteConfig.transPara.x = 0.1;
                moveLinearAbsoluteConfig.transPara.y = 0.1;
                moveLinearAbsoluteConfig.transPara.z = 0.1;


                moveLinearAbsoluteConfig.position = new double[4];
                moveLinearAbsoluteConfig.position[0] = PosArry[0];
                moveLinearAbsoluteConfig.position[1] = PosArry[1];
                moveLinearAbsoluteConfig.position[2] = PosArry[2];
                moveLinearAbsoluteConfig.position[3] = PosArry[3];

                ret = ProCon.YKM_MoveLinearAbsoluteEx(m_GroupIndex, moveLinearAbsoluteConfig);
                return ret == RetCode.RET_OK;
            }
            catch
            {
                return false;
            }
        }


        public bool SetAbsLineMoveEx(YKM_MoveLinearAbsoluteConfigEx moveLinearAbsoluteConfig)
        {
            try
            {
                ret = ProCon.YKM_MoveLinearAbsoluteEx(m_GroupIndex, moveLinearAbsoluteConfig);
                return ret == RetCode.RET_OK;
            }
            catch (Exception ex)
            {

                return false;
            }

        }

        /// <summary>
        /// 坐标系内数字输出，参考下一段运动行
        /// </summary>
        /// <param name="port"></param>
        /// <param name="bitoffset"></param>
        /// <param name="cmpmode"></param>
        /// <param name="OnOff"></param>
        /// <returns></returns>
        public bool SetOutPut(int port, int bitoffset, YKM_CrdCmpareMode cmpmode, int OnOff)
        {
            try
            {
                YKM_CrdDoConfig yKM_CrdDoConfig = new YKM_CrdDoConfig();
                yKM_CrdDoConfig.byte_index = (uint)port;
                yKM_CrdDoConfig.bit_offset = (uint)bitoffset;

                yKM_CrdDoConfig.cmp_mode = cmpmode;
                yKM_CrdDoConfig.cmp_src = YKM_AxisCmpType.YKM_CMP_CMD_POS;
                yKM_CrdDoConfig.out_mode = YKM_CrdDoMode.YKM_CRD_DO_SINGLE;

                //yKM_CrdDoConfig.time_dist_rate = 0;   //不知道如何设置时间

                yKM_CrdDoConfig.value = (uint)OnOff;
                yKM_CrdDoConfig.span = 1;

                ret = ProCon.YKM_GroupDigitalOutput(m_GroupIndex, yKM_CrdDoConfig);
                return ret == RetCode.RET_OK;
            }
            catch
            {
                return false;
            }
        }

        public bool SetAbsCircleMove(double Velocity, YKM_TransitionMode transMode, YKM_BufferMode bufferMode, double[] PosArry)
        {
            try
            {
                moveCirAbsoluteConfig.axis_num = 4;
                moveCirAbsoluteConfig.axisIndex0 = 0;
                moveCirAbsoluteConfig.axisIndex1 = 1;
                moveCirAbsoluteConfig.axisIndex2 = 2;
                moveCirAbsoluteConfig.axisIndex3 = 3;
                moveCirAbsoluteConfig.velocity = Velocity;
                moveCirAbsoluteConfig.acceleration = Velocity * 10.0;
                moveCirAbsoluteConfig.deceleration = Velocity * 10;
                moveCirAbsoluteConfig.jerk = (double)moveLinearAbsoluteConfig.acceleration * 100.0;

                moveCirAbsoluteConfig.bufferMode = bufferMode;
                moveCirAbsoluteConfig.transMode = YKM_TransitionMode.YKM_TRANS_NONE;

                moveCirAbsoluteConfig.transPara.x = 0.1;
                moveCirAbsoluteConfig.transPara.y = 0.1;
                moveCirAbsoluteConfig.transPara.z = 0.1;

                moveCirAbsoluteConfig.auxPoint.x = 100;  //辅助点
                moveCirAbsoluteConfig.auxPoint.y = 100;
                moveCirAbsoluteConfig.auxPoint.z = 0;


                moveCirAbsoluteConfig.endPoint.x = 200; //圆弧终点
                moveCirAbsoluteConfig.endPoint.y = 0;
                moveCirAbsoluteConfig.endPoint.z = 0;
                moveCirAbsoluteConfig.endPointEx[0] = 60;

                ret = ProCon.YKM_MoveCircularAbsoluteEx(m_GroupIndex, moveCirAbsoluteConfig);
                return ret == RetCode.RET_OK;
            }
            catch (Exception ex)
            {

                return false;
            }




        }


        public bool SetAbsCircleMoveEx(YKM_MoveCircularAbsoluteConfigEx moveCirAbsoluteConfig)
        {
            try
            {
                ret = ProCon.YKM_MoveCircularAbsoluteEx(m_GroupIndex, moveCirAbsoluteConfig);
                return ret == RetCode.RET_OK;
            }
            catch (Exception ex)
            {

                return false;
            }


        }
        public bool DeInit()
        {
            try
            {
                ret = ProCon.YKM_DeInitGroup(m_GroupIndex);
                return ret == RetCode.RET_OK;
            }
            catch
            {
                return false;
            }
        }

        public bool Start()
        {
            try
            {
                ret = ProCon.YKM_StartGroup(m_GroupIndex);
                return ret == RetCode.RET_OK;
            }
            catch
            {
                return false;
            }
        }

        public bool ClearWarn()
        {
            try
            {
                ret = ProCon.YKM_ClearGroupWarn(m_GroupIndex);
                return ret == RetCode.RET_OK;
            }
            catch
            {
                return false;
            }
        }

        public bool GetStatus(out YKM_GroupStatus GroupStatus)
        {
            YKM_GroupStatus l_GroupStatus = new YKM_GroupStatus();
            try
            {
                ret = ProCon.YKM_GetGroupStatus(m_GroupIndex, out l_GroupStatus);
                GroupStatus = l_GroupStatus;
                return ret == RetCode.RET_OK;
            }
            catch
            {
                GroupStatus = l_GroupStatus;
                return false;
            }
        }

    }












}
