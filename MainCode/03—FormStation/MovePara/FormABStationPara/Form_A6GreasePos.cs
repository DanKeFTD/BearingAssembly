using MotionCardDll.YK;
using System;
//===== 2026-12-19 新增：按钮里用 Task.Run 后台读测高（读指令阻塞最长约 1s），避免卡住界面（新增 using）=====
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// A6组装涂脂工位 位置参数窗口（参数对象：AStaionPos.A6Grease）
    /// 轴对应关系取自自动流程代码中的 MoveAbsPosBaseAuto 调用：
    ///   上方拍照X(UpPhotoX) → LeftUpGreaseX
    ///   上方拍照Z(UpPhotoZ) → LeftUpGreaseZ
    ///   等待Z(WaitZ) → LeftUpGreaseZ
    //===== 2026-12-19 修改：A6/B6 工位页的『测高』表格已删除（旧说明保留在下面注释里）=====
//    ///   测高X(MeasureX) → LeftUpGreaseX
//    ///   测高Y(MeasureY) → LeftUpGreaseY
//    ///   测高Z(MeasureZ) → LeftUpGreaseZ
    //===== 2026-12-28 修改：针头校验/清洗位置已统一到针头设置页（NeedlePara.ini），工位页不再重复设置（旧说明保留在下面注释里）=====
//    ///   针头校验X(CalbNeedleX) → 无（仅可编辑）
//    ///   针头校验Y(CalbNeedleY) → 无（仅可编辑）
//    ///   针头校验Z(CalbNeedleZ) → 无（仅可编辑）
//    ///   针头清洗X(CleanNeedleX) → 无（仅可编辑）
//    ///   针头清洗Y(CleanNeedleY) → 无（仅可编辑）
//    ///   针头清洗Z(CleanNeedleZ) → 无（仅可编辑）
    //===== 2026-12-19 修改：点胶Z 已统一在点胶示教里设置，删除 A6/B6 工位页里多余的『点胶Z』输入项（旧代码保留在下面注释里）=====
//    ///   点胶Z(DispenseZ) → 无（仅可编辑）
    ///   点胶线表格：行=线号，仅可编辑+保存
    /// 用法：点击列标题移动轴 / 点击写入获取当前位置 / 点击保存写回参数并保存ini / 到位标题变绿
    /// </summary>
    public partial class Form_A6GreasePos : Form
    {
        #region 字段

        private readonly A6GreasePos _para = AStaionPos.A6Grease;
        private readonly Form_Main _mainForm;

        // 轴手动操作窗口（右上角 panel2）
        Form_AxisControlDefine form_AxisControlDefine;

        // 双头气缸操作窗口
        Form_DoublyCylOpe form_A6UpperWipeCylinder;

        //===== 2026-12-19 新增：测高点参数列表（10 点，配置 A6Grease.HighMeasureList），在 Load 里用代码生成，不动设计器 =====
        private GroupBox _grpMeasure;
        private DataGridView _dgvMeasure;
        private bool _measurePanelBuilt = false;
        //===== 2026-12-19 新增：【更新测高数据到列表】按钮 + 右侧实测高度显示 =====
        private Button _btnUpdateMeasure;
        private Label _lblCurrentMeasure;

        #endregion

        #region 构造

        public Form_A6GreasePos(Form_Main mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;
            //===== 2026-12-19 修改：点胶线表格已删除（点胶参数统一在点胶示教里设置），不再绑定表格（旧代码保留在下面注释里）=====
            //LinePosGridBinder.EnsureColumns(dgv_Lines);     // 补齐新增参数列（点胶Z/速度/开胶Y/关胶Y）
            //dgv_Lines.RowCount = _para.DisLineList.Count;   // 10 条点胶线
            MainData.UserLogSetForm += UseLevelSetForm;
        }

        public Form_A6GreasePos()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;

            form_A6UpperWipeCylinder = new Form_DoublyCylOpe(MainData.DCyl_左上层擦脂, "A6左上层擦脂");
            InitialCylForm(tabPage_Cyl_A6, form_A6UpperWipeCylinder);
            form_AxisControlDefine = new Form_AxisControlDefine(MainData.A6AxisArry);
            InitialAxisForm(panel2, form_AxisControlDefine);
            //===== 2026-12-19 修改：点胶线表格已删除（点胶参数统一在点胶示教里设置），不再绑定表格（旧代码保留在下面注释里）=====
            //LinePosGridBinder.EnsureColumns(dgv_Lines);     // 补齐新增参数列（点胶Z/速度/开胶Y/关胶Y）
            //dgv_Lines.RowCount = _para.DisLineList.Count;   // 10 条点胶线
            MainData.UserLogSetForm += UseLevelSetForm;
        }

        public void UseLevelSetForm(int userLevel)
        {
            this.Enabled = userLevel == (int)User.UserLevelEnum.NotInit
                        || userLevel == (int)User.UserLevelEnum.EquipEngineer
                        || userLevel == (int)User.UserLevelEnum.Manager;
        }

        /// <summary>把双头气缸操作窗口嵌进指定容器（Panel / TabPage 均可，与 Form_A1FeedPos.InitialCylForm 一致）</summary>
        private void InitialCylForm(Control panel, Form_DoublyCylOpe FormCyl)
        {
            panel.Controls.Clear();
            FormCyl.TopLevel = false;
            FormCyl.Parent = this;
            panel.Controls.Add(FormCyl);
            FormCyl.Location = new Point(0, 0);
            FormCyl.Show();
        }

        private void InitialAxisForm(Panel panel, Form_AxisControlDefine FormAxis)
        {
            panel.Controls.Clear();
            FormAxis.TopLevel = false;
            FormAxis.Parent = this;
            panel.Controls.Add(FormAxis);
            FormAxis.Location = new Point(0, 0);
            FormAxis.Show();
        }

        #endregion

        #region 基础校验

        /// <summary>操作前校验（与 Form_TrayFeedPos.BaseConditon 一致）</summary>
        public bool BaseConditon()
        {
            try
            {
                if (!MainData.MotionCard0.m_bInitOK)
                {
                    MessageBox.Show("控制卡未连上！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
                if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
                {
                    MessageBox.Show("设备正在自动运行中，无法进行此操作！", "提示");
                    return false;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        private bool IsPositionMatched(YKAxis axis, double targetPos)
        {
            return Math.Abs(axis.m_NowPosMm - targetPos) <= axis.m_AllowDeviation;
        }

        private static double ToD(object cellValue)
        {
            double d;
            return cellValue != null && double.TryParse(cellValue.ToString(), out d) ? d : 0;
        }

        #endregion

        #region UI 数据同步

        private void Form_A6GreasePos_Load(object sender, EventArgs e)
        {
            BuildMeasurePanel();        // 测高点参数列表（10 点）
            ShowParaToUI();
        }

        public void ShowParaToUI()
        {
            try
            {
                din_UpPhotoX.Value = _para.UpPhotoX;
                din_UpPhotoZ.Value = _para.UpPhotoZ;
                din_WaitZ.Value = _para.WaitZ;
                //===== 2026-12-19 修改：『测高』表格已删除，不再刷新测高输入框（旧代码保留在下面注释里）=====
                //din_MeasureX.Value = _para.MeasureX;
                //din_MeasureY.Value = _para.MeasureY;
                //din_MeasureZ.Value = _para.MeasureZ;
//===== 2026-12-28 修改：删除针头清洗/对针位置字段（与“针头清洗参数/针头对针参数”设置页重复；已迁到 NeedlePara.ini 的 [Clean_x]/[Align_x]，由 NeedlePara 读写），旧代码注释保留在下面 =====
//                din_CalbNeedleX.Value = _para.CalbNeedleX;
//                din_CalbNeedleY.Value = _para.CalbNeedleY;
//                din_CalbNeedleZ.Value = _para.CalbNeedleZ;
//                din_CleanNeedleX.Value = _para.CleanNeedleX;
//                din_CleanNeedleY.Value = _para.CleanNeedleY;
//                din_CleanNeedleZ.Value = _para.CleanNeedleZ;
                //===== 2026-12-19 修改：点胶Z 已统一在点胶示教里设置，删除 A6/B6 工位页里多余的『点胶Z』输入项（旧代码保留在下面注释里）=====
//                din_DispenseZ.Value = _para.DispenseZ;

                //===== 2026-12-19 修改：点胶线表格已删除，不再刷新表格（旧代码保留在下面注释里）=====
                //// 点胶线表格：列补齐 + 一次性绑定（新增参数列见 LinePosGridBinder）
                //LinePosGridBinder.EnsureColumns(dgv_Lines);
                //LinePosGridBinder.Show(dgv_Lines, _para.DisLineList);

                ShowMeasureToUI();      // 测高点参数列表（10 点）
            }
            catch (Exception ex)
            {
                _mainForm?.ShowMessage($"A6组装涂脂工位 参数显示出错：{ex.Message}", 0);
            }
        }

        /// <summary>
        /// 记录参数变更（与 Form_TrayFeedPos.RecordParamChange 一致）
        /// </summary>
        private void RecordParamChange(string paramName, double oldVal, double newVal, Action<double> updateAction)
        {
            if (Math.Abs(oldVal - newVal) > 0.000001)
            {
                Form_Main.Instance().AddModifyRecord(paramName, oldVal.ToString("0.000"), newVal.ToString("0.000"));
                updateAction?.Invoke(newVal);
            }
        }

        public void GetParaFromUI()
        {
            RecordParamChange("A6组装涂脂工位—上方拍照X", _para.UpPhotoX, (double)din_UpPhotoX.Value,
                val => _para.UpPhotoX = val);
            RecordParamChange("A6组装涂脂工位—上方拍照Z", _para.UpPhotoZ, (double)din_UpPhotoZ.Value,
                val => _para.UpPhotoZ = val);
            RecordParamChange("A6组装涂脂工位—等待Z", _para.WaitZ, (double)din_WaitZ.Value,
                val => _para.WaitZ = val);
            //===== 2026-12-19 修改：『测高』表格已删除，不再从测高输入框收集参数（旧代码保留在下面注释里）=====
//            RecordParamChange("A6组装涂脂工位—测高X", _para.MeasureX, (double)din_MeasureX.Value,
//                val => _para.MeasureX = val);
//            RecordParamChange("A6组装涂脂工位—测高Y", _para.MeasureY, (double)din_MeasureY.Value,
//                val => _para.MeasureY = val);
//            RecordParamChange("A6组装涂脂工位—测高Z", _para.MeasureZ, (double)din_MeasureZ.Value,
//                val => _para.MeasureZ = val);
//===== 2026-12-28 修改：删除针头清洗/对针位置字段（与“针头清洗参数/针头对针参数”设置页重复；已迁到 NeedlePara.ini 的 [Clean_x]/[Align_x]，由 NeedlePara 读写），旧代码注释保留在下面 =====
//            RecordParamChange("A6组装涂脂工位—针头校验X", _para.CalbNeedleX, (double)din_CalbNeedleX.Value,
//                val => _para.CalbNeedleX = val);
//            RecordParamChange("A6组装涂脂工位—针头校验Y", _para.CalbNeedleY, (double)din_CalbNeedleY.Value,
//                val => _para.CalbNeedleY = val);
//            RecordParamChange("A6组装涂脂工位—针头校验Z", _para.CalbNeedleZ, (double)din_CalbNeedleZ.Value,
//                val => _para.CalbNeedleZ = val);
//            RecordParamChange("A6组装涂脂工位—针头清洗X", _para.CleanNeedleX, (double)din_CleanNeedleX.Value,
//                val => _para.CleanNeedleX = val);
//            RecordParamChange("A6组装涂脂工位—针头清洗Y", _para.CleanNeedleY, (double)din_CleanNeedleY.Value,
//                val => _para.CleanNeedleY = val);
//            RecordParamChange("A6组装涂脂工位—针头清洗Z", _para.CleanNeedleZ, (double)din_CleanNeedleZ.Value,
//                val => _para.CleanNeedleZ = val);
            //===== 2026-12-19 修改：点胶Z 已统一在点胶示教里设置，删除 A6/B6 工位页里多余的『点胶Z』输入项（旧代码保留在下面注释里）=====
//            RecordParamChange("A6组装涂脂工位—点胶Z", _para.DispenseZ, (double)din_DispenseZ.Value,
//                val => _para.DispenseZ = val);

            //===== 2026-12-19 修改：点胶线表格已删除，不再从表格收集点胶线参数（旧代码保留在下面注释里）=====
            //// 点胶线表格：10 条线 × 全部参数（含点胶Z / 点胶速度 / 开胶Y / 关胶Y）
            //LinePosGridBinder.Collect(dgv_Lines, _para.DisLineList, "A6涂脂", RecordGridChange);

            GetMeasureFromUI();         // 测高点参数列表（10 点）
        }

        /// <summary>表格里的改动只写"数据修改记录"，值本身由 LinePosGridBinder 写回参数对象</summary>
        private void RecordGridChange(string name, double oldVal, double newVal)
        {
            try
            {
                Form_Main.Instance().AddModifyRecord(name, oldVal.ToString("0.000"), newVal.ToString("0.000"));
            }
            catch
            {
                // 记录失败不影响参数保存
            }
        }

        #endregion

        #region 测高点参数列表（10 点，参考 Form_A3GluePos）

        /// <summary>
        /// 用代码生成"测高点参数"面板：10 行 ×（启用 / 测高X / 测高Y / 测高Z / 基准值Z / 偏差值Z）。
        /// 位置沿用原 dgv_Lines 删除后空出来的区域（气缸页签右侧 500,362），不动设计器。
        /// 数据绑定走 MeasurePointGridBinder（与 A3 页同一套），保存时 Collect 写回 A6Grease.HighMeasureList。
        /// </summary>
        private void BuildMeasurePanel()
        {
            if (_measurePanelBuilt) return;
            _measurePanelBuilt = true;

            _grpMeasure = new GroupBox();
            _grpMeasure.Text = "测高点参数（10 点）";
            //===== 2026-12-19 修改：A3/A6/B6 三个工位的测高面板统一尺寸与内部布局，并做美化（旧位置/尺寸保留在下面注释里）=====
            //_grpMeasure.Location = new Point(500, 362);

            _grpMeasure.Location = new Point(500, 362);
            //_grpMeasure.Size = new Size(654, 246);

            _grpMeasure.Size = new Size(654, 246);
            _grpMeasure.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            _grpMeasure.ForeColor = Color.FromArgb(30, 60, 100);
            _grpMeasure.BackColor = Color.FromArgb(245, 247, 250);
            _grpMeasure.TabIndex = 93;

            _dgvMeasure = new DataGridView();
            //===== 2026-12-19 修改：表格统一大小并套用统一表头(蓝底白字)/斑马纹/选中色样式（旧位置/尺寸保留在下面注释里）=====
            //_dgvMeasure.Location = new Point(8, 20);
            //_dgvMeasure.Size = new Size(498, 218);

            _dgvMeasure.Location = new Point(12, 28);
            _dgvMeasure.Size = new Size(490, 206);
            _dgvMeasure.AllowUserToAddRows = false;
            _dgvMeasure.AllowUserToDeleteRows = false;
            _dgvMeasure.AllowUserToResizeRows = false;
            _dgvMeasure.BackgroundColor = Color.White;
            _dgvMeasure.BorderStyle = BorderStyle.FixedSingle;
            _dgvMeasure.GridColor = Color.FromArgb(220, 226, 234);
            _dgvMeasure.RowHeadersVisible = false;
            _dgvMeasure.MultiSelect = false;
            _dgvMeasure.SelectionMode = DataGridViewSelectionMode.CellSelect;
            //===== 2026-12-19 修改：表头改为固定 30 高、蓝底白字（旧 AutoSize/23 高 注释保留）=====
            //_dgvMeasure.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            _dgvMeasure.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _dgvMeasure.ColumnHeadersHeight = 30;
            _dgvMeasure.EnableHeadersVisualStyles = false;
            _dgvMeasure.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(47, 111, 176);
            _dgvMeasure.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _dgvMeasure.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(47, 111, 176);
            _dgvMeasure.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            _dgvMeasure.ColumnHeadersDefaultCellStyle.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            _dgvMeasure.DefaultCellStyle.Font = new Font("微软雅黑", 9F);
            _dgvMeasure.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 230, 247);
            _dgvMeasure.DefaultCellStyle.SelectionForeColor = Color.Black;
            _dgvMeasure.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 249, 252);
            _dgvMeasure.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _dgvMeasure.RowTemplate.Height = 24;
            _dgvMeasure.EditMode = DataGridViewEditMode.EditOnEnter;   // 复选框单击即可勾选
            _dgvMeasure.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;

            Button btnTakeCur = new Button();
            btnTakeCur.Text = "取当前位到选中行";
            //===== 2026-12-19 修改：按钮统一位置/大小并改成蓝色扁平按钮（旧位置/尺寸保留在下面注释里）=====
            //btnTakeCur.Location = new Point(514, 24);
            //btnTakeCur.Size = new Size(132, 40);

            btnTakeCur.Location = new Point(514, 30);
            btnTakeCur.Size = new Size(128, 36);
            btnTakeCur.FlatStyle = FlatStyle.Flat;
            btnTakeCur.FlatAppearance.BorderSize = 0;
            btnTakeCur.BackColor = Color.FromArgb(47, 111, 176);
            btnTakeCur.ForeColor = Color.White;
            btnTakeCur.Font = new Font("微软雅黑", 9F);
            btnTakeCur.Cursor = Cursors.Hand;
            btnTakeCur.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 132, 202);
            btnTakeCur.FlatAppearance.MouseDownBackColor = Color.FromArgb(36, 92, 150);
            btnTakeCur.Click += btnMeasureTakeCurrent_Click;

            Label lblTip = new Label();
            //===== 2026-12-19 修改：提示文字统一排版/位置/字体（旧文字、位置、尺寸保留在下面注释里）=====
            //lblTip.Text = "勾选启用 = 参与测高。\r\n三坐标全 0 = 未示教。\r\n先选中行 → 取当前位。\r\n改完点【保存】写入\r\nStationPara.ini。";
            //lblTip.Location = new Point(514, 72);
            //lblTip.Size = new Size(132, 120);

            lblTip.Text = "勾选【启用】= 参与测高\r\n三坐标全 0 = 未示教\r\n选中行 →【取当前位】\r\n改完点【保存】写入\r\nStationPara.ini";
            //===== 2026-12-19 修改：右侧新增【更新测高数据到列表】按钮 + 实测高度显示，提示文字顺延下移并缩短高度（旧位置/尺寸保留在下面注释里）=====
            //lblTip.Location = new Point(514, 78);
            //lblTip.Size = new Size(128, 146);
            lblTip.Location = new Point(514, 146);
            lblTip.Size = new Size(128, 84);
            lblTip.Font = new Font("微软雅黑", 8.25F);
            lblTip.ForeColor = Color.FromArgb(90, 100, 112);

            //===== 2026-12-19 新增：【更新测高数据到列表】按钮（实时读本工位测头 → 填到选中行的基准高度）=====
            _btnUpdateMeasure = new Button();
            _btnUpdateMeasure.Text = "更新测高数据到列表";
            _btnUpdateMeasure.Location = new Point(514, 72);
            _btnUpdateMeasure.Size = new Size(128, 36);
            _btnUpdateMeasure.FlatStyle = FlatStyle.Flat;
            _btnUpdateMeasure.FlatAppearance.BorderSize = 0;
            _btnUpdateMeasure.BackColor = Color.FromArgb(47, 111, 176);
            _btnUpdateMeasure.ForeColor = Color.White;
            _btnUpdateMeasure.Font = new Font("微软雅黑", 8.25F);
            _btnUpdateMeasure.Cursor = Cursors.Hand;
            _btnUpdateMeasure.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 132, 202);
            _btnUpdateMeasure.FlatAppearance.MouseDownBackColor = Color.FromArgb(36, 92, 150);
            _btnUpdateMeasure.Click += btnMeasureUpdateBase_Click;

            //===== 2026-12-19 新增：右侧显示本工位测头最近一次实测高度（点按钮读到后刷新）=====
            _lblCurrentMeasure = new Label();
            _lblCurrentMeasure.Text = "实测高度：--";
            _lblCurrentMeasure.Location = new Point(514, 114);
            _lblCurrentMeasure.Size = new Size(128, 26);
            _lblCurrentMeasure.Font = new Font("微软雅黑", 8.25F, FontStyle.Bold);
            _lblCurrentMeasure.ForeColor = Color.FromArgb(90, 100, 112);
            _lblCurrentMeasure.TextAlign = ContentAlignment.MiddleCenter;
            _lblCurrentMeasure.BackColor = Color.White;
            _lblCurrentMeasure.BorderStyle = BorderStyle.FixedSingle;

            _grpMeasure.Controls.Add(_dgvMeasure);
            _grpMeasure.Controls.Add(btnTakeCur);
            _grpMeasure.Controls.Add(_btnUpdateMeasure);
            _grpMeasure.Controls.Add(_lblCurrentMeasure);
            _grpMeasure.Controls.Add(lblTip);
            this.Controls.Add(_grpMeasure);
        }

        //===== 2026-12-19 修改：旧的测高面板生成代码已按统一版式重写，旧代码整段注释保留在下面 =====
//        private void BuildMeasurePanel()
//        {
//            if (_measurePanelBuilt) return;
//            _measurePanelBuilt = true;

//            _grpMeasure = new GroupBox();
//            _grpMeasure.Text = "测高点参数（10 点）";
//            _grpMeasure.Location = new Point(500, 362);
//            _grpMeasure.Size = new Size(654, 246);
//            _grpMeasure.ForeColor = Color.Black;
//            _grpMeasure.TabIndex = 93;

//            _dgvMeasure = new DataGridView();
//            _dgvMeasure.Location = new Point(8, 20);
//            _dgvMeasure.Size = new Size(498, 218);
//            _dgvMeasure.AllowUserToAddRows = false;
//            _dgvMeasure.AllowUserToDeleteRows = false;
//            _dgvMeasure.AllowUserToResizeRows = false;
//            _dgvMeasure.BackgroundColor = Color.White;
//            _dgvMeasure.RowHeadersVisible = false;
//            _dgvMeasure.MultiSelect = false;
//            _dgvMeasure.SelectionMode = DataGridViewSelectionMode.CellSelect;
//            _dgvMeasure.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
//            _dgvMeasure.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
//            _dgvMeasure.RowTemplate.Height = 19;
//            _dgvMeasure.EditMode = DataGridViewEditMode.EditOnEnter;   // 复选框单击即可勾选
//            _dgvMeasure.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;

//            Button btnTakeCur = new Button();
//            btnTakeCur.Text = "取当前位到选中行";
//            btnTakeCur.Location = new Point(514, 24);
//            btnTakeCur.Size = new Size(132, 40);
//            btnTakeCur.Click += btnMeasureTakeCurrent_Click;

//            Label lblTip = new Label();
//            lblTip.Text = "勾选启用 = 参与测高。\r\n三坐标全 0 = 未示教。\r\n先选中行 → 取当前位。\r\n改完点【保存】写入\r\nStationPara.ini。";
//            lblTip.Location = new Point(514, 72);
//            lblTip.Size = new Size(132, 120);
//            lblTip.ForeColor = Color.DimGray;

//            _grpMeasure.Controls.Add(_dgvMeasure);
//            _grpMeasure.Controls.Add(btnTakeCur);
//            _grpMeasure.Controls.Add(lblTip);
//            this.Controls.Add(_grpMeasure);
//        }

        /// <summary>【取当前位到选中行】：把 LeftUpGrease X/Y/Z 当前轴位置填进当前选中行的测高X/Y/Z 三格</summary>
        private void btnMeasureTakeCurrent_Click(object sender, EventArgs e)
        {
            try
            {
                if (_dgvMeasure == null) return;

                int row = _dgvMeasure.CurrentCell != null ? _dgvMeasure.CurrentCell.RowIndex : -1;
                if (row < 0 || row >= _dgvMeasure.RowCount)
                {
                    MessageBox.Show(this, "请先选中要示教的测高点行！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                double x = Math.Round(MainData.LeftUpGreaseX.m_NowPosMm, 3);
                double y = Math.Round(MainData.LeftUpGreaseY.m_NowPosMm, 3);
                double z = Math.Round(MainData.LeftUpGreaseZ.m_NowPosMm, 3);

                if (MessageBox.Show(this, $"确认把第 {row + 1} 个测高点的测高X/Y/Z 更新为当前轴位置？\r\nX={x:F3}  Y={y:F3}  Z={z:F3}",
                        "位置更新确认", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
                {
                    return;
                }

                MeasurePointGridBinder.SetPointXyz(_dgvMeasure, row, x, y, z);
            }
            catch (Exception ex)
            {
                _mainForm?.ShowMessage($"测高点取当前位失败：{ex.Message}", 0);
            }
        }

        /// <summary>
        /// 【更新测高数据到列表】：读本工位测头（基恩士 A6 工位）当前实测高度 → 显示在右侧 →
        /// 确认后写入选中行的【基准高度】格（只改表格，点【保存】时由 MeasurePointGridBinder.Collect 写回参数并落盘）。
        /// 2026-12-19 新增。读指令阻塞，放后台线程，读完再回 UI 线程刷新。
        /// </summary>
        private async void btnMeasureUpdateBase_Click(object sender, EventArgs e)
        {
            try
            {
                if (_dgvMeasure == null) return;

                int row = _dgvMeasure.CurrentCell != null ? _dgvMeasure.CurrentCell.RowIndex : -1;
                if (row < 0 || row >= _dgvMeasure.RowCount)
                {
                    MessageBox.Show(this, "请先选中要更新的测高点行！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (_btnUpdateMeasure != null) _btnUpdateMeasure.Enabled = false;
                if (_lblCurrentMeasure != null)
                {
                    _lblCurrentMeasure.Text = "实测高度：读取中...";
                    _lblCurrentMeasure.ForeColor = Color.FromArgb(90, 100, 112);
                }

                double dHigh = 0;
                bool bOk = await Task.Run(() =>
                {
                    double tmp;
                    bool ok = MainData.ReadHigh(1, out tmp);      // 下标 1 = A6工位
                    dHigh = tmp;
                    return ok;
                });
                if (IsDisposed || Disposing) return;      // 读的过程中窗口被关掉了

                if (!bOk)
                {
                    if (_lblCurrentMeasure != null)
                    {
                        _lblCurrentMeasure.Text = "实测高度：读取失败";
                        _lblCurrentMeasure.ForeColor = Color.Red;
                    }
                    MessageBox.Show(this, "读取测高值失败：" + (MainData.A6HighMeasure.m_LastError ?? "未知原因"),
                            "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double zHigh = Math.Round(dHigh, 3);
                if (_lblCurrentMeasure != null)
                {
                    _lblCurrentMeasure.Text = $"实测高度：{zHigh:F3} mm";
                    _lblCurrentMeasure.ForeColor = Color.FromArgb(47, 111, 176);
                }

                if (MessageBox.Show(this, $"确认把第 {row + 1} 个测高点的【基准高度】更新为当前实测高度？\r\n实测高度={zHigh:F3} mm",
                        "基准高度更新确认", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
                {
                    return;
                }

                MeasurePointGridBinder.SetBaseHeight(_dgvMeasure, row, zHigh);
            }
            catch (Exception ex)
            {
                _mainForm?.ShowMessage($"更新测高数据失败：{ex.Message}", 0);
            }
            finally
            {
                if (!IsDisposed && !Disposing && _btnUpdateMeasure != null) _btnUpdateMeasure.Enabled = true;
            }
        }

        /// <summary>参数 → 界面</summary>
        private void ShowMeasureToUI()
        {
            if (!_measurePanelBuilt) return;
            MeasurePointGridBinder.Show(_dgvMeasure, _para.HighMeasureList);
        }

        /// <summary>界面 → 参数（改动同时记入"数据修改记录"）</summary>
        private void GetMeasureFromUI()
        {
            if (!_measurePanelBuilt) return;
            MeasurePointGridBinder.Collect(_dgvMeasure, _para.HighMeasureList, "A6组装涂脂工位", RecordGridChange);
        }

        #endregion

        #region 通用移动 / 写入

        /// <summary>点击列标题：对应轴移动到该参数位置</summary>
        private void MoveTo(YKAxis axis, DevComponents.Editors.DoubleInput input, string desc)
        {
            if (axis == null)
            {
                MessageBox.Show(this, $"【{desc}】未关联轴，无法移动！", "提示");
                return;
            }
            if (!BaseConditon()) return;

            double tarPos = (double)input.Value;
            if (MessageBox.Show($"确定{axis.m_strName}要移动到{tarPos:F3}？", "提示",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            axis.MoveAbsPosBaseManual(tarPos);
        }

        /// <summary>点击"写入"：把轴当前位置填入输入框</summary>
        private void UpdateFromAxis(DevComponents.Editors.DoubleInput input, YKAxis axis, string desc)
        {
            double nowPos = axis.m_NowPosMm;
            if (MessageBox.Show($"确认将【{desc}】更新为当前轴位置（{nowPos:F3} mm）吗？\r\n轴：{axis.m_strName}",
                    "位置更新确认", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
            {
                return;
            }
            input.Value = nowPos;
        }

        #endregion

        #region 点击列标题移动轴

        private void lbl_Header_UpPhotoX_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftUpGreaseX, din_UpPhotoX, "上方拍照X");
        }

        private void lbl_Header_UpPhotoZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftUpGreaseZ, din_UpPhotoZ, "上方拍照Z");
        }

        private void lbl_Header_WaitZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftUpGreaseZ, din_WaitZ, "等待Z");
        }

        //===== 2026-12-19 修改：『测高』表格已删除，测高标题点击移动轴的三个处理一并注释（旧代码保留在下面注释里）=====
//        private void lbl_Header_MeasureX_Click(object sender, EventArgs e)
//        {
//            MoveTo(MainData.LeftUpGreaseX, din_MeasureX, "测高X");
//        }
//
//        private void lbl_Header_MeasureY_Click(object sender, EventArgs e)
//        {
//            MoveTo(MainData.LeftUpGreaseY, din_MeasureY, "测高Y");
//        }
//
//        private void lbl_Header_MeasureZ_Click(object sender, EventArgs e)
//        {
//            MoveTo(MainData.LeftUpGreaseZ, din_MeasureZ, "测高Z");
//        }

        //===== 2026-12-28 修改：针头校验/清洗参数已从工位页删除（移到针头设置页），这几个点击事件一并停用；旧代码保留在下面注释里 =====
//        private void lbl_Header_CalbNeedleX_Click(object sender, EventArgs e)
//        {
//            MoveTo(null, din_CalbNeedleX, "针头校验X");
//        }
//
//        private void lbl_Header_CalbNeedleY_Click(object sender, EventArgs e)
//        {
//            MoveTo(null, din_CalbNeedleY, "针头校验Y");
//        }
//
//        private void lbl_Header_CalbNeedleZ_Click(object sender, EventArgs e)
//        {
//            MoveTo(null, din_CalbNeedleZ, "针头校验Z");
//        }
//
//        private void lbl_Header_CleanNeedleX_Click(object sender, EventArgs e)
//        {
//            MoveTo(null, din_CleanNeedleX, "针头清洗X");
//        }
//
//        private void lbl_Header_CleanNeedleY_Click(object sender, EventArgs e)
//        {
//            MoveTo(null, din_CleanNeedleY, "针头清洗Y");
//        }
//
//        private void lbl_Header_CleanNeedleZ_Click(object sender, EventArgs e)
//        {
//            MoveTo(null, din_CleanNeedleZ, "针头清洗Z");
//        }

            //===== 2026-12-19 修改：点胶Z 已统一在点胶示教里设置，删除 A6/B6 工位页里多余的『点胶Z』输入项（旧代码保留在下面注释里）=====
//        private void lbl_Header_DispenseZ_Click(object sender, EventArgs e)
//        {
//            MoveTo(null, din_DispenseZ, "点胶Z");
//        }

        #endregion

        #region 获取当前位置（写入）

        private void bt_UpDate_UpPhotoX_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_UpPhotoX, MainData.LeftUpGreaseX, "上方拍照X");
        }

        private void bt_UpDate_UpPhotoZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_UpPhotoZ, MainData.LeftUpGreaseZ, "上方拍照Z");
        }

        private void bt_UpDate_WaitZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_WaitZ, MainData.LeftUpGreaseZ, "等待Z");
        }

        //===== 2026-12-19 修改：『测高』表格已删除，测高『写入』按钮的三个处理一并注释（旧代码保留在下面注释里）=====
//        private void bt_UpDate_MeasureX_Click(object sender, EventArgs e)
//        {
//            UpdateFromAxis(din_MeasureX, MainData.LeftUpGreaseX, "测高X");
//        }
//
//        private void bt_UpDate_MeasureY_Click(object sender, EventArgs e)
//        {
//            UpdateFromAxis(din_MeasureY, MainData.LeftUpGreaseY, "测高Y");
//        }
//
//        private void bt_UpDate_MeasureZ_Click(object sender, EventArgs e)
//        {
//            UpdateFromAxis(din_MeasureZ, MainData.LeftUpGreaseZ, "测高Z");
//        }

        #endregion

        #region 状态刷新 / 保存

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (!MainData.MotionCard0.m_bInitOK) return;
                form_A6UpperWipeCylinder.ShowStatue();

                lbl_Header_UpPhotoX.BackColor = IsPositionMatched(MainData.LeftUpGreaseX, (double)din_UpPhotoX.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_UpPhotoZ.BackColor = IsPositionMatched(MainData.LeftUpGreaseZ, (double)din_UpPhotoZ.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_WaitZ.BackColor = IsPositionMatched(MainData.LeftUpGreaseZ, (double)din_WaitZ.Value) ? Color.LightGreen : Color.Transparent;
                //===== 2026-12-19 修改：『测高』表格已删除，不再刷测高标题的到位颜色（旧代码保留在下面注释里）=====
                //lbl_Header_MeasureX.BackColor = IsPositionMatched(MainData.LeftUpGreaseX, (double)din_MeasureX.Value) ? Color.LightGreen : Color.Transparent;
                //lbl_Header_MeasureY.BackColor = IsPositionMatched(MainData.LeftUpGreaseY, (double)din_MeasureY.Value) ? Color.LightGreen : Color.Transparent;
                //lbl_Header_MeasureZ.BackColor = IsPositionMatched(MainData.LeftUpGreaseZ, (double)din_MeasureZ.Value) ? Color.LightGreen : Color.Transparent;
            }
            catch
            {
                // 轴未就绪时忽略
            }
        }

        private void btn_SavePara_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(CPath.ProductName))
                {
                    _mainForm?.ShowMessage("产品为空，无法保存", 0);
                    return;
                }

                GetParaFromUI();
                _para.WritePara(CPath.StationParaFilePath);
                C_MessageBoxTimeOut.Show("参数保存成功", "提示", 700);
            }
            catch (Exception ex)
            {
                _mainForm?.ShowMessage($"参数保存失败：{ex.Message}", 0);
            }
        }

        #endregion
    }
}
