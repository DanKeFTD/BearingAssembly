namespace AttachMachine
{
    //===== 2026-12-24 重排：一份控件版面三个工位共用（去掉了 tabControl_Clean 三个页签 + _A3/_A6/_B6 后缀控件）
    //      顶部 3 个按钮（btnStA3/btnStA6/btnStB6）切换工位，Form 里切换后 NeedleCleanPage.Bind 重新绑定；
    //      2026-12-24 改：流程步骤条严格按 Logic_NeedleClean 的 Step 号一格一步（19 格：
    //      Step0~Step15 + Step20 + Step50 + Step51），格名取流程枚举原话，配色同自动流程信号页；
    //      功能一个不少（位置/工艺/一键清洗/中止/复位状态/状态/轴窗/气缸窗/精简说明），只是重新排版。
    //      旧版（三页签、带后缀）原文见 .workbuddy/tmp/bak_cleanlayout_1224/Form_NeedleCleanPara.Designer.cs。=====
    partial class Form_NeedleCleanPara
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.lblTitle = new System.Windows.Forms.Label();
            this.btnStA3 = new System.Windows.Forms.Button();
            this.btnStA6 = new System.Windows.Forms.Button();
            this.btnStB6 = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblPosCleanX = new System.Windows.Forms.Label();
            this.numCleanX = new DevComponents.Editors.DoubleInput();
            this.btnMoveCleanX = new System.Windows.Forms.Button();
            this.btnTakeCleanX = new System.Windows.Forms.Button();
            this.lblPosCleanY = new System.Windows.Forms.Label();
            this.numCleanY = new DevComponents.Editors.DoubleInput();
            this.btnMoveCleanY = new System.Windows.Forms.Button();
            this.btnTakeCleanY = new System.Windows.Forms.Button();
            this.lblPosCleanZ = new System.Windows.Forms.Label();
            this.numCleanZ = new DevComponents.Editors.DoubleInput();
            this.btnMoveCleanZ = new System.Windows.Forms.Button();
            this.btnTakeCleanZ = new System.Windows.Forms.Button();
            this.lblPosSafeZ = new System.Windows.Forms.Label();
            this.numSafeZ = new DevComponents.Editors.DoubleInput();
            this.btnMoveSafeZ = new System.Windows.Forms.Button();
            this.btnTakeSafeZ = new System.Windows.Forms.Button();
            this.grpPos = new System.Windows.Forms.GroupBox();
            this.lblHoldDelay = new System.Windows.Forms.Label();
            this.numHoldDelay = new DevComponents.Editors.DoubleInput();
            this.lblSignalCount = new System.Windows.Forms.Label();
            this.numSignalCount = new DevComponents.Editors.IntegerInput();
            this.lblMotorSpeed = new System.Windows.Forms.Label();
            this.numMotorSpeed = new DevComponents.Editors.DoubleInput();
            this.lblCylWait = new System.Windows.Forms.Label();
            this.numCylWait = new DevComponents.Editors.DoubleInput();
            this.lblInPosWait = new System.Windows.Forms.Label();
            this.numInPosWait = new DevComponents.Editors.DoubleInput();
            this.lblStepTimeout = new System.Windows.Forms.Label();
            this.numStepTimeout = new DevComponents.Editors.DoubleInput();
            this.lblEveryN = new System.Windows.Forms.Label();
            this.numEveryN = new DevComponents.Editors.IntegerInput();
            this.lblEveryNTip = new System.Windows.Forms.Label();
            this.chkCylSensor = new System.Windows.Forms.CheckBox();
            this.chkCylReverse = new System.Windows.Forms.CheckBox();
            this.chkCheckTaught = new System.Windows.Forms.CheckBox();
            this.chkMotorReverse = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnReload = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.grpCraft = new System.Windows.Forms.GroupBox();
            this.btnRun = new System.Windows.Forms.Button();
            this.btnAbort = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblStepCap = new System.Windows.Forms.Label();
            this.lblStep = new System.Windows.Forms.Label();
            this.lblLoopCap = new System.Windows.Forms.Label();
            this.lblLoop = new System.Windows.Forms.Label();
            this.lblElapsedCap = new System.Windows.Forms.Label();
            this.lblElapsed = new System.Windows.Forms.Label();
            this.lblResultCap = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblMsgCap = new System.Windows.Forms.Label();
            this.lblMsg = new System.Windows.Forms.Label();
            this.grpRun = new System.Windows.Forms.GroupBox();
            this.lblAxisXCap = new System.Windows.Forms.Label();
            this.lblPosX = new System.Windows.Forms.Label();
            this.lblAxisYCap = new System.Windows.Forms.Label();
            this.lblPosY = new System.Windows.Forms.Label();
            this.lblAxisZCap = new System.Windows.Forms.Label();
            this.lblPosZ = new System.Windows.Forms.Label();
            this.lblAxisRCap = new System.Windows.Forms.Label();
            this.lblPosR = new System.Windows.Forms.Label();
            this.lblCylMCap = new System.Windows.Forms.Label();
            this.lampCylM = new System.Windows.Forms.Label();
            this.lblCylOCap = new System.Windows.Forms.Label();
            this.lampCylO = new System.Windows.Forms.Label();
            this.lblSignalCap = new System.Windows.Forms.Label();
            this.lampSignal = new System.Windows.Forms.Label();
            this.lblSignalTip = new System.Windows.Forms.Label();
            this.lblOutGlueCap = new System.Windows.Forms.Label();
            this.lampOutGlue = new System.Windows.Forms.Label();
            this.lblOutGlueTip = new System.Windows.Forms.Label();
            this.lblStatNote = new System.Windows.Forms.Label();
            this.grpStat = new System.Windows.Forms.GroupBox();
            this.pnlAxis = new System.Windows.Forms.Panel();
            this.lblAxisPlaceholder = new System.Windows.Forms.Label();
            this.pnlCyl = new System.Windows.Forms.Panel();
            this.lblCylPlaceholder = new System.Windows.Forms.Label();
            this.lblAxisTip = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.numCleanX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCleanY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCleanZ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSafeZ)).BeginInit();
            this.grpPos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHoldDelay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSignalCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMotorSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCylWait)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInPosWait)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStepTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEveryN)).BeginInit();
            this.grpCraft.SuspendLayout();
            this.grpRun.SuspendLayout();
            this.grpStat.SuspendLayout();
            this.pnlAxis.SuspendLayout();
            this.pnlCyl.SuspendLayout();
            this.SuspendLayout();

            //
            // lblTitle
            //
            this.lblTitle.AutoSize = false;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(26, 52, 84);
            this.lblTitle.Location = new System.Drawing.Point(16, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(560, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "针头清洗 —— A3 左下层涂脂针";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnStA3
            //
            this.btnStA3.BackColor = System.Drawing.Color.FromArgb(46, 98, 158);
            this.btnStA3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.btnStA3.ForeColor = System.Drawing.Color.White;
            this.btnStA3.Location = new System.Drawing.Point(600, 8);
            this.btnStA3.Name = "btnStA3";
            this.btnStA3.Size = new System.Drawing.Size(190, 36);
            this.btnStA3.TabIndex = 0;
            this.btnStA3.Text = "A3 下层涂脂针";
            this.btnStA3.UseVisualStyleBackColor = false;
            this.btnStA3.Click += new System.EventHandler(this.btnStA3_Click);
            //
            // btnStA6
            //
            this.btnStA6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnStA6.Location = new System.Drawing.Point(796, 8);
            this.btnStA6.Name = "btnStA6";
            this.btnStA6.Size = new System.Drawing.Size(190, 36);
            this.btnStA6.TabIndex = 0;
            this.btnStA6.Text = "A6 上层涂脂针";
            this.btnStA6.UseVisualStyleBackColor = true;
            this.btnStA6.Click += new System.EventHandler(this.btnStA6_Click);
            //
            // btnStB6
            //
            this.btnStB6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnStB6.Location = new System.Drawing.Point(992, 8);
            this.btnStB6.Name = "btnStB6";
            this.btnStB6.Size = new System.Drawing.Size(190, 36);
            this.btnStB6.TabIndex = 0;
            this.btnStB6.Text = "B6 右点胶针";
            this.btnStB6.UseVisualStyleBackColor = true;
            this.btnStB6.Click += new System.EventHandler(this.btnStB6_Click);
            //
            // lblHint
            //
            this.lblHint.AutoSize = false;
            this.lblHint.BackColor = System.Drawing.Color.Transparent;
            this.lblHint.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint.Location = new System.Drawing.Point(16, 48);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(1470, 20);
            this.lblHint.TabIndex = 0;
            this.lblHint.Text = "提示：顶部按钮切换工位（三个工位共用这一份界面）；改完参数【保存参数】再【一键清洗】。【一键清洗】起线程跑 Logic_NeedleClean，下方显示当前步骤 / 擦洗信号 / 耗时 / 上次结果。";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosCleanX
            //
            this.lblPosCleanX.AutoSize = false;
            this.lblPosCleanX.BackColor = System.Drawing.Color.Transparent;
            this.lblPosCleanX.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPosCleanX.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosCleanX.Location = new System.Drawing.Point(16, 28);
            this.lblPosCleanX.Name = "lblPosCleanX";
            this.lblPosCleanX.Size = new System.Drawing.Size(160, 24);
            this.lblPosCleanX.TabIndex = 0;
            this.lblPosCleanX.Text = "清洗位 X";
            this.lblPosCleanX.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numCleanX
            //
            this.numCleanX.BackColor = System.Drawing.Color.White;
            this.numCleanX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numCleanX.ButtonFreeText.Checked = true;
            this.numCleanX.DisplayFormat = "0.000";
            this.numCleanX.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numCleanX.ForeColor = System.Drawing.Color.Black;
            this.numCleanX.FreeTextEntryMode = true;
            this.numCleanX.Increment = 0.1D;
            this.numCleanX.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numCleanX.Location = new System.Drawing.Point(182, 28);
            this.numCleanX.MaxValue = 99999D;
            this.numCleanX.MinValue = -99999D;
            this.numCleanX.Name = "numCleanX";
            this.numCleanX.Size = new System.Drawing.Size(104, 27);
            this.numCleanX.TabIndex = 0;
            this.numCleanX.Value = 0D;
            //
            // btnMoveCleanX
            //
            this.btnMoveCleanX.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnMoveCleanX.Location = new System.Drawing.Point(294, 28);
            this.btnMoveCleanX.Name = "btnMoveCleanX";
            this.btnMoveCleanX.Size = new System.Drawing.Size(54, 27);
            this.btnMoveCleanX.TabIndex = 0;
            this.btnMoveCleanX.Tag = "CleanX";
            this.btnMoveCleanX.Text = "移动";
            this.btnMoveCleanX.UseVisualStyleBackColor = true;
            this.btnMoveCleanX.Click += new System.EventHandler(this.btn_Move_Click);
            //
            // btnTakeCleanX
            //
            this.btnTakeCleanX.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnTakeCleanX.Location = new System.Drawing.Point(354, 28);
            this.btnTakeCleanX.Name = "btnTakeCleanX";
            this.btnTakeCleanX.Size = new System.Drawing.Size(74, 27);
            this.btnTakeCleanX.TabIndex = 0;
            this.btnTakeCleanX.Tag = "CleanX";
            this.btnTakeCleanX.Text = "取当前";
            this.btnTakeCleanX.UseVisualStyleBackColor = true;
            this.btnTakeCleanX.Click += new System.EventHandler(this.btn_Take_Click);
            //
            // lblPosCleanY
            //
            this.lblPosCleanY.AutoSize = false;
            this.lblPosCleanY.BackColor = System.Drawing.Color.Transparent;
            this.lblPosCleanY.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPosCleanY.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosCleanY.Location = new System.Drawing.Point(16, 62);
            this.lblPosCleanY.Name = "lblPosCleanY";
            this.lblPosCleanY.Size = new System.Drawing.Size(160, 24);
            this.lblPosCleanY.TabIndex = 0;
            this.lblPosCleanY.Text = "清洗位 Y";
            this.lblPosCleanY.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numCleanY
            //
            this.numCleanY.BackColor = System.Drawing.Color.White;
            this.numCleanY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numCleanY.ButtonFreeText.Checked = true;
            this.numCleanY.DisplayFormat = "0.000";
            this.numCleanY.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numCleanY.ForeColor = System.Drawing.Color.Black;
            this.numCleanY.FreeTextEntryMode = true;
            this.numCleanY.Increment = 0.1D;
            this.numCleanY.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numCleanY.Location = new System.Drawing.Point(182, 62);
            this.numCleanY.MaxValue = 99999D;
            this.numCleanY.MinValue = -99999D;
            this.numCleanY.Name = "numCleanY";
            this.numCleanY.Size = new System.Drawing.Size(104, 27);
            this.numCleanY.TabIndex = 0;
            this.numCleanY.Value = 0D;
            //
            // btnMoveCleanY
            //
            this.btnMoveCleanY.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnMoveCleanY.Location = new System.Drawing.Point(294, 62);
            this.btnMoveCleanY.Name = "btnMoveCleanY";
            this.btnMoveCleanY.Size = new System.Drawing.Size(54, 27);
            this.btnMoveCleanY.TabIndex = 0;
            this.btnMoveCleanY.Tag = "CleanY";
            this.btnMoveCleanY.Text = "移动";
            this.btnMoveCleanY.UseVisualStyleBackColor = true;
            this.btnMoveCleanY.Click += new System.EventHandler(this.btn_Move_Click);
            //
            // btnTakeCleanY
            //
            this.btnTakeCleanY.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnTakeCleanY.Location = new System.Drawing.Point(354, 62);
            this.btnTakeCleanY.Name = "btnTakeCleanY";
            this.btnTakeCleanY.Size = new System.Drawing.Size(74, 27);
            this.btnTakeCleanY.TabIndex = 0;
            this.btnTakeCleanY.Tag = "CleanY";
            this.btnTakeCleanY.Text = "取当前";
            this.btnTakeCleanY.UseVisualStyleBackColor = true;
            this.btnTakeCleanY.Click += new System.EventHandler(this.btn_Take_Click);
            //
            // lblPosCleanZ
            //
            this.lblPosCleanZ.AutoSize = false;
            this.lblPosCleanZ.BackColor = System.Drawing.Color.Transparent;
            this.lblPosCleanZ.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPosCleanZ.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosCleanZ.Location = new System.Drawing.Point(16, 96);
            this.lblPosCleanZ.Name = "lblPosCleanZ";
            this.lblPosCleanZ.Size = new System.Drawing.Size(160, 24);
            this.lblPosCleanZ.TabIndex = 0;
            this.lblPosCleanZ.Text = "清洗位 Z（插入深度）";
            this.lblPosCleanZ.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numCleanZ
            //
            this.numCleanZ.BackColor = System.Drawing.Color.White;
            this.numCleanZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numCleanZ.ButtonFreeText.Checked = true;
            this.numCleanZ.DisplayFormat = "0.000";
            this.numCleanZ.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numCleanZ.ForeColor = System.Drawing.Color.Black;
            this.numCleanZ.FreeTextEntryMode = true;
            this.numCleanZ.Increment = 0.1D;
            this.numCleanZ.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numCleanZ.Location = new System.Drawing.Point(182, 96);
            this.numCleanZ.MaxValue = 99999D;
            this.numCleanZ.MinValue = -99999D;
            this.numCleanZ.Name = "numCleanZ";
            this.numCleanZ.Size = new System.Drawing.Size(104, 27);
            this.numCleanZ.TabIndex = 0;
            this.numCleanZ.Value = 0D;
            //
            // btnMoveCleanZ
            //
            this.btnMoveCleanZ.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnMoveCleanZ.Location = new System.Drawing.Point(294, 96);
            this.btnMoveCleanZ.Name = "btnMoveCleanZ";
            this.btnMoveCleanZ.Size = new System.Drawing.Size(54, 27);
            this.btnMoveCleanZ.TabIndex = 0;
            this.btnMoveCleanZ.Tag = "CleanZ";
            this.btnMoveCleanZ.Text = "移动";
            this.btnMoveCleanZ.UseVisualStyleBackColor = true;
            this.btnMoveCleanZ.Click += new System.EventHandler(this.btn_Move_Click);
            //
            // btnTakeCleanZ
            //
            this.btnTakeCleanZ.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnTakeCleanZ.Location = new System.Drawing.Point(354, 96);
            this.btnTakeCleanZ.Name = "btnTakeCleanZ";
            this.btnTakeCleanZ.Size = new System.Drawing.Size(74, 27);
            this.btnTakeCleanZ.TabIndex = 0;
            this.btnTakeCleanZ.Tag = "CleanZ";
            this.btnTakeCleanZ.Text = "取当前";
            this.btnTakeCleanZ.UseVisualStyleBackColor = true;
            this.btnTakeCleanZ.Click += new System.EventHandler(this.btn_Take_Click);
            //
            // lblPosSafeZ
            //
            this.lblPosSafeZ.AutoSize = false;
            this.lblPosSafeZ.BackColor = System.Drawing.Color.Transparent;
            this.lblPosSafeZ.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPosSafeZ.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosSafeZ.Location = new System.Drawing.Point(16, 130);
            this.lblPosSafeZ.Name = "lblPosSafeZ";
            this.lblPosSafeZ.Size = new System.Drawing.Size(160, 24);
            this.lblPosSafeZ.TabIndex = 0;
            this.lblPosSafeZ.Text = "安全高度 Z（拔针）";
            this.lblPosSafeZ.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numSafeZ
            //
            this.numSafeZ.BackColor = System.Drawing.Color.White;
            this.numSafeZ.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numSafeZ.ButtonFreeText.Checked = true;
            this.numSafeZ.DisplayFormat = "0.000";
            this.numSafeZ.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numSafeZ.ForeColor = System.Drawing.Color.Black;
            this.numSafeZ.FreeTextEntryMode = true;
            this.numSafeZ.Increment = 0.1D;
            this.numSafeZ.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numSafeZ.Location = new System.Drawing.Point(182, 130);
            this.numSafeZ.MaxValue = 99999D;
            this.numSafeZ.MinValue = -99999D;
            this.numSafeZ.Name = "numSafeZ";
            this.numSafeZ.Size = new System.Drawing.Size(104, 27);
            this.numSafeZ.TabIndex = 0;
            this.numSafeZ.Value = 0D;
            //
            // btnMoveSafeZ
            //
            this.btnMoveSafeZ.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnMoveSafeZ.Location = new System.Drawing.Point(294, 130);
            this.btnMoveSafeZ.Name = "btnMoveSafeZ";
            this.btnMoveSafeZ.Size = new System.Drawing.Size(54, 27);
            this.btnMoveSafeZ.TabIndex = 0;
            this.btnMoveSafeZ.Tag = "SafeZ";
            this.btnMoveSafeZ.Text = "移动";
            this.btnMoveSafeZ.UseVisualStyleBackColor = true;
            this.btnMoveSafeZ.Click += new System.EventHandler(this.btn_Move_Click);
            //
            // btnTakeSafeZ
            //
            this.btnTakeSafeZ.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnTakeSafeZ.Location = new System.Drawing.Point(354, 130);
            this.btnTakeSafeZ.Name = "btnTakeSafeZ";
            this.btnTakeSafeZ.Size = new System.Drawing.Size(74, 27);
            this.btnTakeSafeZ.TabIndex = 0;
            this.btnTakeSafeZ.Tag = "SafeZ";
            this.btnTakeSafeZ.Text = "取当前";
            this.btnTakeSafeZ.UseVisualStyleBackColor = true;
            this.btnTakeSafeZ.Click += new System.EventHandler(this.btn_Take_Click);
            //
            // grpPos
            //
            this.grpPos.BackColor = System.Drawing.Color.White;
            this.grpPos.Controls.Add(this.lblPosCleanX);
            this.grpPos.Controls.Add(this.numCleanX);
            this.grpPos.Controls.Add(this.btnMoveCleanX);
            this.grpPos.Controls.Add(this.btnTakeCleanX);
            this.grpPos.Controls.Add(this.lblPosCleanY);
            this.grpPos.Controls.Add(this.numCleanY);
            this.grpPos.Controls.Add(this.btnMoveCleanY);
            this.grpPos.Controls.Add(this.btnTakeCleanY);
            this.grpPos.Controls.Add(this.lblPosCleanZ);
            this.grpPos.Controls.Add(this.numCleanZ);
            this.grpPos.Controls.Add(this.btnMoveCleanZ);
            this.grpPos.Controls.Add(this.btnTakeCleanZ);
            this.grpPos.Controls.Add(this.lblPosSafeZ);
            this.grpPos.Controls.Add(this.numSafeZ);
            this.grpPos.Controls.Add(this.btnMoveSafeZ);
            this.grpPos.Controls.Add(this.btnTakeSafeZ);
            this.grpPos.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpPos.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.grpPos.Location = new System.Drawing.Point(12, 74);
            this.grpPos.Name = "grpPos";
            this.grpPos.Size = new System.Drawing.Size(476, 170);
            this.grpPos.TabIndex = 2;
            this.grpPos.TabStop = false;
            this.grpPos.Text = "位置参数（清洗坐标，mm）";
            //
            // lblHoldDelay
            //
            this.lblHoldDelay.AutoSize = false;
            this.lblHoldDelay.BackColor = System.Drawing.Color.Transparent;
            this.lblHoldDelay.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblHoldDelay.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblHoldDelay.Location = new System.Drawing.Point(16, 28);
            this.lblHoldDelay.Name = "lblHoldDelay";
            this.lblHoldDelay.Size = new System.Drawing.Size(216, 24);
            this.lblHoldDelay.TabIndex = 0;
            this.lblHoldDelay.Text = "清洗延时（夹针→拔针，s）";
            this.lblHoldDelay.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numHoldDelay
            //
            this.numHoldDelay.BackColor = System.Drawing.Color.White;
            this.numHoldDelay.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numHoldDelay.ButtonFreeText.Checked = true;
            this.numHoldDelay.DisplayFormat = "0.00";
            this.numHoldDelay.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numHoldDelay.ForeColor = System.Drawing.Color.Black;
            this.numHoldDelay.FreeTextEntryMode = true;
            this.numHoldDelay.Increment = 0.1D;
            this.numHoldDelay.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numHoldDelay.Location = new System.Drawing.Point(238, 28);
            this.numHoldDelay.MaxValue = 60D;
            this.numHoldDelay.MinValue = 0D;
            this.numHoldDelay.Name = "numHoldDelay";
            this.numHoldDelay.Size = new System.Drawing.Size(100, 27);
            this.numHoldDelay.TabIndex = 0;
            this.numHoldDelay.Value = 1D;
            //
            // lblSignalCount
            //
            this.lblSignalCount.AutoSize = false;
            this.lblSignalCount.BackColor = System.Drawing.Color.Transparent;
            this.lblSignalCount.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblSignalCount.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblSignalCount.Location = new System.Drawing.Point(16, 58);
            this.lblSignalCount.Name = "lblSignalCount";
            this.lblSignalCount.Size = new System.Drawing.Size(216, 24);
            this.lblSignalCount.TabIndex = 0;
            this.lblSignalCount.Text = "擦洗信号次数（够几次停电机）";
            this.lblSignalCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numSignalCount
            //
            this.numSignalCount.BackColor = System.Drawing.Color.White;
            this.numSignalCount.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numSignalCount.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numSignalCount.ForeColor = System.Drawing.Color.Black;
            this.numSignalCount.Location = new System.Drawing.Point(238, 58);
            this.numSignalCount.MaxValue = 999;
            this.numSignalCount.MinValue = 0;
            this.numSignalCount.Name = "numSignalCount";
            this.numSignalCount.ShowUpDown = true;
            this.numSignalCount.Size = new System.Drawing.Size(100, 27);
            this.numSignalCount.TabIndex = 0;
            this.numSignalCount.Value = 3;
            //
            // lblMotorSpeed
            //
            this.lblMotorSpeed.AutoSize = false;
            this.lblMotorSpeed.BackColor = System.Drawing.Color.Transparent;
            this.lblMotorSpeed.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblMotorSpeed.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblMotorSpeed.Location = new System.Drawing.Point(16, 88);
            this.lblMotorSpeed.Name = "lblMotorSpeed";
            this.lblMotorSpeed.Size = new System.Drawing.Size(216, 24);
            this.lblMotorSpeed.TabIndex = 0;
            this.lblMotorSpeed.Text = "擦洗电机速度（R 轴，单位/秒）";
            this.lblMotorSpeed.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numMotorSpeed
            //
            this.numMotorSpeed.BackColor = System.Drawing.Color.White;
            this.numMotorSpeed.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numMotorSpeed.ButtonFreeText.Checked = true;
            this.numMotorSpeed.DisplayFormat = "0.0";
            this.numMotorSpeed.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numMotorSpeed.ForeColor = System.Drawing.Color.Black;
            this.numMotorSpeed.FreeTextEntryMode = true;
            this.numMotorSpeed.Increment = 1D;
            this.numMotorSpeed.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numMotorSpeed.Location = new System.Drawing.Point(238, 88);
            this.numMotorSpeed.MaxValue = 9999D;
            this.numMotorSpeed.MinValue = 0.1D;
            this.numMotorSpeed.Name = "numMotorSpeed";
            this.numMotorSpeed.Size = new System.Drawing.Size(100, 27);
            this.numMotorSpeed.TabIndex = 0;
            this.numMotorSpeed.Value = 20D;
            //
            // lblCylWait
            //
            this.lblCylWait.AutoSize = false;
            this.lblCylWait.BackColor = System.Drawing.Color.Transparent;
            this.lblCylWait.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblCylWait.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblCylWait.Location = new System.Drawing.Point(16, 118);
            this.lblCylWait.Name = "lblCylWait";
            this.lblCylWait.Size = new System.Drawing.Size(216, 24);
            this.lblCylWait.TabIndex = 0;
            this.lblCylWait.Text = "气缸动作后等待（s）";
            this.lblCylWait.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numCylWait
            //
            this.numCylWait.BackColor = System.Drawing.Color.White;
            this.numCylWait.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numCylWait.ButtonFreeText.Checked = true;
            this.numCylWait.DisplayFormat = "0.00";
            this.numCylWait.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numCylWait.ForeColor = System.Drawing.Color.Black;
            this.numCylWait.FreeTextEntryMode = true;
            this.numCylWait.Increment = 0.05D;
            this.numCylWait.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numCylWait.Location = new System.Drawing.Point(238, 118);
            this.numCylWait.MaxValue = 10D;
            this.numCylWait.MinValue = 0D;
            this.numCylWait.Name = "numCylWait";
            this.numCylWait.Size = new System.Drawing.Size(100, 27);
            this.numCylWait.TabIndex = 0;
            this.numCylWait.Value = 0.3D;
            //
            // lblInPosWait
            //
            this.lblInPosWait.AutoSize = false;
            this.lblInPosWait.BackColor = System.Drawing.Color.Transparent;
            this.lblInPosWait.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblInPosWait.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblInPosWait.Location = new System.Drawing.Point(16, 148);
            this.lblInPosWait.Name = "lblInPosWait";
            this.lblInPosWait.Size = new System.Drawing.Size(216, 24);
            this.lblInPosWait.TabIndex = 0;
            this.lblInPosWait.Text = "轴到位后等待（s）";
            this.lblInPosWait.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numInPosWait
            //
            this.numInPosWait.BackColor = System.Drawing.Color.White;
            this.numInPosWait.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numInPosWait.ButtonFreeText.Checked = true;
            this.numInPosWait.DisplayFormat = "0.00";
            this.numInPosWait.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numInPosWait.ForeColor = System.Drawing.Color.Black;
            this.numInPosWait.FreeTextEntryMode = true;
            this.numInPosWait.Increment = 0.05D;
            this.numInPosWait.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numInPosWait.Location = new System.Drawing.Point(238, 148);
            this.numInPosWait.MaxValue = 10D;
            this.numInPosWait.MinValue = 0D;
            this.numInPosWait.Name = "numInPosWait";
            this.numInPosWait.Size = new System.Drawing.Size(100, 27);
            this.numInPosWait.TabIndex = 0;
            this.numInPosWait.Value = 0.1D;
            //
            // lblStepTimeout
            //
            this.lblStepTimeout.AutoSize = false;
            this.lblStepTimeout.BackColor = System.Drawing.Color.Transparent;
            this.lblStepTimeout.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblStepTimeout.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblStepTimeout.Location = new System.Drawing.Point(16, 178);
            this.lblStepTimeout.Name = "lblStepTimeout";
            this.lblStepTimeout.Size = new System.Drawing.Size(216, 24);
            this.lblStepTimeout.TabIndex = 0;
            this.lblStepTimeout.Text = "单步超时（s）";
            this.lblStepTimeout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numStepTimeout
            //
            this.numStepTimeout.BackColor = System.Drawing.Color.White;
            this.numStepTimeout.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numStepTimeout.ButtonFreeText.Checked = true;
            this.numStepTimeout.DisplayFormat = "0.0";
            this.numStepTimeout.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numStepTimeout.ForeColor = System.Drawing.Color.Black;
            this.numStepTimeout.FreeTextEntryMode = true;
            this.numStepTimeout.Increment = 1D;
            this.numStepTimeout.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numStepTimeout.Location = new System.Drawing.Point(238, 178);
            this.numStepTimeout.MaxValue = 600D;
            this.numStepTimeout.MinValue = 1D;
            this.numStepTimeout.Name = "numStepTimeout";
            this.numStepTimeout.Size = new System.Drawing.Size(100, 27);
            this.numStepTimeout.TabIndex = 0;
            this.numStepTimeout.Value = 15D;
            //
            // lblEveryN
            //
            this.lblEveryN.AutoSize = false;
            this.lblEveryN.BackColor = System.Drawing.Color.Transparent;
            this.lblEveryN.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblEveryN.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblEveryN.Location = new System.Drawing.Point(16, 208);
            this.lblEveryN.Name = "lblEveryN";
            this.lblEveryN.Size = new System.Drawing.Size(216, 24);
            this.lblEveryN.TabIndex = 0;
            this.lblEveryN.Text = "每 N 次申请洗 1 次";
            this.lblEveryN.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numEveryN
            //
            this.numEveryN.BackColor = System.Drawing.Color.White;
            this.numEveryN.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numEveryN.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numEveryN.ForeColor = System.Drawing.Color.Black;
            this.numEveryN.Location = new System.Drawing.Point(238, 208);
            this.numEveryN.MaxValue = 999;
            this.numEveryN.MinValue = 1;
            this.numEveryN.Name = "numEveryN";
            this.numEveryN.ShowUpDown = true;
            this.numEveryN.Size = new System.Drawing.Size(100, 27);
            this.numEveryN.TabIndex = 0;
            this.numEveryN.Value = 1;
            //
            // lblEveryNTip
            //
            this.lblEveryNTip.AutoSize = false;
            this.lblEveryNTip.BackColor = System.Drawing.Color.Transparent;
            this.lblEveryNTip.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblEveryNTip.ForeColor = System.Drawing.Color.DimGray;
            this.lblEveryNTip.Location = new System.Drawing.Point(344, 210);
            this.lblEveryNTip.Name = "lblEveryNTip";
            this.lblEveryNTip.Size = new System.Drawing.Size(120, 22);
            this.lblEveryNTip.TabIndex = 0;
            this.lblEveryNTip.Text = "（1 = 每次都洗）";
            this.lblEveryNTip.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // chkCylSensor
            //
            this.chkCylSensor.BackColor = System.Drawing.Color.Transparent;
            this.chkCylSensor.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.chkCylSensor.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.chkCylSensor.Location = new System.Drawing.Point(16, 246);
            this.chkCylSensor.Name = "chkCylSensor";
            this.chkCylSensor.Size = new System.Drawing.Size(444, 24);
            this.chkCylSensor.TabIndex = 0;
            this.chkCylSensor.Text = "擦洗气缸带磁性开关（原点 / 动点到位判断）";
            this.chkCylSensor.UseVisualStyleBackColor = true;
            //
            // chkCylReverse
            //
            this.chkCylReverse.BackColor = System.Drawing.Color.Transparent;
            this.chkCylReverse.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.chkCylReverse.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.chkCylReverse.Location = new System.Drawing.Point(16, 274);
            this.chkCylReverse.Name = "chkCylReverse";
            this.chkCylReverse.Size = new System.Drawing.Size(444, 24);
            this.chkCylReverse.TabIndex = 0;
            this.chkCylReverse.Text = "气缸开合取反（勾选 = 动点是「打开」，缩回是「闭合」）";
            this.chkCylReverse.UseVisualStyleBackColor = true;
            //
            // chkCheckTaught
            //
            this.chkCheckTaught.BackColor = System.Drawing.Color.Transparent;
            this.chkCheckTaught.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.chkCheckTaught.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.chkCheckTaught.Location = new System.Drawing.Point(16, 302);
            this.chkCheckTaught.Name = "chkCheckTaught";
            this.chkCheckTaught.Size = new System.Drawing.Size(444, 24);
            this.chkCheckTaught.TabIndex = 0;
            this.chkCheckTaught.Text = "未示教保护（清洗 X/Y/Z 全为 0 时拒绝动作）";
            this.chkCheckTaught.UseVisualStyleBackColor = true;
            //
            // chkMotorReverse
            //
            this.chkMotorReverse.BackColor = System.Drawing.Color.Transparent;
            this.chkMotorReverse.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.chkMotorReverse.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.chkMotorReverse.Location = new System.Drawing.Point(16, 330);
            this.chkMotorReverse.Name = "chkMotorReverse";
            this.chkMotorReverse.Size = new System.Drawing.Size(444, 24);
            this.chkMotorReverse.TabIndex = 0;
            this.chkMotorReverse.Text = "擦洗电机反转（布卷错方向时勾选）";
            this.chkMotorReverse.UseVisualStyleBackColor = true;
            //
            // btnSave
            //
            this.btnSave.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(16, 366);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 34);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "保存参数";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btn_Save_Click);
            //
            // btnReload
            //
            this.btnReload.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnReload.Location = new System.Drawing.Point(134, 366);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(110, 34);
            this.btnReload.TabIndex = 0;
            this.btnReload.Text = "重新加载";
            this.btnReload.UseVisualStyleBackColor = true;
            this.btnReload.Click += new System.EventHandler(this.btn_Reload_Click);
            //
            // btnRefresh
            //
            this.btnRefresh.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnRefresh.Location = new System.Drawing.Point(252, 366);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 34);
            this.btnRefresh.TabIndex = 0;
            this.btnRefresh.Text = "刷新参数";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            //
            // grpCraft
            //
            this.grpCraft.BackColor = System.Drawing.Color.White;
            this.grpCraft.Controls.Add(this.lblHoldDelay);
            this.grpCraft.Controls.Add(this.numHoldDelay);
            this.grpCraft.Controls.Add(this.lblSignalCount);
            this.grpCraft.Controls.Add(this.numSignalCount);
            this.grpCraft.Controls.Add(this.lblMotorSpeed);
            this.grpCraft.Controls.Add(this.numMotorSpeed);
            this.grpCraft.Controls.Add(this.lblCylWait);
            this.grpCraft.Controls.Add(this.numCylWait);
            this.grpCraft.Controls.Add(this.lblInPosWait);
            this.grpCraft.Controls.Add(this.numInPosWait);
            this.grpCraft.Controls.Add(this.lblStepTimeout);
            this.grpCraft.Controls.Add(this.numStepTimeout);
            this.grpCraft.Controls.Add(this.lblEveryN);
            this.grpCraft.Controls.Add(this.numEveryN);
            this.grpCraft.Controls.Add(this.lblEveryNTip);
            this.grpCraft.Controls.Add(this.chkCylSensor);
            this.grpCraft.Controls.Add(this.chkCylReverse);
            this.grpCraft.Controls.Add(this.chkCheckTaught);
            this.grpCraft.Controls.Add(this.chkMotorReverse);
            this.grpCraft.Controls.Add(this.btnSave);
            this.grpCraft.Controls.Add(this.btnReload);
            this.grpCraft.Controls.Add(this.btnRefresh);
            this.grpCraft.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpCraft.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.grpCraft.Location = new System.Drawing.Point(12, 252);
            this.grpCraft.Name = "grpCraft";
            this.grpCraft.Size = new System.Drawing.Size(476, 424);
            this.grpCraft.TabIndex = 3;
            this.grpCraft.TabStop = false;
            this.grpCraft.Text = "工艺参数（清洗时序）";
            //
            // btnRun
            //
            this.btnRun.BackColor = System.Drawing.Color.FromArgb(146, 208, 80);
            this.btnRun.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.btnRun.Location = new System.Drawing.Point(18, 26);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(180, 46);
            this.btnRun.TabIndex = 0;
            this.btnRun.Text = "一键清洗";
            this.btnRun.UseVisualStyleBackColor = false;
            this.btnRun.Click += new System.EventHandler(this.btn_Run_Click);
            //
            // btnAbort
            //
            this.btnAbort.BackColor = System.Drawing.Color.FromArgb(255, 192, 128);
            this.btnAbort.Enabled = false;
            this.btnAbort.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnAbort.Location = new System.Drawing.Point(206, 26);
            this.btnAbort.Name = "btnAbort";
            this.btnAbort.Size = new System.Drawing.Size(130, 46);
            this.btnAbort.TabIndex = 0;
            this.btnAbort.Text = "中止（收尾）";
            this.btnAbort.UseVisualStyleBackColor = false;
            this.btnAbort.Click += new System.EventHandler(this.btn_Abort_Click);
            //
            // btnReset
            //
            this.btnReset.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnReset.Location = new System.Drawing.Point(344, 26);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(120, 46);
            this.btnReset.TabIndex = 0;
            this.btnReset.Text = "复位状态";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btn_Reset_Click);
            //
            // lblStepCap
            //
            this.lblStepCap.AutoSize = false;
            this.lblStepCap.BackColor = System.Drawing.Color.Transparent;
            this.lblStepCap.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblStepCap.ForeColor = System.Drawing.Color.FromArgb(26, 52, 84);
            this.lblStepCap.Location = new System.Drawing.Point(18, 84);
            this.lblStepCap.Name = "lblStepCap";
            this.lblStepCap.Size = new System.Drawing.Size(84, 22);
            this.lblStepCap.TabIndex = 0;
            this.lblStepCap.Text = "当前步骤";
            this.lblStepCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblStep
            //
            this.lblStep.AutoSize = false;
            this.lblStep.BackColor = System.Drawing.Color.Transparent;
            this.lblStep.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblStep.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblStep.Location = new System.Drawing.Point(108, 84);
            this.lblStep.Name = "lblStep";
            this.lblStep.Size = new System.Drawing.Size(362, 36);
            this.lblStep.TabIndex = 0;
            this.lblStep.Text = "空闲";
            this.lblStep.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblLoopCap
            //
            this.lblLoopCap.AutoSize = false;
            this.lblLoopCap.BackColor = System.Drawing.Color.Transparent;
            this.lblLoopCap.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblLoopCap.ForeColor = System.Drawing.Color.FromArgb(26, 52, 84);
            this.lblLoopCap.Location = new System.Drawing.Point(18, 122);
            this.lblLoopCap.Name = "lblLoopCap";
            this.lblLoopCap.Size = new System.Drawing.Size(84, 22);
            this.lblLoopCap.TabIndex = 0;
            this.lblLoopCap.Text = "擦洗信号";
            this.lblLoopCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblLoop
            //
            this.lblLoop.AutoSize = false;
            this.lblLoop.BackColor = System.Drawing.Color.Transparent;
            this.lblLoop.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLoop.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblLoop.Location = new System.Drawing.Point(108, 122);
            this.lblLoop.Name = "lblLoop";
            this.lblLoop.Size = new System.Drawing.Size(362, 22);
            this.lblLoop.TabIndex = 0;
            this.lblLoop.Text = "0 / 0";
            this.lblLoop.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblElapsedCap
            //
            this.lblElapsedCap.AutoSize = false;
            this.lblElapsedCap.BackColor = System.Drawing.Color.Transparent;
            this.lblElapsedCap.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblElapsedCap.ForeColor = System.Drawing.Color.FromArgb(26, 52, 84);
            this.lblElapsedCap.Location = new System.Drawing.Point(18, 144);
            this.lblElapsedCap.Name = "lblElapsedCap";
            this.lblElapsedCap.Size = new System.Drawing.Size(84, 22);
            this.lblElapsedCap.TabIndex = 0;
            this.lblElapsedCap.Text = "耗时";
            this.lblElapsedCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblElapsed
            //
            this.lblElapsed.AutoSize = false;
            this.lblElapsed.BackColor = System.Drawing.Color.Transparent;
            this.lblElapsed.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblElapsed.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblElapsed.Location = new System.Drawing.Point(108, 144);
            this.lblElapsed.Name = "lblElapsed";
            this.lblElapsed.Size = new System.Drawing.Size(362, 22);
            this.lblElapsed.TabIndex = 0;
            this.lblElapsed.Text = "0.0 s";
            this.lblElapsed.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblResultCap
            //
            this.lblResultCap.AutoSize = false;
            this.lblResultCap.BackColor = System.Drawing.Color.Transparent;
            this.lblResultCap.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultCap.ForeColor = System.Drawing.Color.FromArgb(26, 52, 84);
            this.lblResultCap.Location = new System.Drawing.Point(18, 166);
            this.lblResultCap.Name = "lblResultCap";
            this.lblResultCap.Size = new System.Drawing.Size(84, 22);
            this.lblResultCap.TabIndex = 0;
            this.lblResultCap.Text = "上次结果";
            this.lblResultCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblResult
            //
            this.lblResult.AutoSize = false;
            this.lblResult.BackColor = System.Drawing.Color.Transparent;
            this.lblResult.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblResult.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblResult.Location = new System.Drawing.Point(108, 166);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(362, 22);
            this.lblResult.TabIndex = 0;
            this.lblResult.Text = "—";
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblMsgCap
            //
            this.lblMsgCap.AutoSize = false;
            this.lblMsgCap.BackColor = System.Drawing.Color.Transparent;
            this.lblMsgCap.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblMsgCap.ForeColor = System.Drawing.Color.FromArgb(26, 52, 84);
            this.lblMsgCap.Location = new System.Drawing.Point(18, 188);
            this.lblMsgCap.Name = "lblMsgCap";
            this.lblMsgCap.Size = new System.Drawing.Size(84, 22);
            this.lblMsgCap.TabIndex = 0;
            this.lblMsgCap.Text = "消息";
            this.lblMsgCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblMsg
            //
            this.lblMsg.AutoSize = false;
            this.lblMsg.BackColor = System.Drawing.Color.Transparent;
            this.lblMsg.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblMsg.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblMsg.Location = new System.Drawing.Point(108, 188);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(362, 38);
            this.lblMsg.TabIndex = 0;
            this.lblMsg.Text = "未开始";
            this.lblMsg.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // grpRun
            //
            this.grpRun.BackColor = System.Drawing.Color.White;
            this.grpRun.Controls.Add(this.btnRun);
            this.grpRun.Controls.Add(this.btnAbort);
            this.grpRun.Controls.Add(this.btnReset);
            this.grpRun.Controls.Add(this.lblStepCap);
            this.grpRun.Controls.Add(this.lblStep);
            this.grpRun.Controls.Add(this.lblLoopCap);
            this.grpRun.Controls.Add(this.lblLoop);
            this.grpRun.Controls.Add(this.lblElapsedCap);
            this.grpRun.Controls.Add(this.lblElapsed);
            this.grpRun.Controls.Add(this.lblResultCap);
            this.grpRun.Controls.Add(this.lblResult);
            this.grpRun.Controls.Add(this.lblMsgCap);
            this.grpRun.Controls.Add(this.lblMsg);
            this.grpRun.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpRun.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.grpRun.Location = new System.Drawing.Point(500, 74);
            this.grpRun.Name = "grpRun";
            this.grpRun.Size = new System.Drawing.Size(484, 240);
            this.grpRun.TabIndex = 4;
            this.grpRun.TabStop = false;
            this.grpRun.Text = "手动一键运动（线程调用已有清洗流程 Logic_NeedleClean）";
            //
            // lblAxisXCap
            //
            this.lblAxisXCap.AutoSize = false;
            this.lblAxisXCap.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisXCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblAxisXCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblAxisXCap.Location = new System.Drawing.Point(18, 26);
            this.lblAxisXCap.Name = "lblAxisXCap";
            this.lblAxisXCap.Size = new System.Drawing.Size(170, 22);
            this.lblAxisXCap.TabIndex = 0;
            this.lblAxisXCap.Text = "X 轴";
            this.lblAxisXCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosX
            //
            this.lblPosX.AutoSize = false;
            this.lblPosX.BackColor = System.Drawing.Color.Transparent;
            this.lblPosX.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblPosX.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosX.Location = new System.Drawing.Point(196, 26);
            this.lblPosX.Name = "lblPosX";
            this.lblPosX.Size = new System.Drawing.Size(110, 22);
            this.lblPosX.TabIndex = 0;
            this.lblPosX.Text = "0.000";
            this.lblPosX.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAxisYCap
            //
            this.lblAxisYCap.AutoSize = false;
            this.lblAxisYCap.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisYCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblAxisYCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblAxisYCap.Location = new System.Drawing.Point(18, 56);
            this.lblAxisYCap.Name = "lblAxisYCap";
            this.lblAxisYCap.Size = new System.Drawing.Size(170, 22);
            this.lblAxisYCap.TabIndex = 0;
            this.lblAxisYCap.Text = "Y 轴";
            this.lblAxisYCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosY
            //
            this.lblPosY.AutoSize = false;
            this.lblPosY.BackColor = System.Drawing.Color.Transparent;
            this.lblPosY.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblPosY.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosY.Location = new System.Drawing.Point(196, 56);
            this.lblPosY.Name = "lblPosY";
            this.lblPosY.Size = new System.Drawing.Size(110, 22);
            this.lblPosY.TabIndex = 0;
            this.lblPosY.Text = "0.000";
            this.lblPosY.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAxisZCap
            //
            this.lblAxisZCap.AutoSize = false;
            this.lblAxisZCap.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisZCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblAxisZCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblAxisZCap.Location = new System.Drawing.Point(18, 86);
            this.lblAxisZCap.Name = "lblAxisZCap";
            this.lblAxisZCap.Size = new System.Drawing.Size(170, 22);
            this.lblAxisZCap.TabIndex = 0;
            this.lblAxisZCap.Text = "Z 轴";
            this.lblAxisZCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosZ
            //
            this.lblPosZ.AutoSize = false;
            this.lblPosZ.BackColor = System.Drawing.Color.Transparent;
            this.lblPosZ.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblPosZ.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosZ.Location = new System.Drawing.Point(196, 86);
            this.lblPosZ.Name = "lblPosZ";
            this.lblPosZ.Size = new System.Drawing.Size(110, 22);
            this.lblPosZ.TabIndex = 0;
            this.lblPosZ.Text = "0.000";
            this.lblPosZ.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAxisRCap
            //
            this.lblAxisRCap.AutoSize = false;
            this.lblAxisRCap.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisRCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblAxisRCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblAxisRCap.Location = new System.Drawing.Point(18, 116);
            this.lblAxisRCap.Name = "lblAxisRCap";
            this.lblAxisRCap.Size = new System.Drawing.Size(170, 22);
            this.lblAxisRCap.TabIndex = 0;
            this.lblAxisRCap.Text = "R 轴（擦洗电机）";
            this.lblAxisRCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosR
            //
            this.lblPosR.AutoSize = false;
            this.lblPosR.BackColor = System.Drawing.Color.Transparent;
            this.lblPosR.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblPosR.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosR.Location = new System.Drawing.Point(196, 116);
            this.lblPosR.Name = "lblPosR";
            this.lblPosR.Size = new System.Drawing.Size(110, 22);
            this.lblPosR.TabIndex = 0;
            this.lblPosR.Text = "0.000";
            this.lblPosR.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblCylMCap
            //
            this.lblCylMCap.AutoSize = false;
            this.lblCylMCap.BackColor = System.Drawing.Color.Transparent;
            this.lblCylMCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblCylMCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblCylMCap.Location = new System.Drawing.Point(18, 152);
            this.lblCylMCap.Name = "lblCylMCap";
            this.lblCylMCap.Size = new System.Drawing.Size(100, 22);
            this.lblCylMCap.TabIndex = 0;
            this.lblCylMCap.Text = "擦洗气缸 动点";
            this.lblCylMCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lampCylM
            //
            this.lampCylM.BackColor = System.Drawing.Color.Gray;
            this.lampCylM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lampCylM.Location = new System.Drawing.Point(124, 156);
            this.lampCylM.Name = "lampCylM";
            this.lampCylM.Size = new System.Drawing.Size(14, 14);
            this.lampCylM.TabIndex = 0;
            //
            // lblCylOCap
            //
            this.lblCylOCap.AutoSize = false;
            this.lblCylOCap.BackColor = System.Drawing.Color.Transparent;
            this.lblCylOCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblCylOCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblCylOCap.Location = new System.Drawing.Point(176, 152);
            this.lblCylOCap.Name = "lblCylOCap";
            this.lblCylOCap.Size = new System.Drawing.Size(50, 22);
            this.lblCylOCap.TabIndex = 0;
            this.lblCylOCap.Text = "原点";
            this.lblCylOCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lampCylO
            //
            this.lampCylO.BackColor = System.Drawing.Color.Gray;
            this.lampCylO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lampCylO.Location = new System.Drawing.Point(228, 156);
            this.lampCylO.Name = "lampCylO";
            this.lampCylO.Size = new System.Drawing.Size(14, 14);
            this.lampCylO.TabIndex = 0;
            //
            // lblSignalCap
            //
            this.lblSignalCap.AutoSize = false;
            this.lblSignalCap.BackColor = System.Drawing.Color.Transparent;
            this.lblSignalCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblSignalCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblSignalCap.Location = new System.Drawing.Point(18, 188);
            this.lblSignalCap.Name = "lblSignalCap";
            this.lblSignalCap.Size = new System.Drawing.Size(100, 22);
            this.lblSignalCap.TabIndex = 0;
            this.lblSignalCap.Text = "擦洗信号（计长）";
            this.lblSignalCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lampSignal
            //
            this.lampSignal.BackColor = System.Drawing.Color.Gray;
            this.lampSignal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lampSignal.Location = new System.Drawing.Point(124, 192);
            this.lampSignal.Name = "lampSignal";
            this.lampSignal.Size = new System.Drawing.Size(14, 14);
            this.lampSignal.TabIndex = 0;
            //
            // lblSignalTip
            //
            this.lblSignalTip.AutoSize = false;
            this.lblSignalTip.BackColor = System.Drawing.Color.Transparent;
            this.lblSignalTip.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblSignalTip.ForeColor = System.Drawing.Color.DimGray;
            this.lblSignalTip.Location = new System.Drawing.Point(150, 188);
            this.lblSignalTip.Name = "lblSignalTip";
            this.lblSignalTip.Size = new System.Drawing.Size(300, 22);
            this.lblSignalTip.TabIndex = 0;
            this.lblSignalTip.Text = "（电机每过一个标记闪一次）";
            this.lblSignalTip.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblOutGlueCap
            //
            this.lblOutGlueCap.AutoSize = false;
            this.lblOutGlueCap.BackColor = System.Drawing.Color.Transparent;
            this.lblOutGlueCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblOutGlueCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblOutGlueCap.Location = new System.Drawing.Point(18, 222);
            this.lblOutGlueCap.Name = "lblOutGlueCap";
            this.lblOutGlueCap.Size = new System.Drawing.Size(100, 22);
            this.lblOutGlueCap.TabIndex = 0;
            this.lblOutGlueCap.Text = "出胶输出";
            this.lblOutGlueCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lampOutGlue
            //
            this.lampOutGlue.BackColor = System.Drawing.Color.Gray;
            this.lampOutGlue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lampOutGlue.Location = new System.Drawing.Point(124, 226);
            this.lampOutGlue.Name = "lampOutGlue";
            this.lampOutGlue.Size = new System.Drawing.Size(14, 14);
            this.lampOutGlue.TabIndex = 0;
            //
            // lblOutGlueTip
            //
            this.lblOutGlueTip.AutoSize = false;
            this.lblOutGlueTip.BackColor = System.Drawing.Color.Transparent;
            this.lblOutGlueTip.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblOutGlueTip.ForeColor = System.Drawing.Color.DimGray;
            this.lblOutGlueTip.Location = new System.Drawing.Point(150, 222);
            this.lblOutGlueTip.Name = "lblOutGlueTip";
            this.lblOutGlueTip.Size = new System.Drawing.Size(300, 22);
            this.lblOutGlueTip.TabIndex = 0;
            this.lblOutGlueTip.Text = "（清洗全过程强制关闭）";
            this.lblOutGlueTip.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblStatNote
            //
            this.lblStatNote.AutoSize = false;
            this.lblStatNote.BackColor = System.Drawing.Color.Transparent;
            this.lblStatNote.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblStatNote.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatNote.Location = new System.Drawing.Point(18, 262);
            this.lblStatNote.Name = "lblStatNote";
            this.lblStatNote.Size = new System.Drawing.Size(456, 60);
            this.lblStatNote.TabIndex = 0;
            this.lblStatNote.Text = "说明：位置参数→StationPara.ini（也是工位示教值），工艺参数→NeedlePara.ini；\r\n【移动】/【取当前】只动轴不改参数；流程运行中禁止切工位（先中止或等结束）。";
            this.lblStatNote.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // grpStat
            //
            this.grpStat.BackColor = System.Drawing.Color.White;
            this.grpStat.Controls.Add(this.lblAxisXCap);
            this.grpStat.Controls.Add(this.lblPosX);
            this.grpStat.Controls.Add(this.lblAxisYCap);
            this.grpStat.Controls.Add(this.lblPosY);
            this.grpStat.Controls.Add(this.lblAxisZCap);
            this.grpStat.Controls.Add(this.lblPosZ);
            this.grpStat.Controls.Add(this.lblAxisRCap);
            this.grpStat.Controls.Add(this.lblPosR);
            this.grpStat.Controls.Add(this.lblCylMCap);
            this.grpStat.Controls.Add(this.lampCylM);
            this.grpStat.Controls.Add(this.lblCylOCap);
            this.grpStat.Controls.Add(this.lampCylO);
            this.grpStat.Controls.Add(this.lblSignalCap);
            this.grpStat.Controls.Add(this.lampSignal);
            this.grpStat.Controls.Add(this.lblSignalTip);
            this.grpStat.Controls.Add(this.lblOutGlueCap);
            this.grpStat.Controls.Add(this.lampOutGlue);
            this.grpStat.Controls.Add(this.lblOutGlueTip);
            this.grpStat.Controls.Add(this.lblStatNote);
            this.grpStat.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpStat.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.grpStat.Location = new System.Drawing.Point(500, 322);
            this.grpStat.Name = "grpStat";
            this.grpStat.Size = new System.Drawing.Size(484, 340);
            this.grpStat.TabIndex = 5;
            this.grpStat.TabStop = false;
            this.grpStat.Text = "实时状态";
            //
            // pnlAxis
            //
            this.pnlAxis.BackColor = System.Drawing.Color.White;
            this.pnlAxis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAxis.Controls.Add(this.lblAxisPlaceholder);
            this.pnlAxis.Location = new System.Drawing.Point(996, 74);
            this.pnlAxis.Name = "pnlAxis";
            this.pnlAxis.Size = new System.Drawing.Size(284, 452);
            this.pnlAxis.TabIndex = 6;
            //
            // lblAxisPlaceholder
            //
            this.lblAxisPlaceholder.AutoSize = false;
            this.lblAxisPlaceholder.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisPlaceholder.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblAxisPlaceholder.ForeColor = System.Drawing.Color.DimGray;
            this.lblAxisPlaceholder.Location = new System.Drawing.Point(14, 14);
            this.lblAxisPlaceholder.Name = "lblAxisPlaceholder";
            this.lblAxisPlaceholder.Size = new System.Drawing.Size(260, 24);
            this.lblAxisPlaceholder.TabIndex = 0;
            this.lblAxisPlaceholder.Text = "（轴操作窗口：运行时载入）";
            this.lblAxisPlaceholder.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlCyl
            //
            this.pnlCyl.BackColor = System.Drawing.Color.White;
            this.pnlCyl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCyl.Controls.Add(this.lblCylPlaceholder);
            this.pnlCyl.Location = new System.Drawing.Point(996, 534);
            this.pnlCyl.Name = "pnlCyl";
            this.pnlCyl.Size = new System.Drawing.Size(284, 130);
            this.pnlCyl.TabIndex = 7;
            //
            // lblCylPlaceholder
            //
            this.lblCylPlaceholder.AutoSize = false;
            this.lblCylPlaceholder.BackColor = System.Drawing.Color.Transparent;
            this.lblCylPlaceholder.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblCylPlaceholder.ForeColor = System.Drawing.Color.DimGray;
            this.lblCylPlaceholder.Location = new System.Drawing.Point(14, 14);
            this.lblCylPlaceholder.Name = "lblCylPlaceholder";
            this.lblCylPlaceholder.Size = new System.Drawing.Size(260, 24);
            this.lblCylPlaceholder.TabIndex = 0;
            this.lblCylPlaceholder.Text = "（擦洗气缸窗口：运行时载入）";
            this.lblCylPlaceholder.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAxisTip
            //
            this.lblAxisTip.AutoSize = false;
            this.lblAxisTip.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisTip.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblAxisTip.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblAxisTip.Location = new System.Drawing.Point(1292, 74);
            this.lblAxisTip.Name = "lblAxisTip";
            this.lblAxisTip.Size = new System.Drawing.Size(210, 22);
            this.lblAxisTip.TabIndex = 8;
            this.lblAxisTip.Text = "本工位轴手动操作";
            this.lblAxisTip.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblNote
            //
            this.lblNote.AutoSize = false;
            this.lblNote.BackColor = System.Drawing.Color.Transparent;
            this.lblNote.Font = new System.Drawing.Font("微软雅黑", 8F);
            this.lblNote.ForeColor = System.Drawing.Color.DimGray;
            this.lblNote.Location = new System.Drawing.Point(1292, 100);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(210, 574);
            this.lblNote.TabIndex = 9;
            this.lblNote.Text = "操作步骤\r\n1) 顶部三个按钮选工位\r\n2) 轴窗把 Z 抬到安全高度\r\n3) 对齐擦洗块，X/Y 点【取当前】\r\n4) 下探到清洗深度，Z 点【取当前】\r\n5) 【保存参数】→【一键清洗】\r\n\r\n清洗流程（Logic_NeedleClean）\r\nStep0  入口检查\r\nStep1  擦洗气缸打开\r\nStep2  等气缸打开到位\r\nStep3  X/Y 到清洗位\r\nStep4  等 X/Y 到位\r\nStep5  Z 下降到清洗位\r\nStep6  等 Z 到位\r\nStep7  擦洗气缸闭合\r\nStep8  等气缸闭合到位\r\nStep9  清洗延时\r\nStep10  Z 抬到安全高度\r\nStep11  等 Z 抬到位\r\nStep12  擦洗气缸打开\r\nStep13  等缸开→启动电机\r\nStep14  电机转、数擦洗信号\r\nStep15  等电机停稳\r\nStep20  正常结束\r\nStep50  异常收尾（超时/中止）\r\nStep51  等 Z 抬起→回空闲\r\n\r\n注意\r\n· 清洗延时：夹住后停多久再拔\r\n· 信号次数 0 = 不转电机\r\n· 越洗越脏 → 勾「擦洗电机反转」\r\n· 老不结束 → 加大「单步超时」\r\n  （要大于两个擦洗信号的间隔）\r\n· 改完记得保存；不保存时\r\n  【一键清洗】也先用界面上的值\r\n· 方向接反 → 勾「气缸开合取反」";
            this.lblNote.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            ((System.ComponentModel.ISupportInitialize)(this.numCleanX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCleanY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCleanZ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSafeZ)).EndInit();
            this.grpPos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numHoldDelay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSignalCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMotorSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCylWait)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInPosWait)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStepTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEveryN)).EndInit();
            this.grpCraft.ResumeLayout(false);
            this.grpRun.ResumeLayout(false);
            this.grpStat.ResumeLayout(false);
            this.pnlAxis.ResumeLayout(false);
            this.pnlCyl.ResumeLayout(false);

            //
            // Form_NeedleCleanPara
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(243, 248, 253);
            this.ClientSize = new System.Drawing.Size(1514, 686);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.btnStA3);
            this.Controls.Add(this.btnStA6);
            this.Controls.Add(this.btnStB6);
            this.Controls.Add(this.grpPos);
            this.Controls.Add(this.grpCraft);
            this.Controls.Add(this.grpRun);
            this.Controls.Add(this.grpStat);
            this.Controls.Add(this.pnlAxis);
            this.Controls.Add(this.pnlCyl);
            this.Controls.Add(this.lblAxisTip);
            this.Controls.Add(this.lblNote);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_NeedleCleanPara";
            this.Text = "针头清洗参数";
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnStA3;
        private System.Windows.Forms.Button btnStA6;
        private System.Windows.Forms.Button btnStB6;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblPosCleanX;
        private DevComponents.Editors.DoubleInput numCleanX;
        private System.Windows.Forms.Button btnMoveCleanX;
        private System.Windows.Forms.Button btnTakeCleanX;
        private System.Windows.Forms.Label lblPosCleanY;
        private DevComponents.Editors.DoubleInput numCleanY;
        private System.Windows.Forms.Button btnMoveCleanY;
        private System.Windows.Forms.Button btnTakeCleanY;
        private System.Windows.Forms.Label lblPosCleanZ;
        private DevComponents.Editors.DoubleInput numCleanZ;
        private System.Windows.Forms.Button btnMoveCleanZ;
        private System.Windows.Forms.Button btnTakeCleanZ;
        private System.Windows.Forms.Label lblPosSafeZ;
        private DevComponents.Editors.DoubleInput numSafeZ;
        private System.Windows.Forms.Button btnMoveSafeZ;
        private System.Windows.Forms.Button btnTakeSafeZ;
        private System.Windows.Forms.GroupBox grpPos;
        private System.Windows.Forms.Label lblHoldDelay;
        private DevComponents.Editors.DoubleInput numHoldDelay;
        private System.Windows.Forms.Label lblSignalCount;
        private DevComponents.Editors.IntegerInput numSignalCount;
        private System.Windows.Forms.Label lblMotorSpeed;
        private DevComponents.Editors.DoubleInput numMotorSpeed;
        private System.Windows.Forms.Label lblCylWait;
        private DevComponents.Editors.DoubleInput numCylWait;
        private System.Windows.Forms.Label lblInPosWait;
        private DevComponents.Editors.DoubleInput numInPosWait;
        private System.Windows.Forms.Label lblStepTimeout;
        private DevComponents.Editors.DoubleInput numStepTimeout;
        private System.Windows.Forms.Label lblEveryN;
        private DevComponents.Editors.IntegerInput numEveryN;
        private System.Windows.Forms.Label lblEveryNTip;
        private System.Windows.Forms.CheckBox chkCylSensor;
        private System.Windows.Forms.CheckBox chkCylReverse;
        private System.Windows.Forms.CheckBox chkCheckTaught;
        private System.Windows.Forms.CheckBox chkMotorReverse;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.GroupBox grpCraft;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnAbort;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblStepCap;
        private System.Windows.Forms.Label lblStep;
        private System.Windows.Forms.Label lblLoopCap;
        private System.Windows.Forms.Label lblLoop;
        private System.Windows.Forms.Label lblElapsedCap;
        private System.Windows.Forms.Label lblElapsed;
        private System.Windows.Forms.Label lblResultCap;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblMsgCap;
        private System.Windows.Forms.Label lblMsg;
        private System.Windows.Forms.GroupBox grpRun;
        private System.Windows.Forms.Label lblAxisXCap;
        private System.Windows.Forms.Label lblPosX;
        private System.Windows.Forms.Label lblAxisYCap;
        private System.Windows.Forms.Label lblPosY;
        private System.Windows.Forms.Label lblAxisZCap;
        private System.Windows.Forms.Label lblPosZ;
        private System.Windows.Forms.Label lblAxisRCap;
        private System.Windows.Forms.Label lblPosR;
        private System.Windows.Forms.Label lblCylMCap;
        private System.Windows.Forms.Label lampCylM;
        private System.Windows.Forms.Label lblCylOCap;
        private System.Windows.Forms.Label lampCylO;
        private System.Windows.Forms.Label lblSignalCap;
        private System.Windows.Forms.Label lampSignal;
        private System.Windows.Forms.Label lblSignalTip;
        private System.Windows.Forms.Label lblOutGlueCap;
        private System.Windows.Forms.Label lampOutGlue;
        private System.Windows.Forms.Label lblOutGlueTip;
        private System.Windows.Forms.Label lblStatNote;
        private System.Windows.Forms.GroupBox grpStat;
        private System.Windows.Forms.Panel pnlAxis;
        private System.Windows.Forms.Label lblAxisPlaceholder;
        private System.Windows.Forms.Panel pnlCyl;
        private System.Windows.Forms.Label lblCylPlaceholder;
        private System.Windows.Forms.Label lblAxisTip;
        private System.Windows.Forms.Label lblNote;
    }
}
