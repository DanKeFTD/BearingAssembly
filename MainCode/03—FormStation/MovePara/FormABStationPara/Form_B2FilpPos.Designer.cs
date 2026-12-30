namespace AttachMachine
{
    partial class Form_B2FilpPos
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
            this.tabPage_Cyl_B2_1 = new System.Windows.Forms.TabPage();
            this.tabPage_Cyl_B2_2 = new System.Windows.Forms.TabPage();
            this.tabPage_Cyl_B2_3 = new System.Windows.Forms.TabPage();
            this.tabPage_Cyl_B2_4 = new System.Windows.Forms.TabPage();
            this.tbl_G0 = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_G0Title = new DevComponents.DotNetBar.LabelX();
            this.lbl_G0Data = new DevComponents.DotNetBar.LabelX();
            this.lbl_G0Update = new DevComponents.DotNetBar.LabelX();
            this.lbl_Header_WaitZ = new DevComponents.DotNetBar.LabelX();
            this.din_WaitZ = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_WaitZ = new DevComponents.DotNetBar.ButtonX();
            this.lbl_Header_GetMatZ = new DevComponents.DotNetBar.LabelX();
            this.din_GetMatZ = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_GetMatZ = new DevComponents.DotNetBar.ButtonX();
            this.lbl_Header_PutZ = new DevComponents.DotNetBar.LabelX();
            this.din_PutZ = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_PutZ = new DevComponents.DotNetBar.ButtonX();
            this.tbl_G1 = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_G1Title = new DevComponents.DotNetBar.LabelX();
            this.lbl_G1Data = new DevComponents.DotNetBar.LabelX();
            this.lbl_G1Update = new DevComponents.DotNetBar.LabelX();
            this.lbl_Header_CylDelay = new DevComponents.DotNetBar.LabelX();
            this.din_CylDelay = new DevComponents.Editors.DoubleInput();
            this.btn_SavePara = new DevComponents.DotNetBar.ButtonX();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tbl_G0.SuspendLayout();
            this.tbl_G1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.din_WaitZ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_GetMatZ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_PutZ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_CylDelay)).BeginInit();
            this.SuspendLayout();
            // tbl_G0（Z位置）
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
            this.lbl_G0Title.Text = "Z位置";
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
            this.lbl_Header_WaitZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_WaitZ.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_WaitZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_WaitZ.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_WaitZ.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_WaitZ.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_WaitZ.Location = new System.Drawing.Point(105, 4);
            this.lbl_Header_WaitZ.Name = "lbl_Header_WaitZ";
            this.lbl_Header_WaitZ.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_WaitZ.TabIndex = 3;
            this.lbl_Header_WaitZ.Text = "待料Z";
            this.lbl_Header_WaitZ.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_WaitZ.Click += new System.EventHandler(this.lbl_Header_WaitZ_Click);

            this.tbl_G0.Controls.Add(this.lbl_Header_WaitZ, 1, 0);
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
            this.din_WaitZ.Location = new System.Drawing.Point(105, 29);
            this.din_WaitZ.MaxValue = 999999D;
            this.din_WaitZ.Name = "din_WaitZ";
            this.din_WaitZ.Size = new System.Drawing.Size(140, 25);
            this.din_WaitZ.TabIndex = 4;

            this.tbl_G0.Controls.Add(this.din_WaitZ, 1, 1);
            this.bt_UpDate_WaitZ.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_WaitZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_WaitZ.Checked = true;
            this.bt_UpDate_WaitZ.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_WaitZ.Location = new System.Drawing.Point(105, 59);
            this.bt_UpDate_WaitZ.Name = "bt_UpDate_WaitZ";
            this.bt_UpDate_WaitZ.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_WaitZ.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_WaitZ.TabIndex = 5;
            this.bt_UpDate_WaitZ.Text = "写入";
            this.bt_UpDate_WaitZ.Click += new System.EventHandler(this.bt_UpDate_WaitZ_Click);

            this.tbl_G0.Controls.Add(this.bt_UpDate_WaitZ, 1, 2);
            this.lbl_Header_GetMatZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_GetMatZ.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_GetMatZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_GetMatZ.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_GetMatZ.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_GetMatZ.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_GetMatZ.Location = new System.Drawing.Point(256, 4);
            this.lbl_Header_GetMatZ.Name = "lbl_Header_GetMatZ";
            this.lbl_Header_GetMatZ.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_GetMatZ.TabIndex = 6;
            this.lbl_Header_GetMatZ.Text = "接料Z";
            this.lbl_Header_GetMatZ.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_GetMatZ.Click += new System.EventHandler(this.lbl_Header_GetMatZ_Click);

            this.tbl_G0.Controls.Add(this.lbl_Header_GetMatZ, 2, 0);
            this.din_GetMatZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.din_GetMatZ.BackColor = System.Drawing.Color.White;
            //
            //
            //
            this.din_GetMatZ.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.din_GetMatZ.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_GetMatZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_GetMatZ.ButtonFreeText.Checked = true;
            this.din_GetMatZ.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_GetMatZ.DisplayFormat = "0.000";
            this.din_GetMatZ.ForeColor = System.Drawing.Color.Black;
            this.din_GetMatZ.FreeTextEntryMode = true;
            this.din_GetMatZ.Increment = 1D;
            this.din_GetMatZ.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.din_GetMatZ.Location = new System.Drawing.Point(256, 29);
            this.din_GetMatZ.MaxValue = 999999D;
            this.din_GetMatZ.Name = "din_GetMatZ";
            this.din_GetMatZ.Size = new System.Drawing.Size(140, 25);
            this.din_GetMatZ.TabIndex = 7;

            this.tbl_G0.Controls.Add(this.din_GetMatZ, 2, 1);
            this.bt_UpDate_GetMatZ.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_GetMatZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_GetMatZ.Checked = true;
            this.bt_UpDate_GetMatZ.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_GetMatZ.Location = new System.Drawing.Point(256, 59);
            this.bt_UpDate_GetMatZ.Name = "bt_UpDate_GetMatZ";
            this.bt_UpDate_GetMatZ.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_GetMatZ.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_GetMatZ.TabIndex = 8;
            this.bt_UpDate_GetMatZ.Text = "写入";
            this.bt_UpDate_GetMatZ.Click += new System.EventHandler(this.bt_UpDate_GetMatZ_Click);

            this.tbl_G0.Controls.Add(this.bt_UpDate_GetMatZ, 2, 2);
            this.lbl_Header_PutZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_PutZ.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_PutZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_PutZ.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_PutZ.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_PutZ.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_PutZ.Location = new System.Drawing.Point(407, 4);
            this.lbl_Header_PutZ.Name = "lbl_Header_PutZ";
            this.lbl_Header_PutZ.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_PutZ.TabIndex = 9;
            this.lbl_Header_PutZ.Text = "放料Z";
            this.lbl_Header_PutZ.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_PutZ.Click += new System.EventHandler(this.lbl_Header_PutZ_Click);

            this.tbl_G0.Controls.Add(this.lbl_Header_PutZ, 3, 0);
            this.din_PutZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.din_PutZ.BackColor = System.Drawing.Color.White;
            //
            //
            //
            this.din_PutZ.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.din_PutZ.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_PutZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_PutZ.ButtonFreeText.Checked = true;
            this.din_PutZ.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_PutZ.DisplayFormat = "0.000";
            this.din_PutZ.ForeColor = System.Drawing.Color.Black;
            this.din_PutZ.FreeTextEntryMode = true;
            this.din_PutZ.Increment = 1D;
            this.din_PutZ.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.din_PutZ.Location = new System.Drawing.Point(407, 29);
            this.din_PutZ.MaxValue = 999999D;
            this.din_PutZ.Name = "din_PutZ";
            this.din_PutZ.Size = new System.Drawing.Size(140, 25);
            this.din_PutZ.TabIndex = 10;

            this.tbl_G0.Controls.Add(this.din_PutZ, 3, 1);
            this.bt_UpDate_PutZ.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_PutZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_PutZ.Checked = true;
            this.bt_UpDate_PutZ.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_PutZ.Location = new System.Drawing.Point(407, 59);
            this.bt_UpDate_PutZ.Name = "bt_UpDate_PutZ";
            this.bt_UpDate_PutZ.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_PutZ.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_PutZ.TabIndex = 11;
            this.bt_UpDate_PutZ.Text = "写入";
            this.bt_UpDate_PutZ.Click += new System.EventHandler(this.bt_UpDate_PutZ_Click);

            this.tbl_G0.Controls.Add(this.bt_UpDate_PutZ, 3, 2);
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
            // tbl_G1（参数）
            this.tbl_G1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(211)))), ((int)(((byte)(211)))));
            this.tbl_G1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tbl_G1.ColumnCount = 2;
            this.tbl_G1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tbl_G1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.lbl_G1Title.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_G1Title.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_G1Title.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_G1Title.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_G1Title.ForeColor = System.Drawing.Color.Black;
            this.lbl_G1Title.Location = new System.Drawing.Point(4, 4);
            this.lbl_G1Title.Name = "lbl_G1Title";
            this.lbl_G1Title.Size = new System.Drawing.Size(92, 17);
            this.lbl_G1Title.TabIndex = 13;
            this.lbl_G1Title.Text = "参数";
            this.lbl_G1Title.TextAlignment = System.Drawing.StringAlignment.Far;

            this.tbl_G1.Controls.Add(this.lbl_G1Title, 0, 0);
            this.lbl_G1Data.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_G1Data.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_G1Data.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_G1Data.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_G1Data.ForeColor = System.Drawing.Color.Black;
            this.lbl_G1Data.Location = new System.Drawing.Point(4, 29);
            this.lbl_G1Data.Name = "lbl_G1Data";
            this.lbl_G1Data.Size = new System.Drawing.Size(92, 22);
            this.lbl_G1Data.TabIndex = 14;
            this.lbl_G1Data.Text = "数据：";
            this.lbl_G1Data.TextAlignment = System.Drawing.StringAlignment.Far;

            this.tbl_G1.Controls.Add(this.lbl_G1Data, 0, 1);
            this.lbl_G1Update.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_G1Update.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_G1Update.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_G1Update.Font = new System.Drawing.Font("宋体", 8F);
            this.lbl_G1Update.ForeColor = System.Drawing.Color.Black;
            this.lbl_G1Update.Location = new System.Drawing.Point(4, 60);
            this.lbl_G1Update.Name = "lbl_G1Update";
            this.lbl_G1Update.Size = new System.Drawing.Size(92, 17);
            this.lbl_G1Update.TabIndex = 15;
            this.lbl_G1Update.Text = "获取当前位置";
            this.lbl_G1Update.TextAlignment = System.Drawing.StringAlignment.Far;

            this.tbl_G1.Controls.Add(this.lbl_G1Update, 0, 2);
            this.lbl_Header_CylDelay.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_CylDelay.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_CylDelay.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_CylDelay.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_CylDelay.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_CylDelay.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_CylDelay.Location = new System.Drawing.Point(105, 4);
            this.lbl_Header_CylDelay.Name = "lbl_Header_CylDelay";
            this.lbl_Header_CylDelay.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_CylDelay.TabIndex = 16;
            this.lbl_Header_CylDelay.Text = "气缸延时S";
            this.lbl_Header_CylDelay.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_CylDelay.Click += new System.EventHandler(this.lbl_Header_CylDelay_Click);

            this.tbl_G1.Controls.Add(this.lbl_Header_CylDelay, 1, 0);
            this.din_CylDelay.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.din_CylDelay.BackColor = System.Drawing.Color.White;
            //
            //
            //
            this.din_CylDelay.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.din_CylDelay.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_CylDelay.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_CylDelay.ButtonFreeText.Checked = true;
            this.din_CylDelay.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_CylDelay.DisplayFormat = "0.000";
            this.din_CylDelay.ForeColor = System.Drawing.Color.Black;
            this.din_CylDelay.FreeTextEntryMode = true;
            this.din_CylDelay.Increment = 1D;
            this.din_CylDelay.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.din_CylDelay.Location = new System.Drawing.Point(105, 29);
            this.din_CylDelay.MaxValue = 999999D;
            this.din_CylDelay.Name = "din_CylDelay";
            this.din_CylDelay.Size = new System.Drawing.Size(140, 25);
            this.din_CylDelay.TabIndex = 17;

            this.tbl_G1.Controls.Add(this.din_CylDelay, 1, 1);
            this.tbl_G1.ForeColor = System.Drawing.Color.Black;
            this.tbl_G1.Location = new System.Drawing.Point(6, 98);
            this.tbl_G1.Name = "tbl_G1";
            this.tbl_G1.RowCount = 3;
            this.tbl_G1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tbl_G1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tbl_G1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tbl_G1.Size = new System.Drawing.Size(254, 82);
            this.tbl_G1.TabIndex = 18;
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
            this.btn_SavePara.TabIndex = 19;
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
            this.tabControl_Cyl.Controls.Add(this.tabPage_Cyl_B2_1);
            this.tabControl_Cyl.Controls.Add(this.tabPage_Cyl_B2_2);
            this.tabControl_Cyl.Controls.Add(this.tabPage_Cyl_B2_3);
            this.tabControl_Cyl.Controls.Add(this.tabPage_Cyl_B2_4);
            this.tabControl_Cyl.Location = new System.Drawing.Point(6, 368);
            this.tabControl_Cyl.Multiline = true;
            this.tabControl_Cyl.Name = "tabControl_Cyl";
            this.tabControl_Cyl.SelectedIndex = 0;
            this.tabControl_Cyl.Size = new System.Drawing.Size(486, 240);
            this.tabControl_Cyl.TabIndex = 100;
            this.tabControl_Cyl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            // 
            // tabPage_Cyl_B2_1
            // 
            this.tabPage_Cyl_B2_1.Location = new System.Drawing.Point(4, 25);
            this.tabPage_Cyl_B2_1.Name = "tabPage_Cyl_B2_1";
            this.tabPage_Cyl_B2_1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_Cyl_B2_1.Size = new System.Drawing.Size(478, 211);
            this.tabPage_Cyl_B2_1.TabIndex = 0;
            this.tabPage_Cyl_B2_1.Text = "B2右后盖翻转松夹";
            this.tabPage_Cyl_B2_1.UseVisualStyleBackColor = true;
            // 
            // tabPage_Cyl_B2_2
            // 
            this.tabPage_Cyl_B2_2.Location = new System.Drawing.Point(4, 25);
            this.tabPage_Cyl_B2_2.Name = "tabPage_Cyl_B2_2";
            this.tabPage_Cyl_B2_2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_Cyl_B2_2.Size = new System.Drawing.Size(478, 211);
            this.tabPage_Cyl_B2_2.TabIndex = 1;
            this.tabPage_Cyl_B2_2.Text = "B2右后盖翻转进退";
            this.tabPage_Cyl_B2_2.UseVisualStyleBackColor = true;
            // 
            // tabPage_Cyl_B2_3
            // 
            this.tabPage_Cyl_B2_3.Location = new System.Drawing.Point(4, 25);
            this.tabPage_Cyl_B2_3.Name = "tabPage_Cyl_B2_3";
            this.tabPage_Cyl_B2_3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_Cyl_B2_3.Size = new System.Drawing.Size(478, 211);
            this.tabPage_Cyl_B2_3.TabIndex = 2;
            this.tabPage_Cyl_B2_3.Text = "B2右后盖翻转上下";
            this.tabPage_Cyl_B2_3.UseVisualStyleBackColor = true;
            // 
            // tabPage_Cyl_B2_4
            // 
            this.tabPage_Cyl_B2_4.Location = new System.Drawing.Point(4, 25);
            this.tabPage_Cyl_B2_4.Name = "tabPage_Cyl_B2_4";
            this.tabPage_Cyl_B2_4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_Cyl_B2_4.Size = new System.Drawing.Size(478, 211);
            this.tabPage_Cyl_B2_4.TabIndex = 3;
            this.tabPage_Cyl_B2_4.Text = "B2右后盖翻转旋转";
            this.tabPage_Cyl_B2_4.UseVisualStyleBackColor = true;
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
            // Form_B2FilpPos
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(138)))), ((int)(((byte)(120)))));
            this.ClientSize = new System.Drawing.Size(1446, 614);
            this.Controls.Add(this.btn_SavePara);
            this.Controls.Add(this.tabControl_Cyl);
            this.Controls.Add(this.tbl_G0);
            this.Controls.Add(this.tbl_G1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Controls.Add(this.pnl_GroupTag);
            this.Controls.Add(this.panel2);
            this.Name = "Form_B2FilpPos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "B2翻转工位";
            this.Load += new System.EventHandler(this.Form_B2FilpPos_Load);
            this.ResumeLayout(false);
            this.tbl_G0.ResumeLayout(false);
            this.tbl_G1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.din_WaitZ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_GetMatZ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_PutZ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_CylDelay)).EndInit();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tbl_G0;
        private DevComponents.DotNetBar.LabelX lbl_G0Title;
        private DevComponents.DotNetBar.LabelX lbl_G0Data;
        private DevComponents.DotNetBar.LabelX lbl_G0Update;
        private DevComponents.DotNetBar.LabelX lbl_Header_WaitZ;
        private DevComponents.Editors.DoubleInput din_WaitZ;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_WaitZ;
        private DevComponents.DotNetBar.LabelX lbl_Header_GetMatZ;
        private DevComponents.Editors.DoubleInput din_GetMatZ;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_GetMatZ;
        private DevComponents.DotNetBar.LabelX lbl_Header_PutZ;
        private DevComponents.Editors.DoubleInput din_PutZ;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_PutZ;
        private System.Windows.Forms.TableLayoutPanel tbl_G1;
        private DevComponents.DotNetBar.LabelX lbl_G1Title;
        private DevComponents.DotNetBar.LabelX lbl_G1Data;
        private DevComponents.DotNetBar.LabelX lbl_G1Update;
        private DevComponents.DotNetBar.LabelX lbl_Header_CylDelay;
        private DevComponents.Editors.DoubleInput din_CylDelay;
        private DevComponents.DotNetBar.ButtonX btn_SavePara;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TabControl tabControl_Cyl;
        private System.Windows.Forms.TabPage tabPage_Cyl_B2_1;
        private System.Windows.Forms.TabPage tabPage_Cyl_B2_2;
        private System.Windows.Forms.TabPage tabPage_Cyl_B2_3;
        private System.Windows.Forms.TabPage tabPage_Cyl_B2_4;
        private System.Windows.Forms.Panel pnl_GroupTag;
        private System.Windows.Forms.Panel panel2;
    }
}