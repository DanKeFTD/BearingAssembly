using MotionCardDll.YK;
using System;
using System.Drawing;
using System.Threading;              //===== 2026-12-24 修改：一键对针改线程驱动（Thread）=====
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// 针头对针参数窗口 —— 一个窗口，三个工位（A3 左下层涂脂针 / A6 左上层涂脂针 / B6 右点胶针）共用一份版面。
    ///
    /// ===== 2026-12-24 修改：三页签三套控件 → 一份版面 + 顶部三个按钮切工位（照清洗页 Form_NeedleCleanPara）=====
    /// 旧版：tabControl_Align 三个页签，每个页签放一套带 _A3/_A6/_B6 后缀的控件（三份界面复制），
    ///       逻辑在单独的 NeedleAlignPage 类里（_pageA3/_pageA6/_pageB6 各一个实例，按 sender 反查页签转发）。
    /// 新版：设计器只摆一份控件（名字不带后缀），顶部 btnStA3/btnStA6/btnStB6 切换工位：
    ///       点哪个按钮 → SwitchStation → Bind(station) 把这份版面重新绑到那个工位的
    ///       参数对象 / 状态对象 / 轴 / 轴操作窗口，界面数值跟着换。
    ///       NeedleAlignPage 类已删除，逻辑全部并入本类（partial class 本身）；
    ///       一键对针改线程驱动（ManualAlignWorker + PostUi），timer1 只刷实时状态（轴/光纤/结果/基准）。
    ///       对针流程（MainProcess.Logic_AutoXxNeedleAlign）和步骤跳转一点没改。
    ///       旧版原文保留在下面注释里，需要回退时对照 .workbuddy/tmp/bak_alignlayout_1224/。
    ///
    /// 页面内容：
    ///   1) 位置参数：对针位置 X/Y、对针下降 Z、安全高度 Z；
    ///   2) 工艺参数：找针尖上抬行程/步距、X/Y 搜索范围、粗扫步距、精化精度/次数、到位偏差、到位等待、超时、光纤取反、未示教保护；
    ///   3) 手动一键运动：【一键对针】起线程跑本工位 Logic 函数，【中止（抬 Z）】切 Step60 收尾，【复位状态】只清状态；
    ///   4) 对针结果 / 实时状态：针尖 X/Y、偏差 X/Y、遮挡宽度 X/Y、光纤灯、轴位置；
    ///   5) 基准值 / 偏差面板（运行时在右侧生成）：基准 X/Y/Z + 偏差报警阈值 + 保存为基准 / 清除基准；
    ///   6) 内嵌 Form_AxisControlDefine（本工位 3 支轴的使能/Jog/绝对定位）。
    ///
    /// 挂载位置：参数设置 → “针头对针参数”页签（Form_Main.Designer.cs 的 tabControlPanel4）。
    /// </summary>
    public partial class Form_NeedleAlignPara : Form
    {
        //===== 2026-12-24 修改：去掉 NeedleAlignPage 中间类，窗体本身就是页面逻辑 =====
        //  旧字段原文保留在下面注释里：
        // private NeedleAlignPage _pageA3;
        // private NeedleAlignPage _pageA6;
        // private NeedleAlignPage _pageB6;

        /// <summary>选中工位按钮的深蓝底（与设计器里 btnStA3 的初始 BackColor 一致）</summary>
        private static readonly Color StationBtnOnBack = Color.FromArgb(46, 98, 158);

        public Form_NeedleAlignPara()
        {
            InitializeComponent();

            // 设计器里只搭版面：不读参数文件、不绑工位（绑工位会碰轴/光纤对象，还会起定时器）
            if (NeedleUiKit.DesignTime) return;

            try
            {
                //===== 2026-12-24 修改：参数已在打开项目时由 MotPara.ReadStationPara → NeedlePara.ReadPara() 读一次，
                //  窗体不再自己读（旧行保留）=====
                // NeedlePara.EnsureLoaded();          // 工艺参数 → NeedlePara.ini

                //===== 2026-12-24 修改：不再 new NeedleAlignPage × 3，直接在窗体里生成基准面板、建 timer1 并绑定 A3 =====
                //  旧版：
                // _pageA3 = new NeedleAlignPage(NeedleAlignStation.A3, tabPage_AlignA3, "_A3");
                // _pageA6 = new NeedleAlignPage(NeedleAlignStation.A6, tabPage_AlignA6, "_A6");
                // _pageB6 = new NeedleAlignPage(NeedleAlignStation.B6, tabPage_AlignB6, "_B6");
                BuildBaselinePanel();                // 右侧“基准值 / 偏差”面板（运行时生成一次，三个工位共用）

                timer1 = new System.Windows.Forms.Timer();
                timer1.Interval = 100;
                timer1.Tick += timer1_Tick;
                timer1.Start();

                Bind(NeedleAlignStation.A3);
                UpdateStationButtons();

                MainData.UserLogSetForm += UseLevelSetForm;
                UseLevelSetForm(User.UserLevel);
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("针头对针参数窗口初始化失败", ex);
                ShowBuildError(ex);
            }
        }

        /// <summary>初始化失败时把原因写在窗体上（配合日志定位），不再留一片空白</summary>
        private void ShowBuildError(Exception ex)
        {
            //===== 2026-12-24 修改：宿主从 tabPage_AlignA3 改成窗体本身 =====
            // NeedleUiKit.ShowBuildError(tabPage_AlignA3, ex);
            NeedleUiKit.ShowBuildError(this, ex);
        }

        #region ================= 工位切换（2026-12-24 新增） =================

        // 三个按钮的事件在 Form_NeedleAlignPara.Designer.cs 里绑到这三个方法
        private void btnStA3_Click(object sender, EventArgs e) { SwitchStation(NeedleAlignStation.A3); }
        private void btnStA6_Click(object sender, EventArgs e) { SwitchStation(NeedleAlignStation.A6); }
        private void btnStB6_Click(object sender, EventArgs e) { SwitchStation(NeedleAlignStation.B6); }

        /// <summary>
        /// 切换当前显示的工位：
        ///   1) 同一工位重复点直接返回；
        ///   2) 对针流程在跑时不允许切（CanSwitchStation() 会给提示）；
        ///   3) 切成功后 Bind(st) 重新取那个工位的参数/状态对象、重建轴操作窗、刷新数值。
        /// </summary>
        private void SwitchStation(NeedleAlignStation st)
        {
            if (st == _station) return;
            if (!CanSwitchStation()) return;

            Bind(st);
            UpdateStationButtons();
        }

        /// <summary>按当前工位刷新三个按钮的高亮（选中的深蓝底白字 + 粗体，其余系统默认）</summary>
        private void UpdateStationButtons()
        {
            try
            {
                StyleStationButton(btnStA3, _station == NeedleAlignStation.A3);
                StyleStationButton(btnStA6, _station == NeedleAlignStation.A6);
                StyleStationButton(btnStB6, _station == NeedleAlignStation.B6);
            }
            catch
            {
            }
        }

        private static void StyleStationButton(Button b, bool on)
        {
            if (b == null) return;
            if (on)
            {
                b.BackColor = StationBtnOnBack;
                b.ForeColor = Color.White;
                b.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
                b.UseVisualStyleBackColor = false;
            }
            else
            {
                b.BackColor = SystemColors.Control;
                b.ForeColor = Color.FromArgb(32, 32, 32);
                b.Font = new Font("微软雅黑", 9F, FontStyle.Regular);
                b.UseVisualStyleBackColor = true;
            }
        }

        #endregion



        /// <summary>按用户等级放开编辑权限（与其它参数窗口一致：设备工程师 / 管理员可改）</summary>
        public void UseLevelSetForm(int userLevel)
        {
            try
            {
                this.Enabled = userLevel == (int)User.UserLevelEnum.NotInit
                            || userLevel == (int)User.UserLevelEnum.EquipEngineer
                            || userLevel == (int)User.UserLevelEnum.Manager;
            }
            catch
            {
            }
        }

        #region ================= 字段 =================

        private NeedleAlignStation _station = NeedleAlignStation.A3;

        private NeedleAlignPara _para;
        private NeedleAlignState _state;

        //===== 2026-12-24 修改：一键对针改线程驱动（照清洗页 ManualCleanWorker / Form_SemiAutomatic：flag + Thread）=====
        //  _manualRunning = 线程循环条件（volatile：UI 线程清掉后工作线程能立刻看到）；
        //  _manualThread  = 工作线程本体（IsBackground）；线程里只调流程 + PostUi 刷界面，不直接碰控件。
        // 旧行：private bool _manualRunning = false;
        private volatile bool _manualRunning = false;
        private Thread _manualThread = null;
        private DateTime _manualStartTime = DateTime.MinValue;

        private Form_AxisControlDefine _axisForm;

        //===== 2026-12-24 修改：_root / _suf 字段已删除（不再反射找控件，本类就是窗体本身，直接用设计器字段）=====
        //  【2026-12-24 修改前原文】宿主页签与本页控件名后缀（由 Form 传入，三个工位共用这份逻辑）
        //  private readonly Control _root;
        //  private readonly string _suf;

        // 定时器自己建（窗体设计器里不再放 Timer 组件，否则三份会互相打架）
        //===== 2026-12-24 修改：同时 using 了 System.Threading 和 System.Windows.Forms，Timer 有歧义（CS0104），写全名 =====
        // 旧行：private Timer timer1 = null;
        private System.Windows.Forms.Timer timer1 = null;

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

        //===== 2026-12-24 修改：原 NeedleAlignPage 的控件字段声明已删除 =====
        //  现在本类就是窗体本身（partial class Form_NeedleAlignPara 的另一个文件），
        //  控件字段全部在 Form_NeedleAlignPara.Designer.cs 里（名字不带后缀），这里直接用。
        //  旧声明见 .workbuddy/tmp/bak_alignlayout_1224/NeedleAlignPage_before_merge.cs（83 个控件）。

        #endregion

        #region ================= 构造 / 绑定工位 =================

        //===== 2026-12-24 修改：原 NeedleAlignPage 构造函数删除 =====
        //  原来：构造时 LoadControls() + BuildBaselinePanel() + 建 timer1 + Bind(station)；
        //  现在：窗体构造函数 Form_NeedleAlignPara() 里 BuildBaselinePanel() + 建 timer1 + Bind(NeedleAlignStation.A3)，
        //  控件直接用设计器字段，不再有 LoadControls()/C<T>()。
        //  原文保留在 .workbuddy/tmp/bak_alignlayout_1224/NeedleAlignPage_before_merge.cs

        /// <summary>绑定到某个工位：取工艺参数与运行状态、刷新标题与轴名、内嵌轴操作窗、启动定时器</summary>
        public void Bind(NeedleAlignStation station)
        {
            _station = station;

            try
            {
                //===== 2026-12-24 修改：一份版面三个工位复用，切工位前先拆掉上一个工位嵌入的轴操作窗 =====
                ReleaseEmbeddedForms();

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

                //===== 2026-12-24 修改：切过来先把“手动一键运动 / 对针结果”区刷成这个工位自己的状态 =====
                ResetRunView();

                if (!timer1.Enabled) timer1.Start();
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("针头对针页绑定工位失败", ex);
                NeedleUiKit.ShowBuildError(this, ex);
            }
        }

        private int StationId { get { return (int)_station; } }

        #endregion

        //===== 2026-12-24 修改：LoadControls() 与 C<T>() 已删除 =====
        //  原来按“名字 + 后缀”在页签里 Find 控件；现在控件字段是设计器直接生成的，直接用。
        //  原文保留在 .workbuddy/tmp/bak_alignlayout_1224/NeedleAlignPage_before_merge.cs

        #region ================= 基准 / 偏差面板（运行时生成，不占设计器版面） =================

        /// <summary>
        /// 在页签右侧生成"基准值 / 偏差"面板。
        /// 这块内容是本次新加的（第一次对针存基准、之后只跟基准做差），
        /// 为了不动三页的设计器版面，统一在运行时按工位各生成一份。
        /// </summary>
        private void BuildBaselinePanel()
        {
            if (grpBase != null) return;

            try
            {
                grpBase = new GroupBox();
                grpBase.Text = "基准值 / 偏差（mm）";
                grpBase.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
                grpBase.ForeColor = Color.FromArgb(32, 32, 32);
                grpBase.BackColor = Color.White;
                grpBase.Location = new Point(1206, 62);
                grpBase.Size = new Size(288, 372);
                this.Controls.Add(grpBase);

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
                //===== 2026-12-24 修改：切工位会反复调用，占位文字首次已 Dispose，加 IsDisposed 判断 + Parent 用 this =====
                if (placeholder != null && !placeholder.IsDisposed && host.Controls.Contains(placeholder))
                {
                    host.Controls.Remove(placeholder);
                    placeholder.Dispose();
                }

                child.TopLevel = false;
                child.FormBorderStyle = FormBorderStyle.None;
                child.Parent = this;                 // 旧行：child.Parent = this;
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

        /// <summary>2026-12-24 新增：切工位前拆掉上一个工位嵌入的轴操作窗（不拆的话旧窗口会叠在新窗口上）</summary>
        private void ReleaseEmbeddedForms()
        {
            try
            {
                if (_axisForm != null)
                {
                    pnlAxis.Controls.Remove(_axisForm);
                    _axisForm.Dispose();
                    _axisForm = null;
                }
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("针头对针页拆除旧轴操作窗口失败", ex);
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

        //===== 2026-12-28 修改：对针位置改由对针参数对象 _para 保存（NeedlePara.ini [Align_x]），不再读写工位类 A3GluePos 等
        //      （工位类里 CalbNeedleX/Y/Z 已删除；原说明保留在下面注释里）=====
        //===== 2026-11-26 修改：对针参数对象里不再存位置，页面统一按工位读写工位示教值
        //      （AStaionPos / BStaionPos → StationPara.ini），流程里读的也是这三个字段。

        /// <summary>对针位置 X（CalbNeedleX）</summary>
        //===== 2026-12-28 修改：改读写 _para（NeedlePara.ini [Align_x]），不再读写工位类；旧代码保留在下面注释里 =====
        private double CalbNeedleX
        {
            get { return _para != null ? _para.CalbNeedleX : 0; }
            set { if (_para != null) _para.CalbNeedleX = value; }
        }
        //private double CalbNeedleX
        //{
        //    get
        //    {
        //        switch (StationId)
        //        {
        //            case 3: return AStaionPos.A3Glue.CalbNeedleX;
        //            case 6: return AStaionPos.A6Grease.CalbNeedleX;
        //            case 16: return BStaionPos.B6Grease.CalbNeedleX;
        //        }
        //        return 0;
        //    }
        //    set
        //    {
        //        switch (StationId)
        //        {
        //            case 3: AStaionPos.A3Glue.CalbNeedleX = value; break;
        //            case 6: AStaionPos.A6Grease.CalbNeedleX = value; break;
        //            case 16: BStaionPos.B6Grease.CalbNeedleX = value; break;
        //        }
        //    }
        //}

        /// <summary>对针位置 Y（CalbNeedleY）</summary>
        //===== 2026-12-28 修改：改读写 _para（NeedlePara.ini [Align_x]），不再读写工位类；旧代码保留在下面注释里 =====
        private double CalbNeedleY
        {
            get { return _para != null ? _para.CalbNeedleY : 0; }
            set { if (_para != null) _para.CalbNeedleY = value; }
        }
        //private double CalbNeedleY
        //{
        //    get
        //    {
        //        switch (StationId)
        //        {
        //            case 3: return AStaionPos.A3Glue.CalbNeedleY;
        //            case 6: return AStaionPos.A6Grease.CalbNeedleY;
        //            case 16: return BStaionPos.B6Grease.CalbNeedleY;
        //        }
        //        return 0;
        //    }
        //    set
        //    {
        //        switch (StationId)
        //        {
        //            case 3: AStaionPos.A3Glue.CalbNeedleY = value; break;
        //            case 6: AStaionPos.A6Grease.CalbNeedleY = value; break;
        //            case 16: BStaionPos.B6Grease.CalbNeedleY = value; break;
        //        }
        //    }
        //}

        /// <summary>对针下降 Z（CalbNeedleZ）：针尖要降到这个位置才能插进光纤</summary>
        //===== 2026-11-26 修改：属性名由 CalbZ 改为 CalbNeedleZ，与工位参数字段名 / 流程里的叫法一致
        //      （原来是 CalbZ，下面 btn_Run_Click 里校验"下降Z 是否比安全Z 低"用的是 CalbNeedleZ，编译报 CS0103）=====
        //===== 2026-12-28 修改：改读写 _para（NeedlePara.ini [Align_x]），不再读写工位类；旧代码保留在下面注释里 =====
        private double CalbNeedleZ
        {
            get { return _para != null ? _para.CalbNeedleZ : 0; }
            set { if (_para != null) _para.CalbNeedleZ = value; }
        }
        //private double CalbNeedleZ
        //{
        //    get
        //    {
        //        switch (StationId)
        //        {
        //            case 3: return AStaionPos.A3Glue.CalbNeedleZ;
        //            case 6: return AStaionPos.A6Grease.CalbNeedleZ;
        //            case 16: return BStaionPos.B6Grease.CalbNeedleZ;
        //        }
        //        return 0;
        //    }
        //    set
        //    {
        //        switch (StationId)
        //        {
        //            case 3: AStaionPos.A3Glue.CalbNeedleZ = value; break;
        //            case 6: AStaionPos.A6Grease.CalbNeedleZ = value; break;
        //            case 16: BStaionPos.B6Grease.CalbNeedleZ = value; break;
        //        }
        //    }
        //}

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

            if (MessageBox.Show(this,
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

            if (MessageBox.Show(this,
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
            if (MessageBox.Show(this, $"确定把【{axis.m_strName}】移动到 {tar:F3} 吗？", "确认",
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
            if (MessageBox.Show(this, $"把【{desc}】更新为当前轴位置 {now:F3} 吗？", "位置更新",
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
            //===== 2026-12-24 修改：线程还在跑（收尾中）也算执行中 =====
            if (_state != null && (NeedlePara.AlignBusy(_station) || _manualRunning || (_manualThread != null && _manualThread.IsAlive)))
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

            if (SensorX == null || SensorY == null)
            {
                Form_Main.Instance().ShowMessage("X/Y 对针光纤没有绑定 IO，无法对针！");
                return;
            }

            if (MessageBox.Show(this,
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

            if (_manualRunning || (_manualThread != null && _manualThread.IsAlive)) return;   // 线程在跑时忽略重复点击

            StartFlow();        // 清本次结果 + 置手动模式 + 步骤变量回 Step0

            _manualRunning = true;
            _manualStartTime = DateTime.Now;

            btnRun.Enabled = false;
            btnAbort.Enabled = true;

            // 起线程前先在 UI 线程刷一次起始状态，线程第一拍之前就能看到
            lblStep.Text = AlignStepText(NeedlePara.StepOf(_station));
            lblElapsed.Text = "0.0 s";
            lblResult.Text = "—";
            lblResult.ForeColor = Color.FromArgb(32, 32, 32);
            lblMsg.Text = "已启动，Z 抬到安全高度…";

            _manualThread = new Thread(ManualAlignWorker);
            _manualThread.IsBackground = true;
            _manualThread.Priority = ThreadPriority.Normal;
            _manualThread.Start();
            Logger.GetInstance().Info($"{_para.Name} 手动一键对针启动（线程）");
        }

        public void btn_Abort_Click(object sender, EventArgs e)
        {
            if (_state == null || !NeedlePara.AlignBusy(_station)) return;

            if (MessageBox.Show(this, "中止后 Z 会抬回安全高度，继续吗？", "中止确认",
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
            //===== 2026-12-24 修改：线程还在跑也算“运行中”（原来只看步骤变量）=====
            if (NeedlePara.AlignBusy(_station) || _manualRunning || (_manualThread != null && _manualThread.IsAlive))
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

        /// <summary>
        /// 2026-12-24 新增：顶部切换工位前的拦截（由 SwitchStation 调用）。
        /// 本工位对针流程在跑时不让切：否则 _state / 嵌入的轴窗会指向错工位。
        /// </summary>
        public bool CanSwitchStation()
        {
            if (NeedlePara.AlignBusy(_station))
            {
                Form_Main.Instance().ShowMessage("对针流程正在执行，请先【中止】或等它结束，再切换工位！");
                return false;
            }
            if (_manualRunning || (_manualThread != null && _manualThread.IsAlive))
            {
                Form_Main.Instance().ShowMessage("对针流程正在执行，请等它结束再切换工位！");
                return false;
            }
            return true;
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

        #region ================= 手动一键对针线程 + 刷界面（2026-12-24 新增，照清洗页） =================

        /// <summary>步骤显示文字：StepWait 显示“空闲”，其余显示 “步骤号  枚举名”（与旧 RefreshStatus 同口径）</summary>
        private static string AlignStepText(NeedleAlignStep step)
        {
            return step == NeedleAlignStep.StepWait ? "空闲" : $"{(int)step}  {step}";
        }

        /// <summary>线程里要刷界面时统一走这里（BeginInvoke 回 UI 线程，工作线程绝不直接碰控件）</summary>
        private void PostUi(Action a)
        {
            try
            {
                if (a == null) return;
                if (IsDisposed || !IsHandleCreated) return;
                if (InvokeRequired) BeginInvoke(a);
                else a();
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("针头对针页回 UI 线程刷新失败", ex);
            }
        }

        /// <summary>
        /// 2026-12-24 新增：手动一键对针工作线程（照清洗页 ManualCleanWorker / Form_SemiAutomatic：
        ///   while (flag) { 调流程; 看返回码; Sleep 几毫秒 }）。
        /// 线程里只做两件事：调 TickFlow() 推进本工位对针流程；步骤/耗时变化（或每 100ms）时
        /// PostUi 回 UI 刷「当前步骤 / 耗时」—— 不在 timer1 里推进流程。
        /// 【中止】只是把步骤置到 Step60，线程照常跑到 Step60 收尾完（DoneNG）再退出。
        /// </summary>
        private void ManualAlignWorker()
        {
            NeedleAlignPara para = _para;
            NeedleAlignState state = _state;
            if (para == null || state == null) { _manualRunning = false; return; }

            NeedleAlignStep lastStep = NeedleAlignStep.StepWait;
            DateTime lastUiTime = DateTime.MinValue;

            try
            {
                while (_manualRunning)
                {
                    if (IsDisposed) { _manualRunning = false; break; }

                    // 保护：万一有人切到自动运行，立即走异常收尾（原 TickManualFlow 里的保护原样搬过来）
                    NeedleAlignStep cur = NeedlePara.StepOf(_station);
                    if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag
                        && cur != NeedleAlignStep.StepWait && cur != NeedleAlignStep.Step60)
                    {
                        NeedlePara.SetStep(_station, NeedleAlignStep.Step60);
                        PostUi(() => { lblMsg.Text = "检测到自动运行，已强制中止手动对针！"; });
                        Logger.GetInstance().Error($"{para.Name} 手动对针因整机转自动运行被中止");
                    }

                    TickFlow();
                    NeedleAlignResult r = state.ResultCode;
                    // 步骤跳转 / 每 100ms 才回 UI 刷一次（耗时在这里刷）
                    cur = NeedlePara.StepOf(_station);
                    if (cur != lastStep || (DateTime.Now - lastUiTime).TotalMilliseconds >= 100)
                    {
                        lastStep = cur;
                        lastUiTime = DateTime.Now;
                        string stText = AlignStepText(cur);
                        double el = (DateTime.Now - _manualStartTime).TotalSeconds;
                        PostUi(() =>
                        {
                            lblStep.Text = stText;
                            lblElapsed.Text = el.ToString("0.0") + " s";
                        });
                    }

                    if (r == NeedleAlignResult.Running || r == NeedleAlignResult.Wait)
                    {
                        Thread.Sleep(5);      // 5ms 一拍，和清洗页 / Form_SemiAutomatic 一致
                        continue;
                    }

                    // 结束（DoneOK / DoneNG / ...）
                    _manualRunning = false;
                    state.ManualMode = false;

                    bool ok = (r == NeedleAlignResult.DoneOK);
                    string msg;
                    if (ok)
                    {
                        msg = $"对针完成：针尖 ({state.NeedleX:F3}, {state.NeedleY:F3}, {state.NeedleZ:F3})，" +
                              $"偏差 ({state.OffsetX:+0.000;-0.000;0.000}, " +
                              $"{state.OffsetY:+0.000;-0.000;0.000}, {state.OffsetZ:+0.000;-0.000;0.000})" +
                              (state.HasBaseline && state.OffsetX == 0 && state.OffsetY == 0 && state.OffsetZ == 0
                                  ? "（本次为首次对针，已保存基准）" : "");
                        Logger.GetInstance().Info($"{para.Name} 手动一键对针完成：X={state.NeedleX:F3} Y={state.NeedleY:F3} " +
                                                  $"Z={state.NeedleZ:F3} 偏差X={state.OffsetX:F3} 偏差Y={state.OffsetY:F3} 偏差Z={state.OffsetZ:F3}");
                    }
                    else
                    {
                        msg = string.IsNullOrEmpty(state.ErrorMsg) ? $"结束：{r}" : state.ErrorMsg;
                        Logger.GetInstance().Error($"{para.Name} 手动一键对针失败：{r} {state.ErrorMsg}");
                    }

                    PostUi(() => ShowAlignFinished(r, msg));
                    break;
                }
            }
            catch (ThreadAbortException)
            {
                // 线程被 Abort 时只能清标志，不再碰界面
                _manualRunning = false;
                if (state != null) state.ManualMode = false;
            }
            catch (Exception ex)
            {
                _manualRunning = false;
                if (state != null) state.ManualMode = false;
                Logger.GetInstance().Error($"{para.Name} 手动一键对针线程异常", ex);
                string msg = "流程异常：" + ex.Message;
                PostUi(() => ShowAlignFinished(NeedleAlignResult.DoneNG, msg));
            }
        }

        /// <summary>2026-12-24 新增：流程结束（UI 线程）—— 恢复按钮、写结果/消息</summary>
        private void ShowAlignFinished(NeedleAlignResult r, string msg)
        {
            btnRun.Enabled = true;
            btnAbort.Enabled = false;
            lblStep.Text = "空闲";
            if (r == NeedleAlignResult.DoneOK)
            {
                lblResult.Text = "OK";
                lblResult.ForeColor = (_state != null && _state.OutOfTolerance) ? Color.OrangeRed : Color.Green;
            }
            else
            {
                lblResult.Text = "NG";
                lblResult.ForeColor = Color.Red;
            }
            lblMsg.Text = msg;
        }

        /// <summary>
        /// 2026-12-24 新增：切工位后把“手动一键运动 / 对针结果”区刷成这个工位自己的运行状态。
        /// 三个工位各有自己的步骤对象/状态（_state），切过来看到的是那个工位上次的结果。
        /// </summary>
        private void ResetRunView()
        {
            btnRun.Enabled = true;
            btnAbort.Enabled = false;
            lblStep.Text = "空闲";
            lblElapsed.Text = "0.0 s";

            if (_state != null && _state.HasResult)
            {
                lblResult.Text = "OK";
                lblResult.ForeColor = _state.OutOfTolerance ? Color.OrangeRed : Color.Green;
                lblMsg.Text = "上次对针完成";
            }
            else if (_state != null && !string.IsNullOrEmpty(_state.ErrorMsg))
            {
                lblResult.Text = "NG";
                lblResult.ForeColor = Color.Red;
                lblMsg.Text = _state.ErrorMsg;
            }
            else
            {
                lblResult.Text = "—";
                lblResult.ForeColor = Color.FromArgb(32, 32, 32);
                lblMsg.Text = "未开始";
            }
        }

        #endregion

        #region ================= 定时器 =================

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                //===== 2026-12-24 修改：流程改由 ManualAlignWorker 线程推进，这里只刷实时状态（轴/光纤/结果/基准）=====
                // TickManualFlow();
                RefreshStatus();
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("针头对针页定时刷新异常", ex);
            }
        }

        //===== 2026-12-24 修改：定时器推进流程改线程驱动，TickManualFlow 停用（原文整段注释保留）=====
        //  拆分去向：步骤推进 → ManualAlignWorker（手动一键对针工作线程）；
        //            结束后的按钮/结果/消息 → ShowAlignFinished（UI 线程，PostUi 调用）。
//        private void TickManualFlow()
//        {
//            if (!_manualRunning || _state == null || _para == null) return;
//
//            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
//            {
//                NeedlePara.SetStep(_station, NeedleAlignStep.Step60);
//                lblMsg.Text = "检测到自动运行，已强制中止手动对针！";
//                Logger.GetInstance().Error($"{_para.Name} 手动对针因整机转自动运行被中止");
//            }
//
//            TickFlow();
//            NeedleAlignResult r = _state.ResultCode;
//
//            if (r == NeedleAlignResult.Running || r == NeedleAlignResult.Wait) return;
//
//            _manualRunning = false;
//            btnRun.Enabled = true;
//            btnAbort.Enabled = false;
//
//            if (r == NeedleAlignResult.DoneOK)
//            {
//                lblResult.Text = "OK";
//                lblResult.ForeColor = _state.OutOfTolerance ? Color.OrangeRed : Color.Green;
//                lblMsg.Text = $"对针完成：针尖 ({_state.NeedleX:F3}, {_state.NeedleY:F3}, {_state.NeedleZ:F3})，" +
//                              $"偏差 ({_state.OffsetX:+0.000;-0.000;0.000}, " +
//                              $"{_state.OffsetY:+0.000;-0.000;0.000}, {_state.OffsetZ:+0.000;-0.000;0.000})" +
//                              (_state.HasBaseline && _state.OffsetX == 0 && _state.OffsetY == 0 && _state.OffsetZ == 0
//                                  ? "（本次为首次对针，已保存基准）" : "");
//                Logger.GetInstance().Info($"{_para.Name} 手动一键对针完成：X={_state.NeedleX:F3} Y={_state.NeedleY:F3} " +
//                                          $"Z={_state.NeedleZ:F3} 偏差X={_state.OffsetX:F3} 偏差Y={_state.OffsetY:F3} 偏差Z={_state.OffsetZ:F3}");
//            }
//            else
//            {
//                lblResult.Text = "NG";
//                lblResult.ForeColor = Color.Red;
//                lblMsg.Text = string.IsNullOrEmpty(_state.ErrorMsg) ? $"结束：{r}" : _state.ErrorMsg;
//                Logger.GetInstance().Error($"{_para.Name} 手动一键对针失败：{r} {_state.ErrorMsg}");
//            }
//
//            _state.ManualMode = false;
//        }

        private void RefreshStatus()
        {
            if (_para == null || _state == null) return;

            //===== 2026-12-24 修改：当前步骤 / 耗时改由 ManualAlignWorker 线程里 PostUi 刷，这里不再刷 =====
            // 旧代码（原文保留）：
            // 步骤号来自 g_AutoXxNeedleAlignStep（-1 = 空闲），与自动流程看的是同一个变量
            // NeedleAlignStep step = NeedlePara.StepOf(_station);
            // lblStep.Text = step == NeedleAlignStep.StepWait ? "空闲" : $"{(int)step}  {step}";
            // lblElapsed.Text = _manualRunning
            //     ? (DateTime.Now - _manualStartTime).TotalSeconds.ToString("0.0") + " s"
            //     : "0.0 s";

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
