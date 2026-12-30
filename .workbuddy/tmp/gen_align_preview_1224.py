# -*- coding: utf-8 -*-
"""把 Form_NeedleAlignPara.Designer.cs 的坐标 1:1 还原成 HTML，用于目视核对版面（不是交付物）。"""
import io
import re

DES = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1224\MainCode\03—FormStation\NeedlePara\Form_NeedleAlignPara.Designer.cs"
OUT = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1224\.workbuddy\tmp\preview_align_1224.html"

des = io.open(DES, encoding="utf-8-sig").read()

names = [n for n in dict.fromkeys(re.findall(r"this\.(\w+) = new ", des))
         if n not in ("AutoScaleDimensions", "ClientSize", "components")]
kind = {}
for m in re.finditer(r"this\.(\w+) = new ([\w\.]+)\(\);", des):
    kind[m.group(1)] = m.group(2).split(".")[-1]

info = {}
for n in names:
    loc = re.search(r"this\.%s\.Location = new System\.Drawing\.Point\((-?\d+), (-?\d+)\);" % n, des)
    siz = re.search(r"this\.%s\.Size = new System\.Drawing\.Size\((\d+), (\d+)\);" % n, des)
    if not loc or not siz:
        continue
    tx = re.search(r'this\.%s\.Text = "((?:[^"\\]|\\.)*)";' % n, des)
    text = tx.group(1) if tx else ""
    text = text.replace("\\r\\n", "\n").replace('\\"', '"')
    back = re.search(r"this\.%s\.BackColor = System\.Drawing\.Color\.FromArgb\((\d+), (\d+), (\d+)\);" % n, des)
    fore = re.search(r"this\.%s\.ForeColor = System\.Drawing\.Color\.(FromArgb\((\d+), (\d+), (\d+)\)|White|Black|DimGray);" % n, des)
    align = re.search(r"this\.%s\.TextAlign = System\.Drawing\.ContentAlignment\.(\w+);" % n, des)
    font = re.search(r'this\.%s\.Font = new System\.Drawing\.Font\("([^"]+)", ([\d\.]+)F(?:, System\.Drawing\.FontStyle\.(\w+))?\);' % n, des)
    border = re.search(r"this\.%s\.BorderStyle = System\.Windows\.Forms\.BorderStyle\.(\w+);" % n, des)
    info[n] = dict(
        x=int(loc.group(1)), y=int(loc.group(2)), w=int(siz.group(1)), h=int(siz.group(2)),
        text=text, back=back, fore=fore, align=align.group(1) if align else "MiddleLeft",
        fsize=float(font.group(2)) if font else 9.0,
        bold=(font.group(3) == "Bold") if font and font.group(3) else False,
        border=border.group(1) if border else None,
    )

parent = {}
for m in re.finditer(r"this\.(\w+)\.Controls\.Add\(this\.(\w+)\);", des):
    cont, child = m.group(1), m.group(2)
    parent[child] = None if cont == "this" else cont

children = {}
for n, p in parent.items():
    if p is not None:
        children.setdefault(p, []).append(n)


def col(m, which):
    if not m:
        return None
    if which == "back":
        return "rgb(%s,%s,%s)" % (m.group(1), m.group(2), m.group(3))
    if m.group(1) == "FromArgb":
        return "rgb(%s,%s,%s)" % (m.group(2), m.group(3), m.group(4))
    return {"White": "#fff", "Black": "#000", "DimGray": "#696969"}.get(m.group(1), "#202020")


def esc(s):
    return s.replace("&", "&amp;").replace("<", "&lt;").replace(">", "&gt;").replace('"', "&quot;").replace("\n", "<br>")


def block(n, ox, oy):
    d = info[n]
    k = kind.get(n, "Control")
    st = [
        "position:absolute", "left:%dpx" % (ox + d["x"]), "top:%dpx" % (oy + d["y"]),
        "width:%dpx" % d["w"], "height:%dpx" % d["h"], "box-sizing:border-box",
        "font-family:'Microsoft YaHei',sans-serif", "font-size:%gpt" % d["fsize"],
        "overflow:hidden",
    ]
    if d["bold"]:
        st.append("font-weight:bold")
    fg = col(d["fore"], "fore") or "#202020"
    txt = esc(d["text"])
    if k == "GroupBox":
        st += ["border:1px solid #a0a0a0", "background:#fff", "border-radius:3px"]
        html = ('<div style="position:absolute;left:8px;top:-2px;background:#fff;padding:0 4px;'
                'font-weight:bold;font-size:12px;color:#202020">%s</div>' % txt)
    elif k == "Panel":
        st += ["border:1px solid #a0a0a0", "background:#fff"]
        html = ""
    elif k == "Button":
        bg = col(d["back"], "back") or "#f0f0f0"
        fgc = "#fff" if d["fore"] and d["fore"].group(1) == "White" else "#202020"
        st += ["background:%s" % bg, "color:%s" % fgc, "border:1px solid #8a8a8a",
               "border-radius:3px", "text-align:center", "line-height:%dpx" % (d["h"] - 2),
               "font-weight:" + ("bold" if d["bold"] else "normal")]
        html = txt
    elif k == "CheckBox":
        st += ["line-height:%dpx" % d["h"], "color:#202020", "padding-left:14px"]
        html = ('<span style="position:absolute;left:0;top:4px;width:11px;height:11px;'
                'border:1px solid #666;background:#fff;display:inline-block"></span>' + txt)
    elif k == "Label":
        if d["back"]:
            st.append("background:%s" % col(d["back"], "back"))
        st.append("color:%s" % fg)
        if d["border"]:
            st.append("border:1px solid #9a9a9a")
        if d["align"] == "MiddleCenter":
            st += ["text-align:center", "line-height:1.35", "display:flex",
                   "align-items:center", "justify-content:center"]
            html = '<span style="white-space:pre-wrap">%s</span>' % txt
        else:
            st += ["line-height:1.45", "white-space:pre-wrap"]
            html = txt
    elif k in ("DoubleInput", "IntegerInput"):
        st += ["background:#fff", "border:1px solid #bbb", "text-align:center",
               "line-height:%dpx" % (d["h"] - 2), "color:#000"]
        val = re.search(r"this\.%s\.Value = ([\d\.]+)D?;" % n, des)
        html = val.group(1) if val else ""
    else:
        html = txt
    if k == "Label" and d["align"] == "MiddleCenter":
        style = ";".join(st)
    else:
        style = ";".join(st)
    out = ['<div style="%s">%s' % (style, html)]
    for c in children.get(n, []):
        out.append(block(c, d["x"], d["y"]))
    out.append("</div>")
    return "".join(out)


parts = [block(n, 0, 0) for n in names if parent.get(n) is None]
html = """<!doctype html><html><head><meta charset="utf-8"><style>
body{margin:0;background:#dddddd}
#frame{position:relative;width:1514px;height:686px;background:rgb(243,248,253);font-family:'Microsoft YaHei',sans-serif}
</style></head><body><div id="frame">%s</div></body></html>""" % "".join(parts)
io.open(OUT, "w", encoding="utf-8").write(html)
print("html bytes:", len(html))
