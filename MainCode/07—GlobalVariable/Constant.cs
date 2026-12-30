//时间：20230913
//常量设置
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AttachMachine
{
    
    class Constant
    {
        public static  uint IoOn = 1, IoOff = 0;       //雷赛IO信号，输出0为有效
        public static  int ServoOn = 1, ServoOff = 0;  //Servo信号

        /// <summary>
        /// Modbus异常状态标记（对应-1，ushort的最大值65535）
        /// </summary>
        public const ushort MODBUS_EXCEPTION_VALUE = 65535; // 等价于 (ushort)-1
    }

}
