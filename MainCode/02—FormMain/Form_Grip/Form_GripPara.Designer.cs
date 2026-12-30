namespace AttachMachine
{
    partial class Form_GripPara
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelTip = new System.Windows.Forms.Panel();
            this.lblTip = new System.Windows.Forms.Label();
            this.gridGrip = new System.Windows.Forms.DataGridView();
            this.colNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colForce = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSpeed = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAngleUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colInit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colState = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colError = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOneInit = new System.Windows.Forms.DataGridViewButtonColumn();
            this.panelBar = new System.Windows.Forms.Panel();
            this.btnInitAll = new DevComponents.DotNetBar.ButtonX();
            this.btnReload = new DevComponents.DotNetBar.ButtonX();
            this.btnSave = new DevComponents.DotNetBar.ButtonX();
            this.panelTip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridGrip)).BeginInit();
            this.panelBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTip
            // 
            this.panelTip.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelTip.BackColor = System.Drawing.Color.White;
            this.panelTip.Controls.Add(this.lblTip);
            this.panelTip.Location = new System.Drawing.Point(0, 0);
            this.panelTip.Name = "panelTip";
            this.panelTip.Size = new System.Drawing.Size(1338, 46);
            this.panelTip.TabIndex = 0;
            // 
            // lblTip
            // 
            this.lblTip.AutoSize = false;
            this.lblTip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.lblTip.Location = new System.Drawing.Point(14, 4);
            this.lblTip.Name = "lblTip";
            this.lblTip.Size = new System.Drawing.Size(1300, 38);
            this.lblTip.TabIndex = 0;
            this.lblTip.Text = "电爪只读写 PDO（G 号地址）：开合位置 0~1000（0 全闭 / 1000 全张），旋转按度；站号由程序常量决定（灰底只读），不保存到文件，本页只保存 力 / 速度 / 到位容差 / 角度单位；\r\n初始化会先把 Z 轴和上下气缸抬到安全高度再写 G0：点最右列的「初始化」只做一支，底部按钮做全部。";
            this.lblTip.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // gridGrip
            // 
            this.gridGrip.AllowUserToAddRows = false;
            this.gridGrip.AllowUserToDeleteRows = false;
            this.gridGrip.AllowUserToOrderColumns = false;
            this.gridGrip.AllowUserToResizeRows = false;
            this.gridGrip.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridGrip.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridGrip.BackgroundColor = System.Drawing.Color.White;
            this.gridGrip.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridGrip.ColumnHeadersHeight = 42;
            this.gridGrip.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.gridGrip.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNo,
            this.colName,
            this.colType,
            this.colStation,
            this.colForce,
            this.colSpeed,
            this.colDev,
            this.colAngleUnit,
            this.colInit,
            this.colState,
            this.colError,
            this.colOneInit});
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(220)))), ((int)(((byte)(245)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridGrip.DefaultCellStyle = dataGridViewCellStyle1;
            this.gridGrip.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystrokeOrF2;
            this.gridGrip.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(170)))), ((int)(((byte)(170)))));
            this.gridGrip.Location = new System.Drawing.Point(0, 46);
            this.gridGrip.Name = "gridGrip";
            this.gridGrip.RowHeadersVisible = false;
            this.gridGrip.RowTemplate.Height = 26;
            this.gridGrip.Size = new System.Drawing.Size(1338, 579);
            this.gridGrip.TabIndex = 1;
            this.gridGrip.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridGrip_CellContentClick);
            // 
            // colNo
            // 
            this.colNo.FillWeight = 40F;
            this.colNo.HeaderText = "序号";
            this.colNo.Name = "colNo";
            this.colNo.ReadOnly = true;
            this.colNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colName
            // 
            this.colName.FillWeight = 150F;
            this.colName.HeaderText = "名称";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            this.colName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colType
            // 
            this.colType.FillWeight = 55F;
            this.colType.HeaderText = "类型";
            this.colType.Name = "colType";
            this.colType.ReadOnly = true;
            this.colType.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colStation
            // 
            this.colStation.FillWeight = 75F;
            this.colStation.HeaderText = "站号\r\nuIndex";
            this.colStation.Name = "colStation";
            this.colStation.ReadOnly = true;
            this.colStation.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colForce
            // 
            this.colForce.FillWeight = 95F;
            this.colForce.HeaderText = "夹持力\r\nForce(%)";
            this.colForce.Name = "colForce";
            this.colForce.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colSpeed
            // 
            this.colSpeed.FillWeight = 95F;
            this.colSpeed.HeaderText = "速度\r\nSpeed(%)";
            this.colSpeed.Name = "colSpeed";
            this.colSpeed.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colDev
            // 
            this.colDev.FillWeight = 85F;
            this.colDev.HeaderText = "到位容差";
            this.colDev.Name = "colDev";
            this.colDev.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colAngleUnit
            // 
            this.colAngleUnit.FillWeight = 85F;
            this.colAngleUnit.HeaderText = "角度单位\r\n(°/字)";
            this.colAngleUnit.Name = "colAngleUnit";
            this.colAngleUnit.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colInit
            // 
            this.colInit.FillWeight = 85F;
            this.colInit.HeaderText = "初始化";
            this.colInit.Name = "colInit";
            this.colInit.ReadOnly = true;
            this.colInit.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colState
            // 
            this.colState.FillWeight = 95F;
            this.colState.HeaderText = "当前状态";
            this.colState.Name = "colState";
            this.colState.ReadOnly = true;
            this.colState.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colError
            // 
            this.colError.FillWeight = 70F;
            this.colError.HeaderText = "错误码";
            this.colError.Name = "colError";
            this.colError.ReadOnly = true;
            this.colError.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // colOneInit
            // 
            this.colOneInit.FillWeight = 80F;
            this.colOneInit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colOneInit.HeaderText = "单爪\r\n初始化";
            this.colOneInit.Name = "colOneInit";
            this.colOneInit.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colOneInit.UseColumnTextForButtonValue = false;
            // 
            // panelBar
            // 
            this.panelBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.panelBar.Controls.Add(this.btnInitAll);
            this.panelBar.Controls.Add(this.btnReload);
            this.panelBar.Controls.Add(this.btnSave);
            this.panelBar.Location = new System.Drawing.Point(0, 625);
            this.panelBar.Name = "panelBar";
            this.panelBar.Size = new System.Drawing.Size(1338, 52);
            this.panelBar.TabIndex = 2;
            // 
            // btnInitAll
            // 
            this.btnInitAll.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnInitAll.Location = new System.Drawing.Point(14, 9);
            this.btnInitAll.Name = "btnInitAll";
            this.btnInitAll.Size = new System.Drawing.Size(190, 34);
            this.btnInitAll.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btnInitAll.TabIndex = 0;
            this.btnInitAll.Text = "全部电爪初始化(先抬Z)";
            this.btnInitAll.Click += new System.EventHandler(this.btnInitAll_Click);
            // 
            // btnReload
            // 
            this.btnReload.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnReload.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReload.Location = new System.Drawing.Point(1108, 9);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(90, 34);
            this.btnReload.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btnReload.TabIndex = 1;
            this.btnReload.Text = "重新读取";
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);
            // 
            // btnSave
            // 
            this.btnSave.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Location = new System.Drawing.Point(1206, 9);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(118, 34);
            this.btnSave.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "保存电爪参数";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // Form_GripPara
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1338, 677);
            this.Controls.Add(this.gridGrip);
            this.Controls.Add(this.panelTip);
            this.Controls.Add(this.panelBar);
            this.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "Form_GripPara";
            this.Text = "电爪参数";
            this.panelTip.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridGrip)).EndInit();
            this.panelBar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panelTip;
        private System.Windows.Forms.Label lblTip;
        private System.Windows.Forms.DataGridView gridGrip;
        private System.Windows.Forms.Panel panelBar;
        private DevComponents.DotNetBar.ButtonX btnInitAll;
        private DevComponents.DotNetBar.ButtonX btnReload;
        private DevComponents.DotNetBar.ButtonX btnSave;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStation;
        private System.Windows.Forms.DataGridViewTextBoxColumn colForce;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSpeed;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDev;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAngleUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colState;
        private System.Windows.Forms.DataGridViewTextBoxColumn colError;
        private System.Windows.Forms.DataGridViewButtonColumn colOneInit;
    }
}
