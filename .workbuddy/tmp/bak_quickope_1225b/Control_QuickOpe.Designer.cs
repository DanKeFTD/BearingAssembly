namespace AttachMachine
{
    partial class Control_QuickOpe
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private DevComponents.DotNetBar.TabControl tabControl_Quick;
        private DevComponents.DotNetBar.TabControlPanel tabPage_QuickLeft;
        private DevComponents.DotNetBar.TabItem tabItem_QuickLeft;
        private DevComponents.DotNetBar.TabControlPanel tabPage_QuickRight;
        private DevComponents.DotNetBar.TabItem tabItem_QuickRight;
        private System.Windows.Forms.Label lblGroupPhotoLeft;
        private System.Windows.Forms.FlowLayoutPanel flowPhotoLeft;
        private System.Windows.Forms.Label lblGroupWaitLeft;
        private System.Windows.Forms.FlowLayoutPanel flowWaitLeft;
        private System.Windows.Forms.Label lblStatusLeft;
        private System.Windows.Forms.Label lblGroupPhotoRight;
        private System.Windows.Forms.FlowLayoutPanel flowPhotoRight;
        private System.Windows.Forms.Label lblGroupWaitRight;
        private System.Windows.Forms.FlowLayoutPanel flowWaitRight;
        private System.Windows.Forms.Label lblStatusRight;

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
            this.lblGroupWaitLeft = new System.Windows.Forms.Label();
            this.flowWaitLeft = new System.Windows.Forms.FlowLayoutPanel();
            this.lblStatusLeft = new System.Windows.Forms.Label();
            this.tabPage_QuickRight = new DevComponents.DotNetBar.TabControlPanel();
            this.lblGroupPhotoRight = new System.Windows.Forms.Label();
            this.flowPhotoRight = new System.Windows.Forms.FlowLayoutPanel();
            this.lblGroupWaitRight = new System.Windows.Forms.Label();
            this.flowWaitRight = new System.Windows.Forms.FlowLayoutPanel();
            this.lblStatusRight = new System.Windows.Forms.Label();
            this.tabItem_QuickLeft = new DevComponents.DotNetBar.TabItem(this.components);
            this.tabItem_QuickRight = new DevComponents.DotNetBar.TabItem(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.tabControl_Quick)).BeginInit();
            this.tabControl_Quick.SuspendLayout();
            this.tabPage_QuickLeft.SuspendLayout();
            this.tabPage_QuickRight.SuspendLayout();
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
            this.tabControl_Quick.SelectedTabFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold);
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
            this.tabPage_QuickLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPage_QuickLeft.Location = new System.Drawing.Point(0, 26);
            this.tabPage_QuickLeft.Name = "tabPage_QuickLeft";
            this.tabPage_QuickLeft.Padding = new System.Windows.Forms.Padding(1);
            this.tabPage_QuickLeft.Size = new System.Drawing.Size(1751, 670);
            this.tabPage_QuickLeft.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(233)))), ((int)(((byte)(247)))));
            this.tabPage_QuickLeft.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(248)))), ((int)(((byte)(253)))));
            this.tabPage_QuickLeft.Style.GradientAngle = 90;
            this.tabPage_QuickLeft.TabIndex = 0;
            this.tabPage_QuickLeft.TabItem = this.tabItem_QuickLeft;
            // 
            // lblGroupPhotoLeft
            // 
            this.lblGroupPhotoLeft.AutoSize = true;
            this.lblGroupPhotoLeft.BackColor = System.Drawing.Color.Transparent;
            this.lblGroupPhotoLeft.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblGroupPhotoLeft.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblGroupPhotoLeft.Location = new System.Drawing.Point(22, 16);
            this.lblGroupPhotoLeft.Name = "lblGroupPhotoLeft";
            this.lblGroupPhotoLeft.TabIndex = 0;
            this.lblGroupPhotoLeft.Text = "一、上料吸嘴 · 下相机拍照位（一键运动：先抬 Z → 到拍照 X/Y/R → 再下到拍照 Z）";
            // 
            // flowPhotoLeft
            // 
            this.flowPhotoLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.flowPhotoLeft.Location = new System.Drawing.Point(20, 50);
            this.flowPhotoLeft.Name = "flowPhotoLeft";
            this.flowPhotoLeft.Size = new System.Drawing.Size(990, 108);
            this.flowPhotoLeft.TabIndex = 1;
            this.flowPhotoLeft.WrapContents = true;
            // 
            // lblGroupWaitLeft
            // 
            this.lblGroupWaitLeft.AutoSize = true;
            this.lblGroupWaitLeft.BackColor = System.Drawing.Color.Transparent;
            this.lblGroupWaitLeft.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblGroupWaitLeft.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            this.lblGroupWaitLeft.Location = new System.Drawing.Point(22, 172);
            this.lblGroupWaitLeft.Name = "lblGroupWaitLeft";
            this.lblGroupWaitLeft.TabIndex = 2;
            this.lblGroupWaitLeft.Text = "二、各工位等待位 / 安全高度（Z 轴一键回到示教高度）";
            // 
            // flowWaitLeft
            // 
            this.flowWaitLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.flowWaitLeft.Location = new System.Drawing.Point(20, 206);
            this.flowWaitLeft.Name = "flowWaitLeft";
            this.flowWaitLeft.Size = new System.Drawing.Size(990, 220);
            this.flowWaitLeft.TabIndex = 3;
            this.flowWaitLeft.WrapContents = true;
            // 
            // lblStatusLeft
            // 
            this.lblStatusLeft.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusLeft.AutoEllipsis = true;
            this.lblStatusLeft.BackColor = System.Drawing.Color.Transparent;
            this.lblStatusLeft.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblStatusLeft.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lblStatusLeft.Location = new System.Drawing.Point(22, 634);
            this.lblStatusLeft.Name = "lblStatusLeft";
            this.lblStatusLeft.Size = new System.Drawing.Size(1700, 22);
            this.lblStatusLeft.TabIndex = 4;
            this.lblStatusLeft.Text = "状态：就绪";
            // 
            // tabPage_QuickRight
            // 
            this.tabPage_QuickRight.Controls.Add(this.lblGroupPhotoRight);
            this.tabPage_QuickRight.Controls.Add(this.flowPhotoRight);
            this.tabPage_QuickRight.Controls.Add(this.lblGroupWaitRight);
            this.tabPage_QuickRight.Controls.Add(this.flowWaitRight);
            this.tabPage_QuickRight.Controls.Add(this.lblStatusRight);
            this.tabPage_QuickRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPage_QuickRight.Location = new System.Drawing.Point(0, 26);
            this.tabPage_QuickRight.Name = "tabPage_QuickRight";
            this.tabPage_QuickRight.Padding = new System.Windows.Forms.Padding(1);
            this.tabPage_QuickRight.Size = new System.Drawing.Size(1751, 670);
            this.tabPage_QuickRight.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(240)))), ((int)(((byte)(222)))));
            this.tabPage_QuickRight.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(249)))), ((int)(((byte)(242)))));
            this.tabPage_QuickRight.Style.GradientAngle = 90;
            this.tabPage_QuickRight.TabIndex = 1;
            this.tabPage_QuickRight.TabItem = this.tabItem_QuickRight;
            // 
            // lblGroupPhotoRight
            // 
            this.lblGroupPhotoRight.AutoSize = true;
            this.lblGroupPhotoRight.BackColor = System.Drawing.Color.Transparent;
            this.lblGroupPhotoRight.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblGroupPhotoRight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblGroupPhotoRight.Location = new System.Drawing.Point(22, 16);
            this.lblGroupPhotoRight.Name = "lblGroupPhotoRight";
            this.lblGroupPhotoRight.TabIndex = 0;
            this.lblGroupPhotoRight.Text = "一、下料吸嘴 · 下相机拍照位（一键运动：先抬 Z → 到拍照 X/Y/R → 再下到拍照 Z）";
            // 
            // flowPhotoRight
            // 
            this.flowPhotoRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.flowPhotoRight.Location = new System.Drawing.Point(20, 50);
            this.flowPhotoRight.Name = "flowPhotoRight";
            this.flowPhotoRight.Size = new System.Drawing.Size(1280, 108);
            this.flowPhotoRight.TabIndex = 1;
            this.flowPhotoRight.WrapContents = true;
            // 
            // lblGroupWaitRight
            // 
            this.lblGroupWaitRight.AutoSize = true;
            this.lblGroupWaitRight.BackColor = System.Drawing.Color.Transparent;
            this.lblGroupWaitRight.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblGroupWaitRight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(54)))), ((int)(((byte)(12)))));
            this.lblGroupWaitRight.Location = new System.Drawing.Point(22, 172);
            this.lblGroupWaitRight.Name = "lblGroupWaitRight";
            this.lblGroupWaitRight.TabIndex = 2;
            this.lblGroupWaitRight.Text = "二、各工位等待位 / 安全高度（Z 轴一键回到示教高度）";
            // 
            // flowWaitRight
            // 
            this.flowWaitRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.flowWaitRight.Location = new System.Drawing.Point(20, 206);
            this.flowWaitRight.Name = "flowWaitRight";
            this.flowWaitRight.Size = new System.Drawing.Size(1280, 220);
            this.flowWaitRight.TabIndex = 3;
            this.flowWaitRight.WrapContents = true;
            // 
            // lblStatusRight
            // 
            this.lblStatusRight.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusRight.AutoEllipsis = true;
            this.lblStatusRight.BackColor = System.Drawing.Color.Transparent;
            this.lblStatusRight.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblStatusRight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(45)))), ((int)(((byte)(15)))));
            this.lblStatusRight.Location = new System.Drawing.Point(22, 634);
            this.lblStatusRight.Name = "lblStatusRight";
            this.lblStatusRight.Size = new System.Drawing.Size(1700, 22);
            this.lblStatusRight.TabIndex = 4;
            this.lblStatusRight.Text = "状态：就绪";
            // 
            // tabItem_QuickLeft
            // 
            this.tabItem_QuickLeft.AttachedControl = this.tabPage_QuickLeft;
            this.tabItem_QuickLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(195)))), ((int)(((byte)(216)))), ((int)(((byte)(236)))));
            this.tabItem_QuickLeft.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(242)))), ((int)(((byte)(250)))));
            this.tabItem_QuickLeft.BackColorGradientAngle = 90;
            this.tabItem_QuickLeft.Name = "tabItem_QuickLeft";
            this.tabItem_QuickLeft.Text = "◀ 左工位（A 转盘 · 上料）";
            this.tabItem_QuickLeft.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(52)))), ((int)(((byte)(84)))));
            // 
            // tabItem_QuickRight
            // 
            this.tabItem_QuickRight.AttachedControl = this.tabPage_QuickRight;
            this.tabItem_QuickRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(215)))), ((int)(((byte)(180)))));
            this.tabItem_QuickRight.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(242)))), ((int)(((byte)(228)))));
            this.tabItem_QuickRight.BackColorGradientAngle = 90;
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
            this.tabPage_QuickRight.ResumeLayout(false);
            this.tabPage_QuickRight.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

    }
}
