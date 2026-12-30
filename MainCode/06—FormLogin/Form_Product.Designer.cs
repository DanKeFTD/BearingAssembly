namespace AttachMachine
{
    partial class Form_Product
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Product));
            this.labelX1 = new DevComponents.DotNetBar.LabelX();
            this.NewFileNameTB = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.DeleBT = new DevComponents.DotNetBar.ButtonX();
            this.NewBT = new DevComponents.DotNetBar.ButtonX();
            this.OpenBT = new DevComponents.DotNetBar.ButtonX();
            this.ProjectLB = new DevComponents.DotNetBar.ListBoxAdv();
            this.SuspendLayout();
            // 
            // labelX1
            // 
            // 
            // 
            // 
            this.labelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX1.Location = new System.Drawing.Point(3, 4);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(90, 23);
            this.labelX1.TabIndex = 19;
            this.labelX1.Text = "新建产品名称：";
            // 
            // NewFileNameTB
            // 
            this.NewFileNameTB.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.NewFileNameTB.Border.Class = "TextBoxBorder";
            this.NewFileNameTB.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.NewFileNameTB.DisabledBackColor = System.Drawing.Color.White;
            this.NewFileNameTB.ForeColor = System.Drawing.Color.Black;
            this.NewFileNameTB.Location = new System.Drawing.Point(99, 5);
            this.NewFileNameTB.Name = "NewFileNameTB";
            this.NewFileNameTB.PreventEnterBeep = true;
            this.NewFileNameTB.Size = new System.Drawing.Size(149, 22);
            this.NewFileNameTB.TabIndex = 18;
            this.NewFileNameTB.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // DeleBT
            // 
            this.DeleBT.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.DeleBT.BackColor = System.Drawing.Color.Silver;
            this.DeleBT.Checked = true;
            this.DeleBT.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.DeleBT.Enabled = false;
            this.DeleBT.Location = new System.Drawing.Point(151, 255);
            this.DeleBT.Name = "DeleBT";
            this.DeleBT.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(8);
            this.DeleBT.Size = new System.Drawing.Size(75, 40);
            this.DeleBT.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.DeleBT.Symbol = "";
            this.DeleBT.TabIndex = 17;
            this.DeleBT.Text = "删除";
            this.DeleBT.Click += new System.EventHandler(this.DeleBT_Click);
            // 
            // NewBT
            // 
            this.NewBT.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.NewBT.BackColor = System.Drawing.Color.Silver;
            this.NewBT.Checked = true;
            this.NewBT.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.NewBT.Enabled = false;
            this.NewBT.Location = new System.Drawing.Point(254, 4);
            this.NewBT.Name = "NewBT";
            this.NewBT.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(8);
            this.NewBT.Size = new System.Drawing.Size(115, 40);
            this.NewBT.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.NewBT.Symbol = "58269";
            this.NewBT.SymbolSet = DevComponents.DotNetBar.eSymbolSet.Material;
            this.NewBT.TabIndex = 16;
            this.NewBT.Text = "复制当前已经加载的产品";
            this.NewBT.Click += new System.EventHandler(this.NewBT_Click);
            // 
            // OpenBT
            // 
            this.OpenBT.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.OpenBT.BackColor = System.Drawing.Color.Silver;
            this.OpenBT.Checked = true;
            this.OpenBT.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.OpenBT.Location = new System.Drawing.Point(0, 255);
            this.OpenBT.Name = "OpenBT";
            this.OpenBT.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(8);
            this.OpenBT.Size = new System.Drawing.Size(77, 40);
            this.OpenBT.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.OpenBT.Symbol = "";
            this.OpenBT.TabIndex = 14;
            this.OpenBT.Text = "打开";
            this.OpenBT.Click += new System.EventHandler(this.OpenBT_Click);
            // 
            // ProjectLB
            // 
            this.ProjectLB.AutoScroll = true;
            // 
            // 
            // 
            this.ProjectLB.BackgroundStyle.Class = "ListBoxAdv";
            this.ProjectLB.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.ProjectLB.CheckStateMember = null;
            this.ProjectLB.ContainerControlProcessDialogKey = true;
            this.ProjectLB.DragDropSupport = true;
            this.ProjectLB.LicenseKey = "F962CEC7-CD8F-4911-A9E9-CAB39962FC1F";
            this.ProjectLB.Location = new System.Drawing.Point(0, 46);
            this.ProjectLB.Name = "ProjectLB";
            this.ProjectLB.Size = new System.Drawing.Size(369, 199);
            this.ProjectLB.TabIndex = 12;
            // 
            // Form_Product
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(377, 304);
            this.Controls.Add(this.labelX1);
            this.Controls.Add(this.NewFileNameTB);
            this.Controls.Add(this.DeleBT);
            this.Controls.Add(this.NewBT);
            this.Controls.Add(this.OpenBT);
            this.Controls.Add(this.ProjectLB);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Black;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_Product";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Form_Product_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.DotNetBar.Controls.TextBoxX NewFileNameTB;
        public DevComponents.DotNetBar.ButtonX DeleBT;
        public DevComponents.DotNetBar.ButtonX NewBT;
        public DevComponents.DotNetBar.ButtonX OpenBT;
        private DevComponents.DotNetBar.ListBoxAdv ProjectLB;
    }
}