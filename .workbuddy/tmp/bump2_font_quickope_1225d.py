# -*- coding: utf-8 -*-
# 2026-12-25 第二轮：快捷操作页字号再放大一级 + 分组标题（group）同步放大一级，几何随之调整
#   分组标题 12 -> 14 粗体；卡片标题 10.5 -> 12 粗体；说明 9 -> 10.5；
#   按钮/下拉/数字框/“穴位”/状态行 10.5 -> 12；内层页签选中字 宋体 10.5 -> 12 粗体
#   卡片 332x132 -> 332x152（Tray 425x152）；按钮 (10,94) 310x32 -> (10,108) 310x36；
#   标题 (10,7) 310/405x24 -> x28；说明 (10,32) 310/405x21 -> (10,37) x25；
#   Tray 行：cmb (10,68) 240x33、穴位标签 (258,74) 42x24、数字框 (304,68) 80x33；
#   flowPhoto (20,48) 1700x170、flowWait (20,262) 1700x336；分组标题 y 10 / 224；状态行 (22,630) 1702x30
import os, re, shutil

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1225"
DS = os.path.join(ROOT, "MainCode", "03—FormStation", "Control_QuickOpe.Designer.cs")
BAK = os.path.join(ROOT, ".workbuddy", "tmp", "bak_quickope_1225d")
os.makedirs(BAK, exist_ok=True)
if not os.path.exists(os.path.join(BAK, "Control_QuickOpe.Designer.cs")):
    shutil.copy2(DS, BAK)

raw = open(DS, "rb").read()
assert raw[:3] == b"\xef\xbb\xbf", "BOM missing"
txt = raw[3:].decode("utf-8")
assert txt.count("\n") == txt.count("\r\n"), "CRLF broken"
lines = txt.split("\r\n")

RE_TITLE = re.compile(r"^lbl([LR])(Photo\d|Wait\d|TrayPhoto)T$")
RE_DESC = re.compile(r"^lbl([LR])(Photo\d|Wait\d|TrayPhoto)D$")
RE_PANEL = re.compile(r"^p([LR])(Photo\d|Wait\d|TrayPhoto)$")
RE_BTN = re.compile(r"^btn([LR])(Photo\d|Wait\d|TrayPhoto)$")
RE_GRP_PHOTO = re.compile(r"^lblGroupPhoto(Left|Right)$")
RE_GRP_WAIT = re.compile(r"^lblGroupWait(Left|Right)$")
RE_STATUS = re.compile(r"^lblStatus(Left|Right)$")
RE_FLOW_PHOTO = re.compile(r"^flowPhoto(Left|Right)$")
RE_FLOW_WAIT = re.compile(r"^flowWait(Left|Right)$")

current = None
pending = 0
cand = None
done = []
errors = []

def sub_once(name, line, old, new):
    if old not in line:
        errors.append("%s: 未找到 %r in %r" % (name, old, line.strip()))
        return line
    done.append(name)
    return line.replace(old, new, 1)

for idx, line in enumerate(lines):
    st = line.strip()
    if re.match(r"^//\s*$", st):
        if pending == 2:
            current = cand
            pending = 0
            cand = None
        else:
            pending = 1
        continue
    m = re.match(r"^//\s+(\w+)\s*$", st)
    if m and pending == 1:
        cand = m.group(1)
        pending = 2
        continue
    if pending and not re.match(r"^//\s*$", st):
        pending = 0
        cand = None

    nm = current
    if not nm:
        continue

    # ---- 分组标题 ----
    if RE_GRP_PHOTO.match(nm):
        if ".Font =" in line:
            line = sub_once(nm, line, "12F", "14F")
        elif ".Location =" in line and "Point(22, 12)" in line:
            line = sub_once(nm, line, "Point(22, 12)", "Point(22, 10)")
        elif ".Size =" in line and "Size(790, 29)" in line:
            line = sub_once(nm, line, "Size(790, 29)", "Size(790, 34)")
    elif RE_GRP_WAIT.match(nm):
        if ".Font =" in line:
            line = sub_once(nm, line, "12F", "14F")
        elif ".Location =" in line and "Point(22, 200)" in line:
            line = sub_once(nm, line, "Point(22, 200)", "Point(22, 224)")
        elif ".Size =" in line and "Size(462, 29)" in line:
            line = sub_once(nm, line, "Size(462, 29)", "Size(462, 34)")
    # ---- 卡片标题 ----
    elif RE_TITLE.match(nm):
        is_tray = "TrayPhoto" in nm
        if ".Font =" in line:
            line = sub_once(nm, line, "10.5F", "12F")
        elif ".Size =" in line:
            if "Size(405, 24)" in line:
                line = sub_once(nm, line, "Size(405, 24)", "Size(405, 28)")
            elif "Size(310, 24)" in line:
                if is_tray:
                    line = sub_once(nm, line, "Size(310, 24)", "Size(405, 28)")
                else:
                    line = sub_once(nm, line, "Size(310, 24)", "Size(310, 28)")
    # ---- 卡片说明 ----
    elif RE_DESC.match(nm):
        if ".Font =" in line:
            line = sub_once(nm, line, '"微软雅黑", 9F', '"微软雅黑", 10.5F')
        elif ".Location =" in line and "Point(10, 32)" in line:
            line = sub_once(nm, line, "Point(10, 32)", "Point(10, 37)")
        elif ".Size =" in line:
            if "Size(405, 21)" in line:
                line = sub_once(nm, line, "Size(405, 21)", "Size(405, 25)")
            elif "Size(310, 21)" in line:
                line = sub_once(nm, line, "Size(310, 21)", "Size(310, 25)")
    # ---- 卡片容器 ----
    elif RE_PANEL.match(nm):
        if ".Size =" in line:
            if "Size(332, 132)" in line:
                line = sub_once(nm, line, "Size(332, 132)", "Size(332, 152)")
            elif "Size(425, 132)" in line:
                line = sub_once(nm, line, "Size(425, 132)", "Size(425, 152)")
    # ---- 卡片按钮 ----
    elif RE_BTN.match(nm):
        if ".Font =" in line:
            line = sub_once(nm, line, "10.5F", "12F")
        elif ".Location =" in line and "Point(10, 94)" in line:
            line = sub_once(nm, line, "Point(10, 94)", "Point(10, 108)")
        elif ".Size =" in line and "Size(310, 32)" in line:
            line = sub_once(nm, line, "Size(310, 32)", "Size(310, 36)")
    # ---- Tray 下拉 ----
    elif nm in ("cmbLTray", "cmbRTray"):
        if ".Font =" in line:
            line = sub_once(nm, line, "10.5F", "12F")
        elif ".Location =" in line and "Point(10, 58)" in line:
            line = sub_once(nm, line, "Point(10, 58)", "Point(10, 68)")
        elif ".Size =" in line and "Size(230, 30)" in line:
            line = sub_once(nm, line, "Size(230, 30)", "Size(240, 33)")
    # ---- “穴位”标签 ----
    elif nm in ("lblLTrayCell", "lblRTrayCell"):
        if ".Font =" in line:
            line = sub_once(nm, line, "10.5F", "12F")
        elif ".Location =" in line and "Point(246, 62)" in line:
            line = sub_once(nm, line, "Point(246, 62)", "Point(258, 74)")
        elif ".Size =" in line and "Size(46, 22)" in line:
            line = sub_once(nm, line, "Size(46, 22)", "Size(42, 24)")
    # ---- 穴位数字框 ----
    elif nm in ("numLTray", "numRTray"):
        if ".Font =" in line:
            line = sub_once(nm, line, "10.5F", "12F")
        elif ".Location =" in line and "Point(294, 58)" in line:
            line = sub_once(nm, line, "Point(294, 58)", "Point(304, 68)")
        elif ".Size =" in line and "Size(72, 30)" in line:
            line = sub_once(nm, line, "Size(72, 30)", "Size(80, 33)")
    # ---- 状态行 ----
    elif RE_STATUS.match(nm):
        if ".Font =" in line:
            line = sub_once(nm, line, "10.5F", "12F")
        elif ".Location =" in line and "Point(22, 633)" in line:
            line = sub_once(nm, line, "Point(22, 633)", "Point(22, 630)")
        elif ".Size =" in line and "Size(1702, 27)" in line:
            line = sub_once(nm, line, "Size(1702, 27)", "Size(1702, 30)")
    # ---- Flow 容器 ----
    elif RE_FLOW_PHOTO.match(nm):
        if ".Location =" in line and "Point(20, 44)" in line:
            line = sub_once(nm, line, "Point(20, 44)", "Point(20, 48)")
        elif ".Size =" in line and "Size(1700, 150)" in line:
            line = sub_once(nm, line, "Size(1700, 150)", "Size(1700, 170)")
    elif RE_FLOW_WAIT.match(nm):
        if ".Location =" in line and "Point(20, 232)" in line:
            line = sub_once(nm, line, "Point(20, 232)", "Point(20, 262)")
        elif ".Size =" in line and "Size(1700, 296)" in line:
            line = sub_once(nm, line, "Size(1700, 296)", "Size(1700, 336)")
    # ---- 内层页签字体 ----
    elif nm == "tabControl_Quick":
        if "SelectedTabFont" in line:
            line = sub_once(nm, line, 'new System.Drawing.Font("宋体", 10.5F', 'new System.Drawing.Font("宋体", 12F')

    lines[idx] = line

if errors:
    print("ERRORS:")
    for e in errors:
        print("  ", e)
    raise SystemExit(1)

out = "\r\n".join(lines)
open(DS, "wb").write(b"\xef\xbb\xbf" + out.encode("utf-8"))
print("changed properties:", len(done))
from collections import Counter
print("字体档位:", Counter(re.findall(r'new System\.Drawing\.Font\("([^"]+)", ([\d\.]+F)', out)))
