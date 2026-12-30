# -*- coding: utf-8 -*-
# 2026-12-25 快捷操作页改版（第2版脚本，干净重写）：
#   1) 全部控件静态摆在 Control_QuickOpe.Designer.cs（卡片 Panel / 标题 / 说明 / 按钮 / Tray 下拉 / 穴位数字框）
#   2) 左侧补齐第 3 张「3号G3吸头」，FlowLayoutPanel 加宽到 1700 保证 4 张卡一行放得下
#   3) 左右各加一张「拍照 Tray 盘」卡：下拉选 Tray 基准拍照点 + 数字框输穴位号
#   4) 同步改 Control_QuickOpe.cs：去掉 BuildShortcutCards()/BuildCards()（注释保留），改 RegisterShortcuts() + ShortcutButton_Click + BuildTrayPhotoShortcut
import os, re, shutil

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1225"
DIR = os.path.join(ROOT, "MainCode", "03—FormStation")
BAK = os.path.join(ROOT, ".workbuddy", "tmp", "bak_quickope_1225b")
CS = os.path.join(DIR, "Control_QuickOpe.cs")
DS = os.path.join(DIR, "Control_QuickOpe.Designer.cs")
os.makedirs(BAK, exist_ok=True)
for p in (CS, DS):
    b = os.path.join(BAK, os.path.basename(p))
    if not os.path.exists(b):
        shutil.copy2(p, b)

PHOTO_LEFT = [
    ("LPhoto1", "A1 上料 · 1号外壳夹爪（左搬运Z2）", "X/Y→LShellR，Z/R→FeedDownPhoto[1]", "一键到拍照位", False),
    ("LPhoto2", "A1 上料 · 2号G2吸头（左搬运Z3）", "X/Y→LG2R，Z/R→FeedDownPhoto[2]", "一键到拍照位", False),
    ("LPhoto3", "A1 上料 · 3号G3吸头（左搬运Z4）", "X/Y→LG3R，Z/R→FeedDownPhoto[3]", "一键到拍照位", False),
    ("LTrayPhoto", "拍照 Tray 盘（左搬运Z1 · 选Tray+穴位）", "先 X/Y 到 Tray 穴位拍照位，再 Z 到该基准点拍照 Z", "一键到Tray拍照位", True),
]
PHOTO_RIGHT = [
    ("RPhoto1", "B1 下料 · 1号G3吸头（右搬运Z1）", "X/Y→RG3R，Z/R→UnFeedDownPhoto[1]", "一键到拍照位", False),
    ("RPhoto2", "B1 下料 · 2号成品夹爪（右搬运Z2）", "X/Y→RProR，Z/R→UnFeedDownPhoto[2]", "一键到拍照位", False),
    ("RPhoto3", "B1 下料 · 3号底盖吸嘴（右搬运Z3）", "X/Y→RCapR，Z/R→UnFeedDownPhoto[3]", "一键到拍照位", False),
    ("RTrayPhoto", "拍照 Tray 盘（右搬运Z4 · 选Tray+穴位）", "先 X/Y 到 Tray 穴位拍照位，再 Z 到该基准点拍照 Z", "一键到Tray拍照位", True),
]
WAIT_LEFT = [
    ("LWait1", "A1 上料搬运 · 三吸头回等待高度", "Z2/Z3/Z4→等待高度(GripLeftWaitZ等)", "回等待高度", False),
    ("LWait2", "A1 上料搬运 · 三吸头回安全高度", "Z2/Z3/Z4→安全高度(GripLeftSafeZ等)", "回安全高度", False),
    ("LWait3", "A3 下层擦脂 · Z 回等待位", "左下层擦脂Z→A3Glue.WaitZ", "回等待位", False),
    ("LWait4", "A4 装珠 · Z 回等待位", "左装珠Z→A4Ball.WaitZ", "回等待位", False),
    ("LWait5", "A5 组装镜头 · Z 回等待位", "左组装Z→A5Lens.WaitZ", "回等待位", False),
    ("LWait6", "A6 上层涂脂 · Z 回等待位", "左上层涂脂Z→A6Grease.WaitZ", "回等待位", False),
]
WAIT_RIGHT = [
    ("RWait1", "B1 下料搬运 · 三吸头回等待高度", "Z1/Z2/Z3→等待高度(LensTipWaitZ等)", "回等待高度", False),
    ("RWait2", "B1 下料搬运 · 三吸头回安全高度", "Z1/Z2/Z3→安全高度(LensTipSafeZ等)", "回安全高度", False),
    ("RWait3", "B2 后盖翻转 · Z 回等待位", "右后盖翻转Z→B2Filp.WaitZ", "回等待位", False),
    ("RWait4", "B4 装珠 · Z 回等待位", "右装珠Z→B4Ball.WaitZ", "回等待位", False),
    ("RWait5", "B5 组装底盖 · Z 回等待位", "右组装Z→B5Assembly.WaitZ", "回等待位", False),
    ("RWait6", "B6 组成涂胶 · Z 回等待位", "右点胶Z→B6Grease.WaitZ", "回等待位", False),
    ("RWait7", "B8 半成品翻转 · Z 回等待位", "右半成品翻转Z→B8Filp.WaitZ", "回等待位", False),
]
TRAY_ITEMS = {
    "L": ["外壳Tray（A1 上料 · 外壳）", "镜头Tray（G2 拍照基准点）", "镜头Tray（G3 拍照基准点）"],
    "R": ["成品Tray（G3 下料基准点）", "成品Tray（成品下料拍照基准点）", "底盖Tray（拍照基准点）"],
}

CARD_W, CARD_H = 332, 118
FLOW_W = 1700
FLOW_PHOTO_Y, FLOW_PHOTO_H = 40, 136
FLOW_WAIT_Y, FLOW_WAIT_H = 212, 272
LBL_PHOTO_Y, LBL_WAIT_Y = 14, 184

fd = dict()
insts = []          # (name, ctor, type)
blocks = dict()     # name -> [lines]


def inst(name, ctor, typ):
    if name in fd:
        return
    fd[name] = typ
    insts.append((name, ctor, typ))


def B(name):
    if name not in blocks:
        blocks[name] = []
    return blocks[name]


def nl():
    return ""


def mk_card(card, is_left, idx):
    """生成一张卡片（Panel + 标题 + 说明 + 按钮 [+ Tray 下拉/穴位标签/数字框]），返回卡片属性块行"""
    key, title, desc, btn_text, is_tray = card
    side = key[0]                      # L / R
    pkey, tkey, dkey, bkey = "p" + key, "lbl" + key + "T", "lbl" + key + "D", "btn" + key
    ckey, nkey, lkey = "cmb" + side + "Tray", "num" + side + "Tray", "lbl" + side + "TrayCell"

    inst(pkey, "System.Windows.Forms.Panel()", "System.Windows.Forms.Panel")
    inst(tkey, "System.Windows.Forms.Label()", "System.Windows.Forms.Label")
    inst(dkey, "System.Windows.Forms.Label()", "System.Windows.Forms.Label")
    inst(bkey, "System.Windows.Forms.Button()", "System.Windows.Forms.Button")
    if is_tray:
        inst(ckey, "System.Windows.Forms.ComboBox()", "System.Windows.Forms.ComboBox")
        inst(nkey, "System.Windows.Forms.NumericUpDown()", "System.Windows.Forms.NumericUpDown")
        inst(lkey, "System.Windows.Forms.Label()", "System.Windows.Forms.Label")

    card_bg = "245, 249, 253" if is_left else "253, 248, 241"
    title_fg = "26, 52, 84" if is_left else "86, 54, 12"
    btn_bg = "214, 230, 246" if is_left else "246, 222, 192"
    btn_border = "120, 155, 195" if is_left else "175, 135, 85"

    # ---------------- 卡片容器 ----------------
    b = B(pkey)
    b += ["            // ",
          "            // " + pkey,
          "            // ",
          "            this.%s.BackColor = System.Drawing.Color.FromArgb(%s);" % (pkey, card_bg),
          "            this.%s.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;" % pkey,
          "            this.%s.Controls.Add(this.%s);" % (pkey, tkey),
          "            this.%s.Controls.Add(this.%s);" % (pkey, dkey)]
    if is_tray:
        b += ["            this.%s.Controls.Add(this.%s);" % (pkey, ckey),
              "            this.%s.Controls.Add(this.%s);" % (pkey, lkey),
              "            this.%s.Controls.Add(this.%s);" % (pkey, nkey)]
    b += ["            this.%s.Controls.Add(this.%s);" % (pkey, bkey),
          "            this.%s.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);" % pkey,
          "            this.%s.Name = \"%s\";" % (pkey, pkey),
          "            this.%s.Size = new System.Drawing.Size(%d, %d);" % (pkey, CARD_W, CARD_H),
          "            this.%s.TabIndex = %d;" % (pkey, idx),
          ""]

    # ---------------- 标题 ----------------
    b = B(tkey)
    b += ["            // ",
          "            // " + tkey,
          "            // ",
          "            this.%s.AutoEllipsis = true;" % tkey,
          "            this.%s.AutoSize = false;" % tkey,
          "            this.%s.BackColor = System.Drawing.Color.Transparent;" % tkey,
          "            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 9.5F, System.Drawing.FontStyle.Bold);" % tkey,
          "            this.%s.ForeColor = System.Drawing.Color.FromArgb(%s);" % (tkey, title_fg),
          "            this.%s.Location = new System.Drawing.Point(10, 6);" % tkey,
          "            this.%s.Name = \"%s\";" % (tkey, tkey),
          "            this.%s.Size = new System.Drawing.Size(310, 21);" % tkey,
          "            this.%s.TabIndex = 0;" % tkey,
          "            this.%s.Text = \"%s\";" % (tkey, title),
          ""]

    # ---------------- 说明 ----------------
    b = B(dkey)
    b += ["            // ",
          "            // " + dkey,
          "            // ",
          "            this.%s.AutoEllipsis = true;" % dkey,
          "            this.%s.AutoSize = false;" % dkey,
          "            this.%s.BackColor = System.Drawing.Color.Transparent;" % dkey,
          "            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 8F);" % dkey,
          "            this.%s.ForeColor = System.Drawing.Color.FromArgb(100, 100, 100);" % dkey,
          "            this.%s.Location = new System.Drawing.Point(10, 28);" % dkey,
          "            this.%s.Name = \"%s\";" % (dkey, dkey),
          "            this.%s.Size = new System.Drawing.Size(310, 18);" % dkey,
          "            this.%s.TabIndex = 1;" % dkey,
          "            this.%s.Text = \"%s\";" % (dkey, desc),
          ""]

    if is_tray:
        items = TRAY_ITEMS[side]
        # ---------------- Tray 下拉 ----------------
        b = B(ckey)
        b += ["            // ",
              "            // " + ckey,
              "            // ",
              "            this.%s.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;" % ckey,
              "            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 9F);" % ckey,
              "            this.%s.FormattingEnabled = true;" % ckey,
              "            this.%s.Items.AddRange(new object[] {" % ckey]
        for i, it in enumerate(items):
            b.append("            \"%s\"%s" % (it, "," if i < len(items) - 1 else ""))
        b += ["            });",
              "            this.%s.Location = new System.Drawing.Point(10, 52);" % ckey,
              "            this.%s.Name = \"%s\";" % (ckey, ckey),
              "            this.%s.Size = new System.Drawing.Size(196, 25);" % ckey,
              "            this.%s.TabIndex = 2;" % ckey,
              ""]
        # ---------------- “穴位”标签 ----------------
        b = B(lkey)
        b += ["            // ",
              "            // " + lkey,
              "            // ",
              "            this.%s.AutoSize = true;" % lkey,
              "            this.%s.BackColor = System.Drawing.Color.Transparent;" % lkey,
              "            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 9F);" % lkey,
              "            this.%s.Location = new System.Drawing.Point(212, 56);" % lkey,
              "            this.%s.Name = \"%s\";" % (lkey, lkey),
              "            this.%s.TabIndex = 3;" % lkey,
              "            this.%s.Text = \"穴位\";" % lkey,
              ""]
        # ---------------- 穴位数字框 ----------------
        b = B(nkey)
        b += ["            // ",
              "            // " + nkey,
              "            // ",
              "            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 9F);" % nkey,
              "            this.%s.Location = new System.Drawing.Point(250, 51);" % nkey,
              "            this.%s.Maximum = new decimal(new int[] {" % nkey,
              "            200,",
              "            0,",
              "            0,",
              "            0});",
              "            this.%s.Minimum = new decimal(new int[] {" % nkey,
              "            1,",
              "            0,",
              "            0,",
              "            0});",
              "            this.%s.Name = \"%s\";" % (nkey, nkey),
              "            this.%s.Size = new System.Drawing.Size(66, 26);" % nkey,
              "            this.%s.TabIndex = 4;" % nkey,
              "            this.%s.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;" % nkey,
              "            this.%s.Value = new decimal(new int[] {" % nkey,
              "            1,",
              "            0,",
              "            0,",
              "            0});",
              ""]

    # ---------------- 按钮 ----------------
    b = B(bkey)
    b += ["            // ",
          "            // " + bkey,
          "            // ",
          "            this.%s.BackColor = System.Drawing.Color.FromArgb(%s);" % (bkey, btn_bg),
          "            this.%s.Cursor = System.Windows.Forms.Cursors.Hand;" % bkey,
          "            this.%s.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(%s);" % (bkey, btn_border),
          "            this.%s.FlatStyle = System.Windows.Forms.FlatStyle.Flat;" % bkey,
          "            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 9F);" % bkey,
          "            this.%s.ForeColor = System.Drawing.Color.FromArgb(30, 30, 30);" % bkey,
          "            this.%s.Location = new System.Drawing.Point(10, 84);" % bkey,
          "            this.%s.Name = \"%s\";" % (bkey, bkey),
          "            this.%s.Size = new System.Drawing.Size(310, 28);" % bkey,
          "            this.%s.TabIndex = %d;" % (bkey, 5 if is_tray else 2),
          "            this.%s.Text = \"%s\";" % (bkey, btn_text),
          "            this.%s.UseVisualStyleBackColor = false;" % bkey,
          "            this.%s.Click += new System.EventHandler(this.ShortcutButton_Click);" % bkey,
          ""]


def mk_flow(name, is_left, cards, y, h, tabidx):
    inst(name, "System.Windows.Forms.FlowLayoutPanel()", "System.Windows.Forms.FlowLayoutPanel")
    bg = "238, 246, 253" if is_left else "252, 245, 235"
    b = B(name)
    b += ["            // ",
          "            // " + name,
          "            // ",
          "            this.%s.BackColor = System.Drawing.Color.FromArgb(%s);" % (name, bg)]
    for c in cards:
        b.append("            this.%s.Controls.Add(this.p%s);" % (name, c[0]))
    b += ["            this.%s.Location = new System.Drawing.Point(20, %d);" % (name, y),
          "            this.%s.Name = \"%s\";" % (name, name),
          "            this.%s.Size = new System.Drawing.Size(%d, %d);" % (name, FLOW_W, h),
          "            this.%s.TabIndex = %d;" % (name, tabidx),
          "            this.%s.WrapContents = true;" % name,
          ""]


# ================= 实例化：固定控制 =================
inst("tabControl_Quick", "DevComponents.DotNetBar.TabControl()", "DevComponents.DotNetBar.TabControl")
inst("tabItem_QuickLeft", "DevComponents.DotNetBar.TabItem(this.components)", "DevComponents.DotNetBar.TabItem")
inst("tabItem_QuickRight", "DevComponents.DotNetBar.TabItem(this.components)", "DevComponents.DotNetBar.TabItem")
inst("tabPage_QuickLeft", "DevComponents.DotNetBar.TabControlPanel()", "DevComponents.DotNetBar.TabControlPanel")
inst("lblGroupPhotoLeft", "System.Windows.Forms.Label()", "System.Windows.Forms.Label")
inst("lblGroupWaitLeft", "System.Windows.Forms.Label()", "System.Windows.Forms.Label")
inst("lblStatusLeft", "System.Windows.Forms.Label()", "System.Windows.Forms.Label")
inst("tabPage_QuickRight", "DevComponents.DotNetBar.TabControlPanel()", "DevComponents.DotNetBar.TabControlPanel")
inst("lblGroupPhotoRight", "System.Windows.Forms.Label()", "System.Windows.Forms.Label")
inst("lblGroupWaitRight", "System.Windows.Forms.Label()", "System.Windows.Forms.Label")
inst("lblStatusRight", "System.Windows.Forms.Label()", "System.Windows.Forms.Label")

# ================= 卡片 / Flow =================
for i, c in enumerate(PHOTO_LEFT):
    mk_card(c, True, i)
for i, c in enumerate(WAIT_LEFT):
    mk_card(c, True, i)
for i, c in enumerate(PHOTO_RIGHT):
    mk_card(c, False, i)
for i, c in enumerate(WAIT_RIGHT):
    mk_card(c, False, i)

mk_flow("flowPhotoLeft", True, PHOTO_LEFT, FLOW_PHOTO_Y, FLOW_PHOTO_H, 1)
mk_flow("flowWaitLeft", True, WAIT_LEFT, FLOW_WAIT_Y, FLOW_WAIT_H, 3)
mk_flow("flowPhotoRight", False, PHOTO_RIGHT, FLOW_PHOTO_Y, FLOW_PHOTO_H, 1)
mk_flow("flowWaitRight", False, WAIT_RIGHT, FLOW_WAIT_Y, FLOW_WAIT_H, 3)

# ================= tabControl_Quick 块 =================
b = B("tabControl_Quick")
b += ["            // ",
      "            // tabControl_Quick",
      "            // ",
      "            this.tabControl_Quick.BackColor = System.Drawing.Color.White;",
      "            this.tabControl_Quick.CanReorderTabs = false;",
      "            this.tabControl_Quick.Controls.Add(this.tabPage_QuickLeft);",
      "            this.tabControl_Quick.Controls.Add(this.tabPage_QuickRight);",
      "            this.tabControl_Quick.Dock = System.Windows.Forms.DockStyle.Fill;",
      "            this.tabControl_Quick.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));",
      "            this.tabControl_Quick.Location = new System.Drawing.Point(0, 0);",
      "            this.tabControl_Quick.Name = \"tabControl_Quick\";",
      "            this.tabControl_Quick.SelectedTabFont = new System.Drawing.Font(\"宋体\", 9F, System.Drawing.FontStyle.Bold);",
      "            this.tabControl_Quick.SelectedTabIndex = 0;",
      "            this.tabControl_Quick.Size = new System.Drawing.Size(1753, 698);",
      "            this.tabControl_Quick.TabIndex = 0;",
      "            this.tabControl_Quick.TabLayoutType = DevComponents.DotNetBar.eTabLayoutType.FixedWithNavigationBox;",
      "            this.tabControl_Quick.Tabs.Add(this.tabItem_QuickLeft);",
      "            this.tabControl_Quick.Tabs.Add(this.tabItem_QuickRight);",
      "            this.tabControl_Quick.Text = \"快捷操作\";",
      ""]


def mk_page(page, is_left, photo_lbl, wait_lbl, flow_photo, flow_wait, status_lbl, photo_cards, wait_cards,
            photo_title, wait_title):
    bg1 = "221, 233, 247" if is_left else "251, 240, 222"
    bg2 = "243, 248, 253" if is_left else "253, 249, 242"
    tfg = "26, 52, 84" if is_left else "86, 54, 12"
    sfg = "40, 40, 40" if is_left else "70, 45, 15"
    tabitem = "tabItem_QuickLeft" if is_left else "tabItem_QuickRight"
    b = B(page)
    b += ["            // ",
          "            // " + page,
          "            // ",
          "            this.%s.Controls.Add(this.%s);" % (page, photo_lbl),
          "            this.%s.Controls.Add(this.%s);" % (page, flow_photo),
          "            this.%s.Controls.Add(this.%s);" % (page, wait_lbl),
          "            this.%s.Controls.Add(this.%s);" % (page, flow_wait),
          "            this.%s.Controls.Add(this.%s);" % (page, status_lbl),
          "            this.%s.Dock = System.Windows.Forms.DockStyle.Fill;" % page,
          "            this.%s.Location = new System.Drawing.Point(0, 26);" % page,
          "            this.%s.Name = \"%s\";" % (page, page),
          "            this.%s.Padding = new System.Windows.Forms.Padding(1);" % page,
          "            this.%s.Size = new System.Drawing.Size(1751, 670);" % page,
          "            this.%s.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(%s)))), ((int)(((byte)(%s)))), ((int)(((byte)(%s)))));" % ((page,) + tuple(bg1.split(", "))),
          "            this.%s.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(%s)))), ((int)(((byte)(%s)))), ((int)(((byte)(%s)))));" % ((page,) + tuple(bg2.split(", "))),
          "            this.%s.Style.GradientAngle = 90;" % page,
          "            this.%s.TabIndex = %d;" % (page, 0 if is_left else 1),
          "            this.%s.TabItem = this.%s;" % (page, tabitem),
          ""]

    for nm, y, txt, tabidx in ((photo_lbl, LBL_PHOTO_Y, photo_title, 0),
                               (wait_lbl, LBL_WAIT_Y, wait_title, 2)):
        b = B(nm)
        b += ["            // ",
              "            // " + nm,
              "            // ",
              "            this.%s.AutoSize = true;" % nm,
              "            this.%s.BackColor = System.Drawing.Color.Transparent;" % nm,
              "            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 10.5F, System.Drawing.FontStyle.Bold);" % nm,
              "            this.%s.ForeColor = System.Drawing.Color.FromArgb(%s);" % (nm, tfg),
              "            this.%s.Location = new System.Drawing.Point(22, %d);" % (nm, y),
              "            this.%s.Name = \"%s\";" % (nm, nm),
              "            this.%s.TabIndex = %d;" % (nm, tabidx),
              "            this.%s.Text = \"%s\";" % (nm, txt),
              ""]

    b = B(status_lbl)
    b += ["            // ",
          "            // " + status_lbl,
          "            // ",
          "            this.%s.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)" % status_lbl,
          "            | System.Windows.Forms.AnchorStyles.Right)));",
          "            this.%s.AutoEllipsis = true;" % status_lbl,
          "            this.%s.BackColor = System.Drawing.Color.Transparent;" % status_lbl,
          "            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 9F);" % status_lbl,
          "            this.%s.ForeColor = System.Drawing.Color.FromArgb(%s);" % (status_lbl, sfg),
          "            this.%s.Location = new System.Drawing.Point(22, 634);" % status_lbl,
          "            this.%s.Name = \"%s\";" % (status_lbl, status_lbl),
          "            this.%s.Size = new System.Drawing.Size(1700, 22);" % status_lbl,
          "            this.%s.TabIndex = 4;" % status_lbl,
          "            this.%s.Text = \"状态：就绪\";" % status_lbl,
          ""]


mk_page("tabPage_QuickLeft", True, "lblGroupPhotoLeft", "lblGroupWaitLeft", "flowPhotoLeft", "flowWaitLeft",
        "lblStatusLeft", PHOTO_LEFT, WAIT_LEFT,
        "一、上料吸嘴 · 下相机拍照位（一键运动：先抬 Z → 到拍照 X/Y/R → 再下到拍照 Z）",
        "二、各工位等待位 / 安全高度（Z 轴一键回到示教高度）")
mk_page("tabPage_QuickRight", False, "lblGroupPhotoRight", "lblGroupWaitRight", "flowPhotoRight", "flowWaitRight",
        "lblStatusRight", PHOTO_RIGHT, WAIT_RIGHT,
        "一、下料吸嘴 · 下相机拍照位（一键运动：先抬 Z → 到拍照 X/Y/R → 再下到拍照 Z）",
        "二、各工位等待位 / 安全高度（Z 轴一键回到示教高度）")

# ================= tabItem 块 =================
for item, text, b1, b2, fg, page in (
        ("tabItem_QuickLeft", "◀ 左工位（A 转盘 · 上料）", "195, 216, 236", "234, 242, 250", "26, 52, 84", "tabPage_QuickLeft"),
        ("tabItem_QuickRight", "右工位（B 转盘 · 下料）▶", "240, 215, 180", "252, 242, 228", "86, 54, 12", "tabPage_QuickRight")):
    b = B(item)
    b += ["            // ",
          "            // " + item,
          "            // ",
          "            this.%s.AttachedControl = this.%s;" % (item, page),
          "            this.%s.BackColor = System.Drawing.Color.FromArgb(%s);" % (item, b1),
          "            this.%s.BackColor2 = System.Drawing.Color.FromArgb(%s);" % (item, b2),
          "            this.%s.BackColorGradientAngle = 90;" % item,
          "            this.%s.Name = \"%s\";" % (item, item),
          "            this.%s.Text = \"%s\";" % (item, text),
          "            this.%s.TextColor = System.Drawing.Color.FromArgb(%s);" % (item, fg),
          ""]

# ================= 组装 InitializeComponent =================
card_keys = [c[0] for c in (PHOTO_LEFT + WAIT_LEFT + PHOTO_RIGHT + WAIT_RIGHT)]

L = []
L.append("        private void InitializeComponent()")
L.append("        {")
L.append("            this.components = new System.ComponentModel.Container();")
for (nm, ctor, typ) in insts:
    L.append("            this.%s = new %s;" % (nm, ctor))
for nm in fd:
    if fd[nm] == "System.Windows.Forms.NumericUpDown":
        L.append("            ((System.ComponentModel.ISupportInitialize)(this.%s)).BeginInit();" % nm)
L.append("            ((System.ComponentModel.ISupportInitialize)(this.tabControl_Quick)).BeginInit();")
L.append("            this.tabControl_Quick.SuspendLayout();")
L.append("            this.tabPage_QuickLeft.SuspendLayout();")
L.append("            this.tabPage_QuickRight.SuspendLayout();")
for f in ("flowPhotoLeft", "flowWaitLeft", "flowPhotoRight", "flowWaitRight"):
    L.append("            this.%s.SuspendLayout();" % f)
for k in card_keys:
    L.append("            this.p%s.SuspendLayout();" % k)
L.append("            this.SuspendLayout();")

def _card_blocks(cards):
    """一张卡的属性块顺序：Panel → 标题 → 说明 →（Tray 卡：下拉 / “穴位”标签 / 数字框）→ 按钮"""
    ret = []
    for c in cards:
        key = c[0]
        side = key[0]
        ret.append("p" + key)
        ret.append("lbl" + key + "T")
        ret.append("lbl" + key + "D")
        if c[4]:
            ret.append("cmb" + side + "Tray")
            ret.append("lbl" + side + "TrayCell")
            ret.append("num" + side + "Tray")
        ret.append("btn" + key)
    return ret


order = ["tabControl_Quick"]
# 左页：页面块 → 分组标题 → flow 块 → 卡片块 → 状态
order += ["tabPage_QuickLeft", "lblGroupPhotoLeft", "flowPhotoLeft"]
order += _card_blocks(PHOTO_LEFT)
order += ["lblGroupWaitLeft", "flowWaitLeft"]
order += _card_blocks(WAIT_LEFT)
order += ["lblStatusLeft"]
order += ["tabPage_QuickRight", "lblGroupPhotoRight", "flowPhotoRight"]
order += _card_blocks(PHOTO_RIGHT)
order += ["lblGroupWaitRight", "flowWaitRight"]
order += _card_blocks(WAIT_RIGHT)
order += ["lblStatusRight", "tabItem_QuickLeft", "tabItem_QuickRight"]

for nm in order:
    if nm not in blocks:
        raise SystemExit("NO BLOCK: " + nm)
    L.extend(blocks[nm])

L += ["            // ",
      "            // Control_QuickOpe",
      "            // ",
      "            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);",
      "            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;",
      "            this.BackColor = System.Drawing.Color.White;",
      "            this.Controls.Add(this.tabControl_Quick);",
      "            this.Margin = new System.Windows.Forms.Padding(0);",
      "            this.Name = \"Control_QuickOpe\";",
      "            this.Size = new System.Drawing.Size(1753, 698);",
      "            this.Load += new System.EventHandler(this.Control_QuickOpe_Load);"]
for nm in fd:
    if fd[nm] == "System.Windows.Forms.NumericUpDown":
        L.append("            ((System.ComponentModel.ISupportInitialize)(this.%s)).EndInit();" % nm)
L.append("            ((System.ComponentModel.ISupportInitialize)(this.tabControl_Quick)).EndInit();")
L.append("            this.tabControl_Quick.ResumeLayout(false);")
L.append("            this.tabPage_QuickLeft.ResumeLayout(false);")
L.append("            this.tabPage_QuickLeft.PerformLayout();")
L.append("            this.tabPage_QuickRight.ResumeLayout(false);")
L.append("            this.tabPage_QuickRight.PerformLayout();")
for k in card_keys:
    L.append("            this.p%s.ResumeLayout(false);" % k)
for f in ("flowPhotoLeft", "flowWaitLeft", "flowPhotoRight", "flowWaitRight"):
    L.append("            this.%s.ResumeLayout(false);" % f)
L.append("            this.ResumeLayout(false);")
L.append("        }")

# ================= 字段声明 =================
field_lines = []
declared = set()
for nm in ("tabControl_Quick", "tabPage_QuickLeft", "tabItem_QuickLeft", "tabPage_QuickRight", "tabItem_QuickRight"):
    field_lines.append("        private %s %s;" % (fd[nm], nm))
    declared.add(nm)
for (nm, ctor, typ) in insts:
    if nm in declared:
        continue
    declared.add(nm)
    field_lines.append("        private %s %s;" % (fd[nm], nm))

out = []
out.append("\ufeffnamespace AttachMachine")
out.append("{")
out.append("    partial class Control_QuickOpe")
out.append("    {")
out.append("        /// <summary> ")
out.append("        /// 必需的设计器变量。")
out.append("        /// </summary>")
out.append("        private System.ComponentModel.IContainer components = null;")
out.append("")
out.append("        //===== 2026-12-25 修改：卡片/标题/说明/按钮/Tray下拉/穴位数字框全部在 InitializeComponent 里静态建好，")
out.append("        //      运行时不再用代码生成控件（每张卡片 = Panel + lblT + lblD + btn [+ cmbTray + lblTrayCell + numTray]）=====")
out += field_lines
out += ["",
        "        /// <summary> ",
        "        /// 清理所有正在使用的资源。",
        "        /// </summary>",
        "        /// <param name=\"disposing\">如果应释放托管资源，为 true；否则为 false。</param>",
        "        protected override void Dispose(bool disposing)",
        "        {",
        "            if (disposing && (components != null))",
        "            {",
        "                components.Dispose();",
        "            }",
        "            base.Dispose(disposing);",
        "        }",
        "",
        "        #region 组件设计器生成的代码",
        "",
        "        /// <summary> ",
        "        /// 设计器支持所需的方法 - 不要修改",
        "        /// 使用代码编辑器修改此方法的内容。",
        "        /// </summary>"]
out += L
out += ["", "        #endregion", "    }", "}"]
ds_txt = "\n".join(out)

open(DS, "wb").write(b"\xef\xbb\xbf" + ds_txt.replace("\r\n", "\n").replace("\n", "\r\n").encode("utf-8"))

# ================= 静态校验 =================
raw = open(DS, "rb").read()
t = raw[3:].decode("utf-8")
lines = t.split("\r\n")
print("Designer lines:", len(lines), "braces", t.count("{"), t.count("}"), "parens", t.count("("), t.count(")"))
used = set(re.findall(r"this\.(\w+)", t))
decl = set(re.findall(r"private\s+[\w\.]+\s+(\w+)\s*;", t))
print("used-but-not-declared:", sorted(x for x in used - decl if x not in ("components",)))
print("fields:", len(decl))
print("btn count:", len(re.findall(r"this\.(btn\w+)\.Click", t)), "numeric:", len(re.findall(r"NumericUpDown\(\)", t)), "combo:", len(re.findall(r"ComboBox\(\)", t)))
