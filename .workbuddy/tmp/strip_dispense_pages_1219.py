# -*- coding: utf-8 -*-
"""
2026-12-19 删除 Form_DispensePara 的 A3 / A6 / B6 三个工位页（只留“坐标系测试”页）。
做法：旧代码不删，按项目约定整段注释保留（// + 原行）。
  1) Form_DispensePara.Designer.cs：把属于 _A3 / _A6 / _B6 三个页签的语句（按 ';' 整条语句）注释掉，
     含控件声明/创建/属性/事件绑定/SuspendLayout/EndInit/ResumeLayout，以及 tabControl 里对三页的 Add。
  2) DispensePage.cs：整个文件逐行加 // 注释保留。
文件保持 UTF-8(BOM) + CRLF。
"""
import re, shutil, os

BASE = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1219删除点胶流程"
DIR = os.path.join(BASE, "MainCode", "03—FormStation", "DispensePara")
TMP = os.path.join(BASE, ".workbuddy", "tmp")

MARK_D = "//===== 2026-12-19 修改：删除 A3/A6/B6 三个工位点胶参数测试页，只保留“坐标系测试”页；以下旧控件声明/创建/属性/事件绑定/布局语句全部注释保留 ====="

removed_re = re.compile(r'\b(?:tabPage_DispenseA3|tabPage_DispenseA6|tabPage_DispenseB6)\b|_(?:A3|A6|B6)\b')


def backup(path):
    b = os.path.join(TMP, os.path.basename(path) + ".bak_20261219")
    if not os.path.exists(b):
        shutil.copy2(path, b)
    return b


# ---------- 1) Designer ----------
dp = os.path.join(DIR, "Form_DispensePara.Designer.cs")
backup(dp)
raw = open(dp, "rb").read()
bom = raw.startswith(b"\xef\xbb\xbf")
text = raw.decode("utf-8-sig")
nl = "\r\n" if "\r\n" in text else "\n"
text = text.replace("\r\n", "\n")
n = len(text)

removed_lines = set()
i = 0
line_no = 1
stmt_start_line = None
paren = bracket = brace = 0
state = "normal"

def set_start(idx_line):
    global stmt_start_line
    if stmt_start_line is None:
        stmt_start_line = idx_line

while i < n:
    ch = text[i]
    if state == "normal":
        if ch == "\n":
            line_no += 1
            i += 1
            continue
        # 预处理指令行：整行跳过并重置语句起点
        if ch == "#" and (i == 0 or text[i - 1] == "\n"):
            stmt_start_line = None
            j = text.find("\n", i)
            i = n if j < 0 else j
            continue
        if ch == "/" and i + 1 < n and text[i + 1] == "/":
            state = "linecomment"; i += 2; continue
        if ch == "/" and i + 1 < n and text[i + 1] == "*":
            state = "blockcomment"; i += 2; continue
        if ch == '"':
            state = "string"; i += 1; continue
        if ch == "@" and i + 1 < n and text[i + 1] == '"':
            state = "vstring"; i += 2; continue
        if ch == "'":
            state = "char"; i += 1; continue
        if ch in " \t\r":
            i += 1; continue
        # 代码字符
        set_start(line_no)
        if ch == "(":
            paren += 1
        elif ch == ")":
            paren -= 1
        elif ch == "[":
            bracket += 1
        elif ch == "]":
            bracket -= 1
        elif ch == "{":
            if paren == 0 and bracket == 0:
                # 方法体/块起始：之前累积的是方法头不是语句，重置
                brace += 1
                stmt_start_line = None
            i += 1; continue
        elif ch == "}":
            if paren == 0 and bracket == 0:
                brace = max(0, brace - 1)
                if brace == 0:
                    stmt_start_line = None
            i += 1; continue
        elif ch == ";":
            s = stmt_start_line if stmt_start_line is not None else line_no
            stmt = text[text.rfind("\n", 0, i) + 1: i + 1]
            # 取整条语句原文（从语句起始行到当前行）判断
            full = "\n".join(text.split("\n")[s - 1: line_no])
            if removed_re.search(full):
                for ln in range(s, line_no + 1):
                    removed_lines.add(ln)
            stmt_start_line = None
            i += 1; continue
        i += 1; continue
    elif state == "linecomment":
        if ch == "\n":
            line_no += 1
            state = "normal"
        i += 1; continue
    elif state == "blockcomment":
        if ch == "\n":
            line_no += 1
        if ch == "*" and i + 1 < n and text[i + 1] == "/":
            state = "normal"; i += 2; continue
        i += 1; continue
    elif state == "string":
        if ch == "\\":
            i += 2; continue
        if ch == '"':
            state = "normal"
        i += 1; continue
    elif state == "vstring":
        if ch == '"':
            if i + 1 < n and text[i + 1] == '"':
                i += 2; continue
            state = "normal"
        if ch == "\n":
            line_no += 1
        i += 1; continue
    elif state == "char":
        if ch == "\\":
            i += 2; continue
        if ch == "'":
            state = "normal"
        i += 1; continue

lines = text.split("\n")
out = []
marker_done = False
for idx, line in enumerate(lines, start=1):
    if idx in removed_lines:
        if not marker_done:
            out.append("            " + MARK_D)
            marker_done = True
        stripped = line.lstrip(" \t")
        indent = line[: len(line) - len(stripped)]
        out.append(indent + "//" + stripped if stripped.strip() != "" else line + "//")
    else:
        out.append(line)

new_text = "\n".join(out).replace("\n", nl)
with open(dp, "wb") as f:
    if bom:
        f.write(b"\xef\xbb\xbf")
    f.write(new_text.encode("utf-8"))
print("Designer removed lines:", len(removed_lines))
print("Designer removed line list head:", sorted(removed_lines)[:10], "...")

# ---------- 2) DispensePage.cs 整文件注释保留 ----------
pg = os.path.join(DIR, "DispensePage.cs")
backup(pg)
raw2 = open(pg, "rb").read()
bom2 = raw2.startswith(b"\xef\xbb\xbf")
t2 = raw2.decode("utf-8-sig")
nl2 = "\r\n" if "\r\n" in t2 else "\n"
t2n = t2.replace("\r\n", "\n")
assert "*/" not in t2n
ls = t2n.split("\n")
out2 = ["//===== 2026-12-19 修改：A3/A6/B6 三个工位页已从 Form_DispensePara 删除（只留“坐标系测试”页），本文件整文件注释保留，不再参与编译 ====="]
for ln in ls:
    if ln.strip() == "":
        out2.append("")
    else:
        out2.append("//" + ln)
new2 = "\n".join(out2).replace("\n", nl2)
with open(pg, "wb") as f:
    if bom2:
        f.write(b"\xef\xbb\xbf")
    f.write(new2.encode("utf-8"))
print("DispensePage.cs commented lines:", len(ls))
