# -*- coding: utf-8 -*-
import io

def patch(path, pairs):
    with io.open(path, 'r', encoding='utf-8-sig', newline='') as f:
        s = f.read()
    old_lines = s.count('\n')
    for old, new in pairs:
        assert old.count('\n') == old.count('\r\n'), 'old not crlf: %r' % old[:60]
        c = s.count(old)
        assert c == 1, 'expected 1 occurrence, got %d for %r' % (c, old[:80])
        s = s.replace(old, new)
    with io.open(path, 'w', encoding='utf-8-sig', newline='') as f:
        f.write(s)
    print(path, 'lines', old_lines, '->', s.count('\n'),
          'CRLF ok', s.count('\n') == s.count('\r\n'),
          'braces', s.count('{') - s.count('}'))

f1 = 'MainCode/02—FormMain/Form_Main.Designer.cs'
pairs1 = [
    # 1. tabControl6 从 MainTabItem_CalbSe2 移除（改为挂进 TabContPnl_AUpDownRelate）
    ("            this.MainTabItem_CalbSe2.Controls.Add(this.tabControl6);\r\n"
     "            this.MainTabItem_CalbSe2.Controls.Add(this.panel_calb);\r\n",
     "            //===== 2026-12-21 修改：tabControl6(左侧/右侧Tray盘上下料二级页)原与 tabControl4 同级重叠挂在标定主页面上，\r\n"
     "            //      且被 tabItem23 跨级引用，导致“上下相机关系标定(多吸头)”页布局错乱、整页黑屏；\r\n"
     "            //      现改为挂进 TabContPnl_AUpDownRelate(tabControl4 自己的多吸头页容器)。旧代码保留在下面注释里 =====\r\n"
     "            //this.MainTabItem_CalbSe2.Controls.Add(this.tabControl6);\r\n"
     "            this.MainTabItem_CalbSe2.Controls.Add(this.panel_calb);\r\n"),

    # 2. 把 tabControl6 加进 TabContPnl_AUpDownRelate
    ("            // TabContPnl_AUpDownRelate\r\n"
     "            // \r\n"
     "            this.TabContPnl_AUpDownRelate.DisabledBackColor = System.Drawing.Color.Empty;\r\n",
     "            // TabContPnl_AUpDownRelate\r\n"
     "            // \r\n"
     "            //===== 2026-12-21 修改：二级 TabControl(tabControl6)挂进多吸头页容器，不再与 tabControl4 同级重叠 =====\r\n"
     "            this.TabContPnl_AUpDownRelate.Controls.Add(this.tabControl6);\r\n"
     "            this.TabContPnl_AUpDownRelate.DisabledBackColor = System.Drawing.Color.Empty;\r\n"),

    # 3. tabControl6 位置
    ("            this.tabControl6.Location = new System.Drawing.Point(0, 37);\r\n"
     "            this.tabControl6.Name = \"tabControl6\";\r\n",
     "            //===== 2026-12-21 修改：tabControl6 改挂进 TabContPnl_AUpDownRelate(1521x697)后，位置/尺寸按容器内布局调整（旧值保留在下面注释里）=====\r\n"
     "            //this.tabControl6.Location = new System.Drawing.Point(0, 37);\r\n"
     "            this.tabControl6.Location = new System.Drawing.Point(0, 2);\r\n"
     "            this.tabControl6.Name = \"tabControl6\";\r\n"),

    # 3b. tabControl6 尺寸
    ("            this.tabControl6.Size = new System.Drawing.Size(1520, 696);\r\n",
     "            //===== 2026-12-21 修改：同上，旧值 1520x696 保留在下面注释里 =====\r\n"
     "            //this.tabControl6.Size = new System.Drawing.Size(1520, 696);\r\n"
     "            this.tabControl6.Size = new System.Drawing.Size(1518, 690);\r\n"),

    # 4. tabItem23 的 AttachedControl 改为自己的容器
    ("            this.tabItem23.AttachedControl = this.TabContPnl_AUpDownRelate1;\r\n",
     "            //===== 2026-12-21 修改：原指向 tabControl6 的子面板 TabContPnl_AUpDownRelate1（跨级挂错），\r\n"
     "            //      改为 tabControl4 自己的多吸头页容器 TabContPnl_AUpDownRelate（旧行保留在下面注释里）=====\r\n"
     "            //this.tabItem23.AttachedControl = this.TabContPnl_AUpDownRelate1;\r\n"
     "            this.tabItem23.AttachedControl = this.TabContPnl_AUpDownRelate;\r\n"),
]

f2 = 'MainCode/05—FormCalibration/GuideTeachFun1/Form_UpDownRelation.Designer.cs'
pairs2 = [
    ("            this.TopMost = true;\r\n",
     "            //===== 2026-12-21 修改：本窗体以 TopLevel=false 嵌入 Tab 页，TopMost=true 是弹出置顶用，嵌入场景属隐患（旧行保留在下面注释里）=====\r\n"
     "            //this.TopMost = true;\r\n"
     "            this.TopMost = false;\r\n"),
]

patch(f1, pairs1)
patch(f2, pairs2)
