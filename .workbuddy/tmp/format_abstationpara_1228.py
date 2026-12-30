# -*- coding: utf-8 -*-
"""规整 ABStationPara.cs 的排版：空行、缩进、字段注释对齐（不改动任何代码/注释文字）"""
import re, sys, difflib

P = r"MainCode\03—FormStation\MovePara\FormABStationPara\ABStationPara.cs"


def normalize(lines):
    return [l.strip() for l in lines if l.strip() != ""]


def process_body(cls, body):
    b = list(body)

    # 0) 无缩进的 //===== 标记行补缩进（字段区 8 空格，方法内 16 空格）
    for k, l in enumerate(b):
        if l.startswith("//====="):
            nxt = next((x for x in b[k + 1:] if x.strip() != ""), "")
            ind = 16 if nxt.startswith("//                ") else 8
            b[k] = " " * ind + l

    # 1) 压缩连续空行，去首尾空行
    out = []
    for l in b:
        if l == "":
            if out and out[-1] != "":
                out.append("")
        else:
            out.append(l)
    while out and out[0] == "":
        out.pop(0)
    while out and out[-1] == "":
        out.pop()
    b = out

    # 2) AStaionPos / BStaionPos 的静态成员按组连写：对象组、WaitZ 组内不留空行
    if cls in ("AStaionPos", "BStaionPos"):
        res = []
        for k, l in enumerate(b):
            if l == "" and res and k + 1 < len(b):
                prev, nxt = res[-1], b[k + 1]
                p_obj = re.match(r"^        public static \w+ \w+ = new ", prev)
                n_obj = re.match(r"^        public static \w+ \w+ = new ", nxt)
                p_d = re.match(r"^        public static double (\w+) \{ get; set; \}", prev)
                n_d = re.match(r"^        public static double (\w+) \{ get; set; \}", nxt)
                if p_obj and n_obj:
                    continue
                if p_d and n_d and (not p_d.group(1).endswith("SafeZ")) and (not n_d.group(1).endswith("SafeZ")):
                    continue
            res.append(l)
        b = res

    # 3) 字段区的 //===== 标记组前后各留一个空行
    res = []
    i2 = 0
    while i2 < len(b):
        l = b[i2]
        if re.match(r"^        //=====", l):
            if res and res[-1] != "":
                res.append("")
            res.append(l)
            j = i2 + 1
            while j < len(b) and b[j].startswith("//") and not b[j].startswith("        "):
                res.append(b[j])
                j += 1
            if j < len(b) and b[j] != "":
                res.append("")
            i2 = j
            continue
        res.append(l)
        i2 += 1
    b = res

    # 再次压缩空行
    out = []
    for l in b:
        if l == "":
            if out and out[-1] != "":
                out.append("")
        else:
            out.append(l)
    while out and out[-1] == "":
        out.pop()
    b = out

    # 4) 类级方法 / XML 注释 / 构造函数 前保证一个空行
    res = []
    for l in b:
        if re.match(r"^        (public|private|protected)\s+.*\)\s*$", l) or l.startswith("        ///"):
            if res and res[-1] != "":
                # 连续的 XML 注释行之间、以及 XML 注释与所修饰成员之间不要插空行
                if not (l.startswith("        ///") and res[-1].startswith("        ///")):
                    if not (res[-1].startswith("        ///") and re.match(r"^        (public|private|protected)\s+.*\)\s*$", l)):
                        res.append("")
        res.append(l)
    b = res

    # 4.1) 紧跟在 //===== 标记行后的旧代码注释行，缩进与标记行对齐
    ind = None
    for k, l in enumerate(b):
        if l.lstrip().startswith("//====="):
            ind = len(l) - len(l.lstrip())
        elif l.startswith("//"):
            b[k] = " " * ind + l if ind is not None else l
        else:
            ind = None

    # 5) 测高点 WritePara/ReadPara 中 for 循环前留一个空行（A3 已有则不动）
    res = []
    for l in b:
        if l.startswith("                for (int i = 0; i < HighMeasureList"):
            if res and res[-1] != "":
                res.append("")
        res.append(l)
    b = res

    while b and b[0] == "":
        b.pop(0)
    while b and b[-1] == "":
        b.pop()

    # 6) 字段行注释重新对齐到类内统一列（保留 HighMeasureList 长行单独 2 空格）
    idxs = []
    for k, l in enumerate(b):
        if not l.startswith("        ") or l.startswith("         "):
            continue
        s = l[8:]
        if s.startswith("//"):
            continue
        if "//" not in s:
            continue
        if "List<MeasurePointPara>" in s:
            continue
        idxs.append(k)
    if idxs:
        target = max(len(b[k].split("//", 1)[0].rstrip()) for k in idxs) + 2
        for k in idxs:
            code, cm = b[k].split("//", 1)
            b[k] = code.rstrip().ljust(target) + "//" + cm
        print("  class %-18s field comment col = %d" % (cls, target))

    return b


def main():
    raw = open(P, "rb").read()
    assert raw[:3] == b"\xef\xbb\xbf", "BOM missing"
    lines = raw.decode("utf-8-sig").split("\r\n")
    if lines and lines[-1] == "":
        trailing = True
        lines = lines[:-1]
    else:
        trailing = False

    # 只去行尾空格，空行去空白
    lines = [l.rstrip() for l in lines]

    first_cls = next(i for i, l in enumerate(lines) if re.match(r"^    public class ", l))
    header = lines[:first_cls]
    while header and header[-1] == "":
        header.pop()

    classes = []
    i = first_cls
    while i < len(lines):
        l = lines[i]
        if re.match(r"^    public class ", l):
            m = re.match(r"^    public class (\w+)", l)
            assert lines[i + 1] == "    {", (i + 1, lines[i + 1])
            e = next(j for j in range(i + 2, len(lines)) if lines[j] == "    }")
            classes.append((m.group(1), l, lines[i + 2:e]))
            i = e + 1
        elif l.strip() == "}":
            break
        elif l.strip() == "":
            i += 1
        else:
            raise AssertionError(("unexpected line", i + 1, l))

    new_lines = list(header)
    for n, (cls, decl, body) in enumerate(classes):
        if n > 0:
            new_lines.append("")
        new_lines.append(decl)
        new_lines.append("    {")
        new_lines.extend(process_body(cls, body))
        new_lines.append("    }")
    new_lines.append("")
    new_lines.append("}")
    if trailing:
        new_lines.append("")

    old_txt = re.sub(r"\s+", "", raw.decode("utf-8-sig"))
    new_txt = re.sub(r"\s+", "", "\r\n".join(new_lines))
    if old_txt != new_txt:
        print("!! NON-WHITESPACE CONTENT CHANGED, abort")
        sys.exit(1)

    if "--write" in sys.argv:
        out = "\r\n".join(new_lines)
        open(P, "wb").write(b"\xef\xbb\xbf" + out.encode("utf-8"))
        print("written, lines", len(new_lines), "braces", out.count("{"), out.count("}"))
    else:
        print("dry-run OK, lines", len(new_lines), "braces", "\r\n".join(new_lines).count("{"), "\r\n".join(new_lines).count("}"))


if __name__ == "__main__":
    main()
