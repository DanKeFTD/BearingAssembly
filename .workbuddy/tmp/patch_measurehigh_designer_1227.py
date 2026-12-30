# -*- coding: utf-8 -*-
"""2026-12-27 转盘测高 UI 完善：Form_TestMeasureHigh.Designer.cs 打补丁
- 新增 转盘选择 下拉框(labelTurntable + cmbTurntable)、状态行 lblStatus、转盘角度 lblAxisPos、说明 lblTip
- 表格美化：去空白新行、只读、表头蓝底白字、单元格居中、列填满
- 去掉【穴位一键测量】坏掉的 Symbol 字符，按钮补字体/提示
- timer1 挂 Tick 刷新转盘角度；窗体补 FormClosing 停线程；标题改「转盘测高测试」
"""
import io, os

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1227"
DIR = os.path.join(ROOT, "MainCode", "05—FormCalibration", "MeasureHighTest")
P = os.path.join(DIR, "Form_TestMeasureHigh.Designer.cs")

def read_text(path):
    with io.open(path, "rb") as f:
        b = f.read()
    if b.startswith(b"\xef\xbb\xbf"):
        b = b[3:]
    return b.decode("utf-8").replace("\r\n", "\n")

def write_text(path, text):
    text = text.replace("\r\n", "\n").replace("\n", "\r\n")
    with io.open(path, "wb") as f:
        f.write(b"\xef\xbb\xbf" + text.encode("utf-8"))

def rep(src, old, new, count=1):
    n = src.count(old)
    if n != count:
        raise SystemExit("匹配次数不对(%d!=%d): %r" % (n, count, old[:80]))
    return src.replace(old, new, count)

s = read_text(P)
orig = s

# ---------- R1: 新增控件实例化 ----------
s = rep(s,
u"""            this.btn_SavePara = new DevComponents.DotNetBar.ButtonX();
""",
u"""            this.btn_SavePara = new DevComponents.DotNetBar.ButtonX();
            //===== 2026-12-27 新增：转盘选择 / 测量状态 / 转盘角度 / 操作说明 控件 =====
            this.labelTurntable = new System.Windows.Forms.Label();
            this.cmbTurntable = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblAxisPos = new System.Windows.Forms.Label();
            this.lblTip = new System.Windows.Forms.Label();
""")

# ---------- R2: timer1 挂 Tick ----------
s = rep(s,
u"""            this.timer1.Enabled = true;
            this.timer1.Interval = 200;
""",
u"""            this.timer1.Enabled = true;
            this.timer1.Interval = 200;
            //===== 2026-12-27 新增：timer1 原来只开了定时没挂 Tick（界面什么都不刷），挂上定时刷新左右转盘当前角度 =====
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
""")

# ---------- R3: 表格样式 ----------
s = rep(s,
u"""            this.dataGridViewX1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewX1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
""",
u"""            //===== 2026-12-27 修改：表格美化/只读（旧：表头 AutoSize，旧行保留在下面注释里）=====
            //this.dataGridViewX1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewX1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewX1.ColumnHeadersHeight = 36;
            this.dataGridViewX1.EnableHeadersVisualStyles = false;
            this.dataGridViewX1.AllowUserToAddRows = false;
            this.dataGridViewX1.AllowUserToDeleteRows = false;
            this.dataGridViewX1.AllowUserToResizeRows = false;
            this.dataGridViewX1.MultiSelect = false;
            this.dataGridViewX1.ReadOnly = true;
            this.dataGridViewX1.RowHeadersVisible = false;
            this.dataGridViewX1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridViewX1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewX1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewX1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dataGridViewX1.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(111)))), ((int)(((byte)(176)))));
            this.dataGridViewX1.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dataGridViewX1.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(111)))), ((int)(((byte)(176)))));
            this.dataGridViewX1.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            this.dataGridViewX1.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridViewX1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
""")

s = rep(s,
u"""            this.dataGridViewX1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewX1.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(170)))), ((int)(((byte)(170)))));
""",
u"""            this.dataGridViewX1.DefaultCellStyle = dataGridViewCellStyle2;
            //===== 2026-12-27 新增：数据单元格样式（微软雅黑 10、居中、浅蓝选中、奇偶行淡底）=====
            this.dataGridViewX1.DefaultCellStyle.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.dataGridViewX1.DefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.dataGridViewX1.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(247)))));
            this.dataGridViewX1.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dataGridViewX1.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.dataGridViewX1.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(170)))), ((int)(((byte)(170)))));
""")

s = rep(s,
u"""            this.dataGridViewX1.RowHeadersWidth = 51;
            this.dataGridViewX1.RowTemplate.Height = 27;
""",
u"""            this.dataGridViewX1.RowHeadersWidth = 51;
            //===== 2026-12-27 修改：行高 27→30（配合微软雅黑 10 号字），旧行保留在下面注释里 =====
            //this.dataGridViewX1.RowTemplate.Height = 27;
            this.dataGridViewX1.RowTemplate.Height = 30;
""")

# ---------- R4: 按钮 Symbol / 字体 / 提示 ----------
s = rep(s,
u"""            this.BtnHoleMeasure.Symbol = "\uf110";
            this.BtnHoleMeasure.SymbolSize = 12F;
""",
u"""            //===== 2026-12-27 修改：原 Symbol 是私用区字符（字体里没有，界面显示成两个蓝点），去掉符号改纯文字；补字体 =====
            //this.BtnHoleMeasure.Symbol = "\uf110";
            //this.BtnHoleMeasure.SymbolSize = 12F;
            this.BtnHoleMeasure.Symbol = "";
            this.BtnHoleMeasure.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold);
""")

s = rep(s,
u"""            this.BtnHoleMeasure.Tooltip = "测试";
""",
u"""            //===== 2026-12-27 修改：提示文字改成实际流程说明（旧行保留在下面注释里）=====
            //this.BtnHoleMeasure.Tooltip = "测试";
            this.BtnHoleMeasure.Tooltip = "自动测量所选转盘的 8 个穴位：每穴读一次测高 → 转盘转 45°（第 8 穴测完不再转）";
""")

# ---------- R5: label1 ----------
s = rep(s,
u"""            this.label1.TabIndex = 206;
            this.label1.Text = "测量位置选择 ";
""",
u"""            this.label1.TabIndex = 206;
            //===== 2026-12-27 修改：统一字体微软雅黑 10 号；去掉文本末尾多余空格（旧行保留在下面注释里）=====
            //this.label1.Text = "测量位置选择 ";
            this.label1.Text = "测量位置选择";
            this.label1.Font = new System.Drawing.Font("微软雅黑", 10F);
""")

# ---------- R6: label2 + R7: 新增控件属性块 ----------
s = rep(s,
u"""            this.label2.TabIndex = 206;
            this.label2.Text = "初始穴位选择";
            // 
            // Form_TestMeasureHigh
            // 
""",
u"""            this.label2.TabIndex = 206;
            //===== 2026-12-27 修改：统一字体微软雅黑 10 号（旧行保留在下面注释里）=====
            //this.label2.Text = "初始穴位选择";
            this.label2.Text = "初始穴位选择";
            this.label2.Font = new System.Drawing.Font("微软雅黑", 10F);
            // 
            // labelTurntable
            // 
            //===== 2026-12-27 新增：转盘选择标签（与 label1/label2 同一列 x=974，放在最上面一行）=====
            this.labelTurntable.AutoSize = true;
            this.labelTurntable.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.labelTurntable.ForeColor = System.Drawing.Color.Black;
            this.labelTurntable.Location = new System.Drawing.Point(974, 24);
            this.labelTurntable.Name = "labelTurntable";
            this.labelTurntable.TabIndex = 207;
            this.labelTurntable.Text = "转盘选择";
            // 
            // cmbTurntable
            // 
            //===== 2026-12-27 新增：转盘选择下拉框（左转盘 / 右转盘，不允许手输）=====
            this.cmbTurntable.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTurntable.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.cmbTurntable.FormattingEnabled = true;
            this.cmbTurntable.Items.AddRange(new object[] {
            "左转盘",
            "右转盘"});
            this.cmbTurntable.Location = new System.Drawing.Point(1085, 20);
            this.cmbTurntable.Name = "cmbTurntable";
            this.cmbTurntable.Size = new System.Drawing.Size(117, 25);
            this.cmbTurntable.TabIndex = 208;
            this.cmbTurntable.SelectedIndexChanged += new System.EventHandler(this.cmbTurntable_SelectedIndexChanged);
            // 
            // lblStatus
            // 
            //===== 2026-12-27 新增：测量状态/进度（线程里通过 BeginInvoke 刷新）=====
            this.lblStatus.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(60)))), ((int)(((byte)(100)))));
            this.lblStatus.Location = new System.Drawing.Point(974, 242);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(452, 44);
            this.lblStatus.TabIndex = 209;
            this.lblStatus.Text = "状态：就绪";
            // 
            // lblAxisPos
            // 
            //===== 2026-12-27 新增：左右转盘 R 轴当前角度（timer1 每 200ms 刷一次）=====
            this.lblAxisPos.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblAxisPos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(100)))), ((int)(((byte)(112)))));
            this.lblAxisPos.Location = new System.Drawing.Point(974, 294);
            this.lblAxisPos.Name = "lblAxisPos";
            this.lblAxisPos.Size = new System.Drawing.Size(452, 22);
            this.lblAxisPos.TabIndex = 210;
            this.lblAxisPos.Text = "转盘角度：左 --°  右 --°";
            // 
            // lblTip
            // 
            //===== 2026-12-27 新增：本页操作说明/口径 =====")
            this.lblTip.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblTip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(110)))), ((int)(((byte)(124)))));
            this.lblTip.Location = new System.Drawing.Point(974, 324);
            this.lblTip.Name = "lblTip";
            this.lblTip.Size = new System.Drawing.Size(510, 88);
            this.lblTip.TabIndex = 211;
            this.lblTip.Text = "说明：\\r\\n1) 左转盘读 A3 测头(ID01)，右转盘读 B6 测头(ID03)。\\r\\n2) 穴位一键测量：每穴读一次测高 → 写表 → 转盘转 45°，共 8 个穴位（第 8 穴测完不再转）。\\r\\n3) 测量位置 1~6 = 表格对应列；初始穴位 = 第一个穴位的穴号（依次 +1，超过 8 回到 1）。\\r\\n4) 测完自动保存，也可点【保存】写盘：MachineParameter\\\\MeasureHighData.ini";
            // 
            // Form_TestMeasureHigh
            // 
""")

# 上面 U 串里有一处多余的 ") 修正：把换行前的注释行写坏的地方修回来
s = s.replace(u"//===== 2026-12-27 新增：本页操作说明/口径 =====)\n", u"//===== 2026-12-27 新增：本页操作说明/口径 =====\n")

# ---------- R8: Form 属性 / Controls.Add / Load / FormClosing ----------
s = rep(s,
u"""            this.ClientSize = new System.Drawing.Size(1503, 646);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.intStartIndex);
            this.Controls.Add(this.label1);
""",
u"""            this.ClientSize = new System.Drawing.Size(1503, 646);
            //===== 2026-12-27 新增：转盘下拉 / 状态 / 角度 / 说明 加入窗体（旧控件顺序保留）=====
            this.Controls.Add(this.lblTip);
            this.Controls.Add(this.lblAxisPos);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cmbTurntable);
            this.Controls.Add(this.labelTurntable);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.intStartIndex);
            this.Controls.Add(this.label1);
""")

s = rep(s,
u"""            this.Name = "Form_TestMeasureHigh";
            this.Text = "点胶轨迹示教";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Form_UpDownRelation_Load);
""",
u"""            this.Name = "Form_TestMeasureHigh";
            //===== 2026-12-27 修改：标题从模板带过来的「点胶轨迹示教」改成实际用途（旧行保留在下面注释里）=====
            //this.Text = "点胶轨迹示教";
            this.Text = "转盘测高测试";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Form_UpDownRelation_Load);
            //===== 2026-12-27 新增：关闭窗体时停掉测量线程/转盘（协作式停止，见 Form_TestMeasureHigh_FormClosing）=====
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form_TestMeasureHigh_FormClosing);
""")

# ---------- R9: 字段声明 ----------
s = rep(s,
u"""        private System.Windows.Forms.Label label2;
    }
}""",
u"""        private System.Windows.Forms.Label label2;
        //===== 2026-12-27 新增：转盘选择 / 状态 / 角度 / 说明 控件字段 =====
        private System.Windows.Forms.Label labelTurntable;
        private System.Windows.Forms.ComboBox cmbTurntable;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblAxisPos;
        private System.Windows.Forms.Label lblTip;
    }
}""")

if s == orig:
    raise SystemExit("没有任何改动")
write_text(P, s)
print("designer patched, lines =", s.count("\n"))
