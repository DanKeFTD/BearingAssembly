# -*- coding: utf-8 -*-
# 2026-12-28 修改 Control_QuickOpe.cs：
#   1) 新增各工位相机拍照位快捷项（A3/A4/A5/A6、B4/B5/B6）并绑定到设计器新按钮
#   2) 新增通用构造 BuildStationPhotoShortcut（Z 先到 WaitZ → X(/Y/R) 到拍照位 → Z 到拍照位）
#   3) 更新文件头注释（只改/加注释，旧说明保留）
import io, os, sys

P = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1228/MainCode/03—FormStation/Control_QuickOpe.cs"
text = io.open(P, "r", encoding="utf-8-sig", newline="").read()
assert "\r\n" in text
orig = text
text = text.replace("\r\n", "\n")

# ---------- 1) 文件头说明补充 ----------
anchor1 = """    /// 安全约定：
"""
add1 = """    /// 三、各工位相机拍照位（2026-12-28 新增，A/B 两侧各 6 张卡）：
    ///   A 转盘：A3 下层涂脂 · 涂脂检测上相机（AEndCapDispenCam，LeftDownGreaseX/Y/Z → A3Glue.UpPhotoX/Y/Z，Z 先到 WaitZ）
    ///           A4 装珠 · 供料/取料复检相机（ABallFeedCheckCam，LeftBallX → A4Ball.FeedPhotoAvoidX，Z=WaitZ）
    ///           A4 装珠 · 装后检测相机（ABallPutCheckCam，LeftBallX → A4Ball.CheckPhotoX，Z=WaitZ；A4 无 CheckPhotoZ）
    ///           A5 组装镜头 · 上相机 / 下相机（AG2PutUpCam / AG2PutDownCam，LeftAssembleX/Y/Z → A5Lens.UpPhotoX/Y/Z、DownPhotoX/Y/Z）
    ///           A6 上层涂脂 · 涂脂上相机（AG2DispenseCam，LeftUpGreaseX → UpPhotoX、Y → 0、Z → UpPhotoZ）
    ///   B 转盘：B4 装珠 · 供料/取料复检相机（BBallFeedCheckCam，RightBallX → B4Ball.FeedPhotoAvoidX，Z=WaitZ）
    ///           B4 装珠 · 引导拍照相机（BBallPutCheckCam 引导，RightBallX/Z → B4Ball.GuidPhotoX/GuidPhotoZ）
    ///           B4 装珠 · 装后检测相机（BBallPutCheckCam 装后检测，RightBallX/Z → B4Ball.CheckPhotoX/CheckPhotoZ）
    ///           B5 组装底盖 · 上相机 / 下相机（BTopCapUpCam / BTopCapDownCam，RightAssembleX/Y/Z[/R] → B5Assembly.UpPhotoX/Y/Z、DownPhotoX/Y/R/Z）
    ///           B6 组装涂胶 · 涂胶上相机（BDispenseCam，RightGlueX → UpPhotoX、Y → 0、Z → UpPhotoZ）
    ///   说明：B7 固化检测（BCrueInspectCam）是固定相机、无运动轴，不做按钮；Tray 相机仍由现有「拍照 Tray 盘」卡覆盖。
    ///   动作顺序与各工位自动流程一致：Z 先到 WaitZ（已高于就不动）→ X(/Y/R) 到拍照位 → Z 下到拍照高度。
    ///
    /// 安全约定：
"""
assert text.count(anchor1) == 1
text = text.replace(anchor1, add1)

# ---------- 2) RegisterShortcuts 增加两个列表与绑定 ----------
anchor2 = """            List<Shortcut> photoLeft, waitLeft, photoRight, waitRight;
            BuildLeftShortcuts(out photoLeft, out waitLeft);
            BuildRightShortcuts(out photoRight, out waitRight);
"""
add2 = """            List<Shortcut> photoLeft, waitLeft, photoRight, waitRight;
            //===== 2026-12-28 修改：新增左右各 6 张「各工位相机拍照位」卡片（A3/A4/A5/A6、B4/B5/B6）=====
            List<Shortcut> camLeft, camRight;
            BuildLeftShortcuts(out photoLeft, out waitLeft);
            BuildRightShortcuts(out photoRight, out waitRight);
            BuildLeftCameraShortcuts(out camLeft);
            BuildRightCameraShortcuts(out camRight);
"""
assert text.count(anchor2) == 1
text = text.replace(anchor2, add2)

anchor3 = """            Bind(btnLTrayPhoto, photoLeft[3]);
            Bind(btnLWait1, waitLeft[0]);
"""
add3 = """            Bind(btnLTrayPhoto, photoLeft[3]);
            //===== 2026-12-28 新增：左工位各工位相机（A3/A4/A5/A6）一键到拍照位 =====
            Bind(btnLA3Cam, camLeft[0]);
            Bind(btnLA4FeedCam, camLeft[1]);
            Bind(btnLA4CheckCam, camLeft[2]);
            Bind(btnLA5UpCam, camLeft[3]);
            Bind(btnLA5DownCam, camLeft[4]);
            Bind(btnLA6Cam, camLeft[5]);
            Bind(btnLWait1, waitLeft[0]);
"""
assert text.count(anchor3) == 1
text = text.replace(anchor3, add3)

anchor4 = """            Bind(btnRTrayPhoto, photoRight[3]);
            Bind(btnRWait1, waitRight[0]);
"""
add4 = """            Bind(btnRTrayPhoto, photoRight[3]);
            //===== 2026-12-28 新增：右工位各工位相机（B4/B5/B6）一键到拍照位 =====
            Bind(btnRB4FeedCam, camRight[0]);
            Bind(btnRB4GuidCam, camRight[1]);
            Bind(btnRB4CheckCam, camRight[2]);
            Bind(btnRB5UpCam, camRight[3]);
            Bind(btnRB5DownCam, camRight[4]);
            Bind(btnRB6Cam, camRight[5]);
            Bind(btnRWait1, waitRight[0]);
"""
assert text.count(anchor4) == 1
text = text.replace(anchor4, add4)

# ---------- 3) BuildLeftCameraShortcuts ----------
anchor5 = """                MainData.LeftUpGreaseZ, () => AStaionPos.A6Grease.WaitZ, "AStaionPos.A6Grease.WaitZ"));
        }

        #endregion
"""
add5 = """                MainData.LeftUpGreaseZ, () => AStaionPos.A6Grease.WaitZ, "AStaionPos.A6Grease.WaitZ"));
        }

        /// <summary>
        /// 左工位（A 转盘）各工位相机拍照位（2026-12-28 新增）：
        ///   A3 涂脂检测上相机、A4 供料/取料复检相机、A4 装后检测相机、A5 组装上/下相机、A6 涂脂上相机。
        /// 目标值与顺序全部照对应工位自动流程（Logic_AutoA3Glue/A4Ball/A5Lens/A6Grease），点击时现读参数。
        /// </summary>
        private static void BuildLeftCameraShortcuts(out List<Shortcut> cams)
        {
            cams = new List<Shortcut>();

            // ---------- A3 下层涂脂 · 涂脂检测上相机（AEndCapDispenCam） ----------
            // 自动流程：Z 在 WaitZ 平移 → X/Y 到 UpPhotoX/Y → Z 下到 UpPhotoZ（Logic_AutoA3Glue Step20~22）
            cams.Add(BuildStationPhotoShortcut(
                "A3 下层涂脂 · 涂脂检测上相机",
                "X/Y/Z→A3Glue.UpPhotoX/Y/Z",
                MainData.LeftDownGreaseX, MainData.LeftDownGreaseY, MainData.LeftDownGreaseZ, null,
                () => AStaionPos.A3Glue.UpPhotoX, () => AStaionPos.A3Glue.UpPhotoY, () => AStaionPos.A3Glue.UpPhotoZ, null,
                () => AStaionPos.A3Glue.WaitZ,
                "AStaionPos.A3Glue.WaitZ",
                "AStaionPos.A3Glue.UpPhotoX / UpPhotoY / UpPhotoZ；相机 AEndCapDispenCam（涂脂引导+检测）"));

            // ---------- A4 装珠 · 供料/取料复检相机（ABallFeedCheckCam） ----------
            // 自动流程：Z 在 WaitZ → LeftBallX 到 FeedPhotoAvoidX → 触发 ABallFeedCheckCam（Logic_AutoA4Ball Step6~7）
            cams.Add(BuildStationPhotoShortcut(
                "A4 装珠 · 供料/取料复检相机",
                "X→FeedPhotoAvoidX，Z→WaitZ",
                MainData.LeftBallX, null, MainData.LeftBallZ, null,
                () => AStaionPos.A4Ball.FeedPhotoAvoidX, null, () => AStaionPos.A4Ball.WaitZ, null,
                () => AStaionPos.A4Ball.WaitZ,
                "AStaionPos.A4Ball.WaitZ",
                "AStaionPos.A4Ball.FeedPhotoAvoidX（拍照避让X，自动流程供料复检就停在这里触发拍照）；相机 ABallFeedCheckCam（供料检测/取料后复检）"));

            // ---------- A4 装珠 · 装后检测相机（ABallPutCheckCam） ----------
            // 自动流程：Z 在 WaitZ → LeftBallX 到 CheckPhotoX → 触发 ABallPutCheckCam（Logic_AutoA4Ball Step15~16）
            cams.Add(BuildStationPhotoShortcut(
                "A4 装珠 · 装后检测相机",
                "X→CheckPhotoX，Z→WaitZ",
                MainData.LeftBallX, null, MainData.LeftBallZ, null,
                () => AStaionPos.A4Ball.CheckPhotoX, null, () => AStaionPos.A4Ball.WaitZ, null,
                () => AStaionPos.A4Ball.WaitZ,
                "AStaionPos.A4Ball.WaitZ",
                "AStaionPos.A4Ball.CheckPhotoX + WaitZ（A4BallPos 无 CheckPhotoZ，自动流程 Z 停在 WaitZ）；相机 ABallPutCheckCam（装珠后检测）"));

            // ---------- A5 组装镜头 · 上相机（AG2PutUpCam） ----------
            // 自动流程：LeftAssembleX/Y 到 UpPhotoX/Y → LeftAssembleZ 到 UpPhotoZ（Logic_AutoA5Lens Step9~11）
            cams.Add(BuildStationPhotoShortcut(
                "A5 组装镜头 · 上相机（G2）",
                "X/Y/Z→A5Lens.UpPhotoX/Y/Z",
                MainData.LeftAssembleX, MainData.LeftAssembleY, MainData.LeftAssembleZ, null,
                () => AStaionPos.A5Lens.UpPhotoX, () => AStaionPos.A5Lens.UpPhotoY, () => AStaionPos.A5Lens.UpPhotoZ, null,
                () => AStaionPos.A5Lens.WaitZ,
                "AStaionPos.A5Lens.WaitZ",
                "AStaionPos.A5Lens.UpPhotoX / UpPhotoY / UpPhotoZ；相机 AG2PutUpCam（G2组装上相机）"));

            // ---------- A5 组装镜头 · 下相机（AG2PutDownCam） ----------
            // 自动流程：LeftAssembleX/Y 到 DownPhotoX/Y → LeftAssembleZ 到 DownPhotoZ（Logic_AutoA5Lens Step20~22）
            cams.Add(BuildStationPhotoShortcut(
                "A5 组装镜头 · 下相机（G2）",
                "X/Y/Z→A5Lens.DownPhotoX/Y/Z",
                MainData.LeftAssembleX, MainData.LeftAssembleY, MainData.LeftAssembleZ, null,
                () => AStaionPos.A5Lens.DownPhotoX, () => AStaionPos.A5Lens.DownPhotoY, () => AStaionPos.A5Lens.DownPhotoZ, null,
                () => AStaionPos.A5Lens.WaitZ,
                "AStaionPos.A5Lens.WaitZ",
                "AStaionPos.A5Lens.DownPhotoX / DownPhotoY / DownPhotoZ；相机 AG2PutDownCam（G2组装下相机）"));

            // ---------- A6 上层涂脂 · 涂脂上相机（AG2DispenseCam） ----------
            // 自动流程：检测段（Logic_AutoA6Grease Step20）X→UpPhotoX、Y→0、Z 先在 WaitZ 再下到 UpPhotoZ；A6GreasePos 没有 UpPhotoY
            cams.Add(BuildStationPhotoShortcut(
                "A6 上层涂脂 · 涂脂上相机",
                "X→UpPhotoX，Y→0，Z→UpPhotoZ",
                MainData.LeftUpGreaseX, MainData.LeftUpGreaseY, MainData.LeftUpGreaseZ, null,
                () => AStaionPos.A6Grease.UpPhotoX, () => 0.0, () => AStaionPos.A6Grease.UpPhotoZ, null,
                () => AStaionPos.A6Grease.WaitZ,
                "AStaionPos.A6Grease.WaitZ",
                "AStaionPos.A6Grease.UpPhotoX / UpPhotoZ（A6GreasePos 无 UpPhotoY，照自动流程检测段 Step20 把 Y 回 0）；相机 AG2DispenseCam（涂脂上相机）"));
        }

        #endregion
"""
assert text.count(anchor5) == 1
text = text.replace(anchor5, add5)

# ---------- 4) BuildRightCameraShortcuts ----------
anchor6 = """                MainData.RightSemiFlipZ, () => BStaionPos.B8Filp.WaitZ, "BStaionPos.B8Filp.WaitZ"));
        }

        #endregion
"""
add6 = """                MainData.RightSemiFlipZ, () => BStaionPos.B8Filp.WaitZ, "BStaionPos.B8Filp.WaitZ"));
        }

        /// <summary>
        /// 右工位（B 转盘）各工位相机拍照位（2026-12-28 新增）：
        ///   B4 供料/取料复检相机、B4 引导拍照相机、B4 装后检测相机、B5 组装上/下相机、B6 涂胶上相机。
        /// 目标值与顺序全部照对应工位自动流程（Logic_AutoB4Ball/B5Assembly/B6Grease），点击时现读参数。
        /// </summary>
        private static void BuildRightCameraShortcuts(out List<Shortcut> cams)
        {
            cams = new List<Shortcut>();

            // ---------- B4 装珠 · 供料/取料复检相机（BBallFeedCheckCam） ----------
            // 自动流程：Z 在 WaitZ → RightBallX 到 FeedPhotoAvoidX → 触发 BBallFeedCheckCam（Logic_AutoB4Ball Step6~7）
            cams.Add(BuildStationPhotoShortcut(
                "B4 装珠 · 供料/取料复检相机",
                "X→FeedPhotoAvoidX，Z→WaitZ",
                MainData.RightBallX, null, MainData.RightBallZ, null,
                () => BStaionPos.B4Ball.FeedPhotoAvoidX, null, () => BStaionPos.B4Ball.WaitZ, null,
                () => BStaionPos.B4Ball.WaitZ,
                "BStaionPos.B4Ball.WaitZ",
                "BStaionPos.B4Ball.FeedPhotoAvoidX（拍照避让X，自动流程供料复检就停在这里触发拍照）+ WaitZ；相机 BBallFeedCheckCam（供料检测/取料后复检）"));

            // ---------- B4 装珠 · 引导拍照相机（BBallPutCheckCam 引导） ----------
            // 自动流程：RightBallX 到 GuidPhotoX（Z 在 WaitZ）→ RightBallZ 下到 GuidPhotoZ → 触发 BBallPutCheckCam 引导（Logic_AutoB4Ball Step10~12）
            cams.Add(BuildStationPhotoShortcut(
                "B4 装珠 · 引导拍照相机",
                "X→GuidPhotoX，Z→GuidPhotoZ",
                MainData.RightBallX, null, MainData.RightBallZ, null,
                () => BStaionPos.B4Ball.GuidPhotoX, null, () => BStaionPos.B4Ball.GuidPhotoZ, null,
                () => BStaionPos.B4Ball.WaitZ,
                "BStaionPos.B4Ball.WaitZ",
                "BStaionPos.B4Ball.GuidPhotoX / GuidPhotoZ；相机 BBallPutCheckCam（装珠子检引导）"));

            // ---------- B4 装珠 · 装后检测相机（BBallPutCheckCam 装后检测） ----------
            // 自动流程 Step30 只动 RightBallX→CheckPhotoX（Z 停在 WaitZ）；B4BallPos 另有 CheckPhotoZ 示教值（现场≈WaitZ），这里一并送过去
            cams.Add(BuildStationPhotoShortcut(
                "B4 装珠 · 装后检测相机",
                "X→CheckPhotoX，Z→CheckPhotoZ",
                MainData.RightBallX, null, MainData.RightBallZ, null,
                () => BStaionPos.B4Ball.CheckPhotoX, null, () => BStaionPos.B4Ball.CheckPhotoZ, null,
                () => BStaionPos.B4Ball.WaitZ,
                "BStaionPos.B4Ball.WaitZ",
                "BStaionPos.B4Ball.CheckPhotoX / CheckPhotoZ（自动流程装后检测只动X、Z停在WaitZ；这里按参数表把Z送到CheckPhotoZ，现场两者同值）；相机 BBallPutCheckCam（装珠后检测）"));

            // ---------- B5 组装底盖 · 上相机（BTopCapUpCam） ----------
            // 自动流程：RightAssembleX/Y 到 UpPhotoX/Y → RightAssembleZ 到 UpPhotoZ（Logic_AutoB5Assembly Step1~3）
            cams.Add(BuildStationPhotoShortcut(
                "B5 组装底盖 · 上相机",
                "X/Y/Z→B5Assembly.UpPhotoX/Y/Z",
                MainData.RightAssembleX, MainData.RightAssembleY, MainData.RightAssembleZ, null,
                () => BStaionPos.B5Assembly.UpPhotoX, () => BStaionPos.B5Assembly.UpPhotoY, () => BStaionPos.B5Assembly.UpPhotoZ, null,
                () => BStaionPos.B5Assembly.WaitZ,
                "BStaionPos.B5Assembly.WaitZ",
                "BStaionPos.B5Assembly.UpPhotoX / UpPhotoY / UpPhotoZ；相机 BTopCapUpCam（组装上相机）"));

            // ---------- B5 组装底盖 · 下相机（BTopCapDownCam，X/Y/R 与 Z） ----------
            // 自动流程：RightAssembleX/Y/R 到 DownPhotoX/Y/R → RightAssembleZ 到 DownPhotoZ（Logic_AutoB5Assembly Step30~31）
            cams.Add(BuildStationPhotoShortcut(
                "B5 组装底盖 · 下相机（含R）",
                "X/Y/R/Z→DownPhotoX/Y/R/Z",
                MainData.RightAssembleX, MainData.RightAssembleY, MainData.RightAssembleZ,
                RActor.Axis(MainData.RightAssembleR),
                () => BStaionPos.B5Assembly.DownPhotoX, () => BStaionPos.B5Assembly.DownPhotoY, () => BStaionPos.B5Assembly.DownPhotoZ,
                () => BStaionPos.B5Assembly.DownPhotoR,
                () => BStaionPos.B5Assembly.WaitZ,
                "BStaionPos.B5Assembly.WaitZ",
                "BStaionPos.B5Assembly.DownPhotoX / DownPhotoY / DownPhotoR / DownPhotoZ；相机 BTopCapDownCam（组装下相机）"));

            // ---------- B6 组装涂胶 · 涂胶上相机（BDispenseCam） ----------
            // 自动流程：Step6 引导 X→UpPhotoX、Z 先到 WaitZ 再下到 UpPhotoZ；Step17 收尾把 Y 回 0；B6GreasePos 没有 UpPhotoY
            cams.Add(BuildStationPhotoShortcut(
                "B6 组装涂胶 · 涂胶上相机",
                "X→UpPhotoX，Y→0，Z→UpPhotoZ",
                MainData.RightGlueX, MainData.RightGlueY, MainData.RightGlueZ, null,
                () => BStaionPos.B6Grease.UpPhotoX, () => 0.0, () => BStaionPos.B6Grease.UpPhotoZ, null,
                () => BStaionPos.B6Grease.WaitZ,
                "BStaionPos.B6Grease.WaitZ",
                "BStaionPos.B6Grease.UpPhotoX / UpPhotoZ（B6GreasePos 无 UpPhotoY，照自动流程 Step17 把 Y 回 0）；相机 BDispenseCam（点胶上引导）"));
        }

        #endregion
"""
assert text.count(anchor6) == 1
text = text.replace(anchor6, add6)

# ---------- 5) BuildStationPhotoShortcut ----------
anchor7 = """            return sc;
        }

        #endregion

        /// <summary>「拍照 Tray 盘」下拉框里的一个选项 = 某个 Tray 的某个基准拍照点</summary>
"""
add7 = """            return sc;
        }

        /// <summary>
        /// 「各工位相机拍照位」快捷项（2026-12-28 新增）：顺序与各工位自动流程一致（手动速度）——
        ///   ① Z 先到 WaitZ（当前已高于它就不动，避免抬 Z 轴时把 Z 往下压）
        ///   ② X（/Y/R，按工位传 null 表示该轴没有/不动）到拍照 X/Y/R
        ///   ③ Z 下到拍照高度。
        /// 与 BuildPhotoShortcut 的区别：不带「搬运三吸头安全高度」放行条件（这些是各工位自己的轴，不是搬运轴），
        /// 且 Y / R 都可以缺省（A4 只有 X/Z、B4 只有 X/Z、B5 下相机带 R）。
        /// getPhotoX/getPhotoY/getPhotoZ/getPhotoR 传 null 表示对应轴不参与（axisY 为 null 时 getPhotoY 不用传）；
        /// actorR 为 null 时 getPhotoR 不用传。
        /// </summary>
        private static Shortcut BuildStationPhotoShortcut(
            string title, string desc,
            YKAxis axisX, YKAxis axisY, YKAxis axisZ, RActor actorR,
            Func<double> getPhotoX, Func<double> getPhotoY, Func<double> getPhotoZ, Func<double> getPhotoR,
            Func<double> getWaitZ,
            string waitZSource, string photoSource)
        {
            Shortcut sc = new Shortcut();
            sc.Title = title;
            sc.Desc = desc;
            sc.ButtonText = "一键到拍照位";

            bool hasY = axisY != null;
            bool hasR = actorR != null;

            sc.Precheck = () =>
            {
                YKAxis[] axes = hasY ? new YKAxis[] { axisX, axisY, axisZ } : new YKAxis[] { axisX, axisZ };
                for (int i = 0; i < axes.Length; i++)
                {
                    if (axes[i] == null) return "拍照位需要的轴没有配置";
                    if (!axes[i].m_bHomeDone) return $"【{axes[i].m_strName}】还没有回原点，不能绝对运动到目标位置";
                    if (Alarm.Axis报警[axes[i].m_AxisID]) return $"【{axes[i].m_strName}】处于报警状态，不能运动";
                }
                if (hasR)
                {
                    string rErr = actorR.NotReadyReason();
                    if (rErr != "") return rErr;
                    if (actorR.HasAlarm) return $"【{actorR.Name}】处于报警状态，不能运动";
                }
                if (getPhotoX == null || getPhotoZ == null || getWaitZ == null)
                    return "拍照位参数读取器没有配置（快捷项定义不完整）";
                return "";
            };

            sc.GetConfirm = () =>
            {
                double px = getPhotoX();
                double py = hasY ? getPhotoY() : 0;
                double pz = getPhotoZ();
                double pr = hasR ? getPhotoR() : 0;
                double wz = getWaitZ();

                string s = $"确认执行【{title}】？\\r\\n\\r\\n";
                s += "将按该工位自动流程顺序运动（手动速度）：\\r\\n";
                s += $"  1) 先抬 Z：{axisZ.m_strName} {F3(axisZ.m_NowPosMm)} → 等待高度 {F3(wz)}（{waitZSource}；当前已高于它就不动）\\r\\n";
                string xy = $"  2) X / Y 到拍照位：{axisX.m_strName} {F3(axisX.m_NowPosMm)} → {F3(px)}";
                if (hasY) xy += $"；{axisY.m_strName} {F3(axisY.m_NowPosMm)} → {F3(py)}";
                if (hasR) xy += $"；{actorR.Name} {F3(actorR.Now)} → {F3(pr)}";
                s += xy + "\\r\\n";
                s += $"  3) 最后下 Z：{axisZ.m_strName} {F3(axisZ.m_NowPosMm)} → 拍照高度 {F3(pz)}\\r\\n";
                s += $"\\r\\n拍照位来源：{photoSource}\\r\\n";
                s += "请确认机构范围内无人、无干涉后点「是」继续。";
                return s;
            };

            sc.Run = log =>
            {
                double px = getPhotoX();
                double py = hasY ? getPhotoY() : 0;
                double pz = getPhotoZ();
                double pr = hasR ? getPhotoR() : 0;
                double wz = getWaitZ();

                string targetText = $"X={F3(px)}" + (hasY ? $" Y={F3(py)}" : " Y=不动") + $" Z={F3(pz)}" + (hasR ? $" R={F3(pr)}" : "");
                Logger.GetInstance().Info(
                    $"[快捷操作] {title} 开始：{targetText}（{photoSource}；等待高度={F3(wz)} {waitZSource}）");

                // 第 1 步：Z 先到等待高度（已高于等待高度就保持不动，避免反过来往下走）
                if (axisZ.m_NowPosMm < wz - MinTol)
                {
                    MoveWaitStep($"第1步：{axisZ.m_strName} 抬到等待高度 {F3(wz)}", log,
                        new YKAxis[] { axisZ }, new double[] { wz }, null, 0);
                }
                else
                {
                    log($"第1步：{axisZ.m_strName} 已在等待高度以上（当前 {F3(axisZ.m_NowPosMm)} ≥ {F3(wz)}），保持不动");
                }

                // 第 2 步：X（/Y/R）到拍照位（Z 在等待高度平移，与自动流程一致）
                List<YKAxis> xyAxes = new List<YKAxis>();
                List<double> xyTargets = new List<double>();
                xyAxes.Add(axisX); xyTargets.Add(px);
                string xyDesc = $"第2步：{axisX.m_strName} → 拍照 X {F3(px)}";
                if (hasY)
                {
                    xyAxes.Add(axisY); xyTargets.Add(py);
                    xyDesc += $"，{axisY.m_strName} → 拍照 Y {F3(py)}";
                }
                if (hasR) xyDesc += $"，{actorR.Name} → 拍照 R {F3(pr)}";
                MoveWaitStep(xyDesc, log, xyAxes.ToArray(), xyTargets.ToArray(), hasR ? actorR : null, pr);

                // 第 3 步：Z 下到拍照高度
                MoveWaitStep($"第3步：{axisZ.m_strName} 下到拍照高度 {F3(pz)}", log,
                    new YKAxis[] { axisZ }, new double[] { pz }, null, 0);

                string done = $"[快捷操作] {title} 完成：{axisX.m_strName}={F3(axisX.m_NowPosMm)}";
                if (hasY) done += $" {axisY.m_strName}={F3(axisY.m_NowPosMm)}";
                done += $" {axisZ.m_strName}={F3(axisZ.m_NowPosMm)}";
                if (hasR) done += $" {actorR.Name}={F3(actorR.Now)}";
                Logger.GetInstance().Info(done);
            };
            return sc;
        }

        #endregion

        /// <summary>「拍照 Tray 盘」下拉框里的一个选项 = 某个 Tray 的某个基准拍照点</summary>
"""
assert text.count(anchor7) == 1
text = text.replace(anchor7, add7)

out = text.replace("\n", "\r\n")
io.open(P, "w", encoding="utf-8-sig", newline="").write(out)
print("patched", P, "lines", out.count("\r\n"), "delta bytes", len(out) - len(orig))
