# -*- coding: utf-8 -*-
# 2026-12-28 三次改版：快捷操作页 —— 按工位把「拍照 + 回待料位」合成一张卡（整份重写 Control_QuickOpe.Designer.cs）
#   用户要求：「拍照和移动到待料位置放到一起，方便操作；按照工位 拍照 + 移动到待料位置」。
#
#   页签 1「左工位（A 转盘 · A3~A6 各工位）」：一张工位卡 = 该工位全部拍照按钮 + 一个「回待料位」按钮（Z→WaitZ）
#       A3 卡：A3Glue.UpPhotoX/Y/Z 拍照 + Z→A3Glue.WaitZ
#       A4 卡：A4Ball.FeedPhotoAvoidX 复检拍照 / A4Ball.CheckPhotoX 装后检测拍照 + Z→A4Ball.WaitZ
#       A5 卡：A5Lens.UpPhotoX/Y/Z / DownPhotoX/Y/Z 上/下相机拍照 + Z→A5Lens.WaitZ
#       A6 卡：A6Grease.UpPhotoX/Y/Z（Y→0）拍照 + Z→A6Grease.WaitZ
#   页签 2「右工位（B 转盘 · B2/B4/B5/B6/B8 各工位）」：
#       B2 卡：无相机，仅「回待料位」（Z→B2Filp.WaitZ）
#       B4 卡：复检 FeedPhotoAvoidX / 引导 GuidPhotoX+GuidPhotoZ / 装后检测 CheckPhotoX+CheckPhotoZ + Z→B4Ball.WaitZ
#       B5 卡：上相机 UpPhotoX/Y/Z / 下相机 DownPhotoX/Y/R/Z + Z→B5Assembly.WaitZ
#       B6 卡：B6Grease.UpPhotoX/Z（Y→0）拍照 + Z→B6Grease.WaitZ
#       B8 卡：无相机，仅「回待料位」（Z→B8Filp.WaitZ）
#   页签 3「左右 Tray 盘上料（A 上料 / B 下料）」：
#       A 侧：1/2/3 号吸嘴卡 = 下相机拍照 + 「回待料高度」（各吸头各自 Wait 高度）；Tray 盘拍照卡（无待料位参数，单按钮）；
#             A1 上料搬运 · 三吸头回安全高度（单按钮）
#       B 侧：同结构。
#   改前左右页的「二、各工位等待位」分组与 Tray 页的「三吸头回等待高度」卡已并入各工位/各吸头卡（独立卡删除）。
#
#   布局：卡片 540×112，3 列一行；每张卡底部按钮按个数均分 516 宽（间隔 10）；6 张/5 张/4 张卡都 2 行内放完。
import os

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1228"
DIR = os.path.join(ROOT, "MainCode", "03—FormStation")
DS = os.path.join(DIR, "Control_QuickOpe.Designer.cs")

SIDE_STYLE = {
    "L": dict(card_bg=(245, 249, 253), title_fg=(26, 52, 84), btn_bg=(214, 230, 246), btn_border=(120, 155, 195),
              flow_bg=(238, 246, 253), status_fg=(40, 40, 40), group_fg=(26, 52, 84),
              page1=(195, 216, 236), page2=(234, 242, 250)),
    "R": dict(card_bg=(253, 248, 241), title_fg=(86, 54, 12), btn_bg=(246, 222, 192), btn_border=(175, 135, 85),
              flow_bg=(252, 245, 235), status_fg=(70, 45, 15), group_fg=(86, 54, 12),
              page1=(240, 215, 180), page2=(252, 242, 228)),
    "T": dict(card_bg=(245, 249, 253), title_fg=(26, 52, 84), btn_bg=(214, 230, 246), btn_border=(120, 155, 195),
              flow_bg=(244, 247, 251), status_fg=(40, 40, 40), group_fg=(36, 58, 90),
              page1=(206, 215, 228), page2=(238, 242, 248)),
}

# ---------------- 工位卡（key, 标题, 说明, [(按钮后缀, 按钮文字), ...]） ----------------
# 按钮控件名 = "btn" + key + 后缀（后缀 "" 即不加）
LEFT_CARDS = [
    ("LA3", "A3 下层涂脂（涂脂检测上相机）",
     "拍照 X/Y/Z→UpPhotoX/Y/Z；待料位 Z→A3Glue.WaitZ",
     [("Cam", "到拍照位"), ("Wait", "回待料位")]),
    ("LA4", "A4 装珠（供料/取料复检 + 装后检测相机）",
     "复检 X→FeedPhotoAvoidX；装后 X→CheckPhotoX；待料位 Z→A4Ball.WaitZ",
     [("FeedCam", "复检拍照"), ("CheckCam", "装后检测拍照"), ("Wait", "回待料位")]),
    ("LA5", "A5 组装镜头（上相机 + 下相机 G2）",
     "上/下相机 X/Y/Z→UpPhoto / DownPhoto；待料位 Z→A5Lens.WaitZ",
     [("UpCam", "上相机拍照"), ("DownCam", "下相机拍照"), ("Wait", "回待料位")]),
    ("LA6", "A6 上层涂脂（涂脂上相机）",
     "拍照 X→UpPhotoX，Y→0，Z→UpPhotoZ；待料位 Z→A6Grease.WaitZ",
     [("Cam", "到拍照位"), ("Wait", "回待料位")]),
]

RIGHT_CARDS = [
    ("RB2", "B2 后盖翻转（无相机 · 仅待料位）",
     "待料位 Z→B2Filp.WaitZ",
     [("Wait", "回待料位")]),
    ("RB4", "B4 装珠（复检 + 引导 + 装后检测相机）",
     "复检→FeedPhotoAvoidX；引导→GuidPhotoX/Z；装后→CheckPhotoX/Z；待料→WaitZ",
     [("FeedCam", "复检拍照"), ("GuidCam", "引导拍照"), ("CheckCam", "装后检测"), ("Wait", "回待料位")]),
    ("RB5", "B5 组装底盖（上相机 + 下相机，含R）",
     "上相机→UpPhoto；下相机→DownPhotoX/Y/R/Z；待料 Z→B5Assembly.WaitZ",
     [("UpCam", "上相机拍照"), ("DownCam", "下相机拍照"), ("Wait", "回待料位")]),
    ("RB6", "B6 组装涂胶（涂胶上相机）",
     "拍照 X→UpPhotoX，Y→0，Z→UpPhotoZ；待料位 Z→B6Grease.WaitZ",
     [("Cam", "到拍照位"), ("Wait", "回待料位")]),
    ("RB8", "B8 半成品翻转（无相机 · 仅待料位）",
     "待料位 Z→B8Filp.WaitZ",
     [("Wait", "回待料位")]),
]

TRAY_LEFT = [
    ("LTray1", "A1 上料 · 1号外壳夹爪（左搬运Z2）",
     "拍照 X/Y→LShellR，Z/R→FeedDownPhoto[1]；待料 Z→GripLeftWaitZ",
     [("", "到拍照位"), ("Wait", "回待料高度")]),
    ("LTray2", "A1 上料 · 2号G2吸头（左搬运Z3）",
     "拍照 X/Y→LG2R，Z/R→FeedDownPhoto[2]；待料 Z→G2TipWaitZ",
     [("", "到拍照位"), ("Wait", "回待料高度")]),
    ("LTray3", "A1 上料 · 3号G3吸头（左搬运Z4）",
     "拍照 X/Y→LG3R，Z/R→FeedDownPhoto[3]；待料 Z→LensTipWaitZ",
     [("", "到拍照位"), ("Wait", "回待料高度")]),
    ("LTrayPhoto", "拍照 Tray 盘（左搬运Z1 · 选Tray+穴位）",
     "先X/Y到穴位拍照位，再Z到拍照Z",
     [("", "一键到Tray拍照位")]),
    ("LTraySafe", "A1 上料搬运 · 三吸头回安全高度",
     "Z2/Z3/Z4→安全高度(GripLeftSafeZ等)",
     [("", "回安全高度")]),
]
TRAY_RIGHT = [
    ("RTray1", "B1 下料 · 1号G3吸头（右搬运Z1）",
     "拍照 X/Y→RG3R，Z/R→UnFeedDownPhoto[1]；待料 Z→LensTipWaitZ",
     [("", "到拍照位"), ("Wait", "回待料高度")]),
    ("RTray2", "B1 下料 · 2号成品夹爪（右搬运Z2）",
     "拍照 X/Y→RProR，Z/R→UnFeedDownPhoto[2]；待料 Z→GripWaitZ",
     [("", "到拍照位"), ("Wait", "回待料高度")]),
    ("RTray3", "B1 下料 · 3号底盖吸嘴（右搬运Z3）",
     "拍照 X/Y→RCapR，Z/R→UnFeedDownPhoto[3]；待料 Z→CapTipWaitZ",
     [("", "到拍照位"), ("Wait", "回待料高度")]),
    ("RTrayPhoto", "拍照 Tray 盘（右搬运Z4 · 选Tray+穴位）",
     "先X/Y到穴位拍照位，再Z到拍照Z",
     [("", "一键到Tray拍照位")]),
    ("RTraySafe", "B1 下料搬运 · 三吸头回安全高度",
     "Z1/Z2/Z3→安全高度(LensTipSafeZ等)",
     [("", "回安全高度")]),
]

TRAY_ITEMS = {
    "L": ["外壳Tray（A1上料）", "镜头Tray（G2基准）", "镜头Tray（G3基准）"],
    "R": ["成品Tray（G3下料）", "成品Tray（成品下料）", "底盖Tray（拍照）"],
}

# ---------------- 几何 ----------------
CARD_W, CARD_H = 540, 112
CARD_MX, CARD_MY = 7, 6
FLOW_X, FLOW_W, FLOW_H = 20, 1700, 250
ROW1_LBL_Y, ROW1_FLOW_Y = 8, 42
ROW2_LBL_Y, ROW2_FLOW_Y = 298, 332
NOTE_Y_ONE, NOTE_Y_TWO = 314, 588   # 单组页说明行紧贴 flow（292+22）
STATUS_Y = 623
PAD_L = 12
INNER_W = CARD_W - 2 * PAD_L    # 516
BTN_GAP = 10


def argb(rgb):
    return ("System.Drawing.Color.FromArgb(((int)(((byte)(%d)))), ((int)(((byte)(%d)))), ((int)(((byte)(%d)))))"
            % (rgb[0], rgb[1], rgb[2]))


def cs_str(s):
    return '"' + s.replace('\\', '\\\\').replace('"', '\\"') + '"'


def btn_widths(n):
    base = (INNER_W - BTN_GAP * (n - 1)) // n
    ws = [base] * n
    ws[-1] += INNER_W - BTN_GAP * (n - 1) - base * n
    return ws


PAGES = [
    dict(
        key="Left", page="tabPage_QuickLeft", item="tabItem_QuickLeft", tab_idx=0, pal="L",
        tab_text="左工位（A 转盘 · A3~A6 各工位）", tab_fg=(26, 52, 84),
        groups=[
            dict(lbl="lblGroupPhotoLeft",
                 lbl_text="一、各工位：拍照 + 回待料位（A3 / A4 / A5 / A6；一张卡 = 该工位全部拍照按钮 + 一键回待料位 Z=WaitZ）",
                 lbl_fg=(26, 52, 84), flow="flowPhotoLeft", flow_pal="L", cards=LEFT_CARDS, card_pal="L"),
        ],
        note="lblNoteLeft",
        note_text="注：每张工位卡 = 该工位的「到拍照位」按钮 + 「回待料位」按钮（Z 回该工位 WaitZ，原独立等待位卡已并入本卡）；"
                  "拍照位来自 StationPara.ini 各工位参数页。执行前会弹窗确认，执行期间全部按钮禁用。",
        status="lblStatusLeft", status_fg=(40, 40, 40),
    ),
    dict(
        key="Right", page="tabPage_QuickRight", item="tabItem_QuickRight", tab_idx=1, pal="R",
        tab_text="右工位（B 转盘 · B2/B4/B5/B6/B8 各工位）", tab_fg=(86, 54, 12),
        groups=[
            dict(lbl="lblGroupPhotoRight",
                 lbl_text="一、各工位：拍照 + 回待料位（B4 / B5 / B6 相机 + B2 / B8 翻转工位；一张卡 = 该工位全部拍照按钮 + 一键回待料位 Z=WaitZ）",
                 lbl_fg=(86, 54, 12), flow="flowPhotoRight", flow_pal="R", cards=RIGHT_CARDS, card_pal="R"),
        ],
        note="lblNoteRight",
        note_text="注：B4/B5/B6 拍照位来自 StationPara.ini 各工位参数页；B2/B8 无相机，卡片只保留「回待料位」；"
                  "B7 固化检测相机为固定相机（无运动轴），不在此列。执行前会弹窗确认，执行期间全部按钮禁用。",
        status="lblStatusRight", status_fg=(70, 45, 15),
    ),
    dict(
        key="Tray", page="tabPage_QuickTray", item="tabItem_QuickTray", tab_idx=2, pal="T",
        tab_text="左右 Tray 盘上料（A 上料 / B 下料 · 三吸头拍照 / 待料高度 / Tray 拍照）", tab_fg=(36, 58, 90),
        groups=[
            dict(lbl="lblGroupTrayLeft",
                 lbl_text="一、A 侧 Tray 盘上料（左搬运三吸头）：下相机拍照 + 各吸头回待料高度 + Tray 盘拍照 + 三吸头回安全高度",
                 lbl_fg=(26, 52, 84), flow="flowTrayLeft", flow_pal="L", cards=TRAY_LEFT, card_pal="L"),
            dict(lbl="lblGroupTrayRight",
                 lbl_text="二、B 侧 Tray 盘下料（右搬运三吸头）：下相机拍照 + 各吸头回待料高度 + Tray 盘拍照 + 三吸头回安全高度",
                 lbl_fg=(86, 54, 12), flow="flowTrayRight", flow_pal="R", cards=TRAY_RIGHT, card_pal="R"),
        ],
        note="lblNoteTray",
        note_text="注：三吸嘴下相机拍照位的 X/Y 来自旋转中心页、Z/R 来自 PickPutPara.ini；「回待料高度」= 该吸头回自己的等待高度；"
                  "Tray 盘拍照卡无待料位参数，只含到拍照位；「回安全高度」= 三吸头同时回安全高度（XY 允许移动的最低高度）。执行前会弹窗确认。",
        status="lblStatusTray", status_fg=(40, 40, 40),
    ),
]

# 规范化：每张卡的按钮 -> (控件名, 文字)，tray 卡判断
for pg in PAGES:
    for g in pg["groups"]:
        norm = []
        for key, title, desc, btns in g["cards"]:
            kind = "tray" if key.endswith("TrayPhoto") else "normal"
            btn_list = [("btn" + key + suf, text) for suf, text in btns]
            norm.append(dict(key=key, kind=kind, title=title, desc=desc, btns=btn_list))
        g["cards_n"] = norm

lines = []


def emit(s=""):
    lines.append(s)


def emit_card(card, side, index):
    key = card["key"]
    kind = card["kind"]
    st = SIDE_STYLE[side]
    pp = "p" + key
    tt = "lbl" + key + "T"
    dd = "lbl" + key + "D"

    emit("            // ")
    emit("            // " + pp)
    emit("            // ")
    emit("            this.%s.BackColor = %s;" % (pp, argb(st["card_bg"])))
    emit("            this.%s.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;" % pp)
    emit("            this.%s.Controls.Add(this.%s);" % (pp, tt))
    emit("            this.%s.Controls.Add(this.%s);" % (pp, dd))
    if kind == "tray":
        emit("            this.%s.Controls.Add(this.cmb%sTray);" % (pp, side))
        emit("            this.%s.Controls.Add(this.lbl%sTrayCell);" % (pp, side))
        emit("            this.%s.Controls.Add(this.num%sTray);" % (pp, side))
    for bname, btext in card["btns"]:
        emit("            this.%s.Controls.Add(this.%s);" % (pp, bname))
    emit("            this.%s.Location = new System.Drawing.Point(8, 7);" % pp)
    emit("            this.%s.Margin = new System.Windows.Forms.Padding(%d, %d, %d, %d);" % (pp, CARD_MX, CARD_MY, CARD_MX, CARD_MY))
    emit("            this.%s.Name = \"%s\";" % (pp, pp))
    emit("            this.%s.Size = new System.Drawing.Size(%d, %d);" % (pp, CARD_W, CARD_H))
    emit("            this.%s.TabIndex = %d;" % (pp, index))

    # 标题
    emit("            // ")
    emit("            // " + tt)
    emit("            // ")
    emit("            this.%s.AutoEllipsis = true;" % tt)
    emit("            this.%s.BackColor = System.Drawing.Color.Transparent;" % tt)
    emit("            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 11F, System.Drawing.FontStyle.Bold);" % tt)
    emit("            this.%s.ForeColor = %s;" % (tt, argb(st["title_fg"])))
    emit("            this.%s.Location = new System.Drawing.Point(%d, 5);" % (tt, PAD_L))
    emit("            this.%s.Name = \"%s\";" % (tt, tt))
    emit("            this.%s.Size = new System.Drawing.Size(%d, 24);" % (tt, INNER_W))
    emit("            this.%s.TabIndex = 0;" % tt)
    emit("            this.%s.Text = %s;" % (tt, cs_str(card["title"])))

    # 说明
    emit("            // ")
    emit("            // " + dd)
    emit("            // ")
    emit("            this.%s.AutoEllipsis = true;" % dd)
    emit("            this.%s.BackColor = System.Drawing.Color.Transparent;" % dd)
    if kind == "tray":
        emit("            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 9F);" % dd)
        emit("            this.%s.Location = new System.Drawing.Point(%d, 29);" % (dd, PAD_L))
        emit("            this.%s.Size = new System.Drawing.Size(%d, 18);" % (dd, INNER_W))
    else:
        emit("            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 9.5F);" % dd)
        emit("            this.%s.Location = new System.Drawing.Point(%d, 31);" % (dd, PAD_L))
        emit("            this.%s.Size = new System.Drawing.Size(%d, 20);" % (dd, INNER_W))
    emit("            this.%s.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));" % dd)
    emit("            this.%s.Name = \"%s\";" % (dd, dd))
    emit("            this.%s.TabIndex = 1;" % dd)
    emit("            this.%s.Text = %s;" % (dd, cs_str(card["desc"])))

    if kind == "tray":
        # 下拉框
        emit("            // ")
        emit("            // cmb%sTray" % side)
        emit("            // ")
        emit("            this.cmb%sTray.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;" % side)
        emit("            this.cmb%sTray.Font = new System.Drawing.Font(\"微软雅黑\", 9.5F);" % side)
        emit("            this.cmb%sTray.FormattingEnabled = true;" % side)
        emit("            this.cmb%sTray.Items.AddRange(new object[] {" % side)
        items = TRAY_ITEMS[side]
        for i, it in enumerate(items):
            suffix = "," if i < len(items) - 1 else "});"
            emit("            %s%s" % (cs_str(it), suffix))
        emit("            this.cmb%sTray.Location = new System.Drawing.Point(%d, 48);" % (side, PAD_L))
        emit("            this.cmb%sTray.Name = \"cmb%sTray\";" % (side, side))
        emit("            this.cmb%sTray.Size = new System.Drawing.Size(380, 26);" % side)
        emit("            this.cmb%sTray.TabIndex = 2;" % side)
        # 穴位标签
        emit("            // ")
        emit("            // lbl%sTrayCell" % side)
        emit("            // ")
        emit("            this.lbl%sTrayCell.AutoSize = true;" % side)
        emit("            this.lbl%sTrayCell.BackColor = System.Drawing.Color.Transparent;" % side)
        emit("            this.lbl%sTrayCell.Font = new System.Drawing.Font(\"微软雅黑\", 9.5F);" % side)
        emit("            this.lbl%sTrayCell.Location = new System.Drawing.Point(400, 52);" % side)
        emit("            this.lbl%sTrayCell.Name = \"lbl%sTrayCell\";" % (side, side))
        emit("            this.lbl%sTrayCell.Size = new System.Drawing.Size(32, 17);" % side)
        emit("            this.lbl%sTrayCell.TabIndex = 3;" % side)
        emit("            this.lbl%sTrayCell.Text = \"穴位\";" % side)
        # 穴位数字框
        emit("            // ")
        emit("            // num%sTray" % side)
        emit("            // ")
        emit("            this.num%sTray.Font = new System.Drawing.Font(\"微软雅黑\", 10F);" % side)
        emit("            this.num%sTray.Location = new System.Drawing.Point(434, 44);" % side)
        emit("            this.num%sTray.Maximum = new decimal(new int[] {" % side)
        emit("            200,")
        emit("            0,")
        emit("            0,")
        emit("            0});")
        emit("            this.num%sTray.Minimum = new decimal(new int[] {" % side)
        emit("            1,")
        emit("            0,")
        emit("            0,")
        emit("            0});")
        emit("            this.num%sTray.Name = \"num%sTray\";" % (side, side))
        emit("            this.num%sTray.Size = new System.Drawing.Size(58, 26);" % side)
        emit("            this.num%sTray.TabIndex = 4;" % side)
        emit("            this.num%sTray.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;" % side)
        emit("            this.num%sTray.Value = new decimal(new int[] {" % side)
        emit("            1,")
        emit("            0,")
        emit("            0,")
        emit("            0});")

    # 按钮（1 个或多个，按个数均分 INNER_W）
    if kind == "tray":
        bname, btext = card["btns"][0]
        blist = [(bname, btext, PAD_L, 78, INNER_W, 28, 5)]
    else:
        ws = btn_widths(len(card["btns"]))
        blist = []
        x = PAD_L
        for i, (bname, btext) in enumerate(card["btns"]):
            blist.append((bname, btext, x, 64, ws[i], 36, 2 + i))
            x += ws[i] + BTN_GAP
    assert kind == "tray" or len(card["btns"]) == 1 or blist[-1][2] + blist[-1][4] == PAD_L + INNER_W

    for bname, btext, bx, by, bw, bh, btab in blist:
        emit("            // ")
        emit("            // " + bname)
        emit("            // ")
        emit("            this.%s.BackColor = %s;" % (bname, argb(st["btn_bg"])))
        emit("            this.%s.Cursor = System.Windows.Forms.Cursors.Hand;" % bname)
        emit("            this.%s.FlatAppearance.BorderColor = %s;" % (bname, argb(st["btn_border"])))
        emit("            this.%s.FlatStyle = System.Windows.Forms.FlatStyle.Flat;" % bname)
        emit("            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", %s);" % (bname, "10F" if bw < 140 else "11F"))
        emit("            this.%s.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));" % bname)
        emit("            this.%s.Location = new System.Drawing.Point(%d, %d);" % (bname, bx, by))
        emit("            this.%s.Name = \"%s\";" % (bname, bname))
        emit("            this.%s.Size = new System.Drawing.Size(%d, %d);" % (bname, bw, bh))
        emit("            this.%s.TabIndex = %d;" % (bname, btab))
        emit("            this.%s.Text = %s;" % (bname, cs_str(btext)))
        emit("            this.%s.UseVisualStyleBackColor = false;" % bname)
        emit("            this.%s.Click += new System.EventHandler(this.ShortcutButton_Click);" % bname)


def decl_fields():
    for pg in PAGES:
        emit("        private DevComponents.DotNetBar.TabControlPanel %s;" % pg["page"])
        emit("        private DevComponents.DotNetBar.TabItem %s;" % pg["item"])
    emit("        private DevComponents.DotNetBar.TabControl tabControl_Quick;")
    for pg in PAGES:
        for g in pg["groups"]:
            emit("        private System.Windows.Forms.Label %s;" % g["lbl"])
        emit("        private System.Windows.Forms.Label %s;" % pg["note"])
        emit("        private System.Windows.Forms.Label %s;" % pg["status"])
    for pg in PAGES:
        for g in pg["groups"]:
            emit("        private System.Windows.Forms.FlowLayoutPanel %s;" % g["flow"])
    for pg in PAGES:
        for g in pg["groups"]:
            for card in g["cards_n"]:
                key = card["key"]
                emit("        private System.Windows.Forms.Panel p%s;" % key)
                emit("        private System.Windows.Forms.Label lbl%sT;" % key)
                emit("        private System.Windows.Forms.Label lbl%sD;" % key)
                if card["kind"] == "tray":
                    side = "L" if key.startswith("L") else "R"
                    emit("        private System.Windows.Forms.ComboBox cmb%sTray;" % side)
                    emit("        private System.Windows.Forms.NumericUpDown num%sTray;" % side)
                    emit("        private System.Windows.Forms.Label lbl%sTrayCell;" % side)
                for bname, btext in card["btns"]:
                    emit("        private System.Windows.Forms.Button %s;" % bname)


def instantiate():
    emit("            this.components = new System.ComponentModel.Container();")
    emit("            this.tabControl_Quick = new DevComponents.DotNetBar.TabControl();")
    for pg in PAGES:
        emit("            this.%s = new DevComponents.DotNetBar.TabControlPanel();" % pg["page"])
        emit("            this.%s = new DevComponents.DotNetBar.TabItem(this.components);" % pg["item"])
    for pg in PAGES:
        for g in pg["groups"]:
            emit("            this.%s = new System.Windows.Forms.Label();" % g["lbl"])
        emit("            this.%s = new System.Windows.Forms.Label();" % pg["note"])
        emit("            this.%s = new System.Windows.Forms.Label();" % pg["status"])
    for pg in PAGES:
        for g in pg["groups"]:
            emit("            this.%s = new System.Windows.Forms.FlowLayoutPanel();" % g["flow"])
    for pg in PAGES:
        for g in pg["groups"]:
            for card in g["cards_n"]:
                key = card["key"]
                emit("            this.p%s = new System.Windows.Forms.Panel();" % key)
                emit("            this.lbl%sT = new System.Windows.Forms.Label();" % key)
                emit("            this.lbl%sD = new System.Windows.Forms.Label();" % key)
                for bname, btext in card["btns"]:
                    emit("            this.%s = new System.Windows.Forms.Button();" % bname)
                if card["kind"] == "tray":
                    side = "L" if key.startswith("L") else "R"
                    emit("            this.cmb%sTray = new System.Windows.Forms.ComboBox();" % side)
                    emit("            this.num%sTray = new System.Windows.Forms.NumericUpDown();" % side)
                    emit("            this.lbl%sTrayCell = new System.Windows.Forms.Label();" % side)


# ======================= 组装 =======================
emit("namespace AttachMachine")
emit("{")
emit("    partial class Control_QuickOpe")
emit("    {")
emit("        /// <summary> ")
emit("        /// 必需的设计器变量。")
emit("        /// </summary>")
emit("        private System.ComponentModel.IContainer components = null;")
emit("")
emit("        //===== 2026-12-28 三次改版：按工位把「拍照 + 回待料位」合成一张工位卡（用户要求方便操作）——")
emit("        //      页签 1/2：每工位一张卡（A3/A4/A5/A6、B2/B4/B5/B6/B8），卡内底部按钮 = 该工位全部拍照位 + 一个「回待料位」；")
emit("        //      原独立「各工位等待位」分组取消（flowWaitLeft/flowWaitRight、lblGroupWait* 已删）;")
emit("        //      页签 3「左右 Tray 盘上料」：每吸嘴卡 = 到拍照位 + 回待料高度，Tray 拍照卡 + 三吸头回安全高度各自单卡；")
emit("        //      卡片仍 540×112、3 列一行，按钮按个数均分 516 宽（间隔 10）=====")
decl_fields()
emit("")
emit("        /// <summary> ")
emit("        /// 清理所有正在使用的资源。")
emit("        /// </summary>")
emit("        /// <param name=\"disposing\">如果应释放托管资源，为 true；否则为 false。</param>")
emit("        protected override void Dispose(bool disposing)")
emit("        {")
emit("            if (disposing && (components != null))")
emit("            {")
emit("                components.Dispose();")
emit("            }")
emit("            base.Dispose(disposing);")
emit("        }")
emit("")
emit("        #region 组件设计器生成的代码")
emit("")
emit("        /// <summary> ")
emit("        /// 设计器支持所需的方法 - 不要修改")
emit("        /// 使用代码编辑器修改此方法的内容。")
emit("        /// </summary>")
emit("        private void InitializeComponent()")
emit("        {")
instantiate()
emit("            ((System.ComponentModel.ISupportInitialize)(this.tabControl_Quick)).BeginInit();")
emit("            this.tabControl_Quick.SuspendLayout();")
for pg in PAGES:
    emit("            this.%s.SuspendLayout();" % pg["page"])
    for g in pg["groups"]:
        emit("            this.%s.SuspendLayout();" % g["flow"])
        for card in g["cards_n"]:
            emit("            this.p%s.SuspendLayout();" % card["key"])
            if card["kind"] == "tray":
                side = "L" if card["key"].startswith("L") else "R"
                emit("            ((System.ComponentModel.ISupportInitialize)(this.num%sTray)).BeginInit();" % side)
emit("            this.SuspendLayout();")
emit("")

# tabControl
emit("            // ")
emit("            // tabControl_Quick")
emit("            // ")
emit("            this.tabControl_Quick.BackColor = System.Drawing.Color.White;")
emit("            this.tabControl_Quick.CanReorderTabs = false;")
for pg in reversed(PAGES):
    emit("            this.tabControl_Quick.Controls.Add(this.%s);" % pg["page"])
emit("            this.tabControl_Quick.Dock = System.Windows.Forms.DockStyle.Fill;")
emit("            this.tabControl_Quick.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));")
emit("            this.tabControl_Quick.Location = new System.Drawing.Point(0, 0);")
emit("            this.tabControl_Quick.Name = \"tabControl_Quick\";")
emit("            this.tabControl_Quick.SelectedTabFont = new System.Drawing.Font(\"宋体\", 12F, System.Drawing.FontStyle.Bold);")
emit("            this.tabControl_Quick.SelectedTabIndex = 0;")
emit("            this.tabControl_Quick.Size = new System.Drawing.Size(1753, 698);")
emit("            this.tabControl_Quick.TabIndex = 0;")
emit("            this.tabControl_Quick.TabLayoutType = DevComponents.DotNetBar.eTabLayoutType.FixedWithNavigationBox;")
for pg in PAGES:
    emit("            this.tabControl_Quick.Tabs.Add(this.%s);" % pg["item"])
emit("            this.tabControl_Quick.Text = \"快捷操作\";")
emit("")

for pg in PAGES:
    st = SIDE_STYLE[pg["pal"]]
    page = pg["page"]
    emit("            // ")
    emit("            // " + page)
    emit("            // ")
    for g in pg["groups"]:
        emit("            this.%s.Controls.Add(this.%s);" % (page, g["lbl"]))
        emit("            this.%s.Controls.Add(this.%s);" % (page, g["flow"]))
    emit("            this.%s.Controls.Add(this.%s);" % (page, pg["note"]))
    emit("            this.%s.Controls.Add(this.%s);" % (page, pg["status"]))
    emit("            this.%s.DisabledBackColor = System.Drawing.Color.Empty;" % page)
    emit("            this.%s.Dock = System.Windows.Forms.DockStyle.Fill;" % page)
    emit("            this.%s.Location = new System.Drawing.Point(0, 36);" % page)
    emit("            this.%s.Name = \"%s\";" % (page, page))
    emit("            this.%s.Padding = new System.Windows.Forms.Padding(1);" % page)
    emit("            this.%s.Size = new System.Drawing.Size(1753, 662);" % page)
    emit("            this.%s.Style.BackColor1.Color = %s;" % (page, argb(st["page1"])))
    emit("            this.%s.Style.BackColor2.Color = %s;" % (page, argb(st["page2"])))
    emit("            this.%s.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;" % page)
    emit("            this.%s.Style.BorderSide = ((DevComponents.DotNetBar.eBorderSide)(((DevComponents.DotNetBar.eBorderSide.Left | DevComponents.DotNetBar.eBorderSide.Right) " % page)
    emit("            | DevComponents.DotNetBar.eBorderSide.Bottom)));")
    emit("            this.%s.Style.GradientAngle = -90;" % page)
    emit("            this.%s.TabIndex = %d;" % (page, pg["tab_idx"]))
    emit("            this.%s.TabItem = this.%s;" % (page, pg["item"]))

    for gi, g in enumerate(pg["groups"]):
        lbl_y = ROW1_LBL_Y if gi == 0 else ROW2_LBL_Y
        flow_y = ROW1_FLOW_Y if gi == 0 else ROW2_FLOW_Y
        lbl = g["lbl"]
        flow = g["flow"]
        fst = SIDE_STYLE[g["flow_pal"]]

        emit("            // ")
        emit("            // " + lbl)
        emit("            // ")
        emit("            this.%s.AutoSize = true;" % lbl)
        emit("            this.%s.BackColor = System.Drawing.Color.Transparent;" % lbl)
        emit("            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 14F, System.Drawing.FontStyle.Bold);" % lbl)
        emit("            this.%s.ForeColor = %s;" % (lbl, argb(g["lbl_fg"])))
        emit("            this.%s.Location = new System.Drawing.Point(22, %d);" % (lbl, lbl_y))
        emit("            this.%s.Name = \"%s\";" % (lbl, lbl))
        emit("            this.%s.Size = new System.Drawing.Size(1054, 31);" % lbl)
        emit("            this.%s.TabIndex = %d;" % (lbl, gi * 2))
        emit("            this.%s.Text = %s;" % (lbl, cs_str(g["lbl_text"])))

        emit("            // ")
        emit("            // " + flow)
        emit("            // ")
        for card in g["cards_n"]:
            emit("            this.%s.Controls.Add(this.p%s);" % (flow, card["key"]))
        emit("            this.%s.BackColor = %s;" % (flow, argb(fst["flow_bg"])))
        emit("            this.%s.Location = new System.Drawing.Point(%d, %d);" % (flow, FLOW_X, flow_y))
        emit("            this.%s.Name = \"%s\";" % (flow, flow))
        emit("            this.%s.Size = new System.Drawing.Size(%d, %d);" % (flow, FLOW_W, FLOW_H))
        emit("            this.%s.TabIndex = %d;" % (flow, gi * 2 + 1))

        for i, card in enumerate(g["cards_n"]):
            emit_card(card, g["card_pal"], i)

    note = pg["note"]
    emit("            // ")
    emit("            // " + note)
    emit("            // ")
    emit("            this.%s.AutoEllipsis = true;" % note)
    emit("            this.%s.BackColor = System.Drawing.Color.Transparent;" % note)
    emit("            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 9F);" % note)
    emit("            this.%s.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));" % note)
    note_y = NOTE_Y_ONE if len(pg["groups"]) == 1 else NOTE_Y_TWO
    emit("            this.%s.Location = new System.Drawing.Point(24, %d);" % (note, note_y))
    emit("            this.%s.Name = \"%s\";" % (note, note))
    emit("            this.%s.Size = new System.Drawing.Size(1700, 22);" % note)
    emit("            this.%s.TabIndex = 4;" % note)
    emit("            this.%s.Text = %s;" % (note, cs_str(pg["note_text"])))

    status = pg["status"]
    emit("            // ")
    emit("            // " + status)
    emit("            // ")
    emit("            this.%s.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) " % status)
    emit("            | System.Windows.Forms.AnchorStyles.Right)));")
    emit("            this.%s.AutoEllipsis = true;" % status)
    emit("            this.%s.BackColor = System.Drawing.Color.Transparent;" % status)
    emit("            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 12F);" % status)
    emit("            this.%s.ForeColor = %s;" % (status, argb(pg["status_fg"])))
    emit("            this.%s.Location = new System.Drawing.Point(22, %d);" % (status, STATUS_Y))
    emit("            this.%s.Name = \"%s\";" % (status, status))
    emit("            this.%s.Size = new System.Drawing.Size(1702, 30);" % status)
    emit("            this.%s.TabIndex = 5;" % status)
    emit("            this.%s.Text = \"状态：就绪\";" % status)

    item = pg["item"]
    emit("            // ")
    emit("            // " + item)
    emit("            // ")
    emit("            this.%s.AttachedControl = this.%s;" % (item, page))
    emit("            this.%s.BackColor = %s;" % (item, argb(st["page1"])))
    emit("            this.%s.BackColor2 = %s;" % (item, argb(st["page2"])))
    emit("            this.%s.Name = \"%s\";" % (item, item))
    emit("            this.%s.Text = %s;" % (item, cs_str(pg["tab_text"])))
    emit("            this.%s.TextColor = %s;" % (item, argb(pg["tab_fg"])))
    emit("")

emit("            // ")
emit("            // Control_QuickOpe")
emit("            // ")
emit("            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);")
emit("            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;")
emit("            this.BackColor = System.Drawing.Color.White;")
emit("            this.Controls.Add(this.tabControl_Quick);")
emit("            this.Margin = new System.Windows.Forms.Padding(0);")
emit("            this.Name = \"Control_QuickOpe\";")
emit("            this.Size = new System.Drawing.Size(1753, 698);")
emit("            this.Load += new System.EventHandler(this.Control_QuickOpe_Load);")
emit("")
emit("            ((System.ComponentModel.ISupportInitialize)(this.tabControl_Quick)).EndInit();")
emit("            this.tabControl_Quick.ResumeLayout(false);")
for pg in PAGES:
    emit("            this.%s.ResumeLayout(false);" % pg["page"])
    emit("            this.%s.PerformLayout();" % pg["page"])
    for g in pg["groups"]:
        emit("            this.%s.ResumeLayout(false);" % g["flow"])
        for card in g["cards_n"]:
            emit("            this.p%s.ResumeLayout(false);" % card["key"])
            if card["kind"] == "tray":
                side = "L" if card["key"].startswith("L") else "R"
                emit("            this.p%s.PerformLayout();" % card["key"])
                emit("            ((System.ComponentModel.ISupportInitialize)(this.num%sTray)).EndInit();" % side)
emit("            this.ResumeLayout(false);")
emit("")
emit("        }")
emit("")
emit("        #endregion")
emit("    }")
emit("}")

text = "\r\n".join(lines) + "\r\n"
with open(DS, "w", encoding="utf-8-sig", newline="") as f:
    f.write(text)

# 打印按钮清单供核对
allb = []
for pg in PAGES:
    for g in pg["groups"]:
        for card in g["cards_n"]:
            for bname, btext in card["btns"]:
                allb.append(bname)
print("written", DS, len(lines), "lines; buttons", len(allb))
print(" ".join(allb))
