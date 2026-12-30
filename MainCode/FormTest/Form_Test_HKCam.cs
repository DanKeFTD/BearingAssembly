using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Forms;

using MvCamCtrl.NET;
using ViewROI;
using HalconDotNet;
using System.Diagnostics;
using AttachMachine.HardWare;


namespace AttachMachine.FormTest
{
    public partial class Form_Test_HKCam :  DevComponents.DotNetBar.Metro.MetroForm
    {
        public delegate void CamUIDelegate();

        public CameraHK Cam1 = new CameraHK();
        public MyCamera.cbOutputdelegate CamCallBack;
        public static System.Threading.Thread CamThread;
        public static HImage CamSrcImg = new HImage();      //原始图像
        public static HImage CamCurImg = new HImage();      //自动流程中的图像


        public static HWndCtrl PickCamHWC;
        public static HWindow PickCamHW = new HWindow();
        public static ROIController PickRoiCont = new ROIController();
        public static ROIRectangle2 PickCamModelRoi = new ROIRectangle2();   //辅料模板匹配ROI
        public static ROICircle PickCamROICircle = new ROICircle();
        public static Stopwatch Stw = new Stopwatch();

        public CameraMD Cam2 = new CameraMD();
        public MVSDK.pfnCameraGrabberFrameCallback Cam2CallBack;
        public static System.Threading.Thread Cam2Thread;
        public static HImage Cam2CurImg = new HImage();      //原始图像
        public static HImage Cam2DisImg = new HImage();      //显示图像

        public double nImgWidth = 2448;
        public double nImgHeight = 2048;

        bool AutoGrab = false;
        public static Stopwatch StwAuto = new Stopwatch();

        public Form_Test_HKCam()
        {
            InitializeComponent();
        }

        private void Form_Test_HKCam_Load(object sender, EventArgs e)
        {

        }

        private void btn_相机连接1_Click(object sender, EventArgs e)
        {
            int ret = -1;
            if (btn_相机连接1.Text == "相机连接")
            {
                string StrSn = txt_CamSn.Text;
                if (Cam1.OpenCamera(StrSn))
                {
                    label4.Text = "相机1已经连接上";
                    btn_相机连接1.Text = "相机断开";

                    ret = Cam1.SetReverseX(true);
                    ret = Cam1.SetReverseY(true);

                    ret = Cam1.SetExpourseTime(1000);
                    ret = Cam1.SetGain(11);
                    ret = Cam1.SetTrigerMode(0);
                    //ret = Cam1.SetTrigJitterTime(10);

                    //从外部 注册 相机回调函数
                    //从外部 注册 相机回调函数
                    CamCallBack = new MyCamera.cbOutputdelegate(CamImgCallBackFun);
                    bool bRet2 = Cam1.RegisterImgCallBack(CamCallBack);

                }
            }
            else if (btn_相机连接1.Text == "相机断开")
            {
                Cam1.CloseCamera();
                label4.Text = "相机1已断开";
                btn_相机连接1.Text = "相机连接";
            }
        }

        public void CamImgCallBackFun(IntPtr pData, ref MyCamera.MV_FRAME_OUT_INFO pFrameInfo, IntPtr pUser)
        {
            CamSrcImg.Dispose();
            CamSrcImg.GenImage1("byte", pFrameInfo.nWidth, pFrameInfo.nHeight, pData);
            try
            {
                //自动运行
                if (AutoGrab == true)
                {
                    CamThread = new Thread(CamAutoInspect);
                    CamThread.IsBackground = true;
                    CamThread.Start();
                }
                //手动，连续模式
                else
                {
                    this.CamUiUpdate();
                }
            }
            catch (Exception exception)
            {

            }
        }
        public void CamUiUpdate()
        {
            try
            {
                if (this.InvokeRequired)
                {
                    this.BeginInvoke(new CamUIDelegate(CamUiUpdate));
                    return;
                }

                if (Stw.IsRunning == false || Stw.ElapsedMilliseconds > 33)
                {
                    Stw.Restart();
                    PickCamHWC.addIconicVar(CamSrcImg);
                    PickCamHWC.repaint();

                    PickCamHW.SetColor("red");
                    PickCamHW.DispCross(nImgHeight/2, nImgWidth/2, nImgWidth, 0);
                }
            }
            catch
            {

            }
        }

        public void CamAutoInspect()
        {
            PickCamHWC.addIconicVar(CamCurImg);
            PickCamHWC.repaint();

            PickCamHW.SetColor("red");
            PickCamHW.DispCross(nImgHeight / 2, nImgWidth / 2, nImgWidth, 0);
        }
    }
}
