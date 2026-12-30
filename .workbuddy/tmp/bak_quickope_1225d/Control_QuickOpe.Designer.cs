﻿namespace AttachMachine
{
    partial class Control_QuickOpe
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        //===== 2026-12-25 修改：卡片/标题/说明/按钮/Tray下拉/穴位数字框全部在 InitializeComponent 里静态建好，
        //      运行时不再用代码生成控件（每张卡片 = Panel + lblT + lblD + btn [+ cmbTray + lblTrayCell + numTray]）=====
        private DevComponents.DotNetBar.TabControl tabControl_Quick;
        private DevComponents.DotNetBar.TabControlPanel tabPage_QuickLeft;
        private DevComponents.DotNetBar.TabItem tabItem_QuickLeft;
        private DevComponents.DotNetBar.TabControlPanel tabPage_QuickRight;
        private DevComponents.DotNetBar.TabItem tabItem_QuickRight;
        private System.Windows.Forms.Label lblGroupPhotoLeft;
        private System.Windows.Forms.Label lblGroupWaitLeft;
        private System.Windows.Forms.Label lblStatusLeft;
        private System.Windows.Forms.Label lblGroupPhotoRight;
        private System.Windows.Forms.Label lblGroupWaitRight;
        private System.Windows.Forms.Label lblStatusRight;
        private System.Windows.Forms.Panel pLPhoto1;
        private System.Windows.Forms.Label lblLPhoto1T;
        private System.Windows.Forms.Label lblLPhoto1D;
        private System.Windows.Forms.Button btnLPhoto1;
        private System.Windows.Forms.Panel pLPhoto2;
        private System.Windows.Forms.Label lblLPhoto2T;
        private System.Windows.Forms.Label lblLPhoto2D;
        private System.Windows.Forms.Button btnLPhoto2;
        private System.Windows.Forms.Panel pLPhoto3;
        private System.Windows.Forms.Label lblLPhoto3T;
        private System.Windows.Forms.Label lblLPhoto3D;
        private System.Windows.Forms.Button btnLPhoto3;
        private System.Windows.Forms.Panel pLTrayPhoto;
        private System.Windows.Forms.Label lblLTrayPhotoT;
        private System.Windows.Forms.Label lblLTrayPhotoD;
        private System.Windows.Forms.Button btnLTrayPhoto;
        private System.Windows.Forms.ComboBox cmbLTray;
        private System.Windows.Forms.NumericUpDown numLTray;
        private System.Windows.Forms.Label lblLTrayCell;
        private System.Windows.Forms.Panel pLWait1;
        private System.Windows.Forms.Label lblLWait1T;
        private System.Windows.Forms.Label lblLWait1D;
        private System.Windows.Forms.Button btnLWait1;
        private System.Windows.Forms.Panel pLWait2;
        private System.Windows.Forms.Label lblLWait2T;
        private System.Windows.Forms.Label lblLWait2D;
        private System.Windows.Forms.Button btnLWait2;
        private System.Windows.Forms.Panel pLWait3;
        private System.Windows.Forms.Label lblLWait3T;
        private System.Windows.Forms.Label lblLWait3D;
        private System.Windows.Forms.Button btnLWait3;
        private System.Windows.Forms.Panel pLWait4;
        private System.Windows.Forms.Label lblLWait4T;
        private System.Windows.Forms.Label lblLWait4D;
        private System.Windows.Forms.Button btnLWait4;
        private System.Windows.Forms.Panel pLWait5;
        private System.Windows.Forms.Label lblLWait5T;
        private System.Windows.Forms.Label lblLWait5D;
        private System.Windows.Forms.Button btnLWait5;
        private System.Windows.Forms.Panel pLWait6;
        private System.Windows.Forms.Label lblLWait6T;
        private System.Windows.Forms.Label lblLWait6D;
        private System.Windows.Forms.Button btnLWait6;
        private System.Windows.Forms.Panel pRPhoto1;
        private System.Windows.Forms.Label lblRPhoto1T;
        private System.Windows.Forms.Label lblRPhoto1D;
        private System.Windows.Forms.Button btnRPhoto1;
        private System.Windows.Forms.Panel pRPhoto2;
        private System.Windows.Forms.Label lblRPhoto2T;
        private System.Windows.Forms.Label lblRPhoto2D;
        private System.Windows.Forms.Button btnRPhoto2;
        private System.Windows.Forms.Panel pRPhoto3;
        private System.Windows.Forms.Label lblRPhoto3T;
        private System.Windows.Forms.Label lblRPhoto3D;
        private System.Windows.Forms.Button btnRPhoto3;
        private System.Windows.Forms.Panel pRTrayPhoto;
        private System.Windows.Forms.Label lblRTrayPhotoT;
        private System.Windows.Forms.Label lblRTrayPhotoD;
        private System.Windows.Forms.Button btnRTrayPhoto;
        private System.Windows.Forms.ComboBox cmbRTray;
        private System.Windows.Forms.NumericUpDown numRTray;
        private System.Windows.Forms.Label lblRTrayCell;
        private System.Windows.Forms.Panel pRWait1;
        private System.Windows.Forms.Label lblRWait1T;
        private System.Windows.Forms.Label lblRWait1D;
        private System.Windows.Forms.Button btnRWait1;
        private System.Windows.Forms.Panel pRWait2;
        private System.Windows.Forms.Label lblRWait2T;
        private System.Windows.Forms.Label lblRWait2D;
        private System.Windows.Forms.Button btnRWait2;
        private System.Windows.Forms.Panel pRWait3;
        private System.Windows.Forms.Label lblRWait3T;
        private System.Windows.Forms.Label lblRWait3D;
        private System.Windows.Forms.Button btnRWait3;
        private System.Windows.Forms.Panel pRWait4;
        private System.Windows.Forms.Label lblRWait4T;
        private System.Windows.Forms.Label lblRWait4D;
        private System.Windows.Forms.Button btnRWait4;
        private System.Windows.Forms.Panel pRWait5;
        private System.Windows.Forms.Label lblRWait5T;
        private System.Windows.Forms.Label lblRWait5D;
        private System.Windows.Forms.Button btnRWait5;
        private System.Windows.Forms.Panel pRWait6;
        private System.Windows.Forms.Label lblRWait6T;
        private System.Windows.Forms.Label lblRWait6D;
        private System.Windows.Forms.Button btnRWait6;
        private System.Windows.Forms.Panel pRWait7;
        private System.Windows.Forms.Label lblRWait7T;
        private System.Windows.Forms.Label lblRWait7D;
        private System.Windows.Forms.Button btnRWait7;
        private System.Windows.Forms.FlowLayoutPanel flowPhotoLeft;
        private System.Windows.Forms.FlowLayoutPanel flowWaitLeft;
        private System.Windows.Forms.FlowLayoutPanel flowPhotoRight;
        private System.Windows.Forms.FlowLayoutPanel flowWaitRight;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tabControl_Quick = new DevComponents.DotNetBar.TabControl();
            this.tabPage_QuickLeft = new DevComponents.DotNetBar.TabControlPanel();
            this.lblGroupPhotoLeft = new System.Windows.Forms.Label();
            this.flowPhotoLeft = new System.Windows.Forms.FlowLayoutPanel();
            this.pLPhoto1 = new System.Windows.Forms.Panel();
            this.lblLPhoto1T = new System.Windows.Forms.Label();
            this.lblLPhoto1D = new System.Windows.Forms.Label();
            this.btnLPhoto1 = new System.Windows.Forms.Button();
            this.pLPhoto2 = new System.Windows.Forms.Panel();
            this.lblLPhoto2T = new System.Windows.Forms.Label();
            this.lblLPhoto2D = new System.Windows.Forms.Label();
            this.btnLPhoto2 = new System.Windows.Forms.Button();
            this.pLPhoto3 = new System.Windows.Forms.Panel();
            this.lblLPhoto3T = new System.Windows.Forms.Label();
            this.lblLPhoto3D = new System.Windows.Forms.Label();
            this.btnLPhoto3 = new System.Windows.Forms.Button();
            this.pLTrayPhoto = new System.Windows.Forms.Panel();
            this.lblLTrayPhotoT = new System.Windows.Forms.Label();
            this.lblLTrayPhotoD = new System.Windows.Forms.Label();
            this.cmbLTray = new System.Windows.Forms.ComboBox();
            this.lblLTrayCell = new System.Windows.Forms.Label();
            this.numLTray = new System.Windows.Forms.NumericUpDown();
            this.btnLTrayPhoto = new System.Windows.Forms.Button();
            this.lblGroupWaitLeft = new System.Windows.Forms.Label();
            this.flowWaitLeft = new System.Windows.Forms.FlowLayoutPanel();
            this.pLWait1 = new System.Windows.Forms.Panel();
            this.lblLWait1T = new System.Windows.Forms.Label();
            this.lblLWait1D = new System.Windows.Forms.Label();
            this.btnLWait1 = new System.Windows.Forms.Button();
            this.pLWait2 = new System.Windows.Forms.Panel();
            this.lblLWait2T = new System.Windows.Forms.Label();
            this.lblLWait2D = new System.Windows.Forms.Label();
            this.btnLWait2 = new System.Windows.Forms.Button();
            this.pLWait3 = new System.Windows.Forms.Panel();
            this.lblLWait3T = new System.Windows.Forms.Label();
            this.lblLWait3D = new System.Windows.Forms.Label();
            this.btnLWait3 = new System.Windows.Forms.Button();
            this.pLWait4 = new System.Windows.Forms.Panel();
            this.lblLWait4T = new System.Windows.Forms.Label();
            this.lblLWait4D = new System.Windows.Forms.Label();
            this.btnLWait4 = new System.Windows.Forms.Button();
            this.pLWait5 = new System.Windows.Forms.Panel();
            this.lblLWait5T = new System.Windows.Forms.Label();
            this.lblLWait5D = new System.Windows.Forms.Label();
            this.btnLWait5 = new System.Windows.Forms.Button();
            this.pLWait6 = new System.Windows.Forms.Panel();
            this.lblLWait6T = new System.Windows.Forms.Label();
            this.lblLWait6D = new System.Windows.Forms.Label();
            this.btnLWait6 = new System.Windows.Forms.Button();
            this.lblStatusLeft = new System.Windows.Forms.Label();
            this.tabItem_QuickLeft = new DevComponents.DotNetBar.TabItem(this.components);
            this.tabPage_QuickRight = new DevComponents.DotNetBar.TabControlPanel();
            this.lblGroupPhotoRight = new System.Windows.Forms.Label();
            this.flowPhotoRight = new System.Windows.Forms.FlowLayoutPanel();
            this.pRPhoto1 = new System.Windows.Forms.Panel();
            this.lblRPhoto1T = new System.Windows.Forms.Label();
            this.lblRPhoto1D = new System.Windows.Forms.Label();
            this.btnRPhoto1 = new System.Windows.Forms.Button();
            this.pRPhoto2 = new System.Windows.Forms.Panel();
            this.lblRPhoto2T = new System.Windows.Forms.Label();
            this.lblRPhoto2D = new System.Windows.Forms.Label();
            this.btnRPhoto2 = new System.Windows.Forms.Button();
            this.pRPhoto3 = new System.Windows.Forms.Panel();
            this.lblRPhoto3T = new System.Windows.Forms.Label();
            this.lblRPhoto3D = new System.Windows.Forms.Label();
            this.btnRPhoto3 = new System.Windows.Forms.Button();
            this.pRTrayPhoto = new System.Windows.Forms.Panel();
            this.lblRTrayPhotoT = new System.Windows.Forms.Label();
            this.lblRTrayPhotoD = new System.Windows.Forms.Label();
            this.cmbRTray = new System.Windows.Forms.ComboBox();
            this.lblRTrayCell = new System.Windows.Forms.Label();
            this.numRTray = new System.Windows.Forms.NumericUpDown();
            this.btnRTrayPhoto = new System.Windows.Forms.Button();
            this.lblGroupWaitRight = new System.Windows.Forms.Label();
            this.flowWaitRight = new System.Windows.Forms.FlowLayoutPanel();
            this.pRWait1 = new System.Windows.Forms.Panel();
            this.lblRWait1T = new System.Windows.Forms.Label();
            this.lblRWait1D = new System.Windows.Forms.Label();
            this.btnRWait1 = new System.Windows.Forms.Button();
            this.pRWait2 = new System.Windows.Forms.Panel();
            this.lblRWait2T = new System.Windows.Forms.Label();
            this.lblRWait2D = new System.Windows.Forms.Label();
            this.btnRWait2 = new System.Windows.Forms.Button();
            this.pRWait3 = new System.Windows.Forms.Panel();
            this.lblRWait3T = new System.Windows.Forms.Label();
            this.lblRWait3D = new System.Windows.Forms.Label();
            this.btnRWait3 = new System.Windows.Forms.Button();
            this.pRWait4 = new System.Windows.Forms.Panel();
            this.lblRWait4T = new System.Windows.Forms.Label();
            this.lblRWait4D = new System.Windows.Forms.Label();
            this.btnRWait4 = new System.Windows.Forms.Button();
            this.pRWait5 = new System.Windows.Forms.Panel();
            this.lblRWait5T = new System.Windows.Forms.Label();
            this.lblRWait5D = new System.Windows.Forms.Label();
            this.btnRWait5 = new System.Windows.Forms.Button();
            this.pRWait6 = new System.Windows.Forms.Panel();
            this.lblRWait6T = new System.Windows.Forms.Label();
            this.lblRWait6D = new System.Windows.Forms.Label();
            this.btnRWait6 = new System.Windows.Forms.Button();
            this.pRWait7 = new System.Windows.Forms.Panel();
            this.lblRWait7T = new System.Windows.Forms.Label();
            this.lblRWait7D = new System.Windows.Forms.Label();
            this.btnRWait7 = new System.Windows.Forms.Button();
            this.lblStatusRight = new System.Windows.Forms.Label();
            this.tabItem_QuickRight = new DevComponents.DotNetBar.TabItem(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.tabControl_Quick)).BeginInit();
            this.tabControl_Quick.SuspendLayout();
            this.tabPage_QuickLeft.SuspendLayout();
            this.flowPhotoLeft.SuspendLayout();
            this.pLPhoto1.SuspendLayout();
            this.pLPhoto2.SuspendLayout();
            this.pLPhoto3.SuspendLayout();
            this.pLTrayPhoto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLTray)).BeginInit();
            this.flowWaitLeft.SuspendLayout();
            this.pLWait1.SuspendLayout();
            this.pLWait2.SuspendLayout();
            this.pLWait3.SuspendLayout();
            this.pLWait4.SuspendLayout();
            this.pLWait5.SuspendLayout();
            this.pLWait6.SuspendLayout();
            this.tabPage_QuickRight.SuspendLayout();
            this.flowPhotoRight.SuspendLayout();
            this.pRPhoto1.SuspendLayout();
            this.pRPhoto2.SuspendLayout();
            this.pRPhoto3.SuspendLayout();
            this.pRTrayPhoto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRTray)).BeginInit();
            this.flowWaitRight.SuspendLayout();
            this.pRWait1.SuspendLayout();
            this.pRWait2.SuspendLayout();
            this.pRWait3.SuspendLayout();
            this.pRWait4.SuspendLayout();
            this.pRWait5.SuspendLayout();
            this.pRWait6.SuspendLayout();
            this.pRWait7.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl_Quick
            // 
            this.tabControl_Quick.BackColor = System.Drawing.Color.White;
            this.tabControl_Quick.CanReorderTabs = false;
            this.tabControl_Quick.Controls.Add(this.tabPage_QuickLeft);
            this.tabControl_Quick.Controls.Add(this.tabPage_QuickRight);
            this.tabControl_Quick.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl_Quick.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.tabControl_Quick.Location = new System.Drawing.Point(0, 0);
            this.tabControl_Quick.Name = "tabControl_Quick";
            this.tabControl_Quick.SelectedTabFont = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold);
            this.tabControl_Quick.SelectedTabIndex = 0;
            this.tabControl_Quick.Size = new System.Drawing.Size(1753, 698);
            this.tabControl_Quick.TabIndex = 0;
            this.tabControl_Quick.TabLayoutType = DevComponents.DotNetBar.eTabLayoutType.FixedWithNavigationBox;
            this.tabControl_Quick.Tabs.Add(this.tabItem_QuickLeft);
            this.tabControl_Quick.Tabs.Add(this.tabItem_QuickRight);
            this.tabControl_Quick.Text = "快捷操作";
            // 
            // tabPage_QuickLeft
            // 
            this.tabPage_QuickLeft.Controls.Add(this.lblGroupPhotoLeft);
            this.tabPage_QuickLeft.Controls.Add(this.flowPhotoLeft);
            this.tabPage_QuickLeft.Controls.Add(this.lblGroupWaitLeft);
            this.tabPage_QuickLeft.Controls.Add(this.flowWaitLeft);
            this.tabPage_QuickLeft.Controls.Add(this.lblStatusLeft);
            this.tabPage_QuickLeft.DisabledBackColor = System.Drawing.Color.Empty;
            this.tabPage_QuickLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPage_QuickLeft.Location = new System.Drawing.Point(0, 29);
            this.tabPage_QuickLeft.Name = "tabPage_QuickLeft";
            this.tabPage_QuickLeft.Padding = new System.Windows.Forms.Padding(1);
            this.tabPage_QuickLeft.Size = new System.Drawing.Size(1753, 669);
            this.tabPage_QuickLeft.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(195)))), ((int)(((byte)(216)))), ((int)(((byte)(236)))));
            this.tabPage_QuickLeft.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(242)))), ((int)(((byte)(250)))));
            this.tabPage_QuickLeft.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.tabPage_QuickLeft.Style.BorderSide = ((DevComponents.DotNetBar.eBorderSide)(((DevComponents.DotNetBar.eBorderSide.Left | DevComponents.DotNetBar.eBorderSide.Right) 
            | DevComponents.DotNetBar.eBorderSide.Bottom)));
            this.tabPage_QuickLeft.Style.GradientAngle = -90;
            this.tabPage_QuickLeft.TabIndex = 0;
            this.tabPage_QuickLeft.TabItem = this.tabItem_QuickLeft;
            // 
            // lblGroupPhotoLeft
            // 
            this.lblGroupPhotoLeft.AutoSize = true;
            this.lblGroupPhotoLeft.BackColor = System.Drawing.Color.Transparent;
            this.lblGroupPhotoLeft.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold);
            this.lblGroupPhotoLeft.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblGroupPhotoLeft.Location = new System.Drawing.Point(22, 12);
            this.lblGroupPhotoLeft.Name = "lblGroupPhotoLeft";
            this.lblGroupPhotoLeft.Size = new System.Drawing.Size(790, 29);
            this.lblGroupPhotoLeft.TabIndex = 0;
            this.lblGroupPhotoLeft.Text = "一、上料吸嘴下相机拍照位 + Tray 盘拍照位（一键运动到拍照位；Tray 卡先选基准点再输穴位）";
            // 
            // flowPhotoLeft
            // 
            this.flowPhotoLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.flowPhotoLeft.Controls.Add(this.pLPhoto1);
            this.flowPhotoLeft.Controls.Add(this.pLPhoto2);
            this.flowPhotoLeft.Controls.Add(this.pLPhoto3);
            this.flowPhotoLeft.Controls.Add(this.pLTrayPhoto);
            this.flowPhotoLeft.Location = new System.Drawing.Point(20, 44);
            this.flowPhotoLeft.Name = "flowPhotoLeft";
            this.flowPhotoLeft.Size = new System.Drawing.Size(1700, 150);
            this.flowPhotoLeft.TabIndex = 1;
            // 
            // pLPhoto1
            // 
            this.pLPhoto1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLPhoto1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLPhoto1.Controls.Add(this.lblLPhoto1T);
            this.pLPhoto1.Controls.Add(this.lblLPhoto1D);
            this.pLPhoto1.Controls.Add(this.btnLPhoto1);
            this.pLPhoto1.Location = new System.Drawing.Point(8, 7);
            this.pLPhoto1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pLPhoto1.Name = "pLPhoto1";
            this.pLPhoto1.Size = new System.Drawing.Size(332, 132);
            this.pLPhoto1.TabIndex = 0;
            // 
            // lblLPhoto1T
            // 
            this.lblLPhoto1T.AutoEllipsis = true;
            this.lblLPhoto1T.BackColor = System.Drawing.Color.Transparent;
            this.lblLPhoto1T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLPhoto1T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLPhoto1T.Location = new System.Drawing.Point(10, 7);
            this.lblLPhoto1T.Name = "lblLPhoto1T";
            this.lblLPhoto1T.Size = new System.Drawing.Size(310, 24);
            this.lblLPhoto1T.TabIndex = 0;
            this.lblLPhoto1T.Text = "A1 上料 · 1号外壳夹爪（左搬运Z2）";
            // 
            // lblLPhoto1D
            // 
            this.lblLPhoto1D.AutoEllipsis = true;
            this.lblLPhoto1D.BackColor = System.Drawing.Color.Transparent;
            this.lblLPhoto1D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLPhoto1D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLPhoto1D.Location = new System.Drawing.Point(10, 32);
            this.lblLPhoto1D.Name = "lblLPhoto1D";
            this.lblLPhoto1D.Size = new System.Drawing.Size(310, 21);
            this.lblLPhoto1D.TabIndex = 1;
            this.lblLPhoto1D.Text = "X/Y→LShellR，Z/R→FeedDownPhoto[1]";
            // 
            // btnLPhoto1
            // 
            this.btnLPhoto1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLPhoto1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLPhoto1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLPhoto1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLPhoto1.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnLPhoto1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLPhoto1.Location = new System.Drawing.Point(10, 94);
            this.btnLPhoto1.Name = "btnLPhoto1";
            this.btnLPhoto1.Size = new System.Drawing.Size(310, 32);
            this.btnLPhoto1.TabIndex = 2;
            this.btnLPhoto1.Text = "一键到拍照位";
            this.btnLPhoto1.UseVisualStyleBackColor = false;
            this.btnLPhoto1.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pLPhoto2
            // 
            this.pLPhoto2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLPhoto2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLPhoto2.Controls.Add(this.lblLPhoto2T);
            this.pLPhoto2.Controls.Add(this.lblLPhoto2D);
            this.pLPhoto2.Controls.Add(this.btnLPhoto2);
            this.pLPhoto2.Location = new System.Drawing.Point(356, 7);
            this.pLPhoto2.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pLPhoto2.Name = "pLPhoto2";
            this.pLPhoto2.Size = new System.Drawing.Size(332, 132);
            this.pLPhoto2.TabIndex = 1;
            // 
            // lblLPhoto2T
            // 
            this.lblLPhoto2T.AutoEllipsis = true;
            this.lblLPhoto2T.BackColor = System.Drawing.Color.Transparent;
            this.lblLPhoto2T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLPhoto2T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLPhoto2T.Location = new System.Drawing.Point(10, 7);
            this.lblLPhoto2T.Name = "lblLPhoto2T";
            this.lblLPhoto2T.Size = new System.Drawing.Size(310, 24);
            this.lblLPhoto2T.TabIndex = 0;
            this.lblLPhoto2T.Text = "A1 上料 · 2号G2吸头（左搬运Z3）";
            // 
            // lblLPhoto2D
            // 
            this.lblLPhoto2D.AutoEllipsis = true;
            this.lblLPhoto2D.BackColor = System.Drawing.Color.Transparent;
            this.lblLPhoto2D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLPhoto2D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLPhoto2D.Location = new System.Drawing.Point(10, 32);
            this.lblLPhoto2D.Name = "lblLPhoto2D";
            this.lblLPhoto2D.Size = new System.Drawing.Size(310, 21);
            this.lblLPhoto2D.TabIndex = 1;
            this.lblLPhoto2D.Text = "X/Y→LG2R，Z/R→FeedDownPhoto[2]";
            // 
            // btnLPhoto2
            // 
            this.btnLPhoto2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLPhoto2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLPhoto2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLPhoto2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLPhoto2.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnLPhoto2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLPhoto2.Location = new System.Drawing.Point(10, 94);
            this.btnLPhoto2.Name = "btnLPhoto2";
            this.btnLPhoto2.Size = new System.Drawing.Size(310, 32);
            this.btnLPhoto2.TabIndex = 2;
            this.btnLPhoto2.Text = "一键到拍照位";
            this.btnLPhoto2.UseVisualStyleBackColor = false;
            this.btnLPhoto2.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pLPhoto3
            // 
            this.pLPhoto3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLPhoto3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLPhoto3.Controls.Add(this.lblLPhoto3T);
            this.pLPhoto3.Controls.Add(this.lblLPhoto3D);
            this.pLPhoto3.Controls.Add(this.btnLPhoto3);
            this.pLPhoto3.Location = new System.Drawing.Point(704, 7);
            this.pLPhoto3.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pLPhoto3.Name = "pLPhoto3";
            this.pLPhoto3.Size = new System.Drawing.Size(332, 132);
            this.pLPhoto3.TabIndex = 2;
            // 
            // lblLPhoto3T
            // 
            this.lblLPhoto3T.AutoEllipsis = true;
            this.lblLPhoto3T.BackColor = System.Drawing.Color.Transparent;
            this.lblLPhoto3T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLPhoto3T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLPhoto3T.Location = new System.Drawing.Point(10, 7);
            this.lblLPhoto3T.Name = "lblLPhoto3T";
            this.lblLPhoto3T.Size = new System.Drawing.Size(310, 24);
            this.lblLPhoto3T.TabIndex = 0;
            this.lblLPhoto3T.Text = "A1 上料 · 3号G3吸头（左搬运Z4）";
            // 
            // lblLPhoto3D
            // 
            this.lblLPhoto3D.AutoEllipsis = true;
            this.lblLPhoto3D.BackColor = System.Drawing.Color.Transparent;
            this.lblLPhoto3D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLPhoto3D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLPhoto3D.Location = new System.Drawing.Point(10, 32);
            this.lblLPhoto3D.Name = "lblLPhoto3D";
            this.lblLPhoto3D.Size = new System.Drawing.Size(310, 21);
            this.lblLPhoto3D.TabIndex = 1;
            this.lblLPhoto3D.Text = "X/Y→LG3R，Z/R→FeedDownPhoto[3]";
            // 
            // btnLPhoto3
            // 
            this.btnLPhoto3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLPhoto3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLPhoto3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLPhoto3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLPhoto3.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnLPhoto3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLPhoto3.Location = new System.Drawing.Point(10, 94);
            this.btnLPhoto3.Name = "btnLPhoto3";
            this.btnLPhoto3.Size = new System.Drawing.Size(310, 32);
            this.btnLPhoto3.TabIndex = 2;
            this.btnLPhoto3.Text = "一键到拍照位";
            this.btnLPhoto3.UseVisualStyleBackColor = false;
            this.btnLPhoto3.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pLTrayPhoto
            // 
            this.pLTrayPhoto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLTrayPhoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLTrayPhoto.Controls.Add(this.lblLTrayPhotoT);
            this.pLTrayPhoto.Controls.Add(this.lblLTrayPhotoD);
            this.pLTrayPhoto.Controls.Add(this.cmbLTray);
            this.pLTrayPhoto.Controls.Add(this.lblLTrayCell);
            this.pLTrayPhoto.Controls.Add(this.numLTray);
            this.pLTrayPhoto.Controls.Add(this.btnLTrayPhoto);
            this.pLTrayPhoto.Location = new System.Drawing.Point(1052, 7);
            this.pLTrayPhoto.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pLTrayPhoto.Name = "pLTrayPhoto";
            this.pLTrayPhoto.Size = new System.Drawing.Size(425, 132);
            this.pLTrayPhoto.TabIndex = 3;
            // 
            // lblLTrayPhotoT
            // 
            this.lblLTrayPhotoT.AutoEllipsis = true;
            this.lblLTrayPhotoT.BackColor = System.Drawing.Color.Transparent;
            this.lblLTrayPhotoT.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLTrayPhotoT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLTrayPhotoT.Location = new System.Drawing.Point(10, 7);
            this.lblLTrayPhotoT.Name = "lblLTrayPhotoT";
            this.lblLTrayPhotoT.Size = new System.Drawing.Size(405, 24);
            this.lblLTrayPhotoT.TabIndex = 0;
            this.lblLTrayPhotoT.Text = "拍照 Tray 盘（左搬运Z1 · 选Tray+穴位）";
            // 
            // lblLTrayPhotoD
            // 
            this.lblLTrayPhotoD.AutoEllipsis = true;
            this.lblLTrayPhotoD.BackColor = System.Drawing.Color.Transparent;
            this.lblLTrayPhotoD.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLTrayPhotoD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLTrayPhotoD.Location = new System.Drawing.Point(10, 32);
            this.lblLTrayPhotoD.Name = "lblLTrayPhotoD";
            this.lblLTrayPhotoD.Size = new System.Drawing.Size(405, 21);
            this.lblLTrayPhotoD.TabIndex = 1;
            this.lblLTrayPhotoD.Text = "先 X/Y 到 Tray 穴位拍照位，再 Z 到该基准点拍照 Z";
            // 
            // cmbLTray
            // 
            this.cmbLTray.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLTray.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.cmbLTray.FormattingEnabled = true;
            this.cmbLTray.Items.AddRange(new object[] {
            "外壳Tray（A1 上料 · 外壳）",
            "镜头Tray（G2 拍照基准点）",
            "镜头Tray（G3 拍照基准点）"});
            this.cmbLTray.Location = new System.Drawing.Point(10, 58);
            this.cmbLTray.Name = "cmbLTray";
            this.cmbLTray.Size = new System.Drawing.Size(230, 30);
            this.cmbLTray.TabIndex = 2;
            // 
            // lblLTrayCell
            // 
            this.lblLTrayCell.AutoSize = true;
            this.lblLTrayCell.BackColor = System.Drawing.Color.Transparent;
            this.lblLTrayCell.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.lblLTrayCell.Location = new System.Drawing.Point(246, 62);
            this.lblLTrayCell.Name = "lblLTrayCell";
            this.lblLTrayCell.Size = new System.Drawing.Size(46, 22);
            this.lblLTrayCell.TabIndex = 3;
            this.lblLTrayCell.Text = "穴位";
            // 
            // numLTray
            // 
            this.numLTray.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.numLTray.Location = new System.Drawing.Point(294, 58);
            this.numLTray.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.numLTray.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numLTray.Name = "numLTray";
            this.numLTray.Size = new System.Drawing.Size(72, 30);
            this.numLTray.TabIndex = 4;
            this.numLTray.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numLTray.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnLTrayPhoto
            // 
            this.btnLTrayPhoto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLTrayPhoto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLTrayPhoto.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLTrayPhoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLTrayPhoto.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnLTrayPhoto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLTrayPhoto.Location = new System.Drawing.Point(10, 94);
            this.btnLTrayPhoto.Name = "btnLTrayPhoto";
            this.btnLTrayPhoto.Size = new System.Drawing.Size(310, 32);
            this.btnLTrayPhoto.TabIndex = 5;
            this.btnLTrayPhoto.Text = "一键到Tray拍照位";
            this.btnLTrayPhoto.UseVisualStyleBackColor = false;
            this.btnLTrayPhoto.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // lblGroupWaitLeft
            // 
            this.lblGroupWaitLeft.AutoSize = true;
            this.lblGroupWaitLeft.BackColor = System.Drawing.Color.Transparent;
            this.lblGroupWaitLeft.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold);
            this.lblGroupWaitLeft.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblGroupWaitLeft.Location = new System.Drawing.Point(22, 200);
            this.lblGroupWaitLeft.Name = "lblGroupWaitLeft";
            this.lblGroupWaitLeft.Size = new System.Drawing.Size(462, 29);
            this.lblGroupWaitLeft.TabIndex = 2;
            this.lblGroupWaitLeft.Text = "二、各工位等待位 / 安全高度（Z 轴一键回到示教高度）";
            // 
            // flowWaitLeft
            // 
            this.flowWaitLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.flowWaitLeft.Controls.Add(this.pLWait1);
            this.flowWaitLeft.Controls.Add(this.pLWait2);
            this.flowWaitLeft.Controls.Add(this.pLWait3);
            this.flowWaitLeft.Controls.Add(this.pLWait4);
            this.flowWaitLeft.Controls.Add(this.pLWait5);
            this.flowWaitLeft.Controls.Add(this.pLWait6);
            this.flowWaitLeft.Location = new System.Drawing.Point(20, 232);
            this.flowWaitLeft.Name = "flowWaitLeft";
            this.flowWaitLeft.Size = new System.Drawing.Size(1700, 296);
            this.flowWaitLeft.TabIndex = 3;
            // 
            // pLWait1
            // 
            this.pLWait1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLWait1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLWait1.Controls.Add(this.lblLWait1T);
            this.pLWait1.Controls.Add(this.lblLWait1D);
            this.pLWait1.Controls.Add(this.btnLWait1);
            this.pLWait1.Location = new System.Drawing.Point(8, 7);
            this.pLWait1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pLWait1.Name = "pLWait1";
            this.pLWait1.Size = new System.Drawing.Size(332, 132);
            this.pLWait1.TabIndex = 0;
            // 
            // lblLWait1T
            // 
            this.lblLWait1T.AutoEllipsis = true;
            this.lblLWait1T.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait1T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLWait1T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLWait1T.Location = new System.Drawing.Point(10, 7);
            this.lblLWait1T.Name = "lblLWait1T";
            this.lblLWait1T.Size = new System.Drawing.Size(310, 24);
            this.lblLWait1T.TabIndex = 0;
            this.lblLWait1T.Text = "A1 上料搬运 · 三吸头回等待高度";
            // 
            // lblLWait1D
            // 
            this.lblLWait1D.AutoEllipsis = true;
            this.lblLWait1D.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait1D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLWait1D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLWait1D.Location = new System.Drawing.Point(10, 32);
            this.lblLWait1D.Name = "lblLWait1D";
            this.lblLWait1D.Size = new System.Drawing.Size(310, 21);
            this.lblLWait1D.TabIndex = 1;
            this.lblLWait1D.Text = "Z2/Z3/Z4→等待高度(GripLeftWaitZ等)";
            // 
            // btnLWait1
            // 
            this.btnLWait1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLWait1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLWait1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLWait1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLWait1.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnLWait1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLWait1.Location = new System.Drawing.Point(10, 94);
            this.btnLWait1.Name = "btnLWait1";
            this.btnLWait1.Size = new System.Drawing.Size(310, 32);
            this.btnLWait1.TabIndex = 2;
            this.btnLWait1.Text = "回等待高度";
            this.btnLWait1.UseVisualStyleBackColor = false;
            this.btnLWait1.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pLWait2
            // 
            this.pLWait2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLWait2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLWait2.Controls.Add(this.lblLWait2T);
            this.pLWait2.Controls.Add(this.lblLWait2D);
            this.pLWait2.Controls.Add(this.btnLWait2);
            this.pLWait2.Location = new System.Drawing.Point(356, 7);
            this.pLWait2.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pLWait2.Name = "pLWait2";
            this.pLWait2.Size = new System.Drawing.Size(332, 132);
            this.pLWait2.TabIndex = 1;
            // 
            // lblLWait2T
            // 
            this.lblLWait2T.AutoEllipsis = true;
            this.lblLWait2T.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait2T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLWait2T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLWait2T.Location = new System.Drawing.Point(10, 7);
            this.lblLWait2T.Name = "lblLWait2T";
            this.lblLWait2T.Size = new System.Drawing.Size(310, 24);
            this.lblLWait2T.TabIndex = 0;
            this.lblLWait2T.Text = "A1 上料搬运 · 三吸头回安全高度";
            // 
            // lblLWait2D
            // 
            this.lblLWait2D.AutoEllipsis = true;
            this.lblLWait2D.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait2D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLWait2D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLWait2D.Location = new System.Drawing.Point(10, 32);
            this.lblLWait2D.Name = "lblLWait2D";
            this.lblLWait2D.Size = new System.Drawing.Size(310, 21);
            this.lblLWait2D.TabIndex = 1;
            this.lblLWait2D.Text = "Z2/Z3/Z4→安全高度(GripLeftSafeZ等)";
            // 
            // btnLWait2
            // 
            this.btnLWait2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLWait2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLWait2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLWait2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLWait2.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnLWait2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLWait2.Location = new System.Drawing.Point(10, 94);
            this.btnLWait2.Name = "btnLWait2";
            this.btnLWait2.Size = new System.Drawing.Size(310, 32);
            this.btnLWait2.TabIndex = 2;
            this.btnLWait2.Text = "回安全高度";
            this.btnLWait2.UseVisualStyleBackColor = false;
            this.btnLWait2.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pLWait3
            // 
            this.pLWait3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLWait3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLWait3.Controls.Add(this.lblLWait3T);
            this.pLWait3.Controls.Add(this.lblLWait3D);
            this.pLWait3.Controls.Add(this.btnLWait3);
            this.pLWait3.Location = new System.Drawing.Point(704, 7);
            this.pLWait3.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pLWait3.Name = "pLWait3";
            this.pLWait3.Size = new System.Drawing.Size(332, 132);
            this.pLWait3.TabIndex = 2;
            // 
            // lblLWait3T
            // 
            this.lblLWait3T.AutoEllipsis = true;
            this.lblLWait3T.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait3T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLWait3T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLWait3T.Location = new System.Drawing.Point(10, 7);
            this.lblLWait3T.Name = "lblLWait3T";
            this.lblLWait3T.Size = new System.Drawing.Size(310, 24);
            this.lblLWait3T.TabIndex = 0;
            this.lblLWait3T.Text = "A3 下层擦脂 · Z 回等待位";
            // 
            // lblLWait3D
            // 
            this.lblLWait3D.AutoEllipsis = true;
            this.lblLWait3D.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait3D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLWait3D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLWait3D.Location = new System.Drawing.Point(10, 32);
            this.lblLWait3D.Name = "lblLWait3D";
            this.lblLWait3D.Size = new System.Drawing.Size(310, 21);
            this.lblLWait3D.TabIndex = 1;
            this.lblLWait3D.Text = "左下层擦脂Z→A3Glue.WaitZ";
            // 
            // btnLWait3
            // 
            this.btnLWait3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLWait3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLWait3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLWait3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLWait3.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnLWait3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLWait3.Location = new System.Drawing.Point(10, 94);
            this.btnLWait3.Name = "btnLWait3";
            this.btnLWait3.Size = new System.Drawing.Size(310, 32);
            this.btnLWait3.TabIndex = 2;
            this.btnLWait3.Text = "回等待位";
            this.btnLWait3.UseVisualStyleBackColor = false;
            this.btnLWait3.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pLWait4
            // 
            this.pLWait4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLWait4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLWait4.Controls.Add(this.lblLWait4T);
            this.pLWait4.Controls.Add(this.lblLWait4D);
            this.pLWait4.Controls.Add(this.btnLWait4);
            this.pLWait4.Location = new System.Drawing.Point(1052, 7);
            this.pLWait4.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pLWait4.Name = "pLWait4";
            this.pLWait4.Size = new System.Drawing.Size(332, 132);
            this.pLWait4.TabIndex = 3;
            // 
            // lblLWait4T
            // 
            this.lblLWait4T.AutoEllipsis = true;
            this.lblLWait4T.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait4T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLWait4T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLWait4T.Location = new System.Drawing.Point(10, 7);
            this.lblLWait4T.Name = "lblLWait4T";
            this.lblLWait4T.Size = new System.Drawing.Size(310, 24);
            this.lblLWait4T.TabIndex = 0;
            this.lblLWait4T.Text = "A4 装珠 · Z 回等待位";
            // 
            // lblLWait4D
            // 
            this.lblLWait4D.AutoEllipsis = true;
            this.lblLWait4D.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait4D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLWait4D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLWait4D.Location = new System.Drawing.Point(10, 32);
            this.lblLWait4D.Name = "lblLWait4D";
            this.lblLWait4D.Size = new System.Drawing.Size(310, 21);
            this.lblLWait4D.TabIndex = 1;
            this.lblLWait4D.Text = "左装珠Z→A4Ball.WaitZ";
            // 
            // btnLWait4
            // 
            this.btnLWait4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLWait4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLWait4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLWait4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLWait4.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnLWait4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLWait4.Location = new System.Drawing.Point(10, 94);
            this.btnLWait4.Name = "btnLWait4";
            this.btnLWait4.Size = new System.Drawing.Size(310, 32);
            this.btnLWait4.TabIndex = 2;
            this.btnLWait4.Text = "回等待位";
            this.btnLWait4.UseVisualStyleBackColor = false;
            this.btnLWait4.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pLWait5
            // 
            this.pLWait5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLWait5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLWait5.Controls.Add(this.lblLWait5T);
            this.pLWait5.Controls.Add(this.lblLWait5D);
            this.pLWait5.Controls.Add(this.btnLWait5);
            this.pLWait5.Location = new System.Drawing.Point(8, 139);
            this.pLWait5.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pLWait5.Name = "pLWait5";
            this.pLWait5.Size = new System.Drawing.Size(332, 132);
            this.pLWait5.TabIndex = 4;
            // 
            // lblLWait5T
            // 
            this.lblLWait5T.AutoEllipsis = true;
            this.lblLWait5T.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait5T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLWait5T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLWait5T.Location = new System.Drawing.Point(10, 7);
            this.lblLWait5T.Name = "lblLWait5T";
            this.lblLWait5T.Size = new System.Drawing.Size(310, 24);
            this.lblLWait5T.TabIndex = 0;
            this.lblLWait5T.Text = "A5 组装镜头 · Z 回等待位";
            // 
            // lblLWait5D
            // 
            this.lblLWait5D.AutoEllipsis = true;
            this.lblLWait5D.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait5D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLWait5D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLWait5D.Location = new System.Drawing.Point(10, 32);
            this.lblLWait5D.Name = "lblLWait5D";
            this.lblLWait5D.Size = new System.Drawing.Size(310, 21);
            this.lblLWait5D.TabIndex = 1;
            this.lblLWait5D.Text = "左组装Z→A5Lens.WaitZ";
            // 
            // btnLWait5
            // 
            this.btnLWait5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLWait5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLWait5.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLWait5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLWait5.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnLWait5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLWait5.Location = new System.Drawing.Point(10, 94);
            this.btnLWait5.Name = "btnLWait5";
            this.btnLWait5.Size = new System.Drawing.Size(310, 32);
            this.btnLWait5.TabIndex = 2;
            this.btnLWait5.Text = "回等待位";
            this.btnLWait5.UseVisualStyleBackColor = false;
            this.btnLWait5.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pLWait6
            // 
            this.pLWait6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLWait6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLWait6.Controls.Add(this.lblLWait6T);
            this.pLWait6.Controls.Add(this.lblLWait6D);
            this.pLWait6.Controls.Add(this.btnLWait6);
            this.pLWait6.Location = new System.Drawing.Point(356, 139);
            this.pLWait6.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pLWait6.Name = "pLWait6";
            this.pLWait6.Size = new System.Drawing.Size(332, 132);
            this.pLWait6.TabIndex = 5;
            // 
            // lblLWait6T
            // 
            this.lblLWait6T.AutoEllipsis = true;
            this.lblLWait6T.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait6T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLWait6T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLWait6T.Location = new System.Drawing.Point(10, 7);
            this.lblLWait6T.Name = "lblLWait6T";
            this.lblLWait6T.Size = new System.Drawing.Size(310, 24);
            this.lblLWait6T.TabIndex = 0;
            this.lblLWait6T.Text = "A6 上层涂脂 · Z 回等待位";
            // 
            // lblLWait6D
            // 
            this.lblLWait6D.AutoEllipsis = true;
            this.lblLWait6D.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait6D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLWait6D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLWait6D.Location = new System.Drawing.Point(10, 32);
            this.lblLWait6D.Name = "lblLWait6D";
            this.lblLWait6D.Size = new System.Drawing.Size(310, 21);
            this.lblLWait6D.TabIndex = 1;
            this.lblLWait6D.Text = "左上层涂脂Z→A6Grease.WaitZ";
            // 
            // btnLWait6
            // 
            this.btnLWait6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLWait6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLWait6.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLWait6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLWait6.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnLWait6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLWait6.Location = new System.Drawing.Point(10, 94);
            this.btnLWait6.Name = "btnLWait6";
            this.btnLWait6.Size = new System.Drawing.Size(310, 32);
            this.btnLWait6.TabIndex = 2;
            this.btnLWait6.Text = "回等待位";
            this.btnLWait6.UseVisualStyleBackColor = false;
            this.btnLWait6.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // lblStatusLeft
            // 
            this.lblStatusLeft.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusLeft.AutoEllipsis = true;
            this.lblStatusLeft.BackColor = System.Drawing.Color.Transparent;
            this.lblStatusLeft.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.lblStatusLeft.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblStatusLeft.Location = new System.Drawing.Point(22, 633);
            this.lblStatusLeft.Name = "lblStatusLeft";
            this.lblStatusLeft.Size = new System.Drawing.Size(1702, 27);
            this.lblStatusLeft.TabIndex = 4;
            this.lblStatusLeft.Text = "状态：就绪";
            // 
            // tabItem_QuickLeft
            // 
            this.tabItem_QuickLeft.AttachedControl = this.tabPage_QuickLeft;
            this.tabItem_QuickLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(195)))), ((int)(((byte)(216)))), ((int)(((byte)(236)))));
            this.tabItem_QuickLeft.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(242)))), ((int)(((byte)(250)))));
            this.tabItem_QuickLeft.Name = "tabItem_QuickLeft";
            this.tabItem_QuickLeft.Text = "◀ 左工位（A 转盘 · 上料）";
            this.tabItem_QuickLeft.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            // 
            // tabPage_QuickRight
            // 
            this.tabPage_QuickRight.Controls.Add(this.lblGroupPhotoRight);
            this.tabPage_QuickRight.Controls.Add(this.flowPhotoRight);
            this.tabPage_QuickRight.Controls.Add(this.lblGroupWaitRight);
            this.tabPage_QuickRight.Controls.Add(this.flowWaitRight);
            this.tabPage_QuickRight.Controls.Add(this.lblStatusRight);
            this.tabPage_QuickRight.DisabledBackColor = System.Drawing.Color.Empty;
            this.tabPage_QuickRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPage_QuickRight.Location = new System.Drawing.Point(0, 29);
            this.tabPage_QuickRight.Name = "tabPage_QuickRight";
            this.tabPage_QuickRight.Padding = new System.Windows.Forms.Padding(1);
            this.tabPage_QuickRight.Size = new System.Drawing.Size(1753, 669);
            this.tabPage_QuickRight.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(215)))), ((int)(((byte)(180)))));
            this.tabPage_QuickRight.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(242)))), ((int)(((byte)(228)))));
            this.tabPage_QuickRight.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.tabPage_QuickRight.Style.BorderSide = ((DevComponents.DotNetBar.eBorderSide)(((DevComponents.DotNetBar.eBorderSide.Left | DevComponents.DotNetBar.eBorderSide.Right) 
            | DevComponents.DotNetBar.eBorderSide.Bottom)));
            this.tabPage_QuickRight.Style.GradientAngle = -90;
            this.tabPage_QuickRight.TabIndex = 1;
            this.tabPage_QuickRight.TabItem = this.tabItem_QuickRight;
            // 
            // lblGroupPhotoRight
            // 
            this.lblGroupPhotoRight.AutoSize = true;
            this.lblGroupPhotoRight.BackColor = System.Drawing.Color.Transparent;
            this.lblGroupPhotoRight.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold);
            this.lblGroupPhotoRight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblGroupPhotoRight.Location = new System.Drawing.Point(22, 12);
            this.lblGroupPhotoRight.Name = "lblGroupPhotoRight";
            this.lblGroupPhotoRight.Size = new System.Drawing.Size(790, 29);
            this.lblGroupPhotoRight.TabIndex = 0;
            this.lblGroupPhotoRight.Text = "一、下料吸嘴下相机拍照位 + Tray 盘拍照位（一键运动到拍照位；Tray 卡先选基准点再输穴位）";
            // 
            // flowPhotoRight
            // 
            this.flowPhotoRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.flowPhotoRight.Controls.Add(this.pRPhoto1);
            this.flowPhotoRight.Controls.Add(this.pRPhoto2);
            this.flowPhotoRight.Controls.Add(this.pRPhoto3);
            this.flowPhotoRight.Controls.Add(this.pRTrayPhoto);
            this.flowPhotoRight.Location = new System.Drawing.Point(20, 44);
            this.flowPhotoRight.Name = "flowPhotoRight";
            this.flowPhotoRight.Size = new System.Drawing.Size(1700, 150);
            this.flowPhotoRight.TabIndex = 1;
            // 
            // pRPhoto1
            // 
            this.pRPhoto1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRPhoto1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRPhoto1.Controls.Add(this.lblRPhoto1T);
            this.pRPhoto1.Controls.Add(this.lblRPhoto1D);
            this.pRPhoto1.Controls.Add(this.btnRPhoto1);
            this.pRPhoto1.Location = new System.Drawing.Point(8, 7);
            this.pRPhoto1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pRPhoto1.Name = "pRPhoto1";
            this.pRPhoto1.Size = new System.Drawing.Size(332, 132);
            this.pRPhoto1.TabIndex = 0;
            // 
            // lblRPhoto1T
            // 
            this.lblRPhoto1T.AutoEllipsis = true;
            this.lblRPhoto1T.BackColor = System.Drawing.Color.Transparent;
            this.lblRPhoto1T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRPhoto1T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRPhoto1T.Location = new System.Drawing.Point(10, 7);
            this.lblRPhoto1T.Name = "lblRPhoto1T";
            this.lblRPhoto1T.Size = new System.Drawing.Size(310, 24);
            this.lblRPhoto1T.TabIndex = 0;
            this.lblRPhoto1T.Text = "B1 下料 · 1号G3吸头（右搬运Z1）";
            // 
            // lblRPhoto1D
            // 
            this.lblRPhoto1D.AutoEllipsis = true;
            this.lblRPhoto1D.BackColor = System.Drawing.Color.Transparent;
            this.lblRPhoto1D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRPhoto1D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRPhoto1D.Location = new System.Drawing.Point(10, 32);
            this.lblRPhoto1D.Name = "lblRPhoto1D";
            this.lblRPhoto1D.Size = new System.Drawing.Size(310, 21);
            this.lblRPhoto1D.TabIndex = 1;
            this.lblRPhoto1D.Text = "X/Y→RG3R，Z/R→UnFeedDownPhoto[1]";
            // 
            // btnRPhoto1
            // 
            this.btnRPhoto1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRPhoto1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRPhoto1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRPhoto1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRPhoto1.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnRPhoto1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRPhoto1.Location = new System.Drawing.Point(10, 94);
            this.btnRPhoto1.Name = "btnRPhoto1";
            this.btnRPhoto1.Size = new System.Drawing.Size(310, 32);
            this.btnRPhoto1.TabIndex = 2;
            this.btnRPhoto1.Text = "一键到拍照位";
            this.btnRPhoto1.UseVisualStyleBackColor = false;
            this.btnRPhoto1.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pRPhoto2
            // 
            this.pRPhoto2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRPhoto2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRPhoto2.Controls.Add(this.lblRPhoto2T);
            this.pRPhoto2.Controls.Add(this.lblRPhoto2D);
            this.pRPhoto2.Controls.Add(this.btnRPhoto2);
            this.pRPhoto2.Location = new System.Drawing.Point(356, 7);
            this.pRPhoto2.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pRPhoto2.Name = "pRPhoto2";
            this.pRPhoto2.Size = new System.Drawing.Size(332, 132);
            this.pRPhoto2.TabIndex = 1;
            // 
            // lblRPhoto2T
            // 
            this.lblRPhoto2T.AutoEllipsis = true;
            this.lblRPhoto2T.BackColor = System.Drawing.Color.Transparent;
            this.lblRPhoto2T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRPhoto2T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRPhoto2T.Location = new System.Drawing.Point(10, 7);
            this.lblRPhoto2T.Name = "lblRPhoto2T";
            this.lblRPhoto2T.Size = new System.Drawing.Size(310, 24);
            this.lblRPhoto2T.TabIndex = 0;
            this.lblRPhoto2T.Text = "B1 下料 · 2号成品夹爪（右搬运Z2）";
            // 
            // lblRPhoto2D
            // 
            this.lblRPhoto2D.AutoEllipsis = true;
            this.lblRPhoto2D.BackColor = System.Drawing.Color.Transparent;
            this.lblRPhoto2D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRPhoto2D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRPhoto2D.Location = new System.Drawing.Point(10, 32);
            this.lblRPhoto2D.Name = "lblRPhoto2D";
            this.lblRPhoto2D.Size = new System.Drawing.Size(310, 21);
            this.lblRPhoto2D.TabIndex = 1;
            this.lblRPhoto2D.Text = "X/Y→RProR，Z/R→UnFeedDownPhoto[2]";
            // 
            // btnRPhoto2
            // 
            this.btnRPhoto2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRPhoto2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRPhoto2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRPhoto2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRPhoto2.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnRPhoto2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRPhoto2.Location = new System.Drawing.Point(10, 94);
            this.btnRPhoto2.Name = "btnRPhoto2";
            this.btnRPhoto2.Size = new System.Drawing.Size(310, 32);
            this.btnRPhoto2.TabIndex = 2;
            this.btnRPhoto2.Text = "一键到拍照位";
            this.btnRPhoto2.UseVisualStyleBackColor = false;
            this.btnRPhoto2.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pRPhoto3
            // 
            this.pRPhoto3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRPhoto3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRPhoto3.Controls.Add(this.lblRPhoto3T);
            this.pRPhoto3.Controls.Add(this.lblRPhoto3D);
            this.pRPhoto3.Controls.Add(this.btnRPhoto3);
            this.pRPhoto3.Location = new System.Drawing.Point(704, 7);
            this.pRPhoto3.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pRPhoto3.Name = "pRPhoto3";
            this.pRPhoto3.Size = new System.Drawing.Size(332, 132);
            this.pRPhoto3.TabIndex = 2;
            // 
            // lblRPhoto3T
            // 
            this.lblRPhoto3T.AutoEllipsis = true;
            this.lblRPhoto3T.BackColor = System.Drawing.Color.Transparent;
            this.lblRPhoto3T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRPhoto3T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRPhoto3T.Location = new System.Drawing.Point(10, 7);
            this.lblRPhoto3T.Name = "lblRPhoto3T";
            this.lblRPhoto3T.Size = new System.Drawing.Size(310, 24);
            this.lblRPhoto3T.TabIndex = 0;
            this.lblRPhoto3T.Text = "B1 下料 · 3号底盖吸嘴（右搬运Z3）";
            // 
            // lblRPhoto3D
            // 
            this.lblRPhoto3D.AutoEllipsis = true;
            this.lblRPhoto3D.BackColor = System.Drawing.Color.Transparent;
            this.lblRPhoto3D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRPhoto3D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRPhoto3D.Location = new System.Drawing.Point(10, 32);
            this.lblRPhoto3D.Name = "lblRPhoto3D";
            this.lblRPhoto3D.Size = new System.Drawing.Size(310, 21);
            this.lblRPhoto3D.TabIndex = 1;
            this.lblRPhoto3D.Text = "X/Y→RCapR，Z/R→UnFeedDownPhoto[3]";
            // 
            // btnRPhoto3
            // 
            this.btnRPhoto3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRPhoto3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRPhoto3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRPhoto3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRPhoto3.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnRPhoto3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRPhoto3.Location = new System.Drawing.Point(10, 94);
            this.btnRPhoto3.Name = "btnRPhoto3";
            this.btnRPhoto3.Size = new System.Drawing.Size(310, 32);
            this.btnRPhoto3.TabIndex = 2;
            this.btnRPhoto3.Text = "一键到拍照位";
            this.btnRPhoto3.UseVisualStyleBackColor = false;
            this.btnRPhoto3.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pRTrayPhoto
            // 
            this.pRTrayPhoto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRTrayPhoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRTrayPhoto.Controls.Add(this.lblRTrayPhotoT);
            this.pRTrayPhoto.Controls.Add(this.lblRTrayPhotoD);
            this.pRTrayPhoto.Controls.Add(this.cmbRTray);
            this.pRTrayPhoto.Controls.Add(this.lblRTrayCell);
            this.pRTrayPhoto.Controls.Add(this.numRTray);
            this.pRTrayPhoto.Controls.Add(this.btnRTrayPhoto);
            this.pRTrayPhoto.Location = new System.Drawing.Point(1052, 7);
            this.pRTrayPhoto.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pRTrayPhoto.Name = "pRTrayPhoto";
            this.pRTrayPhoto.Size = new System.Drawing.Size(425, 132);
            this.pRTrayPhoto.TabIndex = 3;
            // 
            // lblRTrayPhotoT
            // 
            this.lblRTrayPhotoT.AutoEllipsis = true;
            this.lblRTrayPhotoT.BackColor = System.Drawing.Color.Transparent;
            this.lblRTrayPhotoT.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRTrayPhotoT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRTrayPhotoT.Location = new System.Drawing.Point(10, 7);
            this.lblRTrayPhotoT.Name = "lblRTrayPhotoT";
            this.lblRTrayPhotoT.Size = new System.Drawing.Size(310, 24);
            this.lblRTrayPhotoT.TabIndex = 0;
            this.lblRTrayPhotoT.Text = "拍照 Tray 盘（右搬运Z4 · 选Tray+穴位）";
            // 
            // lblRTrayPhotoD
            // 
            this.lblRTrayPhotoD.AutoEllipsis = true;
            this.lblRTrayPhotoD.BackColor = System.Drawing.Color.Transparent;
            this.lblRTrayPhotoD.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRTrayPhotoD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRTrayPhotoD.Location = new System.Drawing.Point(10, 32);
            this.lblRTrayPhotoD.Name = "lblRTrayPhotoD";
            this.lblRTrayPhotoD.Size = new System.Drawing.Size(405, 21);
            this.lblRTrayPhotoD.TabIndex = 1;
            this.lblRTrayPhotoD.Text = "先 X/Y 到 Tray 穴位拍照位，再 Z 到该基准点拍照 Z";
            // 
            // cmbRTray
            // 
            this.cmbRTray.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRTray.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.cmbRTray.FormattingEnabled = true;
            this.cmbRTray.Items.AddRange(new object[] {
            "成品Tray（G3 下料基准点）",
            "成品Tray（成品下料拍照基准点）",
            "底盖Tray（拍照基准点）"});
            this.cmbRTray.Location = new System.Drawing.Point(10, 58);
            this.cmbRTray.Name = "cmbRTray";
            this.cmbRTray.Size = new System.Drawing.Size(230, 30);
            this.cmbRTray.TabIndex = 2;
            // 
            // lblRTrayCell
            // 
            this.lblRTrayCell.AutoSize = true;
            this.lblRTrayCell.BackColor = System.Drawing.Color.Transparent;
            this.lblRTrayCell.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.lblRTrayCell.Location = new System.Drawing.Point(246, 62);
            this.lblRTrayCell.Name = "lblRTrayCell";
            this.lblRTrayCell.Size = new System.Drawing.Size(46, 22);
            this.lblRTrayCell.TabIndex = 3;
            this.lblRTrayCell.Text = "穴位";
            // 
            // numRTray
            // 
            this.numRTray.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.numRTray.Location = new System.Drawing.Point(294, 58);
            this.numRTray.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.numRTray.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numRTray.Name = "numRTray";
            this.numRTray.Size = new System.Drawing.Size(72, 30);
            this.numRTray.TabIndex = 4;
            this.numRTray.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numRTray.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnRTrayPhoto
            // 
            this.btnRTrayPhoto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRTrayPhoto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRTrayPhoto.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRTrayPhoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRTrayPhoto.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnRTrayPhoto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRTrayPhoto.Location = new System.Drawing.Point(10, 94);
            this.btnRTrayPhoto.Name = "btnRTrayPhoto";
            this.btnRTrayPhoto.Size = new System.Drawing.Size(310, 32);
            this.btnRTrayPhoto.TabIndex = 5;
            this.btnRTrayPhoto.Text = "一键到Tray拍照位";
            this.btnRTrayPhoto.UseVisualStyleBackColor = false;
            this.btnRTrayPhoto.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // lblGroupWaitRight
            // 
            this.lblGroupWaitRight.AutoSize = true;
            this.lblGroupWaitRight.BackColor = System.Drawing.Color.Transparent;
            this.lblGroupWaitRight.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold);
            this.lblGroupWaitRight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblGroupWaitRight.Location = new System.Drawing.Point(22, 200);
            this.lblGroupWaitRight.Name = "lblGroupWaitRight";
            this.lblGroupWaitRight.Size = new System.Drawing.Size(462, 29);
            this.lblGroupWaitRight.TabIndex = 2;
            this.lblGroupWaitRight.Text = "二、各工位等待位 / 安全高度（Z 轴一键回到示教高度）";
            // 
            // flowWaitRight
            // 
            this.flowWaitRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.flowWaitRight.Controls.Add(this.pRWait1);
            this.flowWaitRight.Controls.Add(this.pRWait2);
            this.flowWaitRight.Controls.Add(this.pRWait3);
            this.flowWaitRight.Controls.Add(this.pRWait4);
            this.flowWaitRight.Controls.Add(this.pRWait5);
            this.flowWaitRight.Controls.Add(this.pRWait6);
            this.flowWaitRight.Controls.Add(this.pRWait7);
            this.flowWaitRight.Location = new System.Drawing.Point(20, 232);
            this.flowWaitRight.Name = "flowWaitRight";
            this.flowWaitRight.Size = new System.Drawing.Size(1700, 296);
            this.flowWaitRight.TabIndex = 3;
            // 
            // pRWait1
            // 
            this.pRWait1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRWait1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRWait1.Controls.Add(this.lblRWait1T);
            this.pRWait1.Controls.Add(this.lblRWait1D);
            this.pRWait1.Controls.Add(this.btnRWait1);
            this.pRWait1.Location = new System.Drawing.Point(8, 7);
            this.pRWait1.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pRWait1.Name = "pRWait1";
            this.pRWait1.Size = new System.Drawing.Size(332, 132);
            this.pRWait1.TabIndex = 0;
            // 
            // lblRWait1T
            // 
            this.lblRWait1T.AutoEllipsis = true;
            this.lblRWait1T.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait1T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRWait1T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRWait1T.Location = new System.Drawing.Point(10, 7);
            this.lblRWait1T.Name = "lblRWait1T";
            this.lblRWait1T.Size = new System.Drawing.Size(310, 24);
            this.lblRWait1T.TabIndex = 0;
            this.lblRWait1T.Text = "B1 下料搬运 · 三吸头回等待高度";
            // 
            // lblRWait1D
            // 
            this.lblRWait1D.AutoEllipsis = true;
            this.lblRWait1D.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait1D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRWait1D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRWait1D.Location = new System.Drawing.Point(10, 32);
            this.lblRWait1D.Name = "lblRWait1D";
            this.lblRWait1D.Size = new System.Drawing.Size(310, 21);
            this.lblRWait1D.TabIndex = 1;
            this.lblRWait1D.Text = "Z1/Z2/Z3→等待高度(LensTipWaitZ等)";
            // 
            // btnRWait1
            // 
            this.btnRWait1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRWait1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRWait1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRWait1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRWait1.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnRWait1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRWait1.Location = new System.Drawing.Point(10, 94);
            this.btnRWait1.Name = "btnRWait1";
            this.btnRWait1.Size = new System.Drawing.Size(310, 32);
            this.btnRWait1.TabIndex = 2;
            this.btnRWait1.Text = "回等待高度";
            this.btnRWait1.UseVisualStyleBackColor = false;
            this.btnRWait1.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pRWait2
            // 
            this.pRWait2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRWait2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRWait2.Controls.Add(this.lblRWait2T);
            this.pRWait2.Controls.Add(this.lblRWait2D);
            this.pRWait2.Controls.Add(this.btnRWait2);
            this.pRWait2.Location = new System.Drawing.Point(356, 7);
            this.pRWait2.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pRWait2.Name = "pRWait2";
            this.pRWait2.Size = new System.Drawing.Size(332, 132);
            this.pRWait2.TabIndex = 1;
            // 
            // lblRWait2T
            // 
            this.lblRWait2T.AutoEllipsis = true;
            this.lblRWait2T.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait2T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRWait2T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRWait2T.Location = new System.Drawing.Point(10, 7);
            this.lblRWait2T.Name = "lblRWait2T";
            this.lblRWait2T.Size = new System.Drawing.Size(310, 24);
            this.lblRWait2T.TabIndex = 0;
            this.lblRWait2T.Text = "B1 下料搬运 · 三吸头回安全高度";
            // 
            // lblRWait2D
            // 
            this.lblRWait2D.AutoEllipsis = true;
            this.lblRWait2D.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait2D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRWait2D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRWait2D.Location = new System.Drawing.Point(10, 32);
            this.lblRWait2D.Name = "lblRWait2D";
            this.lblRWait2D.Size = new System.Drawing.Size(310, 21);
            this.lblRWait2D.TabIndex = 1;
            this.lblRWait2D.Text = "Z1/Z2/Z3→安全高度(LensTipSafeZ等)";
            // 
            // btnRWait2
            // 
            this.btnRWait2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRWait2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRWait2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRWait2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRWait2.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnRWait2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRWait2.Location = new System.Drawing.Point(10, 94);
            this.btnRWait2.Name = "btnRWait2";
            this.btnRWait2.Size = new System.Drawing.Size(310, 32);
            this.btnRWait2.TabIndex = 2;
            this.btnRWait2.Text = "回安全高度";
            this.btnRWait2.UseVisualStyleBackColor = false;
            this.btnRWait2.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pRWait3
            // 
            this.pRWait3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRWait3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRWait3.Controls.Add(this.lblRWait3T);
            this.pRWait3.Controls.Add(this.lblRWait3D);
            this.pRWait3.Controls.Add(this.btnRWait3);
            this.pRWait3.Location = new System.Drawing.Point(704, 7);
            this.pRWait3.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pRWait3.Name = "pRWait3";
            this.pRWait3.Size = new System.Drawing.Size(332, 132);
            this.pRWait3.TabIndex = 2;
            // 
            // lblRWait3T
            // 
            this.lblRWait3T.AutoEllipsis = true;
            this.lblRWait3T.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait3T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRWait3T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRWait3T.Location = new System.Drawing.Point(10, 7);
            this.lblRWait3T.Name = "lblRWait3T";
            this.lblRWait3T.Size = new System.Drawing.Size(310, 24);
            this.lblRWait3T.TabIndex = 0;
            this.lblRWait3T.Text = "B2 后盖翻转 · Z 回等待位";
            // 
            // lblRWait3D
            // 
            this.lblRWait3D.AutoEllipsis = true;
            this.lblRWait3D.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait3D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRWait3D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRWait3D.Location = new System.Drawing.Point(10, 32);
            this.lblRWait3D.Name = "lblRWait3D";
            this.lblRWait3D.Size = new System.Drawing.Size(310, 21);
            this.lblRWait3D.TabIndex = 1;
            this.lblRWait3D.Text = "右后盖翻转Z→B2Filp.WaitZ";
            // 
            // btnRWait3
            // 
            this.btnRWait3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRWait3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRWait3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRWait3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRWait3.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnRWait3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRWait3.Location = new System.Drawing.Point(10, 94);
            this.btnRWait3.Name = "btnRWait3";
            this.btnRWait3.Size = new System.Drawing.Size(310, 32);
            this.btnRWait3.TabIndex = 2;
            this.btnRWait3.Text = "回等待位";
            this.btnRWait3.UseVisualStyleBackColor = false;
            this.btnRWait3.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pRWait4
            // 
            this.pRWait4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRWait4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRWait4.Controls.Add(this.lblRWait4T);
            this.pRWait4.Controls.Add(this.lblRWait4D);
            this.pRWait4.Controls.Add(this.btnRWait4);
            this.pRWait4.Location = new System.Drawing.Point(1052, 7);
            this.pRWait4.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pRWait4.Name = "pRWait4";
            this.pRWait4.Size = new System.Drawing.Size(332, 132);
            this.pRWait4.TabIndex = 3;
            // 
            // lblRWait4T
            // 
            this.lblRWait4T.AutoEllipsis = true;
            this.lblRWait4T.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait4T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRWait4T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRWait4T.Location = new System.Drawing.Point(10, 7);
            this.lblRWait4T.Name = "lblRWait4T";
            this.lblRWait4T.Size = new System.Drawing.Size(310, 24);
            this.lblRWait4T.TabIndex = 0;
            this.lblRWait4T.Text = "B4 装珠 · Z 回等待位";
            // 
            // lblRWait4D
            // 
            this.lblRWait4D.AutoEllipsis = true;
            this.lblRWait4D.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait4D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRWait4D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRWait4D.Location = new System.Drawing.Point(10, 32);
            this.lblRWait4D.Name = "lblRWait4D";
            this.lblRWait4D.Size = new System.Drawing.Size(310, 21);
            this.lblRWait4D.TabIndex = 1;
            this.lblRWait4D.Text = "右装珠Z→B4Ball.WaitZ";
            // 
            // btnRWait4
            // 
            this.btnRWait4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRWait4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRWait4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRWait4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRWait4.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnRWait4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRWait4.Location = new System.Drawing.Point(10, 94);
            this.btnRWait4.Name = "btnRWait4";
            this.btnRWait4.Size = new System.Drawing.Size(310, 32);
            this.btnRWait4.TabIndex = 2;
            this.btnRWait4.Text = "回等待位";
            this.btnRWait4.UseVisualStyleBackColor = false;
            this.btnRWait4.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pRWait5
            // 
            this.pRWait5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRWait5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRWait5.Controls.Add(this.lblRWait5T);
            this.pRWait5.Controls.Add(this.lblRWait5D);
            this.pRWait5.Controls.Add(this.btnRWait5);
            this.pRWait5.Location = new System.Drawing.Point(8, 139);
            this.pRWait5.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pRWait5.Name = "pRWait5";
            this.pRWait5.Size = new System.Drawing.Size(332, 132);
            this.pRWait5.TabIndex = 4;
            // 
            // lblRWait5T
            // 
            this.lblRWait5T.AutoEllipsis = true;
            this.lblRWait5T.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait5T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRWait5T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRWait5T.Location = new System.Drawing.Point(10, 7);
            this.lblRWait5T.Name = "lblRWait5T";
            this.lblRWait5T.Size = new System.Drawing.Size(310, 24);
            this.lblRWait5T.TabIndex = 0;
            this.lblRWait5T.Text = "B5 组装底盖 · Z 回等待位";
            // 
            // lblRWait5D
            // 
            this.lblRWait5D.AutoEllipsis = true;
            this.lblRWait5D.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait5D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRWait5D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRWait5D.Location = new System.Drawing.Point(10, 32);
            this.lblRWait5D.Name = "lblRWait5D";
            this.lblRWait5D.Size = new System.Drawing.Size(310, 21);
            this.lblRWait5D.TabIndex = 1;
            this.lblRWait5D.Text = "右组装Z→B5Assembly.WaitZ";
            // 
            // btnRWait5
            // 
            this.btnRWait5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRWait5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRWait5.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRWait5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRWait5.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnRWait5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRWait5.Location = new System.Drawing.Point(10, 94);
            this.btnRWait5.Name = "btnRWait5";
            this.btnRWait5.Size = new System.Drawing.Size(310, 32);
            this.btnRWait5.TabIndex = 2;
            this.btnRWait5.Text = "回等待位";
            this.btnRWait5.UseVisualStyleBackColor = false;
            this.btnRWait5.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pRWait6
            // 
            this.pRWait6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRWait6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRWait6.Controls.Add(this.lblRWait6T);
            this.pRWait6.Controls.Add(this.lblRWait6D);
            this.pRWait6.Controls.Add(this.btnRWait6);
            this.pRWait6.Location = new System.Drawing.Point(356, 139);
            this.pRWait6.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pRWait6.Name = "pRWait6";
            this.pRWait6.Size = new System.Drawing.Size(332, 132);
            this.pRWait6.TabIndex = 5;
            // 
            // lblRWait6T
            // 
            this.lblRWait6T.AutoEllipsis = true;
            this.lblRWait6T.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait6T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRWait6T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRWait6T.Location = new System.Drawing.Point(10, 7);
            this.lblRWait6T.Name = "lblRWait6T";
            this.lblRWait6T.Size = new System.Drawing.Size(310, 24);
            this.lblRWait6T.TabIndex = 0;
            this.lblRWait6T.Text = "B6 组成涂胶 · Z 回等待位";
            // 
            // lblRWait6D
            // 
            this.lblRWait6D.AutoEllipsis = true;
            this.lblRWait6D.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait6D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRWait6D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRWait6D.Location = new System.Drawing.Point(10, 32);
            this.lblRWait6D.Name = "lblRWait6D";
            this.lblRWait6D.Size = new System.Drawing.Size(310, 21);
            this.lblRWait6D.TabIndex = 1;
            this.lblRWait6D.Text = "右点胶Z→B6Grease.WaitZ";
            // 
            // btnRWait6
            // 
            this.btnRWait6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRWait6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRWait6.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRWait6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRWait6.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnRWait6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRWait6.Location = new System.Drawing.Point(10, 94);
            this.btnRWait6.Name = "btnRWait6";
            this.btnRWait6.Size = new System.Drawing.Size(310, 32);
            this.btnRWait6.TabIndex = 2;
            this.btnRWait6.Text = "回等待位";
            this.btnRWait6.UseVisualStyleBackColor = false;
            this.btnRWait6.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pRWait7
            // 
            this.pRWait7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRWait7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRWait7.Controls.Add(this.lblRWait7T);
            this.pRWait7.Controls.Add(this.lblRWait7D);
            this.pRWait7.Controls.Add(this.btnRWait7);
            this.pRWait7.Location = new System.Drawing.Point(704, 139);
            this.pRWait7.Margin = new System.Windows.Forms.Padding(8, 7, 8, 7);
            this.pRWait7.Name = "pRWait7";
            this.pRWait7.Size = new System.Drawing.Size(332, 132);
            this.pRWait7.TabIndex = 6;
            // 
            // lblRWait7T
            // 
            this.lblRWait7T.AutoEllipsis = true;
            this.lblRWait7T.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait7T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRWait7T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRWait7T.Location = new System.Drawing.Point(10, 7);
            this.lblRWait7T.Name = "lblRWait7T";
            this.lblRWait7T.Size = new System.Drawing.Size(310, 24);
            this.lblRWait7T.TabIndex = 0;
            this.lblRWait7T.Text = "B8 半成品翻转 · Z 回等待位";
            // 
            // lblRWait7D
            // 
            this.lblRWait7D.AutoEllipsis = true;
            this.lblRWait7D.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait7D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRWait7D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRWait7D.Location = new System.Drawing.Point(10, 32);
            this.lblRWait7D.Name = "lblRWait7D";
            this.lblRWait7D.Size = new System.Drawing.Size(310, 21);
            this.lblRWait7D.TabIndex = 1;
            this.lblRWait7D.Text = "右半成品翻转Z→B8Filp.WaitZ";
            // 
            // btnRWait7
            // 
            this.btnRWait7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRWait7.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRWait7.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRWait7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRWait7.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnRWait7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRWait7.Location = new System.Drawing.Point(10, 94);
            this.btnRWait7.Name = "btnRWait7";
            this.btnRWait7.Size = new System.Drawing.Size(310, 32);
            this.btnRWait7.TabIndex = 2;
            this.btnRWait7.Text = "回等待位";
            this.btnRWait7.UseVisualStyleBackColor = false;
            this.btnRWait7.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // lblStatusRight
            // 
            this.lblStatusRight.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusRight.AutoEllipsis = true;
            this.lblStatusRight.BackColor = System.Drawing.Color.Transparent;
            this.lblStatusRight.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.lblStatusRight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(45)))), ((int)(((byte)(15)))));
            this.lblStatusRight.Location = new System.Drawing.Point(22, 633);
            this.lblStatusRight.Name = "lblStatusRight";
            this.lblStatusRight.Size = new System.Drawing.Size(1702, 27);
            this.lblStatusRight.TabIndex = 4;
            this.lblStatusRight.Text = "状态：就绪";
            // 
            // tabItem_QuickRight
            // 
            this.tabItem_QuickRight.AttachedControl = this.tabPage_QuickRight;
            this.tabItem_QuickRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(215)))), ((int)(((byte)(180)))));
            this.tabItem_QuickRight.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(242)))), ((int)(((byte)(228)))));
            this.tabItem_QuickRight.Name = "tabItem_QuickRight";
            this.tabItem_QuickRight.Text = "右工位（B 转盘 · 下料）▶";
            this.tabItem_QuickRight.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            // 
            // Control_QuickOpe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tabControl_Quick);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "Control_QuickOpe";
            this.Size = new System.Drawing.Size(1753, 698);
            this.Load += new System.EventHandler(this.Control_QuickOpe_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tabControl_Quick)).EndInit();
            this.tabControl_Quick.ResumeLayout(false);
            this.tabPage_QuickLeft.ResumeLayout(false);
            this.tabPage_QuickLeft.PerformLayout();
            this.flowPhotoLeft.ResumeLayout(false);
            this.pLPhoto1.ResumeLayout(false);
            this.pLPhoto2.ResumeLayout(false);
            this.pLPhoto3.ResumeLayout(false);
            this.pLTrayPhoto.ResumeLayout(false);
            this.pLTrayPhoto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLTray)).EndInit();
            this.flowWaitLeft.ResumeLayout(false);
            this.pLWait1.ResumeLayout(false);
            this.pLWait2.ResumeLayout(false);
            this.pLWait3.ResumeLayout(false);
            this.pLWait4.ResumeLayout(false);
            this.pLWait5.ResumeLayout(false);
            this.pLWait6.ResumeLayout(false);
            this.tabPage_QuickRight.ResumeLayout(false);
            this.tabPage_QuickRight.PerformLayout();
            this.flowPhotoRight.ResumeLayout(false);
            this.pRPhoto1.ResumeLayout(false);
            this.pRPhoto2.ResumeLayout(false);
            this.pRPhoto3.ResumeLayout(false);
            this.pRTrayPhoto.ResumeLayout(false);
            this.pRTrayPhoto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRTray)).EndInit();
            this.flowWaitRight.ResumeLayout(false);
            this.pRWait1.ResumeLayout(false);
            this.pRWait2.ResumeLayout(false);
            this.pRWait3.ResumeLayout(false);
            this.pRWait4.ResumeLayout(false);
            this.pRWait5.ResumeLayout(false);
            this.pRWait6.ResumeLayout(false);
            this.pRWait7.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
    }
}