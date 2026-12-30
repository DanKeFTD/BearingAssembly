# -*- coding: utf-8 -*-
"""生成 Form_Auto_Signal.Designer.cs 的逻辑变量监控控件（8 个 GroupBox + 64 个 Label），
并把绑定/刷新代码写进 Form_Auto_Signal.cs。"""
import io, os, re, sys

ROOT = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1123\MainCode\01—FormAutoRun"
DESIGNER = os.path.join(ROOT, "Form_Auto_Signal.Designer.cs")
CODE = os.path.join(ROOT, "Form_Auto_Signal.cs")

FONT = 'new System.Drawing.Font("微软雅黑", 8.5F)'

# ---------------------------------------------------------------- 监控项定义
# (分组Key, 组标题, 组变量名, [(label名, 显示文本, 类型, C#取值表达式), ...])
def arr(name, kind, idx):
    return (f"lab_Mem_{name}{idx}", f"{name}[{idx}]", kind, f"Memory.{name}[{idx}]")

groups = []

g = []
for i in range(4): g.append(arr("SiloArryCheckDone", "b", i))
g.append(("lab_Mem_LeftSiloFeedSignal", "LeftSiloFeedSignal", "b", "Memory.LeftSiloFeedSignal"))
g.append(("lab_Mem_RightSiloFeedSignal", "RightSiloFeedSignal", "b", "Memory.RightSiloFeedSignal"))
for i in range(4): g.append(arr("UpPlateHaveMat", "b", i))
for i in range(4): g.append(arr("UpPlateHaveWorkDone", "b", i))
for i in range(4): g.append(arr("DownPlateHaveMat", "b", i))
for i in range(4): g.append(arr("DownPlateHaveWorkDone", "b", i))
for i in range(4): g.append(arr("CruWorkingPlate", "i", i))
for i in range(4): g.append(arr("CruWorkingWrokDone", "b", i))
groups.append(("grp_MemSilo", "料仓供料（分层完成 / 平台有料 / 料盘）", g))

g = []
for i in range(4): g.append(arr("CurPlateIsDown", "b", i))
for i in range(4): g.append(arr("PlateFeedReadyOK", "b", i))
groups.append(("grp_MemAPlate", "A 转盘上料（平台上/下 · 备料 OK）", g))

g = [
    ("lab_Mem_AFeedTipPutReady", "AFeedTipPutReady", "b", "Memory.AFeedTipPutReady"),
    ("lab_Mem_AShellGapHaveMat", "AShellGapHaveMat", "b", "Memory.AShellGapHaveMat"),
    ("lab_Mem_AG2TipHaveMat", "AG2TipHaveMat", "b", "Memory.AG2TipHaveMat"),
    ("lab_Mem_AG3TipHaveMat", "AG3TipHaveMat", "b", "Memory.AG3TipHaveMat"),
]
groups.append(("grp_MemAFeed", "上料模块", g))

g = [
    ("lab_Mem_A4BallFeedDone", "A4BallFeedDone", "b", "Memory.A4BallFeedDone"),
    ("lab_Mem_A4BallFeedNGCont", "A4BallFeedNGCont", "i", "Memory.A4BallFeedNGCont"),
    ("lab_Mem_A4TipHaveBall", "A4TipHaveBall", "b", "Memory.A4TipHaveBall"),
]
groups.append(("grp_MemA4", "A4 装珠子工位", g))

g = [
    ("lab_Mem_CurPutTemplate", "CurPutTemplate", "i", "Memory.CurPutTemplate"),
    ("lab_Mem_CurPickTemplate", "CurPickTemplate", "i", "Memory.CurPickTemplate"),
]
groups.append(("grp_MemTpl", "当前取放料的中转盘（0=A 1=B）", g))

g = [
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
]
groups.append(("grp_MemBUnload", "下料模块（吸嘴 / 夹爪 / 二维码）", g))

g = [
    ("lab_Mem_G3FeedTip", "G3FeedTip", "i", "Memory.G3FeedTip"),
    ("lab_Mem_G3UnFeedTip", "G3UnFeedTip", "i", "Memory.G3UnFeedTip"),
    ("lab_Mem_G3AllocPocket", "G3AllocPocket", "i", "Memory.G3AllocPocket"),
    ("lab_Mem_G3NeedUnfeed", "G3NeedUnfeed", "b", "Memory.G3NeedUnfeed"),
]
groups.append(("grp_MemG3", "中转盘分配", g))

g = [
    ("lab_Mem_B4BallFeedDone", "B4BallFeedDone", "b", "Memory.B4BallFeedDone"),
    ("lab_Mem_B4BallFeedNGCont", "B4BallFeedNGCont", "i", "Memory.B4BallFeedNGCont"),
    ("lab_Mem_B4TipHaveBall", "B4TipHaveBall", "b", "Memory.B4TipHaveBall"),
]
groups.append(("grp_MemB4", "B4 装珠子工位", g))

total = sum(len(x[2]) for x in groups)
assert total == 64, total

# 屏幕上摆放：左列 4 组、右列 4 组  (grp名 -> x, y)
COL_W, LAB_W, LAB_H, COLS = 858, 208, 24, 4
LAYOUT = {
    "grp_MemSilo":    (14, 38),
    "grp_MemAPlate":  (14, 288),
    "grp_MemAFeed":   (14, 382),
    "grp_MemA4":      (14, 450),
    "grp_MemBUnload": (884, 38),
    "grp_MemG3":      (884, 158),
    "grp_MemB4":      (884, 226),
    "grp_MemTpl":     (884, 294),
}
# 组高 = 标题 28 + 行数*26 + 8 余量
def group_height(n):
    rows = (n + COLS - 1) // COLS
    return 28 + rows * 26 + 8

# ---------------------------------------------------------------- 生成 designer 片段
fields, inst, panel_add, blocks, suspend, resume = [], [], [], [], [], []
tab = 1000

for gname, gtitle, items in groups:
    x, y = LAYOUT[gname]
    h = group_height(len(items))
    fields.append(f"        private System.Windows.Forms.GroupBox {gname};")
    inst.append(f"            this.{gname} = new System.Windows.Forms.GroupBox();")
    suspend.append(f"            this.{gname}.SuspendLayout();")
    resume.append(f"            this.{gname}.ResumeLayout(false);")

    body = []
    body.append("            // ")
    body.append(f"            // {gname}")
    body.append("            // ")
    body.append(f"            this.{gname}.BackColor = System.Drawing.Color.White;")
    for (lname, _t, _k, _e) in items:
        body.append(f"            this.{gname}.Controls.Add(this.{lname});")
    body.append(f'            this.{gname}.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);')
    body.append(f"            this.{gname}.ForeColor = System.Drawing.Color.Black;")
    body.append(f"            this.{gname}.Location = new System.Drawing.Point({x}, {y});")
    body.append(f'            this.{gname}.Name = "{gname}";')
    body.append(f"            this.{gname}.Size = new System.Drawing.Size({COL_W}, {h});")
    body.append(f"            this.{gname}.TabIndex = {tab};")
    tab += 1
    body.append(f"            this.{gname}.TabStop = false;")
    body.append(f'            this.{gname}.Text = "{gtitle}";')
    blocks.append("\n".join(body))

    for i, (lname, ltext, _k, _e) in enumerate(items):
        cx = 8 + (i % COLS) * 212
        cy = 28 + (i // COLS) * 26
        fields.append(f"        private System.Windows.Forms.Label {lname};")
        inst.append(f"            this.{lname} = new System.Windows.Forms.Label();")
        b = []
        b.append("            // ")
        b.append(f"            // {lname}")
        b.append("            // ")
        b.append(f"            this.{lname}.BackColor = System.Drawing.Color.White;")
        b.append(f"            this.{lname}.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;")
        b.append(f"            this.{lname}.Font = {FONT};")
        b.append(f"            this.{lname}.ForeColor = System.Drawing.Color.Black;")
        b.append(f"            this.{lname}.Location = new System.Drawing.Point({cx}, {cy});")
        b.append(f'            this.{lname}.Name = "{lname}";')
        b.append(f"            this.{lname}.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);")
        b.append(f"            this.{lname}.Size = new System.Drawing.Size({LAB_W}, {LAB_H});")
        b.append(f"            this.{lname}.TabIndex = {tab};")
        tab += 1
        b.append(f'            this.{lname}.Text = "{ltext}";')
        b.append(f"            this.{lname}.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;")
        blocks.append("\n".join(b))

    panel_add.append(f"            this.panel_LogicVar.Controls.Add(this.{gname});")

# ---------------------------------------------------------------- 打补丁：Designer.cs
src = io.open(DESIGNER, encoding="utf-8-sig").read()

def once(old, new, label):
    global src
    n = src.count(old)
    assert n == 1, f"anchor '{label}' 命中 {n} 次"
    src = src.replace(old, new)

# 1) 字段声明
once("        private System.Windows.Forms.Label lab_Legend;\n",
     "        private System.Windows.Forms.Label lab_Legend;\n" + "\n".join(fields) + "\n",
     "fields")

# 2) 实例化
once("            this.lab_LogicVarTip = new System.Windows.Forms.Label();\n",
     "            this.lab_LogicVarTip = new System.Windows.Forms.Label();\n" + "\n".join(inst) + "\n",
     "inst")

# 3) panel_LogicVar.Controls.Add
once("            this.panel_LogicVar.Controls.Add(this.lab_LogicVarTip);\n",
     "            this.panel_LogicVar.Controls.Add(this.lab_LogicVarTip);\n" + "\n".join(panel_add) + "\n",
     "panel_add")

# 4) SuspendLayout
once("            this.panel_LogicVar.SuspendLayout();\n",
     "            this.panel_LogicVar.SuspendLayout();\n" + "\n".join(suspend) + "\n",
     "suspend")

# 5) ResumeLayout
once("            this.panel_LogicVar.ResumeLayout(false);\n",
     "\n".join(resume) + "\n            this.panel_LogicVar.ResumeLayout(false);\n",
     "resume")

# 6) 控件块（插到 panel_Root 之前）
once("            // \n            // panel_Root\n",
     "\n".join(blocks) + "\n            // \n            // panel_Root\n",
     "blocks")

# 7) 顶部提示改成图例（设计器里直接可见）
once('this.lab_LogicVarTip.Text = "逻辑变量监控：本页用于集中查看各逻辑布尔量 / 计数器的实时状态（监控项待接入）";',
     'this.lab_LogicVarTip.Text = "逻辑变量监控：绿 = 有信号(1)　黄 = 无信号(0)　白 = 计数器 / 字符串　｜　共 64 项，取自 Memory（Signal_Memory.cs）";',
     "tip")

io.open(DESIGNER, "w", encoding="utf-8-sig", newline="").write(src)
print("Designer 已更新：%d 个控件" % (len(groups) + total))
