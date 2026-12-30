# -*- coding: utf-8 -*-
"""生成 Form_NeedleCleanPara.Designer.cs（三页同一版面，控件名带 _A3/_A6/_B6 后缀）。
版面参照 Form_NeedleAlignPara：左列 位置参数 + 工艺参数，中列 一键运动 + 实时状态，
右列 轴操作窗 + 气缸窗 + 说明。"""
import io

PAGES = [
    ("_A3", "A3 左下层涂脂针", (243, 248, 253)),
    ("_A6", "A6 左上层涂脂针", (253, 249, 242)),
    ("_B6", "B6 右点胶针", (246, 249, 240)),
]

# 直接挂在页签上的控件（其余控件挂在 GroupBox / Panel 里）
TOP = ["lblTitle", "lblHint", "grpPos", "grpCraft", "grpRun", "grpStat",
       "pnlAxis", "pnlCyl", "lblAxisTip", "lblNote"]


# 生成到 C# 源码里的换行转义（两个字符：反斜杠 r 反斜杠 n）
NL = "\\r\\n"

HINT = ("提示：清洗顺序 = ①打开擦洗气缸 → ②XY 到清洗位 → ③Z 下降到清洗位 → ④气缸闭合 → "
        "⑤延时后拔针 → ⑥气缸打开 → ⑦擦洗电机转到 N 个信号；改完参数先【保存参数】再【一键清洗】。")

NOTE = ("清洗动作顺序（流程内部）：\\r\\n"
        "1） 气缸打开（让开），针头才能下降；\\r\\n"
        "2） XY 到清洗位，Z 降到插入深度；\\r\\n"
        "3） 气缸闭合夹住针头，按「清洗延时」停；\\r\\n"
        "4） Z 抬到安全高度拔针，胶被擦掉；\\r\\n"
        "5） 气缸打开，擦洗电机转动卷走脏布；\\r\\n"
        "6） 每来一个「擦洗信号」计 1 次，够\\r\\n"
        "    「信号次数」就停电机，清洗结束。\\r\\n\\r\\n"
        "信号次数越多，布卷得越远（换到干净面）；\\r\\n"
        "换布卷后一般 3~5 次，脏得快就加大。\\r\\n\\r\\n"
        "布卷错方向 / 越洗越脏：勾选「擦洗电机\\r\\n"
        "反转」，不要改线，也不要把速度填负数。\\r\\n"
        "擦了老半天不结束：单步超时要比「两个擦洗\\r\\n"
        "信号之间的间隔」长，否则会被判超时报警。\\r\\n\\r\\n"
        "示教顺序建议：\\r\\n"
        "1） 轴操作窗把 Z 抬到安全高度；\\r\\n"
        "2） 手动开到擦洗块上方，取当前填 X/Y；\\r\\n"
        "3） 慢速下探到清洗深度，取当前填 Z；\\r\\n"
        "4） 保存参数 → 一键清洗，验证整套动作。")


class Ctl(object):
    def __init__(self, kind, name, text="", x=0, y=0, w=0, h=0, parent=None, **kw):
        self.kind = kind
        self.name = name
        self.text = text
        self.x, self.y, self.w, self.h = x, y, w, h
        self.parent = parent
        self.kw = kw


def build_page():
    """返回 (控件列表, 组 -> 子控件名列表, 输入控件名列表)"""
    c = []
    c.append(Ctl("label", "lblTitle", "（标题）", 12, 8, 760, 26, kind_font="title"))
    c.append(Ctl("label", "lblHint", HINT, 12, 36, 1180, 22, kind_font="hint", fore="dim"))

    # ---------------- 位置参数 ----------------
    pos_rows = [
        ("lblPosCleanX", "清洗位 X", "numCleanX", "CleanX"),
        ("lblPosCleanY", "清洗位 Y", "numCleanY", "CleanY"),
        ("lblPosCleanZ", "清洗位 Z（插入深度）", "numCleanZ", "CleanZ"),
        ("lblPosSafeZ", "安全高度 Z（拔针）", "numSafeZ", "SafeZ"),
    ]
    pos_children = []
    ti = 0
    for i, (ln, lt, nn, tag) in enumerate(pos_rows):
        y = 28 + i * 32
        c.append(Ctl("label", ln, lt, 14, y, 150, 24, "grpPos", ti=ti)); ti += 1
        c.append(Ctl("double", nn, "", 168, y - 1, 106, 27, "grpPos", ti=ti)); ti += 1
        c.append(Ctl("button", "btnMove" + nn[3:], "移动", 282, y - 1, 56, 25, "grpPos",
                     ti=ti, tag=tag, click="btn_Move_Click")); ti += 1
        c.append(Ctl("button", "btnTake" + nn[3:], "取当前", 342, y - 1, 68, 25, "grpPos",
                     ti=ti, tag=tag, click="btn_Take_Click")); ti += 1
        pos_children += [ln, nn, "btnMove" + nn[3:], "btnTake" + nn[3:]]
    c.append(Ctl("group", "grpPos", "位置参数（针头清洗坐标，mm）", 10, 62, 470, 192,
                 children=pos_children, ti=2))

    # ---------------- 工艺参数 ----------------
    cr_children = []
    ti = 0
    rows = [
        ("lblHoldDelay", "清洗延时（气缸闭合→拔针，s）", "numHoldDelay", "double",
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
    for i, (ln, lt, nn, kind, opt) in enumerate(rows):
        y = 28 + i * 30
        c.append(Ctl("label", ln, lt, 14, y, 222, 24, "grpCraft", ti=ti)); ti += 1
        c.append(Ctl(kind, nn, "", 240, y - 1, 96, 27, "grpCraft", ti=ti, **opt)); ti += 1
        cr_children += [ln, nn]

    # 每 N 次申请洗 1 次（带提示）
    y = 28 + 6 * 30
    c.append(Ctl("label", "lblEveryN", "每 N 次申请洗 1 次", 14, y, 222, 24, "grpCraft", ti=ti)); ti += 1
    c.append(Ctl("int", "numEveryN", "", 240, y - 1, 96, 27, "grpCraft", ti=ti,
                 vmin=1, vmax=999, value=1)); ti += 1
    c.append(Ctl("label", "lblEveryNTip", "（1 = 每次都洗）", 344, y, 118, 24, "grpCraft",
                 ti=ti, fore="dim", kind_font="hint")); ti += 1
    cr_children += ["lblEveryN", "numEveryN", "lblEveryNTip"]

    y = 240
    c.append(Ctl("check", "chkCylSensor", "擦洗气缸带磁性开关（原点 / 动点到位判断）",
                 14, y, 440, 24, "grpCraft", ti=ti)); ti += 1
    cr_children.append("chkCylSensor")

    y = 266
    c.append(Ctl("check", "chkCylReverse", "气缸开合取反（勾选 = 动点是「打开」，缩回是「闭合」）",
                 14, y, 440, 24, "grpCraft", ti=ti)); ti += 1
    cr_children.append("chkCylReverse")

    y = 292
    c.append(Ctl("check", "chkCheckTaught", "未示教保护（清洗 X/Y/Z 全为 0 时拒绝动作）",
                 14, y, 440, 24, "grpCraft", ti=ti)); ti += 1
    cr_children.append("chkCheckTaught")

    y = 318
    c.append(Ctl("check", "chkMotorReverse", "擦洗电机反转（布卷错方向时勾选）",
                 14, y, 440, 24, "grpCraft", ti=ti)); ti += 1
    cr_children.append("chkMotorReverse")

    by = 346
    c.append(Ctl("button", "btnSave", "保存参数", 14, by, 100, 32, "grpCraft", ti=ti,
                 click="btn_Save_Click", bold=True)); ti += 1
    c.append(Ctl("button", "btnReload", "重新加载", 122, by, 100, 32, "grpCraft", ti=ti,
                 click="btn_Reload_Click")); ti += 1
    c.append(Ctl("button", "btnRefresh", "刷新参数", 230, by, 100, 32, "grpCraft", ti=ti,
                 click="btn_Refresh_Click")); ti += 1
    cr_children += ["btnSave", "btnReload", "btnRefresh"]
    c.append(Ctl("group", "grpCraft", "工艺参数（清洗时序）", 10, 264, 470, 380,
                 children=cr_children, ti=3))

    # ---------------- 手动一键运动 ----------------
    run_children = []
    c.append(Ctl("button", "btnRun", "一键清洗", 18, 28, 180, 54, "grpRun",
                 ti=0, click="btn_Run_Click", bold=True, back=(146, 208, 80)))
    c.append(Ctl("button", "btnAbort", "中止（收尾）", 210, 28, 120, 54, "grpRun",
                 ti=1, click="btn_Abort_Click", back=(255, 192, 128), enabled=False))
    c.append(Ctl("button", "btnReset", "复位状态", 340, 28, 66, 54, "grpRun",
                 ti=2, click="btn_Reset_Click"))
    run_children += ["btnRun", "btnAbort", "btnReset"]

    run_rows = [
        ("lblStepCap", "当前步骤", "lblStep", "空闲", 22),
        ("lblLoopCap", "擦洗信号", "lblLoop", "0 / 0", 22),
        ("lblElapsedCap", "耗时", "lblElapsed", "0.0 s", 22),
        ("lblResultCap", "上次结果", "lblResult", "—", 22),
        ("lblMsgCap", "消息", "lblMsg", "未开始", 34),
    ]
    ti = 3
    for i, (cn, ct, vn, vt, hgt) in enumerate(run_rows):
        y = 96 + i * 28
        c.append(Ctl("label", cn, ct, 18, y, 80, 22, "grpRun", ti=ti, fore="capblue", bold=True)); ti += 1
        c.append(Ctl("label", vn, vt, 100, y, 310, hgt, "grpRun", ti=ti)); ti += 1
        run_children += [cn, vn]
    c.append(Ctl("group", "grpRun", "手动一键运动（调用已有清洗流程）", 490, 62, 420, 250,
                 children=run_children, ti=4))

    # ---------------- 实时状态 ----------------
    st_children = []
    ti = 0
    axis_rows = [
        ("lblAxisXCap", "X 轴", "lblPosX"),
        ("lblAxisYCap", "Y 轴", "lblPosY"),
        ("lblAxisZCap", "Z 轴", "lblPosZ"),
        ("lblAxisRCap", "R 轴（擦洗电机）", "lblPosR"),
    ]
    for i, (cn, ct, vn) in enumerate(axis_rows):
        y = 28 + i * 28
        c.append(Ctl("label", cn, ct, 14, y, 150, 22, "grpStat", ti=ti)); ti += 1
        c.append(Ctl("label", vn, "0.000", 170, y, 110, 22, "grpStat", ti=ti, bold=True)); ti += 1
        st_children += [cn, vn]

    c.append(Ctl("label", "lblCylMCap", "擦洗气缸 动点", 14, 148, 110, 22, "grpStat", ti=ti)); ti += 1
    c.append(Ctl("lamp", "lampCylM", "", 130, 152, 14, 14, "grpStat", ti=ti)); ti += 1
    c.append(Ctl("label", "lblCylOCap", "原点", 180, 148, 60, 22, "grpStat", ti=ti)); ti += 1
    c.append(Ctl("lamp", "lampCylO", "", 240, 152, 14, 14, "grpStat", ti=ti)); ti += 1
    st_children += ["lblCylMCap", "lampCylM", "lblCylOCap", "lampCylO"]

    c.append(Ctl("label", "lblSignalCap", "擦洗信号（计长）", 14, 176, 110, 22, "grpStat", ti=ti)); ti += 1
    c.append(Ctl("lamp", "lampSignal", "", 130, 180, 14, 14, "grpStat", ti=ti)); ti += 1
    c.append(Ctl("label", "lblSignalTip", "（电机每过一个标记闪一次）", 160, 176, 240, 22, "grpStat",
                 ti=ti, fore="dim", kind_font="hint")); ti += 1
    st_children += ["lblSignalCap", "lampSignal", "lblSignalTip"]

    c.append(Ctl("label", "lblOutGlueCap", "出胶输出", 14, 204, 110, 22, "grpStat", ti=ti)); ti += 1
    c.append(Ctl("lamp", "lampOutGlue", "", 130, 208, 14, 14, "grpStat", ti=ti)); ti += 1
    c.append(Ctl("label", "lblOutGlueTip", "（清洗全过程强制关闭）", 160, 204, 240, 22, "grpStat",
                 ti=ti, fore="dim", kind_font="hint")); ti += 1
    st_children += ["lblOutGlueCap", "lampOutGlue", "lblOutGlueTip"]

    note_stat = NL.join([
        "说明：位置参数改完点【保存参数】，会同时写入",
        "StationPara.ini；工艺参数写入 NeedlePara.ini。",
        "【移动】/【取当前】只动轴，不改参数。"])
    c.append(Ctl("label", "lblStatNote", note_stat, 14, 230, 390, 62, "grpStat",
                 ti=ti, fore="dim", kind_font="hint")); ti += 1
    st_children.append("lblStatNote")
    c.append(Ctl("group", "grpStat", "实时状态", 490, 322, 420, 306, children=st_children, ti=5))

    # ---------------- 轴 / 气缸窗口 ----------------
    c.append(Ctl("panel", "pnlAxis", "", 920, 62, 276, 452, children=["lblAxisPlaceholder"], ti=6))
    c.append(Ctl("label", "lblAxisPlaceholder", "（轴操作窗口：运行时载入）", 14, 14, 240, 24,
                 "pnlAxis", fore="dim", ti=0))
    c.append(Ctl("panel", "pnlCyl", "", 920, 522, 276, 120, children=["lblCylPlaceholder"], ti=7))
    c.append(Ctl("label", "lblCylPlaceholder", "（擦洗气缸窗口：运行时载入）", 14, 14, 240, 24,
                 "pnlCyl", fore="dim", ti=0))

    c.append(Ctl("label", "lblAxisTip", "本工位轴手动操作", 1206, 62, 280, 22,
                 kind_font="bold2", ti=8))
    c.append(Ctl("label", "lblNote", NOTE, 1206, 92, 280, 470, fore="dim", kind_font="hint", ti=9))
    return c


FONT = {
    "title": 'new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold)',
    "bold2": 'new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold)',
    "hint": 'new System.Drawing.Font("微软雅黑", 8.5F)',
}
FORE = {
    "dim": "System.Drawing.Color.DimGray",
    "capblue": "System.Drawing.Color.FromArgb(26, 52, 84)",
}


def emit_props(o, sufName, out, suf=""):
    n = "this." + sufName
    p = out.append
    if o.kind == "label":
        p("            //")
        p("            // " + sufName)
        p("            //")
        p("            %s.AutoSize = false;" % n)
        p("            %s.BackColor = System.Drawing.Color.Transparent;" % n)
        f = FONT.get(o.kw.get("kind_font"), 'new System.Drawing.Font("微软雅黑", 9F)')
        if o.kw.get("bold") and "kind_font" not in o.kw:
            f = 'new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold)'
        p("            %s.Font = %s;" % (n, f))
        p("            %s.ForeColor = %s;" % (n, FORE.get(o.kw.get("fore"), "System.Drawing.Color.FromArgb(32, 32, 32)")))
        p("            %s.Location = new System.Drawing.Point(%d, %d);" % (n, o.x, o.y))
        p("            %s.Name = \"%s\";" % (n, sufName))
        p("            %s.Size = new System.Drawing.Size(%d, %d);" % (n, o.w, o.h))
        p("            %s.TabIndex = %d;" % (n, o.kw.get("ti", 0)))
        p("            %s.Text = \"%s\";" % (n, o.text))
        p("            %s.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;" % n)
    elif o.kind == "group":
        p("            //")
        p("            // " + sufName)
        p("            //")
        p("            %s.BackColor = System.Drawing.Color.White;" % n)
        for ch in o.kw["children"]:
            p("            %s.Controls.Add(this.%s%s);" % (n, ch, suf))
        p("            %s.Font = new System.Drawing.Font(\"微软雅黑\", 9F, System.Drawing.FontStyle.Bold);" % n)
        p("            %s.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);" % n)
        p("            %s.Location = new System.Drawing.Point(%d, %d);" % (n, o.x, o.y))
        p("            %s.Name = \"%s\";" % (n, sufName))
        p("            %s.Size = new System.Drawing.Size(%d, %d);" % (n, o.w, o.h))
        p("            %s.TabIndex = %d;" % (n, o.kw.get("ti", 0)))
        p("            %s.TabStop = false;" % n)
        p("            %s.Text = \"%s\";" % (n, o.text))
    elif o.kind == "panel":
        p("            //")
        p("            // " + sufName)
        p("            //")
        p("            %s.BackColor = System.Drawing.Color.White;" % n)
        p("            %s.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;" % n)
        for ch in o.kw["children"]:
            p("            %s.Controls.Add(this.%s%s);" % (n, ch, suf))
        p("            %s.Location = new System.Drawing.Point(%d, %d);" % (n, o.x, o.y))
        p("            %s.Name = \"%s\";" % (n, sufName))
        p("            %s.Size = new System.Drawing.Size(%d, %d);" % (n, o.w, o.h))
        p("            %s.TabIndex = %d;" % (n, o.kw.get("ti", 0)))
    elif o.kind == "lamp":
        p("            //")
        p("            // " + sufName)
        p("            //")
        p("            %s.BackColor = System.Drawing.Color.Gray;" % n)
        p("            %s.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;" % n)
        p("            %s.Location = new System.Drawing.Point(%d, %d);" % (n, o.x, o.y))
        p("            %s.Name = \"%s\";" % (n, sufName))
        p("            %s.Size = new System.Drawing.Size(%d, %d);" % (n, o.w, o.h))
        p("            %s.TabIndex = %d;" % (n, o.kw.get("ti", 0)))
    elif o.kind == "button":
        p("            //")
        p("            // " + sufName)
        p("            //")
        if o.kw.get("back"):
            p("            %s.BackColor = System.Drawing.Color.FromArgb(%d, %d, %d);" % ((n,) + o.kw["back"]))
        if o.kw.get("enabled") is False:
            p("            %s.Enabled = false;" % n)
        bf = "System.Drawing.FontStyle.Bold" if o.kw.get("bold") else "System.Drawing.FontStyle.Regular"
        p("            %s.Font = new System.Drawing.Font(\"微软雅黑\", 9F, %s);" % (n, bf))
        p("            %s.Location = new System.Drawing.Point(%d, %d);" % (n, o.x, o.y))
        p("            %s.Name = \"%s\";" % (n, sufName))
        p("            %s.Size = new System.Drawing.Size(%d, %d);" % (n, o.w, o.h))
        p("            %s.TabIndex = %d;" % (n, o.kw.get("ti", 0)))
        if o.kw.get("tag"):
            p("            %s.Tag = \"%s\";" % (n, o.kw["tag"]))
        p("            %s.Text = \"%s\";" % (n, o.text))
        p("            %s.UseVisualStyleBackColor = %s;" % (n, "false" if o.kw.get("back") else "true"))
        p("            %s.Click += new System.EventHandler(this.%s);" % (n, o.kw["click"]))
    elif o.kind == "check":
        p("            //")
        p("            // " + sufName)
        p("            //")
        p("            %s.BackColor = System.Drawing.Color.Transparent;" % n)
        p("            %s.Font = new System.Drawing.Font(\"微软雅黑\", 9F);" % n)
        p("            %s.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);" % n)
        p("            %s.Location = new System.Drawing.Point(%d, %d);" % (n, o.x, o.y))
        p("            %s.Name = \"%s\";" % (n, sufName))
        p("            %s.Size = new System.Drawing.Size(%d, %d);" % (n, o.w, o.h))
        p("            %s.TabIndex = %d;" % (n, o.kw.get("ti", 0)))
        p("            %s.Text = \"%s\";" % (n, o.text))
        p("            %s.UseVisualStyleBackColor = true;" % n)
    elif o.kind in ("double", "int"):
        p("            //")
        p("            // " + sufName)
        p("            //")
        p("            %s.BackColor = System.Drawing.Color.White;" % n)
        p("            %s.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;" % n)
        if o.kind == "double":
            p("            %s.ButtonFreeText.Checked = true;" % n)
            p("            %s.DisplayFormat = \"%s\";" % (n, o.kw.get("fmt", "0.000")))
        p("            %s.Font = new System.Drawing.Font(\"微软雅黑\", 9F);" % n)
        p("            %s.ForeColor = System.Drawing.Color.Black;" % n)
        if o.kind == "double":
            p("            %s.FreeTextEntryMode = true;" % n)
            p("            %s.Increment = %sD;" % (n, ("%g" % o.kw.get("inc", 0.1))))
            p("            %s.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;" % n)
        p("            %s.Location = new System.Drawing.Point(%d, %d);" % (n, o.x, o.y))
        if o.kind == "int":
            # IntegerInput 的 Max/Min/Value 是 int，不能带 D 后缀（带 D 会 CS0664）
            p("            %s.MaxValue = %d;" % (n, o.kw.get("vmax", 999)))
            p("            %s.MinValue = %d;" % (n, o.kw.get("vmin", 0)))
        else:
            p("            %s.MaxValue = %sD;" % (n, ("%g" % o.kw.get("vmax", 99999))))
            p("            %s.MinValue = %sD;" % (n, ("%g" % o.kw.get("vmin", -99999))))
        p("            %s.Name = \"%s\";" % (n, sufName))
        if o.kind == "int":
            p("            %s.ShowUpDown = true;" % n)
        p("            %s.Size = new System.Drawing.Size(%d, %d);" % (n, o.w, o.h))
        p("            %s.TabIndex = %d;" % (n, o.kw.get("ti", 0)))
        val = o.kw.get("value")
        if val is not None:
            if o.kind == "int":
                p("            %s.Value = %d;" % (n, int(val)))
            else:
                p("            %s.Value = %sD;" % (n, ("%g" % val)))


def main():
    ctl = build_page()
    days = "2026-11-26"
    L = []
    a = L.append
    a("namespace AttachMachine")
    a("{")
    a("    //===== %s 修改：清洗页版面按「对针页」重做（左列位置/工艺、中列一键运动/实时状态、右列轴+气缸+说明），" % days)
    a("    //      参数只保留真实流程用到的：清洗 XYZ + 安全高度 Z、清洗延时、擦洗信号次数、擦洗电机速度。")
    a("    //      旧版面（擦洗幅度 Y / 换布面角度 R / 往复次数 / 滴落等待）已随流程改动去掉，")
    a("    //      旧版控件与属性保留在 Form_NeedleCleanPara.Designer.cs.bak_20261126。=====")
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
    a("            this.tabControl_Clean = new System.Windows.Forms.TabControl();")
    a("            this.tabPage_CleanA3 = new System.Windows.Forms.TabPage();")
    a("            this.tabPage_CleanA6 = new System.Windows.Forms.TabPage();")
    a("            this.tabPage_CleanB6 = new System.Windows.Forms.TabPage();")
    a("")
    a("            this.tabControl_Clean.SuspendLayout();")

    # ---- 实例化 + Suspend ----
    for suf, title, _c in PAGES:
        a("")
        a("            // ==================== %s 页：%s ====================" % (suf[1:], title))
        a("            this.tabPage_Clean%s.SuspendLayout();" % suf[1:])
        for o in ctl:
            type_ = {
                "label": "System.Windows.Forms.Label",
                "group": "System.Windows.Forms.GroupBox",
                "panel": "System.Windows.Forms.Panel",
                "lamp": "System.Windows.Forms.Label",
                "button": "System.Windows.Forms.Button",
                "check": "System.Windows.Forms.CheckBox",
                "double": "DevComponents.Editors.DoubleInput",
                "int": "DevComponents.Editors.IntegerInput",
            }[o.kind]
            a("            this.%s%s = new %s();" % (o.name, suf, type_))
        for o in ctl:
            if o.kind in ("group", "panel"):
                a("            this.%s%s.SuspendLayout();" % (o.name, suf))
            if o.kind in ("double", "int"):
                a("            ((System.ComponentModel.ISupportInitialize)(this.%s%s)).BeginInit();" % (o.name, suf))

    # ---- 属性 ----
    for suf, title, _c in PAGES:
        for o in ctl:
            if o.name == "lblTitle":
                pass
            emit_props(o, o.name + suf, L, suf)

    # ---- 值覆盖（标题 / 提示按页不同）----
    # 用 Replace 方式在最后统一改，避免 emit 里再分支

    # ---- Resume / EndInit ----
    for suf, title, _c in PAGES:
        a("")
        for o in ctl:
            if o.kind in ("double", "int"):
                a("            ((System.ComponentModel.ISupportInitialize)(this.%s%s)).EndInit();" % (o.name, suf))
            if o.kind in ("group", "panel"):
                a("            this.%s%s.ResumeLayout(false);" % (o.name, suf))
        a("            this.tabPage_Clean%s.ResumeLayout(false);" % suf[1:])

    a("")
    a("            //")
    a("            // tabControl_Clean")
    a("            //")
    a("            this.tabControl_Clean.Controls.Add(this.tabPage_CleanA3);")
    a("            this.tabControl_Clean.Controls.Add(this.tabPage_CleanA6);")
    a("            this.tabControl_Clean.Controls.Add(this.tabPage_CleanB6);")
    a("            this.tabControl_Clean.Dock = System.Windows.Forms.DockStyle.Fill;")
    a("            this.tabControl_Clean.Font = new System.Drawing.Font(\"微软雅黑\", 9F);")
    a("            this.tabControl_Clean.ItemSize = new System.Drawing.Size(160, 30);")
    a("            this.tabControl_Clean.Location = new System.Drawing.Point(0, 0);")
    a("            this.tabControl_Clean.Name = \"tabControl_Clean\";")
    a("            this.tabControl_Clean.Padding = new System.Drawing.Point(12, 4);")
    a("            this.tabControl_Clean.SelectedIndex = 0;")
    a("            this.tabControl_Clean.Size = new System.Drawing.Size(1514, 686);")
    a("            this.tabControl_Clean.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;")
    a("            this.tabControl_Clean.TabIndex = 0;")
    for suf, title, col in PAGES:
        n = "tabPage_Clean" + suf[1:]
        a("")
        a("            //")
        a("            // %s" % n)
        a("            //")
        a("            this.%s.AutoScroll = true;" % n)
        a("            this.%s.BackColor = System.Drawing.Color.FromArgb(%d, %d, %d);" % ((n,) + col))
        for top in TOP:
            a("            this.%s.Controls.Add(this.%s%s);" % (n, top, suf))
        a("            this.%s.Location = new System.Drawing.Point(4, 34);" % n)
        a("            this.%s.Name = \"%s\";" % (n, n))
        a("            this.%s.Size = new System.Drawing.Size(1506, 648);" % n)
        a("            this.%s.TabIndex = %d;" % (n, PAGES.index((suf, title, col))))
        a("            this.%s.Text = \"%s\";" % (n, title))
    a("")
    a("            //")
    a("            // Form_NeedleCleanPara")
    a("            //")
    a("            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);")
    a("            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;")
    a("            this.ClientSize = new System.Drawing.Size(1514, 686);")
    a("            this.Controls.Add(this.tabControl_Clean);")
    a("            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;")
    a("            this.Name = \"Form_NeedleCleanPara\";")
    a("            this.Text = \"针头清洗参数\";")
    a("            this.tabControl_Clean.ResumeLayout(false);")
    a("            this.ResumeLayout(false);")
    a("        }")
    a("")
    a("        #endregion")
    a("")
    a("        private System.Windows.Forms.TabControl tabControl_Clean;")
    a("        private System.Windows.Forms.TabPage tabPage_CleanA3;")
    a("        private System.Windows.Forms.TabPage tabPage_CleanA6;")
    a("        private System.Windows.Forms.TabPage tabPage_CleanB6;")
    for suf, title, _c in PAGES:
        a("")
        for o in ctl:
            type_ = {
                "label": "System.Windows.Forms.Label",
                "group": "System.Windows.Forms.GroupBox",
                "panel": "System.Windows.Forms.Panel",
                "lamp": "System.Windows.Forms.Label",
                "button": "System.Windows.Forms.Button",
                "check": "System.Windows.Forms.CheckBox",
                "double": "DevComponents.Editors.DoubleInput",
                "int": "DevComponents.Editors.IntegerInput",
            }[o.kind]
            a("        private %s %s%s;" % (type_, o.name, suf))
    a("    }")
    a("}")
    a("")

    txt = "\r\n".join(L)

    # 每页标题文字不同：把占位标题替换掉
    for suf, title, _c in PAGES:
        txt = txt.replace('this.lblTitle%s.Text = "（标题）";' % suf,
                          'this.lblTitle%s.Text = "%s —— 针头清洗";' % (suf, title))

    with io.open(r"Form_NeedleCleanPara.Designer.cs", "w", encoding="utf-8-sig", newline="\r\n") as f:
        f.write(txt)
    print("lines:", len(L))


main()
