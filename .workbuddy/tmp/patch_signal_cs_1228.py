# -*- coding: utf-8 -*-
"""
2026-12-28 修改 Form_Auto_Signal.cs：
  1) 头部说明 / BindMemoryItems 注释跟着新页面改（旧说明原文保留在注释里）
  2) ShowAllSteps：① 加 SetMachineFlags；分组注释重新编号；注释掉重复的 B4 回零赋值；末尾补 ⑭ NG盘 / ⑮ 对针 / ⑯ 清洗
  3) SetStep：补 异常结束(红) 的枚举名 StepSingleDone / StepChekNGStep
  4) 新增 SetMachineFlags / SetAlignStep / SetCleanStep 三个刷新方法
  5) 逻辑变量监控 BindMemoryItems：补 ⑪ NG 盘 3 项 + ⑫ 单料/测高 4 项（共 88 项）
只替换一次，重复运行不会重复插入（断言保护）。
"""
import io, sys

P = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1228\MainCode\01—FormAutoRun\Form_Auto_Signal.cs"
s = io.open(P, encoding="utf-8-sig", newline="").read().replace("\r\n", "\n")

def rep(old, new, cnt=1):
    global s
    n = s.count(old)
    if n != cnt:
        print("!! anchor count=%d (expect %d):\n%s" % (n, cnt, old[:200]))
        sys.exit(1)
    s = s.replace(old, new, cnt)

# ------------------------------------------------------------------ 1) 头部说明
rep("""    /// <summary>
    /// 运行监控页，分两个页签（tabControl_Main）：
    ///   【步骤监控】tabPage_StepMonitor —— 按 MainProcess.AutoRunFunction() 的调用顺序排布：
    ///       ① 整机总流程（节拍 / 回零 / A→B 交接 / 整机状态）
    ///       ② 料仓 1~4 供料主流程 + 检层      ③ 料仓 1~4 托盘上料 / 下料
    ///       ④ 料仓 1~4 上下料板并行流程（Logic_SiloWork）
    ///       ⑤⑥ A / B 转盘 各工位回零
    ///       ⑦ A 转盘自动步骤（A1/A3/A4/A4供珠/A5/A6）
    ///       ⑧ A 侧上料主流程 + 子流程（Logic_TrayPickMain）
    ///       ⑨ A 侧吸头扫码主 / 子 / 抛料（Logic_ATipScanMain）
    ///       ⑩ B 侧吸头扫码主 / 子（Logic_BTipScanMain）
    ///       ⑪ B 转盘自动步骤（B1/B2/B4/B4供珠/B5/B6/B7/B8）
    ///       ⑫ B 侧料盘主流程 + 子流程（Logic_BTrayMainWork）
    ///       ⑬⑭ A、B 转盘 8 个穴位的产品状态（0=空位，1~8=已完成的最大工位号，NG 显示 红色+!）
    ///       ⑮ 扫描周期   ⑯ 步骤值说明   ⑰ 工位耗时（秒，每完成一拍刷新一次，数据来自 StationCost）
    ///   【逻辑变量监控】tabPage_LogicVar —— 承载 panel_LogicVar，逐项对照 Signal_Memory.cs 的 Memory 字段：
    ///       ①~⑩ 布尔逻辑量 / 计数器 / 码号 / 吸头物料状态（A、B 两侧都覆盖）
    ///       ⑪ 转盘二维码表（dgv_TrayQr）：2 行（A 盘 / B 盘）× 8 列（穴位 1~8）
    /// 页面只读，由 Form_Main.UpdateMachineStatusDisplays() 周期调用 ShowStatus() 刷新。
    /// </summary>""",
"""    /// <summary>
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
    //页面只读，由 Form_Main.UpdateMachineStatusDisplays() 周期调用 ShowStatus() 刷新。""")

# ------------------------------------------------------------------ 2) 逻辑变量区注释
rep("""        //------------------------- 逻辑变量监控页（tabPage_LogicVar）-------------------------
        // 控件（11 个 GroupBox + 82 个 Label）在 Form_Auto_Signal.Designer.cs 里，
        // 这里只做"label → Memory 变量"的绑定和刷新。""",
"""        //------------------------- 逻辑变量监控页（tabPage_LogicVar）-------------------------
        //===== 2026-12-28 修改：新增 ⑪ NG 盘下料（3 项）、⑫ 单料供料/测高屏蔽（4 项）两组，控件 11→13 个 GroupBox、81→88 个 Label
        //      （旧行写的 82 是更早留下的旧数，运行期以 _memItems.Count 为准；旧行原文保留在下面注释里）=====
        //【修改前原文】// 控件（11 个 GroupBox + 82 个 Label）在 Form_Auto_Signal.Designer.cs 里，
        // 控件（13 个 GroupBox + 88 个 Label）在 Form_Auto_Signal.Designer.cs 里，
        // 这里只做"label → Memory 变量"的绑定和刷新。""")

# ------------------------------------------------------------------ 3) grp_Cost 标题编号
rep("""                //===== 2026-12-11 修改：分组编号 ⑫ → ⑰（步骤监控页重新编号）=====
                //grp_Cost.Text = "⑫ 工位耗时（秒）· 已完成 " + StationCost.CycleVersion + " 拍";
                grp_Cost.Text = "⑰ 工位耗时（秒）· 已完成 " + StationCost.CycleVersion + " 拍";""",
"""                //===== 2026-12-11 修改：分组编号 ⑫ → ⑰（步骤监控页重新编号）=====
                //grp_Cost.Text = "⑫ 工位耗时（秒）· 已完成 " + StationCost.CycleVersion + " 拍";
                //===== 2026-12-28 修改：分组编号 ⑰ → ⑲（按 4 列重排后重新编号，旧行保留在下面注释里）=====
                //grp_Cost.Text = "⑰ 工位耗时（秒）· 已完成 " + StationCost.CycleVersion + " 拍";
                grp_Cost.Text = "⑲ 工位耗时（秒）· 已完成 " + StationCost.CycleVersion + " 拍";""")

# ------------------------------------------------------------------ 4) ShowAllSteps 说明
rep("""        /// 原 ShowAllSteps 的每一条赋值都还在，只是换了分组和行序（旧文件备份在 Temp\\signal_bak）。
        /// </summary>""",
"""        /// 原 ShowAllSteps 的每一条赋值都还在，只是换了分组和行序（旧文件备份在 Temp\\signal_bak）。
        /// 2026-12-28：分组按 4 列重排重新编号（⑤⑥→⑥⑦、⑦→⑧、⑧→⑨、⑨→⑩、⑩→⑪、⑪→⑫、⑫→⑬），
        ///   并补 ① 整机标志（SetMachineFlags）、⑭ NG 盘下料（g_AutoNgPlateFeedStep / g_AutoNgPlatePutStep）、
        ///   ⑮ 对针步骤、⑯ 清洗步骤；另外注释掉一行重复的 B4 回零赋值（12-11 补控件时粘重了）。
        /// </summary>""")

# ------------------------------------------------------------------ 5) ShowAllSteps 开头
rep("""        private void ShowAllSteps()
        {
            //-------------- ① 整机总流程 --------------
            SetStep(tbx_TaktStep, MainProcess.g_AutoTaktStep);           // 节拍任务分配
            SetStep(tbx_HomeMainStep, MainProcess.g_HomeAttachStep);     // 回零总流程
            SetStep(tbxAtoBFeedStep, MainProcess.g_AutoAtoBFeedStep);    // A→B 交接
            SetMachineStep(tbx_MachineRunStep);                          // 整机运行状态（2026-12-11 新增）""",
"""        private void ShowAllSteps()
        {
            //===== 2026-12-28 修改：本方法各段注释里的分组编号跟着新排布改了（原 ⑤⑥⑦⑧⑨⑩⑪⑫ → 新 ⑥⑦⑧⑨⑩⑪⑫⑬），
            //      赋值逻辑一行未动；只在 ① 补「整机标志」、末尾补 ⑭⑮⑯ 三组 =====
            //-------------- ① 整机总流程 --------------
            SetStep(tbx_TaktStep, MainProcess.g_AutoTaktStep);           // 节拍任务分配
            SetStep(tbx_HomeMainStep, MainProcess.g_HomeAttachStep);     // 回零总流程
            SetStep(tbxAtoBFeedStep, MainProcess.g_AutoAtoBFeedStep);    // A→B 交接
            SetMachineStep(tbx_MachineRunStep);                          // 整机运行状态（2026-12-11 新增）
            SetMachineFlags(tbx_MachineFlags);                           // 整机标志（2026-12-28 新增：模式 / 复位 / 暂停 / 清料）""")

# ------------------------------------------------------------------ 6) 各段标题重新编号
for a, b in [
    ("//-------------- ⑤ A 转盘 · 工位回零 --------------", "//-------------- ⑥ A 转盘 · 工位回零 --------------"),
    ("//-------------- ⑥ B 转盘 · 工位回零 --------------", "//-------------- ⑦ B 转盘 · 工位回零 --------------"),
    ("//-------------- ⑦ A 转盘 · 自动步骤 --------------", "//-------------- ⑧ A 转盘 · 自动步骤 --------------"),
    ("//-------------- ⑧ A 侧上料 · 主流程 / 子流程（2026-12-11 新增）--------------", "//-------------- ⑨ A 侧上料 · 主流程 / 子流程（2026-12-11 新增）--------------"),
    ("//-------------- ⑨ A 侧吸头扫码 · 主 / 子 / 抛料（2026-12-11 新增）--------------", "//-------------- ⑩ A 侧吸头扫码 · 主 / 子 / 抛料（2026-12-11 新增）--------------"),
    ("//-------------- ⑩ B 侧吸头扫码 · 主 / 子（2026-12-11 新增）--------------", "//-------------- ⑪ B 侧吸头扫码 · 主 / 子（2026-12-11 新增）--------------"),
    ("//-------------- ⑪ B 转盘 · 自动步骤 --------------", "//-------------- ⑫ B 转盘 · 自动步骤 --------------"),
    ("//-------------- ⑫ B 侧料盘 · 主流程 / 子流程（2026-12-11 新增）--------------", "//-------------- ⑬ B 侧料盘 · 主流程 / 子流程（2026-12-11 新增）--------------"),
]:
    rep(a, b)

# ------------------------------------------------------------------ 7) 重复的 B4 回零赋值
rep("""            //===== 2026-12-11 修改：页面上补回 B4 回零控件（⑥ B 转盘 · 工位回零），恢复显示（旧行保留在上面注释里）=====
            SetStep(tbx_B4Home, MainProcess.g_B4Home);
            SetStep(tbx_B5Home, MainProcess.g_B5Home);""",
"""            //===== 2026-12-11 修改：页面上补回 B4 回零控件（⑥ B 转盘 · 工位回零），恢复显示（旧行保留在上面注释里）=====
            SetStep(tbx_B4Home, MainProcess.g_B4Home);
            //===== 2026-12-28 修改：上一行已经赋过 tbx_B4Home，这一行是 12-11 补控件时重复粘的（两行赋值完全相同），注释停用（原文保留在下面）=====
            //SetStep(tbx_B4Home, MainProcess.g_B4Home);
            SetStep(tbx_B5Home, MainProcess.g_B5Home);""")

# ------------------------------------------------------------------ 8) ShowAllSteps 末尾追加 ⑭⑮⑯
rep("""            SetStep(tbx_AutoGetTempPlate, MainProcess.g_AutoGetTempPlate);       // B1 中转盘取料
        }""",
"""            SetStep(tbx_AutoGetTempPlate, MainProcess.g_AutoGetTempPlate);       // B1 中转盘取料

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
        }""")

# ------------------------------------------------------------------ 9) SetStep 异常枚举补全
rep("""            //===== 2026-12-11 修改：新增的 A/B 侧子流程用的完成值是 StepDone / StepAllFull，异常结束是 StepAllNgDone / StepPhotoNg，一并认颜色（旧判断只认 Done / HomeDone）=====
            //else if (text == "Done" || text == "HomeDone") back = Color_Finish;
            else if (text == "Done" || text == "HomeDone" || text == "StepDone" || text == "StepAllFull") back = Color_Finish;
            else if (text == "StepAllNgDone" || text == "StepPhotoNg") back = Color_PocketNG;""",
"""            //===== 2026-12-11 修改：新增的 A/B 侧子流程用的完成值是 StepDone / StepAllFull，异常结束是 StepAllNgDone / StepPhotoNg，一并认颜色（旧判断只认 Done / HomeDone）=====
            //else if (text == "Done" || text == "HomeDone") back = Color_Finish;
            else if (text == "Done" || text == "HomeDone" || text == "StepDone" || text == "StepAllFull") back = Color_Finish;
            //===== 2026-12-28 修改：补 2 个漏掉的"异常结束"枚举名（也是报警+暂停的终止态，原来落到黄色运行中）：
            //      StepSingleDone = 取料/拍照 NG 或穴位不许放料；StepChekNGStep = 检层无可用料盘（旧行保留在下面注释里）=====
            //else if (text == "StepAllNgDone" || text == "StepPhotoNg") back = Color_PocketNG;
            else if (text == "StepAllNgDone" || text == "StepPhotoNg" || text == "StepSingleDone" || text == "StepChekNGStep") back = Color_PocketNG;""")

# ------------------------------------------------------------------ 10) 新增三个刷新方法（插在 SetMachineStep 之后、#endregion 之前）
rep("""            if (box.Text != text) box.Text = text;
            if (box.BackColor != back) box.BackColor = back;
        }

        #endregion

        #region 逻辑变量监控页（tabPage_LogicVar）""",
"""            if (box.Text != text) box.Text = text;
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

        #region 逻辑变量监控页（tabPage_LogicVar）""")

# ------------------------------------------------------------------ 11) BindMemoryItems 注释 + 新增 7 项
rep("""        /// <summary>
        /// 把设计器里的 82 个 label 和 Memory 的字段绑起来（构造时调用一次）。
        /// 以后加监控项：在设计器里复制一个 label 改个名，然后在这里补一行 AddB / AddN。
        /// 2026-12-11 按 Signal_Memory.cs 现有字段重排：删掉 2 个已被注释掉的旧字段，
        /// 补上 A/B 两侧吸头物料状态 20 项（AAllTipScanDone / ATipStatueArry / 扫码重试 / 拍照NG / 码号 / B 侧同组）。
        /// </summary>""",
"""        /// <summary>
        /// 把设计器里的 label 和 Memory 的字段绑起来（构造时调用一次）。
        /// 以后加监控项：在设计器里复制一个 label 改个名，然后在这里补一行 AddB / AddN。
        /// 2026-12-11 按 Signal_Memory.cs 现有字段重排：删掉 2 个已被注释掉的旧字段，
        /// 补上 A/B 两侧吸头物料状态 20 项（AAllTipScanDone / ATipStatueArry / 扫码重试 / 拍照NG / 码号 / B 侧同组）。
        /// 2026-12-28：旧注释写的 82 个 label 实际是 81 项；本次对 Signal_Memory.cs 逐字段核了一遍，
        ///   补上漏掉的 7 项（⑪ NG 盘下料 3 项 + ⑫ 单料供料/测高屏蔽 4 项）→ 共 88 项，Memory 字段除调试开关 Test 外已全部上页面。
        /// </summary>""")

rep("""            AddN(lab_Mem_g_BTrayPhotoFail0, () => Memory.g_BTrayPhotoFail[0].ToString());
            AddN(lab_Mem_g_BTrayPhotoFail1, () => Memory.g_BTrayPhotoFail[1].ToString());
            AddN(lab_Mem_g_BTrayPhotoFail2, () => Memory.g_BTrayPhotoFail[2].ToString());

            lab_LogicVarTip.Text""",
"""            AddN(lab_Mem_g_BTrayPhotoFail0, () => Memory.g_BTrayPhotoFail[0].ToString());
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

            lab_LogicVarTip.Text""")

out = s.replace("\n", "\r\n")
io.open(P, "w", encoding="utf-8-sig", newline="").write(out)
print("patched:", P, "lines:", out.count("\r\n"))
