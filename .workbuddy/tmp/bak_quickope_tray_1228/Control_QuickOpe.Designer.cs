namespace AttachMachine
{
    partial class Control_QuickOpe
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        //===== 2026-12-28 修改：左/右工位各补 6 张「各工位相机拍照位」卡片（A3/A4/A5/A6、B4/B5/B6），
        //      卡片统一压缩为 322×112、5 列一行，整页三块内容（相机拍照位 / 等待位 / 说明+状态）不滚动即可放下 =====
        private DevComponents.DotNetBar.TabControl tabControl_Quick;
        private DevComponents.DotNetBar.TabControlPanel tabPage_QuickLeft;
        private DevComponents.DotNetBar.TabItem tabItem_QuickLeft;
        private DevComponents.DotNetBar.TabControlPanel tabPage_QuickRight;
        private DevComponents.DotNetBar.TabItem tabItem_QuickRight;
        private System.Windows.Forms.Label lblGroupPhotoLeft;
        private System.Windows.Forms.Label lblGroupWaitLeft;
        private System.Windows.Forms.Label lblNoteLeft;
        private System.Windows.Forms.Label lblStatusLeft;
        private System.Windows.Forms.Label lblGroupPhotoRight;
        private System.Windows.Forms.Label lblGroupWaitRight;
        private System.Windows.Forms.Label lblNoteRight;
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
        private System.Windows.Forms.ComboBox cmbLTray;
        private System.Windows.Forms.NumericUpDown numLTray;
        private System.Windows.Forms.Label lblLTrayCell;
        private System.Windows.Forms.Button btnLTrayPhoto;
        private System.Windows.Forms.Panel pLA3Cam;
        private System.Windows.Forms.Label lblLA3CamT;
        private System.Windows.Forms.Label lblLA3CamD;
        private System.Windows.Forms.Button btnLA3Cam;
        private System.Windows.Forms.Panel pLA4FeedCam;
        private System.Windows.Forms.Label lblLA4FeedCamT;
        private System.Windows.Forms.Label lblLA4FeedCamD;
        private System.Windows.Forms.Button btnLA4FeedCam;
        private System.Windows.Forms.Panel pLA4CheckCam;
        private System.Windows.Forms.Label lblLA4CheckCamT;
        private System.Windows.Forms.Label lblLA4CheckCamD;
        private System.Windows.Forms.Button btnLA4CheckCam;
        private System.Windows.Forms.Panel pLA5UpCam;
        private System.Windows.Forms.Label lblLA5UpCamT;
        private System.Windows.Forms.Label lblLA5UpCamD;
        private System.Windows.Forms.Button btnLA5UpCam;
        private System.Windows.Forms.Panel pLA5DownCam;
        private System.Windows.Forms.Label lblLA5DownCamT;
        private System.Windows.Forms.Label lblLA5DownCamD;
        private System.Windows.Forms.Button btnLA5DownCam;
        private System.Windows.Forms.Panel pLA6Cam;
        private System.Windows.Forms.Label lblLA6CamT;
        private System.Windows.Forms.Label lblLA6CamD;
        private System.Windows.Forms.Button btnLA6Cam;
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
        private System.Windows.Forms.ComboBox cmbRTray;
        private System.Windows.Forms.NumericUpDown numRTray;
        private System.Windows.Forms.Label lblRTrayCell;
        private System.Windows.Forms.Button btnRTrayPhoto;
        private System.Windows.Forms.Panel pRB4FeedCam;
        private System.Windows.Forms.Label lblRB4FeedCamT;
        private System.Windows.Forms.Label lblRB4FeedCamD;
        private System.Windows.Forms.Button btnRB4FeedCam;
        private System.Windows.Forms.Panel pRB4GuidCam;
        private System.Windows.Forms.Label lblRB4GuidCamT;
        private System.Windows.Forms.Label lblRB4GuidCamD;
        private System.Windows.Forms.Button btnRB4GuidCam;
        private System.Windows.Forms.Panel pRB4CheckCam;
        private System.Windows.Forms.Label lblRB4CheckCamT;
        private System.Windows.Forms.Label lblRB4CheckCamD;
        private System.Windows.Forms.Button btnRB4CheckCam;
        private System.Windows.Forms.Panel pRB5UpCam;
        private System.Windows.Forms.Label lblRB5UpCamT;
        private System.Windows.Forms.Label lblRB5UpCamD;
        private System.Windows.Forms.Button btnRB5UpCam;
        private System.Windows.Forms.Panel pRB5DownCam;
        private System.Windows.Forms.Label lblRB5DownCamT;
        private System.Windows.Forms.Label lblRB5DownCamD;
        private System.Windows.Forms.Button btnRB5DownCam;
        private System.Windows.Forms.Panel pRB6Cam;
        private System.Windows.Forms.Label lblRB6CamT;
        private System.Windows.Forms.Label lblRB6CamD;
        private System.Windows.Forms.Button btnRB6Cam;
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
            this.tabPage_QuickRight = new DevComponents.DotNetBar.TabControlPanel();
            this.tabItem_QuickLeft = new DevComponents.DotNetBar.TabItem(this.components);
            this.tabItem_QuickRight = new DevComponents.DotNetBar.TabItem(this.components);
            this.lblGroupPhotoLeft = new System.Windows.Forms.Label();
            this.lblGroupWaitLeft = new System.Windows.Forms.Label();
            this.lblNoteLeft = new System.Windows.Forms.Label();
            this.lblStatusLeft = new System.Windows.Forms.Label();
            this.lblGroupPhotoRight = new System.Windows.Forms.Label();
            this.lblGroupWaitRight = new System.Windows.Forms.Label();
            this.lblNoteRight = new System.Windows.Forms.Label();
            this.lblStatusRight = new System.Windows.Forms.Label();
            this.flowPhotoLeft = new System.Windows.Forms.FlowLayoutPanel();
            this.flowWaitLeft = new System.Windows.Forms.FlowLayoutPanel();
            this.flowPhotoRight = new System.Windows.Forms.FlowLayoutPanel();
            this.flowWaitRight = new System.Windows.Forms.FlowLayoutPanel();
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
            this.btnLTrayPhoto = new System.Windows.Forms.Button();
            this.cmbLTray = new System.Windows.Forms.ComboBox();
            this.numLTray = new System.Windows.Forms.NumericUpDown();
            this.lblLTrayCell = new System.Windows.Forms.Label();
            this.pLA3Cam = new System.Windows.Forms.Panel();
            this.lblLA3CamT = new System.Windows.Forms.Label();
            this.lblLA3CamD = new System.Windows.Forms.Label();
            this.btnLA3Cam = new System.Windows.Forms.Button();
            this.pLA4FeedCam = new System.Windows.Forms.Panel();
            this.lblLA4FeedCamT = new System.Windows.Forms.Label();
            this.lblLA4FeedCamD = new System.Windows.Forms.Label();
            this.btnLA4FeedCam = new System.Windows.Forms.Button();
            this.pLA4CheckCam = new System.Windows.Forms.Panel();
            this.lblLA4CheckCamT = new System.Windows.Forms.Label();
            this.lblLA4CheckCamD = new System.Windows.Forms.Label();
            this.btnLA4CheckCam = new System.Windows.Forms.Button();
            this.pLA5UpCam = new System.Windows.Forms.Panel();
            this.lblLA5UpCamT = new System.Windows.Forms.Label();
            this.lblLA5UpCamD = new System.Windows.Forms.Label();
            this.btnLA5UpCam = new System.Windows.Forms.Button();
            this.pLA5DownCam = new System.Windows.Forms.Panel();
            this.lblLA5DownCamT = new System.Windows.Forms.Label();
            this.lblLA5DownCamD = new System.Windows.Forms.Label();
            this.btnLA5DownCam = new System.Windows.Forms.Button();
            this.pLA6Cam = new System.Windows.Forms.Panel();
            this.lblLA6CamT = new System.Windows.Forms.Label();
            this.lblLA6CamD = new System.Windows.Forms.Label();
            this.btnLA6Cam = new System.Windows.Forms.Button();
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
            this.btnRTrayPhoto = new System.Windows.Forms.Button();
            this.cmbRTray = new System.Windows.Forms.ComboBox();
            this.numRTray = new System.Windows.Forms.NumericUpDown();
            this.lblRTrayCell = new System.Windows.Forms.Label();
            this.pRB4FeedCam = new System.Windows.Forms.Panel();
            this.lblRB4FeedCamT = new System.Windows.Forms.Label();
            this.lblRB4FeedCamD = new System.Windows.Forms.Label();
            this.btnRB4FeedCam = new System.Windows.Forms.Button();
            this.pRB4GuidCam = new System.Windows.Forms.Panel();
            this.lblRB4GuidCamT = new System.Windows.Forms.Label();
            this.lblRB4GuidCamD = new System.Windows.Forms.Label();
            this.btnRB4GuidCam = new System.Windows.Forms.Button();
            this.pRB4CheckCam = new System.Windows.Forms.Panel();
            this.lblRB4CheckCamT = new System.Windows.Forms.Label();
            this.lblRB4CheckCamD = new System.Windows.Forms.Label();
            this.btnRB4CheckCam = new System.Windows.Forms.Button();
            this.pRB5UpCam = new System.Windows.Forms.Panel();
            this.lblRB5UpCamT = new System.Windows.Forms.Label();
            this.lblRB5UpCamD = new System.Windows.Forms.Label();
            this.btnRB5UpCam = new System.Windows.Forms.Button();
            this.pRB5DownCam = new System.Windows.Forms.Panel();
            this.lblRB5DownCamT = new System.Windows.Forms.Label();
            this.lblRB5DownCamD = new System.Windows.Forms.Label();
            this.btnRB5DownCam = new System.Windows.Forms.Button();
            this.pRB6Cam = new System.Windows.Forms.Panel();
            this.lblRB6CamT = new System.Windows.Forms.Label();
            this.lblRB6CamD = new System.Windows.Forms.Label();
            this.btnRB6Cam = new System.Windows.Forms.Button();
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
            ((System.ComponentModel.ISupportInitialize)(this.tabControl_Quick)).BeginInit();
            this.tabControl_Quick.SuspendLayout();
            this.tabPage_QuickLeft.SuspendLayout();
            this.flowPhotoLeft.SuspendLayout();
            this.pLPhoto1.SuspendLayout();
            this.pLPhoto2.SuspendLayout();
            this.pLPhoto3.SuspendLayout();
            this.pLTrayPhoto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLTray)).BeginInit();
            this.pLA3Cam.SuspendLayout();
            this.pLA4FeedCam.SuspendLayout();
            this.pLA4CheckCam.SuspendLayout();
            this.pLA5UpCam.SuspendLayout();
            this.pLA5DownCam.SuspendLayout();
            this.pLA6Cam.SuspendLayout();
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
            this.pRB4FeedCam.SuspendLayout();
            this.pRB4GuidCam.SuspendLayout();
            this.pRB4CheckCam.SuspendLayout();
            this.pRB5UpCam.SuspendLayout();
            this.pRB5DownCam.SuspendLayout();
            this.pRB6Cam.SuspendLayout();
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
            this.tabControl_Quick.Controls.Add(this.tabPage_QuickRight);
            this.tabControl_Quick.Controls.Add(this.tabPage_QuickLeft);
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
            this.tabControl_Quick.Text = "快捷操作";
            // 
            // tabPage_QuickLeft
            // 
            this.tabPage_QuickLeft.Controls.Add(this.lblGroupPhotoLeft);
            this.tabPage_QuickLeft.Controls.Add(this.flowPhotoLeft);
            this.tabPage_QuickLeft.Controls.Add(this.lblGroupWaitLeft);
            this.tabPage_QuickLeft.Controls.Add(this.flowWaitLeft);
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
            this.lblGroupPhotoLeft.Size = new System.Drawing.Size(1054, 31);
            this.lblGroupPhotoLeft.TabIndex = 0;
            this.lblGroupPhotoLeft.Text = "一、相机拍照位（上料吸嘴 + Tray 盘 + A3/A4/A5/A6 各工位相机，一键运动到拍照位）";
            // 
            // flowPhotoLeft
            // 
            this.flowPhotoLeft.Controls.Add(this.pLPhoto1);
            this.flowPhotoLeft.Controls.Add(this.pLPhoto2);
            this.flowPhotoLeft.Controls.Add(this.pLPhoto3);
            this.flowPhotoLeft.Controls.Add(this.pLTrayPhoto);
            this.flowPhotoLeft.Controls.Add(this.pLA3Cam);
            this.flowPhotoLeft.Controls.Add(this.pLA4FeedCam);
            this.flowPhotoLeft.Controls.Add(this.pLA4CheckCam);
            this.flowPhotoLeft.Controls.Add(this.pLA5UpCam);
            this.flowPhotoLeft.Controls.Add(this.pLA5DownCam);
            this.flowPhotoLeft.Controls.Add(this.pLA6Cam);
            this.flowPhotoLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.flowPhotoLeft.Location = new System.Drawing.Point(20, 42);
            this.flowPhotoLeft.Name = "flowPhotoLeft";
            this.flowPhotoLeft.Size = new System.Drawing.Size(1700, 250);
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
            this.pLPhoto1.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLPhoto1.Name = "pLPhoto1";
            this.pLPhoto1.Size = new System.Drawing.Size(322, 112);
            this.pLPhoto1.TabIndex = 0;
            // 
            // lblLPhoto1T
            // 
            this.lblLPhoto1T.AutoEllipsis = true;
            this.lblLPhoto1T.BackColor = System.Drawing.Color.Transparent;
            this.lblLPhoto1T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLPhoto1T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLPhoto1T.Location = new System.Drawing.Point(10, 5);
            this.lblLPhoto1T.Name = "lblLPhoto1T";
            this.lblLPhoto1T.Size = new System.Drawing.Size(300, 23);
            this.lblLPhoto1T.TabIndex = 0;
            this.lblLPhoto1T.Text = "A1 上料 · 1号外壳夹爪（左搬运Z2）";
            // 
            // lblLPhoto1D
            // 
            this.lblLPhoto1D.AutoEllipsis = true;
            this.lblLPhoto1D.BackColor = System.Drawing.Color.Transparent;
            this.lblLPhoto1D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLPhoto1D.Location = new System.Drawing.Point(10, 29);
            this.lblLPhoto1D.Size = new System.Drawing.Size(300, 19);
            this.lblLPhoto1D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLPhoto1D.Name = "lblLPhoto1D";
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
            this.btnLPhoto1.Location = new System.Drawing.Point(10, 64);
            this.btnLPhoto1.Size = new System.Drawing.Size(300, 34);
            this.btnLPhoto1.TabIndex = 2;
            this.btnLPhoto1.Name = "btnLPhoto1";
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
            this.pLPhoto2.Location = new System.Drawing.Point(8, 7);
            this.pLPhoto2.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLPhoto2.Name = "pLPhoto2";
            this.pLPhoto2.Size = new System.Drawing.Size(322, 112);
            this.pLPhoto2.TabIndex = 1;
            // 
            // lblLPhoto2T
            // 
            this.lblLPhoto2T.AutoEllipsis = true;
            this.lblLPhoto2T.BackColor = System.Drawing.Color.Transparent;
            this.lblLPhoto2T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLPhoto2T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLPhoto2T.Location = new System.Drawing.Point(10, 5);
            this.lblLPhoto2T.Name = "lblLPhoto2T";
            this.lblLPhoto2T.Size = new System.Drawing.Size(300, 23);
            this.lblLPhoto2T.TabIndex = 0;
            this.lblLPhoto2T.Text = "A1 上料 · 2号G2吸头（左搬运Z3）";
            // 
            // lblLPhoto2D
            // 
            this.lblLPhoto2D.AutoEllipsis = true;
            this.lblLPhoto2D.BackColor = System.Drawing.Color.Transparent;
            this.lblLPhoto2D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLPhoto2D.Location = new System.Drawing.Point(10, 29);
            this.lblLPhoto2D.Size = new System.Drawing.Size(300, 19);
            this.lblLPhoto2D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLPhoto2D.Name = "lblLPhoto2D";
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
            this.btnLPhoto2.Location = new System.Drawing.Point(10, 64);
            this.btnLPhoto2.Size = new System.Drawing.Size(300, 34);
            this.btnLPhoto2.TabIndex = 2;
            this.btnLPhoto2.Name = "btnLPhoto2";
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
            this.pLPhoto3.Location = new System.Drawing.Point(8, 7);
            this.pLPhoto3.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLPhoto3.Name = "pLPhoto3";
            this.pLPhoto3.Size = new System.Drawing.Size(322, 112);
            this.pLPhoto3.TabIndex = 2;
            // 
            // lblLPhoto3T
            // 
            this.lblLPhoto3T.AutoEllipsis = true;
            this.lblLPhoto3T.BackColor = System.Drawing.Color.Transparent;
            this.lblLPhoto3T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLPhoto3T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLPhoto3T.Location = new System.Drawing.Point(10, 5);
            this.lblLPhoto3T.Name = "lblLPhoto3T";
            this.lblLPhoto3T.Size = new System.Drawing.Size(300, 23);
            this.lblLPhoto3T.TabIndex = 0;
            this.lblLPhoto3T.Text = "A1 上料 · 3号G3吸头（左搬运Z4）";
            // 
            // lblLPhoto3D
            // 
            this.lblLPhoto3D.AutoEllipsis = true;
            this.lblLPhoto3D.BackColor = System.Drawing.Color.Transparent;
            this.lblLPhoto3D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLPhoto3D.Location = new System.Drawing.Point(10, 29);
            this.lblLPhoto3D.Size = new System.Drawing.Size(300, 19);
            this.lblLPhoto3D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLPhoto3D.Name = "lblLPhoto3D";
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
            this.btnLPhoto3.Location = new System.Drawing.Point(10, 64);
            this.btnLPhoto3.Size = new System.Drawing.Size(300, 34);
            this.btnLPhoto3.TabIndex = 2;
            this.btnLPhoto3.Name = "btnLPhoto3";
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
            this.pLTrayPhoto.Location = new System.Drawing.Point(8, 7);
            this.pLTrayPhoto.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLTrayPhoto.Name = "pLTrayPhoto";
            this.pLTrayPhoto.Size = new System.Drawing.Size(322, 112);
            this.pLTrayPhoto.TabIndex = 3;
            // 
            // lblLTrayPhotoT
            // 
            this.lblLTrayPhotoT.AutoEllipsis = true;
            this.lblLTrayPhotoT.BackColor = System.Drawing.Color.Transparent;
            this.lblLTrayPhotoT.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLTrayPhotoT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLTrayPhotoT.Location = new System.Drawing.Point(10, 5);
            this.lblLTrayPhotoT.Name = "lblLTrayPhotoT";
            this.lblLTrayPhotoT.Size = new System.Drawing.Size(300, 23);
            this.lblLTrayPhotoT.TabIndex = 0;
            this.lblLTrayPhotoT.Text = "拍照 Tray 盘（左搬运Z1 · 选Tray+穴位）";
            // 
            // lblLTrayPhotoD
            // 
            this.lblLTrayPhotoD.AutoEllipsis = true;
            this.lblLTrayPhotoD.BackColor = System.Drawing.Color.Transparent;
            this.lblLTrayPhotoD.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblLTrayPhotoD.Location = new System.Drawing.Point(10, 28);
            this.lblLTrayPhotoD.Size = new System.Drawing.Size(300, 18);
            this.lblLTrayPhotoD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLTrayPhotoD.Name = "lblLTrayPhotoD";
            this.lblLTrayPhotoD.TabIndex = 1;
            this.lblLTrayPhotoD.Text = "先X/Y到穴位拍照位，再Z到拍照Z";
            // 
            // cmbLTray
            // 
            this.cmbLTray.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLTray.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.cmbLTray.FormattingEnabled = true;
            this.cmbLTray.Items.AddRange(new object[] {
            "外壳Tray（A1上料）",
            "镜头Tray（G2基准）",
            "镜头Tray（G3基准）"});
            this.cmbLTray.Location = new System.Drawing.Point(10, 48);
            this.cmbLTray.Name = "cmbLTray";
            this.cmbLTray.Size = new System.Drawing.Size(178, 25);
            this.cmbLTray.TabIndex = 2;
            // 
            // lblLTrayCell
            // 
            this.lblLTrayCell.AutoSize = true;
            this.lblLTrayCell.BackColor = System.Drawing.Color.Transparent;
            this.lblLTrayCell.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLTrayCell.Location = new System.Drawing.Point(192, 51);
            this.lblLTrayCell.Name = "lblLTrayCell";
            this.lblLTrayCell.Size = new System.Drawing.Size(28, 16);
            this.lblLTrayCell.TabIndex = 3;
            this.lblLTrayCell.Text = "穴位";
            // 
            // numLTray
            // 
            this.numLTray.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.numLTray.Location = new System.Drawing.Point(222, 44);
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
            this.numLTray.Size = new System.Drawing.Size(58, 25);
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
            this.btnLTrayPhoto.Location = new System.Drawing.Point(10, 77);
            this.btnLTrayPhoto.Size = new System.Drawing.Size(300, 30);
            this.btnLTrayPhoto.TabIndex = 5;
            this.btnLTrayPhoto.Name = "btnLTrayPhoto";
            this.btnLTrayPhoto.Text = "一键到Tray拍照位";
            this.btnLTrayPhoto.UseVisualStyleBackColor = false;
            this.btnLTrayPhoto.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pLA3Cam
            // 
            this.pLA3Cam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLA3Cam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLA3Cam.Controls.Add(this.lblLA3CamT);
            this.pLA3Cam.Controls.Add(this.lblLA3CamD);
            this.pLA3Cam.Controls.Add(this.btnLA3Cam);
            this.pLA3Cam.Location = new System.Drawing.Point(8, 7);
            this.pLA3Cam.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLA3Cam.Name = "pLA3Cam";
            this.pLA3Cam.Size = new System.Drawing.Size(322, 112);
            this.pLA3Cam.TabIndex = 4;
            // 
            // lblLA3CamT
            // 
            this.lblLA3CamT.AutoEllipsis = true;
            this.lblLA3CamT.BackColor = System.Drawing.Color.Transparent;
            this.lblLA3CamT.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLA3CamT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLA3CamT.Location = new System.Drawing.Point(10, 5);
            this.lblLA3CamT.Name = "lblLA3CamT";
            this.lblLA3CamT.Size = new System.Drawing.Size(300, 23);
            this.lblLA3CamT.TabIndex = 0;
            this.lblLA3CamT.Text = "A3 下层涂脂 · 涂脂检测上相机";
            // 
            // lblLA3CamD
            // 
            this.lblLA3CamD.AutoEllipsis = true;
            this.lblLA3CamD.BackColor = System.Drawing.Color.Transparent;
            this.lblLA3CamD.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLA3CamD.Location = new System.Drawing.Point(10, 29);
            this.lblLA3CamD.Size = new System.Drawing.Size(300, 19);
            this.lblLA3CamD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLA3CamD.Name = "lblLA3CamD";
            this.lblLA3CamD.TabIndex = 1;
            this.lblLA3CamD.Text = "X/Y/Z→A3Glue.UpPhotoX/Y/Z";
            // 
            // btnLA3Cam
            // 
            this.btnLA3Cam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLA3Cam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLA3Cam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLA3Cam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLA3Cam.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnLA3Cam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLA3Cam.Location = new System.Drawing.Point(10, 64);
            this.btnLA3Cam.Size = new System.Drawing.Size(300, 34);
            this.btnLA3Cam.TabIndex = 2;
            this.btnLA3Cam.Name = "btnLA3Cam";
            this.btnLA3Cam.Text = "一键到拍照位";
            this.btnLA3Cam.UseVisualStyleBackColor = false;
            this.btnLA3Cam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pLA4FeedCam
            // 
            this.pLA4FeedCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLA4FeedCam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLA4FeedCam.Controls.Add(this.lblLA4FeedCamT);
            this.pLA4FeedCam.Controls.Add(this.lblLA4FeedCamD);
            this.pLA4FeedCam.Controls.Add(this.btnLA4FeedCam);
            this.pLA4FeedCam.Location = new System.Drawing.Point(8, 7);
            this.pLA4FeedCam.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLA4FeedCam.Name = "pLA4FeedCam";
            this.pLA4FeedCam.Size = new System.Drawing.Size(322, 112);
            this.pLA4FeedCam.TabIndex = 5;
            // 
            // lblLA4FeedCamT
            // 
            this.lblLA4FeedCamT.AutoEllipsis = true;
            this.lblLA4FeedCamT.BackColor = System.Drawing.Color.Transparent;
            this.lblLA4FeedCamT.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLA4FeedCamT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLA4FeedCamT.Location = new System.Drawing.Point(10, 5);
            this.lblLA4FeedCamT.Name = "lblLA4FeedCamT";
            this.lblLA4FeedCamT.Size = new System.Drawing.Size(300, 23);
            this.lblLA4FeedCamT.TabIndex = 0;
            this.lblLA4FeedCamT.Text = "A4 装珠 · 供料/取料复检相机";
            // 
            // lblLA4FeedCamD
            // 
            this.lblLA4FeedCamD.AutoEllipsis = true;
            this.lblLA4FeedCamD.BackColor = System.Drawing.Color.Transparent;
            this.lblLA4FeedCamD.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLA4FeedCamD.Location = new System.Drawing.Point(10, 29);
            this.lblLA4FeedCamD.Size = new System.Drawing.Size(300, 19);
            this.lblLA4FeedCamD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLA4FeedCamD.Name = "lblLA4FeedCamD";
            this.lblLA4FeedCamD.TabIndex = 1;
            this.lblLA4FeedCamD.Text = "X→FeedPhotoAvoidX，Z→WaitZ";
            // 
            // btnLA4FeedCam
            // 
            this.btnLA4FeedCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLA4FeedCam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLA4FeedCam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLA4FeedCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLA4FeedCam.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnLA4FeedCam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLA4FeedCam.Location = new System.Drawing.Point(10, 64);
            this.btnLA4FeedCam.Size = new System.Drawing.Size(300, 34);
            this.btnLA4FeedCam.TabIndex = 2;
            this.btnLA4FeedCam.Name = "btnLA4FeedCam";
            this.btnLA4FeedCam.Text = "一键到拍照位";
            this.btnLA4FeedCam.UseVisualStyleBackColor = false;
            this.btnLA4FeedCam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pLA4CheckCam
            // 
            this.pLA4CheckCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLA4CheckCam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLA4CheckCam.Controls.Add(this.lblLA4CheckCamT);
            this.pLA4CheckCam.Controls.Add(this.lblLA4CheckCamD);
            this.pLA4CheckCam.Controls.Add(this.btnLA4CheckCam);
            this.pLA4CheckCam.Location = new System.Drawing.Point(8, 7);
            this.pLA4CheckCam.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLA4CheckCam.Name = "pLA4CheckCam";
            this.pLA4CheckCam.Size = new System.Drawing.Size(322, 112);
            this.pLA4CheckCam.TabIndex = 6;
            // 
            // lblLA4CheckCamT
            // 
            this.lblLA4CheckCamT.AutoEllipsis = true;
            this.lblLA4CheckCamT.BackColor = System.Drawing.Color.Transparent;
            this.lblLA4CheckCamT.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLA4CheckCamT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLA4CheckCamT.Location = new System.Drawing.Point(10, 5);
            this.lblLA4CheckCamT.Name = "lblLA4CheckCamT";
            this.lblLA4CheckCamT.Size = new System.Drawing.Size(300, 23);
            this.lblLA4CheckCamT.TabIndex = 0;
            this.lblLA4CheckCamT.Text = "A4 装珠 · 装后检测相机";
            // 
            // lblLA4CheckCamD
            // 
            this.lblLA4CheckCamD.AutoEllipsis = true;
            this.lblLA4CheckCamD.BackColor = System.Drawing.Color.Transparent;
            this.lblLA4CheckCamD.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLA4CheckCamD.Location = new System.Drawing.Point(10, 29);
            this.lblLA4CheckCamD.Size = new System.Drawing.Size(300, 19);
            this.lblLA4CheckCamD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLA4CheckCamD.Name = "lblLA4CheckCamD";
            this.lblLA4CheckCamD.TabIndex = 1;
            this.lblLA4CheckCamD.Text = "X→CheckPhotoX，Z→WaitZ";
            // 
            // btnLA4CheckCam
            // 
            this.btnLA4CheckCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLA4CheckCam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLA4CheckCam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLA4CheckCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLA4CheckCam.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnLA4CheckCam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLA4CheckCam.Location = new System.Drawing.Point(10, 64);
            this.btnLA4CheckCam.Size = new System.Drawing.Size(300, 34);
            this.btnLA4CheckCam.TabIndex = 2;
            this.btnLA4CheckCam.Name = "btnLA4CheckCam";
            this.btnLA4CheckCam.Text = "一键到拍照位";
            this.btnLA4CheckCam.UseVisualStyleBackColor = false;
            this.btnLA4CheckCam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pLA5UpCam
            // 
            this.pLA5UpCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLA5UpCam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLA5UpCam.Controls.Add(this.lblLA5UpCamT);
            this.pLA5UpCam.Controls.Add(this.lblLA5UpCamD);
            this.pLA5UpCam.Controls.Add(this.btnLA5UpCam);
            this.pLA5UpCam.Location = new System.Drawing.Point(8, 7);
            this.pLA5UpCam.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLA5UpCam.Name = "pLA5UpCam";
            this.pLA5UpCam.Size = new System.Drawing.Size(322, 112);
            this.pLA5UpCam.TabIndex = 7;
            // 
            // lblLA5UpCamT
            // 
            this.lblLA5UpCamT.AutoEllipsis = true;
            this.lblLA5UpCamT.BackColor = System.Drawing.Color.Transparent;
            this.lblLA5UpCamT.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLA5UpCamT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLA5UpCamT.Location = new System.Drawing.Point(10, 5);
            this.lblLA5UpCamT.Name = "lblLA5UpCamT";
            this.lblLA5UpCamT.Size = new System.Drawing.Size(300, 23);
            this.lblLA5UpCamT.TabIndex = 0;
            this.lblLA5UpCamT.Text = "A5 组装镜头 · 上相机（G2）";
            // 
            // lblLA5UpCamD
            // 
            this.lblLA5UpCamD.AutoEllipsis = true;
            this.lblLA5UpCamD.BackColor = System.Drawing.Color.Transparent;
            this.lblLA5UpCamD.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLA5UpCamD.Location = new System.Drawing.Point(10, 29);
            this.lblLA5UpCamD.Size = new System.Drawing.Size(300, 19);
            this.lblLA5UpCamD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLA5UpCamD.Name = "lblLA5UpCamD";
            this.lblLA5UpCamD.TabIndex = 1;
            this.lblLA5UpCamD.Text = "X/Y/Z→A5Lens.UpPhotoX/Y/Z";
            // 
            // btnLA5UpCam
            // 
            this.btnLA5UpCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLA5UpCam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLA5UpCam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLA5UpCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLA5UpCam.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnLA5UpCam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLA5UpCam.Location = new System.Drawing.Point(10, 64);
            this.btnLA5UpCam.Size = new System.Drawing.Size(300, 34);
            this.btnLA5UpCam.TabIndex = 2;
            this.btnLA5UpCam.Name = "btnLA5UpCam";
            this.btnLA5UpCam.Text = "一键到拍照位";
            this.btnLA5UpCam.UseVisualStyleBackColor = false;
            this.btnLA5UpCam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pLA5DownCam
            // 
            this.pLA5DownCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLA5DownCam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLA5DownCam.Controls.Add(this.lblLA5DownCamT);
            this.pLA5DownCam.Controls.Add(this.lblLA5DownCamD);
            this.pLA5DownCam.Controls.Add(this.btnLA5DownCam);
            this.pLA5DownCam.Location = new System.Drawing.Point(8, 7);
            this.pLA5DownCam.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLA5DownCam.Name = "pLA5DownCam";
            this.pLA5DownCam.Size = new System.Drawing.Size(322, 112);
            this.pLA5DownCam.TabIndex = 8;
            // 
            // lblLA5DownCamT
            // 
            this.lblLA5DownCamT.AutoEllipsis = true;
            this.lblLA5DownCamT.BackColor = System.Drawing.Color.Transparent;
            this.lblLA5DownCamT.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLA5DownCamT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLA5DownCamT.Location = new System.Drawing.Point(10, 5);
            this.lblLA5DownCamT.Name = "lblLA5DownCamT";
            this.lblLA5DownCamT.Size = new System.Drawing.Size(300, 23);
            this.lblLA5DownCamT.TabIndex = 0;
            this.lblLA5DownCamT.Text = "A5 组装镜头 · 下相机（G2）";
            // 
            // lblLA5DownCamD
            // 
            this.lblLA5DownCamD.AutoEllipsis = true;
            this.lblLA5DownCamD.BackColor = System.Drawing.Color.Transparent;
            this.lblLA5DownCamD.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLA5DownCamD.Location = new System.Drawing.Point(10, 29);
            this.lblLA5DownCamD.Size = new System.Drawing.Size(300, 19);
            this.lblLA5DownCamD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLA5DownCamD.Name = "lblLA5DownCamD";
            this.lblLA5DownCamD.TabIndex = 1;
            this.lblLA5DownCamD.Text = "X/Y/Z→A5Lens.DownPhotoX/Y/Z";
            // 
            // btnLA5DownCam
            // 
            this.btnLA5DownCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLA5DownCam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLA5DownCam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLA5DownCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLA5DownCam.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnLA5DownCam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLA5DownCam.Location = new System.Drawing.Point(10, 64);
            this.btnLA5DownCam.Size = new System.Drawing.Size(300, 34);
            this.btnLA5DownCam.TabIndex = 2;
            this.btnLA5DownCam.Name = "btnLA5DownCam";
            this.btnLA5DownCam.Text = "一键到拍照位";
            this.btnLA5DownCam.UseVisualStyleBackColor = false;
            this.btnLA5DownCam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pLA6Cam
            // 
            this.pLA6Cam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pLA6Cam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pLA6Cam.Controls.Add(this.lblLA6CamT);
            this.pLA6Cam.Controls.Add(this.lblLA6CamD);
            this.pLA6Cam.Controls.Add(this.btnLA6Cam);
            this.pLA6Cam.Location = new System.Drawing.Point(8, 7);
            this.pLA6Cam.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLA6Cam.Name = "pLA6Cam";
            this.pLA6Cam.Size = new System.Drawing.Size(322, 112);
            this.pLA6Cam.TabIndex = 9;
            // 
            // lblLA6CamT
            // 
            this.lblLA6CamT.AutoEllipsis = true;
            this.lblLA6CamT.BackColor = System.Drawing.Color.Transparent;
            this.lblLA6CamT.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLA6CamT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLA6CamT.Location = new System.Drawing.Point(10, 5);
            this.lblLA6CamT.Name = "lblLA6CamT";
            this.lblLA6CamT.Size = new System.Drawing.Size(300, 23);
            this.lblLA6CamT.TabIndex = 0;
            this.lblLA6CamT.Text = "A6 上层涂脂 · 涂脂上相机";
            // 
            // lblLA6CamD
            // 
            this.lblLA6CamD.AutoEllipsis = true;
            this.lblLA6CamD.BackColor = System.Drawing.Color.Transparent;
            this.lblLA6CamD.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLA6CamD.Location = new System.Drawing.Point(10, 29);
            this.lblLA6CamD.Size = new System.Drawing.Size(300, 19);
            this.lblLA6CamD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLA6CamD.Name = "lblLA6CamD";
            this.lblLA6CamD.TabIndex = 1;
            this.lblLA6CamD.Text = "X→UpPhotoX，Y→0，Z→UpPhotoZ";
            // 
            // btnLA6Cam
            // 
            this.btnLA6Cam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(230)))), ((int)(((byte)(246)))));
            this.btnLA6Cam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLA6Cam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(155)))), ((int)(((byte)(195)))));
            this.btnLA6Cam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLA6Cam.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnLA6Cam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnLA6Cam.Location = new System.Drawing.Point(10, 64);
            this.btnLA6Cam.Size = new System.Drawing.Size(300, 34);
            this.btnLA6Cam.TabIndex = 2;
            this.btnLA6Cam.Name = "btnLA6Cam";
            this.btnLA6Cam.Text = "一键到拍照位";
            this.btnLA6Cam.UseVisualStyleBackColor = false;
            this.btnLA6Cam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // lblGroupWaitLeft
            // 
            this.lblGroupWaitLeft.AutoSize = true;
            this.lblGroupWaitLeft.BackColor = System.Drawing.Color.Transparent;
            this.lblGroupWaitLeft.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold);
            this.lblGroupWaitLeft.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblGroupWaitLeft.Location = new System.Drawing.Point(22, 298);
            this.lblGroupWaitLeft.Name = "lblGroupWaitLeft";
            this.lblGroupWaitLeft.Size = new System.Drawing.Size(614, 31);
            this.lblGroupWaitLeft.TabIndex = 2;
            this.lblGroupWaitLeft.Text = "二、各工位等待位 / 安全高度（Z 轴一键回到示教高度）";
            // 
            // flowWaitLeft
            // 
            this.flowWaitLeft.Controls.Add(this.pLWait1);
            this.flowWaitLeft.Controls.Add(this.pLWait2);
            this.flowWaitLeft.Controls.Add(this.pLWait3);
            this.flowWaitLeft.Controls.Add(this.pLWait4);
            this.flowWaitLeft.Controls.Add(this.pLWait5);
            this.flowWaitLeft.Controls.Add(this.pLWait6);
            this.flowWaitLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.flowWaitLeft.Location = new System.Drawing.Point(20, 332);
            this.flowWaitLeft.Name = "flowWaitLeft";
            this.flowWaitLeft.Size = new System.Drawing.Size(1700, 250);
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
            this.pLWait1.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLWait1.Name = "pLWait1";
            this.pLWait1.Size = new System.Drawing.Size(322, 112);
            this.pLWait1.TabIndex = 0;
            // 
            // lblLWait1T
            // 
            this.lblLWait1T.AutoEllipsis = true;
            this.lblLWait1T.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait1T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLWait1T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLWait1T.Location = new System.Drawing.Point(10, 5);
            this.lblLWait1T.Name = "lblLWait1T";
            this.lblLWait1T.Size = new System.Drawing.Size(300, 23);
            this.lblLWait1T.TabIndex = 0;
            this.lblLWait1T.Text = "A1 上料搬运 · 三吸头回等待高度";
            // 
            // lblLWait1D
            // 
            this.lblLWait1D.AutoEllipsis = true;
            this.lblLWait1D.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait1D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLWait1D.Location = new System.Drawing.Point(10, 29);
            this.lblLWait1D.Size = new System.Drawing.Size(300, 19);
            this.lblLWait1D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLWait1D.Name = "lblLWait1D";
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
            this.btnLWait1.Location = new System.Drawing.Point(10, 64);
            this.btnLWait1.Size = new System.Drawing.Size(300, 34);
            this.btnLWait1.TabIndex = 2;
            this.btnLWait1.Name = "btnLWait1";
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
            this.pLWait2.Location = new System.Drawing.Point(8, 7);
            this.pLWait2.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLWait2.Name = "pLWait2";
            this.pLWait2.Size = new System.Drawing.Size(322, 112);
            this.pLWait2.TabIndex = 1;
            // 
            // lblLWait2T
            // 
            this.lblLWait2T.AutoEllipsis = true;
            this.lblLWait2T.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait2T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLWait2T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLWait2T.Location = new System.Drawing.Point(10, 5);
            this.lblLWait2T.Name = "lblLWait2T";
            this.lblLWait2T.Size = new System.Drawing.Size(300, 23);
            this.lblLWait2T.TabIndex = 0;
            this.lblLWait2T.Text = "A1 上料搬运 · 三吸头回安全高度";
            // 
            // lblLWait2D
            // 
            this.lblLWait2D.AutoEllipsis = true;
            this.lblLWait2D.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait2D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLWait2D.Location = new System.Drawing.Point(10, 29);
            this.lblLWait2D.Size = new System.Drawing.Size(300, 19);
            this.lblLWait2D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLWait2D.Name = "lblLWait2D";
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
            this.btnLWait2.Location = new System.Drawing.Point(10, 64);
            this.btnLWait2.Size = new System.Drawing.Size(300, 34);
            this.btnLWait2.TabIndex = 2;
            this.btnLWait2.Name = "btnLWait2";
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
            this.pLWait3.Location = new System.Drawing.Point(8, 7);
            this.pLWait3.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLWait3.Name = "pLWait3";
            this.pLWait3.Size = new System.Drawing.Size(322, 112);
            this.pLWait3.TabIndex = 2;
            // 
            // lblLWait3T
            // 
            this.lblLWait3T.AutoEllipsis = true;
            this.lblLWait3T.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait3T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLWait3T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLWait3T.Location = new System.Drawing.Point(10, 5);
            this.lblLWait3T.Name = "lblLWait3T";
            this.lblLWait3T.Size = new System.Drawing.Size(300, 23);
            this.lblLWait3T.TabIndex = 0;
            this.lblLWait3T.Text = "A3 下层擦脂 · Z 回等待位";
            // 
            // lblLWait3D
            // 
            this.lblLWait3D.AutoEllipsis = true;
            this.lblLWait3D.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait3D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLWait3D.Location = new System.Drawing.Point(10, 29);
            this.lblLWait3D.Size = new System.Drawing.Size(300, 19);
            this.lblLWait3D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLWait3D.Name = "lblLWait3D";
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
            this.btnLWait3.Location = new System.Drawing.Point(10, 64);
            this.btnLWait3.Size = new System.Drawing.Size(300, 34);
            this.btnLWait3.TabIndex = 2;
            this.btnLWait3.Name = "btnLWait3";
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
            this.pLWait4.Location = new System.Drawing.Point(8, 7);
            this.pLWait4.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLWait4.Name = "pLWait4";
            this.pLWait4.Size = new System.Drawing.Size(322, 112);
            this.pLWait4.TabIndex = 3;
            // 
            // lblLWait4T
            // 
            this.lblLWait4T.AutoEllipsis = true;
            this.lblLWait4T.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait4T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLWait4T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLWait4T.Location = new System.Drawing.Point(10, 5);
            this.lblLWait4T.Name = "lblLWait4T";
            this.lblLWait4T.Size = new System.Drawing.Size(300, 23);
            this.lblLWait4T.TabIndex = 0;
            this.lblLWait4T.Text = "A4 装珠 · Z 回等待位";
            // 
            // lblLWait4D
            // 
            this.lblLWait4D.AutoEllipsis = true;
            this.lblLWait4D.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait4D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLWait4D.Location = new System.Drawing.Point(10, 29);
            this.lblLWait4D.Size = new System.Drawing.Size(300, 19);
            this.lblLWait4D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLWait4D.Name = "lblLWait4D";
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
            this.btnLWait4.Location = new System.Drawing.Point(10, 64);
            this.btnLWait4.Size = new System.Drawing.Size(300, 34);
            this.btnLWait4.TabIndex = 2;
            this.btnLWait4.Name = "btnLWait4";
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
            this.pLWait5.Location = new System.Drawing.Point(8, 7);
            this.pLWait5.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLWait5.Name = "pLWait5";
            this.pLWait5.Size = new System.Drawing.Size(322, 112);
            this.pLWait5.TabIndex = 4;
            // 
            // lblLWait5T
            // 
            this.lblLWait5T.AutoEllipsis = true;
            this.lblLWait5T.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait5T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLWait5T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLWait5T.Location = new System.Drawing.Point(10, 5);
            this.lblLWait5T.Name = "lblLWait5T";
            this.lblLWait5T.Size = new System.Drawing.Size(300, 23);
            this.lblLWait5T.TabIndex = 0;
            this.lblLWait5T.Text = "A5 组装镜头 · Z 回等待位";
            // 
            // lblLWait5D
            // 
            this.lblLWait5D.AutoEllipsis = true;
            this.lblLWait5D.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait5D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLWait5D.Location = new System.Drawing.Point(10, 29);
            this.lblLWait5D.Size = new System.Drawing.Size(300, 19);
            this.lblLWait5D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLWait5D.Name = "lblLWait5D";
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
            this.btnLWait5.Location = new System.Drawing.Point(10, 64);
            this.btnLWait5.Size = new System.Drawing.Size(300, 34);
            this.btnLWait5.TabIndex = 2;
            this.btnLWait5.Name = "btnLWait5";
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
            this.pLWait6.Location = new System.Drawing.Point(8, 7);
            this.pLWait6.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pLWait6.Name = "pLWait6";
            this.pLWait6.Size = new System.Drawing.Size(322, 112);
            this.pLWait6.TabIndex = 5;
            // 
            // lblLWait6T
            // 
            this.lblLWait6T.AutoEllipsis = true;
            this.lblLWait6T.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait6T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLWait6T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblLWait6T.Location = new System.Drawing.Point(10, 5);
            this.lblLWait6T.Name = "lblLWait6T";
            this.lblLWait6T.Size = new System.Drawing.Size(300, 23);
            this.lblLWait6T.TabIndex = 0;
            this.lblLWait6T.Text = "A6 上层涂脂 · Z 回等待位";
            // 
            // lblLWait6D
            // 
            this.lblLWait6D.AutoEllipsis = true;
            this.lblLWait6D.BackColor = System.Drawing.Color.Transparent;
            this.lblLWait6D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLWait6D.Location = new System.Drawing.Point(10, 29);
            this.lblLWait6D.Size = new System.Drawing.Size(300, 19);
            this.lblLWait6D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblLWait6D.Name = "lblLWait6D";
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
            this.btnLWait6.Location = new System.Drawing.Point(10, 64);
            this.btnLWait6.Size = new System.Drawing.Size(300, 34);
            this.btnLWait6.TabIndex = 2;
            this.btnLWait6.Name = "btnLWait6";
            this.btnLWait6.Text = "回等待位";
            this.btnLWait6.UseVisualStyleBackColor = false;
            this.btnLWait6.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // lblNoteLeft
            // 
            this.lblNoteLeft.AutoEllipsis = true;
            this.lblNoteLeft.BackColor = System.Drawing.Color.Transparent;
            this.lblNoteLeft.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblNoteLeft.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblNoteLeft.Location = new System.Drawing.Point(24, 588);
            this.lblNoteLeft.Name = "lblNoteLeft";
            this.lblNoteLeft.Size = new System.Drawing.Size(1700, 22);
            this.lblNoteLeft.TabIndex = 4;
            this.lblNoteLeft.Text = "注：A1吸嘴 / Tray 拍照位来自旋转中心与 PickPutPara.ini；A3/A4/A5/A6 拍照位来自各工位参数页（StationPara.ini）。执行前会弹窗确认，执行期间全部按钮禁用。";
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
            this.tabItem_QuickLeft.Text = "◀ 左工位（A 转盘 · 上料/各工位相机）";
            this.tabItem_QuickLeft.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            // 
            // tabPage_QuickRight
            // 
            this.tabPage_QuickRight.Controls.Add(this.lblGroupPhotoRight);
            this.tabPage_QuickRight.Controls.Add(this.flowPhotoRight);
            this.tabPage_QuickRight.Controls.Add(this.lblGroupWaitRight);
            this.tabPage_QuickRight.Controls.Add(this.flowWaitRight);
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
            this.lblGroupPhotoRight.Size = new System.Drawing.Size(1054, 31);
            this.lblGroupPhotoRight.TabIndex = 0;
            this.lblGroupPhotoRight.Text = "一、相机拍照位（下料吸嘴 + Tray 盘 + B4/B5/B6 各工位相机，一键运动到拍照位）";
            // 
            // flowPhotoRight
            // 
            this.flowPhotoRight.Controls.Add(this.pRPhoto1);
            this.flowPhotoRight.Controls.Add(this.pRPhoto2);
            this.flowPhotoRight.Controls.Add(this.pRPhoto3);
            this.flowPhotoRight.Controls.Add(this.pRTrayPhoto);
            this.flowPhotoRight.Controls.Add(this.pRB4FeedCam);
            this.flowPhotoRight.Controls.Add(this.pRB4GuidCam);
            this.flowPhotoRight.Controls.Add(this.pRB4CheckCam);
            this.flowPhotoRight.Controls.Add(this.pRB5UpCam);
            this.flowPhotoRight.Controls.Add(this.pRB5DownCam);
            this.flowPhotoRight.Controls.Add(this.pRB6Cam);
            this.flowPhotoRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.flowPhotoRight.Location = new System.Drawing.Point(20, 42);
            this.flowPhotoRight.Name = "flowPhotoRight";
            this.flowPhotoRight.Size = new System.Drawing.Size(1700, 250);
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
            this.pRPhoto1.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRPhoto1.Name = "pRPhoto1";
            this.pRPhoto1.Size = new System.Drawing.Size(322, 112);
            this.pRPhoto1.TabIndex = 0;
            // 
            // lblRPhoto1T
            // 
            this.lblRPhoto1T.AutoEllipsis = true;
            this.lblRPhoto1T.BackColor = System.Drawing.Color.Transparent;
            this.lblRPhoto1T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRPhoto1T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRPhoto1T.Location = new System.Drawing.Point(10, 5);
            this.lblRPhoto1T.Name = "lblRPhoto1T";
            this.lblRPhoto1T.Size = new System.Drawing.Size(300, 23);
            this.lblRPhoto1T.TabIndex = 0;
            this.lblRPhoto1T.Text = "B1 下料 · 1号G3吸头（右搬运Z1）";
            // 
            // lblRPhoto1D
            // 
            this.lblRPhoto1D.AutoEllipsis = true;
            this.lblRPhoto1D.BackColor = System.Drawing.Color.Transparent;
            this.lblRPhoto1D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRPhoto1D.Location = new System.Drawing.Point(10, 29);
            this.lblRPhoto1D.Size = new System.Drawing.Size(300, 19);
            this.lblRPhoto1D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRPhoto1D.Name = "lblRPhoto1D";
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
            this.btnRPhoto1.Location = new System.Drawing.Point(10, 64);
            this.btnRPhoto1.Size = new System.Drawing.Size(300, 34);
            this.btnRPhoto1.TabIndex = 2;
            this.btnRPhoto1.Name = "btnRPhoto1";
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
            this.pRPhoto2.Location = new System.Drawing.Point(8, 7);
            this.pRPhoto2.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRPhoto2.Name = "pRPhoto2";
            this.pRPhoto2.Size = new System.Drawing.Size(322, 112);
            this.pRPhoto2.TabIndex = 1;
            // 
            // lblRPhoto2T
            // 
            this.lblRPhoto2T.AutoEllipsis = true;
            this.lblRPhoto2T.BackColor = System.Drawing.Color.Transparent;
            this.lblRPhoto2T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRPhoto2T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRPhoto2T.Location = new System.Drawing.Point(10, 5);
            this.lblRPhoto2T.Name = "lblRPhoto2T";
            this.lblRPhoto2T.Size = new System.Drawing.Size(300, 23);
            this.lblRPhoto2T.TabIndex = 0;
            this.lblRPhoto2T.Text = "B1 下料 · 2号成品夹爪（右搬运Z2）";
            // 
            // lblRPhoto2D
            // 
            this.lblRPhoto2D.AutoEllipsis = true;
            this.lblRPhoto2D.BackColor = System.Drawing.Color.Transparent;
            this.lblRPhoto2D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRPhoto2D.Location = new System.Drawing.Point(10, 29);
            this.lblRPhoto2D.Size = new System.Drawing.Size(300, 19);
            this.lblRPhoto2D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRPhoto2D.Name = "lblRPhoto2D";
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
            this.btnRPhoto2.Location = new System.Drawing.Point(10, 64);
            this.btnRPhoto2.Size = new System.Drawing.Size(300, 34);
            this.btnRPhoto2.TabIndex = 2;
            this.btnRPhoto2.Name = "btnRPhoto2";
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
            this.pRPhoto3.Location = new System.Drawing.Point(8, 7);
            this.pRPhoto3.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRPhoto3.Name = "pRPhoto3";
            this.pRPhoto3.Size = new System.Drawing.Size(322, 112);
            this.pRPhoto3.TabIndex = 2;
            // 
            // lblRPhoto3T
            // 
            this.lblRPhoto3T.AutoEllipsis = true;
            this.lblRPhoto3T.BackColor = System.Drawing.Color.Transparent;
            this.lblRPhoto3T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRPhoto3T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRPhoto3T.Location = new System.Drawing.Point(10, 5);
            this.lblRPhoto3T.Name = "lblRPhoto3T";
            this.lblRPhoto3T.Size = new System.Drawing.Size(300, 23);
            this.lblRPhoto3T.TabIndex = 0;
            this.lblRPhoto3T.Text = "B1 下料 · 3号底盖吸嘴（右搬运Z3）";
            // 
            // lblRPhoto3D
            // 
            this.lblRPhoto3D.AutoEllipsis = true;
            this.lblRPhoto3D.BackColor = System.Drawing.Color.Transparent;
            this.lblRPhoto3D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRPhoto3D.Location = new System.Drawing.Point(10, 29);
            this.lblRPhoto3D.Size = new System.Drawing.Size(300, 19);
            this.lblRPhoto3D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRPhoto3D.Name = "lblRPhoto3D";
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
            this.btnRPhoto3.Location = new System.Drawing.Point(10, 64);
            this.btnRPhoto3.Size = new System.Drawing.Size(300, 34);
            this.btnRPhoto3.TabIndex = 2;
            this.btnRPhoto3.Name = "btnRPhoto3";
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
            this.pRTrayPhoto.Location = new System.Drawing.Point(8, 7);
            this.pRTrayPhoto.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRTrayPhoto.Name = "pRTrayPhoto";
            this.pRTrayPhoto.Size = new System.Drawing.Size(322, 112);
            this.pRTrayPhoto.TabIndex = 3;
            // 
            // lblRTrayPhotoT
            // 
            this.lblRTrayPhotoT.AutoEllipsis = true;
            this.lblRTrayPhotoT.BackColor = System.Drawing.Color.Transparent;
            this.lblRTrayPhotoT.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRTrayPhotoT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRTrayPhotoT.Location = new System.Drawing.Point(10, 5);
            this.lblRTrayPhotoT.Name = "lblRTrayPhotoT";
            this.lblRTrayPhotoT.Size = new System.Drawing.Size(300, 23);
            this.lblRTrayPhotoT.TabIndex = 0;
            this.lblRTrayPhotoT.Text = "拍照 Tray 盘（右搬运Z4 · 选Tray+穴位）";
            // 
            // lblRTrayPhotoD
            // 
            this.lblRTrayPhotoD.AutoEllipsis = true;
            this.lblRTrayPhotoD.BackColor = System.Drawing.Color.Transparent;
            this.lblRTrayPhotoD.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblRTrayPhotoD.Location = new System.Drawing.Point(10, 28);
            this.lblRTrayPhotoD.Size = new System.Drawing.Size(300, 18);
            this.lblRTrayPhotoD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRTrayPhotoD.Name = "lblRTrayPhotoD";
            this.lblRTrayPhotoD.TabIndex = 1;
            this.lblRTrayPhotoD.Text = "先X/Y到穴位拍照位，再Z到拍照Z";
            // 
            // cmbRTray
            // 
            this.cmbRTray.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRTray.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.cmbRTray.FormattingEnabled = true;
            this.cmbRTray.Items.AddRange(new object[] {
            "成品Tray（G3下料）",
            "成品Tray（成品下料）",
            "底盖Tray（拍照）"});
            this.cmbRTray.Location = new System.Drawing.Point(10, 48);
            this.cmbRTray.Name = "cmbRTray";
            this.cmbRTray.Size = new System.Drawing.Size(178, 25);
            this.cmbRTray.TabIndex = 2;
            // 
            // lblRTrayCell
            // 
            this.lblRTrayCell.AutoSize = true;
            this.lblRTrayCell.BackColor = System.Drawing.Color.Transparent;
            this.lblRTrayCell.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRTrayCell.Location = new System.Drawing.Point(192, 51);
            this.lblRTrayCell.Name = "lblRTrayCell";
            this.lblRTrayCell.Size = new System.Drawing.Size(28, 16);
            this.lblRTrayCell.TabIndex = 3;
            this.lblRTrayCell.Text = "穴位";
            // 
            // numRTray
            // 
            this.numRTray.Font = new System.Drawing.Font("微软雅黑", 9.5F);
            this.numRTray.Location = new System.Drawing.Point(222, 44);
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
            this.numRTray.Size = new System.Drawing.Size(58, 25);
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
            this.btnRTrayPhoto.Location = new System.Drawing.Point(10, 77);
            this.btnRTrayPhoto.Size = new System.Drawing.Size(300, 30);
            this.btnRTrayPhoto.TabIndex = 5;
            this.btnRTrayPhoto.Name = "btnRTrayPhoto";
            this.btnRTrayPhoto.Text = "一键到Tray拍照位";
            this.btnRTrayPhoto.UseVisualStyleBackColor = false;
            this.btnRTrayPhoto.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pRB4FeedCam
            // 
            this.pRB4FeedCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRB4FeedCam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRB4FeedCam.Controls.Add(this.lblRB4FeedCamT);
            this.pRB4FeedCam.Controls.Add(this.lblRB4FeedCamD);
            this.pRB4FeedCam.Controls.Add(this.btnRB4FeedCam);
            this.pRB4FeedCam.Location = new System.Drawing.Point(8, 7);
            this.pRB4FeedCam.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRB4FeedCam.Name = "pRB4FeedCam";
            this.pRB4FeedCam.Size = new System.Drawing.Size(322, 112);
            this.pRB4FeedCam.TabIndex = 4;
            // 
            // lblRB4FeedCamT
            // 
            this.lblRB4FeedCamT.AutoEllipsis = true;
            this.lblRB4FeedCamT.BackColor = System.Drawing.Color.Transparent;
            this.lblRB4FeedCamT.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRB4FeedCamT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRB4FeedCamT.Location = new System.Drawing.Point(10, 5);
            this.lblRB4FeedCamT.Name = "lblRB4FeedCamT";
            this.lblRB4FeedCamT.Size = new System.Drawing.Size(300, 23);
            this.lblRB4FeedCamT.TabIndex = 0;
            this.lblRB4FeedCamT.Text = "B4 装珠 · 供料/取料复检相机";
            // 
            // lblRB4FeedCamD
            // 
            this.lblRB4FeedCamD.AutoEllipsis = true;
            this.lblRB4FeedCamD.BackColor = System.Drawing.Color.Transparent;
            this.lblRB4FeedCamD.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRB4FeedCamD.Location = new System.Drawing.Point(10, 29);
            this.lblRB4FeedCamD.Size = new System.Drawing.Size(300, 19);
            this.lblRB4FeedCamD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRB4FeedCamD.Name = "lblRB4FeedCamD";
            this.lblRB4FeedCamD.TabIndex = 1;
            this.lblRB4FeedCamD.Text = "X→FeedPhotoAvoidX，Z→WaitZ";
            // 
            // btnRB4FeedCam
            // 
            this.btnRB4FeedCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRB4FeedCam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRB4FeedCam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRB4FeedCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRB4FeedCam.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnRB4FeedCam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRB4FeedCam.Location = new System.Drawing.Point(10, 64);
            this.btnRB4FeedCam.Size = new System.Drawing.Size(300, 34);
            this.btnRB4FeedCam.TabIndex = 2;
            this.btnRB4FeedCam.Name = "btnRB4FeedCam";
            this.btnRB4FeedCam.Text = "一键到拍照位";
            this.btnRB4FeedCam.UseVisualStyleBackColor = false;
            this.btnRB4FeedCam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pRB4GuidCam
            // 
            this.pRB4GuidCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRB4GuidCam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRB4GuidCam.Controls.Add(this.lblRB4GuidCamT);
            this.pRB4GuidCam.Controls.Add(this.lblRB4GuidCamD);
            this.pRB4GuidCam.Controls.Add(this.btnRB4GuidCam);
            this.pRB4GuidCam.Location = new System.Drawing.Point(8, 7);
            this.pRB4GuidCam.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRB4GuidCam.Name = "pRB4GuidCam";
            this.pRB4GuidCam.Size = new System.Drawing.Size(322, 112);
            this.pRB4GuidCam.TabIndex = 5;
            // 
            // lblRB4GuidCamT
            // 
            this.lblRB4GuidCamT.AutoEllipsis = true;
            this.lblRB4GuidCamT.BackColor = System.Drawing.Color.Transparent;
            this.lblRB4GuidCamT.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRB4GuidCamT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRB4GuidCamT.Location = new System.Drawing.Point(10, 5);
            this.lblRB4GuidCamT.Name = "lblRB4GuidCamT";
            this.lblRB4GuidCamT.Size = new System.Drawing.Size(300, 23);
            this.lblRB4GuidCamT.TabIndex = 0;
            this.lblRB4GuidCamT.Text = "B4 装珠 · 引导拍照相机";
            // 
            // lblRB4GuidCamD
            // 
            this.lblRB4GuidCamD.AutoEllipsis = true;
            this.lblRB4GuidCamD.BackColor = System.Drawing.Color.Transparent;
            this.lblRB4GuidCamD.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRB4GuidCamD.Location = new System.Drawing.Point(10, 29);
            this.lblRB4GuidCamD.Size = new System.Drawing.Size(300, 19);
            this.lblRB4GuidCamD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRB4GuidCamD.Name = "lblRB4GuidCamD";
            this.lblRB4GuidCamD.TabIndex = 1;
            this.lblRB4GuidCamD.Text = "X→GuidPhotoX，Z→GuidPhotoZ";
            // 
            // btnRB4GuidCam
            // 
            this.btnRB4GuidCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRB4GuidCam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRB4GuidCam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRB4GuidCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRB4GuidCam.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnRB4GuidCam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRB4GuidCam.Location = new System.Drawing.Point(10, 64);
            this.btnRB4GuidCam.Size = new System.Drawing.Size(300, 34);
            this.btnRB4GuidCam.TabIndex = 2;
            this.btnRB4GuidCam.Name = "btnRB4GuidCam";
            this.btnRB4GuidCam.Text = "一键到拍照位";
            this.btnRB4GuidCam.UseVisualStyleBackColor = false;
            this.btnRB4GuidCam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pRB4CheckCam
            // 
            this.pRB4CheckCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRB4CheckCam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRB4CheckCam.Controls.Add(this.lblRB4CheckCamT);
            this.pRB4CheckCam.Controls.Add(this.lblRB4CheckCamD);
            this.pRB4CheckCam.Controls.Add(this.btnRB4CheckCam);
            this.pRB4CheckCam.Location = new System.Drawing.Point(8, 7);
            this.pRB4CheckCam.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRB4CheckCam.Name = "pRB4CheckCam";
            this.pRB4CheckCam.Size = new System.Drawing.Size(322, 112);
            this.pRB4CheckCam.TabIndex = 6;
            // 
            // lblRB4CheckCamT
            // 
            this.lblRB4CheckCamT.AutoEllipsis = true;
            this.lblRB4CheckCamT.BackColor = System.Drawing.Color.Transparent;
            this.lblRB4CheckCamT.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRB4CheckCamT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRB4CheckCamT.Location = new System.Drawing.Point(10, 5);
            this.lblRB4CheckCamT.Name = "lblRB4CheckCamT";
            this.lblRB4CheckCamT.Size = new System.Drawing.Size(300, 23);
            this.lblRB4CheckCamT.TabIndex = 0;
            this.lblRB4CheckCamT.Text = "B4 装珠 · 装后检测相机";
            // 
            // lblRB4CheckCamD
            // 
            this.lblRB4CheckCamD.AutoEllipsis = true;
            this.lblRB4CheckCamD.BackColor = System.Drawing.Color.Transparent;
            this.lblRB4CheckCamD.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRB4CheckCamD.Location = new System.Drawing.Point(10, 29);
            this.lblRB4CheckCamD.Size = new System.Drawing.Size(300, 19);
            this.lblRB4CheckCamD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRB4CheckCamD.Name = "lblRB4CheckCamD";
            this.lblRB4CheckCamD.TabIndex = 1;
            this.lblRB4CheckCamD.Text = "X→CheckPhotoX，Z→CheckPhotoZ";
            // 
            // btnRB4CheckCam
            // 
            this.btnRB4CheckCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRB4CheckCam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRB4CheckCam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRB4CheckCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRB4CheckCam.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnRB4CheckCam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRB4CheckCam.Location = new System.Drawing.Point(10, 64);
            this.btnRB4CheckCam.Size = new System.Drawing.Size(300, 34);
            this.btnRB4CheckCam.TabIndex = 2;
            this.btnRB4CheckCam.Name = "btnRB4CheckCam";
            this.btnRB4CheckCam.Text = "一键到拍照位";
            this.btnRB4CheckCam.UseVisualStyleBackColor = false;
            this.btnRB4CheckCam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pRB5UpCam
            // 
            this.pRB5UpCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRB5UpCam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRB5UpCam.Controls.Add(this.lblRB5UpCamT);
            this.pRB5UpCam.Controls.Add(this.lblRB5UpCamD);
            this.pRB5UpCam.Controls.Add(this.btnRB5UpCam);
            this.pRB5UpCam.Location = new System.Drawing.Point(8, 7);
            this.pRB5UpCam.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRB5UpCam.Name = "pRB5UpCam";
            this.pRB5UpCam.Size = new System.Drawing.Size(322, 112);
            this.pRB5UpCam.TabIndex = 7;
            // 
            // lblRB5UpCamT
            // 
            this.lblRB5UpCamT.AutoEllipsis = true;
            this.lblRB5UpCamT.BackColor = System.Drawing.Color.Transparent;
            this.lblRB5UpCamT.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRB5UpCamT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRB5UpCamT.Location = new System.Drawing.Point(10, 5);
            this.lblRB5UpCamT.Name = "lblRB5UpCamT";
            this.lblRB5UpCamT.Size = new System.Drawing.Size(300, 23);
            this.lblRB5UpCamT.TabIndex = 0;
            this.lblRB5UpCamT.Text = "B5 组装底盖 · 上相机";
            // 
            // lblRB5UpCamD
            // 
            this.lblRB5UpCamD.AutoEllipsis = true;
            this.lblRB5UpCamD.BackColor = System.Drawing.Color.Transparent;
            this.lblRB5UpCamD.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRB5UpCamD.Location = new System.Drawing.Point(10, 29);
            this.lblRB5UpCamD.Size = new System.Drawing.Size(300, 19);
            this.lblRB5UpCamD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRB5UpCamD.Name = "lblRB5UpCamD";
            this.lblRB5UpCamD.TabIndex = 1;
            this.lblRB5UpCamD.Text = "X/Y/Z→B5Assembly.UpPhotoX/Y/Z";
            // 
            // btnRB5UpCam
            // 
            this.btnRB5UpCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRB5UpCam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRB5UpCam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRB5UpCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRB5UpCam.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnRB5UpCam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRB5UpCam.Location = new System.Drawing.Point(10, 64);
            this.btnRB5UpCam.Size = new System.Drawing.Size(300, 34);
            this.btnRB5UpCam.TabIndex = 2;
            this.btnRB5UpCam.Name = "btnRB5UpCam";
            this.btnRB5UpCam.Text = "一键到拍照位";
            this.btnRB5UpCam.UseVisualStyleBackColor = false;
            this.btnRB5UpCam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pRB5DownCam
            // 
            this.pRB5DownCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRB5DownCam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRB5DownCam.Controls.Add(this.lblRB5DownCamT);
            this.pRB5DownCam.Controls.Add(this.lblRB5DownCamD);
            this.pRB5DownCam.Controls.Add(this.btnRB5DownCam);
            this.pRB5DownCam.Location = new System.Drawing.Point(8, 7);
            this.pRB5DownCam.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRB5DownCam.Name = "pRB5DownCam";
            this.pRB5DownCam.Size = new System.Drawing.Size(322, 112);
            this.pRB5DownCam.TabIndex = 8;
            // 
            // lblRB5DownCamT
            // 
            this.lblRB5DownCamT.AutoEllipsis = true;
            this.lblRB5DownCamT.BackColor = System.Drawing.Color.Transparent;
            this.lblRB5DownCamT.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRB5DownCamT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRB5DownCamT.Location = new System.Drawing.Point(10, 5);
            this.lblRB5DownCamT.Name = "lblRB5DownCamT";
            this.lblRB5DownCamT.Size = new System.Drawing.Size(300, 23);
            this.lblRB5DownCamT.TabIndex = 0;
            this.lblRB5DownCamT.Text = "B5 组装底盖 · 下相机（含R）";
            // 
            // lblRB5DownCamD
            // 
            this.lblRB5DownCamD.AutoEllipsis = true;
            this.lblRB5DownCamD.BackColor = System.Drawing.Color.Transparent;
            this.lblRB5DownCamD.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRB5DownCamD.Location = new System.Drawing.Point(10, 29);
            this.lblRB5DownCamD.Size = new System.Drawing.Size(300, 19);
            this.lblRB5DownCamD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRB5DownCamD.Name = "lblRB5DownCamD";
            this.lblRB5DownCamD.TabIndex = 1;
            this.lblRB5DownCamD.Text = "X/Y/R/Z→DownPhotoX/Y/R/Z";
            // 
            // btnRB5DownCam
            // 
            this.btnRB5DownCam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRB5DownCam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRB5DownCam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRB5DownCam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRB5DownCam.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnRB5DownCam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRB5DownCam.Location = new System.Drawing.Point(10, 64);
            this.btnRB5DownCam.Size = new System.Drawing.Size(300, 34);
            this.btnRB5DownCam.TabIndex = 2;
            this.btnRB5DownCam.Name = "btnRB5DownCam";
            this.btnRB5DownCam.Text = "一键到拍照位";
            this.btnRB5DownCam.UseVisualStyleBackColor = false;
            this.btnRB5DownCam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // pRB6Cam
            // 
            this.pRB6Cam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.pRB6Cam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pRB6Cam.Controls.Add(this.lblRB6CamT);
            this.pRB6Cam.Controls.Add(this.lblRB6CamD);
            this.pRB6Cam.Controls.Add(this.btnRB6Cam);
            this.pRB6Cam.Location = new System.Drawing.Point(8, 7);
            this.pRB6Cam.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRB6Cam.Name = "pRB6Cam";
            this.pRB6Cam.Size = new System.Drawing.Size(322, 112);
            this.pRB6Cam.TabIndex = 9;
            // 
            // lblRB6CamT
            // 
            this.lblRB6CamT.AutoEllipsis = true;
            this.lblRB6CamT.BackColor = System.Drawing.Color.Transparent;
            this.lblRB6CamT.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRB6CamT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRB6CamT.Location = new System.Drawing.Point(10, 5);
            this.lblRB6CamT.Name = "lblRB6CamT";
            this.lblRB6CamT.Size = new System.Drawing.Size(300, 23);
            this.lblRB6CamT.TabIndex = 0;
            this.lblRB6CamT.Text = "B6 组装涂胶 · 涂胶上相机";
            // 
            // lblRB6CamD
            // 
            this.lblRB6CamD.AutoEllipsis = true;
            this.lblRB6CamD.BackColor = System.Drawing.Color.Transparent;
            this.lblRB6CamD.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRB6CamD.Location = new System.Drawing.Point(10, 29);
            this.lblRB6CamD.Size = new System.Drawing.Size(300, 19);
            this.lblRB6CamD.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRB6CamD.Name = "lblRB6CamD";
            this.lblRB6CamD.TabIndex = 1;
            this.lblRB6CamD.Text = "X→UpPhotoX，Y→0，Z→UpPhotoZ";
            // 
            // btnRB6Cam
            // 
            this.btnRB6Cam.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(222)))), ((int)(((byte)(192)))));
            this.btnRB6Cam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRB6Cam.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(135)))), ((int)(((byte)(85)))));
            this.btnRB6Cam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRB6Cam.Font = new System.Drawing.Font("微软雅黑", 10.5F);
            this.btnRB6Cam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnRB6Cam.Location = new System.Drawing.Point(10, 64);
            this.btnRB6Cam.Size = new System.Drawing.Size(300, 34);
            this.btnRB6Cam.TabIndex = 2;
            this.btnRB6Cam.Name = "btnRB6Cam";
            this.btnRB6Cam.Text = "一键到拍照位";
            this.btnRB6Cam.UseVisualStyleBackColor = false;
            this.btnRB6Cam.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // lblGroupWaitRight
            // 
            this.lblGroupWaitRight.AutoSize = true;
            this.lblGroupWaitRight.BackColor = System.Drawing.Color.Transparent;
            this.lblGroupWaitRight.Font = new System.Drawing.Font("微软雅黑", 14F, System.Drawing.FontStyle.Bold);
            this.lblGroupWaitRight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblGroupWaitRight.Location = new System.Drawing.Point(22, 298);
            this.lblGroupWaitRight.Name = "lblGroupWaitRight";
            this.lblGroupWaitRight.Size = new System.Drawing.Size(614, 31);
            this.lblGroupWaitRight.TabIndex = 2;
            this.lblGroupWaitRight.Text = "二、各工位等待位 / 安全高度（Z 轴一键回到示教高度）";
            // 
            // flowWaitRight
            // 
            this.flowWaitRight.Controls.Add(this.pRWait1);
            this.flowWaitRight.Controls.Add(this.pRWait2);
            this.flowWaitRight.Controls.Add(this.pRWait3);
            this.flowWaitRight.Controls.Add(this.pRWait4);
            this.flowWaitRight.Controls.Add(this.pRWait5);
            this.flowWaitRight.Controls.Add(this.pRWait6);
            this.flowWaitRight.Controls.Add(this.pRWait7);
            this.flowWaitRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.flowWaitRight.Location = new System.Drawing.Point(20, 332);
            this.flowWaitRight.Name = "flowWaitRight";
            this.flowWaitRight.Size = new System.Drawing.Size(1700, 250);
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
            this.pRWait1.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRWait1.Name = "pRWait1";
            this.pRWait1.Size = new System.Drawing.Size(322, 112);
            this.pRWait1.TabIndex = 0;
            // 
            // lblRWait1T
            // 
            this.lblRWait1T.AutoEllipsis = true;
            this.lblRWait1T.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait1T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRWait1T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRWait1T.Location = new System.Drawing.Point(10, 5);
            this.lblRWait1T.Name = "lblRWait1T";
            this.lblRWait1T.Size = new System.Drawing.Size(300, 23);
            this.lblRWait1T.TabIndex = 0;
            this.lblRWait1T.Text = "B1 下料搬运 · 三吸头回等待高度";
            // 
            // lblRWait1D
            // 
            this.lblRWait1D.AutoEllipsis = true;
            this.lblRWait1D.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait1D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRWait1D.Location = new System.Drawing.Point(10, 29);
            this.lblRWait1D.Size = new System.Drawing.Size(300, 19);
            this.lblRWait1D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRWait1D.Name = "lblRWait1D";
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
            this.btnRWait1.Location = new System.Drawing.Point(10, 64);
            this.btnRWait1.Size = new System.Drawing.Size(300, 34);
            this.btnRWait1.TabIndex = 2;
            this.btnRWait1.Name = "btnRWait1";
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
            this.pRWait2.Location = new System.Drawing.Point(8, 7);
            this.pRWait2.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRWait2.Name = "pRWait2";
            this.pRWait2.Size = new System.Drawing.Size(322, 112);
            this.pRWait2.TabIndex = 1;
            // 
            // lblRWait2T
            // 
            this.lblRWait2T.AutoEllipsis = true;
            this.lblRWait2T.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait2T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRWait2T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRWait2T.Location = new System.Drawing.Point(10, 5);
            this.lblRWait2T.Name = "lblRWait2T";
            this.lblRWait2T.Size = new System.Drawing.Size(300, 23);
            this.lblRWait2T.TabIndex = 0;
            this.lblRWait2T.Text = "B1 下料搬运 · 三吸头回安全高度";
            // 
            // lblRWait2D
            // 
            this.lblRWait2D.AutoEllipsis = true;
            this.lblRWait2D.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait2D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRWait2D.Location = new System.Drawing.Point(10, 29);
            this.lblRWait2D.Size = new System.Drawing.Size(300, 19);
            this.lblRWait2D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRWait2D.Name = "lblRWait2D";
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
            this.btnRWait2.Location = new System.Drawing.Point(10, 64);
            this.btnRWait2.Size = new System.Drawing.Size(300, 34);
            this.btnRWait2.TabIndex = 2;
            this.btnRWait2.Name = "btnRWait2";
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
            this.pRWait3.Location = new System.Drawing.Point(8, 7);
            this.pRWait3.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRWait3.Name = "pRWait3";
            this.pRWait3.Size = new System.Drawing.Size(322, 112);
            this.pRWait3.TabIndex = 2;
            // 
            // lblRWait3T
            // 
            this.lblRWait3T.AutoEllipsis = true;
            this.lblRWait3T.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait3T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRWait3T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRWait3T.Location = new System.Drawing.Point(10, 5);
            this.lblRWait3T.Name = "lblRWait3T";
            this.lblRWait3T.Size = new System.Drawing.Size(300, 23);
            this.lblRWait3T.TabIndex = 0;
            this.lblRWait3T.Text = "B2 后盖翻转 · Z 回等待位";
            // 
            // lblRWait3D
            // 
            this.lblRWait3D.AutoEllipsis = true;
            this.lblRWait3D.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait3D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRWait3D.Location = new System.Drawing.Point(10, 29);
            this.lblRWait3D.Size = new System.Drawing.Size(300, 19);
            this.lblRWait3D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRWait3D.Name = "lblRWait3D";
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
            this.btnRWait3.Location = new System.Drawing.Point(10, 64);
            this.btnRWait3.Size = new System.Drawing.Size(300, 34);
            this.btnRWait3.TabIndex = 2;
            this.btnRWait3.Name = "btnRWait3";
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
            this.pRWait4.Location = new System.Drawing.Point(8, 7);
            this.pRWait4.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRWait4.Name = "pRWait4";
            this.pRWait4.Size = new System.Drawing.Size(322, 112);
            this.pRWait4.TabIndex = 3;
            // 
            // lblRWait4T
            // 
            this.lblRWait4T.AutoEllipsis = true;
            this.lblRWait4T.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait4T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRWait4T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRWait4T.Location = new System.Drawing.Point(10, 5);
            this.lblRWait4T.Name = "lblRWait4T";
            this.lblRWait4T.Size = new System.Drawing.Size(300, 23);
            this.lblRWait4T.TabIndex = 0;
            this.lblRWait4T.Text = "B4 装珠 · Z 回等待位";
            // 
            // lblRWait4D
            // 
            this.lblRWait4D.AutoEllipsis = true;
            this.lblRWait4D.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait4D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRWait4D.Location = new System.Drawing.Point(10, 29);
            this.lblRWait4D.Size = new System.Drawing.Size(300, 19);
            this.lblRWait4D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRWait4D.Name = "lblRWait4D";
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
            this.btnRWait4.Location = new System.Drawing.Point(10, 64);
            this.btnRWait4.Size = new System.Drawing.Size(300, 34);
            this.btnRWait4.TabIndex = 2;
            this.btnRWait4.Name = "btnRWait4";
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
            this.pRWait5.Location = new System.Drawing.Point(8, 7);
            this.pRWait5.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRWait5.Name = "pRWait5";
            this.pRWait5.Size = new System.Drawing.Size(322, 112);
            this.pRWait5.TabIndex = 4;
            // 
            // lblRWait5T
            // 
            this.lblRWait5T.AutoEllipsis = true;
            this.lblRWait5T.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait5T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRWait5T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRWait5T.Location = new System.Drawing.Point(10, 5);
            this.lblRWait5T.Name = "lblRWait5T";
            this.lblRWait5T.Size = new System.Drawing.Size(300, 23);
            this.lblRWait5T.TabIndex = 0;
            this.lblRWait5T.Text = "B5 组装底盖 · Z 回等待位";
            // 
            // lblRWait5D
            // 
            this.lblRWait5D.AutoEllipsis = true;
            this.lblRWait5D.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait5D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRWait5D.Location = new System.Drawing.Point(10, 29);
            this.lblRWait5D.Size = new System.Drawing.Size(300, 19);
            this.lblRWait5D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRWait5D.Name = "lblRWait5D";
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
            this.btnRWait5.Location = new System.Drawing.Point(10, 64);
            this.btnRWait5.Size = new System.Drawing.Size(300, 34);
            this.btnRWait5.TabIndex = 2;
            this.btnRWait5.Name = "btnRWait5";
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
            this.pRWait6.Location = new System.Drawing.Point(8, 7);
            this.pRWait6.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRWait6.Name = "pRWait6";
            this.pRWait6.Size = new System.Drawing.Size(322, 112);
            this.pRWait6.TabIndex = 5;
            // 
            // lblRWait6T
            // 
            this.lblRWait6T.AutoEllipsis = true;
            this.lblRWait6T.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait6T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRWait6T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRWait6T.Location = new System.Drawing.Point(10, 5);
            this.lblRWait6T.Name = "lblRWait6T";
            this.lblRWait6T.Size = new System.Drawing.Size(300, 23);
            this.lblRWait6T.TabIndex = 0;
            this.lblRWait6T.Text = "B6 组成涂胶 · Z 回等待位";
            // 
            // lblRWait6D
            // 
            this.lblRWait6D.AutoEllipsis = true;
            this.lblRWait6D.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait6D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRWait6D.Location = new System.Drawing.Point(10, 29);
            this.lblRWait6D.Size = new System.Drawing.Size(300, 19);
            this.lblRWait6D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRWait6D.Name = "lblRWait6D";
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
            this.btnRWait6.Location = new System.Drawing.Point(10, 64);
            this.btnRWait6.Size = new System.Drawing.Size(300, 34);
            this.btnRWait6.TabIndex = 2;
            this.btnRWait6.Name = "btnRWait6";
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
            this.pRWait7.Location = new System.Drawing.Point(8, 7);
            this.pRWait7.Margin = new System.Windows.Forms.Padding(7, 6, 7, 6);
            this.pRWait7.Name = "pRWait7";
            this.pRWait7.Size = new System.Drawing.Size(322, 112);
            this.pRWait7.TabIndex = 6;
            // 
            // lblRWait7T
            // 
            this.lblRWait7T.AutoEllipsis = true;
            this.lblRWait7T.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait7T.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRWait7T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblRWait7T.Location = new System.Drawing.Point(10, 5);
            this.lblRWait7T.Name = "lblRWait7T";
            this.lblRWait7T.Size = new System.Drawing.Size(300, 23);
            this.lblRWait7T.TabIndex = 0;
            this.lblRWait7T.Text = "B8 半成品翻转 · Z 回等待位";
            // 
            // lblRWait7D
            // 
            this.lblRWait7D.AutoEllipsis = true;
            this.lblRWait7D.BackColor = System.Drawing.Color.Transparent;
            this.lblRWait7D.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRWait7D.Location = new System.Drawing.Point(10, 29);
            this.lblRWait7D.Size = new System.Drawing.Size(300, 19);
            this.lblRWait7D.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.lblRWait7D.Name = "lblRWait7D";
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
            this.btnRWait7.Location = new System.Drawing.Point(10, 64);
            this.btnRWait7.Size = new System.Drawing.Size(300, 34);
            this.btnRWait7.TabIndex = 2;
            this.btnRWait7.Name = "btnRWait7";
            this.btnRWait7.Text = "回等待位";
            this.btnRWait7.UseVisualStyleBackColor = false;
            this.btnRWait7.Click += new System.EventHandler(this.ShortcutButton_Click);
            // 
            // lblNoteRight
            // 
            this.lblNoteRight.AutoEllipsis = true;
            this.lblNoteRight.BackColor = System.Drawing.Color.Transparent;
            this.lblNoteRight.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblNoteRight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblNoteRight.Location = new System.Drawing.Point(24, 588);
            this.lblNoteRight.Name = "lblNoteRight";
            this.lblNoteRight.Size = new System.Drawing.Size(1700, 22);
            this.lblNoteRight.TabIndex = 4;
            this.lblNoteRight.Text = "注：B1吸嘴 / Tray 拍照位来自旋转中心与 PickPutPara.ini；B4/B5/B6 拍照位来自各工位参数页（StationPara.ini）；B7 固化检测相机为固定相机（无运动轴），不在此列。";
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
            this.tabItem_QuickRight.Text = "右工位（B 转盘 · 下料/各工位相机）▶";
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
            this.pLA3Cam.ResumeLayout(false);
            this.pLA4FeedCam.ResumeLayout(false);
            this.pLA4CheckCam.ResumeLayout(false);
            this.pLA5UpCam.ResumeLayout(false);
            this.pLA5DownCam.ResumeLayout(false);
            this.pLA6Cam.ResumeLayout(false);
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
            this.pRB4FeedCam.ResumeLayout(false);
            this.pRB4GuidCam.ResumeLayout(false);
            this.pRB4CheckCam.ResumeLayout(false);
            this.pRB5UpCam.ResumeLayout(false);
            this.pRB5DownCam.ResumeLayout(false);
            this.pRB6Cam.ResumeLayout(false);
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
