
//时间：2021年01月21日
//修改：LXH


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Ports;

namespace AttachMachine.HardWare
{
    /// <summary>
    /// 迈点光源
    /// </summary>
    public class LightMD
    {
        private SerialPort serialPort;

        public LightMD()
        {
            serialPort = new SerialPort();
        }

        public bool CreatPort(String PortName)
        {
            serialPort.PortName = PortName;
            serialPort.BaudRate = 19200;
            serialPort.DataBits = 8;
            serialPort.Handshake = Handshake.None;
            serialPort.Parity = Parity.None;
            serialPort.StopBits = StopBits.One;
            serialPort.Open();
            return true;
        }

        public bool ClosePort()
        {
            serialPort.Close();
            return true;
        }

        // 设置 单通道亮度
        public bool SetLight(int Channel, int ChVal)
        {
            try
            {
                String comandstr;
                if (Channel == 1)
                {
                    comandstr = "SA" + ChVal.ToString().PadLeft(4, '0') + "#";
                    serialPort.WriteLine(comandstr);
                }
                else if (Channel == 2)
                {
                    comandstr = "SB" + ChVal.ToString().PadLeft(4, '0') + "#";
                    serialPort.WriteLine(comandstr);
                }
                else if (Channel == 3)
                {
                    comandstr = "SC" + ChVal.ToString().PadLeft(4, '0') + "#";
                    serialPort.WriteLine(comandstr);
                }
                else if (Channel == 4)
                {
                    comandstr = "SD" + ChVal.ToString().PadLeft(4, '0') + "#";
                    serialPort.WriteLine(comandstr);
                }
                else
                {

                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        //获取 单通道亮度
        public bool GetLight(int Channel, out int ChVal)
        {
            try
            {
                string comandstr;
                string strReturn;
                if (Channel == 1)
                {
                    comandstr = "SA#";
                    serialPort.WriteLine(comandstr);
                    strReturn = serialPort.ReadLine();
                    if (strReturn.Length == 5 && strReturn.Substring(0,1)=="a")
                    {
                        ChVal = Convert.ToInt16(strReturn.Substring(1));
                        return true;
                    }
                    else
                    {
                        ChVal = -1;
                        return false;
                    }       
                }
                else if (Channel == 2)
                {
                    comandstr = "SB#";
                    serialPort.WriteLine(comandstr);
                    strReturn = serialPort.ReadLine();
                    if (strReturn.Length == 5 && strReturn.Substring(0, 1) == "b")
                    {
                        ChVal = Convert.ToInt16(strReturn.Substring(1));
                        return true;
                    }
                    else
                    {
                        ChVal = -1;
                        return false;
                    }       
                }
                else if (Channel == 3)
                {
                    comandstr = "SC#";
                    serialPort.WriteLine(comandstr);
                    strReturn = serialPort.ReadLine();
                    if (strReturn.Length == 5 && strReturn.Substring(0, 1) == "c")
                    {
                        ChVal = Convert.ToInt16(strReturn.Substring(1));
                        return true;
                    }
                    else
                    {
                        ChVal = -1;
                        return false;
                    }       
                }
                else if (Channel == 4)
                {
                    comandstr = "SD#";
                    serialPort.WriteLine(comandstr);
                    strReturn = serialPort.ReadLine();
                    if (strReturn.Length == 5 && strReturn.Substring(0, 1) == "d")
                    {
                        ChVal = Convert.ToInt16(strReturn.Substring(1));
                        return true;
                    }
                    else
                    {
                        ChVal = -1;
                        return false;
                    }       
                }
                else
                {
                    ChVal = -1;
                    return false;
                }
            }
            catch
            {
                ChVal = -1;
                return false;
            }
        }

        //多通道 亮度设置
        public bool SetLight(bool Ch1OnOff, int Ch1Val, bool Ch2OnOff, int Ch2Val, bool Ch3OnOff, int Ch3Val, bool Ch4OnOff, int Ch4Val)
        {
            try
            {
                String comandstr;
                if (Ch1OnOff == true)
                {
                    comandstr = "SA" + Ch1Val.ToString().PadLeft(4, '0') + "#";
                }
                else
                {
                    comandstr = "SA" + Ch1Val.ToString().PadLeft(4, '0') + "#";
                }

                if (Ch2OnOff == true)
                {
                    comandstr += "SB" + Ch2Val.ToString().PadLeft(4, '0') + "#";
                }
                else
                {
                    comandstr += "SB" + Ch2Val.ToString().PadLeft(4, '0') + "#";
                }

                if (Ch3OnOff == true)
                {
                    comandstr += "SC" + Ch3Val.ToString().PadLeft(4, '0') + "#";
                }
                else
                {
                    comandstr += "SC" + Ch3Val.ToString().PadLeft(4, '0') + "#";
                }

                if (Ch4OnOff == true)
                {
                    comandstr += "SD" + Ch4Val.ToString().PadLeft(4, '0') + "#"; ;
                }
                else
                {
                    comandstr += "SD" + Ch4Val.ToString().PadLeft(4, '0') + "#";
                }
                serialPort.WriteLine(comandstr);
                return true;
            }
            catch
            {
                return false;
            }
        }

    }
}
