namespace AttachMachine
{
    partial class Form_B8FilpPos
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
            this.tabPage_Cyl_B8 = new System.Windows.Forms.TabPage();
            this.tbl_G0 = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_G0Title = new DevComponents.DotNetBar.LabelX();
            this.lbl_G0Data = new DevComponents.DotNetBar.LabelX();
            this.lbl_G0Update = new DevComponents.DotNetBar.LabelX();
            this.lbl_Header_WaitZ = new DevComponents.DotNetBar.LabelX();
            this.din_WaitZ = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_WaitZ = new DevComponents.DotNetBar.ButtonX();
            this.lbl_Header_PickX = new DevComponents.DotNetBar.LabelX();
            this.din_PickX = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_PickX = new DevComponents.DotNetBar.ButtonX();
            this.lbl_Header_PickY = new DevComponents.DotNetBar.LabelX();
            this.din_PickY = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_PickY = new DevComponents.DotNetBar.ButtonX();
            this.lbl_Header_PickZ = new DevComponents.DotNetBar.LabelX();
            this.din_PickZ = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_PickZ = new DevComponents.DotNetBar.ButtonX();
            this.tbl_G1 = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_G1Title = new DevComponents.DotNetBar.LabelX();
            this.lbl_G1Data = new DevComponents.DotNetBar.LabelX();
            this.lbl_G1Update = new DevComponents.DotNetBar.LabelX();
            this.lbl_Header_GripPickR = new DevComponents.DotNetBar.LabelX();
            this.din_GripPickR = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_GripPickR = new DevComponents.DotNetBar.ButtonX();
            this.lbl_Header_GripOpenPos = new DevComponents.DotNetBar.LabelX();
            this.din_GripOpenPos = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_GripOpenPos = new DevComponents.DotNetBar.ButtonX();
            this.lbl_Header_GripClosePos = new DevComponents.DotNetBar.LabelX();
            this.din_GripClosePos = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_GripClosePos = new DevComponents.DotNetBar.ButtonX();
            this.tbl_G2 = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_G2Title = new DevComponents.DotNetBar.LabelX();
            this.lbl_G2Data = new DevComponents.DotNetBar.LabelX();
            this.lbl_G2Update = new DevComponents.DotNetBar.LabelX();
            this.lbl_Header_GripPutR = new DevComponents.DotNetBar.LabelX();
            this.din_GripPutR = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_GripPutR = new DevComponents.DotNetBar.ButtonX();
            this.lbl_Header_PutX = new DevComponents.DotNetBar.LabelX();
            this.din_PutX = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_PutX = new DevComponents.DotNetBar.ButtonX();
            this.lbl_Header_PutY = new DevComponents.DotNetBar.LabelX();
            this.din_PutY = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_PutY = new DevComponents.DotNetBar.ButtonX();
            this.lbl_Header_PutZ = new DevComponents.DotNetBar.LabelX();
            this.din_PutZ = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_PutZ = new DevComponents.DotNetBar.ButtonX();
            this.btn_SavePara = new DevComponents.DotNetBar.ButtonX();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tbl_G0.SuspendLayout();
            this.tbl_G1.SuspendLayout();
            this.tbl_G2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.din_WaitZ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_PickX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_PickY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_PickZ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_GripPickR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_GripOpenPos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_GripClosePos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_GripPutR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_PutX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_PutY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_PutZ)).BeginInit();
            this.SuspendLayout();
            // tbl_G0（取料）
            this.tbl_G0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(211)))), ((int)(((byte)(211)))));
            this.tbl_G0.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tbl_G0.ColumnCount = 5;
            this.tbl_G0.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tbl_G0.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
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
            this.lbl_G0Title.Text = "取料";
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
            this.lbl_Header_WaitZ.Text = "等待Z";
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
            this.lbl_Header_PickX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_PickX.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_PickX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_PickX.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_PickX.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_PickX.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_PickX.Location = new System.Drawing.Point(256, 4);
            this.lbl_Header_PickX.Name = "lbl_Header_PickX";
            this.lbl_Header_PickX.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_PickX.TabIndex = 6;
            this.lbl_Header_PickX.Text = "取料X";
            this.lbl_Header_PickX.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_PickX.Click += new System.EventHandler(this.lbl_Header_PickX_Click);

            this.tbl_G0.Controls.Add(this.lbl_Header_PickX, 2, 0);
            this.din_PickX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.din_PickX.BackColor = System.Drawing.Color.White;
            //
            //
            //
            this.din_PickX.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.din_PickX.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_PickX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_PickX.ButtonFreeText.Checked = true;
            this.din_PickX.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_PickX.DisplayFormat = "0.000";
            this.din_PickX.ForeColor = System.Drawing.Color.Black;
            this.din_PickX.FreeTextEntryMode = true;
            this.din_PickX.Increment = 1D;
            this.din_PickX.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.din_PickX.Location = new System.Drawing.Point(256, 29);
            this.din_PickX.MaxValue = 999999D;
            this.din_PickX.Name = "din_PickX";
            this.din_PickX.Size = new System.Drawing.Size(140, 25);
            this.din_PickX.TabIndex = 7;

            this.tbl_G0.Controls.Add(this.din_PickX, 2, 1);
            this.bt_UpDate_PickX.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_PickX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_PickX.Checked = true;
            this.bt_UpDate_PickX.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_PickX.Location = new System.Drawing.Point(256, 59);
            this.bt_UpDate_PickX.Name = "bt_UpDate_PickX";
            this.bt_UpDate_PickX.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_PickX.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_PickX.TabIndex = 8;
            this.bt_UpDate_PickX.Text = "写入";
            this.bt_UpDate_PickX.Click += new System.EventHandler(this.bt_UpDate_PickX_Click);

            this.tbl_G0.Controls.Add(this.bt_UpDate_PickX, 2, 2);
            this.lbl_Header_PickY.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_PickY.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_PickY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_PickY.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_PickY.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_PickY.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_PickY.Location = new System.Drawing.Point(407, 4);
            this.lbl_Header_PickY.Name = "lbl_Header_PickY";
            this.lbl_Header_PickY.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_PickY.TabIndex = 9;
            this.lbl_Header_PickY.Text = "取料Y";
            this.lbl_Header_PickY.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_PickY.Click += new System.EventHandler(this.lbl_Header_PickY_Click);

            this.tbl_G0.Controls.Add(this.lbl_Header_PickY, 3, 0);
            this.din_PickY.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.din_PickY.BackColor = System.Drawing.Color.White;
            //
            //
            //
            this.din_PickY.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.din_PickY.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_PickY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_PickY.ButtonFreeText.Checked = true;
            this.din_PickY.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_PickY.DisplayFormat = "0.000";
            this.din_PickY.ForeColor = System.Drawing.Color.Black;
            this.din_PickY.FreeTextEntryMode = true;
            this.din_PickY.Increment = 1D;
            this.din_PickY.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.din_PickY.Location = new System.Drawing.Point(407, 29);
            this.din_PickY.MaxValue = 999999D;
            this.din_PickY.Name = "din_PickY";
            this.din_PickY.Size = new System.Drawing.Size(140, 25);
            this.din_PickY.TabIndex = 10;

            this.tbl_G0.Controls.Add(this.din_PickY, 3, 1);
            this.bt_UpDate_PickY.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_PickY.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_PickY.Checked = true;
            this.bt_UpDate_PickY.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_PickY.Location = new System.Drawing.Point(407, 59);
            this.bt_UpDate_PickY.Name = "bt_UpDate_PickY";
            this.bt_UpDate_PickY.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_PickY.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_PickY.TabIndex = 11;
            this.bt_UpDate_PickY.Text = "写入";
            this.bt_UpDate_PickY.Click += new System.EventHandler(this.bt_UpDate_PickY_Click);

            this.tbl_G0.Controls.Add(this.bt_UpDate_PickY, 3, 2);
            this.lbl_Header_PickZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_PickZ.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_PickZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_PickZ.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_PickZ.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_PickZ.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_PickZ.Location = new System.Drawing.Point(558, 4);
            this.lbl_Header_PickZ.Name = "lbl_Header_PickZ";
            this.lbl_Header_PickZ.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_PickZ.TabIndex = 12;
            this.lbl_Header_PickZ.Text = "取料Z";
            this.lbl_Header_PickZ.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_PickZ.Click += new System.EventHandler(this.lbl_Header_PickZ_Click);

            this.tbl_G0.Controls.Add(this.lbl_Header_PickZ, 4, 0);
            this.din_PickZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.din_PickZ.BackColor = System.Drawing.Color.White;
            //
            //
            //
            this.din_PickZ.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.din_PickZ.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_PickZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_PickZ.ButtonFreeText.Checked = true;
            this.din_PickZ.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_PickZ.DisplayFormat = "0.000";
            this.din_PickZ.ForeColor = System.Drawing.Color.Black;
            this.din_PickZ.FreeTextEntryMode = true;
            this.din_PickZ.Increment = 1D;
            this.din_PickZ.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.din_PickZ.Location = new System.Drawing.Point(558, 29);
            this.din_PickZ.MaxValue = 999999D;
            this.din_PickZ.Name = "din_PickZ";
            this.din_PickZ.Size = new System.Drawing.Size(140, 25);
            this.din_PickZ.TabIndex = 13;

            this.tbl_G0.Controls.Add(this.din_PickZ, 4, 1);
            this.bt_UpDate_PickZ.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_PickZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_PickZ.Checked = true;
            this.bt_UpDate_PickZ.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_PickZ.Location = new System.Drawing.Point(558, 59);
            this.bt_UpDate_PickZ.Name = "bt_UpDate_PickZ";
            this.bt_UpDate_PickZ.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_PickZ.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_PickZ.TabIndex = 14;
            this.bt_UpDate_PickZ.Text = "写入";
            this.bt_UpDate_PickZ.Click += new System.EventHandler(this.bt_UpDate_PickZ_Click);

            this.tbl_G0.Controls.Add(this.bt_UpDate_PickZ, 4, 2);
            this.tbl_G0.ForeColor = System.Drawing.Color.Black;
            this.tbl_G0.Location = new System.Drawing.Point(6, 8);
            this.tbl_G0.Name = "tbl_G0";
            this.tbl_G0.RowCount = 3;
            this.tbl_G0.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tbl_G0.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tbl_G0.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tbl_G0.Size = new System.Drawing.Size(704, 82);
            this.tbl_G0.TabIndex = 15;
            // 
            // tbl_G1（电夹爪）
            this.tbl_G1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(211)))), ((int)(((byte)(211)))));
            this.tbl_G1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tbl_G1.ColumnCount = 4;
            this.tbl_G1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tbl_G1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tbl_G1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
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
            this.lbl_G1Title.TabIndex = 16;
            this.lbl_G1Title.Text = "电夹爪";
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
            this.lbl_G1Data.TabIndex = 17;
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
            this.lbl_G1Update.TabIndex = 18;
            this.lbl_G1Update.Text = "获取当前位置";
            this.lbl_G1Update.TextAlignment = System.Drawing.StringAlignment.Far;

            this.tbl_G1.Controls.Add(this.lbl_G1Update, 0, 2);
            this.lbl_Header_GripPickR.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_GripPickR.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_GripPickR.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_GripPickR.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_GripPickR.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_GripPickR.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_GripPickR.Location = new System.Drawing.Point(105, 4);
            this.lbl_Header_GripPickR.Name = "lbl_Header_GripPickR";
            this.lbl_Header_GripPickR.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_GripPickR.TabIndex = 19;
            this.lbl_Header_GripPickR.Text = "取料R";
            this.lbl_Header_GripPickR.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_GripPickR.Click += new System.EventHandler(this.lbl_Header_GripPickR_Click);

            this.tbl_G1.Controls.Add(this.lbl_Header_GripPickR, 1, 0);
            this.din_GripPickR.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.din_GripPickR.BackColor = System.Drawing.Color.White;
            //
            //
            //
            this.din_GripPickR.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.din_GripPickR.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_GripPickR.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_GripPickR.ButtonFreeText.Checked = true;
            this.din_GripPickR.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_GripPickR.DisplayFormat = "0.000";
            this.din_GripPickR.ForeColor = System.Drawing.Color.Black;
            this.din_GripPickR.FreeTextEntryMode = true;
            this.din_GripPickR.Increment = 1D;
            this.din_GripPickR.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.din_GripPickR.Location = new System.Drawing.Point(105, 29);
            this.din_GripPickR.MaxValue = 999999D;
            this.din_GripPickR.Name = "din_GripPickR";
            this.din_GripPickR.Size = new System.Drawing.Size(140, 25);
            this.din_GripPickR.TabIndex = 20;

            this.tbl_G1.Controls.Add(this.din_GripPickR, 1, 1);
            this.bt_UpDate_GripPickR.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_GripPickR.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_GripPickR.Checked = true;
            this.bt_UpDate_GripPickR.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_GripPickR.Location = new System.Drawing.Point(105, 59);
            this.bt_UpDate_GripPickR.Name = "bt_UpDate_GripPickR";
            this.bt_UpDate_GripPickR.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_GripPickR.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_GripPickR.TabIndex = 21;
            this.bt_UpDate_GripPickR.Text = "写入";
            this.bt_UpDate_GripPickR.Click += new System.EventHandler(this.bt_UpDate_GripPickR_Click);

            this.tbl_G1.Controls.Add(this.bt_UpDate_GripPickR, 1, 2);
            this.lbl_Header_GripOpenPos.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_GripOpenPos.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_GripOpenPos.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_GripOpenPos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_GripOpenPos.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_GripOpenPos.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_GripOpenPos.Location = new System.Drawing.Point(256, 4);
            this.lbl_Header_GripOpenPos.Name = "lbl_Header_GripOpenPos";
            this.lbl_Header_GripOpenPos.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_GripOpenPos.TabIndex = 22;
            this.lbl_Header_GripOpenPos.Text = "打开位";
            this.lbl_Header_GripOpenPos.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_GripOpenPos.Click += new System.EventHandler(this.lbl_Header_GripOpenPos_Click);

            this.tbl_G1.Controls.Add(this.lbl_Header_GripOpenPos, 2, 0);
            this.din_GripOpenPos.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.din_GripOpenPos.BackColor = System.Drawing.Color.White;
            //
            //
            //
            this.din_GripOpenPos.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.din_GripOpenPos.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_GripOpenPos.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_GripOpenPos.ButtonFreeText.Checked = true;
            this.din_GripOpenPos.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_GripOpenPos.DisplayFormat = "0.000";
            this.din_GripOpenPos.ForeColor = System.Drawing.Color.Black;
            this.din_GripOpenPos.FreeTextEntryMode = true;
            this.din_GripOpenPos.Increment = 1D;
            this.din_GripOpenPos.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.din_GripOpenPos.Location = new System.Drawing.Point(256, 29);
            this.din_GripOpenPos.MaxValue = 999999D;
            this.din_GripOpenPos.Name = "din_GripOpenPos";
            this.din_GripOpenPos.Size = new System.Drawing.Size(140, 25);
            this.din_GripOpenPos.TabIndex = 23;

            this.tbl_G1.Controls.Add(this.din_GripOpenPos, 2, 1);
            this.bt_UpDate_GripOpenPos.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_GripOpenPos.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_GripOpenPos.Checked = true;
            this.bt_UpDate_GripOpenPos.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_GripOpenPos.Location = new System.Drawing.Point(256, 59);
            this.bt_UpDate_GripOpenPos.Name = "bt_UpDate_GripOpenPos";
            this.bt_UpDate_GripOpenPos.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_GripOpenPos.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_GripOpenPos.TabIndex = 24;
            this.bt_UpDate_GripOpenPos.Text = "写入";
            this.bt_UpDate_GripOpenPos.Click += new System.EventHandler(this.bt_UpDate_GripOpenPos_Click);

            this.tbl_G1.Controls.Add(this.bt_UpDate_GripOpenPos, 2, 2);
            this.lbl_Header_GripClosePos.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_GripClosePos.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_GripClosePos.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_GripClosePos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_GripClosePos.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_GripClosePos.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_GripClosePos.Location = new System.Drawing.Point(407, 4);
            this.lbl_Header_GripClosePos.Name = "lbl_Header_GripClosePos";
            this.lbl_Header_GripClosePos.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_GripClosePos.TabIndex = 25;
            this.lbl_Header_GripClosePos.Text = "闭合位";
            this.lbl_Header_GripClosePos.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_GripClosePos.Click += new System.EventHandler(this.lbl_Header_GripClosePos_Click);

            this.tbl_G1.Controls.Add(this.lbl_Header_GripClosePos, 3, 0);
            this.din_GripClosePos.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.din_GripClosePos.BackColor = System.Drawing.Color.White;
            //
            //
            //
            this.din_GripClosePos.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.din_GripClosePos.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_GripClosePos.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_GripClosePos.ButtonFreeText.Checked = true;
            this.din_GripClosePos.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_GripClosePos.DisplayFormat = "0.000";
            this.din_GripClosePos.ForeColor = System.Drawing.Color.Black;
            this.din_GripClosePos.FreeTextEntryMode = true;
            this.din_GripClosePos.Increment = 1D;
            this.din_GripClosePos.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.din_GripClosePos.Location = new System.Drawing.Point(407, 29);
            this.din_GripClosePos.MaxValue = 999999D;
            this.din_GripClosePos.Name = "din_GripClosePos";
            this.din_GripClosePos.Size = new System.Drawing.Size(140, 25);
            this.din_GripClosePos.TabIndex = 26;

            this.tbl_G1.Controls.Add(this.din_GripClosePos, 3, 1);
            this.bt_UpDate_GripClosePos.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_GripClosePos.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_GripClosePos.Checked = true;
            this.bt_UpDate_GripClosePos.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_GripClosePos.Location = new System.Drawing.Point(407, 59);
            this.bt_UpDate_GripClosePos.Name = "bt_UpDate_GripClosePos";
            this.bt_UpDate_GripClosePos.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_GripClosePos.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_GripClosePos.TabIndex = 27;
            this.bt_UpDate_GripClosePos.Text = "写入";
            this.bt_UpDate_GripClosePos.Click += new System.EventHandler(this.bt_UpDate_GripClosePos_Click);

            this.tbl_G1.Controls.Add(this.bt_UpDate_GripClosePos, 3, 2);
            this.tbl_G1.ForeColor = System.Drawing.Color.Black;
            this.tbl_G1.Location = new System.Drawing.Point(6, 98);
            this.tbl_G1.Name = "tbl_G1";
            this.tbl_G1.RowCount = 3;
            this.tbl_G1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tbl_G1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tbl_G1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tbl_G1.Size = new System.Drawing.Size(554, 82);
            this.tbl_G1.TabIndex = 28;
            // 
            // tbl_G2（放料）
            this.tbl_G2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(211)))), ((int)(((byte)(211)))));
            this.tbl_G2.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tbl_G2.ColumnCount = 5;
            this.tbl_G2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tbl_G2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tbl_G2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tbl_G2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tbl_G2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.lbl_G2Title.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_G2Title.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_G2Title.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_G2Title.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_G2Title.ForeColor = System.Drawing.Color.Black;
            this.lbl_G2Title.Location = new System.Drawing.Point(4, 4);
            this.lbl_G2Title.Name = "lbl_G2Title";
            this.lbl_G2Title.Size = new System.Drawing.Size(92, 17);
            this.lbl_G2Title.TabIndex = 29;
            this.lbl_G2Title.Text = "放料";
            this.lbl_G2Title.TextAlignment = System.Drawing.StringAlignment.Far;

            this.tbl_G2.Controls.Add(this.lbl_G2Title, 0, 0);
            this.lbl_G2Data.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_G2Data.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_G2Data.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_G2Data.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_G2Data.ForeColor = System.Drawing.Color.Black;
            this.lbl_G2Data.Location = new System.Drawing.Point(4, 29);
            this.lbl_G2Data.Name = "lbl_G2Data";
            this.lbl_G2Data.Size = new System.Drawing.Size(92, 22);
            this.lbl_G2Data.TabIndex = 30;
            this.lbl_G2Data.Text = "数据：";
            this.lbl_G2Data.TextAlignment = System.Drawing.StringAlignment.Far;

            this.tbl_G2.Controls.Add(this.lbl_G2Data, 0, 1);
            this.lbl_G2Update.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_G2Update.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_G2Update.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_G2Update.Font = new System.Drawing.Font("宋体", 8F);
            this.lbl_G2Update.ForeColor = System.Drawing.Color.Black;
            this.lbl_G2Update.Location = new System.Drawing.Point(4, 60);
            this.lbl_G2Update.Name = "lbl_G2Update";
            this.lbl_G2Update.Size = new System.Drawing.Size(92, 17);
            this.lbl_G2Update.TabIndex = 31;
            this.lbl_G2Update.Text = "获取当前位置";
            this.lbl_G2Update.TextAlignment = System.Drawing.StringAlignment.Far;

            this.tbl_G2.Controls.Add(this.lbl_G2Update, 0, 2);
            this.lbl_Header_GripPutR.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_GripPutR.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_GripPutR.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_GripPutR.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_GripPutR.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_GripPutR.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_GripPutR.Location = new System.Drawing.Point(105, 4);
            this.lbl_Header_GripPutR.Name = "lbl_Header_GripPutR";
            this.lbl_Header_GripPutR.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_GripPutR.TabIndex = 32;
            this.lbl_Header_GripPutR.Text = "放料R(旋转)";
            this.lbl_Header_GripPutR.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_GripPutR.Click += new System.EventHandler(this.lbl_Header_GripPutR_Click);

            this.tbl_G2.Controls.Add(this.lbl_Header_GripPutR, 1, 0);
            this.din_GripPutR.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.din_GripPutR.BackColor = System.Drawing.Color.White;
            //
            //
            //
            this.din_GripPutR.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.din_GripPutR.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_GripPutR.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_GripPutR.ButtonFreeText.Checked = true;
            this.din_GripPutR.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_GripPutR.DisplayFormat = "0.000";
            this.din_GripPutR.ForeColor = System.Drawing.Color.Black;
            this.din_GripPutR.FreeTextEntryMode = true;
            this.din_GripPutR.Increment = 1D;
            this.din_GripPutR.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.din_GripPutR.Location = new System.Drawing.Point(105, 29);
            this.din_GripPutR.MaxValue = 999999D;
            this.din_GripPutR.Name = "din_GripPutR";
            this.din_GripPutR.Size = new System.Drawing.Size(140, 25);
            this.din_GripPutR.TabIndex = 33;

            this.tbl_G2.Controls.Add(this.din_GripPutR, 1, 1);
            this.bt_UpDate_GripPutR.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_GripPutR.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_GripPutR.Checked = true;
            this.bt_UpDate_GripPutR.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_GripPutR.Location = new System.Drawing.Point(105, 59);
            this.bt_UpDate_GripPutR.Name = "bt_UpDate_GripPutR";
            this.bt_UpDate_GripPutR.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_GripPutR.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_GripPutR.TabIndex = 34;
            this.bt_UpDate_GripPutR.Text = "写入";
            this.bt_UpDate_GripPutR.Click += new System.EventHandler(this.bt_UpDate_GripPutR_Click);

            this.tbl_G2.Controls.Add(this.bt_UpDate_GripPutR, 1, 2);
            this.lbl_Header_PutX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_PutX.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_PutX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_PutX.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_PutX.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_PutX.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_PutX.Location = new System.Drawing.Point(256, 4);
            this.lbl_Header_PutX.Name = "lbl_Header_PutX";
            this.lbl_Header_PutX.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_PutX.TabIndex = 35;
            this.lbl_Header_PutX.Text = "放料X";
            this.lbl_Header_PutX.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_PutX.Click += new System.EventHandler(this.lbl_Header_PutX_Click);

            this.tbl_G2.Controls.Add(this.lbl_Header_PutX, 2, 0);
            this.din_PutX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.din_PutX.BackColor = System.Drawing.Color.White;
            //
            //
            //
            this.din_PutX.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.din_PutX.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_PutX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_PutX.ButtonFreeText.Checked = true;
            this.din_PutX.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_PutX.DisplayFormat = "0.000";
            this.din_PutX.ForeColor = System.Drawing.Color.Black;
            this.din_PutX.FreeTextEntryMode = true;
            this.din_PutX.Increment = 1D;
            this.din_PutX.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.din_PutX.Location = new System.Drawing.Point(256, 29);
            this.din_PutX.MaxValue = 999999D;
            this.din_PutX.Name = "din_PutX";
            this.din_PutX.Size = new System.Drawing.Size(140, 25);
            this.din_PutX.TabIndex = 36;

            this.tbl_G2.Controls.Add(this.din_PutX, 2, 1);
            this.bt_UpDate_PutX.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_PutX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_PutX.Checked = true;
            this.bt_UpDate_PutX.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_PutX.Location = new System.Drawing.Point(256, 59);
            this.bt_UpDate_PutX.Name = "bt_UpDate_PutX";
            this.bt_UpDate_PutX.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_PutX.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_PutX.TabIndex = 37;
            this.bt_UpDate_PutX.Text = "写入";
            this.bt_UpDate_PutX.Click += new System.EventHandler(this.bt_UpDate_PutX_Click);

            this.tbl_G2.Controls.Add(this.bt_UpDate_PutX, 2, 2);
            this.lbl_Header_PutY.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_PutY.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_PutY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_PutY.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_PutY.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_PutY.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_PutY.Location = new System.Drawing.Point(407, 4);
            this.lbl_Header_PutY.Name = "lbl_Header_PutY";
            this.lbl_Header_PutY.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_PutY.TabIndex = 38;
            this.lbl_Header_PutY.Text = "放料Y";
            this.lbl_Header_PutY.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_PutY.Click += new System.EventHandler(this.lbl_Header_PutY_Click);

            this.tbl_G2.Controls.Add(this.lbl_Header_PutY, 3, 0);
            this.din_PutY.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.din_PutY.BackColor = System.Drawing.Color.White;
            //
            //
            //
            this.din_PutY.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.din_PutY.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_PutY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_PutY.ButtonFreeText.Checked = true;
            this.din_PutY.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_PutY.DisplayFormat = "0.000";
            this.din_PutY.ForeColor = System.Drawing.Color.Black;
            this.din_PutY.FreeTextEntryMode = true;
            this.din_PutY.Increment = 1D;
            this.din_PutY.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.din_PutY.Location = new System.Drawing.Point(407, 29);
            this.din_PutY.MaxValue = 999999D;
            this.din_PutY.Name = "din_PutY";
            this.din_PutY.Size = new System.Drawing.Size(140, 25);
            this.din_PutY.TabIndex = 39;

            this.tbl_G2.Controls.Add(this.din_PutY, 3, 1);
            this.bt_UpDate_PutY.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_PutY.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_PutY.Checked = true;
            this.bt_UpDate_PutY.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_PutY.Location = new System.Drawing.Point(407, 59);
            this.bt_UpDate_PutY.Name = "bt_UpDate_PutY";
            this.bt_UpDate_PutY.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_PutY.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_PutY.TabIndex = 40;
            this.bt_UpDate_PutY.Text = "写入";
            this.bt_UpDate_PutY.Click += new System.EventHandler(this.bt_UpDate_PutY_Click);

            this.tbl_G2.Controls.Add(this.bt_UpDate_PutY, 3, 2);
            this.lbl_Header_PutZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_PutZ.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_PutZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_PutZ.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_PutZ.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_PutZ.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_PutZ.Location = new System.Drawing.Point(558, 4);
            this.lbl_Header_PutZ.Name = "lbl_Header_PutZ";
            this.lbl_Header_PutZ.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_PutZ.TabIndex = 41;
            this.lbl_Header_PutZ.Text = "放料Z";
            this.lbl_Header_PutZ.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_PutZ.Click += new System.EventHandler(this.lbl_Header_PutZ_Click);

            this.tbl_G2.Controls.Add(this.lbl_Header_PutZ, 4, 0);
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
            this.din_PutZ.Location = new System.Drawing.Point(558, 29);
            this.din_PutZ.MaxValue = 999999D;
            this.din_PutZ.Name = "din_PutZ";
            this.din_PutZ.Size = new System.Drawing.Size(140, 25);
            this.din_PutZ.TabIndex = 42;

            this.tbl_G2.Controls.Add(this.din_PutZ, 4, 1);
            this.bt_UpDate_PutZ.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_PutZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_PutZ.Checked = true;
            this.bt_UpDate_PutZ.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_PutZ.Location = new System.Drawing.Point(558, 59);
            this.bt_UpDate_PutZ.Name = "bt_UpDate_PutZ";
            this.bt_UpDate_PutZ.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_PutZ.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_PutZ.TabIndex = 43;
            this.bt_UpDate_PutZ.Text = "写入";
            this.bt_UpDate_PutZ.Click += new System.EventHandler(this.bt_UpDate_PutZ_Click);

            this.tbl_G2.Controls.Add(this.bt_UpDate_PutZ, 4, 2);
            this.tbl_G2.ForeColor = System.Drawing.Color.Black;
            this.tbl_G2.Location = new System.Drawing.Point(6, 188);
            this.tbl_G2.Name = "tbl_G2";
            this.tbl_G2.RowCount = 3;
            this.tbl_G2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tbl_G2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tbl_G2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tbl_G2.Size = new System.Drawing.Size(704, 82);
            this.tbl_G2.TabIndex = 44;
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
            this.btn_SavePara.TabIndex = 45;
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
            this.tabControl_Cyl.Controls.Add(this.tabPage_Cyl_B8);
            this.tabControl_Cyl.Location = new System.Drawing.Point(6, 368);
            this.tabControl_Cyl.Name = "tabControl_Cyl";
            this.tabControl_Cyl.SelectedIndex = 0;
            this.tabControl_Cyl.Size = new System.Drawing.Size(486, 240);
            this.tabControl_Cyl.TabIndex = 100;
            this.tabControl_Cyl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            // 
            // tabPage_Cyl_B8
            // 
            this.tabPage_Cyl_B8.Location = new System.Drawing.Point(4, 25);
            this.tabPage_Cyl_B8.Name = "tabPage_Cyl_B8";
            this.tabPage_Cyl_B8.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_Cyl_B8.Size = new System.Drawing.Size(478, 211);
            this.tabPage_Cyl_B8.TabIndex = 0;
            this.tabPage_Cyl_B8.Text = "B8右半成品翻转松夹";
            this.tabPage_Cyl_B8.UseVisualStyleBackColor = true;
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
            // Form_B8FilpPos
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(138)))), ((int)(((byte)(120)))));
            this.ClientSize = new System.Drawing.Size(1446, 614);
            this.Controls.Add(this.btn_SavePara);
            this.Controls.Add(this.tabControl_Cyl);
            this.Controls.Add(this.tbl_G0);
            this.Controls.Add(this.tbl_G1);
            this.Controls.Add(this.tbl_G2);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Controls.Add(this.pnl_GroupTag);
            this.Controls.Add(this.panel2);
            this.Name = "Form_B8FilpPos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "B8翻转工位";
            this.Load += new System.EventHandler(this.Form_B8FilpPos_Load);
            this.ResumeLayout(false);
            this.tbl_G0.ResumeLayout(false);
            this.tbl_G1.ResumeLayout(false);
            this.tbl_G2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.din_WaitZ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_PickX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_PickY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_PickZ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_GripPickR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_GripOpenPos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_GripClosePos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_GripPutR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_PutX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_PutY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_PutZ)).EndInit();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tbl_G0;
        private DevComponents.DotNetBar.LabelX lbl_G0Title;
        private DevComponents.DotNetBar.LabelX lbl_G0Data;
        private DevComponents.DotNetBar.LabelX lbl_G0Update;
        private DevComponents.DotNetBar.LabelX lbl_Header_WaitZ;
        private DevComponents.Editors.DoubleInput din_WaitZ;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_WaitZ;
        private DevComponents.DotNetBar.LabelX lbl_Header_PickX;
        private DevComponents.Editors.DoubleInput din_PickX;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_PickX;
        private DevComponents.DotNetBar.LabelX lbl_Header_PickY;
        private DevComponents.Editors.DoubleInput din_PickY;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_PickY;
        private DevComponents.DotNetBar.LabelX lbl_Header_PickZ;
        private DevComponents.Editors.DoubleInput din_PickZ;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_PickZ;
        private System.Windows.Forms.TableLayoutPanel tbl_G1;
        private DevComponents.DotNetBar.LabelX lbl_G1Title;
        private DevComponents.DotNetBar.LabelX lbl_G1Data;
        private DevComponents.DotNetBar.LabelX lbl_G1Update;
        private DevComponents.DotNetBar.LabelX lbl_Header_GripPickR;
        private DevComponents.Editors.DoubleInput din_GripPickR;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_GripPickR;
        private DevComponents.DotNetBar.LabelX lbl_Header_GripOpenPos;
        private DevComponents.Editors.DoubleInput din_GripOpenPos;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_GripOpenPos;
        private DevComponents.DotNetBar.LabelX lbl_Header_GripClosePos;
        private DevComponents.Editors.DoubleInput din_GripClosePos;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_GripClosePos;
        private System.Windows.Forms.TableLayoutPanel tbl_G2;
        private DevComponents.DotNetBar.LabelX lbl_G2Title;
        private DevComponents.DotNetBar.LabelX lbl_G2Data;
        private DevComponents.DotNetBar.LabelX lbl_G2Update;
        private DevComponents.DotNetBar.LabelX lbl_Header_GripPutR;
        private DevComponents.Editors.DoubleInput din_GripPutR;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_GripPutR;
        private DevComponents.DotNetBar.LabelX lbl_Header_PutX;
        private DevComponents.Editors.DoubleInput din_PutX;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_PutX;
        private DevComponents.DotNetBar.LabelX lbl_Header_PutY;
        private DevComponents.Editors.DoubleInput din_PutY;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_PutY;
        private DevComponents.DotNetBar.LabelX lbl_Header_PutZ;
        private DevComponents.Editors.DoubleInput din_PutZ;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_PutZ;
        private DevComponents.DotNetBar.ButtonX btn_SavePara;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TabControl tabControl_Cyl;
        private System.Windows.Forms.TabPage tabPage_Cyl_B8;
        private System.Windows.Forms.Panel pnl_GroupTag;
        private System.Windows.Forms.Panel panel2;
    }
}