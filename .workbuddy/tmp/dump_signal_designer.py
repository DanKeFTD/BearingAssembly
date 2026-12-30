# -*- coding: utf-8 -*-
"""把 Form_Auto_Signal.Designer.cs 的控件树 dump 出来（只读，不改任何文件）"""
import re, io, sys, collections

P = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine12110800\MainCode\01—FormAutoRun\Form_Auto_Signal.Designer.cs"
src = io.open(P, encoding="utf-8-sig").read()

order = []                 # 声明顺序
typ = {}                   # name -> 类型
prop = collections.defaultdict(dict)
children = collections.defaultdict(list)

for m in re.finditer(r"this\.(\w+)\s*=\s*new\s+([\w\.]+)\s*\(", src):
    n, t = m.group(1), m.group(2)
    if n not in typ:
        order.append(n)
    typ[n] = t.split(".")[-1]

for m in re.finditer(r"this\.(\w+)\.(\w+)\s*=\s*(new\s+System\.Drawing\.Point\(([-\d]+),\s*([-\d]+)\)|new\s+System\.Drawing\.Size\(([-\d]+),\s*([-\d]+)\)|\"([^\"]*)\"|([^;]+));", src):
    n, p, raw = m.group(1), m.group(2), m.group(3)
    if raw.startswith("new System.Drawing.Point"):
        v = "(%s,%s)" % (m.group(4), m.group(5))
    elif raw.startswith("new System.Drawing.Size"):
        v = "%sx%s" % (m.group(6), m.group(7))
    elif raw.startswith('"'):
        v = m.group(8)
    else:
        v = raw.strip()
    prop[n][p] = v

for m in re.finditer(r"this\.(\w+)\.Controls\.Add\(this\.(\w+)\)", src):
    children[m.group(1)].append(m.group(2))

def txt(n):
    t = prop[n].get("Text", "")
    return t.replace("\n", "\\n")

def walk(n, d=0):
    p = prop[n]
    loc = p.get("Location", "")
    size = p.get("Size", "")
    extra = ""
    if typ[n] in ("TextBox", "DataGridView"):
        extra = " Dock=%s" % p.get("Dock", "")
    print("%s%-34s %-14s %-10s %-10s %s%s" % ("  " * d, n, typ[n], loc, size, txt(n)[:60], extra))
    for c in children[n]:
        walk(c, d + 1)

print("==== 控件树 ====")
walk("tabControl_Main")
print()
print("==== 别名/其它 ====")
for n in order:
    if not any(n in children[k] for k in children) and n != "tabControl_Main":
        print("孤立/顶层:", n, typ[n], txt(n)[:40])
