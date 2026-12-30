
namespace AttachMachine
{
    partial class Form_NGImagShow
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.labelX1 = new DevComponents.DotNetBar.LabelX();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.hWindow_Final1 = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.dwg_UpNgPhtoPath = new DevComponents.DotNetBar.Controls.DataGridViewX();
            this.序号 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.参数名 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dwg_DownNgPhtoPath = new DevComponents.DotNetBar.Controls.DataGridViewX();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bt_UpRobotPickPutPos = new DevComponents.DotNetBar.ButtonX();
            this.buttonX1 = new DevComponents.DotNetBar.ButtonX();
            ((System.ComponentModel.ISupportInitialize)(this.dwg_UpNgPhtoPath)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dwg_DownNgPhtoPath)).BeginInit();
            this.SuspendLayout();
            // 
            // labelX1
            // 
            this.labelX1.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.labelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX1.ForeColor = System.Drawing.Color.Black;
            this.labelX1.Location = new System.Drawing.Point(6, 3);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(20, 20);
            this.labelX1.TabIndex = 291;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 400;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // hWindow_Final1
            // 
            this.hWindow_Final1.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Final1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Final1.brush_region = null;
            this.hWindow_Final1.DrawModel = false;
            this.hWindow_Final1.final_region = null;
            this.hWindow_Final1.Image = null;
            this.hWindow_Final1.Location = new System.Drawing.Point(27, 22);
            this.hWindow_Final1.Name = "hWindow_Final1";
            this.hWindow_Final1.Size = new System.Drawing.Size(558, 539);
            this.hWindow_Final1.TabIndex = 292;
            // 
            // dwg_UpNgPhtoPath
            // 
            this.dwg_UpNgPhtoPath.AllowUserToAddRows = false;
            this.dwg_UpNgPhtoPath.AllowUserToDeleteRows = false;
            this.dwg_UpNgPhtoPath.AllowUserToResizeColumns = false;
            this.dwg_UpNgPhtoPath.AllowUserToResizeRows = false;
            this.dwg_UpNgPhtoPath.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("宋体", 9F);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dwg_UpNgPhtoPath.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dwg_UpNgPhtoPath.ColumnHeadersHeight = 25;
            this.dwg_UpNgPhtoPath.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.序号,
            this.参数名});
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("宋体", 9F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dwg_UpNgPhtoPath.DefaultCellStyle = dataGridViewCellStyle8;
            this.dwg_UpNgPhtoPath.EnableHeadersVisualStyles = false;
            this.dwg_UpNgPhtoPath.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(170)))), ((int)(((byte)(170)))));
            this.dwg_UpNgPhtoPath.Location = new System.Drawing.Point(605, 32);
            this.dwg_UpNgPhtoPath.Name = "dwg_UpNgPhtoPath";
            this.dwg_UpNgPhtoPath.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("宋体", 9F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dwg_UpNgPhtoPath.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dwg_UpNgPhtoPath.RowHeadersVisible = false;
            this.dwg_UpNgPhtoPath.RowHeadersWidth = 30;
            this.dwg_UpNgPhtoPath.RowTemplate.Height = 23;
            this.dwg_UpNgPhtoPath.Size = new System.Drawing.Size(548, 229);
            this.dwg_UpNgPhtoPath.TabIndex = 293;
            // 
            // 序号
            // 
            this.序号.HeaderText = "序号";
            this.序号.Name = "序号";
            this.序号.ReadOnly = true;
            this.序号.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.序号.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.序号.Width = 40;
            // 
            // 参数名
            // 
            this.参数名.HeaderText = "参数名";
            this.参数名.Name = "参数名";
            this.参数名.ReadOnly = true;
            this.参数名.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.参数名.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.参数名.Width = 500;
            // 
            // dwg_DownNgPhtoPath
            // 
            this.dwg_DownNgPhtoPath.AllowUserToAddRows = false;
            this.dwg_DownNgPhtoPath.AllowUserToDeleteRows = false;
            this.dwg_DownNgPhtoPath.AllowUserToResizeColumns = false;
            this.dwg_DownNgPhtoPath.AllowUserToResizeRows = false;
            this.dwg_DownNgPhtoPath.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("宋体", 9F);
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dwg_DownNgPhtoPath.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.dwg_DownNgPhtoPath.ColumnHeadersHeight = 25;
            this.dwg_DownNgPhtoPath.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2});
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("宋体", 9F);
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dwg_DownNgPhtoPath.DefaultCellStyle = dataGridViewCellStyle11;
            this.dwg_DownNgPhtoPath.EnableHeadersVisualStyles = false;
            this.dwg_DownNgPhtoPath.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(170)))), ((int)(((byte)(170)))));
            this.dwg_DownNgPhtoPath.Location = new System.Drawing.Point(605, 311);
            this.dwg_DownNgPhtoPath.Name = "dwg_DownNgPhtoPath";
            this.dwg_DownNgPhtoPath.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("宋体", 9F);
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dwg_DownNgPhtoPath.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.dwg_DownNgPhtoPath.RowHeadersVisible = false;
            this.dwg_DownNgPhtoPath.RowHeadersWidth = 30;
            this.dwg_DownNgPhtoPath.RowTemplate.Height = 23;
            this.dwg_DownNgPhtoPath.Size = new System.Drawing.Size(548, 229);
            this.dwg_DownNgPhtoPath.TabIndex = 293;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "序号";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn1.Width = 40;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "参数名";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn2.Width = 500;
            // 
            // bt_UpRobotPickPutPos
            // 
            this.bt_UpRobotPickPutPos.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_UpRobotPickPutPos.BackColor = System.Drawing.Color.SandyBrown;
            this.bt_UpRobotPickPutPos.Checked = true;
            this.bt_UpRobotPickPutPos.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.bt_UpRobotPickPutPos.FocusCuesEnabled = false;
            this.bt_UpRobotPickPutPos.Location = new System.Drawing.Point(605, 267);
            this.bt_UpRobotPickPutPos.Name = "bt_UpRobotPickPutPos";
            this.bt_UpRobotPickPutPos.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.bt_UpRobotPickPutPos.Size = new System.Drawing.Size(114, 31);
            this.bt_UpRobotPickPutPos.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.bt_UpRobotPickPutPos.SubItemsExpandWidth = 0;
            this.bt_UpRobotPickPutPos.Symbol = "";
            this.bt_UpRobotPickPutPos.SymbolSize = 16F;
            this.bt_UpRobotPickPutPos.TabIndex = 294;
            this.bt_UpRobotPickPutPos.Text = "加载图像";
            this.bt_UpRobotPickPutPos.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.bt_UpRobotPickPutPos.Tooltip = "测试模板";
            // 
            // buttonX1
            // 
            this.buttonX1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonX1.BackColor = System.Drawing.Color.SandyBrown;
            this.buttonX1.Checked = true;
            this.buttonX1.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.buttonX1.FocusCuesEnabled = false;
            this.buttonX1.Location = new System.Drawing.Point(605, 546);
            this.buttonX1.Name = "buttonX1";
            this.buttonX1.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.buttonX1.Size = new System.Drawing.Size(114, 31);
            this.buttonX1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.buttonX1.SubItemsExpandWidth = 0;
            this.buttonX1.Symbol = "";
            this.buttonX1.SymbolSize = 16F;
            this.buttonX1.TabIndex = 294;
            this.buttonX1.Text = "加载图像";
            this.buttonX1.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.buttonX1.Tooltip = "测试模板";
            // 
            // Form_NGImagShow
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1318, 616);
            this.Controls.Add(this.buttonX1);
            this.Controls.Add(this.bt_UpRobotPickPutPos);
            this.Controls.Add(this.dwg_DownNgPhtoPath);
            this.Controls.Add(this.dwg_UpNgPhtoPath);
            this.Controls.Add(this.hWindow_Final1);
            this.Controls.Add(this.labelX1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_NGImagShow";
            this.Text = "Form_B侧Tray盘显示";
            this.Load += new System.EventHandler(this.Form_Auto_BarryTray_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dwg_UpNgPhtoPath)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dwg_DownNgPhtoPath)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private DevComponents.DotNetBar.LabelX labelX1;
        private System.Windows.Forms.Timer timer1;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindow_Final1;
        private DevComponents.DotNetBar.Controls.DataGridViewX dwg_UpNgPhtoPath;
        private System.Windows.Forms.DataGridViewTextBoxColumn 序号;
        private System.Windows.Forms.DataGridViewTextBoxColumn 参数名;
        private DevComponents.DotNetBar.Controls.DataGridViewX dwg_DownNgPhtoPath;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DevComponents.DotNetBar.ButtonX bt_UpRobotPickPutPos;
        private DevComponents.DotNetBar.ButtonX buttonX1;
    }
}