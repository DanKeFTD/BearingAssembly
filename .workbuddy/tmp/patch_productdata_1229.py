# -*- coding: utf-8 -*-
"""2026-12-29 生产统计改造：ProductData.cs
- 新增：外壳/G2/G3(共用盘数)/底盖 计数+使用盘数、OK成品计数+OK盘数、NG成品计数
- 旧机器遗留字段(MatSum/BoxSum/BaffleSum/UPNgThrowCount/DownNgThrowCount)全部注释保留
"""
import io, os

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1229"
path = os.path.join(ROOT, r"MainCode/03—FormStation/ProductData/ProductData.cs")

with io.open(path, "r", encoding="utf-8-sig", newline=None) as f:
    s = f.read()


def rep(old, new, count=1):
    global s
    assert s.count(old) == count, "anchor count=%d (expect %d):\n%s" % (s.count(old), count, old[:120])
    s = s.replace(old, new)


# ---------------- 1、字段区 ----------------
old_fields = """        //==============================生产统计=================================

        public int MatSum = 0;   
        public int BoxSum = 0;   
        //public int ProTrayNum  = 0;   
        //public int LensUseCount = 0;  //
        //public int ChipUseCount = 0;  //
        public int BaffleSum = 0;        //
        public int UPNgThrowCount = 0; 
        public int DownNgThrowCount = 0; 
        //public int NGProSum = 0;           //NG产品计数
"""
new_fields = """        //==============================生产统计=================================
        //===== 2026-12-29 修改：生产统计按轴承组装机实际物料重新定义（旧机器遗留的 生产总数/箱体/隔板/上下抛料 字段与读写全部注释保留在下面）=====
        //  ---- 物料投入计数 + 使用盘数 ----
        public int ShellSum = 0;        // 外壳 计数（外壳盘取料完成 +1）
        public int ShellTrayNum = 0;    // 外壳 使用盘数（0号仓 外壳仓：每上一盘到工作位开始用 +1）
        public int G2Sum = 0;           // G2 计数（镜头盘取料完成 +1）
        public int G3Sum = 0;           // G3 计数（镜头盘取料完成 +1）
        public int G23TrayNum = 0;      // G2/G3 共用盘数（G2、G3 是同一个镜头盘 → 只记一份盘数；1号仓 镜头仓：每上一盘 +1）
        public int CapSum = 0;          // 底盖 计数（底盖盘取料完成 +1）
        public int CapTrayNum = 0;      // 底盖 使用盘数（3号仓 B盖子仓：每上一盘 +1）
        //  ---- 成品计数 ----
        public int OKProSum = 0;        // OK成品 计数（B1 取成品、该穴 NG=false 时 +1）
        public int OKTrayNum = 0;       // OK成品 使用盘数（2号仓 B成品仓：每上一盘到工作位 +1）
        public int NGProSum = 0;        // NG成品 计数（B1 取成品、该穴 NG=true 时 +1）

        //【2026-12-29 修改前原文：旧机器遗留生产统计字段】
        //public int MatSum = 0;   
        //public int BoxSum = 0;   
        //public int ProTrayNum  = 0;   
        //public int LensUseCount = 0;  //
        //public int ChipUseCount = 0;  //
        //public int BaffleSum = 0;        //
        //public int UPNgThrowCount = 0; 
        //public int DownNgThrowCount = 0; 
        //public int NGProSum = 0;           //NG产品计数
"""
rep(old_fields, new_fields)

# ---------------- 2、计数入口方法（插到 ChangeTime 之前） ----------------
old_anchor = """        public void ChangeTime(TimeSpan TimeGap)
        {"""
new_anchor = """        //===== 2026-12-29 新增：生产统计计数入口（自动流程在动作真正完成后调用，统一在这里 ++，方便以后调整口径）=====
        /// <summary>外壳取料完成（外壳盘取到料）→ 外壳计数 +1</summary>
        public void CountShell() { ShellSum++; }
        /// <summary>G2 取料完成（镜头盘取到料）→ G2 计数 +1</summary>
        public void CountG2() { G2Sum++; }
        /// <summary>G3 取料完成（镜头盘取到料）→ G3 计数 +1</summary>
        public void CountG3() { G3Sum++; }
        /// <summary>底盖取料完成（底盖盘取到料）→ 底盖计数 +1</summary>
        public void CountCap() { CapSum++; }
        /// <summary>B1 取成品：该穴 OK → OK成品计数 +1</summary>
        public void CountOKPro() { OKProSum++; }
        /// <summary>B1 取成品：该穴 NG → NG成品计数 +1</summary>
        public void CountNGPro() { NGProSum++; }
        /// <summary>
        /// 某料仓有一盘料送上工作位开始使用 → 对应盘数 +1（SiloWork Step11 上盘 / Step22 下盘 到位调 InitialTrayData 时调用）。
        /// siloIndex 与 MainProcess 料仓号一致：0=外壳仓(ShellSiloIndex)、1=镜头仓(LensSiloIndex，G2/G3 同一个盘子)、
        /// 2=B成品仓(BProSiloIndex，OK成品盘)、3=B盖子仓(BCapSiloIndex，底盖盘)。
        /// </summary>
        public void CountTrayUsed(int siloIndex)
        {
            switch (siloIndex)
            {
                case 0: ShellTrayNum++; break;
                case 1: G23TrayNum++; break;      // G2、G3 同一个盘子，共用一份盘数
                case 2: OKTrayNum++; break;
                case 3: CapTrayNum++; break;
            }
        }

        public void ChangeTime(TimeSpan TimeGap)
        {"""
rep(old_anchor, new_anchor)

# ---------------- 3、ResetProData ----------------
old_reset = """            MatSum = 0;
            BoxSum = 0;
            BaffleSum = 0;

            UPNgThrowCount = 0;
            DownNgThrowCount = 0;
"""
new_reset = """            //===== 2026-12-29 修改：清零改为新生产统计字段（旧字段清零注释保留在下面）=====
            ShellSum = 0; ShellTrayNum = 0;
            G2Sum = 0; G3Sum = 0; G23TrayNum = 0;
            CapSum = 0; CapTrayNum = 0;
            OKProSum = 0; OKTrayNum = 0;
            NGProSum = 0;
            //【2026-12-29 修改前原文】
            //MatSum = 0;
            //BoxSum = 0;
            //BaffleSum = 0;
            //UPNgThrowCount = 0;
            //DownNgThrowCount = 0;
"""
rep(old_reset, new_reset)

# ---------------- 4、WriteProductData ----------------
old_write = """                IniOperate.Write("ProductData", "生产总数", MatSum.ToString(), strPath);
                IniOperate.Write("ProductData", "箱体总数", BoxSum.ToString(), strPath);

                IniOperate.Write("ProductData", "隔板总数", BaffleSum.ToString(), strPath);

                IniOperate.Write("ProductData", "上方抛料", UPNgThrowCount.ToString(), strPath);
                IniOperate.Write("ProductData", "下方抛料", DownNgThrowCount.ToString(), strPath);
"""
new_write = """                //===== 2026-12-29 修改：写入新生产统计字段（旧键 生产总数/箱体总数/隔板总数/上方抛料/下方抛料 注释保留在下面）=====
                IniOperate.Write("ProductData", "外壳计数", ShellSum.ToString(), strPath);
                IniOperate.Write("ProductData", "外壳盘数", ShellTrayNum.ToString(), strPath);
                IniOperate.Write("ProductData", "G2计数", G2Sum.ToString(), strPath);
                IniOperate.Write("ProductData", "G3计数", G3Sum.ToString(), strPath);
                IniOperate.Write("ProductData", "G2G3盘数", G23TrayNum.ToString(), strPath);
                IniOperate.Write("ProductData", "底盖计数", CapSum.ToString(), strPath);
                IniOperate.Write("ProductData", "底盖盘数", CapTrayNum.ToString(), strPath);
                IniOperate.Write("ProductData", "OK成品计数", OKProSum.ToString(), strPath);
                IniOperate.Write("ProductData", "OK盘数", OKTrayNum.ToString(), strPath);
                IniOperate.Write("ProductData", "NG成品计数", NGProSum.ToString(), strPath);

                //【2026-12-29 修改前原文】
                //IniOperate.Write("ProductData", "生产总数", MatSum.ToString(), strPath);
                //IniOperate.Write("ProductData", "箱体总数", BoxSum.ToString(), strPath);
                //IniOperate.Write("ProductData", "隔板总数", BaffleSum.ToString(), strPath);
                //IniOperate.Write("ProductData", "上方抛料", UPNgThrowCount.ToString(), strPath);
                //IniOperate.Write("ProductData", "下方抛料", DownNgThrowCount.ToString(), strPath);
"""
rep(old_write, new_write)

# ---------------- 5、ReadProcuctData ----------------
old_read = """                MatSum = IniOperate.Read_int("ProductData", "生产总数", strPath);
                BoxSum = IniOperate.Read_int("ProductData", "箱体总数", strPath);
                BaffleSum = IniOperate.Read_int("ProductData", "隔板总数", strPath);

                UPNgThrowCount = IniOperate.Read_int("ProductData", "上方抛料", strPath);
                DownNgThrowCount = IniOperate.Read_int("ProductData", "下方抛料", strPath);
"""
new_read = """                //===== 2026-12-29 修改：读取新生产统计字段（旧键读取注释保留在下面；旧 ini 没有新键时 Read_int 返回 0，不会报错）=====
                ShellSum = IniOperate.Read_int("ProductData", "外壳计数", strPath);
                ShellTrayNum = IniOperate.Read_int("ProductData", "外壳盘数", strPath);
                G2Sum = IniOperate.Read_int("ProductData", "G2计数", strPath);
                G3Sum = IniOperate.Read_int("ProductData", "G3计数", strPath);
                G23TrayNum = IniOperate.Read_int("ProductData", "G2G3盘数", strPath);
                CapSum = IniOperate.Read_int("ProductData", "底盖计数", strPath);
                CapTrayNum = IniOperate.Read_int("ProductData", "底盖盘数", strPath);
                OKProSum = IniOperate.Read_int("ProductData", "OK成品计数", strPath);
                OKTrayNum = IniOperate.Read_int("ProductData", "OK盘数", strPath);
                NGProSum = IniOperate.Read_int("ProductData", "NG成品计数", strPath);

                //【2026-12-29 修改前原文】
                //MatSum = IniOperate.Read_int("ProductData", "生产总数", strPath);
                //BoxSum = IniOperate.Read_int("ProductData", "箱体总数", strPath);
                //BaffleSum = IniOperate.Read_int("ProductData", "隔板总数", strPath);
                //UPNgThrowCount = IniOperate.Read_int("ProductData", "上方抛料", strPath);
                //DownNgThrowCount = IniOperate.Read_int("ProductData", "下方抛料", strPath);
"""
rep(old_read, new_read)

# ---------------- 6、SaveEveryDayProData ----------------
old_save = """                string ProductData = "生产总数 ：" + MatSum.ToString() + "\\r\\n"
                                   + "箱体总数 ：" + BoxSum.ToString() + "\\r\\n"
                                   + "隔板总数 ：" + BaffleSum.ToString() + "\\r\\n"

                                   + "上方抛料 ：" + UPNgThrowCount.ToString() + "\\r\\n"
                                   + "下方抛料 ：" + DownNgThrowCount.ToString() + "\\r\\n";
"""
new_save = """                //===== 2026-12-29 修改：班次存档内容改为新生产统计字段（旧内容注释保留在下面）=====
                string ProductData = "外壳计数 ：" + ShellSum.ToString() + "   外壳盘数 ：" + ShellTrayNum.ToString() + "\\r\\n"
                                   + "G2计数 ：" + G2Sum.ToString() + "   G3计数 ：" + G3Sum.ToString() + "   G2G3盘数(共用) ：" + G23TrayNum.ToString() + "\\r\\n"
                                   + "底盖计数 ：" + CapSum.ToString() + "   底盖盘数 ：" + CapTrayNum.ToString() + "\\r\\n"
                                   + "OK成品计数 ：" + OKProSum.ToString() + "   OK盘数 ：" + OKTrayNum.ToString() + "\\r\\n"
                                   + "NG成品计数 ：" + NGProSum.ToString() + "\\r\\n";

                //【2026-12-29 修改前原文】
                //string ProductData = "生产总数 ：" + MatSum.ToString() + "\\r\\n"
                //                   + "箱体总数 ：" + BoxSum.ToString() + "\\r\\n"
                //                   + "隔板总数 ：" + BaffleSum.ToString() + "\\r\\n"
                //                   + "上方抛料 ：" + UPNgThrowCount.ToString() + "\\r\\n"
                //                   + "下方抛料 ：" + DownNgThrowCount.ToString() + "\\r\\n";
"""
rep(old_save, new_save)

with io.open(path, "w", encoding="utf-8-sig", newline="\r\n") as f:
    f.write(s)
print("ProductData.cs OK, lines =", s.count("\n") + 1)
