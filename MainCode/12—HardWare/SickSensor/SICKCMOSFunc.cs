using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Ports;

namespace AttachMachine
{
    class SICKCMOSFunc:CMOSCtrl
    {
        SerialPort SICKPort= new SerialPort();
        public override int OpenCMOSDevice(string strComNum)
        {  
            int nRet = -1;
            if (!SICKPort.IsOpen)
            {
                try
                {
                    SICKPort.BaudRate = 9600;
                    SICKPort.DataBits = 8;
                    SICKPort.PortName = strComNum;
                    SICKPort.StopBits = StopBits.One;
                    SICKPort.Parity = Parity.None;
                    SICKPort.ReadTimeout = 100;
                    SICKPort.WriteTimeout = 100;
                    SICKPort.Open();
                    nRet = 0;//打开成功
                }
                catch (Exception e)
                {

                    nRet = -1;//打开失败
                    _errInfo_SICK = "TryCatch错误";
                    
                }
            }
            return nRet;
        }
        public override int CloseCMOSDevice()
        {
            int nRet = -1;           
            
                try
                {
                    if (SICKPort.IsOpen)
                    {
                        SICKPort.Close();
                        //SICKPort.Dispose();
                    }
                    nRet = 0;
                }
                catch (Exception)
                {

                    nRet = -1;
                    _errInfo_SICK = "TryCatch错误";
                }

            
            return nRet;
        }
        public override int Write_SingleMeasure()
        {                     
            byte[] bufferToBCC = new byte[3] {  0x43, 0xB0, 0x01};
            byte[] buffer = new byte[] { 0x02, 0x43, 0xB0, 0x01, 0x03, measureBCC(bufferToBCC) };
            int nRet = Write(buffer);          
            return nRet;
        }
        public override int Read_SingleValue(out double singleValue,out byte[] singleValueBuffer)
        {
            int nRet = -1;
            singleValue = -99;
            singleValueBuffer = new byte[] { 0, 0 };
            try
            {

                if (!SICKPort.IsOpen)
                {
                    SICKPort.Open();
                }
                byte[] buffer = new byte[20];  
                while(SICKPort.BytesToRead<6)
                {
                    if (SICKPort.ReadTimeout>=100)
                    {
                        _errInfo_SICK = "读取超时";
                        return -1;               
                    }
                }            
                SICKPort.Read(buffer, 0, buffer.Length);
                if (buffer[1] == 0x06)
                {
                    int startInx = 0;
                    for (int i = 0; i < buffer.Length; i++)
                    {
                        if (buffer[i] == 0x2 && buffer[i + 1] == 0x06)
                        {
                            if (buffer[i + 4] == 0x3)
                            {
                                startInx = i;
                                break;
                            }
                        }
                    }
                    double singleValue0X = Convert.ToDouble(Convert.ToInt64(buffer[startInx + 3]) + Convert.ToInt64(buffer[startInx + 2] * 256));
                    singleValueBuffer = new byte[] { buffer[startInx + 2], buffer[startInx + 3] };
                    
                    if (singleValue0X < 60000)
                    {
                        singleValue = singleValue0X / 100;//OD1-B035

                    }
                    else
                    {
                        singleValue = (singleValue0X - 64036) / 100 - 15;//OD1-B035                  
                    }
                    if (singleValue>20||singleValue <-20)
                    {
                        singleValue = -99;
                        nRet = -1;
                        _errInfo_SICK = "测量值超出量程";
                    }
                    else
                    {
                        nRet = 0;
                    }

                    
                }
                else
                {
                    nRet = -1;
                    switch (buffer[2])
                    {

                        case 0x02:
                            _errInfo_SICK = "地址无效";
                            break;
                        case 0x04:
                            _errInfo_SICK = "BCC值无效";
                            break;
                        case 0x05:
                            _errInfo_SICK = "发送除了“C”，“W”，“R”外的无效命令";
                            break;
                        case 0x06:
                            _errInfo_SICK = "设置值无效（超出规格）";
                            break;
                        case 0x07:
                            _errInfo_SICK = "设置值无效（超出范围）";
                            break;
                        default:
                            _errInfo_SICK = "未知错误";
                            break;
                    }

                }
            }
            catch (Exception e)
            {
                nRet = -1;
                _errInfo_SICK = "TryCatch错误";
            }
            SICKPort.DiscardInBuffer();
            return nRet; 
        }
        public override int Write_StartRealtimeMeasure_SICKnot()
        {
            return -1;
        }
        public override void Read_RealtimeValue_SICKnot()
        {
            return ;
        }
        public override int Write_StopRealtimeMeasure_SICKnot()
        {
            return -1;
        }
        public override int Write_SetZeroDrop()
        {


            byte[] bufferToBCC = new byte[3] { 0x43, 0xA1, 0x00 };
            byte[] buffer = new byte[] { 0x02, 0x43, 0xA1, 0x00, 0x03, measureBCC(bufferToBCC) };
            int nRet = Write(buffer);
            return nRet;

        }
  
        public override int Write_SetZeroStep1_OPTEXnot()
        {
            byte[] bufferToBCC = new byte[3] { 0x52, 0x41, 0x12 };
            byte[] buffer = new byte[] { 0x02, 0x52, 0x41, 0x12, 0x03, measureBCC(bufferToBCC) };
            int nRet = Write(buffer);
            return nRet;
        }
        public override int Write_SetZeroStep2_OPTEXnot(byte[] zeroDrop)
        {
            byte[] bufferToBCC = new byte[3] { 0x57, zeroDrop[0], zeroDrop[1] };
            byte[] buffer = new byte[] { 0x02, 0x57, zeroDrop[0], zeroDrop[1], 0x03, measureBCC(bufferToBCC) };
            int  nRet = Write(buffer);
            return nRet;
        }
        public override int Write_SetZeroStep3_OPTEXnot()
        {
            byte[] bufferToBCC = new byte[3] { 0x43, 0xA0, 0x00 };
            byte[] buffer = new byte[] { 0x02, 0x43, 0xA0, 0x00, 0x03, measureBCC(bufferToBCC) };
            int  nRet = Write(buffer);
            return nRet;
        }
       
        public override int Read_WriteBoolSuccessOrNot()
        {
            int nRet = -1;         
            try
            {

                if (!SICKPort.IsOpen)
                {
                    SICKPort.Open();
                }
                while (SICKPort.BytesToRead < 3)
                {
                    if (SICKPort.ReadTimeout >= 100)
                    {
                        _errInfo_SICK = "读取超时错误";
                        return -1;
                    }
                }
                byte[] buffer = new byte[20];
                //CMOSPort.DiscardInBuffer();
                SICKPort.Read(buffer, 0, buffer.Length);
                if (buffer[1]==0x06)
                {
                    nRet = 0;

                }
                else
                {
                    nRet = -1;
                    switch (buffer[2])
                    {

                        case 0x02:
                            _errInfo_SICK = "地址无效";
                            break;
                        case 0x04:
                            _errInfo_SICK = "BCC值无效";
                            break;
                        case 0x05:
                            _errInfo_SICK = "发送除了“C”，“W”，“R”外的无效命令";
                            break;
                        case 0x06:
                            _errInfo_SICK = "设置值无效（超出规格）";
                            break;
                        case 0x07:
                            _errInfo_SICK = "设置值无效（超出范围）";
                            break;
                        default:
                            _errInfo_SICK = "未知错误";
                            break;
                    }

                }
                
                
            }
            catch (Exception)
            {
                _errInfo_SICK = "TryCatch错误";
                nRet = -1;
            }
            return nRet;
        }
        public override int Write_MFTeach_SICKnot()
        {
            return -1;
        }
        public override int Write_ResetZeroDrop()
        {

            byte[] bufferToBCC = new byte[3] { 0x43, 0xA1, 0x01 };
            byte[] buffer = new byte[] { 0x02, 0x43, 0xA1, 0x01, 0x03, measureBCC(bufferToBCC) };
            int nRet = Write(buffer);
            return nRet;
        }
        private byte measureBCC(byte[] buffer)
        {
            byte bccBuffer = 0x0;
            for (int i = 0; i < buffer.Length ; i++)
            {
                bccBuffer ^=buffer[i];
            }
            return bccBuffer;
        }
        /// <summary>
        /// 写入指令封装
        /// </summary>
        /// <param name="buffer"></param>
        /// <returns></returns>
        private int Write(byte[] buffer)
        {
            int nRet = -1;
            try
            {
                if (!SICKPort.IsOpen)
                {
                    try
                    {
                        SICKPort.Open();
                    }
                    catch (Exception e)
                    {
                        _errInfo_SICK = "串口重开时错误";
                        nRet = -1;
                    }
                }
                SICKPort.DiscardOutBuffer();
                SICKPort.DiscardInBuffer();
                //byte[] WDOD1 = new byte[6] { 0x02, 0x43, 0xB0, 0x01, 0x03, 0xF2 };//WD字节数组，发送指令，02 43 B0 01 03 F2 
                SICKPort.Write(buffer , 0, buffer.Length);
               
                nRet = 0;

            }
            catch (Exception e)
            {
                _errInfo_SICK = "TryCatch错误";
                nRet = -1;
            }

            return nRet;
        }
       
    }
}
