# -*- coding: utf-8 -*-
"""用纯 Python 画 BMP 线框图，肉眼核对 Form_Auto_Signal 的布局（不改工程文件）"""
import io, re, struct

SRC = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine12110800\MainCode\01—FormAutoRun\Form_Auto_Signal.Designer.cs"
OUT = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine12110800\.workbuddy\tmp\layout_preview.bmp"

s = io.open(SRC, encoding="utf-8-sig").read()
loc, size, txt, typ = {}, {}, {}, {}
for m in re.finditer(r"this\.(\w+)\.Location = new System\.Drawing\.Point\((\d+), (\d+)\)", s):
    loc[m.group(1)] = (int(m.group(2)), int(m.group(3)))
for m in re.finditer(r"this\.(\w+)\.Size = new System\.Drawing\.Size\((\d+), (\d+)\)", s):
    size[m.group(1)] = (int(m.group(2)), int(m.group(3)))
for m in re.finditer(r'this\.(\w+)\.Text = "([^"]*)"', s):
    txt[m.group(1)] = m.group(2)
for m in re.finditer(r"this\.(\w+) = new (System\.Windows\.Forms\.\w+|System\.Windows\.Forms\.DataGridViewTextBoxColumn)", s):
    typ[m.group(1)] = m.group(2).split(".")[-1]

kids = {}
for m in re.finditer(r"this\.(\w+)\.Controls\.Add\(this\.(\w+)\)", s):
    kids.setdefault(m.group(1), []).append(m.group(2))

W, H = 1800, 1060
SC = 1
px = bytearray(b"\xff" * (W * 3) * H)

def setpx(x, y, c):
    if 0 <= x < W and 0 <= y < H:
        i = ((H - 1 - y) * W + x) * 3
        px[i] = c[2]; px[i + 1] = c[1]; px[i + 2] = c[0]

def rect(x, y, w, h, color, fill=False):
    if fill:
        for yy in range(y, y + h):
            for xx in range(x, x + w):
                setpx(xx, yy, color)
    else:
        for xx in range(x, x + w):
            setpx(xx, y, color); setpx(xx, y + h - 1, color)
        for yy in range(y, y + h):
            setpx(x, yy, color); setpx(x + w - 1, yy, color)

def render(name, ox, oy):
    if name not in loc or name not in size:
        return
    x, y = loc[name]
    w, h = size[name]
    t = typ.get(name, "")
    X, Y = ox + x * SC, oy + y * SC
    if t == "GroupBox":
        rect(X, Y, w, h, (0, 0, 0), fill=True)
        rect(X + 2, Y + 2, w - 4, h - 4, (255, 255, 255), fill=True)
        rect(X, Y, w, h, (60, 60, 90))
        rect(X + 6, Y, min(w - 12, 8 + len(txt.get(name, "")) * 11), 18, (215, 225, 245), fill=True)
        for c in kids.get(name, []):
            render(c, X, Y)
    elif t == "Panel":
        rect(X, Y, w, h, (176, 196, 222), fill=True)
        rect(X, Y, w, h, (120, 140, 170))
        for c in kids.get(name, []):
            render(c, X, Y)
    elif t == "Label":
        rect(X, Y, w, h, (225, 225, 225), fill=True)
        rect(X, Y, w, h, (150, 150, 150))
    elif t == "TextBox":
        rect(X, Y, w, h, (255, 255, 255), fill=True)
        rect(X, Y, w, h, (90, 90, 90))
    elif t == "DataGridView":
        rect(X, Y, w, h, (245, 245, 245), fill=True)
        rect(X, Y, w, h, (0, 0, 0))
        for i in range(1, 6):
            setpx(X + 1, Y + i * h // 6, (160, 160, 160))

render("panel_Root", 12, 40)
render("panel_LogicVar", 12, 40 + 700)

out = io.BytesIO()
row_bytes = W * 3
pad = (4 - row_bytes % 4) % 4
data_size = (row_bytes + pad) * H
out.write(b"BM")
out.write(struct.pack("<IHHI", 54 + data_size, 0, 0, 54))
out.write(struct.pack("<IiiHHIIiiII", 40, W, H, 1, 24, 0, data_size, 2835, 2835, 0, 0))
for y in range(H):
    out.write(bytes(px[y * row_bytes:(y + 1) * row_bytes]))
    out.write(b"\x00" * pad)
io.open(OUT, "wb").write(out.getvalue())
print("ok", OUT)
