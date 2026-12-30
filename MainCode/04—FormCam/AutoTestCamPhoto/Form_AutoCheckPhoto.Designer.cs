namespace AttachMachine
{
    partial class Form_AutoCheckPhoto
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.bt_OneKeyPhotoResult = new DevComponents.DotNetBar.ButtonX();
            this.groupPanel4 = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.Bt_FinishOnekeyPhotoMove = new DevComponents.DotNetBar.ButtonX();
            this.Bt_Pause = new DevComponents.DotNetBar.ButtonX();
            this.groupPanel1 = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.cbUseCheckLenstray2 = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.Bt_FinishLensTrayPhotoMove = new DevComponents.DotNetBar.ButtonX();
            this.bt_OneKeyLensTrayPhotoResult = new DevComponents.DotNetBar.ButtonX();
            this.hWd_LensTray = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.hWd_BarryTray = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.groupPanel4.SuspendLayout();
            this.groupPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 200;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // bt_OneKeyPhotoResult
            // 
            this.bt_OneKeyPhotoResult.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_OneKeyPhotoResult.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_OneKeyPhotoResult.Location = new System.Drawing.Point(14, 15);
            this.bt_OneKeyPhotoResult.Name = "bt_OneKeyPhotoResult";
            this.bt_OneKeyPhotoResult.Size = new System.Drawing.Size(132, 30);
            this.bt_OneKeyPhotoResult.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_OneKeyPhotoResult.TabIndex = 63;
            this.bt_OneKeyPhotoResult.Text = "一键拍照获取结果";
            this.bt_OneKeyPhotoResult.Click += new System.EventHandler(this.bt_OneKeyPhotoResult_Click);
            // 
            // groupPanel4
            // 
            this.groupPanel4.BackColor = System.Drawing.Color.White;
            this.groupPanel4.CanvasColor = System.Drawing.SystemColors.Control;
            this.groupPanel4.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.groupPanel4.Controls.Add(this.Bt_FinishOnekeyPhotoMove);
            this.groupPanel4.Controls.Add(this.bt_OneKeyPhotoResult);
            this.groupPanel4.DisabledBackColor = System.Drawing.Color.Empty;
            this.groupPanel4.Location = new System.Drawing.Point(108, 518);
            this.groupPanel4.Name = "groupPanel4";
            this.groupPanel4.Size = new System.Drawing.Size(280, 85);
            // 
            // 
            // 
            this.groupPanel4.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.groupPanel4.Style.BackColorGradientAngle = 90;
            this.groupPanel4.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.groupPanel4.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel4.Style.BorderBottomWidth = 1;
            this.groupPanel4.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.groupPanel4.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel4.Style.BorderLeftWidth = 1;
            this.groupPanel4.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel4.Style.BorderRightWidth = 1;
            this.groupPanel4.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel4.Style.BorderTopWidth = 1;
            this.groupPanel4.Style.CornerDiameter = 4;
            this.groupPanel4.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.groupPanel4.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.groupPanel4.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.groupPanel4.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.groupPanel4.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.groupPanel4.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.groupPanel4.TabIndex = 94;
            this.groupPanel4.Text = "镜筒料盘拍照验证";
            // 
            // Bt_FinishOnekeyPhotoMove
            // 
            this.Bt_FinishOnekeyPhotoMove.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.Bt_FinishOnekeyPhotoMove.BackColor = System.Drawing.Color.SkyBlue;
            this.Bt_FinishOnekeyPhotoMove.Checked = true;
            this.Bt_FinishOnekeyPhotoMove.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.Bt_FinishOnekeyPhotoMove.Font = new System.Drawing.Font("宋体", 9F);
            this.Bt_FinishOnekeyPhotoMove.Location = new System.Drawing.Point(169, 14);
            this.Bt_FinishOnekeyPhotoMove.Name = "Bt_FinishOnekeyPhotoMove";
            this.Bt_FinishOnekeyPhotoMove.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(8);
            this.Bt_FinishOnekeyPhotoMove.Size = new System.Drawing.Size(90, 37);
            this.Bt_FinishOnekeyPhotoMove.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.Bt_FinishOnekeyPhotoMove.TabIndex = 253;
            this.Bt_FinishOnekeyPhotoMove.Text = "结束";
            this.Bt_FinishOnekeyPhotoMove.Click += new System.EventHandler(this.Bt_FinishOnekeyPhotoMove_Click);
            // 
            // Bt_Pause
            // 
            this.Bt_Pause.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.Bt_Pause.BackColor = System.Drawing.Color.Gray;
            this.Bt_Pause.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.Bt_Pause.Font = new System.Drawing.Font("宋体", 25F);
            this.Bt_Pause.Location = new System.Drawing.Point(410, 518);
            this.Bt_Pause.Name = "Bt_Pause";
            this.Bt_Pause.Size = new System.Drawing.Size(186, 98);
            this.Bt_Pause.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.Bt_Pause.TabIndex = 237;
            this.Bt_Pause.Text = "暂停";
            this.Bt_Pause.Click += new System.EventHandler(this.Bt_Pause_Click);
            // 
            // groupPanel1
            // 
            this.groupPanel1.BackColor = System.Drawing.Color.White;
            this.groupPanel1.CanvasColor = System.Drawing.SystemColors.Control;
            this.groupPanel1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.groupPanel1.Controls.Add(this.cbUseCheckLenstray2);
            this.groupPanel1.Controls.Add(this.Bt_FinishLensTrayPhotoMove);
            this.groupPanel1.Controls.Add(this.bt_OneKeyLensTrayPhotoResult);
            this.groupPanel1.DisabledBackColor = System.Drawing.Color.Empty;
            this.groupPanel1.Location = new System.Drawing.Point(616, 518);
            this.groupPanel1.Name = "groupPanel1";
            this.groupPanel1.Size = new System.Drawing.Size(379, 85);
            // 
            // 
            // 
            this.groupPanel1.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.groupPanel1.Style.BackColorGradientAngle = 90;
            this.groupPanel1.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.groupPanel1.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel1.Style.BorderBottomWidth = 1;
            this.groupPanel1.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.groupPanel1.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel1.Style.BorderLeftWidth = 1;
            this.groupPanel1.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel1.Style.BorderRightWidth = 1;
            this.groupPanel1.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel1.Style.BorderTopWidth = 1;
            this.groupPanel1.Style.CornerDiameter = 4;
            this.groupPanel1.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.groupPanel1.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.groupPanel1.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.groupPanel1.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.groupPanel1.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.groupPanel1.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.groupPanel1.TabIndex = 94;
            this.groupPanel1.Text = "镜片料盘拍照验证";
            // 
            // cbUseCheckLenstray2
            // 
            // 
            // 
            // 
            this.cbUseCheckLenstray2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.cbUseCheckLenstray2.Location = new System.Drawing.Point(15, 15);
            this.cbUseCheckLenstray2.Name = "cbUseCheckLenstray2";
            this.cbUseCheckLenstray2.Size = new System.Drawing.Size(100, 23);
            this.cbUseCheckLenstray2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbUseCheckLenstray2.TabIndex = 254;
            this.cbUseCheckLenstray2.Text = "验证盘2";
            this.cbUseCheckLenstray2.CheckedChanged += new System.EventHandler(this.cbUseCheckLenstray2_CheckedChanged);
            // 
            // Bt_FinishLensTrayPhotoMove
            // 
            this.Bt_FinishLensTrayPhotoMove.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.Bt_FinishLensTrayPhotoMove.BackColor = System.Drawing.Color.SkyBlue;
            this.Bt_FinishLensTrayPhotoMove.Checked = true;
            this.Bt_FinishLensTrayPhotoMove.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.Bt_FinishLensTrayPhotoMove.Font = new System.Drawing.Font("宋体", 9F);
            this.Bt_FinishLensTrayPhotoMove.Location = new System.Drawing.Point(276, 13);
            this.Bt_FinishLensTrayPhotoMove.Name = "Bt_FinishLensTrayPhotoMove";
            this.Bt_FinishLensTrayPhotoMove.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(8);
            this.Bt_FinishLensTrayPhotoMove.Size = new System.Drawing.Size(90, 37);
            this.Bt_FinishLensTrayPhotoMove.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.Bt_FinishLensTrayPhotoMove.TabIndex = 253;
            this.Bt_FinishLensTrayPhotoMove.Text = "结束";
            this.Bt_FinishLensTrayPhotoMove.Click += new System.EventHandler(this.Bt_FinishLensTrayPhotoMove_Click);
            // 
            // bt_OneKeyLensTrayPhotoResult
            // 
            this.bt_OneKeyLensTrayPhotoResult.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_OneKeyLensTrayPhotoResult.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_OneKeyLensTrayPhotoResult.Location = new System.Drawing.Point(121, 14);
            this.bt_OneKeyLensTrayPhotoResult.Name = "bt_OneKeyLensTrayPhotoResult";
            this.bt_OneKeyLensTrayPhotoResult.Size = new System.Drawing.Size(132, 30);
            this.bt_OneKeyLensTrayPhotoResult.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_OneKeyLensTrayPhotoResult.TabIndex = 63;
            this.bt_OneKeyLensTrayPhotoResult.Text = "一键拍照获取结果";
            this.bt_OneKeyLensTrayPhotoResult.Click += new System.EventHandler(this.bt_OneKeyLensTrayPhotoResult_Click);
            // 
            // hWd_LensTray
            // 
            this.hWd_LensTray.BackColor = System.Drawing.Color.Transparent;
            this.hWd_LensTray.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWd_LensTray.brush_region = null;
            this.hWd_LensTray.DrawModel = false;
            this.hWd_LensTray.final_region = null;
            this.hWd_LensTray.Image = null;
            this.hWd_LensTray.Location = new System.Drawing.Point(521, 25);
            this.hWd_LensTray.Name = "hWd_LensTray";
            this.hWd_LensTray.Size = new System.Drawing.Size(489, 474);
            this.hWd_LensTray.TabIndex = 238;
            // 
            // hWd_BarryTray
            // 
            this.hWd_BarryTray.BackColor = System.Drawing.Color.Transparent;
            this.hWd_BarryTray.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWd_BarryTray.brush_region = null;
            this.hWd_BarryTray.DrawModel = false;
            this.hWd_BarryTray.final_region = null;
            this.hWd_BarryTray.Image = null;
            this.hWd_BarryTray.Location = new System.Drawing.Point(15, 25);
            this.hWd_BarryTray.Name = "hWd_BarryTray";
            this.hWd_BarryTray.Size = new System.Drawing.Size(489, 474);
            this.hWd_BarryTray.TabIndex = 238;
            // 
            // Form_AutoCheckPhoto
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1023, 646);
            this.Controls.Add(this.hWd_LensTray);
            this.Controls.Add(this.hWd_BarryTray);
            this.Controls.Add(this.Bt_Pause);
            this.Controls.Add(this.groupPanel1);
            this.Controls.Add(this.groupPanel4);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_AutoCheckPhoto";
            this.Text = "吸嘴放料关系标定窗口";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Form_UpDownRelation_Load);
            this.groupPanel4.ResumeLayout(false);
            this.groupPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion


        private DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.DotNetBar.LabelX labelX2;
        private System.Windows.Forms.Timer timer1;
        private DevComponents.DotNetBar.ButtonX bt_OneKeyPhotoResult;
        private DevComponents.DotNetBar.Controls.GroupPanel groupPanel4;
        private DevComponents.DotNetBar.ButtonX Bt_Pause;
        private DevComponents.DotNetBar.ButtonX Bt_FinishOnekeyPhotoMove;
        private DevComponents.DotNetBar.Controls.GroupPanel groupPanel1;
        private DevComponents.DotNetBar.ButtonX Bt_FinishLensTrayPhotoMove;
        private DevComponents.DotNetBar.ButtonX bt_OneKeyLensTrayPhotoResult;
        private ChoiceTech.Halcon.Control.HWindow_Final hWd_BarryTray;
        private ChoiceTech.Halcon.Control.HWindow_Final hWd_LensTray;
        private DevComponents.DotNetBar.Controls.CheckBoxX cbUseCheckLenstray2;
    }
}