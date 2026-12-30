namespace AttachMachine
{
    partial class Control_QuickOpe
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        //===== 2026-12-28 三次改版：按工位把「拍照 + 回待料位」合成一张工位卡（用户要求方便操作）——
        //      页签 1/2：每工位一张卡（A3/A4/A5/A6、B2/B4/B5/B6/B8），卡内底部按钮 = 该工位全部拍照位 + 一个「回待料位」；
        //      原独立「各工位等待位」分组取消（flowWaitLeft/flowWaitRight、lblGroupWait* 已删）;
        //      页签 3「左右 Tray 盘上料」：每吸嘴卡 = 到拍照位 + 回待料高度，Tray 拍照卡 + 三吸头回安全高度各自单卡；
        //      卡片仍 540×112、3 列一行，按钮按个数均分 516 宽（间隔 10）=====
        private DevComponents.DotNetBar.TabControlPanel tabPage_QuickLeft;
        private DevComponents.DotNetBar.TabItem tabItem_QuickLeft;
        private DevComponents.DotNetBar.TabControlPanel tabPage_QuickRight;
        private DevComponents.DotNetBar.TabItem tabItem_QuickRight;
        private DevComponents.DotNetBar.TabControlPanel tabPage_QuickTray;
        private DevComponents.DotNetBar.TabItem tabItem_QuickTray;
        private DevComponents.DotNetBar.TabControl tabControl_Quick;
        private System.Windows.Forms.Label lblGroupPhotoLeft;
        private System.Windows.Forms.Label lblNoteLeft;
        private System.Windows.Forms.Label lblStatusLeft;
        private System.Windows.Forms.Label lblGroupPhotoRight;
        private System.Windows.Forms.Label lblNoteRight;
        private System.Windows.Forms.Label lblStatusRight;
        private System.Windows.Forms.Label lblGroupTrayLeft;
        private System.Windows.Forms.Label lblGroupTrayRight;
        private System.Windows.Forms.Label lblNoteTray;
        private System.Windows.Forms.Label lblStatusTray;
        private System.Windows.Forms.FlowLayoutPanel flowPhotoLeft;
        private System.Windows.Forms.FlowLayoutPanel flowPhotoRight;
        private System.Windows.Forms.FlowLayoutPanel flowTrayLeft;
        private System.Windows.Forms.FlowLayoutPanel flowTrayRight;
        private System.Windows.Forms.Panel pLA3;
        private System.Windows.Forms.Label lblLA3T;
        private System.Windows.Forms.Label lblLA3D;
        private System.Windows.Forms.Button btnLA3Cam;
        private System.Windows.Forms.Button btnLA3Wait;
        private System.Windows.Forms.Panel pLA4;
        private System.Windows.Forms.Label lblLA4T;
        private System.Windows.Forms.Label lblLA4D;
        private System.Windows.Forms.Button btnLA4FeedCam;
        private System.Windows.Forms.Button btnLA4CheckCam;
        private System.Windows.Forms.Button btnLA4Wait;
        private System.Windows.Forms.Panel pLA5;
        private System.Windows.Forms.Label lblLA5T;
        private System.Windows.Forms.Label lblLA5D;
        private System.Windows.Forms.Button btnLA5UpCam;
        private System.Windows.Forms.Button btnLA5DownCam;
        private System.Windows.Forms.Button btnLA5Wait;
        private System.Windows.Forms.Panel pLA6;
        private System.Windows.Forms.Label lblLA6T;
        private System.Windows.Forms.Label lblLA6D;
        private System.Windows.Forms.Button btnLA6Cam;
        private System.Windows.Forms.Button btnLA6Wait;
        private System.Windows.Forms.Panel pRB2;
        private System.Windows.Forms.Label lblRB2T;
        private System.Windows.Forms.Label lblRB2D;
        private System.Windows.Forms.Button btnRB2Wait;
        private System.Windows.Forms.Panel pRB4;
        private System.Windows.Forms.Label lblRB4T;
        private System.Windows.Forms.Label lblRB4D;
        private System.Windows.Forms.Button btnRB4FeedCam;
        private System.Windows.Forms.Button btnRB4GuidCam;
        private System.Windows.Forms.Button btnRB4CheckCam;
        private System.Windows.Forms.Button btnRB4Wait;
        private System.Windows.Forms.Panel pRB5;
        private System.Windows.Forms.Label lblRB5T;
        private System.Windows.Forms.Label lblRB5D;
        private System.Windows.Forms.Button btnRB5UpCam;
        private System.Windows.Forms.Button btnRB5DownCam;
        private System.Windows.Forms.Button btnRB5Wait;
        private System.Windows.Forms.Panel pRB6;
        private System.Windows.Forms.Label lblRB6T;
        private System.Windows.Forms.Label lblRB6D;
        private System.Windows.Forms.Button btnRB6Cam;
        private System.Windows.Forms.Button btnRB6Wait;
        private System.Windows.Forms.Panel pRB8;
        private System.Windows.Forms.Label lblRB8T;
        private System.Windows.Forms.Label lblRB8D;
        private System.Windows.Forms.Button btnRB8Wait;
        private System.Windows.Forms.Panel pLTray1;
        private System.Windows.Forms.Label lblLTray1T;
        private System.Windows.Forms.Label lblLTray1D;
        private System.Windows.Forms.Button btnLTray1;
        private System.Windows.Forms.Button btnLTray1Wait;
        private System.Windows.Forms.Panel pLTray2;
        private System.Windows.Forms.Label lblLTray2T;
        private System.Windows.Forms.Label lblLTray2D;
        private System.Windows.Forms.Button btnLTray2;
        private System.Windows.Forms.Button btnLTray2Wait;
        private System.Windows.Forms.Panel pLTray3;
        private System.Windows.Forms.Label lblLTray3T;
        private System.Windows.Forms.Label lblLTray3D;
        private System.Windows.Forms.Button btnLTray3;
        private System.Windows.Forms.Button btnLTray3Wait;
        private System.Windows.Forms.Panel pLTrayPhoto;
        private System.Windows.Forms.Label lblLTrayPhotoT;
        private System.Windows.Forms.Label lblLTrayPhotoD;
        private System.Windows.Forms.ComboBox cmbLTray;
        private System.Windows.Forms.NumericUpDown numLTray;
        private System.Windows.Forms.Label lblLTrayCell;
        private System.Windows.Forms.Button btnLTrayPhoto;
        private System.Windows.Forms.Panel pLTraySafe;
        private System.Windows.Forms.Label lblLTraySafeT;
        private System.Windows.Forms.Label lblLTraySafeD;
        private System.Windows.Forms.Button btnLTraySafe;
        private System.Windows.Forms.Panel pRTray1;
        private System.Windows.Forms.Label lblRTray1T;
        private System.Windows.Forms.Label lblRTray1D;
        private System.Windows.Forms.Button btnRTray1;
        private System.Windows.Forms.Button btnRTray1Wait;
        private System.Windows.Forms.Panel pRTray2;
        private System.Windows.Forms.Label lblRTray2T;
        private System.Windows.Forms.Label lblRTray2D;
        private System.Windows.Forms.Button btnRTray2;
        private System.Windows.Forms.Button btnRTray2Wait;
        private System.Windows.Forms.Panel pRTray3;
        private System.Windows.Forms.Label lblRTray3T;
        private System.Windows.Forms.Label lblRTray3D;
        private System.Windows.Forms.Button btnRTray3;
        private System.Windows.Forms.Button btnRTray3Wait;
        private System.Windows.Forms.Panel pRTrayPhoto;
        private System.Windows.Forms.Label lblRTrayPhotoT;
        private System.Windows.Forms.Label lblRTrayPhotoD;
        private System.Windows.Forms.ComboBox cmbRTray;
        private System.Windows.Forms.NumericUpDown numRTray;
        private System.Windows.Forms.Label lblRTrayCell;
        private System.Windows.Forms.Button btnRTrayPhoto;
        private System.Windows.Forms.Panel pRTraySafe;
        private System.Windows.Forms.Label lblRTraySafeT;
        private System.Windows.Forms.Label lblRTraySafeD;
        private System.Windows.Forms.Button btnRTraySafe;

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
            this.tabPage_QuickTray = new DevComponents.DotNetBar.TabControlPanel();
            this.lblGroupTrayLeft = new System.Windows.Forms.Label();
            this.flowTrayLeft = new System.Windows.Forms.FlowLayoutPanel();
            this.pLTray1 = new System.Windows.Forms.Panel();
            this.lblLTray1T = new System.Windows.Forms.Label();
            this.lblLTray1D = new System.Windows.Forms.Label();
            this.btnLTray1 = new System.Windows.Forms.Button();
            this.btnLTray1Wait = new System.Windows.Forms.Button();
            this.pLTray2 = new System.Windows.Forms.Panel();
            this.lblLTray2T = new System.Windows.Forms.Label();
            this.lblLTray2D = new System.Windows.Forms.Label();
            this.btnLTray2 = new System.Windows.Forms.Button();
            this.btnLTray2Wait = new System.Windows.Forms.Button();
            this.pLTray3 = new System.Windows.Forms.Panel();
            this.lblLTray3T = new System.Windows.Forms.Label();
            this.lblLTray3D = new System.Windows.Forms.Label();
            this.btnLTray3 = new System.Windows.Forms.Button();
            this.btnLTray3Wait = new System.Windows.Forms.Button();
            this.pLTrayPhoto = new System.Windows.Forms.Panel();
            this.lblLTrayPhotoT = new System.Windows.Forms.Label();
            this.lblLTrayPhotoD = new System.Windows.Forms.Label();
            this.cmbLTray = new System.Windows.Forms.ComboBox();
            this.lblLTrayCell = new System.Windows.Forms.Label();
            this.numLTray = new System.Windows.Forms.NumericUpDown();
            this.btnLTrayPhoto = new System.Windows.Forms.Button();
            this.pLTraySafe = new System.Windows.Forms.Panel();
            this.lblLTraySafeT = new System.Windows.Forms.Label();
            this.lblLTraySafeD = new System.Windows.Forms.Label();
            this.btnLTraySafe = new System.Windows.Forms.Button();
            this.lblGroupTrayRight = new System.Windows.Forms.Label();
            this.flowTrayRight = new System.Windows.Forms.FlowLayoutPanel();
            this.pRTray1 = new System.Windows.Forms.Panel();
            this.lblRTray1T = new System.Windows.Forms.Label();
            this.lblRTray1D = new System.Windows.Forms.Label();
            this.btnRTray1 = new System.Windows.Forms.Button();
            this.btnRTray1Wait = new System.Windows.Forms.Button();
            this.pRTray2 = new System.Windows.Forms.Panel();
            this.lblRTray2T = new System.Windows.Forms.Label();
            this.lblRTray2D = new System.Windows.Forms.Label();
            this.btnRTray2 = new System.Windows.Forms.Button();
            this.btnRTray2Wait = new System.Windows.Forms.Button();
            this.pRTray3 = new System.Windows.Forms.Panel();
            this.lblRTray3T = new System.Windows.Forms.Label();
            this.lblRTray3D = new System.Windows.Forms.Label();
            this.btnRTray3 = new System.Windows.Forms.Button();
            this.btnRTray3Wait = new System.Windows.Forms.Button();
            this.pRTrayPhoto = new System.Windows.Forms.Panel();
            this.lblRTrayPhotoT = new System.Windows.Forms.Label();
            this.lblRTrayPhotoD = new System.Windows.Forms.Label();
            this.cmbRTray = new System.Windows.Forms.ComboBox();
            this.lblRTrayCell = new System.Windows.Forms.Label();
            this.numRTray = new System.Windows.Forms.NumericUpDown();
            this.btnRTrayPhoto = new System.Windows.Forms.Button();
            this.pRTraySafe = new System.Windows.Forms.Panel();
            this.lblRTraySafeT = new System.Windows.Forms.Label();
            this.lblRTraySafeD = new System.Windows.Forms.Label();
            this.btnRTraySafe = new System.Windows.Forms.Button();
            this.lblNoteTray = new System.Windows.Forms.Label();
            this.lblStatusTray = new System.Windows.Forms.Label();
            this.tabItem_QuickTray = new DevComponents.DotNetBar.TabItem(this.components);
            this.tabPage_QuickRight = new DevComponents.DotNetBar.TabControlPanel();
            this.lblGroupPhotoRight = new System.Windows.Forms.Label();
            this.flowPhotoRight = new System.Windows.Forms.FlowLayoutPanel();
            this.pRB2 = new System.Windows.Forms.Panel();
            this.lblRB2T = new System.Windows.Forms.Label();
            this.lblRB2D = new System.Windows.Forms.Label();
            this.btnRB2Wait = new System.Windows.Forms.Button();
            this.pRB4 = new System.Windows.Forms.Panel();
            this.lblRB4T = new System.Windows.Forms.Label();
            this.lblRB4D = new System.Windows.Forms.Label();
            this.btnRB4FeedCam = new System.Windows.Forms.Button();
            this.btnRB4GuidCam = new System.Windows.Forms.Button();
            this.btnRB4CheckCam = new System.Windows.Forms.Button();
            this.btnRB4Wait = new System.Windows.Forms.Button();
            this.pRB5 = new System.Windows.Forms.Panel();
            this.lblRB5T = new System.Windows.Forms.Label();
            this.lblRB5D = new System.Windows.Forms.Label();
            this.btnRB5UpCam = new System.Windows.Forms.Button();
            this.btnRB5DownCam = new System.Windows.Forms.Button();
            this.btnRB5Wait = new System.Windows.Forms.Button();
            this.pRB6 = new System.Windows.Forms.Panel();
            this.lblRB6T = new System.Windows.Forms.Label();
            this.lblRB6D = new System.Windows.Forms.Label();
            this.btnRB6Cam = new System.Windows.Forms.Button();
            this.btnRB6Wait = new System.Windows.Forms.Button();
            this.pRB8 = new System.Windows.Forms.Panel();
            this.lblRB8T = new System.Windows.Forms.Label();
            this.lblRB8D = new System.Windows.Forms.Label();
            this.btnRB8Wait = new System.Windows.Forms.Button();
            this.lblNoteRight = new System.Windows.Forms.Label();
            this.lblStatusRight = new System.Windows.Forms.Label();
            this.tabItem_QuickRight = new DevComponents.DotNetBar.TabItem(this.components);
            this.tabPage_QuickLeft = new DevComponents.DotNetBar.TabControlPanel();
            this.lblGroupPhotoLeft = new System.Windows.Forms.Label();
            this.flowPhotoLeft = new System.Windows.Forms.FlowLayoutPanel();
            this.pLA3 = new System.Windows.Forms.Panel();
            this.lblLA3T = new System.Windows.Forms.Label();
            this.lblLA3D = new System.Windows.Forms.Label();
            this.btnLA3Cam = new System.Windows.Forms.Button();
            this.btnLA3Wait = new System.Windows.Forms.Button();
            this.pLA4 = new System.Windows.Forms.Panel();
            this.lblLA4T = new System.Windows.Forms.Label();
            this.lblLA4D = new System.Windows.Forms.Label();
            this.btnLA4FeedCam = new System.Windows.Forms.Button();
            this.btnLA4CheckCam = new System.Windows.Forms.Button();
            this.btnLA4Wait = new System.Windows.Forms.Button();
            this.pLA5 = new System.Windows.Forms.Panel();
            this.lblLA5T = new System.Windows.Forms.Label();
            this.lblLA5D = new System.Windows.Forms.Label();
            this.btnLA5UpCam = new System.Windows.Forms.Button();
            this.btnLA5DownCam = new System.Windows.Forms.Button();
            this.btnLA5Wait = new System.Windows.Forms.Button();
            this.pLA6 = new System.Windows.Forms.Panel();
            this.lblLA6T = new System.Windows.Forms.Label();
            this.lblLA6D = new System.Windows.Forms.Label();
            this.btnLA6Cam = new System.Windows.Forms.Button();
            this.btnLA6Wait = new System.Windows.Forms.Button();
            this.lblNoteLeft = new System.Windows.Forms.Label();
            this.lblStatusLeft = new System.Windows.Forms.Label();
            this.tabItem_QuickLeft = new DevComponents.DotNetBar.TabItem(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.tabControl_Quick)).BeginInit();
            this.tabControl_Quick.SuspendLayout();
            this.tabPage_QuickTray.SuspendLayout();
            this.flowTrayLeft.SuspendLayout();
            this.pLTray1.SuspendLayout();
            this.pLTray2.SuspendLayout();
            this.pLTray3.SuspendLayout();
            this.pLTrayPhoto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLTray)).BeginInit();
            this.pLTraySafe.SuspendLayout();
            this.flowTrayRight.SuspendLayout();
            this.pRTray1.SuspendLayout();
            this.pRTray2.SuspendLayout();
            this.pRTray3.SuspendLayout();
            this.pRTrayPhoto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRTray)).BeginInit();
            this.pRTraySafe.SuspendLayout();
            this.tabPage_QuickRight.SuspendLayout();
            this.flowPhotoRight.SuspendLayout();
            this.pRB2.SuspendLayout();
            this.pRB4.SuspendLayout();
            this.pRB5.SuspendLayout();
            this.pRB6.SuspendLayout();
            this.pRB8.SuspendLayout();
            this.tabPage_QuickLeft.SuspendLayout();
            this.flowPhotoLeft.SuspendLayout();
            this.pLA3.SuspendLayout();
            this.pLA4.SuspendLayout();
            this.pLA5.SuspendLayout();
            this.pLA6.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl_Quick
            // 
            this.tabControl_Quick.BackColor = System.Drawing.Color.White;
            this.tabControl_Quick.CanReorderTabs = false;
            this.tabControl_Quick.Controls.Add(this.tabPage_QuickRight);
            this.tabControl_Quick.Controls.Add(this.tabPage_QuickLeft);
            this.tabControl_Quick.Controls.Add(this.tabPage_QuickTray);
            this.tabControl_Quick.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl_Quick.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.tabControl_Quick.Location = new System.Drawing.Point(0, 0);
            this.tabControl_Quick.Name = "tabControl_Quick";
            this.tabControl_Quick.SelectedTabFont = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold);
            this.tabControl_Quick.SelectedTabIndex = 0;
            this.tabControl_Quick.Size = new System.Drawing.Size(1753, 698);
            this.tabControl_Quick.TabIndex = 0;
            this.tabControl_Quick.TabLayoutType = DevComponents.DotNetBar.eTabLayoutType.FixedWithNavigationBox;
            this.tabControl_Quick.Tabs.Add(this.tabItem_QuickLeft);
            this.tabControl_Quick.Tabs.Add(this.tabItem_QuickRight);
            this.tabControl_Quick.Tabs.Add(this.tabItem_QuickTray);
            this.tabControl_Quick.Text = "快捷操作";
            // 
            // tabPage_QuickTray
            // 
            this.tabPage_QuickTray.Controls.Add(this.lblGroupTrayLeft);
            this.tabPage_QuickTray.Controls.Add(this.flowTrayLeft);
            this.tabPage_QuickTray.Controls.Add(this.lblGroupTrayRight);
            this.tabPage_QuickTray.Controls.Add(this.flowTrayRight);
            this.tabPage_QuickTray.Controls.Add(this.lblNoteTray);
            this.tabPage_QuickTray.Controls.Add(this.lblStatusTray);
            this.tabPage_QuickTray.DisabledBackColor = System.Drawing.Color.Empty;
            this.tabPage_QuickTray.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPage_QuickTray.Location = new System.Drawing.Point(0, 36);
            this.tabPage_QuickTray.Name = "tabPage_QuickTray";
            this.tabPage_QuickTray.Padding = new System.Windows.Forms.Padding(1);
            this.tabPage_QuickTray.Size = new System.Drawing.Size(1753, 662);
            this.tabPage_QuickTray.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(215)))), ((int)(((byte)(228)))));
            this.tabPage_QuickTray.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(248)))));
            this.tabPage_QuickTray.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.tabPage_QuickTray.Style.BorderSide = ((DevComponents.DotNetBar.eBorderSide)(((DevComponents.DotNetBar.eBorderSide.Left | DevComponents.DotNetBar.eBorderSide.Right) 
            | DevComponents.DotNetBar.eBorderSide.Bottom)));
            this.tabPage_QuickTray.Style.GradientAngle = -90;
            this.tabPage_QuickTray.TabIndex = 2;
            this.tabPage_QuickTray.TabItem = this.tabItem_QuickTray;
            // 
            // lblGroupTrayLeft
            // 
            this.lblGroupTrayLeft.AutoSize = true;
            this.lblGroupTrayLeft.BackColor = System.Drawing.Color.Transparent;
            this.lblGroupTrayLeft.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold);
            this.lblGroupTrayLeft.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblGroupTrayLeft.Location = new System.Drawing.Point(22, 8);
            this.lblGroupTrayLeft.Name = "lblGroupTrayLeft";
            this.lblGroupTrayLeft.Size = new System.Drawing.Size(1198, 31);
            this.lblGroupTrayLeft.TabIndex = 0;
            this.lblGroupTrayLeft.Text = "一、A 侧 Tray 盘上料（左搬运三吸头）：下相机拍照 + 各吸头回待料高度 + Tray 盘拍照 + 三吸头回安全高度";
            // 
            // flowTrayLeft
            // 
            this.flowTrayLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.flowTrayLeft.Controls.Add(this.pLTray1);
            this.flowTrayLeft.Controls.Add(this.pLTray2);
            this.flowTrayLeft.Controls.Add(this.pLTray3);
            this.flowTrayLeft.Controls.Add(this.pLTrayPhoto);
            this.flowTrayLeft.Controls.Add(this.pLTraySafe);
            this.flowTrayLeft.Location = new System.Drawing.Point(20, 42);
            this.flowTrayLeft.Name = "flowTrayLeft";
            this.flowTrayLeft.Size = new System.Drawing.Size(1700, 250);
            this.flowTrayLeft.TabIndex = 1;
            // 
            // pLTray1
            // 
            this.pLTray1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLTray1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLTray1.Controls.Add(this.lblLTray1T);
            this.pLTray1.Controls.Add(this.lblLTray1D);
            this.pLTray1.Controls.Add(this.btnLTray1);
            this.pLTray1.Controls.Add(this.btnLTray1Wait);
            this.pLTray1.Location = new System.Drawing.Point(7, 6);
            this.pLTray1.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLTray1.Name = "pLTray1";
            this.pLTray1.Size = new System.Drawing.Size(540, 105);
            this.pLTray1.TabIndex = 0;
            // 
            // lblLTray1T
            // 
            this.lblLTray1T.AutoEllipsis = true;
            this.lblLTray1T.BackColor = System.Drawing.Color.Transparent;
            this.lblLTray1T.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblLTray1T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLTray1T.Location = new System.Drawing.Point(12, 5);
            this.lblLTray1T.Name = "lblLTray1T";
            this.lblLTray1T.Size = new System.Drawing.Size(516, 24);
            this.lblLTray1T.TabIndex = 0;
            this.lblLTray1T.Text = "A1 上料 · 1号外壳夹爪（左搬运Z2）";
            // 
            // lblLTray1D
            // 
            this.lblLTray1D.AutoEllipsis = true;
            this.lblLTray1D.BackColor = System.Drawing.Color.Transparent;
            this.lblLTray1D.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.lblLTray1D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLTray1D.Location = new System.Drawing.Point(12, 31);
            this.lblLTray1D.Name = "lblLTray1D";
            this.lblLTray1D.Size = new System.Drawing.Size(516, 20);
            this.lblLTray1D.TabIndex = 1;
            this.lblLTray1D.Text = "拍照 X/Y→LShellR，Z/R→FeedDownPhoto[1]；待料 Z→GripLeftWaitZ";
            // 
            // btnLTray1
            // 
            this.btnLTray1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLTray1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLTray1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLTray1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLTray1.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnLTray1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLTray1.Location = new System.Drawing.Point(12, 64);
            this.btnLTray1.Name = "btnLTray1";
            this.btnLTray1.Size = new System.Drawing.Size(253, 36);
            this.btnLTray1.TabIndex = 2;
            this.btnLTray1.Text = "到拍照位";
            this.btnLTray1.UseVisualStyleBackColor = false;
            this.btnLTray1.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // btnLTray1Wait
            // 
            this.btnLTray1Wait.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLTray1Wait.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLTray1Wait.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLTray1Wait.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLTray1Wait.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnLTray1Wait.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLTray1Wait.Location = new System.Drawing.Point(275, 64);
            this.btnLTray1Wait.Name = "btnLTray1Wait";
            this.btnLTray1Wait.Size = new System.Drawing.Size(253, 36);
            this.btnLTray1Wait.TabIndex = 3;
            this.btnLTray1Wait.Text = "回待料高度";
            this.btnLTray1Wait.UseVisualStyleBackColor = false;
            this.btnLTray1Wait.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pLTray2
            // 
            this.pLTray2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLTray2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLTray2.Controls.Add(this.lblLTray2T);
            this.pLTray2.Controls.Add(this.lblLTray2D);
            this.pLTray2.Controls.Add(this.btnLTray2);
            this.pLTray2.Controls.Add(this.btnLTray2Wait);
            this.pLTray2.Location = new System.Drawing.Point(561, 6);
            this.pLTray2.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLTray2.Name = "pLTray2";
            this.pLTray2.Size = new System.Drawing.Size(540, 112);
            this.pLTray2.TabIndex = 1;
            // 
            // lblLTray2T
            // 
            this.lblLTray2T.AutoEllipsis = true;
            this.lblLTray2T.BackColor = System.Drawing.Color.Transparent;
            this.lblLTray2T.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblLTray2T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLTray2T.Location = new System.Drawing.Point(12, 5);
            this.lblLTray2T.Name = "lblLTray2T";
            this.lblLTray2T.Size = new System.Drawing.Size(516, 24);
            this.lblLTray2T.TabIndex = 0;
            this.lblLTray2T.Text = "A1 上料 · 2号G2吸头（左搬运Z3）";
            // 
            // lblLTray2D
            // 
            this.lblLTray2D.AutoEllipsis = true;
            this.lblLTray2D.BackColor = System.Drawing.Color.Transparent;
            this.lblLTray2D.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.lblLTray2D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLTray2D.Location = new System.Drawing.Point(12, 31);
            this.lblLTray2D.Name = "lblLTray2D";
            this.lblLTray2D.Size = new System.Drawing.Size(516, 20);
            this.lblLTray2D.TabIndex = 1;
            this.lblLTray2D.Text = "拍照 X/Y→LG2R，Z/R→FeedDownPhoto[2]；待料 Z→G2TipWaitZ";
            // 
            // btnLTray2
            // 
            this.btnLTray2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLTray2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLTray2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLTray2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLTray2.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnLTray2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLTray2.Location = new System.Drawing.Point(12, 64);
            this.btnLTray2.Name = "btnLTray2";
            this.btnLTray2.Size = new System.Drawing.Size(253, 36);
            this.btnLTray2.TabIndex = 2;
            this.btnLTray2.Text = "到拍照位";
            this.btnLTray2.UseVisualStyleBackColor = false;
            this.btnLTray2.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // btnLTray2Wait
            // 
            this.btnLTray2Wait.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLTray2Wait.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLTray2Wait.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLTray2Wait.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLTray2Wait.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnLTray2Wait.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLTray2Wait.Location = new System.Drawing.Point(275, 64);
            this.btnLTray2Wait.Name = "btnLTray2Wait";
            this.btnLTray2Wait.Size = new System.Drawing.Size(253, 36);
            this.btnLTray2Wait.TabIndex = 3;
            this.btnLTray2Wait.Text = "回待料高度";
            this.btnLTray2Wait.UseVisualStyleBackColor = false;
            this.btnLTray2Wait.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pLTray3
            // 
            this.pLTray3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLTray3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLTray3.Controls.Add(this.lblLTray3T);
            this.pLTray3.Controls.Add(this.lblLTray3D);
            this.pLTray3.Controls.Add(this.btnLTray3);
            this.pLTray3.Controls.Add(this.btnLTray3Wait);
            this.pLTray3.Location = new System.Drawing.Point(1115, 6);
            this.pLTray3.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLTray3.Name = "pLTray3";
            this.pLTray3.Size = new System.Drawing.Size(540, 112);
            this.pLTray3.TabIndex = 2;
            // 
            // lblLTray3T
            // 
            this.lblLTray3T.AutoEllipsis = true;
            this.lblLTray3T.BackColor = System.Drawing.Color.Transparent;
            this.lblLTray3T.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblLTray3T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLTray3T.Location = new System.Drawing.Point(12, 5);
            this.lblLTray3T.Name = "lblLTray3T";
            this.lblLTray3T.Size = new System.Drawing.Size(516, 24);
            this.lblLTray3T.TabIndex = 0;
            this.lblLTray3T.Text = "A1 上料 · 3号G3吸头（左搬运Z4）";
            // 
            // lblLTray3D
            // 
            this.lblLTray3D.AutoEllipsis = true;
            this.lblLTray3D.BackColor = System.Drawing.Color.Transparent;
            this.lblLTray3D.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.lblLTray3D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLTray3D.Location = new System.Drawing.Point(12, 31);
            this.lblLTray3D.Name = "lblLTray3D";
            this.lblLTray3D.Size = new System.Drawing.Size(516, 20);
            this.lblLTray3D.TabIndex = 1;
            this.lblLTray3D.Text = "拍照 X/Y→LG3R，Z/R→FeedDownPhoto[3]；待料 Z→LensTipWaitZ";
            // 
            // btnLTray3
            // 
            this.btnLTray3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLTray3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLTray3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLTray3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLTray3.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnLTray3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLTray3.Location = new System.Drawing.Point(12, 64);
            this.btnLTray3.Name = "btnLTray3";
            this.btnLTray3.Size = new System.Drawing.Size(253, 36);
            this.btnLTray3.TabIndex = 2;
            this.btnLTray3.Text = "到拍照位";
            this.btnLTray3.UseVisualStyleBackColor = false;
            this.btnLTray3.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // btnLTray3Wait
            // 
            this.btnLTray3Wait.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLTray3Wait.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLTray3Wait.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLTray3Wait.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLTray3Wait.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnLTray3Wait.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLTray3Wait.Location = new System.Drawing.Point(275, 64);
            this.btnLTray3Wait.Name = "btnLTray3Wait";
            this.btnLTray3Wait.Size = new System.Drawing.Size(253, 36);
            this.btnLTray3Wait.TabIndex = 3;
            this.btnLTray3Wait.Text = "回待料高度";
            this.btnLTray3Wait.UseVisualStyleBackColor = false;
            this.btnLTray3Wait.Click += new System.EventHandler(this.ShortcutButton_Click);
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
            this.pLTrayPhoto.Location = new System.Drawing.Point(7, 130);
            this.pLTrayPhoto.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLTrayPhoto.Name = "pLTrayPhoto";
            this.pLTrayPhoto.Size = new System.Drawing.Size(540, 119);
            this.pLTrayPhoto.TabIndex = 3;
            // 
            // lblLTrayPhotoT
            // 
            this.lblLTrayPhotoT.AutoEllipsis = true;
            this.lblLTrayPhotoT.BackColor = System.Drawing.Color.Transparent;
            this.lblLTrayPhotoT.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblLTrayPhotoT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLTrayPhotoT.Location = new System.Drawing.Point(12, 5);
            this.lblLTrayPhotoT.Name = "lblLTrayPhotoT";
            this.lblLTrayPhotoT.Size = new System.Drawing.Size(516, 24);
            this.lblLTrayPhotoT.TabIndex = 0;
            this.lblLTrayPhotoT.Text = "拍照 Tray 盘（左搬运Z1 · 选Tray+穴位）";
            // 
            // lblLTrayPhotoD
            // 
            this.lblLTrayPhotoD.AutoEllipsis = true;
            this.lblLTrayPhotoD.BackColor = System.Drawing.Color.Transparent;
            this.lblLTrayPhotoD.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLTrayPhotoD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLTrayPhotoD.Location = new System.Drawing.Point(12, 27);
            this.lblLTrayPhotoD.Name = "lblLTrayPhotoD";
            this.lblLTrayPhotoD.Size = new System.Drawing.Size(516, 18);
            this.lblLTrayPhotoD.TabIndex = 1;
            this.lblLTrayPhotoD.Text = "先X/Y到穴位拍照位，再Z到拍照Z";
            // 
            // cmbLTray
            // 
            this.cmbLTray.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLTray.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.cmbLTray.FormattingEnabled = true;
            this.cmbLTray.Items.AddRange(new object[] {
            "外壳Tray（A1上料）",
            "镜头Tray（G2基准）",
            "镜头Tray（G3基准）"});
            this.cmbLTray.Location = new System.Drawing.Point(12, 46);
            this.cmbLTray.Name = "cmbLTray";
            this.cmbLTray.Size = new System.Drawing.Size(380, 29);
            this.cmbLTray.TabIndex = 2;
            // 
            // lblLTrayCell
            // 
            this.lblLTrayCell.AutoSize = true;
            this.lblLTrayCell.BackColor = System.Drawing.Color.Transparent;
            this.lblLTrayCell.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.lblLTrayCell.Location = new System.Drawing.Point(400, 52);
            this.lblLTrayCell.Name = "lblLTrayCell";
            this.lblLTrayCell.Size = new System.Drawing.Size(42, 21);
            this.lblLTrayCell.TabIndex = 3;
            this.lblLTrayCell.Text = "穴位";
            // 
            // numLTray
            // 
            this.numLTray.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.numLTray.Location = new System.Drawing.Point(434, 44);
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
            this.numLTray.Size = new System.Drawing.Size(58, 29);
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
            this.btnLTrayPhoto.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnLTrayPhoto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLTrayPhoto.Location = new System.Drawing.Point(12, 78);
            this.btnLTrayPhoto.Name = "btnLTrayPhoto";
            this.btnLTrayPhoto.Size = new System.Drawing.Size(516, 33);
            this.btnLTrayPhoto.TabIndex = 5;
            this.btnLTrayPhoto.Text = "一键到Tray拍照位";
            this.btnLTrayPhoto.UseVisualStyleBackColor = false;
            this.btnLTrayPhoto.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pLTraySafe
            // 
            this.pLTraySafe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLTraySafe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLTraySafe.Controls.Add(this.lblLTraySafeT);
            this.pLTraySafe.Controls.Add(this.lblLTraySafeD);
            this.pLTraySafe.Controls.Add(this.btnLTraySafe);
            this.pLTraySafe.Location = new System.Drawing.Point(561, 130);
            this.pLTraySafe.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLTraySafe.Name = "pLTraySafe";
            this.pLTraySafe.Size = new System.Drawing.Size(540, 112);
            this.pLTraySafe.TabIndex = 4;
            // 
            // lblLTraySafeT
            // 
            this.lblLTraySafeT.AutoEllipsis = true;
            this.lblLTraySafeT.BackColor = System.Drawing.Color.Transparent;
            this.lblLTraySafeT.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblLTraySafeT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLTraySafeT.Location = new System.Drawing.Point(12, 5);
            this.lblLTraySafeT.Name = "lblLTraySafeT";
            this.lblLTraySafeT.Size = new System.Drawing.Size(516, 24);
            this.lblLTraySafeT.TabIndex = 0;
            this.lblLTraySafeT.Text = "A1 上料搬运 · 三吸头回安全高度";
            // 
            // lblLTraySafeD
            // 
            this.lblLTraySafeD.AutoEllipsis = true;
            this.lblLTraySafeD.BackColor = System.Drawing.Color.Transparent;
            this.lblLTraySafeD.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.lblLTraySafeD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLTraySafeD.Location = new System.Drawing.Point(12, 31);
            this.lblLTraySafeD.Name = "lblLTraySafeD";
            this.lblLTraySafeD.Size = new System.Drawing.Size(516, 20);
            this.lblLTraySafeD.TabIndex = 1;
            this.lblLTraySafeD.Text = "Z2/Z3/Z4→安全高度(GripLeftSafeZ等)";
            // 
            // btnLTraySafe
            // 
            this.btnLTraySafe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLTraySafe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLTraySafe.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLTraySafe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLTraySafe.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnLTraySafe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLTraySafe.Location = new System.Drawing.Point(12, 68);
            this.btnLTraySafe.Name = "btnLTraySafe";
            this.btnLTraySafe.Size = new System.Drawing.Size(516, 36);
            this.btnLTraySafe.TabIndex = 2;
            this.btnLTraySafe.Text = "回安全高度";
            this.btnLTraySafe.UseVisualStyleBackColor = false;
            this.btnLTraySafe.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // lblGroupTrayRight
            // 
            this.lblGroupTrayRight.AutoSize = true;
            this.lblGroupTrayRight.BackColor = System.Drawing.Color.Transparent;
            this.lblGroupTrayRight.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold);
            this.lblGroupTrayRight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblGroupTrayRight.Location = new System.Drawing.Point(22, 298);
            this.lblGroupTrayRight.Name = "lblGroupTrayRight";
            this.lblGroupTrayRight.Size = new System.Drawing.Size(1196, 31);
            this.lblGroupTrayRight.TabIndex = 2;
            this.lblGroupTrayRight.Text = "二、B 侧 Tray 盘下料（右搬运三吸头）：下相机拍照 + 各吸头回待料高度 + Tray 盘拍照 + 三吸头回安全高度";
            // 
            // flowTrayRight
            // 
            this.flowTrayRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.flowTrayRight.Controls.Add(this.pRTray1);
            this.flowTrayRight.Controls.Add(this.pRTray2);
            this.flowTrayRight.Controls.Add(this.pRTray3);
            this.flowTrayRight.Controls.Add(this.pRTrayPhoto);
            this.flowTrayRight.Controls.Add(this.pRTraySafe);
            this.flowTrayRight.Location = new System.Drawing.Point(20, 332);
            this.flowTrayRight.Name = "flowTrayRight";
            this.flowTrayRight.Size = new System.Drawing.Size(1700, 266);
            this.flowTrayRight.TabIndex = 3;
            // 
            // pRTray1
            // 
            this.pRTray1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRTray1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRTray1.Controls.Add(this.lblRTray1T);
            this.pRTray1.Controls.Add(this.lblRTray1D);
            this.pRTray1.Controls.Add(this.btnRTray1);
            this.pRTray1.Controls.Add(this.btnRTray1Wait);
            this.pRTray1.Location = new System.Drawing.Point(7, 6);
            this.pRTray1.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRTray1.Name = "pRTray1";
            this.pRTray1.Size = new System.Drawing.Size(540, 112);
            this.pRTray1.TabIndex = 0;
            // 
            // lblRTray1T
            // 
            this.lblRTray1T.AutoEllipsis = true;
            this.lblRTray1T.BackColor = System.Drawing.Color.Transparent;
            this.lblRTray1T.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblRTray1T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRTray1T.Location = new System.Drawing.Point(12, 5);
            this.lblRTray1T.Name = "lblRTray1T";
            this.lblRTray1T.Size = new System.Drawing.Size(516, 24);
            this.lblRTray1T.TabIndex = 0;
            this.lblRTray1T.Text = "B1 下料 · 1号G3吸头（右搬运Z1）";
            // 
            // lblRTray1D
            // 
            this.lblRTray1D.AutoEllipsis = true;
            this.lblRTray1D.BackColor = System.Drawing.Color.Transparent;
            this.lblRTray1D.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.lblRTray1D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRTray1D.Location = new System.Drawing.Point(12, 31);
            this.lblRTray1D.Name = "lblRTray1D";
            this.lblRTray1D.Size = new System.Drawing.Size(516, 20);
            this.lblRTray1D.TabIndex = 1;
            this.lblRTray1D.Text = "拍照 X/Y→RG3R，Z/R→UnFeedDownPhoto[1]；待料 Z→LensTipWaitZ";
            // 
            // btnRTray1
            // 
            this.btnRTray1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRTray1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRTray1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRTray1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRTray1.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnRTray1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRTray1.Location = new System.Drawing.Point(12, 64);
            this.btnRTray1.Name = "btnRTray1";
            this.btnRTray1.Size = new System.Drawing.Size(253, 36);
            this.btnRTray1.TabIndex = 2;
            this.btnRTray1.Text = "到拍照位";
            this.btnRTray1.UseVisualStyleBackColor = false;
            this.btnRTray1.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // btnRTray1Wait
            // 
            this.btnRTray1Wait.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRTray1Wait.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRTray1Wait.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRTray1Wait.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRTray1Wait.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnRTray1Wait.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRTray1Wait.Location = new System.Drawing.Point(275, 64);
            this.btnRTray1Wait.Name = "btnRTray1Wait";
            this.btnRTray1Wait.Size = new System.Drawing.Size(253, 36);
            this.btnRTray1Wait.TabIndex = 3;
            this.btnRTray1Wait.Text = "回待料高度";
            this.btnRTray1Wait.UseVisualStyleBackColor = false;
            this.btnRTray1Wait.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pRTray2
            // 
            this.pRTray2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRTray2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRTray2.Controls.Add(this.lblRTray2T);
            this.pRTray2.Controls.Add(this.lblRTray2D);
            this.pRTray2.Controls.Add(this.btnRTray2);
            this.pRTray2.Controls.Add(this.btnRTray2Wait);
            this.pRTray2.Location = new System.Drawing.Point(561, 6);
            this.pRTray2.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRTray2.Name = "pRTray2";
            this.pRTray2.Size = new System.Drawing.Size(540, 112);
            this.pRTray2.TabIndex = 1;
            // 
            // lblRTray2T
            // 
            this.lblRTray2T.AutoEllipsis = true;
            this.lblRTray2T.BackColor = System.Drawing.Color.Transparent;
            this.lblRTray2T.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblRTray2T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRTray2T.Location = new System.Drawing.Point(12, 5);
            this.lblRTray2T.Name = "lblRTray2T";
            this.lblRTray2T.Size = new System.Drawing.Size(516, 24);
            this.lblRTray2T.TabIndex = 0;
            this.lblRTray2T.Text = "B1 下料 · 2号成品夹爪（右搬运Z2）";
            // 
            // lblRTray2D
            // 
            this.lblRTray2D.AutoEllipsis = true;
            this.lblRTray2D.BackColor = System.Drawing.Color.Transparent;
            this.lblRTray2D.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.lblRTray2D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRTray2D.Location = new System.Drawing.Point(12, 31);
            this.lblRTray2D.Name = "lblRTray2D";
            this.lblRTray2D.Size = new System.Drawing.Size(516, 20);
            this.lblRTray2D.TabIndex = 1;
            this.lblRTray2D.Text = "拍照 X/Y→RProR，Z/R→UnFeedDownPhoto[2]；待料 Z→GripWaitZ";
            // 
            // btnRTray2
            // 
            this.btnRTray2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRTray2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRTray2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRTray2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRTray2.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnRTray2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRTray2.Location = new System.Drawing.Point(12, 64);
            this.btnRTray2.Name = "btnRTray2";
            this.btnRTray2.Size = new System.Drawing.Size(253, 36);
            this.btnRTray2.TabIndex = 2;
            this.btnRTray2.Text = "到拍照位";
            this.btnRTray2.UseVisualStyleBackColor = false;
            this.btnRTray2.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // btnRTray2Wait
            // 
            this.btnRTray2Wait.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRTray2Wait.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRTray2Wait.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRTray2Wait.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRTray2Wait.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnRTray2Wait.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRTray2Wait.Location = new System.Drawing.Point(275, 64);
            this.btnRTray2Wait.Name = "btnRTray2Wait";
            this.btnRTray2Wait.Size = new System.Drawing.Size(253, 36);
            this.btnRTray2Wait.TabIndex = 3;
            this.btnRTray2Wait.Text = "回待料高度";
            this.btnRTray2Wait.UseVisualStyleBackColor = false;
            this.btnRTray2Wait.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pRTray3
            // 
            this.pRTray3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRTray3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRTray3.Controls.Add(this.lblRTray3T);
            this.pRTray3.Controls.Add(this.lblRTray3D);
            this.pRTray3.Controls.Add(this.btnRTray3);
            this.pRTray3.Controls.Add(this.btnRTray3Wait);
            this.pRTray3.Location = new System.Drawing.Point(1115, 6);
            this.pRTray3.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRTray3.Name = "pRTray3";
            this.pRTray3.Size = new System.Drawing.Size(540, 112);
            this.pRTray3.TabIndex = 2;
            // 
            // lblRTray3T
            // 
            this.lblRTray3T.AutoEllipsis = true;
            this.lblRTray3T.BackColor = System.Drawing.Color.Transparent;
            this.lblRTray3T.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblRTray3T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRTray3T.Location = new System.Drawing.Point(12, 5);
            this.lblRTray3T.Name = "lblRTray3T";
            this.lblRTray3T.Size = new System.Drawing.Size(516, 24);
            this.lblRTray3T.TabIndex = 0;
            this.lblRTray3T.Text = "B1 下料 · 3号底盖吸嘴（右搬运Z3）";
            // 
            // lblRTray3D
            // 
            this.lblRTray3D.AutoEllipsis = true;
            this.lblRTray3D.BackColor = System.Drawing.Color.Transparent;
            this.lblRTray3D.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.lblRTray3D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRTray3D.Location = new System.Drawing.Point(12, 31);
            this.lblRTray3D.Name = "lblRTray3D";
            this.lblRTray3D.Size = new System.Drawing.Size(516, 20);
            this.lblRTray3D.TabIndex = 1;
            this.lblRTray3D.Text = "拍照 X/Y→RCapR，Z/R→UnFeedDownPhoto[3]；待料 Z→CapTipWaitZ";
            // 
            // btnRTray3
            // 
            this.btnRTray3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRTray3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRTray3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRTray3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRTray3.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnRTray3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRTray3.Location = new System.Drawing.Point(12, 64);
            this.btnRTray3.Name = "btnRTray3";
            this.btnRTray3.Size = new System.Drawing.Size(253, 36);
            this.btnRTray3.TabIndex = 2;
            this.btnRTray3.Text = "到拍照位";
            this.btnRTray3.UseVisualStyleBackColor = false;
            this.btnRTray3.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // btnRTray3Wait
            // 
            this.btnRTray3Wait.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRTray3Wait.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRTray3Wait.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRTray3Wait.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRTray3Wait.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnRTray3Wait.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRTray3Wait.Location = new System.Drawing.Point(275, 64);
            this.btnRTray3Wait.Name = "btnRTray3Wait";
            this.btnRTray3Wait.Size = new System.Drawing.Size(253, 36);
            this.btnRTray3Wait.TabIndex = 3;
            this.btnRTray3Wait.Text = "回待料高度";
            this.btnRTray3Wait.UseVisualStyleBackColor = false;
            this.btnRTray3Wait.Click += new System.EventHandler(this.ShortcutButton_Click);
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
            this.pRTrayPhoto.Location = new System.Drawing.Point(7, 130);
            this.pRTrayPhoto.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRTrayPhoto.Name = "pRTrayPhoto";
            this.pRTrayPhoto.Size = new System.Drawing.Size(540, 120);
            this.pRTrayPhoto.TabIndex = 3;
            // 
            // lblRTrayPhotoT
            // 
            this.lblRTrayPhotoT.AutoEllipsis = true;
            this.lblRTrayPhotoT.BackColor = System.Drawing.Color.Transparent;
            this.lblRTrayPhotoT.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblRTrayPhotoT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRTrayPhotoT.Location = new System.Drawing.Point(12, 5);
            this.lblRTrayPhotoT.Name = "lblRTrayPhotoT";
            this.lblRTrayPhotoT.Size = new System.Drawing.Size(516, 24);
            this.lblRTrayPhotoT.TabIndex = 0;
            this.lblRTrayPhotoT.Text = "拍照 Tray 盘（右搬运Z4 · 选Tray+穴位）";
            // 
            // lblRTrayPhotoD
            // 
            this.lblRTrayPhotoD.AutoEllipsis = true;
            this.lblRTrayPhotoD.BackColor = System.Drawing.Color.Transparent;
            this.lblRTrayPhotoD.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRTrayPhotoD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRTrayPhotoD.Location = new System.Drawing.Point(12, 29);
            this.lblRTrayPhotoD.Name = "lblRTrayPhotoD";
            this.lblRTrayPhotoD.Size = new System.Drawing.Size(516, 18);
            this.lblRTrayPhotoD.TabIndex = 1;
            this.lblRTrayPhotoD.Text = "先X/Y到穴位拍照位，再Z到拍照Z";
            // 
            // cmbRTray
            // 
            this.cmbRTray.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRTray.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.cmbRTray.FormattingEnabled = true;
            this.cmbRTray.Items.AddRange(new object[] {
            "成品Tray（G3下料）",
            "成品Tray（成品下料）",
            "底盖Tray（拍照）"});
            this.cmbRTray.Location = new System.Drawing.Point(12, 48);
            this.cmbRTray.Name = "cmbRTray";
            this.cmbRTray.Size = new System.Drawing.Size(380, 29);
            this.cmbRTray.TabIndex = 2;
            // 
            // lblRTrayCell
            // 
            this.lblRTrayCell.AutoSize = true;
            this.lblRTrayCell.BackColor = System.Drawing.Color.Transparent;
            this.lblRTrayCell.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.lblRTrayCell.Location = new System.Drawing.Point(400, 52);
            this.lblRTrayCell.Name = "lblRTrayCell";
            this.lblRTrayCell.Size = new System.Drawing.Size(42, 21);
            this.lblRTrayCell.TabIndex = 3;
            this.lblRTrayCell.Text = "穴位";
            // 
            // numRTray
            // 
            this.numRTray.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.numRTray.Location = new System.Drawing.Point(434, 44);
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
            this.numRTray.Size = new System.Drawing.Size(58, 29);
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
            this.btnRTrayPhoto.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnRTrayPhoto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRTrayPhoto.Location = new System.Drawing.Point(12, 82);
            this.btnRTrayPhoto.Name = "btnRTrayPhoto";
            this.btnRTrayPhoto.Size = new System.Drawing.Size(516, 33);
            this.btnRTrayPhoto.TabIndex = 5;
            this.btnRTrayPhoto.Text = "一键到Tray拍照位";
            this.btnRTrayPhoto.UseVisualStyleBackColor = false;
            this.btnRTrayPhoto.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pRTraySafe
            // 
            this.pRTraySafe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRTraySafe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRTraySafe.Controls.Add(this.lblRTraySafeT);
            this.pRTraySafe.Controls.Add(this.lblRTraySafeD);
            this.pRTraySafe.Controls.Add(this.btnRTraySafe);
            this.pRTraySafe.Location = new System.Drawing.Point(561, 130);
            this.pRTraySafe.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRTraySafe.Name = "pRTraySafe";
            this.pRTraySafe.Size = new System.Drawing.Size(540, 112);
            this.pRTraySafe.TabIndex = 4;
            // 
            // lblRTraySafeT
            // 
            this.lblRTraySafeT.AutoEllipsis = true;
            this.lblRTraySafeT.BackColor = System.Drawing.Color.Transparent;
            this.lblRTraySafeT.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblRTraySafeT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRTraySafeT.Location = new System.Drawing.Point(12, 5);
            this.lblRTraySafeT.Name = "lblRTraySafeT";
            this.lblRTraySafeT.Size = new System.Drawing.Size(516, 24);
            this.lblRTraySafeT.TabIndex = 0;
            this.lblRTraySafeT.Text = "B1 下料搬运 · 三吸头回安全高度";
            // 
            // lblRTraySafeD
            // 
            this.lblRTraySafeD.AutoEllipsis = true;
            this.lblRTraySafeD.BackColor = System.Drawing.Color.Transparent;
            this.lblRTraySafeD.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.lblRTraySafeD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRTraySafeD.Location = new System.Drawing.Point(12, 31);
            this.lblRTraySafeD.Name = "lblRTraySafeD";
            this.lblRTraySafeD.Size = new System.Drawing.Size(516, 20);
            this.lblRTraySafeD.TabIndex = 1;
            this.lblRTraySafeD.Text = "Z1/Z2/Z3→安全高度(LensTipSafeZ等)";
            // 
            // btnRTraySafe
            // 
            this.btnRTraySafe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRTraySafe.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRTraySafe.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRTraySafe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRTraySafe.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnRTraySafe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRTraySafe.Location = new System.Drawing.Point(12, 64);
            this.btnRTraySafe.Name = "btnRTraySafe";
            this.btnRTraySafe.Size = new System.Drawing.Size(516, 36);
            this.btnRTraySafe.TabIndex = 2;
            this.btnRTraySafe.Text = "回安全高度";
            this.btnRTraySafe.UseVisualStyleBackColor = false;
            this.btnRTraySafe.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // lblNoteTray
            // 
            this.lblNoteTray.AutoEllipsis = true;
            this.lblNoteTray.BackColor = System.Drawing.Color.Transparent;
            this.lblNoteTray.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblNoteTray.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblNoteTray.Location = new System.Drawing.Point(20, 601);
            this.lblNoteTray.Name = "lblNoteTray";
            this.lblNoteTray.Size = new System.Drawing.Size(1700, 22);
            this.lblNoteTray.TabIndex = 4;
            this.lblNoteTray.Text = "注：三吸嘴下相机拍照位的 X/Y 来自旋转中心页、Z/R 来自 PickPutPara.ini；「回待料高度」= 该吸头回自己的等待高度；Tray 盘拍照卡无待料" +
    "位参数，只含到拍照位；「回安全高度」= 三吸头同时回安全高度（XY 允许移动的最低高度）。执行前会弹窗确认。";
            // 
            // lblStatusTray
            // 
            this.lblStatusTray.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusTray.AutoEllipsis = true;
            this.lblStatusTray.BackColor = System.Drawing.Color.Transparent;
            this.lblStatusTray.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.lblStatusTray.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblStatusTray.Location = new System.Drawing.Point(22, 623);
            this.lblStatusTray.Name = "lblStatusTray";
            this.lblStatusTray.Size = new System.Drawing.Size(1702, 30);
            this.lblStatusTray.TabIndex = 5;
            this.lblStatusTray.Text = "状态：就绪";
            // 
            // tabItem_QuickTray
            // 
            this.tabItem_QuickTray.AttachedControl = this.tabPage_QuickTray;
            this.tabItem_QuickTray.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(215)))), ((int)(((byte)(228)))));
            this.tabItem_QuickTray.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(248)))));
            this.tabItem_QuickTray.Name = "tabItem_QuickTray";
            this.tabItem_QuickTray.Text = "左右 Tray 盘上料";
            this.tabItem_QuickTray.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(58)))), ((int)(((byte)(90)))));
            // 
            // tabPage_QuickRight
            // 
            this.tabPage_QuickRight.Controls.Add(this.lblGroupPhotoRight);
            this.tabPage_QuickRight.Controls.Add(this.flowPhotoRight);
            this.tabPage_QuickRight.Controls.Add(this.lblNoteRight);
            this.tabPage_QuickRight.Controls.Add(this.lblStatusRight);
            this.tabPage_QuickRight.DisabledBackColor = System.Drawing.Color.Empty;
            this.tabPage_QuickRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPage_QuickRight.Location = new System.Drawing.Point(0, 36);
            this.tabPage_QuickRight.Name = "tabPage_QuickRight";
            this.tabPage_QuickRight.Padding = new System.Windows.Forms.Padding(1);
            this.tabPage_QuickRight.Size = new System.Drawing.Size(1753, 662);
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
            this.lblGroupPhotoRight.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold);
            this.lblGroupPhotoRight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblGroupPhotoRight.Location = new System.Drawing.Point(22, 8);
            this.lblGroupPhotoRight.Name = "lblGroupPhotoRight";
            this.lblGroupPhotoRight.Size = new System.Drawing.Size(1436, 31);
            this.lblGroupPhotoRight.TabIndex = 0;
            this.lblGroupPhotoRight.Text = "一、各工位：拍照 + 回待料位（B4 / B5 / B6 相机 + B2 / B8 翻转工位；一张卡 = 该工位全部拍照按钮 + 一键回待料位 Z=WaitZ）";
            // 
            // flowPhotoRight
            // 
            this.flowPhotoRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.flowPhotoRight.Controls.Add(this.pRB2);
            this.flowPhotoRight.Controls.Add(this.pRB4);
            this.flowPhotoRight.Controls.Add(this.pRB5);
            this.flowPhotoRight.Controls.Add(this.pRB6);
            this.flowPhotoRight.Controls.Add(this.pRB8);
            this.flowPhotoRight.Location = new System.Drawing.Point(20, 42);
            this.flowPhotoRight.Name = "flowPhotoRight";
            this.flowPhotoRight.Size = new System.Drawing.Size(1700, 514);
            this.flowPhotoRight.TabIndex = 1;
            // 
            // pRB2
            // 
            this.pRB2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRB2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRB2.Controls.Add(this.lblRB2T);
            this.pRB2.Controls.Add(this.lblRB2D);
            this.pRB2.Controls.Add(this.btnRB2Wait);
            this.pRB2.Location = new System.Drawing.Point(7, 6);
            this.pRB2.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRB2.Name = "pRB2";
            this.pRB2.Size = new System.Drawing.Size(540, 112);
            this.pRB2.TabIndex = 0;
            // 
            // lblRB2T
            // 
            this.lblRB2T.AutoEllipsis = true;
            this.lblRB2T.BackColor = System.Drawing.Color.Transparent;
            this.lblRB2T.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblRB2T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRB2T.Location = new System.Drawing.Point(12, 5);
            this.lblRB2T.Name = "lblRB2T";
            this.lblRB2T.Size = new System.Drawing.Size(516, 24);
            this.lblRB2T.TabIndex = 0;
            this.lblRB2T.Text = "B2 后盖翻转（无相机 · 仅待料位）";
            // 
            // lblRB2D
            // 
            this.lblRB2D.AutoEllipsis = true;
            this.lblRB2D.BackColor = System.Drawing.Color.Transparent;
            this.lblRB2D.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.lblRB2D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRB2D.Location = new System.Drawing.Point(12, 31);
            this.lblRB2D.Name = "lblRB2D";
            this.lblRB2D.Size = new System.Drawing.Size(516, 20);
            this.lblRB2D.TabIndex = 1;
            this.lblRB2D.Text = "待料位 Z→B2Filp.WaitZ";
            // 
            // btnRB2Wait
            // 
            this.btnRB2Wait.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRB2Wait.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRB2Wait.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRB2Wait.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRB2Wait.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnRB2Wait.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRB2Wait.Location = new System.Drawing.Point(12, 64);
            this.btnRB2Wait.Name = "btnRB2Wait";
            this.btnRB2Wait.Size = new System.Drawing.Size(516, 36);
            this.btnRB2Wait.TabIndex = 2;
            this.btnRB2Wait.Text = "回待料位";
            this.btnRB2Wait.UseVisualStyleBackColor = false;
            this.btnRB2Wait.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pRB4
            // 
            this.pRB4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRB4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRB4.Controls.Add(this.lblRB4T);
            this.pRB4.Controls.Add(this.lblRB4D);
            this.pRB4.Controls.Add(this.btnRB4FeedCam);
            this.pRB4.Controls.Add(this.btnRB4GuidCam);
            this.pRB4.Controls.Add(this.btnRB4CheckCam);
            this.pRB4.Controls.Add(this.btnRB4Wait);
            this.pRB4.Location = new System.Drawing.Point(561, 6);
            this.pRB4.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRB4.Name = "pRB4";
            this.pRB4.Size = new System.Drawing.Size(540, 112);
            this.pRB4.TabIndex = 1;
            // 
            // lblRB4T
            // 
            this.lblRB4T.AutoEllipsis = true;
            this.lblRB4T.BackColor = System.Drawing.Color.Transparent;
            this.lblRB4T.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblRB4T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRB4T.Location = new System.Drawing.Point(12, 5);
            this.lblRB4T.Name = "lblRB4T";
            this.lblRB4T.Size = new System.Drawing.Size(516, 24);
            this.lblRB4T.TabIndex = 0;
            this.lblRB4T.Text = "B4 装珠（复检 + 引导 + 装后检测相机）";
            // 
            // lblRB4D
            // 
            this.lblRB4D.AutoEllipsis = true;
            this.lblRB4D.BackColor = System.Drawing.Color.Transparent;
            this.lblRB4D.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.lblRB4D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRB4D.Location = new System.Drawing.Point(12, 31);
            this.lblRB4D.Name = "lblRB4D";
            this.lblRB4D.Size = new System.Drawing.Size(516, 20);
            this.lblRB4D.TabIndex = 1;
            this.lblRB4D.Text = "复检→FeedPhotoAvoidX；引导→GuidPhotoX/Z；装后→CheckPhotoX/Z；待料→WaitZ";
            // 
            // btnRB4FeedCam
            // 
            this.btnRB4FeedCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRB4FeedCam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRB4FeedCam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRB4FeedCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRB4FeedCam.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.btnRB4FeedCam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRB4FeedCam.Location = new System.Drawing.Point(12, 64);
            this.btnRB4FeedCam.Name = "btnRB4FeedCam";
            this.btnRB4FeedCam.Size = new System.Drawing.Size(121, 36);
            this.btnRB4FeedCam.TabIndex = 2;
            this.btnRB4FeedCam.Text = "复检拍照";
            this.btnRB4FeedCam.UseVisualStyleBackColor = false;
            this.btnRB4FeedCam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // btnRB4GuidCam
            // 
            this.btnRB4GuidCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRB4GuidCam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRB4GuidCam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRB4GuidCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRB4GuidCam.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.btnRB4GuidCam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRB4GuidCam.Location = new System.Drawing.Point(143, 64);
            this.btnRB4GuidCam.Name = "btnRB4GuidCam";
            this.btnRB4GuidCam.Size = new System.Drawing.Size(121, 36);
            this.btnRB4GuidCam.TabIndex = 3;
            this.btnRB4GuidCam.Text = "引导拍照";
            this.btnRB4GuidCam.UseVisualStyleBackColor = false;
            this.btnRB4GuidCam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // btnRB4CheckCam
            // 
            this.btnRB4CheckCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRB4CheckCam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRB4CheckCam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRB4CheckCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRB4CheckCam.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.btnRB4CheckCam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRB4CheckCam.Location = new System.Drawing.Point(274, 64);
            this.btnRB4CheckCam.Name = "btnRB4CheckCam";
            this.btnRB4CheckCam.Size = new System.Drawing.Size(121, 36);
            this.btnRB4CheckCam.TabIndex = 4;
            this.btnRB4CheckCam.Text = "装后检测";
            this.btnRB4CheckCam.UseVisualStyleBackColor = false;
            this.btnRB4CheckCam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // btnRB4Wait
            // 
            this.btnRB4Wait.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRB4Wait.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRB4Wait.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRB4Wait.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRB4Wait.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.btnRB4Wait.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRB4Wait.Location = new System.Drawing.Point(405, 64);
            this.btnRB4Wait.Name = "btnRB4Wait";
            this.btnRB4Wait.Size = new System.Drawing.Size(123, 36);
            this.btnRB4Wait.TabIndex = 5;
            this.btnRB4Wait.Text = "回待料位";
            this.btnRB4Wait.UseVisualStyleBackColor = false;
            this.btnRB4Wait.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pRB5
            // 
            this.pRB5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRB5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRB5.Controls.Add(this.lblRB5T);
            this.pRB5.Controls.Add(this.lblRB5D);
            this.pRB5.Controls.Add(this.btnRB5UpCam);
            this.pRB5.Controls.Add(this.btnRB5DownCam);
            this.pRB5.Controls.Add(this.btnRB5Wait);
            this.pRB5.Location = new System.Drawing.Point(1115, 6);
            this.pRB5.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRB5.Name = "pRB5";
            this.pRB5.Size = new System.Drawing.Size(540, 112);
            this.pRB5.TabIndex = 2;
            // 
            // lblRB5T
            // 
            this.lblRB5T.AutoEllipsis = true;
            this.lblRB5T.BackColor = System.Drawing.Color.Transparent;
            this.lblRB5T.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblRB5T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRB5T.Location = new System.Drawing.Point(12, 5);
            this.lblRB5T.Name = "lblRB5T";
            this.lblRB5T.Size = new System.Drawing.Size(516, 24);
            this.lblRB5T.TabIndex = 0;
            this.lblRB5T.Text = "B5 组装底盖（上相机 + 下相机，含R）";
            // 
            // lblRB5D
            // 
            this.lblRB5D.AutoEllipsis = true;
            this.lblRB5D.BackColor = System.Drawing.Color.Transparent;
            this.lblRB5D.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.lblRB5D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRB5D.Location = new System.Drawing.Point(12, 31);
            this.lblRB5D.Name = "lblRB5D";
            this.lblRB5D.Size = new System.Drawing.Size(516, 20);
            this.lblRB5D.TabIndex = 1;
            this.lblRB5D.Text = "上相机→UpPhoto；下相机→DownPhotoX/Y/R/Z；待料 Z→B5Assembly.WaitZ";
            // 
            // btnRB5UpCam
            // 
            this.btnRB5UpCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRB5UpCam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRB5UpCam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRB5UpCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRB5UpCam.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnRB5UpCam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRB5UpCam.Location = new System.Drawing.Point(12, 64);
            this.btnRB5UpCam.Name = "btnRB5UpCam";
            this.btnRB5UpCam.Size = new System.Drawing.Size(165, 36);
            this.btnRB5UpCam.TabIndex = 2;
            this.btnRB5UpCam.Text = "上相机拍照";
            this.btnRB5UpCam.UseVisualStyleBackColor = false;
            this.btnRB5UpCam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // btnRB5DownCam
            // 
            this.btnRB5DownCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRB5DownCam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRB5DownCam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRB5DownCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRB5DownCam.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnRB5DownCam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRB5DownCam.Location = new System.Drawing.Point(187, 64);
            this.btnRB5DownCam.Name = "btnRB5DownCam";
            this.btnRB5DownCam.Size = new System.Drawing.Size(165, 36);
            this.btnRB5DownCam.TabIndex = 3;
            this.btnRB5DownCam.Text = "下相机拍照";
            this.btnRB5DownCam.UseVisualStyleBackColor = false;
            this.btnRB5DownCam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // btnRB5Wait
            // 
            this.btnRB5Wait.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRB5Wait.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRB5Wait.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRB5Wait.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRB5Wait.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnRB5Wait.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRB5Wait.Location = new System.Drawing.Point(362, 64);
            this.btnRB5Wait.Name = "btnRB5Wait";
            this.btnRB5Wait.Size = new System.Drawing.Size(166, 36);
            this.btnRB5Wait.TabIndex = 4;
            this.btnRB5Wait.Text = "回待料位";
            this.btnRB5Wait.UseVisualStyleBackColor = false;
            this.btnRB5Wait.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pRB6
            // 
            this.pRB6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRB6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRB6.Controls.Add(this.lblRB6T);
            this.pRB6.Controls.Add(this.lblRB6D);
            this.pRB6.Controls.Add(this.btnRB6Cam);
            this.pRB6.Controls.Add(this.btnRB6Wait);
            this.pRB6.Location = new System.Drawing.Point(7, 130);
            this.pRB6.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRB6.Name = "pRB6";
            this.pRB6.Size = new System.Drawing.Size(540, 112);
            this.pRB6.TabIndex = 3;
            // 
            // lblRB6T
            // 
            this.lblRB6T.AutoEllipsis = true;
            this.lblRB6T.BackColor = System.Drawing.Color.Transparent;
            this.lblRB6T.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblRB6T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRB6T.Location = new System.Drawing.Point(12, 5);
            this.lblRB6T.Name = "lblRB6T";
            this.lblRB6T.Size = new System.Drawing.Size(516, 24);
            this.lblRB6T.TabIndex = 0;
            this.lblRB6T.Text = "B6 组装涂胶（涂胶上相机）";
            // 
            // lblRB6D
            // 
            this.lblRB6D.AutoEllipsis = true;
            this.lblRB6D.BackColor = System.Drawing.Color.Transparent;
            this.lblRB6D.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.lblRB6D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRB6D.Location = new System.Drawing.Point(12, 31);
            this.lblRB6D.Name = "lblRB6D";
            this.lblRB6D.Size = new System.Drawing.Size(516, 20);
            this.lblRB6D.TabIndex = 1;
            this.lblRB6D.Text = "拍照 X→UpPhotoX，Y→0，Z→UpPhotoZ；待料位 Z→B6Grease.WaitZ";
            // 
            // btnRB6Cam
            // 
            this.btnRB6Cam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRB6Cam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRB6Cam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRB6Cam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRB6Cam.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnRB6Cam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRB6Cam.Location = new System.Drawing.Point(12, 64);
            this.btnRB6Cam.Name = "btnRB6Cam";
            this.btnRB6Cam.Size = new System.Drawing.Size(253, 36);
            this.btnRB6Cam.TabIndex = 2;
            this.btnRB6Cam.Text = "到拍照位";
            this.btnRB6Cam.UseVisualStyleBackColor = false;
            this.btnRB6Cam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // btnRB6Wait
            // 
            this.btnRB6Wait.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRB6Wait.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRB6Wait.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRB6Wait.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRB6Wait.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnRB6Wait.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRB6Wait.Location = new System.Drawing.Point(275, 64);
            this.btnRB6Wait.Name = "btnRB6Wait";
            this.btnRB6Wait.Size = new System.Drawing.Size(253, 36);
            this.btnRB6Wait.TabIndex = 3;
            this.btnRB6Wait.Text = "回待料位";
            this.btnRB6Wait.UseVisualStyleBackColor = false;
            this.btnRB6Wait.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pRB8
            // 
            this.pRB8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRB8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRB8.Controls.Add(this.lblRB8T);
            this.pRB8.Controls.Add(this.lblRB8D);
            this.pRB8.Controls.Add(this.btnRB8Wait);
            this.pRB8.Location = new System.Drawing.Point(561, 130);
            this.pRB8.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRB8.Name = "pRB8";
            this.pRB8.Size = new System.Drawing.Size(540, 112);
            this.pRB8.TabIndex = 4;
            // 
            // lblRB8T
            // 
            this.lblRB8T.AutoEllipsis = true;
            this.lblRB8T.BackColor = System.Drawing.Color.Transparent;
            this.lblRB8T.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblRB8T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRB8T.Location = new System.Drawing.Point(12, 5);
            this.lblRB8T.Name = "lblRB8T";
            this.lblRB8T.Size = new System.Drawing.Size(516, 24);
            this.lblRB8T.TabIndex = 0;
            this.lblRB8T.Text = "B8 半成品翻转（无相机 · 仅待料位）";
            // 
            // lblRB8D
            // 
            this.lblRB8D.AutoEllipsis = true;
            this.lblRB8D.BackColor = System.Drawing.Color.Transparent;
            this.lblRB8D.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.lblRB8D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRB8D.Location = new System.Drawing.Point(12, 31);
            this.lblRB8D.Name = "lblRB8D";
            this.lblRB8D.Size = new System.Drawing.Size(516, 20);
            this.lblRB8D.TabIndex = 1;
            this.lblRB8D.Text = "待料位 Z→B8Filp.WaitZ";
            // 
            // btnRB8Wait
            // 
            this.btnRB8Wait.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRB8Wait.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRB8Wait.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRB8Wait.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRB8Wait.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnRB8Wait.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRB8Wait.Location = new System.Drawing.Point(12, 64);
            this.btnRB8Wait.Name = "btnRB8Wait";
            this.btnRB8Wait.Size = new System.Drawing.Size(516, 36);
            this.btnRB8Wait.TabIndex = 2;
            this.btnRB8Wait.Text = "回待料位";
            this.btnRB8Wait.UseVisualStyleBackColor = false;
            this.btnRB8Wait.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // lblNoteRight
            // 
            this.lblNoteRight.AutoEllipsis = true;
            this.lblNoteRight.BackColor = System.Drawing.Color.Transparent;
            this.lblNoteRight.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblNoteRight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblNoteRight.Location = new System.Drawing.Point(4, 580);
            this.lblNoteRight.Name = "lblNoteRight";
            this.lblNoteRight.Size = new System.Drawing.Size(1700, 22);
            this.lblNoteRight.TabIndex = 4;
            this.lblNoteRight.Text = "注：B4/B5/B6 拍照位来自 StationPara.ini 各工位参数页；B2/B8 无相机，卡片只保留「回待料位」；B7 固化检测相机为固定相机（无运动轴" +
    "），不在此列。执行前会弹窗确认，执行期间全部按钮禁用。";
            // 
            // lblStatusRight
            // 
            this.lblStatusRight.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusRight.AutoEllipsis = true;
            this.lblStatusRight.BackColor = System.Drawing.Color.Transparent;
            this.lblStatusRight.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.lblStatusRight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(45)))), ((int)(((byte)(15)))));
            this.lblStatusRight.Location = new System.Drawing.Point(22, 623);
            this.lblStatusRight.Name = "lblStatusRight";
            this.lblStatusRight.Size = new System.Drawing.Size(1702, 30);
            this.lblStatusRight.TabIndex = 5;
            this.lblStatusRight.Text = "状态：就绪";
            // 
            // tabItem_QuickRight
            // 
            this.tabItem_QuickRight.AttachedControl = this.tabPage_QuickRight;
            this.tabItem_QuickRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(215)))), ((int)(((byte)(180)))));
            this.tabItem_QuickRight.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(242)))), ((int)(((byte)(228)))));
            this.tabItem_QuickRight.Name = "tabItem_QuickRight";
            this.tabItem_QuickRight.Text = "右工位（B 转盘）";
            this.tabItem_QuickRight.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            // 
            // tabPage_QuickLeft
            // 
            this.tabPage_QuickLeft.Controls.Add(this.lblGroupPhotoLeft);
            this.tabPage_QuickLeft.Controls.Add(this.flowPhotoLeft);
            this.tabPage_QuickLeft.Controls.Add(this.lblNoteLeft);
            this.tabPage_QuickLeft.Controls.Add(this.lblStatusLeft);
            this.tabPage_QuickLeft.DisabledBackColor = System.Drawing.Color.Empty;
            this.tabPage_QuickLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPage_QuickLeft.Location = new System.Drawing.Point(0, 36);
            this.tabPage_QuickLeft.Name = "tabPage_QuickLeft";
            this.tabPage_QuickLeft.Padding = new System.Windows.Forms.Padding(1);
            this.tabPage_QuickLeft.Size = new System.Drawing.Size(1753, 662);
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
            this.lblGroupPhotoLeft.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold);
            this.lblGroupPhotoLeft.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblGroupPhotoLeft.Location = new System.Drawing.Point(22, 8);
            this.lblGroupPhotoLeft.Name = "lblGroupPhotoLeft";
            this.lblGroupPhotoLeft.Size = new System.Drawing.Size(1223, 31);
            this.lblGroupPhotoLeft.TabIndex = 0;
            this.lblGroupPhotoLeft.Text = "一、各工位：拍照 + 回待料位（A3 / A4 / A5 / A6；一张卡 = 该工位全部拍照按钮 + 一键回待料位 Z=WaitZ）";
            // 
            // flowPhotoLeft
            // 
            this.flowPhotoLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.flowPhotoLeft.Controls.Add(this.pLA3);
            this.flowPhotoLeft.Controls.Add(this.pLA4);
            this.flowPhotoLeft.Controls.Add(this.pLA5);
            this.flowPhotoLeft.Controls.Add(this.pLA6);
            this.flowPhotoLeft.Location = new System.Drawing.Point(20, 42);
            this.flowPhotoLeft.Name = "flowPhotoLeft";
            this.flowPhotoLeft.Size = new System.Drawing.Size(1700, 527);
            this.flowPhotoLeft.TabIndex = 1;
            // 
            // pLA3
            // 
            this.pLA3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLA3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLA3.Controls.Add(this.lblLA3T);
            this.pLA3.Controls.Add(this.lblLA3D);
            this.pLA3.Controls.Add(this.btnLA3Cam);
            this.pLA3.Controls.Add(this.btnLA3Wait);
            this.pLA3.Location = new System.Drawing.Point(7, 6);
            this.pLA3.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLA3.Name = "pLA3";
            this.pLA3.Size = new System.Drawing.Size(540, 112);
            this.pLA3.TabIndex = 0;
            // 
            // lblLA3T
            // 
            this.lblLA3T.AutoEllipsis = true;
            this.lblLA3T.BackColor = System.Drawing.Color.Transparent;
            this.lblLA3T.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblLA3T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLA3T.Location = new System.Drawing.Point(12, 5);
            this.lblLA3T.Name = "lblLA3T";
            this.lblLA3T.Size = new System.Drawing.Size(516, 24);
            this.lblLA3T.TabIndex = 0;
            this.lblLA3T.Text = "A3 下层涂脂（涂脂检测上相机）";
            // 
            // lblLA3D
            // 
            this.lblLA3D.AutoEllipsis = true;
            this.lblLA3D.BackColor = System.Drawing.Color.Transparent;
            this.lblLA3D.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.lblLA3D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLA3D.Location = new System.Drawing.Point(12, 31);
            this.lblLA3D.Name = "lblLA3D";
            this.lblLA3D.Size = new System.Drawing.Size(516, 20);
            this.lblLA3D.TabIndex = 1;
            this.lblLA3D.Text = "拍照 X/Y/Z→UpPhotoX/Y/Z；待料位 Z→A3Glue.WaitZ";
            // 
            // btnLA3Cam
            // 
            this.btnLA3Cam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLA3Cam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLA3Cam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLA3Cam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLA3Cam.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnLA3Cam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLA3Cam.Location = new System.Drawing.Point(12, 64);
            this.btnLA3Cam.Name = "btnLA3Cam";
            this.btnLA3Cam.Size = new System.Drawing.Size(253, 36);
            this.btnLA3Cam.TabIndex = 2;
            this.btnLA3Cam.Text = "到拍照位";
            this.btnLA3Cam.UseVisualStyleBackColor = false;
            this.btnLA3Cam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // btnLA3Wait
            // 
            this.btnLA3Wait.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLA3Wait.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLA3Wait.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLA3Wait.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLA3Wait.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnLA3Wait.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLA3Wait.Location = new System.Drawing.Point(275, 64);
            this.btnLA3Wait.Name = "btnLA3Wait";
            this.btnLA3Wait.Size = new System.Drawing.Size(253, 36);
            this.btnLA3Wait.TabIndex = 3;
            this.btnLA3Wait.Text = "回待料位";
            this.btnLA3Wait.UseVisualStyleBackColor = false;
            this.btnLA3Wait.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pLA4
            // 
            this.pLA4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLA4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLA4.Controls.Add(this.lblLA4T);
            this.pLA4.Controls.Add(this.lblLA4D);
            this.pLA4.Controls.Add(this.btnLA4FeedCam);
            this.pLA4.Controls.Add(this.btnLA4CheckCam);
            this.pLA4.Controls.Add(this.btnLA4Wait);
            this.pLA4.Location = new System.Drawing.Point(561, 6);
            this.pLA4.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLA4.Name = "pLA4";
            this.pLA4.Size = new System.Drawing.Size(540, 112);
            this.pLA4.TabIndex = 1;
            // 
            // lblLA4T
            // 
            this.lblLA4T.AutoEllipsis = true;
            this.lblLA4T.BackColor = System.Drawing.Color.Transparent;
            this.lblLA4T.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblLA4T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLA4T.Location = new System.Drawing.Point(12, 5);
            this.lblLA4T.Name = "lblLA4T";
            this.lblLA4T.Size = new System.Drawing.Size(516, 24);
            this.lblLA4T.TabIndex = 0;
            this.lblLA4T.Text = "A4 装珠（供料/取料复检 + 装后检测相机）";
            // 
            // lblLA4D
            // 
            this.lblLA4D.AutoEllipsis = true;
            this.lblLA4D.BackColor = System.Drawing.Color.Transparent;
            this.lblLA4D.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.lblLA4D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLA4D.Location = new System.Drawing.Point(12, 31);
            this.lblLA4D.Name = "lblLA4D";
            this.lblLA4D.Size = new System.Drawing.Size(516, 20);
            this.lblLA4D.TabIndex = 1;
            this.lblLA4D.Text = "复检 X→FeedPhotoAvoidX；装后 X→CheckPhotoX；待料位 Z→A4Ball.WaitZ";
            // 
            // btnLA4FeedCam
            // 
            this.btnLA4FeedCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLA4FeedCam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLA4FeedCam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLA4FeedCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLA4FeedCam.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnLA4FeedCam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLA4FeedCam.Location = new System.Drawing.Point(12, 64);
            this.btnLA4FeedCam.Name = "btnLA4FeedCam";
            this.btnLA4FeedCam.Size = new System.Drawing.Size(165, 36);
            this.btnLA4FeedCam.TabIndex = 2;
            this.btnLA4FeedCam.Text = "复检拍照";
            this.btnLA4FeedCam.UseVisualStyleBackColor = false;
            this.btnLA4FeedCam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // btnLA4CheckCam
            // 
            this.btnLA4CheckCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLA4CheckCam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLA4CheckCam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLA4CheckCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLA4CheckCam.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnLA4CheckCam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLA4CheckCam.Location = new System.Drawing.Point(187, 64);
            this.btnLA4CheckCam.Name = "btnLA4CheckCam";
            this.btnLA4CheckCam.Size = new System.Drawing.Size(165, 36);
            this.btnLA4CheckCam.TabIndex = 3;
            this.btnLA4CheckCam.Text = "装后检测拍照";
            this.btnLA4CheckCam.UseVisualStyleBackColor = false;
            this.btnLA4CheckCam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // btnLA4Wait
            // 
            this.btnLA4Wait.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLA4Wait.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLA4Wait.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLA4Wait.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLA4Wait.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnLA4Wait.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLA4Wait.Location = new System.Drawing.Point(362, 64);
            this.btnLA4Wait.Name = "btnLA4Wait";
            this.btnLA4Wait.Size = new System.Drawing.Size(166, 36);
            this.btnLA4Wait.TabIndex = 4;
            this.btnLA4Wait.Text = "回待料位";
            this.btnLA4Wait.UseVisualStyleBackColor = false;
            this.btnLA4Wait.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pLA5
            // 
            this.pLA5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLA5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLA5.Controls.Add(this.lblLA5T);
            this.pLA5.Controls.Add(this.lblLA5D);
            this.pLA5.Controls.Add(this.btnLA5UpCam);
            this.pLA5.Controls.Add(this.btnLA5DownCam);
            this.pLA5.Controls.Add(this.btnLA5Wait);
            this.pLA5.Location = new System.Drawing.Point(1115, 6);
            this.pLA5.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLA5.Name = "pLA5";
            this.pLA5.Size = new System.Drawing.Size(540, 112);
            this.pLA5.TabIndex = 2;
            // 
            // lblLA5T
            // 
            this.lblLA5T.AutoEllipsis = true;
            this.lblLA5T.BackColor = System.Drawing.Color.Transparent;
            this.lblLA5T.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblLA5T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLA5T.Location = new System.Drawing.Point(12, 5);
            this.lblLA5T.Name = "lblLA5T";
            this.lblLA5T.Size = new System.Drawing.Size(516, 24);
            this.lblLA5T.TabIndex = 0;
            this.lblLA5T.Text = "A5 组装镜头（上相机 + 下相机 G2）";
            // 
            // lblLA5D
            // 
            this.lblLA5D.AutoEllipsis = true;
            this.lblLA5D.BackColor = System.Drawing.Color.Transparent;
            this.lblLA5D.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.lblLA5D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLA5D.Location = new System.Drawing.Point(12, 31);
            this.lblLA5D.Name = "lblLA5D";
            this.lblLA5D.Size = new System.Drawing.Size(516, 20);
            this.lblLA5D.TabIndex = 1;
            this.lblLA5D.Text = "上/下相机 X/Y/Z→UpPhoto / DownPhoto；待料位 Z→A5Lens.WaitZ";
            // 
            // btnLA5UpCam
            // 
            this.btnLA5UpCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLA5UpCam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLA5UpCam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLA5UpCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLA5UpCam.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnLA5UpCam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLA5UpCam.Location = new System.Drawing.Point(12, 64);
            this.btnLA5UpCam.Name = "btnLA5UpCam";
            this.btnLA5UpCam.Size = new System.Drawing.Size(165, 36);
            this.btnLA5UpCam.TabIndex = 2;
            this.btnLA5UpCam.Text = "上相机拍照";
            this.btnLA5UpCam.UseVisualStyleBackColor = false;
            this.btnLA5UpCam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // btnLA5DownCam
            // 
            this.btnLA5DownCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLA5DownCam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLA5DownCam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLA5DownCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLA5DownCam.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnLA5DownCam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLA5DownCam.Location = new System.Drawing.Point(187, 64);
            this.btnLA5DownCam.Name = "btnLA5DownCam";
            this.btnLA5DownCam.Size = new System.Drawing.Size(165, 36);
            this.btnLA5DownCam.TabIndex = 3;
            this.btnLA5DownCam.Text = "下相机拍照";
            this.btnLA5DownCam.UseVisualStyleBackColor = false;
            this.btnLA5DownCam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // btnLA5Wait
            // 
            this.btnLA5Wait.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLA5Wait.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLA5Wait.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLA5Wait.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLA5Wait.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnLA5Wait.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLA5Wait.Location = new System.Drawing.Point(362, 64);
            this.btnLA5Wait.Name = "btnLA5Wait";
            this.btnLA5Wait.Size = new System.Drawing.Size(166, 36);
            this.btnLA5Wait.TabIndex = 4;
            this.btnLA5Wait.Text = "回待料位";
            this.btnLA5Wait.UseVisualStyleBackColor = false;
            this.btnLA5Wait.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pLA6
            // 
            this.pLA6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLA6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLA6.Controls.Add(this.lblLA6T);
            this.pLA6.Controls.Add(this.lblLA6D);
            this.pLA6.Controls.Add(this.btnLA6Cam);
            this.pLA6.Controls.Add(this.btnLA6Wait);
            this.pLA6.Location = new System.Drawing.Point(7, 130);
            this.pLA6.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLA6.Name = "pLA6";
            this.pLA6.Size = new System.Drawing.Size(540, 112);
            this.pLA6.TabIndex = 3;
            // 
            // lblLA6T
            // 
            this.lblLA6T.AutoEllipsis = true;
            this.lblLA6T.BackColor = System.Drawing.Color.Transparent;
            this.lblLA6T.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.lblLA6T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLA6T.Location = new System.Drawing.Point(12, 5);
            this.lblLA6T.Name = "lblLA6T";
            this.lblLA6T.Size = new System.Drawing.Size(516, 24);
            this.lblLA6T.TabIndex = 0;
            this.lblLA6T.Text = "A6 上层涂脂（涂脂上相机）";
            // 
            // lblLA6D
            // 
            this.lblLA6D.AutoEllipsis = true;
            this.lblLA6D.BackColor = System.Drawing.Color.Transparent;
            this.lblLA6D.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.lblLA6D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLA6D.Location = new System.Drawing.Point(12, 31);
            this.lblLA6D.Name = "lblLA6D";
            this.lblLA6D.Size = new System.Drawing.Size(516, 20);
            this.lblLA6D.TabIndex = 1;
            this.lblLA6D.Text = "拍照 X→UpPhotoX，Y→0，Z→UpPhotoZ；待料位 Z→A6Grease.WaitZ";
            // 
            // btnLA6Cam
            // 
            this.btnLA6Cam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLA6Cam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLA6Cam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLA6Cam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLA6Cam.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnLA6Cam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLA6Cam.Location = new System.Drawing.Point(12, 64);
            this.btnLA6Cam.Name = "btnLA6Cam";
            this.btnLA6Cam.Size = new System.Drawing.Size(253, 36);
            this.btnLA6Cam.TabIndex = 2;
            this.btnLA6Cam.Text = "到拍照位";
            this.btnLA6Cam.UseVisualStyleBackColor = false;
            this.btnLA6Cam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // btnLA6Wait
            // 
            this.btnLA6Wait.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLA6Wait.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLA6Wait.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLA6Wait.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLA6Wait.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.btnLA6Wait.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLA6Wait.Location = new System.Drawing.Point(275, 64);
            this.btnLA6Wait.Name = "btnLA6Wait";
            this.btnLA6Wait.Size = new System.Drawing.Size(253, 36);
            this.btnLA6Wait.TabIndex = 3;
            this.btnLA6Wait.Text = "回待料位";
            this.btnLA6Wait.UseVisualStyleBackColor = false;
            this.btnLA6Wait.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // lblNoteLeft
            // 
            this.lblNoteLeft.AutoEllipsis = true;
            this.lblNoteLeft.BackColor = System.Drawing.Color.Transparent;
            this.lblNoteLeft.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblNoteLeft.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblNoteLeft.Location = new System.Drawing.Point(16, 580);
            this.lblNoteLeft.Name = "lblNoteLeft";
            this.lblNoteLeft.Size = new System.Drawing.Size(1700, 22);
            this.lblNoteLeft.TabIndex = 4;
            this.lblNoteLeft.Text = "注：每张工位卡 = 该工位的「到拍照位」按钮 + 「回待料位」按钮（Z 回该工位 WaitZ，原独立等待位卡已并入本卡）；拍照位来自 StationPara.in" +
    "i 各工位参数页。执行前会弹窗确认，执行期间全部按钮禁用。";
            // 
            // lblStatusLeft
            // 
            this.lblStatusLeft.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusLeft.AutoEllipsis = true;
            this.lblStatusLeft.BackColor = System.Drawing.Color.Transparent;
            this.lblStatusLeft.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.lblStatusLeft.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblStatusLeft.Location = new System.Drawing.Point(22, 623);
            this.lblStatusLeft.Name = "lblStatusLeft";
            this.lblStatusLeft.Size = new System.Drawing.Size(1702, 30);
            this.lblStatusLeft.TabIndex = 5;
            this.lblStatusLeft.Text = "状态：就绪";
            // 
            // tabItem_QuickLeft
            // 
            this.tabItem_QuickLeft.AttachedControl = this.tabPage_QuickLeft;
            this.tabItem_QuickLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(195)))), ((int)(((byte)(216)))), ((int)(((byte)(236)))));
            this.tabItem_QuickLeft.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(242)))), ((int)(((byte)(250)))));
            this.tabItem_QuickLeft.Name = "tabItem_QuickLeft";
            this.tabItem_QuickLeft.Text = "左工位（A 转盘）";
            this.tabItem_QuickLeft.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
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
            this.tabPage_QuickTray.ResumeLayout(false);
            this.tabPage_QuickTray.PerformLayout();
            this.flowTrayLeft.ResumeLayout(false);
            this.pLTray1.ResumeLayout(false);
            this.pLTray2.ResumeLayout(false);
            this.pLTray3.ResumeLayout(false);
            this.pLTrayPhoto.ResumeLayout(false);
            this.pLTrayPhoto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLTray)).EndInit();
            this.pLTraySafe.ResumeLayout(false);
            this.flowTrayRight.ResumeLayout(false);
            this.pRTray1.ResumeLayout(false);
            this.pRTray2.ResumeLayout(false);
            this.pRTray3.ResumeLayout(false);
            this.pRTrayPhoto.ResumeLayout(false);
            this.pRTrayPhoto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRTray)).EndInit();
            this.pRTraySafe.ResumeLayout(false);
            this.tabPage_QuickRight.ResumeLayout(false);
            this.tabPage_QuickRight.PerformLayout();
            this.flowPhotoRight.ResumeLayout(false);
            this.pRB2.ResumeLayout(false);
            this.pRB4.ResumeLayout(false);
            this.pRB5.ResumeLayout(false);
            this.pRB6.ResumeLayout(false);
            this.pRB8.ResumeLayout(false);
            this.tabPage_QuickLeft.ResumeLayout(false);
            this.tabPage_QuickLeft.PerformLayout();
            this.flowPhotoLeft.ResumeLayout(false);
            this.pLA3.ResumeLayout(false);
            this.pLA4.ResumeLayout(false);
            this.pLA5.ResumeLayout(false);
            this.pLA6.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
    }
}
