namespace AttachMachine
{
    partial class Form_TestMeasureHigh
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btn_SavePara = new DevComponents.DotNetBar.ButtonX();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.dataGridViewX1 = new DevComponents.DotNetBar.Controls.DataGridViewX();
            this.HoleInde = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.BtnHoleMeasure = new DevComponents.DotNetBar.ButtonX();
            this.intPosindex = new DevComponents.Editors.IntegerInput();
            this.label1 = new System.Windows.Forms.Label();
            this.intStartIndex = new DevComponents.Editors.IntegerInput();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewX1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.intPosindex)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.intStartIndex)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_SavePara
            // 
            this.btn_SavePara.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_SavePara.BackColor = System.Drawing.Color.Orange;
            this.btn_SavePara.Checked = true;
            this.btn_SavePara.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.btn_SavePara.FocusCuesEnabled = false;
            this.btn_SavePara.Font = new System.Drawing.Font("宋体", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_SavePara.Location = new System.Drawing.Point(1332, 584);
            this.btn_SavePara.Name = "btn_SavePara";
            this.btn_SavePara.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_SavePara.Size = new System.Drawing.Size(136, 48);
            this.btn_SavePara.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_SavePara.SubItemsExpandWidth = 0;
            this.btn_SavePara.Symbol = "";
            this.btn_SavePara.SymbolSize = 16F;
            this.btn_SavePara.TabIndex = 62;
            this.btn_SavePara.Text = "保存";
            this.btn_SavePara.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_SavePara.Click += new System.EventHandler(this.btn_SavePara_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 200;
            // 
            // dataGridViewX1
            // 
            this.dataGridViewX1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewX1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.HoleInde,
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column6});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewX1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewX1.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(170)))), ((int)(((byte)(170)))));
            this.dataGridViewX1.Location = new System.Drawing.Point(6, 12);
            this.dataGridViewX1.Name = "dataGridViewX1";
            this.dataGridViewX1.RowHeadersWidth = 51;
            this.dataGridViewX1.RowTemplate.Height = 27;
            this.dataGridViewX1.Size = new System.Drawing.Size(932, 606);
            this.dataGridViewX1.TabIndex = 63;
            // 
            // HoleInde
            // 
            this.HoleInde.HeaderText = "穴号";
            this.HoleInde.MinimumWidth = 6;
            this.HoleInde.Name = "HoleInde";
            this.HoleInde.Width = 125;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "位置1";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.Width = 125;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "位置2";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.Width = 125;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "位置3";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.Width = 125;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "位置4";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.Width = 125;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "位置5";
            this.Column5.MinimumWidth = 6;
            this.Column5.Name = "Column5";
            this.Column5.Width = 125;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "位置6";
            this.Column6.MinimumWidth = 6;
            this.Column6.Name = "Column6";
            this.Column6.Width = 125;
            // 
            // BtnHoleMeasure
            // 
            this.BtnHoleMeasure.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.BtnHoleMeasure.BackColor = System.Drawing.SystemColors.Control;
            this.BtnHoleMeasure.Checked = true;
            this.BtnHoleMeasure.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.BtnHoleMeasure.FocusCuesEnabled = false;
            this.BtnHoleMeasure.Location = new System.Drawing.Point(977, 143);
            this.BtnHoleMeasure.Margin = new System.Windows.Forms.Padding(4);
            this.BtnHoleMeasure.Name = "BtnHoleMeasure";
            this.BtnHoleMeasure.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.BtnHoleMeasure.Size = new System.Drawing.Size(225, 84);
            this.BtnHoleMeasure.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.BtnHoleMeasure.SubItemsExpandWidth = 0;
            this.BtnHoleMeasure.Symbol = "";
            this.BtnHoleMeasure.SymbolSize = 12F;
            this.BtnHoleMeasure.TabIndex = 203;
            this.BtnHoleMeasure.Text = "穴位一键测量";
            this.BtnHoleMeasure.Tooltip = "测试";
            this.BtnHoleMeasure.Click += new System.EventHandler(this.BtnHoleMeasure_Click);
            // 
            // intPosindex
            // 
            // 
            // 
            // 
            this.intPosindex.BackgroundStyle.Class = "DateTimeInputBackground";
            this.intPosindex.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.intPosindex.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.intPosindex.Location = new System.Drawing.Point(1085, 57);
            this.intPosindex.MaxValue = 6;
            this.intPosindex.MinValue = 1;
            this.intPosindex.Name = "intPosindex";
            this.intPosindex.ShowUpDown = true;
            this.intPosindex.Size = new System.Drawing.Size(117, 25);
            this.intPosindex.TabIndex = 205;
            this.intPosindex.Value = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(974, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(105, 15);
            this.label1.TabIndex = 206;
            this.label1.Text = "测量位置选择 ";
            // 
            // intStartIndex
            // 
            // 
            // 
            // 
            this.intStartIndex.BackgroundStyle.Class = "DateTimeInputBackground";
            this.intStartIndex.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.intStartIndex.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.intStartIndex.Location = new System.Drawing.Point(1085, 97);
            this.intStartIndex.MaxValue = 8;
            this.intStartIndex.MinValue = 1;
            this.intStartIndex.Name = "intStartIndex";
            this.intStartIndex.ShowUpDown = true;
            this.intStartIndex.Size = new System.Drawing.Size(117, 25);
            this.intStartIndex.TabIndex = 205;
            this.intStartIndex.Value = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(974, 103);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 15);
            this.label2.TabIndex = 206;
            this.label2.Text = "初始穴位选择";
            // 
            // Form_TestMeasureHigh
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1503, 646);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.intStartIndex);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.intPosindex);
            this.Controls.Add(this.BtnHoleMeasure);
            this.Controls.Add(this.dataGridViewX1);
            this.Controls.Add(this.btn_SavePara);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_TestMeasureHigh";
            this.Text = "点胶轨迹示教";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Form_UpDownRelation_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewX1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.intPosindex)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.intStartIndex)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion


        private DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.DotNetBar.LabelX labelX2;
        private DevComponents.DotNetBar.ButtonX btn_SavePara;
        private System.Windows.Forms.Timer timer1;
        private DevComponents.DotNetBar.Controls.DataGridViewX dataGridViewX1;
        private System.Windows.Forms.DataGridViewTextBoxColumn HoleInde;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private DevComponents.DotNetBar.ButtonX BtnHoleMeasure;
        private DevComponents.Editors.IntegerInput intPosindex;
        private System.Windows.Forms.Label label1;
        private DevComponents.Editors.IntegerInput intStartIndex;
        private System.Windows.Forms.Label label2;
    }
}