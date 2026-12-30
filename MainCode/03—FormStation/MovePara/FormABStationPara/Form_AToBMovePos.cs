using MotionCardDll.YK;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// A到B搬移工位 位置参数窗口（参数对象：AStaionPos.AToBMove）
    /// 轴对应关系取自自动流程代码中的 MoveAbsPosBaseAuto 调用：
    ///   取料X(PickX) → LeftToRightX
    ///   取料Y(PickY) → LeftToRightY
    ///   取料R(PickR) → LeftToRightGripper
    ///   放料X(PutX) → LeftToRightX
    ///   放料Y(PutY) → LeftToRightY
    ///   放料R(PutR) → LeftToRightGripper
    ///   张开位(GripOpenPos) → LeftToRightGripperR
    ///   闭合位(GripClosePos) → LeftToRightGripperR
    /// 用法：点击列标题移动轴 / 点击写入获取当前位置 / 点击保存写回参数并保存ini / 到位标题变绿
    /// </summary>
    public partial class Form_AToBMovePos : Form
    {
        #region 字段

        private readonly AToBMovePos _para = AStaionPos.AToBMove;
        private readonly Form_Main _mainForm;

        // 轴手动操作窗口（右上角 panel2）
        Form_AxisControlDefine form_AxisControlDefine;

        // 双头气缸操作窗口
        Form_DoublyCylOpe form_AToBLiftCylinder;
        Form_DoublyCylOpe form_AToBClampCylinder;

        #endregion

        #region 构造

        public Form_AToBMovePos(Form_Main mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;
            MainData.UserLogSetForm += UseLevelSetForm;
        }

        public Form_AToBMovePos()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;

            form_AToBLiftCylinder = new Form_DoublyCylOpe(MainData.DCyl_左搬右上下, "A到B左搬右上下");
            InitialCylForm(tabPage_Cyl_AToB_1, form_AToBLiftCylinder);
            form_AToBClampCylinder = new Form_DoublyCylOpe(MainData.DCyl_左搬右松夹, "A到B左搬右松夹");
            InitialCylForm(tabPage_Cyl_AToB_2, form_AToBClampCylinder);
            form_AxisControlDefine = new Form_AxisControlDefine(MainData.AtoBAxisArry);
            InitialAxisForm(panel2, form_AxisControlDefine);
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

        /// <summary>电爪（不是轴）：到位判断，容差按千分比 / 度</summary>
        private bool IsPositionMatched(YKGripperBase g, double targetPos)
        {
            return Math.Abs(g.m_NowPosMm - targetPos) <= g.m_AllowDeviation;
        }

        private static double ToD(object cellValue)
        {
            double d;
            return cellValue != null && double.TryParse(cellValue.ToString(), out d) ? d : 0;
        }

        #endregion

        #region UI 数据同步

        private void Form_AToBMovePos_Load(object sender, EventArgs e)
        {
            ShowParaToUI();
        }

        public void ShowParaToUI()
        {
            try
            {
                din_PickX.Value = _para.PickX;
                din_PickY.Value = _para.PickY;
                din_PickR.Value = _para.PickR;
                din_PutX.Value = _para.PutX;
                din_PutY.Value = _para.PutY;
                din_PutR.Value = _para.PutR;
                din_GripOpenPos.Value = _para.GripOpenPos;
                din_GripClosePos.Value = _para.GripClosePos;
            }
            catch (Exception ex)
            {
                _mainForm?.ShowMessage($"A到B搬移工位 参数显示出错：{ex.Message}", 0);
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
            RecordParamChange("A到B搬移工位—取料X", _para.PickX, (double)din_PickX.Value,
                val => _para.PickX = val);
            RecordParamChange("A到B搬移工位—取料Y", _para.PickY, (double)din_PickY.Value,
                val => _para.PickY = val);
            RecordParamChange("A到B搬移工位—取料R", _para.PickR, (double)din_PickR.Value,
                val => _para.PickR = val);
            RecordParamChange("A到B搬移工位—放料X", _para.PutX, (double)din_PutX.Value,
                val => _para.PutX = val);
            RecordParamChange("A到B搬移工位—放料Y", _para.PutY, (double)din_PutY.Value,
                val => _para.PutY = val);
            RecordParamChange("A到B搬移工位—放料R", _para.PutR, (double)din_PutR.Value,
                val => _para.PutR = val);
            RecordParamChange("A到B搬移工位—张开位", _para.GripOpenPos, (double)din_GripOpenPos.Value,
                val => _para.GripOpenPos = val);
            RecordParamChange("A到B搬移工位—闭合位", _para.GripClosePos, (double)din_GripClosePos.Value,
                val => _para.GripClosePos = val);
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
        /// <summary>点击列标题：电爪移动到该参数位置</summary>
        private void MoveTo(YKGripperBase g, DevComponents.Editors.DoubleInput input, string desc)
        {
            if (g == null)
            {
                MessageBox.Show(this, string.Format("【{0}】未关联电爪，无法移动！", desc), "提示");
                return;
            }
            if (!BaseConditon()) return;

            double tarPos = (double)input.Value;
            if (MessageBox.Show($"确定{g.m_strName}要移动到{tarPos:F3}？", "提示",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            g.MoveAbsPosBaseManual(tarPos);
        }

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

        /// <summary>点击"写入"：把电爪当前位置填入输入框</summary>
        private void UpdateFromAxis(DevComponents.Editors.DoubleInput input, YKGripperBase g, string desc)
        {
            double nowPos = g.m_NowPosMm;
            if (MessageBox.Show($"确认将【{desc}】更新为当前电爪位置（{nowPos:F3}）吗？\r\n电爪：{g.m_strName}",
                    "位置更新确认", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
            {
                return;
            }
            input.Value = nowPos;
        }

        #endregion

        #region 点击列标题移动轴

        private void lbl_Header_PickX_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftToRightX, din_PickX, "取料X");
        }

        private void lbl_Header_PickY_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftToRightY, din_PickY, "取料Y");
        }

        private void lbl_Header_PickR_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftToRightGripperR, din_PickR, "取料R");
        }

        private void lbl_Header_PutX_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftToRightX, din_PutX, "放料X");
        }

        private void lbl_Header_PutY_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftToRightY, din_PutY, "放料Y");
        }

        private void lbl_Header_PutR_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftToRightGripperR, din_PutR, "放料R");
        }

        private void lbl_Header_GripOpenPos_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftToRightGripper, din_GripOpenPos, "张开位");
        }

        private void lbl_Header_GripClosePos_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftToRightGripper, din_GripClosePos, "闭合位");
        }

        #endregion

        #region 获取当前位置（写入）

        private void bt_UpDate_PickX_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PickX, MainData.LeftToRightX, "取料X");
        }

        private void bt_UpDate_PickY_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PickY, MainData.LeftToRightY, "取料Y");
        }

        private void bt_UpDate_PickR_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PickR, MainData.LeftToRightGripperR, "取料R");
        }

        private void bt_UpDate_PutX_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PutX, MainData.LeftToRightX, "放料X");
        }

        private void bt_UpDate_PutY_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PutY, MainData.LeftToRightY, "放料Y");
        }

        private void bt_UpDate_PutR_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PutR, MainData.LeftToRightGripperR, "放料R");
        }

        private void bt_UpDate_GripOpenPos_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_GripOpenPos, MainData.LeftToRightGripper, "张开位");
        }

        private void bt_UpDate_GripClosePos_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_GripClosePos, MainData.LeftToRightGripper, "闭合位");
        }

        #endregion

        #region 状态刷新 / 保存

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (!MainData.MotionCard0.m_bInitOK) return;
                form_AToBLiftCylinder.ShowStatue();
                form_AToBClampCylinder.ShowStatue();

                lbl_Header_PickX.BackColor = IsPositionMatched(MainData.LeftToRightX, (double)din_PickX.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PickY.BackColor = IsPositionMatched(MainData.LeftToRightY, (double)din_PickY.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PickR.BackColor = IsPositionMatched(MainData.LeftToRightGripperR, (double)din_PickR.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PutX.BackColor = IsPositionMatched(MainData.LeftToRightX, (double)din_PutX.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PutY.BackColor = IsPositionMatched(MainData.LeftToRightY, (double)din_PutY.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PutR.BackColor = IsPositionMatched(MainData.LeftToRightGripperR, (double)din_PutR.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_GripOpenPos.BackColor = IsPositionMatched(MainData.LeftToRightGripper, (double)din_GripOpenPos.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_GripClosePos.BackColor = IsPositionMatched(MainData.LeftToRightGripper, (double)din_GripClosePos.Value) ? Color.LightGreen : Color.Transparent;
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
