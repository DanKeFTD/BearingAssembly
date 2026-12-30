using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// 运行监控页，分两个页签（tabControl_Main）：
    ///   【步骤监控】tabPage_StepMonitor —— 按 MainProcess.AutoRunFunction() 的调用顺序排布：
    ///       ① 整机总流程（节拍 / 回零 / A→B 交接 / 整机状态 / 整机标志）
    ///       ② 料仓 1~4 供料主流程 + 检层      ③ 料仓 1~4 托盘上料 / 下料
    ///       ④ 料仓 1~4 上下料板并行流程（Logic_SiloWork）      ⑤ 扫描周期
    ///       ⑥⑦ A / B 转盘 各工位回零
    ///       ⑧ A 转盘自动步骤（A1/A3/A4/A4供珠/A5/A6）
    ///       ⑨ A 侧上料主流程 + 子流程（Logic_TrayPickMain）
    ///       ⑩ A 侧吸头扫码主 / 子 / 抛料（Logic_ATipScanMain）
    ///       ⑪ B 侧吸头扫码主 / 子（Logic_BTipScanMain）
    ///       ⑫ B 转盘自动步骤（B1/B2/B4/B4供珠/B5/B6/B7/B8）
    ///       ⑬ B 侧料盘主流程 + 子流程（Logic_BTrayMainWork）
    ///       ⑭ NG 盘下料流程：供盘 g_AutoNgPlateFeedStep / 放料 g_AutoNgPlatePutStep（Logic_NGTrayFeedMainStep）
    ///       ⑮ 针头对针步骤 A3/A6/B6 + 结果（对针页【一键对针】触发 Logic_AutoA3/A6/B6NeedleAlign）
    ///       ⑯ 针头清洗步骤 A3/A6/B6 + 结果（清洗页【一键清洗】触发 Logic_NeedleClean）
    ///       ⑰ A / B 转盘 8 个穴位的产品状态（0=空位，1~8=已完成的最大工位号，NG 显示 红色+!）
    ///       ⑱ 步骤值说明   ⑲ 工位耗时（秒，每完成一拍刷新一次，数据来自 StationCost）
    ///   【逻辑变量监控】tabPage_LogicVar —— 承载 panel_LogicVar，逐项对照 Signal_Memory.cs 的 Memory 字段：
    ///       ①~⑩ 布尔逻辑量 / 计数器 / 码号 / 吸头物料状态（A、B 两侧都覆盖）
    ///       ⑪ NG 盘下料 3 项（NGTrayFeedSignal / NgTrayHaveTray / NgTrayWorkDone）
    ///       ⑫ 单料供料 / 测高屏蔽 4 项（SingleMatFeedDone / SingleMatFeedHoleNum / CurSingleMatFeedCount / TempMeasureHeigh）
    ///       ⑬ 转盘二维码表（dgv_TrayQr）：2 行（A 盘 / B 盘）× 8 列（穴位 1~8）
    /// 页面只读，由 Form_Main.UpdateMachineStatusDisplays() 周期调用 ShowStatus() 刷新。
    /// ===== 2026-12-28 修改说明（巡视整个项目流程后的改版）=====
    ///   1) 旧版内容 1774x1038，而承载面板只有 1772x645：右侧超 2px 出横向滚动条、下半页要滚才能看到；
    ///      本版按 4 列 × 434 宽重排（总高 ≤ 634），一屏看完、无滚动条。
    ///   2) 按 MainProcess 实际流程补 3 组：⑭ NG 盘下料（Logic_NGTrayFeedMainStep，旧页完全没显示）、
    ///      ⑮ 针头对针步骤、⑯ 针头清洗步骤（都是对针页/清洗页一键触发的真流程，步骤变量在 MainProcess 里）。
    ///   3) ① 增「整机标志」（自动/手动、已复位/未复位、暂停中/清料中）——暂停时整机运行状态仍是 AutoRun，单看它看不出暂停；
    ///      ⑬⑭ 两组穴位合并为 ⑰ 一组；逻辑变量页补 ⑪⑫ 两组 7 项。
    /// </summary>
    //【2026-12-28 修改前原文】
    //运行监控页，分两个页签（tabControl_Main）：
    //  【步骤监控】tabPage_StepMonitor —— 按 MainProcess.AutoRunFunction() 的调用顺序排布：
    //       ① 整机总流程（节拍 / 回零 / A→B 交接 / 整机状态）
    //       ② 料仓 1~4 供料主流程 + 检层      ③ 料仓 1~4 托盘上料 / 下料
    //       ④ 料仓 1~4 上下料板并行流程（Logic_SiloWork）
    //       ⑤⑥ A / B 转盘 各工位回零
    //       ⑦ A 转盘自动步骤（A1/A3/A4/A4供珠/A5/A6）
    //       ⑧ A 侧上料主流程 + 子流程（Logic_TrayPickMain）
    //       ⑨ A 侧吸头扫码主 / 子 / 抛料（Logic_ATipScanMain）
    //       ⑩ B 侧吸头扫码主 / 子（Logic_BTipScanMain）
    //       ⑪ B 转盘自动步骤（B1/B2/B4/B4供珠/B5/B6/B7/B8）
    //       ⑫ B 侧料盘主流程 + 子流程（Logic_BTrayMainWork）
    //       ⑬⑭ A、B 转盘 8 个穴位的产品状态（0=空位，1~8=已完成的最大工位号，NG 显示 红色+!）
    //       ⑮ 扫描周期   ⑯ 步骤值说明   ⑰ 工位耗时（秒，每完成一拍刷新一次，数据来自 StationCost）
    //  【逻辑变量监控】tabPage_LogicVar —— 承载 panel_LogicVar，逐项对照 Signal_Memory.cs 的 Memory 字段：
    //       ①~⑩ 布尔逻辑量 / 计数器 / 码号 / 吸头物料状态（A、B 两侧都覆盖）
    //       ⑪ 转盘二维码表（dgv_TrayQr）：2 行（A 盘 / B 盘）× 8 列（穴位 1~8）
    //页面只读，由 Form_Main.UpdateMachineStatusDisplays() 周期调用 ShowStatus() 刷新。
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
        /// <summary>穴位 NG / 流程异常结束（红色）</summary>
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
        private TextBox[] _siloWorkBox;      // 料仓 1~4 上下料板并行流程（2026-12-11 新增）
        private TextBox[] _aPocketBox;       // A 盘 1~8 号穴位
        private TextBox[] _bPocketBox;       // B 盘 1~8 号穴位

        /// <summary>上一次刷新工位耗时表时"已完成拍数"。相等就说明这一拍还没跑完，界面不动。</summary>
        private int _costCycleVersion = -1;

        //------------------------- 逻辑变量监控页（tabPage_LogicVar）-------------------------
        //===== 2026-12-28 修改：新增 ⑪ NG 盘下料（3 项）、⑫ 单料供料/测高屏蔽（4 项）两组，控件 11→13 个 GroupBox、81→88 个 Label
        //      （旧行写的 82 是更早留下的旧数，运行期以 _memItems.Count 为准；旧行原文保留在下面注释里）=====
        //【修改前原文】// 控件（11 个 GroupBox + 82 个 Label）在 Form_Auto_Signal.Designer.cs 里，
        // 控件（13 个 GroupBox + 88 个 Label）在 Form_Auto_Signal.Designer.cs 里，
        // 这里只做"label → Memory 变量"的绑定和刷新。

        /// <summary>监控项绑定表，构造时建一次</summary>
        private List<MemItem> _memItems;

        /// <summary>
        /// 一条监控项：
        ///   Bool 非空 → 布尔逻辑量，有信号(1) 绿底 / 无信号(0) 黄底；
        ///   Text 非空 → 计数器 / 字符串，白底显示数值，不参与 有/无 信号配色。
        /// </summary>
        private sealed class MemItem
        {
            public Label Lab;
            public string Name;       // 变量名，取自设计器里 label 的 Text
            public Func<bool> Bool;
            public Func<string> Text;
        }

        #endregion

        #region 构造

        /// <summary>设计器用的无参构造</summary>
        public Form_Auto_Signal()
        {
            InitializeComponent();
            BindControlArrays();
            BindMemoryItems();
            BindTrayQr();
        }

        public Form_Auto_Signal(bool CanEdit)
        {
            InitializeComponent();
            BindControlArrays();
            BindMemoryItems();
            BindTrayQr();
        }

        /// <summary>把同类控件收进数组，刷新时按料仓号 / 工位号循环即可</summary>
        private void BindControlArrays()
        {
            _siloStepBox = new TextBox[] { tbx_Silo1Step, tbx_Silo2Step, tbx_Silo3Step, tbx_Silo4Step };
            _siloCheckBox = new TextBox[] { tbx_Silo1Check, tbx_Silo2Check, tbx_Silo3Check, tbx_Silo4Check };
            _trayLoadBox = new TextBox[] { tbx_Tray1Load, tbx_Tray2Load, tbx_Tray3Load, tbx_Tray4Load };
            _trayUnLoadBox = new TextBox[] { tbx_Tray1UnLoad, tbx_Tray2UnLoad, tbx_Tray3UnLoad, tbx_Tray4UnLoad };
            // 2026-12-11 新增：料仓 1~4 上下料板并行流程（g_AutoSiloWork）
            _siloWorkBox = new TextBox[] { tbx_SiloWork1, tbx_SiloWork2, tbx_SiloWork3, tbx_SiloWork4 };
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
                ShowMemoryItems();
                ShowTrayQr();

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

                //===== 2026-12-11 修改：分组编号 ⑫ → ⑰（步骤监控页重新编号）=====
                //grp_Cost.Text = "⑫ 工位耗时（秒）· 已完成 " + StationCost.CycleVersion + " 拍";
                //===== 2026-12-28 修改：分组编号 ⑰ → ⑲（按 4 列重排后重新编号，旧行保留在下面注释里）=====
                //grp_Cost.Text = "⑰ 工位耗时（秒）· 已完成 " + StationCost.CycleVersion + " 拍";
                grp_Cost.Text = "⑲ 工位耗时（秒）· 已完成 " + StationCost.CycleVersion + " 拍";
            }
            catch (Exception)
            {
                // 表格刷新失败不能让主流程停
            }
        }

        /// <summary>
        /// 刷新所有流程步骤。
        /// 2026-12-11 重排：按 MainProcess.AutoRunFunction() 的实际调用顺序分组，
        /// 补齐原来没有显示的 ④上下料板并行 / ⑧A侧上料 / ⑨A侧扫码 / ⑩B侧扫码 / ⑫B侧料盘，
        /// A→B 交接从"A 转盘"挪到"① 整机总流程"（它本来就是节拍机触发的整机流程）。
        /// 原 ShowAllSteps 的每一条赋值都还在，只是换了分组和行序（旧文件备份在 Temp\signal_bak）。
        /// 2026-12-28：分组按 4 列重排重新编号（⑤⑥→⑥⑦、⑦→⑧、⑧→⑨、⑨→⑩、⑩→⑪、⑪→⑫、⑫→⑬），
        ///   并补 ① 整机标志（SetMachineFlags）、⑭ NG 盘下料（g_AutoNgPlateFeedStep / g_AutoNgPlatePutStep）、
        ///   ⑮ 对针步骤、⑯ 清洗步骤；另外注释掉一行重复的 B4 回零赋值（12-11 补控件时粘重了）。
        /// </summary>
        private void ShowAllSteps()
        {
            //===== 2026-12-28 修改：本方法各段注释里的分组编号跟着新排布改了（原 ⑤⑥⑦⑧⑨⑩⑪⑫ → 新 ⑥⑦⑧⑨⑩⑪⑫⑬），
            //      赋值逻辑一行未动；只在 ① 补「整机标志」、末尾补 ⑭⑮⑯ 三组 =====
            //-------------- ① 整机总流程 --------------
            SetStep(tbx_TaktStep, MainProcess.g_AutoTaktStep);           // 节拍任务分配
            SetStep(tbx_HomeMainStep, MainProcess.g_HomeAttachStep);     // 回零总流程
            SetStep(tbxAtoBFeedStep, MainProcess.g_AutoAtoBFeedStep);    // A→B 交接
            SetMachineStep(tbx_MachineRunStep);                          // 整机运行状态（2026-12-11 新增）
            SetMachineFlags(tbx_MachineFlags);                           // 整机标志（2026-12-28 新增：模式 / 复位 / 暂停 / 清料）

            //-------------- ② 料仓 1~4 · 供料主流程 / 检层 --------------
            for (int i = 0; i < 4; i++)
            {
                SetStep(_siloStepBox[i], MainProcess.g_AutoSiloFeed[i]);     // 供料主流程
                SetStep(_siloCheckBox[i], MainProcess.g_SiloAutoCheck[i]);   // 检层子流程
            }

            //-------------- ③ 料仓 1~4 · 托盘上料 / 下料 --------------
            for (int i = 0; i < 4; i++)
            {
                SetStep(_trayLoadBox[i], MainProcess.g_TrayLoad[i]);         // 托盘上料
                SetStep(_trayUnLoadBox[i], MainProcess.g_TrayUnLoad[i]);     // 托盘下料
            }

            //-------------- ④ 料仓 1~4 · 上下料板并行流程（2026-12-11 新增）--------------
            for (int i = 0; i < 4; i++)
            {
                SetStep(_siloWorkBox[i], MainProcess.g_AutoSiloWork[i]);     // Logic_SiloWork(0~3)
            }

            //-------------- ⑥ A 转盘 · 工位回零 --------------
            SetStep(tbx_A1Home, MainProcess.g_A1Home);
            SetStep(tbx_A3Home, MainProcess.g_A3Home);
            SetStep(tbx_A4Home, MainProcess.g_A4Home);
            SetStep(tbx_A5Home, MainProcess.g_A5Home);
            SetStep(tbx_A6Home, MainProcess.g_A6Home);
            SetStep(tbxAtoBHome, MainProcess.g_AtoBHome);

            //-------------- ⑦ B 转盘 · 工位回零 --------------
            SetStep(tbx_B1Home, MainProcess.g_B1Home);
            SetStep(tbx_B2Home, MainProcess.g_B2Home);
            SetStep(tbx_B4Home, MainProcess.g_B4Home);
            //===== 2026-12-11 修改：页面上补回 B4 回零控件（⑥ B 转盘 · 工位回零），恢复显示（旧行保留在上面注释里）=====
            SetStep(tbx_B4Home, MainProcess.g_B4Home);
            //===== 2026-12-28 修改：上一行已经赋过 tbx_B4Home，这一行是 12-11 补控件时重复粘的（两行赋值完全相同），注释停用（原文保留在下面）=====
            //SetStep(tbx_B4Home, MainProcess.g_B4Home);
            SetStep(tbx_B5Home, MainProcess.g_B5Home);
            SetStep(tbx_B6Home, MainProcess.g_B6Home);
            SetStep(tbx_B7Home, MainProcess.g_B7Home);
            SetStep(tbx_B8Home, MainProcess.g_B8Home);

            //-------------- ⑧ A 转盘 · 自动步骤 --------------
            SetStep(tbx_A1LoadStep, MainProcess.g_AutoA1LoadStep);           // A1 上料
            SetStep(tbx_A3GlueStep, MainProcess.g_AutoA3GlueStep);           // A3 涂脂
            SetStep(tbx_A4BallStep, MainProcess.g_AutoA4BallStep);           // A4 装珠
            SetStep(tbx_A4FeedBallStep, MainProcess.g_AutoA4FeedBallStep);   // A4 供珠
            SetStep(tbx_A5LensStep, MainProcess.g_AutoA5LensStep);           // A5 组装
            SetStep(tbx_A6GreaseStep, MainProcess.g_AutoA6GreaseStep);       // A6 涂脂

            //-------------- ⑨ A 侧上料 · 主流程 / 子流程（2026-12-11 新增）--------------
            SetStep(tbx_ATrayPickMainStep, MainProcess.g_AutoTrayPickStep);      // A侧Tray盘供料主流程
            SetStep(tbx_ASubATrayPhoto, MainProcess.g_AutoSubATrayPhoto);        // Tray 拍照子流程
            SetStep(tbx_ASubATrayPick, MainProcess.g_AutoSubATrayPick);          // Tray 取料子流程
            SetStep(tbx_ASubATipPhoto, MainProcess.g_AutoSubATipPhoto);          // 吸头下方拍照子流程

            //-------------- ⑩ A 侧吸头扫码 · 主 / 子 / 抛料（2026-12-11 新增）--------------
            SetStep(tbx_ATipScanMainStep, MainProcess.g_AutoTipScanMainStep);    // 吸头扫码主流程
            SetStep(tbx_ATipScanSubStep, MainProcess.g_AutoTipScanSubStep);      // 吸头扫码子流程
            SetStep(tbx_ATipThrowSubStep, MainProcess.g_AutoTipThrowSubStep);    // 抛料子流程

            //-------------- ⑪ B 侧吸头扫码 · 主 / 子（2026-12-11 新增）--------------
            SetStep(tbx_BTipScanMainStep, MainProcess.g_AutoBTipScanMainStep);   // B侧吸头扫码主流程
            SetStep(tbx_BSubBProScan, MainProcess.g_AutoSubBProScan);            // B侧夹爪扫码子流程
            SetStep(tbx_BSubG3ProScan, MainProcess.g_AutoSubG3ProScan);          // B侧G3扫码子流程

            //-------------- ⑫ B 转盘 · 自动步骤 --------------
            SetStep(tbx_B1LoadUnloadStep, MainProcess.g_AutoB1LoadUnloadStep);   // B1 上下料
            SetStep(tbx_B2FlipStep, MainProcess.g_AutoB2FlipStep);               // B2 翻转
            SetStep(tbx_B4BallStep, MainProcess.g_AutoB4BallStep);               // B4 装珠
            SetStep(tbx_B4FeedBallStep, MainProcess.g_AutoB4FeedBallStep);       // B4 供珠
            SetStep(tbx_B5AssemblyStep, MainProcess.g_AutoB5AssemblyStep);       // B5 组装
            SetStep(tbx_B6GreaseStep, MainProcess.g_AutoB6GreaseStep);           // B6 涂胶
            SetStep(tbx_B7BakingStep, MainProcess.g_AutoB7BakingStep);           // B7 固化
            SetStep(tbx_B8FlipStep, MainProcess.g_AutoB8FlipStep);               // B8 翻转

            //-------------- ⑬ B 侧料盘 · 主流程 / 子流程（2026-12-11 新增）--------------
            SetStep(tbx_BTrayStep, MainProcess.g_AutoBTrayStep);                 // B工位Tray盘上下料主流程
            SetStep(tbx_BCapTrayPickStep, MainProcess.g_AutoBCapTrayPickStep);   // B侧Tray盘供料子流程
            SetStep(tbx_BSubBTrayPhoto, MainProcess.g_AutoSubBTrayPhoto);        // BTray拍照子流程
            SetStep(tbx_BSubBCapTrayPick, MainProcess.g_AutoSubBCapTrayPick);    // B侧取料子流程
            SetStep(tbx_BSubBTipPhoto, MainProcess.g_AutoSubBTipPhoto);          // B下方拍照子流程
            SetStep(tbx_BTrayUnloadStep, MainProcess.g_AutoBTrayUnloadStep);     // B侧Tray盘下料流程
            SetStep(tbx_BSubTempPlatePickStep, MainProcess.g_AutoSubTempPlatePickStep); // 中转取料子流程
            SetStep(tbx_BProTrayPutStep, MainProcess.g_AutoProTrayPutStep);      // 成品料盘还料中
            SetStep(tbx_AutoGetTempPlate, MainProcess.g_AutoGetTempPlate);       // B1 中转盘取料

            //-------------- ⑭ NG 盘下料流程（2026-12-28 新增：Logic_NGTrayFeedMainStep 供盘 / NGTrayPutSubStep 放料）--------------
            SetStep(tbx_NgPlateFeedStep, MainProcess.g_AutoNgPlateFeedStep);     // NG盘 供盘流程（上NG盘 / NG盘满料下盘）
            SetStep(tbx_NgPlatePutStep, MainProcess.g_AutoNgPlatePutStep);       // NG盘 放料流程（NG 成品放进 NG 盘穴位）

            //-------------- ⑮ 针头对针步骤（2026-12-28 新增：对针页【一键对针】触发 Logic_AutoA3/A6/B6NeedleAlign）--------------
            SetAlignStep(tbx_A3AlignStep, tbx_A3AlignResult, MainProcess.g_AutoA3NeedleAlignStep, MainProcess.g_A3NeedleAlign);
            SetAlignStep(tbx_A6AlignStep, tbx_A6AlignResult, MainProcess.g_AutoA6NeedleAlignStep, MainProcess.g_A6NeedleAlign);
            SetAlignStep(tbx_B6AlignStep, tbx_B6AlignResult, MainProcess.g_AutoB6NeedleAlignStep, MainProcess.g_B6NeedleAlign);

            //-------------- ⑯ 针头清洗步骤（2026-12-28 新增：清洗页【一键清洗】触发 Logic_NeedleClean）--------------
            SetCleanStep(tbx_A3CleanStep, tbx_A3CleanResult, MainProcess.g_A3NeedleCleanStep);
            SetCleanStep(tbx_A6CleanStep, tbx_A6CleanResult, MainProcess.g_A6NeedleCleanStep);
            SetCleanStep(tbx_B6CleanStep, tbx_B6CleanResult, MainProcess.g_B6NeedleCleanStep);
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
        /// 空闲(StepWait / None) → 白；完成(Done / StepDone / HomeDone / StepAllFull) → 绿；
        /// 异常结束(StepAllNgDone / StepPhotoNg) → 红；其余(StepN) → 黄
        /// </summary>
        private void SetStep(TextBox box, object step)
        {
            if (box == null) return;

            string text = step == null ? "None" : step.ToString();
            Color back;
            if (text == "StepWait" || text == "None") back = Color_Idle;
            //===== 2026-12-11 修改：新增的 A/B 侧子流程用的完成值是 StepDone / StepAllFull，异常结束是 StepAllNgDone / StepPhotoNg，一并认颜色（旧判断只认 Done / HomeDone）=====
            //else if (text == "Done" || text == "HomeDone") back = Color_Finish;
            else if (text == "Done" || text == "HomeDone" || text == "StepDone" || text == "StepAllFull") back = Color_Finish;
            //===== 2026-12-28 修改：补 2 个漏掉的"异常结束"枚举名（也是报警+暂停的终止态，原来落到黄色运行中）：
            //      StepSingleDone = 取料/拍照 NG 或穴位不许放料；StepChekNGStep = 检层无可用料盘（旧行保留在下面注释里）=====
            //else if (text == "StepAllNgDone" || text == "StepPhotoNg") back = Color_PocketNG;
            else if (text == "StepAllNgDone" || text == "StepPhotoNg" || text == "StepSingleDone" || text == "StepChekNGStep") back = Color_PocketNG;
            else back = Color_Running;

            // 值没变就不重设，避免定时刷新时整页重绘闪烁
            if (box.Text != text) box.Text = text;
            if (box.BackColor != back) box.BackColor = back;
        }

        /// <summary>
        /// 2026-12-11 新增：整机运行状态（Logic.MachineRunStep）。
        /// 它不是 StepNN 型的状态机，单独配色：待复位/待机 = 白，复位中/自动中 = 黄，报警 = 红。
        /// </summary>
        private void SetMachineStep(TextBox box)
        {
            if (box == null) return;

            Logic.MachineStatus sta = Logic.MachineRunStep;
            string text = sta.ToString();
            Color back;
            switch (sta)
            {
                case Logic.MachineStatus.WaitHome:
                case Logic.MachineStatus.Standby:
                    back = Color_Idle;
                    break;
                case Logic.MachineStatus.Homing:
                case Logic.MachineStatus.AutoRun:
                    back = Color_Running;
                    break;
                case Logic.MachineStatus.Arm:
                    back = Color_PocketNG;
                    break;
                default:
                    back = Color_Idle;
                    break;
            }

            if (box.Text != text) box.Text = text;
            if (box.BackColor != back) box.BackColor = back;
        }

        /// <summary>
        /// 2026-12-28 新增：整机标志（模式 / 复位 / 暂停 / 清料）。
        /// 整机运行状态（SetMachineStep）只看 Logic.MachineRunStep：暂停中、清料中它都还是 AutoRun，
        /// 这里把 MachineAutoMode / MachineHomeDone / MachinePauseFlag / MachineStopFlag 合起来显示。
        /// 暂停中 / 清料中 = 黄（同"运行中"），其它 = 白。
        /// </summary>
        private void SetMachineFlags(TextBox box)
        {
            if (box == null) return;

            bool bPause = Logic.MachinePauseFlag;
            bool bStop = Logic.MachineStopFlag;

            string text = (Logic.MachineAutoMode ? "自动模式" : "手动模式")
                        + (Logic.MachineHomeDone ? " · 已复位" : " · 未复位");
            if (bPause) text += " · 暂停中";
            else if (bStop) text += " · 清料中";

            Color back = (bPause || bStop) ? Color_Running : Color_Idle;

            if (box.Text != text) box.Text = text;
            if (box.BackColor != back) box.BackColor = back;
        }

        /// <summary>
        /// 2026-12-28 新增：针头对针流程显示（步骤框 + 结果框）。
        /// 对针流程正常/异常结束都会把步骤回 StepWait（见 MainProcess_NeedleAlign），所以结果要看 NeedleAlignState.ResultCode：
        ///   Wait = "—"(白)   Running / 步骤未回 StepWait = "运行中"(黄)
        ///   DoneOK = "OK"(绿；OutOfTolerance 超差显示 "OK 超差" 黄)   DoneNG = "NG"(红)
        /// </summary>
        private void SetAlignStep(TextBox stepBox, TextBox resultBox, NeedleAlignStep step, NeedleAlignState state)
        {
            SetStep(stepBox, step);
            if (resultBox == null || state == null) return;

            string text;
            Color back;
            if (step != NeedleAlignStep.StepWait || state.ResultCode == NeedleAlignResult.Running)
            {
                text = "运行中";
                back = Color_Running;
            }
            else
            {
                switch (state.ResultCode)
                {
                    case NeedleAlignResult.DoneOK:
                        text = state.OutOfTolerance ? "OK 超差" : "OK";
                        back = state.OutOfTolerance ? Color_Running : Color_Finish;
                        break;
                    case NeedleAlignResult.DoneNG:
                        text = "NG";
                        back = Color_PocketNG;
                        break;
                    default:
                        text = "—";
                        back = Color_Idle;
                        break;
                }
            }

            if (resultBox.Text != text) resultBox.Text = text;
            if (resultBox.BackColor != back) resultBox.BackColor = back;
        }

        /// <summary>
        /// 2026-12-28 新增：针头清洗流程显示（步骤框 + 结果框）。
        /// 清洗流程结束同样把步骤回 StepWait（见 MainProcess_NeedleClean）：Result=true → "OK"(绿)；
        /// Result=false 且 ErrorMsg 非空 → "NG"(红)；都没跑过（ErrorMsg 为空）→ "—"(白)；步骤没回 StepWait → "运行中"(黄)。
        /// </summary>
        private void SetCleanStep(TextBox stepBox, TextBox resultBox, NeedleCleanStepObj stepObj)
        {
            if (stepObj == null) return;
            SetStep(stepBox, stepObj.Step);
            if (resultBox == null) return;

            string text;
            Color back;
            if (stepObj.Step != NeedleCleanStep.StepWait)
            {
                text = "运行中";
                back = Color_Running;
            }
            else if (stepObj.Result)
            {
                text = "OK";
                back = Color_Finish;
            }
            else if (!string.IsNullOrEmpty(stepObj.ErrorMsg))
            {
                text = "NG";
                back = Color_PocketNG;
            }
            else
            {
                text = "—";
                back = Color_Idle;
            }

            if (resultBox.Text != text) resultBox.Text = text;
            if (resultBox.BackColor != back) resultBox.BackColor = back;
        }

        #endregion

        #region 逻辑变量监控页（tabPage_LogicVar）

        /// <summary>
        /// 把设计器里的 label 和 Memory 的字段绑起来（构造时调用一次）。
        /// 以后加监控项：在设计器里复制一个 label 改个名，然后在这里补一行 AddB / AddN。
        /// 2026-12-11 按 Signal_Memory.cs 现有字段重排：删掉 2 个已被注释掉的旧字段，
        /// 补上 A/B 两侧吸头物料状态 20 项（AAllTipScanDone / ATipStatueArry / 扫码重试 / 拍照NG / 码号 / B 侧同组）。
        /// 2026-12-28：旧注释写的 82 个 label 实际是 81 项；本次对 Signal_Memory.cs 逐字段核了一遍，
        ///   补上漏掉的 7 项（⑪ NG 盘下料 3 项 + ⑫ 单料供料/测高屏蔽 4 项）→ 共 88 项，Memory 字段除调试开关 Test 外已全部上页面。
        /// </summary>
        private void BindMemoryItems()
        {
            _memItems = new List<MemItem>();

            //---- ① 料仓供料 ----
            AddB(lab_Mem_SiloArryCheckDone0, () => Memory.SiloArryCheckDone[0]);
            AddB(lab_Mem_SiloArryCheckDone1, () => Memory.SiloArryCheckDone[1]);
            AddB(lab_Mem_SiloArryCheckDone2, () => Memory.SiloArryCheckDone[2]);
            AddB(lab_Mem_SiloArryCheckDone3, () => Memory.SiloArryCheckDone[3]);
            AddB(lab_Mem_LeftSiloFeedSignal, () => Memory.LeftSiloFeedSignal);
            AddB(lab_Mem_RightSiloFeedSignal, () => Memory.RightSiloFeedSignal);
            AddB(lab_Mem_UpPlateHaveMat0, () => Memory.UpPlateHaveMat[0]);
            AddB(lab_Mem_UpPlateHaveMat1, () => Memory.UpPlateHaveMat[1]);
            AddB(lab_Mem_UpPlateHaveMat2, () => Memory.UpPlateHaveMat[2]);
            AddB(lab_Mem_UpPlateHaveMat3, () => Memory.UpPlateHaveMat[3]);
            AddB(lab_Mem_UpPlateHaveWorkDone0, () => Memory.UpPlateHaveWorkDone[0]);
            AddB(lab_Mem_UpPlateHaveWorkDone1, () => Memory.UpPlateHaveWorkDone[1]);
            AddB(lab_Mem_UpPlateHaveWorkDone2, () => Memory.UpPlateHaveWorkDone[2]);
            AddB(lab_Mem_UpPlateHaveWorkDone3, () => Memory.UpPlateHaveWorkDone[3]);
            AddB(lab_Mem_DownPlateHaveMat0, () => Memory.DownPlateHaveMat[0]);
            AddB(lab_Mem_DownPlateHaveMat1, () => Memory.DownPlateHaveMat[1]);
            AddB(lab_Mem_DownPlateHaveMat2, () => Memory.DownPlateHaveMat[2]);
            AddB(lab_Mem_DownPlateHaveMat3, () => Memory.DownPlateHaveMat[3]);
            AddB(lab_Mem_DownPlateHaveWorkDone0, () => Memory.DownPlateHaveWorkDone[0]);
            AddB(lab_Mem_DownPlateHaveWorkDone1, () => Memory.DownPlateHaveWorkDone[1]);
            AddB(lab_Mem_DownPlateHaveWorkDone2, () => Memory.DownPlateHaveWorkDone[2]);
            AddB(lab_Mem_DownPlateHaveWorkDone3, () => Memory.DownPlateHaveWorkDone[3]);
            AddN(lab_Mem_CruWorkingPlate0, () => Memory.CruWorkingPlate[0].ToString());
            AddN(lab_Mem_CruWorkingPlate1, () => Memory.CruWorkingPlate[1].ToString());
            AddN(lab_Mem_CruWorkingPlate2, () => Memory.CruWorkingPlate[2].ToString());
            AddN(lab_Mem_CruWorkingPlate3, () => Memory.CruWorkingPlate[3].ToString());
            AddB(lab_Mem_CruWorkingWrokDone0, () => Memory.CruWorkingWrokDone[0]);
            AddB(lab_Mem_CruWorkingWrokDone1, () => Memory.CruWorkingWrokDone[1]);
            AddB(lab_Mem_CruWorkingWrokDone2, () => Memory.CruWorkingWrokDone[2]);
            AddB(lab_Mem_CruWorkingWrokDone3, () => Memory.CruWorkingWrokDone[3]);

            //---- ② A 转盘上料（程序里 8 项都没有赋值点，恒为 0，仅作对照）----
            AddB(lab_Mem_CurPlateIsDown0, () => Memory.CurPlateIsDown[0]);
            AddB(lab_Mem_CurPlateIsDown1, () => Memory.CurPlateIsDown[1]);
            AddB(lab_Mem_CurPlateIsDown2, () => Memory.CurPlateIsDown[2]);
            AddB(lab_Mem_CurPlateIsDown3, () => Memory.CurPlateIsDown[3]);
            AddB(lab_Mem_PlateFeedReadyOK0, () => Memory.PlateFeedReadyOK[0]);
            AddB(lab_Mem_PlateFeedReadyOK1, () => Memory.PlateFeedReadyOK[1]);
            AddB(lab_Mem_PlateFeedReadyOK2, () => Memory.PlateFeedReadyOK[2]);
            AddB(lab_Mem_PlateFeedReadyOK3, () => Memory.PlateFeedReadyOK[3]);

            //---- ③ 上料模块 ----
            AddB(lab_Mem_AFeedTipPutReady, () => Memory.AFeedTipPutReady);
            AddB(lab_Mem_AShellGapHaveMat, () => Memory.AShellGapHaveMat);
            AddB(lab_Mem_AG2TipHaveMat, () => Memory.AG2TipHaveMat);
            AddB(lab_Mem_AG3TipHaveMat, () => Memory.AG3TipHaveMat);

            //---- ④ A4 装珠子 ----
            AddB(lab_Mem_A4BallFeedDone, () => Memory.A4BallFeedDone);
            AddN(lab_Mem_A4BallFeedNGCont, () => Memory.A4BallFeedNGCont.ToString());
            AddB(lab_Mem_A4TipHaveBall, () => Memory.A4TipHaveBall);

            //---- ⑤ A 侧吸头物料状态（2026-12-11 新增：扫码 / 扫码重试 / 拍照NG / 码号）----
            //   ATipStatueArry / g_TrayScanRetry / g_TrayPhotoFail / g_TrayCode 的下标即 TrayMat：
            //   0 = 外壳(夹爪)  1 = G2镜头  2 = G3镜头
            AddB(lab_Mem_AAllTipScanDone, () => Memory.AAllTipScanDone);
            AddN(lab_Mem_ATipStatueArry0, () => TipStatueText(Memory.ATipStatueArry[0]));
            AddN(lab_Mem_ATipStatueArry1, () => TipStatueText(Memory.ATipStatueArry[1]));
            AddN(lab_Mem_ATipStatueArry2, () => TipStatueText(Memory.ATipStatueArry[2]));
            AddN(lab_Mem_g_TrayScanRetry0, () => Memory.g_TrayScanRetry[0].ToString());
            AddN(lab_Mem_g_TrayScanRetry1, () => Memory.g_TrayScanRetry[1].ToString());
            AddN(lab_Mem_g_TrayScanRetry2, () => Memory.g_TrayScanRetry[2].ToString());
            AddN(lab_Mem_g_TrayPhotoFail0, () => Memory.g_TrayPhotoFail[0].ToString());
            AddN(lab_Mem_g_TrayPhotoFail1, () => Memory.g_TrayPhotoFail[1].ToString());
            AddN(lab_Mem_g_TrayPhotoFail2, () => Memory.g_TrayPhotoFail[2].ToString());
            AddN(lab_Mem_g_TrayCode0, () => Memory.g_TrayCode[0]);
            AddN(lab_Mem_g_TrayCode1, () => Memory.g_TrayCode[1]);
            AddN(lab_Mem_g_TrayCode2, () => Memory.g_TrayCode[2]);

            //---- ⑥ 下料模块 ----
          //  AddB(lab_Mem_BFeedTipDone, () => Memory.BFeedTipDone);
            AddB(lab_Mem_BFeedTipPutReady, () => Memory.BFeedTipPutReady);
            AddB(lab_Mem_BG3TipHaveMat, () => Memory.BG3TipHaveMat);
            //AddB(lab_Mem_BUnloadLensTipHaveMat, () => Memory.BUnloadLensTipHaveMat);
            //===== 2026-12-11 修改：Memory.BUnloadLensTipHaveMat 字段已在 Signal_Memory.cs 里注释掉，对应 label 一并删除（旧行保留在上面注释里）=====
            AddB(lab_Mem_BUnloadGripHaveMat, () => Memory.BUnloadGripHaveMat);
            AddB(lab_Mem_BLoadCapTipHaveMat, () => Memory.BLoadCapTipHaveMat);
            AddB(lab_Mem_BUnloadGripMatOK, () => Memory.BUnloadGripMatOK);
            //AddB(lab_Mem_LenscodeFindDone, () => Memory.LenscodeFindDone);
            //===== 2026-12-11 修改：Memory.LenscodeFindDone 字段已在 Signal_Memory.cs 里注释掉，对应 label 一并删除（旧行保留在上面注释里）=====
            AddN(lab_Mem_CodeSum, () => Memory.CodeSum.ToString());
            AddN(lab_Mem_StringUnlodeLensCode, () => Memory.StringUnlodeLensCode);

            //---- ⑦ 中转盘分配 ----
            AddN(lab_Mem_G3FeedTip, () => Memory.G3FeedTip.ToString());
            AddN(lab_Mem_G3UnFeedTip, () => Memory.G3UnFeedTip.ToString());
            AddN(lab_Mem_G3AllocPocket, () => Memory.G3AllocPocket.ToString());
            AddB(lab_Mem_G3NeedUnfeed, () => Memory.G3NeedUnfeed);

            //---- ⑧ B4 装珠子 ----
            AddB(lab_Mem_B4BallFeedDone, () => Memory.B4BallFeedDone);
            AddN(lab_Mem_B4BallFeedNGCont, () => Memory.B4BallFeedNGCont.ToString());
            AddB(lab_Mem_B4TipHaveBall, () => Memory.B4TipHaveBall);

            //---- ⑨ 当前取放料的中转盘 ----
            AddN(lab_Mem_CurPutTemplate, () => Memory.CurPutTemplate.ToString());
            AddN(lab_Mem_CurPickTemplate, () => Memory.CurPickTemplate.ToString());

            //---- ⑩ B 侧吸头物料状态（2026-12-11 新增：下标即 BTrayMat -> 0=G3 1=成品(夹爪) 2=底盖）----
            AddB(lab_Mem_BAllTipScanDone, () => Memory.BAllTipScanDone);
            AddN(lab_Mem_BTipStatueArry0, () => TipStatueText(Memory.BTipStatueArry[0]));
            AddN(lab_Mem_BTipStatueArry1, () => TipStatueText(Memory.BTipStatueArry[1]));
            AddN(lab_Mem_BTipStatueArry2, () => TipStatueText(Memory.BTipStatueArry[2]));
            AddN(lab_Mem_g_BTrayPhotoFail0, () => Memory.g_BTrayPhotoFail[0].ToString());
            AddN(lab_Mem_g_BTrayPhotoFail1, () => Memory.g_BTrayPhotoFail[1].ToString());
            AddN(lab_Mem_g_BTrayPhotoFail2, () => Memory.g_BTrayPhotoFail[2].ToString());

            //---- ⑪ NG 盘下料（2026-12-28 新增：Logic_NGTrayFeedMainStep / NGTrayPutSubStep 判据用的 3 个标志，旧页漏掉）----
            AddB(lab_Mem_NGTrayFeedSignal, () => Memory.NGTrayFeedSignal);
            AddB(lab_Mem_NgTrayHaveTray, () => Memory.NgTrayHaveTray);
            AddB(lab_Mem_NgTrayWorkDone, () => Memory.NgTrayWorkDone);

            //---- ⑫ 单料供料 / 测高屏蔽（2026-12-28 新增：A1 单料供料、测高页屏蔽转盘安全联锁用）----
            AddB(lab_Mem_SingleMatFeedDone, () => Memory.SingleMatFeedDone);
            AddN(lab_Mem_SingleMatFeedHoleNum, () => Memory.SingleMatFeedHoleNum.ToString());
            AddN(lab_Mem_CurSingleMatFeedCount, () => Memory.CurSingleMatFeedCount.ToString());
            AddB(lab_Mem_TempMeasureHeigh, () => Memory.TempMeasureHeigh);

            lab_LogicVarTip.Text = "逻辑变量监控：绿 = 有信号(1)　黄 = 无信号(0)　白 = 计数器 / 字符串"
                                 + "　｜　共 " + _memItems.Count + " 项，取自 Memory（Signal_Memory.cs）";
        }

        /// <summary>
        /// 2026-12-11 新增：把吸头物料状态码转成看得懂的字。
        /// 取值见 Signal_Memory.cs 的 TipStaute 枚举：0 初始 / 1 扫码OK / -1 扫码NG / 2 下方拍照OK / -2 下方拍照NG
        /// </summary>
        private static string TipStatueText(int v)
        {
            switch (v)
            {
                case (int)TipStaute.intial: return "0 初始";
                case (int)TipStaute.ScaneOK: return "1 扫码OK";
                case (int)TipStaute.ScaneNG: return "-1 扫码NG";
                case (int)TipStaute.DownPhotoOK: return "2 拍照OK";
                case (int)TipStaute.DownPhotoNG: return "-2 拍照NG";
                default: return v.ToString();
            }
        }

        /// <summary>绑定布尔逻辑量（有信号绿 / 无信号黄）</summary>
        private void AddB(Label lab, Func<bool> get)
        {
            if (lab == null || get == null) return;
            MemItem it = new MemItem();
            it.Lab = lab;
            it.Name = lab.Text;
            it.Bool = get;
            _memItems.Add(it);
        }

        /// <summary>绑定计数器 / 字符串（白底显示值）</summary>
        private void AddN(Label lab, Func<string> get)
        {
            if (lab == null || get == null) return;
            MemItem it = new MemItem();
            it.Lab = lab;
            it.Name = lab.Text;
            it.Text = get;
            _memItems.Add(it);
        }

        /// <summary>刷新逻辑变量监控页</summary>
        private void ShowMemoryItems()
        {
            if (_memItems == null) return;
            if (tabControl_Main.SelectedTab != tabPage_LogicVar) return;   // 没显示就不刷

            for (int i = 0; i < _memItems.Count; i++)
            {
                MemItem it = _memItems[i];
                Label lab = it.Lab;
                if (lab == null) continue;

                string text;
                Color back;
                Color fore;

                if (it.Bool != null)
                {
                    bool on = it.Bool();
                    text = it.Name + "  " + (on ? "1" : "0");
                    back = on ? Color_SignalOn : Color_SignalOff;
                    fore = on ? Color.FromArgb(0, 97, 0) : Color.FromArgb(156, 87, 0);
                }
                else
                {
                    text = it.Name + "  " + (it.Text == null ? "-" : it.Text());
                    back = Color_Counter;
                    fore = Color.Black;
                }

                if (lab.Text != text) lab.Text = text;
                if (lab.BackColor != back) lab.BackColor = back;
                if (lab.ForeColor != fore) lab.ForeColor = fore;
            }
        }

        #endregion

        #region 转盘二维码（tabPage_LogicVar 底部 dgv_TrayQr）

        /// <summary>刷新限速用（表格整片重绘比 Label 贵，200ms 一次足够看清）</summary>
        private readonly Stopwatch _swQr = new Stopwatch();

        /// <summary>
        /// 建表（构造时一次）：只有 2 行 —— A 盘 / B 盘，列 = 穴位 1~8，
        /// 单元格直接显示该穴位当前绑定的二维码（MainProcess.TableA/TableB[i].Code）。
        /// </summary>
        private void BindTrayQr()
        {
            dgv_TrayQr.Rows.Clear();
            dgv_TrayQr.Rows.Add("A", "-", "-", "-", "-", "-", "-", "-", "-");   // 列 0 是盘号，列 1~8 对应穴位 1~8
            dgv_TrayQr.Rows.Add("B", "-", "-", "-", "-", "-", "-", "-", "-");

            panel_LogicVar.Resize += (s, e) => FitTrayQrWidth();   // 窗口变宽时表格跟着拉满
            FitTrayQrWidth();
        }

        /// <summary>只拉宽度，高度固定 120（两行正好），页面再大也不会把表格拉成一片空白</summary>
        private void FitTrayQrWidth()
        {
            int w = panel_LogicVar.ClientSize.Width - grp_TrayQr.Left - 20;
            if (w < 600) w = 600;
            if (grp_TrayQr.Width != w) grp_TrayQr.Width = w;
        }

        /// <summary>
        /// 把 A/B 转盘 8 个穴位绑定的二维码刷到表里。
        /// 只在"逻辑变量监控"页签可见时刷，且限速 200ms。
        /// </summary>
        private void ShowTrayQr()
        {
            if (dgv_TrayQr.Rows.Count < 2) return;
            if (tabControl_Main.SelectedTab != tabPage_LogicVar) return;

            if (_swQr.IsRunning && _swQr.ElapsedMilliseconds < 200) return;
            _swQr.Restart();

            ShowTrayQrRow(dgv_TrayQr.Rows[0], MainProcess.TableA);   // 第 1 行：A1~A8
            ShowTrayQrRow(dgv_TrayQr.Rows[1], MainProcess.TableB);   // 第 2 行：B1~B8
        }

        /// <summary>一行 = 一个转盘：单元格下标就是穴位号，空位显示 "-"（灰底灰字）</summary>
        private void ShowTrayQrRow(DataGridViewRow row, MainProcess.RotaryTable table)
        {
            for (int i = 1; i <= 8; i++)
            {
                string code = table[i].Code;
                bool hasCode = !string.IsNullOrEmpty(code);

                SetCell(row, i,
                        hasCode ? code : "-",
                        hasCode ? Color.White : Color.FromArgb(240, 240, 240),
                        hasCode ? Color.Black : Color.Gray);
            }
        }

        /// <summary>值和颜色都没变就不写，避免表格每 200ms 整片重绘</summary>
        private static void SetCell(DataGridViewRow row, int column, object value, Color back, Color fore)
        {
            DataGridViewCell cell = row.Cells[column];
            if (!Equals(cell.Value, value)) cell.Value = value;
            if (cell.Style.BackColor != back) cell.Style.BackColor = back;
            if (cell.Style.ForeColor != fore) cell.Style.ForeColor = fore;
        }

        #endregion
    }
}
