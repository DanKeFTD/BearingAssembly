# -*- coding: utf-8 -*-
# 2026-12-25 配套补丁：Control_QuickOpe.cs 改为「设计器静态控件 + 按钮名绑定快捷项」，并新增「拍照 Tray 盘」快捷项
import io, os, re

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1225"
CS = os.path.join(ROOT, "MainCode", "03—FormStation", "Control_QuickOpe.cs")

raw = open(CS, "rb").read()
assert raw[:3] == b"\xef\xbb\xbf", "BOM missing"
txt = raw[3:].decode("utf-8").replace("\r\n", "\n")
orig = txt


def rep(old, new, cnt=1, tag=""):
    global txt
    n = txt.count(old)
    assert n == cnt, "pattern count %d (expect %d) for %s: %r" % (n, cnt, tag, old[:60])
    txt = txt.replace(old, new, cnt)


# ------------------------------------------------------------------ 1) 文件头说明
rep(
    "    /// 界面骨架（页签/分组标题/卡片容器）在 Control_QuickOpe.Designer.cs；\n"
    "    /// 卡片（标题+说明+按钮）在运行时按 BuildLeftShortcuts()/BuildRightShortcuts() 的表生成，\n"
    "    /// 以后加快捷项只需在对应表里补一行。\n",
    "    /// 界面骨架（页签/分组标题/卡片容器）在 Control_QuickOpe.Designer.cs；\n"
    "    //===== 2026-12-25 修改：每张卡片（Panel+标题+说明+按钮+Tray下拉+穴位数字框）都改为在设计器里静态摆好，\n"
    "    //      运行时只按按钮名把快捷项定义绑上去（RegisterShortcuts），不再用代码生成控件（旧说明保留在下面注释里）=====\n"
    "    //【修改前原文】卡片（标题+说明+按钮）在运行时按 BuildLeftShortcuts()/BuildRightShortcuts() 的表生成，\n"
    "    //【修改前原文】以后加快捷项只需在对应表里补一行。\n",
    tag="header",
)

# ------------------------------------------------------------------ 2) 字段：加 按钮名→快捷项 映射
rep(
    "        /// <summary>全部卡片按钮：执行期间统一禁用，防止连点 / 重叠下发</summary>\n"
    "        private readonly List<Button> _shortcutButtons = new List<Button>();\n",
    "        /// <summary>全部卡片按钮：执行期间统一禁用，防止连点 / 重叠下发</summary>\n"
    "        private readonly List<Button> _shortcutButtons = new List<Button>();\n"
    "\n"
    "        /// <summary>按钮控件名 → 快捷项定义（RegisterShortcuts 一次性建立；按钮/标题/Tray下拉/穴位数字框都在设计器里）</summary>\n"
    "        private readonly Dictionary<string, Shortcut> _map = new Dictionary<string, Shortcut>();\n",
    tag="fields",
)

# ------------------------------------------------------------------ 3) 构造：不再生成卡片，只做绑定
rep(
    "            BuildShortcutCards();\n"
    "            MainData.UserLogSetForm += UseLevelSetForm;\n",
    "            //===== 2026-12-25 修改：卡片控件已在设计器里静态摆好，这里只把按钮 ↔ 快捷项定义对上（旧行保留在下面注释里）=====\n"
    "            //BuildShortcutCards();\n"
    "            RegisterShortcuts();\n"
    "            MainData.UserLogSetForm += UseLevelSetForm;\n",
    tag="ctor",
)

# ------------------------------------------------------------------ 4) 替换 #region 卡片生成
s = txt.index("        #region 卡片生成")
e = txt.index("        #endregion", s) + len("        #endregion")
old_region = txt[s:e]
old_lines = old_region.split("\n")
# 旧块内的方法逐行注释保留（region/endregion 行不加）
inner = old_lines[1:-1]
commented = "\n".join(("//" + ln if ln.strip() != "" else "//") for ln in inner)

new_region = '''        #region 按钮绑定（控件全部在设计器里静态摆放，这里只把 按钮 ↔ 快捷项定义 对上）

        //===== 2026-12-25 修改：卡片/标题/说明/按钮/Tray下拉/穴位数字框全部在 Control_QuickOpe.Designer.cs 里静态摆放，
        //      运行时不再用代码生成卡片；原 BuildShortcutCards()/BuildCards() 停用（旧代码保留在本区域末尾注释里）=====
        private void RegisterShortcuts()
        {
            List<Shortcut> photoLeft, waitLeft, photoRight, waitRight;
            BuildLeftShortcuts(out photoLeft, out waitLeft);
            BuildRightShortcuts(out photoRight, out waitRight);

            // 两侧「拍照 Tray 盘」卡片：下拉选 Tray 基准拍照点 + 数字框输穴位号（下拉没选过就默认第 0 项）
            if (cmbLTray.SelectedIndex < 0) cmbLTray.SelectedIndex = 0;
            if (cmbRTray.SelectedIndex < 0) cmbRTray.SelectedIndex = 0;
            photoLeft.Add(BuildTrayPhotoShortcut(true, cmbLTray, numLTray, lblLTrayPhotoT.Text));
            photoRight.Add(BuildTrayPhotoShortcut(false, cmbRTray, numRTray, lblRTrayPhotoT.Text));

            // 按钮与上面 Build*Shortcuts 列表顺序一一对应（照片组最后一项 = Tray 拍照卡）
            Bind(btnLPhoto1, photoLeft[0]);
            Bind(btnLPhoto2, photoLeft[1]);
            Bind(btnLPhoto3, photoLeft[2]);
            Bind(btnLTrayPhoto, photoLeft[3]);
            Bind(btnLWait1, waitLeft[0]);
            Bind(btnLWait2, waitLeft[1]);
            Bind(btnLWait3, waitLeft[2]);
            Bind(btnLWait4, waitLeft[3]);
            Bind(btnLWait5, waitLeft[4]);
            Bind(btnLWait6, waitLeft[5]);

            Bind(btnRPhoto1, photoRight[0]);
            Bind(btnRPhoto2, photoRight[1]);
            Bind(btnRPhoto3, photoRight[2]);
            Bind(btnRTrayPhoto, photoRight[3]);
            Bind(btnRWait1, waitRight[0]);
            Bind(btnRWait2, waitRight[1]);
            Bind(btnRWait3, waitRight[2]);
            Bind(btnRWait4, waitRight[3]);
            Bind(btnRWait5, waitRight[4]);
            Bind(btnRWait6, waitRight[5]);
            Bind(btnRWait7, waitRight[6]);
        }

        /// <summary>把设计器里的按钮登记到映射表，并加入「执行期间统一禁用」的按钮清单</summary>
        private void Bind(Button btn, Shortcut sc)
        {
            if (btn == null || sc == null) return;
            _map[btn.Name] = sc;
            _shortcutButtons.Add(btn);
        }

        /// <summary>所有卡片按钮共用这一个 Click（设计器里每颗按钮都挂到它），按按钮控件名查快捷项定义</summary>
        private void ShortcutButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;
            Shortcut sc;
            if (!_map.TryGetValue(btn.Name, out sc))
            {
                SetStatus($"按钮【{btn.Name}】还没有绑定快捷动作");
                return;
            }
            ExecuteShortcut(sc);
        }

        //===== 以下为旧版「运行时代码生成卡片」的代码，已停用，仅保留备查（恢复时把各行的开头 // 去掉即可）=====
''' + commented + '''
        #endregion'''

txt = txt[:s] + new_region + txt[e:]

# ------------------------------------------------------------------ 5) 在「快捷项构造」region 末尾插入 Tray 拍照快捷项
anchor = "        #region 点击 → 确认 → 后台线程执行"
tray_code = '''        /// <summary>「拍照 Tray 盘」下拉框里的一个选项 = 某个 Tray 的某个基准拍照点</summary>
        private sealed class TrayOption
        {
            public string Name;          // 下拉框显示文字
            public Func<TrayPara> GetTray;
            public int BasePhotoIndex;   // 对应 TrayPara.BasePosList 的下标（基准拍照点）

            public TrayOption(string name, Func<TrayPara> getTray, int basePhotoIndex)
            {
                Name = name;
                GetTray = getTray;
                BasePhotoIndex = basePhotoIndex;
            }
        }

        /// <summary>
        /// 「拍照 Tray 盘」快捷项（左/右各一张）：下拉框选 Tray 的基准拍照点，数字框输穴位号。
        /// 位置算法与自动流程 Tray 拍照完全相同：TrayPara.FindTrayTargetPos(穴位, 基准点下标) 算出 X/Y，
        /// Z = BasePosList[基准点下标].PosZ；运动顺序也照自动流程：先 X/Y 到穴位拍照位，再 Z 下到拍照高度。
        /// 轴：左 = LeftCarryX/Y + LeftCarryZ1；右 = RightCarryX/Y + RightCarryZ4（见 TrayParaNeedConfig / Logic_SubTrayPhoto）。
        /// X/Y 移动前与自动流程同一个放行条件：三个吸头 Z 都高于各自安全高度（CanLeft/RightCarryAutoRun）。
        /// </summary>
        private static Shortcut BuildTrayPhotoShortcut(bool isLeft, ComboBox cmbTray, NumericUpDown numCell, string title)
        {
            // 选项顺序与设计器里 cmbLTray / cmbRTray 的 Items 顺序一致
            TrayOption[] options = isLeft
                ? new TrayOption[]
                {
                    new TrayOption("外壳Tray（A1 上料 · 外壳）", () => MotPara.AShellTray, 0),
                    new TrayOption("镜头Tray（G2 拍照基准点）", () => MotPara.ALensTray, 0),
                    new TrayOption("镜头Tray（G3 拍照基准点）", () => MotPara.ALensTray, 1),
                }
                : new TrayOption[]
                {
                    new TrayOption("成品Tray（G3 下料基准点）", () => MotPara.BProTray, 0),
                    new TrayOption("成品Tray（成品下料拍照基准点）", () => MotPara.BProTray, 1),
                    new TrayOption("底盖Tray（拍照基准点）", () => MotPara.BCapTray, 0),
                };

            YKAxis axisX = isLeft ? MainData.LeftCarryX : MainData.RightCarryX;
            YKAxis axisY = isLeft ? MainData.LeftCarryY : MainData.RightCarryY;
            YKAxis axisZ = isLeft ? MainData.LeftCarryZ1 : MainData.RightCarryZ4;

            // 与自动流程同一个放行条件：三个吸头 Z 都高于各自安全高度才允许 X/Y 移动
            Func<string> carrySafe = () =>
            {
                string reason;
                return isLeft
                    ? (MainProcess.CanLeftCarryAutoRun(out reason) ? "" : reason)
                    : (MainProcess.CanRightCarryAutoRun(out reason) ? "" : reason);
            };
            Func<TrayOption> curOption = () =>
            {
                int idx = cmbTray == null ? 0 : cmbTray.SelectedIndex;
                if (idx < 0 || idx >= options.Length) return null;
                return options[idx];
            };
            Func<int> curCell = () => numCell == null ? 1 : (int)numCell.Value;

            Shortcut sc = new Shortcut();
            sc.Title = title;
            sc.Desc = "选 Tray + 输穴位 → 先 X/Y 到穴位拍照位，再 Z 下到拍照 Z";
            sc.ButtonText = "一键到Tray拍照位";

            sc.Precheck = () =>
            {
                TrayOption opt = curOption();
                if (opt == null) return "请先在下拉框里选择要拍照的 Tray 盘";
                TrayPara tray = opt.GetTray();
                if (tray == null || tray.FeedTray == null) return $"【{opt.Name}】的 Tray 参数没有加载";
                if (tray.BasePosList == null || opt.BasePhotoIndex < 0 || opt.BasePhotoIndex >= tray.BasePosList.Count)
                    return $"【{opt.Name}】的基准拍照点 {opt.BasePhotoIndex} 没配置（BasePosList 越界）";
                int total = tray.FeedTray.RowNo * tray.FeedTray.ColNo;
                if (total <= 0)
                    return $"【{opt.Name}】的行数/列数没配（RowNo={tray.FeedTray.RowNo}, ColNo={tray.FeedTray.ColNo}）";
                int cell = curCell();
                if (cell < 1 || cell > total)
                    return $"穴位号 {cell} 超出范围：【{opt.Name}】共 {tray.FeedTray.RowNo} 行 × {tray.FeedTray.ColNo} 列 = {total} 个穴位（穴位号从 1 起）";

                YKAxis[] axes = new YKAxis[] { axisX, axisY, axisZ };
                for (int i = 0; i < axes.Length; i++)
                {
                    if (axes[i] == null) return "Tray 拍照位需要的轴没有配置";
                    if (!axes[i].m_bHomeDone) return $"【{axes[i].m_strName}】还没有回原点，不能绝对运动到目标位置";
                    if (Alarm.Axis报警[axes[i].m_AxisID]) return $"【{axes[i].m_strName}】处于报警状态，不能运动";
                }

                // 自动流程里 Tray 拍照的 X/Y 用 Left/RightCarryX/Y，放行前要求三个吸头都在安全高度以上
                string safeErr = carrySafe();
                if (safeErr != "") return "搬运机构不满足「三个吸头都高于安全高度」，不能 X/Y 移动：\\r\\n" + safeErr;
                return "";
            };

            sc.GetConfirm = () =>
            {
                TrayOption opt = curOption();
                if (opt == null) throw new ShortcutFailException("请先在下拉框里选择要拍照的 Tray 盘");
                TrayPara tray = opt.GetTray();
                int cell = curCell();
                int total = tray.FeedTray.RowNo * tray.FeedTray.ColNo;
                double x, y, z;
                string posErr;
                if (!TryGetTrayPhotoPos(tray, opt.BasePhotoIndex, cell, out x, out y, out z, out posErr))
                    throw new ShortcutFailException(posErr);

                string baseName = tray.BasePosList[opt.BasePhotoIndex].MatName;
                string s = $"确认执行【{title}】？\\r\\n\\r\\n";
                s += $"Tray：{opt.Name}（基准拍照点 {opt.BasePhotoIndex}：{baseName}）\\r\\n";
                s += $"穴位：{cell} / {total}（{tray.FeedTray.RowNo} 行 × {tray.FeedTray.ColNo} 列，穴位号从 1 起）\\r\\n\\r\\n";
                s += "将按自动流程 Tray 拍照顺序运动（手动速度）：\\r\\n";
                s += $"  1) X / Y 到穴位拍照位：{axisX.m_strName} {F3(axisX.m_NowPosMm)} → {F3(x)}；{axisY.m_strName} {F3(axisY.m_NowPosMm)} → {F3(y)}\\r\\n";
                s += $"  2) 最后 Z 下到拍照高度：{axisZ.m_strName} {F3(axisZ.m_NowPosMm)} → {F3(z)}（BasePosList[{opt.BasePhotoIndex}].PosZ）\\r\\n";
                s += $"\\r\\n位置算法：TrayPara.FindTrayTargetPos(穴位 {cell}, 基准点 {opt.BasePhotoIndex})，与自动流程 Tray 拍照完全相同\\r\\n";
                s += "（X/Y 移动前会再检查：三个吸头 Z 是否都高于各自安全高度，不满足就中止）\\r\\n\\r\\n";
                s += "请确认机构范围内无人、无干涉后点「是」继续。";
                return s;
            };

            sc.Run = log =>
            {
                TrayOption opt = curOption();
                if (opt == null) throw new ShortcutFailException("请先在下拉框里选择要拍照的 Tray 盘");
                TrayPara tray = opt.GetTray();
                int cell = curCell();
                double x, y, z;
                string posErr;
                if (!TryGetTrayPhotoPos(tray, opt.BasePhotoIndex, cell, out x, out y, out z, out posErr))
                    throw new ShortcutFailException(posErr);

                // 与自动流程同一个放行条件：三个吸头 Z 都高于各自安全高度才允许 X/Y 移动
                string unsafeReason = carrySafe();
                if (unsafeReason != "")
                    throw new ShortcutFailException("搬运机构不满足「三个吸头都高于安全高度」，已中止 X/Y 移动：\\r\\n" + unsafeReason);

                string baseName = tray.BasePosList[opt.BasePhotoIndex].MatName;
                int total = tray.FeedTray.RowNo * tray.FeedTray.ColNo;
                Logger.GetInstance().Info(
                    $"[快捷操作] {title} 开始：Tray={tray.FeedTray.MatName} 基准点={opt.BasePhotoIndex}({baseName}) 穴位={cell}/{total} "
                    + $"目标 X={F3(x)} Y={F3(y)} Z={F3(z)}（X/Y: FindTrayTargetPos(穴位,基准点)；Z: BasePosList[{opt.BasePhotoIndex}].PosZ）");

                MoveWaitStep($"第1步：{axisX.m_strName} → {F3(x)}，{axisY.m_strName} → {F3(y)}（Tray 穴位 {cell} 拍照位）", log,
                    new YKAxis[] { axisX, axisY }, new double[] { x, y }, null, 0);
                MoveWaitStep($"第2步：{axisZ.m_strName} 下到 Tray 拍照高度 {F3(z)}（{baseName}）", log,
                    new YKAxis[] { axisZ }, new double[] { z }, null, 0);

                Logger.GetInstance().Info(
                    $"[快捷操作] {title} 完成：{axisX.m_strName}={F3(axisX.m_NowPosMm)} {axisY.m_strName}={F3(axisY.m_NowPosMm)} {axisZ.m_strName}={F3(axisZ.m_NowPosMm)}");
            };
            return sc;
        }

        /// <summary>
        /// Tray 穴位拍照位计算（与自动流程一致）：TrayPara.FindTrayTargetPos(穴位号, 基准点下标) 算出
        /// FeedTray.TargetXArry/TargetYArry[基准点下标]，Z 取 BasePosList[基准点下标].PosZ。
        /// 注意：FindTrayTargetPos 会改写 TrayPara.FeedTray 的 FirstPhotoX/Y 等中间量，自动流程每个周期也是这么调用的。
        /// </summary>
        private static bool TryGetTrayPhotoPos(TrayPara tray, int baseIdx, int cell, out double x, out double y, out double z, out string err)
        {
            x = 0; y = 0; z = 0; err = "";
            if (tray == null || tray.FeedTray == null) { err = "Tray 参数没有加载"; return false; }
            if (tray.BasePosList == null || baseIdx < 0 || baseIdx >= tray.BasePosList.Count)
            {
                err = $"基准拍照点 {baseIdx} 没配置（BasePosList 越界）";
                return false;
            }
            int total = tray.FeedTray.RowNo * tray.FeedTray.ColNo;
            if (total <= 0)
            {
                err = $"Tray 行数/列数没配（RowNo={tray.FeedTray.RowNo}, ColNo={tray.FeedTray.ColNo}）";
                return false;
            }
            if (cell < 1 || cell > total)
            {
                err = $"穴位号 {cell} 超出范围（1~{total}）";
                return false;
            }
            if (!tray.FindTrayTargetPos(cell, baseIdx))
            {
                err = $"【{tray.FeedTray.MatName}】穴位 {cell} 拍照位置计算失败";
                return false;
            }
            if (tray.FeedTray.TargetXArry == null || tray.FeedTray.TargetYArry == null
                || baseIdx >= tray.FeedTray.TargetXArry.Length || baseIdx >= tray.FeedTray.TargetYArry.Length)
            {
                err = "TargetXArry / TargetYArry 数组越界";
                return false;
            }
            x = tray.FeedTray.TargetXArry[baseIdx];
            y = tray.FeedTray.TargetYArry[baseIdx];
            z = tray.BasePosList[baseIdx].PosZ;
            return true;
        }

'''
rep(anchor, tray_code + anchor, tag="insert tray builder")

# 写回 BOM + CRLF
open(CS, "wb").write(b"\xef\xbb\xbf" + txt.replace("\n", "\r\n").encode("utf-8"))
print("patched Control_QuickOpe.cs, lines:", len(txt.split("\n")))
