# -*- coding: utf-8 -*-
"""
2026-12-11 生成 Form_Auto_Signal.Designer.cs
按"程序现有的自动流程（MainProcess.AutoRun.cs 的调用顺序）+ 现有 Memory 变量"重排整页：
  · 步骤监控：删除/搬运冗余项，补齐 料仓上下料板并行、A侧上料、A侧扫码、B侧料盘、B侧扫码
  · 逻辑变量监控：删掉 2 个 Already-removed 的 Memory 字段标签，补 A/B 侧吸头物料状态 20 项
dgv_Cost / dgv_TrayQr 两块属性原样从旧文件搬过来（不重写，避免丢样式）。
"""
import io, re, sys

BAK = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine12110800\Temp\signal_bak\Form_Auto_Signal.Designer.cs.bak_20261211"
OUT = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine12110800\MainCode\01—FormAutoRun\Form_Auto_Signal.Designer.cs"

old = io.open(BAK, encoding="utf-8-sig", newline="").read().replace("\r\n", "\n")

def grab(start_mark, end_mark):
    i = old.index(start_mark)
    j = old.index(end_mark, i)
    return old[i:j]

# dgv 两块原样搬运
DGVC = grab("            // dgv_Cost\n", "            // grp_TrayQr\n")
DGVC = DGVC[:DGVC.rindex("            // \n")] if DGVC.rstrip().endswith("//") else DGVC
DGVC = DGVC.rstrip("\n") + "\n"
DGVR = grab("            // dgv_TrayQr\n", "            // Form_Auto_Signal\n")
DGVR = DGVR.rstrip("\n") + "\n"

CRE, SUS, RES, BLK, FLD = [], [], [], [], []

def P(x, y): return "new System.Drawing.Point(%d, %d)" % (x, y)
def S(w, h): return "new System.Drawing.Size(%d, %d)" % (w, h)
def Q(s): return '"%s"' % s

def create(name, t, arr=False):
    if arr:
        CRE.append("            this.%s = new %s();" % (name, t))
    else:
        CRE.append("            this.%s = new %s();" % (name, t))
    FLD.append("        private %s %s;" % (t, name))

def block(name, props):
    BLK.append("            // ")
    BLK.append("            // %s" % name)
    BLK.append("            // ")
    for p in props:
        BLK.append("            this.%s.%s" % (name, p))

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

_idx = [100]
def ti():
    _idx[0] += 1
    return _idx[0]

def lab(name, text, x, y, w=96, h=20):
    create(name, "System.Windows.Forms.Label")
    block(name, ["BackColor = System.Drawing.Color.White;",
                 'Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);',
                 "ForeColor = System.Drawing.Color.Black;",
                 "Location = %s;" % P(x, y),
                 'Name = "%s";' % name,
                 "Size = %s;" % S(w, h),
                 "TabIndex = %d;" % ti(),
                 "Text = %s;" % Q(text),
                 "TextAlign = System.Drawing.ContentAlignment.MiddleRight;"])

def tbx(name, x, y, w=177, h=25):
    create(name, "System.Windows.Forms.TextBox")
    block(name, ["BackColor = System.Drawing.Color.White;",
                 'Font = new System.Drawing.Font("Times New Roman", 9F);',
                 "ForeColor = System.Drawing.Color.Black;",
                 "Location = %s;" % P(x, y),
                 'Name = "%s";' % name,
                 "ReadOnly = true;",
                 "Size = %s;" % S(w, h),
                 "TabIndex = %d;" % ti(),
                 'Text = "None";',
                 "TextAlign = System.Windows.Forms.HorizontalAlignment.Center;"])

def lab_pos(name, text, x, y):
    create(name, "System.Windows.Forms.Label")
    block(name, ["BackColor = System.Drawing.Color.White;",
                 'Font = new System.Drawing.Font("微软雅黑", 8F, System.Drawing.FontStyle.Bold);',
                 "ForeColor = System.Drawing.Color.DimGray;",
                 "Location = %s;" % P(x, y),
                 'Name = "%s";' % name,
                 "Size = %s;" % S(32, 16),
                 "TabIndex = %d;" % ti(),
                 "Text = %s;" % Q(text),
                 "TextAlign = System.Drawing.ContentAlignment.MiddleCenter;"])

def tbx_pocket(name, x, y):
    create(name, "System.Windows.Forms.TextBox")
    block(name, ["BackColor = System.Drawing.Color.White;",
                 'Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold);',
                 "ForeColor = System.Drawing.Color.Black;",
                 "Location = %s;" % P(x, y),
                 'Name = "%s";' % name,
                 "ReadOnly = true;",
                 "Size = %s;" % S(32, 27),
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
                 "Size = %s;" % S(208, 24),
                 "TabIndex = %d;" % ti(),
                 "Text = %s;" % Q(text),
                 "TextAlign = System.Drawing.ContentAlignment.MiddleLeft;"])

# ================================================================================================
# 一、步骤监控页控件
# ================================================================================================
STEP_GROUPS = []        # (grpName, text, x, y, w, h, [ (labName, labText, boxName) ... ], cols)
MEM_GROUPS = []

def flow(name, text, x, y, w, h, items, cols=1):
    """items: [(labName, labText, boxName)]；cols=2 时按行优先排两列"""
    kids = []
    for i, (ln, lt, bn) in enumerate(items):
        if cols == 2:
            c, r = i % 2, i // 2
            lx, bx = (8, 108) if c == 0 else (310, 410)
        else:
            r = i
            lx, bx = 8, 108
        ly, by = 28 + r * 30, 27 + r * 30
        lab(ln, lt, lx, ly)
        tbx(bn, bx, by)
        kids += [ln, bn]
    gb(name, text, x, y, w, h, 10 + len(STEP_GROUPS), kids)
    STEP_GROUPS.append(name)

# ---------- ① 整机总流程 ----------
flow("grp_Total", "① 整机总流程", 24, 3, 623, 120, [
    ("lab_Total_2", "节拍任务分配", "tbx_TaktStep"),
    ("lab_Total_1", "回零总流程",   "tbx_HomeMainStep"),
    ("lab_Total_3", "A→B 交接",     "tbxAtoBFeedStep"),
    ("lab_Total_4", "整机运行状态", "tbx_MachineRunStep"),
], cols=2)

# ---------- ② 料仓供料 / 检层 ----------
flow("grp_Silo", "② 料仓 1~4 · 供料主流程 / 检层", 24, 129, 623, 156, [
    ("lab_Silo_1", "料仓1 主流程", "tbx_Silo1Step"),
    ("lab_Silo_2", "料仓1 检层",   "tbx_Silo1Check"),
    ("lab_Silo_3", "料仓2 主流程", "tbx_Silo2Step"),
    ("lab_Silo_4", "料仓2 检层",   "tbx_Silo2Check"),
    ("lab_Silo_5", "料仓3 主流程", "tbx_Silo3Step"),
    ("lab_Silo_6", "料仓3 检层",   "tbx_Silo3Check"),
    ("lab_Silo_7", "料仓4 主流程", "tbx_Silo4Step"),
    ("lab_Silo_8", "料仓4 检层",   "tbx_Silo4Check"),
], cols=2)

# ---------- ③ 托盘上料 / 下料 ----------
flow("grp_Tray", "③ 料仓 1~4 · 托盘上料 / 下料", 24, 291, 623, 156, [
    ("lab_Tray_1", "料仓1 上料", "tbx_Tray1Load"),
    ("lab_Tray_5", "料仓1 下料", "tbx_Tray1UnLoad"),
    ("lab_Tray_2", "料仓2 上料", "tbx_Tray2Load"),
    ("lab_Tray_6", "料仓2 下料", "tbx_Tray2UnLoad"),
    ("lab_Tray_3", "料仓3 上料", "tbx_Tray3Load"),
    ("lab_Tray_7", "料仓3 下料", "tbx_Tray3UnLoad"),
    ("lab_Tray_4", "料仓4 上料", "tbx_Tray4Load"),
    ("lab_Tray_8", "料仓4 下料", "tbx_Tray4UnLoad"),
], cols=2)

# ---------- ④ 上下料板并行 ----------
flow("grp_SiloWork", "④ 料仓 1~4 · 上下料板并行流程", 24, 453, 623, 96, [
    ("lab_SiloWork_1", "料仓1 上下料板", "tbx_SiloWork1"),
    ("lab_SiloWork_2", "料仓2 上下料板", "tbx_SiloWork2"),
    ("lab_SiloWork_3", "料仓3 上下料板", "tbx_SiloWork3"),
    ("lab_SiloWork_4", "料仓4 上下料板", "tbx_SiloWork4"),
], cols=2)

# ---------- ⑤ A 转盘回零 ----------
flow("grp_A_Home", "⑤ A 转盘 · 工位回零", 24, 555, 300, 210, [
    ("lab_A_Home_1", "A1 回零",  "tbx_A1Home"),
    ("lab_A_Home_2", "A3 回零",  "tbx_A3Home"),
    ("lab_A_Home_3", "A4 回零",  "tbx_A4Home"),
    ("lab_A_Home_4", "A5 回零",  "tbx_A5Home"),
    ("lab_A_Home_5", "A6 回零",  "tbx_A6Home"),
    ("lab_A_Home_6", "A→B 回零", "tbxAtoBHome"),
])

# ---------- ⑥ B 转盘回零（补 B4 回零） ----------
flow("grp_B_Home", "⑥ B 转盘 · 工位回零", 347, 555, 300, 270, [
    ("lab_B_Home_1", "B1 回零", "tbx_B1Home"),
    ("lab_B_Home_2", "B2 回零", "tbx_B2Home"),
    ("lab_B_Home_3", "B3 回零", "tbx_B3Home"),
    ("lab_B_Home_4", "B4 回零", "tbx_B4Home"),
    ("lab_B_Home_5", "B5 回零", "tbx_B5Home"),
    ("lab_B_Home_6", "B6 回零", "tbx_B6Home"),
    ("lab_B_Home_7", "B7 回零", "tbx_B7Home"),
    ("lab_B_Home_8", "B8 回零", "tbx_B8Home"),
])

# ---------- ⑦ A 转盘自动 ----------
flow("grp_A_Auto", "⑦ A 转盘 · 自动步骤", 682, 3, 300, 210, [
    ("lab_A_Auto_1", "A1 上料", "tbx_A1LoadStep"),
    ("lab_A_Auto_2", "A3 涂胶", "tbx_A3GlueStep"),
    ("lab_A_Auto_3", "A4 装珠", "tbx_A4BallStep"),
    ("lab_A_Auto_4", "A4 供珠", "tbx_A4FeedBallStep"),
    ("lab_A_Auto_5", "A5 组装", "tbx_A5LensStep"),
    ("lab_A_Auto_6", "A6 涂脂", "tbx_A6GreaseStep"),
])

# ---------- ⑧ A 侧上料 ----------
flow("grp_A_Feed", "⑧ A 侧上料 · 主流程 / 子流程", 682, 219, 300, 156, [
    ("lab_A_Feed_1", "供料主流程",   "tbx_ATrayPickMainStep"),
    ("lab_A_Feed_2", "Tray 拍照",   "tbx_ASubATrayPhoto"),
    ("lab_A_Feed_3", "Tray 取料",   "tbx_ASubATrayPick"),
    ("lab_A_Feed_4", "吸头下方拍照", "tbx_ASubATipPhoto"),
])

# ---------- ⑨ A 侧吸头扫码 ----------
flow("grp_A_Scan", "⑨ A 侧吸头扫码 · 主 / 子 / 抛料", 682, 381, 300, 120, [
    ("lab_A_Scan_1", "扫码主流程", "tbx_ATipScanMainStep"),
    ("lab_A_Scan_2", "扫码子流程", "tbx_ATipScanSubStep"),
    ("lab_A_Scan_3", "抛料子流程", "tbx_ATipThrowSubStep"),
])

# ---------- ⑩ B 转盘自动 ----------
flow("grp_B_Auto", "⑪ B 转盘 · 自动步骤", 988, 3, 300, 270, [
    ("lab_B_Auto_1", "B1 上下料", "tbx_B1LoadUnloadStep"),
    ("lab_B_Auto_2", "B2 翻转",   "tbx_B2FlipStep"),
    ("lab_B_Auto_3", "B4 装珠",   "tbx_B4BallStep"),
    ("lab_B_Auto_4", "B4 供珠",   "tbx_B4FeedBallStep"),
    ("lab_B_Auto_5", "B5 组装",   "tbx_B5AssemblyStep"),
    ("lab_B_Auto_6", "B6 涂脂",   "tbx_B6GreaseStep"),
    ("lab_B_Auto_7", "B7 固化",   "tbx_B7BakingStep"),
    ("lab_B_Auto_8", "B8 翻转",   "tbx_B8FlipStep"),
])

# ---------- ⑪ B 侧料盘 ----------
flow("grp_B_Feed", "⑫ B 侧料盘 · 主流程 / 子流程", 988, 279, 300, 300, [
    ("lab_B_Feed_1", "上下料主流程", "tbx_BTrayStep"),
    ("lab_B_Feed_2", "底盖盘取料",   "tbx_BCapTrayPickStep"),
    ("lab_B_Feed_3", "Tray 拍照",   "tbx_BSubBTrayPhoto"),
    ("lab_B_Feed_4", "底盖取料",     "tbx_BSubBCapTrayPick"),
    ("lab_B_Feed_5", "吸头下方拍照", "tbx_BSubBTipPhoto"),
    ("lab_B_Feed_6", "Tray 下料",   "tbx_BTrayUnloadStep"),
    ("lab_B_Feed_7", "中转盘取料",   "tbx_BSubTempPlatePickStep"),
    ("lab_B_Feed_8", "成品盘还料",   "tbx_BProTrayPutStep"),
    ("lab_B_Feed_9", "B1 中转取料",  "tbx_AutoGetTempPlate"),
])

# ---------- ⑫ B 侧吸头扫码 ----------
flow("grp_B_Scan", "⑩ B 侧吸头扫码 · 主 / 子", 682, 507, 300, 120, [
    ("lab_B_Scan_1", "扫码主流程", "tbx_BTipScanMainStep"),
    ("lab_B_Scan_2", "夹爪扫码",   "tbx_BSubBProScan"),
    ("lab_B_Scan_3", "G3 扫码",    "tbx_BSubG3ProScan"),
])

# ---------- ⑬⑭ 穴位状态 ----------
for tag, pre, txt in (("A", "tbx_APocket", "⑬ A 盘穴位状态（1~8 号工位）"),
                      ("B", "tbx_BPocket", "⑭ B 盘穴位状态（1~8 号工位）")):
    kids = []
    for i in range(8):
        ln, bn = "lab_%sPos%d" % (tag, i + 1), "%s%d" % (pre, i + 1)
        lab_pos(ln, str(i + 1), 10 + i * 35, 28)
        tbx_pocket(bn, 10 + i * 35, 48)
        kids += [ln, bn]
    gb("grp_%sPocket" % tag, txt, 1474, 12 if tag == "A" else 110, 300, 88, 30, kids)

# ---------- ⑮ 扫描周期 ----------
lab("lab_Scan_1", "当前扫描周期 (Us)", 8, 28, 128)
tbx("txt_当前扫描周期", 140, 27, 148)
lab("lab_Scan_2", "最大扫描周期 (Us)", 8, 58, 128)
tbx("txt_最大扫描周期", 140, 57, 148)
gb("grp_Scan", "⑮ 扫描周期", 1474, 208, 300, 88, 40,
   ["lab_Scan_1", "txt_当前扫描周期", "lab_Scan_2", "txt_最大扫描周期"])

# ---------- ⑯ 步骤值说明 ----------
create("lab_Legend", "System.Windows.Forms.Label")
block("lab_Legend", ["BackColor = System.Drawing.Color.White;",
                     'Font = new System.Drawing.Font("微软雅黑", 9F);',
                     "ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));",
                     "Location = %s;" % P(14, 30),
                     'Name = "lab_Legend";',
                     "Size = %s;" % S(272, 205),
                     "TabIndex = 250;",
                     "Text = %s;" % Q(
                         "空闲等待：StepWait / None" + "\\r\\n" +
                         "正在执行：Step0 ~ StepN" + "\\r\\n" +
                         "流程完成：Done / StepDone / HomeDone / StepAllFull" + "\\r\\n" +
                         "异常结束：StepAllNgDone / StepPhotoNg（红）" + "\\r\\n" +
                         "整机状态：WaitHome / Standby 白，Homing / AutoRun 黄，Arm 红" + "\\r\\n" +
                         "\\r\\n" +
                         "穴位状态值（Status）：" + "\\r\\n" +
                         "    0      = 空位，无产品" + "\\r\\n" +
                         "    1 ~ 8  = 已完成的最大工位号" + "\\r\\n" +
                         "    带 !    = 该穴位 NG（红底）" + "\\r\\n" +
                         "\\r\\n" +
                         "颜色：绿色=完成  黄色=运行中  白色=空闲")])
gb("grp_Legend", "⑯ 步骤值说明", 1474, 306, 300, 245, 50, ["lab_Legend"])

# ---------- ⑰ 工位耗时（dgv 原样搬） ----------
gb("grp_Cost", "⑰ 工位耗时（秒）· 每完成一拍刷新", 682, 633, 600, 405, 60, ["dgv_Cost"])
CRE.append("            this.dgv_Cost = new System.Windows.Forms.DataGridView();")
FLD.append("        private System.Windows.Forms.DataGridView dgv_Cost;")
for c in ("Station", "Last", "Avg", "Max", "Min", "Count"):
    CRE.append("            this.col_Cost%s = new System.Windows.Forms.DataGridViewTextBoxColumn();" % c)
    FLD.append("        private System.Windows.Forms.DataGridViewTextBoxColumn col_Cost%s;" % c)
SUS.append("            this.grp_Cost.SuspendLayout();")
SUS.append("            ((System.ComponentModel.ISupportInitialize)(this.dgv_Cost)).BeginInit();")
RES.append("            this.grp_Cost.ResumeLayout(false);")
RES.append("            ((System.ComponentModel.ISupportInitialize)(this.dgv_Cost)).EndInit();")

# ================================================================================================
# 二、逻辑变量监控页控件
# ================================================================================================
def mem_flow(name, text, x, y, w, items, rows_used):
    """items: [(labName, labText)]，4 列 × N 行，行优先"""
    kids = []
    for i, (ln, lt) in enumerate(items):
        c, r = i % 4, i // 4
        lab_mem(ln, lt, 8 + c * 212, 28 + r * 26)
        kids.append(ln)
    h = 28 + (rows_used - 1) * 26 + 24 + 8
    gb(name, text, x, y, w, h, 1000 + len(MEM_GROUPS), kids)
    MEM_GROUPS.append(name)

mem_flow("grp_MemSilo", "① 料仓供料（料盘：0=无 1=上盘 2=下盘）", 14, 38, 858, [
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

mem_flow("grp_MemAPlate", "② A 转盘上料（这 8 项程序未赋值，恒为 0）", 14, 288, 858, [
    ("lab_Mem_CurPlateIsDown0", "外壳仓 当前为下平台"),
    ("lab_Mem_CurPlateIsDown1", "镜头仓 当前为下平台"),
    ("lab_Mem_CurPlateIsDown2", "B成品仓 当前为下平台"),
    ("lab_Mem_CurPlateIsDown3", "B盖子仓 当前为下平台"),
    ("lab_Mem_PlateFeedReadyOK0", "外壳仓 平台备料OK"),
    ("lab_Mem_PlateFeedReadyOK1", "镜头仓 平台备料OK"),
    ("lab_Mem_PlateFeedReadyOK2", "B成品仓 平台备料OK"),
    ("lab_Mem_PlateFeedReadyOK3", "B盖子仓 平台备料OK"),
], 2)

mem_flow("grp_MemAFeed", "③ 上料模块", 14, 382, 858, [
    ("lab_Mem_AFeedTipPutReady", "上料吸头 放料准备OK"),
    ("lab_Mem_AShellGapHaveMat", "上料夹爪 有料"),
    ("lab_Mem_AG2TipHaveMat", "上料G2吸头 有料"),
    ("lab_Mem_AG3TipHaveMat", "上料G3吸头 有料"),
], 1)

mem_flow("grp_MemA4", "④ A4 装珠子工位", 14, 450, 858, [
    ("lab_Mem_A4BallFeedDone", "A4 珠子 供料完成"),
    ("lab_Mem_A4BallFeedNGCont", "A4 珠子 连续NG计数"),
    ("lab_Mem_A4TipHaveBall", "A4 珠子吸嘴 有料(未赋值)"),
], 1)

mem_flow("grp_MemATip", "⑤ A 侧吸头物料状态（扫码 / 下方拍照）", 14, 518, 858, [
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

mem_flow("grp_MemBUnload", "⑥ 下料模块（吸嘴 / 夹爪 / 二维码）", 884, 38, 858, [
    ("lab_Mem_BFeedTipDone", "下料吸嘴 取放料完成"),
    ("lab_Mem_BFeedTipPutReady", "B侧底盖 已备在吸嘴"),
    ("lab_Mem_BG3TipHaveMat", "B侧Z1吸嘴 有G3"),
    ("lab_Mem_BUnloadGripHaveMat", "下料夹爪 有料"),
    ("lab_Mem_BLoadCapTipHaveMat", "盖子上料吸嘴 有料"),
    ("lab_Mem_BUnloadGripMatOK", "下料夹爪 成品OK"),
    ("lab_Mem_CodeSum", "二维码 计数"),
    ("lab_Mem_StringUnlodeLensCode", "下料二维码 字符串"),
], 2)

mem_flow("grp_MemG3", "⑦ 中转盘分配（0=A 1=B · 穴位 -1=未分配）", 884, 134, 858, [
    ("lab_Mem_G3FeedTip", "上料中转盘"),
    ("lab_Mem_G3UnFeedTip", "下料中转盘"),
    ("lab_Mem_G3AllocPocket", "分配穴位号"),
    ("lab_Mem_G3NeedUnfeed", "有成品待下料"),
], 1)

mem_flow("grp_MemB4", "⑧ B4 装珠子工位", 884, 202, 858, [
    ("lab_Mem_B4BallFeedDone", "B4 珠子 供料完成"),
    ("lab_Mem_B4BallFeedNGCont", "B4 珠子 连续NG计数"),
    ("lab_Mem_B4TipHaveBall", "B4 珠子吸嘴 有料(未赋值)"),
], 1)

mem_flow("grp_MemTpl", "⑨ 当前取放料的中转盘（0=A 1=B）", 884, 270, 858, [
    ("lab_Mem_CurPutTemplate", "当前放料中转盘"),
    ("lab_Mem_CurPickTemplate", "当前取料中转盘"),
], 1)

mem_flow("grp_MemBTip", "⑩ B 侧吸头物料状态（扫码 / 下方拍照）", 884, 338, 858, [
    ("lab_Mem_BAllTipScanDone", "B侧 扫码完成"),
    ("lab_Mem_BTipStatueArry0", "G3吸头 状态"),
    ("lab_Mem_BTipStatueArry1", "成品夹爪 状态"),
    ("lab_Mem_BTipStatueArry2", "底盖吸头 状态"),
    ("lab_Mem_g_BTrayPhotoFail0", "G3 拍照NG"),
    ("lab_Mem_g_BTrayPhotoFail1", "成品 拍照NG"),
    ("lab_Mem_g_BTrayPhotoFail2", "底盖 拍照NG"),
], 2)

# ---------- ⑪ 转盘二维码（dgv 原样搬） ----------
gb("grp_TrayQr", "⑪ 转盘二维码绑定【A1~A8 / B1~B8】", 14, 670, 1728, 120, 1100, ["dgv_TrayQr"])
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
# 三、容器：TabControl / TabPage / Panel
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

# 先建 tabControl（创建顺序在最后插入，但属性块放最前）
create("tabControl_Main", "System.Windows.Forms.TabControl")
SUS.insert(0, "            this.tabControl_Main.SuspendLayout();")
RES.insert(0, "            this.tabControl_Main.ResumeLayout(false);")

step_kids = ["grp_Total", "grp_Silo", "grp_Tray", "grp_SiloWork",
             "grp_A_Home", "grp_B_Home", "grp_A_Auto", "grp_A_Feed", "grp_A_Scan",
             "grp_B_Scan", "grp_B_Auto", "grp_B_Feed",
             "grp_APocket", "grp_BPocket", "grp_Scan", "grp_Legend", "grp_Cost"]
mem_kids = ["lab_LogicVarTip"] + list(MEM_GROUPS) + ["grp_TrayQr"]

create("lab_LogicVarTip", "System.Windows.Forms.Label")
block("lab_LogicVarTip", ["BackColor = System.Drawing.Color.Transparent;",
                          "Dock = System.Windows.Forms.DockStyle.Top;",
                          'Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);',
                          "ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));",
                          "Location = new System.Drawing.Point(0, 0);",
                          'Name = "lab_LogicVarTip";',
                          "Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);",
                          "Size = new System.Drawing.Size(1772, 32);",
                          "TabIndex = 0;",
                          "Text = %s;" % Q("逻辑变量监控：绿 = 有信号(1)　黄 = 无信号(0)　白 = 计数器 / 字符串　｜　共 82 项，取自 Memory（Signal_Memory.cs）"),
                          "TextAlign = System.Drawing.ContentAlignment.MiddleLeft;"])

panel("panel_Root", 0, 0, 1786, 693, 0, step_kids, dock=True)
panel("panel_LogicVar", 3, 3, 1772, 645, 0, mem_kids, dock=True)

tabpage("tabPage_StepMonitor", "步骤监控", 0, step_kids, "panel_Root")
tabpage("tabPage_LogicVar", "逻辑变量监控", 1, mem_kids, "panel_LogicVar")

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

# ================================================================================================
# 四、拼装文件
# ================================================================================================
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
out += DGVC + "\n"
out += DGVR + "\n"
out += TAIL_TMPL.format(res="\n".join(RES), fields="\n".join(FLD))
out = out.replace("\n", "\r\n")

io.open(OUT, "w", encoding="utf-8-sig", newline="").write(out)
print("written:", OUT, len(out), "chars")
print("controls:", len(FLD))
