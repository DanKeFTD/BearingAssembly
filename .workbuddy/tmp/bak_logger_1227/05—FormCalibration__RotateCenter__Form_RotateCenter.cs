using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using AttachMachine.HardWare;
using HalconDotNet;
using VisionTool;
//using ViewROI;
using System.IO;
using AttachMachine.VisionTool;
using MotionCardDll.YK;
//using MotionCardDll.YKSimu;
using System.Threading;
using ViewWindow.Model;
using Tool;
namespace AttachMachine
{
    public partial class Form_RotateCenter : DevComponents.DotNetBar.Metro.MetroForm
    {
        public delegate void UpDataToDagrid(int index, double imagex, double imagey);
        public ROICircle ROICircle = new ROICircle();
        public ROIRectangle2 ROIRec2 = new ROIRectangle2();

        public CameraHK[] CamArry;
        public C_RotateCenter[] RotateParaArry;
        public C_RotateCenter RotatePara;

        private CameraHK Cam;
        //======1、模板匹配 确定位置
        private ShapeModelMatch ShModMatch = new ShapeModelMatch();
        public ROIRectangle2 ROIRec2_SearchModel = new ROIRectangle2();      //产品模板匹配  搜索模板时的感兴趣区域
        public ROIRectangle2 ROIRec2_CreateModel = new ROIRectangle2();      //产品模板匹配  创建产品模板时的矩形区域
        public ROICircle ROICir_CreateModel = new ROICircle();               //产品模板匹配  创建产品模板时的圆形区域
        //======重新设置模板中心
        public ROICircle ROICir_DrawCircle = new ROICircle();
        public ROIRectangle2 ROICir_DrawRectangle = new ROIRectangle2();
        private int ParaIndex = -1;
        public HWndCtrl HWC;
        public HWindow HW;
        public ROIController ROICont;
        //(2)圆形卡尺 确定位置
        private C_MetrologyCircle MetroCircle = new C_MetrologyCircle();
        public ROICircle ROICirLocate_DrawCircle = new ROICircle();


        //全局图像(原图)
        public HImage ho_BeforeImg = new HImage();

        private HTuple GlobalImgWidth, GlobalImgHeight;

        //===== 2026-11-26 修改：R 轴改成"旋转器"抽象 =====
        //原因：本机 6 支吸头里，2 支（左外壳/右成品）的旋转是大寰电爪 YKGripperRot，不是 YKAxis，
        //      用 YKAxis RAsix 根本套不进去（原来的 AShellUpConfig 只能把 Z1 硬填成 AxisR）。
        //【修改前原文】public YKAxis RAsix;
        public IRotator Rotor;                  //当前吸头的旋转执行器（R 轴或电爪旋转）
        private IRotateeConfig CurCfg;          //当前吸头的配置（轴/相机/参数）
        private readonly IRotateConfigProvider _configProvider;
        private bool ModelLoaded = false;       //模板是否已加载，没加载不允许自动标定
        private bool _paramRefreshed = false;   //参数是否已从文件刷过一次（页面显示时刷一次即可）
        public YKAxis AxisX;
        public YKAxis AxisY;
        public YKAxis AxisZ;


        private double TipCenterImageX = 0;
        private double TipCenterImageY = 0;

        public double Fun1Error = 0;
        public double Fun2Error = 0;

        public double RotateX = 0;
        public double RotateY = 0;


        //==============轴对象=========================

       

        public double  PhotoZ = 0;

        public Form_RotateCenter(IRotateConfigProvider provider)
        {
            InitializeComponent();
            //吹气按钮在设计器里没挂 Click，这里用代码补上（不动 Designer，避免设计器重排控件）
            this.btn_吸嘴吹气.Click += btn_吸嘴吹气_Click;
            //没传就自己建一个默认的，保证任何调用方式都能跑
            _configProvider = provider ?? new RotateConfigProvider();

            //表格/下拉的行数、参数对象全部由配置提供器决定，界面不再写死 3 行
            RotateParaArry = new C_RotateCenter[_configProvider.Count];
            for (int i = 0; i < _configProvider.Count; i++)
            {
                IRotateeConfig cfg = _configProvider.GetConfig(i);
                RotateParaArry[i] = cfg.Para;
            }

            //定位
            ParaIndex = 0;

            HWC = this.hWindow_Final1.viewWindow._hWndCtrl;
            HW = this.hWindow_Final1.hWindowControl.HalconWindow;
            ROICont = this.hWindow_Final1.viewWindow._roiController;
            //设置字体大小
            string strFont = HW.GetFont();
            string[] FontInfo = strFont.Split('-');
            string Font = FontInfo[1];
            dgw_RRotateCenter.RowsDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgw_RRotateCenter.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 10);

            //吸头下拉：项文本取自配置的 DisplayName
            cob_RAxisSelect.Items.Clear();
            for (int i = 0; i < _configProvider.Count; i++)
            {
                cob_RAxisSelect.Items.Add(_configProvider.GetConfig(i).DisplayName);
            }

            InitialGrid();
            ShowGridParaToUI();
            MainData.UserLogSetForm += UseLevelSetForm;

            //默认选中第 1 支吸头放在 Load 里：设计器打开窗体时不执行，避免设计时访问相机/文件
            this.Load += Form_RotateCenter_Load;
            //每次显示这一页都重新读一次参数并刷新表格（开项目时参数可能还没加载完）
            this.VisibleChanged += Form_RotateCenter_VisibleChanged;
        }


        private void Form_RotateCenter_Load(object sender, EventArgs e)
        {
            try
            {
                if (cob_RAxisSelect.Items.Count > 0 && cob_RAxisSelect.SelectedIndex < 0)
                {
                    cob_RAxisSelect.SelectedIndex = 0;   //触发选中→赋值+读模板+刷新表格
                }
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("旋转中心页面初始化默认吸头失败", ex);
            }
        }

        /// <summary>
        /// 页面每次显示时刷新：开机时窗体先建好、产品参数后加载，
        /// 不刷新的话表格会一直显示 0（原来的 ShowGridParaToUI 只在构造时跑一次）。
        /// </summary>
        private void Form_RotateCenter_VisibleChanged(object sender, EventArgs e)
        {
            if (!this.Visible) return;
            //兜底：页面显示时确保有选中的吸头（否则按钮会提示"请先选择吸头"）
            try
            {
                if (cob_RAxisSelect.Items.Count > 0 && cob_RAxisSelect.SelectedIndex < 0)
                {
                    cob_RAxisSelect.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("旋转中心页面选择默认吸头失败", ex);
            }
            //只刷一次：避免用户改了表格还没保存、切个页签回来就被文件里的旧值覆盖
            if (_paramRefreshed) return;
            try
            {
                if (RotateParaArry == null) return;
                for (int i = 0; i < RotateParaArry.Length; i++)
                {
                    MainData.ReadRCenterParaInto(RotateParaArry[i]);
                }
                ShowGridParaToUI();
                _paramRefreshed = true;
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("旋转中心页面显示刷新失败", ex);
            }
        }

        public void UseLevelSetForm(int UserLevel)
        {
            // MainData.UserLogSetForm += UseLevelSetForm;
            if (UserLevel == (int)User.UserLevelEnum.Manager)
            {
                this.Enabled = true;
            }
            else
            {
                this.Enabled = false;
            }
        }
        public Form_RotateCenter() : this(new RotateConfigProvider()) { }
        public HWindowControl GetHWC()
        {
            return this.hWindow_Final1.hWindowControl;
        }

        public void InitialGrid()
        {
            try
            {
                dgw_RRotateCenter.Rows.Clear();
                int rowCount = (_configProvider != null) ? _configProvider.Count : (RotateParaArry == null ? 0 : RotateParaArry.Length);
                if (rowCount <= 0) return;
                dgw_RRotateCenter.Rows.Add(rowCount);
                for (int i = 0; i < dgw_RRotateCenter.ColumnCount; i++)
                {
                    dgw_RRotateCenter.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
                }
                for (int i = 0; i < rowCount; i++)
                {
                    dgw_RRotateCenter.Rows[i].Cells[0].Value = i + 1;
                    IRotateeConfig cfg = (_configProvider == null) ? null : _configProvider.GetConfig(i);
                    if (cfg != null)
                    {
                        dgw_RRotateCenter.Rows[i].Cells[1].Value = cfg.DisplayName;
                    }
                    else if (RotateParaArry != null && i < RotateParaArry.Length)
                    {
                        dgw_RRotateCenter.Rows[i].Cells[1].Value = RotateParaArry[i].RemarkString;
                    }
                }
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage($"旋转参数表格初始化Catch:{err.ToString()}");
            }
        }
        /// <summary>
        /// 显示相机是否
        /// </summary>
        public void ShowCameraIsConnect()
        {
            //Cam
            if (ParaIndex < 0)
                return;
            //===== 2026-11-26 修改：相机没取到时直接禁用拍照按钮，原来会 NRE 被 catch 吞掉 =====
            if (Cam == null)
            {
                btn_OneShot.Enabled = false;
                btn_ContinueGrap.Enabled = false;
                lab_注释.Text = "相机未配置!";
                return;
            }
            //显示相机是否连上
            if (Cam.m_nCamID >= 0)
            {
                btn_OneShot.Enabled = true;
                btn_ContinueGrap.Enabled = true;
                sld_ExpTime.Enabled = true;
                iIn_ExpTime.Enabled = true;
                sld_Gain.Enabled = true;
                iIn_Gain.Enabled = true;

                double ExpMax = 0, ExpMin = 0;
                int nRet = Cam.GetExpourseTimeRange(out ExpMin, out ExpMax);
                sld_ExpTime.Maximum = (int)ExpMax;
                sld_ExpTime.Minimum = (int)ExpMin;
                iIn_ExpTime.MaxValue = (int)ExpMax;
                iIn_ExpTime.MinValue = (int)ExpMin;

                double GainMax = 0, GainMin = 0;
                nRet = Cam.GetGainRange(out GainMin, out GainMax);
                sld_Gain.Maximum = (int)GainMax;
                sld_Gain.Minimum = (int)GainMin;
                iIn_Gain.MaxValue = (int)GainMax;
                iIn_Gain.MinValue = (int)GainMin;

                double ExpTime;
                Cam.GetExpourseTime(out ExpTime);
                sld_ExpTime.Value = (int)ExpTime;
                iIn_ExpTime.Value = (int)ExpTime;

                double Gain;
                Cam.GetGain(out Gain);
                sld_Gain.Value = (int)Gain;
                iIn_Gain.Value = (int)Gain;

                lab_注释.Text = "相机已经连接!";
            }
            else
            {
                btn_OneShot.Enabled = false;
                btn_ContinueGrap.Enabled = false;

                sld_ExpTime.Enabled = false;
                iIn_ExpTime.Enabled = false;
                sld_Gain.Enabled = false;
                iIn_Gain.Enabled = false;

                lab_注释.Text = "相机未连接上!";
            }
        }

        #region ==================相机拍照，读图 ===============
        private void btn_OneShot_Click(object sender, EventArgs e)
        {
            //===== 2026-11-26 修改：相机为空直接返回（原来 Cam 为 null 时这行就 NRE）=====
            if (Cam == null || !Cam.m_IsOpen)
            {
                return;
            }
            try
            {
                Cam.采图开始时间 = TimeDelay.GetCurrentTimeMsStatic();
                Cam.m_bGetImgFinish = false;
                Cam.StopGrab();
                Cam.SetTrigerMode(1);   //软件触发模式
                Cam.StartGrab();
                Cam.SoftTrigger();
                bool bFlag = true;

                Task.Run(() =>
                {
                    while (bFlag)
                    {
                        if (Cam.m_bGetImgFinish)
                        {
                            bFlag = false;
                            Cam.m_bGetImgFinish = false;
                            Cam.m_CamImg = Cam.m_BeforeImg.CopyImage();
                            this.hWindow_Final1.HobjectToHimage(Cam.m_CamImg);
                            HW.SetColor("red");
                            if (Cam.ImgWidth >= Cam.ImgHeight)
                            {
                                HW.DispCross(Cam.ImgHeight / 2, Cam.ImgWidth / 2, Cam.ImgWidth, 0);
                            }
                            else if (Cam.ImgWidth < Cam.ImgHeight)
                            {
                                HW.DispCross(Cam.ImgHeight / 2, Cam.ImgWidth / 2, Cam.ImgHeight, 0);
                            }

                        }
                    }
                });


                btn_ContinueGrap.Checked = false;
            }
            catch
            {
                Form_Main.Instance().ShowMessage("相机控制错误catch！");
            }
        }

        private void btn_ContinueGrap_Click(object sender, EventArgs e)
        {
            //===== 2026-11-26 修改：相机为空直接返回（原来 Cam 为 null 时这行就 NRE）=====
            if (Cam == null || !Cam.m_IsOpen)
            {
                return;
            }
            try
            {
                Cam.StopGrab();
                Cam.SetTrigerMode(0);  //连续模式
                Cam.StartGrab();
                btn_ContinueGrap.Checked = true;
            }
            catch
            {
                Form_Main.Instance().ShowMessage("相机控制错误catch！");
            }
        }

        private void btn_NoneImage_Click(object sender, EventArgs e)
        {
            if (Cam.m_CamImg.Key == IntPtr.Zero)
            {
                return;
            }
            try
            {
                HWC.addIconicVar(Cam.m_CamImg);
                HWC.resetAll();
                HWC.repaint();

                btn_MoveImage.Checked = false;
                btn_ScaleImage.Checked = false;
            }
            catch { }
        }

        private void btn_MoveImage_Click(object sender, EventArgs e)
        {
            //if (Cam.m_CamImg.Key == IntPtr.Zero)
            //{
            //    return;
            //}
            //try
            //{
            //    HWC.addIconicVar(Cam.m_CamImg);
            //    HWC.setViewState(HWndCtrl.MODE_VIEW_MOVE);

            //    btn_MoveImage.Checked = true;
            //    btn_ScaleImage.Checked = false;
            //}
            //catch { }
        }

        private void btn_ScaleImage_Click(object sender, EventArgs e)
        {
            //if (Cam.m_CamImg.Key == IntPtr.Zero)
            //{
            //    return;
            //}
            //try
            //{
            //    HWC.addIconicVar(Cam.m_CamImg);
            //    //HWC.setViewState(HWndCtrl.MODE_VIEW_ZOOM);

            //    HWC.setViewState(HWndCtrl.MODE_VIEW_ZOOMWINDOW);

            //    btn_ScaleImage.Checked = true;
            //    btn_MoveImage.Checked = false;
            //}
            //catch { }
        }

        private void btn_OpenImage_Click(object sender, EventArgs e)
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
                            ho_BeforeImg = new HImage(OpenImgDialog.FileName);
                            HTuple imgWidth, imgHeight;
                            ho_BeforeImg.GetImageSize(out imgWidth, out imgHeight);
                            Cam.m_BeforeImg = ho_BeforeImg.CopyImage();
                            Cam.m_CamImg    = ho_BeforeImg.CopyImage();
                            this.GlobalImgWidth = imgWidth;
                            this.GlobalImgHeight = imgHeight;
                            this.hWindow_Final1.IsOnceShow = true;
                            this.hWindow_Final1.HobjectToHimage(Cam.m_BeforeImg);
                        });
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void btn_SaveImage_Click(object sender, EventArgs e)
        {
            try
            {
                string time = DateTime.Now.ToString("yyMMdd-HHmmss");
                string strFolderPath = Application.StartupPath + "\\Image\\" + Cam.m_CamPara.SectionName;
                if (Directory.Exists(strFolderPath) == false)
                {
                    Directory.CreateDirectory(strFolderPath);
                }
                Cam.m_BeforeImg.WriteImage("bmp", 0, strFolderPath + "\\" + time + ".bmp");
                Form_Main.Instance().ShowMessage("图像保存成功");
            }
            catch
            {
                Form_Main.Instance().ShowMessage("图像保存失败");
            }
        }


        #endregion =================相机拍照，读图 ===============


        #region ====================相机参数设置=========================
        private void sld_ExpTime_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                Cam.m_CamPara.ExpourseTime = sld_ExpTime.Value;
                Cam.SetExpourseTime(Cam.m_CamPara.ExpourseTime);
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
                Cam.m_CamPara.ExpourseTime = iIn_ExpTime.Value;
                Cam.SetExpourseTime((float)Cam.m_CamPara.ExpourseTime);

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
                Cam.m_CamPara.Gain = sld_Gain.Value;
                Cam.SetGain((float)Cam.m_CamPara.Gain);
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
                Cam.m_CamPara.Gain = iIn_Gain.Value;
                Cam.SetGain((float)Cam.m_CamPara.Gain);
                sld_Gain.Value = iIn_Gain.Value;
            }
            catch
            {
                Form_Main.Instance().ShowMessage("增益调整 错误！");
            }
        }

        #endregion  =================相机参数设置========


        #region============= UI交互参数 =========================== 



        public void GetAllParaFromUI()
        {
            GetCamParaFromUI();
            GetModelMatchParaFromUI();
          

        }

        public void GetModelMatchParaFromUI()
        {
            ShModMatch.m_dAngleStart = din_AngleStart.Value;
            ShModMatch.m_dAngleExtent = din_AngleExtent.Value;
           // ShModMatch.m_nContrast = iIn_Contrast.Value;
            ShModMatch.m_nMinContrast = iIn_MinContrast.Value;
            ShModMatch.m_nMinSize = iIn_MinSize.Value;

            ShModMatch.m_nFindNum = iIn_FindNum.Value;
            ShModMatch.m_dMiniScore = dIn_MiniScore.Value;

            ShModMatch.m_nContrast_High = iIn_Contrast.Value;
            ShModMatch.m_nContrast_Low = iIn_MinContrast.Value;

            // ShModMatch.m_SearchRec2 = ROISearchRec2.getModelData();
        }
        public void GetCamParaFromUI()
        {
            Cam.m_CamPara.ExpourseTime = iIn_ExpTime.Value;
            Cam.m_CamPara.Gain = iIn_Gain.Value;

        }
        public void ShowCamParaToUI()
        {
            try
            {
                sld_ExpTime.Value = Convert.ToInt32(Cam.m_CamPara.ExpourseTime);
                sld_Gain.Value = Convert.ToInt32(Cam.m_CamPara.Gain);
                iIn_ExpTime.Value = Convert.ToInt32(Cam.m_CamPara.ExpourseTime);
                iIn_Gain.Value = Convert.ToInt32(Cam.m_CamPara.Gain);

                Cam.SetExpourseTime(Cam.m_CamPara.ExpourseTime);
                Cam.SetGain((float)Cam.m_CamPara.Gain);
            }
            catch
            {
                Form_Main.Instance().ShowMessage(Cam.m_CamPara.SectionName + "参数显示失败catch");
            }
        }



        #endregion

        private void btn_ROIRectangle_Add_Click(object sender, EventArgs e)
        {
            if (Cam==null||Cam.m_CamImg == null|| Cam.m_CamImg.Key== IntPtr.Zero)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                HImage img = new HImage();
                img = Cam.m_CamImg.CopyImage();
                HWC.addIconicVar(img);

                ROIRec2_CreateModel = new ROIRectangle2();
                ROIRec2_CreateModel.createRectangle2(Cam.ImgWidth / 2, Cam.ImgHeight / 2, 100, 100, 0);
                ROICont.setDrawColor("red", "green", "blue");
                ROICont.setROIShape(ROIRec2_CreateModel);
                ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                ROICont.setROIMode(ROIController.MODE_ROI_POS);
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("创建模板区域错误catch！");
            }

        }

        private void btn_ROIRectangle_Dec_Click(object sender, EventArgs e)
        {
            if (Cam.m_CamImg == null)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                HImage img = new HImage();
                img = Cam.m_CamImg.CopyImage();
                HWC.addIconicVar(img);

                ROIRec2_CreateModel = new ROIRectangle2();
                ROIRec2_CreateModel.createRectangle2(Cam.ImgWidth / 2, Cam.ImgHeight / 2, 100, 100, 0);
                ROICont.setDrawColor("red", "green", "blue");
                ROICont.setROIShape(ROIRec2_CreateModel);
                ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                ROICont.setROIMode(ROIController.MODE_ROI_NEG);
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("创建模板区域错误catch！");
            }
        }

        private void btn_ROICircle_Add_Click(object sender, EventArgs e)
        {
            if (Cam.m_CamImg == null)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                HImage img = Cam.m_CamImg.CopyImage();
                HWC.addIconicVar(img);

                ROICir_CreateModel = new ROICircle();
                ROICir_CreateModel.createCircle(Cam.ImgWidth / 2, Cam.ImgHeight / 2, 100);
                ROICont.setDrawColor("red", "green", "blue");
                ROICont.setROIShape(ROICir_CreateModel);
                ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                ROICont.setROIMode(ROIController.MODE_ROI_POS);
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("相机创建模板区域错误catch！");
            }
        }

        private void btn_ROICircle_Dec_Click(object sender, EventArgs e)
        {
            if (Cam.m_CamImg == null)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                HImage img = Cam.m_CamImg.CopyImage();
                HWC.addIconicVar(img);

                ROICir_CreateModel = new ROICircle();
                ROICir_CreateModel.createCircle(Cam.ImgWidth / 2, Cam.ImgHeight / 2, 100);
                ROICont.setDrawColor("red", "green", "blue");
                ROICont.setROIShape(ROICir_CreateModel);
                ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                ROICont.setROIMode(ROIController.MODE_ROI_NEG);
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("创建模板区域错误catch！");
            }
        }

        private void btn_Pick_CreateModel_Click(object sender, EventArgs e)
        {
            try
            {
                //获取 绘制模板区域
                HRegion ModelReg = new HRegion();
                bool genROI = ROICont.defineModelROI();
                if (!genROI)
                {
                    Form_Main.Instance().ShowMessage("请先绘制ROI！");
                    return;
                }
                ModelReg = ROICont.getModelRegion();
                //获取参数
                //this.GetAllParaFromUI();
                this.GetModelMatchParaFromUI();
                HTuple CurRow, CurCol;   //创建出来的轮廓 ，仿射变换以后的位置
                HXLDCont CurModelCont;
                bool bRet = ShModMatch.CreateShapeModel(Cam.m_CamImg, ModelReg, out CurModelCont, out CurRow, out CurCol);
                if (bRet == false)
                {
                    Form_Main.Instance().ShowMessage("创建模板失败！");
                    return;
                }
                //创建的时候设置 StandRow 和 StandCol 的值
                ShModMatch.OriginalRow = CurRow[0].D;
                ShModMatch.OriginalCol = CurCol[0].D;
                ShModMatch.StandRow = CurRow[0].D;
                ShModMatch.StandCol = CurCol[0].D;

                //===== 2026-11-26 新增：模板创建成功即标记就绪 =====
                //不标记的话，点"保存"时 WriteShapeModel 会直接跳过（避免覆盖成空模型），模板永远存不下来
                ModelLoaded = true;


                HW.SetLineStyle(new HTuple());
                HImage img = Cam.m_CamImg.CopyImage();
                HWC.addIconicVar(img);
                HWC.repaint();
                //显示模板ROI区域
                HW.SetColor("red");
                HW.DispObj(ModelReg);
                //显示 绘制区域得到的模板中心
                HW.SetColor("green");
                HW.SetDraw("margin");
                //显示 模板轮廓
                HW.DispObj(CurModelCont);
                //显示中心的十字标记
                HW.SetColor("red");
                HW.DispCross(CurRow[0].D, CurCol[0].D, 50, 0);       //ROI中心的十字为红色
                //HW.SetColor("green");
                //HW.DispCross(CurRowEx[0].D, CurColEx[0].D, 50, 0);   //模板中心的十字为绿色
                //显示ROI中心 和 模板中心的位置
                HW.SetColor("red");
                HW.SetTposition(10, 10);
                HW.WriteString("ROI中心：" + "  X:" + CurCol[0].D.ToString("0.000") + "   Y:" + CurRow[0].D.ToString("0.000") + "   ");
                //HW.SetTposition(100, 10);
                //HW.WriteString("模板中心：" + "   RowEx:" + CurRowEx[0].D.ToString("0.000") + "   " + "ColumnEx:" + CurColEx[0].D.ToString("0.000"));

            }
            catch
            {
                Form_Main.Instance().ShowMessage("创建模板失败catch！");
            }
        }

        private void btn_Pick_FindModel_Click(object sender, EventArgs e)
        {
            try
            {
                if (Cam.m_CamImg.Key == IntPtr.Zero)
                {
                    Form_Main.Instance().ShowMessage("图像为空!");
                    return;
                }

                double times = 0;
                double RowCheck = 0, ColumnCheck = 0, AngleCheck = 0, Score = 0;
                HTuple ht_RowCheck = 0, ht_ColumnCheck = 0, ht_AngleCheck = 0, ht_Score = 0;
                HXLDCont ModelFindCont = new HXLDCont();
                ModelFindCont.GenEmptyObj();

                HImage Img = Cam.m_CamImg.CopyImage();  //CopyImg,激活halcon的内存、、、

                HRegion roi = new HRegion();
                //roi.GenRectangle1(0.0, 0.0, Cam.ImgHeight - 1, Cam.ImgWidth - 1);
                //ShModMatch.m_SearchROI = roi;
                roi.GenRectangle2(Cam.ImgHeight/2, Cam.ImgWidth/2, 0,Cam.ImgHeight - 1, Cam.ImgWidth - 1);
                ROIRec2_SearchModel.createRectangle2(Cam.ImgWidth / 2, Cam.ImgHeight / 2, Cam.ImgWidth/2, Cam.ImgHeight/2, 0);
                ShModMatch.m_SearchRec2 = ROIRec2_SearchModel.getROIData(); ;
                //ShModMatch.m_SearchRec2 = ROIRec2_SearchModel.getModelData();
                GetModelMatchParaFromUI();  //然后获取ROI
                bool bRet = false;
                if (ShModMatch.m_nFindNum == 1)   //查找单个产品
                {
                    bRet = ShModMatch.FindShapeModel(Img, ref RowCheck, ref ColumnCheck, ref AngleCheck, ref Score, ref ModelFindCont, ref times);
                }
                if (bRet == false)
                {
                    HW.ClearWindow();
                    HW.SetLineStyle(new HTuple());
                    HW.DispObj(Cam.m_CamImg);//显示图像
                    HW.SetColor("red");
                    HW.SetDraw("margin");
                    HW.DispObj(ShModMatch.m_SearchROI);
                    Form_Main.Instance().ShowMessage("模板定位NG！");
                    return;
                }
                if (ShModMatch.m_nFindNum == 1)
                {
                    //直接更新界面
                    HW.ClearWindow();
                    HW.SetLineStyle(new HTuple());
                    HW.DispObj(Cam.m_CamImg);//显示图像
                    HW.SetColor("red");
                    HW.SetDraw("margin");
                    HW.DispObj(ShModMatch.m_SearchROI);
                    HW.SetColor("green");
                    HW.DispObj(ModelFindCont);
                    HW.SetColor("red");
                    HW.SetTposition(10, 10);
                    HW.WriteString("  X:" + ColumnCheck.ToString("#0.000") + "   " + "Y:" + RowCheck.ToString("#0.000"));
                    HW.SetTposition(110, 10);
                    HW.WriteString("  Angle:" + (AngleCheck * 180 / Math.PI).ToString("#0.000") + "度");
                    HW.SetTposition(210, 10);
                    HW.WriteString("  Score:" + Score.ToString("#0.00"));
                    HW.SetTposition(310, 10);
                    HW.WriteString("  Time:" + String.Format("{0,4:F1}", times) + "ms");
                    HW.DispCross(RowCheck, ColumnCheck, 50, 0);
                }

            }
            catch
            {
                Form_Main.Instance().ShowMessage("查找模板失败catch！");
            }
        }

        private void btn_SearchReg_Click(object sender, EventArgs e)
        {
            if (Cam.m_CamImg.Key == IntPtr.Zero)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                //绘制搜索区域，可以先将窗口 清空
                HWC.resetAll();
                HWC.repaint();

                HImage img = Cam.m_CamImg.CopyImage();
                HWC.addIconicVar(img);
                HTuple ht = ROIRec2_SearchModel.getROIData();
                if (ht[0].D != 0.0 && ht[1].D != 0.0 && ht[3].D != 0.0 && ht[4].D != 0.0)
                {
                    double imgX = (ht[1].D + ht[3].D) / 2;
                    double imgY = (ht[0].D + ht[2].D) / 2;
                    ROICont.setDrawColor("red", "green", "blue");
                    ROICont.setROIShape(ROIRec2_SearchModel);
                    ROICont.mouseDownAction(imgX, imgY);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                }
                else
                {
                    ROIRec2_SearchModel.createRectangle2(Cam.ImgWidth / 2, Cam.ImgHeight/ 2, 100, 100, 0);
                    ROICont.setDrawColor("red", "green", "blue");
                    ROICont.setROIShape(ROIRec2_SearchModel);
                    ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                }
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("相机 搜索区域绘制错误catch！");
            }
        }

        #region 模板读写（2026-11-26 新增）
        //原来这一页从头到尾没有 ReadShapeModel/WriteShapeModel，模板只存在于内存里：
        //  ① 换吸头后模板还是上一支的；② 重启后模板没了，自动标定第一步就"模板匹配失败"。
        //现在按吸头分开存： CalibrateParaFileFolder\ShapeModel\<StationMessage>.shm
        private string GetShapeModelPath()
        {
            string folder = Path.Combine(Machine.CalibrateParaFileFolder, "ShapeModel");
            return Path.Combine(folder, RotatePara.StationMessage + ".shm");
        }

        /// <summary>读取当前吸头的模板（切换吸头后调用）</summary>
        public void GetShapeModel()
        {
            ModelLoaded = false;
            try
            {
                if (RotatePara == null) return;
                string modelPath = GetShapeModelPath();
                if (!File.Exists(modelPath))
                {
                    Form_Main.Instance().UpdateProductLog($"【{RotatePara.RemarkString} {RotatePara.StationMessage}】还没有模板，请先拍照并创建模板");
                    return;
                }
                ShModMatch.m_ShapeModel.ReadShapeModel(modelPath);
                ModelLoaded = true;
            }
            catch (Exception ex)
            {
                ModelLoaded = false;
                Logger.GetInstance().Error("旋转中心模板读取失败", ex);
            }
        }

        /// <summary>保存当前吸头的模板（点"保存"时调用）</summary>
        public void WriteShapeModel()
        {
            try
            {
                if (RotatePara == null || ShModMatch == null || ShModMatch.m_ShapeModel == null) return;
                if (!ModelLoaded) return;   //没建过模板就不写，避免把空模型覆盖到文件里
                string folder = Path.Combine(Machine.CalibrateParaFileFolder, "ShapeModel");
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }
                //WriteShapeModel 内部会自己补 .shm，这里不要带后缀
                string modelPath = Path.Combine(folder, RotatePara.StationMessage);
                ShModMatch.m_ShapeModel.WriteShapeModel(modelPath);
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("旋转中心模板保存失败", ex);
            }
        }
        #endregion

        private void Bt_SavePara_Click(object sender, EventArgs e)
        {
            if (CPath.ProductName == "")
            {
                Form_Main.Instance().ShowMessage("产品为空，无法保存");
                return;
            }
            bool ret = true;
            try
            {
                GetGridParaFromUI();
                //===== 2026-11-26 新增：文件夹不存在时先建，否则首次保存一定失败 =====
                if (!Directory.Exists(CPath.RoateParaFilePath))
                {
                    Directory.CreateDirectory(CPath.RoateParaFilePath);
                }
                string path = "";
                for (int i = 0; i < RotateParaArry.Length; i++)
                {
            
                    path = CPath.RoateParaFilePath;
                    if (!MotPara.WriteRCenterPara(path, RotateParaArry[i]))
                    {
                        ret = false;
                    }
                }
                if (!ret)
                {
                    Form_Main.Instance().ShowMessage("参数保存失败");
                    return;
                }
                //===== 2026-11-26 新增：模板一起存盘 =====
                //原来只存 C_RotateCenter 参数，模板从不落盘，重启后自动标定必然"模板匹配失败"。
                //模板按吸头分开存：ShapeModel\<StationMessage>.shm（与九点标定同一套路径规则）
                WriteShapeModel();
                C_MessageBoxTimeOut.Show("参数保存成功", "提示", 600);
            }
            catch (Exception ex)
            {
                Form_Main.Instance().ShowMessage("参数保存失败");
            }
        }


        /// <summary>安全取单元格数值：空单元格/非法文本一律按 0 处理（2026-11-26 新增）</summary>
        private double GetCellDouble(DataGridViewRow row, int col)
        {
            try
            {
                object v = row.Cells[col].Value;
                if (v == null) return 0;
                double d;
                return double.TryParse(Convert.ToString(v), out d) ? d : 0;
            }
            catch { return 0; }
        }

        public void GetGridParaFromUI()
        {
            //===== 2026-11-26 修改：行数取"参数数组"与"表格行"的较小值；单元格空值不再抛异常 =====
            //【修改前原文】直接 Convert.ToDouble(Cells[x].Value)，只要有一格空着整页保存就失败
            int count = Math.Min(RotateParaArry.Length, dgw_RRotateCenter.Rows.Count);
            for (int i = 0; i < count; i++)
            {
                DataGridViewRow row = dgw_RRotateCenter.Rows[i];
                RotateParaArry[i].RPhototX = GetCellDouble(row, 2);
                RotateParaArry[i].RPhototY = GetCellDouble(row, 3);
                RotateParaArry[i].RPhototZ = GetCellDouble(row, 4);

                RotateParaArry[i].RRotateCenterX = GetCellDouble(row, 5);
                RotateParaArry[i].RRotateCenterY = GetCellDouble(row, 6);

                RotateParaArry[i].RCenterX = GetCellDouble(row, 7);
                RotateParaArry[i].RCenterY = GetCellDouble(row, 8);
            }
        }

        public void ShowGridParaToUI()
        {
            //===== 2026-11-26 修改：行数取较小值，避免 6 个参数/3 行表格互相越界 =====
            int count = Math.Min(RotateParaArry.Length, dgw_RRotateCenter.Rows.Count);
            for (int i = 0; i < count; i++)
            {
                dgw_RRotateCenter.Rows[i].Cells[2].Value = RotateParaArry[i].RPhototX;
                dgw_RRotateCenter.Rows[i].Cells[3].Value = RotateParaArry[i].RPhototY;
                dgw_RRotateCenter.Rows[i].Cells[4].Value = RotateParaArry[i].RPhototZ;

                dgw_RRotateCenter.Rows[i].Cells[5].Value = RotateParaArry[i].RRotateCenterX;
                dgw_RRotateCenter.Rows[i].Cells[6].Value = RotateParaArry[i].RRotateCenterY;

                dgw_RRotateCenter.Rows[i].Cells[7].Value = RotateParaArry[i].RCenterX;
                dgw_RRotateCenter.Rows[i].Cells[8].Value = RotateParaArry[i].RCenterY;
            }
        }
    
        public void ShowAllVisionParaToUI()
        {
            //ShowCamParaToUI();
            //ShowModelMatchParaToUI();
            //ShowMetroCirclePara();
        }


        public void ShowAllVisionParaToUI(C_RotateCenter[] npointParas_arry)
        {
            RotateParaArry = npointParas_arry;
            //ShowCamParaToUI();
            //ShowModelMatchParaToUI();
            //ShowMetroCirclePara();
            ShowGridParaToUI();
        }
       

        #region 旋转中心确定

        public delegate void UpdateBtnColor();

        public void UIUpdateBtnColor()
        {
            if (InvokeRequired)
            {
                BeginInvoke(new UpdateBtnColor(UIUpdateBtnColor), new object[] { });
                return;
            }
            Bt_RRotateCenter.BackColor = Color.DarkSalmon;
            //===== 2026-11-26 新增：标定结束后恢复吸头下拉（标定过程中锁定，避免中途换吸头写错参数）=====
            cob_RAxisSelect.Enabled = true;
        }

        public void UIUpdateImagePos(int index, double imagex, double imagey)
        {

            if (InvokeRequired)
            {
                BeginInvoke(new UpDataToDagrid(UIUpdateImagePos), new object[] { index, imagex, imagey });
                return;
            }
            dgw_RRotateCenter.Rows[index].Cells[5].Value = imagex;
            dgw_RRotateCenter.Rows[index].Cells[6].Value = imagey;

        }

        //线程处理
        Thread CalculateRotateCenThread;                //线程：计算旋转中心  
        int R1CalRotCenStep = 0;                        //线程：步数
        int R1CalRotCnt = 0;                            //旋转次数
        //===== 2026-11-26 新增：旋转节拍提成常量（20° × 18 次 = 一圈；电爪单位 deg，0.1°/字）=====
        private const double RotateCenterStepDeg = 20;  //每次旋转角度
        private const int RotateCenterTimes = 18;       //旋转次数
        bool R1CalRotCenDo = false;                     //标志位：计算旋转中心
        double[] R1CalRotCenResX = new double[120];     //计算吸嘴中心时，用到的菲林片中心匹配数据（中间数据）
        double[] R1CalRotCenResY = new double[120];
        List<ImagePoint> singleFeature = new List<ImagePoint>();
        private void Bt_RRotateCenter_Click(object sender, EventArgs e)
        {
            //===== 2026-11-26 新增：启动前自检 =====

            if (!R1CalRotCenDo)
            {
                if (CurCfg == null || Rotor == null)
                {
                    Form_Main.Instance().ShowMessage("请先在左上角选择要标定的吸头！");
                    return;
                }
                if (Cam == null || !Cam.m_IsOpen)
                {
                    Form_Main.Instance().ShowMessage("相机未连接，无法标定！");
                    return;
                }
                if (!ModelLoaded)
                {
                    Form_Main.Instance().ShowMessage($"【{CurCfg.DisplayName}】还没有模板，请先拍照、创建模板并保存！");
                    return;
                }
                if (RotatePara == null)
                {
                    Form_Main.Instance().ShowMessage("当前吸头没有参数对象，无法标定！");
                    return;
                }
                GetModelMatchParaFromUI();
            }

            if (R1CalRotCenDo)
            {

                if (MessageBox.Show("确定结束标定吗!", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1) == DialogResult.Cancel)
                {
                    return;
                }
                R1CalRotCenDo = false;
                R1CalRotCenStep = 0;
                Bt_RRotateCenter.BackColor = Color.DarkSalmon;
                //===== 2026-11-26 新增：手动结束后恢复吸头下拉 =====
                cob_RAxisSelect.Enabled = true;
            }
            else
            {
                if (MessageBox.Show("确定计算吗!", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1) == DialogResult.Cancel)
                {
                    return;
                }
                R1CalRotCenResX = Enumerable.Repeat(0.0, 120).ToArray();
                R1CalRotCenResY = Enumerable.Repeat(0.0, 120).ToArray();
                singleFeature.Clear();
                R1CalRotCenDo = true;   //标志位
                R1CalRotCenStep = 0;
                Bt_RRotateCenter.BackColor = Color.Red;
                //===== 2026-11-26 新增：标定过程中锁住吸头下拉，避免中途切换把结果写进别的吸头 =====
                cob_RAxisSelect.Enabled = false;
                CalculateRotateCenThread = new Thread(RotateCenterFuntion);
                CalculateRotateCenThread.Priority = ThreadPriority.Normal;
                CalculateRotateCenThread.IsBackground = true;
                CalculateRotateCenThread.Start();

            }
   
        }
        //吸嘴1：计算旋转中心线程
        public void RotateCenterFuntion()
        {
            //===== 2026-11-26 新增：单步等待看门狗 =====
            //原来每一步都是"死等状态位"，只要有一个状态不到位（电爪没回零、相机不出图），
            //线程就永远卡在那一步，界面也看不出卡在哪。这里超过 30s 直接退出并提示。
            const int WaitTimeoutMs = 30000;
            int lastStep = -1;
            int stepTick = Environment.TickCount;

            while (R1CalRotCenDo == true)
            {
                if (R1CalRotCenStep != lastStep)
                {
                    lastStep = R1CalRotCenStep;
                    stepTick = Environment.TickCount;
                }
                else if (Environment.TickCount - stepTick > WaitTimeoutMs)
                {
                    R1CalRotCenDo = false;
                    R1CalRotCenStep = 0;
                    R1CalRotCnt = 0;
                    this.UIUpdateBtnColor();
                    MessageBox.Show($"标定超时：第 {lastStep} 步等待超过 {WaitTimeoutMs / 1000}s，请检查旋转轴/电爪状态和相机出图！",
                        "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                    break;
                }

                switch (R1CalRotCenStep)
                {
                    case 0:
                        {
                            //===== 2026-11-26 修改：RAsix.m_bNormalStop → Rotor.NormalStop =====
                            if (Rotor != null && Rotor.NormalStop)
                            {
                                System.Threading.Thread.Sleep(100);
                                R1CalRotCenStep++;
                            }
                        }
                        break;
                    case 1:
                        {
                            if (Rotor != null && Rotor.NormalStop)
                            {
                                //旋转次数
                                R1CalRotCnt = 0;
                                //===== 2026-11-26 修改：旋转到 0 位置（电爪就是 0°，R 轴就是 0 位）=====
                                //【修改前原文】this.RAsix.MoveAbsPosBaseAuto(0);
                                Rotor.MoveAbs(0);
                                //相机 软触发
                                Cam.SetTrigerMode(1);

                                System.Threading.Thread.Sleep(100);
                                R1CalRotCenStep++;
                            }
                        }
                        break;
                    case 2:   //拍照   
                        {
                            //===== 2026-11-26 修改：到位判断改走 IRotator =====
                            //【修改前原文】if (RAsix.m_bNormalStop && RAsix.m_bStop && RAsix.m_bInTarPos)
                            if (Rotor != null && Rotor.NormalStop && Rotor.IsStop && Rotor.InTargetPos)
                            {
                                System.Threading.Thread.Sleep(300);
                                //清除 采图完成标志位
                                Cam.m_bGetImgFinish = false;
                                Cam.SoftTrigger();
                                R1CalRotCenStep++;
                            }
                        }
                        break;
                    case 3:   //计算
                        {
                            if (Cam.m_bGetImgFinish)
                            {
                                Cam.m_bGetImgFinish = false;
                                bool bRes = TipRotateCenterInspect();
                                if (bRes == true)
                                {
                                    R1CalRotCenStep = 5;
                                }
                                else
                                {
                                    R1CalRotCenDo = false;
                                    R1CalRotCenStep = 0;
                                    R1CalRotCnt = 0;
                                    this.UIUpdateBtnColor();
                                    MessageBox.Show("模板匹配失败!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                                }
                            }
                        }
                        break;
                    case 5:
                        {
                            if (true)
                            {
                                R1CalRotCnt = R1CalRotCnt + 1;
                                R1CalRotCenStep++;
                            }
                        }
                        break;
                    case 6:
                        {
                            Form_Main.Instance().UpdateProductLog("旋转计数： " + R1CalRotCnt.ToString());
                            //===== 2026-11-26 修改：步距/次数提成常量，并改走 IRotator =====
                            //【修改前原文】dNowPosDeg = this.RAsix.GetCurrentPos(); this.RAsix.MoveAbsPosBaseAuto(dNowPosDeg - 20);
                            if (R1CalRotCnt >= RotateCenterTimes)
                            {
                                R1CalRotCenStep++;
                            }
                            else
                            {
                                //旋转（电爪按"当前角度 + 增量"走绝对，R 轴直接走绝对）
                                double dNowPosDeg = Rotor.CurrentPos;
                                Rotor.MoveAbs(dNowPosDeg - RotateCenterStepDeg);

                                System.Threading.Thread.Sleep(200);
                                R1CalRotCenStep = 2;
                            }
                        }
                        break;
                    case 7:           // 通过拟合圆，计算旋转中心
                        {
                            //方法1
                            double ImgX, ImgY;
                            bool bRes = this.Fitcircle(out ImgX, out ImgY);
                            //swj 新增
                            ImagePoint fun1Center = new ImagePoint(ImgX, ImgY);
                            //方法2
                            var calibrator = new RotationCenterCalibrator();
                            // 单个特征点求解

                            //方法1求解旋转中心的误差
                            Fun1Error = calibrator.CalculateCircleFitError(fun1Center, singleFeature);
                            //方法2求解旋转中心以及旋转中心的误差
                            var center1 = calibrator.SolveSingleFeature(singleFeature);
                            RotateX = center1.X;
                            RotateY = center1.Y;

                            Fun2Error =  calibrator.CalculateCircleFitError(center1, singleFeature);

                            if (bRes == true)
                            {
                                //===== 2026-11-26 修改：拟合出来的圆心是"旋转中心"，要写 RRotateCenterX/Y =====
                                //【修改前原文】RotatePara.RCenterX = ImgX;  RotatePara.RCenterY = ImgY;
                                //  原来写进了"吸头中心"字段，而表格 Cells[5]/[6] 是"旋转中心"列，
                                //  内存里的语义和界面/存盘（GetGridParaFromUI 用表格回填）不一致。
                                //  吸头中心(RCenterX/Y)由"圆定位测试 + 写入吸头中心"按钮单独给。
                                RotatePara.RRotateCenterX = ImgX;
                                RotatePara.RRotateCenterY = ImgY;
                                TipRotateCenterRes();  //swj 显示结果
                                UIUpdateImagePos(ParaIndex, RotatePara.RRotateCenterX, RotatePara.RRotateCenterY);//更新UI数据
                                R1CalRotCenStep++;
                            }
                            else
                            {
                                R1CalRotCenDo = false;
                                R1CalRotCenStep = 0;
                                R1CalRotCnt = 0;
                                this.UIUpdateBtnColor();
                                MessageBox.Show("计算吸嘴旋转中心失败!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                            }
                        }
                        break;
                    case 8:
                        {
                            R1CalRotCnt = 0;
                            R1CalRotCenStep = 0;
                            R1CalRotCenDo = false;
                            //===== 2026-11-26 修改：R 轴回零改走 IRotator（电爪回 0°）=====
                            //【修改前原文】this.RAsix.MoveAbsPosBaseAuto(0);
                            if (Rotor != null) Rotor.MoveAbs(0);
                            //UI更新数据
                            this.UIUpdateBtnColor();
                            MessageBox.Show("计算吸嘴旋转中心完成!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                        }
                        break;
                    default:
                        break;
                }
                Thread.Sleep(10);
            }
        }

        public bool TipRotateCenterRes()
        {
            try
            {
                if (true)
                {
                    //直接更新界面 
                    HW.DispObj(Cam.m_CamImg);//显示图像
                    HW.SetColor("red");
                    HW.SetDraw("fill");
                    HW.SetTposition(50, 10);
                    HW.WriteString($"方法1:中心X:{RotatePara.RRotateCenterX.ToString("0.00")} 中心Y:{RotatePara.RRotateCenterY.ToString("0.00")};Error:{Fun1Error.ToString("0.00")}");
                    HW.SetTposition(150, 10);
                    HW.WriteString($"方法2:中心X:{RotateX.ToString("0.00")} 中心Y:{RotateY.ToString("0.00")};Error:{Fun2Error.ToString("0.00")}");
                    HW.DispObj(Cam.m_CamImg);//显示图像
                    return true;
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



        //吸嘴1：求解旋转中心的过程中，进行模板匹配
        public bool TipRotateCenterInspect()
        {
            try
            {
                bool bRes = false;
                double times = 0;
                double RowCheck = 0, ColumnCheck = 0, AngleCheck = 0, Score = 0;
                HXLDCont ModelRegionTrans = new HXLDCont();
                HRegion roi = new HRegion();
                roi.GenRectangle1(0.0, 0.0, Cam.ImgHeight - 1, Cam.ImgWidth - 1);
                ShModMatch.m_SearchROI = roi;

                Cam.m_CamImg=Cam.m_BeforeImg.CopyImage();
                bRes = ShModMatch.FindShapeModel(Cam.m_CamImg, ShModMatch.m_SearchROI, ref RowCheck, ref ColumnCheck, ref AngleCheck, ref Score, ref ModelRegionTrans, ref times);

                if (bRes == true)
                {
                    R1CalRotCenResX[R1CalRotCnt] = ColumnCheck;
                    R1CalRotCenResY[R1CalRotCnt] = RowCheck;
                    //根据数学的方式获取求解旋转中心
                    ImagePoint CentData = new ImagePoint(ColumnCheck, RowCheck);
                    singleFeature.Add(CentData);
                    //直接更新界面 
                    HW.DispObj(Cam.m_CamImg);//显示图像
                    HW.SetColor("red");
                    HW.SetDraw("fill");
                    HW.DispObj(ModelRegionTrans);    //显示轮廓

                    HW.SetTposition(50, 10);
                    HW.WriteString("ImgX:" + ColumnCheck.ToString("#0.000") + "   " + "ImgY:" + RowCheck.ToString("#0.000"));
                    HW.SetTposition(150, 10);
                    HW.WriteString("Angle:" + (AngleCheck * 180 / Math.PI).ToString("#0.00") + "    " + "Score:" + Score.ToString("#0.00") + "     Time:" + String.Format("{0,4:F1}", times) + "ms");
                    //显示 十字标记
                    for (int i = 0; i <= R1CalRotCnt; i++)
                    {
                        HW.SetLineWidth(1);
                        HW.DispCross(R1CalRotCenResY[i], R1CalRotCenResX[i], 50, 0);
                    }
                    return true;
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

        //吸嘴1：拟合圆中心
        public bool Fitcircle(out double ImgX, out double ImgY)
        {
            bool bRst = false;
            double Radius = 0.0;
            HW.SetDraw("margin");
            HW.SetColor("red");
            HW.SetTposition(250, 10);
           // CamHW.WriteString("上一次 CenterImgX:" + m_TipCenPara.CenterImgX.ToString("#0.000") + "    " + "CenterImgY:" + m_TipCenPara.CenterImgY.ToString("#0.000"));

            bRst = FitCircle(R1CalRotCenResX, R1CalRotCenResY, out ImgX, out ImgY, out Radius);
            if (bRst == true)
            {
                //开始标定旋转中心的时候，已经记录过此值了

                // m_TipCenPara.CenterImgX = ImgX;
                // m_TipCenPara.CenterImgY = ImgY;

                //显示旋转中心标记
                HW.SetDraw("margin");
                HW.SetColor("red");
                HW.SetLineWidth(1);
                HW.DispCircle(ImgY, ImgX, Radius);
                HW.DispCross(ImgY, ImgX, 50, 0);
                HW.SetTposition(350, 10);
                HW.WriteString("当前 CenterImgX:" + ImgX.ToString("#0.000") + "    " + "CenterImgY:" + ImgY.ToString("#0.000"));
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool FitCircle(double[] X, double[] Y, out double RcX, out double RcY, out double R)
        {
            try
            {
                HTuple hTuple = new HTuple();
                HTuple hTuple2 = new HTuple();
                int num = 0;
                for (num = 0; num < X.Length; num++)
                {
                    if ((X[num] > 0.0) & (Y[num] > 0.0))
                    {
                        hTuple2[num] = ((HTuple)X[num]);
                        hTuple[num] = ((HTuple)Y[num]);
                    }
                }
                HObject contour;
                HOperatorSet.GenContourPolygonXld(out contour, hTuple, hTuple2);
                HTuple row, column, radius, StartPhi, EndPhi, pointOrder;
                HOperatorSet.FitCircleContourXld(contour, "algebraic", -1, 0, 0, 3, 2, out row, out column, out radius, out StartPhi, out EndPhi, out pointOrder);
                RcY = row;
                RcX = column;
                R = radius;

                contour.Dispose();
                return true;
            }
            catch
            {
                RcY = -1.0;
                RcX = -1.0;
                R = -1.0;
                return false;
            }
        }

        #endregion

        private void bt_UpdatePos_Click(object sender, EventArgs e)
        {
            try
            {
                Int32 selectedRowCount = dgw_RRotateCenter.Rows.GetRowCount(DataGridViewElementStates.Selected);
                if (selectedRowCount != 1)
                {
                    Form_Main.Instance().ShowMessage("请选中要更新的1行数据行！");
                    return;
                }
                //===== 2026-11-26 修改：轴没取到时明确提示，原来 NRE 被空 catch 吞掉 =====
                if (AxisX == null || AxisY == null || AxisZ == null)
                {
                    Form_Main.Instance().ShowMessage("轴未就绪（请先选择吸头）！");
                    return;
                }
                if (dgw_RRotateCenter.SelectedRows[0].Index >= 0)
                {
                    int index = dgw_RRotateCenter.SelectedRows[0].Index;
                    double PhotoX = 0;
                    double PhotoY = 0;
                    double PhotoZ = 0;
                    PhotoX = Math.Round(AxisX.GetCurrentPos(), 3);
                    PhotoY = Math.Round(AxisY.GetCurrentPos(), 3);
                    PhotoZ = Math.Round(AxisZ.GetCurrentPos(), 3);

                    if (MessageBox.Show($"需要更新{AxisX.m_strName}轴坐标{PhotoX}；{AxisY.m_strName}轴坐标{PhotoY}；{AxisZ.m_strName}轴坐标{PhotoZ}；", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    {
                        return;
                    }
                    dgw_RRotateCenter.Rows[index].Cells[2].Value = PhotoX;
                    dgw_RRotateCenter.Rows[index].Cells[3].Value = PhotoY;
                    dgw_RRotateCenter.Rows[index].Cells[4].Value = PhotoZ;
                    
                }
                else
                {
                }
                
            }
            catch (Exception ex)
            {
                
            }
            
        }

    
      
        /// <summary>取表格当前行的拍照位（X/Y/Z 列 2/3/4），2026-11-26 新增</summary>
        private bool TryGetRowPhotoPos(out double x, out double y, out double z)
        {
            x = 0; y = 0; z = 0;
            int row = GetCurrentRowIndex();
            if (row < 0 || row >= dgw_RRotateCenter.Rows.Count) return false;
            x = GetCellDouble(dgw_RRotateCenter.Rows[row], 2);
            y = GetCellDouble(dgw_RRotateCenter.Rows[row], 3);
            z = GetCellDouble(dgw_RRotateCenter.Rows[row], 4);
            return true;
        }

        private void Bt_Tip1PhotPos_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Logic.CheckZforXYSafeMove())
                {
                    Form_Main.Instance().ShowMessage("Z轴不在安全位置,不允许移动！");
                    return;
                }
                //===== 2026-11-26 修改：拍照位取"表格当前行"，不再固定用下拉那支吸头的参数 =====
                if (AxisX == null || AxisY == null)
                {
                    Form_Main.Instance().ShowMessage("轴未就绪（请先选择吸头）！");
                    return;
                }
                double photoX, photoY, photoZ;
                if (!TryGetRowPhotoPos(out photoX, out photoY, out photoZ))
                {
                    Form_Main.Instance().ShowMessage("没有可用的拍照位数据！");
                    return;
                }
                 int row = GetCurrentRowIndex();

                if (row != ParaIndex)
                {
                    Form_Main.Instance().ShowMessage("请选择合适的吸头！");
                    return;
                }


                if (MessageBox.Show(Form_Main.Instance(), $"移动到拍照位 X:{photoX:0.000} Y:{photoY:0.000}？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
                {
                    return;
                }

                AxisX.MoveAbsPosBaseManual(photoX);
                AxisY.MoveAbsPosBaseManual(photoY);
            }
            catch (Exception ex)
            {
                Form_Main.Instance().ShowMessage("移动到拍照位失败catch：" + ex.Message);
            }
        }
        private void GetMetroCirclePara()
        {
            MetroCircle.ht_InCirclePara = ROICirLocate_DrawCircle.getROIData();

            MetroCircle.m_Height = din_半高_圆定位.Value;
            MetroCircle.m_Width = din_半宽_圆定位.Value;
            MetroCircle.m_dThrdVal = din_阈值_圆定位.Value;
            MetroCircle.m_MeasureNum = din_点数_圆定位.Value;
            if (cbx_测试方向_圆定位.SelectedIndex == 0)
            {
                MetroCircle.m_MeasureTransition = "negative";
            }
            else if (cbx_测试方向_圆定位.SelectedIndex == 1)
            {
                MetroCircle.m_MeasureTransition = "positive";
            }
            else
            {
                MetroCircle.m_MeasureTransition = "all";
            }
            if (cbx_选择点_圆定位.SelectedIndex == 0)
            {
                MetroCircle.m_MeasureSelect = "first";
            }
            else if (cbx_选择点_圆定位.SelectedIndex == 1)
            {
                MetroCircle.m_MeasureSelect = "last";
            }
            MetroCircle.m_MinScore = din_分数_圆定位.Value;
        }
        private void btn_绘制圆_圆定位_Click(object sender, EventArgs e)
        {
            if (Cam.m_CamImg.Key == IntPtr.Zero)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                HImage img = Cam.m_CamImg.CopyImage();
                HWC.addIconicVar(img);
                HWC.repaint();

                HTuple ht = ROICirLocate_DrawCircle.getROIData();
                if (ht[0].D != 0.0 && ht[1].D != 0.0 && ht[2].D != 0.0)
                {
                    ROICont.setDrawColor("red", "green", "blue");
                    ROICont.setROIShape(ROICirLocate_DrawCircle);
                    ROICont.mouseDownAction(ht[1].D, ht[0].D);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                }
                else
                {
                    ROICirLocate_DrawCircle.createCircle(Cam.ImgWidth / 2, Cam.ImgHeight / 2, 100);
                    ROICont.setDrawColor("red", "green", "blue");
                    ROICont.setROIShape(ROICirLocate_DrawCircle);
                    ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                }
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("绘制错误catch！");
            }
        }

     
        private void btn_测试_圆定位_Click(object sender, EventArgs e)
        {
            try
            {
     
                HImage Img = Cam.m_CamImg.CopyImage();   //首先copy图像，激活halcon内存
                this.GetMetroCirclePara();               //然后获取ROI
                //通过卡尺 求模板形心
                HObject ho_CountourCircle = new HObject();
                HObject ho_CountourMetro = new HObject();
                HTuple hv_Parameter = new HTuple();
                HHomMat2D hHomMat2D = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));

                ho_CountourCircle.GenEmptyObj();
                ho_CountourMetro.GenEmptyObj();




                bool bRst = MetroCircle.FindPosBaseCircleMetro(Cam.m_CamImg, hHomMat2D, out ho_CountourCircle, out ho_CountourMetro, out hv_Parameter);

                //清除窗口
                HW.ClearWindow();
                HW.SetLineStyle(new HTuple());
                HImage img = Cam.m_CamImg.CopyImage();
                HWC.addIconicVar(img);
                //HWC.resetAll();
                HWC.repaint();

                if (bRst)
                {

                    TipCenterImageX = Math.Round(hv_Parameter[1].D, 2);
                    TipCenterImageY = Math.Round(hv_Parameter[0].D, 2);

                    //if (MetroCircle.m_ShowMetrology)  //显示卡尺
                    {
                        //显示 圆形卡尺
                        HW.SetColor("red");
                        HW.DispObj(ho_CountourMetro);
                    }
                    //显示 测得的圆形
                    HW.SetColor("green");
                    HW.SetDraw("margin");
                    //显示 圆形轮廓
                    HW.DispObj(ho_CountourCircle);
                    //显示中心的十字标记
                    HW.DispCross(hv_Parameter[0].D, hv_Parameter[1].D, 50, 0);       //显示测试的圆形中心

                    HW.SetColor("red");
                    HW.SetTposition(0, 10);
                    HW.WriteString("吸头中心：" + "   ImgX:" + hv_Parameter[1].D.ToString("0.000") + "   ImgY:" + hv_Parameter[0].D.ToString("0.000"));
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

        private void Bt_WriteTIpCenter_Click(object sender, EventArgs e)
        {
            //===== 2026-11-26 修改：写到"当前行"，原来写死第 0 行 =====
            //【修改前原文】dgw_RRotateCenter.Rows[0].Cells[7].Value = TipCenterImageX;
            int row = GetCurrentRowIndex();
            if (row < 0 || row >= dgw_RRotateCenter.Rows.Count)
            {
                Form_Main.Instance().ShowMessage("请先在表格里选中要写入的吸头行！");
                return;
            }
            dgw_RRotateCenter.Rows[row].Cells[7].Value = TipCenterImageX;
            dgw_RRotateCenter.Rows[row].Cells[8].Value = TipCenterImageY;
        }

        /// <summary>当前操作的行号：优先取表格选中行，没选中就用下拉选中的吸头（2026-11-26 新增）</summary>
        private int GetCurrentRowIndex()
        {
            if (dgw_RRotateCenter.SelectedRows.Count == 1)
            {
                return dgw_RRotateCenter.SelectedRows[0].Index;
            }
            if (dgw_RRotateCenter.CurrentRow != null && dgw_RRotateCenter.CurrentRow.Index >= 0)
            {
                return dgw_RRotateCenter.CurrentRow.Index;
            }
            return ParaIndex;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //===== 2026-11-26 修改：真空按钮/检知指示灯接当前吸头的 IO =====
            //【修改前原文】三行全是注释（引用的 Output_取料吸真空 在本机根本不存在），页面没有任何反馈
            if (CurCfg == null || !CurCfg.IsVacuumHead) return;
            if (CurCfg.VacuumOn != null) btn_吸嘴真空.BackColor = CurCfg.VacuumOn.Value ? Color.LightGreen : SystemColors.Control;
            if (CurCfg.VacuumOff != null) btn_吸嘴吹气.BackColor = CurCfg.VacuumOff.Value ? Color.LightGreen : SystemColors.Control;
            if (CurCfg.VacuumCheck != null) lab_吸嘴1真空.SymbolColor = CurCfg.VacuumCheck.Value ? Color.LightGreen : Color.Gray;
        }

        private void btn_吸嘴真空_Click(object sender, EventArgs e)
        {
            if (CurCfg == null || !CurCfg.IsVacuumHead || CurCfg.VacuumOn == null || CurCfg.VacuumOff == null)
            {
                Form_Main.Instance().ShowMessage("当前吸头是电爪，没有真空！");
                return;
            }
            if (CurCfg.VacuumOn.Value)
            {
                Logic.SetOutPutOff(CurCfg.VacuumOn);      //先断吸，再破真空
                Logic.SetOutPutOn(CurCfg.VacuumOff);
            }
            else
            {
                Logic.SetOutPutOff(CurCfg.VacuumOff);     //先断破真空，再吸
                Logic.SetOutPutOn(CurCfg.VacuumOn);
            }
        }

        private void btn_吸嘴吹气_Click(object sender, EventArgs e)
        {
            if (CurCfg == null || !CurCfg.IsVacuumHead || CurCfg.VacuumOn == null || CurCfg.VacuumOff == null)
            {
                Form_Main.Instance().ShowMessage("当前吸头是电爪，没有吹气！");
                return;
            }
            if (CurCfg.VacuumOff.Value)
            {
                Logic.SetOutPutOff(CurCfg.VacuumOff);
            }
            else
            {
                Logic.SetOutPutOff(CurCfg.VacuumOn);
                Logic.SetOutPutOn(CurCfg.VacuumOff);
            }
        }

        private void Bt_ZMoveZero_Click(object sender, EventArgs e)
        {
            if (AxisZ == null) return;
            double TaregetPos = 0;
            if (MessageBox.Show($"轴_{AxisZ.m_strName}:移动到目标：{TaregetPos} ", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            AxisZ.MoveAbsPosBaseManual(TaregetPos);
        }

        private void Bt_MoveZTarget_Click(object sender, EventArgs e)
        {
            if (AxisZ == null) return;
            double photoX, photoY, TaregetPos;
            if (!TryGetRowPhotoPos(out photoX, out photoY, out TaregetPos))
            {
                if (RotatePara == null) return;
                TaregetPos = RotatePara.RPhototZ;
            }
            if (MessageBox.Show($"轴_{AxisZ.m_strName}:移动到目标：{TaregetPos} ", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            AxisZ.MoveAbsPosBaseManual(TaregetPos);
        }

        private void cob_RAxisSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.hWindow_Final1.ClearWindow();
                if (Cam != null && Cam.m_CamImg != null)
                    Cam.m_CamImg.Dispose();

                int idx = cob_RAxisSelect.SelectedIndex;
                if (idx < 0 || _configProvider == null || idx >= _configProvider.Count) return;

                IRotateeConfig cfg = _configProvider.GetConfig(idx);
                if (cfg == null) return;

                CurCfg = cfg;
                ParaIndex = idx;
                RotatePara = cfg.Para;
                RotatePara.StationMessage = cfg.StationName;
                RotatePara.RemarkString = cfg.DisplayName;

                Cam = cfg.Camera;      //【修改前原文】// Cam = MainData.DownCam;
                AxisX = cfg.AxisX;     //【修改前原文】//AxisX = MainData.TransferX;
                AxisY = cfg.AxisY;     //【修改前原文】//AxisY = MainData.TransferY;
                AxisZ = cfg.AxisZ;     //【修改前原文】//AxisZ = MainData.LensGripZ1 / ChipTipZ2 / ProGripZ3;
                Rotor = cfg.Rotor;     //【修改前原文】//RAsix = MainData.LensGripR1 / ChipTipR2 / ProGripR3;

                //换吸头后重新读这一支的模板（原来整页没有模板读写，永远用内存里上一支的模型）
                GetShapeModel();
                ShowCameraIsConnect();
                ShowGridParaToUI();

                //电爪吸头（左外壳/右成品）没有真空，禁用真空/吹气按钮
                btn_吸嘴真空.Enabled = cfg.IsVacuumHead;
                btn_吸嘴吹气.Enabled = cfg.IsVacuumHead;
                lab_吸嘴1真空.Text = cfg.IsVacuumHead ? "真空" : "电爪";

                Form_Main.Instance().UpdateProductLog(
                    $"旋转中心：当前吸头【{cfg.DisplayName}】 拍照X/Y={AxisX.m_strName}/{AxisY.m_strName} 拍照Z={AxisZ.m_strName} 旋转={Rotor.Name} 相机={Cam.CamDBName}");
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"切换吸头异常（index={cob_RAxisSelect.SelectedIndex}）", ex);
            }
        }

   



    }
}
