
namespace AttachMachine
{
    partial class Form_PickPutTeachPara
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.groupBoxDown = new System.Windows.Forms.GroupBox();
            this.btn_上方获取结果 = new DevComponents.DotNetBar.ButtonX();
            this.btn_上相机拍照 = new DevComponents.DotNetBar.ButtonX();
            this.btn_NoneImage2 = new DevComponents.DotNetBar.ButtonX();
            this.hWindow_Up = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.BtUpadateNewPos = new System.Windows.Forms.Button();
            this.BtUpImageR = new System.Windows.Forms.Button();
            this.Bt_Move = new System.Windows.Forms.Button();
            this.group_Down = new System.Windows.Forms.GroupBox();
            this.Bt_DownPhotoMove = new System.Windows.Forms.Button();
            this.bt_DownZMovePhotoPos = new System.Windows.Forms.Button();
            this.BtUpDonwImageR = new System.Windows.Forms.Button();
            this.BtUpTipPhotoR = new System.Windows.Forms.Button();
            this.bt_TipDownZMoveZeroPos = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.bt_ZMovePhotoPos = new System.Windows.Forms.Button();
            this.bt_ZMoveZeroPos = new System.Windows.Forms.Button();
            this.groupMove = new System.Windows.Forms.GroupBox();
            this.Int_PhotoNum = new DevComponents.Editors.IntegerInput();
            this.label8 = new System.Windows.Forms.Label();
            this.Bt_MoveTarget = new System.Windows.Forms.Button();
            this.ButtonUpDateStdXY = new System.Windows.Forms.Button();
            this.BtMoveToTargetPos = new System.Windows.Forms.Button();
            this.Bt_GetTargetPos = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.SelectTeachStation = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.dgv_TeachPoint = new DevComponents.DotNetBar.Controls.DataGridViewX();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewDoubleInputColumn1 = new DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn();
            this.Column1 = new DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn();
            this.Column2 = new DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn();
            this.Column3 = new DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn();
            this.Column4 = new DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn();
            this.Column5 = new DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn();
            this.Column6 = new DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn();
            this.Column7 = new DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn();
            this.Column9 = new DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btn_SavePara = new DevComponents.DotNetBar.ButtonX();
            this.label_RightPutXY = new DevComponents.DotNetBar.LabelX();
            this.label_PutXY = new DevComponents.DotNetBar.LabelX();
            this.label_DownImageXY = new DevComponents.DotNetBar.LabelX();
            this.label_UPImageXY = new DevComponents.DotNetBar.LabelX();
            this.label_DownphotoPos = new DevComponents.DotNetBar.LabelX();
            this.label_UPphotoPos = new DevComponents.DotNetBar.LabelX();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btn_下方获取结果 = new DevComponents.DotNetBar.ButtonX();
            this.btn_下相机拍照 = new DevComponents.DotNetBar.ButtonX();
            this.btn_NoneIDownmage2 = new DevComponents.DotNetBar.ButtonX();
            this.hWindow_Down = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.groupBoxDown.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.group_Down.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupMove.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Int_PhotoNum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_TeachPoint)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 400;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // groupBoxDown
            // 
            this.groupBoxDown.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupBoxDown.BackColor = System.Drawing.Color.LightGray;
            this.groupBoxDown.Controls.Add(this.btn_上方获取结果);
            this.groupBoxDown.Controls.Add(this.btn_上相机拍照);
            this.groupBoxDown.Controls.Add(this.btn_NoneImage2);
            this.groupBoxDown.Controls.Add(this.hWindow_Up);
            this.groupBoxDown.Location = new System.Drawing.Point(1, 12);
            this.groupBoxDown.Name = "groupBoxDown";
            this.groupBoxDown.Size = new System.Drawing.Size(448, 337);
            this.groupBoxDown.TabIndex = 209;
            this.groupBoxDown.TabStop = false;
            this.groupBoxDown.Text = "上相机";
            // 
            // btn_上方获取结果
            // 
            this.btn_上方获取结果.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_上方获取结果.BackColor = System.Drawing.SystemColors.Control;
            this.btn_上方获取结果.Checked = true;
            this.btn_上方获取结果.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_上方获取结果.FocusCuesEnabled = false;
            this.btn_上方获取结果.Location = new System.Drawing.Point(367, 282);
            this.btn_上方获取结果.Name = "btn_上方获取结果";
            this.btn_上方获取结果.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_上方获取结果.Size = new System.Drawing.Size(75, 48);
            this.btn_上方获取结果.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_上方获取结果.SubItemsExpandWidth = 0;
            this.btn_上方获取结果.Symbol = "";
            this.btn_上方获取结果.SymbolSize = 12F;
            this.btn_上方获取结果.TabIndex = 201;
            this.btn_上方获取结果.Text = "测试";
            this.btn_上方获取结果.Tooltip = "测试";
            this.btn_上方获取结果.Click += new System.EventHandler(this.btn_上方获取结果_Click);
            // 
            // btn_上相机拍照
            // 
            this.btn_上相机拍照.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_上相机拍照.BackColor = System.Drawing.Color.Silver;
            this.btn_上相机拍照.Checked = true;
            this.btn_上相机拍照.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.btn_上相机拍照.FocusCuesEnabled = false;
            this.btn_上相机拍照.Location = new System.Drawing.Point(367, 64);
            this.btn_上相机拍照.Name = "btn_上相机拍照";
            this.btn_上相机拍照.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_上相机拍照.Size = new System.Drawing.Size(71, 37);
            this.btn_上相机拍照.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_上相机拍照.SubItemsExpandWidth = 0;
            this.btn_上相机拍照.Symbol = "";
            this.btn_上相机拍照.SymbolSize = 16F;
            this.btn_上相机拍照.TabIndex = 61;
            this.btn_上相机拍照.Text = "拍照";
            this.btn_上相机拍照.Click += new System.EventHandler(this.btn_上相机拍照_Click);
            // 
            // btn_NoneImage2
            // 
            this.btn_NoneImage2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_NoneImage2.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_NoneImage2.FocusCuesEnabled = false;
            this.btn_NoneImage2.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_NoneImage2.HotTrackingStyle = DevComponents.DotNetBar.eHotTrackingStyle.Color;
            this.btn_NoneImage2.Location = new System.Drawing.Point(367, 21);
            this.btn_NoneImage2.Name = "btn_NoneImage2";
            this.btn_NoneImage2.Size = new System.Drawing.Size(71, 37);
            this.btn_NoneImage2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_NoneImage2.Symbol = "";
            this.btn_NoneImage2.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_NoneImage2.TabIndex = 205;
            this.btn_NoneImage2.Tooltip = "取消";
            this.btn_NoneImage2.Click += new System.EventHandler(this.btn_NoneImage2_Click);
            // 
            // hWindow_Up
            // 
            this.hWindow_Up.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Up.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Up.brush_region = null;
            this.hWindow_Up.DrawModel = false;
            this.hWindow_Up.final_region = null;
            this.hWindow_Up.Image = null;
            this.hWindow_Up.Location = new System.Drawing.Point(7, 21);
            this.hWindow_Up.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hWindow_Up.Name = "hWindow_Up";
            this.hWindow_Up.Size = new System.Drawing.Size(353, 309);
            this.hWindow_Up.TabIndex = 207;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.DarkGray;
            this.groupBox1.Controls.Add(this.BtUpadateNewPos);
            this.groupBox1.Controls.Add(this.BtUpImageR);
            this.groupBox1.Controls.Add(this.Bt_Move);
            this.groupBox1.Controls.Add(this.group_Down);
            this.groupBox1.Controls.Add(this.groupBox4);
            this.groupBox1.Controls.Add(this.groupMove);
            this.groupBox1.Controls.Add(this.ButtonUpDateStdXY);
            this.groupBox1.Controls.Add(this.BtMoveToTargetPos);
            this.groupBox1.Controls.Add(this.Bt_GetTargetPos);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(468, 44);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1035, 246);
            this.groupBox1.TabIndex = 210;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "示教步骤";
            // 
            // BtUpadateNewPos
            // 
            this.BtUpadateNewPos.Location = new System.Drawing.Point(770, 182);
            this.BtUpadateNewPos.Name = "BtUpadateNewPos";
            this.BtUpadateNewPos.Size = new System.Drawing.Size(119, 42);
            this.BtUpadateNewPos.TabIndex = 186;
            this.BtUpadateNewPos.Text = "更新精确示教位置";
            this.BtUpadateNewPos.UseVisualStyleBackColor = true;
            this.BtUpadateNewPos.Click += new System.EventHandler(this.BtUpadateNewPos_Click);
            // 
            // BtUpImageR
            // 
            this.BtUpImageR.Location = new System.Drawing.Point(501, 149);
            this.BtUpImageR.Name = "BtUpImageR";
            this.BtUpImageR.Size = new System.Drawing.Size(67, 29);
            this.BtUpImageR.TabIndex = 186;
            this.BtUpImageR.Text = "更新图像R";
            this.BtUpImageR.UseVisualStyleBackColor = true;
            this.BtUpImageR.Click += new System.EventHandler(this.BtUpImageR_Click);
            // 
            // Bt_Move
            // 
            this.Bt_Move.Location = new System.Drawing.Point(501, 58);
            this.Bt_Move.Name = "Bt_Move";
            this.Bt_Move.Size = new System.Drawing.Size(77, 54);
            this.Bt_Move.TabIndex = 185;
            this.Bt_Move.Text = "移动";
            this.Bt_Move.UseVisualStyleBackColor = true;
            this.Bt_Move.Click += new System.EventHandler(this.Bt_Move_Click);
            // 
            // group_Down
            // 
            this.group_Down.Controls.Add(this.Bt_DownPhotoMove);
            this.group_Down.Controls.Add(this.bt_DownZMovePhotoPos);
            this.group_Down.Controls.Add(this.BtUpDonwImageR);
            this.group_Down.Controls.Add(this.BtUpTipPhotoR);
            this.group_Down.Controls.Add(this.bt_TipDownZMoveZeroPos);
            this.group_Down.Location = new System.Drawing.Point(7, 47);
            this.group_Down.Name = "group_Down";
            this.group_Down.Size = new System.Drawing.Size(221, 149);
            this.group_Down.TabIndex = 184;
            this.group_Down.TabStop = false;
            this.group_Down.Text = "吸头下方拍照位";
            // 
            // Bt_DownPhotoMove
            // 
            this.Bt_DownPhotoMove.Location = new System.Drawing.Point(23, 25);
            this.Bt_DownPhotoMove.Name = "Bt_DownPhotoMove";
            this.Bt_DownPhotoMove.Size = new System.Drawing.Size(77, 54);
            this.Bt_DownPhotoMove.TabIndex = 185;
            this.Bt_DownPhotoMove.Text = "移动";
            this.Bt_DownPhotoMove.UseVisualStyleBackColor = true;
            this.Bt_DownPhotoMove.Click += new System.EventHandler(this.Bt_DownPhotoMove_Click);
            // 
            // bt_DownZMovePhotoPos
            // 
            this.bt_DownZMovePhotoPos.Location = new System.Drawing.Point(125, 20);
            this.bt_DownZMovePhotoPos.Name = "bt_DownZMovePhotoPos";
            this.bt_DownZMovePhotoPos.Size = new System.Drawing.Size(65, 29);
            this.bt_DownZMovePhotoPos.TabIndex = 0;
            this.bt_DownZMovePhotoPos.Text = "Z拍照位";
            this.bt_DownZMovePhotoPos.UseVisualStyleBackColor = true;
            this.bt_DownZMovePhotoPos.Click += new System.EventHandler(this.bt_DownZMovePhotoPos_Click);
            // 
            // BtUpDonwImageR
            // 
            this.BtUpDonwImageR.Location = new System.Drawing.Point(124, 102);
            this.BtUpDonwImageR.Name = "BtUpDonwImageR";
            this.BtUpDonwImageR.Size = new System.Drawing.Size(67, 29);
            this.BtUpDonwImageR.TabIndex = 0;
            this.BtUpDonwImageR.Text = "更新图像R";
            this.BtUpDonwImageR.UseVisualStyleBackColor = true;
            this.BtUpDonwImageR.Click += new System.EventHandler(this.BtUpDonwImageR_Click);
            // 
            // BtUpTipPhotoR
            // 
            this.BtUpTipPhotoR.Location = new System.Drawing.Point(32, 102);
            this.BtUpTipPhotoR.Name = "BtUpTipPhotoR";
            this.BtUpTipPhotoR.Size = new System.Drawing.Size(67, 29);
            this.BtUpTipPhotoR.TabIndex = 0;
            this.BtUpTipPhotoR.Text = "更新拍照R";
            this.BtUpTipPhotoR.UseVisualStyleBackColor = true;
            this.BtUpTipPhotoR.Click += new System.EventHandler(this.BtUpTipPhotoR_Click);
            // 
            // bt_TipDownZMoveZeroPos
            // 
            this.bt_TipDownZMoveZeroPos.Location = new System.Drawing.Point(125, 51);
            this.bt_TipDownZMoveZeroPos.Name = "bt_TipDownZMoveZeroPos";
            this.bt_TipDownZMoveZeroPos.Size = new System.Drawing.Size(67, 29);
            this.bt_TipDownZMoveZeroPos.TabIndex = 0;
            this.bt_TipDownZMoveZeroPos.Text = "Z零位";
            this.bt_TipDownZMoveZeroPos.UseVisualStyleBackColor = true;
            this.bt_TipDownZMoveZeroPos.Click += new System.EventHandler(this.bt_TipDownZMoveZeroPos_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.bt_ZMovePhotoPos);
            this.groupBox4.Controls.Add(this.bt_ZMoveZeroPos);
            this.groupBox4.Location = new System.Drawing.Point(277, 121);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(218, 66);
            this.groupBox4.TabIndex = 184;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "相机Z轴移动";
            // 
            // bt_ZMovePhotoPos
            // 
            this.bt_ZMovePhotoPos.Location = new System.Drawing.Point(7, 22);
            this.bt_ZMovePhotoPos.Name = "bt_ZMovePhotoPos";
            this.bt_ZMovePhotoPos.Size = new System.Drawing.Size(65, 29);
            this.bt_ZMovePhotoPos.TabIndex = 0;
            this.bt_ZMovePhotoPos.Text = "Z拍照位";
            this.bt_ZMovePhotoPos.UseVisualStyleBackColor = true;
            this.bt_ZMovePhotoPos.Click += new System.EventHandler(this.bt_ZMovePhotoPos_Click);
            // 
            // bt_ZMoveZeroPos
            // 
            this.bt_ZMoveZeroPos.Location = new System.Drawing.Point(78, 20);
            this.bt_ZMoveZeroPos.Name = "bt_ZMoveZeroPos";
            this.bt_ZMoveZeroPos.Size = new System.Drawing.Size(67, 29);
            this.bt_ZMoveZeroPos.TabIndex = 0;
            this.bt_ZMoveZeroPos.Text = "Z零位";
            this.bt_ZMoveZeroPos.UseVisualStyleBackColor = true;
            this.bt_ZMoveZeroPos.Click += new System.EventHandler(this.bt_ZMoveZeroPos_Click);
            // 
            // groupMove
            // 
            this.groupMove.Controls.Add(this.Int_PhotoNum);
            this.groupMove.Controls.Add(this.label8);
            this.groupMove.Controls.Add(this.Bt_MoveTarget);
            this.groupMove.Location = new System.Drawing.Point(277, 47);
            this.groupMove.Name = "groupMove";
            this.groupMove.Size = new System.Drawing.Size(218, 66);
            this.groupMove.TabIndex = 184;
            this.groupMove.TabStop = false;
            this.groupMove.Text = "移载轴XY移动";
            // 
            // Int_PhotoNum
            // 
            this.Int_PhotoNum.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.Int_PhotoNum.BackgroundStyle.Class = "DateTimeInputBackground";
            this.Int_PhotoNum.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.Int_PhotoNum.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.Int_PhotoNum.DisplayFormat = "0";
            this.Int_PhotoNum.ForeColor = System.Drawing.Color.Black;
            this.Int_PhotoNum.Location = new System.Drawing.Point(74, 30);
            this.Int_PhotoNum.MaxValue = 999;
            this.Int_PhotoNum.MinValue = 1;
            this.Int_PhotoNum.Name = "Int_PhotoNum";
            this.Int_PhotoNum.ShowUpDown = true;
            this.Int_PhotoNum.Size = new System.Drawing.Size(57, 25);
            this.Int_PhotoNum.TabIndex = 6;
            this.Int_PhotoNum.Value = 1;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(5, 33);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(82, 15);
            this.label8.TabIndex = 1;
            this.label8.Text = "拍照位置：";
            // 
            // Bt_MoveTarget
            // 
            this.Bt_MoveTarget.Location = new System.Drawing.Point(133, 25);
            this.Bt_MoveTarget.Name = "Bt_MoveTarget";
            this.Bt_MoveTarget.Size = new System.Drawing.Size(72, 29);
            this.Bt_MoveTarget.TabIndex = 0;
            this.Bt_MoveTarget.Text = "移动";
            this.Bt_MoveTarget.UseVisualStyleBackColor = true;
            this.Bt_MoveTarget.Click += new System.EventHandler(this.Bt_MoveTarget_Click);
            // 
            // ButtonUpDateStdXY
            // 
            this.ButtonUpDateStdXY.Location = new System.Drawing.Point(895, 182);
            this.ButtonUpDateStdXY.Name = "ButtonUpDateStdXY";
            this.ButtonUpDateStdXY.Size = new System.Drawing.Size(108, 42);
            this.ButtonUpDateStdXY.TabIndex = 1;
            this.ButtonUpDateStdXY.Text = "更新固定偏差";
            this.ButtonUpDateStdXY.UseVisualStyleBackColor = true;
            this.ButtonUpDateStdXY.Click += new System.EventHandler(this.ButtonUpDateStdXY_Click);
            // 
            // BtMoveToTargetPos
            // 
            this.BtMoveToTargetPos.Location = new System.Drawing.Point(894, 82);
            this.BtMoveToTargetPos.Name = "BtMoveToTargetPos";
            this.BtMoveToTargetPos.Size = new System.Drawing.Size(108, 30);
            this.BtMoveToTargetPos.TabIndex = 1;
            this.BtMoveToTargetPos.Text = "移动";
            this.BtMoveToTargetPos.UseVisualStyleBackColor = true;
            this.BtMoveToTargetPos.Click += new System.EventHandler(this.BtMoveToTargetPos_Click);
            // 
            // Bt_GetTargetPos
            // 
            this.Bt_GetTargetPos.Location = new System.Drawing.Point(894, 46);
            this.Bt_GetTargetPos.Name = "Bt_GetTargetPos";
            this.Bt_GetTargetPos.Size = new System.Drawing.Size(108, 30);
            this.Bt_GetTargetPos.TabIndex = 1;
            this.Bt_GetTargetPos.Text = "计算目标位置";
            this.Bt_GetTargetPos.UseVisualStyleBackColor = true;
            this.Bt_GetTargetPos.Click += new System.EventHandler(this.Bt_GetTargetPos_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(837, 149);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(226, 15);
            this.label7.TabIndex = 0;
            this.label7.Text = "步骤7：计算固定偏差(完成示教)";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(837, 26);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(225, 15);
            this.label5.TabIndex = 0;
            this.label5.Text = "步骤5：计算初步目标位置并移动";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(628, 26);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(180, 15);
            this.label4.TabIndex = 0;
            this.label4.Text = "步骤4：获取上方图像结果";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(275, 26);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(255, 15);
            this.label3.TabIndex = 0;
            this.label3.Text = "步骤3：移动上方相机到目标拍照位置";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(300, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "步骤1：将吸嘴产品移动到下相机并获取结果";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(474, 22);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(127, 15);
            this.label14.TabIndex = 212;
            this.label14.Text = "示教工位选择选择";
            // 
            // SelectTeachStation
            // 
            this.SelectTeachStation.DisplayMember = "Text";
            this.SelectTeachStation.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.SelectTeachStation.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.SelectTeachStation.ForeColor = System.Drawing.Color.Black;
            this.SelectTeachStation.FormattingEnabled = true;
            this.SelectTeachStation.ItemHeight = 18;
            this.SelectTeachStation.Location = new System.Drawing.Point(610, 14);
            this.SelectTeachStation.Name = "SelectTeachStation";
            this.SelectTeachStation.Size = new System.Drawing.Size(222, 24);
            this.SelectTeachStation.Style = DevComponents.DotNetBar.eDotNetBarStyle.VS2005;
            this.SelectTeachStation.TabIndex = 211;
            this.SelectTeachStation.SelectedIndexChanged += new System.EventHandler(this.SelectTeachStation_SelectedIndexChanged);
            // 
            // dgv_TeachPoint
            // 
            this.dgv_TeachPoint.AllowUserToAddRows = false;
            this.dgv_TeachPoint.AllowUserToDeleteRows = false;
            this.dgv_TeachPoint.AllowUserToResizeColumns = false;
            this.dgv_TeachPoint.AllowUserToResizeRows = false;
            this.dgv_TeachPoint.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("宋体", 9F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_TeachPoint.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgv_TeachPoint.ColumnHeadersHeight = 26;
            this.dgv_TeachPoint.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.Column8,
            this.dataGridViewDoubleInputColumn1,
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column6,
            this.Column7,
            this.Column9});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("宋体", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_TeachPoint.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_TeachPoint.EnableHeadersVisualStyles = false;
            this.dgv_TeachPoint.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(170)))), ((int)(((byte)(170)))));
            this.dgv_TeachPoint.Location = new System.Drawing.Point(7, 20);
            this.dgv_TeachPoint.Name = "dgv_TeachPoint";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("宋体", 9F);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_TeachPoint.RowHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgv_TeachPoint.RowHeadersVisible = false;
            this.dgv_TeachPoint.RowHeadersWidth = 30;
            this.dgv_TeachPoint.RowTemplate.Height = 23;
            this.dgv_TeachPoint.Size = new System.Drawing.Size(1010, 297);
            this.dgv_TeachPoint.TabIndex = 213;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "序号";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn1.Width = 36;
            // 
            // Column8
            // 
            this.Column8.HeaderText = "示教项目";
            this.Column8.MinimumWidth = 6;
            this.Column8.Name = "Column8";
            this.Column8.Width = 170;
            // 
            // dataGridViewDoubleInputColumn1
            // 
            // 
            // 
            // 
            this.dataGridViewDoubleInputColumn1.BackgroundStyle.Class = "DataGridViewNumericBorder";
            this.dataGridViewDoubleInputColumn1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            dataGridViewCellStyle6.Format = "N3";
            dataGridViewCellStyle6.NullValue = "0.000";
            this.dataGridViewDoubleInputColumn1.DefaultCellStyle = dataGridViewCellStyle6;
            this.dataGridViewDoubleInputColumn1.HeaderText = "下方示教拍照R";
            this.dataGridViewDoubleInputColumn1.Increment = 1D;
            this.dataGridViewDoubleInputColumn1.MinimumWidth = 6;
            this.dataGridViewDoubleInputColumn1.Name = "dataGridViewDoubleInputColumn1";
            this.dataGridViewDoubleInputColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewDoubleInputColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewDoubleInputColumn1.Width = 125;
            // 
            // Column1
            // 
            // 
            // 
            // 
            this.Column1.BackgroundStyle.Class = "DataGridViewNumericBorder";
            this.Column1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.Column1.HeaderText = "下方图像基准R";
            this.Column1.Increment = 1D;
            this.Column1.MinimumWidth = 8;
            this.Column1.Name = "Column1";
            this.Column1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column1.Width = 125;
            // 
            // Column2
            // 
            // 
            // 
            // 
            this.Column2.BackgroundStyle.Class = "DataGridViewNumericBorder";
            this.Column2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.Column2.HeaderText = "固定偏差StdX";
            this.Column2.Increment = 1D;
            this.Column2.MinimumWidth = 8;
            this.Column2.Name = "Column2";
            this.Column2.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column2.Width = 125;
            // 
            // Column3
            // 
            // 
            // 
            // 
            this.Column3.BackgroundStyle.Class = "DataGridViewNumericBorder";
            this.Column3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.Column3.HeaderText = "固定偏差StdY";
            this.Column3.Increment = 1D;
            this.Column3.MinimumWidth = 8;
            this.Column3.Name = "Column3";
            this.Column3.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column3.Width = 125;
            // 
            // Column4
            // 
            // 
            // 
            // 
            this.Column4.BackgroundStyle.Class = "DataGridViewNumericBorder";
            this.Column4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.Column4.HeaderText = "补偿X";
            this.Column4.Increment = 1D;
            this.Column4.MinimumWidth = 8;
            this.Column4.Name = "Column4";
            this.Column4.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column4.Width = 60;
            // 
            // Column5
            // 
            // 
            // 
            // 
            this.Column5.BackgroundStyle.Class = "DataGridViewNumericBorder";
            this.Column5.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.Column5.HeaderText = "补偿Y";
            this.Column5.Increment = 1D;
            this.Column5.MinimumWidth = 8;
            this.Column5.Name = "Column5";
            this.Column5.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column5.Width = 60;
            // 
            // Column6
            // 
            // 
            // 
            // 
            this.Column6.BackgroundStyle.Class = "DataGridViewNumericBorder";
            this.Column6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.Column6.HeaderText = "补偿R";
            this.Column6.Increment = 1D;
            this.Column6.MinimumWidth = 6;
            this.Column6.Name = "Column6";
            this.Column6.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column6.Width = 60;
            // 
            // Column7
            // 
            // 
            // 
            // 
            this.Column7.BackgroundStyle.Class = "DataGridViewNumericBorder";
            this.Column7.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.Column7.HeaderText = "示教取放料R";
            this.Column7.Increment = 1D;
            this.Column7.MinimumWidth = 6;
            this.Column7.Name = "Column7";
            this.Column7.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column7.Width = 80;
            // 
            // Column9
            // 
            // 
            // 
            // 
            this.Column9.BackgroundStyle.Class = "DataGridViewNumericBorder";
            this.Column9.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.Column9.HeaderText = "上方图像基准R";
            this.Column9.Increment = 1D;
            this.Column9.MinimumWidth = 6;
            this.Column9.Name = "Column9";
            this.Column9.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column9.Width = 90;
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.DarkGray;
            this.groupBox2.Controls.Add(this.btn_SavePara);
            this.groupBox2.Controls.Add(this.label_RightPutXY);
            this.groupBox2.Controls.Add(this.label_PutXY);
            this.groupBox2.Controls.Add(this.label_DownImageXY);
            this.groupBox2.Controls.Add(this.label_UPImageXY);
            this.groupBox2.Controls.Add(this.label_DownphotoPos);
            this.groupBox2.Controls.Add(this.label_UPphotoPos);
            this.groupBox2.Controls.Add(this.dgv_TeachPoint);
            this.groupBox2.Location = new System.Drawing.Point(468, 296);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1035, 406);
            this.groupBox2.TabIndex = 210;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "示教数据";
            // 
            // btn_SavePara
            // 
            this.btn_SavePara.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_SavePara.BackColor = System.Drawing.Color.Orange;
            this.btn_SavePara.Checked = true;
            this.btn_SavePara.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.btn_SavePara.FocusCuesEnabled = false;
            this.btn_SavePara.Font = new System.Drawing.Font("宋体", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_SavePara.Location = new System.Drawing.Point(893, 323);
            this.btn_SavePara.Name = "btn_SavePara";
            this.btn_SavePara.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_SavePara.Size = new System.Drawing.Size(136, 48);
            this.btn_SavePara.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_SavePara.SubItemsExpandWidth = 0;
            this.btn_SavePara.Symbol = "";
            this.btn_SavePara.SymbolSize = 16F;
            this.btn_SavePara.TabIndex = 216;
            this.btn_SavePara.Text = "保存";
            this.btn_SavePara.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_SavePara.Click += new System.EventHandler(this.btn_SavePara_Click);
            // 
            // label_RightPutXY
            // 
            this.label_RightPutXY.BackColor = System.Drawing.Color.Yellow;
            // 
            // 
            // 
            this.label_RightPutXY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.label_RightPutXY.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_RightPutXY.ForeColor = System.Drawing.Color.Black;
            this.label_RightPutXY.Location = new System.Drawing.Point(542, 353);
            this.label_RightPutXY.Name = "label_RightPutXY";
            this.label_RightPutXY.Size = new System.Drawing.Size(240, 25);
            this.label_RightPutXY.TabIndex = 215;
            this.label_RightPutXY.Text = "人工引导结果X/Y:";
            // 
            // label_PutXY
            // 
            this.label_PutXY.BackColor = System.Drawing.Color.Yellow;
            // 
            // 
            // 
            this.label_PutXY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.label_PutXY.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_PutXY.ForeColor = System.Drawing.Color.Black;
            this.label_PutXY.Location = new System.Drawing.Point(542, 322);
            this.label_PutXY.Name = "label_PutXY";
            this.label_PutXY.Size = new System.Drawing.Size(240, 25);
            this.label_PutXY.TabIndex = 215;
            this.label_PutXY.Text = "粗引导结果X/Y:";
            // 
            // label_DownImageXY
            // 
            this.label_DownImageXY.BackColor = System.Drawing.Color.Yellow;
            // 
            // 
            // 
            this.label_DownImageXY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.label_DownImageXY.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_DownImageXY.ForeColor = System.Drawing.Color.Black;
            this.label_DownImageXY.Location = new System.Drawing.Point(286, 353);
            this.label_DownImageXY.Name = "label_DownImageXY";
            this.label_DownImageXY.Size = new System.Drawing.Size(240, 25);
            this.label_DownImageXY.TabIndex = 215;
            this.label_DownImageXY.Text = "下方图像结果X/Y:";
            // 
            // label_UPImageXY
            // 
            this.label_UPImageXY.BackColor = System.Drawing.Color.Yellow;
            // 
            // 
            // 
            this.label_UPImageXY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.label_UPImageXY.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_UPImageXY.ForeColor = System.Drawing.Color.Black;
            this.label_UPImageXY.Location = new System.Drawing.Point(30, 353);
            this.label_UPImageXY.Name = "label_UPImageXY";
            this.label_UPImageXY.Size = new System.Drawing.Size(240, 25);
            this.label_UPImageXY.TabIndex = 215;
            this.label_UPImageXY.Text = "上方图像结果X/Y:";
            // 
            // label_DownphotoPos
            // 
            this.label_DownphotoPos.BackColor = System.Drawing.Color.Yellow;
            // 
            // 
            // 
            this.label_DownphotoPos.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.label_DownphotoPos.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_DownphotoPos.ForeColor = System.Drawing.Color.Black;
            this.label_DownphotoPos.Location = new System.Drawing.Point(286, 322);
            this.label_DownphotoPos.Name = "label_DownphotoPos";
            this.label_DownphotoPos.Size = new System.Drawing.Size(240, 25);
            this.label_DownphotoPos.TabIndex = 215;
            this.label_DownphotoPos.Text = "下方拍照位置X/Y:";
            // 
            // label_UPphotoPos
            // 
            this.label_UPphotoPos.BackColor = System.Drawing.Color.Yellow;
            // 
            // 
            // 
            this.label_UPphotoPos.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.label_UPphotoPos.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label_UPphotoPos.ForeColor = System.Drawing.Color.Black;
            this.label_UPphotoPos.Location = new System.Drawing.Point(30, 322);
            this.label_UPphotoPos.Name = "label_UPphotoPos";
            this.label_UPphotoPos.Size = new System.Drawing.Size(240, 25);
            this.label_UPphotoPos.TabIndex = 215;
            this.label_UPphotoPos.Text = "上方拍照位置X/Y:";
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupBox3.BackColor = System.Drawing.Color.LightGray;
            this.groupBox3.Controls.Add(this.btn_下方获取结果);
            this.groupBox3.Controls.Add(this.btn_下相机拍照);
            this.groupBox3.Controls.Add(this.btn_NoneIDownmage2);
            this.groupBox3.Controls.Add(this.hWindow_Down);
            this.groupBox3.Location = new System.Drawing.Point(1, 365);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(448, 337);
            this.groupBox3.TabIndex = 209;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "上相机";
            // 
            // btn_下方获取结果
            // 
            this.btn_下方获取结果.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_下方获取结果.BackColor = System.Drawing.SystemColors.Control;
            this.btn_下方获取结果.Checked = true;
            this.btn_下方获取结果.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_下方获取结果.FocusCuesEnabled = false;
            this.btn_下方获取结果.Location = new System.Drawing.Point(367, 282);
            this.btn_下方获取结果.Name = "btn_下方获取结果";
            this.btn_下方获取结果.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_下方获取结果.Size = new System.Drawing.Size(75, 48);
            this.btn_下方获取结果.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_下方获取结果.SubItemsExpandWidth = 0;
            this.btn_下方获取结果.Symbol = "";
            this.btn_下方获取结果.SymbolSize = 12F;
            this.btn_下方获取结果.TabIndex = 201;
            this.btn_下方获取结果.Text = "测试";
            this.btn_下方获取结果.Tooltip = "测试";
            this.btn_下方获取结果.Click += new System.EventHandler(this.btn_下方获取结果_Click);
            // 
            // btn_下相机拍照
            // 
            this.btn_下相机拍照.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_下相机拍照.BackColor = System.Drawing.Color.Silver;
            this.btn_下相机拍照.Checked = true;
            this.btn_下相机拍照.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.btn_下相机拍照.FocusCuesEnabled = false;
            this.btn_下相机拍照.Location = new System.Drawing.Point(367, 67);
            this.btn_下相机拍照.Name = "btn_下相机拍照";
            this.btn_下相机拍照.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_下相机拍照.Size = new System.Drawing.Size(71, 37);
            this.btn_下相机拍照.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_下相机拍照.SubItemsExpandWidth = 0;
            this.btn_下相机拍照.Symbol = "";
            this.btn_下相机拍照.SymbolSize = 16F;
            this.btn_下相机拍照.TabIndex = 61;
            this.btn_下相机拍照.Text = "拍照";
            this.btn_下相机拍照.Click += new System.EventHandler(this.btn_下相机拍照_Click);
            // 
            // btn_NoneIDownmage2
            // 
            this.btn_NoneIDownmage2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_NoneIDownmage2.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_NoneIDownmage2.FocusCuesEnabled = false;
            this.btn_NoneIDownmage2.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_NoneIDownmage2.HotTrackingStyle = DevComponents.DotNetBar.eHotTrackingStyle.Color;
            this.btn_NoneIDownmage2.Location = new System.Drawing.Point(367, 24);
            this.btn_NoneIDownmage2.Name = "btn_NoneIDownmage2";
            this.btn_NoneIDownmage2.Size = new System.Drawing.Size(71, 37);
            this.btn_NoneIDownmage2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_NoneIDownmage2.Symbol = "";
            this.btn_NoneIDownmage2.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_NoneIDownmage2.TabIndex = 205;
            this.btn_NoneIDownmage2.Tooltip = "取消";
            this.btn_NoneIDownmage2.Click += new System.EventHandler(this.btn_NoneIDownmage2_Click);
            // 
            // hWindow_Down
            // 
            this.hWindow_Down.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Down.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Down.brush_region = null;
            this.hWindow_Down.DrawModel = false;
            this.hWindow_Down.final_region = null;
            this.hWindow_Down.Image = null;
            this.hWindow_Down.Location = new System.Drawing.Point(7, 21);
            this.hWindow_Down.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hWindow_Down.Name = "hWindow_Down";
            this.hWindow_Down.Size = new System.Drawing.Size(353, 309);
            this.hWindow_Down.TabIndex = 207;
            // 
            // Form_PickPutTeachPara
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1515, 701);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.SelectTeachStation);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBoxDown);
            this.DoubleBuffered = true;
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_PickPutTeachPara";
            this.Text = "Form_仓储";
            this.Load += new System.EventHandler(this.Form_AllSIlo_Load);
            this.groupBoxDown.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.group_Down.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupMove.ResumeLayout(false);
            this.groupMove.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Int_PhotoNum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_TeachPoint)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.GroupBox groupBoxDown;
        private DevComponents.DotNetBar.ButtonX btn_上相机拍照;
        private DevComponents.DotNetBar.ButtonX btn_NoneImage2;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindow_Up;
        private DevComponents.DotNetBar.ButtonX btn_上方获取结果;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label14;
        private DevComponents.DotNetBar.Controls.ComboBoxEx SelectTeachStation;
        private DevComponents.DotNetBar.Controls.DataGridViewX dgv_TeachPoint;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button ButtonUpDateStdXY;
        private System.Windows.Forms.Button BtMoveToTargetPos;
        private System.Windows.Forms.Button Bt_GetTargetPos;
        private DevComponents.DotNetBar.LabelX label_RightPutXY;
        private DevComponents.DotNetBar.LabelX label_PutXY;
        private DevComponents.DotNetBar.LabelX label_DownImageXY;
        private DevComponents.DotNetBar.LabelX label_UPImageXY;
        private DevComponents.DotNetBar.LabelX label_DownphotoPos;
        private DevComponents.DotNetBar.LabelX label_UPphotoPos;
        private DevComponents.DotNetBar.ButtonX btn_SavePara;
        private System.Windows.Forms.GroupBox groupMove;
        private DevComponents.Editors.IntegerInput Int_PhotoNum;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button bt_ZMoveZeroPos;
        private System.Windows.Forms.Button bt_ZMovePhotoPos;
        private System.Windows.Forms.Button Bt_MoveTarget;
        private System.Windows.Forms.Button Bt_Move;
        private System.Windows.Forms.GroupBox groupBox3;
        private DevComponents.DotNetBar.ButtonX btn_下方获取结果;
        private DevComponents.DotNetBar.ButtonX btn_下相机拍照;
        private DevComponents.DotNetBar.ButtonX btn_NoneIDownmage2;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindow_Down;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn dataGridViewDoubleInputColumn1;
        private DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn Column1;
        private DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn Column2;
        private DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn Column3;
        private DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn Column4;
        private DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn Column5;
        private DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn Column6;
        private DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn Column7;
        private DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn Column9;
        private System.Windows.Forms.Button Bt_DownPhotoMove;
        private System.Windows.Forms.GroupBox group_Down;
        private System.Windows.Forms.Button bt_DownZMovePhotoPos;
        private System.Windows.Forms.Button bt_TipDownZMoveZeroPos;
        private System.Windows.Forms.Button BtUpDonwImageR;
        private System.Windows.Forms.Button BtUpTipPhotoR;
        private System.Windows.Forms.Button BtUpImageR;
        private System.Windows.Forms.Button BtUpadateNewPos;
    }
}