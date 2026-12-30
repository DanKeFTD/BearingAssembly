# -*- coding: utf-8 -*-
import io, re, html

base = "MainCode/03—FormStation/MovePara/FormABStationPara/"

def parse(fn):
    t = io.open(base + fn, encoding="utf-8-sig").read().replace("\r\n", "\n")
    decl = re.findall(r'this\.(\w+) = new ([\w\.]+)\(', t)
    typ = {n: ty for n, ty in decl}
    props = {}
    for m in re.finditer(r'this\.(\w+)\.(Location|Size|Text|ColumnCount|RowCount|BackColor|CellBorderStyle|Dock) = ([^;]+);', t):
        props.setdefault(m.group(1), {})[m.group(2)] = m.group(3).strip()
    cols = {}
    for m in re.finditer(r'this\.(\w+)\.ColumnStyles\.Add\(new System\.Windows\.Forms\.ColumnStyle\(System\.Windows\.Forms\.SizeType\.Absolute, ([\d.]+)F\)\);', t):
        cols.setdefault(m.group(1), []).append(float(m.group(2)))
    rows = {}
    for m in re.finditer(r'this\.(\w+)\.RowStyles\.Add\(new System\.Windows\.Forms\.RowStyle\(System\.Windows\.Forms\.SizeType\.Absolute, ([\d.]+)F\)\);', t):
        rows.setdefault(m.group(1), []).append(float(m.group(2)))
    adds = {}
    for m in re.finditer(r'this\.(\w+)\.Controls\.Add\(this\.(\w+), (\d+), (\d+)\);', t):
        adds.setdefault(m.group(1), []).append((m.group(2), int(m.group(3)), int(m.group(4))))
    tops = re.findall(r'^            this\.Controls\.Add\(this\.(\w+)\);', t, re.M)
    return t, typ, props, cols, rows, adds, tops

def rect(p):
    loc = p.get("Location", "")
    size = p.get("Size", "")
    m = re.search(r'Point\((-?\d+), (-?\d+)\)', loc); s = re.search(r'Size\((\d+), (\d+)\)', size)
    if not m or not s: return 0,0,40,18
    return int(m.group(1)), int(m.group(2)), int(s.group(1)), int(s.group(2))

def render(fn, title):
    t, typ, props, cols, rows, adds, tops = parse(fn)
    out = ['<div class="form"><div class="fname">%s <span>1446×614</span></div>' % title]
    for n in tops:
        x, y, w, h = rect(props.get(n, {}))
        if n == "pnl_GroupTag":
            out.append('<div class="grp" style="left:%dpx;top:%dpx;width:%dpx;height:6px"></div>' % (x, y, w))
            continue
        if n in adds:
            out.append('<div class="tbl" style="left:%dpx;top:%dpx;width:%dpx;height:%dpx">' % (x, y, w, h))
            cw, rh = cols.get(n, []), rows.get(n, [])
            if not cw:
                cw = [int(float(w)) / max(1, int(float(props.get(n, {}).get("ColumnCount", 1))))] * int(float(props.get(n, {}).get("ColumnCount", 1)))
            if not rh:
                rh = [26, 26, 26]
            cw = [int(float(v)) for v in cw]
            rh = [int(float(v)) for v in rh]
            out.append('<table>')
            for r in range(len(rh)):
                out.append('<tr>')
                for c in range(len(cw)):
                    cell = [a for a in adds[n] if a[1] == c and a[2] == r]
                    txt, cls = "", "c"
                    if cell:
                        ctl = cell[0][0]
                        txt = html.escape(props.get(ctl, {}).get("Text", "").strip('"'))
                        ty = typ.get(ctl, "")
                        cls = "lbl" if "Label" in ty else ("btn" if "Button" in ty else "din")
                    out.append('<td class="%s" style="padding:1px;width:%dpx"><div style="height:%dpx;line-height:%dpx;font-size:11px" class="%s">%s</div></td>'
                               % (cls, cw[c], rh[r] - 2, rh[r] - 2, cls, txt))
                out.append('</tr>')
            out.append('</table></div>')
        else:
            lab = n
            if n == "panel1": lab = "panel1 双头气缸操作"
            elif n == "panel2": lab = "panel2 轴操作台"
            elif n == "tabControl_Cyl": lab = "tabControl_Cyl 气缸页"
            elif n == "btn_SavePara": lab = "保存"
            elif "Note" in n:
                lab = props[n].get("Text", "").strip('"')
            out.append('<div class="%s" style="left:%dpx;top:%dpx;width:%dpx;height:%dpx">%s</div>'
                       % ("note" if "Note" in n else ("btn" if n == "btn_SavePara" else "box"), x, y, w, h, html.escape(lab)))
    out.append('</div>')
    return "\n".join(out)

css = """
body{margin:0;background:#e9edf2;font-family:'Microsoft YaHei',sans-serif}
h2{font-size:15px;margin:14px 8px 6px;color:#123}
.form{position:relative;width:1446px;height:614px;background:LightSlateGray;margin:0 0 16px 8px;border:1px solid #888}
.fname{position:absolute;left:6px;top:-20px;font-size:12px;color:#333}
.fname span{color:#888}
.grp{position:absolute;background:#2f6fb0}
.tbl{position:absolute;background:#d3d3d3;border:1px solid #999;overflow:hidden}
.tbl table{border-collapse:collapse;width:100%;table-layout:fixed}
.tbl td{border:1px solid #c8c8c8;text-align:center;vertical-align:middle}
.tbl .lbl{color:#123;background:transparent}
.tbl .din{background:#b9cfe4;border:1px solid #8aa;color:#234}
.tbl .btn{background:#e6e6e6;border:1px solid #999;color:#123}
.box{position:absolute;background:#5d7a96;border:1px dashed #345;color:#fff;font-size:12px;display:flex;align-items:center;justify-content:center;text-align:center}
.note{position:absolute;color:#7a2828;font-size:11px;line-height:1.3;overflow:hidden}
.form > .btn{position:absolute;background:#e6e6e6;border:1px solid #666;font-size:13px;text-align:center;line-height:40px}
"""
h = "<!DOCTYPE html><meta charset='utf-8'><style>%s</style><h2>布局预览（2026-12-29：A1 / B1 后 3 张表为从「取放料Z参数」页搬来的）</h2>" % css
h += render("Form_A1FeedPos.Designer.cs", "Form_A1FeedPos · A1 上料工位参数")
h += render("Form_B1FeedPos.Designer.cs", "Form_B1FeedPos · B1 上料工位参数")
io.open(r"output/preview_A1B1_取放料参数布局_20261229.html", "w", encoding="utf-8").write(h)
print("written")
