# -*- coding: utf-8 -*-
"""把 Form_Auto_Signal.Designer.cs 渲染成 1:1 HTML 预览，用来肉眼核对布局。
用法: python preview_signal_1228.py <designer.cs> <out.html> [tab=step|logic]
"""
import io, re, sys, html

SRC = sys.argv[1]
OUT = sys.argv[2]
TAB = sys.argv[3] if len(sys.argv) > 3 else "step"

s = io.open(SRC, encoding="utf-8-sig").read()
typ = {m.group(1): m.group(2).split(".")[-1] for m in re.finditer(r"this\.(\w+) = new ([\w\.]+)\(\);", s)}
loc = {m.group(1): (int(m.group(2)), int(m.group(3))) for m in re.finditer(r"this\.(\w+)\.Location = new System\.Drawing\.Point\((-?\d+), (-?\d+)\)", s)}
size = {m.group(1): (int(m.group(2)), int(m.group(3))) for m in re.finditer(r"this\.(\w+)\.Size = new System\.Drawing\.Size\((\d+), (\d+)\)", s)}
txt = {m.group(1): m.group(2) for m in re.finditer(r'this\.(\w+)\.Text = "((?:[^"\\]|\\.)*)"', s)}
kids = {}
for m in re.finditer(r"this\.(\w+)\.Controls\.Add\(this\.(\w+)\)", s):
    kids.setdefault(m.group(1), []).append(m.group(2))
fonts = {}
for m in re.finditer(r'this\.(\w+)\.Font = new System\.Drawing\.Font\("([^"]*)", ([\d\.]+)F', s):
    fonts[m.group(1)] = (m.group(2), float(m.group(3)))
back = {}
for m in re.finditer(r"this\.(\w+)\.BackColor = System\.Drawing\.Color\.(\w+);", s):
    back[m.group(1)] = m.group(2)

def esc(t):
    return html.escape(t.replace("\\r\\n", "\n"))

def render(name, ox, oy, depth=0):
    if name not in loc:
        return ""
    x, y = loc[name]; w, h = size.get(name, (10, 10))
    t = typ.get(name, "")
    sty = "left:%dpx;top:%dpx;width:%dpx;height:%dpx;" % (ox + x, oy + y, w, h)
    body = ""
    cls = "ctrl " + t
    if t == "GroupBox":
        body = "".join(render(c, 0, 0, depth + 1) for c in kids.get(name, []))
        return '<div class="grp" style="%s"><div class="grptitle">%s</div>%s</div>' % (sty, esc(txt.get(name, "")), body)
    if t in ("TabPage", "Panel"):
        body = "".join(render(c, 0, 0, depth + 1) for c in kids.get(name, []))
        return '<div class="panel" style="%s">%s</div>' % (sty, body)
    if t == "Label":
        f = fonts.get(name, ("微软雅黑", 9.0))
        align = "right" if (name.startswith("lab_") and not name.startswith("lab_Mem") and not name.startswith("lab_APos") and not name.startswith("lab_BPos") and name not in ("lab_Legend", "lab_LogicVarTip")) else "left"
        body = esc(txt.get(name, ""))
        return '<div class="lbl %s" style="%s;font-size:%.1fpx;text-align:%s">%s</div>' % (name, sty, f[1] * 1.05, align, body.replace("\n", "<br>"))
    if t == "TextBox":
        f = fonts.get(name, ("Times New Roman", 9.0))
        return '<div class="tbx" style="%s;font-size:%.1fpx">%s</div>' % (sty, f[1] * 1.05, esc(txt.get(name, "None")))
    if t == "DataGridView":
        return '<div class="dgv" style="%s"></div>' % sty
    return ""

if TAB == "step":
    root = "tabPage_StepMonitor"
    W, H = size.get("panel_Root", (1772, 645))
else:
    root = "tabPage_LogicVar"
    W, H = size.get("panel_LogicVar", (1772, 645))

inner = render(root, 0, 0)
doc = """<!DOCTYPE html><html><head><meta charset="utf-8"><style>
body{margin:0;background:#dfe6f0;font-family:'Microsoft YaHei';}
.viewport{position:relative;width:%dpx;height:%dpx;background:#b0c4de;overflow:hidden;margin:10px;}
.ctrl{position:absolute;box-sizing:border-box;}
.grp{position:absolute;box-sizing:border-box;border:1px solid #6b7c93;background:#fff;border-radius:3px;}
.grptitle{position:absolute;left:8px;top:-9px;background:#fff;padding:0 4px;font-size:11px;font-weight:bold;color:#000;white-space:nowrap;}
.lbl{position:absolute;box-sizing:border-box;color:#000;white-space:pre;font-weight:bold;overflow:hidden;}
.tbx{position:absolute;box-sizing:border-box;border:1px solid #7a7a7a;background:#fff;text-align:center;line-height:1;display:flex;align-items:center;justify-content:center;color:#000;overflow:hidden;}
.panel{position:absolute;box-sizing:border-box;overflow:hidden;}
.dgv{position:absolute;box-sizing:border-box;border:1px solid #333;background:#fafafa;}
</style></head><body>
<div class="viewport">%s</div>
</body></html>""" % (W, H, inner)
io.open(OUT, "w", encoding="utf-8").write(doc)
print("ok", OUT)
