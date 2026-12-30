# -*- coding: utf-8 -*-
# 2026-12-28 二次改版：快捷操作页拆成 3 个页签（整份重写 Control_QuickOpe.Designer.cs）
#   用户要求：把「左右 Tray 盘上料」相关的卡片（A1 上料 / B1 下料 三吸嘴下相机拍照位 + Tray 盘拍照 +
#   搬运三吸头回等待/安全高度）从「左工位/右工位」页挪到一个新的页签，左/右工位页只留各工位相机 + 工位 Z 等待位。
#
#   页签结构：
#     tabPage_QuickLeft  「左工位（A 转盘 · A3~A6 各工位相机）」
#         一、相机拍照位：A3 / A4复检 / A4装后 / A5上 / A5下 / A6（6 张）
#         二、各工位等待位 / 安全高度：A3 / A4 / A5 / A6（4 张）
#     tabPage_QuickRight 「右工位（B 转盘 · B4~B6 各工位相机）」
#         一、相机拍照位：B4复检 / B4引导 / B4装后 / B5上 / B5下 / B6（6 张）
#         二、各工位等待位 / 安全高度：B2 / B4 / B5 / B6 / B8（5 张）
#     tabPage_QuickTray  「左右 Tray 盘上料（A 上料 / B 下料 · 三吸头拍照 / Tray 拍照 / 搬运高度）」【新增】
#         一、A 侧：1号外壳夹爪 / 2号G2吸头 / 3号G3吸头 下相机拍照位 + 拍照 Tray 盘 + 三吸头回等待/安全高度（6 张）
#         二、B 侧：1号G3吸头 / 2号成品夹爪 / 3号底盖吸嘴 下相机拍照位 + 拍照 Tray 盘 + 三吸头回等待/安全高度（6 张）
#
#   布局：卡片放大到 540×112、3 列一行（3×554=1662 ≤ flow 1700），每侧 6 张正好 2 行（2×124=248 ≤ 250），
#        三页都是「上组 2 行 + 下组 1~2 行」，整体高度与改前一致（flow 42/332，note 588，status 623）。
#   控件名沿用旧名：Tray 卡仍是 cmbLTray/numLTray/lblLTrayPhotoT…（.cs 里 BuildTrayPhotoShortcut 不用改）；
#   三吸头等待/安全卡由 LWait1/LWait2 改名 LTrayW1/LTrayW2（R 侧 RTrayW1/RTrayW2），绑定在 .cs 里重排。
import os

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1228"
DIR = os.path.join(ROOT, "MainCode", "03—FormStation")
DS = os.path.join(DIR, "Control_QuickOpe.Designer.cs")

# ---------------- 配色 ----------------
SIDE_STYLE = {
    "L": dict(card_bg=(245, 249, 253), title_fg=(26, 52, 84), btn_bg=(214, 230, 246), btn_border=(120, 155, 195),
              flow_bg=(238, 246, 253), status_fg=(40, 40, 40), group_fg=(26, 52, 84),
              page1=(195, 216, 236), page2=(234, 242, 250)),
    "R": dict(card_bg=(253, 248, 241), title_fg=(86, 54, 12), btn_bg=(246, 222, 192), btn_border=(175, 135, 85),
              flow_bg=(252, 245, 235), status_fg=(70, 45, 15), group_fg=(86, 54, 12),
              page1=(240, 215, 180), page2=(252, 242, 228)),
    # Tray 页：中性灰蓝底，卡片仍按 A 侧蓝 / B 侧橙区分
    "T": dict(card_bg=(245, 249, 253), title_fg=(26, 52, 84), btn_bg=(214, 230, 246), btn_border=(120, 155, 195),
              flow_bg=(244, 247, 251), status_fg=(40, 40, 40), group_fg=(36, 58, 90),
              page1=(206, 215, 228), page2=(238, 242, 248)),
}

# ---------------- 卡片数据 (key, 标题, 说明, 按钮文字) ----------------
LEFT_CAM = [
    ("LA3Cam", "A3 下层涂脂 · 涂脂检测上相机", "X/Y/Z→A3Glue.UpPhotoX/Y/Z", "一键到拍照位"),
    ("LA4FeedCam", "A4 装珠 · 供料/取料复检相机", "X→FeedPhotoAvoidX，Z→WaitZ", "一键到拍照位"),
    ("LA4CheckCam", "A4 装珠 · 装后检测相机", "X→CheckPhotoX，Z→WaitZ", "一键到拍照位"),
    ("LA5UpCam", "A5 组装镜头 · 上相机（G2）", "X/Y/Z→A5Lens.UpPhotoX/Y/Z", "一键到拍照位"),
    ("LA5DownCam", "A5 组装镜头 · 下相机（G2）", "X/Y/Z→A5Lens.DownPhotoX/Y/Z", "一键到拍照位"),
    ("LA6Cam", "A6 上层涂脂 · 涂脂上相机", "X→UpPhotoX，Y→0，Z→UpPhotoZ", "一键到拍照位"),
]
LEFT_WAIT = [
    ("LWait1", "A3 下层擦脂 · Z 回等待位", "左下层擦脂Z→A3Glue.WaitZ", "回等待位"),
    ("LWait2", "A4 装珠 · Z 回等待位", "左装珠Z→A4Ball.WaitZ", "回等待位"),
    ("LWait3", "A5 组装镜头 · Z 回等待位", "左组装Z→A5Lens.WaitZ", "回等待位"),
    ("LWait4", "A6 上层涂脂 · Z 回等待位", "左上层涂脂Z→A6Grease.WaitZ", "回等待位"),
]

RIGHT_CAM = [
    ("RB4FeedCam", "B4 装珠 · 供料/取料复检相机", "X→FeedPhotoAvoidX，Z→WaitZ", "一键到拍照位"),
    ("RB4GuidCam", "B4 装珠 · 引导拍照相机", "X→GuidPhotoX，Z→GuidPhotoZ", "一键到拍照位"),
    ("RB4CheckCam", "B4 装珠 · 装后检测相机", "X→CheckPhotoX，Z→CheckPhotoZ", "一键到拍照位"),
    ("RB5UpCam", "B5 组装底盖 · 上相机", "X/Y/Z→B5Assembly.UpPhotoX/Y/Z", "一键到拍照位"),
    ("RB5DownCam", "B5 组装底盖 · 下相机（含R）", "X/Y/R/Z→DownPhotoX/Y/R/Z", "一键到拍照位"),
    ("RB6Cam", "B6 组装涂胶 · 涂胶上相机", "X→UpPhotoX，Y→0，Z→UpPhotoZ", "一键到拍照位"),
]
RIGHT_WAIT = [
    ("RWait1", "B2 后盖翻转 · Z 回等待位", "右后盖翻转Z→B2Filp.WaitZ", "回等待位"),
    ("RWait2", "B4 装珠 · Z 回等待位", "右装珠Z→B4Ball.WaitZ", "回等待位"),
    ("RWait3", "B5 组装底盖 · Z 回等待位", "右组装Z→B5Assembly.WaitZ", "回等待位"),
    ("RWait4", "B6 组成涂胶 · Z 回等待位", "右点胶Z→B6Grease.WaitZ", "回等待位"),
    ("RWait5", "B8 半成品翻转 · Z 回等待位", "右半成品翻转Z→B8Filp.WaitZ", "回等待位"),
]

TRAY_LEFT = [
    ("LTray1", "A1 上料 · 1号外壳夹爪（左搬运Z2）", "X/Y→LShellR，Z/R→FeedDownPhoto[1]", "一键到拍照位"),
    ("LTray2", "A1 上料 · 2号G2吸头（左搬运Z3）", "X/Y→LG2R，Z/R→FeedDownPhoto[2]", "一键到拍照位"),
    ("LTray3", "A1 上料 · 3号G3吸头（左搬运Z4）", "X/Y→LG3R，Z/R→FeedDownPhoto[3]", "一键到拍照位"),
    ("LTrayPhoto", "拍照 Tray 盘（左搬运Z1 · 选Tray+穴位）", "先X/Y到穴位拍照位，再Z到拍照Z", "一键到Tray拍照位"),
    ("LTrayW1", "A1 上料搬运 · 三吸头回等待高度", "Z2/Z3/Z4→等待高度(GripLeftWaitZ等)", "回等待高度"),
    ("LTrayW2", "A1 上料搬运 · 三吸头回安全高度", "Z2/Z3/Z4→安全高度(GripLeftSafeZ等)", "回安全高度"),
]
TRAY_RIGHT = [
    ("RTray1", "B1 下料 · 1号G3吸头（右搬运Z1）", "X/Y→RG3R，Z/R→UnFeedDownPhoto[1]", "一键到拍照位"),
    ("RTray2", "B1 下料 · 2号成品夹爪（右搬运Z2）", "X/Y→RProR，Z/R→UnFeedDownPhoto[2]", "一键到拍照位"),
    ("RTray3", "B1 下料 · 3号底盖吸嘴（右搬运Z3）", "X/Y→RCapR，Z/R→UnFeedDownPhoto[3]", "一键到拍照位"),
    ("RTrayPhoto", "拍照 Tray 盘（右搬运Z4 · 选Tray+穴位）", "先X/Y到穴位拍照位，再Z到拍照Z", "一键到Tray拍照位"),
    ("RTrayW1", "B1 下料搬运 · 三吸头回等待高度", "Z1/Z2/Z3→等待高度(LensTipWaitZ等)", "回等待高度"),
    ("RTrayW2", "B1 下料搬运 · 三吸头回安全高度", "Z1/Z2/Z3→安全高度(LensTipSafeZ等)", "回安全高度"),
]

TRAY_ITEMS = {
    "L": ["外壳Tray（A1上料）", "镜头Tray（G2基准）", "镜头Tray（G3基准）"],
    "R": ["成品Tray（G3下料）", "成品Tray（成品下料）", "底盖Tray（拍照）"],
}

# ---------------- 几何尺寸 ----------------
CARD_W, CARD_H = 540, 112
CARD_MX, CARD_MY = 7, 6
FLOW_X, FLOW_W, FLOW_H = 20, 1700, 250
ROW1_LBL_Y, ROW1_FLOW_Y = 8, 42
ROW2_LBL_Y, ROW2_FLOW_Y = 298, 332
NOTE_Y, STATUS_Y = 588, 623
PAD_L = 12           # 卡片内左边距
INNER_W = CARD_W - 2 * PAD_L   # 516


def argb(rgb):
    return ("System.Drawing.Color.FromArgb(((int)(((byte)(%d)))), ((int)(((byte)(%d)))), ((int)(((byte)(%d)))))"
            % (rgb[0], rgb[1], rgb[2]))


def cs_str(s):
    return '"' + s.replace('\\', '\\\\').replace('"', '\\"') + '"'


# ---------------- 页签定义 ----------------
PAGES = [
    dict(
        key="Left", page="tabPage_QuickLeft", item="tabItem_QuickLeft", tab_idx=0, pal="L",
        tab_text="左工位（A 转盘 · A3~A6 各工位相机）", tab_fg=(26, 52, 84),
        groups=[
            dict(lbl="lblGroupPhotoLeft",
                 lbl_text="一、相机拍照位（A3 / A4 / A5 / A6 各工位相机，一键运动到拍照位）",
                 lbl_fg=(26, 52, 84), flow="flowPhotoLeft", flow_pal="L", cards=LEFT_CAM, card_pal="L"),
            dict(lbl="lblGroupWaitLeft",
                 lbl_text="二、各工位等待位 / 安全高度（Z 轴一键回到示教高度）",
                 lbl_fg=(26, 52, 84), flow="flowWaitLeft", flow_pal="L", cards=LEFT_WAIT, card_pal="L"),
        ],
        note="lblNoteLeft",
        note_text="注：A3/A4/A5/A6 拍照位来自各工位参数页（StationPara.ini）；A1 上料三吸嘴下相机拍照位、Tray 盘拍照位、"
                  "搬运三吸头回等待/安全高度已挪到「左右 Tray 盘上料」页。执行前会弹窗确认，执行期间全部按钮禁用。",
        status="lblStatusLeft", status_fg=(40, 40, 40),
    ),
    dict(
        key="Right", page="tabPage_QuickRight", item="tabItem_QuickRight", tab_idx=1, pal="R",
        tab_text="右工位（B 转盘 · B4~B6 各工位相机）", tab_fg=(86, 54, 12),
        groups=[
            dict(lbl="lblGroupPhotoRight",
                 lbl_text="一、相机拍照位（B4 / B5 / B6 各工位相机，一键运动到拍照位）",
                 lbl_fg=(86, 54, 12), flow="flowPhotoRight", flow_pal="R", cards=RIGHT_CAM, card_pal="R"),
            dict(lbl="lblGroupWaitRight",
                 lbl_text="二、各工位等待位 / 安全高度（Z 轴一键回到示教高度）",
                 lbl_fg=(86, 54, 12), flow="flowWaitRight", flow_pal="R", cards=RIGHT_WAIT, card_pal="R"),
        ],
        note="lblNoteRight",
        note_text="注：B4/B5/B6 拍照位来自各工位参数页（StationPara.ini）；B7 固化检测相机为固定相机（无运动轴），不在此列；"
                  "B1 下料三吸嘴下相机拍照位、Tray 盘拍照位、搬运三吸头回等待/安全高度已挪到「左右 Tray 盘上料」页。"
                  "执行前会弹窗确认，执行期间全部按钮禁用。",
        status="lblStatusRight", status_fg=(70, 45, 15),
    ),
    dict(
        key="Tray", page="tabPage_QuickTray", item="tabItem_QuickTray", tab_idx=2, pal="T",
        tab_text="左右 Tray 盘上料（A 上料 / B 下料 · 三吸头拍照 / Tray 拍照 / 搬运高度）", tab_fg=(36, 58, 90),
        groups=[
            dict(lbl="lblGroupTrayLeft",
                 lbl_text="一、A 侧 Tray 盘上料（左搬运三吸头）：下相机拍照位 + Tray 盘拍照 + 搬运等待/安全高度",
                 lbl_fg=(26, 52, 84), flow="flowTrayLeft", flow_pal="L", cards=TRAY_LEFT, card_pal="L"),
            dict(lbl="lblGroupTrayRight",
                 lbl_text="二、B 侧 Tray 盘下料（右搬运三吸头）：下相机拍照位 + Tray 盘拍照 + 搬运等待/安全高度",
                 lbl_fg=(86, 54, 12), flow="flowTrayRight", flow_pal="R", cards=TRAY_RIGHT, card_pal="R"),
        ],
        note="lblNoteTray",
        note_text="注：三吸嘴下相机拍照位的 X/Y 来自旋转中心页、Z/R 来自 PickPutPara.ini；Tray 盘拍照位按所选 Tray 基准点 + 穴位号算出；"
                  "搬运三吸头等待/安全高度来自 A/B 转盘公共参数页。执行前会弹窗确认，执行期间全部按钮禁用。",
        status="lblStatusTray", status_fg=(40, 40, 40),
    ),
]

# 每个页签的两组：(组标题名, flow 名, 卡片列表, 卡片配色侧)
for pg in PAGES:
    assert len(pg["groups"]) == 2
    for g in pg["groups"]:
        g["kind"] = [(c[0], "tray" if "TrayPhoto" in c[0] else "normal", c) for c in g["cards"]]

lines = []


def emit(s=""):
    lines.append(s)


def field_decls():
    for pg in PAGES:
        emit("        private DevComponents.DotNetBar.TabControlPanel %s;" % pg["page"])
        emit("        private DevComponents.DotNetBar.TabItem %s;" % pg["item"])
    emit("        private DevComponents.DotNetBar.TabControl tabControl_Quick;")
    for pg in PAGES:
        emit("        private System.Windows.Forms.Label %s;" % pg["groups"][0]["lbl"])
        emit("        private System.Windows.Forms.Label %s;" % pg["groups"][1]["lbl"])
        emit("        private System.Windows.Forms.Label %s;" % pg["note"])
        emit("        private System.Windows.Forms.Label %s;" % pg["status"])
    for pg in PAGES:
        for g in pg["groups"]:
            emit("        private System.Windows.Forms.FlowLayoutPanel %s;" % g["flow"])
    for pg in PAGES:
        for g in pg["groups"]:
            for key, kind, data in g["kind"]:
                emit("        private System.Windows.Forms.Panel p%s;" % key)
                emit("        private System.Windows.Forms.Label lbl%sT;" % key)
                emit("        private System.Windows.Forms.Label lbl%sD;" % key)
                if kind == "tray":
                    side = "L" if key.startswith("L") else "R"
                    emit("        private System.Windows.Forms.ComboBox cmb%sTray;" % side)
                    emit("        private System.Windows.Forms.NumericUpDown num%sTray;" % side)
                    emit("        private System.Windows.Forms.Label lbl%sTrayCell;" % side)
                emit("        private System.Windows.Forms.Button btn%s;" % key)


def instantiate():
    emit("            this.components = new System.ComponentModel.Container();")
    emit("            this.tabControl_Quick = new DevComponents.DotNetBar.TabControl();")
    for pg in PAGES:
        emit("            this.%s = new DevComponents.DotNetBar.TabControlPanel();" % pg["page"])
        emit("            this.%s = new DevComponents.DotNetBar.TabItem(this.components);" % pg["item"])
    for pg in PAGES:
        emit("            this.%s = new System.Windows.Forms.Label();" % pg["groups"][0]["lbl"])
        emit("            this.%s = new System.Windows.Forms.Label();" % pg["groups"][1]["lbl"])
        emit("            this.%s = new System.Windows.Forms.Label();" % pg["note"])
        emit("            this.%s = new System.Windows.Forms.Label();" % pg["status"])
    for pg in PAGES:
        for g in pg["groups"]:
            emit("            this.%s = new System.Windows.Forms.FlowLayoutPanel();" % g["flow"])
    for pg in PAGES:
        for g in pg["groups"]:
            for key, kind, data in g["kind"]:
                emit("            this.p%s = new System.Windows.Forms.Panel();" % key)
                emit("            this.lbl%sT = new System.Windows.Forms.Label();" % key)
                emit("            this.lbl%sD = new System.Windows.Forms.Label();" % key)
                emit("            this.btn%s = new System.Windows.Forms.Button();" % key)
                if kind == "tray":
                    side = "L" if key.startswith("L") else "R"
                    emit("            this.cmb%sTray = new System.Windows.Forms.ComboBox();" % side)
                    emit("            this.num%sTray = new System.Windows.Forms.NumericUpDown();" % side)
                    emit("            this.lbl%sTrayCell = new System.Windows.Forms.Label();" % side)


def suspend():
    emit("            ((System.ComponentModel.ISupportInitialize)(this.tabControl_Quick)).BeginInit();")
    emit("            this.tabControl_Quick.SuspendLayout();")
    for pg in PAGES:
        emit("            this.%s.SuspendLayout();" % pg["page"])
        for g in pg["groups"]:
            emit("            this.%s.SuspendLayout();" % g["flow"])
            for key, kind, data in g["kind"]:
                emit("            this.p%s.SuspendLayout();" % key)
                if kind == "tray":
                    side = "L" if key.startswith("L") else "R"
                    emit("            ((System.ComponentModel.ISupportInitialize)(this.num%sTray)).BeginInit();" % side)
    emit("            this.SuspendLayout();")


def resume():
    emit("            ((System.ComponentModel.ISupportInitialize)(this.tabControl_Quick)).EndInit();")
    emit("            this.tabControl_Quick.ResumeLayout(false);")
    for pg in PAGES:
        emit("            this.%s.ResumeLayout(false);" % pg["page"])
        emit("            this.%s.PerformLayout();" % pg["page"])
        for g in pg["groups"]:
            emit("            this.%s.ResumeLayout(false);" % g["flow"])
            for key, kind, data in g["kind"]:
                emit("            this.p%s.ResumeLayout(false);" % key)
                if kind == "tray":
                    side = "L" if key.startswith("L") else "R"
                    emit("            this.p%s.PerformLayout();" % key)
                    emit("            ((System.ComponentModel.ISupportInitialize)(this.num%sTray)).EndInit();" % side)
    emit("            this.ResumeLayout(false);")


def emit_tabcontrol():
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


def emit_card(key, kind, data, side, index):
    _, title, desc, btn_text = data
    st = SIDE_STYLE[side]
    pp = "p" + key
    tt = "lbl" + key + "T"
    dd = "lbl" + key + "D"
    bb = "btn" + key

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
    emit("            this.%s.Controls.Add(this.%s);" % (pp, bb))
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
    emit("            this.%s.Text = %s;" % (tt, cs_str(title)))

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
    emit("            this.%s.Text = %s;" % (dd, cs_str(desc)))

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

    # 按钮
    emit("            // ")
    emit("            // " + bb)
    emit("            // ")
    emit("            this.%s.BackColor = %s;" % (bb, argb(st["btn_bg"])))
    emit("            this.%s.Cursor = System.Windows.Forms.Cursors.Hand;" % bb)
    emit("            this.%s.FlatAppearance.BorderColor = %s;" % (bb, argb(st["btn_border"])))
    emit("            this.%s.FlatStyle = System.Windows.Forms.FlatStyle.Flat;" % bb)
    emit("            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 11F);" % bb)
    emit("            this.%s.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));" % bb)
    if kind == "tray":
        emit("            this.%s.Location = new System.Drawing.Point(%d, 78);" % (bb, PAD_L))
        emit("            this.%s.Size = new System.Drawing.Size(%d, 28);" % (bb, INNER_W))
        emit("            this.%s.TabIndex = 5;" % bb)
    else:
        emit("            this.%s.Location = new System.Drawing.Point(%d, 64);" % (bb, PAD_L))
        emit("            this.%s.Size = new System.Drawing.Size(%d, 36);" % (bb, INNER_W))
        emit("            this.%s.TabIndex = 2;" % bb)
    emit("            this.%s.Name = \"%s\";" % (bb, bb))
    emit("            this.%s.Text = %s;" % (bb, cs_str(btn_text)))
    emit("            this.%s.UseVisualStyleBackColor = false;" % bb)
    emit("            this.%s.Click += new System.EventHandler(this.ShortcutButton_Click);" % bb)


def emit_page(pg):
    st = SIDE_STYLE[pg["pal"]]
    page = pg["page"]
    emit("            // ")
    emit("            // " + page)
    emit("            // ")
    # Controls.Add 顺序与改前一致：分组标题 → flow → 说明 → 状态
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

        # 分组标题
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

        # flow
        emit("            // ")
        emit("            // " + flow)
        emit("            // ")
        for key, kind, data in g["kind"]:
            emit("            this.%s.Controls.Add(this.p%s);" % (flow, key))
        emit("            this.%s.BackColor = %s;" % (flow, argb(fst["flow_bg"])))
        emit("            this.%s.Location = new System.Drawing.Point(%d, %d);" % (flow, FLOW_X, flow_y))
        emit("            this.%s.Name = \"%s\";" % (flow, flow))
        emit("            this.%s.Size = new System.Drawing.Size(%d, %d);" % (flow, FLOW_W, FLOW_H))
        emit("            this.%s.TabIndex = %d;" % (flow, gi * 2 + 1))

        # 卡片
        for i, (key, kind, data) in enumerate(g["kind"]):
            emit_card(key, kind, data, g["card_pal"], i)

    # 说明标签
    note = pg["note"]
    emit("            // ")
    emit("            // " + note)
    emit("            // ")
    emit("            this.%s.AutoEllipsis = true;" % note)
    emit("            this.%s.BackColor = System.Drawing.Color.Transparent;" % note)
    emit("            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 9F);" % note)
    emit("            this.%s.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));" % note)
    emit("            this.%s.Location = new System.Drawing.Point(24, %d);" % (note, NOTE_Y))
    emit("            this.%s.Name = \"%s\";" % (note, note))
    emit("            this.%s.Size = new System.Drawing.Size(1700, 22);" % note)
    emit("            this.%s.TabIndex = 4;" % note)
    emit("            this.%s.Text = %s;" % (note, cs_str(pg["note_text"])))

    # 状态栏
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

    # tabItem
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


# ======================= 组装文件 =======================
emit("namespace AttachMachine")
emit("{")
emit("    partial class Control_QuickOpe")
emit("    {")
emit("        /// <summary> ")
emit("        /// 必需的设计器变量。")
emit("        /// </summary>")
emit("        private System.ComponentModel.IContainer components = null;")
emit("")
emit("        //===== 2026-12-28 二次改版：快捷操作拆 3 个页签 —— 左工位页、右工位页只留各工位相机 + 工位 Z 等待位；")
emit("        //      新增 tabPage_QuickTray「左右 Tray 盘上料」页，放 A1/B1 三吸嘴下相机拍照位、Tray 盘拍照、搬运三吸头等待/安全高度。")
emit("        //      卡片放大为 540×112、3 列一行，每侧 6 张正好 2 行；Tray 卡控件名仍为 cmbLTray/numLTray/lblLTrayPhotoT… =====")
field_decls()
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
        for key, kind, data in g["kind"]:
            emit("            this.p%s.SuspendLayout();" % key)
            if kind == "tray":
                side = "L" if key.startswith("L") else "R"
                emit("            ((System.ComponentModel.ISupportInitialize)(this.num%sTray)).BeginInit();" % side)
emit("            this.SuspendLayout();")
emit("")
emit_tabcontrol()
emit("")
for pg in PAGES:
    emit_page(pg)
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
        for key, kind, data in g["kind"]:
            emit("            this.p%s.ResumeLayout(false);" % key)
            if kind == "tray":
                side = "L" if key.startswith("L") else "R"
                emit("            this.p%s.PerformLayout();" % key)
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
print("written", DS, len(lines), "lines")
