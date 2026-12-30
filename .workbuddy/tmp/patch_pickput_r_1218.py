# -*- coding: utf-8 -*-
"""
2026-12-18 修改 Form_PickPutPara.Designer.cs：
  1) 上/下料「下相机拍照位」表：删掉 X/Y 两列（X/Y 统一取旋转中心页 RPhototX/Y），
     改成每吸头 拍照Z + 拍照R 两列（Feed/UnFeed 各 3 头 -> 7 列：标题 + 3×2）
  2) A/B「取放料Z」表：各追加 3 列 R（A: 外壳/G2/G3 取料R；B: G3放料R(只读镜像)/成品放料R(只读镜像)/盖子取料R）
  3) 新增两个说明标签（拍照位 X/Y 取旋转中心页；B 放料R = 该头下拍照R）
全部替换都断言命中次数，漏一处就报错退出，不写文件。
"""
import io, os, re, sys

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1218"
DIRP = os.path.join(ROOT, "MainCode", "03—FormStation", "MovePara", "FormPickPutPar")
PATH = os.path.join(DIRP, "Form_PickPutPara.Designer.cs")

raw = io.open(PATH, "r", encoding="utf-8-sig", newline="").read()
text = raw.replace("\r\n", "\n")
if not text.endswith("\n"):
    text += "\n"
lines = text.split("\n")

NAME_RE = re.compile(r"^[A-Za-z_\u4e00-\u9fff][A-Za-z0-9_\u4e00-\u9fff]*$")


def is_header(i):
    if i + 2 >= len(lines):
        return None
    if lines[i].strip() == "//" and lines[i + 1].startswith("            // ") and lines[i + 2].strip() == "//":
        nm = lines[i + 1][len("            // "):].strip()
        if NAME_RE.match(nm):
            return nm
    return None


def find_header(name):
    for i in range(len(lines) - 2):
        if lines[i].strip() == "//" and lines[i + 1].strip() == "// " + name and lines[i + 2].strip() == "//":
            return i
    return -1


def block_span(name):
    i = find_header(name)
    if i < 0:
        sys.exit("!! block not found: " + name)
    j = i + 3
    while j < len(lines) - 2:
        if is_header(j):
            return i, j
        j += 1
    return i, len(lines)


def get_block(name):
    a, b = block_span(name)
    return lines[a:b]


def set_block(name, newlines):
    a, b = block_span(name)
    lines[a:b] = newlines


def del_block(name):
    a, b = block_span(name)
    del lines[a:b]


# ============================================================ 1) 删掉拍照位 X/Y 控件块（36 个）
DELETED = []
for pre in ("Feed", "UnFeed"):
    for h in ("1", "2", "3"):
        for a in ("X", "Y"):
            for kind in ("lbl", "din", "bt"):
                DELETED.append("%s%s%s%s" % (kind, pre, h, a))
for n in DELETED:
    del_block(n)
print("删除控件块 %d 个" % len(DELETED))

# ============================================================ 2) 拍照表保留的 Z 控件列左移
def set_loc(name, x, y=None):
    blk = get_block(name)
    hit = [k for k, l in enumerate(blk) if "Location = new System.Drawing.Point(" in l]
    if len(hit) != 1:
        sys.exit("!! set_loc %s 命中 %d 处" % (name, len(hit)))
    m = re.search(r"Point\((\d+), (\d+)\)", blk[hit[0]])
    ny = int(m.group(2)) if y is None else y
    blk[hit[0]] = re.sub(r"Point\(\d+, \d+\)", "Point(%d, %d)" % (x, ny), blk[hit[0]])
    set_block(name, blk)


FEED_Z_X = {1: 150, 2: 325, 3: 519}
UN_Z_X = {1: 154, 2: 325, 3: 519}
for h, x in FEED_Z_X.items():
    for kind in ("lbl", "din", "bt"):
        set_loc("%sFeed%dZ" % (kind, h), x)
for h, x in UN_Z_X.items():
    for kind in ("lbl", "din", "bt"):
        set_loc("%sUnFeed%dZ" % (kind, h), x)

# 拍照表标题文字：X/Y 不再在本页设置
for nm, old, new in (("lblA_Title", "左侧取放料Z", "左侧取放料Z/R"),
                     ("lblB_Title", "右侧取放料Z", "右侧取放料Z/R")):
    blk = get_block(nm)
    hit = [k for k, l in enumerate(blk) if ('Text = "%s"' % old) in l]
    if len(hit) != 1:
        sys.exit("!! %s 标题文字命中 %d" % (nm, len(hit)))
    blk[hit[0]] = blk[hit[0]].replace('Text = "%s"' % old, 'Text = "%s"' % new)
    set_block(nm, blk)


# ============================================================ 3) 克隆工具
def make_clone(src, new, loc=None, text=None, drop_patterns=None, keep_click=True, extra_lines=None):
    out = [l.replace(src, new) for l in get_block(src)]
    if not keep_click:
        out = [l for l in out if ".Click +=" not in l]
    else:
        # 命中的事件一律改成 <新控件名>_Click（A 侧 G2/G3 的旧事件名和控件名不一致，不能只靠字符串替换）
        out = [('            this.%s.Click += new System.EventHandler(this.%s_Click);' % (new, new)
                if ".Click +=" in l else l) for l in out]
    if drop_patterns:
        out = [l for l in out if not any(re.search(p, l) for p in drop_patterns)]
    if loc is not None:
        out = [re.sub(r"Location = new System\.Drawing\.Point\([^)]*\)",
                      "Location = new System.Drawing.Point(%d, %d)" % loc, l) for l in out]
    if text is not None:
        pat = r'this\.%s\.Text = "[^"]*";' % re.escape(new)
        hit = [k for k, l in enumerate(out) if re.search(pat, l)]
        if len(hit) != 1:
            sys.exit("!! clone %s 的 Text 命中 %d 处" % (new, len(hit)))
        out[hit[0]] = '            this.%s.Text = "%s";' % (new, text)
    if extra_lines:
        out = out + extra_lines
    return out


def tip_z_to_r(blk):
    """把 Z 列的悬停提示改成 R 列的（只改 SetToolTip 行）"""
    return [l.replace("Z轴", "R轴").replace("选中轴", "R轴") if "SetToolTip" in l else l for l in blk]


NEW_BLOCKS = []
PHOTO_R_X = [228, 422, 616]
FEED_H = {1: "夹爪", 2: "G2吸头", 3: "G3吸头"}
UN_H = {1: "G3吸头", 2: "夹爪", 3: "盖子吸嘴"}

# ---- 上料拍照位 R（3 个头）
for h in (1, 2, 3):
    x = PHOTO_R_X[h - 1]
    lbl, din, bt = "lblFeed%dR" % h, "dinFeed%dR" % h, "btFeed%dR" % h
    NEW_BLOCKS.append(tip_z_to_r(make_clone("lblFeed1Z", lbl, loc=(x, 4), text=FEED_H[h] + "R")))
    NEW_BLOCKS.append(make_clone("dinFeed1Z", din, loc=(x, 28)))
    NEW_BLOCKS.append(make_clone("btFeed1Z", bt, loc=(x, 58)))

# ---- 下料拍照位 R（3 个头）
for h in (1, 2, 3):
    x = PHOTO_R_X[h - 1]
    lbl, din, bt = "lblUnFeed%dR" % h, "dinUnFeed%dR" % h, "btUnFeed%dR" % h
    NEW_BLOCKS.append(tip_z_to_r(make_clone("lblUnFeed1Z", lbl, loc=(x, 4), text=UN_H[h] + "R")))
    NEW_BLOCKS.append(make_clone("dinUnFeed1Z", din, loc=(x, 28)))
    NEW_BLOCKS.append(make_clone("btUnFeed1Z", bt, loc=(x, 58)))

# ---- A 侧取料 R（可编辑：外壳/G2/G3）
AB_R_X = [422, 519, 616]
A_R = (("lblA_外壳取料Z", "dinA_外壳取料Z", "btA_外壳取料Z", "lblA_外壳取料R", "dinA_外壳取料R", "btA_外壳取料R", "外壳取料R"),
       ("lblA_G2取料Z", "dinA_G2取料Z", "btA_G2取料Z", "lblA_G2取料R", "dinA_G2取料R", "btA_G2取料R", "G2取料R"),
       ("lblA_G3取料Z", "dinA_G3取料Z", "btA_G3取料Z", "lblA_G3取料R", "dinA_G3取料R", "btA_G3取料R", "G3取料R"))
for k, (slbl, sdin, sbt, nlbl, ndin, nbt, text) in enumerate(A_R):
    x = AB_R_X[k]
    NEW_BLOCKS.append(make_clone(slbl, nlbl, loc=(x, 4), text=text))
    NEW_BLOCKS.append(make_clone(sdin, ndin, loc=(x, 28)))
    NEW_BLOCKS.append(make_clone(sbt, nbt, loc=(x, 58)))

# ---- B 侧：G3放料R / 成品放料R 只读镜像（放料R = 该头下拍照R），无写入按钮
for slbl, sdin, nlbl, ndin, text, tip in (
        ("lblB_G3放料Z", "dinB_G3放料Z", "lblB_G3放料R", "dinB_G3放料R", "G3放料R",
         "只读：放料R = 右侧下相机拍照位(G3吸头)的 拍照R"),
        ("lblB_成品放料Z", "dinB_成品放料Z", "lblB_成品放料R", "dinB_成品放料R", "成品放料R",
         "只读：放料R = 右侧下相机拍照位(夹爪)的 拍照R")):
    x = AB_R_X[0] if nlbl == "lblB_G3放料R" else AB_R_X[1]
    lbl_blk = make_clone(slbl, nlbl, loc=(x, 4), text=text, keep_click=False,
                         drop_patterns=[r"SetToolTip", r"ForeColor = "],
                         extra_lines=['            this.%s.ForeColor = System.Drawing.Color.DimGray;' % nlbl,
                                      '            this.toolTip1.SetToolTip(this.%s, "%s");' % (nlbl, tip)])
    NEW_BLOCKS.append(lbl_blk)
    NEW_BLOCKS.append(make_clone(sdin, ndin, loc=(x, 28),
                                 extra_lines=['            this.%s.Enabled = false;' % ndin]))

# ---- B 侧：盖子取料R（可编辑）
NEW_BLOCKS.append(make_clone("lblB_盖子取料Z", "lblB_盖子取料R", loc=(616, 4), text="盖子取料R"))
NEW_BLOCKS.append(make_clone("dinB_盖子取料Z", "dinB_盖子取料R", loc=(616, 28)))
NEW_BLOCKS.append(make_clone("btB_盖子取料Z", "btB_盖子取料R", loc=(616, 58)))

# ---- 两个说明标签（克隆 lblUnFeedScanNote）
for nm, loc, size, txt in (
        ("lblFeedPhotoNote", (722, 130), (430, 34), "下相机拍照 X/Y 取自旋转中心页（每吸头“拍照位”）；此处只设 拍照Z / 拍照R"),
        ("lblUnFeedPhotoNote", (722, 406), (430, 34), "下相机拍照 X/Y 取自旋转中心页（每吸头“拍照位”）；此处只设 拍照Z / 拍照R")):
    blk = make_clone("lblUnFeedScanNote", nm, loc=loc, text=txt)
    blk = [re.sub(r"\.Size = new System\.Drawing\.Size\([^)]*\);",
                  ".Size = new System.Drawing.Size(%d, %d);" % size, l) for l in blk]
    NEW_BLOCKS.append(blk)


# ============================================================ 4) 修改 6 个表（列数/列宽/表宽/Controls.Add）
def panel_set_column_count(blk, old, new):
    hit = [k for k, l in enumerate(blk) if re.search(r"\.ColumnCount = \d+;", l)]
    if len(hit) != 1:
        sys.exit("!! ColumnCount 命中 %d" % len(hit))
    cur = int(re.search(r"\.ColumnCount = (\d+);", blk[hit[0]]).group(1))
    if cur != old:
        sys.exit("!! ColumnCount 实际 %d，预期 %d" % (cur, old))
    blk[hit[0]] = re.sub(r"\.ColumnCount = \d+;", ".ColumnCount = %d;" % new, blk[hit[0]])
    return blk


def panel_set_width(blk, new_w):
    hit = [k for k, l in enumerate(blk) if re.search(r"\.Size = new System\.Drawing\.Size\(\d+, \d+\);", l)]
    if len(hit) != 1:
        sys.exit("!! Size 命中 %d" % len(hit))
    blk[hit[0]] = re.sub(r"\.Size = new System\.Drawing\.Size\(\d+, \d+\);",
                         ".Size = new System.Drawing.Size(%d, 78);" % new_w, blk[hit[0]])
    return blk


def panel_append_columns_and_adds(name, old_count, new_width, adds):
    blk = get_block(name)
    blk = panel_set_column_count(blk, old_count, old_count + 3)
    sty = [k for k, l in enumerate(blk) if ".ColumnStyles.Add(" in l]
    if len(sty) != old_count:
        sys.exit("!! %s ColumnStyles 行数 %d != %d" % (name, len(sty), old_count))
    tmpl = blk[sty[-1]]
    assert "96F" in tmpl, tmpl
    blk[sty[-1] + 1:sty[-1] + 1] = [tmpl] * 3
    blk = panel_set_width(blk, new_width)
    adds_idx = [k for k, l in enumerate(blk) if ".Controls.Add(this." in l]
    blk[adds_idx[-1] + 1:adds_idx[-1] + 1] = adds
    set_block(name, blk)


panel_append_columns_and_adds("tableLayoutPanelA", 5, 715, [
    "            this.tableLayoutPanelA.Controls.Add(this.lblA_外壳取料R, 4, 0);",
    "            this.tableLayoutPanelA.Controls.Add(this.dinA_外壳取料R, 4, 1);",
    "            this.tableLayoutPanelA.Controls.Add(this.btA_外壳取料R, 4, 2);",
    "            this.tableLayoutPanelA.Controls.Add(this.lblA_G2取料R, 5, 0);",
    "            this.tableLayoutPanelA.Controls.Add(this.dinA_G2取料R, 5, 1);",
    "            this.tableLayoutPanelA.Controls.Add(this.btA_G2取料R, 5, 2);",
    "            this.tableLayoutPanelA.Controls.Add(this.lblA_G3取料R, 6, 0);",
    "            this.tableLayoutPanelA.Controls.Add(this.dinA_G3取料R, 6, 1);",
    "            this.tableLayoutPanelA.Controls.Add(this.btA_G3取料R, 6, 2);",
])

panel_append_columns_and_adds("tableLayoutPanelB", 5, 715, [
    "            this.tableLayoutPanelB.Controls.Add(this.lblB_G3放料R, 4, 0);",
    "            this.tableLayoutPanelB.Controls.Add(this.dinB_G3放料R, 4, 1);",
    "            this.tableLayoutPanelB.Controls.Add(this.lblB_成品放料R, 5, 0);",
    "            this.tableLayoutPanelB.Controls.Add(this.dinB_成品放料R, 5, 1);",
    "            this.tableLayoutPanelB.Controls.Add(this.lblB_盖子取料R, 6, 0);",
    "            this.tableLayoutPanelB.Controls.Add(this.dinB_盖子取料R, 6, 1);",
    "            this.tableLayoutPanelB.Controls.Add(this.btB_盖子取料R, 6, 2);",
])


def rebuild_photo_panel(name, new_count, keep_styles, new_width, adds):
    blk = get_block(name)
    blk = panel_set_column_count(blk, 10, new_count)
    sty = [k for k, l in enumerate(blk) if ".ColumnStyles.Add(" in l]
    if len(sty) != 10:
        sys.exit("!! %s ColumnStyles 行数 %d != 10" % (name, len(sty)))
    # 删掉多出来的 3 条 ColumnStyles（保留前 keep_styles 条）
    del_idx = sty[keep_styles:]
    for k in reversed(del_idx):
        del blk[k]
    blk = panel_set_width(blk, new_width)
    blk = [l for l in blk if ".Controls.Add(this." not in l]
    blk = blk + adds
    set_block(name, blk)


def add_row(panel, names_cols):
    out = []
    for nm, col, row in names_cols:
        out.append("            this.%s.Controls.Add(this.%s, %d, %d);" % (panel, nm, col, row))
    return out


feed_adds = add_row("tableLayoutPanelFeedPhoto", [
    ("labelX1", 0, 0), ("labelX2", 0, 1), ("labelX3", 0, 2),
    ("lblFeed1Z", 1, 0), ("dinFeed1Z", 1, 1), ("btFeed1Z", 1, 2),
    ("lblFeed1R", 2, 0), ("dinFeed1R", 2, 1), ("btFeed1R", 2, 2),
    ("lblFeed2Z", 3, 0), ("dinFeed2Z", 3, 1), ("btFeed2Z", 3, 2),
    ("lblFeed2R", 4, 0), ("dinFeed2R", 4, 1), ("btFeed2R", 4, 2),
    ("lblFeed3Z", 5, 0), ("dinFeed3Z", 5, 1), ("btFeed3Z", 5, 2),
    ("lblFeed3R", 6, 0), ("dinFeed3R", 6, 1), ("btFeed3R", 6, 2),
])
rebuild_photo_panel("tableLayoutPanelFeedPhoto", 7, 7, 706, feed_adds)

unfeed_adds = add_row("tableLayoutPanelUnFeedPhoto", [
    ("lblUnFeedTitle", 0, 0), ("lblUnFeedData", 0, 1), ("lblUnFeedGet", 0, 2),
    ("lblUnFeed1Z", 1, 0), ("dinUnFeed1Z", 1, 1), ("btUnFeed1Z", 1, 2),
    ("lblUnFeed1R", 2, 0), ("dinUnFeed1R", 2, 1), ("btUnFeed1R", 2, 2),
    ("lblUnFeed2Z", 3, 0), ("dinUnFeed2Z", 3, 1), ("btUnFeed2Z", 3, 2),
    ("lblUnFeed2R", 4, 0), ("dinUnFeed2R", 4, 1), ("btUnFeed2R", 4, 2),
    ("lblUnFeed3Z", 5, 0), ("dinUnFeed3Z", 5, 1), ("btUnFeed3Z", 5, 2),
    ("lblUnFeed3R", 6, 0), ("dinUnFeed3R", 6, 1), ("btUnFeed3R", 6, 2),
])
rebuild_photo_panel("tableLayoutPanelUnFeedPhoto", 7, 7, 706, unfeed_adds)

# ============================================================ 5) 把新控件块插到「Form_PickPutPara」属性块之前
anchor = find_header("Form_PickPutPara")
if anchor < 0:
    sys.exit("!! 找不到 Form_PickPutPara 块")
flat = []
for blk in NEW_BLOCKS:
    flat.extend(blk)
lines[anchor:anchor] = flat
print("插入新控件块 %d 个，共 %d 行" % (len(NEW_BLOCKS), len(flat)))

# 新的控件名/类型登记（供声明与 BeginInit 使用）
NEW_CTRL = {}
for blk in NEW_BLOCKS:
    nm = blk[1].replace("//", "").strip() if False else None
# 从块头第二行取名字
def block_name_of(blk):
    return blk[1].strip()[3:].strip()

for blk in NEW_BLOCKS:
    nm = block_name_of(blk)
    if nm.startswith("lbl"):
        typ = "DevComponents.DotNetBar.LabelX"
    elif nm.startswith("din"):
        typ = "DevComponents.Editors.DoubleInput"
    else:
        typ = "DevComponents.DotNetBar.ButtonX"
    NEW_CTRL[nm] = typ

NEW_DINS = [n for n in NEW_CTRL if n.startswith("din")]

# ============================================================ 5.5) 实例化区：删被删控件的 new 行，补新控件的 new 行
for n in DELETED:
    pat = re.compile(r"^\s*this\.%s = new .*\(\);\s*$" % re.escape(n))
    hit = [i for i, l in enumerate(lines) if pat.match(l)]
    if len(hit) != 1:
        sys.exit("!! new 行 %s 命中 %d 处" % (n, len(hit)))
    del lines[hit[0]]

anchor_pat = re.compile(r"^\s*this\.tableLayoutPanelUnFeedScan = new System\.Windows\.Forms\.TableLayoutPanel\(\);\s*$")
hit = [i for i, l in enumerate(lines) if anchor_pat.match(l)]
if len(hit) != 1:
    sys.exit("!! 实例化锚点命中 %d 处" % len(hit))
new_inst = ["            this.%s = new %s();" % (n, NEW_CTRL[n]) for n in NEW_CTRL]
lines[hit[0] + 1:hit[0] + 1] = new_inst
print("new 行：删除 %d 条，新增 %d 条" % (len(DELETED), len(new_inst)))

# ============================================================ 6) 删掉被删控件的字段声明 / BeginInit/EndInit
def remove_decl(names):
    global lines
    for n in names:
        pat = re.compile(r"^\s*private\s+\S+\s+%s;$" % re.escape(n))
        hit = [i for i, l in enumerate(lines) if pat.match(l.strip())]
        if len(hit) != 1:
            sys.exit("!! 字段声明 %s 命中 %d 处" % (n, len(hit)))
        del lines[hit[0]]


remove_decl(DELETED)

for suffix in ("BeginInit", "EndInit"):
    for n in ["dinFeed1X", "dinFeed1Y", "dinFeed2X", "dinFeed2Y", "dinFeed3X", "dinFeed3Y",
              "dinUnFeed1X", "dinUnFeed1Y", "dinUnFeed2X", "dinUnFeed2Y", "dinUnFeed3X", "dinUnFeed3Y"]:
        pat = r"\(\(System\.ComponentModel\.ISupportInitialize\)\(this\.%s\)\)\.%s\(\);" % (n, suffix)
        hit = [i for i, l in enumerate(lines) if re.search(pat, l)]
        if len(hit) != 1:
            sys.exit("!! %s %s 命中 %d 处" % (n, suffix, len(hit)))
        del lines[hit[0]]

# ============================================================ 7) 新增字段声明（插在 lblUnFeedScanNote 声明之后）
decl_anchor_pat = re.compile(r"^\s*private DevComponents\.DotNetBar\.LabelX lblUnFeedScanNote;\s*$")
hit = [i for i, l in enumerate(lines) if decl_anchor_pat.match(l)]
if len(hit) != 1:
    sys.exit("!! 声明锚点命中 %d 处（先找 lblUnFeedScanNote）" % len(hit))
decl_new = ["        private %s %s;" % (NEW_CTRL[n], n) for n in NEW_CTRL]
lines[hit[0] + 1:hit[0] + 1] = decl_new

# ============================================================ 8) 新增 DoubleInput 的 BeginInit / EndInit
sus = [i for i, l in enumerate(lines) if l.strip() == "this.SuspendLayout();"]
if len(sus) != 1:
    sys.exit("!! 窗体级 SuspendLayout 命中 %d 处" % len(sus))
begin_new = ["            ((System.ComponentModel.ISupportInitialize)(this.%s)).BeginInit();" % n for n in NEW_DINS]
lines[sus[0]:sus[0]] = begin_new

res = [i for i, l in enumerate(lines)
       if l.strip() == "this.ResumeLayout(false);" and not l.startswith("            this.tableLayoutPanel")]
if len(res) != 1:
    sys.exit("!! 窗体级 ResumeLayout 命中 %d 处" % len(res))
end_new = ["            ((System.ComponentModel.ISupportInitialize)(this.%s)).EndInit();" % n for n in NEW_DINS]
lines[res[0]:res[0]] = end_new

# ============================================================ 9) 顶层 Controls.Add 两个说明标签
pat = r"this\.Controls\.Add\(this\.lblUnFeedScanNote\);"
hit = [i for i, l in enumerate(lines) if re.search(pat, l)]
if len(hit) != 1:
    sys.exit("!! Controls.Add(lblUnFeedScanNote) 命中 %d 处" % len(hit))
lines[hit[0] + 1:hit[0] + 1] = ["            this.Controls.Add(this.lblFeedPhotoNote);",
                                "            this.Controls.Add(this.lblUnFeedPhotoNote);"]

# ============================================================ 10) 校验 + 写回
out = "\n".join(lines).replace("\n", "\r\n")
io.open(PATH, "w", encoding="utf-8-sig", newline="").write(out)

# 自检：Controls.Add 里引用的控件都应有声明
alltext = io.open(PATH, "r", encoding="utf-8-sig").read()
refs = set(re.findall(r"Controls\.Add\(this\.([A-Za-z0-9_\u4e00-\u9fff]+)", alltext))
decl_names = set(re.findall(r"private\s+\S+\s+([A-Za-z_][A-Za-z0-9_\u4e00-\u9fff]*);", alltext))
missing = sorted(r for r in refs if r not in decl_names)
if missing:
    sys.exit("!! Controls.Add 引用了未声明的控件: %s" % missing)
print("OK 写入 %s；控件引用 %d 个全部有声明" % (PATH, len(refs)))
