# -*- coding: utf-8 -*-
"""2026-12-24 第二次修改：把「流程步骤条」从 7 格（自造阶段）改成严格按
MainProcess.Logic_NeedleClean 的步骤号一格一步（19 格：Step0~Step15 + Step20 + Step50 + Step51），
格名取 NeedleClean_Define.cs 枚举原话；同时右侧说明的「清洗顺序」同步改成流程步骤表。

改法：直接改生成脚本 gen_clean_layout_1224.py 里的文字与坐标，再跑生成。
"""
import io

P = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1224\.workbuddy\tmp\gen_clean_layout_1224.py"
s = io.open(P, encoding="utf-8").read()


def rep(a, b):
    global s
    assert s.count(a) == 1, (s.count(a), a[:80])
    s = s.replace(a, b)


# ---------------------------------------------------------------- 1. 文件头说明
rep(
    """  3. 新增「流程步骤条」一行 7 格（lblFlow1..7），跟 Logic_NeedleClean 的步骤跳转逐一对应：
     ① 开缸(Step1~2) ② XY(Step3~4) ③ 降Z(Step5~6) ④ 夹针(Step7~9) ⑤ 拔针(Step10~11)
     ⑥ 启动(Step12~13) ⑦ 卷布(Step14~15)；高亮由 NeedleCleanPage.RefreshFlowBar() 刷。""",
    """  3. 「流程步骤条」严格按 MainProcess.Logic_NeedleClean 的步骤号一格一步
     （lblFlow0..lblFlow15、lblFlow20、lblFlow50、lblFlow51 共 19 格，5 列 × 4 行），
     格名取 NeedleClean_Define.cs 枚举原话；高亮由 NeedleCleanPage.RefreshFlowBar() 刷，
     配色同自动流程信号页（Form_Auto_Signal.SetStep）：空闲白 / 运行中黄 / 完成绿 / NG 红。
     （旧版 7 格自造阶段 ①开缸…⑦卷布 已去掉）""",
)

# ---------------------------------------------------------------- 2. 顶部提示
rep(
    '''HINT = ("提示：顶部三个按钮切换工位（三个工位共用这一份界面）；先改参数并【保存参数】，再【一键清洗】。"
        "步骤条会跟着流程的步骤跳转高亮。")''',
    '''HINT = ("提示：顶部按钮切换工位（三个工位共用这一份界面）；改完参数【保存参数】再【一键清洗】。"
        "【一键清洗】起线程跑 Logic_NeedleClean，下面步骤格按 Step 号逐格高亮（配色同自动流程信号页）。")''',
)

# ---------------------------------------------------------------- 3. 右侧说明 NOTE
i0 = s.index("NOTE = NL.join([")
i1 = s.index("])", i0) + 2
new_note = '''NOTE = NL.join([
    "操作步骤",
    "1) 顶部三个按钮选工位",
    "2) 轴窗把 Z 抬到安全高度",
    "3) 对齐擦洗块，X/Y 点【取当前】",
    "4) 下探到清洗深度，Z 点【取当前】",
    "5) 【保存参数】→【一键清洗】",
    "",
    "清洗流程（Logic_NeedleClean）",
    "Step0  入口检查",
    "Step1  擦洗气缸打开",
    "Step2  等气缸打开到位",
    "Step3  X/Y 到清洗位",
    "Step4  等 X/Y 到位",
    "Step5  Z 下降到清洗位",
    "Step6  等 Z 到位",
    "Step7  擦洗气缸闭合",
    "Step8  等气缸闭合到位",
    "Step9  清洗延时",
    "Step10  Z 抬到安全高度",
    "Step11  等 Z 抬到位",
    "Step12  擦洗气缸打开",
    "Step13  等缸开→启动电机",
    "Step14  电机转、数擦洗信号",
    "Step15  等电机停稳",
    "Step20  正常结束",
    "Step50  异常收尾（超时/中止）",
    "Step51  等 Z 抬起→回空闲",
    "",
    "注意",
    "· 清洗延时：夹住后停多久再拔",
    "· 信号次数 0 = 不转电机",
    "· 越洗越脏 → 勾「擦洗电机反转」",
    "· 老不结束 → 加大「单步超时」",
    "  （要大于两个擦洗信号的间隔）",
    "· 改完记得保存；不保存时",
    "  【一键清洗】也先用界面上的值",
    "· 方向接反 → 勾「气缸开合取反」",
])'''
s = s[:i0] + new_note + s[i1:]

# ---------------------------------------------------------------- 4. 实时状态说明（压缩成 2 行，给步骤区腾高度）
i0 = s.index("STAT_NOTE = NL.join([")
i1 = s.index("])", i0) + 2
new_stat = '''STAT_NOTE = NL.join([
    "说明：位置参数→StationPara.ini（也是工位示教值），工艺参数→NeedlePara.ini；",
    "【移动】/【取当前】只动轴不改参数；流程运行中禁止切工位（先中止或等结束）。",
])'''
s = s[:i0] + new_stat + s[i1:]

# ---------------------------------------------------------------- 5. 步骤格：7 格 → 19 格（Step 号 + 枚举原话）
rep(
    'FLOW_TEXT = ["①开缸", "②XY", "③降Z", "④夹针", "⑤拔针", "⑥启动", "⑦卷布"]',
    '''# 2026-12-24 修改：不再用自造的 7 个阶段，改成严格按 Logic_NeedleClean 的步骤号一格一步。
#   格名取 NeedleClean_Define.cs 枚举的原话（过长取主句），完整原话显示在「当前步骤」里。
FLOW_CELLS = [
    (0,  "入口检查"),
    (1,  "擦洗气缸打开"),
    (2,  "等气缸打开到位"),
    (3,  "X/Y 到清洗位"),
    (4,  "等 X/Y 到位"),
    (5,  "Z 下降到清洗位"),
    (6,  "等 Z 到位"),
    (7,  "擦洗气缸闭合"),
    (8,  "等气缸闭合到位"),
    (9,  "清洗延时"),
    (10, "Z 抬到安全高度"),
    (11, "等 Z 抬到位"),
    (12, "擦洗气缸打开"),
    (13, "等缸开→启电机"),
    (14, "擦洗电机转动"),
    (15, "等电机停稳"),
    (20, "正常结束"),
    (50, "异常收尾"),
    (51, "等 Z 抬起"),
]''',
)

# ---------------------------------------------------------------- 6. 字体常量
rep(
    'FONT_HINT = \'new System.Drawing.Font("微软雅黑", 8.5F)\'',
    'FONT_HINT = \'new System.Drawing.Font("微软雅黑", 8.5F)\'\n'
    'FONT_CELL = \'new System.Drawing.Font("微软雅黑", 8F)\'\n'
    'FONT_TINY = \'new System.Drawing.Font("微软雅黑", 8F)\'',
)

# ---------------------------------------------------------------- 7. emit：label 支持 8F 格字体、单线边框
rep(
    '        f = {"title": FONT_TITLE, "bold2": FONT_BOLD2, "hint": FONT_HINT}.get(kw.get("kind_font"))',
    '        f = {"title": FONT_TITLE, "bold2": FONT_BOLD2, "hint": FONT_HINT,\n'
    '             "cell": FONT_CELL, "tiny": FONT_TINY}.get(kw.get("kind_font"))',
)
rep(
    '''        else:
            p("            %s.BackColor = System.Drawing.Color.Transparent;" % n)''',
    '''        else:
            p("            %s.BackColor = System.Drawing.Color.Transparent;" % n)
        if kw.get("border"):
            p("            %s.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;" % n)''',
)

# ---------------------------------------------------------------- 8. 步骤格控件：5 列 × 4 行
rep(
    '''for i in range(7):
    fn = "lblFlow%d" % (i + 1)
    add("label", fn, FLOW_TEXT[i], 18 + i * 64, 84, 62, 30, "grpRun",
        align="center", back=(232, 234, 238), fore="dim", bold=True)
    run_children.append(fn)''',
    '''# 2026-12-24 修改：19 格步骤（5 列 × 4 行，每格 88×34，名字=Step 号），白底 + 细边框
#   排列：0~4 / 5~9 / 10~14 / 15,20,空,50,51（第 4 行第 3 格留空，把正常步和收尾步隔开）
for i, (sno, ctext) in enumerate(FLOW_CELLS):
    fn = "lblFlow%d" % sno
    row, col = divmod(i, 5)
    add("label", fn, "Step%d" % sno + NL + ctext,
        14 + col * 92, 78 + row * 36, 88, 34, "grpRun",
        align="center", kind_font="cell", back=(255, 255, 255), border=True)
    run_children.append(fn)''',
)

# ---------------------------------------------------------------- 9. 中列信息行 + grpRun 高度
rep(
    '''run_rows = [
    ("lblStepCap", "当前步骤", "lblStep", "空闲", 22),
    ("lblLoopCap", "擦洗信号", "lblLoop", "0 / 0", 22),
    ("lblElapsedCap", "耗时", "lblElapsed", "0.0 s", 22),
    ("lblResultCap", "上次结果", "lblResult", "—", 22),
    ("lblMsgCap", "消息", "lblMsg", "未开始", 40),
]
for i, (cn, ct, vn, vt, hgt) in enumerate(run_rows):
    y = 126 + i * 28
    add("label", cn, ct, 18, y, 84, 22, "grpRun", fore="capblue", bold=True)
    add("label", vn, vt, 108, y, 362, hgt, "grpRun")
    run_children += [cn, vn]
mk_group("group", "grpRun", "手动一键运动（调用已有清洗流程 Logic_NeedleClean）",
         500, 74, 484, 300, run_children, 4)''',
    '''# 2026-12-24 修改：步骤格占 4 行（78~220）后，信息行整体下移；lblStep 给 36 高（枚举原话会折 2 行）
run_rows = [
    ("lblStepCap", "当前步骤", "lblStep", "空闲", 36, 226),
    ("lblLoopCap", "擦洗信号", "lblLoop", "0 / 0", 22, 264),
    ("lblElapsedCap", "耗时", "lblElapsed", "0.0 s", 22, 286),
    ("lblResultCap", "上次结果", "lblResult", "—", 22, 308),
    ("lblMsgCap", "消息", "lblMsg", "未开始", 38, 330),
]
for (cn, ct, vn, vt, hgt, y) in run_rows:
    add("label", cn, ct, 18, y, 84, 22, "grpRun", fore="capblue", bold=True)
    add("label", vn, vt, 108, y, 362, hgt, "grpRun")
    run_children += [cn, vn]
mk_group("group", "grpRun", "手动一键运动（线程调用已有清洗流程 Logic_NeedleClean）",
         500, 74, 484, 376, run_children, 4)''',
)

# ---------------------------------------------------------------- 10. 实时状态组：下移并压缩内部行距
i0 = s.index("for i, (cn, ct, vn) in enumerate(axis_rows):")
i1 = s.index('mk_group("group", "grpStat"')
i2 = s.index("\n", i1) + 1
new_stat_block = '''for i, (cn, ct, vn) in enumerate(axis_rows):
    y = 24 + i * 22
    add("label", cn, ct, 18, y, 170, 22, "grpStat")
    add("label", vn, "0.000", 196, y, 110, 22, "grpStat", bold=True)
    st_children += [cn, vn]

add("label", "lblCylMCap", "擦洗气缸 动点", 18, 116, 100, 22, "grpStat")
add("lamp", "lampCylM", "", 124, 120, 14, 14, "grpStat")
add("label", "lblCylOCap", "原点", 176, 116, 50, 22, "grpStat")
add("lamp", "lampCylO", "", 228, 120, 14, 14, "grpStat")
st_children += ["lblCylMCap", "lampCylM", "lblCylOCap", "lampCylO"]

add("label", "lblSignalCap", "擦洗信号（计长）", 18, 138, 100, 22, "grpStat")
add("lamp", "lampSignal", "", 124, 142, 14, 14, "grpStat")
add("label", "lblSignalTip", "（电机每过一个标记闪一次）", 150, 138, 300, 22, "grpStat",
    fore="dim", kind_font="hint")
st_children += ["lblSignalCap", "lampSignal", "lblSignalTip"]

add("label", "lblOutGlueCap", "出胶输出", 18, 160, 100, 22, "grpStat")
add("lamp", "lampOutGlue", "", 124, 164, 14, 14, "grpStat")
add("label", "lblOutGlueTip", "（清洗全过程强制关闭）", 150, 160, 300, 22, "grpStat",
    fore="dim", kind_font="hint")
st_children += ["lblOutGlueCap", "lampOutGlue", "lblOutGlueTip"]

add("label", "lblStatNote", STAT_NOTE, 18, 184, 456, 32, "grpStat", fore="dim", kind_font="hint")
st_children.append("lblStatNote")
# 2026-12-24 修改：grpRun 变高（376），grpStat 下移到 458、高度 218（原来 382 / 294）
mk_group("group", "grpStat", "实时状态", 500, 458, 484, 218, st_children, 5)
'''
s = s[:i0] + new_stat_block + s[i2:]

# ---------------------------------------------------------------- 11. 右侧说明用 8F
rep(
    'add("label", "lblNote", NOTE, 1292, 100, 210, 570, fore="dim", kind_font="hint", ti=9)',
    'add("label", "lblNote", NOTE, 1292, 100, 210, 574, fore="dim", kind_font="tiny", ti=9)',
)

# ---------------------------------------------------------------- 12. 设计器头部注释
rep(
    '    a("    //      新增一行 7 格「流程步骤条」lblFlow1..7，跟着 Logic_NeedleClean 的步骤跳转高亮；")',
    '    a("    //      2026-12-24 改：流程步骤条严格按 Logic_NeedleClean 的 Step 号一格一步（19 格：")',
)
rep(
    '    a("    //      功能一个不少（位置/工艺/一键清洗/中止/复位状态/状态/轴窗/气缸窗/精简说明），只是重新排版。")',
    '    a("    //      Step0~Step15 + Step20 + Step50 + Step51），格名取流程枚举原话，配色同自动流程信号页；")\n'
    '    a("    //      功能一个不少（位置/工艺/一键清洗/中止/复位状态/状态/轴窗/气缸窗/精简说明），只是重新排版。")',
)

io.open(P, "w", encoding="utf-8", newline="\n").write(s)
print("patched")
