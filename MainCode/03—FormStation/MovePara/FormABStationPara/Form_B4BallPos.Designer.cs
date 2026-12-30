namespace AttachMachine
{
    partial class Form_B4BallPos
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
            this.tabPage_Cyl_B4 = new System.Windows.Forms.TabPage();
            this.tbl_G0 = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_G0Title = new DevComponents.DotNetBar.LabelX();
            this.lbl_G0Data = new DevComponents.DotNetBar.LabelX();
            this.lbl_G0Update = new DevComponents.DotNetBar.LabelX();
            this.lbl_Header_PickX = new DevComponents.DotNetBar.LabelX();
            this.din_PickX = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_PickX = new DevComponents.DotNetBar.ButtonX();
            this.lbl_Header_PickZ = new DevComponents.DotNetBar.LabelX();
            this.din_PickZ = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_PickZ = new DevComponents.DotNetBar.ButtonX();
            this.lbl_Header_WaitZ = new DevComponents.DotNetBar.LabelX();
            this.din_WaitZ = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_WaitZ = new DevComponents.DotNetBar.ButtonX();
            this.lbl_Header_PutX = new DevComponents.DotNetBar.LabelX();
            this.din_PutX = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_PutX = new DevComponents.DotNetBar.ButtonX();
            this.lbl_Header_PutZ = new DevComponents.DotNetBar.LabelX();
            this.din_PutZ = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_PutZ = new DevComponents.DotNetBar.ButtonX();
            this.tbl_G1 = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_G1Title = new DevComponents.DotNetBar.LabelX();
            this.lbl_G1Data = new DevComponents.DotNetBar.LabelX();
            this.lbl_G1Update = new DevComponents.DotNetBar.LabelX();
            this.lbl_Header_FeedPhotoAvoidX = new DevComponents.DotNetBar.LabelX();
            this.din_FeedPhotoAvoidX = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_FeedPhotoAvoidX = new DevComponents.DotNetBar.ButtonX();
            this.lbl_Header_CheckPhotoX = new DevComponents.DotNetBar.LabelX();
            this.din_CheckPhotoX = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_CheckPhotoX = new DevComponents.DotNetBar.ButtonX();
            this.lbl_Header_CheckPhotoZ = new DevComponents.DotNetBar.LabelX();
            this.din_CheckPhotoZ = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_CheckPhotoZ = new DevComponents.DotNetBar.ButtonX();
            this.lbl_Header_GuidPhotoX = new DevComponents.DotNetBar.LabelX();
            this.din_GuidPhotoX = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_GuidPhotoX = new DevComponents.DotNetBar.ButtonX();
            this.lbl_Header_GuidPhotoZ = new DevComponents.DotNetBar.LabelX();
            this.din_GuidPhotoZ = new DevComponents.Editors.DoubleInput();
            this.bt_UpDate_GuidPhotoZ = new DevComponents.DotNetBar.ButtonX();
            this.btn_SavePara = new DevComponents.DotNetBar.ButtonX();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tbl_G0.SuspendLayout();
            this.tbl_G1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.din_PickX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_PickZ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_WaitZ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_PutX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_PutZ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_FeedPhotoAvoidX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_CheckPhotoX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_CheckPhotoZ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_GuidPhotoX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_GuidPhotoZ)).BeginInit();
            this.SuspendLayout();
            // tbl_G0（取放料）
            this.tbl_G0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(211)))), ((int)(((byte)(211)))));
            this.tbl_G0.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tbl_G0.ColumnCount = 6;
            this.tbl_G0.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tbl_G0.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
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
            this.lbl_G0Title.Text = "取放料";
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
            this.lbl_Header_PickX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_PickX.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_PickX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_PickX.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_PickX.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_PickX.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_PickX.Location = new System.Drawing.Point(105, 4);
            this.lbl_Header_PickX.Name = "lbl_Header_PickX";
            this.lbl_Header_PickX.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_PickX.TabIndex = 3;
            this.lbl_Header_PickX.Text = "珠子取料X";
            this.lbl_Header_PickX.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_PickX.Click += new System.EventHandler(this.lbl_Header_PickX_Click);

            this.tbl_G0.Controls.Add(this.lbl_Header_PickX, 1, 0);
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
            this.din_PickX.Location = new System.Drawing.Point(105, 29);
            this.din_PickX.MaxValue = 999999D;
            this.din_PickX.Name = "din_PickX";
            this.din_PickX.Size = new System.Drawing.Size(140, 25);
            this.din_PickX.TabIndex = 4;

            this.tbl_G0.Controls.Add(this.din_PickX, 1, 1);
            this.bt_UpDate_PickX.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_PickX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_PickX.Checked = true;
            this.bt_UpDate_PickX.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_PickX.Location = new System.Drawing.Point(105, 59);
            this.bt_UpDate_PickX.Name = "bt_UpDate_PickX";
            this.bt_UpDate_PickX.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_PickX.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_PickX.TabIndex = 5;
            this.bt_UpDate_PickX.Text = "写入";
            this.bt_UpDate_PickX.Click += new System.EventHandler(this.bt_UpDate_PickX_Click);

            this.tbl_G0.Controls.Add(this.bt_UpDate_PickX, 1, 2);
            this.lbl_Header_PickZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_PickZ.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_PickZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_PickZ.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_PickZ.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_PickZ.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_PickZ.Location = new System.Drawing.Point(256, 4);
            this.lbl_Header_PickZ.Name = "lbl_Header_PickZ";
            this.lbl_Header_PickZ.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_PickZ.TabIndex = 6;
            this.lbl_Header_PickZ.Text = "珠子取料Z";
            this.lbl_Header_PickZ.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_PickZ.Click += new System.EventHandler(this.lbl_Header_PickZ_Click);

            this.tbl_G0.Controls.Add(this.lbl_Header_PickZ, 2, 0);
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
            this.din_PickZ.Location = new System.Drawing.Point(256, 29);
            this.din_PickZ.MaxValue = 999999D;
            this.din_PickZ.Name = "din_PickZ";
            this.din_PickZ.Size = new System.Drawing.Size(140, 25);
            this.din_PickZ.TabIndex = 7;

            this.tbl_G0.Controls.Add(this.din_PickZ, 2, 1);
            this.bt_UpDate_PickZ.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_PickZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_PickZ.Checked = true;
            this.bt_UpDate_PickZ.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_PickZ.Location = new System.Drawing.Point(256, 59);
            this.bt_UpDate_PickZ.Name = "bt_UpDate_PickZ";
            this.bt_UpDate_PickZ.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_PickZ.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_PickZ.TabIndex = 8;
            this.bt_UpDate_PickZ.Text = "写入";
            this.bt_UpDate_PickZ.Click += new System.EventHandler(this.bt_UpDate_PickZ_Click);

            this.tbl_G0.Controls.Add(this.bt_UpDate_PickZ, 2, 2);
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
            this.lbl_Header_WaitZ.Text = "取料等待Z";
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
            this.lbl_Header_PutX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_PutX.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_PutX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_PutX.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_PutX.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_PutX.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_PutX.Location = new System.Drawing.Point(558, 4);
            this.lbl_Header_PutX.Name = "lbl_Header_PutX";
            this.lbl_Header_PutX.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_PutX.TabIndex = 12;
            this.lbl_Header_PutX.Text = "珠子放料X";
            this.lbl_Header_PutX.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_PutX.Click += new System.EventHandler(this.lbl_Header_PutX_Click);

            this.tbl_G0.Controls.Add(this.lbl_Header_PutX, 4, 0);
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
            this.din_PutX.Location = new System.Drawing.Point(558, 29);
            this.din_PutX.MaxValue = 999999D;
            this.din_PutX.Name = "din_PutX";
            this.din_PutX.Size = new System.Drawing.Size(140, 25);
            this.din_PutX.TabIndex = 13;

            this.tbl_G0.Controls.Add(this.din_PutX, 4, 1);
            this.bt_UpDate_PutX.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_PutX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_PutX.Checked = true;
            this.bt_UpDate_PutX.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_PutX.Location = new System.Drawing.Point(558, 59);
            this.bt_UpDate_PutX.Name = "bt_UpDate_PutX";
            this.bt_UpDate_PutX.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_PutX.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_PutX.TabIndex = 14;
            this.bt_UpDate_PutX.Text = "写入";
            this.bt_UpDate_PutX.Click += new System.EventHandler(this.bt_UpDate_PutX_Click);

            this.tbl_G0.Controls.Add(this.bt_UpDate_PutX, 4, 2);
            this.lbl_Header_PutZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_PutZ.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_PutZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_PutZ.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_PutZ.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_PutZ.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_PutZ.Location = new System.Drawing.Point(709, 4);
            this.lbl_Header_PutZ.Name = "lbl_Header_PutZ";
            this.lbl_Header_PutZ.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_PutZ.TabIndex = 15;
            this.lbl_Header_PutZ.Text = "珠子放料Z";
            this.lbl_Header_PutZ.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_PutZ.Click += new System.EventHandler(this.lbl_Header_PutZ_Click);

            this.tbl_G0.Controls.Add(this.lbl_Header_PutZ, 5, 0);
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
            this.din_PutZ.Location = new System.Drawing.Point(709, 29);
            this.din_PutZ.MaxValue = 999999D;
            this.din_PutZ.Name = "din_PutZ";
            this.din_PutZ.Size = new System.Drawing.Size(140, 25);
            this.din_PutZ.TabIndex = 16;

            this.tbl_G0.Controls.Add(this.din_PutZ, 5, 1);
            this.bt_UpDate_PutZ.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_PutZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_PutZ.Checked = true;
            this.bt_UpDate_PutZ.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_PutZ.Location = new System.Drawing.Point(709, 59);
            this.bt_UpDate_PutZ.Name = "bt_UpDate_PutZ";
            this.bt_UpDate_PutZ.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_PutZ.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_PutZ.TabIndex = 17;
            this.bt_UpDate_PutZ.Text = "写入";
            this.bt_UpDate_PutZ.Click += new System.EventHandler(this.bt_UpDate_PutZ_Click);

            this.tbl_G0.Controls.Add(this.bt_UpDate_PutZ, 5, 2);
            this.tbl_G0.ForeColor = System.Drawing.Color.Black;
            this.tbl_G0.Location = new System.Drawing.Point(6, 8);
            this.tbl_G0.Name = "tbl_G0";
            this.tbl_G0.RowCount = 3;
            this.tbl_G0.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tbl_G0.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tbl_G0.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tbl_G0.Size = new System.Drawing.Size(854, 82);
            this.tbl_G0.TabIndex = 18;
            // 
            // tbl_G1（拍照）
            this.tbl_G1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(211)))), ((int)(((byte)(211)))));
            this.tbl_G1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tbl_G1.ColumnCount = 6;
            this.tbl_G1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tbl_G1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tbl_G1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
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
            this.lbl_G1Title.TabIndex = 19;
            this.lbl_G1Title.Text = "拍照";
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
            this.lbl_G1Data.TabIndex = 20;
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
            this.lbl_G1Update.TabIndex = 21;
            this.lbl_G1Update.Text = "获取当前位置";
            this.lbl_G1Update.TextAlignment = System.Drawing.StringAlignment.Far;

            this.tbl_G1.Controls.Add(this.lbl_G1Update, 0, 2);
            this.lbl_Header_FeedPhotoAvoidX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_FeedPhotoAvoidX.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_FeedPhotoAvoidX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_FeedPhotoAvoidX.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_FeedPhotoAvoidX.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_FeedPhotoAvoidX.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_FeedPhotoAvoidX.Location = new System.Drawing.Point(105, 4);
            this.lbl_Header_FeedPhotoAvoidX.Name = "lbl_Header_FeedPhotoAvoidX";
            this.lbl_Header_FeedPhotoAvoidX.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_FeedPhotoAvoidX.TabIndex = 22;
            this.lbl_Header_FeedPhotoAvoidX.Text = "拍照避让X";
            this.lbl_Header_FeedPhotoAvoidX.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_FeedPhotoAvoidX.Click += new System.EventHandler(this.lbl_Header_FeedPhotoAvoidX_Click);

            this.tbl_G1.Controls.Add(this.lbl_Header_FeedPhotoAvoidX, 1, 0);
            this.din_FeedPhotoAvoidX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.din_FeedPhotoAvoidX.BackColor = System.Drawing.Color.White;
            //
            //
            //
            this.din_FeedPhotoAvoidX.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.din_FeedPhotoAvoidX.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_FeedPhotoAvoidX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_FeedPhotoAvoidX.ButtonFreeText.Checked = true;
            this.din_FeedPhotoAvoidX.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_FeedPhotoAvoidX.DisplayFormat = "0.000";
            this.din_FeedPhotoAvoidX.ForeColor = System.Drawing.Color.Black;
            this.din_FeedPhotoAvoidX.FreeTextEntryMode = true;
            this.din_FeedPhotoAvoidX.Increment = 1D;
            this.din_FeedPhotoAvoidX.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.din_FeedPhotoAvoidX.Location = new System.Drawing.Point(105, 29);
            this.din_FeedPhotoAvoidX.MaxValue = 999999D;
            this.din_FeedPhotoAvoidX.Name = "din_FeedPhotoAvoidX";
            this.din_FeedPhotoAvoidX.Size = new System.Drawing.Size(140, 25);
            this.din_FeedPhotoAvoidX.TabIndex = 23;

            this.tbl_G1.Controls.Add(this.din_FeedPhotoAvoidX, 1, 1);
            this.bt_UpDate_FeedPhotoAvoidX.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_FeedPhotoAvoidX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_FeedPhotoAvoidX.Checked = true;
            this.bt_UpDate_FeedPhotoAvoidX.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_FeedPhotoAvoidX.Location = new System.Drawing.Point(105, 59);
            this.bt_UpDate_FeedPhotoAvoidX.Name = "bt_UpDate_FeedPhotoAvoidX";
            this.bt_UpDate_FeedPhotoAvoidX.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_FeedPhotoAvoidX.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_FeedPhotoAvoidX.TabIndex = 24;
            this.bt_UpDate_FeedPhotoAvoidX.Text = "写入";
            this.bt_UpDate_FeedPhotoAvoidX.Click += new System.EventHandler(this.bt_UpDate_FeedPhotoAvoidX_Click);

            this.tbl_G1.Controls.Add(this.bt_UpDate_FeedPhotoAvoidX, 1, 2);
            this.lbl_Header_CheckPhotoX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_CheckPhotoX.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_CheckPhotoX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_CheckPhotoX.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_CheckPhotoX.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_CheckPhotoX.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_CheckPhotoX.Location = new System.Drawing.Point(256, 4);
            this.lbl_Header_CheckPhotoX.Name = "lbl_Header_CheckPhotoX";
            this.lbl_Header_CheckPhotoX.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_CheckPhotoX.TabIndex = 25;
            this.lbl_Header_CheckPhotoX.Text = "组装检测X";
            this.lbl_Header_CheckPhotoX.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_CheckPhotoX.Click += new System.EventHandler(this.lbl_Header_CheckPhotoX_Click);

            this.tbl_G1.Controls.Add(this.lbl_Header_CheckPhotoX, 2, 0);
            this.din_CheckPhotoX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.din_CheckPhotoX.BackColor = System.Drawing.Color.White;
            //
            //
            //
            this.din_CheckPhotoX.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.din_CheckPhotoX.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_CheckPhotoX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_CheckPhotoX.ButtonFreeText.Checked = true;
            this.din_CheckPhotoX.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_CheckPhotoX.DisplayFormat = "0.000";
            this.din_CheckPhotoX.ForeColor = System.Drawing.Color.Black;
            this.din_CheckPhotoX.FreeTextEntryMode = true;
            this.din_CheckPhotoX.Increment = 1D;
            this.din_CheckPhotoX.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.din_CheckPhotoX.Location = new System.Drawing.Point(256, 29);
            this.din_CheckPhotoX.MaxValue = 999999D;
            this.din_CheckPhotoX.Name = "din_CheckPhotoX";
            this.din_CheckPhotoX.Size = new System.Drawing.Size(140, 25);
            this.din_CheckPhotoX.TabIndex = 26;

            this.tbl_G1.Controls.Add(this.din_CheckPhotoX, 2, 1);
            this.bt_UpDate_CheckPhotoX.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_CheckPhotoX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_CheckPhotoX.Checked = true;
            this.bt_UpDate_CheckPhotoX.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_CheckPhotoX.Location = new System.Drawing.Point(256, 59);
            this.bt_UpDate_CheckPhotoX.Name = "bt_UpDate_CheckPhotoX";
            this.bt_UpDate_CheckPhotoX.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_CheckPhotoX.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_CheckPhotoX.TabIndex = 27;
            this.bt_UpDate_CheckPhotoX.Text = "写入";
            this.bt_UpDate_CheckPhotoX.Click += new System.EventHandler(this.bt_UpDate_CheckPhotoX_Click);

            this.tbl_G1.Controls.Add(this.bt_UpDate_CheckPhotoX, 2, 2);
            this.lbl_Header_CheckPhotoZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_CheckPhotoZ.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_CheckPhotoZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_CheckPhotoZ.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_CheckPhotoZ.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_CheckPhotoZ.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_CheckPhotoZ.Location = new System.Drawing.Point(407, 4);
            this.lbl_Header_CheckPhotoZ.Name = "lbl_Header_CheckPhotoZ";
            this.lbl_Header_CheckPhotoZ.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_CheckPhotoZ.TabIndex = 28;
            this.lbl_Header_CheckPhotoZ.Text = "组装检测Z";
            this.lbl_Header_CheckPhotoZ.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_CheckPhotoZ.Click += new System.EventHandler(this.lbl_Header_CheckPhotoZ_Click);

            this.tbl_G1.Controls.Add(this.lbl_Header_CheckPhotoZ, 3, 0);
            this.din_CheckPhotoZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.din_CheckPhotoZ.BackColor = System.Drawing.Color.White;
            //
            //
            //
            this.din_CheckPhotoZ.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.din_CheckPhotoZ.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_CheckPhotoZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_CheckPhotoZ.ButtonFreeText.Checked = true;
            this.din_CheckPhotoZ.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_CheckPhotoZ.DisplayFormat = "0.000";
            this.din_CheckPhotoZ.ForeColor = System.Drawing.Color.Black;
            this.din_CheckPhotoZ.FreeTextEntryMode = true;
            this.din_CheckPhotoZ.Increment = 1D;
            this.din_CheckPhotoZ.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.din_CheckPhotoZ.Location = new System.Drawing.Point(407, 29);
            this.din_CheckPhotoZ.MaxValue = 999999D;
            this.din_CheckPhotoZ.Name = "din_CheckPhotoZ";
            this.din_CheckPhotoZ.Size = new System.Drawing.Size(140, 25);
            this.din_CheckPhotoZ.TabIndex = 29;

            this.tbl_G1.Controls.Add(this.din_CheckPhotoZ, 3, 1);
            this.bt_UpDate_CheckPhotoZ.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_CheckPhotoZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_CheckPhotoZ.Checked = true;
            this.bt_UpDate_CheckPhotoZ.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_CheckPhotoZ.Location = new System.Drawing.Point(407, 59);
            this.bt_UpDate_CheckPhotoZ.Name = "bt_UpDate_CheckPhotoZ";
            this.bt_UpDate_CheckPhotoZ.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_CheckPhotoZ.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_CheckPhotoZ.TabIndex = 30;
            this.bt_UpDate_CheckPhotoZ.Text = "写入";
            this.bt_UpDate_CheckPhotoZ.Click += new System.EventHandler(this.bt_UpDate_CheckPhotoZ_Click);

            this.tbl_G1.Controls.Add(this.bt_UpDate_CheckPhotoZ, 3, 2);
            this.lbl_Header_GuidPhotoX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_GuidPhotoX.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_GuidPhotoX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_GuidPhotoX.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_GuidPhotoX.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_GuidPhotoX.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_GuidPhotoX.Location = new System.Drawing.Point(558, 4);
            this.lbl_Header_GuidPhotoX.Name = "lbl_Header_GuidPhotoX";
            this.lbl_Header_GuidPhotoX.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_GuidPhotoX.TabIndex = 31;
            this.lbl_Header_GuidPhotoX.Text = "引导拍照X";
            this.lbl_Header_GuidPhotoX.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_GuidPhotoX.Click += new System.EventHandler(this.lbl_Header_GuidPhotoX_Click);

            this.tbl_G1.Controls.Add(this.lbl_Header_GuidPhotoX, 4, 0);
            this.din_GuidPhotoX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.din_GuidPhotoX.BackColor = System.Drawing.Color.White;
            //
            //
            //
            this.din_GuidPhotoX.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.din_GuidPhotoX.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_GuidPhotoX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_GuidPhotoX.ButtonFreeText.Checked = true;
            this.din_GuidPhotoX.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_GuidPhotoX.DisplayFormat = "0.000";
            this.din_GuidPhotoX.ForeColor = System.Drawing.Color.Black;
            this.din_GuidPhotoX.FreeTextEntryMode = true;
            this.din_GuidPhotoX.Increment = 1D;
            this.din_GuidPhotoX.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.din_GuidPhotoX.Location = new System.Drawing.Point(558, 29);
            this.din_GuidPhotoX.MaxValue = 999999D;
            this.din_GuidPhotoX.Name = "din_GuidPhotoX";
            this.din_GuidPhotoX.Size = new System.Drawing.Size(140, 25);
            this.din_GuidPhotoX.TabIndex = 32;

            this.tbl_G1.Controls.Add(this.din_GuidPhotoX, 4, 1);
            this.bt_UpDate_GuidPhotoX.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_GuidPhotoX.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_GuidPhotoX.Checked = true;
            this.bt_UpDate_GuidPhotoX.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_GuidPhotoX.Location = new System.Drawing.Point(558, 59);
            this.bt_UpDate_GuidPhotoX.Name = "bt_UpDate_GuidPhotoX";
            this.bt_UpDate_GuidPhotoX.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_GuidPhotoX.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_GuidPhotoX.TabIndex = 33;
            this.bt_UpDate_GuidPhotoX.Text = "写入";
            this.bt_UpDate_GuidPhotoX.Click += new System.EventHandler(this.bt_UpDate_GuidPhotoX_Click);

            this.tbl_G1.Controls.Add(this.bt_UpDate_GuidPhotoX, 4, 2);
            this.lbl_Header_GuidPhotoZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lbl_Header_GuidPhotoZ.BackColor = System.Drawing.Color.Transparent;
            //
            //
            //
            this.lbl_Header_GuidPhotoZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lbl_Header_GuidPhotoZ.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lbl_Header_GuidPhotoZ.Font = new System.Drawing.Font("宋体", 9F);
            this.lbl_Header_GuidPhotoZ.ForeColor = System.Drawing.Color.Black;
            this.lbl_Header_GuidPhotoZ.Location = new System.Drawing.Point(709, 4);
            this.lbl_Header_GuidPhotoZ.Name = "lbl_Header_GuidPhotoZ";
            this.lbl_Header_GuidPhotoZ.Size = new System.Drawing.Size(140, 17);
            this.lbl_Header_GuidPhotoZ.TabIndex = 34;
            this.lbl_Header_GuidPhotoZ.Text = "引导拍照Z";
            this.lbl_Header_GuidPhotoZ.TextAlignment = System.Drawing.StringAlignment.Center;
            this.lbl_Header_GuidPhotoZ.Click += new System.EventHandler(this.lbl_Header_GuidPhotoZ_Click);

            this.tbl_G1.Controls.Add(this.lbl_Header_GuidPhotoZ, 5, 0);
            this.din_GuidPhotoZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.din_GuidPhotoZ.BackColor = System.Drawing.Color.White;
            //
            //
            //
            this.din_GuidPhotoZ.BackgroundStyle.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.din_GuidPhotoZ.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_GuidPhotoZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_GuidPhotoZ.ButtonFreeText.Checked = true;
            this.din_GuidPhotoZ.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_GuidPhotoZ.DisplayFormat = "0.000";
            this.din_GuidPhotoZ.ForeColor = System.Drawing.Color.Black;
            this.din_GuidPhotoZ.FreeTextEntryMode = true;
            this.din_GuidPhotoZ.Increment = 1D;
            this.din_GuidPhotoZ.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.din_GuidPhotoZ.Location = new System.Drawing.Point(709, 29);
            this.din_GuidPhotoZ.MaxValue = 999999D;
            this.din_GuidPhotoZ.Name = "din_GuidPhotoZ";
            this.din_GuidPhotoZ.Size = new System.Drawing.Size(140, 25);
            this.din_GuidPhotoZ.TabIndex = 35;

            this.tbl_G1.Controls.Add(this.din_GuidPhotoZ, 5, 1);
            this.bt_UpDate_GuidPhotoZ.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpDate_GuidPhotoZ.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.bt_UpDate_GuidPhotoZ.Checked = true;
            this.bt_UpDate_GuidPhotoZ.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpDate_GuidPhotoZ.Location = new System.Drawing.Point(709, 59);
            this.bt_UpDate_GuidPhotoZ.Name = "bt_UpDate_GuidPhotoZ";
            this.bt_UpDate_GuidPhotoZ.Size = new System.Drawing.Size(140, 20);
            this.bt_UpDate_GuidPhotoZ.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpDate_GuidPhotoZ.TabIndex = 36;
            this.bt_UpDate_GuidPhotoZ.Text = "写入";
            this.bt_UpDate_GuidPhotoZ.Click += new System.EventHandler(this.bt_UpDate_GuidPhotoZ_Click);

            this.tbl_G1.Controls.Add(this.bt_UpDate_GuidPhotoZ, 5, 2);
            this.tbl_G1.ForeColor = System.Drawing.Color.Black;
            this.tbl_G1.Location = new System.Drawing.Point(6, 98);
            this.tbl_G1.Name = "tbl_G1";
            this.tbl_G1.RowCount = 3;
            this.tbl_G1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.tbl_G1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tbl_G1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tbl_G1.Size = new System.Drawing.Size(854, 82);
            this.tbl_G1.TabIndex = 37;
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
            this.btn_SavePara.TabIndex = 38;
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
            this.tabControl_Cyl.Controls.Add(this.tabPage_Cyl_B4);
            this.tabControl_Cyl.Location = new System.Drawing.Point(6, 368);
            this.tabControl_Cyl.Name = "tabControl_Cyl";
            this.tabControl_Cyl.SelectedIndex = 0;
            this.tabControl_Cyl.Size = new System.Drawing.Size(486, 240);
            this.tabControl_Cyl.TabIndex = 100;
            this.tabControl_Cyl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            // 
            // tabPage_Cyl_B4
            // 
            this.tabPage_Cyl_B4.Location = new System.Drawing.Point(4, 25);
            this.tabPage_Cyl_B4.Name = "tabPage_Cyl_B4";
            this.tabPage_Cyl_B4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_Cyl_B4.Size = new System.Drawing.Size(478, 211);
            this.tabPage_Cyl_B4.TabIndex = 0;
            this.tabPage_Cyl_B4.Text = "B4右供珠上下";
            this.tabPage_Cyl_B4.UseVisualStyleBackColor = true;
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
            // Form_B4BallPos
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
            this.Name = "Form_B4BallPos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "B4装珠子工位";
            this.Load += new System.EventHandler(this.Form_B4BallPos_Load);
            this.ResumeLayout(false);
            this.tbl_G0.ResumeLayout(false);
            this.tbl_G1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.din_PickX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_PickZ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_WaitZ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_PutX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_PutZ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_FeedPhotoAvoidX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_CheckPhotoX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_CheckPhotoZ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_GuidPhotoX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_GuidPhotoZ)).EndInit();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tbl_G0;
        private DevComponents.DotNetBar.LabelX lbl_G0Title;
        private DevComponents.DotNetBar.LabelX lbl_G0Data;
        private DevComponents.DotNetBar.LabelX lbl_G0Update;
        private DevComponents.DotNetBar.LabelX lbl_Header_PickX;
        private DevComponents.Editors.DoubleInput din_PickX;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_PickX;
        private DevComponents.DotNetBar.LabelX lbl_Header_PickZ;
        private DevComponents.Editors.DoubleInput din_PickZ;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_PickZ;
        private DevComponents.DotNetBar.LabelX lbl_Header_WaitZ;
        private DevComponents.Editors.DoubleInput din_WaitZ;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_WaitZ;
        private DevComponents.DotNetBar.LabelX lbl_Header_PutX;
        private DevComponents.Editors.DoubleInput din_PutX;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_PutX;
        private DevComponents.DotNetBar.LabelX lbl_Header_PutZ;
        private DevComponents.Editors.DoubleInput din_PutZ;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_PutZ;
        private System.Windows.Forms.TableLayoutPanel tbl_G1;
        private DevComponents.DotNetBar.LabelX lbl_G1Title;
        private DevComponents.DotNetBar.LabelX lbl_G1Data;
        private DevComponents.DotNetBar.LabelX lbl_G1Update;
        private DevComponents.DotNetBar.LabelX lbl_Header_FeedPhotoAvoidX;
        private DevComponents.Editors.DoubleInput din_FeedPhotoAvoidX;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_FeedPhotoAvoidX;
        private DevComponents.DotNetBar.LabelX lbl_Header_CheckPhotoX;
        private DevComponents.Editors.DoubleInput din_CheckPhotoX;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_CheckPhotoX;
        private DevComponents.DotNetBar.LabelX lbl_Header_CheckPhotoZ;
        private DevComponents.Editors.DoubleInput din_CheckPhotoZ;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_CheckPhotoZ;
        private DevComponents.DotNetBar.LabelX lbl_Header_GuidPhotoX;
        private DevComponents.Editors.DoubleInput din_GuidPhotoX;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_GuidPhotoX;
        private DevComponents.DotNetBar.LabelX lbl_Header_GuidPhotoZ;
        private DevComponents.Editors.DoubleInput din_GuidPhotoZ;
        private DevComponents.DotNetBar.ButtonX bt_UpDate_GuidPhotoZ;
        private DevComponents.DotNetBar.ButtonX btn_SavePara;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TabControl tabControl_Cyl;
        private System.Windows.Forms.TabPage tabPage_Cyl_B4;
        private System.Windows.Forms.Panel pnl_GroupTag;
        private System.Windows.Forms.Panel panel2;
    }
}