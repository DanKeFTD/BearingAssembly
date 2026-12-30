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
using System.IO;
using AttachMachine.VisionTool;
using ViewWindow.Model;
using MotionCardDll.YK;
using System.Runtime.InteropServices;

namespace AttachMachine
{
    public partial class Form_PosCam : DevComponents.DotNetBar.Metro.MetroForm
    {

        private short NumberIndex = 0;   //序号
        private short ParaIndex = 1;     //参数名称
        private short ValueIndex = 2;    //参数值

        private delegate void DelegateUpdateBtn();
        /// <summary>
        /// 定位：多模板匹配; 卡尺测量(可以不用)；检测:叠料检测；考虑取料半径
        /// </summary>
        /// 
        private CameraHK Cam;
        private CameraHK[] CamArry;
        private CamImageDeal m_CurDeal;      //方案A：当前绑定的相机+算法打包对象(相机与算法同源,共用同一份ToolList引用)
        private int CamParaIndex = 0;  //相机硬件参数索引
        private int PlateSelect = 0;   //工作平台选择
        //(1)模板匹配 确定位置
        private ShapeModelMatch ShModMatch = null;
        public ROIRectangle2 ROIRec2_SearchModel = new ROIRectangle2();      //产品模板匹配  搜索模板时的感兴趣区域
        public ROIRectangle2 ROIRec2_CreateModel = new ROIRectangle2();      //产品模板匹配  创建产品模板时的矩形区域
        public ROICircle ROICir_CreateModel = new ROICircle();               //产品模板匹配  创建产品模板时的圆形区域
        //重新设置模板中心
        public ROICircle ROICir_DrawCircle = new ROICircle();
        public ROIRectangle2 ROICir_DrawRectangle = new ROIRectangle2();
        //==========模板匹配工具临时结果数据
        double RowCheck1 = 0.0, ColumnCheck1 = 0.0;

        //(2)圆形卡尺 确定位置
        private C_MetrologyCircle MetroCircle = null;
        public ROICircle ROICirLocate_DrawCircle = new ROICircle();


        //===== 圆形卡尺（角度）=====
        //(3)角度检测
        public OtherPara otherPara = null;
        private C_MetrologyCircle2 MetroCircle_Mark = null;
        public ROICircle ROICircle_Mark = new ROICircle();

        //==========直线检测=========================
        private C_Metrology MetroLine = null;
        public ROILine ROI_LineCheck = new ROILine();

        //==========图像数据精度检测=========================
        public ImageDataCheck _ImageDataCheck;

        //===== 2026-12-28 修改：新增「取测试结果为基准」按钮用：标记当前检测项目本次「总体测试」是否已得到有效定位结果（Score>0）；
        //  切检测项目/重新加载参数时清零，避免把上一个项目或上一次的定位结果误当基准 =====
        private bool _hasTestResult = false;

        //========模板匹配(角度)=====
        private ShapeModelMatch2 ShModMatch_2 = null;
        public ROIRectangle2 ROIRec2_CreateModel_2 = new ROIRectangle2();  //创建产品模板时的矩形区域
        public ROIRectangle2 ROIRec2_Search_2 = new ROIRectangle2();       //搜索区域(单个矩形)
        public ROIRectangle2 ROIRec2_Search_2_1 = new ROIRectangle2();     //搜索区域(4个矩形)
        public ROIRectangle2 ROIRec2_Search_2_2 = new ROIRectangle2();     //搜索区域(4个矩形)
        public ROIRectangle2 ROIRec2_Search_2_3 = new ROIRectangle2();     //搜索区域(4个矩形)
        public ROIRectangle2 ROIRec2_Search_2_4 = new ROIRectangle2();     //搜索区域(4个矩形)
        public ROICircle ROICircle_Search_Big_2 = new ROICircle();         //搜索区域（大圆）
        public ROICircle ROICircle_Search_Small_2 = new ROICircle();       //搜索区域（小圆


        private C_MetrologyCircle l_MetroCircle = new C_MetrologyCircle();
        public ROIRectangle2 ROIRec2_DrawRectangle = new ROIRectangle2();   //重新设置模板中心


        //======NCC模板匹配 确定位置
        private NccModelMatch NccModMatch = null;

        //(4)前段镜筒组立工艺检测
        //public DealPreBarryCheck BarryCheck = null;
        public C_MetrologyCircle BarryCirCheck = null;
        public SelfCheckPara BarryAreaCheck = null;
        public ROICircle ROIBarryCirLocate_DrawCircle = new ROICircle();


        //斑点检测工具
        public CheckAlgo CurCheckAlog = null;
        public AraBlobData CreaBlob = null;   //当前检测工具
        public ROIRectangle2 CurBlobRoiRec2 = new ROIRectangle2();


        //预处理
        public DealPreProcess PrePocess;
        public CamPara m_CamPara = null;
        //ROI有料检测区域;
        public ROICircle ROICheckCir = new ROICircle();
        //截取区域
        public ROIRectangle1 PRoi = new ROIRectangle1();
        public HImage Pimage = new HImage();
        public HWndCtrl PHWC;
        public HWindow PHW;


        //(4)相机畸变矫正
        public C_LenCalb CamCaltab = null;
        /// <summary>
        /// 离线图像路径
        /// </summary>
        //string path_AddImage = "";
        /// <summary>
        /// 加载离线图像的张数
        /// </summary>
        //int int_AddImageNumber = 0;
        /// <summary>
        /// 加载离线图像集合
        /// </summary>
        public List<HImage> list_AddHImage = new List<HImage>();


        public DealPosAlgo CurVisionToolCol;
        public List<VisionAbstract> ToolList;


        private HTuple GlobalImgWidth, GlobalImgHeight;
        //全局图像(原图)
        public HImage ho_BeforeImg = new HImage();
        //全局图像(转化以后的图像)
        public HImage ho_Img = new HImage();

        //油墨检测
        public SelfCheckPara LensCheck;


        public HWndCtrl HWC;
        public HWindow HW;
        public ROIController ROICont;

        public int CheckIndex=-1;
        
        public HWindowControl GetHWC()
        {
            return this.hWindow_Final1.hWindowControl;
        }
        public string[] CheckNameArry = new String[] { };


        public int IsA1Index=0;

        /// <summary>
        /// 方案A：绑定一台相机及其算法包。相机、算法、检测项名称三者同源，
        /// UI 与自动运行共用同一份 ToolList 引用——界面改参数即改运行参数，无需再回写。
        /// 检测项名称直接取自算法实例的 CheckName，避免外部数组与实例错位。
        /// 多相机复用：切换相机时再次调用本方法即可重新绑定，无需 new 新窗体。
        /// </summary>
        public Form_PosCam(CamImageDeal deal)
        {
            InitializeComponent();
            BindDeal(deal);
        }

        /// <summary>
        /// 绑定/切换相机算法包。供构造函数及多相机运行时切换调用。
        /// </summary>
        public void BindDeal(CamImageDeal deal)
        {
            //===== 2026-12-24 修改：切换相机/重新绑定算法包前先退出连续预览，否则旧相机会一直被留在连续模式 =====
            if (_isLive)
                StopContinuousGrab();
            if (deal == null || deal.ToolList == null || deal.ToolList.Count == 0)
            {
                m_CurDeal = null;
                Cam = null;
                ToolList = new List<VisionAbstract>();
                CheckNameArry = new string[] { };
                SelectCheckVision.Items.Clear();
                return;
            }

            m_CurDeal = deal;
            Cam = deal.Cam;                 //相机来自同一个打包对象,不再取 CamArry[0]
            ToolList = deal.ToolList;       //直接引用运行实例的唯一一份算法列表

            HWC = this.hWindow_Final1.viewWindow._hWndCtrl;
            HW = this.hWindow_Final1.hWindowControl.HalconWindow;
            ROICont = this.hWindow_Final1.viewWindow._roiController;

            //先重置状态并初始化表格,再填充下拉框(Add首项会触发SelectedIndexChanged自动加载工具并启用控件)
            CheckIndex = -1;
            CurVisionToolCol = null;
            groupBoxVision.Enabled = false;
            btn_OneShot.Enabled = false;
            btn_ContinueGrap.Enabled = false;
            superTabControl1.Enabled = false;

            InitBlobGrid();
            InitBlob2Grid();
      
            //检测项名称来自算法实例自身,保证界面项与算法实例一一对应
            CheckNameArry = new string[ToolList.Count];
            SelectCheckVision.Items.Clear();
            for (int i = 0; i < ToolList.Count; i++)
            {
                CheckNameArry[i] = ToolList[i].CheckName;
                SelectCheckVision.Items.Add($"{CheckNameArry[i]}_{i}");
            }

            //若添加项未自动选中,手动选中首项以触发加载
            if (SelectCheckVision.SelectedIndex < 0 && SelectCheckVision.Items.Count > 0)
                SelectCheckVision.SelectedIndex = 0;
        }

        public Form_PosCam(CameraHK[] Camera, List<VisionAbstract> toolCollections,string [] checkNamaeArry,int _IsA1Index=0)
        {
            InitializeComponent();
            CamArry = Camera;
            ToolList = toolCollections;
            CheckNameArry = checkNamaeArry;
            HWC = this.hWindow_Final1.viewWindow._hWndCtrl;
            HW = this.hWindow_Final1.hWindowControl.HalconWindow;
            ROICont = this.hWindow_Final1.viewWindow._roiController;
            SelectCheckVision.Items.Clear();
            for (int i = 0; i < checkNamaeArry.Length; i++)
            {
                SelectCheckVision.Items.Add($"{checkNamaeArry[i]}_{i}");
            }

            InitBlobGrid();
            InitBlob2Grid();
            SelectBlobToo.Items.Clear();
            DealPosAlgo temp = (DealPosAlgo)toolCollections[0];
            for (int i = 0; i < temp.BlobCheck.BlobCheckArry.Length; i++)
            {
                SelectBlobToo.Items.Add($"{temp.BlobCheck.BlobCheckArry[i]}");
            }


            IsA1Index = _IsA1Index;
        }


        public Form_PosCam(CameraHK[]Camera, List<VisionAbstract> toolCollections)
        {
            InitializeComponent();
            CamArry = Camera;
            ToolList = toolCollections;
            HWC = this.hWindow_Final1.viewWindow._hWndCtrl;
            HW = this.hWindow_Final1.hWindowControl.HalconWindow;
            ROICont = this.hWindow_Final1.viewWindow._roiController;

            GetCurTool(0);
            groupBoxVision.Enabled = true;
            btn_OneShot.Enabled = true;
            btn_ContinueGrap.Enabled = true;
            superTabControl1.Enabled = true;
            ShowCameraIsConnect();
            ShowAllVisionParaToUI();
        }
        public Form_PosCam() { }
        private void SelectCheckVision_SelectedIndexChanged(object sender, EventArgs e)
        {
            //===== 2026-12-24 修改：切换检测项目前先退出连续预览（不同检测项共用同一台相机，切走后继续刷会错乱）=====
            if (_isLive)
                StopContinuousGrab();

            try
            {
                this.hWindow_Final1.hv_window.ClearWindow();
                if (SelectCheckVision.SelectedIndex < 0)
                    return;
                CheckIndex = SelectCheckVision.SelectedIndex;
                GetCurTool(CheckIndex);

                SelectBlobToo.Items.Clear();
                for (int i = 0; i < CurVisionToolCol.BlobCheck.BlobCheckArry.Length; i++)
                {
                    SelectBlobToo.Items.Add($"{CurVisionToolCol.BlobCheck.BlobCheckArry[i]}");
                }

                ShowCameraIsConnect();
                ShowAllVisionParaToUI();
                groupBoxVision.Enabled = true;
                btn_OneShot.Enabled = true;
                btn_ContinueGrap.Enabled = true;
                superTabControl1.Enabled = true;
            }
            catch (Exception ex)
            {

            }
        }

        /// <summary>
        /// 显示相机是否
        /// </summary>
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

                double ExpMax , ExpMin ;
                int nRet = Cam.GetExpourseTimeRange(out ExpMin, out ExpMax);
                sld_ExpTime.Maximum = (int)ExpMax;
                sld_ExpTime.Minimum = (int)ExpMin;
                iIn_ExpTime.MaxValue = (int)ExpMax;
                iIn_ExpTime.MinValue = (int)ExpMin;

                double GainMax , GainMin ;
                nRet = Cam.GetGainRange(out GainMin, out GainMax);
                sld_Gain.Maximum = (int)GainMax;
                sld_Gain.Minimum = (int)GainMin;
                iIn_Gain.MaxValue = (int)GainMax;
                iIn_Gain.MinValue = (int)GainMin;


                sld_ExpTime.Value = Convert.ToInt32(Cam.m_CamPara.ExpourseTime);
                sld_Gain.Value = Convert.ToInt32(Cam.m_CamPara.Gain);
                iIn_ExpTime.Value = Convert.ToInt32(Cam.m_CamPara.ExpourseTime);
                iIn_Gain.Value = Convert.ToInt32(Cam.m_CamPara.Gain);

              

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
            if (Cam == null || !Cam.m_IsOpen)
            {
                MessageBox.Show("相机未连接！");
                return;
            }
            if (CurVisionToolCol == null)
            {
                MessageBox.Show("请加载视觉参数！");
                return;
            }
            try
            {
                //===== 2026-12-24 修改：点单帧前先退出连续预览（原来这里只有被注释的 timer1.Stop()，连续采集其实没被停）=====
                if (_isLive)
                    StopContinuousGrab();

                //清除标志位
                Cam.m_bGetImgFinish = false;

                Cam.采图开始时间 = TimeDelay.GetCurrentTimeMsStatic();
                Cam.StopGrab();
                Cam.SetTrigerMode(1);   //软件触发模式
                Cam.StartGrab();
                Cam.SoftTrigger();

                btn_ContinueGrap.Checked = false;
                //timer1.Stop();
                btn_OneShot.Enabled = false;

                bool bFlag = true;
                Task.Run(() =>
                {
                    while (bFlag)
                    {
                        if (Cam.m_bGetImgFinish)
                        {
                            bFlag = false;
                            Cam.m_bGetImgFinish = false;

                            Cam.m_CamImg = PrePocess.ScaleImage(ref Cam.m_BeforeImg);
                            //
                            ho_BeforeImg = Cam.m_BeforeImg.CopyImage();
                            ho_Img = Cam.m_CamImg.CopyImage();
                            //
                            this.hWindow_Final1.HobjectToHimage(Cam.m_CamImg);
                            //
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
                            this.GlobalImgWidth = imgWidth;
                            this.GlobalImgHeight = imgHeight;

                            UpdateBtn();
                        }
                    }
                });

            }
            catch
            {
                Form_Main.Instance().ShowMessage("相机控制错误catch！");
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
            btn_OneShot.Enabled = true;
        }

        bool bFlag = true;
        private static readonly object ContinuDispLock = new object();
        //===== 2026-12-24 修改：新增连续采集预览状态字段（旧实现用读回触发模式当开关，读失败返回0=Continuous会导致按钮行为反转）=====
        private bool _isLive = false;            //true=正在连续采集预览
        private int _prevTrigerMode = 1;         //进入连续采集前的触发模式（默认1软触发），退出时原样恢复
        private long _lastPreviewSeq = -1;       //上一次已显示的预览帧序号

        private void btn_ContinueGrap_Click(object sender, EventArgs e)
        {
            if (Cam == null || !Cam.m_IsOpen)
            {
                MessageBox.Show("相机未连接！");
                return;
            }
            if (CurVisionToolCol == null)
            {
                MessageBox.Show("请加载视觉参数！");
                return;
            }
            if (!Cam.m_IsOpen)
            {
                MessageBox.Show("相机未连接！");
                return;
            }
            if (CurVisionToolCol == null)
            {
                MessageBox.Show("请加载视觉参数！");
                return;
            }
            try
            {
                //===== 2026-12-24 修改：连续采集改为本地状态机 _isLive 控制，退出统一走 StopContinuousGrab()；
                //      旧实现只切换触发模式，timer1 没有 Tick 处理函数界面不刷新，且用读回的触发模式当开关
                //      （读失败返回0恰好等于Continuous，按钮行为会反转）（旧代码保留在下面注释里）=====
//                if (Cam.GetTrigerMode() != (int)TriggerModeEnum.Continuous)
//                {
//                    Cam.StopGrab();
//                    Cam.SetTrigerMode(0);  //连续模式
//                    Cam.StartGrab();
//                    btn_ContinueGrap.Checked = true;
//
//                    timer1.Interval = 50;
//                    timer1.Start();
//                }
//                else
//                {
//                    Cam.StopGrab();
//                    Cam.SetTrigerMode(1);  //触发模式
//                    Cam.StartGrab();
//                    btn_ContinueGrap.Checked = false;
//
//                    timer1.Stop();
//                }
                if (!_isLive)
                {
                    //自动运行中不允许进入连续预览：相机会被切到连续模式，自动流程的软触发/硬触发就取不到图
                    if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun)
                    {
                        Form_Main.Instance().ShowMessage("自动运行中，不允许连续采集！");
                        return;
                    }
                    //记录进入前的触发模式，退出时原样恢复（旧实现写死恢复成1）
                    _prevTrigerMode = Cam.GetTrigerMode();
                    if (_prevTrigerMode != (int)TriggerModeEnum.Single)
                        _prevTrigerMode = (int)TriggerModeEnum.Single;

                    Cam.StopGrab();
                    Cam.SetTrigerMode(0);  //连续模式
                    Cam.PreviewMode = true;  //先开预览标志再StartGrab，回调从第一帧起就按预览处理
                    Cam.StartGrab();

                    _lastPreviewSeq = System.Threading.Interlocked.Read(ref Cam.PreviewSeq);
                    _isLive = true;
                    btn_ContinueGrap.Checked = true;
                    timer1.Interval = 33;    //约30fps刷新，只显示最新帧，中间帧丢掉无妨
                    timer1.Start();
                }
                else
                {
                    StopContinuousGrab();
                }
            }
            catch
            {
                Form_Main.Instance().ShowMessage("相机控制错误catch！");
            }
        }

        /// <summary>
        /// 退出连续采集预览：停定时器→停连续→恢复进入前的触发模式；最后一帧已在 Cam.m_CamImg/ho_Img 里，供测试/保存/画ROI使用
        /// </summary>
        private void StopContinuousGrab()
        {
            //===== 2026-12-24 修改：新增统一退出入口（旧实现没有退出恢复逻辑，切检测项/切页/关窗/单帧/测试都不会停连续）=====
            try
            {
                timer1.Stop();
                bool bWasLive = _isLive;
                _isLive = false;
                btn_ContinueGrap.Checked = false;

                if (Cam == null || !Cam.m_IsOpen)
                    return;

                if (bWasLive)
                {
                    Cam.StopGrab();
                    Cam.SetTrigerMode(_prevTrigerMode);  //恢复进入前的触发模式
                    Cam.PreviewMode = false;             //停了之后再关预览标志，避免与回调线程竞态
                    Cam.StartGrab();
                }
                else
                {
                    Cam.PreviewMode = false;
                }
            }
            catch
            {
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //===== 2026-12-24 修改：新增连续预览刷新（原来 timer1 只有 Start/Stop 没有 Tick 处理，点了连续画面不刷新）=====
            try
            {
                if (!_isLive || Cam == null || !Cam.m_IsOpen)
                    return;

                //自动运行开始时自动退出连续预览，避免占着相机导致自动流程取不到图
                if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun)
                {
                    StopContinuousGrab();
                    return;
                }

                //掩膜编辑中不刷新：HWindow_Final.Image 的 setter 会 EndPaintEdit(false) 把掩膜编辑直接退出
                if (hWindow_Final1.InPaintEditMode)
                    return;

                //只有回调真正来了新图才刷新（用 PreviewSeq 帧序号判断，不再和单帧/自动流程抢 m_bGetImgFinish）
                long lSeq = System.Threading.Interlocked.Read(ref Cam.PreviewSeq);
                if (lSeq == _lastPreviewSeq)
                    return;
                _lastPreviewSeq = lSeq;

                //UI 线程读、回调线程写 m_BeforeImg，必须在锁内取快照；不能把 m_BeforeImg 引用直接传去显示
                //===== 2026-12-24 修正：m_imgLock 是 CamImageDeal（打包对象 m_CurDeal）上的字段，不在 CameraHK(Cam) 上；
                //      回调 CamCalBackFun 锁的正是这个对象，必须用同一个锁才能互斥（旧写法 Cam.m_imgLock 编译报 CS1061）=====
                HImage hoRaw;
                if (m_CurDeal == null) { StopContinuousGrab(); return; }
                lock (m_CurDeal.m_imgLock)
                {
                    if (Cam.m_BeforeImg == null || Cam.m_BeforeImg.Key == IntPtr.Zero)
                        return;
                    hoRaw = Cam.m_BeforeImg.CopyImage();
                }

                //与单帧一致：ho_BeforeImg=原图快照，启用预处理时处理后的图作为 Cam.m_CamImg/ho_Img，
                //这样停止连续后「总体测试/批量测试/画ROI/保存」直接用的就是最后一帧
                ho_BeforeImg = hoRaw;
                HImage hoPre = (PrePocess == null) ? hoRaw : PrePocess.ScaleImage(ref hoRaw);
                Cam.m_CamImg = hoPre;
                ho_Img = Cam.m_CamImg.CopyImage();

                this.hWindow_Final1.HobjectToHimage(Cam.m_CamImg);

                //十字线用图像实际尺寸（Cam.ImgWidth/ImgHeight 工程里没有赋值恒为0，原来按它们画十字是无效的）
                HTuple imgWidth, imgHeight;
                ho_BeforeImg.GetImageSize(out imgWidth, out imgHeight);
                this.GlobalImgWidth = imgWidth;
                this.GlobalImgHeight = imgHeight;
                HW.SetColor("red");
                if (imgWidth.D >= imgHeight.D)
                    HW.DispCross(imgHeight.D / 2, imgWidth.D / 2, imgWidth.D, 0);
                else
                    HW.DispCross(imgHeight.D / 2, imgWidth.D / 2, imgHeight.D, 0);
            }
            catch
            {
            }
        }

        //===== 2026-12-24 修改：页签切走/窗体隐藏或销毁时自动退出连续预览，避免相机留在连续模式影响自动流程 =====
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (!this.Visible && _isLive)
                StopContinuousGrab();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (_isLive)
                StopContinuousGrab();
            base.OnHandleDestroyed(e);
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
        //    if (Cam.m_CamImg.Key == IntPtr.Zero)
        //    {
        //        return;
        //    }
        //    try
        //    {
        //        HWC.addIconicVar(Cam.m_CamImg);
        //        //HWC.setViewState(HWndCtrl.MODE_VIEW_ZOOM);

        //        HWC.setViewState(HWndCtrl.MODE_VIEW_ZOOMWINDOW);

        //        btn_ScaleImage.Checked = true;
        //        btn_MoveImage.Checked = false;
        //    }
        //    catch { }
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
                if (PrePocess == null)
                {
                    MessageBox.Show("请加载视觉参数！");
                    return;
                }
                if (OpenImgDialog.ShowDialog() == DialogResult.OK)
                {
                    if (OpenImgDialog.FileName != null)
                    {
                        Task.Run(() =>
                        {
                            ho_BeforeImg = new HImage(OpenImgDialog.FileName);
                            HTuple imgWidth, imgHeight;
                            ho_BeforeImg.GetImageSize(out imgWidth, out imgHeight);
                            Cam.m_SrcImg = ho_BeforeImg.CopyImage();
                            Cam.m_BeforeImg = ho_BeforeImg.CopyImage();
                            this.GlobalImgWidth = imgWidth;
                            this.GlobalImgHeight = imgHeight;
                            this.hWindow_Final1.IsOnceShow = true;
                           
                            Cam.m_CamImg = PrePocess.ScaleImage(ref ho_BeforeImg);
                            ho_Img = ho_BeforeImg.CopyImage();
                            this.hWindow_Final1.HobjectToHimage(Cam.m_CamImg);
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
                string strFolderPath = Application.StartupPath + "\\Image\\" + Cam.m_camRemarks;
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
            GetCamParaFromUi();
            GetModelMatchParaFromUI();
            GetMetroCirclePara();

            GetPreCheckParaFromUI();

            GetPara形态学_Mark();
            GetOtherParaFromUI();

            GetModelMatchParaFromUI_2();
            GetNccModelMatchParaFromUI();

            GetLIneMeasPara();

            GetImageDataCheckPara();
        }
        public void ShowAllVisionParaToUI()
        {
            ShowCamParaToUi();
            ShowModelMatchParaToUI();
            ShowMetroCirclePara();

            ShowPreCheckParaToUI();

            ShowPara形态学_Mark();
            ShowOtherParaToUI();
            ShowModelMatchParaToUI_2();
            ShowNccModelMatchParaToUI();
            ShowLineMeasPara();
            //===== 2026-12-21 修改：切换检测项目时把 _ImageDataCheck 的值显示到「数据检测」页（原总入口未调用，导致本页空白）=====
            ShowImageDataCheckPara();

        }

        public void GetModelMatchParaFromUI()
        {
            ShModMatch.m_dAngleStart = din_AngleStart.Value;
            ShModMatch.m_dAngleExtent = din_AngleExtent.Value;
            ShModMatch.m_nContrast_High = iIn_Contrast_High.Value;
            ShModMatch.m_nContrast_Low = iIn_Contrast_Low.Value;
            ShModMatch.m_nMinSize = iIn_MinSize.Value;

            ShModMatch.m_nMetric = cbx_极性选择.SelectedIndex;
            ShModMatch.m_nMinContrast = iIn_MinContrast.Value;

            ShModMatch.m_nFindNum = iIn_FindNum.Value;
            ShModMatch.m_dMiniScore = dIn_MiniScore.Value;

            ShModMatch.m_CreateRec2 = ROIRec2_CreateModel.getROIData();
            ShModMatch.m_CreateRec2ROI = ROIRec2_CreateModel.getROIRegion();
            ShModMatch.m_PaintRegion = hWindow_Final1.GetPaintRegion();

            ShModMatch.m_SearchRec2 = ROIRec2_SearchModel.getROIData();
            ShModMatch.m_SearchROI = ROIRec2_SearchModel.getROIRegion();

            ShModMatch.StandRow = dIn_StandRow.Value;
            ShModMatch.StandCol = dIn_StandCol.Value;



        }
        public void ShowModelMatchParaToUI()
        {
            try
            {
                din_AngleStart.Value = ShModMatch.m_dAngleStart;
                din_AngleExtent.Value = ShModMatch.m_dAngleExtent;

                iIn_Contrast_Low.Value = ShModMatch.m_nContrast_Low;
                iIn_Contrast_High.Value = ShModMatch.m_nContrast_High;
                iIn_MinContrast.Value = ShModMatch.m_nMinContrast;

                cbx_极性选择.SelectedIndex = ShModMatch.m_nMetric;
                iIn_MinSize.Value = ShModMatch.m_nMinSize;

                iIn_FindNum.Value = ShModMatch.m_nFindNum;
                dIn_MiniScore.Value = ShModMatch.m_dMiniScore;

                dIn_StandRow.Value = ShModMatch.StandRow;
                dIn_StandCol.Value = ShModMatch.StandCol;
                Cb_UseShapeModel.Checked = ShModMatch.m_bUse;

                //模板创建区域—矩形
                double row, col, phi, len1, len2;
                row = ShModMatch.m_CreateRec2[0].D;
                col = ShModMatch.m_CreateRec2[1].D  ;
                phi = -ShModMatch.m_CreateRec2[2].D;
                len1 = ShModMatch.m_CreateRec2[3].D;
                len2 = ShModMatch.m_CreateRec2[4].D ;
                ROIRec2_CreateModel.createRectangle2(col, row, len1, len2, phi);
                ShModMatch.m_CreateRec2ROI = ROIRec2_CreateModel.getROIRegion();
                //模板创建区域—涂抹
                hWindow_Final1.SetPaintRegion(ShModMatch.m_PaintRegion);
                //模板搜索区域
                row = ShModMatch.m_SearchRec2[0].D;
                col = ShModMatch.m_SearchRec2[1].D;
                phi = -ShModMatch.m_SearchRec2[2].D;
                len1 = ShModMatch.m_SearchRec2[3].D;
                len2 = ShModMatch.m_SearchRec2[4].D;
                ROIRec2_SearchModel.createRectangle2(col, row, len1, len2, phi);     //create
                ShModMatch.m_SearchROI = ROIRec2_SearchModel.getROIRegion();


            }
            catch(Exception ex)
            {
                //Form_Main.Instance().ShowMessage(Cam.m_CamPara.SectionName + "模板定位参数显示失败catch");

                Form_Main.Instance().ShowMessage(Cam.m_CamPara.SectionName + $"模板定位参数显示失败catch{ex.ToString()}");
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
            if (MetroCircle.m_MeasureSelect == "first")
            {
                cbx_选择点_圆定位.SelectedIndex = 0;
            }
            else
            {
                cbx_选择点_圆定位.SelectedIndex = 1;
            }

            din_分数_圆定位.Value = MetroCircle.m_MinScore;



            double row, col, radius;
            row = MetroCircle.ht_InCirclePara[0].D;
            col = MetroCircle.ht_InCirclePara[1].D;
            radius = MetroCircle.ht_InCirclePara[2].D;
            ROICirLocate_DrawCircle.createCircle(col, row, radius);
            checkBox1.Checked = MetroCircle.m_useMetrology;

        }


        public void GetCamParaFromUi()
        {
            m_CamPara.ExpourseTime = iIn_ExpTime.Value;
            m_CamPara.Gain = iIn_Gain.Value;
        }
        public void ShowCamParaToUi()
        {
            try
            {
                sld_ExpTime.Value = Convert.ToInt32(m_CamPara.ExpourseTime);
                sld_Gain.Value = Convert.ToInt32(m_CamPara.Gain);
                iIn_ExpTime.Value = Convert.ToInt32(m_CamPara.ExpourseTime);
                iIn_Gain.Value = Convert.ToInt32(m_CamPara.Gain);

                Cam.SetExpourseTime(m_CamPara.ExpourseTime);
                Cam.SetGain((float)m_CamPara.Gain);
            }
            catch(Exception ex)
            {
                Form_Main.Instance().ShowMessage(Cam.m_CamPara.SectionName + $"参数显示失败catch{ex.ToString()}");
            }
        }

        public void GetOtherParaFromUI()
        {

            if (rbtn_useAngleCheck.Checked)
            {
                CurVisionToolCol.OtherPara.nAngleMode = 1;
            }
            else if (rbtn_UseModelAngle.Checked)
            {
                CurVisionToolCol.OtherPara.nAngleMode = 2;
            }
            else if (rbtn_UseRecAngle.Checked)
            {
                CurVisionToolCol.OtherPara.nAngleMode = 3;
            }
            else if (rbtn_UseMark.Checked)
            {
                CurVisionToolCol.OtherPara.nAngleMode = 4;
            }

            if (rbtn_模板_Mark.Checked)
            {
                CurVisionToolCol.OtherPara.nAngleMarkType = 1;
            }
            else if (rbtn_形态学_Mark.Checked)
            {
                CurVisionToolCol.OtherPara.nAngleMarkType = 2;
            }
            else if (rbtn_NCC_Mark.Checked)
            {
                CurVisionToolCol.OtherPara.nAngleMarkType = 3;
            }
            else if (rbtn_Line_Mark.Checked)
            {
                CurVisionToolCol.OtherPara.nAngleMarkType = 4;
            }
            CurVisionToolCol.OtherPara.nAlgoAngleType = 1;
            //if (rbtn_X轴正方向.Checked)
            //{
            //    OtherPara.nAlgoAngleType = 1;
            //}
            //else if (rbtn_Y轴正方向.Checked)
            //{
            //    OtherPara.nAlgoAngleType = 2;
            //}
            //else if (rbtn_X轴负方向.Checked)
            //{
            //    OtherPara.nAlgoAngleType = 3;
            //}
            //else if (rbtn_Y轴负方向.Checked)
            //{
            //    OtherPara.nAlgoAngleType = 4;
            //}

        }
        public void ShowOtherParaToUI()
        {
            try
            {
                if (otherPara.nAngleMode == 1)
                {
                    rbtn_useAngleCheck.Checked = true;
                }
                else if (otherPara.nAngleMode == 2)
                {
                    rbtn_UseModelAngle.Checked = true;
                }
                else if (otherPara.nAngleMode == 3)
                {
                    rbtn_UseRecAngle.Checked = true;
                }
                else if (otherPara.nAngleMode == 4)
                {
                    rbtn_UseMark.Checked = true;
                }

                if (CurVisionToolCol.OtherPara.nAngleMarkType == 1)
                {
                    rbtn_模板_Mark.Checked = true;
                }
                else if (CurVisionToolCol.OtherPara.nAngleMarkType == 2)
                {
                    rbtn_形态学_Mark.Checked = true;
                }
                else if (CurVisionToolCol.OtherPara.nAngleMarkType == 3)
                {
                    rbtn_NCC_Mark.Checked = true;
                }
                else if (CurVisionToolCol.OtherPara.nAngleMarkType == 4)
                {
                    rbtn_Line_Mark.Checked = true;
                }

            }
            catch
            {
                Form_Main.Instance().ShowMessageFront(Cam.m_camRemarks + "光源参数显示失败catch");
            }
        }
        #endregion





        private void btn_ImageTestAll_Click(object sender, EventArgs e)
        {

            try
            {
                //===== 2026-12-24 修改：测试前先退出连续预览，用冻结下来的最后一帧跑算法 =====
                if (_isLive)
                    StopContinuousGrab();

                if (ho_Img.Key == IntPtr.Zero)
                {
                    Form_Main.Instance().ShowMessage("图像为空!");
                    return;
                }
                if (CurVisionToolCol == null)
                {
                    MessageBox.Show("请加载视觉参数！");
                    return;
                }
                CurVisionToolCol.SetCompareImagexy(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                //===== 2026-12-28 修改：总体测试前先清标记，测完按模板匹配分数判断是否拿到了有效定位结果（模板NG时 Score 被置0，精度NG时 X/Y/R 仍是有效测量值）=====
                _hasTestResult = false;
                CurVisionToolCol.AlgoProcess(Cam, 0);
                CurVisionToolCol.AutoWindowDisplay(this.hWindow_Final1, Cam, 12,0);
                //===== 2026-12-28 修改：记录本次总体测试是否得到有效定位结果，供「取测试结果为基准」按钮判断 =====
                _hasTestResult = CurVisionToolCol.AlgoReasult != null && CurVisionToolCol.AlgoReasult.Score[0] > 0;
            }
            catch
            {

            }

        }

        //===== 2026-12-28 修改：新增「取测试结果为基准」按钮事件（数据检测页，基准图像X/Y/R 右侧）=====
        //  把「总体测试」AlgoProcess(Cam,0) 得到的定位结果直接写入 UI 基准：
        //  DealPosAlgo 里精度管控用的就是 AlgoReasult.Col[0]=X、Row[0]=Y、ResultDeg[0]=R（ImageDataCheck.ImageResCheck(Col,Row,ResultDeg)），
        //  这里取同一组值，保证基准和实际比较口径一致；旧版要人工把结果抄进三个输入框。
        private void btn_SetBaseFromTest_Click(object sender, EventArgs e)
        {
            try
            {
                if (CurVisionToolCol == null || _ImageDataCheck == null)
                {
                    Form_Main.Instance().ShowMessage("请加载视觉参数！");
                    return;
                }
                if (!_hasTestResult || CurVisionToolCol.AlgoReasult == null)
                {
                    Form_Main.Instance().ShowMessage("请先点击「总体测试」得到定位结果，再取基准！");
                    return;
                }
                double curX = CurVisionToolCol.AlgoReasult.Col[0];
                double curY = CurVisionToolCol.AlgoReasult.Row[0];
                double curR = CurVisionToolCol.AlgoReasult.ResultDeg[0];
                din_BaseImageX.Value = curX;
                din_BaseImageY.Value = curY;
                din_BaseImageR.Value = curR;
                //同步写进当前检测项目的 ImageDataCheck，下次总体测试立即按新基准算偏差；掉电保存仍要点「保存」按钮
                GetImageDataCheckPara();
                Form_Main.Instance().ShowMessage("已写入基准：" + curX.ToString("0.000") + " / " + curY.ToString("0.000") + " / " + curR.ToString("0.000") + "，请点击「保存」使参数生效");
            }
            catch
            {
                Form_Main.Instance().ShowMessage("写入基准失败catch！");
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
                HRegion paintRegion = this.hWindow_Final1.GetPaintRegion();
                if (paintRegion != null)
                {
                    HRegion interRoi = ModelReg.Intersection(paintRegion);
                    ModelReg = ModelReg.Difference(interRoi);
                }
                //获取参数
                this.GetModelMatchParaFromUI();
                HTuple CurRow, CurCol;   //创建出来的轮廓 ，仿射变换以后的位置
                HXLDCont CurModelCont;
                bool bRet = ShModMatch.CreateShapeModel(ho_Img, ModelReg, out CurModelCont, out CurRow, out CurCol);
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
                dIn_StandRow.Value = ShModMatch.StandRow;
                dIn_StandCol.Value = ShModMatch.StandCol;

                HW.SetLineStyle(new HTuple());
                HImage img = ho_Img.CopyImage();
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

        private void Cb_UseShapeModel_CheckedChanged(object sender, EventArgs e)
        {
            if (Cb_UseShapeModel.Checked)
            {
                ShModMatch.m_bUse = true;
            }
            else
            {
                ShModMatch.m_bUse = false;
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
            dIn_StandRow.Value = ShModMatch.StandRow;
            dIn_StandCol.Value = ShModMatch.StandCol;
        }

        private void btn_SaveAll_Click(object sender, EventArgs e)
        {
            if (CurVisionToolCol == null)
            {
                MessageBox.Show("请加载视觉参数！");
                return;
            }
            if (CamParaIndex == 0 && CPath.ProductName == "")
            {
                Form_Main.Instance().ShowMessage("产品为空，无法保存");
                return;
            }
            try
            {
                GetAllParaFromUI();
                CurVisionToolCol.WriteCheckPara(CPath.VisionParaFolderPath);
                C_MessageBoxTimeOut.Show("参数保存成功", "提示", 600);
            }
            catch
            {
                Form_Main.Instance().ShowMessage("参数保存失败");
            }
        }

        private void Form_TrayCam_Load(object sender, EventArgs e)
        {
            //if (CPath.ProductName != "")
            //{
            //    //this.ShowAllVisionParaToUI();
            //    //ShowFeatureParaToUI();
            //    //ShowAngleCheckParaToUI();
            //}
           
        }

        private void btn_ROIRectangle_Add_Click(object sender, EventArgs e)
        {
            if (ho_Img == null)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                HImage img = new HImage();
                img = ho_Img.CopyImage();
                HWC.addIconicVar(img);

                HTuple Width, Height;
                HOperatorSet.GetImageSize(Cam.m_CamImg, out Width, out Height);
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

            if (ho_Img == null)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                HImage img = new HImage();
                img = ho_Img.CopyImage();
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
            if (ho_Img == null)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                HImage img = ho_Img.CopyImage();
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
                Form_Main.Instance().ShowMessage("创建模板区域错误catch！");
            }
        }

        private void btn_ROICircle_Dec_Click(object sender, EventArgs e)
        {
            if (ho_Img == null)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                HImage img = ho_Img.CopyImage();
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


        public void GetPreCheckParaFromUI()
        {
            PrePocess.ImageMult = iin_ImgScale.Value;
            PrePocess.ImageAdd = iin_ImgLight.Value;

            PrePocess.ImageFactor = iin_Factor.Value;
            PrePocess.ImageMask = iin_Mask.Value;
        }

        public void ShowPreCheckParaToUI()
        {
            try
            {

                iin_ImgScale.Value = (int)PrePocess.ImageMult;
                iin_ImgLight.Value = (int)PrePocess.ImageAdd;
                sld_ImgScale.Value = (int)PrePocess.ImageMult;
                sld_ImgLight.Value = (int)PrePocess.ImageAdd;

                sld_Mask.Value = PrePocess.ImageMask;
                sld_Factor.Value = (int)PrePocess.ImageFactor;
                iin_Mask.Value = PrePocess.ImageMask;
                iin_Factor.Value = (int)PrePocess.ImageFactor;

                cbx_UsePreProcess.Checked = PrePocess.UsePreEnable;
            }
            catch (Exception ex)
            {


            }

        }

        private void rbtn_useAngleCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtn_useAngleCheck.Checked)
            {

                //TrayCheck.UseAngleCheck = false;
                //TrayCheck.ShakeProAngleCheckStyle = -1;
            }
        }

        private void rbtn_UseModelAngle_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtn_UseModelAngle.Checked)
            {
                //TrayCheck.UseAngleCheck = true;
                //TrayCheck.ShakeProAngleCheckStyle = 0;
            }
        }

        private void rbtn_UseRecAngle_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtn_UseRecAngle.Checked)
            {

                //TrayCheck.UseAngleCheck = true;
                //TrayCheck.ShakeProAngleCheckStyle = 1;

            }
        }


        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {

                MetroCircle.m_useMetrology = true;
            }
            else
            {

                MetroCircle.m_useMetrology = false;
            }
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

    
        private void buttonX3_Click(object sender, EventArgs e)
        {
            try
            {
                if (ShModMatch.StandRow == 0 || ShModMatch.StandCol == 0)
                {
                    Form_Main.Instance().ShowMessage("请先创建模板");
                    return;
                }
                HTuple hHomMat2D;
                HObject ho_Region1 = new HObject();
                HObject ho_RegionUnion = new HObject();
                HObject ho_RegionTrans = new HObject();
                HObject ho_TransContours = new HObject();
                HTuple row, col, phi, len1, len2;

                HXLDCont shapeModelContours = ShModMatch.m_ShapeModel.GetShapeModelContours(1);

                HOperatorSet.VectorAngleToRigid(0, 0, 0, ShModMatch.StandRow, ShModMatch.StandCol, 0, out hHomMat2D);
                HOperatorSet.AffineTransContourXld(shapeModelContours, out ho_TransContours, hHomMat2D);

                HOperatorSet.GenRegionContourXld(ho_TransContours, out ho_Region1, "filled");
                HOperatorSet.Union1(ho_Region1, out ho_RegionUnion);

                HOperatorSet.SmallestRectangle2(ho_RegionUnion, out row, out col, out phi, out len1, out len2);
                HOperatorSet.GenRectangle2(out ho_RegionTrans, row, col, phi, len1, len2);

                RowCheck1 = Math.Round(row.D, 2);
                ColumnCheck1 = Math.Round(col.D, 2);

                HW.SetLineStyle(new HTuple());
                HImage img = Cam.m_CamImg.CopyImage();
                HWC.addIconicVar(img);
                HWC.repaint();
                //显示 圆形卡尺
                //显示 测得的矩形 ，以及 各个点
                HW.SetColor("green");
                HW.SetDraw("margin");
                HW.DispObj(ho_RegionTrans);
                //显示中心的十字标记
                HW.DispCross(RowCheck1, ColumnCheck1, 50, 0);       //显示测试的圆形中心
                HW.SetColor("red");
                HW.SetTposition(20, 10);
                HW.WriteString("绘制中心：" + "  X:" + ColumnCheck1.ToString("0.000") + "   Y:" + RowCheck1.ToString("0.000"));

            }
            catch (Exception ex)
            {


            }
        }

        private void buttonX4_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("确定要重新设置模板中心么？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
                {
                    return;
                }
                //通过矩形卡尺  修改 模板形心
                HTuple ModelRowEx, ModelColEx;  //新的模板中心
                ModelRowEx = RowCheck1 - ShModMatch.OriginalRow;
                ModelColEx = ColumnCheck1 - ShModMatch.OriginalCol;
                ShModMatch.m_ShapeModel.SetShapeModelOrigin(ModelRowEx, ModelColEx);
                //重新设置基准位置
                ShModMatch.StandRow = RowCheck1;
                ShModMatch.StandCol = ColumnCheck1;
                dIn_StandRow.Value = ShModMatch.StandRow;
                dIn_StandCol.Value = ShModMatch.StandCol;
            }
            catch (Exception ex)
            {
            }
        }

        private void btn_画矩形_Click(object sender, EventArgs e)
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

                ROICir_DrawRectangle = new ROIRectangle2();
                ROICir_DrawRectangle.createRectangle2(Cam.ImgWidth / 2, Cam.ImgHeight / 2, 100, 100, 0);
                ROICont.setDrawColor("red", "green", "blue");
                ROICont.setROIShape(ROICir_DrawRectangle);
                ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                ROICont.setROIMode(ROIController.MODE_ROI_NONE);
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("画矩形catch！");
            }
        }

        private void btn_AlgoRect_Click(object sender, EventArgs e)
        {
            HTuple ht_measurelen1 = new HTuple(din_len1_矩形卡尺.Value);
            HTuple ht_measurelen2 = new HTuple(din_len2_矩形卡尺.Value);
            HTuple ht_thereshold = new HTuple(din_灰度阈值_矩形卡尺.Value);
            HTuple ht_measurenums = new HTuple(iin_measure_num_矩形卡尺.Value);

            if (ShModMatch.StandRow == 0 || ShModMatch.StandCol == 0)
            {
                Form_Main.Instance().ShowMessage("请先创建模板");
                return;
            }
            try
            {
                //通过卡尺 求模板形心
                HTuple hv_Parameter1;
                HObject ho_CountourRectangle;
                HObject ho_CountourMetro;
                HTuple hv_Rows;
                HTuple hv_Cols;

                HTuple ht = ROICir_DrawRectangle.getROIData();
                bool bRst = MainData.FindPosBaseRectangleMetro(Cam.m_CamImg, ht_measurelen1, ht_measurelen2, ht_thereshold, ht_measurenums, out ho_CountourRectangle, out ho_CountourMetro, ht[0], ht[1], ht[2], ht[3], ht[4], out hv_Rows, out hv_Cols, out hv_Parameter1);
                if (bRst == false)
                {
                    RowCheck1 = 0;
                    ColumnCheck1 = 0;
                    Form_Main.Instance().ShowMessage("矩形 测定失败");
                    return;
                }
                else
                {
                    RowCheck1 = hv_Parameter1[0].D;
                    ColumnCheck1 = hv_Parameter1[1].D;
                }

                HW.SetLineStyle(new HTuple());
                HImage img = Cam.m_CamImg.CopyImage();
                HWC.addIconicVar(img);
                HWC.repaint();
                //显示 圆形卡尺
                HW.SetColor("red");
                HW.DispObj(ho_CountourMetro);

                //显示 测得的矩形 ，以及 各个点
                HW.SetColor("green");
                HW.SetDraw("margin");
                HW.DispObj(ho_CountourRectangle);
                if (hv_Rows != null && hv_Rows.Length > 0)
                {
                    HW.SetColor("red");
                    for (int i = 0; i <= hv_Rows.Length - 1; i++)
                    {
                        HW.DispCross(hv_Rows[i].D, hv_Cols[i].D, 10.0, 45 * Math.PI / 180);       //显示测试的圆形中心
                    }
                }
                //显示中心的十字标记
                HW.DispCross(RowCheck1, ColumnCheck1, 50, 0);       //显示测试的圆形中心
                HW.SetColor("red");
                HW.SetTposition(20, 10);
                HW.WriteString("绘制中心：" + "  X:" + ht[1].D.ToString("0.000") + "   Y:" + ht[0].D.ToString("0.000"));
                HW.SetTposition(100, 10);
                HW.WriteString("测试中心：" + "  X:" + hv_Parameter1[1].D.ToString("0.000") + "   Y:" + hv_Parameter1[0].D.ToString("0.000"));


                Form_Main.Instance().ShowMessage("矩形测定成功");
            }
            catch
            {
                Form_Main.Instance().ShowMessage("矩形测定失败catch");
            }
        }

        private void btn_测矩形重新设置模板中心_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("确定要重新设置模板中心么？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
                {
                    return;
                }
                //通过矩形卡尺  修改 模板形心
                HTuple ModelRowEx, ModelColEx;  //新的模板中心
                ModelRowEx = RowCheck1 - ShModMatch.OriginalRow;
                ModelColEx = ColumnCheck1 - ShModMatch.OriginalCol;
                ShModMatch.m_ShapeModel.SetShapeModelOrigin(ModelRowEx, ModelColEx);
                //重新设置基准位置
                ShModMatch.StandRow = RowCheck1;
                ShModMatch.StandCol = ColumnCheck1;
                dIn_StandRow.Value = ShModMatch.StandRow;
                dIn_StandCol.Value = ShModMatch.StandCol;
            }
            catch (Exception ex)
            {
            }
        }

  
        private void sld_Mask_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                iin_Mask.Value = sld_Mask.Value;

                if (ho_BeforeImg.Key != null && ho_BeforeImg.IsInitialized() == true)
                {
                    int nImgScale = sld_ImgScale.Value;
                    int nImgAdd = sld_ImgLight.Value;

                    int nImgMask = sld_Mask.Value;
                    int nImgFactor = sld_Factor.Value;

                    ho_Img = ho_BeforeImg.ScaleImage(nImgScale / 10.0, nImgAdd);
                    ho_Img = ho_Img.Emphasize(nImgMask, nImgMask, nImgFactor / 10.0);

                    HWC.addIconicVar(ho_Img);
                    HWC.repaint();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("出现错误catch!");
            }
        }

        private void sld_Factor_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                iin_Factor.Value = sld_Factor.Value;

                if (ho_BeforeImg.Key != null && ho_BeforeImg.IsInitialized() == true)
                {
                    int nImgScale = sld_ImgScale.Value;
                    int nImgAdd = sld_ImgLight.Value;

                    int nImgMask = sld_Mask.Value;
                    int nImgFactor = sld_Factor.Value;

                    ho_Img = ho_BeforeImg.ScaleImage(nImgScale / 10.0, nImgAdd);
                    ho_Img = ho_Img.Emphasize(nImgMask, nImgMask, nImgFactor / 10.0);

                    HWC.addIconicVar(ho_Img);
                    HWC.repaint();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("出现错误catch!");
            }
        }

        private void cbx_UsePreProcess_CheckedChanged(object sender, EventArgs e)
        {
            if (cbx_UsePreProcess.Checked)
            {
                PrePocess.UsePreEnable = true;
            }
            else
            {
                PrePocess.UsePreEnable = false;
            }
        }

        private void sld_ImgScale_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                iin_ImgScale.Value = sld_ImgScale.Value;

                if (ho_BeforeImg.Key != null && ho_BeforeImg.IsInitialized() == true)
                {
                    int nImgScale = sld_ImgScale.Value;
                    int nImgAdd = sld_ImgLight.Value;

                    int nImgMask = sld_Mask.Value;
                    int nImgFactor = sld_Factor.Value;

                    ho_Img = ho_BeforeImg.ScaleImage(nImgScale / 10.0, nImgAdd);
                    ho_Img = ho_Img.Emphasize(nImgMask, nImgMask, nImgFactor / 10.0);

                    HWC.addIconicVar(ho_Img);
                    HWC.repaint();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("出现错误catch!");
            }
        }

        private void sld_ImgLight_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                iin_ImgLight.Value = sld_ImgLight.Value;

                if (ho_BeforeImg.Key != null && ho_BeforeImg.IsInitialized() == true)
                {
                    int nImgScale = sld_ImgScale.Value;
                    int nImgAdd = sld_ImgLight.Value;

                    int nImgMask = sld_Mask.Value;
                    int nImgFactor = sld_Factor.Value;

                    ho_Img = ho_BeforeImg.ScaleImage(nImgScale / 10.0, nImgAdd);
                    ho_Img = ho_Img.Emphasize(nImgMask, nImgMask, nImgFactor / 10.0);

                    HWC.addIconicVar(ho_Img);
                    HWC.repaint();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("出现错误catch!");
            }
        }

        private void iin_ImgScale_ValueChanged(object sender, EventArgs e)
        {
            sld_ImgScale.Value = iin_ImgScale.Value;
        }

        private void iin_ImgLight_ValueChanged(object sender, EventArgs e)
        {
            sld_ImgLight.Value = iin_ImgLight.Value;
        }

        private void iin_Mask_ValueChanged(object sender, EventArgs e)
        {
            sld_Mask.Value = iin_Mask.Value;
        }

        private void iin_Factor_ValueChanged(object sender, EventArgs e)
        {
            sld_Factor.Value = iin_Factor.Value;
        }
        //===== 2026-12-20 修改：P1-6 掩膜按钮改为常驻编辑模式开关（再点当前工具=完成退出，点另一个=切换涂抹/擦除）；新增撤销/清空/尺寸实时生效/状态同步（旧 P0 阻塞式处理器逐行注释保留在下面）=====
        private void btn_MaskAdd_Click(object sender, EventArgs e)
        {
            OnMaskToolButtonClick(false);
        }

        private void btn_MaskDec_Click(object sender, EventArgs e)
        {
            OnMaskToolButtonClick(true);
        }

        private void btn_MaskUndo_Click(object sender, EventArgs e)
        {
            hWindow_Final1.PaintUndo();
        }

        private void btn_MaskClear_Click(object sender, EventArgs e)
        {
            hWindow_Final1.PaintClear();
        }

        private void db_MaskSize_ValueChanged(object sender, EventArgs e)
        {
            //===== 2026-12-20 修改：P1-3 笔刷尺寸框改动实时生效（旧版只在点按钮时读一次）=====
            try
            {
                int d = (int)Math.Round(this.db_MaskSize.Value);
                if (d < 1) d = 1;
                hWindow_Final1.SetBrushDiameter(d);
            }
            catch (Exception)
            {
            }
        }

        private void OnPaintStateChanged()
        {
            //===== 2026-12-20 修改：P1-6 编辑状态统一同步按钮（旧版两个按钮 Checked 都是 true 常亮，看不出当前工具）=====
            try
            {
                bool editing = hWindow_Final1.InPaintEditMode;
                btn_MaskAdd.Checked = editing && !hWindow_Final1.PaintEraseMode;
                btn_MaskDec.Checked = editing && hWindow_Final1.PaintEraseMode;
                btn_MaskUndo.Enabled = editing && hWindow_Final1.PaintCanUndo;
                btn_MaskClear.Enabled = editing;
                //编辑中屏蔽同面板其它参数控件，避免边涂边改阈值/极性/ROI 导致状态错乱
                SetMaskPanelOtherControlsEnabled(!editing);
            }
            catch (Exception)
            {
            }
        }

        //===== 2026-12-20 修改：P1-6 记录被屏蔽控件原状态，只在进入/退出编辑时切换一次（抬笔也会触发状态同步，不能重复屏蔽/盲目全部恢复为可用）=====
        private bool _maskPanelShielded = false;
        private List<Control> _maskPanelDisabled = new List<Control>();

        private void SetMaskPanelOtherControlsEnabled(bool enabled)
        {
            try
            {
                if (!enabled)
                {
                    if (_maskPanelShielded)
                        return;
                    _maskPanelDisabled.Clear();
                    foreach (Control c in this.groupPanel1.Controls)
                    {
                        if (c == btn_MaskAdd || c == btn_MaskDec || c == btn_MaskUndo || c == btn_MaskClear
                            || c == db_MaskSize || c == lab8)
                            continue;
                        if (c.Enabled)
                        {
                            c.Enabled = false;
                            _maskPanelDisabled.Add(c);
                        }
                    }
                    _maskPanelShielded = true;
                }
                else
                {
                    if (!_maskPanelShielded)
                        return;
                    foreach (Control c in _maskPanelDisabled)
                        c.Enabled = true;
                    _maskPanelDisabled.Clear();
                    _maskPanelShielded = false;
                }
            }
            catch (Exception)
            {
            }
        }

        private void OnBrushDiameterChanged(int d)
        {
            //===== 2026-12-20 修改：P1-5 键盘 [ ] 调笔刷大小时同步尺寸框显示（SetBrushDiameter 同值直接返回，不会循环触发）=====
            try
            {
                if (d >= 1 && d <= 500 && (int)Math.Round(this.db_MaskSize.Value) != d)
                    this.db_MaskSize.Value = d;
            }
            catch (Exception)
            {
            }
        }

        private void OnMaskToolButtonClick(bool erase)
        {
            try
            {
                if (hWindow_Final1.InPaintEditMode)
                {
                    //再点当前工具=完成并退出；点另一个工具=切换画笔/橡皮（不退出）
                    if (erase == hWindow_Final1.PaintEraseMode)
                    {
                        hWindow_Final1.EndPaintEdit(true);
                        return;
                    }
                }
                else if (ho_BeforeImg == null)
                {
                    Form_Main.Instance().ShowMessage("图像未加载！");
                    return;
                }
                int MaskSize = (int)Math.Round(this.db_MaskSize.Value);
                if (MaskSize < 1) MaskSize = 1;
                hWindow_Final1.SetBrushDiameter(MaskSize);
                if (!hWindow_Final1.BeginPaintEdit(erase))
                {
                    Form_Main.Instance().ShowMessage("掩膜编辑启动失败：" + hWindow_Final1.LastPaintError);
                }
            }
            catch (Exception ex)
            {
                Form_Main.Instance().ShowMessage("掩膜操作失败：" + ex.Message);
            }
        }

        //===== 2026-12-20 修改：P1-6 以下为旧 P0 掩膜按钮处理器（阻塞式 DrawRegion/WipeRegion），P1 已停用，逐行注释保留备查 =====
//        //===== 2026-12-20 修改：P0-1 防重入（绘制中忽略点击并置灰掩膜按钮）；P0-5 改用 DoubleInput.Value 取尺寸；P0-6 异常改为提示不再 rethrow =====
//        private void btn_MaskAdd_Click(object sender, EventArgs e)
//        {
//            //===== 2026-12-20 修改：P0-1 绘制中忽略点击，进入前禁用两个掩膜按钮 =====
//            if (hWindow_Final1.DrawModel)
//                return;
//            btn_MaskAdd.Enabled = false;
//            btn_MaskDec.Enabled = false;
//            try
//            {
//                if (ho_BeforeImg == null)
//                {
//                    Form_Main.Instance().ShowMessage("图像未加载！");
//                    return;
//                }
//                HSystem.SetSystem((HTuple)"width", this.GlobalImgWidth);
//                HSystem.SetSystem((HTuple)"height", this.GlobalImgHeight);
//                //===== 2026-12-20 修改：P0-5 改用 DoubleInput.Value 并兜底，避免文本非法时 int.Parse 抛 FormatException（旧行保留在下面注释里）=====
//                //int MaskSize = int.Parse(this.db_MaskSize.Text.ToString());
//                int MaskSize = (int)Math.Round(this.db_MaskSize.Value);
//                if (MaskSize < 1) MaskSize = 1;
//                var flag = hWindow_Final1.SetBrushSize(MaskSize, MaskSize);
//                if (!flag)
//                {
//                    Form_Main.Instance().ShowMessage("笔刷设置失败！");
//                    return;
//                }
//                hWindow_Final1.DrawRegion();
//            }
//            //===== 2026-12-20 修改：P0-6 异常改为提示，不再 rethrow 弹未处理异常（原 catch 已注释）=====
//            //catch (Exception)
//            catch (Exception ex)
//            {
//                //throw;
//                Form_Main.Instance().ShowMessage("掩膜操作失败：" + ex.Message);
//            }
//            finally
//            {
//                //===== 2026-12-20 修改：P0-1 掩膜按钮恢复可用 =====
//                btn_MaskAdd.Enabled = true;
//                btn_MaskDec.Enabled = true;
//            }
//        }
//        //===== 2026-12-20 修改：P0-1 防重入（绘制中忽略点击并置灰掩膜按钮）；P0-5 改用 DoubleInput.Value 取尺寸；P0-6 异常改为提示不再 rethrow =====
//        private void btn_MaskDec_Click(object sender, EventArgs e)
//        {
//            //===== 2026-12-20 修改：P0-1 绘制中忽略点击，进入前禁用两个掩膜按钮 =====
//            if (hWindow_Final1.DrawModel)
//                return;
//            btn_MaskAdd.Enabled = false;
//            btn_MaskDec.Enabled = false;
//            try
//            {
//                if (ho_BeforeImg == null)
//                {
//                    Form_Main.Instance().ShowMessage("图像未加载！");
//                    return;
//                }
//                HSystem.SetSystem((HTuple)"width", this.GlobalImgWidth);
//                HSystem.SetSystem((HTuple)"height", this.GlobalImgHeight);
//                //===== 2026-12-20 修改：P0-5 改用 DoubleInput.Value 并兜底，避免文本非法时 int.Parse 抛 FormatException（旧行保留在下面注释里）=====
//                //int MaskSize = int.Parse(this.db_MaskSize.Text.ToString());
//                int MaskSize = (int)Math.Round(this.db_MaskSize.Value);
//                if (MaskSize < 1) MaskSize = 1;
//                var flag = hWindow_Final1.SetBrushSize(MaskSize, MaskSize);
//                if (!flag)
//                {
//                    Form_Main.Instance().ShowMessage("笔刷设置失败！");
//                    return;
//                }
//                hWindow_Final1.WipeRegion();
//            }
//            //===== 2026-12-20 修改：P0-6 异常改为提示，不再 rethrow 弹未处理异常（原 catch 已注释）=====
//            //catch (Exception)
//            catch (Exception ex)
//            {
//                //throw;
//                Form_Main.Instance().ShowMessage("掩膜操作失败：" + ex.Message);
//            }
//            finally
//            {
//                //===== 2026-12-20 修改：P0-1 掩膜按钮恢复可用 =====
//                btn_MaskAdd.Enabled = true;
//                btn_MaskDec.Enabled = true;
//            }
//        }
        public void GetCurTool(int index)
        {
            //===== 2026-12-20 修改：P1-8 切换检测工具前若仍在编辑掩膜，先结束编辑，避免掩膜/笔刷状态写回上一个工具 =====
            if (hWindow_Final1.InPaintEditMode)
                hWindow_Final1.EndPaintEdit(true);
            HW.ClearWindow();
            PlateSelect = index;                               //工作平台选择
            CurVisionToolCol = ToolList[index] as DealPosAlgo;
            if (CurVisionToolCol == null)
            {
                return;
            }
            Cam = m_CurDeal != null ? m_CurDeal.Cam : (CamArry != null && CamArry.Length > 0 ? CamArry[0] : null);
            PrePocess = CurVisionToolCol.PreAlgo;
            ShModMatch = CurVisionToolCol.ShapeModel;
            MetroCircle = CurVisionToolCol.MetroCircle;
            m_CamPara = CurVisionToolCol.CamPara;

            otherPara = CurVisionToolCol.OtherPara;
            MetroCircle_Mark = CurVisionToolCol.OtherPara.MetroCircle2;
            ShModMatch_2 = CurVisionToolCol.OtherPara.ShapeModel2;
            NccModMatch = CurVisionToolCol.OtherPara.NccMark;

            BarryCirCheck = null;
            BarryAreaCheck = null;

            MetroLine = CurVisionToolCol.OtherPara.MetroLine;
            //===== 2026-12-28 修改：切换检测项目后清掉上一次「总体测试」的结果标记（旧代码下一行原样保留）=====
            _hasTestResult = false;
            _ImageDataCheck = CurVisionToolCol.ImageDataCheck;
            CurCheckAlog = CurVisionToolCol.BlobCheck;

        }
        private void btn_Pick_FindModel_Click(object sender, EventArgs e)
        {
            try
            {
                if (ho_Img.Key == IntPtr.Zero)
                {
                    Form_Main.Instance().ShowMessage("图像为空!");
                    return;
                }
                double times = 0;
                double RowCheck = 0, ColumnCheck = 0, AngleCheck = 0, Score = 0;
                HTuple ht_RowCheck = 0, ht_ColumnCheck = 0, ht_AngleCheck = 0, ht_Score = 0;
                HXLDCont ModelFindCont = new HXLDCont();
                ModelFindCont.GenEmptyObj();

                HImage Img = ho_Img.CopyImage();        //CopyImg,激活halcon的内存
                GetModelMatchParaFromUI();              //然后获取ROI
                bool bRet = false;
                if (ShModMatch.m_nFindNum == 1)   //查找单个产品
                {
                    bRet = ShModMatch.FindShapeModel(Img, ref RowCheck, ref ColumnCheck, ref AngleCheck, ref Score, ref ModelFindCont, ref times);
                }
                else
                {
                    bRet = ShModMatch.FindShapeModel(Img, ref ht_RowCheck, ref ht_ColumnCheck, ref ht_AngleCheck, ref ht_Score, ref ModelFindCont, ref times);
                }
                if (bRet == false)
                {
                    HW.ClearWindow();
                    HW.SetLineStyle(new HTuple());
                    HW.DispObj(ho_Img);//显示图像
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
                else
                {
                    //直接更新界面
                    HW.ClearWindow();
                    HW.DispObj(Cam.m_CamImg);//显示图像
                    HW.SetColor("red");
                    HW.SetDraw("margin");
                    HW.DispObj(ShModMatch.m_SearchROI);
                    HW.SetColor("green");
                    HW.DispObj(ModelFindCont);
                    HW.SetColor("red");
                    for (int i = 0; i < ht_ColumnCheck.TupleLength(); i++)
                    {
                        //HW.SetTposition(10 + 140 * i, 10);
                        // HW.WriteString((i + 1).ToString() + "：   Col:" + ht_ColumnCheck[i].D.ToString("#0.000") + "    Row:" + ht_RowCheck[i].D.ToString("#0.000") + "   Score:" + ht_Score[i].D.ToString("#0.000"));

                        HW.DispCross(ht_RowCheck[i].D, ht_ColumnCheck[i].D, 50, 0);
                    }



                }

            }
            catch
            {
                Form_Main.Instance().ShowMessage("查找模板失败catch！");
            }
        }

        // 获取文件夹中所有图片文件的路径
        string[] imageFiles = null;

   
        private void btn_OpenAllImage_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog OpenImgDialog = new OpenFileDialog();
                OpenImgDialog.Multiselect = true;
                OpenImgDialog.Filter = "Image files (*.jpg, *.jpeg, *.png, *.bmp) | *.jpg; *.jpeg; *.png; *.bmp";

                if (OpenImgDialog.ShowDialog() == DialogResult.OK)
                {
                    imageFiles = OpenImgDialog.FileNames;
                }
            }
            catch (Exception ex)
            {

            }
        }


        public bool Pausecheck = false;
        private void Bt_AutoTest_Click(object sender, EventArgs e)
        {
            try
            {
                if (imageFiles.Length <=0)
                {
                    return;
                }
                Task.Run(() =>
                {
                    foreach (string imageFile in imageFiles)
                    {
                        // 创建一个 Halcon 图像对象
                        HObject ho_Image;
                        ho_Image = new HObject();
                        // 读取图像
                        HOperatorSet.ReadImage(out ho_Image, imageFile);
                        ho_Img = new HImage(ho_Image);
                        Cam.m_BeforeImg = ho_Img;
                        if (ho_Img.Key == IntPtr.Zero)
                        {
                            Form_Main.Instance().ShowMessage("图像为空!");
                            return;
                        }
                        if (CurVisionToolCol == null)
                        {
                            MessageBox.Show("请加载视觉参数！");
                            return;
                        }
                        CurVisionToolCol.AlgoProcess(Cam, 0);
                        CurVisionToolCol.AutoWindowDisplay(this.hWindow_Final1, Cam, 12,0);
                        System.Threading.Thread.Sleep(500);
                    }

                });




            }
            catch (Exception ex)
            {

                
            }
        }

        #region  角度检测工具选择
        private void rbtn_模板_Mark_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtn_模板_Mark.Checked)
            {
                otherPara.nAngleMarkType = 1;  //模板定位

                tabItem_模板.Visible = true;
                tabItem_直线检测.Visible = false;
                tabItem_形态学.Visible = false; ;
            }

        }

        private void rbtn_形态学_Mark_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtn_形态学_Mark.Checked)
            {
                otherPara.nAngleMarkType = 2;  //形态学定位
                tabItem_形态学.Visible = true;
                tabItem_模板.Visible = false;
                tabItem_直线检测.Visible = false;
            }

        }

        private void rbtn_NCC_Mark_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtn_NCC_Mark.Checked)
            {
                otherPara.nAngleMarkType = 3;  //NCC定位

                tabItem_模板.Visible = true;
                tabItem_直线检测.Visible = false;
                tabItem_形态学.Visible = false;
            }

        }

        private void rbtn_Line_Mark_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtn_Line_Mark.Checked)
            {
                otherPara.nAngleMarkType = 4;  //直线检测

                tabItem_直线检测.Visible = true;
                tabItem_模板.Visible = false;
                tabItem_形态学.Visible = false;
            }
        }
        #endregion

        #region  角度检测搜索区域设置

        private void rbtn_角度工具2搜索区域方式1_CheckedChanged(object sender, EventArgs e)
        {
            rbtn_角度工具2搜索区域方式_CheckChanged();
        }
        private void rbtn_角度工具2搜索区域方式2_CheckedChanged(object sender, EventArgs e)
        {
            rbtn_角度工具2搜索区域方式_CheckChanged();
        }
        private void rbtn_角度工具2搜索区域方式3_CheckedChanged(object sender, EventArgs e)
        {
            rbtn_角度工具2搜索区域方式_CheckChanged();
        }

        private void rbtn_角度工具2搜索区域方式_CheckChanged()
        {
            if (rbtn_角度工具2搜索区域方式1.Checked)
            {
                tabControl2.SelectedIndex = 0;
                ShModMatch_2.m_SearchROIType = 1;
            }
            else if (rbtn_角度工具2搜索区域方式2.Checked)
            {
                tabControl2.SelectedIndex = 1;
                ShModMatch_2.m_SearchROIType = 2;
            }
            else if (rbtn_角度工具2搜索区域方式3.Checked)
            {
                tabControl2.SelectedIndex = 2;
                ShModMatch_2.m_SearchROIType = 3;
            }
        }


        //1方形区域
        private void btn_SearchReg_2_Click(object sender, EventArgs e)
        {
            if (ho_Img.Key == IntPtr.Zero)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }

            if (ShModMatch_2.m_SearchROIType != 1)
            {
                Form_Main.Instance().ShowMessage("方式选择错误！");
                return;
            }

            try
            {
                HWC.resetAll();
                HWC.repaint();

                HImage img = ho_Img.CopyImage();
                HWC.addIconicVar(img);
                HTuple ht = ROIRec2_Search_2.getROIData();
                if (ht[0].D != 0.0 && ht[1].D != 0.0 && ht[3].D != 0.0 && ht[4].D != 0.0)
                {
                    double imgX = (ht[1].D + ht[3].D) / 2;
                    double imgY = (ht[0].D + ht[2].D) / 2;
                    ROICont.setDrawColor("red", "red", "blue");
                    ROICont.setROIShape(ROIRec2_Search_2);
                    ROICont.mouseDownAction(imgX, imgY);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                }
                else
                {
                    ROIRec2_Search_2.createRectangle2(Cam.ImgWidth / 2, Cam.ImgHeight / 2, 100, 100, 0);
                    ROICont.setDrawColor("red", "red", "blue");
                    ROICont.setROIShape(ROIRec2_Search_2);
                    ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                }
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("相机 搜索区域绘制错误catch！");
            }
        }

        //4方形区域
        private void btn_Rec1_Click(object sender, EventArgs e)
        {
            if (ho_Img.Key == IntPtr.Zero)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }

            if (ShModMatch_2.m_SearchROIType != 2)
            {
                Form_Main.Instance().ShowMessage("方式选择错误！");
                return;
            }

            try
            {
                HImage img = ho_Img.CopyImage();
                HWC.addIconicVar(img);
                HWC.resetAll();
                HWC.repaint();

                HTuple ht = ROIRec2_Search_2_1.getROIData();
                if (ht[0].D != 0.0 && ht[1].D != 0.0 && ht[3].D != 0.0 && ht[4].D != 0.0)
                {
                    double imgX = (ht[1].D + ht[3].D) / 2;
                    double imgY = (ht[0].D + ht[2].D) / 2;
                    ROICont.setDrawColor("red", "red", "blue");
                    ROICont.setROIShape(ROIRec2_Search_2_1);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                    ROICont.mouseDownAction(imgX, imgY);
                }
                else
                {
                    ROIRec2_Search_2_1.createRectangle2(Cam.ImgWidth / 2, Cam.ImgHeight / 2, 100, 100, 0);
                    ROICont.setDrawColor("red", "red", "blue");
                    ROICont.setROIShape(ROIRec2_Search_2_1);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                    ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                }
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("相机 搜索区域绘制错误catch！");
            }
        }
        private void btn_Rec2_Click(object sender, EventArgs e)
        {
            if (ho_Img.Key == IntPtr.Zero)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }

            if (ShModMatch_2.m_SearchROIType != 2)
            {
                Form_Main.Instance().ShowMessage("方式选择错误！");
                return;
            }

            try
            {
                HImage img = ho_Img.CopyImage();
                HWC.addIconicVar(img);
                //HWC.resetAll();
                HWC.repaint();

                HTuple ht = ROIRec2_Search_2_2.getROIData();
                if (ht[0].D != 0.0 && ht[1].D != 0.0 && ht[3].D != 0.0 && ht[4].D != 0.0)
                {
                    double imgX = (ht[1].D + ht[3].D) / 2;
                    double imgY = (ht[0].D + ht[2].D) / 2;
                    ROICont.setDrawColor("red", "red", "blue");
                    ROICont.setROIShape(ROIRec2_Search_2_2);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                    ROICont.mouseDownAction(imgX, imgY);
                }
                else
                {
                    ROIRec2_Search_2_2.createRectangle2(Cam.ImgWidth / 2, Cam.ImgHeight / 2, 100, 100, 0);
                    ROICont.setDrawColor("red", "red", "blue");
                    ROICont.setROIShape(ROIRec2_Search_2_2);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                    ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                }
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("相机 搜索区域绘制错误catch！");
            }
        }
        private void btn_Rec3_Click(object sender, EventArgs e)
        {
            if (ho_Img.Key == IntPtr.Zero)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }

            if (ShModMatch_2.m_SearchROIType != 2)
            {
                Form_Main.Instance().ShowMessage("方式选择错误！");
                return;
            }

            try
            {
                HImage img = ho_Img.CopyImage();
                HWC.addIconicVar(img);
                //HWC.resetAll();
                HWC.repaint();

                HTuple ht = ROIRec2_Search_2_3.getROIData();
                if (ht[0].D != 0.0 && ht[1].D != 0.0 && ht[3].D != 0.0 && ht[4].D != 0.0)
                {
                    double imgX = (ht[1].D + ht[3].D) / 2;
                    double imgY = (ht[0].D + ht[2].D) / 2;
                    ROICont.setDrawColor("red", "red", "blue");
                    ROICont.setROIShape(ROIRec2_Search_2_3);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                    ROICont.mouseDownAction(imgX, imgY);
                }
                else
                {
                    ROIRec2_Search_2_3.createRectangle2(Cam.ImgWidth / 2, Cam.ImgHeight / 2, 100, 100, 0);
                    ROICont.setDrawColor("red", "red", "blue");
                    ROICont.setROIShape(ROIRec2_Search_2_3);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                    ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                }
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("相机 搜索区域绘制错误catch！");
            }
        }
        private void btn_Rec4_Click(object sender, EventArgs e)
        {
            if (ho_Img.Key == IntPtr.Zero)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }

            if (ShModMatch_2.m_SearchROIType != 2)
            {
                Form_Main.Instance().ShowMessage("方式选择错误！");
                return;
            }

            try
            {
                HImage img = ho_Img.CopyImage();
                HWC.addIconicVar(img);
                //HWC.resetAll();
                HWC.repaint();

                HTuple ht = ROIRec2_Search_2_4.getROIData();
                if (ht[0].D != 0.0 && ht[1].D != 0.0 && ht[3].D != 0.0 && ht[4].D != 0.0)
                {
                    double imgX = (ht[1].D + ht[3].D) / 2;
                    double imgY = (ht[0].D + ht[2].D) / 2;
                    ROICont.setDrawColor("red", "red", "blue");
                    ROICont.setROIShape(ROIRec2_Search_2_4);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                    ROICont.mouseDownAction(imgX, imgY);
                }
                else
                {
                    ROIRec2_Search_2_4.createRectangle2(Cam.ImgWidth / 2, Cam.ImgHeight / 2, 100, 100, 0);
                    ROICont.setDrawColor("red", "red", "blue");
                    ROICont.setROIShape(ROIRec2_Search_2_4);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                    ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                }
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("相机 搜索区域绘制错误catch！");
            }
        }

        //环形区域
        private void btn_shm2_BigCircle_Click(object sender, EventArgs e)
        {
            if (ho_Img.Key == IntPtr.Zero)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }

            try
            {
                HImage img = ho_Img.CopyImage();
                HWC.addIconicVar(img);
                //HWC.resetAll();
                HWC.repaint();

                HTuple ht = ROICircle_Search_Big_2.getROIData();
                if (ht[0].D != 0.0 && ht[1].D != 0.0)
                {
                    double imgX = ht[1].D;
                    double imgY = ht[0].D;
                    ROICont.setDrawColor("red", "red", "blue");
                    ROICont.setROIShape(ROICircle_Search_Big_2);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                    ROICont.mouseDownAction(imgX, imgY);
                }
                else
                {
                    ROICircle_Search_Big_2.createCircle(Cam.ImgWidth / 2, Cam.ImgHeight / 2, 100);
                    ROICont.setDrawColor("red", "red", "blue");
                    ROICont.setROIShape(ROICircle_Search_Big_2);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                    ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                }
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("相机 搜索区域绘制错误catch！");
            }
        }
        private void btn_shm2_SmallCircle_Click(object sender, EventArgs e)
        {
            if (ho_Img.Key == IntPtr.Zero)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }

            try
            {
                HImage img = ho_Img.CopyImage();
                HWC.addIconicVar(img);
                //HWC.resetAll();
                HWC.repaint();

                HTuple ht = ROICircle_Search_Small_2.getROIData();
                if (ht[0].D != 0.0 && ht[1].D != 0.0)
                {
                    double imgX = ht[1].D;
                    double imgY = ht[0].D;
                    ROICont.setDrawColor("red", "red", "blue");
                    ROICont.setROIShape(ROICircle_Search_Small_2);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                    ROICont.mouseDownAction(imgX, imgY);
                }
                else
                {
                    ROICircle_Search_Small_2.createCircle(Cam.ImgWidth / 2, Cam.ImgHeight / 2, 100);
                    ROICont.setDrawColor("red", "red", "blue");
                    ROICont.setROIShape(ROICircle_Search_Small_2);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                    ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                }
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("相机 搜索区域绘制错误catch！");
            }
        }

        #endregion

        #region ==============角度工具1(形态学)===========================
        private void btn_画圆_寻找Mark_Click(object sender, EventArgs e)
        {
            if (ho_BeforeImg.Key == IntPtr.Zero)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                HTuple ht = ROICircle_Mark.getROIData();
                if (ht[0].D != 0.0 && ht[1].D != 0.0 && ht[2].D != 0.0)
                {
                    ROICont.setDrawColor("red", "green", "blue");
                    ROICont.setROIShape(ROICircle_Mark);
                    ROICont.mouseDownAction(ht[1].D, ht[0].D);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                }
                else
                {
                    ROICircle_Mark.createCircle(Cam.ImgWidth / 2, Cam.ImgHeight / 2, 100);
                    ROICont.setDrawColor("red", "green", "blue");
                    ROICont.setROIShape(ROICircle_Mark);
                    ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                }
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("绘制错误catch！");
            }
        }
        private void btn_测圆_Mark_Click(object sender, EventArgs e)
        {
            try
            {
                if (ho_Img.Key == IntPtr.Zero)
                {
                    Form_Main.Instance().ShowMessage("图像为空!");
                    return;
                }
                this.GetPara形态学_Mark();  //然后获取ROI
                //通过卡尺 求模板形心
                HHomMat2D hHomMat2D = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));
                bool bRst = MetroCircle_Mark.FindPosBaseCircleMetro(ho_Img, hHomMat2D);

                if (bRst)
                {
                    this.hWindow_Final1.HobjectToHimage(ho_Img);
                    //显示 圆形卡尺
                    hWindow_Final1.DispObj(MetroCircle_Mark.out_Metro, "red", false);
                    //显示 圆形轮廓
                    hWindow_Final1.DispObj(MetroCircle_Mark.out_Cricle, "green", false);
                    //显示中心的十字标记
                    hWindow_Final1.DispCross("red", MetroCircle_Mark.out_Row, MetroCircle_Mark.out_Col, 50, 0);
                    //显示字符
                    string str = "产品中心：" + "   ImgX:" + MetroCircle_Mark.out_Col.ToString("0.000") + "   ImgY:" + MetroCircle_Mark.out_Row.ToString("0.000");
                    hWindow_Final1.DispTxt(str, "red", 10, 10, 12);
                }
                else
                {
                    Form_Main.Instance().ShowMessage("产品中心 测试失败！");
                }
            }
            catch
            {
                Form_Main.Instance().ShowMessage("测试出错catch");
            }
        }

        private void btn_测试形态学_Mark_Click(object sender, EventArgs e)
        {
            try
            {
                if (ho_Img.Key == IntPtr.Zero)
                {
                    Form_Main.Instance().ShowMessage("图像为空!");
                    return;
                }
                this.GetPara形态学_Mark();  //然后获取ROI
                //通过卡尺 求模板形心
                HHomMat2D hHomMat2D = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));
                bool bRst = MetroCircle_Mark.FindPosBaseCircleMetro(ho_Img, hHomMat2D);
                bool bRst2 = false;

                if (bRst)
                {
                    bRst2 = MetroCircle_Mark.FindBarryMark(ho_Img, 10);

                    if (bRst2)
                    {
                        //显示 测得的圆形
                        this.hWindow_Final1.HobjectToHimage(ho_Img);
                        //显示 圆形轮廓
                        this.hWindow_Final1.DispObj(MetroCircle_Mark.m_SearchReg, "green", false);
                        this.hWindow_Final1.DispObj(MetroCircle_Mark.out_Mark, "red", true);
                        //显示十字标记
                        string str = "Mark点 中心：" + "   ImgX:" + MetroCircle_Mark.out_Col_Mark.ToString("0.000") + "   ImgY:" + MetroCircle_Mark.out_Row_Mark.ToString("0.000");
                        hWindow_Final1.DispTxt(str, "red", 50, 50, 20);
                        hWindow_Final1.DispCross("red", (int)MetroCircle_Mark.out_Row_Mark, (int)MetroCircle_Mark.out_Col_Mark, 50, 0);
                    }
                    else
                    {
                        Form_Main.Instance().ShowMessage("Mark点 测试失败！");
                    }
                }
                else
                {
                    Form_Main.Instance().ShowMessage("产品中心 测试失败！");
                }
            }
            catch (Exception ex)
            {
                string str = ex.ToString();
                Form_Main.Instance().ShowMessage("测试出错catch");
            }
        }

        public void GetPara形态学_Mark()
        {
            MetroCircle_Mark.ht_InCirclePara = ROICircle_Mark.getROIData();

            MetroCircle_Mark.m_Height = din_半高_寻找Mark.Value;
            MetroCircle_Mark.m_Width = din_半宽_寻找Mark.Value;
            MetroCircle_Mark.m_dThrdVal = din_阈值_寻找Mark.Value;
            MetroCircle_Mark.m_MeasureNum = din_点数_寻找Mark.Value;
            if (cbx_测试方向_寻找Mark.SelectedIndex == 0)
            {
                MetroCircle_Mark.m_MeasureTransition = "negative";
            }
            else if (cbx_测试方向_寻找Mark.SelectedIndex == 1)
            {
                MetroCircle_Mark.m_MeasureTransition = "positive";
            }
            else
            {
                MetroCircle_Mark.m_MeasureTransition = "all";
            }
            if (cbx_选择点_寻找Mark.SelectedIndex == 0)
            {
                MetroCircle_Mark.m_MeasureSelect = "first";
            }
            else if (cbx_选择点_寻找Mark.SelectedIndex == 1)
            {
                MetroCircle_Mark.m_MeasureSelect = "last";
            }
            MetroCircle_Mark.m_MinScore = din_分数_寻找Mark.Value;

            MetroCircle_Mark.m_useMetrology = true;

            MetroCircle_Mark.m_d内缩范围 = din_内缩范围_寻找Mark.Value;
            MetroCircle_Mark.m_d最小灰度 = din_灰度最小值_寻找Mark.Value;
            MetroCircle_Mark.m_d最大灰度 = din_灰度最大值_寻找Mark.Value;

            MetroCircle_Mark.m_Mark点膨胀 = din_mark点膨胀_寻找Mark.Value;

        }
        public void ShowPara形态学_Mark()
        {
            din_半高_寻找Mark.Value = MetroCircle_Mark.m_Height;
            din_半宽_寻找Mark.Value = MetroCircle_Mark.m_Width;
            din_阈值_寻找Mark.Value = MetroCircle_Mark.m_dThrdVal;
            din_点数_寻找Mark.Value = MetroCircle_Mark.m_MeasureNum;
            if (MetroCircle_Mark.m_MeasureTransition == "negative")
            {
                cbx_测试方向_寻找Mark.SelectedIndex = 0;
            }
            else if (MetroCircle_Mark.m_MeasureTransition == "positive")
            {
                cbx_测试方向_寻找Mark.SelectedIndex = 1;
            }
            else if (MetroCircle_Mark.m_MeasureTransition == "all")
            {
                cbx_测试方向_寻找Mark.SelectedIndex = 2;
            }

            if (MetroCircle_Mark.m_MeasureSelect == "first")
            {
                cbx_选择点_寻找Mark.SelectedIndex = 0;
            }
            else if (MetroCircle_Mark.m_MeasureSelect == "last")
            {
                cbx_选择点_寻找Mark.SelectedIndex = 1;
            }
            din_分数_寻找Mark.Value = MetroCircle_Mark.m_MinScore;

            double row, col, radius;
            row = MetroCircle_Mark.ht_InCirclePara[0].D;
            col = MetroCircle_Mark.ht_InCirclePara[1].D;
            radius = MetroCircle_Mark.ht_InCirclePara[2].D;
            ROICircle_Mark.createCircle(col, row, radius);

            din_内缩范围_寻找Mark.Value = MetroCircle_Mark.m_d内缩范围;
            din_灰度最小值_寻找Mark.Value = MetroCircle_Mark.m_d最小灰度;
            din_灰度最大值_寻找Mark.Value = MetroCircle_Mark.m_d最大灰度;

            din_mark点膨胀_寻找Mark.Value = MetroCircle_Mark.m_Mark点膨胀;

        }

        #endregion


        #region ============== 角度工具2(形状模板) ========================
        double RowCheck2 = 0.0, ColumnCheck2 = 0.0;
        private void btn_ModelROIRectangle_2_Click(object sender, EventArgs e)
        {
            if (ho_Img == null)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                HWC.addIconicVar(ho_Img);

                ROIRec2_CreateModel_2 = new ROIRectangle2();
                ROIRec2_CreateModel_2.createRectangle2(Cam.ImgWidth / 2, Cam.ImgWidth / 2, 100, 100, 0);
                ROICont.setDrawColor("red", "green", "blue");
                ROICont.setROIShape(ROIRec2_CreateModel_2);
                ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                ROICont.setROIMode(ROIController.MODE_ROI_POS);
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("创建模板区域错误catch！");
            }
        }
        private void btn_CreateModel_2_Click(object sender, EventArgs e)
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

                //获取参数，创建模板
                this.GetModelMatchParaFromUI_2();
                HTuple CurRow, CurCol;   //创建出来的轮廓 ，仿射变换以后的位置
                HXLDCont CurModelCont;
                bool bRet = ShModMatch_2.CreateShapeModel(ho_Img, ModelReg, out CurModelCont, out CurRow, out CurCol);
                if (bRet == false)
                {
                    Form_Main.Instance().ShowMessage("创建模板失败！");
                    return;
                }

                //创建的时候设置 StandRow 和 StandCol 的值,记录
                ShModMatch_2.OriginalRow = CurRow[0].D;
                ShModMatch_2.OriginalCol = CurCol[0].D;
                ShModMatch_2.StandRow = CurRow[0].D;
                ShModMatch_2.StandCol = CurCol[0].D;


                HW.SetLineStyle(new HTuple());
                HWC.addIconicVar(ho_Img);
                HWC.repaint();
                //显示模板ROI区域
                HW.SetColor("red");
                HW.DispObj(ModelReg);
                //显示 模板中心
                HW.SetColor("green");
                HW.DispCross(CurRow[0].D, CurCol[0].D, 50, 0);     //原始中心
                //显示 模板轮廓
                HW.SetDraw("margin");
                HW.DispObj(CurModelCont);
                HW.SetColor("red");
                HW.SetTposition(10, 10);
                HW.WriteString("模板中心：" + "   X:" + CurCol[0].D.ToString("0.000") + "   Y:" + CurRow[0].D.ToString("0.000"));
            }
            catch
            {
                Form_Main.Instance().ShowMessage("创建模板失败catch！");
            }
        }
        private void btn_FindModel_2_Click(object sender, EventArgs e)
        {
            try
            {
                if (ho_Img.Key == IntPtr.Zero)
                {
                    Form_Main.Instance().ShowMessage("图像为空!");
                    return;
                }
                double times = 0;
                double RowCheck = 0, ColumnCheck = 0, AngleCheck = 0, Score = 0;
                HXLDCont ModelFindCont = new HXLDCont();
                ModelFindCont.GenEmptyObj();   //初始化
                bool bRet = false;
                HImage Img = ho_Img.CopyImage();  //CopyImg,激活halcon的内存
                GetModelMatchParaFromUI_2();

                if (otherPara.nAngleMarkType == 3)  //NCC模版
                {
                    HImage RoiImage = Img.ReduceDomain(ShModMatch_2.m_SearchROI);
                    bRet = NccModMatch.FindNccModel(RoiImage, ref RowCheck, ref ColumnCheck, ref AngleCheck, ref Score, ref ModelFindCont, ref times);

                }
                else
                {
                    if (ShModMatch_2.m_SearchROIType == 1)
                    {
                        bRet = ShModMatch_2.FindShapeModel(Img, ShModMatch_2.m_SearchROI, ref RowCheck, ref ColumnCheck, ref AngleCheck, ref Score, ref ModelFindCont, ref times);
                    }
                    else if (ShModMatch_2.m_SearchROIType == 2)
                    {
                        bRet = ShModMatch_2.FindShapeModel(Img, ShModMatch_2.m_SearchROI, ref RowCheck, ref ColumnCheck, ref AngleCheck, ref Score, ref ModelFindCont, ref times);
                    }
                    else if (ShModMatch_2.m_SearchROIType == 3)
                    {
                        bRet = ShModMatch_2.FindShapeModel(Img, ShModMatch_2.m_SearchROI, ref RowCheck, ref ColumnCheck, ref AngleCheck, ref Score, ref ModelFindCont, ref times);
                    }
                }


                if (bRet == false)
                {
                    HW.ClearWindow();
                    HW.DispObj(Img);//显示图像
                    HW.SetColor("red");
                    HW.SetDraw("margin");
                    HW.DispObj(ShModMatch_2.m_SearchROI);
                    Form_Main.Instance().ShowMessage("模板定位NG！");
                    return;
                }

                //double dMacY = dRow * Cam.m_CamPara.dScale * Cam.m_nRowDir;
                //double dMacX = dCol * Cam.m_CamPara.dScale * Cam.m_nColDir;
                //double dDeg = AngleCheck * 180 / Math.PI;

                //直接更新界面
                HW.ClearWindow();
                HW.DispObj(Img);//显示图像
                HW.SetColor("red");
                HW.SetDraw("margin");
                HW.DispObj(ShModMatch_2.m_SearchROI);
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
            catch
            {
                Form_Main.Instance().ShowMessage("查找模板失败catch！");
            }
        }
   
        private void btn_画圆2_Click(object sender, EventArgs e)
        {
            if (ho_Img == null)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                HImage img = ho_Img.CopyImage();
                HWC.addIconicVar(img);

                ROICir_DrawCircle = new ROICircle();
                ROICir_DrawCircle.createCircle(Cam.ImgWidth / 2, Cam.ImgWidth / 2, 100);
                ROICont.setDrawColor("green", "red", "blue");
                ROICont.setROIShape(ROICir_DrawCircle);
                ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("取料下视相机创建模板区域错误catch！");
            }
        }
        private void btn_AlgoCircle2_Click(object sender, EventArgs e)
        {
            l_MetroCircle.m_Height = din_len1_圆形卡尺2.Value;
            l_MetroCircle.m_Width = din_len2_圆形卡尺2.Value;
            l_MetroCircle.m_dThrdVal = din_灰度阈值_圆形卡尺2.Value;
            l_MetroCircle.m_MeasureNum = din_点数_圆形卡尺2.Value;
            l_MetroCircle.m_MeasureTransition = "all";
            l_MetroCircle.m_MinScore = 0.2;

            if (ShModMatch_2.StandRow == 0 || ShModMatch_2.StandCol == 0)
            {
                Form_Main.Instance().ShowMessage("请先创建模板");
                return;
            }
            try
            {
                //通过卡尺 求模板形心
                HHomMat2D hHomMat2D = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));
                double dRadius = 0;  //半径
                double dMacRadius = 0;  //半径

                l_MetroCircle.ht_InCirclePara = ROICir_DrawCircle.getROIData();
                bool bRst = l_MetroCircle.FindPosBaseCircleMetro(ho_Img, hHomMat2D);
                if (bRst == false)
                {
                    Form_Main.Instance().ShowMessage("圆测定失败");
                    return;
                }
                else
                {
                    dMacRadius = dRadius;
                }

                HW.SetLineStyle(new HTuple());
                HWC.addIconicVar(ho_Img);
                HWC.repaint();
                //显示 圆形卡尺
                HW.SetColor("red");
                HW.DispObj(l_MetroCircle.out_Metro);
                //显示 测得的圆形
                HW.SetColor("green");
                HW.SetDraw("margin");
                //显示 模板轮廓
                HW.DispObj(l_MetroCircle.out_Cricle);
                //显示中心的十字标记
                HW.DispCross(l_MetroCircle.out_Row, l_MetroCircle.out_Col, 50, 0);       //显示测试的圆形中心
                HW.SetColor("red");
                HW.SetTposition(20, 10);
                HW.WriteString("绘制中心：" + "   X:" + l_MetroCircle.ht_InCirclePara[1].D.ToString("0.000") + "   Y:" + l_MetroCircle.ht_InCirclePara[0].D.ToString("0.000"));
                HW.SetTposition(100, 10);
                HW.WriteString("测试中心：" + "   X:" + l_MetroCircle.out_Col.ToString("0.000") + "   Y:" + l_MetroCircle.out_Row.ToString("0.000"));
                HW.SetTposition(200, 10);
                HW.WriteString("圆形直径： " + (2 * dMacRadius).ToString("0.000") + " mm");

                Form_Main.Instance().ShowMessage("圆形测定成功");
            }
            catch
            {
                Form_Main.Instance().ShowMessage("圆形测定出错catch");
            }
        }

        private void btn_测圆形重新设置模板中心2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要重新设置模板中心么？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            try
            {
                //通过模板轮廓(圆形轮廓) 修改 模板形心
                HTuple ModelRowEx, ModelColEx;  //新的模板中心
                ModelRowEx = RowCheck2 - ShModMatch_2.OriginalRow;
                ModelColEx = ColumnCheck2 - ShModMatch_2.OriginalCol;
                ShModMatch_2.m_ShapeModel.SetShapeModelOrigin(ModelRowEx, ModelColEx);
                //重新修改 基准位置
                ShModMatch.StandRow = RowCheck2;
                ShModMatch.StandCol = ColumnCheck2;

                Form_Main.Instance().ShowMessage("重新设置模板中心 成功");
            }
            catch
            {
                Form_Main.Instance().ShowMessage("重新设置模板中心 失败catch");
            }
        }

        private void btn_画矩形2_Click(object sender, EventArgs e)
        {
            if (ho_Img == null)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                HImage img = ho_Img.CopyImage();
                HWC.addIconicVar(img);

                ROIRec2_DrawRectangle = new ROIRectangle2();
                ROIRec2_DrawRectangle.createRectangle2(Cam.ImgWidth / 2, Cam.ImgWidth / 2, 100, 100, 0);
                ROICont.setDrawColor("red", "green", "blue");
                ROICont.setROIShape(ROIRec2_DrawRectangle);
                ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("取料下视相机创建模板区域错误catch！");
            }
        }
        private void btn_AlgoRec2_Click(object sender, EventArgs e)
        {
            HTuple ht_measurelen1 = new HTuple(din_len1_矩形卡尺2.Value);
            HTuple ht_measurelen2 = new HTuple(din_len2_矩形卡尺2.Value);
            HTuple ht_thereshold = new HTuple(din_灰度阈值_矩形卡尺2.Value);
            HTuple ht_transition = new HTuple("all");
            HTuple ht_measurenums = new HTuple(50);

            if (ShModMatch_2.StandRow == 0 || ShModMatch_2.StandCol == 0)
            {
                Form_Main.Instance().ShowMessage("请先创建模板");
                return;
            }
            try
            {
                //通过卡尺 求模板形心
                HTuple hv_Parameter1;
                HObject ho_CountourRectangle;
                HObject ho_CountourMetro;
                HTuple hv_Rows;
                HTuple hv_Cols;

                HTuple ht = ROIRec2_DrawRectangle.getROIData();
                bool bRst = MainData.FindPosBaseRectangleMetro(ho_Img, ht_measurelen1, ht_measurelen2, ht_thereshold, ht_measurenums, out ho_CountourRectangle, out ho_CountourMetro, ht[0], ht[1], ht[2], ht[3], ht[4], out hv_Rows, out hv_Cols, out hv_Parameter1);
                if (bRst == false)
                {
                    RowCheck2 = 0;
                    ColumnCheck2 = 0;
                    Form_Main.Instance().ShowMessage("矩形 测定失败");
                    return;
                }
                else
                {
                    RowCheck2 = hv_Parameter1[0].D;
                    ColumnCheck2 = hv_Parameter1[1].D;
                }

                HW.SetLineStyle(new HTuple());
                HImage img = ho_Img.CopyImage();
                HWC.addIconicVar(img);
                HWC.repaint();
                //显示 圆形卡尺
                HW.SetColor("red");
                HW.DispObj(ho_CountourMetro);
                //显示 测得的圆形
                HW.SetColor("green");
                HW.SetDraw("margin");
                //显示 模板轮廓
                HW.DispObj(ho_CountourRectangle);
                //显示中心的十字标记
                HW.DispCross(RowCheck2, ColumnCheck2, 50, 0);       //显示测试的圆形中心
                HW.SetColor("red");
                HW.SetTposition(20, 10);
                HW.WriteString("绘制中心：" + "   Row:" + ht[0].D.ToString("0.000") + "   " + "Col:" + ht[1].D.ToString("0.000"));
                HW.SetTposition(100, 10);
                HW.WriteString("测试中心：" + "   Row:" + hv_Parameter1[0].D.ToString("0.000") + "   " + "Col:" + hv_Parameter1[1].D.ToString("0.000"));

                Form_Main.Instance().ShowMessage("重新设置模板中心 成功");
            }
            catch
            {
                Form_Main.Instance().ShowMessage("重新设置模板中心 失败catch");
            }
        }
        private void btn_测矩形重新设置模板中心2_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要重新设置模板中心么？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            try
            {
                //通过卡尺测量矩形  修改 模板形心
                HTuple ModelRowEx, ModelColEx;  //新的模板中心
                ModelRowEx = RowCheck2 - ShModMatch_2.OriginalRow;
                ModelColEx = ColumnCheck2 - ShModMatch_2.OriginalCol;
                ShModMatch_2.m_ShapeModel.SetShapeModelOrigin(ModelRowEx, ModelColEx);
                //重新设置基准位置
                ShModMatch.StandRow = RowCheck2;
                ShModMatch.StandCol = ColumnCheck2;
                Form_Main.Instance().ShowMessage("重新设置模板中心成功");
            }
            catch
            {
                Form_Main.Instance().ShowMessage("重新设置模板中心失败catch");
            }
        }

        public void GetModelMatchParaFromUI_2()
        {
            if (rbtn_角度工具2搜索区域方式1.Checked == true)
            {
                ShModMatch_2.m_SearchROIType = 1;
            }
            else if (rbtn_角度工具2搜索区域方式2.Checked == true)
            {
                ShModMatch_2.m_SearchROIType = 2;
            }
            else if (rbtn_角度工具2搜索区域方式3.Checked == true)
            {
                ShModMatch_2.m_SearchROIType = 3;
            }

            ShModMatch_2.m_dAngleStart = din_AngleStart_2.Value;
            ShModMatch_2.m_dAngleExtent = din_AngleExtent_2.Value;
            ShModMatch_2.m_nContrast = iIn_Contrast_2.Value;
            ShModMatch_2.m_nMinContrast = iIn_MinContrast_2.Value;
            ShModMatch_2.m_nMinSize = iIn_MinSize_2.Value;

            ShModMatch_2.m_nFindNum = iIn_FindNum_2.Value;
            ShModMatch_2.m_dMiniScore = dIn_MiniScore_2.Value;

            // 方式1
            ShModMatch_2.m_SearchRec2 = ROIRec2_Search_2.getROIData();
            //方式2
            ShModMatch_2.m_SearchRec2_1 = ROIRec2_Search_2_1.getROIData();  //保存矩形的角度时，用的是负号
            ShModMatch_2.m_SearchRec2_2 = ROIRec2_Search_2_2.getROIData();
            ShModMatch_2.m_SearchRec2_3 = ROIRec2_Search_2_3.getROIData();
            ShModMatch_2.m_SearchRec2_4 = ROIRec2_Search_2_4.getROIData();
            //方式3
            ShModMatch_2.m_SearchBigCircle = ROICircle_Search_Big_2.getROIData();
            ShModMatch_2.m_SearchSmallCircle = ROICircle_Search_Small_2.getROIData();

            if (ShModMatch_2.m_SearchROIType == 1)
            {
                ShModMatch_2.m_SearchROI = ROIRec2_Search_2.getROIRegion();
            }
            else if (ShModMatch_2.m_SearchROIType == 2)
            {
                HRegion ROI_Rec1 = ROIRec2_Search_2_1.getROIRegion();
                HRegion ROI_Rec2 = ROIRec2_Search_2_2.getROIRegion();
                HRegion ROI_Rec3 = ROIRec2_Search_2_3.getROIRegion();
                HRegion ROI_Rec4 = ROIRec2_Search_2_4.getROIRegion();

                HRegion hv_Reg_union = ROI_Rec1.Union2(ROI_Rec2);
                HRegion hv_Reg_union2 = hv_Reg_union.Union2(ROI_Rec3);
                ShModMatch_2.m_SearchROI = hv_Reg_union2.Union2(ROI_Rec4);
            }
            else if (ShModMatch_2.m_SearchROIType == 3)
            {
                HRegion ROI_Rec1 = ROICircle_Search_Big_2.getROIRegion();
                HRegion ROI_Rec2 = ROICircle_Search_Small_2.getROIRegion();

                ShModMatch_2.m_SearchROI = ROI_Rec1.Difference(ROI_Rec2);
            }



        }
        public void ShowModelMatchParaToUI_2()
        {
            try
            {
                if (ShModMatch_2.m_SearchROIType == 1)
                {
                    rbtn_角度工具2搜索区域方式1.Checked = true;
                }
                else if (ShModMatch_2.m_SearchROIType == 2)
                {
                    rbtn_角度工具2搜索区域方式2.Checked = true;
                }
                else if (ShModMatch_2.m_SearchROIType == 3)
                {
                    rbtn_角度工具2搜索区域方式3.Checked = true;
                }


                din_AngleStart_2.Value = ShModMatch_2.m_dAngleStart;
                din_AngleExtent_2.Value = ShModMatch_2.m_dAngleExtent;
                iIn_Contrast_2.Value = ShModMatch_2.m_nContrast;
                iIn_MinContrast_2.Value = ShModMatch_2.m_nMinContrast;
                iIn_MinSize_2.Value = ShModMatch_2.m_nMinSize;

                iIn_FindNum_2.Value = ShModMatch_2.m_nFindNum;
                dIn_MiniScore_2.Value = ShModMatch_2.m_dMiniScore;


                //方式1：
                double row, col, phi, len1, len2;
                row = ShModMatch_2.m_SearchRec2[0].D;
                col = ShModMatch_2.m_SearchRec2[1].D;
                phi = -ShModMatch_2.m_SearchRec2[2].D;
                len1 = ShModMatch_2.m_SearchRec2[3].D;
                len2 = ShModMatch_2.m_SearchRec2[4].D;
                ROIRec2_Search_2.createRectangle2(col, row, len1, len2, phi);
                //方式2：
                double row_1, col_1, phi_1, len1_1, len2_1;
                row_1 = ShModMatch_2.m_SearchRec2_1[0].D;
                col_1 = ShModMatch_2.m_SearchRec2_1[1].D;
                phi_1 = -ShModMatch_2.m_SearchRec2_1[2].D;
                len1_1 = ShModMatch_2.m_SearchRec2_1[3].D;
                len2_1 = ShModMatch_2.m_SearchRec2_1[4].D;
                ROIRec2_Search_2_1.createRectangle2(col_1, row_1, len1_1, len2_1, phi_1);
                double row_2, col_2, phi_2, len1_2, len2_2;
                row_2 = ShModMatch_2.m_SearchRec2_2[0].D;
                col_2 = ShModMatch_2.m_SearchRec2_2[1].D;
                phi_2 = -ShModMatch_2.m_SearchRec2_2[2].D;
                len1_2 = ShModMatch_2.m_SearchRec2_2[3].D;
                len2_2 = ShModMatch_2.m_SearchRec2_2[4].D;
                ROIRec2_Search_2_2.createRectangle2(col_2, row_2, len1_2, len2_2, phi_2);
                double row_3, col_3, phi_3, len1_3, len2_3;
                row_3 = ShModMatch_2.m_SearchRec2_3[0].D;
                col_3 = ShModMatch_2.m_SearchRec2_3[1].D;
                phi_3 = -ShModMatch_2.m_SearchRec2_3[2].D;
                len1_3 = ShModMatch_2.m_SearchRec2_3[3].D;
                len2_3 = ShModMatch_2.m_SearchRec2_3[4].D;
                ROIRec2_Search_2_3.createRectangle2(col_3, row_3, len1_3, len2_3, phi_3);
                double row_4, col_4, phi_4, len1_4, len2_4;
                row_4 = ShModMatch_2.m_SearchRec2_4[0].D;
                col_4 = ShModMatch_2.m_SearchRec2_4[1].D;
                phi_4 = -ShModMatch_2.m_SearchRec2_4[2].D;
                len1_4 = ShModMatch_2.m_SearchRec2_4[3].D;
                len2_4 = ShModMatch_2.m_SearchRec2_4[4].D;
                ROIRec2_Search_2_4.createRectangle2(col_4, row_4, len1_4, len2_4, phi_4);
                //方式3：
                double row1, col1, radius1;
                row1 = ShModMatch_2.m_SearchBigCircle[0].D;
                col1 = ShModMatch_2.m_SearchBigCircle[1].D;
                radius1 = ShModMatch_2.m_SearchBigCircle[2].D;
                ROICircle_Search_Big_2.createCircle(col1, row1, radius1);
                double row2, col2, radius2;
                row2 = ShModMatch_2.m_SearchSmallCircle[0].D;
                col2 = ShModMatch_2.m_SearchSmallCircle[1].D;
                radius2 = ShModMatch_2.m_SearchSmallCircle[2].D;
                ROICircle_Search_Small_2.createCircle(col2, row2, radius2);

                if (ShModMatch_2.m_SearchROIType == 1)
                {
                    ShModMatch_2.m_SearchROI = ROIRec2_Search_2.getROIRegion();
                }
                else if (ShModMatch_2.m_SearchROIType == 2)
                {
                    HRegion ROI_Rec1 = ROIRec2_Search_2_1.getROIRegion();
                    HRegion ROI_Rec2 = ROIRec2_Search_2_2.getROIRegion();
                    HRegion ROI_Rec3 = ROIRec2_Search_2_3.getROIRegion();
                    HRegion ROI_Rec4 = ROIRec2_Search_2_4.getROIRegion();

                    HRegion hv_Reg_union = ROI_Rec1.Union2(ROI_Rec2);
                    HRegion hv_Reg_union2 = hv_Reg_union.Union2(ROI_Rec3);
                    ShModMatch_2.m_SearchROI = hv_Reg_union2.Union2(ROI_Rec4);
                }
                else
                {
                    HRegion ROI_BigCircle = new HRegion();
                    HRegion ROI_SmallCircle = new HRegion();
                    ROI_BigCircle.GenCircle(row1, col1, radius1);
                    ROI_SmallCircle.GenCircle(row2, col2, radius2);
                    ShModMatch_2.m_SearchROI = ROI_BigCircle.Difference(ROI_SmallCircle);
                }
            }
            catch
            {
                Form_Main.Instance().ShowMessageFront(Cam.m_camRemarks + "角度工具2 参数显示失败catch");
            }
        }
        #endregion


        #region ============== 角度工具3(NCC模板) ========================
        private void btn_CreateNccModel_Click(object sender, EventArgs e)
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
                GetNccModelMatchParaFromUI();
                HTuple CurRow, CurCol;   //创建出来的轮廓 ，仿射变换以后的位置
                HXLDCont CurModelCont;
                bool bRet = NccModMatch.CreateNccModel(Cam.m_CamImg, ModelReg, out CurModelCont, out CurRow, out CurCol);
                if (bRet == false)
                {
                    Form_Main.Instance().ShowMessage("创建模板失败！");
                    return;
                }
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
                HW.SetColor("red");
                HW.SetTposition(10, 10);
                HW.WriteString("ROI中心：" + "  X:" + CurCol[0].D.ToString("0.000") + "   Y:" + CurRow[0].D.ToString("0.000") + "   ");
            }
            catch
            {
                Form_Main.Instance().ShowMessage("创建NCC模板失败catch！");
            }
        }
        private void btn_NccROIRectangle_Add_Click(object sender, EventArgs e)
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
        public void GetNccModelMatchParaFromUI()
        {
            NccModMatch.m_dAngleStart = din_NccAngleStart.Value;
            NccModMatch.m_dAngleExtent = din_NccAngleExtent.Value;

            NccModMatch.m_nFindNum = iIn_NccFindNum.Value;
            NccModMatch.m_dMiniScore = dIn_NccMiniScore.Value;
        }



        public void ShowNccModelMatchParaToUI()
        {
            try
            {
                din_NccAngleStart.Value = NccModMatch.m_dAngleStart;
                din_NccAngleExtent.Value = NccModMatch.m_dAngleExtent;

                iIn_NccFindNum.Value = NccModMatch.m_nFindNum;
                dIn_NccMiniScore.Value = NccModMatch.m_dMiniScore;

            }
            catch (Exception ex)
            {


            }


        }

        #endregion



        #region 图像数据检测
        public void GetImageDataCheckPara()
        {
            //===== 2026-12-21 修改：「数据检测」页补齐 ImageDataCheck 全部字段（启用/OK存图/NG存图/基准XYR/上限XYR）；
            if (_ImageDataCheck == null) return;
            _ImageDataCheck.UseImageDataCheck = CB_UseImageDataCheck.Checked;
            _ImageDataCheck.UseSaveOKImage = CB_UseSaveOKImage.Checked;
            _ImageDataCheck.UseSaveNgImage = CB_UseSaveNgImage.Checked;
            //===== 2026-12-27 修改：读取效果图保存勾选与图片格式选择（bmp/jpeg）=====
            _ImageDataCheck.UseSaveEffectImage = CB_UseSaveEffectImage.Checked;
            string strFmt = (cbx_ImageFormat.Text ?? "").Trim().ToLower();
            _ImageDataCheck.ImageFormat = (strFmt == "jpeg" || strFmt == "jpg") ? "jpeg" : "bmp";
            _ImageDataCheck.BaseImageX = din_BaseImageX.Value;
            _ImageDataCheck.BaseImageY = din_BaseImageY.Value;
            _ImageDataCheck.BaseImageR = din_BaseImageR.Value;
            _ImageDataCheck.LimitDX = din_LimitDX.Value;
            _ImageDataCheck.LimitDY = din_LimitDY.Value;
            _ImageDataCheck.LimitDR = din_LimitDR.Value;
        }

        public void ShowImageDataCheckPara()
        {
            try
            {
                if (_ImageDataCheck == null) return;
                CB_UseImageDataCheck.Checked = _ImageDataCheck.UseImageDataCheck;
                CB_UseSaveOKImage.Checked = _ImageDataCheck.UseSaveOKImage;
                CB_UseSaveNgImage.Checked = _ImageDataCheck.UseSaveNgImage;
                //===== 2026-12-27 修改：显示效果图保存勾选与图片格式（兼容旧 ini 空值/非法值按 bmp）=====
                CB_UseSaveEffectImage.Checked = _ImageDataCheck.UseSaveEffectImage;
                string strFmt = (_ImageDataCheck.ImageFormat ?? "").Trim().ToLower();
                cbx_ImageFormat.Text = (strFmt == "jpeg" || strFmt == "jpg") ? "jpeg" : "bmp";
                din_BaseImageX.Value = _ImageDataCheck.BaseImageX;
                din_BaseImageY.Value = _ImageDataCheck.BaseImageY;
                din_BaseImageR.Value = _ImageDataCheck.BaseImageR;
                din_LimitDX.Value = _ImageDataCheck.LimitDX;
                din_LimitDY.Value = _ImageDataCheck.LimitDY;
                din_LimitDR.Value = _ImageDataCheck.LimitDR;
            }
            catch (Exception ex)
            {


            }
        }




        #endregion

        #region 斑点检测

        private int BlobCheckIndex = -1;
        private void SelectBlobToo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (SelectBlobToo.SelectedIndex < 0)
                    return;
                BlobCheckIndex = SelectBlobToo.SelectedIndex;
                CreaBlob = CurCheckAlog.BlobList[BlobCheckIndex];
                ShowBlobParaToDataGrid();
            }
            catch (Exception ex)
            {

            }
        }



        public void InitBlobGrid()
        {
            try
            {
                //新增一行
                dwg_Blob.Rows.Add(7);
                for (int i = 0; i <= dwg_Blob.Rows.Count - 1; i++)
                {
                    dwg_Blob.Rows[i].Cells[NumberIndex].Value = i + 1;
                }
                dwg_Blob.Rows[0].Cells[ParaIndex].Value = "检测备注名";
                dwg_Blob.Rows[1].Cells[ParaIndex].Value = "高灰度";
                dwg_Blob.Rows[2].Cells[ParaIndex].Value = "低灰度";
                dwg_Blob.Rows[3].Cells[ParaIndex].Value = "面积阈值";
                dwg_Blob.Rows[4].Cells[ParaIndex].Value = "判断依据(大于:0;小于:1)";
                dwg_Blob.Rows[5].Cells[ParaIndex].Value = "是否启用(0:不启用;1:启用)";
                dwg_Blob.Rows[6].Cells[ParaIndex].Value = "启用模版跟随(0:不启用;1:启用)";

                //初始化完成以后，不向用户显示添加行的选项
                dwg_Blob.AllowUserToAddRows = false;
                //不允许用户调整列的排列顺序
                this.dwg_Blob.AllowUserToOrderColumns = false;
                //不允许用户调整列的大小
                this.dwg_Blob.AllowUserToResizeColumns = false;
                //不允许用户调整行的大小
                this.dwg_Blob.AllowUserToResizeRows = false;
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }
        public void InitBlob2Grid()
        {
            try
            {
                //新增一行
                dwg_Blob2.Rows.Add(9);
                for (int i = 0; i <= dwg_Blob2.Rows.Count - 1; i++)
                {
                    dwg_Blob2.Rows[i].Cells[NumberIndex].Value = i + 1;
                }
                dwg_Blob2.Rows[0].Cells[ParaIndex].Value = "检测备注名";
                dwg_Blob2.Rows[1].Cells[ParaIndex].Value = "增强乘因子";
                dwg_Blob2.Rows[2].Cells[ParaIndex].Value = "增强加因子";
                dwg_Blob2.Rows[3].Cells[ParaIndex].Value = "亮区域偏差";
                dwg_Blob2.Rows[4].Cells[ParaIndex].Value = "面积灰度阈值";
                dwg_Blob2.Rows[5].Cells[ParaIndex].Value = "亮斑统计上限";
                dwg_Blob2.Rows[6].Cells[ParaIndex].Value = "亮斑面积上限";
                dwg_Blob2.Rows[7].Cells[ParaIndex].Value = "是否启用(0:不启用;1:启用)";
                dwg_Blob2.Rows[8].Cells[ParaIndex].Value = "启用模版跟随(0:不启用;1:启用)";

                //初始化完成以后，不向用户显示添加行的选项
                dwg_Blob2.AllowUserToAddRows = false;
                //不允许用户调整列的排列顺序
                this.dwg_Blob2.AllowUserToOrderColumns = false;
                //不允许用户调整列的大小
                this.dwg_Blob2.AllowUserToResizeColumns = false;
                //不允许用户调整行的大小
                this.dwg_Blob2.AllowUserToResizeRows = false;
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }

        public void GetBlob2ParaFromDataGrid()
        {
            try
            {
                CreaBlob.RemarkName = Convert.ToString(dwg_Blob2.Rows[0].Cells[ValueIndex].Value);
                CreaBlob.ScaleMult = Convert.ToDouble(dwg_Blob2.Rows[1].Cells[ValueIndex].Value);
                CreaBlob.ScaleAdd = Convert.ToDouble(dwg_Blob2.Rows[2].Cells[ValueIndex].Value);
                CreaBlob.Lightoffset = Convert.ToDouble(dwg_Blob2.Rows[3].Cells[ValueIndex].Value);
                CreaBlob.AraThr2 = Convert.ToDouble(dwg_Blob2.Rows[4].Cells[ValueIndex].Value);
                CreaBlob.AreaCountLimit = Convert.ToInt32(dwg_Blob2.Rows[5].Cells[ValueIndex].Value);
                CreaBlob.AreaLimit = Convert.ToInt32(dwg_Blob2.Rows[6].Cells[ValueIndex].Value);
                CreaBlob.UseCheck = Convert.ToInt32(dwg_Blob2.Rows[7].Cells[ValueIndex].Value) == 1 ? true : false;
                CreaBlob.UseShapeModel = Convert.ToDouble(dwg_Blob2.Rows[8].Cells[ValueIndex].Value) == 1 ? true : false;

            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }

        public void GetBlobParaFromDataGrid()
        {
            try
            {
                CreaBlob.RemarkName = Convert.ToString(dwg_Blob.Rows[0].Cells[ValueIndex].Value);
                CreaBlob.HighGray = Convert.ToDouble(dwg_Blob.Rows[1].Cells[ValueIndex].Value);
                CreaBlob.LowGray = Convert.ToDouble(dwg_Blob.Rows[2].Cells[ValueIndex].Value);
                CreaBlob.AraThr = Convert.ToDouble(dwg_Blob.Rows[3].Cells[ValueIndex].Value);
                CreaBlob.CheckStyle = Convert.ToInt32(dwg_Blob.Rows[4].Cells[ValueIndex].Value);
                CreaBlob.UseCheck = Convert.ToInt32(dwg_Blob.Rows[5].Cells[ValueIndex].Value) == 1 ? true : false;
                CreaBlob.UseShapeModel = Convert.ToDouble(dwg_Blob.Rows[6].Cells[ValueIndex].Value) == 1 ? true : false;

                CreaBlob.SearchRec2 = CurBlobRoiRec2.getROIData();
                CreaBlob.SeachRegion = CurBlobRoiRec2.getROIRegion();
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }

        public void ShowBlob1ParaToDataGrid()
        {
            dwg_Blob.Rows[0].Cells[ValueIndex].Value = CreaBlob.RemarkName;
            dwg_Blob.Rows[1].Cells[ValueIndex].Value = CreaBlob.HighGray;
            dwg_Blob.Rows[2].Cells[ValueIndex].Value = CreaBlob.LowGray;
            dwg_Blob.Rows[3].Cells[ValueIndex].Value = CreaBlob.AraThr;
            dwg_Blob.Rows[4].Cells[ValueIndex].Value = CreaBlob.CheckStyle;

            dwg_Blob.Rows[5].Cells[ValueIndex].Value = CreaBlob.UseCheck ? 1 : 0;
            dwg_Blob.Rows[6].Cells[ValueIndex].Value = CreaBlob.UseShapeModel ? 1 : 0;

            double row, col, phi, len1, len2;
            row = CreaBlob.SearchRec2[0].D;
            col = CreaBlob.SearchRec2[1].D;
            phi = -CreaBlob.SearchRec2[2].D;
            len1 = CreaBlob.SearchRec2[3].D;
            len2 = CreaBlob.SearchRec2[4].D;
            CurBlobRoiRec2.createRectangle2(col, row, len1, len2, phi);
            CreaBlob.SeachRegion = CurBlobRoiRec2.getROIRegion();
        }

        public void ShowBlob2ParaToDataGrid()
        {
            dwg_Blob2.Rows[0].Cells[ValueIndex].Value = CreaBlob.RemarkName;
            dwg_Blob2.Rows[1].Cells[ValueIndex].Value = CreaBlob.ScaleMult;
            dwg_Blob2.Rows[2].Cells[ValueIndex].Value = CreaBlob.ScaleAdd;
            dwg_Blob2.Rows[3].Cells[ValueIndex].Value = CreaBlob.Lightoffset;
            dwg_Blob2.Rows[4].Cells[ValueIndex].Value = CreaBlob.AraThr2;
            dwg_Blob2.Rows[5].Cells[ValueIndex].Value = CreaBlob.AreaCountLimit;
            dwg_Blob2.Rows[6].Cells[ValueIndex].Value = CreaBlob.AreaLimit;

            dwg_Blob2.Rows[7].Cells[ValueIndex].Value = CreaBlob.UseCheck ? 1 : 0;
            dwg_Blob2.Rows[8].Cells[ValueIndex].Value = CreaBlob.UseShapeModel ? 1 : 0;

            double row, col, phi, len1, len2;
            row = CreaBlob.SearchRec2[0].D;
            col = CreaBlob.SearchRec2[1].D;
            phi = -CreaBlob.SearchRec2[2].D;
            len1 = CreaBlob.SearchRec2[3].D;
            len2 = CreaBlob.SearchRec2[4].D;
            CurBlobRoiRec2.createRectangle2(col, row, len1, len2, phi);
            CreaBlob.SeachRegion = CurBlobRoiRec2.getROIRegion();


            SliMult.Value = (int)CreaBlob.ScaleMult;
            SliAdd.Value = (int)CreaBlob.ScaleAdd;


        }


        public void ShowBlobParaToDataGrid()
        {
            try
            {
                Rb_BlobFun1.Checked = CreaBlob.BlboFunction == (int)AraBlobData.BlobFunSelect.BlobThre ? true : false;
                Rb_BlobFun2.Checked = CreaBlob.BlboFunction == (int)AraBlobData.BlobFunSelect.WhiteAreaCheck ? true : false;

                if (CreaBlob.BlboFunction == (int)AraBlobData.BlobFunSelect.BlobThre)
                {
                    ShowBlob1ParaToDataGrid();
                }
                else if(CreaBlob.BlboFunction == (int)AraBlobData.BlobFunSelect.WhiteAreaCheck)
                {

                    ShowBlob2ParaToDataGrid();
                }
            }
            catch (Exception ex)
            {
            }
        }

        private void Rb_BlobFun1_CheckedChanged(object sender, EventArgs e)
        {
            if (CreaBlob == null)
            {
                Form_Main.Instance().ShowMessage("清选择工具！");
                return;
            }

            if (Rb_BlobFun1.Checked)
            {
                CreaBlob.BlboFunction = 0;  //形态学定位
                tab_Fun1.Visible = true;
                tab_Fun2.Visible = false;
            }
        }

        private void Rb_BlobFun2_CheckedChanged(object sender, EventArgs e)
        {
            if (CreaBlob == null)
            {
                Form_Main.Instance().ShowMessage("清选择工具！");
                return;
            }

            if (Rb_BlobFun2.Checked)
            {
                CreaBlob.BlboFunction = 1;  //形态学定位
                tab_Fun1.Visible = false;
                tab_Fun2.Visible = true;
            }
        }

        private void bt_BlobFun2Test_Click(object sender, EventArgs e)
        {
            try
            {

                GetBlob2ParaFromDataGrid();
                HImage Img = Cam.m_CamImg.CopyImage();       //首先copy图像，激活halcon内存
                HHomMat2D hHomMat2D = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));
                bool bRst = CreaBlob.WhitDefectCheck(Img);

                //清除窗口
                HW.ClearWindow();
                HW.SetLineStyle(new HTuple());
                HImage img = Cam.m_CamImg.CopyImage();
                HWC.addIconicVar(img);
                HWC.repaint();
                //显示 测得的圆形
                HW.SetColor("yellow");
                HW.SetDraw("fill");
                if (CreaBlob.OutRigion != null&& CreaBlob.OutRigion.Key != IntPtr.Zero)
                {
                    HW.DispObj(CreaBlob.OutRigion);
                }
                HW.SetColor("red");
                HW.SetTposition(10, 10);
                string Result = CreaBlob.ChekOK ? "OK" : "NG";
                HW.WriteString($" 检测结果：{Result};区域个数：{CreaBlob.OurAreaCount};区域面积：{CreaBlob.OutArea}");
            }
            catch
            {
                Form_Main.Instance().ShowMessage("测试出错catch");
            }

        }

        private void bt_BlobFun2Save_Click(object sender, EventArgs e)
        {
            if (CreaBlob == null)
            {
                MessageBox.Show("请加载斑点工具！");
                return;
            }

            if (CamParaIndex == 0 && CPath.ProductName == "")
            {
                Form_Main.Instance().ShowMessage("产品为空，无法保存");
                return;
            }
            try
            {
                GetBlob2ParaFromDataGrid();
                CurVisionToolCol.WriteCheckPara(CPath.VisionParaFolderPath);
                C_MessageBoxTimeOut.Show("参数保存成功", "提示", 300);
            }
            catch
            {
                Form_Main.Instance().ShowMessage("参数保存失败");
            }
        }

        private void SliMult_ValueChanged(object sender, EventArgs e)
        {
            try
            {
            
                dwg_Blob2.Rows[1].Cells[ValueIndex].Value = SliMult.Value;
                if (ho_BeforeImg.Key != null && ho_BeforeImg.IsInitialized() == true)
                {
                    int nImgScale = SliMult.Value;
                    int nImgAdd = SliAdd.Value;
                    ho_Img = ho_BeforeImg.ScaleImage(nImgScale / 10.0, nImgAdd);
                    HWC.addIconicVar(ho_Img);
                    HWC.repaint();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("出现错误catch!");
            }
        }

        private void SliAdd_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                dwg_Blob2.Rows[2].Cells[ValueIndex].Value = SliAdd.Value;
                if (ho_BeforeImg.Key != null && ho_BeforeImg.IsInitialized() == true)
                {
                    int nImgScale = SliMult.Value;
                    int nImgAdd = SliAdd.Value;
                    ho_Img = ho_BeforeImg.ScaleImage(nImgScale / 10.0, nImgAdd);
                    HWC.addIconicVar(ho_Img);
                    HWC.repaint();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("出现错误catch!");
            }
        }

      

        private void Bt_BlobSearchRoi_Click(object sender, EventArgs e)
        {
            if (Cam.m_CamImg == null)
            {
                Form_Main.Instance().ShowMessage("图像未加载！");
                return;
            }
            try
            {
                HWC.resetAll();
                HWC.repaint();
                HImage img = ho_Img.CopyImage();
                HWC.addIconicVar(img);
                HTuple ht = CurBlobRoiRec2.getROIData();
                if (ht[0].D != 0.0 && ht[1].D != 0.0 && ht[3].D != 0.0 && ht[4].D != 0.0)
                {
                    double imgX = (ht[1].D + ht[3].D) / 2;
                    double imgY = (ht[0].D + ht[2].D) / 2;
                    ROICont.setDrawColor("red", "red", "blue");
                    ROICont.setROIShape(CurBlobRoiRec2);
                    ROICont.mouseDownAction(imgX, imgY);
                    ROICont.setROIMode(ROIController.MODE_ROI_POS);
                }
                else
                {
                    CurBlobRoiRec2.createRectangle2(Cam.ImgWidth / 2, Cam.ImgHeight / 2, 100, 100, 0);
                    ROICont.setDrawColor("red", "red", "blue");
                    ROICont.setROIShape(CurBlobRoiRec2);
                    ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                    ROICont.setROIMode(ROIController.MODE_ROI_POS);
                }
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("创建模板区域错误catch！");
            }
        }
        private void Bt_BlobTest_Click(object sender, EventArgs e)
        {
            try
            {
                bool genROI = ROICont.defineModelROI();
                if (!genROI)
                {
                    Form_Main.Instance().ShowMessage("请先绘制ROI！");
                    return;
                }

                GetBlobParaFromDataGrid();
                HImage Img = Cam.m_CamImg.CopyImage();       //首先copy图像，激活halcon内存
                HHomMat2D hHomMat2D = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));
                bool bRst = CreaBlob.RegionAreaCheck(Img, hHomMat2D);
                //清除窗口
                HW.ClearWindow();
                HW.SetLineStyle(new HTuple());
                HImage img = Cam.m_CamImg.CopyImage();
                HWC.addIconicVar(img);
                HWC.repaint();

                if (true)  //显示搜索区域
                {
                    HW.SetColor("red");
                    HW.DispObj(CreaBlob.SeachRegion);
                }
                //显示 测得的圆形
                HW.SetColor("yellow");
                HW.SetDraw("fill");
                if (CreaBlob.OutRigion != null)
                {
                    HW.DispObj(CreaBlob.OutRigion);
                }
                HW.SetColor("red");
                HW.SetTposition(10, 10);
                string Result = CreaBlob.ChekOK ? "OK" : "NG";
                HW.WriteString($" 检测结果：{Result};区域面积：{CreaBlob.OutArea}");
            }
            catch
            {
                Form_Main.Instance().ShowMessage("测试出错catch");
            }
        }
        private void BlobDdataSave_Click(object sender, EventArgs e)
        {
            if (CreaBlob == null)
            {
                MessageBox.Show("请加载斑点工具！");
                return;
            }

            if (CamParaIndex == 0 && CPath.ProductName == "")
            {
                Form_Main.Instance().ShowMessage("产品为空，无法保存");
                return;
            }
            try
            {
 
                GetBlobParaFromDataGrid();
                CurVisionToolCol.WriteCheckPara(CPath.VisionParaFolderPath);
                C_MessageBoxTimeOut.Show("参数保存成功", "提示", 300);
            }
            catch
            {
                Form_Main.Instance().ShowMessage("参数保存失败");
            }
        }

        #endregion

        #region  直线测量角度
        private void btn_DrawLine_Click(object sender, EventArgs e)
        {
            if (ho_Img == null || ho_Img.Key == IntPtr.Zero)
            {
                Form_Main.Instance().ShowMessage("图像为空!");
                return;
            }

            try
            {
                HWC.addIconicVar(ho_Img);
                //清除已经显示的ROI
                ROICont.reset();
                HTuple ht = ROI_LineCheck.getROIData();
                if (ht[0].D != 0 && ht[1].D != 0 && ht[2].D != 0 && ht[3].D != 0)
                {
                    double imgX = ht[1].D;
                    double imgY = ht[0].D;
                    ROICont.setDrawColor("red", "red", "blue");
                    ROICont.setROIShape(ROI_LineCheck);
                    ROICont.mouseDownAction(imgX, imgY);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                }
                else
                {
                    ROI_LineCheck.createLine(Cam.ImgWidth / 2, Cam.ImgHeight / 2, Cam.ImgWidth / 2 + 100, Cam.ImgHeight / 2);
                    ROICont.setDrawColor("red", "green", "blue");
                    ROICont.setROIShape(ROI_LineCheck);
                    ROICont.mouseDownAction(Cam.ImgWidth / 2, Cam.ImgHeight / 2);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                }
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("相机 搜索区域绘制错误catch！");
            }
        }

        private void Bt_LineTest_Click(object sender, EventArgs e)
        {
            try
            {
                HImage Img = Cam.m_CamImg.CopyImage();   //首先copy图像，激活halcon内存
                this.GetLIneMeasPara();                   //然后获取ROI
                //通过卡尺 求模板形心
                HObject ho_CountourLine = new HObject();
                HObject ho_CountourMetro = new HObject();
                HTuple hv_Parameter = new HTuple();
                HHomMat2D hHomMat2D = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));

                ho_CountourLine.GenEmptyObj();
                ho_CountourMetro.GenEmptyObj();

                bool bRst = MetroLine.FindPosLineMetro(Cam.m_CamImg, hHomMat2D, out ho_CountourLine, out ho_CountourMetro, out hv_Parameter);

                //清除窗口
                HW.ClearWindow();
                HW.SetLineStyle(new HTuple());
                HImage img = Cam.m_CamImg.CopyImage();
                HWC.addIconicVar(img);
                //HWC.resetAll();
                HWC.repaint();

                if (bRst)
                {
                    if (checkBox3.Checked)  //显示卡尺
                    {
                        //显示 圆形卡尺
                        HW.SetColor("red");
                        HW.DispObj(ho_CountourMetro);
                    }
                    //显示 测得的圆形
                    HW.SetColor("green");
                    HW.SetDraw("margin");
                    //显示 圆形轮廓
                    HW.DispObj(ho_CountourLine);
                    //显示中心的十字标记
                    HW.DispCross(hv_Parameter[0].D, hv_Parameter[1].D, 20, 0);       //显示测试起点
                    HW.DispCross(hv_Parameter[2].D, hv_Parameter[3].D, 20, 0);       //显示测试终点

                    HW.SetColor("red");
                    HW.SetTposition(0, 100);
                    HW.WriteString("直线启点：" + "   ImgX:" + hv_Parameter[1].D.ToString("0.000") + "   ImgY:" + hv_Parameter[0].D.ToString("0.000"));

                    HW.SetTposition(200, 100);
                    HW.WriteString("直线终点：" + "   ImgX:" + hv_Parameter[2].D.ToString("0.000") + "   ImgY:" + hv_Parameter[2].D.ToString("0.000"));

                    HW.SetTposition(400, 100);
                    HW.WriteString("直线角度：" + MetroLine.out_Angle.ToString("0.00"));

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
        public void GetLIneMeasPara()
        {

            MetroLine.ht_InLinePara = ROI_LineCheck.getROIData();
            MetroLine.m_Height = din_半高.Value;
            MetroLine.m_Width = din_半宽.Value;
            MetroLine.m_dThrdVal = din_阈值.Value;
            MetroLine.m_MeasureNum = din_点数.Value;
            if (cbx_测试方向.SelectedIndex == 0)
            {
                MetroLine.m_MeasureTransition = "negative";
            }
            else if (cbx_测试方向.SelectedIndex == 1)
            {
                MetroLine.m_MeasureTransition = "positive";
            }
            else
            {
                MetroLine.m_MeasureTransition = "all";
            }
            if (cbx_选择点.SelectedIndex == 0)
            {
                MetroLine.m_MeasureSelect = "first";
            }
            else if (cbx_选择点.SelectedIndex == 1)
            {
                MetroLine.m_MeasureSelect = "last";
            }
            MetroLine.m_MinScore = din_分数.Value;

        }

        public void ShowLineMeasPara()
        {
            try
            {
                din_半高.Value = MetroLine.m_Height;
                din_半宽.Value = MetroLine.m_Width;
                din_阈值.Value = MetroLine.m_dThrdVal;
                din_点数.Value = MetroLine.m_MeasureNum;
                if (MetroLine.m_MeasureTransition == "negative")
                {
                    cbx_测试方向.SelectedIndex = 0;
                }
                else if (MetroLine.m_MeasureTransition == "positive")
                {
                    cbx_测试方向.SelectedIndex = 1;
                }
                else if (MetroLine.m_MeasureTransition == "all")
                {
                    cbx_测试方向.SelectedIndex = 2;
                }
                if (MetroLine.m_MeasureSelect == "first")
                {
                    cbx_选择点.SelectedIndex = 0;
                }
                else
                {
                    cbx_选择点.SelectedIndex = 1;
                }

                din_分数.Value = MetroLine.m_MinScore;

                double row, col, row2, col2;
                row = MetroLine.ht_InLinePara[0].D;
                col = MetroLine.ht_InLinePara[1].D;
                row2 = MetroLine.ht_InLinePara[2].D;
                col2 = MetroLine.ht_InLinePara[3].D;

                ROI_LineCheck.createLine(row, col, row2, col2);
            }
            catch (Exception ex)
            {


            }



        }


        #endregion


    }
}
