# -*- coding: utf-8 -*-
"""把 Form_PickPutPara 的 6 张表（左3→A1 窗体，右3→B1 窗体）搬进 A1/B1 工位参数窗体设计器。
数据仍走 PickPutPara.ini（APickPutPara/BPickPutPara），只搬 UI。
"""
import io, os, re

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1229"
SRC = ROOT + "/MainCode/03—FormStation/MovePara/FormPickPutPar/Form_PickPutPara.Designer.cs"
A_D = ROOT + "/MainCode/03—FormStation/MovePara/FormABStationPara/Form_A1FeedPos.Designer.cs"
B_D = ROOT + "/MainCode/03—FormStation/MovePara/FormABStationPara/Form_B1FeedPos.Designer.cs"

src = io.open(SRC, encoding="utf-8-sig").read()
lines = src.split("\n")

HDR_RE = re.compile(r'^            //\s+(\S+)$')
headers = []
for i in range(len(lines) - 3):
    if lines[i].strip() == "//" and lines[i + 2].strip() == "//" and HDR_RE.match(lines[i + 1]) \
            and not lines[i + 3].strip().startswith("//"):
        headers.append((i, HDR_RE.match(lines[i + 1]).group(1)))

blocks = {}
for k, (i, name) in enumerate(headers):
    end = headers[k + 1][0] if k + 1 < len(headers) else len(lines)
    blocks[name] = "\n".join(lines[i:end]).rstrip("\n")

new_stmt = {}
for l in lines:
    m = re.match(r'^            this\.(\S+) = new (.*)$', l)
    if m:
        new_stmt[m.group(1)] = l

field_decl = {}
for l in lines:
    m = re.match(r'^        private (.+) (\S+);$', l)
    if m:
        field_decl[m.group(2)] = l

def children(container):
    blk = blocks[container]
    return re.findall(r'this\.' + re.escape(container) + r'\.Controls\.Add\(this\.([^,]+),', blk)

A_CONTS = ["tableLayoutPanelA", "tableLayoutPanelFeedPhoto", "tableLayoutPanelFeedScan"]
B_CONTS = ["tableLayoutPanelB", "tableLayoutPanelUnFeedPhoto", "tableLayoutPanelUnFeedScan"]

RENAME = {"labelX1": "lblFeedPhotoTitle", "labelX2": "lblFeedPhotoData", "labelX3": "lblFeedPhotoGet"}

def collect(conts, note, extra):
    names = list(conts) + [note] + list(extra)
    for c in conts:
        for ch in children(c):
            if ch not in names:
                names.append(ch)
    # 按源文件出现顺序排序，保证输出顺序稳定
    def line_of(n):
        for k, (i, nm) in enumerate(headers):
            if nm == n: return i
        for i, l in enumerate(lines):
            if re.match(r'^            this\.%s = new ' % re.escape(n), l):
                return i
        return 10 ** 9
    names = sorted(set(names), key=line_of)
    missing = [n for n in names if n not in new_stmt or n not in field_decl]
    if missing:
        raise RuntimeError("缺少定义: %s" % missing)
    return names

names_A = collect(A_CONTS, "lblFeedPhotoNote", ["toolTip1"])
names_B = collect(B_CONTS, "lblUnFeedPhotoNote", ["toolTip1"])

def rn(text):
    for k, v in RENAME.items():
        text = re.sub(r'\b%s\b' % k, v, text)
    return text

# 需要覆盖 Location 的控件
LOC_A = {
    "tableLayoutPanelA": (6, 196),
    "tableLayoutPanelFeedPhoto": (6, 280),
    "tableLayoutPanelFeedScan": (6, 362),
    "lblFeedPhotoNote": (722, 296),
}
LOC_B = {
    "tableLayoutPanelB": (6, 368),
    "tableLayoutPanelUnFeedPhoto": (6, 450),
    "tableLayoutPanelUnFeedScan": (6, 532),
    "lblUnFeedPhotoNote": (723, 473),
}

def set_location(block, name, newname, xy):
    pat = re.compile(r'(this\.' + re.escape(newname) + r'\.Location = new System\.Drawing\.Point\()(\d+), (\d+)(\);)')
    new, n = pat.subn(lambda m: m.group(1) + str(xy[0]) + ", " + str(xy[1]) + m.group(4), block)
    if n != 1:
        raise RuntimeError("Location 替换失败: %s (%d)" % (name, n))
    return new

def build(names, locs):
    """返回 (new_lines, suspend_lines, add_lines, block_lines, resume_lines, field_lines)"""
    new_lines, susp_lines, add_lines, blk_lines, res_lines, fld_lines = [], [], [], [], [], []
    for n in names:
        nn = RENAME.get(n, n)
        new_lines.append(rn(new_stmt[n]))
        fld_lines.append(rn(field_decl[n]))
        if n in blocks:
            blk = rn(blocks[n])
            if n in locs:
                blk = set_location(blk, n, nn, locs[n])
            blk_lines.append(blk)
        if n in A_CONTS + B_CONTS:
            add_lines.append("            this.Controls.Add(this.%s);" % nn)
            susp_lines.append("            this.%s.SuspendLayout();" % nn)
            res_lines.append("            this.%s.ResumeLayout(false);" % nn)
        if "DevComponents.Editors.DoubleInput" in new_stmt[n]:
            susp_lines.append("            ((System.ComponentModel.ISupportInitialize)(this.%s)).BeginInit();" % nn)
            res_lines.append("            ((System.ComponentModel.ISupportInitialize)(this.%s)).EndInit();" % nn)
    return new_lines, susp_lines, add_lines, blk_lines, res_lines, fld_lines

def inject(path, names, locs, anchors, extra_edits=None):
    text = io.open(path, encoding="utf-8-sig").read()
    assert "\r\n" in text or "\n" in text
    nl = "\r\n" if "\r\n" in text else "\n"
    t = text.replace("\r\n", "\n")
    new_lines, susp_lines, add_lines, blk_lines, res_lines, fld_lines = build(names, locs)

    # 1) new 语句
    a_new = anchors["new_after"]
    assert t.count(a_new) == 1, "new anchor not unique: %r" % a_new
    t = t.replace(a_new, a_new + "\n" + "\n".join(new_lines), 1)

    # 2) Suspend / BeginInit
    a_susp = anchors["suspend"]
    assert t.count(a_susp) == 1, "suspend anchor not unique"
    t = t.replace(a_susp, "\n".join(susp_lines) + "\n" + a_susp, 1)

    # 3) Controls.Add
    a_add = anchors["add_after"]
    assert t.count(a_add) == 1, "add anchor not unique"
    t = t.replace(a_add, a_add + "\n" + "\n".join(add_lines), 1)

    # 4) 控件块
    a_blk = anchors["blocks_before"]
    assert t.count(a_blk) == 1, "block anchor not unique"
    t = t.replace(a_blk, "\n".join(blk_lines) + "\n" + a_blk, 1)

    # 5) Resume / EndInit
    a_res = anchors["resume"]
    assert t.count(a_res) == 1, "resume anchor not unique"
    t = t.replace(a_res, "\n".join(res_lines) + "\n" + a_res, 1)

    # 6) 字段
    a_fld = anchors["fields_after"]
    assert t.count(a_fld) == 1, "field anchor not unique"
    t = t.replace(a_fld, a_fld + "\n" + "\n".join(fld_lines), 1)

    if extra_edits:
        for old, new in extra_edits:
            assert t.count(old) == 1, "extra edit not unique: %r" % old
            t = t.replace(old, new, 1)

    out = t.replace("\n", nl)
    io.open(path, "w", encoding="utf-8-sig", newline="").write(out)
    print("patched", os.path.basename(path), "names:", len(names))

# ---- A1 ----
inject(A_D, names_A, LOC_A, {
    "new_after": "            this.components = new System.ComponentModel.Container();",
    "suspend": "            this.SuspendLayout();",
    "add_after": "            this.Controls.Add(this.pnl_GroupTag);",
    "blocks_before": "            // \n            // Form_A1FeedPos\n            // \n",
    "resume": "            this.ResumeLayout(false);",
    "fields_after": "        private DevComponents.DotNetBar.ButtonX bt_UpDate_ShellClose;",
})

# ---- B1 ----
inject(B_D, names_B, LOC_B, {
    "new_after": "            this.components = new System.ComponentModel.Container();",
    "suspend": "            this.SuspendLayout();",
    "add_after": "            this.Controls.Add(this.pnl_GroupTag);",
    "blocks_before": "            // \n            // Form_B1FeedPos\n",
    "resume": "            this.ResumeLayout(false);",
    "fields_after": "        private System.Windows.Forms.Panel panel2;",
}, extra_edits=[
    # 气缸操作页（原 (6,368) 486x240）给新表让位，挪到右侧并缩小（内部 Form_DoublyCylOpe 才 221x120）
    ("            this.tabControl_Cyl.Location = new System.Drawing.Point(6, 368);",
     "            this.tabControl_Cyl.Location = new System.Drawing.Point(740, 8);"),
    ("            this.tabControl_Cyl.Size = new System.Drawing.Size(486, 240);",
     "            this.tabControl_Cyl.Size = new System.Drawing.Size(240, 175);"),
    ("            this.tabPage_Cyl_B1.Size = new System.Drawing.Size(478, 211);",
     "            this.tabPage_Cyl_B1.Size = new System.Drawing.Size(232, 146);"),
])

print("A names:", len(names_A))
print("B names:", len(names_B))
