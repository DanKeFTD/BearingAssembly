# -*- coding: utf-8 -*-
"""改后静态校验 Form_Auto_Signal.cs（2026-12-28）"""
import io, os, re, sys

ROOT = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1228"
CS = os.path.join(ROOT, "MainCode", "01—FormAutoRun", "Form_Auto_Signal.cs")
DS = os.path.join(ROOT, "MainCode", "01—FormAutoRun", "Form_Auto_Signal.Designer.cs")

raw = open(CS, "rb").read()
dsraw = open(DS, "rb").read()
print("CS BOM:", raw[:3] == b"\xef\xbb\xbf", "CRLF:", raw.count(b"\r\n"), "LF-only:", raw.count(b"\n") - raw.count(b"\r\n"))
print("DS BOM:", dsraw[:3] == b"\xef\xbb\xbf", "CRLF:", dsraw.count(b"\r\n"), "LF-only:", dsraw.count(b"\n") - dsraw.count(b"\r\n"))
cs = raw.decode("utf-8-sig")
ds = dsraw.decode("utf-8-sig")

# 1 括号配平（剔除字符串/字符/注释）
def strip_code(s):
    s = re.sub(r"//[^\n]*", "", s)
    s = re.sub(r"/\*.*?\*/", "", s, flags=re.S)
    s = re.sub(r'"(?:\\.|[^"\\])*"', '""', s)
    s = re.sub(r"'(?:\\.|[^'\\])*'", "''", s)
    return s
for name, s in (("CS", cs), ("DS", ds)):
    t = strip_code(s)
    print(name, "braces", t.count("{"), t.count("}"), "parens", t.count("("), t.count(")"))

# 2 设计器控件字段
fields = set(re.findall(r"private\s+(?:System\.Windows\.Forms\.)?[\w\.]+(?:\[\])?\s+(\w+);", ds))
print("DS fields:", len(fields))

# 3 cs 里引用 this.xxx / 直接 use 的控件名（限定已知控件前缀）
prefixes = ("tbx_", "lab_", "dgv_", "grp_")
used_cs = set()
for m in re.finditer(r"\b((?:tbx_|lab_|dgv_|grp_)\w+)\b", cs):
    used_cs.add(m.group(1))
missing = sorted(n for n in used_cs if n not in fields)
print("CS 引用控件数:", len(used_cs), "在设计器缺失:", missing)

# 4 设计器控件未在 cs 引用（仅提示）
unused = sorted(n for n in fields if n.startswith(prefixes) and n not in used_cs)
print("DS 中未被 cs 提及的控件数:", len(unused), unused[:20])

# 5 AddB/AddN 计数与 tag 连续性
tags = sorted(set(int(x) for x in re.findall(r'lab_Mem_\w+\.Tag\s*=\s*"(\d+)"', cs)))
print("Tag 个数:", len(tags), "min/max:", (tags[:1], tags[-1:]))
lst = re.findall(r"_memItems\.Add\(new\s+MemItem\s*\{([^}]*)\}", cs)
print("_memItems.Add 条数:", len(lst))

# 6 lab_Mem_* 是否都在设计器
mem_labs = sorted(set(re.findall(r"\b(lab_Mem_\w+)\b", cs)))
print("lab_Mem_* 引用:", len(mem_labs))
# 模板文件里可能有模板 lab_Mem_Template，检查
print("missing mem labs:", [n for n in mem_labs if n not in fields])

# 7 方法定义清单
methods = re.findall(r"^\s*(?:private|public|protected|internal)\s+(?:static\s+)?(?:void|string|bool|int)\s+(\w+)\s*\(", cs, flags=re.M)
print("方法:", methods)

# 8 新增方法调用点
for mn in ("SetMachineFlags", "SetAlignStep", "SetCleanStep"):
    print(mn, "定义:", cs.count("void " + mn + "("), "调用:", len(re.findall(r"\b" + mn + r"\(", cs)))

# 9 注释标记
print("修改标记行数:", len(re.findall(r"2026-12-28\s*修改", cs)), "| 修改前原文标记:", len(re.findall(r"修改前原文", cs)))
