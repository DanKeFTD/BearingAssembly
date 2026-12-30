using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Ports;

namespace AttachMachine
{
    //基恩士PLC
    class KVCtrl : PLCCtrl
    {
        private const int RAddrBase = 0;        //R起始基地址
        private const int RAddrEnd = 599;       //R结束地址
        private const int MRAddrBase = 30000;     //MR起始基地址
        private const int MRAddrEnd = 50000;      //MR结束地址
        private const int DMAddrBase = 20000;   //DM起始基地址
        private const int DMAddrEnd = 21999;    //DM结束地址
        private const int TIMERAddrBase = 0;    //Timer起始基地址
        private const int TIMERAddrEnd = 511;   //Timer结束地址
        private const int COUNTERAddrBase = 0;    //Counter起始基地址
        private const int COUNTERAddrEnd = 255;   //Counter结束地址

        private SerialPort KvCom = null;

        // 打开设备
        public override int OpenDevice(string strComNum)
        {
            TypeName = "KV";
            int nRet = 0;
            KvCom = new SerialPort();
            KvCom.PortName = strComNum;
            KvCom.BaudRate = 57600;
            KvCom.DataBits = 8;
            KvCom.StopBits = StopBits.One;
            KvCom.Parity = Parity.Even;
            KvCom.Handshake = Handshake.None;
            KvCom.WriteTimeout = 1000;
            KvCom.ReadTimeout = 1000;
            if (!KvCom.IsOpen)
            {
                try
                {
                    KvCom.Open();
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
                KvCom.Close();
            }
            catch (Exception e)
            {
                string strVal = e.Message;
                nRet = -7;//未知错误
                return nRet;
            }
            nRet = 0;//成功    
            return nRet;
        }

        // connect PLC
        public override int ConnectSignal()
        {
            int nRet = 0;
            byte[] command = new byte[3];
            byte[] temp = new byte[4];
            command[0] = 0x43;//C
            command[1] = 0x52;//R           
            command[2] = 0x0D;//CR      
            try
            {
                if (!KvCom.IsOpen)
                {
                    KvCom.Open();
                }
                KvCom.DiscardOutBuffer();
                KvCom.DiscardInBuffer();
                KvCom.Write(command, 0, command.Length);
                System.Threading.Thread.Sleep(50);
                KvCom.Read(temp, 0, temp.Length);

                if ((temp[0] == 0x43) && (temp[1] == 0x43))
                {
                    nRet = 0;//成功      
                }
                else if ((temp[0] == 0x45) && (temp[1] == 0x31))
                {
                    nRet = -6;//命令出错
                }
                else
                {
                    nRet = -7;//未知错误
                }
            }
            catch (Exception e)
            {
                string strVal = e.Message;
                nRet = -7;//未知错误
                KvCom.Close();
            }
            finally
            {
            }
            return nRet;
        }

        // set R Value
        public override int SetRVal(int nAddr, int nBit, int nVal)
        {
            int nRet = 0;
            int nRealIndex = RAddrBase + nAddr * 100 + nBit;
            if (nRealIndex > RAddrEnd)
            {
                nRealIndex = RAddrEnd;
            }
            //nBit 范围 0~15
            if ((nBit < 0) || (nBit > 15))
            {
                //nAddr 范围 0~99
                if ((nAddr >= 0) && (nAddr < 599))
                {
                    nRet = SetR(nRealIndex, nVal);
                }
            }
            return nRet;
        }

        // get R Value
        public override bool GetRVal(int nAddr, int nBit)
        {
            bool bVal = false;
            int nRealIndex = RAddrBase + nAddr * 100 + nBit;
            if (nRealIndex > RAddrEnd)
            {
                nRealIndex = RAddrEnd;
            }

            //nBit 范围 0~15
            if ((nBit < 0) || (nBit > 15))
            {
                //nAddr 范围 0~99
                if ((nAddr >= 0) && (nAddr < 599))
                {
                    bVal = GetR(nRealIndex);
                }
            }
            return bVal;
        }

        // set MR Value
        public override int SetMRVal(int nAddr, int nBit, int nVal)
        {
            int nRet = 0;
            int nRealIndex = MRAddrBase + nAddr * 100 + nBit;
            if (nRealIndex > MRAddrEnd)
            {
                nRealIndex = MRAddrEnd;
            }
            //nBit 范围 0~15
            if ((nBit > 0) || (nBit < 15))
            {
                //nAddr 范围 0~99
                if ((nAddr >= 0) && (nAddr < 99))
                {
                    nRet = SetMR(nRealIndex, nVal);
                }
            }           
            return nRet;
        }

        // get MR Value
        public override bool GetMRVal(int nAddr, int nBit)
        {
            bool bVal = false;
            int nRealIndex = MRAddrBase + nAddr * 100 + nBit;
            if (nRealIndex > MRAddrEnd)
            {
                nRealIndex = MRAddrEnd;
            }

            //nBit 范围 0~15
            if ((nBit > 0) || (nBit < 15))
            {
                //nAddr 范围 0~99
                if ((nAddr >= 0) && (nAddr < 99))
                {
                    bVal = GetMR(nRealIndex);
                }
            }          
            return bVal;
        }

        // set DM16 Value
        public override int SetDM16Val(int nAddr, int nVal)
        {
            int nRet = 0;
            byte[] command = new byte[20];

            int nRealIndex = DMAddrBase + nAddr;
            if (nRealIndex > DMAddrEnd)
            {
                nRealIndex = DMAddrEnd;
            }

            command[0] = 0x57;//W
            command[1] = 0x52;//R
            command[2] = 0x20;//
            command[3] = 0x44;//D
            command[4] = 0x4D;//M
            command[5] = (byte)(0x30 + ((nRealIndex / 10000) % 10));//[5]
            command[6] = (byte)(0x30 + ((nRealIndex / 1000) % 10));//[4]
            command[7] = (byte)(0x30 + ((nRealIndex / 100) % 10));//[3]
            command[8] = (byte)(0x30 + ((nRealIndex / 10) % 10));//[2]
            command[9] = (byte)(0x30 + (nRealIndex % 10));//[1]  
            command[10] = 0x2E;// .
            command[11] = 0x53;// S
            command[12] = 0x20;//

            if (nVal >= 0)
            {
                command[13] = 0x2B;//+
            }
            else
            {
                command[13] = 0x2D;//-
                nVal = (-1) * nVal;
            }

            command[14] = (byte)(0x30 + ((nVal / 10000) % 10));//[5]
            command[15] = (byte)(0x30 + ((nVal / 1000) % 10));//[4]
            command[16] = (byte)(0x30 + ((nVal / 100) % 10));//[3]
            command[17] = (byte)(0x30 + ((nVal / 10) % 10));//[2]
            command[18] = (byte)(0x30 + (nVal % 10));//[1]

            command[19] = 0x0D;//CR

            nRet = SendCmd(command);
            return nRet;
        }

        // get DM16 bit Value
        public override int GetDM16Val(int nAddr)
        {
            int nRetTemp = 0;
            int nVal = 0;
            byte[] command = new byte[13];

            int nRealIndex = DMAddrBase + nAddr;
            if (nRealIndex > DMAddrEnd)
            {
                nRealIndex = DMAddrEnd;
            }

            command[0] = 0x52;//R
            command[1] = 0x44;//D
            command[2] = 0x20;//
            command[3] = 0x44;//D
            command[4] = 0x4D;//M
            command[5] = (byte)(0x30 + ((nRealIndex / 10000) % 10));//[5]
            command[6] = (byte)(0x30 + ((nRealIndex / 1000) % 10));//[4]
            command[7] = (byte)(0x30 + ((nRealIndex / 100) % 10));//[3]
            command[8] = (byte)(0x30 + ((nRealIndex / 10) % 10));//[2]
            command[9] = (byte)(0x30 + (nRealIndex % 10));//[1]  
            command[10] = 0x2E;// .
            command[11] = 0x53;// S
            command[12] = 0x0D;//CR
            nRetTemp = ReadDM16Cmd(command, ref nVal);
            return nVal;
        }

        // set DM32 Value
        public override int SetDM32Val(int nAddr, int nVal)
        {
            int nRet = 0;
            byte[] command = new byte[25];

            int nRealIndex = DMAddrBase + nAddr;
            if (nRealIndex > DMAddrEnd)
            {
                nRealIndex = DMAddrEnd;
            }

            command[0] = 0x57;//W
            command[1] = 0x52;//R
            command[2] = 0x20;//
            command[3] = 0x44;//D
            command[4] = 0x4D;//M
            command[5] = (byte)(0x30 + ((nRealIndex / 10000) % 10));//[5]
            command[6] = (byte)(0x30 + ((nRealIndex / 1000) % 10));//[4]
            command[7] = (byte)(0x30 + ((nRealIndex / 100) % 10));//[3]
            command[8] = (byte)(0x30 + ((nRealIndex / 10) % 10));//[2]
            command[9] = (byte)(0x30 + (nRealIndex % 10));//[1]  
            command[10] = 0x2E;// .
            command[11] = 0x4C;// L
            command[12] = 0x20;//

            if (nVal >= 0)
            {
                command[13] = 0x2B;//+
            }
            else
            {
                command[13] = 0x2D;//-
                nVal = (-1) * nVal;
            }
            command[14] = (byte)(0x30 + ((nVal / 1000000000) % 10));//[10]
            command[15] = (byte)(0x30 + ((nVal / 100000000) % 10));//[9]
            command[16] = (byte)(0x30 + ((nVal / 10000000) % 10));//[8]
            command[17] = (byte)(0x30 + ((nVal / 1000000) % 10));//[7]
            command[18] = (byte)(0x30 + ((nVal / 100000) % 10));//[6]
            command[19] = (byte)(0x30 + ((nVal / 10000) % 10));//[5]
            command[20] = (byte)(0x30 + ((nVal / 1000) % 10));//[4]
            command[21] = (byte)(0x30 + ((nVal / 100) % 10));//[3]
            command[22] = (byte)(0x30 + ((nVal / 10) % 10));//[2]
            command[23] = (byte)(0x30 + (nVal % 10));//[1]

            command[24] = 0x0D;//CR

            nRet = SendCmd(command);
            return nRet;
        }

        // get DM32 bit Value
        public override int GetDM32Val(int nAddr)
        {
            int nRetTemp = 0;
            int nVal = 0;
            byte[] command = new byte[13];

            int nRealIndex = DMAddrBase + nAddr;
            if (nRealIndex > DMAddrEnd)
            {
                nRealIndex = DMAddrEnd;
            }

            command[0] = 0x52;//R
            command[1] = 0x44;//D
            command[2] = 0x20;//
            command[3] = 0x44;//D
            command[4] = 0x4D;//M
            command[5] = (byte)(0x30 + ((nRealIndex / 10000) % 10));//[5]
            command[6] = (byte)(0x30 + ((nRealIndex / 1000) % 10));//[4]
            command[7] = (byte)(0x30 + ((nRealIndex / 100) % 10));//[3]
            command[8] = (byte)(0x30 + ((nRealIndex / 10) % 10));//[2]
            command[9] = (byte)(0x30 + (nRealIndex % 10));//[1]  
            command[10] = 0x2E;// .
            command[11] = 0x4C;// L
            command[12] = 0x0D;//CR
            nRetTemp = ReadDM32Cmd(command, ref nVal);
            return nVal;
        }

        //set target Val
        public override int SetTimer(int nAddr, int nVal)
        {
            int nRet = 0;
            byte[] command = new byte[25];

            int nRealIndex = TIMERAddrBase + nAddr;
            if (nRealIndex > TIMERAddrEnd)
            {
                nRealIndex = TIMERAddrEnd;
            }

            command[0] = 0x57;//W
            command[1] = 0x52;//R
            command[2] = 0x20;//
            command[3] = 0x54;//T
            command[4] = 0x53;//S
            command[5] = (byte)(0x30 + ((nRealIndex / 10000) % 10));//[5]
            command[6] = (byte)(0x30 + ((nRealIndex / 1000) % 10));//[4]
            command[7] = (byte)(0x30 + ((nRealIndex / 100) % 10));//[3]
            command[8] = (byte)(0x30 + ((nRealIndex / 10) % 10));//[2]
            command[9] = (byte)(0x30 + (nRealIndex % 10));//[1]  
            command[10] = 0x2E;// .
            command[11] = 0x4C;// L
            command[12] = 0x20;//

            if (nVal >= 0)
            {
                command[13] = 0x2B;//+
            }
            else
            {
                command[13] = 0x2D;//-
                nVal = (-1) * nVal;
            }
            command[14] = (byte)(0x30 + ((nVal / 1000000000) % 10));//[10]
            command[15] = (byte)(0x30 + ((nVal / 100000000) % 10));//[9]
            command[16] = (byte)(0x30 + ((nVal / 10000000) % 10));//[8]
            command[17] = (byte)(0x30 + ((nVal / 1000000) % 10));//[7]
            command[18] = (byte)(0x30 + ((nVal / 100000) % 10));//[6]
            command[19] = (byte)(0x30 + ((nVal / 10000) % 10));//[5]
            command[20] = (byte)(0x30 + ((nVal / 1000) % 10));//[4]
            command[21] = (byte)(0x30 + ((nVal / 100) % 10));//[3]
            command[22] = (byte)(0x30 + ((nVal / 10) % 10));//[2]
            command[23] = (byte)(0x30 + (nVal % 10));//[1]

            command[24] = 0x0D;//CR

            nRet = SendCmd(command);
            return nRet;

        }

        //get target Val
        public override int GetTimer(int nAddr)
        {
            int nRetTemp = 0;
            int nVal = 0;
            byte[] command = new byte[13];

            int nRealIndex = TIMERAddrBase + nAddr;
            if (nRealIndex > TIMERAddrEnd)
            {
                nRealIndex = TIMERAddrEnd;
            }

            command[0] = 0x52;//R
            command[1] = 0x44;//D
            command[2] = 0x20;//
            command[3] = 0x54;//T
            command[4] = 0x53;//S
            command[5] = (byte)(0x30 + ((nRealIndex / 10000) % 10));//[5]
            command[6] = (byte)(0x30 + ((nRealIndex / 1000) % 10));//[4]
            command[7] = (byte)(0x30 + ((nRealIndex / 100) % 10));//[3]
            command[8] = (byte)(0x30 + ((nRealIndex / 10) % 10));//[2]
            command[9] = (byte)(0x30 + (nRealIndex % 10));//[1]  
            command[10] = 0x2E;// .
            command[11] = 0x4C;// L
            command[12] = 0x0D;//CR
            nRetTemp = ReadDM32Cmd(command, ref nVal);
            return nVal;
        }

        //get current Val
        public override int GetTimerCurVal(int nAddr)
        {
            int nRetTemp = 0;
            int nVal = 0;
            byte[] command = new byte[13];

            int nRealIndex = TIMERAddrBase + nAddr;
            if (nRealIndex > TIMERAddrEnd)
            {
                nRealIndex = TIMERAddrEnd;
            }

            command[0] = 0x52;//R
            command[1] = 0x44;//D
            command[2] = 0x20;//
            command[3] = 0x54;//T
            command[4] = 0x43;//C
            command[5] = (byte)(0x30 + ((nRealIndex / 10000) % 10));//[5]
            command[6] = (byte)(0x30 + ((nRealIndex / 1000) % 10));//[4]
            command[7] = (byte)(0x30 + ((nRealIndex / 100) % 10));//[3]
            command[8] = (byte)(0x30 + ((nRealIndex / 10) % 10));//[2]
            command[9] = (byte)(0x30 + (nRealIndex % 10));//[1]  
            command[10] = 0x2E;// .
            command[11] = 0x4C;// L
            command[12] = 0x0D;//CR
            nRetTemp = ReadDM32Cmd(command, ref nVal);
            return nVal;
        }

        //set target Val
        public override int SetCounter(int nAddr, int nVal)
        {
            int nRet = 0;
            byte[] command = new byte[25];

            int nRealIndex = COUNTERAddrBase + nAddr;
            if (nRealIndex > COUNTERAddrEnd)
            {
                nRealIndex = COUNTERAddrEnd;
            }

            command[0] = 0x57;//W
            command[1] = 0x52;//R
            command[2] = 0x20;//
            command[3] = 0x43;//C
            command[4] = 0x53;//S
            command[5] = (byte)(0x30 + ((nRealIndex / 10000) % 10));//[5]
            command[6] = (byte)(0x30 + ((nRealIndex / 1000) % 10));//[4]
            command[7] = (byte)(0x30 + ((nRealIndex / 100) % 10));//[3]
            command[8] = (byte)(0x30 + ((nRealIndex / 10) % 10));//[2]
            command[9] = (byte)(0x30 + (nRealIndex % 10));//[1]  
            command[10] = 0x2E;// .
            command[11] = 0x4C;// L
            command[12] = 0x20;//

            if (nVal >= 0)
            {
                command[13] = 0x2B;//+
            }
            else
            {
                command[13] = 0x2D;//-
                nVal = (-1) * nVal;
            }
            command[14] = (byte)(0x30 + ((nVal / 1000000000) % 10));//[10]
            command[15] = (byte)(0x30 + ((nVal / 100000000) % 10));//[9]
            command[16] = (byte)(0x30 + ((nVal / 10000000) % 10));//[8]
            command[17] = (byte)(0x30 + ((nVal / 1000000) % 10));//[7]
            command[18] = (byte)(0x30 + ((nVal / 100000) % 10));//[6]
            command[19] = (byte)(0x30 + ((nVal / 10000) % 10));//[5]
            command[20] = (byte)(0x30 + ((nVal / 1000) % 10));//[4]
            command[21] = (byte)(0x30 + ((nVal / 100) % 10));//[3]
            command[22] = (byte)(0x30 + ((nVal / 10) % 10));//[2]
            command[23] = (byte)(0x30 + (nVal % 10));//[1]

            command[24] = 0x0D;//CR

            nRet = SendCmd(command);
            return nRet;

        }

        //get target Val
        public override int GetCounter(int nAddr)
        {
            int nRetTemp = 0;
            int nVal = 0;
            byte[] command = new byte[13];

            int nRealIndex = COUNTERAddrBase + nAddr;
            if (nRealIndex > COUNTERAddrEnd)
            {
                nRealIndex = COUNTERAddrEnd;
            }

            command[0] = 0x52;//R
            command[1] = 0x44;//D
            command[2] = 0x20;//
            command[3] = 0x43;//C
            command[4] = 0x53;//S
            command[5] = (byte)(0x30 + ((nRealIndex / 10000) % 10));//[5]
            command[6] = (byte)(0x30 + ((nRealIndex / 1000) % 10));//[4]
            command[7] = (byte)(0x30 + ((nRealIndex / 100) % 10));//[3]
            command[8] = (byte)(0x30 + ((nRealIndex / 10) % 10));//[2]
            command[9] = (byte)(0x30 + (nRealIndex % 10));//[1]  
            command[10] = 0x2E;// .
            command[11] = 0x4C;// L
            command[12] = 0x0D;//CR
            nRetTemp = ReadDM32Cmd(command, ref nVal);
            return nVal;
        }

        //get current Val
        public override int GetCounterCurVal(int nAddr)
        {
            int nRetTemp = 0;
            int nVal = 0;
            byte[] command = new byte[13];

            int nRealIndex = COUNTERAddrBase + nAddr;
            if (nRealIndex > COUNTERAddrEnd)
            {
                nRealIndex = COUNTERAddrEnd;
            }

            command[0] = 0x52;//R
            command[1] = 0x44;//D
            command[2] = 0x20;//
            command[3] = 0x43;//C
            command[4] = 0x43;//C
            command[5] = (byte)(0x30 + ((nRealIndex / 10000) % 10));//[5]
            command[6] = (byte)(0x30 + ((nRealIndex / 1000) % 10));//[4]
            command[7] = (byte)(0x30 + ((nRealIndex / 100) % 10));//[3]
            command[8] = (byte)(0x30 + ((nRealIndex / 10) % 10));//[2]
            command[9] = (byte)(0x30 + (nRealIndex % 10));//[1]  
            command[10] = 0x2E;// .
            command[11] = 0x4C;// L
            command[12] = 0x0D;//CR
            nRetTemp = ReadDM32Cmd(command, ref nVal);
            return nVal;
        }


        /**************以下为私有函数****************************/
        // set R
        private int SetR(int nAddr, int nVal)
        {
            int nRet = 0;
            byte[] command = new byte[10];
            if (nVal == 0)
            {
                command[0] = 0x52;//R
                command[1] = 0x53;//S
                command[2] = 0x20;//

                command[3] = 0x52;//R

                command[4] = (byte)(0x30 + ((nAddr / 10000) % 10));//[5]
                command[5] = (byte)(0x30 + ((nAddr / 1000) % 10));//[4]
                command[6] = (byte)(0x30 + ((nAddr / 100) % 10));//[3]
                command[7] = (byte)(0x30 + ((nAddr / 10) % 10));//[2]
                command[8] = (byte)(0x30 + (nAddr % 10));//[1]

                command[9] = 0x0D;//CR
            }
            else
            {
                command[0] = 0x53;//S
                command[1] = 0x54;//T
                command[2] = 0x20;//

                command[3] = 0x52;//R

                command[4] = (byte)(0x30 + ((nAddr / 10000) % 10));//[5]
                command[5] = (byte)(0x30 + ((nAddr / 1000) % 10));//[4]
                command[6] = (byte)(0x30 + ((nAddr / 100) % 10));//[3]
                command[7] = (byte)(0x30 + ((nAddr / 10) % 10));//[2]
                command[8] = (byte)(0x30 + (nAddr % 10));//[1]

                command[9] = 0x0D;//CR
            }
            nRet = SendCmd(command);
            return nRet;
        }

        // get R
        private bool GetR(int nAddr)
        {
            int nRet = 0;
            bool bVal = false;
            byte[] command = new byte[10];
            command[0] = 0x52;//R
            command[1] = 0x44;//D
            command[2] = 0x20;//
            command[3] = 0x52;//R
            command[4] = (byte)(0x30 + ((nAddr / 10000) % 10));//[5]
            command[5] = (byte)(0x30 + ((nAddr / 1000) % 10));//[4]
            command[6] = (byte)(0x30 + ((nAddr / 100) % 10));//[3]
            command[7] = (byte)(0x30 + ((nAddr / 10) % 10));//[2]
            command[8] = (byte)(0x30 + (nAddr % 10));//[1]
            command[9] = 0x0D;//CR
            nRet = ReadRCmd(command, ref bVal);
            return bVal;
        }

        // set MR
        private int SetMR(int nAddr, int nVal)
        {
            int nRet = 0;
            byte[] command = new byte[11];
            if (nVal == 0)
            {
                command[0] = 0x52;//R
                command[1] = 0x53;//S
                command[2] = 0x20;//

                command[3] = 0x4D;//M
                command[4] = 0x52;//R

                command[5] = (byte)(0x30 + ((nAddr / 10000) % 10));//[5]
                command[6] = (byte)(0x30 + ((nAddr / 1000) % 10));//[4]
                command[7] = (byte)(0x30 + ((nAddr / 100) % 10));//[3]
                command[8] = (byte)(0x30 + ((nAddr / 10) % 10));//[2]
                command[9] = (byte)(0x30 + (nAddr % 10));//[1]

                command[10] = 0x0D;//CR
            }
            else
            {
                command[0] = 0x53;//S
                command[1] = 0x54;//T
                command[2] = 0x20;//

                command[3] = 0x4D;//M
                command[4] = 0x52;//R

                command[5] = (byte)(0x30 + ((nAddr / 10000) % 10));//[5]
                command[6] = (byte)(0x30 + ((nAddr / 1000) % 10));//[4]
                command[7] = (byte)(0x30 + ((nAddr / 100) % 10));//[3]
                command[8] = (byte)(0x30 + ((nAddr / 10) % 10));//[2]
                command[9] = (byte)(0x30 + (nAddr % 10));//[1]

                command[10] = 0x0D;//CR
            }
            nRet = SendCmd(command);
            return nRet;
        }

        // get MR
        private bool GetMR(int nAddr)
        {
            int nRet = 0;
            bool bVal = false;
            byte[] command = new byte[11];
            command[0] = 0x52;//R
            command[1] = 0x44;//D
            command[2] = 0x20;//
            command[3] = 0x4D;//M
            command[4] = 0x52;//R
            command[5] = (byte)(0x30 + ((nAddr / 10000) % 10));//[5]
            command[6] = (byte)(0x30 + ((nAddr / 1000) % 10));//[4]
            command[7] = (byte)(0x30 + ((nAddr / 100) % 10));//[3]
            command[8] = (byte)(0x30 + ((nAddr / 10) % 10));//[2]
            command[9] = (byte)(0x30 + (nAddr % 10));//[1]
            command[10] = 0x0D;//CR
            nRet = ReadRCmd(command, ref bVal);
            return bVal;
        }

        private int SendCmd(byte[] cmdVal)
        {
            int nRet = 0;
            byte[] temp = new byte[4];
            try
            {
                if (!KvCom.IsOpen)
                {
                    KvCom.Open();
                }
                KvCom.DiscardOutBuffer();
                KvCom.DiscardInBuffer();
                KvCom.Write(cmdVal, 0, cmdVal.Length);
                System.Threading.Thread.Sleep(20);
                KvCom.Read(temp, 0, temp.Length);

                if ((temp[0] == 0x4F) && (temp[1] == 0x4B))
                {
                    nRet = 0;//OK
                }
                else if ((temp[0] == 0x45) && (temp[1] == 0x30))
                {
                    nRet = -5;//软元件编号错误
                }
                else if ((temp[0] == 0x45) && (temp[1] == 0x31))
                {
                    nRet = -6;//命令出错
                }
                else
                {
                    nRet = -7;//未知错误
                }
            }
            catch (Exception e)
            {
                string strVal = e.Message;
                nRet = -7;//未知错误
                KvCom.Close();
            }
            finally
            {
            }
            return nRet;
        }

        private int ReadRCmd(byte[] cmdVal, ref bool bVal)
        {
            int nRet = -1;
            byte[] temp = new byte[4];
            try
            {
                if (!KvCom.IsOpen)
                {
                    KvCom.Open();
                }
                KvCom.DiscardOutBuffer();
                KvCom.DiscardInBuffer();
                KvCom.Write(cmdVal, 0, cmdVal.Length);
                System.Threading.Thread.Sleep(20);
                KvCom.Read(temp, 0, temp.Length);

                if ((temp[0] == 0x45) && (temp[1] == 0x30))
                {
                    nRet = -5;//软元件编号错误
                }
                else if ((temp[0] == 0x45) && (temp[1] == 0x31))
                {
                    nRet = -6;//命令出错
                }


                if ((temp[0] - 0x30) == 0)
                {
                    nRet = 0;//OK
                    bVal = false;
                }
                else if ((temp[0] - 0x30) == 1)
                {
                    nRet = 0;//OK
                    bVal = true;
                }
                else
                {
                    nRet = -7;//未知出错
                }

            }
            catch (Exception e)
            {
                string strVal = e.Message;
                nRet = -7;//未知出错
                KvCom.Close();
            }
            finally
            {
            }
            return nRet;
        }

        private int ReadDM16Cmd(byte[] cmdVal, ref int nVal)
        {
            int nTempVal = 0;
            int nRet = -1;
            byte[] temp = new byte[8];
            try
            {
                if (!KvCom.IsOpen)
                {
                    KvCom.Open();
                }
                KvCom.DiscardOutBuffer();
                KvCom.DiscardInBuffer();
                KvCom.Write(cmdVal, 0, cmdVal.Length);
                System.Threading.Thread.Sleep(20);
                KvCom.Read(temp, 0, temp.Length);

                if ((temp[0] == 0x45) && (temp[1] == 0x30))
                {
                    nRet = -5;//软元件编号错误
                }
                else if ((temp[0] == 0x45) && (temp[1] == 0x31))
                {
                    nRet = -6;//命令出错
                }

                if (temp[0] == 0x2B)
                {
                    nTempVal = (temp[1] - 0x30) * 10000 + (temp[2] - 0x30) * 1000 + (temp[3] - 0x30) * 100 + (temp[4] - 0x30) * 10 + (temp[5] - 0x30);
                }
                else if (temp[0] == 0x2D)
                {
                    nTempVal = (temp[1] - 0x30) * 10000 + (temp[2] - 0x30) * 1000 + (temp[3] - 0x30) * 100 + (temp[4] - 0x30) * 10 + (temp[5] - 0x30);
                    nTempVal = (-1) * nTempVal;
                }
                nRet = 0;//OK
                nVal = nTempVal;

            }
            catch (Exception e)
            {
                string strVal = e.Message;
                nRet = -7;//未知出错
                KvCom.Close();
            }
            finally
            {
            }
            return nRet;
        }

        private int ReadDM32Cmd(byte[] cmdVal, ref int nVal)
        {
            int nTempVal = 0;
            int HiVal = 0;
            int LoVal = 0;
            int nRet = -1;
            byte[] temp = new byte[13];
            try
            {
                if (!KvCom.IsOpen)
                {
                    KvCom.Open();
                }
                KvCom.DiscardOutBuffer();
                KvCom.DiscardInBuffer();
                KvCom.Write(cmdVal, 0, cmdVal.Length);
                System.Threading.Thread.Sleep(20);
                KvCom.Read(temp, 0, temp.Length);

                if ((temp[0] == 0x45) && (temp[1] == 0x30))
                {
                    nRet = -5;//软元件编号错误
                }
                else if ((temp[0] == 0x45) && (temp[1] == 0x31))
                {
                    nRet = -6;//命令出错
                }

                if (temp[0] == 0x2B)
                {
                    HiVal = (temp[1] - 0x30) * 10000 + (temp[2] - 0x30) * 1000 + (temp[3] - 0x30) * 100 + (temp[4] - 0x30) * 10 + (temp[5] - 0x30);
                    LoVal = (temp[6] - 0x30) * 10000 + (temp[7] - 0x30) * 1000 + (temp[8] - 0x30) * 100 + (temp[9] - 0x30) * 10 + (temp[10] - 0x30);
                    nTempVal = HiVal * 100000 + LoVal;
                }
                else if (temp[0] == 0x2D)
                {
                    HiVal = (temp[1] - 0x30) * 10000 + (temp[2] - 0x30) * 1000 + (temp[3] - 0x30) * 100 + (temp[4] - 0x30) * 10 + (temp[5] - 0x30);
                    LoVal = (temp[6] - 0x30) * 10000 + (temp[7] - 0x30) * 1000 + (temp[8] - 0x30) * 100 + (temp[9] - 0x30) * 10 + (temp[10] - 0x30);
                    nTempVal = (-1) * (HiVal * 100000 + LoVal);
                }
                nRet = 0;//OK
                nVal = nTempVal;

            }
            catch (Exception e)
            {
                string strVal = e.Message;
                nRet = -7;//未知出错
                KvCom.Close();
            }
            finally
            {
            }
            return nRet;
        }

    }
}



