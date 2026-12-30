using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.IO.Ports;

namespace AttachMachine
{
    public class C_DeltaTemControl
    {
        //读2个数据指令： XXH（仪表地址）+ 03H（读指令功能码）+ 00H XXH（参数代号地址） + 00H 02H（读取数据长度） +  CRC（校验码,高8位和低8位，共16位）
        //写数据指令：   XXH（仪表地址）+ 06H（写指令功能码）+ 00H 01H（参数代号地址） + 03H E8H（数据值） +  CRC（校验码,高8位和低8位，共16位）

        private SerialPort YDCom = null;

        public bool bConnect = false;

        public string SerialName = "COM2";

        public bool OpenDevice()
        {
            YDCom = new SerialPort();
            YDCom.PortName = SerialName;
            YDCom.BaudRate = 9600;           //波特率应设置为9600或19200
            YDCom.DataBits = 8;              //数据位 7位
            YDCom.StopBits = StopBits.One;   //1或2个停止位
            YDCom.Parity = Parity.None;      //无奇偶校验位，仪表地址范围0~80，MODBUS模式下多路表只占1个地址
            YDCom.Handshake = Handshake.None;
            YDCom.WriteTimeout = 1000;
            YDCom.ReadTimeout = 1000;
            YDCom.Encoding = Encoding.ASCII;  //设置编码格式是 ASCII （LXH  2025年2月21日）

            if (!YDCom.IsOpen)
            {
                try
                {
                    YDCom.Open();
                }
                catch (Exception e)
                {
                    string strVal = e.Message;
                    return false;
                }
                return true;
            }
            return true;
        }

        // 关闭设备
        public bool CloseDevice()
        {
            try
            {
                YDCom.Close();
            }
            catch (Exception e)
            {
                string strVal = e.Message;
                return false;
            }
            return true;
        }



        /// <summary>
        /// 计算校验码
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public byte[] CRC16(byte[] data)
        {
            ushort crc = 0xFFFF;
            for (int i = 0; i < data.Length; i++)
            {
                crc ^= (ushort)data[i];
                for (int j = 0; j < 8; j++)
                {
                    if ((crc & 0x0001) != 0)
                    {
                        crc >>= 1;
                        crc ^= 0xA001;
                    }
                    else
                    {
                        crc >>= 1;
                    }
                }
            }
            return BitConverter.GetBytes(crc);
            //return new byte[] { (byte)(crc & 0xFF), (byte)(crc >> 8) };   //转化为 Byte[]
        }

        /// <summary>
        /// 计算校验码
        /// </summary>
        /// <param name="data">数据</param>
        /// <param name="offset">起始位</param>
        /// <param name="length">长度</param>
        /// <returns></returns>
        public byte[] CRC16(byte[] data, int offset, int length)
        {
            ushort crc = 0xFFFF;
            for (int i = offset; i < length; i++)
            {
                crc ^= (ushort)data[i];
                for (int j = 0; j < 8; j++)
                {
                    if ((crc & 0x0001) != 0)
                    {
                        crc >>= 1;
                        crc ^= 0xA001;
                    }
                    else
                    {
                        crc >>= 1;
                    }
                }
            }
            return new byte[] { (byte)(crc & 0xFF), (byte)(crc >> 8) };   //转化为 Byte[]
        }




        public bool SendModBusCmd(byte[] cmdVal, ref byte[] 温控器返回值)
        {
            try
            {
                if (!YDCom.IsOpen)
                {
                    YDCom.Open();
                }
                YDCom.DiscardOutBuffer();
                YDCom.DiscardInBuffer();
                YDCom.Write(cmdVal, 0, cmdVal.Length);
                System.Threading.Thread.Sleep(500);
                YDCom.Read(温控器返回值, 0, 温控器返回值.Length);  //指令结束以后，读取缓冲区中的数据
            }
            catch (Exception e)
            {
                string strVal = e.Message;
                YDCom.Close();
                return false;
            }
            finally
            {
            }
            return true;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="仪表地址"></param>
        /// <param name="参数地址">温度写入地址 4097</param>
        /// <param name="设定温度值"></param>
        /// <param name="当前设定温度值"></param>
        /// <returns></returns>
        public bool WriteModBus设定温度值(byte 仪表地址, int 参数地址,double 设定温度值, ref double 当前设定温度值)
        {
            if (!bConnect)
            {
                return false;
            }
            bool bRet = false;
            byte[] command = new byte[8];
            //仪表地址
            command[0] = 仪表地址;
            //功能代码（写指令0x06）
            command[1] = 0x06;
            //参数代号地址（4097(0x10 0x01)     高位在前：command[2] 为 0x10，    低位在后：command[3]为 0x01）
            byte[] byte参数地址 = BitConverter.GetBytes(参数地址);
            command[2] = byte参数地址[1];
            command[3] = byte参数地址[0];   //写温度设置值SP1时，参数代号地址为0x00 0x00
            //参数值：（高位在前：command[4] 0x03，  低位在后：command[5] 为 0xE8）比如100度（十进制1000，十六进制 0x03 0xE8）
            int 参数值 = (int)(设定温度值 * 10);
            byte[] byte参数值 = BitConverter.GetBytes(参数值);
            command[4] = byte参数值[1];
            command[5] = byte参数值[0];
            //计算Modbus校验码（高位在前：command[6] 0x00，    低位在后：command[7] 0x00）
            byte[] commandEx = { command[0], command[1], command[2], command[3], command[4], command[5] };
            byte[] byte校验码数组 = CRC16(commandEx);   //byte校验码数组[1]是
            command[6] = byte校验码数组[0];   //低位在前，高位在后
            command[7] = byte校验码数组[1];

            //判断CRC校验码是否正确
            byte[] crc16Temp = CRC16(command, 0, command.Length - 2);
            if (crc16Temp[0] != command[command.Length - 2] && crc16Temp[1] != command[command.Length - 1])
            {
                return false;
            }
            //发送指令
            byte[] 温控器返回值 = new byte[8];   //返回值是 8个字节
            bRet = SendModBusCmd(command, ref 温控器返回值);
            if (bRet)
            {
                byte[] 温度值 = new byte[2];
                温度值[0] = 温控器返回值[5];  //低位
                温度值[1] = 温控器返回值[4];  //高位
                int 返回温度值 = BitConverter.ToInt16(温度值, 0);
                if (设定温度值 * 10 == 返回温度值)
                {
                    当前设定温度值 = 返回温度值 / 10.0;
                    return true;
                }
                else
                {
                    当前设定温度值 = 0;
                    return false;
                }
            }
            else
            {

            }
            return bRet;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="仪表地址"></param>
        /// <param name="参数地址">温度读取地址 4096</param>
        /// <param name="当前温度值"></param>
        /// <returns></returns>
        public bool ReadModBus当前温度值(byte 仪表地址, int 参数地址, ref double 当前温度值)
        {
            if (!bConnect)
            {
                return false;
            }

            bool bRet = false;
            byte[] command = new byte[8];  //发送数据 8个字节
            //仪表地址
            command[0] = 仪表地址;
            //功能代码（读指令03H）
            command[1] = 0x03;
            //参数代号  //读取温度值时，地址为：4096( 0x10 0x00) 高位在前：command[2] 为 0x10，    低位在后：command[3]为 0x00
            byte[] byte参数地址 = BitConverter.GetBytes(参数地址);
            command[2] = byte参数地址[1];  
            command[3] = byte参数地址[0];
            //读取数据长度
            command[4] = 0x00;
            command[5] = 0x01;
            //计算Modbus校验码（高位在前：command[6] 0x00，    低位在后：command[7] 0x00）
            byte[] commandEx = { command[0], command[1], command[2], command[3], command[4], command[5] };
            byte[] byte校验码数组 = CRC16(commandEx);   //byte校验码数组
            command[6] = byte校验码数组[0];   //低位在前，高位在后
            command[7] = byte校验码数组[1];

            //判断CRC校验码是否正确
            byte[] crc16Temp = CRC16(command, 0, command.Length - 2);
            if (crc16Temp[0] != command[command.Length - 2] && crc16Temp[1] != command[command.Length - 1])
            {
                return false;
            }
            //发送指令
            byte[] 温控器返回值 = new byte[7];   //返回值是 7个字节    
            bRet = SendModBusCmd(command, ref 温控器返回值);
            if (bRet)
            {
                byte[] 温度值 = new byte[2];
                温度值[0] = 温控器返回值[4];  //
                温度值[1] = 温控器返回值[3];  //
                int 返回值 = BitConverter.ToInt16(温度值, 0);
                当前温度值 = 返回值 / 10.0;
            }
            else
            {
                当前温度值 = 0.0;
            }
            return bRet;
        }

    }
}
