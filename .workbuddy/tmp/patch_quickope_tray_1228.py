# -*- coding: utf-8 -*-
# 2026-12-28 二次改版：改 Control_QuickOpe.cs
#   1) RegisterShortcuts 绑定按 3 个页签重排（旧绑定行注释保留）；
#   2) SetStatus 同步刷新新增的 lblStatusTray；
#   3) 文件头 XML 注释补「左右 Tray 盘上料」页说明。
import io

P = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1228/MainCode/03—FormStation/Control_QuickOpe.cs"
t = open(P, "rb").read().decode("utf-8-sig").replace("\r\n", "\n")
orig_len = len(t)

# ---------------- 1) 绑定重排 ----------------
start = t.index("            // 按钮与上面 Build*Shortcuts 列表顺序一一对应（照片组最后一项 = Tray 拍照卡）")
end_marker = "            Bind(btnRWait7, waitRight[6]);\n        }\n"
end = t.index(end_marker) + len(end_marker)

old_block = t[start:end]
old_lines = old_block.split("\n")
old_bind_lines = [ln for ln in old_lines if ln.strip().startswith("Bind(")]

new_block = """            // 按钮与上面 Build*Shortcuts 列表顺序一一对应（照片组最后一项 = Tray 拍照卡）
            //===== 2026-12-28 二次改版：绑定按 3 个页签重排 —— 左/右工位页只留各工位相机 + 工位 Z 等待位；
            //      三吸嘴下相机拍照位、Tray 盘拍照、搬运三吸头等待/安全高度挪到新页「左右 Tray 盘上料」。
            //      旧绑定（三吸嘴+Tray 绑在左/右工位页、三吸头等待/安全在 wait[0]/wait[1]）保留在下面注释里 =====
"""
for ln in old_bind_lines:
    new_block += "            //【修改前原文】" + ln + "\n"
new_block += """
            // ---- 左工位页（A 转盘）：A3/A4/A5/A6 各工位相机 ----
            Bind(btnLA3Cam, camLeft[0]);
            Bind(btnLA4FeedCam, camLeft[1]);
            Bind(btnLA4CheckCam, camLeft[2]);
            Bind(btnLA5UpCam, camLeft[3]);
            Bind(btnLA5DownCam, camLeft[4]);
            Bind(btnLA6Cam, camLeft[5]);
            // ---- 左工位页：各工位 Z 回等待位（waitLeft 下标 2~5 = A3/A4/A5/A6；0/1 是三吸头等待/安全，已挪到 Tray 页）----
            Bind(btnLWait1, waitLeft[2]);
            Bind(btnLWait2, waitLeft[3]);
            Bind(btnLWait3, waitLeft[4]);
            Bind(btnLWait4, waitLeft[5]);

            // ---- 右工位页（B 转盘）：B4/B5/B6 各工位相机 ----
            Bind(btnRB4FeedCam, camRight[0]);
            Bind(btnRB4GuidCam, camRight[1]);
            Bind(btnRB4CheckCam, camRight[2]);
            Bind(btnRB5UpCam, camRight[3]);
            Bind(btnRB5DownCam, camRight[4]);
            Bind(btnRB6Cam, camRight[5]);
            // ---- 右工位页：各工位 Z 回等待位（waitRight 下标 2~6 = B2/B4/B5/B6/B8；0/1 是三吸头等待/安全，已挪到 Tray 页）----
            Bind(btnRWait1, waitRight[2]);
            Bind(btnRWait2, waitRight[3]);
            Bind(btnRWait3, waitRight[4]);
            Bind(btnRWait4, waitRight[5]);
            Bind(btnRWait5, waitRight[6]);

            // ---- 左右 Tray 盘上料页（A 侧）：三吸嘴下相机拍照位 + Tray 盘拍照 + 搬运三吸头等待/安全高度 ----
            Bind(btnLTray1, photoLeft[0]);
            Bind(btnLTray2, photoLeft[1]);
            Bind(btnLTray3, photoLeft[2]);
            Bind(btnLTrayPhoto, photoLeft[3]);
            Bind(btnLTrayW1, waitLeft[0]);
            Bind(btnLTrayW2, waitLeft[1]);
            // ---- 左右 Tray 盘上料页（B 侧）----
            Bind(btnRTray1, photoRight[0]);
            Bind(btnRTray2, photoRight[1]);
            Bind(btnRTray3, photoRight[2]);
            Bind(btnRTrayPhoto, photoRight[3]);
            Bind(btnRTrayW1, waitRight[0]);
            Bind(btnRTrayW2, waitRight[1]);
        }
"""
t = t[:start] + new_block + t[end:]

# ---------------- 2) SetStatus ----------------
old_set = """        private void SetStatus(string text)
        {
            lblStatusLeft.Text = "状态：" + text;
            lblStatusRight.Text = "状态：" + text;
        }"""
new_set = """        private void SetStatus(string text)
        {
            lblStatusLeft.Text = "状态：" + text;
            lblStatusRight.Text = "状态：" + text;
            //===== 2026-12-28 二次改版：新增「左右 Tray 盘上料」页，状态栏同步刷新（上面两行不动）=====
            lblStatusTray.Text = "状态：" + text;
        }"""
assert old_set in t
t = t.replace(old_set, new_set, 1)

# ---------------- 3) 文件头 XML 注释 ----------------
old_doc = "    /// 界面骨架（页签/分组标题/卡片容器）在 Control_QuickOpe.Designer.cs；\n"
new_doc = old_doc + """    ///   2026-12-28 二次改版：页签拆成 3 个 —— 左工位页 / 右工位页（各工位相机拍照位 + 工位 Z 回等待位），
    ///   以及新增的「左右 Tray 盘上料」页（A1 上料 / B1 下料 三吸嘴下相机拍照位 + Tray 盘拍照 + 搬运三吸头等待/安全高度）。
"""
assert old_doc in t
t = t.replace(old_doc, new_doc, 1)

open(P, "wb").write(b"\xef\xbb\xbf" + t.replace("\n", "\r\n").encode("utf-8"))
print("patched", P, "old", orig_len, "new", len(t))
