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
using System.Runtime.InteropServices;
using MotionCardDll.YK;
using HalconDotNet;
using AttachMachine.HardWare;
using AttachMachine.VisionTool;
using System.IO;
using Tool;


namespace AttachMachine
{
    public partial class Form_AttachCheck : DevComponents.DotNetBar.Metro.MetroForm
    {

        public Form_AttachCheck()
        {
            InitializeComponent();

       
            //l_InspectLensTray1 = (DealUpAlgo)VisionPara.Up_VToolList[0];
            //l_InspectTray1 = (DealDownAlgo)VisionPara.Down_A1VToolList[0];
            
        }

        private void Form_手动操作_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.WhiteSmoke;

            timer1.Interval = 100;
            timer1.Start();

           





        }

        private void timer1_Tick(object sender, EventArgs e)
        {
           
        }


    
       

        //DealPosAlgo l_InspectTray1;
        //DealUpAlgo   l_InspectLensTray1;

        public YKAxis Axis_X1 = null;    
        public YKAxis Axis_Y1 = null;   
        public YKAxis Axis_Ys = null;    //上料吸嘴小Y轴
        public YKAxis Axis_Z1 = null;    //吸嘴Z轴

   
        public C_NpointPara UpNpoint = null;
        public C_NpointPara DownNpoint = null;

        public int funcSlect = 0;             //0、传统  1，N点

        //全局变量
        public HImage TipImg = new HImage();
        public HImage TrayImg = new HImage();


        public CameraHK TipCamera = null;
        public CameraHK TrayCamera = null;
        public int nTipIndex = -1;
        private void button2_Click(object sender, EventArgs e)
        {

            ////计算取料位置
            //MainData.PickPosPara.LensTrayPhotoX = din_LenTrayPhotoX.Value;
            //MainData.PickPosPara.LensTrayImageX = l_InspectLensTray1.Col[0];
            //MainData.PickPosPara.LensTrayImageY = l_InspectLensTray1.Row[0];
            //MainData.PickPosPara.TeachPar = MainData.PickTeach;
            //MainData.PickPosPara.RotatePara = MainData.A1Rcenter;
            //MainData.PickPosPara.TeachPar = MainData.PickTeach;
            //MainData.PickPosPara.DownCamScale = MainData.UpCam.dScale;
            //MainData.PickPosPara.GetPickPos(MainData.LenUpNpoint);

            //MainData.PickPosPara.outDx = l_InspectLensTray1.ResultDX[0];
            //MainData.PickPosPara.outDy = l_InspectLensTray1.ResultDY[0];

            //Logger.GetInstance().Info($"(取料)下方偏差DX/DY：{MainData.PickPosPara.DownWorldDX}；{MainData.PickPosPara.DownWorldDY}");
            //Logger.GetInstance().Info($"(取料)上方偏差DX/DY：{MainData.PickPosPara.UpWorldDX}；{MainData.PickPosPara.UpWorldDY}");
            //Logger.GetInstance().Info($"取料位置X/Y/R：{MainData.PickPosPara.outPickX}；{MainData.PickPosPara.outPickY}；{MainData.PickPosPara.outPickR}");

            //if (MessageBox.Show($"需要{MainData.AttachY1.m_strName}轴移动到坐标{MainData.PickPosPara.outPickY}、和{MainData.TrayPickX.m_strName}轴移动到坐标{MainData.PickPosPara.outPickX}", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            //{
            //    return;
            //}
            //if (Math.Abs(MainData.AttachZ1.m_NowPosMm) >= 0.5)
            //{
            //    MessageBox.Show("Z轴不安全!");
            //    return;
            //}
           // MainData.TrayPickX.MoveAbsPosBaseManual(MainData.PickPosPara.outPickX);
            //MainData.AttachY1.MoveAbsPosBaseManual(MainData.PickPosPara.outPickY);

            
        //if (cob_CamCalbSelect.SelectedIndex < 0)
        //{
        //    MessageBox.Show("请选择工位!");
        //    return;

            //}

            //TipPut.DownImageX = din_TipImageX.Value;
            //TipPut.DownImageY = din_TipImageY.Value;


            //TipPut.UpImageX = din_TrayImageX.Value;
            //TipPut.UpImageY = din_TrayImagey.Value;

            //TipPut.DownPhotoX = din_PhotoXTip.Value;
            //TipPut.DownPhotoY = din_PhotoYTip.Value;

            //TipPut.DownYsPhotoY = din_PhotoY调节Tip.Value;


            //TipPut.UpPhotoX = din_PhotoXTray.Value;
            //TipPut.UpPhotoY = din_PhotoYTray.Value;

            //TipPut.UpYsPhotoY = din_PhotoY调节Tray.Value;


            //-------------方法1：像素比例求解摆料位置----------------

            //if (funcSlect == 0)
            //{
            //    TipPut.GetPutPos();
            //    PutPosLog(TipPut, 1, nTipIndex);
            //    MainProcess.PutPosLog(TipPut, 1, nTipIndex);
            //}
            //else if (funcSlect == 1)
            //{
            //    ////-----------方法2：利用N点标定计算吸嘴摆料位置----------
            //    TipPut.GetPutPosUseNpoint(DownNpoint, UpNpoint);
            //    MainProcess.PutPosLog(TipPut, 2, nTipIndex);
            //    PutPosLog(TipPut, 2, nTipIndex);
            //}



            //if (nTipIndex == 4)
            //{

            //    if (MessageBox.Show($"需要{Axis_X1.m_strName}轴移动到坐标{TipPut.PutX}、和{Axis_Y1.m_strName}轴移动到坐标{TipPut.PutY}", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            //    {
            //        return;
            //    }
            //    if (Math.Abs(Axis_Z1.m_NowPosMm) >= 0.5)
            //    {
            //        MessageBox.Show("Z轴不安全!");
            //        return;
            //    }
            //    Axis_X1.MoveAbsPosBaseManual(TipPut.PutX);
            //    Axis_Y1.MoveAbsPosBaseManual(TipPut.PutY);
            //}
            //else
            //{

            //    double 主Y轴目标位置 = TipPut.PutY +TipPut.YsPhotoDY-(TipPut.UpYsPhotoY - TipPut.DownYsPhotoY);
            //    double 主Y轴目标位置2 = TipPut.PutY + TipPut.DownYsPhotoY - TipPut.TeachPar.d上方调节轴拍照MacY;


            //    if (MessageBox.Show($"需要{Axis_X1.m_strName}轴移动到坐标{TipPut.PutX}、和{Axis_Y1.m_strName}轴移动到坐标{主Y轴目标位置}", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            //    {
            //        return;
            //    }
            //    if (Math.Abs(Axis_Z1.m_NowPosMm) >= 0.5)
            //    {
            //        MessageBox.Show("Z轴不安全!");
            //        return;
            //    }
            //    Axis_X1.MoveAbsPosBaseManual(TipPut.PutX);
            //    Axis_Y1.MoveAbsPosBaseManual(主Y轴目标位置);

            //}
        }


     

        private void button_TipPhotPos_Click(object sender, EventArgs e)
        {
            //if (cob_CamCalbSelect.SelectedIndex < 0)
            //{
            //    MessageBox.Show("请选择工位!");
            //    return;

            //}

            //din_PhotoXTip.Value = 0;
            //din_PhotoYTip.Value = MainData.AttachY1.GetCurrentPos();

 
        }

 
        [DllImport("User32.dll")]
        private static extern Int32 SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        public const int WM_VSCROLL = 0x0115;//垂直滚动条消息
        public const int SB_LINEDOWN = 1;//向下滚动一行
        public const int SB_PAGEDOWN = 3;//向下滚动一页
        public const int SB_BOTTOM = 7;//滚动到最底部

     
        private void button3_Click(object sender, EventArgs e)
        {
       
            if (MessageBox.Show($"需要{Axis_Z1.m_strName}轴移动到坐标{din_TipZ.Value}", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            Axis_Z1.MoveAbsPosBaseManual(din_TipZ.Value);
        }



        private void Bt_MovePickPos_Click(object sender, EventArgs e)
        {

            //MainData.FeedLineXL1.MoveRealManualSetZeroPosition(200,100);
     

        }

   
        private void BT_DownImage_Click(object sender, EventArgs e)
        {
            //if (cob_CamCalbSelect.SelectedIndex < 0)
            //{
            //    MessageBox.Show("请选择工位!");
            //    return;

            //}


            //din_TipImageX.Value = l_InspectLens1.Col[0];
            //din_TipImageY.Value= l_InspectLens1.Row[0];

        }



        private void BT_LensTrayImage_Click(object sender, EventArgs e)
        {
            //if (cob_CamCalbSelect.SelectedIndex < 0)
            //{
            //    MessageBox.Show("请选择工位!");
            //    return;

            ////}
            //din_TipImageX.Value = l_InspectLensTray1.Col[0];
            //din_TipImageY.Value = l_InspectLensTray1.Row[0];
        }

        private void Bt_GetLensTrayPhotoPos_Click(object sender, EventArgs e)
        {
            //din_LenTrayPhotoX.Value = MainData.TrayPickX.GetCurrentPos();
            //din_LenTrayPhotoY.Value = MainData.TrayPickY.GetCurrentPos();
        }

        private void Bt_GetBarryTrayPhotoPos_Click(object sender, EventArgs e)
        {
            //din_BarryTrayPhotoX.Value = MainData.AttachX1.GetCurrentPos();
            //din_BarryTrayPhotoY.Value = MainData.PhotoY.GetCurrentPos();
        }

        private void bt_GetPutPos_Click(object sender, EventArgs e)
        {
            ////计算组立位置
            //MainData.PutPosPara.BarryTrayImageX = l_InspectTray1.Col[0];
            //MainData.PutPosPara.BarryTrayImageY = l_InspectTray1.Row[0];
            //MainData.PutPosPara.BarryTrayPhotoX = din_BarryTrayPhotoX.Value;
            //MainData.PutPosPara.BarryTrayPhotoY = din_BarryTrayPhotoY.Value;
            

            //MainData.PutPosPara.TipDownImageX = MainData.A1Rcenter.RCenterX;
            //MainData.PutPosPara.TipDownImageY = MainData.A1Rcenter.RCenterY;

            //MainData.PutPosPara.RotatePara = MainData.A1Rcenter;
            //MainData.PutPosPara.TeachPar = MainData.PutTeach;
            //MainData.PutPosPara.DownCamScale = MainData.UpCam.dScale;
            //MainData.PutPosPara.GetPutPos(MainData.DownNpoint);

            //Logger.GetInstance().Info($"(组立)下方偏差DX/DY：{MainData.PutPosPara.DownWorldDX}；{MainData.PutPosPara.DownWorldDY}");
            //Logger.GetInstance().Info($"(组立)上方偏差DX/DY：{MainData.PutPosPara.UpWorldDX}；{MainData.PutPosPara.UpWorldDY}");
            //Logger.GetInstance().Info($"组立位置X/Y/R：{MainData.PutPosPara.outPutX}；{MainData.PutPosPara.outPutY}；{MainData.PutPosPara.outPutR}");



            //if (MessageBox.Show($"需要{MainData.AttachY1.m_strName}轴移动到坐标{MainData.PutPosPara.outPutY}、和{MainData.AttachX1.m_strName}轴移动到坐标{MainData.PutPosPara.outPutX}", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            //{
            //    return;
            //}
            //if (Math.Abs(MainData.AttachZ1.m_NowPosMm) >= 0.5)
            //{
            //    MessageBox.Show("Z轴不安全!");
            //    return;
            //}
            //MainData.AttachX1.MoveAbsPosBaseManual(MainData.PutPosPara.outPutX);
            //MainData.AttachY1.MoveAbsPosBaseManual(MainData.PutPosPara.outPutY);
        }

        private void Bt_ROtateCheck_Click(object sender, EventArgs e)
        {
            try
            {
                //double imagex = dImagex.Value;
                //double imagey = dImagey.Value;
                //double imageAngle = dImageAngle.Value;
                //string resultstr = "";

                //MainData.PutPosPara.TipDownImageX = imagex;
                //MainData.PutPosPara.TipDownImageY = imagey;

                //MainData.PutPosPara.RotatePara = MainData.A1Rcenter;

                //MainData.PutPosPara.outPutR = imageAngle;

                //MainData.PutPosPara.GetNewCentePos();
                //double outImagex = MainData.PutPosPara.NewDownImageX;
                //double outImagey = MainData.PutPosPara.NewDownImageY;
                //resultstr = $"旋转中心X:{MainData.A1Rcenter.RRotateCenterX}Y:{MainData.A1Rcenter.RRotateCenterY}-图像原坐标X:{imagex}Y:{imagey}-旋转角度{imageAngle}之后的坐标X:{outImagex}Y:{outImagey}";

                //UpdateProductLog(resultstr);
            }
            catch (Exception ex)
            {

               
            }


            var singleFeature = new List<ImagePoint>
            {
                new ImagePoint(1149.55, 884.73),     // 原始点1
                new ImagePoint(1177.76, 918.39),     // 原始点2
                new ImagePoint(1219.26, 932.74),     // 原始点3
                new ImagePoint(1264.74, 924.56),     // 原始点4
                new ImagePoint(1301.39, 810.559),    // 原始点5
                new ImagePoint(1231.094, 763.871),   // 原始点6
                new ImagePoint(1156.391, 801.113),   // 原始点7
            };

            //var calibrator = new RotationCenterCalibrator();
            //// 单个特征点求解
            //var center1 = calibrator.SolveSingleFeature(singleFeature);
            //string resultstr2 = $"旋转中心X:{MainData.A1Rcenter.RRotateCenterX}Y:{MainData.A1Rcenter.RRotateCenterY}-旋转中心X:{center1.X:F2}Y:{center1.Y:F2}";
           
            
            //UpdateProductLog(resultstr2);

        }
    }
}
