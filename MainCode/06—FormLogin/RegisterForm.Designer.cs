namespace AttachMachine
{
    partial class RegisterForm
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
            this.labelX2 = new DevComponents.DotNetBar.LabelX();
            this.StartTimeTB = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.labelX1 = new DevComponents.DotNetBar.LabelX();
            this.LeaveTimeTB = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.labelX3 = new DevComponents.DotNetBar.LabelX();
            this.AllowTimeTB = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.labelX4 = new DevComponents.DotNetBar.LabelX();
            this.MachineSerialNoTB = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.KeyTB = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.RegisterBT = new DevComponents.DotNetBar.ButtonX();
            this.DayLB = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.Key14 = new DevComponents.Editors.ComboItem();
            this.Key30 = new DevComponents.Editors.ComboItem();
            this.Key60 = new DevComponents.Editors.ComboItem();
            this.Key90 = new DevComponents.Editors.ComboItem();
            this.Key180 = new DevComponents.Editors.ComboItem();
            this.KeyEver = new DevComponents.Editors.ComboItem();
            this.UnLock = new DevComponents.Editors.ComboItem();
            this.labelX5 = new DevComponents.DotNetBar.LabelX();
            this.labelX6 = new DevComponents.DotNetBar.LabelX();
            this.cbUser = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.dInUserDay = new DevComponents.Editors.DoubleInput();
            ((System.ComponentModel.ISupportInitialize)(this.dInUserDay)).BeginInit();
            this.SuspendLayout();
            // 
            // labelX2
            // 
            this.labelX2.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX2.Location = new System.Drawing.Point(12, 12);
            this.labelX2.Name = "labelX2";
            this.labelX2.Size = new System.Drawing.Size(88, 30);
            this.labelX2.SymbolSize = 16F;
            this.labelX2.TabIndex = 12;
            this.labelX2.Text = "注册日期：";
            this.labelX2.TextAlignment = System.Drawing.StringAlignment.Far;
            this.labelX2.Visible = false;
            // 
            // StartTimeTB
            // 
            this.StartTimeTB.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.StartTimeTB.Border.Class = "TextBoxBorder";
            this.StartTimeTB.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.StartTimeTB.DisabledBackColor = System.Drawing.Color.White;
            this.StartTimeTB.Enabled = false;
            this.StartTimeTB.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.StartTimeTB.ForeColor = System.Drawing.Color.Black;
            this.StartTimeTB.Location = new System.Drawing.Point(102, 12);
            this.StartTimeTB.Name = "StartTimeTB";
            this.StartTimeTB.PreventEnterBeep = true;
            this.StartTimeTB.Size = new System.Drawing.Size(166, 30);
            this.StartTimeTB.TabIndex = 13;
            this.StartTimeTB.Visible = false;
            // 
            // labelX1
            // 
            this.labelX1.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX1.Location = new System.Drawing.Point(11, 103);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(88, 30);
            this.labelX1.SymbolSize = 16F;
            this.labelX1.TabIndex = 14;
            this.labelX1.Text = "剩余天数：";
            this.labelX1.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // LeaveTimeTB
            // 
            this.LeaveTimeTB.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.LeaveTimeTB.Border.Class = "TextBoxBorder";
            this.LeaveTimeTB.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.LeaveTimeTB.DisabledBackColor = System.Drawing.Color.White;
            this.LeaveTimeTB.Enabled = false;
            this.LeaveTimeTB.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.LeaveTimeTB.ForeColor = System.Drawing.Color.Black;
            this.LeaveTimeTB.Location = new System.Drawing.Point(101, 104);
            this.LeaveTimeTB.Name = "LeaveTimeTB";
            this.LeaveTimeTB.PreventEnterBeep = true;
            this.LeaveTimeTB.Size = new System.Drawing.Size(148, 30);
            this.LeaveTimeTB.TabIndex = 15;
            // 
            // labelX3
            // 
            this.labelX3.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX3.Location = new System.Drawing.Point(12, 57);
            this.labelX3.Name = "labelX3";
            this.labelX3.Size = new System.Drawing.Size(88, 30);
            this.labelX3.SymbolSize = 16F;
            this.labelX3.TabIndex = 16;
            this.labelX3.Text = "允许期限：";
            this.labelX3.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // AllowTimeTB
            // 
            this.AllowTimeTB.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.AllowTimeTB.Border.Class = "TextBoxBorder";
            this.AllowTimeTB.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.AllowTimeTB.DisabledBackColor = System.Drawing.Color.White;
            this.AllowTimeTB.Enabled = false;
            this.AllowTimeTB.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.AllowTimeTB.ForeColor = System.Drawing.Color.Black;
            this.AllowTimeTB.Location = new System.Drawing.Point(101, 57);
            this.AllowTimeTB.Name = "AllowTimeTB";
            this.AllowTimeTB.PreventEnterBeep = true;
            this.AllowTimeTB.Size = new System.Drawing.Size(166, 30);
            this.AllowTimeTB.TabIndex = 17;
            // 
            // labelX4
            // 
            this.labelX4.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX4.Location = new System.Drawing.Point(12, 153);
            this.labelX4.Name = "labelX4";
            this.labelX4.Size = new System.Drawing.Size(88, 30);
            this.labelX4.SymbolSize = 16F;
            this.labelX4.TabIndex = 18;
            this.labelX4.Text = "机器编号：";
            this.labelX4.TextAlignment = System.Drawing.StringAlignment.Far;
            this.labelX4.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.OnMouseDoubleClick);
            // 
            // MachineSerialNoTB
            // 
            this.MachineSerialNoTB.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.MachineSerialNoTB.Border.Class = "TextBoxBorder";
            this.MachineSerialNoTB.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.MachineSerialNoTB.DisabledBackColor = System.Drawing.Color.White;
            this.MachineSerialNoTB.Enabled = false;
            this.MachineSerialNoTB.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.MachineSerialNoTB.ForeColor = System.Drawing.Color.Black;
            this.MachineSerialNoTB.Location = new System.Drawing.Point(102, 153);
            this.MachineSerialNoTB.Name = "MachineSerialNoTB";
            this.MachineSerialNoTB.PreventEnterBeep = true;
            this.MachineSerialNoTB.Size = new System.Drawing.Size(147, 30);
            this.MachineSerialNoTB.TabIndex = 19;
            // 
            // KeyTB
            // 
            this.KeyTB.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.KeyTB.Border.Class = "TextBoxBorder";
            this.KeyTB.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.KeyTB.DisabledBackColor = System.Drawing.Color.White;
            this.KeyTB.Font = new System.Drawing.Font("宋体", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.KeyTB.ForeColor = System.Drawing.Color.Black;
            this.KeyTB.Location = new System.Drawing.Point(101, 239);
            this.KeyTB.Name = "KeyTB";
            this.KeyTB.PreventEnterBeep = true;
            this.KeyTB.Size = new System.Drawing.Size(148, 30);
            this.KeyTB.TabIndex = 21;
            // 
            // RegisterBT
            // 
            this.RegisterBT.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.RegisterBT.BackColor = System.Drawing.Color.Silver;
            this.RegisterBT.Checked = true;
            this.RegisterBT.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.RegisterBT.Location = new System.Drawing.Point(208, 285);
            this.RegisterBT.Name = "RegisterBT";
            this.RegisterBT.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(8);
            this.RegisterBT.Size = new System.Drawing.Size(60, 40);
            this.RegisterBT.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.RegisterBT.Symbol = "";
            this.RegisterBT.TabIndex = 22;
            this.RegisterBT.Text = "注册";
            this.RegisterBT.Click += new System.EventHandler(this.RegisterBT_Click);
            // 
            // DayLB
            // 
            this.DayLB.AutoItemHeight = false;
            this.DayLB.DisplayMember = "Text";
            this.DayLB.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.DayLB.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.DayLB.ForeColor = System.Drawing.Color.Black;
            this.DayLB.FormattingEnabled = true;
            this.DayLB.ItemHeight = 24;
            this.DayLB.Items.AddRange(new object[] {
            this.Key14,
            this.Key30,
            this.Key60,
            this.Key90,
            this.Key180,
            this.KeyEver,
            this.UnLock});
            this.DayLB.Location = new System.Drawing.Point(101, 198);
            this.DayLB.Name = "DayLB";
            this.DayLB.Size = new System.Drawing.Size(148, 30);
            this.DayLB.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.DayLB.TabIndex = 23;
            // 
            // Key14
            // 
            this.Key14.Text = "14天";
            // 
            // Key30
            // 
            this.Key30.Text = "30天";
            // 
            // Key60
            // 
            this.Key60.Text = "60天";
            // 
            // Key90
            // 
            this.Key90.Text = "90天";
            // 
            // Key180
            // 
            this.Key180.Text = "180天";
            // 
            // KeyEver
            // 
            this.KeyEver.Text = "永久";
            // 
            // UnLock
            // 
            this.UnLock.Text = "解锁";
            // 
            // labelX5
            // 
            this.labelX5.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX5.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX5.Location = new System.Drawing.Point(12, 198);
            this.labelX5.Name = "labelX5";
            this.labelX5.Size = new System.Drawing.Size(88, 30);
            this.labelX5.SymbolSize = 16F;
            this.labelX5.TabIndex = 18;
            this.labelX5.Text = "注册时长：";
            this.labelX5.TextAlignment = System.Drawing.StringAlignment.Far;
            this.labelX5.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.OnMouseDoubleClick);
            // 
            // labelX6
            // 
            this.labelX6.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX6.Location = new System.Drawing.Point(11, 240);
            this.labelX6.Name = "labelX6";
            this.labelX6.Size = new System.Drawing.Size(88, 30);
            this.labelX6.SymbolSize = 16F;
            this.labelX6.TabIndex = 18;
            this.labelX6.Text = "注册码：";
            this.labelX6.TextAlignment = System.Drawing.StringAlignment.Far;
            this.labelX6.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.OnMouseDoubleClick);
            // 
            // cbUser
            // 
            // 
            // 
            // 
            this.cbUser.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.cbUser.Location = new System.Drawing.Point(20, 283);
            this.cbUser.Name = "cbUser";
            this.cbUser.Size = new System.Drawing.Size(88, 23);
            this.cbUser.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbUser.TabIndex = 24;
            this.cbUser.Text = "自定义天数";
            this.cbUser.CheckedChanged += new System.EventHandler(this.cbUser_CheckedChanged);
            // 
            // dInUserDay
            // 
            // 
            // 
            // 
            this.dInUserDay.BackgroundStyle.Class = "DateTimeInputBackground";
            this.dInUserDay.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.dInUserDay.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.dInUserDay.DisplayFormat = "0";
            this.dInUserDay.Increment = 1D;
            this.dInUserDay.Location = new System.Drawing.Point(108, 285);
            this.dInUserDay.MinValue = 1D;
            this.dInUserDay.Name = "dInUserDay";
            this.dInUserDay.ShowUpDown = true;
            this.dInUserDay.Size = new System.Drawing.Size(71, 21);
            this.dInUserDay.TabIndex = 25;
            this.dInUserDay.Value = 1D;
            // 
            // RegisterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 336);
            this.Controls.Add(this.dInUserDay);
            this.Controls.Add(this.cbUser);
            this.Controls.Add(this.DayLB);
            this.Controls.Add(this.RegisterBT);
            this.Controls.Add(this.KeyTB);
            this.Controls.Add(this.labelX6);
            this.Controls.Add(this.labelX5);
            this.Controls.Add(this.labelX4);
            this.Controls.Add(this.MachineSerialNoTB);
            this.Controls.Add(this.labelX3);
            this.Controls.Add(this.AllowTimeTB);
            this.Controls.Add(this.labelX1);
            this.Controls.Add(this.LeaveTimeTB);
            this.Controls.Add(this.labelX2);
            this.Controls.Add(this.StartTimeTB);
            this.Name = "RegisterForm";
            this.Text = "注册信息";
            this.Load += new System.EventHandler(this.OnLoad);
            ((System.ComponentModel.ISupportInitialize)(this.dInUserDay)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevComponents.DotNetBar.LabelX labelX2;
        private DevComponents.DotNetBar.Controls.TextBoxX StartTimeTB;
        private DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.DotNetBar.Controls.TextBoxX LeaveTimeTB;
        private DevComponents.DotNetBar.LabelX labelX3;
        private DevComponents.DotNetBar.Controls.TextBoxX AllowTimeTB;
        private DevComponents.DotNetBar.Controls.TextBoxX MachineSerialNoTB;
        private DevComponents.DotNetBar.Controls.TextBoxX KeyTB;
        private DevComponents.DotNetBar.LabelX labelX4;
        private DevComponents.DotNetBar.ButtonX RegisterBT;
        private DevComponents.DotNetBar.Controls.ComboBoxEx DayLB;
        private DevComponents.Editors.ComboItem Key30;
        private DevComponents.Editors.ComboItem Key60;
        private DevComponents.Editors.ComboItem Key90;
        private DevComponents.Editors.ComboItem Key14;
        private DevComponents.Editors.ComboItem Key180;
        private DevComponents.Editors.ComboItem KeyEver;
        private DevComponents.Editors.ComboItem UnLock;
        private DevComponents.DotNetBar.LabelX labelX5;
        private DevComponents.DotNetBar.LabelX labelX6;
        private DevComponents.DotNetBar.Controls.CheckBoxX cbUser;
        private DevComponents.Editors.DoubleInput dInUserDay;
    }
}
