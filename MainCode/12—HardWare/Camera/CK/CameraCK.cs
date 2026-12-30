using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.Threading;
using System.IO;
using HalconDotNet;

using CameraHandle = System.IntPtr;
using CKSDK;
using CKAPI = CKSDK.CKSDKAPI;
using VisionTool;


namespace AttachMachine.HardWare
{
    public class CameraCK
    {
        #region variable
        protected CameraHandle m_hCamera = IntPtr.Zero;             // 句柄
        protected CAMERA_SNAP_PROC m_ImageCallback;

        CameraSdkStatus status = 0;
        protected tSdkCameraCapbility Cap;    //根据相机描述信息，设定控件的参数调节范围.
        tDevEnumInfo devAllInfo;
        #endregion


        public bool m_bGrabbing = false;           //正在采集图像标志
        public bool m_bGetImgFinish = false;       //图像采集完成标志

        //相机ID（注明：人为设置）
        public int m_nCamID = -1;
        //标志位：图像连接
        public bool m_IsOpen = false;
        public string m_sKeyIni = "";//在Ini文件中的关键字段
        public string m_sSerNum = "";//

        public int m_nRowDir = 1; //（图像行方向，图像Y方向，，正负取决于图像与机械的正方向是否一致）
        public int m_nColDir = 1;  //（图像列方向，图像X方向，，正负取决于图像与机械的正方向是否一致）

        public int m_CameraIndex = 0;

        public double ImgWidth;    //图像宽度
        public double ImgHeight;   //图像高度

        public CamPara m_CamPara = new CamPara();   //相机参数
        //图像变量
        public HImage m_SrcCamImg = new HImage();
        public HImage m_CamImg = new HImage();
        public HImage[] m_Img = new HImage[4];

        public  CameraCK()
        {
            m_Img[0] = new HImage();
            m_Img[1] = new HImage();
            m_Img[2] = new HImage();
            m_Img[3] = new HImage();
        }

        /// <summary>
        /// 打开相机
        /// </summary>
        /// <param name="SerialNumber">相机序列号</param>
        /// <returns></returns>
        public bool OpenCamera(string SerialNumber)
        {
            int nRet = -1;
            List<string> DevSNList = new List<string>();

            int devNum = 0;
            status = CKAPI.CameraEnumerateDevice(out devNum);
            if (status != CameraSdkStatus.CAMERA_STATUS_SUCCESS || devNum == 0)
            {
                return false;
            }
         
            for (int i = 0; i < devNum; i++)
            {
                // 获取设备信息
                status = CKAPI.CameraGetEnumIndexInfo(i, out devAllInfo);
                if (status != CameraSdkStatus.CAMERA_STATUS_SUCCESS)
                    continue;

                // 将产品唯一序列号Sn 增加 设备列表 中。
                DevSNList.Add(CKAPI.ByteArrayToString(devAllInfo.DevAttribute.acSn));
            }

            bool bConnectFlag = false;
            for (int i = 0; i < DevSNList.Count; i++)
            {
                //已经找到相应的相机信息，根据chSerialNumber对相机进行连接
                if (SerialNumber.Equals(DevSNList[i]))
                {
                    // 初始化设备，返回设备句柄
                    status = CKAPI.CameraInitEx3(out m_hCamera, SerialNumber);
                    if (status != CameraSdkStatus.CAMERA_STATUS_SUCCESS)
                    {
                        m_hCamera = IntPtr.Zero;
                        return false;
                    }
                   
                    //获得相机的特性描述结构体
                    status = CKAPI.CameraGetCapability(m_hCamera, out Cap);
                    if (Cap.tDeviceCapbility.sIspCapacity.bMonoSensor != 0)  //判断是否为 黑白相机
                    {
                        //设置ISP输出模式
                        CKAPI.CameraSetIspOutFormat(m_hCamera, emCameraMediaType.CAMERA_MEDIA_TYPE_MONO8);
                    }
                    status = CKAPI.CameraSetAeState(m_hCamera, 0);//设置为手动曝光模式

                    // ch:设置触发模式为 “硬触发模式”
                    status = CKAPI.CameraSetTriggerMode(m_hCamera, 2);

                    //注册回调函数 
                    //m_ImageCallback = new CAMERA_SNAP_PROC(ImageCallBackFun);
                    //m_MyCamera.MV_CC_RegisterImageCallBack_NET(m_ImageCallback, IntPtr.Zero);
                    //连接标志
                    bConnectFlag = true;
                    break;
                }
            }
            if(bConnectFlag == true)
            {
                m_IsOpen = true;
                return true;
            }
            else
            {
                m_IsOpen = true;
                return false;
            }     
        }
        /// <summary>
        /// 关闭相机
        /// </summary>
        /// <returns></returns>
        public bool CloseCamera()
        {
            CameraSdkStatus nRet ;
            // 关闭相机句柄
            if (m_hCamera != IntPtr.Zero)
            {
                nRet = CKAPI.CameraUnInit(m_hCamera);
                m_hCamera = IntPtr.Zero;
            }
            return true;
        }

        public static CKSDK.CAMERA_SNAP_PROC OldImgCallBack =new CKSDK.CAMERA_SNAP_PROC(OldImgCallBackFunc);
        //注册 回调函数
        public bool RegisterImgCallBack(CKSDK.CAMERA_SNAP_PROC ImageCallBack)
        {
            try
            {
                //外部 注册回调函数
                CameraSdkStatus nRst = CKAPI.CameraSetCallbackFunction(m_hCamera, ImageCallBack, IntPtr.Zero ,out OldImgCallBack);
            }
            catch
            {
                //内部 注册回调函数
                //CameraSdkStatus nRst = CKAPI.CameraSetCallbackFunction(m_hCamera, m_ImageCallback, IntPtr.Zero, out OldImgCallBack);
                return false;
            }
            return true;
        }

        public static void OldImgCallBackFunc(CameraHandle handle, IntPtr pFrameBuffer, ref CKSDK.stImageInfo pFrameInfo, IntPtr pUser)
        {

        }

        /// <summary>
        /// 开始采集
        /// </summary>
        /// <returns></returns>
        public bool StartGrab()
        {
            // ch:开始采集 | en:Start Grabbing
            status = CKAPI.CameraPlay(m_hCamera);
            if (status != CameraSdkStatus.CAMERA_STATUS_SUCCESS)
            {
                return false;
            }
            m_bGrabbing = true;
            return true;
        }
        /// <summary>
        /// 停止采集
        /// </summary>
        /// <returns></returns>
        public bool StopGrab()
        {
            // ch:停止抓图 || en:Stop grab image
            status = CKAPI.CameraPause(m_hCamera);
            if (status != CameraSdkStatus.CAMERA_STATUS_SUCCESS)
            {
                return false;
            }
            m_bGrabbing = false;
            return true;
        }

        /// <summary>
        /// 设置相机的触发模式,,0-连续模式；1-软触发模式，2-硬触发模式
        /// </summary>
        /// <param name="OnOff">触发模式</param>
        /// <returns></returns>
        public bool SetTrigerMode(int Mode)
        {
            try
            {
                if (m_hCamera == IntPtr.Zero)
                {
                    return false;
                }
                status = CKAPI.CameraSetTriggerMode(m_hCamera, Mode);
                if (status != CameraSdkStatus.CAMERA_STATUS_SUCCESS)
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
            return true;
        }
        public bool GetTrigerMode(out int Mode)
        {
            try
            {
                if (m_hCamera == IntPtr.Zero)
                {
                    Mode = -1;
                    return false;
                }
                status = CKAPI.CameraGetTriggerMode(m_hCamera, out Mode);
                if (status != CameraSdkStatus.CAMERA_STATUS_SUCCESS)
                {
                    return false;
                }
            }
            catch
            {
                Mode = -1;
                return false;
            }
            return true;
        }


        /// <summary>
        /// 软触发（在触发源为CamBase.TriggerSourceEnum.Software时）
        /// </summary>
        /// <returns></returns>
        public bool SoftTrigger()
        {
            try
            {
                if (m_hCamera == IntPtr.Zero)
                {
                    return false;
                }
                status = CKAPI.CameraSoftTrigger(m_hCamera);
                if (status != CameraSdkStatus.CAMERA_STATUS_SUCCESS)
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
            return true;
        }

        /// <summary>X方向镜像（列方向）
        /// X方向镜像（列方向）
        /// </summary>
        /// <param name="YesNo"></param>
        /// <returns></returns>
        public bool SetReverseX(bool YesNo)
        {
            try
            {
                uint bDisable = 0;
                uint bEnable = 1;
                status = CKAPI.CameraSetMirror(m_hCamera, 0, YesNo ? bEnable : bDisable);    //参数2 ,0: 水平镜像，1: 垂直镜像
                if (status != CameraSdkStatus.CAMERA_STATUS_SUCCESS)
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
            return true;
        }

        /// <summary> Y方向镜像（行方向）
        /// Y方向镜像（行方向）
        /// </summary>
        /// <param name="YesNo"></param>
        /// <returns></returns>
        public bool SetReverseY(bool YesNo)
        {
            try
            {
                uint bDisable = 0;
                uint bEnable = 1;
                status = CKAPI.CameraSetMirror(m_hCamera, 1, YesNo ? bEnable : bDisable);   //参数2 ,0: 水平镜像，1: 垂直镜像
                if (status != CameraSdkStatus.CAMERA_STATUS_SUCCESS)
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// Rot 表示 旋转角度deg
        /// </summary>
        /// <param name="Rot"></param>
        /// <returns></returns>
        public bool SetRotate(int Rot)
        {
            //无此功能
            return true;
        }


        /// <summary>   相机采集图像的回调函数
        /// 相机回调函数
        /// </summary>
        /// <param name="handle"></param>
        /// <param name="pFrameBuffer">图像缓冲区</param>
        /// <param name="pFrameInfo">图像信息</param>
        /// <param name="pUser"></param>
        public void ImageCallBackFun(CameraHandle handle, IntPtr pFrameBuffer, ref CKSDK.stImageInfo pFrameInfo, IntPtr pUser)
        {
            try
            {
                //int nIndex = (int)pUser;
                //uint width = pFrameInfo.iWidth;
                //uint height = pFrameInfo.iHeight;
                //byte[] SrcData = new byte[width * height];
                //Marshal.Copy(pFrameBuffer, SrcData, 0, (int)(width * height);
                m_CamImg.GenImage1("byte", (int)pFrameInfo.iWidth, (int)pFrameInfo.iHeight, pFrameBuffer);
                m_bGetImgFinish = true;
            }
            catch
            {
                m_CamImg.GenEmptyObj();
                m_bGetImgFinish = true;
            }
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
        public void GetImage(out HImage hImg)
        {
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
        public  bool WaitImage(out HImage hImg)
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
        public  bool SetGain(double Gain)
        {
            try
            {
                if (m_hCamera != IntPtr.Zero)
                {
                    status = CKAPI.CameraSetAnalogGain(m_hCamera, (uint)Gain);
                    if (status != CameraSdkStatus.CAMERA_STATUS_SUCCESS)
                    {
                        return false;
                    }
                    return true;
                }
            }
            catch (Exception err)
            {

            }
            return false;
        }
        public bool GetGain(out double Gain)
        {
            try
            {
                uint l_Gain;
                status = CKAPI.CameraGetAnalogGain(m_hCamera, out l_Gain);
                if (status != CameraSdkStatus.CAMERA_STATUS_SUCCESS)
                {
                    Gain = 0;
                    return false;
                }
                Gain = (double)l_Gain;
            }
            catch (Exception err)
            {
                Gain = 0;
                return false;
            }
            return true;
        }
        public  bool GetGainRange(out double GainMin, out double GainMax) 
        {
            try
            {
                GainMin = Cap.tSensorCapbility.sExposeDesc.uiAnalogGainMin;
                GainMax = Cap.tSensorCapbility.sExposeDesc.uiAnalogGainMax;
            }
            catch
            {
                GainMin = 0;
                GainMax = 0;
                return false;
            }
            return true;
        }


        //曝光时间 >=0.0(float变量),单位：us
        public  bool SetExpourseTime(double ExpourseTime)
        {
            try
            {
                status = CKAPI.CameraSetExposureTime(m_hCamera, ExpourseTime);
                if(status!=CKSDK.CameraSdkStatus.CAMERA_STATUS_SUCCESS)
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
            return true;
        }
        public  bool GetExpourseTime(out double ExpourseTime)
        {
            try
            {
                double Ex = 0;
                status = CKAPI.CameraGetExposureTime(m_hCamera, out Ex);
                if (status != CKSDK.CameraSdkStatus.CAMERA_STATUS_SUCCESS)
                {
                    ExpourseTime = 0;
                    return false;
                }
                ExpourseTime = Ex;
            }
            catch
            {
                ExpourseTime = 0;
                return false;
            }
            return true;
        }
        public  bool GetExpourseTimeRange(out double ExpourseTimeMin, out double ExpourseTimeMax)
        {
            try
            {
                //double ExMin = 0, ExMax = 0, ExStep = 0;
                //status = CKAPI.CameraGetAeExposureRange(m_hCamera, out ExMin, out ExMax);   //这是自动曝光的的范围
                //if (status != CKSDK.CameraSdkStatus.CAMERA_STATUS_SUCCESS)
                //{
                //    ExpourseTimeMin = 0;
                //    ExpourseTimeMax = 0;
                //    return false;
                //}
                //ExpourseTimeMin = (float)ExMin;
                //ExpourseTimeMax = (float)ExMax;
                double pExposureLineTime;
                CKAPI.CameraGetExposureLineTime(m_hCamera, out pExposureLineTime);

                ExpourseTimeMin = Cap.tSensorCapbility.sExposeDesc.uiExposeTimeMin;
                ExpourseTimeMax = Cap.tSensorCapbility.sExposeDesc.uiExposeTimeMax;
            }
            catch
            {
                ExpourseTimeMin = 0;
                ExpourseTimeMax = 0;
                return false;
            }
            return true;
        }
    }
}
