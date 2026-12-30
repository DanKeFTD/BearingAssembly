using MotionCardDll.YK;
using System;
using System.Drawing;
using System.Threading;              //===== 2026-12-24 二次修改：一键清洗改线程驱动（Thread）=====
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// 针头清洗 —— 参数 / 手动调试页的逻辑（A3、A6、B6 三个工位共用这一份代码、一份版面）。
    ///
    /// ===== 2026-12-24 修改：三页签三套控件 → 一份版面 + 顶部三个按钮切工位 =====
    /// 新版：设计器里只有一份控件（名字不带后缀），宿主是 Form 本身、后缀传空串，
    ///       C&lt;T&gt;() 按 “名字 + ""” 直接命中；顶部按钮切换工位由 Form 调 Bind(station) 重新绑定。
    ///       切工位时先 ReleaseEmbeddedForms() 拆掉旧工位的轴窗/气缸窗，再 ResetRunView() 刷状态区。
    ///
    /// 【2026-12-24 二次修改】
    ///   1) 步骤条严格按 MainProcess.Logic_NeedleClean 的步骤号一格一步（19 格：lblFlow0..lblFlow15、
    ///      lblFlow20、lblFlow50、lblFlow51），格名取 NeedleClean_Define.cs 枚举原话，配色照自动流程信号页；
    ///      （旧原文：同时新增 7 格流程步骤条（lblFlow1..7），跟着 Logic_NeedleClean 的步骤跳转高亮；）
    ///   2) 【一键清洗】改起一条工作线程（ManualCleanWorker）循环调 Logic_NeedleClean（照 Form_SemiAutomatic
    ///      一键流程 flag + Thread 的写法）；当前步骤/信号/耗时/步骤格由线程在步骤或计数变化时 BeginInvoke
    ///      回 UI 刷，不再在 timer1 里推进或刷新流程（timer1 只刷轴坐标、灯、气缸窗）。
    /// 【2026-12-24 修改前原文】下面两段是旧版（三个页签时）的说法，保留备查：
    ///   针头清洗 —— 单个工位的参数 / 手动调试页（A3、A6、B6 三页共用这一份代码）。
    ///   版面全部在 Form_NeedleCleanPara.Designer.cs 的三个页签里（控件名带 _A3/_A6/_B6 后缀，
    ///   与 Form_NeedleAlignPara 同一套摆法），打开窗体设计视图即可看到完整三页界面；本文件只放逻辑。
    ///
    /// 三个页签的差别只有“工位”，所以页面本身不认工位：
    ///   构造时传入「宿主页签 + 名字后缀」，按“名字+后缀”把控件取过来；工位由 Form_NeedleCleanPara 构造时指定。
    /// （2026-12-24 起“宿主页签”就是 Form 本身、“名字后缀”为空串，三个工位由顶部按钮 + Bind 切换）
    ///
    /// ===== 2026-11-26 修改：按现场真实动作重做（原来那套是 Y 往复擦洗）=====
    /// 现场流程：
    ///   ① 打开擦洗气缸 → ② XY 到清洗位 → ③ Z 下降到清洗位 → ④ 气缸闭合夹住针头
    ///   → ⑤ 延时一会儿 → 拔起针头（胶被擦掉）→ ⑥ 气缸打开 → ⑦ 擦洗电机转到 N 个「擦洗信号」→ 结束
    /// 所以界面只留这几个参数：
    ///   位置：清洗 X / Y / Z、安全高度 Z（都有【移动】【取当前】）
    ///   工艺：清洗延时、擦洗信号次数、擦洗电机速度、气缸等待、到位等待、单步超时、每 N 次洗 1 次
    ///         + 三个勾选（气缸带磁性开关 / 气缸开合取反 / 未示教保护）
    /// 旧的「擦洗幅度 Y」「换布面角度 R」「往复次数」「滴落等待」已随流程去掉，控件也不再创建。
    ///
    /// 为什么要 ManualMode：整机停止状态下 Logic.MachineStopFlag 可能为 true（清料残留），
    /// 流程里那一处"整机停止 → 异常收尾"会把手动第一次就掐掉，所以手动时置 ManualMode = true。
    /// </summary>
    public class NeedleCleanPage
    {
        #region ================= 字段 =================

        /// <summary>当前绑定的工位（未 Bind 时是 A3，只用于让本页有一份合法默认值）</summary>
        private NeedleCleanStation _station = NeedleCleanStation.A3;

        private NeedleCleanPara _para;                  // 工艺参数对象（单例，改完立即对流程生效）
        private NeedleCleanStepObj _step;               // 步骤对象（单例，手动/自动共用一份）

        // 手动运行状态
        //===== 2026-12-24 二次修改：一键清洗改线程驱动（照 Form_SemiAutomatic 一键流程：flag + Thread）=====
        //  _manualRunning = 线程循环条件（volatile：UI 线程清掉后工作线程能立刻看到）；
        //  _manualThread  = 工作线程本体（IsBackground）；线程里只调流程 + PostUi 刷界面，不直接碰控件。
        // 旧行：private bool _manualRunning = false;
        private volatile bool _manualRunning = false;
        private Thread _manualThread = null;
        private DateTime _manualStartTime = DateTime.MinValue;

        // 内嵌的公共操作窗口
        private Form_DoublyCylOpe _cylForm;
        private Form_AxisControlDefine _axisForm;

        // 宿主与控件名后缀（由 Form 传入；2026-12-24 起宿主是 Form 本身、后缀传空串，三个工位共用这份逻辑）
        // 【2026-12-24 修改前原文】宿主页签与本页控件名后缀（由 Form 传入，三个工位共用这份逻辑）
        private readonly Control _root;
        private readonly string _suf;

        // 定时器自己建（窗体设计器里不再放 Timer 组件，否则三份会互相打架）
        private Timer timer1 = null;

        // ==== 以下控件由 LoadControls() 按“名字+后缀”从宿主里取（不在本类创建；2026-12-24 起后缀为空串）====
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.GroupBox grpPos;
        private System.Windows.Forms.Label lblPosCleanX;
        private DevComponents.Editors.DoubleInput numCleanX;
        private System.Windows.Forms.Button btnMoveCleanX;
        private System.Windows.Forms.Button btnTakeCleanX;
        private System.Windows.Forms.Label lblPosCleanY;
        private DevComponents.Editors.DoubleInput numCleanY;
        private System.Windows.Forms.Button btnMoveCleanY;
        private System.Windows.Forms.Button btnTakeCleanY;
        private System.Windows.Forms.Label lblPosCleanZ;
        private DevComponents.Editors.DoubleInput numCleanZ;
        private System.Windows.Forms.Button btnMoveCleanZ;
        private System.Windows.Forms.Button btnTakeCleanZ;
        private System.Windows.Forms.Label lblPosSafeZ;
        private DevComponents.Editors.DoubleInput numSafeZ;
        private System.Windows.Forms.Button btnMoveSafeZ;
        private System.Windows.Forms.Button btnTakeSafeZ;
        private System.Windows.Forms.GroupBox grpCraft;
        private System.Windows.Forms.Label lblHoldDelay;
        private DevComponents.Editors.DoubleInput numHoldDelay;
        private System.Windows.Forms.Label lblSignalCount;
        private DevComponents.Editors.IntegerInput numSignalCount;
        private System.Windows.Forms.Label lblMotorSpeed;
        private DevComponents.Editors.DoubleInput numMotorSpeed;
        private System.Windows.Forms.Label lblCylWait;
        private DevComponents.Editors.DoubleInput numCylWait;
        private System.Windows.Forms.Label lblInPosWait;
        private DevComponents.Editors.DoubleInput numInPosWait;
        private System.Windows.Forms.Label lblStepTimeout;
        private DevComponents.Editors.DoubleInput numStepTimeout;
        private System.Windows.Forms.Label lblEveryN;
        private DevComponents.Editors.IntegerInput numEveryN;
        private System.Windows.Forms.Label lblEveryNTip;
        private System.Windows.Forms.CheckBox chkCylSensor;
        private System.Windows.Forms.CheckBox chkCylReverse;
        private System.Windows.Forms.CheckBox chkCheckTaught;
        private System.Windows.Forms.CheckBox chkMotorReverse;   // 2026-11-27 新增：擦洗电机方向
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.GroupBox grpRun;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnAbort;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblStepCap;
        private System.Windows.Forms.Label lblStep;
        private System.Windows.Forms.Label lblLoopCap;
        private System.Windows.Forms.Label lblLoop;
        private System.Windows.Forms.Label lblElapsedCap;
        private System.Windows.Forms.Label lblElapsed;
        private System.Windows.Forms.Label lblResultCap;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblMsgCap;
        private System.Windows.Forms.Label lblMsg;
        private System.Windows.Forms.GroupBox grpStat;
        private System.Windows.Forms.Label lblAxisXCap;
        private System.Windows.Forms.Label lblPosX;
        private System.Windows.Forms.Label lblAxisYCap;
        private System.Windows.Forms.Label lblPosY;
        private System.Windows.Forms.Label lblAxisZCap;
        private System.Windows.Forms.Label lblPosZ;
        private System.Windows.Forms.Label lblAxisRCap;
        private System.Windows.Forms.Label lblPosR;
        private System.Windows.Forms.Label lblCylMCap;
        private System.Windows.Forms.Label lampCylM;
        private System.Windows.Forms.Label lblCylOCap;
        private System.Windows.Forms.Label lampCylO;
        private System.Windows.Forms.Label lblSignalCap;
        private System.Windows.Forms.Label lampSignal;
        private System.Windows.Forms.Label lblSignalTip;
        private System.Windows.Forms.Label lblOutGlueCap;
        private System.Windows.Forms.Label lampOutGlue;
        private System.Windows.Forms.Label lblOutGlueTip;
        private System.Windows.Forms.Label lblStatNote;
        private System.Windows.Forms.Panel pnlAxis;
        private System.Windows.Forms.Label lblAxisPlaceholder;
        private System.Windows.Forms.Panel pnlCyl;
        private System.Windows.Forms.Label lblCylPlaceholder;
        private System.Windows.Forms.Label lblAxisTip;
        private System.Windows.Forms.Label lblNote;

        //===== 2026-12-24 二次修改：步骤条严格按 Logic_NeedleClean 的步骤号一格一步（19 格）=====
        //  Step0~Step15（正常流程）+ Step20（正常结束）+ Step50/Step51（异常收尾），
        //  顺序与 Logic_NeedleClean 的 switch 一致；格名（设计器里的 Text）取 NeedleClean_Define.cs 枚举原话。
        // 旧版（7 格自造阶段）字段保留在下面注释里：
        // private System.Windows.Forms.Label lblFlow1;
        // private System.Windows.Forms.Label lblFlow2;
        // private System.Windows.Forms.Label lblFlow3;
        // private System.Windows.Forms.Label lblFlow4;
        // private System.Windows.Forms.Label lblFlow5;
        // private System.Windows.Forms.Label lblFlow6;
        // private System.Windows.Forms.Label lblFlow7;
        private System.Windows.Forms.Label lblFlow0;
        private System.Windows.Forms.Label lblFlow1;
        private System.Windows.Forms.Label lblFlow2;
        private System.Windows.Forms.Label lblFlow3;
        private System.Windows.Forms.Label lblFlow4;
        private System.Windows.Forms.Label lblFlow5;
        private System.Windows.Forms.Label lblFlow6;
        private System.Windows.Forms.Label lblFlow7;
        private System.Windows.Forms.Label lblFlow8;
        private System.Windows.Forms.Label lblFlow9;
        private System.Windows.Forms.Label lblFlow10;
        private System.Windows.Forms.Label lblFlow11;
        private System.Windows.Forms.Label lblFlow12;
        private System.Windows.Forms.Label lblFlow13;
        private System.Windows.Forms.Label lblFlow14;
        private System.Windows.Forms.Label lblFlow15;
        private System.Windows.Forms.Label lblFlow20;
        private System.Windows.Forms.Label lblFlow50;
        private System.Windows.Forms.Label lblFlow51;

        //===== 2026-12-24 二次修改：步骤格配色照自动流程信号页 Form_Auto_Signal.SetStep =====
        //  空闲=白、走过的步=绿、当前步=黄、NG（异常收尾/上次 NG）=红
        // 旧配色（7 格版：已做淡绿 / 当前深蓝 / 未到浅灰 / 异常收尾红）保留在下面注释里：
        // private static readonly Color FlowDoneBack = Color.FromArgb(198, 230, 198);
        // private static readonly Color FlowDoneFore = Color.FromArgb(28, 92, 28);
        // private static readonly Color FlowCurBack = Color.FromArgb(46, 98, 158);
        // private static readonly Color FlowCurFore = Color.White;
        // private static readonly Color FlowWaitBack = Color.FromArgb(232, 234, 238);
        // private static readonly Color FlowWaitFore = Color.Gray;
        // private static readonly Color FlowNgBack = Color.FromArgb(214, 86, 86);
        // private static readonly Color FlowNgFore = Color.White;
        private static readonly Color FlowIdleBack = Color.FromArgb(255, 255, 255);     // 空闲（同 Form_Auto_Signal.Color_Idle）
        private static readonly Color FlowRunBack = Color.FromArgb(255, 235, 156);      // 运行中（同 Color_Running）
        private static readonly Color FlowFinishBack = Color.FromArgb(198, 239, 206);   // 已完成（同 Color_Finish）
        private static readonly Color FlowNgBack = Color.FromArgb(255, 199, 206);       // NG（同 Color_PocketNG）
        private static readonly Color FlowFore = Color.FromArgb(32, 32, 32);

        // 步骤格顺序（RefreshFlowBar 里的 cells 数组按这个下标一一对应）
        private static readonly NeedleCleanStep[] FlowSteps =
        {
            NeedleCleanStep.Step0, NeedleCleanStep.Step1, NeedleCleanStep.Step2, NeedleCleanStep.Step3,
            NeedleCleanStep.Step4, NeedleCleanStep.Step5, NeedleCleanStep.Step6, NeedleCleanStep.Step7,
            NeedleCleanStep.Step8, NeedleCleanStep.Step9, NeedleCleanStep.Step10, NeedleCleanStep.Step11,
            NeedleCleanStep.Step12, NeedleCleanStep.Step13, NeedleCleanStep.Step14, NeedleCleanStep.Step15,
            NeedleCleanStep.Step20, NeedleCleanStep.Step50, NeedleCleanStep.Step51,
        };

        #endregion

        #region ================= 构造 / 绑定工位 =================

        /// <summary>
        /// 运行时用：接管窗体设计器摆好的那一份控件，并绑定到指定工位。
        /// 控件按“名字 + 后缀”在宿主里查找（见 LoadControls），三个工位共用这一份逻辑与版面。
        /// 【2026-12-24 修改前】：宿主是页签、三页各一个实例、后缀是 "_A3"/"_A6"/"_B6"；
        ///   现在是宿主 Form 本身、只有一个实例、后缀传空串，切工位再调 Bind(station)。
        /// </summary>
        /// <param name="station">本页对应的工位</param>
        /// <param name="root">宿主（2026-12-24 起传 Form 本身；旧版是窗体设计器创建的 TabPage）</param>
        /// <param name="suffix">本页控件名后缀（2026-12-24 起传空串；旧版如 "_A3"）</param>
        public NeedleCleanPage(NeedleCleanStation station, Control root, string suffix)
        {
            _root = root;
            _suf = suffix == null ? string.Empty : suffix;

            LoadControls();

            timer1 = new Timer();
            timer1.Interval = 100;
            timer1.Tick += timer1_Tick;
            timer1.Start();

            Bind(station);
        }

        /// <summary>
        /// 把本页绑定到某个工位：取该工位的参数/步骤对象、刷新标题与轴名、内嵌轴/气缸窗口、启动定时器。
        /// 重复调用会先解绑旧的（同一页只服务一个工位，重复调用是防御性的）。
        /// </summary>
        public void Bind(NeedleCleanStation station)
        {
            _station = station;

            try
            {
                //===== 2026-12-24 新增：切工位前先拆掉上一个工位嵌入的轴窗 / 气缸窗 =====
                //  现在一份版面三个工位复用，Bind 会被反复调用；不拆的话新窗口会叠在旧窗口上。
                ReleaseEmbeddedForms();

                _para = NeedlePara.CleanPara(station);
                _step = NeedlePara.CleanStep(station);

                lblTitle.Text = NeedlePara.StationTitle(StationId) + " —— 针头清洗";

                // 轴名从轴对象上取（有的工位没有 R 轴）
                lblAxisXCap.Text = AxisX != null ? AxisX.m_strName : "X 轴（无）";
                lblAxisYCap.Text = AxisY != null ? AxisY.m_strName : "Y 轴（无）";
                lblAxisZCap.Text = AxisZ != null ? AxisZ.m_strName : "Z 轴（无）";
                lblAxisRCap.Text = AxisR != null ? (AxisR.m_strName + "（擦洗电机）") : "R 轴（无）";

                // 没有对应轴的"移动/取当前"灰掉，避免点了报错
                SetMoveButtonsEnabled(btnMoveCleanX, btnTakeCleanX, AxisX);
                SetMoveButtonsEnabled(btnMoveCleanY, btnTakeCleanY, AxisY);
                SetMoveButtonsEnabled(btnMoveCleanZ, btnTakeCleanZ, AxisZ);
                SetMoveButtonsEnabled(btnMoveSafeZ, btnTakeSafeZ, AxisZ);

                // 内嵌两个公共窗口
                if (_para != null && _para.WipeCyl != null)
                {
                    _cylForm = new Form_DoublyCylOpe(_para.WipeCyl, _para.Name);
                    EmbedForm(pnlCyl, _cylForm, lblCylPlaceholder);
                }

                YKAxis[] axes = BuildAxisArray();
                if (axes.Length > 0)
                {
                    _axisForm = new Form_AxisControlDefine(axes);
                    EmbedForm(pnlAxis, _axisForm, lblAxisPlaceholder);
                }

                ShowParaToUi();

                //===== 2026-12-24 新增：把“手动一键运动”状态区刷成这个工位自己的运行状态 =====
                //  一份版面三个工位共用后，切工位不刷的话会残留上一个工位的“当前步骤 / 上次结果 / 消息”。
                ResetRunView();

                if (!timer1.Enabled) timer1.Start();
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("针头清洗页绑定工位失败", ex);
                NeedleUiKit.ShowBuildError(_root, ex);
            }
        }

        private int StationId
        {
            get { return (int)_station; }
        }

        #endregion

        /// <summary>
        /// 把本页需要的控件从宿主里取出来（名字 + 后缀；2026-12-24 起后缀为空串）。
        /// 不用 null 检查到处写——后面每个用法都已经判空。
        /// </summary>
        private void LoadControls()
        {
            lblTitle = C<System.Windows.Forms.Label>("lblTitle");
            lblHint = C<System.Windows.Forms.Label>("lblHint");
            grpPos = C<System.Windows.Forms.GroupBox>("grpPos");
            lblPosCleanX = C<System.Windows.Forms.Label>("lblPosCleanX");
            numCleanX = C<DevComponents.Editors.DoubleInput>("numCleanX");
            btnMoveCleanX = C<System.Windows.Forms.Button>("btnMoveCleanX");
            btnTakeCleanX = C<System.Windows.Forms.Button>("btnTakeCleanX");
            lblPosCleanY = C<System.Windows.Forms.Label>("lblPosCleanY");
            numCleanY = C<DevComponents.Editors.DoubleInput>("numCleanY");
            btnMoveCleanY = C<System.Windows.Forms.Button>("btnMoveCleanY");
            btnTakeCleanY = C<System.Windows.Forms.Button>("btnTakeCleanY");
            lblPosCleanZ = C<System.Windows.Forms.Label>("lblPosCleanZ");
            numCleanZ = C<DevComponents.Editors.DoubleInput>("numCleanZ");
            btnMoveCleanZ = C<System.Windows.Forms.Button>("btnMoveCleanZ");
            btnTakeCleanZ = C<System.Windows.Forms.Button>("btnTakeCleanZ");
            lblPosSafeZ = C<System.Windows.Forms.Label>("lblPosSafeZ");
            numSafeZ = C<DevComponents.Editors.DoubleInput>("numSafeZ");
            btnMoveSafeZ = C<System.Windows.Forms.Button>("btnMoveSafeZ");
            btnTakeSafeZ = C<System.Windows.Forms.Button>("btnTakeSafeZ");
            grpCraft = C<System.Windows.Forms.GroupBox>("grpCraft");
            //===== 2026-11-26 修改：工艺参数控件换成「清洗延时 / 信号次数 / 电机速度」+「气缸开合取反」=====
            //      原来取的 numWipeTimes / numDropWait / numWipeSpanY / numSwapR 已不从设计器创建。
            lblHoldDelay = C<System.Windows.Forms.Label>("lblHoldDelay");
            numHoldDelay = C<DevComponents.Editors.DoubleInput>("numHoldDelay");
            lblSignalCount = C<System.Windows.Forms.Label>("lblSignalCount");
            numSignalCount = C<DevComponents.Editors.IntegerInput>("numSignalCount");
            lblMotorSpeed = C<System.Windows.Forms.Label>("lblMotorSpeed");
            numMotorSpeed = C<DevComponents.Editors.DoubleInput>("numMotorSpeed");
            lblCylWait = C<System.Windows.Forms.Label>("lblCylWait");
            numCylWait = C<DevComponents.Editors.DoubleInput>("numCylWait");
            lblInPosWait = C<System.Windows.Forms.Label>("lblInPosWait");
            numInPosWait = C<DevComponents.Editors.DoubleInput>("numInPosWait");
            lblStepTimeout = C<System.Windows.Forms.Label>("lblStepTimeout");
            numStepTimeout = C<DevComponents.Editors.DoubleInput>("numStepTimeout");
            lblEveryN = C<System.Windows.Forms.Label>("lblEveryN");
            numEveryN = C<DevComponents.Editors.IntegerInput>("numEveryN");
            lblEveryNTip = C<System.Windows.Forms.Label>("lblEveryNTip");
            chkCylSensor = C<System.Windows.Forms.CheckBox>("chkCylSensor");
            chkCylReverse = C<System.Windows.Forms.CheckBox>("chkCylReverse");
            chkCheckTaught = C<System.Windows.Forms.CheckBox>("chkCheckTaught");
            chkMotorReverse = C<System.Windows.Forms.CheckBox>("chkMotorReverse");   // 2026-11-27 新增
            btnSave = C<System.Windows.Forms.Button>("btnSave");
            btnReload = C<System.Windows.Forms.Button>("btnReload");
            btnRefresh = C<System.Windows.Forms.Button>("btnRefresh");
            grpRun = C<System.Windows.Forms.GroupBox>("grpRun");
            btnRun = C<System.Windows.Forms.Button>("btnRun");
            btnAbort = C<System.Windows.Forms.Button>("btnAbort");
            btnReset = C<System.Windows.Forms.Button>("btnReset");
            lblStepCap = C<System.Windows.Forms.Label>("lblStepCap");
            lblStep = C<System.Windows.Forms.Label>("lblStep");
            lblLoopCap = C<System.Windows.Forms.Label>("lblLoopCap");
            lblLoop = C<System.Windows.Forms.Label>("lblLoop");
            lblElapsedCap = C<System.Windows.Forms.Label>("lblElapsedCap");
            lblElapsed = C<System.Windows.Forms.Label>("lblElapsed");
            lblResultCap = C<System.Windows.Forms.Label>("lblResultCap");
            lblResult = C<System.Windows.Forms.Label>("lblResult");
            lblMsgCap = C<System.Windows.Forms.Label>("lblMsgCap");
            lblMsg = C<System.Windows.Forms.Label>("lblMsg");
            grpStat = C<System.Windows.Forms.GroupBox>("grpStat");
            lblAxisXCap = C<System.Windows.Forms.Label>("lblAxisXCap");
            lblPosX = C<System.Windows.Forms.Label>("lblPosX");
            lblAxisYCap = C<System.Windows.Forms.Label>("lblAxisYCap");
            lblPosY = C<System.Windows.Forms.Label>("lblPosY");
            lblAxisZCap = C<System.Windows.Forms.Label>("lblAxisZCap");
            lblPosZ = C<System.Windows.Forms.Label>("lblPosZ");
            lblAxisRCap = C<System.Windows.Forms.Label>("lblAxisRCap");
            lblPosR = C<System.Windows.Forms.Label>("lblPosR");
            lblCylMCap = C<System.Windows.Forms.Label>("lblCylMCap");
            lampCylM = C<System.Windows.Forms.Label>("lampCylM");
            lblCylOCap = C<System.Windows.Forms.Label>("lblCylOCap");
            lampCylO = C<System.Windows.Forms.Label>("lampCylO");
            lblSignalCap = C<System.Windows.Forms.Label>("lblSignalCap");
            lampSignal = C<System.Windows.Forms.Label>("lampSignal");
            lblSignalTip = C<System.Windows.Forms.Label>("lblSignalTip");
            lblOutGlueCap = C<System.Windows.Forms.Label>("lblOutGlueCap");
            lampOutGlue = C<System.Windows.Forms.Label>("lampOutGlue");
            lblOutGlueTip = C<System.Windows.Forms.Label>("lblOutGlueTip");
            lblStatNote = C<System.Windows.Forms.Label>("lblStatNote");
            pnlAxis = C<System.Windows.Forms.Panel>("pnlAxis");
            lblAxisPlaceholder = C<System.Windows.Forms.Label>("lblAxisPlaceholder");
            pnlCyl = C<System.Windows.Forms.Panel>("pnlCyl");
            lblCylPlaceholder = C<System.Windows.Forms.Label>("lblCylPlaceholder");
            lblAxisTip = C<System.Windows.Forms.Label>("lblAxisTip");
            lblNote = C<System.Windows.Forms.Label>("lblNote");
            //===== 2026-12-24 二次修改：流程步骤条 7 格 → 19 格（Step0~15 + Step20 + Step50 + Step51 一格一步）=====
            // 旧：lblFlow1..lblFlow7 = C<Label>("lblFlow1".."lblFlow7");
            lblFlow0 = C<System.Windows.Forms.Label>("lblFlow0");
            lblFlow1 = C<System.Windows.Forms.Label>("lblFlow1");
            lblFlow2 = C<System.Windows.Forms.Label>("lblFlow2");
            lblFlow3 = C<System.Windows.Forms.Label>("lblFlow3");
            lblFlow4 = C<System.Windows.Forms.Label>("lblFlow4");
            lblFlow5 = C<System.Windows.Forms.Label>("lblFlow5");
            lblFlow6 = C<System.Windows.Forms.Label>("lblFlow6");
            lblFlow7 = C<System.Windows.Forms.Label>("lblFlow7");
            lblFlow8 = C<System.Windows.Forms.Label>("lblFlow8");
            lblFlow9 = C<System.Windows.Forms.Label>("lblFlow9");
            lblFlow10 = C<System.Windows.Forms.Label>("lblFlow10");
            lblFlow11 = C<System.Windows.Forms.Label>("lblFlow11");
            lblFlow12 = C<System.Windows.Forms.Label>("lblFlow12");
            lblFlow13 = C<System.Windows.Forms.Label>("lblFlow13");
            lblFlow14 = C<System.Windows.Forms.Label>("lblFlow14");
            lblFlow15 = C<System.Windows.Forms.Label>("lblFlow15");
            lblFlow20 = C<System.Windows.Forms.Label>("lblFlow20");
            lblFlow50 = C<System.Windows.Forms.Label>("lblFlow50");
            lblFlow51 = C<System.Windows.Forms.Label>("lblFlow51");
        }

        /// <summary>在宿主内按名字查控件（含子容器）；找不到返回 null（2026-12-24 起宿主是 Form 本身）</summary>
        private T C<T>(string name) where T : class
        {
            if (_root == null) return null;
            Control[] a = _root.Controls.Find(name + _suf, true);
            return a.Length > 0 ? a[0] as T : null;
        }

        #region ================= 版面相关小工具 =================

        /// <summary>
        /// 把公共子窗体嵌进宿主 Panel：先清掉设计器里的占位文字，再按子窗体自身尺寸居中。
        /// 不 Dock —— 这两个公共窗口都是固定版面（轴 270×437、气缸 221×120），
        /// 拉伸反而会把里面的按钮拽变形。
        /// </summary>
        private void EmbedForm(Control host, Form child, Control placeholder)
        {
            try
            {
                if (placeholder != null && host.Controls.Contains(placeholder))
                {
                    host.Controls.Remove(placeholder);
                    placeholder.Dispose();
                }

                child.TopLevel = false;
                child.FormBorderStyle = FormBorderStyle.None;
                //===== 2026-12-24 修改：宿主从 TabPage 改成整个窗体后，Parent 直接挂占位 Panel 更稳 =====
                // child.Parent = _root;
                child.Parent = host;
                host.Controls.Add(child);
                child.Location = new Point(
                    Math.Max(0, (host.Width - child.Width) / 2),
                    Math.Max(0, (host.Height - child.Height) / 2));
                child.Show();
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("针头清洗页嵌入子窗口失败", ex);
            }
        }

        /// <summary>
        /// 2026-12-24 新增：切工位时把上一个工位嵌入的轴操作窗 / 擦洗气缸窗摘掉并释放。
        /// 一份版面三个工位复用后 Bind 会被反复调用，不摘干净两个窗口会叠在同一个 Panel 里。
        /// </summary>
        private void ReleaseEmbeddedForms()
        {
            try
            {
                if (_cylForm != null)
                {
                    _cylForm.Parent = null;
                    _cylForm.Dispose();
                    _cylForm = null;
                }
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("针头清洗页释放气缸窗口失败", ex);
            }

            try
            {
                if (_axisForm != null)
                {
                    _axisForm.Parent = null;
                    _axisForm.Dispose();
                    _axisForm = null;
                }
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("针头清洗页释放轴操作窗口失败", ex);
            }
        }

        private static void SetMoveButtonsEnabled(Button btnMove, Button btnTake, YKAxis axis)
        {
            bool on = axis != null;
            if (btnMove != null) btnMove.Enabled = on;
            if (btnTake != null) btnTake.Enabled = on;
        }

        private YKAxis[] BuildAxisArray()
        {
            System.Collections.Generic.List<YKAxis> list = new System.Collections.Generic.List<YKAxis>();
            if (AxisX != null) list.Add(AxisX);
            if (AxisY != null) list.Add(AxisY);
            if (AxisZ != null) list.Add(AxisZ);
            if (AxisR != null) list.Add(AxisR);
            return list.ToArray();
        }

        private YKAxis AxisX { get { return _para == null ? null : _para.AxisX; } }
        private YKAxis AxisY { get { return _para == null ? null : _para.AxisY; } }
        private YKAxis AxisZ { get { return _para == null ? null : _para.AxisZ; } }
        private YKAxis AxisR { get { return _para == null ? null : _para.AxisR; } }

        /// <summary>擦洗（计长）信号：电机每走过一格布就发一次，流程靠数它来停电机</summary>
        private YKInput InWipeIndex { get { return _para == null ? null : _para.InWipeIndex; } }

        /// <summary>擦洗信号当前是否为 ON（没有接就恒 false）</summary>
        private bool WipeIndexOn { get { return InWipeIndex != null && InWipeIndex.Value; } }

        /// <summary>按钮 Tag → 数值框（按钮在设计器里已经把 Tag 设成 "CleanX" 这样的键）</summary>
        //===== 2026-11-26 修改：去掉 WipeSpanY / SwapR 两个 Tag（对应的输入框已不在界面上）=====
        private DevComponents.Editors.DoubleInput GetPosInput(string key)
        {
            switch (key)
            {
                case "CleanX": return numCleanX;
                case "CleanY": return numCleanY;
                case "CleanZ": return numCleanZ;
                case "SafeZ": return numSafeZ;
            }
            return null;
        }

        /// <summary>按钮 Tag → 该坐标对应的轴</summary>
        private YKAxis GetPosAxis(string key)
        {
            switch (key)
            {
                case "CleanX": return AxisX;
                case "CleanY": return AxisY;
                case "CleanZ": return AxisZ;
                case "SafeZ": return AxisZ;
            }
            return null;
        }

        /// <summary>按钮 Tag → 中文名（提示与修改记录用）</summary>
        private static string GetPosName(string key)
        {
            switch (key)
            {
                case "CleanX": return "清洗X";
                case "CleanY": return "清洗Y";
                case "CleanZ": return "清洗Z";
                case "SafeZ": return "安全高度Z";
            }
            return key;
        }

        /// <summary>
        /// 步骤号 → 流程枚举原话（2026-12-24 二次修改）。
        /// 文字直接取 NeedleClean_Define.cs 里 NeedleCleanStep 每个步骤的注释原话，跟自动流程代码一一对应；
        /// 旧版是自己拼的 ①②③ 口语（"① 打开擦洗气缸"…），已按【严格按自动流程风格】去掉，原文见下方注释。
        /// </summary>
        private static string StepEnumText(NeedleCleanStep st)
        {
            switch (st)
            {
                case NeedleCleanStep.Step0: return "入口：刷新位置、未示教保护、节流判断、前置安全";
                case NeedleCleanStep.Step1: return "擦洗气缸打开（让开，针头才能下降）";
                case NeedleCleanStep.Step2: return "等气缸打开到位 → X/Y 去清洗位";
                case NeedleCleanStep.Step3: return "X/Y 到清洗位";
                case NeedleCleanStep.Step4: return "等 X/Y 到位 → Z 下降";
                case NeedleCleanStep.Step5: return "Z 下降到清洗位（插入深度）";
                case NeedleCleanStep.Step6: return "等 Z 到位 → 擦洗气缸闭合";
                case NeedleCleanStep.Step7: return "擦洗气缸闭合（夹住针头）";
                case NeedleCleanStep.Step8: return "等气缸闭合到位 → 开始「清洗延时」";
                case NeedleCleanStep.Step9: return "清洗延时（HoldDelayS）";
                case NeedleCleanStep.Step10: return "拔针：Z 抬到安全高度（擦掉针上的胶）";
                case NeedleCleanStep.Step11: return "等 Z 抬到位（拔针完成）+ 稳定等待";
                case NeedleCleanStep.Step12: return "擦洗气缸打开（松开针头）";
                case NeedleCleanStep.Step13: return "等气缸打开到位 → 启动擦洗电机";
                case NeedleCleanStep.Step14: return "擦洗电机转动，数「擦洗信号」，够 WipeSignalCount 次停电机";
                case NeedleCleanStep.Step15: return "等电机停稳 → 完成";
                case NeedleCleanStep.Step20: return "正常结束：写结果，回 StepWait";
                case NeedleCleanStep.Step50: return "异常收尾：停电机 + 关出胶 + 气缸打开 + Z 抬起";
                case NeedleCleanStep.Step51: return "等 Z 抬起（有上限），回 StepWait 并返回 DoneNG";
            }
            return st.ToString();
        }

        /// <summary>界面显示用：空闲 / "StepN  枚举原话"（步骤号在前，对代码时一眼对上）</summary>
        private static string StepShow(NeedleCleanStep st)
        {
            if (st == NeedleCleanStep.StepWait) return "空闲";
            return "Step" + (int)st + "  " + StepEnumText(st);
        }

        //===== 2026-12-24 二次修改：旧版自拼口语 StepText 停用（原文保留在下面注释里）=====
        // /// <summary>步骤号 → 人话（现场对步骤时不用再翻代码）</summary>
        // private static string StepText(NeedleCleanStep st)
        // {
        //     switch (st)
        //     {
        //         case NeedleCleanStep.StepWait: return "空闲";
        //         case NeedleCleanStep.Step0: return "入口检查";
        //         case NeedleCleanStep.Step1: return "① 打开擦洗气缸";
        //         case NeedleCleanStep.Step2: return "① 等气缸打开";
        //         case NeedleCleanStep.Step3: return "② XY 到清洗位";
        //         case NeedleCleanStep.Step4: return "② 等 XY 到位";
        //         case NeedleCleanStep.Step5: return "③ Z 下降到清洗位";
        //         case NeedleCleanStep.Step6: return "③ 等 Z 到位";
        //         case NeedleCleanStep.Step7: return "④ 气缸闭合（夹针）";
        //         case NeedleCleanStep.Step8: return "④ 等气缸闭合";
        //         case NeedleCleanStep.Step9: return "⑤ 清洗延时";
        //         case NeedleCleanStep.Step10: return "⑤ 拔起针头";
        //         case NeedleCleanStep.Step11: return "⑤ 等拔针到位";
        //         case NeedleCleanStep.Step12: return "⑥ 气缸打开";
        //         case NeedleCleanStep.Step13: return "⑥ 等气缸打开 → 启动电机";
        //         case NeedleCleanStep.Step14: return "⑦ 擦洗电机转 / 数信号";
        //         case NeedleCleanStep.Step15: return "⑦ 等电机停稳";
        //         case NeedleCleanStep.Step20: return "结束";
        //         case NeedleCleanStep.Step50: return "异常收尾";
        //         case NeedleCleanStep.Step51: return "异常收尾（抬 Z）";
        //     }
        //     return st.ToString();
        // }

        #endregion

        #region ================= 参数 ↔ 界面 =================

        /// <summary>
        /// 工位的等待 Z（安全高度）。这是"A3Glue.WaitZ / A6Grease.WaitZ / B6Grease.WaitZ"，
        /// 属于工位位置参数（还要被别的流程用），所以改的时候必须同时改工位参数，
        /// 否则保存后只有 NeedleCleanPara.SafeZ 变了、写进 ini 的还是老值。
        /// </summary>
        private double StationWaitZ
        {
            get
            {
                switch (StationId)
                {
                    case 3: return AStaionPos.A3Glue.WaitZ;
                    case 6: return AStaionPos.A6Grease.WaitZ;
                    case 16: return BStaionPos.B6Grease.WaitZ;
                }
                return 0;
            }
            set
            {
                switch (StationId)
                {
                    case 3: AStaionPos.A3Glue.WaitZ = value; break;
                    case 6: AStaionPos.A6Grease.WaitZ = value; break;
                    case 16: BStaionPos.B6Grease.WaitZ = value; break;
                }
            }
        }

        /// <summary>把工艺参数 + 位置参数显示到界面</summary>
        public void ShowParaToUi()
        {
            if (_para == null) return;
            try
            {
                _para.RefreshPos();     // 位置参数以工位示教值为准（单一数据源）

                numCleanX.Value = _para.CleanX;
                numCleanY.Value = _para.CleanY;
                numCleanZ.Value = _para.CleanZ;
                numSafeZ.Value = _para.SafeZ;

                //===== 2026-11-26 修改：显示新参数（清洗延时 / 信号次数 / 电机速度 / 气缸取反）=====
                numHoldDelay.Value = _para.HoldDelayS;
                numSignalCount.Value = _para.WipeSignalCount;
                numMotorSpeed.Value = _para.WipeMotorSpeed;
                numCylWait.Value = _para.CylWaitS;
                numInPosWait.Value = _para.InPosWaitS;
                numStepTimeout.Value = _para.StepTimeoutS;
                numEveryN.Value = _para.CleanEveryN;
                chkCylSensor.Checked = _para.UseCylSensor;
                chkCylReverse.Checked = _para.CylReverse;
                chkCheckTaught.Checked = _para.CheckPosTaught;
                chkMotorReverse.Checked = _para.WipeMotorReverse;   // 2026-11-27 新增
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("针头清洗参数显示失败", ex);
            }
        }

        /// <summary>把界面上的值写回参数对象（不写文件）</summary>
        public void GetParaFromUi()
        {
            if (_para == null) return;

            RecordChange("针头清洗—清洗X", _para.CleanX, (double)numCleanX.Value, v => _para.CleanX = v);
            RecordChange("针头清洗—清洗Y", _para.CleanY, (double)numCleanY.Value, v => _para.CleanY = v);
            RecordChange("针头清洗—清洗Z", _para.CleanZ, (double)numCleanZ.Value, v => _para.CleanZ = v);
            RecordChange("针头清洗—安全高度Z", _para.SafeZ, (double)numSafeZ.Value,
                v => { _para.SafeZ = v; StationWaitZ = v; });      // 同步改工位 WaitZ，保存才会落进 ini

            //===== 2026-11-26 修改：工艺参数只写入新流程真正用到的项 =====
            //      旧的「往复次数 / 滴落等待」不再从界面写（字段仍在参数对象里，值保持文件里的老值）。
            RecordChange("针头清洗—清洗延时", _para.HoldDelayS, (double)numHoldDelay.Value, v => _para.HoldDelayS = v);
            RecordChange("针头清洗—擦洗信号次数", _para.WipeSignalCount, (double)numSignalCount.Value, v => _para.WipeSignalCount = (int)v);
            RecordChange("针头清洗—擦洗电机速度", _para.WipeMotorSpeed, (double)numMotorSpeed.Value, v => _para.WipeMotorSpeed = v);
            RecordChange("针头清洗—气缸等待", _para.CylWaitS, (double)numCylWait.Value, v => _para.CylWaitS = v);
            RecordChange("针头清洗—到位等待", _para.InPosWaitS, (double)numInPosWait.Value, v => _para.InPosWaitS = v);
            RecordChange("针头清洗—单步超时", _para.StepTimeoutS, (double)numStepTimeout.Value, v => _para.StepTimeoutS = v);
            RecordChange("针头清洗—清洗间隔N", _para.CleanEveryN, (double)numEveryN.Value, v => _para.CleanEveryN = (int)v);

            if (_para.UseCylSensor != chkCylSensor.Checked)
            {
                Form_Main.Instance().AddModifyRecord("针头清洗—气缸磁性开关", _para.UseCylSensor, chkCylSensor.Checked);
                _para.UseCylSensor = chkCylSensor.Checked;
            }
            if (_para.CylReverse != chkCylReverse.Checked)
            {
                Form_Main.Instance().AddModifyRecord("针头清洗—气缸开合取反", _para.CylReverse, chkCylReverse.Checked);
                _para.CylReverse = chkCylReverse.Checked;
            }
            if (_para.CheckPosTaught != chkCheckTaught.Checked)
            {
                Form_Main.Instance().AddModifyRecord("针头清洗—未示教保护", _para.CheckPosTaught, chkCheckTaught.Checked);
                _para.CheckPosTaught = chkCheckTaught.Checked;
            }
            //===== 2026-11-27 新增：擦洗电机方向（影响卷布方向，改错会越洗越脏，所以单独记一条）=====
            if (_para.WipeMotorReverse != chkMotorReverse.Checked)
            {
                Form_Main.Instance().AddModifyRecord("针头清洗—擦洗电机反转", _para.WipeMotorReverse, chkMotorReverse.Checked);
                _para.WipeMotorReverse = chkMotorReverse.Checked;
            }
        }

        /// <summary>只记录真正变化的参数（改哪个记哪个，不刷一屏无用记录）</summary>
        private void RecordChange(string name, double oldVal, double newVal, Action<double> setter)
        {
            if (Math.Abs(oldVal - newVal) < 0.0000001) return;
            try
            {
                Form_Main.Instance().AddModifyRecord(name, oldVal.ToString("0.000"), newVal.ToString("0.000"));
            }
            catch
            {
                // 记录失败不影响参数保存
            }
            if (setter != null) setter(newVal);
        }

        #endregion

        #region ================= 按钮：保存 / 重载 / 轴操作 =================

        public void btn_Save_Click(object sender, EventArgs e)
        {
            if (_para == null) return;

            GetParaFromUi();

            // 位置参数（Clean X/Y/Z、安全Z）→ StationPara.ini
            bool posOk = NeedlePara.WriteStationPos(StationId);
            // 工艺参数 → NeedlePara.ini
            bool craftOk = NeedlePara.SaveClean(_station);

            if (posOk && craftOk)
            {
                Logger.GetInstance().Info($"{_para.Name} 参数已保存");
                C_MessageBoxTimeOut.Show("参数保存成功", "提示", 700);
            }
            else
            {
                Form_Main.Instance().ShowMessage($"参数保存失败：位置={posOk}，工艺={craftOk}");
            }
        }

        public void btn_Reload_Click(object sender, EventArgs e)
        {
            if (_para == null) return;

            NeedlePara.ReadStationPos(StationId);
            NeedlePara.LoadClean(_station);
            ShowParaToUi();
            C_MessageBoxTimeOut.Show("已从文件重新加载", "提示", 700);
        }

        public void btn_Refresh_Click(object sender, EventArgs e)
        {
            ShowParaToUi();
        }

        /// <summary>【移动】：轴走到输入框里的位置（四个坐标共用，靠按钮 Tag 区分）</summary>
        public void btn_Move_Click(object sender, EventArgs e)
        {
            string key = (sender as Control) == null ? null : (sender as Control).Tag as string;
            MoveAxisTo(GetPosAxis(key), GetPosInput(key), GetPosName(key));
        }

        /// <summary>【取当前】：把轴当前位置填进输入框（四个坐标共用）</summary>
        public void btn_Take_Click(object sender, EventArgs e)
        {
            string key = (sender as Control) == null ? null : (sender as Control).Tag as string;
            TakeCurrentPos(GetPosAxis(key), GetPosInput(key), GetPosName(key));
        }

        private void MoveAxisTo(YKAxis axis, DevComponents.Editors.DoubleInput num, string desc)
        {
            if (axis == null || num == null)
            {
                Form_Main.Instance().ShowMessage($"{desc} 没有关联轴，无法移动");
                return;
            }
            if (!CheckManualReady()) return;

            double tar = (double)num.Value;
            if (MessageBox.Show(_root, $"确定把【{axis.m_strName}】移动到 {tar:F3} 吗？", "确认",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            axis.MoveAbsPosBaseManual(tar);
        }

        private void TakeCurrentPos(YKAxis axis, DevComponents.Editors.DoubleInput num, string desc)
        {
            if (axis == null || num == null) return;

            double now = axis.m_NowPosMm;
            if (MessageBox.Show(_root, $"把【{desc}】更新为当前轴位置 {now:F3} 吗？", "位置更新",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            num.Value = now;
        }

        /// <summary>手动操作前置条件：卡已连、不在自动运行、流程没在跑</summary>
        private bool CheckManualReady()
        {
            if (MainData.MotionCard0 == null || !MainData.MotionCard0.m_bInitOK)
            {
                Form_Main.Instance().ShowMessage("运动控制卡未连接！");
                return false;
            }
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
            {
                Form_Main.Instance().ShowMessage("设备正在自动运行，禁止手动操作！");
                return false;
            }
            if (_step != null && _step.Busy || _manualRunning)
            {
                Form_Main.Instance().ShowMessage("清洗流程正在执行，请先【中止】再操作！");
                return false;
            }
            return true;
        }

        #endregion

        #region ================= 一键清洗 / 中止 / 复位 =================

        public void btn_Run_Click(object sender, EventArgs e)
        {
            if (_para == null || _step == null) return;
            if (!CheckManualReady()) return;

            // 用界面上的最新值（避免"改了没保存就跑"用旧值）
            GetParaFromUi();
            _para.RefreshPos();

            if (_para.CheckPosTaught && _para.CleanX == 0 && _para.CleanY == 0 && _para.CleanZ == 0)
            {
                Form_Main.Instance().ShowMessage("清洗位 X/Y/Z 全为 0（未示教），流程不会执行。请先示教并保存。");
                return;
            }

            //===== 2026-12-24 二次修改：确认框按 Logic_NeedleClean 的步骤号/跳转逐条写，跟自动流程一致 =====
            //  旧确认框（①~⑥ 口语版）保留在下面注释里：
            // //===== 2026-11-26 修改：确认框按新流程重写，顺带把延时/信号次数/电机速度报清楚 =====
            // if (MessageBox.Show(_root,
            //         $"即将执行【{_para.Name}】：\r\n" +
            //         $"① 打开擦洗气缸\r\n" +
            //         $"② XY 到清洗位 X={_para.CleanX:F3}  Y={_para.CleanY:F3}\r\n" +
            //         $"③ Z 下降到清洗位 Z={_para.CleanZ:F3}\r\n" +
            //         $"④ 气缸闭合夹住针头 → 等 {_para.HoldDelayS:F2} s\r\n" +
            //         $"⑤ Z 抬到安全高度 {_para.SafeZ:F3} 拔针\r\n" +
            //         //===== 2026-11-27 修改：确认框里带出电机方向 —— 方向错了布会越洗越脏，
            //         //      操作工在按下【是】之前就能看出来 =====
            //         $"⑥ 气缸打开 → 擦洗电机{(_para.WipeMotorReverse ? "反转" : "正转")}（{_para.WipeMotorSpeed:0.#}），" +
            //         $"够 {_para.WipeSignalCount} 个信号停\r\n\r\n" +
            //         "请确认擦洗块已装好、针头周围无障碍物，然后点【是】开始。",
            //         "一键清洗确认", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            // {
            //     return;
            // }
            if (MessageBox.Show(_root,
                    $"即将执行【{_para.Name}】—— 按针头自动清洗流程 Logic_NeedleClean：\r\n" +
                    $"Step0 入口检查 → Step1 擦洗气缸打开 → Step2 等打开到位 → Step3 X/Y 到清洗位（X={_para.CleanX:F3} Y={_para.CleanY:F3}）\r\n" +
                    $"→ Step4 等 XY 到位 → Step5 Z 下降到清洗位（Z={_para.CleanZ:F3}）→ Step6 等 Z 到位\r\n" +
                    $"→ Step7 擦洗气缸闭合夹针 → Step8 等闭合到位 → Step9 清洗延时 {_para.HoldDelayS:F2} s\r\n" +
                    $"→ Step10 Z 抬到安全高度（Z={_para.SafeZ:F3}）拔针 → Step11 等抬到位 → Step12 擦洗气缸打开\r\n" +
                    $"→ Step13 等打开到位 → Step14 擦洗电机{(_para.WipeMotorReverse ? "反转" : "正转")}（{_para.WipeMotorSpeed:0.#}），" +
                    $"数擦洗信号够 {_para.WipeSignalCount} 次停 → Step15 等停稳 → Step20 正常结束\r\n" +
                    $"超时/中止 → Step50 异常收尾（停电机、关出胶、开气缸、抬 Z）→ Step51 等 Z 抬起 → 回空闲\r\n\r\n" +
                    "请确认擦洗块已装好、针头周围无障碍物，然后点【是】开始。",
                    "一键清洗确认", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            // 擦洗电机在手动模式下要按参数转起来，得先确认控制卡能下发速度运动
            if (_para.WipeSignalCount > 0 && AxisR != null && InWipeIndex == null)
            {
                Form_Main.Instance().ShowMessage(
                    "擦洗信号（计长输入）没有绑定 IO，无法判断电机转几个信号。\r\n" +
                    "已按「不转电机」处理：只做夹针-拔针的动作，不改布面。");
            }

            //===== 2026-12-24 二次修改：定时器推进 → 起工作线程（照 Form_SemiAutomatic 一键流程：flag + Thread）=====
            if (_manualRunning || _step.Busy) return;       // 线程在跑时忽略重复点击
            _step.ManualMode = true;
            _step.Reset();
            _step.ManualMode = true;
            _step.Start();

            _manualRunning = true;
            _manualStartTime = DateTime.Now;

            btnRun.Enabled = false;
            btnAbort.Enabled = true;
            // 起线程前先在 UI 线程刷一次起始步（Step0），线程第一拍之前就能看到高亮
            lblStep.Text = StepShow(_step.Step);
            lblLoop.Text = $"{_step.SignalCount} / {_para.WipeSignalCount}";
            lblElapsed.Text = "0.0 s";
            lblResult.Text = "—";
            lblResult.ForeColor = Color.FromArgb(32, 32, 32);
            lblMsg.Text = "已启动：" + StepShow(_step.Step);
            RefreshFlowBar();

            _manualThread = new Thread(ManualCleanWorker);
            _manualThread.IsBackground = true;
            _manualThread.Priority = ThreadPriority.Normal;
            _manualThread.Start();
            Logger.GetInstance().Info($"{_para.Name} 手动一键清洗启动（线程）");
        }

        public void btn_Abort_Click(object sender, EventArgs e)
        {
            if (_step == null || !_step.Busy) return;

            //===== 2026-11-26 修改：中止说明补上"停电机"（新流程里多了擦洗电机）=====
            if (MessageBox.Show(_root, "中止后擦洗电机会停、擦洗气缸会打开（松开针头）、Z 会抬到安全高度，继续吗？", "中止确认",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            _step.Enter(NeedleCleanStep.Step50);       // 走异常收尾，不是硬停
            lblMsg.Text = "已请求中止，正在收尾（停电机 / 开气缸 / 抬 Z）…";
            Logger.GetInstance().Warning($"{_para.Name} 手动清洗被中止");
        }

        public void btn_Reset_Click(object sender, EventArgs e)
        {
            if (_step == null) return;
            //===== 2026-12-24 二次修改：线程还在跑也算“运行中”（原来只看 _step.Busy）=====
            if (_step.Busy || _manualRunning || (_manualThread != null && _manualThread.IsAlive))
            {
                Form_Main.Instance().ShowMessage("流程还在运行中，请先【中止】收尾，再复位状态！");
                return;
            }
            _step.Reset();
            _manualRunning = false;
            btnRun.Enabled = true;
            btnAbort.Enabled = false;
            lblStep.Text = "空闲";
            lblMsg.Text = "状态已复位";
            //===== 2026-12-24 修改：复位状态后把步骤条也刷回空闲色（19 格全白）=====
            // 旧注释：复位状态后把步骤条也刷回“全灰”
            RefreshFlowBar();
        }

        /// <summary>
        /// 2026-12-24 新增：顶部切换工位前的拦截（由 Form_NeedleCleanPara.SwitchStation 调用）。
        /// 本工位清洗流程在跑时不让切：否则 _manualRunning 指向的那一次流程被切走、不再被 Tick 推进，
        /// 轴会停在一半、气缸还夹着针。
        /// </summary>
        public bool CanSwitchStation()
        {
            if (_step != null && _step.Busy)
            {
                Form_Main.Instance().ShowMessage("清洗流程正在执行，请先【中止】或等它结束，再切换工位！");
                return false;
            }
            //===== 2026-12-24 二次修改：线程还没退出（收尾中）也不让切 =====
            if (_manualRunning || (_manualThread != null && _manualThread.IsAlive))
            {
                Form_Main.Instance().ShowMessage("清洗流程正在执行，请等它结束再切换工位！");
                return false;
            }
            return true;
        }

        #endregion

        #region ================= 流程步骤条 + 切工位后的状态刷新（2026-12-24 新增） =================

        //===== 2026-12-24 二次修改：旧版 7 格阶段映射（FlowStageOf）与旧 RefreshFlowBar 停用，原文注释保留在下面 =====
        // /// <summary>
        // /// 流程步骤号 → 步骤条第几格（1~7）；0 = 还没进任何一格（StepWait / Step0 入口检查 / Step20 结束）。
        // /// 映射与 MainProcess.Logic_NeedleClean 的 switch 一一对应（以后改流程步骤，这里要一起对）：
        // ///   格① 开缸：Step1 气缸打开 → Step2 等打开到位
        // ///   格② XY  ：Step3 XY 去清洗位 → Step4 等到位
        // ///   格③ 降Z ：Step5 Z 下降到清洗位 → Step6 等到位
        // ///   格④ 夹针：Step7 气缸闭合 → Step8 等闭合到位 → Step9 清洗延时
        // ///   格⑤ 拔针：Step10 Z 抬到安全高度 → Step11 等到位
        // ///   格⑥ 启动：Step12 气缸打开 → Step13 等打开到位 + 启动擦洗电机
        // ///   格⑦ 卷布：Step14 电机转、数擦洗信号 → Step15 等电机停稳
        // /// </summary>
        // private static int FlowStageOf(NeedleCleanStep st)
        // {
        //     switch (st)
        //     {
        //         case NeedleCleanStep.Step1:
        //         case NeedleCleanStep.Step2: return 1;
        //         case NeedleCleanStep.Step3:
        //         case NeedleCleanStep.Step4: return 2;
        //         case NeedleCleanStep.Step5:
        //         case NeedleCleanStep.Step6: return 3;
        //         case NeedleCleanStep.Step7:
        //         case NeedleCleanStep.Step8:
        //         case NeedleCleanStep.Step9: return 4;
        //         case NeedleCleanStep.Step10:
        //         case NeedleCleanStep.Step11: return 5;
        //         case NeedleCleanStep.Step12:
        //         case NeedleCleanStep.Step13: return 6;
        //         case NeedleCleanStep.Step14:
        //         case NeedleCleanStep.Step15: return 7;
        //     }
        //     return 0;
        // }
        //
        // /// <summary>
        // /// 刷流程步骤条（timer1 每 100ms 调一次，跟 _step.Step 的跳转同步）：
        // ///   异常收尾 Step50/51 → 7 格全红；
        // ///   空闲且上次结果 OK → 7 格全淡绿（完成）；空闲其它 → 全灰；
        // ///   运行中 → 当前格之前淡绿（已做）、当前格深蓝（正在做）、之后浅灰（还没到）。
        // /// </summary>
        // private void RefreshFlowBar()
        // {
        //     Label[] cells = { lblFlow1, lblFlow2, lblFlow3, lblFlow4, lblFlow5, lblFlow6, lblFlow7 };
        //     if (_step == null) return;
        //
        //     NeedleCleanStep st = _step.Step;
        //     bool busy = _step.Busy;
        //     bool ng = st == NeedleCleanStep.Step50 || st == NeedleCleanStep.Step51;
        //     bool done = !busy && _step.Result;
        //     int stage = FlowStageOf(st);
        //
        //     for (int i = 0; i < cells.Length; i++)
        //     {
        //         Label c = cells[i];
        //         if (c == null) continue;
        //
        //         if (ng)
        //         {
        //             SetFlowCell(c, FlowNgBack, FlowNgFore);
        //         }
        //         else if (!busy)
        //         {
        //             if (done) SetFlowCell(c, FlowDoneBack, FlowDoneFore);
        //             else SetFlowCell(c, FlowWaitBack, FlowWaitFore);
        //         }
        //         else if (i + 1 < stage)
        //         {
        //             SetFlowCell(c, FlowDoneBack, FlowDoneFore);
        //         }
        //         else if (i + 1 == stage)
        //         {
        //             SetFlowCell(c, FlowCurBack, FlowCurFore);
        //         }
        //         else
        //         {
        //             SetFlowCell(c, FlowWaitBack, FlowWaitFore);
        //         }
        //     }
        // }

        /// <summary>
        /// 刷流程步骤条（只在 UI 线程调）：严格按 _step.Step 的步骤号高亮 19 格里的对应格。
        /// 配色照自动流程信号页 Form_Auto_Signal.SetStep：
        ///   走过的步 = 绿(Finish)、当前步 = 黄(Running)、还没到 = 白(Idle)；Step50/Step51 = 红(NG)；
        ///   空闲时：上次 OK → Step0~Step20 全绿；上次 NG → Step50/Step51 红、其余白；没跑过 → 全白。
        /// 跳转直接认 _step.Step，不合并/不推断：Step13 直接跳 Step20（没配电机/信号）时 Step14/15 保持白；
        /// 超时/中止进 Step50 → Step51 时收尾两格依次变红。
        /// </summary>
        private void RefreshFlowBar()
        {
            Label[] cells =
            {
                lblFlow0, lblFlow1, lblFlow2, lblFlow3, lblFlow4, lblFlow5, lblFlow6, lblFlow7, lblFlow8, lblFlow9,
                lblFlow10, lblFlow11, lblFlow12, lblFlow13, lblFlow14, lblFlow15, lblFlow20, lblFlow50, lblFlow51,
            };
            if (_step == null) return;

            NeedleCleanStep st = _step.Step;
            bool busy = st != NeedleCleanStep.StepWait;
            bool ngStep = st == NeedleCleanStep.Step50 || st == NeedleCleanStep.Step51;
            int cur = Array.IndexOf(FlowSteps, st);                        // -1 = StepWait
            bool idleNg = !busy && !_step.Result && !string.IsNullOrEmpty(_step.ErrorMsg);

            for (int i = 0; i < cells.Length; i++)
            {
                Label c = cells[i];
                if (c == null) continue;

                Color back;
                if (busy)
                {
                    if (i < cur) back = FlowFinishBack;                    // 已走过的步
                    else if (i == cur) back = ngStep ? FlowNgBack
                                           : (st == NeedleCleanStep.Step20 ? FlowFinishBack : FlowRunBack);
                    else back = FlowIdleBack;                              // 还没到
                }
                else
                {
                    if (_step.Result) back = (i <= 16) ? FlowFinishBack : FlowIdleBack;   // 上次 OK：Step0~Step20 绿
                    else if (idleNg) back = (i >= 17) ? FlowNgBack : FlowIdleBack;        // 上次 NG：Step50/51 红
                    else back = FlowIdleBack;
                }
                SetFlowCell(c, back, FlowFore);
            }
        }

        /// <summary>
        /// 2026-12-24 二次新增：线程里要刷界面时统一走这里（BeginInvoke 回 UI 线程，工作线程绝不直接碰控件）。
        /// </summary>
        private void PostUi(Action a)
        {
            try
            {
                if (a == null) return;
                Control c = _root;
                if (c == null || c.IsDisposed || !c.IsHandleCreated) return;
                if (c.InvokeRequired) c.BeginInvoke(a);
                else a();
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("针头清洗页回 UI 线程刷新失败", ex);
            }
        }

        /// <summary>
        /// 2026-12-24 二次新增：手动一键清洗工作线程（照 Form_SemiAutomatic 一键流程的 worker 写法：
        ///   while (flag) { 调流程; 看返回码; Sleep 几毫秒 }）。
        /// 线程里只做两件事：调 MainProcess.Logic_NeedleClean 推进步骤；步骤/计数变化（或每 100ms）时
        /// PostUi 回 UI 刷「当前步骤 / 擦洗信号 / 耗时 / 步骤格」—— 不再在 timer1 里刷新流程显示。
        /// 【中止】只是把 Step 改成 Step50，线程照常跑到 Step51 收尾完（DoneNG）再退出。
        /// </summary>
        private void ManualCleanWorker()
        {
            NeedleCleanPara para = _para;
            NeedleCleanStepObj step = _step;
            if (para == null || step == null) { _manualRunning = false; return; }

            NeedleCleanStep lastStep = NeedleCleanStep.StepWait;
            int lastSig = -1;
            DateTime lastUiTime = DateTime.MinValue;

            try
            {
                while (_manualRunning)
                {
                    if (_root == null || _root.IsDisposed) { _manualRunning = false; break; }

                    // 保护：万一有人切到自动运行，立即走异常收尾（原 TickManualFlow 里的保护原样搬过来）
                    if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag
                        && step.Step != NeedleCleanStep.StepWait
                        && step.Step != NeedleCleanStep.Step50 && step.Step != NeedleCleanStep.Step51)
                    {
                        step.Enter(NeedleCleanStep.Step50);
                        PostUi(() => { lblMsg.Text = "检测到自动运行，已强制中止手动清洗！"; });
                        Logger.GetInstance().Error($"{para.Name} 手动清洗因整机转自动运行被中止");
                    }

                    NeedleCleanResult r = MainProcess.Logic_NeedleClean(step, para);

                    // 步骤跳转 / 信号计数变化 / 每 100ms 才回 UI 刷一次（耗时在这里刷）
                    if (step.Step != lastStep || step.SignalCount != lastSig
                        || (DateTime.Now - lastUiTime).TotalMilliseconds >= 100)
                    {
                        lastStep = step.Step;
                        lastSig = step.SignalCount;
                        lastUiTime = DateTime.Now;

                        NeedleCleanStep st = step.Step;
                        int sig = step.SignalCount;
                        int target = para.WipeSignalCount;
                        double el = (DateTime.Now - _manualStartTime).TotalSeconds;

                        PostUi(() =>
                        {
                            lblStep.Text = StepShow(st);
                            lblLoop.Text = sig + " / " + target;
                            lblElapsed.Text = el.ToString("0.0") + " s";
                            RefreshFlowBar();
                        });
                    }

                    if (r == NeedleCleanResult.Running || r == NeedleCleanResult.Wait)
                    {
                        Thread.Sleep(5);      // 5ms 一拍，和 Form_SemiAutomatic 一键流程一致
                        continue;
                    }

                    // 结束（DoneOK / DoneNG / Skip）
                    _manualRunning = false;
                    step.ManualMode = false;

                    bool ok = (r == NeedleCleanResult.DoneOK);
                    string msg = ok
                        ? $"清洗完成，擦洗信号 {step.SignalCount} 次"
                        : (string.IsNullOrEmpty(step.ErrorMsg) ? $"结束：{r}" : step.ErrorMsg);

                    if (ok) Logger.GetInstance().Info($"{para.Name} 手动一键清洗完成");
                    else Logger.GetInstance().Error($"{para.Name} 手动一键清洗失败：{r} {step.ErrorMsg}");

                    PostUi(() => ShowFlowFinished(ok, msg));
                    break;
                }
            }
            catch (ThreadAbortException)
            {
                // 线程被 Abort 时只能清标志，不再碰界面
                _manualRunning = false;
                if (step != null) step.ManualMode = false;
            }
            catch (Exception ex)
            {
                _manualRunning = false;
                if (step != null) step.ManualMode = false;
                Logger.GetInstance().Error($"{para.Name} 手动一键清洗线程异常", ex);
                string msg = "流程异常：" + ex.Message;
                PostUi(() => ShowFlowFinished(false, msg));
            }
        }

        /// <summary>2026-12-24 二次新增：流程结束（UI 线程）—— 恢复按钮、写结果/消息、刷步骤格</summary>
        private void ShowFlowFinished(bool ok, string msg)
        {
            btnRun.Enabled = true;
            btnAbort.Enabled = false;
            lblStep.Text = "空闲";
            lblResult.Text = ok ? "OK" : "NG";
            lblResult.ForeColor = ok ? Color.Green : Color.Red;
            lblMsg.Text = msg;
            RefreshFlowBar();
        }

        /// <summary>步骤格上色（颜色没变就不动，避免每 100ms 重绘闪一下）</summary>
        private static void SetFlowCell(Label c, Color back, Color fore)
        {
            if (c.BackColor != back) c.BackColor = back;
            if (c.ForeColor != fore) c.ForeColor = fore;
        }

        /// <summary>
        /// 2026-12-24 新增：切工位后把“手动一键运动”状态区刷成这个工位自己的运行状态。
        /// 三个工位各有自己的步骤对象（_step），切过来看到的是那个工位上次的结果/信号数，
        /// 不再残留上一个工位的“当前步骤 / 上次结果 / 消息”。
        /// </summary>
        private void ResetRunView()
        {
            if (_step == null || _para == null) return;

            lblElapsed.Text = "0.0 s";
            lblLoop.Text = $"{_step.SignalCount} / {_para.WipeSignalCount}";

            if (_step.Busy)
            {
                //===== 2026-12-24 二次修改：StepText → StepShow（StepN + 枚举原话）=====
                lblStep.Text = StepShow(_step.Step);
                lblResult.Text = "—";
                lblResult.ForeColor = Color.FromArgb(32, 32, 32);
                lblMsg.Text = "该工位清洗流程进行中";
            }
            else if (!string.IsNullOrEmpty(_step.ErrorMsg))
            {
                lblStep.Text = "空闲";
                lblResult.Text = "NG";
                lblResult.ForeColor = Color.Red;
                lblMsg.Text = _step.ErrorMsg;
            }
            else if (_step.Result)
            {
                lblStep.Text = "空闲";
                lblResult.Text = "OK";
                lblResult.ForeColor = Color.Green;
                lblMsg.Text = $"上次清洗完成，擦洗信号 {_step.SignalCount} 次";
            }
            else
            {
                lblStep.Text = "空闲";
                lblResult.Text = "—";
                lblResult.ForeColor = Color.FromArgb(32, 32, 32);
                lblMsg.Text = "未开始";
            }

            RefreshFlowBar();
        }

        #endregion

        #region ================= 定时器：只刷实时状态（轴坐标 / 灯 / 气缸窗），不再推进或刷新流程 =================

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                //===== 2026-12-24 二次修改：流程不再在 timer 里推进/刷新（改由线程 ManualCleanWorker + PostUi）=====
                // TickManualFlow();
                RefreshStatus();
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("针头清洗页定时刷新异常", ex);
            }
        }

        //===== 2026-12-24 二次修改：手动流程改由线程 ManualCleanWorker 推进，timer 里的 TickManualFlow 停用 =====
        //  （旧方法原文整段注释保留在下面）
        // /// <summary>手动流程推进：只有在本页启动过、且步骤对象不空闲时才调流程</summary>
        // private void TickManualFlow()
        // {
        //     if (!_manualRunning || _step == null || _para == null) return;
        //
        //     // 保护：万一有人切到自动运行，立即中止，避免手动流程和自动流程抢轴
        //     if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
        //     {
        //         _step.Enter(NeedleCleanStep.Step50);
        //         lblMsg.Text = "检测到自动运行，已强制中止手动清洗！";
        //         Logger.GetInstance().Error($"{_para.Name} 手动清洗因整机转自动运行被中止");
        //     }
        //
        //     NeedleCleanResult r = MainProcess.Logic_NeedleClean(_step, _para);
        //
        //     if (r == NeedleCleanResult.Running || r == NeedleCleanResult.Wait)
        //     {
        //         return;
        //     }
        //
        //     // 结束（DoneOK / DoneNG / Skip）
        //     _manualRunning = false;
        //     btnRun.Enabled = true;
        //     btnAbort.Enabled = false;
        //
        //     if (r == NeedleCleanResult.DoneOK)
        //     {
        //         lblResult.Text = "OK";
        //         lblResult.ForeColor = Color.Green;
        //         //===== 2026-11-26 修改：显示"擦洗信号 N 次"（原来是往复次数）=====
        //         lblMsg.Text = $"清洗完成，擦洗信号 {_step.SignalCount} 次";
        //         Logger.GetInstance().Info($"{_para.Name} 手动一键清洗完成");
        //     }
        //     else
        //     {
        //         lblResult.Text = "NG";
        //         lblResult.ForeColor = Color.Red;
        //         lblMsg.Text = string.IsNullOrEmpty(_step.ErrorMsg) ? $"结束：{r}" : _step.ErrorMsg;
        //         Logger.GetInstance().Error($"{_para.Name} 手动一键清洗失败：{r} {_step.ErrorMsg}");
        //     }
        //
        //     _step.ManualMode = false;
        // }

        private void RefreshStatus()
        {
            if (_para == null || _step == null) return;

            //===== 2026-12-24 二次修改：步骤/信号/耗时改由线程 ManualCleanWorker 里 PostUi 刷，这里不再刷 =====
            // 旧行（timer 里刷流程显示）：
            // lblStep.Text = _step.Busy ? StepText(_step.Step) : "空闲";
            // lblLoop.Text = $"{_step.SignalCount} / {_para.WipeSignalCount}";
            // lblElapsed.Text = _manualRunning
            //     ? (DateTime.Now - _manualStartTime).TotalSeconds.ToString("0.0") + " s"
            //     : "0.0 s";

            if (_para.AxisX != null) lblPosX.Text = _para.AxisX.m_NowPosMm.ToString("0.000");
            if (_para.AxisY != null) lblPosY.Text = _para.AxisY.m_NowPosMm.ToString("0.000");
            if (_para.AxisZ != null) lblPosZ.Text = _para.AxisZ.m_NowPosMm.ToString("0.000");
            if (_para.AxisR != null) lblPosR.Text = _para.AxisR.m_NowPosMm.ToString("0.000");

            // 气缸 / 擦洗信号 / 出胶状态
            if (_para.WipeCyl != null)
            {
                NeedleUiKit.SetLamp(lampCylM, _para.WipeCyl.InputM != null && _para.WipeCyl.InputM.Value);
                NeedleUiKit.SetLamp(lampCylO, _para.WipeCyl.InputO != null && _para.WipeCyl.InputO.Value);
            }
            //===== 2026-11-26 新增：擦洗（计长）信号灯 —— 电机转的时候能看到它闪 =====
            NeedleUiKit.SetLamp(lampSignal, WipeIndexOn);

            if (_para.OutDispenseStart != null)
            {
                NeedleUiKit.SetLamp(lampOutGlue, _para.OutDispenseStart.Value);
            }

            // 气缸窗状态刷新（它自己是公共窗口，需要外部驱动）
            if (_cylForm != null && MainData.MotionCard0 != null && MainData.MotionCard0.m_bInitOK)
            {
                _cylForm.ShowStatue();
            }

            //===== 2026-12-24 二次修改：步骤条改由流程线程在步骤跳转时刷（PostUi），timer 这里不再刷 =====
            // RefreshFlowBar();
        }

        #endregion
    }
}
