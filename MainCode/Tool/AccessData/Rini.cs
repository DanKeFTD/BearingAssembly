using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using vb = Microsoft.VisualBasic;


namespace Tool
{
    class Rini
    {
        #region //VB-mid
        public static string Mid(string param, int startIndex, int length)//vb mid
        {
            string result = param.Substring(startIndex, length);
            return result;
        }
        #endregion
        #region //十六转二进制
        public static string hex_bin(string HEXS, string b)//plc 十六 进制导二进制
        {
            if (HEXS.Length == 1)
            { HEXS = "000" + HEXS; }
            if (HEXS.Length == 2)
            { HEXS = "00" + HEXS; }
            if (HEXS.Length == 3)
            { HEXS = "0" + HEXS; }
            int i = 0;
            string bin = "";
            string bx = "";
            for (i = 0; i < 4; i++)
            {
                bx = HEXS.Substring(i + 1, 1);
                if (bx == "0") { bin = bin + "0000"; }
                if (bx == "1") { bin = bin + "0001"; }
                if (bx == "2") { bin = bin + "0010"; }
                if (bx == "3") { bin = bin + "0011"; }
                if (bx == "4") { bin = bin + "0100"; }
                if (bx == "5") { bin = bin + "0101"; }
                if (bx == "6") { bin = bin + "0110"; }
                if (bx == "7") { bin = bin + "0111"; }
                if (bx == "8") { bin = bin + "1000"; }
                if (bx == "9") { bin = bin + "1001"; }
                if (bx == "A") { bin = bin + "1010"; }
                if (bx == "B") { bin = bin + "1011"; }
                if (bx == "C") { bin = bin + "1100"; }
                if (bx == "D") { bin = bin + "1101"; }
                if (bx == "E") { bin = bin + "1110"; }
                if (bx == "F") { bin = bin + "1111"; }
            }
            b = bin;
            return b;
        }
        #endregion
        #region //二进制转十六进制
        public static string bin_hex(string a, string b)//plc 二 进制导十六进制
        {
            int l = 0;
            int i = 0;
            int C = 0;
            string Xhex = "";
            string H = "";
            l = a.Length;
            switch (l)
            {
                case 1:
                    a = "000000000000000" + a;
                    break;
                case 2:
                    a = "00000000000000" + a;
                    break;
                case 3:
                    a = "0000000000000" + a;
                    break;
                case 4:
                    a = "000000000000" + a;
                    break;
                case 5:
                    a = "00000000000" + a;
                    break;
                case 6:
                    a = "0000000000" + a;
                    break;
                case 7:
                    a = "000000000" + a;
                    break;
                case 8:
                    a = "00000000" + a;
                    break;
                case 9:
                    a = "0000000" + a;
                    break;
                case 10:
                    a = "000000" + a;
                    break;
                case 11:
                    a = "00000" + a;
                    break;
                case 12:
                    a = "0000" + a;
                    break;
                case 13:
                    a = "000" + a;
                    break;
                case 14:
                    a = "00" + a;
                    break;
                case 15:
                    a = "0" + a;
                    break;
            }

            for (i = 0; i < 4; i++)
            {
                if (i == 0) C = 1;
                if (i == 1) C = 5;
                if (i == 2) C = 9;
                if (i == 3) C = 13;

                H = a.Substring(C, 4);
                switch (H)
                {
                    case "0000":
                        Xhex = Xhex + "0";
                        break;
                    case "0001":
                        Xhex = Xhex + "1";
                        break;
                    case "0010":
                        Xhex = Xhex + "2";
                        break;
                    case "0011":
                        Xhex = Xhex + "3";
                        break;
                    case "0100":
                        Xhex = Xhex + "4";
                        break;
                    case "0101":
                        Xhex = Xhex + "5";
                        break;
                    case "0110":
                        Xhex = Xhex + "6";
                        break;
                    case "0111":
                        Xhex = Xhex + "7";
                        break;
                    case "1000":
                        Xhex = Xhex + "8";
                        break;
                    case "1001":
                        Xhex = Xhex + "9";
                        break;
                    case "1010":
                        Xhex = Xhex + "A";
                        break;
                    case "1011":
                        Xhex = Xhex + "B";
                        break;
                    case "1100":
                        Xhex = Xhex + "C";
                        break;
                    case "1101":

                        Xhex = Xhex + "D";
                        break;
                    case "1110":

                        Xhex = Xhex + "E";
                        break;
                    case "1111":
                        Xhex = Xhex + "F";
                        //End Select
                        break;
                }
            }
            b = Xhex;
            return b;
        }
        #endregion
        #region //十进制转十六进制
        public static string Decimal_Hex(string a, int b)  //十进制转16进制
        {
            switch (Convert.ToString(b, 16).Length)
            {

                case 1:
                    a = "000" + Convert.ToString(b, 16);
                    break;
                case 2:
                    a = "00" + Convert.ToString(b, 16);
                    break;
                case 3:
                    a = "0" + Convert.ToString(b, 16);
                    break;
                case 4:
                    a = Convert.ToString(b, 16);
                    break;
            }
            return a ;
        }
        #endregion
        #region //crc16
        public static byte[] crc16(byte[] data, int len)//crc16
        {
            byte[] temdata = new byte[2];
            int xda, xdapoly;
            int i, j, xdabit;
            xda = 0xFFFF;
            xdapoly = 0xA001;
            for (i = 0; i < len; i++)
            {
                xda ^= data[i];
                for (j = 0; j < 8; j++)
                {
                    xdabit = (int)(xda & 0x01);
                    xda >>= 1;
                    if (xdabit == 1)
                        xda ^= xdapoly;
                }
            }
            temdata[0] = (byte)(xda & 0xFF);
            temdata[1] = (byte)(xda >> 8);
            return temdata;
        }
        #endregion
        #region //crc
        public static byte[] crc16s(byte[] data)//crc
        {
            byte[] temdata = new byte[data.Length + 2];
            int xda, xdapoly;
            int i, j, xdabit;
            xda = 0xFFFF;
            xdapoly = 0xA001;
            for (i = 0; i < data.Length; i++)
            {
                xda ^= data[i];
                for (j = 0; j < 8; j++)
                {
                    xdabit = (int)(xda & 0x01);
                    xda >>= 1;
                    if (xdabit == 1)
                        xda ^= xdapoly;
                }
            }
            Array.Copy(data, 0, temdata, 0, data.Length);
            temdata[temdata.Length - 2] = (byte)(xda & 0xFF);
            temdata[temdata.Length - 1] = (byte)(xda >> 8);
            return temdata;
        }
        #endregion
        #region 文本转ASC
        public static byte[] strToToHexByte(string hexString)//文本到ASC
        {
            hexString = hexString.Replace(" ", "");
            if ((hexString.Length % 2) != 0) { hexString += " "; }
            byte[] returnBytes = new byte[hexString.Length / 2];
            for (int i = 0; i < returnBytes.Length; i++)
                returnBytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
            return returnBytes;
        }
        #endregion
    }
}
