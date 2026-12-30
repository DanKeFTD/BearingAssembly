# -*- coding: utf-8 -*-
# 2026-12-19 A3 拍照位改成和 A6/B6 同款控件；三个工位测高面板统一尺寸布局并美化
import io, os, re

root = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1219删除点胶流程"
base = os.path.join(root, r"MainCode\03—FormStation\MovePara\FormABStationPara")

def crlf(t):
    t = t.replace("\r\n", "\n").replace("\n", "\r\n")
    return t

def comment_block(t):
    out = []
    for l in t.replace("\r\n", "\n").split("\n"):
        if l.strip() == "":
            out.append("")
        elif l.lstrip().startswith("//"):
            out.append(l)
        else:
            out.append("//" + l)
    return "\r\n".join(out)

# ============================================================
# 1) A3：工位位置面板改版
# ============================================================
f3 = os.path.join(base, "Form_A3GluePos.cs")
s = io.open(f3, "r", encoding="utf-8-sig", newline="").read()

def rep(old, new):
    global s
    assert s.count(old) == 1, (old[:60], s.count(old))
    s = s.replace(old, new)

rep(
"        //===== 2026-12-19 修改：工位位置面板去掉测高X/Y/Z，测高输入框字段一并注释（旧代码保留在下面注释里）=====\r\n"
"        //private NumericUpDown _numMeasureX, _numMeasureY, _numMeasureZ;\r\n"
"        private NumericUpDown _numPhotoX, _numPhotoY, _numPhotoZ;\r\n",
"        //===== 2026-12-19 修改：工位位置面板去掉测高X/Y/Z，测高输入框字段一并注释（旧代码保留在下面注释里）=====\r\n"
"        //private NumericUpDown _numMeasureX, _numMeasureY, _numMeasureZ;\r\n"
"        //===== 2026-12-19 修改：拍照位改成与 A6/B6 工位页同款的 LabelX + DoubleInput + ButtonX 控件（旧 NumericUpDown 字段注释保留）=====\r\n"
"        //private NumericUpDown _numPhotoX, _numPhotoY, _numPhotoZ;\r\n"
"        private DevComponents.DotNetBar.LabelX _lblHeader_PhotoX, _lblHeader_PhotoY, _lblHeader_PhotoZ;\r\n"
"        private DevComponents.Editors.DoubleInput _dinPhotoX, _dinPhotoY, _dinPhotoZ;\r\n"
)

# 替换整个「工位位置示教面板」region
start_marker = "        #region 工位位置示教面板（测高位 / 拍照位）\r\n"
end_marker = "        #region 测高点参数列表（10 点）\r\n"
i0 = s.index(start_marker)
i1 = s.index(end_marker)
old_region = s[i0:i1]

NEW_TEACH = crlf(r'''        #region 工位位置示教面板（拍照位，控件与 A6/B6 工位页的表格一致）

        /// <summary>
        /// 用代码生成"工位位置"面板：拍照X/Y/Z 一行的 TableLayoutPanel。
        /// 2026-12-19 改版：原来是自己搭的 NumericUpDown + 普通 Button（"移动 / 取当前"），
        /// 现在改成和 A6/B6 工位页完全同款的控件组合 —— TableLayoutPanel + LabelX（点标题移动轴、到位变绿）
        /// + DoubleInput（0.000 显示）+ ButtonX（"写入"取当前位）；旧代码整段注释保留在下面。
        /// 位置对应自动流程：拍照 = Step20~Step22。
        /// </summary>
        private void BuildTeachPanel()
        {
            if (_teachPanelBuilt) return;
            _teachPanelBuilt = true;

            _grpTeach = new GroupBox();
            _grpTeach.Text = "工位位置（自动流程：拍照 → 点胶 → 涂胶检测）";
            _grpTeach.Location = new Point(500, 14);
            //===== 2026-12-19 修改：面板改成与 A6/B6 同款表格并做美化，尺寸 650x140→654x144（旧样式保留在下面注释里）=====
            //_grpTeach.Size = new Size(650, 140);
            //_grpTeach.ForeColor = Color.Black;
            _grpTeach.Size = new Size(654, 144);
            _grpTeach.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            _grpTeach.ForeColor = Color.FromArgb(30, 60, 100);
            _grpTeach.BackColor = Color.FromArgb(245, 247, 250);
            _grpTeach.TabIndex = 92;

            // 与 A6/B6 的 tbl_G0 同款：灰底带单元格边框，列宽 100 + 150×3，行高 24/28/28
            TableLayoutPanel tbl = new TableLayoutPanel();
            tbl.BackColor = Color.FromArgb(211, 211, 211);
            tbl.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tbl.ColumnCount = 4;
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tbl.RowCount = 3;
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tbl.Location = new Point(12, 28);
            tbl.Size = new Size(554, 82);
            tbl.ForeColor = Color.Black;
            tbl.TabIndex = 0;

            // 第 0 列：行标题（与 A6/B6 一样：名称 / 数据： / 获取当前位置）
            tbl.Controls.Add(MakeTeachLabel("拍照位", 92, 17, StringAlignment.Far, false), 0, 0);
            tbl.Controls.Add(MakeTeachLabel("数据：", 92, 22, StringAlignment.Far, false), 0, 1);
            DevComponents.DotNetBar.LabelX lblUpdate = MakeTeachLabel("获取当前位置", 92, 17, StringAlignment.Far, false);
            lblUpdate.Font = new Font("宋体", 8F);
            tbl.Controls.Add(lblUpdate, 0, 2);

            // 第 1~3 列：拍照X / 拍照Y / 拍照Z（标题可点=移动轴，写入=取当前轴位置）
            _lblHeader_PhotoX = MakeTeachLabel("拍照X", 140, 17, StringAlignment.Center, true);
            _lblHeader_PhotoY = MakeTeachLabel("拍照Y", 140, 17, StringAlignment.Center, true);
            _lblHeader_PhotoZ = MakeTeachLabel("拍照Z", 140, 17, StringAlignment.Center, true);
            _dinPhotoX = MakeTeachInput();
            _dinPhotoY = MakeTeachInput();
            _dinPhotoZ = MakeTeachInput();

            DevComponents.DotNetBar.ButtonX btnPhotoX = MakeTeachButton();
            DevComponents.DotNetBar.ButtonX btnPhotoY = MakeTeachButton();
            DevComponents.DotNetBar.ButtonX btnPhotoZ = MakeTeachButton();

            _lblHeader_PhotoX.Click += (s, e) => MoveTo(MainData.LeftDownGreaseX, _dinPhotoX, "拍照X");
            _lblHeader_PhotoY.Click += (s, e) => MoveTo(MainData.LeftDownGreaseY, _dinPhotoY, "拍照Y");
            _lblHeader_PhotoZ.Click += (s, e) => MoveTo(MainData.LeftDownGreaseZ, _dinPhotoZ, "拍照Z");
            btnPhotoX.Click += (s, e) => UpdateFromAxis(_dinPhotoX, MainData.LeftDownGreaseX, "拍照X");
            btnPhotoY.Click += (s, e) => UpdateFromAxis(_dinPhotoY, MainData.LeftDownGreaseY, "拍照Y");
            btnPhotoZ.Click += (s, e) => UpdateFromAxis(_dinPhotoZ, MainData.LeftDownGreaseZ, "拍照Z");

            tbl.Controls.Add(_lblHeader_PhotoX, 1, 0);
            tbl.Controls.Add(_dinPhotoX, 1, 1);
            tbl.Controls.Add(btnPhotoX, 1, 2);
            tbl.Controls.Add(_lblHeader_PhotoY, 2, 0);
            tbl.Controls.Add(_dinPhotoY, 2, 1);
            tbl.Controls.Add(btnPhotoY, 2, 2);
            tbl.Controls.Add(_lblHeader_PhotoZ, 3, 0);
            tbl.Controls.Add(_dinPhotoZ, 3, 1);
            tbl.Controls.Add(btnPhotoZ, 3, 2);

            Label lblTip = new Label();
            lblTip.Text = "提示：点击标题移动轴 /【写入】取当前位；三坐标全 0 = 未示教，自动流程会跳过；改完点【保存】写入 StationPara.ini";
            //===== 2026-12-19 修改：提示行跟随新面板下移并统一字体（旧位置 12,112 注释保留）=====
            //lblTip.Location = new Point(12, 112);
            //lblTip.ForeColor = Color.DimGray;
            lblTip.Location = new Point(12, 116);
            lblTip.Size = new Size(630, 20);
            lblTip.Font = new Font("微软雅黑", 8.25F);
            lblTip.ForeColor = Color.FromArgb(90, 100, 112);

            _grpTeach.Controls.Add(tbl);
            _grpTeach.Controls.Add(lblTip);
            this.Controls.Add(_grpTeach);
        }

        /// <summary>与 A6/B6 设计器里 LabelX 同款的单元格标签（透明底、宋体 9 号、可点击时手型光标）</summary>
        private static DevComponents.DotNetBar.LabelX MakeTeachLabel(string text, int width, int height, StringAlignment align, bool clickable)
        {
            DevComponents.DotNetBar.LabelX lbl = new DevComponents.DotNetBar.LabelX();
            lbl.Anchor = AnchorStyles.Left;
            lbl.BackColor = Color.Transparent;
            lbl.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            lbl.Font = new Font("宋体", 9F);
            lbl.ForeColor = Color.Black;
            lbl.Size = new Size(width, height);
            lbl.Text = text;
            lbl.TextAlignment = align;
            if (clickable) lbl.Cursor = Cursors.Hand;
            return lbl;
        }

        /// <summary>与 A6/B6 设计器里 din_UpPhotoX 同款的 DoubleInput（0.000 居中显示、可自由输入）</summary>
        private static DevComponents.Editors.DoubleInput MakeTeachInput()
        {
            DevComponents.Editors.DoubleInput din = new DevComponents.Editors.DoubleInput();
            din.Anchor = AnchorStyles.Left;
            din.BackColor = Color.White;
            din.BackgroundStyle.BackColor = SystemColors.ActiveCaption;
            din.BackgroundStyle.Class = "DateTimeInputBackground";
            din.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            din.ButtonFreeText.Checked = true;
            din.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            din.DisplayFormat = "0.000";
            din.ForeColor = Color.Black;
            din.FreeTextEntryMode = true;
            din.Increment = 1D;
            din.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            din.MaxValue = 999999D;
            din.Size = new Size(140, 25);
            return din;
        }

        /// <summary>与 A6/B6 设计器里 bt_UpDate_UpPhotoX 同款的扁平 ButtonX（文字"写入"）</summary>
        private static DevComponents.DotNetBar.ButtonX MakeTeachButton()
        {
            DevComponents.DotNetBar.ButtonX btn = new DevComponents.DotNetBar.ButtonX();
            btn.AccessibleRole = AccessibleRole.PushButton;
            btn.Anchor = AnchorStyles.Left;
            btn.Checked = true;
            btn.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            btn.Size = new Size(140, 20);
            btn.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            btn.Text = "写入";
            return btn;
        }

        /// <summary>参数 → 界面</summary>
        private void ShowTeachToUI()
        {
            if (!_teachPanelBuilt) return;
            //SetNumValue(_numMeasureX, _para.MeasureX);
            //SetNumValue(_numMeasureY, _para.MeasureY);
            //SetNumValue(_numMeasureZ, _para.MeasureZ);
            //===== 2026-12-19 修改：改成与 A6/B6 同款的 DoubleInput，原来的 NumericUpDown 赋值注释保留 =====
            //SetNumValue(_numPhotoX, _para.UpPhotoX);
            //SetNumValue(_numPhotoY, _para.UpPhotoY);
            //SetNumValue(_numPhotoZ, _para.UpPhotoZ);
            _dinPhotoX.Value = _para.UpPhotoX;
            _dinPhotoY.Value = _para.UpPhotoY;
            _dinPhotoZ.Value = _para.UpPhotoZ;
        }

        /// <summary>界面 → 参数（改动同时记入"数据修改记录"）</summary>
        private void GetTeachFromUI()
        {
            if (!_teachPanelBuilt) return;
            //RecordParamChange("A3涂胶工位—测高X", _para.MeasureX, (double)_numMeasureX.Value, v => _para.MeasureX = v);
            //RecordParamChange("A3涂胶工位—测高Y", _para.MeasureY, (double)_numMeasureY.Value, v => _para.MeasureY = v);
            //RecordParamChange("A3涂胶工位—测高Z", _para.MeasureZ, (double)_numMeasureZ.Value, v => _para.MeasureZ = v);
            //===== 2026-12-19 修改：改成与 A6/B6 同款的 DoubleInput，原来的 NumericUpDown 取值注释保留 =====
            //RecordParamChange("A3涂胶工位—拍照X", _para.UpPhotoX, (double)_numPhotoX.Value, v => _para.UpPhotoX = v);
            //RecordParamChange("A3涂胶工位—拍照Y", _para.UpPhotoY, (double)_numPhotoY.Value, v => _para.UpPhotoY = v);
            //RecordParamChange("A3涂胶工位—拍照Z", _para.UpPhotoZ, (double)_numPhotoZ.Value, v => _para.UpPhotoZ = v);
            RecordParamChange("A3涂胶工位—拍照X", _para.UpPhotoX, (double)_dinPhotoX.Value, v => _para.UpPhotoX = v);
            RecordParamChange("A3涂胶工位—拍照Y", _para.UpPhotoY, (double)_dinPhotoY.Value, v => _para.UpPhotoY = v);
            RecordParamChange("A3涂胶工位—拍照Z", _para.UpPhotoZ, (double)_dinPhotoZ.Value, v => _para.UpPhotoZ = v);
        }

        //===== 2026-12-19 修改：以下旧的自绘行代码（NumericUpDown + 普通 Button「移动/取当前」+ SetNumValue）已被上面与 A6/B6 同款的控件替换，整段注释保留 =====
''') + comment_block(old_region)

s = s[:i0] + NEW_TEACH + s[i1:]

# timer1_Tick：拍照标题到位变绿
rep(
"                form_A3LowerWipeCylinder.ShowStatue();\r\n"
"\r\n"
"                // 本窗口无关联轴参数\r\n",
"                form_A3LowerWipeCylinder.ShowStatue();\r\n"
"\r\n"
"                //===== 2026-12-19 修改：和 A6/B6 一样，拍照标题到位变绿（旧版本这里没有到位判断）=====\r\n"
"                if (_lblHeader_PhotoX != null)\r\n"
"                {\r\n"
"                    _lblHeader_PhotoX.BackColor = IsPositionMatched(MainData.LeftDownGreaseX, (double)_dinPhotoX.Value) ? Color.LightGreen : Color.Transparent;\r\n"
"                    _lblHeader_PhotoY.BackColor = IsPositionMatched(MainData.LeftDownGreaseY, (double)_dinPhotoY.Value) ? Color.LightGreen : Color.Transparent;\r\n"
"                    _lblHeader_PhotoZ.BackColor = IsPositionMatched(MainData.LeftDownGreaseZ, (double)_dinPhotoZ.Value) ? Color.LightGreen : Color.Transparent;\r\n"
"                }\r\n"
"\r\n"
"                // 本窗口无关联轴参数\r\n"
)

io.open(f3, "w", encoding="utf-8-sig", newline="").write(s)
print("A3 teach panel replaced")

# ============================================================
# 2) 三个窗体的测高面板：统一尺寸/布局 + 美化
# ============================================================
MEASURE_BEGIN = "        private void BuildMeasurePanel()\r\n"
MEASURE_END = "        /// <summary>【取当前位到选中行】"

def build_new_measure(loc_old_comment, size_old_comment, dgv_old, btn_old, tip_block_old, new_loc):
    return crlf(r'''        private void BuildMeasurePanel()
        {
            if (_measurePanelBuilt) return;
            _measurePanelBuilt = true;

            _grpMeasure = new GroupBox();
            _grpMeasure.Text = "测高点参数（10 点）";
            //===== 2026-12-19 修改：A3/A6/B6 三个工位的测高面板统一尺寸与内部布局，并做美化（旧位置/尺寸保留在下面注释里）=====
@@LOC_OLD@@
            _grpMeasure.Location = new Point(@@NEWLOC@@);
@@SIZE_OLD@@
            _grpMeasure.Size = new Size(654, 246);
            _grpMeasure.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            _grpMeasure.ForeColor = Color.FromArgb(30, 60, 100);
            _grpMeasure.BackColor = Color.FromArgb(245, 247, 250);
            _grpMeasure.TabIndex = 93;

            _dgvMeasure = new DataGridView();
            //===== 2026-12-19 修改：表格统一大小并套用统一表头(蓝底白字)/斑马纹/选中色样式（旧位置/尺寸保留在下面注释里）=====
@@DGV_OLD@@
            _dgvMeasure.Location = new Point(12, 28);
            _dgvMeasure.Size = new Size(490, 206);
            _dgvMeasure.AllowUserToAddRows = false;
            _dgvMeasure.AllowUserToDeleteRows = false;
            _dgvMeasure.AllowUserToResizeRows = false;
            _dgvMeasure.BackgroundColor = Color.White;
            _dgvMeasure.BorderStyle = BorderStyle.FixedSingle;
            _dgvMeasure.GridColor = Color.FromArgb(220, 226, 234);
            _dgvMeasure.RowHeadersVisible = false;
            _dgvMeasure.MultiSelect = false;
            _dgvMeasure.SelectionMode = DataGridViewSelectionMode.CellSelect;
            //===== 2026-12-19 修改：表头改为固定 30 高、蓝底白字（旧 AutoSize/23 高 注释保留）=====
            //_dgvMeasure.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _dgvMeasure.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _dgvMeasure.ColumnHeadersHeight = 30;
            _dgvMeasure.EnableHeadersVisualStyles = false;
            _dgvMeasure.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(47, 111, 176);
            _dgvMeasure.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _dgvMeasure.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(47, 111, 176);
            _dgvMeasure.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            _dgvMeasure.ColumnHeadersDefaultCellStyle.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            _dgvMeasure.DefaultCellStyle.Font = new Font("微软雅黑", 9F);
            _dgvMeasure.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 230, 247);
            _dgvMeasure.DefaultCellStyle.SelectionForeColor = Color.Black;
            _dgvMeasure.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 249, 252);
            _dgvMeasure.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _dgvMeasure.RowTemplate.Height = 24;
            _dgvMeasure.EditMode = DataGridViewEditMode.EditOnEnter;   // 复选框单击即可勾选
            _dgvMeasure.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;

            Button btnTakeCur = new Button();
            btnTakeCur.Text = "取当前位到选中行";
            //===== 2026-12-19 修改：按钮统一位置/大小并改成蓝色扁平按钮（旧位置/尺寸保留在下面注释里）=====
@@BTN_OLD@@
            btnTakeCur.Location = new Point(514, 30);
            btnTakeCur.Size = new Size(128, 36);
            btnTakeCur.FlatStyle = FlatStyle.Flat;
            btnTakeCur.FlatAppearance.BorderSize = 0;
            btnTakeCur.BackColor = Color.FromArgb(47, 111, 176);
            btnTakeCur.ForeColor = Color.White;
            btnTakeCur.Font = new Font("微软雅黑", 9F);
            btnTakeCur.Cursor = Cursors.Hand;
            btnTakeCur.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 132, 202);
            btnTakeCur.FlatAppearance.MouseDownBackColor = Color.FromArgb(36, 92, 150);
            btnTakeCur.Click += btnMeasureTakeCurrent_Click;

            Label lblTip = new Label();
            //===== 2026-12-19 修改：提示文字统一排版/位置/字体（旧文字、位置、尺寸保留在下面注释里）=====
@@TIP_OLD@@
            lblTip.Text = "勾选【启用】= 参与测高\r\n三坐标全 0 = 未示教\r\n选中行 →【取当前位】\r\n改完点【保存】写入\r\nStationPara.ini";
            lblTip.Location = new Point(514, 78);
            lblTip.Size = new Size(128, 146);
            lblTip.Font = new Font("微软雅黑", 8.25F);
            lblTip.ForeColor = Color.FromArgb(90, 100, 112);

            _grpMeasure.Controls.Add(_dgvMeasure);
            _grpMeasure.Controls.Add(btnTakeCur);
            _grpMeasure.Controls.Add(lblTip);
            this.Controls.Add(_grpMeasure);
        }

''').replace("@@LOC_OLD@@", loc_old_comment).replace("@@NEWLOC@@", new_loc) \
    .replace("@@SIZE_OLD@@", size_old_comment).replace("@@DGV_OLD@@", dgv_old) \
    .replace("@@BTN_OLD@@", btn_old).replace("@@TIP_OLD@@", tip_block_old)

def old_comment_lines(block_text):
    """把一段旧代码逐行加 // 注释（空行保留）"""
    return comment_block(block_text)

def patch_measure(fn, new_loc, is_a3):
    f = os.path.join(base, fn)
    t = io.open(f, "r", encoding="utf-8-sig", newline="").read()
    a = t.index(MEASURE_BEGIN)
    b = t.index(MEASURE_END)
    old = t[a:b]

    # 从旧代码里抽取要保留为注释的关键行
    def find_line(sub):
        for l in old.split("\r\n"):
            if sub in l:
                return l
        raise AssertionError((fn, sub))

    if is_a3:
        loc_old = "            //" + find_line("_grpMeasure.Location").strip() + "\r\n"
        size_old = "            //" + find_line("_grpMeasure.Size").strip() + "\r\n"
        dgv_old = ("            //" + find_line("_dgvMeasure.Location").strip() + "\r\n"
                   "            //" + find_line("_dgvMeasure.Size").strip() + "\r\n")
        btn_old = ("            //" + find_line("btnTakeCur.Location").strip() + "\r\n"
                   "            //" + find_line("btnTakeCur.Size").strip() + "\r\n")
        tip_old = ("            //" + find_line("lblTip.Text").strip() + "\r\n"
                   "            //" + find_line("lblTip.Location").strip() + "\r\n"
                   "            //" + find_line("lblTip.Size").strip() + "\r\n"
                   "            //lblTip.ForeColor = Color.DimGray;\r\n")
    else:
        loc_old = "            //_grpMeasure.Location = new Point(500, 362);\r\n"
        size_old = "            //_grpMeasure.Size = new Size(654, 246);\r\n"
        dgv_old = ("            //_dgvMeasure.Location = new Point(8, 20);\r\n"
                   "            //_dgvMeasure.Size = new Size(498, 218);\r\n")
        btn_old = ("            //btnTakeCur.Location = new Point(514, 24);\r\n"
                   "            //btnTakeCur.Size = new Size(132, 40);\r\n")
        tip_old = ("            //lblTip.Text = \"勾选启用 = 参与测高。\\r\\n三坐标全 0 = 未示教。\\r\\n先选中行 → 取当前位。\\r\\n改完点【保存】写入\\r\\nStationPara.ini。\";\r\n"
                   "            //lblTip.Location = new Point(514, 72);\r\n"
                   "            //lblTip.Size = new Size(132, 120);\r\n")

    new_method = build_new_measure(loc_old, size_old, dgv_old, btn_old, tip_old, new_loc)
    # 旧方法整段注释保留
    old_comment = ("        //===== 2026-12-19 修改：旧的测高面板生成代码已按统一版式重写，旧代码整段注释保留在下面 =====\r\n"
                   + comment_block(old))
    t = t[:a] + new_method + old_comment + t[b:]
    io.open(f, "w", encoding="utf-8-sig", newline="").write(t)
    print("measure panel patched:", fn)

patch_measure("Form_A3GluePos.cs", "500, 170", True)
patch_measure("Form_A6GreasePos.cs", "500, 362", False)
patch_measure("Form_B6GreasePos.cs", "500, 362", False)
print("done")
