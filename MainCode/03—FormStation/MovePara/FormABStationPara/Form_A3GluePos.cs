using MotionCardDll.YK;
using System;
//===== 2026-12-19 新增：按钮里用 Task.Run 后台读测高（读指令阻塞最长约 1s），避免卡住界面（新增 using）=====
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// A3涂脂检测工位 位置参数窗口（参数对象：AStaionPos.A3Glue）
    /// 轴对应关系取自自动流程代码中的 MoveAbsPosBaseAuto 调用：
    ///   点胶线表格：行=线号，仅可编辑+保存
    public partial class Form_A3GluePos : Form
    {
        #region 字段

        private readonly A3GluePos _para = AStaionPos.A3Glue;
        private readonly Form_Main _mainForm;

        // 轴手动操作窗口（右上角 panel2）
        Form_AxisControlDefine form_AxisControlDefine;

        // 双头气缸操作窗口
        Form_DoublyCylOpe form_A3LowerWipeCylinder;

        // 工位位置示教面板（测高位 / 拍照位）：在 Load 里用代码生成，不动设计器
        private GroupBox _grpTeach;
        //===== 2026-12-19 修改：工位位置面板去掉测高X/Y/Z，测高输入框字段一并注释（旧代码保留在下面注释里）=====
        //private NumericUpDown _numMeasureX, _numMeasureY, _numMeasureZ;
        //===== 2026-12-19 修改：拍照位改成与 A6/B6 工位页同款的 LabelX + DoubleInput + ButtonX 控件（旧 NumericUpDown 字段注释保留）=====
        //private NumericUpDown _numPhotoX, _numPhotoY, _numPhotoZ;
        private DevComponents.DotNetBar.LabelX _lblHeader_PhotoX, _lblHeader_PhotoY, _lblHeader_PhotoZ;
        private DevComponents.Editors.DoubleInput _dinPhotoX, _dinPhotoY, _dinPhotoZ;
        private bool _teachPanelBuilt = false;

        //===== 2026-12-19 新增：测高点参数列表（10 点，配置 A3Glue.HighMeasureList），同样在 Load 里用代码生成，不动设计器 =====
        private GroupBox _grpMeasure;
        private DataGridView _dgvMeasure;
        private bool _measurePanelBuilt = false;
        //===== 2026-12-19 新增：【更新测高数据到列表】按钮 + 右侧实测高度显示 =====
        private Button _btnUpdateMeasure;
        private Label _lblCurrentMeasure;

        #endregion

        #region 构造

        public Form_A3GluePos(Form_Main mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;
            //===== 2026-12-19 修改：点胶线表格已删除（点胶参数统一在点胶示教里设置），不再绑定表格（旧代码保留在下面注释里）=====
            //LinePosGridBinder.EnsureColumns(dgv_Lines);     // 补齐新增参数列（点胶Z/速度/开胶Y/关胶Y）
            //dgv_Lines.RowCount = _para.DisLineList.Count;   // 10 条点胶线

            MainData.UserLogSetForm += UseLevelSetForm;
        }

        public Form_A3GluePos()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;

            form_A3LowerWipeCylinder = new Form_DoublyCylOpe(MainData.DCyl_左下层擦脂, "A3左下层擦脂");
            InitialCylForm(tabPage_Cyl_A3, form_A3LowerWipeCylinder);
            form_AxisControlDefine = new Form_AxisControlDefine(MainData.A3AxisArry);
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

        private void Form_A3GluePos_Load(object sender, EventArgs e)
        {
            BuildTeachPanel();          // 工位位置示教面板（测高位 / 拍照位）
            BuildMeasurePanel();        // 测高点参数列表（10 点）
            ShowParaToUI();
        }

        public void ShowParaToUI()
        {
            try
            {

                //===== 2026-12-19 修改：点胶线表格已删除，不再刷新表格（旧代码保留在下面注释里）=====
                //// 点胶线表格：列补齐 + 一次性绑定（新增参数列见 LinePosGridBinder）
                //LinePosGridBinder.EnsureColumns(dgv_Lines);
                //LinePosGridBinder.Show(dgv_Lines, _para.DisLineList);

                ShowTeachToUI();        // 测高位 / 拍照位
                ShowMeasureToUI();      // 测高点参数列表（10 点）
            }
            catch (Exception ex)
            {
                _mainForm?.ShowMessage($"A3涂脂检测工位 参数显示出错：{ex.Message}", 0);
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

            //===== 2026-12-19 修改：点胶线表格已删除，不再从表格收集点胶线参数（旧代码保留在下面注释里）=====
            //// 点胶线表格：10 条线 × 全部参数（含点胶Z / 点胶速度 / 开胶Y / 关胶Y）
            //LinePosGridBinder.Collect(dgv_Lines, _para.DisLineList, "A3涂脂", RecordGridChange);

            GetTeachFromUI();           // 测高位 / 拍照位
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

        #region 工位位置示教面板（拍照位，控件与 A6/B6 工位页的表格一致）

        /// <summary>
        /// 用代码生成"工位位置"面板：拍照X/Y/Z 一行的 TableLayoutPanel。
        /// 2026-12-19 改版：原来是自己搭的 NumericUpDown + 普通 Button（"移动 / 取当前"），
        /// 现在改成和 A6/B6 工位页完全同款的控件组合 —— TableLayoutPanel + LabelX（点标题移动轴、到位变绿）
        /// + DoubleInput（0.000 显示）+ ButtonX（"写入"取当前位）；旧代码整段注释保留在下面。
        /// 位置对应自动流程：拍照 = Step20~Step22。
        /// </summary>
        private void BuildTeachPanel()
        {
            if (_teachPanelBuilt) return;
            _teachPanelBuilt = true;

            _grpTeach = new GroupBox();
            _grpTeach.Text = "工位位置（自动流程：拍照 → 点胶 → 涂脂检测）";
            _grpTeach.Location = new Point(500, 14);
            //===== 2026-12-19 修改：面板改成与 A6/B6 同款表格并做美化，尺寸 650x140→654x144（旧样式保留在下面注释里）=====
            //_grpTeach.Size = new Size(650, 140);
            //_grpTeach.ForeColor = Color.Black;
            _grpTeach.Size = new Size(654, 144);
            _grpTeach.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            _grpTeach.ForeColor = Color.FromArgb(30, 60, 100);
            _grpTeach.BackColor = Color.FromArgb(245, 247, 250);
            _grpTeach.TabIndex = 92;

            // 与 A6/B6 的 tbl_G0 同款：灰底带单元格边框，列宽 100 + 150×3，行高 24/28/28
            TableLayoutPanel tbl = new TableLayoutPanel();
            tbl.BackColor = Color.FromArgb(211, 211, 211);
            tbl.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tbl.ColumnCount = 4;
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tbl.RowCount = 3;
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tbl.Location = new Point(12, 28);
            tbl.Size = new Size(554, 82);
            tbl.ForeColor = Color.Black;
            tbl.TabIndex = 0;

            // 第 0 列：行标题（与 A6/B6 一样：名称 / 数据： / 获取当前位置）
            tbl.Controls.Add(MakeTeachLabel("拍照位", 92, 17, StringAlignment.Far, false), 0, 0);
            tbl.Controls.Add(MakeTeachLabel("数据：", 92, 22, StringAlignment.Far, false), 0, 1);
            DevComponents.DotNetBar.LabelX lblUpdate = MakeTeachLabel("获取当前位置", 92, 17, StringAlignment.Far, false);
            lblUpdate.Font = new Font("宋体", 8F);
            tbl.Controls.Add(lblUpdate, 0, 2);

            // 第 1~3 列：拍照X / 拍照Y / 拍照Z（标题可点=移动轴，写入=取当前轴位置）
            _lblHeader_PhotoX = MakeTeachLabel("拍照X", 140, 17, StringAlignment.Center, true);
            _lblHeader_PhotoY = MakeTeachLabel("拍照Y", 140, 17, StringAlignment.Center, true);
            _lblHeader_PhotoZ = MakeTeachLabel("拍照Z", 140, 17, StringAlignment.Center, true);
            _dinPhotoX = MakeTeachInput();
            _dinPhotoY = MakeTeachInput();
            _dinPhotoZ = MakeTeachInput();

            DevComponents.DotNetBar.ButtonX btnPhotoX = MakeTeachButton();
            DevComponents.DotNetBar.ButtonX btnPhotoY = MakeTeachButton();
            DevComponents.DotNetBar.ButtonX btnPhotoZ = MakeTeachButton();

            _lblHeader_PhotoX.Click += (s, e) => MoveTo(MainData.LeftDownGreaseX, _dinPhotoX, "拍照X");
            _lblHeader_PhotoY.Click += (s, e) => MoveTo(MainData.LeftDownGreaseY, _dinPhotoY, "拍照Y");
            _lblHeader_PhotoZ.Click += (s, e) => MoveTo(MainData.LeftDownGreaseZ, _dinPhotoZ, "拍照Z");
            btnPhotoX.Click += (s, e) => UpdateFromAxis(_dinPhotoX, MainData.LeftDownGreaseX, "拍照X");
            btnPhotoY.Click += (s, e) => UpdateFromAxis(_dinPhotoY, MainData.LeftDownGreaseY, "拍照Y");
            btnPhotoZ.Click += (s, e) => UpdateFromAxis(_dinPhotoZ, MainData.LeftDownGreaseZ, "拍照Z");

            tbl.Controls.Add(_lblHeader_PhotoX, 1, 0);
            tbl.Controls.Add(_dinPhotoX, 1, 1);
            tbl.Controls.Add(btnPhotoX, 1, 2);
            tbl.Controls.Add(_lblHeader_PhotoY, 2, 0);
            tbl.Controls.Add(_dinPhotoY, 2, 1);
            tbl.Controls.Add(btnPhotoY, 2, 2);
            tbl.Controls.Add(_lblHeader_PhotoZ, 3, 0);
            tbl.Controls.Add(_dinPhotoZ, 3, 1);
            tbl.Controls.Add(btnPhotoZ, 3, 2);

            Label lblTip = new Label();
            lblTip.Text = "提示：点击标题移动轴 /【写入】取当前位；三坐标全 0 = 未示教，自动流程会跳过；改完点【保存】写入 StationPara.ini";
            //===== 2026-12-19 修改：提示行跟随新面板下移并统一字体（旧位置 12,112 注释保留）=====
            //lblTip.Location = new Point(12, 112);
            //lblTip.ForeColor = Color.DimGray;
            lblTip.Location = new Point(12, 116);
            lblTip.Size = new Size(630, 20);
            lblTip.Font = new Font("微软雅黑", 8.25F);
            lblTip.ForeColor = Color.FromArgb(90, 100, 112);

            _grpTeach.Controls.Add(tbl);
            _grpTeach.Controls.Add(lblTip);
            this.Controls.Add(_grpTeach);
        }

        /// <summary>与 A6/B6 设计器里 LabelX 同款的单元格标签（透明底、宋体 9 号、可点击时手型光标）</summary>
        private static DevComponents.DotNetBar.LabelX MakeTeachLabel(string text, int width, int height, StringAlignment align, bool clickable)
        {
            DevComponents.DotNetBar.LabelX lbl = new DevComponents.DotNetBar.LabelX();
            lbl.Anchor = AnchorStyles.Left;
            lbl.BackColor = Color.Transparent;
            lbl.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            lbl.Font = new Font("宋体", 9F);
            lbl.ForeColor = Color.Black;
            lbl.Size = new Size(width, height);
            lbl.Text = text;
            lbl.TextAlignment = align;
            if (clickable) lbl.Cursor = Cursors.Hand;
            return lbl;
        }

        /// <summary>与 A6/B6 设计器里 din_UpPhotoX 同款的 DoubleInput（0.000 居中显示、可自由输入）</summary>
        private static DevComponents.Editors.DoubleInput MakeTeachInput()
        {
            DevComponents.Editors.DoubleInput din = new DevComponents.Editors.DoubleInput();
            din.Anchor = AnchorStyles.Left;
            din.BackColor = Color.White;
            din.BackgroundStyle.BackColor = SystemColors.ActiveCaption;
            din.BackgroundStyle.Class = "DateTimeInputBackground";
            din.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            din.ButtonFreeText.Checked = true;
            din.ButtonFreeText.Shortcut = DevComponents.DotNetBar.eShortcut.F2;
            din.DisplayFormat = "0.000";
            din.ForeColor = Color.Black;
            din.FreeTextEntryMode = true;
            din.Increment = 1D;
            din.InputHorizontalAlignment = DevComponents.Editors.eHorizontalAlignment.Center;
            din.MaxValue = 999999D;
            din.Size = new Size(140, 25);
            return din;
        }

        /// <summary>与 A6/B6 设计器里 bt_UpDate_UpPhotoX 同款的扁平 ButtonX（文字"写入"）</summary>
        private static DevComponents.DotNetBar.ButtonX MakeTeachButton()
        {
            DevComponents.DotNetBar.ButtonX btn = new DevComponents.DotNetBar.ButtonX();
            btn.AccessibleRole = AccessibleRole.PushButton;
            btn.Anchor = AnchorStyles.Left;
            btn.Checked = true;
            btn.ColorTable = DevComponents.DotNetBar.eButtonColor.Flat;
            btn.Size = new Size(140, 20);
            btn.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
            btn.Text = "写入";
            return btn;
        }

        /// <summary>参数 → 界面</summary>
        private void ShowTeachToUI()
        {
            if (!_teachPanelBuilt) return;
            _dinPhotoX.Value = _para.UpPhotoX;
            _dinPhotoY.Value = _para.UpPhotoY;
            _dinPhotoZ.Value = _para.UpPhotoZ;
        }

        /// <summary>界面 → 参数（改动同时记入"数据修改记录"）</summary>
        private void GetTeachFromUI()
        {
            if (!_teachPanelBuilt) return;
            RecordParamChange("A3涂脂工位—拍照X", _para.UpPhotoX, (double)_dinPhotoX.Value, v => _para.UpPhotoX = v);
            RecordParamChange("A3涂脂工位—拍照Y", _para.UpPhotoY, (double)_dinPhotoY.Value, v => _para.UpPhotoY = v);
            RecordParamChange("A3涂脂工位—拍照Z", _para.UpPhotoZ, (double)_dinPhotoZ.Value, v => _para.UpPhotoZ = v);
        }

        #endregion

        #region 测高点参数列表（10 点）

        /// <summary>
        /// 用代码生成"测高点参数"面板：10 行 ×（启用 / 测高X / 测高Y / 测高Z / 基准值Z / 偏差值Z）。
        /// 不放进设计器的原因同 BuildTeachPanel：A3 页设计器原有点胶线表格已删除，代码生成只改本文件，
        /// 不会破坏 Designer 结构。数据绑定统一走 MeasurePointGridBinder（与 LinePosGridBinder 同一套路），
        /// 保存时 Collect 写回 A3Glue.HighMeasureList，再随 A3Glue.WritePara 落盘。
        /// </summary>
        private void BuildMeasurePanel()
        {
            if (_measurePanelBuilt) return;
            _measurePanelBuilt = true;

            _grpMeasure = new GroupBox();
            _grpMeasure.Text = "测高点参数（10 点）";

            _grpMeasure.Location = new Point(500, 170);

            _grpMeasure.Size = new Size(654, 246);
            _grpMeasure.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            _grpMeasure.ForeColor = Color.FromArgb(30, 60, 100);
            _grpMeasure.BackColor = Color.FromArgb(245, 247, 250);
            _grpMeasure.TabIndex = 93;

            _dgvMeasure = new DataGridView();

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

        /// <summary>【取当前位到选中行】：把 LeftDownGrease X/Y/Z 当前轴位置填进当前选中行的测高X/Y/Z 三格</summary>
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

                double x = Math.Round(MainData.LeftDownGreaseX.m_NowPosMm, 3);
                double y = Math.Round(MainData.LeftDownGreaseY.m_NowPosMm, 3);
                double z = Math.Round(MainData.LeftDownGreaseZ.m_NowPosMm, 3);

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
        /// 【更新测高数据到列表】：读本工位测头（基恩士 A3 工位）当前实测高度 → 显示在右侧 →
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
                    bool ok = MainData.ReadHigh(0, out tmp);      // 下标 0 = A3工位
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
                    MessageBox.Show(this, "读取测高值失败：" + (MainData.A3HighMeasure.m_LastError ?? "未知原因"),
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
            MeasurePointGridBinder.Collect(_dgvMeasure, _para.HighMeasureList, "A3涂脂工位", RecordGridChange);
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


        #endregion

        #region 获取当前位置（写入）


        #endregion

        #region 状态刷新 / 保存

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (!MainData.MotionCard0.m_bInitOK) return;
                form_A3LowerWipeCylinder.ShowStatue();

                //===== 2026-12-19 修改：和 A6/B6 一样，拍照标题到位变绿（旧版本这里没有到位判断）=====
                if (_lblHeader_PhotoX != null)
                {
                    _lblHeader_PhotoX.BackColor = IsPositionMatched(MainData.LeftDownGreaseX, (double)_dinPhotoX.Value) ? Color.LightGreen : Color.Transparent;
                    _lblHeader_PhotoY.BackColor = IsPositionMatched(MainData.LeftDownGreaseY, (double)_dinPhotoY.Value) ? Color.LightGreen : Color.Transparent;
                    _lblHeader_PhotoZ.BackColor = IsPositionMatched(MainData.LeftDownGreaseZ, (double)_dinPhotoZ.Value) ? Color.LightGreen : Color.Transparent;
                }

                // 本窗口无关联轴参数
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

