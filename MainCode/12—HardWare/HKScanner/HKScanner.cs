using HalconDotNet;
using MvCodeReaderSDKNet;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AttachMachine
{
    public class HKScanner
    {
        [DllImport("MvCodeReaderCtrl.dll", EntryPoint = "MV_CODEREADER_SetAreaInfoConfig")]
        private static extern Int32 MV_CODEREADER_SetAreaInfoConfig(IntPtr handle, uint nAreaAddress, uint nAreaCode);


        private MvCodeReader.MV_CODEREADER_DEVICE_INFO_LIST m_stDeviceList;
        private MvCodeReader m_cMyDevice = new MvCodeReader();

        public MvCodeReader.MV_CODEREADER_IMAGE_OUT_INFO_EX2 stFrameInfo = new MvCodeReader.MV_CODEREADER_IMAGE_OUT_INFO_EX2();

        public int m_nDevNum = 0; //设备个数

        public bool ScannerDone = false;
        public bool ScannerOK = false;


        //相机ID（注明：人为设置）
        public int m_nCamID = -1;
        public bool m_IsOpen = false; //打开成功
        public string m_sKeyIni = ""; //在Ini文件中的关键字段
        public string m_sSerNum = "";
        public string m_camRemarks = "";//相机备注 

        public  byte[] m_BufForDriver = new byte[1024 * 1024 * 20];
        public  Bitmap m_BitMap = null;



        public bool m_bGrabbing = false;   //正在采集图片
        public bool bGrapImage = false;    //是否提取图片
        public HImage m_CamImg = new HImage();
        public Image SrcImg = null;
        public MvCodeReader.cbOutputEx2delegate CamCalback;
        public int OutCodeNum = 0;
        public string[] OutCodeStr = new string[20];

        /// <summary>
        /// 打开设备
        /// </summary>
        public bool OpenScannerDevice(string SerialNumber)
        {
            try
            {
                int nRet = -1;
                //初始化相机列表
                m_stDeviceList = new MvCodeReader.MV_CODEREADER_DEVICE_INFO_LIST();
                //枚举子网内所有设备
                nRet = MvCodeReader.MV_CODEREADER_EnumDevices_NET(ref m_stDeviceList, MvCodeReader.MV_CODEREADER_GIGE_DEVICE);
                if (0 == m_stDeviceList.nDeviceNum)
                {

                    return false;

                };
                m_nDevNum = (int)m_stDeviceList.nDeviceNum;

                // ch:获取选择的设备信息 | en:Get selected stDevInfo information
                for (int i = 0; i < m_stDeviceList.nDeviceNum; i++)
                {
                    MvCodeReader.MV_CODEREADER_DEVICE_INFO stDevInfo =
                       (MvCodeReader.MV_CODEREADER_DEVICE_INFO)Marshal.PtrToStructure(m_stDeviceList.pDeviceInfo[i],
                                                                       typeof(MvCodeReader.MV_CODEREADER_DEVICE_INFO));
                    if (MvCodeReader.MV_CODEREADER_GIGE_DEVICE == stDevInfo.nTLayerType)
                    {
                        MvCodeReader.MV_CODEREADER_GIGE_DEVICE_INFO stGigEDeviceInfo = (MvCodeReader.MV_CODEREADER_GIGE_DEVICE_INFO)MvCodeReader.ByteToStruct(stDevInfo.SpecialInfo.stGigEInfo, typeof(MvCodeReader.MV_CODEREADER_GIGE_DEVICE_INFO));
                        if (SerialNumber.Equals(stGigEDeviceInfo.chSerialNumber))
                        {
                            //获取读码器句柄
                            var handle = m_cMyDevice.GetCameraHandle();
                            // 设置地域配置
                            nRet = MV_CODEREADER_SetAreaInfoConfig(handle, 0xa80, 0x10000);

                            // ch:创建设备 | en:Create device
                            nRet = m_cMyDevice.MV_CODEREADER_CreateHandle_NET(ref stDevInfo);
                            if (MvCodeReader.MV_CODEREADER_OK != nRet)
                            {
                                return false;
                            }

                            // ch:打开设备 | en:Open device
                            nRet = m_cMyDevice.MV_CODEREADER_OpenDevice_NET();
                            if (MvCodeReader.MV_CODEREADER_OK != nRet)
                            {
                                return false;
                            }

                            // ch:设置触发模式为off | en:set trigger mode as off
                            if (MvCodeReader.MV_CODEREADER_OK != m_cMyDevice.MV_CODEREADER_SetEnumValue_NET("TriggerMode", 0))
                            {
                                return false;
                            }
                            m_IsOpen = true;
                            return true;
                        }

                    }

                }
                return false;
            }
            catch (Exception ex)
            {
                string str = ex.StackTrace;
                return false;
            }

        }

        /// <summary>
        /// 关闭扫码枪
        /// </summary>
        public int CloseScannerDevice()
        {

            int nRet = 1;
            m_IsOpen = false;
            nRet = m_cMyDevice.MV_CODEREADER_CloseDevice_NET();
            if (MvCodeReader.MV_CODEREADER_OK != nRet)
            {
                return 1;
            }

            nRet = m_cMyDevice.MV_CODEREADER_DestroyHandle_NET();
            if (MvCodeReader.MV_CODEREADER_OK != nRet)
            {
                return 1;
            }
            return MvCodeReader.MV_CODEREADER_OK;

        }

        /// <summary>
        /// 注册回调函数
        /// </summary>
        /// <param name="MvCodeCallBack"></param>
        /// <returns></returns>
        public bool RegisterImgCallBackEx(MvCodeReader.cbOutputEx2delegate MvCodeCallBack)
        {
            try
            {
                //注册回调函数
                int nRet = m_cMyDevice.MV_CODEREADER_RegisterImageCallBackEx2_NET(MvCodeCallBack, IntPtr.Zero);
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
        public int StartGrab()
        {
            int nRet;
            // ch:开始采集 | en:Start Grabbing
            //m_nFrames[i] = 0;
            nRet = m_cMyDevice.MV_CODEREADER_StartGrabbing_NET();

            m_bGrabbing = true;
            return 0;
        }

        /// <summary>
        /// 停止采集
        /// </summary>
        /// <returns></returns>
        public int StopGrab()
        {
            int nRet = -1;
            // ch:停止抓图 || en:Stop grab image
            nRet = m_cMyDevice.MV_CODEREADER_StopGrabbing_NET();
            if (MvCodeReader.MV_CODEREADER_OK != nRet)
            {

            }
            m_bGrabbing = false;
            return 0;
        }
        /// <summary>
        /// 设置相机的触发模式,,0-连续模式；1-软触发模式，2-硬触发模式
        /// </summary>
        /// <param name="OnOff"></param>
        /// <returns></returns>
        public int SetTrigerMode(int OnOff)
        {
            int nRet = -1;
            if (m_nCamID < 0)
                return -1;
            try
            {
                if (OnOff == 0)
                {
                    nRet = m_cMyDevice.MV_CODEREADER_SetEnumValue_NET("TriggerMode", (uint)MvCodeReader.MV_CODEREADER_TRIGGER_MODE.MV_CODEREADER_TRIGGER_MODE_OFF);
                }
                else if (OnOff == 1)
                {
                    nRet = m_cMyDevice.MV_CODEREADER_SetEnumValue_NET("TriggerMode", (uint)MvCodeReader.MV_CODEREADER_TRIGGER_MODE.MV_CODEREADER_TRIGGER_MODE_ON);
                    m_cMyDevice.MV_CODEREADER_SetEnumValue_NET("TriggerSource", (uint)MvCodeReader.MV_CODEREADER_TRIGGER_SOURCE.MV_CODEREADER_TRIGGER_SOURCE_SOFTWARE);
                }
                else if (OnOff == 2)
                {
                    nRet = m_cMyDevice.MV_CODEREADER_SetEnumValue_NET("TriggerMode", (uint)MvCodeReader.MV_CODEREADER_TRIGGER_MODE.MV_CODEREADER_TRIGGER_MODE_ON);
                    nRet = m_cMyDevice.MV_CODEREADER_SetEnumValue_NET("TriggerSource", (uint)MvCodeReader.MV_CODEREADER_TRIGGER_SOURCE.MV_CODEREADER_TRIGGER_SOURCE_LINE0);
                }
            }
            catch (Exception ex)
            {
                string str = ex.StackTrace;
                nRet = -1;
            }
            return nRet;
        }

        /// <summary>
        /// 软触发（在触发源为CamBase.TriggerSourceEnum.Software时）
        /// </summary>
        /// <returns></returns>
        public int SoftTrigger()
        {
            int nRet;
            // ch: 触发命令 || en: Trigger command
            nRet = m_cMyDevice.MV_CODEREADER_SetCommandValue_NET("TriggerSoftware");
            return nRet;
        }

        public void HImageConvertFromBitmap32(Bitmap bmp, ref HImage ho_Image)
        {
            ho_Image.GenEmptyObj();
            try
            {
                unsafe
                {
                    //锁定内存
                    System.Drawing.Imaging.BitmapData bmpData = bmp.LockBits(new System.Drawing.Rectangle(0, 0, bmp.Width, bmp.Height), System.Drawing.Imaging.ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format32bppRgb);
                    //图像转化
                    ho_Image.GenImageInterleaved(bmpData.Scan0, "bgrx", bmp.Width, bmp.Height, -1, "byte", bmp.Width, bmp.Height, 0, 0, -1, 0);
                    //解锁内存（此处如果不解锁，会导致内存溢出）
                    bmp.UnlockBits(bmpData);
                }
            }
            catch
            {

            }
            finally
            {

            }
        }
        public static String GetBarType(MvCodeReader.MV_CODEREADER_CODE_TYPE nBarType)
        {
            switch (nBarType)
            {
                case MvCodeReader.MV_CODEREADER_CODE_TYPE.MV_CODEREADER_TDCR_DM:
                    return "DM码";
                case MvCodeReader.MV_CODEREADER_CODE_TYPE.MV_CODEREADER_TDCR_QR:
                    return "QR码";
                case MvCodeReader.MV_CODEREADER_CODE_TYPE.MV_CODEREADER_BCR_EAN8:
                    return "EAN8码";
                case MvCodeReader.MV_CODEREADER_CODE_TYPE.MV_CODEREADER_BCR_UPCE:
                    return "UPCE码";
                case MvCodeReader.MV_CODEREADER_CODE_TYPE.MV_CODEREADER_BCR_UPCA:
                    return "UPCA码";
                case MvCodeReader.MV_CODEREADER_CODE_TYPE.MV_CODEREADER_BCR_EAN13:
                    return "EAN13码";
                case MvCodeReader.MV_CODEREADER_CODE_TYPE.MV_CODEREADER_BCR_ISBN13:
                    return "ISBN13码";
                case MvCodeReader.MV_CODEREADER_CODE_TYPE.MV_CODEREADER_BCR_CODABAR:
                    return "库德巴码";
                case MvCodeReader.MV_CODEREADER_CODE_TYPE.MV_CODEREADER_BCR_ITF25:
                    return "交叉25码";
                case MvCodeReader.MV_CODEREADER_CODE_TYPE.MV_CODEREADER_BCR_CODE39:
                    return " Code 39码";
                case MvCodeReader.MV_CODEREADER_CODE_TYPE.MV_CODEREADER_BCR_CODE93:
                    return "Code 93码";
                case MvCodeReader.MV_CODEREADER_CODE_TYPE.MV_CODEREADER_BCR_CODE128:
                    return "Code 128码";
                case MvCodeReader.MV_CODEREADER_CODE_TYPE.MV_CODEREADER_TDCR_PDF417:
                    return "PDF417码";
                case MvCodeReader.MV_CODEREADER_CODE_TYPE.MV_CODEREADER_BCR_MATRIX25:
                    return "MATRIX25码";
                case MvCodeReader.MV_CODEREADER_CODE_TYPE.MV_CODEREADER_BCR_MSI:
                    return "MSI码";
                case MvCodeReader.MV_CODEREADER_CODE_TYPE.MV_CODEREADER_BCR_CODE11:
                    return "Code 11码";
                case MvCodeReader.MV_CODEREADER_CODE_TYPE.MV_CODEREADER_BCR_INDUSTRIAL25:
                    return "industria125码";
                case MvCodeReader.MV_CODEREADER_CODE_TYPE.MV_CODEREADER_BCR_CHINAPOST:
                    return "中国邮政码";
                case MvCodeReader.MV_CODEREADER_CODE_TYPE.MV_CODEREADER_BCR_ITF14:
                    return "交叉14码";
                case MvCodeReader.MV_CODEREADER_CODE_TYPE.MV_CODEREADER_TDCR_ECC140:
                    return "ECC140码";
                default:
                    return "/";
            }
        }


        public int SetFocusPosition(uint nIndex)
        {
            int nRet = -1;
            try
            {
                nRet = m_cMyDevice.MV_CODEREADER_SetEnumValue_NET("FocusPosition", nIndex);
            }
            catch (Exception err)
            {
                string str = err.StackTrace;
            }
            return nRet;
        }

        public int GetFocusPosition(out uint nValue)
        {
            int nRet = -1;
            try
            {
                MvCodeReader.MV_CODEREADER_FLOATVALUE stParam = new MvCodeReader.MV_CODEREADER_FLOATVALUE();
                nRet = m_cMyDevice.MV_CODEREADER_GetFloatValue_NET("FocusPositionPara", ref stParam);
                nValue = (uint)stParam.fCurValue;
            }
            catch (Exception err)
            {
                nValue = 0;
                string str = err.StackTrace;
            }
            return nRet;
        }

        public int GetExpourseTimeRange(out double ExpourseTimeMin, out double ExpourseTimeMax)
        {
            int nRet = -1;
            try
            {
                MvCodeReader.MV_CODEREADER_FLOATVALUE stParam = new MvCodeReader.MV_CODEREADER_FLOATVALUE();
                nRet = m_cMyDevice.MV_CODEREADER_GetFloatValue_NET("ExposureTime", ref stParam);
                ExpourseTimeMin = (double)stParam.fMin;
                ExpourseTimeMax = (double)stParam.fMax;
            }
            catch (Exception err)
            {
                string str = err.StackTrace;
                ExpourseTimeMin = 0;
                ExpourseTimeMax = 0;
            }
            return nRet;
        }
        public int GetGainRange(out double GainMin, out double GainMax)
        {
            int nRet = -1;
            try
            {
                MvCodeReader.MV_CODEREADER_FLOATVALUE stParam = new MvCodeReader.MV_CODEREADER_FLOATVALUE();
                nRet = m_cMyDevice.MV_CODEREADER_GetFloatValue_NET("Gain", ref stParam);
                GainMin = (double)stParam.fMin;
                GainMax = (double)stParam.fMax;

            }
            catch (Exception err)
            {
                string str = err.StackTrace;
                GainMin = 0;
                GainMax = 0;
            }
            return nRet;
        }
        //曝光时间 >=0.0(float变量),单位：us
        public int SetExpourseTime(double ExpourseTime)
        {
            int nRet = -1;
            try
            {
                if (m_nCamID > -1)
                {
                    m_cMyDevice.MV_CODEREADER_SetEnumValue_NET("ExposureAuto", 0);
                    nRet = m_cMyDevice.MV_CODEREADER_SetFloatValue_NET("ExposureTime", (float)ExpourseTime);
                }
            }
            catch (Exception err)
            {
                string str = err.StackTrace;
            }
            return nRet;
        }

        //增益 >=0.0 (float变量), 单位：dB（分贝）
        public int SetGain(double Gain)
        {
            int nRet = -1;
            try
            {
                if (m_nCamID > -1)
                {
                    m_cMyDevice.MV_CODEREADER_SetEnumValue_NET("GainAuto", 0);
                    nRet = m_cMyDevice.MV_CODEREADER_SetFloatValue_NET("Gain", (float)Gain);
                }
            }
            catch (Exception err)
            {
                string str = err.StackTrace;
            }
            return nRet;
        }
    }
}
