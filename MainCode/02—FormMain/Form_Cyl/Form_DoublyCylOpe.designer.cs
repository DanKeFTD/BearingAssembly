
namespace AttachMachine
{
    partial class Form_DoublyCylOpe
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
            this.group_Name = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.btn_CylOutPutM = new DevComponents.DotNetBar.ButtonX();
            this.btn_CylOutPutO = new DevComponents.DotNetBar.ButtonX();
            this.lab_原点 = new DevComponents.DotNetBar.LabelX();
            this.lab_动点 = new DevComponents.DotNetBar.LabelX();
            this.group_Name.SuspendLayout();
            this.SuspendLayout();
            // 
            // group_Name
            // 
            this.group_Name.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.group_Name.BackColor = System.Drawing.Color.White;
            this.group_Name.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.group_Name.Controls.Add(this.btn_CylOutPutM);
            this.group_Name.Controls.Add(this.btn_CylOutPutO);
            this.group_Name.Controls.Add(this.lab_原点);
            this.group_Name.Controls.Add(this.lab_动点);
            this.group_Name.DisabledBackColor = System.Drawing.Color.Empty;
            this.group_Name.Location = new System.Drawing.Point(6, 8);
            this.group_Name.Name = "group_Name";
            this.group_Name.Size = new System.Drawing.Size(207, 109);
            // 
            // 
            // 
            this.group_Name.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.group_Name.Style.BackColorGradientAngle = 90;
            this.group_Name.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.group_Name.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.group_Name.Style.BorderBottomWidth = 1;
            this.group_Name.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.group_Name.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.group_Name.Style.BorderLeftWidth = 1;
            this.group_Name.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.group_Name.Style.BorderRightWidth = 1;
            this.group_Name.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.group_Name.Style.BorderTopWidth = 1;
            this.group_Name.Style.CornerDiameter = 4;
            this.group_Name.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.group_Name.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.group_Name.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.group_Name.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.group_Name.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.group_Name.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.group_Name.TabIndex = 191;
            this.group_Name.Text = "气缸";
            // 
            // btn_CylOutPutM
            // 
            this.btn_CylOutPutM.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_CylOutPutM.BackColor = System.Drawing.Color.White;
            this.btn_CylOutPutM.Checked = true;
            this.btn_CylOutPutM.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.btn_CylOutPutM.Location = new System.Drawing.Point(4, 3);
            this.btn_CylOutPutM.Name = "btn_CylOutPutM";
            this.btn_CylOutPutM.Size = new System.Drawing.Size(81, 35);
            this.btn_CylOutPutM.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_CylOutPutM.TabIndex = 214;
            this.btn_CylOutPutM.Text = "气缸动点动作";
            this.btn_CylOutPutM.Click += new System.EventHandler(this.btn_CylOutPutM_Click);
            // 
            // btn_CylOutPutO
            // 
            this.btn_CylOutPutO.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_CylOutPutO.BackColor = System.Drawing.Color.White;
            this.btn_CylOutPutO.Checked = true;
            this.btn_CylOutPutO.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.btn_CylOutPutO.Location = new System.Drawing.Point(4, 44);
            this.btn_CylOutPutO.Name = "btn_CylOutPutO";
            this.btn_CylOutPutO.Size = new System.Drawing.Size(81, 35);
            this.btn_CylOutPutO.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_CylOutPutO.TabIndex = 214;
            this.btn_CylOutPutO.Text = "气缸原点动作";
            this.btn_CylOutPutO.Click += new System.EventHandler(this.btn_CylOutPutO_Click);
            // 
            // lab_原点
            // 
            this.lab_原点.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.lab_原点.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab_原点.ForeColor = System.Drawing.Color.Black;
            this.lab_原点.Location = new System.Drawing.Point(91, 44);
            this.lab_原点.Name = "lab_原点";
            this.lab_原点.Size = new System.Drawing.Size(95, 32);
            this.lab_原点.Symbol = "";
            this.lab_原点.SymbolColor = System.Drawing.Color.Silver;
            this.lab_原点.SymbolSize = 15F;
            this.lab_原点.TabIndex = 212;
            this.lab_原点.Text = "原点";
            // 
            // lab_动点
            // 
            this.lab_动点.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.lab_动点.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab_动点.ForeColor = System.Drawing.Color.Black;
            this.lab_动点.Location = new System.Drawing.Point(91, 6);
            this.lab_动点.Name = "lab_动点";
            this.lab_动点.Size = new System.Drawing.Size(95, 32);
            this.lab_动点.Symbol = "";
            this.lab_动点.SymbolColor = System.Drawing.Color.Silver;
            this.lab_动点.SymbolSize = 15F;
            this.lab_动点.TabIndex = 213;
            this.lab_动点.Text = "动点";
            // 
            // Form_DoublyCylOpe
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(221, 120);
            this.Controls.Add(this.group_Name);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_DoublyCylOpe";
            this.Text = "Form3_剪切2";
            this.group_Name.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private DevComponents.DotNetBar.Controls.GroupPanel group_Name;
        private DevComponents.DotNetBar.ButtonX btn_CylOutPutO;
        private DevComponents.DotNetBar.LabelX lab_原点;
        private DevComponents.DotNetBar.LabelX lab_动点;
        private DevComponents.DotNetBar.ButtonX btn_CylOutPutM;
    }
}