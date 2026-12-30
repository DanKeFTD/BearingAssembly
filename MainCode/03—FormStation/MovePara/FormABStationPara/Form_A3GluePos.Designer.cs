namespace AttachMachine
{
    partial class Form_A3GluePos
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
            this.tabPage_Cyl_A3 = new System.Windows.Forms.TabPage();
            //===== 2026-12-19 修改：点胶参数已统一在点胶示教里设置，删除本工位页里多余的点胶线参数表格（旧代码保留在下面注释里）=====
//            this.col_LineNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
//            this.col_UsePos = new System.Windows.Forms.DataGridViewCheckBoxColumn();
//            this.col_StartX = new System.Windows.Forms.DataGridViewTextBoxColumn();
//            this.col_StartY = new System.Windows.Forms.DataGridViewTextBoxColumn();
//            this.col_EndX = new System.Windows.Forms.DataGridViewTextBoxColumn();
//            this.col_EndY = new System.Windows.Forms.DataGridViewTextBoxColumn();
//            this.col_OpenX = new System.Windows.Forms.DataGridViewTextBoxColumn();
//            this.col_CloseX = new System.Windows.Forms.DataGridViewTextBoxColumn();
//            this.dgv_Lines = new System.Windows.Forms.DataGridView();
            this.btn_SavePara = new DevComponents.DotNetBar.ButtonX();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            //===== 2026-12-19 修改：点胶参数已统一在点胶示教里设置，删除本工位页里多余的点胶线参数表格（旧代码保留在下面注释里）=====
//            // col_LineNo
//this.col_LineNo.HeaderText = "线号";
//this.col_LineNo.Name = "col_LineNo";
//this.col_LineNo.Width = 45;
//this.col_LineNo.ReadOnly = true;
//            // 
//            // col_UsePos
//this.col_UsePos.HeaderText = "启用";
//this.col_UsePos.Name = "col_UsePos";
//this.col_UsePos.Width = 45;
//            // 
//            // col_StartX
//this.col_StartX.HeaderText = "开始X";
//this.col_StartX.Name = "col_StartX";
//this.col_StartX.Width = 80;
//            // 
//            // col_StartY
//this.col_StartY.HeaderText = "开始Y";
//this.col_StartY.Name = "col_StartY";
//this.col_StartY.Width = 80;
//            // 
//            // col_EndX
//this.col_EndX.HeaderText = "终点X";
//this.col_EndX.Name = "col_EndX";
//this.col_EndX.Width = 80;
//            // 
//            // col_EndY
//this.col_EndY.HeaderText = "终点Y";
//this.col_EndY.Name = "col_EndY";
//this.col_EndY.Width = 80;
//            // 
//            // col_OpenX
//this.col_OpenX.HeaderText = "开胶位置X";
//this.col_OpenX.Name = "col_OpenX";
//this.col_OpenX.Width = 90;
//            // 
//            // col_CloseX
//this.col_CloseX.HeaderText = "关胶位置X";
//this.col_CloseX.Name = "col_CloseX";
//this.col_CloseX.Width = 90;
//            // 
//            // dgv_Lines（点胶线参数：行=线号）
//            this.dgv_Lines.AllowUserToAddRows = false;
//            this.dgv_Lines.AllowUserToDeleteRows = false;
//            this.dgv_Lines.AllowUserToResizeRows = false;
//            this.dgv_Lines.BackgroundColor = System.Drawing.Color.White;
//            this.dgv_Lines.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
//            this.dgv_Lines.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
//            this.dgv_Lines.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.col_LineNo, this.col_UsePos, this.col_StartX, this.col_StartY, this.col_EndX, this.col_EndY, this.col_OpenX, this.col_CloseX });
//            this.dgv_Lines.Location = new System.Drawing.Point(6, 8);
//            this.dgv_Lines.Name = "dgv_Lines";
//            this.dgv_Lines.RowHeadersVisible = false;
//            this.dgv_Lines.RowTemplate.Height = 23;
//            this.dgv_Lines.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
//            this.dgv_Lines.Size = new System.Drawing.Size(942, 350);
//            this.dgv_Lines.TabIndex = 0;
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
            this.btn_SavePara.TabIndex = 1;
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
            this.tabControl_Cyl.Controls.Add(this.tabPage_Cyl_A3);
            //===== 2026-12-19 修改：点胶线表格已删除，气缸页签上移到顶部（旧位置 368 注释保留）=====
            //this.tabControl_Cyl.Location = new System.Drawing.Point(6, 368);
            this.tabControl_Cyl.Location = new System.Drawing.Point(6, 16);
            this.tabControl_Cyl.Name = "tabControl_Cyl";
            this.tabControl_Cyl.SelectedIndex = 0;
            this.tabControl_Cyl.Size = new System.Drawing.Size(486, 240);
            this.tabControl_Cyl.TabIndex = 100;
            this.tabControl_Cyl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            // 
            // tabPage_Cyl_A3
            // 
            this.tabPage_Cyl_A3.Location = new System.Drawing.Point(4, 25);
            this.tabPage_Cyl_A3.Name = "tabPage_Cyl_A3";
            this.tabPage_Cyl_A3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage_Cyl_A3.Size = new System.Drawing.Size(478, 211);
            this.tabPage_Cyl_A3.TabIndex = 0;
            this.tabPage_Cyl_A3.Text = "A3左下层擦脂";
            this.tabPage_Cyl_A3.UseVisualStyleBackColor = true;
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
            this.pnl_GroupTag.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(47)))), ((int)(((byte)(111)))), ((int)(((byte)(176)))));
            this.pnl_GroupTag.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_GroupTag.Location = new System.Drawing.Point(0, 0);
            this.pnl_GroupTag.Name = "pnl_GroupTag";
            this.pnl_GroupTag.Size = new System.Drawing.Size(1446, 6);
            this.pnl_GroupTag.TabIndex = 90;
            // 
            // Form_A3GluePos
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.LightSlateGray;
            this.ClientSize = new System.Drawing.Size(1446, 614);
            this.Controls.Add(this.btn_SavePara);
            this.Controls.Add(this.tabControl_Cyl);
            //===== 2026-12-19 修改：点胶参数已统一在点胶示教里设置，删除本工位页里多余的点胶线参数表格（旧代码保留在下面注释里）=====
//            this.Controls.Add(this.dgv_Lines);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Controls.Add(this.pnl_GroupTag);
            this.Controls.Add(this.panel2);
            this.Name = "Form_A3GluePos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "A3涂脂检测工位";
            this.Load += new System.EventHandler(this.Form_A3GluePos_Load);
            this.ResumeLayout(false);

        }

        #endregion

            //===== 2026-12-19 修改：点胶参数已统一在点胶示教里设置，删除本工位页里多余的点胶线参数表格（旧代码保留在下面注释里）=====
//        private System.Windows.Forms.DataGridViewTextBoxColumn col_LineNo;
//        private System.Windows.Forms.DataGridViewCheckBoxColumn col_UsePos;
//        private System.Windows.Forms.DataGridViewTextBoxColumn col_StartX;
//        private System.Windows.Forms.DataGridViewTextBoxColumn col_StartY;
//        private System.Windows.Forms.DataGridViewTextBoxColumn col_EndX;
//        private System.Windows.Forms.DataGridViewTextBoxColumn col_EndY;
//        private System.Windows.Forms.DataGridViewTextBoxColumn col_OpenX;
//        private System.Windows.Forms.DataGridViewTextBoxColumn col_CloseX;
//        private System.Windows.Forms.DataGridView dgv_Lines;
        private DevComponents.DotNetBar.ButtonX btn_SavePara;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TabControl tabControl_Cyl;
        private System.Windows.Forms.TabPage tabPage_Cyl_A3;
        private System.Windows.Forms.Panel pnl_GroupTag;
        private System.Windows.Forms.Panel panel2;
    }
}