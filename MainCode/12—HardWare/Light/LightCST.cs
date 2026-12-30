using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Ports;

namespace AttachMachine.HardWare
{
    /// <summary>
    /// CST光源
    /// </summary>
    public class LightCST
    {
        private SerialPort serialPort ;
        public LightCST()
        {
            serialPort = new SerialPort();
        }

        public bool m_IsOpen = false;
        public string SerialName = "COM1";

        public bool OpenLightController(string SerialPortName)
        {
            if (CreatPort(SerialPortName) == true)
            {
                m_IsOpen = true;
                return true;
            }
            else
            {
                m_IsOpen = false;
                return false;
            }
        }

        public bool CloseLightController()
        {
            if (ClosePort() == true)
            {
                m_IsOpen = false;
                return true;
            }
            else
            {
                return false;
            }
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

        public bool SetIntensity(int Channel,int ChVal)
        {
            try
            {
                String strCommand = "";
                String strCommand1 = "";
                String strCommand2 = "";
                String strCommand3 = "";
                String strCommand4 = "";
                if(Channel == 1)
                {
                    strCommand1 = "S" + ChVal.ToString().PadLeft(3, '0') + "T"; 
                    strCommand2 = "S000F";
                    strCommand3 = "S000F";
                    strCommand4 = "S000F";
                }
                else if (Channel == 2)
                {
                    strCommand1 = "S000F";
                    strCommand2 = "S" + ChVal.ToString().PadLeft(3, '0') + "T"; 
                    strCommand3 = "S000F";
                    strCommand4 = "S000F";
                }
                else if (Channel == 3)
                {
                    strCommand1 = "S000F";
                    strCommand2 = "S000F";
                    strCommand3 = "S" + ChVal.ToString().PadLeft(3, '0') + "T"; 
                    strCommand4 = "S000F";
                }
                else if (Channel == 4)
                {
                    strCommand1 = "S000F";
                    strCommand2 = "S000F";
                    strCommand3 = "S000F";
                    strCommand4 = "S" + ChVal.ToString().PadLeft(3, '0') + "T";
                }
                strCommand = strCommand1 + strCommand2 + strCommand3 + strCommand4 + "C#\r";
                serialPort.WriteLine(strCommand);
            }
            catch
            {
                return false;
            }
            return true;
        }


        //多通道 亮度设置
        public bool SetIntensity(bool Ch1OnOff, int Ch1Val, bool Ch2OnOff, int Ch2Val, bool Ch3OnOff, int Ch3Val, bool Ch4OnOff, int Ch4Val)
        {
            try
            {
                String comandstr;
                if (Ch1OnOff == true)
                {
                    comandstr = "S" + Ch1Val.ToString().PadLeft(3, '0') + "T";  //PadLeft字符串实现补位(if Ch1Val=60)=====>>comandstr=S060T;
                }
                else
                {
                    comandstr = "S" + Ch1Val.ToString().PadLeft(3, '0') + "F";
                }

                if (Ch2OnOff == true)
                {
                    comandstr = comandstr + Ch2Val.ToString().PadLeft(3, '0') + "T";
                }
                else
                {
                    comandstr = comandstr + Ch2Val.ToString().PadLeft(3, '0') + "F";
                }

                if (Ch3OnOff == true)
                {
                    comandstr = comandstr + Ch3Val.ToString().PadLeft(3, '0') + "T";
                }
                else
                {
                    comandstr = comandstr + Ch3Val.ToString().PadLeft(3, '0') + "F";
                }

                if (Ch4OnOff == true)
                {
                    comandstr = comandstr + Ch4Val.ToString().PadLeft(3, '0') + "TC#\r";
                }
                else
                {
                    comandstr = comandstr + Ch4Val.ToString().PadLeft(3, '0') + "FC#\r";
                }
                serialPort.WriteLine(comandstr);
            }
            catch
            { }
            return true;
        }
    }
}
