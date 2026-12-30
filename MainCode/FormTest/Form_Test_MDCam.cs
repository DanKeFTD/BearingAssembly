using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

using ViewROI;
using HalconDotNet;
using System.Diagnostics;
using AttachMachine.HardWare;


namespace AttachMachine
{
    public partial class Form_Test_MDCam : DevComponents.DotNetBar.Metro.MetroForm
    {
        public delegate void CamUIDelegate();     

        public CameraMD Cam1 = new CameraMD();
        public MVSDK.pfnCameraGrabberFrameCallback CamCallBack;
        public static System.Threading.Thread CamThread;
        public static HImage CamSrcImg = new HImage();      //原始图像
        public static HImage CamCurImg = new HImage();      //自动过程中的图像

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

        public double UpImgRowCenter = 1024 / 2;
        public double UpImgColCenter = 1224 / 2;

        bool AutoGrab = false;
        public static Stopwatch StwAuto = new Stopwatch();

        public Form_Test_MDCam()
        {
            InitializeComponent();

            button2.Enabled = false;

            try
            {
                //=============================== Pick Camera vision parameter  
               PickCamHWC = new HWndCtrl(hWindowControl1);
               PickCamHW = hWindowControl1.HalconWindow;
               PickCamHWC.useROIController(PickRoiCont);
               //PickRoiCont.setROIMode(ROIController.MODE_ROI_POS);
               PickCamHWC.setViewState(HWndCtrl.MODE_VIEW_NONE);
            }
            catch
            {

            }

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
                    ret = Cam1.SetRotate(0);

                    ret = Cam1.SetExpourseTime(1000);
                    ret = Cam1.SetGain(11);
                    ret = Cam1.SetTrigerMode(0);
                    //ret = Cam1.SetTrigJitterTime(10);

                    //从外部 注册 相机回调函数
                    CamCallBack = new MVSDK.pfnCameraGrabberFrameCallback(CamImgCallBackFun);
                    ret = Cam1.RegisterImgCallBack(CamCallBack, true);
                }
            }
            else if (btn_相机连接1.Text == "相机断开")
            {
                Cam1.CloseCamera();
                label4.Text = "相机1已断开";
                btn_相机连接1.Text = "相机连接";
            }
        }

        public void CamImgCallBackFun(IntPtr Grabber, IntPtr pFrameBuffer, ref MVSDK.tSdkFrameHead pFrameHead, IntPtr Context)
        {
            CamSrcImg.Dispose();
            CamSrcImg.GenImage1("byte", pFrameHead.iWidth, pFrameHead.iHeight, pFrameBuffer);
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
                    PickCamHW.DispCross(2592.0/2, 2048.0/2, 2592, 0);
                }
            }
            catch
            {

            }
        }

        public void CamAutoInspect()
        {
            CamCurImg.Dispose();
            CamCurImg = CamSrcImg.CopyImage();

            PickCamHWC.addIconicVar(CamCurImg);
            PickCamHWC.repaint();

            PickCamHW.SetColor("red");
            PickCamHW.DispCross(UpImgRowCenter, UpImgColCenter, UpImgColCenter * 2, 0);
        }

        private void buttonPlay_Click(object sender, EventArgs e)
        {
            Cam1.StartGrab();
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            Cam1.StopGrab();
        }

        private void buttonSnap_Click(object sender, EventArgs e)
        {
            Cam1.StopGrab();
            if (Cam1.m_IsOpen)
            {
                int Gain = Convert.ToInt32(textBox_AnalogGain.Text);
                Cam1.SetGain(Gain);
            }

            if (Cam1.m_IsOpen)
            {
                int Ex = Convert.ToInt32(textBox_ExposureTime.Text);
                Cam1.SetExpourseTime(Ex);
            }
            Cam1.StartGrab();
        }

        private void Form_MDCamTest_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(Cam1.m_IsOpen ==true)
            {
                Cam1.CloseCamera();
            }
        }

        private void textBox_AnalogGain_TextChanged(object sender, EventArgs e)
        {
  
        }

        private void textBox_ExposureTime_TextChanged(object sender, EventArgs e)
        {

        }

        private void trackBar_AnalogGain_Scroll(object sender, EventArgs e)
        {
        }


        //连续模式
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (Cam1.m_IsOpen == true)
            {
                Cam1.StopGrab();
                Cam1.SetTrigerMode(0);
                Cam1.StartGrab();
                button2.Enabled = false;
            }
        }

        //硬件触发
        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (Cam1.m_IsOpen == true)
            {
                Cam1.StopGrab();
                Cam1.SetTrigerMode(2);
                Cam1.StartGrab();
                button2.Enabled = false;
            }
        }

        //软件触发
        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            if (Cam1.m_IsOpen == true)
            {
                Cam1.StopGrab();
                Cam1.SetTrigerMode(1);
                Cam1.StartGrab();
                button2.Enabled = true;
            }
        }

        //发送软件触发指令
        private void button2_Click(object sender, EventArgs e)
        {
            if (Cam1.m_IsOpen == true)
            {
                Cam1.SoftTrigger();
            }
        }

        private void btn_Start_Click(object sender, EventArgs e)
        {
            if (Cam1.m_IsOpen)
            {
                if (timer1.Enabled == false)
                {
                    btn_Start.Text = "停止";
                    timer1.Interval = 100;   //100ms刷新一次
                    timer1.Enabled = true;
                }
                else
                {
                    btn_Start.Text = "开始";
                    timer1.Enabled = false;
                }
            }
            else
            {
                MessageBox.Show("相机未连接！");
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (AutoGrab == false)
            {
                AutoGrab = true;
                if (Cam1.m_IsOpen == true)
                {


                    Cam1.StopGrab();
                    Cam1.SetTrigerMode(1);
                    Cam1.StartGrab();

                    Cam1.SoftTrigger();
                }
            }
            else if (AutoGrab == true)
            {
                AutoGrab = false;
            }
        }


        private void timer_ImageShow_Tick(object sender, EventArgs e)
        {
            if(Cam1.m_GetImgFinish)
            {
                Cam1.m_GetImgFinish = false;
            }
        }
    }
}
