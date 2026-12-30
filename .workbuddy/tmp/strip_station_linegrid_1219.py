# -*- coding: utf-8 -*-
"""
2026-12-19 修改：
  用户要求：点胶参数已经统一在「点胶示教」页面里设置，A3/A6/B6 三个工位位置参数窗口
  里的「点胶线参数表格（dgv_Lines：启用/开始XY/终点XY/开胶位置/关胶位置/点胶Z/点胶速度）」属于多余，
  从三个窗口里删掉。
  按项目约定：旧代码一律注释保留，不直接删除；只改这 6 个文件（3 个 .cs + 3 个 .Designer.cs）。
  保留不动：ABStationPara.cs 里的 LinePos/DisLineList 数据模型、LinePosGridBinder.cs（其它地方还在用）。
"""
import io
import os

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
DIR = os.path.join(ROOT, "MainCode", "03\u2014FormStation", "MovePara", "FormABStationPara")

MARK = "//===== 2026-12-19 修改：点胶参数已统一在点胶示教里设置，删除本工位页里多余的点胶线参数表格（旧代码保留在下面注释里）====="


def read(path):
    with io.open(path, "r", encoding="utf-8-sig", newline="") as f:
        return f.read()


def write(path, text):
    with io.open(path, "w", encoding="utf-8-sig", newline="") as f:
        f.write(text)


def lines_of(text):
    # 保留 CRLF：按 \n 切分，行尾仍带 \r
    return text.split("\n")


def join(lines):
    return "\n".join(lines)


def comment_range(lines, start, end, indent="            "):
    """1-based 闭区间 [start,end]：每行前面加 //，并在前面插入一行标记"""
    out = []
    out.append(indent + MARK + "\r")
    for i in range(start - 1, end):
        out.append("//" + lines[i])
    lines[start - 1:end] = out
    return lines


def replace_once(text, old, new):
    n = text.count(old)
    assert n == 1, "expect 1 occurrence, got %d for: %r" % (n, old[:80])
    return text.replace(old, new)


# ---------------------------------------------------------------- Designer: A3
p = os.path.join(DIR, "Form_A3GluePos.Designer.cs")
t = read(p)
ls = lines_of(t)
# 行号自下往上处理，避免错位（以 2026-12-19 读到的原始文件为准）
assert "this.Controls.Add(this.dgv_Lines);" in ls[155 - 1], ls[155 - 1]
assert "this.dgv_Lines = new System.Windows.Forms.DataGridView();" in ls[33 - 1], ls[33 - 1]
assert "this.col_LineNo = new" in ls[25 - 1], ls[25 - 1]
assert "// col_LineNo" in ls[37 - 1], ls[37 - 1]
assert "this.dgv_Lines.TabIndex = 0;" in ls[92 - 1], ls[92 - 1]
assert "private System.Windows.Forms.DataGridViewTextBoxColumn col_LineNo;" in ls[172 - 1], ls[172 - 1]
assert "private System.Windows.Forms.DataGridView dgv_Lines;" in ls[180 - 1], ls[180 - 1]

comment_range(ls, 172, 180)
comment_range(ls, 155, 155)
comment_range(ls, 37, 92)
comment_range(ls, 25, 33)
t = join(ls)
# 表格删掉后，把气缸页签上移到原来表格的位置，避免窗体顶部空一大块
old = "            this.tabControl_Cyl.Location = new System.Drawing.Point(6, 368);\r"
new = ("            //===== 2026-12-19 修改：点胶线表格已删除，气缸页签上移到顶部（旧位置 368 注释保留）=====\r\n"
       "            //this.tabControl_Cyl.Location = new System.Drawing.Point(6, 368);\r\n"
       "            this.tabControl_Cyl.Location = new System.Drawing.Point(6, 16);\r")
t = replace_once(t, old, new)
write(p, t)
print("ok A3 Designer")

# ---------------------------------------------------------------- Designer: A6
p = os.path.join(DIR, "Form_A6GreasePos.Designer.cs")
t = read(p)
ls = lines_of(t)
assert "this.col_LineNo = new" in ls[25 - 1], ls[25 - 1]
assert "this.dgv_Lines = new System.Windows.Forms.DataGridView();" in ls[81 - 1], ls[81 - 1]
assert "this.dgv_Lines)).BeginInit();" in ls[102 - 1], ls[102 - 1]
assert "// col_LineNo" in ls[141 - 1], ls[141 - 1]
assert 'this.col_CloseX.Name = "col_CloseX";' in ls[188 - 1], ls[188 - 1]
assert "// dgv_Lines" in ls[1145 - 1], ls[1145 - 1]
assert "this.dgv_Lines.TabIndex = 48;" in ls[1168 - 1], ls[1168 - 1]
assert "this.Controls.Add(this.dgv_Lines);" in ls[1197 - 1], ls[1197 - 1]
assert "this.dgv_Lines)).EndInit();" in ls[1230 - 1], ls[1230 - 1]
assert "private System.Windows.Forms.DataGridViewTextBoxColumn col_LineNo;" in ls[1237 - 1], ls[1237 - 1]
assert "private System.Windows.Forms.DataGridView dgv_Lines;" in ls[1293 - 1], ls[1293 - 1]

comment_range(ls, 1237, 1244)
comment_range(ls, 1293, 1293)
comment_range(ls, 1230, 1230)
comment_range(ls, 1197, 1197)
comment_range(ls, 1145, 1168)
comment_range(ls, 141, 188)
comment_range(ls, 102, 102)
comment_range(ls, 81, 81)
comment_range(ls, 25, 32)
write(p, join(ls))
print("ok A6 Designer")

# ---------------------------------------------------------------- Designer: B6
p = os.path.join(DIR, "Form_B6GreasePos.Designer.cs")
t = read(p)
ls = lines_of(t)
assert "this.col_LineNo = new" in ls[25 - 1], ls[25 - 1]
assert "this.dgv_Lines = new System.Windows.Forms.DataGridView();" in ls[81 - 1], ls[81 - 1]
assert "// col_LineNo" in ls[102 - 1], ls[102 - 1]
assert 'this.col_CloseX.Width = 90;' in ls[141 - 1], ls[141 - 1]
assert "// dgv_Lines" in ls[1006 - 1], ls[1006 - 1]
assert "this.dgv_Lines.TabIndex = 48;" in ls[1019 - 1], ls[1019 - 1]
assert "this.Controls.Add(this.dgv_Lines);" in ls[1082 - 1], ls[1082 - 1]
assert "private System.Windows.Forms.DataGridViewTextBoxColumn col_LineNo;" in ls[1120 - 1], ls[1120 - 1]
assert "private System.Windows.Forms.DataGridView dgv_Lines;" in ls[1176 - 1], ls[1176 - 1]

comment_range(ls, 1120, 1127)
comment_range(ls, 1176, 1176)
comment_range(ls, 1082, 1082)
comment_range(ls, 1006, 1019)
comment_range(ls, 102, 141)
comment_range(ls, 81, 81)
comment_range(ls, 25, 32)
write(p, join(ls))
print("ok B6 Designer")

# ---------------------------------------------------------------- Form: A3
p = os.path.join(DIR, "Form_A3GluePos.cs")
t = read(p)

old = (
    "            LinePosGridBinder.EnsureColumns(dgv_Lines);     // 补齐新增参数列（点胶Z/速度/开胶Y/关胶Y）\r\n"
    "            dgv_Lines.RowCount = _para.DisLineList.Count;   // 10 条点胶线\r\n")
new = (
    "            //===== 2026-12-19 修改：点胶线表格已删除（点胶参数统一在点胶示教里设置），不再绑定表格（旧代码保留在下面注释里）=====\r\n"
    "            //LinePosGridBinder.EnsureColumns(dgv_Lines);     // 补齐新增参数列（点胶Z/速度/开胶Y/关胶Y）\r\n"
    "            //dgv_Lines.RowCount = _para.DisLineList.Count;   // 10 条点胶线\r\n")
assert t.count(old) == 2, t.count(old)
t = t.replace(old, new)

old = (
    "                // 点胶线表格：列补齐 + 一次性绑定（新增参数列见 LinePosGridBinder）\r\n"
    "                LinePosGridBinder.EnsureColumns(dgv_Lines);\r\n"
    "                LinePosGridBinder.Show(dgv_Lines, _para.DisLineList);\r\n")
new = (
    "                //===== 2026-12-19 修改：点胶线表格已删除，不再刷新表格（旧代码保留在下面注释里）=====\r\n"
    "                //// 点胶线表格：列补齐 + 一次性绑定（新增参数列见 LinePosGridBinder）\r\n"
    "                //LinePosGridBinder.EnsureColumns(dgv_Lines);\r\n"
    "                //LinePosGridBinder.Show(dgv_Lines, _para.DisLineList);\r\n")
t = replace_once(t, old, new)

old = (
    "            // 点胶线表格：10 条线 × 全部参数（含点胶Z / 点胶速度 / 开胶Y / 关胶Y）\r\n"
    "            LinePosGridBinder.Collect(dgv_Lines, _para.DisLineList, \"A3涂胶\", RecordGridChange);\r\n")
new = (
    "            //===== 2026-12-19 修改：点胶线表格已删除，不再从表格收集点胶线参数（旧代码保留在下面注释里）=====\r\n"
    "            //// 点胶线表格：10 条线 × 全部参数（含点胶Z / 点胶速度 / 开胶Y / 关胶Y）\r\n"
    "            //LinePosGridBinder.Collect(dgv_Lines, _para.DisLineList, \"A3涂胶\", RecordGridChange);\r\n")
t = replace_once(t, old, new)

# A3 的工位位置示教面板原来在表格右下方 (500,366)，表格删掉后上移到顶部
old = "            _grpTeach.Location = new Point(500, 366);       // 点胶线表格右下方空白区\r\n"
new = ("            //===== 2026-12-19 修改：点胶线表格已删除，示教面板上移到顶部（旧位置 366 注释保留）=====\r\n"
       "            //_grpTeach.Location = new Point(500, 366);       // 点胶线表格右下方空白区\r\n"
       "            _grpTeach.Location = new Point(500, 14);\r\n")
t = replace_once(t, old, new)

write(p, t)
print("ok A3 cs")

# ---------------------------------------------------------------- Form: A6
p = os.path.join(DIR, "Form_A6GreasePos.cs")
t = read(p)

old = (
    "            LinePosGridBinder.EnsureColumns(dgv_Lines);     // 补齐新增参数列（点胶Z/速度/开胶Y/关胶Y）\r\n"
    "            dgv_Lines.RowCount = _para.DisLineList.Count;   // 10 条点胶线\r\n")
new = (
    "            //===== 2026-12-19 修改：点胶线表格已删除（点胶参数统一在点胶示教里设置），不再绑定表格（旧代码保留在下面注释里）=====\r\n"
    "            //LinePosGridBinder.EnsureColumns(dgv_Lines);     // 补齐新增参数列（点胶Z/速度/开胶Y/关胶Y）\r\n"
    "            //dgv_Lines.RowCount = _para.DisLineList.Count;   // 10 条点胶线\r\n")
assert t.count(old) == 2, t.count(old)
t = t.replace(old, new)

old = (
    "                // 点胶线表格：列补齐 + 一次性绑定（新增参数列见 LinePosGridBinder）\r\n"
    "                LinePosGridBinder.EnsureColumns(dgv_Lines);\r\n"
    "                LinePosGridBinder.Show(dgv_Lines, _para.DisLineList);\r\n")
new = (
    "                //===== 2026-12-19 修改：点胶线表格已删除，不再刷新表格（旧代码保留在下面注释里）=====\r\n"
    "                //// 点胶线表格：列补齐 + 一次性绑定（新增参数列见 LinePosGridBinder）\r\n"
    "                //LinePosGridBinder.EnsureColumns(dgv_Lines);\r\n"
    "                //LinePosGridBinder.Show(dgv_Lines, _para.DisLineList);\r\n")
t = replace_once(t, old, new)

old = (
    "            // 点胶线表格：10 条线 × 全部参数（含点胶Z / 点胶速度 / 开胶Y / 关胶Y）\r\n"
    "            LinePosGridBinder.Collect(dgv_Lines, _para.DisLineList, \"A6涂脂\", RecordGridChange);\r\n")
new = (
    "            //===== 2026-12-19 修改：点胶线表格已删除，不再从表格收集点胶线参数（旧代码保留在下面注释里）=====\r\n"
    "            //// 点胶线表格：10 条线 × 全部参数（含点胶Z / 点胶速度 / 开胶Y / 关胶Y）\r\n"
    "            //LinePosGridBinder.Collect(dgv_Lines, _para.DisLineList, \"A6涂脂\", RecordGridChange);\r\n")
t = replace_once(t, old, new)

write(p, t)
print("ok A6 cs")

# ---------------------------------------------------------------- Form: B6
p = os.path.join(DIR, "Form_B6GreasePos.cs")
t = read(p)

old = (
    "            LinePosGridBinder.EnsureColumns(dgv_Lines);     // 补齐新增参数列（点胶Z/速度/开胶Y/关胶Y）\r\n"
    "            dgv_Lines.RowCount = _para.DisLineList.Count;   // 10 条点胶线\r\n")
new = (
    "            //===== 2026-12-19 修改：点胶线表格已删除（点胶参数统一在点胶示教里设置），不再绑定表格（旧代码保留在下面注释里）=====\r\n"
    "            //LinePosGridBinder.EnsureColumns(dgv_Lines);     // 补齐新增参数列（点胶Z/速度/开胶Y/关胶Y）\r\n"
    "            //dgv_Lines.RowCount = _para.DisLineList.Count;   // 10 条点胶线\r\n")
assert t.count(old) == 2, t.count(old)
t = t.replace(old, new)

old = (
    "                // 点胶线表格：列补齐 + 一次性绑定（新增参数列见 LinePosGridBinder）\r\n"
    "                LinePosGridBinder.EnsureColumns(dgv_Lines);\r\n"
    "                LinePosGridBinder.Show(dgv_Lines, _para.DisLineList);\r\n")
new = (
    "                //===== 2026-12-19 修改：点胶线表格已删除，不再刷新表格（旧代码保留在下面注释里）=====\r\n"
    "                //// 点胶线表格：列补齐 + 一次性绑定（新增参数列见 LinePosGridBinder）\r\n"
    "                //LinePosGridBinder.EnsureColumns(dgv_Lines);\r\n"
    "                //LinePosGridBinder.Show(dgv_Lines, _para.DisLineList);\r\n")
t = replace_once(t, old, new)

old = (
    "            // 点胶线表格：10 条线 × 全部参数（含点胶Z / 点胶速度 / 开胶Y / 关胶Y）\r\n"
    "            LinePosGridBinder.Collect(dgv_Lines, _para.DisLineList, \"B6涂脂\", RecordGridChange);\r\n")
new = (
    "            //===== 2026-12-19 修改：点胶线表格已删除，不再从表格收集点胶线参数（旧代码保留在下面注释里）=====\r\n"
    "            //// 点胶线表格：10 条线 × 全部参数（含点胶Z / 点胶速度 / 开胶Y / 关胶Y）\r\n"
    "            //LinePosGridBinder.Collect(dgv_Lines, _para.DisLineList, \"B6涂脂\", RecordGridChange);\r\n")
t = replace_once(t, old, new)

write(p, t)
print("ok B6 cs")
