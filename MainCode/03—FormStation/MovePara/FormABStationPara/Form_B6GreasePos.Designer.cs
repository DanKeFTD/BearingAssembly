namespace AttachMachine
{
    partial class Form_B6GreasePos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pnl_GroupTag = new System.Windows.Forms.Panel();
            this.tabControl_Cyl = new System.Windows.Forms.TabControl();
            this.tabPage_Cyl_B6 = new System.Windows.Forms.TabPage();
            //===== 2026-12-19 修改：点胶参数已统一在点胶示教里设置，删除本工位页里多余的点胶线参数表格（旧代码保留在下面注释里）=====
//            this.col_LineNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
//            this.col_UsePos = new System.Windows.Forms.DataGridViewCheckBoxColumn();
//            this.col_StartX = new System.Windows.Forms.DataGridViewTextBoxColumn();
//            this.col_StartY = new System.Windows.Forms.DataGridViewTextBoxColumn();
//            this.col_EndX = new System.Windows.Forms.DataGridViewTextBoxColumn();
//            this.col_EndY = new System.Windows.Forms.DataGridViewTextBoxColumn();
//            this.col_OpenX = new System.Windows.Forms.DataGridViewTextBoxColumn();
//            this.col_CloseX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tbl_G0 = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_G0Title = new DevComponents.DotNetBar.LabelX();
            this.lbl_G0Data = new DevComponents.DotNetBar.LabelX();
            this.lbl_G0Update = new DevComponents.DotNetBar.LabelX();
            this.lbl_Header_UpPhotoX = new DevComponents.DotNetBar.LabelX();
            this.din_UpPhotoX = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_UpPhotoX = new DevComponents.DotNetBar.ButtonX();
            this.lbl_Header_UpPhotoZ = new DevComponents.DotNetBar.LabelX();
            this.din_UpPhotoZ = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_UpPhotoZ = new DevComponents.DotNetBar.ButtonX();
            this.lbl_Header_WaitZ = new DevComponents.DotNetBar.LabelX();
            this.din_WaitZ = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_WaitZ = new DevComponents.DotNetBar.ButtonX();
            //===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（测高参数统一在测高点参数表里维护），设计器里旧的 tbl_G1 及子控件全部注释保留（旧代码保留在下面注释里）=====
//            this.tbl_G1 = new System.Windows.Forms.TableLayoutPanel();
//            this.lbl_G1Title = new DevComponents.DotNetBar.LabelX();
//            this.lbl_G1Data = new DevComponents.DotNetBar.LabelX();
//            this.lbl_G1Update = new DevComponents.DotNetBar.LabelX();
//            this.lbl_Header_MeasureX = new DevComponents.DotNetBar.LabelX();
//            this.din_MeasureX = new DevComponents.Editors.DoubleInput();
//            this.bt_UpDate_MeasureX = new DevComponents.DotNetBar.ButtonX();
//            this.lbl_Header_MeasureY = new DevComponents.DotNetBar.LabelX();
//            this.din_MeasureY = new DevComponents.Editors.DoubleInput();
//            this.bt_UpDate_MeasureY = new DevComponents.DotNetBar.ButtonX();
//            this.lbl_Header_MeasureZ = new DevComponents.DotNetBar.LabelX();
//            this.din_MeasureZ = new DevComponents.Editors.DoubleInput();
//            this.bt_UpDate_MeasureZ = new DevComponents.DotNetBar.ButtonX();
            //===== 2026-12-28 修改：针头校验/清洗已统一到针头设置页（NeedlePara.ini），工位页删除这两张表（旧代码注释保留在下面）=====
//            this.tbl_G2 = new System.Windows.Forms.TableLayoutPanel();
//            this.lbl_G2Title = new DevComponents.DotNetBar.LabelX();
//            this.lbl_G2Data = new DevComponents.DotNetBar.LabelX();
//            this.lbl_G2Update = new DevComponents.DotNetBar.LabelX();
//            this.lbl_Header_CalbNeedleX = new DevComponents.DotNetBar.LabelX();
//            this.din_CalbNeedleX = new DevComponents.Editors.DoubleInput();
//            this.lbl_Header_CalbNeedleY = new DevComponents.DotNetBar.LabelX();
//            this.din_CalbNeedleY = new DevComponents.Editors.DoubleInput();
//            this.lbl_Header_CalbNeedleZ = new DevComponents.DotNetBar.LabelX();
//            this.din_CalbNeedleZ = new DevComponents.Editors.DoubleInput();
//            this.tbl_G3 = new System.Windows.Forms.TableLayoutPanel();
//            this.lbl_G3Title = new DevComponents.DotNetBar.LabelX();
//            this.lbl_G3Data = new DevComponents.DotNetBar.LabelX();
//            this.lbl_G3Update = new DevComponents.DotNetBar.LabelX();
//            this.lbl_Header_CleanNeedleX = new DevComponents.DotNetBar.LabelX();
//            this.din_CleanNeedleX = new DevComponents.Editors.DoubleInput();
//            this.lbl_Header_CleanNeedleY = new DevComponents.DotNetBar.LabelX();
//            this.din_CleanNeedleY = new DevComponents.Editors.DoubleInput();
//            this.lbl_Header_CleanNeedleZ = new DevComponents.DotNetBar.LabelX();
//            this.din_CleanNeedleZ = new DevComponents.Editors.DoubleInput();
            //===== 2026-12-19 修改：点胶Z 已统一在点胶示教里设置，删除 A6/B6 工位页里多余的『点胶Z』输入项（旧代码保留在下面注释里）=====
//            this.lbl_Header_DispenseZ = new DevComponents.DotNetBar.LabelX();
//            this.din_DispenseZ = new DevComponents.Editors.DoubleInput();
            //===== 2026-12-19 修改：点胶参数已统一在点胶示教里设置，删除本工位页里多余的点胶线参数表格（旧代码保留在下面注释里）=====
//            this.dgv_Lines = new System.Windows.Forms.DataGridView();
            this.btn_SavePara = new DevComponents.DotNetBar.ButtonX();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tbl_G0.SuspendLayout();
            //===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（测高参数统一在测高点参数表里维护），设计器里旧的 tbl_G1 及子控件全部注释保留（旧代码保留在下面注释里）=====
//            this.tbl_G1.SuspendLayout();
//            this.tbl_G2.SuspendLayout();
//            this.tbl_G3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.din_UpPhotoX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_UpPhotoZ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_WaitZ)).BeginInit();
            //===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（测高参数统一在测高点参数表里维护），设计器里旧的 tbl_G1 及子控件全部注释保留（旧代码保留在下面注释里）=====
//            ((System.ComponentModel.ISupportInitialize)(this.din_MeasureX)).BeginInit();
//            ((System.ComponentModel.ISupportInitialize)(this.din_MeasureY)).BeginInit();
//            ((System.ComponentModel.ISupportInitialize)(this.din_MeasureZ)).BeginInit();
//            ((System.ComponentModel.ISupportInitialize)(this.din_CalbNeedleX)).BeginInit();
//            ((System.ComponentModel.ISupportInitialize)(this.din_CalbNeedleY)).BeginInit();
//            ((System.ComponentModel.ISupportInitialize)(this.din_CalbNeedleZ)).BeginInit();
//            ((System.ComponentModel.ISupportInitialize)(this.din_CleanNeedleX)).BeginInit();
//            ((System.ComponentModel.ISupportInitialize)(this.din_CleanNeedleY)).BeginInit();
//            ((System.ComponentModel.ISupportInitialize)(this.din_CleanNeedleZ)).BeginInit();
            //===== 2026-12-19 修改：点胶Z 已统一在点胶示教里设置，删除 A6/B6 工位页里多余的『点胶Z』输入项（旧代码保留在下面注释里）=====
//            ((System.ComponentModel.ISupportInitialize)(this.din_DispenseZ)).BeginInit();
            this.SuspendLayout();
            //===== 2026-12-19 修改：点胶参数已统一在点胶示教里设置，删除本工位页里多余的点胶线参数表格（旧代码保留在下面注释里）=====
//            // col_LineNo
//this.col_LineNo.HeaderText = "线号";
//this.col_LineNo.Name = "col_LineNo";
//this.col_LineNo.Width = 45;
//this.col_LineNo.ReadOnly = true;
//            // 
//            // col_UsePos
//this.col_UsePos.HeaderText = "启用";
//this.col_UsePos.Name = "col_UsePos";
//this.col_UsePos.Width = 45;
//            // 
//            // col_StartX
//this.col_StartX.HeaderText = "开始X";
//this.col_StartX.Name = "col_StartX";
//this.col_StartX.Width = 80;
//            // 
//            // col_StartY
//this.col_StartY.HeaderText = "开始Y";
//this.col_StartY.Name = "col_StartY";
//this.col_StartY.Width = 80;
//            // 
//            // col_EndX
//this.col_EndX.HeaderText = "终点X";
//this.col_EndX.Name = "col_EndX";
//this.col_EndX.Width = 80;
//            // 
//            // col_EndY
//this.col_EndY.HeaderText = "终点Y";
//this.col_EndY.Name = "col_EndY";
//this.col_EndY.Width = 80;
//            // 
//            // col_OpenX
//this.col_OpenX.HeaderText = "开胶位置X";
//this.col_OpenX.Name = "col_OpenX";
//this.col_OpenX.Width = 90;
//            // 
//            // col_CloseX
//this.col_CloseX.HeaderText = "关胶位置X";
//this.col_CloseX.Name = "col_CloseX";
//this.col_CloseX.Width = 90;
            // 
            // tbl_G0（拍照/等待）
            this.tbl_G0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(211)))), ((int)(((byte)(211)))));
            this.tbl_G0.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tbl_G0.ColumnCount = 4;
            this.tbl_G0.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tbl_G0.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tbl_G0.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tbl_G0.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.lbl_G0Title.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_G0Title.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_G0Title.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_G0Title.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_G0Title.ForeColor = System.Drawing.Color.Black;
            this.lbl_G0Title.Location = new System.Drawing.Point(4, 4);
            this.lbl_G0Title.Name = "lbl_G0Title";
            this.lbl_G0Title.Size = new System.Drawing.Size(92, 17);
            this.lbl_G0Title.TabIndex = 0;
            this.lbl_G0Title.Text = "拍照/等待";
            this.lbl_G0Title.TextAlignment = System.Drawing.StringAlignment.Far;

            this.tbl_G0.Controls.Add(this.lbl_G0Title, 0, 0);
            this.lbl_G0Data.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_G0Data.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_G0Data.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_G0Data.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_G0Data.ForeColor = System.Drawing.Color.Black;
            this.lbl_G0Data.Location = new System.Drawing.Point(4, 29);
            this.lbl_G0Data.Name = "lbl_G0Data";
            this.lbl_G0Data.Size = new System.Drawing.Size(92, 22);
            this.lbl_G0Data.TabIndex = 1;
            this.lbl_G0Data.Text = "数据：";
            this.lbl_G0Data.TextAlignment = System.Drawing.StringAlignment.Far;

            this.tbl_G0.Controls.Add(this.lbl_G0Data, 0, 1);
            this.lbl_G0Update.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_G0Update.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_G0Update.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_G0Update.Font = new System.Drawing.Font("宋体", 8F);
            this.lbl_G0Update.ForeColor = System.Drawing.Color.Black;
            this.lbl_G0Update.Location = new System.Drawing.Point(4, 60);
            this.lbl_G0Update.Name = "lbl_G0Update";
            this.lbl_G0Update.Size = new System.Drawing.Size(92, 17);
            this.lbl_G0Update.TabIndex = 2;
            this.lbl_G0Update.Text = "获取当前位置";
            this.lbl_G0Update.TextAlignment = System.Drawing.StringAlignment.Far;

            this.tbl_G0.Controls.Add(this.lbl_G0Update, 0, 2);
            this.lbl_Header_UpPhotoX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_UpPhotoX.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_UpPhotoX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_UpPhotoX.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_UpPhotoX.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_UpPhotoX.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_UpPhotoX.Location = new System.Drawing.Point(105, 4);
            this.lbl_Header_UpPhotoX.Name = "lbl_Header_UpPhotoX";
            this.lbl_Header_UpPhotoX.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_UpPhotoX.TabIndex = 3;
            this.lbl_Header_UpPhotoX.Text = "上方拍照X";
            this.lbl_Header_UpPhotoX.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_UpPhotoX.Click += new System.EventHandler(this.lbl_Header_UpPhotoX_Click);

            this.tbl_G0.Controls.Add(this.lbl_Header_UpPhotoX, 1, 0);
            this.din_UpPhotoX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.din_UpPhotoX.BackColor = System.Drawing.Color.White;
            //
            //
            //
            this.din_UpPhotoX.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.din_UpPhotoX.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_UpPhotoX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_UpPhotoX.ButtonFreeText.Checked = true;
            this.din_UpPhotoX.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_UpPhotoX.DisplayFormat = "0.000";
            this.din_UpPhotoX.ForeColor = System.Drawing.Color.Black;
            this.din_UpPhotoX.FreeTextEntryMode = true;
            this.din_UpPhotoX.Increment = 1D;
            this.din_UpPhotoX.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.din_UpPhotoX.Location = new System.Drawing.Point(105, 29);
            this.din_UpPhotoX.MaxValue = 999999D;
            this.din_UpPhotoX.Name = "din_UpPhotoX";
            this.din_UpPhotoX.Size = new System.Drawing.Size(140, 25);
            this.din_UpPhotoX.TabIndex = 4;

            this.tbl_G0.Controls.Add(this.din_UpPhotoX, 1, 1);
            this.bt_UpDate_UpPhotoX.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_UpPhotoX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_UpPhotoX.Checked = true;
            this.bt_UpDate_UpPhotoX.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_UpPhotoX.Location = new System.Drawing.Point(105, 59);
            this.bt_UpDate_UpPhotoX.Name = "bt_UpDate_UpPhotoX";
            this.bt_UpDate_UpPhotoX.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_UpPhotoX.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_UpPhotoX.TabIndex = 5;
            this.bt_UpDate_UpPhotoX.Text = "写入";
            this.bt_UpDate_UpPhotoX.Click += new System.EventHandler(this.bt_UpDate_UpPhotoX_Click);

            this.tbl_G0.Controls.Add(this.bt_UpDate_UpPhotoX, 1, 2);
            this.lbl_Header_UpPhotoZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_UpPhotoZ.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_UpPhotoZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_UpPhotoZ.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_UpPhotoZ.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_UpPhotoZ.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_UpPhotoZ.Location = new System.Drawing.Point(256, 4);
            this.lbl_Header_UpPhotoZ.Name = "lbl_Header_UpPhotoZ";
            this.lbl_Header_UpPhotoZ.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_UpPhotoZ.TabIndex = 6;
            this.lbl_Header_UpPhotoZ.Text = "上方拍照Z";
            this.lbl_Header_UpPhotoZ.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_UpPhotoZ.Click += new System.EventHandler(this.lbl_Header_UpPhotoZ_Click);

            this.tbl_G0.Controls.Add(this.lbl_Header_UpPhotoZ, 2, 0);
            this.din_UpPhotoZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.din_UpPhotoZ.BackColor = System.Drawing.Color.White;
            //
            //
            //
            this.din_UpPhotoZ.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.din_UpPhotoZ.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_UpPhotoZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_UpPhotoZ.ButtonFreeText.Checked = true;
            this.din_UpPhotoZ.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_UpPhotoZ.DisplayFormat = "0.000";
            this.din_UpPhotoZ.ForeColor = System.Drawing.Color.Black;
            this.din_UpPhotoZ.FreeTextEntryMode = true;
            this.din_UpPhotoZ.Increment = 1D;
            this.din_UpPhotoZ.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.din_UpPhotoZ.Location = new System.Drawing.Point(256, 29);
            this.din_UpPhotoZ.MaxValue = 999999D;
            this.din_UpPhotoZ.Name = "din_UpPhotoZ";
            this.din_UpPhotoZ.Size = new System.Drawing.Size(140, 25);
            this.din_UpPhotoZ.TabIndex = 7;

            this.tbl_G0.Controls.Add(this.din_UpPhotoZ, 2, 1);
            this.bt_UpDate_UpPhotoZ.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_UpPhotoZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_UpPhotoZ.Checked = true;
            this.bt_UpDate_UpPhotoZ.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_UpPhotoZ.Location = new System.Drawing.Point(256, 59);
            this.bt_UpDate_UpPhotoZ.Name = "bt_UpDate_UpPhotoZ";
            this.bt_UpDate_UpPhotoZ.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_UpPhotoZ.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_UpPhotoZ.TabIndex = 8;
            this.bt_UpDate_UpPhotoZ.Text = "写入";
            this.bt_UpDate_UpPhotoZ.Click += new System.EventHandler(this.bt_UpDate_UpPhotoZ_Click);

            this.tbl_G0.Controls.Add(this.bt_UpDate_UpPhotoZ, 2, 2);
            this.lbl_Header_WaitZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_WaitZ.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_WaitZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_WaitZ.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_WaitZ.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_WaitZ.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_WaitZ.Location = new System.Drawing.Point(407, 4);
            this.lbl_Header_WaitZ.Name = "lbl_Header_WaitZ";
            this.lbl_Header_WaitZ.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_WaitZ.TabIndex = 9;
            this.lbl_Header_WaitZ.Text = "等待Z";
            this.lbl_Header_WaitZ.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_WaitZ.Click += new System.EventHandler(this.lbl_Header_WaitZ_Click);

            this.tbl_G0.Controls.Add(this.lbl_Header_WaitZ, 3, 0);
            this.din_WaitZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.din_WaitZ.BackColor = System.Drawing.Color.White;
            //
            //
            //
            this.din_WaitZ.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.din_WaitZ.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_WaitZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_WaitZ.ButtonFreeText.Checked = true;
            this.din_WaitZ.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_WaitZ.DisplayFormat = "0.000";
            this.din_WaitZ.ForeColor = System.Drawing.Color.Black;
            this.din_WaitZ.FreeTextEntryMode = true;
            this.din_WaitZ.Increment = 1D;
            this.din_WaitZ.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.din_WaitZ.Location = new System.Drawing.Point(407, 29);
            this.din_WaitZ.MaxValue = 999999D;
            this.din_WaitZ.Name = "din_WaitZ";
            this.din_WaitZ.Size = new System.Drawing.Size(140, 25);
            this.din_WaitZ.TabIndex = 10;

            this.tbl_G0.Controls.Add(this.din_WaitZ, 3, 1);
            this.bt_UpDate_WaitZ.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_WaitZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_WaitZ.Checked = true;
            this.bt_UpDate_WaitZ.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_WaitZ.Location = new System.Drawing.Point(407, 59);
            this.bt_UpDate_WaitZ.Name = "bt_UpDate_WaitZ";
            this.bt_UpDate_WaitZ.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_WaitZ.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_WaitZ.TabIndex = 11;
            this.bt_UpDate_WaitZ.Text = "写入";
            this.bt_UpDate_WaitZ.Click += new System.EventHandler(this.bt_UpDate_WaitZ_Click);

            this.tbl_G0.Controls.Add(this.bt_UpDate_WaitZ, 3, 2);
            this.tbl_G0.ForeColor = System.Drawing.Color.Black;
            this.tbl_G0.Location = new System.Drawing.Point(6, 8);
            this.tbl_G0.Name = "tbl_G0";
            this.tbl_G0.RowCount = 3;
            this.tbl_G0.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tbl_G0.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tbl_G0.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tbl_G0.Size = new System.Drawing.Size(554, 82);
            this.tbl_G0.TabIndex = 12;
            // 
            // tbl_G1（测高）
            //===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（测高参数统一在测高点参数表里维护），设计器里旧的 tbl_G1 及子控件全部注释保留（旧代码保留在下面注释里）=====
//            this.tbl_G1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(211)))), ((int)(((byte)(211)))));
//            this.tbl_G1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
//            this.tbl_G1.ColumnCount = 4;
//            this.tbl_G1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
//            this.tbl_G1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
//            this.tbl_G1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
//            this.tbl_G1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
//            this.lbl_G1Title.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.lbl_G1Title.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
//            this.lbl_G1Title.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.lbl_G1Title.Font = new System.Drawing.Font("宋体", 9F);
//            this.lbl_G1Title.ForeColor = System.Drawing.Color.Black;
//            this.lbl_G1Title.Location = new System.Drawing.Point(4, 4);
//            this.lbl_G1Title.Name = "lbl_G1Title";
//            this.lbl_G1Title.Size = new System.Drawing.Size(92, 17);
//            this.lbl_G1Title.TabIndex = 13;
//            this.lbl_G1Title.Text = "测高";
//            this.lbl_G1Title.TextAlignment = System.Drawing.StringAlignment.Far;

            //===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（测高参数统一在测高点参数表里维护），设计器里旧的 tbl_G1 及子控件全部注释保留（旧代码保留在下面注释里）=====
//            this.tbl_G1.Controls.Add(this.lbl_G1Title, 0, 0);
//            this.lbl_G1Data.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.lbl_G1Data.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
//            this.lbl_G1Data.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.lbl_G1Data.Font = new System.Drawing.Font("宋体", 9F);
//            this.lbl_G1Data.ForeColor = System.Drawing.Color.Black;
//            this.lbl_G1Data.Location = new System.Drawing.Point(4, 29);
//            this.lbl_G1Data.Name = "lbl_G1Data";
//            this.lbl_G1Data.Size = new System.Drawing.Size(92, 22);
//            this.lbl_G1Data.TabIndex = 14;
//            this.lbl_G1Data.Text = "数据：";
//            this.lbl_G1Data.TextAlignment = System.Drawing.StringAlignment.Far;

            //===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（测高参数统一在测高点参数表里维护），设计器里旧的 tbl_G1 及子控件全部注释保留（旧代码保留在下面注释里）=====
//            this.tbl_G1.Controls.Add(this.lbl_G1Data, 0, 1);
//            this.lbl_G1Update.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.lbl_G1Update.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
//            this.lbl_G1Update.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.lbl_G1Update.Font = new System.Drawing.Font("宋体", 8F);
//            this.lbl_G1Update.ForeColor = System.Drawing.Color.Black;
//            this.lbl_G1Update.Location = new System.Drawing.Point(4, 60);
//            this.lbl_G1Update.Name = "lbl_G1Update";
//            this.lbl_G1Update.Size = new System.Drawing.Size(92, 17);
//            this.lbl_G1Update.TabIndex = 15;
//            this.lbl_G1Update.Text = "获取当前位置";
//            this.lbl_G1Update.TextAlignment = System.Drawing.StringAlignment.Far;

            //===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（测高参数统一在测高点参数表里维护），设计器里旧的 tbl_G1 及子控件全部注释保留（旧代码保留在下面注释里）=====
//            this.tbl_G1.Controls.Add(this.lbl_G1Update, 0, 2);
//            this.lbl_Header_MeasureX.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.lbl_Header_MeasureX.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
//            this.lbl_Header_MeasureX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.lbl_Header_MeasureX.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.lbl_Header_MeasureX.Font = new System.Drawing.Font("宋体", 9F);
//            this.lbl_Header_MeasureX.ForeColor = System.Drawing.Color.Black;
//            this.lbl_Header_MeasureX.Location = new System.Drawing.Point(105, 4);
//            this.lbl_Header_MeasureX.Name = "lbl_Header_MeasureX";
//            this.lbl_Header_MeasureX.Size = new System.Drawing.Size(140, 17);
//            this.lbl_Header_MeasureX.TabIndex = 16;
//            this.lbl_Header_MeasureX.Text = "测高X";
//            this.lbl_Header_MeasureX.TextAlignment = System.Drawing.StringAlignment.Center;
//            this.lbl_Header_MeasureX.Click += new System.EventHandler(this.lbl_Header_MeasureX_Click);

            //===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（测高参数统一在测高点参数表里维护），设计器里旧的 tbl_G1 及子控件全部注释保留（旧代码保留在下面注释里）=====
//            this.tbl_G1.Controls.Add(this.lbl_Header_MeasureX, 1, 0);
//            this.din_MeasureX.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.din_MeasureX.BackColor = System.Drawing.Color.White;
            //
            //
            //
//            this.din_MeasureX.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
//            this.din_MeasureX.BackgroundStyle.Class = "DateTimeInputBackground";
//            this.din_MeasureX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.din_MeasureX.ButtonFreeText.Checked = true;
//            this.din_MeasureX.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
//            this.din_MeasureX.DisplayFormat = "0.000";
//            this.din_MeasureX.ForeColor = System.Drawing.Color.Black;
//            this.din_MeasureX.FreeTextEntryMode = true;
//            this.din_MeasureX.Increment = 1D;
//            this.din_MeasureX.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
//            this.din_MeasureX.Location = new System.Drawing.Point(105, 29);
//            this.din_MeasureX.MaxValue = 999999D;
//            this.din_MeasureX.Name = "din_MeasureX";
//            this.din_MeasureX.Size = new System.Drawing.Size(140, 25);
//            this.din_MeasureX.TabIndex = 17;

            //===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（测高参数统一在测高点参数表里维护），设计器里旧的 tbl_G1 及子控件全部注释保留（旧代码保留在下面注释里）=====
//            this.tbl_G1.Controls.Add(this.din_MeasureX, 1, 1);
//            this.bt_UpDate_MeasureX.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
//            this.bt_UpDate_MeasureX.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.bt_UpDate_MeasureX.Checked = true;
//            this.bt_UpDate_MeasureX.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
//            this.bt_UpDate_MeasureX.Location = new System.Drawing.Point(105, 59);
//            this.bt_UpDate_MeasureX.Name = "bt_UpDate_MeasureX";
//            this.bt_UpDate_MeasureX.Size = new System.Drawing.Size(140, 20);
//            this.bt_UpDate_MeasureX.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
//            this.bt_UpDate_MeasureX.TabIndex = 18;
//            this.bt_UpDate_MeasureX.Text = "写入";
//            this.bt_UpDate_MeasureX.Click += new System.EventHandler(this.bt_UpDate_MeasureX_Click);

            //===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（测高参数统一在测高点参数表里维护），设计器里旧的 tbl_G1 及子控件全部注释保留（旧代码保留在下面注释里）=====
//            this.tbl_G1.Controls.Add(this.bt_UpDate_MeasureX, 1, 2);
//            this.lbl_Header_MeasureY.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.lbl_Header_MeasureY.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
//            this.lbl_Header_MeasureY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.lbl_Header_MeasureY.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.lbl_Header_MeasureY.Font = new System.Drawing.Font("宋体", 9F);
//            this.lbl_Header_MeasureY.ForeColor = System.Drawing.Color.Black;
//            this.lbl_Header_MeasureY.Location = new System.Drawing.Point(256, 4);
//            this.lbl_Header_MeasureY.Name = "lbl_Header_MeasureY";
//            this.lbl_Header_MeasureY.Size = new System.Drawing.Size(140, 17);
//            this.lbl_Header_MeasureY.TabIndex = 19;
//            this.lbl_Header_MeasureY.Text = "测高Y";
//            this.lbl_Header_MeasureY.TextAlignment = System.Drawing.StringAlignment.Center;
//            this.lbl_Header_MeasureY.Click += new System.EventHandler(this.lbl_Header_MeasureY_Click);

            //===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（测高参数统一在测高点参数表里维护），设计器里旧的 tbl_G1 及子控件全部注释保留（旧代码保留在下面注释里）=====
//            this.tbl_G1.Controls.Add(this.lbl_Header_MeasureY, 2, 0);
//            this.din_MeasureY.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.din_MeasureY.BackColor = System.Drawing.Color.White;
            //
            //
            //
//            this.din_MeasureY.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
//            this.din_MeasureY.BackgroundStyle.Class = "DateTimeInputBackground";
//            this.din_MeasureY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.din_MeasureY.ButtonFreeText.Checked = true;
//            this.din_MeasureY.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
//            this.din_MeasureY.DisplayFormat = "0.000";
//            this.din_MeasureY.ForeColor = System.Drawing.Color.Black;
//            this.din_MeasureY.FreeTextEntryMode = true;
//            this.din_MeasureY.Increment = 1D;
//            this.din_MeasureY.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
//            this.din_MeasureY.Location = new System.Drawing.Point(256, 29);
//            this.din_MeasureY.MaxValue = 999999D;
//            this.din_MeasureY.Name = "din_MeasureY";
//            this.din_MeasureY.Size = new System.Drawing.Size(140, 25);
//            this.din_MeasureY.TabIndex = 20;

            //===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（测高参数统一在测高点参数表里维护），设计器里旧的 tbl_G1 及子控件全部注释保留（旧代码保留在下面注释里）=====
//            this.tbl_G1.Controls.Add(this.din_MeasureY, 2, 1);
//            this.bt_UpDate_MeasureY.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
//            this.bt_UpDate_MeasureY.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.bt_UpDate_MeasureY.Checked = true;
//            this.bt_UpDate_MeasureY.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
//            this.bt_UpDate_MeasureY.Location = new System.Drawing.Point(256, 59);
//            this.bt_UpDate_MeasureY.Name = "bt_UpDate_MeasureY";
//            this.bt_UpDate_MeasureY.Size = new System.Drawing.Size(140, 20);
//            this.bt_UpDate_MeasureY.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
//            this.bt_UpDate_MeasureY.TabIndex = 21;
//            this.bt_UpDate_MeasureY.Text = "写入";
//            this.bt_UpDate_MeasureY.Click += new System.EventHandler(this.bt_UpDate_MeasureY_Click);

            //===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（测高参数统一在测高点参数表里维护），设计器里旧的 tbl_G1 及子控件全部注释保留（旧代码保留在下面注释里）=====
//            this.tbl_G1.Controls.Add(this.bt_UpDate_MeasureY, 2, 2);
//            this.lbl_Header_MeasureZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.lbl_Header_MeasureZ.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
//            this.lbl_Header_MeasureZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.lbl_Header_MeasureZ.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.lbl_Header_MeasureZ.Font = new System.Drawing.Font("宋体", 9F);
//            this.lbl_Header_MeasureZ.ForeColor = System.Drawing.Color.Black;
//            this.lbl_Header_MeasureZ.Location = new System.Drawing.Point(407, 4);
//            this.lbl_Header_MeasureZ.Name = "lbl_Header_MeasureZ";
//            this.lbl_Header_MeasureZ.Size = new System.Drawing.Size(140, 17);
//            this.lbl_Header_MeasureZ.TabIndex = 22;
//            this.lbl_Header_MeasureZ.Text = "测高Z";
//            this.lbl_Header_MeasureZ.TextAlignment = System.Drawing.StringAlignment.Center;
//            this.lbl_Header_MeasureZ.Click += new System.EventHandler(this.lbl_Header_MeasureZ_Click);

            //===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（测高参数统一在测高点参数表里维护），设计器里旧的 tbl_G1 及子控件全部注释保留（旧代码保留在下面注释里）=====
//            this.tbl_G1.Controls.Add(this.lbl_Header_MeasureZ, 3, 0);
//            this.din_MeasureZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.din_MeasureZ.BackColor = System.Drawing.Color.White;
            //
            //
            //
//            this.din_MeasureZ.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
//            this.din_MeasureZ.BackgroundStyle.Class = "DateTimeInputBackground";
//            this.din_MeasureZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.din_MeasureZ.ButtonFreeText.Checked = true;
//            this.din_MeasureZ.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
//            this.din_MeasureZ.DisplayFormat = "0.000";
//            this.din_MeasureZ.ForeColor = System.Drawing.Color.Black;
//            this.din_MeasureZ.FreeTextEntryMode = true;
//            this.din_MeasureZ.Increment = 1D;
//            this.din_MeasureZ.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
//            this.din_MeasureZ.Location = new System.Drawing.Point(407, 29);
//            this.din_MeasureZ.MaxValue = 999999D;
//            this.din_MeasureZ.Name = "din_MeasureZ";
//            this.din_MeasureZ.Size = new System.Drawing.Size(140, 25);
//            this.din_MeasureZ.TabIndex = 23;

            //===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（测高参数统一在测高点参数表里维护），设计器里旧的 tbl_G1 及子控件全部注释保留（旧代码保留在下面注释里）=====
//            this.tbl_G1.Controls.Add(this.din_MeasureZ, 3, 1);
//            this.bt_UpDate_MeasureZ.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
//            this.bt_UpDate_MeasureZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.bt_UpDate_MeasureZ.Checked = true;
//            this.bt_UpDate_MeasureZ.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
//            this.bt_UpDate_MeasureZ.Location = new System.Drawing.Point(407, 59);
//            this.bt_UpDate_MeasureZ.Name = "bt_UpDate_MeasureZ";
//            this.bt_UpDate_MeasureZ.Size = new System.Drawing.Size(140, 20);
//            this.bt_UpDate_MeasureZ.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
//            this.bt_UpDate_MeasureZ.TabIndex = 24;
//            this.bt_UpDate_MeasureZ.Text = "写入";
//            this.bt_UpDate_MeasureZ.Click += new System.EventHandler(this.bt_UpDate_MeasureZ_Click);

            //===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（测高参数统一在测高点参数表里维护），设计器里旧的 tbl_G1 及子控件全部注释保留（旧代码保留在下面注释里）=====
//            this.tbl_G1.Controls.Add(this.bt_UpDate_MeasureZ, 3, 2);
//            this.tbl_G1.ForeColor = System.Drawing.Color.Black;
//            this.tbl_G1.Location = new System.Drawing.Point(6, 98);
//            this.tbl_G1.Name = "tbl_G1";
//            this.tbl_G1.RowCount = 3;
//            this.tbl_G1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
//            this.tbl_G1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
//            this.tbl_G1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
//            this.tbl_G1.Size = new System.Drawing.Size(554, 82);
//            this.tbl_G1.TabIndex = 25;
            // 
            //===== 2026-12-28 修改：针头校验/清洗已统一到针头设置页（NeedlePara.ini），工位页删除这两张表（旧代码注释保留在下面）=====
            // tbl_G2（针头校验）
//            this.tbl_G2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(211)))), ((int)(((byte)(211)))));
//            this.tbl_G2.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
//            this.tbl_G2.ColumnCount = 4;
//            this.tbl_G2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
//            this.tbl_G2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
//            this.tbl_G2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
//            this.tbl_G2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
//            this.lbl_G2Title.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.lbl_G2Title.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
//            this.lbl_G2Title.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.lbl_G2Title.Font = new System.Drawing.Font("宋体", 9F);
//            this.lbl_G2Title.ForeColor = System.Drawing.Color.Black;
//            this.lbl_G2Title.Location = new System.Drawing.Point(4, 4);
//            this.lbl_G2Title.Name = "lbl_G2Title";
//            this.lbl_G2Title.Size = new System.Drawing.Size(92, 17);
//            this.lbl_G2Title.TabIndex = 26;
//            this.lbl_G2Title.Text = "针头校验";
//            this.lbl_G2Title.TextAlignment = System.Drawing.StringAlignment.Far;
//
//            this.tbl_G2.Controls.Add(this.lbl_G2Title, 0, 0);
//            this.lbl_G2Data.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.lbl_G2Data.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
//            this.lbl_G2Data.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.lbl_G2Data.Font = new System.Drawing.Font("宋体", 9F);
//            this.lbl_G2Data.ForeColor = System.Drawing.Color.Black;
//            this.lbl_G2Data.Location = new System.Drawing.Point(4, 29);
//            this.lbl_G2Data.Name = "lbl_G2Data";
//            this.lbl_G2Data.Size = new System.Drawing.Size(92, 22);
//            this.lbl_G2Data.TabIndex = 27;
//            this.lbl_G2Data.Text = "数据：";
//            this.lbl_G2Data.TextAlignment = System.Drawing.StringAlignment.Far;
//
//            this.tbl_G2.Controls.Add(this.lbl_G2Data, 0, 1);
//            this.lbl_G2Update.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.lbl_G2Update.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
//            this.lbl_G2Update.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.lbl_G2Update.Font = new System.Drawing.Font("宋体", 8F);
//            this.lbl_G2Update.ForeColor = System.Drawing.Color.Black;
//            this.lbl_G2Update.Location = new System.Drawing.Point(4, 60);
//            this.lbl_G2Update.Name = "lbl_G2Update";
//            this.lbl_G2Update.Size = new System.Drawing.Size(92, 17);
//            this.lbl_G2Update.TabIndex = 28;
//            this.lbl_G2Update.Text = "获取当前位置";
//            this.lbl_G2Update.TextAlignment = System.Drawing.StringAlignment.Far;
//
//            this.tbl_G2.Controls.Add(this.lbl_G2Update, 0, 2);
//            this.lbl_Header_CalbNeedleX.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.lbl_Header_CalbNeedleX.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
//            this.lbl_Header_CalbNeedleX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.lbl_Header_CalbNeedleX.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.lbl_Header_CalbNeedleX.Font = new System.Drawing.Font("宋体", 9F);
//            this.lbl_Header_CalbNeedleX.ForeColor = System.Drawing.Color.Black;
//            this.lbl_Header_CalbNeedleX.Location = new System.Drawing.Point(105, 4);
//            this.lbl_Header_CalbNeedleX.Name = "lbl_Header_CalbNeedleX";
//            this.lbl_Header_CalbNeedleX.Size = new System.Drawing.Size(140, 17);
//            this.lbl_Header_CalbNeedleX.TabIndex = 29;
//            this.lbl_Header_CalbNeedleX.Text = "针头校验X";
//            this.lbl_Header_CalbNeedleX.TextAlignment = System.Drawing.StringAlignment.Center;
//            this.lbl_Header_CalbNeedleX.Click += new System.EventHandler(this.lbl_Header_CalbNeedleX_Click);
//
//            this.tbl_G2.Controls.Add(this.lbl_Header_CalbNeedleX, 1, 0);
//            this.din_CalbNeedleX.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.din_CalbNeedleX.BackColor = System.Drawing.Color.White;
            //
            //
            //
//            this.din_CalbNeedleX.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
//            this.din_CalbNeedleX.BackgroundStyle.Class = "DateTimeInputBackground";
//            this.din_CalbNeedleX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.din_CalbNeedleX.ButtonFreeText.Checked = true;
//            this.din_CalbNeedleX.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
//            this.din_CalbNeedleX.DisplayFormat = "0.000";
//            this.din_CalbNeedleX.ForeColor = System.Drawing.Color.Black;
//            this.din_CalbNeedleX.FreeTextEntryMode = true;
//            this.din_CalbNeedleX.Increment = 1D;
//            this.din_CalbNeedleX.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
//            this.din_CalbNeedleX.Location = new System.Drawing.Point(105, 29);
//            this.din_CalbNeedleX.MaxValue = 999999D;
//            this.din_CalbNeedleX.Name = "din_CalbNeedleX";
//            this.din_CalbNeedleX.Size = new System.Drawing.Size(140, 25);
//            this.din_CalbNeedleX.TabIndex = 30;
//
//            this.tbl_G2.Controls.Add(this.din_CalbNeedleX, 1, 1);
//            this.lbl_Header_CalbNeedleY.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.lbl_Header_CalbNeedleY.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
//            this.lbl_Header_CalbNeedleY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.lbl_Header_CalbNeedleY.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.lbl_Header_CalbNeedleY.Font = new System.Drawing.Font("宋体", 9F);
//            this.lbl_Header_CalbNeedleY.ForeColor = System.Drawing.Color.Black;
//            this.lbl_Header_CalbNeedleY.Location = new System.Drawing.Point(256, 4);
//            this.lbl_Header_CalbNeedleY.Name = "lbl_Header_CalbNeedleY";
//            this.lbl_Header_CalbNeedleY.Size = new System.Drawing.Size(140, 17);
//            this.lbl_Header_CalbNeedleY.TabIndex = 31;
//            this.lbl_Header_CalbNeedleY.Text = "针头校验Y";
//            this.lbl_Header_CalbNeedleY.TextAlignment = System.Drawing.StringAlignment.Center;
//            this.lbl_Header_CalbNeedleY.Click += new System.EventHandler(this.lbl_Header_CalbNeedleY_Click);
//
//            this.tbl_G2.Controls.Add(this.lbl_Header_CalbNeedleY, 2, 0);
//            this.din_CalbNeedleY.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.din_CalbNeedleY.BackColor = System.Drawing.Color.White;
            //
            //
            //
//            this.din_CalbNeedleY.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
//            this.din_CalbNeedleY.BackgroundStyle.Class = "DateTimeInputBackground";
//            this.din_CalbNeedleY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.din_CalbNeedleY.ButtonFreeText.Checked = true;
//            this.din_CalbNeedleY.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
//            this.din_CalbNeedleY.DisplayFormat = "0.000";
//            this.din_CalbNeedleY.ForeColor = System.Drawing.Color.Black;
//            this.din_CalbNeedleY.FreeTextEntryMode = true;
//            this.din_CalbNeedleY.Increment = 1D;
//            this.din_CalbNeedleY.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
//            this.din_CalbNeedleY.Location = new System.Drawing.Point(256, 29);
//            this.din_CalbNeedleY.MaxValue = 999999D;
//            this.din_CalbNeedleY.Name = "din_CalbNeedleY";
//            this.din_CalbNeedleY.Size = new System.Drawing.Size(140, 25);
//            this.din_CalbNeedleY.TabIndex = 32;
//
//            this.tbl_G2.Controls.Add(this.din_CalbNeedleY, 2, 1);
//            this.lbl_Header_CalbNeedleZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.lbl_Header_CalbNeedleZ.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
//            this.lbl_Header_CalbNeedleZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.lbl_Header_CalbNeedleZ.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.lbl_Header_CalbNeedleZ.Font = new System.Drawing.Font("宋体", 9F);
//            this.lbl_Header_CalbNeedleZ.ForeColor = System.Drawing.Color.Black;
//            this.lbl_Header_CalbNeedleZ.Location = new System.Drawing.Point(407, 4);
//            this.lbl_Header_CalbNeedleZ.Name = "lbl_Header_CalbNeedleZ";
//            this.lbl_Header_CalbNeedleZ.Size = new System.Drawing.Size(140, 17);
//            this.lbl_Header_CalbNeedleZ.TabIndex = 33;
//            this.lbl_Header_CalbNeedleZ.Text = "针头校验Z";
//            this.lbl_Header_CalbNeedleZ.TextAlignment = System.Drawing.StringAlignment.Center;
//            this.lbl_Header_CalbNeedleZ.Click += new System.EventHandler(this.lbl_Header_CalbNeedleZ_Click);
//
//            this.tbl_G2.Controls.Add(this.lbl_Header_CalbNeedleZ, 3, 0);
//            this.din_CalbNeedleZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.din_CalbNeedleZ.BackColor = System.Drawing.Color.White;
            //
            //
            //
//            this.din_CalbNeedleZ.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
//            this.din_CalbNeedleZ.BackgroundStyle.Class = "DateTimeInputBackground";
//            this.din_CalbNeedleZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.din_CalbNeedleZ.ButtonFreeText.Checked = true;
//            this.din_CalbNeedleZ.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
//            this.din_CalbNeedleZ.DisplayFormat = "0.000";
//            this.din_CalbNeedleZ.ForeColor = System.Drawing.Color.Black;
//            this.din_CalbNeedleZ.FreeTextEntryMode = true;
//            this.din_CalbNeedleZ.Increment = 1D;
//            this.din_CalbNeedleZ.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
//            this.din_CalbNeedleZ.Location = new System.Drawing.Point(407, 29);
//            this.din_CalbNeedleZ.MaxValue = 999999D;
//            this.din_CalbNeedleZ.Name = "din_CalbNeedleZ";
//            this.din_CalbNeedleZ.Size = new System.Drawing.Size(140, 25);
//            this.din_CalbNeedleZ.TabIndex = 34;
//
//            this.tbl_G2.Controls.Add(this.din_CalbNeedleZ, 3, 1);
//            this.tbl_G2.ForeColor = System.Drawing.Color.Black;
            //===== 2026-12-19 修改：G1 测高表格已删，G2 从 y=188 上移到 y=98（旧位置注释保留）=====
            //this.tbl_G2.Location = new System.Drawing.Point(6, 188);
//            this.tbl_G2.Location = new System.Drawing.Point(6, 98);
//            this.tbl_G2.Name = "tbl_G2";
//            this.tbl_G2.RowCount = 3;
//            this.tbl_G2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
//            this.tbl_G2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
//            this.tbl_G2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
//            this.tbl_G2.Size = new System.Drawing.Size(554, 82);
//            this.tbl_G2.TabIndex = 35;
            // 
            // tbl_G3（清洗/点胶）
//            this.tbl_G3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(211)))), ((int)(((byte)(211)))));
//            this.tbl_G3.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
//            this.tbl_G3.ColumnCount = 5;
//            this.tbl_G3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
//            this.tbl_G3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
//            this.tbl_G3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
//            this.tbl_G3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
//            this.tbl_G3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
//            this.lbl_G3Title.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.lbl_G3Title.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
//            this.lbl_G3Title.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.lbl_G3Title.Font = new System.Drawing.Font("宋体", 9F);
//            this.lbl_G3Title.ForeColor = System.Drawing.Color.Black;
//            this.lbl_G3Title.Location = new System.Drawing.Point(4, 4);
//            this.lbl_G3Title.Name = "lbl_G3Title";
//            this.lbl_G3Title.Size = new System.Drawing.Size(92, 17);
//            this.lbl_G3Title.TabIndex = 36;
//            this.lbl_G3Title.Text = "清洗/点胶";
//            this.lbl_G3Title.TextAlignment = System.Drawing.StringAlignment.Far;
//
//            this.tbl_G3.Controls.Add(this.lbl_G3Title, 0, 0);
//            this.lbl_G3Data.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.lbl_G3Data.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
//            this.lbl_G3Data.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.lbl_G3Data.Font = new System.Drawing.Font("宋体", 9F);
//            this.lbl_G3Data.ForeColor = System.Drawing.Color.Black;
//            this.lbl_G3Data.Location = new System.Drawing.Point(4, 29);
//            this.lbl_G3Data.Name = "lbl_G3Data";
//            this.lbl_G3Data.Size = new System.Drawing.Size(92, 22);
//            this.lbl_G3Data.TabIndex = 37;
//            this.lbl_G3Data.Text = "数据：";
//            this.lbl_G3Data.TextAlignment = System.Drawing.StringAlignment.Far;
//
//            this.tbl_G3.Controls.Add(this.lbl_G3Data, 0, 1);
//            this.lbl_G3Update.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.lbl_G3Update.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
//            this.lbl_G3Update.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.lbl_G3Update.Font = new System.Drawing.Font("宋体", 8F);
//            this.lbl_G3Update.ForeColor = System.Drawing.Color.Black;
//            this.lbl_G3Update.Location = new System.Drawing.Point(4, 60);
//            this.lbl_G3Update.Name = "lbl_G3Update";
//            this.lbl_G3Update.Size = new System.Drawing.Size(92, 17);
//            this.lbl_G3Update.TabIndex = 38;
//            this.lbl_G3Update.Text = "获取当前位置";
//            this.lbl_G3Update.TextAlignment = System.Drawing.StringAlignment.Far;
//
//            this.tbl_G3.Controls.Add(this.lbl_G3Update, 0, 2);
//            this.lbl_Header_CleanNeedleX.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.lbl_Header_CleanNeedleX.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
//            this.lbl_Header_CleanNeedleX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.lbl_Header_CleanNeedleX.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.lbl_Header_CleanNeedleX.Font = new System.Drawing.Font("宋体", 9F);
//            this.lbl_Header_CleanNeedleX.ForeColor = System.Drawing.Color.Black;
//            this.lbl_Header_CleanNeedleX.Location = new System.Drawing.Point(105, 4);
//            this.lbl_Header_CleanNeedleX.Name = "lbl_Header_CleanNeedleX";
//            this.lbl_Header_CleanNeedleX.Size = new System.Drawing.Size(140, 17);
//            this.lbl_Header_CleanNeedleX.TabIndex = 39;
//            this.lbl_Header_CleanNeedleX.Text = "针头清洗X";
//            this.lbl_Header_CleanNeedleX.TextAlignment = System.Drawing.StringAlignment.Center;
//            this.lbl_Header_CleanNeedleX.Click += new System.EventHandler(this.lbl_Header_CleanNeedleX_Click);
//
//            this.tbl_G3.Controls.Add(this.lbl_Header_CleanNeedleX, 1, 0);
//            this.din_CleanNeedleX.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.din_CleanNeedleX.BackColor = System.Drawing.Color.White;
            //
            //
            //
//            this.din_CleanNeedleX.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
//            this.din_CleanNeedleX.BackgroundStyle.Class = "DateTimeInputBackground";
//            this.din_CleanNeedleX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.din_CleanNeedleX.ButtonFreeText.Checked = true;
//            this.din_CleanNeedleX.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
//            this.din_CleanNeedleX.DisplayFormat = "0.000";
//            this.din_CleanNeedleX.ForeColor = System.Drawing.Color.Black;
//            this.din_CleanNeedleX.FreeTextEntryMode = true;
//            this.din_CleanNeedleX.Increment = 1D;
//            this.din_CleanNeedleX.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
//            this.din_CleanNeedleX.Location = new System.Drawing.Point(105, 29);
//            this.din_CleanNeedleX.MaxValue = 999999D;
//            this.din_CleanNeedleX.Name = "din_CleanNeedleX";
//            this.din_CleanNeedleX.Size = new System.Drawing.Size(140, 25);
//            this.din_CleanNeedleX.TabIndex = 40;
//
//            this.tbl_G3.Controls.Add(this.din_CleanNeedleX, 1, 1);
//            this.lbl_Header_CleanNeedleY.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.lbl_Header_CleanNeedleY.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
//            this.lbl_Header_CleanNeedleY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.lbl_Header_CleanNeedleY.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.lbl_Header_CleanNeedleY.Font = new System.Drawing.Font("宋体", 9F);
//            this.lbl_Header_CleanNeedleY.ForeColor = System.Drawing.Color.Black;
//            this.lbl_Header_CleanNeedleY.Location = new System.Drawing.Point(256, 4);
//            this.lbl_Header_CleanNeedleY.Name = "lbl_Header_CleanNeedleY";
//            this.lbl_Header_CleanNeedleY.Size = new System.Drawing.Size(140, 17);
//            this.lbl_Header_CleanNeedleY.TabIndex = 41;
//            this.lbl_Header_CleanNeedleY.Text = "针头清洗Y";
//            this.lbl_Header_CleanNeedleY.TextAlignment = System.Drawing.StringAlignment.Center;
//            this.lbl_Header_CleanNeedleY.Click += new System.EventHandler(this.lbl_Header_CleanNeedleY_Click);
//
//            this.tbl_G3.Controls.Add(this.lbl_Header_CleanNeedleY, 2, 0);
//            this.din_CleanNeedleY.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.din_CleanNeedleY.BackColor = System.Drawing.Color.White;
            //
            //
            //
//            this.din_CleanNeedleY.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
//            this.din_CleanNeedleY.BackgroundStyle.Class = "DateTimeInputBackground";
//            this.din_CleanNeedleY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.din_CleanNeedleY.ButtonFreeText.Checked = true;
//            this.din_CleanNeedleY.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
//            this.din_CleanNeedleY.DisplayFormat = "0.000";
//            this.din_CleanNeedleY.ForeColor = System.Drawing.Color.Black;
//            this.din_CleanNeedleY.FreeTextEntryMode = true;
//            this.din_CleanNeedleY.Increment = 1D;
//            this.din_CleanNeedleY.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
//            this.din_CleanNeedleY.Location = new System.Drawing.Point(256, 29);
//            this.din_CleanNeedleY.MaxValue = 999999D;
//            this.din_CleanNeedleY.Name = "din_CleanNeedleY";
//            this.din_CleanNeedleY.Size = new System.Drawing.Size(140, 25);
//            this.din_CleanNeedleY.TabIndex = 42;
//
//            this.tbl_G3.Controls.Add(this.din_CleanNeedleY, 2, 1);
//            this.lbl_Header_CleanNeedleZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.lbl_Header_CleanNeedleZ.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
//            this.lbl_Header_CleanNeedleZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.lbl_Header_CleanNeedleZ.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.lbl_Header_CleanNeedleZ.Font = new System.Drawing.Font("宋体", 9F);
//            this.lbl_Header_CleanNeedleZ.ForeColor = System.Drawing.Color.Black;
//            this.lbl_Header_CleanNeedleZ.Location = new System.Drawing.Point(407, 4);
//            this.lbl_Header_CleanNeedleZ.Name = "lbl_Header_CleanNeedleZ";
//            this.lbl_Header_CleanNeedleZ.Size = new System.Drawing.Size(140, 17);
//            this.lbl_Header_CleanNeedleZ.TabIndex = 43;
//            this.lbl_Header_CleanNeedleZ.Text = "针头清洗Z";
//            this.lbl_Header_CleanNeedleZ.TextAlignment = System.Drawing.StringAlignment.Center;
//            this.lbl_Header_CleanNeedleZ.Click += new System.EventHandler(this.lbl_Header_CleanNeedleZ_Click);
//
//            this.tbl_G3.Controls.Add(this.lbl_Header_CleanNeedleZ, 3, 0);
//            this.din_CleanNeedleZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.din_CleanNeedleZ.BackColor = System.Drawing.Color.White;
            //
            //
            //
//            this.din_CleanNeedleZ.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
//            this.din_CleanNeedleZ.BackgroundStyle.Class = "DateTimeInputBackground";
//            this.din_CleanNeedleZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.din_CleanNeedleZ.ButtonFreeText.Checked = true;
//            this.din_CleanNeedleZ.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
//            this.din_CleanNeedleZ.DisplayFormat = "0.000";
//            this.din_CleanNeedleZ.ForeColor = System.Drawing.Color.Black;
//            this.din_CleanNeedleZ.FreeTextEntryMode = true;
//            this.din_CleanNeedleZ.Increment = 1D;
//            this.din_CleanNeedleZ.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
//            this.din_CleanNeedleZ.Location = new System.Drawing.Point(407, 29);
//            this.din_CleanNeedleZ.MaxValue = 999999D;
//            this.din_CleanNeedleZ.Name = "din_CleanNeedleZ";
//            this.din_CleanNeedleZ.Size = new System.Drawing.Size(140, 25);
//            this.din_CleanNeedleZ.TabIndex = 44;
//
//            this.tbl_G3.Controls.Add(this.din_CleanNeedleZ, 3, 1);
            //===== 2026-12-19 修改：点胶Z 已统一在点胶示教里设置，删除 A6/B6 工位页里多余的『点胶Z』输入项（旧代码保留在下面注释里）=====
//            this.lbl_Header_DispenseZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.lbl_Header_DispenseZ.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
//            this.lbl_Header_DispenseZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.lbl_Header_DispenseZ.Cursor = System.Windows.Forms.Cursors.Hand;
//            this.lbl_Header_DispenseZ.Font = new System.Drawing.Font("宋体", 9F);
//            this.lbl_Header_DispenseZ.ForeColor = System.Drawing.Color.Black;
//            this.lbl_Header_DispenseZ.Location = new System.Drawing.Point(558, 4);
//            this.lbl_Header_DispenseZ.Name = "lbl_Header_DispenseZ";
//            this.lbl_Header_DispenseZ.Size = new System.Drawing.Size(140, 17);
//            this.lbl_Header_DispenseZ.TabIndex = 45;
//            this.lbl_Header_DispenseZ.Text = "点胶Z";
//            this.lbl_Header_DispenseZ.TextAlignment = System.Drawing.StringAlignment.Center;
//            this.lbl_Header_DispenseZ.Click += new System.EventHandler(this.lbl_Header_DispenseZ_Click);
//
//            this.tbl_G3.Controls.Add(this.lbl_Header_DispenseZ, 4, 0);
//            this.din_DispenseZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
//            this.din_DispenseZ.BackColor = System.Drawing.Color.White;
            //
            //
            //
//            this.din_DispenseZ.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
//            this.din_DispenseZ.BackgroundStyle.Class = "DateTimeInputBackground";
//            this.din_DispenseZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
//            this.din_DispenseZ.ButtonFreeText.Checked = true;
//            this.din_DispenseZ.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
//            this.din_DispenseZ.DisplayFormat = "0.000";
//            this.din_DispenseZ.ForeColor = System.Drawing.Color.Black;
//            this.din_DispenseZ.FreeTextEntryMode = true;
//            this.din_DispenseZ.Increment = 1D;
//            this.din_DispenseZ.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
//            this.din_DispenseZ.Location = new System.Drawing.Point(558, 29);
//            this.din_DispenseZ.MaxValue = 999999D;
//            this.din_DispenseZ.Name = "din_DispenseZ";
//            this.din_DispenseZ.Size = new System.Drawing.Size(140, 25);
//            this.din_DispenseZ.TabIndex = 46;
//
//            this.tbl_G3.Controls.Add(this.din_DispenseZ, 4, 1);
//            this.tbl_G3.ForeColor = System.Drawing.Color.Black;
            //===== 2026-12-19 修改：G1 测高表格已删，G3 从 y=278 上移到 y=188（旧位置注释保留）=====
            //this.tbl_G3.Location = new System.Drawing.Point(6, 278);
//            this.tbl_G3.Location = new System.Drawing.Point(6, 188);
//            this.tbl_G3.Name = "tbl_G3";
//            this.tbl_G3.RowCount = 3;
//            this.tbl_G3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
//            this.tbl_G3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
//            this.tbl_G3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
//            this.tbl_G3.Size = new System.Drawing.Size(704, 82);
//            this.tbl_G3.TabIndex = 47;
            // 
            //===== 2026-12-19 修改：点胶参数已统一在点胶示教里设置，删除本工位页里多余的点胶线参数表格（旧代码保留在下面注释里）=====
//            // dgv_Lines（点胶线参数：行=线号）
//            this.dgv_Lines.AllowUserToAddRows = false;
//            this.dgv_Lines.AllowUserToDeleteRows = false;
//            this.dgv_Lines.AllowUserToResizeRows = false;
//            this.dgv_Lines.BackgroundColor = System.Drawing.Color.White;
//            this.dgv_Lines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
//            this.dgv_Lines.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.col_LineNo, this.col_UsePos, this.col_StartX, this.col_StartY, this.col_EndX, this.col_EndY, this.col_OpenX, this.col_CloseX });
//            this.dgv_Lines.Location = new System.Drawing.Point(500, 368);
//            this.dgv_Lines.Name = "dgv_Lines";
//            this.dgv_Lines.RowHeadersVisible = false;
//            this.dgv_Lines.RowTemplate.Height = 23;
//            this.dgv_Lines.Size = new System.Drawing.Size(654, 238);
//            this.dgv_Lines.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
//            this.dgv_Lines.TabIndex = 48;
            // 
            // btn_SavePara
            this.btn_SavePara.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_SavePara.ColorTable = DevComponents.DotNetBar.eButtonColor.BlueOrb;
            this.btn_SavePara.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_SavePara.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_SavePara.Location = new System.Drawing.Point(1342, 564);
            this.btn_SavePara.Name = "btn_SavePara";
            this.btn_SavePara.Size = new System.Drawing.Size(96, 42);
            this.btn_SavePara.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_SavePara.TabIndex = 49;
            this.btn_SavePara.Text = "保存";
            this.btn_SavePara.Click += new System.EventHandler(this.btn_SavePara_Click);
            // 
            // timer1
            this.timer1.Enabled = true;
            this.timer1.Interval = 400;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // tabControl_Cyl
            // 
            this.tabControl_Cyl.Controls.Add(this.tabPage_Cyl_B6);
            //===== 2026-12-19 修改：G1 测高表格已删，气缸页签从 y=368 上移到 y=278（旧位置注释保留）=====
            //this.tabControl_Cyl.Location = new System.Drawing.Point(6, 368);
            this.tabControl_Cyl.Location = new System.Drawing.Point(6, 278);
            this.tabControl_Cyl.Name = "tabControl_Cyl";
            this.tabControl_Cyl.SelectedIndex = 0;
            this.tabControl_Cyl.Size = new System.Drawing.Size(486, 240);
            this.tabControl_Cyl.TabIndex = 100;
            this.tabControl_Cyl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            // 
            // tabPage_Cyl_B6
            // 
            this.tabPage_Cyl_B6.Location = new System.Drawing.Point(4, 25);
            this.tabPage_Cyl_B6.Name = "tabPage_Cyl_B6";
            this.tabPage_Cyl_B6.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_Cyl_B6.Size = new System.Drawing.Size(478, 211);
            this.tabPage_Cyl_B6.TabIndex = 0;
            this.tabPage_Cyl_B6.Text = "B6右擦胶";
            this.tabPage_Cyl_B6.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.Location = new System.Drawing.Point(1164, 8);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(276, 449);
            this.panel2.TabIndex = 91;
            // 
            // pnl_GroupTag
            // 
            this.pnl_GroupTag.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(138)))), ((int)(((byte)(32)))));
            this.pnl_GroupTag.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_GroupTag.Location = new System.Drawing.Point(0, 0);
            this.pnl_GroupTag.Name = "pnl_GroupTag";
            this.pnl_GroupTag.Size = new System.Drawing.Size(1446, 6);
            this.pnl_GroupTag.TabIndex = 90;
            // 
            // Form_B6GreasePos
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(138)))), ((int)(((byte)(120)))));
            this.ClientSize = new System.Drawing.Size(1446, 614);
            this.Controls.Add(this.btn_SavePara);
            this.Controls.Add(this.tabControl_Cyl);
            //===== 2026-12-19 修改：点胶参数已统一在点胶示教里设置，删除本工位页里多余的点胶线参数表格（旧代码保留在下面注释里）=====
//            this.Controls.Add(this.dgv_Lines);
            this.Controls.Add(this.tbl_G0);
            //===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（测高参数统一在测高点参数表里维护），设计器里旧的 tbl_G1 及子控件全部注释保留（旧代码保留在下面注释里）=====
//            this.Controls.Add(this.tbl_G1);
//            this.Controls.Add(this.tbl_G2);
//            this.Controls.Add(this.tbl_G3);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Controls.Add(this.pnl_GroupTag);
            this.Controls.Add(this.panel2);
            this.Name = "Form_B6GreasePos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "B6组装涂胶工位";
            this.Load += new System.EventHandler(this.Form_B6GreasePos_Load);
            this.ResumeLayout(false);
            this.tbl_G0.ResumeLayout(false);
            //===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（测高参数统一在测高点参数表里维护），设计器里旧的 tbl_G1 及子控件全部注释保留（旧代码保留在下面注释里）=====
//            this.tbl_G1.ResumeLayout(false);
//            this.tbl_G2.ResumeLayout(false);
//            this.tbl_G3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.din_UpPhotoX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_UpPhotoZ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_WaitZ)).EndInit();
            //===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（测高参数统一在测高点参数表里维护），设计器里旧的 tbl_G1 及子控件全部注释保留（旧代码保留在下面注释里）=====
//            ((System.ComponentModel.ISupportInitialize)(this.din_MeasureX)).EndInit();
//            ((System.ComponentModel.ISupportInitialize)(this.din_MeasureY)).EndInit();
//            ((System.ComponentModel.ISupportInitialize)(this.din_MeasureZ)).EndInit();
//            ((System.ComponentModel.ISupportInitialize)(this.din_CalbNeedleX)).EndInit();
//            ((System.ComponentModel.ISupportInitialize)(this.din_CalbNeedleY)).EndInit();
//            ((System.ComponentModel.ISupportInitialize)(this.din_CalbNeedleZ)).EndInit();
//            ((System.ComponentModel.ISupportInitialize)(this.din_CleanNeedleX)).EndInit();
//            ((System.ComponentModel.ISupportInitialize)(this.din_CleanNeedleY)).EndInit();
//            ((System.ComponentModel.ISupportInitialize)(this.din_CleanNeedleZ)).EndInit();
            //===== 2026-12-19 修改：点胶Z 已统一在点胶示教里设置，删除 A6/B6 工位页里多余的『点胶Z』输入项（旧代码保留在下面注释里）=====
//            ((System.ComponentModel.ISupportInitialize)(this.din_DispenseZ)).EndInit();

        }

        #endregion

            //===== 2026-12-19 修改：点胶参数已统一在点胶示教里设置，删除本工位页里多余的点胶线参数表格（旧代码保留在下面注释里）=====
//        private System.Windows.Forms.DataGridViewTextBoxColumn col_LineNo;
//        private System.Windows.Forms.DataGridViewCheckBoxColumn col_UsePos;
//        private System.Windows.Forms.DataGridViewTextBoxColumn col_StartX;
//        private System.Windows.Forms.DataGridViewTextBoxColumn col_StartY;
//        private System.Windows.Forms.DataGridViewTextBoxColumn col_EndX;
//        private System.Windows.Forms.DataGridViewTextBoxColumn col_EndY;
//        private System.Windows.Forms.DataGridViewTextBoxColumn col_OpenX;
//        private System.Windows.Forms.DataGridViewTextBoxColumn col_CloseX;
        private System.Windows.Forms.TableLayoutPanel tbl_G0;
        private DevComponents.DotNetBar.LabelX lbl_G0Title;
        private DevComponents.DotNetBar.LabelX lbl_G0Data;
        private DevComponents.DotNetBar.LabelX lbl_G0Update;
        private DevComponents.DotNetBar.LabelX lbl_Header_UpPhotoX;
        private DevComponents.Editors.DoubleInput din_UpPhotoX;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_UpPhotoX;
        private DevComponents.DotNetBar.LabelX lbl_Header_UpPhotoZ;
        private DevComponents.Editors.DoubleInput din_UpPhotoZ;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_UpPhotoZ;
        private DevComponents.DotNetBar.LabelX lbl_Header_WaitZ;
        private DevComponents.Editors.DoubleInput din_WaitZ;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_WaitZ;
            //===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（测高参数统一在测高点参数表里维护），设计器里旧的 tbl_G1 及子控件全部注释保留（旧代码保留在下面注释里）=====
//        private System.Windows.Forms.TableLayoutPanel tbl_G1;
//        private DevComponents.DotNetBar.LabelX lbl_G1Title;
//        private DevComponents.DotNetBar.LabelX lbl_G1Data;
//        private DevComponents.DotNetBar.LabelX lbl_G1Update;
//        private DevComponents.DotNetBar.LabelX lbl_Header_MeasureX;
//        private DevComponents.Editors.DoubleInput din_MeasureX;
//        private DevComponents.DotNetBar.ButtonX bt_UpDate_MeasureX;
//        private DevComponents.DotNetBar.LabelX lbl_Header_MeasureY;
//        private DevComponents.Editors.DoubleInput din_MeasureY;
//        private DevComponents.DotNetBar.ButtonX bt_UpDate_MeasureY;
//        private DevComponents.DotNetBar.LabelX lbl_Header_MeasureZ;
//        private DevComponents.Editors.DoubleInput din_MeasureZ;
//        private DevComponents.DotNetBar.ButtonX bt_UpDate_MeasureZ;
            //===== 2026-12-28 修改：针头校验/清洗已统一到针头设置页（NeedlePara.ini），工位页删除这两张表（旧代码注释保留在下面）=====
//        private System.Windows.Forms.TableLayoutPanel tbl_G2;
//        private DevComponents.DotNetBar.LabelX lbl_G2Title;
//        private DevComponents.DotNetBar.LabelX lbl_G2Data;
//        private DevComponents.DotNetBar.LabelX lbl_G2Update;
//        private DevComponents.DotNetBar.LabelX lbl_Header_CalbNeedleX;
//        private DevComponents.Editors.DoubleInput din_CalbNeedleX;
//        private DevComponents.DotNetBar.LabelX lbl_Header_CalbNeedleY;
//        private DevComponents.Editors.DoubleInput din_CalbNeedleY;
//        private DevComponents.DotNetBar.LabelX lbl_Header_CalbNeedleZ;
//        private DevComponents.Editors.DoubleInput din_CalbNeedleZ;
//        private System.Windows.Forms.TableLayoutPanel tbl_G3;
//        private DevComponents.DotNetBar.LabelX lbl_G3Title;
//        private DevComponents.DotNetBar.LabelX lbl_G3Data;
//        private DevComponents.DotNetBar.LabelX lbl_G3Update;
//        private DevComponents.DotNetBar.LabelX lbl_Header_CleanNeedleX;
//        private DevComponents.Editors.DoubleInput din_CleanNeedleX;
//        private DevComponents.DotNetBar.LabelX lbl_Header_CleanNeedleY;
//        private DevComponents.Editors.DoubleInput din_CleanNeedleY;
//        private DevComponents.DotNetBar.LabelX lbl_Header_CleanNeedleZ;
//        private DevComponents.Editors.DoubleInput din_CleanNeedleZ;
        //===== 2026-12-19 修改：点胶Z 已统一在点胶示教里设置，删除 A6/B6 工位页里多余的『点胶Z』输入项（旧代码保留在下面注释里）=====
//        private DevComponents.DotNetBar.LabelX lbl_Header_DispenseZ;
//        private DevComponents.Editors.DoubleInput din_DispenseZ;
            //===== 2026-12-19 修改：点胶参数已统一在点胶示教里设置，删除本工位页里多余的点胶线参数表格（旧代码保留在下面注释里）=====
//        private System.Windows.Forms.DataGridView dgv_Lines;
        private DevComponents.DotNetBar.ButtonX btn_SavePara;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TabControl tabControl_Cyl;
        private System.Windows.Forms.TabPage tabPage_Cyl_B6;
        private System.Windows.Forms.Panel pnl_GroupTag;
        private System.Windows.Forms.Panel panel2;
    }
}