using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO.Ports;

/************台达PLC***********/
/*******使用COM1,232协议进行通讯*****/
namespace AttachMachine
{
    class DeltaPLCCtrl : PLCCtrl
    {
        //private const int RAddrBase = 0;        //R起始基地址
        //private const int RAddrEnd = 599;       //R结束地址
        private const int MRAddrBase = 0x0800;     //MR起始基地址
        private const int MRAddrEnd = 0x09FF;      //MR结束地址
        private const int DMAddrBase = 0x1000 + 300;   //DM起始基地址
        private const int DMAddrEnd = 0x10FF + 300;    //DM结束地址
        private const int TIMERAddrBase = 0x0600;    //Timer起始基地址
        private const int TIMERAddrEnd = 0x06FF;   //Timer结束地址
        //private const int COUNTERAddrBase = 0;    //Counter起始基地址
        //private const int COUNTERAddrEnd = 255;   //Counter结束地址
        private SerialPort DeltaCom = null;
        public bool TranData2Ascii(byte[] src, out byte[] dst)
        {
            dst = new byte[src.Length * 2];
            for (int i = 0; i < src.Length; i++)
            {
                int High = src[i] >> 4 & 0x0F;
                int HighVal = High < 10 ? (High + '0') : (High + 'A' - 10);
                dst[2 * i] = (byte)HighVal;

                int Low = src[i] & 0x0F;
                int LowVal = Low < 10 ? (Low + '0') : (Low + 'A' - 10);
                dst[2 * i + 1] = (byte)LowVal;
            }
            return true;
        }

        public bool TranAscii2Int16(byte[] src, out int dst)
        {
            dst = 0;
            if (src.Length != 2)
            {
                return false;
            }

            int High = src[0] - '0';
            if (High > 9)
            {
                High = src[0] - ('A' - 10);
            }

            int Low = src[1] - '0';
            if (Low > 9)
            {
                Low = src[1] - ('A' - 10);
            }

            dst = (High << 4) + Low;

            return true;
        }
        /// <summary>
        /// 纵向校验
        /// </summary>
        /// <param name="sData"></param>
        /// <param name="strLRC"></param>
        /// <returns></returns>
        public bool ComputerLRC(string sData, out byte[] strLRC)
        {
            strLRC = new byte[2];
            if (sData.Length % 2 != 0)
            {
                return false;
            }

            int nSum = 0;
            byte[] Tmp = new byte[2];
            int nV = 0;
            for (int i = 0; i < sData.Length; i += 2)
            {
                //两个Ascii码合成一个字符
                Tmp[0] = (byte)sData[i];
                Tmp[1] = (byte)sData[i + 1];
                TranAscii2Int16(Tmp, out nV);
                nSum += nV;
            }

            nSum -= 1;
            int nOut = (~nSum) & 0xFF;

            int High = nOut >> 4 & 0x0F;
            int HighVal = High < 10 ? (High + '0') : (High + 'A' - 10);

            int Low = nOut & 0x0F;
            int LowVal = Low < 10 ? (Low + '0') : (Low + 'A' - 10);

            strLRC[0] = (byte)HighVal;
            strLRC[1] = (byte)LowVal;

            return true;
        }
        // 打开设备
        public override int OpenDevice(string strComNum)
        {
            TypeName = "Delta";
            int nRet = 0;
            DeltaCom = new SerialPort();
            DeltaCom.PortName = strComNum;
            DeltaCom.BaudRate = 9600;
            DeltaCom.DataBits = 7;
            DeltaCom.StopBits = StopBits.One;
            DeltaCom.Parity = Parity.Even;
            DeltaCom.Handshake = Handshake.None;
            DeltaCom.WriteTimeout = 1000;
            DeltaCom.ReadTimeout = 1000;
            if (!DeltaCom.IsOpen)
            {
                try
                {
                    DeltaCom.Open();
                }
                catch (Exception e)
                {
                    string strVal = e.Message;
                    nRet = -1;//COM 口没有找到
                    return nRet;
                }
                nRet = 0;//成功    
            }
            return nRet;
        }

        // 关闭设备
        public override int CloseDevice()
        {
            int nRet = 0;
            try
            {
                DeltaCom.Close();
            }
            catch (Exception e)
            {
                string strVal = e.Message;
                return (int)ERR_CODE.UNKNOWN;//未知错误
            }
            nRet = 0;//成功    
            return nRet;
        }

        // connect PLC
        public override int ConnectSignal()
        {
            ///****ASCII Mode****/
            //STX  Address  Function  Data  LRC  End
            //1 byte  1 byte  1 byte  1~32 bytes  1 byte 2 bytes

            int nRet = 0;
            byte[] command = System.Text.Encoding.ASCII.GetBytes(":010106140025BF\x0d\x0a");//sting类型转换为ASCII码

            byte[] temp = new byte[21];
            try
            {
                if (!DeltaCom.IsOpen)
                {
                    DeltaCom.Open();
                }
                DeltaCom.DiscardOutBuffer();  //清除buffer
                DeltaCom.DiscardInBuffer();
                DeltaCom.Write(command, 0, command.Length);
                System.Threading.Thread.Sleep(50);
                DeltaCom.Read(temp, 0, temp.Length);

                string str = System.Text.Encoding.Default.GetString(temp);

                if (temp[0] == 0x3A && temp[1] == '0')
                {
                    nRet = 0;//成功      
                }
                else
                {
                    nRet = -(int)ERR_CODE.UNKNOWN;//未知错误
                }
            }
            catch (Exception e)
            {
                string strVal = e.Message;
                nRet = -(int)ERR_CODE.UNKNOWN;//未知错误
                DeltaCom.Close();
            }
            finally
            {
            }
            return nRet;
        }

        // set R Value
        public override int SetRVal(int nAddr, int nBit, int nVal)
        {
            return (int)ERR_CODE.UNKNOWN;
        }

        // get R Value
        public override bool GetRVal(int nAddr, int nBit)
        {
            return false;
        }

        // set MR Value
        public override int SetMRVal(int nAddr, int nBit, int nVal)
        {
            return 0;
        }

        // get MR Value
        public override bool GetMRVal(int nAddr, int nBit)
        {
            return false;
        }

        // set DM16 Value
        public override int SetDM16Val(int nAddr, int nVal)
        {
            ///****ASCII Mode****/
            //STX  Address  Function  Data  LRC  End
            //1 byte  1 byte  1 byte  1~32 bytes  1 byte 2 bytes

            int nRealIndex = DMAddrBase + nAddr;
            if (nRealIndex > DMAddrEnd)
            {
                nRealIndex = DMAddrEnd;
            }

            int nRet = 0;
            byte[] temp = new byte[4];
            temp[0] = (byte)(nRealIndex >> 8 & 0xFF);//高8位 Starting Address Hi 
            temp[1] = (byte)(nRealIndex & 0xFF);//低8位 Starting Address Lo
            temp[2] = (byte)(nVal >> 8 & 0xFF);//Preset Data Hi 
            temp[3] = (byte)(nVal & 0xFF);//Preset Data Lo 

            byte[] tempTran;
            TranData2Ascii(temp, out tempTran);

            byte[] LRC;
            ComputerLRC("0106" + System.Text.Encoding.ASCII.GetString(tempTran), out LRC);
            string strLRC = System.Text.Encoding.ASCII.GetString(LRC); //纵向校验

            string StrCommand = ":0106" + System.Text.Encoding.ASCII.GetString(tempTran) + strLRC + "\x0d\x0a";
            byte[] command = System.Text.Encoding.ASCII.GetBytes(StrCommand);

            nRet = SendCmd(command);

            return nRet;
        }

        //读取多个DM数值
        public int GetDMVal(int nAddr, int NumOf16)
        {
            int nRet = (int)ERR_CODE.NOERR;
            int nVal = 0;

            int nRealIndex = DMAddrBase + nAddr;
            if (nRealIndex > DMAddrEnd)
            {
                nRealIndex = DMAddrEnd;
            }

            byte[] temp = new byte[4];
            temp[0] = (byte)(nRealIndex >> 8 & 0xFF);//Starting Address Hi
            temp[1] = (byte)(nRealIndex & 0xFF);//Starting Address Lo 
            temp[2] = 0x00;//Number of Points Hi 
            temp[3] = (byte)NumOf16;//Number of Points Lo  

            byte[] tempTran;
            TranData2Ascii(temp, out tempTran);

            byte[] LRC;
            ComputerLRC("0103" + System.Text.Encoding.ASCII.GetString(tempTran), out LRC);
            string strLRC = System.Text.Encoding.ASCII.GetString(LRC);

            string StrCommand = ":0103" + System.Text.Encoding.ASCII.GetString(tempTran) + strLRC + "\x0d\x0a";
            byte[] command = System.Text.Encoding.ASCII.GetBytes(StrCommand);

            nRet = ReadDMCmd(command, NumOf16, ref nVal);

            return nVal;
        }

        // get DM16 bit Value
        public override int GetDM16Val(int nAddr)
        {
            return GetDMVal(nAddr, 1);
        }

        // set DM32 Value
        public override int SetDM32Val(int nAddr, int nVal)
        {
            ///****ASCII Mode****/
            //STX  Address  Function  Data  LRC  End
            //1 byte  1 byte  1 byte  1~32 bytes  1 byte 2 bytes

            int nRealIndex = DMAddrBase + nAddr;
            if (nRealIndex > DMAddrEnd)
            {
                nRealIndex = DMAddrEnd;
            }

            int nRet = 0;
            byte[] temp = new byte[9];
            temp[0] = (byte)(nRealIndex >> 8 & 0xFF);//高8位 Starting Address Hi 
            temp[1] = (byte)(nRealIndex & 0xFF);//低8位 Starting Address Lo
            temp[2] = 0x00;//Number of Register Hi  
            temp[3] = 0x02;//Number of Register Lo  
            temp[4] = 0x04;//Byte Count 
            temp[5] = (byte)(nVal >> 8 & 0xFF); //Preset Data Lo 
            temp[6] = (byte)(nVal & 0xFF);      //Preset Data Lo 
            temp[7] = (byte)(nVal >> 24 & 0xFF);//Preset Data Hi 台达PLC高字节在后面
            temp[8] = (byte)(nVal >> 16 & 0xFF);//Preset Data Hi 
            byte[] tempTran;
            TranData2Ascii(temp, out tempTran);

            //计算效验码
            byte[] LRC;
            ComputerLRC("0110" + System.Text.Encoding.ASCII.GetString(tempTran), out LRC);
            string strLRC = System.Text.Encoding.ASCII.GetString(LRC);

            string StrCommand = ":0110" + System.Text.Encoding.ASCII.GetString(tempTran)
                + System.Text.Encoding.ASCII.GetString(LRC) + "\x0d\x0a";
            byte[] command = System.Text.Encoding.ASCII.GetBytes(StrCommand);

            nRet = SendCmd(command);
            return nRet;
        }

        // get DM32 bit Value
        public override int GetDM32Val(int nAddr)
        {
            return GetDMVal(nAddr, 2);
        }


        /**************以下为私有函数****************************/
        private int SendCmd(byte[] cmdVal)
        {
            int nRet = 0;
            byte[] temp = new byte[20];
            try
            {
                if (!DeltaCom.IsOpen)
                {
                    DeltaCom.Open();
                }
                DeltaCom.DiscardOutBuffer();
                DeltaCom.DiscardInBuffer();
                DeltaCom.Write(cmdVal, 0, cmdVal.Length);
                System.Threading.Thread.Sleep(100);
                DeltaCom.Read(temp, 0, temp.Length);

                string StrTemp = System.Text.Encoding.ASCII.GetString(temp);

                if (temp[0] == 58)
                {
                    nRet = 0;//OK
                }
                else
                {
                    nRet = (int)ERR_CODE.UNKNOWN;//未知错误
                }
            }
            catch (Exception e)
            {
                string strVal = e.Message;
                nRet = (int)ERR_CODE.UNKNOWN;//未知错误
                DeltaCom.Close();
            }
            finally
            {
            }
            return nRet;
        }

        private int ReadDMCmd(byte[] cmdVal, int NumOf16, ref int nVal)
        {
            int nRet = -1;
            byte[] temp = new byte[8 + NumOf16 * 4 + 3];
            try
            {
                if (!DeltaCom.IsOpen)
                {
                    DeltaCom.Open();
                }
                DeltaCom.DiscardOutBuffer();
                DeltaCom.DiscardInBuffer();
                DeltaCom.Write(cmdVal, 0, cmdVal.Length);
                System.Threading.Thread.Sleep(100);
                DeltaCom.Read(temp, 0, temp.Length);

                bool bFlag = (temp[0] == 0x3A);
                if (bFlag)
                {
                    int nAllVal = 0;
                    for (int i = 0; i < NumOf16; i++)
                    {
                        //台达PLC高字节在后面
                        int nStartIndex = temp.Length - 1 - 3 - (i + 1) * 4;
                        for (int j = 0; j < 4; j++)
                        {
                            byte btVal = temp[nStartIndex + j];
                            int nV = btVal - '0';
                            if (nV > 9)
                            {
                                nV = btVal - ('A' - 10);
                            }
                            nAllVal = (nAllVal << 4) + nV;
                        }
                    }
                    nVal = nAllVal;
                    nRet = 0;//OK
                }
                else
                {
                    nRet = (int)ERR_CODE.UNKNOWN;//软元件编号错误
                }
            }
            catch (Exception e)
            {
                string strVal = e.Message;
                nRet = (int)ERR_CODE.UNKNOWN;//未知出错
                DeltaCom.Close();
            }
            finally
            {
            }
            return nRet;
        }

        private int ReadDM16Cmd(byte[] cmdVal, ref int nVal)
        {
            return ReadDMCmd(cmdVal, 1, ref nVal);
        }

        private int ReadDM32Cmd(byte[] cmdVal, ref int nVal)
        {
            return ReadDMCmd(cmdVal, 2, ref nVal);
        }


        /**************以下为未实现函数****************************/
        // set R
        private int SetR(int nAddr, int nVal)
        {
            return 0;
        }

        // get R
        private bool GetR(int nAddr)
        {
            int nRet = 0;
            bool bVal = false;
            return bVal;
        }

        // set MR
        private int SetMR(int nAddr, int nVal)
        {
            return 0;
        }

        // get MR
        private bool GetMR(int nAddr)
        {
            bool bVal = false;
            return bVal;
        }
        private int ReadRCmd(byte[] cmdVal, ref bool bVal)
        {
            return 0;
        }

        //set target Val
        public override int SetTimer(int nAddr, int nVal)
        {
            return 0;
        }

        //get target Val
        public override int GetTimer(int nAddr)
        {
            return 0;
        }

        //get current Val
        public override int GetTimerCurVal(int nAddr)
        {
            return 0;
        }

        //set target Val
        public override int SetCounter(int nAddr, int nVal)
        {
            return (int)ERR_CODE.PLCCMD_ERR;
        }

        //get target Val
        public override int GetCounter(int nAddr)
        {
            return (int)ERR_CODE.PLCCMD_ERR;
        }

        //get current Val
        public override int GetCounterCurVal(int nAddr)
        {
            return (int)ERR_CODE.PLCCMD_ERR;
        }
    }
}
