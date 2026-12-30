using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Net.Sockets;
using System.Net;
using System.Net.NetworkInformation;

namespace AttachMachine
{
    public class KeyenceLaserMark
    {
        //使用步骤：（1）启用    MarkingEnable
        //          （2）发送二维码 PRG=0001，BLK=0，CharacterString = %098A%128A%152A%382B
        //                          PRG=0001，BLK=1，CharacterString = %098A%128A%152A%382B
        //                          PRG=0001，BLK=2，CharacterString = %098A%128A%152A%382B
        //                          PRG=0001，BLK=3，CharacterString = %098A%128A%152A%382B
        //          （3）发送位置信息  PRG=0001，BLK=0，BlockPositon = X,Y
        //                             PRG=0001，BLK=1，BlockPositon = X,Y
        //                             PRG=0001，BLK=2，BlockPositon = X,Y
        //                             PRG=0001，BLK=3，BlockPositon = X,Y
        //          （4）发送刻印指令  StartingMarking

        [Description("刻印机的IP地址")]
        public string m_IpAddress = "";
        [Description("刻印机的端口号")]
        public int m_Port = 0;
        [Description("刻印机的程序号")]
        public int m_ProgramNo = 0;


        [Description("本地IP地址")]
        public string LocalIpAddress = "";   //本地IP地址

        private Socket m_clientSocket = null;
        private Ping m_Ping = null;
     
        private int m_SendMsgTimeOut = 0;  //Ping的次数
        private int m_ReceiveMsgTimeOut = 0;  //Ping的次数

        public string m_ReceiveMsg = "";  //
        public bool m_Connected = false;

       
        public KeyenceLaserMark(int SendTimeOut,int ReceiveTimeOut)
        {
            m_Ping = new Ping();
        }
        //连接
        public bool Connect()
        {
            try
            {
                //先Ping一次，Ping通以后进行连接
                PingReply reply = m_Ping.Send(m_IpAddress, 1000);
                if (reply.Status == IPStatus.Success)
                {
                    m_clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    //请求连接服务端 
                    m_clientSocket.Connect(new IPEndPoint(IPAddress.Parse(m_IpAddress), m_Port));
                  
                    m_Connected = true;
                    return true;
                }
                else  
                {
                    m_Connected = false;
                    return false;
                }
            }
            catch
            {
                m_Connected = false;
                return false;
            }
        }

        //关闭
        public void Close()
        {
            try
            {
                if (m_Connected)
                {
                    m_Connected = false;
                    m_clientSocket.Close();
                }
            }
            catch
            {       
                
            }
        }

        //设置超时
        public void SetTimeOut(int SendTimeOut, int ReceiveTimeOut)
        {
            m_clientSocket.SendTimeout = SendTimeOut;
            m_clientSocket.ReceiveTimeout = ReceiveTimeOut;
        }

        public bool ReceiveMessage()
        {
            try
            {
                //创建一个内存缓冲区，其大小为1024*1024字节  即1M
                byte[] buffer = new byte[1024 * 1024];
                //将接收到的信息存入到内存缓冲区，并返回其字节数组的长度
                int length = m_clientSocket.Receive(buffer);
                if (length == 0)
                {
                    m_ReceiveMsg = "";
                    return false;
                }
                else
                {
                    //将机器接受到的字节数组转换为人可以读懂的字符串
                    m_ReceiveMsg = Encoding.UTF8.GetString(buffer, 0, length);
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        /// <summary>
        /// 刻印标记（变更/要求），有4个位置，
        /// </summary>
        /// <param name="strMarkingType">刻印标记 MarkingEnable=A,BBB ，，A：0/1/2 ，B:0/1 </param>
        /// <returns></returns>
        public bool MarkingEnable_A(string strMarkingType)
        {
            string str = "WX,PRG=0001,BLK=000,MarkingEnable=" + strMarkingType;
            m_clientSocket.Send(Encoding.UTF8.GetBytes(str + "\r"));
            return true;
        }

        public bool MarkingEnable_B(string strMarkingType)
        {
            string str = "WX,PRG=0001,BLK=004,MarkingEnable=" + strMarkingType;
            m_clientSocket.Send(Encoding.UTF8.GetBytes(str + "\r"));
            return true;
        }


        /// <summary>
        /// 发送二维码字符串
        /// </summary>
        /// <param name="index"></param>
        /// <param name="Code"></param>
        /// <returns></returns>
        public bool SendCode_A(int CodeRule, int index, string Code)
        {
            string StrCode = "";
            if (CodeRule == 1)         //非Q码
            {
                StrCode = Code;
            }
            else if (CodeRule == 2)    //Q码：码号加密
            {
                //每2个数，当作一个16进制数，并将其转化成10进制数
                HexStringToDecString(Code, ref StrCode);
            };

            string StrSend = "";
            if (index == 1)
            {
                StrSend = "WX,PRG=0001,BLK=000,CharacterString=" + StrCode;
            }
            else if (index == 2)
            {
                StrSend = "WX,PRG=0001,BLK=001,CharacterString=" + StrCode;
            }
            else if (index == 3)
            {
                StrSend = "WX,PRG=0001,BLK=002,CharacterString=" + StrCode;
            }
            else if (index == 4)
            {
                StrSend = "WX,PRG=0001,BLK=003,CharacterString=" + StrCode;
            }
            else
            {
                StrSend = "";
                return false;
            }
            m_clientSocket.Send(Encoding.UTF8.GetBytes(StrSend + "\r"));
            return true;
        }

        public bool SendCode1234_A(string CodeRule,string Code1, string Code2, string Code3, string Code4)
        {
            string StrCode1 = "";
            string StrCode2 = "";
            string StrCode3 = "";
            string StrCode4 = "";

            if (CodeRule == "0")         //Q码
            {
                //每2个数，当作一个16进制数，并将其转化成10进制数
                HexStringToDecString(Code1, ref StrCode1);
                HexStringToDecString(Code2, ref StrCode2);
                HexStringToDecString(Code3, ref StrCode3);
                HexStringToDecString(Code4, ref StrCode4);
            }
            else if (CodeRule == "1")    //非Q码
            {
                StrCode1 = Code1;
                StrCode2 = Code2;
                StrCode3 = Code3;
                StrCode4 = Code4;
            };

            string StrSend = "WX,PRG=0001" + ",BLK=000,CharacterString=" + StrCode1 + ",BLK=001,CharacterString=" + StrCode2
                + ",BLK=002,CharacterString=" + StrCode3 + ",BLK=003,CharacterString=" + StrCode4;
        
            m_clientSocket.Send(Encoding.UTF8.GetBytes(StrSend + "\r"));
            return true;
        }

        //治具B
        public bool SendCode_B(int CodeRule, int index, string Code)
        {
            string StrCode = "";
            if (CodeRule == 1)         //A区
            {
                StrCode = Code;
            }
            else if (CodeRule == 2)    //7号楼：码号加密
            {
                //每2个数当作一个16进制数，转化成10进制数
                HexStringToDecString(Code, ref StrCode);
            };

            string StrSend = "";
            if (index == 1)
            {
                StrSend = "WX,PRG=0001,BLK=004,CharacterString=" + StrCode;
            }
            else if (index == 2)
            {
                StrSend = "WX,PRG=0001,BLK=005,CharacterString=" + StrCode;
            }
            else if (index == 3)
            {
                StrSend = "WX,PRG=0001,BLK=006,CharacterString=" + StrCode;
            }
            else if (index == 4)
            {
                StrSend = "WX,PRG=0001,BLK=007,CharacterString=" + StrCode;
            }
            else
            {
                StrSend = "";
                return false;
            }
            m_clientSocket.Send(Encoding.UTF8.GetBytes(StrSend + "\r"));
            return true;
        }

        public bool SendCode1234_B(string CodeRule, string Code1, string Code2, string Code3, string Code4)
        {
            string StrCode1 = "";
            string StrCode2 = "";
            string StrCode3 = "";
            string StrCode4 = "";

            if (CodeRule == "0")         //非Q码
            {
                //每2个数，当作一个16进制数，并将其转化成10进制数
                HexStringToDecString(Code1, ref StrCode1);
                HexStringToDecString(Code2, ref StrCode2);
                HexStringToDecString(Code3, ref StrCode3);
                HexStringToDecString(Code4, ref StrCode4);
            }
            else if (CodeRule == "1")    //Q码：码号加密
            {
                StrCode1 = Code1;
                StrCode2 = Code2;
                StrCode3 = Code3;
                StrCode4 = Code4;
            }

            string StrSend = "WX,PRG=0001" + ",BLK=004,CharacterString=" + StrCode1 + ",BLK=005,CharacterString=" + StrCode2
                + ",BLK=006,CharacterString=" + StrCode3 + ",BLK=007,CharacterString=" + StrCode4;

            m_clientSocket.Send(Encoding.UTF8.GetBytes(StrSend + "\r"));
            return true;
        }

        /// <summary>
        /// 发送位置信息
        /// </summary>
        /// <param name="index"></param>
        /// <param name="PosX"></param>
        /// <param name="PosY"></param>
        /// <returns></returns>
        public bool SendPosition_A(int index, double PosX, double PosY)
        {
            if (PosX < -62.5 || PosX > 62.5)
            {
                return false;
            }
            if (PosY < -62.5 || PosY > 62.5)
            {
                return false;
            }

            string str = "";
            if (index == 1)
            {
                str = "WX,PRG=0001,BLK=000,BlockPosition=" + PosX.ToString("0.000") + "," + PosY.ToString("0.000") + ",0,";
            }
            else if (index == 2)
            {
                str = "WX,PRG=0001,BLK=001,BlockPosition=" + PosX.ToString("0.000") + "," + PosY.ToString("0.000") + ",0,";
            }
            else if (index == 3)
            {
                str = "WX,PRG=0001,BLK=002,BlockPosition=" + PosX.ToString("0.000") + "," + PosY.ToString("0.000") + ",0,";
            }
            else if (index == 4)
            {
                str = "WX,PRG=0001,BLK=003,BlockPosition=" + PosX.ToString("0.000") + "," + PosY.ToString("0.000") + ",0,";
            }
            else
            {
                return false;
            }
            m_clientSocket.Send(Encoding.UTF8.GetBytes(str + "\r"));
            return true;
        }

        public bool SendPosition1234_A(double PosX1, double PosY1, double PosX2, double PosY2, double PosX3, double PosY3, double PosX4, double PosY4)
        {
            if (PosX1 < -62.5 || PosX1 > 62.5)
            {
                return false;
            }
            if (PosY1 < -62.5 || PosY1 > 62.5)
            {
                return false;
            }
            string str = "WX,PRG=0001," + "BLK=000,BlockPosition=" + PosX1.ToString("0.000") + "," + PosY1.ToString("0.000") + ",0,"
                + "BLK=001,BlockPosition=" + PosX2.ToString("0.000") + "," + PosY2.ToString("0.000") + ",0,"
                + "BLK=002,BlockPosition=" + PosX3.ToString("0.000") + "," + PosY3.ToString("0.000") + ",0,"
                + "BLK=003,BlockPosition=" + PosX4.ToString("0.000") + "," + PosY4.ToString("0.000") + ",0";

            m_clientSocket.Send(Encoding.UTF8.GetBytes(str + "\r"));
            return true;
        }

        public bool SendPosition_B(int index, double PosX, double PosY)
        {
            if (PosX < -62.5 || PosX > 62.5)
            {
                return false;
            }
            if (PosY < -62.5 || PosY > 62.5)
            {
                return false;
            }

            string str = "";
            if (index == 1)
            {
                str = "WX,PRG=0001,BLK=004,BlockPosition=" + PosX.ToString("0.000") + "," + PosY.ToString("0.000") + ",0";
            }
            else if (index == 2)
            {
                str = "WX,PRG=0001,BLK=005,BlockPosition=" + PosX.ToString("0.000") + "," + PosY.ToString("0.000") + ",0";
            }
            else if (index == 3)
            {
                str = "WX,PRG=0001,BLK=006,BlockPosition=" + PosX.ToString("0.000") + "," + PosY.ToString("0.000") + ",0";
            }
            else if (index == 4)
            {
                str = "WX,PRG=0001,BLK=007,BlockPosition=" + PosX.ToString("0.000") + "," + PosY.ToString("0.000") + ",0";
            }
            else
            {
                return false;
            }
            m_clientSocket.Send(Encoding.UTF8.GetBytes(str + "\r"));
            return true;
        }

        public bool SendPosition1234_B(double PosX1, double PosY1, double PosX2, double PosY2, double PosX3, double PosY3, double PosX4, double PosY4)
        {
            //if (PosX < -62.5 || PosX > 62.5)
            //{
            //    return false;
            //}
            //if (PosY < -62.5 || PosY > 62.5)
            //{
            //    return false;
            //}
            string str = "WX,PRG=0001," + "BLK=004,BlockPosition=" + PosX1.ToString("0.000") + "," + PosY1.ToString("0.000") + ",0,"
                + "BLK=005,BlockPosition=" + PosX2.ToString("0.000") + "," + PosY2.ToString("0.000") + ",0,"
                + "BLK=006,BlockPosition=" + PosX3.ToString("0.000") + "," + PosY3.ToString("0.000") + ",0,"
                + "BLK=007,BlockPosition=" + PosX4.ToString("0.000") + "," + PosY4.ToString("0.000") + ",0";

            m_clientSocket.Send(Encoding.UTF8.GetBytes(str + "\r"));
            return true;
        }


        /// <summary>
        /// 开始刻印
        /// </summary>
        /// <returns></returns>
        public bool StartMarking()
        {
            m_clientSocket.Send(Encoding.UTF8.GetBytes("WX,StartMarking" + "\r"));
            return true;
        }

        //传送指令信息(手动测试使用)
        public bool SendMessage(string strMessage)
        {
            m_clientSocket.Send(Encoding.UTF8.GetBytes(strMessage+"\r"));
            return true;
        }


        /// <summary>
        /// 十进制字符串 转化为 十六进制字符串
        /// </summary>
        /// <param name="str"></param>
        /// <param name="Data"></param>
        /// <returns></returns>
        private string DecStringToHexString(string str, string[] Data)
        {
            //去掉空格
            str = str.Replace(" ", "");
            //将字符串转换成字节数组。
            byte[] buffer = Encoding.ASCII.GetBytes(str);
            //定义一个string类型的变量，用于存储转换后的值。
            string result = string.Empty;
            for (int i = 0; i < buffer.Length; i++)
            {
                //将每一个字节数组转换成16进制的字符串，以空格相隔开。
                result += Convert.ToString(buffer[i], 16);
            }
            return result;
        }

        /// <summary>
        /// 十六进制字符串 转化为 十进制字符串(B区 苹果的料号，位数为16)
        /// </summary>
        /// <param name="str"></param>
        /// <param name="Data"></param>
        /// <returns></returns>
        private bool HexStringToDecString(string Code, ref string DecStr)
        {
            //加密转换格式
            if (Code.Length != 16)   
            {
                return false;
            }

            for (int index = 0; index < Code.Length / 2; index++)
            {
                string str = Convert.ToInt32(Code.Substring(index * 2, 2), 16).ToString();
                //2位16进制 转化为 3位10进制，如果不足3位，用00或0补齐，前面添加%
                if (str.Length == 1)
                {
                    str = "%" + "00" + str + "A";
                }
                if (str.Length == 2)
                {
                    str = "%" + "0" + str + "A";
                }
                if (str.Length == 3)
                {
                    str = "%" + str + "A";
                }
                DecStr = DecStr + str;
            }
            //string str1 = "%" + (Convert.ToInt32(Code.Substring(0, 2), 16)).ToString() + "A";
            //string str2 = "%" + (Convert.ToInt32(Code.Substring(2, 2), 16)).ToString() + "A";
            //string str3 = "%" + (Convert.ToInt32(Code.Substring(4, 2), 16)).ToString() + "A";
            //string str4 = "%" + (Convert.ToInt32(Code.Substring(6, 2), 16)).ToString() + "A";
            //string str5 = "%" + (Convert.ToInt32(Code.Substring(8, 2), 16)).ToString() + "A";
            //string str6 = "%" + (Convert.ToInt32(Code.Substring(10, 2), 16)).ToString() + "A";
            //string str7 = "%" + (Convert.ToInt32(Code.Substring(12, 2), 16)).ToString() + "A";
            //string str8 = "%" + (Convert.ToInt32(Code.Substring(14, 2), 16)).ToString() + "A";
            //DecStr = str1 + str2 + str3 + str4 + str5 + str6 + str7 + str8;
            return true;
        }


        public string CurrentUTCTimeStamp(bool IsMinSecond = false)
        {
            var va = DateTime.Now.AddHours(-8) - new DateTime(1970, 1, 1, 0, 0, 0);
            long times = Convert.ToInt64(IsMinSecond ?  va.TotalMilliseconds : va.TotalSeconds);
            //整体转化为16进制
            string str = Convert.ToString(times, 16).ToUpper().PadLeft(8, '0');
            return str;
        }

        //转化为本地时间
        //public string CurrentUTCTimeStamp(bool IsMinSecond = false)
        //{
        //    var va = DateTime.Now.ToLocalTime() - new DateTime(1970, 1, 1, 0, 0, 0);
        //    long times = Convert.ToInt64(IsMinSecond ? va.TotalMilliseconds : va.TotalSeconds);
        //    //整体转化为16进制
        //    string str = Convert.ToString(times, 16).ToUpper().PadLeft(8, '0');
        //    return str;
        //}
    }
}
