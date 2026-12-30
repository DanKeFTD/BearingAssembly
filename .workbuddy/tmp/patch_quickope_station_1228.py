# -*- coding: utf-8 -*-
# 2026-12-28 三次改版：改 Control_QuickOpe.cs
#   1) BuildLeftShortcuts / BuildRightShortcuts 里「三吸头回等待高度」的 wait.Add 注释停用（旧代码保留），下标顺延；
#   2) 新增 BuildNozzleWaitShortcuts：Tray 页 6 个吸嘴各自的「回待料高度」快捷项；
#   3) RegisterShortcuts：新增 nozzleWait* 列表 + 按工位卡重排 37 个按钮绑定（二改的 33 行绑定注释保留）；
#   4) 文件头 XML 注释加三次改版说明。
P = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1228/MainCode/03—FormStation/Control_QuickOpe.cs"
t = open(P, "rb").read().decode("utf-8-sig").replace("\r\n", "\n")
orig_len = len(t)


def comment_block(block, prefix="//"):
    out = []
    for ln in block.split("\n"):
        if ln.strip() == "":
            out.append(ln)
        else:
            out.append(prefix + ln[12:] if ln.startswith(" " * 12) else prefix + ln)
    return "\n".join(out)


# ---------------- 1) 注释停用左右「三吸头回等待高度」 ----------------
left_old = """            // ---------- 二、各工位等待位 / 安全高度 ----------
            wait.Add(BuildZGroupShortcut(
                "A1 上料搬运 · 三吸头回等待高度",
                "Z2/Z3/Z4→等待高度(GripLeftWaitZ等)",
                "回等待高度",
                new YKAxis[] { MainData.LeftCarryZ2, MainData.LeftCarryZ3, MainData.LeftCarryZ4 },
                new string[] { "外壳夹爪", "G2吸头", "G3吸头" },
                () => new double[] { AStaionPos.GripLeftWaitZ, AStaionPos.G2TipWaitZ, AStaionPos.LensTipWaitZ },
                "AStaionPos.GripLeftWaitZ / G2TipWaitZ / LensTipWaitZ"));
"""
assert left_old in t, "left block not found"
left_new = """            //===== 2026-12-28 三次改版：三吸头「回等待高度」已拆到「左右 Tray 盘上料」页每个吸嘴卡的
            //      「回待料高度」按钮上（见 BuildNozzleWaitShortcuts），原来这张三吸头一起回的卡停用；
            //      旧的 wait.Add 保留在下面注释里。waitLeft 下标顺延：[0]=三吸头回安全高度、[1]=A3、[2]=A4、[3]=A5、[4]=A6 =====
            // ---------- 二、各工位等待位 / 安全高度 ----------
""" + "".join("            //" + ln[12:] + "\n" for ln in left_old.split("\n")[:-1])
t = t.replace(left_old, left_new, 1)

right_old = """            // ---------- 二、各工位等待位 / 安全高度 ----------
            wait.Add(BuildZGroupShortcut(
                "B1 下料搬运 · 三吸头回等待高度",
                "Z1/Z2/Z3→等待高度(LensTipWaitZ等)",
                "回等待高度",
                new YKAxis[] { MainData.RightCarryZ1, MainData.RightCarryZ2, MainData.RightCarryZ3 },
                new string[] { "G3吸头", "成品夹爪", "底盖吸嘴" },
                () => new double[] { BStaionPos.LensTipWaitZ, BStaionPos.GripWaitZ, BStaionPos.CapTipWaitZ },
                "BStaionPos.LensTipWaitZ / GripWaitZ / CapTipWaitZ"));
"""
assert right_old in t, "right block not found"
right_new = """            //===== 2026-12-28 三次改版：同左侧，三吸头「回等待高度」拆到 Tray 页每个吸嘴卡的「回待料高度」按钮，
            //      旧 wait.Add 保留在下面注释里。waitRight 下标顺延：[0]=三吸头回安全高度、[1]=B2、[2]=B4、[3]=B5、[4]=B6、[5]=B8 =====
            // ---------- 二、各工位等待位 / 安全高度 ----------
""" + "".join("            //" + ln[12:] + "\n" for ln in right_old.split("\n")[:-1])
t = t.replace(right_old, right_new, 1)

# ---------------- 2) 新增 BuildNozzleWaitShortcuts ----------------
anchor_region = "        #region 快捷项构造（三种模板）\n"
assert anchor_region in t
builder = """        /// <summary>
        /// Tray 页每个吸嘴的「回待料高度」快捷项（2026-12-28 三次改版新增，左 3 个 + 右 3 个）：
        /// 各自只管自己那一支 Z，目标高度 = 原「三吸头回等待高度」卡里对应吸头的等待高度
        /// （A 侧 Z2/Z3/Z4：GripLeftWaitZ / G2TipWaitZ / LensTipWaitZ；B 侧 Z1/Z2/Z3：LensTipWaitZ / GripWaitZ / CapTipWaitZ）。
        /// 每个按钮单独确认一次，比原来三支一起回来更适合单吸头微调；原三吸头一起回的卡已注释停用。
        /// </summary>
        private static void BuildNozzleWaitShortcuts(out List<Shortcut> left, out List<Shortcut> right)
        {
            left = new List<Shortcut>();
            right = new List<Shortcut>();

            // ---------- A 侧（左搬运三吸头）----------
            left.Add(BuildStationWaitShortcut(
                "A1 上料 · 1号外壳夹爪 回待料高度", "左搬运Z2→AStaionPos.GripLeftWaitZ",
                MainData.LeftCarryZ2, () => AStaionPos.GripLeftWaitZ, "AStaionPos.GripLeftWaitZ"));
            left.Add(BuildStationWaitShortcut(
                "A1 上料 · 2号G2吸头 回待料高度", "左搬运Z3→AStaionPos.G2TipWaitZ",
                MainData.LeftCarryZ3, () => AStaionPos.G2TipWaitZ, "AStaionPos.G2TipWaitZ"));
            left.Add(BuildStationWaitShortcut(
                "A1 上料 · 3号G3吸头 回待料高度", "左搬运Z4→AStaionPos.LensTipWaitZ",
                MainData.LeftCarryZ4, () => AStaionPos.LensTipWaitZ, "AStaionPos.LensTipWaitZ"));

            // ---------- B 侧（右搬运三吸头）----------
            right.Add(BuildStationWaitShortcut(
                "B1 下料 · 1号G3吸头 回待料高度", "右搬运Z1→BStaionPos.LensTipWaitZ",
                MainData.RightCarryZ1, () => BStaionPos.LensTipWaitZ, "BStaionPos.LensTipWaitZ"));
            right.Add(BuildStationWaitShortcut(
                "B1 下料 · 2号成品夹爪 回待料高度", "右搬运Z2→BStaionPos.GripWaitZ",
                MainData.RightCarryZ2, () => BStaionPos.GripWaitZ, "BStaionPos.GripWaitZ"));
            right.Add(BuildStationWaitShortcut(
                "B1 下料 · 3号底盖吸嘴 回待料高度", "右搬运Z3→BStaionPos.CapTipWaitZ",
                MainData.RightCarryZ3, () => BStaionPos.CapTipWaitZ, "BStaionPos.CapTipWaitZ"));
        }

"""
t = t.replace(anchor_region, builder + anchor_region, 1)

# ---------------- 3) RegisterShortcuts：新增列表 + 重排绑定 ----------------
old_call = """            BuildLeftCameraShortcuts(out camLeft);
            BuildRightCameraShortcuts(out camRight);
"""
assert old_call in t
new_call = old_call + """            //===== 2026-12-28 三次改版：Tray 页每个吸嘴各自的「回待料高度」（左 3 / 右 3，对应 nozzleWait*[0..2]）=====
            List<Shortcut> nozzleWaitLeft, nozzleWaitRight;
            BuildNozzleWaitShortcuts(out nozzleWaitLeft, out nozzleWaitRight);
"""
t = t.replace(old_call, new_call, 1)

start_marker = "            // ---- 左工位页（A 转盘）：A3/A4/A5/A6 各工位相机 ----\n"
end_marker = "            Bind(btnRTrayW2, waitRight[1]);\n"
s = t.index(start_marker)
e = t.index(end_marker, s) + len(end_marker)
old_active = t[s:e]
old_lines = [ln for ln in old_active.split("\n") if ln.strip().startswith("Bind(")]

new_block = """            //===== 2026-12-28 三次改版：按工位卡重排 —— 新增 12 个「回待料位」按钮（每工位一个）和 6 个「回待料高度」按钮（每吸嘴一个），
            //      二改的 33 行绑定保留在下面注释里；waitLeft/waitRight 去掉三吸头回等待高度后下标顺延 =====
"""
for ln in old_lines:
    new_block += "            //【修改前原文】" + ln.strip() + "\n"
new_block += """
            // ---- 左工位页（A 转盘）：A3/A4/A5/A6 每工位一张卡 = 拍照位按钮 + 回待料位（waitLeft[1..4]）----
            Bind(btnLA3Cam, camLeft[0]);
            Bind(btnLA3Wait, waitLeft[1]);
            Bind(btnLA4FeedCam, camLeft[1]);
            Bind(btnLA4CheckCam, camLeft[2]);
            Bind(btnLA4Wait, waitLeft[2]);
            Bind(btnLA5UpCam, camLeft[3]);
            Bind(btnLA5DownCam, camLeft[4]);
            Bind(btnLA5Wait, waitLeft[3]);
            Bind(btnLA6Cam, camLeft[5]);
            Bind(btnLA6Wait, waitLeft[4]);

            // ---- 右工位页（B 转盘）：B2/B4/B5/B6/B8 每工位一张卡 = 拍照位按钮 + 回待料位（waitRight[1..5]）----
            Bind(btnRB2Wait, waitRight[1]);
            Bind(btnRB4FeedCam, camRight[0]);
            Bind(btnRB4GuidCam, camRight[1]);
            Bind(btnRB4CheckCam, camRight[2]);
            Bind(btnRB4Wait, waitRight[2]);
            Bind(btnRB5UpCam, camRight[3]);
            Bind(btnRB5DownCam, camRight[4]);
            Bind(btnRB5Wait, waitRight[3]);
            Bind(btnRB6Cam, camRight[5]);
            Bind(btnRB6Wait, waitRight[4]);
            Bind(btnRB8Wait, waitRight[5]);

            // ---- 左右 Tray 盘上料页：三吸嘴卡 = 到拍照位 + 各吸头回待料高度（nozzleWait*[0..2]）；Tray 卡单拍照；安全高度 = wait*[0] ----
            Bind(btnLTray1, photoLeft[0]);
            Bind(btnLTray1Wait, nozzleWaitLeft[0]);
            Bind(btnLTray2, photoLeft[1]);
            Bind(btnLTray2Wait, nozzleWaitLeft[1]);
            Bind(btnLTray3, photoLeft[2]);
            Bind(btnLTray3Wait, nozzleWaitLeft[2]);
            Bind(btnLTrayPhoto, photoLeft[3]);
            Bind(btnLTraySafe, waitLeft[0]);
            Bind(btnRTray1, photoRight[0]);
            Bind(btnRTray1Wait, nozzleWaitRight[0]);
            Bind(btnRTray2, photoRight[1]);
            Bind(btnRTray2Wait, nozzleWaitRight[1]);
            Bind(btnRTray3, photoRight[2]);
            Bind(btnRTray3Wait, nozzleWaitRight[2]);
            Bind(btnRTrayPhoto, photoRight[3]);
            Bind(btnRTraySafe, waitRight[0]);
"""
t = t[:s] + new_block + t[e:]

# ---------------- 4) 文件头注释 ----------------
doc_anchor = "    ///   以及新增的「左右 Tray 盘上料」页（A1 上料 / B1 下料 三吸嘴下相机拍照位 + Tray 盘拍照 + 搬运三吸头等待/安全高度）。\n"
assert doc_anchor in t
doc_add = doc_anchor + """    ///   2026-12-28 三次改版：按工位把「拍照 + 回待料位」合成一张工位卡 —— A3/A4/A5/A6、B2/B4/B5/B6/B8 每工位一张卡，
    ///   卡内按钮 = 该工位全部拍照位 + 一个「回待料位」（Z→该工位 WaitZ）；Tray 页每个吸嘴卡 = 到拍照位 + 回待料高度。
"""
t = t.replace(doc_anchor, doc_add, 1)

open(P, "wb").write(b"\xef\xbb\xbf" + t.replace("\n", "\r\n").encode("utf-8"))
print("patched", P, "old", orig_len, "new", len(t))
