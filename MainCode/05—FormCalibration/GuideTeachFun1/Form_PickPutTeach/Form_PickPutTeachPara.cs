using AttachMachine.HardWare;
using AttachMachine.VisionTool;
using DevComponents.DotNetBar.Controls;
using HalconDotNet;
using MotionCardDll.YK;
using NPOI.OpenXmlFormats.Dml.Chart;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.RightsManagement;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ViewWindow.Model;

namespace AttachMachine
{


    // 定义无参数的委托
    public partial class Form_PickPutTeachPara : DevComponents.DotNetBar.Metro.MetroForm
    {
        public TrayPara _TrayPara;

        public YKAxis AxisX;
        public YKAxis AxisY;
        public YKAxis AxisZ;   //相机Z轴


        public YKAxis TipDownAxisZ;
        public YKAxis TipAxisR;

        //===== 2026-12-06 新增：外壳的电爪旋转（外壳的 R 是电爪旋转，不是轴，接口用 YKGripperRot 单独给）=====
        public YKGripperRot TipGripperR;

        //===== 2026-12-06 新增：当前工位自己的示教参数对象 =====
        // 替代"用 WorkIndex 去 TeachParArry 里按下标取"，避免配置顺序和数组顺序不一致时悄悄改错别人的参数
        public PickPutTrayPara CurPickPutPara;

        public C_NpointPara UpPoint;
        public C_NpointPara DownPoint;
        public UpAndDownRealteion UpDownRalte = null;

        public int BasePhotoIndex = -1;  //拍照基准点index
        public int VisionIndex = -1;     //视觉参数Index

        //吸头下方拍照位置(固定写入)
        public double DownPhotoX = 0;
        public double DownPhotoY = 0;
        public double DownPhotoZ = 0;

        public double DownImageX = 0;
        public double DownImageY = 0;
        public double DownImageR = 0;
        //相机
        public CameraHK UpCam;
        public CameraHK DownCam;

        //上方视觉参数
        public VisionAbstract CurUpVisionTool;
        public VisionAbstract CurDownVisionTool;

        //吸头上方拍照位置(计算写入)
        public double UpPhotoX = 0;
        public double UpPhotoY = 0;
        public double UpPhotoZ = 0;

        public double UpImageX = 0;
        public double UpImageY = 0;
        public double UpImageR = 0;

        public int WorkIndex=-1;


        //组定位坐标
        public double PutX = 0;
        public double PutY = 0;
        //组装精定位
        public double LastPutX = 0;
        public double LastPutY = 0;

        //全局图像(原图)
        public HImage ho_BeforeImg = new HImage();
        public HWndCtrl HWC;
        public HWindow HW;

        public HImage ho_DonwBeforeImg = new HImage();
        public HWndCtrl DownHWC;
        public HWindow DownHW;

        #region 常量定义（替代，便于统一维护）
        /// <summary>参数保存成功提示时间（毫秒）</summary>
        private const int SaveSuccessDelay = 700;
        #endregion

        #region 依赖注入（解耦主窗体依赖）
        // 通过属性注入主窗体实例，避免直接访问静态类
        private readonly Form_Main MainForm;

        // 位置更新委托（替代原注释的 GetSiloPos）
        public Action UpdateSiloPosition { get; set; }
        #endregion


        // 注入的配置提供器（依赖抽象而非具体实现）
        private readonly PickPutConfigProvider _configProvider;

        // ========== 关键修改1：新增有参构造函数（实现DI注入） ==========
        public Form_PickPutTeachPara(PickPutConfigProvider configProvider)
        {
            InitializeComponent();
            // 接收注入的配置提供器
            _configProvider = configProvider;
            // 初始化表格
            MainData.UserLogSetForm += UseLevelSetForm;


            HWC = this.hWindow_Up.viewWindow._hWndCtrl;
            HW = this.hWindow_Up.hWindowControl.HalconWindow;

            DownHWC = this.hWindow_Down.viewWindow._hWndCtrl;
            DownHW = this.hWindow_Down.hWindowControl.HalconWindow;


            //===== 2026-12-06 修改：下拉项改成从配置提供器取（显示名也来自配置里的 PickPutPara）=====
            //【修改前原文】
            //SelectTeachStation.Items.Clear();
            //for (int i = 0; i < MainData.TeachParArry.Length; i++)
            //{
            //    SelectTeachStation.Items.Add($"{MainData.TeachParArry[i].m_Name}");
            //}
            SelectTeachStation.Items.Clear();
            for (int i = 0; i < _configProvider.Count; i++)
            {
                IPickPutTeachParaConfig cfgItem = _configProvider.GetConfig(i);
                string strItemName = (cfgItem != null && cfgItem.PickPutPara != null)
                    ? cfgItem.PickPutPara.m_Name
                    : $"工位{i}";
                SelectTeachStation.Items.Add(strItemName);
            }
            InitialGrid();

            //===== 2026-12-06 新增：进页面默认选中第 0 项 =====
            // 原代码不选中任何工位 → _TrayPara 为 null，点"移动到目标"直接空引用（异常被吞掉，界面毫无反应）
            if (SelectTeachStation.Items.Count > 0)
            {
                SelectTeachStation.SelectedIndex = 0;
            }


            MainData.UserLogSetForm += UseLevelSetForm;
        }
        // ========== 兼容WinForm无参构造（静态工厂方法推荐） ==========
        // 方式1：无参构造（默认使用默认配置提供器，兼容原有调用方式）
        public Form_PickPutTeachPara() : this(new PickPutConfigProvider())
        {

        }

        //public Form_PickPutTeachPara(Form_Main mainForm)
        //{
        //    InitializeComponent();
        //    //MainForm = mainForm ?? throw new ArgumentNullException(nameof(mainForm), "主窗体实例不可为 null");
        //    MainData.UserLogSetForm += UseLevelSetForm;

        //    HWC = this.hWindow_Up.viewWindow._hWndCtrl;
        //    HW = this.hWindow_Up.hWindowControl.HalconWindow;

        //    DownHWC = this.hWindow_Down.viewWindow._hWndCtrl;
        //    DownHW = this.hWindow_Down.hWindowControl.HalconWindow;

        //    UpPoint = MainData.ATrayUpNpoint;
        //    DownPoint = MainData.ATrayUpNpoint;
        //    UpDownRalte = MainData.ATrayUpDonwPara;
        //    //构造复选框对象
        //    SelectTeachStation.Items.Clear();
        //    for (int i = 0; i < MainData.TeachParArry.Length; i++)
        //    {
        //        SelectTeachStation.Items.Add($"{MainData.TeachParArry[i].m_Name}");
        //    }
        //    InitialGrid();
        //}

        public void UseLevelSetForm(int UserLevel)
        {
            if (UserLevel == (int)User.UserLevelEnum.EquipEngineer || UserLevel == (int)User.UserLevelEnum.Manager)
            {
                this.Enabled = true;
            }
            else
            {
                this.Enabled = false;
            }
        }

        //===== 2026-12-06 新增：四个小工具方法，把"按下标取 TeachParArry / 直连 TipAxisR"统一收口 =====

        /// <summary>取某工位的示教参数对象：配置里注册了就用配置的，没注册才退回旧数组</summary>
        private PickPutTrayPara GetTeachPara(int stationIndex)
        {
            IPickPutTeachParaConfig cfg = _configProvider.GetConfig(stationIndex);
            if (cfg != null && cfg.PickPutPara != null)
            {
                return cfg.PickPutPara;
            }
            if (stationIndex >= 0 && stationIndex < MainData.TeachParArry.Length)
            {
                return MainData.TeachParArry[stationIndex];
            }
            return null;
        }

        /// <summary>当前工位显示名（提示框用）</summary>
        private string GetCurTeachName()
        {
            PickPutTrayPara para = GetTeachPara(WorkIndex);
            return para == null ? "" : para.m_Name;
        }

        /// <summary>当前吸头 R 的机械角度：外壳读电爪旋转，其余读 R 轴（取不到返回 0）</summary>
        private double GetTipNowR()
        {
            if (TipAxisR != null) return Math.Round(TipAxisR.m_NowPosMm, 3);
            if (TipGripperR != null) return Math.Round(TipGripperR.m_NowPosMm, 3);
            return 0;
        }

        /// <summary>当前吸头 R 的显示名（轴名 / 电爪名）</summary>
        private string GetTipAxisName()
        {
            if (TipAxisR != null) return TipAxisR.m_strName;
            if (TipGripperR != null) return TipGripperR.m_strName;
            return "";
        }

        public void ShowALlParaToUI()
        { 
        
        
        }

        private void Form_AllSIlo_Load(object sender, EventArgs e)
        {
            ShowTeachParoToUI();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
          

            label_UPphotoPos.Text = $"上相机拍照位：X:{UpPhotoX.ToString("0.000")} / Y:{UpPhotoY.ToString("0.000")}";
            label_UPImageXY.Text = $"上相机图像：X:{UpImageX.ToString("0.0")} / Y:{UpImageY.ToString("0.0")}";
            label_DownphotoPos.Text = $"下相机拍照位：X:{DownPhotoX.ToString("0.000")} / Y:{DownPhotoY.ToString("0.000")}";
            label_DownImageXY.Text = $"下相机图像：X:{DownImageX.ToString("0.00")} / Y:{DownImageY.ToString("0.00")}";
            label_PutXY.Text = $"粗定位：X:{PutX.ToString("0.000")} / Y:{PutY.ToString("0.000")}";
            label_RightPutXY.Text = $"精定位：X：{LastPutX.ToString("0.000")} / Y:{LastPutY.ToString("0.000")}";
        }

        private void SelectTeachStation_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (SelectTeachStation.SelectedIndex < 0)
                {
                    return;
                }
                if (SelectTeachStation.SelectedIndex >= 0)
                {
                    WorkIndex = SelectTeachStation.SelectedIndex;
                }
                // ========== 关键修改2：替换硬编码switch-case ==========
                // 从配置提供器获取当前工位的配置
                IPickPutTeachParaConfig config = _configProvider.GetConfig(WorkIndex);
                if (config != null)
                {
                    // 赋值（原switch-case的逻辑全部移到配置类中）

                    _TrayPara = config.TrayPara;
                    AxisX = config.AxisX;
                    AxisY = config.AxisY;
                    AxisZ = config.AxisZ;

                    //===== 2026-12-06 新增：下相机拍照 Z 轴 + 外壳电爪旋转 =====
                    // 旧代码 TipDownAxisZ 从头到尾没人赋值，点"Z拍照位/Z零位"就空引用（被 catch 吞掉，界面没反应）
                    TipDownAxisZ = config.AxisDownZ;
                    TipAxisR = config.TipAxisR;          //G2/G3/底盖：真 R 轴；外壳为 null
                    TipGripperR = config.TipGripperR;    //外壳：电爪旋转

                    UpPoint = config.UpPoint;
                    DownPoint = config.DownPoint;
                    UpDownRalte = config.UpDownRalte;

                    //===== 2026-12-06 新增：本工位自己的示教参数对象（保存/读表不再按下标取 TeachParArry）=====
                    CurPickPutPara = config.PickPutPara;

                    BasePhotoIndex = config.BasePhotoIndex;
                    VisionIndex = config.VisionIndex;

                    DownPhotoX = config.DownPhotoX;
                    DownPhotoY = config.DownPhotoY;
                    //===== 2026-12-06 新增：下相机拍照高度（旧代码恒为 0，Z 拍照位永远走到零位）=====
                    DownPhotoZ = config.DownPhotoZ;

                    DownImageX = config.DownImageX;
                    DownImageY = config.DownImageY;

                    if (_TrayPara != null && BasePhotoIndex >= 0 && BasePhotoIndex < _TrayPara.BasePosList.Count)
                    {
                        UpPhotoZ = _TrayPara.BasePosList[BasePhotoIndex].PosZ;
                    }

                    //===== 2026-12-06 修改：上、下视觉工具各取一次 =====
                    //【修改前原文】两行都赋给了 CurUpVisionTool，CurDownVisionTool 从来没被赋值，
                    //              所以"下方获取结果"永远提示"请加载视觉参数"
     
                    if (config.UpCamDeal != null && config.UpCamDeal.ToolList != null
                        && VisionIndex >= 0 && VisionIndex < config.UpCamDeal.ToolList.Count)
                    {
                        CurUpVisionTool = config.UpCamDeal.ToolList[VisionIndex];
                    }
                    if (config.DownCamDeal != null && config.DownCamDeal.ToolList != null
                        && VisionIndex >= 0 && VisionIndex < config.DownCamDeal.ToolList.Count)
                    {
                        CurDownVisionTool = config.DownCamDeal.ToolList[VisionIndex];
                    }

                    //传递相机

                    UpCam = config.UpCamDeal.Cam;
                    DownCam = config.DownCamDeal.Cam;


                }
                if (WorkIndex >= 0)
                {
                    //GetParaFromNpointPara();
                    //GetShapeModel();
                    //ShowCameraIsConnect();
                    //ShowAllVisionParaToUI();
                    //InitialGrid();
                }
            }
            catch (Exception ex)
            {
                // 一定要打日志：工位、异常信息、堆栈
                Logger.GetInstance().Error($"切换工位 {WorkIndex} 异常", ex);
                MessageBox.Show($"切换失败：{ex.Message}");
            }





            if (SelectTeachStation.SelectedIndex<0)
            {
                return;
            }
            group_Down.Visible = false;
            groupMove.Visible = true;
            Bt_Move.Enabled = false;
            WorkIndex = SelectTeachStation.SelectedIndex;
            //===== 2026-12-06 修改：整段旧 switch 注释掉（赋值已由 IPickPutTeachParaConfig 接管）=====
            //【为什么注释】按项目规矩旧代码保留、不删除。这段旧 switch 是贴装机遗留的 6 个分支，
            //  和现在 4 个示教项（取壳子 / 取G2 / 取G3 / 取底盖）已经对不上；更要紧的是它在
            //  上面的配置赋值之后又跑一遍，把 DownPhotoX/Y、DownImageX/Y、UpPhotoZ、CurUpVisionTool
            //  全部覆盖回旧值，配置类等于白做。
            //switch (SelectTeachStation.SelectedIndex)
            //{
                //case 0:
                    //{
                        //DownPhotoX = MainData.ATrayUpDonwPara.LensGripDownPhotoX;
                        //DownPhotoY = MainData.ATrayUpDonwPara.LensGripDownPhotoY;

                        //DownImageX = MainData.ATrayUpDonwPara.DownImageX;
                        //DownImageY = MainData.ATrayUpDonwPara.DownImageY;


                        ////传递相机
                        //// UpCam = MainData.UpCam;
                        ////Tray盘参数
                        ////TrayPara = MotPara.BarryFeed.FeedTray;
                        //UpPhotoZ = _TrayPara.FirstPhotoZ;

                        ////TipAxisR = MainData.LensGripR1;

                        ////上视觉参数
                        //CurUpVisionTool = (DealUpAlgo)VisionPara.Up_VToolList[0];
                    //}
                    //break;
                //case 1:
                    //{
                        ////芯片吸头下方拍照位置(芯片吸头定位取料)
                        //DownPhotoX = MainData.ATrayUpDonwPara.ChipTipDownPhotoX;
                        //DownPhotoY = MainData.ATrayUpDonwPara.ChipTipDownPhotoY;

                        //DownImageX = MainData.ATrayUpDonwPara.DownImageX;
                        //DownImageY = MainData.ATrayUpDonwPara.DownImageY;
                        ////传递相机
                        ////UpCam = MainData.UpCam;
                        ////Tray盘参数
                        ////TrayPara = MotPara.ChipFeed.FeedTray;
                        //UpPhotoZ = _TrayPara.FirstPhotoZ;

                        ////TipAxisR = MainData.ChipTipR2;

                        ////上视觉参数
                        ////  CurUpVisionTool = (DealUpAlgo)VisionPara.Up_VToolList[1];
                    //}
                    //break;
                //case 2:
                    //{
                        ////成品夹爪下方拍照位置(为了成品放料定位放料)
                        //DownPhotoX = MainData.ATrayUpDonwPara.ProGripDownPhotoX;
                        //DownPhotoY = MainData.ATrayUpDonwPara.ProGripDownPhotoY;

                        //DownImageX = MainData.ATrayUpDonwPara.DownImageX;
                        //DownImageY = MainData.ATrayUpDonwPara.DownImageY;
                        ////传递相机
                        //// UpCam = MainData.UpCam;
                        ////Tray盘参数
                        ////TrayPara = MotPara.OKTrayFeed.FeedTray;
                        //UpPhotoZ = _TrayPara.FirstPhotoZ;

                        //// TipAxisR = MainData.ProGripR3;

                        ////上视觉参数
                        ////CurUpVisionTool = (DealUpAlgo)VisionPara.Up_VToolList[5];
                    //}
                    //break;
                //case 3:
                    //{
                        ////NG镜头放料示教
                        //DownPhotoX = MainData.ATrayUpDonwPara.LensGripDownPhotoX;
                        //DownPhotoY = MainData.ATrayUpDonwPara.LensGripDownPhotoY;

                        //DownImageX = MainData.ATrayUpDonwPara.DownImageX;
                        //DownImageY = MainData.ATrayUpDonwPara.DownImageY;
                        ////传递相机
                        ////UpCam = MainData.UpCam;
                        ////Tray盘参数
                        ////TrayPara = MotPara.NGLens.NgTray;

                        //UpPhotoZ = _TrayPara.FirstPhotoZ;

                        ////TipAxisR = MainData.LensGripR1;
                        ////上视觉参数
                        //// CurUpVisionTool = (DealUpAlgo)VisionPara.Up_VToolList[8];
                    //}
                    //break;
                //case 4:
                    //{
                        ////NG芯片吸头放料示教
                        //DownPhotoX = MainData.ATrayUpDonwPara.ChipTipDownPhotoX;
                        //DownPhotoY = MainData.ATrayUpDonwPara.ChipTipDownPhotoY;

                        //DownImageX = MainData.ATrayUpDonwPara.DownImageX;
                        //DownImageY = MainData.ATrayUpDonwPara.DownImageY;

                        ////传递相机
                        //// UpCam = MainData.UpCam;
                        ////Tray盘参数
                        ////TrayPara = MotPara.NGChip.NgTray;

                        //UpPhotoZ = _TrayPara.FirstPhotoZ;

                        ////TipAxisR = MainData.ChipTipR2;
                        ////上视觉参数
                        //// CurUpVisionTool = (DealUpAlgo)VisionPara.Up_VToolList[7];
                    //}
                    //break;
                //case 5:
                    //{
                        ////NG芯片夹爪放料示教
                        //DownPhotoX = MainData.ATrayUpDonwPara.ProGripDownPhotoX;
                        //DownPhotoY = MainData.ATrayUpDonwPara.ProGripDownPhotoY;

                        //DownImageX = MainData.ATrayUpDonwPara.DownImageX;
                        //DownImageY = MainData.ATrayUpDonwPara.DownImageY;

                        ////传递相机
                        ////UpCam = MainData.UpCam;
                        ////Tray盘参数
                        //// TrayPara = MotPara.NGChip.NgTray;

                        //UpPhotoZ = _TrayPara.FirstPhotoZ;

                        ////TipAxisR = MainData.ProGripR3;
                        ////上视觉参数
                        //// CurUpVisionTool = (DealUpAlgo)VisionPara.Up_VToolList[7];
                    //}
                    //break;
            //}
              

        }


        public void InitialGrid()
        {
            try
            {
               
                //===== 2026-12-06 修改：行数 / 名字 / 参数对象改成按工位从配置取（不再按下标套 TeachParArry）=====
                //【修改前原文】
                //dgv_TeachPoint.Rows.Add(MainData.TeachParArry.Length);
                //for (int i = 0; i <= MainData.TeachParArry.Length - 1; i++)
                //{
                //    dgv_TeachPoint.Rows[i].Cells[0].Value = i + 1;
                //    dgv_TeachPoint.Rows[i].Cells[1].Value = MainData.TeachParArry[i].m_Name;

                //    dgv_TeachPoint.Rows[i].Cells[2].Value = MainData.TeachParArry[i].TeachDownBaseR;
                //    dgv_TeachPoint.Rows[i].Cells[3].Value = MainData.TeachParArry[i].DownBaseImageR;

                //    dgv_TeachPoint.Rows[i].Cells[4].Value = MainData.TeachParArry[i].SteaDx;
                //    dgv_TeachPoint.Rows[i].Cells[5].Value = MainData.TeachParArry[i].SteaDy;

                //    dgv_TeachPoint.Rows[i].Cells[6].Value = MainData.TeachParArry[i].offsetX;
                //    dgv_TeachPoint.Rows[i].Cells[7].Value = MainData.TeachParArry[i].offsetY;
                //    dgv_TeachPoint.Rows[i].Cells[8].Value = MainData.TeachParArry[i].offsetR;

                //    dgv_TeachPoint.Rows[i].Cells[9].Value = MainData.TeachParArry[i].TeachBaseR;
                //    dgv_TeachPoint.Rows[i].Cells[10].Value = MainData.TeachParArry[i].UpBaseImageR;
                //}
                int iStationCount = _configProvider.Count;
                dgv_TeachPoint.Rows.Add(iStationCount);
                for (int i = 0; i < iStationCount; i++)
                {
                    PickPutTrayPara para = GetTeachPara(i);
                    if (para == null) continue;

                    dgv_TeachPoint.Rows[i].Cells[0].Value = i + 1;
                    dgv_TeachPoint.Rows[i].Cells[1].Value = para.m_Name;

                    dgv_TeachPoint.Rows[i].Cells[2].Value = para.TeachDownBaseR;
                    dgv_TeachPoint.Rows[i].Cells[3].Value = para.DownBaseImageR;

                    dgv_TeachPoint.Rows[i].Cells[4].Value = para.SteaDx;
                    dgv_TeachPoint.Rows[i].Cells[5].Value = para.SteaDy;

                    dgv_TeachPoint.Rows[i].Cells[6].Value = para.offsetX;
                    dgv_TeachPoint.Rows[i].Cells[7].Value = para.offsetY;
                    dgv_TeachPoint.Rows[i].Cells[8].Value = para.offsetR;

                    dgv_TeachPoint.Rows[i].Cells[9].Value = para.TeachBaseR;
                    dgv_TeachPoint.Rows[i].Cells[10].Value = para.UpBaseImageR;
                }
            }
            catch (Exception err)
            {
                //ShowException(err);
            }
        }


        public void GetTeachParoFormUI()
        {
            //===== 2026-12-06 修改：表格 → 参数对象，改成按工位取配置里的 PickPutPara（D6）=====
            //【修改前原文】for 循环里全部写的是 MainData.TeachParArry[i].xxx
            int iStationCount = _configProvider.Count;
            for (int i = 0; i < iStationCount; i++)
            {
                PickPutTrayPara para = GetTeachPara(i);
                if (para == null) continue;

                dgv_TeachPoint.Rows[i].Cells[0].Value = i + 1;
                dgv_TeachPoint.Rows[i].Cells[1].Value = para.m_Name;

                para.TeachDownBaseR = Convert.ToDouble(dgv_TeachPoint.Rows[i].Cells[2].Value);
                para.DownBaseImageR = Convert.ToDouble(dgv_TeachPoint.Rows[i].Cells[3].Value);

                para.SteaDx = Convert.ToDouble(dgv_TeachPoint.Rows[i].Cells[4].Value);
                para.SteaDy = Convert.ToDouble(dgv_TeachPoint.Rows[i].Cells[5].Value);

                para.offsetX = Convert.ToDouble(dgv_TeachPoint.Rows[i].Cells[6].Value);
                para.offsetY = Convert.ToDouble(dgv_TeachPoint.Rows[i].Cells[7].Value);
                para.offsetR = Convert.ToDouble(dgv_TeachPoint.Rows[i].Cells[8].Value);

                para.TeachBaseR = Convert.ToDouble(dgv_TeachPoint.Rows[i].Cells[9].Value);
                para.UpBaseImageR = Convert.ToDouble(dgv_TeachPoint.Rows[i].Cells[10].Value);

            }
        }
        public void ShowTeachParoToUI()
        {
            //===== 2026-12-06 修改：表格 ← 参数对象，改成按工位取配置里的 PickPutPara（D6）=====
            //【修改前原文】for 循环里全部写的是 MainData.TeachParArry[i].xxx
            int iStationCount = _configProvider.Count;
            for (int i = 0; i < iStationCount; i++)
            {
                PickPutTrayPara para = GetTeachPara(i);
                if (para == null) continue;

                dgv_TeachPoint.Rows[i].Cells[0].Value = i + 1;
                dgv_TeachPoint.Rows[i].Cells[1].Value = para.m_Name;

                dgv_TeachPoint.Rows[i].Cells[2].Value = para.TeachDownBaseR;
                dgv_TeachPoint.Rows[i].Cells[3].Value = para.DownBaseImageR;

                dgv_TeachPoint.Rows[i].Cells[4].Value = para.SteaDx;
                dgv_TeachPoint.Rows[i].Cells[5].Value = para.SteaDy;

                dgv_TeachPoint.Rows[i].Cells[6].Value = para.offsetX;
                dgv_TeachPoint.Rows[i].Cells[7].Value = para.offsetY;
                dgv_TeachPoint.Rows[i].Cells[8].Value = para.offsetR;

                dgv_TeachPoint.Rows[i].Cells[9].Value = para.TeachBaseR;
                dgv_TeachPoint.Rows[i].Cells[10].Value = para.UpBaseImageR;
            }
        }

        private void btn_SavePara_Click(object sender, EventArgs e)
        {
            try
            {
                GetTeachParoFormUI();
                string Path = CPath.ProductFolderPath;
                int iStationCount = _configProvider.Count;
                for (int i = 0; i < iStationCount; i++)
                {
                    PickPutTrayPara para = GetTeachPara(i);
                    if (para != null)
                    {
                        para.WritePara(Path);
                    }
                }
                C_MessageBoxTimeOut.Show("参数保存成功", "提示", 600);
            }
            catch (Exception ex)
            {

               
            }


        }

        private void Bt_MoveTarget_Click(object sender, EventArgs e)
        {
            int PhotoNum = Int_PhotoNum.Value;
            if (PhotoNum > _TrayPara.FeedTray.RowNo * _TrayPara.FeedTray.ColNo || PhotoNum <= 0)
            {
                Form_Main.Instance().ShowMessage("目标位置超出范围", 0);
                return;
            }
            //计算检测位置
            double PosX = 0, PosY = 0;
            _TrayPara.FindTrayTargetPos(PhotoNum, BasePhotoIndex);
            PosX = _TrayPara.FeedTray.TargetXArry[BasePhotoIndex];
            PosY = _TrayPara.FeedTray.TargetYArry[BasePhotoIndex];
            if (MessageBox.Show($"轴_{AxisX.m_strName}:移动到目标：{PosX} ;  轴_{AxisY.m_strName}:移动到目标：{PosY} ", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            AxisX.MoveAbsPosBaseManual(PosX);
            AxisY.MoveAbsPosBaseManual(PosY);

            UpPhotoX = PosX;
            UpPhotoY = PosY;
        }

        private void Bt_GetTargetPos_Click(object sender, EventArgs e)
        {
            try
            {
                GetRelateTargetPos(UpImageX, UpImageY, DownImageX, DownImageY);
                C_MessageBoxTimeOut.Show( "粗定位计算成功 !", "提示", 800);
            }
            catch (Exception ex)
            {

                
            }
           
        }

       

        public void GetRelateTargetPos(double _UpImageX, double _UpImageY, double _DownImageX, double _DownImageY)
        {
            double UpWX, UpWY;
            double TUpWX, TUpWY;

            double DownWX, DownWY;
            double TDownWX, TDownWY;
            try
            {
                //计算LensTray盘产品与取料示教偏差(9点标定)
                C_HomeMat.CoodTransForm(_DownImageX, _DownImageY, DownPoint.ReusltData.ToArray(), 6, out DownWX, out DownWY);
                C_HomeMat.CoodTransForm(UpDownRalte.DownImageX, UpDownRalte.DownImageY, DownPoint.ReusltData.ToArray(), 6, out TDownWX, out TDownWY);

                double DownWorldDX = -(DownWX - TDownWX);
                double DownWorldDY = -(DownWY - TDownWY);

                //计算实际产品与取料示教偏差(9点标定)
                C_HomeMat.CoodTransForm(_UpImageX, _UpImageY, UpPoint.ReusltData.ToArray(), 6, out UpWX, out UpWY);
                C_HomeMat.CoodTransForm(UpDownRalte.UpImageX, UpDownRalte.UpImageY, UpPoint.ReusltData.ToArray(), 6, out TUpWX, out TUpWY);

                double UpWorldDX = -(UpWX - TUpWX);
                double UpWorldDY = -(UpWY - TUpWY);//????????????????????

                double UpPhotoDx = UpPhotoX - UpDownRalte.TeachUpPhotoX;
                double UpPhotoDy = UpPhotoY - UpDownRalte.TeachUpPhotoY;

                PutX = DownPhotoX + UpPhotoDx + DownWorldDX + UpWorldDX;
                PutY = DownPhotoY + UpPhotoDy + DownWorldDY + UpWorldDY;
            }
            catch (Exception ex)
            {

            }
        }

        private void BtMoveToTargetPos_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show($"轴_{AxisX.m_strName}:移动到目标：{PutX} ;  轴_{AxisY.m_strName}:移动到目标：{PutY} ", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                AxisX.MoveAbsPosBaseManual(PutX);
                AxisY.MoveAbsPosBaseManual(PutY);
            }
            catch (Exception ex)
            {

               
            }
           
        }

        private void ButtonUpDateStdXY_Click(object sender, EventArgs e)
        {
            try
            {
                double NowPosX = AxisX.m_NowPosMm;
                double NowPosY = AxisY.m_NowPosMm;
                double NowPosR = GetTipNowR();

                double StdX = Math.Round(NowPosX - PutX, 3);
                double StdY = Math.Round(NowPosY - PutY, 3);
                if (WorkIndex < 0) return;

                //===== 2026-12-06 修改：名字与角度都走工具方法（外壳是电爪旋转，TipAxisR 为 null）=====
                //【修改前原文】if (MessageBox.Show($"需要更新{MainData.TeachParArry[WorkIndex].m_Name}相应的固定偏差StdX：...
                if (MessageBox.Show($"需要更新{GetCurTeachName()}相应的固定偏差StdX：{StdX} ;StdY：{StdY};示教R轴角度{NowPosR} ", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                dgv_TeachPoint.Rows[WorkIndex].Cells[4].Value = StdX;
                dgv_TeachPoint.Rows[WorkIndex].Cells[5].Value = StdY;
                dgv_TeachPoint.Rows[WorkIndex].Cells[9].Value = NowPosR;
            }
            catch (Exception ex)
            {

                
            }
           

        }

        private void btn_上相机拍照_Click(object sender, EventArgs e)
        {
            CameraHK Cam = UpCam;

            if (Cam == null || !Cam.m_IsOpen)
            {
                MessageBox.Show("相机未连接！");
                return;
            }
            if (CurUpVisionTool == null)
            {
                MessageBox.Show("请加载视觉参数！");
                return;
            }
            try
            {
                //清除标志位
                Cam.m_bGetImgFinish = false;

                Cam.采图开始时间 = TimeDelay.GetCurrentTimeMsStatic();
                Cam.StopGrab();
                Cam.SetTrigerMode(1);   //软件触发模式
                Cam.StartGrab();

                Cam.SetExpourseTime(CurUpVisionTool.CamPara.ExpourseTime);
                Cam.SetGamma((int)CurUpVisionTool.CamPara.Gain);

                Cam.SoftTrigger();
                //btn_上相机拍照.Enabled = false;
                bool bFlag = true;
                Task.Run(() =>
                {
                    while (bFlag)
                    {
                        if (Cam.m_bGetImgFinish)
                        {
                            bFlag = false;
                            Cam.m_bGetImgFinish = false;

                            ho_BeforeImg = Cam.m_BeforeImg.CopyImage();
                            this.hWindow_Up.HobjectToHimage(ho_BeforeImg);

                            HW.SetColor("red");
                            if (Cam.ImgWidth >= Cam.ImgHeight)
                            {
                                HW.DispCross(Cam.ImgHeight / 2, Cam.ImgWidth / 2, Cam.ImgWidth, 0);
                            }
                            else if (Cam.ImgWidth < Cam.ImgHeight)
                            {
                                HW.DispCross(Cam.ImgHeight / 2, Cam.ImgWidth / 2, Cam.ImgHeight, 0);
                            }
                            HTuple imgWidth, imgHeight;
                            ho_BeforeImg.GetImageSize(out imgWidth, out imgHeight);
                           
                        }
                    }
                });

            }
            catch
            {
                Form_Main.Instance().ShowMessage("相机控制错误catch！");
            }
        }

        private void btn_NoneImage2_Click(object sender, EventArgs e)
        {
            if (ho_BeforeImg.Key == IntPtr.Zero)
            {
                return;
            }
            try
            {
                HWC.addIconicVar(ho_BeforeImg);
                HWC.resetAll();
                HWC.repaint();


            }
            catch { }
        }

        private void btn_上方获取结果_Click(object sender, EventArgs e)
        {
            try
            {
                CameraHK Cam = UpCam;
                if (ho_BeforeImg.Key == IntPtr.Zero)
                {
                    Form_Main.Instance().ShowMessage("图像为空!");
                    return;
                }
                if (CurUpVisionTool == null)
                {
                    MessageBox.Show("请加载视觉参数！");
                    return;
                }

                CurUpVisionTool.AlgoDone = false;
                CurUpVisionTool.AlgoOK = false;

                CurUpVisionTool.SetCompareImagexy(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                CurUpVisionTool.AlgoProcess(Cam, 0);
                CurUpVisionTool.AutoWindowDisplay(this.hWindow_Up, Cam, 11,0);
                if (CurUpVisionTool.AlgoDone = true && CurUpVisionTool.AlgoOK == true)
                {
                    UpImageX = CurUpVisionTool.AlgoReasult.Col[0];
                    UpImageY = CurUpVisionTool.AlgoReasult.Row[0];
                    //UpImageR = CurUpVisionTool.ResultDeg[0];
                    C_MessageBoxTimeOut.Show("测试ok !", "提示", 800);
                }
            }
            catch
            {

            }
        }

        private void btn_下方获取结果_Click(object sender, EventArgs e)
        {
            try
            {
                CameraHK Cam = DownCam;
                if (ho_DonwBeforeImg.Key == IntPtr.Zero)
                {
                    Form_Main.Instance().ShowMessage("图像为空!");
                    return;
                }
                if (CurDownVisionTool == null)
                {
                    MessageBox.Show("请加载视觉参数！");
                    return;
                }

                CurDownVisionTool.AlgoDone = false;
                CurDownVisionTool.AlgoOK = false;

                CurUpVisionTool.SetCompareImagexy(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                CurDownVisionTool.AlgoProcess(Cam, 0);
                CurDownVisionTool.AutoWindowDisplay(this.hWindow_Down, Cam, 11, 0);
                if (CurDownVisionTool.AlgoDone = true && CurDownVisionTool.AlgoOK == true)
                {
                    DownImageX = CurDownVisionTool.AlgoReasult.Col[0];
                    DownImageY = CurDownVisionTool.AlgoReasult.Row[0];
                    //DownImageR = CurDownVisionTool.ResultDeg[0];
                    C_MessageBoxTimeOut.Show("测试ok !", "提示", 800);
                }
            }
            catch
            {

            }
        }

        private void btn_下相机拍照_Click(object sender, EventArgs e)
        {
            CameraHK Cam = DownCam;

            if (Cam == null || !Cam.m_IsOpen)
            {
                MessageBox.Show("相机未连接！");
                return;
            }
            if (CurDownVisionTool == null)
            {
                MessageBox.Show("请加载视觉参数！");
                return;
            }
            try
            {
                //清除标志位
                Cam.m_bGetImgFinish = false;

                Cam.采图开始时间 = TimeDelay.GetCurrentTimeMsStatic();
                Cam.StopGrab();
                Cam.SetTrigerMode(1);   //软件触发模式
                Cam.StartGrab();

                Cam.SetExpourseTime(CurDownVisionTool.CamPara.ExpourseTime);
                Cam.SetGamma((int)CurDownVisionTool.CamPara.Gain);

                Cam.SoftTrigger();
                //btn_下相机拍照.Enabled = false;
                bool bFlag = true;
                Task.Run(() =>
                {
                    while (bFlag)
                    {
                        if (Cam.m_bGetImgFinish)
                        {
                            bFlag = false;
                            Cam.m_bGetImgFinish = false;
                            ho_DonwBeforeImg = Cam.m_BeforeImg.CopyImage();
                            this.hWindow_Down.HobjectToHimage(ho_DonwBeforeImg);

                            DownHW.SetColor("red");
                            if (Cam.ImgWidth >= Cam.ImgHeight)
                            {
                                DownHW.DispCross(Cam.ImgHeight / 2, Cam.ImgWidth / 2, Cam.ImgWidth, 0);
                            }
                            else if (Cam.ImgWidth < Cam.ImgHeight)
                            {
                                DownHW.DispCross(Cam.ImgHeight / 2, Cam.ImgWidth / 2, Cam.ImgHeight, 0);
                            }
                            HTuple imgWidth, imgHeight;
                            ho_DonwBeforeImg.GetImageSize(out imgWidth, out imgHeight);

                        }
                    }
                });

            }
            catch
            {
                Form_Main.Instance().ShowMessage("相机控制错误catch！");
            }
        }

        private void btn_NoneIDownmage2_Click(object sender, EventArgs e)
        {
            if (ho_DonwBeforeImg.Key == IntPtr.Zero)
            {
                return;
            }
            try
            {
                DownHWC.addIconicVar(ho_DonwBeforeImg);
                DownHWC.resetAll();
                DownHWC.repaint();


            }
            catch { }
        }

        private void bt_ZMovePhotoPos_Click(object sender, EventArgs e)
        {
            try
            {
                double TargetPos = UpPhotoZ;
                if (MessageBox.Show($"轴_{AxisZ.m_strName}:移动到目标：{TargetPos} ; ", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                AxisZ.MoveAbsPosBaseManual(TargetPos);
            }
            catch (Exception ex)
            {
                
            }
           
        }

        private void bt_ZMoveZeroPos_Click(object sender, EventArgs e)
        {
            try
            {
                double TargetPos = 0;
                if (MessageBox.Show($"轴_{AxisZ.m_strName}:移动到目标：{TargetPos} ; ", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                AxisZ.MoveAbsPosBaseManual(TargetPos);
            }
            catch (Exception ex)
            {

            }

        }

        private void Bt_Move_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"轴_{AxisX.m_strName}:移动到目标：{UpPhotoX} ;  轴_{AxisY.m_strName}:移动到目标：{UpPhotoY} ", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            AxisX.MoveAbsPosBaseManual(UpPhotoX);
            AxisY.MoveAbsPosBaseManual(UpPhotoY);
        }

        private void Bt_DownPhotoMove_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"轴_{AxisX.m_strName}:移动到目标：{DownPhotoX} ;  轴_{AxisY.m_strName}:移动到目标：{DownPhotoY} ", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            AxisX.MoveAbsPosBaseManual(DownPhotoX);
            AxisY.MoveAbsPosBaseManual(DownPhotoY);
        }

        private void bt_DownZMovePhotoPos_Click(object sender, EventArgs e)
        {
            try
            {
                double TargetPos = DownPhotoZ;
                if (MessageBox.Show($"轴_{TipDownAxisZ.m_strName}:移动到目标：{TargetPos} ; ", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                TipDownAxisZ.MoveAbsPosBaseManual(TargetPos);
            }
            catch (Exception ex)
            {

            }
        }

        private void bt_TipDownZMoveZeroPos_Click(object sender, EventArgs e)
        {
            try
            {
                double TargetPos = 0;
                if (MessageBox.Show($"轴_{TipDownAxisZ.m_strName}:移动到目标：{TargetPos} ; ", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                TipDownAxisZ.MoveAbsPosBaseManual(TargetPos);
            }
            catch (Exception ex)
            {

            }
        }

        private void BtUpTipPhotoR_Click(object sender, EventArgs e)
        {
            try
            {
                if (WorkIndex < 0) return;
                //===== 2026-12-06 修改：角度与名字走工具方法（外壳读电爪，TipAxisR 为 null）=====
                //【修改前原文】double NowPosR = Math.Round(TipAxisR.m_NowPosMm, 3);
                double NowPosR = GetTipNowR();


                if (MessageBox.Show($"需要更新{GetCurTeachName()}-【{ GetTipAxisName() }】当前角度：{NowPosR}", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                dgv_TeachPoint.Rows[WorkIndex].Cells[2].Value = NowPosR;
            }
            catch (Exception ex)
            {


            }
        }

        private void BtUpDonwImageR_Click(object sender, EventArgs e)
        {
            try
            {
                if (WorkIndex < 0) return;

                if (MessageBox.Show($"需要更新{GetCurTeachName()}-【下方图像角度R】：{DownImageR}", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                dgv_TeachPoint.Rows[WorkIndex].Cells[3].Value = DownImageR;
            }
            catch (Exception ex)
            {


            }
        }

        private void BtUpImageR_Click(object sender, EventArgs e)
        {
            try
            {
                if (WorkIndex < 0) return;

                if (MessageBox.Show($"需要更新{GetCurTeachName()}-【上方图像角度R】：{UpImageR}", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                dgv_TeachPoint.Rows[WorkIndex].Cells[10].Value = UpImageR;
            }
            catch (Exception ex)
            {


            }
        }

        private void BtUpadateNewPos_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"需要更新{GetCurTeachName()}-【当前XY示教位置】：X:{AxisX.m_NowPosMm}Y:{AxisY.m_NowPosMm}", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            LastPutX = AxisX.m_NowPosMm;
            LastPutY = AxisY.m_NowPosMm;
        }
    }
}
