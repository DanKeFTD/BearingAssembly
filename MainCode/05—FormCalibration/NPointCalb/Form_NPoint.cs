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
using System.Threading;
using MotionCardDll.YK;
using ViewWindow.Model;
//using MotionCardDll.YKSimu;

namespace AttachMachine
{
    public partial class Form_NPoint : DevComponents.DotNetBar.Metro.MetroForm
    {
        /// <summary>
        /// 定位：多模板匹配; 卡尺测量(可以不用),9点标定专用
        /// </summary>
        /// 
        public delegate void UpDataToDagrid(int index, double imagex, double imagey);
        public delegate void UpDataUI();
        public CameraHK[] CamArry;
        public C_NpointPara[] NpointParasArry;
        public C_NpointPara NpointPara;
        private CameraHK Cam;
        private int ParaIndex = -1;  //参数下标，因为传入多个相机和多个参数

        private YKAxis NpointX;
        private YKAxis NpointY;
        private YKAxis NpointZ;

        public double[] BaseHomeMat = new double[6];    //基坐标仿射矩阵

        //====检测工具
        //public C_FeedUpCheck FeedCheck = new C_FeedUpCheck();

        //======1、模板匹配 确定位置
        private ShapeModelMatch ShModMatch = new ShapeModelMatch();
        public ROIRectangle2 ROIRec2_SearchModel = new ROIRectangle2();      //产品模板匹配  搜索模板时的感兴趣区域
        public ROIRectangle2 ROIRec2_CreateModel = new ROIRectangle2();      //产品模板匹配  创建产品模板时的矩形区域
        public ROICircle ROICir_CreateModel = new ROICircle();               //产品模板匹配  创建产品模板时的圆形区域
        //======2、卡尺测量                                                                     //====圆形卡尺 确定位置
        private C_MetrologyCircle MetroCircle = new C_MetrologyCircle();
        public ROICircle ROICirLocate_DrawCircle = new ROICircle();
        //======重新设置模板中心
        public ROICircle ROICir_DrawCircle = new ROICircle();
        public ROIRectangle2 ROICir_DrawRectangle = new ROIRectangle2();
        //==========相机畸变矫正
        Caltab CamCaltab = null;
        /// <summary>
        /// 离线图像路径
        /// </summary>
        string path_AddImage = "";
        /// <summary>
        /// 加载离线图像的张数
        /// </summary>
        int int_AddImageNumber = 0;
        /// <summary>
        /// 加载离线图像集合
        /// </summary>
        List<HImage> list_AddHImage = new List<HImage>();

        //全局图像(原图)
        public HImage ho_BeforeImg = new HImage();

        private HTuple GlobalImgWidth, GlobalImgHeight;

        public HWndCtrl HWC;
        public HWindow HW;
        public ROIController ROICont;
        public Form_NPoint(CameraHK[] camera_arry, C_NpointPara[] npointParas_arry, ShapeModelMatch shapeModelMatch, C_MetrologyCircle metroCircle, Caltab caltab)
        {
            InitializeComponent();
            CamArry = camera_arry;
            NpointParasArry = npointParas_arry;
            //定位
            ShModMatch = shapeModelMatch;
            MetroCircle = metroCircle;

            CamCaltab = caltab;

            HWC = this.hWindow_Final1.viewWindow._hWndCtrl;
            HW = this.hWindow_Final1.hWindowControl.HalconWindow;
            ROICont = this.hWindow_Final1.viewWindow._roiController;

            //设置字体大小
            string strFont = HW.GetFont();
            string[] FontInfo = strFont.Split('-');
            string Font = FontInfo[1];
            dgv_NPoint.RowsDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv_NPoint.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 10);

            //ShowCameraIsConnect();
            MainData.UserLogSetForm += UseLevelSetForm;
        }


        // 注入的配置提供器（依赖抽象而非具体实现）
        private readonly NpointConfigProvider _configProvider;
        // ========== 关键修改1：新增有参构造函数（实现DI注入） ==========
        public Form_NPoint(NpointConfigProvider configProvider)
        {
            InitializeComponent();
            // 接收注入的配置提供器
            _configProvider = configProvider;
            // 初始化表格

            cob_NpointCamSelect.Items.Clear();
            for (int i = 0; i < MainData.NPointParaArry.Length; i++)
            {
                cob_NpointCamSelect.Items.Add($"{MainData.NPointParaArry[i].ReamrkString}");
            }

            HWC = this.hWindow_Final1.viewWindow._hWndCtrl;
            HW = this.hWindow_Final1.hWindowControl.HalconWindow;
            ROICont = this.hWindow_Final1.viewWindow._roiController;

            dgv_NPoint.RowsDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv_NPoint.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 10);

            MainData.UserLogSetForm += UseLevelSetForm;
        }
        // ========== 兼容WinForm无参构造（静态工厂方法推荐） ==========
        // 方式1：无参构造（默认使用默认配置提供器，兼容原有调用方式）
        public Form_NPoint() : this(new NpointConfigProvider())
        {
            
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
      
        public HWindowControl GetHWC()
        {
            return this.hWindow_Final1.hWindowControl;
        }
        /// <summary>
        /// 显示相机是否
        /// </summary>
        public void ShowCameraIsConnect()
        {
            //Cam
            //if (ParaIndex < 0)
            //    return;
            //显示相机是否连上
            if (Cam.m_nCamID >= 0)
            {
                btn_OneShot.Enabled = true;
                btn_ContinueGrap.Enabled = true;
                sld_ExpTime.Enabled = true;
                iIn_ExpTime.Enabled = true;
                sld_Gain.Enabled = true;
                iIn_Gain.Enabled = true;

                sld_ExpTime.Maximum = 80000;
                sld_ExpTime.Minimum = 15;
                iIn_ExpTime.MaxValue = 80000;
                iIn_ExpTime.MinValue = 15;

                sld_Gain.Maximum =30;
                sld_Gain.Minimum =1;
                iIn_Gain.MaxValue = 30;
                iIn_Gain.MinValue = 1;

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
            if (!Cam.m_IsOpen)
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
            if (!Cam.m_IsOpen)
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
            // catch { }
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
                            Cam.m_CamImg = ho_BeforeImg.CopyImage();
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
                string strFolderPath = Application.StartupPath + "\\Image\\" +"\\NpointImage\\"+ Cam.m_CamPara.SectionName;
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
                //Cam.m_CamPara.ExpourseTime = sld_ExpTime.Value;
                //Cam.SetExpourseTime(Cam.m_CamPara.ExpourseTime);
                NpointPara.ExpourseTime = sld_ExpTime.Value;
                Cam.SetExpourseTime(NpointPara.ExpourseTime);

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
                //Cam.m_CamPara.ExpourseTime = iIn_ExpTime.Value;
                //Cam.SetExpourseTime((float)Cam.m_CamPara.ExpourseTime);

                NpointPara.ExpourseTime = iIn_ExpTime.Value;
                Cam.SetExpourseTime((float)NpointPara.ExpourseTime);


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
                //Cam.m_CamPara.Gain = sld_Gain.Value;
                //Cam.SetGain((float)Cam.m_CamPara.Gain);
                NpointPara.Gain = sld_Gain.Value;
                Cam.SetGain((float)NpointPara.Gain);



                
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
                //Cam.m_CamPara.Gain = iIn_Gain.Value;
                //Cam.SetGain((float)Cam.m_CamPara.Gain);


                NpointPara.Gain = iIn_Gain.Value;
                Cam.SetGain((float)NpointPara.Gain);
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
            GetMetroCirclePara();

        }
        public void GetParaFromNpointPara()
        {
            //相机
            //Cam.m_CamPara.ExpourseTime = NpointPara.ExpourseTime;
           // Cam.m_CamPara.Gain = NpointPara.Gain;

            //模板
            ShModMatch.m_dAngleStart = NpointPara.m_dAngleStart;
            ShModMatch.m_dAngleExtent = NpointPara.m_dAngleExtent;
            ShModMatch.m_nContrast_High = NpointPara.m_nContrast;
            ShModMatch.m_nContrast_Low = NpointPara.m_nMinContrast;
            ShModMatch.m_nMinContrast = 10;
            ShModMatch.m_nMinSize = NpointPara.m_nMinSize;
            ShModMatch.m_nFindNum = NpointPara.m_nFindNum;
            ShModMatch.m_dMiniScore = NpointPara.m_dMiniScore;
            ShModMatch.StandRow = NpointPara.StandRow;
            ShModMatch.StandCol = NpointPara.StandCol;

            ShModMatch.m_SearchRec2[0] = NpointPara.Rec2Para.row;
            ShModMatch.m_SearchRec2[1] = NpointPara.Rec2Para.col;
            ShModMatch.m_SearchRec2[2] = NpointPara.Rec2Para.phi;
            ShModMatch.m_SearchRec2[3] = NpointPara.Rec2Para.len1;
            ShModMatch.m_SearchRec2[4] = NpointPara.Rec2Para.len2;

            //卡尺测量
            MetroCircle.m_Height = NpointPara.m_Height;
            MetroCircle.m_Width = NpointPara.m_Width;
            MetroCircle.m_dThrdVal = NpointPara.m_dThrdVal;
            MetroCircle.m_MeasureNum = NpointPara.m_MeasureNum;
            MetroCircle.m_MeasureTransition = NpointPara.m_MeasureTransition;
            MetroCircle.m_MinScore = NpointPara.m_MinScore;
            MetroCircle.m_ShowMetrology = NpointPara.m_ShowMetrology;

            MetroCircle.ht_InCirclePara[0] = NpointPara.CirPara.m_imagy;
            MetroCircle.ht_InCirclePara[1] = NpointPara.CirPara.m_imagx;
            MetroCircle.ht_InCirclePara[2] = NpointPara.CirPara.m_imagR;

        }


        public void GetShapeModel()
        {
            try
            {
                string ModelFoleder = Path.Combine(Machine.CalibrateParaFileFolder, "ShapeModel");
                string ModelPath = Path.Combine(ModelFoleder, NpointPara.StationMessage + ".shm");

              //  string ModelPath = Machine.CalibrateParaFileFolder + "\\" + "ShapeModel\\" + NpointPara.StationMessage + ".shm";
                ShModMatch.m_ShapeModel.ReadShapeModel(ModelPath);
            }
            catch (Exception ex)
            {


            }


        }
        public void ShowAllVisionParaToUI()
        {
            ShowCamParaToUI();
            ShowModelMatchParaToUI();
            ShowMetroCirclePara();
        }

        public void ShowAllVisionParaToUI(C_NpointPara[] npointParas_arry)
        {
            NpointParasArry = npointParas_arry;
            //ShowCamParaToUI();
            //ShowModelMatchParaToUI();
            //ShowMetroCirclePara();
        }
        

        public void GetModelMatchParaFromUI()
        {
            NpointPara.m_dAngleStart = din_AngleStart.Value;
            NpointPara.m_dAngleExtent = din_AngleExtent.Value;
            NpointPara.m_nContrast = iIn_Contrast.Value;
            NpointPara.m_nMinContrast = iIn_MinContrast.Value;

            NpointPara.m_nMinSize = iIn_MinSize.Value;

            NpointPara.m_nFindNum = 1;    //iIn_FindNum.Value
            NpointPara.m_dMiniScore = dIn_MiniScore.Value;

            NpointPara.Rec2Para.row = ROIRec2_SearchModel.getROIData()[0].D;
            NpointPara.Rec2Para.col = ROIRec2_SearchModel.getROIData()[1].D;
            NpointPara.Rec2Para.phi = ROIRec2_SearchModel.getROIData()[2].D;
            NpointPara.Rec2Para.len1 = ROIRec2_SearchModel.getROIData()[3].D;
            NpointPara.Rec2Para.len2 = ROIRec2_SearchModel.getROIData()[4].D;
        }
        public void ShowModelMatchParaToUI()
        {
            try
            {
                din_AngleStart.Value = ShModMatch.m_dAngleStart;
                din_AngleExtent.Value = ShModMatch.m_dAngleExtent;
                //iIn_Contrast.Value = ShModMatch.m_nContrast;
                iIn_MinContrast.Value = ShModMatch.m_nMinContrast;
                iIn_MinSize.Value = ShModMatch.m_nMinSize;

                iIn_FindNum.Value = ShModMatch.m_nFindNum;
                dIn_MiniScore.Value = ShModMatch.m_dMiniScore;

                //dIn_ClabPhotoY.Value = ShModMatch.StandRow;
                //dIn_ClabPhotoX.Value = ShModMatch.StandCol;

                double row, col, phi, len1, len2;
                row = ShModMatch.m_SearchRec2[0].D;
                col = ShModMatch.m_SearchRec2[1].D;
                phi = -ShModMatch.m_SearchRec2[2].D;
                len1 = ShModMatch.m_SearchRec2[3].D;
                len2 = ShModMatch.m_SearchRec2[4].D;
                ROIRec2_SearchModel.createRectangle2(col, row, len1 , len2 , phi);     //create
                //将ShapeModel的SearchROI赋值
                ShModMatch.m_SearchROI = ROIRec2_SearchModel.getROIRegion();
            }
            catch (Exception ex)
            {
                Form_Main.Instance().ShowMessage(Cam.m_CamPara.SectionName + "模板定位参数显示失败catch" + ex.ToString());
            }
        }


        private void GetMetroCirclePara()
        {
            NpointPara.CirPara.m_imagy = ROICirLocate_DrawCircle.getROIData()[0].D;
            NpointPara.CirPara.m_imagx = ROICirLocate_DrawCircle.getROIData()[1].D;
            NpointPara.CirPara.m_imagR = ROICirLocate_DrawCircle.getROIData()[2].D;

            NpointPara.m_Height = din_半高_圆定位.Value;
            NpointPara.m_Width = din_半宽_圆定位.Value;
            NpointPara.m_dThrdVal = din_阈值_圆定位.Value;
            NpointPara.m_MeasureNum = din_点数_圆定位.Value;
            if (cbx_测试方向_圆定位.SelectedIndex == 0)
            {
                NpointPara.m_MeasureTransition = "negative";
            }
            else if (cbx_测试方向_圆定位.SelectedIndex == 1)
            {
                NpointPara.m_MeasureTransition = "positive";
            }
            else
            {
                NpointPara.m_MeasureTransition = "all";
            }
            NpointPara.m_MinScore = din_分数_圆定位.Value;
            NpointPara.m_ShowMetrology = chx_显示卡尺_圆定位.Checked;

        }
        private void ShowMetroCirclePara()
        {
            din_半高_圆定位.Value = MetroCircle.m_Height;
            din_半宽_圆定位.Value = MetroCircle.m_Width;
            din_阈值_圆定位.Value = MetroCircle.m_dThrdVal;
            din_点数_圆定位.Value = MetroCircle.m_MeasureNum;
            if (MetroCircle.m_MeasureTransition == "negative")
            {
                cbx_测试方向_圆定位.SelectedIndex = 0;
            }
            else if (MetroCircle.m_MeasureTransition == "positive")
            {
                cbx_测试方向_圆定位.SelectedIndex = 1;
            }
            else if (MetroCircle.m_MeasureTransition == "all")
            {
                cbx_测试方向_圆定位.SelectedIndex = 2;
            }
            din_分数_圆定位.Value = MetroCircle.m_MinScore;
            chx_显示卡尺_圆定位.Checked = MetroCircle.m_ShowMetrology;

            double row, col, radius;
            row = MetroCircle.ht_InCirclePara[0].D;
            col = MetroCircle.ht_InCirclePara[1].D;
            radius = MetroCircle.ht_InCirclePara[2].D;
            ROICirLocate_DrawCircle.createCircle(col, row, radius);
            checkBox1.Checked = NpointPara.m_IsUesMeas;
        }



        public void GetCamParaFromUI()
        {
            NpointPara.ExpourseTime = iIn_ExpTime.Value;
            NpointPara.Gain = iIn_Gain.Value;

            NpointPara.NpointX = dIn_ClabPhotoX.Value;
            NpointPara.NpointY = dIn_ClabPhotoY.Value;
            NpointPara.NpointZ = dIn_ClabPhotoZ.Value;

            NpointPara.NpointDisX = dIn_ClabPhotoDisX.Value;
            NpointPara.NpointDisY = dIn_ClabPhotoDisY.Value;



        }
        public void ShowCamParaToUI()
        {
            try
            {

                Cam.SetExpourseTime(NpointPara.ExpourseTime);
                Cam.SetGain((float)NpointPara.Gain);

                sld_ExpTime.Value = Convert.ToInt32(NpointPara.ExpourseTime);
                sld_Gain.Value = Convert.ToInt32(NpointPara.Gain);
                iIn_ExpTime.Value = Convert.ToInt32(NpointPara.ExpourseTime);
                iIn_Gain.Value = Convert.ToInt32(NpointPara.Gain);


                dIn_ClabPhotoX.Value= Convert.ToDouble(NpointPara.NpointX) ;
                dIn_ClabPhotoY.Value= Convert.ToDouble(NpointPara.NpointY);
                dIn_ClabPhotoZ.Value= Convert.ToDouble(NpointPara.NpointZ) ;

                dIn_ClabPhotoDisX.Value= Convert.ToDouble(NpointPara.NpointDisX);
                dIn_ClabPhotoDisY.Value= Convert.ToDouble(NpointPara.NpointDisY);


           
            }
            catch
            {
                Form_Main.Instance().ShowMessage(Cam.m_CamPara.SectionName + "参数显示失败catch");
            }
        }
        #endregion
        private void cob_NpointCamSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            int WorkStation = -1;
            HW.ClearWindow();
            try
            {
                if (cob_NpointCamSelect.SelectedIndex < 0)
                {
                    return;
                }
                if (cob_NpointCamSelect.SelectedIndex >= 0)
                {
                    WorkStation = cob_NpointCamSelect.SelectedIndex;
                }
                // ========== 关键修改2：替换硬编码switch-case ==========
                // 从配置提供器获取当前工位的配置
                INpointNeedConfig config = _configProvider.GetConfig(WorkStation);
                if (config != null)
                {
                    // 赋值（原switch-case的逻辑全部移到配置类中）
                  
                    Cam = config.Camera;
                    NpointX = config.AxisX;
                    NpointY = config.AxisY;
                    NpointZ = config.AxisZ;
                    NpointPara = config.Npoint;

           

                }
                if (WorkStation >= 0)
                {
                    GetParaFromNpointPara();
                    GetShapeModel();
                    ShowCameraIsConnect();
                    ShowAllVisionParaToUI();
                    InitialGrid();
                }
            }
            catch (Exception ex)
            {
                // 一定要打日志：工位、异常信息、堆栈
                Logger.GetInstance().Error($"切换工位 {WorkStation} 异常", ex);
                MessageBox.Show($"切换失败：{ex.Message}");
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (cob_NpointCamSelect.SelectedIndex < 0 )
            {
                superTabControl1.Enabled = false;
                groupBox1.Enabled = false;
                Bt_Npoint.Enabled = false;
                buttonX2.Enabled = false;
            }
            else
            {
                superTabControl1.Enabled = true;
                groupBox1.Enabled = true;
                Bt_Npoint.Enabled = true;
                buttonX2.Enabled = true;



            }

        }

        #region  模板设置
        private void btn_ROIRectangle_Add_Click(object sender, EventArgs e)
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
                this.GetModelMatchParaFromUI();
                GetParaFromNpointPara();  //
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
                // dIn_ClabPhotoY.Value = ShModMatch.StandRow;
                // dIn_ClabPhotoX.Value = ShModMatch.StandCol;
                NpointPara.StandRow = ShModMatch.StandRow;
                NpointPara.StandCol = ShModMatch.StandCol;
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
                ShModMatch.m_SearchRec2 = ROIRec2_SearchModel.getROIData();
                HImage Img = Cam.m_CamImg.CopyImage();  //CopyImg,激活halcon的内存
                GetModelMatchParaFromUI();  //然后获取ROI
                GetParaFromNpointPara();  //
                bool bRet = false;
                if (ShModMatch.m_nFindNum == 1)   //查找单个产品
                {
                    bRet = ShModMatch.FindShapeModel(Img, ref RowCheck, ref ColumnCheck, ref AngleCheck, ref Score, ref ModelFindCont, ref times);

                    //bool bRst = MetroCircle.FindPosBaseCircleMetro(Cam.m_CamImg, hHomMat2D, out ho_CountourCircle, out ho_CountourMetro, out hv_Parameter);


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
        #endregion

        #region 卡尺测量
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
                this.GetMetroCirclePara();  //然后获取ROI
                GetParaFromNpointPara();  //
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
                    HW.WriteString("产品中心：" + "   ImgX:" + hv_Parameter[1].D.ToString("0.000") + "   ImgY:" + hv_Parameter[0].D.ToString("0.000"));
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
                    ROIRec2_SearchModel.createRectangle2(Cam.ImgWidth / 2, Cam.ImgWidth / 2, 100, 100, 0);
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

        private void buttonX2_Click(object sender, EventArgs e)
        {
            try
            {
                GetGridParaFromUI();
                GetAllParaFromUI();
                GetParaFromNpointPara();
                if (!MainData.WriteNPointParaToFile(NpointPara)) Form_Main.Instance().ShowMessage("参数保存失败"); 
                if (ShModMatch != null)//
                {
                    string CalibFolder = Path.Combine(Machine.CalibrateParaFileFolder, "ShapeModel");
                    if (Directory.Exists(CalibFolder) == false)
                    {
                        Directory.CreateDirectory(CalibFolder);
                    }
                    string ModelPath = Path.Combine(CalibFolder, NpointPara.StationMessage);
                    ShModMatch.m_ShapeModel.WriteShapeModel(ModelPath);
                }

                C_MessageBoxTimeOut.Show("参数保存成功", "提示", 600);
            }
            catch (Exception ex)
            {
                Form_Main.Instance().ShowMessage("参数保存失败catch:"+ ex.ToString());
            }

        }
        #endregion

        #region 列表操作

        public void InitialGrid()
        {
            try
            {
                if (dgv_NPoint.Rows.Count != 0)
                {
                    dgv_NPoint.Rows.Clear();
                }
                //初始化，添加9个点坐标
                dgv_NPoint.Rows.Add(9);
                for (int i = 0; i < 9; i++)
                {
                    dgv_NPoint.Rows[i].Cells[0].Value = i + 1;
                    dgv_NPoint.Rows[i].Cells[1].Value = NpointPara.NpointData[i].m_WorldX;
                    dgv_NPoint.Rows[i].Cells[2].Value = NpointPara.NpointData[i].m_WorldY;

                    dgv_NPoint.Rows[i].Cells[3].Value = NpointPara.NpointData[i].m_imagx;
                    dgv_NPoint.Rows[i].Cells[4].Value = NpointPara.NpointData[i].m_imagy;

                    dgv_NPoint.Rows[i].Cells[5].Value = NpointPara.NpointData[i].m_FindWX;
                    dgv_NPoint.Rows[i].Cells[6].Value = NpointPara.NpointData[i].m_FindWY;

                    dgv_NPoint.Rows[i].Cells[7].Value = NpointPara.NpointData[i].m_dx;
                    dgv_NPoint.Rows[i].Cells[8].Value = NpointPara.NpointData[i].m_dy;

                    dgv_NPoint.Rows[i].Cells[7].Style.BackColor = Color.Green;
                    dgv_NPoint.Rows[i].Cells[8].Style.BackColor = Color.Green;
                }
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("9点标定参数显示失败" + err.ToString());
            }
        }
        public void GetGridParaFromUI()
        {
            if (NpointPara == null || NpointPara.NpointData == null)
                return;
            if (NpointPara.NpointData.Count != dgv_NPoint.Rows.Count)
                return;
            for (int i = 0; i <= NpointPara.NpointData.Count - 1; i++)
            {
                NpointPara.NpointData[i].m_pointNum = i + 1;
                NpointPara.NpointData[i].m_WorldX = Convert.ToDouble(dgv_NPoint.Rows[i].Cells[1].Value);
                NpointPara.NpointData[i].m_WorldY = Convert.ToDouble(dgv_NPoint.Rows[i].Cells[2].Value);

                NpointPara.NpointData[i].m_imagx = Convert.ToDouble(dgv_NPoint.Rows[i].Cells[3].Value);
                NpointPara.NpointData[i].m_imagy = Convert.ToDouble(dgv_NPoint.Rows[i].Cells[4].Value);
            }
        }

        #endregion

        //获取各个轴的当前位置
        private void Bt_GetCurPos_Click(object sender, EventArgs e)
        {
            try
            {
                if (!MainData.MotionCard0.m_bInitOK)
                {

                    Form_Main.Instance().ShowMessage("运动控制器未连接");
                    return;
                }
                if (MessageBox.Show("确定要更新当前位置么？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                dIn_ClabPhotoX.Value = NpointX.GetCurrentPos();
                dIn_ClabPhotoY.Value = NpointY.GetCurrentPos();
                dIn_ClabPhotoZ.Value = NpointZ.GetCurrentPos();


            }
            catch (Exception ex)
            {
                Form_Main.Instance().ShowMessage("获取位置Catch错误:" + ex.ToString());

            }


        }

        //更新9点的坐标
        private void Bt_GetNpointPos_Click(object sender, EventArgs e)
        {
            try
            {
                GetCamParaFromUI();
                ///123
                NpointPara.NpointData[0].m_WorldX = NpointPara.NpointX - NpointPara.NpointDisX;
                NpointPara.NpointData[0].m_WorldY = NpointPara.NpointY - NpointPara.NpointDisY;

                NpointPara.NpointData[1].m_WorldX = NpointPara.NpointX;
                NpointPara.NpointData[1].m_WorldY = NpointPara.NpointY - NpointPara.NpointDisY;

                NpointPara.NpointData[2].m_WorldX = NpointPara.NpointX + NpointPara.NpointDisX;
                NpointPara.NpointData[2].m_WorldY = NpointPara.NpointY - NpointPara.NpointDisY;

                ///456
                NpointPara.NpointData[3].m_WorldX = NpointPara.NpointX - NpointPara.NpointDisX;
                NpointPara.NpointData[3].m_WorldY = NpointPara.NpointY;

                NpointPara.NpointData[4].m_WorldX = NpointPara.NpointX;
                NpointPara.NpointData[4].m_WorldY = NpointPara.NpointY;

                NpointPara.NpointData[5].m_WorldX = NpointPara.NpointX + NpointPara.NpointDisX;
                NpointPara.NpointData[5].m_WorldY = NpointPara.NpointY;

                ///789
                NpointPara.NpointData[6].m_WorldX = NpointPara.NpointX - NpointPara.NpointDisX;
                NpointPara.NpointData[6].m_WorldY = NpointPara.NpointY + NpointPara.NpointDisY;

                NpointPara.NpointData[7].m_WorldX = NpointPara.NpointX;
                NpointPara.NpointData[7].m_WorldY = NpointPara.NpointY + NpointPara.NpointDisY;


                NpointPara.NpointData[8].m_WorldX = NpointPara.NpointX + NpointPara.NpointDisX;
                NpointPara.NpointData[8].m_WorldY = NpointPara.NpointY + NpointPara.NpointDisY;

                InitialGrid();//界面更新
            }
            catch (Exception ex)
            {


            }

        }

        public Thread Auto_NpointThread;
        int AutoNpointStep = 0;
        int CurPoint = 0;          //当前第几点
        bool AutoNPointDo = false;  //结束线程
                                    //自动进行9点标定
        public void UIUpdateBtnColor()
        {
            if (InvokeRequired)
            {
                BeginInvoke(new UpDataUI(UIUpdateBtnColor), new object[] { });
                return;
            }
            Bt_Npoint.BackColor = Color.DarkSalmon;
        }
        public void UIUpdateImagePos(int index, double imagex, double imagey)
        {

            if (InvokeRequired)
            {
                BeginInvoke(new UpDataToDagrid(UIUpdateImagePos), new object[] { index, imagex, imagey });
                return;
            }
            dgv_NPoint.Rows[index].Cells[3].Value = imagex;
            dgv_NPoint.Rows[index].Cells[4].Value = imagey;

        }
        public void ResultUIUpdate()
        {
            if (InvokeRequired)
            {
                BeginInvoke(new UpDataUI(ResultUIUpdate), new object[] { });
                return;
            }
            InitialGrid();//界面更新
            string HomatStr = "";
            for (int i = 0; i < 6; i++)
            {
                HomatStr += NpointPara.ReusltData[i].ToString("0.0000") + " ,";
                if (i == 5)
                    HomatStr += NpointPara.ReusltData[i].ToString("0.0000");
            }
            labelX6.Text = HomatStr;

        }
        private void Bt_Npoint_Click(object sender, EventArgs e)
        {
            try
            {
                

                if (AutoNPointDo == false)
                {
                    if (MessageBox.Show($"确定要进行N点标定吗?", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    {
                        return;
                    }

                    AutoNpointStep = 0;
                    CurPoint = 0;
                    AutoNPointDo = true;
                    Bt_Npoint.BackColor = Color.Red;


                    Auto_NpointThread = new Thread(AutoNpoint);
                    Auto_NpointThread.Priority = ThreadPriority.Normal;
                    Auto_NpointThread.IsBackground = true;
                    Auto_NpointThread.Start();
                }
                else
                {
                    if (MessageBox.Show($"结束N点标定吗?", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    {
                        return;
                    }
                    AutoNPointDo = false;
                }
               
            }
            catch (Exception ex)
            {


            }
        }
        public void AutoNpoint()
        {
            while (AutoNPointDo == true)// Logic.MachineHomeDone == true
            {
                switch (AutoNpointStep)
                {
                    case 0:
                        {
                            if (NpointX.m_bStop && NpointY.m_bStop)
                            {
                                //相机 软触发
                                Cam.SetTrigerMode(1);
                                System.Threading.Thread.Sleep(100);
                                AutoNpointStep = 1;
                            }
                        }
                        break;
                    case 1:
                        {
                            if (NpointX.m_bStop && NpointY.m_bStop)//m_bNormalStop
                            {
                                //移动第一个点的位置
                                CurPoint = 0;
                                NpointX.MoveAbsPosBaseManual(NpointPara.NpointData[CurPoint].m_WorldX);
                                NpointY.MoveAbsPosBaseManual(NpointPara.NpointData[CurPoint].m_WorldY);
                                System.Threading.Thread.Sleep(100);
                                AutoNpointStep = 2;
                            }
                        }
                        break;
                    case 2:
                        {
                            if (NpointX.m_bStop && NpointY.m_bStop)
                            {
                                //移动Z轴到目标位置
                                NpointZ.MoveAbsPosBaseManual(NpointPara.NpointZ);
                                AutoNpointStep = 3;
                            }
                        }
                        break;
                    case 3:   //计算
                        {
                            if (NpointZ.m_bInTarPos && NpointZ.m_bStop&&
                                NpointX.m_bInTarPos && NpointX.m_bStop &&
                                NpointY.m_bInTarPos && NpointY.m_bStop)
                            {
                                //清除 采图完成标志位
                                System.Threading.Thread.Sleep(2000);
                                Cam.m_bGetImgFinish = false;
                                Cam.SoftTrigger();
                                AutoNpointStep = 5;
                            }
                        }
                        break;
                    case 5:
                        {
                            if (true)
                            {
                                if (Cam.m_bGetImgFinish)
                                {
                                    System.Threading.Thread.Sleep(200);
                                    Cam.m_bGetImgFinish = false;
                                    double imagex, imagey;
                                    bool bRes = NpointImageInspect(out imagex, out imagey);//N点检测函数
                                    if (bRes == true)
                                    {
                                        //处理成功
                                        //UI更新数据，内存写入数据
                                        NpointPara.NpointData[CurPoint].m_imagx = imagex;
                                        NpointPara.NpointData[CurPoint].m_imagy = imagey;
                                        UIUpdateImagePos(CurPoint, imagex, imagey);//更新UI数据
                                        System.Threading.Thread.Sleep(200);
                                        AutoNpointStep = 6;
                                    }
                                    else
                                    {
                                        HW.ClearWindow();
                                        HW.SetLineStyle(new HTuple());
                                        HImage img = Cam.m_CamImg.CopyImage();
                                        HWC.addIconicVar(img);
                                        HWC.repaint();
                                        AutoNPointDo = false;
                                        AutoNpointStep = 0;
                                        CurPoint = 0;
                                        this.UIUpdateBtnColor();
                                        MessageBox.Show("模板匹配失败!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                                    }
                                }
                            }
                        }
                        break;
                    case 6:
                        {
                            //移动到下一个新的更新点
                            CurPoint = CurPoint + 1;
                            if (CurPoint >= 9)
                            {
                                AutoNpointStep = 7;//N点走完,进入计算步骤
                            }
                            else
                            {
                                NpointX.MoveAbsPosBaseManual(NpointPara.NpointData[CurPoint].m_WorldX);
                                NpointY.MoveAbsPosBaseManual(NpointPara.NpointData[CurPoint].m_WorldY);
                                System.Threading.Thread.Sleep(100);
                                AutoNpointStep = 3;
                            }
                        }
                        break;
                    case 7:           // 计算放射变换结果
                        {
                            double ImgX, ImgY;
                            bool bRes = GetHomeMat(NpointPara);//this.Fitcircle(out ImgX, out ImgY)
                            if (bRes == true)
                            {
                                InspectHomeMat(NpointPara);
                                ResultUIUpdate();
                                AutoNpointStep = 8;
                            }
                            else
                            {
                                CurPoint = 0;
                                AutoNpointStep = 0;
                                AutoNPointDo = false;
                                this.UIUpdateBtnColor();
                                MessageBox.Show("N点求解失败!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                            }
                        }
                        break;
                    case 8:
                        {
                            CurPoint = 0;
                            AutoNpointStep = 0;
                            AutoNPointDo = false;
                            this.UIUpdateBtnColor();
                            MessageBox.Show("九点标定完成!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                        }
                        break;
                    default:
                        break;
                }
                Thread.Sleep(10);
            }

        }
        //N点标定图像处理;
        public bool NpointImageInspect(out double Imagex, out double Imagey)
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
                Cam.m_CamImg = Cam.m_BeforeImg.CopyImage();
                bRes = ShModMatch.FindShapeModel(Cam.m_CamImg, ShModMatch.m_SearchROI, ref RowCheck, ref ColumnCheck, ref AngleCheck, ref Score, ref ModelRegionTrans, ref times);
                if (bRes != true)
                {
                    Imagex = -1;
                    Imagey = -1;
                    return false;

                }
                Imagex = ColumnCheck;
                Imagey = RowCheck;
                if (NpointPara.m_IsUesMeas == true||true)//MetroCircle.ht_RadiusCheck
                {
                    HObject ho_CountourCircle = new HObject();
                    HObject ho_CountourMetro = new HObject();
                    HTuple hv_Parameter = new HTuple();
                    HHomMat2D hHomMat2D = new HHomMat2D(new HTuple(0, 0, 0, 0, 0, 0));

                    ho_CountourCircle.GenEmptyObj();
                    ho_CountourMetro.GenEmptyObj();
                    hHomMat2D.VectorAngleToRigid(ShModMatch.StandRow, ShModMatch.StandCol, 0, RowCheck, ColumnCheck, 0);
                    bool bRst = MetroCircle.FindPosBaseCircleMetro(Cam.m_CamImg, hHomMat2D, out ho_CountourCircle, out ho_CountourMetro, out hv_Parameter);
                    //清除窗口
                    HW.ClearWindow();
                    HW.SetLineStyle(new HTuple());
                    HImage img = Cam.m_CamImg.CopyImage();
                    HWC.addIconicVar(img);
                    HWC.repaint();
                    if (bRst)
                    {
                        Imagex = Math.Round(hv_Parameter[1].D,1);
                        Imagey = Math.Round(hv_Parameter[0].D,1);
                        //显示 圆形卡尺
                        HW.SetColor("red");
                        HW.DispObj(ho_CountourMetro);

                        //显示 测得的圆形
                        HW.SetColor("green");
                        HW.SetDraw("margin");
                        //显示 圆形轮廓
                        HW.DispObj(ho_CountourCircle);
                        //显示中心的十字标记
                        HW.DispCross(hv_Parameter[0].D, hv_Parameter[1].D, 50, 0);       //显示测试的圆形中心

                        HW.SetColor("red");
                        HW.SetTposition(0, 10);
                        HW.WriteString("产品坐标：" + "   ImgX:" + hv_Parameter[1].D.ToString("0.0") + "   ImgY:" + hv_Parameter[0].D.ToString("0.0"));
                        return true;
                    }
                    else
                    {
                        Imagex = -1;
                        Imagey = -1;
                        return false;
                    }
                }
                HW.ClearWindow();
                HW.SetLineStyle(new HTuple());
                HImage img2 = Cam.m_CamImg.CopyImage();
                HWC.addIconicVar(img2);
                HWC.repaint();
                //显示中心的十字标记
                HW.SetColor("red");
                HW.DispCross(Imagey, Imagex, 100, 0);       //显示测试的产品模板
                HW.SetTposition(10, 10);
                HW.WriteString("产品中心：" + "   ImgX:" + Imagex.ToString("0.0") + "   ImgY:" + Imagey.ToString("0.0"));
                return true;
            }
            catch (Exception ex)
            {
                Imagex = -1;
                Imagey = -1;
                return false;
            }



        }

        //获取九点标定矩阵
        public bool GetHomeMat(C_NpointPara NpointPara)
        {
            try
            {
                double[] ImageX = new double[9];
                double[] ImageY = new double[9];
                double[] BaseX = new double[9];
                double[] BaseY = new double[9];
                int length = 9;
                for (int i = 0; i < length; i++)
                {
                    ImageX[i] = NpointPara.NpointData[i].m_imagx;
                    ImageY[i] = NpointPara.NpointData[i].m_imagy;
                    BaseX[i] = NpointPara.NpointData[i].m_WorldX;
                    BaseY[i] = NpointPara.NpointData[i].m_WorldY;
                }
                C_HomeMat.GetHomeMat(ImageX, ImageY, BaseX, BaseY, length, out BaseHomeMat);
                NpointPara.ReusltData = BaseHomeMat.ToList();
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }
        }
        public bool InspectHomeMat(C_NpointPara NpointPara)
        {
            try
            {
                double WX, WY, DX, DY;
                for (int i = 0; i < 9; i++)
                {
                    C_HomeMat.CoodTransForm(NpointPara.NpointData[i].m_imagx, NpointPara.NpointData[i].m_imagy, BaseHomeMat, 6, out WX, out WY);
                    NpointPara.NpointData[i].m_FindWX = WX;
                    NpointPara.NpointData[i].m_FindWY = WY;
                    NpointPara.NpointData[i].m_dx = NpointPara.NpointData[i].m_WorldX- WX;
                    NpointPara.NpointData[i].m_dy = NpointPara.NpointData[i].m_WorldY-WY;

                }
                return true;

            }
            catch (Exception ex)
            {

                return false;
            }
        
        
        
        }


        public bool TestHomeMat(C_NpointPara NpointPara, double Imagex, double Imagey, ref double WX, ref double WY)
        {
            try
            {
                BaseHomeMat = NpointPara.ReusltData.ToArray();
                C_HomeMat.CoodTransForm(Imagex, Imagey, BaseHomeMat, 6, out WX, out WY);
                return true;
            }
            catch (Exception e)
            {

                return false;
            }

        }
        private void buttonX1_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("请保证9个图像坐标和机械坐标对手动填写到表格", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                GetGridParaFromUI(); ;
                bool bRes = GetHomeMat(NpointPara);//this.Fitcircle(out ImgX, out ImgY)
                if (bRes == true)
                {
                    InspectHomeMat(NpointPara);
                    this.ResultUIUpdate();

                }
                else
                {
                    MessageBox.Show("N点求解失败!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                }


            }
            catch (Exception ex)
            {

                
            }
            
        }

        private void bt_ResultTest_Click(object sender, EventArgs e)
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
                HObject ho_CountourCircle = new HObject();
                HObject ho_CountourMetro = new HObject();
                HTuple hv_Parameter = new HTuple();
                HHomMat2D hHomMat2D = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));


                HImage Img = Cam.m_CamImg.CopyImage();  //CopyImg,激活halcon的内存
                GetModelMatchParaFromUI();  //然后获取ROI
                GetParaFromNpointPara();  //
                bool bRet = false;
                double Imagex = 0;double Imagey = 0;
                if (ShModMatch.m_nFindNum == 1)   //查找单个产品
                {
                    bRet = ShModMatch.FindShapeModel(Img, ref RowCheck, ref ColumnCheck, ref AngleCheck, ref Score, ref ModelFindCont, ref times); 

                    Imagex = ColumnCheck;
                    Imagey = RowCheck;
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
                if (NpointPara.m_IsUesMeas)
                {
                    hHomMat2D.VectorAngleToRigid(ShModMatch.StandRow, ShModMatch.StandCol, 0, RowCheck, ColumnCheck, 0);
                    ho_CountourCircle.GenEmptyObj();
                    ho_CountourMetro.GenEmptyObj();
                    MetroCircle.ht_InCirclePara[0] = ROICirLocate_DrawCircle.getROIData()[0].D;
                    MetroCircle.ht_InCirclePara[1] = ROICirLocate_DrawCircle.getROIData()[1].D;
                    MetroCircle.ht_InCirclePara[2] = ROICirLocate_DrawCircle.getROIData()[2].D;
                    bool bRst = MetroCircle.FindPosBaseCircleMetro(Cam.m_CamImg, hHomMat2D, out ho_CountourCircle, out ho_CountourMetro, out hv_Parameter);
                    if (bRst == false)
                    {
                        HW.ClearWindow();
                        HW.SetLineStyle(new HTuple());
                        HW.DispObj(Cam.m_CamImg);//显示图像
                        HW.SetColor("red");
                        HW.SetDraw("margin");
                        HW.DispObj(ShModMatch.m_SearchROI);
                        Form_Main.Instance().ShowMessage("卡尺测量NG！");
                        return;

                    }

                    Imagex = hv_Parameter[1].D;
                    Imagey = hv_Parameter[0].D;

                }



                double WX = 0, WY = 0;
                if (!TestHomeMat(NpointPara, Imagex, Imagey, ref WX, ref WY))//TestHomeMat(NpointPara, ColumnCheck, RowCheck, ref WX, ref WY)
                {

                    Form_Main.Instance().ShowMessage("计算失败！");
                    return;



                };

                if (ShModMatch.m_nFindNum == 1)
                {
                    //直接更新界面
                    HW.ClearWindow();
                    HW.SetLineStyle(new HTuple());
                    //HW.DispObj(Cam.m_CamImg);//显示图像
                    this.hWindow_Final1.HobjectToHimage(Cam.m_CamImg);
                    HW.SetColor("red");
                    HW.SetDraw("margin");
                    this.hWindow_Final1.DispObj(ShModMatch.m_SearchROI);
                    HW.SetColor("green");
                    this.hWindow_Final1.DispObj(ModelFindCont);
                    HW.SetColor("red");
                    string textColor = "red";
                    this.hWindow_Final1.DispTxt("  X:" + Imagex.ToString("#0.000") + "   " + "Y:" + Imagey.ToString("#0.000"), textColor,10,10,15);
                    HW.SetTposition(210, 10);
                    HW.WriteString("  Angle:" + (AngleCheck * 180 / Math.PI).ToString("#0.000") + "度");
                    HW.SetTposition(410, 10);
                    HW.WriteString("  Score:" + Score.ToString("#0.00"));
                    HW.SetTposition(610, 10);
                    HW.WriteString("  Time:" + String.Format("{0,4:F1}", times) + "ms");
                    HW.SetTposition(810, 10);
                    HW.WriteString("  X:" + WX.ToString("#0.000") + "   " + "Y:" + WY.ToString("#0.000"));
                    HW.SetTposition(1010, 10);
                    if(MainData.MotionCard0.m_bInitOK)
                    HW.WriteString("  DX:" + (WX- NpointX.GetCurrentPos()).ToString("#0.000") + "   " + "DY:" + (WY - NpointY.GetCurrentPos()).ToString("#0.000"));
                    this.hWindow_Final1.DispCross(textColor,Imagey, Imagex, 200, 0);
                }

            }
            catch
            {
                Form_Main.Instance().ShowMessage("查找模板失败catch！");
            }
        }

        private void btn_画圆_Click(object sender, EventArgs e)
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

                ROICir_DrawCircle = new ROICircle();
                ROICir_DrawCircle.createCircle(Cam.ImgWidth / 2, Cam.ImgHeight / 2, 100);
                ROICont.setDrawColor("red", "green", "blue");
                ROICont.setROIShape(ROICir_DrawCircle);
                ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                ROICont.setROIMode(ROIController.MODE_ROI_NONE);
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("下相机绘制圆形错误catch！");
            }
        }

        private void btn_AlgoCircle_Click(object sender, EventArgs e)
        {

            HTuple ht_measurelen1 = new HTuple(din_len1_圆形卡尺.Value);
            HTuple ht_measurelen2 = new HTuple(din_len2_圆形卡尺.Value);
            HTuple ht_thereshold = new HTuple(din_灰度阈值_圆形卡尺.Value);
            HTuple ht_measurenums = new HTuple(iin_measure_num_圆形卡尺.Value);

            if (ShModMatch.StandRow == 0 || ShModMatch.StandCol == 0)
            {
                Form_Main.Instance().ShowMessage("请先创建模板");
                return;
            }
            try
            {
                //通过卡尺 求模板形心
                HTuple hv_Parameter1;
                HObject ho_CountourCircle = new HObject();
                HObject ho_CountourMetro = new HObject();
                ho_CountourCircle.GenEmptyObj();
                ho_CountourMetro.GenEmptyObj();
                double dRadius = 0;  //半径
                double dMacRadius = 0;  //半径

                HTuple ht = ROICir_DrawCircle.getROIData();
                bool bRst = MainData.FindPosBaseCircleMetro(Cam.m_CamImg, ht_measurelen1, ht_measurelen2, ht_thereshold, ht_measurenums, out ho_CountourCircle, out ho_CountourMetro, ht[0].D, ht[1].D, ht[2].D, out hv_Parameter1);
                if (bRst == false)
                {
                    RowCheck1 = 0;
                    ColumnCheck1 = 0;
                    Form_Main.Instance().ShowMessage("圆 测定失败");
                    return;
                }
                else
                {
                    RowCheck1 = hv_Parameter1[0].D;
                    ColumnCheck1 = hv_Parameter1[1].D;
                    dRadius = hv_Parameter1[2].D;
                    dMacRadius = dRadius * Cam.m_CamPara.dScale;
                }

                HW.SetLineStyle(new HTuple());
                HImage img = Cam.m_CamImg.CopyImage();
                HWC.addIconicVar(img);
                HWC.repaint();
                //显示 圆形卡尺
                HW.SetColor("red");
                HW.DispObj(ho_CountourMetro);
                //显示 测得的圆形
                HW.SetColor("green");
                HW.SetDraw("margin");
                //显示 模板轮廓
                HW.DispObj(ho_CountourCircle);
                //显示中心的十字标记
                HW.DispCross(RowCheck1, ColumnCheck1, 50, 0);       //显示测试的圆形中心
                HW.SetColor("red");
                HW.SetTposition(20, 10);
                HW.WriteString("绘制中心：" + "   X:" + ht[1].D.ToString("0.000") + "   Y:" + ht[0].D.ToString("0.000"));
                HW.SetTposition(100, 10);
                HW.WriteString("测试中心：" + "   X:" + hv_Parameter1[1].D.ToString("0.000") + "   Y:" + hv_Parameter1[0].D.ToString("0.000"));
                HW.SetTposition(200, 10);
                HW.WriteString("圆形直径： " + (2 * dMacRadius).ToString("0.000") + " mm");

                Form_Main.Instance().ShowMessage("圆形测定成功");
            }
            catch
            {
                Form_Main.Instance().ShowMessage("圆形测定出错catch");
            }
        }
        //==========模板匹配工具临时结果数据
        double RowCheck1 = 0.0, ColumnCheck1 = 0.0;

        private void hWindowControl1_HMouseMove(object sender, HMouseEventArgs e)
        {
            //try
            //{
            //    if (Cam != null && Cam.m_CamImg.IsInitialized() && Cam.m_CamImg.Key != IntPtr.Zero)
            //    {
            //        HTuple GrayValue, Row, Col;
            //        Row = new HTuple((int)(e.Y));
            //        Col = new HTuple((int)(e.X));
            //        if (Row > 0 && Col > 0 && Row < Cam.ImgHeight && Col < Cam.ImgWidth)
            //        {
            //            HOperatorSet.GetGrayval(Cam.m_CamImg, Row, Col, out GrayValue);
            //            tbx_GrayShow.Text = "Row:" + Row.D.ToString() + "  Col:" + Col.D.ToString() + "   Gray:" + GrayValue.D.ToString();

            //        }
            //    }

            //}
            //catch (Exception ex)
            //{

            //}
            
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                NpointPara.m_IsUesMeas = true;

            }
            else
            {
                NpointPara.m_IsUesMeas = false;

            }


        }

        private void button1_Click(object sender, EventArgs e)
        {

            try
            {
                double TargetX = dIn_ClabPhotoX.Value;
                double TargetY = dIn_ClabPhotoY.Value;
                if (MessageBox.Show($"需要{NpointX.m_strName}轴移动到坐标{TargetX};需要{NpointY.m_strName}轴移动到坐标{TargetY}", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                NpointX.MoveAbsPosBaseManual(TargetX);
                NpointY.MoveAbsPosBaseManual(TargetY);

            }
            catch (Exception ex)
            {

                
            }
           

            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                double TargetZ = dIn_ClabPhotoZ.Value;
                if (MessageBox.Show($"需要{NpointZ.m_strName}轴移动到坐标{TargetZ}", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                NpointZ.MoveAbsPosBaseManual(TargetZ);

            }
            catch (Exception ex)
            {

                
            }
           

        }

        private void btn_重新设置模板中心_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要重新设置模板中心么？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            //通过圆形卡尺 修改 模板形心
            HTuple ModelRowEx, ModelColEx;  //新的模板中心
            ModelRowEx = RowCheck1 - ShModMatch.OriginalRow;
            ModelColEx = ColumnCheck1 - ShModMatch.OriginalCol;
            ShModMatch.m_ShapeModel.SetShapeModelOrigin(ModelRowEx, ModelColEx);
            //重新设置基准位置
            ShModMatch.StandRow = RowCheck1;
            ShModMatch.StandCol = ColumnCheck1;
            //dIn_StandRow.Value = ShModMatch.StandRow;
            //dIn_StandCol.Value = ShModMatch.StandCol;
        }
    }
}
