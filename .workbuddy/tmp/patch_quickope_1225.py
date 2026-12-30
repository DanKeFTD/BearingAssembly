# -*- coding: utf-8 -*-
"""
2026-12-25 给「气缸操作」加一个同级页签「快捷操作」：
  1) BearingAssembyMachine.csproj：加 Control_QuickOpe.cs / .Designer.cs 两个 Compile 项
  2) Form_Main.Designer.cs：tabControl2 上加 Tab_QuickCtrl + tabItem_QuickCtrl
  3) Form_Main.cs：创建并嵌入 _formControlQuickOpe
所有改动只做“新增”，不改动旧代码；读 UTF-8(带BOM)、写回 UTF-8(带BOM) + CRLF。
"""
import io, os, sys

ROOT = r"E:\1.项目\1、轴承组装机\BeraringAssmblyMathine1225\MainCode"

def load(path):
    with io.open(path, "r", encoding="utf-8-sig", newline="") as f:
        return f.read()

def save(path, text):
    with io.open(path, "w", encoding="utf-8-sig", newline="") as f:
        f.write(text)

def replace_once(text, old, new, tag):
    old_n = old.replace("\r\n", "\n")
    new_n = new.replace("\r\n", "\n")
    t_n = text.replace("\r\n", "\n")
    cnt = t_n.count(old_n)
    if cnt != 1:
        raise SystemExit("[FAIL] %s: 匹配到 %d 处（应为 1）" % (tag, cnt))
    out = t_n.replace(old_n, new_n, 1)
    return out.replace("\n", "\r\n")

def crlf(s):
    return s.replace("\r\n", "\n").replace("\n", "\r\n")

# ---------------------------------------------------------------- 1) csproj
p = os.path.join(ROOT, "BearingAssembyMachine.csproj")
t = load(p)
old = '''    <Compile Include="03—FormStation\\Control_Cyl.Designer.cs">
      <DependentUpon>Control_Cyl.cs</DependentUpon>
    </Compile>
'''
new = old + '''    <!--===== 2026-12-25 新增：快捷操作页（上下料下相机拍照位 + 各工位等待位/安全高度）=====-->
    <Compile Include="03—FormStation\\Control_QuickOpe.cs">
      <SubType>UserControl</SubType>
    </Compile>
    <Compile Include="03—FormStation\\Control_QuickOpe.Designer.cs">
      <DependentUpon>Control_QuickOpe.cs</DependentUpon>
    </Compile>
'''
t = replace_once(t, crlf(old), crlf(new), "csproj Compile")
save(p, t)
print("[OK] csproj")

# ---------------------------------------------------------------- 2) Form_Main.Designer.cs
p = os.path.join(ROOT, "02—FormMain", "Form_Main.Designer.cs")
t = load(p)

old = '''            this.Tab_CylCtrl = new DevComponents.DotNetBar.TabControlPanel();
            this.tabItem19 = new DevComponents.DotNetBar.TabItem(this.components);
'''
new = '''            this.Tab_CylCtrl = new DevComponents.DotNetBar.TabControlPanel();
            this.tabItem19 = new DevComponents.DotNetBar.TabItem(this.components);
            //===== 2026-12-25 新增：快捷操作页（与气缸操作同级的页签）=====
            this.Tab_QuickCtrl = new DevComponents.DotNetBar.TabControlPanel();
            this.tabItem_QuickCtrl = new DevComponents.DotNetBar.TabItem(this.components);
'''
t = replace_once(t, crlf(old), crlf(new), "Designer new")

old = '''            this.tabControl2.Controls.Add(this.Tab_CylCtrl);
'''
new = '''            this.tabControl2.Controls.Add(this.Tab_CylCtrl);
            //===== 2026-12-25 新增：快捷操作页签（排在气缸操作后面）=====
            this.tabControl2.Controls.Add(this.Tab_QuickCtrl);
'''
t = replace_once(t, crlf(old), crlf(new), "Designer Controls.Add")

old = '''            this.tabControl2.Tabs.Add(this.tabItem19);
'''
new = '''            this.tabControl2.Tabs.Add(this.tabItem19);
            //===== 2026-12-25 新增：快捷操作页签 =====
            this.tabControl2.Tabs.Add(this.tabItem_QuickCtrl);
'''
t = replace_once(t, crlf(old), crlf(new), "Designer Tabs.Add")

old = '''            // tabItem19
            // 
            this.tabItem19.AttachedControl = this.Tab_CylCtrl;
            this.tabItem19.Name = "tabItem19";
            this.tabItem19.Text = "气缸操作";
            // 
            // MainTabItem_CalbSet
'''
new = '''            // tabItem19
            // 
            this.tabItem19.AttachedControl = this.Tab_CylCtrl;
            this.tabItem19.Name = "tabItem19";
            this.tabItem19.Text = "气缸操作";
            // 
            // Tab_QuickCtrl
            // 
            //===== 2026-12-25 新增：快捷操作页签（属性照 Tab_CylCtrl 抄，外框色按左工位蓝底）=====
            this.Tab_QuickCtrl.DisabledBackColor = System.Drawing.Color.Empty;
            this.Tab_QuickCtrl.Font = new System.Drawing.Font("宋体", 9F);
            this.Tab_QuickCtrl.Location = new System.Drawing.Point(0, 27);
            this.Tab_QuickCtrl.Name = "Tab_QuickCtrl";
            this.Tab_QuickCtrl.Padding = new System.Windows.Forms.Padding(1);
            this.Tab_QuickCtrl.Size = new System.Drawing.Size(1755, 700);
            this.Tab_QuickCtrl.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(233)))), ((int)(((byte)(247)))));
            this.Tab_QuickCtrl.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(248)))), ((int)(((byte)(253)))));
            this.Tab_QuickCtrl.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.Tab_QuickCtrl.Style.BorderColor.Color = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(97)))), ((int)(((byte)(156)))));
            this.Tab_QuickCtrl.Style.BorderSide = ((DevComponents.DotNetBar.eBorderSide)(((DevComponents.DotNetBar.eBorderSide.Left | DevComponents.DotNetBar.eBorderSide.Right) 
            | DevComponents.DotNetBar.eBorderSide.Bottom)));
            this.Tab_QuickCtrl.Style.GradientAngle = 90;
            this.Tab_QuickCtrl.TabIndex = 57;
            this.Tab_QuickCtrl.TabItem = this.tabItem_QuickCtrl;
            // 
            // tabItem_QuickCtrl
            // 
            this.tabItem_QuickCtrl.AttachedControl = this.Tab_QuickCtrl;
            this.tabItem_QuickCtrl.Name = "tabItem_QuickCtrl";
            this.tabItem_QuickCtrl.Text = "快捷操作";
            // 
            // MainTabItem_CalbSet
'''
t = replace_once(t, crlf(old), crlf(new), "Designer props")

old = '''        private DevComponents.DotNetBar.TabControlPanel Tab_CylCtrl;
        private DevComponents.DotNetBar.TabItem tabItem19;
'''
new = '''        private DevComponents.DotNetBar.TabControlPanel Tab_CylCtrl;
        private DevComponents.DotNetBar.TabItem tabItem19;
        //===== 2026-12-25 新增：快捷操作页签 =====
        private DevComponents.DotNetBar.TabControlPanel Tab_QuickCtrl;
        private DevComponents.DotNetBar.TabItem tabItem_QuickCtrl;
'''
t = replace_once(t, crlf(old), crlf(new), "Designer fields")
save(p, t)
print("[OK] Form_Main.Designer.cs")

# ---------------------------------------------------------------- 3) Form_Main.cs
p = os.path.join(ROOT, "02—FormMain", "Form_Main.cs")
t = load(p)

old = '''        private Control_Cyl _formControlCyl;
'''
new = '''        private Control_Cyl _formControlCyl;

        //===== 2026-12-25 新增：快捷操作页（上下料吸嘴下相机拍照位 + 各工位等待位/安全高度）=====
        private Control_QuickOpe _formControlQuickOpe;
'''
t = replace_once(t, crlf(old), crlf(new), "Main field")

old = '''            _formControlCyl.Location = new Point(0, 0);
            _formControlCyl.Show();
'''
new = '''            _formControlCyl.Location = new Point(0, 0);
            _formControlCyl.Show();

            //===== 2026-12-25 新增：把「快捷操作」页挂到气缸操作旁边的同级页签 Tab_QuickCtrl =====
            _formControlQuickOpe = new Control_QuickOpe();
            InitialParaForm(Tab_QuickCtrl, _formControlQuickOpe, 0, 0);
            Tab_QuickCtrl.Controls.Clear();
            Tab_QuickCtrl.Controls.Add(_formControlQuickOpe);
            _formControlQuickOpe.Location = new Point(0, 0);
            _formControlQuickOpe.Show();
'''
t = replace_once(t, crlf(old), crlf(new), "Main init")
save(p, t)
print("[OK] Form_Main.cs")
