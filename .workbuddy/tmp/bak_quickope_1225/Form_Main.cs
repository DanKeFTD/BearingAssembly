using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using System.Diagnostics;
using HalconDotNet;
using System.IO;
using System.Runtime.InteropServices;
// 项目内部引用
using Tool;
using BrightIdeasSoftware;
// 相机算法包(相机+算法实例),别名引入避免与其它命名空间同名类型冲突
using CamDeal = AttachMachine.HardWare.CamImageDeal;

namespace AttachMachine
{
    /// <summary>
    /// 主窗体类 - 镜片剪切一体机主界面
    /// 负责统筹各子窗体、硬件控制、状态监控等核心功能
    /// </summary>
    public partial class Form_Main : DevComponents.DotNetBar.Metro.MetroForm
    {
        #region 常量定义
        private const int MAIN_TIMER_INTERVAL = 200; // 主定时器间隔(ms)
        private const string LOG_BASE_DIRECTORY = @"D:\ApplicationLogs"; // 日志根目录
        private const string EQUIPMENT_STATE_DIR = @"C:\EquipmentState\"; // 设备状态进程工作目录
        private const string SOFTWARE_TITLE = "轴承组立机器"; // 软件标题
        #endregion

        /// <summary>
        /// 底部状态条上 13 个工位安全位标签，顺序与 MainProcess.StationSafeNames / GetStationSafeFlags() 一致。
        /// 首次刷新时懒加载，避免构造函数里写一长串赋值。
        /// </summary>
        private LabelItem[] _arrStationSafeLabs = null;

        //===== 2026-12-19 新增：状态条测高实时值（A3/A6/B6）显示 =====
        //  读测高是阻塞的 TCP 指令（见 KeyenceIL030 类头注释：默认接收超时 1s，不能放界面线程），
        //  所以拆成两段：后台线程每 500ms 发一次 M0 采样三个测头，把拼好的文本放 _strHighMeasureLiveText；
        //  主定时器 TimerMain_Tick 只做「把缓存文本刷到 labHighMeasureValue」，不碰通讯，界面不会卡。
        private const int HIGH_MEASURE_POLL_MS = 500;                              // 后台采样周期(ms)
        private const string HIGH_MEASURE_VALUE_PLACEHOLDER = "测高值 A3:--  A6:--  B6:--"; // 断线/读失败时的占位文本
        private static readonly string[] HighMeasureShortNames = new string[] { "A3", "A6", "B6" }; // 与 MainData.MeasureHighArry 下标一一对应
        private volatile string _strHighMeasureLiveText = HIGH_MEASURE_VALUE_PLACEHOLDER; // 后台线程写、界面定时器读
        private volatile bool _bHighMeasurePollExit = false;                      // 后台采集线程退出标志
        private Thread _threadHighMeasurePoll = null;                             // 后台采集线程

        //===== 2026-12-19 新增：状态条「上相机」悬停提示缓存 =====
        //  存放上一次写进 labLensUpCam.Tooltip 的文本，正常时每 200ms 算出来都一样，就不用反复重建提示框。
        private string _strCamConnectTipCache = "";

        #region 子窗口变量 - 按功能分组
        //通用子窗口
        public Form_StartIni FormStartIni { get; } = new Form_StartIni();//启动界面
        private UserLoginForm _formUserLogin = null;                     //管理登录界面
        private Form_Product _formProduct = null;                        //产品配置界面

        //自动窗口：自动运行窗口
        public Form_Auto_MainDisplay FormMainDisplay { get; } = new Form_Auto_MainDisplay();  //主界面显示
        public Form_Auto_Signal form_SignalShow { get; } = new Form_Auto_Signal(false);       //流程逻辑信号显示挤满
        public Form_PhotoDate formPhotoData { get; } = new Form_PhotoDate();                  //图像数据显示窗口
      

        //自动窗口：图像结果显示
        public Form_Auto_StationImageShow form_Auto_AImageShow;   
        public Form_Auto_TrayImageShow form_Auto_TrayImageShow;
        public Form_Auto_BStationImageShow form_Auto_BImageShow;
        public Form_Auto_BarryTray form_Auto_BarryShow;


        //轴参数窗口
        public Control_AxisPara form_AixsPara = null;    
        //轴位置显示窗口
        public Control_AxisShow AxisPosShow=null;

        //机械参数设置窗口
        private Form_SiloParAll _formSiloParAll;
        private Form_Tray盘参数 _formTrayPara;
       
        private Form_SystemPara _formSystemParams;

        //通讯设置窗口（测高传感器 IP/端口/传感器ID + 手动测试）
        private Form_CommSetting _formCommSetting;

        //针头清洗 / 针头对针参数窗口（各 1 窗体 3 页签：A3 / A6 / B6 三个独立点胶工位）
        private Form_NeedleCleanPara _formNeedleClean;
        private Form_NeedleAlignPara _formNeedleAlign;

        //点胶参数窗口（A3 / A6 / B6 三个工位 + 坐标系测试页）
        private Form_DispensePara _formDispense;

        private Control_Cyl _formControlCyl;

        // 示教参数窗口
        private Form_RotateCenter _formRotate; // 旋转中心
        private Form_CamScale _formCamScale;   // 相机比例
        private Form_NPoint _formNPoint;       // N点标定

        private Form_UpDownRelation _AformUpDownRelate;     //ATray上下相机关系
        private Form_UpDownRelation _BformUpDownRelate;     //BTray上下相机关系
        private Form_PickPutTeachPara _form_PickPutTeach;  //取放料示教参数



        Form_UpDownRelation_Ex _form_G2UpDownRelation_Ex;
        Form_UpDownRelation_Ex _form_CapUpDownRelation_Ex;




        private Form_SemiAutomatic _form_SemiAutomatic;    //半自动操作页面


        //点胶示教参数修改类
        private Form_DispensTeach _FormA3DispensTeach;
        private Form_DispensTeach _FormA6DispensTeach;
        private Form_DispensTeach _FormB6DispensTeach;

        // 取放料位置参数窗口（PickPutPara.cs 各工位，一个工位一个窗口）
        // 托管在"机械参数"页 → "转盘工位参数"标签下，每个工位一个子标签
        private readonly List<Form> _pickPutPosForms = new List<Form>();

        // 轴与IO控制窗口
        private Form_AxisControl _formAxisControl1;        // 相机参数设置轴控制
        private Form_AxisControl _formAxisControlMaichie;  // 设备参数参数轴控制
        private Form_AxisControl _formAxisControlCalb;     // 标定参数界面轴控制




        private Form_IOControl _formIOControl;           // IO控制界面

        // 报警与记录窗口
        private Form_AlarmQuery _formAlarmQuery;         // 报警查询
        private Form_ModifyRecord _formModifyRecord;     // 修改记录
        private Form_OperateRecond _formOperationRecord; // 操作记录

        // 相机参数修改相关窗口
        // 旧的 Form_UpCam / Form_DownCam 已删除,统一用 Form_PosCam 系窗体绑定 CamImageDeal
        // 相机界面三大类(A转盘/B转盘/左右上下料)与页签都在 Form_Main.Designer.cs 里,一台相机一个页签
        private readonly List<Form> _camForms = new List<Form>();                              // 已创建的相机界面
        private readonly Dictionary<DevComponents.DotNetBar.TabControlPanel, CamDeal> _camDealOfPage
            = new Dictionary<DevComponents.DotNetBar.TabControlPanel, CamDeal>();              // 页面板 -> 该相机算法包







        private Form_CamHkScanner  _form_Sacanner = null;
       // private Form_AutoCheckPhoto _AutoCheckPhoto;

        public int nTickCount = 0;

        #endregion

        #region 全局状态与控制变
        private static Form_Main _instance; // 单例实例
        public SynchronizationContext SyncContext { get; private set; } // 主线程同步上下文
        private readonly Logger _logger; // 日志实例
        public Process ProcessSendMachineState { get; } = new Process(); // 设备状态上传进程
        #endregion

        #region 委托定义 - 跨线程操作控件
        /// <summary>发送设备状态委托</summary>
        public delegate void SendMachineStateDelegate(string machineState);
        /// <summary>更新日志委托</summary>
        public delegate void UpdateLogDelegate(string logContent);
        /// <summary>显示消息委托</summary>
        public delegate void ShowMessageDelegate(string message, int type);
        /// <summary>按钮状态设置委托</summary>
        public delegate void ButtonEnableDelegate(bool start, bool pause, bool stop, bool home);
        /// <summary>按钮颜色修改委托</summary>
        public delegate void ChangeBtnDelegate(ButtonX btn, Color textColor);
        /// <summary>清除报警委托</summary>
        public delegate void ClearAlarmDelegate();
        /// <summary>清除Halcon窗口委托</summary>
        public delegate void ClearHalconWindowDelegate(int index);
        /// <summary>检查启动可用性委托</summary>
        public delegate bool CheckStartUseDelegate();
        #endregion

        public Form_Main()
        {

            InitializeComponent();

            InitObjectListView();
            // 调用日志初始化方法（核心逻辑拆分出去）
            _logger = InitializeLogger();

            InitFormBasicSettings();

            InitGlobalData();

            InitialHardWare();

            LoadLastProductParams(); 

            InitSubForms();

          
            ShowProductParameter();

            StartMainProcess();

            StartMainTimer();

            //===== 2026-12-19 新增：启动测高实时值后台采集线程（状态条右侧显示 A3/A6/B6 测高值）=====
            StartHighMeasurePoll();

            MainData.UserLogSetForm += UseLevelSetForm;

           
        }

 
        public void UseLevelSetForm(int UserLevel)
        {
            //MainData.UserLogSetForm += UseLevelSetForm;
            //if (UserLevel == (int)User.UserLevelEnum.Manager || UserLevel == (int)User.UserLevelEnum.EquipEngineer)
            //{
            //    this.Enabled = true;
            //}
            //else
            //{
            //    this.Enabled = false;
            //}
        }
        #region 初始化方法 - 拆分自构造函数

        /// <summary>初始化窗体基本设置</summary>
        private void InitFormBasicSettings()
        {
            //Width = 1920;
            //Height = 1040;
            StartPosition = FormStartPosition.CenterScreen;
            Text = $"{SOFTWARE_TITLE}{Version.Text}";
            CheckMultipleInstances();
            InitSingletonInstance();
            InitSynchronizationContext();
            InitMachineStateProcess();
        }
        /// <summary>检查软件是否重复运行</summary>
        private void CheckMultipleInstances()
        {
            var currentProcess = Process.GetCurrentProcess();
            if (Process.GetProcessesByName(currentProcess.ProcessName).Length >= 2)
            {
                MessageBox.Show("软件已运行，不允许重复打开", "提示",
                    MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                Environment.Exit(0);
            }
        }
        /// <summary>初始化单例实例</summary>
        private void InitSingletonInstance()
        {
            _instance = this;
        }
        /// <summary>初始化同步上下文</summary>
        private void InitSynchronizationContext()
        {
            SyncContext = new WindowsFormsSynchronizationContext();
        }
        /// <summary>初始化设备状态上传进程</summary>
        private void InitMachineStateProcess()
        {
            ProcessSendMachineState.StartInfo.WorkingDirectory = EQUIPMENT_STATE_DIR;
            ProcessSendMachineState.StartInfo.FileName = "";
        }
        /// <summary>初始化日志系统</summary>
        private Logger InitializeLogger()
        {
            var logConfig = new LogConfig
            {
                BaseDirectory = LOG_BASE_DIRECTORY,
                ShowInUI = true,
                SeparateByLevel = true,
                MaxFileSizeMB = 5
            };

            // 创建Logger实例并配置
            var logger = Logger.GetInstance(logConfig);

            // 注册两个不同 UI 控件
            // richTextBox1 只显示 Info 及以上日志
            logger.RegisterOutputControl(FormMainDisplay.richTextBoxEx1, level => level== LogLevel.Debug);

            // richTextBox2 显示所有日志
            logger.RegisterOutputControl(richTextBoxEx1);

            logger.Info("应用程序启动，日志系统初始化完成");

            return logger; // 返回实例给构造函数赋值
        }
        /// <summary>初始化全局数据</summary>
        private void InitGlobalData()
        {
           
            VisionParaInterface.Initial(); // 视觉算法处理集合初始化
            MainData.InitialAxis();        // 绑定轴到轴字典
            Logic.Initial();               // 初始化逻辑全局变量
            // 读取设备固有参数
            if (!Machine.ReadMachinePara())
            {
                ShowMessage("设备固有参数读取错误!");
            }
        }
        /// <summary>初始化硬件</summary>
        private void InitialHardWare()
        {
            //==================打开ini_form窗口===
            FormStartIni.load_item_name.Text = "";
            FormStartIni.Show();
            //ini_form.Refresh();
            FormStartIni.prgloadbar.Step = 10;
            FormStartIni.prgloadbar.PerformStep();
            FormStartIni.Refresh();
            System.Threading.Thread.Sleep(500);
            ////==============================ini motion card===========================================================     
            FormStartIni.load_item_name.Text = "初始化运动控制卡...";
            FormStartIni.prgloadbar.Step = 20;
            FormStartIni.prgloadbar.PerformStep();
            FormStartIni.Refresh();
            MainData.InitialMotionCard();

            System.Threading.Thread.Sleep(500);
            //==================================open all camera========================================
            FormStartIni.load_item_name.Text = "初始化相机...";
            FormStartIni.prgloadbar.Step =25;
            FormStartIni.prgloadbar.PerformStep();
            FormStartIni.Refresh();
            MainData.InitialAllCamera();
            System.Threading.Thread.Sleep(500);

            FormStartIni.load_item_name.Text = "初始化扫码枪...";
            FormStartIni.prgloadbar.Step = 10;
            FormStartIni.prgloadbar.PerformStep();
            FormStartIni.Refresh();
            MainData.InitialScanner();
            System.Threading.Thread.Sleep(500);

            FormStartIni.load_item_name.Text = "初始化测高...";
            FormStartIni.prgloadbar.Step = 10;
            FormStartIni.prgloadbar.PerformStep();
            FormStartIni.Refresh();
            MainData.InitialMeasureHighScanner();
            System.Threading.Thread.Sleep(500);

            //==================================open all camera========================================
            //FormStartIni.load_item_name.Text = "初始化通讯...";
            //FormStartIni.prgloadbar.Step = 30;
            //FormStartIni.prgloadbar.PerformStep();
            //FormStartIni.Refresh();
            //MainData.InitialModbus();
            //System.Threading.Thread.Sleep(500);
            //===============关闭ini_form===================
            FormStartIni.Close();
        }

        /// <summary>初始化子窗体</summary>
        private void InitSubForms()
        {
            InitCameraForms();        // 初始化相机窗口
            InitAxisParaForm();       // 初始化轴参数窗口
            initCallbForm();          // 初始话标定参数
            InitAxisPositionDisplay();// 初始化轴位置显示控件
            InitPositionParaForm();   // 初始化位置参数窗口
            InitOtherMainForms();     // 初始化其他主窗口
            InitAutoRunForm();        // 初始化自动运行窗口
        }
        /// <summary>初始化轴位置显示控件</summary>
        private void InitAxisPositionDisplay()
        {
            AxisPosShow = new Control_AxisShow();
            //必须 Dock 铺满面板：原来只给 Location 不给尺寸，控件会一直保持设计尺寸 1897×164，
            //面板变宽/变窄时控件不跟着变，轴标签就只按老宽度排，右边留一大块空白（现在改成 Fill）
            AxisPosShow.Dock = DockStyle.Fill;
            pnl_AxisPosShow.Controls.Add(AxisPosShow);
        }
        /// <summary>启动主进程逻辑</summary>
        private void StartMainProcess()
        {
            MainProcess.Initial();
        }
        /// <summary>启动主定时器</summary>
        private void StartMainTimer()
        {
            TimerMain.Interval = MAIN_TIMER_INTERVAL;
            TimerMain.Start();
        }
        /// <summary>加载上次产品参数</summary>
        private void LoadLastProductParams()
        {
            if (string.IsNullOrEmpty(CPath.LastProductName)) return;

            var productFolder = Path.Combine(Application.StartupPath, "ProductParameter");
            var productFolderPath = Path.Combine(productFolder, CPath.LastProductName);

            if (!Directory.Exists(productFolderPath)) return;

            try
            {
                User.UserLevel = (int)User.UserLevelEnum.Manager;
                CPath.ProductName = CPath.LastProductName;
                CPath.ProductFolderPath = productFolderPath;

                // 设置参数文件路径
                CPath.AxisParaFilePath = Path.Combine(CPath.ProductFolderPath, "AxisPara.ini");
                CPath.StationParaFilePath = Path.Combine(CPath.ProductFolderPath, "StationPara.ini");
                CPath.ProductionDataPath = Path.Combine(CPath.ProductFolderPath, "ProductionData.ini");
                CPath.TrayParaFolderPath= Path.Combine(CPath.ProductFolderPath, "SiloTraySetPara");
                CPath.VisionParaFolderPath = Path.Combine(CPath.ProductFolderPath, "VisionPara");
                CPath.RoateParaFilePath = Path.Combine(CPath.ProductFolderPath, "RotatePara");
                

                var loadSuccess = MainData.ReadProductParamFromFile();
                if (loadSuccess)
                {
                    FormMainDisplay.EnableBtn(false, false, false, true);
                    Logger.GetInstance().Info("产品(项目)参数读取成功！");
                }
                else
                {
                    FormMainDisplay.EnableBtn(false, false, false, true);
                    Logger.GetInstance().Error("产品(项目)参数读取失败！");
                }
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("加载产品参数失败", ex);
                ShowMessage("产品参数文件打开出错！");
            }
        }

        #endregion

        /// <summary>
        /// 获取主窗体单例实例
        /// </summary>
        public static Form_Main Instance()
        {
            if (_instance == null || _instance.IsDisposed)
            {
                _instance = new Form_Main();
            }
            return _instance;
        }

        #region 窗体事件
        /// <summary>
        /// 窗体加载事件
        /// </summary>
        private void Form_Main_Load(object sender, EventArgs e)
        {
            tabControl_Main.SelectedTab = MainTabItem_AutoRun;
            MainData.UserLogSetForm((int)User.UserLevel);
            // 打开设备照明灯
            Logic.SetOutPutOn(MainData.Output_日光灯);
            TopLevel = true;
        }
        /// <summary>
        /// 窗体关闭事件
        /// </summary>
        private void Form_Main_FormClosing(object sender, FormClosingEventArgs e)
        {
            //==========================设备软件限制关闭条件=================
            if (Logic.MachineRunStep == Logic.MachineStatus.Homing)
            {
                C_MessageBoxTimeOut.Show("设备处于复位中，不容许关闭", "提示", 700);
                return;
            }

            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun&&Logic.MachinePauseFlag==false)
            {
                C_MessageBoxTimeOut.Show("设备处于自动运行中，不容许关闭", "提示", 700);
                return;
            }

            // 确认关闭操作
            if (MessageBox.Show("您确定关闭软件吗？", "提示",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Information) == DialogResult.Cancel)
            {
                e.Cancel = true;
                return;
            }

            Form_Main.Instance().StopOneKeyMoveAllThread();
            // 保存生产数据
            SaveProductionDataOnClose();
            // 释放资源
            ReleaseResources();
            //释放modubus通讯资源
           // MainData.RobotComm.Dispose();
        }
        /// <summary>
        /// 主定时器Tick事件 - 定期更新设备状态
        /// </summary>
        private void TimerMain_Tick(object sender, EventArgs e)
        {
            try
            {
                if (Logic.MachineAutoMode)
                {
                    labe_Modle.BackColor = Color.Green;
                    labe_Modle.Text = "自动模式";
                }
                else
                {
                    labe_Modle.BackColor = Color.Yellow;
                    labe_Modle.Text = "手动模式";
                }

                UpdateMachineStatusDisplays();
                // 标准硬件状态显示
                UpdateHardwareStatus();
                // 权限控制UI显示
                UpdateUserFunctionAccess();
                // 报警与提示处理
                HandleAlarmsAndWarnings();
                // 生产数据定时保存
                HandleScheduledDataSaving();
                // 空跑模式状态显示
                UpdateSimulationModeDisplay();
            }
            catch (Exception ex)
            {
                _logger.Error("主定时器执行异常", ex);
            }
        }

        #endregion

        #region 事件处理辅助方法

        /// <summary>关闭时保存生产数据</summary>
        private void SaveProductionDataOnClose()
        {
            if (!string.IsNullOrEmpty(CPath.ProductionDataPath) && Logic.OpenProjectSucess)
            {
               // Global.WriteProductData(CPath.ProductionDataPath);
                MainData.ProductOpe.WriteProductData(CPath.ProductionDataPath);
            }
        }

        /// <summary>释放硬件与线程资源</summary>
        private void ReleaseResources()
        {
            try
            {

                // 销毁逻辑线程
                //===== 2026-11-27 修改：Thread.Abort 在线程正卡 native（运动卡 IOCTL/HALCON）时会触发 failfast，
                //和崩溃码 0xc000041d 同源；改为置标志位等它自己退出（旧代码保留在下面注释里）=====
                //MainProcess.AutoLogicThread?.Abort();
                MainProcess.bAutoLogicExit = true;
                if (MainProcess.AutoLogicThread != null && MainProcess.AutoLogicThread.IsAlive)
                {
                    //===== Join 返回 false = 线程 2 秒内没退出。此时绝不能继续卸运动卡/相机 DLL，
                    //否则逻辑线程下一次调 native API 就是野指针（0xc000041d）。直接退进程，让 OS 回收 =====
                    if (!MainProcess.AutoLogicThread.Join(2000))
                    {
                        Program.Write软件运行异常日志("主逻辑线程 2 秒内未退出，跳过硬件卸载，直接退出进程");
                        Environment.Exit(0);
                        return;
                    }
                }
                // 轴掉使能
                foreach (var axis in MainData.vAxis)
                {
                    axis.ServoOff();
                }
                Thread.Sleep(200);

                // 关闭输出
                CloseAllOutputs();
                // 释放运动控制卡
                MainData.MotionCard0.UnloadYKM();
                //释放相机
                ReleaseCameras();
                //释放扫码枪
                ReleaseScanners();
                // 释放测高通讯
                //===== 2026-12-19 修改：先停测高实时值采集线程，再关连接，避免采集线程正在半路上读 M0 时连接被关（旧代码保留在下面注释里）=====
                //ReleaseMeasureHigh();
                StopHighMeasurePoll();
                ReleaseMeasureHigh();
            }
            catch (Exception ex)
            {
                _logger.Error("释放资源错误", ex);
            }

            try
            {
                // 释放窗体实例
                if (_instance != null)
                {
                    _instance.Dispose();
                    _instance = null;
                }
            }
            catch (Exception ex)
            {
                _logger.Error("释放窗体实例错误", ex);
            }
        }
        /// <summary>关闭所有输出端口</summary>
        private void CloseAllOutputs()
        {
            if (!MainData.MotionCard0.m_bInitOK)
            {
                return;
            }

            //0~15 全字节清零：byte13 的 bit5~7（左下涂脂开始/左上涂脂开始/右点胶开始）由运动卡插补按位驱动，
            //要按掩码 31 跳过，否则整字节写会和这三位抢
            for (uint port = 0; port <= 15; port++)
            {
                if (port == 13)
                {
                    MainData.MotionCard0.YkWriteDOMask(port, 31, 0);
                }
                else
                {
                    MainData.MotionCard0.YkWriteDO(port, 0);
                }
            }

            //被掩码跳过的三路必须按位关断，否则退出后胶可能还在出
            MainData.Output_左下层涂脂开始.WriteOutputOff();
            MainData.Output_左上层涂脂开始.WriteOutputOff();
            MainData.Output_右点胶开始.WriteOutputOff();

            //清缓存，防止线程 Abort 前残余一次 WriteAllOutput 又把旧状态写回硬件
            for (int port = 0; port < Logic.OutputBit.GetLength(0); port++)
            {
                Logic.nOutputPort[port] = 0;
                Logic.nOldOutputPort[port] = 0;
                for (int iobit = 0; iobit <= 7; iobit++)
                {
                    Logic.OutputBit[port, iobit] = Constant.IoOff;
                }
            }
        }
        /// <summary>释放相机：关闭所有已打开的相机（原来只关 CamArry 里的两台，其余十几台没关）</summary>
        private void ReleaseCameras()
        {
            try
            {
                foreach (var cam in MainData.AllCamArry)
                {
                    if (cam != null && cam.m_IsOpen)
                    {
                        cam.CloseCamera();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error("释放相机错误", ex);
            }
        }

        /// <summary>释放扫码枪：先停采集再关设备，和扫码枪页面上的"断开"按钮同一套调用</summary>
        private void ReleaseScanners()
        {
            try
            {
                foreach (var scanner in MainData.ScannerArray)
                {
                    if (scanner == null)
                    {
                        continue;
                    }
                    scanner.StopGrab();
                    scanner.CloseScannerDevice();
                }
            }
            catch (Exception ex)
            {
                _logger.Error("释放扫码枪错误", ex);
            }
        }

        /// <summary>释放测高通讯：A3/A6/B6 三台测头共用一条 TCP，逐个 Close 后底层连接才真正断开</summary>
        private void ReleaseMeasureHigh()
        {
            try
            {
                foreach (var dev in MainData.MeasureHighArry)
                {
                    if (dev != null)
                    {
                        dev.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error("释放测高通讯错误", ex);
            }
        }
        /// <summary>更新设备状态显示</summary>
        private void UpdateMachineStatusDisplays()
        {
            FormMainDisplay.ShowAutoRunData();
            form_SignalShow.ShowStatus();
            ShowMachineStatus();
        }
        /// <summary>更新用户功能权限</summary>
        private void UpdateUserFunctionAccess()
        {
            if (User.UserLevel == (int)User.UserLevelEnum.Operator)
            {
                this.lab_User.Text = "用户：" + "操作员";
            }
            else if (User.UserLevel == (int)User.UserLevelEnum.ProcessEngineer)
            {
                this.lab_User.Text = "用户：" + "工艺工程师";
            }
            else if (User.UserLevel == (int)User.UserLevelEnum.EquipEngineer)
            {
                this.lab_User.Text = "用户：" + "设备工程师";
            }
            else if (User.UserLevel == (int)User.UserLevelEnum.Manager)
            {
                this.lab_User.Text = "用户：" + "管理者";
            }
            this.lab_Product.Text = "产品：" + CPath.ProductName;
            lab_User.BackColor = Color.Linen;
            lab_User.ForeColor = Color.Black;
            lab_User.SymbolColor = Color.White;
            lab_Product.BackColor = Color.Linen;
            lab_Product.ForeColor = Color.Black;
            lab_Product.SymbolColor = Color.White;
            ShowUserFunc();
        }
        public void ShowMachineStatus()
        {
          

            //报警（红灯闪烁）
            if (Logic.MachineRunStep == Logic.MachineStatus.Arm)
            {
                lab_MachineStatus.Text = "报警中";
                lab_MachineStatus.ForeColor = Color.Black;
                lab_MachineStatus.BackColor = Color.Red;
                nTickCount++;
                if (nTickCount >= 3)
                {
                    nTickCount = 0;
                    if (MainData.Output_红灯.Value)
                    {
                        Logic.SetOutPutOff(MainData.Output_红灯);
                        Logic.SetOutPutOff(MainData.Output_蜂鸣器);
                    }
                    else
                    {
                        Logic.SetOutPutOn(MainData.Output_红灯);
                        if (Para_System.b屏蔽蜂鸣器 == false)
                        {
                            Logic.SetOutPutOn(MainData.Output_蜂鸣器);
                        }
                    }
                }
                Logic.SetOutPutOff(MainData.Output_绿灯);
            }
            //自动（自动运行中）
            else if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag && !Logic.MachineStopFlag)
            {
                lab_MachineStatus.Text = "自动运行中";
                lab_MachineStatus.ForeColor = Color.White;
                lab_MachineStatus.BackColor = Color.Green;

                //给出蜂鸣器提示}
                if (AlarmManager.WarnSoft)
                {
                    nTickCount++;
                    if (nTickCount >= 10)
                    {
                        nTickCount = 0;
                        if (MainData.Output_蜂鸣器.Value)
                        {
                            Logic.SetOutPutOff(MainData.Output_蜂鸣器);

                            Logic.SetOutPutOn(MainData.Output_黄灯);
                        }
                        else
                        {
                            if (Para_System.b屏蔽蜂鸣器 == false)
                            {
                                Logic.SetOutPutOn(MainData.Output_蜂鸣器);
                            }
                            Logic.SetOutPutOff(MainData.Output_黄灯);
                        }
                    }
                    
                }
                else
                {
                    Logic.SetOutPutOff(MainData.Output_红灯);
                    Logic.SetOutPutOn(MainData.Output_绿灯);
                    Logic.SetOutPutOff(MainData.Output_黄灯);

                    //Logic.SetOutPutOn(MainData.Output_GLightStrip);
                    //Logic.SetOutPutOff(MainData.Output_YLightStrip);
                    //Logic.SetOutPutOff(MainData.Output_RLightStrip);
                }

            }
            //自动（暂停中）
            else if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && Logic.MachinePauseFlag)
            {
                lab_MachineStatus.Text = "暂停中";
                lab_MachineStatus.ForeColor = Color.Black;
                lab_MachineStatus.BackColor = Color.Yellow;
                Logic.SetOutPutOff(MainData.Output_绿灯);
                Logic.SetOutPutOn(MainData.Output_黄灯);
                Logic.SetOutPutOff(MainData.Output_红灯);

                //Logic.SetOutPutOff(MainData.Output_GLightStrip);
                //Logic.SetOutPutOn(MainData.Output_YLightStrip);
                //Logic.SetOutPutOff(MainData.Output_RLightStrip);

            }
            //自动（结束生产中）
            else if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && Logic.MachineStopFlag && !Logic.MachinePauseFlag)
            {
                lab_MachineStatus.Text = "清料中";
                lab_MachineStatus.ForeColor = Color.Yellow;
                lab_MachineStatus.BackColor = Color.Green;

                Logic.SetOutPutOn(MainData.Output_绿灯);
               // Logic.SetOutPutOff(MainData.Output_黄灯);
               // Logic.SetOutPutOff(MainData.Output_红灯);

                //Logic.SetOutPutOn(MainData.Output_GLightStrip);
                //Logic.SetOutPutOff(MainData.Output_YLightStrip);
                //Logic.SetOutPutOff(MainData.Output_RLightStrip);
            }
            //回零（3个灯闪烁）
            else if (Logic.MachineRunStep == Logic.MachineStatus.Homing )
            {
                lab_MachineStatus.Text = "整机复位中";
                lab_MachineStatus.ForeColor = Color.White;
                lab_MachineStatus.BackColor = Color.DarkGreen;

                nTickCount++;
                if (nTickCount <= 5)
                {

                    Logic.SetOutPutOn(MainData.Output_红灯);
                    Logic.SetOutPutOn(MainData.Output_黄灯);
                    Logic.SetOutPutOn(MainData.Output_绿灯);
                }
                else if (nTickCount <= 10)
                {
                    Logic.SetOutPutOff(MainData.Output_绿灯);
                    Logic.SetOutPutOff(MainData.Output_红灯);
                    Logic.SetOutPutOff(MainData.Output_黄灯);
                    btnHome.BackColor = Color.Bisque;
                }
                else
                {
                    nTickCount = 0;
                }
            }
            else if (Logic.MachineRunStep == Logic.MachineStatus.Homing)
            {
                lab_MachineStatus.Text = "复位暂停中";
                lab_MachineStatus.ForeColor = Color.White;
                lab_MachineStatus.BackColor = Color.Red;

                Logic.SetOutPutOff(MainData.Output_绿灯);
                Logic.SetOutPutOff(MainData.Output_黄灯);
                Logic.SetOutPutOn(MainData.Output_红灯);

                //Logic.SetOutPutOff(MainData.Output_GLightStrip);
                //Logic.SetOutPutOff(MainData.Output_YLightStrip);
                //Logic.SetOutPutOn(MainData.Output_RLightStrip);
            }
            //待复位（红灯常亮）
            else if (Logic.MachineRunStep == Logic.MachineStatus.WaitHome)
            {
                lab_MachineStatus.Text = "待复位";
                lab_MachineStatus.ForeColor = Color.White;
                lab_MachineStatus.BackColor = Color.Red;

                Logic.SetOutPutOff(MainData.Output_绿灯);
                Logic.SetOutPutOff(MainData.Output_黄灯);
                Logic.SetOutPutOn(MainData.Output_红灯);

                //Logic.SetOutPutOff(MainData.Output_GLightStrip);
                //Logic.SetOutPutOff(MainData.Output_YLightStrip);
                //Logic.SetOutPutOn(MainData.Output_RLightStrip);

            }
            //待料（绿灯闪烁）
            else if (Logic.MachineRunStep == Logic.MachineStatus.Standby)
            {
                lab_MachineStatus.Text = "待料中";
                lab_MachineStatus.ForeColor = Color.White;
                lab_MachineStatus.BackColor = Color.Green;
           
                Logic.SetOutPutOff(MainData.Output_黄灯);
                Logic.SetOutPutOff(MainData.Output_红灯);

                //Logic.SetOutPutOff(MainData.Output_YLightStrip);
                //Logic.SetOutPutOff(MainData.Output_RLightStrip);
                nTickCount++;
                if (nTickCount >= 5)
                {
                    nTickCount = 0;
                    if (Logic.Card0DoBit[MainData.Output_绿灯.m_byteIndex, MainData.Output_绿灯.m_bitOffset] == Constant.IoOn)
                    {
                        Logic.SetOutPutOff(MainData.Output_绿灯);
                        //Logic.SetOutPutOff(MainData.Output_GLightStrip);
                    }
                    else
                    {
                        Logic.SetOutPutOn(MainData.Output_绿灯);
                        //Logic.SetOutPutOn(MainData.Output_GLightStrip);
                    }
                }
            }
        }
        //===== 2026-12-19 修改：状态条配色统一改成「实心色块 + 高对比文字」，更容易看出状态 =====
        //  原来「正常」只把文字改成纯绿 (0,128,0)，压在深蓝状态条底色上几乎看不出来；
        //  部分/警告用的 DarkOrange 在深底上也不够扎眼。现在统一成三档实心色块：
        //  正常 = 绿底白字、部分/警告 = 黄底黑字、异常 = 红底白字，扫一眼就知道是哪一项不对。
        private static readonly Color STATUS_BG_OK = Color.FromArgb(0, 166, 90);      // 正常：绿底
        private static readonly Color STATUS_BG_WARN = Color.FromArgb(255, 193, 7);   // 部分/警告：黄底
        private static readonly Color STATUS_BG_ERR = Color.FromArgb(211, 47, 47);    // 异常：红底
        private static readonly Color STATUS_FG_OK = Color.White;                     // 绿底配白字
        private static readonly Color STATUS_FG_WARN = Color.Black;                   // 黄底上白字看不清，必须用黑字
        private static readonly Color STATUS_FG_ERR = Color.White;                    // 红底配白字
        private static readonly Color STATUS_SYMBOL_OK = Color.FromArgb(0, 230, 118); // 图标正常：亮绿（深蓝底上比 Color.Green 醒目）
        private static readonly Color STATUS_SYMBOL_ERR = Color.FromArgb(255, 82, 82); // 图标异常：亮红

        /// <summary>状态条单个标签上色：nState 0=正常（绿底白字） 1=部分/警告（黄底黑字） 2=异常（红底白字）</summary>
        private static void SetStatusChip(LabelItem item, int nState)
        {
            if (item == null) return;
            switch (nState)
            {
                case 0:
                    item.BackColor = STATUS_BG_OK;
                    item.ForeColor = STATUS_FG_OK;
                    break;
                case 1:
                    item.BackColor = STATUS_BG_WARN;
                    item.ForeColor = STATUS_FG_WARN;
                    break;
                default:
                    item.BackColor = STATUS_BG_ERR;
                    item.ForeColor = STATUS_FG_ERR;
                    break;
            }
        }

        /// <summary>更新硬件状态显示</summary>
        private void UpdateHardwareStatus()
        {

            //===== 2026-12-19 修改：相机/总线图标改用亮绿、亮红，深蓝底上更醒目（旧代码保留在下面注释里）=====
            //labLensUpCam.SymbolColor = MainData.CheckAllCamIsOpen() ? Color.Green : Color.Red;
            labLensUpCam.SymbolColor = MainData.CheckAllCamIsOpen() ? STATUS_SYMBOL_OK : STATUS_SYMBOL_ERR;
            //===== 2026-12-19 新增：鼠标停在「上相机」上时，提示里列出具体是哪几台相机没连上 =====
            UpdateCameraConnectTooltip();
            //labLensDownCam.SymbolColor = MainData.DownCam.m_IsOpen ? Color.Green : Color.Red;
            //labMotionConnect.SymbolColor = MainData.MotionCard0.m_bInitOK ? Color.Green : Color.Red;
            labMotionConnect.SymbolColor = MainData.MotionCard0.m_bInitOK ? STATUS_SYMBOL_OK : STATUS_SYMBOL_ERR;

            UpdateScannerStatus();
            UpdateHighMeasureStatus();
            UpdateStationSafeStatus();
            //===== 2026-12-18 新增：刷新「左搬运可移动 / 右搬运可移动」两个状态灯 =====
            UpdateCarryMoveStatus();
            //===== 2026-12-19 新增：刷新状态条上的测高实时值（A3/A6/B6）；只读后台采集线程的缓存，界面线程不碰通讯 =====
            UpdateHighMeasureValue();

            // 主气压：掉了以后气缸的"原点感应"可能只是没气造成的假象，转盘联锁会直接禁止转动
            bool bAirOk = MainData.Input_主压力OK检知.Value;
            //===== 2026-12-19 修改：气压正常也改成绿底白字色块，不再只变绿字（旧代码保留在下面注释里）=====
            //labAirPress.BackColor = bAirOk ? Color.Empty : Color.Red;
            //labAirPress.ForeColor = bAirOk ? Color.Green : Color.White;
            SetStatusChip(labAirPress, bAirOk ? 0 : 2);

        }

        /// <summary>
        /// 扫码枪状态：上料枪 + 下料枪，两把都连上才算全绿。
        /// <para>OpenScanner() 成功会置 m_IsOpen，掉线/未初始化时为 false。</para>
        /// </summary>
        private void UpdateScannerStatus()
        {
            int nOk = 0;
            if (MainData.FeedScanner != null && MainData.FeedScanner.m_IsOpen) nOk++;
            if (MainData.UnFeedScanner != null && MainData.UnFeedScanner.m_IsOpen) nOk++;

            labScanner.Text = $"扫码枪 {nOk}/2";
            //===== 2026-12-19 修改：改用实心色块（2/2 绿底白字、1/2 黄底黑字、0/2 红底白字）（旧代码保留在下面注释里）=====
            //labScanner.ForeColor = (nOk >= 2) ? Color.Green : (nOk == 1 ? Color.DarkOrange : Color.Red);
            SetStatusChip(labScanner, (nOk >= 2) ? 0 : (nOk == 1 ? 1 : 2));
        }

        /// <summary>
        /// 测高（基恩士 IL-030，A3/A6/B6 三台）连接状态。
        /// <para>只读 m_Connected，不在这里发起 Connect —— 连接由 InitialMeasureHighScanner() 负责，
        /// 界面定时器里去连会阻塞 UI 线程几百毫秒。</para>
        /// </summary>
        private void UpdateHighMeasureStatus()
        {
            int nOk = 0;
            int nTotal = MainData.MeasureHighArry.Length;
            for (int i = 0; i < nTotal; i++)
            {
                if (MainData.MeasureHighArry[i] != null && MainData.MeasureHighArry[i].m_Connected) nOk++;
            }

            labHighMeasure.Text = $"测高 {nOk}/{nTotal}";
            //===== 2026-12-19 修改：改用实心色块（全连 绿底白字、部分 黄底黑字、全断 红底白字）（旧代码保留在下面注释里）=====
            //labHighMeasure.ForeColor = (nOk >= nTotal) ? Color.Green : (nOk > 0 ? Color.DarkOrange : Color.Red);
            SetStatusChip(labHighMeasure, (nOk >= nTotal) ? 0 : (nOk > 0 ? 1 : 2));
        }

        /// <summary>
        /// 转盘 13 个工位的"安全位"指示灯：绿底白字=已回安全位，红底白字=该工位有气缸/Z轴没回位，此时转盘不允许转动。
        /// <para>判据直接取 MainProcess.GetStationSafeFlags()（与转盘联锁同一套 CanRotate_*），
        /// 所以"全绿"就等于"联锁放行"，不会出现界面说安全、逻辑却卡住的情况。</para>
        /// </summary>
        private void UpdateStationSafeStatus()
        {
            if (_arrStationSafeLabs == null)
            {
                //顺序必须与 MainProcess.StationSafeNames / GetStationSafeFlags() 一致
                _arrStationSafeLabs = new LabelItem[]
                {
                    labSafeA1, labSafeA3, labSafeA4, labSafeA5, labSafeA6,
                    labSafeB1, labSafeB2, labSafeB4, labSafeB5, labSafeB6, labSafeB7, labSafeB8,
                    labSafeAToB
                };
            }

            bool[] arrSafe = MainProcess.GetStationSafeFlags();
            if (arrSafe == null) return;

            int nCount = Math.Min(arrSafe.Length, _arrStationSafeLabs.Length);
            for (int i = 0; i < nCount; i++)
            {
                LabelItem item = _arrStationSafeLabs[i];
                if (item == null) continue;

                if (arrSafe[i])
                {
                    //===== 2026-12-19 修改：安全由“绿字”改成“绿底白字”色块，深蓝底上一眼能分辨（旧代码保留在下面注释里）=====
                    //item.ForeColor = Color.Green;          //安全：绿字
                    //item.BackColor = Color.Empty;          //空=用状态条默认背景
                    SetStatusChip(item, 0);
                }
                else
                {
                    //===== 2026-12-19 修改：不安全改用统一异常色（红底白字）（旧代码保留在下面注释里）=====
                    //item.ForeColor = Color.White;          //不安全：红底白字，隔着两米也能看见
                    //item.BackColor = Color.Red;
                    SetStatusChip(item, 2);
                }
            }
        }
        //===== 2026-12-18 新增：状态条「左搬运可移动 / 右搬运可移动」两个指示 =====
        //  判据直接取 MainProcess.CanLeftCarryAutoRun / CanRightCarryAutoRun（与逻辑层同一个函数）：
        //  该搬运机构三个吸头 Z 都高于各自安全高度 -> 可移动（可自动运行）；
        //  任一支不够高 -> 不允许自动运行。
        //===== 2026-12-19 修改：可移动由“绿字”改成“绿底白字”色块，不可移动统一红底白字（旧代码保留在下面注释里）=====
        private void UpdateCarryMoveStatus()
        {
            bool bLeftCan = MainProcess.CanLeftCarryAutoRun();
            //labLeftCarryMove.ForeColor = bLeftCan ? Color.Green : Color.White;
            //labLeftCarryMove.BackColor = bLeftCan ? Color.Empty : Color.Red;
            SetStatusChip(labLeftCarryMove, bLeftCan ? 0 : 2);

            bool bRightCan = MainProcess.CanRightCarryAutoRun();
            //labRightCarryMove.ForeColor = bRightCan ? Color.Green : Color.White;
            //labRightCarryMove.BackColor = bRightCan ? Color.Empty : Color.Red;
            SetStatusChip(labRightCarryMove, bRightCan ? 0 : 2);
        }

        //===== 2026-12-19 新增：状态条测高实时值（A3/A6/B6）采集与显示 =====
        //  为什么不在 TimerMain_Tick 里直接读：KeyenceIL030 的读指令是阻塞的（接收超时 1s），
        //  设备掉线时一次读要卡 1~3 秒，放在 200ms 的界面定时器里整个界面都会卡住不动。
        //  所以拆成两段：后台线程每 HIGH_MEASURE_POLL_MS 采一次、拼好文本放缓存；
        //  主定时器只把缓存文本刷到状态条的 labHighMeasureValue 上。

        /// <summary>启动测高实时值采集线程（后台线程，随窗体关闭退出）</summary>
        private void StartHighMeasurePoll()
        {
            if (_threadHighMeasurePoll != null && _threadHighMeasurePoll.IsAlive) return;

            _bHighMeasurePollExit = false;
            _threadHighMeasurePoll = new Thread(HighMeasurePollLoop);
            _threadHighMeasurePoll.IsBackground = true;      //后台线程：进程退出时不用等它
            _threadHighMeasurePoll.Name = "测高实时值采集";
            _threadHighMeasurePoll.Start();
        }

        /// <summary>停止测高实时值采集线程并等待其退出</summary>
        private void StopHighMeasurePoll()
        {
            _bHighMeasurePollExit = true;
            try
            {
                if (_threadHighMeasurePoll != null && _threadHighMeasurePoll.IsAlive)
                {
                    //采集线程单次读最坏要等 1s 接收超时，这里等 2s 足够
                    if (!_threadHighMeasurePoll.Join(2000))
                    {
                        Logger.GetInstance().Error("测高实时值采集线程 2 秒内未退出");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("停止测高实时值采集线程错误", ex);
            }
        }

        /// <summary>后台采集线程主体：每 HIGH_MEASURE_POLL_MS 采一次三个测头，拼好文本放缓存</summary>
        private void HighMeasurePollLoop()
        {
            while (!_bHighMeasurePollExit)
            {
                try
                {
                    _strHighMeasureLiveText = ReadHighMeasureLiveText();
                }
                catch (Exception ex)
                {
                    _strHighMeasureLiveText = HIGH_MEASURE_VALUE_PLACEHOLDER;
                    Logger.GetInstance().Error("测高实时值采集异常", ex);
                }

                //分小段睡，收到退出标志后能马上结束（不用等满一个周期）
                int nSlices = Math.Max(1, HIGH_MEASURE_POLL_MS / 50);
                for (int i = 0; i < nSlices && !_bHighMeasurePollExit; i++)
                {
                    Thread.Sleep(50);
                }
            }
        }

        /// <summary>
        /// 读一次三个测头的实时值并拼成 "测高值 A3:1.234  A6:1.235  B6:1.236 mm"；
        /// 未连接/读失败返回占位文本（--）。
        /// </summary>
        private string ReadHighMeasureLiveText()
        {
            //三个测头共用一条 TCP 连接，用哪个实例发 M0 都一样（同 MainData.ReadAllHigh 的写法）
            var dev = MainData.A3HighMeasure;
            //===== 2026-12-19 新增说明：未连接时直接返回占位文本，不在这里 Connect =====
            //  在采集线程里发起 Connect 会阻塞几百毫秒到 1 秒，连接由 InitialMeasureHighScanner()
            //  和【通讯设置】页负责；这里只做“已连接才读”，读指令本身在共享连接锁内串行，不会和主逻辑的 ReadHigh 串包。
            if (dev == null || !dev.m_Connected)
            {
                return HIGH_MEASURE_VALUE_PLACEHOLDER;
            }

            double[] arrValues;
            if (!dev.ReadAll(out arrValues) || arrValues == null || arrValues.Length == 0)
            {
                return HIGH_MEASURE_VALUE_PLACEHOLDER;
            }

            //M0 的值按 ID 顺序返回：第 i 个值 = ID(i+1)。按各工位实际绑定的传感器 ID 去取，
            //这样在【通讯设置】页改过 ID 也不会显示错位（和 Form_CommSetting 手动读值的映射规则一致）。
            string[] arrParts = new string[MainData.MeasureHighArry.Length];
            bool bAnyOk = false;
            for (int i = 0; i < arrParts.Length; i++)
            {
                string strName = (i < HighMeasureShortNames.Length) ? HighMeasureShortNames[i] : ("#" + i);
                int nId = (MainData.MeasureHighArry[i] != null) ? MainData.MeasureHighArry[i].m_SensorId : 0;
                if (nId >= 1 && nId <= arrValues.Length)
                {
                    arrParts[i] = strName + ":" + arrValues[nId - 1].ToString("0.000");
                    bAnyOk = true;
                }
                else
                {
                    arrParts[i] = strName + ":--";
                }
            }
            if (!bAnyOk)
            {
                return HIGH_MEASURE_VALUE_PLACEHOLDER;
            }
            return "测高值 " + string.Join("  ", arrParts) + " mm";
        }

        /// <summary>主定时器里调用：把后台采集线程缓存的测高实时值刷到状态条标签 labHighMeasureValue 上</summary>
        private void UpdateHighMeasureValue()
        {
            if (labHighMeasureValue == null) return;

            string strText = _strHighMeasureLiveText;
            //文本没变就不赋值，避免每 200ms 触发一次状态条重绘
            if (labHighMeasureValue.Text != strText)
            {
                labHighMeasureValue.Text = strText;
            }
        }

        //===== 2026-12-19 新增：状态条「上相机」鼠标悬停提示 —— 列出具体哪几台相机没连上 =====
        //  判据与图标同源：MainData.AllCamArry[i].m_IsOpen（CheckAllCamIsOpen 用的也是这个字段），
        //  所以“图标红着”时这里一定列得出名字，不会出现图标红但提示说全连上了的矛盾。
        //  相机名字优先取数据库备注 m_camRemarks（相机页签上显示的中文名），为空时退回 CamDBName
        //  （ATrayUpCam 这种英文名），两个都空才用“相机N”，保证任何情况下都认得出是哪一台。
        private void UpdateCameraConnectTooltip()
        {
            if (labLensUpCam == null) return;

            var arrCams = MainData.AllCamArry;
            int nTotal = (arrCams == null) ? 0 : arrCams.Length;
            int nOk = 0;
            var listFail = new List<string>();

            for (int i = 0; i < nTotal; i++)
            {
                var cam = arrCams[i];
                if (cam == null) continue;

                if (cam.m_IsOpen)
                {
                    nOk++;
                    continue;
                }

                string strName = !string.IsNullOrEmpty(cam.m_camRemarks) ? cam.m_camRemarks : cam.CamDBName;
                if (string.IsNullOrEmpty(strName))
                {
                    strName = "相机" + (i + 1);
                }
                listFail.Add(strName);
            }

            string strTip;
            if (listFail.Count == 0)
            {
                strTip = $"相机连接 {nOk}/{nTotal}：全部已连接";
            }
            else
            {
                strTip = $"相机连接 {nOk}/{nTotal}，未连接({listFail.Count}台)：{string.Join("、", listFail.ToArray())}";
            }

            //文本没变就不重设，避免每 200ms 重建一次提示框
            if (_strCamConnectTipCache != strTip)
            {
                _strCamConnectTipCache = strTip;
                labLensUpCam.Tooltip = strTip;
            }
        }

        /// <summary>处理报警与警告</summary>
        private void HandleAlarmsAndWarnings()
        {
            ShowLowArm();  // 低等级报警
            ShowHighArm(); // 高等级报警
            ShowAllAlarmOrWarn();
        }
        /// <summary>处理定时数据保存与过期文件清理</summary>
        private void HandleScheduledDataSaving()
        {
            // 白班结束更新数据(下午6点)
            if (IsTargetTime(Para_System.n早班开始时间) && !Global.b保存生产数据Lock)
            {
                Global.b保存生产数据Lock = true;
                ExecuteScheduledTasks();
            }
            // 晚班结束更新数据(早上6点)
            else if (IsTargetTime(Para_System.n晚班开始时间) && !Global.b保存生产数据Lock)
            {
                Global.b保存生产数据Lock = true;
                ExecuteScheduledTasks();
            }
            // 解锁标志
            else if (DateTime.Now.Minute == 1 && Global.b保存生产数据Lock)
            {
                Global.b保存生产数据Lock = false;
            }
        }
        /// <summary>检查是否到达目标时间</summary>
        private bool IsTargetTime(int targetHour)
        {
            return DateTime.Now.Hour == targetHour &&
                   DateTime.Now.Minute == 0 &&
                   DateTime.Now.Second == 1;
        }
        /// <summary>执行定时任务(保存数据+清理过期文件)</summary>
        private void ExecuteScheduledTasks()
        {
           
            // Global.Save每天的生产数据();

            MainData.ProductOpe.SaveEveryDayProData();
            Clear过期文件();
            Clear过期图像();
        }
        /// <summary>更新空跑模式显示</summary>
        private void UpdateSimulationModeDisplay()
        {
            lab_空跑模式.Visible = true;
            lab_空跑模式.BackColor = Para_System.bSimulaiton ? Color.Green : Color.White;
           
        }
        #endregion

        #region 标定窗口初始化

        private void initCallbForm()
        {
            _formRotate = new Form_RotateCenter();

            _formNPoint = new Form_NPoint();

            _formCamScale = new Form_CamScale();

            InitialParaForm(tabContPnl_旋转中心, _formRotate, 0, 0);
            InitialParaForm(tabContPnl_NPontCam, _formNPoint, 0, 0);
            InitialParaForm(tabContPnl_像素比例, _formCamScale, 0, 0);
            //上下料上下相机关系Form

            _AformUpDownRelate = new Form_UpDownRelation(MainData.ATrayUpDonwPara, MainData.AUpDownConfig);
            _BformUpDownRelate = new Form_UpDownRelation(MainData.BTrayUpDonwPara, MainData.BUpDownConfig);

            InitialParaForm(TabContPnl_AUpDownRelate1, _AformUpDownRelate, 0, 0);
            InitialParaForm(TabContPnl_BUpDownRelate2, _BformUpDownRelate, 0, 0);

            //取放料示教育
            _form_PickPutTeach = new Form_PickPutTeachPara();
            InitialParaForm(TabContPnl_PickPutTeach, _form_PickPutTeach, 0, 0);

            _form_G2UpDownRelation_Ex = new Form_UpDownRelation_Ex(MainData.AG2AttachUpDonwPara, 1);
            _form_CapUpDownRelation_Ex = new Form_UpDownRelation_Ex(MainData.BCapAttachUpDonwPara, 2);

            InitialParaForm(TabContPnl_LeftG2UpDown, _form_G2UpDownRelation_Ex, 0, 0);
            InitialParaForm(TabContPnl_RightCapUpDown, _form_CapUpDownRelation_Ex, 0, 0);


            _form_SemiAutomatic = new Form_SemiAutomatic();
            InitialParaForm(TabContPnl_手动操作, _form_SemiAutomatic, 0, 0);
            //点胶示教Form
            _FormA3DispensTeach = new Form_DispensTeach(MainData.A3DispenseTeach,MainData.AEndCapDispenCamCamDeal);
            _FormA6DispensTeach = new Form_DispensTeach(MainData.A6DispenseTeach, MainData.AG2DispnesCamDeal);
            _FormB6DispensTeach = new Form_DispensTeach(MainData.B6DispenseTeach, MainData.BDispenseCamDeal);

  
            _FormA3DispensTeach.BindAxis(MainData.A3AxisArry, MainData.LeftDownGreaseX, MainData.LeftDownGreaseY, MainData.LeftDownGreaseZ);
            _FormA6DispensTeach.BindAxis(MainData.A6AxisArry, MainData.LeftUpGreaseX, MainData.LeftUpGreaseY, MainData.LeftUpGreaseZ);
            _FormB6DispensTeach.BindAxis(MainData.B6AxisArry, MainData.RightGlueX, MainData.RightGlueY, MainData.RightGlueZ);


            InitialParaForm(TabContPnl_A3DispneTeach, _FormA3DispensTeach, 0, 0);
            InitialParaForm(TabContPnl_A6DispneTeach, _FormA6DispensTeach, 0, 0);
            InitialParaForm(TabContPnl_B6DispneTeach, _FormB6DispensTeach, 0, 0);

        }



        #endregion





        #region 相机与子窗体初始化
        /// <summary>相机页:设计器里的页面板 + 该页绑定的相机算法包</summary>
        private class CamPage
        {
            public readonly DevComponents.DotNetBar.TabControlPanel Pnl;
            public readonly CamDeal Deal;
            public CamPage(DevComponents.DotNetBar.TabControlPanel pnl, CamDeal deal) { Pnl = pnl; Deal = deal; }
        }

        /// <summary>
        /// 初始化相机窗口:三大类(A转盘 / B转盘 / 左右上下料)和"一台相机一个页签"都在 Form_Main.Designer.cs 里排好了,
        /// 这里只把"页面板 -> 该相机算法包"对上,并按需装载参数界面(切到该页才 new)
        /// </summary>
        private void InitCameraForms()
        {
            try
            {
                _form_Sacanner = new Form_CamHkScanner(MainData.ScannerArray);
                InitialParaForm(tab_HKScanner, _form_Sacanner, 0, 0);

                //左右上下料 (4台)
                BindCameraGroup(tabCamCtl_Feed, new CamPage[]
                {
                    new CamPage(tabCamPnl_ATrayUp,   MainData.ATrayUpCamDeal),
                    new CamPage(tabCamPnl_ATrayDown, MainData.ATrayDonwCamDeal),
                    new CamPage(tabCamPnl_BTrayUp,   MainData.BTrayUpCamDeal),
                    new CamPage(tabCamPnl_BTrayDown, MainData.BTrayDonwCamDeal),
                });

                //A转盘 (6台)
                BindCameraGroup(tabCamCtl_A, new CamPage[]
                {
                    new CamPage(tabCamPnl_AEndCapDispen,  MainData.AEndCapDispenCamCamDeal),
                    new CamPage(tabCamPnl_ABallFeedCheck, MainData.ABallFeedCheckCamDeal),
                    new CamPage(tabCamPnl_ABallPutCheck,  MainData.ABallPutCheckCamDeal),
                    new CamPage(tabCamPnl_AG2PutUp,       MainData.AG2PutUpCamDeal),
                    new CamPage(tabCamPnl_AG2PutDown,     MainData.AG2PutDownCamDeal),
                    new CamPage(tabCamPnl_AG2Dispense,    MainData.AG2DispnesCamDeal),
                });

                //B转盘 (6台)
                BindCameraGroup(tabCamCtl_B, new CamPage[]
                {
                    new CamPage(tabCamPnl_BBallFeedCheck, MainData.BBallFeedCheckCamDeal),
                    new CamPage(tabCamPnl_BBallPutCheck,  MainData.BBallPutCheckCamDeal),
                    new CamPage(tabCamPnl_BTopCapUp,      MainData.BTopCapUpCamDeal),
                    new CamPage(tabCamPnl_BTopCapDown,    MainData.BTopCapDownCamDeal),
                    new CamPage(tabCamPnl_BDispense,      MainData.BDispenseCamDeal),
                    new CamPage(tabCamPnl_BCrueInspect,   MainData.BCrueInspectCamDeal),
                });

                tabControl_Camera.SelectedTabIndex = 0;
            }
            catch (Exception ex)
            {
                _logger.Error("初始化相机窗口报错", ex);
                ShowMessage(ex.ToString());
            }
        }

        /// <summary>登记一组相机的"页面板 -> 算法包",并挂上切页事件(切到某页才建该页界面)</summary>
        private void BindCameraGroup(DevComponents.DotNetBar.TabControl ctl, CamPage[] pages)
        {
            if (ctl == null || pages == null) return;

            foreach (CamPage page in pages)
            {
                if (page == null || page.Pnl == null || page.Deal == null) continue;
                _camDealOfPage[page.Pnl] = page.Deal;
            }

            ctl.SelectedTabChanged += (s, e) => EnsureCamForm(ctl.SelectedTab);
            if (pages.Length > 0) EnsureCamForm(pages[0].Pnl);   //首屏:直接按面板装第一页,不依赖 SelectedTab 是否已赋值
        }

        /// <summary>该页还没有界面时就地建一个参数界面嵌进去(每个页签只建一次)</summary>
        private void EnsureCamForm(DevComponents.DotNetBar.TabItem item)
        {
            if (item == null) return;
            EnsureCamForm(item.AttachedControl as DevComponents.DotNetBar.TabControlPanel);
        }

        /// <summary>按页面板装界面:一个面板对应一台相机,只建一次</summary>
        private void EnsureCamForm(DevComponents.DotNetBar.TabControlPanel pnl)
        {
            if (pnl == null) return;

            CamDeal deal;
            if (!_camDealOfPage.TryGetValue(pnl, out deal) || deal == null) return;
            if (pnl.Controls.Count > 0) return;              //已建过

            try
            {
                Form form = CreateCamForm(deal);
                form.TopLevel = false;                       //Form 默认是顶级窗口,关掉才能嵌进面板
                form.FormBorderStyle = FormBorderStyle.None;
                form.Dock = DockStyle.Fill;
                pnl.Controls.Add(form);
                form.Show();
                _camForms.Add(form);
            }
            catch (Exception ex)
            {
                _logger.Error($"{pnl.Name} 相机界面创建失败", ex);
            }
        }

        /// <summary>
        /// 按相机算法实例的运行时类型选参数界面(6 个算法类对应 6 个界面):
        /// 界面里是 `CurVisionToolCol as DealXxxAlgo`,类型对不上会静默不加载,所以必须按类型分派。
        /// </summary>
        private Form CreateCamForm(CamDeal deal)
        {
            if (deal == null || deal.ToolList == null || deal.ToolList.Count == 0)
                return new Form_PosCam(deal);                                            //无算法时给个空界面,便于查问题

            var tool0 = deal.ToolList[0];
            //if (tool0 is DealBallFeedAlgo) return new Form_PosCam(deal);            //珠子上料检测
            if (tool0 is DealBallAlgo) return new Form_BallCam(deal);                    //珠子装配检测
            if (tool0 is DealGlauAlgo) return new Form_GlauCam(deal);                    //涂脂(引导+检测)
            if (tool0 is DealDispenseCheckAlgo) return new Form_DispenseCheckCam(deal);  //点胶检测
            //if (tool0 is DealDispenseAlgo) return new Form_PosCam(deal);            //点胶引导
            return new Form_PosCam(deal);                                                //定位(默认)
        }

        /// <summary>初始化自动运行窗口</summary>
    

        #endregion

        #region 文件清理方法
        /// <summary>清除过期文件(日志、生产数据等)</summary>
        public void Clear过期文件()
        {
            try
            {
                // 清理运行日志
               // LogOperate.DeleteFile(Path.Combine(Para_System.strPath_保存日志路径, "运行日志"), Para_System.n数据保存时间);

                LogOperate.DeleteFolder(Path.Combine(Para_System.strPath_保存日志路径, "运行日志"), Para_System.n数据保存时间);

                // 清理报警日志
                LogOperate.DeleteFile(Path.Combine(Para_System.strPath_保存日志路径, "报警日志"), Para_System.n数据保存时间);

                // 清理生产数据
                LogOperate.DeleteFile(Path.Combine(Para_System.strPath_保存日志路径, "生产数据"), Para_System.n数据保存时间);

                // 清理数据库记录
                _formAlarmQuery?.Delete删除n天前的数据(Para_System.n数据保存时间);
                _formModifyRecord?.Delete删除n天前的数据(Para_System.n数据保存时间);
                _formOperationRecord?.Delete删除n天前的数据(Para_System.n数据保存时间);
                formPhotoData?.ExcuetAndDelateDayData();

               
                UpdateAutoRunLog($"删除 {Para_System.n数据保存时间} 天前的文件成功");
            }
            catch (Exception ex)
            {
                _logger.Error("删除过期文件出错", ex);
            }
        }

        /// <summary>清除过期图像文件</summary>
        public void Clear过期图像()
        {
            try
            {
                // 清理NG图像
                LogOperate.DeleteFolder(Para_System.strPath_保存NG图像路径, Para_System.n图片保存时间);

                // 清理普通图像
                LogOperate.DeleteFolder(Para_System.strPath_保存图像路径, Para_System.n图片保存时间);

                UpdateAutoRunLog($"删除 {Para_System.n图片保存时间} 天前的图像成功");
            }
            catch (Exception ex)
            {
                _logger.Error("删除过期图像出错", ex);
            }
        }
        #endregion

        #region 消息显示方法

        public void ShowMessage(string strMessage, int type = 0)
        {
            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new ShowMessageDelegate(ShowMessage), new object[] { strMessage, type });
                    return;
                }
                if (type == 0)
                {
                    //在指定窗口(this)的前面显示消息框。 该消息框显示消息、标题栏标题和按钮，并且返回结果。
                    //指定了Win32Window以后，就不能添加 MessageBoxOptions.ServiceNotification了
                    MessageBox.Show(this, strMessage, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1/*, MessageBoxOptions.ServiceNotification*/);
                }
                else if (type == 1)
                {
                    MessageBox.Show(this, strMessage, "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1/*, MessageBoxOptions.ServiceNotification*/);
                }
                else if (type == 2)
                {
                    MessageBox.Show(this, strMessage, "提示", MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1/*, MessageBoxOptions.ServiceNotification*/);
                }
            }
            catch (Exception ex)
            {
                _logger.Error("显示信息报错", ex);
            }
        }
        /// <summary>显示前置消息框(置顶)</summary>
        public void ShowMessageFront(string strMessage, int type = 0)
        {
            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new ShowMessageDelegate(ShowMessageFront), new object[] { strMessage, type });
                    return;
                }
                if (type == 0)
                {
                    MessageBox.Show(this, strMessage, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                }
                else if (type == 1)
                {
                    MessageBox.Show(this, strMessage, "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                }
                else if (type == 2)
                {
                    MessageBox.Show(this, strMessage, "提示", MessageBoxButtons.AbortRetryIgnore, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                }
            }
            catch (Exception ex)
            {
                _logger.Error("显示前置消息框失败", ex);
            }
        }

        #endregion
       
        #region 未重构的原有方法(保持功能)
        public void UpdateArmBox(string armMessage)
        {
            //FormMainDisplay.ShowAlarm(armMessage);
        }

        public void UpdateArmListView(List<AlarmInfo> armMessageList)
        {
            this.ShowAlarmList(armMessageList);
        }

        #endregion

        #region  =========== 初始化 子界面控件 ===========
     
        private void InitAutoRunForm()
        {
            form_Auto_BarryShow = new Form_Auto_BarryTray();
            form_Auto_AImageShow = new Form_Auto_StationImageShow();
            form_Auto_BImageShow = new Form_Auto_BStationImageShow();
            form_Auto_TrayImageShow = new Form_Auto_TrayImageShow();

            InitialParaForm(tabControlPanel_主界面, FormMainDisplay, 0, 0);
            InitialParaForm(TabContPnl_设备状态, form_SignalShow, 0, 0);

            InitialParaForm(TabContPnl_BarryTray, form_Auto_BarryShow, 0, 0);

            InitialParaForm(TabContPnl_TrayImageShow, form_Auto_TrayImageShow, 0, 0);
            InitialParaForm(TabContPnl_AImageShow, form_Auto_AImageShow, 0, 0);
            InitialParaForm(TabContPnl_BImageShow, form_Auto_BImageShow, 0, 0);
            
        }

        public void InitAxisParaForm()
        {
            form_AixsPara = new Control_AxisPara();

            InitialParaForm(MainTabContPnl_AxisParaSet, form_AixsPara, 0, 0);

            MainTabContPnl_AxisParaSet.Controls.Clear();
            MainTabContPnl_AxisParaSet.Controls.Add(form_AixsPara);
            form_AixsPara.Location = new Point(0, 0);
            form_AixsPara.Show();

            _formAxisControl1 = new Form_AxisControl();
            _formAxisControl1.TopLevel = false;
            panel1_CamAxis.Controls.Clear();
            panel1_CamAxis.Controls.Add(_formAxisControl1);
            _formAxisControl1.Location = new Point(1, 1);
            _formAxisControl1.Show();



            _formAxisControlCalb = new Form_AxisControl();
            _formAxisControlCalb.TopLevel = false;
            panel_calb.Controls.Clear();
            panel_calb.Controls.Add(_formAxisControlCalb);
            _formAxisControlCalb.Location = new Point(1, 1);
            _formAxisControlCalb.Show();

            



            _formAxisControlMaichie = new Form_AxisControl();
            _formAxisControlMaichie.TopLevel = false;
            panel1_MaichineAxis.Controls.Clear();
            panel1_MaichineAxis.Controls.Add(_formAxisControlMaichie);
            _formAxisControlMaichie.Location = new Point(1, 1);
            _formAxisControlMaichie.Show();

            _formControlCyl = new Control_Cyl();

            InitialParaForm(Tab_CylCtrl, _formControlCyl, 0, 0);
            Tab_CylCtrl.Controls.Clear();
            Tab_CylCtrl.Controls.Add(_formControlCyl);
            _formControlCyl.Location = new Point(0, 0);
            _formControlCyl.Show();
        }

        public void InitPositionParaForm()
        {
            _formTrayPara = new Form_Tray盘参数();
            InitialParaForm(TabContPnl_TrayPara, _formTrayPara, 0, 0);

            _formSiloParAll = new Form_SiloParAll(Form_Main.Instance());
            InitialParaForm(TabContPnl_料仓, _formSiloParAll, 0, 0);

            //_formTranslate = new Form_RobotPar(Form_Main.Instance());
            //InitialParaForm(TabContPnl_AStationPara, _formTranslate, 0, 0);

            _formSystemParams = new Form_SystemPara();
            InitialParaForm(TabContPnl_工艺参数, _formSystemParams, 0, 0);

  
            //_form_SemiAutomatic = new Form_SemiAutomatic();
            //InitialParaForm(Tab_CylCtrl, _form_SemiAutomatic, 0, 0); //半自动操作
            //Tab_CylCtrl.Visible = true;

           // _form_ModbusPara = new Form_ModbusPara();
            //InitialParaForm(TabContPnl_ModubusPara, _form_ModbusPara, 0, 0);

            //通讯设置页：测高传感器（基恩士 IL-030）三个工位的 IP/端口/传感器ID + 手动测试
            _formCommSetting = new Form_CommSetting();
            InitialParaForm(TabContPnl_ModubusPara, _formCommSetting, 0, 0);

            //针头清洗/针头对针：机械参数页新增的两个页签，各 3 个子页（A3/A6/B6 三个独立点胶工位）
            _formNeedleClean = new Form_NeedleCleanPara();
            InitialParaForm(tabControlPanel3, _formNeedleClean, 0, 0);

            _formNeedleAlign = new Form_NeedleAlignPara();
            InitialParaForm(tabControlPanel4, _formNeedleAlign, 0, 0);

            //===== 2026-12-19 修改：A3/A6/B6 三个工位页已删除，Form_DispensePara 只剩“坐标系测试”页（原文保留在下一行注释里）=====
            //点胶页：A3/A6/B6 三个工位的点胶参数 + 坐标系测试（挂"点胶测试"页签 tabControlPanel5）  ← 2026-12-19 修改前原文
            //点胶页：坐标系测试
            _formDispense = new Form_DispensePara();
            InitialParaForm(tabControlPanel5, _formDispense, 0, 0);

            // A转盘各工位位置参数：嵌入"机械参数"页 →"A转盘工位参数"标签里的 tabControl3
            InitPickPutPosForms();

            //_form_PickPutTeach =new Form_PickPutTeachPara(Form_Main.Instance()); 
            //InitialParaForm(TabContPnl_PickPutTeach, _form_PickPutTeach, 0, 0);

            //_formUpDownRelate = new Form_UpDownRelation(MainData.UpDonwPara, 1);
            //InitialParaForm(TabContPnl_UpDownRelate, _formUpDownRelate, 0, 0);

        }

        #region A转盘工位参数（取放料位置参数窗口托管）

        /// <summary>
        /// 把 A/B 转盘各工位的参数窗口嵌进"转盘工位参数"页里设计器建好的 13 个面板
        /// （A：tabPage1、tabPage_A3 ~ tabPage_AToB；B：tabPage_B1 ~ tabPage_B8；公共：tabPage_ABCommon），
        /// 与其它参数子窗口一样走 InitialParaForm。
        /// 这些面板是 DevComponents.DotNetBar.TabControlPanel，页签用 TabItem 逐项着色（A 蓝 / B 橙 / 公共 绿，见 Form_Main.Designer）。
        /// </summary>
        private void InitPickPutPosForms()
        {
            if (_pickPutPosForms.Count > 0)
            {
                return;
            }

            try
            {
                EmbedPickPutPosForm(tabPage1, new Form_A1FeedPos());
                EmbedPickPutPosForm(tabPage_A3, new Form_A3GluePos());
                EmbedPickPutPosForm(tabPage_A4, new Form_A4BallPos());
                EmbedPickPutPosForm(tabPage_A5, new Form_A5LensPos());
                EmbedPickPutPosForm(tabPage_A6, new Form_A6GreasePos());
                EmbedPickPutPosForm(tabPage_AToB, new Form_AToBMovePos());
                EmbedPickPutPosForm(tabPage_B1, new Form_B1FeedPos());
                EmbedPickPutPosForm(tabPage_B2, new Form_B2FilpPos());
                EmbedPickPutPosForm(tabPage_B4, new Form_B4BallPos());
                EmbedPickPutPosForm(tabPage_B5, new Form_B5AssemblyPos());
                EmbedPickPutPosForm(tabPage_B6, new Form_B6GreasePos());
                EmbedPickPutPosForm(tabPage_B8, new Form_B8FilpPos());
                // A/B 公共参数（等待位Z / 吸头Z / 固化时间）——原来只有参数对象、没有设置界面
                EmbedPickPutPosForm(tabPage_ABCommon, new Form_ABCommonPara());
            }
            catch (Exception ex)
            {
                UpdateProductLog($"转盘工位参数窗口加载失败：{ex.Message}");
            }
        }

        /// <summary>把工位窗口嵌进对应的 TabPage（与其它参数窗口相同的 InitialParaForm 方式）</summary>
        private void EmbedPickPutPosForm(Control page, Form form)
        {
            InitialParaForm(page, form, 0, 0);
            _pickPutPosForms.Add(form);
        }

        #endregion

        

        public void InitOtherMainForms()
        {
            _formIOControl = new Form_IOControl();
            InitialParaForm(MainTabContPnl_IOSet, _formIOControl, 0, 0);

            _formAlarmQuery = new Form_AlarmQuery();
            InitialParaForm(tabControlPanel_故障信息, _formAlarmQuery, 0, 0);
    
            _formModifyRecord = new Form_ModifyRecord();
            InitialParaForm(MainTabContPnl_数据修改, _formModifyRecord, 0, 0);
     
            _formOperationRecord = new Form_OperateRecond();
            InitialParaForm(MainTabContPnl_操作记录, _formOperationRecord, 0, 0);

        }

        // 通用方法：将 Control（包括 Form、UserControl）添加到容器并显示
        public static void InitialParaForm<T>(Control container, T control, int x = 0, int y = 0)
            where T : Control, new() // 约束：必须是 Control 派生类，且有默认构造函数
        {
            try
            {
                if (container == null)
                    return;
                // 清空容器（可选，根据需求）
                container.Controls.Clear();

                // 处理 Form 特殊属性（如果是 Form，需要设置 TopLevel 为 false 才能嵌入容器）
                if (control is Form form)
                {
                    form.TopLevel = false;                       // 关键：Form 默认为顶级窗口，需关闭才能嵌入其他控件
                    form.FormBorderStyle = FormBorderStyle.None; // 可选：移除边框
                }

                // 通用设置
                control.Parent = container;
                control.Location = new System.Drawing.Point(x, y);
                control.Dock = DockStyle.Fill; // 可选：让控件填充容器
                control.Visible = true;

                // 添加到容器
                container.Controls.Add(control);
            }
            catch (Exception ex)
            {
            }
        }
        #endregion

        public void ShowProductParameter()
        {
            _formSystemParams.ShowParaToUI();
            form_AixsPara.ShowParaToUI();
        }
        private void ShowUserFunc()
        {
            if (User.UserLevel == (int)User.UserLevelEnum.Manager)
            {
                btn_CameraSet.Enabled = true;
                btn_AxisParaSet.Enabled = true;
                btn_StationParaSet.Enabled = true;
                btn_CalbParaSet.Enabled = true;
            }

            if (User.UserLevel == (int)User.UserLevelEnum.ProcessEngineer)
            {
                btn_CameraSet.Enabled = false;
                btn_AxisParaSet.Enabled = false;
                btn_StationParaSet.Enabled = true;
                btn_CalbParaSet.Enabled = false;

            }
            if (User.UserLevel == (int)User.UserLevelEnum.EquipEngineer)
            {
                btn_CameraSet.Enabled = true;
                btn_AxisParaSet.Enabled = true;
                btn_StationParaSet.Enabled = true;
                btn_CalbParaSet.Enabled = true;

            }
            if (User.UserLevel == (int)User.UserLevelEnum.Operator)
            {
                btn_CameraSet.Enabled = false;
                btn_AxisParaSet.Enabled = false;
                btn_StationParaSet.Enabled = false;
                btn_CalbParaSet.Enabled = false;

            }

        }

        [DllImport("User32.dll")]
        private static extern Int32 SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        public const int WM_VSCROLL = 0x0115;//垂直滚动条消息
        public const int SB_LINEDOWN = 1;//向下滚动一行
        public const int SB_PAGEDOWN = 3;//向下滚动一页
        public const int SB_BOTTOM = 7;//滚动到最底部

        //日志：日志记录（保存）
        public void UpdateProductLog2(string ProductLog)
        {
            try
            {
                if (InvokeRequired)
                {
                    UpdateLogDelegate d = new UpdateLogDelegate(UpdateProductLog);
                    this.BeginInvoke(d, new object[] { ProductLog });
                    return;
                }

                Monitor.Enter(this.lbx_AutoRunLog);
                if (lbx_AutoRunLog.Items.Count >= 1000)
                {
                    lbx_AutoRunLog.Items.Clear();
                }
                ProductLog = DateTime.Now.ToString("HH:mm:ss") + ">> " + ProductLog;
                this.lbx_AutoRunLog.Items.Add(ProductLog);
                SendMessage(lbx_AutoRunLog.Handle, WM_VSCROLL, SB_LINEDOWN, 0);  //定位到最下面一行

                string str一级文件夹 = Para_System.strPath_保存日志路径;
                if (Directory.Exists(str一级文件夹) == false)
                {
                    Directory.CreateDirectory(str一级文件夹);
                }
                string str二级文件夹 = Para_System.strPath_保存日志路径 + "\\运行日志";
                if (Directory.Exists(str二级文件夹) == false)
                {
                    Directory.CreateDirectory(str二级文件夹);
                }

                string strFileName = str二级文件夹 + "\\" + DateTime.Now.ToString("yyyyMMddHH") + ".ini";
                if (File.Exists(strFileName) == false)
                {
                    File.Create(strFileName).Dispose();
                }
                LogOperate.WriteLog(strFileName, ProductLog);
                Monitor.Exit(this.lbx_AutoRunLog);
            }
            catch
            {

            }
        }
        public void UpdateProductLog(string ProductLog)
        {
            try
            {
                if (InvokeRequired)
                {
                    UpdateLogDelegate d = new UpdateLogDelegate(UpdateProductLog);
                    this.BeginInvoke(d, new object[] { ProductLog });
                    return;
                }

                //===== 2026-11-27 修改：原 Monitor.Enter/Exit 不是 try...finally 配对，
                //            写盘或建目录一抛异常就永久持锁，之后 UI 线程卡死在 Enter、BeginInvoke 队列无限堆积。
                //            改用 lock 语句（编译器自动生成 finally），旧写法保留在下面注释里 =====
                //Monitor.Enter(this.lbx_AutoRunLog);
                lock (this.lbx_AutoRunLog)
                {
                    if (lbx_AutoRunLog.Items.Count >= 1000)
                    {
                        lbx_AutoRunLog.Items.Clear();
                    }
                    ProductLog = DateTime.Now.ToString("HH:mm:ss") + ">> " + ProductLog;
                    this.lbx_AutoRunLog.Items.Add(ProductLog);
                    SendMessage(lbx_AutoRunLog.Handle, WM_VSCROLL, SB_LINEDOWN, 0);  //定位到最下面一行

                    string str一级文件夹 = Para_System.strPath_保存日志路径;
                    if (Directory.Exists(str一级文件夹) == false)
                    {
                        Directory.CreateDirectory(str一级文件夹);
                    }
                    string str二级文件夹 = Para_System.strPath_保存日志路径 + "\\运行日志";
                    if (Directory.Exists(str二级文件夹) == false)
                    {
                        Directory.CreateDirectory(str二级文件夹);
                    }

                    string strFileName = str二级文件夹 + "\\" + DateTime.Now.ToString("yyyyMMddHH") + ".ini";
                    if (File.Exists(strFileName) == false)
                    {
                        File.Create(strFileName).Dispose();
                    }
                    LogOperate.WriteLog(strFileName, ProductLog);
                }
                //Monitor.Exit(this.lbx_AutoRunLog);
            }
            catch
            {

            }
        }

        //日志：自动运行提示日志（不保存）
        public void UpdateAutoRunLog(string sLog)
        {
            try
            {
                if (this.InvokeRequired)
                {
                    UpdateLogDelegate d = new UpdateLogDelegate(UpdateAutoRunLog);
                    this.BeginInvoke(d, new object[] { sLog });
                    return;
                }
                //===== 2026-11-27 修改：同 UpdateProductLog，Monitor 未与 finally 配对，异常即永久持锁；改用 lock 语句（旧代码保留在下面注释里）=====
                //Monitor.Enter(this.lbx_AutoRunLog);
                lock (this.lbx_AutoRunLog)
                {
                    if (lbx_AutoRunLog.Items.Count >= 1000)
                    {
                        lbx_AutoRunLog.Items.Clear();
                    }
                    string AutoRunLog = DateTime.Now.ToString("HH:mm:ss:") + sLog;
                    this.lbx_AutoRunLog.Items.Add(AutoRunLog);
                    SendMessage(lbx_AutoRunLog.Handle, WM_VSCROLL, SB_LINEDOWN, 0);  //定位到最下面一行
                }
                //Monitor.Exit(this.lbx_AutoRunLog);
            }
            catch { }
        }

        private void lbx_AutoRunLog_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index >= 0)
            {
                e.DrawBackground();
                Brush mybsh = Brushes.Black;
                // 判断是什么类型的标签
                if (lbx_AutoRunLog.Items[e.Index].ToString().Contains("失败") || lbx_AutoRunLog.Items[e.Index].ToString().Contains("失败"))
                {
                    mybsh = Brushes.Red;
                }
                //焦点框
                e.DrawFocusRectangle();
                //文本 
                e.Graphics.DrawString(lbx_AutoRunLog.Items[e.Index].ToString(), e.Font, mybsh, e.Bounds, StringFormat.GenericDefault);
            }
        }

        private void ShowAllAlarmOrWarn()
        {
            // 临时列表存储新报警（避免频繁刷新）
            var newAlarms = new List<AlarmInfo>();
            while (AlarmManager.TryGetAlarm(out var alarm))
            {
                string strlog = $"等级[{alarm.Level}][{alarm.Source}]---{alarm.Message}";
                this._formAlarmQuery.AddAlarmMessage(strlog);
                newAlarms.Add(alarm);
            }
            if (newAlarms.Count > 0)
            {
                this.UpdateArmListView(newAlarms);
            }

        }

        private void ShowLowArm()
        {
            for (int i = 0; i < Alarm.轴未到位报警.Length; i++)
            {
                if (Alarm.轴未到位报警[i])
                {
                    Alarm.轴未到位报警[i] = false;
                    string Alarmstrlog = Alarm.轴未到位报警内容[i];
                    AlarmManager.AddAlarm(Alarmstrlog, level:1, source: "轴自动运行到位检查");
                    Alarm.轴未到位报警内容[i] = "";
                    break;
                }
            }

        }

        private void ShowHighArm()
        {
            string AxisAlarStr = "";

            if (MainData.CheckAxisAlarm(ref AxisAlarStr))
            {
                AlarmManager.AddAlarm(AxisAlarStr, level: 1, source: "轴报警检查");
                this._formAlarmQuery.AddAlarmMessage(AxisAlarStr);
            }
            if (MainData.CheckAxisPLimitAlarm(ref AxisAlarStr))
            {
                AlarmManager.AddAlarm(AxisAlarStr, level: 1, source: "轴正限位检查");
                this._formAlarmQuery.AddAlarmMessage(AxisAlarStr);
            }
            if (MainData.CheckAxisNLimitAlarm(ref AxisAlarStr))
            {
                AlarmManager.AddAlarm(AxisAlarStr, level: 1, source: "轴负限位检查");
                this._formAlarmQuery.AddAlarmMessage(AxisAlarStr);
            }
        }

        public void ChangeBtnColor(ButtonX btn, Color textColor)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new ChangeBtnDelegate(ChangeBtnColor), new object[] { btn, textColor });
                return;
            }
            btn.TextColor = textColor;
        }

        //============== 主Tab切换 =============
        private void SetLocation()
        {
            tabControl_Main.Location = new Point(79, 62);
            pnl_AxisPosShow.Location = new Point(1, 802);
        }

        private void btn_AutoRun_Click(object sender, EventArgs e)
        {
            ResetButtonReset();
            btn_AutoRun.Checked = true;
            tabControl_Main.SelectedTab = MainTabItem_AutoRun;
            SetLocation();
        }

        private void btn_CameraSet_Click(object sender, EventArgs e)
        {
            ResetButtonReset();
            btn_CameraSet.Checked = true;
            tabControl_Main.SelectedTab = MainTabItem_CameraSet;
            SetLocation();
        }

        private void btn_AxisParaSet_Click(object sender, EventArgs e)
        {
            ResetButtonReset();
            btn_AxisParaSet.Checked = true;
            tabControl_Main.SelectedTab = MainTabItem_AxisParaSet;
            SetLocation();
        }

        private void btn_StationParaSet_Click(object sender, EventArgs e)
        {
            ResetButtonReset();
            btn_StationParaSet.Checked = true;
            tabControl_Main.SelectedTab = MainTabItem_PositionSet;
            SetLocation();
        }
        private void btn_CalbParaSet_Click(object sender, EventArgs e)
        {
            ResetButtonReset();
            btn_CalbParaSet.Checked = true;
            tabControl_Main.SelectedTab = MainTabItem_CalbSet;
            SetLocation();
        }
        private void btn_CalbParaSe2_Click(object sender, EventArgs e)
        {
            ResetButtonReset();
            btn_CalbParaSe2.Checked = true;
            tabControl_Main.SelectedTab = MainTabItem_CalbSet2;
            SetLocation();
        }
        private void btn_IOSet_Click(object sender, EventArgs e)
        {
            ResetButtonReset();
            btn_IOSet.Checked = true;
            tabControl_Main.SelectedTab = MainTabItem_IOSet;
            SetLocation();
        }

        private void btn_AlarmQuery_Click(object sender, EventArgs e)
        {
            ResetButtonReset();
            btn_AlarmQuery.Checked = true;
            tabControl_Main.SelectedTab = MainTabItem_Alarm;
            SetLocation();
        }

        private void tabControl_AutoRun_TabMoved(object sender, TabStripTabMovedEventArgs e)
        {
            e.Cancel = true;
        }

        private void tabControl_Camera_TabMoved(object sender, TabStripTabMovedEventArgs e)
        {
            e.Cancel = true;
        }

        private void tabControl1_TabMoved(object sender, TabStripTabMovedEventArgs e)
        {
            e.Cancel = true;
        }

        private void btn_数据修改记录_Click(object sender, EventArgs e)
        {

            ResetButtonReset();
            btn_AutoRun.Checked = false;
            btn_CameraSet.Checked = false;
            btn_AxisParaSet.Checked = false;
            btn_StationParaSet.Checked = false;
            btn_IOSet.Checked = false;
            btn_AlarmQuery.Checked = false;
            btn_数据修改记录.Checked = true;
            btn_设备操作记录.Checked = false;

            tabControl_Main.SelectedTab = MainTabItem_数据修改;
        }

        private void tabItem_料仓_Click(object sender, EventArgs e)
        {
            try
            {

            }
            catch (Exception ex)
            {
                MessageBox.Show("料仓工位 参数显示失败catch");
            }
        }

        private void tabItem_工艺参数_Click(object sender, EventArgs e)
        {
            try
            {
                Form_Main.Instance()._formSystemParams.ShowParaToUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show("系统工艺 参数显示失败catch");
            }
        }

 
        private void btn_设备操作记录_Click(object sender, EventArgs e)
        {
            ResetButtonReset();
            btn_设备操作记录.Checked = true;
            tabControl_Main.SelectedTab = MainTabItem_设备操作记录;
        }

        private void ResetButtonReset()
        {

            btn_AutoRun.Checked = false;
            btn_CameraSet.Checked = false;
            btn_AxisParaSet.Checked = false;
            btn_StationParaSet.Checked = false;
            btn_CalbParaSe2.Checked = false;
            btn_IOSet.Checked = false;
            btn_AlarmQuery.Checked = false;
            btn_数据修改记录.Checked = false;
            btn_设备操作记录.Checked = false;
            btn_CalbParaSet.Checked = false;

        }

        public void AddOperateRecond(string recond)
        {
            _formOperationRecord.AddMessage(recond);
        }

        public void AddModifyRecord<T>(string strDataName, T OldData, T NewData, int WorkStation = 0)
        {
            _formModifyRecord.AddMessage(strDataName, OldData, NewData, WorkStation);
        }

        public void ClearAlarmMessage()
        {
            ClearAlarm();
        }

        public void EnableOpeButton(bool start, bool pause, bool stop, bool home)
        {
            FormMainDisplay.EnableBtn(start,pause,stop,home);
        }

        private void UserLoginButton_Click(object sender, EventArgs e)
        {
            if (_formUserLogin == null || _formUserLogin.IsDisposed)
            {
                _formUserLogin = new UserLoginForm();
                _formUserLogin.BringToFront();
                _formUserLogin.ShowDialog();
            }
            else
            {
                _formUserLogin.BringToFront();
                _formUserLogin.ShowDialog();
            }
        }

        private void OpenFileButton_Click(object sender, EventArgs e)
        {
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun)
            {
                Form_Main.Instance().ShowMessage("提示：设备处于自动运行中，请将设备暂停！");
                return;
            }

            if (_formProduct == null || _formProduct.IsDisposed)
            {
                _formProduct = new Form_Product();

                _formProduct.OpenBT.Enabled = true;
                _formProduct.BringToFront();
                _formProduct.ShowDialog();
            }
            else
            {
                _formProduct.BringToFront();
                _formProduct.ShowDialog();
            }

        }
        private void btn_ClearArm_Click(object sender, EventArgs e)
        {
            Logic.LowArmOfSotfware = false;
            Logic.Input_EmgLock = false;
            Logic.SetOutPutOff(MainData.Output_蜂鸣器);
            ClearAlarm();

            if (Logic.MachineRunStep != Logic.MachineStatus.Arm)
            {
                //EnableBtn(true, true, true, true);
            }
            else if (Logic.MachineRunStep == Logic.MachineStatus.Arm && Logic.MachineLowArmFlag == true)  //机器低级报警 状态
            {
                Logic.MachineLowArmFlag = false;
                //使能按钮
                Logic.MachineRunStep = Logic.MachineStatus.AutoRun;
                Logic.MachinePauseFlag = true;
            }
            else if (Logic.MachineRunStep == Logic.MachineStatus.Arm && Logic.MachineHighArmFlag == true)//机器高等级报警 状态
            {
                Logic.MachineHighArmFlag = false;
                //使能按钮
                Logic.MachineRunStep = Logic.MachineStatus.WaitHome;//机器先进入待复位模式
                Logic.MachinePauseFlag = false;
                Logic.MachineStopFlag = false;
            }
            
        }

     
        /// <summary>
        /// 初始换报警控件ObjectListView
        /// </summary>
        private void InitObjectListView()
        {

            // 1. 基础视图配置（必须）
            _olvAlarms.View = View.Details;   // 显式设置为详情视图（多列模式）
            _olvAlarms.FullRowSelect = false;  // 整行选择，增强可视性
            _olvAlarms.GridLines = false;      // 显示网格线，方便确认列是否存在
            _olvAlarms.HideSelection = false; // 选中项在失去焦点时仍可见
            _olvAlarms.ShowGroups = false;
            // 3. 清除旧列并添加新列（关键：用Columns.Add，而非AllColumns）
            _olvAlarms.Columns.Clear();    // 清除现有显示列
            _olvAlarms.AllColumns.Clear(); // 清除列仓库（可选）
            // 列绑定到新属性
            var timeColumn = new OLVColumn
            {
                Text = "时间",
                AspectName = "FormattedTime", // 绑定格式化后的字符串
                Width = 100
               
            };
    
            timeColumn.Sortable = false;
            timeColumn.ShowTextInHeader = false;
            _olvAlarms.Columns.Add(timeColumn);

          
            var levelColumn = new OLVColumn("级别", "Level") { Width = 20};
            levelColumn.Sortable = false;
            levelColumn.ShowTextInHeader = false;
            _olvAlarms.Columns.Add(levelColumn);

            var sourceColumn = new OLVColumn("来源", "Source") { Width = 120 };
            sourceColumn.Sortable = false;
            sourceColumn.ShowTextInHeader = false;
            _olvAlarms.Columns.Add(sourceColumn);

            var messageColumn = new OLVColumn("内容", "Message") { Width = 300 };
            messageColumn.Sortable = false;
            messageColumn.ShowTextInHeader = false;
            _olvAlarms.Columns.Add(messageColumn);

            // 设置行颜色（根据报警级别）
            // 4. 绑定行样式事件
            _olvAlarms.FormatRow -= OlvAlarms_FormatRow; // 先移除旧事件（避免重复绑定）
            _olvAlarms.FormatRow += OlvAlarms_FormatRow;

        }
        // 处理行格式化事件
        private void OlvAlarms_FormatRow(object sender, FormatRowEventArgs e)
        {
            // 将行数据转换为 AlarmInfo 对象
            var alarm = e.Model as AlarmInfo;
            if (alarm == null) return;

            // 根据报警级别设置行颜色
            switch (alarm.Level)
            {
                case 1:
                    e.Item.ForeColor = Color.Red;
                    // 可选：设置背景色
                    // e.Item.BackColor = Color.LightPink;
                    break;
                case 2:
                    e.Item.ForeColor = Color.Orange;
                    break;
                default:
                    e.Item.ForeColor = Color.Black; // 默认颜色
                    break;
            }
        }
        public void ClearAlarm()
        {
            if (InvokeRequired)
            {
                BeginInvoke(new ClearAlarmDelegate(ClearAlarm), new object[] { });
                return;
            }
            _olvAlarms.Items.Clear();

        }
        //显示报警内容
        public void ShowAlarmList(List<AlarmInfo> newAlarms)
        {
            // 验证数据
            if (newAlarms == null || newAlarms.Count == 0)
            {
                //MessageBox.Show("没有新报警数据");
                return;
            }
            // 确保在UI线程执行（跨线程调用时使用）
            if (_olvAlarms.InvokeRequired)
            {
                _olvAlarms.Invoke(new Action<List<AlarmInfo>>(ShowAlarmList), newAlarms);
                return;
            }

            // 添加数据
            _olvAlarms.AddObjects(newAlarms);

            // 自动滚动到最后一行
            if (_olvAlarms.Items.Count > 0)
            {
                _olvAlarms.EnsureVisible(_olvAlarms.Items.Count - 1);
            }

            // 强制刷新控件
            _olvAlarms.Refresh();
        }

        public void StopOneKeyMoveAllThread()
        {
            _form_SemiAutomatic.StopThread();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            if (!User.CheckUserIsLogin())
            {
                Form_Main.Instance().ShowMessage("请先登录！");
                return;
            }
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)   //管理员 模式下， 如果处于暂停中，可以复位
            {
                Form_Main.Instance().ShowMessage("设备在自动运行中，不能整机复位！");
                return;
            }
            if (Logic.MachineRunStep == Logic.MachineStatus.Homing)
            {
                Form_Main.Instance().ShowMessage("设备正在复位中！");
                return;
            }
            if (Logic.MachineRunStep == Logic.MachineStatus.Arm)
            {
                Form_Main.Instance().ShowMessage("设备报警中，无法复位，请先清除报警！");
                return;
            }
            if (!MainData.CheckAllCamIsOpen())
            {
                Form_Main.Instance().ShowMessage("相机未全部连接，请检查！");
                return;
            }
            if (!MainData.CheckAllAxisIsServe())
            {
                Form_Main.Instance().ShowMessage("轴未全部使能！");
                return;
            }
            if (CPath.ProductName == "")
            {
                Form_Main.Instance().ShowMessage("工程未加载，请打开一个工程!");
                return;
            }
            Logic.HomeOfSotfware = true;

        }


        /// <summary>
        /// 追加带颜色的日志
        /// </summary>
        private void AddLog(string logMsg)
        {
            Logger.GetInstance().Info($"{logMsg}");
        }

        private void Form_Main_FormClosed(object sender, FormClosedEventArgs e)
        {
            // 这句是关键！不管有什么残留线程，直接强制退出
            Environment.Exit(0);
        }

        private void tabControl2_Click(object sender, EventArgs e)
        {

        }

        private void labe_Modle_Click(object sender, EventArgs e)
        {
            Logic.MachineAutoMode = !Logic.MachineAutoMode;
        }
    
        /// <summary>
    }
}

