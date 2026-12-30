using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Threading;
using System.IO;
using HalconDotNet;
using MvCamCtrl.NET;
using System.Collections.Generic;
using System.Collections.Concurrent;
using VisionTool;
using ChoiceTech.Halcon.Control;

namespace AttachMachine.HardWare
{

    public class GrapImageData
    {

        public IntPtr pData = new IntPtr();

        public int nFrameNum { get; set; } = 0;

    }

    public class CameraHK : CamBase
    {
        //public struct CAMERA//定义相机结构体
        //{
        //    public MyCamera Cam_Info;
        //    public UInt32 m_nBufSizeForSaveImage;
        //    public byte[] m_pBufForSaveImage;         // 用于保存图像的缓存
        //}

        /// <summary>
        /// 采集模式
        /// </summary>
        public enum AcquisitionMode
        {
            Continuous = 2
        }


        // 触发模式选择：0-连续模式；1-触发模式
        public enum TriggerModeEnum
        {
            Continuous = 0,
            Single = 1,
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

        //public MyCamera.cbOutputdelegate m_ImageCallback;       //委托实例 
        public MyCamera.MV_CC_DEVICE_INFO_LIST m_pDeviceList;
        public MyCamera m_MyCamera = new MyCamera();
        public int m_nDevNum = 0;                      // ch:在线设备数量 | en:Online Device Number
        public uint g_nPayloadSize = 0;            //包大小
        public bool m_bGrabbing = false;           //正在采集图像标志  
        public bool m_bGetImgFinish = false;       //取图完成标志（自动过程中使用）
        //===== 2026-12-24 修改：新增手动连续采集预览标志与预览帧序号（旧代码未改动）=====
        public bool PreviewMode = false;            //true=手动连续采集预览中：回调只更新 m_BeforeImg，不走自动流程算法分支、不置 m_bGetImgFinish
        public long PreviewSeq = 0;                 //预览帧序号：回调每帧+1，UI 定时器用它判断是否有新帧

        //相机ID（注明：人为设置）
        public int m_nCamID = -1;
        //标志位：图像连接
        public bool m_IsOpen = false;
        public string m_sKeyIni = "";//在Ini文件中的关键字段
        public string m_sSerNum = "";//
         
        public string m_camRemarks = "";//相机备注 
        public double dScale = 0.001;	        //像素当量
        public double CamAngle = 0;
        public double dRMS = 0;

        public int m_nRowDir = -1; //（图像行方向，图像Y方向，，正负取决于图像与机械的正方向是否一致）
        public int m_nColDir = 1;  //（图像列方向，图像X方向，，正负取决于图像与机械的正方向是否一致）

        public bool m_XMirrow = false;
        public bool m_YMirrow = false;


        public int DurationValue = 10000;
        public int DelayValue = 0;
        public int PreDelayValue = 20;
        public int FramRate = 20;

        public MyCamera.cbOutputExdelegate CamCalback = null;



        public double ImgWidth;    //图像宽度
        public double ImgHeight;   //图像高度

        public CamPara m_CamPara = new CamPara();  //相机参数
        //图像变量
        public HImage m_SrcImg = new HImage();      //原始图像
        public HImage m_BeforeImg = new HImage();   //软件处理之前的图像，软件处理之后的图像
        public HImage m_CamImg = new HImage();      //手动拍照过程中，经过处理（旋转，镜像）以后的图像

        public HImage[] m_AutoImg = new HImage[30]; //自动过程中的原始图像（飞拍工位，有多张图像）

        public ConcurrentQueue<GrapImageData> g_queImage = new ConcurrentQueue<GrapImageData>();   //原始图像序列

        public double 采图开始时间 = 0;
        public double 采图结束时间 = 0;
        public double 采图耗时 = 0;

        public  string CamDBName = "";                                //数据库相机名字
    
        public bool  needRotate=false;    //图像宽度
        public double Angle=0;   //图像高度
        public CameraHK()
        {
            for (int i = 0; i < 10; i++)
            {
                m_AutoImg[i] = new HImage();
            }
        }
        public CameraHK(string _CamDBName, bool IsRotate = false,double _Angle=90)
        {
            for (int i = 0; i < 10; i++)
            {
                m_AutoImg[i] = new HImage();
            }
            needRotate = IsRotate;
            Angle = _Angle;
            CamDBName = _CamDBName;
        }

        /// <summary>
        /// 打开相机
        /// </summary>
        /// <param name="SerialNumber">相机序列号</param>
        /// <returns></returns>
        public override bool OpenCamera(string SerialNumber)
        {
            int nRet = -1;
            //初始化相机列表
            m_pDeviceList = new MyCamera.MV_CC_DEVICE_INFO_LIST();
            //枚举子网内所有设备
            nRet = MyCamera.MV_CC_EnumDevices_NET(MyCamera.MV_GIGE_DEVICE | MyCamera.MV_USB_DEVICE, ref m_pDeviceList);
            //根据相机SerialNumber进行识别
            if (m_pDeviceList.nDeviceNum == 0)
            {
                return false;
            }
            m_nDevNum = (int)m_pDeviceList.nDeviceNum;

            for (int i = 0; i < m_pDeviceList.nDeviceNum; i++)
            {
                //获取gigeInfo
                MyCamera.MV_CC_DEVICE_INFO device = (MyCamera.MV_CC_DEVICE_INFO)Marshal.PtrToStructure(m_pDeviceList.pDeviceInfo[i], typeof(MyCamera.MV_CC_DEVICE_INFO));
                //网口相机
                if (device.nTLayerType == MyCamera.MV_GIGE_DEVICE)
                {
                    IntPtr buffer = Marshal.UnsafeAddrOfPinnedArrayElement(device.SpecialInfo.stGigEInfo, 0);
                    MyCamera.MV_GIGE_DEVICE_INFO gigeInfo = (MyCamera.MV_GIGE_DEVICE_INFO)Marshal.PtrToStructure(buffer, typeof(MyCamera.MV_GIGE_DEVICE_INFO));
                    //已经找到相应的相机信息，根据chSerialNumber对相机进行连接
                    if (SerialNumber.Equals(gigeInfo.chSerialNumber))
                    {
                        //创建Device
                        nRet = m_MyCamera.MV_CC_CreateDevice_NET(ref device);
                        if (MyCamera.MV_OK != nRet)
                        {
                            return false;
                        }
                        //打开Device
                        nRet = m_MyCamera.MV_CC_OpenDevice_NET();
                        if (MyCamera.MV_OK != nRet)
                        {
                            return false;
                        }
                        MyCamera.MVCC_INTVALUE stParam = new MyCamera.MVCC_INTVALUE();
                        // ch:获取包大小 || en: Get Payload Size
                        nRet = m_MyCamera.MV_CC_GetIntValue_NET("PayloadSize", ref stParam);
                        if (MyCamera.MV_OK != nRet)
                        {
                            return false;
                        }
                        g_nPayloadSize = stParam.nCurValue;

                        // ch:获取高 || en: Get Height
                        nRet = m_MyCamera.MV_CC_GetIntValue_NET("Height", ref stParam);
                        if (MyCamera.MV_OK != nRet)
                        {
                            return false;
                        }
                        // uint nHeight = stParam.nCurValue;
                        //ImgHeight = (int)stParam.nCurValue;

                        // ch:获取宽 || en: Get Width
                        nRet = m_MyCamera.MV_CC_GetIntValue_NET("Width", ref stParam);
                        if (MyCamera.MV_OK != nRet)
                        {
                            return false;
                        }
                        // uint nWidth  = stParam.nCurValue;
                        //ImgWidth = (int)stParam.nCurValue;

                        // ch:设置触发模式为off || en:set trigger mode as off
                        m_MyCamera.MV_CC_SetEnumValue_NET("AcquisitionMode", 2);
                        m_MyCamera.MV_CC_SetEnumValue_NET("TriggerMode", 0);

                        ////注册回调函数 ,从外部注册 图像回调函数
                        //m_ImageCallback = new MyCamera.cbOutputdelegate(ImageCallBackFun);
                        //m_MyCamera.MV_CC_RegisterImageCallBack_NET(m_ImageCallback, IntPtr.Zero);
                        //连接标志
                        m_IsOpen = true;
                        return true;
                    }
                }
                else if (device.nTLayerType == MyCamera.MV_USB_DEVICE)
                {
                    IntPtr buffer = Marshal.UnsafeAddrOfPinnedArrayElement(device.SpecialInfo.stUsb3VInfo, 0);
                    MyCamera.MV_USB3_DEVICE_INFO usbInfo = (MyCamera.MV_USB3_DEVICE_INFO)Marshal.PtrToStructure(buffer, typeof(MyCamera.MV_USB3_DEVICE_INFO));

                }
            }
            //如果没有提前退出，就是返回false
            return false;
        }
        /// <summary>
        /// 关闭相机
        /// </summary>
        /// <returns></returns>
        public override int CloseCamera()
        {
            int nRet = 1;
            nRet = m_MyCamera.MV_CC_CloseDevice_NET();
            if (MyCamera.MV_OK != nRet)
            {
                return 1;
            }

            nRet = m_MyCamera.MV_CC_DestroyDevice_NET();
            if (MyCamera.MV_OK != nRet)
            {
                return 1;
            }
            return MyCamera.MV_OK;

        }

        //注册 回调函数(第一种方式)
        public bool RegisterImgCallBack(MyCamera.cbOutputdelegate ImageCallBack)
        {
            try
            {
                //注册回调函数
                int nRst = m_MyCamera.MV_CC_RegisterImageCallBack_NET(ImageCallBack , IntPtr.Zero);
            }
            catch
            {
                return false;
            }
            return true;
        }

        //注册 回调函数(第二种方式)
        public bool RegisterImgCallBackEx(MyCamera.cbOutputExdelegate ImageCallBack)
        {
            try
            {
                //注册回调函数
                int nRst = m_MyCamera.MV_CC_RegisterImageCallBackEx_NET(ImageCallBack, IntPtr.Zero);
            }
            catch
            {
                return false;
            }
            return true;
        }

        //注册 异常回调函数
        public bool RegisterExceptionCallBack(MyCamera.cbExceptiondelegate ExceptionCallBack)
        {
            try
            {
                //注册回调函数
                int nRst = m_MyCamera.MV_CC_RegisterExceptionCallBack_NET(ExceptionCallBack, IntPtr.Zero);
            }
            catch
            {
                return false;
            }
            return true;
        }


        /// <summary>
        /// 开始采集
        /// </summary>
        /// <returns></returns>
        public override int StartGrab()
        {
            int nRet;
            // ch:开始采集 | en:Start Grabbing
            //m_nFrames[i] = 0;
            nRet = m_MyCamera.MV_CC_StartGrabbing_NET();
            //if (MyCamera.MV_OK != nRet)
            ////{
            ////    string temp = "No. " + (i + 1).ToString() + " Device Save Failed!";
            //    //ShowErrorMsg(temp, nRet);
            //}
            // nRet = m_pMyCamera[i].Cam_Info.MV_CC_Display_NET(m_hDisplayHandle[i]);
            //if (MyCamera.MV_OK != nRet)
            //{
            //    //ShowErrorMsg("No 1 Device Display Failed!", nRet);
            //}

            //m_bTimerFlag = true;     //ch:开始计时  | en:Start Timing
            m_bGrabbing = true;
            return 0;
        }
        /// <summary>
        /// 停止采集
        /// </summary>
        /// <returns></returns>
        public override int StopGrab()
        {
            int nRet = -1;
            // ch:停止抓图 || en:Stop grab image
            nRet = m_MyCamera.MV_CC_StopGrabbing_NET();
            if (nRet != MyCamera.MV_OK)
            {

            }
            m_bGrabbing = false;
            return 0;
        }

        public bool SetFrameRate(int nFrameRate)
        {
            int nRet = -1;
            try
            {
                nRet = m_MyCamera.MV_CC_SetFrameRate_NET((float)nFrameRate);
            }
            catch
            {
                return false;
            }
            return nRet == MyCamera.MV_OK;
        }


        /// <summary>
        /// 设置相机的触发模式,,0-连续模式；1-软触发模式，2-硬触发模式
        /// </summary>
        /// <param name="OnOff">触发模式</param>
        /// <returns></returns>
        public override int SetTrigerMode(int OnOff)
        {
            int nRet = -1;
            try
            {
                if (m_nCamID > 0 )
                {
                    if(OnOff == 0)
                    {
                        nRet = m_MyCamera.MV_CC_SetEnumValue_NET("TriggerMode",(uint)TriggerModeEnum.Continuous);
                    }
                    else if (OnOff == 1)
                    {
                        nRet = m_MyCamera.MV_CC_SetEnumValue_NET("TriggerMode", (uint)TriggerModeEnum.Single);
                        nRet = m_MyCamera.MV_CC_SetEnumValue_NET("TriggerSource", (uint)TriggerSourceEnum.Software);
                    }
                    else if (OnOff == 2)
                    { 
                        nRet = m_MyCamera.MV_CC_SetEnumValue_NET("TriggerMode", (uint)TriggerModeEnum.Single);
                        nRet = m_MyCamera.MV_CC_SetEnumValue_NET("TriggerSource", (uint)TriggerSourceEnum.Line0);
                        nRet = m_MyCamera.MV_CC_SetEnumValue_NET("TriggerActivation", 1);    //0：Rising Edge  1：Falling Edge 2：LevelHigh 3：LevelLow   //下降沿触发
                        nRet = m_MyCamera.MV_CC_SetFloatValue_NET("TriggerDelay", 0);        //根据实际情况设置，默认0 us       //触发延迟为0
                        nRet = m_MyCamera.MV_CC_SetBoolValue_NET("TriggerCacheEnable", false);   //开启后会默认缓存1个信号        //不缓存
                        //滤波设置（需要先选择输入线路，再设置滤波时间）
                        nRet = m_MyCamera.MV_CC_SetEnumValue_NET("LineSelector", 0); //0:Line0  2:Line2
                        nRet = m_MyCamera.MV_CC_SetIntValue_NET("LineDebouncerTime", 50);//硬件滤波时间，可加大此参数防抖us

                    }
                    else
                    {
                        nRet = m_MyCamera.MV_CC_SetEnumValue_NET("TriggerMode", 0);
                    }
                }
                else
                {
                    nRet = -1;
                }
            }
            catch (Exception err)
            {
                nRet = -1;
            }
            return nRet;
        }

        public int GetTrigerMode()
        {
            int nRet = -1;
            try
            {
                if (m_nCamID > 0)
                {
                    MyCamera.MVCC_ENUMVALUE mVCC_ENUMVALUE = new MyCamera.MVCC_ENUMVALUE();
                    nRet = m_MyCamera.MV_CC_GetTriggerMode_NET(ref mVCC_ENUMVALUE);
                    return (int)mVCC_ENUMVALUE.nCurValue;
                }
                else
                {
                    return 0;
                }
            }
            catch
            {
                return 0;
            }
        }
        /// <summary>
        /// 软触发（在触发源为CamBase.TriggerSourceEnum.Software时）
        /// </summary>
        /// <returns></returns>
        public override int SoftTrigger()
        {
            int nRet;
            // ch: 触发命令 || en: Trigger command
            nRet = m_MyCamera.MV_CC_SetCommandValue_NET("TriggerSoftware");
            return nRet;
        }

        /// <summary>X方向镜像（列方向）
        /// X方向镜像（列方向）
        /// </summary>
        /// <param name="YesNo"></param>
        /// <returns></returns>
        public override int SetReverseX(bool YesNo)
        {
            int ret = -1;
            try
            {
                if (m_nCamID > 0 )
                {
                    m_MyCamera.MV_CC_SetBoolValue_NET("ReverseX", YesNo);
                    ret = 0;
                }

            }
            catch (Exception err)
            {

            }
            return ret;
        }

        /// <summary> Y方向镜像（行方向）
        /// Y方向镜像（行方向）
        /// </summary>
        /// <param name="YesNo"></param>
        /// <returns></returns>
        public override int SetReverseY(bool YesNo)
        {
            int ret = -1;
            try
            {
                if (m_nCamID > 0)
                {
                    m_MyCamera.MV_CC_SetBoolValue_NET("ReverseY", YesNo);
                    ret = 0;
                }
            }
            catch (Exception err)
            {

            }
            return ret;
        }


        /// <summary>   相机采集图像的回调函数
        /// 相机回调函数
        /// </summary>
        /// <param name="pData"></param>
        /// <param name="pFrameInfo"></param>
        /// <param name="pUser"></param>
        public void ImageCallBackFun(IntPtr pData, ref MyCamera.MV_FRAME_OUT_INFO pFrameInfo, IntPtr pUser)
        {
            //int nIndex = (int)pUser;
            //int width = pFrameInfo.nWidth;
            //int height = pFrameInfo.nHeight;
            //byte[] SrcData = new byte[width * height];
            //Marshal.Copy(pData, SrcData, 0, (int)pFrameInfo.nFrameLen);

            m_SrcImg.GenImage1("byte", pFrameInfo.nWidth, pFrameInfo.nHeight, pData);
            m_bGetImgFinish = true;
        }

        /// <summary>  获取最近一帧的图像
        /// 获取最近一帧的图像
        /// </summary>
        public void GetLastFrameImage()
        {
            int nCount = 0;
            IntPtr pBufForDriver = Marshal.AllocHGlobal((int)g_nPayloadSize);
            IntPtr pBufForSaveImage = IntPtr.Zero;

            ////////
            MyCamera.MV_FRAME_OUT_INFO_EX FrameInfo = new MyCamera.MV_FRAME_OUT_INFO_EX();
            m_MyCamera.MV_CC_GetOneFrameTimeout_NET(pBufForDriver, g_nPayloadSize, ref FrameInfo, 1000);

            if (pBufForSaveImage == IntPtr.Zero)
            {
                pBufForSaveImage = Marshal.AllocHGlobal((int)(FrameInfo.nHeight * FrameInfo.nWidth * 3 + 2048));
            }
            MyCamera.MV_SAVE_IMAGE_PARAM_EX stSaveParam = new MyCamera.MV_SAVE_IMAGE_PARAM_EX();

            byte[] data = new byte[stSaveParam.nImageLen];
            Marshal.Copy(pBufForSaveImage, data, 0, (int)stSaveParam.nImageLen);


        }

        /// <summary>   清除"取图完成标志"
        /// 清除取图完成标志
        /// </summary>
        public void ClearFinishFlag()
        {
            m_bGetImgFinish = false;
        }

        /// <summary>  获取当前图像
        /// 获取当前图像
        /// </summary>
        /// <param name="hImg"></param>
        public override void GetImage(out HImage hImg)
        {
            // HOperatorSet.GenImage1("byte", campara.ImgWidth, campara.ImgHeight, pData); 
            try
            {
                hImg = m_CamImg.CopyImage();
            }
            catch (Exception err)
            {
                hImg = null;
            }
        }

        /// <summary>设备在自动运行过程中时使用，作为拍照完成标志
        ///设备在自动运行过程中时使用，作为拍照完成标志
        /// </summary>
        /// <param name="hImg"></param>
        /// <returns></returns>
        public override bool WaitImage(out HImage hImg)
        {
            bool nRet = false;
            if (m_bGetImgFinish)
            {
                m_bGetImgFinish = false;
                try
                {
                    hImg = m_CamImg.CopyImage();
                    nRet = true;
                }
                catch (Exception err)
                {
                    hImg = null;
                }
            }
            else
            {
                hImg = null;
            }
            return nRet;
        }


        //增益 >=0.0 (float变量), 单位：dB（分贝）
        public override int SetGain(double Gain)
        {
            int nRet = -1;
            try
            {
                if (m_nCamID > -1 )
                {
                    m_MyCamera.MV_CC_SetFloatValue_NET("GainAuto", 0);
                    nRet = m_MyCamera.MV_CC_SetFloatValue_NET("Gain", (float)Gain);
                }
            }
            catch (Exception err)
            {

            }
            return nRet;
        }
        public override int GetGain(out double Gain)
        {
            int nRet = -1;
            try
            {
                MyCamera.MVCC_FLOATVALUE stParam = new MyCamera.MVCC_FLOATVALUE();
                nRet = m_MyCamera.MV_CC_GetFloatValue_NET("Gain", ref stParam);
                Gain = (double)stParam.fCurValue;
            }
            catch (Exception err)
            {
                Gain = 0;
            }
            return nRet;
        }
        public override int GetGainRange(out double GainMin, out double GainMax)
        {
            int nRet = -1;
            try
            {
                MyCamera.MVCC_FLOATVALUE stParam = new MyCamera.MVCC_FLOATVALUE();
                nRet = m_MyCamera.MV_CC_GetFloatValue_NET("Gain", ref stParam);
                GainMin = (double)stParam.fMin;
                GainMax = (double)stParam.fMax;

            }
            catch (Exception err)
            {
                GainMin = 0;
                GainMax = 0;
            }
            return nRet;
        }

        //曝光时间 >=0.0(float变量),单位：us
        public override int SetExpourseTime(double ExpourseTime)
        {
            int nRet = -1;
            try
            {
                if (m_nCamID > -1 )
                {
                    m_MyCamera.MV_CC_SetFloatValue_NET("ExposureAuto", 0);
                    nRet = m_MyCamera.MV_CC_SetFloatValue_NET("ExposureTime", (float)ExpourseTime);
                }
            }
            catch (Exception err)
            {

            }
            return nRet;
        }
        public override int GetExpourseTime(out double ExpourseTime)
        {
            int nRet = -1;
            try
            {
                MyCamera.MVCC_FLOATVALUE stParam = new MyCamera.MVCC_FLOATVALUE();
                nRet = m_MyCamera.MV_CC_GetFloatValue_NET("ExposureTime", ref stParam);
                ExpourseTime = (double)stParam.fCurValue;
            }
            catch (Exception err)
            {
                ExpourseTime = 0;
            }
            return nRet;
        }
        public override int GetExpourseTimeRange(out double ExpourseTimeMin, out double ExpourseTimeMax)
        {
            int nRet = -1;
            try
            {
                MyCamera.MVCC_FLOATVALUE stParam = new MyCamera.MVCC_FLOATVALUE();
                nRet = m_MyCamera.MV_CC_GetFloatValue_NET("ExposureTime", ref stParam);
                ExpourseTimeMin = (double)stParam.fMin;
                ExpourseTimeMax = (double)stParam.fMax;
            }
            catch (Exception err)
            {
                ExpourseTimeMin = 0;
                ExpourseTimeMax = 0;
            }
            return nRet;
        }

        //数字偏移调节  >=0.0(float变量)
        //数字偏移（数字增益）调节  >=0.0(float变量)
        public bool EnableDigitalShift()
        {
            int nRet = -1;
            try
            {
                nRet = m_MyCamera.MV_CC_SetBoolValue_NET("DigitalShiftEnable", true);
            }
            catch (Exception err)
            {

            }
            return nRet == 0;
        }
        public int SetDigitalShift(double DigitalShift)
        {
            int nRet = -1;
            try
            {
                nRet = m_MyCamera.MV_CC_SetFloatValue_NET("DigitalShift", (float)DigitalShift);
            }
            catch (Exception err)
            {
                DigitalShift = 0;
            }
            return nRet;
        }
        public int GetDigitalShift(out double DigitalShift)
        {
            int nRet = -1;
            try
            {
                MyCamera.MVCC_FLOATVALUE stParam = new MyCamera.MVCC_FLOATVALUE();
                nRet = m_MyCamera.MV_CC_GetFloatValue_NET("DigitalShift", ref stParam);
                DigitalShift = (double)stParam.fCurValue;
            }
            catch (Exception err)
            {
                DigitalShift = 0;
            }
            return nRet;
        }
        public int GetDigitalShiftRange(out double DigitalShiftMin, out double DigitalShiftMax)
        {
            int nRet = -1;
            try
            {
                MyCamera.MVCC_FLOATVALUE stParam = new MyCamera.MVCC_FLOATVALUE();
                nRet = m_MyCamera.MV_CC_GetFloatValue_NET("DigitalShift", ref stParam);
                DigitalShiftMin = (double)stParam.fMin;
                DigitalShiftMax = (double)stParam.fMax;
            }
            catch (Exception err)
            {
                DigitalShiftMin = 0;
                DigitalShiftMax = 0;
            }
            return nRet;
        }

        //亮度 >=0(int变量)
        public override int SetBrightness(int Brightness)
        {
            int nRet = -1;
            try
            {
                nRet = m_MyCamera.MV_CC_SetIntValue_NET("Brightness", (uint)Brightness);
            }
            catch (Exception err)
            {
                Brightness = 0;
            }
            return nRet;
        }
        public override int GetBrightness(out int Brightness)
        {
            int nRet = -1;
            try
            {
                MyCamera.MVCC_INTVALUE stParam = new MyCamera.MVCC_INTVALUE();
                nRet = m_MyCamera.MV_CC_GetIntValue_NET("Brightness", ref stParam);
                Brightness = (int)stParam.nCurValue;
            }
            catch (Exception err)
            {
                Brightness = 0;
            }
            return nRet;
        }
        public override int GetBrightnessRange(out int BrightnessMin, out int BrightnessMax)
        {
            int nRet = -1;
            try
            {
                MyCamera.MVCC_INTVALUE stParam = new MyCamera.MVCC_INTVALUE();
                nRet = m_MyCamera.MV_CC_GetIntValue_NET("Brightness", ref stParam);
                BrightnessMin = (int)stParam.nMin;
                BrightnessMax = (int)stParam.nMax;
            }
            catch (Exception err)
            {
                BrightnessMin = 0;
                BrightnessMax = 0;
            }
            return nRet;

        }

        //Gamma >0.0（int变量）
        public override int SetGamma(int Gamma)
        {
            int nRet = -1;
            try
            {
                nRet = m_MyCamera.MV_CC_SetIntValue_NET("Gamma", (uint)Gamma);
            }
            catch (Exception err)
            {
                Gamma = 0;
            }
            return nRet;

        }
        public override int GetGamma(out int Gamma)
        {
            int nRet = -1;
            try
            {
                MyCamera.MVCC_INTVALUE stParam = new MyCamera.MVCC_INTVALUE();
                nRet = m_MyCamera.MV_CC_GetIntValue_NET("Gamma", ref stParam);
                Gamma = (int)stParam.nCurValue;
            }
            catch (Exception err)
            {
                Gamma = 0;
            }
            return nRet;
        }
        public override int GetGammaRange(out int GammaMin, out int GammaMax)
        {
            int nRet = -1;
            try
            {
                MyCamera.MVCC_INTVALUE stParam = new MyCamera.MVCC_INTVALUE();
                nRet = m_MyCamera.MV_CC_GetIntValue_NET("Gamma", ref stParam);
                GammaMin = (int)stParam.nMin;
                GammaMax = (int)stParam.nMax;
            }
            catch (Exception err)
            {
                GammaMin = 0;
                GammaMax = 0;
            }
            return nRet;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="Line"></param>
        /// <param name="LindeMode"></param>
        /// <param name="DurationValue"></param>
        /// <param name="DelayValue"></param>
        /// <param name="PreDelayValue">提前10us开始光源，因为光源有延迟15ms</param>
        /// <returns></returns>
        public bool SetStrobePara(int Line = 1,int LindeMode = 8 ,uint DurationValue = 1000, uint DelayValue = 0, uint PreDelayValue = 10)
        {
            int nRet = -1;
            try
            {
                //线路选择器（设置输出时，先选择输出线路）
                nRet = m_MyCamera.MV_CC_SetEnumValue_NET("LineSelector", 1);     //0:Line0 1:Line1 2:Line2 (选择线路1)
                //线路模式（必须设置为8，如果设置为1，会报错）
                nRet = m_MyCamera.MV_CC_SetEnumValue_NET("LineMode", 8);         //0:Input 1:Output  8:Strobe 闪光灯（部分相机只有频闪输出，没有闪光灯）
                //线路源
                nRet = m_MyCamera.MV_CC_SetEnumValue_NET("LineSource", 0);       //0: Exposure Start Active  1: Exposure End Active  2: Acquisition Start Active 3: Acquisition Stop Active 4: Frame Burst Start Active
                                                                                 //5: Frame Burst End Active 6: Soft Trigger Active   7:Hard Trigger Active  8: Counter Active  9: Timer Active
                //输出时间
                nRet = m_MyCamera.MV_CC_SetIntValue_NET("StrobeLineDuration", DurationValue);
                //输出延迟
                nRet = m_MyCamera.MV_CC_SetIntValue_NET("StrobeLineDelay", DelayValue);        //延迟，设置为0us
                //输出预延迟（为了保证光源提前点亮，可以将预延迟设置为20us，，但是相机的曝光会推迟，相机拍照会变晚一些）
                nRet = m_MyCamera.MV_CC_SetIntValue_NET("StrobeLinePreDelay", PreDelayValue);  //预延迟，设置为10us，，因为光源控制器的响应时间大概是10us
                //使能
                nRet = m_MyCamera.MV_CC_SetBoolValue_NET("StrobeEnable", true);
            }
            catch (Exception err)
            {
                return false;
            }
            return nRet == (int)MVSDK.CameraSdkStatus.CAMERA_STATUS_SUCCESS; 
        }


    }


    //相机回调函数处理类
    public class CamImageDeal
    {
        public delegate void ImageAutoShowToUiDelegate(int index);
        public CameraHK Cam;

        //===== 2026-11-27 修改：m_SrcImg 在相机回调线程/AutoInspect线程/UI线程三方共享，无锁导致访问违例 0xc000041d，新增图锁 =====
        public readonly object m_imgLock = new object();

        public HWindow_Final[] CheckHW = new HWindow_Final[10];     //显示窗口
        public Thread[] CheckThread = new Thread[10];               //相机处理线程

        /// <summary>
        /// 本相机的算法实例集合(每台相机独立一套)
        /// 参数目录 = {产品参数根目录}\{StrFuncName}\{CheckName},StrFuncName 由工厂方法按相机名生成
        /// </summary>
        public List<VisionAbstract> ToolList;

        /// <summary>
        /// 相机名:构造时确定,与工厂方法使用的名字同源,同时作为参数目录名的一部分
        /// </summary>
        public string CamName;

        //======================= 构造 =======================
        /// <summary>
        /// 旧写法:算法实例列表由外部建好再传进来
        /// </summary>
        public CamImageDeal(CameraHK _Cam, List<VisionAbstract> _ToolList)
        {
            Cam = _Cam;
            CamName = GetCamName(_Cam);
            ToolList = _ToolList ?? new List<VisionAbstract>();
        }

        /// <summary>
        /// 新写法:只给相机 + 工厂方法,算法实例由本类按相机名自行创建
        /// 用法: new CamImageDeal(ATrayUpCam, VisionPara.CreateATrayUpToolList)
        /// </summary>
        public CamImageDeal(CameraHK _Cam, Func<string, List<VisionAbstract>> _Creator)
            : this(_Cam, GetCamName(_Cam), _Creator)
        {
        }

        /// <summary>
        /// 新写法(指定相机名):相机名与参数目录名不一致时使用
        /// </summary>
        public CamImageDeal(CameraHK _Cam, string _CamName, Func<string, List<VisionAbstract>> _Creator)
        {
            Cam = _Cam;
            CamName = string.IsNullOrEmpty(_CamName) ? GetCamName(_Cam) : _CamName;

            try
            {
                ToolList = _Creator == null ? null : _Creator(CamName);
            }
            catch (Exception ex)
            {
                ToolList = null;
                Logger.GetInstance().Error($"{CamName} 算法实例创建异常;{ex.Message}");
            }

            if (ToolList == null)
            {
                ToolList = new List<VisionAbstract>();
                Logger.GetInstance().Error($"{CamName} 算法实例创建失败,工具列表为空");
            }
        }

        /// <summary>
        /// 取相机名:相机数据库名(与工厂方法一致) → 备注 → Ini关键字段 → 未知相机
        /// </summary>
        private static string GetCamName(CameraHK _Cam)
        {
            if (_Cam == null) return "未知相机";
            if (!string.IsNullOrEmpty(_Cam.CamDBName)) return _Cam.CamDBName;
            if (!string.IsNullOrEmpty(_Cam.m_camRemarks)) return _Cam.m_camRemarks;
            if (!string.IsNullOrEmpty(_Cam.m_sKeyIni)) return _Cam.m_sKeyIni;
            return "未知相机";
        }

        /// <summary>
        /// 本相机的算法实例数量
        /// </summary>
        public int ToolCount
        {
            get { return ToolList == null ? 0 : ToolList.Count; }
        }

        /// <summary>
        /// 按下标取算法实例(越界返回 null,不抛异常)
        /// </summary>
        public VisionAbstract GetTool(int index)
        {
            if (ToolList == null || index < 0 || index >= ToolList.Count) return null;
            return ToolList[index];
        }

        /// <summary>
        /// 按检测项目名称取算法实例(找不到返回 null)
        /// </summary>
        public VisionAbstract GetTool(string strCheckName)
        {
            if (ToolList == null) return null;
            for (int i = 0; i < ToolList.Count; i++)
            {
                if (ToolList[i] != null && ToolList[i].CheckName == strCheckName) return ToolList[i];
            }
            return null;
        }

        //======================= 视觉参数读写 =======================
        /// <summary>
        /// 读取本相机所有算法实例的视觉参数
        /// 参数目录由各实例自身的 StrFuncName\CheckName 决定,与具体算法类型无关,
        /// 以后该相机换用其它算法集合(DealPosAlgo/DealGlauAlgo/DealBallAlgo...)本方法无需修改。
        /// 单个实例读失败或抛异常不影响其它实例,失败原因写入日志与界面。
        /// </summary>
        /// <param name="Path">产品参数根目录</param>
        /// <returns>全部成功返回 true,任一失败返回 false</returns>
        public bool ReadAllPara(string Path)
        {
            if (ToolList == null || ToolList.Count == 0)
            {
                Logger.GetInstance().Error($"{CamName} 算法实例为空,视觉参数未读取");
                return false;
            }

            bool bRet = true;
            for (int i = 0; i < ToolList.Count; i++)
            {
                VisionAbstract tool = ToolList[i];
                if (tool == null)
                {
                    Logger.GetInstance().Error($"{CamName} 第{i + 1}个算法实例为空,视觉参数未读取");
                    bRet = false;
                    continue;
                }

                try
                {
                    if (tool.ReadCheckPara(Path)) continue;
                }
                catch (Exception ex)
                {
                    string strExLog = $"{CamName}【{tool.CheckName}】视觉参数读取异常;{ex.Message}";
                    Logger.GetInstance().Error(strExLog);
                    bRet = false;
                    continue;
                }

                //检测名取自算法实例自身,避免界面/外部数组与实际实例错配
                string strLog = $"{CamName}【{tool.CheckName}】视觉参数读取失败;{tool.ReadResult}";
                Logger.GetInstance().Error(strLog);
                bRet = false;
            }
            return bRet;
        }

        /// <summary>
        /// 保存本相机所有算法实例的视觉参数
        /// </summary>
        /// <param name="Path">产品参数根目录</param>
        /// <returns>全部成功返回 true,任一失败返回 false</returns>
        public bool WriteAllPara(string Path)
        {
            if (ToolList == null || ToolList.Count == 0)
            {
                Logger.GetInstance().Error($"{CamName} 算法实例为空,视觉参数未保存");
                return false;
            }

            bool bRet = true;
            for (int i = 0; i < ToolList.Count; i++)
            {
                VisionAbstract tool = ToolList[i];
                if (tool == null)
                {
                    Logger.GetInstance().Error($"{CamName} 第{i + 1}个算法实例为空,视觉参数未保存");
                    bRet = false;
                    continue;
                }

                try
                {
                    if (tool.WriteCheckPara(Path)) continue;
                }
                catch (Exception ex)
                {
                    string strExLog = $"{CamName}【{tool.CheckName}】视觉参数保存异常;{ex.Message}";
                    Logger.GetInstance().Error(strExLog);
                    bRet = false;
                    continue;
                }

                string strLog = $"{CamName}【{tool.CheckName}】视觉参数保存失败";
                Logger.GetInstance().Error(strLog);
                bRet = false;
            }
            return bRet;
        }

        public void CamCalBackFun(IntPtr pData, ref MyCamera.MV_FRAME_OUT_INFO_EX pFrameInfo, IntPtr pUser)
        {
            try
            {
                //===== 2026-11-27 修改：GenImage1 内部本就会覆盖旧对象，外面先 Dispose 是多余的，反而把“句柄已失效”的窗口拉长，与另一线程 CopyImage 撞上就是野指针。改到 m_imgLock 内、不再 Dispose（旧代码保留在下面注释里）=====
                lock (m_imgLock)
                {
                    Cam.m_SrcImg.GenImage1("byte", pFrameInfo.nWidth, pFrameInfo.nHeight, pData);
                }

                bool AutoDeal = false;

                if (!Cam.PreviewMode)
                {
                    for (int i = 0; i < ToolList.Count; i++)
                    {
                        VisionAbstract l_Inspect = ToolList[i];   //Up/Down算法通过虚函数AlgoProcess多态分发,无需强转
                        if (l_Inspect.CamAlgo == true)
                        {
                            l_Inspect.CamAlgo = false;   //清除 标志位
                            CheckThread[i] = new Thread(() => AutoInspect(i));
                            CheckThread[i].Priority = ThreadPriority.Highest;
                            CheckThread[i].IsBackground = true;
                            CheckThread[i].Start();
                            AutoDeal = true;
                            break;
                        }
                    }
                }
                if (!AutoDeal)
                {
                    lock (m_imgLock)
                    {
                        if (Cam.needRotate)
                        {
                            Cam.m_BeforeImg = Cam.m_SrcImg.RotateImage(Cam.Angle, "constant");
                        }
                        else
                        {
                            Cam.m_BeforeImg = Cam.m_SrcImg.CopyImage();

                        }


                    }
                    //采图完成标志位
                    //===== 2026-12-24 修改：预览模式不置 m_bGetImgFinish（它被单帧/自动流程共用），改为递增 PreviewSeq 供 UI 定时器判新帧（旧代码保留在下面注释里）=====
                    //Cam.m_bGetImgFinish = true;
                    if (Cam.PreviewMode)
                    {
                        Interlocked.Increment(ref Cam.PreviewSeq);
                    }
                    else
                    {
                        Cam.m_bGetImgFinish = true;
                    }

                }
                
            }
            catch (Exception exception)
            {
                Logger.GetInstance().Error($"{Cam.m_camRemarks}回调错误：" + exception.Message);
            }
            finally
            {

            }
        }

        public  void AutoInspect(int i)
        {
            VisionAbstract l_Inspect = ToolList[i];   //Up/Down算法通过虚函数AlgoProcess多态分发,无需强转
            lock (m_imgLock)
            {
                if (Cam.needRotate)
                {
                    Cam.m_BeforeImg = Cam.m_SrcImg.RotateImage(Cam.Angle, "constant");
                }
                else
                {
                    Cam.m_BeforeImg = Cam.m_SrcImg.CopyImage();

                }

            }
            Cam.m_bGetImgFinish = true;
            try
            {
                l_Inspect.SetCompareImagexy(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                l_Inspect.AlgoProcess(Cam, 0);
                AutoUiUpdate(i);
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"{Cam.m_camRemarks}[{Cam.m_sKeyIni}]:" + $" 自动流程中图像处理catch:{ex.ToString()}");
            }
        }
    
        public  void AutoUiUpdate(int i)
        {
            //变量别名
            VisionAbstract l_Inspect = ToolList[i];   //AutoWindowDisplay/SaveNG识别图像等基类均为虚函数或公有成员,直接用基类引用
            HWindow_Final hWnd = null;
            hWnd = CheckHW[i];
            try
            {
                //采用委托不占用时间
                if (Form_Main.Instance().InvokeRequired)
                {
                    Form_Main.Instance().BeginInvoke(new ImageAutoShowToUiDelegate(AutoUiUpdate), new object[] { i });
                    return;
                }
                l_Inspect.AutoWindowDisplay(hWnd, Cam, 12,0);

                //===== 2026-12-27 修改：存图条件不再用 Para_System 总开关，改为取当前视觉对象自己的存图条件
                //  l_Inspect 是多态的：DealPosAlgo 读到的是该工具「数据检测」页的 UseSaveOKImage/UseSaveNgImage，
                //  其余旧算法（DealGlauAlgo/DealBallAlgo/DealDispenseCheckAlgo）基类默认仍回退到 Para_System 总开关
                //  （旧代码保留在下面注释里）=====
                if (l_Inspect.UseSaveNgImage && !l_Inspect.AlgoOK)
                {
                    l_Inspect.SaveNG识别图像(Cam.m_BeforeImg, "_原图");
                }
                else if (l_Inspect.UseSaveOKImage &&l_Inspect.AlgoOK)
                {
                    l_Inspect.Save识别图像(Cam.m_BeforeImg, "_原图");
                }
                //===== 2026-12-27 修改：新增保存效果图（存当前显示窗口画面：图像+检测标注+结果文字，独立开关 UseSaveEffectImage；
                //  OK 走图像保存路径、NG 走NG图像保存路径，图片格式取当前对象 ImageSaveFormat）=====
                if (l_Inspect.UseSaveEffectImage)
                {
                    if (!l_Inspect.AlgoOK)
                    {
                        l_Inspect.SaveNGEffectImage(hWnd, "_效果图");
                    }
                    else
                    {
                        l_Inspect.SaveOKEffectImage(hWnd, "_效果图");
                    }
                }
                //if (Para_System.bNgImageSaveFlag && !l_Inspect.AlgoOK)
                //{
                //    l_Inspect.SaveNG识别图像(Cam.m_BeforeImg, "_原图");
                //}
                //else if (Para_System.bOkImageSaveFlag &&l_Inspect.AlgoOK)
                //{
                //    l_Inspect.Save识别图像(Cam.m_BeforeImg, "_原图");
                //}
               




            }
            catch (Exception err)
            {
                string str = err.StackTrace;
            }
        }



    }












}
