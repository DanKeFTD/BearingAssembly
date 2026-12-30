# -*- coding: utf-8 -*-
# 2026-12-28 从 Control_QuickOpe.Designer.cs 解析出控件属性，渲染一张左右工位两页的 HTML 预览图
import re, os, html

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1228"
DS = os.path.join(ROOT, "MainCode", "03—FormStation", "Control_QuickOpe.Designer.cs")
OUT = os.path.join(ROOT, ".workbuddy", "tmp", "preview_quickope_1228.html")

t = open(DS, "rb").read()[3:].decode("utf-8")

prop = {}
for m in re.finditer(r"this\.(\w+)\.(\w+(?:\.\w+)*) = ([^;]+);", t):
    name, key, val = m.group(1), m.group(2), m.group(3).strip()
    prop.setdefault(name, {})[key] = val


def parse_pt(s):
    m = re.search(r"new System\.Drawing\.Point\((-?\d+), (-?\d+)\)", s)
    return (int(m.group(1)), int(m.group(2))) if m else (0, 0)


def parse_size(s):
    m = re.search(r"new System\.Drawing\.Size\((\d+), (\d+)\)", s)
    return (int(m.group(1)), int(m.group(2))) if m else (0, 0)


def parse_pad(s):
    m = re.search(r"Padding\((-?\d+), (-?\d+), (-?\d+), (-?\d+)\)", s)
    return tuple(map(int, m.groups())) if m else (0, 0, 0, 0)


def parse_rgb(s):
    if s.startswith("System.Drawing.Color.Transparent"):
        return None
    nums = re.findall(r"\(byte\)\((\d+)\)", s)
    if len(nums) >= 3:
        return "rgb(%s,%s,%s)" % (nums[0], nums[1], nums[2])
    return None


def parse_font(s):
    m = re.search(r'new System\.Drawing\.Font\("([^"]+)", ([\d\.]+)F(?:, System\.Drawing\.FontStyle\.(\w+))?\)', s)
    if not m:
        return None
    size = float(m.group(2))
    return dict(name=m.group(1), size=size, bold=(m.group(3) == "Bold"))


def parse_str(s):
    s = s.strip()
    if s.startswith('"') and s.endswith('"'):
        return s[1:-1].replace('\\"', '"')
    return s


def parse_items(name):
    m = re.search(r"this\.%s\.Items\.AddRange\(new object\[\] \{(.*?)\}\);" % name, t, re.S)
    if not m:
        return []
    return re.findall(r'"([^"]*)"', m.group(1))


def children(parent):
    return re.findall(r"this\.%s\.Controls\.Add\(this\.(\w+)\);" % parent, t)


def style_of(name, extra=""):
    p = prop.get(name, {})
    st = []
    if "BackColor" in p and parse_rgb(p["BackColor"]):
        st.append("background:%s" % parse_rgb(p["BackColor"]))
    if "ForeColor" in p and parse_rgb(p["ForeColor"]):
        st.append("color:%s" % parse_rgb(p["ForeColor"]))
    if "Font" in p and parse_font(p["Font"]):
        f = parse_font(p["Font"])
        st.append("font-family:'Microsoft YaHei','微软雅黑',sans-serif;font-size:%.2fpx;font-weight:%s" % (
            f["size"] * 96 / 72.0, "700" if f["bold"] else "400"))
    return ";".join(st) + ";" + extra


def render_control(name, ox=0, oy=0, container_bg=None):
    p = prop.get(name, {})
    if name in ("tabControl_Quick",):
        return ""
    loc = parse_pt(p.get("Location", ""))
    size = parse_size(p.get("Size", ""))
    x, y = loc[0] + ox, loc[1] + oy
    if name.startswith("flow"):
        # FlowLayoutPanel：模拟换行
        W, H = size
        out = ['<div style="position:absolute;left:%dpx;top:%dpx;width:%dpx;height:%dpx;%soverflow:hidden;">' % (x, y, W, H, style_of(name))]
        cx = cy = 0
        rowh = 0
        for kid in children(name):
            kp = prop[kid]
            ks = parse_size(kp["Size"])
            km = parse_pad(kp.get("Margin", ""))
            cw = ks[0] + km[1] + km[3]
            ch = ks[1] + km[0] + km[2]
            if cx + cw > W and cx > 0:
                cx = 0
                cy += rowh
                rowh = 0
            out.append(render_control(kid, cx + km[3], cy + km[0], style_of(name)))
            cx += cw
            rowh = max(rowh, ch)
        out.append("</div>")
        return "\n".join(out)
    if name.startswith("p") and children(name):
        out = ['<div style="position:absolute;left:%dpx;top:%dpx;width:%dpx;height:%dpx;box-sizing:border-box;border:1px solid #b9c4cf;%s">' % (
            x, y, size[0], size[1], style_of(name))]
        for kid in children(name):
            out.append(render_control(kid, 0, 0))
        out.append("</div>")
        return "\n".join(out)
    if name.startswith("lbl") and name.endswith("TrayCell"):
        txt = html.escape(parse_str(p.get("Text", "")))
        return '<div style="position:absolute;left:%dpx;top:%dpx;width:%dpx;height:%dpx;white-space:nowrap;%s">%s</div>' % (
            x, y, size[0], size[1], style_of(name), txt)
    if name.startswith("lbl") and name.endswith("T"):
        # card title/desc labels
        txt = html.escape(parse_str(p.get("Text", "")))
        return '<div style="position:absolute;left:%dpx;top:%dpx;width:%dpx;height:%dpx;overflow:hidden;white-space:nowrap;text-overflow:ellipsis;%s">%s</div>' % (
            x, y, size[0], size[1], style_of(name), txt)
    if name.startswith("lbl") and name.endswith("D"):
        txt = html.escape(parse_str(p.get("Text", "")))
        return '<div style="position:absolute;left:%dpx;top:%dpx;width:%dpx;height:%dpx;overflow:hidden;white-space:nowrap;text-overflow:ellipsis;%s">%s</div>' % (
            x, y, size[0], size[1], style_of(name), txt)
    if name.startswith("btn"):
        txt = html.escape(parse_str(p.get("Text", "")))
        border = parse_rgb(p.get("FlatAppearance.BorderColor", "")) or "#888"
        bg = parse_rgb(p.get("BackColor", "")) or "#ddd"
        return ('<div style="position:absolute;left:%dpx;top:%dpx;width:%dpx;height:%dpx;box-sizing:border-box;border:1px solid %s;'
                'background:%s;display:flex;align-items:center;justify-content:center;cursor:pointer;'
                "font-family:'Microsoft YaHei','微软雅黑',sans-serif;font-size:14px;color:#1e1e1e;\">%s</div>") % (
            x, y, size[0], size[1], border, bg, txt)
    if name.startswith("cmb"):
        items = parse_items(name)
        txt = html.escape(items[0] if items else "")
        return ('<div style="position:absolute;left:%dpx;top:%dpx;width:%dpx;height:%dpx;box-sizing:border-box;border:1px solid #a0a0a0;'
                "background:#fff;display:flex;align-items:center;padding-left:4px;overflow:hidden;white-space:nowrap;"
                "font-family:'Microsoft YaHei','微软雅黑',sans-serif;font-size:12px;color:#000;\">%s"
                '<span style="margin-left:auto;padding-right:4px;color:#666;">▾</span></div>') % (x, y, size[0], size[1], txt)
    if name.startswith("num"):
        return ('<div style="position:absolute;left:%dpx;top:%dpx;width:%dpx;height:%dpx;box-sizing:border-box;border:1px solid #a0a0a0;'
                "background:#fff;display:flex;align-items:center;justify-content:center;"
                "font-family:'Microsoft YaHei','微软雅黑',sans-serif;font-size:12.6px;color:#000;\">1</div>") % (x, y, size[0], size[1])
    if name.startswith("lbl"):
        # 组标题 / 说明 / 状态
        txt = html.escape(parse_str(p.get("Text", "")))
        anchor = p.get("Anchor", "")
        if "Bottom" in anchor:
            return '<div style="position:absolute;left:%dpx;top:%dpx;width:%dpx;height:%dpx;white-space:nowrap;%s">%s</div>' % (
                x, y, size[0], size[1], style_of(name), txt)
        return '<div style="position:absolute;left:%dpx;top:%dpx;min-width:%dpx;height:%dpx;white-space:nowrap;%s">%s</div>' % (
            x, y, size[0] if "AutoSize" not in p else 0, size[1], style_of(name), txt)
    return ""


pages_html = []
for side, tabname in (("Left", "tabPage_QuickLeft"), ("Right", "tabPage_QuickRight")):
    p = prop[tabname]
    b1 = parse_rgb(p.get("Style.BackColor1.Color", "")) or "#eef4fb"
    b2 = parse_rgb(p.get("Style.BackColor2.Color", "")) or "#eef4fb"
    body = []
    for kid in children(tabname):
        body.append(render_control(kid))
    title = parse_str(prop["tabItem_Quick" + side]["Text"])
    pages_html.append("""
<div class="tabwrap">
  <div class="tabtitle">%s</div>
  <div class="page" style="background:linear-gradient(%s,%s);">%s</div>
</div>""" % (html.escape(title), b1, b2, "\n".join(body)))

HTML = """<!DOCTYPE html>
<html lang="zh-CN"><head><meta charset="utf-8"><title>快捷操作页改造预览 2026-12-28</title>
<style>
body{margin:0;padding:16px 20px 30px;background:#e9edf2;font-family:'Microsoft YaHei','微软雅黑',sans-serif;}
h1{font-size:18px;margin:6px 0 14px;color:#223;}
p.note{font-size:12.5px;color:#556;margin:0 0 14px;line-height:1.6;}
.tabwrap{margin-bottom:22px;}
.tabtitle{display:inline-block;padding:6px 14px;border:1px solid #9fb4c8;border-bottom:none;background:#d6e3f1;font-weight:700;font-size:14px;color:#1a3454;}
.tabwrap:nth-of-type(2) .tabtitle{background:#f2e2cd;border-color:#c9ad8b;color:#56360c;}
.page{position:relative;width:1753px;height:662px;border:1px solid #9fb4c8;overflow:hidden;}
</style></head><body>
<h1>快捷操作页 · 2026-12-28 补齐各工位相机拍照位（1:1 尺寸预览）</h1>
<p class="note">A 页：上料吸嘴/Tray（原有 4 张）+ A3 涂脂检测上相机、A4 供料复检/装后检测、A5 组装上/下相机、A6 涂脂上相机（新增 6 张）；B 页：下料吸嘴/Tray（原有 4 张）+ B4 供料复检/引导/装后检测、B5 组装上/下相机、B6 涂胶上相机（新增 6 张）。每侧 10 张拍照卡 2 行 × 5 列，等待位 2 行，整页不滚动。</p>
%s
</body></html>""" % "".join(pages_html)

open(OUT, "w", encoding="utf-8").write(HTML)
print("written", OUT)
