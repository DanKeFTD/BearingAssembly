# -*- coding: utf-8 -*-
"""2026-12-24 重排「针头清洗参数」版面（替换 gen_clean_designer.py 的三页签三份复制）。

改动点：
  1. 一份控件版面，三个工位共用（顶部 3 个按钮 A3/A6/B6 切换，Form 里切换后 page.Bind()）；
     不再有 _A3/_A6/_B6 后缀后缀控件 / tabControl_Clean。
  2. 全部功能保留：位置参数(4 行) + 工艺参数(7 项 + 4 勾选 + 保存/重新加载/刷新)
     + 一键清洗/中止/复位状态 + 当前步骤/擦洗信号/耗时/上次结果/消息
     + 实时状态(轴坐标/灯/说明) + 轴操作窗 + 擦洗气缸窗 + 右侧说明。
  3. 「流程步骤条」严格按 MainProcess.Logic_NeedleClean 的步骤号一格一步
     （lblFlow0..lblFlow15、lblFlow20、lblFlow50、lblFlow51 共 19 格，5 列 × 4 行），
     格名取 NeedleClean_Define.cs 枚举原话；高亮由 NeedleCleanPage.RefreshFlowBar() 刷，
     配色同自动流程信号页（Form_Auto_Signal.SetStep）：空闲白 / 运行中黄 / 完成绿 / NG 红。
     （旧版 7 格自造阶段 ①开缸…⑦卷布 已去掉）
  4. 控件名与旧版一致（去掉 _A3/_A6/_B6 后缀），NeedleCleanPage.C<T>() 的 name+"" 直接命中。

生成目标：MainCode/03—FormStation/NeedlePara/Form_NeedleCleanPara.Designer.cs
旧文件备份：.workbuddy/tmp/bak_cleanlayout_1224/Form_NeedleCleanPara.Designer.cs
"""
import io

OUT = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1224\MainCode\03—FormStation\NeedlePara\Form_NeedleCleanPara.Designer.cs"
OUT_BAK = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1224\.workbuddy\tmp\bak_cleanlayout_1224\Form_NeedleCleanPara.Designer.cs"

NL = "\\r\\n"

#===== 2026-12-24 修改（第四次）：去掉 19 格步骤条，提示文案不再说“下面步骤格高亮” =====
# 旧文案：提示：顶部按钮切换工位（三个工位共用这一份界面）；改完参数【保存参数】再【一键清洗】。
#         【一键清洗】起线程跑 Logic_NeedleClean，下面步骤格按 Step 号逐格高亮（配色同自动流程信号页）。
HINT = ("提示：顶部按钮切换工位（三个工位共用这一份界面）；改完参数【保存参数】再【一键清洗】。"
        "【一键清洗】起线程跑 Logic_NeedleClean，下方显示当前步骤 / 擦洗信号 / 耗时 / 上次结果。")

NOTE = NL.join([
    "操作步骤",
    "1) 顶部三个按钮选工位",
    "2) 轴窗把 Z 抬到安全高度",
    "3) 对齐擦洗块，X/Y 点【取当前】",
    "4) 下探到清洗深度，Z 点【取当前】",
    "5) 【保存参数】→【一键清洗】",
    "",
    "清洗流程（Logic_NeedleClean）",
    "Step0  入口检查",
    "Step1  擦洗气缸打开",
    "Step2  等气缸打开到位",
    "Step3  X/Y 到清洗位",
    "Step4  等 X/Y 到位",
    "Step5  Z 下降到清洗位",
    "Step6  等 Z 到位",
    "Step7  擦洗气缸闭合",
    "Step8  等气缸闭合到位",
    "Step9  清洗延时",
    "Step10  Z 抬到安全高度",
    "Step11  等 Z 抬到位",
    "Step12  擦洗气缸打开",
    "Step13  等缸开→启动电机",
    "Step14  电机转、数擦洗信号",
    "Step15  等电机停稳",
    "Step20  正常结束",
    "Step50  异常收尾（超时/中止）",
    "Step51  等 Z 抬起→回空闲",
    "",
    "注意",
    "· 清洗延时：夹住后停多久再拔",
    "· 信号次数 0 = 不转电机",
    "· 越洗越脏 → 勾「擦洗电机反转」",
    "· 老不结束 → 加大「单步超时」",
    "  （要大于两个擦洗信号的间隔）",
    "· 改完记得保存；不保存时",
    "  【一键清洗】也先用界面上的值",
    "· 方向接反 → 勾「气缸开合取反」",
])

STAT_NOTE = NL.join([
    "说明：位置参数→StationPara.ini（也是工位示教值），工艺参数→NeedlePara.ini；",
    "【移动】/【取当前】只动轴不改参数；流程运行中禁止切工位（先中止或等结束）。",
])

# 2026-12-24 修改：不再用自造的 7 个阶段，改成严格按 Logic_NeedleClean 的步骤号一格一步。
#   格名取 NeedleClean_Define.cs 枚举的原话（过长取主句），完整原话显示在「当前步骤」里。
FLOW_CELLS = [
    (0,  "入口检查"),
    (1,  "擦洗气缸打开"),
    (2,  "等气缸打开到位"),
    (3,  "X/Y 到清洗位"),
    (4,  "等 X/Y 到位"),
    (5,  "Z 下降到清洗位"),
    (6,  "等 Z 到位"),
    (7,  "擦洗气缸闭合"),
    (8,  "等气缸闭合到位"),
    (9,  "清洗延时"),
    (10, "Z 抬到安全高度"),
    (11, "等 Z 抬到位"),
    (12, "擦洗气缸打开"),
    (13, "等缸开→启电机"),
    (14, "擦洗电机转动"),
    (15, "等电机停稳"),
    (20, "正常结束"),
    (50, "异常收尾"),
    (51, "等 Z 抬起"),
]

FONT_TITLE = 'new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold)'
FONT_BOLD2 = 'new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold)'
FONT_HINT = 'new System.Drawing.Font("微软雅黑", 8.5F)'
FONT_CELL = 'new System.Drawing.Font("微软雅黑", 8F)'
FONT_TINY = 'new System.Drawing.Font("微软雅黑", 8F)'
FONT_BASE = 'new System.Drawing.Font("微软雅黑", 9F)'
FONT_BASE_BOLD = 'new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold)'

FORE_TEXT = "System.Drawing.Color.FromArgb(32, 32, 32)"
FORE_DIM = "System.Drawing.Color.DimGray"
FORE_CAP = "System.Drawing.Color.FromArgb(26, 52, 84)"

C = []          # 控件表
GROUPS = {}     # group/panel 名 -> 子控件名


def add(kind, name, text, x, y, w, h, parent=None, **kw):
    C.append(dict(kind=kind, name=name, text=text, x=x, y=y, w=w, h=h, parent=parent, kw=kw))


def mk_group(kind, name, text, x, y, w, h, children, ti):
    add(kind, name, text, x, y, w, h, ti=ti)
    GROUPS[name] = children


# ============================================================ 页头
add("label", "lblTitle", "针头清洗 —— A3 左下层涂脂针", 16, 10, 560, 30,
    kind_font="title", fore="capblue")
add("button", "btnStA3", "A3 下层涂脂针", 600, 8, 190, 36, click="btnStA3_Click", bold=True,
    back=(46, 98, 158), fore_white=True)
add("button", "btnStA6", "A6 上层涂脂针", 796, 8, 190, 36, click="btnStA6_Click", bold=False)
add("button", "btnStB6", "B6 右点胶针", 992, 8, 190, 36, click="btnStB6_Click", bold=False)
add("label", "lblHint", HINT, 16, 48, 1470, 20, kind_font="hint", fore="dim")

# ============================================================ 左列：位置参数
pos_rows = [
    ("lblPosCleanX", "清洗位 X", "numCleanX", "CleanX"),
    ("lblPosCleanY", "清洗位 Y", "numCleanY", "CleanY"),
    ("lblPosCleanZ", "清洗位 Z（插入深度）", "numCleanZ", "CleanZ"),
    ("lblPosSafeZ", "安全高度 Z（拔针）", "numSafeZ", "SafeZ"),
]
pos_children = []
for i, (ln, lt, nn, tag) in enumerate(pos_rows):
    y = 28 + i * 34
    add("label", ln, lt, 16, y, 160, 24, "grpPos")
    add("double", nn, "", 182, y, 104, 27, "grpPos", vmin=-99999, vmax=99999, inc=0.1, fmt="0.000", value=0)
    btn_m = "btnMove" + nn[3:]
    btn_t = "btnTake" + nn[3:]
    add("button", btn_m, "移动", 294, y, 54, 27, "grpPos", tag=tag, click="btn_Move_Click")
    add("button", btn_t, "取当前", 354, y, 74, 27, "grpPos", tag=tag, click="btn_Take_Click")
    pos_children += [ln, nn, btn_m, btn_t]
mk_group("group", "grpPos", "位置参数（清洗坐标，mm）", 12, 74, 476, 170, pos_children, 2)

# ============================================================ 左列：工艺参数
craft_children = []
craft_rows = [
    ("lblHoldDelay", "清洗延时（夹针→拔针，s）", "numHoldDelay", "double",
     dict(vmin=0.0, vmax=60.0, inc=0.1, fmt="0.00", value=1.0)),
    ("lblSignalCount", "擦洗信号次数（够几次停电机）", "numSignalCount", "int",
     dict(vmin=0, vmax=999, value=3)),
    ("lblMotorSpeed", "擦洗电机速度（R 轴，单位/秒）", "numMotorSpeed", "double",
     dict(vmin=0.1, vmax=9999.0, inc=1.0, fmt="0.0", value=20.0)),
    ("lblCylWait", "气缸动作后等待（s）", "numCylWait", "double",
     dict(vmin=0.0, vmax=10.0, inc=0.05, fmt="0.00", value=0.30)),
    ("lblInPosWait", "轴到位后等待（s）", "numInPosWait", "double",
     dict(vmin=0.0, vmax=10.0, inc=0.05, fmt="0.00", value=0.10)),
    ("lblStepTimeout", "单步超时（s）", "numStepTimeout", "double",
     dict(vmin=1.0, vmax=600.0, inc=1.0, fmt="0.0", value=15.0)),
]
for i, (ln, lt, nn, kind, opt) in enumerate(craft_rows):
    y = 28 + i * 30
    add("label", ln, lt, 16, y, 216, 24, "grpCraft")
    add(kind, nn, "", 238, y, 100, 27, "grpCraft", **opt)
    craft_children += [ln, nn]

y = 28 + 6 * 30
add("label", "lblEveryN", "每 N 次申请洗 1 次", 16, y, 216, 24, "grpCraft")
add("int", "numEveryN", "", 238, y, 100, 27, "grpCraft", vmin=1, vmax=999, value=1)
add("label", "lblEveryNTip", "（1 = 每次都洗）", 344, y + 2, 120, 22, "grpCraft",
    fore="dim", kind_font="hint")
craft_children += ["lblEveryN", "numEveryN", "lblEveryNTip"]

chk_rows = [
    ("chkCylSensor", "擦洗气缸带磁性开关（原点 / 动点到位判断）"),
    ("chkCylReverse", "气缸开合取反（勾选 = 动点是「打开」，缩回是「闭合」）"),
    ("chkCheckTaught", "未示教保护（清洗 X/Y/Z 全为 0 时拒绝动作）"),
    ("chkMotorReverse", "擦洗电机反转（布卷错方向时勾选）"),
]
for i, (cn, ct) in enumerate(chk_rows):
    y = 246 + i * 28
    add("check", cn, ct, 16, y, 444, 24, "grpCraft")
    craft_children.append(cn)

add("button", "btnSave", "保存参数", 16, 366, 110, 34, "grpCraft", click="btn_Save_Click", bold=True)
add("button", "btnReload", "重新加载", 134, 366, 110, 34, "grpCraft", click="btn_Reload_Click")
add("button", "btnRefresh", "刷新参数", 252, 366, 110, 34, "grpCraft", click="btn_Refresh_Click")
craft_children += ["btnSave", "btnReload", "btnRefresh"]
mk_group("group", "grpCraft", "工艺参数（清洗时序）", 12, 252, 476, 424, craft_children, 3)

# ============================================================ 中列：手动一键运动 + 步骤条
run_children = []
add("button", "btnRun", "一键清洗", 18, 26, 180, 46, "grpRun", click="btn_Run_Click", bold=True,
    back=(146, 208, 80))
add("button", "btnAbort", "中止（收尾）", 206, 26, 130, 46, "grpRun", click="btn_Abort_Click",
    back=(255, 192, 128), enabled=False)
add("button", "btnReset", "复位状态", 344, 26, 120, 46, "grpRun", click="btn_Reset_Click")
run_children += ["btnRun", "btnAbort", "btnReset"]

#===== 2026-12-24 修改（第四次）：用户不要“步骤监控”，19 格步骤条（lblFlow*）不再生成 =====
#  旧代码（保留在注释里，需要恢复步骤条时取消注释即可；FLOW_CELLS 定义也还留着）：
# for i, (sno, ctext) in enumerate(FLOW_CELLS):
#     fn = "lblFlow%d" % sno
#     # 前 15 格（Step0~14）5 列 × 3 行；最后一行 15 / 20 / 空 / 50 / 51（空一格把正常步和收尾步隔开）
#     row, col = divmod(i, 5)
#     if sno in (50, 51):
#         row, col = 3, (3 if sno == 50 else 4)
#     add("label", fn, "Step%d" % sno + NL + ctext,
#         14 + col * 92, 78 + row * 36, 88, 34, "grpRun",
#         align="center", kind_font="cell", back=(255, 255, 255), border=True)
#     run_children.append(fn)

#===== 2026-12-24 修改（第四次）：步骤格删掉后信息行从按钮下面（84）直接排，不再从 226 开始 =====
# 旧 y：lblStep 226 / loop 264 / elapsed 286 / result 308 / msg 330（grpRun 高 376）
run_rows = [
    ("lblStepCap", "当前步骤", "lblStep", "空闲", 36, 84),
    ("lblLoopCap", "擦洗信号", "lblLoop", "0 / 0", 22, 122),
    ("lblElapsedCap", "耗时", "lblElapsed", "0.0 s", 22, 144),
    ("lblResultCap", "上次结果", "lblResult", "—", 22, 166),
    ("lblMsgCap", "消息", "lblMsg", "未开始", 38, 188),
]
for (cn, ct, vn, vt, hgt, y) in run_rows:
    add("label", cn, ct, 18, y, 84, 22, "grpRun", fore="capblue", bold=True)
    add("label", vn, vt, 108, y, 362, hgt, "grpRun")
    run_children += [cn, vn]
#===== 2026-12-24 修改（第四次）：grpRun 高度 376 → 240（去掉步骤条 4 行，内容到 226） =====
mk_group("group", "grpRun", "手动一键运动（线程调用已有清洗流程 Logic_NeedleClean）",
         500, 74, 484, 240, run_children, 4)

# ============================================================ 中列：实时状态
st_children = []
axis_rows = [
    ("lblAxisXCap", "X 轴", "lblPosX"),
    ("lblAxisYCap", "Y 轴", "lblPosY"),
    ("lblAxisZCap", "Z 轴", "lblPosZ"),
    ("lblAxisRCap", "R 轴（擦洗电机）", "lblPosR"),
]
#===== 2026-12-24 修改（第四次）：grpRun 缩到 74~314，实时状态区上移到 322、高度 340（原 456 / 220），行距放宽 =====
for i, (cn, ct, vn) in enumerate(axis_rows):
    y = 26 + i * 30
    add("label", cn, ct, 18, y, 170, 22, "grpStat")
    add("label", vn, "0.000", 196, y, 110, 22, "grpStat", bold=True)
    st_children += [cn, vn]

add("label", "lblCylMCap", "擦洗气缸 动点", 18, 152, 100, 22, "grpStat")
add("lamp", "lampCylM", "", 124, 156, 14, 14, "grpStat")
add("label", "lblCylOCap", "原点", 176, 152, 50, 22, "grpStat")
add("lamp", "lampCylO", "", 228, 156, 14, 14, "grpStat")
st_children += ["lblCylMCap", "lampCylM", "lblCylOCap", "lampCylO"]

add("label", "lblSignalCap", "擦洗信号（计长）", 18, 188, 100, 22, "grpStat")
add("lamp", "lampSignal", "", 124, 192, 14, 14, "grpStat")
add("label", "lblSignalTip", "（电机每过一个标记闪一次）", 150, 188, 300, 22, "grpStat",
    fore="dim", kind_font="hint")
st_children += ["lblSignalCap", "lampSignal", "lblSignalTip"]

add("label", "lblOutGlueCap", "出胶输出", 18, 222, 100, 22, "grpStat")
add("lamp", "lampOutGlue", "", 124, 226, 14, 14, "grpStat")
add("label", "lblOutGlueTip", "（清洗全过程强制关闭）", 150, 222, 300, 22, "grpStat",
    fore="dim", kind_font="hint")
st_children += ["lblOutGlueCap", "lampOutGlue", "lblOutGlueTip"]

add("label", "lblStatNote", STAT_NOTE, 18, 262, 456, 60, "grpStat", fore="dim", kind_font="hint")
st_children.append("lblStatNote")
mk_group("group", "grpStat", "实时状态", 500, 322, 484, 340, st_children, 5)

# ============================================================ 右列：轴窗 + 气缸窗 + 说明
add("panel", "pnlAxis", "", 996, 74, 284, 452, ti=6)
add("label", "lblAxisPlaceholder", "（轴操作窗口：运行时载入）", 14, 14, 260, 24, "pnlAxis",
    fore="dim", ti=0)

add("panel", "pnlCyl", "", 996, 534, 284, 130, ti=7)
add("label", "lblCylPlaceholder", "（擦洗气缸窗口：运行时载入）", 14, 14, 260, 24, "pnlCyl",
    fore="dim", ti=0)

add("label", "lblAxisTip", "本工位轴手动操作", 1292, 74, 210, 22, kind_font="bold2", ti=8)
add("label", "lblNote", NOTE, 1292, 100, 210, 574, fore="dim", kind_font="tiny", ti=9)

TOP = ["lblTitle", "lblHint", "btnStA3", "btnStA6", "btnStB6",
       "grpPos", "grpCraft", "grpRun", "grpStat",
       "pnlAxis", "pnlCyl", "lblAxisTip", "lblNote"]

CTYPE = {
    "label": "System.Windows.Forms.Label",
    "group": "System.Windows.Forms.GroupBox",
    "panel": "System.Windows.Forms.Panel",
    "lamp": "System.Windows.Forms.Label",
    "button": "System.Windows.Forms.Button",
    "check": "System.Windows.Forms.CheckBox",
    "double": "DevComponents.Editors.DoubleInput",
    "int": "DevComponents.Editors.IntegerInput",
}


def emit(o, L):
    n = "this." + o["name"]
    p = L.append
    k = o["kind"]
    kw = o["kw"]
    p("            //")
    p("            // " + o["name"])
    p("            //")
    if k == "label":
        p("            %s.AutoSize = false;" % n)
        back = kw.get("back")
        if back:
            p("            %s.BackColor = System.Drawing.Color.FromArgb(%d, %d, %d);" % ((n,) + tuple(back)))
        else:
            p("            %s.BackColor = System.Drawing.Color.Transparent;" % n)
        if kw.get("border"):
            p("            %s.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;" % n)
        f = {"title": FONT_TITLE, "bold2": FONT_BOLD2, "hint": FONT_HINT,
             "cell": FONT_CELL, "tiny": FONT_TINY}.get(kw.get("kind_font"))
        if f is None:
            f = FONT_BASE_BOLD if kw.get("bold") else FONT_BASE
        p("            %s.Font = %s;" % (n, f))
        p("            %s.ForeColor = %s;" % (n, {"dim": FORE_DIM, "capblue": FORE_CAP}.get(kw.get("fore"), FORE_TEXT)))
        p("            %s.Location = new System.Drawing.Point(%d, %d);" % (n, o["x"], o["y"]))
        p("            %s.Name = \"%s\";" % (n, o["name"]))
        p("            %s.Size = new System.Drawing.Size(%d, %d);" % (n, o["w"], o["h"]))
        p("            %s.TabIndex = %d;" % (n, kw.get("ti", 0)))
        p("            %s.Text = \"%s\";" % (n, o["text"]))
        p("            %s.TextAlign = System.Drawing.ContentAlignment.Middle%s;" %
          (n, "Center" if kw.get("align") == "center" else "Left"))
    elif k == "group":
        p("            %s.BackColor = System.Drawing.Color.White;" % n)
        for ch in GROUPS[o["name"]]:
            p("            %s.Controls.Add(this.%s);" % (n, ch))
        p("            %s.Font = new System.Drawing.Font(\"微软雅黑\", 9F, System.Drawing.FontStyle.Bold);" % n)
        p("            %s.ForeColor = %s;" % (n, FORE_TEXT))
        p("            %s.Location = new System.Drawing.Point(%d, %d);" % (n, o["x"], o["y"]))
        p("            %s.Name = \"%s\";" % (n, o["name"]))
        p("            %s.Size = new System.Drawing.Size(%d, %d);" % (n, o["w"], o["h"]))
        p("            %s.TabIndex = %d;" % (n, kw.get("ti", 0)))
        p("            %s.TabStop = false;" % n)
        p("            %s.Text = \"%s\";" % (n, o["text"]))
    elif k == "panel":
        p("            %s.BackColor = System.Drawing.Color.White;" % n)
        p("            %s.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;" % n)
        for o2 in C:
            if o2["parent"] == o["name"]:
                p("            %s.Controls.Add(this.%s);" % (n, o2["name"]))
        p("            %s.Location = new System.Drawing.Point(%d, %d);" % (n, o["x"], o["y"]))
        p("            %s.Name = \"%s\";" % (n, o["name"]))
        p("            %s.Size = new System.Drawing.Size(%d, %d);" % (n, o["w"], o["h"]))
        p("            %s.TabIndex = %d;" % (n, kw.get("ti", 0)))
    elif k == "lamp":
        p("            %s.BackColor = System.Drawing.Color.Gray;" % n)
        p("            %s.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;" % n)
        p("            %s.Location = new System.Drawing.Point(%d, %d);" % (n, o["x"], o["y"]))
        p("            %s.Name = \"%s\";" % (n, o["name"]))
        p("            %s.Size = new System.Drawing.Size(%d, %d);" % (n, o["w"], o["h"]))
        p("            %s.TabIndex = %d;" % (n, kw.get("ti", 0)))
    elif k == "button":
        if kw.get("back"):
            p("            %s.BackColor = System.Drawing.Color.FromArgb(%d, %d, %d);" % ((n,) + tuple(kw["back"])))
        if kw.get("enabled") is False:
            p("            %s.Enabled = false;" % n)
        f = FONT_BASE_BOLD if kw.get("bold") else FONT_BASE
        p("            %s.Font = %s;" % (n, f))
        if kw.get("fore_white"):
            p("            %s.ForeColor = System.Drawing.Color.White;" % n)
        p("            %s.Location = new System.Drawing.Point(%d, %d);" % (n, o["x"], o["y"]))
        p("            %s.Name = \"%s\";" % (n, o["name"]))
        p("            %s.Size = new System.Drawing.Size(%d, %d);" % (n, o["w"], o["h"]))
        p("            %s.TabIndex = %d;" % (n, kw.get("ti", 0)))
        if kw.get("tag"):
            p("            %s.Tag = \"%s\";" % (n, kw["tag"]))
        p("            %s.Text = \"%s\";" % (n, o["text"]))
        p("            %s.UseVisualStyleBackColor = %s;" % (n, "false" if kw.get("back") else "true"))
        p("            %s.Click += new System.EventHandler(this.%s);" % (n, kw["click"]))
    elif k == "check":
        p("            %s.BackColor = System.Drawing.Color.Transparent;" % n)
        p("            %s.Font = %s;" % (n, FONT_BASE))
        p("            %s.ForeColor = %s;" % (n, FORE_TEXT))
        p("            %s.Location = new System.Drawing.Point(%d, %d);" % (n, o["x"], o["y"]))
        p("            %s.Name = \"%s\";" % (n, o["name"]))
        p("            %s.Size = new System.Drawing.Size(%d, %d);" % (n, o["w"], o["h"]))
        p("            %s.TabIndex = %d;" % (n, kw.get("ti", 0)))
        p("            %s.Text = \"%s\";" % (n, o["text"]))
        p("            %s.UseVisualStyleBackColor = true;" % n)
    elif k in ("double", "int"):
        p("            %s.BackColor = System.Drawing.Color.White;" % n)
        p("            %s.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;" % n)
        if k == "double":
            p("            %s.ButtonFreeText.Checked = true;" % n)
            p("            %s.DisplayFormat = \"%s\";" % (n, kw.get("fmt", "0.000")))
        p("            %s.Font = %s;" % (n, FONT_BASE))
        p("            %s.ForeColor = System.Drawing.Color.Black;" % n)
        if k == "double":
            p("            %s.FreeTextEntryMode = true;" % n)
            p("            %s.Increment = %sD;" % (n, "%g" % kw.get("inc", 0.1)))
            p("            %s.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;" % n)
        p("            %s.Location = new System.Drawing.Point(%d, %d);" % (n, o["x"], o["y"]))
        if k == "int":
            p("            %s.MaxValue = %d;" % (n, kw.get("vmax", 999)))
            p("            %s.MinValue = %d;" % (n, kw.get("vmin", 0)))
        else:
            p("            %s.MaxValue = %sD;" % (n, "%g" % kw.get("vmax", 99999)))
            p("            %s.MinValue = %sD;" % (n, "%g" % kw.get("vmin", -99999)))
        p("            %s.Name = \"%s\";" % (n, o["name"]))
        if k == "int":
            p("            %s.ShowUpDown = true;" % n)
        p("            %s.Size = new System.Drawing.Size(%d, %d);" % (n, o["w"], o["h"]))
        p("            %s.TabIndex = %d;" % (n, kw.get("ti", 0)))
        if kw.get("value") is not None:
            if k == "int":
                p("            %s.Value = %d;" % (n, int(kw["value"])))
            else:
                p("            %s.Value = %sD;" % (n, "%g" % kw["value"]))


def main():
    L = []
    a = L.append
    a("namespace AttachMachine")
    a("{")
    a("    //===== 2026-12-24 重排：一份控件版面三个工位共用（去掉了 tabControl_Clean 三个页签 + _A3/_A6/_B6 后缀控件）")
    a("    //      顶部 3 个按钮（btnStA3/btnStA6/btnStB6）切换工位，Form 里切换后 NeedleCleanPage.Bind 重新绑定；")
    a("    //      2026-12-24 改：流程步骤条严格按 Logic_NeedleClean 的 Step 号一格一步（19 格：")
    a("    //      Step0~Step15 + Step20 + Step50 + Step51），格名取流程枚举原话，配色同自动流程信号页；")
    a("    //      功能一个不少（位置/工艺/一键清洗/中止/复位状态/状态/轴窗/气缸窗/精简说明），只是重新排版。")
    a("    //      旧版（三页签、带后缀）原文见 .workbuddy/tmp/bak_cleanlayout_1224/Form_NeedleCleanPara.Designer.cs。=====")
    a("    partial class Form_NeedleCleanPara")
    a("    {")
    a("        /// <summary>")
    a("        /// 必需的设计器变量。")
    a("        /// </summary>")
    a("        private System.ComponentModel.IContainer components = null;")
    a("")
    a("        /// <summary>")
    a("        /// 清理所有正在使用的资源。")
    a("        /// </summary>")
    a("        protected override void Dispose(bool disposing)")
    a("        {")
    a("            if (disposing && (components != null))")
    a("            {")
    a("                components.Dispose();")
    a("            }")
    a("            base.Dispose(disposing);")
    a("        }")
    a("")
    a("        #region Windows 窗体设计器生成的代码")
    a("")
    a("        /// <summary>")
    a("        /// 设计器支持所需的方法 - 不要修改")
    a("        /// 使用代码编辑器修改此方法的内容。")
    a("        /// </summary>")
    a("        private void InitializeComponent()")
    a("        {")
    a("            this.components = new System.ComponentModel.Container();")
    a("")
    for o in C:
        a("            this.%s = new %s();" % (o["name"], CTYPE[o["kind"]]))
    a("")
    for o in C:
        if o["kind"] in ("group", "panel"):
            a("            this.%s.SuspendLayout();" % o["name"])
        if o["kind"] in ("double", "int"):
            a("            ((System.ComponentModel.ISupportInitialize)(this.%s)).BeginInit();" % o["name"])
    a("            this.SuspendLayout();")
    a("")
    for o in C:
        emit(o, L)
    a("")
    for o in C:
        if o["kind"] in ("double", "int"):
            a("            ((System.ComponentModel.ISupportInitialize)(this.%s)).EndInit();" % o["name"])
        if o["kind"] in ("group", "panel"):
            a("            this.%s.ResumeLayout(false);" % o["name"])
    a("")
    a("            //")
    a("            // Form_NeedleCleanPara")
    a("            //")
    a("            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);")
    a("            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;")
    a("            this.BackColor = System.Drawing.Color.FromArgb(243, 248, 253);")
    a("            this.ClientSize = new System.Drawing.Size(1514, 686);")
    for nm in TOP:
        a("            this.Controls.Add(this.%s);" % nm)
    a("            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;")
    a("            this.Name = \"Form_NeedleCleanPara\";")
    a("            this.Text = \"针头清洗参数\";")
    a("            this.ResumeLayout(false);")
    a("        }")
    a("")
    a("        #endregion")
    a("")
    for o in C:
        a("        private %s %s;" % (CTYPE[o["kind"]], o["name"]))
    a("    }")
    a("}")
    a("")

    txt = "\r\n".join(L)
    with io.open(OUT, "w", encoding="utf-8-sig", newline="") as f:   # 文本里已自带 \r\n，newline="" 避免变成 \r\r\n
        f.write(txt)
    print("lines:", len(L), "controls:", len(C))


main()
