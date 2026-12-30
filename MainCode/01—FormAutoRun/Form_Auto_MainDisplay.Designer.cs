
namespace AttachMachine
{
    partial class Form_Auto_MainDisplay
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Auto_MainDisplay));
            this.btnStart = new DevComponents.DotNetBar.ButtonX();
            this.btnPause = new DevComponents.DotNetBar.ButtonX();
            this.lab_CT = new DevComponents.DotNetBar.LabelX();
            this.lab_暂停时间 = new DevComponents.DotNetBar.LabelX();
            this.lab_报警时间 = new DevComponents.DotNetBar.LabelX();
            this.lab_自动运行时间 = new DevComponents.DotNetBar.LabelX();
            this.lab_待机时间 = new DevComponents.DotNetBar.LabelX();
            this.btn_Clear = new DevComponents.DotNetBar.ButtonX();
            this.btnClearOut = new DevComponents.DotNetBar.ButtonX();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.lab_ShellSum = new DevComponents.DotNetBar.LabelX();
            this.lab_ShellTray = new DevComponents.DotNetBar.LabelX();
            this.lab_G2Sum = new DevComponents.DotNetBar.LabelX();
            this.lab_G3Sum = new DevComponents.DotNetBar.LabelX();
            this.lab_G23Tray = new DevComponents.DotNetBar.LabelX();
            this.lab_CapSum = new DevComponents.DotNetBar.LabelX();
            this.lab_CapTray = new DevComponents.DotNetBar.LabelX();
            this.lab_OKSum = new DevComponents.DotNetBar.LabelX();
            this.lab_OKTray = new DevComponents.DotNetBar.LabelX();
            this.lab_NGSum = new DevComponents.DotNetBar.LabelX();
            this.lab_UPH = new DevComponents.DotNetBar.LabelX();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.OKProUnFeed = new MyControl.SiloStatueUseControl();
            this.btnHome = new DevComponents.DotNetBar.ButtonX();
            this.lblHeartbeat = new DevComponents.DotNetBar.LabelItem();
            this.richTextBoxEx1 = new DevComponents.DotNetBar.Controls.RichTextBoxEx();
            this.Bt_ConfirmFeeMat = new DevComponents.DotNetBar.ButtonX();
            this.groupPanel1 = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.dSingleConut = new DevComponents.Editors.DoubleInput();
            this.label1 = new System.Windows.Forms.Label();
            this.group_test = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dSingleConut)).BeginInit();
            this.group_test.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnStart
            // 
            this.btnStart.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnStart.BackColor = System.Drawing.Color.LawnGreen;
            this.btnStart.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.btnStart.Enabled = false;
            this.btnStart.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold);
            this.btnStart.Location = new System.Drawing.Point(29, 20);
            this.btnStart.Name = "btnStart";
            this.btnStart.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btnStart.Size = new System.Drawing.Size(41, 39);
            this.btnStart.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btnStart.SubItemsExpandWidth = 10;
            this.btnStart.SymbolSize = 30F;
            this.btnStart.TabIndex = 162;
            this.btnStart.Text = "启动";
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnPause
            // 
            this.btnPause.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnPause.BackColor = System.Drawing.Color.Red;
            this.btnPause.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.btnPause.Enabled = false;
            this.btnPause.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold);
            this.btnPause.Location = new System.Drawing.Point(29, 75);
            this.btnPause.Name = "btnPause";
            this.btnPause.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btnPause.Size = new System.Drawing.Size(118, 50);
            this.btnPause.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btnPause.SubItemsExpandWidth = 10;
            this.btnPause.SymbolSize = 30F;
            this.btnPause.TabIndex = 163;
            this.btnPause.Text = "停止";
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            // 
            // lab_CT
            // 
            this.lab_CT.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.lab_CT.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab_CT.Font = new System.Drawing.Font("宋体", 8F);
            this.lab_CT.ForeColor = System.Drawing.Color.Black;
            this.lab_CT.Location = new System.Drawing.Point(18, 207);
            this.lab_CT.Name = "lab_CT";
            this.lab_CT.Size = new System.Drawing.Size(162, 46);
            this.lab_CT.TabIndex = 196;
            this.lab_CT.Text = "CT(秒)\r\n\r\n？";
            this.lab_CT.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // lab_暂停时间
            // 
            this.lab_暂停时间.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.lab_暂停时间.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab_暂停时间.Font = new System.Drawing.Font("宋体", 8F);
            this.lab_暂停时间.ForeColor = System.Drawing.Color.Black;
            this.lab_暂停时间.Location = new System.Drawing.Point(706, 207);
            this.lab_暂停时间.Name = "lab_暂停时间";
            this.lab_暂停时间.Size = new System.Drawing.Size(162, 46);
            this.lab_暂停时间.TabIndex = 239;
            this.lab_暂停时间.Text = "暂停时间\r\n\r\n？";
            this.lab_暂停时间.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // lab_报警时间
            // 
            this.lab_报警时间.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.lab_报警时间.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab_报警时间.Font = new System.Drawing.Font("宋体", 8F);
            this.lab_报警时间.ForeColor = System.Drawing.Color.Black;
            this.lab_报警时间.Location = new System.Drawing.Point(18, 263);
            this.lab_报警时间.Name = "lab_报警时间";
            this.lab_报警时间.Size = new System.Drawing.Size(162, 46);
            this.lab_报警时间.TabIndex = 240;
            this.lab_报警时间.Text = "报警时间\r\n\r\n？";
            this.lab_报警时间.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // lab_自动运行时间
            // 
            this.lab_自动运行时间.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.lab_自动运行时间.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab_自动运行时间.Font = new System.Drawing.Font("宋体", 8F);
            this.lab_自动运行时间.ForeColor = System.Drawing.Color.Black;
            this.lab_自动运行时间.Location = new System.Drawing.Point(362, 207);
            this.lab_自动运行时间.Name = "lab_自动运行时间";
            this.lab_自动运行时间.Size = new System.Drawing.Size(162, 46);
            this.lab_自动运行时间.TabIndex = 242;
            this.lab_自动运行时间.Text = "自动运行时间\r\n\r\n？";
            this.lab_自动运行时间.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // lab_待机时间
            // 
            this.lab_待机时间.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.lab_待机时间.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab_待机时间.Font = new System.Drawing.Font("宋体", 8F);
            this.lab_待机时间.ForeColor = System.Drawing.Color.Black;
            this.lab_待机时间.Location = new System.Drawing.Point(534, 207);
            this.lab_待机时间.Name = "lab_待机时间";
            this.lab_待机时间.Size = new System.Drawing.Size(162, 46);
            this.lab_待机时间.TabIndex = 241;
            this.lab_待机时间.Text = "待机时间\r\n\r\n？";
            this.lab_待机时间.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // btn_Clear
            // 
            this.btn_Clear.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_Clear.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.btn_Clear.Location = new System.Drawing.Point(784, 272);
            this.btn_Clear.Name = "btn_Clear";
            this.btn_Clear.Size = new System.Drawing.Size(92, 49);
            this.btn_Clear.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_Clear.TabIndex = 250;
            this.btn_Clear.Text = "清除生产数据";
            this.btn_Clear.Click += new System.EventHandler(this.btn_Clear生产数据_Click);
            // 
            // btnClearOut
            // 
            this.btnClearOut.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnClearOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.btnClearOut.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.btnClearOut.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold);
            this.btnClearOut.Location = new System.Drawing.Point(937, 272);
            this.btnClearOut.Name = "btnClearOut";
            this.btnClearOut.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btnClearOut.Size = new System.Drawing.Size(130, 49);
            this.btnClearOut.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btnClearOut.TabIndex = 251;
            this.btnClearOut.Text = "清料";
            this.btnClearOut.Click += new System.EventHandler(this.btnClearOut_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.BackColor = System.Drawing.Color.Silver;
            this.groupBox4.Controls.Add(this.lab_ShellSum);
            this.groupBox4.Controls.Add(this.lab_ShellTray);
            this.groupBox4.Controls.Add(this.lab_G2Sum);
            this.groupBox4.Controls.Add(this.lab_G3Sum);
            this.groupBox4.Controls.Add(this.lab_G23Tray);
            this.groupBox4.Controls.Add(this.lab_CapSum);
            this.groupBox4.Controls.Add(this.lab_CapTray);
            this.groupBox4.Controls.Add(this.lab_OKSum);
            this.groupBox4.Controls.Add(this.lab_OKTray);
            this.groupBox4.Controls.Add(this.lab_NGSum);
            this.groupBox4.Controls.Add(this.btn_Clear);
            this.groupBox4.Controls.Add(this.lab_UPH);
            this.groupBox4.Controls.Add(this.lab_CT);
            this.groupBox4.Controls.Add(this.lab_待机时间);
            this.groupBox4.Controls.Add(this.lab_自动运行时间);
            this.groupBox4.Controls.Add(this.lab_报警时间);
            this.groupBox4.Controls.Add(this.lab_暂停时间);
            this.groupBox4.ForeColor = System.Drawing.Color.Black;
            this.groupBox4.Location = new System.Drawing.Point(8, 9);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(893, 334);
            this.groupBox4.TabIndex = 273;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "生产统计";
            // 
            // lab_ShellSum
            // 
            this.lab_ShellSum.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.lab_ShellSum.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab_ShellSum.Font = new System.Drawing.Font("宋体", 8.5F);
            this.lab_ShellSum.ForeColor = System.Drawing.Color.Black;
            this.lab_ShellSum.Location = new System.Drawing.Point(18, 28);
            this.lab_ShellSum.Name = "lab_ShellSum";
            this.lab_ShellSum.Size = new System.Drawing.Size(162, 46);
            this.lab_ShellSum.TabIndex = 251;
            this.lab_ShellSum.Text = "外壳计数\r\n\r\n0";
            this.lab_ShellSum.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // lab_ShellTray
            // 
            this.lab_ShellTray.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.lab_ShellTray.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab_ShellTray.Font = new System.Drawing.Font("宋体", 8.5F);
            this.lab_ShellTray.ForeColor = System.Drawing.Color.Black;
            this.lab_ShellTray.Location = new System.Drawing.Point(18, 78);
            this.lab_ShellTray.Name = "lab_ShellTray";
            this.lab_ShellTray.Size = new System.Drawing.Size(162, 46);
            this.lab_ShellTray.TabIndex = 252;
            this.lab_ShellTray.Text = "外壳盘数\r\n\r\n0";
            this.lab_ShellTray.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // lab_G2Sum
            // 
            this.lab_G2Sum.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.lab_G2Sum.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab_G2Sum.Font = new System.Drawing.Font("宋体", 8.5F);
            this.lab_G2Sum.ForeColor = System.Drawing.Color.Black;
            this.lab_G2Sum.Location = new System.Drawing.Point(186, 28);
            this.lab_G2Sum.Name = "lab_G2Sum";
            this.lab_G2Sum.Size = new System.Drawing.Size(162, 46);
            this.lab_G2Sum.TabIndex = 253;
            this.lab_G2Sum.Text = "G2计数\r\n\r\n0";
            this.lab_G2Sum.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // lab_G3Sum
            // 
            this.lab_G3Sum.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.lab_G3Sum.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab_G3Sum.Font = new System.Drawing.Font("宋体", 8.5F);
            this.lab_G3Sum.ForeColor = System.Drawing.Color.Black;
            this.lab_G3Sum.Location = new System.Drawing.Point(354, 28);
            this.lab_G3Sum.Name = "lab_G3Sum";
            this.lab_G3Sum.Size = new System.Drawing.Size(162, 46);
            this.lab_G3Sum.TabIndex = 254;
            this.lab_G3Sum.Text = "G3计数\r\n\r\n0";
            this.lab_G3Sum.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // lab_G23Tray
            // 
            this.lab_G23Tray.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.lab_G23Tray.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab_G23Tray.Font = new System.Drawing.Font("宋体", 8.5F);
            this.lab_G23Tray.ForeColor = System.Drawing.Color.Black;
            this.lab_G23Tray.Location = new System.Drawing.Point(281, 78);
            this.lab_G23Tray.Name = "lab_G23Tray";
            this.lab_G23Tray.Size = new System.Drawing.Size(162, 46);
            this.lab_G23Tray.TabIndex = 255;
            this.lab_G23Tray.Text = "G2G3盘数(共用)\r\n\r\n0";
            this.lab_G23Tray.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // lab_CapSum
            // 
            this.lab_CapSum.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.lab_CapSum.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab_CapSum.Font = new System.Drawing.Font("宋体", 8.5F);
            this.lab_CapSum.ForeColor = System.Drawing.Color.Black;
            this.lab_CapSum.Location = new System.Drawing.Point(714, 28);
            this.lab_CapSum.Name = "lab_CapSum";
            this.lab_CapSum.Size = new System.Drawing.Size(162, 46);
            this.lab_CapSum.TabIndex = 256;
            this.lab_CapSum.Text = "底盖计数\r\n\r\n0";
            this.lab_CapSum.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // lab_CapTray
            // 
            this.lab_CapTray.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.lab_CapTray.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab_CapTray.Font = new System.Drawing.Font("宋体", 8.5F);
            this.lab_CapTray.ForeColor = System.Drawing.Color.Black;
            this.lab_CapTray.Location = new System.Drawing.Point(714, 78);
            this.lab_CapTray.Name = "lab_CapTray";
            this.lab_CapTray.Size = new System.Drawing.Size(162, 46);
            this.lab_CapTray.TabIndex = 257;
            this.lab_CapTray.Text = "底盖盘数\r\n\r\n0";
            this.lab_CapTray.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // lab_OKSum
            // 
            this.lab_OKSum.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.lab_OKSum.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab_OKSum.Font = new System.Drawing.Font("宋体", 8.5F);
            this.lab_OKSum.ForeColor = System.Drawing.Color.Black;
            this.lab_OKSum.Location = new System.Drawing.Point(544, 28);
            this.lab_OKSum.Name = "lab_OKSum";
            this.lab_OKSum.Size = new System.Drawing.Size(162, 46);
            this.lab_OKSum.TabIndex = 258;
            this.lab_OKSum.Text = "OK成品计数\r\n\r\n0";
            this.lab_OKSum.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // lab_OKTray
            // 
            this.lab_OKTray.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.lab_OKTray.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab_OKTray.Font = new System.Drawing.Font("宋体", 8.5F);
            this.lab_OKTray.ForeColor = System.Drawing.Color.Black;
            this.lab_OKTray.Location = new System.Drawing.Point(544, 78);
            this.lab_OKTray.Name = "lab_OKTray";
            this.lab_OKTray.Size = new System.Drawing.Size(162, 46);
            this.lab_OKTray.TabIndex = 259;
            this.lab_OKTray.Text = "OK盘数\r\n\r\n0";
            this.lab_OKTray.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // lab_NGSum
            // 
            this.lab_NGSum.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.lab_NGSum.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab_NGSum.Font = new System.Drawing.Font("宋体", 8.5F);
            this.lab_NGSum.ForeColor = System.Drawing.Color.Black;
            this.lab_NGSum.Location = new System.Drawing.Point(624, 148);
            this.lab_NGSum.Name = "lab_NGSum";
            this.lab_NGSum.Size = new System.Drawing.Size(162, 46);
            this.lab_NGSum.TabIndex = 260;
            this.lab_NGSum.Text = "NG成品计数\r\n\r\n0";
            this.lab_NGSum.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // lab_UPH
            // 
            this.lab_UPH.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.lab_UPH.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab_UPH.Font = new System.Drawing.Font("宋体", 8F);
            this.lab_UPH.ForeColor = System.Drawing.Color.Black;
            this.lab_UPH.Location = new System.Drawing.Point(190, 207);
            this.lab_UPH.Name = "lab_UPH";
            this.lab_UPH.Size = new System.Drawing.Size(162, 46);
            this.lab_UPH.TabIndex = 196;
            this.lab_UPH.Text = "UPH\r\n\r\n？";
            this.lab_UPH.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.Silver;
            this.groupBox3.Controls.Add(this.groupBox5);
            this.groupBox3.Controls.Add(this.btnPause);
            this.groupBox3.Controls.Add(this.btnStart);
            this.groupBox3.Controls.Add(this.btnHome);
            this.groupBox3.ForeColor = System.Drawing.Color.Black;
            this.groupBox3.Location = new System.Drawing.Point(908, 421);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(376, 182);
            this.groupBox3.TabIndex = 273;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "操作区";
            this.groupBox3.Visible = false;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.OKProUnFeed);
            this.groupBox5.Location = new System.Drawing.Point(80, 14);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(71, 30);
            this.groupBox5.TabIndex = 335;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "箱体层数";
            this.groupBox5.Visible = false;
            // 
            // OKProUnFeed
            // 
            this.OKProUnFeed.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.OKProUnFeed.Location = new System.Drawing.Point(17, 13);
            this.OKProUnFeed.Name = "OKProUnFeed";
            this.OKProUnFeed.Size = new System.Drawing.Size(75, 213);
            this.OKProUnFeed.TabIndex = 284;
            // 
            // btnHome
            // 
            this.btnHome.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnHome.BackColor = System.Drawing.Color.Bisque;
            this.btnHome.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.btnHome.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold);
            this.btnHome.Location = new System.Drawing.Point(29, 131);
            this.btnHome.Name = "btnHome";
            this.btnHome.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btnHome.Size = new System.Drawing.Size(118, 50);
            this.btnHome.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btnHome.SubItemsExpandWidth = 10;
            this.btnHome.SymbolSize = 30F;
            this.btnHome.TabIndex = 162;
            this.btnHome.Text = "回原";
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // lblHeartbeat
            // 
            this.lblHeartbeat.Name = "lblHeartbeat";
            this.lblHeartbeat.Text = "AA设备连接状态";
            // 
            // richTextBoxEx1
            // 
            // 
            // 
            // 
            this.richTextBoxEx1.BackgroundStyle.Class = "RichTextBoxBorder";
            this.richTextBoxEx1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.richTextBoxEx1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBoxEx1.Location = new System.Drawing.Point(4, 3);
            this.richTextBoxEx1.Name = "richTextBoxEx1";
            this.richTextBoxEx1.Rtf = resources.GetString("richTextBoxEx1.Rtf");
            this.richTextBoxEx1.Size = new System.Drawing.Size(869, 213);
            this.richTextBoxEx1.TabIndex = 325;
            // 
            // Bt_ConfirmFeeMat
            // 
            this.Bt_ConfirmFeeMat.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.Bt_ConfirmFeeMat.BackColor = System.Drawing.Color.LawnGreen;
            this.Bt_ConfirmFeeMat.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.Bt_ConfirmFeeMat.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold);
            this.Bt_ConfirmFeeMat.Location = new System.Drawing.Point(18, 49);
            this.Bt_ConfirmFeeMat.Name = "Bt_ConfirmFeeMat";
            this.Bt_ConfirmFeeMat.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.Bt_ConfirmFeeMat.Size = new System.Drawing.Size(320, 86);
            this.Bt_ConfirmFeeMat.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.Bt_ConfirmFeeMat.SubItemsExpandWidth = 10;
            this.Bt_ConfirmFeeMat.SymbolSize = 30F;
            this.Bt_ConfirmFeeMat.TabIndex = 328;
            this.Bt_ConfirmFeeMat.Text = "单个物料上料完成(调试)";
            this.Bt_ConfirmFeeMat.Click += new System.EventHandler(this.Bt_ConfirmFeeMat_Click);
            // 
            // groupPanel1
            // 
            this.groupPanel1.BackColor = System.Drawing.Color.White;
            this.groupPanel1.CanvasColor = System.Drawing.SystemColors.Control;
            this.groupPanel1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.groupPanel1.Controls.Add(this.richTextBoxEx1);
            this.groupPanel1.DisabledBackColor = System.Drawing.Color.Empty;
            this.groupPanel1.Location = new System.Drawing.Point(8, 349);
            this.groupPanel1.Name = "groupPanel1";
            this.groupPanel1.Size = new System.Drawing.Size(893, 255);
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
            this.groupPanel1.TabIndex = 329;
            this.groupPanel1.Text = "通讯日志";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 500;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // dSingleConut
            // 
            // 
            // 
            // 
            this.dSingleConut.BackgroundStyle.Class = "DateTimeInputBackground";
            this.dSingleConut.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.dSingleConut.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.dSingleConut.Font = new System.Drawing.Font("宋体", 12F);
            this.dSingleConut.Increment = 1D;
            this.dSingleConut.Location = new System.Drawing.Point(208, 5);
            this.dSingleConut.MaxValue = 10D;
            this.dSingleConut.MinValue = 0D;
            this.dSingleConut.Name = "dSingleConut";
            this.dSingleConut.ShowUpDown = true;
            this.dSingleConut.Size = new System.Drawing.Size(119, 30);
            this.dSingleConut.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(188, 15);
            this.label1.TabIndex = 330;
            this.label1.Text = "上料转盘穴位(首次无效)：";
            // 
            // group_test
            // 
            this.group_test.BackColor = System.Drawing.Color.White;
            this.group_test.CanvasColor = System.Drawing.SystemColors.Control;
            this.group_test.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.group_test.Controls.Add(this.label1);
            this.group_test.Controls.Add(this.Bt_ConfirmFeeMat);
            this.group_test.Controls.Add(this.dSingleConut);
            this.group_test.DisabledBackColor = System.Drawing.Color.Empty;
            this.group_test.Location = new System.Drawing.Point(907, 12);
            this.group_test.Name = "group_test";
            this.group_test.Size = new System.Drawing.Size(348, 164);
            // 
            // 
            // 
            this.group_test.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.group_test.Style.BackColorGradientAngle = 90;
            this.group_test.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.group_test.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.group_test.Style.BorderBottomWidth = 1;
            this.group_test.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.group_test.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.group_test.Style.BorderLeftWidth = 1;
            this.group_test.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.group_test.Style.BorderRightWidth = 1;
            this.group_test.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.group_test.Style.BorderTopWidth = 1;
            this.group_test.Style.CornerDiameter = 4;
            this.group_test.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.group_test.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.group_test.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.group_test.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.group_test.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.group_test.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.group_test.TabIndex = 331;
            // 
            // Form_Auto_MainDisplay
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.LightSteelBlue;
            this.ClientSize = new System.Drawing.Size(1316, 616);
            this.Controls.Add(this.group_test);
            this.Controls.Add(this.groupPanel1);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.btnClearOut);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_Auto_MainDisplay";
            this.Text = "Form_AutoRun";
            this.Load += new System.EventHandler(this.Form_AutoRun_Load);
            this.groupBox4.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dSingleConut)).EndInit();
            this.group_test.ResumeLayout(false);
            this.group_test.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private DevComponents.DotNetBar.ButtonX btnStart;
        private DevComponents.DotNetBar.ButtonX btnPause;
        private DevComponents.DotNetBar.LabelX lab_CT;
        private DevComponents.DotNetBar.LabelX lab_暂停时间;
        private DevComponents.DotNetBar.LabelX lab_报警时间;
        private DevComponents.DotNetBar.LabelX lab_自动运行时间;
        private DevComponents.DotNetBar.LabelX lab_待机时间;
        //private DevComponents.DotNetBar.LabelX lab_MatSum;   //【2026-12-29 注释：旧生产统计框】
        //private DevComponents.DotNetBar.LabelX lab_BoxSum;   //【2026-12-29 注释：旧生产统计框】
        private DevComponents.DotNetBar.ButtonX btn_Clear;
        private DevComponents.DotNetBar.ButtonX btnClearOut;   //===== 2026-12-29 新增：清料按钮 =====
        private System.Windows.Forms.GroupBox groupBox4;
        private DevComponents.DotNetBar.ButtonX btnHome;
        private System.Windows.Forms.GroupBox groupBox3;
        private DevComponents.DotNetBar.LabelX lab_UPH;
        //===== 2026-12-29 新增：生产统计新标签字段 =====
        private DevComponents.DotNetBar.LabelX lab_ShellSum;
        private DevComponents.DotNetBar.LabelX lab_ShellTray;
        private DevComponents.DotNetBar.LabelX lab_G2Sum;
        private DevComponents.DotNetBar.LabelX lab_G3Sum;
        private DevComponents.DotNetBar.LabelX lab_G23Tray;
        private DevComponents.DotNetBar.LabelX lab_CapSum;
        private DevComponents.DotNetBar.LabelX lab_CapTray;
        private DevComponents.DotNetBar.LabelX lab_OKSum;
        private DevComponents.DotNetBar.LabelX lab_OKTray;
        private DevComponents.DotNetBar.LabelX lab_NGSum;
        private DevComponents.DotNetBar.LabelItem lblHeartbeat;
        //private DevComponents.DotNetBar.LabelX lab_DownThrowCount;   //【2026-12-29 注释：旧生产统计框】
        //private DevComponents.DotNetBar.LabelX lab_UpThrowCount;   //【2026-12-29 注释：旧生产统计框】
        //private DevComponents.DotNetBar.LabelX lab_BaffleSum;   //【2026-12-29 注释：旧生产统计框】
        public  DevComponents.DotNetBar.Controls.RichTextBoxEx richTextBoxEx1;
        private DevComponents.DotNetBar.ButtonX Bt_ConfirmFeeMat;
        private DevComponents.DotNetBar.Controls.GroupPanel groupPanel1;
        private System.Windows.Forms.GroupBox groupBox5;
        private MyControl.SiloStatueUseControl OKProUnFeed;
        private System.Windows.Forms.Timer timer1;
        private DevComponents.Editors.DoubleInput dSingleConut;
        private System.Windows.Forms.Label label1;
        private DevComponents.DotNetBar.Controls.GroupPanel group_test;
    }
}