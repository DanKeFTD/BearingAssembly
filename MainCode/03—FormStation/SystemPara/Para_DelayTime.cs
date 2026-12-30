using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tool;

namespace AttachMachine
{


    public static class Para_DelayTime
    {
        //======总体
        public static double CylInposCheckAlarmOverTime = 5;
        public static double AirCheckAlarmOverTime = 3;
        public static double SiloSafeDooOpenAlarmOverTime = 5;

        public static double LensTrayPhotoDelayTime = 0.1;
        public static double BarryTrayPhotoDelayTime = 0.1;
        public static double TipDownPhotoDelayTime = 0.1;
        public static double TipUpPhotoDelayTime = 0.1;

        public static double CoverLineCylDelayTime = 0.1;

        public static double CylDelayTime = 0.1;//气缸动作延时(到位延时)

        public static double AxisZInTarPosDelayTime = 0.1;//Z轴到位延时

        public static double 吸真空DelayTime = 0.1;//真空检测延时
        public static double SiloSteadyCylDelayTime = 0.1;

        public static double LensTraySteadyCylDelayTime = 0.1;

        public static double AutoRunStopAbnormalOverTime = 5000;

        public static double ThrowMatDelayTime = 0.5;

        public static double AutoExitTime = 2000;


        //1、Z轴Tray盘取放料到位延
        //2、芯片吸真空延时

        public static bool WritePara(string strPath)
        {
            try
            {
                IniOperate.Write("DelayTime", "CylInposCheckAlarmOverTime", Para_DelayTime.CylInposCheckAlarmOverTime.ToString(), strPath);
                IniOperate.Write("DelayTime", "AirCheckAlarmOverTime", Para_DelayTime.AirCheckAlarmOverTime.ToString(), strPath);
                IniOperate.Write("DelayTime", "SiloSafeDooOpenAlarmOverTime", Para_DelayTime.SiloSafeDooOpenAlarmOverTime.ToString(), strPath);

                IniOperate.Write("DelayTime", "LensTrayPhotoDelayTime", Para_DelayTime.LensTrayPhotoDelayTime.ToString(), strPath);
                IniOperate.Write("DelayTime", "BarryTrayPhotoDelayTime", Para_DelayTime.BarryTrayPhotoDelayTime.ToString(), strPath);
                IniOperate.Write("DelayTime", "TipDownPhotoDelayTime", Para_DelayTime.TipDownPhotoDelayTime.ToString(), strPath);
         
                IniOperate.Write("DelayTime", "CoverLineCylDelayTime", Para_DelayTime.CoverLineCylDelayTime.ToString(), strPath);
                IniOperate.Write("DelayTime", "SiloSteadyCylDelayTime", Para_DelayTime.SiloSteadyCylDelayTime.ToString(), strPath);
             
                IniOperate.Write("DelayTime", "LensTraySteadyCylDelayTime", Para_DelayTime.LensTraySteadyCylDelayTime.ToString(), strPath);
                IniOperate.Write("DelayTime", "AutoRunStopAbnormalOverTime", Para_DelayTime.AutoRunStopAbnormalOverTime.ToString(), strPath);

                IniOperate.Write("DelayTime", "ThrowMatDelayTime", Para_DelayTime.ThrowMatDelayTime.ToString(), strPath);
                IniOperate.Write("DelayTime", "CylDelayTime", Para_DelayTime.CylDelayTime.ToString(), strPath);
                IniOperate.Write("DelayTime", "TipUpPhotoDelayTime", Para_DelayTime.TipUpPhotoDelayTime.ToString(), strPath);

                IniOperate.Write("DelayTime", "AxisZInTarPosDelayTime", Para_DelayTime.AxisZInTarPosDelayTime.ToString(), strPath);
                IniOperate.Write("DelayTime", "吸真空DelayTime", Para_DelayTime.吸真空DelayTime.ToString(), strPath);
            }
            catch
            {
                return false;
            }
            return true;
        }

        public static bool ReadPara(string strPath)
        {
            try
            {
                CylInposCheckAlarmOverTime = IniOperate.Read_double("DelayTime", "CylInposCheckAlarmOverTime", strPath);
                AirCheckAlarmOverTime = IniOperate.Read_double("DelayTime", "AirCheckAlarmOverTime", strPath);
                SiloSafeDooOpenAlarmOverTime = IniOperate.Read_double("DelayTime", "SiloSafeDooOpenAlarmOverTime", strPath);

                LensTrayPhotoDelayTime = IniOperate.Read_double("DelayTime", "LensTrayPhotoDelayTime", strPath);
                BarryTrayPhotoDelayTime = IniOperate.Read_double("DelayTime", "BarryTrayPhotoDelayTime", strPath);
                TipDownPhotoDelayTime = IniOperate.Read_double("DelayTime", "TipDownPhotoDelayTime", strPath);

                CoverLineCylDelayTime = IniOperate.Read_double("DelayTime", "CoverLineCylDelayTime", strPath);
                SiloSteadyCylDelayTime = IniOperate.Read_double("DelayTime", "SiloSteadyCylDelayTime", strPath);

                LensTraySteadyCylDelayTime = IniOperate.Read_double("DelayTime", "LensTraySteadyCylDelayTime", strPath);
                AutoRunStopAbnormalOverTime = IniOperate.Read_double("DelayTime", "AutoRunStopAbnormalOverTime", strPath);

                ThrowMatDelayTime = IniOperate.Read_double("DelayTime", "ThrowMatDelayTime", strPath);
                TipUpPhotoDelayTime = IniOperate.Read_double("DelayTime", "TipUpPhotoDelayTime", strPath);
                ThrowMatDelayTime = IniOperate.Read_double("DelayTime", "ThrowMatDelayTime", strPath);
                CylDelayTime = IniOperate.Read_double("DelayTime", "CylDelayTime", strPath);

                AxisZInTarPosDelayTime = IniOperate.Read_double("DelayTime", "AxisZInTarPosDelayTime", strPath);
                吸真空DelayTime = IniOperate.Read_double("DelayTime", "吸真空DelayTime", strPath);

                
            }
            catch
            {
                return false;
            }
            return true;
        }
    }
}
