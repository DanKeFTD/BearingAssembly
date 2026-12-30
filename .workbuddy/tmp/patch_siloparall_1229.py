# -*- coding: utf-8 -*-
import io

D = r"MainCode/03—FormStation/MovePara/FormSiloPara/Form_SiloParAll.Designer.cs"
C = r"MainCode/03—FormStation/MovePara/FormSiloPara/Form_SiloParAll.cs"

t = io.open(D, encoding="utf-8-sig").read()
nl = "\r\n" if "\r\n" in t else "\n"
t = t.replace("\r\n", "\n")

def cut(old):
    global t
    assert t.count(old) == 1, "anchor count=%d: %r" % (t.count(old), old[:60])
    new = "\n".join("//" + l if l.strip() else l for l in old.split("\n"))
    t = t.replace(old, new)

# ① 删掉「取放料Z参数」页签：设计器里 tabPage_PickPut / tabItem_PickPut 整段注释停用
#    旧代码保留（逐行加 // 注释），恢复时取消这些注释即可
t = t.replace("            this.tabPage_PickPut = new DevComponents.DotNetBar.TabControlPanel();\n",
              "            //===== 2026-12-29 修改：取放料Z参数页签删除（UI已搬到 A1/B1 工位参数页），旧行注释保留 =====\n"
              "            //this.tabPage_PickPut = new DevComponents.DotNetBar.TabControlPanel();\n")
t = t.replace("            this.tabItem_PickPut = new DevComponents.DotNetBar.TabItem(this.components);\n",
              "            //this.tabItem_PickPut = new DevComponents.DotNetBar.TabItem(this.components);\n")
t = t.replace("            this.tabPage_PickPut.SuspendLayout();\n",
              "            //this.tabPage_PickPut.SuspendLayout();\n")
t = t.replace("            this.tabControl_Silo.Controls.Add(this.tabPage_PickPut);\n",
              "            //===== 2026-12-29 修改：不再加入取放料Z参数页（页签删除）=====\n"
              "            //this.tabControl_Silo.Controls.Add(this.tabPage_PickPut);\n")
t = t.replace("            this.tabControl_Silo.Tabs.Add(this.tabItem_PickPut);\n",
              "            //this.tabControl_Silo.Tabs.Add(this.tabItem_PickPut);\n")
t = t.replace("            this.tabPage_PickPut.ResumeLayout(false);\n",
              "            //this.tabPage_PickPut.ResumeLayout(false);\n")

cut('''            // 
            // tabPage_PickPut
            // 
            this.tabPage_PickPut.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPage_PickPut.Location = new System.Drawing.Point(0, 0);
            this.tabPage_PickPut.Name = "tabPage_PickPut";
            this.tabPage_PickPut.Size = new System.Drawing.Size(1895, 838);
            this.tabPage_PickPut.TabIndex = 0;
            this.tabPage_PickPut.TabItem = this.tabItem_PickPut;''')

cut('''            // 
            // tabItem_PickPut
            // 
            this.tabItem_PickPut.AttachedControl = this.tabPage_PickPut;
            this.tabItem_PickPut.Name = "tabItem_PickPut";
            this.tabItem_PickPut.Text = "取放料Z参数";''')

t = t.replace("        private DevComponents.DotNetBar.TabControlPanel tabPage_PickPut;\n",
              "        //===== 2026-12-29 修改：页签删除，字段保留注释（旧行在下面）=====\n"
              "        //private DevComponents.DotNetBar.TabControlPanel tabPage_PickPut;\n")
t = t.replace("        private DevComponents.DotNetBar.TabItem tabItem_PickPut;\n",
              "        //private DevComponents.DotNetBar.TabItem tabItem_PickPut;\n")

io.open(D, "w", encoding="utf-8-sig", newline="").write(t.replace("\n", nl))

# ② cs：不再创建/刷新 Form_PickPutPara（类文件保留，随时可恢复）
t = io.open(C, encoding="utf-8-sig").read()
nl = "\r\n" if "\r\n" in t else "\n"
t = t.replace("\r\n", "\n")

def rep(old, new):
    global t
    assert t.count(old) == 1, "anchor count=%d: %r" % (t.count(old), old[:60])
    t = t.replace(old, new)

rep('''            // 取放料Z参数页（料盘上下料的 A/B 两侧 Z 参数，独立 ini，不走料仓参数）
            formPickPutPara = new Form_PickPutPara(mainForm);
            InitialSiloForm(tabPage_PickPut, formPickPutPara);
''',
'''            //===== 2026-12-29 修改：取放料Z参数页签已删除（三张表搬到 A1 / B1 工位参数页），
            //      这里不再创建 Form_PickPutPara；旧代码保留在下面注释里，恢复时取消注释即可 =====
            //// 取放料Z参数页（料盘上下料的 A/B 两侧 Z 参数，独立 ini，不走料仓参数）
            //formPickPutPara = new Form_PickPutPara(mainForm);
            //InitialSiloForm(tabPage_PickPut, formPickPutPara);
''')

rep('''            formPickPutPara?.ShowParaToUI();
''',
'''            //formPickPutPara?.ShowParaToUI();   //===== 2026-12-29 修改：取放料Z参数页签已删除 =====
''')

io.open(C, "w", encoding="utf-8-sig", newline="").write(t.replace("\n", nl))
print("silo all patched")
