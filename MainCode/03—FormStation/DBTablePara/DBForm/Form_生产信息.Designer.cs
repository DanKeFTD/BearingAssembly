
namespace AttachMachine
{
    partial class Form_生产信息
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.ProDateGrieView = new DevComponents.DotNetBar.Controls.DataGridViewX();
            this.btn_增加 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.ProDateGrieView)).BeginInit();
            this.SuspendLayout();
            // 
            // ProDateGrieView
            // 
            this.ProDateGrieView.AllowUserToAddRows = false;
            this.ProDateGrieView.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ProDateGrieView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.ProDateGrieView.ColumnHeadersHeight = 26;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.ProDateGrieView.DefaultCellStyle = dataGridViewCellStyle2;
            this.ProDateGrieView.EnableHeadersVisualStyles = false;
            this.ProDateGrieView.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(170)))), ((int)(((byte)(170)))));
            this.ProDateGrieView.Location = new System.Drawing.Point(7, 3);
            this.ProDateGrieView.Name = "ProDateGrieView";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ProDateGrieView.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.ProDateGrieView.RowTemplate.Height = 23;
            this.ProDateGrieView.Size = new System.Drawing.Size(1217, 625);
            this.ProDateGrieView.TabIndex = 6;
            // 
            // btn_增加
            // 
            this.btn_增加.Location = new System.Drawing.Point(1230, 41);
            this.btn_增加.Name = "btn_增加";
            this.btn_增加.Size = new System.Drawing.Size(120, 62);
            this.btn_增加.TabIndex = 7;
            this.btn_增加.Text = "增加";
            this.btn_增加.UseVisualStyleBackColor = true;
            this.btn_增加.Click += new System.EventHandler(this.btn_增加_Click);
            // 
            // Form_生产信息
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1362, 633);
            this.Controls.Add(this.btn_增加);
            this.Controls.Add(this.ProDateGrieView);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_生产信息";
            this.Text = "Form_生产信息";
            this.Load += new System.EventHandler(this.Form_生产信息_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ProDateGrieView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevComponents.DotNetBar.Controls.DataGridViewX ProDateGrieView;
        private System.Windows.Forms.Button btn_增加;
    }
}