using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
   public abstract  class CMOSCtrl
    {

        protected double _realtimeValue_SICKnot;       

        public double RealtimeValue_SICKnot
        {
            get
            {
                if (_realtimeValue_SICKnot > 34)
                {
                    return -99;
                }
                return _realtimeValue_SICKnot;
            }           
        }
        /// <summary>
        /// 错误代码，sick可用
        /// </summary>
        public string ERRInfo_SICK
        {
            get
            {
                return _errInfo_SICK;
            }           
        }

        protected  string _errInfo_SICK;
        public string ERRInfo_OPTEX
        {
            get
            {
                return _errInfo_OPTEX;
            }
        }

        protected string _errInfo_OPTEX;

        /// <summary>
        /// 打开设备
        /// </summary>
        /// <param name="strComNum">端口号</param>
        /// <returns>返回0：成功；返回-1：失败</returns>
        public abstract int OpenCMOSDevice(string strComNum);

        /// <summary>
        /// 关闭设备
        /// </summary>
        /// <returns>返回0：成功；返回-1：失败</returns>
        public abstract int CloseCMOSDevice();

        /// <summary>
        /// 向端口写入读取设备单个测量值的报文
        /// </summary>
        /// <returns>返回0：成功；返回-1：失败</returns>
        public abstract int Write_SingleMeasure();

        /// <summary>
        /// 读取设备返回的单个测量值
        /// </summary>
        /// <param name="singleValue">单次测量值</param>
        /// <param name="singleValueBuffer">测量值字节类型，SICK设定零点用</param>
        /// <returns>返回0：成功；返回-1：失败</returns>
        public abstract int Read_SingleValue(out double singleValue ,out byte[] singleValueBuffer);

        /// <summary>
        /// 向端口写入读取设备实时测量值得报文；现仅支持OPTEX传感器，SICK会一直返回-1
        /// </summary>
        /// <returns>返回0：成功；返回-1：失败</returns>
        public abstract int Write_StartRealtimeMeasure_SICKnot();

        /// <summary>
        /// 读取设备返回的实时测量值，现仅支持OPTEX传感器，SICK会无反应
        /// </summary>
        public abstract void Read_RealtimeValue_SICKnot();

        /// <summary>
        /// 向端口写入停止实时测量的报文，现仅支持OPTEX传感器，SICK会一直返回-1
        /// </summary>
        /// <returns>返回0：成功；返回-1：失败</returns>
        public abstract int  Write_StopRealtimeMeasure_SICKnot();

        /// <summary>
        /// 向端口写入设定零点的报文
        /// </summary>
        /// <param name="zeroDrop">sick用</param>
        /// <returns>返回0：成功；返回-1：失败</returns>
        public abstract int Write_SetZeroDrop();

        /// <summary>
        /// 读取写入BOOL类型命令是否成功
        /// </summary>
        /// <returns>返回0：成功；返回-1</returns>
        public abstract int Read_WriteBoolSuccessOrNot();

        /// <summary>
        /// 打开示教，OPTEX设定零点第一步
        /// </summary>
        /// <returns>返回0：成功；返回-1</returns>
        public abstract int Write_MFTeach_SICKnot();

        /// <summary>
        /// 写入取消零点的报文,optex用
        /// </summary>
        /// <returns>返回0：成功；返回-1</returns>
        public abstract int Write_ResetZeroDrop();

        public abstract int Write_SetZeroStep1_OPTEXnot();
        public abstract int Write_SetZeroStep2_OPTEXnot(byte[] zeroDrop);
        public abstract int Write_SetZeroStep3_OPTEXnot();
        
    }
}
