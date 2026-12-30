# -*- coding: utf-8 -*-
"""对账：Memory 字段 / MainProcess 步骤变量 在代码里的真实使用情况 vs 页面上的控件"""
import re, io, os, collections

ROOT = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine12110800\MainCode"

def sources():
    for dp, dns, fns in os.walk(ROOT):
        dns[:] = [d for d in dns if d not in (".workbuddy", "obj", "bin", "backup")]
        for f in fns:
            if f.endswith(".cs"):
                yield os.path.join(dp, f)

files = list(sources())
texts = {}
for f in files:
    try:
        texts[f] = io.open(f, encoding="utf-8-sig", errors="ignore").read()
    except Exception:
        pass

MEM_PATH = os.path.join(ROOT, "07—GlobalVariable", "Signal_Memory.cs")
mem_src = texts[MEM_PATH]

# ---- 1) Memory 字段声明 ----
mem_fields = []
for m in re.finditer(r"public\s+static\s+(?:\w+\[\]|\w+)\s+(\w+)\s*(?:=|;)", mem_src):
    n = m.group(1)
    if n in ("HomeResetLogicalMemory", "ChckATipStatueOK"):
        continue
    if n not in mem_fields:
        mem_fields.append(n)

print("==== 1) Memory 字段（%d 个）在代码中的引用次数（排除 Signal_Memory.cs 自身）====" % len(mem_fields))
for n in mem_fields:
    cnt = 0
    where = set()
    for f, s in texts.items():
        if f == MEM_PATH:
            continue
        c = len(re.findall(r"\bMemory\.%s\b" % n, s))
        if c:
            cnt += c
            where.add(os.path.basename(f))
    flag = "  <== 无引用" if cnt == 0 else ""
    print("%-28s %4d  %s%s" % (n, cnt, ",".join(sorted(where))[:70], flag))

# ---- 2) MainProcess 步骤变量 ----
STEP_PATH = os.path.join(ROOT, "08—MainLogicMotion", "AutoRunProcess", "MainProcess.Step.AutoRun.cs")
step_src = texts[STEP_PATH]
steps = []
for m in re.finditer(r"public\s+static\s+(\w+(?:\[\])?)\s+(g_\w+)\s*=", step_src):
    steps.append((m.group(2), m.group(1)))
for m in re.finditer(r"public\s+static\s+(\w+(?:\[\])?)\s+(g_\w+)\s*;", step_src):
    if m.group(2) not in [s[0] for s in steps]:
        steps.append((m.group(2), m.group(1)))

print()
print("==== 2) MainProcess 步骤变量（%d 个）赋值/使用统计 ====" % len(steps))
for n, t in steps:
    writes = 0
    reads = 0
    where = set()
    for f, s in texts.items():
        pat = re.escape(n)
        w = len(re.findall(r"(?<![\w.])%s\s*(?:\[[^\]]*\])?\s*=\s*[^=]" % pat, s))
        r = len(re.findall(r"(?<![\w.])%s\b" % pat, s))
        writes += w
        reads += r
        if r:
            where.add(os.path.basename(f))
    flag = ""
    if writes == 0:
        flag = "  <== 从未被赋值（死变量）"
    print("%-32s %-26s 读%3d 写%3d %s%s" % (n, t, reads, writes, ",".join(sorted(where))[:56], flag))
