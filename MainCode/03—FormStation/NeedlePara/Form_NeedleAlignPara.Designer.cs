namespace AttachMachine
{
    partial class Form_NeedleAlignPara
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
            //===== 2026-12-24 修改：新增顶部三个工位按钮（一份版面三个工位共用）=====
            this.btnStA3 = new System.Windows.Forms.Button();
            this.btnStA6 = new System.Windows.Forms.Button();
            this.btnStB6 = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // ==================== 单版面（原 A3 页，去 _A3 后缀） ====================
            // ==================== A3 页：A3 左下层涂脂针 ====================
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.grpPos = new System.Windows.Forms.GroupBox();
            this.lblCalbXCap = new System.Windows.Forms.Label();
            this.numCalbX = new DevComponents.Editors.DoubleInput();
            this.btnMoveCalbX = new System.Windows.Forms.Button();
            this.btnTakeCalbX = new System.Windows.Forms.Button();
            this.lblCalbYCap = new System.Windows.Forms.Label();
            this.numCalbY = new DevComponents.Editors.DoubleInput();
            this.btnMoveCalbY = new System.Windows.Forms.Button();
            this.btnTakeCalbY = new System.Windows.Forms.Button();
            this.lblCalbZCap = new System.Windows.Forms.Label();
            this.numCalbZ = new DevComponents.Editors.DoubleInput();
            this.btnMoveCalbZ = new System.Windows.Forms.Button();
            this.btnTakeCalbZ = new System.Windows.Forms.Button();
            this.lblSafeZCap = new System.Windows.Forms.Label();
            this.numSafeZ = new DevComponents.Editors.DoubleInput();
            this.btnMoveSafeZ = new System.Windows.Forms.Button();
            this.btnTakeSafeZ = new System.Windows.Forms.Button();
            this.grpCraft = new System.Windows.Forms.GroupBox();
            this.lblMaxProbe = new System.Windows.Forms.Label();
            this.numMaxProbe = new DevComponents.Editors.DoubleInput();
            this.lblProbeStep = new System.Windows.Forms.Label();
            this.numProbeStep = new DevComponents.Editors.DoubleInput();
            this.lblXRange = new System.Windows.Forms.Label();
            this.numXRange = new DevComponents.Editors.DoubleInput();
            this.lblYRange = new System.Windows.Forms.Label();
            this.numYRange = new DevComponents.Editors.DoubleInput();
            this.lblCoarse = new System.Windows.Forms.Label();
            this.numCoarse = new DevComponents.Editors.DoubleInput();
            this.lblFine = new System.Windows.Forms.Label();
            this.numFine = new DevComponents.Editors.DoubleInput();
            this.lblRefineIter = new System.Windows.Forms.Label();
            this.numRefineIter = new DevComponents.Editors.IntegerInput();
            this.lblPosDev = new System.Windows.Forms.Label();
            this.numPosDev = new DevComponents.Editors.DoubleInput();
            this.lblInPosWait = new System.Windows.Forms.Label();
            this.numInPosWait = new DevComponents.Editors.DoubleInput();
            this.lblStepTimeout = new System.Windows.Forms.Label();
            this.numStepTimeout = new DevComponents.Editors.DoubleInput();
            this.chkSensorReverse = new System.Windows.Forms.CheckBox();
            this.chkCheckTaught = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnReload = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.grpRun = new System.Windows.Forms.GroupBox();
            this.btnRun = new System.Windows.Forms.Button();
            this.btnAbort = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblStepCap = new System.Windows.Forms.Label();
            this.lblStep = new System.Windows.Forms.Label();
            this.lblElapsedCap = new System.Windows.Forms.Label();
            this.lblElapsed = new System.Windows.Forms.Label();
            this.lblResultCap = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblMsgCap = new System.Windows.Forms.Label();
            this.lblMsg = new System.Windows.Forms.Label();
            this.grpRes = new System.Windows.Forms.GroupBox();
            this.lblNeedleXCap = new System.Windows.Forms.Label();
            this.lblNeedleX = new System.Windows.Forms.Label();
            this.lblNeedleYCap = new System.Windows.Forms.Label();
            this.lblNeedleY = new System.Windows.Forms.Label();
            this.lblOffsetXCap = new System.Windows.Forms.Label();
            this.lblOffsetX = new System.Windows.Forms.Label();
            this.lblOffsetYCap = new System.Windows.Forms.Label();
            this.lblOffsetY = new System.Windows.Forms.Label();
            this.lblWidthXCap = new System.Windows.Forms.Label();
            this.lblWidthX = new System.Windows.Forms.Label();
            this.lblWidthYCap = new System.Windows.Forms.Label();
            this.lblWidthY = new System.Windows.Forms.Label();
            this.lblSensorXCap = new System.Windows.Forms.Label();
            this.lampSensorX = new System.Windows.Forms.Label();
            this.lblSensorYCap = new System.Windows.Forms.Label();
            this.lampSensorY = new System.Windows.Forms.Label();
            this.lblPosCap = new System.Windows.Forms.Label();
            this.lblPosX = new System.Windows.Forms.Label();
            this.lblPosY = new System.Windows.Forms.Label();
            this.lblPosZ = new System.Windows.Forms.Label();
            this.lblResNote = new System.Windows.Forms.Label();
            this.pnlAxis = new System.Windows.Forms.Panel();
            this.lblAxisPlaceholder = new System.Windows.Forms.Label();
            this.lblAxisTip = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();
            this.grpPos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCalbX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCalbY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCalbZ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSafeZ)).BeginInit();
            this.grpCraft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxProbe)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numProbeStep)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numXRange)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numYRange)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCoarse)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFine)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRefineIter)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPosDev)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInPosWait)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStepTimeout)).BeginInit();
            this.grpRun.SuspendLayout();
            this.grpRes.SuspendLayout();
            this.pnlAxis.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = false;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(26, 52, 84);
            this.lblTitle.Location = new System.Drawing.Point(12, 8);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(560, 26);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "针头对针 —— A3 左下层涂脂针";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblHint
            //
            this.lblHint.AutoSize = false;
            this.lblHint.BackColor = System.Drawing.Color.Transparent;
            this.lblHint.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint.Location = new System.Drawing.Point(12, 36);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(1180, 22);
            this.lblHint.TabIndex = 1;
            this.lblHint.Text = "提示：对针顺序 = XY 到对针位 → 降 Z → X/Y 分别找中心 → 向上抬 Z 找针尖；务必确认对针工装已就位、针头上无残胶；改完参数先【保存参数】。";
            this.lblHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // grpPos
            //
            this.grpPos.BackColor = System.Drawing.Color.White;
            this.grpPos.Controls.Add(this.lblCalbXCap);
            this.grpPos.Controls.Add(this.numCalbX);
            this.grpPos.Controls.Add(this.btnMoveCalbX);
            this.grpPos.Controls.Add(this.btnTakeCalbX);
            this.grpPos.Controls.Add(this.lblCalbYCap);
            this.grpPos.Controls.Add(this.numCalbY);
            this.grpPos.Controls.Add(this.btnMoveCalbY);
            this.grpPos.Controls.Add(this.btnTakeCalbY);
            this.grpPos.Controls.Add(this.lblCalbZCap);
            this.grpPos.Controls.Add(this.numCalbZ);
            this.grpPos.Controls.Add(this.btnMoveCalbZ);
            this.grpPos.Controls.Add(this.btnTakeCalbZ);
            this.grpPos.Controls.Add(this.lblSafeZCap);
            this.grpPos.Controls.Add(this.numSafeZ);
            this.grpPos.Controls.Add(this.btnMoveSafeZ);
            this.grpPos.Controls.Add(this.btnTakeSafeZ);
            this.grpPos.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpPos.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.grpPos.Location = new System.Drawing.Point(10, 62);
            this.grpPos.Name = "grpPos";
            this.grpPos.Size = new System.Drawing.Size(470, 192);
            this.grpPos.TabIndex = 2;
            this.grpPos.TabStop = false;
            this.grpPos.Text = "位置参数（校验位，mm）";
            //
            // lblCalbXCap
            //
            this.lblCalbXCap.AutoSize = false;
            this.lblCalbXCap.BackColor = System.Drawing.Color.Transparent;
            this.lblCalbXCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblCalbXCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblCalbXCap.Location = new System.Drawing.Point(14, 28);
            this.lblCalbXCap.Name = "lblCalbXCap";
            this.lblCalbXCap.Size = new System.Drawing.Size(150, 24);
            this.lblCalbXCap.TabIndex = 0;
            this.lblCalbXCap.Text = "对针位置 X（标称）";
            this.lblCalbXCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numCalbX
            //
            this.numCalbX.BackColor = System.Drawing.Color.White;
            this.numCalbX.ButtonFreeText.Checked = true;
            this.numCalbX.DisplayFormat = "0.000";
            this.numCalbX.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numCalbX.ForeColor = System.Drawing.Color.Black;
            this.numCalbX.FreeTextEntryMode = true;
            this.numCalbX.Increment = 0.1D;
            this.numCalbX.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numCalbX.Location = new System.Drawing.Point(168, 27);
            this.numCalbX.MaxValue = 99999D;
            this.numCalbX.MinValue = -99999D;
            this.numCalbX.Name = "numCalbX";
            this.numCalbX.Size = new System.Drawing.Size(106, 25);
            this.numCalbX.TabIndex = 1;
            this.numCalbX.Value = 0D;
            //
            // btnMoveCalbX
            //
            this.btnMoveCalbX.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnMoveCalbX.Location = new System.Drawing.Point(282, 27);
            this.btnMoveCalbX.Name = "btnMoveCalbX";
            this.btnMoveCalbX.Size = new System.Drawing.Size(56, 25);
            this.btnMoveCalbX.TabIndex = 2;
            this.btnMoveCalbX.Tag = "CalbX";
            this.btnMoveCalbX.Text = "移动";
            this.btnMoveCalbX.UseVisualStyleBackColor = true;
            this.btnMoveCalbX.Click += new System.EventHandler(this.btn_Move_Click);
            //
            // btnTakeCalbX
            //
            this.btnTakeCalbX.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnTakeCalbX.Location = new System.Drawing.Point(342, 27);
            this.btnTakeCalbX.Name = "btnTakeCalbX";
            this.btnTakeCalbX.Size = new System.Drawing.Size(68, 25);
            this.btnTakeCalbX.TabIndex = 3;
            this.btnTakeCalbX.Tag = "CalbX";
            this.btnTakeCalbX.Text = "取当前";
            this.btnTakeCalbX.UseVisualStyleBackColor = true;
            this.btnTakeCalbX.Click += new System.EventHandler(this.btn_Take_Click);
            //
            // lblCalbYCap
            //
            this.lblCalbYCap.AutoSize = false;
            this.lblCalbYCap.BackColor = System.Drawing.Color.Transparent;
            this.lblCalbYCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblCalbYCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblCalbYCap.Location = new System.Drawing.Point(14, 64);
            this.lblCalbYCap.Name = "lblCalbYCap";
            this.lblCalbYCap.Size = new System.Drawing.Size(150, 24);
            this.lblCalbYCap.TabIndex = 4;
            this.lblCalbYCap.Text = "对针位置 Y（标称）";
            this.lblCalbYCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numCalbY
            //
            this.numCalbY.BackColor = System.Drawing.Color.White;
            this.numCalbY.ButtonFreeText.Checked = true;
            this.numCalbY.DisplayFormat = "0.000";
            this.numCalbY.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numCalbY.ForeColor = System.Drawing.Color.Black;
            this.numCalbY.FreeTextEntryMode = true;
            this.numCalbY.Increment = 0.1D;
            this.numCalbY.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numCalbY.Location = new System.Drawing.Point(168, 63);
            this.numCalbY.MaxValue = 99999D;
            this.numCalbY.MinValue = -99999D;
            this.numCalbY.Name = "numCalbY";
            this.numCalbY.Size = new System.Drawing.Size(106, 25);
            this.numCalbY.TabIndex = 5;
            this.numCalbY.Value = 0D;
            //
            // btnMoveCalbY
            //
            this.btnMoveCalbY.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnMoveCalbY.Location = new System.Drawing.Point(282, 63);
            this.btnMoveCalbY.Name = "btnMoveCalbY";
            this.btnMoveCalbY.Size = new System.Drawing.Size(56, 25);
            this.btnMoveCalbY.TabIndex = 6;
            this.btnMoveCalbY.Tag = "CalbY";
            this.btnMoveCalbY.Text = "移动";
            this.btnMoveCalbY.UseVisualStyleBackColor = true;
            this.btnMoveCalbY.Click += new System.EventHandler(this.btn_Move_Click);
            //
            // btnTakeCalbY
            //
            this.btnTakeCalbY.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnTakeCalbY.Location = new System.Drawing.Point(342, 63);
            this.btnTakeCalbY.Name = "btnTakeCalbY";
            this.btnTakeCalbY.Size = new System.Drawing.Size(68, 25);
            this.btnTakeCalbY.TabIndex = 7;
            this.btnTakeCalbY.Tag = "CalbY";
            this.btnTakeCalbY.Text = "取当前";
            this.btnTakeCalbY.UseVisualStyleBackColor = true;
            this.btnTakeCalbY.Click += new System.EventHandler(this.btn_Take_Click);
            //
            // lblCalbZCap
            //
            this.lblCalbZCap.AutoSize = false;
            this.lblCalbZCap.BackColor = System.Drawing.Color.Transparent;
            this.lblCalbZCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblCalbZCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblCalbZCap.Location = new System.Drawing.Point(14, 100);
            this.lblCalbZCap.Name = "lblCalbZCap";
            this.lblCalbZCap.Size = new System.Drawing.Size(150, 24);
            this.lblCalbZCap.TabIndex = 8;
            this.lblCalbZCap.Text = "对针下降 Z";
            this.lblCalbZCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numCalbZ
            //
            this.numCalbZ.BackColor = System.Drawing.Color.White;
            this.numCalbZ.ButtonFreeText.Checked = true;
            this.numCalbZ.DisplayFormat = "0.000";
            this.numCalbZ.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numCalbZ.ForeColor = System.Drawing.Color.Black;
            this.numCalbZ.FreeTextEntryMode = true;
            this.numCalbZ.Increment = 0.1D;
            this.numCalbZ.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numCalbZ.Location = new System.Drawing.Point(168, 99);
            this.numCalbZ.MaxValue = 99999D;
            this.numCalbZ.MinValue = -99999D;
            this.numCalbZ.Name = "numCalbZ";
            this.numCalbZ.Size = new System.Drawing.Size(106, 25);
            this.numCalbZ.TabIndex = 9;
            this.numCalbZ.Value = 0D;
            //
            // btnMoveCalbZ
            //
            this.btnMoveCalbZ.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnMoveCalbZ.Location = new System.Drawing.Point(282, 99);
            this.btnMoveCalbZ.Name = "btnMoveCalbZ";
            this.btnMoveCalbZ.Size = new System.Drawing.Size(56, 25);
            this.btnMoveCalbZ.TabIndex = 10;
            this.btnMoveCalbZ.Tag = "CalbZ";
            this.btnMoveCalbZ.Text = "移动";
            this.btnMoveCalbZ.UseVisualStyleBackColor = true;
            this.btnMoveCalbZ.Click += new System.EventHandler(this.btn_Move_Click);
            //
            // btnTakeCalbZ
            //
            this.btnTakeCalbZ.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnTakeCalbZ.Location = new System.Drawing.Point(342, 99);
            this.btnTakeCalbZ.Name = "btnTakeCalbZ";
            this.btnTakeCalbZ.Size = new System.Drawing.Size(68, 25);
            this.btnTakeCalbZ.TabIndex = 11;
            this.btnTakeCalbZ.Tag = "CalbZ";
            this.btnTakeCalbZ.Text = "取当前";
            this.btnTakeCalbZ.UseVisualStyleBackColor = true;
            this.btnTakeCalbZ.Click += new System.EventHandler(this.btn_Take_Click);
            //
            // lblSafeZCap
            //
            this.lblSafeZCap.AutoSize = false;
            this.lblSafeZCap.BackColor = System.Drawing.Color.Transparent;
            this.lblSafeZCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblSafeZCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblSafeZCap.Location = new System.Drawing.Point(14, 136);
            this.lblSafeZCap.Name = "lblSafeZCap";
            this.lblSafeZCap.Size = new System.Drawing.Size(150, 24);
            this.lblSafeZCap.TabIndex = 12;
            this.lblSafeZCap.Text = "安全高度 Z（等待 Z）";
            this.lblSafeZCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numSafeZ
            //
            this.numSafeZ.BackColor = System.Drawing.Color.White;
            this.numSafeZ.ButtonFreeText.Checked = true;
            this.numSafeZ.DisplayFormat = "0.000";
            this.numSafeZ.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numSafeZ.ForeColor = System.Drawing.Color.Black;
            this.numSafeZ.FreeTextEntryMode = true;
            this.numSafeZ.Increment = 0.1D;
            this.numSafeZ.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numSafeZ.Location = new System.Drawing.Point(168, 135);
            this.numSafeZ.MaxValue = 99999D;
            this.numSafeZ.MinValue = -99999D;
            this.numSafeZ.Name = "numSafeZ";
            this.numSafeZ.Size = new System.Drawing.Size(106, 25);
            this.numSafeZ.TabIndex = 13;
            this.numSafeZ.Value = 0D;
            //
            // btnMoveSafeZ
            //
            this.btnMoveSafeZ.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnMoveSafeZ.Location = new System.Drawing.Point(282, 135);
            this.btnMoveSafeZ.Name = "btnMoveSafeZ";
            this.btnMoveSafeZ.Size = new System.Drawing.Size(56, 25);
            this.btnMoveSafeZ.TabIndex = 14;
            this.btnMoveSafeZ.Tag = "SafeZ";
            this.btnMoveSafeZ.Text = "移动";
            this.btnMoveSafeZ.UseVisualStyleBackColor = true;
            this.btnMoveSafeZ.Click += new System.EventHandler(this.btn_Move_Click);
            //
            // btnTakeSafeZ
            //
            this.btnTakeSafeZ.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnTakeSafeZ.Location = new System.Drawing.Point(342, 135);
            this.btnTakeSafeZ.Name = "btnTakeSafeZ";
            this.btnTakeSafeZ.Size = new System.Drawing.Size(68, 25);
            this.btnTakeSafeZ.TabIndex = 15;
            this.btnTakeSafeZ.Tag = "SafeZ";
            this.btnTakeSafeZ.Text = "取当前";
            this.btnTakeSafeZ.UseVisualStyleBackColor = true;
            this.btnTakeSafeZ.Click += new System.EventHandler(this.btn_Take_Click);
            //
            // grpCraft
            //
            this.grpCraft.BackColor = System.Drawing.Color.White;
            this.grpCraft.Controls.Add(this.lblMaxProbe);
            this.grpCraft.Controls.Add(this.numMaxProbe);
            this.grpCraft.Controls.Add(this.lblProbeStep);
            this.grpCraft.Controls.Add(this.numProbeStep);
            this.grpCraft.Controls.Add(this.lblXRange);
            this.grpCraft.Controls.Add(this.numXRange);
            this.grpCraft.Controls.Add(this.lblYRange);
            this.grpCraft.Controls.Add(this.numYRange);
            this.grpCraft.Controls.Add(this.lblCoarse);
            this.grpCraft.Controls.Add(this.numCoarse);
            this.grpCraft.Controls.Add(this.lblFine);
            this.grpCraft.Controls.Add(this.numFine);
            this.grpCraft.Controls.Add(this.lblRefineIter);
            this.grpCraft.Controls.Add(this.numRefineIter);
            this.grpCraft.Controls.Add(this.lblPosDev);
            this.grpCraft.Controls.Add(this.numPosDev);
            this.grpCraft.Controls.Add(this.lblInPosWait);
            this.grpCraft.Controls.Add(this.numInPosWait);
            this.grpCraft.Controls.Add(this.lblStepTimeout);
            this.grpCraft.Controls.Add(this.numStepTimeout);
            this.grpCraft.Controls.Add(this.chkSensorReverse);
            this.grpCraft.Controls.Add(this.chkCheckTaught);
            this.grpCraft.Controls.Add(this.btnSave);
            this.grpCraft.Controls.Add(this.btnReload);
            this.grpCraft.Controls.Add(this.btnRefresh);
            this.grpCraft.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpCraft.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.grpCraft.Location = new System.Drawing.Point(10, 264);
            this.grpCraft.Name = "grpCraft";
            this.grpCraft.Size = new System.Drawing.Size(470, 380);
            this.grpCraft.TabIndex = 3;
            this.grpCraft.TabStop = false;
            this.grpCraft.Text = "工艺参数（对针扫描）";
            //
            // lblMaxProbe
            //
            this.lblMaxProbe.AutoSize = false;
            this.lblMaxProbe.BackColor = System.Drawing.Color.Transparent;
            this.lblMaxProbe.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblMaxProbe.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblMaxProbe.Location = new System.Drawing.Point(14, 26);
            this.lblMaxProbe.Name = "lblMaxProbe";
            this.lblMaxProbe.Size = new System.Drawing.Size(214, 22);
            this.lblMaxProbe.TabIndex = 0;
            this.lblMaxProbe.Text = "找针尖最大上抬（mm）";
            this.lblMaxProbe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numMaxProbe
            //
            this.numMaxProbe.BackColor = System.Drawing.Color.White;
            this.numMaxProbe.ButtonFreeText.Checked = true;
            this.numMaxProbe.DisplayFormat = "0.000";
            this.numMaxProbe.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numMaxProbe.ForeColor = System.Drawing.Color.Black;
            this.numMaxProbe.FreeTextEntryMode = true;
            this.numMaxProbe.Increment = 0.5D;
            this.numMaxProbe.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numMaxProbe.Location = new System.Drawing.Point(236, 25);
            this.numMaxProbe.MaxValue = 200D;
            this.numMaxProbe.MinValue = 0.1D;
            this.numMaxProbe.Name = "numMaxProbe";
            this.numMaxProbe.Size = new System.Drawing.Size(90, 24);
            this.numMaxProbe.TabIndex = 1;
            this.numMaxProbe.Value = 10D;
            //
            // lblProbeStep
            //
            this.lblProbeStep.AutoSize = false;
            this.lblProbeStep.BackColor = System.Drawing.Color.Transparent;
            this.lblProbeStep.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblProbeStep.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblProbeStep.Location = new System.Drawing.Point(14, 52);
            this.lblProbeStep.Name = "lblProbeStep";
            this.lblProbeStep.Size = new System.Drawing.Size(214, 22);
            this.lblProbeStep.TabIndex = 2;
            this.lblProbeStep.Text = "抬 Z 步距（mm）";
            this.lblProbeStep.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numProbeStep
            //
            this.numProbeStep.BackColor = System.Drawing.Color.White;
            this.numProbeStep.ButtonFreeText.Checked = true;
            this.numProbeStep.DisplayFormat = "0.000";
            this.numProbeStep.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numProbeStep.ForeColor = System.Drawing.Color.Black;
            this.numProbeStep.FreeTextEntryMode = true;
            this.numProbeStep.Increment = 0.01D;
            this.numProbeStep.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numProbeStep.Location = new System.Drawing.Point(236, 51);
            this.numProbeStep.MaxValue = 5D;
            this.numProbeStep.MinValue = 0.001D;
            this.numProbeStep.Name = "numProbeStep";
            this.numProbeStep.Size = new System.Drawing.Size(90, 24);
            this.numProbeStep.TabIndex = 3;
            this.numProbeStep.Value = 0.05D;
            //
            // lblXRange
            //
            this.lblXRange.AutoSize = false;
            this.lblXRange.BackColor = System.Drawing.Color.Transparent;
            this.lblXRange.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblXRange.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblXRange.Location = new System.Drawing.Point(14, 78);
            this.lblXRange.Name = "lblXRange";
            this.lblXRange.Size = new System.Drawing.Size(214, 22);
            this.lblXRange.TabIndex = 4;
            this.lblXRange.Text = "X 搜索半范围（mm）";
            this.lblXRange.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numXRange
            //
            this.numXRange.BackColor = System.Drawing.Color.White;
            this.numXRange.ButtonFreeText.Checked = true;
            this.numXRange.DisplayFormat = "0.000";
            this.numXRange.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numXRange.ForeColor = System.Drawing.Color.Black;
            this.numXRange.FreeTextEntryMode = true;
            this.numXRange.Increment = 0.5D;
            this.numXRange.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numXRange.Location = new System.Drawing.Point(236, 77);
            this.numXRange.MaxValue = 50D;
            this.numXRange.MinValue = 0.1D;
            this.numXRange.Name = "numXRange";
            this.numXRange.Size = new System.Drawing.Size(90, 24);
            this.numXRange.TabIndex = 5;
            this.numXRange.Value = 2D;
            //
            // lblYRange
            //
            this.lblYRange.AutoSize = false;
            this.lblYRange.BackColor = System.Drawing.Color.Transparent;
            this.lblYRange.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblYRange.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblYRange.Location = new System.Drawing.Point(14, 104);
            this.lblYRange.Name = "lblYRange";
            this.lblYRange.Size = new System.Drawing.Size(214, 22);
            this.lblYRange.TabIndex = 6;
            this.lblYRange.Text = "Y 搜索半范围（mm）";
            this.lblYRange.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numYRange
            //
            this.numYRange.BackColor = System.Drawing.Color.White;
            this.numYRange.ButtonFreeText.Checked = true;
            this.numYRange.DisplayFormat = "0.000";
            this.numYRange.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numYRange.ForeColor = System.Drawing.Color.Black;
            this.numYRange.FreeTextEntryMode = true;
            this.numYRange.Increment = 0.5D;
            this.numYRange.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numYRange.Location = new System.Drawing.Point(236, 103);
            this.numYRange.MaxValue = 50D;
            this.numYRange.MinValue = 0.1D;
            this.numYRange.Name = "numYRange";
            this.numYRange.Size = new System.Drawing.Size(90, 24);
            this.numYRange.TabIndex = 7;
            this.numYRange.Value = 2D;
            //
            // lblCoarse
            //
            this.lblCoarse.AutoSize = false;
            this.lblCoarse.BackColor = System.Drawing.Color.Transparent;
            this.lblCoarse.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblCoarse.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblCoarse.Location = new System.Drawing.Point(14, 130);
            this.lblCoarse.Name = "lblCoarse";
            this.lblCoarse.Size = new System.Drawing.Size(214, 22);
            this.lblCoarse.TabIndex = 8;
            this.lblCoarse.Text = "粗扫步距（mm）";
            this.lblCoarse.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numCoarse
            //
            this.numCoarse.BackColor = System.Drawing.Color.White;
            this.numCoarse.ButtonFreeText.Checked = true;
            this.numCoarse.DisplayFormat = "0.000";
            this.numCoarse.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numCoarse.ForeColor = System.Drawing.Color.Black;
            this.numCoarse.FreeTextEntryMode = true;
            this.numCoarse.Increment = 0.01D;
            this.numCoarse.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numCoarse.Location = new System.Drawing.Point(236, 129);
            this.numCoarse.MaxValue = 5D;
            this.numCoarse.MinValue = 0.001D;
            this.numCoarse.Name = "numCoarse";
            this.numCoarse.Size = new System.Drawing.Size(90, 24);
            this.numCoarse.TabIndex = 9;
            this.numCoarse.Value = 0.1D;
            //
            // lblFine
            //
            this.lblFine.AutoSize = false;
            this.lblFine.BackColor = System.Drawing.Color.Transparent;
            this.lblFine.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblFine.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblFine.Location = new System.Drawing.Point(14, 156);
            this.lblFine.Name = "lblFine";
            this.lblFine.Size = new System.Drawing.Size(214, 22);
            this.lblFine.TabIndex = 10;
            this.lblFine.Text = "边界精化精度（mm）";
            this.lblFine.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numFine
            //
            this.numFine.BackColor = System.Drawing.Color.White;
            this.numFine.ButtonFreeText.Checked = true;
            this.numFine.DisplayFormat = "0.0000";
            this.numFine.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numFine.ForeColor = System.Drawing.Color.Black;
            this.numFine.FreeTextEntryMode = true;
            this.numFine.Increment = 0.002D;
            this.numFine.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numFine.Location = new System.Drawing.Point(236, 155);
            this.numFine.MaxValue = 5D;
            this.numFine.MinValue = 0.001D;
            this.numFine.Name = "numFine";
            this.numFine.Size = new System.Drawing.Size(90, 24);
            this.numFine.TabIndex = 11;
            this.numFine.Value = 0.01D;
            //
            // lblRefineIter
            //
            this.lblRefineIter.AutoSize = false;
            this.lblRefineIter.BackColor = System.Drawing.Color.Transparent;
            this.lblRefineIter.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblRefineIter.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblRefineIter.Location = new System.Drawing.Point(14, 182);
            this.lblRefineIter.Name = "lblRefineIter";
            this.lblRefineIter.Size = new System.Drawing.Size(214, 22);
            this.lblRefineIter.TabIndex = 12;
            this.lblRefineIter.Text = "精化最大次数";
            this.lblRefineIter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numRefineIter
            //
            this.numRefineIter.BackColor = System.Drawing.Color.White;
            this.numRefineIter.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numRefineIter.ForeColor = System.Drawing.Color.Black;
            this.numRefineIter.Location = new System.Drawing.Point(236, 181);
            this.numRefineIter.MaxValue = 200;
            this.numRefineIter.MinValue = 1;
            this.numRefineIter.Name = "numRefineIter";
            this.numRefineIter.ShowUpDown = true;
            this.numRefineIter.Size = new System.Drawing.Size(90, 24);
            this.numRefineIter.TabIndex = 13;
            this.numRefineIter.Value = 24;
            //
            // lblPosDev
            //
            this.lblPosDev.AutoSize = false;
            this.lblPosDev.BackColor = System.Drawing.Color.Transparent;
            this.lblPosDev.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPosDev.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosDev.Location = new System.Drawing.Point(14, 208);
            this.lblPosDev.Name = "lblPosDev";
            this.lblPosDev.Size = new System.Drawing.Size(214, 22);
            this.lblPosDev.TabIndex = 14;
            this.lblPosDev.Text = "到位判定偏差（mm）";
            this.lblPosDev.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numPosDev
            //
            this.numPosDev.BackColor = System.Drawing.Color.White;
            this.numPosDev.ButtonFreeText.Checked = true;
            this.numPosDev.DisplayFormat = "0.000";
            this.numPosDev.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numPosDev.ForeColor = System.Drawing.Color.Black;
            this.numPosDev.FreeTextEntryMode = true;
            this.numPosDev.Increment = 0.005D;
            this.numPosDev.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numPosDev.Location = new System.Drawing.Point(236, 207);
            this.numPosDev.MaxValue = 5D;
            this.numPosDev.MinValue = 0.001D;
            this.numPosDev.Name = "numPosDev";
            this.numPosDev.Size = new System.Drawing.Size(90, 24);
            this.numPosDev.TabIndex = 15;
            this.numPosDev.Value = 0.02D;
            //
            // lblInPosWait
            //
            this.lblInPosWait.AutoSize = false;
            this.lblInPosWait.BackColor = System.Drawing.Color.Transparent;
            this.lblInPosWait.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblInPosWait.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblInPosWait.Location = new System.Drawing.Point(14, 234);
            this.lblInPosWait.Name = "lblInPosWait";
            this.lblInPosWait.Size = new System.Drawing.Size(214, 22);
            this.lblInPosWait.TabIndex = 16;
            this.lblInPosWait.Text = "到位后等待（s）";
            this.lblInPosWait.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numInPosWait
            //
            this.numInPosWait.BackColor = System.Drawing.Color.White;
            this.numInPosWait.ButtonFreeText.Checked = true;
            this.numInPosWait.DisplayFormat = "0.00";
            this.numInPosWait.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numInPosWait.ForeColor = System.Drawing.Color.Black;
            this.numInPosWait.FreeTextEntryMode = true;
            this.numInPosWait.Increment = 0.1D;
            this.numInPosWait.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numInPosWait.Location = new System.Drawing.Point(236, 233);
            this.numInPosWait.MaxValue = 60D;
            this.numInPosWait.MinValue = 0D;
            this.numInPosWait.Name = "numInPosWait";
            this.numInPosWait.Size = new System.Drawing.Size(90, 24);
            this.numInPosWait.TabIndex = 17;
            this.numInPosWait.Value = 0.1D;
            //
            // lblStepTimeout
            //
            this.lblStepTimeout.AutoSize = false;
            this.lblStepTimeout.BackColor = System.Drawing.Color.Transparent;
            this.lblStepTimeout.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblStepTimeout.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblStepTimeout.Location = new System.Drawing.Point(14, 260);
            this.lblStepTimeout.Name = "lblStepTimeout";
            this.lblStepTimeout.Size = new System.Drawing.Size(214, 22);
            this.lblStepTimeout.TabIndex = 18;
            this.lblStepTimeout.Text = "单步超时（s）";
            this.lblStepTimeout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numStepTimeout
            //
            this.numStepTimeout.BackColor = System.Drawing.Color.White;
            this.numStepTimeout.ButtonFreeText.Checked = true;
            this.numStepTimeout.DisplayFormat = "0";
            this.numStepTimeout.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numStepTimeout.ForeColor = System.Drawing.Color.Black;
            this.numStepTimeout.FreeTextEntryMode = true;
            this.numStepTimeout.Increment = 1D;
            this.numStepTimeout.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numStepTimeout.Location = new System.Drawing.Point(236, 259);
            this.numStepTimeout.MaxValue = 600D;
            this.numStepTimeout.MinValue = 1D;
            this.numStepTimeout.Name = "numStepTimeout";
            this.numStepTimeout.Size = new System.Drawing.Size(90, 24);
            this.numStepTimeout.TabIndex = 19;
            this.numStepTimeout.Value = 15D;
            //
            // chkSensorReverse
            //
            this.chkSensorReverse.AutoSize = false;
            this.chkSensorReverse.BackColor = System.Drawing.Color.Transparent;
            this.chkSensorReverse.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.chkSensorReverse.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.chkSensorReverse.Location = new System.Drawing.Point(14, 286);
            this.chkSensorReverse.Name = "chkSensorReverse";
            this.chkSensorReverse.Size = new System.Drawing.Size(300, 24);
            this.chkSensorReverse.TabIndex = 20;
            this.chkSensorReverse.Text = "光纤信号取反（常闭型光纤）";
            this.chkSensorReverse.UseVisualStyleBackColor = true;
            //
            // chkCheckTaught
            //
            this.chkCheckTaught.AutoSize = false;
            this.chkCheckTaught.BackColor = System.Drawing.Color.Transparent;
            this.chkCheckTaught.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.chkCheckTaught.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.chkCheckTaught.Location = new System.Drawing.Point(14, 314);
            this.chkCheckTaught.Name = "chkCheckTaught";
            this.chkCheckTaught.Size = new System.Drawing.Size(400, 24);
            this.chkCheckTaught.TabIndex = 21;
            this.chkCheckTaught.Text = "未示教保护（校验 X/Y 全为 0 时拒绝动作）";
            this.chkCheckTaught.UseVisualStyleBackColor = true;
            //
            // btnSave
            //
            this.btnSave.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnSave.Location = new System.Drawing.Point(14, 348);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.TabIndex = 22;
            this.btnSave.Text = "保存参数";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btn_Save_Click);
            //
            // btnReload
            //
            this.btnReload.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnReload.Location = new System.Drawing.Point(122, 348);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(100, 30);
            this.btnReload.TabIndex = 23;
            this.btnReload.Text = "重新加载";
            this.btnReload.UseVisualStyleBackColor = true;
            this.btnReload.Click += new System.EventHandler(this.btn_Reload_Click);
            //
            // btnRefresh
            //
            this.btnRefresh.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnRefresh.Location = new System.Drawing.Point(230, 348);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.TabIndex = 24;
            this.btnRefresh.Text = "刷新参数";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            //
            // grpRun
            //
            this.grpRun.BackColor = System.Drawing.Color.White;
            this.grpRun.Controls.Add(this.btnRun);
            this.grpRun.Controls.Add(this.btnAbort);
            this.grpRun.Controls.Add(this.btnReset);
            this.grpRun.Controls.Add(this.lblStepCap);
            this.grpRun.Controls.Add(this.lblStep);
            this.grpRun.Controls.Add(this.lblElapsedCap);
            this.grpRun.Controls.Add(this.lblElapsed);
            this.grpRun.Controls.Add(this.lblResultCap);
            this.grpRun.Controls.Add(this.lblResult);
            this.grpRun.Controls.Add(this.lblMsgCap);
            this.grpRun.Controls.Add(this.lblMsg);
            this.grpRun.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpRun.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.grpRun.Location = new System.Drawing.Point(490, 62);
            this.grpRun.Name = "grpRun";
            this.grpRun.Size = new System.Drawing.Size(420, 250);
            this.grpRun.TabIndex = 4;
            this.grpRun.TabStop = false;
            this.grpRun.Text = "手动一键运动（调用已有对针流程）";
            //
            // btnRun
            //
            this.btnRun.BackColor = System.Drawing.Color.FromArgb(146, 208, 80);
            this.btnRun.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.btnRun.Location = new System.Drawing.Point(18, 28);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(180, 54);
            this.btnRun.TabIndex = 0;
            this.btnRun.Text = "一键对针";
            this.btnRun.UseVisualStyleBackColor = false;
            this.btnRun.Click += new System.EventHandler(this.btn_Run_Click);
            //
            // btnAbort
            //
            this.btnAbort.BackColor = System.Drawing.Color.FromArgb(255, 192, 128);
            this.btnAbort.Enabled = false;
            this.btnAbort.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnAbort.Location = new System.Drawing.Point(210, 28);
            this.btnAbort.Name = "btnAbort";
            this.btnAbort.Size = new System.Drawing.Size(120, 54);
            this.btnAbort.TabIndex = 1;
            this.btnAbort.Text = "中止（抬 Z）";
            this.btnAbort.UseVisualStyleBackColor = false;
            this.btnAbort.Click += new System.EventHandler(this.btn_Abort_Click);
            //
            // btnReset
            //
            this.btnReset.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnReset.Location = new System.Drawing.Point(340, 28);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(66, 54);
            this.btnReset.TabIndex = 2;
            this.btnReset.Text = "复位状态";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btn_Reset_Click);
            //
            // lblStepCap
            //
            this.lblStepCap.AutoSize = false;
            this.lblStepCap.BackColor = System.Drawing.Color.Transparent;
            this.lblStepCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblStepCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblStepCap.Location = new System.Drawing.Point(18, 96);
            this.lblStepCap.Name = "lblStepCap";
            this.lblStepCap.Size = new System.Drawing.Size(80, 22);
            this.lblStepCap.TabIndex = 3;
            this.lblStepCap.Text = "当前步骤";
            this.lblStepCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblStep
            //
            this.lblStep.AutoSize = false;
            this.lblStep.BackColor = System.Drawing.Color.Transparent;
            this.lblStep.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblStep.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblStep.Location = new System.Drawing.Point(100, 96);
            this.lblStep.Name = "lblStep";
            this.lblStep.Size = new System.Drawing.Size(300, 22);
            this.lblStep.TabIndex = 4;
            this.lblStep.Text = "空闲";
            this.lblStep.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblElapsedCap
            //
            this.lblElapsedCap.AutoSize = false;
            this.lblElapsedCap.BackColor = System.Drawing.Color.Transparent;
            this.lblElapsedCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblElapsedCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblElapsedCap.Location = new System.Drawing.Point(18, 124);
            this.lblElapsedCap.Name = "lblElapsedCap";
            this.lblElapsedCap.Size = new System.Drawing.Size(80, 22);
            this.lblElapsedCap.TabIndex = 5;
            this.lblElapsedCap.Text = "耗时";
            this.lblElapsedCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblElapsed
            //
            this.lblElapsed.AutoSize = false;
            this.lblElapsed.BackColor = System.Drawing.Color.Transparent;
            this.lblElapsed.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblElapsed.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblElapsed.Location = new System.Drawing.Point(100, 124);
            this.lblElapsed.Name = "lblElapsed";
            this.lblElapsed.Size = new System.Drawing.Size(300, 22);
            this.lblElapsed.TabIndex = 6;
            this.lblElapsed.Text = "0.0 s";
            this.lblElapsed.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblResultCap
            //
            this.lblResultCap.AutoSize = false;
            this.lblResultCap.BackColor = System.Drawing.Color.Transparent;
            this.lblResultCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblResultCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblResultCap.Location = new System.Drawing.Point(18, 152);
            this.lblResultCap.Name = "lblResultCap";
            this.lblResultCap.Size = new System.Drawing.Size(80, 22);
            this.lblResultCap.TabIndex = 7;
            this.lblResultCap.Text = "上次结果";
            this.lblResultCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblResult
            //
            this.lblResult.AutoSize = false;
            this.lblResult.BackColor = System.Drawing.Color.Transparent;
            this.lblResult.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblResult.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblResult.Location = new System.Drawing.Point(100, 152);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(300, 22);
            this.lblResult.TabIndex = 8;
            this.lblResult.Text = "—";
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblMsgCap
            //
            this.lblMsgCap.AutoSize = false;
            this.lblMsgCap.BackColor = System.Drawing.Color.Transparent;
            this.lblMsgCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblMsgCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblMsgCap.Location = new System.Drawing.Point(18, 180);
            this.lblMsgCap.Name = "lblMsgCap";
            this.lblMsgCap.Size = new System.Drawing.Size(80, 22);
            this.lblMsgCap.TabIndex = 9;
            this.lblMsgCap.Text = "消息";
            this.lblMsgCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblMsg
            //
            this.lblMsg.AutoSize = false;
            this.lblMsg.BackColor = System.Drawing.Color.Transparent;
            this.lblMsg.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblMsg.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblMsg.Location = new System.Drawing.Point(100, 178);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(310, 46);
            this.lblMsg.TabIndex = 10;
            this.lblMsg.Text = "未开始";
            this.lblMsg.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // grpRes
            //
            this.grpRes.BackColor = System.Drawing.Color.White;
            this.grpRes.Controls.Add(this.lblNeedleXCap);
            this.grpRes.Controls.Add(this.lblNeedleX);
            this.grpRes.Controls.Add(this.lblNeedleYCap);
            this.grpRes.Controls.Add(this.lblNeedleY);
            this.grpRes.Controls.Add(this.lblOffsetXCap);
            this.grpRes.Controls.Add(this.lblOffsetX);
            this.grpRes.Controls.Add(this.lblOffsetYCap);
            this.grpRes.Controls.Add(this.lblOffsetY);
            this.grpRes.Controls.Add(this.lblWidthXCap);
            this.grpRes.Controls.Add(this.lblWidthX);
            this.grpRes.Controls.Add(this.lblWidthYCap);
            this.grpRes.Controls.Add(this.lblWidthY);
            this.grpRes.Controls.Add(this.lblSensorXCap);
            this.grpRes.Controls.Add(this.lampSensorX);
            this.grpRes.Controls.Add(this.lblSensorYCap);
            this.grpRes.Controls.Add(this.lampSensorY);
            this.grpRes.Controls.Add(this.lblPosCap);
            this.grpRes.Controls.Add(this.lblPosX);
            this.grpRes.Controls.Add(this.lblPosY);
            this.grpRes.Controls.Add(this.lblPosZ);
            this.grpRes.Controls.Add(this.lblResNote);
            this.grpRes.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpRes.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.grpRes.Location = new System.Drawing.Point(490, 322);
            this.grpRes.Name = "grpRes";
            this.grpRes.Size = new System.Drawing.Size(420, 306);
            this.grpRes.TabIndex = 5;
            this.grpRes.TabStop = false;
            this.grpRes.Text = "对针结果 / 实时状态";
            //
            // lblNeedleXCap
            //
            this.lblNeedleXCap.AutoSize = false;
            this.lblNeedleXCap.BackColor = System.Drawing.Color.Transparent;
            this.lblNeedleXCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblNeedleXCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblNeedleXCap.Location = new System.Drawing.Point(14, 26);
            this.lblNeedleXCap.Name = "lblNeedleXCap";
            this.lblNeedleXCap.Size = new System.Drawing.Size(160, 22);
            this.lblNeedleXCap.TabIndex = 0;
            this.lblNeedleXCap.Text = "针尖 X";
            this.lblNeedleXCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblNeedleX
            //
            this.lblNeedleX.AutoSize = false;
            this.lblNeedleX.BackColor = System.Drawing.Color.Transparent;
            this.lblNeedleX.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblNeedleX.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblNeedleX.Location = new System.Drawing.Point(180, 26);
            this.lblNeedleX.Name = "lblNeedleX";
            this.lblNeedleX.Size = new System.Drawing.Size(220, 22);
            this.lblNeedleX.TabIndex = 1;
            this.lblNeedleX.Text = "—";
            this.lblNeedleX.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblNeedleYCap
            //
            this.lblNeedleYCap.AutoSize = false;
            this.lblNeedleYCap.BackColor = System.Drawing.Color.Transparent;
            this.lblNeedleYCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblNeedleYCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblNeedleYCap.Location = new System.Drawing.Point(14, 54);
            this.lblNeedleYCap.Name = "lblNeedleYCap";
            this.lblNeedleYCap.Size = new System.Drawing.Size(160, 22);
            this.lblNeedleYCap.TabIndex = 2;
            this.lblNeedleYCap.Text = "针尖 Y";
            this.lblNeedleYCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblNeedleY
            //
            this.lblNeedleY.AutoSize = false;
            this.lblNeedleY.BackColor = System.Drawing.Color.Transparent;
            this.lblNeedleY.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblNeedleY.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblNeedleY.Location = new System.Drawing.Point(180, 54);
            this.lblNeedleY.Name = "lblNeedleY";
            this.lblNeedleY.Size = new System.Drawing.Size(220, 22);
            this.lblNeedleY.TabIndex = 3;
            this.lblNeedleY.Text = "—";
            this.lblNeedleY.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblOffsetXCap
            //
            this.lblOffsetXCap.AutoSize = false;
            this.lblOffsetXCap.BackColor = System.Drawing.Color.Transparent;
            this.lblOffsetXCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblOffsetXCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblOffsetXCap.Location = new System.Drawing.Point(14, 82);
            this.lblOffsetXCap.Name = "lblOffsetXCap";
            this.lblOffsetXCap.Size = new System.Drawing.Size(160, 22);
            this.lblOffsetXCap.TabIndex = 4;
            this.lblOffsetXCap.Text = "偏差 X（相对基准）";
            this.lblOffsetXCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblOffsetX
            //
            this.lblOffsetX.AutoSize = false;
            this.lblOffsetX.BackColor = System.Drawing.Color.Transparent;
            this.lblOffsetX.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblOffsetX.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblOffsetX.Location = new System.Drawing.Point(180, 82);
            this.lblOffsetX.Name = "lblOffsetX";
            this.lblOffsetX.Size = new System.Drawing.Size(220, 22);
            this.lblOffsetX.TabIndex = 5;
            this.lblOffsetX.Text = "—";
            this.lblOffsetX.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblOffsetYCap
            //
            this.lblOffsetYCap.AutoSize = false;
            this.lblOffsetYCap.BackColor = System.Drawing.Color.Transparent;
            this.lblOffsetYCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblOffsetYCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblOffsetYCap.Location = new System.Drawing.Point(14, 110);
            this.lblOffsetYCap.Name = "lblOffsetYCap";
            this.lblOffsetYCap.Size = new System.Drawing.Size(160, 22);
            this.lblOffsetYCap.TabIndex = 6;
            this.lblOffsetYCap.Text = "偏差 Y（相对基准）";
            this.lblOffsetYCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblOffsetY
            //
            this.lblOffsetY.AutoSize = false;
            this.lblOffsetY.BackColor = System.Drawing.Color.Transparent;
            this.lblOffsetY.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblOffsetY.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblOffsetY.Location = new System.Drawing.Point(180, 110);
            this.lblOffsetY.Name = "lblOffsetY";
            this.lblOffsetY.Size = new System.Drawing.Size(220, 22);
            this.lblOffsetY.TabIndex = 7;
            this.lblOffsetY.Text = "—";
            this.lblOffsetY.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblWidthXCap
            //
            this.lblWidthXCap.AutoSize = false;
            this.lblWidthXCap.BackColor = System.Drawing.Color.Transparent;
            this.lblWidthXCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblWidthXCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblWidthXCap.Location = new System.Drawing.Point(14, 138);
            this.lblWidthXCap.Name = "lblWidthXCap";
            this.lblWidthXCap.Size = new System.Drawing.Size(160, 22);
            this.lblWidthXCap.TabIndex = 8;
            this.lblWidthXCap.Text = "遮挡宽度 X";
            this.lblWidthXCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblWidthX
            //
            this.lblWidthX.AutoSize = false;
            this.lblWidthX.BackColor = System.Drawing.Color.Transparent;
            this.lblWidthX.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblWidthX.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblWidthX.Location = new System.Drawing.Point(180, 138);
            this.lblWidthX.Name = "lblWidthX";
            this.lblWidthX.Size = new System.Drawing.Size(220, 22);
            this.lblWidthX.TabIndex = 9;
            this.lblWidthX.Text = "—";
            this.lblWidthX.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblWidthYCap
            //
            this.lblWidthYCap.AutoSize = false;
            this.lblWidthYCap.BackColor = System.Drawing.Color.Transparent;
            this.lblWidthYCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblWidthYCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblWidthYCap.Location = new System.Drawing.Point(14, 166);
            this.lblWidthYCap.Name = "lblWidthYCap";
            this.lblWidthYCap.Size = new System.Drawing.Size(160, 22);
            this.lblWidthYCap.TabIndex = 10;
            this.lblWidthYCap.Text = "遮挡宽度 Y";
            this.lblWidthYCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblWidthY
            //
            this.lblWidthY.AutoSize = false;
            this.lblWidthY.BackColor = System.Drawing.Color.Transparent;
            this.lblWidthY.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblWidthY.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblWidthY.Location = new System.Drawing.Point(180, 166);
            this.lblWidthY.Name = "lblWidthY";
            this.lblWidthY.Size = new System.Drawing.Size(220, 22);
            this.lblWidthY.TabIndex = 11;
            this.lblWidthY.Text = "—";
            this.lblWidthY.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblSensorXCap
            //
            this.lblSensorXCap.AutoSize = false;
            this.lblSensorXCap.BackColor = System.Drawing.Color.Transparent;
            this.lblSensorXCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblSensorXCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblSensorXCap.Location = new System.Drawing.Point(14, 200);
            this.lblSensorXCap.Name = "lblSensorXCap";
            this.lblSensorXCap.Size = new System.Drawing.Size(110, 22);
            this.lblSensorXCap.TabIndex = 12;
            this.lblSensorXCap.Text = "X 对针光纤";
            this.lblSensorXCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lampSensorX
            //
            this.lampSensorX.AutoSize = false;
            this.lampSensorX.BackColor = System.Drawing.Color.Gray;
            this.lampSensorX.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lampSensorX.Location = new System.Drawing.Point(130, 204);
            this.lampSensorX.Name = "lampSensorX";
            this.lampSensorX.Size = new System.Drawing.Size(14, 14);
            this.lampSensorX.TabIndex = 13;
            //
            // lblSensorYCap
            //
            this.lblSensorYCap.AutoSize = false;
            this.lblSensorYCap.BackColor = System.Drawing.Color.Transparent;
            this.lblSensorYCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblSensorYCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblSensorYCap.Location = new System.Drawing.Point(180, 200);
            this.lblSensorYCap.Name = "lblSensorYCap";
            this.lblSensorYCap.Size = new System.Drawing.Size(100, 22);
            this.lblSensorYCap.TabIndex = 14;
            this.lblSensorYCap.Text = "Y 对针光纤";
            this.lblSensorYCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lampSensorY
            //
            this.lampSensorY.AutoSize = false;
            this.lampSensorY.BackColor = System.Drawing.Color.Gray;
            this.lampSensorY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lampSensorY.Location = new System.Drawing.Point(290, 204);
            this.lampSensorY.Name = "lampSensorY";
            this.lampSensorY.Size = new System.Drawing.Size(14, 14);
            this.lampSensorY.TabIndex = 15;
            //
            // lblPosCap
            //
            this.lblPosCap.AutoSize = false;
            this.lblPosCap.BackColor = System.Drawing.Color.Transparent;
            this.lblPosCap.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPosCap.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosCap.Location = new System.Drawing.Point(14, 230);
            this.lblPosCap.Name = "lblPosCap";
            this.lblPosCap.Size = new System.Drawing.Size(60, 22);
            this.lblPosCap.TabIndex = 16;
            this.lblPosCap.Text = "轴位置";
            this.lblPosCap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosX
            //
            this.lblPosX.AutoSize = false;
            this.lblPosX.BackColor = System.Drawing.Color.Transparent;
            this.lblPosX.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPosX.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosX.Location = new System.Drawing.Point(80, 230);
            this.lblPosX.Name = "lblPosX";
            this.lblPosX.Size = new System.Drawing.Size(100, 22);
            this.lblPosX.TabIndex = 17;
            this.lblPosX.Text = "X: 0.000";
            this.lblPosX.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosY
            //
            this.lblPosY.AutoSize = false;
            this.lblPosY.BackColor = System.Drawing.Color.Transparent;
            this.lblPosY.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPosY.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosY.Location = new System.Drawing.Point(185, 230);
            this.lblPosY.Name = "lblPosY";
            this.lblPosY.Size = new System.Drawing.Size(100, 22);
            this.lblPosY.TabIndex = 18;
            this.lblPosY.Text = "Y: 0.000";
            this.lblPosY.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosZ
            //
            this.lblPosZ.AutoSize = false;
            this.lblPosZ.BackColor = System.Drawing.Color.Transparent;
            this.lblPosZ.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPosZ.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosZ.Location = new System.Drawing.Point(290, 230);
            this.lblPosZ.Name = "lblPosZ";
            this.lblPosZ.Size = new System.Drawing.Size(100, 22);
            this.lblPosZ.TabIndex = 19;
            this.lblPosZ.Text = "Z: 0.000";
            this.lblPosZ.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblResNote
            //
            this.lblResNote.AutoSize = false;
            this.lblResNote.BackColor = System.Drawing.Color.Transparent;
            this.lblResNote.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblResNote.ForeColor = System.Drawing.Color.DimGray;
            this.lblResNote.Location = new System.Drawing.Point(14, 260);
            this.lblResNote.Name = "lblResNote";
            this.lblResNote.Size = new System.Drawing.Size(390, 40);
            this.lblResNote.TabIndex = 20;
            this.lblResNote.Text = "说明：偏差 = 本次针尖 − 基准，只做显示与超差提示，不自动补偿示教值；\r\n确认要补偿时，按偏差手工修涂脂/点胶位置后保存。";
            this.lblResNote.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            //
            // pnlAxis
            //
            this.pnlAxis.BackColor = System.Drawing.Color.White;
            this.pnlAxis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAxis.Controls.Add(this.lblAxisPlaceholder);
            this.pnlAxis.Location = new System.Drawing.Point(920, 62);
            this.pnlAxis.Name = "pnlAxis";
            this.pnlAxis.Size = new System.Drawing.Size(276, 452);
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
            this.lblAxisPlaceholder.Size = new System.Drawing.Size(240, 24);
            this.lblAxisPlaceholder.TabIndex = 0;
            this.lblAxisPlaceholder.Text = "（轴操作窗口：运行时载入）";
            this.lblAxisPlaceholder.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAxisTip
            //
            this.lblAxisTip.AutoSize = false;
            this.lblAxisTip.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisTip.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblAxisTip.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblAxisTip.Location = new System.Drawing.Point(920, 522);
            this.lblAxisTip.Name = "lblAxisTip";
            this.lblAxisTip.Size = new System.Drawing.Size(276, 22);
            this.lblAxisTip.TabIndex = 7;
            this.lblAxisTip.Text = "本工位轴手动操作";
            this.lblAxisTip.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblNote
            //
            this.lblNote.AutoSize = false;
            this.lblNote.BackColor = System.Drawing.Color.Transparent;
            this.lblNote.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblNote.ForeColor = System.Drawing.Color.DimGray;
            this.lblNote.Location = new System.Drawing.Point(1206, 92);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(280, 320);
            this.lblNote.TabIndex = 8;
            this.lblNote.Text = "对针原理（流程内部）：\r\n1) XY 到校验位上方，Z 按步距慢速下探，直到\r\n   该方向光纤被针尖挡住；\r\n2) 在感应高度沿该方向粗扫 [标称±搜索范围]；\r\n3) 取离标称最近的遮挡区间，二分精化左右边界；\r\n4) 区间中点即针尖真实坐标，X/Y 各做一遍。\r\n\r\n搜索范围要包住针尖实际偏差，否则会报 NG（找不到\r\n遮挡区间）；下探距离要够到光纤高度，否则报「未感应」。";
            this.lblNote.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            //
            // btnStA3
            //
            this.btnStA3.BackColor = System.Drawing.Color.FromArgb(46, 98, 158);
            this.btnStA3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.btnStA3.ForeColor = System.Drawing.Color.White;
            this.btnStA3.Location = new System.Drawing.Point(590, 4);
            this.btnStA3.Name = "btnStA3";
            this.btnStA3.Size = new System.Drawing.Size(154, 30);
            this.btnStA3.TabIndex = 9;
            this.btnStA3.Text = "A3 下层涂脂针";
            this.btnStA3.UseVisualStyleBackColor = false;
            this.btnStA3.Click += new System.EventHandler(this.btnStA3_Click);
            //
            // btnStA6
            //
            this.btnStA6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnStA6.Location = new System.Drawing.Point(750, 4);
            this.btnStA6.Name = "btnStA6";
            this.btnStA6.Size = new System.Drawing.Size(154, 30);
            this.btnStA6.TabIndex = 10;
            this.btnStA6.Text = "A6 上层涂脂针";
            this.btnStA6.UseVisualStyleBackColor = true;
            this.btnStA6.Click += new System.EventHandler(this.btnStA6_Click);
            //
            // btnStB6
            //
            this.btnStB6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnStB6.Location = new System.Drawing.Point(910, 4);
            this.btnStB6.Name = "btnStB6";
            this.btnStB6.Size = new System.Drawing.Size(154, 30);
            this.btnStB6.TabIndex = 11;
            this.btnStB6.Text = "B6 右点胶针";
            this.btnStB6.UseVisualStyleBackColor = true;
            this.btnStB6.Click += new System.EventHandler(this.btnStB6_Click);
            //
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.grpPos);
            this.Controls.Add(this.grpCraft);
            this.Controls.Add(this.grpRun);
            this.Controls.Add(this.grpRes);
            this.Controls.Add(this.pnlAxis);
            this.Controls.Add(this.lblAxisTip);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.btnStA3);
            this.Controls.Add(this.btnStA6);
            this.Controls.Add(this.btnStB6);
            this.grpPos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numCalbX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCalbY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCalbZ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSafeZ)).EndInit();
            this.grpCraft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numMaxProbe)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numProbeStep)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numXRange)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numYRange)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCoarse)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFine)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRefineIter)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPosDev)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInPosWait)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStepTimeout)).EndInit();
            this.grpRun.ResumeLayout(false);
            this.grpRes.ResumeLayout(false);
            this.pnlAxis.ResumeLayout(false);

            //
            // Form_NeedleAlignPara
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(243, 248, 253);
            this.ClientSize = new System.Drawing.Size(1514, 686);
            //===== 2026-12-24 修改：去掉 TabControl 后补上它原来继承下来的字体（TabControl.Font = 微软雅黑 9F），避免没单独设字体的控件变回宋体 =====
            this.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_NeedleAlignPara";
            this.Text = "针头对针参数";
            this.ResumeLayout(false);
        }

        #endregion

        //===== 2026-12-24 修改：三页签（TabControl 及 A3/A6/B6 三个 TabPage）和 A6/B6 两套控件已删除 =====
        //  下面是原 A3 页控件的字段声明（去掉 _A3 后缀），三个工位共用这一份控件。
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.GroupBox grpPos;
        private System.Windows.Forms.Label lblCalbXCap;
        private DevComponents.Editors.DoubleInput numCalbX;
        private System.Windows.Forms.Button btnMoveCalbX;
        private System.Windows.Forms.Button btnTakeCalbX;
        private System.Windows.Forms.Label lblCalbYCap;
        private DevComponents.Editors.DoubleInput numCalbY;
        private System.Windows.Forms.Button btnMoveCalbY;
        private System.Windows.Forms.Button btnTakeCalbY;
        private System.Windows.Forms.Label lblCalbZCap;
        private DevComponents.Editors.DoubleInput numCalbZ;
        private System.Windows.Forms.Button btnMoveCalbZ;
        private System.Windows.Forms.Button btnTakeCalbZ;
        private System.Windows.Forms.Label lblSafeZCap;
        private DevComponents.Editors.DoubleInput numSafeZ;
        private System.Windows.Forms.Button btnMoveSafeZ;
        private System.Windows.Forms.Button btnTakeSafeZ;
        private System.Windows.Forms.GroupBox grpCraft;
        private System.Windows.Forms.Label lblMaxProbe;
        private DevComponents.Editors.DoubleInput numMaxProbe;
        private System.Windows.Forms.Label lblProbeStep;
        private DevComponents.Editors.DoubleInput numProbeStep;
        private System.Windows.Forms.Label lblXRange;
        private DevComponents.Editors.DoubleInput numXRange;
        private System.Windows.Forms.Label lblYRange;
        private DevComponents.Editors.DoubleInput numYRange;
        private System.Windows.Forms.Label lblCoarse;
        private DevComponents.Editors.DoubleInput numCoarse;
        private System.Windows.Forms.Label lblFine;
        private DevComponents.Editors.DoubleInput numFine;
        private System.Windows.Forms.Label lblRefineIter;
        private DevComponents.Editors.IntegerInput numRefineIter;
        private System.Windows.Forms.Label lblPosDev;
        private DevComponents.Editors.DoubleInput numPosDev;
        private System.Windows.Forms.Label lblInPosWait;
        private DevComponents.Editors.DoubleInput numInPosWait;
        private System.Windows.Forms.Label lblStepTimeout;
        private DevComponents.Editors.DoubleInput numStepTimeout;
        private System.Windows.Forms.CheckBox chkSensorReverse;
        private System.Windows.Forms.CheckBox chkCheckTaught;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.GroupBox grpRun;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnAbort;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblStepCap;
        private System.Windows.Forms.Label lblStep;
        private System.Windows.Forms.Label lblElapsedCap;
        private System.Windows.Forms.Label lblElapsed;
        private System.Windows.Forms.Label lblResultCap;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblMsgCap;
        private System.Windows.Forms.Label lblMsg;
        private System.Windows.Forms.GroupBox grpRes;
        private System.Windows.Forms.Label lblNeedleXCap;
        private System.Windows.Forms.Label lblNeedleX;
        private System.Windows.Forms.Label lblNeedleYCap;
        private System.Windows.Forms.Label lblNeedleY;
        private System.Windows.Forms.Label lblOffsetXCap;
        private System.Windows.Forms.Label lblOffsetX;
        private System.Windows.Forms.Label lblOffsetYCap;
        private System.Windows.Forms.Label lblOffsetY;
        private System.Windows.Forms.Label lblWidthXCap;
        private System.Windows.Forms.Label lblWidthX;
        private System.Windows.Forms.Label lblWidthYCap;
        private System.Windows.Forms.Label lblWidthY;
        private System.Windows.Forms.Label lblSensorXCap;
        private System.Windows.Forms.Label lampSensorX;
        private System.Windows.Forms.Label lblSensorYCap;
        private System.Windows.Forms.Label lampSensorY;
        private System.Windows.Forms.Label lblPosCap;
        private System.Windows.Forms.Label lblPosX;
        private System.Windows.Forms.Label lblPosY;
        private System.Windows.Forms.Label lblPosZ;
        private System.Windows.Forms.Label lblResNote;
        private System.Windows.Forms.Panel pnlAxis;
        private System.Windows.Forms.Label lblAxisPlaceholder;
        private System.Windows.Forms.Label lblAxisTip;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Button btnStA3;
        private System.Windows.Forms.Button btnStA6;
        private System.Windows.Forms.Button btnStB6;
    }
}
