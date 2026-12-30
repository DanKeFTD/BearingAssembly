
namespace AttachMachine
{
    partial class Form_PassWord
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
            this.txt_PassWord = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.labelX1 = new DevComponents.DotNetBar.LabelX();
            this.btn_确认 = new DevComponents.DotNetBar.ButtonX();
            this.SuspendLayout();
            // 
            // txt_PassWord
            // 
            this.txt_PassWord.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.txt_PassWord.Border.Class = "TextBoxBorder";
            this.txt_PassWord.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.txt_PassWord.DisabledBackColor = System.Drawing.Color.White;
            this.txt_PassWord.ForeColor = System.Drawing.Color.Black;
            this.txt_PassWord.Location = new System.Drawing.Point(111, 63);
            this.txt_PassWord.Name = "txt_PassWord";
            this.txt_PassWord.PreventEnterBeep = true;
            this.txt_PassWord.Size = new System.Drawing.Size(139, 21);
            this.txt_PassWord.TabIndex = 0;
            // 
            // labelX1
            // 
            // 
            // 
            // 
            this.labelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX1.Location = new System.Drawing.Point(30, 63);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(75, 23);
            this.labelX1.TabIndex = 1;
            this.labelX1.Text = "密码：";
            // 
            // btn_确认
            // 
            this.btn_确认.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_确认.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.btn_确认.Location = new System.Drawing.Point(243, 124);
            this.btn_确认.Name = "btn_确认";
            this.btn_确认.Size = new System.Drawing.Size(100, 41);
            this.btn_确认.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_确认.TabIndex = 2;
            this.btn_确认.Text = "确认";
            this.btn_确认.Click += new System.EventHandler(this.btn_确认_Click);
            // 
            // Form_PassWord
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(355, 177);
            this.Controls.Add(this.btn_确认);
            this.Controls.Add(this.labelX1);
            this.Controls.Add(this.txt_PassWord);
            this.DoubleBuffered = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_PassWord";
            this.Text = "密码界面";
            this.ResumeLayout(false);

        }

        #endregion

        private DevComponents.DotNetBar.Controls.TextBoxX txt_PassWord;
        private DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.DotNetBar.ButtonX btn_确认;
    }
}