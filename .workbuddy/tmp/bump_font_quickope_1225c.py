# -*- coding: utf-8 -*-
# 2026-12-25 快捷操作页：整体字号放大一号 + 卡片/容器尺寸随之放大（避免文字被裁）
#   分组标题 10.5 -> 12 粗体；卡片标题 9.5 -> 10.5 粗体；说明 8 -> 9；
#   按钮/下拉/数字框/“穴位”/状态行 9 -> 10.5；页签选中字 9 -> 10.5
#   卡片 332x118 -> 332x132（Tray 卡 425x118 -> 425x132），按钮 28 -> 32 高，
#   flowPhoto 136 -> 146，flowWait 272 -> 292，分组标题/状态行随之挪位。
import os, re, shutil

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1225"
DS = os.path.join(ROOT, "MainCode", "03—FormStation", "Control_QuickOpe.Designer.cs")
BAK = os.path.join(ROOT, ".workbuddy", "tmp", "bak_quickope_1225c")
os.makedirs(BAK, exist_ok=True)
if not os.path.exists(os.path.join(BAK, "Control_QuickOpe.Designer.cs")):
    shutil.copy2(DS, BAK)

raw = open(DS, "rb").read()
assert raw[:3] == b"\xef\xbb\xbf", "BOM missing"
txt = raw[3:].decode("utf-8")
assert "\r\n" in txt and txt.count("\n") == txt.count("\r\n"), "CRLF broken"
lines = txt.split("\r\n")

RE_TITLE = re.compile(r"^lbl([LR])(Photo\d|Wait\d|TrayPhoto)T$")
RE_DESC = re.compile(r"^lbl([LR])(Photo\d|Wait\d|TrayPhoto)D$")
RE_PANEL = re.compile(r"^p([LR])(Photo\d|Wait\d|TrayPhoto)$")
RE_BTN = re.compile(r"^btn([LR])(Photo\d|Wait\d|TrayPhoto)$")

current = None
pending = 0          # 0=不在注释头里, 1=刚看到 "//", 2=刚看到 "// name"
cand = None
changes = []
errors = []

def sub_once(name, line, old, new):
    if old not in line:
        errors.append("%s: 未找到 %r in %r" % (name, old, line.strip()))
        return line
    changes.append((name, line.strip()))
    return line.replace(old, new, 1)

for idx, line in enumerate(lines):
    st = line.strip()
    # --- 跟踪 "// / // name / // " 三段块头 ---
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
    if pending == 1 and not re.match(r"^//\s*$", st):
        pending = 0
    elif pending == 2 and not re.match(r"^//\s*$", st):
        pending = 0
        cand = None

    nm = current
    if not nm:
        continue

    # ---------------- 分组标题 ----------------
    if nm in ("lblGroupPhotoLeft", "lblGroupPhotoRight"):
        if ".Font =" in line:
            line = sub_once(nm, line, "10.5F", "12F")
        elif ".Location =" in line and "Point(22, 14)" in line:
            line = sub_once(nm, line, "Point(22, 14)", "Point(22, 12)")
        elif ".Size =" in line and "Size(790, 25)" in line:
            line = sub_once(nm, line, "Size(790, 25)", "Size(790, 29)")
    elif nm in ("lblGroupWaitLeft", "lblGroupWaitRight"):
        if ".Font =" in line:
            line = sub_once(nm, line, "10.5F", "12F")
        elif ".Location =" in line and "Point(22, 184)" in line:
            line = sub_once(nm, line, "Point(22, 184)", "Point(22, 196)")
        elif ".Size =" in line and "Size(462, 25)" in line:
            line = sub_once(nm, line, "Size(462, 25)", "Size(462, 29)")

    # ---------------- 卡片标题 ----------------
    elif RE_TITLE.match(nm):
        if ".Font =" in line:
            line = sub_once(nm, line, "9.5F", "10.5F")
        elif ".Location =" in line and "Point(10, 6)" in line:
            line = sub_once(nm, line, "Point(10, 6)", "Point(10, 7)")
        elif ".Size =" in line:
            if "Size(310, 21)" in line:
                line = sub_once(nm, line, "Size(310, 21)", "Size(310, 24)")
            elif "Size(379, 21)" in line:
                line = sub_once(nm, line, "Size(379, 21)", "Size(405, 24)")

    # ---------------- 卡片说明 ----------------
    elif RE_DESC.match(nm):
        if ".Font =" in line:
            line = sub_once(nm, line, '"微软雅黑", 8F', '"微软雅黑", 9F')
        elif ".Location =" in line and "Point(10, 28)" in line:
            line = sub_once(nm, line, "Point(10, 28)", "Point(10, 32)")
        elif ".Size =" in line:
            if "Size(310, 18)" in line:
                w = "405" if "TrayPhoto" in nm else "310"
                line = sub_once(nm, line, "Size(310, 18)", "Size(%s, 21)" % w)

    # ---------------- 卡片容器 ----------------
    elif RE_PANEL.match(nm):
        if ".Size =" in line:
            if "Size(332, 118)" in line:
                line = sub_once(nm, line, "Size(332, 118)", "Size(332, 132)")
            elif "Size(425, 118)" in line:
                line = sub_once(nm, line, "Size(425, 118)", "Size(425, 132)")

    # ---------------- 卡片按钮 ----------------
    elif RE_BTN.match(nm):
        if ".Font =" in line:
            line = sub_once(nm, line, '"微软雅黑", 9F', '"微软雅黑", 10.5F')
        elif ".Location =" in line and "Point(10, 84)" in line:
            line = sub_once(nm, line, "Point(10, 84)", "Point(10, 94)")
        elif ".Size =" in line and "Size(310, 28)" in line:
            line = sub_once(nm, line, "Size(310, 28)", "Size(310, 32)")

    # ---------------- Tray 下拉 ----------------
    elif nm in ("cmbLTray", "cmbRTray"):
        if ".Font =" in line:
            line = sub_once(nm, line, '"微软雅黑", 9F', '"微软雅黑", 10.5F')
        elif ".Location =" in line and "Point(10, 52)" in line:
            line = sub_once(nm, line, "Point(10, 52)", "Point(10, 58)")
        elif ".Size =" in line and "Size(196, 28)" in line:
            line = sub_once(nm, line, "Size(196, 28)", "Size(230, 30)")

    # ---------------- “穴位”标签 ----------------
    elif nm in ("lblLTrayCell", "lblRTrayCell"):
        if ".Font =" in line:
            line = sub_once(nm, line, '"微软雅黑", 9F', '"微软雅黑", 10.5F')
        elif ".Location =" in line and "Point(212, 56)" in line:
            line = sub_once(nm, line, "Point(212, 56)", "Point(246, 62)")
        elif ".Size =" in line and "Size(39, 20)" in line:
            line = sub_once(nm, line, "Size(39, 20)", "Size(46, 22)")

    # ---------------- 穴位数字框 ----------------
    elif nm in ("numLTray", "numRTray"):
        if ".Font =" in line:
            line = sub_once(nm, line, '"微软雅黑", 9F', '"微软雅黑", 10.5F')
        elif ".Location =" in line and "Point(250, 51)" in line:
            line = sub_once(nm, line, "Point(250, 51)", "Point(294, 58)")
        elif ".Size =" in line and "Size(66, 27)" in line:
            line = sub_once(nm, line, "Size(66, 27)", "Size(72, 30)")

    # ---------------- 状态行 ----------------
    elif nm in ("lblStatusLeft", "lblStatusRight"):
        if ".Font =" in line:
            line = sub_once(nm, line, '"微软雅黑", 9F', '"微软雅黑", 10.5F')
        elif ".Size =" in line and "Size(1702, 22)" in line:
            line = sub_once(nm, line, "Size(1702, 22)", "Size(1702, 27)")

    # ---------------- Flow 容器 ----------------
    elif nm in ("flowPhotoLeft", "flowPhotoRight"):
        if ".Location =" in line and "Point(20, 40)" in line:
            line = sub_once(nm, line, "Point(20, 40)", "Point(20, 44)")
        elif ".Size =" in line and "Size(1700, 136)" in line:
            line = sub_once(nm, line, "Size(1700, 136)", "Size(1700, 146)")
    elif nm in ("flowWaitLeft", "flowWaitRight"):
        if ".Location =" in line and "Point(20, 212)" in line:
            line = sub_once(nm, line, "Point(20, 212)", "Point(20, 228)")
        elif ".Size =" in line and "Size(1700, 272)" in line:
            line = sub_once(nm, line, "Size(1700, 272)", "Size(1700, 292)")

    # ---------------- 内层页签字体 ----------------
    elif nm == "tabControl_Quick":
        if "SelectedTabFont" in line:
            line = sub_once(nm, line, 'new System.Drawing.Font("宋体", 9F', 'new System.Drawing.Font("宋体", 10.5F')

    lines[idx] = line

if errors:
    print("ERRORS:")
    for e in errors:
        print("  ", e)
    raise SystemExit(1)

out = "\r\n".join(lines)
open(DS, "wb").write(b"\xef\xbb\xbf" + out.encode("utf-8"))
print("changed lines:", len(changes))
left = re.findall(r"Microsoft YaHei|微软雅黑\", (8F|9F|9\.5F)", out)
from collections import Counter
print("剩余字体档位:", Counter(re.findall(r'new System\.Drawing\.Font\("([^"]+)", ([\d\.]+F)', out)))
print("lines:", len(lines))
