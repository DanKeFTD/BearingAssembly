# -*- coding: utf-8 -*-
import io, re, sys

def rd(p):
    raw = io.open(p, "rb").read()
    bom = raw[:3] == b"\xef\xbb\xbf"
    has_crlf = b"\r\n" in raw
    t = raw.decode("utf-8-sig").replace("\r\n", "\n")
    return t, bom, has_crlf

def balance(t, name):
    # 粗略去掉字符串/字符字面量及注释后数括号
    t = re.sub(r'//[^\n]*', '', t)
    t = re.sub(r'@"(?:[^"]|"")*"', '""', t)
    t = re.sub(r'"(?:\\.|[^"\\])*"', '""', t)
    t = re.sub(r"'(?:\\.|[^'\\])*'", "''", t)
    return {c: t.count(c) for c in "{}()"}

problems = []
base = "MainCode/03—FormStation/MovePara/FormABStationPara/"
for cs, d in [("Form_A1FeedPos.cs", "Form_A1FeedPos.Designer.cs"), ("Form_B1FeedPos.cs", "Form_B1FeedPos.Designer.cs")]:
    ct, cb, cc = rd(base + cs)
    dt, db, dc = rd(base + d)
    print("==", cs, "BOM", cb, "CRLF", cc, "|", d, "BOM", db, "CRLF", dc, "| bal", balance(ct, cs), balance(dt, d))
    if not (cb and cc and db and dc):
        problems.append("BOM/CRLF 异常: " + cs + " / " + d)

    # designer 声明的控件
    decl = set(re.findall(r'^        private [^;]+ (\w+);', dt, re.M))
    used_new = set(re.findall(r'this\.(\w+) = new ', dt))
    miss = [n for n in used_new if n not in decl]
    if miss: problems.append("%s: 设计器 new 了但没声明: %s" % (d, miss))
    # 设计器中 this.X 引用必须已声明
    refs = set(re.findall(r'this\.(\w+)\.', dt))
    refs.discard("components"); refs.discard("AutoScaleMode")
    miss2 = [n for n in refs if n not in decl and not n.startswith("tabPage") and n not in ("Form_A1FeedPos", "Form_B1FeedPos")]
    if miss2: problems.append("%s: 设计器引用了未声明控件: %s" % (d, miss2))

    # 事件处理器存在性
    handlers = set(re.findall(r'new System\.EventHandler\(this\.(\w+)\)', dt))
    miss3 = [h for h in handlers if not re.search(r'\b' + re.escape(h) + r'\s*\(', ct)]
    if miss3: problems.append("%s: 事件处理器未实现: %s" % (d, miss3))

    # 代码里用到的设计器控件（din/lbl/bt/tableLayout/toolTip）
    names = set(re.findall(r'\b((?:din|lbl|bt|btn|tableLayout|toolTip|panel|tbl)[A-Za-z0-9_\u4e00-\u9fff]*)\b', ct))
    miss4 = sorted(n for n in names if n not in decl and not n.startswith("tableLayout_") and n not in ("lbl_", "btnSave"))
    # 过滤掉方法名/局部名（如 lbl 开头的本地变量）
    miss4 = [n for n in miss4 if n not in ("lbl", "btn")]
    if miss4: problems.append("%s: 代码引用了设计器未声明的控件名: %s" % (cs, miss4))

    # 方法重复定义（同名同参粗略：连续两个 private void X( 同名）
    defs = re.findall(r'(?:private|public|protected)\s+(?:static\s+)?(?:void|bool|double|string)\s+(\w+)\s*\(', ct)
    from collections import Counter
    dup = [k for k, v in Counter(defs).items() if v > 1]
    if dup: problems.append("%s: 重复定义: %s" % (cs, dup))

# SiloParAll
for f in ["Form_SiloParAll.Designer.cs", "Form_SiloParAll.cs"]:
    t, b, c = rd("MainCode/03—FormStation/MovePara/FormSiloPara/" + f)
    print("==", f, "BOM", b, "CRLF", c, "bal", balance(t, f))
    if not (b and c): problems.append("BOM/CRLF 异常: " + f)

print()
if problems:
    print("PROBLEMS:")
    for p in problems: print(" -", p)
else:
    print("ALL OK")
