using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevComponents.DotNetBar;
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
using System.Runtime.InteropServices;




namespace AttachMachine
{
    /// <summary>
    /// 贴料关系 ，取料关系（上下视对位关系）
    /// </summary>
    public partial class Form_UpDownRelation_Ex : DevComponents.DotNetBar.Metro.MetroForm
    {
        public delegate void UpdateDataDelegate(int n吸嘴Index, int n验证点Index);
        public delegate void Update一键取菲林片Delegate();
        public delegate void UpdateImageShowDelegate();

        private delegate void DelegateUpdateBtn();

        //标定的参数
        public UpDownRelationPara m_CaliPara;
        private int nTipIndex = 1;

        public CameraHK BottomCamera = null;
        public HWndCtrl TipCamHWC = null;            //
        public HWindow TipCamHW = null;
        public ROIController TipCamController = null;
        public ROIRectangle2 ROIRec2_CreateModel_下方 = new ROIRectangle2();      //产品模板匹配  创建产品模板时的矩形区域
        public ROICircle ROICir_CreateModel_下方 = new ROICircle();
        public ROIRectangle2 ROIRec2_SearchModel_下方 = new ROIRectangle2();
        public ShapeModelMatch SModel_下方 = new ShapeModelMatch("Bottom");
        public ROICircle TipCamCaliCircle = new ROICircle();     //只有一个圆形
        private C_MetrologyCircle MetroCircle_下方 = new C_MetrologyCircle();  //

        public CameraHK TopCamera = null;
        public HWndCtrl TrayCamHWC = null;
        public HWindow TrayCamHW = null;
        public ROIController TrayCamController = null;
        public ROIRectangle2 ROIRec2_CreateModel_上方 = new ROIRectangle2();      //产品模板匹配  创建产品模板时的矩形区域
        public ROICircle ROICir_CreateModel_上方 = new ROICircle();
        public ROIRectangle2 ROIRec2_SearchModel_上方 = new ROIRectangle2();
        public ShapeModelMatch SModel_上方 = new ShapeModelMatch("Top");
        public ROICircle TrayCamCaliCircle = new ROICircle();       //只有一个圆形
        private C_MetrologyCircle MetroCircle_上方 = new C_MetrologyCircle();  //用于计算吸嘴中心


        public YKAxis Axis_X = null;    //吸嘴X轴
        public YKAxis Axis_Y = null;    //吸嘴Y轴
        public YKAxis Axis_Z = null;    //吸嘴Z轴
        public YKAxis Axis_R = null;    //吸嘴R轴
        public YKAxis Axis_平台X = null;    //吸嘴X轴


        public static YKOutput Output_Vacuum = null;



        //全局变量
        public HImage TipImg = new HImage();
        public HImage TrayImg = new HImage();






        public Form_UpDownRelation_Ex()
        {
            InitializeComponent();
        }
        public Form_UpDownRelation_Ex(UpDownRelationPara UpDownRelationPara, int TipIndex)
        {
            InitializeComponent();
            m_CaliPara = UpDownRelationPara;
            MetroCircle_下方 = m_CaliPara.MetroCircle_下方;
            MetroCircle_上方 = m_CaliPara.MetroCircle_上方;

            SModel_上方 = m_CaliPara.ShapeModel_上方;
            SModel_下方 = m_CaliPara.ShapeModel_下方;

            nTipIndex = TipIndex;
            this.Text = m_CaliPara.m_Name;

            TrayCamHWC = this.hwc_上方相机.viewWindow._hWndCtrl;
            TrayCamHW = this.hwc_上方相机.hWindowControl.HalconWindow;
            TrayCamController = this.hwc_上方相机.viewWindow._roiController;

            TipCamHWC = this.hwc_下方相机.viewWindow._hWndCtrl;
            TipCamHW = this.hwc_下方相机.hWindowControl.HalconWindow;
            TipCamController = this.hwc_下方相机.viewWindow._roiController;

            if (TipIndex == 1)
            {
                Axis_X = MainData.LeftAssembleX;
                Axis_Y = MainData.LeftAssembleY;
                Axis_Z = MainData.LeftAssembleZ;
                BottomCamera = MainData.AG2PutDownCam;
                TopCamera = MainData.AG2PutUpCam;

            }
            else if (TipIndex == 2)
            {
                Axis_X = MainData.RightAssembleX;
                Axis_Y = MainData.RightAssembleY;
                Axis_Z = MainData.RightAssembleZ;

                BottomCamera = MainData.BTopCapDownCam;
                TopCamera = MainData.BTopCapUpCam;
            }
        }
        private void CalibrationForm_Load(object sender, EventArgs e)
        {
            this.ShowParaToUI();

            groupPanel1.BackColor = Color.Maroon;
            groupPanel2.BackColor = Color.Maroon;
            groupPanel3.BackColor = Color.Maroon;

            //lab_图像中心.Text = $"参考点：X方向：1024，Y方向:1224";
        }
        public void GetParaFromUI()
        {
            m_CaliPara.BottomImgX = din_BottomImgX.Value;
            m_CaliPara.BottomImgY = din_BottomImgY.Value;
            m_CaliPara.BottomTakePhotoX = din_下方TakeImgMacX.Value;
            m_CaliPara.BottomTakePhotoY = din_下方TakeImgMacY.Value;
            m_CaliPara.BottomTakePhotoZ = din_下方TakeImgMacZ.Value;

            m_CaliPara.AttachPosX = din_AttachCalibrationX.Value;
            m_CaliPara.AttachPosY = din_AttachCalibrationY.Value;
            m_CaliPara.AttachPosZ = din_AttachCalibrationZ.Value;
            m_CaliPara.AttachPosZSpeed = din_标定Z轴取料速度.Value;


            m_CaliPara.TopImgX = din_TopImgX.Value;
            m_CaliPara.TopImgY = din_TopImgY.Value;
            m_CaliPara.TopTakePhotoX = din_上方TakeImageMacX.Value;
            m_CaliPara.TopTakePhotoY = din_上方TakeImageMacY.Value;
            m_CaliPara.TopTakePhotoZ = din_上方TakeImageMacZ.Value;


            m_CaliPara.d预设上相机拍照位置X = din_预设上方拍照位置X_精度验证.Value;
            m_CaliPara.d预设上相机拍照位置Y = din_预设上方拍照位置Y_精度验证.Value;
            m_CaliPara.d预设上相机拍照位置X_平台 = din_预设上方拍照位置X平台_精度验证.Value;
            m_CaliPara.d预设上相机拍照位置2X = din_预设上方拍照位置2X_精度验证.Value;
            m_CaliPara.d预设上相机拍照位置2Y = din_预设上方拍照位置2Y_精度验证.Value;
            m_CaliPara.d预设上相机拍照位置2X_平台 = din_预设上方拍照位置2X平台_精度验证.Value;
            m_CaliPara.d预设上相机图像坐标X = din_预设上方图像位置X_精度验证.Value;
            m_CaliPara.d预设上相机图像坐标Y = din_预设上方图像位置Y_精度验证.Value;

            m_CaliPara.d曝光_上方 = iin_上方相机曝光.Value;
            m_CaliPara.d增益_上方 = iin_上方相机增益.Value;
            m_CaliPara.d曝光_下方 = iin_下方相机曝光.Value;
            m_CaliPara.d增益_下方 = iin_下方相机增益.Value;

            Get上方ModelPara();
            Get上方MetroCirclePara();
            Get下方ModelPara();
            Get下方MetroCirclePara();
        }
        public void Get上方ModelPara()
        {
            SModel_上方.m_dAngleStart = din_AngleStart_上方.Value;
            SModel_下方.m_dAngleExtent = din_AngleExtent_上方.Value;
            SModel_上方.m_nContrast_Low = iIn_Contrast_Low_上方.Value;
            SModel_上方.m_nContrast_High = iIn_Contrast_High_上方.Value;
            SModel_上方.m_nMinSize = iIn_MinSize_上方.Value;
            SModel_上方.m_nMinContrast = iIn_MinContrast_上方.Value;
            SModel_上方.m_nMetric = cbx_极性选择_上方.SelectedIndex;

            SModel_上方.m_nFindNum = 1;
            SModel_上方.m_dMiniScore = 0.3;

            //SModel_上方.m_CreateRec2 = ROIRec2_CreateModel.getROIData();
            //SModel_上方.m_CreateRec2ROI = ROIRec2_CreateModel.getROIRegion();
            //SModel_上方.m_PaintRegion = hWindow_Final1.GetPaintRegion();

            SModel_上方.m_SearchRec2 = ROIRec2_SearchModel_上方.getROIData();
            SModel_上方.m_SearchROI = ROIRec2_SearchModel_上方.getROIRegion();

            //SModel_上方.StandRow = dIn_StandRow.Value;
            //SModel_上方.StandCol = dIn_StandCol.Value;
        }
        public void Get下方ModelPara()
        {
            SModel_下方.m_dAngleStart = din_AngleStart_下方.Value;
            SModel_下方.m_dAngleExtent = din_AngleExtent_下方.Value;
            SModel_下方.m_nContrast_Low = iIn_Contrast_Low_下方.Value;
            SModel_下方.m_nContrast_High = iIn_Contrast_High_下方.Value;
            SModel_下方.m_nMinSize = iIn_MinSize_下方.Value;
            SModel_下方.m_nMinContrast = iIn_MinContrast_下方.Value;
            SModel_下方.m_nMetric = cbx_极性选择_下方.SelectedIndex;

            SModel_下方.m_nFindNum = 1;
            SModel_下方.m_dMiniScore = 0.3;

            //SModel_下方.m_CreateRec2 = ROIRec2_CreateModel.getROIData();
            //SModel_下方.m_CreateRec2ROI = ROIRec2_CreateModel.getROIRegion();
            //SModel_下方.m_PaintRegion = hWindow_Final1.GetPaintRegion();

            SModel_下方.m_SearchRec2 = ROIRec2_SearchModel_下方.getROIData();
            SModel_下方.m_SearchROI = ROIRec2_SearchModel_下方.getROIRegion();

            //SModel_下方.StandRow = dIn_StandRow.Value;
            //SModel_下方.StandCol = dIn_StandCol.Value;
        }



        public void ShowParaToUI()
        {
            din_BottomImgX.Value = m_CaliPara.BottomImgX;
            din_BottomImgY.Value = m_CaliPara.BottomImgY;
            din_下方TakeImgMacX.Value = m_CaliPara.BottomTakePhotoX;
            din_下方TakeImgMacY.Value = m_CaliPara.BottomTakePhotoY;
            din_下方TakeImgMacZ.Value = m_CaliPara.BottomTakePhotoZ;

            din_AttachCalibrationX.Value = m_CaliPara.AttachPosX;
            din_AttachCalibrationY.Value = m_CaliPara.AttachPosY;
            din_AttachCalibrationZ.Value = m_CaliPara.AttachPosZ;
            din_标定Z轴取料速度.Value = m_CaliPara.AttachPosZSpeed;

            din_TopImgX.Value = m_CaliPara.TopImgX;
            din_TopImgY.Value = m_CaliPara.TopImgY;
            din_上方TakeImageMacX.Value = m_CaliPara.TopTakePhotoX;
            din_上方TakeImageMacY.Value = m_CaliPara.TopTakePhotoY;
            din_上方TakeImageMacZ.Value = m_CaliPara.TopTakePhotoZ;


            din_预设上方拍照位置X_精度验证.Value = m_CaliPara.d预设上相机拍照位置X;
            din_预设上方拍照位置Y_精度验证.Value = m_CaliPara.d预设上相机拍照位置Y;
            din_预设上方拍照位置X平台_精度验证.Value = m_CaliPara.d预设上相机拍照位置X_平台;
            din_预设上方拍照位置2X_精度验证.Value = m_CaliPara.d预设上相机拍照位置2X;
            din_预设上方拍照位置2Y_精度验证.Value = m_CaliPara.d预设上相机拍照位置2Y;
            din_预设上方拍照位置2X平台_精度验证.Value = m_CaliPara.d预设上相机拍照位置2X_平台;
            din_预设上方图像位置X_精度验证.Value = m_CaliPara.d预设上相机图像坐标X;
            din_预设上方图像位置Y_精度验证.Value = m_CaliPara.d预设上相机图像坐标Y;

            iin_上方相机曝光.Value = (int)m_CaliPara.d曝光_上方;
            iin_上方相机增益.Value = (int)m_CaliPara.d增益_上方;

            iin_下方相机曝光.Value = (int)m_CaliPara.d曝光_下方;
            iin_下方相机增益.Value = (int)m_CaliPara.d增益_下方;

            ShowModelPara_上方();
            Show上方MetroCirclePara();
            ShowModelPara_下方();
            Show下方MetroCirclePara();
        }
        public void ShowModelPara_上方()
        {
            try
            {
                din_AngleStart_上方.Value = SModel_上方.m_dAngleStart;
                din_AngleExtent_上方.Value = SModel_上方.m_dAngleExtent;
                iIn_Contrast_Low_上方.Value = SModel_上方.m_nContrast_Low;
                iIn_Contrast_High_上方.Value = SModel_上方.m_nContrast_High;
                iIn_MinContrast_上方.Value = SModel_上方.m_nMinContrast;
                cbx_极性选择_上方.SelectedIndex = SModel_上方.m_nMetric;
                iIn_MinSize_上方.Value = SModel_上方.m_nMinSize;

                SModel_上方.m_nFindNum = 1;
                SModel_上方.m_dMiniScore = 0.2;
                //iIn_FindNum_上方.Value = SModel_上方.m_nFindNum;
                //dIn_MiniScore_上方.Value = SModel_上方.m_dMiniScore;

                //dIn_StandRow.Value = SModel_上方.StandRow;
                //dIn_StandCol.Value = SModel_上方.StandCol;

                //模板创建区域—矩形
                double row, col, phi, len1, len2;
                //row = SModel_上方.m_CreateRec2[0].D;
                //col = SModel_上方.m_CreateRec2[1].D;
                //phi = -SModel_上方.m_CreateRec2[2].D;
                //len1 = SModel_上方.m_CreateRec2[3].D;
                //len2 = SModel_上方.m_CreateRec2[4].D;
                //ROIRec2_CreateModel.createRectangle2(col, row, len1, len2, phi);
                //SModel_上方.m_CreateRec2ROI = ROIRec2_CreateModel.getROIRegion();
                //模板创建区域—涂抹
                //hWindow_Final1.SetPaintRegion(SModel_上方.m_PaintRegion);
                //模板搜索区域
                row = SModel_上方.m_SearchRec2[0].D;
                col = SModel_上方.m_SearchRec2[1].D;
                phi = -SModel_上方.m_SearchRec2[2].D;
                len1 = SModel_上方.m_SearchRec2[3].D;
                len2 = SModel_上方.m_SearchRec2[4].D;
                ROIRec2_SearchModel_上方.createRectangle2(col, row, len1, len2, phi);     //create
                SModel_上方.m_SearchROI = ROIRec2_SearchModel_上方.getROIRegion();
            }
            catch
            {
                //Form_Main.Instance().ShowMessage(Cam.m_camRemarks + "模板定位参数显示失败catch");
            }
        }
        public void ShowModelPara_下方()
        {
            try
            {
                din_AngleStart_下方.Value = SModel_下方.m_dAngleStart;
                din_AngleExtent_下方.Value = SModel_下方.m_dAngleExtent;
                iIn_Contrast_Low_下方.Value = SModel_下方.m_nContrast_Low;
                iIn_Contrast_High_下方.Value = SModel_下方.m_nContrast_High;
                iIn_MinContrast_下方.Value = SModel_下方.m_nMinContrast;
                cbx_极性选择_下方.SelectedIndex = SModel_下方.m_nMetric;
                iIn_MinSize_下方.Value = SModel_下方.m_nMinSize;

                SModel_下方.m_nFindNum = 1;
                SModel_下方.m_dMiniScore = 0.2;
                //iIn_FindNum_下方.Value = SModel_下方.m_nFindNum;
                //dIn_MiniScore_下方.Value = SModel_下方.m_dMiniScore;

                //dIn_StandRow.Value = SModel_下方.StandRow;
                //dIn_StandCol.Value = SModel_下方.StandCol;

                //模板创建区域—矩形
                double row, col, phi, len1, len2;
                //row = SModel_下方.m_CreateRec2[0].D;
                //col = SModel_下方.m_CreateRec2[1].D;
                //phi = -SModel_下方.m_CreateRec2[2].D;
                //len1 = SModel_下方.m_CreateRec2[3].D;
                //len2 = SModel_下方.m_CreateRec2[4].D;
                //ROIRec2_CreateModel.createRectangle2(col, row, len1, len2, phi);
                //SModel_下方.m_CreateRec2ROI = ROIRec2_CreateModel.getROIRegion();
                //模板创建区域—涂抹
                //hWindow_Final1.SetPaintRegion(SModel_下方.m_PaintRegion);
                //模板搜索区域
                row = SModel_下方.m_SearchRec2[0].D;
                col = SModel_下方.m_SearchRec2[1].D;
                phi = -SModel_下方.m_SearchRec2[2].D;
                len1 = SModel_下方.m_SearchRec2[3].D;
                len2 = SModel_下方.m_SearchRec2[4].D;
                ROIRec2_SearchModel_下方.createRectangle2(col, row, len1, len2, phi);     //create
                SModel_下方.m_SearchROI = ROIRec2_SearchModel_下方.getROIRegion();
            }
            catch
            {
                //Form_Main.Instance().ShowMessage(Cam.m_camRemarks + "模板定位参数显示失败catch");
            }
        }

        private void RecordParamChange(string paramName, double oldVal, double newVal, Action<double> updateAction)
        {
            if (Math.Abs(oldVal - newVal) > 0.000001)
            {
                Form_Main.Instance().AddModifyRecord(paramName, oldVal.ToString("0.000"), newVal.ToString("0.000"));
                updateAction?.Invoke(newVal);
            }
        }
        public void AddModifyRecord()
        {

            RecordParamChange($"{ m_CaliPara.m_Name}—上方相机拍照位置X", m_CaliPara.TopTakePhotoX, din_上方TakeImageMacX.Value,  val => m_CaliPara.TopTakePhotoX = val);

            //===== 2026-12-21 修改：AddModifyRecord 全部改成和第一行一样的 RecordParamChange（值有变化才记录，并顺带回写 m_CaliPara 字段），
            //      旧代码 form_ModifyRecord.AddMessage 全部保留在下面注释里 =====
            RecordParamChange($"{m_CaliPara.m_Name}—上方相机拍照位置Y", m_CaliPara.TopTakePhotoY, din_上方TakeImageMacY.Value, val => m_CaliPara.TopTakePhotoY = val);
            RecordParamChange($"{m_CaliPara.m_Name}—上方相机拍照位置Z", m_CaliPara.TopTakePhotoZ, din_上方TakeImageMacZ.Value, val => m_CaliPara.TopTakePhotoZ = val);

            RecordParamChange($"{m_CaliPara.m_Name}—上方相机识别坐标ImgX", m_CaliPara.TopImgX, din_TopImgX.Value, val => m_CaliPara.TopImgX = val);
            RecordParamChange($"{m_CaliPara.m_Name}—上方相机识别坐ImgY", m_CaliPara.TopImgY, din_TopImgY.Value, val => m_CaliPara.TopImgY = val);


            RecordParamChange($"{m_CaliPara.m_Name}—吸嘴放料位置X", m_CaliPara.AttachPosX, din_AttachCalibrationX.Value, val => m_CaliPara.AttachPosX = val);
            RecordParamChange($"{m_CaliPara.m_Name}—吸嘴放料位置Y", m_CaliPara.AttachPosY, din_AttachCalibrationY.Value, val => m_CaliPara.AttachPosY = val);
            RecordParamChange($"{m_CaliPara.m_Name}—吸嘴放料位置Z", m_CaliPara.AttachPosZ, din_AttachCalibrationZ.Value, val => m_CaliPara.AttachPosZ = val);
            RecordParamChange($"{m_CaliPara.m_Name}—标定Z轴放料速度", m_CaliPara.AttachPosZSpeed, din_标定Z轴取料速度.Value, val => m_CaliPara.AttachPosZSpeed = val);


            RecordParamChange($"{m_CaliPara.m_Name}—下方相机拍照位置X", m_CaliPara.BottomTakePhotoX, din_下方TakeImgMacX.Value, val => m_CaliPara.BottomTakePhotoX = val);
            RecordParamChange($"{m_CaliPara.m_Name}—下方相机拍照位置Y", m_CaliPara.BottomTakePhotoY, din_下方TakeImgMacY.Value, val => m_CaliPara.BottomTakePhotoY = val);
            RecordParamChange($"{m_CaliPara.m_Name}—下方相机拍照位置Z", m_CaliPara.BottomTakePhotoZ, din_下方TakeImgMacZ.Value, val => m_CaliPara.BottomTakePhotoZ = val);

            RecordParamChange($"{m_CaliPara.m_Name}—下方相机识别坐ImgX", m_CaliPara.BottomImgX, din_BottomImgX.Value, val => m_CaliPara.BottomImgX = val);
            RecordParamChange($"{m_CaliPara.m_Name}—下方相机识别坐ImgY", m_CaliPara.BottomImgY, din_BottomImgY.Value, val => m_CaliPara.BottomImgY = val);


            RecordParamChange($"{m_CaliPara.m_Name}—预设上相机拍照位置X", m_CaliPara.d预设上相机拍照位置X, din_预设上方拍照位置X_精度验证.Value, val => m_CaliPara.d预设上相机拍照位置X = val);
            RecordParamChange($"{m_CaliPara.m_Name}—预设上相机拍照位置Y", m_CaliPara.d预设上相机拍照位置Y, din_预设上方拍照位置Y_精度验证.Value, val => m_CaliPara.d预设上相机拍照位置Y = val);
            RecordParamChange($"{m_CaliPara.m_Name}—预设上相机拍照位置2X", m_CaliPara.d预设上相机拍照位置2X, din_预设上方拍照位置2X_精度验证.Value, val => m_CaliPara.d预设上相机拍照位置2X = val);
            RecordParamChange($"{m_CaliPara.m_Name}—预设上相机拍照位置2Y", m_CaliPara.d预设上相机拍照位置2Y, din_预设上方拍照位置2Y_精度验证.Value, val => m_CaliPara.d预设上相机拍照位置2Y = val);
            RecordParamChange($"{m_CaliPara.m_Name}—预设上相机图像坐标X", m_CaliPara.d预设上相机图像坐标X, din_预设上方图像位置X_精度验证.Value, val => m_CaliPara.d预设上相机图像坐标X = val);
            RecordParamChange($"{m_CaliPara.m_Name}—预设上相机图像坐标Y", m_CaliPara.d预设上相机图像坐标Y, din_预设上方图像位置Y_精度验证.Value, val => m_CaliPara.d预设上相机图像坐标Y = val);
        }

        //保存数据
        private void btn_SavePara_Click(object sender, EventArgs e)
        {
            try
            {
                this.AddModifyRecord();
                this.GetParaFromUI();
                bool bRst = m_CaliPara.WritePara(Machine.CalibrateParaFileFolder);
                if (bRst)
                {
                    Form_Main.Instance().ShowMessage(m_CaliPara.m_Name + "参数保存成功!");
                }
                else
                {
                    Form_Main.Instance().ShowMessage(m_CaliPara.m_Name + "参数保存失败!");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("保存参数失败！" + ex.ToString());
            }
        }

        private void Get上方MetroCirclePara()
        {
            MetroCircle_上方.ht_InCirclePara = TrayCamCaliCircle.getROIData();

            MetroCircle_上方.m_Height = din_半高_圆定位_上方.Value;
            MetroCircle_上方.m_Width = din_半宽_圆定位_上方.Value;
            MetroCircle_上方.m_dThrdVal = din_阈值_圆定位_上方.Value;
            MetroCircle_上方.m_MeasureNum = iin_点数_圆定位_上方.Value;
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
            MetroCircle_上方 = m_CaliPara.MetroCircle_上方;

            double row, col, radius;
            row = MetroCircle_上方.ht_InCirclePara[0].D;
            col = MetroCircle_上方.ht_InCirclePara[1].D;
            radius = MetroCircle_上方.ht_InCirclePara[2].D;
            TrayCamCaliCircle.createCircle(col, row, radius);

            din_半高_圆定位_上方.Value = MetroCircle_上方.m_Height;
            din_半宽_圆定位_上方.Value = MetroCircle_上方.m_Width;
            din_阈值_圆定位_上方.Value = MetroCircle_上方.m_dThrdVal;
            iin_点数_圆定位_上方.Value = MetroCircle_上方.m_MeasureNum;
            if (MetroCircle_上方.m_MeasureTransition == "negative")
            {
                cbx_测试方向_圆定位_上方.SelectedIndex = 0;
                //由亮到暗（255-0）
            }
            else if (MetroCircle_上方.m_MeasureTransition == "positive")     //由暗到亮（0-255）)
            {
                cbx_测试方向_圆定位_上方.SelectedIndex = 1;
            }
            else
            {
                cbx_测试方向_圆定位_上方.SelectedIndex = 2;
            }
            din_分数_圆定位_上方.Value = MetroCircle_上方.m_MinScore;
        }


        private void Get下方MetroCirclePara()
        {
            MetroCircle_下方.ht_InCirclePara = TipCamCaliCircle.getROIData();

            MetroCircle_下方.m_Height = din_半高_圆定位_下方.Value;
            MetroCircle_下方.m_Width = din_半宽_圆定位_下方.Value;
            MetroCircle_下方.m_dThrdVal = din_阈值_圆定位_下方.Value;
            MetroCircle_下方.m_MeasureNum = iin_点数_圆定位_下方.Value;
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
            MetroCircle_下方 = m_CaliPara.MetroCircle_下方;

            double row, col, radius;
            row = MetroCircle_下方.ht_InCirclePara[0].D;
            col = MetroCircle_下方.ht_InCirclePara[1].D;
            radius = MetroCircle_下方.ht_InCirclePara[2].D;
            TipCamCaliCircle.createCircle(col, row, radius);

            din_半高_圆定位_下方.Value = MetroCircle_下方.m_Height;
            din_半宽_圆定位_下方.Value = MetroCircle_下方.m_Width;
            din_阈值_圆定位_下方.Value = MetroCircle_下方.m_dThrdVal;
            iin_点数_圆定位_下方.Value = MetroCircle_下方.m_MeasureNum;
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

        private void Form_UpDownRelation_FormClosing(object sender, FormClosingEventArgs e)
        {

        }


        #region ===============位置移动=============

        public void AxisMoveConfirm(YKAxis Axis,double TargetPos)
        {
            if (!MainData.MotionCard0.m_bInitOK)
            {
                MessageBox.Show("控制卡未连上！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                return;
            }
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
            {
                MessageBox.Show("设备正在自动运行中，无法进行此操作！", "提示");
                return;
            }
            if (Axis == null)
            {
                Form_Main.Instance().ShowMessage($"不存在该轴");
                return;
            }
            if (!MainProcess.CheckZSafeforXYRMove(Axis))
            {
                Form_Main.Instance().ShowMessage("Z轴不在安全位置！");
                return;
            }
            if (MessageBox.Show(Form_Main.Instance(), $"确定【{Axis.m_strName}】要移动到:{TargetPos}mm？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
        }



        private void lab_吸嘴拍照位置X_Click(object sender, EventArgs e)
        {

            AxisMoveConfirm(Axis_X, din_下方TakeImgMacX.Value);
            Axis_X.MoveAbsPosBaseManual(din_下方TakeImgMacX.Value);
  
        }
        private void lab_吸嘴拍照位置Y_Click(object sender, EventArgs e)
        {
            AxisMoveConfirm(Axis_Y, din_下方TakeImgMacY.Value);
            Axis_Y.MoveAbsPosBaseManual(din_下方TakeImgMacY.Value);
        }

        private void lab_吸嘴放料位置X_Click(object sender, EventArgs e)
        {
            AxisMoveConfirm(Axis_X, din_AttachCalibrationX.Value);
            Axis_X.MoveAbsPosBaseManual(din_AttachCalibrationX.Value);
        }
        private void lab_吸嘴放料位置Y_Click(object sender, EventArgs e)
        {
            AxisMoveConfirm(Axis_Y, din_AttachCalibrationY.Value);
            Axis_Y.MoveAbsPosBaseManual(din_AttachCalibrationY.Value);
        }


        private void lab_俯拍相机拍照位置X_Click(object sender, EventArgs e)
        {
            AxisMoveConfirm(Axis_X, din_上方TakeImageMacX.Value);
            Axis_X.MoveAbsPosBaseManual(din_上方TakeImageMacX.Value);
        }
        private void lab_俯拍相机拍照位置Y_Click(object sender, EventArgs e)
        {
            AxisMoveConfirm(Axis_Y, din_上方TakeImageMacY.Value);
            Axis_Y.MoveAbsPosBaseManual(din_上方TakeImageMacY.Value);
        }





        #endregion ========位置移动



        private void btn_获取下方相机拍照位置_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要获取当前位置么？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            din_下方TakeImgMacX.Value = Axis_X.GetCurrentPos();
            din_下方TakeImgMacY.Value = Axis_Y.GetCurrentPos();
        }

        private void btn_获取上方相机拍照位置_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要获取当前位置么？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            din_上方TakeImageMacX.Value = Axis_X.GetCurrentPos();
            din_上方TakeImageMacY.Value = Axis_Y.GetCurrentPos();
        }

        //记录 取料位置
        private void btn_TipAttachPos_Click(object sender, EventArgs e)
        {
            din_AttachCalibrationX.Value = Axis_X.GetCurrentPos();
            din_AttachCalibrationY.Value = Axis_Y.GetCurrentPos();
        }

        private void btn_获取取料Z位置_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要获取当前位置么？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            din_AttachCalibrationZ.Value = Axis_Z.GetCurrentPos();
        }

        private void lab_放料Z轴位置_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(Form_Main.Instance(), "确定要移动么？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            Axis_Z.MoveAbsPosBaseSetSpeed(din_AttachCalibrationZ.Value, din_标定Z轴取料速度.Value);
        }



        public void UpdateBtnColor一键取菲林片()
        {
            //if (InvokeRequired)
            //{
            //    BeginInvoke(new Update一键取菲林片Delegate(UpdateBtnColor一键取菲林片), new object[] { });
            //    return;
            //}
            //btn_一键取菲林片.BackColor = Color.Gray;
        }

        public void UpdateBtnColor一键验证(int n吸嘴Index,int n验证点Index)
        {
            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new UpdateDataDelegate(UpdateBtnColor一键验证), new object[] { n吸嘴Index, n验证点Index });
                    return;
                }
           

                din_下方相机识别图像坐标X_精度验证.Value = Math.Round(MetroCircle_下方.out_Col, 3);
                din_下方相机识别图像坐标Y_精度验证.Value = Math.Round(MetroCircle_下方.out_Row, 3);

                din_上方相机识别图像坐标X_精度验证.Value = Math.Round(MetroCircle_上方.out_Col, 3);
                din_上方相机识别图像坐标Y_精度验证.Value = Math.Round(MetroCircle_上方.out_Row, 3);
      

                UpdateTopImgShow();
                UpdateBottomImgShow();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        [DllImport("User32.dll")]
        private static extern Int32 SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        public const int WM_VSCROLL = 0x0115;//垂直滚动条消息
        public const int SB_LINEDOWN = 1;//向下滚动一行
        public const int SB_PAGEDOWN = 3;//向下滚动一页
        public const int SB_BOTTOM = 7;//滚动到最底部

        public void UpdateProductLog(string ProductLog)
        {
            try
            {
                Monitor.Enter(this.listBox1);
                if (listBox1.Items.Count >= 1000)
                {
                    listBox1.Items.Clear();
                }
                ProductLog = DateTime.Now.ToString("HH:mm:ss") + ">> " + ProductLog;
                this.listBox1.Items.Add(ProductLog);
                SendMessage(listBox1.Handle, WM_VSCROLL, SB_LINEDOWN, 0);  //定位到最下面一行

                //this.lbx_AutoRunLog.Items.Insert(0, ProductLog);
                string str一级文件夹 = Para_System.strPath_保存日志路径;
                if (Directory.Exists(str一级文件夹) == false)
                {
                    Directory.CreateDirectory(str一级文件夹);
                }
                string str二级文件夹 = Para_System.strPath_保存日志路径 + "\\精度验证";
                if (Directory.Exists(str二级文件夹) == false)
                {
                    Directory.CreateDirectory(str二级文件夹);
                }
                //string str三级文件夹 = str二级文件夹 + "\\"+ DateTime.Now.ToString("yyyyMMdd");
                //if (Directory.Exists(str三级文件夹) == false)
                //{
                //    Directory.CreateDirectory(str三级文件夹);
                //}
                string strFileName = str二级文件夹 + "\\" + DateTime.Now.ToString("yyyyMMddHH") + ".ini";
                if (File.Exists(strFileName) == false)
                {
                    File.Create(strFileName).Dispose();
                }
                //IniOperate.Write("machinelog", "0", ProductLog, filenew);
                LogOperate.WriteLog(strFileName, ProductLog);
                Monitor.Exit(this.listBox1);
            }
            catch
            {

            }
        }

        public void UpdateTopImgShow()
        {
            try
            {
                //直接更新界面
                hwc_上方相机.HobjectToHimage(TopCamera.m_CamImg);//显示图像
                hwc_上方相机.DispObj(MetroCircle_上方.out_Cricle, "green");
                string str中心位置 = $"  X:{MetroCircle_上方.out_Col}   Y:{MetroCircle_上方.out_Row}";
                hwc_上方相机.DispTxt(str中心位置, "red", 10, 10, 12);
                hwc_上方相机.DispCross("green", MetroCircle_上方.out_Row, MetroCircle_上方.out_Col, 50, 0);
            }
            catch (Exception ex)
            {
                string str = ex.StackTrace;
            }
        }
        public void UpdateBottomImgShow()
        {
            try
            {
                //直接更新界面
                hwc_下方相机.HobjectToHimage(BottomCamera.m_CamImg);//显示图像
                hwc_下方相机.DispObj(MetroCircle_下方.out_Cricle, "green");
                string str中心位置 = $"  X:{MetroCircle_下方.out_Col}   Y:{MetroCircle_下方.out_Row}";
                hwc_下方相机.DispTxt(str中心位置, "red", 10, 10, 12);
                hwc_下方相机.DispCross("green", MetroCircle_下方.out_Row, MetroCircle_下方.out_Col, 50, 0);
            }
            catch (Exception ex)
            {
                string str = ex.StackTrace;
            }
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            lab_吸嘴拍照位置X.BackColor = Math.Abs(Axis_X.m_NowPosMm - din_下方TakeImgMacX.Value) <= Axis_X.m_AllowDeviation ? Color.LightGreen : Color.Transparent;
            lab_吸嘴拍照位置Y.BackColor = Math.Abs(Axis_Y.m_NowPosMm - din_下方TakeImgMacY.Value) <= Axis_Y.m_AllowDeviation ? Color.LightGreen : Color.Transparent;
            lab_吸嘴拍照位置Z.BackColor = Math.Abs(Axis_Z.m_NowPosMm - din_下方TakeImgMacZ.Value) <= Axis_Z.m_AllowDeviation ? Color.LightGreen : Color.Transparent;

            lab_吸嘴放料位置X.BackColor = Math.Abs(Axis_X.m_NowPosMm - din_AttachCalibrationX.Value) <= Axis_X.m_AllowDeviation ? Color.LightGreen : Color.Transparent;
            lab_吸嘴放料位置Y.BackColor = Math.Abs(Axis_Y.m_NowPosMm - din_AttachCalibrationY.Value) <= Axis_Y.m_AllowDeviation ? Color.LightGreen : Color.Transparent;
            lab_取料Z轴位置.BackColor = Math.Abs(Axis_Z.m_NowPosMm - din_AttachCalibrationZ.Value) <= Axis_Z.m_AllowDeviation ? Color.LightGreen : Color.Transparent;

            lab_上方相机拍照位置X.BackColor = Math.Abs(Axis_X.m_NowPosMm - din_上方TakeImageMacX.Value) <= Axis_X.m_AllowDeviation ? Color.LightGreen : Color.Transparent;
            lab_上方相机拍照位置Y.BackColor = Math.Abs(Axis_Y.m_NowPosMm - din_上方TakeImageMacY.Value) <= Axis_Y.m_AllowDeviation ? Color.LightGreen : Color.Transparent;
            lab_上方相机拍照位置Z.BackColor = Math.Abs(Axis_Z.m_NowPosMm - din_上方TakeImageMacZ.Value) <= Axis_Z.m_AllowDeviation ? Color.LightGreen : Color.Transparent;

            btn_吸嘴真空.BackColor = MainData.Output_G1前搬运动点阀.Value ? Color.LightGreen : Color.Transparent;
        }




        private void btn_绘制圆_圆定位_Click(object sender, EventArgs e)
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
                    TipCamCaliCircle.createCircle(BottomCamera.ImgWidth / 2, BottomCamera.ImgHeight / 2, 100);
                    TipCamController.setDrawColor("red", "green", "blue");
                    TipCamController.setROIShape(TipCamCaliCircle);
                    TipCamController.mouseDownAction(BottomCamera.ImgWidth / 2, BottomCamera.ImgHeight / 2);
                    TipCamController.setROIMode(ROIController.MODE_ROI_NONE);
                }
            }
            catch (Exception err)
            {
                string str = err.StackTrace;
                Form_Main.Instance().ShowMessage("绘制错误catch！");
            }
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

                GetMetroCirclePara_下方();

                //通过卡尺 求模板形心
                HHomMat2D hom_Mat = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));
                bool bRst = MetroCircle_下方.FindPosBaseCircleMetro(TipImg, hom_Mat);
                //清除窗口
                TipCamHW.SetLineStyle(new HTuple());
                hwc_下方相机.HobjectToHimage(TipImg);

                if (bRst)
                {
                    //显示 圆形轮廓
                    hwc_下方相机.DispObj(MetroCircle_下方.out_Cricle, "green", false);
                    //再显示 圆形卡尺
                    hwc_下方相机.DispObj(MetroCircle_下方.out_Metro, "red", false);
                    //显示中心的十字标记
                    hwc_下方相机.DispCross("red", MetroCircle_下方.out_Row, MetroCircle_下方.out_Col, 50, 0);
                    string str = "识别中心：" + "   ImgX:" + MetroCircle_下方.out_Col.ToString("0.000") + "   ImgY:" + MetroCircle_下方.out_Row.ToString("0.000");
                    hwc_下方相机.DispTxt(str, "red", 0, 10, 14);
                    string str1 = "半径：" + MetroCircle_下方.out_Radius.ToString("0.000");
                    hwc_下方相机.DispTxt(str1, "red", 200, 20, 14);

                    din_下方相机识别图像坐标X_精度验证.Value = Math.Round(MetroCircle_下方.out_Col, 3);
                    din_下方相机识别图像坐标Y_精度验证.Value = Math.Round(MetroCircle_下方.out_Row, 3);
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

        private void GetMetroCirclePara_下方()
        {
            MetroCircle_下方.ht_InCirclePara = TipCamCaliCircle.getROIData();

            MetroCircle_下方.m_Height = din_半高_圆定位_下方.Value;
            MetroCircle_下方.m_Width = din_半宽_圆定位_下方.Value;
            MetroCircle_下方.m_dThrdVal = din_阈值_圆定位_下方.Value;
            MetroCircle_下方.m_MeasureNum = iin_点数_圆定位_下方.Value;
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

        private void GetMetroCirclePara_上方()
        {
            MetroCircle_上方.ht_InCirclePara = TrayCamCaliCircle.getROIData();

            MetroCircle_上方.m_Height = din_半高_圆定位_上方.Value;
            MetroCircle_上方.m_Width = din_半宽_圆定位_上方.Value;
            MetroCircle_上方.m_dThrdVal = din_阈值_圆定位_上方.Value;
            MetroCircle_上方.m_MeasureNum = iin_点数_圆定位_上方.Value;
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

        private void btn_吸嘴相机拍照_Click(object sender, EventArgs e)
        {
            if (!BottomCamera.m_IsOpen)
            {
                MessageBox.Show("相机未连接！");
                return;
            }
            try
            {
                BottomCamera.m_bGetImgFinish = false;

                m_CaliPara.d曝光_下方 = iin_下方相机曝光.Value;
                m_CaliPara.d增益_下方 = iin_下方相机增益.Value;

                BottomCamera.SetExpourseTime(m_CaliPara.d曝光_下方);
                BottomCamera.SetGain(m_CaliPara.d增益_下方);

                BottomCamera.StopGrab();
                BottomCamera.SetTrigerMode(1);
                BottomCamera.StartGrab();
                BottomCamera.SoftTrigger();
      

                btn_下方相机拍照.Enabled = false;

                bool bFlag = true;
                Task.Run(() =>
                {
                    while (bFlag)
                    {
                        if (BottomCamera.m_bGetImgFinish)
                        {
                            BottomCamera.m_bGetImgFinish = false;
                            l_Timer.ReSet();
                            bFlag = false;

                            TipImg = BottomCamera.m_BeforeImg.CopyImage();
                            TipCamHWC.resetAll();
                            TipCamHWC.repaint();
                            hwc_下方相机.HobjectToHimage(TipImg);
                            UpdateBtn();
                        }
                        else
                        {
                            if (l_Timer.DelayMs(3000))
                            {
                                bFlag = false;
                                C_MessageBoxTimeOut.Show("超时!", "提示", 600);
                                UpdateBtn();
                            }
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                string str = ex.StackTrace;

            }
        }

        public void UpdateBtn()
        {
            if (this.InvokeRequired)
            {
                DelegateUpdateBtn d = new DelegateUpdateBtn(UpdateBtn);
                BeginInvoke(d, new Object[] { });
                return;
            }
            btn_下方相机拍照.Enabled = true;
        }

        public void UpdateBtn2()
        {
            if (this.InvokeRequired)
            {
                DelegateUpdateBtn d = new DelegateUpdateBtn(UpdateBtn2);
                BeginInvoke(d, new Object[] { });
                return;
            }
            btn_上方相机拍照.Enabled = true;
        }


        TimeDelay l_Timer = new TimeDelay();
        private void btn_上方相机拍照_Click(object sender, EventArgs e)
        {
            if(!TopCamera.m_IsOpen)
            {
                MessageBox.Show("相机未连接！");
                return;
            }
            try
            {
                TopCamera.m_bGetImgFinish = false;

                m_CaliPara.d曝光_上方 = iin_上方相机曝光.Value; 
                m_CaliPara.d增益_上方 = iin_上方相机增益.Value;

                TopCamera.SetExpourseTime(m_CaliPara.d曝光_上方);
                TopCamera.SetGain(m_CaliPara.d增益_上方);
                TopCamera.StopGrab();
                TopCamera.SetTrigerMode(1);
                TopCamera.StartGrab();
                TopCamera.SoftTrigger();

                btn_上方相机拍照.Enabled = false;

                bool bFlag = true;
                Task.Run(() =>
                {
                    while (bFlag)
                    { 
                        if (TopCamera.m_bGetImgFinish)
                        {
                            l_Timer.ReSet();
                            TopCamera.m_bGetImgFinish = false;
                            bFlag = false;

                            TrayImg = TopCamera.m_BeforeImg.CopyImage();
                            TrayCamHWC.resetAll();
                            TrayCamHWC.repaint();
                            hwc_上方相机.HobjectToHimage(TrayImg);

                            UpdateBtn2();
                        }
                        else
                        {
                            if (l_Timer.DelayMs(3000))
                            {
                                bFlag = false;
                                C_MessageBoxTimeOut.Show("超时!", "提示", 600);
                                UpdateBtn2();
                            }
                        }
                    }
                });
          
            }
            catch (Exception ex)
            {
                string str = ex.StackTrace;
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

                hwc_上方相机.HobjectToHimage(TrayImg);

                HTuple ht = TrayCamCaliCircle.getROIData();
                TrayCamController = this.hwc_上方相机.viewWindow._roiController;
                if (ht[0].D != 0.0 && ht[1].D != 0.0 && ht[2].D != 0.0)
                {
                    TrayCamController.setDrawColor("red", "green", "blue");
                    TrayCamController.setROIShape(TrayCamCaliCircle);
                    TrayCamController.mouseDownAction(ht[1].D, ht[0].D);
                    TrayCamController.setROIMode(ROIController.MODE_ROI_NONE);
                }
                else
                {
                    TrayCamCaliCircle.createCircle(TopCamera.ImgWidth / 2, TopCamera.ImgHeight / 2, 100);
                    TrayCamController.setDrawColor("red", "green", "blue");
                    TrayCamController.setROIShape(TrayCamCaliCircle);
                    TrayCamController.mouseDownAction(TopCamera.ImgWidth / 2, TopCamera.ImgHeight / 2);
                    TrayCamController.setROIMode(ROIController.MODE_ROI_NONE);
                }
            }
            catch (Exception err)
            {
                string str = err.StackTrace;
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

                GetMetroCirclePara_上方();
                //通过卡尺 求模板形心
                HHomMat2D hom_Mat = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));
                bool bRst = MetroCircle_上方.FindPosBaseCircleMetro(TrayImg, hom_Mat);
                //清除窗口
                TrayCamHW.SetLineStyle(new HTuple());
                hwc_上方相机.HobjectToHimage(TrayImg);

                if (bRst)
                {
                    //显示 圆形轮廓
                    hwc_上方相机.DispObj(MetroCircle_上方.out_Cricle, "green",false);
                    //再显示 圆形卡尺
                    hwc_上方相机.DispObj(MetroCircle_上方.out_Metro, "red", false);
                    //显示中心的十字标记
                    hwc_上方相机.DispCross("red", MetroCircle_上方.out_Row, MetroCircle_上方.out_Col, 50, 0);
                    string str = "识别中心：" + "   ImgX:" + MetroCircle_上方.out_Col.ToString("0.000") + "   ImgY:" + MetroCircle_上方.out_Row.ToString("0.000");
                    hwc_上方相机.DispTxt(str,"red", 0, 20, 14);
                    string str1 = "半径：" + MetroCircle_上方.out_Radius.ToString("0.000");
                    hwc_上方相机.DispTxt(str1, "red", 200, 20, 14);

                    din_上方相机识别图像坐标X_精度验证.Value = Math.Round(MetroCircle_上方.out_Col, 3);
                    din_上方相机识别图像坐标Y_精度验证.Value = Math.Round(MetroCircle_上方.out_Row, 3);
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

        private void btn_获取图像坐标_Click(object sender, EventArgs e)
        {
            din_BottomImgX.Value = Math.Round(MetroCircle_下方.out_Col, 3);
            din_BottomImgY.Value = Math.Round(MetroCircle_下方.out_Row, 3);
        }

        private void btn_获取图像坐标_上方_Click(object sender, EventArgs e)
        {
            din_TopImgX.Value = Math.Round(MetroCircle_上方.out_Col, 3);
            din_TopImgY.Value = Math.Round(MetroCircle_上方.out_Row, 3);
        }



        #region ===精度验证====
        private void btn_XY移动到取料拍照位置_Click(object sender, EventArgs e)
        {
            try
            {
                AxisMoveConfirm(Axis_X, m_CaliPara.BottomTakePhotoX);
                AxisMoveConfirm(Axis_Y, m_CaliPara.BottomTakePhotoY);
      
                Axis_X.MoveAbsPosBaseManual(m_CaliPara.BottomTakePhotoX);   //走拍照位置
                Axis_Y.MoveAbsPosBaseManual(m_CaliPara.BottomTakePhotoY);
            }
            catch (Exception ex)
            {
                MessageBox.Show("出错catch!");
            }

        }

        private void btn_Z移动到取料拍照位置_Click(object sender, EventArgs e)
        {
            try
            {
                AxisMoveConfirm(Axis_Z, m_CaliPara.BottomTakePhotoZ);
                Axis_Z.MoveAbsPosBaseSetSpeed(m_CaliPara.BottomTakePhotoZ, din_标定Z轴取料速度.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show("出错catch!");
            }
        }


        double BottomTakePhotoX =0;
        double BottomTakePhotoY = 0;
        double BottomImgX = 0;
        double BottomImgY = 0;

        double PutMacX1 = 0;
        double PutMacY1 = 0;
        double PutR1 = 0;
        double PutZ = 0;

        private void btn_计算放料位置_Click(object sender, EventArgs e)
        {
            BottomTakePhotoX = m_CaliPara.BottomTakePhotoX;
            BottomTakePhotoY = m_CaliPara.BottomTakePhotoY;

            BottomImgX = din_下方相机识别图像坐标X_精度验证.Value;  //方便手动修改
            BottomImgY = din_下方相机识别图像坐标Y_精度验证.Value;

            //Global.d上方拍照位X平台_精度验证 = din_预设上方拍照位置X平台_精度验证.Value;
            //Global.d上方拍照位X吸嘴_精度验证 = din_预设上方拍照位置X_精度验证.Value;
            //Global.d上方拍照位Y_精度验证 = din_预设上方拍照位置Y_精度验证.Value;

            //Global.d上方预设ImgX_精度验证 = din_预设上方图像位置X_精度验证.Value;
            //Global.d上方预设ImgY_精度验证 = din_预设上方图像位置Y_精度验证.Value;

            PutZ = din_AttachCalibrationZ.Value;

            //MainAlgo.AlgoTipPutPosEx(BottomTakePhotoX, BottomTakePhotoY, BottomImgX, BottomImgY, 0,
            //                        Global.d上方拍照位X吸嘴_精度验证, Global.d上方拍照位Y_精度验证, Global.d上方预设ImgX_精度验证, Global.d上方预设ImgY_精度验证, 0,
            //                         0, 0, 0,   //吸嘴1
            //                         MainData.TipABCDTeach[nTipIndex - 1], MainData.BottomCamArryABCD[nTipIndex - 1], MainData.TopCamArryABCD[nTipIndex - 1], MainData.RoatateArry[nTipIndex - 1], 1, 1,
            //                          ref PutMacX1, ref PutMacY1, ref PutR1);

            din_放料位置X.Value = Math.Round(PutMacX1, 3);
            din_放料位置Y.Value = Math.Round(PutMacY1, 3);

            double d轴X需要移动量 = din_放料位置X.Value - din_预设上方拍照位置X_精度验证.Value;
           // Global.d放料位X平台_精度验证 = Global.d上方拍照位X平台_精度验证 - d轴X需要移动量;
            //din_放料位置X平台.Value = Math.Round(Global.d放料位X平台_精度验证, 3);
        }

        private void btn_移动到放料位置_平台1_Click(object sender, EventArgs e)
        {
            AxisMoveConfirm(Axis_X, din_预设上方拍照位置X_精度验证.Value);
            AxisMoveConfirm(Axis_Y, din_放料位置Y.Value);

            Axis_X.MoveAbsPosBaseManual(din_预设上方拍照位置X_精度验证.Value);
            Axis_Y.MoveAbsPosBaseManual(din_放料位置Y.Value);
        }

  
        #endregion

        private void btn_吸嘴真空_Click(object sender, EventArgs e)
        {
            if (Output_Vacuum.Value)
            {
                Logic.SetOutPutOff(Output_Vacuum);
            }
            else
            {
                Logic.SetOutPutOn(Output_Vacuum);
            }
        }

        private void btn_修正示教位置_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(Form_Main.Instance(), "确定要修正上层数据么？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            //double dDx = din_示教偏差X.Value;
           // double dDy = din_示教偏差Y.Value;
            //din_AttachCalibrationX.Value = din_AttachCalibrationX.Value + dDx;
            //din_AttachCalibrationY.Value = din_AttachCalibrationY.Value + dDy;

           // din_示教偏差X.Value = 0;
            //din_示教偏差Y.Value = 0;
        }

        private void sld_上方相机曝光_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                double ExpourseTime = sld_上方相机曝光.Value;
                TopCamera.SetExpourseTime(ExpourseTime);
                iin_上方相机曝光.Value = sld_上方相机曝光.Value;
            }
            catch
            {
                Form_Main.Instance().ShowMessage("曝光调整 错误");
            }
        }

        private void sld_上方相机增益_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                double Gain = sld_上方相机增益.Value;
                TopCamera.SetGain(Gain);
                iin_上方相机增益.Value = sld_上方相机增益.Value;
            }
            catch
            {
                Form_Main.Instance().ShowMessage("增益调整 错误");
            }
        }

        private void sld_下方相机曝光_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                double ExpourseTime = sld_下方相机曝光.Value;
                BottomCamera.SetExpourseTime(ExpourseTime);
                iin_下方相机曝光.Value = sld_下方相机曝光.Value;
            }
            catch
            {
                Form_Main.Instance().ShowMessage("曝光调整 错误");
            }
        }

        private void sld_下方相机增益_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                double Gain = sld_下方相机增益.Value;
                BottomCamera.SetGain(Gain);
                iin_下方相机增益.Value = sld_下方相机增益.Value;
            }
            catch
            {
                Form_Main.Instance().ShowMessage("增益调整 错误");
            }
        }

        private void btn_Z移动到放料_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(Form_Main.Instance(), "确定要移动么？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            Axis_Z.MoveAbsPosBaseSetSpeed(din_AttachCalibrationZ.Value, din_标定Z轴取料速度.Value);
        }






        
        private void btn_计算放料位置2_Click(object sender, EventArgs e)
        {
            BottomTakePhotoX = m_CaliPara.BottomTakePhotoX;
            BottomTakePhotoY = m_CaliPara.BottomTakePhotoY;

            BottomImgX = din_下方相机识别图像坐标X_精度验证.Value;  //方便手动修改
            BottomImgY = din_下方相机识别图像坐标Y_精度验证.Value;

            //Global.d上方拍照位X平台_精度验证 = din_预设上方拍照位置2X平台_精度验证.Value;
            //Global.d上方拍照位X吸嘴_精度验证 = din_预设上方拍照位置2X_精度验证.Value;
            //Global.d上方拍照位Y_精度验证 = din_预设上方拍照位置2Y_精度验证.Value;

            //Global.d上方预设ImgX_精度验证 = din_预设上方图像位置X_精度验证.Value;
            //Global.d上方预设ImgY_精度验证 = din_预设上方图像位置Y_精度验证.Value;

            //PutZ = din_AttachCalibrationZ.Value;

            //MainAlgo.AlgoTipPutPosEx(BottomTakePhotoX, BottomTakePhotoY, BottomImgX, BottomImgY, 0,
            //                        Global.d上方拍照位X吸嘴_精度验证, Global.d上方拍照位Y_精度验证, Global.d上方预设ImgX_精度验证, Global.d上方预设ImgY_精度验证, 0,
            //                         0, 0, 0,   //吸嘴1
            //                         MainData.TipABCDTeach[nTipIndex - 1], MainData.BottomCamArryABCD[nTipIndex - 1], MainData.TopCamArryABCD[nTipIndex - 1], MainData.RoatateArry[nTipIndex - 1], 1, 1,
            //                          ref PutMacX1, ref PutMacY1, ref PutR1);

            //din_放料位置X.Value = Math.Round(PutMacX1, 3);
            //din_放料位置Y.Value = Math.Round(PutMacY1, 3);
            //double d轴X需要移动量 = din_放料位置X.Value - din_预设上方拍照位置X_精度验证.Value;
            //Global.d放料位X平台_精度验证 = Global.d上方拍照位X平台_精度验证 - d轴X需要移动量;
            //din_放料位置X平台.Value = Math.Round(Global.d放料位X平台_精度验证, 3);
        }



        private void iin_下方相机曝光_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (BottomCamera == null) return;
                double ExpourseTime = iin_下方相机曝光.Value;
                BottomCamera.SetExpourseTime(ExpourseTime);
                sld_下方相机曝光.Value = iin_下方相机曝光.Value; 
            }
            catch
            {
                Form_Main.Instance().ShowMessage("曝光调整 错误");
            }
        }

        private void iin_下方相机增益_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (BottomCamera == null) return;
                double Gain = iin_下方相机增益.Value;
                BottomCamera.SetGain(Gain);
                sld_下方相机增益.Value = iin_下方相机增益.Value;
            }
            catch
            {
                Form_Main.Instance().ShowMessage("增益调整 错误");
            }
        }

        private void iin_上方相机曝光_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (TopCamera == null) return;
                double ExpourseTime = iin_上方相机曝光.Value;
                TopCamera.SetExpourseTime(ExpourseTime);
                sld_上方相机曝光.Value = iin_上方相机曝光.Value;
            }
            catch
            {
                Form_Main.Instance().ShowMessage("曝光调整 错误");
            }
        }

        private void iin_上方相机增益_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (TopCamera == null) return;
                double Gain = iin_上方相机增益.Value;
                TopCamera.SetGain(Gain);
                sld_上方相机增益.Value = iin_上方相机增益.Value;
            }
            catch
            {
                Form_Main.Instance().ShowMessage("增益调整 错误");
            }
        }

        private void btn_XY移动到吸嘴拍照位置2_Click(object sender, EventArgs e)
        {
            try
            {
                AxisMoveConfirm(Axis_X, din_预设上方拍照位置2X_精度验证.Value);
                AxisMoveConfirm(Axis_Y, din_预设上方拍照位置2Y_精度验证.Value);
                //
                Axis_X.MoveAbsPosBaseManual(din_预设上方拍照位置2X_精度验证.Value);
                Axis_Y.MoveAbsPosBaseManual(din_预设上方拍照位置2Y_精度验证.Value);
                //平台X移动到原来的位置
                //Axis_平台X.MoveAbsPosBaseManual(din_预设上方拍照位置2X平台_精度验证.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show("出错catch!");
            }
        }

        private void btn_上方相机拍照位置Z_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要获取当前位置么？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            din_上方TakeImageMacZ.Value = Axis_Z.GetCurrentPos();
        }

        private void btn_吸嘴拍照位置Z_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要获取当前位置么？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            din_下方TakeImgMacZ.Value = Axis_Z.GetCurrentPos();
        }



        private void btn_ROIRectangle_Add_上方_Click(object sender, EventArgs e)
        {
            if (TopCamera.m_CamImg == null)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                ROIRec2_CreateModel_上方 = new ROIRectangle2();
                ROIRec2_CreateModel_上方.createRectangle2(TopCamera.ImgWidth / 2, TopCamera.ImgWidth / 2, 100, 100, 0);
                TrayCamController.setDrawColor("red", "green", "blue");
                TrayCamController.setROIShape(ROIRec2_CreateModel_上方);
                TrayCamController.mouseDownAction(TopCamera.ImgWidth / 2, TopCamera.ImgHeight / 2);
                TrayCamController.setROIMode(ROIController.MODE_ROI_POS);
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("创建模板区域错误catch！");
            }
        }
        private void btn_ROIRectangle_Dec_上方_Click(object sender, EventArgs e)
        {
            if (TopCamera.m_CamImg == null)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                ROIRec2_CreateModel_上方 = new ROIRectangle2();
                ROIRec2_CreateModel_上方.createRectangle2(TopCamera.ImgWidth / 2, TopCamera.ImgWidth / 2, 100, 100, 0);
                TrayCamController.setDrawColor("red", "green", "blue");
                TrayCamController.setROIShape(ROIRec2_CreateModel_上方);
                TrayCamController.mouseDownAction(TopCamera.ImgWidth / 2, TopCamera.ImgHeight / 2);
                TrayCamController.setROIMode(ROIController.MODE_ROI_NEG);
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("创建模板区域错误catch！");
            }
        }
        private void btn_ROICircle_Add_上方_Click(object sender, EventArgs e)
        {
            if (TopCamera.m_CamImg == null)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                ROICir_CreateModel_上方 = new ROICircle();
                ROICir_CreateModel_上方.createCircle(TopCamera.ImgWidth / 2, TopCamera.ImgWidth / 2, 100);
                TrayCamController.setDrawColor("red", "green", "blue");
                TrayCamController.setROIShape(ROICir_CreateModel_上方);
                TrayCamController.mouseDownAction(TopCamera.ImgWidth / 2, TopCamera.ImgHeight / 2);
                TrayCamController.setROIMode(ROIController.MODE_ROI_POS);
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("取料下视相机创建模板区域错误catch！");
            }
        }
        private void btn_ROICircle_Dec_上方_Click(object sender, EventArgs e)
        {
            if (TopCamera.m_CamImg == null)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                ROICir_CreateModel_上方 = new ROICircle();
                ROICir_CreateModel_上方.createCircle(TopCamera.ImgWidth / 2, TopCamera.ImgWidth / 2, 100);
                TrayCamController.setDrawColor("red", "green", "blue");
                TrayCamController.setROIShape(ROICir_CreateModel_上方);
                TrayCamController.mouseDownAction(TopCamera.ImgWidth / 2, TopCamera.ImgHeight / 2);
                TrayCamController.setROIMode(ROIController.MODE_ROI_NEG);
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("取料下视相机创建模板区域错误catch！");
            }
        }
        private void btn_CreateModel_上方_Click(object sender, EventArgs e)
        {
            if (TopCamera.m_CamImg == null)
            {
                Form_Main.Instance().ShowMessage("图像为空!");
                return;
            }
            if (this.hwc_上方相机.Image == null)
            {
                Form_Main.Instance().ShowMessage("没有加载图片！");
                return;
            }
            try
            {
                Get上方ModelPara();

                // 系统参数设置
                HOperatorSet.SetSystem("clip_region", "false");
                //获取 绘制模板区域
                HRegion ModelRegion = new HRegion();
                bool genROI = TrayCamController.defineModelROI();
                if (!genROI)
                {
                    Form_Main.Instance().ShowMessage("请先绘制ROI！");
                    return;
                }
                ModelRegion = TrayCamController.getModelRegion();
                HRegion paintRegion = this.hwc_上方相机.GetPaintRegion();
                if (paintRegion != null)
                {
                    HRegion interRoi = ModelRegion.Intersection(paintRegion);
                    ModelRegion = ModelRegion.Difference(interRoi);
                }

                HTuple RowRef, ColRef;   //创建出来的轮廓 ，仿射变换以后的位置
                HXLDCont CurModelCont;
                //创建模板
                SModel_上方.CreateShapeModel(TopCamera.m_CamImg, ModelRegion, out CurModelCont, out RowRef, out ColRef);

                SModel_上方.OriginalRow = RowRef.D;
                SModel_上方.OriginalCol = ColRef.D;
                SModel_上方.StandRow = RowRef.D;
                SModel_上方.StandCol = ColRef.D;

                //dIn_StandRow.Value = ShModMatch.StandRow;
                //dIn_StandCol.Value = ShModMatch.StandCol;

                hwc_上方相机.ClearWindow();
                hwc_上方相机.HobjectToHimage(TopCamera.m_CamImg);
                hwc_上方相机.DispObj(CurModelCont, "green");
                hwc_上方相机.DispTxt("创建模板成功", "red", 100, 100, 15);
                hwc_上方相机.DispTxt("X：" + SModel_上方.StandCol.ToString("0.00") + "   Y：" + SModel_上方.StandRow.ToString("0.00"), "red", 200, 100, 15);
            }
            catch
            {
                Form_Main.Instance().ShowMessage("创建模板失败catch！");
            }
        }
        private void btn_FindModel_上方_Click(object sender, EventArgs e)
        {
            try
            {
                if (TopCamera.m_CamImg.Key == IntPtr.Zero)
                {
                    Form_Main.Instance().ShowMessage("图像为空!");
                    return;
                }

                HImage Img = TopCamera.m_CamImg.CopyImage();  //CopyImg,激活halcon的内存
                Get上方ModelPara();//然后获取ROI

                HRegion roi = new HRegion();
                roi.GenRectangle1(0.0, 0.0, TopCamera.ImgHeight - 1, TopCamera.ImgWidth - 1);
                //bool bRet = SModel_上方.FindShapeModel(Img, roi);
                //if (bRet == false)
                //{
                //    hwc_上方相机.HobjectToHimage(TopCamera.m_CamImg);//显示图像
                //    Form_Main.Instance().ShowMessage("模板定位NG！");
                //    return;
                //}
                //直接更新界面
                hwc_上方相机.HobjectToHimage(TopCamera.m_CamImg);//显示图像
                hwc_上方相机.DispObj(SModel_上方.out_TransContCheck, "green");
                string str模板位置 = "  X:" + SModel_上方.out_Col.ToString("#0.000") + "   " + "Y:" + SModel_上方.out_Row.ToString("#0.000");
                hwc_上方相机.DispTxt(str模板位置, "red", 10, 10, 12);
                hwc_上方相机.DispCross("green", SModel_上方.out_Row, SModel_上方.out_Col, 50, 0);
            }
            catch
            {
                Form_Main.Instance().ShowMessage("查找模板失败catch！");
            }
        }



        private void btn_ROIRectangle_Add_下方_Click(object sender, EventArgs e)
        {
            if (BottomCamera.m_CamImg == null)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                ROIRec2_CreateModel_下方 = new ROIRectangle2();
                ROIRec2_CreateModel_下方.createRectangle2(BottomCamera.ImgWidth / 2, BottomCamera.ImgWidth / 2, 100, 100, 0);
                TipCamController.setDrawColor("red", "green", "blue");
                TipCamController.setROIShape(ROIRec2_CreateModel_下方);
                TipCamController.mouseDownAction(BottomCamera.ImgWidth / 2, BottomCamera.ImgHeight / 2);
                TipCamController.setROIMode(ROIController.MODE_ROI_POS);
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("创建模板区域错误catch！");
            }
        }
        private void btn_ROIRectangle_Dec_下方_Click(object sender, EventArgs e)
        {
            if (BottomCamera.m_CamImg == null)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                ROIRec2_CreateModel_下方 = new ROIRectangle2();
                ROIRec2_CreateModel_下方.createRectangle2(BottomCamera.ImgWidth / 2, BottomCamera.ImgWidth / 2, 100, 100, 0);
                TipCamController.setDrawColor("red", "green", "blue");
                TipCamController.setROIShape(ROIRec2_CreateModel_下方);
                TipCamController.mouseDownAction(BottomCamera.ImgWidth / 2, BottomCamera.ImgHeight / 2);
                TipCamController.setROIMode(ROIController.MODE_ROI_NEG);
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("创建模板区域错误catch！");
            }
        }
        private void btn_ROICircle_Add_下方_Click(object sender, EventArgs e)
        {
            if (BottomCamera.m_CamImg == null)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                ROICir_CreateModel_下方 = new ROICircle();
                ROICir_CreateModel_下方.createCircle(BottomCamera.ImgWidth / 2, BottomCamera.ImgWidth / 2, 100);
                TipCamController.setDrawColor("red", "green", "blue");
                TipCamController.setROIShape(ROICir_CreateModel_下方);
                TipCamController.mouseDownAction(BottomCamera.ImgWidth / 2, BottomCamera.ImgHeight / 2);
                TipCamController.setROIMode(ROIController.MODE_ROI_POS);
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("取料下视相机创建模板区域错误catch！");
            }
        }
        private void btn_ROICircle_Dec_下方_Click(object sender, EventArgs e)
        {
            if (BottomCamera.m_CamImg == null)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                ROICir_CreateModel_下方 = new ROICircle();
                ROICir_CreateModel_下方.createCircle(BottomCamera.ImgWidth / 2, BottomCamera.ImgWidth / 2, 100);
                TipCamController.setDrawColor("red", "green", "blue");
                TipCamController.setROIShape(ROICir_CreateModel_下方);
                TipCamController.mouseDownAction(BottomCamera.ImgWidth / 2, BottomCamera.ImgHeight / 2);
                TipCamController.setROIMode(ROIController.MODE_ROI_NEG);
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("取料下视相机创建模板区域错误catch！");
            }
        }
        private void btn_CreateModel_下方_Click(object sender, EventArgs e)
        {
            if (BottomCamera.m_CamImg == null)
            {
                Form_Main.Instance().ShowMessage("图像为空!");
                return;
            }
            if (this.hwc_下方相机.Image == null)
            {
                Form_Main.Instance().ShowMessage("没有加载图片！");
                return;
            }
            try
            {
                Get下方ModelPara();

                // 系统参数设置
                HOperatorSet.SetSystem("clip_region", "false");
                //获取 绘制模板区域
                HRegion ModelRegion = new HRegion();
                bool genROI = TipCamController.defineModelROI();
                if (!genROI)
                {
                    Form_Main.Instance().ShowMessage("请先绘制ROI！");
                    return;
                }
                ModelRegion = TipCamController.getModelRegion();
                HRegion paintRegion = this.hwc_下方相机.GetPaintRegion();
                if (paintRegion != null)
                {
                    HRegion interRoi = ModelRegion.Intersection(paintRegion);
                    ModelRegion = ModelRegion.Difference(interRoi);
                }

                HTuple RowRef, ColRef;   //创建出来的轮廓 ，仿射变换以后的位置
                HXLDCont CurModelCont;
                //创建模板
                SModel_下方.CreateShapeModel(BottomCamera.m_CamImg, ModelRegion, out CurModelCont, out RowRef, out ColRef);

                SModel_下方.OriginalRow = RowRef.D;
                SModel_下方.OriginalCol = ColRef.D;
                SModel_下方.StandRow = RowRef.D;
                SModel_下方.StandCol = ColRef.D;

                //dIn_StandRow.Value = ShModMatch.StandRow;
                //dIn_StandCol.Value = ShModMatch.StandCol;

                hwc_下方相机.ClearWindow();
                hwc_下方相机.HobjectToHimage(BottomCamera.m_CamImg);
                hwc_下方相机.DispObj(CurModelCont, "green");
                hwc_下方相机.DispTxt("创建模板成功", "red", 100, 100, 15);
                hwc_下方相机.DispTxt("X：" + SModel_下方.StandCol.ToString("0.00") + "   Y：" + SModel_下方.StandRow.ToString("0.00"), "red", 200, 100, 15);
            }
            catch
            {
                Form_Main.Instance().ShowMessage("创建模板失败catch！");
            }
        }
        private void btn_FindModel_下方_Click(object sender, EventArgs e)
        {
            try
            {
                if (BottomCamera.m_CamImg.Key == IntPtr.Zero)
                {
                    Form_Main.Instance().ShowMessage("图像为空!");
                    return;
                }

                HImage Img = BottomCamera.m_CamImg.CopyImage();  //CopyImg,激活halcon的内存
                Get下方ModelPara();//然后获取ROI

                HRegion roi = new HRegion();
                roi.GenRectangle1(0.0, 0.0,BottomCamera.ImgHeight - 1, BottomCamera.ImgWidth - 1);
                //bool bRet = SModel_下方.FindShapeModel(Img, roi);
                //if (bRet == false)
                //{
                //    hwc_下方相机.HobjectToHimage(BottomCamera.m_CamImg);//显示图像
                //    Form_Main.Instance().ShowMessage("模板定位NG！");
                //    return;
                //}
                //直接更新界面
                hwc_下方相机.HobjectToHimage(BottomCamera.m_CamImg);//显示图像
                hwc_下方相机.DispObj(SModel_下方.out_TransContCheck, "green");
                string str模板位置 = "  X:" + SModel_下方.out_Col.ToString("#0.000") + "   " + "Y:" + SModel_下方.out_Row.ToString("#0.000");
                hwc_下方相机.DispTxt(str模板位置, "red", 10, 10, 12);
                hwc_下方相机.DispCross("green", SModel_下方.out_Row, SModel_下方.out_Col, 50, 0);
            }
            catch
            {
                Form_Main.Instance().ShowMessage("查找模板失败catch！");
            }
        }

        private void superTabControlPanel5_Click(object sender, EventArgs e)
        {

        }

        private void btn_总测试_上方_Click(object sender, EventArgs e)
        {
            try
            {
                if (TopCamera.m_CamImg.Key == IntPtr.Zero)
                {
                    Form_Main.Instance().ShowMessage("图像为空!");
                    return;
                }

                HImage Img = TopCamera.m_CamImg.CopyImage();  //CopyImg,激活halcon的内存
                Get上方ModelPara();//然后获取ROI
                Get上方MetroCirclePara();


                HRegion roi = new HRegion();
                roi.GenRectangle1(0.0, 0.0, TopCamera.ImgHeight - 1, TopCamera.ImgWidth - 1);
                ////bool bRet = SModel_上方.FindShapeModel(Img, roi);
                //if (bRet == false)
                //{
                //    hwc_上方相机.HobjectToHimage(TopCamera.m_CamImg);//显示图像
                //    Form_Main.Instance().ShowMessage("模板定位NG！");
                //    return;
                //}


                SModel_上方.StandRow = SModel_上方.OriginalRow;
                SModel_上方.StandCol = SModel_上方.OriginalCol;

                HHomMat2D hom_Mat = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));    //仿射矩阵 初始值
                hom_Mat.VectorAngleToRigid(SModel_上方.StandRow, SModel_上方.StandCol, 0, SModel_上方.out_Row, SModel_上方.out_Col, 0);
                bool b卡尺定位OK = MetroCircle_上方.FindPosBaseCircleMetro(TopCamera.m_CamImg, hom_Mat);
                if (b卡尺定位OK == false)
                {
                    hwc_上方相机.HobjectToHimage(TopCamera.m_CamImg);//显示图像
                    Form_Main.Instance().ShowMessage("圆定位NG！");
                    return;
                }
                //直接更新界面
                hwc_上方相机.HobjectToHimage(TopCamera.m_CamImg);//显示图像
                hwc_上方相机.DispObj(MetroCircle_上方.out_Cricle, "green");
                string str模板位置 = $"  X:{MetroCircle_上方.out_Col}   Y:{MetroCircle_上方.out_Row}";
                hwc_上方相机.DispTxt(str模板位置, "red", 10, 10, 12);
                hwc_上方相机.DispCross("green", MetroCircle_上方.out_Row, MetroCircle_上方.out_Col, 50, 0);

                din_上方相机识别图像坐标X_精度验证.Value = Math.Round(MetroCircle_上方.out_Col, 3);
                din_上方相机识别图像坐标Y_精度验证.Value = Math.Round(MetroCircle_上方.out_Row, 3);
            }
            catch
            {
                Form_Main.Instance().ShowMessage("失败catch！");
            }
        }

        private void btn_总测试_下方_Click(object sender, EventArgs e)
        {
            try
            {
                if (BottomCamera.m_CamImg.Key == IntPtr.Zero)
                {
                    Form_Main.Instance().ShowMessage("图像为空!");
                    return;
                }

                HImage Img = BottomCamera.m_CamImg.CopyImage();  //CopyImg,激活halcon的内存
                Get下方ModelPara();//然后获取ROI
                Get下方MetroCirclePara();

                HRegion roi = new HRegion();
                roi.GenRectangle1(0.0, 0.0, BottomCamera.ImgHeight - 1, BottomCamera.ImgWidth - 1);
                //bool bRet = SModel_下方.FindShapeModel(Img, roi);
                //if (bRet == false)
                //{
                //    hwc_下方相机.HobjectToHimage(BottomCamera.m_CamImg);//显示图像
                //    Form_Main.Instance().ShowMessage("模板定位NG！");
                //    return;
                //}

                SModel_下方.StandRow = SModel_下方.OriginalRow;
                SModel_下方.StandCol = SModel_下方.OriginalCol;
                HHomMat2D hom_Mat = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));    //仿射矩阵 初始值
                hom_Mat.VectorAngleToRigid(SModel_下方.StandRow, SModel_下方.StandCol, 0, SModel_下方.out_Row, SModel_下方.out_Col, 0);
                bool b卡尺定位OK = MetroCircle_下方.FindPosBaseCircleMetro(BottomCamera.m_CamImg, hom_Mat);
                if (b卡尺定位OK == false)
                {
                    hwc_下方相机.HobjectToHimage(BottomCamera.m_CamImg);//显示图像
                    Form_Main.Instance().ShowMessage("圆定位NG！");
                    return;
                }

                //直接更新界面
                hwc_下方相机.HobjectToHimage(BottomCamera.m_CamImg);//显示图像
                hwc_下方相机.DispObj(MetroCircle_下方.out_Cricle, "green");
                string str模板位置 = $"  X:{MetroCircle_下方.out_Col}   Y:{MetroCircle_下方.out_Row}";
                hwc_下方相机.DispTxt(str模板位置, "red", 10, 10, 12);
                hwc_下方相机.DispCross("green", MetroCircle_下方.out_Row, MetroCircle_下方.out_Col, 50, 0);

                din_下方相机识别图像坐标X_精度验证.Value = Math.Round(MetroCircle_下方.out_Col, 3);
                din_下方相机识别图像坐标Y_精度验证.Value = Math.Round(MetroCircle_下方.out_Row, 3);
            }
            catch
            {
                Form_Main.Instance().ShowMessage("失败catch！");
            }
        }

        private void lab_上方相机拍照位置Z_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(Form_Main.Instance(), "确定要移动么？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            Axis_Z.MoveAbsPosBaseManual(din_上方TakeImageMacZ.Value);
        }

        private void lab_吸嘴拍照位置Z_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(Form_Main.Instance(), "确定要移动么？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            Axis_Z.MoveAbsPosBaseManual(din_下方TakeImgMacZ.Value);
        }

        private void din_放料Z速度_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index >= 0)
            {
                e.DrawBackground();
                Brush mybsh = Brushes.Black;
                // 第一行显示为 红色
                if (listBox1.Items[e.Index].ToString().Contains("验证") || listBox1.Items[e.Index].ToString().Contains("失败"))
                {
                    mybsh = Brushes.Red;
                }
                // 焦点框
                e.DrawFocusRectangle();
                //文本 
                e.Graphics.DrawString(listBox1.Items[e.Index].ToString(), e.Font, mybsh, e.Bounds, StringFormat.GenericDefault);
            }
        }
    }
}