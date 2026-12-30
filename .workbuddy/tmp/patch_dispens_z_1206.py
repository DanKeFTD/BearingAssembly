# -*- coding: utf-8 -*-
# 2026-12-06  示教页加「针头示教位Z（点胶Z）」
# 规矩：旧代码一律注释保留 + 日期标记 + 写明为什么改
import io, os, sys

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1206"
D = ROOT + "/MainCode/05—FormCalibration/DispenseTeach/"

def load(p):
    b = open(p, 'rb').read()
    assert b[:3] == b'\xef\xbb\xbf', "不是 UTF-8 BOM: " + p
    return b.decode('utf-8-sig')

def save(p, s):
    s = s.replace('\r\n', '\n').replace('\n', '\r\n')
    open(p, 'wb').write(b'\xef\xbb\xbf' + s.encode('utf-8'))

def rep(s, old, new, tag):
    assert s.count(old) == 1, "%s 命中 %d 次" % (tag, s.count(old))
    return s.replace(old, new)

TAG = "//===== 2026-12-06 修改：加「针头示教位Z（点胶Z）」（旧代码保留在下方注释）====="

# ---------------------------------------------------------------- Designer
p = D + "Form_DispensTeach.Designer.cs"
s = load(p)

# 1) 实例化
s = rep(s,
"            this.dinTeachY = new DevComponents.Editors.DoubleInput();",
"            this.dinTeachY = new DevComponents.Editors.DoubleInput();\r\n"
"            //===== 2026-12-06 新增：针头示教位Z（点胶Z）的输入框 / 标签 / 更新按钮 =====\r\n"
"            this.dinTeachZ = new DevComponents.Editors.DoubleInput();\r\n"
"            this.labelX_Z = new DevComponents.DotNetBar.LabelX();\r\n"
"            this.btSetTeachZ = new DevComponents.DotNetBar.ButtonX();",
"实例化")

# 2) 表格扩到 3 列
s = rep(s,
"            this.tableLayoutPanel3.ColumnCount = 2;\r\n"
"            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));\r\n"
"            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));",
"            //===== 2026-12-06 修改：针头示教位由 2 列扩到 3 列（X / Y / Z），旧设置如下 =====\r\n"
"            //this.tableLayoutPanel3.ColumnCount = 2;\r\n"
"            //this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));\r\n"
"            //this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));\r\n"
"            this.tableLayoutPanel3.ColumnCount = 3;\r\n"
"            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));\r\n"
"            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));\r\n"
"            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));",
"列数")

# 3) 控件加入表格
s = rep(s,
"            this.tableLayoutPanel3.Controls.Add(this.btSetTeachY, 1, 2);",
"            this.tableLayoutPanel3.Controls.Add(this.btSetTeachY, 1, 2);\r\n"
"            //===== 2026-12-06 新增：第 3 列（点胶Z）=====\r\n"
"            this.tableLayoutPanel3.Controls.Add(this.dinTeachZ, 2, 1);\r\n"
"            this.tableLayoutPanel3.Controls.Add(this.btSetTeachZ, 2, 2);\r\n"
"            this.tableLayoutPanel3.Controls.Add(this.labelX_Z, 2, 0);",
"Controls.Add")

# 4) 表格宽度 236 -> 356（120*3-4，与原 120*2-4 口径一致）
s = rep(s,
"            this.tableLayoutPanel3.Size = new System.Drawing.Size(236, 80);",
"            //===== 2026-12-06 修改：3 列后加宽（旧：236 = 120*2-4）=====\r\n"
"            this.tableLayoutPanel3.Size = new System.Drawing.Size(356, 80);",
"表宽")

# 5) 属性块，插在 tableLayoutPanel1 属性块之前
prop = """            //
            // labelX_Z
            //
            this.labelX_Z.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.labelX_Z.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX_Z.Font = new System.Drawing.Font("宋体", 9F);
            this.labelX_Z.ForeColor = System.Drawing.Color.Black;
            this.labelX_Z.Location = new System.Drawing.Point(245, 4);
            this.labelX_Z.Name = "labelX_Z";
            this.labelX_Z.Size = new System.Drawing.Size(109, 18);
            this.labelX_Z.TabIndex = 51;
            this.labelX_Z.Text = "针头示教位Z";
            this.labelX_Z.TextAlignment = System.Drawing.StringAlignment.Center;
            //
            // dinTeachZ
            //
            this.dinTeachZ.BackColor = System.Drawing.Color.White;
            //
            //
            //
            this.dinTeachZ.BackgroundStyle.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.DockSiteBackColor;
            this.dinTeachZ.BackgroundStyle.Class = "DateTimeInputBackground";
            this.dinTeachZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.dinTeachZ.ButtonFreeText.Checked = true;
            this.dinTeachZ.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.dinTeachZ.DisplayFormat = "0.000";
            this.dinTeachZ.ForeColor = System.Drawing.Color.Black;
            this.dinTeachZ.FreeTextEntryMode = true;
            this.dinTeachZ.Increment = 1D;
            this.dinTeachZ.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.dinTeachZ.Location = new System.Drawing.Point(245, 29);
            this.dinTeachZ.MouseWheelValueChangeEnabled = false;
            this.dinTeachZ.Name = "dinTeachZ";
            this.dinTeachZ.Size = new System.Drawing.Size(109, 25);
            this.dinTeachZ.TabIndex = 52;
            //===== 2026-12-06：Z 初值给 0 而不是 X/Y 那样的 1 —— Z=0 本身是有效示教值（回零就在最上方的机台），
            //                给 1 反而会让"没示教过"和"示教成 1"分不清；真正的值由 ShowParaToUI 从 ini 回填 =====
            this.dinTeachZ.Value = 0D;
            //
            // btSetTeachZ
            //
            this.btSetTeachZ.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btSetTeachZ.BackColor = System.Drawing.Color.Silver;
            this.btSetTeachZ.Checked = true;
            this.btSetTeachZ.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.btSetTeachZ.FocusCuesEnabled = false;
            this.btSetTeachZ.Location = new System.Drawing.Point(245, 58);
            this.btSetTeachZ.Name = "btSetTeachZ";
            this.btSetTeachZ.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btSetTeachZ.Size = new System.Drawing.Size(110, 18);
            this.btSetTeachZ.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btSetTeachZ.SubItemsExpandWidth = 0;
            this.btSetTeachZ.SymbolSize = 16F;
            this.btSetTeachZ.TabIndex = 53;
            this.btSetTeachZ.Text = "更新";
            this.btSetTeachZ.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            //
            // tableLayoutPanel1
"""
# 锚点注意：Designer 里空注释行是 "            // "（带尾随空格），不能写成 "            //"
prop = prop.replace("            //\n            // tableLayoutPanel1\n", "")
s = rep(s,
"            // \r\n            // tableLayoutPanel1\r\n",
prop.replace('\n', '\r\n') + "            // \r\n            // tableLayoutPanel1\r\n",
"属性块")

# 6) 字段声明
s = rep(s,
"        private DevComponents.DotNetBar.ButtonX btSetTeachY;",
"        private DevComponents.DotNetBar.ButtonX btSetTeachY;\r\n"
"        //===== 2026-12-06 新增：针头示教位Z（点胶Z）=====\r\n"
"        private DevComponents.Editors.DoubleInput dinTeachZ;\r\n"
"        private DevComponents.DotNetBar.LabelX labelX_Z;\r\n"
"        private DevComponents.DotNetBar.ButtonX btSetTeachZ;",
"字段声明")

save(p, s)
print("Designer OK")

# ---------------------------------------------------------------- 参数类
p = D + "DisPenseTeachPara.cs"
s = load(p)

s = rep(s,
"        //基准点胶位置\r\n"
"        public double TeachDispensX { get; set; } = 0;\r\n"
"        public double TeachDispensY { get; set; } = 0;",
"        //基准点胶位置\r\n"
"        public double TeachDispensX { get; set; } = 0;\r\n"
"        public double TeachDispensY { get; set; } = 0;\r\n"
"        //===== 2026-12-06 新增：点胶Z（针头示教时记录的 Z 高度）=====\r\n"
"        //  为什么单独存一份：X/Y 存的是\"相机中心与针头的固定偏差\"，Z 没有这个含义，\r\n"
"        //  它只是\"示教这个点时 Z 轴停在哪\"，所以按绝对值保存，供点胶参数页/流程做参考高度。\r\n"
"        public double TeachDispensZ { get; set; } = 0;",
"属性")

s = rep(s,
"                TeachDispensX = IniOperate.Read_double(SecHead, \"TeachDispensX\", strPath);\r\n"
"                TeachDispensY = IniOperate.Read_double(SecHead, \"TeachDispensY\", strPath);",
"                TeachDispensX = IniOperate.Read_double(SecHead, \"TeachDispensX\", strPath);\r\n"
"                TeachDispensY = IniOperate.Read_double(SecHead, \"TeachDispensY\", strPath);\r\n"
"                //===== 2026-12-06 新增：点胶Z =====\r\n"
"                TeachDispensZ = IniOperate.Read_double(SecHead, \"TeachDispensZ\", strPath);",
"读 ini")

s = rep(s,
"                ok &= IniOperate.WriteEx(SecHead, \"TeachDispensX\", TeachDispensX.ToString(\"0.0000\"), strPath);\r\n"
"                ok &= IniOperate.WriteEx(SecHead, \"TeachDispensY\", TeachDispensY.ToString(\"0.0000\"), strPath);",
"                ok &= IniOperate.WriteEx(SecHead, \"TeachDispensX\", TeachDispensX.ToString(\"0.0000\"), strPath);\r\n"
"                ok &= IniOperate.WriteEx(SecHead, \"TeachDispensY\", TeachDispensY.ToString(\"0.0000\"), strPath);\r\n"
"                //===== 2026-12-06 新增：点胶Z =====\r\n"
"                ok &= IniOperate.WriteEx(SecHead, \"TeachDispensZ\", TeachDispensZ.ToString(\"0.0000\"), strPath);",
"写 ini")

s = rep(s,
"            c.TeachDispensY = TeachDispensY;",
"            c.TeachDispensY = TeachDispensY;\r\n"
"            //===== 2026-12-06 新增：点胶Z（保证\"取消\"时一起回滚）=====\r\n"
"            c.TeachDispensZ = TeachDispensZ;",
"Clone")

s = rep(s,
"        /// <summary>6 个值是否都还是 0（= 这套标定根本没做过）</summary>\r\n"
"        public bool IsTaught()\r\n"
"        {\r\n"
"            return Math.Abs(TeachImageX) > 1e-6 || Math.Abs(TeachImageY) > 1e-6\r\n"
"                || Math.Abs(TeachDispensX) > 1e-6 || Math.Abs(TeachDispensY) > 1e-6\r\n"
"                || Math.Abs(TeachPhotoX) > 1e-6 || Math.Abs(TeachPhotoY) > 1e-6;\r\n"
"        }",
"        /// <summary>7 个值是否都还是 0（= 这套标定根本没做过）</summary>\r\n"
"        public bool IsTaught()\r\n"
"        {\r\n"
"            //===== 2026-12-06 修改：补上点胶Z（旧代码保留在下面注释里）=====\r\n"
"            //return Math.Abs(TeachImageX) > 1e-6 || Math.Abs(TeachImageY) > 1e-6\r\n"
"            //    || Math.Abs(TeachDispensX) > 1e-6 || Math.Abs(TeachDispensY) > 1e-6\r\n"
"            //    || Math.Abs(TeachPhotoX) > 1e-6 || Math.Abs(TeachPhotoY) > 1e-6;\r\n"
"            return Math.Abs(TeachImageX) > 1e-6 || Math.Abs(TeachImageY) > 1e-6\r\n"
"                || Math.Abs(TeachDispensX) > 1e-6 || Math.Abs(TeachDispensY) > 1e-6 || Math.Abs(TeachDispensZ) > 1e-6\r\n"
"                || Math.Abs(TeachPhotoX) > 1e-6 || Math.Abs(TeachPhotoY) > 1e-6;\r\n"
"        }",
"IsTaught")

save(p, s)
print("Para OK")

# ---------------------------------------------------------------- 示教页代码
p = D + "Form_DispensTeach.cs"
s = load(p)

# a) 说明
s = rep(s,
"        //    B6 点胶示教 → MainData.B6AxisArry（右点胶 X/Y）",
"        //    B6 点胶示教 → MainData.B6AxisArry（右点胶 X/Y）\r\n"
"        //===== 2026-12-06 修改：再加一支「点胶Z」轴（A3 左下层涂脂Z / A6 左上层涂脂Z / B6 右点胶Z），\r\n"
"        //  「针头示教位Z」的「更新」要从这支轴取当前位置；轴操作窗用的还是整组轴数组（本来已含 Z，不用改）。=====",
"说明")

# b) BindAxis 签名
s = rep(s,
"        public void BindAxis(YKAxis[] axisArry, YKAxis axisX, YKAxis axisY)\r\n"
"        {\r\n"
"            AxisX = axisX;\r\n"
"            AxisY = axisY;",
"        //===== 2026-12-06 修改：加第 4 个参数 axisZ（点胶Z）=====\r\n"
"        //  旧签名：public void BindAxis(YKAxis[] axisArry, YKAxis axisX, YKAxis axisY)\r\n"
"        //  为什么改：只传 X/Y 时「针头示教位Z」的更新取不到 Z 轴当前位置；\r\n"
"        //  Form_Main 里只有 3 处调用，已同步补上 Z 轴，不改则编译不过（宁可编译报错，也不要静默取到 0）。\r\n"
"        public void BindAxis(YKAxis[] axisArry, YKAxis axisX, YKAxis axisY, YKAxis axisZ)\r\n"
"        {\r\n"
"            AxisX = axisX;\r\n"
"            AxisY = axisY;\r\n"
"            AxisZ = axisZ;",
"BindAxis")

# c) 绑按钮
s = rep(s,
"            this.btn_UpdateUpImagex.Click -= btn_UpdateUpImagex_Click;\r\n"
"            this.btn_UpdateUpImagex.Click += btn_UpdateUpImagex_Click;\r\n"
"        }",
"            this.btn_UpdateUpImagex.Click -= btn_UpdateUpImagex_Click;\r\n"
"            this.btn_UpdateUpImagex.Click += btn_UpdateUpImagex_Click;\r\n"
"\r\n"
"            //===== 2026-12-06 新增：针头示教位Z 的「更新」（Designer 里同样没绑过 Click）=====\r\n"
"            this.btSetTeachZ.Click -= btSetTeachZ_Click;\r\n"
"            this.btSetTeachZ.Click += btSetTeachZ_Click;\r\n"
"        }",
"绑按钮")

# d) 取 Z 当前位置 + 更新按钮，插在 btSetTeachY_Click 之后
anchor = ("        /// <summary>「更新图像坐标」：取最近一次「测试」量到的吸嘴中心（图像 Row/Col）</summary>")
newcode = """        /// <summary>
        /// 取 Z 轴（点胶Z）当前坐标（mm）。拦截口径与 TryGetAxisNowPos 一致：
        /// 控制卡没连 / 自动运行中 / 本页没绑 Z 轴，都不给值。
        /// </summary>
        private bool TryGetAxisZNowPos(out double dZ)
        {
            dZ = 0;

            if (!BaseConditon()) return false;

            if (AxisZ == null)
            {
                Form_Main.Instance().ShowMessage("本页没有绑定「" + _para.SecHead + "」的点胶Z轴，取不到当前位置。");
                return false;
            }

            dZ = AxisZ.m_NowPosMm;
            return true;
        }

        /// <summary>「针头示教位Z」的更新：把点胶 Z 轴现在的位置填进去</summary>
        private void btSetTeachZ_Click(object sender, EventArgs e)
        {
            double dZ;
            if (!TryGetAxisZNowPos(out dZ)) return;
            dinTeachZ.Value = dZ;
        }

"""
s = rep(s, anchor, newcode.replace('\n', '\r\n') + anchor, "取Z方法")

# e) GetParaFromUI：修改记录 + 回存
s = rep(s,
"            Form_Main.Instance().AddModifyRecord(_para.SecHead + \"针头示教-示教TeachY\", _para.TeachPar.TeachDispensY.ToString(), dinTeachY.Value.ToString());",
"            Form_Main.Instance().AddModifyRecord(_para.SecHead + \"针头示教-示教TeachY\", _para.TeachPar.TeachDispensY.ToString(), dinTeachY.Value.ToString());\r\n"
"            //===== 2026-12-06 新增：点胶Z 的修改留痕（以前改 Z 不留痕）=====\r\n"
"            Form_Main.Instance().AddModifyRecord(_para.SecHead + \"针头示教-示教TeachZ\", _para.TeachPar.TeachDispensZ.ToString(), dinTeachZ.Value.ToString());",
"Z记录")

s = rep(s,
"            _para.TeachPar.TeachDispensY = dinTeachY.Value;",
"            _para.TeachPar.TeachDispensY = dinTeachY.Value;\r\n"
"\r\n"
"            //===== 2026-12-06 新增：点胶Z 回存（不回存的话 Z 框里填了也没用，存 ini 永远是 0）=====\r\n"
"            _para.TeachPar.TeachDispensZ = dinTeachZ.Value;",
"Z回存")

# f) ShowParaToUI 回显
s = rep(s,
"                    dinTeachX.Value = _para.TeachPar.TeachDispensX;\r\n"
"                    dinTeachY.Value = _para.TeachPar.TeachDispensY;",
"                    dinTeachX.Value = _para.TeachPar.TeachDispensX;\r\n"
"                    dinTeachY.Value = _para.TeachPar.TeachDispensY;\r\n"
"                    //===== 2026-12-06 新增：点胶Z 回显（少了这句，打开窗口 Z 框永远显示 0，一保存就把真值冲掉）=====\r\n"
"                    dinTeachZ.Value = _para.TeachPar.TeachDispensZ;",
"Z回显")

save(p, s)
print("Form OK")

# ---------------------------------------------------------------- Form_Main
p = ROOT + "/MainCode/02—FormMain/Form_Main.cs"
s = load(p)

s = rep(s,
"            _FormA3DispensTeach.BindAxis(MainData.A3AxisArry, MainData.LeftDownGreaseX, MainData.LeftDownGreaseY);\r\n"
"            _FormA6DispensTeach.BindAxis(MainData.A6AxisArry, MainData.LeftUpGreaseX, MainData.LeftUpGreaseY);\r\n"
"            _FormB6DispensTeach.BindAxis(MainData.B6AxisArry, MainData.RightGlueX, MainData.RightGlueY);",
"            //===== 2026-12-06 修改：第 4 个参数补「点胶Z」轴（旧调用见下方注释）=====\r\n"
"            //_FormA3DispensTeach.BindAxis(MainData.A3AxisArry, MainData.LeftDownGreaseX, MainData.LeftDownGreaseY);\r\n"
"            //_FormA6DispensTeach.BindAxis(MainData.A6AxisArry, MainData.LeftUpGreaseX, MainData.LeftUpGreaseY);\r\n"
"            //_FormB6DispensTeach.BindAxis(MainData.B6AxisArry, MainData.RightGlueX, MainData.RightGlueY);\r\n"
"            _FormA3DispensTeach.BindAxis(MainData.A3AxisArry, MainData.LeftDownGreaseX, MainData.LeftDownGreaseY, MainData.LeftDownGreaseZ);\r\n"
"            _FormA6DispensTeach.BindAxis(MainData.A6AxisArry, MainData.LeftUpGreaseX, MainData.LeftUpGreaseY, MainData.LeftUpGreaseZ);\r\n"
"            _FormB6DispensTeach.BindAxis(MainData.B6AxisArry, MainData.RightGlueX, MainData.RightGlueY, MainData.RightGlueZ);",
"Form_Main BindAxis")

save(p, s)
print("Form_Main OK")
