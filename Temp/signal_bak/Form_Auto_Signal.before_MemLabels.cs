using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// 运行监控页，分两个页签（tabControl_Main）：
    ///   【步骤监控】tabPage_StepMonitor —— 原整页内容整体搬到这里（panel_Root 停靠填充）：
    ///       ① 整机总流程（回零 / 节拍 / A→B 交接）
    ///       ②③ A 转盘：5 个工位的自动步骤 + 供珠 + 6 个工位的回零步骤
    ///       ④⑤ B 转盘：7 个工位的自动步骤 + 供珠 + 8 个工位的回零步骤
    ///       ⑥⑦ 4 个料仓：供料主流程 / 检层 / 托盘上料 / 托盘下料
    ///       ⑧⑨ A、B 转盘 8 个穴位的产品状态（0=空位，1~8=已完成的最大工位号，NG 显示 红色+!）
    ///       ⑩ 扫描周期    ⑪ 步骤值说明
    ///       ⑫ 工位耗时（秒）：每完成一整拍刷新一次，数据来自 StationCost
    ///   【逻辑变量监控】tabPage_LogicVar —— 承载 panel_LogicVar，用于集中查看逻辑布尔量 / 计数器，
    ///       监控项后续按需往里加控件即可。
    /// 页面只读，由 Form_Main.UpdateMachineStatusDisplays() 周期调用 ShowStatus() 刷新。
    /// </summary>
    public partial class Form_Auto_Signal : DevComponents.DotNetBar.Metro.MetroForm
    {
        #region 字段

        /// <summary>运行中（黄色）</summary>
        private static readonly Color Color_Running = Color.FromArgb(255, 235, 156);
        /// <summary>已完成（绿色）</summary>
        private static readonly Color Color_Finish = Color.FromArgb(198, 239, 206);
        /// <summary>空闲（白色）</summary>
        private static readonly Color Color_Idle = Color.White;
        /// <summary>穴位有产品（绿色）</summary>
        private static readonly Color Color_PocketFull = Color.FromArgb(214, 240, 214);
        /// <summary>穴位 NG（红色）</summary>
        private static readonly Color Color_PocketNG = Color.FromArgb(255, 199, 206);

        /// <summary>逻辑量有信号（绿色）</summary>
        private static readonly Color Color_SignalOn = Color.FromArgb(198, 239, 206);
        /// <summary>逻辑量无信号（黄色）</summary>
        private static readonly Color Color_SignalOff = Color.FromArgb(255, 235, 156);
        /// <summary>计数器 / 字符串（白色，不参与 有无限号 判断）</summary>
        private static readonly Color Color_Counter = Color.White;

        private TextBox[] _siloStepBox;      // 料仓 1~4 供料主流程
        private TextBox[] _siloCheckBox;     // 料仓 1~4 检层子流程
        private TextBox[] _trayLoadBox;      // 料仓 1~4 托盘上料
        private TextBox[] _trayUnLoadBox;    // 料仓 1~4 托盘下料
        private TextBox[] _aPocketBox;       // A 盘 1~8 号穴位
        private TextBox[] _bPocketBox;       // B 盘 1~8 号穴位

        /// <summary>上一次刷新工位耗时表时"已完成拍数"。相等就说明这一拍还没跑完，界面不动。</summary>
        private int _costCycleVersion = -1;

        //------------------------- 逻辑变量监控页（tabPage_LogicVar）-------------------------

        /// <summary>每行放几个监控项</summary>
        private const int LogicVarCols = 8;
        /// <summary>监控表（首次进入构造时生成一次）</summary>
        private TableLayoutPanel _tblLogicVar;
        /// <summary>监控项定义，与 _logicLabels 下标一一对应</summary>
        private List<LogicItem> _logicItems;
        /// <summary>监控项对应的显示控件</summary>
        private List<Label> _logicLabels;
        /// <summary>监控项统一字体（全部共用一个实例，避免每项各建一个 Font 句柄）</summary>
        private Font _logicFont;
        /// <summary>当前列宽（像素），面板宽度变化时用来判断要不要重排</summary>
        private int _logicColWidth;

        /// <summary>
        /// 一条监控项：
        ///   BoolGet 非空 → 布尔逻辑量，有信号(1) 绿底 / 无信号(0) 黄底；
        ///   TextGet 非空 → 计数器或字符串，白底显示数值，不参与 有/无 信号配色。
        /// </summary>
        private sealed class LogicItem
        {
            public string Name;
            public Func<bool> BoolGet;
            public Func<string> TextGet;
        }

        #endregion

        #region 构造

        /// <summary>设计器用的无参构造</summary>
        public Form_Auto_Signal()
        {
            InitializeComponent();
            BindControlArrays();
            BuildLogicVarPanel();
        }

        public Form_Auto_Signal(bool CanEdit)
        {
            InitializeComponent();
            BindControlArrays();
            BuildLogicVarPanel();
        }

        /// <summary>把同类控件收进数组，刷新时按料仓号 / 工位号循环即可</summary>
        private void BindControlArrays()
        {
            _siloStepBox = new TextBox[] { tbx_Silo1Step, tbx_Silo2Step, tbx_Silo3Step, tbx_Silo4Step };
            _siloCheckBox = new TextBox[] { tbx_Silo1Check, tbx_Silo2Check, tbx_Silo3Check, tbx_Silo4Check };
            _trayLoadBox = new TextBox[] { tbx_Tray1Load, tbx_Tray2Load, tbx_Tray3Load, tbx_Tray4Load };
            _trayUnLoadBox = new TextBox[] { tbx_Tray1UnLoad, tbx_Tray2UnLoad, tbx_Tray3UnLoad, tbx_Tray4UnLoad };
            _aPocketBox = new TextBox[] { tbx_APocket1, tbx_APocket2, tbx_APocket3, tbx_APocket4,
                                          tbx_APocket5, tbx_APocket6, tbx_APocket7, tbx_APocket8 };
            _bPocketBox = new TextBox[] { tbx_BPocket1, tbx_BPocket2, tbx_BPocket3, tbx_BPocket4,
                                          tbx_BPocket5, tbx_BPocket6, tbx_BPocket7, tbx_BPocket8 };
        }

        #endregion

        #region 刷新

        /// <summary>整页刷新（由 Form_Main 周期调用）</summary>
        public void ShowStatus()
        {
            if (this.IsDisposed) return;

            try
            {
                ShowAllSteps();
                ShowPocketStatus();
                ShowStationCost();
                ShowLogicVars();

                string cur = Global.MainLogic_CurrentCircleTime.ToString("0");
                string max = Global.MainLogic_MaxCircleTime.ToString("0");
                if (txt_当前扫描周期.Text != cur) txt_当前扫描周期.Text = cur;
                if (txt_最大扫描周期.Text != max) txt_最大扫描周期.Text = max;
            }
            catch (Exception)
            {
                // 页面只是显示，任何异常都不允许影响主流程
            }
        }

        /// <summary>
        /// 工位耗时表（单位：秒）。
        /// 只在"一整拍跑完"后刷新一次 —— 节拍机转位完成时会 +1 个 CycleVersion，
        /// 版本号没变就直接返回，页面不会被 50ms 的刷新周期拖着跳。
        /// </summary>
        private void ShowStationCost()
        {
            if (StationCost.CycleVersion == _costCycleVersion) return;   // 本拍还没跑完
            _costCycleVersion = StationCost.CycleVersion;

            try
            {
                List<TimeCostSnapshot> list = StationCost.SnapshotInOrder();

                dgv_Cost.SuspendLayout();
                dgv_Cost.Rows.Clear();

                foreach (TimeCostSnapshot s in list)
                {
                    int rowIndex = dgv_Cost.Rows.Add(
                        s.Key,
                        StationCost.ToSec(s.LastMs),     // 本次
                        StationCost.ToSec(s.AvgMs),      // 平均
                        StationCost.ToSec(s.MaxMs),      // 最大
                        StationCost.ToSec(s.MinMs),      // 最小
                        s.Count.ToString());             // 次数

                    DataGridViewRow row = dgv_Cost.Rows[rowIndex];

                    // 一次都没干过的工位（空穴位一直跳过）灰掉，避免和真实数据混在一起看
                    if (s.Count == 0)
                    {
                        row.DefaultCellStyle.ForeColor = Color.Gray;
                    }
                }

                dgv_Cost.ResumeLayout();

                grp_Cost.Text = "⑫ 工位耗时（秒）· 已完成 " + StationCost.CycleVersion + " 拍";
            }
            catch (Exception)
            {
                // 表格刷新失败不能让主流程停
            }
        }

        /// <summary>刷新所有流程步骤</summary>
        private void ShowAllSteps()
        {
            //-------------- ① 整机总流程 --------------
            SetStep(tbx_HomeMainStep, MainProcess.g_HomeAttachStep);     // 回零总流程
            SetStep(tbx_TaktStep, MainProcess.g_AutoTaktStep);           // 节拍任务分配
            SetStep(tbxAtoBFeedStep, MainProcess.g_AutoAtoBFeedStep);    // A→B 交接

            //-------------- ② A 转盘 · 自动步骤 --------------
            SetStep(tbx_A1LoadStep, MainProcess.g_AutoA1LoadStep);           // A1 上料
            SetStep(tbx_A3GlueStep, MainProcess.g_AutoA3GlueStep);           // A3 涂胶
            SetStep(tbx_A4BallStep, MainProcess.g_AutoA4BallStep);           // A4 装珠
            SetStep(tbx_A4FeedBallStep, MainProcess.g_AutoA4FeedBallStep);   // A4 供珠
            SetStep(tbx_A5LensStep, MainProcess.g_AutoA5LensStep);           // A5 组装
            SetStep(tbx_A6GreaseStep, MainProcess.g_AutoA6GreaseStep);       // A6 涂脂

            //-------------- ③ A 转盘 · 工位回零 --------------
            SetStep(tbx_A1Home, MainProcess.g_A1Home);
            SetStep(tbx_A3Home, MainProcess.g_A3Home);
            SetStep(tbx_A4Home, MainProcess.g_A4Home);
            SetStep(tbx_A5Home, MainProcess.g_A5Home);
            SetStep(tbx_A6Home, MainProcess.g_A6Home);
            SetStep(tbxAtoBHome, MainProcess.g_AtoBHome);

            //-------------- ④ B 转盘 · 自动步骤 --------------
            SetStep(tbx_B1LoadUnloadStep, MainProcess.g_AutoB1LoadUnloadStep);   // B1 上下料
            SetStep(tbx_B2FlipStep, MainProcess.g_AutoB2FlipStep);               // B2 翻转
            SetStep(tbx_B4BallStep, MainProcess.g_AutoB4BallStep);               // B4 装珠
            SetStep(tbx_B4FeedBallStep, MainProcess.g_AutoB4FeedBallStep);       // B4 供珠
            SetStep(tbx_B5AssemblyStep, MainProcess.g_AutoB5AssemblyStep);       // B5 组装
            SetStep(tbx_B6GreaseStep, MainProcess.g_AutoB6GreaseStep);           // B6 涂脂
            SetStep(tbx_B7BakingStep, MainProcess.g_AutoB7BakingStep);           // B7 固化
            SetStep(tbx_B8FlipStep, MainProcess.g_AutoB8FlipStep);               // B8 翻转

            //-------------- ⑤ B 转盘 · 工位回零 --------------
            SetStep(tbx_B1Home, MainProcess.g_B1Home);
            SetStep(tbx_B2Home, MainProcess.g_B2Home);
            SetStep(tbx_B3Home, MainProcess.g_B3Home);
            //SetStep(tbx_B4Home, MainProcess.g_B4Home);
            SetStep(tbx_B5Home, MainProcess.g_B5Home);
            SetStep(tbx_B6Home, MainProcess.g_B6Home);
            SetStep(tbx_B7Home, MainProcess.g_B7Home);
            SetStep(tbx_B8Home, MainProcess.g_B8Home);

            //-------------- ⑥⑦ 料仓 1~4 --------------
            for (int i = 0; i < 4; i++)
            {
                SetStep(_siloStepBox[i], MainProcess.g_AutoSiloFeed[i]);     // 供料主流程
                SetStep(_siloCheckBox[i], MainProcess.g_SiloAutoCheck[i]);   // 检层子流程
                SetStep(_trayLoadBox[i], MainProcess.g_TrayLoad[i]);         // 托盘上料
                SetStep(_trayUnLoadBox[i], MainProcess.g_TrayUnLoad[i]);     // 托盘下料
            }
        }

        /// <summary>刷新 A/B 转盘 8 个穴位的产品状态</summary>
        private void ShowPocketStatus()
        {
            for (int i = 1; i <= 8; i++)
            {
                ShowPocket(_aPocketBox[i - 1], MainProcess.TableA[i]);
                ShowPocket(_bPocketBox[i - 1], MainProcess.TableB[i]);
            }
        }

        private void ShowPocket(TextBox box, MainProcess.PocketData pocket)
        {
            if (box == null || pocket == null) return;

            string text = pocket.NG ? pocket.Status + "!" : pocket.Status.ToString();
            Color back = pocket.NG ? Color_PocketNG
                       : (pocket.Status > 0 ? Color_PocketFull : Color_Idle);

            if (box.Text != text) box.Text = text;
            if (box.BackColor != back) box.BackColor = back;
        }

        /// <summary>
        /// 把一个步骤枚举写到文本框，并按状态着色：
        /// 空闲(StepWait / None) → 白，完成(Done / HomeDone) → 绿，其余(StepN) → 黄
        /// </summary>
        private void SetStep(TextBox box, object step)
        {
            if (box == null) return;

            string text = step == null ? "None" : step.ToString();
            Color back;
            if (text == "StepWait" || text == "None") back = Color_Idle;
            else if (text == "Done" || text == "HomeDone") back = Color_Finish;
            else back = Color_Running;

            // 值没变就不重设，避免定时刷新时整页重绘闪烁
            if (box.Text != text) box.Text = text;
            if (box.BackColor != back) box.BackColor = back;
        }

        #endregion

        #region 逻辑变量监控页（tabPage_LogicVar）

        /// <summary>
        /// 在 panel_LogicVar 里生成 Memory 类的全部逻辑量监控 label（只建一次）。
        /// 控件全部运行时生成，不用在设计器里摆 60 多个 label；
        /// 以后 Memory 里加变量，只要在 BuildLogicItemGroups() 里补一行即可。
        /// </summary>
        private void BuildLogicVarPanel()
        {
            if (_tblLogicVar != null) return;

            _logicFont = new Font("微软雅黑", 8.5F, FontStyle.Regular);
            _logicItems = new List<LogicItem>();
            _logicLabels = new List<Label>();

            List<KeyValuePair<string, List<LogicItem>>> groups = BuildLogicItemGroups();

            // 先算总行数：每组占 1 行标题 + N 行监控项
            int totalRows = 0;
            foreach (KeyValuePair<string, List<LogicItem>> g in groups)
            {
                int n = g.Value.Count;
                totalRows += 1 + (n + LogicVarCols - 1) / LogicVarCols;
            }

            TableLayoutPanel tbl = new TableLayoutPanel();
            tbl.SuspendLayout();
            tbl.AutoSize = true;
            tbl.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tbl.BackColor = Color.Transparent;
            tbl.CellBorderStyle = TableLayoutPanelCellBorderStyle.None;
            tbl.ColumnCount = LogicVarCols;
            tbl.RowCount = totalRows;
            tbl.Padding = new Padding(16, 2, 16, 12);
            tbl.Location = new Point(0, lab_LogicVarTip.Height);

            for (int c = 0; c < LogicVarCols; c++)
                tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            for (int r = 0; r < totalRows; r++)
                tbl.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            int row = 0;
            foreach (KeyValuePair<string, List<LogicItem>> g in groups)
            {
                //-------------- 分区标题 --------------
                Label head = new Label();
                head.AutoSize = false;
                head.Dock = DockStyle.Fill;
                head.Height = 22;
                head.Margin = new Padding(1, 6, 1, 1);
                head.Padding = new Padding(8, 0, 0, 0);
                head.TextAlign = ContentAlignment.MiddleLeft;
                head.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
                head.BackColor = Color.FromArgb(150, 175, 205);
                head.ForeColor = Color.White;
                head.Text = g.Key;
                tbl.Controls.Add(head, 0, row);
                tbl.SetColumnSpan(head, LogicVarCols);
                row++;

                //-------------- 监控项 --------------
                for (int i = 0; i < g.Value.Count; i++)
                {
                    LogicItem item = g.Value[i];

                    Label lab = new Label();
                    lab.AutoSize = false;
                    lab.Dock = DockStyle.Fill;
                    lab.Height = 24;
                    lab.Margin = new Padding(1);
                    lab.Padding = new Padding(6, 0, 2, 0);
                    lab.TextAlign = ContentAlignment.MiddleLeft;
                    lab.BorderStyle = BorderStyle.FixedSingle;
                    lab.AutoEllipsis = true;
                    lab.Font = _logicFont;
                    lab.BackColor = Color_SignalOff;      // 未刷新前先按"无信号"显示
                    lab.ForeColor = Color.FromArgb(156, 87, 0);
                    lab.Text = item.Name;

                    tbl.Controls.Add(lab, i % LogicVarCols, row + i / LogicVarCols);
                    _logicItems.Add(item);
                    _logicLabels.Add(lab);
                }
                row += (g.Value.Count + LogicVarCols - 1) / LogicVarCols;
            }

            panel_LogicVar.Controls.Add(tbl);
            tbl.ResumeLayout();

            _tblLogicVar = tbl;

            // AutoSize 的表格用 Percent 列算不出总宽度，这里统一按面板宽度换算成绝对列宽
            int wantWidth = panel_LogicVar.ClientSize.Width - 8;
            if (wantWidth < 800) wantWidth = 1720;      // 构造阶段布局还没生效，先用设计尺寸兜底
            ApplyLogicTableWidth(wantWidth);

            lab_LogicVarTip.Text = "逻辑变量监控：绿 = 有信号(1)　黄 = 无信号(0)　白 = 计数器/字符串"
                                 + "　｜　共 " + _logicItems.Count + " 项，取自 Memory（Signal_Memory.cs），随界面刷新";
        }

        /// <summary>按总宽度重算每列宽度（列宽相等）</summary>
        private void ApplyLogicTableWidth(int totalWidth)
        {
            if (_tblLogicVar == null) return;

            int colWidth = CalcLogicColWidth(totalWidth);

            for (int c = 0; c < _tblLogicVar.ColumnStyles.Count; c++)
                _tblLogicVar.ColumnStyles[c].Width = colWidth;

            _tblLogicVar.Width = colWidth * LogicVarCols + _tblLogicVar.Padding.Horizontal;
            _logicColWidth = colWidth;
        }

        /// <summary>表宽 → 列宽（扣掉表格内边距，避免撑出横向滚动条）</summary>
        private int CalcLogicColWidth(int totalWidth)
        {
            int pad = _tblLogicVar == null ? 0 : _tblLogicVar.Padding.Horizontal;
            int inner = totalWidth - pad;
            if (inner < 400) inner = 400;

            int colWidth = inner / LogicVarCols;
            if (colWidth < 60) colWidth = 60;
            return colWidth;
        }

        /// <summary>刷新逻辑变量监控页（布尔量：有信号绿 / 无信号黄）</summary>
        private void ShowLogicVars()
        {
            if (_tblLogicVar == null || _logicLabels == null) return;
            if (tabControl_Main.SelectedTab != tabPage_LogicVar) return;   // 没显示就不刷，省掉 60 多次属性赋值

            // 面板宽度变了（换分辨率 / 窗体拉伸）就重排列宽，不然右侧会空一块
            int wantCol = CalcLogicColWidth(panel_LogicVar.ClientSize.Width - 8);
            if (Math.Abs(wantCol - _logicColWidth) > 2)
                ApplyLogicTableWidth(panel_LogicVar.ClientSize.Width - 8);

            for (int i = 0; i < _logicItems.Count; i++)
            {
                LogicItem item = _logicItems[i];
                Label lab = _logicLabels[i];
                if (item == null || lab == null) continue;

                string text;
                Color back;
                Color fore;

                if (item.BoolGet != null)
                {
                    bool on = item.BoolGet();
                    text = item.Name + "  " + (on ? "1" : "0");
                    back = on ? Color_SignalOn : Color_SignalOff;
                    fore = on ? Color.FromArgb(0, 97, 0) : Color.FromArgb(156, 87, 0);
                }
                else
                {
                    text = item.Name + "  " + (item.TextGet == null ? "-" : item.TextGet());
                    back = Color_Counter;
                    fore = Color.Black;
                }

                if (lab.Text != text) lab.Text = text;
                if (lab.BackColor != back) lab.BackColor = back;
                if (lab.ForeColor != fore) lab.ForeColor = fore;
            }
        }

        /// <summary>
        /// 监控项清单，顺序＝Signal_Memory.cs 里的分区顺序。
        /// 用 lambda 现取静态字段，不要在构建时把数组/值拷出来，否则 Memory 重新赋值后监控就成死数据了。
        /// </summary>
        private List<KeyValuePair<string, List<LogicItem>>> BuildLogicItemGroups()
        {
            List<KeyValuePair<string, List<LogicItem>>> groups = new List<KeyValuePair<string, List<LogicItem>>>();
            List<LogicItem> list;

            //------------------------------ 料仓供料模块 ------------------------------
            list = new List<LogicItem>();
            AddBoolArray(list, "SiloArryCheckDone", i => Memory.SiloArryCheckDone[i]);
            list.Add(B("LeftSiloFeedSignal", () => Memory.LeftSiloFeedSignal));
            list.Add(B("RightSiloFeedSignal", () => Memory.RightSiloFeedSignal));
            AddBoolArray(list, "UpPlateHaveMat", i => Memory.UpPlateHaveMat[i]);
            AddBoolArray(list, "UpPlateHaveWorkDone", i => Memory.UpPlateHaveWorkDone[i]);
            AddBoolArray(list, "DownPlateHaveMat", i => Memory.DownPlateHaveMat[i]);
            AddBoolArray(list, "DownPlateHaveWorkDone", i => Memory.DownPlateHaveWorkDone[i]);
            AddIntArray(list, "CruWorkingPlate", i => Memory.CruWorkingPlate[i]);
            AddBoolArray(list, "CruWorkingWrokDone", i => Memory.CruWorkingWrokDone[i]);
            groups.Add(new KeyValuePair<string, List<LogicItem>>("料仓供料（料盘上下平台 / 料仓分层完成）", list));

            //------------------------------ A 转盘上料 ------------------------------
            list = new List<LogicItem>();
            AddBoolArray(list, "CurPlateIsDown", i => Memory.CurPlateIsDown[i]);
            AddBoolArray(list, "PlateFeedReadyOK", i => Memory.PlateFeedReadyOK[i]);
            groups.Add(new KeyValuePair<string, List<LogicItem>>("A 转盘上料（平台上下 / 备料 OK）", list));

            //------------------------------ 上料模块 ------------------------------
            list = new List<LogicItem>();
            list.Add(B("AFeedTipPutReady", () => Memory.AFeedTipPutReady));
            list.Add(B("AShellGapHaveMat", () => Memory.AShellGapHaveMat));
            list.Add(B("AG2TipHaveMat", () => Memory.AG2TipHaveMat));
            list.Add(B("AG3TipHaveMat", () => Memory.AG3TipHaveMat));
            groups.Add(new KeyValuePair<string, List<LogicItem>>("上料模块", list));

            //------------------------------ A4 装珠子 ------------------------------
            list = new List<LogicItem>();
            list.Add(B("A4BallFeedDone", () => Memory.A4BallFeedDone));
            list.Add(N("A4BallFeedNGCont", () => Memory.A4BallFeedNGCont));
            list.Add(B("A4TipHaveBall", () => Memory.A4TipHaveBall));
            groups.Add(new KeyValuePair<string, List<LogicItem>>("A4 装珠子工位", list));

            //------------------------------ 当前取放料中转盘 ------------------------------
            list = new List<LogicItem>();
            list.Add(N("CurPutTemplate", () => Memory.CurPutTemplate));
            list.Add(N("CurPickTemplate", () => Memory.CurPickTemplate));
            groups.Add(new KeyValuePair<string, List<LogicItem>>("当前取放料的中转盘（0=A 1=B）", list));

            //------------------------------ 下料模块 ------------------------------
            list = new List<LogicItem>();
            list.Add(B("BFeedTipDone", () => Memory.BFeedTipDone));
            list.Add(B("BFeedTipPutReady", () => Memory.BFeedTipPutReady));
            list.Add(B("BG3TipHaveMat", () => Memory.BG3TipHaveMat));
            list.Add(B("BUnloadLensTipHaveMat", () => Memory.BUnloadLensTipHaveMat));
            list.Add(B("BUnloadGripHaveMat", () => Memory.BUnloadGripHaveMat));
            list.Add(B("BLoadCapTipHaveMat", () => Memory.BLoadCapTipHaveMat));
            list.Add(B("BUnloadGripMatOK", () => Memory.BUnloadGripMatOK));
            list.Add(B("LenscodeFindDone", () => Memory.LenscodeFindDone));
            list.Add(N("CodeSum", () => Memory.CodeSum));
            list.Add(S("StringUnlodeLensCode", () => Memory.StringUnlodeLensCode));
            groups.Add(new KeyValuePair<string, List<LogicItem>>("下料模块（吸嘴 / 夹爪 / 二维码）", list));

            //------------------------------ 中转盘分配 ------------------------------
            list = new List<LogicItem>();
            list.Add(N("G3FeedTip", () => Memory.G3FeedTip));
            list.Add(N("G3UnFeedTip", () => Memory.G3UnFeedTip));
            list.Add(N("G3AllocPocket", () => Memory.G3AllocPocket));
            list.Add(B("G3NeedUnfeed", () => Memory.G3NeedUnfeed));
            groups.Add(new KeyValuePair<string, List<LogicItem>>("中转盘分配", list));

            //------------------------------ B4 装珠子 ------------------------------
            list = new List<LogicItem>();
            list.Add(B("B4BallFeedDone", () => Memory.B4BallFeedDone));
            list.Add(N("B4BallFeedNGCont", () => Memory.B4BallFeedNGCont));
            list.Add(B("B4TipHaveBall", () => Memory.B4TipHaveBall));
            groups.Add(new KeyValuePair<string, List<LogicItem>>("B4 装珠子工位", list));

            return groups;
        }

        #region 监控项构造小工具

        private static LogicItem B(string name, Func<bool> get)
        {
            LogicItem it = new LogicItem();
            it.Name = name;
            it.BoolGet = get;
            return it;
        }

        private static LogicItem N(string name, Func<int> get)
        {
            LogicItem it = new LogicItem();
            it.Name = name;
            it.TextGet = () => get().ToString();
            return it;
        }

        private static LogicItem S(string name, Func<string> get)
        {
            LogicItem it = new LogicItem();
            it.Name = name;
            it.TextGet = () => get();
            return it;
        }

        /// <summary>展开 4 元素布尔数组，显示为 Name[0]~Name[3]</summary>
        private static void AddBoolArray(List<LogicItem> list, string name, Func<int, bool> get)
        {
            for (int i = 0; i < 4; i++)
            {
                int idx = i;   // 闭包捕获局部变量，不要直接用循环变量
                list.Add(new LogicItem
                {
                    Name = name + "[" + idx + "]",
                    BoolGet = () => get(idx)
                });
            }
        }

        /// <summary>展开 4 元素 int 数组</summary>
        private static void AddIntArray(List<LogicItem> list, string name, Func<int, int> get)
        {
            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                list.Add(N(name + "[" + idx + "]", () => get(idx)));
            }
        }

        #endregion

        #endregion
    }
}
