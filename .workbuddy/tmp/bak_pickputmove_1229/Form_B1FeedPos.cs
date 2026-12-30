using MotionCardDll.YK;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// B1上料工位 位置参数窗口（参数对象：BStaionPos.B1Feed）
    /// 轴对应关系取自自动流程代码中的 MoveAbsPosBaseAuto 调用：
    ///   成品取料X(OKProPickX) → RightCarryX
    ///   成品取料Y(OKProPickY) → RightCarryY
    ///   成品取料Z(OKProPickZ) → RightCarryZ2
    ///   成品取料R(OKProPickR) → RightCarryGripperR
    ///   底盖放料X(CapPutX) → RightCarryX
    ///   底盖放料Y(CapPutY) → RightCarryY
    ///   底盖放料Z(CapPutZ) → RightCarryZ3
    ///   底盖放料R(CapPutR) → RightCarryR3
    ///   夹爪打开位(GripOpenPos) → RightCarryGripper
    ///   夹爪闭合位(GripClosePos) → RightCarryGripper
    ///   G2放料X(G2PutX) → 无（仅可编辑）
    ///   G2放料Y(G2PutY) → 无（仅可编辑）
    ///   G2PutZ(G2PutZ) → 无（仅可编辑）
    ///   G2放料R(G2PutR) → 无（仅可编辑）
    /// 用法：点击列标题移动轴 / 点击写入获取当前位置 / 点击保存写回参数并保存ini / 到位标题变绿
    /// </summary>
    public partial class Form_B1FeedPos : Form
    {
        #region 字段

        private readonly B1FeedPos _para = BStaionPos.B1Feed;
        private readonly Form_Main _mainForm;

        // 轴手动操作窗口（右上角 panel2）
        Form_AxisControlDefine form_AxisControlDefine;

        // 双头气缸操作窗口
        Form_DoublyCylOpe form_B1LoadClampCylinder;

        #endregion

        #region 构造

        public Form_B1FeedPos(Form_Main mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;
            MainData.UserLogSetForm += UseLevelSetForm;
        }

        public Form_B1FeedPos()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;

            form_B1LoadClampCylinder = new Form_DoublyCylOpe(MainData.DCyl_右上下料松夹, "B1右上下料松夹");
            InitialCylForm(tabPage_Cyl_B1, form_B1LoadClampCylinder);
            form_AxisControlDefine = new Form_AxisControlDefine(MainData.B1AxisArry);
            InitialAxisForm(panel2, form_AxisControlDefine);
            MainData.UserLogSetForm += UseLevelSetForm;
        }

        public void UseLevelSetForm(int userLevel)
        {
            this.Enabled = userLevel == (int)User.UserLevelEnum.NotInit
                        || userLevel == (int)User.UserLevelEnum.EquipEngineer
                        || userLevel == (int)User.UserLevelEnum.Manager;
        }

        #endregion

        /// <summary>把双头气缸操作窗口嵌进指定容器（TabPage / Panel 均可）</summary>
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

        private void Form_B1FeedPos_Load(object sender, EventArgs e)
        {
            ShowParaToUI();
        }

        public void ShowParaToUI()
        {
            try
            {
                din_OKProPickX.Value = _para.OKProPickX;
                din_OKProPickY.Value = _para.OKProPickY;
                din_OKProPickZ.Value = _para.OKProPickZ;
                din_OKProPickR.Value = _para.OKProPickR;
                din_CapPutX.Value = _para.CapPutX;
                din_CapPutY.Value = _para.CapPutY;
                din_CapPutZ.Value = _para.CapPutZ;
                din_CapPutR.Value = _para.CapPutR;
                din_GripOpenPos.Value = _para.GripOpenPos;
                din_GripClosePos.Value = _para.GripClosePos;
                din_G2PutX.Value = _para.G2PutX;
                din_G2PutY.Value = _para.G2PutY;
                din_G2PutZ.Value = _para.G2PutZ;
                din_G2PutR.Value = _para.G2PutR;
            }
            catch (Exception ex)
            {
                _mainForm?.ShowMessage($"B1上料工位 参数显示出错：{ex.Message}", 0);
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
            RecordParamChange("B1上料工位—成品取料X", _para.OKProPickX, (double)din_OKProPickX.Value,
                val => _para.OKProPickX = val);
            RecordParamChange("B1上料工位—成品取料Y", _para.OKProPickY, (double)din_OKProPickY.Value,
                val => _para.OKProPickY = val);
            RecordParamChange("B1上料工位—成品取料Z", _para.OKProPickZ, (double)din_OKProPickZ.Value,
                val => _para.OKProPickZ = val);
            RecordParamChange("B1上料工位—成品取料R", _para.OKProPickR, (double)din_OKProPickR.Value,
                val => _para.OKProPickR = val);
            RecordParamChange("B1上料工位—底盖放料X", _para.CapPutX, (double)din_CapPutX.Value,
                val => _para.CapPutX = val);
            RecordParamChange("B1上料工位—底盖放料Y", _para.CapPutY, (double)din_CapPutY.Value,
                val => _para.CapPutY = val);
            RecordParamChange("B1上料工位—底盖放料Z", _para.CapPutZ, (double)din_CapPutZ.Value,
                val => _para.CapPutZ = val);
            RecordParamChange("B1上料工位—底盖放料R", _para.CapPutR, (double)din_CapPutR.Value,
                val => _para.CapPutR = val);
            RecordParamChange("B1上料工位—夹爪打开位", _para.GripOpenPos, (double)din_GripOpenPos.Value,
                val => _para.GripOpenPos = val);
            RecordParamChange("B1上料工位—夹爪闭合位", _para.GripClosePos, (double)din_GripClosePos.Value,
                val => _para.GripClosePos = val);
            RecordParamChange("B1上料工位—G2放料X", _para.G2PutX, (double)din_G2PutX.Value,
                val => _para.G2PutX = val);
            RecordParamChange("B1上料工位—G2放料Y", _para.G2PutY, (double)din_G2PutY.Value,
                val => _para.G2PutY = val);
            RecordParamChange("B1上料工位—G2PutZ", _para.G2PutZ, (double)din_G2PutZ.Value,
                val => _para.G2PutZ = val);
            RecordParamChange("B1上料工位—G2放料R", _para.G2PutR, (double)din_G2PutR.Value,
                val => _para.G2PutR = val);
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

        private void lbl_Header_OKProPickX_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightCarryX, din_OKProPickX, "成品取料X");
        }

        private void lbl_Header_OKProPickY_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightCarryY, din_OKProPickY, "成品取料Y");
        }

        private void lbl_Header_OKProPickZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightCarryZ2, din_OKProPickZ, "成品取料Z");
        }

        private void lbl_Header_OKProPickR_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightCarryGripperR, din_OKProPickR, "成品取料R");
        }

        private void lbl_Header_CapPutX_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightCarryX, din_CapPutX, "底盖放料X");
        }

        private void lbl_Header_CapPutY_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightCarryY, din_CapPutY, "底盖放料Y");
        }

        private void lbl_Header_CapPutZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightCarryZ3, din_CapPutZ, "底盖放料Z");
        }

        private void lbl_Header_CapPutR_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightCarryR3, din_CapPutR, "底盖放料R");
        }

        private void lbl_Header_GripOpenPos_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightCarryGripper, din_GripOpenPos, "夹爪打开位");
        }

        private void lbl_Header_GripClosePos_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightCarryGripper, din_GripClosePos, "夹爪闭合位");
        }

        private void lbl_Header_G2PutX_Click(object sender, EventArgs e)
        {
            MoveTo((YKAxis)null, din_G2PutX, "G2放料X");
        }

        private void lbl_Header_G2PutY_Click(object sender, EventArgs e)
        {
            MoveTo((YKAxis)null, din_G2PutY, "G2放料Y");
        }

        private void lbl_Header_G2PutZ_Click(object sender, EventArgs e)
        {
            MoveTo((YKAxis)null, din_G2PutZ, "G2放料Z");
        }

        private void lbl_Header_G2PutR_Click(object sender, EventArgs e)
        {
            MoveTo((YKAxis)null, din_G2PutR, "G2放料R");
        }

        #endregion

        #region 获取当前位置（写入）

        private void bt_UpDate_OKProPickX_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_OKProPickX, MainData.RightCarryX, "成品取料X");
        }

        private void bt_UpDate_OKProPickY_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_OKProPickY, MainData.RightCarryY, "成品取料Y");
        }

        private void bt_UpDate_OKProPickZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_OKProPickZ, MainData.RightCarryZ2, "成品取料Z");
        }

        private void bt_UpDate_OKProPickR_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_OKProPickR, MainData.RightCarryGripperR, "成品取料R");
        }

        private void bt_UpDate_CapPutX_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_CapPutX, MainData.RightCarryX, "底盖放料X");
        }

        private void bt_UpDate_CapPutY_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_CapPutY, MainData.RightCarryY, "底盖放料Y");
        }

        private void bt_UpDate_CapPutZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_CapPutZ, MainData.RightCarryZ3, "底盖放料Z");
        }

        private void bt_UpDate_CapPutR_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_CapPutR, MainData.RightCarryR3, "底盖放料R");
        }

        private void bt_UpDate_GripOpenPos_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_GripOpenPos, MainData.RightCarryGripper, "夹爪打开位");
        }

        private void bt_UpDate_GripClosePos_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_GripClosePos, MainData.RightCarryGripper, "夹爪闭合位");
        }

        #endregion

        #region 状态刷新 / 保存

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (!MainData.MotionCard0.m_bInitOK) return;
                form_B1LoadClampCylinder.ShowStatue();

                lbl_Header_OKProPickX.BackColor = IsPositionMatched(MainData.RightCarryX, (double)din_OKProPickX.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_OKProPickY.BackColor = IsPositionMatched(MainData.RightCarryY, (double)din_OKProPickY.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_OKProPickZ.BackColor = IsPositionMatched(MainData.RightCarryZ2, (double)din_OKProPickZ.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_OKProPickR.BackColor = IsPositionMatched(MainData.RightCarryGripperR, (double)din_OKProPickR.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_CapPutX.BackColor = IsPositionMatched(MainData.RightCarryX, (double)din_CapPutX.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_CapPutY.BackColor = IsPositionMatched(MainData.RightCarryY, (double)din_CapPutY.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_CapPutZ.BackColor = IsPositionMatched(MainData.RightCarryZ3, (double)din_CapPutZ.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_CapPutR.BackColor = IsPositionMatched(MainData.RightCarryR3, (double)din_CapPutR.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_GripOpenPos.BackColor = IsPositionMatched(MainData.RightCarryGripper, (double)din_GripOpenPos.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_GripClosePos.BackColor = IsPositionMatched(MainData.RightCarryGripper, (double)din_GripClosePos.Value) ? Color.LightGreen : Color.Transparent;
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
