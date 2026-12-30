# -*- coding: utf-8 -*-
# 2026-12-24 对针 X/Y 边界精化：二分法 -> 小步走出感应法
# 旧代码一律注释保留；三个工位 (A3/A6/B6) x 两个方向 (X/Y) 共 6 处同步替换
import re, os, io

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1224"
P_PROC = os.path.join(ROOT, r"MainCode/08—MainLogicMotion/AutoRunProcess/RotateStationAutoProcess/NeedleAlign/MainProcess_NeedleAlign.cs")
P_DEF  = os.path.join(ROOT, r"MainCode/08—MainLogicMotion/AutoRunProcess/RotateStationAutoProcess/NeedleAlign/NeedleAlign_Define.cs")

def read_cs(path):
    raw = open(path, "rb").read()
    has_bom = raw.startswith(b"\xef\xbb\xbf")
    txt = raw.decode("utf-8-sig")
    crlf = txt.count("\r\n")
    lf_only = txt.count("\n") - crlf
    txt = txt.replace("\r\n", "\n")
    return txt, has_bom, crlf, lf_only

def write_cs(path, txt):
    txt = txt.replace("\r\n", "\n").replace("\n", "\r\n")
    open(path, "wb").write(b"\xef\xbb\xbf" + txt.encode("utf-8"))

# ---------------------------------------------------------------- 1) MainProcess_NeedleAlign.cs
txt, bom, crlf, lf = read_cs(P_PROC)
print("before proc: bom=%s crlf=%d lf_only=%d" % (bom, crlf, lf))

# 1.0 文件头加说明
old_head = "        //      → ⑥ 中心之后向上抬 Z 找针尖（两路光纤都脱离的那一点就是针尖 Z）"
new_head = (
"        //  【2026-12-24 修改（小步找边界）】X/Y 找中心的边界精化不再用二分：\n"
"        //      粗扫找到连续“挡住”的一段后，从这段的起点向左、终点向右按 FineStep 小步走，\n"
"        //      走到第一次“不挡”为止；最后一个“挡”点和这个“不挡”点的中点就是边界。\n"
"        //      步骤号沿用旧编号：Step15/16（Y 为 Step30/31）做小步精化，Step17/32 不再使用，\n"
"        //      二分法旧代码在各自 case 内注释保留。\n"
"        //\n"
"        //      → ⑥ 中心之后向上抬 Z 找针尖（两路光纤都脱离的那一点就是针尖 Z）")
assert txt.count(old_head) == 1
txt = txt.replace(old_head, new_head)

# 1.1 段落标题：X/Y 方向：粗扫 + 二分精化 + 归中
for no, ax in (("4", "X"), ("5", "Y")):
    old_sec = "                //========================================================== %s. %s 方向：粗扫 + 二分精化 + 归中" % (no, ax)
    new_sec = ("                //===== 2026-12-24 修改：标题由“二分精化”改为“小步精化”（原注释保留在下一行）=====\n"
               "                // 原注释：%s\n"
               "                //========================================================== %s. %s 方向：粗扫 + 小步精化 + 归中" % (old_sec.strip(), no, ax))
    assert txt.count(old_sec) == 3, (no, ax, txt.count(old_sec))
    txt = txt.replace(old_sec, new_sec)

# 1.2 精化初始化（Step14/Step29 尾部）：3 处 X + 3 处 Y
old_init = (
"                        s.RefineEdge = 0;\n"
"                        s.RefineIter = 0;\n"
"                        s.RefA = s.RunStart > 0 ? s.Poses[s.RunStart - 1] : s.Poses[s.RunStart] - s.ScanStep;\n"
"                        s.RefB = s.Poses[s.RunStart];\n")
new_init = (
"                        //===== 2026-12-24 修改（小步找边界）：初始化改成“从遮挡段起点向左/终点向右小步走” =====\n"
"                        //  旧二分法初始化（保留原文）：\n"
"                        // s.RefineEdge = 0;\n"
"                        // s.RefineIter = 0;\n"
"                        // s.RefA = s.RunStart > 0 ? s.Poses[s.RunStart - 1] : s.Poses[s.RunStart] - s.ScanStep;\n"
"                        // s.RefB = s.Poses[s.RunStart];\n"
"                        s.FineDir = -1;                                 // -1 = 向左：从第一个“挡住”的粗扫点往外走，找左边界\n"
"                        s.FinePos = s.Poses[s.RunStart];                // 起点一定是挡住的粗扫点\n"
"                        s.FineLastOn = s.FinePos;                      // 上一个仍挡住的位置\n"
"                        s.FineIter = 0;                                 // 当前边界已连续走的步数\n")
assert txt.count(old_init) == 6, txt.count(old_init)
txt = txt.replace(old_init, new_init)

# 1.3 把 6 处精化段落（Step15~17 / Step30~32）整体换成小步法，旧代码注释保留
def build_new_block(ref, axis, sensor, direction, step_move, step_sample, step_next):
    return (
"                //===== 2026-12-24 修改（小步找边界）：本段原二分法 Step%(sm)d~%(oldend)d 已停用，旧代码原文保留在下方注释里 =====\n"
"                //  新做法：从“挡住”的粗扫点出发，每次沿 FineDir 走一个 FineStep；\n"
"                //          还挡着就记住位置继续走，第一次不挡时，取“上一个挡点 + 这个不挡点”的中点为边界；\n"
"                //          左边界（FineDir=-1）走完后自动换成右边界（FineDir=+1），从遮挡段终点继续往右走。\n"
"                case NeedleAlignStep.Step%(sm)d:\n"
"                    {\n"
"                        if (%(axis)s.m_bNormalStop)\n"
"                        {\n"
"                            double fine = p.FineStep > 0 ? p.FineStep : 0.01;\n"
"                            s.FinePos += s.FineDir * fine;               // 朝感应区外走一个小步\n"
"                            %(axis)s.MoveAbsPosBaseAuto(s.FinePos);\n"
"                            AlignEnter(ref %(ref)s, s, NeedleAlignStep.Step%(ss)d);\n"
"                        }\n"
"                    }\n"
"                    break;\n"
"                case NeedleAlignStep.Step%(ss)d:\n"
"                    {\n"
"                        if (%(axis)s.m_bNormalStop\n"
"                            && AlignInPos(%(axis)s, s.FinePos, p.PosDeviation))\n"
"                        {\n"
"                            bool on = %(sensor)s;\n"
"                            if (on)\n"
"                            {\n"
"                                // 还挡住：记住这个挡点，继续往外走\n"
"                                s.FineLastOn = s.FinePos;\n"
"                                s.FineIter++;\n"
"                                // 保护：粗扫已确认遮挡段外一格是不挡的；走完粗扫一个步距再多 2 步仍不脱离，判异常\n"
"                                double fine = p.FineStep > 0 ? p.FineStep : 0.01;\n"
"                                int maxIter = (int)Math.Ceiling(s.ScanStep / fine) + 2;\n"
"                                if (s.FineIter > maxIter)\n"
"                                {\n"
"                                    AlignFail(ref %(ref)s, s, p.Name,\n"
"                                        \"%(dir)s 边界精化 \" + maxIter + \" 步后仍未脱离光纤（光纤常挡或针超出扫描范围）\");\n"
"                                    break;\n"
"                                }\n"
"                                AlignEnter(ref %(ref)s, s, NeedleAlignStep.Step%(sm)d);\n"
"                                break;\n"
"                            }\n"
"\n"
"                            // 不挡：上一个挡点和这个不挡点的中点就是边界\n"
"                            double edge = (s.FineLastOn + s.FinePos) / 2;\n"
"                            if (s.FineDir < 0)\n"
"                            {\n"
"                                s.NegEdge = edge;                         // 左边界完成\n"
"                                s.FineDir = 1;                            // 换右边界：从遮挡段最后一点往右走\n"
"                                s.FinePos = s.Poses[s.RunEnd];\n"
"                                s.FineLastOn = s.FinePos;\n"
"                                s.FineIter = 0;\n"
"                                AlignEnter(ref %(ref)s, s, NeedleAlignStep.Step%(sm)d);\n"
"                            }\n"
"                            else\n"
"                            {\n"
"                                s.PosEdge = edge;                         // 右边界完成\n"
"                                s.Width = s.PosEdge - s.NegEdge;\n"
"                                s.Center = (s.NegEdge + s.PosEdge) / 2;\n"
"                                AlignEnter(ref %(ref)s, s, NeedleAlignStep.Step%(sn)d);\n"
"                            }\n"
"                        }\n"
"                    }\n"
"                    break;\n"
            ) % dict(ref=ref, axis=axis, sensor=sensor, dir=direction,
                     sm=step_move, ss=step_sample, sn=step_next, oldend=step_next - 1)

def comment_old(block):
    lines = block.rstrip("\n").split("\n")
    out = []
    for ln in lines:
        if ln.strip() == "":
            out.append("                //")
        else:
            out.append("                // " + ln)
    return "\n".join(out) + "\n\n"

specs = [
    # (起始 step, 结束 step(不含), 正则 sample: step, ref, axis, sensor)
    (15, 18, 15, 16, 18, "X"),
    (30, 33, 30, 31, 33, "Y"),
]
for st0, st1, sm, ss, sn, direction in specs:
    pat = re.compile(
        r"                case NeedleAlignStep\.Step%d:\n.*?(?=                case NeedleAlignStep\.Step%d:)" % (st0, st1),
        re.S)
    matches = list(pat.finditer(txt))
    assert len(matches) == 3, (st0, len(matches))
    # 倒序替换，避免位置偏移
    for m in reversed(matches):
        blk = m.group(0)
        mref = re.search(r"AlignEnter\(ref (g_Auto\w+NeedleAlignStep), s, NeedleAlignStep\.Step%d\)" % ss, blk)
        maxis = re.search(r"if \((MainData\.\w+)\.m_bNormalStop\)", blk)
        msens = re.search(r"bool on = (\w+);", blk)
        assert mref and maxis and msens, (st0, blk[:200])
        new_blk = build_new_block(mref.group(1), maxis.group(1), msens.group(1), direction, sm, ss, sn)
        txt = txt[:m.start()] + new_blk + comment_old(blk) + txt[m.end():]

write_cs(P_PROC, txt)
print("proc patched, len=%d" % len(txt))

# ---------------------------------------------------------------- 2) NeedleAlign_Define.cs
txt, bom, crlf, lf = read_cs(P_DEF)
print("before def: bom=%s crlf=%d lf_only=%d" % (bom, crlf, lf))

# 2.1 枚举注释：Step15/16/17 + Step30/31/32
old_enum_x = (
"        Step15,         // 二分：移动到当前边界区间中点\n"
"        Step16,         // 等到位读 X 光纤，缩小边界\n"
"        Step17,         // 边界精度够 → 记录边界 / 切换左右边界；否则回 Step15\n")
new_enum_x = (
"        //===== 2026-12-24 修改（小步找边界）：Step15/16 改为从挡住点向外小步走，Step17 不再使用；旧说明保留 =====\n"
"        // Step15,      // 二分：移动到当前边界区间中点\n"
"        // Step16,      // 等到位读 X 光纤，缩小边界\n"
"        // Step17,      // 边界精度够 → 记录边界 / 切换左右边界；否则回 Step15\n"
"        Step15,         // 小步：向边界外走一个 FineStep（FinePos += FineDir * FineStep）\n"
"        Step16,         // 小步：等到位读 X 光纤；还挡继续走，不挡 → 取挡/不挡中点当边界，左完切右\n"
"        Step17,         // 已停用（原二分法收敛判断，步骤号保留以免历史日志对不上）\n")
assert txt.count(old_enum_x) == 1
txt = txt.replace(old_enum_x, new_enum_x)

old_enum_y = (
"        Step30,         // 二分：移动到边界区间中点\n"
"        Step31,         // 等到位读 Y 光纤，缩小边界\n"
"        Step32,         // 边界精度判断 / 切换边界\n")
new_enum_y = (
"        //===== 2026-12-24 修改（小步找边界）：Step30/31 改为从挡住点向外小步走，Step32 不再使用；旧说明保留 =====\n"
"        // Step30,      // 二分：移动到边界区间中点\n"
"        // Step31,      // 等到位读 Y 光纤，缩小边界\n"
"        // Step32,      // 边界精度判断 / 切换边界\n"
"        Step30,         // 小步：向边界外走一个 FineStep\n"
"        Step31,         // 小步：等到位读 Y 光纤；还挡继续走，不挡 → 取挡/不挡中点当边界，左完切右\n"
"        Step32,         // 已停用（原二分法边界判断，步骤号保留以免历史日志对不上）\n")
assert txt.count(old_enum_y) == 1
txt = txt.replace(old_enum_y, new_enum_y)

# 枚举头部总说明
old_enum_doc = "    /// Step10~19 = X 方向找中心；Step25~34 = Y 方向找中心；"
assert txt.count(old_enum_doc) == 1

# 2.2 状态字段：二分字段注释，新增小步字段
old_fields = (
"        //---------- 二分精化状态 ----------\n"
"        public int RunStart = -1;                                       // 遮挡区间起点索引\n"
"        public int RunEnd = -1;                                         // 遮挡区间终点索引\n"
"        public int RefineEdge = 0;                                      // 0 = 左边界，1 = 右边界\n"
"        public int RefineIter = 0;                                      // 当前边界二分次数\n"
"        public double RefA = 0;                                         // 边界区间下界\n"
"        public double RefB = 0;                                         // 边界区间上界\n"
"        public double RefMid = 0;                                       // 当前二分中点\n"
"        public double NegEdge = 0;                                      // 精化后的左边界\n"
"        public double PosEdge = 0;                                      // 精化后的右边界\n")
new_fields = (
"        //---------- 边界精化状态 ----------\n"
"        //===== 2026-12-24 修改（小步找边界）：精化方式由“二分区间”改为“从挡住点向外按 FineStep 小步走”，\n"
"        //      RunStart/RunEnd 仍要用来取粗扫遮挡段的起点/终点；二分法字段保留注释，不再使用 =====\n"
"        public int RunStart = -1;                                       // 遮挡区间起点索引\n"
"        public int RunEnd = -1;                                         // 遮挡区间终点索引\n"
"        // 旧二分法字段（保留，已不再使用）：\n"
"        // public int RefineEdge = 0;                                   // 0 = 左边界，1 = 右边界\n"
"        // public int RefineIter = 0;                                   // 当前边界二分次数\n"
"        // public double RefA = 0;                                      // 边界区间下界\n"
"        // public double RefB = 0;                                      // 边界区间上界\n"
"        // public double RefMid = 0;                                    // 当前二分中点\n"
"        public int FineDir = 0;                                         // 小步精化方向：-1 = 向左找左边界，+1 = 向右找右边界\n"
"        public double FinePos = 0;                                      // 当前小步精化的采样位置\n"
"        public double FineLastOn = 0;                                   // 上一个仍挡住的位置（与第一个不挡位置取中点=边界）\n"
"        public int FineIter = 0;                                        // 当前边界已连续走的步数（防一直挡着死循环）\n"
"        public double NegEdge = 0;                                      // 精化后的左边界\n"
"        public double PosEdge = 0;                                      // 精化后的右边界\n")
assert txt.count(old_fields) == 1
txt = txt.replace(old_fields, new_fields)

# 2.3 ClearScan 复位
old_clr = (
"            RunStart = -1;\n"
"            RunEnd = -1;\n"
"            RefineEdge = 0;\n"
"            RefineIter = 0;\n"
"        }\n")
new_clr = (
"            RunStart = -1;\n"
"            RunEnd = -1;\n"
"            //===== 2026-12-24 修改（小步找边界）：清掉小步精化字段；旧二分字段注释保留 =====\n"
"            // RefineEdge = 0;\n"
"            // RefineIter = 0;\n"
"            FineDir = 0;\n"
"            FinePos = 0;\n"
"            FineLastOn = 0;\n"
"            FineIter = 0;\n"
"        }\n")
assert txt.count(old_clr) == 1
txt = txt.replace(old_clr, new_clr)

write_cs(P_DEF, txt)
print("def patched, len=%d" % len(txt))
