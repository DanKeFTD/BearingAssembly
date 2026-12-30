using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using System.IO;
using Tool;

namespace VisionTool
{
    //相机参数
    public class CamPara : ToolParaBase
    {
        public int WorkMode;	      	 //工作类型,0为连续模式，1为触发模式

        public double ExpourseTime;	     //曝光时间
        public double Gain;              //增益
        public double DigitalShift;      //数字增益
        public double Brightness;	     //亮度
        public double Contrast;	         //对比度
        public int Hue;		             //色度
        public int Sharpness;	         //锐度
        public int Saturation;	         //饱和度

        public int Depth;		    //图像深度
        public float dX;		   //物理坐标X		
        public float dY;		   //物理坐标Y
        public double dScale;	   //像素当量
        public int nMirrorX;
        public int nMirrorY;

        public double CamAngle;   //相机安装角度
        public double dRMS;       //像素计算均方差

        public string SectionName;

        public bool WritePara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\CamPara.ini";
            if(File.Exists(strParaPath) == false)
            {
                File.Create(strParaPath).Dispose();
            }
            try
            {
                IniOperate.Write("CamPara", "ExpourseTime", ExpourseTime.ToString(), strParaPath);
                IniOperate.Write("CamPara", "Gain", Gain.ToString(), strParaPath);
                IniOperate.Write("CamPara", "dScale", dScale.ToString(), strParaPath);
                IniOperate.Write("CamPara", "CamAngle", CamAngle.ToString(), strParaPath);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool ReadPara(string strFolderPath, ref string Result)
        {
            string strParaPath = strFolderPath + "\\CamPara.ini";
            try
            {
                ExpourseTime = IniOperate.Read_double("CamPara", "ExpourseTime", strParaPath);
                Gain = IniOperate.Read_double("CamPara", "Gain", strParaPath);
                dScale = IniOperate.Read_double("CamPara", "dScale", strParaPath);
                CamAngle = IniOperate.Read_double("CamPara", "CamAngle", strParaPath);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }

    // 触发模式选择：0-连续模式；1-触发模式
    public enum TriggerModeEnum
    {
        Continuous = 0,
        Single = 1
    };

    // 触发源选择:0 - Line0 ;1 - Line1; 2 - Line2; 3 - Line3; 4 - Counter; 7 - Software;
    public enum TriggerSourceEnum
    {
        Line0 = 0,
        Line1 = 1,
        Line2 = 2,
        Line3 = 3,
        Software = 7,
    };

    //
    public abstract class CamBase
    {
        public abstract bool OpenCamera(string SerialNumber);
        public abstract int CloseCamera();
        public abstract void GetImage(out HImage hImg);
        public abstract bool WaitImage(out HImage hImg);

        /// <summary>
        /// 增益设置
        /// </summary>
        /// <param name="Gain"></param>
        /// <returns></returns>
        public abstract int SetGain(double Gain);
        public abstract int GetGain(out double Gain);
        public abstract int GetGainRange(out double GainMin, out double GainMax);

        /// <summary>
        /// 曝光时间
        /// </summary>
        /// <param name="ExpourseTime"></param>
        /// <returns></returns>
        public abstract int SetExpourseTime(double ExpourseTime);
        public abstract int GetExpourseTime(out double ExpourseTime);
        public abstract int GetExpourseTimeRange(out double ExpourseTimeMin, out double ExpourseTimeMax);

        /// <summary>
        /// 亮度
        /// </summary>
        /// <param name="Brightness"></param>
        /// <returns></returns>
        public abstract int SetBrightness(int Brightness);
        public abstract int GetBrightness(out int Brightness);
        public abstract int GetBrightnessRange(out int BrightnessMin, out int BrightnessMax);

        /// <summary>
        /// Gama
        /// </summary>
        /// <param name="gama"></param>
        /// <returns></returns>
        public abstract int SetGamma(int Gamma);
        public abstract int GetGamma(out int Gamma);
        public abstract int GetGammaRange(out int GammaMin, out int GammaMax);

        /// <summary>
        /// 翻转
        /// </summary>
        /// <param name="YesNo"></param>
        /// <returns></returns>
        public abstract int SetReverseX(bool YesNo);
        public abstract int SetReverseY(bool YesNo);


        public abstract int StartGrab();
        public abstract int StopGrab();
        public abstract int SetTrigerMode(int OnOff);
        public abstract int SoftTrigger();
    }
}
