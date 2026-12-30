using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

using CameraHandle = System.Int32;

using MVSDK;//使用SDK接口
using HalconDotNet;
using VisionTool;

namespace AttachMachine.HardWare
{
    public class CameraMD : CamBase
    {
        //[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        //public delegate void pfnCameraGrabberFrameCallback(IntPtr Grabber, IntPtr pFrameBuffer, ref tSdkFrameHead pFrameHead, IntPtr Context);

        #region variable
        protected IntPtr m_Grabber;            //相机采集器(另外一种图像采集方式)
        protected CameraHandle m_hCamera;     //相机句柄
        protected tSdkCameraDevInfo m_DevInfo;     //相机信息
        protected pfnCameraGrabberFrameCallback m_FrameCallback;
        protected pfnCameraGrabberSaveImageComplete m_SaveImageComplete;

        CameraSdkStatus status = 0;
        protected tSdkCameraCapbility Cap;    //根据相机描述信息，设定控件的参数调节范围.
        #endregion


        public int m_nCamID = -1;
        public string m_sKeyIni = "";//在Ini文件中的关键字段
        public string m_sSerNum = "";//

        public CamPara[] m_CamPara = new CamPara[4];  //相机参数
        public HImage m_CamImg = new HImage();     //图像变量
        public bool m_GetImgFinish = false;           //标志位：图像获取完成
        public bool m_IsOpen = false;                 //标志位：图像连接

        public int m_CamID = -1;            //相机ID
        public int m_nRowDir = 1; //相机X安装方向（图像列方向）
        public int m_nColDir = 1; //相机X安装方向（图像行方向）

        public double ImgWidth;		//图像宽度
        public double ImgHeight;    //图像高度

        // GPIO模式
        public enum emCameraGPIOMode
        {
            IOMODE_TRIG_INPUT = 0,		//触发输入
            IOMODE_STROBE_OUTPUT,		//闪光灯输出
            IOMODE_GP_INPUT,			//通用型输入
            IOMODE_GP_OUTPUT,			//通用型输出
            IOMODE_PWM_OUTPUT,			//PWM型输出
        }
        public enum TriggerModeEnum
        {
            Continuous = 0,
            Single = 1,

        };

        public CameraMD()
        {
            for (int i = 0; i <= 3; i++)
            {
                m_CamPara[i] = new CamPara();
                m_CamImg = new HImage();
            }
        }

        /// <summary>
        /// 打开相机
        /// </summary>
        /// <param name="SerialNumber">相机序列号</param>
        /// <returns></returns>
        public override bool OpenCamera(string SerialNumber)
        {
            tSdkCameraDevInfo[] DevInfoList;    //相机列表
            //遍历相机
            MvApi.CameraEnumerateDevice(out DevInfoList);
            int NumDev = (DevInfoList != null ? DevInfoList.Length : 0);
            //判断相机数量
            if (NumDev < 1)
            {
                m_IsOpen = false;
                return false;
            }
            // int NumDev = (m_DevInfo != null ? Math.Min(m_DevInfo.Length, 10) : 0);
            //判断相机信息
            for (int i = 0; i < DevInfoList.Length; i++)
            {
                //判断设备信息
                string strSn = System.Text.Encoding.Default.GetString(DevInfoList[i].acSn);
                if (strSn.Substring(0, 12) == SerialNumber)   //如果 相等
                {
                    // 从设备信息创建 Grabber
                    if (MvApi.CameraGrabber_Create(out m_Grabber, ref DevInfoList[i]) == CameraSdkStatus.CAMERA_STATUS_SUCCESS)
                    {
                        //相机信息
                        m_DevInfo = DevInfoList[i];
                        // 从 相机Grabber 创建 相机句柄
                        status = MvApi.CameraGrabber_GetCameraHandle(m_Grabber, out m_hCamera);

                        //MvApi.CameraGrabber_SetRGBCallback(m_Grabber, m_FrameCallback, IntPtr.Zero);
                        m_SaveImageComplete = new MVSDK.pfnCameraGrabberSaveImageComplete(SaveImgCompeleteFun);
                        status = MvApi.CameraGrabber_SetSaveImageCompleteCallback(m_Grabber, m_SaveImageComplete, IntPtr.Zero);
                      
                        // 
                        status = MvApi.CameraGetCapability(m_hCamera, out Cap);
                        if (Cap.sIspCapacity.bMonoSensor != 0)
                        {
                            // 黑白相机设置ISP输出灰度图像,彩色相机ISP默认会输出BGR24图像
                            status = MvApi.CameraSetIspOutFormat(m_hCamera, (uint)MVSDK.emImageFormat.CAMERA_MEDIA_TYPE_MONO8);
                        }
                        status = MvApi.CameraSetAeState(m_hCamera, 0);//设置为手动曝光模式

                        //status = MvApi.CameraGrabber_StopLive(m_Grabber); //停止拉流
                        //status = MvApi.CameraSetTriggerMode(m_hCamera, 1);
                        //status = MvApi.CameraGrabber_StartLive(m_Grabber); //开始拉流
                        m_IsOpen = true;
                        return true;
                    }
                }
            }
            m_IsOpen = false;
            return false;
        }
        public override int CloseCamera()
        {
            try
            {
                if(m_hCamera !=0)
                {
                    m_hCamera = -1;
                    status = MvApi.CameraGrabber_Destroy(m_Grabber);
                }    
            }
            catch
            {
                return -1;
            }
            return (int)status;
        }

        /// <summary>
        /// 注册回调函数
        /// </summary>
        /// <param name="pFunc">回调函数</param>
        /// <param name="bExternalRegister">标志位：是否从外部注册</param>
        /// <returns></returns>
        public int RegisterImgCallBack(pfnCameraGrabberFrameCallback pFunc,bool bExternalRegister)
        {
            try
            {
                if (bExternalRegister == true)
                {
                    status = MvApi.CameraGrabber_SetRGBCallback(m_Grabber, pFunc, IntPtr.Zero);
                }
                else
                {
                    m_FrameCallback = new MVSDK.pfnCameraGrabberFrameCallback(ImgCallBackFun);
                    status = MvApi.CameraGrabber_SetRawCallback(m_Grabber, m_FrameCallback, IntPtr.Zero);
                }
            }
            catch
            {
                return -1;
            }
            return (int)status;
        }

        private void ImgCallBackFun(IntPtr Grabber, IntPtr pFrameBuffer, ref tSdkFrameHead pFrameHead, IntPtr Context)
        {
            try
            {

                m_CamImg.Dispose();
                m_CamImg.GenImage1("byte", pFrameHead.iWidth, pFrameHead.iHeight, pFrameBuffer);
                m_GetImgFinish = true;
                //DetectCamCurImg = DetectCamCurImg.RotateImage(180 * Math.PI / 180, "constant");
                //DetectCamCurImg = DetectCamCurImg.MirrorImage("row")
            }
            catch
            {

            }
        }

        // 需要调用CameraImage_Destroy释放
        private void SaveImgCompeleteFun(IntPtr Grabber, IntPtr Image, CameraSdkStatus Status,IntPtr Context) 
        {
            try
            {
                //m_CamImg.Dispose();
                //m_CamImg.GenImage1("byte", pFrameHead.iWidth, pFrameHead.iHeight, pFrameBuffer);
                //m_GetImgFinish = true;
                ////DetectCamCurImg = DetectCamCurImg.RotateImage(180 * Math.PI / 180, "constant");
                ////DetectCamCurImg = DetectCamCurImg.MirrorImage("row")
            }
            catch
            {

            }
        }



        /// <summary>
        /// 判断相机是否连接，如果连接上，返回true；未连接，返回false
        /// </summary>
        /// <returns></returns>
        public bool IsOpen()
        {
            try
            {
                bool pOpened = false;
                status = MvApi.CameraIsOpened(ref m_DevInfo,out pOpened);
                if(status == CameraSdkStatus.CAMERA_STATUS_SUCCESS)
                {
                    return pOpened;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 获取 相机图像回调函数（内部注册回调函数） 生成的图像
        /// </summary>
        /// <param name="hImg"></param>
        public override void GetImage(out HImage hImg)
        {
            if (m_GetImgFinish == true)
            {
                m_GetImgFinish = false;
                hImg = m_CamImg.CopyImage();
                return;
            }
            else
            {
                hImg = new HImage();
                hImg.GenEmptyObj();
                //hImg = null;
            }
        }
        /// <summary>
        /// 获取 相机图像回调函数（内部注册回调函数） 生成的图像
        /// </summary>
        /// <param name="hImg"></param>
        /// <returns></returns>
        public override bool WaitImage(out HImage hImg)
        {
            if (m_GetImgFinish == true)
            {
                hImg = m_CamImg.CopyImage();
                return true;
            }
            else
            {
                hImg = new HImage();
                hImg.GenEmptyObj();
                //hImg = null;
                return false;
            }
        }


        /// <summary>
        /// 增益设置
        /// </summary>
        /// <param name="Gain"></param>
        /// <returns></returns>
        public override int SetGain(double Gain)
        { 
            try
            {
                status = MvApi.CameraSetAnalogGain(m_hCamera, (int)Gain);
            }
            catch
            {
                return -1;
            }
            return (int)status;
        }
        /// <summary>
        /// 模拟量增益设置，范围：0-200
        /// </summary>
        /// <param name="Gain"></param>
        /// <returns></returns>
        public override int GetGain(out double Gain)
        {
            try
            {
                int Value = 0;
                status = MvApi.CameraGetAnalogGain(m_hCamera, ref Value);
                //int RGain =0, GGain =0, BGain=0;
                //status = MvApi.CameraGetGain(m_hCamera, ref RGain, ref GGain, ref BGain);
                Gain = (double)Value;
            }
            catch
            {
                Gain = 0;
                return -1;
            }
            return (int)status; ;
        }
        /// <summary>
        /// 返回值 0：正常 ，1：失败
        /// </summary>
        /// <param name="GainMin">模拟量增益 最小值</param>
        /// <param name="GainMax">模拟量增益 最大值</param>
        /// <returns></returns>
        public override int GetGainRange(out double GainMin, out double GainMax)
        {
            try
            {
                GainMin = Cap.sExposeDesc.uiAnalogGainMin;
                GainMax = Cap.sExposeDesc.uiAnalogGainMax;
            }
            catch
            {
                GainMin = 0;
                GainMax = 0;
                return -1;
            }
            return 0;
        }


        /// <summary>
        /// 曝光时间
        /// </summary>
        /// <param name="ExpourseTime"></param>
        /// <returns></returns>
        public override int SetExpourseTime(double ExpourseTime)
        {
            try
            {
                status = MvApi.CameraSetExposureTime(m_hCamera, (double)ExpourseTime);
            }
            catch
            {
                return -1;
            }
            return (int)status ;
        }
        public override int GetExpourseTime(out double ExpourseTime)
        {
            try
            {
                double Ex =0;
                status = MvApi.CameraGetExposureTime(m_hCamera,ref Ex);
                ExpourseTime = Ex;
            }
            catch
            {
                ExpourseTime = 0;
                return -1;
            }
            return (int)status;
        }
        public override int GetExpourseTimeRange(out double ExpourseTimeMin, out double ExpourseTimeMax)
        {
            try
            {
                double ExMin = 0, ExMax = 0, ExStep= 0;
                status = MvApi.CameraGetExposureTimeRange(m_hCamera, ref ExMin,ref ExMax,ref ExStep);
                ExpourseTimeMin = (float)ExMin;
                ExpourseTimeMax = (float)ExMax;
            }
            catch
            {
                ExpourseTimeMin = 0;
                ExpourseTimeMax = 0;
                return -1;
            }
            return (int)status;
        }


        /// <summary>
        /// 亮度
        /// </summary>
        /// <param name="Brightness"></param>
        /// <returns></returns>
        public override int SetBrightness(int Brightness)
        {

            return 1;
        }
        public override int GetBrightness(out int Brightness)
        {
            Brightness = 0;
            return 1;
        }
        public override int GetBrightnessRange(out int BrightnessMin, out int BrightnessMax)
        {
            BrightnessMin = 0;
            BrightnessMax = 0;

            return 1;
        }

        /// <summary>
        /// Gama
        /// </summary>
        /// <param name="gama"></param>
        /// <returns></returns>
        public override int SetGamma(int Gamma)
        {
            try
            {
                status = MvApi.CameraSetGamma(m_hCamera,Gamma);
            }
            catch
            {
                return -1;
            }
            return (int)status;
        }
        public override int GetGamma(out int Gamma)
        {
            try
            {
                int Gam = 0;
                status = MvApi.CameraGetGamma(m_hCamera,ref Gam);
                Gamma = Gam;
            }
            catch
            {
                Gamma = 0;
                return -1;
            }
            return (int)status;
        }
        public override int GetGammaRange(out int GammaMin, out int GammaMax)
        {
            //try
            //{
            //    double GamMin = 0, GamMax = 0, GamStep = 0;
            //    status = MvApi.CameraGetGammaRange(m_hCamera, ref GamMin, ref GamMax, ref GamStep);
            //    ExpourseTimeMin = (float)ExMin;
            //    ExpourseTimeMax = (float)ExMax;
            //}
            //catch
            //{
            //    ExpourseTimeMin = 0;
            //    ExpourseTimeMax = 0;
            //    return -1;
            //}
            //return (int)status;
            GammaMin = 0;
            GammaMax = 0;

            return 1;
        }

        public  int SetContrast(int Contrast)
        {
            try
            {
                status = MvApi.CameraSetContrast(m_hCamera, Contrast);
            }
            catch
            {
                return -1;
            }
            return (int)status;
        }

        public int GetContrast(out int Contrast)
        {
            try
            {
                int Value = 0;
                status = MvApi.CameraGetContrast(m_hCamera, ref Value);
                Contrast = Value;
            }
            catch
            {
                Contrast = 0;
                return -1;
            }
            return (int)status;
        }



        /// <summary>
        /// 翻转
        /// </summary>
        /// <param name="YesNo"></param>
        /// <returns></returns>
        public override int SetReverseX(bool YesNo)
        {
            try
            {
                uint bDisable = 0;
                uint bEnable = 1;
                status = MvApi.CameraSetMirror(m_hCamera, 0, YesNo ? bEnable : bDisable);    //参数2 为0表示 水平翻转，参数2 为1表示 垂直翻转，
            }
            catch
            {
                return -1;
            }
            return (int)status;
        }
        public override int SetReverseY(bool YesNo)
        {
            try
            {
                uint bDisable = 0;
                uint bEnable = 1;
                status = MvApi.CameraSetMirror(m_hCamera, 1, YesNo ? bEnable : bDisable);  //参数2 为0表示 水平翻转，参数2 为1表示 垂直翻转，
            }
            catch
            {
                return -1;
            }
            return (int)status;
        }


        /// <summary>
        /// Rot 表示 旋转角度deg
        /// </summary>
        /// <param name="Rot"></param>
        /// <returns></returns>
        public int SetRotate(int Rot)
        {
            try
            {
                int nValue = -1;
                if(Rot==90)
                {
                    nValue = 1;
                }
                else if (Rot == 180)
                {
                    nValue = 2;
                }
                else if (Rot == 270)
                {
                    nValue = 3;
                }
                 else
                {
                    nValue = 0;
                }
                status = MvApi.CameraSetRotate(m_hCamera, nValue);
            }
            catch
            {
                return -1;
            }
            return (int)status;
        }

        public override int StartGrab()
        {
            try
            {
                if (m_Grabber != IntPtr.Zero)
                    status = MvApi.CameraGrabber_StartLive(m_Grabber);
            }
            catch
            {
                return -1;
            }
            return (int)status;
        }
        public override int StopGrab()
        {
            try
            {
                if (m_Grabber != IntPtr.Zero)
                    status = MvApi.CameraGrabber_StopLive(m_Grabber);
            }
            catch
            {
                return -1;
            }
            return (int)status;
        }

        /// <summary>
        /// 0表示连续模式，1是软触发，2是硬触发。
        /// </summary>
        /// <param name="OnOff"></param>
        /// <returns></returns>
        public override int SetTrigerMode(int OnOff)
        {
            try
            {
                if (m_Grabber != IntPtr.Zero)
                    status = MvApi.CameraSetTriggerMode(m_hCamera, OnOff);
            }
            catch
            {
                return -1;
            }
            return (int)status;
        }

        public override int SoftTrigger()
        {
            try
            {
                if (m_Grabber != IntPtr.Zero)
                    status = MvApi.CameraSoftTrigger(m_hCamera);
            }
            catch
            {
                return -1;
            }
            return (int)status;

        }

        /// <summary>
        /// 设置外触发信号的去抖时间。
        /// </summary>
        /// <returns></returns>
        public int SetTrigJitterTime(int time)
        {
            try
            {
                if (m_Grabber != IntPtr.Zero)
                    status = MvApi.CameraSetExtTrigJitterTime(m_hCamera, (uint)time);
            }
            catch
            {
                return -1;
            }
            return (int)status;
        }

        public int SetGPIOOutput(int channel ,uint uistate)
        {
            try
            {
                if (m_hCamera != 0)
                    status = MvApi.CameraSetIOState(m_hCamera, channel, uistate);
            }
            catch
            {
                return -1;
            }
            return (int)status;
        }

        public int GetGPIOInput(int channel, uint uistate)
        {
            uint bchek = 0;
            try
            {
                if (m_hCamera != 0)
                    status = MvApi.CameraGetIOState(m_hCamera, channel, ref bchek);
                if(status == CameraSdkStatus.CAMERA_STATUS_SUCCESS)
                {
                    uistate = bchek;
                }
            }
            catch
            {
                uistate = 0;
                return -1;
            }
            return (int)status;
        }

        /// <summary>
        ///   设置 输出模式
        /// </summary>
        /// <param name="mode"> 0:闪光灯 自动模式 1：闪光灯 手动模式 2：GPIO输出模式 </param>
        /// <returns></returns>
        public int SetOutPutMode(int mode)
        {
            uint bchek = 0;
            try
            {
                if (m_hCamera != 0)
                {
                    if (mode == 0 )
                    {
                        status = MvApi.CameraSetStrobeMode(m_hCamera, (int)emStrobeControl.STROBE_SYNC_WITH_TRIG_AUTO);
                        status = MvApi.CameraSetOutPutIOMode(m_hCamera, 0, (int)emCameraGPIOMode.IOMODE_STROBE_OUTPUT);
                    }
                    else if(mode ==1)
                    {
                        status = MvApi.CameraSetStrobeMode(m_hCamera, (int)emStrobeControl.STROBE_SYNC_WITH_TRIG_MANUAL);
                        status = MvApi.CameraSetOutPutIOMode(m_hCamera, 0, (int)emCameraGPIOMode.IOMODE_STROBE_OUTPUT);
                    }
                    else if (mode == 2)
                    {
                        status = MvApi.CameraSetOutPutIOMode(m_hCamera, 0, (int)emCameraGPIOMode.IOMODE_GP_OUTPUT);
                    }
                }
            }
            catch
            {
                return -1;
            }
            return (int)status;
        }

    }
}
