namespace AttachMachine
{
    //===== 2026-11-26 修改：清洗页版面按「对针页」重做（左列位置/工艺、中列一键运动/实时状态、右列轴+气缸+说明），
    //      参数只保留真实流程用到的：清洗 XYZ + 安全高度 Z、清洗延时、擦洗信号次数、擦洗电机速度。
    //      旧版面（擦洗幅度 Y / 换布面角度 R / 往复次数 / 滴落等待）已随流程改动去掉，
    //      旧版控件与属性保留在 Form_NeedleCleanPara.Designer.cs.bak_20261126。=====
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
            this.tabControl_Clean = new System.Windows.Forms.TabControl();
            this.tabPage_CleanA3 = new System.Windows.Forms.TabPage();
            this.tabPage_CleanA6 = new System.Windows.Forms.TabPage();
            this.tabPage_CleanB6 = new System.Windows.Forms.TabPage();

            this.tabControl_Clean.SuspendLayout();

            // ==================== A3 页：A3 左下层涂脂针 ====================
            this.tabPage_CleanA3.SuspendLayout();
            this.lblTitle_A3 = new System.Windows.Forms.Label();
            this.lblHint_A3 = new System.Windows.Forms.Label();
            this.lblPosCleanX_A3 = new System.Windows.Forms.Label();
            this.numCleanX_A3 = new DevComponents.Editors.DoubleInput();
            this.btnMoveCleanX_A3 = new System.Windows.Forms.Button();
            this.btnTakeCleanX_A3 = new System.Windows.Forms.Button();
            this.lblPosCleanY_A3 = new System.Windows.Forms.Label();
            this.numCleanY_A3 = new DevComponents.Editors.DoubleInput();
            this.btnMoveCleanY_A3 = new System.Windows.Forms.Button();
            this.btnTakeCleanY_A3 = new System.Windows.Forms.Button();
            this.lblPosCleanZ_A3 = new System.Windows.Forms.Label();
            this.numCleanZ_A3 = new DevComponents.Editors.DoubleInput();
            this.btnMoveCleanZ_A3 = new System.Windows.Forms.Button();
            this.btnTakeCleanZ_A3 = new System.Windows.Forms.Button();
            this.lblPosSafeZ_A3 = new System.Windows.Forms.Label();
            this.numSafeZ_A3 = new DevComponents.Editors.DoubleInput();
            this.btnMoveSafeZ_A3 = new System.Windows.Forms.Button();
            this.btnTakeSafeZ_A3 = new System.Windows.Forms.Button();
            this.grpPos_A3 = new System.Windows.Forms.GroupBox();
            this.lblHoldDelay_A3 = new System.Windows.Forms.Label();
            this.numHoldDelay_A3 = new DevComponents.Editors.DoubleInput();
            this.lblSignalCount_A3 = new System.Windows.Forms.Label();
            this.numSignalCount_A3 = new DevComponents.Editors.IntegerInput();
            this.lblMotorSpeed_A3 = new System.Windows.Forms.Label();
            this.numMotorSpeed_A3 = new DevComponents.Editors.DoubleInput();
            this.lblCylWait_A3 = new System.Windows.Forms.Label();
            this.numCylWait_A3 = new DevComponents.Editors.DoubleInput();
            this.lblInPosWait_A3 = new System.Windows.Forms.Label();
            this.numInPosWait_A3 = new DevComponents.Editors.DoubleInput();
            this.lblStepTimeout_A3 = new System.Windows.Forms.Label();
            this.numStepTimeout_A3 = new DevComponents.Editors.DoubleInput();
            this.lblEveryN_A3 = new System.Windows.Forms.Label();
            this.numEveryN_A3 = new DevComponents.Editors.IntegerInput();
            this.lblEveryNTip_A3 = new System.Windows.Forms.Label();
            this.chkCylSensor_A3 = new System.Windows.Forms.CheckBox();
            this.chkCylReverse_A3 = new System.Windows.Forms.CheckBox();
            this.chkCheckTaught_A3 = new System.Windows.Forms.CheckBox();
            this.chkMotorReverse_A3 = new System.Windows.Forms.CheckBox();
            this.btnSave_A3 = new System.Windows.Forms.Button();
            this.btnReload_A3 = new System.Windows.Forms.Button();
            this.btnRefresh_A3 = new System.Windows.Forms.Button();
            this.grpCraft_A3 = new System.Windows.Forms.GroupBox();
            this.btnRun_A3 = new System.Windows.Forms.Button();
            this.btnAbort_A3 = new System.Windows.Forms.Button();
            this.btnReset_A3 = new System.Windows.Forms.Button();
            this.lblStepCap_A3 = new System.Windows.Forms.Label();
            this.lblStep_A3 = new System.Windows.Forms.Label();
            this.lblLoopCap_A3 = new System.Windows.Forms.Label();
            this.lblLoop_A3 = new System.Windows.Forms.Label();
            this.lblElapsedCap_A3 = new System.Windows.Forms.Label();
            this.lblElapsed_A3 = new System.Windows.Forms.Label();
            this.lblResultCap_A3 = new System.Windows.Forms.Label();
            this.lblResult_A3 = new System.Windows.Forms.Label();
            this.lblMsgCap_A3 = new System.Windows.Forms.Label();
            this.lblMsg_A3 = new System.Windows.Forms.Label();
            this.grpRun_A3 = new System.Windows.Forms.GroupBox();
            this.lblAxisXCap_A3 = new System.Windows.Forms.Label();
            this.lblPosX_A3 = new System.Windows.Forms.Label();
            this.lblAxisYCap_A3 = new System.Windows.Forms.Label();
            this.lblPosY_A3 = new System.Windows.Forms.Label();
            this.lblAxisZCap_A3 = new System.Windows.Forms.Label();
            this.lblPosZ_A3 = new System.Windows.Forms.Label();
            this.lblAxisRCap_A3 = new System.Windows.Forms.Label();
            this.lblPosR_A3 = new System.Windows.Forms.Label();
            this.lblCylMCap_A3 = new System.Windows.Forms.Label();
            this.lampCylM_A3 = new System.Windows.Forms.Label();
            this.lblCylOCap_A3 = new System.Windows.Forms.Label();
            this.lampCylO_A3 = new System.Windows.Forms.Label();
            this.lblSignalCap_A3 = new System.Windows.Forms.Label();
            this.lampSignal_A3 = new System.Windows.Forms.Label();
            this.lblSignalTip_A3 = new System.Windows.Forms.Label();
            this.lblOutGlueCap_A3 = new System.Windows.Forms.Label();
            this.lampOutGlue_A3 = new System.Windows.Forms.Label();
            this.lblOutGlueTip_A3 = new System.Windows.Forms.Label();
            this.lblStatNote_A3 = new System.Windows.Forms.Label();
            this.grpStat_A3 = new System.Windows.Forms.GroupBox();
            this.pnlAxis_A3 = new System.Windows.Forms.Panel();
            this.lblAxisPlaceholder_A3 = new System.Windows.Forms.Label();
            this.pnlCyl_A3 = new System.Windows.Forms.Panel();
            this.lblCylPlaceholder_A3 = new System.Windows.Forms.Label();
            this.lblAxisTip_A3 = new System.Windows.Forms.Label();
            this.lblNote_A3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numCleanX_A3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCleanY_A3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCleanZ_A3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSafeZ_A3)).BeginInit();
            this.grpPos_A3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHoldDelay_A3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSignalCount_A3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMotorSpeed_A3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCylWait_A3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInPosWait_A3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStepTimeout_A3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEveryN_A3)).BeginInit();
            this.grpCraft_A3.SuspendLayout();
            this.grpRun_A3.SuspendLayout();
            this.grpStat_A3.SuspendLayout();
            this.pnlAxis_A3.SuspendLayout();
            this.pnlCyl_A3.SuspendLayout();

            // ==================== A6 页：A6 左上层涂脂针 ====================
            this.tabPage_CleanA6.SuspendLayout();
            this.lblTitle_A6 = new System.Windows.Forms.Label();
            this.lblHint_A6 = new System.Windows.Forms.Label();
            this.lblPosCleanX_A6 = new System.Windows.Forms.Label();
            this.numCleanX_A6 = new DevComponents.Editors.DoubleInput();
            this.btnMoveCleanX_A6 = new System.Windows.Forms.Button();
            this.btnTakeCleanX_A6 = new System.Windows.Forms.Button();
            this.lblPosCleanY_A6 = new System.Windows.Forms.Label();
            this.numCleanY_A6 = new DevComponents.Editors.DoubleInput();
            this.btnMoveCleanY_A6 = new System.Windows.Forms.Button();
            this.btnTakeCleanY_A6 = new System.Windows.Forms.Button();
            this.lblPosCleanZ_A6 = new System.Windows.Forms.Label();
            this.numCleanZ_A6 = new DevComponents.Editors.DoubleInput();
            this.btnMoveCleanZ_A6 = new System.Windows.Forms.Button();
            this.btnTakeCleanZ_A6 = new System.Windows.Forms.Button();
            this.lblPosSafeZ_A6 = new System.Windows.Forms.Label();
            this.numSafeZ_A6 = new DevComponents.Editors.DoubleInput();
            this.btnMoveSafeZ_A6 = new System.Windows.Forms.Button();
            this.btnTakeSafeZ_A6 = new System.Windows.Forms.Button();
            this.grpPos_A6 = new System.Windows.Forms.GroupBox();
            this.lblHoldDelay_A6 = new System.Windows.Forms.Label();
            this.numHoldDelay_A6 = new DevComponents.Editors.DoubleInput();
            this.lblSignalCount_A6 = new System.Windows.Forms.Label();
            this.numSignalCount_A6 = new DevComponents.Editors.IntegerInput();
            this.lblMotorSpeed_A6 = new System.Windows.Forms.Label();
            this.numMotorSpeed_A6 = new DevComponents.Editors.DoubleInput();
            this.lblCylWait_A6 = new System.Windows.Forms.Label();
            this.numCylWait_A6 = new DevComponents.Editors.DoubleInput();
            this.lblInPosWait_A6 = new System.Windows.Forms.Label();
            this.numInPosWait_A6 = new DevComponents.Editors.DoubleInput();
            this.lblStepTimeout_A6 = new System.Windows.Forms.Label();
            this.numStepTimeout_A6 = new DevComponents.Editors.DoubleInput();
            this.lblEveryN_A6 = new System.Windows.Forms.Label();
            this.numEveryN_A6 = new DevComponents.Editors.IntegerInput();
            this.lblEveryNTip_A6 = new System.Windows.Forms.Label();
            this.chkCylSensor_A6 = new System.Windows.Forms.CheckBox();
            this.chkCylReverse_A6 = new System.Windows.Forms.CheckBox();
            this.chkCheckTaught_A6 = new System.Windows.Forms.CheckBox();
            this.chkMotorReverse_A6 = new System.Windows.Forms.CheckBox();
            this.btnSave_A6 = new System.Windows.Forms.Button();
            this.btnReload_A6 = new System.Windows.Forms.Button();
            this.btnRefresh_A6 = new System.Windows.Forms.Button();
            this.grpCraft_A6 = new System.Windows.Forms.GroupBox();
            this.btnRun_A6 = new System.Windows.Forms.Button();
            this.btnAbort_A6 = new System.Windows.Forms.Button();
            this.btnReset_A6 = new System.Windows.Forms.Button();
            this.lblStepCap_A6 = new System.Windows.Forms.Label();
            this.lblStep_A6 = new System.Windows.Forms.Label();
            this.lblLoopCap_A6 = new System.Windows.Forms.Label();
            this.lblLoop_A6 = new System.Windows.Forms.Label();
            this.lblElapsedCap_A6 = new System.Windows.Forms.Label();
            this.lblElapsed_A6 = new System.Windows.Forms.Label();
            this.lblResultCap_A6 = new System.Windows.Forms.Label();
            this.lblResult_A6 = new System.Windows.Forms.Label();
            this.lblMsgCap_A6 = new System.Windows.Forms.Label();
            this.lblMsg_A6 = new System.Windows.Forms.Label();
            this.grpRun_A6 = new System.Windows.Forms.GroupBox();
            this.lblAxisXCap_A6 = new System.Windows.Forms.Label();
            this.lblPosX_A6 = new System.Windows.Forms.Label();
            this.lblAxisYCap_A6 = new System.Windows.Forms.Label();
            this.lblPosY_A6 = new System.Windows.Forms.Label();
            this.lblAxisZCap_A6 = new System.Windows.Forms.Label();
            this.lblPosZ_A6 = new System.Windows.Forms.Label();
            this.lblAxisRCap_A6 = new System.Windows.Forms.Label();
            this.lblPosR_A6 = new System.Windows.Forms.Label();
            this.lblCylMCap_A6 = new System.Windows.Forms.Label();
            this.lampCylM_A6 = new System.Windows.Forms.Label();
            this.lblCylOCap_A6 = new System.Windows.Forms.Label();
            this.lampCylO_A6 = new System.Windows.Forms.Label();
            this.lblSignalCap_A6 = new System.Windows.Forms.Label();
            this.lampSignal_A6 = new System.Windows.Forms.Label();
            this.lblSignalTip_A6 = new System.Windows.Forms.Label();
            this.lblOutGlueCap_A6 = new System.Windows.Forms.Label();
            this.lampOutGlue_A6 = new System.Windows.Forms.Label();
            this.lblOutGlueTip_A6 = new System.Windows.Forms.Label();
            this.lblStatNote_A6 = new System.Windows.Forms.Label();
            this.grpStat_A6 = new System.Windows.Forms.GroupBox();
            this.pnlAxis_A6 = new System.Windows.Forms.Panel();
            this.lblAxisPlaceholder_A6 = new System.Windows.Forms.Label();
            this.pnlCyl_A6 = new System.Windows.Forms.Panel();
            this.lblCylPlaceholder_A6 = new System.Windows.Forms.Label();
            this.lblAxisTip_A6 = new System.Windows.Forms.Label();
            this.lblNote_A6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numCleanX_A6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCleanY_A6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCleanZ_A6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSafeZ_A6)).BeginInit();
            this.grpPos_A6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHoldDelay_A6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSignalCount_A6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMotorSpeed_A6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCylWait_A6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInPosWait_A6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStepTimeout_A6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEveryN_A6)).BeginInit();
            this.grpCraft_A6.SuspendLayout();
            this.grpRun_A6.SuspendLayout();
            this.grpStat_A6.SuspendLayout();
            this.pnlAxis_A6.SuspendLayout();
            this.pnlCyl_A6.SuspendLayout();

            // ==================== B6 页：B6 右点胶针 ====================
            this.tabPage_CleanB6.SuspendLayout();
            this.lblTitle_B6 = new System.Windows.Forms.Label();
            this.lblHint_B6 = new System.Windows.Forms.Label();
            this.lblPosCleanX_B6 = new System.Windows.Forms.Label();
            this.numCleanX_B6 = new DevComponents.Editors.DoubleInput();
            this.btnMoveCleanX_B6 = new System.Windows.Forms.Button();
            this.btnTakeCleanX_B6 = new System.Windows.Forms.Button();
            this.lblPosCleanY_B6 = new System.Windows.Forms.Label();
            this.numCleanY_B6 = new DevComponents.Editors.DoubleInput();
            this.btnMoveCleanY_B6 = new System.Windows.Forms.Button();
            this.btnTakeCleanY_B6 = new System.Windows.Forms.Button();
            this.lblPosCleanZ_B6 = new System.Windows.Forms.Label();
            this.numCleanZ_B6 = new DevComponents.Editors.DoubleInput();
            this.btnMoveCleanZ_B6 = new System.Windows.Forms.Button();
            this.btnTakeCleanZ_B6 = new System.Windows.Forms.Button();
            this.lblPosSafeZ_B6 = new System.Windows.Forms.Label();
            this.numSafeZ_B6 = new DevComponents.Editors.DoubleInput();
            this.btnMoveSafeZ_B6 = new System.Windows.Forms.Button();
            this.btnTakeSafeZ_B6 = new System.Windows.Forms.Button();
            this.grpPos_B6 = new System.Windows.Forms.GroupBox();
            this.lblHoldDelay_B6 = new System.Windows.Forms.Label();
            this.numHoldDelay_B6 = new DevComponents.Editors.DoubleInput();
            this.lblSignalCount_B6 = new System.Windows.Forms.Label();
            this.numSignalCount_B6 = new DevComponents.Editors.IntegerInput();
            this.lblMotorSpeed_B6 = new System.Windows.Forms.Label();
            this.numMotorSpeed_B6 = new DevComponents.Editors.DoubleInput();
            this.lblCylWait_B6 = new System.Windows.Forms.Label();
            this.numCylWait_B6 = new DevComponents.Editors.DoubleInput();
            this.lblInPosWait_B6 = new System.Windows.Forms.Label();
            this.numInPosWait_B6 = new DevComponents.Editors.DoubleInput();
            this.lblStepTimeout_B6 = new System.Windows.Forms.Label();
            this.numStepTimeout_B6 = new DevComponents.Editors.DoubleInput();
            this.lblEveryN_B6 = new System.Windows.Forms.Label();
            this.numEveryN_B6 = new DevComponents.Editors.IntegerInput();
            this.lblEveryNTip_B6 = new System.Windows.Forms.Label();
            this.chkCylSensor_B6 = new System.Windows.Forms.CheckBox();
            this.chkCylReverse_B6 = new System.Windows.Forms.CheckBox();
            this.chkCheckTaught_B6 = new System.Windows.Forms.CheckBox();
            this.chkMotorReverse_B6 = new System.Windows.Forms.CheckBox();
            this.btnSave_B6 = new System.Windows.Forms.Button();
            this.btnReload_B6 = new System.Windows.Forms.Button();
            this.btnRefresh_B6 = new System.Windows.Forms.Button();
            this.grpCraft_B6 = new System.Windows.Forms.GroupBox();
            this.btnRun_B6 = new System.Windows.Forms.Button();
            this.btnAbort_B6 = new System.Windows.Forms.Button();
            this.btnReset_B6 = new System.Windows.Forms.Button();
            this.lblStepCap_B6 = new System.Windows.Forms.Label();
            this.lblStep_B6 = new System.Windows.Forms.Label();
            this.lblLoopCap_B6 = new System.Windows.Forms.Label();
            this.lblLoop_B6 = new System.Windows.Forms.Label();
            this.lblElapsedCap_B6 = new System.Windows.Forms.Label();
            this.lblElapsed_B6 = new System.Windows.Forms.Label();
            this.lblResultCap_B6 = new System.Windows.Forms.Label();
            this.lblResult_B6 = new System.Windows.Forms.Label();
            this.lblMsgCap_B6 = new System.Windows.Forms.Label();
            this.lblMsg_B6 = new System.Windows.Forms.Label();
            this.grpRun_B6 = new System.Windows.Forms.GroupBox();
            this.lblAxisXCap_B6 = new System.Windows.Forms.Label();
            this.lblPosX_B6 = new System.Windows.Forms.Label();
            this.lblAxisYCap_B6 = new System.Windows.Forms.Label();
            this.lblPosY_B6 = new System.Windows.Forms.Label();
            this.lblAxisZCap_B6 = new System.Windows.Forms.Label();
            this.lblPosZ_B6 = new System.Windows.Forms.Label();
            this.lblAxisRCap_B6 = new System.Windows.Forms.Label();
            this.lblPosR_B6 = new System.Windows.Forms.Label();
            this.lblCylMCap_B6 = new System.Windows.Forms.Label();
            this.lampCylM_B6 = new System.Windows.Forms.Label();
            this.lblCylOCap_B6 = new System.Windows.Forms.Label();
            this.lampCylO_B6 = new System.Windows.Forms.Label();
            this.lblSignalCap_B6 = new System.Windows.Forms.Label();
            this.lampSignal_B6 = new System.Windows.Forms.Label();
            this.lblSignalTip_B6 = new System.Windows.Forms.Label();
            this.lblOutGlueCap_B6 = new System.Windows.Forms.Label();
            this.lampOutGlue_B6 = new System.Windows.Forms.Label();
            this.lblOutGlueTip_B6 = new System.Windows.Forms.Label();
            this.lblStatNote_B6 = new System.Windows.Forms.Label();
            this.grpStat_B6 = new System.Windows.Forms.GroupBox();
            this.pnlAxis_B6 = new System.Windows.Forms.Panel();
            this.lblAxisPlaceholder_B6 = new System.Windows.Forms.Label();
            this.pnlCyl_B6 = new System.Windows.Forms.Panel();
            this.lblCylPlaceholder_B6 = new System.Windows.Forms.Label();
            this.lblAxisTip_B6 = new System.Windows.Forms.Label();
            this.lblNote_B6 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numCleanX_B6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCleanY_B6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCleanZ_B6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSafeZ_B6)).BeginInit();
            this.grpPos_B6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numHoldDelay_B6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSignalCount_B6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMotorSpeed_B6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCylWait_B6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInPosWait_B6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStepTimeout_B6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEveryN_B6)).BeginInit();
            this.grpCraft_B6.SuspendLayout();
            this.grpRun_B6.SuspendLayout();
            this.grpStat_B6.SuspendLayout();
            this.pnlAxis_B6.SuspendLayout();
            this.pnlCyl_B6.SuspendLayout();
            //
            // lblTitle_A3
            //
            this.lblTitle_A3.AutoSize = false;
            this.lblTitle_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle_A3.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblTitle_A3.Location = new System.Drawing.Point(12, 8);
            this.lblTitle_A3.Name = "lblTitle_A3";
            this.lblTitle_A3.Size = new System.Drawing.Size(760, 26);
            this.lblTitle_A3.TabIndex = 0;
            this.lblTitle_A3.Text = "A3 左下层涂脂针 —— 针头清洗";
            this.lblTitle_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblHint_A3
            //
            this.lblHint_A3.AutoSize = false;
            this.lblHint_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblHint_A3.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblHint_A3.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint_A3.Location = new System.Drawing.Point(12, 36);
            this.lblHint_A3.Name = "lblHint_A3";
            this.lblHint_A3.Size = new System.Drawing.Size(1180, 22);
            this.lblHint_A3.TabIndex = 0;
            this.lblHint_A3.Text = "提示：清洗顺序 = ①打开擦洗气缸 → ②XY 到清洗位 → ③Z 下降到清洗位 → ④气缸闭合 → ⑤延时后拔针 → ⑥气缸打开 → ⑦擦洗电机转到 N 个信号；改完参数先【保存参数】再【一键清洗】。";
            this.lblHint_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosCleanX_A3
            //
            this.lblPosCleanX_A3.AutoSize = false;
            this.lblPosCleanX_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblPosCleanX_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPosCleanX_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosCleanX_A3.Location = new System.Drawing.Point(14, 28);
            this.lblPosCleanX_A3.Name = "lblPosCleanX_A3";
            this.lblPosCleanX_A3.Size = new System.Drawing.Size(150, 24);
            this.lblPosCleanX_A3.TabIndex = 0;
            this.lblPosCleanX_A3.Text = "清洗位 X";
            this.lblPosCleanX_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numCleanX_A3
            //
            this.numCleanX_A3.BackColor = System.Drawing.Color.White;
            this.numCleanX_A3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numCleanX_A3.ButtonFreeText.Checked = true;
            this.numCleanX_A3.DisplayFormat = "0.000";
            this.numCleanX_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numCleanX_A3.ForeColor = System.Drawing.Color.Black;
            this.numCleanX_A3.FreeTextEntryMode = true;
            this.numCleanX_A3.Increment = 0.1D;
            this.numCleanX_A3.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numCleanX_A3.Location = new System.Drawing.Point(168, 27);
            this.numCleanX_A3.MaxValue = 99999D;
            this.numCleanX_A3.MinValue = -99999D;
            this.numCleanX_A3.Name = "numCleanX_A3";
            this.numCleanX_A3.Size = new System.Drawing.Size(106, 27);
            this.numCleanX_A3.TabIndex = 1;
            //
            // btnMoveCleanX_A3
            //
            this.btnMoveCleanX_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnMoveCleanX_A3.Location = new System.Drawing.Point(282, 27);
            this.btnMoveCleanX_A3.Name = "btnMoveCleanX_A3";
            this.btnMoveCleanX_A3.Size = new System.Drawing.Size(56, 25);
            this.btnMoveCleanX_A3.TabIndex = 2;
            this.btnMoveCleanX_A3.Tag = "CleanX";
            this.btnMoveCleanX_A3.Text = "移动";
            this.btnMoveCleanX_A3.UseVisualStyleBackColor = true;
            this.btnMoveCleanX_A3.Click += new System.EventHandler(this.btn_Move_Click);
            //
            // btnTakeCleanX_A3
            //
            this.btnTakeCleanX_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnTakeCleanX_A3.Location = new System.Drawing.Point(342, 27);
            this.btnTakeCleanX_A3.Name = "btnTakeCleanX_A3";
            this.btnTakeCleanX_A3.Size = new System.Drawing.Size(68, 25);
            this.btnTakeCleanX_A3.TabIndex = 3;
            this.btnTakeCleanX_A3.Tag = "CleanX";
            this.btnTakeCleanX_A3.Text = "取当前";
            this.btnTakeCleanX_A3.UseVisualStyleBackColor = true;
            this.btnTakeCleanX_A3.Click += new System.EventHandler(this.btn_Take_Click);
            //
            // lblPosCleanY_A3
            //
            this.lblPosCleanY_A3.AutoSize = false;
            this.lblPosCleanY_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblPosCleanY_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPosCleanY_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosCleanY_A3.Location = new System.Drawing.Point(14, 60);
            this.lblPosCleanY_A3.Name = "lblPosCleanY_A3";
            this.lblPosCleanY_A3.Size = new System.Drawing.Size(150, 24);
            this.lblPosCleanY_A3.TabIndex = 4;
            this.lblPosCleanY_A3.Text = "清洗位 Y";
            this.lblPosCleanY_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numCleanY_A3
            //
            this.numCleanY_A3.BackColor = System.Drawing.Color.White;
            this.numCleanY_A3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numCleanY_A3.ButtonFreeText.Checked = true;
            this.numCleanY_A3.DisplayFormat = "0.000";
            this.numCleanY_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numCleanY_A3.ForeColor = System.Drawing.Color.Black;
            this.numCleanY_A3.FreeTextEntryMode = true;
            this.numCleanY_A3.Increment = 0.1D;
            this.numCleanY_A3.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numCleanY_A3.Location = new System.Drawing.Point(168, 59);
            this.numCleanY_A3.MaxValue = 99999D;
            this.numCleanY_A3.MinValue = -99999D;
            this.numCleanY_A3.Name = "numCleanY_A3";
            this.numCleanY_A3.Size = new System.Drawing.Size(106, 27);
            this.numCleanY_A3.TabIndex = 5;
            //
            // btnMoveCleanY_A3
            //
            this.btnMoveCleanY_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnMoveCleanY_A3.Location = new System.Drawing.Point(282, 59);
            this.btnMoveCleanY_A3.Name = "btnMoveCleanY_A3";
            this.btnMoveCleanY_A3.Size = new System.Drawing.Size(56, 25);
            this.btnMoveCleanY_A3.TabIndex = 6;
            this.btnMoveCleanY_A3.Tag = "CleanY";
            this.btnMoveCleanY_A3.Text = "移动";
            this.btnMoveCleanY_A3.UseVisualStyleBackColor = true;
            this.btnMoveCleanY_A3.Click += new System.EventHandler(this.btn_Move_Click);
            //
            // btnTakeCleanY_A3
            //
            this.btnTakeCleanY_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnTakeCleanY_A3.Location = new System.Drawing.Point(342, 59);
            this.btnTakeCleanY_A3.Name = "btnTakeCleanY_A3";
            this.btnTakeCleanY_A3.Size = new System.Drawing.Size(68, 25);
            this.btnTakeCleanY_A3.TabIndex = 7;
            this.btnTakeCleanY_A3.Tag = "CleanY";
            this.btnTakeCleanY_A3.Text = "取当前";
            this.btnTakeCleanY_A3.UseVisualStyleBackColor = true;
            this.btnTakeCleanY_A3.Click += new System.EventHandler(this.btn_Take_Click);
            //
            // lblPosCleanZ_A3
            //
            this.lblPosCleanZ_A3.AutoSize = false;
            this.lblPosCleanZ_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblPosCleanZ_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPosCleanZ_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosCleanZ_A3.Location = new System.Drawing.Point(14, 92);
            this.lblPosCleanZ_A3.Name = "lblPosCleanZ_A3";
            this.lblPosCleanZ_A3.Size = new System.Drawing.Size(150, 24);
            this.lblPosCleanZ_A3.TabIndex = 8;
            this.lblPosCleanZ_A3.Text = "清洗位 Z（插入深度）";
            this.lblPosCleanZ_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numCleanZ_A3
            //
            this.numCleanZ_A3.BackColor = System.Drawing.Color.White;
            this.numCleanZ_A3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numCleanZ_A3.ButtonFreeText.Checked = true;
            this.numCleanZ_A3.DisplayFormat = "0.000";
            this.numCleanZ_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numCleanZ_A3.ForeColor = System.Drawing.Color.Black;
            this.numCleanZ_A3.FreeTextEntryMode = true;
            this.numCleanZ_A3.Increment = 0.1D;
            this.numCleanZ_A3.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numCleanZ_A3.Location = new System.Drawing.Point(168, 91);
            this.numCleanZ_A3.MaxValue = 99999D;
            this.numCleanZ_A3.MinValue = -99999D;
            this.numCleanZ_A3.Name = "numCleanZ_A3";
            this.numCleanZ_A3.Size = new System.Drawing.Size(106, 27);
            this.numCleanZ_A3.TabIndex = 9;
            //
            // btnMoveCleanZ_A3
            //
            this.btnMoveCleanZ_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnMoveCleanZ_A3.Location = new System.Drawing.Point(282, 91);
            this.btnMoveCleanZ_A3.Name = "btnMoveCleanZ_A3";
            this.btnMoveCleanZ_A3.Size = new System.Drawing.Size(56, 25);
            this.btnMoveCleanZ_A3.TabIndex = 10;
            this.btnMoveCleanZ_A3.Tag = "CleanZ";
            this.btnMoveCleanZ_A3.Text = "移动";
            this.btnMoveCleanZ_A3.UseVisualStyleBackColor = true;
            this.btnMoveCleanZ_A3.Click += new System.EventHandler(this.btn_Move_Click);
            //
            // btnTakeCleanZ_A3
            //
            this.btnTakeCleanZ_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnTakeCleanZ_A3.Location = new System.Drawing.Point(342, 91);
            this.btnTakeCleanZ_A3.Name = "btnTakeCleanZ_A3";
            this.btnTakeCleanZ_A3.Size = new System.Drawing.Size(68, 25);
            this.btnTakeCleanZ_A3.TabIndex = 11;
            this.btnTakeCleanZ_A3.Tag = "CleanZ";
            this.btnTakeCleanZ_A3.Text = "取当前";
            this.btnTakeCleanZ_A3.UseVisualStyleBackColor = true;
            this.btnTakeCleanZ_A3.Click += new System.EventHandler(this.btn_Take_Click);
            //
            // lblPosSafeZ_A3
            //
            this.lblPosSafeZ_A3.AutoSize = false;
            this.lblPosSafeZ_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblPosSafeZ_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPosSafeZ_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosSafeZ_A3.Location = new System.Drawing.Point(14, 124);
            this.lblPosSafeZ_A3.Name = "lblPosSafeZ_A3";
            this.lblPosSafeZ_A3.Size = new System.Drawing.Size(150, 24);
            this.lblPosSafeZ_A3.TabIndex = 12;
            this.lblPosSafeZ_A3.Text = "安全高度 Z（拔针）";
            this.lblPosSafeZ_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numSafeZ_A3
            //
            this.numSafeZ_A3.BackColor = System.Drawing.Color.White;
            this.numSafeZ_A3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numSafeZ_A3.ButtonFreeText.Checked = true;
            this.numSafeZ_A3.DisplayFormat = "0.000";
            this.numSafeZ_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numSafeZ_A3.ForeColor = System.Drawing.Color.Black;
            this.numSafeZ_A3.FreeTextEntryMode = true;
            this.numSafeZ_A3.Increment = 0.1D;
            this.numSafeZ_A3.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numSafeZ_A3.Location = new System.Drawing.Point(168, 123);
            this.numSafeZ_A3.MaxValue = 99999D;
            this.numSafeZ_A3.MinValue = -99999D;
            this.numSafeZ_A3.Name = "numSafeZ_A3";
            this.numSafeZ_A3.Size = new System.Drawing.Size(106, 27);
            this.numSafeZ_A3.TabIndex = 13;
            //
            // btnMoveSafeZ_A3
            //
            this.btnMoveSafeZ_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnMoveSafeZ_A3.Location = new System.Drawing.Point(282, 123);
            this.btnMoveSafeZ_A3.Name = "btnMoveSafeZ_A3";
            this.btnMoveSafeZ_A3.Size = new System.Drawing.Size(56, 25);
            this.btnMoveSafeZ_A3.TabIndex = 14;
            this.btnMoveSafeZ_A3.Tag = "SafeZ";
            this.btnMoveSafeZ_A3.Text = "移动";
            this.btnMoveSafeZ_A3.UseVisualStyleBackColor = true;
            this.btnMoveSafeZ_A3.Click += new System.EventHandler(this.btn_Move_Click);
            //
            // btnTakeSafeZ_A3
            //
            this.btnTakeSafeZ_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnTakeSafeZ_A3.Location = new System.Drawing.Point(342, 123);
            this.btnTakeSafeZ_A3.Name = "btnTakeSafeZ_A3";
            this.btnTakeSafeZ_A3.Size = new System.Drawing.Size(68, 25);
            this.btnTakeSafeZ_A3.TabIndex = 15;
            this.btnTakeSafeZ_A3.Tag = "SafeZ";
            this.btnTakeSafeZ_A3.Text = "取当前";
            this.btnTakeSafeZ_A3.UseVisualStyleBackColor = true;
            this.btnTakeSafeZ_A3.Click += new System.EventHandler(this.btn_Take_Click);
            //
            // grpPos_A3
            //
            this.grpPos_A3.BackColor = System.Drawing.Color.White;
            this.grpPos_A3.Controls.Add(this.lblPosCleanX_A3);
            this.grpPos_A3.Controls.Add(this.numCleanX_A3);
            this.grpPos_A3.Controls.Add(this.btnMoveCleanX_A3);
            this.grpPos_A3.Controls.Add(this.btnTakeCleanX_A3);
            this.grpPos_A3.Controls.Add(this.lblPosCleanY_A3);
            this.grpPos_A3.Controls.Add(this.numCleanY_A3);
            this.grpPos_A3.Controls.Add(this.btnMoveCleanY_A3);
            this.grpPos_A3.Controls.Add(this.btnTakeCleanY_A3);
            this.grpPos_A3.Controls.Add(this.lblPosCleanZ_A3);
            this.grpPos_A3.Controls.Add(this.numCleanZ_A3);
            this.grpPos_A3.Controls.Add(this.btnMoveCleanZ_A3);
            this.grpPos_A3.Controls.Add(this.btnTakeCleanZ_A3);
            this.grpPos_A3.Controls.Add(this.lblPosSafeZ_A3);
            this.grpPos_A3.Controls.Add(this.numSafeZ_A3);
            this.grpPos_A3.Controls.Add(this.btnMoveSafeZ_A3);
            this.grpPos_A3.Controls.Add(this.btnTakeSafeZ_A3);
            this.grpPos_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpPos_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.grpPos_A3.Location = new System.Drawing.Point(10, 62);
            this.grpPos_A3.Name = "grpPos_A3";
            this.grpPos_A3.Size = new System.Drawing.Size(470, 192);
            this.grpPos_A3.TabIndex = 2;
            this.grpPos_A3.TabStop = false;
            this.grpPos_A3.Text = "位置参数（针头清洗坐标，mm）";
            //
            // lblHoldDelay_A3
            //
            this.lblHoldDelay_A3.AutoSize = false;
            this.lblHoldDelay_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblHoldDelay_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblHoldDelay_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblHoldDelay_A3.Location = new System.Drawing.Point(14, 28);
            this.lblHoldDelay_A3.Name = "lblHoldDelay_A3";
            this.lblHoldDelay_A3.Size = new System.Drawing.Size(222, 24);
            this.lblHoldDelay_A3.TabIndex = 0;
            this.lblHoldDelay_A3.Text = "清洗延时（气缸闭合→拔针，s）";
            this.lblHoldDelay_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numHoldDelay_A3
            //
            this.numHoldDelay_A3.BackColor = System.Drawing.Color.White;
            this.numHoldDelay_A3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numHoldDelay_A3.ButtonFreeText.Checked = true;
            this.numHoldDelay_A3.DisplayFormat = "0.00";
            this.numHoldDelay_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numHoldDelay_A3.ForeColor = System.Drawing.Color.Black;
            this.numHoldDelay_A3.FreeTextEntryMode = true;
            this.numHoldDelay_A3.Increment = 0.1D;
            this.numHoldDelay_A3.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numHoldDelay_A3.Location = new System.Drawing.Point(240, 27);
            this.numHoldDelay_A3.MaxValue = 60D;
            this.numHoldDelay_A3.MinValue = 0D;
            this.numHoldDelay_A3.Name = "numHoldDelay_A3";
            this.numHoldDelay_A3.Size = new System.Drawing.Size(96, 27);
            this.numHoldDelay_A3.TabIndex = 1;
            this.numHoldDelay_A3.Value = 1D;
            //
            // lblSignalCount_A3
            //
            this.lblSignalCount_A3.AutoSize = false;
            this.lblSignalCount_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblSignalCount_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblSignalCount_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblSignalCount_A3.Location = new System.Drawing.Point(14, 58);
            this.lblSignalCount_A3.Name = "lblSignalCount_A3";
            this.lblSignalCount_A3.Size = new System.Drawing.Size(222, 24);
            this.lblSignalCount_A3.TabIndex = 2;
            this.lblSignalCount_A3.Text = "擦洗信号次数（够几次停电机）";
            this.lblSignalCount_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numSignalCount_A3
            //
            this.numSignalCount_A3.BackColor = System.Drawing.Color.White;
            this.numSignalCount_A3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numSignalCount_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numSignalCount_A3.ForeColor = System.Drawing.Color.Black;
            this.numSignalCount_A3.Location = new System.Drawing.Point(240, 57);
            this.numSignalCount_A3.MaxValue = 999;
            this.numSignalCount_A3.MinValue = 0;
            this.numSignalCount_A3.Name = "numSignalCount_A3";
            this.numSignalCount_A3.ShowUpDown = true;
            this.numSignalCount_A3.Size = new System.Drawing.Size(96, 27);
            this.numSignalCount_A3.TabIndex = 3;
            this.numSignalCount_A3.Value = 3;
            //
            // lblMotorSpeed_A3
            //
            this.lblMotorSpeed_A3.AutoSize = false;
            this.lblMotorSpeed_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblMotorSpeed_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblMotorSpeed_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblMotorSpeed_A3.Location = new System.Drawing.Point(14, 88);
            this.lblMotorSpeed_A3.Name = "lblMotorSpeed_A3";
            this.lblMotorSpeed_A3.Size = new System.Drawing.Size(222, 24);
            this.lblMotorSpeed_A3.TabIndex = 4;
            this.lblMotorSpeed_A3.Text = "擦洗电机速度（R 轴，单位/秒）";
            this.lblMotorSpeed_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numMotorSpeed_A3
            //
            this.numMotorSpeed_A3.BackColor = System.Drawing.Color.White;
            this.numMotorSpeed_A3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numMotorSpeed_A3.ButtonFreeText.Checked = true;
            this.numMotorSpeed_A3.DisplayFormat = "0.0";
            this.numMotorSpeed_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numMotorSpeed_A3.ForeColor = System.Drawing.Color.Black;
            this.numMotorSpeed_A3.FreeTextEntryMode = true;
            this.numMotorSpeed_A3.Increment = 1D;
            this.numMotorSpeed_A3.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numMotorSpeed_A3.Location = new System.Drawing.Point(240, 87);
            this.numMotorSpeed_A3.MaxValue = 9999D;
            this.numMotorSpeed_A3.MinValue = 0.1D;
            this.numMotorSpeed_A3.Name = "numMotorSpeed_A3";
            this.numMotorSpeed_A3.Size = new System.Drawing.Size(96, 27);
            this.numMotorSpeed_A3.TabIndex = 5;
            this.numMotorSpeed_A3.Value = 20D;
            //
            // lblCylWait_A3
            //
            this.lblCylWait_A3.AutoSize = false;
            this.lblCylWait_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblCylWait_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblCylWait_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblCylWait_A3.Location = new System.Drawing.Point(14, 118);
            this.lblCylWait_A3.Name = "lblCylWait_A3";
            this.lblCylWait_A3.Size = new System.Drawing.Size(222, 24);
            this.lblCylWait_A3.TabIndex = 6;
            this.lblCylWait_A3.Text = "气缸动作后等待（s）";
            this.lblCylWait_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numCylWait_A3
            //
            this.numCylWait_A3.BackColor = System.Drawing.Color.White;
            this.numCylWait_A3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numCylWait_A3.ButtonFreeText.Checked = true;
            this.numCylWait_A3.DisplayFormat = "0.00";
            this.numCylWait_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numCylWait_A3.ForeColor = System.Drawing.Color.Black;
            this.numCylWait_A3.FreeTextEntryMode = true;
            this.numCylWait_A3.Increment = 0.05D;
            this.numCylWait_A3.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numCylWait_A3.Location = new System.Drawing.Point(240, 117);
            this.numCylWait_A3.MaxValue = 10D;
            this.numCylWait_A3.MinValue = 0D;
            this.numCylWait_A3.Name = "numCylWait_A3";
            this.numCylWait_A3.Size = new System.Drawing.Size(96, 27);
            this.numCylWait_A3.TabIndex = 7;
            this.numCylWait_A3.Value = 0.3D;
            //
            // lblInPosWait_A3
            //
            this.lblInPosWait_A3.AutoSize = false;
            this.lblInPosWait_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblInPosWait_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblInPosWait_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblInPosWait_A3.Location = new System.Drawing.Point(14, 148);
            this.lblInPosWait_A3.Name = "lblInPosWait_A3";
            this.lblInPosWait_A3.Size = new System.Drawing.Size(222, 24);
            this.lblInPosWait_A3.TabIndex = 8;
            this.lblInPosWait_A3.Text = "轴到位后等待（s）";
            this.lblInPosWait_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numInPosWait_A3
            //
            this.numInPosWait_A3.BackColor = System.Drawing.Color.White;
            this.numInPosWait_A3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numInPosWait_A3.ButtonFreeText.Checked = true;
            this.numInPosWait_A3.DisplayFormat = "0.00";
            this.numInPosWait_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numInPosWait_A3.ForeColor = System.Drawing.Color.Black;
            this.numInPosWait_A3.FreeTextEntryMode = true;
            this.numInPosWait_A3.Increment = 0.05D;
            this.numInPosWait_A3.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numInPosWait_A3.Location = new System.Drawing.Point(240, 147);
            this.numInPosWait_A3.MaxValue = 10D;
            this.numInPosWait_A3.MinValue = 0D;
            this.numInPosWait_A3.Name = "numInPosWait_A3";
            this.numInPosWait_A3.Size = new System.Drawing.Size(96, 27);
            this.numInPosWait_A3.TabIndex = 9;
            this.numInPosWait_A3.Value = 0.1D;
            //
            // lblStepTimeout_A3
            //
            this.lblStepTimeout_A3.AutoSize = false;
            this.lblStepTimeout_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblStepTimeout_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblStepTimeout_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblStepTimeout_A3.Location = new System.Drawing.Point(14, 178);
            this.lblStepTimeout_A3.Name = "lblStepTimeout_A3";
            this.lblStepTimeout_A3.Size = new System.Drawing.Size(222, 24);
            this.lblStepTimeout_A3.TabIndex = 10;
            this.lblStepTimeout_A3.Text = "单步超时（s）";
            this.lblStepTimeout_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numStepTimeout_A3
            //
            this.numStepTimeout_A3.BackColor = System.Drawing.Color.White;
            this.numStepTimeout_A3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numStepTimeout_A3.ButtonFreeText.Checked = true;
            this.numStepTimeout_A3.DisplayFormat = "0.0";
            this.numStepTimeout_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numStepTimeout_A3.ForeColor = System.Drawing.Color.Black;
            this.numStepTimeout_A3.FreeTextEntryMode = true;
            this.numStepTimeout_A3.Increment = 1D;
            this.numStepTimeout_A3.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numStepTimeout_A3.Location = new System.Drawing.Point(240, 177);
            this.numStepTimeout_A3.MaxValue = 600D;
            this.numStepTimeout_A3.MinValue = 1D;
            this.numStepTimeout_A3.Name = "numStepTimeout_A3";
            this.numStepTimeout_A3.Size = new System.Drawing.Size(96, 27);
            this.numStepTimeout_A3.TabIndex = 11;
            this.numStepTimeout_A3.Value = 15D;
            //
            // lblEveryN_A3
            //
            this.lblEveryN_A3.AutoSize = false;
            this.lblEveryN_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblEveryN_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblEveryN_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblEveryN_A3.Location = new System.Drawing.Point(14, 208);
            this.lblEveryN_A3.Name = "lblEveryN_A3";
            this.lblEveryN_A3.Size = new System.Drawing.Size(222, 24);
            this.lblEveryN_A3.TabIndex = 12;
            this.lblEveryN_A3.Text = "每 N 次申请洗 1 次";
            this.lblEveryN_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numEveryN_A3
            //
            this.numEveryN_A3.BackColor = System.Drawing.Color.White;
            this.numEveryN_A3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numEveryN_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numEveryN_A3.ForeColor = System.Drawing.Color.Black;
            this.numEveryN_A3.Location = new System.Drawing.Point(240, 207);
            this.numEveryN_A3.MaxValue = 999;
            this.numEveryN_A3.MinValue = 1;
            this.numEveryN_A3.Name = "numEveryN_A3";
            this.numEveryN_A3.ShowUpDown = true;
            this.numEveryN_A3.Size = new System.Drawing.Size(96, 27);
            this.numEveryN_A3.TabIndex = 13;
            this.numEveryN_A3.Value = 1;
            //
            // lblEveryNTip_A3
            //
            this.lblEveryNTip_A3.AutoSize = false;
            this.lblEveryNTip_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblEveryNTip_A3.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblEveryNTip_A3.ForeColor = System.Drawing.Color.DimGray;
            this.lblEveryNTip_A3.Location = new System.Drawing.Point(344, 208);
            this.lblEveryNTip_A3.Name = "lblEveryNTip_A3";
            this.lblEveryNTip_A3.Size = new System.Drawing.Size(118, 24);
            this.lblEveryNTip_A3.TabIndex = 14;
            this.lblEveryNTip_A3.Text = "（1 = 每次都洗）";
            this.lblEveryNTip_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // chkCylSensor_A3
            //
            this.chkCylSensor_A3.BackColor = System.Drawing.Color.Transparent;
            this.chkCylSensor_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.chkCylSensor_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.chkCylSensor_A3.Location = new System.Drawing.Point(14, 240);
            this.chkCylSensor_A3.Name = "chkCylSensor_A3";
            this.chkCylSensor_A3.Size = new System.Drawing.Size(440, 24);
            this.chkCylSensor_A3.TabIndex = 15;
            this.chkCylSensor_A3.Text = "擦洗气缸带磁性开关（原点 / 动点到位判断）";
            this.chkCylSensor_A3.UseVisualStyleBackColor = true;
            //
            // chkCylReverse_A3
            //
            this.chkCylReverse_A3.BackColor = System.Drawing.Color.Transparent;
            this.chkCylReverse_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.chkCylReverse_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.chkCylReverse_A3.Location = new System.Drawing.Point(14, 266);
            this.chkCylReverse_A3.Name = "chkCylReverse_A3";
            this.chkCylReverse_A3.Size = new System.Drawing.Size(440, 24);
            this.chkCylReverse_A3.TabIndex = 16;
            this.chkCylReverse_A3.Text = "气缸开合取反（勾选 = 动点是「打开」，缩回是「闭合」）";
            this.chkCylReverse_A3.UseVisualStyleBackColor = true;
            //
            // chkCheckTaught_A3
            //
            this.chkCheckTaught_A3.BackColor = System.Drawing.Color.Transparent;
            this.chkCheckTaught_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.chkCheckTaught_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.chkCheckTaught_A3.Location = new System.Drawing.Point(14, 292);
            this.chkCheckTaught_A3.Name = "chkCheckTaught_A3";
            this.chkCheckTaught_A3.Size = new System.Drawing.Size(440, 24);
            this.chkCheckTaught_A3.TabIndex = 17;
            this.chkCheckTaught_A3.Text = "未示教保护（清洗 X/Y/Z 全为 0 时拒绝动作）";
            this.chkCheckTaught_A3.UseVisualStyleBackColor = true;
            //
            // chkMotorReverse_A3
            //
            this.chkMotorReverse_A3.BackColor = System.Drawing.Color.Transparent;
            this.chkMotorReverse_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.chkMotorReverse_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.chkMotorReverse_A3.Location = new System.Drawing.Point(14, 318);
            this.chkMotorReverse_A3.Name = "chkMotorReverse_A3";
            this.chkMotorReverse_A3.Size = new System.Drawing.Size(440, 24);
            this.chkMotorReverse_A3.TabIndex = 18;
            this.chkMotorReverse_A3.Text = "擦洗电机反转（布卷错方向时勾选）";
            this.chkMotorReverse_A3.UseVisualStyleBackColor = true;
            //
            // btnSave_A3
            //
            this.btnSave_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave_A3.Location = new System.Drawing.Point(14, 346);
            this.btnSave_A3.Name = "btnSave_A3";
            this.btnSave_A3.Size = new System.Drawing.Size(100, 32);
            this.btnSave_A3.TabIndex = 19;
            this.btnSave_A3.Text = "保存参数";
            this.btnSave_A3.UseVisualStyleBackColor = true;
            this.btnSave_A3.Click += new System.EventHandler(this.btn_Save_Click);
            //
            // btnReload_A3
            //
            this.btnReload_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnReload_A3.Location = new System.Drawing.Point(122, 346);
            this.btnReload_A3.Name = "btnReload_A3";
            this.btnReload_A3.Size = new System.Drawing.Size(100, 32);
            this.btnReload_A3.TabIndex = 20;
            this.btnReload_A3.Text = "重新加载";
            this.btnReload_A3.UseVisualStyleBackColor = true;
            this.btnReload_A3.Click += new System.EventHandler(this.btn_Reload_Click);
            //
            // btnRefresh_A3
            //
            this.btnRefresh_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnRefresh_A3.Location = new System.Drawing.Point(230, 346);
            this.btnRefresh_A3.Name = "btnRefresh_A3";
            this.btnRefresh_A3.Size = new System.Drawing.Size(100, 32);
            this.btnRefresh_A3.TabIndex = 21;
            this.btnRefresh_A3.Text = "刷新参数";
            this.btnRefresh_A3.UseVisualStyleBackColor = true;
            this.btnRefresh_A3.Click += new System.EventHandler(this.btn_Refresh_Click);
            //
            // grpCraft_A3
            //
            this.grpCraft_A3.BackColor = System.Drawing.Color.White;
            this.grpCraft_A3.Controls.Add(this.lblHoldDelay_A3);
            this.grpCraft_A3.Controls.Add(this.numHoldDelay_A3);
            this.grpCraft_A3.Controls.Add(this.lblSignalCount_A3);
            this.grpCraft_A3.Controls.Add(this.numSignalCount_A3);
            this.grpCraft_A3.Controls.Add(this.lblMotorSpeed_A3);
            this.grpCraft_A3.Controls.Add(this.numMotorSpeed_A3);
            this.grpCraft_A3.Controls.Add(this.lblCylWait_A3);
            this.grpCraft_A3.Controls.Add(this.numCylWait_A3);
            this.grpCraft_A3.Controls.Add(this.lblInPosWait_A3);
            this.grpCraft_A3.Controls.Add(this.numInPosWait_A3);
            this.grpCraft_A3.Controls.Add(this.lblStepTimeout_A3);
            this.grpCraft_A3.Controls.Add(this.numStepTimeout_A3);
            this.grpCraft_A3.Controls.Add(this.lblEveryN_A3);
            this.grpCraft_A3.Controls.Add(this.numEveryN_A3);
            this.grpCraft_A3.Controls.Add(this.lblEveryNTip_A3);
            this.grpCraft_A3.Controls.Add(this.chkCylSensor_A3);
            this.grpCraft_A3.Controls.Add(this.chkCylReverse_A3);
            this.grpCraft_A3.Controls.Add(this.chkCheckTaught_A3);
            this.grpCraft_A3.Controls.Add(this.chkMotorReverse_A3);
            this.grpCraft_A3.Controls.Add(this.btnSave_A3);
            this.grpCraft_A3.Controls.Add(this.btnReload_A3);
            this.grpCraft_A3.Controls.Add(this.btnRefresh_A3);
            this.grpCraft_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpCraft_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.grpCraft_A3.Location = new System.Drawing.Point(10, 264);
            this.grpCraft_A3.Name = "grpCraft_A3";
            this.grpCraft_A3.Size = new System.Drawing.Size(470, 380);
            this.grpCraft_A3.TabIndex = 3;
            this.grpCraft_A3.TabStop = false;
            this.grpCraft_A3.Text = "工艺参数（清洗时序）";
            //
            // btnRun_A3
            //
            this.btnRun_A3.BackColor = System.Drawing.Color.FromArgb(146, 208, 80);
            this.btnRun_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.btnRun_A3.Location = new System.Drawing.Point(18, 28);
            this.btnRun_A3.Name = "btnRun_A3";
            this.btnRun_A3.Size = new System.Drawing.Size(180, 54);
            this.btnRun_A3.TabIndex = 0;
            this.btnRun_A3.Text = "一键清洗";
            this.btnRun_A3.UseVisualStyleBackColor = false;
            this.btnRun_A3.Click += new System.EventHandler(this.btn_Run_Click);
            //
            // btnAbort_A3
            //
            this.btnAbort_A3.BackColor = System.Drawing.Color.FromArgb(255, 192, 128);
            this.btnAbort_A3.Enabled = false;
            this.btnAbort_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnAbort_A3.Location = new System.Drawing.Point(210, 28);
            this.btnAbort_A3.Name = "btnAbort_A3";
            this.btnAbort_A3.Size = new System.Drawing.Size(120, 54);
            this.btnAbort_A3.TabIndex = 1;
            this.btnAbort_A3.Text = "中止（收尾）";
            this.btnAbort_A3.UseVisualStyleBackColor = false;
            this.btnAbort_A3.Click += new System.EventHandler(this.btn_Abort_Click);
            //
            // btnReset_A3
            //
            this.btnReset_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnReset_A3.Location = new System.Drawing.Point(340, 28);
            this.btnReset_A3.Name = "btnReset_A3";
            this.btnReset_A3.Size = new System.Drawing.Size(66, 54);
            this.btnReset_A3.TabIndex = 2;
            this.btnReset_A3.Text = "复位状态";
            this.btnReset_A3.UseVisualStyleBackColor = true;
            this.btnReset_A3.Click += new System.EventHandler(this.btn_Reset_Click);
            //
            // lblStepCap_A3
            //
            this.lblStepCap_A3.AutoSize = false;
            this.lblStepCap_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblStepCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblStepCap_A3.ForeColor = System.Drawing.Color.FromArgb(26, 52, 84);
            this.lblStepCap_A3.Location = new System.Drawing.Point(18, 96);
            this.lblStepCap_A3.Name = "lblStepCap_A3";
            this.lblStepCap_A3.Size = new System.Drawing.Size(80, 22);
            this.lblStepCap_A3.TabIndex = 3;
            this.lblStepCap_A3.Text = "当前步骤";
            this.lblStepCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblStep_A3
            //
            this.lblStep_A3.AutoSize = false;
            this.lblStep_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblStep_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblStep_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblStep_A3.Location = new System.Drawing.Point(100, 96);
            this.lblStep_A3.Name = "lblStep_A3";
            this.lblStep_A3.Size = new System.Drawing.Size(310, 22);
            this.lblStep_A3.TabIndex = 4;
            this.lblStep_A3.Text = "空闲";
            this.lblStep_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblLoopCap_A3
            //
            this.lblLoopCap_A3.AutoSize = false;
            this.lblLoopCap_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblLoopCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblLoopCap_A3.ForeColor = System.Drawing.Color.FromArgb(26, 52, 84);
            this.lblLoopCap_A3.Location = new System.Drawing.Point(18, 124);
            this.lblLoopCap_A3.Name = "lblLoopCap_A3";
            this.lblLoopCap_A3.Size = new System.Drawing.Size(80, 22);
            this.lblLoopCap_A3.TabIndex = 5;
            this.lblLoopCap_A3.Text = "擦洗信号";
            this.lblLoopCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblLoop_A3
            //
            this.lblLoop_A3.AutoSize = false;
            this.lblLoop_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblLoop_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLoop_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblLoop_A3.Location = new System.Drawing.Point(100, 124);
            this.lblLoop_A3.Name = "lblLoop_A3";
            this.lblLoop_A3.Size = new System.Drawing.Size(310, 22);
            this.lblLoop_A3.TabIndex = 6;
            this.lblLoop_A3.Text = "0 / 0";
            this.lblLoop_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblElapsedCap_A3
            //
            this.lblElapsedCap_A3.AutoSize = false;
            this.lblElapsedCap_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblElapsedCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblElapsedCap_A3.ForeColor = System.Drawing.Color.FromArgb(26, 52, 84);
            this.lblElapsedCap_A3.Location = new System.Drawing.Point(18, 152);
            this.lblElapsedCap_A3.Name = "lblElapsedCap_A3";
            this.lblElapsedCap_A3.Size = new System.Drawing.Size(80, 22);
            this.lblElapsedCap_A3.TabIndex = 7;
            this.lblElapsedCap_A3.Text = "耗时";
            this.lblElapsedCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblElapsed_A3
            //
            this.lblElapsed_A3.AutoSize = false;
            this.lblElapsed_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblElapsed_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblElapsed_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblElapsed_A3.Location = new System.Drawing.Point(100, 152);
            this.lblElapsed_A3.Name = "lblElapsed_A3";
            this.lblElapsed_A3.Size = new System.Drawing.Size(310, 22);
            this.lblElapsed_A3.TabIndex = 8;
            this.lblElapsed_A3.Text = "0.0 s";
            this.lblElapsed_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblResultCap_A3
            //
            this.lblResultCap_A3.AutoSize = false;
            this.lblResultCap_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblResultCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultCap_A3.ForeColor = System.Drawing.Color.FromArgb(26, 52, 84);
            this.lblResultCap_A3.Location = new System.Drawing.Point(18, 180);
            this.lblResultCap_A3.Name = "lblResultCap_A3";
            this.lblResultCap_A3.Size = new System.Drawing.Size(80, 22);
            this.lblResultCap_A3.TabIndex = 9;
            this.lblResultCap_A3.Text = "上次结果";
            this.lblResultCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblResult_A3
            //
            this.lblResult_A3.AutoSize = false;
            this.lblResult_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblResult_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblResult_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblResult_A3.Location = new System.Drawing.Point(100, 180);
            this.lblResult_A3.Name = "lblResult_A3";
            this.lblResult_A3.Size = new System.Drawing.Size(310, 22);
            this.lblResult_A3.TabIndex = 10;
            this.lblResult_A3.Text = "—";
            this.lblResult_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblMsgCap_A3
            //
            this.lblMsgCap_A3.AutoSize = false;
            this.lblMsgCap_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblMsgCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblMsgCap_A3.ForeColor = System.Drawing.Color.FromArgb(26, 52, 84);
            this.lblMsgCap_A3.Location = new System.Drawing.Point(18, 208);
            this.lblMsgCap_A3.Name = "lblMsgCap_A3";
            this.lblMsgCap_A3.Size = new System.Drawing.Size(80, 22);
            this.lblMsgCap_A3.TabIndex = 11;
            this.lblMsgCap_A3.Text = "消息";
            this.lblMsgCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblMsg_A3
            //
            this.lblMsg_A3.AutoSize = false;
            this.lblMsg_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblMsg_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblMsg_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblMsg_A3.Location = new System.Drawing.Point(100, 208);
            this.lblMsg_A3.Name = "lblMsg_A3";
            this.lblMsg_A3.Size = new System.Drawing.Size(310, 34);
            this.lblMsg_A3.TabIndex = 12;
            this.lblMsg_A3.Text = "未开始";
            this.lblMsg_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // grpRun_A3
            //
            this.grpRun_A3.BackColor = System.Drawing.Color.White;
            this.grpRun_A3.Controls.Add(this.btnRun_A3);
            this.grpRun_A3.Controls.Add(this.btnAbort_A3);
            this.grpRun_A3.Controls.Add(this.btnReset_A3);
            this.grpRun_A3.Controls.Add(this.lblStepCap_A3);
            this.grpRun_A3.Controls.Add(this.lblStep_A3);
            this.grpRun_A3.Controls.Add(this.lblLoopCap_A3);
            this.grpRun_A3.Controls.Add(this.lblLoop_A3);
            this.grpRun_A3.Controls.Add(this.lblElapsedCap_A3);
            this.grpRun_A3.Controls.Add(this.lblElapsed_A3);
            this.grpRun_A3.Controls.Add(this.lblResultCap_A3);
            this.grpRun_A3.Controls.Add(this.lblResult_A3);
            this.grpRun_A3.Controls.Add(this.lblMsgCap_A3);
            this.grpRun_A3.Controls.Add(this.lblMsg_A3);
            this.grpRun_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpRun_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.grpRun_A3.Location = new System.Drawing.Point(490, 62);
            this.grpRun_A3.Name = "grpRun_A3";
            this.grpRun_A3.Size = new System.Drawing.Size(420, 250);
            this.grpRun_A3.TabIndex = 4;
            this.grpRun_A3.TabStop = false;
            this.grpRun_A3.Text = "手动一键运动（调用已有清洗流程）";
            //
            // lblAxisXCap_A3
            //
            this.lblAxisXCap_A3.AutoSize = false;
            this.lblAxisXCap_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisXCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblAxisXCap_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblAxisXCap_A3.Location = new System.Drawing.Point(14, 28);
            this.lblAxisXCap_A3.Name = "lblAxisXCap_A3";
            this.lblAxisXCap_A3.Size = new System.Drawing.Size(150, 22);
            this.lblAxisXCap_A3.TabIndex = 0;
            this.lblAxisXCap_A3.Text = "X 轴";
            this.lblAxisXCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosX_A3
            //
            this.lblPosX_A3.AutoSize = false;
            this.lblPosX_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblPosX_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblPosX_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosX_A3.Location = new System.Drawing.Point(170, 28);
            this.lblPosX_A3.Name = "lblPosX_A3";
            this.lblPosX_A3.Size = new System.Drawing.Size(110, 22);
            this.lblPosX_A3.TabIndex = 1;
            this.lblPosX_A3.Text = "0.000";
            this.lblPosX_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAxisYCap_A3
            //
            this.lblAxisYCap_A3.AutoSize = false;
            this.lblAxisYCap_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisYCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblAxisYCap_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblAxisYCap_A3.Location = new System.Drawing.Point(14, 56);
            this.lblAxisYCap_A3.Name = "lblAxisYCap_A3";
            this.lblAxisYCap_A3.Size = new System.Drawing.Size(150, 22);
            this.lblAxisYCap_A3.TabIndex = 2;
            this.lblAxisYCap_A3.Text = "Y 轴";
            this.lblAxisYCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosY_A3
            //
            this.lblPosY_A3.AutoSize = false;
            this.lblPosY_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblPosY_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblPosY_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosY_A3.Location = new System.Drawing.Point(170, 56);
            this.lblPosY_A3.Name = "lblPosY_A3";
            this.lblPosY_A3.Size = new System.Drawing.Size(110, 22);
            this.lblPosY_A3.TabIndex = 3;
            this.lblPosY_A3.Text = "0.000";
            this.lblPosY_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAxisZCap_A3
            //
            this.lblAxisZCap_A3.AutoSize = false;
            this.lblAxisZCap_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisZCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblAxisZCap_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblAxisZCap_A3.Location = new System.Drawing.Point(14, 84);
            this.lblAxisZCap_A3.Name = "lblAxisZCap_A3";
            this.lblAxisZCap_A3.Size = new System.Drawing.Size(150, 22);
            this.lblAxisZCap_A3.TabIndex = 4;
            this.lblAxisZCap_A3.Text = "Z 轴";
            this.lblAxisZCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosZ_A3
            //
            this.lblPosZ_A3.AutoSize = false;
            this.lblPosZ_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblPosZ_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblPosZ_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosZ_A3.Location = new System.Drawing.Point(170, 84);
            this.lblPosZ_A3.Name = "lblPosZ_A3";
            this.lblPosZ_A3.Size = new System.Drawing.Size(110, 22);
            this.lblPosZ_A3.TabIndex = 5;
            this.lblPosZ_A3.Text = "0.000";
            this.lblPosZ_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAxisRCap_A3
            //
            this.lblAxisRCap_A3.AutoSize = false;
            this.lblAxisRCap_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisRCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblAxisRCap_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblAxisRCap_A3.Location = new System.Drawing.Point(14, 112);
            this.lblAxisRCap_A3.Name = "lblAxisRCap_A3";
            this.lblAxisRCap_A3.Size = new System.Drawing.Size(150, 22);
            this.lblAxisRCap_A3.TabIndex = 6;
            this.lblAxisRCap_A3.Text = "R 轴（擦洗电机）";
            this.lblAxisRCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosR_A3
            //
            this.lblPosR_A3.AutoSize = false;
            this.lblPosR_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblPosR_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblPosR_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosR_A3.Location = new System.Drawing.Point(170, 112);
            this.lblPosR_A3.Name = "lblPosR_A3";
            this.lblPosR_A3.Size = new System.Drawing.Size(110, 22);
            this.lblPosR_A3.TabIndex = 7;
            this.lblPosR_A3.Text = "0.000";
            this.lblPosR_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblCylMCap_A3
            //
            this.lblCylMCap_A3.AutoSize = false;
            this.lblCylMCap_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblCylMCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblCylMCap_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblCylMCap_A3.Location = new System.Drawing.Point(14, 148);
            this.lblCylMCap_A3.Name = "lblCylMCap_A3";
            this.lblCylMCap_A3.Size = new System.Drawing.Size(110, 22);
            this.lblCylMCap_A3.TabIndex = 8;
            this.lblCylMCap_A3.Text = "擦洗气缸 动点";
            this.lblCylMCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lampCylM_A3
            //
            this.lampCylM_A3.BackColor = System.Drawing.Color.Gray;
            this.lampCylM_A3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lampCylM_A3.Location = new System.Drawing.Point(130, 152);
            this.lampCylM_A3.Name = "lampCylM_A3";
            this.lampCylM_A3.Size = new System.Drawing.Size(14, 14);
            this.lampCylM_A3.TabIndex = 9;
            //
            // lblCylOCap_A3
            //
            this.lblCylOCap_A3.AutoSize = false;
            this.lblCylOCap_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblCylOCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblCylOCap_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblCylOCap_A3.Location = new System.Drawing.Point(180, 148);
            this.lblCylOCap_A3.Name = "lblCylOCap_A3";
            this.lblCylOCap_A3.Size = new System.Drawing.Size(60, 22);
            this.lblCylOCap_A3.TabIndex = 10;
            this.lblCylOCap_A3.Text = "原点";
            this.lblCylOCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lampCylO_A3
            //
            this.lampCylO_A3.BackColor = System.Drawing.Color.Gray;
            this.lampCylO_A3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lampCylO_A3.Location = new System.Drawing.Point(240, 152);
            this.lampCylO_A3.Name = "lampCylO_A3";
            this.lampCylO_A3.Size = new System.Drawing.Size(14, 14);
            this.lampCylO_A3.TabIndex = 11;
            //
            // lblSignalCap_A3
            //
            this.lblSignalCap_A3.AutoSize = false;
            this.lblSignalCap_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblSignalCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblSignalCap_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblSignalCap_A3.Location = new System.Drawing.Point(14, 176);
            this.lblSignalCap_A3.Name = "lblSignalCap_A3";
            this.lblSignalCap_A3.Size = new System.Drawing.Size(110, 22);
            this.lblSignalCap_A3.TabIndex = 12;
            this.lblSignalCap_A3.Text = "擦洗信号（计长）";
            this.lblSignalCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lampSignal_A3
            //
            this.lampSignal_A3.BackColor = System.Drawing.Color.Gray;
            this.lampSignal_A3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lampSignal_A3.Location = new System.Drawing.Point(130, 180);
            this.lampSignal_A3.Name = "lampSignal_A3";
            this.lampSignal_A3.Size = new System.Drawing.Size(14, 14);
            this.lampSignal_A3.TabIndex = 13;
            //
            // lblSignalTip_A3
            //
            this.lblSignalTip_A3.AutoSize = false;
            this.lblSignalTip_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblSignalTip_A3.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblSignalTip_A3.ForeColor = System.Drawing.Color.DimGray;
            this.lblSignalTip_A3.Location = new System.Drawing.Point(160, 176);
            this.lblSignalTip_A3.Name = "lblSignalTip_A3";
            this.lblSignalTip_A3.Size = new System.Drawing.Size(240, 22);
            this.lblSignalTip_A3.TabIndex = 14;
            this.lblSignalTip_A3.Text = "（电机每过一个标记闪一次）";
            this.lblSignalTip_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblOutGlueCap_A3
            //
            this.lblOutGlueCap_A3.AutoSize = false;
            this.lblOutGlueCap_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblOutGlueCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblOutGlueCap_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblOutGlueCap_A3.Location = new System.Drawing.Point(14, 204);
            this.lblOutGlueCap_A3.Name = "lblOutGlueCap_A3";
            this.lblOutGlueCap_A3.Size = new System.Drawing.Size(110, 22);
            this.lblOutGlueCap_A3.TabIndex = 15;
            this.lblOutGlueCap_A3.Text = "出胶输出";
            this.lblOutGlueCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lampOutGlue_A3
            //
            this.lampOutGlue_A3.BackColor = System.Drawing.Color.Gray;
            this.lampOutGlue_A3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lampOutGlue_A3.Location = new System.Drawing.Point(130, 208);
            this.lampOutGlue_A3.Name = "lampOutGlue_A3";
            this.lampOutGlue_A3.Size = new System.Drawing.Size(14, 14);
            this.lampOutGlue_A3.TabIndex = 16;
            //
            // lblOutGlueTip_A3
            //
            this.lblOutGlueTip_A3.AutoSize = false;
            this.lblOutGlueTip_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblOutGlueTip_A3.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblOutGlueTip_A3.ForeColor = System.Drawing.Color.DimGray;
            this.lblOutGlueTip_A3.Location = new System.Drawing.Point(160, 204);
            this.lblOutGlueTip_A3.Name = "lblOutGlueTip_A3";
            this.lblOutGlueTip_A3.Size = new System.Drawing.Size(240, 22);
            this.lblOutGlueTip_A3.TabIndex = 17;
            this.lblOutGlueTip_A3.Text = "（清洗全过程强制关闭）";
            this.lblOutGlueTip_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblStatNote_A3
            //
            this.lblStatNote_A3.AutoSize = false;
            this.lblStatNote_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblStatNote_A3.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblStatNote_A3.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatNote_A3.Location = new System.Drawing.Point(14, 230);
            this.lblStatNote_A3.Name = "lblStatNote_A3";
            this.lblStatNote_A3.Size = new System.Drawing.Size(390, 62);
            this.lblStatNote_A3.TabIndex = 18;
            this.lblStatNote_A3.Text = "说明：位置参数改完点【保存参数】，会同时写入\r\nStationPara.ini；工艺参数写入 NeedlePara.ini。\r\n【移动】/【取当前】只动轴，不改参数。";
            this.lblStatNote_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // grpStat_A3
            //
            this.grpStat_A3.BackColor = System.Drawing.Color.White;
            this.grpStat_A3.Controls.Add(this.lblAxisXCap_A3);
            this.grpStat_A3.Controls.Add(this.lblPosX_A3);
            this.grpStat_A3.Controls.Add(this.lblAxisYCap_A3);
            this.grpStat_A3.Controls.Add(this.lblPosY_A3);
            this.grpStat_A3.Controls.Add(this.lblAxisZCap_A3);
            this.grpStat_A3.Controls.Add(this.lblPosZ_A3);
            this.grpStat_A3.Controls.Add(this.lblAxisRCap_A3);
            this.grpStat_A3.Controls.Add(this.lblPosR_A3);
            this.grpStat_A3.Controls.Add(this.lblCylMCap_A3);
            this.grpStat_A3.Controls.Add(this.lampCylM_A3);
            this.grpStat_A3.Controls.Add(this.lblCylOCap_A3);
            this.grpStat_A3.Controls.Add(this.lampCylO_A3);
            this.grpStat_A3.Controls.Add(this.lblSignalCap_A3);
            this.grpStat_A3.Controls.Add(this.lampSignal_A3);
            this.grpStat_A3.Controls.Add(this.lblSignalTip_A3);
            this.grpStat_A3.Controls.Add(this.lblOutGlueCap_A3);
            this.grpStat_A3.Controls.Add(this.lampOutGlue_A3);
            this.grpStat_A3.Controls.Add(this.lblOutGlueTip_A3);
            this.grpStat_A3.Controls.Add(this.lblStatNote_A3);
            this.grpStat_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpStat_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.grpStat_A3.Location = new System.Drawing.Point(490, 322);
            this.grpStat_A3.Name = "grpStat_A3";
            this.grpStat_A3.Size = new System.Drawing.Size(420, 306);
            this.grpStat_A3.TabIndex = 5;
            this.grpStat_A3.TabStop = false;
            this.grpStat_A3.Text = "实时状态";
            //
            // pnlAxis_A3
            //
            this.pnlAxis_A3.BackColor = System.Drawing.Color.White;
            this.pnlAxis_A3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAxis_A3.Controls.Add(this.lblAxisPlaceholder_A3);
            this.pnlAxis_A3.Location = new System.Drawing.Point(920, 62);
            this.pnlAxis_A3.Name = "pnlAxis_A3";
            this.pnlAxis_A3.Size = new System.Drawing.Size(276, 452);
            this.pnlAxis_A3.TabIndex = 6;
            //
            // lblAxisPlaceholder_A3
            //
            this.lblAxisPlaceholder_A3.AutoSize = false;
            this.lblAxisPlaceholder_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisPlaceholder_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblAxisPlaceholder_A3.ForeColor = System.Drawing.Color.DimGray;
            this.lblAxisPlaceholder_A3.Location = new System.Drawing.Point(14, 14);
            this.lblAxisPlaceholder_A3.Name = "lblAxisPlaceholder_A3";
            this.lblAxisPlaceholder_A3.Size = new System.Drawing.Size(240, 24);
            this.lblAxisPlaceholder_A3.TabIndex = 0;
            this.lblAxisPlaceholder_A3.Text = "（轴操作窗口：运行时载入）";
            this.lblAxisPlaceholder_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlCyl_A3
            //
            this.pnlCyl_A3.BackColor = System.Drawing.Color.White;
            this.pnlCyl_A3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCyl_A3.Controls.Add(this.lblCylPlaceholder_A3);
            this.pnlCyl_A3.Location = new System.Drawing.Point(920, 522);
            this.pnlCyl_A3.Name = "pnlCyl_A3";
            this.pnlCyl_A3.Size = new System.Drawing.Size(276, 120);
            this.pnlCyl_A3.TabIndex = 7;
            //
            // lblCylPlaceholder_A3
            //
            this.lblCylPlaceholder_A3.AutoSize = false;
            this.lblCylPlaceholder_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblCylPlaceholder_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblCylPlaceholder_A3.ForeColor = System.Drawing.Color.DimGray;
            this.lblCylPlaceholder_A3.Location = new System.Drawing.Point(14, 14);
            this.lblCylPlaceholder_A3.Name = "lblCylPlaceholder_A3";
            this.lblCylPlaceholder_A3.Size = new System.Drawing.Size(240, 24);
            this.lblCylPlaceholder_A3.TabIndex = 0;
            this.lblCylPlaceholder_A3.Text = "（擦洗气缸窗口：运行时载入）";
            this.lblCylPlaceholder_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAxisTip_A3
            //
            this.lblAxisTip_A3.AutoSize = false;
            this.lblAxisTip_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisTip_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblAxisTip_A3.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblAxisTip_A3.Location = new System.Drawing.Point(1206, 62);
            this.lblAxisTip_A3.Name = "lblAxisTip_A3";
            this.lblAxisTip_A3.Size = new System.Drawing.Size(280, 22);
            this.lblAxisTip_A3.TabIndex = 8;
            this.lblAxisTip_A3.Text = "本工位轴手动操作";
            this.lblAxisTip_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblNote_A3
            //
            this.lblNote_A3.AutoSize = false;
            this.lblNote_A3.BackColor = System.Drawing.Color.Transparent;
            this.lblNote_A3.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblNote_A3.ForeColor = System.Drawing.Color.DimGray;
            this.lblNote_A3.Location = new System.Drawing.Point(1206, 92);
            this.lblNote_A3.Name = "lblNote_A3";
            this.lblNote_A3.Size = new System.Drawing.Size(280, 470);
            this.lblNote_A3.TabIndex = 9;
            this.lblNote_A3.Text = "清洗动作顺序（流程内部）：\r\n1） 气缸打开（让开），针头才能下降；\r\n2） XY 到清洗位，Z 降到插入深度；\r\n3） 气缸闭合夹住针头，按「清洗延时」停；\r\n4） Z 抬到安全高度拔针，胶被擦掉；\r\n5） 气缸打开，擦洗电机转动卷走脏布；\r\n6） 每来一个「擦洗信号」计 1 次，够\r\n    「信号次数」就停电机，清洗结束。\r\n\r\n信号次数越多，布卷得越远（换到干净面）；\r\n换布卷后一般 3~5 次，脏得快就加大。\r\n\r\n布卷错方向 / 越洗越脏：勾选「擦洗电机\r\n反转」，不要改线，也不要把速度填负数。\r\n擦了老半天不结束：单步超时要比「两个擦洗\r\n信号之间的间隔」长，否则会被判超时报警。\r\n\r\n示教顺序建议：\r\n1） 轴操作窗把 Z 抬到安全高度；\r\n2） 手动开到擦洗块上方，取当前填 X/Y；\r\n3） 慢速下探到清洗深度，取当前填 Z；\r\n4） 保存参数 → 一键清洗，验证整套动作。";
            this.lblNote_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTitle_A6
            //
            this.lblTitle_A6.AutoSize = false;
            this.lblTitle_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle_A6.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblTitle_A6.Location = new System.Drawing.Point(12, 8);
            this.lblTitle_A6.Name = "lblTitle_A6";
            this.lblTitle_A6.Size = new System.Drawing.Size(760, 26);
            this.lblTitle_A6.TabIndex = 0;
            this.lblTitle_A6.Text = "A6 左上层涂脂针 —— 针头清洗";
            this.lblTitle_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblHint_A6
            //
            this.lblHint_A6.AutoSize = false;
            this.lblHint_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblHint_A6.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblHint_A6.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint_A6.Location = new System.Drawing.Point(12, 36);
            this.lblHint_A6.Name = "lblHint_A6";
            this.lblHint_A6.Size = new System.Drawing.Size(1180, 22);
            this.lblHint_A6.TabIndex = 0;
            this.lblHint_A6.Text = "提示：清洗顺序 = ①打开擦洗气缸 → ②XY 到清洗位 → ③Z 下降到清洗位 → ④气缸闭合 → ⑤延时后拔针 → ⑥气缸打开 → ⑦擦洗电机转到 N 个信号；改完参数先【保存参数】再【一键清洗】。";
            this.lblHint_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosCleanX_A6
            //
            this.lblPosCleanX_A6.AutoSize = false;
            this.lblPosCleanX_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblPosCleanX_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPosCleanX_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosCleanX_A6.Location = new System.Drawing.Point(14, 28);
            this.lblPosCleanX_A6.Name = "lblPosCleanX_A6";
            this.lblPosCleanX_A6.Size = new System.Drawing.Size(150, 24);
            this.lblPosCleanX_A6.TabIndex = 0;
            this.lblPosCleanX_A6.Text = "清洗位 X";
            this.lblPosCleanX_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numCleanX_A6
            //
            this.numCleanX_A6.BackColor = System.Drawing.Color.White;
            this.numCleanX_A6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numCleanX_A6.ButtonFreeText.Checked = true;
            this.numCleanX_A6.DisplayFormat = "0.000";
            this.numCleanX_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numCleanX_A6.ForeColor = System.Drawing.Color.Black;
            this.numCleanX_A6.FreeTextEntryMode = true;
            this.numCleanX_A6.Increment = 0.1D;
            this.numCleanX_A6.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numCleanX_A6.Location = new System.Drawing.Point(168, 27);
            this.numCleanX_A6.MaxValue = 99999D;
            this.numCleanX_A6.MinValue = -99999D;
            this.numCleanX_A6.Name = "numCleanX_A6";
            this.numCleanX_A6.Size = new System.Drawing.Size(106, 27);
            this.numCleanX_A6.TabIndex = 1;
            //
            // btnMoveCleanX_A6
            //
            this.btnMoveCleanX_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnMoveCleanX_A6.Location = new System.Drawing.Point(282, 27);
            this.btnMoveCleanX_A6.Name = "btnMoveCleanX_A6";
            this.btnMoveCleanX_A6.Size = new System.Drawing.Size(56, 25);
            this.btnMoveCleanX_A6.TabIndex = 2;
            this.btnMoveCleanX_A6.Tag = "CleanX";
            this.btnMoveCleanX_A6.Text = "移动";
            this.btnMoveCleanX_A6.UseVisualStyleBackColor = true;
            this.btnMoveCleanX_A6.Click += new System.EventHandler(this.btn_Move_Click);
            //
            // btnTakeCleanX_A6
            //
            this.btnTakeCleanX_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnTakeCleanX_A6.Location = new System.Drawing.Point(342, 27);
            this.btnTakeCleanX_A6.Name = "btnTakeCleanX_A6";
            this.btnTakeCleanX_A6.Size = new System.Drawing.Size(68, 25);
            this.btnTakeCleanX_A6.TabIndex = 3;
            this.btnTakeCleanX_A6.Tag = "CleanX";
            this.btnTakeCleanX_A6.Text = "取当前";
            this.btnTakeCleanX_A6.UseVisualStyleBackColor = true;
            this.btnTakeCleanX_A6.Click += new System.EventHandler(this.btn_Take_Click);
            //
            // lblPosCleanY_A6
            //
            this.lblPosCleanY_A6.AutoSize = false;
            this.lblPosCleanY_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblPosCleanY_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPosCleanY_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosCleanY_A6.Location = new System.Drawing.Point(14, 60);
            this.lblPosCleanY_A6.Name = "lblPosCleanY_A6";
            this.lblPosCleanY_A6.Size = new System.Drawing.Size(150, 24);
            this.lblPosCleanY_A6.TabIndex = 4;
            this.lblPosCleanY_A6.Text = "清洗位 Y";
            this.lblPosCleanY_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numCleanY_A6
            //
            this.numCleanY_A6.BackColor = System.Drawing.Color.White;
            this.numCleanY_A6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numCleanY_A6.ButtonFreeText.Checked = true;
            this.numCleanY_A6.DisplayFormat = "0.000";
            this.numCleanY_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numCleanY_A6.ForeColor = System.Drawing.Color.Black;
            this.numCleanY_A6.FreeTextEntryMode = true;
            this.numCleanY_A6.Increment = 0.1D;
            this.numCleanY_A6.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numCleanY_A6.Location = new System.Drawing.Point(168, 59);
            this.numCleanY_A6.MaxValue = 99999D;
            this.numCleanY_A6.MinValue = -99999D;
            this.numCleanY_A6.Name = "numCleanY_A6";
            this.numCleanY_A6.Size = new System.Drawing.Size(106, 27);
            this.numCleanY_A6.TabIndex = 5;
            //
            // btnMoveCleanY_A6
            //
            this.btnMoveCleanY_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnMoveCleanY_A6.Location = new System.Drawing.Point(282, 59);
            this.btnMoveCleanY_A6.Name = "btnMoveCleanY_A6";
            this.btnMoveCleanY_A6.Size = new System.Drawing.Size(56, 25);
            this.btnMoveCleanY_A6.TabIndex = 6;
            this.btnMoveCleanY_A6.Tag = "CleanY";
            this.btnMoveCleanY_A6.Text = "移动";
            this.btnMoveCleanY_A6.UseVisualStyleBackColor = true;
            this.btnMoveCleanY_A6.Click += new System.EventHandler(this.btn_Move_Click);
            //
            // btnTakeCleanY_A6
            //
            this.btnTakeCleanY_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnTakeCleanY_A6.Location = new System.Drawing.Point(342, 59);
            this.btnTakeCleanY_A6.Name = "btnTakeCleanY_A6";
            this.btnTakeCleanY_A6.Size = new System.Drawing.Size(68, 25);
            this.btnTakeCleanY_A6.TabIndex = 7;
            this.btnTakeCleanY_A6.Tag = "CleanY";
            this.btnTakeCleanY_A6.Text = "取当前";
            this.btnTakeCleanY_A6.UseVisualStyleBackColor = true;
            this.btnTakeCleanY_A6.Click += new System.EventHandler(this.btn_Take_Click);
            //
            // lblPosCleanZ_A6
            //
            this.lblPosCleanZ_A6.AutoSize = false;
            this.lblPosCleanZ_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblPosCleanZ_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPosCleanZ_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosCleanZ_A6.Location = new System.Drawing.Point(14, 92);
            this.lblPosCleanZ_A6.Name = "lblPosCleanZ_A6";
            this.lblPosCleanZ_A6.Size = new System.Drawing.Size(150, 24);
            this.lblPosCleanZ_A6.TabIndex = 8;
            this.lblPosCleanZ_A6.Text = "清洗位 Z（插入深度）";
            this.lblPosCleanZ_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numCleanZ_A6
            //
            this.numCleanZ_A6.BackColor = System.Drawing.Color.White;
            this.numCleanZ_A6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numCleanZ_A6.ButtonFreeText.Checked = true;
            this.numCleanZ_A6.DisplayFormat = "0.000";
            this.numCleanZ_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numCleanZ_A6.ForeColor = System.Drawing.Color.Black;
            this.numCleanZ_A6.FreeTextEntryMode = true;
            this.numCleanZ_A6.Increment = 0.1D;
            this.numCleanZ_A6.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numCleanZ_A6.Location = new System.Drawing.Point(168, 91);
            this.numCleanZ_A6.MaxValue = 99999D;
            this.numCleanZ_A6.MinValue = -99999D;
            this.numCleanZ_A6.Name = "numCleanZ_A6";
            this.numCleanZ_A6.Size = new System.Drawing.Size(106, 27);
            this.numCleanZ_A6.TabIndex = 9;
            //
            // btnMoveCleanZ_A6
            //
            this.btnMoveCleanZ_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnMoveCleanZ_A6.Location = new System.Drawing.Point(282, 91);
            this.btnMoveCleanZ_A6.Name = "btnMoveCleanZ_A6";
            this.btnMoveCleanZ_A6.Size = new System.Drawing.Size(56, 25);
            this.btnMoveCleanZ_A6.TabIndex = 10;
            this.btnMoveCleanZ_A6.Tag = "CleanZ";
            this.btnMoveCleanZ_A6.Text = "移动";
            this.btnMoveCleanZ_A6.UseVisualStyleBackColor = true;
            this.btnMoveCleanZ_A6.Click += new System.EventHandler(this.btn_Move_Click);
            //
            // btnTakeCleanZ_A6
            //
            this.btnTakeCleanZ_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnTakeCleanZ_A6.Location = new System.Drawing.Point(342, 91);
            this.btnTakeCleanZ_A6.Name = "btnTakeCleanZ_A6";
            this.btnTakeCleanZ_A6.Size = new System.Drawing.Size(68, 25);
            this.btnTakeCleanZ_A6.TabIndex = 11;
            this.btnTakeCleanZ_A6.Tag = "CleanZ";
            this.btnTakeCleanZ_A6.Text = "取当前";
            this.btnTakeCleanZ_A6.UseVisualStyleBackColor = true;
            this.btnTakeCleanZ_A6.Click += new System.EventHandler(this.btn_Take_Click);
            //
            // lblPosSafeZ_A6
            //
            this.lblPosSafeZ_A6.AutoSize = false;
            this.lblPosSafeZ_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblPosSafeZ_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPosSafeZ_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosSafeZ_A6.Location = new System.Drawing.Point(14, 124);
            this.lblPosSafeZ_A6.Name = "lblPosSafeZ_A6";
            this.lblPosSafeZ_A6.Size = new System.Drawing.Size(150, 24);
            this.lblPosSafeZ_A6.TabIndex = 12;
            this.lblPosSafeZ_A6.Text = "安全高度 Z（拔针）";
            this.lblPosSafeZ_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numSafeZ_A6
            //
            this.numSafeZ_A6.BackColor = System.Drawing.Color.White;
            this.numSafeZ_A6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numSafeZ_A6.ButtonFreeText.Checked = true;
            this.numSafeZ_A6.DisplayFormat = "0.000";
            this.numSafeZ_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numSafeZ_A6.ForeColor = System.Drawing.Color.Black;
            this.numSafeZ_A6.FreeTextEntryMode = true;
            this.numSafeZ_A6.Increment = 0.1D;
            this.numSafeZ_A6.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numSafeZ_A6.Location = new System.Drawing.Point(168, 123);
            this.numSafeZ_A6.MaxValue = 99999D;
            this.numSafeZ_A6.MinValue = -99999D;
            this.numSafeZ_A6.Name = "numSafeZ_A6";
            this.numSafeZ_A6.Size = new System.Drawing.Size(106, 27);
            this.numSafeZ_A6.TabIndex = 13;
            //
            // btnMoveSafeZ_A6
            //
            this.btnMoveSafeZ_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnMoveSafeZ_A6.Location = new System.Drawing.Point(282, 123);
            this.btnMoveSafeZ_A6.Name = "btnMoveSafeZ_A6";
            this.btnMoveSafeZ_A6.Size = new System.Drawing.Size(56, 25);
            this.btnMoveSafeZ_A6.TabIndex = 14;
            this.btnMoveSafeZ_A6.Tag = "SafeZ";
            this.btnMoveSafeZ_A6.Text = "移动";
            this.btnMoveSafeZ_A6.UseVisualStyleBackColor = true;
            this.btnMoveSafeZ_A6.Click += new System.EventHandler(this.btn_Move_Click);
            //
            // btnTakeSafeZ_A6
            //
            this.btnTakeSafeZ_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnTakeSafeZ_A6.Location = new System.Drawing.Point(342, 123);
            this.btnTakeSafeZ_A6.Name = "btnTakeSafeZ_A6";
            this.btnTakeSafeZ_A6.Size = new System.Drawing.Size(68, 25);
            this.btnTakeSafeZ_A6.TabIndex = 15;
            this.btnTakeSafeZ_A6.Tag = "SafeZ";
            this.btnTakeSafeZ_A6.Text = "取当前";
            this.btnTakeSafeZ_A6.UseVisualStyleBackColor = true;
            this.btnTakeSafeZ_A6.Click += new System.EventHandler(this.btn_Take_Click);
            //
            // grpPos_A6
            //
            this.grpPos_A6.BackColor = System.Drawing.Color.White;
            this.grpPos_A6.Controls.Add(this.lblPosCleanX_A6);
            this.grpPos_A6.Controls.Add(this.numCleanX_A6);
            this.grpPos_A6.Controls.Add(this.btnMoveCleanX_A6);
            this.grpPos_A6.Controls.Add(this.btnTakeCleanX_A6);
            this.grpPos_A6.Controls.Add(this.lblPosCleanY_A6);
            this.grpPos_A6.Controls.Add(this.numCleanY_A6);
            this.grpPos_A6.Controls.Add(this.btnMoveCleanY_A6);
            this.grpPos_A6.Controls.Add(this.btnTakeCleanY_A6);
            this.grpPos_A6.Controls.Add(this.lblPosCleanZ_A6);
            this.grpPos_A6.Controls.Add(this.numCleanZ_A6);
            this.grpPos_A6.Controls.Add(this.btnMoveCleanZ_A6);
            this.grpPos_A6.Controls.Add(this.btnTakeCleanZ_A6);
            this.grpPos_A6.Controls.Add(this.lblPosSafeZ_A6);
            this.grpPos_A6.Controls.Add(this.numSafeZ_A6);
            this.grpPos_A6.Controls.Add(this.btnMoveSafeZ_A6);
            this.grpPos_A6.Controls.Add(this.btnTakeSafeZ_A6);
            this.grpPos_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpPos_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.grpPos_A6.Location = new System.Drawing.Point(10, 62);
            this.grpPos_A6.Name = "grpPos_A6";
            this.grpPos_A6.Size = new System.Drawing.Size(470, 192);
            this.grpPos_A6.TabIndex = 2;
            this.grpPos_A6.TabStop = false;
            this.grpPos_A6.Text = "位置参数（针头清洗坐标，mm）";
            //
            // lblHoldDelay_A6
            //
            this.lblHoldDelay_A6.AutoSize = false;
            this.lblHoldDelay_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblHoldDelay_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblHoldDelay_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblHoldDelay_A6.Location = new System.Drawing.Point(14, 28);
            this.lblHoldDelay_A6.Name = "lblHoldDelay_A6";
            this.lblHoldDelay_A6.Size = new System.Drawing.Size(222, 24);
            this.lblHoldDelay_A6.TabIndex = 0;
            this.lblHoldDelay_A6.Text = "清洗延时（气缸闭合→拔针，s）";
            this.lblHoldDelay_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numHoldDelay_A6
            //
            this.numHoldDelay_A6.BackColor = System.Drawing.Color.White;
            this.numHoldDelay_A6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numHoldDelay_A6.ButtonFreeText.Checked = true;
            this.numHoldDelay_A6.DisplayFormat = "0.00";
            this.numHoldDelay_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numHoldDelay_A6.ForeColor = System.Drawing.Color.Black;
            this.numHoldDelay_A6.FreeTextEntryMode = true;
            this.numHoldDelay_A6.Increment = 0.1D;
            this.numHoldDelay_A6.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numHoldDelay_A6.Location = new System.Drawing.Point(240, 27);
            this.numHoldDelay_A6.MaxValue = 60D;
            this.numHoldDelay_A6.MinValue = 0D;
            this.numHoldDelay_A6.Name = "numHoldDelay_A6";
            this.numHoldDelay_A6.Size = new System.Drawing.Size(96, 27);
            this.numHoldDelay_A6.TabIndex = 1;
            this.numHoldDelay_A6.Value = 1D;
            //
            // lblSignalCount_A6
            //
            this.lblSignalCount_A6.AutoSize = false;
            this.lblSignalCount_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblSignalCount_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblSignalCount_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblSignalCount_A6.Location = new System.Drawing.Point(14, 58);
            this.lblSignalCount_A6.Name = "lblSignalCount_A6";
            this.lblSignalCount_A6.Size = new System.Drawing.Size(222, 24);
            this.lblSignalCount_A6.TabIndex = 2;
            this.lblSignalCount_A6.Text = "擦洗信号次数（够几次停电机）";
            this.lblSignalCount_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numSignalCount_A6
            //
            this.numSignalCount_A6.BackColor = System.Drawing.Color.White;
            this.numSignalCount_A6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numSignalCount_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numSignalCount_A6.ForeColor = System.Drawing.Color.Black;
            this.numSignalCount_A6.Location = new System.Drawing.Point(240, 57);
            this.numSignalCount_A6.MaxValue = 999;
            this.numSignalCount_A6.MinValue = 0;
            this.numSignalCount_A6.Name = "numSignalCount_A6";
            this.numSignalCount_A6.ShowUpDown = true;
            this.numSignalCount_A6.Size = new System.Drawing.Size(96, 27);
            this.numSignalCount_A6.TabIndex = 3;
            this.numSignalCount_A6.Value = 3;
            //
            // lblMotorSpeed_A6
            //
            this.lblMotorSpeed_A6.AutoSize = false;
            this.lblMotorSpeed_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblMotorSpeed_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblMotorSpeed_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblMotorSpeed_A6.Location = new System.Drawing.Point(14, 88);
            this.lblMotorSpeed_A6.Name = "lblMotorSpeed_A6";
            this.lblMotorSpeed_A6.Size = new System.Drawing.Size(222, 24);
            this.lblMotorSpeed_A6.TabIndex = 4;
            this.lblMotorSpeed_A6.Text = "擦洗电机速度（R 轴，单位/秒）";
            this.lblMotorSpeed_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numMotorSpeed_A6
            //
            this.numMotorSpeed_A6.BackColor = System.Drawing.Color.White;
            this.numMotorSpeed_A6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numMotorSpeed_A6.ButtonFreeText.Checked = true;
            this.numMotorSpeed_A6.DisplayFormat = "0.0";
            this.numMotorSpeed_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numMotorSpeed_A6.ForeColor = System.Drawing.Color.Black;
            this.numMotorSpeed_A6.FreeTextEntryMode = true;
            this.numMotorSpeed_A6.Increment = 1D;
            this.numMotorSpeed_A6.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numMotorSpeed_A6.Location = new System.Drawing.Point(240, 87);
            this.numMotorSpeed_A6.MaxValue = 9999D;
            this.numMotorSpeed_A6.MinValue = 0.1D;
            this.numMotorSpeed_A6.Name = "numMotorSpeed_A6";
            this.numMotorSpeed_A6.Size = new System.Drawing.Size(96, 27);
            this.numMotorSpeed_A6.TabIndex = 5;
            this.numMotorSpeed_A6.Value = 20D;
            //
            // lblCylWait_A6
            //
            this.lblCylWait_A6.AutoSize = false;
            this.lblCylWait_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblCylWait_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblCylWait_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblCylWait_A6.Location = new System.Drawing.Point(14, 118);
            this.lblCylWait_A6.Name = "lblCylWait_A6";
            this.lblCylWait_A6.Size = new System.Drawing.Size(222, 24);
            this.lblCylWait_A6.TabIndex = 6;
            this.lblCylWait_A6.Text = "气缸动作后等待（s）";
            this.lblCylWait_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numCylWait_A6
            //
            this.numCylWait_A6.BackColor = System.Drawing.Color.White;
            this.numCylWait_A6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numCylWait_A6.ButtonFreeText.Checked = true;
            this.numCylWait_A6.DisplayFormat = "0.00";
            this.numCylWait_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numCylWait_A6.ForeColor = System.Drawing.Color.Black;
            this.numCylWait_A6.FreeTextEntryMode = true;
            this.numCylWait_A6.Increment = 0.05D;
            this.numCylWait_A6.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numCylWait_A6.Location = new System.Drawing.Point(240, 117);
            this.numCylWait_A6.MaxValue = 10D;
            this.numCylWait_A6.MinValue = 0D;
            this.numCylWait_A6.Name = "numCylWait_A6";
            this.numCylWait_A6.Size = new System.Drawing.Size(96, 27);
            this.numCylWait_A6.TabIndex = 7;
            this.numCylWait_A6.Value = 0.3D;
            //
            // lblInPosWait_A6
            //
            this.lblInPosWait_A6.AutoSize = false;
            this.lblInPosWait_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblInPosWait_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblInPosWait_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblInPosWait_A6.Location = new System.Drawing.Point(14, 148);
            this.lblInPosWait_A6.Name = "lblInPosWait_A6";
            this.lblInPosWait_A6.Size = new System.Drawing.Size(222, 24);
            this.lblInPosWait_A6.TabIndex = 8;
            this.lblInPosWait_A6.Text = "轴到位后等待（s）";
            this.lblInPosWait_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numInPosWait_A6
            //
            this.numInPosWait_A6.BackColor = System.Drawing.Color.White;
            this.numInPosWait_A6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numInPosWait_A6.ButtonFreeText.Checked = true;
            this.numInPosWait_A6.DisplayFormat = "0.00";
            this.numInPosWait_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numInPosWait_A6.ForeColor = System.Drawing.Color.Black;
            this.numInPosWait_A6.FreeTextEntryMode = true;
            this.numInPosWait_A6.Increment = 0.05D;
            this.numInPosWait_A6.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numInPosWait_A6.Location = new System.Drawing.Point(240, 147);
            this.numInPosWait_A6.MaxValue = 10D;
            this.numInPosWait_A6.MinValue = 0D;
            this.numInPosWait_A6.Name = "numInPosWait_A6";
            this.numInPosWait_A6.Size = new System.Drawing.Size(96, 27);
            this.numInPosWait_A6.TabIndex = 9;
            this.numInPosWait_A6.Value = 0.1D;
            //
            // lblStepTimeout_A6
            //
            this.lblStepTimeout_A6.AutoSize = false;
            this.lblStepTimeout_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblStepTimeout_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblStepTimeout_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblStepTimeout_A6.Location = new System.Drawing.Point(14, 178);
            this.lblStepTimeout_A6.Name = "lblStepTimeout_A6";
            this.lblStepTimeout_A6.Size = new System.Drawing.Size(222, 24);
            this.lblStepTimeout_A6.TabIndex = 10;
            this.lblStepTimeout_A6.Text = "单步超时（s）";
            this.lblStepTimeout_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numStepTimeout_A6
            //
            this.numStepTimeout_A6.BackColor = System.Drawing.Color.White;
            this.numStepTimeout_A6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numStepTimeout_A6.ButtonFreeText.Checked = true;
            this.numStepTimeout_A6.DisplayFormat = "0.0";
            this.numStepTimeout_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numStepTimeout_A6.ForeColor = System.Drawing.Color.Black;
            this.numStepTimeout_A6.FreeTextEntryMode = true;
            this.numStepTimeout_A6.Increment = 1D;
            this.numStepTimeout_A6.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numStepTimeout_A6.Location = new System.Drawing.Point(240, 177);
            this.numStepTimeout_A6.MaxValue = 600D;
            this.numStepTimeout_A6.MinValue = 1D;
            this.numStepTimeout_A6.Name = "numStepTimeout_A6";
            this.numStepTimeout_A6.Size = new System.Drawing.Size(96, 27);
            this.numStepTimeout_A6.TabIndex = 11;
            this.numStepTimeout_A6.Value = 15D;
            //
            // lblEveryN_A6
            //
            this.lblEveryN_A6.AutoSize = false;
            this.lblEveryN_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblEveryN_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblEveryN_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblEveryN_A6.Location = new System.Drawing.Point(14, 208);
            this.lblEveryN_A6.Name = "lblEveryN_A6";
            this.lblEveryN_A6.Size = new System.Drawing.Size(222, 24);
            this.lblEveryN_A6.TabIndex = 12;
            this.lblEveryN_A6.Text = "每 N 次申请洗 1 次";
            this.lblEveryN_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numEveryN_A6
            //
            this.numEveryN_A6.BackColor = System.Drawing.Color.White;
            this.numEveryN_A6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numEveryN_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numEveryN_A6.ForeColor = System.Drawing.Color.Black;
            this.numEveryN_A6.Location = new System.Drawing.Point(240, 207);
            this.numEveryN_A6.MaxValue = 999;
            this.numEveryN_A6.MinValue = 1;
            this.numEveryN_A6.Name = "numEveryN_A6";
            this.numEveryN_A6.ShowUpDown = true;
            this.numEveryN_A6.Size = new System.Drawing.Size(96, 27);
            this.numEveryN_A6.TabIndex = 13;
            this.numEveryN_A6.Value = 1;
            //
            // lblEveryNTip_A6
            //
            this.lblEveryNTip_A6.AutoSize = false;
            this.lblEveryNTip_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblEveryNTip_A6.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblEveryNTip_A6.ForeColor = System.Drawing.Color.DimGray;
            this.lblEveryNTip_A6.Location = new System.Drawing.Point(344, 208);
            this.lblEveryNTip_A6.Name = "lblEveryNTip_A6";
            this.lblEveryNTip_A6.Size = new System.Drawing.Size(118, 24);
            this.lblEveryNTip_A6.TabIndex = 14;
            this.lblEveryNTip_A6.Text = "（1 = 每次都洗）";
            this.lblEveryNTip_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // chkCylSensor_A6
            //
            this.chkCylSensor_A6.BackColor = System.Drawing.Color.Transparent;
            this.chkCylSensor_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.chkCylSensor_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.chkCylSensor_A6.Location = new System.Drawing.Point(14, 240);
            this.chkCylSensor_A6.Name = "chkCylSensor_A6";
            this.chkCylSensor_A6.Size = new System.Drawing.Size(440, 24);
            this.chkCylSensor_A6.TabIndex = 15;
            this.chkCylSensor_A6.Text = "擦洗气缸带磁性开关（原点 / 动点到位判断）";
            this.chkCylSensor_A6.UseVisualStyleBackColor = true;
            //
            // chkCylReverse_A6
            //
            this.chkCylReverse_A6.BackColor = System.Drawing.Color.Transparent;
            this.chkCylReverse_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.chkCylReverse_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.chkCylReverse_A6.Location = new System.Drawing.Point(14, 266);
            this.chkCylReverse_A6.Name = "chkCylReverse_A6";
            this.chkCylReverse_A6.Size = new System.Drawing.Size(440, 24);
            this.chkCylReverse_A6.TabIndex = 16;
            this.chkCylReverse_A6.Text = "气缸开合取反（勾选 = 动点是「打开」，缩回是「闭合」）";
            this.chkCylReverse_A6.UseVisualStyleBackColor = true;
            //
            // chkCheckTaught_A6
            //
            this.chkCheckTaught_A6.BackColor = System.Drawing.Color.Transparent;
            this.chkCheckTaught_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.chkCheckTaught_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.chkCheckTaught_A6.Location = new System.Drawing.Point(14, 292);
            this.chkCheckTaught_A6.Name = "chkCheckTaught_A6";
            this.chkCheckTaught_A6.Size = new System.Drawing.Size(440, 24);
            this.chkCheckTaught_A6.TabIndex = 17;
            this.chkCheckTaught_A6.Text = "未示教保护（清洗 X/Y/Z 全为 0 时拒绝动作）";
            this.chkCheckTaught_A6.UseVisualStyleBackColor = true;
            //
            // chkMotorReverse_A6
            //
            this.chkMotorReverse_A6.BackColor = System.Drawing.Color.Transparent;
            this.chkMotorReverse_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.chkMotorReverse_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.chkMotorReverse_A6.Location = new System.Drawing.Point(14, 318);
            this.chkMotorReverse_A6.Name = "chkMotorReverse_A6";
            this.chkMotorReverse_A6.Size = new System.Drawing.Size(440, 24);
            this.chkMotorReverse_A6.TabIndex = 18;
            this.chkMotorReverse_A6.Text = "擦洗电机反转（布卷错方向时勾选）";
            this.chkMotorReverse_A6.UseVisualStyleBackColor = true;
            //
            // btnSave_A6
            //
            this.btnSave_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave_A6.Location = new System.Drawing.Point(14, 346);
            this.btnSave_A6.Name = "btnSave_A6";
            this.btnSave_A6.Size = new System.Drawing.Size(100, 32);
            this.btnSave_A6.TabIndex = 19;
            this.btnSave_A6.Text = "保存参数";
            this.btnSave_A6.UseVisualStyleBackColor = true;
            this.btnSave_A6.Click += new System.EventHandler(this.btn_Save_Click);
            //
            // btnReload_A6
            //
            this.btnReload_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnReload_A6.Location = new System.Drawing.Point(122, 346);
            this.btnReload_A6.Name = "btnReload_A6";
            this.btnReload_A6.Size = new System.Drawing.Size(100, 32);
            this.btnReload_A6.TabIndex = 20;
            this.btnReload_A6.Text = "重新加载";
            this.btnReload_A6.UseVisualStyleBackColor = true;
            this.btnReload_A6.Click += new System.EventHandler(this.btn_Reload_Click);
            //
            // btnRefresh_A6
            //
            this.btnRefresh_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnRefresh_A6.Location = new System.Drawing.Point(230, 346);
            this.btnRefresh_A6.Name = "btnRefresh_A6";
            this.btnRefresh_A6.Size = new System.Drawing.Size(100, 32);
            this.btnRefresh_A6.TabIndex = 21;
            this.btnRefresh_A6.Text = "刷新参数";
            this.btnRefresh_A6.UseVisualStyleBackColor = true;
            this.btnRefresh_A6.Click += new System.EventHandler(this.btn_Refresh_Click);
            //
            // grpCraft_A6
            //
            this.grpCraft_A6.BackColor = System.Drawing.Color.White;
            this.grpCraft_A6.Controls.Add(this.lblHoldDelay_A6);
            this.grpCraft_A6.Controls.Add(this.numHoldDelay_A6);
            this.grpCraft_A6.Controls.Add(this.lblSignalCount_A6);
            this.grpCraft_A6.Controls.Add(this.numSignalCount_A6);
            this.grpCraft_A6.Controls.Add(this.lblMotorSpeed_A6);
            this.grpCraft_A6.Controls.Add(this.numMotorSpeed_A6);
            this.grpCraft_A6.Controls.Add(this.lblCylWait_A6);
            this.grpCraft_A6.Controls.Add(this.numCylWait_A6);
            this.grpCraft_A6.Controls.Add(this.lblInPosWait_A6);
            this.grpCraft_A6.Controls.Add(this.numInPosWait_A6);
            this.grpCraft_A6.Controls.Add(this.lblStepTimeout_A6);
            this.grpCraft_A6.Controls.Add(this.numStepTimeout_A6);
            this.grpCraft_A6.Controls.Add(this.lblEveryN_A6);
            this.grpCraft_A6.Controls.Add(this.numEveryN_A6);
            this.grpCraft_A6.Controls.Add(this.lblEveryNTip_A6);
            this.grpCraft_A6.Controls.Add(this.chkCylSensor_A6);
            this.grpCraft_A6.Controls.Add(this.chkCylReverse_A6);
            this.grpCraft_A6.Controls.Add(this.chkCheckTaught_A6);
            this.grpCraft_A6.Controls.Add(this.chkMotorReverse_A6);
            this.grpCraft_A6.Controls.Add(this.btnSave_A6);
            this.grpCraft_A6.Controls.Add(this.btnReload_A6);
            this.grpCraft_A6.Controls.Add(this.btnRefresh_A6);
            this.grpCraft_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpCraft_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.grpCraft_A6.Location = new System.Drawing.Point(10, 264);
            this.grpCraft_A6.Name = "grpCraft_A6";
            this.grpCraft_A6.Size = new System.Drawing.Size(470, 380);
            this.grpCraft_A6.TabIndex = 3;
            this.grpCraft_A6.TabStop = false;
            this.grpCraft_A6.Text = "工艺参数（清洗时序）";
            //
            // btnRun_A6
            //
            this.btnRun_A6.BackColor = System.Drawing.Color.FromArgb(146, 208, 80);
            this.btnRun_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.btnRun_A6.Location = new System.Drawing.Point(18, 28);
            this.btnRun_A6.Name = "btnRun_A6";
            this.btnRun_A6.Size = new System.Drawing.Size(180, 54);
            this.btnRun_A6.TabIndex = 0;
            this.btnRun_A6.Text = "一键清洗";
            this.btnRun_A6.UseVisualStyleBackColor = false;
            this.btnRun_A6.Click += new System.EventHandler(this.btn_Run_Click);
            //
            // btnAbort_A6
            //
            this.btnAbort_A6.BackColor = System.Drawing.Color.FromArgb(255, 192, 128);
            this.btnAbort_A6.Enabled = false;
            this.btnAbort_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnAbort_A6.Location = new System.Drawing.Point(210, 28);
            this.btnAbort_A6.Name = "btnAbort_A6";
            this.btnAbort_A6.Size = new System.Drawing.Size(120, 54);
            this.btnAbort_A6.TabIndex = 1;
            this.btnAbort_A6.Text = "中止（收尾）";
            this.btnAbort_A6.UseVisualStyleBackColor = false;
            this.btnAbort_A6.Click += new System.EventHandler(this.btn_Abort_Click);
            //
            // btnReset_A6
            //
            this.btnReset_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnReset_A6.Location = new System.Drawing.Point(340, 28);
            this.btnReset_A6.Name = "btnReset_A6";
            this.btnReset_A6.Size = new System.Drawing.Size(66, 54);
            this.btnReset_A6.TabIndex = 2;
            this.btnReset_A6.Text = "复位状态";
            this.btnReset_A6.UseVisualStyleBackColor = true;
            this.btnReset_A6.Click += new System.EventHandler(this.btn_Reset_Click);
            //
            // lblStepCap_A6
            //
            this.lblStepCap_A6.AutoSize = false;
            this.lblStepCap_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblStepCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblStepCap_A6.ForeColor = System.Drawing.Color.FromArgb(26, 52, 84);
            this.lblStepCap_A6.Location = new System.Drawing.Point(18, 96);
            this.lblStepCap_A6.Name = "lblStepCap_A6";
            this.lblStepCap_A6.Size = new System.Drawing.Size(80, 22);
            this.lblStepCap_A6.TabIndex = 3;
            this.lblStepCap_A6.Text = "当前步骤";
            this.lblStepCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblStep_A6
            //
            this.lblStep_A6.AutoSize = false;
            this.lblStep_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblStep_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblStep_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblStep_A6.Location = new System.Drawing.Point(100, 96);
            this.lblStep_A6.Name = "lblStep_A6";
            this.lblStep_A6.Size = new System.Drawing.Size(310, 22);
            this.lblStep_A6.TabIndex = 4;
            this.lblStep_A6.Text = "空闲";
            this.lblStep_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblLoopCap_A6
            //
            this.lblLoopCap_A6.AutoSize = false;
            this.lblLoopCap_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblLoopCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblLoopCap_A6.ForeColor = System.Drawing.Color.FromArgb(26, 52, 84);
            this.lblLoopCap_A6.Location = new System.Drawing.Point(18, 124);
            this.lblLoopCap_A6.Name = "lblLoopCap_A6";
            this.lblLoopCap_A6.Size = new System.Drawing.Size(80, 22);
            this.lblLoopCap_A6.TabIndex = 5;
            this.lblLoopCap_A6.Text = "擦洗信号";
            this.lblLoopCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblLoop_A6
            //
            this.lblLoop_A6.AutoSize = false;
            this.lblLoop_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblLoop_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLoop_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblLoop_A6.Location = new System.Drawing.Point(100, 124);
            this.lblLoop_A6.Name = "lblLoop_A6";
            this.lblLoop_A6.Size = new System.Drawing.Size(310, 22);
            this.lblLoop_A6.TabIndex = 6;
            this.lblLoop_A6.Text = "0 / 0";
            this.lblLoop_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblElapsedCap_A6
            //
            this.lblElapsedCap_A6.AutoSize = false;
            this.lblElapsedCap_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblElapsedCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblElapsedCap_A6.ForeColor = System.Drawing.Color.FromArgb(26, 52, 84);
            this.lblElapsedCap_A6.Location = new System.Drawing.Point(18, 152);
            this.lblElapsedCap_A6.Name = "lblElapsedCap_A6";
            this.lblElapsedCap_A6.Size = new System.Drawing.Size(80, 22);
            this.lblElapsedCap_A6.TabIndex = 7;
            this.lblElapsedCap_A6.Text = "耗时";
            this.lblElapsedCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblElapsed_A6
            //
            this.lblElapsed_A6.AutoSize = false;
            this.lblElapsed_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblElapsed_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblElapsed_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblElapsed_A6.Location = new System.Drawing.Point(100, 152);
            this.lblElapsed_A6.Name = "lblElapsed_A6";
            this.lblElapsed_A6.Size = new System.Drawing.Size(310, 22);
            this.lblElapsed_A6.TabIndex = 8;
            this.lblElapsed_A6.Text = "0.0 s";
            this.lblElapsed_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblResultCap_A6
            //
            this.lblResultCap_A6.AutoSize = false;
            this.lblResultCap_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblResultCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultCap_A6.ForeColor = System.Drawing.Color.FromArgb(26, 52, 84);
            this.lblResultCap_A6.Location = new System.Drawing.Point(18, 180);
            this.lblResultCap_A6.Name = "lblResultCap_A6";
            this.lblResultCap_A6.Size = new System.Drawing.Size(80, 22);
            this.lblResultCap_A6.TabIndex = 9;
            this.lblResultCap_A6.Text = "上次结果";
            this.lblResultCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblResult_A6
            //
            this.lblResult_A6.AutoSize = false;
            this.lblResult_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblResult_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblResult_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblResult_A6.Location = new System.Drawing.Point(100, 180);
            this.lblResult_A6.Name = "lblResult_A6";
            this.lblResult_A6.Size = new System.Drawing.Size(310, 22);
            this.lblResult_A6.TabIndex = 10;
            this.lblResult_A6.Text = "—";
            this.lblResult_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblMsgCap_A6
            //
            this.lblMsgCap_A6.AutoSize = false;
            this.lblMsgCap_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblMsgCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblMsgCap_A6.ForeColor = System.Drawing.Color.FromArgb(26, 52, 84);
            this.lblMsgCap_A6.Location = new System.Drawing.Point(18, 208);
            this.lblMsgCap_A6.Name = "lblMsgCap_A6";
            this.lblMsgCap_A6.Size = new System.Drawing.Size(80, 22);
            this.lblMsgCap_A6.TabIndex = 11;
            this.lblMsgCap_A6.Text = "消息";
            this.lblMsgCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblMsg_A6
            //
            this.lblMsg_A6.AutoSize = false;
            this.lblMsg_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblMsg_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblMsg_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblMsg_A6.Location = new System.Drawing.Point(100, 208);
            this.lblMsg_A6.Name = "lblMsg_A6";
            this.lblMsg_A6.Size = new System.Drawing.Size(310, 34);
            this.lblMsg_A6.TabIndex = 12;
            this.lblMsg_A6.Text = "未开始";
            this.lblMsg_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // grpRun_A6
            //
            this.grpRun_A6.BackColor = System.Drawing.Color.White;
            this.grpRun_A6.Controls.Add(this.btnRun_A6);
            this.grpRun_A6.Controls.Add(this.btnAbort_A6);
            this.grpRun_A6.Controls.Add(this.btnReset_A6);
            this.grpRun_A6.Controls.Add(this.lblStepCap_A6);
            this.grpRun_A6.Controls.Add(this.lblStep_A6);
            this.grpRun_A6.Controls.Add(this.lblLoopCap_A6);
            this.grpRun_A6.Controls.Add(this.lblLoop_A6);
            this.grpRun_A6.Controls.Add(this.lblElapsedCap_A6);
            this.grpRun_A6.Controls.Add(this.lblElapsed_A6);
            this.grpRun_A6.Controls.Add(this.lblResultCap_A6);
            this.grpRun_A6.Controls.Add(this.lblResult_A6);
            this.grpRun_A6.Controls.Add(this.lblMsgCap_A6);
            this.grpRun_A6.Controls.Add(this.lblMsg_A6);
            this.grpRun_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpRun_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.grpRun_A6.Location = new System.Drawing.Point(490, 62);
            this.grpRun_A6.Name = "grpRun_A6";
            this.grpRun_A6.Size = new System.Drawing.Size(420, 250);
            this.grpRun_A6.TabIndex = 4;
            this.grpRun_A6.TabStop = false;
            this.grpRun_A6.Text = "手动一键运动（调用已有清洗流程）";
            //
            // lblAxisXCap_A6
            //
            this.lblAxisXCap_A6.AutoSize = false;
            this.lblAxisXCap_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisXCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblAxisXCap_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblAxisXCap_A6.Location = new System.Drawing.Point(14, 28);
            this.lblAxisXCap_A6.Name = "lblAxisXCap_A6";
            this.lblAxisXCap_A6.Size = new System.Drawing.Size(150, 22);
            this.lblAxisXCap_A6.TabIndex = 0;
            this.lblAxisXCap_A6.Text = "X 轴";
            this.lblAxisXCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosX_A6
            //
            this.lblPosX_A6.AutoSize = false;
            this.lblPosX_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblPosX_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblPosX_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosX_A6.Location = new System.Drawing.Point(170, 28);
            this.lblPosX_A6.Name = "lblPosX_A6";
            this.lblPosX_A6.Size = new System.Drawing.Size(110, 22);
            this.lblPosX_A6.TabIndex = 1;
            this.lblPosX_A6.Text = "0.000";
            this.lblPosX_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAxisYCap_A6
            //
            this.lblAxisYCap_A6.AutoSize = false;
            this.lblAxisYCap_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisYCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblAxisYCap_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblAxisYCap_A6.Location = new System.Drawing.Point(14, 56);
            this.lblAxisYCap_A6.Name = "lblAxisYCap_A6";
            this.lblAxisYCap_A6.Size = new System.Drawing.Size(150, 22);
            this.lblAxisYCap_A6.TabIndex = 2;
            this.lblAxisYCap_A6.Text = "Y 轴";
            this.lblAxisYCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosY_A6
            //
            this.lblPosY_A6.AutoSize = false;
            this.lblPosY_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblPosY_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblPosY_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosY_A6.Location = new System.Drawing.Point(170, 56);
            this.lblPosY_A6.Name = "lblPosY_A6";
            this.lblPosY_A6.Size = new System.Drawing.Size(110, 22);
            this.lblPosY_A6.TabIndex = 3;
            this.lblPosY_A6.Text = "0.000";
            this.lblPosY_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAxisZCap_A6
            //
            this.lblAxisZCap_A6.AutoSize = false;
            this.lblAxisZCap_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisZCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblAxisZCap_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblAxisZCap_A6.Location = new System.Drawing.Point(14, 84);
            this.lblAxisZCap_A6.Name = "lblAxisZCap_A6";
            this.lblAxisZCap_A6.Size = new System.Drawing.Size(150, 22);
            this.lblAxisZCap_A6.TabIndex = 4;
            this.lblAxisZCap_A6.Text = "Z 轴";
            this.lblAxisZCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosZ_A6
            //
            this.lblPosZ_A6.AutoSize = false;
            this.lblPosZ_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblPosZ_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblPosZ_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosZ_A6.Location = new System.Drawing.Point(170, 84);
            this.lblPosZ_A6.Name = "lblPosZ_A6";
            this.lblPosZ_A6.Size = new System.Drawing.Size(110, 22);
            this.lblPosZ_A6.TabIndex = 5;
            this.lblPosZ_A6.Text = "0.000";
            this.lblPosZ_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAxisRCap_A6
            //
            this.lblAxisRCap_A6.AutoSize = false;
            this.lblAxisRCap_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisRCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblAxisRCap_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblAxisRCap_A6.Location = new System.Drawing.Point(14, 112);
            this.lblAxisRCap_A6.Name = "lblAxisRCap_A6";
            this.lblAxisRCap_A6.Size = new System.Drawing.Size(150, 22);
            this.lblAxisRCap_A6.TabIndex = 6;
            this.lblAxisRCap_A6.Text = "R 轴（擦洗电机）";
            this.lblAxisRCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosR_A6
            //
            this.lblPosR_A6.AutoSize = false;
            this.lblPosR_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblPosR_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblPosR_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosR_A6.Location = new System.Drawing.Point(170, 112);
            this.lblPosR_A6.Name = "lblPosR_A6";
            this.lblPosR_A6.Size = new System.Drawing.Size(110, 22);
            this.lblPosR_A6.TabIndex = 7;
            this.lblPosR_A6.Text = "0.000";
            this.lblPosR_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblCylMCap_A6
            //
            this.lblCylMCap_A6.AutoSize = false;
            this.lblCylMCap_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblCylMCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblCylMCap_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblCylMCap_A6.Location = new System.Drawing.Point(14, 148);
            this.lblCylMCap_A6.Name = "lblCylMCap_A6";
            this.lblCylMCap_A6.Size = new System.Drawing.Size(110, 22);
            this.lblCylMCap_A6.TabIndex = 8;
            this.lblCylMCap_A6.Text = "擦洗气缸 动点";
            this.lblCylMCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lampCylM_A6
            //
            this.lampCylM_A6.BackColor = System.Drawing.Color.Gray;
            this.lampCylM_A6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lampCylM_A6.Location = new System.Drawing.Point(130, 152);
            this.lampCylM_A6.Name = "lampCylM_A6";
            this.lampCylM_A6.Size = new System.Drawing.Size(14, 14);
            this.lampCylM_A6.TabIndex = 9;
            //
            // lblCylOCap_A6
            //
            this.lblCylOCap_A6.AutoSize = false;
            this.lblCylOCap_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblCylOCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblCylOCap_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblCylOCap_A6.Location = new System.Drawing.Point(180, 148);
            this.lblCylOCap_A6.Name = "lblCylOCap_A6";
            this.lblCylOCap_A6.Size = new System.Drawing.Size(60, 22);
            this.lblCylOCap_A6.TabIndex = 10;
            this.lblCylOCap_A6.Text = "原点";
            this.lblCylOCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lampCylO_A6
            //
            this.lampCylO_A6.BackColor = System.Drawing.Color.Gray;
            this.lampCylO_A6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lampCylO_A6.Location = new System.Drawing.Point(240, 152);
            this.lampCylO_A6.Name = "lampCylO_A6";
            this.lampCylO_A6.Size = new System.Drawing.Size(14, 14);
            this.lampCylO_A6.TabIndex = 11;
            //
            // lblSignalCap_A6
            //
            this.lblSignalCap_A6.AutoSize = false;
            this.lblSignalCap_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblSignalCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblSignalCap_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblSignalCap_A6.Location = new System.Drawing.Point(14, 176);
            this.lblSignalCap_A6.Name = "lblSignalCap_A6";
            this.lblSignalCap_A6.Size = new System.Drawing.Size(110, 22);
            this.lblSignalCap_A6.TabIndex = 12;
            this.lblSignalCap_A6.Text = "擦洗信号（计长）";
            this.lblSignalCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lampSignal_A6
            //
            this.lampSignal_A6.BackColor = System.Drawing.Color.Gray;
            this.lampSignal_A6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lampSignal_A6.Location = new System.Drawing.Point(130, 180);
            this.lampSignal_A6.Name = "lampSignal_A6";
            this.lampSignal_A6.Size = new System.Drawing.Size(14, 14);
            this.lampSignal_A6.TabIndex = 13;
            //
            // lblSignalTip_A6
            //
            this.lblSignalTip_A6.AutoSize = false;
            this.lblSignalTip_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblSignalTip_A6.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblSignalTip_A6.ForeColor = System.Drawing.Color.DimGray;
            this.lblSignalTip_A6.Location = new System.Drawing.Point(160, 176);
            this.lblSignalTip_A6.Name = "lblSignalTip_A6";
            this.lblSignalTip_A6.Size = new System.Drawing.Size(240, 22);
            this.lblSignalTip_A6.TabIndex = 14;
            this.lblSignalTip_A6.Text = "（电机每过一个标记闪一次）";
            this.lblSignalTip_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblOutGlueCap_A6
            //
            this.lblOutGlueCap_A6.AutoSize = false;
            this.lblOutGlueCap_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblOutGlueCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblOutGlueCap_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblOutGlueCap_A6.Location = new System.Drawing.Point(14, 204);
            this.lblOutGlueCap_A6.Name = "lblOutGlueCap_A6";
            this.lblOutGlueCap_A6.Size = new System.Drawing.Size(110, 22);
            this.lblOutGlueCap_A6.TabIndex = 15;
            this.lblOutGlueCap_A6.Text = "出胶输出";
            this.lblOutGlueCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lampOutGlue_A6
            //
            this.lampOutGlue_A6.BackColor = System.Drawing.Color.Gray;
            this.lampOutGlue_A6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lampOutGlue_A6.Location = new System.Drawing.Point(130, 208);
            this.lampOutGlue_A6.Name = "lampOutGlue_A6";
            this.lampOutGlue_A6.Size = new System.Drawing.Size(14, 14);
            this.lampOutGlue_A6.TabIndex = 16;
            //
            // lblOutGlueTip_A6
            //
            this.lblOutGlueTip_A6.AutoSize = false;
            this.lblOutGlueTip_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblOutGlueTip_A6.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblOutGlueTip_A6.ForeColor = System.Drawing.Color.DimGray;
            this.lblOutGlueTip_A6.Location = new System.Drawing.Point(160, 204);
            this.lblOutGlueTip_A6.Name = "lblOutGlueTip_A6";
            this.lblOutGlueTip_A6.Size = new System.Drawing.Size(240, 22);
            this.lblOutGlueTip_A6.TabIndex = 17;
            this.lblOutGlueTip_A6.Text = "（清洗全过程强制关闭）";
            this.lblOutGlueTip_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblStatNote_A6
            //
            this.lblStatNote_A6.AutoSize = false;
            this.lblStatNote_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblStatNote_A6.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblStatNote_A6.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatNote_A6.Location = new System.Drawing.Point(14, 230);
            this.lblStatNote_A6.Name = "lblStatNote_A6";
            this.lblStatNote_A6.Size = new System.Drawing.Size(390, 62);
            this.lblStatNote_A6.TabIndex = 18;
            this.lblStatNote_A6.Text = "说明：位置参数改完点【保存参数】，会同时写入\r\nStationPara.ini；工艺参数写入 NeedlePara.ini。\r\n【移动】/【取当前】只动轴，不改参数。";
            this.lblStatNote_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // grpStat_A6
            //
            this.grpStat_A6.BackColor = System.Drawing.Color.White;
            this.grpStat_A6.Controls.Add(this.lblAxisXCap_A6);
            this.grpStat_A6.Controls.Add(this.lblPosX_A6);
            this.grpStat_A6.Controls.Add(this.lblAxisYCap_A6);
            this.grpStat_A6.Controls.Add(this.lblPosY_A6);
            this.grpStat_A6.Controls.Add(this.lblAxisZCap_A6);
            this.grpStat_A6.Controls.Add(this.lblPosZ_A6);
            this.grpStat_A6.Controls.Add(this.lblAxisRCap_A6);
            this.grpStat_A6.Controls.Add(this.lblPosR_A6);
            this.grpStat_A6.Controls.Add(this.lblCylMCap_A6);
            this.grpStat_A6.Controls.Add(this.lampCylM_A6);
            this.grpStat_A6.Controls.Add(this.lblCylOCap_A6);
            this.grpStat_A6.Controls.Add(this.lampCylO_A6);
            this.grpStat_A6.Controls.Add(this.lblSignalCap_A6);
            this.grpStat_A6.Controls.Add(this.lampSignal_A6);
            this.grpStat_A6.Controls.Add(this.lblSignalTip_A6);
            this.grpStat_A6.Controls.Add(this.lblOutGlueCap_A6);
            this.grpStat_A6.Controls.Add(this.lampOutGlue_A6);
            this.grpStat_A6.Controls.Add(this.lblOutGlueTip_A6);
            this.grpStat_A6.Controls.Add(this.lblStatNote_A6);
            this.grpStat_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpStat_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.grpStat_A6.Location = new System.Drawing.Point(490, 322);
            this.grpStat_A6.Name = "grpStat_A6";
            this.grpStat_A6.Size = new System.Drawing.Size(420, 306);
            this.grpStat_A6.TabIndex = 5;
            this.grpStat_A6.TabStop = false;
            this.grpStat_A6.Text = "实时状态";
            //
            // pnlAxis_A6
            //
            this.pnlAxis_A6.BackColor = System.Drawing.Color.White;
            this.pnlAxis_A6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAxis_A6.Controls.Add(this.lblAxisPlaceholder_A6);
            this.pnlAxis_A6.Location = new System.Drawing.Point(920, 62);
            this.pnlAxis_A6.Name = "pnlAxis_A6";
            this.pnlAxis_A6.Size = new System.Drawing.Size(276, 452);
            this.pnlAxis_A6.TabIndex = 6;
            //
            // lblAxisPlaceholder_A6
            //
            this.lblAxisPlaceholder_A6.AutoSize = false;
            this.lblAxisPlaceholder_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisPlaceholder_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblAxisPlaceholder_A6.ForeColor = System.Drawing.Color.DimGray;
            this.lblAxisPlaceholder_A6.Location = new System.Drawing.Point(14, 14);
            this.lblAxisPlaceholder_A6.Name = "lblAxisPlaceholder_A6";
            this.lblAxisPlaceholder_A6.Size = new System.Drawing.Size(240, 24);
            this.lblAxisPlaceholder_A6.TabIndex = 0;
            this.lblAxisPlaceholder_A6.Text = "（轴操作窗口：运行时载入）";
            this.lblAxisPlaceholder_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlCyl_A6
            //
            this.pnlCyl_A6.BackColor = System.Drawing.Color.White;
            this.pnlCyl_A6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCyl_A6.Controls.Add(this.lblCylPlaceholder_A6);
            this.pnlCyl_A6.Location = new System.Drawing.Point(920, 522);
            this.pnlCyl_A6.Name = "pnlCyl_A6";
            this.pnlCyl_A6.Size = new System.Drawing.Size(276, 120);
            this.pnlCyl_A6.TabIndex = 7;
            //
            // lblCylPlaceholder_A6
            //
            this.lblCylPlaceholder_A6.AutoSize = false;
            this.lblCylPlaceholder_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblCylPlaceholder_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblCylPlaceholder_A6.ForeColor = System.Drawing.Color.DimGray;
            this.lblCylPlaceholder_A6.Location = new System.Drawing.Point(14, 14);
            this.lblCylPlaceholder_A6.Name = "lblCylPlaceholder_A6";
            this.lblCylPlaceholder_A6.Size = new System.Drawing.Size(240, 24);
            this.lblCylPlaceholder_A6.TabIndex = 0;
            this.lblCylPlaceholder_A6.Text = "（擦洗气缸窗口：运行时载入）";
            this.lblCylPlaceholder_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAxisTip_A6
            //
            this.lblAxisTip_A6.AutoSize = false;
            this.lblAxisTip_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisTip_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblAxisTip_A6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblAxisTip_A6.Location = new System.Drawing.Point(1206, 62);
            this.lblAxisTip_A6.Name = "lblAxisTip_A6";
            this.lblAxisTip_A6.Size = new System.Drawing.Size(280, 22);
            this.lblAxisTip_A6.TabIndex = 8;
            this.lblAxisTip_A6.Text = "本工位轴手动操作";
            this.lblAxisTip_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblNote_A6
            //
            this.lblNote_A6.AutoSize = false;
            this.lblNote_A6.BackColor = System.Drawing.Color.Transparent;
            this.lblNote_A6.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblNote_A6.ForeColor = System.Drawing.Color.DimGray;
            this.lblNote_A6.Location = new System.Drawing.Point(1206, 92);
            this.lblNote_A6.Name = "lblNote_A6";
            this.lblNote_A6.Size = new System.Drawing.Size(280, 470);
            this.lblNote_A6.TabIndex = 9;
            this.lblNote_A6.Text = "清洗动作顺序（流程内部）：\r\n1） 气缸打开（让开），针头才能下降；\r\n2） XY 到清洗位，Z 降到插入深度；\r\n3） 气缸闭合夹住针头，按「清洗延时」停；\r\n4） Z 抬到安全高度拔针，胶被擦掉；\r\n5） 气缸打开，擦洗电机转动卷走脏布；\r\n6） 每来一个「擦洗信号」计 1 次，够\r\n    「信号次数」就停电机，清洗结束。\r\n\r\n信号次数越多，布卷得越远（换到干净面）；\r\n换布卷后一般 3~5 次，脏得快就加大。\r\n\r\n布卷错方向 / 越洗越脏：勾选「擦洗电机\r\n反转」，不要改线，也不要把速度填负数。\r\n擦了老半天不结束：单步超时要比「两个擦洗\r\n信号之间的间隔」长，否则会被判超时报警。\r\n\r\n示教顺序建议：\r\n1） 轴操作窗把 Z 抬到安全高度；\r\n2） 手动开到擦洗块上方，取当前填 X/Y；\r\n3） 慢速下探到清洗深度，取当前填 Z；\r\n4） 保存参数 → 一键清洗，验证整套动作。";
            this.lblNote_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblTitle_B6
            //
            this.lblTitle_B6.AutoSize = false;
            this.lblTitle_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle_B6.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblTitle_B6.Location = new System.Drawing.Point(12, 8);
            this.lblTitle_B6.Name = "lblTitle_B6";
            this.lblTitle_B6.Size = new System.Drawing.Size(760, 26);
            this.lblTitle_B6.TabIndex = 0;
            this.lblTitle_B6.Text = "B6 右点胶针 —— 针头清洗";
            this.lblTitle_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblHint_B6
            //
            this.lblHint_B6.AutoSize = false;
            this.lblHint_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblHint_B6.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblHint_B6.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint_B6.Location = new System.Drawing.Point(12, 36);
            this.lblHint_B6.Name = "lblHint_B6";
            this.lblHint_B6.Size = new System.Drawing.Size(1180, 22);
            this.lblHint_B6.TabIndex = 0;
            this.lblHint_B6.Text = "提示：清洗顺序 = ①打开擦洗气缸 → ②XY 到清洗位 → ③Z 下降到清洗位 → ④气缸闭合 → ⑤延时后拔针 → ⑥气缸打开 → ⑦擦洗电机转到 N 个信号；改完参数先【保存参数】再【一键清洗】。";
            this.lblHint_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosCleanX_B6
            //
            this.lblPosCleanX_B6.AutoSize = false;
            this.lblPosCleanX_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblPosCleanX_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPosCleanX_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosCleanX_B6.Location = new System.Drawing.Point(14, 28);
            this.lblPosCleanX_B6.Name = "lblPosCleanX_B6";
            this.lblPosCleanX_B6.Size = new System.Drawing.Size(150, 24);
            this.lblPosCleanX_B6.TabIndex = 0;
            this.lblPosCleanX_B6.Text = "清洗位 X";
            this.lblPosCleanX_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numCleanX_B6
            //
            this.numCleanX_B6.BackColor = System.Drawing.Color.White;
            this.numCleanX_B6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numCleanX_B6.ButtonFreeText.Checked = true;
            this.numCleanX_B6.DisplayFormat = "0.000";
            this.numCleanX_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numCleanX_B6.ForeColor = System.Drawing.Color.Black;
            this.numCleanX_B6.FreeTextEntryMode = true;
            this.numCleanX_B6.Increment = 0.1D;
            this.numCleanX_B6.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numCleanX_B6.Location = new System.Drawing.Point(168, 27);
            this.numCleanX_B6.MaxValue = 99999D;
            this.numCleanX_B6.MinValue = -99999D;
            this.numCleanX_B6.Name = "numCleanX_B6";
            this.numCleanX_B6.Size = new System.Drawing.Size(106, 27);
            this.numCleanX_B6.TabIndex = 1;
            //
            // btnMoveCleanX_B6
            //
            this.btnMoveCleanX_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnMoveCleanX_B6.Location = new System.Drawing.Point(282, 27);
            this.btnMoveCleanX_B6.Name = "btnMoveCleanX_B6";
            this.btnMoveCleanX_B6.Size = new System.Drawing.Size(56, 25);
            this.btnMoveCleanX_B6.TabIndex = 2;
            this.btnMoveCleanX_B6.Tag = "CleanX";
            this.btnMoveCleanX_B6.Text = "移动";
            this.btnMoveCleanX_B6.UseVisualStyleBackColor = true;
            this.btnMoveCleanX_B6.Click += new System.EventHandler(this.btn_Move_Click);
            //
            // btnTakeCleanX_B6
            //
            this.btnTakeCleanX_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnTakeCleanX_B6.Location = new System.Drawing.Point(342, 27);
            this.btnTakeCleanX_B6.Name = "btnTakeCleanX_B6";
            this.btnTakeCleanX_B6.Size = new System.Drawing.Size(68, 25);
            this.btnTakeCleanX_B6.TabIndex = 3;
            this.btnTakeCleanX_B6.Tag = "CleanX";
            this.btnTakeCleanX_B6.Text = "取当前";
            this.btnTakeCleanX_B6.UseVisualStyleBackColor = true;
            this.btnTakeCleanX_B6.Click += new System.EventHandler(this.btn_Take_Click);
            //
            // lblPosCleanY_B6
            //
            this.lblPosCleanY_B6.AutoSize = false;
            this.lblPosCleanY_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblPosCleanY_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPosCleanY_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosCleanY_B6.Location = new System.Drawing.Point(14, 60);
            this.lblPosCleanY_B6.Name = "lblPosCleanY_B6";
            this.lblPosCleanY_B6.Size = new System.Drawing.Size(150, 24);
            this.lblPosCleanY_B6.TabIndex = 4;
            this.lblPosCleanY_B6.Text = "清洗位 Y";
            this.lblPosCleanY_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numCleanY_B6
            //
            this.numCleanY_B6.BackColor = System.Drawing.Color.White;
            this.numCleanY_B6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numCleanY_B6.ButtonFreeText.Checked = true;
            this.numCleanY_B6.DisplayFormat = "0.000";
            this.numCleanY_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numCleanY_B6.ForeColor = System.Drawing.Color.Black;
            this.numCleanY_B6.FreeTextEntryMode = true;
            this.numCleanY_B6.Increment = 0.1D;
            this.numCleanY_B6.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numCleanY_B6.Location = new System.Drawing.Point(168, 59);
            this.numCleanY_B6.MaxValue = 99999D;
            this.numCleanY_B6.MinValue = -99999D;
            this.numCleanY_B6.Name = "numCleanY_B6";
            this.numCleanY_B6.Size = new System.Drawing.Size(106, 27);
            this.numCleanY_B6.TabIndex = 5;
            //
            // btnMoveCleanY_B6
            //
            this.btnMoveCleanY_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnMoveCleanY_B6.Location = new System.Drawing.Point(282, 59);
            this.btnMoveCleanY_B6.Name = "btnMoveCleanY_B6";
            this.btnMoveCleanY_B6.Size = new System.Drawing.Size(56, 25);
            this.btnMoveCleanY_B6.TabIndex = 6;
            this.btnMoveCleanY_B6.Tag = "CleanY";
            this.btnMoveCleanY_B6.Text = "移动";
            this.btnMoveCleanY_B6.UseVisualStyleBackColor = true;
            this.btnMoveCleanY_B6.Click += new System.EventHandler(this.btn_Move_Click);
            //
            // btnTakeCleanY_B6
            //
            this.btnTakeCleanY_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnTakeCleanY_B6.Location = new System.Drawing.Point(342, 59);
            this.btnTakeCleanY_B6.Name = "btnTakeCleanY_B6";
            this.btnTakeCleanY_B6.Size = new System.Drawing.Size(68, 25);
            this.btnTakeCleanY_B6.TabIndex = 7;
            this.btnTakeCleanY_B6.Tag = "CleanY";
            this.btnTakeCleanY_B6.Text = "取当前";
            this.btnTakeCleanY_B6.UseVisualStyleBackColor = true;
            this.btnTakeCleanY_B6.Click += new System.EventHandler(this.btn_Take_Click);
            //
            // lblPosCleanZ_B6
            //
            this.lblPosCleanZ_B6.AutoSize = false;
            this.lblPosCleanZ_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblPosCleanZ_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPosCleanZ_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosCleanZ_B6.Location = new System.Drawing.Point(14, 92);
            this.lblPosCleanZ_B6.Name = "lblPosCleanZ_B6";
            this.lblPosCleanZ_B6.Size = new System.Drawing.Size(150, 24);
            this.lblPosCleanZ_B6.TabIndex = 8;
            this.lblPosCleanZ_B6.Text = "清洗位 Z（插入深度）";
            this.lblPosCleanZ_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numCleanZ_B6
            //
            this.numCleanZ_B6.BackColor = System.Drawing.Color.White;
            this.numCleanZ_B6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numCleanZ_B6.ButtonFreeText.Checked = true;
            this.numCleanZ_B6.DisplayFormat = "0.000";
            this.numCleanZ_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numCleanZ_B6.ForeColor = System.Drawing.Color.Black;
            this.numCleanZ_B6.FreeTextEntryMode = true;
            this.numCleanZ_B6.Increment = 0.1D;
            this.numCleanZ_B6.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numCleanZ_B6.Location = new System.Drawing.Point(168, 91);
            this.numCleanZ_B6.MaxValue = 99999D;
            this.numCleanZ_B6.MinValue = -99999D;
            this.numCleanZ_B6.Name = "numCleanZ_B6";
            this.numCleanZ_B6.Size = new System.Drawing.Size(106, 27);
            this.numCleanZ_B6.TabIndex = 9;
            //
            // btnMoveCleanZ_B6
            //
            this.btnMoveCleanZ_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnMoveCleanZ_B6.Location = new System.Drawing.Point(282, 91);
            this.btnMoveCleanZ_B6.Name = "btnMoveCleanZ_B6";
            this.btnMoveCleanZ_B6.Size = new System.Drawing.Size(56, 25);
            this.btnMoveCleanZ_B6.TabIndex = 10;
            this.btnMoveCleanZ_B6.Tag = "CleanZ";
            this.btnMoveCleanZ_B6.Text = "移动";
            this.btnMoveCleanZ_B6.UseVisualStyleBackColor = true;
            this.btnMoveCleanZ_B6.Click += new System.EventHandler(this.btn_Move_Click);
            //
            // btnTakeCleanZ_B6
            //
            this.btnTakeCleanZ_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnTakeCleanZ_B6.Location = new System.Drawing.Point(342, 91);
            this.btnTakeCleanZ_B6.Name = "btnTakeCleanZ_B6";
            this.btnTakeCleanZ_B6.Size = new System.Drawing.Size(68, 25);
            this.btnTakeCleanZ_B6.TabIndex = 11;
            this.btnTakeCleanZ_B6.Tag = "CleanZ";
            this.btnTakeCleanZ_B6.Text = "取当前";
            this.btnTakeCleanZ_B6.UseVisualStyleBackColor = true;
            this.btnTakeCleanZ_B6.Click += new System.EventHandler(this.btn_Take_Click);
            //
            // lblPosSafeZ_B6
            //
            this.lblPosSafeZ_B6.AutoSize = false;
            this.lblPosSafeZ_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblPosSafeZ_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblPosSafeZ_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosSafeZ_B6.Location = new System.Drawing.Point(14, 124);
            this.lblPosSafeZ_B6.Name = "lblPosSafeZ_B6";
            this.lblPosSafeZ_B6.Size = new System.Drawing.Size(150, 24);
            this.lblPosSafeZ_B6.TabIndex = 12;
            this.lblPosSafeZ_B6.Text = "安全高度 Z（拔针）";
            this.lblPosSafeZ_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numSafeZ_B6
            //
            this.numSafeZ_B6.BackColor = System.Drawing.Color.White;
            this.numSafeZ_B6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numSafeZ_B6.ButtonFreeText.Checked = true;
            this.numSafeZ_B6.DisplayFormat = "0.000";
            this.numSafeZ_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numSafeZ_B6.ForeColor = System.Drawing.Color.Black;
            this.numSafeZ_B6.FreeTextEntryMode = true;
            this.numSafeZ_B6.Increment = 0.1D;
            this.numSafeZ_B6.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numSafeZ_B6.Location = new System.Drawing.Point(168, 123);
            this.numSafeZ_B6.MaxValue = 99999D;
            this.numSafeZ_B6.MinValue = -99999D;
            this.numSafeZ_B6.Name = "numSafeZ_B6";
            this.numSafeZ_B6.Size = new System.Drawing.Size(106, 27);
            this.numSafeZ_B6.TabIndex = 13;
            //
            // btnMoveSafeZ_B6
            //
            this.btnMoveSafeZ_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnMoveSafeZ_B6.Location = new System.Drawing.Point(282, 123);
            this.btnMoveSafeZ_B6.Name = "btnMoveSafeZ_B6";
            this.btnMoveSafeZ_B6.Size = new System.Drawing.Size(56, 25);
            this.btnMoveSafeZ_B6.TabIndex = 14;
            this.btnMoveSafeZ_B6.Tag = "SafeZ";
            this.btnMoveSafeZ_B6.Text = "移动";
            this.btnMoveSafeZ_B6.UseVisualStyleBackColor = true;
            this.btnMoveSafeZ_B6.Click += new System.EventHandler(this.btn_Move_Click);
            //
            // btnTakeSafeZ_B6
            //
            this.btnTakeSafeZ_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnTakeSafeZ_B6.Location = new System.Drawing.Point(342, 123);
            this.btnTakeSafeZ_B6.Name = "btnTakeSafeZ_B6";
            this.btnTakeSafeZ_B6.Size = new System.Drawing.Size(68, 25);
            this.btnTakeSafeZ_B6.TabIndex = 15;
            this.btnTakeSafeZ_B6.Tag = "SafeZ";
            this.btnTakeSafeZ_B6.Text = "取当前";
            this.btnTakeSafeZ_B6.UseVisualStyleBackColor = true;
            this.btnTakeSafeZ_B6.Click += new System.EventHandler(this.btn_Take_Click);
            //
            // grpPos_B6
            //
            this.grpPos_B6.BackColor = System.Drawing.Color.White;
            this.grpPos_B6.Controls.Add(this.lblPosCleanX_B6);
            this.grpPos_B6.Controls.Add(this.numCleanX_B6);
            this.grpPos_B6.Controls.Add(this.btnMoveCleanX_B6);
            this.grpPos_B6.Controls.Add(this.btnTakeCleanX_B6);
            this.grpPos_B6.Controls.Add(this.lblPosCleanY_B6);
            this.grpPos_B6.Controls.Add(this.numCleanY_B6);
            this.grpPos_B6.Controls.Add(this.btnMoveCleanY_B6);
            this.grpPos_B6.Controls.Add(this.btnTakeCleanY_B6);
            this.grpPos_B6.Controls.Add(this.lblPosCleanZ_B6);
            this.grpPos_B6.Controls.Add(this.numCleanZ_B6);
            this.grpPos_B6.Controls.Add(this.btnMoveCleanZ_B6);
            this.grpPos_B6.Controls.Add(this.btnTakeCleanZ_B6);
            this.grpPos_B6.Controls.Add(this.lblPosSafeZ_B6);
            this.grpPos_B6.Controls.Add(this.numSafeZ_B6);
            this.grpPos_B6.Controls.Add(this.btnMoveSafeZ_B6);
            this.grpPos_B6.Controls.Add(this.btnTakeSafeZ_B6);
            this.grpPos_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpPos_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.grpPos_B6.Location = new System.Drawing.Point(10, 62);
            this.grpPos_B6.Name = "grpPos_B6";
            this.grpPos_B6.Size = new System.Drawing.Size(470, 192);
            this.grpPos_B6.TabIndex = 2;
            this.grpPos_B6.TabStop = false;
            this.grpPos_B6.Text = "位置参数（针头清洗坐标，mm）";
            //
            // lblHoldDelay_B6
            //
            this.lblHoldDelay_B6.AutoSize = false;
            this.lblHoldDelay_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblHoldDelay_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblHoldDelay_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblHoldDelay_B6.Location = new System.Drawing.Point(14, 28);
            this.lblHoldDelay_B6.Name = "lblHoldDelay_B6";
            this.lblHoldDelay_B6.Size = new System.Drawing.Size(222, 24);
            this.lblHoldDelay_B6.TabIndex = 0;
            this.lblHoldDelay_B6.Text = "清洗延时（气缸闭合→拔针，s）";
            this.lblHoldDelay_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numHoldDelay_B6
            //
            this.numHoldDelay_B6.BackColor = System.Drawing.Color.White;
            this.numHoldDelay_B6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numHoldDelay_B6.ButtonFreeText.Checked = true;
            this.numHoldDelay_B6.DisplayFormat = "0.00";
            this.numHoldDelay_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numHoldDelay_B6.ForeColor = System.Drawing.Color.Black;
            this.numHoldDelay_B6.FreeTextEntryMode = true;
            this.numHoldDelay_B6.Increment = 0.1D;
            this.numHoldDelay_B6.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numHoldDelay_B6.Location = new System.Drawing.Point(240, 27);
            this.numHoldDelay_B6.MaxValue = 60D;
            this.numHoldDelay_B6.MinValue = 0D;
            this.numHoldDelay_B6.Name = "numHoldDelay_B6";
            this.numHoldDelay_B6.Size = new System.Drawing.Size(96, 27);
            this.numHoldDelay_B6.TabIndex = 1;
            this.numHoldDelay_B6.Value = 1D;
            //
            // lblSignalCount_B6
            //
            this.lblSignalCount_B6.AutoSize = false;
            this.lblSignalCount_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblSignalCount_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblSignalCount_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblSignalCount_B6.Location = new System.Drawing.Point(14, 58);
            this.lblSignalCount_B6.Name = "lblSignalCount_B6";
            this.lblSignalCount_B6.Size = new System.Drawing.Size(222, 24);
            this.lblSignalCount_B6.TabIndex = 2;
            this.lblSignalCount_B6.Text = "擦洗信号次数（够几次停电机）";
            this.lblSignalCount_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numSignalCount_B6
            //
            this.numSignalCount_B6.BackColor = System.Drawing.Color.White;
            this.numSignalCount_B6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numSignalCount_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numSignalCount_B6.ForeColor = System.Drawing.Color.Black;
            this.numSignalCount_B6.Location = new System.Drawing.Point(240, 57);
            this.numSignalCount_B6.MaxValue = 999;
            this.numSignalCount_B6.MinValue = 0;
            this.numSignalCount_B6.Name = "numSignalCount_B6";
            this.numSignalCount_B6.ShowUpDown = true;
            this.numSignalCount_B6.Size = new System.Drawing.Size(96, 27);
            this.numSignalCount_B6.TabIndex = 3;
            this.numSignalCount_B6.Value = 3;
            //
            // lblMotorSpeed_B6
            //
            this.lblMotorSpeed_B6.AutoSize = false;
            this.lblMotorSpeed_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblMotorSpeed_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblMotorSpeed_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblMotorSpeed_B6.Location = new System.Drawing.Point(14, 88);
            this.lblMotorSpeed_B6.Name = "lblMotorSpeed_B6";
            this.lblMotorSpeed_B6.Size = new System.Drawing.Size(222, 24);
            this.lblMotorSpeed_B6.TabIndex = 4;
            this.lblMotorSpeed_B6.Text = "擦洗电机速度（R 轴，单位/秒）";
            this.lblMotorSpeed_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numMotorSpeed_B6
            //
            this.numMotorSpeed_B6.BackColor = System.Drawing.Color.White;
            this.numMotorSpeed_B6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numMotorSpeed_B6.ButtonFreeText.Checked = true;
            this.numMotorSpeed_B6.DisplayFormat = "0.0";
            this.numMotorSpeed_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numMotorSpeed_B6.ForeColor = System.Drawing.Color.Black;
            this.numMotorSpeed_B6.FreeTextEntryMode = true;
            this.numMotorSpeed_B6.Increment = 1D;
            this.numMotorSpeed_B6.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numMotorSpeed_B6.Location = new System.Drawing.Point(240, 87);
            this.numMotorSpeed_B6.MaxValue = 9999D;
            this.numMotorSpeed_B6.MinValue = 0.1D;
            this.numMotorSpeed_B6.Name = "numMotorSpeed_B6";
            this.numMotorSpeed_B6.Size = new System.Drawing.Size(96, 27);
            this.numMotorSpeed_B6.TabIndex = 5;
            this.numMotorSpeed_B6.Value = 20D;
            //
            // lblCylWait_B6
            //
            this.lblCylWait_B6.AutoSize = false;
            this.lblCylWait_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblCylWait_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblCylWait_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblCylWait_B6.Location = new System.Drawing.Point(14, 118);
            this.lblCylWait_B6.Name = "lblCylWait_B6";
            this.lblCylWait_B6.Size = new System.Drawing.Size(222, 24);
            this.lblCylWait_B6.TabIndex = 6;
            this.lblCylWait_B6.Text = "气缸动作后等待（s）";
            this.lblCylWait_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numCylWait_B6
            //
            this.numCylWait_B6.BackColor = System.Drawing.Color.White;
            this.numCylWait_B6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numCylWait_B6.ButtonFreeText.Checked = true;
            this.numCylWait_B6.DisplayFormat = "0.00";
            this.numCylWait_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numCylWait_B6.ForeColor = System.Drawing.Color.Black;
            this.numCylWait_B6.FreeTextEntryMode = true;
            this.numCylWait_B6.Increment = 0.05D;
            this.numCylWait_B6.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numCylWait_B6.Location = new System.Drawing.Point(240, 117);
            this.numCylWait_B6.MaxValue = 10D;
            this.numCylWait_B6.MinValue = 0D;
            this.numCylWait_B6.Name = "numCylWait_B6";
            this.numCylWait_B6.Size = new System.Drawing.Size(96, 27);
            this.numCylWait_B6.TabIndex = 7;
            this.numCylWait_B6.Value = 0.3D;
            //
            // lblInPosWait_B6
            //
            this.lblInPosWait_B6.AutoSize = false;
            this.lblInPosWait_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblInPosWait_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblInPosWait_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblInPosWait_B6.Location = new System.Drawing.Point(14, 148);
            this.lblInPosWait_B6.Name = "lblInPosWait_B6";
            this.lblInPosWait_B6.Size = new System.Drawing.Size(222, 24);
            this.lblInPosWait_B6.TabIndex = 8;
            this.lblInPosWait_B6.Text = "轴到位后等待（s）";
            this.lblInPosWait_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numInPosWait_B6
            //
            this.numInPosWait_B6.BackColor = System.Drawing.Color.White;
            this.numInPosWait_B6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numInPosWait_B6.ButtonFreeText.Checked = true;
            this.numInPosWait_B6.DisplayFormat = "0.00";
            this.numInPosWait_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numInPosWait_B6.ForeColor = System.Drawing.Color.Black;
            this.numInPosWait_B6.FreeTextEntryMode = true;
            this.numInPosWait_B6.Increment = 0.05D;
            this.numInPosWait_B6.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numInPosWait_B6.Location = new System.Drawing.Point(240, 147);
            this.numInPosWait_B6.MaxValue = 10D;
            this.numInPosWait_B6.MinValue = 0D;
            this.numInPosWait_B6.Name = "numInPosWait_B6";
            this.numInPosWait_B6.Size = new System.Drawing.Size(96, 27);
            this.numInPosWait_B6.TabIndex = 9;
            this.numInPosWait_B6.Value = 0.1D;
            //
            // lblStepTimeout_B6
            //
            this.lblStepTimeout_B6.AutoSize = false;
            this.lblStepTimeout_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblStepTimeout_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblStepTimeout_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblStepTimeout_B6.Location = new System.Drawing.Point(14, 178);
            this.lblStepTimeout_B6.Name = "lblStepTimeout_B6";
            this.lblStepTimeout_B6.Size = new System.Drawing.Size(222, 24);
            this.lblStepTimeout_B6.TabIndex = 10;
            this.lblStepTimeout_B6.Text = "单步超时（s）";
            this.lblStepTimeout_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numStepTimeout_B6
            //
            this.numStepTimeout_B6.BackColor = System.Drawing.Color.White;
            this.numStepTimeout_B6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numStepTimeout_B6.ButtonFreeText.Checked = true;
            this.numStepTimeout_B6.DisplayFormat = "0.0";
            this.numStepTimeout_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numStepTimeout_B6.ForeColor = System.Drawing.Color.Black;
            this.numStepTimeout_B6.FreeTextEntryMode = true;
            this.numStepTimeout_B6.Increment = 1D;
            this.numStepTimeout_B6.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            this.numStepTimeout_B6.Location = new System.Drawing.Point(240, 177);
            this.numStepTimeout_B6.MaxValue = 600D;
            this.numStepTimeout_B6.MinValue = 1D;
            this.numStepTimeout_B6.Name = "numStepTimeout_B6";
            this.numStepTimeout_B6.Size = new System.Drawing.Size(96, 27);
            this.numStepTimeout_B6.TabIndex = 11;
            this.numStepTimeout_B6.Value = 15D;
            //
            // lblEveryN_B6
            //
            this.lblEveryN_B6.AutoSize = false;
            this.lblEveryN_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblEveryN_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblEveryN_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblEveryN_B6.Location = new System.Drawing.Point(14, 208);
            this.lblEveryN_B6.Name = "lblEveryN_B6";
            this.lblEveryN_B6.Size = new System.Drawing.Size(222, 24);
            this.lblEveryN_B6.TabIndex = 12;
            this.lblEveryN_B6.Text = "每 N 次申请洗 1 次";
            this.lblEveryN_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numEveryN_B6
            //
            this.numEveryN_B6.BackColor = System.Drawing.Color.White;
            this.numEveryN_B6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.numEveryN_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.numEveryN_B6.ForeColor = System.Drawing.Color.Black;
            this.numEveryN_B6.Location = new System.Drawing.Point(240, 207);
            this.numEveryN_B6.MaxValue = 999;
            this.numEveryN_B6.MinValue = 1;
            this.numEveryN_B6.Name = "numEveryN_B6";
            this.numEveryN_B6.ShowUpDown = true;
            this.numEveryN_B6.Size = new System.Drawing.Size(96, 27);
            this.numEveryN_B6.TabIndex = 13;
            this.numEveryN_B6.Value = 1;
            //
            // lblEveryNTip_B6
            //
            this.lblEveryNTip_B6.AutoSize = false;
            this.lblEveryNTip_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblEveryNTip_B6.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblEveryNTip_B6.ForeColor = System.Drawing.Color.DimGray;
            this.lblEveryNTip_B6.Location = new System.Drawing.Point(344, 208);
            this.lblEveryNTip_B6.Name = "lblEveryNTip_B6";
            this.lblEveryNTip_B6.Size = new System.Drawing.Size(118, 24);
            this.lblEveryNTip_B6.TabIndex = 14;
            this.lblEveryNTip_B6.Text = "（1 = 每次都洗）";
            this.lblEveryNTip_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // chkCylSensor_B6
            //
            this.chkCylSensor_B6.BackColor = System.Drawing.Color.Transparent;
            this.chkCylSensor_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.chkCylSensor_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.chkCylSensor_B6.Location = new System.Drawing.Point(14, 240);
            this.chkCylSensor_B6.Name = "chkCylSensor_B6";
            this.chkCylSensor_B6.Size = new System.Drawing.Size(440, 24);
            this.chkCylSensor_B6.TabIndex = 15;
            this.chkCylSensor_B6.Text = "擦洗气缸带磁性开关（原点 / 动点到位判断）";
            this.chkCylSensor_B6.UseVisualStyleBackColor = true;
            //
            // chkCylReverse_B6
            //
            this.chkCylReverse_B6.BackColor = System.Drawing.Color.Transparent;
            this.chkCylReverse_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.chkCylReverse_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.chkCylReverse_B6.Location = new System.Drawing.Point(14, 266);
            this.chkCylReverse_B6.Name = "chkCylReverse_B6";
            this.chkCylReverse_B6.Size = new System.Drawing.Size(440, 24);
            this.chkCylReverse_B6.TabIndex = 16;
            this.chkCylReverse_B6.Text = "气缸开合取反（勾选 = 动点是「打开」，缩回是「闭合」）";
            this.chkCylReverse_B6.UseVisualStyleBackColor = true;
            //
            // chkCheckTaught_B6
            //
            this.chkCheckTaught_B6.BackColor = System.Drawing.Color.Transparent;
            this.chkCheckTaught_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.chkCheckTaught_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.chkCheckTaught_B6.Location = new System.Drawing.Point(14, 292);
            this.chkCheckTaught_B6.Name = "chkCheckTaught_B6";
            this.chkCheckTaught_B6.Size = new System.Drawing.Size(440, 24);
            this.chkCheckTaught_B6.TabIndex = 17;
            this.chkCheckTaught_B6.Text = "未示教保护（清洗 X/Y/Z 全为 0 时拒绝动作）";
            this.chkCheckTaught_B6.UseVisualStyleBackColor = true;
            //
            // chkMotorReverse_B6
            //
            this.chkMotorReverse_B6.BackColor = System.Drawing.Color.Transparent;
            this.chkMotorReverse_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.chkMotorReverse_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.chkMotorReverse_B6.Location = new System.Drawing.Point(14, 318);
            this.chkMotorReverse_B6.Name = "chkMotorReverse_B6";
            this.chkMotorReverse_B6.Size = new System.Drawing.Size(440, 24);
            this.chkMotorReverse_B6.TabIndex = 18;
            this.chkMotorReverse_B6.Text = "擦洗电机反转（布卷错方向时勾选）";
            this.chkMotorReverse_B6.UseVisualStyleBackColor = true;
            //
            // btnSave_B6
            //
            this.btnSave_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave_B6.Location = new System.Drawing.Point(14, 346);
            this.btnSave_B6.Name = "btnSave_B6";
            this.btnSave_B6.Size = new System.Drawing.Size(100, 32);
            this.btnSave_B6.TabIndex = 19;
            this.btnSave_B6.Text = "保存参数";
            this.btnSave_B6.UseVisualStyleBackColor = true;
            this.btnSave_B6.Click += new System.EventHandler(this.btn_Save_Click);
            //
            // btnReload_B6
            //
            this.btnReload_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnReload_B6.Location = new System.Drawing.Point(122, 346);
            this.btnReload_B6.Name = "btnReload_B6";
            this.btnReload_B6.Size = new System.Drawing.Size(100, 32);
            this.btnReload_B6.TabIndex = 20;
            this.btnReload_B6.Text = "重新加载";
            this.btnReload_B6.UseVisualStyleBackColor = true;
            this.btnReload_B6.Click += new System.EventHandler(this.btn_Reload_Click);
            //
            // btnRefresh_B6
            //
            this.btnRefresh_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnRefresh_B6.Location = new System.Drawing.Point(230, 346);
            this.btnRefresh_B6.Name = "btnRefresh_B6";
            this.btnRefresh_B6.Size = new System.Drawing.Size(100, 32);
            this.btnRefresh_B6.TabIndex = 21;
            this.btnRefresh_B6.Text = "刷新参数";
            this.btnRefresh_B6.UseVisualStyleBackColor = true;
            this.btnRefresh_B6.Click += new System.EventHandler(this.btn_Refresh_Click);
            //
            // grpCraft_B6
            //
            this.grpCraft_B6.BackColor = System.Drawing.Color.White;
            this.grpCraft_B6.Controls.Add(this.lblHoldDelay_B6);
            this.grpCraft_B6.Controls.Add(this.numHoldDelay_B6);
            this.grpCraft_B6.Controls.Add(this.lblSignalCount_B6);
            this.grpCraft_B6.Controls.Add(this.numSignalCount_B6);
            this.grpCraft_B6.Controls.Add(this.lblMotorSpeed_B6);
            this.grpCraft_B6.Controls.Add(this.numMotorSpeed_B6);
            this.grpCraft_B6.Controls.Add(this.lblCylWait_B6);
            this.grpCraft_B6.Controls.Add(this.numCylWait_B6);
            this.grpCraft_B6.Controls.Add(this.lblInPosWait_B6);
            this.grpCraft_B6.Controls.Add(this.numInPosWait_B6);
            this.grpCraft_B6.Controls.Add(this.lblStepTimeout_B6);
            this.grpCraft_B6.Controls.Add(this.numStepTimeout_B6);
            this.grpCraft_B6.Controls.Add(this.lblEveryN_B6);
            this.grpCraft_B6.Controls.Add(this.numEveryN_B6);
            this.grpCraft_B6.Controls.Add(this.lblEveryNTip_B6);
            this.grpCraft_B6.Controls.Add(this.chkCylSensor_B6);
            this.grpCraft_B6.Controls.Add(this.chkCylReverse_B6);
            this.grpCraft_B6.Controls.Add(this.chkCheckTaught_B6);
            this.grpCraft_B6.Controls.Add(this.chkMotorReverse_B6);
            this.grpCraft_B6.Controls.Add(this.btnSave_B6);
            this.grpCraft_B6.Controls.Add(this.btnReload_B6);
            this.grpCraft_B6.Controls.Add(this.btnRefresh_B6);
            this.grpCraft_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpCraft_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.grpCraft_B6.Location = new System.Drawing.Point(10, 264);
            this.grpCraft_B6.Name = "grpCraft_B6";
            this.grpCraft_B6.Size = new System.Drawing.Size(470, 380);
            this.grpCraft_B6.TabIndex = 3;
            this.grpCraft_B6.TabStop = false;
            this.grpCraft_B6.Text = "工艺参数（清洗时序）";
            //
            // btnRun_B6
            //
            this.btnRun_B6.BackColor = System.Drawing.Color.FromArgb(146, 208, 80);
            this.btnRun_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.btnRun_B6.Location = new System.Drawing.Point(18, 28);
            this.btnRun_B6.Name = "btnRun_B6";
            this.btnRun_B6.Size = new System.Drawing.Size(180, 54);
            this.btnRun_B6.TabIndex = 0;
            this.btnRun_B6.Text = "一键清洗";
            this.btnRun_B6.UseVisualStyleBackColor = false;
            this.btnRun_B6.Click += new System.EventHandler(this.btn_Run_Click);
            //
            // btnAbort_B6
            //
            this.btnAbort_B6.BackColor = System.Drawing.Color.FromArgb(255, 192, 128);
            this.btnAbort_B6.Enabled = false;
            this.btnAbort_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnAbort_B6.Location = new System.Drawing.Point(210, 28);
            this.btnAbort_B6.Name = "btnAbort_B6";
            this.btnAbort_B6.Size = new System.Drawing.Size(120, 54);
            this.btnAbort_B6.TabIndex = 1;
            this.btnAbort_B6.Text = "中止（收尾）";
            this.btnAbort_B6.UseVisualStyleBackColor = false;
            this.btnAbort_B6.Click += new System.EventHandler(this.btn_Abort_Click);
            //
            // btnReset_B6
            //
            this.btnReset_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular);
            this.btnReset_B6.Location = new System.Drawing.Point(340, 28);
            this.btnReset_B6.Name = "btnReset_B6";
            this.btnReset_B6.Size = new System.Drawing.Size(66, 54);
            this.btnReset_B6.TabIndex = 2;
            this.btnReset_B6.Text = "复位状态";
            this.btnReset_B6.UseVisualStyleBackColor = true;
            this.btnReset_B6.Click += new System.EventHandler(this.btn_Reset_Click);
            //
            // lblStepCap_B6
            //
            this.lblStepCap_B6.AutoSize = false;
            this.lblStepCap_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblStepCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblStepCap_B6.ForeColor = System.Drawing.Color.FromArgb(26, 52, 84);
            this.lblStepCap_B6.Location = new System.Drawing.Point(18, 96);
            this.lblStepCap_B6.Name = "lblStepCap_B6";
            this.lblStepCap_B6.Size = new System.Drawing.Size(80, 22);
            this.lblStepCap_B6.TabIndex = 3;
            this.lblStepCap_B6.Text = "当前步骤";
            this.lblStepCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblStep_B6
            //
            this.lblStep_B6.AutoSize = false;
            this.lblStep_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblStep_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblStep_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblStep_B6.Location = new System.Drawing.Point(100, 96);
            this.lblStep_B6.Name = "lblStep_B6";
            this.lblStep_B6.Size = new System.Drawing.Size(310, 22);
            this.lblStep_B6.TabIndex = 4;
            this.lblStep_B6.Text = "空闲";
            this.lblStep_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblLoopCap_B6
            //
            this.lblLoopCap_B6.AutoSize = false;
            this.lblLoopCap_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblLoopCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblLoopCap_B6.ForeColor = System.Drawing.Color.FromArgb(26, 52, 84);
            this.lblLoopCap_B6.Location = new System.Drawing.Point(18, 124);
            this.lblLoopCap_B6.Name = "lblLoopCap_B6";
            this.lblLoopCap_B6.Size = new System.Drawing.Size(80, 22);
            this.lblLoopCap_B6.TabIndex = 5;
            this.lblLoopCap_B6.Text = "擦洗信号";
            this.lblLoopCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblLoop_B6
            //
            this.lblLoop_B6.AutoSize = false;
            this.lblLoop_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblLoop_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLoop_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblLoop_B6.Location = new System.Drawing.Point(100, 124);
            this.lblLoop_B6.Name = "lblLoop_B6";
            this.lblLoop_B6.Size = new System.Drawing.Size(310, 22);
            this.lblLoop_B6.TabIndex = 6;
            this.lblLoop_B6.Text = "0 / 0";
            this.lblLoop_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblElapsedCap_B6
            //
            this.lblElapsedCap_B6.AutoSize = false;
            this.lblElapsedCap_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblElapsedCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblElapsedCap_B6.ForeColor = System.Drawing.Color.FromArgb(26, 52, 84);
            this.lblElapsedCap_B6.Location = new System.Drawing.Point(18, 152);
            this.lblElapsedCap_B6.Name = "lblElapsedCap_B6";
            this.lblElapsedCap_B6.Size = new System.Drawing.Size(80, 22);
            this.lblElapsedCap_B6.TabIndex = 7;
            this.lblElapsedCap_B6.Text = "耗时";
            this.lblElapsedCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblElapsed_B6
            //
            this.lblElapsed_B6.AutoSize = false;
            this.lblElapsed_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblElapsed_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblElapsed_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblElapsed_B6.Location = new System.Drawing.Point(100, 152);
            this.lblElapsed_B6.Name = "lblElapsed_B6";
            this.lblElapsed_B6.Size = new System.Drawing.Size(310, 22);
            this.lblElapsed_B6.TabIndex = 8;
            this.lblElapsed_B6.Text = "0.0 s";
            this.lblElapsed_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblResultCap_B6
            //
            this.lblResultCap_B6.AutoSize = false;
            this.lblResultCap_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblResultCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblResultCap_B6.ForeColor = System.Drawing.Color.FromArgb(26, 52, 84);
            this.lblResultCap_B6.Location = new System.Drawing.Point(18, 180);
            this.lblResultCap_B6.Name = "lblResultCap_B6";
            this.lblResultCap_B6.Size = new System.Drawing.Size(80, 22);
            this.lblResultCap_B6.TabIndex = 9;
            this.lblResultCap_B6.Text = "上次结果";
            this.lblResultCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblResult_B6
            //
            this.lblResult_B6.AutoSize = false;
            this.lblResult_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblResult_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblResult_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblResult_B6.Location = new System.Drawing.Point(100, 180);
            this.lblResult_B6.Name = "lblResult_B6";
            this.lblResult_B6.Size = new System.Drawing.Size(310, 22);
            this.lblResult_B6.TabIndex = 10;
            this.lblResult_B6.Text = "—";
            this.lblResult_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblMsgCap_B6
            //
            this.lblMsgCap_B6.AutoSize = false;
            this.lblMsgCap_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblMsgCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblMsgCap_B6.ForeColor = System.Drawing.Color.FromArgb(26, 52, 84);
            this.lblMsgCap_B6.Location = new System.Drawing.Point(18, 208);
            this.lblMsgCap_B6.Name = "lblMsgCap_B6";
            this.lblMsgCap_B6.Size = new System.Drawing.Size(80, 22);
            this.lblMsgCap_B6.TabIndex = 11;
            this.lblMsgCap_B6.Text = "消息";
            this.lblMsgCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblMsg_B6
            //
            this.lblMsg_B6.AutoSize = false;
            this.lblMsg_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblMsg_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblMsg_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblMsg_B6.Location = new System.Drawing.Point(100, 208);
            this.lblMsg_B6.Name = "lblMsg_B6";
            this.lblMsg_B6.Size = new System.Drawing.Size(310, 34);
            this.lblMsg_B6.TabIndex = 12;
            this.lblMsg_B6.Text = "未开始";
            this.lblMsg_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // grpRun_B6
            //
            this.grpRun_B6.BackColor = System.Drawing.Color.White;
            this.grpRun_B6.Controls.Add(this.btnRun_B6);
            this.grpRun_B6.Controls.Add(this.btnAbort_B6);
            this.grpRun_B6.Controls.Add(this.btnReset_B6);
            this.grpRun_B6.Controls.Add(this.lblStepCap_B6);
            this.grpRun_B6.Controls.Add(this.lblStep_B6);
            this.grpRun_B6.Controls.Add(this.lblLoopCap_B6);
            this.grpRun_B6.Controls.Add(this.lblLoop_B6);
            this.grpRun_B6.Controls.Add(this.lblElapsedCap_B6);
            this.grpRun_B6.Controls.Add(this.lblElapsed_B6);
            this.grpRun_B6.Controls.Add(this.lblResultCap_B6);
            this.grpRun_B6.Controls.Add(this.lblResult_B6);
            this.grpRun_B6.Controls.Add(this.lblMsgCap_B6);
            this.grpRun_B6.Controls.Add(this.lblMsg_B6);
            this.grpRun_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpRun_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.grpRun_B6.Location = new System.Drawing.Point(490, 62);
            this.grpRun_B6.Name = "grpRun_B6";
            this.grpRun_B6.Size = new System.Drawing.Size(420, 250);
            this.grpRun_B6.TabIndex = 4;
            this.grpRun_B6.TabStop = false;
            this.grpRun_B6.Text = "手动一键运动（调用已有清洗流程）";
            //
            // lblAxisXCap_B6
            //
            this.lblAxisXCap_B6.AutoSize = false;
            this.lblAxisXCap_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisXCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblAxisXCap_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblAxisXCap_B6.Location = new System.Drawing.Point(14, 28);
            this.lblAxisXCap_B6.Name = "lblAxisXCap_B6";
            this.lblAxisXCap_B6.Size = new System.Drawing.Size(150, 22);
            this.lblAxisXCap_B6.TabIndex = 0;
            this.lblAxisXCap_B6.Text = "X 轴";
            this.lblAxisXCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosX_B6
            //
            this.lblPosX_B6.AutoSize = false;
            this.lblPosX_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblPosX_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblPosX_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosX_B6.Location = new System.Drawing.Point(170, 28);
            this.lblPosX_B6.Name = "lblPosX_B6";
            this.lblPosX_B6.Size = new System.Drawing.Size(110, 22);
            this.lblPosX_B6.TabIndex = 1;
            this.lblPosX_B6.Text = "0.000";
            this.lblPosX_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAxisYCap_B6
            //
            this.lblAxisYCap_B6.AutoSize = false;
            this.lblAxisYCap_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisYCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblAxisYCap_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblAxisYCap_B6.Location = new System.Drawing.Point(14, 56);
            this.lblAxisYCap_B6.Name = "lblAxisYCap_B6";
            this.lblAxisYCap_B6.Size = new System.Drawing.Size(150, 22);
            this.lblAxisYCap_B6.TabIndex = 2;
            this.lblAxisYCap_B6.Text = "Y 轴";
            this.lblAxisYCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosY_B6
            //
            this.lblPosY_B6.AutoSize = false;
            this.lblPosY_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblPosY_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblPosY_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosY_B6.Location = new System.Drawing.Point(170, 56);
            this.lblPosY_B6.Name = "lblPosY_B6";
            this.lblPosY_B6.Size = new System.Drawing.Size(110, 22);
            this.lblPosY_B6.TabIndex = 3;
            this.lblPosY_B6.Text = "0.000";
            this.lblPosY_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAxisZCap_B6
            //
            this.lblAxisZCap_B6.AutoSize = false;
            this.lblAxisZCap_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisZCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblAxisZCap_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblAxisZCap_B6.Location = new System.Drawing.Point(14, 84);
            this.lblAxisZCap_B6.Name = "lblAxisZCap_B6";
            this.lblAxisZCap_B6.Size = new System.Drawing.Size(150, 22);
            this.lblAxisZCap_B6.TabIndex = 4;
            this.lblAxisZCap_B6.Text = "Z 轴";
            this.lblAxisZCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosZ_B6
            //
            this.lblPosZ_B6.AutoSize = false;
            this.lblPosZ_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblPosZ_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblPosZ_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosZ_B6.Location = new System.Drawing.Point(170, 84);
            this.lblPosZ_B6.Name = "lblPosZ_B6";
            this.lblPosZ_B6.Size = new System.Drawing.Size(110, 22);
            this.lblPosZ_B6.TabIndex = 5;
            this.lblPosZ_B6.Text = "0.000";
            this.lblPosZ_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAxisRCap_B6
            //
            this.lblAxisRCap_B6.AutoSize = false;
            this.lblAxisRCap_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisRCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblAxisRCap_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblAxisRCap_B6.Location = new System.Drawing.Point(14, 112);
            this.lblAxisRCap_B6.Name = "lblAxisRCap_B6";
            this.lblAxisRCap_B6.Size = new System.Drawing.Size(150, 22);
            this.lblAxisRCap_B6.TabIndex = 6;
            this.lblAxisRCap_B6.Text = "R 轴（擦洗电机）";
            this.lblAxisRCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPosR_B6
            //
            this.lblPosR_B6.AutoSize = false;
            this.lblPosR_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblPosR_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblPosR_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblPosR_B6.Location = new System.Drawing.Point(170, 112);
            this.lblPosR_B6.Name = "lblPosR_B6";
            this.lblPosR_B6.Size = new System.Drawing.Size(110, 22);
            this.lblPosR_B6.TabIndex = 7;
            this.lblPosR_B6.Text = "0.000";
            this.lblPosR_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblCylMCap_B6
            //
            this.lblCylMCap_B6.AutoSize = false;
            this.lblCylMCap_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblCylMCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblCylMCap_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblCylMCap_B6.Location = new System.Drawing.Point(14, 148);
            this.lblCylMCap_B6.Name = "lblCylMCap_B6";
            this.lblCylMCap_B6.Size = new System.Drawing.Size(110, 22);
            this.lblCylMCap_B6.TabIndex = 8;
            this.lblCylMCap_B6.Text = "擦洗气缸 动点";
            this.lblCylMCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lampCylM_B6
            //
            this.lampCylM_B6.BackColor = System.Drawing.Color.Gray;
            this.lampCylM_B6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lampCylM_B6.Location = new System.Drawing.Point(130, 152);
            this.lampCylM_B6.Name = "lampCylM_B6";
            this.lampCylM_B6.Size = new System.Drawing.Size(14, 14);
            this.lampCylM_B6.TabIndex = 9;
            //
            // lblCylOCap_B6
            //
            this.lblCylOCap_B6.AutoSize = false;
            this.lblCylOCap_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblCylOCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblCylOCap_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblCylOCap_B6.Location = new System.Drawing.Point(180, 148);
            this.lblCylOCap_B6.Name = "lblCylOCap_B6";
            this.lblCylOCap_B6.Size = new System.Drawing.Size(60, 22);
            this.lblCylOCap_B6.TabIndex = 10;
            this.lblCylOCap_B6.Text = "原点";
            this.lblCylOCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lampCylO_B6
            //
            this.lampCylO_B6.BackColor = System.Drawing.Color.Gray;
            this.lampCylO_B6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lampCylO_B6.Location = new System.Drawing.Point(240, 152);
            this.lampCylO_B6.Name = "lampCylO_B6";
            this.lampCylO_B6.Size = new System.Drawing.Size(14, 14);
            this.lampCylO_B6.TabIndex = 11;
            //
            // lblSignalCap_B6
            //
            this.lblSignalCap_B6.AutoSize = false;
            this.lblSignalCap_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblSignalCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblSignalCap_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblSignalCap_B6.Location = new System.Drawing.Point(14, 176);
            this.lblSignalCap_B6.Name = "lblSignalCap_B6";
            this.lblSignalCap_B6.Size = new System.Drawing.Size(110, 22);
            this.lblSignalCap_B6.TabIndex = 12;
            this.lblSignalCap_B6.Text = "擦洗信号（计长）";
            this.lblSignalCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lampSignal_B6
            //
            this.lampSignal_B6.BackColor = System.Drawing.Color.Gray;
            this.lampSignal_B6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lampSignal_B6.Location = new System.Drawing.Point(130, 180);
            this.lampSignal_B6.Name = "lampSignal_B6";
            this.lampSignal_B6.Size = new System.Drawing.Size(14, 14);
            this.lampSignal_B6.TabIndex = 13;
            //
            // lblSignalTip_B6
            //
            this.lblSignalTip_B6.AutoSize = false;
            this.lblSignalTip_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblSignalTip_B6.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblSignalTip_B6.ForeColor = System.Drawing.Color.DimGray;
            this.lblSignalTip_B6.Location = new System.Drawing.Point(160, 176);
            this.lblSignalTip_B6.Name = "lblSignalTip_B6";
            this.lblSignalTip_B6.Size = new System.Drawing.Size(240, 22);
            this.lblSignalTip_B6.TabIndex = 14;
            this.lblSignalTip_B6.Text = "（电机每过一个标记闪一次）";
            this.lblSignalTip_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblOutGlueCap_B6
            //
            this.lblOutGlueCap_B6.AutoSize = false;
            this.lblOutGlueCap_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblOutGlueCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblOutGlueCap_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblOutGlueCap_B6.Location = new System.Drawing.Point(14, 204);
            this.lblOutGlueCap_B6.Name = "lblOutGlueCap_B6";
            this.lblOutGlueCap_B6.Size = new System.Drawing.Size(110, 22);
            this.lblOutGlueCap_B6.TabIndex = 15;
            this.lblOutGlueCap_B6.Text = "出胶输出";
            this.lblOutGlueCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lampOutGlue_B6
            //
            this.lampOutGlue_B6.BackColor = System.Drawing.Color.Gray;
            this.lampOutGlue_B6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lampOutGlue_B6.Location = new System.Drawing.Point(130, 208);
            this.lampOutGlue_B6.Name = "lampOutGlue_B6";
            this.lampOutGlue_B6.Size = new System.Drawing.Size(14, 14);
            this.lampOutGlue_B6.TabIndex = 16;
            //
            // lblOutGlueTip_B6
            //
            this.lblOutGlueTip_B6.AutoSize = false;
            this.lblOutGlueTip_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblOutGlueTip_B6.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblOutGlueTip_B6.ForeColor = System.Drawing.Color.DimGray;
            this.lblOutGlueTip_B6.Location = new System.Drawing.Point(160, 204);
            this.lblOutGlueTip_B6.Name = "lblOutGlueTip_B6";
            this.lblOutGlueTip_B6.Size = new System.Drawing.Size(240, 22);
            this.lblOutGlueTip_B6.TabIndex = 17;
            this.lblOutGlueTip_B6.Text = "（清洗全过程强制关闭）";
            this.lblOutGlueTip_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblStatNote_B6
            //
            this.lblStatNote_B6.AutoSize = false;
            this.lblStatNote_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblStatNote_B6.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblStatNote_B6.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatNote_B6.Location = new System.Drawing.Point(14, 230);
            this.lblStatNote_B6.Name = "lblStatNote_B6";
            this.lblStatNote_B6.Size = new System.Drawing.Size(390, 62);
            this.lblStatNote_B6.TabIndex = 18;
            this.lblStatNote_B6.Text = "说明：位置参数改完点【保存参数】，会同时写入\r\nStationPara.ini；工艺参数写入 NeedlePara.ini。\r\n【移动】/【取当前】只动轴，不改参数。";
            this.lblStatNote_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // grpStat_B6
            //
            this.grpStat_B6.BackColor = System.Drawing.Color.White;
            this.grpStat_B6.Controls.Add(this.lblAxisXCap_B6);
            this.grpStat_B6.Controls.Add(this.lblPosX_B6);
            this.grpStat_B6.Controls.Add(this.lblAxisYCap_B6);
            this.grpStat_B6.Controls.Add(this.lblPosY_B6);
            this.grpStat_B6.Controls.Add(this.lblAxisZCap_B6);
            this.grpStat_B6.Controls.Add(this.lblPosZ_B6);
            this.grpStat_B6.Controls.Add(this.lblAxisRCap_B6);
            this.grpStat_B6.Controls.Add(this.lblPosR_B6);
            this.grpStat_B6.Controls.Add(this.lblCylMCap_B6);
            this.grpStat_B6.Controls.Add(this.lampCylM_B6);
            this.grpStat_B6.Controls.Add(this.lblCylOCap_B6);
            this.grpStat_B6.Controls.Add(this.lampCylO_B6);
            this.grpStat_B6.Controls.Add(this.lblSignalCap_B6);
            this.grpStat_B6.Controls.Add(this.lampSignal_B6);
            this.grpStat_B6.Controls.Add(this.lblSignalTip_B6);
            this.grpStat_B6.Controls.Add(this.lblOutGlueCap_B6);
            this.grpStat_B6.Controls.Add(this.lampOutGlue_B6);
            this.grpStat_B6.Controls.Add(this.lblOutGlueTip_B6);
            this.grpStat_B6.Controls.Add(this.lblStatNote_B6);
            this.grpStat_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpStat_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.grpStat_B6.Location = new System.Drawing.Point(490, 322);
            this.grpStat_B6.Name = "grpStat_B6";
            this.grpStat_B6.Size = new System.Drawing.Size(420, 306);
            this.grpStat_B6.TabIndex = 5;
            this.grpStat_B6.TabStop = false;
            this.grpStat_B6.Text = "实时状态";
            //
            // pnlAxis_B6
            //
            this.pnlAxis_B6.BackColor = System.Drawing.Color.White;
            this.pnlAxis_B6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAxis_B6.Controls.Add(this.lblAxisPlaceholder_B6);
            this.pnlAxis_B6.Location = new System.Drawing.Point(920, 62);
            this.pnlAxis_B6.Name = "pnlAxis_B6";
            this.pnlAxis_B6.Size = new System.Drawing.Size(276, 452);
            this.pnlAxis_B6.TabIndex = 6;
            //
            // lblAxisPlaceholder_B6
            //
            this.lblAxisPlaceholder_B6.AutoSize = false;
            this.lblAxisPlaceholder_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisPlaceholder_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblAxisPlaceholder_B6.ForeColor = System.Drawing.Color.DimGray;
            this.lblAxisPlaceholder_B6.Location = new System.Drawing.Point(14, 14);
            this.lblAxisPlaceholder_B6.Name = "lblAxisPlaceholder_B6";
            this.lblAxisPlaceholder_B6.Size = new System.Drawing.Size(240, 24);
            this.lblAxisPlaceholder_B6.TabIndex = 0;
            this.lblAxisPlaceholder_B6.Text = "（轴操作窗口：运行时载入）";
            this.lblAxisPlaceholder_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlCyl_B6
            //
            this.pnlCyl_B6.BackColor = System.Drawing.Color.White;
            this.pnlCyl_B6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCyl_B6.Controls.Add(this.lblCylPlaceholder_B6);
            this.pnlCyl_B6.Location = new System.Drawing.Point(920, 522);
            this.pnlCyl_B6.Name = "pnlCyl_B6";
            this.pnlCyl_B6.Size = new System.Drawing.Size(276, 120);
            this.pnlCyl_B6.TabIndex = 7;
            //
            // lblCylPlaceholder_B6
            //
            this.lblCylPlaceholder_B6.AutoSize = false;
            this.lblCylPlaceholder_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblCylPlaceholder_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblCylPlaceholder_B6.ForeColor = System.Drawing.Color.DimGray;
            this.lblCylPlaceholder_B6.Location = new System.Drawing.Point(14, 14);
            this.lblCylPlaceholder_B6.Name = "lblCylPlaceholder_B6";
            this.lblCylPlaceholder_B6.Size = new System.Drawing.Size(240, 24);
            this.lblCylPlaceholder_B6.TabIndex = 0;
            this.lblCylPlaceholder_B6.Text = "（擦洗气缸窗口：运行时载入）";
            this.lblCylPlaceholder_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblAxisTip_B6
            //
            this.lblAxisTip_B6.AutoSize = false;
            this.lblAxisTip_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisTip_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblAxisTip_B6.ForeColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.lblAxisTip_B6.Location = new System.Drawing.Point(1206, 62);
            this.lblAxisTip_B6.Name = "lblAxisTip_B6";
            this.lblAxisTip_B6.Size = new System.Drawing.Size(280, 22);
            this.lblAxisTip_B6.TabIndex = 8;
            this.lblAxisTip_B6.Text = "本工位轴手动操作";
            this.lblAxisTip_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblNote_B6
            //
            this.lblNote_B6.AutoSize = false;
            this.lblNote_B6.BackColor = System.Drawing.Color.Transparent;
            this.lblNote_B6.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblNote_B6.ForeColor = System.Drawing.Color.DimGray;
            this.lblNote_B6.Location = new System.Drawing.Point(1206, 92);
            this.lblNote_B6.Name = "lblNote_B6";
            this.lblNote_B6.Size = new System.Drawing.Size(280, 470);
            this.lblNote_B6.TabIndex = 9;
            this.lblNote_B6.Text = "清洗动作顺序（流程内部）：\r\n1） 气缸打开（让开），针头才能下降；\r\n2） XY 到清洗位，Z 降到插入深度；\r\n3） 气缸闭合夹住针头，按「清洗延时」停；\r\n4） Z 抬到安全高度拔针，胶被擦掉；\r\n5） 气缸打开，擦洗电机转动卷走脏布；\r\n6） 每来一个「擦洗信号」计 1 次，够\r\n    「信号次数」就停电机，清洗结束。\r\n\r\n信号次数越多，布卷得越远（换到干净面）；\r\n换布卷后一般 3~5 次，脏得快就加大。\r\n\r\n布卷错方向 / 越洗越脏：勾选「擦洗电机\r\n反转」，不要改线，也不要把速度填负数。\r\n擦了老半天不结束：单步超时要比「两个擦洗\r\n信号之间的间隔」长，否则会被判超时报警。\r\n\r\n示教顺序建议：\r\n1） 轴操作窗把 Z 抬到安全高度；\r\n2） 手动开到擦洗块上方，取当前填 X/Y；\r\n3） 慢速下探到清洗深度，取当前填 Z；\r\n4） 保存参数 → 一键清洗，验证整套动作。";
            this.lblNote_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            ((System.ComponentModel.ISupportInitialize)(this.numCleanX_A3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCleanY_A3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCleanZ_A3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSafeZ_A3)).EndInit();
            this.grpPos_A3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numHoldDelay_A3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSignalCount_A3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMotorSpeed_A3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCylWait_A3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInPosWait_A3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStepTimeout_A3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEveryN_A3)).EndInit();
            this.grpCraft_A3.ResumeLayout(false);
            this.grpRun_A3.ResumeLayout(false);
            this.grpStat_A3.ResumeLayout(false);
            this.pnlAxis_A3.ResumeLayout(false);
            this.pnlCyl_A3.ResumeLayout(false);
            this.tabPage_CleanA3.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)(this.numCleanX_A6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCleanY_A6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCleanZ_A6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSafeZ_A6)).EndInit();
            this.grpPos_A6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numHoldDelay_A6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSignalCount_A6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMotorSpeed_A6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCylWait_A6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInPosWait_A6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStepTimeout_A6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEveryN_A6)).EndInit();
            this.grpCraft_A6.ResumeLayout(false);
            this.grpRun_A6.ResumeLayout(false);
            this.grpStat_A6.ResumeLayout(false);
            this.pnlAxis_A6.ResumeLayout(false);
            this.pnlCyl_A6.ResumeLayout(false);
            this.tabPage_CleanA6.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)(this.numCleanX_B6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCleanY_B6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCleanZ_B6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSafeZ_B6)).EndInit();
            this.grpPos_B6.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numHoldDelay_B6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSignalCount_B6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMotorSpeed_B6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCylWait_B6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInPosWait_B6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStepTimeout_B6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEveryN_B6)).EndInit();
            this.grpCraft_B6.ResumeLayout(false);
            this.grpRun_B6.ResumeLayout(false);
            this.grpStat_B6.ResumeLayout(false);
            this.pnlAxis_B6.ResumeLayout(false);
            this.pnlCyl_B6.ResumeLayout(false);
            this.tabPage_CleanB6.ResumeLayout(false);

            //
            // tabControl_Clean
            //
            this.tabControl_Clean.Controls.Add(this.tabPage_CleanA3);
            this.tabControl_Clean.Controls.Add(this.tabPage_CleanA6);
            this.tabControl_Clean.Controls.Add(this.tabPage_CleanB6);
            this.tabControl_Clean.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl_Clean.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.tabControl_Clean.ItemSize = new System.Drawing.Size(160, 30);
            this.tabControl_Clean.Location = new System.Drawing.Point(0, 0);
            this.tabControl_Clean.Name = "tabControl_Clean";
            this.tabControl_Clean.Padding = new System.Drawing.Point(12, 4);
            this.tabControl_Clean.SelectedIndex = 0;
            this.tabControl_Clean.Size = new System.Drawing.Size(1514, 686);
            this.tabControl_Clean.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControl_Clean.TabIndex = 0;

            //
            // tabPage_CleanA3
            //
            this.tabPage_CleanA3.AutoScroll = true;
            this.tabPage_CleanA3.BackColor = System.Drawing.Color.FromArgb(243, 248, 253);
            this.tabPage_CleanA3.Controls.Add(this.lblTitle_A3);
            this.tabPage_CleanA3.Controls.Add(this.lblHint_A3);
            this.tabPage_CleanA3.Controls.Add(this.grpPos_A3);
            this.tabPage_CleanA3.Controls.Add(this.grpCraft_A3);
            this.tabPage_CleanA3.Controls.Add(this.grpRun_A3);
            this.tabPage_CleanA3.Controls.Add(this.grpStat_A3);
            this.tabPage_CleanA3.Controls.Add(this.pnlAxis_A3);
            this.tabPage_CleanA3.Controls.Add(this.pnlCyl_A3);
            this.tabPage_CleanA3.Controls.Add(this.lblAxisTip_A3);
            this.tabPage_CleanA3.Controls.Add(this.lblNote_A3);
            this.tabPage_CleanA3.Location = new System.Drawing.Point(4, 34);
            this.tabPage_CleanA3.Name = "tabPage_CleanA3";
            this.tabPage_CleanA3.Size = new System.Drawing.Size(1506, 648);
            this.tabPage_CleanA3.TabIndex = 0;
            this.tabPage_CleanA3.Text = "A3 左下层涂脂针";

            //
            // tabPage_CleanA6
            //
            this.tabPage_CleanA6.AutoScroll = true;
            this.tabPage_CleanA6.BackColor = System.Drawing.Color.FromArgb(253, 249, 242);
            this.tabPage_CleanA6.Controls.Add(this.lblTitle_A6);
            this.tabPage_CleanA6.Controls.Add(this.lblHint_A6);
            this.tabPage_CleanA6.Controls.Add(this.grpPos_A6);
            this.tabPage_CleanA6.Controls.Add(this.grpCraft_A6);
            this.tabPage_CleanA6.Controls.Add(this.grpRun_A6);
            this.tabPage_CleanA6.Controls.Add(this.grpStat_A6);
            this.tabPage_CleanA6.Controls.Add(this.pnlAxis_A6);
            this.tabPage_CleanA6.Controls.Add(this.pnlCyl_A6);
            this.tabPage_CleanA6.Controls.Add(this.lblAxisTip_A6);
            this.tabPage_CleanA6.Controls.Add(this.lblNote_A6);
            this.tabPage_CleanA6.Location = new System.Drawing.Point(4, 34);
            this.tabPage_CleanA6.Name = "tabPage_CleanA6";
            this.tabPage_CleanA6.Size = new System.Drawing.Size(1506, 648);
            this.tabPage_CleanA6.TabIndex = 1;
            this.tabPage_CleanA6.Text = "A6 左上层涂脂针";

            //
            // tabPage_CleanB6
            //
            this.tabPage_CleanB6.AutoScroll = true;
            this.tabPage_CleanB6.BackColor = System.Drawing.Color.FromArgb(246, 249, 240);
            this.tabPage_CleanB6.Controls.Add(this.lblTitle_B6);
            this.tabPage_CleanB6.Controls.Add(this.lblHint_B6);
            this.tabPage_CleanB6.Controls.Add(this.grpPos_B6);
            this.tabPage_CleanB6.Controls.Add(this.grpCraft_B6);
            this.tabPage_CleanB6.Controls.Add(this.grpRun_B6);
            this.tabPage_CleanB6.Controls.Add(this.grpStat_B6);
            this.tabPage_CleanB6.Controls.Add(this.pnlAxis_B6);
            this.tabPage_CleanB6.Controls.Add(this.pnlCyl_B6);
            this.tabPage_CleanB6.Controls.Add(this.lblAxisTip_B6);
            this.tabPage_CleanB6.Controls.Add(this.lblNote_B6);
            this.tabPage_CleanB6.Location = new System.Drawing.Point(4, 34);
            this.tabPage_CleanB6.Name = "tabPage_CleanB6";
            this.tabPage_CleanB6.Size = new System.Drawing.Size(1506, 648);
            this.tabPage_CleanB6.TabIndex = 2;
            this.tabPage_CleanB6.Text = "B6 右点胶针";

            //
            // Form_NeedleCleanPara
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1514, 686);
            this.Controls.Add(this.tabControl_Clean);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_NeedleCleanPara";
            this.Text = "针头清洗参数";
            this.tabControl_Clean.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl_Clean;
        private System.Windows.Forms.TabPage tabPage_CleanA3;
        private System.Windows.Forms.TabPage tabPage_CleanA6;
        private System.Windows.Forms.TabPage tabPage_CleanB6;

        private System.Windows.Forms.Label lblTitle_A3;
        private System.Windows.Forms.Label lblHint_A3;
        private System.Windows.Forms.Label lblPosCleanX_A3;
        private DevComponents.Editors.DoubleInput numCleanX_A3;
        private System.Windows.Forms.Button btnMoveCleanX_A3;
        private System.Windows.Forms.Button btnTakeCleanX_A3;
        private System.Windows.Forms.Label lblPosCleanY_A3;
        private DevComponents.Editors.DoubleInput numCleanY_A3;
        private System.Windows.Forms.Button btnMoveCleanY_A3;
        private System.Windows.Forms.Button btnTakeCleanY_A3;
        private System.Windows.Forms.Label lblPosCleanZ_A3;
        private DevComponents.Editors.DoubleInput numCleanZ_A3;
        private System.Windows.Forms.Button btnMoveCleanZ_A3;
        private System.Windows.Forms.Button btnTakeCleanZ_A3;
        private System.Windows.Forms.Label lblPosSafeZ_A3;
        private DevComponents.Editors.DoubleInput numSafeZ_A3;
        private System.Windows.Forms.Button btnMoveSafeZ_A3;
        private System.Windows.Forms.Button btnTakeSafeZ_A3;
        private System.Windows.Forms.GroupBox grpPos_A3;
        private System.Windows.Forms.Label lblHoldDelay_A3;
        private DevComponents.Editors.DoubleInput numHoldDelay_A3;
        private System.Windows.Forms.Label lblSignalCount_A3;
        private DevComponents.Editors.IntegerInput numSignalCount_A3;
        private System.Windows.Forms.Label lblMotorSpeed_A3;
        private DevComponents.Editors.DoubleInput numMotorSpeed_A3;
        private System.Windows.Forms.Label lblCylWait_A3;
        private DevComponents.Editors.DoubleInput numCylWait_A3;
        private System.Windows.Forms.Label lblInPosWait_A3;
        private DevComponents.Editors.DoubleInput numInPosWait_A3;
        private System.Windows.Forms.Label lblStepTimeout_A3;
        private DevComponents.Editors.DoubleInput numStepTimeout_A3;
        private System.Windows.Forms.Label lblEveryN_A3;
        private DevComponents.Editors.IntegerInput numEveryN_A3;
        private System.Windows.Forms.Label lblEveryNTip_A3;
        private System.Windows.Forms.CheckBox chkCylSensor_A3;
        private System.Windows.Forms.CheckBox chkCylReverse_A3;
        private System.Windows.Forms.CheckBox chkCheckTaught_A3;
        private System.Windows.Forms.CheckBox chkMotorReverse_A3;
        private System.Windows.Forms.Button btnSave_A3;
        private System.Windows.Forms.Button btnReload_A3;
        private System.Windows.Forms.Button btnRefresh_A3;
        private System.Windows.Forms.GroupBox grpCraft_A3;
        private System.Windows.Forms.Button btnRun_A3;
        private System.Windows.Forms.Button btnAbort_A3;
        private System.Windows.Forms.Button btnReset_A3;
        private System.Windows.Forms.Label lblStepCap_A3;
        private System.Windows.Forms.Label lblStep_A3;
        private System.Windows.Forms.Label lblLoopCap_A3;
        private System.Windows.Forms.Label lblLoop_A3;
        private System.Windows.Forms.Label lblElapsedCap_A3;
        private System.Windows.Forms.Label lblElapsed_A3;
        private System.Windows.Forms.Label lblResultCap_A3;
        private System.Windows.Forms.Label lblResult_A3;
        private System.Windows.Forms.Label lblMsgCap_A3;
        private System.Windows.Forms.Label lblMsg_A3;
        private System.Windows.Forms.GroupBox grpRun_A3;
        private System.Windows.Forms.Label lblAxisXCap_A3;
        private System.Windows.Forms.Label lblPosX_A3;
        private System.Windows.Forms.Label lblAxisYCap_A3;
        private System.Windows.Forms.Label lblPosY_A3;
        private System.Windows.Forms.Label lblAxisZCap_A3;
        private System.Windows.Forms.Label lblPosZ_A3;
        private System.Windows.Forms.Label lblAxisRCap_A3;
        private System.Windows.Forms.Label lblPosR_A3;
        private System.Windows.Forms.Label lblCylMCap_A3;
        private System.Windows.Forms.Label lampCylM_A3;
        private System.Windows.Forms.Label lblCylOCap_A3;
        private System.Windows.Forms.Label lampCylO_A3;
        private System.Windows.Forms.Label lblSignalCap_A3;
        private System.Windows.Forms.Label lampSignal_A3;
        private System.Windows.Forms.Label lblSignalTip_A3;
        private System.Windows.Forms.Label lblOutGlueCap_A3;
        private System.Windows.Forms.Label lampOutGlue_A3;
        private System.Windows.Forms.Label lblOutGlueTip_A3;
        private System.Windows.Forms.Label lblStatNote_A3;
        private System.Windows.Forms.GroupBox grpStat_A3;
        private System.Windows.Forms.Panel pnlAxis_A3;
        private System.Windows.Forms.Label lblAxisPlaceholder_A3;
        private System.Windows.Forms.Panel pnlCyl_A3;
        private System.Windows.Forms.Label lblCylPlaceholder_A3;
        private System.Windows.Forms.Label lblAxisTip_A3;
        private System.Windows.Forms.Label lblNote_A3;

        private System.Windows.Forms.Label lblTitle_A6;
        private System.Windows.Forms.Label lblHint_A6;
        private System.Windows.Forms.Label lblPosCleanX_A6;
        private DevComponents.Editors.DoubleInput numCleanX_A6;
        private System.Windows.Forms.Button btnMoveCleanX_A6;
        private System.Windows.Forms.Button btnTakeCleanX_A6;
        private System.Windows.Forms.Label lblPosCleanY_A6;
        private DevComponents.Editors.DoubleInput numCleanY_A6;
        private System.Windows.Forms.Button btnMoveCleanY_A6;
        private System.Windows.Forms.Button btnTakeCleanY_A6;
        private System.Windows.Forms.Label lblPosCleanZ_A6;
        private DevComponents.Editors.DoubleInput numCleanZ_A6;
        private System.Windows.Forms.Button btnMoveCleanZ_A6;
        private System.Windows.Forms.Button btnTakeCleanZ_A6;
        private System.Windows.Forms.Label lblPosSafeZ_A6;
        private DevComponents.Editors.DoubleInput numSafeZ_A6;
        private System.Windows.Forms.Button btnMoveSafeZ_A6;
        private System.Windows.Forms.Button btnTakeSafeZ_A6;
        private System.Windows.Forms.GroupBox grpPos_A6;
        private System.Windows.Forms.Label lblHoldDelay_A6;
        private DevComponents.Editors.DoubleInput numHoldDelay_A6;
        private System.Windows.Forms.Label lblSignalCount_A6;
        private DevComponents.Editors.IntegerInput numSignalCount_A6;
        private System.Windows.Forms.Label lblMotorSpeed_A6;
        private DevComponents.Editors.DoubleInput numMotorSpeed_A6;
        private System.Windows.Forms.Label lblCylWait_A6;
        private DevComponents.Editors.DoubleInput numCylWait_A6;
        private System.Windows.Forms.Label lblInPosWait_A6;
        private DevComponents.Editors.DoubleInput numInPosWait_A6;
        private System.Windows.Forms.Label lblStepTimeout_A6;
        private DevComponents.Editors.DoubleInput numStepTimeout_A6;
        private System.Windows.Forms.Label lblEveryN_A6;
        private DevComponents.Editors.IntegerInput numEveryN_A6;
        private System.Windows.Forms.Label lblEveryNTip_A6;
        private System.Windows.Forms.CheckBox chkCylSensor_A6;
        private System.Windows.Forms.CheckBox chkCylReverse_A6;
        private System.Windows.Forms.CheckBox chkCheckTaught_A6;
        private System.Windows.Forms.CheckBox chkMotorReverse_A6;
        private System.Windows.Forms.Button btnSave_A6;
        private System.Windows.Forms.Button btnReload_A6;
        private System.Windows.Forms.Button btnRefresh_A6;
        private System.Windows.Forms.GroupBox grpCraft_A6;
        private System.Windows.Forms.Button btnRun_A6;
        private System.Windows.Forms.Button btnAbort_A6;
        private System.Windows.Forms.Button btnReset_A6;
        private System.Windows.Forms.Label lblStepCap_A6;
        private System.Windows.Forms.Label lblStep_A6;
        private System.Windows.Forms.Label lblLoopCap_A6;
        private System.Windows.Forms.Label lblLoop_A6;
        private System.Windows.Forms.Label lblElapsedCap_A6;
        private System.Windows.Forms.Label lblElapsed_A6;
        private System.Windows.Forms.Label lblResultCap_A6;
        private System.Windows.Forms.Label lblResult_A6;
        private System.Windows.Forms.Label lblMsgCap_A6;
        private System.Windows.Forms.Label lblMsg_A6;
        private System.Windows.Forms.GroupBox grpRun_A6;
        private System.Windows.Forms.Label lblAxisXCap_A6;
        private System.Windows.Forms.Label lblPosX_A6;
        private System.Windows.Forms.Label lblAxisYCap_A6;
        private System.Windows.Forms.Label lblPosY_A6;
        private System.Windows.Forms.Label lblAxisZCap_A6;
        private System.Windows.Forms.Label lblPosZ_A6;
        private System.Windows.Forms.Label lblAxisRCap_A6;
        private System.Windows.Forms.Label lblPosR_A6;
        private System.Windows.Forms.Label lblCylMCap_A6;
        private System.Windows.Forms.Label lampCylM_A6;
        private System.Windows.Forms.Label lblCylOCap_A6;
        private System.Windows.Forms.Label lampCylO_A6;
        private System.Windows.Forms.Label lblSignalCap_A6;
        private System.Windows.Forms.Label lampSignal_A6;
        private System.Windows.Forms.Label lblSignalTip_A6;
        private System.Windows.Forms.Label lblOutGlueCap_A6;
        private System.Windows.Forms.Label lampOutGlue_A6;
        private System.Windows.Forms.Label lblOutGlueTip_A6;
        private System.Windows.Forms.Label lblStatNote_A6;
        private System.Windows.Forms.GroupBox grpStat_A6;
        private System.Windows.Forms.Panel pnlAxis_A6;
        private System.Windows.Forms.Label lblAxisPlaceholder_A6;
        private System.Windows.Forms.Panel pnlCyl_A6;
        private System.Windows.Forms.Label lblCylPlaceholder_A6;
        private System.Windows.Forms.Label lblAxisTip_A6;
        private System.Windows.Forms.Label lblNote_A6;

        private System.Windows.Forms.Label lblTitle_B6;
        private System.Windows.Forms.Label lblHint_B6;
        private System.Windows.Forms.Label lblPosCleanX_B6;
        private DevComponents.Editors.DoubleInput numCleanX_B6;
        private System.Windows.Forms.Button btnMoveCleanX_B6;
        private System.Windows.Forms.Button btnTakeCleanX_B6;
        private System.Windows.Forms.Label lblPosCleanY_B6;
        private DevComponents.Editors.DoubleInput numCleanY_B6;
        private System.Windows.Forms.Button btnMoveCleanY_B6;
        private System.Windows.Forms.Button btnTakeCleanY_B6;
        private System.Windows.Forms.Label lblPosCleanZ_B6;
        private DevComponents.Editors.DoubleInput numCleanZ_B6;
        private System.Windows.Forms.Button btnMoveCleanZ_B6;
        private System.Windows.Forms.Button btnTakeCleanZ_B6;
        private System.Windows.Forms.Label lblPosSafeZ_B6;
        private DevComponents.Editors.DoubleInput numSafeZ_B6;
        private System.Windows.Forms.Button btnMoveSafeZ_B6;
        private System.Windows.Forms.Button btnTakeSafeZ_B6;
        private System.Windows.Forms.GroupBox grpPos_B6;
        private System.Windows.Forms.Label lblHoldDelay_B6;
        private DevComponents.Editors.DoubleInput numHoldDelay_B6;
        private System.Windows.Forms.Label lblSignalCount_B6;
        private DevComponents.Editors.IntegerInput numSignalCount_B6;
        private System.Windows.Forms.Label lblMotorSpeed_B6;
        private DevComponents.Editors.DoubleInput numMotorSpeed_B6;
        private System.Windows.Forms.Label lblCylWait_B6;
        private DevComponents.Editors.DoubleInput numCylWait_B6;
        private System.Windows.Forms.Label lblInPosWait_B6;
        private DevComponents.Editors.DoubleInput numInPosWait_B6;
        private System.Windows.Forms.Label lblStepTimeout_B6;
        private DevComponents.Editors.DoubleInput numStepTimeout_B6;
        private System.Windows.Forms.Label lblEveryN_B6;
        private DevComponents.Editors.IntegerInput numEveryN_B6;
        private System.Windows.Forms.Label lblEveryNTip_B6;
        private System.Windows.Forms.CheckBox chkCylSensor_B6;
        private System.Windows.Forms.CheckBox chkCylReverse_B6;
        private System.Windows.Forms.CheckBox chkCheckTaught_B6;
        private System.Windows.Forms.CheckBox chkMotorReverse_B6;
        private System.Windows.Forms.Button btnSave_B6;
        private System.Windows.Forms.Button btnReload_B6;
        private System.Windows.Forms.Button btnRefresh_B6;
        private System.Windows.Forms.GroupBox grpCraft_B6;
        private System.Windows.Forms.Button btnRun_B6;
        private System.Windows.Forms.Button btnAbort_B6;
        private System.Windows.Forms.Button btnReset_B6;
        private System.Windows.Forms.Label lblStepCap_B6;
        private System.Windows.Forms.Label lblStep_B6;
        private System.Windows.Forms.Label lblLoopCap_B6;
        private System.Windows.Forms.Label lblLoop_B6;
        private System.Windows.Forms.Label lblElapsedCap_B6;
        private System.Windows.Forms.Label lblElapsed_B6;
        private System.Windows.Forms.Label lblResultCap_B6;
        private System.Windows.Forms.Label lblResult_B6;
        private System.Windows.Forms.Label lblMsgCap_B6;
        private System.Windows.Forms.Label lblMsg_B6;
        private System.Windows.Forms.GroupBox grpRun_B6;
        private System.Windows.Forms.Label lblAxisXCap_B6;
        private System.Windows.Forms.Label lblPosX_B6;
        private System.Windows.Forms.Label lblAxisYCap_B6;
        private System.Windows.Forms.Label lblPosY_B6;
        private System.Windows.Forms.Label lblAxisZCap_B6;
        private System.Windows.Forms.Label lblPosZ_B6;
        private System.Windows.Forms.Label lblAxisRCap_B6;
        private System.Windows.Forms.Label lblPosR_B6;
        private System.Windows.Forms.Label lblCylMCap_B6;
        private System.Windows.Forms.Label lampCylM_B6;
        private System.Windows.Forms.Label lblCylOCap_B6;
        private System.Windows.Forms.Label lampCylO_B6;
        private System.Windows.Forms.Label lblSignalCap_B6;
        private System.Windows.Forms.Label lampSignal_B6;
        private System.Windows.Forms.Label lblSignalTip_B6;
        private System.Windows.Forms.Label lblOutGlueCap_B6;
        private System.Windows.Forms.Label lampOutGlue_B6;
        private System.Windows.Forms.Label lblOutGlueTip_B6;
        private System.Windows.Forms.Label lblStatNote_B6;
        private System.Windows.Forms.GroupBox grpStat_B6;
        private System.Windows.Forms.Panel pnlAxis_B6;
        private System.Windows.Forms.Label lblAxisPlaceholder_B6;
        private System.Windows.Forms.Panel pnlCyl_B6;
        private System.Windows.Forms.Label lblCylPlaceholder_B6;
        private System.Windows.Forms.Label lblAxisTip_B6;
        private System.Windows.Forms.Label lblNote_B6;
    }
}
