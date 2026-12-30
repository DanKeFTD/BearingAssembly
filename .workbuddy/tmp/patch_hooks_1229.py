# -*- coding: utf-8 -*-
"""2026-12-29 生产统计：在自动流程里挂计数点
1) LoadMat.OnPickedStatue(TrayMat)    -> 外壳/G2/G3 计数（取料完成）
2) SiloWork Step11/Step22 InitialTrayData 之后 -> 对应料仓 使用盘数+1
3) UnloadMat Logic_BCapTrayFeed Step6 OnBPickedStatue(Cap) 之后 -> 底盖计数
4) B1 Step1 取成品判 NG 之后 -> OK成品 / NG成品 计数
"""
import io, os

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1229"
SF = os.path.join(ROOT, "MainCode/08—MainLogicMotion/AutoRunProcess/SiloFeedAutoProcess")


def load(p):
    with io.open(p, "r", encoding="utf-8-sig", newline=None) as f:
        return f.read()


def save(p, s):
    with io.open(p, "w", encoding="utf-8-sig", newline="\r\n") as f:
        f.write(s)


def rep(s, old, new, count=1):
    assert s.count(old) == count, "anchor count=%d (expect %d):\n%s" % (s.count(old), count, old[:160])
    return s.replace(old, new)


# ---------- 1、LoadMat.cs ----------
p = os.path.join(SF, "MainProcess.AutoRun.3.LoadMat.cs")
s = load(p)
old = """            int siloIndex = GetSiloIndex(mat);
            if (para == null) return;

            int pocket = para.WrokingMatCount;
"""
new = """            int siloIndex = GetSiloIndex(mat);
            if (para == null) return;

            //===== 2026-12-29 新增：生产统计计数 —— 外壳/G2/G3 从Tray盘取到料才算（取料完成才计，拍照NG/抛料不计）=====
            switch (mat)
            {
                case TrayMat.Shell: MainData.ProductOpe.CountShell(); break;
                case TrayMat.G2: MainData.ProductOpe.CountG2(); break;
                default: MainData.ProductOpe.CountG3(); break;
            }

            int pocket = para.WrokingMatCount;
"""
s = rep(s, old, new)
save(p, s)
print("LoadMat ok")

# ---------- 2、SiloWork.cs ----------
p = os.path.join(SF, "MainProcess.AutoRun.2.SiloWork.cs")
s = load(p)
old = """                            MotPara.TrayForSiloArry[SiloIndex].InitialTrayData();  //初始话Tray盘
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step0;
"""
new = """                            MotPara.TrayForSiloArry[SiloIndex].InitialTrayData();  //初始话Tray盘
                            MainData.ProductOpe.CountTrayUsed(SiloIndex);          //===== 2026-12-29 新增：该料仓一盘料上到工作位开始使用 → 对应使用盘数+1 =====
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step0;
"""
s = rep(s, old, new)
old = """                            MotPara.TrayForSiloArry[SiloIndex].InitialTrayData();
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step0;
"""
new = """                            MotPara.TrayForSiloArry[SiloIndex].InitialTrayData();
                            MainData.ProductOpe.CountTrayUsed(SiloIndex);          //===== 2026-12-29 新增：该料仓一盘料上到工作位开始使用 → 对应使用盘数+1 =====
                            g_AutoSiloWork[SiloIndex] = AutoStep_SiloWork.Step0;
"""
s = rep(s, old, new)
save(p, s)
print("SiloWork ok")

# ---------- 3、UnloadMat.cs ----------
p = os.path.join(SF, "MainProcess.AutoRun.4.UnloadMat.cs")
s = load(p)
old = """                            OnBPickedStatue(BTrayMat.Cap);

                            g_AutoBCapTrayPickStep = AutoTrayPickMainStep.Step10;
"""
new = """                            OnBPickedStatue(BTrayMat.Cap);
                            MainData.ProductOpe.CountCap();      //===== 2026-12-29 新增：生产统计 —— 底盖从Tray盘取到吸嘴(取料完成) → 底盖计数+1 =====

                            g_AutoBCapTrayPickStep = AutoTrayPickMainStep.Step10;
"""
s = rep(s, old, new)
save(p, s)
print("UnloadMat ok")

# ---------- 4、LogicB1.cs ----------
p = os.path.join(ROOT, "MainCode/08—MainLogicMotion/AutoRunProcess/RotateStationAutoProcess/BStationLogic/MainProcess_RotaryStation_LogicB1.cs")
s = load(p)
old = """                        if (true)
                        {
                            Memory.BUnloadGripMatOK = TableB[1].NG ? false : true;
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step2;
                        }
"""
new = """                        if (true)
                        {
                            Memory.BUnloadGripMatOK = TableB[1].NG ? false : true;
                            //===== 2026-12-29 新增：生产统计 —— 成品出站（B1 取成品）按该穴 NG 标志分拣计数：OK→OK成品+1，NG→NG成品+1 =====
                            if (Memory.BUnloadGripMatOK) MainData.ProductOpe.CountOKPro();
                            else MainData.ProductOpe.CountNGPro();
                            g_AutoB1LoadUnloadStep = AutoStationStep.Step2;
                        }
"""
s = rep(s, old, new)
save(p, s)
print("LogicB1 ok")
