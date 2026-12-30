# -*- coding: utf-8 -*-
"""
修整 Form_PickPutPara.Designer.cs：
  1) 6 个参数块统一 x=6、纵向 pitch 90（块高 78 + 间距 12）
  2) A/B 两块数值列宽 120 -> 96，与拍照/扫码表同一列网格；表宽 610 -> 510，首列表头 114 -> 90
  3) 上料吸嘴扫码位补上「数据：/获取当前位置」行标题（新控件 lblFeedScanTitle/Data/Get）
  4) 下料吸嘴扫码位首列改用命名正确的 lblUnFeedScan* 控件
  5) 新增「轴绑定与操作说明」面板 + 下料扫码位右侧注释
所有替换都断言命中次数，漏一处就报错退出，不写文件。
"""
import io
import re
import sys

PATH = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1125/MainCode/03—FormStation/MovePara/FormPickPutPar/Form_PickPutPara.Designer.cs"

with io.open(PATH, "r", encoding="utf-8-sig", newline="") as f:
    text = f.read()

EOL = "\r\n" if "\r\n" in text else "\n"
lines = text.splitlines(True)
print("lines=%d eol=%r" % (len(lines), repr(EOL)))


def find_one(pattern, desc):
    hits = [i for i, ln in enumerate(lines) if re.search(pattern, ln.rstrip("\r\n"))]
    if len(hits) != 1:
        sys.exit("!! %s 命中 %d 处（应为 1）：%s" % (desc, len(hits), pattern))
    return hits[0]


def replace_in_line(idx, old, new, desc):
    if old not in lines[idx]:
        sys.exit("!! %s 行内找不到 %r" % (desc, old))
    lines[idx] = lines[idx].replace(old, new, 1)


def insert_after(idx, block, desc):
    lines[idx + 1:idx + 1] = [b + EOL for b in block]


def insert_before(idx, block, desc):
    lines[idx:idx] = [b + EOL for b in block]


# ---------------------------------------------------------------- 1) 位置（统一 pitch 90）
MOVES = [
    ("tableLayoutPanelA", (6, 39), (6, 30)),
    ("tableLayoutPanelB", (6, 121), (6, 120)),
    ("tableLayoutPanelFeedPhoto", (6, 220), (6, 210)),
    ("tableLayoutPanelFeedScan", (6, 303), (6, 300)),
    ("tableLayoutPanelUnFeedPhoto", (6, 406), (6, 390)),
    ("tableLayoutPanelUnFeedScan", (6, 488), (6, 480)),
]
for name, old, new in MOVES:
    old_s = "this.%s.Location = new System.Drawing.Point(%d, %d);" % (name, old[0], old[1])
    new_s = "this.%s.Location = new System.Drawing.Point(%d, %d);" % (name, new[0], new[1])
    replace_in_line(find_one(re.escape(old_s), name + " Location"), old_s, new_s, name + " Location")

# ---------------------------------------------------------------- 2) A/B 列宽与表宽
for name in ("tableLayoutPanelA", "tableLayoutPanelB"):
    idx = find_one(r"this\.%s\.ColumnCount = 5;" % name, name + " ColumnCount")
    for k in range(1, 5):
        old = ("this.%s.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle("
               "System.Windows.Forms.SizeType.Absolute, 120F));" % name)
        new = ("this.%s.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle("
               "System.Windows.Forms.SizeType.Absolute, 96F));" % name)
        replace_in_line(idx + 1 + k, old, new, "%s ColumnStyles[%d]" % (name, k))

    old_s = "this.%s.Size = new System.Drawing.Size(610, 78);" % name
    new_s = "this.%s.Size = new System.Drawing.Size(510, 78);" % name
    replace_in_line(find_one(re.escape(old_s), name + " Size"), old_s, new_s, name + " Size")

for lbl in ("lblA_外壳取料Z", "lblA_G2放料Z", "lblA_G3放料Z", "lblA_中转放料Z",
            "lblB_中转取料Z", "lblB_G3放料Z", "lblB_成品放料Z", "lblB_盖子取料Z"):
    old_s = "this.%s.Size = new System.Drawing.Size(114, 17);" % lbl
    new_s = "this.%s.Size = new System.Drawing.Size(90, 17);" % lbl
    replace_in_line(find_one(re.escape(old_s), lbl + " Size"), old_s, new_s, lbl + " Size")

# ---------------------------------------------------------------- 3) 上料扫码表首列
# 原文件里 lblFeedScanTitle/Data/Get 三个控件已定义好，只是从来没有 Add 进表格（所以是空白格），
# 这里只把它们挂到 (0,0)/(0,1)/(0,2)，再统一文字，不新建控件。
old_s = "this.tableLayoutPanelFeedScan.Controls.Add(this.labelX4, 0, 0);"
replace_in_line(find_one(re.escape(old_s), "labelX4 Add"), old_s,
                "this.tableLayoutPanelFeedScan.Controls.Add(this.lblFeedScanTitle, 0, 0);",
                "扫码表首列 Title")
idx = find_one(r"this\.tableLayoutPanelFeedScan\.Controls\.Add\(this\.lblFeedScanTitle, 0, 0\);", "扫码 Title Add")
insert_after(idx, [
    "            this.tableLayoutPanelFeedScan.Controls.Add(this.lblFeedScanData, 0, 1);",
    "            this.tableLayoutPanelFeedScan.Controls.Add(this.lblFeedScanGet, 0, 2);",
], "扫码表首列 Data/Get")

replace_in_line(find_one(r'this\.lblFeedScanTitle\.Text = "上料扫码位";', "FeedScanTitle Text"),
                '"上料扫码位"', '"上料吸嘴扫码位"', "FeedScanTitle Text")
replace_in_line(find_one(r'this\.lblFeedScanData\.Text = "数据";', "FeedScanData Text"),
                '"数据"', '"数据："', "FeedScanData Text")

# ---------------------------------------------------------------- 4) 下料扫码表首列
for old_name, new_name, row in (("lblFeedTitle", "lblUnFeedScanTitle", 0),
                                ("lblFeedData", "lblUnFeedScanData", 1),
                                ("lblFeedGet", "lblUnFeedScanGet", 2)):
    old_s = "this.tableLayoutPanelUnFeedScan.Controls.Add(this.%s, 0, %d);" % (old_name, row)
    new_s = "this.tableLayoutPanelUnFeedScan.Controls.Add(this.%s, 0, %d);" % (new_name, row)
    replace_in_line(find_one(re.escape(old_s), old_name + " Add"), old_s, new_s, old_name + " 换名")

replace_in_line(find_one(r'this\.lblUnFeedScanTitle\.Text = "下料扫码位";', "UnFeedScanTitle Text"),
                '"下料扫码位"', '"下料吸嘴扫码位"', "UnFeedScanTitle Text")
replace_in_line(find_one(r'this\.lblUnFeedScanData\.Text = "数据";', "UnFeedScanData Text"),
                '"数据"', '"数据："', "UnFeedScanData Text")

# ---------------------------------------------------------------- 5) 轴绑定说明面板 + 注释
idx = find_one(r"this\.panel_Axis = new System\.Windows\.Forms\.Panel\(\);", "panel_Axis new")
insert_after(idx, [
    "            this.panel_Hint = new System.Windows.Forms.Panel();",
    "            this.lblHintTitle = new DevComponents.DotNetBar.LabelX();",
    "            this.lblHint1 = new DevComponents.DotNetBar.LabelX();",
    "            this.lblHint2 = new DevComponents.DotNetBar.LabelX();",
    "            this.lblHint3 = new DevComponents.DotNetBar.LabelX();",
    "            this.lblHint4 = new DevComponents.DotNetBar.LabelX();",
    "            this.lblHint5 = new DevComponents.DotNetBar.LabelX();",
    "            this.lblHint6 = new DevComponents.DotNetBar.LabelX();",
    "            this.lblUnFeedScanNote = new DevComponents.DotNetBar.LabelX();",
], "面板 new")

idx = find_one(r"private System\.Windows\.Forms\.Panel panel_Axis;", "panel_Axis 字段")
insert_after(idx, [
    "        private System.Windows.Forms.Panel panel_Hint;",
    "        private DevComponents.DotNetBar.LabelX lblHintTitle;",
    "        private DevComponents.DotNetBar.LabelX lblHint1;",
    "        private DevComponents.DotNetBar.LabelX lblHint2;",
    "        private DevComponents.DotNetBar.LabelX lblHint3;",
    "        private DevComponents.DotNetBar.LabelX lblHint4;",
    "        private DevComponents.DotNetBar.LabelX lblHint5;",
    "        private DevComponents.DotNetBar.LabelX lblHint6;",
    "        private DevComponents.DotNetBar.LabelX lblUnFeedScanNote;",
], "面板字段")


def hint_label(name, text, y, size=8, bold=False, argb=None, w=480, h=17):
    font = ('new System.Drawing.Font("宋体", %sF, System.Drawing.FontStyle.Bold)' % size) if bold \
        else ('new System.Drawing.Font("宋体", %sF)' % size)
    color = ("System.Drawing.Color.FromArgb(((int)(((byte)(%d)))), ((int)(((byte)(%d)))), ((int)(((byte)(%d)))))"
             % argb) if argb else "System.Drawing.Color.Black"
    return [
        "            // ",
        "            // %s" % name,
        "            // ",
        "            this.%s.BackColor = System.Drawing.Color.Transparent;" % name,
        "            this.%s.BackgroundStyle.BackColor = System.Drawing.Color.Transparent;" % name,
        "            this.%s.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;" % name,
        "            this.%s.Font = %s;" % (name, font),
        "            this.%s.ForeColor = %s;" % (name, color),
        "            this.%s.Location = new System.Drawing.Point(8, %d);" % (name, y),
        "            this.%s.Name = \"%s\";" % (name, name),
        "            this.%s.Size = new System.Drawing.Size(%d, %d);" % (name, w, h),
        "            this.%s.Text = \"%s\";" % (name, text),
        "            ",
    ]


note_block = [
    "            // ",
    "            // lblUnFeedScanNote",
    "            // ",
    "            this.lblUnFeedScanNote.BackColor = System.Drawing.Color.Transparent;",
    "            this.lblUnFeedScanNote.BackgroundStyle.BackColor = System.Drawing.Color.Transparent;",
    "            this.lblUnFeedScanNote.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;",
    "            this.lblUnFeedScanNote.Font = new System.Drawing.Font(\"宋体\", 8F);",
    "            this.lblUnFeedScanNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));",
    "            this.lblUnFeedScanNote.Location = new System.Drawing.Point(722, 490);",
    "            this.lblUnFeedScanNote.Name = \"lblUnFeedScanNote\";",
    "            this.lblUnFeedScanNote.Size = new System.Drawing.Size(290, 34);",
    "            this.lblUnFeedScanNote.Text = \"盖子吸嘴不扫码（下料只用 G3吸头 / 夹爪 两组）\";",
    "            ",
]

panel_block = [
    "            // ",
    "            // panel_Hint",
    "            // ",
    "            this.panel_Hint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(211)))), ((int)(((byte)(211)))));",
    "            this.panel_Hint.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;",
    "            this.panel_Hint.Controls.Add(this.lblHintTitle);",
    "            this.panel_Hint.Controls.Add(this.lblHint1);",
    "            this.panel_Hint.Controls.Add(this.lblHint2);",
    "            this.panel_Hint.Controls.Add(this.lblHint3);",
    "            this.panel_Hint.Controls.Add(this.lblHint4);",
    "            this.panel_Hint.Controls.Add(this.lblHint5);",
    "            this.panel_Hint.Controls.Add(this.lblHint6);",
    "            this.panel_Hint.Location = new System.Drawing.Point(522, 30);",
    "            this.panel_Hint.Name = \"panel_Hint\";",
    "            this.panel_Hint.Size = new System.Drawing.Size(500, 160);",
    "            this.panel_Hint.TabIndex = 280;",
    "            ",
]
panel_block += hint_label("lblHintTitle", "轴绑定与操作说明", 6, size=9, bold=True)
panel_block += hint_label("lblHint1", "① 点列标题：该参数绑定的轴走到此值（右侧控制台自动切到同一支轴）", 30)
panel_block += hint_label("lblHint2", "② 点「写入」：把该轴当前位置填进参数框（点「保存」才落盘）", 50)
panel_block += hint_label("lblHint3", "③ 标题变绿：该轴已停在该参数位置（容差见轴参数的允许偏差）", 70)
panel_block += hint_label("lblHint4", "A 侧 Z：Z2=夹爪   Z3=G2吸头   Z4=G3吸头   Z1=中转头", 92, argb=(0, 51, 102))
panel_block += hint_label("lblHint5", "B 侧 Z：Z1=G3吸头（中转取料 / G3放料）  Z2=夹爪  Z3=盖子吸嘴", 112, argb=(0, 51, 102))
panel_block += hint_label("lblHint6", "X/Y：A=左搬运XY·左扫码XY   B=右搬运XY·右扫码XY   Z=各吸头自己的 Z", 132, argb=(0, 51, 102))

idx = find_one(r"^            // Form_PickPutPara$", "Form 注释块")
insert_before(idx, note_block + panel_block, "说明面板属性块")

idx = find_one(r"this\.Controls\.Add\(this\.panel_Axis\);", "panel_Axis Add")
insert_after(idx, [
    "            this.Controls.Add(this.panel_Hint);",
    "            this.Controls.Add(this.lblUnFeedScanNote);",
], "顶层 Add")

# ---------------------------------------------------------------- 写回
with io.open(PATH, "w", encoding="utf-8-sig", newline="") as f:
    f.write("".join(lines))
print("OK 写入")
