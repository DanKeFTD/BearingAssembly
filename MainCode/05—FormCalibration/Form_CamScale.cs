using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HalconDotNet;
using AttachMachine.HardWare;
using ViewWindow.Model;
using System.Threading;
using MotionCardDll.YK;
using VisionTool;
using Tool;

namespace AttachMachine
{
    public partial class Form_CamScale : DevComponents.DotNetBar.Metro.MetroForm
    {

        private CameraHK Cam;          //海康相机
        public HWndCtrl HWC;
        public HWindow HW;
        public ROIController ROICont;
        public ROICircle ROICircle_Pixel = new ROICircle();

        //全局图像(原图)
        public HImage ho_BeforeImg = new HImage();
        //全局图像(转化以后的图像)
        public HImage ho_Img = new HImage();

        //计算像素尺寸
        private ROIRectangle2 ROIRec2_CreateModel_Pixel = new ROIRectangle2();
        public ShapeModelMatch ShModMatch_Pixel = new ShapeModelMatch();
        public YKAxis Axis = null;

        //运动像素尺寸时候，是否是Y移动
        public bool YBaseDir = false;

        int workindex = -1;
        public Form_CamScale()
        {
            InitializeComponent();
            HWC = this.hWindow_Final1.viewWindow._hWndCtrl;
            HW = this.hWindow_Final1.hWindowControl.HalconWindow;
            ROICont = this.hWindow_Final1.viewWindow._roiController;
            InitGrid();
            MainData.UserLogSetForm += UseLevelSetForm;

            cob_CameraSelect.Items.Clear();
       
            for (int i = 0; i < MainData.AllCamArry.Length; i++)
            {
                cob_CameraSelect.Items.Add($"{MainData.AllCamArry[i].m_camRemarks}");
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

        public void InitGrid()
        {
            try
            {
                int RowCount = MainData.AllCamArry.Length;
                dwg_CamScale.Rows.Add(RowCount);
                for (int i = 0; i < MainData.AllCamArry.Length; i++)
                {
                    dwg_CamScale.Rows[i].Cells[0].Value = i + 1;
                    dwg_CamScale.Rows[i].Cells[1].Value = MainData.AllCamArry[i].m_camRemarks;
                    dwg_CamScale.Rows[i].Cells[2].Value = MainData.AllCamArry[i].dScale;
                }
                //初始化完成以后，不向用户显示添加行的选项
                dwg_CamScale.AllowUserToAddRows = false;
                //不允许用户调整列的排列顺序
                this.dwg_CamScale.AllowUserToOrderColumns = false;
                //不允许用户调整列的大小
                this.dwg_CamScale.AllowUserToResizeColumns = false;
                //不允许用户调整行的大小
                this.dwg_CamScale.AllowUserToResizeRows = false;
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }

        private void cob_CameraSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cob_CameraSelect.SelectedIndex >= 0)
            {
                workindex = cob_CameraSelect.SelectedIndex;
                Cam = MainData.AllCamArry[cob_CameraSelect.SelectedIndex];
                dIn_PixelSize.Value = Cam.dScale;
                d_CamerScale.Value = Cam.dScale;
                Axis = MainData.AllCamArryAxisX[workindex];
                ShowCameraIsConnect();
            }

        }
        public void ShowCameraIsConnect()
        {
            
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

                sld_Gain.Maximum = 30;
                sld_Gain.Minimum = 1;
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

        public void ShowParaToUI()
        {
            for (int i = 0; i < MainData.AllCamArry.Length; i++)
            {
                dwg_CamScale.Rows[i].Cells[2].Value = MainData.AllCamArry[i].dScale;
            }
        }
        public void GetParaFromUI()
        { 
        
            for (int i = 0; i < MainData.AllCamArry.Length; i++)
            {
                MainData.AllCamArry[i].dScale=Convert.ToDouble(dwg_CamScale.Rows[i].Cells[2].Value);
            }
        
        }

        public HWindowControl GetHWC()
        {
            return this.hWindow_Final1.hWindowControl;
        }

        private void Bt_drawCalReigon_Click(object sender, EventArgs e)
        {
            if (Cam == null || Cam.m_CamImg == null)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {

                HImage img = new HImage();
                img = Cam.m_BeforeImg.CopyImage();
                //HWC.resetAll();

                //绘制一个圆形，利用菲林片计算像素尺寸
                HWC.addIconicVar(img);
                ROICircle_Pixel.createCircle(Cam.ImgWidth / 2, Cam.ImgHeight / 2, 100);

                ROICont.setDrawColor("red", "green", "blue");
                ROICont.setROIShape(ROICircle_Pixel);
                ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                ROICont.setROIMode(ROIController.MODE_ROI_POS);

            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("创建区域错误catch！");
            }
        }

        private void Bt_GetStadyCamScale_Click(object sender, EventArgs e)
        {
            HTuple ht_measurelen1 = 20;
            HTuple ht_measurelen2 = 10;
            HTuple ht_thereshold = 30;
            HTuple ht_measurenums = 40;
            HTuple ht_transition = "all";

            double dRadius = 0;

            HTuple hv_Parameter1;
            HObject ho_CountourCircle = new HObject();
            HObject ho_CountourMetro = new HObject();
            ho_CountourCircle.GenEmptyObj();
            ho_CountourMetro.GenEmptyObj();
            double RowCheck1 = 0.0, ColumnCheck1 = 0.0;

            HTuple ht = ROICircle_Pixel.getROIData();
            bool bRst = MainData.FindPosBaseCircleMetro(Cam.m_BeforeImg, ht_measurelen1, ht_measurelen2, ht_thereshold, ht_measurenums, ht_transition, out ho_CountourCircle, out ho_CountourMetro, ht[0].D, ht[1].D, ht[2].D, out hv_Parameter1);

            if (bRst == false)
            {

                Form_Main.Instance().ShowMessage("像素当量计算失败！");
                return;
            }
            else
            {
                RowCheck1 = hv_Parameter1[0].D;
                ColumnCheck1 = hv_Parameter1[1].D;
                dRadius = hv_Parameter1[2].D;
            }
            HImage img = Cam.m_BeforeImg.CopyImage();

            this.hWindow_Final1.HobjectToHimage(img);
            //显示 圆形卡尺
            hWindow_Final1.DispObj(ho_CountourMetro, "red", false);
            //显示 圆形轮廓
            hWindow_Final1.DispObj(ho_CountourCircle, "green", false);
            //显示中心的十字标记
            hWindow_Final1.DispCross("red", RowCheck1, ColumnCheck1, 50, 0);
            //显示字符
            string str = "圆形半径：" + hv_Parameter1[2].D.ToString("0.000");
            hWindow_Final1.DispTxt(str, "red", 10, 10, 12);


            //显示像素尺寸
            d_CamerScale.Value = din_标定圆尺寸.Value / (2*dRadius);

            Form_Main.Instance().ShowMessage("像素当量测试成功！");
        }

        private void btn_DrawRec_PixelSize_Click(object sender, EventArgs e)
        {
            if (Cam.m_BeforeImg == null)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                HWC.addIconicVar(Cam.m_BeforeImg);
                ROIRec2_CreateModel_Pixel.createRectangle2(Cam.ImgWidth / 2, Cam.ImgHeight / 2, 100, 100, 0);
                
                ROICont.setDrawColor("red", "green", "blue");
                ROICont.setROIShape(ROIRec2_CreateModel_Pixel);
                ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                ROICont.setROIMode(ROIController.MODE_ROI_POS);
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("创建模板区域错误catch！");
            }
        }

        private void btn_CreateShapeModel_PixelSize_Click(object sender, EventArgs e)
        {
            ShModMatch_Pixel.m_nContrast_High = iin_PixelModelContrast.Value;
            ShModMatch_Pixel.m_nMinContrast = iin_PixelModelMinContrast.Value;
            ShModMatch_Pixel.m_nMinSize = iin_PixelModelMinSize.Value;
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


                //获取参数，创建模板
                ShModMatch_Pixel.m_dAngleStart = -5;
                ShModMatch_Pixel.m_dAngleExtent = 10;
                //ShModMatch_Pixel.m_nContrast = 30;
                //ShModMatch_Pixel.m_nMinContrast = 10;
                //ShModMatch_Pixel.m_nMinSize = 10;

                ShModMatch_Pixel.m_nFindNum = 1;
                ShModMatch_Pixel.m_dMiniScore = 0.6;


                HTuple CurRow, CurCol;   //创建出来的轮廓 ，仿射变换以后的位置
                HXLDCont CurModelCont;
                bool bRet = ShModMatch_Pixel.CreateShapeModel(Cam.m_BeforeImg, ModelReg, out CurModelCont, out CurRow, out CurCol);
                if (bRet == false)
                {
                    Form_Main.Instance().ShowMessage("创建模板失败！");
                    return;
                }

                HImage img = Cam.m_BeforeImg.CopyImage();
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
                HW.DispCross(CurRow[0].D, CurCol[0].D, 50, 0);

                HW.SetColor("red");
                HW.SetTposition(10, 10);
                HW.WriteString("模板中心：" + "   Row:" + CurRow[0].D.ToString("0.000") + "   " + "Column:" + CurCol[0].D.ToString("0.000"));
            }
            catch
            {
                //Form_Main.Instance().ShowMessag
             }
        }



        private delegate void ModifyValueDelegate(double CamScale, double RMS, double CamAngle);

        //==============================计算像素尺寸（中间变量）=======================
        public static bool b计算像素尺寸 = true;                     //线程标志位
        public static double MoveDis = 2;                            //位移距离
        public static bool bAlgoCamPixelSize = false;                //标志位：计算上视相机scale尺寸
        public static int nTakeImgCount = -1;   //拍照计数
        public static double[] AlgoCamPixelImgX = new double[5];     //计算像素尺寸时，用到的菲林片中心匹配数据（中间数据）  图像坐标
        public static double[] AlgoCamPixelImgY = new double[5];
        public static double[] AlgoCamPixelMacX = new double[5];     //计算像素尺寸时，用到的菲林片中心的  机械坐标(观察数据的稳定性)
        public static double[] AlgoCamPixelMacY = new double[5];
        public static double LineStartRow = 0.0;     //显示直线
        public static double LineStartCol = 0.0;
        public static double LineEndRow = 0.0;
        public static double LineEndCol = 0.0;

        public 计算像素尺寸Step AlgoPixelSizeStep = 计算像素尺寸Step.None;
        public enum 计算像素尺寸Step
        {
            Done = -2,    //
            None = -1,    //
            Step0 = 0,    //
            Step1 = 1,    //
            Step2 = 2,    //
            Step3 = 3,    //
            Step4 = 4,    //
            Step5,
            Step6,
            Step7,
            Step8,
            Step9,
            Step10,
            Step11,
            Step12,
            Step13,
            Step14,
            Step15,
            Error = 100,
        }

        #region ====================相机参数设置=========================
        private void sld_ExpTime_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                //Cam.m_CamPara.ExpourseTime = sld_ExpTime.Value;
                //Cam.SetExpourseTime(Cam.m_CamPara.ExpourseTime);

                Cam.SetExpourseTime(sld_ExpTime.Value);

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

                Cam.SetGain(sld_Gain.Value);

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

        #endregion
        private void ModifyValue(double CamScale, double RMS, double CamAngle)
        {
            try
            {
                if (InvokeRequired)
                {
                    ModifyValueDelegate d = new ModifyValueDelegate(ModifyValue);
                    this.BeginInvoke(d, new object[] { CamScale, RMS, CamAngle });
                    return;
                }
                //显示像素尺寸
                dIn_PixelSize.Value = CamScale;
                din_RMS.Value = RMS;
                din_CamAngle.Value = CamAngle;
            }
            catch
            {

            }
        }

        private void btn_计算像素尺寸_Click(object sender, EventArgs e)
        {
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun)
            {
                Form_Main.Instance().ShowMessage("设备在自动运行中，无法计算");
                return;
            }
            if (workindex < 0 || Axis == null)
            {
                Form_Main.Instance().ShowMessage("轴不存在");
                return;
            }

            if (b计算像素尺寸 == false)
            {
                
                MoveDis = iin_MoveDIs.Value < 0 ? 2 : iin_MoveDIs.Value;
                b计算像素尺寸 = true;
                btn_计算像素尺寸.TextColor = Color.Red;
            }
            else
            {
                b计算像素尺寸 = false;
                btn_计算像素尺寸.TextColor = Color.White;
                return;
            }

            if (MessageBox.Show($"确定要移动轴{Axis.m_strName}计算相机的像素点尺寸（Scale）么？", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1) != DialogResult.OK)
            {
                return;
            }
            this.AlgoPixelSizeStep = 计算像素尺寸Step.Step0;
            //设置相机为“软触发模式”
            Cam.StopGrab();
            Cam.SetTrigerMode(1);
            Cam.StartGrab();

            Thread thread = new Thread(Action =>
            {
                while (b计算像素尺寸)
                {
                    this.AlgoCamPixelSize(Axis, MoveDis);

                    if (AlgoPixelSizeStep == 计算像素尺寸Step.Done)
                    {
                        //计算Cam的Scale
                        double Scale1, Scale2, Scale3, Scale4, Scale5;
                        Scale1 = MoveDis / Math.Abs(AlgoCamPixelImgX[1] - AlgoCamPixelImgX[0]);
                        Scale2 = MoveDis / Math.Abs(AlgoCamPixelImgX[2] - AlgoCamPixelImgX[1]);
                        Scale3 = MoveDis / Math.Abs(AlgoCamPixelImgX[3] - AlgoCamPixelImgX[2]);
                        Scale4 = MoveDis / Math.Abs(AlgoCamPixelImgX[4] - AlgoCamPixelImgX[3]);
                        Scale5 = (2 * MoveDis) / Math.Abs(AlgoCamPixelImgX[3] - AlgoCamPixelImgX[1]);
                        Cam.dScale = (Scale1 + Scale2 + Scale3 + Scale4 + Scale5) / 5;

                        //计算 均方根值,
                        double[] dis = new double[4];
                        dis[0] = Math.Abs(AlgoCamPixelImgX[1] - AlgoCamPixelImgX[0]);
                        dis[1] = Math.Abs(AlgoCamPixelImgX[2] - AlgoCamPixelImgX[1]);
                        dis[2] = Math.Abs(AlgoCamPixelImgX[3] - AlgoCamPixelImgX[2]);
                        dis[3] = Math.Abs(AlgoCamPixelImgX[4] - AlgoCamPixelImgX[3]);
                        double dVerage = (dis[0] + dis[1] + dis[2] + dis[3]) / 4;
                        double[] d差值 = new double[4];
                        d差值[0] = dis[0] - dVerage;
                        d差值[1] = dis[1] - dVerage;
                        d差值[2] = dis[2] - dVerage;
                        d差值[3] = dis[3] - dVerage;
                        Cam.dRMS = Math.Sqrt((Math.Pow(d差值[0], 2.0) + Math.Pow(d差值[1], 2.0) + Math.Pow(d差值[2], 2.0) + Math.Pow(d差值[3], 2.0)) / 4);

                        //计算Cam的安装角度,并显示
                        HTuple ht_angle;
                        HOperatorSet.AngleLx(AlgoCamPixelImgY[3], AlgoCamPixelImgX[3], AlgoCamPixelImgY[1], AlgoCamPixelImgX[1], out ht_angle);
                        Cam.CamAngle = ht_angle.TupleDeg();

                        this.ModifyValue(Cam.dScale, Cam.dRMS, Cam.CamAngle);

                        b计算像素尺寸 = false;
                        btn_计算像素尺寸.TextColor = Color.White;
                        Form_Main.Instance().ShowMessage(" 计算成功！");
                    }
                    if (AlgoPixelSizeStep == 计算像素尺寸Step.Error)
                    {
                        b计算像素尺寸 = false;
                        btn_计算像素尺寸.TextColor = Color.White;
                        Form_Main.Instance().ShowMessage("计算失败！");
                    }
                }
            });
            thread.IsBackground = true;  //设置为后台线程 
            thread.Priority = ThreadPriority.Highest;   //设置 优先级 最高
            thread.Start();
        }

        public void AlgoCamPixelSize(YKAxis Axis, double distance)
        {
            bool bRst = false;
            switch (AlgoPixelSizeStep)
            {
                case 计算像素尺寸Step.Step0:
                    {
                        AlgoPixelSizeStep = 计算像素尺寸Step.Step1;
                    }
                    break;
                case 计算像素尺寸Step.Step1:  //第1次拍照
                    {
                        //单帧采图
                        Thread.Sleep(100);
                        nTakeImgCount = 0;
                        Cam.m_bGetImgFinish = false;
                        Cam.SoftTrigger();
                        //Thread.Sleep(1000);
                        AlgoPixelSizeStep = 计算像素尺寸Step.Step2;
                    }
                    break;
                case 计算像素尺寸Step.Step2:
                    {
                        if (Cam.m_bGetImgFinish)
                        {
                            bRst = AlgoPixelSizeInspectAndShow(GetHWC(), ShModMatch_Pixel, Cam);
                            if (Axis.m_bNormalStop)
                            {
                                if (bRst == true)
                                {
                                    double CurrentPos = Axis.GetCurrentPos();
                                    Axis.MoveAbsPosBaseManual(CurrentPos + distance);
                                    AlgoPixelSizeStep = 计算像素尺寸Step.Step3;
                                }
                                else
                                {
                                    b计算像素尺寸 = false;  //标志位
                                    nTakeImgCount = -1;
                                    AlgoPixelSizeStep = 计算像素尺寸Step.Error;
                                }
                            }
                        }
                    }
                    break;
                case 计算像素尺寸Step.Step3:      //第2次拍照
                    {
                        if (Axis.m_bInTarPos)
                        {
                            Thread.Sleep(100);
                            nTakeImgCount = 1;
                            Cam.m_bGetImgFinish = false;
                            Cam.SoftTrigger();
                            //Thread.Sleep(1000);
                            AlgoPixelSizeStep = 计算像素尺寸Step.Step4;
                        }
                    }
                    break;
                case 计算像素尺寸Step.Step4:
                    {
                        if (Cam.m_bGetImgFinish)
                        {
                            bRst = AlgoPixelSizeInspectAndShow(GetHWC(), ShModMatch_Pixel, Cam);
                            if (Axis.m_bInTarPos)
                            {
                                if (bRst == true)
                                {
                                    double CurrentPos = Axis.GetCurrentPos();
                                    Axis.MoveAbsPosBaseManual(CurrentPos - distance);
                                    AlgoPixelSizeStep = 计算像素尺寸Step.Step5;
                                }
                                else
                                {
                                    b计算像素尺寸 = false;  //标志位
                                    nTakeImgCount = -1;
                                    AlgoPixelSizeStep = 计算像素尺寸Step.Error;
                                }
                            }
                        }
                    }
                    break;
                case 计算像素尺寸Step.Step5:     //第3次拍照
                    {
                        if (Axis.m_bInTarPos)
                        {
                            Thread.Sleep(100);
                            nTakeImgCount = 2;
                            Cam.m_bGetImgFinish = false;
                            Cam.SoftTrigger();
                            AlgoPixelSizeStep = 计算像素尺寸Step.Step6;
                        }
                    }
                    break;
                case 计算像素尺寸Step.Step6:
                    {
                        if (Cam.m_bGetImgFinish)
                        {
                            bRst = AlgoPixelSizeInspectAndShow(GetHWC(), ShModMatch_Pixel, Cam);
                            if (Axis.m_bInTarPos)
                            {
                                if (bRst == true)
                                {
                                    double CurrentPos = Axis.GetCurrentPos();
                                    Axis.MoveAbsPosBaseManual(CurrentPos - distance);
                                    AlgoPixelSizeStep = 计算像素尺寸Step.Step7;
                                }
                                else
                                {
                                    b计算像素尺寸 = false;  //标志位
                                    nTakeImgCount = -1;
                                    AlgoPixelSizeStep = 计算像素尺寸Step.Error;
                                }
                            }
                        }
                    }
                    break;
                case 计算像素尺寸Step.Step7:  //第4次拍照
                    {
                        if (Axis.m_bInTarPos)
                        {
                            Thread.Sleep(100);
                            nTakeImgCount = 3;
                            Cam.m_bGetImgFinish = false;
                            Cam.SoftTrigger();
                            AlgoPixelSizeStep = 计算像素尺寸Step.Step8;
                        }
                    }
                    break;
                case 计算像素尺寸Step.Step8:
                    {
                        if (Cam.m_bGetImgFinish)
                        {
                            bRst = AlgoPixelSizeInspectAndShow(GetHWC(), ShModMatch_Pixel, Cam);
                            if (Axis.m_bInTarPos)
                            {
                                if (bRst == true)
                                {
                                    double CurrentPos = Axis.GetCurrentPos();
                                    Axis.MoveAbsPosBaseManual(CurrentPos + distance);
                                    AlgoPixelSizeStep = 计算像素尺寸Step.Step9;
                                }
                                else
                                {
                                    b计算像素尺寸 = false;  //标志位
                                    nTakeImgCount = -1;
                                    AlgoPixelSizeStep = 计算像素尺寸Step.Error;
                                }
                            }
                        }
                    }
                    break;
                case 计算像素尺寸Step.Step9:  //第5次拍照
                    {
                        if (Axis.m_bInTarPos)
                        {
                            Thread.Sleep(100);
                            nTakeImgCount = 4;
                            Cam.m_bGetImgFinish = false;
                            Cam.SoftTrigger();
                            AlgoPixelSizeStep = 计算像素尺寸Step.Step10;
                        }
                    }
                    break;
                case 计算像素尺寸Step.Step10:
                    {
                        if (Cam.m_bGetImgFinish)
                        {
                            bRst = AlgoPixelSizeInspectAndShow(GetHWC(), ShModMatch_Pixel, Cam);
                            if (Axis.m_bInTarPos)
                            {
                                if (bRst == true)
                                {
                                    AlgoPixelSizeStep = 计算像素尺寸Step.Step11;
                                }
                                else
                                {
                                    b计算像素尺寸 = false;  //标志位
                                    nTakeImgCount = -1;
                                    AlgoPixelSizeStep = 计算像素尺寸Step.Error;
                                }
                            }
                        }
                    }
                    break;
                case 计算像素尺寸Step.Step11:
                    {
                        if (true)
                        {
                            AlgoPixelSizeStep = 计算像素尺寸Step.Done;
                        }
                    }
                    break;

                default:
                    break;


            }
            TimeDelay.Delay(50);
            //  Thread.Sleep(50);
        }
        public  bool AlgoPixelSizeInspectAndShow(HWindowControl HWC, ShapeModelMatch shapemodel, CameraHK Cam)
        {
            bool bRst = false;
            try
            {
                double times = 0;
                double RowCheck = 0, ColumnCheck = 0, AngleCheck = 0, Score = 0;
                HXLDCont ModelRegionTrans = new HXLDCont();

                HRegion roi = new HRegion();
                roi.GenRectangle1((double)0, (double)0, Cam.ImgHeight, Cam.ImgWidth);
                bRst = shapemodel.FindShapeModel(Cam.m_BeforeImg, roi, ref RowCheck, ref ColumnCheck, ref AngleCheck, ref Score, ref ModelRegionTrans, ref times);
                //计算
                if (bRst == false)
                {
                    AlgoCamPixelImgX[nTakeImgCount] = Cam.ImgWidth / 2;
                    AlgoCamPixelImgY[nTakeImgCount] = Cam.ImgHeight / 2;
                    return false;
                }
                if (!YBaseDir)
                {
                    AlgoCamPixelImgX[nTakeImgCount] = ColumnCheck;
                    AlgoCamPixelImgY[nTakeImgCount] = RowCheck;

                }
                else 
                {
                    AlgoCamPixelImgX[nTakeImgCount] = RowCheck;
                    AlgoCamPixelImgY[nTakeImgCount] = ColumnCheck;
                }
                
                //显示
                HWC.HalconWindow.ClearWindow();
                HWC.HalconWindow.DispObj(Cam.m_BeforeImg);  //显示图像
                HWC.HalconWindow.SetColor("red");
                HWC.HalconWindow.SetDraw("margin");
                HWC.HalconWindow.DispObj(ModelRegionTrans);
                HWC.HalconWindow.DispObj(roi);
                //显示图像坐标
                for (int i = 0; i <= nTakeImgCount; i++)
                {
                    HWC.HalconWindow.SetTposition(10 + 80 * i, 10);
                    HWC.HalconWindow.WriteString("ImgX:" + AlgoCamPixelImgX[i].ToString("#0.000") +
                        "   " + "ImgY:" + AlgoCamPixelImgY[i].ToString("#0.000"));
                    HWC.HalconWindow.DispCross(AlgoCamPixelImgY[i], AlgoCamPixelImgX[i], 50, 0);
                }
                if (nTakeImgCount == 4)
                {
                    HWC.HalconWindow.SetColor("green");
                    HWC.HalconWindow.DispLine(AlgoCamPixelImgY[1], AlgoCamPixelImgX[1], AlgoCamPixelImgY[3], AlgoCamPixelImgX[3]);
                    HWC.HalconWindow.DispLine(AlgoCamPixelImgY[1], AlgoCamPixelImgX[1], AlgoCamPixelImgY[3], 1280);
                    HWC.HalconWindow.DispCross(AlgoCamPixelImgY[0], AlgoCamPixelImgX[0], 50, 0);
                    HWC.HalconWindow.DispCross(AlgoCamPixelImgY[1], AlgoCamPixelImgX[1], 50, 0);
                    HWC.HalconWindow.DispCross(AlgoCamPixelImgY[2], AlgoCamPixelImgX[2], 50, 0);
                    HWC.HalconWindow.DispCross(AlgoCamPixelImgY[3], AlgoCamPixelImgX[3], 50, 0);
                    HWC.HalconWindow.DispCross(AlgoCamPixelImgY[4], AlgoCamPixelImgX[4], 50, 0);
                }
                return true;
            }
            catch
            {
                return false;
            }

        }

        private void Bt_Update_Click(object sender, EventArgs e)
        {
            Cam.dScale = Math.Round(d_CamerScale.Value,5);
            this.ShowParaToUI();
        }

        private void Bt_UpdateScale_Click(object sender, EventArgs e)
        {
            Cam.dScale = Math.Round(dIn_PixelSize.Value,5);
            this.ShowParaToUI();
        }

        private void btn_SaveAll_Click(object sender, EventArgs e)
        {
            try
            {
                GetParaFromUI();
                string Path = Application.StartupPath + "\\MachineParameter" + "\\PixScale.ini";
                for (int i = 0; i < MainData.AllCamArry.Length; i++)
                {
                    IniOperate.Write($"{MainData.AllCamArry[i].m_camRemarks}", "CamScale", MainData.AllCamArry[i].dScale.ToString(), Path);
                }
                C_MessageBoxTimeOut.Show("参数保存成功", "提示", 600);
            }
            catch (Exception ex)
            {

                Form_Main.Instance().ShowMessage("参数保存失败catch！");
            }

           
        }

        private void Y轴移动_CheckedChanged(object sender, EventArgs e)
        {
            if (Y轴移动.Checked)
            {
                YBaseDir = true;
            }
            else 
            {
                YBaseDir = false;

            }
            
        }

        private void btn_OneShot_Click(object sender, EventArgs e)
        {
            if (Cam == null || !Cam.m_IsOpen)
            {
                Form_Main.Instance().ShowMessage("请选择相机,确认相机是否连接", 0);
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
                            this.hWindow_Final1.HobjectToHimage(Cam.m_BeforeImg);
                            ho_Img = Cam.m_BeforeImg.CopyImage();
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
            }
            catch
            {
                Form_Main.Instance().ShowMessage("相机拍照错误catch！");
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
                HWC.addIconicVar(ho_Img);
                HWC.resetAll();
                HWC.repaint();
            }
            catch { }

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
                            ho_BeforeImg.GetImageSize(out HTuple imgWidth, out HTuple imgHeight);

                            Cam.m_BeforeImg = ho_BeforeImg.CopyImage();
                            ho_Img = ho_BeforeImg.CopyImage();
                            this.hWindow_Final1.HobjectToHimage(ho_Img);
                        });
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void Bt_ZMoveZero_Click(object sender, EventArgs e)
        {
            double TaregetPos = 0;
            //if (MessageBox.Show($"轴_{MainData.AttachZ1.m_strName}:移动到目标：{TaregetPos} ", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            //{
            //    return;
            //}
            //MainData.AttachZ1.MoveAbsPosBaseManual(TaregetPos);
        }

        private void Bt_MoveZTarget_Click(object sender, EventArgs e)
        {
            //double TaregetPos = MotPara.PickPut.PhotoZ;
            //if (MessageBox.Show($"轴_{MainData.AttachZ1.m_strName}:移动到目标：{TaregetPos} ", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            //{
            //    return;
            //}
            //MainData.AttachZ1.MoveAbsPosBaseManual(TaregetPos);
        }

        private void Bt_MoveYTarget_Click(object sender, EventArgs e)
        {
            //double TaregetPos = MainData.A1Rcenter.RPhototY;
            //if (MessageBox.Show($"轴_{MainData.AttachY1.m_strName}:移动到目标：{TaregetPos} ", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            //{
            //    return;
            //}
            //if (!Logic.CheckZforXYSafeMove())
            //{
            //    Form_Main.Instance().ShowMessage("Z轴位置不安全", 0);
            //    return;
            //}
            //MainData.AttachY1.MoveAbsPosBaseManual(TaregetPos);
        }




    }
}
