using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevComponents.DotNetBar;
//using ViewROI;
using HalconDotNet;
using System.Threading;
using System.Diagnostics;
using System.IO;
using MotionCardDll.YK;
using Tool;
using AttachMachine.HardWare;
using VisionTool;
using System.Threading.Tasks;
using ViewWindow.Model;

namespace AttachMachine
{
    /// <summary>
    /// 贴料关系 ，取料关系（上下视对位关系）
    /// </summary>
    public partial class Form_UpDownRelation : DevComponents.DotNetBar.Metro.MetroForm
    {
        public delegate void UpdateDataDelegate();
        public delegate void UpdateImageShowDelegate();

        double ImgX_上方 = 0;
        double ImgY_上方 = 0;


        double ImgX_下方 = 0;
        double ImgY_下方 = 0;

        //标定的参数
        public UpAndDownRealteion m_CaliPara;
        private int nTipIndex = 1;

        public CameraHK TipCamera = null;
        public HWndCtrl TipCamHWC = null;            //
        public HWindow TipCamHW = null;
        public ROIController TipCamController = null;
        public ROICircle TipCamCaliCircle = new ROICircle();     //只有一个圆形
        private C_MetrologyCircle MetroCircle_下方 = new C_MetrologyCircle("");  //用于计算吸嘴中心

        public CameraHK TrayCamera = null;
        public HWndCtrl TrayCamHWC = null;
        public HWindow TrayCamHW = null;
        public ROIController TrayCamController = null;
        public ROICircle TrayCamCaliCircle = new ROICircle();      //只有一个圆形
        private C_MetrologyCircle MetroCircle_上方 = new C_MetrologyCircle("");  //用于计算吸嘴中心


        public YKAxis AxisX = null;
        public YKAxis AxisY = null;      
        public YKAxis AxisZ = null;

        private readonly UpDownNeedConfig _cfg;
        //全局变量
        public HImage TipImg = new HImage();
        public HImage TrayImg = new HImage();

        public Form_UpDownRelation()
        {
            InitializeComponent();
        }
        public Form_UpDownRelation(UpAndDownRealteion UpDownRelationPara, UpDownNeedConfig cfg)
        {
            InitializeComponent();

            MainData.UserLogSetForm += UseLevelSetForm;
            m_CaliPara = UpDownRelationPara;
            _cfg = cfg;

            TrayCamHWC = this.hWindow_Final1.viewWindow._hWndCtrl;
            TrayCamHW = this.hWindow_Final1.hWindowControl.HalconWindow;
            TrayCamController = this.hWindow_Final1.viewWindow._roiController;


            TipCamHWC = this.hWindow_Final2.viewWindow._hWndCtrl;
            TipCamHW = this.hWindow_Final2.hWindowControl.HalconWindow;
            TipCamController = this.hWindow_Final2.viewWindow._roiController;


            AxisX = _cfg.AxisX;
            AxisY = _cfg.AxisY;
            AxisZ = _cfg.AxisZ;

            TipCamera = _cfg.DownCamera;
            TrayCamera = _cfg.UpCamera;


        }

        public void UseLevelSetForm(int UserLevel)
        {
            if (UserLevel == (int)User.UserLevelEnum.Manager)
            {
                this.Enabled = true;
            }
            else
            {
                this.Enabled = false;
            }
        }
        private void Form_UpDownRelation_Load(object sender, EventArgs e)
        {
            this.ShowParaToUI();
        }

        public void GetParaFromUI()
        {
            string strCalbStyle = m_CaliPara.m_strType;

            Form_Main.Instance().AddModifyRecord(strCalbStyle + "示教—拍照位置X", m_CaliPara.TeachUpPhotoX.ToString(), dinTeachPhotoX.Value.ToString());
            Form_Main.Instance().AddModifyRecord(strCalbStyle + "示教—拍照位置Y", m_CaliPara.TeachUpPhotoY.ToString(), dinTeachPhotoY.Value.ToString());
            Form_Main.Instance().AddModifyRecord(strCalbStyle + "示教—拍照位置Y", m_CaliPara.TeachUpPhotoZ.ToString(), dinTeachPhotoZ.Value.ToString());

            Form_Main.Instance().AddModifyRecord(strCalbStyle + "示教—Up图像X", m_CaliPara.UpImageX.ToString(), dinTeachUpImageX.Value.ToString());
            Form_Main.Instance().AddModifyRecord(strCalbStyle + "示教—Up图像Y", m_CaliPara.UpImageY.ToString(), dinTeachUpImageY.Value.ToString());

            Form_Main.Instance().AddModifyRecord(strCalbStyle + "示教—Down图像X", m_CaliPara.DownImageX.ToString(), dinTeachDownImageX.Value.ToString());
            Form_Main.Instance().AddModifyRecord(strCalbStyle + "示教—Down图像Y", m_CaliPara.DownImageY.ToString(), dinTeachDownImageY.Value.ToString());

         

            m_CaliPara.TeachUpPhotoX = dinTeachPhotoX.Value;
            m_CaliPara.TeachUpPhotoY = dinTeachPhotoY.Value;
            m_CaliPara.TeachUpPhotoZ = dinTeachPhotoZ.Value;

            m_CaliPara.UpImageX = dinTeachUpImageX.Value;
            m_CaliPara.UpImageY = dinTeachUpImageY.Value;


            m_CaliPara.DownImageX = dinTeachDownImageX.Value;
            m_CaliPara.DownImageY = dinTeachDownImageY.Value;



        }
        public void ShowParaToUI()
        {
            try
            {
                dinTeachPhotoX.Value = m_CaliPara.TeachUpPhotoX;
                dinTeachPhotoY.Value = m_CaliPara.TeachUpPhotoY;
                dinTeachPhotoZ.Value = m_CaliPara.TeachUpPhotoZ;

                dinTeachUpImageX.Value = m_CaliPara.UpImageX;
                dinTeachUpImageY.Value = m_CaliPara.UpImageY;

                dinTeachDownImageX.Value = m_CaliPara.DownImageX;
                dinTeachDownImageY.Value = m_CaliPara.DownImageY;


   

            }
            catch (Exception ex)
            {
                Form_Main.Instance().ShowMessage("上下相机示教显示出错");
            }
        }



        //保存数据
        private void btn_SavePara_Click(object sender, EventArgs e)
        {
            bool bRst = false;
            this.GetParaFromUI();

            bRst = m_CaliPara.WritePara(Machine.CalibrateParaFileFolder);
            if (bRst)
            {
              
                C_MessageBoxTimeOut.Show(m_CaliPara.m_strType + "参数保存成功!", "提示", 800);
            }
            else
            {
                Form_Main.Instance().ShowMessage(m_CaliPara.m_strType + "参数保存失败!");
            }
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
   
            
       
           
        }


        #region 上方相机操作
        private void btn_OpenImageUP_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog OpenImgDialog = new OpenFileDialog();
                OpenImgDialog.Filter = "*.bmp|*.BMP|*.PNG|*.png";
                OpenImgDialog.InitialDirectory = Application.StartupPath + "\\Image\\";
                OpenImgDialog.ShowHelp = true;
                OpenImgDialog.Multiselect = false;

                if (OpenImgDialog.ShowDialog() == DialogResult.OK)
                {
                    if (OpenImgDialog.FileName != null)
                    {
                        Task.Run(() =>
                        {
                            TrayImg = new HImage(OpenImgDialog.FileName);
                            HTuple imgWidth, imgHeight;
                            TrayImg.GetImageSize(out imgWidth, out imgHeight);
                            this.hWindow_Final1.HobjectToHimage(TrayImg);
                            //TrayCamHWC.addIconicVar(TrayImg);
                            //TrayCamHWC.repaint();

                        });
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
        private void btn_NoneImage_Click(object sender, EventArgs e)
        {
            if (TrayImg.Key == IntPtr.Zero)
            {
                return;
            }
            try
            {
                TrayCamHWC.addIconicVar(TrayImg);
                TrayCamHWC.resetAll();
                TrayCamHWC.repaint();


            }
            catch { }
        }
        private void btn_上方相机拍照_Click(object sender, EventArgs e)
        {
            try
            {
                TrayCamera.m_bGetImgFinish = false;
                TrayCamera.SoftTrigger();
                Thread.Sleep(500);
                if (TrayCamera.m_bGetImgFinish)
                {
                    
                    TrayImg = TrayCamera.m_BeforeImg.CopyImage();
                    this.hWindow_Final1.HobjectToHimage(TrayImg);

                    this.hWindow_Final1.hWindowControl.HalconWindow.SetColor("red");
                    if (TrayCamera.ImgWidth >= TrayCamera.ImgHeight)
                    {
                        this.hWindow_Final1.hWindowControl.HalconWindow.DispCross(TrayCamera.ImgHeight / 2, TrayCamera.ImgWidth / 2, TrayCamera.ImgWidth, 0);
                    }
                    else if (TrayCamera.ImgWidth < TrayCamera.ImgHeight)
                    {
                        this.hWindow_Final1.hWindowControl.HalconWindow.DispCross(TrayCamera.ImgHeight / 2, TrayCamera.ImgWidth / 2, TrayCamera.ImgHeight, 0);
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
        private void btn_绘制圆_圆定位_上方_Click(object sender, EventArgs e)
        {
            try
            {
                if (TrayImg.Key == IntPtr.Zero || TrayImg.IsInitialized() == false)
                {
                    Form_Main.Instance().ShowMessage("图像未加载！");
                    return;
                }

                TrayCamHWC.addIconicVar(TrayImg);
                TrayCamHWC.repaint();

                //HTuple ht = TrayCamCaliCircle.getModelData();
                HTuple ht = TrayCamCaliCircle.getROIData();
                if (ht[0].D != 0.0 && ht[1].D != 0.0 && ht[2].D != 0.0)
                {
                    TrayCamController.setDrawColor("red", "green", "blue");
                    TrayCamController.setROIShape(TrayCamCaliCircle);
                    TrayCamController.mouseDownAction(ht[1].D, ht[0].D);
                    TrayCamController.setROIMode(ROIController.MODE_ROI_NONE);
                }
                else
                {
                    TrayCamCaliCircle.createCircle(TrayCamera.ImgWidth / 2, TrayCamera.ImgHeight / 2, 100);
                    TrayCamController.setDrawColor("red", "green", "blue");
                    TrayCamController.setROIShape(TrayCamCaliCircle);
                    TrayCamController.mouseDownAction(TrayCamera.ImgWidth / 2, TrayCamera.ImgHeight / 2);
                    TrayCamController.setROIMode(ROIController.MODE_ROI_NONE);
                }
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("绘制错误catch！");
            }
        }
  
        private void btn_测试_圆定位_上方_Click(object sender, EventArgs e)
        {
            try
            {
                if (TrayImg.Key == IntPtr.Zero || TrayImg.IsInitialized() == false)
                {
                    Form_Main.Instance().ShowMessage("图像未加载！");
                    return;
                }

                Get上方MetroCirclePara();

                //通过卡尺 求模板形心
                HObject ho_CountourCircle = new HObject();
                HObject ho_CountourMetro = new HObject();
                HTuple hv_Parameter = new HTuple();
                HHomMat2D hom_Mat = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));

                ho_CountourCircle.GenEmptyObj();
                ho_CountourMetro.GenEmptyObj();

                bool bRst = MetroCircle_上方.FindPosBaseCircleMetro(TrayImg, hom_Mat, out ho_CountourCircle, out ho_CountourMetro, out hv_Parameter);
                //清除窗口
                //HW.ClearWindow();
                TrayCamHW.SetLineStyle(new HTuple());
                TrayCamHWC.addIconicVar(TrayImg);
                TrayCamHWC.resetAll();
                TrayCamHWC.repaint();

                if (bRst)
                {
                    //先显示 测得结果，需要用到 repaint
                    TrayCamHW.SetColor("green");
                    TrayCamHW.SetDraw("margin");
                    //显示 圆形轮廓
                    TrayCamHWC.addIconicVar(ho_CountourCircle);
                    TrayCamHWC.repaint();

                    //再显示 圆形卡尺
                    TrayCamHW.SetColor("red");
                    TrayCamHW.DispObj(ho_CountourMetro);
                    //显示中心的十字标记
                    TrayCamHW.DispCross(hv_Parameter[0].D, hv_Parameter[1].D, 50, 0);       //显示测试的圆形中心
                    TrayCamHW.SetColor("red");
                    TrayCamHW.SetTposition(0, 10);
                    TrayCamHW.WriteString("吸嘴中心：" + "   ImgX:" + hv_Parameter[1].D.ToString("0.000") + "   ImgY:" + hv_Parameter[0].D.ToString("0.000"));

                    ImgX_上方 = hv_Parameter[1].D;
                    ImgY_上方 = hv_Parameter[0].D;
                }
                else
                {
                    Form_Main.Instance().ShowMessage("测试失败！");
                }
            }
            catch
            {
                Form_Main.Instance().ShowMessage("测试出错catch");
            }
        }
        private void Get上方MetroCirclePara()
        {
            MetroCircle_上方.ht_InCirclePara = TrayCamCaliCircle.getROIData();

            MetroCircle_上方.m_Height = din_半高_圆定位_上方.Value;
            MetroCircle_上方.m_Width = din_半宽_圆定位_上方.Value;
            MetroCircle_上方.m_dThrdVal = din_阈值_圆定位_上方.Value;
            MetroCircle_上方.m_MeasureNum = din_点数_圆定位_上方.Value;
            if (cbx_测试方向_圆定位_上方.SelectedIndex == 0)
            {
                MetroCircle_上方.m_MeasureTransition = "negative";    //由亮到暗（255-0）
            }
            else if (cbx_测试方向_圆定位_上方.SelectedIndex == 1)
            {
                MetroCircle_上方.m_MeasureTransition = "positive";     //由暗到亮（0-255）
            }
            else
            {
                MetroCircle_上方.m_MeasureTransition = "all";
            }
            MetroCircle_上方.m_MinScore = din_分数_圆定位_上方.Value;
        }
        private void Show上方MetroCirclePara()
        {
            din_半高_圆定位_上方.Value = MetroCircle_下方.m_Height;
            din_半宽_圆定位_上方.Value = MetroCircle_下方.m_Width;
            din_阈值_圆定位_上方.Value = MetroCircle_下方.m_dThrdVal;
            din_点数_圆定位_上方.Value = MetroCircle_下方.m_MeasureNum;
            if (MetroCircle_下方.m_MeasureTransition == "negative")
            {
                cbx_测试方向_圆定位_上方.SelectedIndex = 0;
                //由亮到暗（255-0）
            }
            else if (MetroCircle_下方.m_MeasureTransition == "positive")     //由暗到亮（0-255）)
            {
                cbx_测试方向_圆定位_上方.SelectedIndex = 1;
            }
            else
            {
                cbx_测试方向_圆定位_上方.SelectedIndex = 2;
            }
        }
        #endregion


        #region 下方相机操作
        private void btn_OpenImageDown_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog OpenImgDialog = new OpenFileDialog();
                OpenImgDialog.Filter = "*.bmp|*.BMP|*.PNG|*.png";
                OpenImgDialog.InitialDirectory = Application.StartupPath + "\\Image\\";
                OpenImgDialog.ShowHelp = true;
                OpenImgDialog.Multiselect = false;

                if (OpenImgDialog.ShowDialog() == DialogResult.OK)
                {
                    if (OpenImgDialog.FileName != null)
                    {
                        Task.Run(() =>
                        {
                            TipImg = new HImage(OpenImgDialog.FileName);
                            HTuple imgWidth, imgHeight;
                            TipImg.GetImageSize(out imgWidth, out imgHeight);
                            this.hWindow_Final2.HobjectToHimage(TipImg);
                            //TipCamHWC.addIconicVar(TipImg);
                            //TipCamHWC.repaint();

                        });
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
        private void btn_NoneImage2_Click(object sender, EventArgs e)
        {
            if (TipImg.Key == IntPtr.Zero)
            {
                return;
            }
            try
            {
                TipCamHWC.addIconicVar(TipImg);
                TipCamHWC.resetAll();
                TipCamHWC.repaint();

            }
            catch { }
        }

        private void btn_下方相机拍照_Click(object sender, EventArgs e)
        {
            try
            {
                TipCamera.m_bGetImgFinish = false;
                TipCamera.SoftTrigger();
                Thread.Sleep(500);
                if (TipCamera.m_bGetImgFinish)
                {
                    TipImg = TipCamera.m_BeforeImg.CopyImage();
                    this.hWindow_Final2.HobjectToHimage(TipImg);
 
                    this.hWindow_Final2.hWindowControl.HalconWindow.SetColor("red");
                    if (TipCamera.ImgWidth >= TipCamera.ImgHeight)
                    {
                        this.hWindow_Final2.hWindowControl.HalconWindow.DispCross(TipCamera.ImgHeight / 2, TipCamera.ImgWidth / 2, TipCamera.ImgWidth, 0);
                    }
                    else if (TipCamera.ImgWidth < TipCamera.ImgHeight)
                    {
                        this.hWindow_Final2.hWindowControl.HalconWindow.DispCross(TipCamera.ImgHeight / 2, TipCamera.ImgWidth / 2, TipCamera.ImgHeight, 0);
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
        private void btn_绘制圆_圆定位_下方_Click(object sender, EventArgs e)
        {
            try
            {
                if (TipImg.Key == IntPtr.Zero || TipImg.IsInitialized() == false)
                {
                    Form_Main.Instance().ShowMessage("图像未加载！");
                    return;
                }

                TipCamHWC.addIconicVar(TipImg);
                TipCamHWC.repaint();

                HTuple ht = TipCamCaliCircle.getROIData();
                if (ht[0].D != 0.0 && ht[1].D != 0.0 && ht[2].D != 0.0)
                {
                    TipCamController.setDrawColor("red", "green", "blue");
                    TipCamController.setROIShape(TipCamCaliCircle);
                    TipCamController.mouseDownAction(ht[1].D, ht[0].D);
                    TipCamController.setROIMode(ROIController.MODE_ROI_NONE);
                }
                else
                {
                    TipCamCaliCircle.createCircle(TipCamera.ImgWidth / 2, TipCamera.ImgHeight / 2, 100);
                    TipCamController.setDrawColor("red", "green", "blue");
                    TipCamController.setROIShape(TipCamCaliCircle);
                    TipCamController.mouseDownAction(TipCamera.ImgWidth / 2, TipCamera.ImgHeight / 2);
                    TipCamController.setROIMode(ROIController.MODE_ROI_NONE);
                }
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("绘制错误catch！");
            }
        }
        private void Get下方MetroCirclePara()
        {
            MetroCircle_下方.ht_InCirclePara = TipCamCaliCircle.getROIData();

            MetroCircle_下方.m_Height = din_半高_圆定位_下方.Value;
            MetroCircle_下方.m_Width = din_半宽_圆定位_下方.Value;
            MetroCircle_下方.m_dThrdVal = din_阈值_圆定位_下方.Value;
            MetroCircle_下方.m_MeasureNum = din_点数_圆定位_下方.Value;
            if (cbx_测试方向_圆定位_下方.SelectedIndex == 0)
            {
                MetroCircle_下方.m_MeasureTransition = "negative";    //由亮到暗（255-0）
            }
            else if (cbx_测试方向_圆定位_下方.SelectedIndex == 1)
            {
                MetroCircle_下方.m_MeasureTransition = "positive";     //由暗到亮（0-255）
            }
            else
            {
                MetroCircle_下方.m_MeasureTransition = "all";
            }
            MetroCircle_下方.m_MinScore = din_分数_圆定位_下方.Value;
        }
        private void Show下方MetroCirclePara()
        {
            din_半高_圆定位_下方.Value = MetroCircle_下方.m_Height;
            din_半宽_圆定位_下方.Value = MetroCircle_下方.m_Width;
            din_阈值_圆定位_下方.Value = MetroCircle_下方.m_dThrdVal;
            din_点数_圆定位_下方.Value = MetroCircle_下方.m_MeasureNum;
            if (MetroCircle_下方.m_MeasureTransition == "negative")
            {
                cbx_测试方向_圆定位_下方.SelectedIndex = 0;
                //由亮到暗（255-0）
            }
            else if (MetroCircle_下方.m_MeasureTransition == "positive")     //由暗到亮（0-255）)
            {
                cbx_测试方向_圆定位_下方.SelectedIndex = 1;
            }
            else
            {
                cbx_测试方向_圆定位_下方.SelectedIndex = 2;
            }
            din_分数_圆定位_下方.Value = MetroCircle_下方.m_MinScore;
        }
        private void btn_测试_圆定位_下方_Click(object sender, EventArgs e)
        {
            try
            {
                if (TipImg.Key == IntPtr.Zero || TipImg.IsInitialized() == false)
                {
                    Form_Main.Instance().ShowMessage("图像未加载！");
                    return;
                }

                Get下方MetroCirclePara();

                //通过卡尺 求模板形心
                HObject ho_CountourCircle = new HObject();
                HObject ho_CountourMetro = new HObject();
                HTuple hv_Parameter = new HTuple();
                HHomMat2D hom_Mat = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));

                ho_CountourCircle.GenEmptyObj();
                ho_CountourMetro.GenEmptyObj();

                bool bRst = MetroCircle_下方.FindPosBaseCircleMetro(TipImg, hom_Mat, out ho_CountourCircle, out ho_CountourMetro, out hv_Parameter);
                //清除窗口
                //HW.ClearWindow();
                TipCamHW.SetLineStyle(new HTuple());
                TipCamHWC.addIconicVar(TipImg);
                TipCamHWC.resetAll();
                TipCamHWC.repaint();

                if (bRst)
                {
                    //先显示 测得结果，需要用到 repaint
                    TipCamHW.SetColor("green");
                    TipCamHW.SetDraw("margin");
                    //显示 圆形轮廓
                    TipCamHWC.addIconicVar(ho_CountourCircle);
                    TipCamHWC.repaint();

                    //再显示 圆形卡尺
                    TipCamHW.SetColor("red");
                    TipCamHW.DispObj(ho_CountourMetro);
                    //显示中心的十字标记
                    TipCamHW.DispCross(hv_Parameter[0].D, hv_Parameter[1].D, 50, 0);       //显示测试的圆形中心
                    TipCamHW.SetColor("red");
                    TipCamHW.SetTposition(0, 10);
                    TipCamHW.WriteString("吸嘴中心：" + "   ImgX:" + hv_Parameter[1].D.ToString("0.000") + "   ImgY:" + hv_Parameter[0].D.ToString("0.000"));

                    ImgX_下方 = hv_Parameter[1].D;
                    ImgY_下方 = hv_Parameter[0].D;
                }
                else
                {
                    Form_Main.Instance().ShowMessage("测试失败！");
                }
            }
            catch
            {
                Form_Main.Instance().ShowMessage("测试出错catch");
            }
        }
        #endregion


        //========================
        public bool BaseConditon()
        {
            try
            {
                if (!MainData.MotionCard0.m_bInitOK)
                {
                    MessageBox.Show("控制卡未连上！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                    return false;
                }
                if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
                {
                    MessageBox.Show("设备正在自动运行中，无法进行此操作！", "提示");
                    return false; ;
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }



        }

        private void btn_UpdateUpImagex_Click_1(object sender, EventArgs e)
        {

            if (MessageBox.Show(Form_Main.Instance(), "确定要更新么？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            dinTeachUpImageX.Value = ImgX_上方;
            dinTeachUpImageY.Value = ImgY_上方;

        }

        private void btn_UpdateDownImagex_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show(Form_Main.Instance(), "确定要更新么？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            dinTeachDownImageX.Value = ImgX_下方;
            dinTeachDownImageY.Value = ImgY_下方;
            
        }


        #region 位置更新

        private void btSetPhotoX_Click(object sender, EventArgs e)
        {
            if (!BaseConditon()) return;
            if (MessageBox.Show(Form_Main.Instance(), $"确定{AxisX.m_strName}更新当前坐标{AxisX.m_NowPosMm}？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }

            dinTeachPhotoX.Value = AxisX.m_NowPosMm;
        }

        private void btSetPhotoY_Click(object sender, EventArgs e)
        {
            if (!BaseConditon()) return;
            if (MessageBox.Show(Form_Main.Instance(), $"确定{AxisY.m_strName}更新当前坐标{AxisY.m_NowPosMm}？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }

            dinTeachPhotoY.Value = AxisY.m_NowPosMm;
        }

        private void btSetPhotoZ_Click(object sender, EventArgs e)
        {
            if (!BaseConditon()) return;
            if (MessageBox.Show(Form_Main.Instance(), $"确定{AxisY.m_strName}更新当前坐标{AxisY.m_NowPosMm}？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }

            dinTeachPhotoZ.Value = AxisZ.m_NowPosMm;
        }

        #endregion

        #region 移动到目标位置
        private void Lab_UpPhotoX_Click(object sender, EventArgs e)
        {
            double tarPos = dinTeachPhotoX.Value;
            if (!BaseConditon()) return;
            if (MessageBox.Show(Form_Main.Instance(), $"确定{AxisX.m_strName}要移动到{tarPos}？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            AxisX.MoveAbsPosBaseManual(tarPos);
        }

        private void Lab_UpPhotoY_Click(object sender, EventArgs e)
        {
            double tarPos = dinTeachPhotoY.Value;
            if (!BaseConditon()) return;
            if (MessageBox.Show(Form_Main.Instance(), $"确定{AxisY.m_strName}要移动到{tarPos}？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            AxisY.MoveAbsPosBaseManual(tarPos);
        }

        private void Lab_UpPhotoZ_Click(object sender, EventArgs e)
        {
            double tarPos = dinTeachPhotoZ.Value;
            if (!BaseConditon()) return;
            if (MessageBox.Show(Form_Main.Instance(), $"确定{AxisZ.m_strName}要移动到{tarPos}？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            AxisZ.MoveAbsPosBaseManual(tarPos);
        }







        #endregion


    

    
    }
}