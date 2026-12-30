using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AttachMachine
{
    abstract class PLCCtrl
    {
        //PC库错误码
        public enum ERR_CODE
        {
            NOERR = 0,				//成功      
            NOTFIND = -1,			//COM 口没有找到
            PARAERR = -2,			//COM 口参数设定错误
            TIMEOUT = -3,			//COM 口链接超时
            CONNECT_TOOMANY = -4,	//COM 口多次链接
            PLCCODE_ERR = -5,           //PLC 软元件编号错误
            PLCCMD_ERR = -6,            //PLC 命令出错
            UNKNOWN = -7,		   //未知错误
        };


        public string TypeName { set; get; }
        // 打开设备
        public abstract int OpenDevice(string strComNum);

          // 关闭设备
        public abstract int CloseDevice();

        // connect PLC
        public abstract int ConnectSignal();

        // set R Value
        public abstract int SetRVal(int nAddr, int nBit, int nVal);

        // get R Value
        public abstract bool GetRVal(int nAddr, int nBit);

        // set MR Value
        public abstract int SetMRVal(int nAddr, int nBit, int nVal);

        // get MR Value
        public abstract bool GetMRVal(int nAddr, int nBit);

        // set DM16 Value
        public abstract int SetDM16Val(int nAddr, int nVal);

        // get DM16 bit Value
        public abstract int GetDM16Val(int nAddr);

        // set DM32 Value
        public abstract int SetDM32Val(int nAddr, int nVal);

        // get DM32 bit Value
        public abstract int GetDM32Val(int nAddr);

        //set target Val
        public abstract int SetTimer(int nAddr, int nVal);

        //get target Val
        public abstract int GetTimer(int nAddr);

        //get current Val
        public abstract int GetTimerCurVal(int nAddr);

        //set target Val
        public abstract int SetCounter(int nAddr, int nVal);

        //get target Val
        public abstract int GetCounter(int nAddr);

        //get current Val
        public abstract int GetCounterCurVal(int nAddr);
    }
}
