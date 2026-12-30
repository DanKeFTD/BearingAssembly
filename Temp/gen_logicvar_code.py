# -*- coding: utf-8 -*-
"""把 Form_Auto_Signal.cs 里"运行时生成控件"的实现换成"设计器控件 + 绑定刷新"。"""
import io, os, importlib.util

ROOT = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1123\MainCode\01—FormAutoRun"
CODE = os.path.join(ROOT, "Form_Auto_Signal.cs")

# 复用第一个脚本里的分组定义
spec = importlib.util.spec_from_file_location("gen1", r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1123\Temp\gen_logicvar_designer.py")

# 直接把分组数据在这里重列（避免执行 gen1 时又打一次补丁）
def arr(name, kind, idx):
    return (f"lab_Mem_{name}{idx}", f"{name}[{idx}]", kind, f"Memory.{name}[{idx}]")

groups = []
g = []
for i in range(4): g.append(arr("SiloArryCheckDone", "b", i))
g += [("lab_Mem_LeftSiloFeedSignal", "LeftSiloFeedSignal", "b", "Memory.LeftSiloFeedSignal"),
      ("lab_Mem_RightSiloFeedSignal", "RightSiloFeedSignal", "b", "Memory.RightSiloFeedSignal")]
for i in range(4): g.append(arr("UpPlateHaveMat", "b", i))
for i in range(4): g.append(arr("UpPlateHaveWorkDone", "b", i))
for i in range(4): g.append(arr("DownPlateHaveMat", "b", i))
for i in range(4): g.append(arr("DownPlateHaveWorkDone", "b", i))
for i in range(4): g.append(arr("CruWorkingPlate", "i", i))
for i in range(4): g.append(arr("CruWorkingWrokDone", "b", i))
groups.append(("料仓供料", g))

g = []
for i in range(4): g.append(arr("CurPlateIsDown", "b", i))
for i in range(4): g.append(arr("PlateFeedReadyOK", "b", i))
groups.append(("A 转盘上料", g))

groups.append(("上料模块", [
    ("lab_Mem_AFeedTipPutReady", "AFeedTipPutReady", "b", "Memory.AFeedTipPutReady"),
    ("lab_Mem_AShellGapHaveMat", "AShellGapHaveMat", "b", "Memory.AShellGapHaveMat"),
    ("lab_Mem_AG2TipHaveMat", "AG2TipHaveMat", "b", "Memory.AG2TipHaveMat"),
    ("lab_Mem_AG3TipHaveMat", "AG3TipHaveMat", "b", "Memory.AG3TipHaveMat"),
]))

groups.append(("A4 装珠子", [
    ("lab_Mem_A4BallFeedDone", "A4BallFeedDone", "b", "Memory.A4BallFeedDone"),
    ("lab_Mem_A4BallFeedNGCont", "A4BallFeedNGCont", "i", "Memory.A4BallFeedNGCont"),
    ("lab_Mem_A4TipHaveBall", "A4TipHaveBall", "b", "Memory.A4TipHaveBall"),
]))

groups.append(("当前取放料中转盘", [
    ("lab_Mem_CurPutTemplate", "CurPutTemplate", "i", "Memory.CurPutTemplate"),
    ("lab_Mem_CurPickTemplate", "CurPickTemplate", "i", "Memory.CurPickTemplate"),
]))

groups.append(("下料模块", [
    ("lab_Mem_BFeedTipDone", "BFeedTipDone", "b", "Memory.BFeedTipDone"),
    ("lab_Mem_BFeedTipPutReady", "BFeedTipPutReady", "b", "Memory.BFeedTipPutReady"),
    ("lab_Mem_BG3TipHaveMat", "BG3TipHaveMat", "b", "Memory.BG3TipHaveMat"),
    ("lab_Mem_BUnloadLensTipHaveMat", "BUnloadLensTipHaveMat", "b", "Memory.BUnloadLensTipHaveMat"),
    ("lab_Mem_BUnloadGripHaveMat", "BUnloadGripHaveMat", "b", "Memory.BUnloadGripHaveMat"),
    ("lab_Mem_BLoadCapTipHaveMat", "BLoadCapTipHaveMat", "b", "Memory.BLoadCapTipHaveMat"),
    ("lab_Mem_BUnloadGripMatOK", "BUnloadGripMatOK", "b", "Memory.BUnloadGripMatOK"),
    ("lab_Mem_LenscodeFindDone", "LenscodeFindDone", "b", "Memory.LenscodeFindDone"),
    ("lab_Mem_CodeSum", "CodeSum", "i", "Memory.CodeSum"),
    ("lab_Mem_StringUnlodeLensCode", "StringUnlodeLensCode", "s", "Memory.StringUnlodeLensCode"),
]))

groups.append(("中转盘分配", [
    ("lab_Mem_G3FeedTip", "G3FeedTip", "i", "Memory.G3FeedTip"),
    ("lab_Mem_G3UnFeedTip", "G3UnFeedTip", "i", "Memory.G3UnFeedTip"),
    ("lab_Mem_G3AllocPocket", "G3AllocPocket", "i", "Memory.G3AllocPocket"),
    ("lab_Mem_G3NeedUnfeed", "G3NeedUnfeed", "b", "Memory.G3NeedUnfeed"),
]))

groups.append(("B4 装珠子", [
    ("lab_Mem_B4BallFeedDone", "B4BallFeedDone", "b", "Memory.B4BallFeedDone"),
    ("lab_Mem_B4BallFeedNGCont", "B4BallFeedNGCont", "i", "Memory.B4BallFeedNGCont"),
    ("lab_Mem_B4TipHaveBall", "B4TipHaveBall", "b", "Memory.B4TipHaveBall"),
]))
assert sum(len(x[1]) for x in groups) == 64

# ---------------------------------------------------------------- 字段
new_fields = u'''        //------------------------- 逻辑变量监控页（tabPage_LogicVar）-------------------------
        // 控件（8 个 GroupBox + 64 个 Label）在 Form_Auto_Signal.Designer.cs 里，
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

'''

# ---------------------------------------------------------------- 绑定 / 刷新
lines = []
for title, items in groups:
    lines.append(f"            //---- {title} ----")
    for (lname, _t, kind, expr) in items:
        if kind == "b":
            lines.append(f"            AddB({lname}, () => {expr});")
        elif kind == "i":
            lines.append(f"            AddN({lname}, () => {expr}.ToString());")
        else:
            lines.append(f"            AddN({lname}, () => {expr});")
    lines.append("")

new_region = u'''        #region 逻辑变量监控页（tabPage_LogicVar）

        /// <summary>
        /// 把设计器里的 64 个 label 和 Memory 的字段绑起来（构造时调用一次）。
        /// 以后加监控项：在设计器里复制一个 label 改个名，然后在这里补一行 AddB / AddN。
        /// </summary>
        private void BindMemoryItems()
        {
            _memItems = new List<MemItem>();

%(BIND)s            lab_LogicVarTip.Text = "逻辑变量监控：绿 = 有信号(1)　黄 = 无信号(0)　白 = 计数器 / 字符串"
                                 + "　｜　共 " + _memItems.Count + " 项，取自 Memory（Signal_Memory.cs）";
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
''' % {"BIND": "\n".join(lines)}

src = io.open(CODE, encoding="utf-8-sig").read()

# 1) 字段块（旧的运行时生成字段 + LogicItem 类）→ 新字段
start = src.index("        //------------------------- 逻辑变量监控页（tabPage_LogicVar）-------------------------")
end = src.index("        #region 构造")
src = src[:start] + new_fields + src[end:]

# 2) 整段"逻辑变量监控页" region → 新 region（该 region 在类末尾，一直到文件结尾）
start = src.index("        #region 逻辑变量监控页（tabPage_LogicVar）")
src = src[:start] + new_region + "    }\n}\n"

# 3) 构造里改成绑定
assert src.count("            BuildLogicVarPanel();") == 2
src = src.replace("            BuildLogicVarPanel();", "            BindMemoryItems();")

# 4) ShowStatus 里改成新刷新
assert src.count("                ShowLogicVars();") == 1
src = src.replace("                ShowLogicVars();", "                ShowMemoryItems();")

io.open(CODE, "w", encoding="utf-8-sig", newline="").write(src)
print("Form_Auto_Signal.cs 已更新，绑定 %d 项" % sum(len(x[1]) for x in groups))
