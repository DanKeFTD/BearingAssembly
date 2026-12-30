# -*- coding: utf-8 -*-
# 2026-12-24：对针页照清洗页改版（第三次/对针版）
#   1) 去掉 NeedleAlignPage 类，逻辑并入 Form_NeedleAlignPara（partial class 本身）
#   2) 一份版面 + 顶部 btnStA3/btnStA6/btnStB6 切工位；不再有 _pageA3/_pageA6/_pageB6、PageOf、事件转发
#   3) 一键对针改线程驱动（ManualAlignWorker + PostUi），timer1 只刷实时状态
import io, os, shutil

base = r"MainCode/03—FormStation/NeedlePara"
pg_path = os.path.join(base, "NeedleAlignPage.cs")
fm_path = os.path.join(base, "Form_NeedleAlignPara.cs")
bak = r".workbuddy/tmp/bak_alignlayout_1224"

shutil.copyfile(pg_path, os.path.join(bak, "NeedleAlignPage_before_merge.cs"))
shutil.copyfile(fm_path, os.path.join(bak, "Form_NeedleAlignPara_before_merge.cs"))

page = io.open(pg_path, encoding="utf-8-sig").read().replace("\r\n", "\n")

def cut(text, start_marker, end_marker, replacement):
    i0 = text.index(start_marker)
    i1 = text.index(end_marker, i0) + len(end_marker)
    return text[:i0] + replacement + text[i1:]

def comment_block(block):
    return "\n".join(("//" + l) if l.strip() else "//" for l in block.split("\n"))

# 取类体
b0 = page.index("        #region ================= 字段 =================")
b1 = page.rindex("        #endregion")
body = page[b0:b1] + "        #endregion\n"

# 1) _root/_suf 字段
body = cut(body,
    "        // 宿主页签与本页控件名后缀（由 Form 传入，三个工位共用这份逻辑）\n",
    "        private readonly string _suf;\n",
    "        //===== 2026-12-24 修改：_root / _suf 已删除（不再反射找控件，本类就是窗体本身，直接用设计器字段）=====\n"
    "        //  【2026-12-24 修改前原文】宿主页签与本页控件名后缀（由 Form 传入，三个工位共用这份逻辑）\n"
    "        //  private readonly Control _root;\n"
    "        //  private readonly string _suf;\n")

# 2) 手动运行状态：加 volatile + 线程字段
old_run = "        private bool _manualRunning = false;\n"
new_run = ("        //===== 2026-12-24 修改：一键对针改线程驱动（照清洗页 ManualCleanWorker / Form_SemiAutomatic：flag + Thread）=====\n"
           "        //  _manualRunning = 线程循环条件（volatile：UI 线程清掉后工作线程能立刻看到）；\n"
           "        //  _manualThread  = 工作线程本体（IsBackground）；线程里只调流程 + PostUi 刷界面，不直接碰控件。\n"
           "        // 旧行：private bool _manualRunning = false;\n"
           "        private volatile bool _manualRunning = false;\n"
           "        private Thread _manualThread = null;\n")
assert body.count(old_run) == 1
body = body.replace(old_run, new_run)

# 3) 定时器字段显式写命名空间（同时 using Threading / Forms，Timer 有歧义 CS0104）
old_timer = "        private Timer timer1 = null;\n"
new_timer = ("        //===== 2026-12-24 修改：同时 using 了 System.Threading 和 System.Windows.Forms，Timer 有歧义（CS0104），写全名 =====\n"
             "        // 旧行：private Timer timer1 = null;\n"
             "        private System.Windows.Forms.Timer timer1 = null;\n")
assert body.count(old_timer) == 1
body = body.replace(old_timer, new_timer)

# 4) 控件字段声明块
body = cut(body,
    "        // ==== 以下控件由 LoadControls() 按“名字+后缀”从页签里取（不在本类创建）====\n",
    "        private System.Windows.Forms.Label lblNote;\n",
    "        //===== 2026-12-24 修改：原 NeedleAlignPage 的控件字段声明已删除 =====\n"
    "        //  现在本类就是窗体本身（partial class Form_NeedleAlignPara 的另一个文件），\n"
    "        //  控件字段全部在 Form_NeedleAlignPara.Designer.cs 里（名字不带后缀），这里直接用。\n"
    "        //  旧声明见 .workbuddy/tmp/bak_alignlayout_1224/NeedleAlignPage_before_merge.cs（83 个控件）。\n")

# 5) 构造函数整块拿下（保留 Bind）
body = cut(body,
    "        /// <summary>\n        /// 运行时用：接管某个页签里已经由窗体设计器摆好的控件，并绑定到指定工位。\n",
    "            Bind(station);\n        }\n\n",
    "        //===== 2026-12-24 修改：原 NeedleAlignPage 构造函数删除 =====\n"
    "        //  原来：构造时 LoadControls() + BuildBaselinePanel() + 建 timer1 + Bind(station)；\n"
    "        //  现在：窗体构造函数 Form_NeedleAlignPara() 里 BuildBaselinePanel() + 建 timer1 + Bind(NeedleAlignStation.A3)，\n"
    "        //  控件直接用设计器字段，不再有 LoadControls()/C<T>()。\n"
    "        //  原文保留在 .workbuddy/tmp/bak_alignlayout_1224/NeedleAlignPage_before_merge.cs\n\n")

# 6) Bind 前后补：切工位先拆旧轴窗；绑完刷状态区
old_b = "            try\n            {\n                _para = NeedlePara.AlignPara(station);\n"
new_b = ("            try\n            {\n"
         "                //===== 2026-12-24 修改：一份版面三个工位复用，切工位前先拆掉上一个工位嵌入的轴操作窗 =====\n"
         "                ReleaseEmbeddedForms();\n\n"
         "                _para = NeedlePara.AlignPara(station);\n")
assert body.count(old_b) == 1
body = body.replace(old_b, new_b)

old_b2 = "                ShowParaToUi();\n\n                if (!timer1.Enabled) timer1.Start();\n"
new_b2 = ("                ShowParaToUi();\n\n"
          "                //===== 2026-12-24 修改：切过来先把“手动一键运动 / 对针结果”区刷成这个工位自己的状态 =====\n"
          "                ResetRunView();\n\n"
          "                if (!timer1.Enabled) timer1.Start();\n")
assert body.count(old_b2) == 1
body = body.replace(old_b2, new_b2)

# 7) LoadControls + C<T>
body = cut(body,
    "        /// <summary>\n        /// 把本页需要的控件从宿主页签里取出来（名字 + 后缀）。\n",
    "            return a.Length > 0 ? a[0] as T : null;\n        }\n\n",
    "        //===== 2026-12-24 修改：LoadControls() 与 C<T>() 已删除 =====\n"
    "        //  原来按“名字 + 后缀”在页签里 Find 控件；现在控件字段是设计器直接生成的，直接用。\n"
    "        //  原文保留在 .workbuddy/tmp/bak_alignlayout_1224/NeedleAlignPage_before_merge.cs\n\n")

# 8) EmbedForm 整段换掉 + 加 ReleaseEmbeddedForms
old_embed_start = "        /// <summary>把轴操作窗嵌进宿主 Panel：先清掉设计器里的占位文字，再按子窗体自身尺寸居中</summary>\n"
old_embed_end = "                Logger.GetInstance().Error(\"针头对针页嵌入轴操作窗口失败\", ex);\n            }\n        }\n"
i0 = body.index(old_embed_start)
i1 = body.index(old_embed_end, i0) + len(old_embed_end)
old_embed = body[i0:i1]
new_embed = (
"        /// <summary>把轴操作窗嵌进宿主 Panel：先清掉设计器里的占位文字，再按子窗体自身尺寸居中</summary>\n"
"        private void EmbedForm(Control host, Form child, Control placeholder)\n"
"        {\n"
"            try\n"
"            {\n"
"                //===== 2026-12-24 修改：切工位会反复调用，占位文字首次已 Dispose，加 IsDisposed 判断 + Parent 用 this =====\n"
"                if (placeholder != null && !placeholder.IsDisposed && host.Controls.Contains(placeholder))\n"
"                {\n"
"                    host.Controls.Remove(placeholder);\n"
"                    placeholder.Dispose();\n"
"                }\n"
"\n"
"                child.TopLevel = false;\n"
"                child.FormBorderStyle = FormBorderStyle.None;\n"
"                child.Parent = this;                 // 旧行：child.Parent = _root;\n"
"                host.Controls.Add(child);\n"
"                child.Location = new Point(\n"
"                    Math.Max(0, (host.Width - child.Width) / 2),\n"
"                    Math.Max(0, (host.Height - child.Height) / 2));\n"
"                child.Show();\n"
"            }\n"
"            catch (Exception ex)\n"
"            {\n"
"                Logger.GetInstance().Error(\"针头对针页嵌入轴操作窗口失败\", ex);\n"
"            }\n"
"        }\n"
"\n"
"        /// <summary>2026-12-24 新增：切工位前拆掉上一个工位嵌入的轴操作窗（不拆的话旧窗口会叠在新窗口上）</summary>\n"
"        private void ReleaseEmbeddedForms()\n"
"        {\n"
"            try\n"
"            {\n"
"                if (_axisForm != null)\n"
"                {\n"
"                    pnlAxis.Controls.Remove(_axisForm);\n"
"                    _axisForm.Dispose();\n"
"                    _axisForm = null;\n"
"                }\n"
"            }\n"
"            catch (Exception ex)\n"
"            {\n"
"                Logger.GetInstance().Error(\"针头对针页拆除旧轴操作窗口失败\", ex);\n"
"            }\n"
"        }\n")
body = body[:i0] + new_embed + body[i1:]

# 9) CheckManualReady：线程还在跑也算忙
old_ck = "            if (_state != null && NeedlePara.AlignBusy(_station))\n            {\n                Form_Main.Instance().ShowMessage(\"对针流程正在执行，请先【中止】再操作！\");\n                return false;\n            }\n"
new_ck = ("            //===== 2026-12-24 修改：线程还在跑（收尾中）也算执行中 =====\n"
          "            if (_state != null && (NeedlePara.AlignBusy(_station) || _manualRunning || (_manualThread != null && _manualThread.IsAlive)))\n"
          "            {\n                Form_Main.Instance().ShowMessage(\"对针流程正在执行，请先【中止】再操作！\");\n                return false;\n            }\n")
assert body.count(old_ck) == 1
body = body.replace(old_ck, new_ck)

# 10) btn_Run_Click 尾部：改起线程
old_run_tail = ("            StartFlow();        // 清本次结果 + 置手动模式 + 步骤变量回 Step0\n"
                "\n"
                "            _manualRunning = true;\n"
                "            _manualStartTime = DateTime.Now;\n"
                "\n"
                "            btnRun.Enabled = false;\n"
                "            btnAbort.Enabled = true;\n"
                "            lblMsg.Text = \"已启动，Z 抬到安全高度…\";\n"
                "            Logger.GetInstance().Info($\"{_para.Name} 手动一键对针启动\");\n"
                "        }\n")
new_run_tail = ("            StartFlow();        // 清本次结果 + 置手动模式 + 步骤变量回 Step0\n"
                "\n"
                "            //===== 2026-12-24 修改：定时器推进 → 起工作线程（照清洗页 ManualCleanWorker / Form_SemiAutomatic：flag + Thread）=====\n"
                "            if (_manualRunning || (_manualThread != null && _manualThread.IsAlive)) return;   // 线程在跑时忽略重复点击\n"
                "\n"
                "            _manualRunning = true;\n"
                "            _manualStartTime = DateTime.Now;\n"
                "\n"
                "            btnRun.Enabled = false;\n"
                "            btnAbort.Enabled = true;\n"
                "            // 起线程前先在 UI 线程刷一次起始状态，线程第一拍之前就能看到\n"
                "            lblStep.Text = AlignStepText(NeedlePara.StepOf(_station));\n"
                "            lblElapsed.Text = \"0.0 s\";\n"
                "            lblResult.Text = \"—\";\n"
                "            lblResult.ForeColor = Color.FromArgb(32, 32, 32);\n"
                "            lblMsg.Text = \"已启动，Z 抬到安全高度…\";\n"
                "\n"
                "            _manualThread = new Thread(ManualAlignWorker);\n"
                "            _manualThread.IsBackground = true;\n"
                "            _manualThread.Priority = ThreadPriority.Normal;\n"
                "            _manualThread.Start();\n"
                "            Logger.GetInstance().Info($\"{_para.Name} 手动一键对针启动（线程）\");\n"
                "        }\n")
assert body.count(old_run_tail) == 1
body = body.replace(old_run_tail, new_run_tail)

# 11) btn_Reset_Click 判定 + 复位状态也看线程
old_rst = ("            if (NeedlePara.AlignBusy(_station))\n"
           "            {\n"
           "                Form_Main.Instance().ShowMessage(\"流程还在运行中，请先【中止】收尾，再复位状态！\");\n"
           "                return;\n"
           "            }\n")
new_rst = ("            //===== 2026-12-24 修改：线程还在跑也算“运行中”（原来只看步骤变量）=====\n"
           "            if (NeedlePara.AlignBusy(_station) || _manualRunning || (_manualThread != null && _manualThread.IsAlive))\n"
           "            {\n"
           "                Form_Main.Instance().ShowMessage(\"流程还在运行中，请先【中止】收尾，再复位状态！\");\n"
           "                return;\n"
           "            }\n")
assert body.count(old_rst) == 1
body = body.replace(old_rst, new_rst)

# 12) 在“一键对针”region 末尾（#endregion 之前）加 CanSwitchStation
old_end_region = ("            lblStep.Text = \"空闲\";\n"
                  "            lblMsg.Text = \"状态已复位\";\n"
                  "        }\n"
                  "\n"
                  "        #endregion\n"
                  "\n"
                  "        #region ================= 流程启动 / 推进 / 复位")
new_end_region = ("            lblStep.Text = \"空闲\";\n"
                  "            lblMsg.Text = \"状态已复位\";\n"
                  "        }\n"
                  "\n"
                  "        /// <summary>\n"
                  "        /// 2026-12-24 新增：顶部切换工位前的拦截（由 SwitchStation 调用）。\n"
                  "        /// 本工位对针流程在跑时不让切：否则 _state / 嵌入的轴窗会指向错工位。\n"
                  "        /// </summary>\n"
                  "        public bool CanSwitchStation()\n"
                  "        {\n"
                  "            if (NeedlePara.AlignBusy(_station))\n"
                  "            {\n"
                  "                Form_Main.Instance().ShowMessage(\"对针流程正在执行，请先【中止】或等它结束，再切换工位！\");\n"
                  "                return false;\n"
                  "            }\n"
                  "            if (_manualRunning || (_manualThread != null && _manualThread.IsAlive))\n"
                  "            {\n"
                  "                Form_Main.Instance().ShowMessage(\"对针流程正在执行，请等它结束再切换工位！\");\n"
                  "                return false;\n"
                  "            }\n"
                  "            return true;\n"
                  "        }\n"
                  "\n"
                  "        #endregion\n"
                  "\n"
                  "        #region ================= 流程启动 / 推进 / 复位")
assert body.count(old_end_region) == 1
body = body.replace(old_end_region, new_end_region)

# 13) 定时器 region：timer1_Tick / TickManualFlow / RefreshStatus
old_tick = ("        private void timer1_Tick(object sender, EventArgs e)\n"
            "        {\n"
            "            try\n"
            "            {\n"
            "                TickManualFlow();\n"
            "                RefreshStatus();\n"
            "            }\n")
new_tick = ("        private void timer1_Tick(object sender, EventArgs e)\n"
            "        {\n"
            "            try\n"
            "            {\n"
            "                //===== 2026-12-24 修改：流程改由 ManualAlignWorker 线程推进，这里只刷实时状态（轴/光纤/结果/基准）=====\n"
            "                // TickManualFlow();\n"
            "                RefreshStatus();\n"
            "            }\n")
assert body.count(old_tick) == 1
body = body.replace(old_tick, new_tick)

# TickManualFlow 整段注释保留
i0 = body.index("        private void TickManualFlow()\n")
i1 = body.index("        private void RefreshStatus()\n")
tick_old = body[i0:i1].rstrip("\n")
body = body[:i0] + (
    "        //===== 2026-12-24 修改：定时器推进流程改线程驱动，TickManualFlow 停用（原文整段注释保留）=====\n"
    "        //  拆分去向：步骤推进 → ManualAlignWorker（手动一键对针工作线程）；\n"
    "        //            结束后的按钮/结果/消息 → ShowAlignFinished（UI 线程，PostUi 调用）。\n"
    + comment_block(tick_old) + "\n\n") + body[i1:]

# RefreshStatus: lblStep/lblElapsed 注释掉
old_stat = ("            // 步骤号来自 g_AutoXxNeedleAlignStep（-1 = 空闲），与自动流程看的是同一个变量\n"
            "            NeedleAlignStep step = NeedlePara.StepOf(_station);\n"
            "            lblStep.Text = step == NeedleAlignStep.StepWait ? \"空闲\" : $\"{(int)step}  {step}\";\n"
            "            lblElapsed.Text = _manualRunning\n"
            "                ? (DateTime.Now - _manualStartTime).TotalSeconds.ToString(\"0.0\") + \" s\"\n"
            "                : \"0.0 s\";\n")
new_stat = ("            //===== 2026-12-24 修改：当前步骤 / 耗时改由 ManualAlignWorker 线程里 PostUi 刷，这里不再刷 =====\n"
            "            // 旧代码（原文保留）：\n"
            "            // 步骤号来自 g_AutoXxNeedleAlignStep（-1 = 空闲），与自动流程看的是同一个变量\n"
            "            // NeedleAlignStep step = NeedlePara.StepOf(_station);\n"
            "            // lblStep.Text = step == NeedleAlignStep.StepWait ? \"空闲\" : $\"{(int)step}  {step}\";\n"
            "            // lblElapsed.Text = _manualRunning\n"
            "            //     ? (DateTime.Now - _manualStartTime).TotalSeconds.ToString(\"0.0\") + \" s\"\n"
            "            //     : \"0.0 s\";\n")
assert body.count(old_stat) == 1
body = body.replace(old_stat, new_stat)

# 14) 在定时器 region 之前插入线程/UI 刷新区
marker = "        #region ================= 定时器 ================="
thread_region = '''        #region ================= 手动一键对针线程 + 刷界面（2026-12-24 新增，照清洗页） =================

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

'''
assert body.count(marker) == 1
body = body.replace(marker, thread_region + marker)

# 15) _root → this；顺手修掉 this == null 的写法
body = body.replace("_root", "this")
body = body.replace("            if (this == null || grpBase != null) return;\n", "            if (grpBase != null) return;\n")

# 16) 头部（字段/构造/切工位/UseLevelSetForm）
header = '''using MotionCardDll.YK;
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
                NeedlePara.EnsureLoaded();          // 工艺参数 → NeedlePara.ini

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

        //===== 2026-12-24 修改：去掉事件转发区（旧版 8 个 btn_XXX_Click 只是按 sender 反查页签再转发给 _page）=====
        //  旧版原文保留在下面注释里：
        // /// <summary>由事件源反查它属于哪个工位的页</summary>
        // private NeedleAlignPage PageOf(object sender)
        // {
        //     Control c = sender as Control;
        //     while (c != null && !(c is TabPage)) { c = c.Parent; }
        //     if (c == tabPage_AlignA6) return _pageA6;
        //     if (c == tabPage_AlignB6) return _pageB6;
        //     if (c == tabPage_AlignA3) return _pageA3;
        //     return null;
        // }
        // private void btn_Move_Click(object sender, EventArgs e) { NeedleAlignPage p = PageOf(sender); if (p != null) p.btn_Move_Click(sender, e); }
        // （btn_Take / btn_Save / btn_Reload / btn_Refresh / btn_Run / btn_Abort / btn_Reset 同样只是转发）
        //  现在设计器直接绑到下面各 region 里同名的 public void btn_XXX_Click（逻辑本体），不再转发。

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

'''

tail = '''
        //===== 2026-12-24 修改：原来 ShowParaToUI 只是转发给三个 _page，现在逻辑本体重名方法（ShowParaToUi）已在本类里 =====
        // public void ShowParaToUI()
        // {
        //     if (_pageA3 != null) _pageA3.ShowParaToUi();
        //     if (_pageA6 != null) _pageA6.ShowParaToUi();
        //     if (_pageB6 != null) _pageB6.ShowParaToUi();
        // }
    }
}
'''

out = header + body + tail
out = out.replace("\r\n", "\n")

io.open(fm_path, "w", encoding="utf-8-sig", newline="").write(out.replace("\n", "\r\n"))
os.remove(pg_path)

# csproj 去掉 NeedleAlignPage.cs 编译项（注释保留）
csproj = r"MainCode/BearingAssembyMachine.csproj"
raw = open(csproj, "rb").read()
enc = "utf-8-sig" if raw[:3] == b"\xef\xbb\xbf" else "utf-8"
s = raw.decode(enc)
old = '    <Compile Include="03—FormStation\\NeedlePara\\NeedleAlignPage.cs" />'
assert old in s
s = s.replace(old, '    <!-- 2026-12-24 修改：NeedleAlignPage 类已并入 Form_NeedleAlignPara.cs，不再单独编译：' + old.strip() + ' -->')
io.open(csproj, "w", encoding=enc, newline="\r\n" if b"\r\n" in raw else "\n").write(s)

# 顺带更新 NeedleAlign_Test.cs 里指向 NeedleAlignPage 的注释
test_cs = r"MainCode/08—MainLogicMotion/AutoRunProcess/RotateStationAutoProcess/NeedleAlign/NeedleAlign_Test.cs"
tb = open(test_cs, "rb").read()
tenc = "utf-8-sig" if tb[:3] == b"\xef\xbb\xbf" else "utf-8"
ts = tb.decode(tenc)
if "NeedleAlignPage.StartFlow" in ts:
    ts = ts.replace("（见 NeedleAlignPage.StartFlow / TickFlow）", "（见 Form_NeedleAlignPara.StartFlow / ManualAlignWorker）  // 2026-12-24 修改：NeedleAlignPage 已并入 Form_NeedleAlignPara")
    io.open(test_cs, "w", encoding=tenc, newline="\r\n" if b"\r\n" in tb else "\n").write(ts)

print("merged, lines:", out.count("\n"))
