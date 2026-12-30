# -*- coding: utf-8 -*-
"""
2026-12-19 删除 A6/B6 工位位置页里多余的『点胶Z』输入项（lbl_Header_DispenseZ / din_DispenseZ）。
按项目约定：旧代码一律用 // 注释保留，并在每块改动前加修改标记，不直接删除。
"""
import io
import os

BASE = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1219删除点胶流程/MainCode/03—FormStation/MovePara/FormABStationPara"

MARK_8 = "        //===== 2026-12-19 修改：点胶Z 已统一在点胶示教里设置，删除 A6/B6 工位页里多余的『点胶Z』输入项（旧代码保留在下面注释里）====="
MARK_12 = "            //===== 2026-12-19 修改：点胶Z 已统一在点胶示教里设置，删除 A6/B6 工位页里多余的『点胶Z』输入项（旧代码保留在下面注释里）====="
MARK_16 = "                //===== 2026-12-19 修改：点胶Z 已统一在点胶示教里设置，删除 A6/B6 工位页里多余的『点胶Z』输入项（旧代码保留在下面注释里）====="
MARK_4 = "    //===== 2026-12-19 修改：点胶Z 已统一在点胶示教里设置，删除 A6/B6 工位页里多余的『点胶Z』输入项（旧代码保留在下面注释里）====="


def is_gap_only(lines, a, b):
    """a..b 索引之间是否只有空行/纯 '//' 注释分隔行"""
    for k in range(a, b + 1):
        t = lines[k].strip()
        if t == "" or t == "//":
            continue
        return False
    return True


def process_designer(fn):
    path = os.path.join(BASE, fn)
    raw = io.open(path, "r", encoding="utf-8-sig", newline="").read()
    lines = raw.split("\r\n")
    out = []
    last_emit = -10  # 上次注释/插标记所在“逻辑位置”（用原始行号近似）

    def target(stripped):
        if stripped.startswith("//"):
            return False  # 已注释的不重复处理
        keys = [
            "this.lbl_Header_DispenseZ = new ",
            "this.din_DispenseZ = new ",
            "((System.ComponentModel.ISupportInitialize)(this.din_DispenseZ)).BeginInit();",
            "((System.ComponentModel.ISupportInitialize)(this.din_DispenseZ)).EndInit();",
            "this.lbl_Header_DispenseZ.",
            "this.din_DispenseZ.",
            "this.tbl_G3.Controls.Add(this.lbl_Header_DispenseZ",
            "this.tbl_G3.Controls.Add(this.din_DispenseZ",
            "private DevComponents.DotNetBar.LabelX lbl_Header_DispenseZ;",
            "private DevComponents.Editors.DoubleInput din_DispenseZ;",
        ]
        return any(stripped.startswith(k) for k in keys)

    for i, line in enumerate(lines):
        stripped = line.strip()
        if target(stripped):
            # 需要插标记？
            if i - last_emit > 1:
                gap_only = is_gap_only(lines, last_emit + 1, i - 1) if last_emit >= 0 else False
                if not gap_only:
                    mark = MARK_8 if stripped.startswith("private ") else MARK_12
                    out.append(mark)
            out.append("//" + line)
            last_emit = i
        else:
            out.append(line)

    s = "\r\n".join(out)
    io.open(path, "w", encoding="utf-8-sig", newline="").write(s)
    return len(lines), len(out)


def process_form(fn, form_tag):
    path = os.path.join(BASE, fn)
    raw = io.open(path, "r", encoding="utf-8-sig", newline="").read()
    lines = raw.split("\r\n")
    out = []
    last_emit = -10
    in_click_method = False

    for i, line in enumerate(lines):
        stripped = line.strip()
        hit = False

        if stripped.startswith("///   点胶Z(DispenseZ)"):
            hit = True
        elif stripped == "din_DispenseZ.Value = _para.DispenseZ;":
            hit = True
        elif stripped.startswith('RecordParamChange("' + form_tag + '组装涂脂工位—点胶Z"'):
            hit = True
        elif stripped == "val => _para.DispenseZ = val);":
            hit = True
        elif stripped.startswith("private void lbl_Header_DispenseZ_Click("):
            hit = True
            in_click_method = True
        elif in_click_method:
            hit = True
            if stripped == "}":
                in_click_method = False

        if hit:
            if i - last_emit > 1:
                gap_only = is_gap_only(lines, last_emit + 1, i - 1) if last_emit >= 0 else False
                if not gap_only:
                    indent = len(line) - len(line.lstrip(" "))
                    if indent <= 4:
                        mark = MARK_4
                    elif indent <= 12:
                        mark = MARK_12
                    else:
                        mark = MARK_16
                    out.append(mark)
            out.append("//" + line)
            last_emit = i
        else:
            out.append(line)

    s = "\r\n".join(out)
    io.open(path, "w", encoding="utf-8-sig", newline="").write(s)
    return len(lines), len(out)


for fn in ["Form_A6GreasePos.Designer.cs", "Form_B6GreasePos.Designer.cs"]:
    a, b = process_designer(fn)
    print("designer", fn, a, "->", b)
for fn, tag in [("Form_A6GreasePos.cs", "A6"), ("Form_B6GreasePos.cs", "B6")]:
    a, b = process_form(fn, tag)
    print("form", fn, a, "->", b)
