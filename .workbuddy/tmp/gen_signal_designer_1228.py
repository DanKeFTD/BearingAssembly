# -*- coding: utf-8 -*-
"""
2026-12-28 重生成 Form_Auto_Signal.Designer.cs（步骤监控页重新排布 + 补齐流程分组）。

改版口径（为什么改）：
  1) 旧版内容 1774x1038，而承载面板只有 1772x645 —— 既有横向滚动条（右边超 2px），又要滚到底才能看到 工位耗时/穴位；
     本版按 4 列 x 434 宽排布，所有分组总高 <= 635，一屏看完、不出现滚动条。
  2) 按 MainProcess 的真实流程补齐 3 组：
       ⑭ NG 盘下料流程（g_AutoNgPlateFeedStep / g_AutoNgPlatePutStep，Logic_NGTrayFeedMainStep，旧页面完全没显示）
       ⑮ 针头对针步骤 A3/A6/B6 + 结果（对针页一键触发，g_AutoA3/A6/B6NeedleAlignStep + NeedleAlignState）
       ⑯ 针头清洗步骤 A3/A6/B6 + 结果（清洗页一键触发，g_A3/A6/B6NeedleCleanStep）
  3) ① 整机总流程 增一行「整机标志」（自动/手动、已复位/未复位、暂停中/清料中）—— 整机运行状态在暂停时仍是 AutoRun，
     单看 MachineRunStep 看不出暂停。
  4) ⑰ A/B 盘穴位合并成一组（上下两行），原 ⑬⑭ 两组标题占地方。
  5) 逻辑变量监控页补 2 组 7 项（旧页漏掉的 Memory 字段）：⑪ NG 盘下料 3 项、⑫ 单料供料/测高屏蔽 4 项。
  6) 分组按列从左到右、从上到下重新编号 ①~⑲（逻辑变量页 ①~⑬）。
控件名（tbx_xxx / lab_xxx / dgv_xxx / grp_xxx）除合并的穴位组外全部沿用旧名，.cs 里的绑定不用改名。
dgv_Cost / dgv_TrayQr 两块属性原样从 12-11 备份搬（只按新组尺寸改 Size / RowTemplate.Height）。
"""
import io, re

DIR = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1228"
OUT = DIR + r"\MainCode\01—FormAutoRun\Form_Auto_Signal.Designer.cs"
BAK = DIR + r"\.workbuddy\tmp\bak_signal_1228\Form_Auto_Signal.Designer_before_1228.cs"

old = io.open(BAK, encoding="utf-8-sig", newline="").read().replace("\r\n", "\n")

def grab(a, b):
    i = old.index(a)
    j = old.index(b, i)
    return old[i:j]

# ---- 两块表格属性块原样搬运 ----
DGVC = grab("            // \n            // dgv_Cost\n", "            // \n            // lab_Mem_SiloArryCheckDone0\n")
DGVR = grab("            // \n            // dgv_TrayQr\n", "            // \n            // tabControl_Main\n")

CRE, SUS, RES, BLK, FLD = [], [], [], [], []
STEP_GROUPS = []      # 步骤监控页分组（按创建顺序，也是 panel_Root.Controls.Add 的顺序）
MEM_GROUPS = []       # 逻辑变量监控页分组

def P(x, y): return "new System.Drawing.Point(%d, %d)" % (x, y)
def S(w, h): return "new System.Drawing.Size(%d, %d)" % (w, h)
def Q(s): return '"%s"' % s

def create(name, t):
    CRE.append("            this.%s = new %s();" % (name, t))
    FLD.append("        private %s %s;" % (t, name))

def block(name, props):
    BLK.append("            // ")
    BLK.append("            // %s" % name)
    BLK.append("            // ")
    for p in props:
        BLK.append("            this.%s.%s" % (name, p))

_idx = [100]
def ti():
    _idx[0] += 1
    return _idx[0]

def gb(name, text, x, y, w, h, tab, kids):
    create(name, "System.Windows.Forms.GroupBox")
    SUS.append("            this.%s.SuspendLayout();" % name)
    RES.append("            this.%s.ResumeLayout(false);" % name)
    RES.append("            this.%s.PerformLayout();" % name)
    p = ["BackColor = System.Drawing.Color.White;"]
    p += ["Controls.Add(this.%s);" % k for k in kids]
    p.append('Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);')
    p.append("ForeColor = System.Drawing.Color.Black;")
    p.append("Location = %s;" % P(x, y))
    p.append('Name = "%s";' % name)
    p.append("Size = %s;" % S(w, h))
    p.append("TabIndex = %d;" % tab)
    p.append("TabStop = false;")
    p.append("Text = %s;" % Q(text))
    block(name, p)

def lab(name, text, x, y, w=100, h=20, align="MiddleRight", font=("微软雅黑", "9F", ", System.Drawing.FontStyle.Bold"), color="Black"):
    create(name, "System.Windows.Forms.Label")
    block(name, ["BackColor = System.Drawing.Color.White;",
                 'Font = new System.Drawing.Font("%s", %s%s);' % (font[0], font[1], font[2]),
                 "ForeColor = System.Drawing.Color.%s;" % color,
                 "Location = %s;" % P(x, y),
                 'Name = "%s";' % name,
                 "Size = %s;" % S(w, h),
                 "TabIndex = %d;" % ti(),
                 "Text = %s;" % Q(text),
                 "TextAlign = System.Drawing.ContentAlignment.%s;" % align])

def tbx(name, x, y, w=94, h=24, text="None"):
    create(name, "System.Windows.Forms.TextBox")
    block(name, ["BackColor = System.Drawing.Color.White;",
                 'Font = new System.Drawing.Font("Times New Roman", 9F);',
                 "ForeColor = System.Drawing.Color.Black;",
                 "Location = %s;" % P(x, y),
                 'Name = "%s";' % name,
                 "ReadOnly = true;",
                 "Size = %s;" % S(w, h),
                 "TabIndex = %d;" % ti(),
                 "Text = %s;" % Q(text),
                 "TextAlign = System.Windows.Forms.HorizontalAlignment.Center;"])

def tbx_cn(name, x, y, w=94, h=24, text="—"):
    """中文文本框（整机标志 / 对针结果 / 擦针结果）：微软雅黑 9F 居中"""
    create(name, "System.Windows.Forms.TextBox")
    block(name, ["BackColor = System.Drawing.Color.White;",
                 'Font = new System.Drawing.Font("微软雅黑", 9F);',
                 "ForeColor = System.Drawing.Color.Black;",
                 "Location = %s;" % P(x, y),
                 'Name = "%s";' % name,
                 "ReadOnly = true;",
                 "Size = %s;" % S(w, h),
                 "TabIndex = %d;" % ti(),
                 "Text = %s;" % Q(text),
                 "TextAlign = System.Windows.Forms.HorizontalAlignment.Center;"])

def lab_pos(name, text, x, y, w=44, h=14):
    create(name, "System.Windows.Forms.Label")
    block(name, ["BackColor = System.Drawing.Color.White;",
                 'Font = new System.Drawing.Font("微软雅黑", 8F, System.Drawing.FontStyle.Bold);',
                 "ForeColor = System.Drawing.Color.DimGray;",
                 "Location = %s;" % P(x, y),
                 'Name = "%s";' % name,
                 "Size = %s;" % S(w, h),
                 "TabIndex = %d;" % ti(),
                 "Text = %s;" % Q(text),
                 "TextAlign = System.Drawing.ContentAlignment.MiddleCenter;"])

def tbx_pocket(name, x, y, w=44, h=26):
    create(name, "System.Windows.Forms.TextBox")
    block(name, ["BackColor = System.Drawing.Color.White;",
                 'Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold);',
                 "ForeColor = System.Drawing.Color.Black;",
                 "Location = %s;" % P(x, y),
                 'Name = "%s";' % name,
                 "ReadOnly = true;",
                 "Size = %s;" % S(w, h),
                 "TabIndex = %d;" % ti(),
                 'Text = "0";',
                 "TextAlign = System.Windows.Forms.HorizontalAlignment.Center;"])

def lab_mem(name, text, x, y):
    create(name, "System.Windows.Forms.Label")
    block(name, ["BackColor = System.Drawing.Color.White;",
                 "BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;",
                 'Font = new System.Drawing.Font("微软雅黑", 8.5F);',
                 "ForeColor = System.Drawing.Color.Black;",
                 "Location = %s;" % P(x, y),
                 'Name = "%s";' % name,
                 "Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);",
                 "Size = %s;" % S(208, MEM_BOX_H),
                 "TabIndex = %d;" % ti(),
                 "Text = %s;" % Q(text),
                 "TextAlign = System.Drawing.ContentAlignment.MiddleLeft;"])

# ================================================================================================
# 步骤监控页：4 列 x 434 宽，行距 26
# ================================================================================================
COL_X = [6, 448, 890, 1332]
COL_W = 434
PITCH = 25
BOX_H = 24
BOX_Y0 = 26
LAB_W = 100
BOX_W = 94
GAP = 6

_cur = [4, 4, 4, 4]          # 每列当前 y 游标
_layout_log = []             # 供自检/预览：(name, x, y, w, h)

def _place(col, h):
    x = COL_X[col]
    y = _cur[col]
    _cur[col] = y + h + GAP
    return x, y

def _rows_h(rows):
    return rows * PITCH + 33      # BOX_Y0 + (rows-1)*PITCH + BOX_H + 8 = rows*25+33

def flow(col, name, text, items, cols=2):
    """items: [(labName, labText, boxName, span)]；span=1 占半行、span=2 整行（宽框）。按行优先排。"""
    rows = 0
    if cols == 2:
        pos = []
        for it in items:
            span = it[3] if len(it) > 3 else 1
            if span == 2:
                if pos and len(pos[-1]) == 1:
                    rows += 1
                    pos.append([it])
                else:
                    pos.append([it])
                    rows += 1
            else:
                if not pos or len(pos[-1]) == 2:
                    pos.append([it])
                    rows += 1
                else:
                    pos[-1].append(it)
        placed = []
        for r, row in enumerate(pos):
            if len(row) == 2:
                placed.append((row[0], r, 0, 1))
                placed.append((row[1], r, 1, 1))
            else:
                placed.append((row[0], r, 0, 2))
    else:
        placed = [(it, i, 0, 1) for i, it in enumerate(items)]
        rows = len(items)

    h = _rows_h(rows)
    x, y = _place(col, h)
    kids = []
    for it, r, c, span in placed:
        ln, lt, bn = it[0], it[1], it[2]
        by = BOX_Y0 + r * PITCH
        ly = by + 2
        if span == 2:
            lx, bx, bw = 4, 106, COL_W - 106 - 12
        else:
            lx = 4 + c * 218
            bx = lx + LAB_W + 2
            bw = BOX_W
            if cols == 1:
                bw = COL_W - 106 - 12
        lab(ln, lt, lx, ly, LAB_W)
        tbx(bn, bx, by, bw)
        kids += [ln, bn]
    gb(name, text, x, y, COL_W, h, 10 + len(STEP_GROUPS), kids)
    STEP_GROUPS.append(name)
    _layout_log.append((name, x, y, COL_W, h))

# ---------- 第 1 列：整机 / 料仓 / 扫描周期 ----------
# ① 整机总流程：4 项旧内容 + 新增「整机标志」整行宽框
flow(0, "grp_Total", "① 整机总流程", [
    ("lab_Total_1", "节拍任务分配", "tbx_TaktStep"),
    ("lab_Total_2", "回零总流程",   "tbx_HomeMainStep"),
    ("lab_Total_3", "A→B 交接",     "tbxAtoBFeedStep"),
    ("lab_Total_4", "整机运行状态", "tbx_MachineRunStep"),
    ("lab_Total_5", "整机标志",     "tbx_MachineFlags", 2),
])
# 修复：上面 5 个 items 里第 5 项 span=2 会另起一行 → rows=3

# ② 料仓 1~4 供料主流程 / 检层
flow(0, "grp_Silo", "② 料仓 1~4 · 供料主流程 / 检层", [
    ("lab_Silo_1", "料仓1 主流程", "tbx_Silo1Step"),
    ("lab_Silo_2", "料仓1 检层",   "tbx_Silo1Check"),
    ("lab_Silo_3", "料仓2 主流程", "tbx_Silo2Step"),
    ("lab_Silo_4", "料仓2 检层",   "tbx_Silo2Check"),
    ("lab_Silo_5", "料仓3 主流程", "tbx_Silo3Step"),
    ("lab_Silo_6", "料仓3 检层",   "tbx_Silo3Check"),
    ("lab_Silo_7", "料仓4 主流程", "tbx_Silo4Step"),
    ("lab_Silo_8", "料仓4 检层",   "tbx_Silo4Check"),
])

# ③ 料仓 1~4 托盘上料 / 下料
flow(0, "grp_Tray", "③ 料仓 1~4 · 托盘上料 / 下料", [
    ("lab_Tray_1", "料仓1 上料", "tbx_Tray1Load"),
    ("lab_Tray_2", "料仓1 下料", "tbx_Tray1UnLoad"),
    ("lab_Tray_3", "料仓2 上料", "tbx_Tray2Load"),
    ("lab_Tray_4", "料仓2 下料", "tbx_Tray2UnLoad"),
    ("lab_Tray_5", "料仓3 上料", "tbx_Tray3Load"),
    ("lab_Tray_6", "料仓3 下料", "tbx_Tray3UnLoad"),
    ("lab_Tray_7", "料仓4 上料", "tbx_Tray4Load"),
    ("lab_Tray_8", "料仓4 下料", "tbx_Tray4UnLoad"),
])

# ④ 料仓 1~4 上下料板并行流程
flow(0, "grp_SiloWork", "④ 料仓 1~4 · 上下料板并行流程", [
    ("lab_SiloWork_1", "料仓1 上下料板", "tbx_SiloWork1"),
    ("lab_SiloWork_2", "料仓2 上下料板", "tbx_SiloWork2"),
    ("lab_SiloWork_3", "料仓3 上下料板", "tbx_SiloWork3"),
    ("lab_SiloWork_4", "料仓4 上下料板", "tbx_SiloWork4"),
])

# ⑤ 扫描周期（整机节拍参考）
x5, y5 = _place(0, 58)
lab("lab_Scan_1", "当前扫描周期 (us)", 4, 28, 112)
tbx("txt_当前扫描周期", 118, 26, 80)
lab("lab_Scan_2", "最大扫描周期 (us)", 222, 28, 112)
tbx("txt_最大扫描周期", 336, 26, 80)
gb("grp_Scan", "⑤ 扫描周期", x5, y5, COL_W, 58, 10 + len(STEP_GROUPS), [
    "lab_Scan_1", "txt_当前扫描周期", "lab_Scan_2", "txt_最大扫描周期"])
STEP_GROUPS.append("grp_Scan")
_layout_log.append(("grp_Scan", x5, y5, COL_W, 58))

# ---------- 第 2 列：回零 + A/B 侧上料扫码 ----------
# ⑥ A 转盘 · 工位回零
flow(1, "grp_A_Home", "⑥ A 转盘 · 工位回零", [
    ("lab_A_Home_1", "A1 回零",  "tbx_A1Home"),
    ("lab_A_Home_2", "A3 回零",  "tbx_A3Home"),
    ("lab_A_Home_3", "A4 回零",  "tbx_A4Home"),
    ("lab_A_Home_4", "A5 回零",  "tbx_A5Home"),
    ("lab_A_Home_5", "A6 回零",  "tbx_A6Home"),
    ("lab_A_Home_6", "A→B 回零", "tbxAtoBHome"),
])

# ⑦ B 转盘 · 工位回零（B3 是交接位，回零挂在 A→B 交接上；这里只有 B1/B2/B4/B5/B6/B7/B8）
flow(1, "grp_B_Home", "⑦ B 转盘 · 工位回零", [
    ("lab_B_Home_1", "B1 回零", "tbx_B1Home"),
    ("lab_B_Home_2", "B2 回零", "tbx_B2Home"),
    ("lab_B_Home_3", "B4 回零", "tbx_B4Home"),
    ("lab_B_Home_4", "B5 回零", "tbx_B5Home"),
    ("lab_B_Home_5", "B6 回零", "tbx_B6Home"),
    ("lab_B_Home_6", "B7 回零", "tbx_B7Home"),
    ("lab_B_Home_7", "B8 回零", "tbx_B8Home"),
])

# ⑧ A 转盘 · 自动步骤
flow(1, "grp_A_Auto", "⑧ A 转盘 · 自动步骤", [
    ("lab_A_Auto_1", "A1 上料", "tbx_A1LoadStep"),
    ("lab_A_Auto_2", "A3 涂脂", "tbx_A3GlueStep"),
    ("lab_A_Auto_3", "A4 装珠", "tbx_A4BallStep"),
    ("lab_A_Auto_4", "A4 供珠", "tbx_A4FeedBallStep"),
    ("lab_A_Auto_5", "A5 组装", "tbx_A5LensStep"),
    ("lab_A_Auto_6", "A6 涂脂", "tbx_A6GreaseStep"),
])

# ⑨ A 侧上料 · 主流程 / 子流程
flow(1, "grp_A_Feed", "⑨ A 侧上料 · 主流程 / 子流程", [
    ("lab_A_Feed_1", "供料主流程",   "tbx_ATrayPickMainStep"),
    ("lab_A_Feed_2", "Tray 拍照",   "tbx_ASubATrayPhoto"),
    ("lab_A_Feed_3", "Tray 取料",   "tbx_ASubATrayPick"),
    ("lab_A_Feed_4", "吸头下方拍照", "tbx_ASubATipPhoto"),
])

# ⑩ A 侧吸头扫码 · 主 / 子 / 抛料
flow(1, "grp_A_Scan", "⑩ A 侧吸头扫码 · 主 / 子 / 抛料", [
    ("lab_A_Scan_1", "扫码主流程", "tbx_ATipScanMainStep"),
    ("lab_A_Scan_2", "扫码子流程", "tbx_ATipScanSubStep"),
    ("lab_A_Scan_3", "抛料子流程", "tbx_ATipThrowSubStep"),
])

# ⑪ B 侧吸头扫码 · 主 / 子
flow(1, "grp_B_Scan", "⑪ B 侧吸头扫码 · 主 / 子", [
    ("lab_B_Scan_1", "扫码主流程", "tbx_BTipScanMainStep"),
    ("lab_B_Scan_2", "夹爪扫码",   "tbx_BSubBProScan"),
    ("lab_B_Scan_3", "G3 扫码",    "tbx_BSubG3ProScan"),
])

# ---------- 第 3 列：B 侧自动 + 料盘 + NG 盘 + 针头 ----------
# ⑫ B 转盘 · 自动步骤
flow(2, "grp_B_Auto", "⑫ B 转盘 · 自动步骤", [
    ("lab_B_Auto_1", "B1 上下料", "tbx_B1LoadUnloadStep"),
    ("lab_B_Auto_2", "B2 翻转",   "tbx_B2FlipStep"),
    ("lab_B_Auto_3", "B4 装珠",   "tbx_B4BallStep"),
    ("lab_B_Auto_4", "B4 供珠",   "tbx_B4FeedBallStep"),
    ("lab_B_Auto_5", "B5 组装",   "tbx_B5AssemblyStep"),
    ("lab_B_Auto_6", "B6 涂胶",   "tbx_B6GreaseStep"),
    ("lab_B_Auto_7", "B7 固化",   "tbx_B7BakingStep"),
    ("lab_B_Auto_8", "B8 翻转",   "tbx_B8FlipStep"),
])

# ⑬ B 侧料盘 · 主流程 / 子流程
flow(2, "grp_B_Feed", "⑬ B 侧料盘 · 主流程 / 子流程", [
    ("lab_B_Feed_1", "上下料主流程", "tbx_BTrayStep"),
    ("lab_B_Feed_2", "底盖盘取料",   "tbx_BCapTrayPickStep"),
    ("lab_B_Feed_3", "Tray 拍照",    "tbx_BSubBTrayPhoto"),
    ("lab_B_Feed_4", "底盖取料",     "tbx_BSubBCapTrayPick"),
    ("lab_B_Feed_5", "吸头下方拍照", "tbx_BSubBTipPhoto"),
    ("lab_B_Feed_6", "Tray 下料",    "tbx_BTrayUnloadStep"),
    ("lab_B_Feed_7", "中转盘取料",   "tbx_BSubTempPlatePickStep"),
    ("lab_B_Feed_8", "成品盘还料",   "tbx_BProTrayPutStep"),
    ("lab_B_Feed_9", "B1 中转取料",  "tbx_AutoGetTempPlate"),
])

# ⑭ NG 盘下料流程（2026-12-28 新增：Logic_NGTrayFeedMainStep / NGTrayPutSubStep）
flow(2, "grp_NgPlate", "⑭ NG 盘下料流程（供盘 / 放料）", [
    ("lab_NgPlate_1", "NG盘 供盘流程", "tbx_NgPlateFeedStep"),
    ("lab_NgPlate_2", "NG盘 放料流程", "tbx_NgPlatePutStep"),
])

# ⑮⑯ 针头对针 / 清洗（2026-12-28 新增：每行 = 工位标签 + 步骤框 + 结果标签 + 结果框）
def needle_group(col, name, title, items):
    """items: [(label, stepBox, resBox)]"""
    rows = len(items)
    h = _rows_h(rows)
    x, y = _place(col, h)
    kids = []
    for i, (lt, sbn, rbn) in enumerate(items):
        by = BOX_Y0 + i * PITCH
        ly = by + 2
        ln = "lab_%s_%d" % (name.replace("grp_", ""), i + 1)
        rl = "lab_%s_R%d" % (name.replace("grp_", ""), i + 1)
        lab(ln, lt, 4, ly, LAB_W)
        tbx(sbn, 106, by, 150)
        lab(rl, "结果", 262, ly, 44)
        tbx_cn(rbn, 312, by, 90)
        kids += [ln, sbn, rl, rbn]
    gb(name, title, x, y, COL_W, h, 10 + len(STEP_GROUPS), kids)
    STEP_GROUPS.append(name)
    _layout_log.append((name, x, y, COL_W, h))

needle_group(2, "grp_NeedleAlign", "⑮ 针头对针步骤（对针页一键）", [
    ("A3 对针", "tbx_A3AlignStep", "tbx_A3AlignResult"),
    ("A6 对针", "tbx_A6AlignStep", "tbx_A6AlignResult"),
    ("B6 对针", "tbx_B6AlignStep", "tbx_B6AlignResult"),
])
needle_group(2, "grp_NeedleClean", "⑯ 针头清洗步骤（清洗页一键）", [
    ("A3 擦针", "tbx_A3CleanStep", "tbx_A3CleanResult"),
    ("A6 擦针", "tbx_A6CleanStep", "tbx_A6CleanResult"),
    ("B6 擦针", "tbx_B6CleanStep", "tbx_B6CleanResult"),
])

# ---------- 第 4 列：穴位状态 / 步骤值说明 / 工位耗时 ----------
# ⑰ A/B 盘穴位状态（原 ⑬⑭ 合并成一组：A 盘一行、B 盘一行）
x17, y17 = _place(3, 122)
kids17 = []
PP_BOX_W, PP_PITCH, PP_X0 = 44, 48, 40
lab("lab_Pocket_A", "A 盘", 4, 41, 34)
lab("lab_Pocket_B", "B 盘", 4, 91, 34)
kids17 = ["lab_Pocket_A", "lab_Pocket_B"]
for tag in ("A", "B"):
    pre = "tbx_%sPocket" % tag
    base = 23 if tag == "A" else 73
    for i in range(8):
        ln = "lab_%sPos%d" % (tag, i + 1)
        bn = "%s%d" % (pre, i + 1)
        px = PP_X0 + i * PP_PITCH
        lab_pos(ln, str(i + 1), px, base)
        tbx_pocket(bn, px, base + 15)
        kids17 += [ln, bn]
gb("grp_Pocket", "⑰ A / B 盘穴位状态（0=空位 · 1~8=最大工位 · !=NG）", x17, y17, COL_W, 122, 10 + len(STEP_GROUPS), kids17)
STEP_GROUPS.append("grp_Pocket")
_layout_log.append(("grp_Pocket", x17, y17, COL_W, 122))

# ⑱ 步骤值说明
LEGEND_LINES = [
    "颜色：绿 = 完成　黄 = 运行中　白 = 空闲　红 = 异常",
    "空闲(白)：StepWait / None",
    "完成(绿)：Done / HomeDone / StepDone / StepAllFull",
    "异常(红)：StepAllNgDone / StepPhotoNg / StepSingleDone",
    "　　　　　StepChekNGStep（检层无可用料盘）",
    "整机状态：WaitHome/Standby 白　Homing/AutoRun 黄　Arm 红",
    "对针 / 擦针结果：OK 绿　NG 红　运行中 / 超差 黄　— 白",
    "穴位值：0=空位　1~8=已完成的最大工位号　!=NG(红底)",
    "扫描周期单位 us；工位耗时单位 秒，每完成一拍刷新一次",
]
LEGEND = "\\r\\n".join(LEGEND_LINES)
x18, y18 = _place(3, 160)
create("lab_Legend", "System.Windows.Forms.Label")
block("lab_Legend", ["BackColor = System.Drawing.Color.White;",
                     'Font = new System.Drawing.Font("微软雅黑", 8.5F);',
                     "ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));",
                     "Location = %s;" % P(8, 22),
                     'Name = "lab_Legend";',
                     "Size = %s;" % S(418, 130),
                     "TabIndex = 250;",
                     "Text = %s;" % Q(LEGEND)])
gb("grp_Legend", "⑱ 步骤值说明", x18, y18, COL_W, 160, 10 + len(STEP_GROUPS), ["lab_Legend"])
STEP_GROUPS.append("grp_Legend")
_layout_log.append(("grp_Legend", x18, y18, COL_W, 160))

# ⑲ 工位耗时（dgv_Cost 原样搬，按新组尺寸改 Size / RowTemplate.Height / 字体）
COST_H = 336
x19, y19 = _place(3, COST_H)
gb("grp_Cost", "⑲ 工位耗时（秒）· 每完成一拍刷新", x19, y19, COL_W, COST_H, 10 + len(STEP_GROUPS), ["dgv_Cost"])
STEP_GROUPS.append("grp_Cost")
_layout_log.append(("grp_Cost", x19, y19, COL_W, COST_H))

CRE.append("            this.dgv_Cost = new System.Windows.Forms.DataGridView();")
FLD.append("        private System.Windows.Forms.DataGridView dgv_Cost;")
for c in ("Station", "Last", "Avg", "Max", "Min", "Count"):
    CRE.append("            this.col_Cost%s = new System.Windows.Forms.DataGridViewTextBoxColumn();" % c)
    FLD.append("        private System.Windows.Forms.DataGridViewTextBoxColumn col_Cost%s;" % c)
SUS.append("            this.grp_Cost.SuspendLayout();")
SUS.append("            ((System.ComponentModel.ISupportInitialize)(this.dgv_Cost)).BeginInit();")
RES.append("            this.grp_Cost.ResumeLayout(false);")
RES.append("            ((System.ComponentModel.ISupportInitialize)(this.dgv_Cost)).EndInit();")

DGVC = DGVC.replace('this.dgv_Cost.Font = new System.Drawing.Font("微软雅黑", 9F);',
                    'this.dgv_Cost.Font = new System.Drawing.Font("微软雅黑", 8.5F);')
DGVC = DGVC.replace("this.dgv_Cost.ColumnHeadersHeight = 32;",
                    "this.dgv_Cost.ColumnHeadersHeight = 30;")
DGVC = DGVC.replace("this.dgv_Cost.RowTemplate.Height = 26;",
                    "this.dgv_Cost.RowTemplate.Height = 22;")
DGVC = DGVC.replace("this.dgv_Cost.Size = new System.Drawing.Size(594, 377);",
                    "this.dgv_Cost.Size = new System.Drawing.Size(428, 308);")
assert "Size(428, 308)" in DGVC and "RowTemplate.Height = 22" in DGVC

# ================================================================================================
# 逻辑变量监控页：①~⑩ 组内容不变，右列下方补 ⑪⑫ 两组，二维码表改编号 ⑬
# 2026-12-28 二次调整：旧版左列排到 y=656（⑤A侧吸头组底 656）、二维码组 y=670~790，
#   而 panel_LogicVar 只有 1772x645 —— 逻辑变量页出现竖向滚动条、底部二维码表整块在屏幕外。
#   这里把每行从 26 压到 21、条目框高 24→20、组间间距 8→6、起始 y 38→34，
#   左列压到 503、右列 441，二维码组放 509~629，整页一屏放下不滚动。
# ================================================================================================
MEM_Y0, MEM_PITCH, MEM_BOX_H, MEM_PAD_B = 22, 20, 19, 5

def mem_flow(name, text, x, y, w, items, rows_used):
    kids = []
    for i, (ln, lt) in enumerate(items):
        c, r = i % 4, i // 4
        lab_mem(ln, lt, 8 + c * 212, MEM_Y0 + r * MEM_PITCH)
        kids.append(ln)
    h = MEM_Y0 + (rows_used - 1) * MEM_PITCH + MEM_BOX_H + MEM_PAD_B
    gb(name, text, x, y, w, h, 1000 + len(MEM_GROUPS), kids)
    MEM_GROUPS.append(name)

mem_flow("grp_MemSilo", "① 料仓供料（料盘：0=无 1=上盘 2=下盘）", 14, 34, 858, [
    ("lab_Mem_SiloArryCheckDone0", "外壳仓 分层检查完成"),
    ("lab_Mem_SiloArryCheckDone1", "镜头仓 分层检查完成"),
    ("lab_Mem_SiloArryCheckDone2", "B成品仓 分层检查完成"),
    ("lab_Mem_SiloArryCheckDone3", "B盖子仓 分层检查完成"),
    ("lab_Mem_LeftSiloFeedSignal", "左料仓 确认供料"),
    ("lab_Mem_RightSiloFeedSignal", "右料仓 确认供料"),
    ("lab_Mem_UpPlateHaveMat0", "外壳仓 上平台有料"),
    ("lab_Mem_UpPlateHaveMat1", "镜头仓 上平台有料"),
    ("lab_Mem_UpPlateHaveMat2", "B成品仓 上平台有料"),
    ("lab_Mem_UpPlateHaveMat3", "B盖子仓 上平台有料"),
    ("lab_Mem_UpPlateHaveWorkDone0", "外壳仓 上平台工作完成"),
    ("lab_Mem_UpPlateHaveWorkDone1", "镜头仓 上平台工作完成"),
    ("lab_Mem_UpPlateHaveWorkDone2", "B成品仓 上平台工作完成"),
    ("lab_Mem_UpPlateHaveWorkDone3", "B盖子仓 上平台工作完成"),
    ("lab_Mem_DownPlateHaveMat0", "外壳仓 下平台有料"),
    ("lab_Mem_DownPlateHaveMat1", "镜头仓 下平台有料"),
    ("lab_Mem_DownPlateHaveMat2", "B成品仓 下平台有料"),
    ("lab_Mem_DownPlateHaveMat3", "B盖子仓 下平台有料"),
    ("lab_Mem_DownPlateHaveWorkDone0", "外壳仓 下平台工作完成"),
    ("lab_Mem_DownPlateHaveWorkDone1", "镜头仓 下平台工作完成"),
    ("lab_Mem_DownPlateHaveWorkDone2", "B成品仓 下平台工作完成"),
    ("lab_Mem_DownPlateHaveWorkDone3", "B盖子仓 下平台工作完成"),
    ("lab_Mem_CruWorkingPlate0", "外壳仓 当前料盘"),
    ("lab_Mem_CruWorkingPlate1", "镜头仓 当前料盘"),
    ("lab_Mem_CruWorkingPlate2", "B成品仓 当前料盘"),
    ("lab_Mem_CruWorkingPlate3", "B盖子仓 当前料盘"),
    ("lab_Mem_CruWorkingWrokDone0", "外壳仓 料盘工作完成"),
    ("lab_Mem_CruWorkingWrokDone1", "镜头仓 料盘工作完成"),
    ("lab_Mem_CruWorkingWrokDone2", "B成品仓 料盘工作完成"),
    ("lab_Mem_CruWorkingWrokDone3", "B盖子仓 料盘工作完成"),
], 8)

mem_flow("grp_MemAPlate", "② A 转盘上料（这 8 项程序未赋值，恒为 0）", 14, 226, 858, [
    ("lab_Mem_CurPlateIsDown0", "外壳仓 当前为下平台"),
    ("lab_Mem_CurPlateIsDown1", "镜头仓 当前为下平台"),
    ("lab_Mem_CurPlateIsDown2", "B成品仓 当前为下平台"),
    ("lab_Mem_CurPlateIsDown3", "B盖子仓 当前为下平台"),
    ("lab_Mem_PlateFeedReadyOK0", "外壳仓 平台备料OK"),
    ("lab_Mem_PlateFeedReadyOK1", "镜头仓 平台备料OK"),
    ("lab_Mem_PlateFeedReadyOK2", "B成品仓 平台备料OK"),
    ("lab_Mem_PlateFeedReadyOK3", "B盖子仓 平台备料OK"),
], 2)

mem_flow("grp_MemAFeed", "③ 上料模块", 14, 298, 858, [
    ("lab_Mem_AFeedTipPutReady", "上料吸头 放料准备OK"),
    ("lab_Mem_AShellGapHaveMat", "上料夹爪 有料"),
    ("lab_Mem_AG2TipHaveMat", "上料G2吸头 有料"),
    ("lab_Mem_AG3TipHaveMat", "上料G3吸头 有料"),
], 1)

mem_flow("grp_MemA4", "④ A4 装珠子工位", 14, 350, 858, [
    ("lab_Mem_A4BallFeedDone", "A4 珠子 供料完成"),
    ("lab_Mem_A4BallFeedNGCont", "A4 珠子 连续NG计数"),
    ("lab_Mem_A4TipHaveBall", "A4 珠子吸嘴 有料(未赋值)"),
], 1)

mem_flow("grp_MemATip", "⑤ A 侧吸头物料状态（扫码 / 下方拍照）", 14, 402, 858, [
    ("lab_Mem_AAllTipScanDone", "A侧 扫码完成"),
    ("lab_Mem_ATipStatueArry0", "外壳吸头 状态"),
    ("lab_Mem_ATipStatueArry1", "G2吸头 状态"),
    ("lab_Mem_ATipStatueArry2", "G3吸头 状态"),
    ("lab_Mem_g_TrayScanRetry0", "外壳 扫码重试"),
    ("lab_Mem_g_TrayScanRetry1", "G2 扫码重试"),
    ("lab_Mem_g_TrayScanRetry2", "G3 扫码重试"),
    ("lab_Mem_g_TrayPhotoFail0", "外壳 拍照NG"),
    ("lab_Mem_g_TrayPhotoFail1", "G2 拍照NG"),
    ("lab_Mem_g_TrayPhotoFail2", "G3 拍照NG"),
    ("lab_Mem_g_TrayCode0", "外壳 码号"),
    ("lab_Mem_g_TrayCode1", "G2 码号"),
    ("lab_Mem_g_TrayCode2", "G3 码号"),
], 4)

mem_flow("grp_MemBUnload", "⑥ 下料模块（吸嘴 / 夹爪 / 二维码）", 884, 34, 858, [
    #===== 2026-12-28 修改：Memory.BFeedTipDone 字段已在 Signal_Memory.cs 注释掉，对应 label 一并删除；旧行保留在下面注释里 =====
    # ("lab_Mem_BFeedTipDone", "下料吸嘴 取放料完成"),
    ("lab_Mem_BFeedTipPutReady", "B侧底盖 已备在吸嘴"),
    ("lab_Mem_BG3TipHaveMat", "B侧Z1吸嘴 有G3"),
    ("lab_Mem_BUnloadGripHaveMat", "下料夹爪 有料"),
    ("lab_Mem_BLoadCapTipHaveMat", "盖子上料吸嘴 有料"),
    ("lab_Mem_BUnloadGripMatOK", "下料夹爪 成品OK"),
    ("lab_Mem_CodeSum", "二维码 计数"),
    ("lab_Mem_StringUnlodeLensCode", "下料二维码 字符串"),
], 2)

mem_flow("grp_MemG3", "⑦ 中转盘分配（0=A 1=B · 穴位 -1=未分配）", 884, 106, 858, [
    ("lab_Mem_G3FeedTip", "上料中转盘"),
    ("lab_Mem_G3UnFeedTip", "下料中转盘"),
    ("lab_Mem_G3AllocPocket", "分配穴位号"),
    ("lab_Mem_G3NeedUnfeed", "有成品待下料"),
], 1)

mem_flow("grp_MemB4", "⑧ B4 装珠子工位", 884, 158, 858, [
    ("lab_Mem_B4BallFeedDone", "B4 珠子 供料完成"),
    ("lab_Mem_B4BallFeedNGCont", "B4 珠子 连续NG计数"),
    ("lab_Mem_B4TipHaveBall", "B4 珠子吸嘴 有料(未赋值)"),
], 1)

mem_flow("grp_MemTpl", "⑨ 当前取放料的中转盘（0=A 1=B）", 884, 210, 858, [
    ("lab_Mem_CurPutTemplate", "当前放料中转盘"),
    ("lab_Mem_CurPickTemplate", "当前取料中转盘"),
], 1)

mem_flow("grp_MemBTip", "⑩ B 侧吸头物料状态（扫码 / 下方拍照）", 884, 262, 858, [
    ("lab_Mem_BAllTipScanDone", "B侧 扫码完成"),
    ("lab_Mem_BTipStatueArry0", "G3吸头 状态"),
    ("lab_Mem_BTipStatueArry1", "成品夹爪 状态"),
    ("lab_Mem_BTipStatueArry2", "底盖吸头 状态"),
    ("lab_Mem_g_BTrayPhotoFail0", "G3 拍照NG"),
    ("lab_Mem_g_BTrayPhotoFail1", "成品 拍照NG"),
    ("lab_Mem_g_BTrayPhotoFail2", "底盖 拍照NG"),
], 2)

# ⑪ NG 盘下料（2026-12-28 新增：旧页漏掉的 3 个 Memory 字段）
mem_flow("grp_MemNgTray", "⑪ NG 盘下料（B 侧 NG 成品盘）", 884, 334, 858, [
    ("lab_Mem_NGTrayFeedSignal", "NG盘 确认供料"),
    ("lab_Mem_NgTrayHaveTray", "NG盘 有盘"),
    ("lab_Mem_NgTrayWorkDone", "NG盘 工作完成"),
], 1)

# ⑫ 单料供料 / 测高屏蔽（2026-12-28 新增）
mem_flow("grp_MemSingle", "⑫ 单料供料 / 穴测高屏蔽", 884, 386, 858, [
    ("lab_Mem_SingleMatFeedDone", "单料 送料完成"),
    ("lab_Mem_SingleMatFeedHoleNum", "单料 供料穴位号"),
    ("lab_Mem_CurSingleMatFeedCount", "单料 当前供料计数"),
    ("lab_Mem_TempMeasureHeigh", "穴位测高 屏蔽中"),
], 1)

# ⑬ 转盘二维码（dgv_TrayQr 原样搬）
gb("grp_TrayQr", "⑬ 转盘二维码绑定【A1~A8 / B1~B8】", 14, 514, 1728, 120, 1100, ["dgv_TrayQr"])
MEM_GROUPS.append("grp_TrayQr")
CRE.append("            this.dgv_TrayQr = new System.Windows.Forms.DataGridView();")
FLD.append("        private System.Windows.Forms.DataGridView dgv_TrayQr;")
for c in ("Plate", "1", "2", "3", "4", "5", "6", "7", "8"):
    CRE.append("            this.col_Qr_%s = new System.Windows.Forms.DataGridViewTextBoxColumn();" % c)
    FLD.append("        private System.Windows.Forms.DataGridViewTextBoxColumn col_Qr_%s;" % c)
SUS.append("            this.grp_TrayQr.SuspendLayout();")
SUS.append("            ((System.ComponentModel.ISupportInitialize)(this.dgv_TrayQr)).BeginInit();")
RES.append("            this.grp_TrayQr.ResumeLayout(false);")
RES.append("            ((System.ComponentModel.ISupportInitialize)(this.dgv_TrayQr)).EndInit();")

# ================================================================================================
# 容器：TabControl / TabPage / Panel
# ================================================================================================
def panel(name, x, y, w, h, tab, kids, dock=False):
    create(name, "System.Windows.Forms.Panel")
    SUS.append("            this.%s.SuspendLayout();" % name)
    RES.append("            this.%s.ResumeLayout(false);" % name)
    p = ["AutoScroll = true;", "BackColor = System.Drawing.Color.LightSteelBlue;"]
    p += ["Controls.Add(this.%s);" % k for k in kids]
    if dock:
        p.append("Dock = System.Windows.Forms.DockStyle.Fill;")
    p += ["Location = %s;" % P(x, y), 'Name = "%s";' % name,
          "Size = %s;" % S(w, h), "TabIndex = %d;" % tab]
    block(name, p)

def tabpage(name, text, tab, kids, panelname):
    create(name, "System.Windows.Forms.TabPage")
    SUS.append("            this.%s.SuspendLayout();" % name)
    RES.append("            this.%s.ResumeLayout(false);" % name)
    block(name, ["BackColor = System.Drawing.Color.LightSteelBlue;",
                 "Controls.Add(this.%s);" % panelname,
                 "Location = new System.Drawing.Point(4, 38);",
                 'Name = "%s";' % name,
                 "Padding = new System.Windows.Forms.Padding(3);",
                 "Size = new System.Drawing.Size(1778, 651);",
                 "TabIndex = %d;" % tab,
                 "Text = %s;" % Q(text),
                 "UseVisualStyleBackColor = false;"])

create("tabControl_Main", "System.Windows.Forms.TabControl")
SUS.insert(0, "            this.tabControl_Main.SuspendLayout();")
RES.insert(0, "            this.tabControl_Main.ResumeLayout(false);")

create("lab_LogicVarTip", "System.Windows.Forms.Label")
block("lab_LogicVarTip", ["BackColor = System.Drawing.Color.Transparent;",
                          "Dock = System.Windows.Forms.DockStyle.Top;",
                          'Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);',
                          "ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));",
                          "Location = new System.Drawing.Point(0, 0);",
                          'Name = "lab_LogicVarTip";',
                          "Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);",
                          "Size = new System.Drawing.Size(1751, 32);",
                          "TabIndex = 0;",
                          "Text = %s;" % Q("逻辑变量监控：绿 = 有信号(1)　黄 = 无信号(0)　白 = 计数器 / 字符串　｜　共 88 项，取自 Memory（Signal_Memory.cs）"),
                          "TextAlign = System.Drawing.ContentAlignment.MiddleLeft;"])

panel("panel_Root", 3, 3, 1772, 645, 0, list(STEP_GROUPS), dock=True)
panel("panel_LogicVar", 3, 3, 1772, 645, 0, ["lab_LogicVarTip"] + list(MEM_GROUPS), dock=True)

tabpage("tabPage_StepMonitor", "步骤监控", 0, STEP_GROUPS, "panel_Root")
tabpage("tabPage_LogicVar", "逻辑变量监控", 1, MEM_GROUPS, "panel_LogicVar")

block("tabControl_Main", ["Controls.Add(this.tabPage_StepMonitor);",
                          "Controls.Add(this.tabPage_LogicVar);",
                          "Dock = System.Windows.Forms.DockStyle.Fill;",
                          'Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);',
                          "ItemSize = new System.Drawing.Size(160, 34);",
                          "Location = new System.Drawing.Point(0, 0);",
                          'Name = "tabControl_Main";',
                          "Padding = new System.Drawing.Point(8, 4);",
                          "SelectedIndex = 0;",
                          "Size = new System.Drawing.Size(1786, 693);",
                          "SizeMode = System.Windows.Forms.TabSizeMode.Fixed;",
                          "TabIndex = 0;"])

HEAD = u"""
namespace AttachMachine
{
    partial class Form_Auto_Signal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
"""

TAIL_TMPL = u"""            // 
            // Form_Auto_Signal
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.LightSteelBlue;
            this.ClientSize = new System.Drawing.Size(1786, 693);
            this.Controls.Add(this.tabControl_Main);
            this.DoubleBuffered = true;
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_Auto_Signal";
            this.Text = "运行步骤";
{res}
            this.ResumeLayout(false);

        }}

        #endregion

{fields}
    }}
}}
"""

out = HEAD
out += "\n".join(CRE) + "\n"
out += "\n".join(SUS) + "\n"
out += "\n".join(BLK) + "\n"
out += DGVC
out += DGVR
out += TAIL_TMPL.format(res="\n".join(RES), fields="\n".join(FLD))
out = out.replace("\r\n", "\n").replace("\n", "\r\n")
io.open(OUT, "w", encoding="utf-8-sig", newline="").write(out)
print("written:", OUT, len(out), "chars,", out.count("\r\n"), "lines; controls:", len(FLD), "step groups:", len(STEP_GROUPS), "mem groups:", len(MEM_GROUPS))
print("step col bottoms:", _cur)
for n, x, y, w, h in _layout_log:
    print("  %-18s x=%4d y=%3d w=%3d h=%3d  bottom=%3d right=%4d" % (n, x, y, w, h, y + h, x + w))
