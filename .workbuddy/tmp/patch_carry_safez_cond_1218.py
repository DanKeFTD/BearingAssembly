# -*- coding: utf-8 -*-
"""
2026-12-18
把「吸头 Z 高于安全高度」作为左右搬运 XY 可移动的必要条件，插入自动流程所有
LeftCarryX/Y、RightCarryX/Y 的 MoveAbsPosBaseAuto 所在条件里。

约定：
- 旧条件行原样注释保留在 //【修改前原文】 后面；
- 改动处加 //===== 2026-12-18 修改：... 标记；
- 只改"触发 XY 移动的那个 if"，不动 Z 移动/等待/回零的条件（否则抬 Z 会被自己卡死）。
"""
import pathlib

ROOT = pathlib.Path(r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1218/MainCode/08—MainLogicMotion/AutoRunProcess")
MARK_L = "//===== 2026-12-18 修改：XY 移动前增加必要条件「左搬运三个吸头Z都高于安全高度」CanLeftCarryAutoRun()（旧条件保留在下面注释里）====="
MARK_R = "//===== 2026-12-18 修改：XY 移动前增加必要条件「右搬运三个吸头Z都高于安全高度」CanRightCarryAutoRun()（旧条件保留在下面注释里）====="

# (相对路径, 起始行号(1基), 旧行文本列表(不含行尾), 新行文本列表(不含行尾), 标记)
# 行内容在脚本里会再次校验，避免行号漂移改错地方
PATCHES = [
    # ---------------- A1 上料：左搬运 XY ----------------
    ("RotateStationAutoProcess/AStationLogic/MainProcess_RotaryStation_LogicA1.cs", 49,
     ["                        if (TipReadyPutMat&& MainData.LeftCarryR3.m_bNormalStop && MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop)"],
     ["                        if (TipReadyPutMat&& MainData.LeftCarryR3.m_bNormalStop && MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop && CanLeftCarryAutoRun())"],
     MARK_L),
    ("RotateStationAutoProcess/AStationLogic/MainProcess_RotaryStation_LogicA1.cs", 125,
     ["                        if (MainData.DCyl_左上料松夹.CheckCylinderStsM()&&MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryGripperR.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop) //Z安全判断"],
     ["                        if (MainData.DCyl_左上料松夹.CheckCylinderStsM()&&MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryGripperR.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop && CanLeftCarryAutoRun()) //Z安全判断"],
     MARK_L),
    ("RotateStationAutoProcess/AStationLogic/MainProcess_RotaryStation_LogicA1.cs", 226,
     ["                        if (MainData.LeftCarryZ4.m_bNormalStop && MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop && A1Timer.DelayS(0.1))"],
     ["                        if (MainData.LeftCarryZ4.m_bNormalStop && MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop && A1Timer.DelayS(0.1) && CanLeftCarryAutoRun())"],
     MARK_L),
    ("RotateStationAutoProcess/AStationLogic/MainProcess_RotaryStation_LogicA1.cs", 308,
     ["                        if (MainData.LeftCarryZ4.m_bNormalStop && MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop && A1Timer.DelayS(0.05))"],
     ["                        if (MainData.LeftCarryZ4.m_bNormalStop && MainData.LeftCarryX.m_bNormalStop && MainData.LeftCarryY.m_bNormalStop && A1Timer.DelayS(0.05) && CanLeftCarryAutoRun())"],
     MARK_L),

    # ---------------- B1 上下料：右搬运 XY ----------------
    ("RotateStationAutoProcess/BStationLogic/MainProcess_RotaryStation_LogicB1.cs", 58,
     ["                        if (MainData.RightCarryX.m_bNormalStop && MainData.RightCarryY.m_bNormalStop && MainData.RightCarryGripper.m_bNormalStop && MainData.RightCarryGripperR.m_bNormalStop)"],
     ["                        if (MainData.RightCarryX.m_bNormalStop && MainData.RightCarryY.m_bNormalStop && MainData.RightCarryGripper.m_bNormalStop && MainData.RightCarryGripperR.m_bNormalStop && CanRightCarryAutoRun())"],
     MARK_R),
    ("RotateStationAutoProcess/BStationLogic/MainProcess_RotaryStation_LogicB1.cs", 141,
     ["                        if (MainData.RightCarryX.m_bNormalStop && MainData.RightCarryY.m_bNormalStop && MainData.RightCarryR3.m_bNormalStop",
      "                            && Memory.BLoadCapTipHaveMat && Memory.BFeedTipPutReady)"],
     ["                        if (MainData.RightCarryX.m_bNormalStop && MainData.RightCarryY.m_bNormalStop && MainData.RightCarryR3.m_bNormalStop",
      "                            && Memory.BLoadCapTipHaveMat && Memory.BFeedTipPutReady && CanRightCarryAutoRun())"],
     MARK_R),

    # ---------------- 上料 Tray：左搬运 XY ----------------
    ("SiloFeedAutoProcess/MainProcess.AutoRun.3.LoadMat.cs", 686,
     ["                        if (AllCarryAxisStop())"],
     ["                        if (AllCarryAxisStop() && CanLeftCarryAutoRun())"],
     MARK_L),
    ("SiloFeedAutoProcess/MainProcess.AutoRun.3.LoadMat.cs", 832,
     ["                        if (AllCarryAxisStop() && MainData.LeftCarryGripper.m_bStop)"],
     ["                        if (AllCarryAxisStop() && CanLeftCarryAutoRun() && MainData.LeftCarryGripper.m_bStop)"],
     MARK_L),
    ("SiloFeedAutoProcess/MainProcess.AutoRun.3.LoadMat.cs", 925,
     ["                        if (AllCarryAxisStop())"],
     ["                        if (AllCarryAxisStop() && CanLeftCarryAutoRun())"],
     MARK_L),
    ("SiloFeedAutoProcess/MainProcess.AutoRun.3.LoadMat.cs", 1041,
     ["                        if (AllCarryAxisStop() && headZ.m_bNormalStop)"],
     ["                        if (AllCarryAxisStop() && headZ.m_bNormalStop && CanLeftCarryAutoRun())"],
     MARK_L),

    # ---------------- 下料 Tray：右搬运 XY ----------------
    ("SiloFeedAutoProcess/MainProcess.AutoRun.4.UnloadMat.cs", 415,
     ["                        if (AllRightCarryStop())"],
     ["                        if (AllRightCarryStop() && CanRightCarryAutoRun())"],
     MARK_R),
    ("SiloFeedAutoProcess/MainProcess.AutoRun.4.UnloadMat.cs", 553,
     ["                        if (AllRightCarryStop())"],
     ["                        if (AllRightCarryStop() && CanRightCarryAutoRun())"],
     MARK_R),
    ("SiloFeedAutoProcess/MainProcess.AutoRun.4.UnloadMat.cs", 648,
     ["                        if (AllRightCarryStop())"],
     ["                        if (AllRightCarryStop() && CanRightCarryAutoRun())"],
     MARK_R),
    ("SiloFeedAutoProcess/MainProcess.AutoRun.4.UnloadMat.cs", 735,
     ["                        if (AllRightCarryStop())"],
     ["                        if (AllRightCarryStop() && CanRightCarryAutoRun())"],
     MARK_R),
    ("SiloFeedAutoProcess/MainProcess.AutoRun.4.UnloadMat.cs", 762,
     ["                        if (AllRightCarryStop())"],
     ["                        if (AllRightCarryStop() && CanRightCarryAutoRun())"],
     MARK_R),
    ("SiloFeedAutoProcess/MainProcess.AutoRun.4.UnloadMat.cs", 1166,
     ["                        if (AllRightCarryStop())"],
     ["                        if (AllRightCarryStop() && CanRightCarryAutoRun())"],
     MARK_R),
    ("SiloFeedAutoProcess/MainProcess.AutoRun.4.UnloadMat.cs", 1225,
     ["                        if (AllRightCarryStop())"],
     ["                        if (AllRightCarryStop() && CanRightCarryAutoRun())"],
     MARK_R),
    ("SiloFeedAutoProcess/MainProcess.AutoRun.4.UnloadMat.cs", 1361,
     ["                        if (AllRightCarryStop())"],
     ["                        if (AllRightCarryStop() && CanRightCarryAutoRun())"],
     MARK_R),
    ("SiloFeedAutoProcess/MainProcess.AutoRun.4.UnloadMat.cs", 1434,
     ["                        if (AllRightCarryStop())"],
     ["                        if (AllRightCarryStop() && CanRightCarryAutoRun())"],
     MARK_R),
]


def main():
    # 按文件分组、按行号倒序改（倒序保证前面的插入不影响后面行号）
    by_file = {}
    for rel, ln, old, new, mark in PATCHES:
        by_file.setdefault(rel, []).append((ln, old, new, mark))

    for rel, items in by_file.items():
        p = ROOT / rel
        raw = p.read_bytes()
        assert raw[:3] == b'\xef\xbb\xbf', f"{rel} 缺 UTF-8 BOM"
        text = raw.decode('utf-8-sig')
        lines = text.split('\n')
        # lines[i] 末尾带 \r（CRLF 文件），去掉后比较
        def bare(s):
            return s[:-1] if s.endswith('\r') else s

        for ln, old, new, mark in sorted(items, key=lambda x: -x[0]):
            idx = ln - 1
            got = [bare(lines[idx + i]) for i in range(len(old))]
            assert got == old, f"{rel}:{ln} 原文不匹配\n预期:{old}\n实际:{got}"
            cr = '\r' if lines[idx].endswith('\r') else ''
            block = []
            block.append("                        " + mark)
            for o in old:
                block.append("                        //【修改前原文】" + o.strip())
            for n in new:
                block.append(n)
            block[-1] = block[-1] + cr
            lines[idx:idx + len(old)] = block
        out = '\ufeff' + '\n'.join(lines)
        p.write_bytes(out.encode('utf-8'))
        print("patched", rel, len(items), "处")


if __name__ == '__main__':
    main()
