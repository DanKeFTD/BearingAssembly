# -*- coding: utf-8 -*-
import io, re
from collections import Counter

def rd(p):
    raw = io.open(p, "rb").read()
    return raw.decode("utf-8-sig").replace("\r\n", "\n"), raw

def strip_code(t):
    t = re.sub(r'//[^\n]*', '', t)
    t = re.sub(r'"(?:\\.|[^"\\])*"', '""', t)
    t = re.sub(r"'(?:\\.|[^'\\])*'", "''", t)
    return t

problems = []
base = "MainCode/03—FormStation/MovePara/FormABStationPara/"
for cs, d in [("Form_A1FeedPos.cs", "Form_A1FeedPos.Designer.cs"), ("Form_B1FeedPos.cs", "Form_B1FeedPos.Designer.cs")]:
    ct, rawc = rd(base + cs)
    dt, rawd = rd(base + d)
    for nm, raw in [(cs, rawc), (d, rawd)]:
        if not raw.startswith(b"\xef\xbb\xbf"): problems.append(nm + " 缺 BOM")
        if raw.count(b"\r\n") != raw.count(b"\n"): problems.append(nm + " 换行不统一")

    sc, sd = strip_code(ct), strip_code(dt)
    for nm, s in [(cs, sc), (d, sd)]:
        if s.count("{") != s.count("}") or s.count("(") != s.count(")"):
            problems.append("%s 括号不配平 %s %s" % (nm, s.count("{") - s.count("}"), s.count("(") - s.count(")")))

    decl = set(re.findall(r'^        private [^;]+ (\w+);', dt, re.M))
    # 事件处理器存在性
    handlers = set(re.findall(r'new System\.EventHandler\(this\.(\w+)\)', sd))
    miss = sorted(h for h in handlers if not re.search(r'\b' + re.escape(h) + r'\s*\(', sc))
    if miss: problems.append("%s 事件处理器未实现: %s" % (d, miss))

    # cs 中提到的设计器控件（排除方法调用：名字后面不是 ( ）
    refs = set(re.findall(r'\b((?:din|lbl|bt|btn|tableLayout|toolTip|tbl)[A-Za-z0-9_\u4e00-\u9fff]+)\b(?!\s*\()', sc))
    refs = {r for r in refs if not r.endswith("_Click")}
    miss2 = sorted(r for r in refs if r not in decl)
    if miss2: problems.append("%s 引用了设计器未声明控件: %s" % (cs, miss2))

    print("%s: 声明控件 %d 个, 事件处理器 %d 个, cs 引用控件 %d 个" % (cs, len(decl), len(handlers), len(refs)))

for f in ["Form_SiloParAll.Designer.cs", "Form_SiloParAll.cs"]:
    t, raw = rd("MainCode/03—FormStation/MovePara/FormSiloPara/" + f)
    if not raw.startswith(b"\xef\xbb\xbf"): problems.append(f + " 缺 BOM")
    if raw.count(b"\r\n") != raw.count(b"\n"): problems.append(f + " 换行不统一")
    s = strip_code(t)
    if s.count("{") != s.count("}") or s.count("(") != s.count(")"):
        problems.append(f + " 括号不配平")

print()
print("PROBLEMS:" if problems else "ALL OK")
for p in problems: print(" -", p)
