namespace AttachMachine
{
    partial class UserLoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserLoginForm));
            this.NewUserBT = new DevComponents.DotNetBar.ButtonX();
            this.labelX3 = new DevComponents.DotNetBar.LabelX();
            this.NewPassWordTB = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.UserLeveLB = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.Operlater = new DevComponents.Editors.ComboItem();
            this.EquipEnginner = new DevComponents.Editors.ComboItem();
            this.Maneger = new DevComponents.Editors.ComboItem();
            this.labelX1 = new DevComponents.DotNetBar.LabelX();
            this.labelX2 = new DevComponents.DotNetBar.LabelX();
            this.PassWordTB = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.UserLoginButton = new DevComponents.DotNetBar.ButtonX();
            this.ExitLoginBtn = new DevComponents.DotNetBar.ButtonX();
            this.btn_Set = new DevComponents.DotNetBar.ButtonX();
            this.ProcessEnginner = new DevComponents.Editors.ComboItem();
            this.SuspendLayout();
            // 
            // NewUserBT
            // 
            this.NewUserBT.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.NewUserBT.BackColor = System.Drawing.Color.Silver;
            this.NewUserBT.Checked = true;
            this.NewUserBT.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.NewUserBT.Location = new System.Drawing.Point(68, 141);
            this.NewUserBT.Name = "NewUserBT";
            this.NewUserBT.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(8);
            this.NewUserBT.Size = new System.Drawing.Size(60, 40);
            this.NewUserBT.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.NewUserBT.Symbol = "";
            this.NewUserBT.TabIndex = 15;
            this.NewUserBT.Text = "注册";
            this.NewUserBT.Click += new System.EventHandler(this.NewUserBT_Click);
            // 
            // labelX3
            // 
            this.labelX3.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX3.ForeColor = System.Drawing.Color.Black;
            this.labelX3.Location = new System.Drawing.Point(3, 93);
            this.labelX3.Name = "labelX3";
            this.labelX3.Size = new System.Drawing.Size(88, 30);
            this.labelX3.Symbol = "";
            this.labelX3.SymbolSize = 16F;
            this.labelX3.TabIndex = 13;
            this.labelX3.Text = "新密：";
            this.labelX3.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // NewPassWordTB
            // 
            this.NewPassWordTB.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.NewPassWordTB.Border.Class = "TextBoxBorder";
            this.NewPassWordTB.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.NewPassWordTB.DisabledBackColor = System.Drawing.Color.White;
            this.NewPassWordTB.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.NewPassWordTB.ForeColor = System.Drawing.Color.Black;
            this.NewPassWordTB.Location = new System.Drawing.Point(93, 93);
            this.NewPassWordTB.Name = "NewPassWordTB";
            this.NewPassWordTB.PasswordChar = '#';
            this.NewPassWordTB.PreventEnterBeep = true;
            this.NewPassWordTB.Size = new System.Drawing.Size(186, 30);
            this.NewPassWordTB.TabIndex = 14;
            // 
            // UserLeveLB
            // 
            this.UserLeveLB.AutoItemHeight = false;
            this.UserLeveLB.DisplayMember = "Text";
            this.UserLeveLB.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.UserLeveLB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.UserLeveLB.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.UserLeveLB.ForeColor = System.Drawing.Color.Black;
            this.UserLeveLB.FormattingEnabled = true;
            this.UserLeveLB.ItemHeight = 24;
            this.UserLeveLB.Items.AddRange(new object[] {
            this.Operlater,
            this.ProcessEnginner,
            this.EquipEnginner,
            this.Maneger});
            this.UserLeveLB.Location = new System.Drawing.Point(93, 7);
            this.UserLeveLB.Name = "UserLeveLB";
            this.UserLeveLB.Size = new System.Drawing.Size(186, 30);
            this.UserLeveLB.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.UserLeveLB.TabIndex = 12;
            // 
            // Operlater
            // 
            this.Operlater.FontSize = 20F;
            this.Operlater.Text = "操作员";
            // 
            // EquipEnginner
            // 
            this.EquipEnginner.FontSize = 20F;
            this.EquipEnginner.Text = "设备工程师";
            // 
            // Maneger
            // 
            this.Maneger.FontSize = 20F;
            this.Maneger.Text = "管理员";
            // 
            // labelX1
            // 
            this.labelX1.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX1.ForeColor = System.Drawing.Color.Black;
            this.labelX1.Location = new System.Drawing.Point(3, 7);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(88, 30);
            this.labelX1.Symbol = "";
            this.labelX1.SymbolSize = 16F;
            this.labelX1.TabIndex = 7;
            this.labelX1.Text = "用户：";
            this.labelX1.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX2
            // 
            this.labelX2.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX2.ForeColor = System.Drawing.Color.Black;
            this.labelX2.Location = new System.Drawing.Point(3, 49);
            this.labelX2.Name = "labelX2";
            this.labelX2.Size = new System.Drawing.Size(88, 30);
            this.labelX2.Symbol = "";
            this.labelX2.SymbolSize = 16F;
            this.labelX2.TabIndex = 8;
            this.labelX2.Text = "密码：";
            this.labelX2.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // PassWordTB
            // 
            this.PassWordTB.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.PassWordTB.Border.Class = "TextBoxBorder";
            this.PassWordTB.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.PassWordTB.DisabledBackColor = System.Drawing.Color.White;
            this.PassWordTB.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.PassWordTB.ForeColor = System.Drawing.Color.Black;
            this.PassWordTB.Location = new System.Drawing.Point(93, 49);
            this.PassWordTB.Name = "PassWordTB";
            this.PassWordTB.PasswordChar = '#';
            this.PassWordTB.PreventEnterBeep = true;
            this.PassWordTB.Size = new System.Drawing.Size(186, 30);
            this.PassWordTB.TabIndex = 11;
            // 
            // UserLoginButton
            // 
            this.UserLoginButton.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.UserLoginButton.BackColor = System.Drawing.Color.Silver;
            this.UserLoginButton.Checked = true;
            this.UserLoginButton.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.UserLoginButton.Location = new System.Drawing.Point(3, 141);
            this.UserLoginButton.Name = "UserLoginButton";
            this.UserLoginButton.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(8);
            this.UserLoginButton.Size = new System.Drawing.Size(60, 40);
            this.UserLoginButton.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.UserLoginButton.Symbol = "";
            this.UserLoginButton.TabIndex = 9;
            this.UserLoginButton.Text = "登陆";
            this.UserLoginButton.Click += new System.EventHandler(this.UserLoginButton_Click);
            // 
            // ExitLoginBtn
            // 
            this.ExitLoginBtn.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.ExitLoginBtn.BackColor = System.Drawing.Color.Silver;
            this.ExitLoginBtn.Checked = true;
            this.ExitLoginBtn.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.ExitLoginBtn.Location = new System.Drawing.Point(133, 141);
            this.ExitLoginBtn.Name = "ExitLoginBtn";
            this.ExitLoginBtn.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(8);
            this.ExitLoginBtn.Size = new System.Drawing.Size(60, 40);
            this.ExitLoginBtn.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.ExitLoginBtn.Symbol = "";
            this.ExitLoginBtn.TabIndex = 16;
            this.ExitLoginBtn.Text = "退出";
            this.ExitLoginBtn.Click += new System.EventHandler(this.ExitLoginBtn_Click);
            // 
            // btn_Set
            // 
            this.btn_Set.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_Set.BackColor = System.Drawing.Color.Silver;
            this.btn_Set.Checked = true;
            this.btn_Set.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.btn_Set.Location = new System.Drawing.Point(198, 141);
            this.btn_Set.Name = "btn_Set";
            this.btn_Set.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(8);
            this.btn_Set.Size = new System.Drawing.Size(81, 40);
            this.btn_Set.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_Set.Symbol = "";
            this.btn_Set.TabIndex = 10;
            this.btn_Set.Text = "设置";
            this.btn_Set.Click += new System.EventHandler(this.btn_Set_Click);
            // 
            // ProcessEnginner
            // 
            this.ProcessEnginner.Text = "工艺工程师";
            // 
            // UserLoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(291, 185);
            this.Controls.Add(this.ExitLoginBtn);
            this.Controls.Add(this.NewUserBT);
            this.Controls.Add(this.labelX3);
            this.Controls.Add(this.NewPassWordTB);
            this.Controls.Add(this.UserLeveLB);
            this.Controls.Add(this.labelX1);
            this.Controls.Add(this.labelX2);
            this.Controls.Add(this.btn_Set);
            this.Controls.Add(this.PassWordTB);
            this.Controls.Add(this.UserLoginButton);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UserLoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.UserLoginForm_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private DevComponents.DotNetBar.ButtonX NewUserBT;
        private DevComponents.DotNetBar.LabelX labelX3;
        private DevComponents.DotNetBar.Controls.TextBoxX NewPassWordTB;
        private DevComponents.DotNetBar.Controls.ComboBoxEx UserLeveLB;
        private DevComponents.Editors.ComboItem Operlater;
        private DevComponents.Editors.ComboItem EquipEnginner;
        private DevComponents.Editors.ComboItem Maneger;
        private DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.DotNetBar.LabelX labelX2;
        private DevComponents.DotNetBar.Controls.TextBoxX PassWordTB;
        private DevComponents.DotNetBar.ButtonX UserLoginButton;
        private DevComponents.DotNetBar.ButtonX ExitLoginBtn;
        private DevComponents.DotNetBar.ButtonX btn_Set;
        private DevComponents.Editors.ComboItem ProcessEnginner;
    }
}