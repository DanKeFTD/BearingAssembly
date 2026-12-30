namespace AttachMachine
{
    partial class Form_GripControl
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
            this.panelTip = new System.Windows.Forms.Panel();
            this.lblTip = new System.Windows.Forms.Label();
            this.panelLeft = new System.Windows.Forms.Panel();
            this.lblLeftHint = new System.Windows.Forms.Label();
            this.gbStatus = new System.Windows.Forms.GroupBox();
            this.lblValErr = new System.Windows.Forms.Label();
            this.lblCapErr = new System.Windows.Forms.Label();
            this.lblValInit = new System.Windows.Forms.Label();
            this.lblCapInit = new System.Windows.Forms.Label();
            this.lblValState = new System.Windows.Forms.Label();
            this.lblCapState = new System.Windows.Forms.Label();
            this.lblValTar = new System.Windows.Forms.Label();
            this.lblCapTar = new System.Windows.Forms.Label();
            this.lblValPos = new System.Windows.Forms.Label();
            this.lblCapPos = new System.Windows.Forms.Label();
            this.lblValName = new System.Windows.Forms.Label();
            this.lblCapName = new System.Windows.Forms.Label();
            this.cobGripSel = new System.Windows.Forms.ComboBox();
            this.lblSel = new System.Windows.Forms.Label();
            this.panelRight = new System.Windows.Forms.Panel();
            this.gbNote = new System.Windows.Forms.GroupBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.gbMove = new System.Windows.Forms.GroupBox();
            this.lblHint = new System.Windows.Forms.Label();
            this.btnQ2 = new DevComponents.DotNetBar.ButtonX();
            this.btnQ1 = new DevComponents.DotNetBar.ButtonX();
            this.btnQ0 = new DevComponents.DotNetBar.ButtonX();
            this.btnMove = new DevComponents.DotNetBar.ButtonX();
            this.numTarget = new System.Windows.Forms.NumericUpDown();
            this.lblTar = new System.Windows.Forms.Label();
            this.gbAct = new System.Windows.Forms.GroupBox();
            this.btnStop = new DevComponents.DotNetBar.ButtonX();
            this.btnHome = new DevComponents.DotNetBar.ButtonX();
            this.btnInit = new DevComponents.DotNetBar.ButtonX();
            this.panelTip.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.gbStatus.SuspendLayout();
            this.panelRight.SuspendLayout();
            this.gbNote.SuspendLayout();
            this.gbMove.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTarget)).BeginInit();
            this.gbAct.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTip
            // 
            this.panelTip.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelTip.BackColor = System.Drawing.Color.White;
            this.panelTip.Controls.Add(this.lblTip);
            this.panelTip.Location = new System.Drawing.Point(0, 0);
            this.panelTip.Name = "panelTip";
            this.panelTip.Size = new System.Drawing.Size(1338, 60);
            this.panelTip.TabIndex = 0;
            // 
            // lblTip
            // 
            this.lblTip.AutoSize = false;
            this.lblTip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(70)))), ((int)(((byte)(70)))));
            this.lblTip.Location = new System.Drawing.Point(14, 8);
            this.lblTip.Name = "lblTip";
            this.lblTip.Size = new System.Drawing.Size(1300, 46);
            this.lblTip.TabIndex = 0;
            this.lblTip.Text = "电爪只走 PDO（G 号地址）：开合位置 0~1000（0 全闭 / 1000 全张），旋转按度；下面的位置 / 状态都是反馈值，只读。\r\n「初始化 / 回原」都会先把托着它的 Z 轴（或上下气缸）抬到安全高度，再写 G0；G0 整站生效，同一支电爪的开合与旋转一起归零。";
            this.lblTip.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelLeft
            // 
            this.panelLeft.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.panelLeft.BackColor = System.Drawing.Color.White;
            this.panelLeft.Controls.Add(this.lblLeftHint);
            this.panelLeft.Controls.Add(this.gbStatus);
            this.panelLeft.Controls.Add(this.cobGripSel);
            this.panelLeft.Controls.Add(this.lblSel);
            this.panelLeft.Location = new System.Drawing.Point(0, 60);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(470, 622);
            this.panelLeft.TabIndex = 1;
            // 
            // lblLeftHint
            // 
            this.lblLeftHint.AutoSize = false;
            this.lblLeftHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.lblLeftHint.Location = new System.Drawing.Point(16, 444);
            this.lblLeftHint.Name = "lblLeftHint";
            this.lblLeftHint.Size = new System.Drawing.Size(434, 160);
            this.lblLeftHint.TabIndex = 3;
            this.lblLeftHint.Text = "站号由程序常量决定，不在这里改；\r\n要改夹持力 / 速度 / 到位容差，请到「电爪参数」页。\r\n\r\n未初始化（G100≠1）或错误码≠0 时，\r\n本页的初始化 / 回原 / 移动都不允许动作。";
            // 
            // gbStatus
            // 
            this.gbStatus.Controls.Add(this.lblValErr);
            this.gbStatus.Controls.Add(this.lblCapErr);
            this.gbStatus.Controls.Add(this.lblValInit);
            this.gbStatus.Controls.Add(this.lblCapInit);
            this.gbStatus.Controls.Add(this.lblValState);
            this.gbStatus.Controls.Add(this.lblCapState);
            this.gbStatus.Controls.Add(this.lblValTar);
            this.gbStatus.Controls.Add(this.lblCapTar);
            this.gbStatus.Controls.Add(this.lblValPos);
            this.gbStatus.Controls.Add(this.lblCapPos);
            this.gbStatus.Controls.Add(this.lblValName);
            this.gbStatus.Controls.Add(this.lblCapName);
            this.gbStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.gbStatus.Location = new System.Drawing.Point(16, 88);
            this.gbStatus.Name = "gbStatus";
            this.gbStatus.Size = new System.Drawing.Size(434, 340);
            this.gbStatus.TabIndex = 2;
            this.gbStatus.TabStop = false;
            this.gbStatus.Text = "状态（只读）";
            // 
            // lblValErr
            // 
            this.lblValErr.AutoSize = true;
            this.lblValErr.Font = new System.Drawing.Font("宋体", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblValErr.ForeColor = System.Drawing.Color.Black;
            this.lblValErr.Location = new System.Drawing.Point(120, 240);
            this.lblValErr.Name = "lblValErr";
            this.lblValErr.Size = new System.Drawing.Size(15, 17);
            this.lblValErr.TabIndex = 11;
            this.lblValErr.Text = "-";
            // 
            // lblCapErr
            // 
            this.lblCapErr.AutoSize = true;
            this.lblCapErr.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblCapErr.Location = new System.Drawing.Point(16, 240);
            this.lblCapErr.Name = "lblCapErr";
            this.lblCapErr.Size = new System.Drawing.Size(53, 12);
            this.lblCapErr.TabIndex = 10;
            this.lblCapErr.Text = "错误码：";
            // 
            // lblValInit
            // 
            this.lblValInit.AutoSize = true;
            this.lblValInit.Font = new System.Drawing.Font("宋体", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblValInit.ForeColor = System.Drawing.Color.Black;
            this.lblValInit.Location = new System.Drawing.Point(120, 200);
            this.lblValInit.Name = "lblValInit";
            this.lblValInit.Size = new System.Drawing.Size(15, 17);
            this.lblValInit.TabIndex = 9;
            this.lblValInit.Text = "-";
            // 
            // lblCapInit
            // 
            this.lblCapInit.AutoSize = true;
            this.lblCapInit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblCapInit.Location = new System.Drawing.Point(16, 200);
            this.lblCapInit.Name = "lblCapInit";
            this.lblCapInit.Size = new System.Drawing.Size(53, 12);
            this.lblCapInit.TabIndex = 8;
            this.lblCapInit.Text = "初始化：";
            // 
            // lblValState
            // 
            this.lblValState.AutoSize = true;
            this.lblValState.Font = new System.Drawing.Font("宋体", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblValState.ForeColor = System.Drawing.Color.Black;
            this.lblValState.Location = new System.Drawing.Point(120, 160);
            this.lblValState.Name = "lblValState";
            this.lblValState.Size = new System.Drawing.Size(15, 17);
            this.lblValState.TabIndex = 7;
            this.lblValState.Text = "-";
            // 
            // lblCapState
            // 
            this.lblCapState.AutoSize = true;
            this.lblCapState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblCapState.Location = new System.Drawing.Point(16, 160);
            this.lblCapState.Name = "lblCapState";
            this.lblCapState.Size = new System.Drawing.Size(65, 12);
            this.lblCapState.TabIndex = 6;
            this.lblCapState.Text = "运行状态：";
            // 
            // lblValTar
            // 
            this.lblValTar.AutoSize = true;
            this.lblValTar.Font = new System.Drawing.Font("宋体", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblValTar.ForeColor = System.Drawing.Color.Black;
            this.lblValTar.Location = new System.Drawing.Point(120, 120);
            this.lblValTar.Name = "lblValTar";
            this.lblValTar.Size = new System.Drawing.Size(15, 17);
            this.lblValTar.TabIndex = 5;
            this.lblValTar.Text = "-";
            // 
            // lblCapTar
            // 
            this.lblCapTar.AutoSize = true;
            this.lblCapTar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblCapTar.Location = new System.Drawing.Point(16, 120);
            this.lblCapTar.Name = "lblCapTar";
            this.lblCapTar.Size = new System.Drawing.Size(65, 12);
            this.lblCapTar.TabIndex = 4;
            this.lblCapTar.Text = "目标位置：";
            // 
            // lblValPos
            // 
            this.lblValPos.AutoSize = true;
            this.lblValPos.Font = new System.Drawing.Font("宋体", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblValPos.ForeColor = System.Drawing.Color.Black;
            this.lblValPos.Location = new System.Drawing.Point(120, 80);
            this.lblValPos.Name = "lblValPos";
            this.lblValPos.Size = new System.Drawing.Size(15, 17);
            this.lblValPos.TabIndex = 3;
            this.lblValPos.Text = "-";
            // 
            // lblCapPos
            // 
            this.lblCapPos.AutoSize = true;
            this.lblCapPos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblCapPos.Location = new System.Drawing.Point(16, 80);
            this.lblCapPos.Name = "lblCapPos";
            this.lblCapPos.Size = new System.Drawing.Size(65, 12);
            this.lblCapPos.TabIndex = 2;
            this.lblCapPos.Text = "当前位置：";
            // 
            // lblValName
            // 
            this.lblValName.AutoSize = true;
            this.lblValName.Font = new System.Drawing.Font("宋体", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblValName.ForeColor = System.Drawing.Color.Black;
            this.lblValName.Location = new System.Drawing.Point(120, 40);
            this.lblValName.Name = "lblValName";
            this.lblValName.Size = new System.Drawing.Size(15, 17);
            this.lblValName.TabIndex = 1;
            this.lblValName.Text = "-";
            // 
            // lblCapName
            // 
            this.lblCapName.AutoSize = true;
            this.lblCapName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblCapName.Location = new System.Drawing.Point(16, 40);
            this.lblCapName.Name = "lblCapName";
            this.lblCapName.Size = new System.Drawing.Size(65, 12);
            this.lblCapName.TabIndex = 0;
            this.lblCapName.Text = "名称 / 类型：";
            // 
            // cobGripSel
            // 
            this.cobGripSel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cobGripSel.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cobGripSel.FormattingEnabled = true;
            this.cobGripSel.Location = new System.Drawing.Point(16, 40);
            this.cobGripSel.Name = "cobGripSel";
            this.cobGripSel.Size = new System.Drawing.Size(434, 22);
            this.cobGripSel.TabIndex = 1;
            this.cobGripSel.SelectedIndexChanged += new System.EventHandler(this.cobGripSel_SelectedIndexChanged);
            // 
            // lblSel
            // 
            this.lblSel.AutoSize = true;
            this.lblSel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblSel.Location = new System.Drawing.Point(16, 16);
            this.lblSel.Name = "lblSel";
            this.lblSel.Size = new System.Drawing.Size(65, 12);
            this.lblSel.TabIndex = 0;
            this.lblSel.Text = "电爪选择：";
            // 
            // panelRight
            // 
            this.panelRight.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelRight.BackColor = System.Drawing.Color.White;
            this.panelRight.Controls.Add(this.gbNote);
            this.panelRight.Controls.Add(this.gbMove);
            this.panelRight.Controls.Add(this.gbAct);
            this.panelRight.Location = new System.Drawing.Point(470, 60);
            this.panelRight.Name = "panelRight";
            this.panelRight.Size = new System.Drawing.Size(868, 622);
            this.panelRight.TabIndex = 2;
            // 
            // gbNote
            // 
            this.gbNote.Controls.Add(this.lblNote);
            this.gbNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.gbNote.Location = new System.Drawing.Point(12, 384);
            this.gbNote.Name = "gbNote";
            this.gbNote.Size = new System.Drawing.Size(840, 226);
            this.gbNote.TabIndex = 2;
            this.gbNote.TabStop = false;
            this.gbNote.Text = "操作说明";
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = false;
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblNote.Location = new System.Drawing.Point(16, 28);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(800, 180);
            this.lblNote.TabIndex = 0;
            this.lblNote.Text = "1、选一支电爪，左边显示它的名称、当前 / 目标位置、运行状态、初始化状态和错误码（每秒刷新）。\r\n2、点「初始化」：先自动抬 Z（或上下气缸）到安全高度，再让它自己走一趟参考位找零；「回原」是重走参考位，前提是已经初始化过。\r\n3、「停止」：开合把当前位写回 G2，旋转写 G9=1。\r\n4、快捷位置 0 / 500 / 1000（旋转为 0° / 90° / 180°）只填数字，还要点「移动到该位置」才动作。\r\n5、初始化过程中整页会锁住，等它跑完再看结果。";
            // 
            // gbMove
            // 
            this.gbMove.Controls.Add(this.lblHint);
            this.gbMove.Controls.Add(this.btnQ2);
            this.gbMove.Controls.Add(this.btnQ1);
            this.gbMove.Controls.Add(this.btnQ0);
            this.gbMove.Controls.Add(this.btnMove);
            this.gbMove.Controls.Add(this.numTarget);
            this.gbMove.Controls.Add(this.lblTar);
            this.gbMove.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.gbMove.Location = new System.Drawing.Point(12, 134);
            this.gbMove.Name = "gbMove";
            this.gbMove.Size = new System.Drawing.Size(840, 236);
            this.gbMove.TabIndex = 1;
            this.gbMove.TabStop = false;
            this.gbMove.Text = "绝对位置移动";
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(130)))), ((int)(((byte)(130)))));
            this.lblHint.Location = new System.Drawing.Point(16, 168);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(527, 12);
            this.lblHint.TabIndex = 6;
            this.lblHint.Text = "开合：0 全闭 / 1000 全张；旋转：单位度（可负值）。未初始化或错误码≠0 时不允许动作。";
            // 
            // btnQ2
            // 
            this.btnQ2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnQ2.Location = new System.Drawing.Point(368, 102);
            this.btnQ2.Name = "btnQ2";
            this.btnQ2.Size = new System.Drawing.Size(164, 46);
            this.btnQ2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btnQ2.TabIndex = 5;
            this.btnQ2.Text = "全张 1000";
            this.btnQ2.Click += new System.EventHandler(this.btnQ_Click);
            // 
            // btnQ1
            // 
            this.btnQ1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnQ1.Location = new System.Drawing.Point(192, 102);
            this.btnQ1.Name = "btnQ1";
            this.btnQ1.Size = new System.Drawing.Size(164, 46);
            this.btnQ1.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btnQ1.TabIndex = 4;
            this.btnQ1.Text = "半开 500";
            this.btnQ1.Click += new System.EventHandler(this.btnQ_Click);
            // 
            // btnQ0
            // 
            this.btnQ0.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnQ0.Location = new System.Drawing.Point(16, 102);
            this.btnQ0.Name = "btnQ0";
            this.btnQ0.Size = new System.Drawing.Size(164, 46);
            this.btnQ0.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btnQ0.TabIndex = 3;
            this.btnQ0.Text = "全闭 0";
            this.btnQ0.Click += new System.EventHandler(this.btnQ_Click);
            // 
            // btnMove
            // 
            this.btnMove.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnMove.Location = new System.Drawing.Point(258, 36);
            this.btnMove.Name = "btnMove";
            this.btnMove.Size = new System.Drawing.Size(170, 44);
            this.btnMove.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btnMove.TabIndex = 2;
            this.btnMove.Text = "移动到该位置";
            this.btnMove.Click += new System.EventHandler(this.btnMove_Click);
            // 
            // numTarget
            // 
            this.numTarget.DecimalPlaces = 1;
            this.numTarget.Font = new System.Drawing.Font("宋体", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.numTarget.Location = new System.Drawing.Point(96, 42);
            this.numTarget.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numTarget.Name = "numTarget";
            this.numTarget.Size = new System.Drawing.Size(140, 24);
            this.numTarget.TabIndex = 1;
            this.numTarget.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblTar
            // 
            this.lblTar.AutoSize = true;
            this.lblTar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(90)))), ((int)(((byte)(90)))));
            this.lblTar.Location = new System.Drawing.Point(16, 46);
            this.lblTar.Name = "lblTar";
            this.lblTar.Size = new System.Drawing.Size(65, 12);
            this.lblTar.TabIndex = 0;
            this.lblTar.Text = "目标位置：";
            // 
            // gbAct
            // 
            this.gbAct.Controls.Add(this.btnStop);
            this.gbAct.Controls.Add(this.btnHome);
            this.gbAct.Controls.Add(this.btnInit);
            this.gbAct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.gbAct.Location = new System.Drawing.Point(12, 10);
            this.gbAct.Name = "gbAct";
            this.gbAct.Size = new System.Drawing.Size(840, 112);
            this.gbAct.TabIndex = 0;
            this.gbAct.TabStop = false;
            this.gbAct.Text = "初始化 / 回原（先抬 Z 再写 G0）";
            // 
            // btnStop
            // 
            this.btnStop.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnStop.Location = new System.Drawing.Point(376, 36);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(120, 46);
            this.btnStop.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btnStop.TabIndex = 2;
            this.btnStop.Text = "停止";
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnHome
            // 
            this.btnHome.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnHome.Location = new System.Drawing.Point(200, 36);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(160, 46);
            this.btnHome.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btnHome.TabIndex = 1;
            this.btnHome.Text = "回原";
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // btnInit
            // 
            this.btnInit.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnInit.Location = new System.Drawing.Point(16, 36);
            this.btnInit.Name = "btnInit";
            this.btnInit.Size = new System.Drawing.Size(170, 46);
            this.btnInit.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btnInit.TabIndex = 0;
            this.btnInit.Text = "初始化";
            this.btnInit.Click += new System.EventHandler(this.btnInit_Click);
            // 
            // Form_GripControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1338, 682);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelTip);
            this.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Name = "Form_GripControl";
            this.Text = "电爪控制";
            this.panelTip.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            this.panelLeft.PerformLayout();
            this.gbStatus.ResumeLayout(false);
            this.gbStatus.PerformLayout();
            this.panelRight.ResumeLayout(false);
            this.gbNote.ResumeLayout(false);
            this.gbMove.ResumeLayout(false);
            this.gbMove.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTarget)).EndInit();
            this.gbAct.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panelTip;
        private System.Windows.Forms.Label lblTip;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Label lblSel;
        private System.Windows.Forms.ComboBox cobGripSel;
        private System.Windows.Forms.GroupBox gbStatus;
        private System.Windows.Forms.Label lblCapName;
        private System.Windows.Forms.Label lblValName;
        private System.Windows.Forms.Label lblCapPos;
        private System.Windows.Forms.Label lblValPos;
        private System.Windows.Forms.Label lblCapTar;
        private System.Windows.Forms.Label lblValTar;
        private System.Windows.Forms.Label lblCapState;
        private System.Windows.Forms.Label lblValState;
        private System.Windows.Forms.Label lblCapInit;
        private System.Windows.Forms.Label lblValInit;
        private System.Windows.Forms.Label lblCapErr;
        private System.Windows.Forms.Label lblValErr;
        private System.Windows.Forms.Label lblLeftHint;
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.GroupBox gbAct;
        private DevComponents.DotNetBar.ButtonX btnInit;
        private DevComponents.DotNetBar.ButtonX btnHome;
        private DevComponents.DotNetBar.ButtonX btnStop;
        private System.Windows.Forms.GroupBox gbMove;
        private System.Windows.Forms.Label lblTar;
        private System.Windows.Forms.NumericUpDown numTarget;
        private DevComponents.DotNetBar.ButtonX btnMove;
        private DevComponents.DotNetBar.ButtonX btnQ0;
        private DevComponents.DotNetBar.ButtonX btnQ1;
        private DevComponents.DotNetBar.ButtonX btnQ2;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.GroupBox gbNote;
        private System.Windows.Forms.Label lblNote;
    }
}
