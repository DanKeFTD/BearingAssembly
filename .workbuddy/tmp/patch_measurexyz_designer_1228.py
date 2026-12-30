# -*- coding: utf-8 -*-
# 2026-12-28 给 Form_TestMeasureHigh.Designer.cs 增加：测量位置 XYZ 表格（6 行 × X/Y/Z）+ 移动到该位置/取当前位置/保存到参数按钮 + 当前位置显示
import io

path = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1228/MainCode/05—FormCalibration/MeasureHighTest/Form_TestMeasureHigh.Designer.cs"
with io.open(path, "r", encoding="utf-8-sig", newline="") as f:
    s = f.read().replace("\r\n", "\n")

def rep(old, new, cnt=1):
    global s
    assert s.count(old) == cnt, ("not found or multiple: " + old[:80] + " count=" + str(s.count(old)))
    s = s.replace(old, new, cnt)

# 1) 控件实例化
rep(
"""            this.intStartIndex = new DevComponents.Editors.IntegerInput();
            this.label2 = new System.Windows.Forms.Label();
""",
"""            this.intStartIndex = new DevComponents.Editors.IntegerInput();
            this.label2 = new System.Windows.Forms.Label();
            //===== 2026-12-28 新增：测量位置 XYZ 表格 + 按钮 + 当前位置显示 =====
            this.grpPosXyz = new System.Windows.Forms.GroupBox();
            this.dgvPosXyz = new DevComponents.DotNetBar.Controls.DataGridViewX();
            this.colPosName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPosX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPosY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPosZ = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnMoveToPos = new DevComponents.DotNetBar.ButtonX();
            this.btnTakeCurPos = new DevComponents.DotNetBar.ButtonX();
            this.btnSavePosPara = new DevComponents.DotNetBar.ButtonX();
            this.lblPosXyzTip = new System.Windows.Forms.Label();
            this.lblAxisXyz = new System.Windows.Forms.Label();
""")

# 2) BeginInit / SuspendLayout
rep(
"""            ((System.ComponentModel.ISupportInitialize)(this.intStartIndex)).BeginInit();
            this.SuspendLayout();
""",
"""            ((System.ComponentModel.ISupportInitialize)(this.intStartIndex)).BeginInit();
            //===== 2026-12-28 新增：XYZ 表格与分组框布局挂起 =====
            ((System.ComponentModel.ISupportInitialize)(this.dgvPosXyz)).BeginInit();
            this.grpPosXyz.SuspendLayout();
            this.SuspendLayout();
""")

# 3) lblTip 高度 88 -> 130（说明文字加了两行）
rep(
"""            this.lblTip.Location = new System.Drawing.Point(974, 324);
            this.lblTip.Name = "lblTip";
            this.lblTip.Size = new System.Drawing.Size(510, 88);
""",
"""            this.lblTip.Location = new System.Drawing.Point(974, 324);
            this.lblTip.Name = "lblTip";
            //===== 2026-12-28 修改：说明文字加了两行（测量位置 XYZ），高度 88→130（旧行保留在下面注释里）=====
            //this.lblTip.Size = new System.Drawing.Size(510, 88);
            this.lblTip.Size = new System.Drawing.Size(510, 130);
""")

# 4) intPosindex 挂 ValueChanged（测量位置选择变化时联动高亮 XYZ 表格对应行）
rep(
"""            this.intPosindex.TabIndex = 205;
            this.intPosindex.Value = 1;
""",
"""            this.intPosindex.TabIndex = 205;
            this.intPosindex.Value = 1;
            //===== 2026-12-28 新增：测量位置选择变化时高亮下方 XYZ 表格对应行 =====
            this.intPosindex.ValueChanged += new System.EventHandler(this.intPosindex_ValueChanged);
""")

# 5) 新控件配置块（插在窗体属性之前）
new_block = """            // 
            // grpPosXyz
            // 
            this.grpPosXyz.BackColor = System.Drawing.Color.White;
            this.grpPosXyz.Controls.Add(this.dgvPosXyz);
            this.grpPosXyz.Controls.Add(this.lblPosXyzTip);
            this.grpPosXyz.Controls.Add(this.btnSavePosPara);
            this.grpPosXyz.Controls.Add(this.btnTakeCurPos);
            this.grpPosXyz.Controls.Add(this.btnMoveToPos);
            this.grpPosXyz.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpPosXyz.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(60)))), ((int)(((byte)(100)))));
            this.grpPosXyz.Location = new System.Drawing.Point(2, 446);
            this.grpPosXyz.Name = "grpPosXyz";
            this.grpPosXyz.Size = new System.Drawing.Size(951, 194);
            this.grpPosXyz.TabIndex = 212;
            this.grpPosXyz.TabStop = false;
            this.grpPosXyz.Text = "测量位置坐标 XYZ（当前转盘）";
            // 
            // dgvPosXyz
            // 
            this.dgvPosXyz.AllowUserToAddRows = false;
            this.dgvPosXyz.AllowUserToDeleteRows = false;
            this.dgvPosXyz.AllowUserToResizeRows = false;
            this.dgvPosXyz.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.dgvPosXyz.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPosXyz.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(111)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(111)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPosXyz.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvPosXyz.ColumnHeadersHeight = 28;
            this.dgvPosXyz.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPosXyz.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPosName,
            this.colPosX,
            this.colPosY,
            this.colPosZ});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("微软雅黑", 9F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(247)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPosXyz.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgvPosXyz.EnableHeadersVisualStyles = false;
            this.dgvPosXyz.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(170)))), ((int)(((byte)(170)))));
            this.dgvPosXyz.Location = new System.Drawing.Point(8, 24);
            this.dgvPosXyz.MultiSelect = false;
            this.dgvPosXyz.Name = "dgvPosXyz";
            this.dgvPosXyz.RowHeadersVisible = false;
            this.dgvPosXyz.RowHeadersWidth = 51;
            this.dgvPosXyz.RowTemplate.Height = 22;
            this.dgvPosXyz.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPosXyz.Size = new System.Drawing.Size(630, 162);
            this.dgvPosXyz.TabIndex = 0;
            this.dgvPosXyz.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPosXyz_CellEndEdit);
            this.dgvPosXyz.SelectionChanged += new System.EventHandler(this.dgvPosXyz_SelectionChanged);
            // 
            // colPosName
            // 
            this.colPosName.FillWeight = 16F;
            this.colPosName.HeaderText = "位置";
            this.colPosName.MinimumWidth = 6;
            this.colPosName.Name = "colPosName";
            this.colPosName.ReadOnly = true;
            // 
            // colPosX
            // 
            this.colPosX.FillWeight = 28F;
            this.colPosX.HeaderText = "X";
            this.colPosX.MinimumWidth = 6;
            this.colPosX.Name = "colPosX";
            // 
            // colPosY
            // 
            this.colPosY.FillWeight = 28F;
            this.colPosY.HeaderText = "Y";
            this.colPosY.MinimumWidth = 6;
            this.colPosY.Name = "colPosY";
            // 
            // colPosZ
            // 
            this.colPosZ.FillWeight = 28F;
            this.colPosZ.HeaderText = "Z";
            this.colPosZ.MinimumWidth = 6;
            this.colPosZ.Name = "colPosZ";
            // 
            // btnMoveToPos
            // 
            this.btnMoveToPos.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnMoveToPos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(111)))), ((int)(((byte)(176)))));
            this.btnMoveToPos.Checked = true;
            this.btnMoveToPos.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.btnMoveToPos.FocusCuesEnabled = false;
            this.btnMoveToPos.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            this.btnMoveToPos.ForeColor = System.Drawing.Color.White;
            this.btnMoveToPos.Location = new System.Drawing.Point(648, 28);
            this.btnMoveToPos.Name = "btnMoveToPos";
            this.btnMoveToPos.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btnMoveToPos.Size = new System.Drawing.Size(140, 42);
            this.btnMoveToPos.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btnMoveToPos.SubItemsExpandWidth = 0;
            this.btnMoveToPos.TabIndex = 1;
            this.btnMoveToPos.Text = "移动到该位置";
            this.btnMoveToPos.Tooltip = "按当前测量位置把测高工位 X/Y/Z 轴移动过去：Z 先抬到等待位 → X/Y 到位 → Z 下到测量位";
            this.btnMoveToPos.Click += new System.EventHandler(this.btnMoveToPos_Click);
            // 
            // btnTakeCurPos
            // 
            this.btnTakeCurPos.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnTakeCurPos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(111)))), ((int)(((byte)(176)))));
            this.btnTakeCurPos.Checked = true;
            this.btnTakeCurPos.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.btnTakeCurPos.FocusCuesEnabled = false;
            this.btnTakeCurPos.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            this.btnTakeCurPos.ForeColor = System.Drawing.Color.White;
            this.btnTakeCurPos.Location = new System.Drawing.Point(796, 28);
            this.btnTakeCurPos.Name = "btnTakeCurPos";
            this.btnTakeCurPos.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btnTakeCurPos.Size = new System.Drawing.Size(140, 42);
            this.btnTakeCurPos.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btnTakeCurPos.SubItemsExpandWidth = 0;
            this.btnTakeCurPos.TabIndex = 2;
            this.btnTakeCurPos.Text = "取当前位置";
            this.btnTakeCurPos.Tooltip = "把当前转盘测高工位 X/Y/Z 轴的当前位置写入所选测量位置";
            this.btnTakeCurPos.Click += new System.EventHandler(this.btnTakeCurPos_Click);
            // 
            // btnSavePosPara
            // 
            this.btnSavePosPara.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnSavePosPara.BackColor = System.Drawing.Color.Orange;
            this.btnSavePosPara.Checked = true;
            this.btnSavePosPara.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.btnSavePosPara.FocusCuesEnabled = false;
            this.btnSavePosPara.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            this.btnSavePosPara.ForeColor = System.Drawing.Color.Black;
            this.btnSavePosPara.Location = new System.Drawing.Point(648, 78);
            this.btnSavePosPara.Name = "btnSavePosPara";
            this.btnSavePosPara.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btnSavePosPara.Size = new System.Drawing.Size(288, 42);
            this.btnSavePosPara.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btnSavePosPara.SubItemsExpandWidth = 0;
            this.btnSavePosPara.TabIndex = 3;
            this.btnSavePosPara.Text = "保存到参数";
            this.btnSavePosPara.Tooltip = "把左/右转盘的 8穴位×6位置高度 和 6个位置 XYZ 一起保存到 MachineParameter\\\\MeasureHighData.ini";
            this.btnSavePosPara.Click += new System.EventHandler(this.btnSavePosPara_Click);
            // 
            // lblPosXyzTip
            // 
            this.lblPosXyzTip.Font = new System.Drawing.Font("微软雅黑", 8.25F);
            this.lblPosXyzTip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(110)))), ((int)(((byte)(124)))));
            this.lblPosXyzTip.Location = new System.Drawing.Point(648, 126);
            this.lblPosXyzTip.Name = "lblPosXyzTip";
            this.lblPosXyzTip.Size = new System.Drawing.Size(296, 60);
            this.lblPosXyzTip.TabIndex = 4;
            this.lblPosXyzTip.Text = "选中一行后操作；X/Y/Z 可直接输入。\\r\\n左转盘坐标对应 A3 工位 X/Y/Z，\\r\\n右转盘坐标对应 B6 工位 X/Y/Z。\\r\\n全 0 = 未示教；一键测量前会自动移动到该位置。";
            // 
            // lblAxisXyz
            // 
            this.lblAxisXyz.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblAxisXyz.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(100)))), ((int)(((byte)(112)))));
            this.lblAxisXyz.Location = new System.Drawing.Point(974, 462);
            this.lblAxisXyz.Name = "lblAxisXyz";
            this.lblAxisXyz.Size = new System.Drawing.Size(510, 24);
            this.lblAxisXyz.TabIndex = 213;
            this.lblAxisXyz.Text = "当前位置：--";
            // 
            // Form_TestMeasureHigh
            // 
"""
rep("""            // 
            // Form_TestMeasureHigh
            // 
""", new_block)

# 6) 声明 dataGridViewCellStyle4/5（插在 dataGridViewCellStyle3 之后）
rep(
"""            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btn_SavePara = new DevComponents.DotNetBar.ButtonX();
""",
"""            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            //===== 2026-12-28 新增：XYZ 表格用的两个单元格样式 =====
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btn_SavePara = new DevComponents.DotNetBar.ButtonX();
""")

# 7) Controls.Add
rep(
"""            this.Controls.Add(this.dataGridViewX1);
            this.Controls.Add(this.btn_SavePara);
""",
"""            this.Controls.Add(this.dataGridViewX1);
            this.Controls.Add(this.btn_SavePara);
            //===== 2026-12-28 新增：位置 XYZ 分组框 + 当前位置显示 =====
            this.Controls.Add(this.grpPosXyz);
            this.Controls.Add(this.lblAxisXyz);
""")

# 8) EndInit / ResumeLayout
rep(
"""            ((System.ComponentModel.ISupportInitialize)(this.intStartIndex)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
""",
"""            ((System.ComponentModel.ISupportInitialize)(this.intStartIndex)).EndInit();
            //===== 2026-12-28 新增：XYZ 表格与分组框布局恢复 =====
            ((System.ComponentModel.ISupportInitialize)(this.dgvPosXyz)).EndInit();
            this.grpPosXyz.ResumeLayout(false);
            this.grpPosXyz.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
""")

# 9) 字段声明
rep(
"""        private System.Windows.Forms.Label lblTip;
    }
}""",
"""        private System.Windows.Forms.Label lblTip;
        //===== 2026-12-28 新增：测量位置 XYZ 编辑/移动 控件字段 =====
        private System.Windows.Forms.GroupBox grpPosXyz;
        private DevComponents.DotNetBar.Controls.DataGridViewX dgvPosXyz;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPosName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPosX;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPosY;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPosZ;
        private DevComponents.DotNetBar.ButtonX btnMoveToPos;
        private DevComponents.DotNetBar.ButtonX btnTakeCurPos;
        private DevComponents.DotNetBar.ButtonX btnSavePosPara;
        private System.Windows.Forms.Label lblPosXyzTip;
        private System.Windows.Forms.Label lblAxisXyz;
    }
}""")

out = s.replace("\n", "\r\n")
with io.open(path, "w", encoding="utf-8-sig", newline="") as f:
    f.write(out)
print("Designer patched, lines:", out.count("\n"))
