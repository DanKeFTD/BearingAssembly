using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Ports;
using System.Runtime.InteropServices;


namespace AttachMachine.HardWare
{
    class Light
    {
        //光源控制卡1 ---0
        [DllImport(@"LightCardControl.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        public static extern bool CreatLightCom(int ComName);

        [DllImport(@"LightCardControl.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        public static extern bool CloseLightCom(int ComName);

        [DllImport(@"LightCardControl.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        public static extern bool SetLightCard(bool CH1OnOff, int CH1Brightness, bool CH2OnOff, int CH2Brightness, bool CH3OnOff, int Brightness, bool CH4OnOff, int CH4Brightness);

   
       
        //光源控制卡2-----1
        [DllImport(@"LightCardControl.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        public static extern bool CreatLightCom2(int ComName);

        [DllImport(@"LightCardControl.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        public static extern bool CloseLightCom2(int ComName);

        [DllImport(@"LightCardControl.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        public static extern bool SetLightCard2(bool CH1OnOff, int CH1Brightness, bool CH2OnOff, int CH2Brightness, bool CH3OnOff, int Brightness, bool CH4OnOff, int CH4Brightness);
        

        //设定光源控制卡的类型(比如：(0,1))==光源控制卡0，1是CST光源控制卡,0是迈点光源
        [DllImport(@"LightCardControl.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        public static extern bool SetComType(int CardId, int Type);


    }
}
