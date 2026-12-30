namespace AttachMachine
{
    partial class Form_DispensePara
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
        ///
        /// 【2026-12-19 修改】A3 / A6 / B6 三个工位页已整页删除（控件声明/创建/属性/布局/事件绑定全部注释保留，见下方 // 行），
        /// 本文件现在只剩 1 个页签“坐标系测试”（控件名带 _T 后缀），逻辑只在 DispenseTestPage.cs。
        /// （以下为 2026-12-19 修改前原文，保留备查）
        /// 版面说明：4 个页签（A3 / A6 / B6 三个工位 + 坐标系测试）的控件全部在本文件里，
        /// 三个工位页的控件名只在末尾差一个 _A3 / _A6 / _B6 后缀；
        /// 逻辑在 DispensePage.cs / DispenseTestPage.cs，按“控件名 + 后缀”取控件，三页共用一份。
        /// 在 VS 里调整版面后会由设计器重新生成本方法——所以业务逻辑不要写在这里。
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabControl_Dispense = new System.Windows.Forms.TabControl();
            //===== 2026-12-19 修改：删除 A3/A6/B6 三个工位点胶参数测试页，只保留“坐标系测试”页；以下旧控件声明/创建/属性/事件绑定/布局语句全部注释保留 =====
            //this.tabPage_DispenseA3 = new System.Windows.Forms.TabPage();
            //this.lblTitle_A3 = new System.Windows.Forms.Label();
            //this.lblHint_A3 = new System.Windows.Forms.Label();
            //this.grpLine_A3 = new System.Windows.Forms.GroupBox();
            //this.dgv_A3 = new System.Windows.Forms.DataGridView();
            //this.col_LineNo_A3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            //this.col_UsePos_A3 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            //this.col_StartX_A3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            //this.col_StartY_A3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            //this.col_EndX_A3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            //this.col_EndY_A3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            //this.col_DispenseZ_A3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            //this.col_Speed_A3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            //this.grpCraft_A3 = new System.Windows.Forms.GroupBox();
            //this.lblDefaultSpeed_A3 = new System.Windows.Forms.Label();
            //this.numDefaultSpeed_A3 = new System.Windows.Forms.NumericUpDown();
            //this.lblDefaultZ_A3 = new System.Windows.Forms.Label();
            //this.numDefaultZ_A3 = new System.Windows.Forms.NumericUpDown();
            //this.lblPosDev_A3 = new System.Windows.Forms.Label();
            //this.numPosDev_A3 = new System.Windows.Forms.NumericUpDown();
            //this.lblInPosWait_A3 = new System.Windows.Forms.Label();
            //this.numInPosWait_A3 = new System.Windows.Forms.NumericUpDown();
            //this.lblStepTimeout_A3 = new System.Windows.Forms.Label();
            //this.numStepTimeout_A3 = new System.Windows.Forms.NumericUpDown();
            //this.lblSafeZ_A3 = new System.Windows.Forms.Label();
            //this.numSafeZ_A3 = new System.Windows.Forms.NumericUpDown();
            //this.chkCheckTaught_A3 = new System.Windows.Forms.CheckBox();
            //this.grpRun_A3 = new System.Windows.Forms.GroupBox();
            //this.lblLineNo_A3 = new System.Windows.Forms.Label();
            //this.numLineNo_A3 = new System.Windows.Forms.NumericUpDown();
            //this.btnRunOne_A3 = new System.Windows.Forms.Button();
            //this.btnRunAll_A3 = new System.Windows.Forms.Button();
            //this.btnStop_A3 = new System.Windows.Forms.Button();
            //this.btnMoveStart_A3 = new System.Windows.Forms.Button();
            //this.btnTakeStart_A3 = new System.Windows.Forms.Button();
            //this.btnMoveZ_A3 = new System.Windows.Forms.Button();
            //this.btnTakeZ_A3 = new System.Windows.Forms.Button();
            //this.btnSave_A3 = new System.Windows.Forms.Button();
            //this.btnReload_A3 = new System.Windows.Forms.Button();
            //this.grpStat_A3 = new System.Windows.Forms.GroupBox();
            //this.lblInitedCap_A3 = new System.Windows.Forms.Label();
            //this.lblGroupInited_A3 = new System.Windows.Forms.Label();
            //this.lblActiveCap_A3 = new System.Windows.Forms.Label();
            //this.lblGroupActive_A3 = new System.Windows.Forms.Label();
            //this.lblDoneCap_A3 = new System.Windows.Forms.Label();
            //this.lblGroupDone_A3 = new System.Windows.Forms.Label();
            //this.lblWarnCap_A3 = new System.Windows.Forms.Label();
            //this.lblGroupWarn_A3 = new System.Windows.Forms.Label();
            //this.lblPosXCap_A3 = new System.Windows.Forms.Label();
            //this.lblPosX_A3 = new System.Windows.Forms.Label();
            //this.lblPosYCap_A3 = new System.Windows.Forms.Label();
            //this.lblPosY_A3 = new System.Windows.Forms.Label();
            //this.lblPosZCap_A3 = new System.Windows.Forms.Label();
            //this.lblPosZ_A3 = new System.Windows.Forms.Label();
            //this.lblOutGlueCap_A3 = new System.Windows.Forms.Label();
            //this.lblOutGlue_A3 = new System.Windows.Forms.Label();
            //this.lblStepCap_A3 = new System.Windows.Forms.Label();
            //this.lblStep_A3 = new System.Windows.Forms.Label();
            //this.lblProgressCap_A3 = new System.Windows.Forms.Label();
            //this.lblProgress_A3 = new System.Windows.Forms.Label();
            //this.lblResult_A3 = new System.Windows.Forms.Label();
            //this.lblMsg_A3 = new System.Windows.Forms.Label();
            //this.btnRefresh_A3 = new System.Windows.Forms.Button();
            //this.pnlAxis_A3 = new System.Windows.Forms.Panel();
            //this.lblAxisPlaceholder_A3 = new System.Windows.Forms.Label();
            //this.tabPage_DispenseA6 = new System.Windows.Forms.TabPage();
            //this.lblTitle_A6 = new System.Windows.Forms.Label();
            //this.lblHint_A6 = new System.Windows.Forms.Label();
            //this.grpLine_A6 = new System.Windows.Forms.GroupBox();
            //this.dgv_A6 = new System.Windows.Forms.DataGridView();
            //this.col_LineNo_A6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            //this.col_UsePos_A6 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            //this.col_StartX_A6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            //this.col_StartY_A6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            //this.col_EndX_A6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            //this.col_EndY_A6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            //this.col_DispenseZ_A6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            //this.col_Speed_A6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            //this.grpCraft_A6 = new System.Windows.Forms.GroupBox();
            //this.lblDefaultSpeed_A6 = new System.Windows.Forms.Label();
            //this.numDefaultSpeed_A6 = new System.Windows.Forms.NumericUpDown();
            //this.lblDefaultZ_A6 = new System.Windows.Forms.Label();
            //this.numDefaultZ_A6 = new System.Windows.Forms.NumericUpDown();
            //this.lblPosDev_A6 = new System.Windows.Forms.Label();
            //this.numPosDev_A6 = new System.Windows.Forms.NumericUpDown();
            //this.lblInPosWait_A6 = new System.Windows.Forms.Label();
            //this.numInPosWait_A6 = new System.Windows.Forms.NumericUpDown();
            //this.lblStepTimeout_A6 = new System.Windows.Forms.Label();
            //this.numStepTimeout_A6 = new System.Windows.Forms.NumericUpDown();
            //this.lblSafeZ_A6 = new System.Windows.Forms.Label();
            //this.numSafeZ_A6 = new System.Windows.Forms.NumericUpDown();
            //this.chkCheckTaught_A6 = new System.Windows.Forms.CheckBox();
            //this.grpRun_A6 = new System.Windows.Forms.GroupBox();
            //this.lblLineNo_A6 = new System.Windows.Forms.Label();
            //this.numLineNo_A6 = new System.Windows.Forms.NumericUpDown();
            //this.btnRunOne_A6 = new System.Windows.Forms.Button();
            //this.btnRunAll_A6 = new System.Windows.Forms.Button();
            //this.btnStop_A6 = new System.Windows.Forms.Button();
            //this.btnMoveStart_A6 = new System.Windows.Forms.Button();
            //this.btnTakeStart_A6 = new System.Windows.Forms.Button();
            //this.btnMoveZ_A6 = new System.Windows.Forms.Button();
            //this.btnTakeZ_A6 = new System.Windows.Forms.Button();
            //this.btnSave_A6 = new System.Windows.Forms.Button();
            //this.btnReload_A6 = new System.Windows.Forms.Button();
            //this.grpStat_A6 = new System.Windows.Forms.GroupBox();
            //this.lblInitedCap_A6 = new System.Windows.Forms.Label();
            //this.lblGroupInited_A6 = new System.Windows.Forms.Label();
            //this.lblActiveCap_A6 = new System.Windows.Forms.Label();
            //this.lblGroupActive_A6 = new System.Windows.Forms.Label();
            //this.lblDoneCap_A6 = new System.Windows.Forms.Label();
            //this.lblGroupDone_A6 = new System.Windows.Forms.Label();
            //this.lblWarnCap_A6 = new System.Windows.Forms.Label();
            //this.lblGroupWarn_A6 = new System.Windows.Forms.Label();
            //this.lblPosXCap_A6 = new System.Windows.Forms.Label();
            //this.lblPosX_A6 = new System.Windows.Forms.Label();
            //this.lblPosYCap_A6 = new System.Windows.Forms.Label();
            //this.lblPosY_A6 = new System.Windows.Forms.Label();
            //this.lblPosZCap_A6 = new System.Windows.Forms.Label();
            //this.lblPosZ_A6 = new System.Windows.Forms.Label();
            //this.lblOutGlueCap_A6 = new System.Windows.Forms.Label();
            //this.lblOutGlue_A6 = new System.Windows.Forms.Label();
            //this.lblStepCap_A6 = new System.Windows.Forms.Label();
            //this.lblStep_A6 = new System.Windows.Forms.Label();
            //this.lblProgressCap_A6 = new System.Windows.Forms.Label();
            //this.lblProgress_A6 = new System.Windows.Forms.Label();
            //this.lblResult_A6 = new System.Windows.Forms.Label();
            //this.lblMsg_A6 = new System.Windows.Forms.Label();
            //this.btnRefresh_A6 = new System.Windows.Forms.Button();
            //this.pnlAxis_A6 = new System.Windows.Forms.Panel();
            //this.lblAxisPlaceholder_A6 = new System.Windows.Forms.Label();
            //this.tabPage_DispenseB6 = new System.Windows.Forms.TabPage();
            //this.lblTitle_B6 = new System.Windows.Forms.Label();
            //this.lblHint_B6 = new System.Windows.Forms.Label();
            //this.grpLine_B6 = new System.Windows.Forms.GroupBox();
            //this.dgv_B6 = new System.Windows.Forms.DataGridView();
            //this.col_LineNo_B6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            //this.col_UsePos_B6 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            //this.col_StartX_B6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            //this.col_StartY_B6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            //this.col_EndX_B6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            //this.col_EndY_B6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            //this.col_DispenseZ_B6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            //this.col_Speed_B6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            //this.grpCraft_B6 = new System.Windows.Forms.GroupBox();
            //this.lblDefaultSpeed_B6 = new System.Windows.Forms.Label();
            //this.numDefaultSpeed_B6 = new System.Windows.Forms.NumericUpDown();
            //this.lblDefaultZ_B6 = new System.Windows.Forms.Label();
            //this.numDefaultZ_B6 = new System.Windows.Forms.NumericUpDown();
            //this.lblPosDev_B6 = new System.Windows.Forms.Label();
            //this.numPosDev_B6 = new System.Windows.Forms.NumericUpDown();
            //this.lblInPosWait_B6 = new System.Windows.Forms.Label();
            //this.numInPosWait_B6 = new System.Windows.Forms.NumericUpDown();
            //this.lblStepTimeout_B6 = new System.Windows.Forms.Label();
            //this.numStepTimeout_B6 = new System.Windows.Forms.NumericUpDown();
            //this.lblSafeZ_B6 = new System.Windows.Forms.Label();
            //this.numSafeZ_B6 = new System.Windows.Forms.NumericUpDown();
            //this.chkCheckTaught_B6 = new System.Windows.Forms.CheckBox();
            //this.grpRun_B6 = new System.Windows.Forms.GroupBox();
            //this.lblLineNo_B6 = new System.Windows.Forms.Label();
            //this.numLineNo_B6 = new System.Windows.Forms.NumericUpDown();
            //this.btnRunOne_B6 = new System.Windows.Forms.Button();
            //this.btnRunAll_B6 = new System.Windows.Forms.Button();
            //this.btnStop_B6 = new System.Windows.Forms.Button();
            //this.btnMoveStart_B6 = new System.Windows.Forms.Button();
            //this.btnTakeStart_B6 = new System.Windows.Forms.Button();
            //this.btnMoveZ_B6 = new System.Windows.Forms.Button();
            //this.btnTakeZ_B6 = new System.Windows.Forms.Button();
            //this.btnSave_B6 = new System.Windows.Forms.Button();
            //this.btnReload_B6 = new System.Windows.Forms.Button();
            //this.grpStat_B6 = new System.Windows.Forms.GroupBox();
            //this.lblInitedCap_B6 = new System.Windows.Forms.Label();
            //this.lblGroupInited_B6 = new System.Windows.Forms.Label();
            //this.lblActiveCap_B6 = new System.Windows.Forms.Label();
            //this.lblGroupActive_B6 = new System.Windows.Forms.Label();
            //this.lblDoneCap_B6 = new System.Windows.Forms.Label();
            //this.lblGroupDone_B6 = new System.Windows.Forms.Label();
            //this.lblWarnCap_B6 = new System.Windows.Forms.Label();
            //this.lblGroupWarn_B6 = new System.Windows.Forms.Label();
            //this.lblPosXCap_B6 = new System.Windows.Forms.Label();
            //this.lblPosX_B6 = new System.Windows.Forms.Label();
            //this.lblPosYCap_B6 = new System.Windows.Forms.Label();
            //this.lblPosY_B6 = new System.Windows.Forms.Label();
            //this.lblPosZCap_B6 = new System.Windows.Forms.Label();
            //this.lblPosZ_B6 = new System.Windows.Forms.Label();
            //this.lblOutGlueCap_B6 = new System.Windows.Forms.Label();
            //this.lblOutGlue_B6 = new System.Windows.Forms.Label();
            //this.lblStepCap_B6 = new System.Windows.Forms.Label();
            //this.lblStep_B6 = new System.Windows.Forms.Label();
            //this.lblProgressCap_B6 = new System.Windows.Forms.Label();
            //this.lblProgress_B6 = new System.Windows.Forms.Label();
            //this.lblResult_B6 = new System.Windows.Forms.Label();
            //this.lblMsg_B6 = new System.Windows.Forms.Label();
            //this.btnRefresh_B6 = new System.Windows.Forms.Button();
            //this.pnlAxis_B6 = new System.Windows.Forms.Panel();
            //this.lblAxisPlaceholder_B6 = new System.Windows.Forms.Label();
            this.tabPage_DispenseTest = new System.Windows.Forms.TabPage();
            this.lblTitle_T = new System.Windows.Forms.Label();
            this.lblHint_T = new System.Windows.Forms.Label();
            this.grpSel_T = new System.Windows.Forms.GroupBox();
            this.rdoA3_T = new System.Windows.Forms.RadioButton();
            this.rdoA6_T = new System.Windows.Forms.RadioButton();
            this.rdoB6_T = new System.Windows.Forms.RadioButton();
            this.grpGroup_T = new System.Windows.Forms.GroupBox();
            this.lblInitedCap_T = new System.Windows.Forms.Label();
            this.lblInited_T = new System.Windows.Forms.Label();
            this.lblActiveCap_T = new System.Windows.Forms.Label();
            this.lblActive_T = new System.Windows.Forms.Label();
            this.lblDoneCap_T = new System.Windows.Forms.Label();
            this.lblDone_T = new System.Windows.Forms.Label();
            this.lblWarnCap_T = new System.Windows.Forms.Label();
            this.lblWarn_T = new System.Windows.Forms.Label();
            this.lblBindCap_T = new System.Windows.Forms.Label();
            this.lblAxisBind_T = new System.Windows.Forms.Label();
            this.btnInit_T = new System.Windows.Forms.Button();
            this.btnDeInit_T = new System.Windows.Forms.Button();
            this.btnStopGroup_T = new System.Windows.Forms.Button();
            this.grpPos_T = new System.Windows.Forms.GroupBox();
            this.lblXCap_T = new System.Windows.Forms.Label();
            this.lblPosX_T = new System.Windows.Forms.Label();
            this.lblYCap_T = new System.Windows.Forms.Label();
            this.lblPosY_T = new System.Windows.Forms.Label();
            this.lblZCap_T = new System.Windows.Forms.Label();
            this.lblPosZ_T = new System.Windows.Forms.Label();
            this.lblOutCap_T = new System.Windows.Forms.Label();
            this.lblOut_T = new System.Windows.Forms.Label();
            this.grpMove_T = new System.Windows.Forms.GroupBox();
            this.lblMoveX_T = new System.Windows.Forms.Label();
            this.numX_T = new System.Windows.Forms.NumericUpDown();
            this.lblMoveY_T = new System.Windows.Forms.Label();
            this.numY_T = new System.Windows.Forms.NumericUpDown();
            this.lblMoveZ_T = new System.Windows.Forms.Label();
            this.numZ_T = new System.Windows.Forms.NumericUpDown();
            this.btnMovePoint_T = new System.Windows.Forms.Button();
            this.btnSafeZ_T = new System.Windows.Forms.Button();
            this.grpRun_T = new System.Windows.Forms.GroupBox();
            this.lblLineNo_T = new System.Windows.Forms.Label();
            this.numLineNo_T = new System.Windows.Forms.NumericUpDown();
            this.btnRunOne_T = new System.Windows.Forms.Button();
            this.btnStopRun_T = new System.Windows.Forms.Button();
            this.lblStep_T = new System.Windows.Forms.Label();
            this.grpLog_T = new System.Windows.Forms.GroupBox();
            this.txtLog_T = new System.Windows.Forms.TextBox();
            this.tabControl_Dispense.SuspendLayout();
            //this.tabPage_DispenseA3.SuspendLayout();
            //this.grpLine_A3.SuspendLayout();
            //((System.ComponentModel.ISupportInitialize)(this.dgv_A3)).BeginInit();
            //this.grpCraft_A3.SuspendLayout();
            //((System.ComponentModel.ISupportInitialize)(this.numDefaultSpeed_A3)).BeginInit();
            //((System.ComponentModel.ISupportInitialize)(this.numDefaultZ_A3)).BeginInit();
            //((System.ComponentModel.ISupportInitialize)(this.numPosDev_A3)).BeginInit();
            //((System.ComponentModel.ISupportInitialize)(this.numInPosWait_A3)).BeginInit();
            //((System.ComponentModel.ISupportInitialize)(this.numStepTimeout_A3)).BeginInit();
            //((System.ComponentModel.ISupportInitialize)(this.numSafeZ_A3)).BeginInit();
            //this.grpRun_A3.SuspendLayout();
            //((System.ComponentModel.ISupportInitialize)(this.numLineNo_A3)).BeginInit();
            //this.grpStat_A3.SuspendLayout();
            //this.pnlAxis_A3.SuspendLayout();
            //this.tabPage_DispenseA6.SuspendLayout();
            //this.grpLine_A6.SuspendLayout();
            //((System.ComponentModel.ISupportInitialize)(this.dgv_A6)).BeginInit();
            //this.grpCraft_A6.SuspendLayout();
            //((System.ComponentModel.ISupportInitialize)(this.numDefaultSpeed_A6)).BeginInit();
            //((System.ComponentModel.ISupportInitialize)(this.numDefaultZ_A6)).BeginInit();
            //((System.ComponentModel.ISupportInitialize)(this.numPosDev_A6)).BeginInit();
            //((System.ComponentModel.ISupportInitialize)(this.numInPosWait_A6)).BeginInit();
            //((System.ComponentModel.ISupportInitialize)(this.numStepTimeout_A6)).BeginInit();
            //((System.ComponentModel.ISupportInitialize)(this.numSafeZ_A6)).BeginInit();
            //this.grpRun_A6.SuspendLayout();
            //((System.ComponentModel.ISupportInitialize)(this.numLineNo_A6)).BeginInit();
            //this.grpStat_A6.SuspendLayout();
            //this.pnlAxis_A6.SuspendLayout();
            //this.tabPage_DispenseB6.SuspendLayout();
            //this.grpLine_B6.SuspendLayout();
            //((System.ComponentModel.ISupportInitialize)(this.dgv_B6)).BeginInit();
            //this.grpCraft_B6.SuspendLayout();
            //((System.ComponentModel.ISupportInitialize)(this.numDefaultSpeed_B6)).BeginInit();
            //((System.ComponentModel.ISupportInitialize)(this.numDefaultZ_B6)).BeginInit();
            //((System.ComponentModel.ISupportInitialize)(this.numPosDev_B6)).BeginInit();
            //((System.ComponentModel.ISupportInitialize)(this.numInPosWait_B6)).BeginInit();
            //((System.ComponentModel.ISupportInitialize)(this.numStepTimeout_B6)).BeginInit();
            //((System.ComponentModel.ISupportInitialize)(this.numSafeZ_B6)).BeginInit();
            //this.grpRun_B6.SuspendLayout();
            //((System.ComponentModel.ISupportInitialize)(this.numLineNo_B6)).BeginInit();
            //this.grpStat_B6.SuspendLayout();
            //this.pnlAxis_B6.SuspendLayout();
            this.tabPage_DispenseTest.SuspendLayout();
            this.grpSel_T.SuspendLayout();
            this.grpGroup_T.SuspendLayout();
            this.grpPos_T.SuspendLayout();
            this.grpMove_T.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numX_T)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numY_T)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numZ_T)).BeginInit();
            this.grpRun_T.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLineNo_T)).BeginInit();
            this.grpLog_T.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl_Dispense
            // 
            //this.tabControl_Dispense.Controls.Add(this.tabPage_DispenseA3);
            //this.tabControl_Dispense.Controls.Add(this.tabPage_DispenseA6);
            //this.tabControl_Dispense.Controls.Add(this.tabPage_DispenseB6);
            this.tabControl_Dispense.Controls.Add(this.tabPage_DispenseTest);
            this.tabControl_Dispense.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl_Dispense.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.tabControl_Dispense.Location = new System.Drawing.Point(0, 0);
            this.tabControl_Dispense.Name = "tabControl_Dispense";
            this.tabControl_Dispense.Padding = new System.Drawing.Point(14, 5);
            this.tabControl_Dispense.SelectedIndex = 0;
            this.tabControl_Dispense.Size = new System.Drawing.Size(1320, 760);
            this.tabControl_Dispense.TabIndex = 0;
            // 
            // tabPage_DispenseA3
            // 
            //this.tabPage_DispenseA3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(237)))), ((int)(((byte)(254)))));
            //this.tabPage_DispenseA3.Controls.Add(this.lblTitle_A3);
            //this.tabPage_DispenseA3.Controls.Add(this.lblHint_A3);
            //this.tabPage_DispenseA3.Controls.Add(this.grpLine_A3);
            //this.tabPage_DispenseA3.Controls.Add(this.grpCraft_A3);
            //this.tabPage_DispenseA3.Controls.Add(this.grpRun_A3);
            //this.tabPage_DispenseA3.Controls.Add(this.grpStat_A3);
            //this.tabPage_DispenseA3.Controls.Add(this.pnlAxis_A3);
            //this.tabPage_DispenseA3.Location = new System.Drawing.Point(4, 33);
            //this.tabPage_DispenseA3.Name = "tabPage_DispenseA3";
            //this.tabPage_DispenseA3.Size = new System.Drawing.Size(1312, 723);
            //this.tabPage_DispenseA3.TabIndex = 0;
            //this.tabPage_DispenseA3.Text = "A3 左下层涂脂";
            // 
            // lblTitle_A3
            // 
            //this.lblTitle_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblTitle_A3.Font = new System.Drawing.Font("微软雅黑", 11.5F, System.Drawing.FontStyle.Bold);
            //this.lblTitle_A3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblTitle_A3.Location = new System.Drawing.Point(12, 8);
            //this.lblTitle_A3.Name = "lblTitle_A3";
            //this.lblTitle_A3.Size = new System.Drawing.Size(930, 26);
            //this.lblTitle_A3.TabIndex = 0;
            //this.lblTitle_A3.Text = "A3 左下层涂脂 —— 点胶参数";
            //this.lblTitle_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHint_A3
            // 
            //this.lblHint_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblHint_A3.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            //this.lblHint_A3.ForeColor = System.Drawing.Color.DimGray;
            //this.lblHint_A3.Location = new System.Drawing.Point(12, 36);
            //this.lblHint_A3.Name = "lblHint_A3";
            //this.lblHint_A3.Size = new System.Drawing.Size(930, 20);
            //this.lblHint_A3.TabIndex = 1;
            //this.lblHint_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpLine_A3
            // 
            //this.grpLine_A3.BackColor = System.Drawing.Color.Transparent;
            //this.grpLine_A3.Controls.Add(this.dgv_A3);
            //this.grpLine_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.grpLine_A3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.grpLine_A3.Location = new System.Drawing.Point(12, 62);
            //this.grpLine_A3.Name = "grpLine_A3";
            //this.grpLine_A3.Padding = new System.Windows.Forms.Padding(8);
            //this.grpLine_A3.Size = new System.Drawing.Size(930, 300);
            //this.grpLine_A3.TabIndex = 2;
            //this.grpLine_A3.TabStop = false;
            //this.grpLine_A3.Text = "点胶线参数（行 = 线号，勾选【启用】的线才会被点胶）";
            // 
            // dgv_A3
            // 
            //this.dgv_A3.AllowUserToAddRows = false;
            //this.dgv_A3.AllowUserToDeleteRows = false;
            //this.dgv_A3.AllowUserToResizeRows = false;
            //this.dgv_A3.BackgroundColor = System.Drawing.Color.White;
            //this.dgv_A3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            //this.dgv_A3.ColumnHeadersHeight = 30;
            //this.dgv_A3.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            //this.col_LineNo_A3,
            //this.col_UsePos_A3,
            //this.col_StartX_A3,
            //this.col_StartY_A3,
            //this.col_EndX_A3,
            //this.col_EndY_A3,
            //this.col_DispenseZ_A3,
            //this.col_Speed_A3});
            //this.dgv_A3.Dock = System.Windows.Forms.DockStyle.Fill;
            //this.dgv_A3.Location = new System.Drawing.Point(8, 28);
            //this.dgv_A3.MultiSelect = false;
            //this.dgv_A3.Name = "dgv_A3";
            //this.dgv_A3.RowHeadersVisible = false;
            //this.dgv_A3.RowHeadersWidth = 51;
            //this.dgv_A3.RowTemplate.Height = 23;
            //this.dgv_A3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            //this.dgv_A3.Size = new System.Drawing.Size(914, 264);
            //this.dgv_A3.TabIndex = 0;
            //this.dgv_A3.SelectionChanged += new System.EventHandler(this.dgv_SelectionChanged);
            // 
            // col_LineNo_A3
            // 
            //this.col_LineNo_A3.HeaderText = "线号";
            //this.col_LineNo_A3.MinimumWidth = 6;
            //this.col_LineNo_A3.Name = "col_LineNo_A3";
            //this.col_LineNo_A3.ReadOnly = true;
            //this.col_LineNo_A3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //this.col_LineNo_A3.Width = 55;
            // 
            // col_UsePos_A3
            // 
            //this.col_UsePos_A3.HeaderText = "启用";
            //this.col_UsePos_A3.MinimumWidth = 6;
            //this.col_UsePos_A3.Name = "col_UsePos_A3";
            //this.col_UsePos_A3.Width = 55;
            // 
            // col_StartX_A3
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            //this.col_StartX_A3.DefaultCellStyle = dataGridViewCellStyle1;
            //this.col_StartX_A3.HeaderText = "起点X";
            //this.col_StartX_A3.MinimumWidth = 6;
            //this.col_StartX_A3.Name = "col_StartX_A3";
            //this.col_StartX_A3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //this.col_StartX_A3.Width = 95;
            // 
            // col_StartY_A3
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            //this.col_StartY_A3.DefaultCellStyle = dataGridViewCellStyle2;
            //this.col_StartY_A3.HeaderText = "起点Y";
            //this.col_StartY_A3.MinimumWidth = 6;
            //this.col_StartY_A3.Name = "col_StartY_A3";
            //this.col_StartY_A3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //this.col_StartY_A3.Width = 95;
            // 
            // col_EndX_A3
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            //this.col_EndX_A3.DefaultCellStyle = dataGridViewCellStyle3;
            //this.col_EndX_A3.HeaderText = "终点X";
            //this.col_EndX_A3.MinimumWidth = 6;
            //this.col_EndX_A3.Name = "col_EndX_A3";
            //this.col_EndX_A3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //this.col_EndX_A3.Width = 95;
            // 
            // col_EndY_A3
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            //this.col_EndY_A3.DefaultCellStyle = dataGridViewCellStyle4;
            //this.col_EndY_A3.HeaderText = "终点Y";
            //this.col_EndY_A3.MinimumWidth = 6;
            //this.col_EndY_A3.Name = "col_EndY_A3";
            //this.col_EndY_A3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //this.col_EndY_A3.Width = 95;
            // 
            // col_DispenseZ_A3
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            //this.col_DispenseZ_A3.DefaultCellStyle = dataGridViewCellStyle5;
            //this.col_DispenseZ_A3.HeaderText = "点胶Z";
            //this.col_DispenseZ_A3.MinimumWidth = 6;
            //this.col_DispenseZ_A3.Name = "col_DispenseZ_A3";
            //this.col_DispenseZ_A3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //this.col_DispenseZ_A3.Width = 95;
            // 
            // col_Speed_A3
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            //this.col_Speed_A3.DefaultCellStyle = dataGridViewCellStyle6;
            //this.col_Speed_A3.HeaderText = "点胶速度";
            //this.col_Speed_A3.MinimumWidth = 6;
            //this.col_Speed_A3.Name = "col_Speed_A3";
            //this.col_Speed_A3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //this.col_Speed_A3.Width = 95;
            // 
            // grpCraft_A3
            // 
            //this.grpCraft_A3.BackColor = System.Drawing.Color.Transparent;
            //this.grpCraft_A3.Controls.Add(this.lblDefaultSpeed_A3);
            //this.grpCraft_A3.Controls.Add(this.numDefaultSpeed_A3);
            //this.grpCraft_A3.Controls.Add(this.lblDefaultZ_A3);
            //this.grpCraft_A3.Controls.Add(this.numDefaultZ_A3);
            //this.grpCraft_A3.Controls.Add(this.lblPosDev_A3);
            //this.grpCraft_A3.Controls.Add(this.numPosDev_A3);
            //this.grpCraft_A3.Controls.Add(this.lblInPosWait_A3);
            //this.grpCraft_A3.Controls.Add(this.numInPosWait_A3);
            //this.grpCraft_A3.Controls.Add(this.lblStepTimeout_A3);
            //this.grpCraft_A3.Controls.Add(this.numStepTimeout_A3);
            //this.grpCraft_A3.Controls.Add(this.lblSafeZ_A3);
            //this.grpCraft_A3.Controls.Add(this.numSafeZ_A3);
            //this.grpCraft_A3.Controls.Add(this.chkCheckTaught_A3);
            //this.grpCraft_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.grpCraft_A3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.grpCraft_A3.Location = new System.Drawing.Point(12, 372);
            //this.grpCraft_A3.Name = "grpCraft_A3";
            //this.grpCraft_A3.Size = new System.Drawing.Size(460, 210);
            //this.grpCraft_A3.TabIndex = 3;
            //this.grpCraft_A3.TabStop = false;
            //this.grpCraft_A3.Text = "工艺参数（机器固定参数，存 DispensePara.ini）";
            // 
            // lblDefaultSpeed_A3
            // 
            //this.lblDefaultSpeed_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblDefaultSpeed_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblDefaultSpeed_A3.ForeColor = System.Drawing.Color.Black;
            //this.lblDefaultSpeed_A3.Location = new System.Drawing.Point(12, 24);
            //this.lblDefaultSpeed_A3.Name = "lblDefaultSpeed_A3";
            //this.lblDefaultSpeed_A3.Size = new System.Drawing.Size(200, 24);
            //this.lblDefaultSpeed_A3.TabIndex = 0;
            //this.lblDefaultSpeed_A3.Text = "默认点胶速度";
            //this.lblDefaultSpeed_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numDefaultSpeed_A3
            // 
            //this.numDefaultSpeed_A3.DecimalPlaces = 2;
            //this.numDefaultSpeed_A3.Increment = new decimal(new int[] {
            //1,
            //0,
            //0,
            //65536});
            //this.numDefaultSpeed_A3.Location = new System.Drawing.Point(212, 24);
            //this.numDefaultSpeed_A3.Maximum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //0});
            //this.numDefaultSpeed_A3.Minimum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //-2147483648});
            //this.numDefaultSpeed_A3.Name = "numDefaultSpeed_A3";
            //this.numDefaultSpeed_A3.Size = new System.Drawing.Size(90, 27);
            //this.numDefaultSpeed_A3.TabIndex = 1;
            //this.numDefaultSpeed_A3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblDefaultZ_A3
            // 
            //this.lblDefaultZ_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblDefaultZ_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblDefaultZ_A3.ForeColor = System.Drawing.Color.Black;
            //this.lblDefaultZ_A3.Location = new System.Drawing.Point(12, 50);
            //this.lblDefaultZ_A3.Name = "lblDefaultZ_A3";
            //this.lblDefaultZ_A3.Size = new System.Drawing.Size(200, 24);
            //this.lblDefaultZ_A3.TabIndex = 2;
            //this.lblDefaultZ_A3.Text = "默认点胶Z（线里填0时用）";
            //this.lblDefaultZ_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numDefaultZ_A3
            // 
            //this.numDefaultZ_A3.DecimalPlaces = 3;
            //this.numDefaultZ_A3.Increment = new decimal(new int[] {
            //1,
            //0,
            //0,
            //65536});
            //this.numDefaultZ_A3.Location = new System.Drawing.Point(212, 50);
            //this.numDefaultZ_A3.Maximum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //0});
            //this.numDefaultZ_A3.Minimum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //-2147483648});
            //this.numDefaultZ_A3.Name = "numDefaultZ_A3";
            //this.numDefaultZ_A3.Size = new System.Drawing.Size(90, 27);
            //this.numDefaultZ_A3.TabIndex = 3;
            //this.numDefaultZ_A3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblPosDev_A3
            // 
            //this.lblPosDev_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblPosDev_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblPosDev_A3.ForeColor = System.Drawing.Color.Black;
            //this.lblPosDev_A3.Location = new System.Drawing.Point(12, 76);
            //this.lblPosDev_A3.Name = "lblPosDev_A3";
            //this.lblPosDev_A3.Size = new System.Drawing.Size(200, 24);
            //this.lblPosDev_A3.TabIndex = 4;
            //this.lblPosDev_A3.Text = "到位允许偏差(mm)";
            //this.lblPosDev_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numPosDev_A3
            // 
            //this.numPosDev_A3.DecimalPlaces = 3;
            //this.numPosDev_A3.Increment = new decimal(new int[] {
            //1,
            //0,
            //0,
            //65536});
            //this.numPosDev_A3.Location = new System.Drawing.Point(212, 76);
            //this.numPosDev_A3.Maximum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //0});
            //this.numPosDev_A3.Minimum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //-2147483648});
            //this.numPosDev_A3.Name = "numPosDev_A3";
            //this.numPosDev_A3.Size = new System.Drawing.Size(90, 27);
            //this.numPosDev_A3.TabIndex = 5;
            //this.numPosDev_A3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblInPosWait_A3
            // 
            //this.lblInPosWait_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblInPosWait_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblInPosWait_A3.ForeColor = System.Drawing.Color.Black;
            //this.lblInPosWait_A3.Location = new System.Drawing.Point(12, 102);
            //this.lblInPosWait_A3.Name = "lblInPosWait_A3";
            //this.lblInPosWait_A3.Size = new System.Drawing.Size(200, 24);
            //this.lblInPosWait_A3.TabIndex = 6;
            //this.lblInPosWait_A3.Text = "到位等待(s)";
            //this.lblInPosWait_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numInPosWait_A3
            // 
            //this.numInPosWait_A3.DecimalPlaces = 3;
            //this.numInPosWait_A3.Increment = new decimal(new int[] {
            //1,
            //0,
            //0,
            //65536});
            //this.numInPosWait_A3.Location = new System.Drawing.Point(212, 102);
            //this.numInPosWait_A3.Maximum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //0});
            //this.numInPosWait_A3.Minimum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //-2147483648});
            //this.numInPosWait_A3.Name = "numInPosWait_A3";
            //this.numInPosWait_A3.Size = new System.Drawing.Size(90, 27);
            //this.numInPosWait_A3.TabIndex = 7;
            //this.numInPosWait_A3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblStepTimeout_A3
            // 
            //this.lblStepTimeout_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblStepTimeout_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblStepTimeout_A3.ForeColor = System.Drawing.Color.Black;
            //this.lblStepTimeout_A3.Location = new System.Drawing.Point(12, 128);
            //this.lblStepTimeout_A3.Name = "lblStepTimeout_A3";
            //this.lblStepTimeout_A3.Size = new System.Drawing.Size(200, 24);
            //this.lblStepTimeout_A3.TabIndex = 8;
            //this.lblStepTimeout_A3.Text = "单步超时(s)";
            //this.lblStepTimeout_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numStepTimeout_A3
            // 
            //this.numStepTimeout_A3.DecimalPlaces = 2;
            //this.numStepTimeout_A3.Increment = new decimal(new int[] {
            //1,
            //0,
            //0,
            //65536});
            //this.numStepTimeout_A3.Location = new System.Drawing.Point(212, 128);
            //this.numStepTimeout_A3.Maximum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //0});
            //this.numStepTimeout_A3.Minimum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //-2147483648});
            //this.numStepTimeout_A3.Name = "numStepTimeout_A3";
            //this.numStepTimeout_A3.Size = new System.Drawing.Size(90, 27);
            //this.numStepTimeout_A3.TabIndex = 9;
            //this.numStepTimeout_A3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblSafeZ_A3
            // 
            //this.lblSafeZ_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblSafeZ_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblSafeZ_A3.ForeColor = System.Drawing.Color.Black;
            //this.lblSafeZ_A3.Location = new System.Drawing.Point(12, 154);
            //this.lblSafeZ_A3.Name = "lblSafeZ_A3";
            //this.lblSafeZ_A3.Size = new System.Drawing.Size(200, 24);
            //this.lblSafeZ_A3.TabIndex = 10;
            //this.lblSafeZ_A3.Text = "安全高度Z（工位 WaitZ）";
            //this.lblSafeZ_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numSafeZ_A3
            // 
            //this.numSafeZ_A3.DecimalPlaces = 3;
            //this.numSafeZ_A3.Increment = new decimal(new int[] {
            //1,
            //0,
            //0,
            //65536});
            //this.numSafeZ_A3.Location = new System.Drawing.Point(212, 154);
            //this.numSafeZ_A3.Maximum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //0});
            //this.numSafeZ_A3.Minimum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //-2147483648});
            //this.numSafeZ_A3.Name = "numSafeZ_A3";
            //this.numSafeZ_A3.Size = new System.Drawing.Size(90, 27);
            //this.numSafeZ_A3.TabIndex = 11;
            //this.numSafeZ_A3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // chkCheckTaught_A3
            // 
            //this.chkCheckTaught_A3.BackColor = System.Drawing.Color.Transparent;
            //this.chkCheckTaught_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.chkCheckTaught_A3.Location = new System.Drawing.Point(12, 180);
            //this.chkCheckTaught_A3.Name = "chkCheckTaught_A3";
            //this.chkCheckTaught_A3.Size = new System.Drawing.Size(420, 24);
            //this.chkCheckTaught_A3.TabIndex = 12;
            //this.chkCheckTaught_A3.Text = "未示教保护（起点/终点全 0 时拒绝动作）";
            //this.chkCheckTaught_A3.UseVisualStyleBackColor = false;
            // 
            // grpRun_A3
            // 
            //this.grpRun_A3.BackColor = System.Drawing.Color.Transparent;
            //this.grpRun_A3.Controls.Add(this.lblLineNo_A3);
            //this.grpRun_A3.Controls.Add(this.numLineNo_A3);
            //this.grpRun_A3.Controls.Add(this.btnRunOne_A3);
            //this.grpRun_A3.Controls.Add(this.btnRunAll_A3);
            //this.grpRun_A3.Controls.Add(this.btnStop_A3);
            //this.grpRun_A3.Controls.Add(this.btnMoveStart_A3);
            //this.grpRun_A3.Controls.Add(this.btnTakeStart_A3);
            //this.grpRun_A3.Controls.Add(this.btnMoveZ_A3);
            //this.grpRun_A3.Controls.Add(this.btnTakeZ_A3);
            //this.grpRun_A3.Controls.Add(this.btnSave_A3);
            //this.grpRun_A3.Controls.Add(this.btnReload_A3);
            //this.grpRun_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.grpRun_A3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.grpRun_A3.Location = new System.Drawing.Point(12, 590);
            //this.grpRun_A3.Name = "grpRun_A3";
            //this.grpRun_A3.Size = new System.Drawing.Size(460, 98);
            //this.grpRun_A3.TabIndex = 4;
            //this.grpRun_A3.TabStop = false;
            //this.grpRun_A3.Text = "手动点胶 / 示教";
            // 
            // lblLineNo_A3
            // 
            //this.lblLineNo_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblLineNo_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblLineNo_A3.ForeColor = System.Drawing.Color.Black;
            //this.lblLineNo_A3.Location = new System.Drawing.Point(12, 22);
            //this.lblLineNo_A3.Name = "lblLineNo_A3";
            //this.lblLineNo_A3.Size = new System.Drawing.Size(46, 22);
            //this.lblLineNo_A3.TabIndex = 0;
            //this.lblLineNo_A3.Text = "线号";
            //this.lblLineNo_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numLineNo_A3
            // 
            //this.numLineNo_A3.Location = new System.Drawing.Point(56, 20);
            //this.numLineNo_A3.Maximum = new decimal(new int[] {
            //10,
            //0,
            //0,
            //0});
            //this.numLineNo_A3.Minimum = new decimal(new int[] {
            //1,
            //0,
            //0,
            //0});
            //this.numLineNo_A3.Name = "numLineNo_A3";
            //this.numLineNo_A3.Size = new System.Drawing.Size(58, 27);
            //this.numLineNo_A3.TabIndex = 1;
            //this.numLineNo_A3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //this.numLineNo_A3.Value = new decimal(new int[] {
            //1,
            //0,
            //0,
            //0});
            // 
            // btnRunOne_A3
            // 
            //this.btnRunOne_A3.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnRunOne_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnRunOne_A3.Location = new System.Drawing.Point(122, 18);
            //this.btnRunOne_A3.Name = "btnRunOne_A3";
            //this.btnRunOne_A3.Size = new System.Drawing.Size(84, 30);
            //this.btnRunOne_A3.TabIndex = 2;
            //this.btnRunOne_A3.Text = "单线点胶";
            //this.btnRunOne_A3.Click += new System.EventHandler(this.btn_RunOne_Click);
            // 
            // btnRunAll_A3
            // 
            //this.btnRunAll_A3.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnRunAll_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnRunAll_A3.Location = new System.Drawing.Point(212, 18);
            //this.btnRunAll_A3.Name = "btnRunAll_A3";
            //this.btnRunAll_A3.Size = new System.Drawing.Size(84, 30);
            //this.btnRunAll_A3.TabIndex = 3;
            //this.btnRunAll_A3.Text = "全部点胶";
            //this.btnRunAll_A3.Click += new System.EventHandler(this.btn_RunAll_Click);
            // 
            // btnStop_A3
            // 
            //this.btnStop_A3.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnStop_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnStop_A3.Location = new System.Drawing.Point(302, 18);
            //this.btnStop_A3.Name = "btnStop_A3";
            //this.btnStop_A3.Size = new System.Drawing.Size(66, 30);
            //this.btnStop_A3.TabIndex = 4;
            //this.btnStop_A3.Text = "停止";
            //this.btnStop_A3.Click += new System.EventHandler(this.btn_Stop_Click);
            // 
            // btnMoveStart_A3
            // 
            //this.btnMoveStart_A3.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnMoveStart_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnMoveStart_A3.Location = new System.Drawing.Point(12, 56);
            //this.btnMoveStart_A3.Name = "btnMoveStart_A3";
            //this.btnMoveStart_A3.Size = new System.Drawing.Size(84, 28);
            //this.btnMoveStart_A3.TabIndex = 5;
            //this.btnMoveStart_A3.Text = "移到起点";
            //this.btnMoveStart_A3.Click += new System.EventHandler(this.btn_MoveStart_Click);
            // 
            // btnTakeStart_A3
            // 
            //this.btnTakeStart_A3.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnTakeStart_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnTakeStart_A3.Location = new System.Drawing.Point(102, 56);
            //this.btnTakeStart_A3.Name = "btnTakeStart_A3";
            //this.btnTakeStart_A3.Size = new System.Drawing.Size(100, 28);
            //this.btnTakeStart_A3.TabIndex = 6;
            //this.btnTakeStart_A3.Text = "取当前→起点";
            //this.btnTakeStart_A3.Click += new System.EventHandler(this.btn_TakeStart_Click);
            // 
            // btnMoveZ_A3
            // 
            //this.btnMoveZ_A3.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnMoveZ_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnMoveZ_A3.Location = new System.Drawing.Point(208, 56);
            //this.btnMoveZ_A3.Name = "btnMoveZ_A3";
            //this.btnMoveZ_A3.Size = new System.Drawing.Size(88, 28);
            //this.btnMoveZ_A3.TabIndex = 7;
            //this.btnMoveZ_A3.Text = "Z到点胶位";
            //this.btnMoveZ_A3.Click += new System.EventHandler(this.btn_MoveZ_Click);
            // 
            // btnTakeZ_A3
            // 
            //this.btnTakeZ_A3.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnTakeZ_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnTakeZ_A3.Location = new System.Drawing.Point(302, 56);
            //this.btnTakeZ_A3.Name = "btnTakeZ_A3";
            //this.btnTakeZ_A3.Size = new System.Drawing.Size(104, 28);
            //this.btnTakeZ_A3.TabIndex = 8;
            //this.btnTakeZ_A3.Text = "取当前→点胶Z";
            //this.btnTakeZ_A3.Click += new System.EventHandler(this.btn_TakeZ_Click);
            // 
            // btnSave_A3
            // 
            //this.btnSave_A3.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnSave_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnSave_A3.Location = new System.Drawing.Point(412, 18);
            //this.btnSave_A3.Name = "btnSave_A3";
            //this.btnSave_A3.Size = new System.Drawing.Size(56, 30);
            //this.btnSave_A3.TabIndex = 9;
            //this.btnSave_A3.Text = "保存";
            //this.btnSave_A3.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // btnReload_A3
            // 
            //this.btnReload_A3.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnReload_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnReload_A3.Location = new System.Drawing.Point(412, 56);
            //this.btnReload_A3.Name = "btnReload_A3";
            //this.btnReload_A3.Size = new System.Drawing.Size(56, 28);
            //this.btnReload_A3.TabIndex = 10;
            //this.btnReload_A3.Text = "重载";
            //this.btnReload_A3.Click += new System.EventHandler(this.btn_Reload_Click);
            // 
            // grpStat_A3
            // 
            //this.grpStat_A3.BackColor = System.Drawing.Color.Transparent;
            //this.grpStat_A3.Controls.Add(this.lblInitedCap_A3);
            //this.grpStat_A3.Controls.Add(this.lblGroupInited_A3);
            //this.grpStat_A3.Controls.Add(this.lblActiveCap_A3);
            //this.grpStat_A3.Controls.Add(this.lblGroupActive_A3);
            //this.grpStat_A3.Controls.Add(this.lblDoneCap_A3);
            //this.grpStat_A3.Controls.Add(this.lblGroupDone_A3);
            //this.grpStat_A3.Controls.Add(this.lblWarnCap_A3);
            //this.grpStat_A3.Controls.Add(this.lblGroupWarn_A3);
            //this.grpStat_A3.Controls.Add(this.lblPosXCap_A3);
            //this.grpStat_A3.Controls.Add(this.lblPosX_A3);
            //this.grpStat_A3.Controls.Add(this.lblPosYCap_A3);
            //this.grpStat_A3.Controls.Add(this.lblPosY_A3);
            //this.grpStat_A3.Controls.Add(this.lblPosZCap_A3);
            //this.grpStat_A3.Controls.Add(this.lblPosZ_A3);
            //this.grpStat_A3.Controls.Add(this.lblOutGlueCap_A3);
            //this.grpStat_A3.Controls.Add(this.lblOutGlue_A3);
            //this.grpStat_A3.Controls.Add(this.lblStepCap_A3);
            //this.grpStat_A3.Controls.Add(this.lblStep_A3);
            //this.grpStat_A3.Controls.Add(this.lblProgressCap_A3);
            //this.grpStat_A3.Controls.Add(this.lblProgress_A3);
            //this.grpStat_A3.Controls.Add(this.lblResult_A3);
            //this.grpStat_A3.Controls.Add(this.lblMsg_A3);
            //this.grpStat_A3.Controls.Add(this.btnRefresh_A3);
            //this.grpStat_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.grpStat_A3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.grpStat_A3.Location = new System.Drawing.Point(480, 372);
            //this.grpStat_A3.Name = "grpStat_A3";
            //this.grpStat_A3.Size = new System.Drawing.Size(462, 316);
            //this.grpStat_A3.TabIndex = 5;
            //this.grpStat_A3.TabStop = false;
            //this.grpStat_A3.Text = "状态";
            // 
            // lblInitedCap_A3
            // 
            //this.lblInitedCap_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblInitedCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblInitedCap_A3.ForeColor = System.Drawing.Color.Black;
            //this.lblInitedCap_A3.Location = new System.Drawing.Point(12, 24);
            //this.lblInitedCap_A3.Name = "lblInitedCap_A3";
            //this.lblInitedCap_A3.Size = new System.Drawing.Size(120, 22);
            //this.lblInitedCap_A3.TabIndex = 0;
            //this.lblInitedCap_A3.Text = "坐标系 Inited";
            //this.lblInitedCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGroupInited_A3
            // 
            //this.lblGroupInited_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblGroupInited_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblGroupInited_A3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblGroupInited_A3.Location = new System.Drawing.Point(134, 24);
            //this.lblGroupInited_A3.Name = "lblGroupInited_A3";
            //this.lblGroupInited_A3.Size = new System.Drawing.Size(230, 22);
            //this.lblGroupInited_A3.TabIndex = 1;
            //this.lblGroupInited_A3.Text = "—";
            //this.lblGroupInited_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblActiveCap_A3
            // 
            //this.lblActiveCap_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblActiveCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblActiveCap_A3.ForeColor = System.Drawing.Color.Black;
            //this.lblActiveCap_A3.Location = new System.Drawing.Point(12, 50);
            //this.lblActiveCap_A3.Name = "lblActiveCap_A3";
            //this.lblActiveCap_A3.Size = new System.Drawing.Size(120, 22);
            //this.lblActiveCap_A3.TabIndex = 2;
            //this.lblActiveCap_A3.Text = "坐标系 Active";
            //this.lblActiveCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGroupActive_A3
            // 
            //this.lblGroupActive_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblGroupActive_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblGroupActive_A3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblGroupActive_A3.Location = new System.Drawing.Point(134, 50);
            //this.lblGroupActive_A3.Name = "lblGroupActive_A3";
            //this.lblGroupActive_A3.Size = new System.Drawing.Size(230, 22);
            //this.lblGroupActive_A3.TabIndex = 3;
            //this.lblGroupActive_A3.Text = "—";
            //this.lblGroupActive_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDoneCap_A3
            // 
            //this.lblDoneCap_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblDoneCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblDoneCap_A3.ForeColor = System.Drawing.Color.Black;
            //this.lblDoneCap_A3.Location = new System.Drawing.Point(12, 76);
            //this.lblDoneCap_A3.Name = "lblDoneCap_A3";
            //this.lblDoneCap_A3.Size = new System.Drawing.Size(120, 22);
            //this.lblDoneCap_A3.TabIndex = 4;
            //this.lblDoneCap_A3.Text = "坐标系 Done";
            //this.lblDoneCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGroupDone_A3
            // 
            //this.lblGroupDone_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblGroupDone_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblGroupDone_A3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblGroupDone_A3.Location = new System.Drawing.Point(134, 76);
            //this.lblGroupDone_A3.Name = "lblGroupDone_A3";
            //this.lblGroupDone_A3.Size = new System.Drawing.Size(230, 22);
            //this.lblGroupDone_A3.TabIndex = 5;
            //this.lblGroupDone_A3.Text = "—";
            //this.lblGroupDone_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblWarnCap_A3
            // 
            //this.lblWarnCap_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblWarnCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblWarnCap_A3.ForeColor = System.Drawing.Color.Black;
            //this.lblWarnCap_A3.Location = new System.Drawing.Point(12, 102);
            //this.lblWarnCap_A3.Name = "lblWarnCap_A3";
            //this.lblWarnCap_A3.Size = new System.Drawing.Size(120, 22);
            //this.lblWarnCap_A3.TabIndex = 6;
            //this.lblWarnCap_A3.Text = "坐标系 Warning";
            //this.lblWarnCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGroupWarn_A3
            // 
            //this.lblGroupWarn_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblGroupWarn_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblGroupWarn_A3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblGroupWarn_A3.Location = new System.Drawing.Point(134, 102);
            //this.lblGroupWarn_A3.Name = "lblGroupWarn_A3";
            //this.lblGroupWarn_A3.Size = new System.Drawing.Size(230, 22);
            //this.lblGroupWarn_A3.TabIndex = 7;
            //this.lblGroupWarn_A3.Text = "—";
            //this.lblGroupWarn_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPosXCap_A3
            // 
            //this.lblPosXCap_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblPosXCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblPosXCap_A3.ForeColor = System.Drawing.Color.Black;
            //this.lblPosXCap_A3.Location = new System.Drawing.Point(12, 134);
            //this.lblPosXCap_A3.Name = "lblPosXCap_A3";
            //this.lblPosXCap_A3.Size = new System.Drawing.Size(120, 22);
            //this.lblPosXCap_A3.TabIndex = 8;
            //this.lblPosXCap_A3.Text = "X 轴位置";
            //this.lblPosXCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPosX_A3
            // 
            //this.lblPosX_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblPosX_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblPosX_A3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblPosX_A3.Location = new System.Drawing.Point(134, 134);
            //this.lblPosX_A3.Name = "lblPosX_A3";
            //this.lblPosX_A3.Size = new System.Drawing.Size(230, 22);
            //this.lblPosX_A3.TabIndex = 9;
            //this.lblPosX_A3.Text = "—";
            //this.lblPosX_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPosYCap_A3
            // 
            //this.lblPosYCap_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblPosYCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblPosYCap_A3.ForeColor = System.Drawing.Color.Black;
            //this.lblPosYCap_A3.Location = new System.Drawing.Point(12, 160);
            //this.lblPosYCap_A3.Name = "lblPosYCap_A3";
            //this.lblPosYCap_A3.Size = new System.Drawing.Size(120, 22);
            //this.lblPosYCap_A3.TabIndex = 10;
            //this.lblPosYCap_A3.Text = "Y 轴位置";
            //this.lblPosYCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPosY_A3
            // 
            //this.lblPosY_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblPosY_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblPosY_A3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblPosY_A3.Location = new System.Drawing.Point(134, 160);
            //this.lblPosY_A3.Name = "lblPosY_A3";
            //this.lblPosY_A3.Size = new System.Drawing.Size(230, 22);
            //this.lblPosY_A3.TabIndex = 11;
            //this.lblPosY_A3.Text = "—";
            //this.lblPosY_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPosZCap_A3
            // 
            //this.lblPosZCap_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblPosZCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblPosZCap_A3.ForeColor = System.Drawing.Color.Black;
            //this.lblPosZCap_A3.Location = new System.Drawing.Point(12, 186);
            //this.lblPosZCap_A3.Name = "lblPosZCap_A3";
            //this.lblPosZCap_A3.Size = new System.Drawing.Size(120, 22);
            //this.lblPosZCap_A3.TabIndex = 12;
            //this.lblPosZCap_A3.Text = "Z 轴位置";
            //this.lblPosZCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPosZ_A3
            // 
            //this.lblPosZ_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblPosZ_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblPosZ_A3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblPosZ_A3.Location = new System.Drawing.Point(134, 186);
            //this.lblPosZ_A3.Name = "lblPosZ_A3";
            //this.lblPosZ_A3.Size = new System.Drawing.Size(230, 22);
            //this.lblPosZ_A3.TabIndex = 13;
            //this.lblPosZ_A3.Text = "—";
            //this.lblPosZ_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblOutGlueCap_A3
            // 
            //this.lblOutGlueCap_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblOutGlueCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblOutGlueCap_A3.ForeColor = System.Drawing.Color.Black;
            //this.lblOutGlueCap_A3.Location = new System.Drawing.Point(12, 212);
            //this.lblOutGlueCap_A3.Name = "lblOutGlueCap_A3";
            //this.lblOutGlueCap_A3.Size = new System.Drawing.Size(120, 22);
            //this.lblOutGlueCap_A3.TabIndex = 14;
            //this.lblOutGlueCap_A3.Text = "出胶输出";
            //this.lblOutGlueCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblOutGlue_A3
            // 
            //this.lblOutGlue_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblOutGlue_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblOutGlue_A3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblOutGlue_A3.Location = new System.Drawing.Point(134, 212);
            //this.lblOutGlue_A3.Name = "lblOutGlue_A3";
            //this.lblOutGlue_A3.Size = new System.Drawing.Size(230, 22);
            //this.lblOutGlue_A3.TabIndex = 15;
            //this.lblOutGlue_A3.Text = "—";
            //this.lblOutGlue_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStepCap_A3
            // 
            //this.lblStepCap_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblStepCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblStepCap_A3.ForeColor = System.Drawing.Color.Black;
            //this.lblStepCap_A3.Location = new System.Drawing.Point(12, 244);
            //this.lblStepCap_A3.Name = "lblStepCap_A3";
            //this.lblStepCap_A3.Size = new System.Drawing.Size(120, 22);
            //this.lblStepCap_A3.TabIndex = 16;
            //this.lblStepCap_A3.Text = "当前步骤";
            //this.lblStepCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStep_A3
            // 
            //this.lblStep_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblStep_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblStep_A3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblStep_A3.Location = new System.Drawing.Point(134, 244);
            //this.lblStep_A3.Name = "lblStep_A3";
            //this.lblStep_A3.Size = new System.Drawing.Size(230, 22);
            //this.lblStep_A3.TabIndex = 17;
            //this.lblStep_A3.Text = "—";
            //this.lblStep_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblProgressCap_A3
            // 
            //this.lblProgressCap_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblProgressCap_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblProgressCap_A3.ForeColor = System.Drawing.Color.Black;
            //this.lblProgressCap_A3.Location = new System.Drawing.Point(12, 270);
            //this.lblProgressCap_A3.Name = "lblProgressCap_A3";
            //this.lblProgressCap_A3.Size = new System.Drawing.Size(120, 22);
            //this.lblProgressCap_A3.TabIndex = 18;
            //this.lblProgressCap_A3.Text = "进度";
            //this.lblProgressCap_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblProgress_A3
            // 
            //this.lblProgress_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblProgress_A3.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblProgress_A3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblProgress_A3.Location = new System.Drawing.Point(134, 270);
            //this.lblProgress_A3.Name = "lblProgress_A3";
            //this.lblProgress_A3.Size = new System.Drawing.Size(230, 22);
            //this.lblProgress_A3.TabIndex = 19;
            //this.lblProgress_A3.Text = "—";
            //this.lblProgress_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblResult_A3
            // 
            //this.lblResult_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblResult_A3.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            //this.lblResult_A3.ForeColor = System.Drawing.Color.Gray;
            //this.lblResult_A3.Location = new System.Drawing.Point(12, 296);
            //this.lblResult_A3.Name = "lblResult_A3";
            //this.lblResult_A3.Size = new System.Drawing.Size(70, 22);
            //this.lblResult_A3.TabIndex = 20;
            //this.lblResult_A3.Text = "—";
            //this.lblResult_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMsg_A3
            // 
            //this.lblMsg_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblMsg_A3.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            //this.lblMsg_A3.ForeColor = System.Drawing.Color.DimGray;
            //this.lblMsg_A3.Location = new System.Drawing.Point(84, 296);
            //this.lblMsg_A3.Name = "lblMsg_A3";
            //this.lblMsg_A3.Size = new System.Drawing.Size(370, 22);
            //this.lblMsg_A3.TabIndex = 21;
            //this.lblMsg_A3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnRefresh_A3
            // 
            //this.btnRefresh_A3.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnRefresh_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnRefresh_A3.Location = new System.Drawing.Point(390, 292);
            //this.btnRefresh_A3.Name = "btnRefresh_A3";
            //this.btnRefresh_A3.Size = new System.Drawing.Size(60, 26);
            //this.btnRefresh_A3.TabIndex = 22;
            //this.btnRefresh_A3.Text = "刷新";
            //this.btnRefresh_A3.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // pnlAxis_A3
            // 
            //this.pnlAxis_A3.BackColor = System.Drawing.Color.White;
            //this.pnlAxis_A3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            //this.pnlAxis_A3.Controls.Add(this.lblAxisPlaceholder_A3);
            //this.pnlAxis_A3.Location = new System.Drawing.Point(952, 62);
            //this.pnlAxis_A3.Name = "pnlAxis_A3";
            //this.pnlAxis_A3.Size = new System.Drawing.Size(330, 626);
            //this.pnlAxis_A3.TabIndex = 6;
            // 
            // lblAxisPlaceholder_A3
            // 
            //this.lblAxisPlaceholder_A3.BackColor = System.Drawing.Color.Transparent;
            //this.lblAxisPlaceholder_A3.Dock = System.Windows.Forms.DockStyle.Fill;
            //this.lblAxisPlaceholder_A3.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblAxisPlaceholder_A3.ForeColor = System.Drawing.Color.Gray;
            //this.lblAxisPlaceholder_A3.Location = new System.Drawing.Point(0, 0);
            //this.lblAxisPlaceholder_A3.Name = "lblAxisPlaceholder_A3";
            //this.lblAxisPlaceholder_A3.Size = new System.Drawing.Size(328, 624);
            //this.lblAxisPlaceholder_A3.TabIndex = 0;
            //this.lblAxisPlaceholder_A3.Text = "此处运行期嵌入本工位 4 支轴的\r\n使能 / Jog / 绝对定位窗口";
            //this.lblAxisPlaceholder_A3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabPage_DispenseA6
            // 
            //this.tabPage_DispenseA6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(237)))), ((int)(((byte)(254)))));
            //this.tabPage_DispenseA6.Controls.Add(this.lblTitle_A6);
            //this.tabPage_DispenseA6.Controls.Add(this.lblHint_A6);
            //this.tabPage_DispenseA6.Controls.Add(this.grpLine_A6);
            //this.tabPage_DispenseA6.Controls.Add(this.grpCraft_A6);
            //this.tabPage_DispenseA6.Controls.Add(this.grpRun_A6);
            //this.tabPage_DispenseA6.Controls.Add(this.grpStat_A6);
            //this.tabPage_DispenseA6.Controls.Add(this.pnlAxis_A6);
            //this.tabPage_DispenseA6.Location = new System.Drawing.Point(4, 33);
            //this.tabPage_DispenseA6.Name = "tabPage_DispenseA6";
            //this.tabPage_DispenseA6.Size = new System.Drawing.Size(1312, 723);
            //this.tabPage_DispenseA6.TabIndex = 1;
            //this.tabPage_DispenseA6.Text = "A6 左上层涂脂";
            // 
            // lblTitle_A6
            // 
            //this.lblTitle_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblTitle_A6.Font = new System.Drawing.Font("微软雅黑", 11.5F, System.Drawing.FontStyle.Bold);
            //this.lblTitle_A6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblTitle_A6.Location = new System.Drawing.Point(12, 8);
            //this.lblTitle_A6.Name = "lblTitle_A6";
            //this.lblTitle_A6.Size = new System.Drawing.Size(930, 26);
            //this.lblTitle_A6.TabIndex = 0;
            //this.lblTitle_A6.Text = "A6 左上层涂脂 —— 点胶参数";
            //this.lblTitle_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHint_A6
            // 
            //this.lblHint_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblHint_A6.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            //this.lblHint_A6.ForeColor = System.Drawing.Color.DimGray;
            //this.lblHint_A6.Location = new System.Drawing.Point(12, 36);
            //this.lblHint_A6.Name = "lblHint_A6";
            //this.lblHint_A6.Size = new System.Drawing.Size(930, 20);
            //this.lblHint_A6.TabIndex = 1;
            //this.lblHint_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpLine_A6
            // 
            //this.grpLine_A6.BackColor = System.Drawing.Color.Transparent;
            //this.grpLine_A6.Controls.Add(this.dgv_A6);
            //this.grpLine_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.grpLine_A6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.grpLine_A6.Location = new System.Drawing.Point(12, 62);
            //this.grpLine_A6.Name = "grpLine_A6";
            //this.grpLine_A6.Padding = new System.Windows.Forms.Padding(8);
            //this.grpLine_A6.Size = new System.Drawing.Size(930, 300);
            //this.grpLine_A6.TabIndex = 2;
            //this.grpLine_A6.TabStop = false;
            //this.grpLine_A6.Text = "点胶线参数（行 = 线号，勾选【启用】的线才会被点胶）";
            // 
            // dgv_A6
            // 
            //this.dgv_A6.AllowUserToAddRows = false;
            //this.dgv_A6.AllowUserToDeleteRows = false;
            //this.dgv_A6.AllowUserToResizeRows = false;
            //this.dgv_A6.BackgroundColor = System.Drawing.Color.White;
            //this.dgv_A6.BorderStyle = System.Windows.Forms.BorderStyle.None;
            //this.dgv_A6.ColumnHeadersHeight = 30;
            //this.dgv_A6.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            //this.col_LineNo_A6,
            //this.col_UsePos_A6,
            //this.col_StartX_A6,
            //this.col_StartY_A6,
            //this.col_EndX_A6,
            //this.col_EndY_A6,
            //this.col_DispenseZ_A6,
            //this.col_Speed_A6});
            //this.dgv_A6.Dock = System.Windows.Forms.DockStyle.Fill;
            //this.dgv_A6.Location = new System.Drawing.Point(8, 28);
            //this.dgv_A6.MultiSelect = false;
            //this.dgv_A6.Name = "dgv_A6";
            //this.dgv_A6.RowHeadersVisible = false;
            //this.dgv_A6.RowHeadersWidth = 51;
            //this.dgv_A6.RowTemplate.Height = 23;
            //this.dgv_A6.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            //this.dgv_A6.Size = new System.Drawing.Size(914, 264);
            //this.dgv_A6.TabIndex = 0;
            //this.dgv_A6.SelectionChanged += new System.EventHandler(this.dgv_SelectionChanged);
            // 
            // col_LineNo_A6
            // 
            //this.col_LineNo_A6.HeaderText = "线号";
            //this.col_LineNo_A6.MinimumWidth = 6;
            //this.col_LineNo_A6.Name = "col_LineNo_A6";
            //this.col_LineNo_A6.ReadOnly = true;
            //this.col_LineNo_A6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //this.col_LineNo_A6.Width = 55;
            // 
            // col_UsePos_A6
            // 
            //this.col_UsePos_A6.HeaderText = "启用";
            //this.col_UsePos_A6.MinimumWidth = 6;
            //this.col_UsePos_A6.Name = "col_UsePos_A6";
            //this.col_UsePos_A6.Width = 55;
            // 
            // col_StartX_A6
            // 
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            //this.col_StartX_A6.DefaultCellStyle = dataGridViewCellStyle7;
            //this.col_StartX_A6.HeaderText = "起点X";
            //this.col_StartX_A6.MinimumWidth = 6;
            //this.col_StartX_A6.Name = "col_StartX_A6";
            //this.col_StartX_A6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //this.col_StartX_A6.Width = 95;
            // 
            // col_StartY_A6
            // 
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            //this.col_StartY_A6.DefaultCellStyle = dataGridViewCellStyle8;
            //this.col_StartY_A6.HeaderText = "起点Y";
            //this.col_StartY_A6.MinimumWidth = 6;
            //this.col_StartY_A6.Name = "col_StartY_A6";
            //this.col_StartY_A6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //this.col_StartY_A6.Width = 95;
            // 
            // col_EndX_A6
            // 
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            //this.col_EndX_A6.DefaultCellStyle = dataGridViewCellStyle9;
            //this.col_EndX_A6.HeaderText = "终点X";
            //this.col_EndX_A6.MinimumWidth = 6;
            //this.col_EndX_A6.Name = "col_EndX_A6";
            //this.col_EndX_A6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //this.col_EndX_A6.Width = 95;
            // 
            // col_EndY_A6
            // 
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            //this.col_EndY_A6.DefaultCellStyle = dataGridViewCellStyle10;
            //this.col_EndY_A6.HeaderText = "终点Y";
            //this.col_EndY_A6.MinimumWidth = 6;
            //this.col_EndY_A6.Name = "col_EndY_A6";
            //this.col_EndY_A6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //this.col_EndY_A6.Width = 95;
            // 
            // col_DispenseZ_A6
            // 
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            //this.col_DispenseZ_A6.DefaultCellStyle = dataGridViewCellStyle11;
            //this.col_DispenseZ_A6.HeaderText = "点胶Z";
            //this.col_DispenseZ_A6.MinimumWidth = 6;
            //this.col_DispenseZ_A6.Name = "col_DispenseZ_A6";
            //this.col_DispenseZ_A6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //this.col_DispenseZ_A6.Width = 95;
            // 
            // col_Speed_A6
            // 
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            //this.col_Speed_A6.DefaultCellStyle = dataGridViewCellStyle12;
            //this.col_Speed_A6.HeaderText = "点胶速度";
            //this.col_Speed_A6.MinimumWidth = 6;
            //this.col_Speed_A6.Name = "col_Speed_A6";
            //this.col_Speed_A6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //this.col_Speed_A6.Width = 95;
            // 
            // grpCraft_A6
            // 
            //this.grpCraft_A6.BackColor = System.Drawing.Color.Transparent;
            //this.grpCraft_A6.Controls.Add(this.lblDefaultSpeed_A6);
            //this.grpCraft_A6.Controls.Add(this.numDefaultSpeed_A6);
            //this.grpCraft_A6.Controls.Add(this.lblDefaultZ_A6);
            //this.grpCraft_A6.Controls.Add(this.numDefaultZ_A6);
            //this.grpCraft_A6.Controls.Add(this.lblPosDev_A6);
            //this.grpCraft_A6.Controls.Add(this.numPosDev_A6);
            //this.grpCraft_A6.Controls.Add(this.lblInPosWait_A6);
            //this.grpCraft_A6.Controls.Add(this.numInPosWait_A6);
            //this.grpCraft_A6.Controls.Add(this.lblStepTimeout_A6);
            //this.grpCraft_A6.Controls.Add(this.numStepTimeout_A6);
            //this.grpCraft_A6.Controls.Add(this.lblSafeZ_A6);
            //this.grpCraft_A6.Controls.Add(this.numSafeZ_A6);
            //this.grpCraft_A6.Controls.Add(this.chkCheckTaught_A6);
            //this.grpCraft_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.grpCraft_A6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.grpCraft_A6.Location = new System.Drawing.Point(12, 372);
            //this.grpCraft_A6.Name = "grpCraft_A6";
            //this.grpCraft_A6.Size = new System.Drawing.Size(460, 210);
            //this.grpCraft_A6.TabIndex = 3;
            //this.grpCraft_A6.TabStop = false;
            //this.grpCraft_A6.Text = "工艺参数（机器固定参数，存 DispensePara.ini）";
            // 
            // lblDefaultSpeed_A6
            // 
            //this.lblDefaultSpeed_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblDefaultSpeed_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblDefaultSpeed_A6.ForeColor = System.Drawing.Color.Black;
            //this.lblDefaultSpeed_A6.Location = new System.Drawing.Point(12, 24);
            //this.lblDefaultSpeed_A6.Name = "lblDefaultSpeed_A6";
            //this.lblDefaultSpeed_A6.Size = new System.Drawing.Size(200, 24);
            //this.lblDefaultSpeed_A6.TabIndex = 0;
            //this.lblDefaultSpeed_A6.Text = "默认点胶速度";
            //this.lblDefaultSpeed_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numDefaultSpeed_A6
            // 
            //this.numDefaultSpeed_A6.DecimalPlaces = 2;
            //this.numDefaultSpeed_A6.Increment = new decimal(new int[] {
            //1,
            //0,
            //0,
            //65536});
            //this.numDefaultSpeed_A6.Location = new System.Drawing.Point(212, 24);
            //this.numDefaultSpeed_A6.Maximum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //0});
            //this.numDefaultSpeed_A6.Minimum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //-2147483648});
            //this.numDefaultSpeed_A6.Name = "numDefaultSpeed_A6";
            //this.numDefaultSpeed_A6.Size = new System.Drawing.Size(90, 27);
            //this.numDefaultSpeed_A6.TabIndex = 1;
            //this.numDefaultSpeed_A6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblDefaultZ_A6
            // 
            //this.lblDefaultZ_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblDefaultZ_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblDefaultZ_A6.ForeColor = System.Drawing.Color.Black;
            //this.lblDefaultZ_A6.Location = new System.Drawing.Point(12, 50);
            //this.lblDefaultZ_A6.Name = "lblDefaultZ_A6";
            //this.lblDefaultZ_A6.Size = new System.Drawing.Size(200, 24);
            //this.lblDefaultZ_A6.TabIndex = 2;
            //this.lblDefaultZ_A6.Text = "默认点胶Z（线里填0时用）";
            //this.lblDefaultZ_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numDefaultZ_A6
            // 
            //this.numDefaultZ_A6.DecimalPlaces = 3;
            //this.numDefaultZ_A6.Increment = new decimal(new int[] {
            //1,
            //0,
            //0,
            //65536});
            //this.numDefaultZ_A6.Location = new System.Drawing.Point(212, 50);
            //this.numDefaultZ_A6.Maximum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //0});
            //this.numDefaultZ_A6.Minimum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //-2147483648});
            //this.numDefaultZ_A6.Name = "numDefaultZ_A6";
            //this.numDefaultZ_A6.Size = new System.Drawing.Size(90, 27);
            //this.numDefaultZ_A6.TabIndex = 3;
            //this.numDefaultZ_A6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblPosDev_A6
            // 
            //this.lblPosDev_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblPosDev_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblPosDev_A6.ForeColor = System.Drawing.Color.Black;
            //this.lblPosDev_A6.Location = new System.Drawing.Point(12, 76);
            //this.lblPosDev_A6.Name = "lblPosDev_A6";
            //this.lblPosDev_A6.Size = new System.Drawing.Size(200, 24);
            //this.lblPosDev_A6.TabIndex = 4;
            //this.lblPosDev_A6.Text = "到位允许偏差(mm)";
            //this.lblPosDev_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numPosDev_A6
            // 
            //this.numPosDev_A6.DecimalPlaces = 3;
            //this.numPosDev_A6.Increment = new decimal(new int[] {
            //1,
            //0,
            //0,
            //65536});
            //this.numPosDev_A6.Location = new System.Drawing.Point(212, 76);
            //this.numPosDev_A6.Maximum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //0});
            //this.numPosDev_A6.Minimum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //-2147483648});
            //this.numPosDev_A6.Name = "numPosDev_A6";
            //this.numPosDev_A6.Size = new System.Drawing.Size(90, 27);
            //this.numPosDev_A6.TabIndex = 5;
            //this.numPosDev_A6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblInPosWait_A6
            // 
            //this.lblInPosWait_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblInPosWait_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblInPosWait_A6.ForeColor = System.Drawing.Color.Black;
            //this.lblInPosWait_A6.Location = new System.Drawing.Point(12, 102);
            //this.lblInPosWait_A6.Name = "lblInPosWait_A6";
            //this.lblInPosWait_A6.Size = new System.Drawing.Size(200, 24);
            //this.lblInPosWait_A6.TabIndex = 6;
            //this.lblInPosWait_A6.Text = "到位等待(s)";
            //this.lblInPosWait_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numInPosWait_A6
            // 
            //this.numInPosWait_A6.DecimalPlaces = 3;
            //this.numInPosWait_A6.Increment = new decimal(new int[] {
            //1,
            //0,
            //0,
            //65536});
            //this.numInPosWait_A6.Location = new System.Drawing.Point(212, 102);
            //this.numInPosWait_A6.Maximum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //0});
            //this.numInPosWait_A6.Minimum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //-2147483648});
            //this.numInPosWait_A6.Name = "numInPosWait_A6";
            //this.numInPosWait_A6.Size = new System.Drawing.Size(90, 27);
            //this.numInPosWait_A6.TabIndex = 7;
            //this.numInPosWait_A6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblStepTimeout_A6
            // 
            //this.lblStepTimeout_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblStepTimeout_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblStepTimeout_A6.ForeColor = System.Drawing.Color.Black;
            //this.lblStepTimeout_A6.Location = new System.Drawing.Point(12, 128);
            //this.lblStepTimeout_A6.Name = "lblStepTimeout_A6";
            //this.lblStepTimeout_A6.Size = new System.Drawing.Size(200, 24);
            //this.lblStepTimeout_A6.TabIndex = 8;
            //this.lblStepTimeout_A6.Text = "单步超时(s)";
            //this.lblStepTimeout_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numStepTimeout_A6
            // 
            //this.numStepTimeout_A6.DecimalPlaces = 2;
            //this.numStepTimeout_A6.Increment = new decimal(new int[] {
            //1,
            //0,
            //0,
            //65536});
            //this.numStepTimeout_A6.Location = new System.Drawing.Point(212, 128);
            //this.numStepTimeout_A6.Maximum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //0});
            //this.numStepTimeout_A6.Minimum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //-2147483648});
            //this.numStepTimeout_A6.Name = "numStepTimeout_A6";
            //this.numStepTimeout_A6.Size = new System.Drawing.Size(90, 27);
            //this.numStepTimeout_A6.TabIndex = 9;
            //this.numStepTimeout_A6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblSafeZ_A6
            // 
            //this.lblSafeZ_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblSafeZ_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblSafeZ_A6.ForeColor = System.Drawing.Color.Black;
            //this.lblSafeZ_A6.Location = new System.Drawing.Point(12, 154);
            //this.lblSafeZ_A6.Name = "lblSafeZ_A6";
            //this.lblSafeZ_A6.Size = new System.Drawing.Size(200, 24);
            //this.lblSafeZ_A6.TabIndex = 10;
            //this.lblSafeZ_A6.Text = "安全高度Z（工位 WaitZ）";
            //this.lblSafeZ_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numSafeZ_A6
            // 
            //this.numSafeZ_A6.DecimalPlaces = 3;
            //this.numSafeZ_A6.Increment = new decimal(new int[] {
            //1,
            //0,
            //0,
            //65536});
            //this.numSafeZ_A6.Location = new System.Drawing.Point(212, 154);
            //this.numSafeZ_A6.Maximum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //0});
            //this.numSafeZ_A6.Minimum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //-2147483648});
            //this.numSafeZ_A6.Name = "numSafeZ_A6";
            //this.numSafeZ_A6.Size = new System.Drawing.Size(90, 27);
            //this.numSafeZ_A6.TabIndex = 11;
            //this.numSafeZ_A6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // chkCheckTaught_A6
            // 
            //this.chkCheckTaught_A6.BackColor = System.Drawing.Color.Transparent;
            //this.chkCheckTaught_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.chkCheckTaught_A6.Location = new System.Drawing.Point(12, 180);
            //this.chkCheckTaught_A6.Name = "chkCheckTaught_A6";
            //this.chkCheckTaught_A6.Size = new System.Drawing.Size(420, 24);
            //this.chkCheckTaught_A6.TabIndex = 12;
            //this.chkCheckTaught_A6.Text = "未示教保护（起点/终点全 0 时拒绝动作）";
            //this.chkCheckTaught_A6.UseVisualStyleBackColor = false;
            // 
            // grpRun_A6
            // 
            //this.grpRun_A6.BackColor = System.Drawing.Color.Transparent;
            //this.grpRun_A6.Controls.Add(this.lblLineNo_A6);
            //this.grpRun_A6.Controls.Add(this.numLineNo_A6);
            //this.grpRun_A6.Controls.Add(this.btnRunOne_A6);
            //this.grpRun_A6.Controls.Add(this.btnRunAll_A6);
            //this.grpRun_A6.Controls.Add(this.btnStop_A6);
            //this.grpRun_A6.Controls.Add(this.btnMoveStart_A6);
            //this.grpRun_A6.Controls.Add(this.btnTakeStart_A6);
            //this.grpRun_A6.Controls.Add(this.btnMoveZ_A6);
            //this.grpRun_A6.Controls.Add(this.btnTakeZ_A6);
            //this.grpRun_A6.Controls.Add(this.btnSave_A6);
            //this.grpRun_A6.Controls.Add(this.btnReload_A6);
            //this.grpRun_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.grpRun_A6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.grpRun_A6.Location = new System.Drawing.Point(12, 590);
            //this.grpRun_A6.Name = "grpRun_A6";
            //this.grpRun_A6.Size = new System.Drawing.Size(460, 98);
            //this.grpRun_A6.TabIndex = 4;
            //this.grpRun_A6.TabStop = false;
            //this.grpRun_A6.Text = "手动点胶 / 示教";
            // 
            // lblLineNo_A6
            // 
            //this.lblLineNo_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblLineNo_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblLineNo_A6.ForeColor = System.Drawing.Color.Black;
            //this.lblLineNo_A6.Location = new System.Drawing.Point(12, 22);
            //this.lblLineNo_A6.Name = "lblLineNo_A6";
            //this.lblLineNo_A6.Size = new System.Drawing.Size(46, 22);
            //this.lblLineNo_A6.TabIndex = 0;
            //this.lblLineNo_A6.Text = "线号";
            //this.lblLineNo_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numLineNo_A6
            // 
            //this.numLineNo_A6.Location = new System.Drawing.Point(56, 20);
            //this.numLineNo_A6.Maximum = new decimal(new int[] {
            //10,
            //0,
            //0,
            //0});
            //this.numLineNo_A6.Minimum = new decimal(new int[] {
            //1,
            //0,
            //0,
            //0});
            //this.numLineNo_A6.Name = "numLineNo_A6";
            //this.numLineNo_A6.Size = new System.Drawing.Size(58, 27);
            //this.numLineNo_A6.TabIndex = 1;
            //this.numLineNo_A6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //this.numLineNo_A6.Value = new decimal(new int[] {
            //1,
            //0,
            //0,
            //0});
            // 
            // btnRunOne_A6
            // 
            //this.btnRunOne_A6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnRunOne_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnRunOne_A6.Location = new System.Drawing.Point(122, 18);
            //this.btnRunOne_A6.Name = "btnRunOne_A6";
            //this.btnRunOne_A6.Size = new System.Drawing.Size(84, 30);
            //this.btnRunOne_A6.TabIndex = 2;
            //this.btnRunOne_A6.Text = "单线点胶";
            //this.btnRunOne_A6.Click += new System.EventHandler(this.btn_RunOne_Click);
            // 
            // btnRunAll_A6
            // 
            //this.btnRunAll_A6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnRunAll_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnRunAll_A6.Location = new System.Drawing.Point(212, 18);
            //this.btnRunAll_A6.Name = "btnRunAll_A6";
            //this.btnRunAll_A6.Size = new System.Drawing.Size(84, 30);
            //this.btnRunAll_A6.TabIndex = 3;
            //this.btnRunAll_A6.Text = "全部点胶";
            //this.btnRunAll_A6.Click += new System.EventHandler(this.btn_RunAll_Click);
            // 
            // btnStop_A6
            // 
            //this.btnStop_A6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnStop_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnStop_A6.Location = new System.Drawing.Point(302, 18);
            //this.btnStop_A6.Name = "btnStop_A6";
            //this.btnStop_A6.Size = new System.Drawing.Size(66, 30);
            //this.btnStop_A6.TabIndex = 4;
            //this.btnStop_A6.Text = "停止";
            //this.btnStop_A6.Click += new System.EventHandler(this.btn_Stop_Click);
            // 
            // btnMoveStart_A6
            // 
            //this.btnMoveStart_A6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnMoveStart_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnMoveStart_A6.Location = new System.Drawing.Point(12, 56);
            //this.btnMoveStart_A6.Name = "btnMoveStart_A6";
            //this.btnMoveStart_A6.Size = new System.Drawing.Size(84, 28);
            //this.btnMoveStart_A6.TabIndex = 5;
            //this.btnMoveStart_A6.Text = "移到起点";
            //this.btnMoveStart_A6.Click += new System.EventHandler(this.btn_MoveStart_Click);
            // 
            // btnTakeStart_A6
            // 
            //this.btnTakeStart_A6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnTakeStart_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnTakeStart_A6.Location = new System.Drawing.Point(102, 56);
            //this.btnTakeStart_A6.Name = "btnTakeStart_A6";
            //this.btnTakeStart_A6.Size = new System.Drawing.Size(100, 28);
            //this.btnTakeStart_A6.TabIndex = 6;
            //this.btnTakeStart_A6.Text = "取当前→起点";
            //this.btnTakeStart_A6.Click += new System.EventHandler(this.btn_TakeStart_Click);
            // 
            // btnMoveZ_A6
            // 
            //this.btnMoveZ_A6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnMoveZ_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnMoveZ_A6.Location = new System.Drawing.Point(208, 56);
            //this.btnMoveZ_A6.Name = "btnMoveZ_A6";
            //this.btnMoveZ_A6.Size = new System.Drawing.Size(88, 28);
            //this.btnMoveZ_A6.TabIndex = 7;
            //this.btnMoveZ_A6.Text = "Z到点胶位";
            //this.btnMoveZ_A6.Click += new System.EventHandler(this.btn_MoveZ_Click);
            // 
            // btnTakeZ_A6
            // 
            //this.btnTakeZ_A6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnTakeZ_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnTakeZ_A6.Location = new System.Drawing.Point(302, 56);
            //this.btnTakeZ_A6.Name = "btnTakeZ_A6";
            //this.btnTakeZ_A6.Size = new System.Drawing.Size(104, 28);
            //this.btnTakeZ_A6.TabIndex = 8;
            //this.btnTakeZ_A6.Text = "取当前→点胶Z";
            //this.btnTakeZ_A6.Click += new System.EventHandler(this.btn_TakeZ_Click);
            // 
            // btnSave_A6
            // 
            //this.btnSave_A6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnSave_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnSave_A6.Location = new System.Drawing.Point(412, 18);
            //this.btnSave_A6.Name = "btnSave_A6";
            //this.btnSave_A6.Size = new System.Drawing.Size(56, 30);
            //this.btnSave_A6.TabIndex = 9;
            //this.btnSave_A6.Text = "保存";
            //this.btnSave_A6.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // btnReload_A6
            // 
            //this.btnReload_A6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnReload_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnReload_A6.Location = new System.Drawing.Point(412, 56);
            //this.btnReload_A6.Name = "btnReload_A6";
            //this.btnReload_A6.Size = new System.Drawing.Size(56, 28);
            //this.btnReload_A6.TabIndex = 10;
            //this.btnReload_A6.Text = "重载";
            //this.btnReload_A6.Click += new System.EventHandler(this.btn_Reload_Click);
            // 
            // grpStat_A6
            // 
            //this.grpStat_A6.BackColor = System.Drawing.Color.Transparent;
            //this.grpStat_A6.Controls.Add(this.lblInitedCap_A6);
            //this.grpStat_A6.Controls.Add(this.lblGroupInited_A6);
            //this.grpStat_A6.Controls.Add(this.lblActiveCap_A6);
            //this.grpStat_A6.Controls.Add(this.lblGroupActive_A6);
            //this.grpStat_A6.Controls.Add(this.lblDoneCap_A6);
            //this.grpStat_A6.Controls.Add(this.lblGroupDone_A6);
            //this.grpStat_A6.Controls.Add(this.lblWarnCap_A6);
            //this.grpStat_A6.Controls.Add(this.lblGroupWarn_A6);
            //this.grpStat_A6.Controls.Add(this.lblPosXCap_A6);
            //this.grpStat_A6.Controls.Add(this.lblPosX_A6);
            //this.grpStat_A6.Controls.Add(this.lblPosYCap_A6);
            //this.grpStat_A6.Controls.Add(this.lblPosY_A6);
            //this.grpStat_A6.Controls.Add(this.lblPosZCap_A6);
            //this.grpStat_A6.Controls.Add(this.lblPosZ_A6);
            //this.grpStat_A6.Controls.Add(this.lblOutGlueCap_A6);
            //this.grpStat_A6.Controls.Add(this.lblOutGlue_A6);
            //this.grpStat_A6.Controls.Add(this.lblStepCap_A6);
            //this.grpStat_A6.Controls.Add(this.lblStep_A6);
            //this.grpStat_A6.Controls.Add(this.lblProgressCap_A6);
            //this.grpStat_A6.Controls.Add(this.lblProgress_A6);
            //this.grpStat_A6.Controls.Add(this.lblResult_A6);
            //this.grpStat_A6.Controls.Add(this.lblMsg_A6);
            //this.grpStat_A6.Controls.Add(this.btnRefresh_A6);
            //this.grpStat_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.grpStat_A6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.grpStat_A6.Location = new System.Drawing.Point(480, 372);
            //this.grpStat_A6.Name = "grpStat_A6";
            //this.grpStat_A6.Size = new System.Drawing.Size(462, 316);
            //this.grpStat_A6.TabIndex = 5;
            //this.grpStat_A6.TabStop = false;
            //this.grpStat_A6.Text = "状态";
            // 
            // lblInitedCap_A6
            // 
            //this.lblInitedCap_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblInitedCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblInitedCap_A6.ForeColor = System.Drawing.Color.Black;
            //this.lblInitedCap_A6.Location = new System.Drawing.Point(12, 24);
            //this.lblInitedCap_A6.Name = "lblInitedCap_A6";
            //this.lblInitedCap_A6.Size = new System.Drawing.Size(120, 22);
            //this.lblInitedCap_A6.TabIndex = 0;
            //this.lblInitedCap_A6.Text = "坐标系 Inited";
            //this.lblInitedCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGroupInited_A6
            // 
            //this.lblGroupInited_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblGroupInited_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblGroupInited_A6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblGroupInited_A6.Location = new System.Drawing.Point(134, 24);
            //this.lblGroupInited_A6.Name = "lblGroupInited_A6";
            //this.lblGroupInited_A6.Size = new System.Drawing.Size(230, 22);
            //this.lblGroupInited_A6.TabIndex = 1;
            //this.lblGroupInited_A6.Text = "—";
            //this.lblGroupInited_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblActiveCap_A6
            // 
            //this.lblActiveCap_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblActiveCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblActiveCap_A6.ForeColor = System.Drawing.Color.Black;
            //this.lblActiveCap_A6.Location = new System.Drawing.Point(12, 50);
            //this.lblActiveCap_A6.Name = "lblActiveCap_A6";
            //this.lblActiveCap_A6.Size = new System.Drawing.Size(120, 22);
            //this.lblActiveCap_A6.TabIndex = 2;
            //this.lblActiveCap_A6.Text = "坐标系 Active";
            //this.lblActiveCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGroupActive_A6
            // 
            //this.lblGroupActive_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblGroupActive_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblGroupActive_A6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblGroupActive_A6.Location = new System.Drawing.Point(134, 50);
            //this.lblGroupActive_A6.Name = "lblGroupActive_A6";
            //this.lblGroupActive_A6.Size = new System.Drawing.Size(230, 22);
            //this.lblGroupActive_A6.TabIndex = 3;
            //this.lblGroupActive_A6.Text = "—";
            //this.lblGroupActive_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDoneCap_A6
            // 
            //this.lblDoneCap_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblDoneCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblDoneCap_A6.ForeColor = System.Drawing.Color.Black;
            //this.lblDoneCap_A6.Location = new System.Drawing.Point(12, 76);
            //this.lblDoneCap_A6.Name = "lblDoneCap_A6";
            //this.lblDoneCap_A6.Size = new System.Drawing.Size(120, 22);
            //this.lblDoneCap_A6.TabIndex = 4;
            //this.lblDoneCap_A6.Text = "坐标系 Done";
            //this.lblDoneCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGroupDone_A6
            // 
            //this.lblGroupDone_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblGroupDone_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblGroupDone_A6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblGroupDone_A6.Location = new System.Drawing.Point(134, 76);
            //this.lblGroupDone_A6.Name = "lblGroupDone_A6";
            //this.lblGroupDone_A6.Size = new System.Drawing.Size(230, 22);
            //this.lblGroupDone_A6.TabIndex = 5;
            //this.lblGroupDone_A6.Text = "—";
            //this.lblGroupDone_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblWarnCap_A6
            // 
            //this.lblWarnCap_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblWarnCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblWarnCap_A6.ForeColor = System.Drawing.Color.Black;
            //this.lblWarnCap_A6.Location = new System.Drawing.Point(12, 102);
            //this.lblWarnCap_A6.Name = "lblWarnCap_A6";
            //this.lblWarnCap_A6.Size = new System.Drawing.Size(120, 22);
            //this.lblWarnCap_A6.TabIndex = 6;
            //this.lblWarnCap_A6.Text = "坐标系 Warning";
            //this.lblWarnCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGroupWarn_A6
            // 
            //this.lblGroupWarn_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblGroupWarn_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblGroupWarn_A6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblGroupWarn_A6.Location = new System.Drawing.Point(134, 102);
            //this.lblGroupWarn_A6.Name = "lblGroupWarn_A6";
            //this.lblGroupWarn_A6.Size = new System.Drawing.Size(230, 22);
            //this.lblGroupWarn_A6.TabIndex = 7;
            //this.lblGroupWarn_A6.Text = "—";
            //this.lblGroupWarn_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPosXCap_A6
            // 
            //this.lblPosXCap_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblPosXCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblPosXCap_A6.ForeColor = System.Drawing.Color.Black;
            //this.lblPosXCap_A6.Location = new System.Drawing.Point(12, 134);
            //this.lblPosXCap_A6.Name = "lblPosXCap_A6";
            //this.lblPosXCap_A6.Size = new System.Drawing.Size(120, 22);
            //this.lblPosXCap_A6.TabIndex = 8;
            //this.lblPosXCap_A6.Text = "X 轴位置";
            //this.lblPosXCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPosX_A6
            // 
            //this.lblPosX_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblPosX_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblPosX_A6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblPosX_A6.Location = new System.Drawing.Point(134, 134);
            //this.lblPosX_A6.Name = "lblPosX_A6";
            //this.lblPosX_A6.Size = new System.Drawing.Size(230, 22);
            //this.lblPosX_A6.TabIndex = 9;
            //this.lblPosX_A6.Text = "—";
            //this.lblPosX_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPosYCap_A6
            // 
            //this.lblPosYCap_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblPosYCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblPosYCap_A6.ForeColor = System.Drawing.Color.Black;
            //this.lblPosYCap_A6.Location = new System.Drawing.Point(12, 160);
            //this.lblPosYCap_A6.Name = "lblPosYCap_A6";
            //this.lblPosYCap_A6.Size = new System.Drawing.Size(120, 22);
            //this.lblPosYCap_A6.TabIndex = 10;
            //this.lblPosYCap_A6.Text = "Y 轴位置";
            //this.lblPosYCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPosY_A6
            // 
            //this.lblPosY_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblPosY_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblPosY_A6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblPosY_A6.Location = new System.Drawing.Point(134, 160);
            //this.lblPosY_A6.Name = "lblPosY_A6";
            //this.lblPosY_A6.Size = new System.Drawing.Size(230, 22);
            //this.lblPosY_A6.TabIndex = 11;
            //this.lblPosY_A6.Text = "—";
            //this.lblPosY_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPosZCap_A6
            // 
            //this.lblPosZCap_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblPosZCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblPosZCap_A6.ForeColor = System.Drawing.Color.Black;
            //this.lblPosZCap_A6.Location = new System.Drawing.Point(12, 186);
            //this.lblPosZCap_A6.Name = "lblPosZCap_A6";
            //this.lblPosZCap_A6.Size = new System.Drawing.Size(120, 22);
            //this.lblPosZCap_A6.TabIndex = 12;
            //this.lblPosZCap_A6.Text = "Z 轴位置";
            //this.lblPosZCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPosZ_A6
            // 
            //this.lblPosZ_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblPosZ_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblPosZ_A6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblPosZ_A6.Location = new System.Drawing.Point(134, 186);
            //this.lblPosZ_A6.Name = "lblPosZ_A6";
            //this.lblPosZ_A6.Size = new System.Drawing.Size(230, 22);
            //this.lblPosZ_A6.TabIndex = 13;
            //this.lblPosZ_A6.Text = "—";
            //this.lblPosZ_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblOutGlueCap_A6
            // 
            //this.lblOutGlueCap_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblOutGlueCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblOutGlueCap_A6.ForeColor = System.Drawing.Color.Black;
            //this.lblOutGlueCap_A6.Location = new System.Drawing.Point(12, 212);
            //this.lblOutGlueCap_A6.Name = "lblOutGlueCap_A6";
            //this.lblOutGlueCap_A6.Size = new System.Drawing.Size(120, 22);
            //this.lblOutGlueCap_A6.TabIndex = 14;
            //this.lblOutGlueCap_A6.Text = "出胶输出";
            //this.lblOutGlueCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblOutGlue_A6
            // 
            //this.lblOutGlue_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblOutGlue_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblOutGlue_A6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblOutGlue_A6.Location = new System.Drawing.Point(134, 212);
            //this.lblOutGlue_A6.Name = "lblOutGlue_A6";
            //this.lblOutGlue_A6.Size = new System.Drawing.Size(230, 22);
            //this.lblOutGlue_A6.TabIndex = 15;
            //this.lblOutGlue_A6.Text = "—";
            //this.lblOutGlue_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStepCap_A6
            // 
            //this.lblStepCap_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblStepCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblStepCap_A6.ForeColor = System.Drawing.Color.Black;
            //this.lblStepCap_A6.Location = new System.Drawing.Point(12, 244);
            //this.lblStepCap_A6.Name = "lblStepCap_A6";
            //this.lblStepCap_A6.Size = new System.Drawing.Size(120, 22);
            //this.lblStepCap_A6.TabIndex = 16;
            //this.lblStepCap_A6.Text = "当前步骤";
            //this.lblStepCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStep_A6
            // 
            //this.lblStep_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblStep_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblStep_A6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblStep_A6.Location = new System.Drawing.Point(134, 244);
            //this.lblStep_A6.Name = "lblStep_A6";
            //this.lblStep_A6.Size = new System.Drawing.Size(230, 22);
            //this.lblStep_A6.TabIndex = 17;
            //this.lblStep_A6.Text = "—";
            //this.lblStep_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblProgressCap_A6
            // 
            //this.lblProgressCap_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblProgressCap_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblProgressCap_A6.ForeColor = System.Drawing.Color.Black;
            //this.lblProgressCap_A6.Location = new System.Drawing.Point(12, 270);
            //this.lblProgressCap_A6.Name = "lblProgressCap_A6";
            //this.lblProgressCap_A6.Size = new System.Drawing.Size(120, 22);
            //this.lblProgressCap_A6.TabIndex = 18;
            //this.lblProgressCap_A6.Text = "进度";
            //this.lblProgressCap_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblProgress_A6
            // 
            //this.lblProgress_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblProgress_A6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblProgress_A6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblProgress_A6.Location = new System.Drawing.Point(134, 270);
            //this.lblProgress_A6.Name = "lblProgress_A6";
            //this.lblProgress_A6.Size = new System.Drawing.Size(230, 22);
            //this.lblProgress_A6.TabIndex = 19;
            //this.lblProgress_A6.Text = "—";
            //this.lblProgress_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblResult_A6
            // 
            //this.lblResult_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblResult_A6.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            //this.lblResult_A6.ForeColor = System.Drawing.Color.Gray;
            //this.lblResult_A6.Location = new System.Drawing.Point(12, 296);
            //this.lblResult_A6.Name = "lblResult_A6";
            //this.lblResult_A6.Size = new System.Drawing.Size(70, 22);
            //this.lblResult_A6.TabIndex = 20;
            //this.lblResult_A6.Text = "—";
            //this.lblResult_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMsg_A6
            // 
            //this.lblMsg_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblMsg_A6.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            //this.lblMsg_A6.ForeColor = System.Drawing.Color.DimGray;
            //this.lblMsg_A6.Location = new System.Drawing.Point(84, 296);
            //this.lblMsg_A6.Name = "lblMsg_A6";
            //this.lblMsg_A6.Size = new System.Drawing.Size(370, 22);
            //this.lblMsg_A6.TabIndex = 21;
            //this.lblMsg_A6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnRefresh_A6
            // 
            //this.btnRefresh_A6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnRefresh_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnRefresh_A6.Location = new System.Drawing.Point(390, 292);
            //this.btnRefresh_A6.Name = "btnRefresh_A6";
            //this.btnRefresh_A6.Size = new System.Drawing.Size(60, 26);
            //this.btnRefresh_A6.TabIndex = 22;
            //this.btnRefresh_A6.Text = "刷新";
            //this.btnRefresh_A6.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // pnlAxis_A6
            // 
            //this.pnlAxis_A6.BackColor = System.Drawing.Color.White;
            //this.pnlAxis_A6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            //this.pnlAxis_A6.Controls.Add(this.lblAxisPlaceholder_A6);
            //this.pnlAxis_A6.Location = new System.Drawing.Point(952, 62);
            //this.pnlAxis_A6.Name = "pnlAxis_A6";
            //this.pnlAxis_A6.Size = new System.Drawing.Size(330, 626);
            //this.pnlAxis_A6.TabIndex = 6;
            // 
            // lblAxisPlaceholder_A6
            // 
            //this.lblAxisPlaceholder_A6.BackColor = System.Drawing.Color.Transparent;
            //this.lblAxisPlaceholder_A6.Dock = System.Windows.Forms.DockStyle.Fill;
            //this.lblAxisPlaceholder_A6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblAxisPlaceholder_A6.ForeColor = System.Drawing.Color.Gray;
            //this.lblAxisPlaceholder_A6.Location = new System.Drawing.Point(0, 0);
            //this.lblAxisPlaceholder_A6.Name = "lblAxisPlaceholder_A6";
            //this.lblAxisPlaceholder_A6.Size = new System.Drawing.Size(328, 624);
            //this.lblAxisPlaceholder_A6.TabIndex = 0;
            //this.lblAxisPlaceholder_A6.Text = "此处运行期嵌入本工位 4 支轴的\r\n使能 / Jog / 绝对定位窗口";
            //this.lblAxisPlaceholder_A6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabPage_DispenseB6
            // 
            //this.tabPage_DispenseB6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(237)))), ((int)(((byte)(254)))));
            //this.tabPage_DispenseB6.Controls.Add(this.lblTitle_B6);
            //this.tabPage_DispenseB6.Controls.Add(this.lblHint_B6);
            //this.tabPage_DispenseB6.Controls.Add(this.grpLine_B6);
            //this.tabPage_DispenseB6.Controls.Add(this.grpCraft_B6);
            //this.tabPage_DispenseB6.Controls.Add(this.grpRun_B6);
            //this.tabPage_DispenseB6.Controls.Add(this.grpStat_B6);
            //this.tabPage_DispenseB6.Controls.Add(this.pnlAxis_B6);
            //this.tabPage_DispenseB6.Location = new System.Drawing.Point(4, 33);
            //this.tabPage_DispenseB6.Name = "tabPage_DispenseB6";
            //this.tabPage_DispenseB6.Size = new System.Drawing.Size(1312, 723);
            //this.tabPage_DispenseB6.TabIndex = 2;
            //this.tabPage_DispenseB6.Text = "B6 右点胶";
            // 
            // lblTitle_B6
            // 
            //this.lblTitle_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblTitle_B6.Font = new System.Drawing.Font("微软雅黑", 11.5F, System.Drawing.FontStyle.Bold);
            //this.lblTitle_B6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblTitle_B6.Location = new System.Drawing.Point(12, 8);
            //this.lblTitle_B6.Name = "lblTitle_B6";
            //this.lblTitle_B6.Size = new System.Drawing.Size(930, 26);
            //this.lblTitle_B6.TabIndex = 0;
            //this.lblTitle_B6.Text = "B6 右点胶 —— 点胶参数";
            //this.lblTitle_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHint_B6
            // 
            //this.lblHint_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblHint_B6.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            //this.lblHint_B6.ForeColor = System.Drawing.Color.DimGray;
            //this.lblHint_B6.Location = new System.Drawing.Point(12, 36);
            //this.lblHint_B6.Name = "lblHint_B6";
            //this.lblHint_B6.Size = new System.Drawing.Size(930, 20);
            //this.lblHint_B6.TabIndex = 1;
            //this.lblHint_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpLine_B6
            // 
            //this.grpLine_B6.BackColor = System.Drawing.Color.Transparent;
            //this.grpLine_B6.Controls.Add(this.dgv_B6);
            //this.grpLine_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.grpLine_B6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.grpLine_B6.Location = new System.Drawing.Point(12, 62);
            //this.grpLine_B6.Name = "grpLine_B6";
            //this.grpLine_B6.Padding = new System.Windows.Forms.Padding(8);
            //this.grpLine_B6.Size = new System.Drawing.Size(930, 300);
            //this.grpLine_B6.TabIndex = 2;
            //this.grpLine_B6.TabStop = false;
            //this.grpLine_B6.Text = "点胶线参数（行 = 线号，勾选【启用】的线才会被点胶）";
            // 
            // dgv_B6
            // 
            //this.dgv_B6.AllowUserToAddRows = false;
            //this.dgv_B6.AllowUserToDeleteRows = false;
            //this.dgv_B6.AllowUserToResizeRows = false;
            //this.dgv_B6.BackgroundColor = System.Drawing.Color.White;
            //this.dgv_B6.BorderStyle = System.Windows.Forms.BorderStyle.None;
            //this.dgv_B6.ColumnHeadersHeight = 30;
            //this.dgv_B6.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            //this.col_LineNo_B6,
            //this.col_UsePos_B6,
            //this.col_StartX_B6,
            //this.col_StartY_B6,
            //this.col_EndX_B6,
            //this.col_EndY_B6,
            //this.col_DispenseZ_B6,
            //this.col_Speed_B6});
            //this.dgv_B6.Dock = System.Windows.Forms.DockStyle.Fill;
            //this.dgv_B6.Location = new System.Drawing.Point(8, 28);
            //this.dgv_B6.MultiSelect = false;
            //this.dgv_B6.Name = "dgv_B6";
            //this.dgv_B6.RowHeadersVisible = false;
            //this.dgv_B6.RowHeadersWidth = 51;
            //this.dgv_B6.RowTemplate.Height = 23;
            //this.dgv_B6.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            //this.dgv_B6.Size = new System.Drawing.Size(914, 264);
            //this.dgv_B6.TabIndex = 0;
            //this.dgv_B6.SelectionChanged += new System.EventHandler(this.dgv_SelectionChanged);
            // 
            // col_LineNo_B6
            // 
            //this.col_LineNo_B6.HeaderText = "线号";
            //this.col_LineNo_B6.MinimumWidth = 6;
            //this.col_LineNo_B6.Name = "col_LineNo_B6";
            //this.col_LineNo_B6.ReadOnly = true;
            //this.col_LineNo_B6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //this.col_LineNo_B6.Width = 55;
            // 
            // col_UsePos_B6
            // 
            //this.col_UsePos_B6.HeaderText = "启用";
            //this.col_UsePos_B6.MinimumWidth = 6;
            //this.col_UsePos_B6.Name = "col_UsePos_B6";
            //this.col_UsePos_B6.Width = 55;
            // 
            // col_StartX_B6
            // 
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            //this.col_StartX_B6.DefaultCellStyle = dataGridViewCellStyle13;
            //this.col_StartX_B6.HeaderText = "起点X";
            //this.col_StartX_B6.MinimumWidth = 6;
            //this.col_StartX_B6.Name = "col_StartX_B6";
            //this.col_StartX_B6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //this.col_StartX_B6.Width = 95;
            // 
            // col_StartY_B6
            // 
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            //this.col_StartY_B6.DefaultCellStyle = dataGridViewCellStyle14;
            //this.col_StartY_B6.HeaderText = "起点Y";
            //this.col_StartY_B6.MinimumWidth = 6;
            //this.col_StartY_B6.Name = "col_StartY_B6";
            //this.col_StartY_B6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //this.col_StartY_B6.Width = 95;
            // 
            // col_EndX_B6
            // 
            dataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            //this.col_EndX_B6.DefaultCellStyle = dataGridViewCellStyle15;
            //this.col_EndX_B6.HeaderText = "终点X";
            //this.col_EndX_B6.MinimumWidth = 6;
            //this.col_EndX_B6.Name = "col_EndX_B6";
            //this.col_EndX_B6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //this.col_EndX_B6.Width = 95;
            // 
            // col_EndY_B6
            // 
            dataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            //this.col_EndY_B6.DefaultCellStyle = dataGridViewCellStyle16;
            //this.col_EndY_B6.HeaderText = "终点Y";
            //this.col_EndY_B6.MinimumWidth = 6;
            //this.col_EndY_B6.Name = "col_EndY_B6";
            //this.col_EndY_B6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //this.col_EndY_B6.Width = 95;
            // 
            // col_DispenseZ_B6
            // 
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            //this.col_DispenseZ_B6.DefaultCellStyle = dataGridViewCellStyle17;
            //this.col_DispenseZ_B6.HeaderText = "点胶Z";
            //this.col_DispenseZ_B6.MinimumWidth = 6;
            //this.col_DispenseZ_B6.Name = "col_DispenseZ_B6";
            //this.col_DispenseZ_B6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //this.col_DispenseZ_B6.Width = 95;
            // 
            // col_Speed_B6
            // 
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            //this.col_Speed_B6.DefaultCellStyle = dataGridViewCellStyle18;
            //this.col_Speed_B6.HeaderText = "点胶速度";
            //this.col_Speed_B6.MinimumWidth = 6;
            //this.col_Speed_B6.Name = "col_Speed_B6";
            //this.col_Speed_B6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //this.col_Speed_B6.Width = 95;
            // 
            // grpCraft_B6
            // 
            //this.grpCraft_B6.BackColor = System.Drawing.Color.Transparent;
            //this.grpCraft_B6.Controls.Add(this.lblDefaultSpeed_B6);
            //this.grpCraft_B6.Controls.Add(this.numDefaultSpeed_B6);
            //this.grpCraft_B6.Controls.Add(this.lblDefaultZ_B6);
            //this.grpCraft_B6.Controls.Add(this.numDefaultZ_B6);
            //this.grpCraft_B6.Controls.Add(this.lblPosDev_B6);
            //this.grpCraft_B6.Controls.Add(this.numPosDev_B6);
            //this.grpCraft_B6.Controls.Add(this.lblInPosWait_B6);
            //this.grpCraft_B6.Controls.Add(this.numInPosWait_B6);
            //this.grpCraft_B6.Controls.Add(this.lblStepTimeout_B6);
            //this.grpCraft_B6.Controls.Add(this.numStepTimeout_B6);
            //this.grpCraft_B6.Controls.Add(this.lblSafeZ_B6);
            //this.grpCraft_B6.Controls.Add(this.numSafeZ_B6);
            //this.grpCraft_B6.Controls.Add(this.chkCheckTaught_B6);
            //this.grpCraft_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.grpCraft_B6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.grpCraft_B6.Location = new System.Drawing.Point(12, 372);
            //this.grpCraft_B6.Name = "grpCraft_B6";
            //this.grpCraft_B6.Size = new System.Drawing.Size(460, 210);
            //this.grpCraft_B6.TabIndex = 3;
            //this.grpCraft_B6.TabStop = false;
            //this.grpCraft_B6.Text = "工艺参数（机器固定参数，存 DispensePara.ini）";
            // 
            // lblDefaultSpeed_B6
            // 
            //this.lblDefaultSpeed_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblDefaultSpeed_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblDefaultSpeed_B6.ForeColor = System.Drawing.Color.Black;
            //this.lblDefaultSpeed_B6.Location = new System.Drawing.Point(12, 24);
            //this.lblDefaultSpeed_B6.Name = "lblDefaultSpeed_B6";
            //this.lblDefaultSpeed_B6.Size = new System.Drawing.Size(200, 24);
            //this.lblDefaultSpeed_B6.TabIndex = 0;
            //this.lblDefaultSpeed_B6.Text = "默认点胶速度";
            //this.lblDefaultSpeed_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numDefaultSpeed_B6
            // 
            //this.numDefaultSpeed_B6.DecimalPlaces = 2;
            //this.numDefaultSpeed_B6.Increment = new decimal(new int[] {
            //1,
            //0,
            //0,
            //65536});
            //this.numDefaultSpeed_B6.Location = new System.Drawing.Point(212, 24);
            //this.numDefaultSpeed_B6.Maximum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //0});
            //this.numDefaultSpeed_B6.Minimum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //-2147483648});
            //this.numDefaultSpeed_B6.Name = "numDefaultSpeed_B6";
            //this.numDefaultSpeed_B6.Size = new System.Drawing.Size(90, 27);
            //this.numDefaultSpeed_B6.TabIndex = 1;
            //this.numDefaultSpeed_B6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblDefaultZ_B6
            // 
            //this.lblDefaultZ_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblDefaultZ_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblDefaultZ_B6.ForeColor = System.Drawing.Color.Black;
            //this.lblDefaultZ_B6.Location = new System.Drawing.Point(12, 50);
            //this.lblDefaultZ_B6.Name = "lblDefaultZ_B6";
            //this.lblDefaultZ_B6.Size = new System.Drawing.Size(200, 24);
            //this.lblDefaultZ_B6.TabIndex = 2;
            //this.lblDefaultZ_B6.Text = "默认点胶Z（线里填0时用）";
            //this.lblDefaultZ_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numDefaultZ_B6
            // 
            //this.numDefaultZ_B6.DecimalPlaces = 3;
            //this.numDefaultZ_B6.Increment = new decimal(new int[] {
            //1,
            //0,
            //0,
            //65536});
            //this.numDefaultZ_B6.Location = new System.Drawing.Point(212, 50);
            //this.numDefaultZ_B6.Maximum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //0});
            //this.numDefaultZ_B6.Minimum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //-2147483648});
            //this.numDefaultZ_B6.Name = "numDefaultZ_B6";
            //this.numDefaultZ_B6.Size = new System.Drawing.Size(90, 27);
            //this.numDefaultZ_B6.TabIndex = 3;
            //this.numDefaultZ_B6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblPosDev_B6
            // 
            //this.lblPosDev_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblPosDev_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblPosDev_B6.ForeColor = System.Drawing.Color.Black;
            //this.lblPosDev_B6.Location = new System.Drawing.Point(12, 76);
            //this.lblPosDev_B6.Name = "lblPosDev_B6";
            //this.lblPosDev_B6.Size = new System.Drawing.Size(200, 24);
            //this.lblPosDev_B6.TabIndex = 4;
            //this.lblPosDev_B6.Text = "到位允许偏差(mm)";
            //this.lblPosDev_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numPosDev_B6
            // 
            //this.numPosDev_B6.DecimalPlaces = 3;
            //this.numPosDev_B6.Increment = new decimal(new int[] {
            //1,
            //0,
            //0,
            //65536});
            //this.numPosDev_B6.Location = new System.Drawing.Point(212, 76);
            //this.numPosDev_B6.Maximum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //0});
            //this.numPosDev_B6.Minimum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //-2147483648});
            //this.numPosDev_B6.Name = "numPosDev_B6";
            //this.numPosDev_B6.Size = new System.Drawing.Size(90, 27);
            //this.numPosDev_B6.TabIndex = 5;
            //this.numPosDev_B6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblInPosWait_B6
            // 
            //this.lblInPosWait_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblInPosWait_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblInPosWait_B6.ForeColor = System.Drawing.Color.Black;
            //this.lblInPosWait_B6.Location = new System.Drawing.Point(12, 102);
            //this.lblInPosWait_B6.Name = "lblInPosWait_B6";
            //this.lblInPosWait_B6.Size = new System.Drawing.Size(200, 24);
            //this.lblInPosWait_B6.TabIndex = 6;
            //this.lblInPosWait_B6.Text = "到位等待(s)";
            //this.lblInPosWait_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numInPosWait_B6
            // 
            //this.numInPosWait_B6.DecimalPlaces = 3;
            //this.numInPosWait_B6.Increment = new decimal(new int[] {
            //1,
            //0,
            //0,
            //65536});
            //this.numInPosWait_B6.Location = new System.Drawing.Point(212, 102);
            //this.numInPosWait_B6.Maximum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //0});
            //this.numInPosWait_B6.Minimum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //-2147483648});
            //this.numInPosWait_B6.Name = "numInPosWait_B6";
            //this.numInPosWait_B6.Size = new System.Drawing.Size(90, 27);
            //this.numInPosWait_B6.TabIndex = 7;
            //this.numInPosWait_B6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblStepTimeout_B6
            // 
            //this.lblStepTimeout_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblStepTimeout_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblStepTimeout_B6.ForeColor = System.Drawing.Color.Black;
            //this.lblStepTimeout_B6.Location = new System.Drawing.Point(12, 128);
            //this.lblStepTimeout_B6.Name = "lblStepTimeout_B6";
            //this.lblStepTimeout_B6.Size = new System.Drawing.Size(200, 24);
            //this.lblStepTimeout_B6.TabIndex = 8;
            //this.lblStepTimeout_B6.Text = "单步超时(s)";
            //this.lblStepTimeout_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numStepTimeout_B6
            // 
            //this.numStepTimeout_B6.DecimalPlaces = 2;
            //this.numStepTimeout_B6.Increment = new decimal(new int[] {
            //1,
            //0,
            //0,
            //65536});
            //this.numStepTimeout_B6.Location = new System.Drawing.Point(212, 128);
            //this.numStepTimeout_B6.Maximum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //0});
            //this.numStepTimeout_B6.Minimum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //-2147483648});
            //this.numStepTimeout_B6.Name = "numStepTimeout_B6";
            //this.numStepTimeout_B6.Size = new System.Drawing.Size(90, 27);
            //this.numStepTimeout_B6.TabIndex = 9;
            //this.numStepTimeout_B6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblSafeZ_B6
            // 
            //this.lblSafeZ_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblSafeZ_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblSafeZ_B6.ForeColor = System.Drawing.Color.Black;
            //this.lblSafeZ_B6.Location = new System.Drawing.Point(12, 154);
            //this.lblSafeZ_B6.Name = "lblSafeZ_B6";
            //this.lblSafeZ_B6.Size = new System.Drawing.Size(200, 24);
            //this.lblSafeZ_B6.TabIndex = 10;
            //this.lblSafeZ_B6.Text = "安全高度Z（工位 WaitZ）";
            //this.lblSafeZ_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numSafeZ_B6
            // 
            //this.numSafeZ_B6.DecimalPlaces = 3;
            //this.numSafeZ_B6.Increment = new decimal(new int[] {
            //1,
            //0,
            //0,
            //65536});
            //this.numSafeZ_B6.Location = new System.Drawing.Point(212, 154);
            //this.numSafeZ_B6.Maximum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //0});
            //this.numSafeZ_B6.Minimum = new decimal(new int[] {
            //100000,
            //0,
            //0,
            //-2147483648});
            //this.numSafeZ_B6.Name = "numSafeZ_B6";
            //this.numSafeZ_B6.Size = new System.Drawing.Size(90, 27);
            //this.numSafeZ_B6.TabIndex = 11;
            //this.numSafeZ_B6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // chkCheckTaught_B6
            // 
            //this.chkCheckTaught_B6.BackColor = System.Drawing.Color.Transparent;
            //this.chkCheckTaught_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.chkCheckTaught_B6.Location = new System.Drawing.Point(12, 180);
            //this.chkCheckTaught_B6.Name = "chkCheckTaught_B6";
            //this.chkCheckTaught_B6.Size = new System.Drawing.Size(420, 24);
            //this.chkCheckTaught_B6.TabIndex = 12;
            //this.chkCheckTaught_B6.Text = "未示教保护（起点/终点全 0 时拒绝动作）";
            //this.chkCheckTaught_B6.UseVisualStyleBackColor = false;
            // 
            // grpRun_B6
            // 
            //this.grpRun_B6.BackColor = System.Drawing.Color.Transparent;
            //this.grpRun_B6.Controls.Add(this.lblLineNo_B6);
            //this.grpRun_B6.Controls.Add(this.numLineNo_B6);
            //this.grpRun_B6.Controls.Add(this.btnRunOne_B6);
            //this.grpRun_B6.Controls.Add(this.btnRunAll_B6);
            //this.grpRun_B6.Controls.Add(this.btnStop_B6);
            //this.grpRun_B6.Controls.Add(this.btnMoveStart_B6);
            //this.grpRun_B6.Controls.Add(this.btnTakeStart_B6);
            //this.grpRun_B6.Controls.Add(this.btnMoveZ_B6);
            //this.grpRun_B6.Controls.Add(this.btnTakeZ_B6);
            //this.grpRun_B6.Controls.Add(this.btnSave_B6);
            //this.grpRun_B6.Controls.Add(this.btnReload_B6);
            //this.grpRun_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.grpRun_B6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.grpRun_B6.Location = new System.Drawing.Point(12, 590);
            //this.grpRun_B6.Name = "grpRun_B6";
            //this.grpRun_B6.Size = new System.Drawing.Size(460, 98);
            //this.grpRun_B6.TabIndex = 4;
            //this.grpRun_B6.TabStop = false;
            //this.grpRun_B6.Text = "手动点胶 / 示教";
            // 
            // lblLineNo_B6
            // 
            //this.lblLineNo_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblLineNo_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblLineNo_B6.ForeColor = System.Drawing.Color.Black;
            //this.lblLineNo_B6.Location = new System.Drawing.Point(12, 22);
            //this.lblLineNo_B6.Name = "lblLineNo_B6";
            //this.lblLineNo_B6.Size = new System.Drawing.Size(46, 22);
            //this.lblLineNo_B6.TabIndex = 0;
            //this.lblLineNo_B6.Text = "线号";
            //this.lblLineNo_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numLineNo_B6
            // 
            //this.numLineNo_B6.Location = new System.Drawing.Point(56, 20);
            //this.numLineNo_B6.Maximum = new decimal(new int[] {
            //10,
            //0,
            //0,
            //0});
            //this.numLineNo_B6.Minimum = new decimal(new int[] {
            //1,
            //0,
            //0,
            //0});
            //this.numLineNo_B6.Name = "numLineNo_B6";
            //this.numLineNo_B6.Size = new System.Drawing.Size(58, 27);
            //this.numLineNo_B6.TabIndex = 1;
            //this.numLineNo_B6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //this.numLineNo_B6.Value = new decimal(new int[] {
            //1,
            //0,
            //0,
            //0});
            // 
            // btnRunOne_B6
            // 
            //this.btnRunOne_B6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnRunOne_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnRunOne_B6.Location = new System.Drawing.Point(122, 18);
            //this.btnRunOne_B6.Name = "btnRunOne_B6";
            //this.btnRunOne_B6.Size = new System.Drawing.Size(84, 30);
            //this.btnRunOne_B6.TabIndex = 2;
            //this.btnRunOne_B6.Text = "单线点胶";
            //this.btnRunOne_B6.Click += new System.EventHandler(this.btn_RunOne_Click);
            // 
            // btnRunAll_B6
            // 
            //this.btnRunAll_B6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnRunAll_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnRunAll_B6.Location = new System.Drawing.Point(212, 18);
            //this.btnRunAll_B6.Name = "btnRunAll_B6";
            //this.btnRunAll_B6.Size = new System.Drawing.Size(84, 30);
            //this.btnRunAll_B6.TabIndex = 3;
            //this.btnRunAll_B6.Text = "全部点胶";
            //this.btnRunAll_B6.Click += new System.EventHandler(this.btn_RunAll_Click);
            // 
            // btnStop_B6
            // 
            //this.btnStop_B6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnStop_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnStop_B6.Location = new System.Drawing.Point(302, 18);
            //this.btnStop_B6.Name = "btnStop_B6";
            //this.btnStop_B6.Size = new System.Drawing.Size(66, 30);
            //this.btnStop_B6.TabIndex = 4;
            //this.btnStop_B6.Text = "停止";
            //this.btnStop_B6.Click += new System.EventHandler(this.btn_Stop_Click);
            // 
            // btnMoveStart_B6
            // 
            //this.btnMoveStart_B6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnMoveStart_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnMoveStart_B6.Location = new System.Drawing.Point(12, 56);
            //this.btnMoveStart_B6.Name = "btnMoveStart_B6";
            //this.btnMoveStart_B6.Size = new System.Drawing.Size(84, 28);
            //this.btnMoveStart_B6.TabIndex = 5;
            //this.btnMoveStart_B6.Text = "移到起点";
            //this.btnMoveStart_B6.Click += new System.EventHandler(this.btn_MoveStart_Click);
            // 
            // btnTakeStart_B6
            // 
            //this.btnTakeStart_B6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnTakeStart_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnTakeStart_B6.Location = new System.Drawing.Point(102, 56);
            //this.btnTakeStart_B6.Name = "btnTakeStart_B6";
            //this.btnTakeStart_B6.Size = new System.Drawing.Size(100, 28);
            //this.btnTakeStart_B6.TabIndex = 6;
            //this.btnTakeStart_B6.Text = "取当前→起点";
            //this.btnTakeStart_B6.Click += new System.EventHandler(this.btn_TakeStart_Click);
            // 
            // btnMoveZ_B6
            // 
            //this.btnMoveZ_B6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnMoveZ_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnMoveZ_B6.Location = new System.Drawing.Point(208, 56);
            //this.btnMoveZ_B6.Name = "btnMoveZ_B6";
            //this.btnMoveZ_B6.Size = new System.Drawing.Size(88, 28);
            //this.btnMoveZ_B6.TabIndex = 7;
            //this.btnMoveZ_B6.Text = "Z到点胶位";
            //this.btnMoveZ_B6.Click += new System.EventHandler(this.btn_MoveZ_Click);
            // 
            // btnTakeZ_B6
            // 
            //this.btnTakeZ_B6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnTakeZ_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnTakeZ_B6.Location = new System.Drawing.Point(302, 56);
            //this.btnTakeZ_B6.Name = "btnTakeZ_B6";
            //this.btnTakeZ_B6.Size = new System.Drawing.Size(104, 28);
            //this.btnTakeZ_B6.TabIndex = 8;
            //this.btnTakeZ_B6.Text = "取当前→点胶Z";
            //this.btnTakeZ_B6.Click += new System.EventHandler(this.btn_TakeZ_Click);
            // 
            // btnSave_B6
            // 
            //this.btnSave_B6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnSave_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnSave_B6.Location = new System.Drawing.Point(412, 18);
            //this.btnSave_B6.Name = "btnSave_B6";
            //this.btnSave_B6.Size = new System.Drawing.Size(56, 30);
            //this.btnSave_B6.TabIndex = 9;
            //this.btnSave_B6.Text = "保存";
            //this.btnSave_B6.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // btnReload_B6
            // 
            //this.btnReload_B6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnReload_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnReload_B6.Location = new System.Drawing.Point(412, 56);
            //this.btnReload_B6.Name = "btnReload_B6";
            //this.btnReload_B6.Size = new System.Drawing.Size(56, 28);
            //this.btnReload_B6.TabIndex = 10;
            //this.btnReload_B6.Text = "重载";
            //this.btnReload_B6.Click += new System.EventHandler(this.btn_Reload_Click);
            // 
            // grpStat_B6
            // 
            //this.grpStat_B6.BackColor = System.Drawing.Color.Transparent;
            //this.grpStat_B6.Controls.Add(this.lblInitedCap_B6);
            //this.grpStat_B6.Controls.Add(this.lblGroupInited_B6);
            //this.grpStat_B6.Controls.Add(this.lblActiveCap_B6);
            //this.grpStat_B6.Controls.Add(this.lblGroupActive_B6);
            //this.grpStat_B6.Controls.Add(this.lblDoneCap_B6);
            //this.grpStat_B6.Controls.Add(this.lblGroupDone_B6);
            //this.grpStat_B6.Controls.Add(this.lblWarnCap_B6);
            //this.grpStat_B6.Controls.Add(this.lblGroupWarn_B6);
            //this.grpStat_B6.Controls.Add(this.lblPosXCap_B6);
            //this.grpStat_B6.Controls.Add(this.lblPosX_B6);
            //this.grpStat_B6.Controls.Add(this.lblPosYCap_B6);
            //this.grpStat_B6.Controls.Add(this.lblPosY_B6);
            //this.grpStat_B6.Controls.Add(this.lblPosZCap_B6);
            //this.grpStat_B6.Controls.Add(this.lblPosZ_B6);
            //this.grpStat_B6.Controls.Add(this.lblOutGlueCap_B6);
            //this.grpStat_B6.Controls.Add(this.lblOutGlue_B6);
            //this.grpStat_B6.Controls.Add(this.lblStepCap_B6);
            //this.grpStat_B6.Controls.Add(this.lblStep_B6);
            //this.grpStat_B6.Controls.Add(this.lblProgressCap_B6);
            //this.grpStat_B6.Controls.Add(this.lblProgress_B6);
            //this.grpStat_B6.Controls.Add(this.lblResult_B6);
            //this.grpStat_B6.Controls.Add(this.lblMsg_B6);
            //this.grpStat_B6.Controls.Add(this.btnRefresh_B6);
            //this.grpStat_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.grpStat_B6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.grpStat_B6.Location = new System.Drawing.Point(480, 372);
            //this.grpStat_B6.Name = "grpStat_B6";
            //this.grpStat_B6.Size = new System.Drawing.Size(462, 316);
            //this.grpStat_B6.TabIndex = 5;
            //this.grpStat_B6.TabStop = false;
            //this.grpStat_B6.Text = "状态";
            // 
            // lblInitedCap_B6
            // 
            //this.lblInitedCap_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblInitedCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblInitedCap_B6.ForeColor = System.Drawing.Color.Black;
            //this.lblInitedCap_B6.Location = new System.Drawing.Point(12, 24);
            //this.lblInitedCap_B6.Name = "lblInitedCap_B6";
            //this.lblInitedCap_B6.Size = new System.Drawing.Size(120, 22);
            //this.lblInitedCap_B6.TabIndex = 0;
            //this.lblInitedCap_B6.Text = "坐标系 Inited";
            //this.lblInitedCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGroupInited_B6
            // 
            //this.lblGroupInited_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblGroupInited_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblGroupInited_B6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblGroupInited_B6.Location = new System.Drawing.Point(134, 24);
            //this.lblGroupInited_B6.Name = "lblGroupInited_B6";
            //this.lblGroupInited_B6.Size = new System.Drawing.Size(230, 22);
            //this.lblGroupInited_B6.TabIndex = 1;
            //this.lblGroupInited_B6.Text = "—";
            //this.lblGroupInited_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblActiveCap_B6
            // 
            //this.lblActiveCap_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblActiveCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblActiveCap_B6.ForeColor = System.Drawing.Color.Black;
            //this.lblActiveCap_B6.Location = new System.Drawing.Point(12, 50);
            //this.lblActiveCap_B6.Name = "lblActiveCap_B6";
            //this.lblActiveCap_B6.Size = new System.Drawing.Size(120, 22);
            //this.lblActiveCap_B6.TabIndex = 2;
            //this.lblActiveCap_B6.Text = "坐标系 Active";
            //this.lblActiveCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGroupActive_B6
            // 
            //this.lblGroupActive_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblGroupActive_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblGroupActive_B6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblGroupActive_B6.Location = new System.Drawing.Point(134, 50);
            //this.lblGroupActive_B6.Name = "lblGroupActive_B6";
            //this.lblGroupActive_B6.Size = new System.Drawing.Size(230, 22);
            //this.lblGroupActive_B6.TabIndex = 3;
            //this.lblGroupActive_B6.Text = "—";
            //this.lblGroupActive_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDoneCap_B6
            // 
            //this.lblDoneCap_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblDoneCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblDoneCap_B6.ForeColor = System.Drawing.Color.Black;
            //this.lblDoneCap_B6.Location = new System.Drawing.Point(12, 76);
            //this.lblDoneCap_B6.Name = "lblDoneCap_B6";
            //this.lblDoneCap_B6.Size = new System.Drawing.Size(120, 22);
            //this.lblDoneCap_B6.TabIndex = 4;
            //this.lblDoneCap_B6.Text = "坐标系 Done";
            //this.lblDoneCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGroupDone_B6
            // 
            //this.lblGroupDone_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblGroupDone_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblGroupDone_B6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblGroupDone_B6.Location = new System.Drawing.Point(134, 76);
            //this.lblGroupDone_B6.Name = "lblGroupDone_B6";
            //this.lblGroupDone_B6.Size = new System.Drawing.Size(230, 22);
            //this.lblGroupDone_B6.TabIndex = 5;
            //this.lblGroupDone_B6.Text = "—";
            //this.lblGroupDone_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblWarnCap_B6
            // 
            //this.lblWarnCap_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblWarnCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblWarnCap_B6.ForeColor = System.Drawing.Color.Black;
            //this.lblWarnCap_B6.Location = new System.Drawing.Point(12, 102);
            //this.lblWarnCap_B6.Name = "lblWarnCap_B6";
            //this.lblWarnCap_B6.Size = new System.Drawing.Size(120, 22);
            //this.lblWarnCap_B6.TabIndex = 6;
            //this.lblWarnCap_B6.Text = "坐标系 Warning";
            //this.lblWarnCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblGroupWarn_B6
            // 
            //this.lblGroupWarn_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblGroupWarn_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblGroupWarn_B6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblGroupWarn_B6.Location = new System.Drawing.Point(134, 102);
            //this.lblGroupWarn_B6.Name = "lblGroupWarn_B6";
            //this.lblGroupWarn_B6.Size = new System.Drawing.Size(230, 22);
            //this.lblGroupWarn_B6.TabIndex = 7;
            //this.lblGroupWarn_B6.Text = "—";
            //this.lblGroupWarn_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPosXCap_B6
            // 
            //this.lblPosXCap_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblPosXCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblPosXCap_B6.ForeColor = System.Drawing.Color.Black;
            //this.lblPosXCap_B6.Location = new System.Drawing.Point(12, 134);
            //this.lblPosXCap_B6.Name = "lblPosXCap_B6";
            //this.lblPosXCap_B6.Size = new System.Drawing.Size(120, 22);
            //this.lblPosXCap_B6.TabIndex = 8;
            //this.lblPosXCap_B6.Text = "X 轴位置";
            //this.lblPosXCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPosX_B6
            // 
            //this.lblPosX_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblPosX_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblPosX_B6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblPosX_B6.Location = new System.Drawing.Point(134, 134);
            //this.lblPosX_B6.Name = "lblPosX_B6";
            //this.lblPosX_B6.Size = new System.Drawing.Size(230, 22);
            //this.lblPosX_B6.TabIndex = 9;
            //this.lblPosX_B6.Text = "—";
            //this.lblPosX_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPosYCap_B6
            // 
            //this.lblPosYCap_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblPosYCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblPosYCap_B6.ForeColor = System.Drawing.Color.Black;
            //this.lblPosYCap_B6.Location = new System.Drawing.Point(12, 160);
            //this.lblPosYCap_B6.Name = "lblPosYCap_B6";
            //this.lblPosYCap_B6.Size = new System.Drawing.Size(120, 22);
            //this.lblPosYCap_B6.TabIndex = 10;
            //this.lblPosYCap_B6.Text = "Y 轴位置";
            //this.lblPosYCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPosY_B6
            // 
            //this.lblPosY_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblPosY_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblPosY_B6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblPosY_B6.Location = new System.Drawing.Point(134, 160);
            //this.lblPosY_B6.Name = "lblPosY_B6";
            //this.lblPosY_B6.Size = new System.Drawing.Size(230, 22);
            //this.lblPosY_B6.TabIndex = 11;
            //this.lblPosY_B6.Text = "—";
            //this.lblPosY_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPosZCap_B6
            // 
            //this.lblPosZCap_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblPosZCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblPosZCap_B6.ForeColor = System.Drawing.Color.Black;
            //this.lblPosZCap_B6.Location = new System.Drawing.Point(12, 186);
            //this.lblPosZCap_B6.Name = "lblPosZCap_B6";
            //this.lblPosZCap_B6.Size = new System.Drawing.Size(120, 22);
            //this.lblPosZCap_B6.TabIndex = 12;
            //this.lblPosZCap_B6.Text = "Z 轴位置";
            //this.lblPosZCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPosZ_B6
            // 
            //this.lblPosZ_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblPosZ_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblPosZ_B6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblPosZ_B6.Location = new System.Drawing.Point(134, 186);
            //this.lblPosZ_B6.Name = "lblPosZ_B6";
            //this.lblPosZ_B6.Size = new System.Drawing.Size(230, 22);
            //this.lblPosZ_B6.TabIndex = 13;
            //this.lblPosZ_B6.Text = "—";
            //this.lblPosZ_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblOutGlueCap_B6
            // 
            //this.lblOutGlueCap_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblOutGlueCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblOutGlueCap_B6.ForeColor = System.Drawing.Color.Black;
            //this.lblOutGlueCap_B6.Location = new System.Drawing.Point(12, 212);
            //this.lblOutGlueCap_B6.Name = "lblOutGlueCap_B6";
            //this.lblOutGlueCap_B6.Size = new System.Drawing.Size(120, 22);
            //this.lblOutGlueCap_B6.TabIndex = 14;
            //this.lblOutGlueCap_B6.Text = "出胶输出";
            //this.lblOutGlueCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblOutGlue_B6
            // 
            //this.lblOutGlue_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblOutGlue_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblOutGlue_B6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblOutGlue_B6.Location = new System.Drawing.Point(134, 212);
            //this.lblOutGlue_B6.Name = "lblOutGlue_B6";
            //this.lblOutGlue_B6.Size = new System.Drawing.Size(230, 22);
            //this.lblOutGlue_B6.TabIndex = 15;
            //this.lblOutGlue_B6.Text = "—";
            //this.lblOutGlue_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStepCap_B6
            // 
            //this.lblStepCap_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblStepCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblStepCap_B6.ForeColor = System.Drawing.Color.Black;
            //this.lblStepCap_B6.Location = new System.Drawing.Point(12, 244);
            //this.lblStepCap_B6.Name = "lblStepCap_B6";
            //this.lblStepCap_B6.Size = new System.Drawing.Size(120, 22);
            //this.lblStepCap_B6.TabIndex = 16;
            //this.lblStepCap_B6.Text = "当前步骤";
            //this.lblStepCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStep_B6
            // 
            //this.lblStep_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblStep_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblStep_B6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblStep_B6.Location = new System.Drawing.Point(134, 244);
            //this.lblStep_B6.Name = "lblStep_B6";
            //this.lblStep_B6.Size = new System.Drawing.Size(230, 22);
            //this.lblStep_B6.TabIndex = 17;
            //this.lblStep_B6.Text = "—";
            //this.lblStep_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblProgressCap_B6
            // 
            //this.lblProgressCap_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblProgressCap_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblProgressCap_B6.ForeColor = System.Drawing.Color.Black;
            //this.lblProgressCap_B6.Location = new System.Drawing.Point(12, 270);
            //this.lblProgressCap_B6.Name = "lblProgressCap_B6";
            //this.lblProgressCap_B6.Size = new System.Drawing.Size(120, 22);
            //this.lblProgressCap_B6.TabIndex = 18;
            //this.lblProgressCap_B6.Text = "进度";
            //this.lblProgressCap_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblProgress_B6
            // 
            //this.lblProgress_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblProgress_B6.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            //this.lblProgress_B6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            //this.lblProgress_B6.Location = new System.Drawing.Point(134, 270);
            //this.lblProgress_B6.Name = "lblProgress_B6";
            //this.lblProgress_B6.Size = new System.Drawing.Size(230, 22);
            //this.lblProgress_B6.TabIndex = 19;
            //this.lblProgress_B6.Text = "—";
            //this.lblProgress_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblResult_B6
            // 
            //this.lblResult_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblResult_B6.Font = new System.Drawing.Font("微软雅黑", 10F, System.Drawing.FontStyle.Bold);
            //this.lblResult_B6.ForeColor = System.Drawing.Color.Gray;
            //this.lblResult_B6.Location = new System.Drawing.Point(12, 296);
            //this.lblResult_B6.Name = "lblResult_B6";
            //this.lblResult_B6.Size = new System.Drawing.Size(70, 22);
            //this.lblResult_B6.TabIndex = 20;
            //this.lblResult_B6.Text = "—";
            //this.lblResult_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMsg_B6
            // 
            //this.lblMsg_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblMsg_B6.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            //this.lblMsg_B6.ForeColor = System.Drawing.Color.DimGray;
            //this.lblMsg_B6.Location = new System.Drawing.Point(84, 296);
            //this.lblMsg_B6.Name = "lblMsg_B6";
            //this.lblMsg_B6.Size = new System.Drawing.Size(370, 22);
            //this.lblMsg_B6.TabIndex = 21;
            //this.lblMsg_B6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnRefresh_B6
            // 
            //this.btnRefresh_B6.FlatStyle = System.Windows.Forms.FlatStyle.System;
            //this.btnRefresh_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.btnRefresh_B6.Location = new System.Drawing.Point(390, 292);
            //this.btnRefresh_B6.Name = "btnRefresh_B6";
            //this.btnRefresh_B6.Size = new System.Drawing.Size(60, 26);
            //this.btnRefresh_B6.TabIndex = 22;
            //this.btnRefresh_B6.Text = "刷新";
            //this.btnRefresh_B6.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // pnlAxis_B6
            // 
            //this.pnlAxis_B6.BackColor = System.Drawing.Color.White;
            //this.pnlAxis_B6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            //this.pnlAxis_B6.Controls.Add(this.lblAxisPlaceholder_B6);
            //this.pnlAxis_B6.Location = new System.Drawing.Point(952, 62);
            //this.pnlAxis_B6.Name = "pnlAxis_B6";
            //this.pnlAxis_B6.Size = new System.Drawing.Size(330, 626);
            //this.pnlAxis_B6.TabIndex = 6;
            // 
            // lblAxisPlaceholder_B6
            // 
            //this.lblAxisPlaceholder_B6.BackColor = System.Drawing.Color.Transparent;
            //this.lblAxisPlaceholder_B6.Dock = System.Windows.Forms.DockStyle.Fill;
            //this.lblAxisPlaceholder_B6.Font = new System.Drawing.Font("微软雅黑", 9F);
            //this.lblAxisPlaceholder_B6.ForeColor = System.Drawing.Color.Gray;
            //this.lblAxisPlaceholder_B6.Location = new System.Drawing.Point(0, 0);
            //this.lblAxisPlaceholder_B6.Name = "lblAxisPlaceholder_B6";
            //this.lblAxisPlaceholder_B6.Size = new System.Drawing.Size(328, 624);
            //this.lblAxisPlaceholder_B6.TabIndex = 0;
            //this.lblAxisPlaceholder_B6.Text = "此处运行期嵌入本工位 4 支轴的\r\n使能 / Jog / 绝对定位窗口";
            //this.lblAxisPlaceholder_B6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabPage_DispenseTest
            // 
            this.tabPage_DispenseTest.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(237)))), ((int)(((byte)(254)))));
            this.tabPage_DispenseTest.Controls.Add(this.lblTitle_T);
            this.tabPage_DispenseTest.Controls.Add(this.lblHint_T);
            this.tabPage_DispenseTest.Controls.Add(this.grpSel_T);
            this.tabPage_DispenseTest.Controls.Add(this.grpGroup_T);
            this.tabPage_DispenseTest.Controls.Add(this.grpPos_T);
            this.tabPage_DispenseTest.Controls.Add(this.grpMove_T);
            this.tabPage_DispenseTest.Controls.Add(this.grpRun_T);
            this.tabPage_DispenseTest.Controls.Add(this.grpLog_T);
            this.tabPage_DispenseTest.Location = new System.Drawing.Point(4, 33);
            this.tabPage_DispenseTest.Name = "tabPage_DispenseTest";
            this.tabPage_DispenseTest.Size = new System.Drawing.Size(1312, 723);
            this.tabPage_DispenseTest.TabIndex = 3;
            this.tabPage_DispenseTest.Text = "坐标系测试";
            // 
            // lblTitle_T
            // 
            this.lblTitle_T.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle_T.Font = new System.Drawing.Font("微软雅黑", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle_T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.lblTitle_T.Location = new System.Drawing.Point(12, 8);
            this.lblTitle_T.Name = "lblTitle_T";
            this.lblTitle_T.Size = new System.Drawing.Size(900, 26);
            this.lblTitle_T.TabIndex = 0;
            this.lblTitle_T.Text = "点胶坐标系 —— 三工位临时测试";
            this.lblTitle_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHint_T
            // 
            this.lblHint_T.BackColor = System.Drawing.Color.Transparent;
            this.lblHint_T.Font = new System.Drawing.Font("微软雅黑", 8.5F);
            this.lblHint_T.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint_T.Location = new System.Drawing.Point(12, 36);
            this.lblHint_T.Name = "lblHint_T";
            this.lblHint_T.Size = new System.Drawing.Size(900, 20);
            this.lblHint_T.TabIndex = 1;
            //===== 2026-12-19 修改：三个工位参数页已删除，提示语去掉“参数请在【点胶参数】页里改”（旧行保留在下面注释里）=====
            //this.lblHint_T.Text = "只做动作与状态验证，参数请在【点胶参数】页里改；测试前请确认针头下方无障碍物、已回零。";
            this.lblHint_T.Text = "只做动作与状态验证（参数读各工位点胶参数文件）；测试前请确认针头下方无障碍物、已回零。";
            this.lblHint_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpSel_T
            // 
            this.grpSel_T.BackColor = System.Drawing.Color.Transparent;
            this.grpSel_T.Controls.Add(this.rdoA3_T);
            this.grpSel_T.Controls.Add(this.rdoA6_T);
            this.grpSel_T.Controls.Add(this.rdoB6_T);
            this.grpSel_T.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpSel_T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.grpSel_T.Location = new System.Drawing.Point(12, 62);
            this.grpSel_T.Name = "grpSel_T";
            this.grpSel_T.Size = new System.Drawing.Size(300, 98);
            this.grpSel_T.TabIndex = 2;
            this.grpSel_T.TabStop = false;
            this.grpSel_T.Text = "工位";
            // 
            // rdoA3_T
            // 
            this.rdoA3_T.AutoSize = true;
            this.rdoA3_T.BackColor = System.Drawing.Color.Transparent;
            this.rdoA3_T.Checked = true;
            this.rdoA3_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.rdoA3_T.Location = new System.Drawing.Point(12, 22);
            this.rdoA3_T.Name = "rdoA3_T";
            this.rdoA3_T.Size = new System.Drawing.Size(267, 24);
            this.rdoA3_T.TabIndex = 0;
            this.rdoA3_T.TabStop = true;
            this.rdoA3_T.Text = "A3 左下层涂脂（YKGroupA3 / 1）";
            this.rdoA3_T.UseVisualStyleBackColor = false;
            this.rdoA3_T.CheckedChanged += new System.EventHandler(this.rdoA3_CheckedChanged);
            // 
            // rdoA6_T
            // 
            this.rdoA6_T.AutoSize = true;
            this.rdoA6_T.BackColor = System.Drawing.Color.Transparent;
            this.rdoA6_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.rdoA6_T.Location = new System.Drawing.Point(12, 48);
            this.rdoA6_T.Name = "rdoA6_T";
            this.rdoA6_T.Size = new System.Drawing.Size(267, 24);
            this.rdoA6_T.TabIndex = 1;
            this.rdoA6_T.Text = "A6 左上层涂脂（YKGroupA6 / 2）";
            this.rdoA6_T.UseVisualStyleBackColor = false;
            this.rdoA6_T.CheckedChanged += new System.EventHandler(this.rdoA6_CheckedChanged);
            // 
            // rdoB6_T
            // 
            this.rdoB6_T.AutoSize = true;
            this.rdoB6_T.BackColor = System.Drawing.Color.Transparent;
            this.rdoB6_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.rdoB6_T.Location = new System.Drawing.Point(12, 74);
            this.rdoB6_T.Name = "rdoB6_T";
            this.rdoB6_T.Size = new System.Drawing.Size(233, 24);
            this.rdoB6_T.TabIndex = 2;
            this.rdoB6_T.Text = "B6 右点胶（YKGroupB6 / 3）";
            this.rdoB6_T.UseVisualStyleBackColor = false;
            this.rdoB6_T.CheckedChanged += new System.EventHandler(this.rdoB6_CheckedChanged);
            // 
            // grpGroup_T
            // 
            this.grpGroup_T.BackColor = System.Drawing.Color.Transparent;
            this.grpGroup_T.Controls.Add(this.lblInitedCap_T);
            this.grpGroup_T.Controls.Add(this.lblInited_T);
            this.grpGroup_T.Controls.Add(this.lblActiveCap_T);
            this.grpGroup_T.Controls.Add(this.lblActive_T);
            this.grpGroup_T.Controls.Add(this.lblDoneCap_T);
            this.grpGroup_T.Controls.Add(this.lblDone_T);
            this.grpGroup_T.Controls.Add(this.lblWarnCap_T);
            this.grpGroup_T.Controls.Add(this.lblWarn_T);
            this.grpGroup_T.Controls.Add(this.lblBindCap_T);
            this.grpGroup_T.Controls.Add(this.lblAxisBind_T);
            this.grpGroup_T.Controls.Add(this.btnInit_T);
            this.grpGroup_T.Controls.Add(this.btnDeInit_T);
            this.grpGroup_T.Controls.Add(this.btnStopGroup_T);
            this.grpGroup_T.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpGroup_T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.grpGroup_T.Location = new System.Drawing.Point(324, 62);
            this.grpGroup_T.Name = "grpGroup_T";
            this.grpGroup_T.Size = new System.Drawing.Size(560, 200);
            this.grpGroup_T.TabIndex = 3;
            this.grpGroup_T.TabStop = false;
            this.grpGroup_T.Text = "坐标系状态";
            // 
            // lblInitedCap_T
            // 
            this.lblInitedCap_T.BackColor = System.Drawing.Color.Transparent;
            this.lblInitedCap_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblInitedCap_T.ForeColor = System.Drawing.Color.Black;
            this.lblInitedCap_T.Location = new System.Drawing.Point(12, 24);
            this.lblInitedCap_T.Name = "lblInitedCap_T";
            this.lblInitedCap_T.Size = new System.Drawing.Size(130, 22);
            this.lblInitedCap_T.TabIndex = 0;
            this.lblInitedCap_T.Text = "Inited（初始化）";
            this.lblInitedCap_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblInited_T
            // 
            this.lblInited_T.BackColor = System.Drawing.Color.Transparent;
            this.lblInited_T.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblInited_T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.lblInited_T.Location = new System.Drawing.Point(144, 24);
            this.lblInited_T.Name = "lblInited_T";
            this.lblInited_T.Size = new System.Drawing.Size(260, 22);
            this.lblInited_T.TabIndex = 1;
            this.lblInited_T.Text = "—";
            this.lblInited_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblActiveCap_T
            // 
            this.lblActiveCap_T.BackColor = System.Drawing.Color.Transparent;
            this.lblActiveCap_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblActiveCap_T.ForeColor = System.Drawing.Color.Black;
            this.lblActiveCap_T.Location = new System.Drawing.Point(12, 50);
            this.lblActiveCap_T.Name = "lblActiveCap_T";
            this.lblActiveCap_T.Size = new System.Drawing.Size(130, 22);
            this.lblActiveCap_T.TabIndex = 2;
            this.lblActiveCap_T.Text = "Active（运动中）";
            this.lblActiveCap_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblActive_T
            // 
            this.lblActive_T.BackColor = System.Drawing.Color.Transparent;
            this.lblActive_T.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblActive_T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.lblActive_T.Location = new System.Drawing.Point(144, 50);
            this.lblActive_T.Name = "lblActive_T";
            this.lblActive_T.Size = new System.Drawing.Size(260, 22);
            this.lblActive_T.TabIndex = 3;
            this.lblActive_T.Text = "—";
            this.lblActive_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDoneCap_T
            // 
            this.lblDoneCap_T.BackColor = System.Drawing.Color.Transparent;
            this.lblDoneCap_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblDoneCap_T.ForeColor = System.Drawing.Color.Black;
            this.lblDoneCap_T.Location = new System.Drawing.Point(12, 76);
            this.lblDoneCap_T.Name = "lblDoneCap_T";
            this.lblDoneCap_T.Size = new System.Drawing.Size(130, 22);
            this.lblDoneCap_T.TabIndex = 4;
            this.lblDoneCap_T.Text = "Done（指令完成）";
            this.lblDoneCap_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblDone_T
            // 
            this.lblDone_T.BackColor = System.Drawing.Color.Transparent;
            this.lblDone_T.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblDone_T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.lblDone_T.Location = new System.Drawing.Point(144, 76);
            this.lblDone_T.Name = "lblDone_T";
            this.lblDone_T.Size = new System.Drawing.Size(260, 22);
            this.lblDone_T.TabIndex = 5;
            this.lblDone_T.Text = "—";
            this.lblDone_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblWarnCap_T
            // 
            this.lblWarnCap_T.BackColor = System.Drawing.Color.Transparent;
            this.lblWarnCap_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblWarnCap_T.ForeColor = System.Drawing.Color.Black;
            this.lblWarnCap_T.Location = new System.Drawing.Point(12, 102);
            this.lblWarnCap_T.Name = "lblWarnCap_T";
            this.lblWarnCap_T.Size = new System.Drawing.Size(130, 22);
            this.lblWarnCap_T.TabIndex = 6;
            this.lblWarnCap_T.Text = "Warning（报警）";
            this.lblWarnCap_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblWarn_T
            // 
            this.lblWarn_T.BackColor = System.Drawing.Color.Transparent;
            this.lblWarn_T.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblWarn_T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.lblWarn_T.Location = new System.Drawing.Point(144, 102);
            this.lblWarn_T.Name = "lblWarn_T";
            this.lblWarn_T.Size = new System.Drawing.Size(260, 22);
            this.lblWarn_T.TabIndex = 7;
            this.lblWarn_T.Text = "—";
            this.lblWarn_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblBindCap_T
            // 
            this.lblBindCap_T.BackColor = System.Drawing.Color.Transparent;
            this.lblBindCap_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblBindCap_T.ForeColor = System.Drawing.Color.Black;
            this.lblBindCap_T.Location = new System.Drawing.Point(12, 128);
            this.lblBindCap_T.Name = "lblBindCap_T";
            this.lblBindCap_T.Size = new System.Drawing.Size(130, 22);
            this.lblBindCap_T.TabIndex = 8;
            this.lblBindCap_T.Text = "轴号绑定";
            this.lblBindCap_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblAxisBind_T
            // 
            this.lblAxisBind_T.BackColor = System.Drawing.Color.Transparent;
            this.lblAxisBind_T.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblAxisBind_T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.lblAxisBind_T.Location = new System.Drawing.Point(144, 128);
            this.lblAxisBind_T.Name = "lblAxisBind_T";
            this.lblAxisBind_T.Size = new System.Drawing.Size(260, 22);
            this.lblAxisBind_T.TabIndex = 9;
            this.lblAxisBind_T.Text = "—";
            this.lblAxisBind_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnInit_T
            // 
            this.btnInit_T.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnInit_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnInit_T.Location = new System.Drawing.Point(12, 156);
            this.btnInit_T.Name = "btnInit_T";
            this.btnInit_T.Size = new System.Drawing.Size(110, 30);
            this.btnInit_T.TabIndex = 10;
            this.btnInit_T.Text = "初始化坐标系";
            this.btnInit_T.Click += new System.EventHandler(this.btn_InitGroup_Click);
            // 
            // btnDeInit_T
            // 
            this.btnDeInit_T.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnDeInit_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnDeInit_T.Location = new System.Drawing.Point(128, 156);
            this.btnDeInit_T.Name = "btnDeInit_T";
            this.btnDeInit_T.Size = new System.Drawing.Size(110, 30);
            this.btnDeInit_T.TabIndex = 11;
            this.btnDeInit_T.Text = "释放坐标系";
            this.btnDeInit_T.Click += new System.EventHandler(this.btn_DeInitGroup_Click);
            // 
            // btnStopGroup_T
            // 
            this.btnStopGroup_T.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnStopGroup_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnStopGroup_T.Location = new System.Drawing.Point(244, 156);
            this.btnStopGroup_T.Name = "btnStopGroup_T";
            this.btnStopGroup_T.Size = new System.Drawing.Size(100, 30);
            this.btnStopGroup_T.TabIndex = 12;
            this.btnStopGroup_T.Text = "停止运动";
            this.btnStopGroup_T.Click += new System.EventHandler(this.btn_StopGroup_Click);
            // 
            // grpPos_T
            // 
            this.grpPos_T.BackColor = System.Drawing.Color.Transparent;
            this.grpPos_T.Controls.Add(this.lblXCap_T);
            this.grpPos_T.Controls.Add(this.lblPosX_T);
            this.grpPos_T.Controls.Add(this.lblYCap_T);
            this.grpPos_T.Controls.Add(this.lblPosY_T);
            this.grpPos_T.Controls.Add(this.lblZCap_T);
            this.grpPos_T.Controls.Add(this.lblPosZ_T);
            this.grpPos_T.Controls.Add(this.lblOutCap_T);
            this.grpPos_T.Controls.Add(this.lblOut_T);
            this.grpPos_T.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpPos_T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.grpPos_T.Location = new System.Drawing.Point(12, 160);
            this.grpPos_T.Name = "grpPos_T";
            this.grpPos_T.Size = new System.Drawing.Size(300, 150);
            this.grpPos_T.TabIndex = 4;
            this.grpPos_T.TabStop = false;
            this.grpPos_T.Text = "当前轴位置 / 出胶输出";
            // 
            // lblXCap_T
            // 
            this.lblXCap_T.BackColor = System.Drawing.Color.Transparent;
            this.lblXCap_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblXCap_T.ForeColor = System.Drawing.Color.Black;
            this.lblXCap_T.Location = new System.Drawing.Point(12, 24);
            this.lblXCap_T.Name = "lblXCap_T";
            this.lblXCap_T.Size = new System.Drawing.Size(130, 22);
            this.lblXCap_T.TabIndex = 0;
            this.lblXCap_T.Text = "X";
            this.lblXCap_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPosX_T
            // 
            this.lblPosX_T.BackColor = System.Drawing.Color.Transparent;
            this.lblPosX_T.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblPosX_T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.lblPosX_T.Location = new System.Drawing.Point(144, 24);
            this.lblPosX_T.Name = "lblPosX_T";
            this.lblPosX_T.Size = new System.Drawing.Size(260, 22);
            this.lblPosX_T.TabIndex = 1;
            this.lblPosX_T.Text = "—";
            this.lblPosX_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblYCap_T
            // 
            this.lblYCap_T.BackColor = System.Drawing.Color.Transparent;
            this.lblYCap_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblYCap_T.ForeColor = System.Drawing.Color.Black;
            this.lblYCap_T.Location = new System.Drawing.Point(12, 50);
            this.lblYCap_T.Name = "lblYCap_T";
            this.lblYCap_T.Size = new System.Drawing.Size(130, 22);
            this.lblYCap_T.TabIndex = 2;
            this.lblYCap_T.Text = "Y";
            this.lblYCap_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPosY_T
            // 
            this.lblPosY_T.BackColor = System.Drawing.Color.Transparent;
            this.lblPosY_T.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblPosY_T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.lblPosY_T.Location = new System.Drawing.Point(144, 50);
            this.lblPosY_T.Name = "lblPosY_T";
            this.lblPosY_T.Size = new System.Drawing.Size(260, 22);
            this.lblPosY_T.TabIndex = 3;
            this.lblPosY_T.Text = "—";
            this.lblPosY_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblZCap_T
            // 
            this.lblZCap_T.BackColor = System.Drawing.Color.Transparent;
            this.lblZCap_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblZCap_T.ForeColor = System.Drawing.Color.Black;
            this.lblZCap_T.Location = new System.Drawing.Point(12, 76);
            this.lblZCap_T.Name = "lblZCap_T";
            this.lblZCap_T.Size = new System.Drawing.Size(130, 22);
            this.lblZCap_T.TabIndex = 4;
            this.lblZCap_T.Text = "Z";
            this.lblZCap_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPosZ_T
            // 
            this.lblPosZ_T.BackColor = System.Drawing.Color.Transparent;
            this.lblPosZ_T.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblPosZ_T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.lblPosZ_T.Location = new System.Drawing.Point(144, 76);
            this.lblPosZ_T.Name = "lblPosZ_T";
            this.lblPosZ_T.Size = new System.Drawing.Size(260, 22);
            this.lblPosZ_T.TabIndex = 5;
            this.lblPosZ_T.Text = "—";
            this.lblPosZ_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblOutCap_T
            // 
            this.lblOutCap_T.BackColor = System.Drawing.Color.Transparent;
            this.lblOutCap_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblOutCap_T.ForeColor = System.Drawing.Color.Black;
            this.lblOutCap_T.Location = new System.Drawing.Point(12, 102);
            this.lblOutCap_T.Name = "lblOutCap_T";
            this.lblOutCap_T.Size = new System.Drawing.Size(130, 22);
            this.lblOutCap_T.TabIndex = 6;
            this.lblOutCap_T.Text = "出胶输出";
            this.lblOutCap_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblOut_T
            // 
            this.lblOut_T.BackColor = System.Drawing.Color.Transparent;
            this.lblOut_T.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.lblOut_T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.lblOut_T.Location = new System.Drawing.Point(144, 102);
            this.lblOut_T.Name = "lblOut_T";
            this.lblOut_T.Size = new System.Drawing.Size(260, 22);
            this.lblOut_T.TabIndex = 7;
            this.lblOut_T.Text = "—";
            this.lblOut_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpMove_T
            // 
            this.grpMove_T.BackColor = System.Drawing.Color.Transparent;
            this.grpMove_T.Controls.Add(this.lblMoveX_T);
            this.grpMove_T.Controls.Add(this.numX_T);
            this.grpMove_T.Controls.Add(this.lblMoveY_T);
            this.grpMove_T.Controls.Add(this.numY_T);
            this.grpMove_T.Controls.Add(this.lblMoveZ_T);
            this.grpMove_T.Controls.Add(this.numZ_T);
            this.grpMove_T.Controls.Add(this.btnMovePoint_T);
            this.grpMove_T.Controls.Add(this.btnSafeZ_T);
            this.grpMove_T.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpMove_T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.grpMove_T.Location = new System.Drawing.Point(12, 320);
            this.grpMove_T.Name = "grpMove_T";
            this.grpMove_T.Size = new System.Drawing.Size(560, 120);
            this.grpMove_T.TabIndex = 5;
            this.grpMove_T.TabStop = false;
            this.grpMove_T.Text = "坐标系定位测试（走一个点）";
            // 
            // lblMoveX_T
            // 
            this.lblMoveX_T.BackColor = System.Drawing.Color.Transparent;
            this.lblMoveX_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblMoveX_T.ForeColor = System.Drawing.Color.Black;
            this.lblMoveX_T.Location = new System.Drawing.Point(12, 26);
            this.lblMoveX_T.Name = "lblMoveX_T";
            this.lblMoveX_T.Size = new System.Drawing.Size(20, 22);
            this.lblMoveX_T.TabIndex = 0;
            this.lblMoveX_T.Text = "X";
            this.lblMoveX_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numX_T
            // 
            this.numX_T.DecimalPlaces = 3;
            this.numX_T.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numX_T.Location = new System.Drawing.Point(34, 24);
            this.numX_T.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numX_T.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            -2147483648});
            this.numX_T.Name = "numX_T";
            this.numX_T.Size = new System.Drawing.Size(118, 27);
            this.numX_T.TabIndex = 1;
            this.numX_T.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblMoveY_T
            // 
            this.lblMoveY_T.BackColor = System.Drawing.Color.Transparent;
            this.lblMoveY_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblMoveY_T.ForeColor = System.Drawing.Color.Black;
            this.lblMoveY_T.Location = new System.Drawing.Point(160, 26);
            this.lblMoveY_T.Name = "lblMoveY_T";
            this.lblMoveY_T.Size = new System.Drawing.Size(20, 22);
            this.lblMoveY_T.TabIndex = 2;
            this.lblMoveY_T.Text = "Y";
            this.lblMoveY_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numY_T
            // 
            this.numY_T.DecimalPlaces = 3;
            this.numY_T.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numY_T.Location = new System.Drawing.Point(182, 24);
            this.numY_T.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numY_T.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            -2147483648});
            this.numY_T.Name = "numY_T";
            this.numY_T.Size = new System.Drawing.Size(118, 27);
            this.numY_T.TabIndex = 3;
            this.numY_T.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblMoveZ_T
            // 
            this.lblMoveZ_T.BackColor = System.Drawing.Color.Transparent;
            this.lblMoveZ_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblMoveZ_T.ForeColor = System.Drawing.Color.Black;
            this.lblMoveZ_T.Location = new System.Drawing.Point(308, 26);
            this.lblMoveZ_T.Name = "lblMoveZ_T";
            this.lblMoveZ_T.Size = new System.Drawing.Size(20, 22);
            this.lblMoveZ_T.TabIndex = 4;
            this.lblMoveZ_T.Text = "Z";
            this.lblMoveZ_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numZ_T
            // 
            this.numZ_T.DecimalPlaces = 3;
            this.numZ_T.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numZ_T.Location = new System.Drawing.Point(330, 24);
            this.numZ_T.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numZ_T.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            -2147483648});
            this.numZ_T.Name = "numZ_T";
            this.numZ_T.Size = new System.Drawing.Size(118, 27);
            this.numZ_T.TabIndex = 5;
            this.numZ_T.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btnMovePoint_T
            // 
            this.btnMovePoint_T.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnMovePoint_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnMovePoint_T.Location = new System.Drawing.Point(12, 62);
            this.btnMovePoint_T.Name = "btnMovePoint_T";
            this.btnMovePoint_T.Size = new System.Drawing.Size(150, 30);
            this.btnMovePoint_T.TabIndex = 6;
            this.btnMovePoint_T.Text = "走这个点（坐标系）";
            this.btnMovePoint_T.Click += new System.EventHandler(this.btn_MovePoint_Click);
            // 
            // btnSafeZ_T
            // 
            this.btnSafeZ_T.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnSafeZ_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnSafeZ_T.Location = new System.Drawing.Point(172, 62);
            this.btnSafeZ_T.Name = "btnSafeZ_T";
            this.btnSafeZ_T.Size = new System.Drawing.Size(130, 30);
            this.btnSafeZ_T.TabIndex = 7;
            this.btnSafeZ_T.Text = "Z 抬到安全高度";
            this.btnSafeZ_T.Click += new System.EventHandler(this.btn_RaiseZ_Click);
            // 
            // grpRun_T
            // 
            this.grpRun_T.BackColor = System.Drawing.Color.Transparent;
            this.grpRun_T.Controls.Add(this.lblLineNo_T);
            this.grpRun_T.Controls.Add(this.numLineNo_T);
            this.grpRun_T.Controls.Add(this.btnRunOne_T);
            this.grpRun_T.Controls.Add(this.btnStopRun_T);
            this.grpRun_T.Controls.Add(this.lblStep_T);
            this.grpRun_T.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpRun_T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.grpRun_T.Location = new System.Drawing.Point(12, 450);
            this.grpRun_T.Name = "grpRun_T";
            this.grpRun_T.Size = new System.Drawing.Size(560, 110);
            this.grpRun_T.TabIndex = 6;
            this.grpRun_T.TabStop = false;
            this.grpRun_T.Text = "点胶流程测试（走一条线，含开关胶）";
            // 
            // lblLineNo_T
            // 
            this.lblLineNo_T.BackColor = System.Drawing.Color.Transparent;
            this.lblLineNo_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblLineNo_T.ForeColor = System.Drawing.Color.Black;
            this.lblLineNo_T.Location = new System.Drawing.Point(12, 26);
            this.lblLineNo_T.Name = "lblLineNo_T";
            this.lblLineNo_T.Size = new System.Drawing.Size(46, 22);
            this.lblLineNo_T.TabIndex = 0;
            this.lblLineNo_T.Text = "线号";
            this.lblLineNo_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numLineNo_T
            // 
            this.numLineNo_T.Location = new System.Drawing.Point(58, 24);
            this.numLineNo_T.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numLineNo_T.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numLineNo_T.Name = "numLineNo_T";
            this.numLineNo_T.Size = new System.Drawing.Size(58, 27);
            this.numLineNo_T.TabIndex = 1;
            this.numLineNo_T.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numLineNo_T.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnRunOne_T
            // 
            this.btnRunOne_T.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnRunOne_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnRunOne_T.Location = new System.Drawing.Point(126, 22);
            this.btnRunOne_T.Name = "btnRunOne_T";
            this.btnRunOne_T.Size = new System.Drawing.Size(90, 30);
            this.btnRunOne_T.TabIndex = 2;
            this.btnRunOne_T.Text = "单线点胶";
            this.btnRunOne_T.Click += new System.EventHandler(this.btn_RunOneLine_Click);
            // 
            // btnStopRun_T
            // 
            this.btnStopRun_T.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnStopRun_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.btnStopRun_T.Location = new System.Drawing.Point(222, 22);
            this.btnStopRun_T.Name = "btnStopRun_T";
            this.btnStopRun_T.Size = new System.Drawing.Size(140, 30);
            this.btnStopRun_T.TabIndex = 3;
            this.btnStopRun_T.Text = "停止（关胶+抬Z）";
            this.btnStopRun_T.Click += new System.EventHandler(this.btn_StopRun_Click);
            // 
            // lblStep_T
            // 
            this.lblStep_T.BackColor = System.Drawing.Color.Transparent;
            this.lblStep_T.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.lblStep_T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.lblStep_T.Location = new System.Drawing.Point(12, 66);
            this.lblStep_T.Name = "lblStep_T";
            this.lblStep_T.Size = new System.Drawing.Size(530, 22);
            this.lblStep_T.TabIndex = 4;
            this.lblStep_T.Text = "步骤：空闲";
            this.lblStep_T.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // grpLog_T
            // 
            this.grpLog_T.BackColor = System.Drawing.Color.Transparent;
            this.grpLog_T.Controls.Add(this.txtLog_T);
            this.grpLog_T.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.grpLog_T.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(51)))), ((int)(((byte)(102)))));
            this.grpLog_T.Location = new System.Drawing.Point(584, 274);
            this.grpLog_T.Name = "grpLog_T";
            this.grpLog_T.Size = new System.Drawing.Size(690, 286);
            this.grpLog_T.TabIndex = 7;
            this.grpLog_T.TabStop = false;
            this.grpLog_T.Text = "调试日志";
            // 
            // txtLog_T
            // 
            this.txtLog_T.BackColor = System.Drawing.Color.White;
            this.txtLog_T.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLog_T.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtLog_T.Location = new System.Drawing.Point(3, 23);
            this.txtLog_T.Multiline = true;
            this.txtLog_T.Name = "txtLog_T";
            this.txtLog_T.ReadOnly = true;
            this.txtLog_T.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog_T.Size = new System.Drawing.Size(684, 260);
            this.txtLog_T.TabIndex = 0;
            // 
            // Form_DispensePara
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(237)))), ((int)(((byte)(254)))));
            this.ClientSize = new System.Drawing.Size(1320, 760);
            this.Controls.Add(this.tabControl_Dispense);
            this.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_DispensePara";
            this.Text = "点胶参数";
            this.tabControl_Dispense.ResumeLayout(false);
            //this.tabPage_DispenseA3.ResumeLayout(false);
            //this.grpLine_A3.ResumeLayout(false);
            //((System.ComponentModel.ISupportInitialize)(this.dgv_A3)).EndInit();
            //this.grpCraft_A3.ResumeLayout(false);
            //((System.ComponentModel.ISupportInitialize)(this.numDefaultSpeed_A3)).EndInit();
            //((System.ComponentModel.ISupportInitialize)(this.numDefaultZ_A3)).EndInit();
            //((System.ComponentModel.ISupportInitialize)(this.numPosDev_A3)).EndInit();
            //((System.ComponentModel.ISupportInitialize)(this.numInPosWait_A3)).EndInit();
            //((System.ComponentModel.ISupportInitialize)(this.numStepTimeout_A3)).EndInit();
            //((System.ComponentModel.ISupportInitialize)(this.numSafeZ_A3)).EndInit();
            //this.grpRun_A3.ResumeLayout(false);
            //((System.ComponentModel.ISupportInitialize)(this.numLineNo_A3)).EndInit();
            //this.grpStat_A3.ResumeLayout(false);
            //this.pnlAxis_A3.ResumeLayout(false);
            //this.tabPage_DispenseA6.ResumeLayout(false);
            //this.grpLine_A6.ResumeLayout(false);
            //((System.ComponentModel.ISupportInitialize)(this.dgv_A6)).EndInit();
            //this.grpCraft_A6.ResumeLayout(false);
            //((System.ComponentModel.ISupportInitialize)(this.numDefaultSpeed_A6)).EndInit();
            //((System.ComponentModel.ISupportInitialize)(this.numDefaultZ_A6)).EndInit();
            //((System.ComponentModel.ISupportInitialize)(this.numPosDev_A6)).EndInit();
            //((System.ComponentModel.ISupportInitialize)(this.numInPosWait_A6)).EndInit();
            //((System.ComponentModel.ISupportInitialize)(this.numStepTimeout_A6)).EndInit();
            //((System.ComponentModel.ISupportInitialize)(this.numSafeZ_A6)).EndInit();
            //this.grpRun_A6.ResumeLayout(false);
            //((System.ComponentModel.ISupportInitialize)(this.numLineNo_A6)).EndInit();
            //this.grpStat_A6.ResumeLayout(false);
            //this.pnlAxis_A6.ResumeLayout(false);
            //this.tabPage_DispenseB6.ResumeLayout(false);
            //this.grpLine_B6.ResumeLayout(false);
            //((System.ComponentModel.ISupportInitialize)(this.dgv_B6)).EndInit();
            //this.grpCraft_B6.ResumeLayout(false);
            //((System.ComponentModel.ISupportInitialize)(this.numDefaultSpeed_B6)).EndInit();
            //((System.ComponentModel.ISupportInitialize)(this.numDefaultZ_B6)).EndInit();
            //((System.ComponentModel.ISupportInitialize)(this.numPosDev_B6)).EndInit();
            //((System.ComponentModel.ISupportInitialize)(this.numInPosWait_B6)).EndInit();
            //((System.ComponentModel.ISupportInitialize)(this.numStepTimeout_B6)).EndInit();
            //((System.ComponentModel.ISupportInitialize)(this.numSafeZ_B6)).EndInit();
            //this.grpRun_B6.ResumeLayout(false);
            //((System.ComponentModel.ISupportInitialize)(this.numLineNo_B6)).EndInit();
            //this.grpStat_B6.ResumeLayout(false);
            //this.pnlAxis_B6.ResumeLayout(false);
            this.tabPage_DispenseTest.ResumeLayout(false);
            this.grpSel_T.ResumeLayout(false);
            this.grpSel_T.PerformLayout();
            this.grpGroup_T.ResumeLayout(false);
            this.grpPos_T.ResumeLayout(false);
            this.grpMove_T.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numX_T)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numY_T)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numZ_T)).EndInit();
            this.grpRun_T.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numLineNo_T)).EndInit();
            this.grpLog_T.ResumeLayout(false);
            this.grpLog_T.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl_Dispense;
        //private System.Windows.Forms.TabPage tabPage_DispenseA3;
        //private System.Windows.Forms.TabPage tabPage_DispenseA6;
        //private System.Windows.Forms.TabPage tabPage_DispenseB6;
        private System.Windows.Forms.TabPage tabPage_DispenseTest;

        //private System.Windows.Forms.Label lblTitle_A3;
        //private System.Windows.Forms.Label lblHint_A3;

        //private System.Windows.Forms.GroupBox grpLine_A3;

        //private System.Windows.Forms.DataGridView dgv_A3;

        //private System.Windows.Forms.DataGridViewTextBoxColumn col_LineNo_A3;

        //private System.Windows.Forms.DataGridViewCheckBoxColumn col_UsePos_A3;

        //private System.Windows.Forms.DataGridViewTextBoxColumn col_StartX_A3;
        //private System.Windows.Forms.DataGridViewTextBoxColumn col_StartY_A3;
        //private System.Windows.Forms.DataGridViewTextBoxColumn col_EndX_A3;
        //private System.Windows.Forms.DataGridViewTextBoxColumn col_EndY_A3;
        //private System.Windows.Forms.DataGridViewTextBoxColumn col_DispenseZ_A3;
        //private System.Windows.Forms.DataGridViewTextBoxColumn col_Speed_A3;

        //private System.Windows.Forms.GroupBox grpCraft_A3;

        //private System.Windows.Forms.Label lblDefaultSpeed_A3;

        //private System.Windows.Forms.NumericUpDown numDefaultSpeed_A3;

        //private System.Windows.Forms.Label lblDefaultZ_A3;

        //private System.Windows.Forms.NumericUpDown numDefaultZ_A3;

        //private System.Windows.Forms.Label lblPosDev_A3;

        //private System.Windows.Forms.NumericUpDown numPosDev_A3;

        //private System.Windows.Forms.Label lblInPosWait_A3;

        //private System.Windows.Forms.NumericUpDown numInPosWait_A3;

        //private System.Windows.Forms.Label lblStepTimeout_A3;

        //private System.Windows.Forms.NumericUpDown numStepTimeout_A3;

        //private System.Windows.Forms.Label lblSafeZ_A3;

        //private System.Windows.Forms.NumericUpDown numSafeZ_A3;

        //private System.Windows.Forms.CheckBox chkCheckTaught_A3;

        //private System.Windows.Forms.GroupBox grpRun_A3;

        //private System.Windows.Forms.Label lblLineNo_A3;

        //private System.Windows.Forms.NumericUpDown numLineNo_A3;

        //private System.Windows.Forms.Button btnRunOne_A3;
        //private System.Windows.Forms.Button btnRunAll_A3;
        //private System.Windows.Forms.Button btnStop_A3;
        //private System.Windows.Forms.Button btnMoveStart_A3;
        //private System.Windows.Forms.Button btnTakeStart_A3;
        //private System.Windows.Forms.Button btnMoveZ_A3;
        //private System.Windows.Forms.Button btnTakeZ_A3;
        //private System.Windows.Forms.Button btnSave_A3;
        //private System.Windows.Forms.Button btnReload_A3;

        //private System.Windows.Forms.GroupBox grpStat_A3;

        //private System.Windows.Forms.Label lblInitedCap_A3;
        //private System.Windows.Forms.Label lblGroupInited_A3;
        //private System.Windows.Forms.Label lblActiveCap_A3;
        //private System.Windows.Forms.Label lblGroupActive_A3;
        //private System.Windows.Forms.Label lblDoneCap_A3;
        //private System.Windows.Forms.Label lblGroupDone_A3;
        //private System.Windows.Forms.Label lblWarnCap_A3;
        //private System.Windows.Forms.Label lblGroupWarn_A3;
        //private System.Windows.Forms.Label lblPosXCap_A3;
        //private System.Windows.Forms.Label lblPosX_A3;
        //private System.Windows.Forms.Label lblPosYCap_A3;
        //private System.Windows.Forms.Label lblPosY_A3;
        //private System.Windows.Forms.Label lblPosZCap_A3;
        //private System.Windows.Forms.Label lblPosZ_A3;
        //private System.Windows.Forms.Label lblOutGlueCap_A3;
        //private System.Windows.Forms.Label lblOutGlue_A3;
        //private System.Windows.Forms.Label lblStepCap_A3;
        //private System.Windows.Forms.Label lblStep_A3;
        //private System.Windows.Forms.Label lblProgressCap_A3;
        //private System.Windows.Forms.Label lblProgress_A3;
        //private System.Windows.Forms.Label lblResult_A3;
        //private System.Windows.Forms.Label lblMsg_A3;

        //private System.Windows.Forms.Button btnRefresh_A3;

        //private System.Windows.Forms.Panel pnlAxis_A3;

        //private System.Windows.Forms.Label lblAxisPlaceholder_A3;
        //private System.Windows.Forms.Label lblTitle_A6;
        //private System.Windows.Forms.Label lblHint_A6;

        //private System.Windows.Forms.GroupBox grpLine_A6;

        //private System.Windows.Forms.DataGridView dgv_A6;

        //private System.Windows.Forms.DataGridViewTextBoxColumn col_LineNo_A6;

        //private System.Windows.Forms.DataGridViewCheckBoxColumn col_UsePos_A6;

        //private System.Windows.Forms.DataGridViewTextBoxColumn col_StartX_A6;
        //private System.Windows.Forms.DataGridViewTextBoxColumn col_StartY_A6;
        //private System.Windows.Forms.DataGridViewTextBoxColumn col_EndX_A6;
        //private System.Windows.Forms.DataGridViewTextBoxColumn col_EndY_A6;
        //private System.Windows.Forms.DataGridViewTextBoxColumn col_DispenseZ_A6;
        //private System.Windows.Forms.DataGridViewTextBoxColumn col_Speed_A6;

        //private System.Windows.Forms.GroupBox grpCraft_A6;

        //private System.Windows.Forms.Label lblDefaultSpeed_A6;

        //private System.Windows.Forms.NumericUpDown numDefaultSpeed_A6;

        //private System.Windows.Forms.Label lblDefaultZ_A6;

        //private System.Windows.Forms.NumericUpDown numDefaultZ_A6;

        //private System.Windows.Forms.Label lblPosDev_A6;

        //private System.Windows.Forms.NumericUpDown numPosDev_A6;

        //private System.Windows.Forms.Label lblInPosWait_A6;

        //private System.Windows.Forms.NumericUpDown numInPosWait_A6;

        //private System.Windows.Forms.Label lblStepTimeout_A6;

        //private System.Windows.Forms.NumericUpDown numStepTimeout_A6;

        //private System.Windows.Forms.Label lblSafeZ_A6;

        //private System.Windows.Forms.NumericUpDown numSafeZ_A6;

        //private System.Windows.Forms.CheckBox chkCheckTaught_A6;

        //private System.Windows.Forms.GroupBox grpRun_A6;

        //private System.Windows.Forms.Label lblLineNo_A6;

        //private System.Windows.Forms.NumericUpDown numLineNo_A6;

        //private System.Windows.Forms.Button btnRunOne_A6;
        //private System.Windows.Forms.Button btnRunAll_A6;
        //private System.Windows.Forms.Button btnStop_A6;
        //private System.Windows.Forms.Button btnMoveStart_A6;
        //private System.Windows.Forms.Button btnTakeStart_A6;
        //private System.Windows.Forms.Button btnMoveZ_A6;
        //private System.Windows.Forms.Button btnTakeZ_A6;
        //private System.Windows.Forms.Button btnSave_A6;
        //private System.Windows.Forms.Button btnReload_A6;

        //private System.Windows.Forms.GroupBox grpStat_A6;

        //private System.Windows.Forms.Label lblInitedCap_A6;
        //private System.Windows.Forms.Label lblGroupInited_A6;
        //private System.Windows.Forms.Label lblActiveCap_A6;
        //private System.Windows.Forms.Label lblGroupActive_A6;
        //private System.Windows.Forms.Label lblDoneCap_A6;
        //private System.Windows.Forms.Label lblGroupDone_A6;
        //private System.Windows.Forms.Label lblWarnCap_A6;
        //private System.Windows.Forms.Label lblGroupWarn_A6;
        //private System.Windows.Forms.Label lblPosXCap_A6;
        //private System.Windows.Forms.Label lblPosX_A6;
        //private System.Windows.Forms.Label lblPosYCap_A6;
        //private System.Windows.Forms.Label lblPosY_A6;
        //private System.Windows.Forms.Label lblPosZCap_A6;
        //private System.Windows.Forms.Label lblPosZ_A6;
        //private System.Windows.Forms.Label lblOutGlueCap_A6;
        //private System.Windows.Forms.Label lblOutGlue_A6;
        //private System.Windows.Forms.Label lblStepCap_A6;
        //private System.Windows.Forms.Label lblStep_A6;
        //private System.Windows.Forms.Label lblProgressCap_A6;
        //private System.Windows.Forms.Label lblProgress_A6;
        //private System.Windows.Forms.Label lblResult_A6;
        //private System.Windows.Forms.Label lblMsg_A6;

        //private System.Windows.Forms.Button btnRefresh_A6;

        //private System.Windows.Forms.Panel pnlAxis_A6;

        //private System.Windows.Forms.Label lblAxisPlaceholder_A6;
        //private System.Windows.Forms.Label lblTitle_B6;
        //private System.Windows.Forms.Label lblHint_B6;

        //private System.Windows.Forms.GroupBox grpLine_B6;

        //private System.Windows.Forms.DataGridView dgv_B6;

        //private System.Windows.Forms.DataGridViewTextBoxColumn col_LineNo_B6;

        //private System.Windows.Forms.DataGridViewCheckBoxColumn col_UsePos_B6;

        //private System.Windows.Forms.DataGridViewTextBoxColumn col_StartX_B6;
        //private System.Windows.Forms.DataGridViewTextBoxColumn col_StartY_B6;
        //private System.Windows.Forms.DataGridViewTextBoxColumn col_EndX_B6;
        //private System.Windows.Forms.DataGridViewTextBoxColumn col_EndY_B6;
        //private System.Windows.Forms.DataGridViewTextBoxColumn col_DispenseZ_B6;
        //private System.Windows.Forms.DataGridViewTextBoxColumn col_Speed_B6;

        //private System.Windows.Forms.GroupBox grpCraft_B6;

        //private System.Windows.Forms.Label lblDefaultSpeed_B6;

        //private System.Windows.Forms.NumericUpDown numDefaultSpeed_B6;

        //private System.Windows.Forms.Label lblDefaultZ_B6;

        //private System.Windows.Forms.NumericUpDown numDefaultZ_B6;

        //private System.Windows.Forms.Label lblPosDev_B6;

        //private System.Windows.Forms.NumericUpDown numPosDev_B6;

        //private System.Windows.Forms.Label lblInPosWait_B6;

        //private System.Windows.Forms.NumericUpDown numInPosWait_B6;

        //private System.Windows.Forms.Label lblStepTimeout_B6;

        //private System.Windows.Forms.NumericUpDown numStepTimeout_B6;

        //private System.Windows.Forms.Label lblSafeZ_B6;

        //private System.Windows.Forms.NumericUpDown numSafeZ_B6;

        //private System.Windows.Forms.CheckBox chkCheckTaught_B6;

        //private System.Windows.Forms.GroupBox grpRun_B6;

        //private System.Windows.Forms.Label lblLineNo_B6;

        //private System.Windows.Forms.NumericUpDown numLineNo_B6;

        //private System.Windows.Forms.Button btnRunOne_B6;
        //private System.Windows.Forms.Button btnRunAll_B6;
        //private System.Windows.Forms.Button btnStop_B6;
        //private System.Windows.Forms.Button btnMoveStart_B6;
        //private System.Windows.Forms.Button btnTakeStart_B6;
        //private System.Windows.Forms.Button btnMoveZ_B6;
        //private System.Windows.Forms.Button btnTakeZ_B6;
        //private System.Windows.Forms.Button btnSave_B6;
        //private System.Windows.Forms.Button btnReload_B6;

        //private System.Windows.Forms.GroupBox grpStat_B6;

        //private System.Windows.Forms.Label lblInitedCap_B6;
        //private System.Windows.Forms.Label lblGroupInited_B6;
        //private System.Windows.Forms.Label lblActiveCap_B6;
        //private System.Windows.Forms.Label lblGroupActive_B6;
        //private System.Windows.Forms.Label lblDoneCap_B6;
        //private System.Windows.Forms.Label lblGroupDone_B6;
        //private System.Windows.Forms.Label lblWarnCap_B6;
        //private System.Windows.Forms.Label lblGroupWarn_B6;
        //private System.Windows.Forms.Label lblPosXCap_B6;
        //private System.Windows.Forms.Label lblPosX_B6;
        //private System.Windows.Forms.Label lblPosYCap_B6;
        //private System.Windows.Forms.Label lblPosY_B6;
        //private System.Windows.Forms.Label lblPosZCap_B6;
        //private System.Windows.Forms.Label lblPosZ_B6;
        //private System.Windows.Forms.Label lblOutGlueCap_B6;
        //private System.Windows.Forms.Label lblOutGlue_B6;
        //private System.Windows.Forms.Label lblStepCap_B6;
        //private System.Windows.Forms.Label lblStep_B6;
        //private System.Windows.Forms.Label lblProgressCap_B6;
        //private System.Windows.Forms.Label lblProgress_B6;
        //private System.Windows.Forms.Label lblResult_B6;
        //private System.Windows.Forms.Label lblMsg_B6;

        //private System.Windows.Forms.Button btnRefresh_B6;

        //private System.Windows.Forms.Panel pnlAxis_B6;

        //private System.Windows.Forms.Label lblAxisPlaceholder_B6;
        private System.Windows.Forms.Label lblTitle_T;
        private System.Windows.Forms.Label lblHint_T;

        private System.Windows.Forms.GroupBox grpSel_T;

        private System.Windows.Forms.RadioButton rdoA3_T;
        private System.Windows.Forms.RadioButton rdoA6_T;
        private System.Windows.Forms.RadioButton rdoB6_T;

        private System.Windows.Forms.GroupBox grpGroup_T;

        private System.Windows.Forms.Label lblInitedCap_T;
        private System.Windows.Forms.Label lblInited_T;
        private System.Windows.Forms.Label lblActiveCap_T;
        private System.Windows.Forms.Label lblActive_T;
        private System.Windows.Forms.Label lblDoneCap_T;
        private System.Windows.Forms.Label lblDone_T;
        private System.Windows.Forms.Label lblWarnCap_T;
        private System.Windows.Forms.Label lblWarn_T;
        private System.Windows.Forms.Label lblBindCap_T;
        private System.Windows.Forms.Label lblAxisBind_T;

        private System.Windows.Forms.Button btnInit_T;
        private System.Windows.Forms.Button btnDeInit_T;
        private System.Windows.Forms.Button btnStopGroup_T;

        private System.Windows.Forms.GroupBox grpPos_T;

        private System.Windows.Forms.Label lblXCap_T;
        private System.Windows.Forms.Label lblPosX_T;
        private System.Windows.Forms.Label lblYCap_T;
        private System.Windows.Forms.Label lblPosY_T;
        private System.Windows.Forms.Label lblZCap_T;
        private System.Windows.Forms.Label lblPosZ_T;
        private System.Windows.Forms.Label lblOutCap_T;
        private System.Windows.Forms.Label lblOut_T;

        private System.Windows.Forms.GroupBox grpMove_T;

        private System.Windows.Forms.Label lblMoveX_T;

        private System.Windows.Forms.NumericUpDown numX_T;

        private System.Windows.Forms.Label lblMoveY_T;

        private System.Windows.Forms.NumericUpDown numY_T;

        private System.Windows.Forms.Label lblMoveZ_T;

        private System.Windows.Forms.NumericUpDown numZ_T;

        private System.Windows.Forms.Button btnMovePoint_T;
        private System.Windows.Forms.Button btnSafeZ_T;

        private System.Windows.Forms.GroupBox grpRun_T;

        private System.Windows.Forms.Label lblLineNo_T;

        private System.Windows.Forms.NumericUpDown numLineNo_T;

        private System.Windows.Forms.Button btnRunOne_T;
        private System.Windows.Forms.Button btnStopRun_T;

        private System.Windows.Forms.Label lblStep_T;

        private System.Windows.Forms.GroupBox grpLog_T;

        private System.Windows.Forms.TextBox txtLog_T;
    }
}
