
namespace AttachMachine
{
    partial class Form_SystemPara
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbx_启用测高 = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.cbx_A3涂脂视觉引导 = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.cbx_启用扫码枪功能 = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.cbx_启用报警日志保存 = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.cbx_启用数据记录 = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.cbx_UseManualFeed = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.cbx_空运行 = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.cbx_启用NG图像保存 = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.cbx_启用OK图像保存 = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.cbx_屏蔽下相机检测结果 = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.cbx_屏蔽上相机检测结果 = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.cbx_屏蔽蜂鸣器 = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.cbx_屏蔽安全门 = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.cbx_屏蔽吸嘴真空检测 = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.dgv_SystemPara = new DevComponents.DotNetBar.Controls.DataGridViewX();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewDoubleInputColumn1 = new DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn();
            this.btn_SavePara = new DevComponents.DotNetBar.ButtonX();
            this.labelX1 = new DevComponents.DotNetBar.LabelX();
            this.txt_NG图像保存Path = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.btn_选择NG图像保存路径 = new DevComponents.DotNetBar.ButtonX();
            this.labelX3 = new DevComponents.DotNetBar.LabelX();
            this.iin_数据保存时间 = new DevComponents.Editors.IntegerInput();
            this.labelX4 = new DevComponents.DotNetBar.LabelX();
            this.labelX5 = new DevComponents.DotNetBar.LabelX();
            this.txt_生产日志保存Path = new DevComponents.DotNetBar.Controls.TextBoxX();
            this.btn_生产日志保存路径 = new DevComponents.DotNetBar.ButtonX();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.iin_晚班开始时间 = new DevComponents.Editors.IntegerInput();
            this.iin_早班开始时间 = new DevComponents.Editors.IntegerInput();
            this.labelX6 = new DevComponents.DotNetBar.LabelX();
            this.labelX8 = new DevComponents.DotNetBar.LabelX();
            this.labelX7 = new DevComponents.DotNetBar.LabelX();
            this.labelX2 = new DevComponents.DotNetBar.LabelX();
            this.labelX10 = new DevComponents.DotNetBar.LabelX();
            this.labelX11 = new DevComponents.DotNetBar.LabelX();
            this.iin_图片保存时间 = new DevComponents.Editors.IntegerInput();
            this.cbx_启用下方二次拍照 = new DevComponents.DotNetBar.Controls.CheckBoxX();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_SystemPara)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iin_数据保存时间)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iin_晚班开始时间)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iin_早班开始时间)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.iin_图片保存时间)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.White;
            this.groupBox1.Controls.Add(this.cbx_启用测高);
            this.groupBox1.Controls.Add(this.cbx_A3涂脂视觉引导);
            this.groupBox1.Controls.Add(this.cbx_启用下方二次拍照);
            this.groupBox1.Controls.Add(this.cbx_启用扫码枪功能);
            this.groupBox1.Controls.Add(this.cbx_启用报警日志保存);
            this.groupBox1.Controls.Add(this.cbx_启用数据记录);
            this.groupBox1.Controls.Add(this.cbx_UseManualFeed);
            this.groupBox1.Controls.Add(this.cbx_空运行);
            this.groupBox1.ForeColor = System.Drawing.Color.Black;
            this.groupBox1.Location = new System.Drawing.Point(459, 8);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(580, 320);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "功能启用";
            // 
            // cbx_启用测高
            // 
            this.cbx_启用测高.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.cbx_启用测高.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.cbx_启用测高.ForeColor = System.Drawing.Color.Black;
            this.cbx_启用测高.Location = new System.Drawing.Point(10, 222);
            this.cbx_启用测高.Name = "cbx_启用测高";
            this.cbx_启用测高.Size = new System.Drawing.Size(145, 19);
            this.cbx_启用测高.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_启用测高.TabIndex = 0;
            this.cbx_启用测高.Text = "启用测高";
            this.cbx_启用测高.CheckedChanged += new System.EventHandler(this.cbx_启用测高_CheckedChanged);
            // 
            // cbx_A3涂脂视觉引导
            // 
            this.cbx_A3涂脂视觉引导.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.cbx_A3涂脂视觉引导.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.cbx_A3涂脂视觉引导.ForeColor = System.Drawing.Color.Black;
            this.cbx_A3涂脂视觉引导.Location = new System.Drawing.Point(10, 187);
            this.cbx_A3涂脂视觉引导.Name = "cbx_A3涂脂视觉引导";
            this.cbx_A3涂脂视觉引导.Size = new System.Drawing.Size(145, 19);
            this.cbx_A3涂脂视觉引导.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_A3涂脂视觉引导.TabIndex = 0;
            this.cbx_A3涂脂视觉引导.Text = "启用A3涂脂视觉引导";
            this.cbx_A3涂脂视觉引导.CheckedChanged += new System.EventHandler(this.cbx_A3涂脂视觉引导_CheckedChanged);
            // 
            // cbx_启用扫码枪功能
            // 
            this.cbx_启用扫码枪功能.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.cbx_启用扫码枪功能.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.cbx_启用扫码枪功能.ForeColor = System.Drawing.Color.Black;
            this.cbx_启用扫码枪功能.Location = new System.Drawing.Point(10, 151);
            this.cbx_启用扫码枪功能.Name = "cbx_启用扫码枪功能";
            this.cbx_启用扫码枪功能.Size = new System.Drawing.Size(145, 19);
            this.cbx_启用扫码枪功能.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_启用扫码枪功能.TabIndex = 0;
            this.cbx_启用扫码枪功能.Text = "启用扫码功能";
            this.cbx_启用扫码枪功能.CheckedChanged += new System.EventHandler(this.cbx_启用扫码枪功能_CheckedChanged);
            // 
            // cbx_启用报警日志保存
            // 
            this.cbx_启用报警日志保存.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.cbx_启用报警日志保存.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.cbx_启用报警日志保存.ForeColor = System.Drawing.Color.Black;
            this.cbx_启用报警日志保存.Location = new System.Drawing.Point(13, 28);
            this.cbx_启用报警日志保存.Name = "cbx_启用报警日志保存";
            this.cbx_启用报警日志保存.Size = new System.Drawing.Size(145, 19);
            this.cbx_启用报警日志保存.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_启用报警日志保存.TabIndex = 0;
            this.cbx_启用报警日志保存.Text = "启用报警日志保存";
            this.cbx_启用报警日志保存.CheckedChanged += new System.EventHandler(this.cbx_启用报警日志保存_CheckedChanged);
            // 
            // cbx_启用数据记录
            // 
            this.cbx_启用数据记录.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.cbx_启用数据记录.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.cbx_启用数据记录.ForeColor = System.Drawing.Color.Black;
            this.cbx_启用数据记录.Location = new System.Drawing.Point(13, 53);
            this.cbx_启用数据记录.Name = "cbx_启用数据记录";
            this.cbx_启用数据记录.Size = new System.Drawing.Size(145, 19);
            this.cbx_启用数据记录.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_启用数据记录.TabIndex = 0;
            this.cbx_启用数据记录.Text = "启用数据记录";
            this.cbx_启用数据记录.CheckedChanged += new System.EventHandler(this.cbx_启用数据记录_CheckedChanged);
            // 
            // cbx_UseManualFeed
            // 
            this.cbx_UseManualFeed.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.cbx_UseManualFeed.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.cbx_UseManualFeed.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbx_UseManualFeed.ForeColor = System.Drawing.Color.Black;
            this.cbx_UseManualFeed.Location = new System.Drawing.Point(340, 65);
            this.cbx_UseManualFeed.Name = "cbx_UseManualFeed";
            this.cbx_UseManualFeed.Size = new System.Drawing.Size(233, 32);
            this.cbx_UseManualFeed.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_UseManualFeed.TabIndex = 0;
            this.cbx_UseManualFeed.Text = "启用单个物料上料";
            this.cbx_UseManualFeed.CheckedChanged += new System.EventHandler(this.cbx_UseManualFeed_CheckedChanged);
            // 
            // cbx_空运行
            // 
            this.cbx_空运行.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.cbx_空运行.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.cbx_空运行.Font = new System.Drawing.Font("宋体", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbx_空运行.ForeColor = System.Drawing.Color.Black;
            this.cbx_空运行.Location = new System.Drawing.Point(340, 20);
            this.cbx_空运行.Name = "cbx_空运行";
            this.cbx_空运行.Size = new System.Drawing.Size(142, 32);
            this.cbx_空运行.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_空运行.TabIndex = 0;
            this.cbx_空运行.Text = "空运行模式";
            this.cbx_空运行.CheckedChanged += new System.EventHandler(this.cbx_空运行_CheckedChanged);
            // 
            // cbx_启用NG图像保存
            // 
            this.cbx_启用NG图像保存.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.cbx_启用NG图像保存.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.cbx_启用NG图像保存.ForeColor = System.Drawing.Color.Black;
            this.cbx_启用NG图像保存.Location = new System.Drawing.Point(13, 103);
            this.cbx_启用NG图像保存.Name = "cbx_启用NG图像保存";
            this.cbx_启用NG图像保存.Size = new System.Drawing.Size(145, 19);
            this.cbx_启用NG图像保存.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_启用NG图像保存.TabIndex = 0;
            this.cbx_启用NG图像保存.Text = "NG图像保存";
            this.cbx_启用NG图像保存.CheckedChanged += new System.EventHandler(this.cbx_启用NG图像保存_CheckedChanged);
            // 
            // cbx_启用OK图像保存
            // 
            this.cbx_启用OK图像保存.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.cbx_启用OK图像保存.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.cbx_启用OK图像保存.ForeColor = System.Drawing.Color.Black;
            this.cbx_启用OK图像保存.Location = new System.Drawing.Point(13, 78);
            this.cbx_启用OK图像保存.Name = "cbx_启用OK图像保存";
            this.cbx_启用OK图像保存.Size = new System.Drawing.Size(145, 19);
            this.cbx_启用OK图像保存.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_启用OK图像保存.TabIndex = 0;
            this.cbx_启用OK图像保存.Text = "OK图像保存";
            this.cbx_启用OK图像保存.CheckedChanged += new System.EventHandler(this.cbx_启用OK图像保存_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.White;
            this.groupBox2.Controls.Add(this.cbx_屏蔽下相机检测结果);
            this.groupBox2.Controls.Add(this.cbx_屏蔽上相机检测结果);
            this.groupBox2.Controls.Add(this.cbx_屏蔽蜂鸣器);
            this.groupBox2.Controls.Add(this.cbx_屏蔽安全门);
            this.groupBox2.Controls.Add(this.cbx_屏蔽吸嘴真空检测);
            this.groupBox2.ForeColor = System.Drawing.Color.Black;
            this.groupBox2.Location = new System.Drawing.Point(459, 334);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(580, 97);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "功能屏蔽";
            // 
            // cbx_屏蔽下相机检测结果
            // 
            this.cbx_屏蔽下相机检测结果.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.cbx_屏蔽下相机检测结果.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.cbx_屏蔽下相机检测结果.ForeColor = System.Drawing.Color.Black;
            this.cbx_屏蔽下相机检测结果.Location = new System.Drawing.Point(180, 56);
            this.cbx_屏蔽下相机检测结果.Name = "cbx_屏蔽下相机检测结果";
            this.cbx_屏蔽下相机检测结果.Size = new System.Drawing.Size(167, 19);
            this.cbx_屏蔽下相机检测结果.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_屏蔽下相机检测结果.TabIndex = 1;
            this.cbx_屏蔽下相机检测结果.Text = "屏蔽下相机检测结果";
            this.cbx_屏蔽下相机检测结果.CheckedChanged += new System.EventHandler(this.cbx_屏蔽下相机检测结果_CheckedChanged);
            // 
            // cbx_屏蔽上相机检测结果
            // 
            this.cbx_屏蔽上相机检测结果.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.cbx_屏蔽上相机检测结果.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.cbx_屏蔽上相机检测结果.ForeColor = System.Drawing.Color.Black;
            this.cbx_屏蔽上相机检测结果.Location = new System.Drawing.Point(10, 56);
            this.cbx_屏蔽上相机检测结果.Name = "cbx_屏蔽上相机检测结果";
            this.cbx_屏蔽上相机检测结果.Size = new System.Drawing.Size(167, 19);
            this.cbx_屏蔽上相机检测结果.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_屏蔽上相机检测结果.TabIndex = 1;
            this.cbx_屏蔽上相机检测结果.Text = "屏蔽上相机检测结果";
            this.cbx_屏蔽上相机检测结果.CheckedChanged += new System.EventHandler(this.cbx_屏蔽上相机检测结果_CheckedChanged);
            // 
            // cbx_屏蔽蜂鸣器
            // 
            this.cbx_屏蔽蜂鸣器.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.cbx_屏蔽蜂鸣器.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.cbx_屏蔽蜂鸣器.ForeColor = System.Drawing.Color.Black;
            this.cbx_屏蔽蜂鸣器.Location = new System.Drawing.Point(10, 22);
            this.cbx_屏蔽蜂鸣器.Name = "cbx_屏蔽蜂鸣器";
            this.cbx_屏蔽蜂鸣器.Size = new System.Drawing.Size(167, 19);
            this.cbx_屏蔽蜂鸣器.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_屏蔽蜂鸣器.TabIndex = 0;
            this.cbx_屏蔽蜂鸣器.Text = "屏蔽蜂鸣器";
            this.cbx_屏蔽蜂鸣器.CheckedChanged += new System.EventHandler(this.cbx_屏蔽蜂鸣器_CheckedChanged);
            // 
            // cbx_屏蔽安全门
            // 
            this.cbx_屏蔽安全门.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.cbx_屏蔽安全门.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.cbx_屏蔽安全门.ForeColor = System.Drawing.Color.Black;
            this.cbx_屏蔽安全门.Location = new System.Drawing.Point(180, 22);
            this.cbx_屏蔽安全门.Name = "cbx_屏蔽安全门";
            this.cbx_屏蔽安全门.Size = new System.Drawing.Size(167, 19);
            this.cbx_屏蔽安全门.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_屏蔽安全门.TabIndex = 0;
            this.cbx_屏蔽安全门.Text = "屏蔽设备安全门";
            this.cbx_屏蔽安全门.CheckedChanged += new System.EventHandler(this.cbx_屏蔽安全门_CheckedChanged);
            // 
            // cbx_屏蔽吸嘴真空检测
            // 
            this.cbx_屏蔽吸嘴真空检测.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.cbx_屏蔽吸嘴真空检测.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.cbx_屏蔽吸嘴真空检测.ForeColor = System.Drawing.Color.Black;
            this.cbx_屏蔽吸嘴真空检测.Location = new System.Drawing.Point(364, 22);
            this.cbx_屏蔽吸嘴真空检测.Name = "cbx_屏蔽吸嘴真空检测";
            this.cbx_屏蔽吸嘴真空检测.Size = new System.Drawing.Size(167, 19);
            this.cbx_屏蔽吸嘴真空检测.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_屏蔽吸嘴真空检测.TabIndex = 0;
            this.cbx_屏蔽吸嘴真空检测.Text = "屏蔽吸嘴真空检测";
            this.cbx_屏蔽吸嘴真空检测.CheckedChanged += new System.EventHandler(this.cbx_屏蔽吸嘴真空检测_CheckedChanged);
            // 
            // dgv_SystemPara
            // 
            this.dgv_SystemPara.AllowUserToAddRows = false;
            this.dgv_SystemPara.AllowUserToDeleteRows = false;
            this.dgv_SystemPara.AllowUserToResizeColumns = false;
            this.dgv_SystemPara.AllowUserToResizeRows = false;
            this.dgv_SystemPara.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("宋体", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_SystemPara.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_SystemPara.ColumnHeadersHeight = 26;
            this.dgv_SystemPara.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewDoubleInputColumn1});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("宋体", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgv_SystemPara.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_SystemPara.EnableHeadersVisualStyles = false;
            this.dgv_SystemPara.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(170)))), ((int)(((byte)(170)))));
            this.dgv_SystemPara.Location = new System.Drawing.Point(6, 6);
            this.dgv_SystemPara.Name = "dgv_SystemPara";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("宋体", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_SystemPara.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_SystemPara.RowHeadersVisible = false;
            this.dgv_SystemPara.RowHeadersWidth = 30;
            this.dgv_SystemPara.RowTemplate.Height = 23;
            this.dgv_SystemPara.Size = new System.Drawing.Size(447, 611);
            this.dgv_SystemPara.TabIndex = 139;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "序号";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn1.Width = 40;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "参数名";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 6;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewTextBoxColumn2.Width = 300;
            // 
            // dataGridViewDoubleInputColumn1
            // 
            // 
            // 
            // 
            this.dataGridViewDoubleInputColumn1.BackgroundStyle.Class = "DataGridViewNumericBorder";
            this.dataGridViewDoubleInputColumn1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.dataGridViewDoubleInputColumn1.DisplayFormat = "0.000";
            this.dataGridViewDoubleInputColumn1.HeaderText = "数据";
            this.dataGridViewDoubleInputColumn1.Increment = 0D;
            this.dataGridViewDoubleInputColumn1.MinimumWidth = 6;
            this.dataGridViewDoubleInputColumn1.Name = "dataGridViewDoubleInputColumn1";
            this.dataGridViewDoubleInputColumn1.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewDoubleInputColumn1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.dataGridViewDoubleInputColumn1.Width = 80;
            // 
            // btn_SavePara
            // 
            this.btn_SavePara.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_SavePara.ColorTable = DevComponents.DotNetBar.eButtonColor.BlueOrb;
            this.btn_SavePara.Location = new System.Drawing.Point(969, 531);
            this.btn_SavePara.Name = "btn_SavePara";
            this.btn_SavePara.Size = new System.Drawing.Size(71, 74);
            this.btn_SavePara.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_SavePara.TabIndex = 156;
            this.btn_SavePara.Text = "保存";
            this.btn_SavePara.Click += new System.EventHandler(this.btn_SavePara_Click);
            // 
            // labelX1
            // 
            this.labelX1.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX1.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX1.ForeColor = System.Drawing.Color.Black;
            this.labelX1.Location = new System.Drawing.Point(459, 568);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new System.Drawing.Size(110, 23);
            this.labelX1.TabIndex = 159;
            this.labelX1.Text = "图像保存路径：";
            // 
            // txt_NG图像保存Path
            // 
            this.txt_NG图像保存Path.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.txt_NG图像保存Path.Border.Class = "TextBoxBorder";
            this.txt_NG图像保存Path.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.txt_NG图像保存Path.DisabledBackColor = System.Drawing.Color.White;
            this.txt_NG图像保存Path.Enabled = false;
            this.txt_NG图像保存Path.ForeColor = System.Drawing.Color.Black;
            this.txt_NG图像保存Path.Location = new System.Drawing.Point(581, 568);
            this.txt_NG图像保存Path.Name = "txt_NG图像保存Path";
            this.txt_NG图像保存Path.PreventEnterBeep = true;
            this.txt_NG图像保存Path.Size = new System.Drawing.Size(152, 25);
            this.txt_NG图像保存Path.TabIndex = 161;
            // 
            // btn_选择NG图像保存路径
            // 
            this.btn_选择NG图像保存路径.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_选择NG图像保存路径.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.btn_选择NG图像保存路径.Location = new System.Drawing.Point(740, 567);
            this.btn_选择NG图像保存路径.Name = "btn_选择NG图像保存路径";
            this.btn_选择NG图像保存路径.Size = new System.Drawing.Size(75, 22);
            this.btn_选择NG图像保存路径.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_选择NG图像保存路径.TabIndex = 162;
            this.btn_选择NG图像保存路径.Text = "选择";
            this.btn_选择NG图像保存路径.Click += new System.EventHandler(this.btn_选择NG图像保存路径_Click);
            // 
            // labelX3
            // 
            this.labelX3.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX3.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX3.ForeColor = System.Drawing.Color.Black;
            this.labelX3.Location = new System.Drawing.Point(459, 437);
            this.labelX3.Name = "labelX3";
            this.labelX3.Size = new System.Drawing.Size(94, 23);
            this.labelX3.TabIndex = 163;
            this.labelX3.Text = "数据保存时间：";
            // 
            // iin_数据保存时间
            // 
            this.iin_数据保存时间.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.iin_数据保存时间.BackgroundStyle.Class = "DateTimeInputBackground";
            this.iin_数据保存时间.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iin_数据保存时间.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iin_数据保存时间.ForeColor = System.Drawing.Color.Black;
            this.iin_数据保存时间.Location = new System.Drawing.Point(561, 438);
            this.iin_数据保存时间.Name = "iin_数据保存时间";
            this.iin_数据保存时间.ShowUpDown = true;
            this.iin_数据保存时间.Size = new System.Drawing.Size(53, 25);
            this.iin_数据保存时间.TabIndex = 166;
            this.iin_数据保存时间.Value = 10;
            // 
            // labelX4
            // 
            this.labelX4.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX4.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX4.ForeColor = System.Drawing.Color.Black;
            this.labelX4.Location = new System.Drawing.Point(620, 438);
            this.labelX4.Name = "labelX4";
            this.labelX4.Size = new System.Drawing.Size(28, 23);
            this.labelX4.TabIndex = 163;
            this.labelX4.Text = "天";
            // 
            // labelX5
            // 
            this.labelX5.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX5.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX5.ForeColor = System.Drawing.Color.Black;
            this.labelX5.Location = new System.Drawing.Point(459, 537);
            this.labelX5.Name = "labelX5";
            this.labelX5.Size = new System.Drawing.Size(123, 23);
            this.labelX5.TabIndex = 159;
            this.labelX5.Text = "生产日志 保存路径：";
            // 
            // txt_生产日志保存Path
            // 
            this.txt_生产日志保存Path.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.txt_生产日志保存Path.Border.Class = "TextBoxBorder";
            this.txt_生产日志保存Path.Border.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.txt_生产日志保存Path.DisabledBackColor = System.Drawing.Color.White;
            this.txt_生产日志保存Path.Enabled = false;
            this.txt_生产日志保存Path.ForeColor = System.Drawing.Color.Black;
            this.txt_生产日志保存Path.Location = new System.Drawing.Point(581, 541);
            this.txt_生产日志保存Path.Name = "txt_生产日志保存Path";
            this.txt_生产日志保存Path.PreventEnterBeep = true;
            this.txt_生产日志保存Path.Size = new System.Drawing.Size(152, 25);
            this.txt_生产日志保存Path.TabIndex = 161;
            // 
            // btn_生产日志保存路径
            // 
            this.btn_生产日志保存路径.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btn_生产日志保存路径.ColorTable = DevComponents.DotNetBar.eButtonColor.OrangeWithBackground;
            this.btn_生产日志保存路径.Location = new System.Drawing.Point(740, 540);
            this.btn_生产日志保存路径.Name = "btn_生产日志保存路径";
            this.btn_生产日志保存路径.Size = new System.Drawing.Size(75, 22);
            this.btn_生产日志保存路径.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.btn_生产日志保存路径.TabIndex = 162;
            this.btn_生产日志保存路径.Text = "选择";
            this.btn_生产日志保存路径.Click += new System.EventHandler(this.btn_生产日志保存路径_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.White;
            this.groupBox3.Controls.Add(this.iin_晚班开始时间);
            this.groupBox3.Controls.Add(this.iin_早班开始时间);
            this.groupBox3.Controls.Add(this.labelX6);
            this.groupBox3.Controls.Add(this.labelX8);
            this.groupBox3.Controls.Add(this.labelX7);
            this.groupBox3.Controls.Add(this.labelX2);
            this.groupBox3.ForeColor = System.Drawing.Color.Black;
            this.groupBox3.Location = new System.Drawing.Point(654, 437);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(265, 91);
            this.groupBox3.TabIndex = 167;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "生产时间配置";
            // 
            // iin_晚班开始时间
            // 
            this.iin_晚班开始时间.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.iin_晚班开始时间.BackgroundStyle.Class = "DateTimeInputBackground";
            this.iin_晚班开始时间.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iin_晚班开始时间.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iin_晚班开始时间.ForeColor = System.Drawing.Color.Black;
            this.iin_晚班开始时间.Location = new System.Drawing.Point(114, 57);
            this.iin_晚班开始时间.Name = "iin_晚班开始时间";
            this.iin_晚班开始时间.ShowUpDown = true;
            this.iin_晚班开始时间.Size = new System.Drawing.Size(80, 25);
            this.iin_晚班开始时间.TabIndex = 160;
            this.iin_晚班开始时间.Value = 20;
            // 
            // iin_早班开始时间
            // 
            this.iin_早班开始时间.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.iin_早班开始时间.BackgroundStyle.Class = "DateTimeInputBackground";
            this.iin_早班开始时间.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iin_早班开始时间.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iin_早班开始时间.ForeColor = System.Drawing.Color.Black;
            this.iin_早班开始时间.Location = new System.Drawing.Point(114, 26);
            this.iin_早班开始时间.Name = "iin_早班开始时间";
            this.iin_早班开始时间.ShowUpDown = true;
            this.iin_早班开始时间.Size = new System.Drawing.Size(80, 25);
            this.iin_早班开始时间.TabIndex = 160;
            this.iin_早班开始时间.Value = 8;
            // 
            // labelX6
            // 
            this.labelX6.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX6.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX6.ForeColor = System.Drawing.Color.Black;
            this.labelX6.Location = new System.Drawing.Point(10, 55);
            this.labelX6.Name = "labelX6";
            this.labelX6.Size = new System.Drawing.Size(97, 23);
            this.labelX6.TabIndex = 159;
            this.labelX6.Text = "晚班开始时间：";
            this.labelX6.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX8
            // 
            this.labelX8.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX8.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX8.ForeColor = System.Drawing.Color.Black;
            this.labelX8.Location = new System.Drawing.Point(200, 57);
            this.labelX8.Name = "labelX8";
            this.labelX8.Size = new System.Drawing.Size(28, 23);
            this.labelX8.TabIndex = 159;
            this.labelX8.Text = "时";
            this.labelX8.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX7
            // 
            this.labelX7.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX7.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX7.ForeColor = System.Drawing.Color.Black;
            this.labelX7.Location = new System.Drawing.Point(200, 26);
            this.labelX7.Name = "labelX7";
            this.labelX7.Size = new System.Drawing.Size(28, 23);
            this.labelX7.TabIndex = 159;
            this.labelX7.Text = "时";
            this.labelX7.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX2
            // 
            this.labelX2.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX2.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX2.ForeColor = System.Drawing.Color.Black;
            this.labelX2.Location = new System.Drawing.Point(10, 26);
            this.labelX2.Name = "labelX2";
            this.labelX2.Size = new System.Drawing.Size(97, 23);
            this.labelX2.TabIndex = 159;
            this.labelX2.Text = "早班开始时间：";
            this.labelX2.TextAlignment = System.Drawing.StringAlignment.Far;
            // 
            // labelX10
            // 
            this.labelX10.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX10.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX10.ForeColor = System.Drawing.Color.Black;
            this.labelX10.Location = new System.Drawing.Point(459, 465);
            this.labelX10.Name = "labelX10";
            this.labelX10.Size = new System.Drawing.Size(94, 23);
            this.labelX10.TabIndex = 163;
            this.labelX10.Text = "图片保存时间：";
            // 
            // labelX11
            // 
            this.labelX11.BackColor = System.Drawing.Color.Transparent;
            // 
            // 
            // 
            this.labelX11.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.labelX11.ForeColor = System.Drawing.Color.Black;
            this.labelX11.Location = new System.Drawing.Point(620, 466);
            this.labelX11.Name = "labelX11";
            this.labelX11.Size = new System.Drawing.Size(21, 23);
            this.labelX11.TabIndex = 163;
            this.labelX11.Text = "天";
            // 
            // iin_图片保存时间
            // 
            this.iin_图片保存时间.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.iin_图片保存时间.BackgroundStyle.Class = "DateTimeInputBackground";
            this.iin_图片保存时间.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.iin_图片保存时间.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            this.iin_图片保存时间.ForeColor = System.Drawing.Color.Black;
            this.iin_图片保存时间.Location = new System.Drawing.Point(561, 466);
            this.iin_图片保存时间.Name = "iin_图片保存时间";
            this.iin_图片保存时间.ShowUpDown = true;
            this.iin_图片保存时间.Size = new System.Drawing.Size(53, 25);
            this.iin_图片保存时间.TabIndex = 166;
            this.iin_图片保存时间.Value = 1;
            // 
            // cbx_启用下方二次拍照
            // 
            this.cbx_启用下方二次拍照.BackColor = System.Drawing.Color.White;
            // 
            // 
            // 
            this.cbx_启用下方二次拍照.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            this.cbx_启用下方二次拍照.ForeColor = System.Drawing.Color.Black;
            this.cbx_启用下方二次拍照.Location = new System.Drawing.Point(180, 151);
            this.cbx_启用下方二次拍照.Name = "cbx_启用下方二次拍照";
            this.cbx_启用下方二次拍照.Size = new System.Drawing.Size(209, 19);
            this.cbx_启用下方二次拍照.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            this.cbx_启用下方二次拍照.TabIndex = 0;
            this.cbx_启用下方二次拍照.Text = "启用外壳(底盖)下方二次拍照";
            this.cbx_启用下方二次拍照.CheckedChanged += new System.EventHandler(this.cbx_启用下方二次拍照_CheckedChanged);
            // 
            // Form_SystemPara
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.LightSteelBlue;
            this.ClientSize = new System.Drawing.Size(1044, 613);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.iin_图片保存时间);
            this.Controls.Add(this.iin_数据保存时间);
            this.Controls.Add(this.labelX11);
            this.Controls.Add(this.labelX4);
            this.Controls.Add(this.labelX10);
            this.Controls.Add(this.labelX3);
            this.Controls.Add(this.btn_生产日志保存路径);
            this.Controls.Add(this.btn_选择NG图像保存路径);
            this.Controls.Add(this.txt_生产日志保存Path);
            this.Controls.Add(this.txt_NG图像保存Path);
            this.Controls.Add(this.labelX5);
            this.Controls.Add(this.labelX1);
            this.Controls.Add(this.btn_SavePara);
            this.Controls.Add(this.dgv_SystemPara);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("宋体", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form_SystemPara";
            this.Text = "Form_工艺参数";
            this.Load += new System.EventHandler(this.Form_工艺参数_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_SystemPara)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iin_数据保存时间)).EndInit();
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.iin_晚班开始时间)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iin_早班开始时间)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.iin_图片保存时间)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private DevComponents.DotNetBar.Controls.CheckBoxX cbx_空运行;
        private System.Windows.Forms.GroupBox groupBox2;
        private DevComponents.DotNetBar.Controls.DataGridViewX dgv_SystemPara;
        private DevComponents.DotNetBar.ButtonX btn_SavePara;
        private DevComponents.DotNetBar.Controls.CheckBoxX cbx_屏蔽安全门;
        private DevComponents.DotNetBar.Controls.CheckBoxX cbx_屏蔽蜂鸣器;
        private DevComponents.DotNetBar.Controls.CheckBoxX cbx_启用报警日志保存;
        private DevComponents.DotNetBar.Controls.CheckBoxX cbx_屏蔽吸嘴真空检测;
        private DevComponents.DotNetBar.LabelX labelX1;
        private DevComponents.DotNetBar.Controls.TextBoxX txt_NG图像保存Path;
        private DevComponents.DotNetBar.ButtonX btn_选择NG图像保存路径;
        private DevComponents.DotNetBar.LabelX labelX3;
        private DevComponents.Editors.IntegerInput iin_数据保存时间;
        private DevComponents.DotNetBar.LabelX labelX4;
        private DevComponents.DotNetBar.LabelX labelX5;
        private DevComponents.DotNetBar.Controls.TextBoxX txt_生产日志保存Path;
        private DevComponents.DotNetBar.ButtonX btn_生产日志保存路径;
        private System.Windows.Forms.GroupBox groupBox3;
        private DevComponents.Editors.IntegerInput iin_晚班开始时间;
        private DevComponents.Editors.IntegerInput iin_早班开始时间;
        private DevComponents.DotNetBar.LabelX labelX6;
        private DevComponents.DotNetBar.LabelX labelX8;
        private DevComponents.DotNetBar.LabelX labelX7;
        private DevComponents.DotNetBar.LabelX labelX2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DevComponents.DotNetBar.Controls.DataGridViewDoubleInputColumn dataGridViewDoubleInputColumn1;
        private DevComponents.DotNetBar.LabelX labelX10;
        private DevComponents.DotNetBar.LabelX labelX11;
        private DevComponents.Editors.IntegerInput iin_图片保存时间;
        private DevComponents.DotNetBar.Controls.CheckBoxX cbx_启用NG图像保存;
        private DevComponents.DotNetBar.Controls.CheckBoxX cbx_启用OK图像保存;
        private DevComponents.DotNetBar.Controls.CheckBoxX cbx_启用数据记录;
        private DevComponents.DotNetBar.Controls.CheckBoxX cbx_启用扫码枪功能;
        private DevComponents.DotNetBar.Controls.CheckBoxX cbx_屏蔽下相机检测结果;
        private DevComponents.DotNetBar.Controls.CheckBoxX cbx_屏蔽上相机检测结果;
        private DevComponents.DotNetBar.Controls.CheckBoxX cbx_UseManualFeed;
        private DevComponents.DotNetBar.Controls.CheckBoxX cbx_A3涂脂视觉引导;
        private DevComponents.DotNetBar.Controls.CheckBoxX cbx_启用测高;
        private DevComponents.DotNetBar.Controls.CheckBoxX cbx_启用下方二次拍照;
    }
}