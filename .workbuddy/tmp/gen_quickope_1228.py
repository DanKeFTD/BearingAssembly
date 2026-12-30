# -*- coding: utf-8 -*-
# 2026-12-28 快捷操作页 UI 改版生成脚本（整份重写 Control_QuickOpe.Designer.cs）
#   背景：原页面只有 A1/B1 上下料吸嘴下相机 + Tray 盘拍照位，A3/A4/A5/A6、B4/B5/B6 各工位相机都没有一键到拍照位。
#   改法：
#     1) 仍保留 A/B 两个页签（左右工位），每页三块：一、相机拍照位（10 张卡）；二、等待位/安全高度（6/7 张卡）；底部状态栏 + 说明。
#     2) 卡片压缩为 322×112、5 列一行（原 332×152、4 列一行），10 张拍照卡正好 2 行、等待位 2 行，整页不滚动就放得下。
#     3) 新增 12 张工位相机卡：
#        A 页：A3 下层涂脂(涂脂检测上相机) / A4 供料·取料复检相机 / A4 装后检测相机 / A5 上相机 / A5 下相机 / A6 涂脂上相机
#        B 页：B4 供料·取料复检相机 / B4 引导拍照相机 / B4 装后检测相机 / B5 上相机 / B5 下相机 / B6 涂胶上相机
#     4) Tray 卡也压缩到 1 格（原 543/425 宽），下拉项文案缩短以放进 322 宽。
import os, sys

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1228"
DIR = os.path.join(ROOT, "MainCode", "03—FormStation")
DS = os.path.join(DIR, "Control_QuickOpe.Designer.cs")

# ---------------- 配色（沿用原版左右工位配色） ----------------
SIDE_STYLE = {
    "L": dict(card_bg=(245, 249, 253), title_fg=(26, 52, 84), btn_bg=(214, 230, 246), btn_border=(120, 155, 195),
              flow_bg=(238, 246, 253), status_fg=(40, 40, 40), group_fg=(26, 52, 84),
              page1=(195, 216, 236), page2=(234, 242, 250)),
    "R": dict(card_bg=(253, 248, 241), title_fg=(86, 54, 12), btn_bg=(246, 222, 192), btn_border=(175, 135, 85),
              flow_bg=(252, 245, 235), status_fg=(70, 45, 15), group_fg=(86, 54, 12),
              page1=(240, 215, 180), page2=(252, 242, 228)),
}

# ---------------- 卡片数据 ----------------
LEFT_PHOTO = [
    ("LPhoto1", "A1 上料 · 1号外壳夹爪（左搬运Z2）", "X/Y→LShellR，Z/R→FeedDownPhoto[1]", "一键到拍照位"),
    ("LPhoto2", "A1 上料 · 2号G2吸头（左搬运Z3）", "X/Y→LG2R，Z/R→FeedDownPhoto[2]", "一键到拍照位"),
    ("LPhoto3", "A1 上料 · 3号G3吸头（左搬运Z4）", "X/Y→LG3R，Z/R→FeedDownPhoto[3]", "一键到拍照位"),
    ("LTrayPhoto", "拍照 Tray 盘（左搬运Z1 · 选Tray+穴位）", "先X/Y到穴位拍照位，再Z到拍照Z", "一键到Tray拍照位"),
    ("LA3Cam", "A3 下层涂脂 · 涂脂检测上相机", "X/Y/Z→A3Glue.UpPhotoX/Y/Z", "一键到拍照位"),
    ("LA4FeedCam", "A4 装珠 · 供料/取料复检相机", "X→FeedPhotoAvoidX，Z→WaitZ", "一键到拍照位"),
    ("LA4CheckCam", "A4 装珠 · 装后检测相机", "X→CheckPhotoX，Z→WaitZ", "一键到拍照位"),
    ("LA5UpCam", "A5 组装镜头 · 上相机（G2）", "X/Y/Z→A5Lens.UpPhotoX/Y/Z", "一键到拍照位"),
    ("LA5DownCam", "A5 组装镜头 · 下相机（G2）", "X/Y/Z→A5Lens.DownPhotoX/Y/Z", "一键到拍照位"),
    ("LA6Cam", "A6 上层涂脂 · 涂脂上相机", "X→UpPhotoX，Y→0，Z→UpPhotoZ", "一键到拍照位"),
]

LEFT_WAIT = [
    ("LWait1", "A1 上料搬运 · 三吸头回等待高度", "Z2/Z3/Z4→等待高度(GripLeftWaitZ等)", "回等待高度"),
    ("LWait2", "A1 上料搬运 · 三吸头回安全高度", "Z2/Z3/Z4→安全高度(GripLeftSafeZ等)", "回安全高度"),
    ("LWait3", "A3 下层擦脂 · Z 回等待位", "左下层擦脂Z→A3Glue.WaitZ", "回等待位"),
    ("LWait4", "A4 装珠 · Z 回等待位", "左装珠Z→A4Ball.WaitZ", "回等待位"),
    ("LWait5", "A5 组装镜头 · Z 回等待位", "左组装Z→A5Lens.WaitZ", "回等待位"),
    ("LWait6", "A6 上层涂脂 · Z 回等待位", "左上层涂脂Z→A6Grease.WaitZ", "回等待位"),
]

RIGHT_PHOTO = [
    ("RPhoto1", "B1 下料 · 1号G3吸头（右搬运Z1）", "X/Y→RG3R，Z/R→UnFeedDownPhoto[1]", "一键到拍照位"),
    ("RPhoto2", "B1 下料 · 2号成品夹爪（右搬运Z2）", "X/Y→RProR，Z/R→UnFeedDownPhoto[2]", "一键到拍照位"),
    ("RPhoto3", "B1 下料 · 3号底盖吸嘴（右搬运Z3）", "X/Y→RCapR，Z/R→UnFeedDownPhoto[3]", "一键到拍照位"),
    ("RTrayPhoto", "拍照 Tray 盘（右搬运Z4 · 选Tray+穴位）", "先X/Y到穴位拍照位，再Z到拍照Z", "一键到Tray拍照位"),
    ("RB4FeedCam", "B4 装珠 · 供料/取料复检相机", "X→FeedPhotoAvoidX，Z→WaitZ", "一键到拍照位"),
    ("RB4GuidCam", "B4 装珠 · 引导拍照相机", "X→GuidPhotoX，Z→GuidPhotoZ", "一键到拍照位"),
    ("RB4CheckCam", "B4 装珠 · 装后检测相机", "X→CheckPhotoX，Z→CheckPhotoZ", "一键到拍照位"),
    ("RB5UpCam", "B5 组装底盖 · 上相机", "X/Y/Z→B5Assembly.UpPhotoX/Y/Z", "一键到拍照位"),
    ("RB5DownCam", "B5 组装底盖 · 下相机（含R）", "X/Y/R/Z→DownPhotoX/Y/R/Z", "一键到拍照位"),
    ("RB6Cam", "B6 组装涂胶 · 涂胶上相机", "X→UpPhotoX，Y→0，Z→UpPhotoZ", "一键到拍照位"),
]

RIGHT_WAIT = [
    ("RWait1", "B1 下料搬运 · 三吸头回等待高度", "Z1/Z2/Z3→等待高度(LensTipWaitZ等)", "回等待高度"),
    ("RWait2", "B1 下料搬运 · 三吸头回安全高度", "Z1/Z2/Z3→安全高度(LensTipSafeZ等)", "回安全高度"),
    ("RWait3", "B2 后盖翻转 · Z 回等待位", "右后盖翻转Z→B2Filp.WaitZ", "回等待位"),
    ("RWait4", "B4 装珠 · Z 回等待位", "右装珠Z→B4Ball.WaitZ", "回等待位"),
    ("RWait5", "B5 组装底盖 · Z 回等待位", "右组装Z→B5Assembly.WaitZ", "回等待位"),
    ("RWait6", "B6 组成涂胶 · Z 回等待位", "右点胶Z→B6Grease.WaitZ", "回等待位"),
    ("RWait7", "B8 半成品翻转 · Z 回等待位", "右半成品翻转Z→B8Filp.WaitZ", "回等待位"),
]

TRAY_ITEMS = {
    "L": ["外壳Tray（A1上料）", "镜头Tray（G2基准）", "镜头Tray（G3基准）"],
    "R": ["成品Tray（G3下料）", "成品Tray（成品下料）", "底盖Tray（拍照）"],
}

GROUP_PHOTO = {
    "L": "一、相机拍照位（上料吸嘴 + Tray 盘 + A3/A4/A5/A6 各工位相机，一键运动到拍照位）",
    "R": "一、相机拍照位（下料吸嘴 + Tray 盘 + B4/B5/B6 各工位相机，一键运动到拍照位）",
}
GROUP_WAIT = "二、各工位等待位 / 安全高度（Z 轴一键回到示教高度）"
NOTE = {
    "L": "注：A1吸嘴 / Tray 拍照位来自旋转中心与 PickPutPara.ini；A3/A4/A5/A6 拍照位来自各工位参数页（StationPara.ini）。执行前会弹窗确认，执行期间全部按钮禁用。",
    "R": "注：B1吸嘴 / Tray 拍照位来自旋转中心与 PickPutPara.ini；B4/B5/B6 拍照位来自各工位参数页（StationPara.ini）；B7 固化检测相机为固定相机（无运动轴），不在此列。",
}

# ---------------- 几何尺寸 ----------------
CARD_W, CARD_H = 322, 112
CARD_MX, CARD_MY = 7, 6
FLOW_X, FLOW_W = 20, 1700
FLOW_PHOTO_Y, FLOW_PHOTO_H = 42, 250
LBL_PHOTO_Y = 8
LBL_WAIT_Y = 298
FLOW_WAIT_Y, FLOW_WAIT_H = 332, 250
NOTE_Y = 588
STATUS_Y = 623


def argb(rgb):
    return ("System.Drawing.Color.FromArgb(((int)(((byte)(%d)))), ((int)(((byte)(%d)))), ((int)(((byte)(%d)))))"
            % (rgb[0], rgb[1], rgb[2]))


lines = []


def emit(s=""):
    lines.append(s)


# ---------------- 字段 / 实例化 / Suspend 清单 ----------------
all_cards = {"L": [(c[0], "tray" if "TrayPhoto" in c[0] else "normal", c) for c in LEFT_PHOTO] +
                  [(c[0], "normal", c) for c in LEFT_WAIT],
             "R": [(c[0], "tray" if "TrayPhoto" in c[0] else "normal", c) for c in RIGHT_PHOTO] +
                  [(c[0], "normal", c) for c in RIGHT_WAIT]}

# ---------------- 开始生成 ----------------
emit("namespace AttachMachine")
emit("{")
emit("    partial class Control_QuickOpe")
emit("    {")
emit("        /// <summary> ")
emit("        /// 必需的设计器变量。")
emit("        /// </summary>")
emit("        private System.ComponentModel.IContainer components = null;")
emit("")
emit("        //===== 2026-12-28 修改：左/右工位各补 6 张「各工位相机拍照位」卡片（A3/A4/A5/A6、B4/B5/B6），")
emit("        //      卡片统一压缩为 322×112、5 列一行，整页三块内容（相机拍照位 / 等待位 / 说明+状态）不滚动即可放下 =====")
emit("        private DevComponents.DotNetBar.TabControl tabControl_Quick;")
emit("        private DevComponents.DotNetBar.TabControlPanel tabPage_QuickLeft;")
emit("        private DevComponents.DotNetBar.TabItem tabItem_QuickLeft;")
emit("        private DevComponents.DotNetBar.TabControlPanel tabPage_QuickRight;")
emit("        private DevComponents.DotNetBar.TabItem tabItem_QuickRight;")
emit("        private System.Windows.Forms.Label lblGroupPhotoLeft;")
emit("        private System.Windows.Forms.Label lblGroupWaitLeft;")
emit("        private System.Windows.Forms.Label lblNoteLeft;")
emit("        private System.Windows.Forms.Label lblStatusLeft;")
emit("        private System.Windows.Forms.Label lblGroupPhotoRight;")
emit("        private System.Windows.Forms.Label lblGroupWaitRight;")
emit("        private System.Windows.Forms.Label lblNoteRight;")
emit("        private System.Windows.Forms.Label lblStatusRight;")
for side in ("L", "R"):
    for key, kind, data in all_cards[side]:
        emit("        private System.Windows.Forms.Panel p%s;" % key)
        emit("        private System.Windows.Forms.Label lbl%sT;" % key)
        emit("        private System.Windows.Forms.Label lbl%sD;" % key)
        if kind == "tray":
            emit("        private System.Windows.Forms.ComboBox cmb%sTray;" % side)
            emit("        private System.Windows.Forms.NumericUpDown num%sTray;" % side)
            emit("        private System.Windows.Forms.Label lbl%sTrayCell;" % side)
        emit("        private System.Windows.Forms.Button btn%s;" % key)
emit("        private System.Windows.Forms.FlowLayoutPanel flowPhotoLeft;")
emit("        private System.Windows.Forms.FlowLayoutPanel flowWaitLeft;")
emit("        private System.Windows.Forms.FlowLayoutPanel flowPhotoRight;")
emit("        private System.Windows.Forms.FlowLayoutPanel flowWaitRight;")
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
emit("            this.components = new System.ComponentModel.Container();")
emit("            this.tabControl_Quick = new DevComponents.DotNetBar.TabControl();")
emit("            this.tabPage_QuickLeft = new DevComponents.DotNetBar.TabControlPanel();")
emit("            this.tabPage_QuickRight = new DevComponents.DotNetBar.TabControlPanel();")
emit("            this.tabItem_QuickLeft = new DevComponents.DotNetBar.TabItem(this.components);")
emit("            this.tabItem_QuickRight = new DevComponents.DotNetBar.TabItem(this.components);")
emit("            this.lblGroupPhotoLeft = new System.Windows.Forms.Label();")
emit("            this.lblGroupWaitLeft = new System.Windows.Forms.Label();")
emit("            this.lblNoteLeft = new System.Windows.Forms.Label();")
emit("            this.lblStatusLeft = new System.Windows.Forms.Label();")
emit("            this.lblGroupPhotoRight = new System.Windows.Forms.Label();")
emit("            this.lblGroupWaitRight = new System.Windows.Forms.Label();")
emit("            this.lblNoteRight = new System.Windows.Forms.Label();")
emit("            this.lblStatusRight = new System.Windows.Forms.Label();")
emit("            this.flowPhotoLeft = new System.Windows.Forms.FlowLayoutPanel();")
emit("            this.flowWaitLeft = new System.Windows.Forms.FlowLayoutPanel();")
emit("            this.flowPhotoRight = new System.Windows.Forms.FlowLayoutPanel();")
emit("            this.flowWaitRight = new System.Windows.Forms.FlowLayoutPanel();")
for side in ("L", "R"):
    for key, kind, data in all_cards[side]:
        emit("            this.p%s = new System.Windows.Forms.Panel();" % key)
        emit("            this.lbl%sT = new System.Windows.Forms.Label();" % key)
        emit("            this.lbl%sD = new System.Windows.Forms.Label();" % key)
        emit("            this.btn%s = new System.Windows.Forms.Button();" % key)
        if kind == "tray":
            emit("            this.cmb%sTray = new System.Windows.Forms.ComboBox();" % side)
            emit("            this.num%sTray = new System.Windows.Forms.NumericUpDown();" % side)
            emit("            this.lbl%sTrayCell = new System.Windows.Forms.Label();" % side)
emit("            ((System.ComponentModel.ISupportInitialize)(this.tabControl_Quick)).BeginInit();")
emit("            this.tabControl_Quick.SuspendLayout();")
emit("            this.tabPage_QuickLeft.SuspendLayout();")
emit("            this.flowPhotoLeft.SuspendLayout();")
for key, kind, data in all_cards["L"]:
    if kind == "normal" and key.startswith("LWait"):
        continue
    if kind == "tray":
        emit("            this.p%s.SuspendLayout();" % key)
        emit("            ((System.ComponentModel.ISupportInitialize)(this.num%sTray)).BeginInit();" % "L")
    else:
        emit("            this.p%s.SuspendLayout();" % key)
emit("            this.flowWaitLeft.SuspendLayout();")
for key, kind, data in all_cards["L"]:
    if key.startswith("LWait"):
        emit("            this.p%s.SuspendLayout();" % key)
emit("            this.tabPage_QuickRight.SuspendLayout();")
emit("            this.flowPhotoRight.SuspendLayout();")
for key, kind, data in all_cards["R"]:
    if key.startswith("RWait"):
        continue
    if kind == "tray":
        emit("            this.p%s.SuspendLayout();" % key)
        emit("            ((System.ComponentModel.ISupportInitialize)(this.num%sTray)).BeginInit();" % "R")
    else:
        emit("            this.p%s.SuspendLayout();" % key)
emit("            this.flowWaitRight.SuspendLayout();")
for key, kind, data in all_cards["R"]:
    if key.startswith("RWait"):
        emit("            this.p%s.SuspendLayout();" % key)
emit("            this.SuspendLayout();")

# ---------------- tabControl_Quick ----------------
emit("            // ")
emit("            // tabControl_Quick")
emit("            // ")
emit("            this.tabControl_Quick.BackColor = System.Drawing.Color.White;")
emit("            this.tabControl_Quick.CanReorderTabs = false;")
emit("            this.tabControl_Quick.Controls.Add(this.tabPage_QuickRight);")
emit("            this.tabControl_Quick.Controls.Add(this.tabPage_QuickLeft);")
emit("            this.tabControl_Quick.Dock = System.Windows.Forms.DockStyle.Fill;")
emit("            this.tabControl_Quick.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));")
emit("            this.tabControl_Quick.Location = new System.Drawing.Point(0, 0);")
emit("            this.tabControl_Quick.Name = \"tabControl_Quick\";")
emit("            this.tabControl_Quick.SelectedTabFont = new System.Drawing.Font(\"宋体\", 12F, System.Drawing.FontStyle.Bold);")
emit("            this.tabControl_Quick.SelectedTabIndex = 0;")
emit("            this.tabControl_Quick.Size = new System.Drawing.Size(1753, 698);")
emit("            this.tabControl_Quick.TabIndex = 0;")
emit("            this.tabControl_Quick.TabLayoutType = DevComponents.DotNetBar.eTabLayoutType.FixedWithNavigationBox;")
emit("            this.tabControl_Quick.Tabs.Add(this.tabItem_QuickLeft);")
emit("            this.tabControl_Quick.Tabs.Add(this.tabItem_QuickRight);")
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
    emit("            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 10.5F, System.Drawing.FontStyle.Bold);" % tt)
    emit("            this.%s.ForeColor = %s;" % (tt, argb(st["title_fg"])))
    emit("            this.%s.Location = new System.Drawing.Point(10, 5);" % tt)
    emit("            this.%s.Name = \"%s\";" % (tt, tt))
    emit("            this.%s.Size = new System.Drawing.Size(300, 23);" % tt)
    emit("            this.%s.TabIndex = 0;" % tt)
    emit("            this.%s.Text = %s;" % (tt, csharp_str(title)))

    # 说明
    emit("            // ")
    emit("            // " + dd)
    emit("            // ")
    emit("            this.%s.AutoEllipsis = true;" % dd)
    emit("            this.%s.BackColor = System.Drawing.Color.Transparent;" % dd)
    if kind == "tray":
        emit("            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 8.5F);" % dd)
        emit("            this.%s.Location = new System.Drawing.Point(10, 28);" % dd)
        emit("            this.%s.Size = new System.Drawing.Size(300, 18);" % dd)
    else:
        emit("            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 9F);" % dd)
        emit("            this.%s.Location = new System.Drawing.Point(10, 29);" % dd)
        emit("            this.%s.Size = new System.Drawing.Size(300, 19);" % dd)
    emit("            this.%s.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));" % dd)
    emit("            this.%s.Name = \"%s\";" % (dd, dd))
    emit("            this.%s.TabIndex = 1;" % dd)
    emit("            this.%s.Text = %s;" % (dd, csharp_str(desc)))

    if kind == "tray":
        # 下拉框
        emit("            // ")
        emit("            // cmb%sTray" % side)
        emit("            // ")
        emit("            this.cmb%sTray.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;" % side)
        emit("            this.cmb%sTray.Font = new System.Drawing.Font(\"微软雅黑\", 9F);" % side)
        emit("            this.cmb%sTray.FormattingEnabled = true;" % side)
        emit("            this.cmb%sTray.Items.AddRange(new object[] {" % side)
        items = TRAY_ITEMS[side]
        for i, it in enumerate(items):
            suffix = "," if i < len(items) - 1 else "});"
            emit("            %s%s" % (csharp_str(it), suffix))
        emit("            this.cmb%sTray.Location = new System.Drawing.Point(10, 48);" % side)
        emit("            this.cmb%sTray.Name = \"cmb%sTray\";" % (side, side))
        emit("            this.cmb%sTray.Size = new System.Drawing.Size(178, 25);" % side)
        emit("            this.cmb%sTray.TabIndex = 2;" % side)
        # 穴位标签
        emit("            // ")
        emit("            // lbl%sTrayCell" % side)
        emit("            // ")
        emit("            this.lbl%sTrayCell.AutoSize = true;" % side)
        emit("            this.lbl%sTrayCell.BackColor = System.Drawing.Color.Transparent;" % side)
        emit("            this.lbl%sTrayCell.Font = new System.Drawing.Font(\"微软雅黑\", 9F);" % side)
        emit("            this.lbl%sTrayCell.Location = new System.Drawing.Point(192, 51);" % side)
        emit("            this.lbl%sTrayCell.Name = \"lbl%sTrayCell\";" % (side, side))
        emit("            this.lbl%sTrayCell.Size = new System.Drawing.Size(28, 16);" % side)
        emit("            this.lbl%sTrayCell.TabIndex = 3;" % side)
        emit("            this.lbl%sTrayCell.Text = \"穴位\";" % side)
        # 穴位数字框
        emit("            // ")
        emit("            // num%sTray" % side)
        emit("            // ")
        emit("            this.num%sTray.Font = new System.Drawing.Font(\"微软雅黑\", 9.5F);" % side)
        emit("            this.num%sTray.Location = new System.Drawing.Point(222, 44);" % side)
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
        emit("            this.num%sTray.Size = new System.Drawing.Size(58, 25);" % side)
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
    emit("            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 10.5F);" % bb)
    emit("            this.%s.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));" % bb)
    if kind == "tray":
        emit("            this.%s.Location = new System.Drawing.Point(10, 77);" % bb)
        emit("            this.%s.Size = new System.Drawing.Size(300, 30);" % bb)
        emit("            this.%s.TabIndex = 5;" % bb)
    else:
        emit("            this.%s.Location = new System.Drawing.Point(10, 64);" % bb)
        emit("            this.%s.Size = new System.Drawing.Size(300, 34);" % bb)
        emit("            this.%s.TabIndex = 2;" % bb)
    emit("            this.%s.Name = \"%s\";" % (bb, bb))
    emit("            this.%s.Text = %s;" % (bb, csharp_str(btn_text)))
    emit("            this.%s.UseVisualStyleBackColor = false;" % bb)
    emit("            this.%s.Click += new System.EventHandler(this.ShortcutButton_Click);" % bb)


def csharp_str(s):
    return '"' + s.replace('\\', '\\\\').replace('"', '\\"') + '"'


def emit_side(side):
    st = SIDE_STYLE[side]
    page = "tabPage_Quick" + ("Left" if side == "L" else "Right")
    lbl_photo = "lblGroupPhoto" + ("Left" if side == "L" else "Right")
    lbl_wait = "lblGroupWait" + ("Left" if side == "L" else "Right")
    lbl_note = "lblNote" + ("Left" if side == "L" else "Right")
    lbl_status = "lblStatus" + ("Left" if side == "L" else "Right")
    flow_photo = "flowPhoto" + ("Left" if side == "L" else "Right")
    flow_wait = "flowWait" + ("Left" if side == "L" else "Right")
    photo_cards = [c[0] for c in (LEFT_PHOTO if side == "L" else RIGHT_PHOTO)]
    wait_cards = [c[0] for c in (LEFT_WAIT if side == "L" else RIGHT_WAIT)]

    emit("            // ")
    emit("            // " + page)
    emit("            // ")
    emit("            this.%s.Controls.Add(this.%s);" % (page, lbl_photo))
    emit("            this.%s.Controls.Add(this.%s);" % (page, flow_photo))
    emit("            this.%s.Controls.Add(this.%s);" % (page, lbl_wait))
    emit("            this.%s.Controls.Add(this.%s);" % (page, flow_wait))
    emit("            this.%s.Controls.Add(this.%s);" % (page, lbl_note))
    emit("            this.%s.Controls.Add(this.%s);" % (page, lbl_status))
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
    emit("            this.%s.TabIndex = %d;" % (page, 0 if side == "L" else 1))
    emit("            this.%s.TabItem = this.tabItem_Quick%s;" % (page, "Left" if side == "L" else "Right"))

    # 分组标题一
    emit("            // ")
    emit("            // " + lbl_photo)
    emit("            // ")
    emit("            this.%s.AutoSize = true;" % lbl_photo)
    emit("            this.%s.BackColor = System.Drawing.Color.Transparent;" % lbl_photo)
    emit("            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 14F, System.Drawing.FontStyle.Bold);" % lbl_photo)
    emit("            this.%s.ForeColor = %s;" % (lbl_photo, argb(st["group_fg"])))
    emit("            this.%s.Location = new System.Drawing.Point(22, %d);" % (lbl_photo, LBL_PHOTO_Y))
    emit("            this.%s.Name = \"%s\";" % (lbl_photo, lbl_photo))
    emit("            this.%s.Size = new System.Drawing.Size(1054, 31);" % lbl_photo)
    emit("            this.%s.TabIndex = 0;" % lbl_photo)
    emit("            this.%s.Text = %s;" % (lbl_photo, csharp_str(GROUP_PHOTO[side])))

    # flowPhoto
    emit("            // ")
    emit("            // " + flow_photo)
    emit("            // ")
    for k in photo_cards:
        emit("            this.%s.Controls.Add(this.p%s);" % (flow_photo, k))
    emit("            this.%s.BackColor = %s;" % (flow_photo, argb(st["flow_bg"])))
    emit("            this.%s.Location = new System.Drawing.Point(%d, %d);" % (flow_photo, FLOW_X, FLOW_PHOTO_Y))
    emit("            this.%s.Name = \"%s\";" % (flow_photo, flow_photo))
    emit("            this.%s.Size = new System.Drawing.Size(%d, %d);" % (flow_photo, FLOW_W, FLOW_PHOTO_H))
    emit("            this.%s.TabIndex = 1;" % flow_photo)

    # 拍照卡片属性块
    for i, c in enumerate((LEFT_PHOTO if side == "L" else RIGHT_PHOTO)):
        key = c[0]
        kind = "tray" if "TrayPhoto" in key else "normal"
        emit_card(key, kind, c, side, i)

    # 分组标题二
    emit("            // ")
    emit("            // " + lbl_wait)
    emit("            // ")
    emit("            this.%s.AutoSize = true;" % lbl_wait)
    emit("            this.%s.BackColor = System.Drawing.Color.Transparent;" % lbl_wait)
    emit("            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 14F, System.Drawing.FontStyle.Bold);" % lbl_wait)
    emit("            this.%s.ForeColor = %s;" % (lbl_wait, argb(st["group_fg"])))
    emit("            this.%s.Location = new System.Drawing.Point(22, %d);" % (lbl_wait, LBL_WAIT_Y))
    emit("            this.%s.Name = \"%s\";" % (lbl_wait, lbl_wait))
    emit("            this.%s.Size = new System.Drawing.Size(614, 31);" % lbl_wait)
    emit("            this.%s.TabIndex = 2;" % lbl_wait)
    emit("            this.%s.Text = %s;" % (lbl_wait, csharp_str(GROUP_WAIT)))

    # flowWait
    emit("            // ")
    emit("            // " + flow_wait)
    emit("            // ")
    for k in wait_cards:
        emit("            this.%s.Controls.Add(this.p%s);" % (flow_wait, k))
    emit("            this.%s.BackColor = %s;" % (flow_wait, argb(st["flow_bg"])))
    emit("            this.%s.Location = new System.Drawing.Point(%d, %d);" % (flow_wait, FLOW_X, FLOW_WAIT_Y))
    emit("            this.%s.Name = \"%s\";" % (flow_wait, flow_wait))
    emit("            this.%s.Size = new System.Drawing.Size(%d, %d);" % (flow_wait, FLOW_W, FLOW_WAIT_H))
    emit("            this.%s.TabIndex = 3;" % flow_wait)

    for i, c in enumerate((LEFT_WAIT if side == "L" else RIGHT_WAIT)):
        emit_card(c[0], "normal", c, side, i)

    # 说明标签
    emit("            // ")
    emit("            // " + lbl_note)
    emit("            // ")
    emit("            this.%s.AutoEllipsis = true;" % lbl_note)
    emit("            this.%s.BackColor = System.Drawing.Color.Transparent;" % lbl_note)
    emit("            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 9F);" % lbl_note)
    emit("            this.%s.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));" % lbl_note)
    emit("            this.%s.Location = new System.Drawing.Point(24, %d);" % (lbl_note, NOTE_Y))
    emit("            this.%s.Name = \"%s\";" % (lbl_note, lbl_note))
    emit("            this.%s.Size = new System.Drawing.Size(1700, 22);" % lbl_note)
    emit("            this.%s.TabIndex = 4;" % lbl_note)
    emit("            this.%s.Text = %s;" % (lbl_note, csharp_str(NOTE[side])))

    # 状态栏
    emit("            // ")
    emit("            // " + lbl_status)
    emit("            // ")
    emit("            this.%s.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) " % lbl_status)
    emit("            | System.Windows.Forms.AnchorStyles.Right)));")
    emit("            this.%s.AutoEllipsis = true;" % lbl_status)
    emit("            this.%s.BackColor = System.Drawing.Color.Transparent;" % lbl_status)
    emit("            this.%s.Font = new System.Drawing.Font(\"微软雅黑\", 12F);" % lbl_status)
    emit("            this.%s.ForeColor = %s;" % (lbl_status, argb(st["status_fg"])))
    emit("            this.%s.Location = new System.Drawing.Point(22, %d);" % (lbl_status, STATUS_Y))
    emit("            this.%s.Name = \"%s\";" % (lbl_status, lbl_status))
    emit("            this.%s.Size = new System.Drawing.Size(1702, 30);" % lbl_status)
    emit("            this.%s.TabIndex = 5;" % lbl_status)
    emit("            this.%s.Text = \"状态：就绪\";" % lbl_status)

    # tabItem
    item = "tabItem_Quick" + ("Left" if side == "L" else "Right")
    emit("            // ")
    emit("            // " + item)
    emit("            // ")
    emit("            this.%s.AttachedControl = this.%s;" % (item, page))
    emit("            this.%s.BackColor = %s;" % (item, argb(st["page1"])))
    emit("            this.%s.BackColor2 = %s;" % (item, argb(st["page2"])))
    emit("            this.%s.Name = \"%s\";" % (item, item))
    if side == "L":
        emit("            this.%s.Text = \"◀ 左工位（A 转盘 · 上料/各工位相机）\";" % item)
    else:
        emit("            this.%s.Text = \"右工位（B 转盘 · 下料/各工位相机）▶\";" % item)
    emit("            this.%s.TextColor = %s;" % (item, argb(st["group_fg"])))


emit_side("L")
emit_side("R")

# Control 自身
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

# Resume 清单
emit("            ((System.ComponentModel.ISupportInitialize)(this.tabControl_Quick)).EndInit();")
emit("            this.tabControl_Quick.ResumeLayout(false);")
emit("            this.tabPage_QuickLeft.ResumeLayout(false);")
emit("            this.tabPage_QuickLeft.PerformLayout();")
emit("            this.flowPhotoLeft.ResumeLayout(false);")
for key, kind, data in all_cards["L"]:
    if key.startswith("LWait"):
        continue
    if kind == "tray":
        emit("            this.p%s.ResumeLayout(false);" % key)
        emit("            this.p%s.PerformLayout();" % key)
        emit("            ((System.ComponentModel.ISupportInitialize)(this.numLTray)).EndInit();")
    else:
        emit("            this.p%s.ResumeLayout(false);" % key)
emit("            this.flowWaitLeft.ResumeLayout(false);")
for key, kind, data in all_cards["L"]:
    if key.startswith("LWait"):
        emit("            this.p%s.ResumeLayout(false);" % key)
emit("            this.tabPage_QuickRight.ResumeLayout(false);")
emit("            this.tabPage_QuickRight.PerformLayout();")
emit("            this.flowPhotoRight.ResumeLayout(false);")
for key, kind, data in all_cards["R"]:
    if key.startswith("RWait"):
        continue
    if kind == "tray":
        emit("            this.p%s.ResumeLayout(false);" % key)
        emit("            this.p%s.PerformLayout();" % key)
        emit("            ((System.ComponentModel.ISupportInitialize)(this.numRTray)).EndInit();")
    else:
        emit("            this.p%s.ResumeLayout(false);" % key)
emit("            this.flowWaitRight.ResumeLayout(false);")
for key, kind, data in all_cards["R"]:
    if key.startswith("RWait"):
        emit("            this.p%s.ResumeLayout(false);" % key)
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
