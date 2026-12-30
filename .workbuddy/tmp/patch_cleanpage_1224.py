# -*- coding: utf-8 -*-
"""2026-12-24 二次修改 NeedleCleanPage.cs：
  1) 步骤条 7 格 → 19 格（Step0~15 + 20 + 50 + 51），格名用枚举原话，配色同自动流程信号页；
  2) 一键清洗改线程驱动（ManualCleanWorker），流程显示由线程回调推进，不在 timer1 里刷新流程。
旧代码一律注释保留并标日期。
"""
import io

P = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1224\MainCode\03—FormStation\NeedlePara\NeedleCleanPage.cs"
raw = io.open(P, encoding="utf-8-sig").read()
s = raw.replace("\r\n", "\n")


def rep(a, b):
    global s
    assert s.count(a) == 1, (s.count(a), a[:120])
    s = s.replace(a, b)


# ------------------------------------------------------------------ 1. using
rep(
    "using System;\nusing System.Drawing;\nusing System.Windows.Forms;",
    "using System;\nusing System.Drawing;\nusing System.Threading;              //===== 2026-12-24 二次修改：一键清洗改线程驱动（Thread）=====\nusing System.Windows.Forms;",
)

# ------------------------------------------------------------------ 2. 类注释
rep(
    "    ///       同时新增 7 格流程步骤条（lblFlow1..7），跟着 Logic_NeedleClean 的步骤跳转高亮；\n"
    "    ///       切工位时先 ReleaseEmbeddedForms() 拆掉旧工位的轴窗/气缸窗，再 ResetRunView() 刷状态区。",
    "    ///       切工位时先 ReleaseEmbeddedForms() 拆掉旧工位的轴窗/气缸窗，再 ResetRunView() 刷状态区。\n"
    "    ///\n"
    "    /// 【2026-12-24 二次修改】\n"
    "    ///   1) 步骤条严格按 MainProcess.Logic_NeedleClean 的步骤号一格一步（19 格：lblFlow0..lblFlow15、\n"
    "    ///      lblFlow20、lblFlow50、lblFlow51），格名取 NeedleClean_Define.cs 枚举原话，配色照自动流程信号页；\n"
    "    ///      （旧原文：同时新增 7 格流程步骤条（lblFlow1..7），跟着 Logic_NeedleClean 的步骤跳转高亮；）\n"
    "    ///   2) 【一键清洗】改起一条工作线程（ManualCleanWorker）循环调 Logic_NeedleClean（照 Form_SemiAutomatic\n"
    "    ///      一键流程 flag + Thread 的写法）；当前步骤/信号/耗时/步骤格由线程在步骤或计数变化时 BeginInvoke\n"
    "    ///      回 UI 刷，不再在 timer1 里推进或刷新流程（timer1 只刷轴坐标、灯、气缸窗）。",
)

# ------------------------------------------------------------------ 3. 运行状态字段
rep(
    "        // 手动运行状态\n"
    "        private bool _manualRunning = false;\n"
    "        private DateTime _manualStartTime = DateTime.MinValue;",
    "        // 手动运行状态\n"
    "        //===== 2026-12-24 二次修改：一键清洗改线程驱动（照 Form_SemiAutomatic 一键流程：flag + Thread）=====\n"
    "        //  _manualRunning = 线程循环条件（volatile：UI 线程清掉后工作线程能立刻看到）；\n"
    "        //  _manualThread  = 工作线程本体（IsBackground）；线程里只调流程 + PostUi 刷界面，不直接碰控件。\n"
    "        // 旧行：private bool _manualRunning = false;\n"
    "        private volatile bool _manualRunning = false;\n"
    "        private Thread _manualThread = null;\n"
    "        private DateTime _manualStartTime = DateTime.MinValue;",
)

# ------------------------------------------------------------------ 4. 步骤格字段 + 配色
rep(
    "        //===== 2026-12-24 新增：流程步骤条（7 格，跟 MainProcess.Logic_NeedleClean 的步骤跳转一一对应）=====\n"
    "        //  ①开缸(Step1~2) ②XY(Step3~4) ③降Z(Step5~6) ④夹针(Step7~9)\n"
    "        //  ⑤拔针(Step10~11) ⑥启动(Step12~13) ⑦卷布(Step14~15)\n"
    "        private System.Windows.Forms.Label lblFlow1;\n"
    "        private System.Windows.Forms.Label lblFlow2;\n"
    "        private System.Windows.Forms.Label lblFlow3;\n"
    "        private System.Windows.Forms.Label lblFlow4;\n"
    "        private System.Windows.Forms.Label lblFlow5;\n"
    "        private System.Windows.Forms.Label lblFlow6;\n"
    "        private System.Windows.Forms.Label lblFlow7;\n"
    "\n"
    "        // 步骤条配色：已做=淡绿，当前=深蓝，未到=浅灰，异常收尾=红（深蓝与顶部工位选中按钮同色）\n"
    "        private static readonly Color FlowDoneBack = Color.FromArgb(198, 230, 198);\n"
    "        private static readonly Color FlowDoneFore = Color.FromArgb(28, 92, 28);\n"
    "        private static readonly Color FlowCurBack = Color.FromArgb(46, 98, 158);\n"
    "        private static readonly Color FlowCurFore = Color.White;\n"
    "        private static readonly Color FlowWaitBack = Color.FromArgb(232, 234, 238);\n"
    "        private static readonly Color FlowWaitFore = Color.Gray;\n"
    "        private static readonly Color FlowNgBack = Color.FromArgb(214, 86, 86);\n"
    "        private static readonly Color FlowNgFore = Color.White;\n",
    "        //===== 2026-12-24 二次修改：步骤条严格按 Logic_NeedleClean 的步骤号一格一步（19 格）=====\n"
    "        //  Step0~Step15（正常流程）+ Step20（正常结束）+ Step50/Step51（异常收尾），\n"
    "        //  顺序与 Logic_NeedleClean 的 switch 一致；格名（设计器里的 Text）取 NeedleClean_Define.cs 枚举原话。\n"
    "        // 旧版（7 格自造阶段）字段保留在下面注释里：\n"
    "        // private System.Windows.Forms.Label lblFlow1;\n"
    "        // private System.Windows.Forms.Label lblFlow2;\n"
    "        // private System.Windows.Forms.Label lblFlow3;\n"
    "        // private System.Windows.Forms.Label lblFlow4;\n"
    "        // private System.Windows.Forms.Label lblFlow5;\n"
    "        // private System.Windows.Forms.Label lblFlow6;\n"
    "        // private System.Windows.Forms.Label lblFlow7;\n"
    "        private System.Windows.Forms.Label lblFlow0;\n"
    "        private System.Windows.Forms.Label lblFlow1;\n"
    "        private System.Windows.Forms.Label lblFlow2;\n"
    "        private System.Windows.Forms.Label lblFlow3;\n"
    "        private System.Windows.Forms.Label lblFlow4;\n"
    "        private System.Windows.Forms.Label lblFlow5;\n"
    "        private System.Windows.Forms.Label lblFlow6;\n"
    "        private System.Windows.Forms.Label lblFlow7;\n"
    "        private System.Windows.Forms.Label lblFlow8;\n"
    "        private System.Windows.Forms.Label lblFlow9;\n"
    "        private System.Windows.Forms.Label lblFlow10;\n"
    "        private System.Windows.Forms.Label lblFlow11;\n"
    "        private System.Windows.Forms.Label lblFlow12;\n"
    "        private System.Windows.Forms.Label lblFlow13;\n"
    "        private System.Windows.Forms.Label lblFlow14;\n"
    "        private System.Windows.Forms.Label lblFlow15;\n"
    "        private System.Windows.Forms.Label lblFlow20;\n"
    "        private System.Windows.Forms.Label lblFlow50;\n"
    "        private System.Windows.Forms.Label lblFlow51;\n"
    "\n"
    "        //===== 2026-12-24 二次修改：步骤格配色照自动流程信号页 Form_Auto_Signal.SetStep =====\n"
    "        //  空闲=白、走过的步=绿、当前步=黄、NG（异常收尾/上次 NG）=红\n"
    "        // 旧配色（7 格版：已做淡绿 / 当前深蓝 / 未到浅灰 / 异常收尾红）保留在下面注释里：\n"
    "        // private static readonly Color FlowDoneBack = Color.FromArgb(198, 230, 198);\n"
    "        // private static readonly Color FlowDoneFore = Color.FromArgb(28, 92, 28);\n"
    "        // private static readonly Color FlowCurBack = Color.FromArgb(46, 98, 158);\n"
    "        // private static readonly Color FlowCurFore = Color.White;\n"
    "        // private static readonly Color FlowWaitBack = Color.FromArgb(232, 234, 238);\n"
    "        // private static readonly Color FlowWaitFore = Color.Gray;\n"
    "        // private static readonly Color FlowNgBack = Color.FromArgb(214, 86, 86);\n"
    "        // private static readonly Color FlowNgFore = Color.White;\n"
    "        private static readonly Color FlowIdleBack = Color.FromArgb(255, 255, 255);     // 空闲（同 Form_Auto_Signal.Color_Idle）\n"
    "        private static readonly Color FlowRunBack = Color.FromArgb(255, 235, 156);      // 运行中（同 Color_Running）\n"
    "        private static readonly Color FlowFinishBack = Color.FromArgb(198, 239, 206);   // 已完成（同 Color_Finish）\n"
    "        private static readonly Color FlowNgBack = Color.FromArgb(255, 199, 206);       // NG（同 Color_PocketNG）\n"
    "        private static readonly Color FlowFore = Color.FromArgb(32, 32, 32);\n"
    "\n"
    "        // 步骤格顺序（RefreshFlowBar 里的 cells 数组按这个下标一一对应）\n"
    "        private static readonly NeedleCleanStep[] FlowSteps =\n"
    "        {\n"
    "            NeedleCleanStep.Step0, NeedleCleanStep.Step1, NeedleCleanStep.Step2, NeedleCleanStep.Step3,\n"
    "            NeedleCleanStep.Step4, NeedleCleanStep.Step5, NeedleCleanStep.Step6, NeedleCleanStep.Step7,\n"
    "            NeedleCleanStep.Step8, NeedleCleanStep.Step9, NeedleCleanStep.Step10, NeedleCleanStep.Step11,\n"
    "            NeedleCleanStep.Step12, NeedleCleanStep.Step13, NeedleCleanStep.Step14, NeedleCleanStep.Step15,\n"
    "            NeedleCleanStep.Step20, NeedleCleanStep.Step50, NeedleCleanStep.Step51,\n"
    "        };\n",
)

# ------------------------------------------------------------------ 5. LoadControls
rep(
    "            //===== 2026-12-24 新增：流程步骤条 7 格（原来没有，跟着流程步骤跳转高亮）=====\n"
    "            lblFlow1 = C<System.Windows.Forms.Label>(\"lblFlow1\");\n"
    "            lblFlow2 = C<System.Windows.Forms.Label>(\"lblFlow2\");\n"
    "            lblFlow3 = C<System.Windows.Forms.Label>(\"lblFlow3\");\n"
    "            lblFlow4 = C<System.Windows.Forms.Label>(\"lblFlow4\");\n"
    "            lblFlow5 = C<System.Windows.Forms.Label>(\"lblFlow5\");\n"
    "            lblFlow6 = C<System.Windows.Forms.Label>(\"lblFlow6\");\n"
    "            lblFlow7 = C<System.Windows.Forms.Label>(\"lblFlow7\");\n"
    "        }",
    "            //===== 2026-12-24 二次修改：流程步骤条 7 格 → 19 格（Step0~15 + Step20 + Step50 + Step51 一格一步）=====\n"
    "            // 旧：lblFlow1..lblFlow7 = C<Label>(\"lblFlow1\"..\"lblFlow7\");\n"
    "            lblFlow0 = C<System.Windows.Forms.Label>(\"lblFlow0\");\n"
    "            lblFlow1 = C<System.Windows.Forms.Label>(\"lblFlow1\");\n"
    "            lblFlow2 = C<System.Windows.Forms.Label>(\"lblFlow2\");\n"
    "            lblFlow3 = C<System.Windows.Forms.Label>(\"lblFlow3\");\n"
    "            lblFlow4 = C<System.Windows.Forms.Label>(\"lblFlow4\");\n"
    "            lblFlow5 = C<System.Windows.Forms.Label>(\"lblFlow5\");\n"
    "            lblFlow6 = C<System.Windows.Forms.Label>(\"lblFlow6\");\n"
    "            lblFlow7 = C<System.Windows.Forms.Label>(\"lblFlow7\");\n"
    "            lblFlow8 = C<System.Windows.Forms.Label>(\"lblFlow8\");\n"
    "            lblFlow9 = C<System.Windows.Forms.Label>(\"lblFlow9\");\n"
    "            lblFlow10 = C<System.Windows.Forms.Label>(\"lblFlow10\");\n"
    "            lblFlow11 = C<System.Windows.Forms.Label>(\"lblFlow11\");\n"
    "            lblFlow12 = C<System.Windows.Forms.Label>(\"lblFlow12\");\n"
    "            lblFlow13 = C<System.Windows.Forms.Label>(\"lblFlow13\");\n"
    "            lblFlow14 = C<System.Windows.Forms.Label>(\"lblFlow14\");\n"
    "            lblFlow15 = C<System.Windows.Forms.Label>(\"lblFlow15\");\n"
    "            lblFlow20 = C<System.Windows.Forms.Label>(\"lblFlow20\");\n"
    "            lblFlow50 = C<System.Windows.Forms.Label>(\"lblFlow50\");\n"
    "            lblFlow51 = C<System.Windows.Forms.Label>(\"lblFlow51\");\n"
    "        }",
)

# ------------------------------------------------------------------ 6. StepText → 枚举原话
old_steptext = (
    "        /// <summary>步骤号 → 人话（现场对步骤时不用再翻代码）</summary>\n"
    "        private static string StepText(NeedleCleanStep st)\n"
    "        {\n"
    "            switch (st)\n"
    "            {\n"
    "                case NeedleCleanStep.StepWait: return \"空闲\";\n"
    "                case NeedleCleanStep.Step0: return \"入口检查\";\n"
    "                case NeedleCleanStep.Step1: return \"① 打开擦洗气缸\";\n"
    "                case NeedleCleanStep.Step2: return \"① 等气缸打开\";\n"
    "                case NeedleCleanStep.Step3: return \"② XY 到清洗位\";\n"
    "                case NeedleCleanStep.Step4: return \"② 等 XY 到位\";\n"
    "                case NeedleCleanStep.Step5: return \"③ Z 下降到清洗位\";\n"
    "                case NeedleCleanStep.Step6: return \"③ 等 Z 到位\";\n"
    "                case NeedleCleanStep.Step7: return \"④ 气缸闭合（夹针）\";\n"
    "                case NeedleCleanStep.Step8: return \"④ 等气缸闭合\";\n"
    "                case NeedleCleanStep.Step9: return \"⑤ 清洗延时\";\n"
    "                case NeedleCleanStep.Step10: return \"⑤ 拔起针头\";\n"
    "                case NeedleCleanStep.Step11: return \"⑤ 等拔针到位\";\n"
    "                case NeedleCleanStep.Step12: return \"⑥ 气缸打开\";\n"
    "                case NeedleCleanStep.Step13: return \"⑥ 等气缸打开 → 启动电机\";\n"
    "                case NeedleCleanStep.Step14: return \"⑦ 擦洗电机转 / 数信号\";\n"
    "                case NeedleCleanStep.Step15: return \"⑦ 等电机停稳\";\n"
    "                case NeedleCleanStep.Step20: return \"结束\";\n"
    "                case NeedleCleanStep.Step50: return \"异常收尾\";\n"
    "                case NeedleCleanStep.Step51: return \"异常收尾（抬 Z）\";\n"
    "            }\n"
    "            return st.ToString();\n"
    "        }\n"
)
new_steptext = (
    "        /// <summary>\n"
    "        /// 步骤号 → 流程枚举原话（2026-12-24 二次修改）。\n"
    "        /// 文字直接取 NeedleClean_Define.cs 里 NeedleCleanStep 每个步骤的注释原话，跟自动流程代码一一对应；\n"
    "        /// 旧版是自己拼的 ①②③ 口语（\"① 打开擦洗气缸\"…），已按【严格按自动流程风格】去掉，原文见下方注释。\n"
    "        /// </summary>\n"
    "        private static string StepEnumText(NeedleCleanStep st)\n"
    "        {\n"
    "            switch (st)\n"
    "            {\n"
    "                case NeedleCleanStep.Step0: return \"入口：刷新位置、未示教保护、节流判断、前置安全\";\n"
    "                case NeedleCleanStep.Step1: return \"擦洗气缸打开（让开，针头才能下降）\";\n"
    "                case NeedleCleanStep.Step2: return \"等气缸打开到位 → X/Y 去清洗位\";\n"
    "                case NeedleCleanStep.Step3: return \"X/Y 到清洗位\";\n"
    "                case NeedleCleanStep.Step4: return \"等 X/Y 到位 → Z 下降\";\n"
    "                case NeedleCleanStep.Step5: return \"Z 下降到清洗位（插入深度）\";\n"
    "                case NeedleCleanStep.Step6: return \"等 Z 到位 → 擦洗气缸闭合\";\n"
    "                case NeedleCleanStep.Step7: return \"擦洗气缸闭合（夹住针头）\";\n"
    "                case NeedleCleanStep.Step8: return \"等气缸闭合到位 → 开始「清洗延时」\";\n"
    "                case NeedleCleanStep.Step9: return \"清洗延时（HoldDelayS）\";\n"
    "                case NeedleCleanStep.Step10: return \"拔针：Z 抬到安全高度（擦掉针上的胶）\";\n"
    "                case NeedleCleanStep.Step11: return \"等 Z 抬到位（拔针完成）+ 稳定等待\";\n"
    "                case NeedleCleanStep.Step12: return \"擦洗气缸打开（松开针头）\";\n"
    "                case NeedleCleanStep.Step13: return \"等气缸打开到位 → 启动擦洗电机\";\n"
    "                case NeedleCleanStep.Step14: return \"擦洗电机转动，数「擦洗信号」，够 WipeSignalCount 次停电机\";\n"
    "                case NeedleCleanStep.Step15: return \"等电机停稳 → 完成\";\n"
    "                case NeedleCleanStep.Step20: return \"正常结束：写结果，回 StepWait\";\n"
    "                case NeedleCleanStep.Step50: return \"异常收尾：停电机 + 关出胶 + 气缸打开 + Z 抬起\";\n"
    "                case NeedleCleanStep.Step51: return \"等 Z 抬起（有上限），回 StepWait 并返回 DoneNG\";\n"
    "            }\n"
    "            return st.ToString();\n"
    "        }\n"
    "\n"
    "        /// <summary>界面显示用：空闲 / \"StepN  枚举原话\"（步骤号在前，对代码时一眼对上）</summary>\n"
    "        private static string StepShow(NeedleCleanStep st)\n"
    "        {\n"
    "            if (st == NeedleCleanStep.StepWait) return \"空闲\";\n"
    "            return \"Step\" + (int)st + \"  \" + StepEnumText(st);\n"
    "        }\n"
    "\n"
    "        //===== 2026-12-24 二次修改：旧版自拼口语 StepText 停用（原文保留在下面注释里）=====\n"
    + "".join("        // " + ln[8:] + "\n" if ln.strip() else "        //\n" for ln in old_steptext.rstrip("\n").split("\n"))
)
rep(old_steptext, new_steptext)

# ------------------------------------------------------------------ 7. btn_Run_Click：确认框 + 线程启动
old_confirm = (
    "            //===== 2026-11-26 修改：确认框按新流程重写，顺带把延时/信号次数/电机速度报清楚 =====\n"
    "            if (MessageBox.Show(_root,\n"
    "                    $\"即将执行【{_para.Name}】：\\r\\n\" +\n"
    "                    $\"① 打开擦洗气缸\\r\\n\" +\n"
    "                    $\"② XY 到清洗位 X={_para.CleanX:F3}  Y={_para.CleanY:F3}\\r\\n\" +\n"
    "                    $\"③ Z 下降到清洗位 Z={_para.CleanZ:F3}\\r\\n\" +\n"
    "                    $\"④ 气缸闭合夹住针头 → 等 {_para.HoldDelayS:F2} s\\r\\n\" +\n"
    "                    $\"⑤ Z 抬到安全高度 {_para.SafeZ:F3} 拔针\\r\\n\" +\n"
    "                    //===== 2026-11-27 修改：确认框里带出电机方向 —— 方向错了布会越洗越脏，\n"
    "                    //      操作工在按下【是】之前就能看出来 =====\n"
    "                    $\"⑥ 气缸打开 → 擦洗电机{(_para.WipeMotorReverse ? \"反转\" : \"正转\")}（{_para.WipeMotorSpeed:0.#}），\" +\n"
    "                    $\"够 {_para.WipeSignalCount} 个信号停\\r\\n\\r\\n\" +\n"
    "                    \"请确认擦洗块已装好、针头周围无障碍物，然后点【是】开始。\",\n"
    "                    \"一键清洗确认\", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)\n"
    "            {\n"
    "                return;\n"
    "            }\n"
)
new_confirm = (
    "            //===== 2026-12-24 二次修改：确认框按 Logic_NeedleClean 的步骤号/跳转逐条写，跟自动流程一致 =====\n"
    "            //  旧确认框（①~⑥ 口语版）保留在下面注释里：\n"
    + "".join("            // " + ln[12:] + "\n" if ln.strip() else "            //\n" for ln in old_confirm.rstrip("\n").split("\n"))
    + "            if (MessageBox.Show(_root,\n"
    "                    $\"即将执行【{_para.Name}】—— 按针头自动清洗流程 Logic_NeedleClean：\\r\\n\" +\n"
    "                    $\"Step0 入口检查 → Step1 擦洗气缸打开 → Step2 等打开到位 → Step3 X/Y 到清洗位（X={_para.CleanX:F3} Y={_para.CleanY:F3}）\\r\\n\" +\n"
    "                    $\"→ Step4 等 XY 到位 → Step5 Z 下降到清洗位（Z={_para.CleanZ:F3}）→ Step6 等 Z 到位\\r\\n\" +\n"
    "                    $\"→ Step7 擦洗气缸闭合夹针 → Step8 等闭合到位 → Step9 清洗延时 {_para.HoldDelayS:F2} s\\r\\n\" +\n"
    "                    $\"→ Step10 Z 抬到安全高度（Z={_para.SafeZ:F3}）拔针 → Step11 等抬到位 → Step12 擦洗气缸打开\\r\\n\" +\n"
    "                    $\"→ Step13 等打开到位 → Step14 擦洗电机{(_para.WipeMotorReverse ? \"反转\" : \"正转\")}（{_para.WipeMotorSpeed:0.#}），\" +\n"
    "                    $\"数擦洗信号够 {_para.WipeSignalCount} 次停 → Step15 等停稳 → Step20 正常结束\\r\\n\" +\n"
    "                    $\"超时/中止 → Step50 异常收尾（停电机、关出胶、开气缸、抬 Z）→ Step51 等 Z 抬起 → 回空闲\\r\\n\\r\\n\" +\n"
    "                    \"请确认擦洗块已装好、针头周围无障碍物，然后点【是】开始。\",\n"
    "                    \"一键清洗确认\", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)\n"
    "            {\n"
    "                return;\n"
    "            }\n"
)
rep(old_confirm, new_confirm)

old_start = (
    "            _step.ManualMode = true;\n"
    "            _step.Reset();\n"
    "            _step.ManualMode = true;\n"
    "            _step.Start();\n"
    "\n"
    "            _manualRunning = true;\n"
    "            _manualStartTime = DateTime.Now;\n"
    "\n"
    "            btnRun.Enabled = false;\n"
    "            btnAbort.Enabled = true;\n"
    "            lblMsg.Text = \"已启动：打开擦洗气缸…\";\n"
    "            Logger.GetInstance().Info($\"{_para.Name} 手动一键清洗启动\");\n"
    "        }"
)
new_start = (
    "            //===== 2026-12-24 二次修改：定时器推进 → 起工作线程（照 Form_SemiAutomatic 一键流程：flag + Thread）=====\n"
    "            if (_manualRunning || _step.Busy) return;       // 线程在跑时忽略重复点击\n"
    "            _step.ManualMode = true;\n"
    "            _step.Reset();\n"
    "            _step.ManualMode = true;\n"
    "            _step.Start();\n"
    "\n"
    "            _manualRunning = true;\n"
    "            _manualStartTime = DateTime.Now;\n"
    "\n"
    "            btnRun.Enabled = false;\n"
    "            btnAbort.Enabled = true;\n"
    "            // 起线程前先在 UI 线程刷一次起始步（Step0），线程第一拍之前就能看到高亮\n"
    "            lblStep.Text = StepShow(_step.Step);\n"
    "            lblLoop.Text = $\"{_step.SignalCount} / {_para.WipeSignalCount}\";\n"
    "            lblElapsed.Text = \"0.0 s\";\n"
    "            lblResult.Text = \"—\";\n"
    "            lblResult.ForeColor = Color.FromArgb(32, 32, 32);\n"
    "            lblMsg.Text = \"已启动：\" + StepShow(_step.Step);\n"
    "            RefreshFlowBar();\n"
    "\n"
    "            _manualThread = new Thread(ManualCleanWorker);\n"
    "            _manualThread.IsBackground = true;\n"
    "            _manualThread.Priority = ThreadPriority.Normal;\n"
    "            _manualThread.Start();\n"
    "            Logger.GetInstance().Info($\"{_para.Name} 手动一键清洗启动（线程）\");\n"
    "        }"
)
rep(old_start, new_start)

# ------------------------------------------------------------------ 8. 手动前置条件：线程在跑也算忙
rep(
    "            if (_step != null && _step.Busy)\n"
    "            {\n"
    "                Form_Main.Instance().ShowMessage(\"清洗流程正在执行，请先【中止】再操作！\");\n"
    "                return false;\n"
    "            }\n"
    "            return true;",
    "            if (_step != null && _step.Busy || _manualRunning)\n"
    "            {\n"
    "                Form_Main.Instance().ShowMessage(\"清洗流程正在执行，请先【中止】再操作！\");\n"
    "                return false;\n"
    "            }\n"
    "            return true;",
)

# ------------------------------------------------------------------ 9. 复位状态：线程在跑不让复位
rep(
    "            if (_step.Busy)\n"
    "            {\n"
    "                Form_Main.Instance().ShowMessage(\"流程还在运行中，请先【中止】收尾，再复位状态！\");\n"
    "                return;\n"
    "            }\n"
    "            _step.Reset();",
    "            //===== 2026-12-24 二次修改：线程还在跑也算“运行中”（原来只看 _step.Busy）=====\n"
    "            if (_step.Busy || _manualRunning || (_manualThread != null && _manualThread.IsAlive))\n"
    "            {\n"
    "                Form_Main.Instance().ShowMessage(\"流程还在运行中，请先【中止】收尾，再复位状态！\");\n"
    "                return;\n"
    "            }\n"
    "            _step.Reset();",
)

# ------------------------------------------------------------------ 10. 切工位拦截：线程在跑也不让切
rep(
    "            if (_manualRunning)\n"
    "            {\n"
    "                Form_Main.Instance().ShowMessage(\"清洗流程正在执行，请等它结束再切换工位！\");\n"
    "                return false;\n"
    "            }\n"
    "            return true;",
    "            //===== 2026-12-24 二次修改：线程还没退出（收尾中）也不让切 =====\n"
    "            if (_manualRunning || (_manualThread != null && _manualThread.IsAlive))\n"
    "            {\n"
    "                Form_Main.Instance().ShowMessage(\"清洗流程正在执行，请等它结束再切换工位！\");\n"
    "                return false;\n"
    "            }\n"
    "            return true;",
)

# ------------------------------------------------------------------ 11. 步骤条 region 重写
i0 = s.index("        /// <summary>\n        /// 流程步骤号 → 步骤条第几格（1~7）")
i1 = s.index("        /// <summary>步骤格上色（颜色没变就不动，避免每 100ms 重绘闪一下）</summary>")
old_block = s[i0:i1]
new_block = (
    "        //===== 2026-12-24 二次修改：旧版 7 格阶段映射（FlowStageOf）与旧 RefreshFlowBar 停用，原文注释保留在下面 =====\n"
    + "".join("        // " + ln[8:] + "\n" if ln.strip() else "        //\n" for ln in old_block.rstrip("\n").split("\n"))
    + "\n"
    "        /// <summary>\n"
    "        /// 刷流程步骤条（只在 UI 线程调）：严格按 _step.Step 的步骤号高亮 19 格里的对应格。\n"
    "        /// 配色照自动流程信号页 Form_Auto_Signal.SetStep：\n"
    "        ///   走过的步 = 绿(Finish)、当前步 = 黄(Running)、还没到 = 白(Idle)；Step50/Step51 = 红(NG)；\n"
    "        ///   空闲时：上次 OK → Step0~Step20 全绿；上次 NG → Step50/Step51 红、其余白；没跑过 → 全白。\n"
    "        /// 跳转直接认 _step.Step，不合并/不推断：Step13 直接跳 Step20（没配电机/信号）时 Step14/15 保持白；\n"
    "        /// 超时/中止进 Step50 → Step51 时收尾两格依次变红。\n"
    "        /// </summary>\n"
    "        private void RefreshFlowBar()\n"
    "        {\n"
    "            Label[] cells =\n"
    "            {\n"
    "                lblFlow0, lblFlow1, lblFlow2, lblFlow3, lblFlow4, lblFlow5, lblFlow6, lblFlow7, lblFlow8, lblFlow9,\n"
    "                lblFlow10, lblFlow11, lblFlow12, lblFlow13, lblFlow14, lblFlow15, lblFlow20, lblFlow50, lblFlow51,\n"
    "            };\n"
    "            if (_step == null) return;\n"
    "\n"
    "            NeedleCleanStep st = _step.Step;\n"
    "            bool busy = st != NeedleCleanStep.StepWait;\n"
    "            bool ngStep = st == NeedleCleanStep.Step50 || st == NeedleCleanStep.Step51;\n"
    "            int cur = Array.IndexOf(FlowSteps, st);                        // -1 = StepWait\n"
    "            bool idleNg = !busy && !_step.Result && !string.IsNullOrEmpty(_step.ErrorMsg);\n"
    "\n"
    "            for (int i = 0; i < cells.Length; i++)\n"
    "            {\n"
    "                Label c = cells[i];\n"
    "                if (c == null) continue;\n"
    "\n"
    "                Color back;\n"
    "                if (busy)\n"
    "                {\n"
    "                    if (i < cur) back = FlowFinishBack;                    // 已走过的步\n"
    "                    else if (i == cur) back = ngStep ? FlowNgBack\n"
    "                                           : (st == NeedleCleanStep.Step20 ? FlowFinishBack : FlowRunBack);\n"
    "                    else back = FlowIdleBack;                              // 还没到\n"
    "                }\n"
    "                else\n"
    "                {\n"
    "                    if (_step.Result) back = (i <= 16) ? FlowFinishBack : FlowIdleBack;   // 上次 OK：Step0~Step20 绿\n"
    "                    else if (idleNg) back = (i >= 17) ? FlowNgBack : FlowIdleBack;        // 上次 NG：Step50/51 红\n"
    "                    else back = FlowIdleBack;\n"
    "                }\n"
    "                SetFlowCell(c, back, FlowFore);\n"
    "            }\n"
    "        }\n"
    "\n"
    "        /// <summary>\n"
    "        /// 2026-12-24 二次新增：线程里要刷界面时统一走这里（BeginInvoke 回 UI 线程，工作线程绝不直接碰控件）。\n"
    "        /// </summary>\n"
    "        private void PostUi(Action a)\n"
    "        {\n"
    "            try\n"
    "            {\n"
    "                if (a == null) return;\n"
    "                Control c = _root;\n"
    "                if (c == null || c.IsDisposed || !c.IsHandleCreated) return;\n"
    "                if (c.InvokeRequired) c.BeginInvoke(a);\n"
    "                else a();\n"
    "            }\n"
    "            catch (Exception ex)\n"
    "            {\n"
    "                Logger.GetInstance().Error(\"针头清洗页回 UI 线程刷新失败\", ex);\n"
    "            }\n"
    "        }\n"
    "\n"
    "        /// <summary>\n"
    "        /// 2026-12-24 二次新增：手动一键清洗工作线程（照 Form_SemiAutomatic 一键流程的 worker 写法：\n"
    "        ///   while (flag) { 调流程; 看返回码; Sleep 几毫秒 }）。\n"
    "        /// 线程里只做两件事：调 MainProcess.Logic_NeedleClean 推进步骤；步骤/计数变化（或每 100ms）时\n"
    "        /// PostUi 回 UI 刷「当前步骤 / 擦洗信号 / 耗时 / 步骤格」—— 不再在 timer1 里刷新流程显示。\n"
    "        /// 【中止】只是把 Step 改成 Step50，线程照常跑到 Step51 收尾完（DoneNG）再退出。\n"
    "        /// </summary>\n"
    "        private void ManualCleanWorker()\n"
    "        {\n"
    "            NeedleCleanPara para = _para;\n"
    "            NeedleCleanStepObj step = _step;\n"
    "            if (para == null || step == null) { _manualRunning = false; return; }\n"
    "\n"
    "            NeedleCleanStep lastStep = NeedleCleanStep.StepWait;\n"
    "            int lastSig = -1;\n"
    "            DateTime lastUiTime = DateTime.MinValue;\n"
    "\n"
    "            try\n"
    "            {\n"
    "                while (_manualRunning)\n"
    "                {\n"
    "                    if (_root == null || _root.IsDisposed) { _manualRunning = false; break; }\n"
    "\n"
    "                    // 保护：万一有人切到自动运行，立即走异常收尾（原 TickManualFlow 里的保护原样搬过来）\n"
    "                    if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag\n"
    "                        && step.Step != NeedleCleanStep.StepWait\n"
    "                        && step.Step != NeedleCleanStep.Step50 && step.Step != NeedleCleanStep.Step51)\n"
    "                    {\n"
    "                        step.Enter(NeedleCleanStep.Step50);\n"
    "                        PostUi(() => { lblMsg.Text = \"检测到自动运行，已强制中止手动清洗！\"; });\n"
    "                        Logger.GetInstance().Error($\"{para.Name} 手动清洗因整机转自动运行被中止\");\n"
    "                    }\n"
    "\n"
    "                    NeedleCleanResult r = MainProcess.Logic_NeedleClean(step, para);\n"
    "\n"
    "                    // 步骤跳转 / 信号计数变化 / 每 100ms 才回 UI 刷一次（耗时在这里刷）\n"
    "                    if (step.Step != lastStep || step.SignalCount != lastSig\n"
    "                        || (DateTime.Now - lastUiTime).TotalMilliseconds >= 100)\n"
    "                    {\n"
    "                        lastStep = step.Step;\n"
    "                        lastSig = step.SignalCount;\n"
    "                        lastUiTime = DateTime.Now;\n"
    "\n"
    "                        NeedleCleanStep st = step.Step;\n"
    "                        int sig = step.SignalCount;\n"
    "                        int target = para.WipeSignalCount;\n"
    "                        double el = (DateTime.Now - _manualStartTime).TotalSeconds;\n"
    "\n"
    "                        PostUi(() =>\n"
    "                        {\n"
    "                            lblStep.Text = StepShow(st);\n"
    "                            lblLoop.Text = sig + \" / \" + target;\n"
    "                            lblElapsed.Text = el.ToString(\"0.0\") + \" s\";\n"
    "                            RefreshFlowBar();\n"
    "                        });\n"
    "                    }\n"
    "\n"
    "                    if (r == NeedleCleanResult.Running || r == NeedleCleanResult.Wait)\n"
    "                    {\n"
    "                        Thread.Sleep(5);      // 5ms 一拍，和 Form_SemiAutomatic 一键流程一致\n"
    "                        continue;\n"
    "                    }\n"
    "\n"
    "                    // 结束（DoneOK / DoneNG / Skip）\n"
    "                    _manualRunning = false;\n"
    "                    step.ManualMode = false;\n"
    "\n"
    "                    bool ok = (r == NeedleCleanResult.DoneOK);\n"
    "                    string msg = ok\n"
    "                        ? $\"清洗完成，擦洗信号 {step.SignalCount} 次\"\n"
    "                        : (string.IsNullOrEmpty(step.ErrorMsg) ? $\"结束：{r}\" : step.ErrorMsg);\n"
    "\n"
    "                    if (ok) Logger.GetInstance().Info($\"{para.Name} 手动一键清洗完成\");\n"
    "                    else Logger.GetInstance().Error($\"{para.Name} 手动一键清洗失败：{r} {step.ErrorMsg}\");\n"
    "\n"
    "                    PostUi(() => ShowFlowFinished(ok, msg));\n"
    "                    break;\n"
    "                }\n"
    "            }\n"
    "            catch (ThreadAbortException)\n"
    "            {\n"
    "                // 线程被 Abort 时只能清标志，不再碰界面\n"
    "                _manualRunning = false;\n"
    "                if (step != null) step.ManualMode = false;\n"
    "            }\n"
    "            catch (Exception ex)\n"
    "            {\n"
    "                _manualRunning = false;\n"
    "                if (step != null) step.ManualMode = false;\n"
    "                Logger.GetInstance().Error($\"{para.Name} 手动一键清洗线程异常\", ex);\n"
    "                string msg = \"流程异常：\" + ex.Message;\n"
    "                PostUi(() => ShowFlowFinished(false, msg));\n"
    "            }\n"
    "        }\n"
    "\n"
    "        /// <summary>2026-12-24 二次新增：流程结束（UI 线程）—— 恢复按钮、写结果/消息、刷步骤格</summary>\n"
    "        private void ShowFlowFinished(bool ok, string msg)\n"
    "        {\n"
    "            btnRun.Enabled = true;\n"
    "            btnAbort.Enabled = false;\n"
    "            lblStep.Text = \"空闲\";\n"
    "            lblResult.Text = ok ? \"OK\" : \"NG\";\n"
    "            lblResult.ForeColor = ok ? Color.Green : Color.Red;\n"
    "            lblMsg.Text = msg;\n"
    "            RefreshFlowBar();\n"
    "        }\n"
    "\n"
)
s = s[:i0] + new_block + s[i1:]

# ResetRunView 里的 StepText → StepShow
rep(
    "            if (_step.Busy)\n"
    "            {\n"
    "                lblStep.Text = StepText(_step.Step);",
    "            if (_step.Busy)\n"
    "            {\n"
    "                //===== 2026-12-24 二次修改：StepText → StepShow（StepN + 枚举原话）=====\n"
    "                lblStep.Text = StepShow(_step.Step);",
)

# ------------------------------------------------------------------ 12. timer：去掉流程推进/刷新
rep(
    "            try\n"
    "            {\n"
    "                TickManualFlow();\n"
    "                RefreshStatus();\n"
    "            }",
    "            try\n"
    "            {\n"
    "                //===== 2026-12-24 二次修改：流程不再在 timer 里推进/刷新（改由线程 ManualCleanWorker + PostUi）=====\n"
    "                // TickManualFlow();\n"
    "                RefreshStatus();\n"
    "            }",
)

# TickManualFlow 整段注释保留
t0 = s.index("        /// <summary>手动流程推进：只有在本页启动过、且步骤对象不空闲时才调流程</summary>")
t1 = s.index("        private void RefreshStatus()")
# 前面有一个空行，保留
tick_block = s[t0:t1].rstrip("\n")
commented_tick = "".join("        // " + ln[8:] + "\n" if ln.strip() else "        //\n" for ln in tick_block.split("\n"))
s = (
    s[:t0]
    + "        //===== 2026-12-24 二次修改：手动流程改由线程 ManualCleanWorker 推进，timer 里的 TickManualFlow 停用 =====\n"
    + "        //  （旧方法原文整段注释保留在下面）\n"
    + commented_tick
    + "\n"
    + s[t1:]
)

# RefreshStatus：去掉流程相关刷新
rep(
    "            // 步骤 / 信号计数 / 耗时\n"
    "            lblStep.Text = _step.Busy ? StepText(_step.Step) : \"空闲\";\n"
    "            lblLoop.Text = $\"{_step.SignalCount} / {_para.WipeSignalCount}\";\n"
    "            lblElapsed.Text = _manualRunning\n"
    "                ? (DateTime.Now - _manualStartTime).TotalSeconds.ToString(\"0.0\") + \" s\"\n"
    "                : \"0.0 s\";\n"
    "\n",
    "            //===== 2026-12-24 二次修改：步骤/信号/耗时改由线程 ManualCleanWorker 里 PostUi 刷，这里不再刷 =====\n"
    "            // 旧行（timer 里刷流程显示）：\n"
    "            // lblStep.Text = _step.Busy ? StepText(_step.Step) : \"空闲\";\n"
    "            // lblLoop.Text = $\"{_step.SignalCount} / {_para.WipeSignalCount}\";\n"
    "            // lblElapsed.Text = _manualRunning\n"
    "            //     ? (DateTime.Now - _manualStartTime).TotalSeconds.ToString(\"0.0\") + \" s\"\n"
    "            //     : \"0.0 s\";\n"
    "\n",
)

rep(
    "            //===== 2026-12-24 新增：流程步骤条跟着流程步骤号刷（跟当前步骤文字同一个来源 _step）=====\n"
    "            RefreshFlowBar();\n"
    "        }",
    "            //===== 2026-12-24 二次修改：步骤条改由流程线程在步骤跳转时刷（PostUi），timer 这里不再刷 =====\n"
    "            // RefreshFlowBar();\n"
    "        }",
)

with io.open(P, "w", encoding="utf-8-sig", newline="\r\n") as f:
    f.write(s)
print("ok, lines:", s.count("\n") + 1)
