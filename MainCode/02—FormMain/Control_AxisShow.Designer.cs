namespace AttachMachine
{
    partial class Control_AxisShow
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tabControl_AxisShow = new DevComponents.DotNetBar.TabControl();
            this.tabPage_A = new DevComponents.DotNetBar.TabControlPanel();
            this.panel_A = new System.Windows.Forms.Panel();
            this.tabItem_A = new DevComponents.DotNetBar.TabItem(this.components);
            this.tabPage_B = new DevComponents.DotNetBar.TabControlPanel();
            this.panel_B = new System.Windows.Forms.Panel();
            this.tabItem_B = new DevComponents.DotNetBar.TabItem(this.components);
            this.tabPage_Silo = new DevComponents.DotNetBar.TabControlPanel();
            this.panel_Silo = new System.Windows.Forms.Panel();
            this.tabItem_Silo = new DevComponents.DotNetBar.TabItem(this.components);
            this.tabPage_Grip = new DevComponents.DotNetBar.TabControlPanel();
            this.panel_Grip = new System.Windows.Forms.Panel();
            this.tabItem_Grip = new DevComponents.DotNetBar.TabItem(this.components);
            this.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tabControl_AxisShow)).BeginInit();
            this.tabControl_AxisShow.SuspendLayout();
            this.tabPage_A.SuspendLayout();
            this.tabPage_B.SuspendLayout();
            this.tabPage_Silo.SuspendLayout();
            this.tabPage_Grip.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 200;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // tabControl_AxisShow
            // 
            this.tabControl_AxisShow.BackColor = System.Drawing.Color.White;
            this.tabControl_AxisShow.CanReorderTabs = false;
            this.tabControl_AxisShow.Controls.Add(this.tabPage_A);
            this.tabControl_AxisShow.Controls.Add(this.tabPage_B);
            this.tabControl_AxisShow.Controls.Add(this.tabPage_Silo);
            this.tabControl_AxisShow.Controls.Add(this.tabPage_Grip);
            this.tabControl_AxisShow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl_AxisShow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.tabControl_AxisShow.Location = new System.Drawing.Point(0, 0);
            this.tabControl_AxisShow.Name = "tabControl_AxisShow";
            this.tabControl_AxisShow.SelectedTabFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold);
            this.tabControl_AxisShow.SelectedTabIndex = 0;
            this.tabControl_AxisShow.Size = new System.Drawing.Size(1897, 164);
            this.tabControl_AxisShow.TabIndex = 0;
            this.tabControl_AxisShow.TabLayoutType = DevComponents.DotNetBar.eTabLayoutType.FixedWithNavigationBox;
            this.tabControl_AxisShow.Tabs.Add(this.tabItem_A);
            this.tabControl_AxisShow.Tabs.Add(this.tabItem_B);
            this.tabControl_AxisShow.Tabs.Add(this.tabItem_Silo);
            this.tabControl_AxisShow.Tabs.Add(this.tabItem_Grip);
            // 
            // tabPage_A
            // 
            this.tabPage_A.Controls.Add(this.panel_A);
            this.tabPage_A.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPage_A.Location = new System.Drawing.Point(0, 26);
            this.tabPage_A.Name = "tabPage_A";
            this.tabPage_A.Padding = new System.Windows.Forms.Padding(1);
            this.tabPage_A.Size = new System.Drawing.Size(1891, 136);
            this.tabPage_A.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(233)))), ((int)(((byte)(247)))));
            this.tabPage_A.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(248)))), ((int)(((byte)(253)))));
            this.tabPage_A.Style.GradientAngle = 90;
            this.tabPage_A.TabIndex = 0;
            this.tabPage_A.TabItem = this.tabItem_A;
            // 
            // panel_A
            // 
            this.panel_A.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(248)))), ((int)(((byte)(253)))));
            this.panel_A.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_A.Location = new System.Drawing.Point(1, 1);
            this.panel_A.Name = "panel_A";
            this.panel_A.Size = new System.Drawing.Size(1889, 134);
            this.panel_A.TabIndex = 0;
            // 
            // tabItem_A
            // 
            this.tabItem_A.AttachedControl = this.tabPage_A;
            this.tabItem_A.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(195)))), ((int)(((byte)(216)))), ((int)(((byte)(236)))));
            this.tabItem_A.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(242)))), ((int)(((byte)(250)))));
            this.tabItem_A.BackColorGradientAngle = 90;
            this.tabItem_A.Name = "tabItem_A";
            this.tabItem_A.Text = "A 转盘工位 (26)";
            this.tabItem_A.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            // 
            // tabPage_B
            // 
            this.tabPage_B.Controls.Add(this.panel_B);
            this.tabPage_B.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPage_B.Location = new System.Drawing.Point(0, 26);
            this.tabPage_B.Name = "tabPage_B";
            this.tabPage_B.Padding = new System.Windows.Forms.Padding(1);
            this.tabPage_B.Size = new System.Drawing.Size(1891, 136);
            this.tabPage_B.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(240)))), ((int)(((byte)(222)))));
            this.tabPage_B.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(249)))), ((int)(((byte)(242)))));
            this.tabPage_B.Style.GradientAngle = 90;
            this.tabPage_B.TabIndex = 1;
            this.tabPage_B.TabItem = this.tabItem_B;
            // 
            // panel_B
            // 
            this.panel_B.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(249)))), ((int)(((byte)(242)))));
            this.panel_B.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_B.Location = new System.Drawing.Point(1, 1);
            this.panel_B.Name = "panel_B";
            this.panel_B.Size = new System.Drawing.Size(1889, 134);
            this.panel_B.TabIndex = 0;
            // 
            // tabItem_B
            // 
            this.tabItem_B.AttachedControl = this.tabPage_B;
            this.tabItem_B.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(215)))), ((int)(((byte)(180)))));
            this.tabItem_B.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(242)))), ((int)(((byte)(228)))));
            this.tabItem_B.BackColorGradientAngle = 90;
            this.tabItem_B.Name = "tabItem_B";
            this.tabItem_B.Text = "B 转盘工位 (25)";
            this.tabItem_B.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            // 
            // tabPage_Silo
            // 
            this.tabPage_Silo.Controls.Add(this.panel_Silo);
            this.tabPage_Silo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPage_Silo.Location = new System.Drawing.Point(0, 26);
            this.tabPage_Silo.Name = "tabPage_Silo";
            this.tabPage_Silo.Padding = new System.Windows.Forms.Padding(1);
            this.tabPage_Silo.Size = new System.Drawing.Size(1891, 136);
            this.tabPage_Silo.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(234)))), ((int)(((byte)(218)))));
            this.tabPage_Silo.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(249)))), ((int)(((byte)(240)))));
            this.tabPage_Silo.Style.GradientAngle = 90;
            this.tabPage_Silo.TabIndex = 2;
            this.tabPage_Silo.TabItem = this.tabItem_Silo;
            // 
            // panel_Silo
            // 
            this.panel_Silo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(249)))), ((int)(((byte)(240)))));
            this.panel_Silo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_Silo.Location = new System.Drawing.Point(1, 1);
            this.panel_Silo.Name = "panel_Silo";
            this.panel_Silo.Size = new System.Drawing.Size(1889, 134);
            this.panel_Silo.TabIndex = 0;
            // 
            // tabItem_Silo
            // 
            this.tabItem_Silo.AttachedControl = this.tabPage_Silo;
            this.tabItem_Silo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(214)))), ((int)(((byte)(176)))));
            this.tabItem_Silo.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(241)))), ((int)(((byte)(222)))));
            this.tabItem_Silo.BackColorGradientAngle = 90;
            this.tabItem_Silo.Name = "tabItem_Silo";
            this.tabItem_Silo.Text = "左右供料 / 载板 (12)";
            this.tabItem_Silo.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(24)))));
            // 
            // tabPage_Grip
            // 
            this.tabPage_Grip.Controls.Add(this.panel_Grip);
            this.tabPage_Grip.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPage_Grip.Location = new System.Drawing.Point(0, 26);
            this.tabPage_Grip.Name = "tabPage_Grip";
            this.tabPage_Grip.Padding = new System.Windows.Forms.Padding(1);
            this.tabPage_Grip.Size = new System.Drawing.Size(1891, 136);
            this.tabPage_Grip.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(214)))), ((int)(((byte)(238)))));
            this.tabPage_Grip.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(240)))), ((int)(((byte)(251)))));
            this.tabPage_Grip.Style.GradientAngle = 90;
            this.tabPage_Grip.TabIndex = 3;
            this.tabPage_Grip.TabItem = this.tabItem_Grip;
            // 
            // panel_Grip
            // 
            this.panel_Grip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(240)))), ((int)(((byte)(251)))));
            this.panel_Grip.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_Grip.Location = new System.Drawing.Point(1, 1);
            this.panel_Grip.Name = "panel_Grip";
            this.panel_Grip.Size = new System.Drawing.Size(1889, 134);
            this.panel_Grip.TabIndex = 0;
            // 
            // tabItem_Grip
            // 
            this.tabItem_Grip.AttachedControl = this.tabPage_Grip;
            this.tabItem_Grip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(190)))), ((int)(((byte)(226)))));
            this.tabItem_Grip.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(235)))), ((int)(((byte)(250)))));
            this.tabItem_Grip.BackColorGradientAngle = 90;
            this.tabItem_Grip.Name = "tabItem_Grip";
            this.tabItem_Grip.Text = "电爪 (8)";
            this.tabItem_Grip.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(40)))), ((int)(((byte)(86)))));
            // 
            // Control_AxisShow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.tabControl_AxisShow);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "Control_AxisShow";
            this.Size = new System.Drawing.Size(1897, 164);
            this.Load += new System.EventHandler(this.Control_AxisShow_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tabControl_AxisShow)).EndInit();
            this.tabControl_AxisShow.ResumeLayout(false);
            this.tabPage_A.ResumeLayout(false);
            this.tabPage_B.ResumeLayout(false);
            this.tabPage_Silo.ResumeLayout(false);
            this.tabPage_Grip.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        private DevComponents.DotNetBar.TabControl tabControl_AxisShow;
        private DevComponents.DotNetBar.TabControlPanel tabPage_A;
        private DevComponents.DotNetBar.TabControlPanel tabPage_B;
        private DevComponents.DotNetBar.TabControlPanel tabPage_Silo;
        private DevComponents.DotNetBar.TabControlPanel tabPage_Grip;
        private DevComponents.DotNetBar.TabItem tabItem_A;
        private DevComponents.DotNetBar.TabItem tabItem_B;
        private DevComponents.DotNetBar.TabItem tabItem_Silo;
        private DevComponents.DotNetBar.TabItem tabItem_Grip;
        private System.Windows.Forms.Panel panel_A;
        private System.Windows.Forms.Panel panel_B;
        private System.Windows.Forms.Panel panel_Silo;
        private System.Windows.Forms.Panel panel_Grip;
    }
}
