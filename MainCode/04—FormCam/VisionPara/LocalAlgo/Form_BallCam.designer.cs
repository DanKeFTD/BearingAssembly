
namespace AttachMachine
{
    partial class Form_BallCam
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lab_注释 = new DevComponents.DotNetBar.LabelX();
            this.btn_NoneImage = new DevComponents.DotNetBar.ButtonX();
            this.btn_SaveImage = new DevComponents.DotNetBar.ButtonX();
            this.btn_OneShot = new DevComponents.DotNetBar.ButtonX();
            this.btn_ScaleImage = new DevComponents.DotNetBar.ButtonX();
            this.btn_MoveImage = new DevComponents.DotNetBar.ButtonX();
            this.btn_OpenImage = new DevComponents.DotNetBar.ButtonX();
            this.btn_ContinueGrap = new DevComponents.DotNetBar.ButtonX();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tab_CamPara = new DevComponents.DotNetBar.SuperTabItem();
            this.superTabControl1 = new DevComponents.DotNetBar.SuperTabControl();
            this.superTabControlPanel1 = new DevComponents.DotNetBar.SuperTabControlPanel();
            this.groupPanel2 = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.iIn_Gain = new DevComponents.Editors.IntegerInput();
            this.iIn_ExpTime = new DevComponents.Editors.IntegerInput();
            this.sld_ExpTime = new DevComponents.DotNetBar.Controls.Slider();
            this.labelX3 = new DevComponents.DotNetBar.LabelX();
            this.sld_Gain = new DevComponents.DotNetBar.Controls.Slider();
            this.groupPanel8 = new DevComponents.DotNetBar.Controls.GroupPanel();
            //===== 2026-12-27 修改：「图像参数」页新增“图像保存”分组控件（OK/NG 存图勾选，按工具对象控制存图）=====
            //===== 2026-12-28 修改：gp_SaveImg 分组已并入「数据检测」页，声明注释停用 =====
            //this.gp_SaveImg = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.CB_UseSaveOKImage = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.CB_UseSaveNgImage = new DevComponents.DotNetBar.Controls.CheckBoxX();
            //===== 2026-12-27 修改：“图像保存”分组新增“启用效果图保存”勾选与“图片格式”下拉框（bmp/jpeg）=====
            this.CB_UseSaveEffectImage = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.labelX_ImgFormat = new DevComponents.DotNetBar.LabelX();
            this.cbx_ImageFormat = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.cbi_ImageFormat_bmp = new DevComponents.Editors.ComboItem();
            this.cbi_ImageFormat_jpeg = new DevComponents.Editors.ComboItem();
            //===== 2026-12-28 修改：新增「数据检测」页控件（照 Form_PosCam，见 superTabControlPanel5/gp_ImageDataCheck）=====
            this.superTabControlPanel5 = new DevComponents.DotNetBar.SuperTabControlPanel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.gp_ImageDataCheck = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.CB_UseImageDataCheck = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.labelX_BaseTitle = new DevComponents.DotNetBar.LabelX();
            this.labelX_BaseImageX = new DevComponents.DotNetBar.LabelX();
            this.din_BaseImageX = new DevComponents.Editors.DoubleInput();
            this.labelX_BaseImageY = new DevComponents.DotNetBar.LabelX();
            this.din_BaseImageY = new DevComponents.Editors.DoubleInput();
            this.labelX_BaseImageR = new DevComponents.DotNetBar.LabelX();
            this.din_BaseImageR = new DevComponents.Editors.DoubleInput();
            this.btn_SetBaseFromTest = new DevComponents.DotNetBar.ButtonX();
            this.labelX_LimitTitle = new DevComponents.DotNetBar.LabelX();
            this.labelX_LimitDX = new DevComponents.DotNetBar.LabelX();
            this.din_LimitDX = new DevComponents.Editors.DoubleInput();
            this.labelX_LimitDY = new DevComponents.DotNetBar.LabelX();
            this.din_LimitDY = new DevComponents.Editors.DoubleInput();
            this.labelX_LimitDR = new DevComponents.DotNetBar.LabelX();
            this.din_LimitDR = new DevComponents.Editors.DoubleInput();
            this.superTabItem2 = new DevComponents.DotNetBar.SuperTabItem();
            this.panel2 = new System.Windows.Forms.Panel();
            this.sld_ImgLight = new DevComponents.DotNetBar.Controls.Slider();
            this.iin_ImgLight = new DevComponents.Editors.IntegerInput();
            this.iin_ImgScale = new DevComponents.Editors.IntegerInput();
            this.sld_ImgScale = new DevComponents.DotNetBar.Controls.Slider();
            this.cbx_UsePreProcess = new System.Windows.Forms.CheckBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.sld_Factor = new DevComponents.DotNetBar.Controls.Slider();
            this.iin_Factor = new DevComponents.Editors.IntegerInput();
            this.iin_Mask = new DevComponents.Editors.IntegerInput();
            this.sld_Mask = new DevComponents.DotNetBar.Controls.Slider();
            this.superTabItem1 = new DevComponents.DotNetBar.SuperTabItem();
            this.superTabControlPanel4 = new DevComponents.DotNetBar.SuperTabControlPanel();
            this.Rb_BlobFun1 = new System.Windows.Forms.RadioButton();
            this.Rb_BlobFun2 = new System.Windows.Forms.RadioButton();
            this.tab_BlobFun1 = new DevComponents.DotNetBar.TabControl();
            this.tabControlPanel4 = new DevComponents.DotNetBar.TabControlPanel();
            this.BlobDdataSave = new DevComponents.DotNetBar.ButtonX();
            this.dwg_Blob = new DevComponents.DotNetBar.Controls.DataGridViewX();
            this.序号 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.参数名 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.参数值 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Bt_BlobTest = new DevComponents.DotNetBar.ButtonX();
            this.Bt_BlobSearchRoi = new DevComponents.DotNetBar.ButtonX();
            this.tab_Fun1 = new DevComponents.DotNetBar.TabItem(this.components);
            this.tab_BlobFun2 = new DevComponents.DotNetBar.TabControlPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.SliAdd = new DevComponents.DotNetBar.Controls.Slider();
            this.SliMult = new DevComponents.DotNetBar.Controls.Slider();
            this.dwg_Blob2 = new DevComponents.DotNetBar.Controls.DataGridViewX();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bt_BlobFun2Save = new DevComponents.DotNetBar.ButtonX();
            this.bt_BlobFun2Test = new DevComponents.DotNetBar.ButtonX();
            this.tab_Fun2 = new DevComponents.DotNetBar.TabItem(this.components);
            this.tabControlPanel6 = new DevComponents.DotNetBar.TabControlPanel();
            this.tabItem6 = new DevComponents.DotNetBar.TabItem(this.components);
            this.SelectBlobToo = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.comboItem24 = new DevComponents.Editors.ComboItem();
            this.comboItem25 = new DevComponents.Editors.ComboItem();
            this.comboItem26 = new DevComponents.Editors.ComboItem();
            this.comboItem27 = new DevComponents.Editors.ComboItem();
            this.comboItem28 = new DevComponents.Editors.ComboItem();
            this.comboItem29 = new DevComponents.Editors.ComboItem();
            this.comboItem30 = new DevComponents.Editors.ComboItem();
            this.comboItem31 = new DevComponents.Editors.ComboItem();
            this.comboItem32 = new DevComponents.Editors.ComboItem();
            this.comboItem33 = new DevComponents.Editors.ComboItem();
            this.comboItem34 = new DevComponents.Editors.ComboItem();
            this.comboItem35 = new DevComponents.Editors.ComboItem();
            this.comboItem36 = new DevComponents.Editors.ComboItem();
            this.comboItem37 = new DevComponents.Editors.ComboItem();
            this.comboItem38 = new DevComponents.Editors.ComboItem();
            this.comboItem39 = new DevComponents.Editors.ComboItem();
            this.comboItem40 = new DevComponents.Editors.ComboItem();
            this.comboItem41 = new DevComponents.Editors.ComboItem();
            this.comboItem42 = new DevComponents.Editors.ComboItem();
            this.comboItem43 = new DevComponents.Editors.ComboItem();
            this.comboItem44 = new DevComponents.Editors.ComboItem();
            this.comboItem45 = new DevComponents.Editors.ComboItem();
            this.comboItem46 = new DevComponents.Editors.ComboItem();
            this.label2 = new System.Windows.Forms.Label();
            this.superTabItem5 = new DevComponents.DotNetBar.SuperTabItem();
            this.superTabControlPanel3 = new DevComponents.DotNetBar.SuperTabControlPanel();
            this.rbtn_Line_Mark = new System.Windows.Forms.RadioButton();
            this.rbtn_形态学_Mark = new System.Windows.Forms.RadioButton();
            this.rbtn_NCC_Mark = new System.Windows.Forms.RadioButton();
            this.rbtn_模板_Mark = new System.Windows.Forms.RadioButton();
            this.tabControl4 = new DevComponents.DotNetBar.TabControl();
            this.tabControlPanel2 = new DevComponents.DotNetBar.TabControlPanel();
            this.btn_测试形态学_Mark = new DevComponents.DotNetBar.ButtonX();
            this.groupPanel7 = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.labelX53 = new DevComponents.DotNetBar.LabelX();
            this.labelX35 = new DevComponents.DotNetBar.LabelX();
            this.labelX36 = new DevComponents.DotNetBar.LabelX();
            this.labelX47 = new DevComponents.DotNetBar.LabelX();
            this.labelX39 = new DevComponents.DotNetBar.LabelX();
            this.labelX38 = new DevComponents.DotNetBar.LabelX();
            this.labelX37 = new DevComponents.DotNetBar.LabelX();
            this.cbx_选择点_寻找Mark = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.comboItem6 = new DevComponents.Editors.ComboItem();
            this.comboItem9 = new DevComponents.Editors.ComboItem();
            this.btn_测圆_Mark = new DevComponents.DotNetBar.ButtonX();
            this.labelX34 = new DevComponents.DotNetBar.LabelX();
            this.btn_画圆_寻找Mark = new DevComponents.DotNetBar.ButtonX();
            this.din_分数_寻找Mark = new DevComponents.Editors.DoubleInput();
            this.din_半高_寻找Mark = new DevComponents.Editors.DoubleInput();
            this.cbx_测试方向_寻找Mark = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.comboItem1 = new DevComponents.Editors.ComboItem();
            this.comboItem2 = new DevComponents.Editors.ComboItem();
            this.comboItem3 = new DevComponents.Editors.ComboItem();
            this.din_阈值_寻找Mark = new DevComponents.Editors.DoubleInput();
            this.din_点数_寻找Mark = new DevComponents.Editors.IntegerInput();
            this.din_半宽_寻找Mark = new DevComponents.Editors.DoubleInput();
            this.line1 = new DevComponents.DotNetBar.Controls.Line();
            this.labelX49 = new DevComponents.DotNetBar.LabelX();
            this.labelX48 = new DevComponents.DotNetBar.LabelX();
            this.labelX9 = new DevComponents.DotNetBar.LabelX();
            this.din_mark点膨胀_寻找Mark = new DevComponents.Editors.DoubleInput();
            this.din_灰度最大值_寻找Mark = new DevComponents.Editors.DoubleInput();
            this.din_内缩范围_寻找Mark = new DevComponents.Editors.DoubleInput();
            this.din_灰度最小值_寻找Mark = new DevComponents.Editors.DoubleInput();
            this.tabItem_形态学 = new DevComponents.DotNetBar.TabItem(this.components);
            this.tabControlPanel3 = new DevComponents.DotNetBar.TabControlPanel();
            this.groupPanel17 = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.btn_DrawLine = new DevComponents.DotNetBar.ButtonX();
            this.cbx_选择点 = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.comboItem19 = new DevComponents.Editors.ComboItem();
            this.comboItem20 = new DevComponents.Editors.ComboItem();
            this.labelX61 = new DevComponents.DotNetBar.LabelX();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.labelX62 = new DevComponents.DotNetBar.LabelX();
            this.Bt_LineTest = new DevComponents.DotNetBar.ButtonX();
            this.din_分数 = new DevComponents.Editors.DoubleInput();
            this.labelX63 = new DevComponents.DotNetBar.LabelX();
            this.cbx_测试方向 = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.comboItem21 = new DevComponents.Editors.ComboItem();
            this.comboItem22 = new DevComponents.Editors.ComboItem();
            this.comboItem23 = new DevComponents.Editors.ComboItem();
            this.din_阈值 = new DevComponents.Editors.DoubleInput();
            this.labelX64 = new DevComponents.DotNetBar.LabelX();
            this.din_半宽 = new DevComponents.Editors.DoubleInput();
            this.din_点数 = new DevComponents.Editors.IntegerInput();
            this.labelX66 = new DevComponents.DotNetBar.LabelX();
            this.labelX67 = new DevComponents.DotNetBar.LabelX();
            this.labelX68 = new DevComponents.DotNetBar.LabelX();
            this.din_半高 = new DevComponents.Editors.DoubleInput();
            this.tabItem_直线检测 = new DevComponents.DotNetBar.TabItem(this.components);
            this.tabControlPanel1 = new DevComponents.DotNetBar.TabControlPanel();
            this.tabControl5 = new System.Windows.Forms.TabControl();
            this.tabPage8 = new System.Windows.Forms.TabPage();
            this.groupPanel5 = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.tabControl3 = new System.Windows.Forms.TabControl();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.din_点数_圆形卡尺2 = new DevComponents.Editors.IntegerInput();
            this.btn_AlgoCircle2 = new DevComponents.DotNetBar.ButtonX();
            this.labelX51 = new DevComponents.DotNetBar.LabelX();
            this.labelX27 = new DevComponents.DotNetBar.LabelX();
            this.labelX28 = new DevComponents.DotNetBar.LabelX();
            this.labelX29 = new DevComponents.DotNetBar.LabelX();
            this.din_灰度阈值_圆形卡尺2 = new DevComponents.Editors.DoubleInput();
            this.din_len2_圆形卡尺2 = new DevComponents.Editors.DoubleInput();
            this.din_len1_圆形卡尺2 = new DevComponents.Editors.DoubleInput();
            this.btn_画圆2 = new DevComponents.DotNetBar.ButtonX();
            this.btn_测圆形重新设置模板中心2 = new DevComponents.DotNetBar.ButtonX();
            this.tabPage7 = new System.Windows.Forms.TabPage();
            this.btn_AlgoRec2 = new DevComponents.DotNetBar.ButtonX();
            this.labelX30 = new DevComponents.DotNetBar.LabelX();
            this.labelX31 = new DevComponents.DotNetBar.LabelX();
            this.labelX32 = new DevComponents.DotNetBar.LabelX();
            this.din_灰度阈值_矩形卡尺2 = new DevComponents.Editors.DoubleInput();
            this.din_len2_矩形卡尺2 = new DevComponents.Editors.DoubleInput();
            this.din_len1_矩形卡尺2 = new DevComponents.Editors.DoubleInput();
            this.btn_画矩形2 = new DevComponents.DotNetBar.ButtonX();
            this.btn_测矩形重新设置模板中心2 = new DevComponents.DotNetBar.ButtonX();
            this.labelX11 = new DevComponents.DotNetBar.LabelX();
            this.btn_ModelROIRectangle_2 = new DevComponents.DotNetBar.ButtonX();
            this.labelX12 = new DevComponents.DotNetBar.LabelX();
            this.din_AngleExtent_2 = new DevComponents.Editors.DoubleInput();
            this.btn_CreateModel_2 = new DevComponents.DotNetBar.ButtonX();
            this.labelX13 = new DevComponents.DotNetBar.LabelX();
            this.din_AngleStart_2 = new DevComponents.Editors.DoubleInput();
            this.labelX14 = new DevComponents.DotNetBar.LabelX();
            this.iIn_MinSize_2 = new DevComponents.Editors.IntegerInput();
            this.iIn_Contrast_2 = new DevComponents.Editors.IntegerInput();
            this.iIn_MinContrast_2 = new DevComponents.Editors.IntegerInput();
            this.labelX15 = new DevComponents.DotNetBar.LabelX();
            this.tabPage10 = new System.Windows.Forms.TabPage();
            this.groupPanel12 = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.labelX5 = new DevComponents.DotNetBar.LabelX();
            this.labelX1 = new DevComponents.DotNetBar.LabelX();
            this.labelX6 = new DevComponents.DotNetBar.LabelX();
            this.btn_NccROIRectangle_Add = new DevComponents.DotNetBar.ButtonX();
            this.dIn_NccMiniScore = new DevComponents.Editors.DoubleInput();
            this.din_NccAngleExtent = new DevComponents.Editors.DoubleInput();
            this.btn_CreateNccModel = new DevComponents.DotNetBar.ButtonX();
            this.buttonX17 = new DevComponents.DotNetBar.ButtonX();
            this.iIn_NccFindNum = new DevComponents.Editors.IntegerInput();
            this.labelX10 = new DevComponents.DotNetBar.LabelX();
            this.din_NccAngleStart = new DevComponents.Editors.DoubleInput();
            this.btn_FindModel_2 = new DevComponents.DotNetBar.ButtonX();
            this.groupPanel6 = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.rbtn_角度工具2搜索区域方式3 = new System.Windows.Forms.RadioButton();
            this.rbtn_角度工具2搜索区域方式2 = new System.Windows.Forms.RadioButton();
            this.rbtn_角度工具2搜索区域方式1 = new System.Windows.Forms.RadioButton();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.btn_SearchReg_2 = new DevComponents.DotNetBar.ButtonX();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.btn_Rec1 = new DevComponents.DotNetBar.ButtonX();
            this.btn_Rec4 = new DevComponents.DotNetBar.ButtonX();
            this.btn_Rec3 = new DevComponents.DotNetBar.ButtonX();
            this.btn_Rec2 = new DevComponents.DotNetBar.ButtonX();
            this.tabPage9 = new System.Windows.Forms.TabPage();
            this.btn_shm2_SmallCircle = new DevComponents.DotNetBar.ButtonX();
            this.btn_shm2_BigCircle = new DevComponents.DotNetBar.ButtonX();
            this.labelX16 = new DevComponents.DotNetBar.LabelX();
            this.labelX17 = new DevComponents.DotNetBar.LabelX();
            this.dIn_MiniScore_2 = new DevComponents.Editors.DoubleInput();
            this.iIn_FindNum_2 = new DevComponents.Editors.IntegerInput();
            this.tabItem_模板 = new DevComponents.DotNetBar.TabItem(this.components);
            this.superTabItem4 = new DevComponents.DotNetBar.SuperTabItem();
            this.superTabControlPanel2 = new DevComponents.DotNetBar.SuperTabControlPanel();
            this.label26 = new System.Windows.Forms.Label();
            this.groupPanel11 = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.btn_绘制圆_圆定位 = new DevComponents.DotNetBar.ButtonX();
            this.groupPanel10 = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.cbx_选择点_圆定位 = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.comboItem4 = new DevComponents.Editors.ComboItem();
            this.comboItem5 = new DevComponents.Editors.ComboItem();
            this.labelX50 = new DevComponents.DotNetBar.LabelX();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.chx_显示卡尺_圆定位 = new System.Windows.Forms.CheckBox();
            this.labelX65 = new DevComponents.DotNetBar.LabelX();
            this.din_分数_圆定位 = new DevComponents.Editors.DoubleInput();
            this.labelX46 = new DevComponents.DotNetBar.LabelX();
            this.cbx_测试方向_圆定位 = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.comboItem7 = new DevComponents.Editors.ComboItem();
            this.comboItem8 = new DevComponents.Editors.ComboItem();
            this.comboItem15 = new DevComponents.Editors.ComboItem();
            this.din_阈值_圆定位 = new DevComponents.Editors.DoubleInput();
            this.labelX52 = new DevComponents.DotNetBar.LabelX();
            this.din_半宽_圆定位 = new DevComponents.Editors.DoubleInput();
            this.din_点数_圆定位 = new DevComponents.Editors.IntegerInput();
            this.labelX45 = new DevComponents.DotNetBar.LabelX();
            this.labelX43 = new DevComponents.DotNetBar.LabelX();
            this.labelX44 = new DevComponents.DotNetBar.LabelX();
            this.din_半高_圆定位 = new DevComponents.Editors.DoubleInput();
            this.btn_测试_圆定位 = new DevComponents.DotNetBar.ButtonX();
            this.superTabItem3 = new DevComponents.DotNetBar.SuperTabItem();
            this.tabPanel_ShapeModel = new DevComponents.DotNetBar.SuperTabControlPanel();
            this.groupPanel3 = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.rbtn_UseMark = new System.Windows.Forms.RadioButton();
            this.rbtn_useAngleCheck = new System.Windows.Forms.RadioButton();
            this.rbtn_UseModelAngle = new System.Windows.Forms.RadioButton();
            this.rbtn_UseRecAngle = new System.Windows.Forms.RadioButton();
            this.groupPanel4 = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.labelX7 = new DevComponents.DotNetBar.LabelX();
            this.labelX2 = new DevComponents.DotNetBar.LabelX();
            this.dIn_MiniScore = new DevComponents.Editors.DoubleInput();
            this.btn_SearchReg = new DevComponents.DotNetBar.ButtonX();
            this.iIn_FindNum = new DevComponents.Editors.IntegerInput();
            this.groupPanel1 = new DevComponents.DotNetBar.Controls.GroupPanel();
            this.Cb_UseShapeModel = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.btn_MaskAdd = new DevComponents.DotNetBar.ButtonX();
            this.btn_MaskDec = new DevComponents.DotNetBar.ButtonX();
            this.btn_MaskUndo = new DevComponents.DotNetBar.ButtonX();
            this.btn_MaskClear = new DevComponents.DotNetBar.ButtonX();
            this.db_MaskSize = new DevComponents.Editors.DoubleInput();
            this.lab8 = new DevComponents.DotNetBar.LabelX();
            this.cbx_极性选择 = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.comboItem10 = new DevComponents.Editors.ComboItem();
            this.comboItem11 = new DevComponents.Editors.ComboItem();
            this.comboItem12 = new DevComponents.Editors.ComboItem();
            this.labelX56 = new DevComponents.DotNetBar.LabelX();
            this.iIn_MinContrast = new DevComponents.Editors.IntegerInput();
            this.labelX8 = new DevComponents.DotNetBar.LabelX();
            this.btn_ROIRectangle_Dec = new DevComponents.DotNetBar.ButtonX();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.iin_measure_num_圆形卡尺 = new DevComponents.Editors.IntegerInput();
            this.labelX41 = new DevComponents.DotNetBar.LabelX();
            this.labelX21 = new DevComponents.DotNetBar.LabelX();
            this.labelX22 = new DevComponents.DotNetBar.LabelX();
            this.labelX23 = new DevComponents.DotNetBar.LabelX();
            this.din_灰度阈值_圆形卡尺 = new DevComponents.Editors.DoubleInput();
            this.btn_AlgoCircle = new DevComponents.DotNetBar.ButtonX();
            this.din_len2_圆形卡尺 = new DevComponents.Editors.DoubleInput();
            this.din_len1_圆形卡尺 = new DevComponents.Editors.DoubleInput();
            this.btn_画圆 = new DevComponents.DotNetBar.ButtonX();
            this.btn_重新设置模板中心 = new DevComponents.DotNetBar.ButtonX();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.iin_measure_num_矩形卡尺 = new DevComponents.Editors.IntegerInput();
            this.btn_AlgoRect = new DevComponents.DotNetBar.ButtonX();
            this.labelX24 = new DevComponents.DotNetBar.LabelX();
            this.labelX40 = new DevComponents.DotNetBar.LabelX();
            this.labelX25 = new DevComponents.DotNetBar.LabelX();
            this.labelX26 = new DevComponents.DotNetBar.LabelX();
            this.din_灰度阈值_矩形卡尺 = new DevComponents.Editors.DoubleInput();
            this.din_len2_矩形卡尺 = new DevComponents.Editors.DoubleInput();
            this.din_len1_矩形卡尺 = new DevComponents.Editors.DoubleInput();
            this.btn_画矩形 = new DevComponents.DotNetBar.ButtonX();
            this.btn_测矩形重新设置模板中心 = new DevComponents.DotNetBar.ButtonX();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.buttonX3 = new DevComponents.DotNetBar.ButtonX();
            this.buttonX4 = new DevComponents.DotNetBar.ButtonX();
            this.labelX20 = new DevComponents.DotNetBar.LabelX();
            this.labelX19 = new DevComponents.DotNetBar.LabelX();
            this.labelX201 = new DevComponents.DotNetBar.LabelX();
            this.btn_ROIRectangle_Add = new DevComponents.DotNetBar.ButtonX();
            this.labelX112 = new DevComponents.DotNetBar.LabelX();
            this.dIn_StandCol = new DevComponents.Editors.DoubleInput();
            this.din_AngleExtent = new DevComponents.Editors.DoubleInput();
            this.dIn_StandRow = new DevComponents.Editors.DoubleInput();
            this.btn_Pick_CreateModel = new DevComponents.DotNetBar.ButtonX();
            this.btn_ROICircle_Dec = new DevComponents.DotNetBar.ButtonX();
            this.btn_ROICircle_Add = new DevComponents.DotNetBar.ButtonX();
            this.labelX203 = new DevComponents.DotNetBar.LabelX();
            this.din_AngleStart = new DevComponents.Editors.DoubleInput();
            this.labelX194 = new DevComponents.DotNetBar.LabelX();
            this.iIn_MinSize = new DevComponents.Editors.IntegerInput();
            this.iIn_Contrast_High = new DevComponents.Editors.IntegerInput();
            this.iIn_Contrast_Low = new DevComponents.Editors.IntegerInput();
            this.labelX196 = new DevComponents.DotNetBar.LabelX();
            this.btn_Pick_FindModel = new DevComponents.DotNetBar.ButtonX();
            this.tab_ModeLocation = new DevComponents.DotNetBar.SuperTabItem();
            this.comboItem13 = new DevComponents.Editors.ComboItem();
            this.comboItem14 = new DevComponents.Editors.ComboItem();
            this.comboItem16 = new DevComponents.Editors.ComboItem();
            this.comboItem17 = new DevComponents.Editors.ComboItem();
            this.comboItem18 = new DevComponents.Editors.ComboItem();
            this.groupBoxVision = new System.Windows.Forms.GroupBox();
            this.btn_SaveAll = new DevComponents.DotNetBar.ButtonX();
            this.btn_ImageTestAll = new DevComponents.DotNetBar.ButtonX();
            this.btn_OpenAllImage = new DevComponents.DotNetBar.ButtonX();
            this.Bt_AutoTest = new DevComponents.DotNetBar.ButtonX();
            this.SelectCheckVision = new DevComponents.DotNetBar.Controls.ComboBoxEx();
            this.左料柄R轴_轴0 = new DevComponents.Editors.ComboItem();
            this.左料柄进退轴_轴1 = new DevComponents.Editors.ComboItem();
            this.左剪切轴_轴2 = new DevComponents.Editors.ComboItem();
            this.左夹爪进退Y轴_轴3 = new DevComponents.Editors.ComboItem();
            this.右料柄R轴_轴4 = new DevComponents.Editors.ComboItem();
            this.右料柄进退轴_轴5 = new DevComponents.Editors.ComboItem();
            this.右剪切轴_轴6 = new DevComponents.Editors.ComboItem();
            this.右夹爪进退Y轴_轴7 = new DevComponents.Editors.ComboItem();
            this.左摆盘Z轴_轴8 = new DevComponents.Editors.ComboItem();
            this.右摆盘Z轴_轴9 = new DevComponents.Editors.ComboItem();
            this.上载板进出轴_轴10 = new DevComponents.Editors.ComboItem();
            this.下载板进出轴_轴11 = new DevComponents.Editors.ComboItem();
            this.料盘取放X轴_轴12 = new DevComponents.Editors.ComboItem();
            this.料盘取放Y轴_轴13 = new DevComponents.Editors.ComboItem();
            this.料盘取放Z轴_轴14 = new DevComponents.Editors.ComboItem();
            this.仓储升降轴_轴15 = new DevComponents.Editors.ComboItem();
            this.左剪切进退轴_轴16 = new DevComponents.Editors.ComboItem();
            this.右剪切进退轴_轴17 = new DevComponents.Editors.ComboItem();
            this.左摆盘X轴_轴18 = new DevComponents.Editors.ComboItem();
            this.右摆盘X轴_轴19 = new DevComponents.Editors.ComboItem();
            this.摆盘Y轴_轴20 = new DevComponents.Editors.ComboItem();
            this.外置接料Z轴_轴21 = new DevComponents.Editors.ComboItem();
            this.摆盘Y调节轴_轴22 = new DevComponents.Editors.ComboItem();
            this.label14 = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.tabItem2 = new DevComponents.DotNetBar.TabItem(this.components);
            this.tabItem3 = new DevComponents.DotNetBar.TabItem(this.components);
            this.tabItem1 = new DevComponents.DotNetBar.TabItem(this.components);
            this.hWindow_Final1 = new ChoiceTech.Halcon.Control.HWindow_Final();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.superTabControl1)).BeginInit();
            this.superTabControl1.SuspendLayout();
            //===== 2026-12-28 修改：新增「数据检测」页容器/输入框布局挂起 =====
            this.superTabControlPanel5.SuspendLayout();
            this.panel4.SuspendLayout();
            this.gp_ImageDataCheck.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.din_BaseImageX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_BaseImageY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_BaseImageR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_LimitDX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_LimitDY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_LimitDR)).BeginInit();
            this.superTabControlPanel1.SuspendLayout();
            this.groupPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_Gain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_ExpTime)).BeginInit();
            this.groupPanel8.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iin_ImgLight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iin_ImgScale)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iin_Factor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iin_Mask)).BeginInit();
            this.superTabControlPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tab_BlobFun1)).BeginInit();
            this.tab_BlobFun1.SuspendLayout();
            this.tabControlPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dwg_Blob)).BeginInit();
            this.tab_BlobFun2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dwg_Blob2)).BeginInit();
            this.superTabControlPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tabControl4)).BeginInit();
            this.tabControl4.SuspendLayout();
            this.tabControlPanel2.SuspendLayout();
            this.groupPanel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.din_分数_寻找Mark)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_半高_寻找Mark)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_阈值_寻找Mark)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_点数_寻找Mark)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_半宽_寻找Mark)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_mark点膨胀_寻找Mark)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_灰度最大值_寻找Mark)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_内缩范围_寻找Mark)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_灰度最小值_寻找Mark)).BeginInit();
            this.tabControlPanel3.SuspendLayout();
            this.groupPanel17.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.din_分数)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_阈值)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_半宽)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_点数)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_半高)).BeginInit();
            this.tabControlPanel1.SuspendLayout();
            this.tabControl5.SuspendLayout();
            this.tabPage8.SuspendLayout();
            this.groupPanel5.SuspendLayout();
            this.tabControl3.SuspendLayout();
            this.tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.din_点数_圆形卡尺2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_灰度阈值_圆形卡尺2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_len2_圆形卡尺2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_len1_圆形卡尺2)).BeginInit();
            this.tabPage7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.din_灰度阈值_矩形卡尺2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_len2_矩形卡尺2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_len1_矩形卡尺2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_AngleExtent_2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_AngleStart_2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_MinSize_2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_Contrast_2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_MinContrast_2)).BeginInit();
            this.tabPage10.SuspendLayout();
            this.groupPanel12.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dIn_NccMiniScore)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_NccAngleExtent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_NccFindNum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_NccAngleStart)).BeginInit();
            this.groupPanel6.SuspendLayout();
            this.tabControl2.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage6.SuspendLayout();
            this.tabPage9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dIn_MiniScore_2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_FindNum_2)).BeginInit();
            this.superTabControlPanel2.SuspendLayout();
            this.groupPanel11.SuspendLayout();
            this.groupPanel10.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.din_分数_圆定位)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_阈值_圆定位)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_半宽_圆定位)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_点数_圆定位)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_半高_圆定位)).BeginInit();
            this.tabPanel_ShapeModel.SuspendLayout();
            this.groupPanel3.SuspendLayout();
            this.groupPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dIn_MiniScore)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_FindNum)).BeginInit();
            this.groupPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.db_MaskSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_MinContrast)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iin_measure_num_圆形卡尺)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_灰度阈值_圆形卡尺)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_len2_圆形卡尺)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_len1_圆形卡尺)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iin_measure_num_矩形卡尺)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_灰度阈值_矩形卡尺)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_len2_矩形卡尺)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_len1_矩形卡尺)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dIn_StandCol)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_AngleExtent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dIn_StandRow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_AngleStart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_MinSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_Contrast_High)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_Contrast_Low)).BeginInit();
            this.groupBoxVision.SuspendLayout();
            this.SuspendLayout();
            // 
            // lab_注释
            // 
            this.lab_注释.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.lab_注释.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab_注释.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lab_注释.ForeColor = System.Drawing.Color.Black;
            this.lab_注释.Location = new System.Drawing.Point(314, 10);
            this.lab_注释.Name = "lab_注释";
            this.lab_注释.Size = new System.Drawing.Size(156, 32);
            this.lab_注释.TabIndex = 88;
            this.lab_注释.Text = "注释：";
            // 
            // btn_NoneImage
            // 
            this.btn_NoneImage.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_NoneImage.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_NoneImage.FocusCuesEnabled = false;
            this.btn_NoneImage.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_NoneImage.HotTrackingStyle = DevComponents.DotNetBar.eHotTrackingStyle.Color;
            this.btn_NoneImage.Location = new System.Drawing.Point(179, 10);
            this.btn_NoneImage.Name = "btn_NoneImage";
            this.btn_NoneImage.Size = new System.Drawing.Size(43, 34);
            this.btn_NoneImage.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_NoneImage.Symbol = "";
            this.btn_NoneImage.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_NoneImage.TabIndex = 81;
            this.btn_NoneImage.Tooltip = "取消";
            this.btn_NoneImage.Click += new System.EventHandler(this.btn_NoneImage_Click);
            // 
            // btn_SaveImage
            // 
            this.btn_SaveImage.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_SaveImage.BackColor = System.Drawing.Color.Transparent;
            this.btn_SaveImage.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_SaveImage.FocusCuesEnabled = false;
            this.btn_SaveImage.HotTrackingStyle = DevComponents.DotNetBar.eHotTrackingStyle.Color;
            this.btn_SaveImage.Location = new System.Drawing.Point(265, 10);
            this.btn_SaveImage.Name = "btn_SaveImage";
            this.btn_SaveImage.Size = new System.Drawing.Size(43, 34);
            this.btn_SaveImage.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_SaveImage.Symbol = "";
            this.btn_SaveImage.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_SaveImage.TabIndex = 83;
            this.btn_SaveImage.Tooltip = "保存图像";
            this.btn_SaveImage.Click += new System.EventHandler(this.btn_SaveImage_Click);
            // 
            // btn_OneShot
            // 
            this.btn_OneShot.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_OneShot.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_OneShot.FocusCuesEnabled = false;
            this.btn_OneShot.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_OneShot.HotTrackingStyle = DevComponents.DotNetBar.eHotTrackingStyle.Color;
            this.btn_OneShot.Location = new System.Drawing.Point(5, 10);
            this.btn_OneShot.Name = "btn_OneShot";
            this.btn_OneShot.Size = new System.Drawing.Size(43, 34);
            this.btn_OneShot.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_OneShot.Symbol = "";
            this.btn_OneShot.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_OneShot.TabIndex = 82;
            this.btn_OneShot.Tooltip = "单帧";
            this.btn_OneShot.Click += new System.EventHandler(this.btn_OneShot_Click);
            // 
            // btn_ScaleImage
            // 
            this.btn_ScaleImage.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_ScaleImage.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_ScaleImage.Enabled = false;
            this.btn_ScaleImage.FocusCuesEnabled = false;
            this.btn_ScaleImage.HotTrackingStyle = DevComponents.DotNetBar.eHotTrackingStyle.Color;
            this.btn_ScaleImage.Location = new System.Drawing.Point(136, 10);
            this.btn_ScaleImage.Name = "btn_ScaleImage";
            this.btn_ScaleImage.Size = new System.Drawing.Size(43, 34);
            this.btn_ScaleImage.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_ScaleImage.Symbol = "";
            this.btn_ScaleImage.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_ScaleImage.TabIndex = 84;
            this.btn_ScaleImage.Tooltip = "图像缩放";
            this.btn_ScaleImage.Click += new System.EventHandler(this.btn_ScaleImage_Click);
            // 
            // btn_MoveImage
            // 
            this.btn_MoveImage.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_MoveImage.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_MoveImage.Enabled = false;
            this.btn_MoveImage.FocusCuesEnabled = false;
            this.btn_MoveImage.HotTrackingStyle = DevComponents.DotNetBar.eHotTrackingStyle.Color;
            this.btn_MoveImage.Location = new System.Drawing.Point(93, 10);
            this.btn_MoveImage.Name = "btn_MoveImage";
            this.btn_MoveImage.Size = new System.Drawing.Size(43, 34);
            this.btn_MoveImage.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_MoveImage.Symbol = "";
            this.btn_MoveImage.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_MoveImage.TabIndex = 85;
            this.btn_MoveImage.Tooltip = "图像移动";
            this.btn_MoveImage.Click += new System.EventHandler(this.btn_MoveImage_Click);
            // 
            // btn_OpenImage
            // 
            this.btn_OpenImage.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_OpenImage.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_OpenImage.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_OpenImage.FocusCuesEnabled = false;
            this.btn_OpenImage.HotTrackingStyle = DevComponents.DotNetBar.eHotTrackingStyle.Color;
            this.btn_OpenImage.Location = new System.Drawing.Point(222, 12);
            this.btn_OpenImage.Name = "btn_OpenImage";
            this.btn_OpenImage.Size = new System.Drawing.Size(43, 34);
            this.btn_OpenImage.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_OpenImage.Symbol = "";
            this.btn_OpenImage.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_OpenImage.TabIndex = 83;
            this.btn_OpenImage.Tooltip = "打开图像";
            this.btn_OpenImage.Click += new System.EventHandler(this.btn_OpenImage_Click);
            // 
            // btn_ContinueGrap
            // 
            this.btn_ContinueGrap.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_ContinueGrap.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_ContinueGrap.FocusCuesEnabled = false;
            this.btn_ContinueGrap.HotTrackingStyle = DevComponents.DotNetBar.eHotTrackingStyle.Color;
            this.btn_ContinueGrap.Location = new System.Drawing.Point(50, 10);
            this.btn_ContinueGrap.Name = "btn_ContinueGrap";
            this.btn_ContinueGrap.Size = new System.Drawing.Size(43, 34);
            this.btn_ContinueGrap.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_ContinueGrap.Symbol = "";
            this.btn_ContinueGrap.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_ContinueGrap.TabIndex = 87;
            this.btn_ContinueGrap.Tooltip = "连续";
            this.btn_ContinueGrap.Click += new System.EventHandler(this.btn_ContinueGrap_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn_OneShot);
            this.groupBox1.Controls.Add(this.lab_注释);
            this.groupBox1.Controls.Add(this.btn_ContinueGrap);
            this.groupBox1.Controls.Add(this.btn_NoneImage);
            this.groupBox1.Controls.Add(this.btn_OpenImage);
            this.groupBox1.Controls.Add(this.btn_SaveImage);
            this.groupBox1.Controls.Add(this.btn_MoveImage);
            this.groupBox1.Controls.Add(this.btn_ScaleImage);
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(455, 50);
            this.groupBox1.TabIndex = 89;
            this.groupBox1.TabStop = false;
            // 
            // tab_CamPara
            // 
            this.tab_CamPara.GlobalItem = false;
            this.tab_CamPara.Name = "tab_CamPara";
            this.tab_CamPara.Text = "图\r\n像\r\n参\r\n数";
            // 
            // superTabControl1
            // 
            this.superTabControl1.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            // 
            // 
            // 
            this.superTabControl1.ControlBox.CloseBox.Name = "";
            // 
            // 
            // 
            this.superTabControl1.ControlBox.MenuBox.Name = "";
            this.superTabControl1.ControlBox.Name = "";
            this.superTabControl1.ControlBox.SubItems.AddRange(new DevComponents.DotNetBar.BaseItem[] {
            this.superTabControl1.ControlBox.MenuBox,
            this.superTabControl1.ControlBox.CloseBox});
            this.superTabControl1.Controls.Add(this.superTabControlPanel5);
            this.superTabControl1.Controls.Add(this.superTabControlPanel1);
            this.superTabControl1.Controls.Add(this.superTabControlPanel4);
            this.superTabControl1.Controls.Add(this.superTabControlPanel3);
            this.superTabControl1.Controls.Add(this.superTabControlPanel2);
            this.superTabControl1.Controls.Add(this.tabPanel_ShapeModel);
            this.superTabControl1.ForeColor = System.Drawing.Color.Black;
            this.superTabControl1.Location = new System.Drawing.Point(3, 16);
            this.superTabControl1.Name = "superTabControl1";
            this.superTabControl1.ReorderTabsEnabled = false;
            this.superTabControl1.SelectedTabFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold);
            this.superTabControl1.SelectedTabIndex = 0;
            this.superTabControl1.Size = new System.Drawing.Size(551, 528);
            this.superTabControl1.TabAlignment = DevComponents.DotNetBar.eTabStripAlignment.Left;
            this.superTabControl1.TabFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.superTabControl1.TabIndex = 90;
            this.superTabControl1.Tabs.AddRange(new DevComponents.DotNetBar.BaseItem[] {
            this.superTabItem1,
            this.tab_ModeLocation,
            this.superTabItem3,
            this.superTabItem5,
            this.superTabItem4,
            this.superTabItem2});
            this.superTabControl1.TabStyle = DevComponents.DotNetBar.eSuperTabStyle.WinMediaPlayer12;
            this.superTabControl1.Text = "固定坐标";
            // 
            // 
            //===== 2026-12-28 修改：原「图像参数」页 gp_SaveImg(图像保存)分组已并入新增的「数据检测」页，整块注释停用（旧代码保留在下面注释里）=====
            //// gp_SaveImg
            //// 
            //this.gp_SaveImg.BackColor = System.Drawing.Color.White;
            //this.gp_SaveImg.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            //this.gp_SaveImg.Controls.Add(this.CB_UseSaveOKImage);
            //this.gp_SaveImg.Controls.Add(this.CB_UseSaveNgImage);
            ////===== 2026-12-27 修改：“图像保存”分组加入效果图保存勾选与图片格式控件 =====
            //this.gp_SaveImg.Controls.Add(this.CB_UseSaveEffectImage);
            //this.gp_SaveImg.Controls.Add(this.labelX_ImgFormat);
            //this.gp_SaveImg.Controls.Add(this.cbx_ImageFormat);
            //this.gp_SaveImg.DisabledBackColor = System.Drawing.Color.Empty;
            //this.gp_SaveImg.Location = new System.Drawing.Point(10, 340);
            //this.gp_SaveImg.Name = "gp_SaveImg";
            ////===== 2026-12-27 修改：分组增加效果图勾选+图片格式下拉框，高度 96→180（旧代码保留在下面注释里）=====
            //this.gp_SaveImg.Size = new System.Drawing.Size(285, 180);
            ////this.gp_SaveImg.Size = new System.Drawing.Size(285, 96);
            //// 
            //// 
            //// 
            //this.gp_SaveImg.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            //this.gp_SaveImg.Style.BackColorGradientAngle = 90;
            //this.gp_SaveImg.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            //this.gp_SaveImg.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            //this.gp_SaveImg.Style.BorderBottomWidth = 1;
            //this.gp_SaveImg.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            //this.gp_SaveImg.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            //this.gp_SaveImg.Style.BorderLeftWidth = 1;
            //this.gp_SaveImg.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            //this.gp_SaveImg.Style.BorderRightWidth = 1;
            //this.gp_SaveImg.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            //this.gp_SaveImg.Style.BorderTopWidth = 1;
            //this.gp_SaveImg.Style.CornerDiameter = 4;
            //this.gp_SaveImg.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            //this.gp_SaveImg.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            //this.gp_SaveImg.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            //this.gp_SaveImg.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            //// 
            //// 
            //// 
            //this.gp_SaveImg.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            //// 
            //// 
            //// 
            //this.gp_SaveImg.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            //this.gp_SaveImg.TabIndex = 0;
            //this.gp_SaveImg.Text = "图像保存";
            // 
            // CB_UseSaveOKImage
            // 
            this.CB_UseSaveOKImage.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            //===== 2026-12-28 修改：CB_UseSaveOKImage 坐标(26,26)->(26,59)，改用 Form_PosCam 数据检测页布局（旧行保留在下面注释里）=====
            //this.CB_UseSaveOKImage.Location = new System.Drawing.Point(26, 26);
            this.CB_UseSaveOKImage.Location = new System.Drawing.Point(26, 59);
            this.CB_UseSaveOKImage.Name = "CB_UseSaveOKImage";
            this.CB_UseSaveOKImage.Size = new System.Drawing.Size(220, 26);
            this.CB_UseSaveOKImage.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            //===== 2026-12-28 修改：CB_UseSaveOKImage TabIndex，改用 Form_PosCam 数据检测页布局（旧行保留在下面注释里）=====
            //this.CB_UseSaveOKImage.TabIndex = 1;
            this.CB_UseSaveOKImage.TabIndex = 2;
            this.CB_UseSaveOKImage.Text = "启用OK图像保存";
            // 
            // CB_UseSaveNgImage
            // 
            this.CB_UseSaveNgImage.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            //===== 2026-12-28 修改：CB_UseSaveNgImage 坐标(26,60)->(26,93)，改用 Form_PosCam 数据检测页布局（旧行保留在下面注释里）=====
            //this.CB_UseSaveNgImage.Location = new System.Drawing.Point(26, 60);
            this.CB_UseSaveNgImage.Location = new System.Drawing.Point(26, 93);
            this.CB_UseSaveNgImage.Name = "CB_UseSaveNgImage";
            this.CB_UseSaveNgImage.Size = new System.Drawing.Size(220, 26);
            this.CB_UseSaveNgImage.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            //===== 2026-12-28 修改：CB_UseSaveNgImage TabIndex，改用 Form_PosCam 数据检测页布局（旧行保留在下面注释里）=====
            //this.CB_UseSaveNgImage.TabIndex = 2;
            this.CB_UseSaveNgImage.TabIndex = 3;
            this.CB_UseSaveNgImage.Text = "启用NG图像保存";
            // 
            // CB_UseSaveEffectImage
            // 
            //===== 2026-12-27 修改：新增“启用效果图保存”勾选 + “图片格式”下拉框（bmp/jpeg）=====
            this.CB_UseSaveEffectImage.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            //===== 2026-12-28 修改：CB_UseSaveEffectImage 坐标(26,94)->(305,52)，改用 Form_PosCam 数据检测页布局（旧行保留在下面注释里）=====
            //this.CB_UseSaveEffectImage.Location = new System.Drawing.Point(26, 94);
            this.CB_UseSaveEffectImage.Location = new System.Drawing.Point(305, 52);
            this.CB_UseSaveEffectImage.Name = "CB_UseSaveEffectImage";
            //===== 2026-12-28 修改：CB_UseSaveEffectImage 尺寸，改用 Form_PosCam 数据检测页布局（旧行保留在下面注释里）=====
            //this.CB_UseSaveEffectImage.Size = new System.Drawing.Size(220, 26);
            this.CB_UseSaveEffectImage.Size = new System.Drawing.Size(181, 26);
            this.CB_UseSaveEffectImage.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            //===== 2026-12-28 修改：CB_UseSaveEffectImage TabIndex，改用 Form_PosCam 数据检测页布局（旧行保留在下面注释里）=====
            //this.CB_UseSaveEffectImage.TabIndex = 3;
            this.CB_UseSaveEffectImage.TabIndex = 17;
            this.CB_UseSaveEffectImage.Text = "启用效果图保存";
            // 
            // labelX_ImgFormat
            // 
            this.labelX_ImgFormat.BackColor = System.Drawing.Color.Transparent;
            this.labelX_ImgFormat.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX_ImgFormat.ForeColor = System.Drawing.Color.Black;
            //===== 2026-12-28 修改：labelX_ImgFormat 坐标(26,134)->(26,476)，改用 Form_PosCam 数据检测页布局（旧行保留在下面注释里）=====
            //this.labelX_ImgFormat.Location = new System.Drawing.Point(26, 134);
            this.labelX_ImgFormat.Location = new System.Drawing.Point(26, 476);
            this.labelX_ImgFormat.Name = "labelX_ImgFormat";
            this.labelX_ImgFormat.Size = new System.Drawing.Size(100, 21);
            //===== 2026-12-28 修改：labelX_ImgFormat TabIndex，改用 Form_PosCam 数据检测页布局（旧行保留在下面注释里）=====
            //this.labelX_ImgFormat.TabIndex = 4;
            this.labelX_ImgFormat.TabIndex = 18;
            //===== 2026-12-27 修改：图片格式选择只作用于OK原图（NG原图/效果图固定bmp），标签改为“OK图片格式”（旧行保留在下面注释里）=====
            this.labelX_ImgFormat.Text = "OK图片格式：";
            //this.labelX_ImgFormat.Text = "图片格式：";
            this.labelX_ImgFormat.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // cbx_ImageFormat
            // 
            this.cbx_ImageFormat.DisplayMember = "Text";
            this.cbx_ImageFormat.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbx_ImageFormat.ForeColor = System.Drawing.Color.Black;
            this.cbx_ImageFormat.FormattingEnabled = true;
            this.cbx_ImageFormat.ItemHeight = 15;
            this.cbx_ImageFormat.Items.AddRange(new object[] {
            this.cbi_ImageFormat_bmp,
            this.cbi_ImageFormat_jpeg});
            //===== 2026-12-28 修改：cbx_ImageFormat 坐标(130,128)->(305,25)，改用 Form_PosCam 数据检测页布局（旧行保留在下面注释里）=====
            //this.cbx_ImageFormat.Location = new System.Drawing.Point(130, 128);
            this.cbx_ImageFormat.Location = new System.Drawing.Point(305, 25);
            this.cbx_ImageFormat.Name = "cbx_ImageFormat";
            //===== 2026-12-28 修改：cbx_ImageFormat 尺寸，改用 Form_PosCam 数据检测页布局（旧行保留在下面注释里）=====
            //this.cbx_ImageFormat.Size = new System.Drawing.Size(145, 21);
            this.cbx_ImageFormat.Size = new System.Drawing.Size(150, 21);
            this.cbx_ImageFormat.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            //===== 2026-12-28 修改：cbx_ImageFormat TabIndex，改用 Form_PosCam 数据检测页布局（旧行保留在下面注释里）=====
            //this.cbx_ImageFormat.TabIndex = 5;
            this.cbx_ImageFormat.TabIndex = 19;
            this.cbx_ImageFormat.Text = "bmp";
            // 
            // cbi_ImageFormat_bmp
            // 
            this.cbi_ImageFormat_bmp.Text = "bmp";
            // 
            // cbi_ImageFormat_jpeg
            // 
            this.cbi_ImageFormat_jpeg.Text = "jpeg";
            //===== 2026-12-28 修改：新增「数据检测」页（照 Form_PosCam 同款：数据检测参数分组 + 侧边“数据检测”页签；原「图像参数」页 gp_SaveImg 分组的存图勾选/图片格式已移到本页）=====
            // 
            // superTabControlPanel5
            // 
            this.superTabControlPanel5.Controls.Add(this.panel4);
            this.superTabControlPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.superTabControlPanel5.Location = new System.Drawing.Point(38, 0);
            this.superTabControlPanel5.Name = "superTabControlPanel5";
            this.superTabControlPanel5.Size = new System.Drawing.Size(513, 528);
            this.superTabControlPanel5.TabIndex = 0;
            this.superTabControlPanel5.TabItem = this.superTabItem2;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.gp_ImageDataCheck);
            this.panel4.Location = new System.Drawing.Point(3, 7);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(507, 518);
            this.panel4.TabIndex = 0;
            // 
            // gp_ImageDataCheck
            // 
            this.gp_ImageDataCheck.BackColor = System.Drawing.Color.White;
            this.gp_ImageDataCheck.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.gp_ImageDataCheck.Controls.Add(this.CB_UseImageDataCheck);
            this.gp_ImageDataCheck.Controls.Add(this.CB_UseSaveOKImage);
            this.gp_ImageDataCheck.Controls.Add(this.CB_UseSaveNgImage);
            this.gp_ImageDataCheck.Controls.Add(this.CB_UseSaveEffectImage);
            this.gp_ImageDataCheck.Controls.Add(this.labelX_ImgFormat);
            this.gp_ImageDataCheck.Controls.Add(this.cbx_ImageFormat);
            this.gp_ImageDataCheck.Controls.Add(this.labelX_BaseTitle);
            this.gp_ImageDataCheck.Controls.Add(this.labelX_BaseImageX);
            this.gp_ImageDataCheck.Controls.Add(this.din_BaseImageX);
            this.gp_ImageDataCheck.Controls.Add(this.labelX_BaseImageY);
            this.gp_ImageDataCheck.Controls.Add(this.din_BaseImageY);
            this.gp_ImageDataCheck.Controls.Add(this.labelX_BaseImageR);
            this.gp_ImageDataCheck.Controls.Add(this.din_BaseImageR);
            this.gp_ImageDataCheck.Controls.Add(this.btn_SetBaseFromTest);
            this.gp_ImageDataCheck.Controls.Add(this.labelX_LimitTitle);
            this.gp_ImageDataCheck.Controls.Add(this.labelX_LimitDX);
            this.gp_ImageDataCheck.Controls.Add(this.din_LimitDX);
            this.gp_ImageDataCheck.Controls.Add(this.labelX_LimitDY);
            this.gp_ImageDataCheck.Controls.Add(this.din_LimitDY);
            this.gp_ImageDataCheck.Controls.Add(this.labelX_LimitDR);
            this.gp_ImageDataCheck.Controls.Add(this.din_LimitDR);
            this.gp_ImageDataCheck.DisabledBackColor = System.Drawing.Color.Empty;
            this.gp_ImageDataCheck.Location = new System.Drawing.Point(6, 6);
            this.gp_ImageDataCheck.Name = "gp_ImageDataCheck";
            this.gp_ImageDataCheck.Size = new System.Drawing.Size(503, 500);
            // 
            // 
            // 
            this.gp_ImageDataCheck.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.gp_ImageDataCheck.Style.BackColorGradientAngle = 90;
            this.gp_ImageDataCheck.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.gp_ImageDataCheck.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.gp_ImageDataCheck.Style.BorderBottomWidth = 1;
            this.gp_ImageDataCheck.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.gp_ImageDataCheck.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.gp_ImageDataCheck.Style.BorderLeftWidth = 1;
            this.gp_ImageDataCheck.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.gp_ImageDataCheck.Style.BorderRightWidth = 1;
            this.gp_ImageDataCheck.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.gp_ImageDataCheck.Style.BorderTopWidth = 1;
            this.gp_ImageDataCheck.Style.CornerDiameter = 4;
            this.gp_ImageDataCheck.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.gp_ImageDataCheck.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.gp_ImageDataCheck.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.gp_ImageDataCheck.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.gp_ImageDataCheck.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.gp_ImageDataCheck.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.gp_ImageDataCheck.TabIndex = 0;
            this.gp_ImageDataCheck.Text = "数据检测参数";
            // 
            // CB_UseImageDataCheck
            // 
            this.CB_UseImageDataCheck.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.CB_UseImageDataCheck.Location = new System.Drawing.Point(26, 25);
            this.CB_UseImageDataCheck.Name = "CB_UseImageDataCheck";
            this.CB_UseImageDataCheck.Size = new System.Drawing.Size(220, 26);
            this.CB_UseImageDataCheck.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.CB_UseImageDataCheck.TabIndex = 1;
            this.CB_UseImageDataCheck.Text = "启用图像数据检查";
            // 
            // labelX_BaseTitle
            // 
            this.labelX_BaseTitle.BackColor = System.Drawing.Color.Transparent;
            this.labelX_BaseTitle.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX_BaseTitle.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelX_BaseTitle.ForeColor = System.Drawing.Color.Black;
            this.labelX_BaseTitle.Location = new System.Drawing.Point(18, 139);
            this.labelX_BaseTitle.Name = "labelX_BaseTitle";
            this.labelX_BaseTitle.Size = new System.Drawing.Size(120, 21);
            this.labelX_BaseTitle.TabIndex = 4;
            this.labelX_BaseTitle.Text = "基准图像";
            // 
            // labelX_BaseImageX
            // 
            this.labelX_BaseImageX.BackColor = System.Drawing.Color.Transparent;
            this.labelX_BaseImageX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX_BaseImageX.ForeColor = System.Drawing.Color.Black;
            this.labelX_BaseImageX.Location = new System.Drawing.Point(30, 177);
            this.labelX_BaseImageX.Name = "labelX_BaseImageX";
            this.labelX_BaseImageX.Size = new System.Drawing.Size(100, 21);
            this.labelX_BaseImageX.TabIndex = 5;
            this.labelX_BaseImageX.Text = "基准图像X：";
            this.labelX_BaseImageX.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // din_BaseImageX
            // 
            this.din_BaseImageX.AllowEmptyState = false;
            this.din_BaseImageX.BackColor = System.Drawing.Color.White;
            this.din_BaseImageX.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_BaseImageX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_BaseImageX.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_BaseImageX.DisplayFormat = "0.000";
            this.din_BaseImageX.ForeColor = System.Drawing.Color.Black;
            this.din_BaseImageX.Increment = 0.01D;
            this.din_BaseImageX.Location = new System.Drawing.Point(136, 171);
            this.din_BaseImageX.Name = "din_BaseImageX";
            this.din_BaseImageX.ShowUpDown = true;
            this.din_BaseImageX.Size = new System.Drawing.Size(150, 25);
            this.din_BaseImageX.TabIndex = 6;
            // 
            // labelX_BaseImageY
            // 
            this.labelX_BaseImageY.BackColor = System.Drawing.Color.Transparent;
            this.labelX_BaseImageY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX_BaseImageY.ForeColor = System.Drawing.Color.Black;
            this.labelX_BaseImageY.Location = new System.Drawing.Point(30, 215);
            this.labelX_BaseImageY.Name = "labelX_BaseImageY";
            this.labelX_BaseImageY.Size = new System.Drawing.Size(100, 21);
            this.labelX_BaseImageY.TabIndex = 7;
            this.labelX_BaseImageY.Text = "基准图像Y：";
            this.labelX_BaseImageY.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // din_BaseImageY
            // 
            this.din_BaseImageY.AllowEmptyState = false;
            this.din_BaseImageY.BackColor = System.Drawing.Color.White;
            this.din_BaseImageY.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_BaseImageY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_BaseImageY.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_BaseImageY.DisplayFormat = "0.000";
            this.din_BaseImageY.ForeColor = System.Drawing.Color.Black;
            this.din_BaseImageY.Increment = 0.01D;
            this.din_BaseImageY.Location = new System.Drawing.Point(136, 209);
            this.din_BaseImageY.Name = "din_BaseImageY";
            this.din_BaseImageY.ShowUpDown = true;
            this.din_BaseImageY.Size = new System.Drawing.Size(150, 25);
            this.din_BaseImageY.TabIndex = 8;
            // 
            // labelX_BaseImageR
            // 
            this.labelX_BaseImageR.BackColor = System.Drawing.Color.Transparent;
            this.labelX_BaseImageR.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX_BaseImageR.ForeColor = System.Drawing.Color.Black;
            this.labelX_BaseImageR.Location = new System.Drawing.Point(30, 253);
            this.labelX_BaseImageR.Name = "labelX_BaseImageR";
            this.labelX_BaseImageR.Size = new System.Drawing.Size(100, 21);
            this.labelX_BaseImageR.TabIndex = 9;
            this.labelX_BaseImageR.Text = "基准图像R：";
            this.labelX_BaseImageR.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // din_BaseImageR
            // 
            this.din_BaseImageR.AllowEmptyState = false;
            this.din_BaseImageR.BackColor = System.Drawing.Color.White;
            this.din_BaseImageR.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_BaseImageR.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_BaseImageR.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_BaseImageR.DisplayFormat = "0.000";
            this.din_BaseImageR.ForeColor = System.Drawing.Color.Black;
            this.din_BaseImageR.Increment = 0.01D;
            this.din_BaseImageR.Location = new System.Drawing.Point(136, 247);
            this.din_BaseImageR.Name = "din_BaseImageR";
            this.din_BaseImageR.ShowUpDown = true;
            this.din_BaseImageR.Size = new System.Drawing.Size(150, 25);
            this.din_BaseImageR.TabIndex = 10;
            // 
            // labelX_LimitTitle
            // 
            this.labelX_LimitTitle.BackColor = System.Drawing.Color.Transparent;
            this.labelX_LimitTitle.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX_LimitTitle.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.labelX_LimitTitle.ForeColor = System.Drawing.Color.Black;
            this.labelX_LimitTitle.Location = new System.Drawing.Point(18, 299);
            this.labelX_LimitTitle.Name = "labelX_LimitTitle";
            this.labelX_LimitTitle.Size = new System.Drawing.Size(120, 21);
            this.labelX_LimitTitle.TabIndex = 11;
            this.labelX_LimitTitle.Text = "允许偏差上限";
            // 
            // labelX_LimitDX
            // 
            this.labelX_LimitDX.BackColor = System.Drawing.Color.Transparent;
            this.labelX_LimitDX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX_LimitDX.ForeColor = System.Drawing.Color.Black;
            this.labelX_LimitDX.Location = new System.Drawing.Point(30, 333);
            this.labelX_LimitDX.Name = "labelX_LimitDX";
            this.labelX_LimitDX.Size = new System.Drawing.Size(100, 21);
            this.labelX_LimitDX.TabIndex = 12;
            this.labelX_LimitDX.Text = "上限X：";
            this.labelX_LimitDX.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // din_LimitDX
            // 
            this.din_LimitDX.AllowEmptyState = false;
            this.din_LimitDX.BackColor = System.Drawing.Color.White;
            this.din_LimitDX.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_LimitDX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_LimitDX.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_LimitDX.DisplayFormat = "0.000";
            this.din_LimitDX.ForeColor = System.Drawing.Color.Black;
            this.din_LimitDX.Increment = 0.01D;
            this.din_LimitDX.Location = new System.Drawing.Point(136, 327);
            this.din_LimitDX.Name = "din_LimitDX";
            this.din_LimitDX.ShowUpDown = true;
            this.din_LimitDX.Size = new System.Drawing.Size(150, 25);
            this.din_LimitDX.TabIndex = 13;
            // 
            // labelX_LimitDY
            // 
            this.labelX_LimitDY.BackColor = System.Drawing.Color.Transparent;
            this.labelX_LimitDY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX_LimitDY.ForeColor = System.Drawing.Color.Black;
            this.labelX_LimitDY.Location = new System.Drawing.Point(30, 371);
            this.labelX_LimitDY.Name = "labelX_LimitDY";
            this.labelX_LimitDY.Size = new System.Drawing.Size(100, 21);
            this.labelX_LimitDY.TabIndex = 14;
            this.labelX_LimitDY.Text = "上限Y：";
            this.labelX_LimitDY.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // din_LimitDY
            // 
            this.din_LimitDY.AllowEmptyState = false;
            this.din_LimitDY.BackColor = System.Drawing.Color.White;
            this.din_LimitDY.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_LimitDY.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_LimitDY.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_LimitDY.DisplayFormat = "0.000";
            this.din_LimitDY.ForeColor = System.Drawing.Color.Black;
            this.din_LimitDY.Increment = 0.01D;
            this.din_LimitDY.Location = new System.Drawing.Point(136, 365);
            this.din_LimitDY.Name = "din_LimitDY";
            this.din_LimitDY.ShowUpDown = true;
            this.din_LimitDY.Size = new System.Drawing.Size(150, 25);
            this.din_LimitDY.TabIndex = 15;
            // 
            // labelX_LimitDR
            // 
            this.labelX_LimitDR.BackColor = System.Drawing.Color.Transparent;
            this.labelX_LimitDR.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX_LimitDR.ForeColor = System.Drawing.Color.Black;
            this.labelX_LimitDR.Location = new System.Drawing.Point(30, 409);
            this.labelX_LimitDR.Name = "labelX_LimitDR";
            this.labelX_LimitDR.Size = new System.Drawing.Size(100, 21);
            this.labelX_LimitDR.TabIndex = 16;
            this.labelX_LimitDR.Text = "上限R：";
            this.labelX_LimitDR.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // din_LimitDR
            // 
            this.din_LimitDR.AllowEmptyState = false;
            this.din_LimitDR.BackColor = System.Drawing.Color.White;
            this.din_LimitDR.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_LimitDR.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_LimitDR.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_LimitDR.DisplayFormat = "0.000";
            this.din_LimitDR.ForeColor = System.Drawing.Color.Black;
            this.din_LimitDR.Increment = 0.01D;
            this.din_LimitDR.Location = new System.Drawing.Point(136, 403);
            this.din_LimitDR.Name = "din_LimitDR";
            this.din_LimitDR.ShowUpDown = true;
            this.din_LimitDR.Size = new System.Drawing.Size(150, 25);
            this.din_LimitDR.TabIndex = 17;
            // 
            // btn_SetBaseFromTest
            // 
            this.btn_SetBaseFromTest.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_SetBaseFromTest.BackColor = System.Drawing.Color.PeachPuff;
            this.btn_SetBaseFromTest.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.btn_SetBaseFromTest.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_SetBaseFromTest.Location = new System.Drawing.Point(306, 199);
            this.btn_SetBaseFromTest.Name = "btn_SetBaseFromTest";
            this.btn_SetBaseFromTest.Size = new System.Drawing.Size(150, 45);
            this.btn_SetBaseFromTest.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_SetBaseFromTest.TabIndex = 20;
            this.btn_SetBaseFromTest.Text = "取测试结果为基准";
            this.btn_SetBaseFromTest.Click += new System.EventHandler(this.btn_SetBaseFromTest_Click);
            // 
            // superTabItem2
            // 
            this.superTabItem2.AttachedControl = this.superTabControlPanel5;
            this.superTabItem2.GlobalItem = false;
            this.superTabItem2.Name = "superTabItem2";
            this.superTabItem2.Text = "数\r\n据\r\n检\r\n测";
            // superTabControlPanel1
            // 
            this.superTabControlPanel1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.superTabControlPanel1.Controls.Add(this.groupPanel2);
            this.superTabControlPanel1.Controls.Add(this.groupPanel8);
            //===== 2026-12-28 修改：“图像保存”分组已移到新增的「数据检测」页(superTabControlPanel5/gp_ImageDataCheck)，原添加行保留在下面注释里 =====
            //this.superTabControlPanel1.Controls.Add(this.gp_SaveImg);
            this.superTabControlPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.superTabControlPanel1.Location = new System.Drawing.Point(38, 0);
            this.superTabControlPanel1.Name = "superTabControlPanel1";
            this.superTabControlPanel1.Size = new System.Drawing.Size(513, 528);
            this.superTabControlPanel1.TabIndex = 1;
            this.superTabControlPanel1.TabItem = this.superTabItem1;
            // 
            // groupPanel2
            // 
            this.groupPanel2.BackColor = System.Drawing.Color.White;
            this.groupPanel2.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.groupPanel2.Controls.Add(this.iIn_Gain);
            this.groupPanel2.Controls.Add(this.iIn_ExpTime);
            this.groupPanel2.Controls.Add(this.sld_ExpTime);
            this.groupPanel2.Controls.Add(this.labelX3);
            this.groupPanel2.Controls.Add(this.sld_Gain);
            this.groupPanel2.DisabledBackColor = System.Drawing.Color.Empty;
            this.groupPanel2.Location = new System.Drawing.Point(10, 9);
            this.groupPanel2.Name = "groupPanel2";
            this.groupPanel2.Size = new System.Drawing.Size(285, 84);
            // 
            // 
            // 
            this.groupPanel2.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.groupPanel2.Style.BackColorGradientAngle = 90;
            this.groupPanel2.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.groupPanel2.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel2.Style.BorderBottomWidth = 1;
            this.groupPanel2.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.groupPanel2.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel2.Style.BorderLeftWidth = 1;
            this.groupPanel2.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel2.Style.BorderRightWidth = 1;
            this.groupPanel2.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel2.Style.BorderTopWidth = 1;
            this.groupPanel2.Style.CornerDiameter = 4;
            this.groupPanel2.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.groupPanel2.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.groupPanel2.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.groupPanel2.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.groupPanel2.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.groupPanel2.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.groupPanel2.TabIndex = 4;
            this.groupPanel2.Text = "相机硬件参数";
            // 
            // iIn_Gain
            // 
            this.iIn_Gain.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.iIn_Gain.BackgroundStyle.Class = "DateTimeInputBackground";
            this.iIn_Gain.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iIn_Gain.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iIn_Gain.ForeColor = System.Drawing.Color.Black;
            this.iIn_Gain.Location = new System.Drawing.Point(168, 34);
            this.iIn_Gain.Name = "iIn_Gain";
            this.iIn_Gain.ShowUpDown = true;
            this.iIn_Gain.Size = new System.Drawing.Size(80, 25);
            this.iIn_Gain.TabIndex = 5;
            this.iIn_Gain.Value = 11;
            this.iIn_Gain.ValueChanged += new System.EventHandler(this.iIn_Gain_ValueChanged);
            // 
            // iIn_ExpTime
            // 
            this.iIn_ExpTime.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.iIn_ExpTime.BackgroundStyle.Class = "DateTimeInputBackground";
            this.iIn_ExpTime.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iIn_ExpTime.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iIn_ExpTime.DisplayFormat = "0";
            this.iIn_ExpTime.ForeColor = System.Drawing.Color.Black;
            this.iIn_ExpTime.Location = new System.Drawing.Point(168, 7);
            this.iIn_ExpTime.Name = "iIn_ExpTime";
            this.iIn_ExpTime.ShowUpDown = true;
            this.iIn_ExpTime.Size = new System.Drawing.Size(80, 25);
            this.iIn_ExpTime.TabIndex = 5;
            this.iIn_ExpTime.Value = 1000;
            this.iIn_ExpTime.ValueChanged += new System.EventHandler(this.iIn_ExpTime_ValueChanged);
            // 
            // sld_ExpTime
            // 
            this.sld_ExpTime.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.sld_ExpTime.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.sld_ExpTime.ForeColor = System.Drawing.Color.Black;
            this.sld_ExpTime.Location = new System.Drawing.Point(3, 3);
            this.sld_ExpTime.Name = "sld_ExpTime";
            this.sld_ExpTime.Size = new System.Drawing.Size(159, 26);
            this.sld_ExpTime.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.sld_ExpTime.TabIndex = 0;
            this.sld_ExpTime.Text = "曝光时间";
            this.sld_ExpTime.Value = 0;
            this.sld_ExpTime.ValueChanged += new System.EventHandler(this.sld_ExpTime_ValueChanged);
            // 
            // labelX3
            // 
            this.labelX3.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX3.ForeColor = System.Drawing.Color.Black;
            this.labelX3.Location = new System.Drawing.Point(249, 7);
            this.labelX3.Name = "labelX3";
            this.labelX3.Size = new System.Drawing.Size(20, 23);
            this.labelX3.TabIndex = 3;
            this.labelX3.Text = "us";
            // 
            // sld_Gain
            // 
            this.sld_Gain.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.sld_Gain.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.sld_Gain.ForeColor = System.Drawing.Color.Black;
            this.sld_Gain.Location = new System.Drawing.Point(3, 29);
            this.sld_Gain.Name = "sld_Gain";
            this.sld_Gain.Size = new System.Drawing.Size(159, 29);
            this.sld_Gain.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.sld_Gain.TabIndex = 0;
            this.sld_Gain.Text = "增益";
            this.sld_Gain.Value = 0;
            this.sld_Gain.ValueChanged += new System.EventHandler(this.sld_Gain_ValueChanged);
            // 
            // groupPanel8
            // 
            this.groupPanel8.BackColor = System.Drawing.Color.White;
            this.groupPanel8.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.groupPanel8.Controls.Add(this.panel2);
            this.groupPanel8.Controls.Add(this.cbx_UsePreProcess);
            this.groupPanel8.Controls.Add(this.panel3);
            this.groupPanel8.DisabledBackColor = System.Drawing.Color.Empty;
            this.groupPanel8.Location = new System.Drawing.Point(10, 99);
            this.groupPanel8.Name = "groupPanel8";
            this.groupPanel8.Size = new System.Drawing.Size(285, 231);
            // 
            // 
            // 
            this.groupPanel8.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.groupPanel8.Style.BackColorGradientAngle = 90;
            this.groupPanel8.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.groupPanel8.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel8.Style.BorderBottomWidth = 1;
            this.groupPanel8.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.groupPanel8.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel8.Style.BorderLeftWidth = 1;
            this.groupPanel8.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel8.Style.BorderRightWidth = 1;
            this.groupPanel8.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel8.Style.BorderTopWidth = 1;
            this.groupPanel8.Style.CornerDiameter = 4;
            this.groupPanel8.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.groupPanel8.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.groupPanel8.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.groupPanel8.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.groupPanel8.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.groupPanel8.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.groupPanel8.TabIndex = 185;
            this.groupPanel8.Text = "图像预处理";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(211)))), ((int)(((byte)(211)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.sld_ImgLight);
            this.panel2.Controls.Add(this.iin_ImgLight);
            this.panel2.Controls.Add(this.iin_ImgScale);
            this.panel2.Controls.Add(this.sld_ImgScale);
            this.panel2.ForeColor = System.Drawing.Color.Black;
            this.panel2.Location = new System.Drawing.Point(3, 16);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(267, 55);
            this.panel2.TabIndex = 181;
            // 
            // sld_ImgLight
            // 
            this.sld_ImgLight.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.sld_ImgLight.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.sld_ImgLight.ForeColor = System.Drawing.Color.Black;
            this.sld_ImgLight.Location = new System.Drawing.Point(4, 27);
            this.sld_ImgLight.Maximum = 0;
            this.sld_ImgLight.Minimum = -600;
            this.sld_ImgLight.Name = "sld_ImgLight";
            this.sld_ImgLight.Size = new System.Drawing.Size(159, 26);
            this.sld_ImgLight.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.sld_ImgLight.TabIndex = 0;
            this.sld_ImgLight.Text = "亮度";
            this.sld_ImgLight.Value = 0;
            this.sld_ImgLight.ValueChanged += new System.EventHandler(this.sld_ImgLight_ValueChanged);
            // 
            // iin_ImgLight
            // 
            this.iin_ImgLight.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.iin_ImgLight.BackgroundStyle.Class = "DateTimeInputBackground";
            this.iin_ImgLight.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iin_ImgLight.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iin_ImgLight.DisplayFormat = "0";
            this.iin_ImgLight.ForeColor = System.Drawing.Color.Black;
            this.iin_ImgLight.Location = new System.Drawing.Point(171, 27);
            this.iin_ImgLight.MaxValue = 0;
            this.iin_ImgLight.MinValue = -600;
            this.iin_ImgLight.Name = "iin_ImgLight";
            this.iin_ImgLight.ShowUpDown = true;
            this.iin_ImgLight.Size = new System.Drawing.Size(80, 25);
            this.iin_ImgLight.TabIndex = 5;
            this.iin_ImgLight.ValueChanged += new System.EventHandler(this.iin_ImgLight_ValueChanged);
            // 
            // iin_ImgScale
            // 
            this.iin_ImgScale.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.iin_ImgScale.BackgroundStyle.Class = "DateTimeInputBackground";
            this.iin_ImgScale.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iin_ImgScale.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iin_ImgScale.DisplayFormat = "0";
            this.iin_ImgScale.ForeColor = System.Drawing.Color.Black;
            this.iin_ImgScale.Location = new System.Drawing.Point(171, 2);
            this.iin_ImgScale.MaxValue = 200;
            this.iin_ImgScale.MinValue = 1;
            this.iin_ImgScale.Name = "iin_ImgScale";
            this.iin_ImgScale.ShowUpDown = true;
            this.iin_ImgScale.Size = new System.Drawing.Size(80, 25);
            this.iin_ImgScale.TabIndex = 5;
            this.iin_ImgScale.Value = 10;
            this.iin_ImgScale.ValueChanged += new System.EventHandler(this.iin_ImgScale_ValueChanged);
            // 
            // sld_ImgScale
            // 
            this.sld_ImgScale.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.sld_ImgScale.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.sld_ImgScale.ForeColor = System.Drawing.Color.Black;
            this.sld_ImgScale.Location = new System.Drawing.Point(7, 2);
            this.sld_ImgScale.Maximum = 200;
            this.sld_ImgScale.Minimum = 1;
            this.sld_ImgScale.Name = "sld_ImgScale";
            this.sld_ImgScale.Size = new System.Drawing.Size(158, 26);
            this.sld_ImgScale.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.sld_ImgScale.TabIndex = 0;
            this.sld_ImgScale.Text = "比例系数";
            this.sld_ImgScale.Value = 0;
            this.sld_ImgScale.ValueChanged += new System.EventHandler(this.sld_ImgScale_ValueChanged);
            // 
            // cbx_UsePreProcess
            // 
            this.cbx_UsePreProcess.AutoSize = true;
            this.cbx_UsePreProcess.Location = new System.Drawing.Point(9, 174);
            this.cbx_UsePreProcess.Name = "cbx_UsePreProcess";
            this.cbx_UsePreProcess.Size = new System.Drawing.Size(112, 19);
            this.cbx_UsePreProcess.TabIndex = 180;
            this.cbx_UsePreProcess.Text = "启用预处理1";
            this.cbx_UsePreProcess.UseVisualStyleBackColor = true;
            this.cbx_UsePreProcess.CheckedChanged += new System.EventHandler(this.cbx_UsePreProcess_CheckedChanged);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(211)))), ((int)(((byte)(211)))));
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.sld_Factor);
            this.panel3.Controls.Add(this.iin_Factor);
            this.panel3.Controls.Add(this.iin_Mask);
            this.panel3.Controls.Add(this.sld_Mask);
            this.panel3.ForeColor = System.Drawing.Color.Black;
            this.panel3.Location = new System.Drawing.Point(3, 87);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(267, 55);
            this.panel3.TabIndex = 176;
            // 
            // sld_Factor
            // 
            this.sld_Factor.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.sld_Factor.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.sld_Factor.ForeColor = System.Drawing.Color.Black;
            this.sld_Factor.Location = new System.Drawing.Point(5, 27);
            this.sld_Factor.Maximum = 19;
            this.sld_Factor.Minimum = 1;
            this.sld_Factor.Name = "sld_Factor";
            this.sld_Factor.Size = new System.Drawing.Size(157, 26);
            this.sld_Factor.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.sld_Factor.TabIndex = 0;
            this.sld_Factor.Text = "等级";
            this.sld_Factor.Value = 0;
            this.sld_Factor.ValueChanged += new System.EventHandler(this.sld_Factor_ValueChanged);
            // 
            // iin_Factor
            // 
            this.iin_Factor.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.iin_Factor.BackgroundStyle.Class = "DateTimeInputBackground";
            this.iin_Factor.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iin_Factor.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iin_Factor.DisplayFormat = "0";
            this.iin_Factor.ForeColor = System.Drawing.Color.Black;
            this.iin_Factor.Location = new System.Drawing.Point(171, 27);
            this.iin_Factor.MaxValue = 30;
            this.iin_Factor.MinValue = 1;
            this.iin_Factor.Name = "iin_Factor";
            this.iin_Factor.ShowUpDown = true;
            this.iin_Factor.Size = new System.Drawing.Size(80, 25);
            this.iin_Factor.TabIndex = 5;
            this.iin_Factor.Value = 1;
            this.iin_Factor.ValueChanged += new System.EventHandler(this.iin_Factor_ValueChanged);
            // 
            // iin_Mask
            // 
            this.iin_Mask.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.iin_Mask.BackgroundStyle.Class = "DateTimeInputBackground";
            this.iin_Mask.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iin_Mask.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iin_Mask.DisplayFormat = "0";
            this.iin_Mask.ForeColor = System.Drawing.Color.Black;
            this.iin_Mask.Location = new System.Drawing.Point(171, 3);
            this.iin_Mask.MaxValue = 201;
            this.iin_Mask.MinValue = 3;
            this.iin_Mask.Name = "iin_Mask";
            this.iin_Mask.ShowUpDown = true;
            this.iin_Mask.Size = new System.Drawing.Size(80, 25);
            this.iin_Mask.TabIndex = 5;
            this.iin_Mask.Value = 7;
            this.iin_Mask.ValueChanged += new System.EventHandler(this.iin_Mask_ValueChanged);
            // 
            // sld_Mask
            // 
            this.sld_Mask.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.sld_Mask.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.sld_Mask.ForeColor = System.Drawing.Color.Black;
            this.sld_Mask.Location = new System.Drawing.Point(5, 3);
            this.sld_Mask.Maximum = 201;
            this.sld_Mask.Minimum = 3;
            this.sld_Mask.Name = "sld_Mask";
            this.sld_Mask.Size = new System.Drawing.Size(158, 26);
            this.sld_Mask.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.sld_Mask.TabIndex = 0;
            this.sld_Mask.Text = "增强";
            this.sld_Mask.Value = 0;
            this.sld_Mask.ValueChanged += new System.EventHandler(this.sld_Mask_ValueChanged);
            // 
            // superTabItem1
            // 
            this.superTabItem1.AttachedControl = this.superTabControlPanel1;
            this.superTabItem1.GlobalItem = false;
            this.superTabItem1.Name = "superTabItem1";
            this.superTabItem1.Text = "图\r\n像\r\n参\r\n数";
            // 
            // superTabControlPanel4
            // 
            this.superTabControlPanel4.Controls.Add(this.Rb_BlobFun1);
            this.superTabControlPanel4.Controls.Add(this.Rb_BlobFun2);
            this.superTabControlPanel4.Controls.Add(this.tab_BlobFun1);
            this.superTabControlPanel4.Controls.Add(this.SelectBlobToo);
            this.superTabControlPanel4.Controls.Add(this.label2);
            this.superTabControlPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.superTabControlPanel4.Location = new System.Drawing.Point(38, 0);
            this.superTabControlPanel4.Name = "superTabControlPanel4";
            this.superTabControlPanel4.Size = new System.Drawing.Size(513, 528);
            this.superTabControlPanel4.TabIndex = 0;
            this.superTabControlPanel4.TabItem = this.superTabItem5;
            // 
            // Rb_BlobFun1
            // 
            this.Rb_BlobFun1.AutoSize = true;
            this.Rb_BlobFun1.BackColor = System.Drawing.Color.White;
            this.Rb_BlobFun1.ForeColor = System.Drawing.Color.Black;
            this.Rb_BlobFun1.Location = new System.Drawing.Point(233, 9);
            this.Rb_BlobFun1.Name = "Rb_BlobFun1";
            this.Rb_BlobFun1.Size = new System.Drawing.Size(111, 19);
            this.Rb_BlobFun1.TabIndex = 199;
            this.Rb_BlobFun1.TabStop = true;
            this.Rb_BlobFun1.Text = "1、基础检测";
            this.Rb_BlobFun1.UseVisualStyleBackColor = false;
            this.Rb_BlobFun1.CheckedChanged += new System.EventHandler(this.Rb_BlobFun1_CheckedChanged);
            // 
            // Rb_BlobFun2
            // 
            this.Rb_BlobFun2.AutoSize = true;
            this.Rb_BlobFun2.BackColor = System.Drawing.Color.White;
            this.Rb_BlobFun2.ForeColor = System.Drawing.Color.Black;
            this.Rb_BlobFun2.Location = new System.Drawing.Point(350, 9);
            this.Rb_BlobFun2.Name = "Rb_BlobFun2";
            this.Rb_BlobFun2.Size = new System.Drawing.Size(111, 19);
            this.Rb_BlobFun2.TabIndex = 201;
            this.Rb_BlobFun2.TabStop = true;
            this.Rb_BlobFun2.Text = "2、异色检测";
            this.Rb_BlobFun2.UseVisualStyleBackColor = false;
            this.Rb_BlobFun2.CheckedChanged += new System.EventHandler(this.Rb_BlobFun2_CheckedChanged);
            // 
            // tab_BlobFun1
            // 
            this.tab_BlobFun1.BackColor = System.Drawing.Color.White;
            this.tab_BlobFun1.CanReorderTabs = true;
            this.tab_BlobFun1.Controls.Add(this.tabControlPanel4);
            this.tab_BlobFun1.Controls.Add(this.tab_BlobFun2);
            this.tab_BlobFun1.Controls.Add(this.tabControlPanel6);
            this.tab_BlobFun1.ForeColor = System.Drawing.Color.Black;
            this.tab_BlobFun1.Location = new System.Drawing.Point(16, 57);
            this.tab_BlobFun1.Name = "tab_BlobFun1";
            this.tab_BlobFun1.SelectedTabFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold);
            this.tab_BlobFun1.SelectedTabIndex = 1;
            this.tab_BlobFun1.Size = new System.Drawing.Size(489, 426);
            this.tab_BlobFun1.TabIndex = 198;
            this.tab_BlobFun1.TabLayoutType = DevComponents.DotNetBar.eTabLayoutType.FixedWithNavigationBox;
            this.tab_BlobFun1.Tabs.Add(this.tab_Fun1);
            this.tab_BlobFun1.Tabs.Add(this.tab_Fun2);
            this.tab_BlobFun1.Tabs.Add(this.tabItem6);
            this.tab_BlobFun1.Text = "tabControl6";
            // 
            // tabControlPanel4
            // 
            this.tabControlPanel4.Controls.Add(this.BlobDdataSave);
            this.tabControlPanel4.Controls.Add(this.dwg_Blob);
            this.tabControlPanel4.Controls.Add(this.Bt_BlobTest);
            this.tabControlPanel4.Controls.Add(this.Bt_BlobSearchRoi);
            this.tabControlPanel4.DisabledBackColor = System.Drawing.Color.Empty;
            this.tabControlPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlPanel4.Location = new System.Drawing.Point(0, 29);
            this.tabControlPanel4.Name = "tabControlPanel4";
            this.tabControlPanel4.Padding = new System.Windows.Forms.Padding(1);
            this.tabControlPanel4.Size = new System.Drawing.Size(489, 397);
            this.tabControlPanel4.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(179)))), ((int)(((byte)(231)))));
            this.tabControlPanel4.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(237)))), ((int)(((byte)(254)))));
            this.tabControlPanel4.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.tabControlPanel4.Style.BorderColor.Color = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(97)))), ((int)(((byte)(156)))));
            this.tabControlPanel4.Style.BorderSide = ((DevComponents.DotNetBar.eBorderSide)(((DevComponents.DotNetBar.eBorderSide.Left | DevComponents.DotNetBar.eBorderSide.Right) 
            | DevComponents.DotNetBar.eBorderSide.Bottom)));
            this.tabControlPanel4.Style.GradientAngle = 90;
            this.tabControlPanel4.TabIndex = 5;
            this.tabControlPanel4.TabItem = this.tab_Fun1;
            // 
            // BlobDdataSave
            // 
            this.BlobDdataSave.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.BlobDdataSave.BackColor = System.Drawing.SystemColors.Control;
            this.BlobDdataSave.Checked = true;
            this.BlobDdataSave.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.BlobDdataSave.FocusCuesEnabled = false;
            this.BlobDdataSave.Location = new System.Drawing.Point(153, 344);
            this.BlobDdataSave.Name = "BlobDdataSave";
            this.BlobDdataSave.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.BlobDdataSave.Size = new System.Drawing.Size(61, 36);
            this.BlobDdataSave.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.BlobDdataSave.SubItemsExpandWidth = 0;
            this.BlobDdataSave.SymbolSize = 16F;
            this.BlobDdataSave.TabIndex = 195;
            this.BlobDdataSave.Text = "保存";
            this.BlobDdataSave.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.BlobDdataSave.Tooltip = "搜索区域";
            this.BlobDdataSave.Click += new System.EventHandler(this.BlobDdataSave_Click);
            // 
            // dwg_Blob
            // 
            this.dwg_Blob.AllowUserToAddRows = false;
            this.dwg_Blob.AllowUserToDeleteRows = false;
            this.dwg_Blob.AllowUserToResizeColumns = false;
            this.dwg_Blob.AllowUserToResizeRows = false;
            this.dwg_Blob.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("宋体", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dwg_Blob.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dwg_Blob.ColumnHeadersHeight = 25;
            this.dwg_Blob.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.序号,
            this.参数名,
            this.参数值});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("宋体", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dwg_Blob.DefaultCellStyle = dataGridViewCellStyle2;
            this.dwg_Blob.EnableHeadersVisualStyles = false;
            this.dwg_Blob.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(170)))), ((int)(((byte)(170)))));
            this.dwg_Blob.Location = new System.Drawing.Point(3, 4);
            this.dwg_Blob.Name = "dwg_Blob";
            this.dwg_Blob.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("宋体", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dwg_Blob.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dwg_Blob.RowHeadersVisible = false;
            this.dwg_Blob.RowHeadersWidth = 30;
            this.dwg_Blob.RowTemplate.Height = 23;
            this.dwg_Blob.Size = new System.Drawing.Size(350, 334);
            this.dwg_Blob.TabIndex = 194;
            // 
            // 序号
            // 
            this.序号.HeaderText = "序号";
            this.序号.MinimumWidth = 6;
            this.序号.Name = "序号";
            this.序号.ReadOnly = true;
            this.序号.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.序号.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.序号.Width = 60;
            // 
            // 参数名
            // 
            this.参数名.HeaderText = "参数名";
            this.参数名.MinimumWidth = 6;
            this.参数名.Name = "参数名";
            this.参数名.ReadOnly = true;
            this.参数名.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.参数名.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.参数名.Width = 160;
            // 
            // 参数值
            // 
            this.参数值.HeaderText = "参数值";
            this.参数值.MinimumWidth = 6;
            this.参数值.Name = "参数值";
            this.参数值.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.参数值.Width = 125;
            // 
            // Bt_BlobTest
            // 
            this.Bt_BlobTest.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.Bt_BlobTest.BackColor = System.Drawing.SystemColors.Control;
            this.Bt_BlobTest.Checked = true;
            this.Bt_BlobTest.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.Bt_BlobTest.FocusCuesEnabled = false;
            this.Bt_BlobTest.Location = new System.Drawing.Point(83, 344);
            this.Bt_BlobTest.Name = "Bt_BlobTest";
            this.Bt_BlobTest.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.Bt_BlobTest.Size = new System.Drawing.Size(61, 36);
            this.Bt_BlobTest.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.Bt_BlobTest.SubItemsExpandWidth = 0;
            this.Bt_BlobTest.SymbolSize = 16F;
            this.Bt_BlobTest.TabIndex = 196;
            this.Bt_BlobTest.Text = "测试";
            this.Bt_BlobTest.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.Bt_BlobTest.Tooltip = "搜索区域";
            this.Bt_BlobTest.Click += new System.EventHandler(this.Bt_BlobTest_Click);
            // 
            // Bt_BlobSearchRoi
            // 
            this.Bt_BlobSearchRoi.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.Bt_BlobSearchRoi.BackColor = System.Drawing.SystemColors.Control;
            this.Bt_BlobSearchRoi.Checked = true;
            this.Bt_BlobSearchRoi.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.Bt_BlobSearchRoi.FocusCuesEnabled = false;
            this.Bt_BlobSearchRoi.Location = new System.Drawing.Point(6, 344);
            this.Bt_BlobSearchRoi.Name = "Bt_BlobSearchRoi";
            this.Bt_BlobSearchRoi.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.Bt_BlobSearchRoi.Size = new System.Drawing.Size(61, 36);
            this.Bt_BlobSearchRoi.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.Bt_BlobSearchRoi.SubItemsExpandWidth = 0;
            this.Bt_BlobSearchRoi.SymbolSize = 16F;
            this.Bt_BlobSearchRoi.TabIndex = 197;
            this.Bt_BlobSearchRoi.Text = "搜索区域";
            this.Bt_BlobSearchRoi.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.Bt_BlobSearchRoi.Tooltip = "搜索区域";
            this.Bt_BlobSearchRoi.Click += new System.EventHandler(this.Bt_BlobSearchRoi_Click);
            // 
            // tab_Fun1
            // 
            this.tab_Fun1.AttachedControl = this.tabControlPanel4;
            this.tab_Fun1.Name = "tab_Fun1";
            this.tab_Fun1.Text = "基本斑点";
            // 
            // tab_BlobFun2
            // 
            this.tab_BlobFun2.Controls.Add(this.panel1);
            this.tab_BlobFun2.Controls.Add(this.dwg_Blob2);
            this.tab_BlobFun2.Controls.Add(this.bt_BlobFun2Save);
            this.tab_BlobFun2.Controls.Add(this.bt_BlobFun2Test);
            this.tab_BlobFun2.DisabledBackColor = System.Drawing.Color.Empty;
            this.tab_BlobFun2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tab_BlobFun2.Location = new System.Drawing.Point(0, 29);
            this.tab_BlobFun2.Name = "tab_BlobFun2";
            this.tab_BlobFun2.Padding = new System.Windows.Forms.Padding(1);
            this.tab_BlobFun2.Size = new System.Drawing.Size(489, 397);
            this.tab_BlobFun2.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(179)))), ((int)(((byte)(231)))));
            this.tab_BlobFun2.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(237)))), ((int)(((byte)(254)))));
            this.tab_BlobFun2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.tab_BlobFun2.Style.BorderColor.Color = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(97)))), ((int)(((byte)(156)))));
            this.tab_BlobFun2.Style.BorderSide = ((DevComponents.DotNetBar.eBorderSide)(((DevComponents.DotNetBar.eBorderSide.Left | DevComponents.DotNetBar.eBorderSide.Right) 
            | DevComponents.DotNetBar.eBorderSide.Bottom)));
            this.tab_BlobFun2.Style.GradientAngle = 90;
            this.tab_BlobFun2.TabIndex = 1;
            this.tab_BlobFun2.TabItem = this.tab_Fun2;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(211)))), ((int)(((byte)(211)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.SliAdd);
            this.panel1.Controls.Add(this.SliMult);
            this.panel1.ForeColor = System.Drawing.Color.Black;
            this.panel1.Location = new System.Drawing.Point(319, 52);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(163, 55);
            this.panel1.TabIndex = 200;
            // 
            // SliAdd
            // 
            this.SliAdd.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.SliAdd.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.SliAdd.ForeColor = System.Drawing.Color.Black;
            this.SliAdd.Location = new System.Drawing.Point(4, 27);
            this.SliAdd.Maximum = 0;
            this.SliAdd.Minimum = -600;
            this.SliAdd.Name = "SliAdd";
            this.SliAdd.Size = new System.Drawing.Size(159, 26);
            this.SliAdd.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.SliAdd.TabIndex = 0;
            this.SliAdd.Text = "亮度";
            this.SliAdd.Value = 0;
            this.SliAdd.ValueChanged += new System.EventHandler(this.SliAdd_ValueChanged);
            // 
            // SliMult
            // 
            this.SliMult.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.SliMult.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.SliMult.ForeColor = System.Drawing.Color.Black;
            this.SliMult.Location = new System.Drawing.Point(4, -1);
            this.SliMult.Maximum = 200;
            this.SliMult.Minimum = 1;
            this.SliMult.Name = "SliMult";
            this.SliMult.Size = new System.Drawing.Size(158, 26);
            this.SliMult.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.SliMult.TabIndex = 0;
            this.SliMult.Text = "比例系数";
            this.SliMult.Value = 0;
            this.SliMult.ValueChanged += new System.EventHandler(this.SliMult_ValueChanged);
            // 
            // dwg_Blob2
            // 
            this.dwg_Blob2.AllowUserToAddRows = false;
            this.dwg_Blob2.AllowUserToDeleteRows = false;
            this.dwg_Blob2.AllowUserToResizeColumns = false;
            this.dwg_Blob2.AllowUserToResizeRows = false;
            this.dwg_Blob2.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("宋体", 9F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dwg_Blob2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dwg_Blob2.ColumnHeadersHeight = 25;
            this.dwg_Blob2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("宋体", 9F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dwg_Blob2.DefaultCellStyle = dataGridViewCellStyle5;
            this.dwg_Blob2.EnableHeadersVisualStyles = false;
            this.dwg_Blob2.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(170)))), ((int)(((byte)(170)))));
            this.dwg_Blob2.Location = new System.Drawing.Point(4, 0);
            this.dwg_Blob2.Name = "dwg_Blob2";
            this.dwg_Blob2.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("宋体", 9F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dwg_Blob2.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dwg_Blob2.RowHeadersVisible = false;
            this.dwg_Blob2.RowHeadersWidth = 30;
            this.dwg_Blob2.RowTemplate.Height = 23;
            this.dwg_Blob2.Size = new System.Drawing.Size(312, 334);
            this.dwg_Blob2.TabIndex = 199;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "序号";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn1.Width = 40;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "参数名";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn2.Width = 160;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "参数值";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn3.Width = 125;
            // 
            // bt_BlobFun2Save
            // 
            this.bt_BlobFun2Save.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_BlobFun2Save.BackColor = System.Drawing.SystemColors.Control;
            this.bt_BlobFun2Save.Checked = true;
            this.bt_BlobFun2Save.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.bt_BlobFun2Save.FocusCuesEnabled = false;
            this.bt_BlobFun2Save.Location = new System.Drawing.Point(84, 344);
            this.bt_BlobFun2Save.Name = "bt_BlobFun2Save";
            this.bt_BlobFun2Save.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.bt_BlobFun2Save.Size = new System.Drawing.Size(61, 36);
            this.bt_BlobFun2Save.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.bt_BlobFun2Save.SubItemsExpandWidth = 0;
            this.bt_BlobFun2Save.SymbolSize = 16F;
            this.bt_BlobFun2Save.TabIndex = 197;
            this.bt_BlobFun2Save.Text = "保存";
            this.bt_BlobFun2Save.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.bt_BlobFun2Save.Tooltip = "搜索区域";
            this.bt_BlobFun2Save.Click += new System.EventHandler(this.bt_BlobFun2Save_Click);
            // 
            // bt_BlobFun2Test
            // 
            this.bt_BlobFun2Test.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.bt_BlobFun2Test.BackColor = System.Drawing.SystemColors.Control;
            this.bt_BlobFun2Test.Checked = true;
            this.bt_BlobFun2Test.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.bt_BlobFun2Test.FocusCuesEnabled = false;
            this.bt_BlobFun2Test.Location = new System.Drawing.Point(14, 344);
            this.bt_BlobFun2Test.Name = "bt_BlobFun2Test";
            this.bt_BlobFun2Test.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.bt_BlobFun2Test.Size = new System.Drawing.Size(61, 36);
            this.bt_BlobFun2Test.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.bt_BlobFun2Test.SubItemsExpandWidth = 0;
            this.bt_BlobFun2Test.SymbolSize = 16F;
            this.bt_BlobFun2Test.TabIndex = 198;
            this.bt_BlobFun2Test.Text = "测试";
            this.bt_BlobFun2Test.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.bt_BlobFun2Test.Tooltip = "搜索区域";
            this.bt_BlobFun2Test.Click += new System.EventHandler(this.bt_BlobFun2Test_Click);
            // 
            // tab_Fun2
            // 
            this.tab_Fun2.AttachedControl = this.tab_BlobFun2;
            this.tab_Fun2.Name = "tab_Fun2";
            this.tab_Fun2.Text = "白色异色检测";
            // 
            // tabControlPanel6
            // 
            this.tabControlPanel6.DisabledBackColor = System.Drawing.Color.Empty;
            this.tabControlPanel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlPanel6.Location = new System.Drawing.Point(0, 29);
            this.tabControlPanel6.Name = "tabControlPanel6";
            this.tabControlPanel6.Padding = new System.Windows.Forms.Padding(1);
            this.tabControlPanel6.Size = new System.Drawing.Size(489, 397);
            this.tabControlPanel6.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(179)))), ((int)(((byte)(231)))));
            this.tabControlPanel6.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(237)))), ((int)(((byte)(254)))));
            this.tabControlPanel6.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.tabControlPanel6.Style.BorderColor.Color = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(97)))), ((int)(((byte)(156)))));
            this.tabControlPanel6.Style.BorderSide = ((DevComponents.DotNetBar.eBorderSide)(((DevComponents.DotNetBar.eBorderSide.Left | DevComponents.DotNetBar.eBorderSide.Right) 
            | DevComponents.DotNetBar.eBorderSide.Bottom)));
            this.tabControlPanel6.Style.GradientAngle = 90;
            this.tabControlPanel6.TabIndex = 9;
            this.tabControlPanel6.TabItem = this.tabItem6;
            // 
            // tabItem6
            // 
            this.tabItem6.AttachedControl = this.tabControlPanel6;
            this.tabItem6.Name = "tabItem6";
            this.tabItem6.Text = "预留";
            this.tabItem6.Visible = false;
            // 
            // SelectBlobToo
            // 
            this.SelectBlobToo.DisplayMember = "Text";
            this.SelectBlobToo.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.SelectBlobToo.Font = new System.Drawing.Font("微软雅黑", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.SelectBlobToo.ForeColor = System.Drawing.Color.Black;
            this.SelectBlobToo.FormattingEnabled = true;
            this.SelectBlobToo.ItemHeight = 17;
            this.SelectBlobToo.Items.AddRange(new object[] {
            this.comboItem24,
            this.comboItem25,
            this.comboItem26,
            this.comboItem27,
            this.comboItem28,
            this.comboItem29,
            this.comboItem30,
            this.comboItem31,
            this.comboItem32,
            this.comboItem33,
            this.comboItem34,
            this.comboItem35,
            this.comboItem36,
            this.comboItem37,
            this.comboItem38,
            this.comboItem39,
            this.comboItem40,
            this.comboItem41,
            this.comboItem42,
            this.comboItem43,
            this.comboItem44,
            this.comboItem45,
            this.comboItem46});
            this.SelectBlobToo.Location = new System.Drawing.Point(68, 18);
            this.SelectBlobToo.Name = "SelectBlobToo";
            this.SelectBlobToo.Size = new System.Drawing.Size(145, 23);
            this.SelectBlobToo.Style = DevComponents.DotNetBar.eDotNetBarStyle.VS2005;
            this.SelectBlobToo.TabIndex = 192;
            this.SelectBlobToo.SelectedIndexChanged += new System.EventHandler(this.SelectBlobToo_SelectedIndexChanged);
            // 
            // comboItem24
            // 
            this.comboItem24.Text = "左料柄R轴_轴0";
            // 
            // comboItem25
            // 
            this.comboItem25.Text = "左料柄进退轴_轴1";
            // 
            // comboItem26
            // 
            this.comboItem26.Text = "左剪切轴_轴2";
            // 
            // comboItem27
            // 
            this.comboItem27.Text = "左夹爪进退Y轴_轴3";
            // 
            // comboItem28
            // 
            this.comboItem28.Text = "右料柄R轴_轴4";
            // 
            // comboItem29
            // 
            this.comboItem29.Text = "右料柄进退轴_轴5";
            // 
            // comboItem30
            // 
            this.comboItem30.Text = "右剪切轴_轴6";
            // 
            // comboItem31
            // 
            this.comboItem31.Text = "右夹爪进退Y轴_轴7";
            // 
            // comboItem32
            // 
            this.comboItem32.Text = "左摆盘Z轴_轴8";
            // 
            // comboItem33
            // 
            this.comboItem33.Text = "右摆盘Z轴_轴9";
            // 
            // comboItem34
            // 
            this.comboItem34.Text = "上载板进出轴_轴10";
            // 
            // comboItem35
            // 
            this.comboItem35.Text = "下载板进出轴_轴11";
            // 
            // comboItem36
            // 
            this.comboItem36.Text = "料盘取放X轴_轴12";
            // 
            // comboItem37
            // 
            this.comboItem37.Text = "料盘取放Y轴_轴13";
            // 
            // comboItem38
            // 
            this.comboItem38.Text = "料盘取放Z轴_轴14";
            // 
            // comboItem39
            // 
            this.comboItem39.Text = "仓储升降轴_轴15";
            // 
            // comboItem40
            // 
            this.comboItem40.Text = "左剪切进退轴_轴16";
            // 
            // comboItem41
            // 
            this.comboItem41.Text = "右剪切进退轴_轴17";
            // 
            // comboItem42
            // 
            this.comboItem42.Text = "左摆盘X轴_轴18";
            // 
            // comboItem43
            // 
            this.comboItem43.Text = "右摆盘X轴_轴19";
            // 
            // comboItem44
            // 
            this.comboItem44.Text = "摆盘Y轴_轴20";
            // 
            // comboItem45
            // 
            this.comboItem45.Text = "外置接料Z轴_轴21";
            // 
            // comboItem46
            // 
            this.comboItem46.Text = "摆盘Y调节轴_轴22";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 15);
            this.label2.TabIndex = 193;
            this.label2.Text = "工具选择";
            // 
            // superTabItem5
            // 
            this.superTabItem5.AttachedControl = this.superTabControlPanel4;
            this.superTabItem5.GlobalItem = false;
            this.superTabItem5.Name = "superTabItem5";
            this.superTabItem5.Text = "斑\r\n点\r\n检\r\n测\r\n";
            // 
            // superTabControlPanel3
            // 
            this.superTabControlPanel3.Controls.Add(this.rbtn_Line_Mark);
            this.superTabControlPanel3.Controls.Add(this.rbtn_形态学_Mark);
            this.superTabControlPanel3.Controls.Add(this.rbtn_NCC_Mark);
            this.superTabControlPanel3.Controls.Add(this.rbtn_模板_Mark);
            this.superTabControlPanel3.Controls.Add(this.tabControl4);
            this.superTabControlPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.superTabControlPanel3.Location = new System.Drawing.Point(38, 0);
            this.superTabControlPanel3.Name = "superTabControlPanel3";
            this.superTabControlPanel3.Size = new System.Drawing.Size(513, 528);
            this.superTabControlPanel3.TabIndex = 0;
            this.superTabControlPanel3.TabItem = this.superTabItem4;
            // 
            // rbtn_Line_Mark
            // 
            this.rbtn_Line_Mark.AutoSize = true;
            this.rbtn_Line_Mark.BackColor = System.Drawing.Color.White;
            this.rbtn_Line_Mark.ForeColor = System.Drawing.Color.Black;
            this.rbtn_Line_Mark.Location = new System.Drawing.Point(420, 103);
            this.rbtn_Line_Mark.Name = "rbtn_Line_Mark";
            this.rbtn_Line_Mark.Size = new System.Drawing.Size(88, 19);
            this.rbtn_Line_Mark.TabIndex = 171;
            this.rbtn_Line_Mark.TabStop = true;
            this.rbtn_Line_Mark.Text = "直线检测";
            this.rbtn_Line_Mark.UseVisualStyleBackColor = false;
            this.rbtn_Line_Mark.CheckedChanged += new System.EventHandler(this.rbtn_Line_Mark_CheckedChanged);
            // 
            // rbtn_形态学_Mark
            // 
            this.rbtn_形态学_Mark.AutoSize = true;
            this.rbtn_形态学_Mark.BackColor = System.Drawing.Color.White;
            this.rbtn_形态学_Mark.ForeColor = System.Drawing.Color.Black;
            this.rbtn_形态学_Mark.Location = new System.Drawing.Point(419, 35);
            this.rbtn_形态学_Mark.Name = "rbtn_形态学_Mark";
            this.rbtn_形态学_Mark.Size = new System.Drawing.Size(73, 19);
            this.rbtn_形态学_Mark.TabIndex = 168;
            this.rbtn_形态学_Mark.TabStop = true;
            this.rbtn_形态学_Mark.Text = "形态学";
            this.rbtn_形态学_Mark.UseVisualStyleBackColor = false;
            this.rbtn_形态学_Mark.CheckedChanged += new System.EventHandler(this.rbtn_形态学_Mark_CheckedChanged);
            // 
            // rbtn_NCC_Mark
            // 
            this.rbtn_NCC_Mark.AutoSize = true;
            this.rbtn_NCC_Mark.BackColor = System.Drawing.Color.White;
            this.rbtn_NCC_Mark.ForeColor = System.Drawing.Color.Black;
            this.rbtn_NCC_Mark.Location = new System.Drawing.Point(419, 81);
            this.rbtn_NCC_Mark.Name = "rbtn_NCC_Mark";
            this.rbtn_NCC_Mark.Size = new System.Drawing.Size(52, 19);
            this.rbtn_NCC_Mark.TabIndex = 169;
            this.rbtn_NCC_Mark.TabStop = true;
            this.rbtn_NCC_Mark.Text = "NCC";
            this.rbtn_NCC_Mark.UseVisualStyleBackColor = false;
            this.rbtn_NCC_Mark.CheckedChanged += new System.EventHandler(this.rbtn_NCC_Mark_CheckedChanged);
            // 
            // rbtn_模板_Mark
            // 
            this.rbtn_模板_Mark.AutoSize = true;
            this.rbtn_模板_Mark.BackColor = System.Drawing.Color.White;
            this.rbtn_模板_Mark.ForeColor = System.Drawing.Color.Black;
            this.rbtn_模板_Mark.Location = new System.Drawing.Point(419, 58);
            this.rbtn_模板_Mark.Name = "rbtn_模板_Mark";
            this.rbtn_模板_Mark.Size = new System.Drawing.Size(58, 19);
            this.rbtn_模板_Mark.TabIndex = 170;
            this.rbtn_模板_Mark.TabStop = true;
            this.rbtn_模板_Mark.Text = "模板";
            this.rbtn_模板_Mark.UseVisualStyleBackColor = false;
            this.rbtn_模板_Mark.CheckedChanged += new System.EventHandler(this.rbtn_模板_Mark_CheckedChanged);
            // 
            // tabControl4
            // 
            this.tabControl4.BackColor = System.Drawing.Color.White;
            this.tabControl4.CanReorderTabs = true;
            this.tabControl4.Controls.Add(this.tabControlPanel2);
            this.tabControl4.Controls.Add(this.tabControlPanel3);
            this.tabControl4.Controls.Add(this.tabControlPanel1);
            this.tabControl4.ForeColor = System.Drawing.Color.Black;
            this.tabControl4.Location = new System.Drawing.Point(3, 3);
            this.tabControl4.Name = "tabControl4";
            this.tabControl4.SelectedTabFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold);
            this.tabControl4.SelectedTabIndex = 1;
            this.tabControl4.Size = new System.Drawing.Size(403, 489);
            this.tabControl4.TabIndex = 163;
            this.tabControl4.TabLayoutType = DevComponents.DotNetBar.eTabLayoutType.FixedWithNavigationBox;
            this.tabControl4.Tabs.Add(this.tabItem_形态学);
            this.tabControl4.Tabs.Add(this.tabItem_模板);
            this.tabControl4.Tabs.Add(this.tabItem_直线检测);
            this.tabControl4.Text = "tabControl4";
            // 
            // tabControlPanel2
            // 
            this.tabControlPanel2.Controls.Add(this.btn_测试形态学_Mark);
            this.tabControlPanel2.Controls.Add(this.groupPanel7);
            this.tabControlPanel2.Controls.Add(this.line1);
            this.tabControlPanel2.Controls.Add(this.labelX49);
            this.tabControlPanel2.Controls.Add(this.labelX48);
            this.tabControlPanel2.Controls.Add(this.labelX9);
            this.tabControlPanel2.Controls.Add(this.din_mark点膨胀_寻找Mark);
            this.tabControlPanel2.Controls.Add(this.din_灰度最大值_寻找Mark);
            this.tabControlPanel2.Controls.Add(this.din_内缩范围_寻找Mark);
            this.tabControlPanel2.Controls.Add(this.din_灰度最小值_寻找Mark);
            this.tabControlPanel2.DisabledBackColor = System.Drawing.Color.Empty;
            this.tabControlPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlPanel2.Location = new System.Drawing.Point(0, 29);
            this.tabControlPanel2.Name = "tabControlPanel2";
            this.tabControlPanel2.Padding = new System.Windows.Forms.Padding(1);
            this.tabControlPanel2.Size = new System.Drawing.Size(403, 460);
            this.tabControlPanel2.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(179)))), ((int)(((byte)(231)))));
            this.tabControlPanel2.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(237)))), ((int)(((byte)(254)))));
            this.tabControlPanel2.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.tabControlPanel2.Style.BorderColor.Color = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(97)))), ((int)(((byte)(156)))));
            this.tabControlPanel2.Style.BorderSide = ((DevComponents.DotNetBar.eBorderSide)(((DevComponents.DotNetBar.eBorderSide.Left | DevComponents.DotNetBar.eBorderSide.Right) 
            | DevComponents.DotNetBar.eBorderSide.Bottom)));
            this.tabControlPanel2.Style.GradientAngle = 90;
            this.tabControlPanel2.TabIndex = 5;
            this.tabControlPanel2.TabItem = this.tabItem_形态学;
            // 
            // btn_测试形态学_Mark
            // 
            this.btn_测试形态学_Mark.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_测试形态学_Mark.BackColor = System.Drawing.SystemColors.Control;
            this.btn_测试形态学_Mark.Checked = true;
            this.btn_测试形态学_Mark.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_测试形态学_Mark.FocusCuesEnabled = false;
            this.btn_测试形态学_Mark.Location = new System.Drawing.Point(256, 416);
            this.btn_测试形态学_Mark.Name = "btn_测试形态学_Mark";
            this.btn_测试形态学_Mark.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_测试形态学_Mark.Size = new System.Drawing.Size(97, 43);
            this.btn_测试形态学_Mark.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_测试形态学_Mark.SubItemsExpandWidth = 0;
            this.btn_测试形态学_Mark.Symbol = "";
            this.btn_测试形态学_Mark.SymbolSize = 16F;
            this.btn_测试形态学_Mark.TabIndex = 196;
            this.btn_测试形态学_Mark.Text = "测试Mark";
            this.btn_测试形态学_Mark.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_测试形态学_Mark.Tooltip = "测试模板";
            this.btn_测试形态学_Mark.Click += new System.EventHandler(this.btn_测试形态学_Mark_Click);
            // 
            // groupPanel7
            // 
            this.groupPanel7.BackColor = System.Drawing.Color.White;
            this.groupPanel7.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.groupPanel7.Controls.Add(this.labelX53);
            this.groupPanel7.Controls.Add(this.labelX35);
            this.groupPanel7.Controls.Add(this.labelX36);
            this.groupPanel7.Controls.Add(this.labelX47);
            this.groupPanel7.Controls.Add(this.labelX39);
            this.groupPanel7.Controls.Add(this.labelX38);
            this.groupPanel7.Controls.Add(this.labelX37);
            this.groupPanel7.Controls.Add(this.cbx_选择点_寻找Mark);
            this.groupPanel7.Controls.Add(this.btn_测圆_Mark);
            this.groupPanel7.Controls.Add(this.labelX34);
            this.groupPanel7.Controls.Add(this.btn_画圆_寻找Mark);
            this.groupPanel7.Controls.Add(this.din_分数_寻找Mark);
            this.groupPanel7.Controls.Add(this.din_半高_寻找Mark);
            this.groupPanel7.Controls.Add(this.cbx_测试方向_寻找Mark);
            this.groupPanel7.Controls.Add(this.din_阈值_寻找Mark);
            this.groupPanel7.Controls.Add(this.din_点数_寻找Mark);
            this.groupPanel7.Controls.Add(this.din_半宽_寻找Mark);
            this.groupPanel7.DisabledBackColor = System.Drawing.Color.Empty;
            this.groupPanel7.Location = new System.Drawing.Point(6, 6);
            this.groupPanel7.Name = "groupPanel7";
            this.groupPanel7.Size = new System.Drawing.Size(295, 317);
            // 
            // 
            // 
            this.groupPanel7.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.groupPanel7.Style.BackColorGradientAngle = 90;
            this.groupPanel7.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.groupPanel7.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel7.Style.BorderBottomWidth = 1;
            this.groupPanel7.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.groupPanel7.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel7.Style.BorderLeftWidth = 1;
            this.groupPanel7.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel7.Style.BorderRightWidth = 1;
            this.groupPanel7.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel7.Style.BorderTopWidth = 1;
            this.groupPanel7.Style.CornerDiameter = 4;
            this.groupPanel7.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.groupPanel7.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.groupPanel7.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.groupPanel7.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.groupPanel7.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.groupPanel7.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.groupPanel7.TabIndex = 195;
            this.groupPanel7.Text = "绘制区域";
            // 
            // labelX53
            // 
            this.labelX53.AutoSize = true;
            this.labelX53.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX53.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX53.ForeColor = System.Drawing.Color.Black;
            this.labelX53.Location = new System.Drawing.Point(30, 222);
            this.labelX53.Name = "labelX53";
            this.labelX53.Size = new System.Drawing.Size(54, 21);
            this.labelX53.TabIndex = 192;
            this.labelX53.Text = "选择点";
            this.labelX53.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX35
            // 
            this.labelX35.AutoSize = true;
            this.labelX35.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX35.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX35.ForeColor = System.Drawing.Color.Black;
            this.labelX35.Location = new System.Drawing.Point(43, 255);
            this.labelX35.Name = "labelX35";
            this.labelX35.Size = new System.Drawing.Size(38, 21);
            this.labelX35.TabIndex = 191;
            this.labelX35.Text = "分数";
            this.labelX35.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX36
            // 
            this.labelX36.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX36.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX36.ForeColor = System.Drawing.Color.Black;
            this.labelX36.Location = new System.Drawing.Point(23, 66);
            this.labelX36.Name = "labelX36";
            this.labelX36.Size = new System.Drawing.Size(51, 23);
            this.labelX36.TabIndex = 188;
            this.labelX36.Text = "半高度";
            this.labelX36.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX47
            // 
            this.labelX47.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX47.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX47.ForeColor = System.Drawing.Color.Black;
            this.labelX47.Location = new System.Drawing.Point(13, 125);
            this.labelX47.Name = "labelX47";
            this.labelX47.Size = new System.Drawing.Size(61, 23);
            this.labelX47.TabIndex = 186;
            this.labelX47.Text = "灰度阈值";
            this.labelX47.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX39
            // 
            this.labelX39.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX39.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX39.ForeColor = System.Drawing.Color.Black;
            this.labelX39.Location = new System.Drawing.Point(2, 154);
            this.labelX39.Name = "labelX39";
            this.labelX39.Size = new System.Drawing.Size(72, 23);
            this.labelX39.TabIndex = 189;
            this.labelX39.Text = "测试点数量";
            this.labelX39.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX38
            // 
            this.labelX38.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX38.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX38.ForeColor = System.Drawing.Color.Black;
            this.labelX38.Location = new System.Drawing.Point(25, 95);
            this.labelX38.Name = "labelX38";
            this.labelX38.Size = new System.Drawing.Size(49, 23);
            this.labelX38.TabIndex = 187;
            this.labelX38.Text = "半宽度";
            this.labelX38.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX37
            // 
            this.labelX37.AutoSize = true;
            this.labelX37.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX37.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX37.ForeColor = System.Drawing.Color.Black;
            this.labelX37.Location = new System.Drawing.Point(43, 189);
            this.labelX37.Name = "labelX37";
            this.labelX37.Size = new System.Drawing.Size(38, 21);
            this.labelX37.TabIndex = 190;
            this.labelX37.Text = "方向";
            this.labelX37.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // cbx_选择点_寻找Mark
            // 
            this.cbx_选择点_寻找Mark.DisplayMember = "Text";
            this.cbx_选择点_寻找Mark.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbx_选择点_寻找Mark.ForeColor = System.Drawing.Color.Black;
            this.cbx_选择点_寻找Mark.FormattingEnabled = true;
            this.cbx_选择点_寻找Mark.ItemHeight = 15;
            this.cbx_选择点_寻找Mark.Items.AddRange(new object[] {
            this.comboItem6,
            this.comboItem9});
            this.cbx_选择点_寻找Mark.Location = new System.Drawing.Point(88, 218);
            this.cbx_选择点_寻找Mark.Name = "cbx_选择点_寻找Mark";
            this.cbx_选择点_寻找Mark.Size = new System.Drawing.Size(95, 21);
            this.cbx_选择点_寻找Mark.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_选择点_寻找Mark.TabIndex = 185;
            this.cbx_选择点_寻找Mark.Text = "第一个点";
            // 
            // comboItem6
            // 
            this.comboItem6.Text = "第一个点";
            // 
            // comboItem9
            // 
            this.comboItem9.Text = "最后一个点";
            // 
            // btn_测圆_Mark
            // 
            this.btn_测圆_Mark.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_测圆_Mark.BackColor = System.Drawing.SystemColors.Control;
            this.btn_测圆_Mark.Checked = true;
            this.btn_测圆_Mark.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_测圆_Mark.FocusCuesEnabled = false;
            this.btn_测圆_Mark.Location = new System.Drawing.Point(200, 223);
            this.btn_测圆_Mark.Name = "btn_测圆_Mark";
            this.btn_测圆_Mark.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_测圆_Mark.Size = new System.Drawing.Size(86, 50);
            this.btn_测圆_Mark.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_测圆_Mark.SubItemsExpandWidth = 0;
            this.btn_测圆_Mark.Symbol = "";
            this.btn_测圆_Mark.SymbolSize = 16F;
            this.btn_测圆_Mark.TabIndex = 176;
            this.btn_测圆_Mark.Text = "测 圆";
            this.btn_测圆_Mark.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_测圆_Mark.Tooltip = "测试模板";
            this.btn_测圆_Mark.Click += new System.EventHandler(this.btn_测圆_Mark_Click);
            // 
            // labelX34
            // 
            this.labelX34.AutoSize = true;
            this.labelX34.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX34.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX34.ForeColor = System.Drawing.Color.Black;
            this.labelX34.Location = new System.Drawing.Point(161, 188);
            this.labelX34.Name = "labelX34";
            this.labelX34.Size = new System.Drawing.Size(85, 21);
            this.labelX34.TabIndex = 177;
            this.labelX34.Text = "(由内到外)";
            this.labelX34.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // btn_画圆_寻找Mark
            // 
            this.btn_画圆_寻找Mark.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_画圆_寻找Mark.BackColor = System.Drawing.Color.Transparent;
            this.btn_画圆_寻找Mark.Checked = true;
            this.btn_画圆_寻找Mark.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_画圆_寻找Mark.FocusCuesEnabled = false;
            this.btn_画圆_寻找Mark.Location = new System.Drawing.Point(25, 3);
            this.btn_画圆_寻找Mark.Name = "btn_画圆_寻找Mark";
            this.btn_画圆_寻找Mark.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_画圆_寻找Mark.Size = new System.Drawing.Size(82, 43);
            this.btn_画圆_寻找Mark.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_画圆_寻找Mark.SubItemsExpandWidth = 0;
            this.btn_画圆_寻找Mark.Symbol = "";
            this.btn_画圆_寻找Mark.SymbolSize = 12F;
            this.btn_画圆_寻找Mark.TabIndex = 129;
            this.btn_画圆_寻找Mark.Text = "画圆";
            this.btn_画圆_寻找Mark.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_画圆_寻找Mark.Tooltip = "感兴趣区域";
            this.btn_画圆_寻找Mark.Click += new System.EventHandler(this.btn_画圆_寻找Mark_Click);
            // 
            // din_分数_寻找Mark
            // 
            this.din_分数_寻找Mark.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_分数_寻找Mark.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_分数_寻找Mark.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_分数_寻找Mark.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_分数_寻找Mark.DisplayFormat = "0.0";
            this.din_分数_寻找Mark.ForeColor = System.Drawing.Color.Black;
            this.din_分数_寻找Mark.Increment = 0.1D;
            this.din_分数_寻找Mark.Location = new System.Drawing.Point(88, 251);
            this.din_分数_寻找Mark.MaxValue = 1D;
            this.din_分数_寻找Mark.MinValue = 0.1D;
            this.din_分数_寻找Mark.Name = "din_分数_寻找Mark";
            this.din_分数_寻找Mark.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.din_分数_寻找Mark.Size = new System.Drawing.Size(70, 25);
            this.din_分数_寻找Mark.TabIndex = 175;
            this.din_分数_寻找Mark.Value = 0.6D;
            // 
            // din_半高_寻找Mark
            // 
            this.din_半高_寻找Mark.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_半高_寻找Mark.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_半高_寻找Mark.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_半高_寻找Mark.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_半高_寻找Mark.DisplayFormat = "0";
            this.din_半高_寻找Mark.ForeColor = System.Drawing.Color.Black;
            this.din_半高_寻找Mark.Increment = 1D;
            this.din_半高_寻找Mark.Location = new System.Drawing.Point(91, 66);
            this.din_半高_寻找Mark.Name = "din_半高_寻找Mark";
            this.din_半高_寻找Mark.Size = new System.Drawing.Size(70, 25);
            this.din_半高_寻找Mark.TabIndex = 150;
            this.din_半高_寻找Mark.Value = 10D;
            // 
            // cbx_测试方向_寻找Mark
            // 
            this.cbx_测试方向_寻找Mark.DisplayMember = "Text";
            this.cbx_测试方向_寻找Mark.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbx_测试方向_寻找Mark.ForeColor = System.Drawing.Color.Black;
            this.cbx_测试方向_寻找Mark.FormattingEnabled = true;
            this.cbx_测试方向_寻找Mark.ItemHeight = 15;
            this.cbx_测试方向_寻找Mark.Items.AddRange(new object[] {
            this.comboItem1,
            this.comboItem2,
            this.comboItem3});
            this.cbx_测试方向_寻找Mark.Location = new System.Drawing.Point(89, 187);
            this.cbx_测试方向_寻找Mark.Name = "cbx_测试方向_寻找Mark";
            this.cbx_测试方向_寻找Mark.Size = new System.Drawing.Size(70, 21);
            this.cbx_测试方向_寻找Mark.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_测试方向_寻找Mark.TabIndex = 165;
            this.cbx_测试方向_寻找Mark.Text = "由亮到暗";
            // 
            // comboItem1
            // 
            this.comboItem1.Text = "由亮到暗";
            // 
            // comboItem2
            // 
            this.comboItem2.Text = "由暗到亮";
            // 
            // comboItem3
            // 
            this.comboItem3.Text = "不分方向";
            // 
            // din_阈值_寻找Mark
            // 
            this.din_阈值_寻找Mark.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_阈值_寻找Mark.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_阈值_寻找Mark.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_阈值_寻找Mark.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_阈值_寻找Mark.DisplayFormat = "0";
            this.din_阈值_寻找Mark.ForeColor = System.Drawing.Color.Black;
            this.din_阈值_寻找Mark.Increment = 1D;
            this.din_阈值_寻找Mark.Location = new System.Drawing.Point(90, 125);
            this.din_阈值_寻找Mark.Name = "din_阈值_寻找Mark";
            this.din_阈值_寻找Mark.Size = new System.Drawing.Size(70, 25);
            this.din_阈值_寻找Mark.TabIndex = 148;
            this.din_阈值_寻找Mark.Value = 30D;
            // 
            // din_点数_寻找Mark
            // 
            this.din_点数_寻找Mark.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_点数_寻找Mark.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_点数_寻找Mark.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_点数_寻找Mark.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_点数_寻找Mark.DisplayFormat = "0";
            this.din_点数_寻找Mark.ForeColor = System.Drawing.Color.Black;
            this.din_点数_寻找Mark.Location = new System.Drawing.Point(89, 154);
            this.din_点数_寻找Mark.Name = "din_点数_寻找Mark";
            this.din_点数_寻找Mark.Size = new System.Drawing.Size(70, 25);
            this.din_点数_寻找Mark.TabIndex = 163;
            this.din_点数_寻找Mark.Value = 50;
            // 
            // din_半宽_寻找Mark
            // 
            this.din_半宽_寻找Mark.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_半宽_寻找Mark.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_半宽_寻找Mark.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_半宽_寻找Mark.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_半宽_寻找Mark.DisplayFormat = "0";
            this.din_半宽_寻找Mark.ForeColor = System.Drawing.Color.Black;
            this.din_半宽_寻找Mark.Increment = 1D;
            this.din_半宽_寻找Mark.Location = new System.Drawing.Point(90, 95);
            this.din_半宽_寻找Mark.Name = "din_半宽_寻找Mark";
            this.din_半宽_寻找Mark.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.din_半宽_寻找Mark.Size = new System.Drawing.Size(70, 25);
            this.din_半宽_寻找Mark.TabIndex = 149;
            this.din_半宽_寻找Mark.Value = 5D;
            // 
            // line1
            // 
            this.line1.BackColor = System.Drawing.Color.Transparent;
            this.line1.ForeColor = System.Drawing.Color.Black;
            this.line1.Location = new System.Drawing.Point(171, 356);
            this.line1.Name = "line1";
            this.line1.Size = new System.Drawing.Size(17, 23);
            this.line1.TabIndex = 194;
            this.line1.Text = "line1";
            // 
            // labelX49
            // 
            this.labelX49.AutoSize = true;
            this.labelX49.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX49.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX49.ForeColor = System.Drawing.Color.Red;
            this.labelX49.Location = new System.Drawing.Point(13, 396);
            this.labelX49.Name = "labelX49";
            this.labelX49.Size = new System.Drawing.Size(100, 21);
            this.labelX49.TabIndex = 187;
            this.labelX49.Text = "Mark点膨胀：";
            this.labelX49.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX48
            // 
            this.labelX48.AutoSize = true;
            this.labelX48.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX48.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX48.ForeColor = System.Drawing.Color.Red;
            this.labelX48.Location = new System.Drawing.Point(22, 329);
            this.labelX48.Name = "labelX48";
            this.labelX48.Size = new System.Drawing.Size(85, 21);
            this.labelX48.TabIndex = 188;
            this.labelX48.Text = "内缩范围：";
            this.labelX48.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX9
            // 
            this.labelX9.AutoSize = true;
            this.labelX9.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX9.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX9.ForeColor = System.Drawing.Color.Red;
            this.labelX9.Location = new System.Drawing.Point(0, 358);
            this.labelX9.Name = "labelX9";
            this.labelX9.Size = new System.Drawing.Size(116, 21);
            this.labelX9.TabIndex = 189;
            this.labelX9.Text = "缺口灰度范围：";
            this.labelX9.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // din_mark点膨胀_寻找Mark
            // 
            this.din_mark点膨胀_寻找Mark.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_mark点膨胀_寻找Mark.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_mark点膨胀_寻找Mark.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_mark点膨胀_寻找Mark.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_mark点膨胀_寻找Mark.DisplayFormat = "0";
            this.din_mark点膨胀_寻找Mark.ForeColor = System.Drawing.Color.Black;
            this.din_mark点膨胀_寻找Mark.Increment = 1D;
            this.din_mark点膨胀_寻找Mark.Location = new System.Drawing.Point(98, 393);
            this.din_mark点膨胀_寻找Mark.Name = "din_mark点膨胀_寻找Mark";
            this.din_mark点膨胀_寻找Mark.Size = new System.Drawing.Size(70, 25);
            this.din_mark点膨胀_寻找Mark.TabIndex = 191;
            this.din_mark点膨胀_寻找Mark.Value = 5D;
            // 
            // din_灰度最大值_寻找Mark
            // 
            this.din_灰度最大值_寻找Mark.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_灰度最大值_寻找Mark.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_灰度最大值_寻找Mark.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_灰度最大值_寻找Mark.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_灰度最大值_寻找Mark.DisplayFormat = "0";
            this.din_灰度最大值_寻找Mark.ForeColor = System.Drawing.Color.Black;
            this.din_灰度最大值_寻找Mark.Increment = 1D;
            this.din_灰度最大值_寻找Mark.Location = new System.Drawing.Point(197, 356);
            this.din_灰度最大值_寻找Mark.Name = "din_灰度最大值_寻找Mark";
            this.din_灰度最大值_寻找Mark.Size = new System.Drawing.Size(70, 25);
            this.din_灰度最大值_寻找Mark.TabIndex = 190;
            this.din_灰度最大值_寻找Mark.Value = 50D;
            // 
            // din_内缩范围_寻找Mark
            // 
            this.din_内缩范围_寻找Mark.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_内缩范围_寻找Mark.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_内缩范围_寻找Mark.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_内缩范围_寻找Mark.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_内缩范围_寻找Mark.DisplayFormat = "0";
            this.din_内缩范围_寻找Mark.ForeColor = System.Drawing.Color.Black;
            this.din_内缩范围_寻找Mark.Increment = 1D;
            this.din_内缩范围_寻找Mark.Location = new System.Drawing.Point(96, 326);
            this.din_内缩范围_寻找Mark.Name = "din_内缩范围_寻找Mark";
            this.din_内缩范围_寻找Mark.Size = new System.Drawing.Size(70, 25);
            this.din_内缩范围_寻找Mark.TabIndex = 192;
            this.din_内缩范围_寻找Mark.Value = 30D;
            // 
            // din_灰度最小值_寻找Mark
            // 
            this.din_灰度最小值_寻找Mark.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_灰度最小值_寻找Mark.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_灰度最小值_寻找Mark.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_灰度最小值_寻找Mark.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_灰度最小值_寻找Mark.DisplayFormat = "0";
            this.din_灰度最小值_寻找Mark.ForeColor = System.Drawing.Color.Black;
            this.din_灰度最小值_寻找Mark.Increment = 1D;
            this.din_灰度最小值_寻找Mark.Location = new System.Drawing.Point(96, 356);
            this.din_灰度最小值_寻找Mark.Name = "din_灰度最小值_寻找Mark";
            this.din_灰度最小值_寻找Mark.Size = new System.Drawing.Size(70, 25);
            this.din_灰度最小值_寻找Mark.TabIndex = 193;
            // 
            // tabItem_形态学
            // 
            this.tabItem_形态学.AttachedControl = this.tabControlPanel2;
            this.tabItem_形态学.Name = "tabItem_形态学";
            this.tabItem_形态学.Text = "形态学";
            // 
            // tabControlPanel3
            // 
            this.tabControlPanel3.Controls.Add(this.groupPanel17);
            this.tabControlPanel3.DisabledBackColor = System.Drawing.Color.Empty;
            this.tabControlPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlPanel3.Location = new System.Drawing.Point(0, 29);
            this.tabControlPanel3.Name = "tabControlPanel3";
            this.tabControlPanel3.Padding = new System.Windows.Forms.Padding(1);
            this.tabControlPanel3.Size = new System.Drawing.Size(403, 460);
            this.tabControlPanel3.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(179)))), ((int)(((byte)(231)))));
            this.tabControlPanel3.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(237)))), ((int)(((byte)(254)))));
            this.tabControlPanel3.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.tabControlPanel3.Style.BorderColor.Color = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(97)))), ((int)(((byte)(156)))));
            this.tabControlPanel3.Style.BorderSide = ((DevComponents.DotNetBar.eBorderSide)(((DevComponents.DotNetBar.eBorderSide.Left | DevComponents.DotNetBar.eBorderSide.Right) 
            | DevComponents.DotNetBar.eBorderSide.Bottom)));
            this.tabControlPanel3.Style.GradientAngle = 90;
            this.tabControlPanel3.TabIndex = 9;
            this.tabControlPanel3.TabItem = this.tabItem_直线检测;
            // 
            // groupPanel17
            // 
            this.groupPanel17.BackColor = System.Drawing.Color.White;
            this.groupPanel17.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.groupPanel17.Controls.Add(this.btn_DrawLine);
            this.groupPanel17.Controls.Add(this.cbx_选择点);
            this.groupPanel17.Controls.Add(this.labelX61);
            this.groupPanel17.Controls.Add(this.checkBox3);
            this.groupPanel17.Controls.Add(this.labelX62);
            this.groupPanel17.Controls.Add(this.Bt_LineTest);
            this.groupPanel17.Controls.Add(this.din_分数);
            this.groupPanel17.Controls.Add(this.labelX63);
            this.groupPanel17.Controls.Add(this.cbx_测试方向);
            this.groupPanel17.Controls.Add(this.din_阈值);
            this.groupPanel17.Controls.Add(this.labelX64);
            this.groupPanel17.Controls.Add(this.din_半宽);
            this.groupPanel17.Controls.Add(this.din_点数);
            this.groupPanel17.Controls.Add(this.labelX66);
            this.groupPanel17.Controls.Add(this.labelX67);
            this.groupPanel17.Controls.Add(this.labelX68);
            this.groupPanel17.Controls.Add(this.din_半高);
            this.groupPanel17.DisabledBackColor = System.Drawing.Color.Empty;
            this.groupPanel17.Location = new System.Drawing.Point(5, 3);
            this.groupPanel17.Name = "groupPanel17";
            this.groupPanel17.Size = new System.Drawing.Size(384, 227);
            // 
            // 
            // 
            this.groupPanel17.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.groupPanel17.Style.BackColorGradientAngle = 90;
            this.groupPanel17.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.groupPanel17.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel17.Style.BorderBottomWidth = 1;
            this.groupPanel17.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.groupPanel17.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel17.Style.BorderLeftWidth = 1;
            this.groupPanel17.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel17.Style.BorderRightWidth = 1;
            this.groupPanel17.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel17.Style.BorderTopWidth = 1;
            this.groupPanel17.Style.CornerDiameter = 4;
            this.groupPanel17.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.groupPanel17.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.groupPanel17.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.groupPanel17.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.groupPanel17.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.groupPanel17.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.groupPanel17.TabIndex = 183;
            this.groupPanel17.Text = "直线角度检测";
            // 
            // btn_DrawLine
            // 
            this.btn_DrawLine.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_DrawLine.BackColor = System.Drawing.SystemColors.Control;
            this.btn_DrawLine.Checked = true;
            this.btn_DrawLine.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_DrawLine.FocusCuesEnabled = false;
            this.btn_DrawLine.Location = new System.Drawing.Point(227, 91);
            this.btn_DrawLine.Name = "btn_DrawLine";
            this.btn_DrawLine.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_DrawLine.Size = new System.Drawing.Size(118, 39);
            this.btn_DrawLine.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.btn_DrawLine.SubItemsExpandWidth = 0;
            this.btn_DrawLine.Symbol = "";
            this.btn_DrawLine.SymbolSize = 16F;
            this.btn_DrawLine.TabIndex = 184;
            this.btn_DrawLine.Text = "绘制直线";
            this.btn_DrawLine.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_DrawLine.Tooltip = "水平矩形";
            // 
            // cbx_选择点
            // 
            this.cbx_选择点.DisplayMember = "Text";
            this.cbx_选择点.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbx_选择点.ForeColor = System.Drawing.Color.Black;
            this.cbx_选择点.FormattingEnabled = true;
            this.cbx_选择点.ItemHeight = 15;
            this.cbx_选择点.Items.AddRange(new object[] {
            this.comboItem19,
            this.comboItem20});
            this.cbx_选择点.Location = new System.Drawing.Point(81, 144);
            this.cbx_选择点.Name = "cbx_选择点";
            this.cbx_选择点.Size = new System.Drawing.Size(78, 21);
            this.cbx_选择点.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_选择点.TabIndex = 183;
            this.cbx_选择点.Text = "第一个点";
            // 
            // comboItem19
            // 
            this.comboItem19.Text = "第一个点";
            // 
            // comboItem20
            // 
            this.comboItem20.Text = "最后一个点";
            // 
            // labelX61
            // 
            this.labelX61.AutoSize = true;
            this.labelX61.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX61.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX61.ForeColor = System.Drawing.Color.Black;
            this.labelX61.Location = new System.Drawing.Point(16, 147);
            this.labelX61.Name = "labelX61";
            this.labelX61.Size = new System.Drawing.Size(69, 21);
            this.labelX61.TabIndex = 182;
            this.labelX61.Text = "选择点：";
            this.labelX61.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.BackColor = System.Drawing.Color.Transparent;
            this.checkBox3.ForeColor = System.Drawing.Color.Black;
            this.checkBox3.Location = new System.Drawing.Point(256, 10);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(89, 19);
            this.checkBox3.TabIndex = 177;
            this.checkBox3.Text = "显示卡尺";
            this.checkBox3.UseVisualStyleBackColor = false;
            // 
            // labelX62
            // 
            this.labelX62.AutoSize = true;
            this.labelX62.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX62.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX62.ForeColor = System.Drawing.Color.Black;
            this.labelX62.Location = new System.Drawing.Point(30, 174);
            this.labelX62.Name = "labelX62";
            this.labelX62.Size = new System.Drawing.Size(54, 21);
            this.labelX62.TabIndex = 176;
            this.labelX62.Text = "分数：";
            this.labelX62.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // Bt_LineTest
            // 
            this.Bt_LineTest.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.Bt_LineTest.BackColor = System.Drawing.SystemColors.Control;
            this.Bt_LineTest.Checked = true;
            this.Bt_LineTest.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.Bt_LineTest.FocusCuesEnabled = false;
            this.Bt_LineTest.Location = new System.Drawing.Point(227, 158);
            this.Bt_LineTest.Name = "Bt_LineTest";
            this.Bt_LineTest.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.Bt_LineTest.Size = new System.Drawing.Size(118, 39);
            this.Bt_LineTest.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.Bt_LineTest.SubItemsExpandWidth = 0;
            this.Bt_LineTest.Symbol = "";
            this.Bt_LineTest.SymbolSize = 16F;
            this.Bt_LineTest.TabIndex = 133;
            this.Bt_LineTest.Text = "测 试";
            this.Bt_LineTest.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.Bt_LineTest.Tooltip = "测试模板";
            // 
            // din_分数
            // 
            this.din_分数.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_分数.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_分数.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_分数.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_分数.DisplayFormat = "0.0";
            this.din_分数.ForeColor = System.Drawing.Color.Black;
            this.din_分数.Increment = 0.1D;
            this.din_分数.Location = new System.Drawing.Point(81, 172);
            this.din_分数.MaxValue = 1D;
            this.din_分数.MinValue = 0.1D;
            this.din_分数.Name = "din_分数";
            this.din_分数.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.din_分数.Size = new System.Drawing.Size(70, 25);
            this.din_分数.TabIndex = 175;
            this.din_分数.Value = 0.6D;
            // 
            // labelX63
            // 
            this.labelX63.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX63.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX63.ForeColor = System.Drawing.Color.Black;
            this.labelX63.Location = new System.Drawing.Point(24, 3);
            this.labelX63.Name = "labelX63";
            this.labelX63.Size = new System.Drawing.Size(51, 23);
            this.labelX63.TabIndex = 153;
            this.labelX63.Text = "半高度";
            this.labelX63.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // cbx_测试方向
            // 
            this.cbx_测试方向.DisplayMember = "Text";
            this.cbx_测试方向.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbx_测试方向.ForeColor = System.Drawing.Color.Black;
            this.cbx_测试方向.FormattingEnabled = true;
            this.cbx_测试方向.ItemHeight = 15;
            this.cbx_测试方向.Items.AddRange(new object[] {
            this.comboItem21,
            this.comboItem22,
            this.comboItem23});
            this.cbx_测试方向.Location = new System.Drawing.Point(81, 117);
            this.cbx_测试方向.Name = "cbx_测试方向";
            this.cbx_测试方向.Size = new System.Drawing.Size(70, 21);
            this.cbx_测试方向.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_测试方向.TabIndex = 165;
            this.cbx_测试方向.Text = "由亮到暗";
            // 
            // comboItem21
            // 
            this.comboItem21.Text = "由亮到暗";
            // 
            // comboItem22
            // 
            this.comboItem22.Text = "由暗到亮";
            // 
            // comboItem23
            // 
            this.comboItem23.Text = "不分方向";
            // 
            // din_阈值
            // 
            this.din_阈值.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_阈值.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_阈值.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_阈值.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_阈值.DisplayFormat = "0";
            this.din_阈值.ForeColor = System.Drawing.Color.Black;
            this.din_阈值.Increment = 1D;
            this.din_阈值.Location = new System.Drawing.Point(81, 62);
            this.din_阈值.Name = "din_阈值";
            this.din_阈值.Size = new System.Drawing.Size(70, 25);
            this.din_阈值.TabIndex = 148;
            this.din_阈值.Value = 30D;
            // 
            // labelX64
            // 
            this.labelX64.AutoSize = true;
            this.labelX64.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX64.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX64.ForeColor = System.Drawing.Color.Black;
            this.labelX64.Location = new System.Drawing.Point(30, 120);
            this.labelX64.Name = "labelX64";
            this.labelX64.Size = new System.Drawing.Size(54, 21);
            this.labelX64.TabIndex = 164;
            this.labelX64.Text = "方向：";
            this.labelX64.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // din_半宽
            // 
            this.din_半宽.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_半宽.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_半宽.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_半宽.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_半宽.DisplayFormat = "0";
            this.din_半宽.ForeColor = System.Drawing.Color.Black;
            this.din_半宽.Increment = 1D;
            this.din_半宽.Location = new System.Drawing.Point(81, 32);
            this.din_半宽.Name = "din_半宽";
            this.din_半宽.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.din_半宽.Size = new System.Drawing.Size(70, 25);
            this.din_半宽.TabIndex = 149;
            this.din_半宽.Value = 5D;
            // 
            // din_点数
            // 
            this.din_点数.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_点数.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_点数.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_点数.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_点数.DisplayFormat = "0";
            this.din_点数.ForeColor = System.Drawing.Color.Black;
            this.din_点数.Location = new System.Drawing.Point(81, 91);
            this.din_点数.Name = "din_点数";
            this.din_点数.Size = new System.Drawing.Size(70, 25);
            this.din_点数.TabIndex = 163;
            this.din_点数.Value = 50;
            // 
            // labelX66
            // 
            this.labelX66.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX66.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX66.ForeColor = System.Drawing.Color.Black;
            this.labelX66.Location = new System.Drawing.Point(26, 32);
            this.labelX66.Name = "labelX66";
            this.labelX66.Size = new System.Drawing.Size(49, 23);
            this.labelX66.TabIndex = 152;
            this.labelX66.Text = "半宽度";
            this.labelX66.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX67
            // 
            this.labelX67.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX67.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX67.ForeColor = System.Drawing.Color.Black;
            this.labelX67.Location = new System.Drawing.Point(2, 91);
            this.labelX67.Name = "labelX67";
            this.labelX67.Size = new System.Drawing.Size(72, 23);
            this.labelX67.TabIndex = 162;
            this.labelX67.Text = "测试点数量";
            this.labelX67.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX68
            // 
            this.labelX68.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX68.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX68.ForeColor = System.Drawing.Color.Black;
            this.labelX68.Location = new System.Drawing.Point(18, 62);
            this.labelX68.Name = "labelX68";
            this.labelX68.Size = new System.Drawing.Size(61, 23);
            this.labelX68.TabIndex = 151;
            this.labelX68.Text = "灰度阈值";
            // 
            // din_半高
            // 
            this.din_半高.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_半高.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_半高.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_半高.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_半高.DisplayFormat = "0";
            this.din_半高.ForeColor = System.Drawing.Color.Black;
            this.din_半高.Increment = 1D;
            this.din_半高.Location = new System.Drawing.Point(81, 3);
            this.din_半高.Name = "din_半高";
            this.din_半高.Size = new System.Drawing.Size(70, 25);
            this.din_半高.TabIndex = 150;
            this.din_半高.Value = 10D;
            // 
            // tabItem_直线检测
            // 
            this.tabItem_直线检测.AttachedControl = this.tabControlPanel3;
            this.tabItem_直线检测.Name = "tabItem_直线检测";
            this.tabItem_直线检测.Text = "直线检测";
            // 
            // tabControlPanel1
            // 
            this.tabControlPanel1.Controls.Add(this.tabControl5);
            this.tabControlPanel1.Controls.Add(this.btn_FindModel_2);
            this.tabControlPanel1.Controls.Add(this.groupPanel6);
            this.tabControlPanel1.DisabledBackColor = System.Drawing.Color.Empty;
            this.tabControlPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlPanel1.Location = new System.Drawing.Point(0, 29);
            this.tabControlPanel1.Name = "tabControlPanel1";
            this.tabControlPanel1.Padding = new System.Windows.Forms.Padding(1);
            this.tabControlPanel1.Size = new System.Drawing.Size(403, 460);
            this.tabControlPanel1.Style.BackColor1.Color = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(179)))), ((int)(((byte)(231)))));
            this.tabControlPanel1.Style.BackColor2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(237)))), ((int)(((byte)(254)))));
            this.tabControlPanel1.Style.Border = DevComponents.DotNetBar.eBorderType.SingleLine;
            this.tabControlPanel1.Style.BorderColor.Color = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(97)))), ((int)(((byte)(156)))));
            this.tabControlPanel1.Style.BorderSide = ((DevComponents.DotNetBar.eBorderSide)(((DevComponents.DotNetBar.eBorderSide.Left | DevComponents.DotNetBar.eBorderSide.Right) 
            | DevComponents.DotNetBar.eBorderSide.Bottom)));
            this.tabControlPanel1.Style.GradientAngle = 90;
            this.tabControlPanel1.TabIndex = 1;
            this.tabControlPanel1.TabItem = this.tabItem_模板;
            // 
            // tabControl5
            // 
            this.tabControl5.Controls.Add(this.tabPage8);
            this.tabControl5.Controls.Add(this.tabPage10);
            this.tabControl5.Location = new System.Drawing.Point(3, 6);
            this.tabControl5.Name = "tabControl5";
            this.tabControl5.SelectedIndex = 0;
            this.tabControl5.Size = new System.Drawing.Size(396, 291);
            this.tabControl5.TabIndex = 161;
            // 
            // tabPage8
            // 
            this.tabPage8.Controls.Add(this.groupPanel5);
            this.tabPage8.Location = new System.Drawing.Point(4, 25);
            this.tabPage8.Name = "tabPage8";
            this.tabPage8.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage8.Size = new System.Drawing.Size(388, 262);
            this.tabPage8.TabIndex = 0;
            this.tabPage8.Text = "形状模版";
            this.tabPage8.UseVisualStyleBackColor = true;
            // 
            // groupPanel5
            // 
            this.groupPanel5.BackColor = System.Drawing.Color.White;
            this.groupPanel5.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.groupPanel5.Controls.Add(this.tabControl3);
            this.groupPanel5.Controls.Add(this.labelX11);
            this.groupPanel5.Controls.Add(this.btn_ModelROIRectangle_2);
            this.groupPanel5.Controls.Add(this.labelX12);
            this.groupPanel5.Controls.Add(this.din_AngleExtent_2);
            this.groupPanel5.Controls.Add(this.btn_CreateModel_2);
            this.groupPanel5.Controls.Add(this.labelX13);
            this.groupPanel5.Controls.Add(this.din_AngleStart_2);
            this.groupPanel5.Controls.Add(this.labelX14);
            this.groupPanel5.Controls.Add(this.iIn_MinSize_2);
            this.groupPanel5.Controls.Add(this.iIn_Contrast_2);
            this.groupPanel5.Controls.Add(this.iIn_MinContrast_2);
            this.groupPanel5.Controls.Add(this.labelX15);
            this.groupPanel5.DisabledBackColor = System.Drawing.Color.Empty;
            this.groupPanel5.Location = new System.Drawing.Point(8, 6);
            this.groupPanel5.Name = "groupPanel5";
            this.groupPanel5.Size = new System.Drawing.Size(374, 250);
            // 
            // 
            // 
            this.groupPanel5.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.groupPanel5.Style.BackColorGradientAngle = 90;
            this.groupPanel5.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.groupPanel5.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel5.Style.BorderBottomWidth = 1;
            this.groupPanel5.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.groupPanel5.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel5.Style.BorderLeftWidth = 1;
            this.groupPanel5.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel5.Style.BorderRightWidth = 1;
            this.groupPanel5.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel5.Style.BorderTopWidth = 1;
            this.groupPanel5.Style.CornerDiameter = 4;
            this.groupPanel5.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.groupPanel5.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.groupPanel5.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.groupPanel5.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.groupPanel5.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.groupPanel5.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.groupPanel5.TabIndex = 159;
            this.groupPanel5.Text = "模板参数";
            // 
            // tabControl3
            // 
            this.tabControl3.Controls.Add(this.tabPage5);
            this.tabControl3.Controls.Add(this.tabPage7);
            this.tabControl3.ForeColor = System.Drawing.Color.Black;
            this.tabControl3.Location = new System.Drawing.Point(4, 106);
            this.tabControl3.Name = "tabControl3";
            this.tabControl3.SelectedIndex = 0;
            this.tabControl3.Size = new System.Drawing.Size(361, 123);
            this.tabControl3.TabIndex = 146;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.din_点数_圆形卡尺2);
            this.tabPage5.Controls.Add(this.btn_AlgoCircle2);
            this.tabPage5.Controls.Add(this.labelX51);
            this.tabPage5.Controls.Add(this.labelX27);
            this.tabPage5.Controls.Add(this.labelX28);
            this.tabPage5.Controls.Add(this.labelX29);
            this.tabPage5.Controls.Add(this.din_灰度阈值_圆形卡尺2);
            this.tabPage5.Controls.Add(this.din_len2_圆形卡尺2);
            this.tabPage5.Controls.Add(this.din_len1_圆形卡尺2);
            this.tabPage5.Controls.Add(this.btn_画圆2);
            this.tabPage5.Controls.Add(this.btn_测圆形重新设置模板中心2);
            this.tabPage5.ForeColor = System.Drawing.Color.Black;
            this.tabPage5.Location = new System.Drawing.Point(4, 25);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage5.Size = new System.Drawing.Size(353, 94);
            this.tabPage5.TabIndex = 0;
            this.tabPage5.Text = "圆形";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // din_点数_圆形卡尺2
            // 
            // 
            // 
            // 
            this.din_点数_圆形卡尺2.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_点数_圆形卡尺2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_点数_圆形卡尺2.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_点数_圆形卡尺2.ForeColor = System.Drawing.Color.Black;
            this.din_点数_圆形卡尺2.Location = new System.Drawing.Point(145, 28);
            this.din_点数_圆形卡尺2.Name = "din_点数_圆形卡尺2";
            this.din_点数_圆形卡尺2.Size = new System.Drawing.Size(45, 25);
            this.din_点数_圆形卡尺2.TabIndex = 165;
            this.din_点数_圆形卡尺2.Value = 50;
            // 
            // btn_AlgoCircle2
            // 
            this.btn_AlgoCircle2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_AlgoCircle2.BackColor = System.Drawing.SystemColors.Control;
            this.btn_AlgoCircle2.Checked = true;
            this.btn_AlgoCircle2.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_AlgoCircle2.FocusCuesEnabled = false;
            this.btn_AlgoCircle2.Location = new System.Drawing.Point(73, 52);
            this.btn_AlgoCircle2.Name = "btn_AlgoCircle2";
            this.btn_AlgoCircle2.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_AlgoCircle2.Size = new System.Drawing.Size(60, 40);
            this.btn_AlgoCircle2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_AlgoCircle2.SubItemsExpandWidth = 0;
            this.btn_AlgoCircle2.Symbol = "";
            this.btn_AlgoCircle2.SymbolSize = 12F;
            this.btn_AlgoCircle2.TabIndex = 148;
            this.btn_AlgoCircle2.Text = "计算";
            this.btn_AlgoCircle2.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_AlgoCircle2.Tooltip = "计算圆形中心";
            this.btn_AlgoCircle2.Click += new System.EventHandler(this.btn_AlgoCircle2_Click);
            // 
            // labelX51
            // 
            // 
            // 
            // 
            this.labelX51.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX51.ForeColor = System.Drawing.Color.Black;
            this.labelX51.Location = new System.Drawing.Point(99, 25);
            this.labelX51.Name = "labelX51";
            this.labelX51.Size = new System.Drawing.Size(39, 23);
            this.labelX51.TabIndex = 164;
            this.labelX51.Text = "点数";
            this.labelX51.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX27
            // 
            // 
            // 
            // 
            this.labelX27.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX27.ForeColor = System.Drawing.Color.Black;
            this.labelX27.Location = new System.Drawing.Point(7, 28);
            this.labelX27.Name = "labelX27";
            this.labelX27.Size = new System.Drawing.Size(39, 23);
            this.labelX27.TabIndex = 145;
            this.labelX27.Text = "阈值";
            // 
            // labelX28
            // 
            // 
            // 
            // 
            this.labelX28.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX28.ForeColor = System.Drawing.Color.Black;
            this.labelX28.Location = new System.Drawing.Point(99, 4);
            this.labelX28.Name = "labelX28";
            this.labelX28.Size = new System.Drawing.Size(39, 23);
            this.labelX28.TabIndex = 146;
            this.labelX28.Text = "半宽";
            this.labelX28.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX29
            // 
            // 
            // 
            // 
            this.labelX29.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX29.ForeColor = System.Drawing.Color.Black;
            this.labelX29.Location = new System.Drawing.Point(7, 4);
            this.labelX29.Name = "labelX29";
            this.labelX29.Size = new System.Drawing.Size(39, 23);
            this.labelX29.TabIndex = 147;
            this.labelX29.Text = "半高";
            // 
            // din_灰度阈值_圆形卡尺2
            // 
            // 
            // 
            // 
            this.din_灰度阈值_圆形卡尺2.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_灰度阈值_圆形卡尺2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_灰度阈值_圆形卡尺2.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_灰度阈值_圆形卡尺2.ForeColor = System.Drawing.Color.Black;
            this.din_灰度阈值_圆形卡尺2.Increment = 1D;
            this.din_灰度阈值_圆形卡尺2.Location = new System.Drawing.Point(48, 28);
            this.din_灰度阈值_圆形卡尺2.Name = "din_灰度阈值_圆形卡尺2";
            this.din_灰度阈值_圆形卡尺2.Size = new System.Drawing.Size(45, 25);
            this.din_灰度阈值_圆形卡尺2.TabIndex = 142;
            this.din_灰度阈值_圆形卡尺2.Value = 30D;
            // 
            // din_len2_圆形卡尺2
            // 
            // 
            // 
            // 
            this.din_len2_圆形卡尺2.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_len2_圆形卡尺2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_len2_圆形卡尺2.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_len2_圆形卡尺2.ForeColor = System.Drawing.Color.Black;
            this.din_len2_圆形卡尺2.Increment = 1D;
            this.din_len2_圆形卡尺2.Location = new System.Drawing.Point(146, 4);
            this.din_len2_圆形卡尺2.Name = "din_len2_圆形卡尺2";
            this.din_len2_圆形卡尺2.Size = new System.Drawing.Size(45, 25);
            this.din_len2_圆形卡尺2.TabIndex = 143;
            this.din_len2_圆形卡尺2.Value = 5D;
            // 
            // din_len1_圆形卡尺2
            // 
            // 
            // 
            // 
            this.din_len1_圆形卡尺2.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_len1_圆形卡尺2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_len1_圆形卡尺2.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_len1_圆形卡尺2.ForeColor = System.Drawing.Color.Black;
            this.din_len1_圆形卡尺2.Increment = 1D;
            this.din_len1_圆形卡尺2.Location = new System.Drawing.Point(48, 4);
            this.din_len1_圆形卡尺2.Name = "din_len1_圆形卡尺2";
            this.din_len1_圆形卡尺2.Size = new System.Drawing.Size(45, 25);
            this.din_len1_圆形卡尺2.TabIndex = 144;
            this.din_len1_圆形卡尺2.Value = 10D;
            // 
            // btn_画圆2
            // 
            this.btn_画圆2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_画圆2.BackColor = System.Drawing.Color.Transparent;
            this.btn_画圆2.Checked = true;
            this.btn_画圆2.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_画圆2.FocusCuesEnabled = false;
            this.btn_画圆2.Location = new System.Drawing.Point(2, 53);
            this.btn_画圆2.Name = "btn_画圆2";
            this.btn_画圆2.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_画圆2.Size = new System.Drawing.Size(69, 38);
            this.btn_画圆2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_画圆2.SubItemsExpandWidth = 0;
            this.btn_画圆2.Symbol = "";
            this.btn_画圆2.SymbolSize = 16F;
            this.btn_画圆2.TabIndex = 129;
            this.btn_画圆2.Text = "画圆";
            this.btn_画圆2.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_画圆2.Tooltip = "感兴趣区域";
            this.btn_画圆2.Click += new System.EventHandler(this.btn_画圆2_Click);
            // 
            // btn_测圆形重新设置模板中心2
            // 
            this.btn_测圆形重新设置模板中心2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_测圆形重新设置模板中心2.BackColor = System.Drawing.Color.PeachPuff;
            this.btn_测圆形重新设置模板中心2.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.btn_测圆形重新设置模板中心2.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_测圆形重新设置模板中心2.Location = new System.Drawing.Point(135, 53);
            this.btn_测圆形重新设置模板中心2.Name = "btn_测圆形重新设置模板中心2";
            this.btn_测圆形重新设置模板中心2.Size = new System.Drawing.Size(113, 38);
            this.btn_测圆形重新设置模板中心2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_测圆形重新设置模板中心2.TabIndex = 2;
            this.btn_测圆形重新设置模板中心2.Text = "重新设置模板中心";
            this.btn_测圆形重新设置模板中心2.Click += new System.EventHandler(this.btn_测圆形重新设置模板中心2_Click);
            // 
            // tabPage7
            // 
            this.tabPage7.Controls.Add(this.btn_AlgoRec2);
            this.tabPage7.Controls.Add(this.labelX30);
            this.tabPage7.Controls.Add(this.labelX31);
            this.tabPage7.Controls.Add(this.labelX32);
            this.tabPage7.Controls.Add(this.din_灰度阈值_矩形卡尺2);
            this.tabPage7.Controls.Add(this.din_len2_矩形卡尺2);
            this.tabPage7.Controls.Add(this.din_len1_矩形卡尺2);
            this.tabPage7.Controls.Add(this.btn_画矩形2);
            this.tabPage7.Controls.Add(this.btn_测矩形重新设置模板中心2);
            this.tabPage7.ForeColor = System.Drawing.Color.Black;
            this.tabPage7.Location = new System.Drawing.Point(4, 25);
            this.tabPage7.Name = "tabPage7";
            this.tabPage7.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage7.Size = new System.Drawing.Size(353, 94);
            this.tabPage7.TabIndex = 1;
            this.tabPage7.Text = "矩形";
            this.tabPage7.UseVisualStyleBackColor = true;
            // 
            // btn_AlgoRec2
            // 
            this.btn_AlgoRec2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_AlgoRec2.BackColor = System.Drawing.SystemColors.Control;
            this.btn_AlgoRec2.Checked = true;
            this.btn_AlgoRec2.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_AlgoRec2.FocusCuesEnabled = false;
            this.btn_AlgoRec2.Location = new System.Drawing.Point(85, 53);
            this.btn_AlgoRec2.Name = "btn_AlgoRec2";
            this.btn_AlgoRec2.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_AlgoRec2.Size = new System.Drawing.Size(60, 40);
            this.btn_AlgoRec2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_AlgoRec2.SubItemsExpandWidth = 0;
            this.btn_AlgoRec2.Symbol = "";
            this.btn_AlgoRec2.SymbolSize = 12F;
            this.btn_AlgoRec2.TabIndex = 154;
            this.btn_AlgoRec2.Text = "计算";
            this.btn_AlgoRec2.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_AlgoRec2.Tooltip = "计算圆形中心";
            this.btn_AlgoRec2.Click += new System.EventHandler(this.btn_AlgoRec2_Click);
            // 
            // labelX30
            // 
            // 
            // 
            // 
            this.labelX30.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX30.ForeColor = System.Drawing.Color.Black;
            this.labelX30.Location = new System.Drawing.Point(12, 30);
            this.labelX30.Name = "labelX30";
            this.labelX30.Size = new System.Drawing.Size(58, 23);
            this.labelX30.TabIndex = 151;
            this.labelX30.Text = "灰度阈值";
            // 
            // labelX31
            // 
            // 
            // 
            // 
            this.labelX31.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX31.ForeColor = System.Drawing.Color.Black;
            this.labelX31.Location = new System.Drawing.Point(104, 6);
            this.labelX31.Name = "labelX31";
            this.labelX31.Size = new System.Drawing.Size(39, 23);
            this.labelX31.TabIndex = 152;
            this.labelX31.Text = "长度2";
            // 
            // labelX32
            // 
            // 
            // 
            // 
            this.labelX32.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX32.ForeColor = System.Drawing.Color.Black;
            this.labelX32.Location = new System.Drawing.Point(12, 6);
            this.labelX32.Name = "labelX32";
            this.labelX32.Size = new System.Drawing.Size(39, 23);
            this.labelX32.TabIndex = 153;
            this.labelX32.Text = "长度1";
            // 
            // din_灰度阈值_矩形卡尺2
            // 
            // 
            // 
            // 
            this.din_灰度阈值_矩形卡尺2.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_灰度阈值_矩形卡尺2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_灰度阈值_矩形卡尺2.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_灰度阈值_矩形卡尺2.ForeColor = System.Drawing.Color.Black;
            this.din_灰度阈值_矩形卡尺2.Increment = 1D;
            this.din_灰度阈值_矩形卡尺2.Location = new System.Drawing.Point(76, 30);
            this.din_灰度阈值_矩形卡尺2.Name = "din_灰度阈值_矩形卡尺2";
            this.din_灰度阈值_矩形卡尺2.Size = new System.Drawing.Size(48, 25);
            this.din_灰度阈值_矩形卡尺2.TabIndex = 148;
            this.din_灰度阈值_矩形卡尺2.Value = 30D;
            // 
            // din_len2_矩形卡尺2
            // 
            // 
            // 
            // 
            this.din_len2_矩形卡尺2.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_len2_矩形卡尺2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_len2_矩形卡尺2.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_len2_矩形卡尺2.ForeColor = System.Drawing.Color.Black;
            this.din_len2_矩形卡尺2.Increment = 1D;
            this.din_len2_矩形卡尺2.Location = new System.Drawing.Point(143, 6);
            this.din_len2_矩形卡尺2.Name = "din_len2_矩形卡尺2";
            this.din_len2_矩形卡尺2.Size = new System.Drawing.Size(45, 25);
            this.din_len2_矩形卡尺2.TabIndex = 149;
            this.din_len2_矩形卡尺2.Value = 5D;
            // 
            // din_len1_矩形卡尺2
            // 
            // 
            // 
            // 
            this.din_len1_矩形卡尺2.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_len1_矩形卡尺2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_len1_矩形卡尺2.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_len1_矩形卡尺2.ForeColor = System.Drawing.Color.Black;
            this.din_len1_矩形卡尺2.Increment = 1D;
            this.din_len1_矩形卡尺2.Location = new System.Drawing.Point(53, 5);
            this.din_len1_矩形卡尺2.Name = "din_len1_矩形卡尺2";
            this.din_len1_矩形卡尺2.Size = new System.Drawing.Size(45, 25);
            this.din_len1_矩形卡尺2.TabIndex = 150;
            this.din_len1_矩形卡尺2.Value = 10D;
            // 
            // btn_画矩形2
            // 
            this.btn_画矩形2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_画矩形2.BackColor = System.Drawing.Color.Transparent;
            this.btn_画矩形2.Checked = true;
            this.btn_画矩形2.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_画矩形2.FocusCuesEnabled = false;
            this.btn_画矩形2.Location = new System.Drawing.Point(5, 55);
            this.btn_画矩形2.Name = "btn_画矩形2";
            this.btn_画矩形2.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_画矩形2.Size = new System.Drawing.Size(78, 38);
            this.btn_画矩形2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_画矩形2.SubItemsExpandWidth = 0;
            this.btn_画矩形2.Symbol = "";
            this.btn_画矩形2.SymbolSize = 16F;
            this.btn_画矩形2.TabIndex = 129;
            this.btn_画矩形2.Text = "画矩形";
            this.btn_画矩形2.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_画矩形2.Tooltip = "感兴趣区域";
            this.btn_画矩形2.Click += new System.EventHandler(this.btn_画矩形2_Click);
            // 
            // btn_测矩形重新设置模板中心2
            // 
            this.btn_测矩形重新设置模板中心2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_测矩形重新设置模板中心2.BackColor = System.Drawing.Color.PeachPuff;
            this.btn_测矩形重新设置模板中心2.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.btn_测矩形重新设置模板中心2.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_测矩形重新设置模板中心2.Location = new System.Drawing.Point(148, 55);
            this.btn_测矩形重新设置模板中心2.Name = "btn_测矩形重新设置模板中心2";
            this.btn_测矩形重新设置模板中心2.Size = new System.Drawing.Size(113, 38);
            this.btn_测矩形重新设置模板中心2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_测矩形重新设置模板中心2.TabIndex = 2;
            this.btn_测矩形重新设置模板中心2.Text = "重新设置模板中心";
            this.btn_测矩形重新设置模板中心2.Click += new System.EventHandler(this.btn_测矩形重新设置模板中心2_Click);
            // 
            // labelX11
            // 
            this.labelX11.AutoSize = true;
            this.labelX11.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX11.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX11.ForeColor = System.Drawing.Color.Black;
            this.labelX11.Location = new System.Drawing.Point(3, 0);
            this.labelX11.Name = "labelX11";
            this.labelX11.Size = new System.Drawing.Size(69, 21);
            this.labelX11.TabIndex = 138;
            this.labelX11.Text = "起始角：";
            this.labelX11.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // btn_ModelROIRectangle_2
            // 
            this.btn_ModelROIRectangle_2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_ModelROIRectangle_2.BackColor = System.Drawing.Color.Transparent;
            this.btn_ModelROIRectangle_2.Checked = true;
            this.btn_ModelROIRectangle_2.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_ModelROIRectangle_2.FocusCuesEnabled = false;
            this.btn_ModelROIRectangle_2.Location = new System.Drawing.Point(196, 62);
            this.btn_ModelROIRectangle_2.Name = "btn_ModelROIRectangle_2";
            this.btn_ModelROIRectangle_2.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_ModelROIRectangle_2.Size = new System.Drawing.Size(60, 39);
            this.btn_ModelROIRectangle_2.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.btn_ModelROIRectangle_2.SubItemsExpandWidth = 0;
            this.btn_ModelROIRectangle_2.Symbol = "";
            this.btn_ModelROIRectangle_2.SymbolSize = 16F;
            this.btn_ModelROIRectangle_2.TabIndex = 130;
            this.btn_ModelROIRectangle_2.Text = "矩 形+";
            this.btn_ModelROIRectangle_2.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_ModelROIRectangle_2.Tooltip = "感兴趣区域";
            this.btn_ModelROIRectangle_2.Click += new System.EventHandler(this.btn_ModelROIRectangle_2_Click);
            // 
            // labelX12
            // 
            this.labelX12.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX12.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX12.ForeColor = System.Drawing.Color.Black;
            this.labelX12.Location = new System.Drawing.Point(0, 83);
            this.labelX12.Name = "labelX12";
            this.labelX12.Size = new System.Drawing.Size(68, 18);
            this.labelX12.TabIndex = 137;
            this.labelX12.Text = "最小尺寸:";
            this.labelX12.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // din_AngleExtent_2
            // 
            this.din_AngleExtent_2.AllowEmptyState = false;
            this.din_AngleExtent_2.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_AngleExtent_2.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_AngleExtent_2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_AngleExtent_2.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_AngleExtent_2.ForeColor = System.Drawing.Color.Black;
            this.din_AngleExtent_2.Increment = 1D;
            this.din_AngleExtent_2.Location = new System.Drawing.Point(215, 2);
            this.din_AngleExtent_2.Name = "din_AngleExtent_2";
            this.din_AngleExtent_2.Size = new System.Drawing.Size(61, 25);
            this.din_AngleExtent_2.TabIndex = 141;
            this.din_AngleExtent_2.Value = 60D;
            // 
            // btn_CreateModel_2
            // 
            this.btn_CreateModel_2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_CreateModel_2.BackColor = System.Drawing.Color.Transparent;
            this.btn_CreateModel_2.Checked = true;
            this.btn_CreateModel_2.ColorTable = DevComponents.DotNetBar.eButtonColor.MagentaWithBackground;
            this.btn_CreateModel_2.FocusCuesEnabled = false;
            this.btn_CreateModel_2.Location = new System.Drawing.Point(262, 61);
            this.btn_CreateModel_2.Name = "btn_CreateModel_2";
            this.btn_CreateModel_2.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_CreateModel_2.Size = new System.Drawing.Size(103, 37);
            this.btn_CreateModel_2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_CreateModel_2.SubItemsExpandWidth = 0;
            this.btn_CreateModel_2.Symbol = "";
            this.btn_CreateModel_2.SymbolSize = 16F;
            this.btn_CreateModel_2.TabIndex = 132;
            this.btn_CreateModel_2.Text = "创建模板";
            this.btn_CreateModel_2.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_CreateModel_2.Tooltip = "创建模板";
            this.btn_CreateModel_2.Click += new System.EventHandler(this.btn_CreateModel_2_Click);
            // 
            // labelX13
            // 
            this.labelX13.AutoSize = true;
            this.labelX13.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX13.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX13.ForeColor = System.Drawing.Color.Black;
            this.labelX13.Location = new System.Drawing.Point(141, 3);
            this.labelX13.Name = "labelX13";
            this.labelX13.Size = new System.Drawing.Size(85, 21);
            this.labelX13.TabIndex = 139;
            this.labelX13.Text = "角度范围：";
            this.labelX13.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // din_AngleStart_2
            // 
            this.din_AngleStart_2.AllowEmptyState = false;
            this.din_AngleStart_2.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_AngleStart_2.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_AngleStart_2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_AngleStart_2.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_AngleStart_2.DisplayFormat = "0.00";
            this.din_AngleStart_2.ForeColor = System.Drawing.Color.Black;
            this.din_AngleStart_2.Increment = 1D;
            this.din_AngleStart_2.Location = new System.Drawing.Point(74, 2);
            this.din_AngleStart_2.Name = "din_AngleStart_2";
            this.din_AngleStart_2.Size = new System.Drawing.Size(61, 25);
            this.din_AngleStart_2.TabIndex = 140;
            this.din_AngleStart_2.Value = -30D;
            // 
            // labelX14
            // 
            this.labelX14.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX14.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX14.ForeColor = System.Drawing.Color.Black;
            this.labelX14.Location = new System.Drawing.Point(3, 32);
            this.labelX14.Name = "labelX14";
            this.labelX14.Size = new System.Drawing.Size(52, 18);
            this.labelX14.TabIndex = 133;
            this.labelX14.Text = "对比度:";
            this.labelX14.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // iIn_MinSize_2
            // 
            this.iIn_MinSize_2.AllowEmptyState = false;
            this.iIn_MinSize_2.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.iIn_MinSize_2.BackgroundStyle.Class = "DateTimeInputBackground";
            this.iIn_MinSize_2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iIn_MinSize_2.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iIn_MinSize_2.DisplayFormat = "0";
            this.iIn_MinSize_2.ForeColor = System.Drawing.Color.Black;
            this.iIn_MinSize_2.Location = new System.Drawing.Point(74, 79);
            this.iIn_MinSize_2.MaxValue = 255;
            this.iIn_MinSize_2.MinValue = 1;
            this.iIn_MinSize_2.Name = "iIn_MinSize_2";
            this.iIn_MinSize_2.ShowUpDown = true;
            this.iIn_MinSize_2.Size = new System.Drawing.Size(61, 25);
            this.iIn_MinSize_2.TabIndex = 136;
            this.iIn_MinSize_2.Value = 20;
            // 
            // iIn_Contrast_2
            // 
            this.iIn_Contrast_2.AllowEmptyState = false;
            this.iIn_Contrast_2.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.iIn_Contrast_2.BackgroundStyle.Class = "DateTimeInputBackground";
            this.iIn_Contrast_2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iIn_Contrast_2.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iIn_Contrast_2.ForeColor = System.Drawing.Color.Black;
            this.iIn_Contrast_2.Location = new System.Drawing.Point(74, 29);
            this.iIn_Contrast_2.MaxValue = 255;
            this.iIn_Contrast_2.MinValue = 1;
            this.iIn_Contrast_2.Name = "iIn_Contrast_2";
            this.iIn_Contrast_2.ShowUpDown = true;
            this.iIn_Contrast_2.Size = new System.Drawing.Size(61, 25);
            this.iIn_Contrast_2.TabIndex = 136;
            this.iIn_Contrast_2.Value = 20;
            // 
            // iIn_MinContrast_2
            // 
            this.iIn_MinContrast_2.AllowEmptyState = false;
            this.iIn_MinContrast_2.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.iIn_MinContrast_2.BackgroundStyle.Class = "DateTimeInputBackground";
            this.iIn_MinContrast_2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iIn_MinContrast_2.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iIn_MinContrast_2.ForeColor = System.Drawing.Color.Black;
            this.iIn_MinContrast_2.Location = new System.Drawing.Point(74, 55);
            this.iIn_MinContrast_2.MaxValue = 255;
            this.iIn_MinContrast_2.MinValue = 1;
            this.iIn_MinContrast_2.Name = "iIn_MinContrast_2";
            this.iIn_MinContrast_2.ShowUpDown = true;
            this.iIn_MinContrast_2.Size = new System.Drawing.Size(61, 25);
            this.iIn_MinContrast_2.TabIndex = 136;
            this.iIn_MinContrast_2.Value = 20;
            // 
            // labelX15
            // 
            this.labelX15.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX15.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX15.ForeColor = System.Drawing.Color.Black;
            this.labelX15.Location = new System.Drawing.Point(-5, 58);
            this.labelX15.Name = "labelX15";
            this.labelX15.Size = new System.Drawing.Size(77, 18);
            this.labelX15.TabIndex = 135;
            this.labelX15.Text = "最小对比度:";
            this.labelX15.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // tabPage10
            // 
            this.tabPage10.Controls.Add(this.groupPanel12);
            this.tabPage10.Location = new System.Drawing.Point(4, 25);
            this.tabPage10.Name = "tabPage10";
            this.tabPage10.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage10.Size = new System.Drawing.Size(388, 262);
            this.tabPage10.TabIndex = 1;
            this.tabPage10.Text = "NCC模版";
            this.tabPage10.UseVisualStyleBackColor = true;
            // 
            // groupPanel12
            // 
            this.groupPanel12.BackColor = System.Drawing.Color.White;
            this.groupPanel12.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.groupPanel12.Controls.Add(this.labelX5);
            this.groupPanel12.Controls.Add(this.labelX1);
            this.groupPanel12.Controls.Add(this.labelX6);
            this.groupPanel12.Controls.Add(this.btn_NccROIRectangle_Add);
            this.groupPanel12.Controls.Add(this.dIn_NccMiniScore);
            this.groupPanel12.Controls.Add(this.din_NccAngleExtent);
            this.groupPanel12.Controls.Add(this.btn_CreateNccModel);
            this.groupPanel12.Controls.Add(this.buttonX17);
            this.groupPanel12.Controls.Add(this.iIn_NccFindNum);
            this.groupPanel12.Controls.Add(this.labelX10);
            this.groupPanel12.Controls.Add(this.din_NccAngleStart);
            this.groupPanel12.DisabledBackColor = System.Drawing.Color.Empty;
            this.groupPanel12.Location = new System.Drawing.Point(3, 3);
            this.groupPanel12.Name = "groupPanel12";
            this.groupPanel12.Size = new System.Drawing.Size(382, 256);
            // 
            // 
            // 
            this.groupPanel12.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.groupPanel12.Style.BackColorGradientAngle = 90;
            this.groupPanel12.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.groupPanel12.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel12.Style.BorderBottomWidth = 1;
            this.groupPanel12.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.groupPanel12.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel12.Style.BorderLeftWidth = 1;
            this.groupPanel12.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel12.Style.BorderRightWidth = 1;
            this.groupPanel12.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel12.Style.BorderTopWidth = 1;
            this.groupPanel12.Style.CornerDiameter = 4;
            this.groupPanel12.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.groupPanel12.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.groupPanel12.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.groupPanel12.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.groupPanel12.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.groupPanel12.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.groupPanel12.TabIndex = 158;
            this.groupPanel12.Text = "模板参数";
            // 
            // labelX5
            // 
            this.labelX5.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX5.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX5.ForeColor = System.Drawing.Color.Black;
            this.labelX5.Location = new System.Drawing.Point(203, 32);
            this.labelX5.Name = "labelX5";
            this.labelX5.Size = new System.Drawing.Size(61, 23);
            this.labelX5.TabIndex = 143;
            this.labelX5.Text = "搜索个数:";
            this.labelX5.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // labelX1
            // 
            this.labelX1.AutoSize = true;
            this.labelX1.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX1.ForeColor = System.Drawing.Color.Black;
            this.labelX1.Location = new System.Drawing.Point(6, 5);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(69, 21);
            this.labelX1.TabIndex = 138;
            this.labelX1.Text = "起始角：";
            this.labelX1.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX6
            // 
            this.labelX6.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX6.ForeColor = System.Drawing.Color.Black;
            this.labelX6.Location = new System.Drawing.Point(203, 5);
            this.labelX6.Name = "labelX6";
            this.labelX6.Size = new System.Drawing.Size(66, 23);
            this.labelX6.TabIndex = 143;
            this.labelX6.Text = "分数阈值:";
            this.labelX6.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // btn_NccROIRectangle_Add
            // 
            this.btn_NccROIRectangle_Add.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_NccROIRectangle_Add.BackColor = System.Drawing.Color.Transparent;
            this.btn_NccROIRectangle_Add.Checked = true;
            this.btn_NccROIRectangle_Add.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_NccROIRectangle_Add.FocusCuesEnabled = false;
            this.btn_NccROIRectangle_Add.Location = new System.Drawing.Point(135, 5);
            this.btn_NccROIRectangle_Add.Name = "btn_NccROIRectangle_Add";
            this.btn_NccROIRectangle_Add.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_NccROIRectangle_Add.Size = new System.Drawing.Size(56, 40);
            this.btn_NccROIRectangle_Add.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.btn_NccROIRectangle_Add.SubItemsExpandWidth = 0;
            this.btn_NccROIRectangle_Add.Symbol = "";
            this.btn_NccROIRectangle_Add.SymbolSize = 16F;
            this.btn_NccROIRectangle_Add.TabIndex = 130;
            this.btn_NccROIRectangle_Add.Text = "矩\r\n形+";
            this.btn_NccROIRectangle_Add.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_NccROIRectangle_Add.Tooltip = "感兴趣区域";
            this.btn_NccROIRectangle_Add.Click += new System.EventHandler(this.btn_NccROIRectangle_Add_Click);
            // 
            // dIn_NccMiniScore
            // 
            this.dIn_NccMiniScore.AllowEmptyState = false;
            this.dIn_NccMiniScore.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.dIn_NccMiniScore.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.dIn_NccMiniScore.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.dIn_NccMiniScore.DisplayFormat = "0.00";
            this.dIn_NccMiniScore.ForeColor = System.Drawing.Color.Black;
            this.dIn_NccMiniScore.Increment = 0.01D;
            this.dIn_NccMiniScore.Location = new System.Drawing.Point(267, 4);
            this.dIn_NccMiniScore.MaxValue = 1D;
            this.dIn_NccMiniScore.MinValue = 0.1D;
            this.dIn_NccMiniScore.Name = "dIn_NccMiniScore";
            this.dIn_NccMiniScore.ShowUpDown = true;
            this.dIn_NccMiniScore.Size = new System.Drawing.Size(57, 25);
            this.dIn_NccMiniScore.TabIndex = 144;
            this.dIn_NccMiniScore.Value = 0.8D;
            // 
            // din_NccAngleExtent
            // 
            this.din_NccAngleExtent.AllowEmptyState = false;
            this.din_NccAngleExtent.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_NccAngleExtent.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_NccAngleExtent.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_NccAngleExtent.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_NccAngleExtent.ForeColor = System.Drawing.Color.Black;
            this.din_NccAngleExtent.Increment = 1D;
            this.din_NccAngleExtent.Location = new System.Drawing.Point(72, 31);
            this.din_NccAngleExtent.Name = "din_NccAngleExtent";
            this.din_NccAngleExtent.Size = new System.Drawing.Size(61, 25);
            this.din_NccAngleExtent.TabIndex = 141;
            this.din_NccAngleExtent.Value = 360D;
            // 
            // btn_CreateNccModel
            // 
            this.btn_CreateNccModel.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_CreateNccModel.BackColor = System.Drawing.Color.Transparent;
            this.btn_CreateNccModel.Checked = true;
            this.btn_CreateNccModel.ColorTable = DevComponents.DotNetBar.eButtonColor.MagentaWithBackground;
            this.btn_CreateNccModel.FocusCuesEnabled = false;
            this.btn_CreateNccModel.Location = new System.Drawing.Point(12, 58);
            this.btn_CreateNccModel.Name = "btn_CreateNccModel";
            this.btn_CreateNccModel.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(2);
            this.btn_CreateNccModel.Size = new System.Drawing.Size(103, 40);
            this.btn_CreateNccModel.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_CreateNccModel.SubItemsExpandWidth = 0;
            this.btn_CreateNccModel.Symbol = "";
            this.btn_CreateNccModel.SymbolSize = 16F;
            this.btn_CreateNccModel.TabIndex = 132;
            this.btn_CreateNccModel.Text = "创建模板";
            this.btn_CreateNccModel.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_CreateNccModel.Tooltip = "创建产品模板";
            this.btn_CreateNccModel.Click += new System.EventHandler(this.btn_CreateNccModel_Click);
            // 
            // buttonX17
            // 
            this.buttonX17.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonX17.BackColor = System.Drawing.Color.Transparent;
            this.buttonX17.Checked = true;
            this.buttonX17.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.buttonX17.FocusCuesEnabled = false;
            this.buttonX17.Location = new System.Drawing.Point(135, 50);
            this.buttonX17.Name = "buttonX17";
            this.buttonX17.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.buttonX17.Size = new System.Drawing.Size(56, 40);
            this.buttonX17.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.buttonX17.SubItemsExpandWidth = 0;
            this.buttonX17.Symbol = "";
            this.buttonX17.SymbolSize = 16F;
            this.buttonX17.TabIndex = 129;
            this.buttonX17.Text = "圆\r\n形+";
            this.buttonX17.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.buttonX17.Tooltip = "感兴趣区域";
            // 
            // iIn_NccFindNum
            // 
            this.iIn_NccFindNum.AllowEmptyState = false;
            this.iIn_NccFindNum.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.iIn_NccFindNum.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iIn_NccFindNum.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iIn_NccFindNum.ForeColor = System.Drawing.Color.Black;
            this.iIn_NccFindNum.Location = new System.Drawing.Point(267, 32);
            this.iIn_NccFindNum.MaxValue = 255;
            this.iIn_NccFindNum.MinValue = 1;
            this.iIn_NccFindNum.Name = "iIn_NccFindNum";
            this.iIn_NccFindNum.ShowUpDown = true;
            this.iIn_NccFindNum.Size = new System.Drawing.Size(57, 25);
            this.iIn_NccFindNum.TabIndex = 134;
            this.iIn_NccFindNum.Value = 1;
            // 
            // labelX10
            // 
            this.labelX10.AutoSize = true;
            this.labelX10.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX10.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX10.ForeColor = System.Drawing.Color.Black;
            this.labelX10.Location = new System.Drawing.Point(1, 33);
            this.labelX10.Name = "labelX10";
            this.labelX10.Size = new System.Drawing.Size(85, 21);
            this.labelX10.TabIndex = 139;
            this.labelX10.Text = "角度范围：";
            this.labelX10.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // din_NccAngleStart
            // 
            this.din_NccAngleStart.AllowEmptyState = false;
            this.din_NccAngleStart.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_NccAngleStart.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_NccAngleStart.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_NccAngleStart.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_NccAngleStart.DisplayFormat = "0.00";
            this.din_NccAngleStart.ForeColor = System.Drawing.Color.Black;
            this.din_NccAngleStart.Increment = 1D;
            this.din_NccAngleStart.Location = new System.Drawing.Point(72, 3);
            this.din_NccAngleStart.Name = "din_NccAngleStart";
            this.din_NccAngleStart.Size = new System.Drawing.Size(61, 25);
            this.din_NccAngleStart.TabIndex = 140;
            // 
            // btn_FindModel_2
            // 
            this.btn_FindModel_2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_FindModel_2.BackColor = System.Drawing.SystemColors.Control;
            this.btn_FindModel_2.Checked = true;
            this.btn_FindModel_2.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_FindModel_2.FocusCuesEnabled = false;
            this.btn_FindModel_2.Location = new System.Drawing.Point(317, 415);
            this.btn_FindModel_2.Name = "btn_FindModel_2";
            this.btn_FindModel_2.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_FindModel_2.Size = new System.Drawing.Size(82, 44);
            this.btn_FindModel_2.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_FindModel_2.SubItemsExpandWidth = 0;
            this.btn_FindModel_2.Symbol = "";
            this.btn_FindModel_2.SymbolSize = 16F;
            this.btn_FindModel_2.TabIndex = 160;
            this.btn_FindModel_2.Text = "测 试";
            this.btn_FindModel_2.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_FindModel_2.Tooltip = "测试模板";
            this.btn_FindModel_2.Click += new System.EventHandler(this.btn_FindModel_2_Click);
            // 
            // groupPanel6
            // 
            this.groupPanel6.BackColor = System.Drawing.Color.White;
            this.groupPanel6.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.groupPanel6.Controls.Add(this.rbtn_角度工具2搜索区域方式3);
            this.groupPanel6.Controls.Add(this.rbtn_角度工具2搜索区域方式2);
            this.groupPanel6.Controls.Add(this.rbtn_角度工具2搜索区域方式1);
            this.groupPanel6.Controls.Add(this.tabControl2);
            this.groupPanel6.Controls.Add(this.labelX16);
            this.groupPanel6.Controls.Add(this.labelX17);
            this.groupPanel6.Controls.Add(this.dIn_MiniScore_2);
            this.groupPanel6.Controls.Add(this.iIn_FindNum_2);
            this.groupPanel6.DisabledBackColor = System.Drawing.Color.Empty;
            this.groupPanel6.Location = new System.Drawing.Point(4, 300);
            this.groupPanel6.Name = "groupPanel6";
            this.groupPanel6.Size = new System.Drawing.Size(307, 162);
            // 
            // 
            // 
            this.groupPanel6.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.groupPanel6.Style.BackColorGradientAngle = 90;
            this.groupPanel6.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.groupPanel6.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel6.Style.BorderBottomWidth = 1;
            this.groupPanel6.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.groupPanel6.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel6.Style.BorderLeftWidth = 1;
            this.groupPanel6.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel6.Style.BorderRightWidth = 1;
            this.groupPanel6.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel6.Style.BorderTopWidth = 1;
            this.groupPanel6.Style.CornerDiameter = 4;
            this.groupPanel6.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.groupPanel6.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.groupPanel6.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.groupPanel6.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.groupPanel6.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.groupPanel6.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.groupPanel6.TabIndex = 158;
            this.groupPanel6.Text = "搜索参数";
            // 
            // rbtn_角度工具2搜索区域方式3
            // 
            this.rbtn_角度工具2搜索区域方式3.AutoSize = true;
            this.rbtn_角度工具2搜索区域方式3.BackColor = System.Drawing.Color.White;
            this.rbtn_角度工具2搜索区域方式3.ForeColor = System.Drawing.Color.Black;
            this.rbtn_角度工具2搜索区域方式3.Location = new System.Drawing.Point(222, 49);
            this.rbtn_角度工具2搜索区域方式3.Name = "rbtn_角度工具2搜索区域方式3";
            this.rbtn_角度工具2搜索区域方式3.Size = new System.Drawing.Size(66, 19);
            this.rbtn_角度工具2搜索区域方式3.TabIndex = 147;
            this.rbtn_角度工具2搜索区域方式3.TabStop = true;
            this.rbtn_角度工具2搜索区域方式3.Text = "方式3";
            this.rbtn_角度工具2搜索区域方式3.UseVisualStyleBackColor = false;
            this.rbtn_角度工具2搜索区域方式3.CheckedChanged += new System.EventHandler(this.rbtn_角度工具2搜索区域方式3_CheckedChanged);
            // 
            // rbtn_角度工具2搜索区域方式2
            // 
            this.rbtn_角度工具2搜索区域方式2.AutoSize = true;
            this.rbtn_角度工具2搜索区域方式2.BackColor = System.Drawing.Color.White;
            this.rbtn_角度工具2搜索区域方式2.ForeColor = System.Drawing.Color.Black;
            this.rbtn_角度工具2搜索区域方式2.Location = new System.Drawing.Point(222, 27);
            this.rbtn_角度工具2搜索区域方式2.Name = "rbtn_角度工具2搜索区域方式2";
            this.rbtn_角度工具2搜索区域方式2.Size = new System.Drawing.Size(66, 19);
            this.rbtn_角度工具2搜索区域方式2.TabIndex = 146;
            this.rbtn_角度工具2搜索区域方式2.TabStop = true;
            this.rbtn_角度工具2搜索区域方式2.Text = "方式2";
            this.rbtn_角度工具2搜索区域方式2.UseVisualStyleBackColor = false;
            this.rbtn_角度工具2搜索区域方式2.CheckedChanged += new System.EventHandler(this.rbtn_角度工具2搜索区域方式2_CheckedChanged);
            // 
            // rbtn_角度工具2搜索区域方式1
            // 
            this.rbtn_角度工具2搜索区域方式1.AutoSize = true;
            this.rbtn_角度工具2搜索区域方式1.BackColor = System.Drawing.Color.White;
            this.rbtn_角度工具2搜索区域方式1.ForeColor = System.Drawing.Color.Black;
            this.rbtn_角度工具2搜索区域方式1.Location = new System.Drawing.Point(222, 4);
            this.rbtn_角度工具2搜索区域方式1.Name = "rbtn_角度工具2搜索区域方式1";
            this.rbtn_角度工具2搜索区域方式1.Size = new System.Drawing.Size(66, 19);
            this.rbtn_角度工具2搜索区域方式1.TabIndex = 146;
            this.rbtn_角度工具2搜索区域方式1.TabStop = true;
            this.rbtn_角度工具2搜索区域方式1.Text = "方式1";
            this.rbtn_角度工具2搜索区域方式1.UseVisualStyleBackColor = false;
            this.rbtn_角度工具2搜索区域方式1.CheckedChanged += new System.EventHandler(this.rbtn_角度工具2搜索区域方式1_CheckedChanged);
            // 
            // tabControl2
            // 
            this.tabControl2.Controls.Add(this.tabPage4);
            this.tabControl2.Controls.Add(this.tabPage6);
            this.tabControl2.Controls.Add(this.tabPage9);
            this.tabControl2.ForeColor = System.Drawing.Color.Black;
            this.tabControl2.Location = new System.Drawing.Point(1, 64);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(245, 70);
            this.tabControl2.TabIndex = 145;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.btn_SearchReg_2);
            this.tabPage4.ForeColor = System.Drawing.Color.Black;
            this.tabPage4.Location = new System.Drawing.Point(4, 25);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(237, 41);
            this.tabPage4.TabIndex = 0;
            this.tabPage4.Text = "方式1";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // btn_SearchReg_2
            // 
            this.btn_SearchReg_2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_SearchReg_2.BackColor = System.Drawing.SystemColors.Control;
            this.btn_SearchReg_2.Checked = true;
            this.btn_SearchReg_2.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_SearchReg_2.FocusCuesEnabled = false;
            this.btn_SearchReg_2.Location = new System.Drawing.Point(6, 7);
            this.btn_SearchReg_2.Name = "btn_SearchReg_2";
            this.btn_SearchReg_2.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_SearchReg_2.Size = new System.Drawing.Size(62, 30);
            this.btn_SearchReg_2.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.btn_SearchReg_2.SubItemsExpandWidth = 0;
            this.btn_SearchReg_2.SymbolSize = 16F;
            this.btn_SearchReg_2.TabIndex = 130;
            this.btn_SearchReg_2.Text = "搜索区域";
            this.btn_SearchReg_2.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_SearchReg_2.Tooltip = "搜索区域";
            this.btn_SearchReg_2.Click += new System.EventHandler(this.btn_SearchReg_2_Click);
            // 
            // tabPage6
            // 
            this.tabPage6.Controls.Add(this.btn_Rec1);
            this.tabPage6.Controls.Add(this.btn_Rec4);
            this.tabPage6.Controls.Add(this.btn_Rec3);
            this.tabPage6.Controls.Add(this.btn_Rec2);
            this.tabPage6.ForeColor = System.Drawing.Color.Black;
            this.tabPage6.Location = new System.Drawing.Point(4, 25);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage6.Size = new System.Drawing.Size(237, 41);
            this.tabPage6.TabIndex = 1;
            this.tabPage6.Text = "方式2";
            this.tabPage6.UseVisualStyleBackColor = true;
            // 
            // btn_Rec1
            // 
            this.btn_Rec1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_Rec1.BackColor = System.Drawing.SystemColors.Control;
            this.btn_Rec1.Checked = true;
            this.btn_Rec1.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_Rec1.FocusCuesEnabled = false;
            this.btn_Rec1.Location = new System.Drawing.Point(4, 4);
            this.btn_Rec1.Name = "btn_Rec1";
            this.btn_Rec1.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_Rec1.Size = new System.Drawing.Size(46, 38);
            this.btn_Rec1.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.btn_Rec1.SubItemsExpandWidth = 0;
            this.btn_Rec1.SymbolSize = 16F;
            this.btn_Rec1.TabIndex = 131;
            this.btn_Rec1.Text = "矩形1";
            this.btn_Rec1.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_Rec1.Tooltip = "搜索区域";
            this.btn_Rec1.Click += new System.EventHandler(this.btn_Rec1_Click);
            // 
            // btn_Rec4
            // 
            this.btn_Rec4.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_Rec4.BackColor = System.Drawing.SystemColors.Control;
            this.btn_Rec4.Checked = true;
            this.btn_Rec4.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_Rec4.FocusCuesEnabled = false;
            this.btn_Rec4.Location = new System.Drawing.Point(163, 4);
            this.btn_Rec4.Name = "btn_Rec4";
            this.btn_Rec4.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_Rec4.Size = new System.Drawing.Size(45, 38);
            this.btn_Rec4.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.btn_Rec4.SubItemsExpandWidth = 0;
            this.btn_Rec4.SymbolSize = 16F;
            this.btn_Rec4.TabIndex = 132;
            this.btn_Rec4.Text = "矩形4";
            this.btn_Rec4.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_Rec4.Tooltip = "搜索区域";
            this.btn_Rec4.Click += new System.EventHandler(this.btn_Rec4_Click);
            // 
            // btn_Rec3
            // 
            this.btn_Rec3.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_Rec3.BackColor = System.Drawing.SystemColors.Control;
            this.btn_Rec3.Checked = true;
            this.btn_Rec3.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_Rec3.FocusCuesEnabled = false;
            this.btn_Rec3.Location = new System.Drawing.Point(111, 4);
            this.btn_Rec3.Name = "btn_Rec3";
            this.btn_Rec3.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_Rec3.Size = new System.Drawing.Size(45, 38);
            this.btn_Rec3.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.btn_Rec3.SubItemsExpandWidth = 0;
            this.btn_Rec3.SymbolSize = 16F;
            this.btn_Rec3.TabIndex = 133;
            this.btn_Rec3.Text = "矩形3";
            this.btn_Rec3.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_Rec3.Tooltip = "搜索区域";
            this.btn_Rec3.Click += new System.EventHandler(this.btn_Rec3_Click);
            // 
            // btn_Rec2
            // 
            this.btn_Rec2.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_Rec2.BackColor = System.Drawing.SystemColors.Control;
            this.btn_Rec2.Checked = true;
            this.btn_Rec2.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_Rec2.FocusCuesEnabled = false;
            this.btn_Rec2.Location = new System.Drawing.Point(56, 4);
            this.btn_Rec2.Name = "btn_Rec2";
            this.btn_Rec2.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_Rec2.Size = new System.Drawing.Size(45, 38);
            this.btn_Rec2.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.btn_Rec2.SubItemsExpandWidth = 0;
            this.btn_Rec2.SymbolSize = 16F;
            this.btn_Rec2.TabIndex = 134;
            this.btn_Rec2.Text = "矩形2";
            this.btn_Rec2.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_Rec2.Tooltip = "搜索区域";
            this.btn_Rec2.Click += new System.EventHandler(this.btn_Rec2_Click);
            // 
            // tabPage9
            // 
            this.tabPage9.Controls.Add(this.btn_shm2_SmallCircle);
            this.tabPage9.Controls.Add(this.btn_shm2_BigCircle);
            this.tabPage9.ForeColor = System.Drawing.Color.Black;
            this.tabPage9.Location = new System.Drawing.Point(4, 25);
            this.tabPage9.Name = "tabPage9";
            this.tabPage9.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage9.Size = new System.Drawing.Size(237, 41);
            this.tabPage9.TabIndex = 2;
            this.tabPage9.Text = "方式3";
            this.tabPage9.UseVisualStyleBackColor = true;
            // 
            // btn_shm2_SmallCircle
            // 
            this.btn_shm2_SmallCircle.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_shm2_SmallCircle.BackColor = System.Drawing.Color.Transparent;
            this.btn_shm2_SmallCircle.Checked = true;
            this.btn_shm2_SmallCircle.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_shm2_SmallCircle.FocusCuesEnabled = false;
            this.btn_shm2_SmallCircle.Location = new System.Drawing.Point(83, 6);
            this.btn_shm2_SmallCircle.Name = "btn_shm2_SmallCircle";
            this.btn_shm2_SmallCircle.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_shm2_SmallCircle.Size = new System.Drawing.Size(61, 33);
            this.btn_shm2_SmallCircle.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_shm2_SmallCircle.SubItemsExpandWidth = 0;
            this.btn_shm2_SmallCircle.Symbol = "";
            this.btn_shm2_SmallCircle.SymbolSize = 16F;
            this.btn_shm2_SmallCircle.TabIndex = 131;
            this.btn_shm2_SmallCircle.Text = "小圆";
            this.btn_shm2_SmallCircle.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_shm2_SmallCircle.Tooltip = "感兴趣区域";
            this.btn_shm2_SmallCircle.Click += new System.EventHandler(this.btn_shm2_SmallCircle_Click);
            // 
            // btn_shm2_BigCircle
            // 
            this.btn_shm2_BigCircle.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_shm2_BigCircle.BackColor = System.Drawing.Color.Transparent;
            this.btn_shm2_BigCircle.Checked = true;
            this.btn_shm2_BigCircle.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_shm2_BigCircle.FocusCuesEnabled = false;
            this.btn_shm2_BigCircle.Location = new System.Drawing.Point(8, 6);
            this.btn_shm2_BigCircle.Name = "btn_shm2_BigCircle";
            this.btn_shm2_BigCircle.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_shm2_BigCircle.Size = new System.Drawing.Size(61, 33);
            this.btn_shm2_BigCircle.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_shm2_BigCircle.SubItemsExpandWidth = 0;
            this.btn_shm2_BigCircle.Symbol = "";
            this.btn_shm2_BigCircle.SymbolSize = 16F;
            this.btn_shm2_BigCircle.TabIndex = 132;
            this.btn_shm2_BigCircle.Text = "大圆";
            this.btn_shm2_BigCircle.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_shm2_BigCircle.Tooltip = "感兴趣区域";
            this.btn_shm2_BigCircle.Click += new System.EventHandler(this.btn_shm2_BigCircle_Click);
            // 
            // labelX16
            // 
            this.labelX16.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX16.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX16.ForeColor = System.Drawing.Color.Black;
            this.labelX16.Location = new System.Drawing.Point(3, 33);
            this.labelX16.Name = "labelX16";
            this.labelX16.Size = new System.Drawing.Size(61, 23);
            this.labelX16.TabIndex = 143;
            this.labelX16.Text = "搜索个数:";
            this.labelX16.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // labelX17
            // 
            this.labelX17.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX17.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX17.ForeColor = System.Drawing.Color.Black;
            this.labelX17.Location = new System.Drawing.Point(3, 4);
            this.labelX17.Name = "labelX17";
            this.labelX17.Size = new System.Drawing.Size(61, 23);
            this.labelX17.TabIndex = 143;
            this.labelX17.Text = "分数阈值:";
            this.labelX17.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // dIn_MiniScore_2
            // 
            this.dIn_MiniScore_2.AllowEmptyState = false;
            this.dIn_MiniScore_2.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.dIn_MiniScore_2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.dIn_MiniScore_2.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.dIn_MiniScore_2.DisplayFormat = "0.00";
            this.dIn_MiniScore_2.ForeColor = System.Drawing.Color.Black;
            this.dIn_MiniScore_2.Increment = 0.01D;
            this.dIn_MiniScore_2.Location = new System.Drawing.Point(67, 3);
            this.dIn_MiniScore_2.MaxValue = 1D;
            this.dIn_MiniScore_2.MinValue = 0.1D;
            this.dIn_MiniScore_2.Name = "dIn_MiniScore_2";
            this.dIn_MiniScore_2.ShowUpDown = true;
            this.dIn_MiniScore_2.Size = new System.Drawing.Size(57, 25);
            this.dIn_MiniScore_2.TabIndex = 144;
            this.dIn_MiniScore_2.Value = 0.8D;
            // 
            // iIn_FindNum_2
            // 
            this.iIn_FindNum_2.AllowEmptyState = false;
            this.iIn_FindNum_2.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.iIn_FindNum_2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iIn_FindNum_2.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iIn_FindNum_2.ForeColor = System.Drawing.Color.Black;
            this.iIn_FindNum_2.Location = new System.Drawing.Point(67, 33);
            this.iIn_FindNum_2.MaxValue = 255;
            this.iIn_FindNum_2.MinValue = 1;
            this.iIn_FindNum_2.Name = "iIn_FindNum_2";
            this.iIn_FindNum_2.ShowUpDown = true;
            this.iIn_FindNum_2.Size = new System.Drawing.Size(57, 25);
            this.iIn_FindNum_2.TabIndex = 134;
            this.iIn_FindNum_2.Value = 1;
            // 
            // tabItem_模板
            // 
            this.tabItem_模板.AttachedControl = this.tabControlPanel1;
            this.tabItem_模板.Name = "tabItem_模板";
            this.tabItem_模板.Text = "模板";
            // 
            // superTabItem4
            // 
            this.superTabItem4.AttachedControl = this.superTabControlPanel3;
            this.superTabItem4.GlobalItem = false;
            this.superTabItem4.Name = "superTabItem4";
            this.superTabItem4.Text = "角\r\n度\r\n检\r\n测\r\n\r\n";
            this.superTabItem4.Visible = false;
            // 
            // superTabControlPanel2
            // 
            this.superTabControlPanel2.Controls.Add(this.label26);
            this.superTabControlPanel2.Controls.Add(this.groupPanel11);
            this.superTabControlPanel2.Controls.Add(this.groupPanel10);
            this.superTabControlPanel2.Controls.Add(this.btn_测试_圆定位);
            this.superTabControlPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.superTabControlPanel2.Location = new System.Drawing.Point(38, 0);
            this.superTabControlPanel2.Margin = new System.Windows.Forms.Padding(2);
            this.superTabControlPanel2.Name = "superTabControlPanel2";
            this.superTabControlPanel2.Size = new System.Drawing.Size(504, 498);
            this.superTabControlPanel2.TabIndex = 0;
            this.superTabControlPanel2.TabItem = this.superTabItem3;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(11, 340);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(322, 105);
            this.label26.TabIndex = 185;
            this.label26.Text = "说明：卡尺测量一定是在做完模板之后，在同一\r\n\r\n位置设置，对于矩形切边物料的料盘，就不启用\r\n\r\n卡尺测量，而是通过模板设置页面的矩形卡尺测\r\n\r\n量获取产品中" +
    "心作为模板中心就可以了";
            // 
            // groupPanel11
            // 
            this.groupPanel11.BackColor = System.Drawing.Color.White;
            this.groupPanel11.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.groupPanel11.Controls.Add(this.btn_绘制圆_圆定位);
            this.groupPanel11.DisabledBackColor = System.Drawing.Color.Empty;
            this.groupPanel11.Location = new System.Drawing.Point(8, 3);
            this.groupPanel11.Name = "groupPanel11";
            this.groupPanel11.Size = new System.Drawing.Size(282, 100);
            // 
            // 
            // 
            this.groupPanel11.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.groupPanel11.Style.BackColorGradientAngle = 90;
            this.groupPanel11.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.groupPanel11.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel11.Style.BorderBottomWidth = 1;
            this.groupPanel11.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.groupPanel11.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel11.Style.BorderLeftWidth = 1;
            this.groupPanel11.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel11.Style.BorderRightWidth = 1;
            this.groupPanel11.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel11.Style.BorderTopWidth = 1;
            this.groupPanel11.Style.CornerDiameter = 4;
            this.groupPanel11.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.groupPanel11.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.groupPanel11.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.groupPanel11.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.groupPanel11.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.groupPanel11.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.groupPanel11.TabIndex = 173;
            this.groupPanel11.Text = "绘制区域";
            // 
            // btn_绘制圆_圆定位
            // 
            this.btn_绘制圆_圆定位.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_绘制圆_圆定位.BackColor = System.Drawing.Color.Transparent;
            this.btn_绘制圆_圆定位.Checked = true;
            this.btn_绘制圆_圆定位.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_绘制圆_圆定位.FocusCuesEnabled = false;
            this.btn_绘制圆_圆定位.Location = new System.Drawing.Point(18, 17);
            this.btn_绘制圆_圆定位.Name = "btn_绘制圆_圆定位";
            this.btn_绘制圆_圆定位.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_绘制圆_圆定位.Size = new System.Drawing.Size(76, 43);
            this.btn_绘制圆_圆定位.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_绘制圆_圆定位.SubItemsExpandWidth = 0;
            this.btn_绘制圆_圆定位.Symbol = "";
            this.btn_绘制圆_圆定位.SymbolSize = 12F;
            this.btn_绘制圆_圆定位.TabIndex = 129;
            this.btn_绘制圆_圆定位.Text = "画圆";
            this.btn_绘制圆_圆定位.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_绘制圆_圆定位.Tooltip = "感兴趣区域";
            this.btn_绘制圆_圆定位.Click += new System.EventHandler(this.btn_绘制圆_圆定位_Click);
            // 
            // groupPanel10
            // 
            this.groupPanel10.BackColor = System.Drawing.Color.White;
            this.groupPanel10.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.groupPanel10.Controls.Add(this.cbx_选择点_圆定位);
            this.groupPanel10.Controls.Add(this.labelX50);
            this.groupPanel10.Controls.Add(this.checkBox1);
            this.groupPanel10.Controls.Add(this.chx_显示卡尺_圆定位);
            this.groupPanel10.Controls.Add(this.labelX65);
            this.groupPanel10.Controls.Add(this.din_分数_圆定位);
            this.groupPanel10.Controls.Add(this.labelX46);
            this.groupPanel10.Controls.Add(this.cbx_测试方向_圆定位);
            this.groupPanel10.Controls.Add(this.din_阈值_圆定位);
            this.groupPanel10.Controls.Add(this.labelX52);
            this.groupPanel10.Controls.Add(this.din_半宽_圆定位);
            this.groupPanel10.Controls.Add(this.din_点数_圆定位);
            this.groupPanel10.Controls.Add(this.labelX45);
            this.groupPanel10.Controls.Add(this.labelX43);
            this.groupPanel10.Controls.Add(this.labelX44);
            this.groupPanel10.Controls.Add(this.din_半高_圆定位);
            this.groupPanel10.DisabledBackColor = System.Drawing.Color.Empty;
            this.groupPanel10.Location = new System.Drawing.Point(8, 109);
            this.groupPanel10.Name = "groupPanel10";
            this.groupPanel10.Size = new System.Drawing.Size(282, 228);
            // 
            // 
            // 
            this.groupPanel10.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.groupPanel10.Style.BackColorGradientAngle = 90;
            this.groupPanel10.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.groupPanel10.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel10.Style.BorderBottomWidth = 1;
            this.groupPanel10.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.groupPanel10.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel10.Style.BorderLeftWidth = 1;
            this.groupPanel10.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel10.Style.BorderRightWidth = 1;
            this.groupPanel10.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel10.Style.BorderTopWidth = 1;
            this.groupPanel10.Style.CornerDiameter = 4;
            this.groupPanel10.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.groupPanel10.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.groupPanel10.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.groupPanel10.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.groupPanel10.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.groupPanel10.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.groupPanel10.TabIndex = 172;
            this.groupPanel10.Text = "参数";
            // 
            // cbx_选择点_圆定位
            // 
            this.cbx_选择点_圆定位.DisplayMember = "Text";
            this.cbx_选择点_圆定位.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbx_选择点_圆定位.ForeColor = System.Drawing.Color.Black;
            this.cbx_选择点_圆定位.FormattingEnabled = true;
            this.cbx_选择点_圆定位.ItemHeight = 15;
            this.cbx_选择点_圆定位.Items.AddRange(new object[] {
            this.comboItem4,
            this.comboItem5});
            this.cbx_选择点_圆定位.Location = new System.Drawing.Point(81, 144);
            this.cbx_选择点_圆定位.Name = "cbx_选择点_圆定位";
            this.cbx_选择点_圆定位.Size = new System.Drawing.Size(78, 21);
            this.cbx_选择点_圆定位.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_选择点_圆定位.TabIndex = 183;
            this.cbx_选择点_圆定位.Text = "第一个点";
            // 
            // comboItem4
            // 
            this.comboItem4.Text = "第一个点";
            // 
            // comboItem5
            // 
            this.comboItem5.Text = "最后一个点";
            // 
            // labelX50
            // 
            this.labelX50.AutoSize = true;
            this.labelX50.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX50.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX50.ForeColor = System.Drawing.Color.Black;
            this.labelX50.Location = new System.Drawing.Point(16, 147);
            this.labelX50.Name = "labelX50";
            this.labelX50.Size = new System.Drawing.Size(69, 21);
            this.labelX50.TabIndex = 182;
            this.labelX50.Text = "选择点：";
            this.labelX50.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(192, 69);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(89, 19);
            this.checkBox1.TabIndex = 178;
            this.checkBox1.Text = "启用卡尺";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // chx_显示卡尺_圆定位
            // 
            this.chx_显示卡尺_圆定位.AutoSize = true;
            this.chx_显示卡尺_圆定位.BackColor = System.Drawing.Color.Transparent;
            this.chx_显示卡尺_圆定位.ForeColor = System.Drawing.Color.Black;
            this.chx_显示卡尺_圆定位.Location = new System.Drawing.Point(192, 10);
            this.chx_显示卡尺_圆定位.Name = "chx_显示卡尺_圆定位";
            this.chx_显示卡尺_圆定位.Size = new System.Drawing.Size(89, 19);
            this.chx_显示卡尺_圆定位.TabIndex = 177;
            this.chx_显示卡尺_圆定位.Text = "显示卡尺";
            this.chx_显示卡尺_圆定位.UseVisualStyleBackColor = false;
            // 
            // labelX65
            // 
            this.labelX65.AutoSize = true;
            this.labelX65.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX65.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX65.ForeColor = System.Drawing.Color.Black;
            this.labelX65.Location = new System.Drawing.Point(30, 174);
            this.labelX65.Name = "labelX65";
            this.labelX65.Size = new System.Drawing.Size(54, 21);
            this.labelX65.TabIndex = 176;
            this.labelX65.Text = "分数：";
            this.labelX65.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // din_分数_圆定位
            // 
            this.din_分数_圆定位.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_分数_圆定位.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_分数_圆定位.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_分数_圆定位.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_分数_圆定位.DisplayFormat = "0.0";
            this.din_分数_圆定位.ForeColor = System.Drawing.Color.Black;
            this.din_分数_圆定位.Increment = 0.1D;
            this.din_分数_圆定位.Location = new System.Drawing.Point(81, 172);
            this.din_分数_圆定位.MaxValue = 1D;
            this.din_分数_圆定位.MinValue = 0.1D;
            this.din_分数_圆定位.Name = "din_分数_圆定位";
            this.din_分数_圆定位.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.din_分数_圆定位.Size = new System.Drawing.Size(70, 25);
            this.din_分数_圆定位.TabIndex = 175;
            this.din_分数_圆定位.Value = 0.6D;
            // 
            // labelX46
            // 
            this.labelX46.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX46.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX46.ForeColor = System.Drawing.Color.Black;
            this.labelX46.Location = new System.Drawing.Point(24, 3);
            this.labelX46.Name = "labelX46";
            this.labelX46.Size = new System.Drawing.Size(51, 23);
            this.labelX46.TabIndex = 153;
            this.labelX46.Text = "半高度";
            this.labelX46.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // cbx_测试方向_圆定位
            // 
            this.cbx_测试方向_圆定位.DisplayMember = "Text";
            this.cbx_测试方向_圆定位.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbx_测试方向_圆定位.ForeColor = System.Drawing.Color.Black;
            this.cbx_测试方向_圆定位.FormattingEnabled = true;
            this.cbx_测试方向_圆定位.ItemHeight = 15;
            this.cbx_测试方向_圆定位.Items.AddRange(new object[] {
            this.comboItem7,
            this.comboItem8,
            this.comboItem15});
            this.cbx_测试方向_圆定位.Location = new System.Drawing.Point(81, 117);
            this.cbx_测试方向_圆定位.Name = "cbx_测试方向_圆定位";
            this.cbx_测试方向_圆定位.Size = new System.Drawing.Size(70, 21);
            this.cbx_测试方向_圆定位.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_测试方向_圆定位.TabIndex = 165;
            this.cbx_测试方向_圆定位.Text = "由亮到暗";
            // 
            // comboItem7
            // 
            this.comboItem7.Text = "由亮到暗";
            // 
            // comboItem8
            // 
            this.comboItem8.Text = "由暗到亮";
            // 
            // comboItem15
            // 
            this.comboItem15.Text = "不分方向";
            // 
            // din_阈值_圆定位
            // 
            this.din_阈值_圆定位.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_阈值_圆定位.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_阈值_圆定位.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_阈值_圆定位.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_阈值_圆定位.DisplayFormat = "0";
            this.din_阈值_圆定位.ForeColor = System.Drawing.Color.Black;
            this.din_阈值_圆定位.Increment = 1D;
            this.din_阈值_圆定位.Location = new System.Drawing.Point(81, 62);
            this.din_阈值_圆定位.Name = "din_阈值_圆定位";
            this.din_阈值_圆定位.Size = new System.Drawing.Size(70, 25);
            this.din_阈值_圆定位.TabIndex = 148;
            this.din_阈值_圆定位.Value = 30D;
            // 
            // labelX52
            // 
            this.labelX52.AutoSize = true;
            this.labelX52.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX52.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX52.ForeColor = System.Drawing.Color.Black;
            this.labelX52.Location = new System.Drawing.Point(30, 120);
            this.labelX52.Name = "labelX52";
            this.labelX52.Size = new System.Drawing.Size(54, 21);
            this.labelX52.TabIndex = 164;
            this.labelX52.Text = "方向：";
            this.labelX52.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // din_半宽_圆定位
            // 
            this.din_半宽_圆定位.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_半宽_圆定位.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_半宽_圆定位.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_半宽_圆定位.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_半宽_圆定位.DisplayFormat = "0";
            this.din_半宽_圆定位.ForeColor = System.Drawing.Color.Black;
            this.din_半宽_圆定位.Increment = 1D;
            this.din_半宽_圆定位.Location = new System.Drawing.Point(81, 32);
            this.din_半宽_圆定位.Name = "din_半宽_圆定位";
            this.din_半宽_圆定位.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.din_半宽_圆定位.Size = new System.Drawing.Size(70, 25);
            this.din_半宽_圆定位.TabIndex = 149;
            this.din_半宽_圆定位.Value = 5D;
            // 
            // din_点数_圆定位
            // 
            this.din_点数_圆定位.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_点数_圆定位.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_点数_圆定位.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_点数_圆定位.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_点数_圆定位.DisplayFormat = "0";
            this.din_点数_圆定位.ForeColor = System.Drawing.Color.Black;
            this.din_点数_圆定位.Location = new System.Drawing.Point(81, 91);
            this.din_点数_圆定位.Name = "din_点数_圆定位";
            this.din_点数_圆定位.Size = new System.Drawing.Size(70, 25);
            this.din_点数_圆定位.TabIndex = 163;
            this.din_点数_圆定位.Value = 50;
            // 
            // labelX45
            // 
            this.labelX45.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX45.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX45.ForeColor = System.Drawing.Color.Black;
            this.labelX45.Location = new System.Drawing.Point(26, 32);
            this.labelX45.Name = "labelX45";
            this.labelX45.Size = new System.Drawing.Size(49, 23);
            this.labelX45.TabIndex = 152;
            this.labelX45.Text = "半宽度";
            this.labelX45.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX43
            // 
            this.labelX43.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX43.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX43.ForeColor = System.Drawing.Color.Black;
            this.labelX43.Location = new System.Drawing.Point(2, 91);
            this.labelX43.Name = "labelX43";
            this.labelX43.Size = new System.Drawing.Size(72, 23);
            this.labelX43.TabIndex = 162;
            this.labelX43.Text = "测试点数量";
            this.labelX43.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX44
            // 
            this.labelX44.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX44.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX44.ForeColor = System.Drawing.Color.Black;
            this.labelX44.Location = new System.Drawing.Point(18, 62);
            this.labelX44.Name = "labelX44";
            this.labelX44.Size = new System.Drawing.Size(61, 23);
            this.labelX44.TabIndex = 151;
            this.labelX44.Text = "灰度阈值";
            // 
            // din_半高_圆定位
            // 
            this.din_半高_圆定位.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_半高_圆定位.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_半高_圆定位.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_半高_圆定位.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_半高_圆定位.DisplayFormat = "0";
            this.din_半高_圆定位.ForeColor = System.Drawing.Color.Black;
            this.din_半高_圆定位.Increment = 1D;
            this.din_半高_圆定位.Location = new System.Drawing.Point(81, 3);
            this.din_半高_圆定位.Name = "din_半高_圆定位";
            this.din_半高_圆定位.Size = new System.Drawing.Size(70, 25);
            this.din_半高_圆定位.TabIndex = 150;
            this.din_半高_圆定位.Value = 10D;
            // 
            // btn_测试_圆定位
            // 
            this.btn_测试_圆定位.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_测试_圆定位.BackColor = System.Drawing.SystemColors.Control;
            this.btn_测试_圆定位.Checked = true;
            this.btn_测试_圆定位.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_测试_圆定位.FocusCuesEnabled = false;
            this.btn_测试_圆定位.Location = new System.Drawing.Point(274, 373);
            this.btn_测试_圆定位.Name = "btn_测试_圆定位";
            this.btn_测试_圆定位.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_测试_圆定位.Size = new System.Drawing.Size(96, 51);
            this.btn_测试_圆定位.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_测试_圆定位.SubItemsExpandWidth = 0;
            this.btn_测试_圆定位.Symbol = "";
            this.btn_测试_圆定位.SymbolSize = 12F;
            this.btn_测试_圆定位.TabIndex = 171;
            this.btn_测试_圆定位.Text = "测试";
            this.btn_测试_圆定位.Tooltip = "测试";
            this.btn_测试_圆定位.Click += new System.EventHandler(this.btn_测试_圆定位_Click);
            // 
            // superTabItem3
            // 
            this.superTabItem3.AttachedControl = this.superTabControlPanel2;
            this.superTabItem3.GlobalItem = false;
            this.superTabItem3.Name = "superTabItem3";
            this.superTabItem3.Text = "卡\r\n尺\r\n测\r\n量";
            // 
            // tabPanel_ShapeModel
            // 
            this.tabPanel_ShapeModel.Controls.Add(this.groupPanel3);
            this.tabPanel_ShapeModel.Controls.Add(this.groupPanel4);
            this.tabPanel_ShapeModel.Controls.Add(this.groupPanel1);
            this.tabPanel_ShapeModel.Controls.Add(this.btn_Pick_FindModel);
            this.tabPanel_ShapeModel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabPanel_ShapeModel.Location = new System.Drawing.Point(38, 0);
            this.tabPanel_ShapeModel.Name = "tabPanel_ShapeModel";
            this.tabPanel_ShapeModel.Size = new System.Drawing.Size(504, 498);
            this.tabPanel_ShapeModel.TabIndex = 0;
            this.tabPanel_ShapeModel.TabItem = this.tab_ModeLocation;
            // 
            // groupPanel3
            // 
            this.groupPanel3.BackColor = System.Drawing.Color.White;
            this.groupPanel3.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.groupPanel3.Controls.Add(this.rbtn_UseMark);
            this.groupPanel3.Controls.Add(this.rbtn_useAngleCheck);
            this.groupPanel3.Controls.Add(this.rbtn_UseModelAngle);
            this.groupPanel3.Controls.Add(this.rbtn_UseRecAngle);
            this.groupPanel3.DisabledBackColor = System.Drawing.Color.Empty;
            this.groupPanel3.Location = new System.Drawing.Point(274, 167);
            this.groupPanel3.Name = "groupPanel3";
            this.groupPanel3.Size = new System.Drawing.Size(127, 184);
            // 
            // 
            // 
            this.groupPanel3.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.groupPanel3.Style.BackColorGradientAngle = 90;
            this.groupPanel3.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.groupPanel3.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel3.Style.BorderBottomWidth = 1;
            this.groupPanel3.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.groupPanel3.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel3.Style.BorderLeftWidth = 1;
            this.groupPanel3.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel3.Style.BorderRightWidth = 1;
            this.groupPanel3.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel3.Style.BorderTopWidth = 1;
            this.groupPanel3.Style.CornerDiameter = 4;
            this.groupPanel3.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.groupPanel3.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.groupPanel3.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.groupPanel3.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.groupPanel3.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.groupPanel3.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.groupPanel3.TabIndex = 164;
            this.groupPanel3.Text = "角度工具选择";
            // 
            // rbtn_UseMark
            // 
            this.rbtn_UseMark.BackColor = System.Drawing.Color.Transparent;
            this.rbtn_UseMark.ForeColor = System.Drawing.Color.Black;
            this.rbtn_UseMark.Location = new System.Drawing.Point(6, 89);
            this.rbtn_UseMark.Name = "rbtn_UseMark";
            this.rbtn_UseMark.Size = new System.Drawing.Size(107, 25);
            this.rbtn_UseMark.TabIndex = 8;
            this.rbtn_UseMark.Text = "使用Mark点";
            this.rbtn_UseMark.UseVisualStyleBackColor = false;
            // 
            // rbtn_useAngleCheck
            // 
            this.rbtn_useAngleCheck.BackColor = System.Drawing.Color.Transparent;
            this.rbtn_useAngleCheck.ForeColor = System.Drawing.Color.Black;
            this.rbtn_useAngleCheck.Location = new System.Drawing.Point(6, 5);
            this.rbtn_useAngleCheck.Name = "rbtn_useAngleCheck";
            this.rbtn_useAngleCheck.Size = new System.Drawing.Size(107, 25);
            this.rbtn_useAngleCheck.TabIndex = 6;
            this.rbtn_useAngleCheck.Text = "不启用角度检测";
            this.rbtn_useAngleCheck.UseVisualStyleBackColor = false;
            this.rbtn_useAngleCheck.CheckedChanged += new System.EventHandler(this.rbtn_useAngleCheck_CheckedChanged);
            // 
            // rbtn_UseModelAngle
            // 
            this.rbtn_UseModelAngle.BackColor = System.Drawing.Color.Transparent;
            this.rbtn_UseModelAngle.ForeColor = System.Drawing.Color.Black;
            this.rbtn_UseModelAngle.Location = new System.Drawing.Point(6, 33);
            this.rbtn_UseModelAngle.Name = "rbtn_UseModelAngle";
            this.rbtn_UseModelAngle.Size = new System.Drawing.Size(107, 25);
            this.rbtn_UseModelAngle.TabIndex = 6;
            this.rbtn_UseModelAngle.Text = "使用模板角度";
            this.rbtn_UseModelAngle.UseVisualStyleBackColor = false;
            this.rbtn_UseModelAngle.CheckedChanged += new System.EventHandler(this.rbtn_UseModelAngle_CheckedChanged);
            // 
            // rbtn_UseRecAngle
            // 
            this.rbtn_UseRecAngle.BackColor = System.Drawing.Color.Transparent;
            this.rbtn_UseRecAngle.ForeColor = System.Drawing.Color.Black;
            this.rbtn_UseRecAngle.Location = new System.Drawing.Point(6, 61);
            this.rbtn_UseRecAngle.Name = "rbtn_UseRecAngle";
            this.rbtn_UseRecAngle.Size = new System.Drawing.Size(107, 25);
            this.rbtn_UseRecAngle.TabIndex = 6;
            this.rbtn_UseRecAngle.Text = "使用矩形长边角度";
            this.rbtn_UseRecAngle.UseVisualStyleBackColor = false;
            this.rbtn_UseRecAngle.Visible = false;
            this.rbtn_UseRecAngle.CheckedChanged += new System.EventHandler(this.rbtn_UseRecAngle_CheckedChanged);
            // 
            // groupPanel4
            // 
            this.groupPanel4.BackColor = System.Drawing.Color.White;
            this.groupPanel4.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.groupPanel4.Controls.Add(this.labelX7);
            this.groupPanel4.Controls.Add(this.labelX2);
            this.groupPanel4.Controls.Add(this.dIn_MiniScore);
            this.groupPanel4.Controls.Add(this.btn_SearchReg);
            this.groupPanel4.Controls.Add(this.iIn_FindNum);
            this.groupPanel4.DisabledBackColor = System.Drawing.Color.Empty;
            this.groupPanel4.Location = new System.Drawing.Point(271, 3);
            this.groupPanel4.Name = "groupPanel4";
            this.groupPanel4.Size = new System.Drawing.Size(130, 130);
            // 
            // 
            // 
            this.groupPanel4.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.groupPanel4.Style.BackColorGradientAngle = 90;
            this.groupPanel4.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.groupPanel4.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel4.Style.BorderBottomWidth = 1;
            this.groupPanel4.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.groupPanel4.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel4.Style.BorderLeftWidth = 1;
            this.groupPanel4.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel4.Style.BorderRightWidth = 1;
            this.groupPanel4.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel4.Style.BorderTopWidth = 1;
            this.groupPanel4.Style.CornerDiameter = 4;
            this.groupPanel4.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.groupPanel4.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.groupPanel4.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.groupPanel4.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.groupPanel4.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.groupPanel4.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.groupPanel4.TabIndex = 155;
            this.groupPanel4.Text = "搜索参数";
            // 
            // labelX7
            // 
            this.labelX7.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX7.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX7.ForeColor = System.Drawing.Color.Black;
            this.labelX7.Location = new System.Drawing.Point(1, 31);
            this.labelX7.Name = "labelX7";
            this.labelX7.Size = new System.Drawing.Size(61, 23);
            this.labelX7.TabIndex = 143;
            this.labelX7.Text = "搜索个数:";
            this.labelX7.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // labelX2
            // 
            this.labelX2.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX2.ForeColor = System.Drawing.Color.Black;
            this.labelX2.Location = new System.Drawing.Point(0, 4);
            this.labelX2.Name = "labelX2";
            this.labelX2.Size = new System.Drawing.Size(61, 23);
            this.labelX2.TabIndex = 143;
            this.labelX2.Text = "分数阈值:";
            this.labelX2.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // dIn_MiniScore
            // 
            this.dIn_MiniScore.AllowEmptyState = false;
            this.dIn_MiniScore.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.dIn_MiniScore.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.dIn_MiniScore.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.dIn_MiniScore.DisplayFormat = "0.00";
            this.dIn_MiniScore.ForeColor = System.Drawing.Color.Black;
            this.dIn_MiniScore.Increment = 0.01D;
            this.dIn_MiniScore.Location = new System.Drawing.Point(59, 3);
            this.dIn_MiniScore.MaxValue = 1D;
            this.dIn_MiniScore.MinValue = 0.1D;
            this.dIn_MiniScore.Name = "dIn_MiniScore";
            this.dIn_MiniScore.ShowUpDown = true;
            this.dIn_MiniScore.Size = new System.Drawing.Size(49, 25);
            this.dIn_MiniScore.TabIndex = 144;
            this.dIn_MiniScore.Value = 0.8D;
            // 
            // btn_SearchReg
            // 
            this.btn_SearchReg.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_SearchReg.BackColor = System.Drawing.SystemColors.Control;
            this.btn_SearchReg.Checked = true;
            this.btn_SearchReg.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_SearchReg.FocusCuesEnabled = false;
            this.btn_SearchReg.Location = new System.Drawing.Point(33, 66);
            this.btn_SearchReg.Name = "btn_SearchReg";
            this.btn_SearchReg.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_SearchReg.Size = new System.Drawing.Size(61, 36);
            this.btn_SearchReg.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.btn_SearchReg.SubItemsExpandWidth = 0;
            this.btn_SearchReg.SymbolSize = 16F;
            this.btn_SearchReg.TabIndex = 130;
            this.btn_SearchReg.Text = "搜索区域";
            this.btn_SearchReg.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_SearchReg.Tooltip = "搜索区域";
            this.btn_SearchReg.Click += new System.EventHandler(this.btn_SearchReg_Click);
            // 
            // iIn_FindNum
            // 
            this.iIn_FindNum.AllowEmptyState = false;
            this.iIn_FindNum.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.iIn_FindNum.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iIn_FindNum.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iIn_FindNum.ForeColor = System.Drawing.Color.Black;
            this.iIn_FindNum.Location = new System.Drawing.Point(58, 31);
            this.iIn_FindNum.MaxValue = 1000;
            this.iIn_FindNum.MinValue = 1;
            this.iIn_FindNum.Name = "iIn_FindNum";
            this.iIn_FindNum.ShowUpDown = true;
            this.iIn_FindNum.Size = new System.Drawing.Size(49, 25);
            this.iIn_FindNum.TabIndex = 134;
            this.iIn_FindNum.Value = 1;
            // 
            // groupPanel1
            // 
            this.groupPanel1.BackColor = System.Drawing.Color.White;
            this.groupPanel1.ColorSchemeStyle = DevComponents.DotNetBar.eDotNetBarStyle.Office2007;
            this.groupPanel1.Controls.Add(this.Cb_UseShapeModel);
            this.groupPanel1.Controls.Add(this.btn_MaskAdd);
            this.groupPanel1.Controls.Add(this.btn_MaskDec);
            this.groupPanel1.Controls.Add(this.btn_MaskUndo);
            this.groupPanel1.Controls.Add(this.btn_MaskClear);
            this.groupPanel1.Controls.Add(this.db_MaskSize);
            this.groupPanel1.Controls.Add(this.lab8);
            this.groupPanel1.Controls.Add(this.cbx_极性选择);
            this.groupPanel1.Controls.Add(this.labelX56);
            this.groupPanel1.Controls.Add(this.iIn_MinContrast);
            this.groupPanel1.Controls.Add(this.labelX8);
            this.groupPanel1.Controls.Add(this.btn_ROIRectangle_Dec);
            this.groupPanel1.Controls.Add(this.tabControl1);
            this.groupPanel1.Controls.Add(this.labelX20);
            this.groupPanel1.Controls.Add(this.labelX19);
            this.groupPanel1.Controls.Add(this.labelX201);
            this.groupPanel1.Controls.Add(this.btn_ROIRectangle_Add);
            this.groupPanel1.Controls.Add(this.labelX112);
            this.groupPanel1.Controls.Add(this.dIn_StandCol);
            this.groupPanel1.Controls.Add(this.din_AngleExtent);
            this.groupPanel1.Controls.Add(this.dIn_StandRow);
            this.groupPanel1.Controls.Add(this.btn_Pick_CreateModel);
            this.groupPanel1.Controls.Add(this.btn_ROICircle_Dec);
            this.groupPanel1.Controls.Add(this.btn_ROICircle_Add);
            this.groupPanel1.Controls.Add(this.labelX203);
            this.groupPanel1.Controls.Add(this.din_AngleStart);
            this.groupPanel1.Controls.Add(this.labelX194);
            this.groupPanel1.Controls.Add(this.iIn_MinSize);
            this.groupPanel1.Controls.Add(this.iIn_Contrast_High);
            this.groupPanel1.Controls.Add(this.iIn_Contrast_Low);
            this.groupPanel1.Controls.Add(this.labelX196);
            this.groupPanel1.DisabledBackColor = System.Drawing.Color.Empty;
            this.groupPanel1.Location = new System.Drawing.Point(4, 3);
            this.groupPanel1.Name = "groupPanel1";
            this.groupPanel1.Size = new System.Drawing.Size(261, 453);
            // 
            // 
            // 
            this.groupPanel1.Style.BackColor2SchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground2;
            this.groupPanel1.Style.BackColorGradientAngle = 90;
            this.groupPanel1.Style.BackColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBackground;
            this.groupPanel1.Style.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel1.Style.BorderBottomWidth = 1;
            this.groupPanel1.Style.BorderColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelBorder;
            this.groupPanel1.Style.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel1.Style.BorderLeftWidth = 1;
            this.groupPanel1.Style.BorderRight = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel1.Style.BorderRightWidth = 1;
            this.groupPanel1.Style.BorderTop = DevComponents.DotNetBar.eStyleBorderType.Solid;
            this.groupPanel1.Style.BorderTopWidth = 1;
            this.groupPanel1.Style.CornerDiameter = 4;
            this.groupPanel1.Style.CornerType = DevComponents.DotNetBar.eCornerType.Rounded;
            this.groupPanel1.Style.TextAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Center;
            this.groupPanel1.Style.TextColorSchemePart = DevComponents.DotNetBar.eColorSchemePart.PanelText;
            this.groupPanel1.Style.TextLineAlignment = DevComponents.DotNetBar.eStyleTextAlignment.Near;
            // 
            // 
            // 
            this.groupPanel1.StyleMouseDown.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            // 
            // 
            // 
            this.groupPanel1.StyleMouseOver.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.groupPanel1.TabIndex = 155;
            this.groupPanel1.Text = "模板参数";
            // 
            // Cb_UseShapeModel
            // 
            // 
            // 
            // 
            this.Cb_UseShapeModel.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.Cb_UseShapeModel.Location = new System.Drawing.Point(160, 146);
            this.Cb_UseShapeModel.Name = "Cb_UseShapeModel";
            this.Cb_UseShapeModel.Size = new System.Drawing.Size(68, 32);
            this.Cb_UseShapeModel.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.Cb_UseShapeModel.TabIndex = 215;
            this.Cb_UseShapeModel.Text = "启用";
            this.Cb_UseShapeModel.CheckedChanged += new System.EventHandler(this.Cb_UseShapeModel_CheckedChanged);
            // 
            // btn_MaskAdd
            // 
            this.btn_MaskAdd.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_MaskAdd.BackColor = System.Drawing.SystemColors.Control;
            this.btn_MaskAdd.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_MaskAdd.FocusCuesEnabled = false;
            this.btn_MaskAdd.Location = new System.Drawing.Point(9, 226);
            this.btn_MaskAdd.Name = "btn_MaskAdd";
            this.btn_MaskAdd.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_MaskAdd.Size = new System.Drawing.Size(54, 21);
            this.btn_MaskAdd.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.btn_MaskAdd.SubItemsExpandWidth = 0;
            this.btn_MaskAdd.SymbolSize = 16F;
            this.btn_MaskAdd.TabIndex = 212;
            this.btn_MaskAdd.Text = "涂抹";
            this.btn_MaskAdd.Tooltip = "涂抹掩膜（点击进入编辑，左键拖动涂抹；再点本按钮或右键完成）";
            this.btn_MaskAdd.Click += new System.EventHandler(this.btn_MaskAdd_Click);
            // 
            // btn_MaskDec
            // 
            this.btn_MaskDec.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_MaskDec.BackColor = System.Drawing.SystemColors.Control;
            this.btn_MaskDec.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_MaskDec.FocusCuesEnabled = false;
            this.btn_MaskDec.Location = new System.Drawing.Point(71, 225);
            this.btn_MaskDec.Name = "btn_MaskDec";
            this.btn_MaskDec.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_MaskDec.Size = new System.Drawing.Size(54, 21);
            this.btn_MaskDec.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.btn_MaskDec.SubItemsExpandWidth = 0;
            this.btn_MaskDec.SymbolSize = 16F;
            this.btn_MaskDec.TabIndex = 213;
            this.btn_MaskDec.Text = "擦除";
            this.btn_MaskDec.Tooltip = "擦除掩膜（编辑中切换橡皮，左键拖动擦除；再点本按钮或右键完成）";
            this.btn_MaskDec.Click += new System.EventHandler(this.btn_MaskDec_Click);
            // 
            // btn_MaskUndo
            // 
            this.btn_MaskUndo.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_MaskUndo.BackColor = System.Drawing.SystemColors.Control;
            this.btn_MaskUndo.Checked = true;
            this.btn_MaskUndo.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_MaskUndo.Enabled = false;
            this.btn_MaskUndo.FocusCuesEnabled = false;
            this.btn_MaskUndo.Location = new System.Drawing.Point(145, 199);
            this.btn_MaskUndo.Name = "btn_MaskUndo";
            this.btn_MaskUndo.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_MaskUndo.Size = new System.Drawing.Size(54, 21);
            this.btn_MaskUndo.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.btn_MaskUndo.SubItemsExpandWidth = 0;
            this.btn_MaskUndo.SymbolSize = 16F;
            this.btn_MaskUndo.TabIndex = 216;
            this.btn_MaskUndo.Text = "撤销";
            this.btn_MaskUndo.Tooltip = "撤销上一笔（Ctrl+Z），重做 Ctrl+Y";
            this.btn_MaskUndo.Click += new System.EventHandler(this.btn_MaskUndo_Click);
            // 
            // btn_MaskClear
            // 
            this.btn_MaskClear.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_MaskClear.BackColor = System.Drawing.SystemColors.Control;
            this.btn_MaskClear.Checked = true;
            this.btn_MaskClear.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_MaskClear.Enabled = false;
            this.btn_MaskClear.FocusCuesEnabled = false;
            this.btn_MaskClear.Location = new System.Drawing.Point(145, 225);
            this.btn_MaskClear.Name = "btn_MaskClear";
            this.btn_MaskClear.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_MaskClear.Size = new System.Drawing.Size(54, 21);
            this.btn_MaskClear.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.btn_MaskClear.SubItemsExpandWidth = 0;
            this.btn_MaskClear.SymbolSize = 16F;
            this.btn_MaskClear.TabIndex = 217;
            this.btn_MaskClear.Text = "清空";
            this.btn_MaskClear.Tooltip = "清空整个掩膜（可撤销）";
            this.btn_MaskClear.Click += new System.EventHandler(this.btn_MaskClear_Click);
            // 
            // db_MaskSize
            // 
            this.db_MaskSize.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.db_MaskSize.BackgroundStyle.BackColor = System.Drawing.SystemColors.Control;
            this.db_MaskSize.BackgroundStyle.Class = "DateTimeInputBackground";
            this.db_MaskSize.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.db_MaskSize.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.db_MaskSize.DisplayFormat = "0";
            this.db_MaskSize.ForeColor = System.Drawing.Color.Black;
            this.db_MaskSize.Increment = 1D;
            this.db_MaskSize.Location = new System.Drawing.Point(71, 198);
            this.db_MaskSize.MaxValue = 500D;
            this.db_MaskSize.MinValue = 1D;
            this.db_MaskSize.Name = "db_MaskSize";
            this.db_MaskSize.ShowUpDown = true;
            this.db_MaskSize.Size = new System.Drawing.Size(50, 25);
            this.db_MaskSize.TabIndex = 211;
            this.db_MaskSize.Value = 30D;
            this.db_MaskSize.ValueChanged += new System.EventHandler(this.db_MaskSize_ValueChanged);
            // 
            // lab8
            // 
            this.lab8.AutoSize = true;
            this.lab8.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.lab8.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.lab8.ForeColor = System.Drawing.Color.Black;
            this.lab8.Location = new System.Drawing.Point(7, 201);
            this.lab8.Name = "lab8";
            this.lab8.Size = new System.Drawing.Size(85, 21);
            this.lab8.TabIndex = 210;
            this.lab8.Text = "掩膜尺寸：";
            this.lab8.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // cbx_极性选择
            // 
            this.cbx_极性选择.DisplayMember = "Text";
            this.cbx_极性选择.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbx_极性选择.ForeColor = System.Drawing.Color.Black;
            this.cbx_极性选择.FormattingEnabled = true;
            this.cbx_极性选择.ItemHeight = 15;
            this.cbx_极性选择.Items.AddRange(new object[] {
            this.comboItem10,
            this.comboItem11,
            this.comboItem12});
            this.cbx_极性选择.Location = new System.Drawing.Point(71, 143);
            this.cbx_极性选择.Name = "cbx_极性选择";
            this.cbx_极性选择.Size = new System.Drawing.Size(83, 21);
            this.cbx_极性选择.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_极性选择.TabIndex = 209;
            this.cbx_极性选择.Text = "不允许变化";
            // 
            // comboItem10
            // 
            this.comboItem10.Text = "不允许变化";
            // 
            // comboItem11
            // 
            this.comboItem11.Text = "忽略全部";
            // 
            // comboItem12
            // 
            this.comboItem12.Text = "忽略局部";
            // 
            // labelX56
            // 
            this.labelX56.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX56.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX56.ForeColor = System.Drawing.Color.Black;
            this.labelX56.Location = new System.Drawing.Point(-1, 143);
            this.labelX56.Name = "labelX56";
            this.labelX56.Size = new System.Drawing.Size(61, 23);
            this.labelX56.TabIndex = 208;
            this.labelX56.Text = "极性:";
            this.labelX56.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // iIn_MinContrast
            // 
            this.iIn_MinContrast.AllowEmptyState = false;
            this.iIn_MinContrast.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.iIn_MinContrast.BackgroundStyle.Class = "DateTimeInputBackground";
            this.iIn_MinContrast.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iIn_MinContrast.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iIn_MinContrast.ForeColor = System.Drawing.Color.Black;
            this.iIn_MinContrast.Location = new System.Drawing.Point(74, 170);
            this.iIn_MinContrast.MaxValue = 255;
            this.iIn_MinContrast.MinValue = 1;
            this.iIn_MinContrast.Name = "iIn_MinContrast";
            this.iIn_MinContrast.ShowUpDown = true;
            this.iIn_MinContrast.Size = new System.Drawing.Size(62, 25);
            this.iIn_MinContrast.TabIndex = 207;
            this.iIn_MinContrast.Value = 10;
            // 
            // labelX8
            // 
            this.labelX8.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX8.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX8.ForeColor = System.Drawing.Color.Black;
            this.labelX8.Location = new System.Drawing.Point(-7, 172);
            this.labelX8.Name = "labelX8";
            this.labelX8.Size = new System.Drawing.Size(76, 23);
            this.labelX8.TabIndex = 206;
            this.labelX8.Text = "最小对比度:";
            this.labelX8.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // btn_ROIRectangle_Dec
            // 
            this.btn_ROIRectangle_Dec.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_ROIRectangle_Dec.BackColor = System.Drawing.Color.Transparent;
            this.btn_ROIRectangle_Dec.Checked = true;
            this.btn_ROIRectangle_Dec.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_ROIRectangle_Dec.FocusCuesEnabled = false;
            this.btn_ROIRectangle_Dec.Location = new System.Drawing.Point(192, 5);
            this.btn_ROIRectangle_Dec.Name = "btn_ROIRectangle_Dec";
            this.btn_ROIRectangle_Dec.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_ROIRectangle_Dec.Size = new System.Drawing.Size(60, 39);
            this.btn_ROIRectangle_Dec.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.btn_ROIRectangle_Dec.SubItemsExpandWidth = 0;
            this.btn_ROIRectangle_Dec.Symbol = "";
            this.btn_ROIRectangle_Dec.SymbolSize = 16F;
            this.btn_ROIRectangle_Dec.TabIndex = 144;
            this.btn_ROIRectangle_Dec.Text = "矩\r\n形-";
            this.btn_ROIRectangle_Dec.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_ROIRectangle_Dec.Tooltip = "感兴趣区域";
            this.btn_ROIRectangle_Dec.Click += new System.EventHandler(this.btn_ROIRectangle_Dec_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.ForeColor = System.Drawing.Color.Black;
            this.tabControl1.Location = new System.Drawing.Point(-1, 251);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(254, 124);
            this.tabControl1.TabIndex = 143;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.iin_measure_num_圆形卡尺);
            this.tabPage1.Controls.Add(this.labelX41);
            this.tabPage1.Controls.Add(this.labelX21);
            this.tabPage1.Controls.Add(this.labelX22);
            this.tabPage1.Controls.Add(this.labelX23);
            this.tabPage1.Controls.Add(this.din_灰度阈值_圆形卡尺);
            this.tabPage1.Controls.Add(this.btn_AlgoCircle);
            this.tabPage1.Controls.Add(this.din_len2_圆形卡尺);
            this.tabPage1.Controls.Add(this.din_len1_圆形卡尺);
            this.tabPage1.Controls.Add(this.btn_画圆);
            this.tabPage1.Controls.Add(this.btn_重新设置模板中心);
            this.tabPage1.ForeColor = System.Drawing.Color.Black;
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(246, 95);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "圆形";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // iin_measure_num_圆形卡尺
            // 
            // 
            // 
            // 
            this.iin_measure_num_圆形卡尺.BackgroundStyle.Class = "DateTimeInputBackground";
            this.iin_measure_num_圆形卡尺.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iin_measure_num_圆形卡尺.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iin_measure_num_圆形卡尺.ForeColor = System.Drawing.Color.Black;
            this.iin_measure_num_圆形卡尺.Location = new System.Drawing.Point(182, 32);
            this.iin_measure_num_圆形卡尺.Name = "iin_measure_num_圆形卡尺";
            this.iin_measure_num_圆形卡尺.ShowUpDown = true;
            this.iin_measure_num_圆形卡尺.Size = new System.Drawing.Size(59, 25);
            this.iin_measure_num_圆形卡尺.TabIndex = 163;
            this.iin_measure_num_圆形卡尺.Value = 50;
            // 
            // labelX41
            // 
            // 
            // 
            // 
            this.labelX41.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX41.ForeColor = System.Drawing.Color.Black;
            this.labelX41.Location = new System.Drawing.Point(137, 32);
            this.labelX41.Name = "labelX41";
            this.labelX41.Size = new System.Drawing.Size(39, 23);
            this.labelX41.TabIndex = 162;
            this.labelX41.Text = "点数";
            this.labelX41.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX21
            // 
            // 
            // 
            // 
            this.labelX21.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX21.ForeColor = System.Drawing.Color.Black;
            this.labelX21.Location = new System.Drawing.Point(18, 30);
            this.labelX21.Name = "labelX21";
            this.labelX21.Size = new System.Drawing.Size(58, 23);
            this.labelX21.TabIndex = 151;
            this.labelX21.Text = "灰度阈值";
            // 
            // labelX22
            // 
            // 
            // 
            // 
            this.labelX22.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX22.ForeColor = System.Drawing.Color.Black;
            this.labelX22.Location = new System.Drawing.Point(110, 6);
            this.labelX22.Name = "labelX22";
            this.labelX22.Size = new System.Drawing.Size(39, 23);
            this.labelX22.TabIndex = 152;
            this.labelX22.Text = "宽度";
            // 
            // labelX23
            // 
            // 
            // 
            // 
            this.labelX23.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX23.ForeColor = System.Drawing.Color.Black;
            this.labelX23.Location = new System.Drawing.Point(18, 6);
            this.labelX23.Name = "labelX23";
            this.labelX23.Size = new System.Drawing.Size(39, 23);
            this.labelX23.TabIndex = 153;
            this.labelX23.Text = "高度";
            // 
            // din_灰度阈值_圆形卡尺
            // 
            // 
            // 
            // 
            this.din_灰度阈值_圆形卡尺.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_灰度阈值_圆形卡尺.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_灰度阈值_圆形卡尺.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_灰度阈值_圆形卡尺.ForeColor = System.Drawing.Color.Black;
            this.din_灰度阈值_圆形卡尺.Increment = 1D;
            this.din_灰度阈值_圆形卡尺.Location = new System.Drawing.Point(81, 30);
            this.din_灰度阈值_圆形卡尺.Name = "din_灰度阈值_圆形卡尺";
            this.din_灰度阈值_圆形卡尺.Size = new System.Drawing.Size(48, 25);
            this.din_灰度阈值_圆形卡尺.TabIndex = 148;
            this.din_灰度阈值_圆形卡尺.Value = 30D;
            // 
            // btn_AlgoCircle
            // 
            this.btn_AlgoCircle.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_AlgoCircle.BackColor = System.Drawing.SystemColors.Control;
            this.btn_AlgoCircle.Checked = true;
            this.btn_AlgoCircle.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_AlgoCircle.FocusCuesEnabled = false;
            this.btn_AlgoCircle.Location = new System.Drawing.Point(70, 54);
            this.btn_AlgoCircle.Name = "btn_AlgoCircle";
            this.btn_AlgoCircle.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_AlgoCircle.Size = new System.Drawing.Size(60, 40);
            this.btn_AlgoCircle.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_AlgoCircle.SubItemsExpandWidth = 0;
            this.btn_AlgoCircle.Symbol = "";
            this.btn_AlgoCircle.SymbolSize = 12F;
            this.btn_AlgoCircle.TabIndex = 131;
            this.btn_AlgoCircle.Text = "计算";
            this.btn_AlgoCircle.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_AlgoCircle.Tooltip = "计算圆形中心";
            this.btn_AlgoCircle.Click += new System.EventHandler(this.btn_AlgoCircle_Click);
            // 
            // din_len2_圆形卡尺
            // 
            // 
            // 
            // 
            this.din_len2_圆形卡尺.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_len2_圆形卡尺.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_len2_圆形卡尺.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_len2_圆形卡尺.ForeColor = System.Drawing.Color.Black;
            this.din_len2_圆形卡尺.Increment = 1D;
            this.din_len2_圆形卡尺.Location = new System.Drawing.Point(149, 6);
            this.din_len2_圆形卡尺.Name = "din_len2_圆形卡尺";
            this.din_len2_圆形卡尺.Size = new System.Drawing.Size(45, 25);
            this.din_len2_圆形卡尺.TabIndex = 149;
            this.din_len2_圆形卡尺.Value = 5D;
            // 
            // din_len1_圆形卡尺
            // 
            // 
            // 
            // 
            this.din_len1_圆形卡尺.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_len1_圆形卡尺.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_len1_圆形卡尺.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_len1_圆形卡尺.ForeColor = System.Drawing.Color.Black;
            this.din_len1_圆形卡尺.Increment = 1D;
            this.din_len1_圆形卡尺.Location = new System.Drawing.Point(59, 6);
            this.din_len1_圆形卡尺.Name = "din_len1_圆形卡尺";
            this.din_len1_圆形卡尺.Size = new System.Drawing.Size(45, 25);
            this.din_len1_圆形卡尺.TabIndex = 150;
            this.din_len1_圆形卡尺.Value = 10D;
            // 
            // btn_画圆
            // 
            this.btn_画圆.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_画圆.BackColor = System.Drawing.Color.Transparent;
            this.btn_画圆.Checked = true;
            this.btn_画圆.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_画圆.FocusCuesEnabled = false;
            this.btn_画圆.Location = new System.Drawing.Point(2, 55);
            this.btn_画圆.Name = "btn_画圆";
            this.btn_画圆.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_画圆.Size = new System.Drawing.Size(66, 38);
            this.btn_画圆.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_画圆.SubItemsExpandWidth = 0;
            this.btn_画圆.Symbol = "";
            this.btn_画圆.SymbolSize = 12F;
            this.btn_画圆.TabIndex = 129;
            this.btn_画圆.Text = "画圆";
            this.btn_画圆.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_画圆.Tooltip = "感兴趣区域";
            this.btn_画圆.Click += new System.EventHandler(this.btn_画圆_Click);
            // 
            // btn_重新设置模板中心
            // 
            this.btn_重新设置模板中心.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_重新设置模板中心.BackColor = System.Drawing.Color.PeachPuff;
            this.btn_重新设置模板中心.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.btn_重新设置模板中心.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_重新设置模板中心.Location = new System.Drawing.Point(137, 56);
            this.btn_重新设置模板中心.Name = "btn_重新设置模板中心";
            this.btn_重新设置模板中心.Size = new System.Drawing.Size(103, 38);
            this.btn_重新设置模板中心.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_重新设置模板中心.TabIndex = 2;
            this.btn_重新设置模板中心.Text = "重设模板中心";
            this.btn_重新设置模板中心.Click += new System.EventHandler(this.btn_重新设置模板中心_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.iin_measure_num_矩形卡尺);
            this.tabPage2.Controls.Add(this.btn_AlgoRect);
            this.tabPage2.Controls.Add(this.labelX24);
            this.tabPage2.Controls.Add(this.labelX40);
            this.tabPage2.Controls.Add(this.labelX25);
            this.tabPage2.Controls.Add(this.labelX26);
            this.tabPage2.Controls.Add(this.din_灰度阈值_矩形卡尺);
            this.tabPage2.Controls.Add(this.din_len2_矩形卡尺);
            this.tabPage2.Controls.Add(this.din_len1_矩形卡尺);
            this.tabPage2.Controls.Add(this.btn_画矩形);
            this.tabPage2.Controls.Add(this.btn_测矩形重新设置模板中心);
            this.tabPage2.ForeColor = System.Drawing.Color.Black;
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(246, 95);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "矩形";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // iin_measure_num_矩形卡尺
            // 
            // 
            // 
            // 
            this.iin_measure_num_矩形卡尺.BackgroundStyle.Class = "DateTimeInputBackground";
            this.iin_measure_num_矩形卡尺.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iin_measure_num_矩形卡尺.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iin_measure_num_矩形卡尺.ForeColor = System.Drawing.Color.Black;
            this.iin_measure_num_矩形卡尺.Location = new System.Drawing.Point(180, 30);
            this.iin_measure_num_矩形卡尺.Name = "iin_measure_num_矩形卡尺";
            this.iin_measure_num_矩形卡尺.ShowUpDown = true;
            this.iin_measure_num_矩形卡尺.Size = new System.Drawing.Size(59, 25);
            this.iin_measure_num_矩形卡尺.TabIndex = 161;
            this.iin_measure_num_矩形卡尺.Value = 50;
            // 
            // btn_AlgoRect
            // 
            this.btn_AlgoRect.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_AlgoRect.BackColor = System.Drawing.SystemColors.Control;
            this.btn_AlgoRect.Checked = true;
            this.btn_AlgoRect.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_AlgoRect.FocusCuesEnabled = false;
            this.btn_AlgoRect.Location = new System.Drawing.Point(78, 55);
            this.btn_AlgoRect.Name = "btn_AlgoRect";
            this.btn_AlgoRect.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_AlgoRect.Size = new System.Drawing.Size(60, 40);
            this.btn_AlgoRect.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_AlgoRect.SubItemsExpandWidth = 0;
            this.btn_AlgoRect.Symbol = "";
            this.btn_AlgoRect.SymbolSize = 12F;
            this.btn_AlgoRect.TabIndex = 160;
            this.btn_AlgoRect.Text = "计算";
            this.btn_AlgoRect.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_AlgoRect.Tooltip = "计算圆形中心";
            this.btn_AlgoRect.Click += new System.EventHandler(this.btn_AlgoRect_Click);
            // 
            // labelX24
            // 
            // 
            // 
            // 
            this.labelX24.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX24.ForeColor = System.Drawing.Color.Black;
            this.labelX24.Location = new System.Drawing.Point(12, 30);
            this.labelX24.Name = "labelX24";
            this.labelX24.Size = new System.Drawing.Size(58, 23);
            this.labelX24.TabIndex = 157;
            this.labelX24.Text = "灰度阈值";
            // 
            // labelX40
            // 
            // 
            // 
            // 
            this.labelX40.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX40.ForeColor = System.Drawing.Color.Black;
            this.labelX40.Location = new System.Drawing.Point(136, 32);
            this.labelX40.Name = "labelX40";
            this.labelX40.Size = new System.Drawing.Size(39, 23);
            this.labelX40.TabIndex = 158;
            this.labelX40.Text = "点数";
            this.labelX40.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX25
            // 
            // 
            // 
            // 
            this.labelX25.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX25.ForeColor = System.Drawing.Color.Black;
            this.labelX25.Location = new System.Drawing.Point(109, 4);
            this.labelX25.Name = "labelX25";
            this.labelX25.Size = new System.Drawing.Size(39, 23);
            this.labelX25.TabIndex = 158;
            this.labelX25.Text = "宽度";
            this.labelX25.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX26
            // 
            // 
            // 
            // 
            this.labelX26.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX26.ForeColor = System.Drawing.Color.Black;
            this.labelX26.Location = new System.Drawing.Point(12, 5);
            this.labelX26.Name = "labelX26";
            this.labelX26.Size = new System.Drawing.Size(39, 23);
            this.labelX26.TabIndex = 159;
            this.labelX26.Text = "高度";
            // 
            // din_灰度阈值_矩形卡尺
            // 
            // 
            // 
            // 
            this.din_灰度阈值_矩形卡尺.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_灰度阈值_矩形卡尺.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_灰度阈值_矩形卡尺.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_灰度阈值_矩形卡尺.ForeColor = System.Drawing.Color.Black;
            this.din_灰度阈值_矩形卡尺.Increment = 1D;
            this.din_灰度阈值_矩形卡尺.Location = new System.Drawing.Point(76, 30);
            this.din_灰度阈值_矩形卡尺.Name = "din_灰度阈值_矩形卡尺";
            this.din_灰度阈值_矩形卡尺.Size = new System.Drawing.Size(48, 25);
            this.din_灰度阈值_矩形卡尺.TabIndex = 154;
            this.din_灰度阈值_矩形卡尺.Value = 30D;
            // 
            // din_len2_矩形卡尺
            // 
            // 
            // 
            // 
            this.din_len2_矩形卡尺.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_len2_矩形卡尺.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_len2_矩形卡尺.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_len2_矩形卡尺.ForeColor = System.Drawing.Color.Black;
            this.din_len2_矩形卡尺.Increment = 1D;
            this.din_len2_矩形卡尺.Location = new System.Drawing.Point(154, 5);
            this.din_len2_矩形卡尺.Name = "din_len2_矩形卡尺";
            this.din_len2_矩形卡尺.Size = new System.Drawing.Size(45, 25);
            this.din_len2_矩形卡尺.TabIndex = 155;
            this.din_len2_矩形卡尺.Value = 5D;
            // 
            // din_len1_矩形卡尺
            // 
            // 
            // 
            // 
            this.din_len1_矩形卡尺.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_len1_矩形卡尺.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_len1_矩形卡尺.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_len1_矩形卡尺.ForeColor = System.Drawing.Color.Black;
            this.din_len1_矩形卡尺.Increment = 1D;
            this.din_len1_矩形卡尺.Location = new System.Drawing.Point(53, 5);
            this.din_len1_矩形卡尺.Name = "din_len1_矩形卡尺";
            this.din_len1_矩形卡尺.Size = new System.Drawing.Size(45, 25);
            this.din_len1_矩形卡尺.TabIndex = 156;
            this.din_len1_矩形卡尺.Value = 10D;
            // 
            // btn_画矩形
            // 
            this.btn_画矩形.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_画矩形.BackColor = System.Drawing.Color.Transparent;
            this.btn_画矩形.Checked = true;
            this.btn_画矩形.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_画矩形.FocusCuesEnabled = false;
            this.btn_画矩形.Location = new System.Drawing.Point(4, 55);
            this.btn_画矩形.Name = "btn_画矩形";
            this.btn_画矩形.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_画矩形.Size = new System.Drawing.Size(70, 38);
            this.btn_画矩形.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_画矩形.SubItemsExpandWidth = 0;
            this.btn_画矩形.Symbol = "";
            this.btn_画矩形.SymbolSize = 12F;
            this.btn_画矩形.TabIndex = 129;
            this.btn_画矩形.Text = "画矩形";
            this.btn_画矩形.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_画矩形.Tooltip = "感兴趣区域";
            this.btn_画矩形.Click += new System.EventHandler(this.btn_画矩形_Click);
            // 
            // btn_测矩形重新设置模板中心
            // 
            this.btn_测矩形重新设置模板中心.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_测矩形重新设置模板中心.BackColor = System.Drawing.Color.PeachPuff;
            this.btn_测矩形重新设置模板中心.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.btn_测矩形重新设置模板中心.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_测矩形重新设置模板中心.Location = new System.Drawing.Point(143, 55);
            this.btn_测矩形重新设置模板中心.Name = "btn_测矩形重新设置模板中心";
            this.btn_测矩形重新设置模板中心.Size = new System.Drawing.Size(96, 38);
            this.btn_测矩形重新设置模板中心.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_测矩形重新设置模板中心.TabIndex = 2;
            this.btn_测矩形重新设置模板中心.Text = "重设模板中心";
            this.btn_测矩形重新设置模板中心.Click += new System.EventHandler(this.btn_测矩形重新设置模板中心_Click);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.buttonX3);
            this.tabPage3.Controls.Add(this.buttonX4);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(246, 95);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "产品中心";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // buttonX3
            // 
            this.buttonX3.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonX3.BackColor = System.Drawing.SystemColors.Control;
            this.buttonX3.Checked = true;
            this.buttonX3.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.buttonX3.FocusCuesEnabled = false;
            this.buttonX3.Location = new System.Drawing.Point(16, 6);
            this.buttonX3.Name = "buttonX3";
            this.buttonX3.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.buttonX3.Size = new System.Drawing.Size(131, 40);
            this.buttonX3.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.buttonX3.SubItemsExpandWidth = 0;
            this.buttonX3.Symbol = "";
            this.buttonX3.SymbolSize = 12F;
            this.buttonX3.TabIndex = 166;
            this.buttonX3.Text = "获取产品中心";
            this.buttonX3.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.buttonX3.Tooltip = "获取产品中心";
            this.buttonX3.Click += new System.EventHandler(this.buttonX3_Click);
            // 
            // buttonX4
            // 
            this.buttonX4.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.buttonX4.BackColor = System.Drawing.Color.PeachPuff;
            this.buttonX4.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.buttonX4.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.buttonX4.Location = new System.Drawing.Point(20, 52);
            this.buttonX4.Name = "buttonX4";
            this.buttonX4.Size = new System.Drawing.Size(113, 38);
            this.buttonX4.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.buttonX4.TabIndex = 165;
            this.buttonX4.Text = "重新设置模板中心";
            this.buttonX4.Click += new System.EventHandler(this.buttonX4_Click);
            // 
            // labelX20
            // 
            this.labelX20.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX20.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX20.ForeColor = System.Drawing.Color.Black;
            this.labelX20.Location = new System.Drawing.Point(6, 379);
            this.labelX20.Name = "labelX20";
            this.labelX20.Size = new System.Drawing.Size(99, 23);
            this.labelX20.TabIndex = 143;
            this.labelX20.Text = "模版中心X:";
            this.labelX20.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // labelX19
            // 
            this.labelX19.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX19.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX19.ForeColor = System.Drawing.Color.Black;
            this.labelX19.Location = new System.Drawing.Point(6, 405);
            this.labelX19.Name = "labelX19";
            this.labelX19.Size = new System.Drawing.Size(99, 23);
            this.labelX19.TabIndex = 143;
            this.labelX19.Text = "模版中心Y:";
            this.labelX19.TextAlignment = System.Drawing.StringAlignment.Center;
            // 
            // labelX201
            // 
            this.labelX201.AutoSize = true;
            this.labelX201.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX201.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX201.ForeColor = System.Drawing.Color.Black;
            this.labelX201.Location = new System.Drawing.Point(15, 5);
            this.labelX201.Name = "labelX201";
            this.labelX201.Size = new System.Drawing.Size(69, 21);
            this.labelX201.TabIndex = 138;
            this.labelX201.Text = "起始角：";
            this.labelX201.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // btn_ROIRectangle_Add
            // 
            this.btn_ROIRectangle_Add.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_ROIRectangle_Add.BackColor = System.Drawing.Color.Transparent;
            this.btn_ROIRectangle_Add.Checked = true;
            this.btn_ROIRectangle_Add.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_ROIRectangle_Add.FocusCuesEnabled = false;
            this.btn_ROIRectangle_Add.Location = new System.Drawing.Point(130, 5);
            this.btn_ROIRectangle_Add.Name = "btn_ROIRectangle_Add";
            this.btn_ROIRectangle_Add.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_ROIRectangle_Add.Size = new System.Drawing.Size(60, 39);
            this.btn_ROIRectangle_Add.Style = DevComponents.DotNetBar.eDotNetBarStyle.Windows7;
            this.btn_ROIRectangle_Add.SubItemsExpandWidth = 0;
            this.btn_ROIRectangle_Add.Symbol = "";
            this.btn_ROIRectangle_Add.SymbolSize = 16F;
            this.btn_ROIRectangle_Add.TabIndex = 130;
            this.btn_ROIRectangle_Add.Text = "矩\r\n形+";
            this.btn_ROIRectangle_Add.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_ROIRectangle_Add.Tooltip = "感兴趣区域";
            this.btn_ROIRectangle_Add.Click += new System.EventHandler(this.btn_ROIRectangle_Add_Click);
            // 
            // labelX112
            // 
            this.labelX112.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX112.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX112.ForeColor = System.Drawing.Color.Black;
            this.labelX112.Location = new System.Drawing.Point(-4, 117);
            this.labelX112.Name = "labelX112";
            this.labelX112.Size = new System.Drawing.Size(75, 23);
            this.labelX112.TabIndex = 137;
            this.labelX112.Text = "最小尺寸:";
            this.labelX112.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // dIn_StandCol
            // 
            this.dIn_StandCol.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.dIn_StandCol.BackgroundStyle.Class = "DateTimeInputBackground";
            this.dIn_StandCol.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.dIn_StandCol.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.dIn_StandCol.DisplayFormat = "0.00";
            this.dIn_StandCol.ForeColor = System.Drawing.Color.Black;
            this.dIn_StandCol.Increment = 1D;
            this.dIn_StandCol.Location = new System.Drawing.Point(110, 379);
            this.dIn_StandCol.Name = "dIn_StandCol";
            this.dIn_StandCol.Size = new System.Drawing.Size(56, 25);
            this.dIn_StandCol.TabIndex = 140;
            this.dIn_StandCol.Value = 10D;
            // 
            // din_AngleExtent
            // 
            this.din_AngleExtent.AllowEmptyState = false;
            this.din_AngleExtent.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_AngleExtent.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_AngleExtent.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_AngleExtent.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_AngleExtent.ForeColor = System.Drawing.Color.Black;
            this.din_AngleExtent.Increment = 1D;
            this.din_AngleExtent.Location = new System.Drawing.Point(71, 31);
            this.din_AngleExtent.Name = "din_AngleExtent";
            this.din_AngleExtent.Size = new System.Drawing.Size(57, 25);
            this.din_AngleExtent.TabIndex = 141;
            this.din_AngleExtent.Value = 60D;
            // 
            // dIn_StandRow
            // 
            this.dIn_StandRow.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.dIn_StandRow.BackgroundStyle.Class = "DateTimeInputBackground";
            this.dIn_StandRow.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.dIn_StandRow.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.dIn_StandRow.DisplayFormat = "0.00";
            this.dIn_StandRow.ForeColor = System.Drawing.Color.Black;
            this.dIn_StandRow.Increment = 1D;
            this.dIn_StandRow.Location = new System.Drawing.Point(111, 404);
            this.dIn_StandRow.Name = "dIn_StandRow";
            this.dIn_StandRow.Size = new System.Drawing.Size(56, 25);
            this.dIn_StandRow.TabIndex = 140;
            this.dIn_StandRow.Value = 10D;
            // 
            // btn_Pick_CreateModel
            // 
            this.btn_Pick_CreateModel.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_Pick_CreateModel.BackColor = System.Drawing.Color.Transparent;
            this.btn_Pick_CreateModel.Checked = true;
            this.btn_Pick_CreateModel.ColorTable = DevComponents.DotNetBar.eButtonColor.MagentaWithBackground;
            this.btn_Pick_CreateModel.FocusCuesEnabled = false;
            this.btn_Pick_CreateModel.Location = new System.Drawing.Point(138, 100);
            this.btn_Pick_CreateModel.Name = "btn_Pick_CreateModel";
            this.btn_Pick_CreateModel.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(2);
            this.btn_Pick_CreateModel.Size = new System.Drawing.Size(103, 40);
            this.btn_Pick_CreateModel.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_Pick_CreateModel.SubItemsExpandWidth = 0;
            this.btn_Pick_CreateModel.Symbol = "";
            this.btn_Pick_CreateModel.SymbolSize = 16F;
            this.btn_Pick_CreateModel.TabIndex = 132;
            this.btn_Pick_CreateModel.Text = "创建模板";
            this.btn_Pick_CreateModel.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_Pick_CreateModel.Tooltip = "创建产品模板";
            this.btn_Pick_CreateModel.Click += new System.EventHandler(this.btn_Pick_CreateModel_Click);
            // 
            // btn_ROICircle_Dec
            // 
            this.btn_ROICircle_Dec.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_ROICircle_Dec.BackColor = System.Drawing.Color.Transparent;
            this.btn_ROICircle_Dec.Checked = true;
            this.btn_ROICircle_Dec.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_ROICircle_Dec.FocusCuesEnabled = false;
            this.btn_ROICircle_Dec.Location = new System.Drawing.Point(193, 50);
            this.btn_ROICircle_Dec.Name = "btn_ROICircle_Dec";
            this.btn_ROICircle_Dec.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_ROICircle_Dec.Size = new System.Drawing.Size(60, 40);
            this.btn_ROICircle_Dec.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_ROICircle_Dec.SubItemsExpandWidth = 0;
            this.btn_ROICircle_Dec.Symbol = "";
            this.btn_ROICircle_Dec.SymbolSize = 16F;
            this.btn_ROICircle_Dec.TabIndex = 129;
            this.btn_ROICircle_Dec.Text = "圆\r\n形-";
            this.btn_ROICircle_Dec.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_ROICircle_Dec.Tooltip = "感兴趣区域";
            this.btn_ROICircle_Dec.Click += new System.EventHandler(this.btn_ROICircle_Dec_Click);
            // 
            // btn_ROICircle_Add
            // 
            this.btn_ROICircle_Add.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_ROICircle_Add.BackColor = System.Drawing.Color.Transparent;
            this.btn_ROICircle_Add.Checked = true;
            this.btn_ROICircle_Add.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_ROICircle_Add.FocusCuesEnabled = false;
            this.btn_ROICircle_Add.Location = new System.Drawing.Point(129, 50);
            this.btn_ROICircle_Add.Name = "btn_ROICircle_Add";
            this.btn_ROICircle_Add.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_ROICircle_Add.Size = new System.Drawing.Size(60, 40);
            this.btn_ROICircle_Add.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_ROICircle_Add.SubItemsExpandWidth = 0;
            this.btn_ROICircle_Add.Symbol = "";
            this.btn_ROICircle_Add.SymbolSize = 16F;
            this.btn_ROICircle_Add.TabIndex = 129;
            this.btn_ROICircle_Add.Text = "圆\r\n形+";
            this.btn_ROICircle_Add.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_ROICircle_Add.Tooltip = "感兴趣区域";
            this.btn_ROICircle_Add.Click += new System.EventHandler(this.btn_ROICircle_Add_Click);
            // 
            // labelX203
            // 
            this.labelX203.AutoSize = true;
            this.labelX203.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX203.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX203.ForeColor = System.Drawing.Color.Black;
            this.labelX203.Location = new System.Drawing.Point(3, 33);
            this.labelX203.Name = "labelX203";
            this.labelX203.Size = new System.Drawing.Size(85, 21);
            this.labelX203.TabIndex = 139;
            this.labelX203.Text = "角度范围：";
            this.labelX203.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // din_AngleStart
            // 
            this.din_AngleStart.AllowEmptyState = false;
            this.din_AngleStart.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.din_AngleStart.BackgroundStyle.Class = "DateTimeInputBackground";
            this.din_AngleStart.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.din_AngleStart.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.din_AngleStart.DisplayFormat = "0.00";
            this.din_AngleStart.ForeColor = System.Drawing.Color.Black;
            this.din_AngleStart.Increment = 1D;
            this.din_AngleStart.Location = new System.Drawing.Point(71, 3);
            this.din_AngleStart.Name = "din_AngleStart";
            this.din_AngleStart.Size = new System.Drawing.Size(57, 25);
            this.din_AngleStart.TabIndex = 140;
            this.din_AngleStart.Value = -30D;
            // 
            // labelX194
            // 
            this.labelX194.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX194.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX194.ForeColor = System.Drawing.Color.Black;
            this.labelX194.Location = new System.Drawing.Point(-4, 58);
            this.labelX194.Name = "labelX194";
            this.labelX194.Size = new System.Drawing.Size(75, 22);
            this.labelX194.TabIndex = 133;
            this.labelX194.Text = "最大对比度:";
            this.labelX194.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // iIn_MinSize
            // 
            this.iIn_MinSize.AllowEmptyState = false;
            this.iIn_MinSize.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.iIn_MinSize.BackgroundStyle.Class = "DateTimeInputBackground";
            this.iIn_MinSize.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iIn_MinSize.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iIn_MinSize.DisplayFormat = "0";
            this.iIn_MinSize.ForeColor = System.Drawing.Color.Black;
            this.iIn_MinSize.Location = new System.Drawing.Point(71, 115);
            this.iIn_MinSize.MaxValue = 255;
            this.iIn_MinSize.MinValue = 1;
            this.iIn_MinSize.Name = "iIn_MinSize";
            this.iIn_MinSize.ShowUpDown = true;
            this.iIn_MinSize.Size = new System.Drawing.Size(61, 25);
            this.iIn_MinSize.TabIndex = 136;
            this.iIn_MinSize.Value = 10;
            // 
            // iIn_Contrast_High
            // 
            this.iIn_Contrast_High.AllowEmptyState = false;
            this.iIn_Contrast_High.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.iIn_Contrast_High.BackgroundStyle.Class = "DateTimeInputBackground";
            this.iIn_Contrast_High.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iIn_Contrast_High.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iIn_Contrast_High.ForeColor = System.Drawing.Color.Black;
            this.iIn_Contrast_High.Location = new System.Drawing.Point(71, 59);
            this.iIn_Contrast_High.MaxValue = 255;
            this.iIn_Contrast_High.MinValue = 1;
            this.iIn_Contrast_High.Name = "iIn_Contrast_High";
            this.iIn_Contrast_High.ShowUpDown = true;
            this.iIn_Contrast_High.Size = new System.Drawing.Size(57, 25);
            this.iIn_Contrast_High.TabIndex = 136;
            this.iIn_Contrast_High.Value = 30;
            // 
            // iIn_Contrast_Low
            // 
            this.iIn_Contrast_Low.AllowEmptyState = false;
            this.iIn_Contrast_Low.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.iIn_Contrast_Low.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iIn_Contrast_Low.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iIn_Contrast_Low.ForeColor = System.Drawing.Color.Black;
            this.iIn_Contrast_Low.Location = new System.Drawing.Point(71, 87);
            this.iIn_Contrast_Low.MaxValue = 255;
            this.iIn_Contrast_Low.MinValue = 1;
            this.iIn_Contrast_Low.Name = "iIn_Contrast_Low";
            this.iIn_Contrast_Low.ShowUpDown = true;
            this.iIn_Contrast_Low.Size = new System.Drawing.Size(61, 25);
            this.iIn_Contrast_Low.TabIndex = 136;
            this.iIn_Contrast_Low.Value = 10;
            // 
            // labelX196
            // 
            this.labelX196.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX196.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX196.ForeColor = System.Drawing.Color.Black;
            this.labelX196.Location = new System.Drawing.Point(-4, 86);
            this.labelX196.Name = "labelX196";
            this.labelX196.Size = new System.Drawing.Size(75, 23);
            this.labelX196.TabIndex = 135;
            this.labelX196.Text = "最小对比度:";
            this.labelX196.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // btn_Pick_FindModel
            // 
            this.btn_Pick_FindModel.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_Pick_FindModel.BackColor = System.Drawing.SystemColors.Control;
            this.btn_Pick_FindModel.Checked = true;
            this.btn_Pick_FindModel.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
            this.btn_Pick_FindModel.FocusCuesEnabled = false;
            this.btn_Pick_FindModel.Location = new System.Drawing.Point(275, 394);
            this.btn_Pick_FindModel.Name = "btn_Pick_FindModel";
            this.btn_Pick_FindModel.Shape = new DevComponents.DotNetBar.RoundRectangleShapeDescriptor(6);
            this.btn_Pick_FindModel.Size = new System.Drawing.Size(93, 62);
            this.btn_Pick_FindModel.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_Pick_FindModel.SubItemsExpandWidth = 0;
            this.btn_Pick_FindModel.Symbol = "";
            this.btn_Pick_FindModel.SymbolSize = 16F;
            this.btn_Pick_FindModel.TabIndex = 131;
            this.btn_Pick_FindModel.Text = "测 试";
            this.btn_Pick_FindModel.TextAlignment = DevComponents.DotNetBar.eButtonTextAlignment.Left;
            this.btn_Pick_FindModel.Tooltip = "测试模板";
            this.btn_Pick_FindModel.Click += new System.EventHandler(this.btn_Pick_FindModel_Click);
            // 
            // tab_ModeLocation
            // 
            this.tab_ModeLocation.AttachedControl = this.tabPanel_ShapeModel;
            this.tab_ModeLocation.GlobalItem = false;
            this.tab_ModeLocation.Name = "tab_ModeLocation";
            this.tab_ModeLocation.Text = "模\r\n板\r\n定\r\n位\r\n";
            this.tab_ModeLocation.TextAlignment = DevComponents.DotNetBar.eItemAlignment.Center;
            // 
            // comboItem13
            // 
            this.comboItem13.Text = "第一个点";
            // 
            // comboItem14
            // 
            this.comboItem14.Text = "最后一个点";
            // 
            // comboItem16
            // 
            this.comboItem16.Text = "由亮到暗";
            // 
            // comboItem17
            // 
            this.comboItem17.Text = "由暗到亮";
            // 
            // comboItem18
            // 
            this.comboItem18.Text = "不分方向";
            // 
            // groupBoxVision
            // 
            this.groupBoxVision.BackColor = System.Drawing.Color.White;
            this.groupBoxVision.Controls.Add(this.superTabControl1);
            this.groupBoxVision.Enabled = false;
            this.groupBoxVision.ForeColor = System.Drawing.Color.Black;
            this.groupBoxVision.Location = new System.Drawing.Point(759, 48);
            this.groupBoxVision.Margin = new System.Windows.Forms.Padding(2);
            this.groupBoxVision.Name = "groupBoxVision";
            this.groupBoxVision.Padding = new System.Windows.Forms.Padding(2);
            this.groupBoxVision.Size = new System.Drawing.Size(567, 551);
            this.groupBoxVision.TabIndex = 91;
            this.groupBoxVision.TabStop = false;
            // 
            // btn_SaveAll
            // 
            this.btn_SaveAll.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_SaveAll.BackColor = System.Drawing.Color.Transparent;
            this.btn_SaveAll.ColorTable = DevComponents.DotNetBar.eButtonColor.BlueOrb;
            this.btn_SaveAll.Location = new System.Drawing.Point(915, 602);
            this.btn_SaveAll.Name = "btn_SaveAll";
            this.btn_SaveAll.Size = new System.Drawing.Size(129, 46);
            this.btn_SaveAll.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_SaveAll.TabIndex = 92;
            this.btn_SaveAll.Text = "保存";
            this.btn_SaveAll.Click += new System.EventHandler(this.btn_SaveAll_Click);
            // 
            // btn_ImageTestAll
            // 
            this.btn_ImageTestAll.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_ImageTestAll.BackColor = System.Drawing.Color.PeachPuff;
            this.btn_ImageTestAll.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.btn_ImageTestAll.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_ImageTestAll.Location = new System.Drawing.Point(776, 602);
            this.btn_ImageTestAll.Name = "btn_ImageTestAll";
            this.btn_ImageTestAll.Size = new System.Drawing.Size(129, 41);
            this.btn_ImageTestAll.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_ImageTestAll.Symbol = "";
            this.btn_ImageTestAll.TabIndex = 93;
            this.btn_ImageTestAll.Text = "总体测试";
            this.btn_ImageTestAll.Click += new System.EventHandler(this.btn_ImageTestAll_Click);
            // 
            // btn_OpenAllImage
            // 
            this.btn_OpenAllImage.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_OpenAllImage.ColorTable = DevComponents.DotNetBar.eButtonColor.Orange;
            this.btn_OpenAllImage.FocusCuesEnabled = false;
            this.btn_OpenAllImage.HotTrackingStyle = DevComponents.DotNetBar.eHotTrackingStyle.Color;
            this.btn_OpenAllImage.Location = new System.Drawing.Point(495, 19);
            this.btn_OpenAllImage.Name = "btn_OpenAllImage";
            this.btn_OpenAllImage.Size = new System.Drawing.Size(125, 32);
            this.btn_OpenAllImage.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_OpenAllImage.Symbol = "";
            this.btn_OpenAllImage.SymbolColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btn_OpenAllImage.TabIndex = 83;
            this.btn_OpenAllImage.Text = "批量加载";
            this.btn_OpenAllImage.Tooltip = "批量加载";
            this.btn_OpenAllImage.Click += new System.EventHandler(this.btn_OpenAllImage_Click);
            // 
            // Bt_AutoTest
            // 
            this.Bt_AutoTest.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.Bt_AutoTest.BackColor = System.Drawing.Color.PeachPuff;
            this.Bt_AutoTest.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            this.Bt_AutoTest.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Bt_AutoTest.Location = new System.Drawing.Point(631, 19);
            this.Bt_AutoTest.Name = "Bt_AutoTest";
            this.Bt_AutoTest.Size = new System.Drawing.Size(123, 32);
            this.Bt_AutoTest.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.Bt_AutoTest.Symbol = "";
            this.Bt_AutoTest.TabIndex = 93;
            this.Bt_AutoTest.Text = "批量测试";
            this.Bt_AutoTest.Click += new System.EventHandler(this.Bt_AutoTest_Click);
            // 
            // SelectCheckVision
            // 
            this.SelectCheckVision.DisplayMember = "Text";
            this.SelectCheckVision.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.SelectCheckVision.Font = new System.Drawing.Font("微软雅黑", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.SelectCheckVision.ForeColor = System.Drawing.Color.Black;
            this.SelectCheckVision.FormattingEnabled = true;
            this.SelectCheckVision.ItemHeight = 17;
            this.SelectCheckVision.Items.AddRange(new object[] {
            this.左料柄R轴_轴0,
            this.左料柄进退轴_轴1,
            this.左剪切轴_轴2,
            this.左夹爪进退Y轴_轴3,
            this.右料柄R轴_轴4,
            this.右料柄进退轴_轴5,
            this.右剪切轴_轴6,
            this.右夹爪进退Y轴_轴7,
            this.左摆盘Z轴_轴8,
            this.右摆盘Z轴_轴9,
            this.上载板进出轴_轴10,
            this.下载板进出轴_轴11,
            this.料盘取放X轴_轴12,
            this.料盘取放Y轴_轴13,
            this.料盘取放Z轴_轴14,
            this.仓储升降轴_轴15,
            this.左剪切进退轴_轴16,
            this.右剪切进退轴_轴17,
            this.左摆盘X轴_轴18,
            this.右摆盘X轴_轴19,
            this.摆盘Y轴_轴20,
            this.外置接料Z轴_轴21,
            this.摆盘Y调节轴_轴22});
            this.SelectCheckVision.Location = new System.Drawing.Point(925, 16);
            this.SelectCheckVision.Name = "SelectCheckVision";
            this.SelectCheckVision.Size = new System.Drawing.Size(183, 23);
            this.SelectCheckVision.Style = DevComponents.DotNetBar.eDotNetBarStyle.VS2005;
            this.SelectCheckVision.TabIndex = 186;
            this.SelectCheckVision.SelectedIndexChanged += new System.EventHandler(this.SelectCheckVision_SelectedIndexChanged);
            // 
            // 左料柄R轴_轴0
            // 
            this.左料柄R轴_轴0.Text = "左料柄R轴_轴0";
            // 
            // 左料柄进退轴_轴1
            // 
            this.左料柄进退轴_轴1.Text = "左料柄进退轴_轴1";
            // 
            // 左剪切轴_轴2
            // 
            this.左剪切轴_轴2.Text = "左剪切轴_轴2";
            // 
            // 左夹爪进退Y轴_轴3
            // 
            this.左夹爪进退Y轴_轴3.Text = "左夹爪进退Y轴_轴3";
            // 
            // 右料柄R轴_轴4
            // 
            this.右料柄R轴_轴4.Text = "右料柄R轴_轴4";
            // 
            // 右料柄进退轴_轴5
            // 
            this.右料柄进退轴_轴5.Text = "右料柄进退轴_轴5";
            // 
            // 右剪切轴_轴6
            // 
            this.右剪切轴_轴6.Text = "右剪切轴_轴6";
            // 
            // 右夹爪进退Y轴_轴7
            // 
            this.右夹爪进退Y轴_轴7.Text = "右夹爪进退Y轴_轴7";
            // 
            // 左摆盘Z轴_轴8
            // 
            this.左摆盘Z轴_轴8.Text = "左摆盘Z轴_轴8";
            // 
            // 右摆盘Z轴_轴9
            // 
            this.右摆盘Z轴_轴9.Text = "右摆盘Z轴_轴9";
            // 
            // 上载板进出轴_轴10
            // 
            this.上载板进出轴_轴10.Text = "上载板进出轴_轴10";
            // 
            // 下载板进出轴_轴11
            // 
            this.下载板进出轴_轴11.Text = "下载板进出轴_轴11";
            // 
            // 料盘取放X轴_轴12
            // 
            this.料盘取放X轴_轴12.Text = "料盘取放X轴_轴12";
            // 
            // 料盘取放Y轴_轴13
            // 
            this.料盘取放Y轴_轴13.Text = "料盘取放Y轴_轴13";
            // 
            // 料盘取放Z轴_轴14
            // 
            this.料盘取放Z轴_轴14.Text = "料盘取放Z轴_轴14";
            // 
            // 仓储升降轴_轴15
            // 
            this.仓储升降轴_轴15.Text = "仓储升降轴_轴15";
            // 
            // 左剪切进退轴_轴16
            // 
            this.左剪切进退轴_轴16.Text = "左剪切进退轴_轴16";
            // 
            // 右剪切进退轴_轴17
            // 
            this.右剪切进退轴_轴17.Text = "右剪切进退轴_轴17";
            // 
            // 左摆盘X轴_轴18
            // 
            this.左摆盘X轴_轴18.Text = "左摆盘X轴_轴18";
            // 
            // 右摆盘X轴_轴19
            // 
            this.右摆盘X轴_轴19.Text = "右摆盘X轴_轴19";
            // 
            // 摆盘Y轴_轴20
            // 
            this.摆盘Y轴_轴20.Text = "摆盘Y轴_轴20";
            // 
            // 外置接料Z轴_轴21
            // 
            this.外置接料Z轴_轴21.Text = "外置接料Z轴_轴21";
            // 
            // 摆盘Y调节轴_轴22
            // 
            this.摆盘Y调节轴_轴22.Text = "摆盘Y调节轴_轴22";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(822, 24);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(97, 15);
            this.label14.TabIndex = 187;
            this.label14.Text = "检测项目选择";
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // tabItem2
            // 
            this.tabItem2.Name = "tabItem2";
            this.tabItem2.Text = "模板";
            // 
            // tabItem3
            // 
            this.tabItem3.Name = "tabItem3";
            this.tabItem3.Text = "直线检测";
            // 
            // tabItem1
            // 
            this.tabItem1.Name = "tabItem1";
            this.tabItem1.Text = "形态学";
            // 
            // hWindow_Final1
            // 
            this.hWindow_Final1.BackColor = System.Drawing.Color.Transparent;
            this.hWindow_Final1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.hWindow_Final1.brush_region = null;
            this.hWindow_Final1.DrawModel = false;
            this.hWindow_Final1.final_region = null;
            this.hWindow_Final1.Image = null;
            this.hWindow_Final1.Location = new System.Drawing.Point(3, 58);
            this.hWindow_Final1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.hWindow_Final1.Name = "hWindow_Final1";
            this.hWindow_Final1.Size = new System.Drawing.Size(751, 599);
            this.hWindow_Final1.TabIndex = 98;
            this.hWindow_Final1.PaintStateChanged += new System.Action(this.OnPaintStateChanged);
            this.hWindow_Final1.BrushDiameterChanged += new System.Action<int>(this.OnBrushDiameterChanged);
            // 
            // Form_BallCam
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1413, 661);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.SelectCheckVision);
            this.Controls.Add(this.hWindow_Final1);
            this.Controls.Add(this.btn_OpenAllImage);
            this.Controls.Add(this.Bt_AutoTest);
            this.Controls.Add(this.btn_ImageTestAll);
            this.Controls.Add(this.btn_SaveAll);
            this.Controls.Add(this.groupBoxVision);
            this.Controls.Add(this.groupBox1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form_BallCam";
            this.Text = "珠子引导检测相机";
            this.Load += new System.EventHandler(this.Form_TrayCam_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.superTabControl1)).EndInit();
            this.superTabControl1.ResumeLayout(false);
            //===== 2026-12-28 修改：新增「数据检测」页容器/输入框布局恢复 =====
            this.superTabControlPanel5.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.gp_ImageDataCheck.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.din_BaseImageX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_BaseImageY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_BaseImageR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_LimitDX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_LimitDY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_LimitDR)).EndInit();
            this.superTabControlPanel1.ResumeLayout(false);
            this.groupPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.iIn_Gain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_ExpTime)).EndInit();
            this.groupPanel8.ResumeLayout(false);
            this.groupPanel8.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.iin_ImgLight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iin_ImgScale)).EndInit();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.iin_Factor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iin_Mask)).EndInit();
            this.superTabControlPanel4.ResumeLayout(false);
            this.superTabControlPanel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tab_BlobFun1)).EndInit();
            this.tab_BlobFun1.ResumeLayout(false);
            this.tabControlPanel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dwg_Blob)).EndInit();
            this.tab_BlobFun2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dwg_Blob2)).EndInit();
            this.superTabControlPanel3.ResumeLayout(false);
            this.superTabControlPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tabControl4)).EndInit();
            this.tabControl4.ResumeLayout(false);
            this.tabControlPanel2.ResumeLayout(false);
            this.tabControlPanel2.PerformLayout();
            this.groupPanel7.ResumeLayout(false);
            this.groupPanel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.din_分数_寻找Mark)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_半高_寻找Mark)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_阈值_寻找Mark)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_点数_寻找Mark)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_半宽_寻找Mark)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_mark点膨胀_寻找Mark)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_灰度最大值_寻找Mark)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_内缩范围_寻找Mark)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_灰度最小值_寻找Mark)).EndInit();
            this.tabControlPanel3.ResumeLayout(false);
            this.groupPanel17.ResumeLayout(false);
            this.groupPanel17.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.din_分数)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_阈值)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_半宽)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_点数)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_半高)).EndInit();
            this.tabControlPanel1.ResumeLayout(false);
            this.tabControl5.ResumeLayout(false);
            this.tabPage8.ResumeLayout(false);
            this.groupPanel5.ResumeLayout(false);
            this.groupPanel5.PerformLayout();
            this.tabControl3.ResumeLayout(false);
            this.tabPage5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.din_点数_圆形卡尺2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_灰度阈值_圆形卡尺2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_len2_圆形卡尺2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_len1_圆形卡尺2)).EndInit();
            this.tabPage7.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.din_灰度阈值_矩形卡尺2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_len2_矩形卡尺2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_len1_矩形卡尺2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_AngleExtent_2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_AngleStart_2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_MinSize_2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_Contrast_2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_MinContrast_2)).EndInit();
            this.tabPage10.ResumeLayout(false);
            this.groupPanel12.ResumeLayout(false);
            this.groupPanel12.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dIn_NccMiniScore)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_NccAngleExtent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_NccFindNum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_NccAngleStart)).EndInit();
            this.groupPanel6.ResumeLayout(false);
            this.groupPanel6.PerformLayout();
            this.tabControl2.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            this.tabPage6.ResumeLayout(false);
            this.tabPage9.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dIn_MiniScore_2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_FindNum_2)).EndInit();
            this.superTabControlPanel2.ResumeLayout(false);
            this.superTabControlPanel2.PerformLayout();
            this.groupPanel11.ResumeLayout(false);
            this.groupPanel10.ResumeLayout(false);
            this.groupPanel10.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.din_分数_圆定位)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_阈值_圆定位)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_半宽_圆定位)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_点数_圆定位)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_半高_圆定位)).EndInit();
            this.tabPanel_ShapeModel.ResumeLayout(false);
            this.groupPanel3.ResumeLayout(false);
            this.groupPanel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dIn_MiniScore)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_FindNum)).EndInit();
            this.groupPanel1.ResumeLayout(false);
            this.groupPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.db_MaskSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_MinContrast)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.iin_measure_num_圆形卡尺)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_灰度阈值_圆形卡尺)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_len2_圆形卡尺)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_len1_圆形卡尺)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.iin_measure_num_矩形卡尺)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_灰度阈值_矩形卡尺)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_len2_矩形卡尺)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_len1_矩形卡尺)).EndInit();
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dIn_StandCol)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_AngleExtent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dIn_StandRow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.din_AngleStart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_MinSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_Contrast_High)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iIn_Contrast_Low)).EndInit();
            this.groupBoxVision.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevComponents.DotNetBar.LabelX lab_注释;
        private DevComponents.DotNetBar.ButtonX btn_NoneImage;
        private DevComponents.DotNetBar.ButtonX btn_SaveImage;
        private DevComponents.DotNetBar.ButtonX btn_OneShot;
        private DevComponents.DotNetBar.ButtonX btn_ScaleImage;
        private DevComponents.DotNetBar.ButtonX btn_MoveImage;
        private DevComponents.DotNetBar.ButtonX btn_OpenImage;
        private DevComponents.DotNetBar.ButtonX btn_ContinueGrap;
        private System.Windows.Forms.GroupBox groupBox1;
        private DevComponents.DotNetBar.SuperTabItem tab_CamPara;
        private DevComponents.DotNetBar.SuperTabControl superTabControl1;
        private DevComponents.DotNetBar.SuperTabControlPanel tabPanel_ShapeModel;
        private DevComponents.DotNetBar.Controls.GroupPanel groupPanel4;
        private DevComponents.DotNetBar.LabelX labelX7;
        private DevComponents.DotNetBar.LabelX labelX2;
        private DevComponents.Editors.DoubleInput dIn_MiniScore;
        private DevComponents.DotNetBar.ButtonX btn_SearchReg;
        private DevComponents.Editors.IntegerInput iIn_FindNum;
        private DevComponents.DotNetBar.LabelX labelX20;
        private DevComponents.DotNetBar.LabelX labelX19;
        private DevComponents.DotNetBar.Controls.GroupPanel groupPanel1;
        private DevComponents.DotNetBar.ButtonX btn_ROIRectangle_Dec;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private DevComponents.Editors.IntegerInput iin_measure_num_圆形卡尺;
        private DevComponents.DotNetBar.LabelX labelX41;
        private DevComponents.DotNetBar.LabelX labelX21;
        private DevComponents.DotNetBar.LabelX labelX22;
        private DevComponents.DotNetBar.LabelX labelX23;
        private DevComponents.Editors.DoubleInput din_灰度阈值_圆形卡尺;
        private DevComponents.DotNetBar.ButtonX btn_AlgoCircle;
        private DevComponents.Editors.DoubleInput din_len2_圆形卡尺;
        private DevComponents.Editors.DoubleInput din_len1_圆形卡尺;
        private DevComponents.DotNetBar.ButtonX btn_画圆;
        private DevComponents.DotNetBar.ButtonX btn_重新设置模板中心;
        private System.Windows.Forms.TabPage tabPage2;
        private DevComponents.Editors.IntegerInput iin_measure_num_矩形卡尺;
        private DevComponents.DotNetBar.ButtonX btn_AlgoRect;
        private DevComponents.DotNetBar.LabelX labelX24;
        private DevComponents.DotNetBar.LabelX labelX40;
        private DevComponents.DotNetBar.LabelX labelX25;
        private DevComponents.DotNetBar.LabelX labelX26;
        private DevComponents.Editors.DoubleInput din_灰度阈值_矩形卡尺;
        private DevComponents.Editors.DoubleInput din_len2_矩形卡尺;
        private DevComponents.Editors.DoubleInput din_len1_矩形卡尺;
        private DevComponents.DotNetBar.ButtonX btn_画矩形;
        private DevComponents.DotNetBar.ButtonX btn_测矩形重新设置模板中心;
        private DevComponents.DotNetBar.LabelX labelX201;
        private DevComponents.DotNetBar.ButtonX btn_ROIRectangle_Add;
        private DevComponents.DotNetBar.LabelX labelX112;
        private DevComponents.Editors.DoubleInput din_AngleExtent;
        private DevComponents.DotNetBar.ButtonX btn_Pick_CreateModel;
        private DevComponents.DotNetBar.ButtonX btn_ROICircle_Dec;
        private DevComponents.DotNetBar.ButtonX btn_ROICircle_Add;
        private DevComponents.DotNetBar.LabelX labelX203;
        private DevComponents.Editors.DoubleInput din_AngleStart;
        private DevComponents.DotNetBar.LabelX labelX194;
        private DevComponents.Editors.IntegerInput iIn_MinSize;
        private DevComponents.Editors.IntegerInput iIn_Contrast_High;
        private DevComponents.Editors.IntegerInput iIn_Contrast_Low;
        private DevComponents.DotNetBar.LabelX labelX196;
        private DevComponents.DotNetBar.ButtonX btn_Pick_FindModel;
        private DevComponents.Editors.DoubleInput dIn_StandCol;
        private DevComponents.Editors.DoubleInput dIn_StandRow;
        private DevComponents.DotNetBar.SuperTabItem tab_ModeLocation;
        private DevComponents.DotNetBar.SuperTabControlPanel superTabControlPanel1;
        private DevComponents.DotNetBar.Controls.GroupPanel groupPanel2;
        private DevComponents.Editors.IntegerInput iIn_Gain;
        private DevComponents.Editors.IntegerInput iIn_ExpTime;
        private DevComponents.DotNetBar.Controls.Slider sld_ExpTime;
        private DevComponents.DotNetBar.LabelX labelX3;
        private DevComponents.DotNetBar.Controls.Slider sld_Gain;
        private DevComponents.DotNetBar.SuperTabItem superTabItem1;
        private System.Windows.Forms.GroupBox groupBoxVision;
        private DevComponents.DotNetBar.SuperTabControlPanel superTabControlPanel2;
        private DevComponents.DotNetBar.SuperTabItem superTabItem3;
        private DevComponents.DotNetBar.Controls.GroupPanel groupPanel11;
        private DevComponents.DotNetBar.ButtonX btn_绘制圆_圆定位;
        private DevComponents.DotNetBar.Controls.GroupPanel groupPanel10;
        private System.Windows.Forms.CheckBox chx_显示卡尺_圆定位;
        private DevComponents.DotNetBar.LabelX labelX65;
        private DevComponents.Editors.DoubleInput din_分数_圆定位;
        private DevComponents.DotNetBar.LabelX labelX46;
        private DevComponents.DotNetBar.Controls.ComboBoxEx cbx_测试方向_圆定位;
        private DevComponents.Editors.ComboItem comboItem7;
        private DevComponents.Editors.ComboItem comboItem8;
        private DevComponents.Editors.ComboItem comboItem15;
        private DevComponents.Editors.DoubleInput din_阈值_圆定位;
        private DevComponents.DotNetBar.LabelX labelX52;
        private DevComponents.Editors.DoubleInput din_半宽_圆定位;
        private DevComponents.Editors.IntegerInput din_点数_圆定位;
        private DevComponents.DotNetBar.LabelX labelX45;
        private DevComponents.DotNetBar.LabelX labelX43;
        private DevComponents.DotNetBar.LabelX labelX44;
        private DevComponents.Editors.DoubleInput din_半高_圆定位;
        private DevComponents.DotNetBar.ButtonX btn_测试_圆定位;
        private DevComponents.DotNetBar.ButtonX btn_SaveAll;
        private DevComponents.DotNetBar.ButtonX btn_ImageTestAll;
        private DevComponents.DotNetBar.SuperTabControlPanel superTabControlPanel3;
        private DevComponents.DotNetBar.SuperTabItem superTabItem4;
        private DevComponents.DotNetBar.Controls.GroupPanel groupPanel3;
        private System.Windows.Forms.RadioButton rbtn_useAngleCheck;
        private System.Windows.Forms.RadioButton rbtn_UseModelAngle;
        private System.Windows.Forms.RadioButton rbtn_UseRecAngle;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.TabPage tabPage3;
        private DevComponents.DotNetBar.ButtonX buttonX3;
        private DevComponents.DotNetBar.ButtonX buttonX4;
        private DevComponents.DotNetBar.Controls.GroupPanel groupPanel8;
        //===== 2026-12-27 修改：「图像参数」页“图像保存”分组控件字段 =====
        //===== 2026-12-28 修改：gp_SaveImg 分组已并入「数据检测」页，字段注释停用 =====
        //private DevComponents.DotNetBar.Controls.GroupPanel gp_SaveImg;
        private DevComponents.DotNetBar.Controls.CheckBoxX CB_UseSaveOKImage;
        private DevComponents.DotNetBar.Controls.CheckBoxX CB_UseSaveNgImage;
        //===== 2026-12-27 修改：新增效果图保存勾选与图片格式下拉框字段 =====
        private DevComponents.DotNetBar.Controls.CheckBoxX CB_UseSaveEffectImage;
        private DevComponents.DotNetBar.LabelX labelX_ImgFormat;
        private DevComponents.DotNetBar.Controls.ComboBoxEx cbx_ImageFormat;
        private DevComponents.Editors.ComboItem cbi_ImageFormat_bmp;
        private DevComponents.Editors.ComboItem cbi_ImageFormat_jpeg;
        private System.Windows.Forms.CheckBox cbx_UsePreProcess;
        private System.Windows.Forms.Panel panel3;
        private DevComponents.DotNetBar.Controls.Slider sld_Factor;
        private DevComponents.Editors.IntegerInput iin_Factor;
        private DevComponents.Editors.IntegerInput iin_Mask;
        private DevComponents.DotNetBar.Controls.Slider sld_Mask;
        private System.Windows.Forms.Panel panel2;
        private DevComponents.DotNetBar.Controls.Slider sld_ImgLight;
        private DevComponents.Editors.IntegerInput iin_ImgLight;
        private DevComponents.Editors.IntegerInput iin_ImgScale;
        private DevComponents.DotNetBar.Controls.Slider sld_ImgScale;
        private ChoiceTech.Halcon.Control.HWindow_Final hWindow_Final1;
        private DevComponents.DotNetBar.ButtonX btn_MaskAdd;
        private DevComponents.DotNetBar.ButtonX btn_MaskDec;
        //===== 2026-12-20 修改：P1-7 新增“撤销”“清空”按钮（面板空位只够两个；完成=再点当前工具/右键，重做=Ctrl+Y，取消=Esc）=====
        private DevComponents.DotNetBar.ButtonX btn_MaskUndo;
        private DevComponents.DotNetBar.ButtonX btn_MaskClear;
        private DevComponents.Editors.DoubleInput db_MaskSize;
        private DevComponents.DotNetBar.LabelX lab8;
        private DevComponents.DotNetBar.Controls.ComboBoxEx cbx_极性选择;
        private DevComponents.Editors.ComboItem comboItem10;
        private DevComponents.Editors.ComboItem comboItem11;
        private DevComponents.Editors.ComboItem comboItem12;
        private DevComponents.DotNetBar.LabelX labelX56;
        private DevComponents.Editors.IntegerInput iIn_MinContrast;
        private DevComponents.DotNetBar.LabelX labelX8;
        private DevComponents.DotNetBar.Controls.ComboBoxEx cbx_选择点_圆定位;
        private DevComponents.Editors.ComboItem comboItem4;
        private DevComponents.Editors.ComboItem comboItem5;
        private DevComponents.DotNetBar.LabelX labelX50;
        private DevComponents.DotNetBar.SuperTabControlPanel superTabControlPanel4;
        private DevComponents.DotNetBar.SuperTabItem superTabItem5;
        private DevComponents.DotNetBar.ButtonX btn_OpenAllImage;
        private DevComponents.DotNetBar.ButtonX Bt_AutoTest;
        private DevComponents.DotNetBar.Controls.ComboBoxEx SelectCheckVision;
        private DevComponents.Editors.ComboItem 左料柄R轴_轴0;
        private DevComponents.Editors.ComboItem 左料柄进退轴_轴1;
        private DevComponents.Editors.ComboItem 左剪切轴_轴2;
        private DevComponents.Editors.ComboItem 左夹爪进退Y轴_轴3;
        private DevComponents.Editors.ComboItem 右料柄R轴_轴4;
        private DevComponents.Editors.ComboItem 右料柄进退轴_轴5;
        private DevComponents.Editors.ComboItem 右剪切轴_轴6;
        private DevComponents.Editors.ComboItem 右夹爪进退Y轴_轴7;
        private DevComponents.Editors.ComboItem 左摆盘Z轴_轴8;
        private DevComponents.Editors.ComboItem 右摆盘Z轴_轴9;
        private DevComponents.Editors.ComboItem 上载板进出轴_轴10;
        private DevComponents.Editors.ComboItem 下载板进出轴_轴11;
        private DevComponents.Editors.ComboItem 料盘取放X轴_轴12;
        private DevComponents.Editors.ComboItem 料盘取放Y轴_轴13;
        private DevComponents.Editors.ComboItem 料盘取放Z轴_轴14;
        private DevComponents.Editors.ComboItem 仓储升降轴_轴15;
        private DevComponents.Editors.ComboItem 左剪切进退轴_轴16;
        private DevComponents.Editors.ComboItem 右剪切进退轴_轴17;
        private DevComponents.Editors.ComboItem 左摆盘X轴_轴18;
        private DevComponents.Editors.ComboItem 右摆盘X轴_轴19;
        private DevComponents.Editors.ComboItem 摆盘Y轴_轴20;
        private DevComponents.Editors.ComboItem 外置接料Z轴_轴21;
        private DevComponents.Editors.ComboItem 摆盘Y调节轴_轴22;
        private System.Windows.Forms.Label label14;
        private DevComponents.DotNetBar.TabControl tabControl4;
        private DevComponents.DotNetBar.TabControlPanel tabControlPanel1;
        private System.Windows.Forms.TabControl tabControl5;
        private System.Windows.Forms.TabPage tabPage8;
        private DevComponents.DotNetBar.Controls.GroupPanel groupPanel5;
        private System.Windows.Forms.TabControl tabControl3;
        private System.Windows.Forms.TabPage tabPage5;
        private DevComponents.Editors.IntegerInput din_点数_圆形卡尺2;
        private DevComponents.DotNetBar.ButtonX btn_AlgoCircle2;
        private DevComponents.DotNetBar.LabelX labelX51;
        private DevComponents.DotNetBar.LabelX labelX27;
        private DevComponents.DotNetBar.LabelX labelX28;
        private DevComponents.DotNetBar.LabelX labelX29;
        private DevComponents.Editors.DoubleInput din_灰度阈值_圆形卡尺2;
        private DevComponents.Editors.DoubleInput din_len2_圆形卡尺2;
        private DevComponents.Editors.DoubleInput din_len1_圆形卡尺2;
        private DevComponents.DotNetBar.ButtonX btn_画圆2;
        private DevComponents.DotNetBar.ButtonX btn_测圆形重新设置模板中心2;
        private System.Windows.Forms.TabPage tabPage7;
        private DevComponents.DotNetBar.ButtonX btn_AlgoRec2;
        private DevComponents.DotNetBar.LabelX labelX30;
        private DevComponents.DotNetBar.LabelX labelX31;
        private DevComponents.DotNetBar.LabelX labelX32;
        private DevComponents.Editors.DoubleInput din_灰度阈值_矩形卡尺2;
        private DevComponents.Editors.DoubleInput din_len2_矩形卡尺2;
        private DevComponents.Editors.DoubleInput din_len1_矩形卡尺2;
        private DevComponents.DotNetBar.ButtonX btn_画矩形2;
        private DevComponents.DotNetBar.ButtonX btn_测矩形重新设置模板中心2;
        private DevComponents.DotNetBar.LabelX labelX11;
        private DevComponents.DotNetBar.ButtonX btn_ModelROIRectangle_2;
        private DevComponents.DotNetBar.LabelX labelX12;
        private DevComponents.Editors.DoubleInput din_AngleExtent_2;
        private DevComponents.DotNetBar.ButtonX btn_CreateModel_2;
        private DevComponents.DotNetBar.LabelX labelX13;
        private DevComponents.Editors.DoubleInput din_AngleStart_2;
        private DevComponents.DotNetBar.LabelX labelX14;
        private DevComponents.Editors.IntegerInput iIn_MinSize_2;
        private DevComponents.Editors.IntegerInput iIn_Contrast_2;
        private DevComponents.Editors.IntegerInput iIn_MinContrast_2;
        private DevComponents.DotNetBar.LabelX labelX15;
        private System.Windows.Forms.TabPage tabPage10;
        private DevComponents.DotNetBar.Controls.GroupPanel groupPanel12;
        private DevComponents.DotNetBar.LabelX labelX5;
        private DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.DotNetBar.LabelX labelX6;
        private DevComponents.DotNetBar.ButtonX btn_NccROIRectangle_Add;
        private DevComponents.Editors.DoubleInput dIn_NccMiniScore;
        private DevComponents.Editors.DoubleInput din_NccAngleExtent;
        private DevComponents.DotNetBar.ButtonX btn_CreateNccModel;
        private DevComponents.DotNetBar.ButtonX buttonX17;
        private DevComponents.Editors.IntegerInput iIn_NccFindNum;
        private DevComponents.DotNetBar.LabelX labelX10;
        private DevComponents.Editors.DoubleInput din_NccAngleStart;
        private DevComponents.DotNetBar.ButtonX btn_FindModel_2;
        private DevComponents.DotNetBar.Controls.GroupPanel groupPanel6;
        private System.Windows.Forms.RadioButton rbtn_角度工具2搜索区域方式3;
        private System.Windows.Forms.RadioButton rbtn_角度工具2搜索区域方式2;
        private System.Windows.Forms.RadioButton rbtn_角度工具2搜索区域方式1;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.TabPage tabPage4;
        private DevComponents.DotNetBar.ButtonX btn_SearchReg_2;
        private System.Windows.Forms.TabPage tabPage6;
        private DevComponents.DotNetBar.ButtonX btn_Rec1;
        private DevComponents.DotNetBar.ButtonX btn_Rec4;
        private DevComponents.DotNetBar.ButtonX btn_Rec3;
        private DevComponents.DotNetBar.ButtonX btn_Rec2;
        private System.Windows.Forms.TabPage tabPage9;
        private DevComponents.DotNetBar.ButtonX btn_shm2_SmallCircle;
        private DevComponents.DotNetBar.ButtonX btn_shm2_BigCircle;
        private DevComponents.DotNetBar.LabelX labelX16;
        private DevComponents.DotNetBar.LabelX labelX17;
        private DevComponents.Editors.DoubleInput dIn_MiniScore_2;
        private DevComponents.Editors.IntegerInput iIn_FindNum_2;
        private DevComponents.DotNetBar.TabItem tabItem_模板;
        private DevComponents.DotNetBar.TabControlPanel tabControlPanel2;
        private DevComponents.DotNetBar.ButtonX btn_测试形态学_Mark;
        private DevComponents.DotNetBar.Controls.GroupPanel groupPanel7;
        private DevComponents.DotNetBar.LabelX labelX53;
        private DevComponents.DotNetBar.LabelX labelX35;
        private DevComponents.DotNetBar.LabelX labelX36;
        private DevComponents.DotNetBar.LabelX labelX47;
        private DevComponents.DotNetBar.LabelX labelX39;
        private DevComponents.DotNetBar.LabelX labelX38;
        private DevComponents.DotNetBar.LabelX labelX37;
        private DevComponents.DotNetBar.Controls.ComboBoxEx cbx_选择点_寻找Mark;
        private DevComponents.Editors.ComboItem comboItem6;
        private DevComponents.Editors.ComboItem comboItem9;
        private DevComponents.DotNetBar.ButtonX btn_测圆_Mark;
        private DevComponents.DotNetBar.LabelX labelX34;
        private DevComponents.DotNetBar.ButtonX btn_画圆_寻找Mark;
        private DevComponents.Editors.DoubleInput din_分数_寻找Mark;
        private DevComponents.Editors.DoubleInput din_半高_寻找Mark;
        private DevComponents.DotNetBar.Controls.ComboBoxEx cbx_测试方向_寻找Mark;
        private DevComponents.Editors.ComboItem comboItem1;
        private DevComponents.Editors.ComboItem comboItem2;
        private DevComponents.Editors.ComboItem comboItem3;
        private DevComponents.Editors.DoubleInput din_阈值_寻找Mark;
        private DevComponents.Editors.IntegerInput din_点数_寻找Mark;
        private DevComponents.Editors.DoubleInput din_半宽_寻找Mark;
        private DevComponents.DotNetBar.Controls.Line line1;
        private DevComponents.DotNetBar.LabelX labelX49;
        private DevComponents.DotNetBar.LabelX labelX48;
        private DevComponents.DotNetBar.LabelX labelX9;
        private DevComponents.Editors.DoubleInput din_mark点膨胀_寻找Mark;
        private DevComponents.Editors.DoubleInput din_灰度最大值_寻找Mark;
        private DevComponents.Editors.DoubleInput din_内缩范围_寻找Mark;
        private DevComponents.Editors.DoubleInput din_灰度最小值_寻找Mark;
        private DevComponents.DotNetBar.TabItem tabItem_形态学;
        private DevComponents.Editors.ComboItem comboItem13;
        private DevComponents.Editors.ComboItem comboItem14;
        private DevComponents.Editors.ComboItem comboItem16;
        private DevComponents.Editors.ComboItem comboItem17;
        private DevComponents.Editors.ComboItem comboItem18;
        private System.Windows.Forms.RadioButton rbtn_形态学_Mark;
        private System.Windows.Forms.RadioButton rbtn_NCC_Mark;
        private System.Windows.Forms.RadioButton rbtn_模板_Mark;
        private System.Windows.Forms.RadioButton rbtn_UseMark;
        private System.Windows.Forms.RadioButton rbtn_Line_Mark;
        private DevComponents.DotNetBar.TabControlPanel tabControlPanel3;
        private DevComponents.DotNetBar.TabItem tabItem_直线检测;
        private DevComponents.DotNetBar.Controls.GroupPanel groupPanel17;
        private DevComponents.DotNetBar.ButtonX btn_DrawLine;
        private DevComponents.DotNetBar.Controls.ComboBoxEx cbx_选择点;
        private DevComponents.Editors.ComboItem comboItem19;
        private DevComponents.Editors.ComboItem comboItem20;
        private DevComponents.DotNetBar.LabelX labelX61;
        private System.Windows.Forms.CheckBox checkBox3;
        private DevComponents.DotNetBar.LabelX labelX62;
        private DevComponents.DotNetBar.ButtonX Bt_LineTest;
        private DevComponents.Editors.DoubleInput din_分数;
        private DevComponents.DotNetBar.LabelX labelX63;
        private DevComponents.DotNetBar.Controls.ComboBoxEx cbx_测试方向;
        private DevComponents.Editors.ComboItem comboItem21;
        private DevComponents.Editors.ComboItem comboItem22;
        private DevComponents.Editors.ComboItem comboItem23;
        private DevComponents.Editors.DoubleInput din_阈值;
        private DevComponents.DotNetBar.LabelX labelX64;
        private DevComponents.Editors.DoubleInput din_半宽;
        private DevComponents.Editors.IntegerInput din_点数;
        private DevComponents.DotNetBar.LabelX labelX66;
        private DevComponents.DotNetBar.LabelX labelX67;
        private DevComponents.DotNetBar.LabelX labelX68;
        private DevComponents.Editors.DoubleInput din_半高;
        private System.Windows.Forms.Timer timer1;
        private DevComponents.DotNetBar.ButtonX BlobDdataSave;
        private DevComponents.DotNetBar.ButtonX Bt_BlobTest;
        private DevComponents.DotNetBar.ButtonX Bt_BlobSearchRoi;
        private DevComponents.DotNetBar.Controls.DataGridViewX dwg_Blob;
        private DevComponents.DotNetBar.Controls.ComboBoxEx SelectBlobToo;
        private DevComponents.Editors.ComboItem comboItem24;
        private DevComponents.Editors.ComboItem comboItem25;
        private DevComponents.Editors.ComboItem comboItem26;
        private DevComponents.Editors.ComboItem comboItem27;
        private DevComponents.Editors.ComboItem comboItem28;
        private DevComponents.Editors.ComboItem comboItem29;
        private DevComponents.Editors.ComboItem comboItem30;
        private DevComponents.Editors.ComboItem comboItem31;
        private DevComponents.Editors.ComboItem comboItem32;
        private DevComponents.Editors.ComboItem comboItem33;
        private DevComponents.Editors.ComboItem comboItem34;
        private DevComponents.Editors.ComboItem comboItem35;
        private DevComponents.Editors.ComboItem comboItem36;
        private DevComponents.Editors.ComboItem comboItem37;
        private DevComponents.Editors.ComboItem comboItem38;
        private DevComponents.Editors.ComboItem comboItem39;
        private DevComponents.Editors.ComboItem comboItem40;
        private DevComponents.Editors.ComboItem comboItem41;
        private DevComponents.Editors.ComboItem comboItem42;
        private DevComponents.Editors.ComboItem comboItem43;
        private DevComponents.Editors.ComboItem comboItem44;
        private DevComponents.Editors.ComboItem comboItem45;
        private DevComponents.Editors.ComboItem comboItem46;
        private System.Windows.Forms.Label label2;
        private DevComponents.DotNetBar.Controls.CheckBoxX Cb_UseShapeModel;
        private DevComponents.DotNetBar.TabControl tab_BlobFun1;
        private DevComponents.DotNetBar.TabControlPanel tabControlPanel6;
        private DevComponents.DotNetBar.TabItem tabItem6;
        private DevComponents.DotNetBar.TabControlPanel tab_BlobFun2;
        private DevComponents.DotNetBar.TabItem tab_Fun2;
        private DevComponents.DotNetBar.TabControlPanel tabControlPanel4;
        private DevComponents.DotNetBar.TabItem tab_Fun1;
        private DevComponents.DotNetBar.TabItem tabItem2;
        private DevComponents.DotNetBar.TabItem tabItem3;
        private DevComponents.DotNetBar.TabItem tabItem1;
        private DevComponents.DotNetBar.ButtonX bt_BlobFun2Save;
        private DevComponents.DotNetBar.ButtonX bt_BlobFun2Test;
        private System.Windows.Forms.RadioButton Rb_BlobFun1;
        private System.Windows.Forms.RadioButton Rb_BlobFun2;
        private DevComponents.DotNetBar.Controls.DataGridViewX dwg_Blob2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.Panel panel1;
        private DevComponents.DotNetBar.Controls.Slider SliAdd;
        private DevComponents.DotNetBar.Controls.Slider SliMult;
        private System.Windows.Forms.DataGridViewTextBoxColumn 序号;
        private System.Windows.Forms.DataGridViewTextBoxColumn 参数名;
        private System.Windows.Forms.DataGridViewTextBoxColumn 参数值;
        //===== 2026-12-28 修改：新增「数据检测」页（panel4/gp_ImageDataCheck）控件字段（与 Form_PosCam 同名同类型）=====
        private DevComponents.DotNetBar.SuperTabControlPanel superTabControlPanel5;
        private System.Windows.Forms.Panel panel4;
        private DevComponents.DotNetBar.Controls.GroupPanel gp_ImageDataCheck;
        private DevComponents.DotNetBar.Controls.CheckBoxX CB_UseImageDataCheck;
        private DevComponents.DotNetBar.LabelX labelX_BaseTitle;
        private DevComponents.DotNetBar.LabelX labelX_BaseImageX;
        private DevComponents.Editors.DoubleInput din_BaseImageX;
        private DevComponents.DotNetBar.LabelX labelX_BaseImageY;
        private DevComponents.Editors.DoubleInput din_BaseImageY;
        private DevComponents.DotNetBar.LabelX labelX_BaseImageR;
        private DevComponents.Editors.DoubleInput din_BaseImageR;
        private DevComponents.DotNetBar.ButtonX btn_SetBaseFromTest;
        private DevComponents.DotNetBar.LabelX labelX_LimitTitle;
        private DevComponents.DotNetBar.LabelX labelX_LimitDX;
        private DevComponents.Editors.DoubleInput din_LimitDX;
        private DevComponents.DotNetBar.LabelX labelX_LimitDY;
        private DevComponents.Editors.DoubleInput din_LimitDY;
        private DevComponents.DotNetBar.LabelX labelX_LimitDR;
        private DevComponents.Editors.DoubleInput din_LimitDR;
        private DevComponents.DotNetBar.SuperTabItem superTabItem2;
    }
}