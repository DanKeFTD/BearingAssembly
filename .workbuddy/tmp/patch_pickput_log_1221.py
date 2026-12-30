# -*- coding: utf-8 -*-
"""2026-12-21 给自动流程中「通过计算得到取放料位置」的地方补日志输出。
规则：固定示教位置不输出；由基准+补偿、视觉计算、Tray盘穴位计算得到的位置，在移动前输出日志。
旧代码/旧占位注释按项目规矩保留（占位注释改为说明行）。
"""
import os
import shutil

BASE = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1221\MainCode\08—MainLogicMotion\AutoRunProcess"
TMP = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1221\.workbuddy\tmp"


def apply(path_rel, replacements):
    path = os.path.join(BASE, path_rel)
    with open(path, 'rb') as f:
        raw = f.read()
    bom = raw.startswith(b'\xef\xbb\xbf')
    text = raw.decode('utf-8-sig')
    if '\r\n' not in text:
        raise RuntimeError('not CRLF: ' + path_rel)
    for old, new in replacements:
        old = old.replace('\r\n', '\n').replace('\n', '\r\n')
        new = new.replace('\r\n', '\n').replace('\n', '\r\n')
        cnt = text.count(old)
        if cnt != 1:
            raise RuntimeError('match count %d for %s in %s' % (cnt, old[:60], path_rel))
        text = text.replace(old, new)
    out = (b'\xef\xbb\xbf' if bom else b'') + text.encode('utf-8')
    bak = os.path.join(TMP, os.path.basename(path) + '.bak_20261221_log')
    if not os.path.exists(bak):
        shutil.copy2(path, bak)
    with open(path, 'wb') as f:
        f.write(out)
    print('OK', path_rel, 'lines', out.count(b'\r\n'))


A1 = "RotateStationAutoProcess/AStationLogic/MainProcess_RotaryStation_LogicA1.cs"
apply(A1, [
    (
        """                            double TargetX = AStaionPos.A1Feed.G2PutX+MainData.PickG2.OutPutOffsetX;\n"""
        """                            double TargetY=  AStaionPos.A1Feed.G2PutY+MainData.PickG2.OutPutOffsetY;\n"""
        """                            double TargetR= APickPutPara.FeedDownPhotoR[1]+ MainData.PickG2.OutPutOffsetR;\n"""
        """\n"""
        """                            MainData.LeftCarryX.MoveAbsPosBaseAuto(TargetX);\n""",
        """                            double TargetX = AStaionPos.A1Feed.G2PutX+MainData.PickG2.OutPutOffsetX;\n"""
        """                            double TargetY=  AStaionPos.A1Feed.G2PutY+MainData.PickG2.OutPutOffsetY;\n"""
        """                            double TargetR= APickPutPara.FeedDownPhotoR[1]+ MainData.PickG2.OutPutOffsetR;\n"""
        """                            //===== 2026-12-21 新增：G2放料位由「A1Feed.G2Put 基准 + PickG2 放料补偿」计算得出，移动前输出日志便于追溯（固定示教位不输出）=====\n"""
        """                            Logger.GetInstance().Info($"A1上料 G2放料  【放料位置(X-Y-R):({TargetX:F3},{TargetY:F3},{TargetR:F3})】  基准:({AStaionPos.A1Feed.G2PutX:F3},{AStaionPos.A1Feed.G2PutY:F3})  放料补偿:({MainData.PickG2.OutPutOffsetX:F3},{MainData.PickG2.OutPutOffsetY:F3},{MainData.PickG2.OutPutOffsetR:F3})  拍照R:{APickPutPara.FeedDownPhotoR[1]:F3}");\n"""
        """\n"""
        """                            MainData.LeftCarryX.MoveAbsPosBaseAuto(TargetX);\n"""
    ),
    (
        """                            double TargetX = AStaionPos.A1Feed.ShellPutX + MainData.PickShell.OutPutOffsetX;\n"""
        """                            double TargetY = AStaionPos.A1Feed.ShellPutY + MainData.PickShell.OutPutOffsetY;\n"""
        """                            double TargetR = APickPutPara.FeedDownPhotoR[0] + MainData.PickShell.OutPutOffsetR;\n"""
        """\n"""
        """                            MainData.LeftCarryX.MoveAbsPosBaseAuto(TargetX);\n""",
        """                            double TargetX = AStaionPos.A1Feed.ShellPutX + MainData.PickShell.OutPutOffsetX;\n"""
        """                            double TargetY = AStaionPos.A1Feed.ShellPutY + MainData.PickShell.OutPutOffsetY;\n"""
        """                            double TargetR = APickPutPara.FeedDownPhotoR[0] + MainData.PickShell.OutPutOffsetR;\n"""
        """                            //===== 2026-12-21 新增：外壳放料位由「A1Feed.ShellPut 基准 + PickShell 放料补偿」计算得出，移动前输出日志便于追溯（固定示教位不输出）=====\n"""
        """                            Logger.GetInstance().Info($"A1上料 外壳放料  【放料位置(X-Y-R):({TargetX:F3},{TargetY:F3},{TargetR:F3})】  基准:({AStaionPos.A1Feed.ShellPutX:F3},{AStaionPos.A1Feed.ShellPutY:F3})  放料补偿:({MainData.PickShell.OutPutOffsetX:F3},{MainData.PickShell.OutPutOffsetY:F3},{MainData.PickShell.OutPutOffsetR:F3})  拍照R:{APickPutPara.FeedDownPhotoR[0]:F3}");\n"""
        """\n"""
        """                            MainData.LeftCarryX.MoveAbsPosBaseAuto(TargetX);\n"""
    ),
    (
        """                            double TargetX = MotPara.TempATray.FeedTray.TargetXArry[0] + MainData.PickG3.OutPutOffsetX;\n"""
        """                            double TargetY = MotPara.TempATray.FeedTray.TargetYArry[0] + MainData.PickG3.OutPutOffsetY;\n"""
        """\n"""
        """                            MainData.LeftCarryX.MoveAbsPosBaseAuto(TargetX);\n""",
        """                            double TargetX = MotPara.TempATray.FeedTray.TargetXArry[0] + MainData.PickG3.OutPutOffsetX;\n"""
        """                            double TargetY = MotPara.TempATray.FeedTray.TargetYArry[0] + MainData.PickG3.OutPutOffsetY;\n"""
        """                            //===== 2026-12-21 新增：G3中转取料位由「中转盘穴位计算位置 + PickG3 取料补偿」得到，移动前输出日志便于追溯=====\n"""
        """                            Logger.GetInstance().Info($"A1上料 G3中转取料  TempATray  穴位:{MotPara.TempATray.WrokingMatCount}  基准位:0  【取料位置(X-Y):({TargetX:F3},{TargetY:F3})】  料盘位:({MotPara.TempATray.FeedTray.TargetXArry[0]:F3},{MotPara.TempATray.FeedTray.TargetYArry[0]:F3})  取料补偿:({MainData.PickG3.OutPutOffsetX:F3},{MainData.PickG3.OutPutOffsetY:F3})");\n"""
        """\n"""
        """                            MainData.LeftCarryX.MoveAbsPosBaseAuto(TargetX);\n"""
    ),
    (
        """                            MainData.LeftCarryX.MoveAbsPosBaseAuto(MotPara.TempBTray.FeedTray.TargetXArry[0]);\n"""
        """                            MainData.LeftCarryY.MoveAbsPosBaseAuto(MotPara.TempBTray.FeedTray.TargetYArry[0]);\n""",
        """                            //===== 2026-12-21 新增：G3中转取料位由 TempBTray 穴位计算得出，移动前输出日志便于追溯=====\n"""
        """                            Logger.GetInstance().Info($"A1上料 G3中转取料  TempBTray  穴位:{MotPara.TempBTray.WrokingMatCount}  基准位:0  【取料位置(X-Y):({MotPara.TempBTray.FeedTray.TargetXArry[0]:F3},{MotPara.TempBTray.FeedTray.TargetYArry[0]:F3})】");\n"""
        """                            MainData.LeftCarryX.MoveAbsPosBaseAuto(MotPara.TempBTray.FeedTray.TargetXArry[0]);\n"""
        """                            MainData.LeftCarryY.MoveAbsPosBaseAuto(MotPara.TempBTray.FeedTray.TargetYArry[0]);\n"""
    ),
])

A5 = "RotateStationAutoProcess/AStationLogic/MainProcess_RotaryStation_LogicA5.cs"
apply(A5, [
    (
        """                            MainData.AttachG2.FindPutPos();  \n"""
        """                            //log输出\n""",
        """                            MainData.AttachG2.FindPutPos();  \n"""
        """                            //===== 2026-12-21 修改：把占位注释“//log输出”替换为正式放料位置日志（视觉计算 + A5 放料补偿）=====\n"""
        """                            Logger.GetInstance().Info($"A5组装 G2放料定位  {MainData.AttachG2.m_Name}  "\n"""
        """                                + $"上方图像:({MainData.AttachG2.UpImageX:F3},{MainData.AttachG2.UpImageY:F3})  上拍照位:({MainData.AttachG2.UpPhotoX:F3},{MainData.AttachG2.UpPhotoY:F3})  上视偏差:({MainData.AttachG2.UpWorldDX:F3},{MainData.AttachG2.UpWorldDY:F3})  "\n"""
        """                                + $"下方图像:({MainData.AttachG2.DownImageX:F3},{MainData.AttachG2.DownImageY:F3})  下拍照位:({MainData.AttachG2.DownPhotoX:F3},{MainData.AttachG2.DownPhotoY:F3})  下视偏差:({MainData.AttachG2.DownWorldDX:F3},{MainData.AttachG2.DownWorldDY:F3})  "\n"""
        """                                + $"【放料位置(X-Y):({MainData.AttachG2.OutTaregtX + AStaionPos.A5Lens.PutOffsetX:F3},{MainData.AttachG2.OutTaregtY + AStaionPos.A5Lens.PutOffsetY:F3})】  "\n"""
        """                                + $"视觉计算:({MainData.AttachG2.OutTaregtX:F3},{MainData.AttachG2.OutTaregtY:F3})  放料补偿:({AStaionPos.A5Lens.PutOffsetX:F3},{AStaionPos.A5Lens.PutOffsetY:F3})");\n"""
    ),
])

B5 = "RotateStationAutoProcess/BStationLogic/MainProcess_RotaryStation_LogicB5.cs"
apply(B5, [
    (
        """                            MainData.AttachCap.FindPutPos();\n"""
        """                            //日志输出\n""",
        """                            MainData.AttachCap.FindPutPos();\n"""
        """                            //===== 2026-12-21 修改：把占位注释“//日志输出”替换为正式放料位置日志（视觉计算 + B5 放料补偿）=====\n"""
        """                            Logger.GetInstance().Info($"B5组装 底盖放料定位  {MainData.AttachCap.m_Name}  "\n"""
        """                                + $"上方图像:({MainData.AttachCap.UpImageX:F3},{MainData.AttachCap.UpImageY:F3})  上拍照位:({MainData.AttachCap.UpPhotoX:F3},{MainData.AttachCap.UpPhotoY:F3})  上视偏差:({MainData.AttachCap.UpWorldDX:F3},{MainData.AttachCap.UpWorldDY:F3})  "\n"""
        """                                + $"下方图像:({MainData.AttachCap.DownImageX:F3},{MainData.AttachCap.DownImageY:F3})  下拍照位:({MainData.AttachCap.DownPhotoX:F3},{MainData.AttachCap.DownPhotoY:F3})  下视偏差:({MainData.AttachCap.DownWorldDX:F3},{MainData.AttachCap.DownWorldDY:F3})  "\n"""
        """                                + $"【放料位置(X-Y-R):({MainData.AttachCap.OutTaregtX + BStaionPos.B5Assembly.PutOffsetX:F3},{MainData.AttachCap.OutTaregtY + BStaionPos.B5Assembly.PutOffsetY:F3},{MainData.AttachCap.OutTargetDeg + BStaionPos.B5Assembly.PutOffsetR:F3})】  "\n"""
        """                                + $"视觉计算:({MainData.AttachCap.OutTaregtX:F3},{MainData.AttachCap.OutTaregtY:F3},{MainData.AttachCap.OutTargetDeg:F3})  放料补偿:({BStaionPos.B5Assembly.PutOffsetX:F3},{BStaionPos.B5Assembly.PutOffsetY:F3},{BStaionPos.B5Assembly.PutOffsetR:F3})");\n"""
    ),
])

UNLOAD = "SiloFeedAutoProcess/MainProcess.AutoRun.4.UnloadMat.cs"
apply(UNLOAD, [
    (
        """                                CurTempTray.FindTrayTargetPos(CurTempIndex, 1);\n"""
        """                                MainData.RightCarryX.MoveAbsPosBaseAuto(CurTempTray.FeedTray.TargetXArry[1]);\n"""
        """                                MainData.RightCarryY.MoveAbsPosBaseAuto(CurTempTray.FeedTray.TargetYArry[1]);\n"""
        """                                MainData.RightCarryR1.MoveAbsPosBaseAuto(0);\n"""
        """                                BTemplatePickTimer.ReSet();\n"""
        """                                g_AutoSubTempPlatePickStep = AutoTempPlatePickStep.Step1;\n"""
        """                                //日志输出\n""",
        """                                CurTempTray.FindTrayTargetPos(CurTempIndex, 1);\n"""
        """                                MainData.RightCarryX.MoveAbsPosBaseAuto(CurTempTray.FeedTray.TargetXArry[1]);\n"""
        """                                MainData.RightCarryY.MoveAbsPosBaseAuto(CurTempTray.FeedTray.TargetYArry[1]);\n"""
        """                                MainData.RightCarryR1.MoveAbsPosBaseAuto(0);\n"""
        """                                BTemplatePickTimer.ReSet();\n"""
        """                                g_AutoSubTempPlatePickStep = AutoTempPlatePickStep.Step1;\n"""
        """                                //===== 2026-12-21 修改：把占位注释“//日志输出”替换为正式取料位置日志（中转盘穴位计算位置）=====\n"""
        """                                Logger.GetInstance().Info($"B中转Tray G3取料  {(Memory.CurPickTemplate == 0 ? "TempATray" : "TempBTray")}  穴位:{CurTempIndex}  基准位:1  【取料位置(X-Y):({CurTempTray.FeedTray.TargetXArry[1]:F3},{CurTempTray.FeedTray.TargetYArry[1]:F3})】");\n"""
    ),
    (
        """                                MotPara.BNgTray.FindTrayTargetPos(PutIndex, 0);\n"""
        """                                MainData.RightCarryX.MoveAbsPosBaseAuto(MotPara.BNgTray.FeedTray.TargetXArry[0]);\n"""
        """                                MainData.RightCarryY.MoveAbsPosBaseAuto(MotPara.BNgTray.FeedTray.TargetYArry[0]);\n""",
        """                                MotPara.BNgTray.FindTrayTargetPos(PutIndex, 0);\n"""
        """                                //===== 2026-12-21 新增：NG盘G3放料位由 BNgTray 穴位计算得出，移动前输出日志便于追溯=====\n"""
        """                                Logger.GetInstance().Info($"B NG盘 G3放料  BNgTray  穴位:{PutIndex}/{TotlaTraySum}  基准位:0  【放料位置(X-Y):({MotPara.BNgTray.FeedTray.TargetXArry[0]:F3},{MotPara.BNgTray.FeedTray.TargetYArry[0]:F3})】");\n"""
        """                                MainData.RightCarryX.MoveAbsPosBaseAuto(MotPara.BNgTray.FeedTray.TargetXArry[0]);\n"""
        """                                MainData.RightCarryY.MoveAbsPosBaseAuto(MotPara.BNgTray.FeedTray.TargetYArry[0]);\n"""
    ),
    (
        """                            MotPara.BNgTray.FindTrayTargetPos(PutIndex, 1);\n"""
        """                            MainData.RightCarryX.MoveAbsPosBaseAuto(MotPara.BNgTray.FeedTray.TargetXArry[1]);\n"""
        """                            MainData.RightCarryY.MoveAbsPosBaseAuto(MotPara.BNgTray.FeedTray.TargetYArry[1]);\n""",
        """                            MotPara.BNgTray.FindTrayTargetPos(PutIndex, 1);\n"""
        """                            //===== 2026-12-21 新增：NG盘成品放料位由 BNgTray 穴位计算得出，移动前输出日志便于追溯=====\n"""
        """                            Logger.GetInstance().Info($"B NG盘 成品放料  BNgTray  穴位:{PutIndex}/{TotlaTraySum}  基准位:1  【放料位置(X-Y):({MotPara.BNgTray.FeedTray.TargetXArry[1]:F3},{MotPara.BNgTray.FeedTray.TargetYArry[1]:F3})】");\n"""
        """                            MainData.RightCarryX.MoveAbsPosBaseAuto(MotPara.BNgTray.FeedTray.TargetXArry[1]);\n"""
        """                            MainData.RightCarryY.MoveAbsPosBaseAuto(MotPara.BNgTray.FeedTray.TargetYArry[1]);\n"""
    ),
])
print('ALL DONE')
