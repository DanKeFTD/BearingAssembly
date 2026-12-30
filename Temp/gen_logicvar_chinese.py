# -*- coding: utf-8 -*-
"""把 Form_Auto_Signal.Designer.cs 里 64 个 lab_Mem_* 的 Text 换成中文说明，并更新分组标题。"""
import io, re

P = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1123\MainCode\01—FormAutoRun\Form_Auto_Signal.Designer.cs"

SILO = ["外壳仓", "镜头仓", "B成品仓", "B盖子仓"]

TEXT = {}

# ---------------- ① 料仓供料 ----------------
for i, s in enumerate(SILO):
    TEXT[f"lab_Mem_SiloArryCheckDone{i}"] = f"{s} 分层检查完成"
TEXT["lab_Mem_LeftSiloFeedSignal"] = "左料仓 确认供料"
TEXT["lab_Mem_RightSiloFeedSignal"] = "右料仓 确认供料"
for i, s in enumerate(SILO):
    TEXT[f"lab_Mem_UpPlateHaveMat{i}"] = f"{s} 上平台有料"
for i, s in enumerate(SILO):
    TEXT[f"lab_Mem_UpPlateHaveWorkDone{i}"] = f"{s} 上平台工作完成"
for i, s in enumerate(SILO):
    TEXT[f"lab_Mem_DownPlateHaveMat{i}"] = f"{s} 下平台有料"
for i, s in enumerate(SILO):
    TEXT[f"lab_Mem_DownPlateHaveWorkDone{i}"] = f"{s} 下平台工作完成"
for i, s in enumerate(SILO):
    TEXT[f"lab_Mem_CruWorkingPlate{i}"] = f"{s} 当前料盘"
for i, s in enumerate(SILO):
    TEXT[f"lab_Mem_CruWorkingWrokDone{i}"] = f"{s} 料盘工作完成"

# ---------------- ② A 转盘上料 ----------------
for i, s in enumerate(SILO):
    TEXT[f"lab_Mem_CurPlateIsDown{i}"] = f"{s} 当前为下平台"
for i, s in enumerate(SILO):
    TEXT[f"lab_Mem_PlateFeedReadyOK{i}"] = f"{s} 平台备料OK"

# ---------------- ③ 上料模块 ----------------
TEXT["lab_Mem_AFeedTipPutReady"] = "上料吸头 放料准备OK"
TEXT["lab_Mem_AShellGapHaveMat"] = "上料夹爪 有料"
TEXT["lab_Mem_AG2TipHaveMat"] = "G2 镜头吸嘴 有料"
TEXT["lab_Mem_AG3TipHaveMat"] = "G3 镜头吸嘴 有料"

# ---------------- ④ A4 装珠子 ----------------
TEXT["lab_Mem_A4BallFeedDone"] = "A4 珠子 供料完成"
TEXT["lab_Mem_A4BallFeedNGCont"] = "A4 珠子 连续NG计数"
TEXT["lab_Mem_A4TipHaveBall"] = "A4 珠子吸嘴 有料"

# ---------------- ⑤ 下料模块 ----------------
TEXT["lab_Mem_BFeedTipDone"] = "下料吸嘴 取放料完成"
TEXT["lab_Mem_BFeedTipPutReady"] = "B侧底盖 已备在吸嘴"
TEXT["lab_Mem_BG3TipHaveMat"] = "B侧Z1吸嘴 有G3"
TEXT["lab_Mem_BUnloadLensTipHaveMat"] = "下料镜头吸嘴 有料"
TEXT["lab_Mem_BUnloadGripHaveMat"] = "下料夹爪 有料"
TEXT["lab_Mem_BLoadCapTipHaveMat"] = "盖子上料吸嘴 有料"
TEXT["lab_Mem_BUnloadGripMatOK"] = "下料夹爪 成品OK"
TEXT["lab_Mem_LenscodeFindDone"] = "镜头二维码 寻找完成"
TEXT["lab_Mem_CodeSum"] = "二维码 计数"
TEXT["lab_Mem_StringUnlodeLensCode"] = "下料二维码 字符串"

# ---------------- ⑥ 中转盘分配 ----------------
TEXT["lab_Mem_G3FeedTip"] = "上料中转盘"
TEXT["lab_Mem_G3UnFeedTip"] = "下料中转盘"
TEXT["lab_Mem_G3AllocPocket"] = "分配穴位号"
TEXT["lab_Mem_G3NeedUnfeed"] = "有成品待下料"

# ---------------- ⑦ B4 装珠子 ----------------
TEXT["lab_Mem_B4BallFeedDone"] = "B4 珠子 供料完成"
TEXT["lab_Mem_B4BallFeedNGCont"] = "B4 珠子 连续NG计数"
TEXT["lab_Mem_B4TipHaveBall"] = "B4 珠子吸嘴 有料"

# ---------------- ⑧ 当前取放料中转盘 ----------------
TEXT["lab_Mem_CurPutTemplate"] = "当前放料中转盘"
TEXT["lab_Mem_CurPickTemplate"] = "当前取料中转盘"

TITLE = {
    "grp_MemSilo":    "① 料仓供料（料盘：0=无 1=上盘 2=下盘）",
    "grp_MemAPlate":  "② A 转盘上料（注意：这 8 项代码中暂未赋值，恒为 0）",
    "grp_MemAFeed":   "③ 上料模块",
    "grp_MemA4":      "④ A4 装珠子工位",
    "grp_MemBUnload": "⑤ 下料模块（吸嘴 / 夹爪 / 二维码）",
    "grp_MemG3":      "⑥ 中转盘分配（0=A 1=B · 穴位 -1=未分配）",
    "grp_MemB4":      "⑦ B4 装珠子工位",
    "grp_MemTpl":     "⑧ 当前取放料的中转盘（0=A 1=B）",
}

assert len(TEXT) == 64, len(TEXT)

s = io.open(P, encoding="utf-8-sig").read()

# 1) label 文字
for name, txt in TEXT.items():
    pat = re.compile(r'(this\.%s\.Text = ")([^"]*)(";)' % re.escape(name))
    hits = pat.findall(s)
    assert len(hits) == 1, f"{name} 命中 {len(hits)} 次"
    s = pat.sub(lambda m: m.group(1) + txt + m.group(3), s)

# 2) 分组标题
for name, txt in TITLE.items():
    pat = re.compile(r'(this\.%s\.Text = ")([^"]*)(";)' % re.escape(name))
    hits = pat.findall(s)
    assert len(hits) == 1, f"{name} 命中 {len(hits)} 次"
    s = pat.sub(lambda m: m.group(1) + txt + m.group(3), s)

io.open(P, "w", encoding="utf-8-sig", newline="").write(s)
print("已替换 label 文字 %d 个、分组标题 %d 个" % (len(TEXT), len(TITLE)))
