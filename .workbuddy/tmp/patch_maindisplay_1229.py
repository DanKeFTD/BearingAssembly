# -*- coding: utf-8 -*-
"""2026-12-29 生产统计：主界面 Form_Auto_MainDisplay 生产数据区改版
- 旧统计框(生产总数/箱体总数/纸板计数/上方NG抛料/下方NG抛料) 设计器与赋值全部注释保留
- 新统计框10个：外壳计数/外壳盘数/G2计数/G3计数/G2G3盘数(共用)/底盖计数/底盖盘数/OK成品计数/OK盘数/NG成品计数
- CT/UPH/时间框重排到下面两行
"""
import io, os, re

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1229"
DES = os.path.join(ROOT, "MainCode/01—FormAutoRun/Form_Auto_MainDisplay.Designer.cs")
CS = os.path.join(ROOT, "MainCode/01—FormAutoRun/Form_Auto_MainDisplay.cs")


def load(p):
    with io.open(p, "r", encoding="utf-8-sig", newline=None) as f:
        return f.read()


def save(p, s):
    with io.open(p, "w", encoding="utf-8-sig", newline="\r\n") as f:
        f.write(s)


def rep(s, old, new, count=1):
    assert s.count(old) == count, "anchor count=%d (expect %d):\n%s" % (s.count(old), count, old[:160])
    return s.replace(old, new)


# ============================================================
# 1、Designer
# ============================================================
s = load(DES)

OLD = ["lab_MatSum", "lab_BoxSum", "lab_BaffleSum", "lab_UpThrowCount", "lab_DownThrowCount"]

# 1.1 注释旧 label 的 new 声明行
def comment_new_line(text, name):
    line = "            this.%s = new DevComponents.DotNetBar.LabelX();" % name
    assert text.count(line) == 1, name
    return text.replace(line, "            //" + line.strip() + "   //【2026-12-29 修改前原文：旧生产统计框，已注释停用】")

for n in OLD:
    s = comment_new_line(s, n)

# 1.2 新 label new 声明行（插在 lab_UPH 之后）
NEW = [
    ("lab_ShellSum",  "外壳计数",        18,  28, 251),
    ("lab_ShellTray", "外壳盘数",        190, 28, 252),
    ("lab_G2Sum",     "G2计数",          362, 28, 253),
    ("lab_G3Sum",     "G3计数",          534, 28, 254),
    ("lab_G23Tray",   "G2G3盘数(共用)",  706, 28, 255),
    ("lab_CapSum",    "底盖计数",        18,  84, 256),
    ("lab_CapTray",   "底盖盘数",        190, 84, 257),
    ("lab_OKSum",     "OK成品计数",      362, 84, 258),
    ("lab_OKTray",    "OK盘数",          534, 84, 259),
    ("lab_NGSum",     "NG成品计数",      706, 84, 260),
]
anchor = "            this.lab_UPH = new DevComponents.DotNetBar.LabelX();"
assert s.count(anchor) == 1
ins = anchor + "\n"
ins += "            //===== 2026-12-29 新增：生产统计新标签（外壳/G2/G3共用盘数/底盖/OK成品/NG成品）=====\n"
for name, _, _, _, _ in NEW:
    ins += "            this.%s = new DevComponents.DotNetBar.LabelX();\n" % name
s = rep(s, anchor, ins.rstrip("\n"))

# 1.3 注释旧 label 的配置块（整块，每行前加 //）
hdr_re = re.compile(r"(?m)^            // \n            // (?P<name>[^\n]+)\n            // \n")
matches = list(hdr_re.finditer(s))
spans = []
for i, m in enumerate(matches):
    start = m.start()
    end = matches[i + 1].start() if i + 1 < len(matches) else len(s)
    spans.append((m.group("name").strip(), start, end))

out = []
pos = 0
for name, st, en in spans:
    if name in OLD:
        out.append(s[pos:st])
        out.append("            //===== 2026-12-29 修改：旧生产统计框配置整块注释停用（%s）=====\n" % name)
        block = s[st:en]
        for line in block.split("\n")[:-1] if block.endswith("\n") else block.split("\n"):
            out.append("//" + line + "\n" if line else line + "\n")
        # 去掉多余末尾换行处理：block 以 \n 结尾，逐行加 // 后保持行数
        pos = en
out.append(s[pos:])
s = "".join(out)
# 修正：如果块尾有空行会多一空行，无碍。

# 1.4 注释旧 label 的 Controls.Add，并加入新 label 的 Controls.Add
old_add_anchor = []
for n in OLD:
    line = "            this.groupBox4.Controls.Add(this.%s);" % n
    assert s.count(line) == 1, n
    s = s.replace(line, "            //" + line.strip() + "   //【2026-12-29 注释：旧生产统计框】")
new_adds = "".join("            this.groupBox4.Controls.Add(this.%s);\n" % n for n, _, _, _, _ in NEW)
add_anchor = "            //this.groupBox4.Controls.Add(this.lab_BoxSum);   //【2026-12-29 注释：旧生产统计框】"
s = rep(s, add_anchor, add_anchor + "\n" + new_adds.rstrip("\n"))

# 1.5 分组标题
s = rep(s, '            this.groupBox4.Text = "生产数据";', '            this.groupBox4.Text = "生产统计";   //===== 2026-12-29 修改：原为“生产数据” =====')

# 1.6 新 label 配置块（插在 // lab_UPH 块之后、// groupBox3 块之前）
new_blocks = ""
for name, title, x, y, tab in NEW:
    new_blocks += (
        "            // \n"
        "            // %s\n"
        "            // \n"
        "            this.%s.BackColor = System.Drawing.Color.White;\n"
        "            // \n"
        "            // \n"
        "            // \n"
        "            this.%s.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;\n"
        "            this.%s.Font = new System.Drawing.Font(\"宋体\", 8.5F);\n"
        "            this.%s.ForeColor = System.Drawing.Color.Black;\n"
        "            this.%s.Location = new System.Drawing.Point(%d, %d);\n"
        "            this.%s.Name = \"%s\";\n"
        "            this.%s.Size = new System.Drawing.Size(162, 46);\n"
        "            this.%s.TabIndex = %d;\n"
        "            this.%s.Text = \"%s\\r\\n\\r\\n0\";\n"
        "            this.%s.TextAlignment = System.Drawing.StringAlignment.Center;\n"
        "            // \n"
    ) % (name, name, name, name, name, name, x, y, name, name, name, name, tab, name, title, name)
ghdr = "            // \n            // groupBox3\n            // \n"
assert s.count(ghdr) == 1
s = rep(s, ghdr, new_blocks + ghdr)

# 1.7 CT/UPH/时间框重排
def move_label(text, name, x, y, w=162, h=46):
    ms = list(hdr_re.finditer(text))
    for i, m in enumerate(ms):
        if m.group("name").strip() == name:
            st = m.end()
            en = ms[i + 1].start() if i + 1 < len(ms) else len(text)
            block = text[st:en]
            block2 = re.sub(r"Location = new System\.Drawing\.Point\([^)]*\);",
                            "Location = new System.Drawing.Point(%d, %d);" % (x, y), block)
            block2 = re.sub(r"Size = new System\.Drawing\.Size\([^)]*\);",
                            "Size = new System.Drawing.Size(%d, %d);" % (w, h), block2)
            assert block2 != block, name
            return text[:st] + block2 + text[en:]
    raise AssertionError("label not found: " + name)

s = move_label(s, "lab_CT", 18, 140)
s = move_label(s, "lab_UPH", 190, 140)
s = move_label(s, "lab_自动运行时间", 362, 140)
s = move_label(s, "lab_待机时间", 534, 140)
s = move_label(s, "lab_暂停时间", 706, 140)
s = move_label(s, "lab_报警时间", 18, 196)

# 1.8 字段声明：注释旧 5 个，新增 10 个
for n in OLD:
    line = "        private DevComponents.DotNetBar.LabelX %s;" % n
    assert s.count(line) == 1, n
    s = s.replace(line, "        //" + line.strip() + "   //【2026-12-29 注释：旧生产统计框】")
decl_anchor = "        private DevComponents.DotNetBar.LabelX lab_UPH;"
assert s.count(decl_anchor) == 1
new_decl = "\n        //===== 2026-12-29 新增：生产统计新标签字段 =====\n"
new_decl += "\n".join("        private DevComponents.DotNetBar.LabelX %s;" % n for n, _, _, _, _ in NEW)
s = rep(s, decl_anchor, decl_anchor + new_decl)

save(DES, s)
print("Designer ok, lines =", s.count("\n") + 1)

# ============================================================
# 2、Form_Auto_MainDisplay.cs
# ============================================================
c = load(CS)

# 2.1 Load 底色
old_load = """            lab_MatSum.BackColor = Color.Aquamarine;
            lab_BoxSum.BackColor = Color.Aquamarine;

            lab_BaffleSum.BackColor = Color.Aquamarine;

            lab_UpThrowCount.BackColor = Color.Aquamarine;
            lab_DownThrowCount.BackColor = Color.Aquamarine;
"""
new_load = """            //===== 2026-12-29 修改：旧生产统计框已停用，底色改给新统计标签（旧行注释保留在下面）=====
            foreach (Control ctl in new Control[] { lab_ShellSum, lab_ShellTray, lab_G2Sum, lab_G3Sum, lab_G23Tray,
                                                    lab_CapSum, lab_CapTray, lab_OKSum, lab_OKTray, lab_NGSum })
            {
                ctl.BackColor = Color.Aquamarine;
            }
            //【2026-12-29 修改前原文】
            //lab_MatSum.BackColor = Color.Aquamarine;
            //lab_BoxSum.BackColor = Color.Aquamarine;
            //lab_BaffleSum.BackColor = Color.Aquamarine;
            //lab_UpThrowCount.BackColor = Color.Aquamarine;
            //lab_DownThrowCount.BackColor = Color.Aquamarine;
"""
c = rep(c, old_load, new_load)

# 2.2 ShowAutoRunData 文本
old_show = """            //显示生产数据
            lab_MatSum.Text = "生产总数" + "\\r\\n" + "\\r\\n" + MainData.ProductOpe.MatSum.ToString();
            lab_BoxSum.Text = "生产箱数" + "\\r\\n" + "\\r\\n" + MainData.ProductOpe.BoxSum.ToString();
            lab_BaffleSum.Text = "纸板计数" + "\\r\\n" + "\\r\\n" + MainData.ProductOpe.BaffleSum.ToString();

            lab_UpThrowCount.Text = "上方NG抛料" + "\\r\\n" + "\\r\\n" + MainData.ProductOpe.UPNgThrowCount.ToString();
            lab_DownThrowCount.Text = "下方NG抛料" + "\\r\\n" + "\\r\\n" + MainData.ProductOpe.DownNgThrowCount.ToString();
"""
new_show = """            //显示生产数据
            //===== 2026-12-29 修改：生产统计改显示 外壳/G2/G3(共用盘数)/底盖/OK成品+OK盘数/NG成品（旧显示注释保留在下面）=====
            lab_ShellSum.Text = "外壳计数" + "\\r\\n" + "\\r\\n" + MainData.ProductOpe.ShellSum.ToString();
            lab_ShellTray.Text = "外壳盘数" + "\\r\\n" + "\\r\\n" + MainData.ProductOpe.ShellTrayNum.ToString();
            lab_G2Sum.Text = "G2计数" + "\\r\\n" + "\\r\\n" + MainData.ProductOpe.G2Sum.ToString();
            lab_G3Sum.Text = "G3计数" + "\\r\\n" + "\\r\\n" + MainData.ProductOpe.G3Sum.ToString();
            lab_G23Tray.Text = "G2G3盘数(共用)" + "\\r\\n" + "\\r\\n" + MainData.ProductOpe.G23TrayNum.ToString();
            lab_CapSum.Text = "底盖计数" + "\\r\\n" + "\\r\\n" + MainData.ProductOpe.CapSum.ToString();
            lab_CapTray.Text = "底盖盘数" + "\\r\\n" + "\\r\\n" + MainData.ProductOpe.CapTrayNum.ToString();
            lab_OKSum.Text = "OK成品计数" + "\\r\\n" + "\\r\\n" + MainData.ProductOpe.OKProSum.ToString();
            lab_OKTray.Text = "OK盘数" + "\\r\\n" + "\\r\\n" + MainData.ProductOpe.OKTrayNum.ToString();
            lab_NGSum.Text = "NG成品计数" + "\\r\\n" + "\\r\\n" + MainData.ProductOpe.NGProSum.ToString();
            //【2026-12-29 修改前原文】
            //lab_MatSum.Text = "生产总数" + "\\r\\n" + "\\r\\n" + MainData.ProductOpe.MatSum.ToString();
            //lab_BoxSum.Text = "生产箱数" + "\\r\\n" + "\\r\\n" + MainData.ProductOpe.BoxSum.ToString();
            //lab_BaffleSum.Text = "纸板计数" + "\\r\\n" + "\\r\\n" + MainData.ProductOpe.BaffleSum.ToString();
            //lab_UpThrowCount.Text = "上方NG抛料" + "\\r\\n" + "\\r\\n" + MainData.ProductOpe.UPNgThrowCount.ToString();
            //lab_DownThrowCount.Text = "下方NG抛料" + "\\r\\n" + "\\r\\n" + MainData.ProductOpe.DownNgThrowCount.ToString();
"""
c = rep(c, old_show, new_show)
save(CS, c)
print("Form cs ok, lines =", c.count("\n") + 1)
