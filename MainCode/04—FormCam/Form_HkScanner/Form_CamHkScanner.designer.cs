namespace AttachMachine
{
    partial class Form_CamHkScanner
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.panelEx1 = new DevComponents.DotNetBar.PanelEx();
            this.groupPanel2 = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.iIn_Gain = new DevComponents.Editors.IntegerInput();
            this.iIn_ExpTime = new DevComponents.Editors.IntegerInput();
            this.sld_ExpTime = new DevComponents.DotNetBar.Controls.Slider();
            this.labelX3 = new DevComponents.DotNetBar.LabelX();
            this.sld_Gain = new DevComponents.DotNetBar.Controls.Slider();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Check_是否取图 = new System.Windows.Forms.CheckBox();
            this.lab_MES测试结果 = new DevComponents.DotNetBar.LabelX();
            this.label_扫码结果 = new DevComponents.DotNetBar.LabelX();
            this.btn_MES测试 = new DevComponents.DotNetBar.ButtonX();
            this.btn_手动取图 = new DevComponents.DotNetBar.ButtonX();
            this.btn_SaveAll = new DevComponents.DotNetBar.ButtonX();
            this.label19 = new System.Windows.Forms.Label();
            this.cob_TipObjSelect = new System.Windows.Forms.ComboBox();
            this.lab_注释 = new DevComponents.DotNetBar.LabelX();
            this.btn_NoneImage = new DevComponents.DotNetBar.ButtonX();
            this.btn_SaveImage = new DevComponents.DotNetBar.ButtonX();
            this.btn_OneShot = new DevComponents.DotNetBar.ButtonX();
            this.btn_ScaleImage = new DevComponents.DotNetBar.ButtonX();
            this.btn_MoveImage = new DevComponents.DotNetBar.ButtonX();
            this.btn_OpenImage = new DevComponents.DotNetBar.ButtonX();
            this.btn_ContinueGrap = new DevComponents.DotNetBar.ButtonX();
            this.buttonX1 = new DevComponents.DotNetBar.ButtonX();
            this.hWindow_Final1 = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.buttonX2 = new DevComponents.DotNetBar.ButtonX();
            this.panelEx1.SuspendLayout();
            this.groupPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_Gain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_ExpTime)).BeginInit();
            this.SuspendLayout();
            // 
            // panelEx1
            // 
            this.panelEx1.CanvasColor = System.Drawing.SystemColors.Control;
            this.panelEx1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.panelEx1.Controls.Add(this.groupPanel2);
            this.panelEx1.Controls.Add(this.label2);
            this.panelEx1.Controls.Add(this.label1);
            this.panelEx1.Controls.Add(this.Check_是否取图);
            this.panelEx1.Controls.Add(this.lab_MES测试结果);
            this.panelEx1.Controls.Add(this.label_扫码结果);
            this.panelEx1.Controls.Add(this.btn_MES测试);
            this.panelEx1.DisabledBackColor = System.Drawing.Color.Empty;
            this.panelEx1.Location = new System.Drawing.Point(775, 58);
            this.panelEx1.Name = "panelEx1";
            this.panelEx1.Size = new System.Drawing.Size(439, 535);
            this.panelEx1.Style.Alignment = System.Drawing.StringAlignment.Center;
            this.panelEx1.Style.BackColor1.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.panelEx1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.panelEx1.Style.BorderColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.panelEx1.Style.ForeColor.ColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.panelEx1.Style.GradientAngle = 90;
            this.panelEx1.TabIndex = 173;
            // 
            // groupPanel2
            // 
            this.groupPanel2.BackColor = System.Drawing.Color.White;
            this.groupPanel2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.groupPanel2.Controls.Add(this.iIn_Gain);
            this.groupPanel2.Controls.Add(this.iIn_ExpTime);
            this.groupPanel2.Controls.Add(this.sld_ExpTime);
            this.groupPanel2.Controls.Add(this.labelX3);
            this.groupPanel2.Controls.Add(this.sld_Gain);
            this.groupPanel2.DisabledBackColor = System.Drawing.Color.Empty;
            this.groupPanel2.Location = new System.Drawing.Point(13, 13);
            this.groupPanel2.Name = "groupPanel2";
            this.groupPanel2.Size = new System.Drawing.Size(268, 84);
            // 
            // 
            // 
            this.groupPanel2.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.groupPanel2.Style.BackColorGradientAngle = 90;
            this.groupPanel2.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.groupPanel2.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel2.Style.BorderBottomWidth = 1;
            this.groupPanel2.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.groupPanel2.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel2.Style.BorderLeftWidth = 1;
            this.groupPanel2.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel2.Style.BorderRightWidth = 1;
            this.groupPanel2.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel2.Style.BorderTopWidth = 1;
            this.groupPanel2.Style.CornerDiameter = 4;
            this.groupPanel2.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.groupPanel2.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.groupPanel2.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.groupPanel2.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.groupPanel2.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.groupPanel2.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.groupPanel2.TabIndex = 4;
            this.groupPanel2.Text = "硬件参数";
            // 
            // iIn_Gain
            // 
            this.iIn_Gain.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.iIn_Gain.BackgroundStyle.Class = "DateTimeInputBackground";
            this.iIn_Gain.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iIn_Gain.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iIn_Gain.ForeColor = System.Drawing.Color.Black;
            this.iIn_Gain.Location = new System.Drawing.Point(168, 34);
            this.iIn_Gain.Name = "iIn_Gain";
            this.iIn_Gain.ShowUpDown = true;
            this.iIn_Gain.Size = new System.Drawing.Size(80, 25);
            this.iIn_Gain.TabIndex = 5;
            this.iIn_Gain.Value = 11;
            this.iIn_Gain.ValueChanged += new System.EventHandler(this.iIn_Gain_ValueChanged);
            // 
            // iIn_ExpTime
            // 
            this.iIn_ExpTime.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.iIn_ExpTime.BackgroundStyle.Class = "DateTimeInputBackground";
            this.iIn_ExpTime.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iIn_ExpTime.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iIn_ExpTime.DisplayFormat = "0";
            this.iIn_ExpTime.ForeColor = System.Drawing.Color.Black;
            this.iIn_ExpTime.Location = new System.Drawing.Point(168, 7);
            this.iIn_ExpTime.Name = "iIn_ExpTime";
            this.iIn_ExpTime.ShowUpDown = true;
            this.iIn_ExpTime.Size = new System.Drawing.Size(80, 25);
            this.iIn_ExpTime.TabIndex = 5;
            this.iIn_ExpTime.Value = 1000;
            this.iIn_ExpTime.ValueChanged += new System.EventHandler(this.iIn_ExpTime_ValueChanged);
            // 
            // sld_ExpTime
            // 
            this.sld_ExpTime.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.sld_ExpTime.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.sld_ExpTime.ForeColor = System.Drawing.Color.Black;
            this.sld_ExpTime.Location = new System.Drawing.Point(3, 3);
            this.sld_ExpTime.Maximum = 2147483647;
            this.sld_ExpTime.Name = "sld_ExpTime";
            this.sld_ExpTime.Size = new System.Drawing.Size(159, 26);
            this.sld_ExpTime.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.sld_ExpTime.TabIndex = 0;
            this.sld_ExpTime.Text = "曝光时间";
            this.sld_ExpTime.Value = 0;
            this.sld_ExpTime.ValueChanged += new System.EventHandler(this.sld_ExpTime_ValueChanged);
            // 
            // labelX3
            // 
            this.labelX3.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX3.ForeColor = System.Drawing.Color.Black;
            this.labelX3.Location = new System.Drawing.Point(249, 7);
            this.labelX3.Name = "labelX3";
            this.labelX3.Size = new System.Drawing.Size(20, 23);
            this.labelX3.TabIndex = 3;
            this.labelX3.Text = "us";
            // 
            // sld_Gain
            // 
            this.sld_Gain.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.sld_Gain.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.sld_Gain.ForeColor = System.Drawing.Color.Black;
            this.sld_Gain.Location = new System.Drawing.Point(3, 29);
            this.sld_Gain.Maximum = 2147483647;
            this.sld_Gain.Name = "sld_Gain";
            this.sld_Gain.Size = new System.Drawing.Size(159, 29);
            this.sld_Gain.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.sld_Gain.TabIndex = 0;
            this.sld_Gain.Text = "增益";
            this.sld_Gain.Value = 0;
            this.sld_Gain.ValueChanged += new System.EventHandler(this.sld_Gain_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(110, 283);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 15);
            this.label2.TabIndex = 95;
            this.label2.Text = "测试结果：";
            this.label2.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(17, 133);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 15);
            this.label1.TabIndex = 95;
            this.label1.Text = "扫码结果：";
            // 
            // Check_是否取图
            // 
            this.Check_是否取图.AutoSize = true;
            this.Check_是否取图.Location = new System.Drawing.Point(345, 35);
            this.Check_是否取图.Name = "Check_是否取图";
            this.Check_是否取图.Size = new System.Drawing.Size(89, 19);
            this.Check_是否取图.TabIndex = 154;
            this.Check_是否取图.Text = "是否取图";
            this.Check_是否取图.UseVisualStyleBackColor = true;
            this.Check_是否取图.CheckedChanged += new System.EventHandler(this.Check_是否取图_CheckedChanged);
            // 
            // lab_MES测试结果
            // 
            this.lab_MES测试结果.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.lab_MES测试结果.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab_MES测试结果.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lab_MES测试结果.ForeColor = System.Drawing.Color.Black;
            this.lab_MES测试结果.Location = new System.Drawing.Point(112, 301);
            this.lab_MES测试结果.Name = "lab_MES测试结果";
            this.lab_MES测试结果.Size = new System.Drawing.Size(322, 44);
            this.lab_MES测试结果.TabIndex = 155;
            this.lab_MES测试结果.Text = "结果：";
            this.lab_MES测试结果.Visible = false;
            // 
            // label_扫码结果
            // 
            this.label_扫码结果.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.label_扫码结果.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.label_扫码结果.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_扫码结果.ForeColor = System.Drawing.Color.Black;
            this.label_扫码结果.Location = new System.Drawing.Point(13, 159);
            this.label_扫码结果.Name = "label_扫码结果";
            this.label_扫码结果.Size = new System.Drawing.Size(402, 95);
            this.label_扫码结果.TabIndex = 155;
            this.label_扫码结果.Text = "结果：";
            // 
            // btn_MES测试
            // 
            this.btn_MES测试.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_MES测试.BackColor = System.Drawing.Color.Transparent;
            this.btn_MES测试.Checked = true;
            this.btn_MES测试.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_MES测试.FocusCuesEnabled = false;
            this.btn_MES测试.Location = new System.Drawing.Point(16, 284);
            this.btn_MES测试.Name = "btn_MES测试";
            this.btn_MES测试.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_MES测试.Size = new System.Drawing.Size(88, 59);
            this.btn_MES测试.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.btn_MES测试.SubItemsExpandWidth = 0;
            this.btn_MES测试.SymbolSize = 16F;
            this.btn_MES测试.TabIndex = 152;
            this.btn_MES测试.Text = "MES测试";
            this.btn_MES测试.Tooltip = "感兴趣区域";
            this.btn_MES测试.Visible = false;
            this.btn_MES测试.Click += new System.EventHandler(this.btn_MES测试_Click);
            // 
            // btn_手动取图
            // 
            this.btn_手动取图.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_手动取图.BackColor = System.Drawing.Color.Transparent;
            this.btn_手动取图.Checked = true;
            this.btn_手动取图.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_手动取图.FocusCuesEnabled = false;
            this.btn_手动取图.Location = new System.Drawing.Point(775, 12);
            this.btn_手动取图.Name = "btn_手动取图";
            this.btn_手动取图.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_手动取图.Size = new System.Drawing.Size(88, 37);
            this.btn_手动取图.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.btn_手动取图.SubItemsExpandWidth = 0;
            this.btn_手动取图.SymbolSize = 16F;
            this.btn_手动取图.TabIndex = 172;
            this.btn_手动取图.Text = "连续模式";
            this.btn_手动取图.Tooltip = "感兴趣区域";
            this.btn_手动取图.Click += new System.EventHandler(this.btn_手动取图_Click);
            // 
            // btn_SaveAll
            // 
            this.btn_SaveAll.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_SaveAll.BackColor = System.Drawing.Color.Transparent;
            this.btn_SaveAll.ColorTable = DevComponents.DotNetBar.eButtonColor.BlueOrb;
            this.btn_SaveAll.Location = new System.Drawing.Point(1080, 599);
            this.btn_SaveAll.Name = "btn_SaveAll";
            this.btn_SaveAll.Size = new System.Drawing.Size(133, 51);
            this.btn_SaveAll.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_SaveAll.TabIndex = 171;
            this.btn_SaveAll.Text = "保存";
            this.btn_SaveAll.Click += new System.EventHandler(this.btn_SaveAll_Click);
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.BackColor = System.Drawing.Color.White;
            this.label19.ForeColor = System.Drawing.Color.Black;
            this.label19.Location = new System.Drawing.Point(990, 27);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(82, 15);
            this.label19.TabIndex = 170;
            this.label19.Text = "扫码枪选择";
            // 
            // cob_TipObjSelect
            // 
            this.cob_TipObjSelect.BackColor = System.Drawing.Color.White;
            this.cob_TipObjSelect.ForeColor = System.Drawing.Color.Black;
            this.cob_TipObjSelect.FormattingEnabled = true;
            this.cob_TipObjSelect.Items.AddRange(new object[] {
            "上料扫码枪",
            "下料扫码枪"});
            this.cob_TipObjSelect.Location = new System.Drawing.Point(1079, 24);
            this.cob_TipObjSelect.Name = "cob_TipObjSelect";
            this.cob_TipObjSelect.Size = new System.Drawing.Size(135, 23);
            this.cob_TipObjSelect.TabIndex = 169;
            this.cob_TipObjSelect.SelectedIndexChanged += new System.EventHandler(this.cob_TipObjSelect_SelectedIndexChanged);
            // 
            // lab_注释
            // 
            this.lab_注释.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.lab_注释.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab_注释.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lab_注释.ForeColor = System.Drawing.Color.Black;
            this.lab_注释.Location = new System.Drawing.Point(365, 15);
            this.lab_注释.Name = "lab_注释";
            this.lab_注释.Size = new System.Drawing.Size(211, 32);
            this.lab_注释.TabIndex = 168;
            this.lab_注释.Text = "注释：";
            // 
            // btn_NoneImage
            // 
            this.btn_NoneImage.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_NoneImage.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_NoneImage.FocusCuesEnabled = false;
            this.btn_NoneImage.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_NoneImage.HotTrackingStyle = DevComponents.DotNetBar.eHotTrackingStyle.Color;
            this.btn_NoneImage.Location = new System.Drawing.Point(199, 15);
            this.btn_NoneImage.Name = "btn_NoneImage";
            this.btn_NoneImage.Size = new System.Drawing.Size(43, 34);
            this.btn_NoneImage.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_NoneImage.Symbol = "";
            this.btn_NoneImage.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_NoneImage.TabIndex = 161;
            this.btn_NoneImage.Tooltip = "取消";
            this.btn_NoneImage.Click += new System.EventHandler(this.btn_NoneImage_Click);
            // 
            // btn_SaveImage
            // 
            this.btn_SaveImage.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_SaveImage.BackColor = System.Drawing.Color.Transparent;
            this.btn_SaveImage.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_SaveImage.FocusCuesEnabled = false;
            this.btn_SaveImage.HotTrackingStyle = DevComponents.DotNetBar.eHotTrackingStyle.Color;
            this.btn_SaveImage.Location = new System.Drawing.Point(285, 15);
            this.btn_SaveImage.Name = "btn_SaveImage";
            this.btn_SaveImage.Size = new System.Drawing.Size(43, 34);
            this.btn_SaveImage.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_SaveImage.Symbol = "";
            this.btn_SaveImage.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_SaveImage.TabIndex = 163;
            this.btn_SaveImage.Tooltip = "保存图像";
            this.btn_SaveImage.Click += new System.EventHandler(this.btn_SaveImage_Click);
            // 
            // btn_OneShot
            // 
            this.btn_OneShot.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_OneShot.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_OneShot.FocusCuesEnabled = false;
            this.btn_OneShot.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_OneShot.HotTrackingStyle = DevComponents.DotNetBar.eHotTrackingStyle.Color;
            this.btn_OneShot.Location = new System.Drawing.Point(12, 12);
            this.btn_OneShot.Name = "btn_OneShot";
            this.btn_OneShot.Size = new System.Drawing.Size(43, 34);
            this.btn_OneShot.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_OneShot.Symbol = "";
            this.btn_OneShot.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_OneShot.TabIndex = 162;
            this.btn_OneShot.Tooltip = "单帧";
            this.btn_OneShot.Click += new System.EventHandler(this.btn_OneShot_Click);
            // 
            // btn_ScaleImage
            // 
            this.btn_ScaleImage.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_ScaleImage.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_ScaleImage.Enabled = false;
            this.btn_ScaleImage.FocusCuesEnabled = false;
            this.btn_ScaleImage.HotTrackingStyle = DevComponents.DotNetBar.eHotTrackingStyle.Color;
            this.btn_ScaleImage.Location = new System.Drawing.Point(156, 15);
            this.btn_ScaleImage.Name = "btn_ScaleImage";
            this.btn_ScaleImage.Size = new System.Drawing.Size(43, 34);
            this.btn_ScaleImage.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_ScaleImage.Symbol = "";
            this.btn_ScaleImage.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_ScaleImage.TabIndex = 164;
            this.btn_ScaleImage.Tooltip = "图像缩放";
            this.btn_ScaleImage.Click += new System.EventHandler(this.btn_ScaleImage_Click);
            // 
            // btn_MoveImage
            // 
            this.btn_MoveImage.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_MoveImage.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_MoveImage.Enabled = false;
            this.btn_MoveImage.FocusCuesEnabled = false;
            this.btn_MoveImage.HotTrackingStyle = DevComponents.DotNetBar.eHotTrackingStyle.Color;
            this.btn_MoveImage.Location = new System.Drawing.Point(113, 15);
            this.btn_MoveImage.Name = "btn_MoveImage";
            this.btn_MoveImage.Size = new System.Drawing.Size(43, 34);
            this.btn_MoveImage.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_MoveImage.Symbol = "";
            this.btn_MoveImage.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_MoveImage.TabIndex = 165;
            this.btn_MoveImage.Tooltip = "图像移动";
            this.btn_MoveImage.Click += new System.EventHandler(this.btn_MoveImage_Click);
            // 
            // btn_OpenImage
            // 
            this.btn_OpenImage.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_OpenImage.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_OpenImage.FocusCuesEnabled = false;
            this.btn_OpenImage.HotTrackingStyle = DevComponents.DotNetBar.eHotTrackingStyle.Color;
            this.btn_OpenImage.Location = new System.Drawing.Point(242, 15);
            this.btn_OpenImage.Name = "btn_OpenImage";
            this.btn_OpenImage.Size = new System.Drawing.Size(43, 34);
            this.btn_OpenImage.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_OpenImage.Symbol = "";
            this.btn_OpenImage.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_OpenImage.TabIndex = 166;
            this.btn_OpenImage.Tooltip = "打开图像";
            this.btn_OpenImage.Click += new System.EventHandler(this.btn_OpenImage_Click);
            // 
            // btn_ContinueGrap
            // 
            this.btn_ContinueGrap.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_ContinueGrap.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_ContinueGrap.FocusCuesEnabled = false;
            this.btn_ContinueGrap.HotTrackingStyle = DevComponents.DotNetBar.eHotTrackingStyle.Color;
            this.btn_ContinueGrap.Location = new System.Drawing.Point(55, 12);
            this.btn_ContinueGrap.Name = "btn_ContinueGrap";
            this.btn_ContinueGrap.Size = new System.Drawing.Size(43, 34);
            this.btn_ContinueGrap.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_ContinueGrap.Symbol = "";
            this.btn_ContinueGrap.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_ContinueGrap.TabIndex = 167;
            this.btn_ContinueGrap.Tooltip = "连续";
            this.btn_ContinueGrap.Visible = false;
            this.btn_ContinueGrap.Click += new System.EventHandler(this.btn_ContinueGrap_Click);
            // 
            // buttonX1
            // 
            this.buttonX1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonX1.BackColor = System.Drawing.Color.Transparent;
            this.buttonX1.Checked = true;
            this.buttonX1.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.buttonX1.FocusCuesEnabled = false;
            this.buttonX1.Location = new System.Drawing.Point(869, 13);
            this.buttonX1.Name = "buttonX1";
            this.buttonX1.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.buttonX1.Size = new System.Drawing.Size(88, 37);
            this.buttonX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.buttonX1.SubItemsExpandWidth = 0;
            this.buttonX1.SymbolSize = 16F;
            this.buttonX1.TabIndex = 181;
            this.buttonX1.Text = "扫码枪重连";
            this.buttonX1.Tooltip = "感兴趣区域";
            this.buttonX1.Click += new System.EventHandler(this.buttonX1_Click);
            // 
            // hWindow_Final1
            // 
            this.hWindow_Final1.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Final1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Final1.brush_region = null;
            this.hWindow_Final1.DrawModel = false;
            this.hWindow_Final1.final_region = null;
            this.hWindow_Final1.ForeColor = System.Drawing.Color.Black;
            this.hWindow_Final1.Image = null;
            this.hWindow_Final1.Location = new System.Drawing.Point(8, 50);
            this.hWindow_Final1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hWindow_Final1.Name = "hWindow_Final1";
            this.hWindow_Final1.Size = new System.Drawing.Size(751, 599);
            this.hWindow_Final1.TabIndex = 160;
            // 
            // buttonX2
            // 
            this.buttonX2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonX2.BackColor = System.Drawing.Color.Transparent;
            this.buttonX2.Checked = true;
            this.buttonX2.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.buttonX2.FocusCuesEnabled = false;
            this.buttonX2.Location = new System.Drawing.Point(775, 599);
            this.buttonX2.Name = "buttonX2";
            this.buttonX2.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.buttonX2.Size = new System.Drawing.Size(133, 51);
            this.buttonX2.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.buttonX2.SubItemsExpandWidth = 0;
            this.buttonX2.SymbolSize = 16F;
            this.buttonX2.TabIndex = 181;
            this.buttonX2.Text = "断开扫码枪";
            this.buttonX2.Tooltip = "感兴趣区域";
            this.buttonX2.Click += new System.EventHandler(this.buttonX2_Click);
            // 
            // Form_CamHkScanner
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1413, 661);
            this.Controls.Add(this.buttonX2);
            this.Controls.Add(this.buttonX1);
            this.Controls.Add(this.panelEx1);
            this.Controls.Add(this.btn_手动取图);
            this.Controls.Add(this.btn_SaveAll);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.cob_TipObjSelect);
            this.Controls.Add(this.lab_注释);
            this.Controls.Add(this.btn_NoneImage);
            this.Controls.Add(this.btn_SaveImage);
            this.Controls.Add(this.btn_OneShot);
            this.Controls.Add(this.btn_ScaleImage);
            this.Controls.Add(this.btn_MoveImage);
            this.Controls.Add(this.btn_OpenImage);
            this.Controls.Add(this.btn_ContinueGrap);
            this.Controls.Add(this.hWindow_Final1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_CamHkScanner";
            this.Text = " ";
            this.Load += new System.EventHandler(this.Form_Cam料盘扫码枪_Load);
            this.panelEx1.ResumeLayout(false);
            this.panelEx1.PerformLayout();
            this.groupPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.iIn_Gain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_ExpTime)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevComponents.DotNetBar.PanelEx panelEx1;
        private DevComponents.DotNetBar.Controls.GroupPanel groupPanel2;
        private DevComponents.Editors.IntegerInput iIn_Gain;
        private DevComponents.Editors.IntegerInput iIn_ExpTime;
        private DevComponents.DotNetBar.Controls.Slider sld_ExpTime;
        private DevComponents.DotNetBar.LabelX labelX3;
        private DevComponents.DotNetBar.Controls.Slider sld_Gain;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox Check_是否取图;
        private DevComponents.DotNetBar.LabelX lab_MES测试结果;
        private DevComponents.DotNetBar.LabelX label_扫码结果;
        private DevComponents.DotNetBar.ButtonX btn_MES测试;
        private DevComponents.DotNetBar.ButtonX btn_手动取图;
        private DevComponents.DotNetBar.ButtonX btn_SaveAll;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.ComboBox cob_TipObjSelect;
        private DevComponents.DotNetBar.LabelX lab_注释;
        private DevComponents.DotNetBar.ButtonX btn_NoneImage;
        private DevComponents.DotNetBar.ButtonX btn_SaveImage;
        private DevComponents.DotNetBar.ButtonX btn_OneShot;
        private DevComponents.DotNetBar.ButtonX btn_ScaleImage;
        private DevComponents.DotNetBar.ButtonX btn_MoveImage;
        private DevComponents.DotNetBar.ButtonX btn_OpenImage;
        private DevComponents.DotNetBar.ButtonX btn_ContinueGrap;
        public ChoiceTech.Halcon.Control.HWindow_Final hWindow_Final1;
        private MyControl.MyLED myLED1;
        private DevComponents.DotNetBar.ButtonX buttonX1;
        private DevComponents.DotNetBar.ButtonX buttonX2;
    }
}