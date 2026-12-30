using HalconDotNet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ViewWindow.Model;

namespace AttachMachine 
{
    public partial class Form_CamHkScanner : DevComponents.DotNetBar.Metro.MetroForm
    {
        private delegate void DelegateUpdateBtn();

        private HKScanner[] HKScanCamArray = null;
        private HKScanner HKScanCam = null;

        public HWndCtrl HWC = null;
        public HWindow HW = null;
        public ROIController ROICont = null;


        private HImage ho_BeforeImg = new HImage();
        private HImage ho_Img = new HImage();

        TimeDelay l_Timer = new TimeDelay();

   

        public Form_CamHkScanner(HKScanner[] camParaArray)
        {
            InitializeComponent();

            HKScanCamArray = camParaArray;

            //ScanAlgoList = scanAlgoList;

            HWC = this.hWindow_Final1.viewWindow._hWndCtrl;
            HW = this.hWindow_Final1.hv_window;
            ROICont = this.hWindow_Final1.viewWindow._roiController;
        }

        public Form_CamHkScanner()
        {

        }

         public void ShowCameraIsConnect()
        {
            if (HKScanCam.m_nCamID >= 0)
            {
                btn_OneShot.Enabled = true;
                Check_是否取图.Enabled = true;
                lab_注释.Text = "扫码枪已经连接!";

                double ExpMax, ExpMin;
                int nRet = HKScanCam.GetExpourseTimeRange(out ExpMin, out ExpMax);
                double GainMax, GainMin;
                nRet = HKScanCam.GetGainRange(out GainMin, out GainMax);
                groupPanel2.Enabled = true;
            }
            else
            {
                btn_OneShot.Enabled = false;
                Check_是否取图.Enabled = false;
                lab_注释.Text = "扫码枪未连接!";

                groupPanel2.Enabled = false;
            }
        }


        #region ==================取图/存图/操作图像===============
        private void btn_OneShot_Click(object sender, EventArgs e) {
            if (HKScanCam == null || !HKScanCam.m_IsOpen)
            {
                MessageBox.Show("扫码枪未连接！");
                return;
            }
            try
            {
                HKScanCam.ScannerDone = false;
                HKScanCam.ScannerOK = false;
                HKScanCam.StopGrab();
                //Thread.Sleep(500);
                HKScanCam.SetTrigerMode(1);   //软件触发模式
               // Thread.Sleep(500);
                HKScanCam.StartGrab();
                Thread.Sleep(500);
                HKScanCam.SoftTrigger();
                Thread.Sleep(500);

                label_扫码结果.Text = "";
                bool bFlag = true;
                Task.Run(() =>
                {
                    while (bFlag)
                    {
                        if (HKScanCam.ScannerDone)
                        {
                            l_Timer.ReSet();

                            bFlag = false;
                            HKScanCam.ScannerDone = false;

                            HImage Img = null;
                            if (HKScanCam.bGrapImage)
                            {
                                try
                                {
                                    Img = HKScanCam.m_CamImg.CopyImage();
                                    if (HKScanCam.OutCodeStr[0] != null&&HKScanCam.OutCodeStr[0].Length > 21)
                                    {
                                        UPdateCodeStr(HKScanCam.OutCodeStr[0].Substring(0, 21));
                                    }
                                    HWC.addIconicVar(Img);
                                    HWC.repaint();
                                    HW.SetColor("red");
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show("未识别到码" + ex.Message);
                                }
                                finally
                                {
                                    HWC.addIconicVar(Img);
                                    HWC.repaint();
                                    HW.SetColor("red");
                                }
                            }
                            else
                            {
                                if (HKScanCam.OutCodeStr[0]!=null&& HKScanCam.OutCodeStr[0].Length > 21)
                                {
                                    UPdateCodeStr(HKScanCam.OutCodeStr[0]);
                                }
                            }
                        }
                        else
                        {
                            if (l_Timer.DelayMs(6000))
                            {
                                bFlag = false;
                                C_MessageBoxTimeOut.Show("超时!", "提示", 600);
                            }
                        }
                    }
                });
            }
            catch
            {
                Form_Main.Instance().ShowMessage("相机控制错误catch！");
            }
        }

        private void btn_ContinueGrap_Click(object sender, EventArgs e)
        {
            if (!HKScanCam.m_IsOpen)
            {
                return;
            }
            try
            {
                HKScanCam.StopGrab();
                HKScanCam.SetTrigerMode(0);  //连续模式
                HKScanCam.StartGrab();
                btn_ContinueGrap.Checked = true;
            }
            catch
            {
                Form_Main.Instance().ShowMessage("相机控制错误catch！");
            }
        }

        private void btn_NoneImage_Click(object sender, EventArgs e)
        {
            if (ho_Img.Key == IntPtr.Zero)
            {
                return;
            }
            try
            {
                hWindow_Final1.HobjectToHimage(ho_Img);
                HWC.resetAll();
                HWC.repaint();
            }
            catch { }
        }

        private void btn_MoveImage_Click(object sender, EventArgs e) {
            //if (Cam.m_CamImg.Key == IntPtr.Zero)
            //{
            //    return;
            //}
            //try
            //{
            //    HWC.addIconicVar(Cam.m_CamImg);
            //    //HWC.setViewState(HWndCtrl.MODE_VIEW_MOVE);

            //    btn_MoveImage.Checked = true;
            //    btn_ScaleImage.Checked = false;
            //}
            //catch { }
        }

        private void btn_ScaleImage_Click(object sender, EventArgs e) {
            //if (Cam.m_CamImg.Key == IntPtr.Zero)
            //{
            //    return;
            //}
            //try
            //{
            //    HWC.addIconicVar(Cam.m_CamImg);
            //    //HWC.setViewState(HWndCtrl.MODE_VIEW_ZOOM);

            //    //HWC.setViewState(HWndCtrl.MODE_VIEW_ZOOMWINDOW);

            //    btn_ScaleImage.Checked = true;
            //    btn_MoveImage.Checked = false;
            //}
            //catch { }
        }


        private void btn_OpenImage_Click(object sender, EventArgs e) {

        }

        private void btn_SaveImage_Click(object sender, EventArgs e) {
            try {
                string time = DateTime.Now.ToString("yyMMdd-HHmmss");
                string strFolderPath = Application.StartupPath + "\\Image\\" + HKScanCam.m_camRemarks;
                if (Directory.Exists(strFolderPath) == false) {
                    Directory.CreateDirectory(strFolderPath);
                }
                HKScanCam.m_CamImg.WriteImage("bmp", 0, strFolderPath + "\\" + time + ".bmp");
                Form_Main.Instance().ShowMessage("图像保存成功");
            } catch (Exception ex) {
                string str = ex.StackTrace;
                Form_Main.Instance().ShowMessage("图像保存失败");
            }
        }

        public void UPdateCodeStr(string message)
        {
            try
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action<string>(UPdateCodeStr), message);
                }
                else
                {
                    label_扫码结果.Text = $"结果：{HKScanCam.OutCodeStr[0]}";
                }
            }
            catch (Exception err)
            {
                string str = err.StackTrace;
            }
        }

        #endregion



        #region ============== 相机参数设置  ===================
        private void sld_ExpTime_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                double ExpourseTime = sld_ExpTime.Value;
                HKScanCam.SetExpourseTime(ExpourseTime);
                iIn_ExpTime.Value = sld_ExpTime.Value;
            }
            catch
            {
                Form_Main.Instance().ShowMessage("曝光调整 错误");
            }
        }
        private void iIn_ExpTime_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                sld_ExpTime.Value = iIn_ExpTime.Value;
            }
            catch
            {
                Form_Main.Instance().ShowMessage("曝光调整 错误");
            }
        }
        private void sld_Gain_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                double Gain = sld_Gain.Value;
                HKScanCam.SetGain(Gain);
                iIn_Gain.Value = sld_Gain.Value;
            }
            catch
            {
                Form_Main.Instance().ShowMessage("增益调整 错误！");
            }
        }
        private void iIn_Gain_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                sld_Gain.Value = iIn_Gain.Value;
            }
            catch
            {
                Form_Main.Instance().ShowMessage("增益调整 错误！");
            }
        }

        public void GetCamParaFromUI()
        {
            //l_CamPara.ExpourseTime = iIn_ExpTime.Value;
            //l_CamPara.Gain = iIn_Gain.Value;
        }
        public void ShowCamParaToUI()
        {
            try
            {
                //sld_ExpTime.Value = Convert.ToInt32(l_CamPara.ExpourseTime);
                //sld_Gain.Value = Convert.ToInt32(l_CamPara.Gain);
                //iIn_ExpTime.Value = Convert.ToInt32(l_CamPara.ExpourseTime);
                //iIn_Gain.Value = Convert.ToInt32(l_CamPara.Gain);
                //HKScanCam.SetExpourseTime(l_CamPara.ExpourseTime);
                //HKScanCam.SetGain((float)l_CamPara.Gain);
            }
            catch
            {
                Form_Main.Instance().ShowMessage(HKScanCam.m_camRemarks + " 参数显示失败catch");
            }
        }

        #endregion



        #region================== UI交互参数 =====================

        public void GetAllParaFromUI() {
            //GetCamParaFromUi();
        }
        public void ShowAllVisionParaToUI() {
            //ShowCamParaToUI();
        }


        public void GetCurTool(int index) {
            HKScanCam = HKScanCamArray[index];
            //CurScanAlgo = ScanAlgoList[index];

            //l_CamPara = CurScanAlgo.CamPara;
        }

        private void btn_ImageTestAll_Click(object sender, EventArgs e) {

        }

        private void Check_是否取图_CheckedChanged(object sender, EventArgs e)
        {
            if (Check_是否取图.Checked)
            {
                HKScanCam.bGrapImage = true;
            }
            else
            {
                HKScanCam.bGrapImage = false;
            }
        }

        private void cob_TipObjSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.hWindow_Final1.hv_window.ClearWindow();
                switch (cob_TipObjSelect.SelectedIndex)
                {
                    case 0:
                        {

                            GetCurTool(0);
                        }
                        break;
                    case 1:
                        {

                            GetCurTool(1);
                        }
                        break;
                }
                if (cob_TipObjSelect.SelectedIndex >= 0)
                {
                    ShowCameraIsConnect();
                    ShowAllVisionParaToUI();
                }
            }
            catch (Exception ex)
            {
                string str = ex.StackTrace;

            }
        }


        private void btn_手动取图_Click(object sender, EventArgs e)
        {
            //if (HKScanCam == null)
            //{
            //    MessageBox.Show("请选择扫码枪");
            //    return;

            //}
            //if (!HKScanCam.m_IsOpen)
            //{
            //    MessageBox.Show("扫码枪未连接");
            //    return;
            //}

            //if (ho_BeforeImg == null || ho_BeforeImg.Key == IntPtr.Zero)
            //{
            //    this.hWindow_Final1.HobjectToHimage(HKScanCam.m_CamImg);
            //    MessageBox.Show("获取扫码枪图片");
            //    return;
            //}
            //if (HKScanCam.bGrapImage == false)
            //{
            //    MessageBox.Show("请先开启采集图模式");
            //    return;
            //}
            //ho_Img = ho_BeforeImg.CopyImage();
            //HWC.addIconicVar(ho_Img);
            //HWC.repaint();

            if (HKScanCam == null) return;
            HKScanCam.ScannerOK = false;
            HKScanCam.StopGrab();
            HKScanCam.SetTrigerMode(0);  //连续模式
            HKScanCam.StartGrab();

        }


        private void btn_SaveAll_Click(object sender, EventArgs e)
        {
            if (CPath.ProductName == "")
            {
                Form_Main.Instance().ShowMessage("产品为空，无法保存");
                return;
            }

            try
            {
                GetAllParaFromUI();
                //CurScanAlgo.WriteCheckPara(CPath.ProductFolderPath);
                C_MessageBoxTimeOut.Show("参数保存成功", "提示", 600);
            }
            catch
            {
                Form_Main.Instance().ShowMessage("参数保存失败");
            }
        }















        #endregion




        private void btn_MES测试_Click(object sender, EventArgs e) {

        }


        private void Form_Cam料盘扫码枪_Load(object sender, EventArgs e) {
            HOperatorSet.SetWindowAttr("background_color", "dim gray");
            hWindow_Final1.hWindowControl.HalconWindow.OpenWindow(0, 0, hWindow_Final1.hWindowControl.Width, hWindow_Final1.hWindowControl.Height, hWindow_Final1.hWindowControl.Handle, "visible", "");
            cob_TipObjSelect.SelectedIndex = 0;
        }

        //扫码枪重连
        private void buttonX1_Click(object sender, EventArgs e)
        {
            try
            {
                if (HKScanCam == null)
                {
                    MessageBox.Show("请选择扫码枪");
                    return;
                }
                if (HKScanCam.m_IsOpen)
                {
                    MessageBox.Show("扫码枪已经连上!");
                    return;
                }
                //将扫码枪先断开
                HKScanCam.CloseScannerDevice();
                //然后再重新连接
                int ret;
                lab_注释.Text = "";
                if (MainData.OpenScanner(HKScanCam, 1, MainData.FeedScanCallBack))
                {
                    lab_注释.Text = "相机连接成功！";
                    btn_OneShot.Enabled = true;
                    btn_ContinueGrap.Enabled = true;
                }
                else
                {
                    lab_注释.Text = "相机连接失败！";
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("扫码枪连接失败" + ex.Message);
            }

        }
        private void buttonX2_Click(object sender, EventArgs e)
        {
            if (HKScanCam == null)
            {
                MessageBox.Show("请选择扫码枪");
                return;
            }
            //将扫码枪先断开
            HKScanCam.CloseScannerDevice();
            //然后再重新连接
        }

    }
}

