using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Ports;

namespace AttachMachine.HardWare
{
    public class PressureSensor
    {
        //PC库错误码
        enum ERR_CODE_SYLC
        {
            ERR_NOERR_SYLC = 0,					 //成功 
            ERR_NOTFIND_SYLC = -1,				//COM 口没有找到
            ERR_PARAERR_SYLC = -2,				//参数设定错误
            ERR_TIMEOUT_SYLC = -3,				//超时
            ERR_CONNECT_TOOMANY_SYLC = -4,		//多次打开   
            ERR_UNKNOWN_SYLC = -5,				//未知错误
            ERR_CMDBK_SYLC = -6                 //通讯检验错误
        };

        public SerialPort PressureControl = null;

        // 打开设备
        /// <summary>
        /// 打开串口设备
        /// </summary>
        /// <param name="strComNum">串口号</param>
        /// <returns>是否打开成功</returns>
        public int OpenDevice(string strComNum)
        {
            int nRet = 0;
            PressureControl = new SerialPort();
            PressureControl.PortName = strComNum;
            PressureControl.BaudRate = 9600;
            PressureControl.DataBits = 8;
            PressureControl.StopBits = StopBits.One;
            PressureControl.Parity = Parity.None;
            PressureControl.Handshake = Handshake.None;
            PressureControl.WriteTimeout = 1000;
            PressureControl.ReadTimeout = 1000;
            if (!PressureControl.IsOpen)
            {
                try
                {
                    PressureControl.Open();
                }
                catch (Exception e)
                {
                    string strVal = e.Message;
                    nRet = -1;//COM 口没有找到
                    return nRet;
                }
                nRet = 0; //成功 

            }
            return nRet;
        }

        // 关闭设备
        public int CloseDevice()
        {
            int nRet = 0;
            try
            {
                PressureControl.Close();
            }
            catch (Exception e)
            {
                string strVal = e.Message;
                nRet = -5;//未知错误
                return nRet;
            }
            nRet = 0; //成功 
            return nRet;
        }

        //设置波特率命令
        public int SetBaudRate()
        {
            int nRet;
            byte[] command = new byte[8];
            
            command[0] = 0xFE;	
            command[1] = 0x01;	
            command[2] = 0x02;	
            command[3] = 0x07;	
            command[4] = 0xCF;
            command[5] = 0xFC;
            command[6] = 0xCC;
            command[7] = 0xFF;
            nRet = Write(command);
            PressureControl.BaudRate = 115200;
            return nRet;
        }

        //判断设置波特率是否成功
        public bool SetBaudRateBack(ref string buf)
        {
            try
            {
                int ret;
                byte[] buffer = new byte[8];
                ret = Read(ref buffer);
                if (ret == 0)
                {
                    for (int i = 0; i < buffer.Length; i++)
                    {
                        buf = buf + Convert.ToString(buffer[i], 16) + "    ";
                    }
                    if (buffer[0] == 0xFE && buffer[1] == 0x02
                        && buffer[2] == 0xF2 && buffer[3] == 0x01
                        && buffer[4] == 0xCF && buffer[5] == 0xFC
                        && buffer[6] == 0xCC && buffer[7] == 0xFF)
                    {
                        PressureControl.BaudRate = 115200;
                    }
                    else
                    {
                        PressureControl.BaudRate = 115200;
                        return false;
                    }
                }
            }
            catch (Exception e)
            {
                return false;
            }
            PressureControl.DiscardInBuffer();
            return true;
        }

        //向控制器发送读测量值命令
        public int ReadValeOnceSend()
        {
            int nRet;
            byte[] command = new byte[7];

            command[0] = 0xFE;	
            command[1] = 0x01;	
            command[2] = 0x20;	
            command[3] = 0xCF;
            command[4] = 0xFC;
            command[5] = 0xCC;
            command[6] = 0xFF;
            nRet = Write(command);
            return nRet;
        }

        //读取控制器返回的压力数值
        /// <summary>
        /// 读取控制器返回的压力数值
        /// </summary>
        /// <param name="Vale">控制器返回的压力数值</param>
        /// <param name="buf">控制器返回的字符串数据</param>
        /// <returns>返回格式是否正确</returns>
        public bool ReadReceiveValeOnce(ref double Vale, ref string buf)
        {
            try
            {
               int ret;
                byte[] buffer = new byte[11];
                ret = Read(ref buffer);
                if (ret == 0)
                {
                    for (int i = 0; i < buffer.Length; i++)
                    {
                        buf = buf + Convert.ToString(buffer[i], 16) + "    ";
                    }
                    if (buffer[0] == 0xFE && buffer[1] == 0x01
                        && buffer[2] == 0x20 && buffer[7] == 0xCF
                        && buffer[8] == 0xFC && buffer[9] == 0xCC
                        && buffer[10] == 0xFF)
                    {
                        Vale =
                            (Convert.ToInt64(buffer[6])*1 +
                            Convert.ToInt64(buffer[5]) * 255 +
                            Convert.ToInt64(buffer[4]) * 65535 +
                            Convert.ToInt64(buffer[3]) * 16777215
                            );
                        if (Vale > 2147483647)
                        {
                            Vale = (Vale - 4294966531)/10;
                        }
                        else
                        {
                            Vale = Vale / 10;
                        }
                    }
                    else
                    { return false; }
                }
            }
            catch (Exception e)
            {
                return false;
            }
            PressureControl.DiscardInBuffer();
            return true;
        }

        //发送握手命令
        public int ShakeHandle()
        {
            int nRet = 0;
            byte[] command = new byte[7];

            command[0] = 0xFE;	
            command[1] = 0x01;	
            command[2] = 0x00;	
            command[3] = 0xCF;	
            command[4] = 0xFC;
            command[5] = 0xCC;
            command[6] = 0xFF;
            nRet = Write(command);
            return nRet;
        }

        //判断握手是否成功
        public bool Read_ShakeHandle(ref string buf)
        {
            try
            {
                int ret;
                byte[] buffer = new byte[7];
                ret = Read(ref buffer);
                if (ret == 0)
                {
                    for (int i = 0; i < buffer.Length; i++)
                    {
                        buf = buf + Convert.ToString(buffer[i], 16) + "    ";
                    }
                    if (buffer[0] == 0xFE && buffer[1] == 0x01
                        && buffer[2] == 0xF1 && buffer[3] == 0xCF
                        && buffer[4] == 0xFC && buffer[5] == 0xCC
                        && buffer[6] == 0xFF)
                    {
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception e)
            {
                return false; 
            }
            PressureControl.DiscardInBuffer();
            return true;
        }

        //控制器参数解锁命令
        public int Unlock()
        {
            int nRet = 0;
            byte[] command = new byte[9];

            command[0] = 0xFE;	
            command[1] = 0x01;	
            command[2] = 0x10;	
            command[3] = 0x5A;	
            command[4] = 0xA5;
            command[5] = 0xCF;
            command[6] = 0xFC;
            command[7] = 0xCC;
            command[8] = 0xFF;
            nRet = Write(command);
            return nRet;
        }

        //判断控制器是否解锁成功
        public bool Read_Unlock(ref string buf)
        {
            try
            {
                
                int ret;
                byte[] buffer = new byte[8];
                ret = Read(ref buffer);
                if (ret == 0)
                {
                    for (int i = 0; i < buffer.Length; i++)
                    {
                        buf = buf + Convert.ToString(buffer[i], 16) + "    ";
                    }
                    if (buffer[0] == 0xFE && buffer[1] == 0x01
                        && buffer[2] == 0xF2 && buffer[3] == 0x01 && buffer[4] == 0xCF
                        && buffer[5] == 0xFC && buffer[6] == 0xCC
                        && buffer[7] == 0xFF)
                    {

                    }
                    else
                    { return false; }
                }
            }
            catch (Exception e)
            {
                return false;
            }

            PressureControl.DiscardInBuffer();
            return true;
        }

        //向串口发送数据
        private int Write(byte[] buffer)
        {
            int nRet = -1;
            try
            {
                if (!PressureControl.IsOpen)
                {
                    try
                    {
                        PressureControl.Open();
                    }
                    catch (Exception e)
                    {
                        nRet = -1;
                    }
                }
                PressureControl.DiscardOutBuffer();
                PressureControl.DiscardInBuffer();
                PressureControl.Write(buffer, 0, buffer.Length);

                nRet = 0;

            }
            catch (Exception e)
            {
                nRet = -1;
            }

            return nRet;
        }

        //从串口读取数据
        private int Read(ref byte[] buffer)
        {
            int nRet = -1;
            try
            {
                if (!PressureControl.IsOpen)
                {
                    PressureControl.Open();
                }
                while (PressureControl.BytesToRead < buffer.Length)
                {
                    if (PressureControl.ReadTimeout >= 500)
                    {
                        return nRet;
                        // "读取超时";
                    }
                }
                PressureControl.Read(buffer, 0, buffer.Length);
                nRet = 0;
            }
            catch (Exception e)
            {
                return nRet;
            }
            PressureControl.DiscardInBuffer();
            return nRet;
        }
      
        
    }
}
