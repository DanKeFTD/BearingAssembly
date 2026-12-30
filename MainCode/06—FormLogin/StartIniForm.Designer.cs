namespace AttachMachine
{
    partial class Form_StartIni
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
            this.prgloadbar = new System.Windows.Forms.ProgressBar();
            this.load_item_name = new DevComponents.DotNetBar.LabelX();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lab_软件名称 = new DevComponents.DotNetBar.LabelX();
            this.SuspendLayout();
            // 
            // prgloadbar
            // 
            this.prgloadbar.BackColor = System.Drawing.Color.White;
            this.prgloadbar.ForeColor = System.Drawing.Color.Black;
            this.prgloadbar.Location = new System.Drawing.Point(1, 278);
            this.prgloadbar.Maximum = 60;
            this.prgloadbar.Name = "prgloadbar";
            this.prgloadbar.Size = new System.Drawing.Size(478, 44);
            this.prgloadbar.TabIndex = 9;
            // 
            // load_item_name
            // 
            this.load_item_name.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.load_item_name.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.load_item_name.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.load_item_name.ForeColor = System.Drawing.Color.Black;
            this.load_item_name.Location = new System.Drawing.Point(-1, 239);
            this.load_item_name.Name = "load_item_name";
            this.load_item_name.Size = new System.Drawing.Size(480, 38);
            this.load_item_name.TabIndex = 10;
            this.load_item_name.Text = "labelX1";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(211)))), ((int)(((byte)(211)))));
            this.panel1.BackgroundImage = global::AttachMachine.Properties.Resources.奥森维尔140_140;
            this.panel1.ForeColor = System.Drawing.Color.Black;
            this.panel1.Location = new System.Drawing.Point(-2, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(127, 111);
            this.panel1.TabIndex = 11;
            // 
            // lab_软件名称
            // 
            this.lab_软件名称.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.lab_软件名称.BackgroundStyle.BackColor = System.Drawing.Color.Transparent;
            this.lab_软件名称.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab_软件名称.Font = new System.Drawing.Font("宋体", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lab_软件名称.ForeColor = System.Drawing.Color.Black;
            this.lab_软件名称.Location = new System.Drawing.Point(57, 126);
            this.lab_软件名称.Name = "lab_软件名称";
            this.lab_软件名称.Size = new System.Drawing.Size(351, 66);
            this.lab_软件名称.TabIndex = 105;
            this.lab_软件名称.Text = "BearingAssembly";
            this.lab_软件名称.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // Form_StartIni
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSteelBlue;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.BackgroundImageUnderCaption = true;
            this.ClientSize = new System.Drawing.Size(478, 323);
            this.Controls.Add(this.lab_软件名称);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.load_item_name);
            this.Controls.Add(this.prgloadbar);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_StartIni";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MetroForm";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Form_StartIni_Load);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.ProgressBar prgloadbar;
        public DevComponents.DotNetBar.LabelX load_item_name;
        private System.Windows.Forms.Panel panel1;
        private DevComponents.DotNetBar.LabelX lab_软件名称;
    }
}