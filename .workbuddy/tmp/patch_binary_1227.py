# -*- coding: utf-8 -*-
# 2026-12-27 对针 X/Y 边界精化：小步找边界 -> 恢复二分法（12-24 改过去的，现在改回来）
# 规矩：旧代码一律注释保留（12-24 的小步代码整段注释停用），原来被注释的二分代码恢复生效。
import re, os, sys

sys.stdout.reconfigure(encoding="utf-8")
ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1227"
P_PROC = os.path.join(ROOT, r"MainCode/08—MainLogicMotion/AutoRunProcess/RotateStationAutoProcess/NeedleAlign/MainProcess_NeedleAlign.cs")
P_DEF = os.path.join(ROOT, r"MainCode/08—MainLogicMotion/AutoRunProcess/RotateStationAutoProcess/NeedleAlign/NeedleAlign_Define.cs")


def read_cs(path):
    raw = open(path, "rb").read()
    assert raw.startswith(b"\xef\xbb\xbf"), "no BOM: " + path
    txt = raw.decode("utf-8-sig")
    assert "\r\n" in txt
    return txt.replace("\r\n", "\n")


def write_cs(path, txt):
    data = b"\xef\xbb\xbf" + txt.replace("\n", "\r\n").encode("utf-8")
    open(path, "wb").write(data)


# =====================================================================================
# 1) MainProcess_NeedleAlign.cs
# =====================================================================================
txt = read_cs(P_PROC)
orig_len = len(txt)

# ---------------------------------------------------------------- 1.0 文件头说明
old_head = (
"        //  【2026-12-24 修改（小步找边界）】X/Y 找中心的边界精化不再用二分：\n"
"        //      粗扫找到连续“挡住”的一段后，从这段的起点向左、终点向右按 FineStep 小步走，\n"
"        //      走到第一次“不挡”为止；最后一个“挡”点和这个“不挡”点的中点就是边界。\n"
"        //      步骤号沿用旧编号：Step15/16（Y 为 Step30/31）做小步精化，Step17/32 不再使用，\n"
"        //      二分法旧代码在各自 case 内注释保留。\n"
)
new_head = (
"        //  【2026-12-27 修改：X/Y 找中心的边界精化恢复“二分法”】\n"
"        //      粗扫找到连续“挡住”的一段（RunStart..RunEnd）后，左右两条边界各做一次二分：\n"
"        //        · 左边界区间 [遮挡段前一个采样点, 遮挡段第一个采样点]（左外不挡、内挡）；\n"
"        //        · 右边界区间 [遮挡段最后一个采样点, 遮挡段后一个采样点]（内挡、右外不挡）；\n"
"        //      每次取区间中点 RefMid 过去读光纤：中点不挡 → 不挡端收进来（RefA）；中点亮/挡 → 挡端收进来（RefB）；\n"
"        //      区间宽 ≤ FineStep 或次数到 RefineMaxIter 时收敛，取 (RefA+RefB)/2 当边界；\n"
"        //      左边界完后切右边界（RefineEdge=1），右边界完后取 (NegEdge+PosEdge)/2 当中心。\n"
"        //      步骤号：Step15/16/17（Y 为 Step30/31/32）跑二分；\n"
"        //      【2026-12-24 修改（小步找边界）原文（已停用，代码注释保留在各自 case 内）】\n"
"        //      粗扫找到连续“挡住”的一段后，从这段的起点向左、终点向右按 FineStep 小步走，\n"
"        //      走到第一次“不挡”为止；最后一个“挡”点和这个“不挡”点的中点就是边界。\n"
"        //      步骤号沿用旧编号：Step15/16（Y 为 Step30/31）做小步精化，Step17/32 不再使用，\n"
"        //      二分法旧代码在各自 case 内注释保留。\n"
)
assert txt.count(old_head) == 1, txt.count(old_head)
txt = txt.replace(old_head, new_head)

# ---------------------------------------------------------------- 1.1 段落标题（X/Y 各 3 处）
lines = txt.split("\n")
title_line = "                //===== 2026-12-24 修改：标题由“二分精化”改为“小步精化”（原注释保留在下一行）====="
hit = 0
for i, ln in enumerate(lines):
    if ln == title_line:
        m1 = re.match(r"^                // 原注释：(//=+ [45]\. ([XY]) 方向：粗扫 \+ 二分精化 \+ 归中)$", lines[i + 1])
        m2 = re.match(r"^                (//=+ [45]\. ([XY]) 方向：粗扫 \+ 小步精化 \+ 归中)$", lines[i + 2])
        assert m1 and m2 and m1.group(2) == m2.group(2), (lines[i + 1], lines[i + 2])
        lines[i] = "                //===== 2026-12-27 修改：标题由“小步精化”改回“二分精化”（12-24 改的标题注释保留在下一行）====="
        lines[i + 1] = "                // 原注释（2026-12-24）：" + m2.group(1)
        lines[i + 2] = "                " + m2.group(1).replace("小步精化", "二分精化")
        hit += 1
assert hit == 6, hit
txt = "\n".join(lines)
assert txt.count("//========================================================== 4. X 方向：粗扫 + 小步精化") == 3
assert txt.count("//========================================================== 5. Y 方向：粗扫 + 小步精化") == 3

# ---------------------------------------------------------------- 1.2 精化初始化（Step14/Step29 尾部，共 6 处）
pat_init = re.compile(
    r"^[ ]{24}//===== 2026-12-24 修改（小步找边界）：初始化改成[^\n]*\n"
    r"[ ]{24}//  旧二分法初始化（保留原文）：\n"
    r"(?:[ ]{24}// s\.(?:RefineEdge|RefineIter|RefA|RefB) = [^\n]*\n){4}"
    r"(?P<small>[ ]{24}s\.FineDir = -1;[^\n]*\n"
    r"[ ]{24}s\.FinePos = s\.Poses\[s\.RunStart\];[^\n]*\n"
    r"[ ]{24}s\.FineLastOn = s\.FinePos;[^\n]*\n"
    r"[ ]{24}s\.FineIter = 0;[^\n]*\n)",
    re.M,
)


def repl_init(m):
    sm = m.group("small").split("\n")
    out = [
        "                        //===== 2026-12-27 修改：恢复二分法初始化（12-24 的小步精化停用，原小步初始化代码注释保留在下方）=====",
        "                        // 小步找边界的初始化（2026-12-24 ~ 2026-12-27 使用，已停用）：",
    ]
    for s in sm:
        if s.strip() == "":
            continue
        assert s.startswith(" " * 24)
        out.append("                        // " + s[24:])
    out += [
        "                        s.RefineEdge = 0;",
        "                        s.RefineIter = 0;",
        "                        s.RefA = s.RunStart > 0 ? s.Poses[s.RunStart - 1] : s.Poses[s.RunStart] - s.ScanStep;",
        "                        s.RefB = s.Poses[s.RunStart];",
    ]
    return "\n".join(out) + "\n"


cnt = len(pat_init.findall(txt))
assert cnt == 6, cnt
txt = pat_init.sub(repl_init, txt)

# ---------------------------------------------------------------- 1.3 精化整段（case Step15/16 + 注释里的旧二分）逐行替换
lines = txt.split("\n")
out = []
i = 0
n = len(lines)
MARK = "                //===== 2026-12-24 修改（小步找边界）：本段原二分法 "
COMMENT_PREFIX = "                // "
SMALL_HDR = "                //===== 2026-12-27 修改：恢复二分法精化（本段 12-24 的小步精化停用、原文注释保留在下方；旧二分法代码恢复生效）====="
SAMPLE_J = "                //                 case NeedleAlignStep.Step"
blocks = 0
while i < n:
    ln = lines[i]
    if ln.startswith(MARK):
        # 12-24 小步段：从标题到“注释旧二分”的第一行之前
        j = i
        while j < n and not lines[j].startswith(SAMPLE_J):
            j += 1
        assert j < n and j > i, "no commented old-binary start"
        small = lines[i:j]
        # 注释的旧二分段：连续以 "                //" 开头的行
        k = j
        while k < n and lines[k].startswith("                //"):
            k += 1
        old = lines[j:k]
        assert old[-1].strip() == "//                     break;", old[-1]
        # 旧二分段里所有非空行都必须能被正确去注释
        out.append(SMALL_HDR)
        out.append("                //  以下为 2026-12-24 ~ 2026-12-27 使用过的小步找边界代码（整段注释停用；要回退小步法时整段取消注释即可）：")
        for s in small:
            if s.strip() == "":
                out.append("                //")
            else:
                assert s.startswith(" " * 16), s
                out.append("                // " + s[16:])
        for s in old:
            if s == "                //":
                out.append("")
            else:
                assert s.startswith(COMMENT_PREFIX), repr(s)
                out.append(s[len(COMMENT_PREFIX):])
        i = k
        blocks += 1
        continue
    out.append(ln)
    i += 1
assert blocks == 6, blocks
txt = "\n".join(out)
write_cs(P_PROC, txt)
print("proc patched: %d -> %d chars, blocks=%d" % (orig_len, len(txt), blocks))

# 检查：活动代码（去掉行注释后）不再引用 Fine*，二分字段有恢复
def active_code(t):
    res = []
    for l in t.split("\n"):
        s = l.strip()
        if s.startswith("//"):
            continue
        res.append(l)
    return "\n".join(res)

act = active_code(txt)
for bad in ("FineDir", "FinePos", "FineLastOn", "FineIter", "小步精化", "Step30~32 已停用"):
    assert bad not in act, bad
for good, want in (("s.RefineEdge", 1), ("s.RefineIter", 2), ("s.RefMid", 3), ("Step17", None)):
    if want is not None:
        c = act.count(good)
        assert c == want * 3 or c >= want, (good, c)
print("proc active refs: RefineEdge=%d RefineIter=%d RefMid=%d Step17=%d Step18=%d" % (
    act.count("s.RefineEdge"), act.count("s.RefineIter"), act.count("s.RefMid"),
    act.count("NeedleAlignStep.Step17"), act.count("NeedleAlignStep.Step18")))

# =====================================================================================
# 2) NeedleAlign_Define.cs
# =====================================================================================
d = read_cs(P_DEF)
orig_d = len(d)
dl = d.split("\n")

# ---------------------------------------------------------------- 2.1 枚举 Step15/16/17、Step30/31/32
RESTORE_ENUM = {
    "15": [
        "        Step15,         // 二分：移动到当前边界区间中点",
        "        Step16,         // 等到位读 X 光纤，缩小边界",
        "        Step17,         // 边界精度够 → 记录边界 / 切换左右边界；否则回 Step15",
    ],
    "30": [
        "        Step30,         // 二分：移动到边界区间中点",
        "        Step31,         // 等到位读 Y 光纤，缩小边界",
        "        Step32,         // 边界精度判断 / 切换边界",
    ],
}
cnt = 0
i = 0
while i < len(dl):
    ln = dl[i]
    m = re.match(r"^        //===== 2026-12-24 修改（小步找边界）：Step(\d+)/\d+ 改为从挡住点向外小步走，Step\d+ 不再使用；旧说明保留 =====$", ln)
    if m:
        key = m.group(1)
        assert key in RESTORE_ENUM, key
        oldc = dl[i + 1:i + 4]   # 3 行被注释的原二分说明
        smallc = dl[i + 4:i + 7] # 3 行小步说明（active 注释行）
        for x in oldc:
            assert x.startswith("        // Step"), x
        for x in smallc:
            assert x.startswith("        Step"), x
        newblock = [
            "        //===== 2026-12-27 修改：恢复二分法精化（Step%s）；12-24 ~ 12-27 的小步精化说明注释保留在下方 =====" % key,
        ]
        for x in smallc:
            newblock.append("        // " + x[8:])
        newblock += RESTORE_ENUM[key]
        dl[i:i + 7] = newblock
        cnt += 1
        i += len(newblock)
        continue
    i += 1
assert cnt == 2, cnt

# ---------------------------------------------------------------- 2.2 状态字段
d2 = "\n".join(dl)
old_fields_head = "        //===== 2026-12-24 修改（小步找边界）：精化方式由“二分区间”改为“从挡住点向外按 FineStep 小步走”，\n"
assert d2.count(old_fields_head) == 1
i0 = d2.index(old_fields_head)
i1 = d2.index("        public double NegEdge = 0;", i0)
seg = d2[i0:i1]
# 取小步字段的原文（便于注释保留时保留原注释文字）
small_lines = [l for l in seg.split("\n") if l.startswith("        public ") and "Fine" in l]
assert len(small_lines) == 4, small_lines
new_seg = (
"        //===== 2026-12-27 修改：恢复二分法精化的状态字段（RefineEdge/RefineIter/RefA/RefB/RefMid）；\n"
"        //      12-24 ~ 12-27 用过的“小步精化”字段（FineDir/FinePos/FineLastOn/FineIter）注释保留，不再使用 =====\n"
"        public int RunStart = -1;                                       // 遮挡区间起点索引\n"
"        public int RunEnd = -1;                                         // 遮挡区间终点索引\n"
"        public int RefineEdge = 0;                                      // 0 = 左边界，1 = 右边界\n"
"        public int RefineIter = 0;                                      // 当前边界二分次数\n"
"        public double RefA = 0;                                         // 边界区间下界\n"
"        public double RefB = 0;                                         // 边界区间上界\n"
"        public double RefMid = 0;                                       // 当前二分中点\n"
"        // 小步精化字段（2026-12-24 ~ 2026-12-27 使用，已停用，原文注释保留）：\n"
+ "".join("        // " + l[8:] + "\n" for l in small_lines)
)
d2 = d2[:i0] + new_seg + d2[i1:]

# ---------------------------------------------------------------- 2.3 ClearScan 复位
old_clr = (
"            //===== 2026-12-24 修改（小步找边界）：清掉小步精化字段；旧二分字段注释保留 =====\n"
"            // RefineEdge = 0;\n"
"            // RefineIter = 0;\n"
"            FineDir = 0;\n"
"            FinePos = 0;\n"
"            FineLastOn = 0;\n"
"            FineIter = 0;\n"
"        }\n"
)
new_clr = (
"            //===== 2026-12-27 修改：恢复清二分法字段（RefineEdge/RefineIter）；12-24 ~ 12-27 的小步字段清理注释保留 =====\n"
"            RefineEdge = 0;\n"
"            RefineIter = 0;\n"
"            // FineDir = 0;\n"
"            // FinePos = 0;\n"
"            // FineLastOn = 0;\n"
"            // FineIter = 0;\n"
"        }\n"
)
assert d2.count(old_clr) == 1, d2.count(old_clr)
d2 = d2.replace(old_clr, new_clr)

write_cs(P_DEF, d2)
print("def patched: %d -> %d chars" % (orig_d, len(d2)))

act_d = active_code(d2)
for bad in ("FineDir", "FinePos", "FineLastOn", "FineIter"):
    assert bad not in act_d, bad
for good in ("RefineEdge", "RefineIter", "RefA", "RefB", "RefMid"):
    assert good in act_d, good
print("def active ok")
