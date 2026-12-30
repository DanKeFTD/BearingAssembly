namespace AttachMachine
{
    partial class Form_CommSetting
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
            this.groupBox_MeasureHigh = new System.Windows.Forms.GroupBox();
            this.lbl_Tip = new System.Windows.Forms.Label();
            this.dgv_MeasureHigh = new System.Windows.Forms.DataGridView();
            this.col_Station = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Channel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Ip = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Port = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_State = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_Connect = new System.Windows.Forms.Button();
            this.btn_Disconnect = new System.Windows.Forms.Button();
            this.btn_ReadAll = new System.Windows.Forms.Button();
            this.btn_ZeroSel = new System.Windows.Forms.Button();
            this.btn_ZeroAll = new System.Windows.Forms.Button();
            this.btn_Save = new System.Windows.Forms.Button();
            this.btn_Reload = new System.Windows.Forms.Button();
            this.lbl_Status = new System.Windows.Forms.Label();
            this.groupBox_ManualTest = new System.Windows.Forms.GroupBox();
            this.lbl_Station = new System.Windows.Forms.Label();
            this.cmb_Station = new System.Windows.Forms.ComboBox();
            this.lbl_Command = new System.Windows.Forms.Label();
            this.txt_Command = new System.Windows.Forms.TextBox();
            this.btn_Send = new System.Windows.Forms.Button();
            this.btn_ReadSel = new System.Windows.Forms.Button();
            this.btn_ZeroSel2 = new System.Windows.Forms.Button();
            this.lbl_Response = new System.Windows.Forms.Label();
            this.txt_Response = new System.Windows.Forms.TextBox();
            this.groupBox_MeasureHigh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_MeasureHigh)).BeginInit();
            this.groupBox_ManualTest.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox_MeasureHigh
            // 
            this.groupBox_MeasureHigh.Controls.Add(this.lbl_Status);
            this.groupBox_MeasureHigh.Controls.Add(this.btn_Reload);
            this.groupBox_MeasureHigh.Controls.Add(this.btn_Save);
            this.groupBox_MeasureHigh.Controls.Add(this.btn_ZeroAll);
            this.groupBox_MeasureHigh.Controls.Add(this.btn_ZeroSel);
            this.groupBox_MeasureHigh.Controls.Add(this.btn_ReadAll);
            this.groupBox_MeasureHigh.Controls.Add(this.btn_Disconnect);
            this.groupBox_MeasureHigh.Controls.Add(this.btn_Connect);
            this.groupBox_MeasureHigh.Controls.Add(this.dgv_MeasureHigh);
            this.groupBox_MeasureHigh.Controls.Add(this.lbl_Tip);
            this.groupBox_MeasureHigh.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox_MeasureHigh.Location = new System.Drawing.Point(12, 10);
            this.groupBox_MeasureHigh.Name = "groupBox_MeasureHigh";
            this.groupBox_MeasureHigh.Size = new System.Drawing.Size(1414, 366);
            this.groupBox_MeasureHigh.TabIndex = 0;
            this.groupBox_MeasureHigh.TabStop = false;
            this.groupBox_MeasureHigh.Text = "测高传感器（基恩士 IL-030 + DL-EN1，三工位共用一条 TCP 连接）";
            // 
            // lbl_Tip
            // 
            this.lbl_Tip.AutoSize = true;
            this.lbl_Tip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbl_Tip.Location = new System.Drawing.Point(14, 22);
            this.lbl_Tip.Name = "lbl_Tip";
            this.lbl_Tip.Size = new System.Drawing.Size(0, 12);
            this.lbl_Tip.TabIndex = 0;
            this.lbl_Tip.Text = "三个工位共用一台 DL-EN1 的 IP 与端口，各自绑定不同的传感器放大器 ID（ID01/ID02/ID03，可用【读全部(M0)】确认实际 ID）；改完点【保存参数】写入 MeasureHigh.ini，点【连接】立即生效。";
            // 
            // dgv_MeasureHigh
            // 
            this.dgv_MeasureHigh.AllowUserToAddRows = false;
            this.dgv_MeasureHigh.AllowUserToDeleteRows = false;
            this.dgv_MeasureHigh.AllowUserToResizeRows = false;
            this.dgv_MeasureHigh.BackgroundColor = System.Drawing.Color.White;
            this.dgv_MeasureHigh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_MeasureHigh.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_Station,
            this.col_Channel,
            this.col_Ip,
            this.col_Port,
            this.col_Value,
            this.col_State});
            this.dgv_MeasureHigh.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_MeasureHigh.Location = new System.Drawing.Point(14, 46);
            this.dgv_MeasureHigh.MultiSelect = false;
            this.dgv_MeasureHigh.Name = "dgv_MeasureHigh";
            this.dgv_MeasureHigh.RowHeadersVisible = false;
            this.dgv_MeasureHigh.RowTemplate.Height = 26;
            this.dgv_MeasureHigh.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_MeasureHigh.Size = new System.Drawing.Size(1386, 220);
            this.dgv_MeasureHigh.TabIndex = 1;
            // 
            // col_Station
            // 
            this.col_Station.HeaderText = "工位";
            this.col_Station.Name = "col_Station";
            this.col_Station.ReadOnly = true;
            this.col_Station.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.col_Station.Width = 140;
            // 
            // col_Channel
            // 
            this.col_Channel.HeaderText = "传感器ID";
            this.col_Channel.Name = "col_Channel";
            this.col_Channel.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.col_Channel.Width = 100;
            // 
            // col_Ip
            // 
            this.col_Ip.HeaderText = "IP地址";
            this.col_Ip.Name = "col_Ip";
            this.col_Ip.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.col_Ip.Width = 280;
            // 
            // col_Port
            // 
            this.col_Port.HeaderText = "端口";
            this.col_Port.Name = "col_Port";
            this.col_Port.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.col_Port.Width = 140;
            // 
            // col_Value
            // 
            this.col_Value.HeaderText = "当前值(mm)";
            this.col_Value.Name = "col_Value";
            this.col_Value.ReadOnly = true;
            this.col_Value.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.col_Value.Width = 200;
            // 
            // col_State
            // 
            this.col_State.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.col_State.HeaderText = "状态";
            this.col_State.Name = "col_State";
            this.col_State.ReadOnly = true;
            this.col_State.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // btn_Connect
            // 
            this.btn_Connect.Location = new System.Drawing.Point(14, 276);
            this.btn_Connect.Name = "btn_Connect";
            this.btn_Connect.Size = new System.Drawing.Size(110, 32);
            this.btn_Connect.TabIndex = 2;
            this.btn_Connect.Text = "连接";
            this.btn_Connect.UseVisualStyleBackColor = true;
            this.btn_Connect.Click += new System.EventHandler(this.btn_Connect_Click);
            // 
            // btn_Disconnect
            // 
            this.btn_Disconnect.Location = new System.Drawing.Point(132, 276);
            this.btn_Disconnect.Name = "btn_Disconnect";
            this.btn_Disconnect.Size = new System.Drawing.Size(110, 32);
            this.btn_Disconnect.TabIndex = 3;
            this.btn_Disconnect.Text = "断开";
            this.btn_Disconnect.UseVisualStyleBackColor = true;
            this.btn_Disconnect.Click += new System.EventHandler(this.btn_Disconnect_Click);
            // 
            // btn_ReadAll
            // 
            this.btn_ReadAll.Location = new System.Drawing.Point(250, 276);
            this.btn_ReadAll.Name = "btn_ReadAll";
            this.btn_ReadAll.Size = new System.Drawing.Size(140, 32);
            this.btn_ReadAll.TabIndex = 4;
            this.btn_ReadAll.Text = "读全部(M0)";
            this.btn_ReadAll.UseVisualStyleBackColor = true;
            this.btn_ReadAll.Click += new System.EventHandler(this.btn_ReadAll_Click);
            // 
            // btn_ZeroSel
            // 
            this.btn_ZeroSel.Location = new System.Drawing.Point(398, 276);
            this.btn_ZeroSel.Name = "btn_ZeroSel";
            this.btn_ZeroSel.Size = new System.Drawing.Size(130, 32);
            this.btn_ZeroSel.TabIndex = 5;
            this.btn_ZeroSel.Text = "清零选中工位";
            this.btn_ZeroSel.UseVisualStyleBackColor = true;
            this.btn_ZeroSel.Click += new System.EventHandler(this.btn_ZeroSel_Click);
            // 
            // btn_ZeroAll
            // 
            this.btn_ZeroAll.Location = new System.Drawing.Point(536, 276);
            this.btn_ZeroAll.Name = "btn_ZeroAll";
            this.btn_ZeroAll.Size = new System.Drawing.Size(120, 32);
            this.btn_ZeroAll.TabIndex = 6;
            this.btn_ZeroAll.Text = "清零全部工位";
            this.btn_ZeroAll.UseVisualStyleBackColor = true;
            this.btn_ZeroAll.Click += new System.EventHandler(this.btn_ZeroAll_Click);
            // 
            // btn_Save
            // 
            this.btn_Save.Location = new System.Drawing.Point(664, 276);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(120, 32);
            this.btn_Save.TabIndex = 7;
            this.btn_Save.Text = "保存参数";
            this.btn_Save.UseVisualStyleBackColor = true;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // btn_Reload
            // 
            this.btn_Reload.Location = new System.Drawing.Point(792, 276);
            this.btn_Reload.Name = "btn_Reload";
            this.btn_Reload.Size = new System.Drawing.Size(130, 32);
            this.btn_Reload.TabIndex = 8;
            this.btn_Reload.Text = "重新加载参数";
            this.btn_Reload.UseVisualStyleBackColor = true;
            this.btn_Reload.Click += new System.EventHandler(this.btn_Reload_Click);
            // 
            // lbl_Status
            // 
            this.lbl_Status.BackColor = System.Drawing.Color.White;
            this.lbl_Status.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Status.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_Status.ForeColor = System.Drawing.Color.Black;
            this.lbl_Status.Location = new System.Drawing.Point(14, 318);
            this.lbl_Status.Name = "lbl_Status";
            this.lbl_Status.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.lbl_Status.Size = new System.Drawing.Size(1386, 36);
            this.lbl_Status.TabIndex = 9;
            this.lbl_Status.Text = "就绪";
            this.lbl_Status.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBox_ManualTest
            // 
            this.groupBox_ManualTest.Controls.Add(this.txt_Response);
            this.groupBox_ManualTest.Controls.Add(this.lbl_Response);
            this.groupBox_ManualTest.Controls.Add(this.btn_ZeroSel2);
            this.groupBox_ManualTest.Controls.Add(this.btn_ReadSel);
            this.groupBox_ManualTest.Controls.Add(this.btn_Send);
            this.groupBox_ManualTest.Controls.Add(this.txt_Command);
            this.groupBox_ManualTest.Controls.Add(this.lbl_Command);
            this.groupBox_ManualTest.Controls.Add(this.cmb_Station);
            this.groupBox_ManualTest.Controls.Add(this.lbl_Station);
            this.groupBox_ManualTest.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox_ManualTest.Location = new System.Drawing.Point(12, 384);
            this.groupBox_ManualTest.Name = "groupBox_ManualTest";
            this.groupBox_ManualTest.Size = new System.Drawing.Size(1414, 244);
            this.groupBox_ManualTest.TabIndex = 1;
            this.groupBox_ManualTest.TabStop = false;
            this.groupBox_ManualTest.Text = "手动测试（未连接会自动连接一次；读指令为阻塞操作，最长等 1 秒）";
            // 
            // lbl_Station
            // 
            this.lbl_Station.AutoSize = true;
            this.lbl_Station.Location = new System.Drawing.Point(14, 32);
            this.lbl_Station.Name = "lbl_Station";
            this.lbl_Station.Size = new System.Drawing.Size(41, 12);
            this.lbl_Station.TabIndex = 0;
            this.lbl_Station.Text = "工位：";
            // 
            // cmb_Station
            // 
            this.cmb_Station.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Station.FormattingEnabled = true;
            this.cmb_Station.Location = new System.Drawing.Point(62, 28);
            this.cmb_Station.Name = "cmb_Station";
            this.cmb_Station.Size = new System.Drawing.Size(140, 20);
            this.cmb_Station.TabIndex = 1;
            this.cmb_Station.SelectedIndexChanged += new System.EventHandler(this.cmb_Station_SelectedIndexChanged);
            // 
            // lbl_Command
            // 
            this.lbl_Command.AutoSize = true;
            this.lbl_Command.Location = new System.Drawing.Point(220, 32);
            this.lbl_Command.Name = "lbl_Command";
            this.lbl_Command.Size = new System.Drawing.Size(41, 12);
            this.lbl_Command.TabIndex = 2;
            this.lbl_Command.Text = "指令：";
            // 
            // txt_Command
            // 
            this.txt_Command.Location = new System.Drawing.Point(268, 28);
            this.txt_Command.Name = "txt_Command";
            this.txt_Command.Size = new System.Drawing.Size(220, 21);
            this.txt_Command.TabIndex = 3;
            this.txt_Command.Text = "SR,01,037";
            // 
            // btn_Send
            // 
            this.btn_Send.Location = new System.Drawing.Point(500, 26);
            this.btn_Send.Name = "btn_Send";
            this.btn_Send.Size = new System.Drawing.Size(100, 28);
            this.btn_Send.TabIndex = 4;
            this.btn_Send.Text = "发送";
            this.btn_Send.UseVisualStyleBackColor = true;
            this.btn_Send.Click += new System.EventHandler(this.btn_Send_Click);
            // 
            // btn_ReadSel
            // 
            this.btn_ReadSel.Location = new System.Drawing.Point(610, 26);
            this.btn_ReadSel.Name = "btn_ReadSel";
            this.btn_ReadSel.Size = new System.Drawing.Size(130, 28);
            this.btn_ReadSel.TabIndex = 5;
            this.btn_ReadSel.Text = "读取本ID(SR)";
            this.btn_ReadSel.UseVisualStyleBackColor = true;
            this.btn_ReadSel.Click += new System.EventHandler(this.btn_ReadSel_Click);
            // 
            // btn_ZeroSel2
            // 
            this.btn_ZeroSel2.Location = new System.Drawing.Point(750, 26);
            this.btn_ZeroSel2.Name = "btn_ZeroSel2";
            this.btn_ZeroSel2.Size = new System.Drawing.Size(130, 28);
            this.btn_ZeroSel2.TabIndex = 6;
            this.btn_ZeroSel2.Text = "清零本ID(SW)";
            this.btn_ZeroSel2.UseVisualStyleBackColor = true;
            this.btn_ZeroSel2.Click += new System.EventHandler(this.btn_ZeroSel2_Click);
            // 
            // lbl_Response
            // 
            this.lbl_Response.AutoSize = true;
            this.lbl_Response.Location = new System.Drawing.Point(14, 68);
            this.lbl_Response.Name = "lbl_Response";
            this.lbl_Response.Size = new System.Drawing.Size(41, 12);
            this.lbl_Response.TabIndex = 7;
            this.lbl_Response.Text = "应答：";
            // 
            // txt_Response
            // 
            this.txt_Response.BackColor = System.Drawing.Color.White;
            this.txt_Response.Font = new System.Drawing.Font("Consolas", 9F);
            this.txt_Response.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_Response.Location = new System.Drawing.Point(14, 90);
            this.txt_Response.Multiline = true;
            this.txt_Response.Name = "txt_Response";
            this.txt_Response.ReadOnly = true;
            this.txt_Response.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txt_Response.Size = new System.Drawing.Size(1386, 140);
            this.txt_Response.TabIndex = 8;
            // 
            // Form_CommSetting
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.LightSteelBlue;
            this.ClientSize = new System.Drawing.Size(1438, 640);
            this.Controls.Add(this.groupBox_ManualTest);
            this.Controls.Add(this.groupBox_MeasureHigh);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("宋体", 9F);
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_CommSetting";
            this.Text = "通讯设置";
            this.Load += new System.EventHandler(this.Form_CommSetting_Load);
            this.groupBox_MeasureHigh.ResumeLayout(false);
            this.groupBox_MeasureHigh.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_MeasureHigh)).EndInit();
            this.groupBox_ManualTest.ResumeLayout(false);
            this.groupBox_ManualTest.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox_MeasureHigh;
        private System.Windows.Forms.Label lbl_Tip;
        private System.Windows.Forms.DataGridView dgv_MeasureHigh;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Station;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Channel;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Ip;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Port;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Value;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_State;
        private System.Windows.Forms.Button btn_Connect;
        private System.Windows.Forms.Button btn_Disconnect;
        private System.Windows.Forms.Button btn_ReadAll;
        private System.Windows.Forms.Button btn_ZeroSel;
        private System.Windows.Forms.Button btn_ZeroAll;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.Button btn_Reload;
        private System.Windows.Forms.Label lbl_Status;
        private System.Windows.Forms.GroupBox groupBox_ManualTest;
        private System.Windows.Forms.Label lbl_Station;
        private System.Windows.Forms.ComboBox cmb_Station;
        private System.Windows.Forms.Label lbl_Command;
        private System.Windows.Forms.TextBox txt_Command;
        private System.Windows.Forms.Button btn_Send;
        private System.Windows.Forms.Button btn_ReadSel;
        private System.Windows.Forms.Button btn_ZeroSel2;
        private System.Windows.Forms.Label lbl_Response;
        private System.Windows.Forms.TextBox txt_Response;
    }
}
