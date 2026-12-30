using MotionCardDll.YK;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// 针头对针 —— 单个工位的参数 / 手动调试页（A3、A6、B6 三页共用这一份代码）。
    ///
    /// 版面全部在 Form_NeedleAlignPara.Designer.cs 的三个页签里（控件名带 _A3/_A6/_B6 后缀），
    /// 所以在 VS 设计器里打开即可看到完整界面；本文件只放逻辑。
    /// 工位由 Form_NeedleAlignPara 在构造时指定。
    ///
    /// 页面内容：
    ///   1) 位置参数：对针位置 X/Y、对针下降 Z、安全高度 Z（等待 Z）；
    ///   2) 工艺参数：找针尖上抬行程/步距、X/Y 搜索范围、粗扫步距、精化精度、精化次数、到位偏差、超时、光纤取反；
    ///   3) 手动一键运动：【一键对针】把本工位步骤变量置到 Step0，定时器每拍调用
    ///      Logic_AutoA3NeedleAlign / Logic_AutoA6NeedleAlign / Logic_AutoB6NeedleAlign（非阻塞），
    ///      【中止】直接切到 Step60 让流程抬 Z 收尾，【复位状态】只清状态；
    ///   4) 结果区：针尖 X/Y/Z、偏差 X/Y/Z（相对基准）、两方向遮挡宽度、光纤实时状态；
    ///   5) 基准区（运行时生成的“基准值 / 偏差”面板）：基准 X/Y/Z + 偏差报警阈值 +
    ///      【保存为基准（当前值）】【清除基准】—— 第一次对针自动保存基准、偏差为 0，
    ///      之后每次都只跟基准做差（见 NeedleAlign_Define.cs 顶部说明）；
    ///   6) 内嵌 Form_AxisControlDefine（本工位 3~4 支轴的使能/Jog/绝对定位）。
    ///
    /// 注意：偏差只显示/提示，不自动补偿示教值 —— 是否补偿、补偿到哪，由工艺决定。
    /// </summary>
    public class NeedleAlignPage
    {
        #region ================= 字段 =================

        private NeedleAlignStation _station = NeedleAlignStation.A3;

        private NeedleAlignPara _para;
        private NeedleAlignState _state;

        private bool _manualRunning = false;
        private DateTime _manualStartTime = DateTime.MinValue;

        private Form_AxisControlDefine _axisForm;

        // 宿主页签与本页控件名后缀（由 Form 传入，三个工位共用这份逻辑）
        private readonly Control _root;
        private readonly string _suf;

        // 定时器自己建（窗体设计器里不再放 Timer 组件，否则三份会互相打架）
        private Timer timer1 = null;

        // ==== 基准/偏差面板（运行时生成，三页各一份，不占用设计器版面）====
        private GroupBox grpBase;
        private DevComponents.Editors.DoubleInput numBaseX;
        private DevComponents.Editors.DoubleInput numBaseY;
        private DevComponents.Editors.DoubleInput numBaseZ;
        private DevComponents.Editors.DoubleInput numOffsetTol;
        private Button btnSaveBaseline;
        private Button btnClearBaseline;
        private Label lblOffXVal;
        private Label lblOffYVal;
        private Label lblOffZVal;
        private Label lblNeedleZVal;        // 本次针尖 Z（生成在基准面板顶部）

        // ==== 以下控件由 LoadControls() 按“名字+后缀”从页签里取（不在本类创建）====
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.GroupBox grpPos;
        private System.Windows.Forms.Label lblCalbXCap;
        private DevComponents.Editors.DoubleInput numCalbX;
        private System.Windows.Forms.Button btnMoveCalbX;
        private System.Windows.Forms.Button btnTakeCalbX;
        private System.Windows.Forms.Label lblCalbYCap;
        private DevComponents.Editors.DoubleInput numCalbY;
        private System.Windows.Forms.Button btnMoveCalbY;
        private System.Windows.Forms.Button btnTakeCalbY;
        private System.Windows.Forms.Label lblCalbZCap;
        private DevComponents.Editors.DoubleInput numCalbZ;
        private System.Windows.Forms.Button btnMoveCalbZ;
        private System.Windows.Forms.Button btnTakeCalbZ;
        private System.Windows.Forms.Label lblSafeZCap;
        private DevComponents.Editors.DoubleInput numSafeZ;
        private System.Windows.Forms.Button btnMoveSafeZ;
        private System.Windows.Forms.Button btnTakeSafeZ;
        private System.Windows.Forms.GroupBox grpCraft;
        private System.Windows.Forms.Label lblMaxProbe;
        private DevComponents.Editors.DoubleInput numMaxProbe;
        private System.Windows.Forms.Label lblProbeStep;
        private DevComponents.Editors.DoubleInput numProbeStep;
        private System.Windows.Forms.Label lblXRange;
        private DevComponents.Editors.DoubleInput numXRange;
        private System.Windows.Forms.Label lblYRange;
        private DevComponents.Editors.DoubleInput numYRange;
        private System.Windows.Forms.Label lblCoarse;
        private DevComponents.Editors.DoubleInput numCoarse;
        private System.Windows.Forms.Label lblFine;
        private DevComponents.Editors.DoubleInput numFine;
        private System.Windows.Forms.Label lblRefineIter;
        private DevComponents.Editors.IntegerInput numRefineIter;
        private System.Windows.Forms.Label lblPosDev;
        private DevComponents.Editors.DoubleInput numPosDev;
        private System.Windows.Forms.Label lblInPosWait;
        private DevComponents.Editors.DoubleInput numInPosWait;
        private System.Windows.Forms.Label lblStepTimeout;
        private DevComponents.Editors.DoubleInput numStepTimeout;
        private System.Windows.Forms.CheckBox chkSensorReverse;
        private System.Windows.Forms.CheckBox chkCheckTaught;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.GroupBox grpRun;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnAbort;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblStepCap;
        private System.Windows.Forms.Label lblStep;
        private System.Windows.Forms.Label lblElapsedCap;
        private System.Windows.Forms.Label lblElapsed;
        private System.Windows.Forms.Label lblResultCap;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblMsgCap;
        private System.Windows.Forms.Label lblMsg;
        private System.Windows.Forms.GroupBox grpRes;
        private System.Windows.Forms.Label lblNeedleXCap;
        private System.Windows.Forms.Label lblNeedleX;
        private System.Windows.Forms.Label lblNeedleYCap;
        private System.Windows.Forms.Label lblNeedleY;
        private System.Windows.Forms.Label lblOffsetXCap;
        private System.Windows.Forms.Label lblOffsetX;
        private System.Windows.Forms.Label lblOffsetYCap;
        private System.Windows.Forms.Label lblOffsetY;
        private System.Windows.Forms.Label lblWidthXCap;
        private System.Windows.Forms.Label lblWidthX;
        private System.Windows.Forms.Label lblWidthYCap;
        private System.Windows.Forms.Label lblWidthY;
        private System.Windows.Forms.Label lblSensorXCap;
        private System.Windows.Forms.Label lampSensorX;
        private System.Windows.Forms.Label lblSensorYCap;
        private System.Windows.Forms.Label lampSensorY;
        private System.Windows.Forms.Label lblPosCap;
        private System.Windows.Forms.Label lblPosX;
        private System.Windows.Forms.Label lblPosY;
        private System.Windows.Forms.Label lblPosZ;
        private System.Windows.Forms.Label lblResNote;
        private System.Windows.Forms.Panel pnlAxis;
        private System.Windows.Forms.Label lblAxisPlaceholder;
        private System.Windows.Forms.Label lblAxisTip;
        private System.Windows.Forms.Label lblNote;

        #endregion

        #region ================= 构造 / 绑定工位 =================

        /// <summary>
        /// 运行时用：接管某个页签里已经由窗体设计器摆好的控件，并绑定到指定工位。
        /// 控件按“名字 + 后缀”在页签内查找（见 LoadControls），三个工位共用这一份逻辑。
        /// </summary>
        /// <param name="station">本页对应的工位</param>
        /// <param name="root">宿主页签（窗体设计器创建的 TabPage）</param>
        /// <param name="suffix">本页控件名后缀，如 "_A3"</param>
        public NeedleAlignPage(NeedleAlignStation station, Control root, string suffix)
        {
            _root = root;
            _suf = suffix == null ? string.Empty : suffix;

            LoadControls();
            BuildBaselinePanel();

            timer1 = new Timer();
            timer1.Interval = 100;
            timer1.Tick += timer1_Tick;
            timer1.Start();

            Bind(station);
        }

        /// <summary>绑定到某个工位：取工艺参数与运行状态、刷新标题与轴名、内嵌轴操作窗、启动定时器</summary>
        public void Bind(NeedleAlignStation station)
        {
            _station = station;

            try
            {
                _para = NeedlePara.AlignPara(station);
                _state = NeedlePara.AlignState(station);

                lblTitle.Text = NeedlePara.StationTitle(StationId) + " —— 针头对针";

                SetMoveButtonsEnabled(btnMoveCalbX, btnTakeCalbX, AxisX);
                SetMoveButtonsEnabled(btnMoveCalbY, btnTakeCalbY, AxisY);
                SetMoveButtonsEnabled(btnMoveCalbZ, btnTakeCalbZ, AxisZ);
                SetMoveButtonsEnabled(btnMoveSafeZ, btnTakeSafeZ, AxisZ);

                YKAxis[] axes = BuildAxisArray();
                if (axes.Length > 0)
                {
                    _axisForm = new Form_AxisControlDefine(axes);
                    EmbedForm(pnlAxis, _axisForm, lblAxisPlaceholder);
                }

                ShowParaToUi();

                if (!timer1.Enabled) timer1.Start();
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("针头对针页绑定工位失败", ex);
                NeedleUiKit.ShowBuildError(_root, ex);
            }
        }

        private int StationId { get { return (int)_station; } }

        #endregion

        /// <summary>
        /// 把本页需要的控件从宿主页签里取出来（名字 + 后缀）。
        /// 不用 null 检查到处写——后面每个用法都已经判空。
        /// </summary>
        private void LoadControls()
        {
            lblTitle = C<System.Windows.Forms.Label>("lblTitle");
            lblHint = C<System.Windows.Forms.Label>("lblHint");
            grpPos = C<System.Windows.Forms.GroupBox>("grpPos");
            lblCalbXCap = C<System.Windows.Forms.Label>("lblCalbXCap");
            numCalbX = C<DevComponents.Editors.DoubleInput>("numCalbX");
            btnMoveCalbX = C<System.Windows.Forms.Button>("btnMoveCalbX");
            btnTakeCalbX = C<System.Windows.Forms.Button>("btnTakeCalbX");
            lblCalbYCap = C<System.Windows.Forms.Label>("lblCalbYCap");
            numCalbY = C<DevComponents.Editors.DoubleInput>("numCalbY");
            btnMoveCalbY = C<System.Windows.Forms.Button>("btnMoveCalbY");
            btnTakeCalbY = C<System.Windows.Forms.Button>("btnTakeCalbY");
            lblCalbZCap = C<System.Windows.Forms.Label>("lblCalbZCap");
            numCalbZ = C<DevComponents.Editors.DoubleInput>("numCalbZ");
            btnMoveCalbZ = C<System.Windows.Forms.Button>("btnMoveCalbZ");
            btnTakeCalbZ = C<System.Windows.Forms.Button>("btnTakeCalbZ");
            lblSafeZCap = C<System.Windows.Forms.Label>("lblSafeZCap");
            numSafeZ = C<DevComponents.Editors.DoubleInput>("numSafeZ");
            btnMoveSafeZ = C<System.Windows.Forms.Button>("btnMoveSafeZ");
            btnTakeSafeZ = C<System.Windows.Forms.Button>("btnTakeSafeZ");
            grpCraft = C<System.Windows.Forms.GroupBox>("grpCraft");
            lblMaxProbe = C<System.Windows.Forms.Label>("lblMaxProbe");
            numMaxProbe = C<DevComponents.Editors.DoubleInput>("numMaxProbe");
            lblProbeStep = C<System.Windows.Forms.Label>("lblProbeStep");
            numProbeStep = C<DevComponents.Editors.DoubleInput>("numProbeStep");
            lblXRange = C<System.Windows.Forms.Label>("lblXRange");
            numXRange = C<DevComponents.Editors.DoubleInput>("numXRange");
            lblYRange = C<System.Windows.Forms.Label>("lblYRange");
            numYRange = C<DevComponents.Editors.DoubleInput>("numYRange");
            lblCoarse = C<System.Windows.Forms.Label>("lblCoarse");
            numCoarse = C<DevComponents.Editors.DoubleInput>("numCoarse");
            lblFine = C<System.Windows.Forms.Label>("lblFine");
            numFine = C<DevComponents.Editors.DoubleInput>("numFine");
            lblRefineIter = C<System.Windows.Forms.Label>("lblRefineIter");
            numRefineIter = C<DevComponents.Editors.IntegerInput>("numRefineIter");
            lblPosDev = C<System.Windows.Forms.Label>("lblPosDev");
            numPosDev = C<DevComponents.Editors.DoubleInput>("numPosDev");
            lblInPosWait = C<System.Windows.Forms.Label>("lblInPosWait");
            numInPosWait = C<DevComponents.Editors.DoubleInput>("numInPosWait");
            lblStepTimeout = C<System.Windows.Forms.Label>("lblStepTimeout");
            numStepTimeout = C<DevComponents.Editors.DoubleInput>("numStepTimeout");
            chkSensorReverse = C<System.Windows.Forms.CheckBox>("chkSensorReverse");
            chkCheckTaught = C<System.Windows.Forms.CheckBox>("chkCheckTaught");
            btnSave = C<System.Windows.Forms.Button>("btnSave");
            btnReload = C<System.Windows.Forms.Button>("btnReload");
            btnRefresh = C<System.Windows.Forms.Button>("btnRefresh");
            grpRun = C<System.Windows.Forms.GroupBox>("grpRun");
            btnRun = C<System.Windows.Forms.Button>("btnRun");
            btnAbort = C<System.Windows.Forms.Button>("btnAbort");
            btnReset = C<System.Windows.Forms.Button>("btnReset");
            lblStepCap = C<System.Windows.Forms.Label>("lblStepCap");
            lblStep = C<System.Windows.Forms.Label>("lblStep");
            lblElapsedCap = C<System.Windows.Forms.Label>("lblElapsedCap");
            lblElapsed = C<System.Windows.Forms.Label>("lblElapsed");
            lblResultCap = C<System.Windows.Forms.Label>("lblResultCap");
            lblResult = C<System.Windows.Forms.Label>("lblResult");
            lblMsgCap = C<System.Windows.Forms.Label>("lblMsgCap");
            lblMsg = C<System.Windows.Forms.Label>("lblMsg");
            grpRes = C<System.Windows.Forms.GroupBox>("grpRes");
            lblNeedleXCap = C<System.Windows.Forms.Label>("lblNeedleXCap");
            lblNeedleX = C<System.Windows.Forms.Label>("lblNeedleX");
            lblNeedleYCap = C<System.Windows.Forms.Label>("lblNeedleYCap");
            lblNeedleY = C<System.Windows.Forms.Label>("lblNeedleY");
            lblOffsetXCap = C<System.Windows.Forms.Label>("lblOffsetXCap");
            lblOffsetX = C<System.Windows.Forms.Label>("lblOffsetX");
            lblOffsetYCap = C<System.Windows.Forms.Label>("lblOffsetYCap");
            lblOffsetY = C<System.Windows.Forms.Label>("lblOffsetY");
            lblWidthXCap = C<System.Windows.Forms.Label>("lblWidthXCap");
            lblWidthX = C<System.Windows.Forms.Label>("lblWidthX");
            lblWidthYCap = C<System.Windows.Forms.Label>("lblWidthYCap");
            lblWidthY = C<System.Windows.Forms.Label>("lblWidthY");
            lblSensorXCap = C<System.Windows.Forms.Label>("lblSensorXCap");
            lampSensorX = C<System.Windows.Forms.Label>("lampSensorX");
            lblSensorYCap = C<System.Windows.Forms.Label>("lblSensorYCap");
            lampSensorY = C<System.Windows.Forms.Label>("lampSensorY");
            lblPosCap = C<System.Windows.Forms.Label>("lblPosCap");
            lblPosX = C<System.Windows.Forms.Label>("lblPosX");
            lblPosY = C<System.Windows.Forms.Label>("lblPosY");
            lblPosZ = C<System.Windows.Forms.Label>("lblPosZ");
            lblResNote = C<System.Windows.Forms.Label>("lblResNote");
            pnlAxis = C<System.Windows.Forms.Panel>("pnlAxis");
            lblAxisPlaceholder = C<System.Windows.Forms.Label>("lblAxisPlaceholder");
            lblAxisTip = C<System.Windows.Forms.Label>("lblAxisTip");
            lblNote = C<System.Windows.Forms.Label>("lblNote");
        }

        /// <summary>在页签内按名字查控件（含子容器）；找不到返回 null</summary>
        private T C<T>(string name) where T : class
        {
            if (_root == null) return null;
            Control[] a = _root.Controls.Find(name + _suf, true);
            return a.Length > 0 ? a[0] as T : null;
        }

        #region ================= 基准 / 偏差面板（运行时生成，不占设计器版面） =================

        /// <summary>
        /// 在页签右侧生成"基准值 / 偏差"面板。
        /// 这块内容是本次新加的（第一次对针存基准、之后只跟基准做差），
        /// 为了不动三页的设计器版面，统一在运行时按工位各生成一份。
        /// </summary>
        private void BuildBaselinePanel()
        {
            if (_root == null || grpBase != null) return;

            try
            {
                grpBase = new GroupBox();
                grpBase.Text = "基准值 / 偏差（mm）";
                grpBase.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
                grpBase.ForeColor = Color.FromArgb(32, 32, 32);
                grpBase.BackColor = Color.White;
                grpBase.Location = new Point(1206, 62);
                grpBase.Size = new Size(288, 372);
                _root.Controls.Add(grpBase);

                // ---- 本次针尖 Z（X/Y 在左边结果区已经有，这里只补 Z）----
                AddCap(grpBase, "本次针尖 Z", 12, 24, 100);
                lblNeedleZVal = AddVal(grpBase, "—", 120, 24, 150);

                // ---- 基准值：可手工微调，保存后生效 ----
                AddCap(grpBase, "基准 X", 12, 50, 100);
                numBaseX = AddNum(grpBase, 120, 50, 150);

                AddCap(grpBase, "基准 Y", 12, 78, 100);
                numBaseY = AddNum(grpBase, 120, 78, 150);

                AddCap(grpBase, "基准 Z", 12, 106, 100);
                numBaseZ = AddNum(grpBase, 120, 106, 150);

                btnSaveBaseline = AddButton(grpBase, "保存为基准（当前值）", 12, 140, 180);
                btnSaveBaseline.Click += btn_SaveBaseline_Click;

                btnClearBaseline = AddButton(grpBase, "清除基准", 196, 140, 78);
                btnClearBaseline.Click += btn_ClearBaseline_Click;

                // ---- 偏差（本次 - 基准）----
                Label cap = new Label();
                cap.AutoSize = false;
                cap.BackColor = Color.Transparent;
                cap.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
                cap.ForeColor = Color.FromArgb(26, 52, 84);
                cap.Location = new Point(12, 176);
                cap.Size = new Size(260, 20);
                cap.Text = "偏差（本次 − 基准）";
                cap.TextAlign = ContentAlignment.MiddleLeft;
                grpBase.Controls.Add(cap);

                AddCap(grpBase, "偏差 X", 12, 200, 72);
                lblOffXVal = AddVal(grpBase, "—", 88, 200, 180);

                AddCap(grpBase, "偏差 Y", 12, 226, 72);
                lblOffYVal = AddVal(grpBase, "—", 88, 226, 180);

                AddCap(grpBase, "偏差 Z", 12, 252, 72);
                lblOffZVal = AddVal(grpBase, "—", 88, 252, 180);

                // ---- 偏差报警阈值 ----
                AddCap(grpBase, "偏差报警阈值", 12, 282, 110);
                numOffsetTol = AddNum(grpBase, 126, 282, 90);

                // ---- 说明 ----
                Label tip = new Label();
                tip.AutoSize = false;
                tip.BackColor = Color.Transparent;
                tip.Font = new Font("微软雅黑", 8.5F);
                tip.ForeColor = Color.DimGray;
                tip.Location = new Point(12, 310);
                tip.Size = new Size(264, 56);
                tip.Text = "第一次对针：测量值直接存成基准，偏差为 0。\r\n" +
                           "之后每次只跟基准做差，超阈值只报警不改基准。\r\n" +
                           "换针 / 重做基准后点【保存为基准（当前值）】。";
                tip.TextAlign = ContentAlignment.TopLeft;
                grpBase.Controls.Add(tip);

                // 右侧那段"原理说明"往下挪，别被新面板压住
                if (lblNote != null)
                {
                    lblNote.Location = new Point(1206, 442);
                    lblNote.Size = new Size(288, 190);
                    lblNote.Text =
                        "对针动作顺序（流程内部）：\r\n" +
                        "1) Z 抬到安全高度，X/Y 先走到对针位置；\r\n" +
                        "2) Z 再降到对针下降位（CalbNeedleZ），此时针\r\n" +
                        "   尖已经插进 X/Y 两路光纤的光路里；\r\n" +
                        "3) 分别移动 X、再移动 Y：粗扫找到光纤被遮挡的\r\n" +
                        "   区间，二分精化左右边界，中点即该方向中心；\r\n" +
                        "4) XY 都归中后，向上抬 Z，直到两路光纤都脱离\r\n" +
                        "   → 这一点就是针尖 Z；\r\n" +
                        "5) 输出本次针尖 XYZ，并与基准做差得到偏差。\r\n\r\n" +
                        "搜索范围要包住针尖实际偏差，否则报「未检测到针」。";
                }
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("针头对针页生成基准/偏差面板失败", ex);
            }
        }

        private static Label AddCap(Control host, string text, int x, int y, int w)
        {
            Label lbl = new Label();
            lbl.AutoSize = false;
            lbl.BackColor = Color.Transparent;
            lbl.Font = new Font("微软雅黑", 9F);
            lbl.ForeColor = Color.FromArgb(32, 32, 32);
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(w, 22);
            lbl.Text = text;
            lbl.TextAlign = ContentAlignment.MiddleLeft;
            host.Controls.Add(lbl);
            return lbl;
        }

        private static Label AddVal(Control host, string text, int x, int y, int w)
        {
            Label lbl = new Label();
            lbl.AutoSize = false;
            lbl.BackColor = Color.Transparent;
            lbl.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(32, 32, 32);
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(w, 22);
            lbl.Text = text;
            lbl.TextAlign = ContentAlignment.MiddleLeft;
            host.Controls.Add(lbl);
            return lbl;
        }

        private static Button AddButton(Control host, string text, int x, int y, int w)
        {
            Button btn = new Button();
            btn.Location = new Point(x, y);
            btn.Size = new Size(w, 28);
            btn.Text = text;
            btn.Font = new Font("微软雅黑", 9F);
            btn.UseVisualStyleBackColor = true;
            host.Controls.Add(btn);
            return btn;
        }

        private static DevComponents.Editors.DoubleInput AddNum(Control host, int x, int y, int w)
        {
            DevComponents.Editors.DoubleInput num = new DevComponents.Editors.DoubleInput();
            ((System.ComponentModel.ISupportInitialize)num).BeginInit();
            num.BackColor = Color.White;
            num.DisplayFormat = "0.000";
            num.ForeColor = Color.Black;
            num.FreeTextEntryMode = true;
            num.Increment = 0.01D;
            num.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Left;
            num.Location = new Point(x, y);
            num.MaxValue = 999999D;
            num.MinValue = -999999D;
            num.Size = new Size(w, 24);
            num.TabIndex = 0;
            ((System.ComponentModel.ISupportInitialize)num).EndInit();
            host.Controls.Add(num);
            return num;
        }

        /// <summary>基准值 / 偏差 / 阈值 → 界面</summary>
        private void ShowBaselineToUi()
        {
            if (_state == null) return;
            try
            {
                numBaseX.Value = _state.BaselineX;
                numBaseY.Value = _state.BaselineY;
                numBaseZ.Value = _state.BaselineZ;
                if (_para != null) numOffsetTol.Value = _para.OffsetTolerance;

                lblNeedleZVal.Text = _state.HasResult ? _state.NeedleZ.ToString("0.000") : "—";
                lblNeedleZVal.ForeColor = Color.FromArgb(32, 32, 32);

                ShowOffset(lblOffXVal, _state, _state.OffsetX);
                ShowOffset(lblOffYVal, _state, _state.OffsetY);
                ShowOffset(lblOffZVal, _state, _state.OffsetZ);

                if (!_state.HasBaseline)
                {
                    lblNeedleZVal.Text = "（还没有基准）";
                    lblNeedleZVal.ForeColor = Color.DimGray;
                }
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("针头对针页显示基准/偏差失败", ex);
            }
        }

        private static void ShowOffset(Label lbl, NeedleAlignState s, double v)
        {
            if (lbl == null || s == null) return;

            if (!s.HasResult && !s.HasBaseline)
            {
                lbl.Text = "—";
                lbl.ForeColor = Color.DimGray;
                return;
            }
            lbl.Text = v.ToString("+0.000;-0.000;0.000");
            lbl.ForeColor = (s.HasBaseline && s.OutOfTolerance) ? Color.Red : Color.FromArgb(0, 100, 0);
        }

        /// <summary>界面 → 基准值 / 偏差阈值</summary>
        private void GetBaselineFromUi()
        {
            if (_state == null) return;

            bool changed = false;
            changed |= SetBaselineField("针头对针—基准X", _state.BaselineX, (double)numBaseX.Value, v => _state.BaselineX = v);
            changed |= SetBaselineField("针头对针—基准Y", _state.BaselineY, (double)numBaseY.Value, v => _state.BaselineY = v);
            changed |= SetBaselineField("针头对针—基准Z", _state.BaselineZ, (double)numBaseZ.Value, v => _state.BaselineZ = v);

            // 手工填了基准就当作"已有基准"，否则下一次对针会把它当第一次又覆盖掉
            if (changed) _state.HasBaseline = true;

            if (_para != null)
                RecordChange("针头对针—偏差报警阈值", _para.OffsetTolerance, (double)numOffsetTol.Value,
                    v => _para.OffsetTolerance = v);
        }

        private static bool SetBaselineField(string name, double oldVal, double newVal, Action<double> setter)
        {
            if (Math.Abs(oldVal - newVal) < 0.0000001) return false;
            try
            {
                Form_Main.Instance().AddModifyRecord(name, oldVal.ToString("0.000"), newVal.ToString("0.000"));
            }
            catch
            {
            }
            if (setter != null) setter(newVal);
            return true;
        }

        #endregion

        #region ================= 版面相关小工具 =================

        /// <summary>把轴操作窗嵌进宿主 Panel：先清掉设计器里的占位文字，再按子窗体自身尺寸居中</summary>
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
                child.Parent = _root;
                host.Controls.Add(child);
                child.Location = new Point(
                    Math.Max(0, (host.Width - child.Width) / 2),
                    Math.Max(0, (host.Height - child.Height) / 2));
                child.Show();
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("针头对针页嵌入轴操作窗口失败", ex);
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
            return list.ToArray();
        }

        //===== 2026-11-26 修改：轴 / 光纤 / 位置不再放在 NeedleAlignPara 里，页面按工位直接读
        //      MainData（轴、光纤）与 AStaionPos / BStaionPos（示教位置），与自动流程同一口径。
        private YKAxis AxisX
        {
            get
            {
                switch (StationId)
                {
                    case 3: return MainData.LeftDownGreaseX;
                    case 6: return MainData.LeftUpGreaseX;
                    case 16: return MainData.RightGlueX;
                }
                return null;
            }
        }

        private YKAxis AxisY
        {
            get
            {
                switch (StationId)
                {
                    case 3: return MainData.LeftDownGreaseY;
                    case 6: return MainData.LeftUpGreaseY;
                    case 16: return MainData.RightGlueY;
                }
                return null;
            }
        }

        private YKAxis AxisZ
        {
            get
            {
                switch (StationId)
                {
                    case 3: return MainData.LeftDownGreaseZ;
                    case 6: return MainData.LeftUpGreaseZ;
                    case 16: return MainData.RightGlueZ;
                }
                return null;
            }
        }

        /// <summary>X 对针光纤（null = 该工位没绑）</summary>
        private YKInput SensorX
        {
            get
            {
                switch (StationId)
                {
                    case 3: return MainData.Input_左下层擦脂X对针;
                    case 6: return MainData.Input_左上层擦脂X对针;
                    case 16: return MainData.Input_右点胶X对针;
                }
                return null;
            }
        }

        /// <summary>Y 对针光纤（null = 该工位没绑）</summary>
        private YKInput SensorY
        {
            get
            {
                switch (StationId)
                {
                    case 3: return MainData.Input_左下层擦脂Y对针;
                    case 6: return MainData.Input_左上层擦脂Y对针;
                    case 16: return MainData.Input_右点胶Y对针;
                }
                return null;
            }
        }

        /// <summary>X 光纤是否压住针（含 SensorReverse 取反）</summary>
        private bool SensorXOn
        {
            get { return SensorX != null && (SensorX.Value != (_para != null && _para.SensorReverse)); }
        }

        /// <summary>Y 光纤是否压住针（含 SensorReverse 取反）</summary>
        private bool SensorYOn
        {
            get { return SensorY != null && (SensorY.Value != (_para != null && _para.SensorReverse)); }
        }

        /// <summary>按钮 Tag → 数值框（按钮在设计器里已经把 Tag 设成 "CalbX" 这样的键）</summary>
        private DevComponents.Editors.DoubleInput GetPosInput(string key)
        {
            switch (key)
            {
                case "CalbX": return numCalbX;
                case "CalbY": return numCalbY;
                case "CalbZ": return numCalbZ;
                case "SafeZ": return numSafeZ;
            }
            return null;
        }

        private YKAxis GetPosAxis(string key)
        {
            switch (key)
            {
                case "CalbX": return AxisX;
                case "CalbY": return AxisY;
                case "CalbZ": return AxisZ;
                case "SafeZ": return AxisZ;
            }
            return null;
        }

        private static string GetPosName(string key)
        {
            switch (key)
            {
                case "CalbX": return "校验位X";
                case "CalbY": return "校验位Y";
                case "CalbZ": return "校验安全Z";
                case "SafeZ": return "安全高度Z";
            }
            return key;
        }

        #endregion

        #region ================= 参数 ↔ 界面 =================

        //===== 2026-11-26 修改：对针参数对象里不再存位置，页面统一按工位读写工位示教值
        //      （AStaionPos / BStaionPos → StationPara.ini），流程里读的也是这三个字段。

        /// <summary>对针位置 X（CalbNeedleX）</summary>
        private double CalbNeedleX
        {
            get
            {
                switch (StationId)
                {
                    case 3: return AStaionPos.A3Glue.CalbNeedleX;
                    case 6: return AStaionPos.A6Grease.CalbNeedleX;
                    case 16: return BStaionPos.B6Grease.CalbNeedleX;
                }
                return 0;
            }
            set
            {
                switch (StationId)
                {
                    case 3: AStaionPos.A3Glue.CalbNeedleX = value; break;
                    case 6: AStaionPos.A6Grease.CalbNeedleX = value; break;
                    case 16: BStaionPos.B6Grease.CalbNeedleX = value; break;
                }
            }
        }

        /// <summary>对针位置 Y（CalbNeedleY）</summary>
        private double CalbNeedleY
        {
            get
            {
                switch (StationId)
                {
                    case 3: return AStaionPos.A3Glue.CalbNeedleY;
                    case 6: return AStaionPos.A6Grease.CalbNeedleY;
                    case 16: return BStaionPos.B6Grease.CalbNeedleY;
                }
                return 0;
            }
            set
            {
                switch (StationId)
                {
                    case 3: AStaionPos.A3Glue.CalbNeedleY = value; break;
                    case 6: AStaionPos.A6Grease.CalbNeedleY = value; break;
                    case 16: BStaionPos.B6Grease.CalbNeedleY = value; break;
                }
            }
        }

        /// <summary>对针下降 Z（CalbNeedleZ）：针尖要降到这个位置才能插进光纤</summary>
        //===== 2026-11-26 修改：属性名由 CalbZ 改为 CalbNeedleZ，与工位参数字段名 / 流程里的叫法一致
        //      （原来是 CalbZ，下面 btn_Run_Click 里校验"下降Z 是否比安全Z 低"用的是 CalbNeedleZ，编译报 CS0103）=====
        private double CalbNeedleZ
        {
            get
            {
                switch (StationId)
                {
                    case 3: return AStaionPos.A3Glue.CalbNeedleZ;
                    case 6: return AStaionPos.A6Grease.CalbNeedleZ;
                    case 16: return BStaionPos.B6Grease.CalbNeedleZ;
                }
                return 0;
            }
            set
            {
                switch (StationId)
                {
                    case 3: AStaionPos.A3Glue.CalbNeedleZ = value; break;
                    case 6: AStaionPos.A6Grease.CalbNeedleZ = value; break;
                    case 16: BStaionPos.B6Grease.CalbNeedleZ = value; break;
                }
            }
        }

        /// <summary>工位等待 Z（安全高度）：对针流程的 SafeZ 就是从它刷过来的，改要改到工位参数上</summary>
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

        public void ShowParaToUi()
        {
            if (_para == null) return;
            try
            {

                numCalbX.Value = CalbNeedleX;
                numCalbY.Value = CalbNeedleY;
                numCalbZ.Value = CalbNeedleZ;
                numSafeZ.Value = StationWaitZ;

                numMaxProbe.Value = _para.MaxProbeDistance;
                numProbeStep.Value = _para.ProbeStep;
                numXRange.Value = _para.XSearchRange;
                numYRange.Value = _para.YSearchRange;
                numCoarse.Value = _para.CoarseStep;
                numFine.Value = _para.FineStep;
                numRefineIter.Value = _para.RefineMaxIter;
                numPosDev.Value = _para.PosDeviation;
                numInPosWait.Value = _para.InPosWaitS;
                numStepTimeout.Value = _para.StepTimeoutS;
                chkSensorReverse.Checked = _para.SensorReverse;
                chkCheckTaught.Checked = _para.CheckPosTaught;

                ShowBaselineToUi();
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("针头对针参数显示失败", ex);
            }
        }

        public void GetParaFromUi()
        {
            if (_para == null) return;

            RecordChange("针头对针—对针位置X", CalbNeedleX, (double)numCalbX.Value, v => CalbNeedleX = v);
            RecordChange("针头对针—对针位置Y", CalbNeedleY, (double)numCalbY.Value, v => CalbNeedleY = v);
            RecordChange("针头对针—对针下降Z", CalbNeedleZ, (double)numCalbZ.Value, v => CalbNeedleZ = v);
            RecordChange("针头对针—安全高度Z", StationWaitZ, (double)numSafeZ.Value,
                v => StationWaitZ = v);      // 直接改工位 WaitZ，保存才会落进 StationPara.ini

            RecordChange("针头对针—最大下探距离", _para.MaxProbeDistance, (double)numMaxProbe.Value, v => _para.MaxProbeDistance = v);
            RecordChange("针头对针—下探步距", _para.ProbeStep, (double)numProbeStep.Value, v => _para.ProbeStep = v);
            RecordChange("针头对针—X搜索范围", _para.XSearchRange, (double)numXRange.Value, v => _para.XSearchRange = v);
            RecordChange("针头对针—Y搜索范围", _para.YSearchRange, (double)numYRange.Value, v => _para.YSearchRange = v);
            RecordChange("针头对针—粗扫步距", _para.CoarseStep, (double)numCoarse.Value, v => _para.CoarseStep = v);
            RecordChange("针头对针—精化精度", _para.FineStep, (double)numFine.Value, v => _para.FineStep = v);
            RecordChange("针头对针—精化次数", _para.RefineMaxIter, (double)numRefineIter.Value, v => _para.RefineMaxIter = (int)v);
            RecordChange("针头对针—到位偏差", _para.PosDeviation, (double)numPosDev.Value, v => _para.PosDeviation = v);
            RecordChange("针头对针—到位等待", _para.InPosWaitS, (double)numInPosWait.Value, v => _para.InPosWaitS = v);
            RecordChange("针头对针—单步超时", _para.StepTimeoutS, (double)numStepTimeout.Value, v => _para.StepTimeoutS = v);

            if (_para.SensorReverse != chkSensorReverse.Checked)
            {
                Form_Main.Instance().AddModifyRecord("针头对针—光纤取反", _para.SensorReverse, chkSensorReverse.Checked);
                _para.SensorReverse = chkSensorReverse.Checked;
            }
            if (_para.CheckPosTaught != chkCheckTaught.Checked)
            {
                Form_Main.Instance().AddModifyRecord("针头对针—未示教保护", _para.CheckPosTaught, chkCheckTaught.Checked);
                _para.CheckPosTaught = chkCheckTaught.Checked;
            }

            GetBaselineFromUi();
        }

        private void RecordChange(string name, double oldVal, double newVal, Action<double> setter)
        {
            if (Math.Abs(oldVal - newVal) < 0.0000001) return;
            try
            {
                Form_Main.Instance().AddModifyRecord(name, oldVal.ToString("0.000"), newVal.ToString("0.000"));
            }
            catch
            {
            }
            if (setter != null) setter(newVal);
        }

        #endregion

        #region ================= 按钮 =================

        public void btn_Save_Click(object sender, EventArgs e)
        {
            if (_para == null) return;

            GetParaFromUi();

            bool posOk = NeedlePara.WriteStationPos(StationId);
            bool craftOk = NeedlePara.SaveAlign(_station);
            bool baseOk = NeedlePara.SaveBaseline(_station, _state);

            if (posOk && craftOk && baseOk)
            {
                Logger.GetInstance().Info($"{_para.Name} 参数已保存");
                C_MessageBoxTimeOut.Show("参数保存成功（含基准值）", "提示", 700);
                ShowBaselineToUi();
            }
            else
            {
                Form_Main.Instance().ShowMessage($"参数保存失败：位置={posOk}，工艺={craftOk}，基准={baseOk}");
            }
        }

        public void btn_Reload_Click(object sender, EventArgs e)
        {
            if (_para == null) return;

            NeedlePara.ReadStationPos(StationId);
            NeedlePara.LoadAlign(_station);
            ShowParaToUi();
            C_MessageBoxTimeOut.Show("已从文件重新加载", "提示", 700);
        }

        public void btn_Refresh_Click(object sender, EventArgs e)
        {
            ShowParaToUi();
        }

        /// <summary>【保存为基准（当前值）】：把最近一次对针测出的针尖 XYZ 存成新基准，偏差归零</summary>
        private void btn_SaveBaseline_Click(object sender, EventArgs e)
        {
            if (_state == null) return;

            if (!_state.HasResult)
            {
                Form_Main.Instance().ShowMessage("还没有对针结果，先跑一次【一键对针】再保存基准。");
                return;
            }
            if (NeedlePara.AlignBusy(_station))
            {
                Form_Main.Instance().ShowMessage("对针流程正在运行，请等结束后再保存基准。");
                return;
            }

            if (MessageBox.Show(_root,
                    $"把最近一次测量值保存为新基准？\r\n\r\n" +
                    $"针尖  X={_state.NeedleX:F3}  Y={_state.NeedleY:F3}  Z={_state.NeedleZ:F3}\r\n" +
                    $"旧基准 X={_state.BaselineX:F3}  Y={_state.BaselineY:F3}  Z={_state.BaselineZ:F3}\r\n\r\n" +
                    "保存后偏差全部归 0（换针 / 重做标定时才这么做）。",
                    "保存基准确认", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            _state.BaselineX = _state.NeedleX;
            _state.BaselineY = _state.NeedleY;
            _state.BaselineZ = _state.NeedleZ;
            _state.HasBaseline = true;
            _state.OffsetX = 0;
            _state.OffsetY = 0;
            _state.OffsetZ = 0;
            _state.OutOfTolerance = false;

            bool ok = NeedlePara.SaveBaseline(_station, _state);
            ShowBaselineToUi();

            C_MessageBoxTimeOut.Show(ok ? "基准已保存，偏差归 0" : "基准保存失败，详见日志", "提示", 900);
        }

        /// <summary>【清除基准】：清掉基准，下一次对针会重新把测量值存成基准（偏差全 0）</summary>
        private void btn_ClearBaseline_Click(object sender, EventArgs e)
        {
            if (_state == null) return;

            if (MessageBox.Show(_root,
                    "清除基准后，下一次对针会把测量值重新保存成基准（偏差为 0）。\r\n确定清除吗？",
                    "清除基准确认", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            bool ok = NeedlePara.ClearBaseline(_station);
            ShowBaselineToUi();

            C_MessageBoxTimeOut.Show(ok ? "基准已清除" : "清除失败，详见日志", "提示", 900);
        }

        /// <summary>【移动】：轴走到输入框里的位置（四个坐标共用，靠按钮 Tag 区分）</summary>
        public void btn_Move_Click(object sender, EventArgs e)
        {
            string key = (sender as Control) == null ? null : (sender as Control).Tag as string;
            MoveAxisTo(GetPosAxis(key), GetPosInput(key), GetPosName(key));
        }

        /// <summary>【取当前】：把轴当前位置填进输入框</summary>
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
            if (_state != null && NeedlePara.AlignBusy(_station))
            {
                Form_Main.Instance().ShowMessage("对针流程正在执行，请先【中止】再操作！");
                return false;
            }
            return true;
        }

        #endregion

        #region ================= 一键对针 / 中止 / 复位 =================

        public void btn_Run_Click(object sender, EventArgs e)
        {
            if (_para == null || _state == null) return;
            if (!CheckManualReady()) return;

            GetParaFromUi();

            if (_para.CheckPosTaught && CalbNeedleX == 0 && CalbNeedleY == 0)
            {
                Form_Main.Instance().ShowMessage("对针位置 X/Y 全为 0（未示教），流程不会执行。请先示教并保存。");
                return;
            }
            if (_para.CheckPosTaught && (CalbNeedleZ - StationWaitZ) * _para.ZDownSign < 0.5)
            {
                Form_Main.Instance().ShowMessage(
                    $"对针下降 Z 未示教或方向不对（对针下降Z={CalbNeedleZ:F3}，安全高度Z={StationWaitZ:F3}）。\r\n" +
                    "对针下降 Z 必须比安全高度低 0.5mm 以上，否则针尖插不进光纤。请先示教并保存。");
                return;
            }
            if (SensorX == null || SensorY == null)
            {
                Form_Main.Instance().ShowMessage("X/Y 对针光纤没有绑定 IO，无法对针！");
                return;
            }

            if (MessageBox.Show(_root,
                    $"即将执行【{_para.Name}】：\r\n" +
                    $"① Z 抬到安全高度 {StationWaitZ:F3}，XY 走到对针位置 ({CalbNeedleX:F3}, {CalbNeedleY:F3})\r\n" +
                    $"② Z 降到对针下降位 {CalbNeedleZ:F3}\r\n" +
                    $"③ X 找中心（±{_para.XSearchRange:F3}）→ Y 找中心（±{_para.YSearchRange:F3}）\r\n" +
                    $"④ 向上抬 Z 找针尖（最多 {_para.MaxProbeDistance:F3}）\r\n\r\n" +
                    "请确认对针工装已就位、针头无残胶，然后点【是】开始。",
                    "一键对针确认", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            StartFlow();        // 清本次结果 + 置手动模式 + 步骤变量回 Step0

            _manualRunning = true;
            _manualStartTime = DateTime.Now;

            btnRun.Enabled = false;
            btnAbort.Enabled = true;
            lblMsg.Text = "已启动，Z 抬到安全高度…";
            Logger.GetInstance().Info($"{_para.Name} 手动一键对针启动");
        }

        public void btn_Abort_Click(object sender, EventArgs e)
        {
            if (_state == null || !NeedlePara.AlignBusy(_station)) return;

            if (MessageBox.Show(_root, "中止后 Z 会抬回安全高度，继续吗？", "中止确认",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            NeedlePara.SetStep(_station, NeedleAlignStep.Step60);
            lblMsg.Text = "已请求中止，正在抬 Z…";
            Logger.GetInstance().Warning($"{_para.Name} 手动对针被中止");
        }

        public void btn_Reset_Click(object sender, EventArgs e)
        {
            if (_state == null) return;
            if (NeedlePara.AlignBusy(_station))
            {
                Form_Main.Instance().ShowMessage("流程还在运行中，请先【中止】收尾，再复位状态！");
                return;
            }
            ResetFlow();
            _manualRunning = false;
            btnRun.Enabled = true;
            btnAbort.Enabled = false;
            lblStep.Text = "空闲";
            lblMsg.Text = "状态已复位";
        }

        #endregion

        #region ================= 流程启动 / 推进 / 复位（页面只做这三件事，动作全在 MainProcess） =================

        //===== 2026-11-26 修改：对针流程改成"一个工位一个 Logic 函数"后，页面不再持有状态机对象，
        //      只负责：StartFlow() 把步骤变量置到 Step0、TickFlow() 每拍调用本工位的 Logic 函数、
        //      ResetFlow() 把步骤变量置回 StepWait。和针头清洗页 / 自动流程的调法一致。

        /// <summary>启动本工位对针（手动调试用）：清结果 + 置手动模式 + 步骤变量回 Step0</summary>
        private void StartFlow()
        {
            _state.Reset();                                 // 清本次结果与扫描缓存（基准值不清）
            _state.ManualMode = true;                       // 手动模式：不受整机停止标志影响
            _state.ResultCode = NeedleAlignResult.Running;  // 页面等它变成 DoneOK / DoneNG
            NeedlePara.SetStep(_station, NeedleAlignStep.Step0);
        }

        /// <summary>复位本工位对针状态（只清状态，不动轴；轴靠【中止】抬回安全高度）</summary>
        private void ResetFlow()
        {
            _state.Reset();
            _state.ResultCode = NeedleAlignResult.Wait;
            NeedlePara.SetStep(_station, NeedleAlignStep.StepWait);
        }

        /// <summary>每拍推进本工位的对针流程（三个工位各一个 Logic 函数，这里只是按工位分派）</summary>
        private void TickFlow()
        {
            switch ((int)_station)
            {
                case 3: MainProcess.Logic_AutoA3NeedleAlign(); break;
                case 6: MainProcess.Logic_AutoA6NeedleAlign(); break;
                case 16: MainProcess.Logic_AutoB6NeedleAlign(); break;
            }
        }

        #endregion

        #region ================= 定时器 =================

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                TickManualFlow();
                RefreshStatus();
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("针头对针页定时刷新异常", ex);
            }
        }

        private void TickManualFlow()
        {
            if (!_manualRunning || _state == null || _para == null) return;

            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
            {
                NeedlePara.SetStep(_station, NeedleAlignStep.Step60);
                lblMsg.Text = "检测到自动运行，已强制中止手动对针！";
                Logger.GetInstance().Error($"{_para.Name} 手动对针因整机转自动运行被中止");
            }

            TickFlow();
            NeedleAlignResult r = _state.ResultCode;

            if (r == NeedleAlignResult.Running || r == NeedleAlignResult.Wait) return;

            _manualRunning = false;
            btnRun.Enabled = true;
            btnAbort.Enabled = false;

            if (r == NeedleAlignResult.DoneOK)
            {
                lblResult.Text = "OK";
                lblResult.ForeColor = _state.OutOfTolerance ? Color.OrangeRed : Color.Green;
                lblMsg.Text = $"对针完成：针尖 ({_state.NeedleX:F3}, {_state.NeedleY:F3}, {_state.NeedleZ:F3})，" +
                              $"偏差 ({_state.OffsetX:+0.000;-0.000;0.000}, " +
                              $"{_state.OffsetY:+0.000;-0.000;0.000}, {_state.OffsetZ:+0.000;-0.000;0.000})" +
                              (_state.HasBaseline && _state.OffsetX == 0 && _state.OffsetY == 0 && _state.OffsetZ == 0
                                  ? "（本次为首次对针，已保存基准）" : "");
                Logger.GetInstance().Info($"{_para.Name} 手动一键对针完成：X={_state.NeedleX:F3} Y={_state.NeedleY:F3} " +
                                          $"Z={_state.NeedleZ:F3} 偏差X={_state.OffsetX:F3} 偏差Y={_state.OffsetY:F3} 偏差Z={_state.OffsetZ:F3}");
            }
            else
            {
                lblResult.Text = "NG";
                lblResult.ForeColor = Color.Red;
                lblMsg.Text = string.IsNullOrEmpty(_state.ErrorMsg) ? $"结束：{r}" : _state.ErrorMsg;
                Logger.GetInstance().Error($"{_para.Name} 手动一键对针失败：{r} {_state.ErrorMsg}");
            }

            _state.ManualMode = false;
        }

        private void RefreshStatus()
        {
            if (_para == null || _state == null) return;

            // 步骤号来自 g_AutoXxNeedleAlignStep（-1 = 空闲），与自动流程看的是同一个变量
            NeedleAlignStep step = NeedlePara.StepOf(_station);
            lblStep.Text = step == NeedleAlignStep.StepWait ? "空闲" : $"{(int)step}  {step}";
            lblElapsed.Text = _manualRunning
                ? (DateTime.Now - _manualStartTime).TotalSeconds.ToString("0.0") + " s"
                : "0.0 s";

            // 结果（成功过才有值；未跑显示 —）
            bool hasResult = _state.HasResult;
            lblNeedleX.Text = hasResult ? _state.NeedleX.ToString("0.000") : "—";
            lblNeedleY.Text = hasResult ? _state.NeedleY.ToString("0.000") : "—";
            lblOffsetX.Text = hasResult ? _state.OffsetX.ToString("+0.000;-0.000;0.000") : "—";
            lblOffsetY.Text = hasResult ? _state.OffsetY.ToString("+0.000;-0.000;0.000") : "—";
            lblWidthX.Text = hasResult ? _state.NeedleWidthX.ToString("0.000") : "—";
            lblWidthY.Text = hasResult ? _state.NeedleWidthY.ToString("0.000") : "—";

            // 超差就标红，操作工一眼能看出来
            Color okColor = hasResult && _state.OutOfTolerance ? Color.Red : Color.FromArgb(32, 32, 32);
            lblOffsetX.ForeColor = okColor;
            lblOffsetY.ForeColor = okColor;

            // 基准区（针尖Z / 基准XYZ / 偏差XYZ）
            ShowBaselineToUi();

            NeedleUiKit.SetLamp(lampSensorX, SensorXOn);
            NeedleUiKit.SetLamp(lampSensorY, SensorYOn);

            if (AxisX != null) lblPosX.Text = "X: " + AxisX.m_NowPosMm.ToString("0.000");
            if (AxisY != null) lblPosY.Text = "Y: " + AxisY.m_NowPosMm.ToString("0.000");
            if (AxisZ != null) lblPosZ.Text = "Z: " + AxisZ.m_NowPosMm.ToString("0.000");
        }

        #endregion
    }
}
