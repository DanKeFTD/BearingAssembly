using MotionCardDll.YK;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// B8翻转工位 位置参数窗口（参数对象：BStaionPos.B8Filp）
    /// 轴对应关系取自自动流程代码中的 MoveAbsPosBaseAuto 调用：
    ///   等待Z(WaitZ) → RightSemiFlipZ
    ///   取料X(PickX) → RightSemiFlipX
    ///   取料Y(PickY) → RightSemiFlipY
    ///   取料Z(PickZ) → RightSemiFlipZ
    ///   取料R(GripPickR) → RightSemiFlipGripperR
    ///   打开位(GripOpenPos) → RightSemiFlipGripper
    ///   闭合位(GripClosePos) → RightSemiFlipGripper
    ///   放料R(旋转)(GripPutR) → RightSemiFlipGripperR
    ///   放料X(PutX) → RightSemiFlipX
    ///   放料Y(PutY) → RightSemiFlipY
    ///   放料Z(PutZ) → RightSemiFlipZ
    /// 用法：点击列标题移动轴 / 点击写入获取当前位置 / 点击保存写回参数并保存ini / 到位标题变绿
    /// </summary>
    public partial class Form_B8FilpPos : Form
    {
        #region 字段

        private readonly B8FilpPos _para = BStaionPos.B8Filp;
        private readonly Form_Main _mainForm;

        // 轴手动操作窗口（右上角 panel2）
        Form_AxisControlDefine form_AxisControlDefine;

        // 双头气缸操作窗口
        Form_DoublyCylOpe form_B8FilpClampCylinder;

        #endregion

        #region 构造

        public Form_B8FilpPos(Form_Main mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;
            MainData.UserLogSetForm += UseLevelSetForm;
        }

        public Form_B8FilpPos()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;

            form_B8FilpClampCylinder = new Form_DoublyCylOpe(MainData.DCyl_右半成品翻转松夹, "B8右半成品翻转松夹");
            InitialCylForm(tabPage_Cyl_B8, form_B8FilpClampCylinder);
            form_AxisControlDefine = new Form_AxisControlDefine(MainData.B8AxisArry);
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

        private void Form_B8FilpPos_Load(object sender, EventArgs e)
        {
            ShowParaToUI();
        }

        public void ShowParaToUI()
        {
            try
            {
                din_WaitZ.Value = _para.WaitZ;
                din_PickX.Value = _para.PickX;
                din_PickY.Value = _para.PickY;
                din_PickZ.Value = _para.PickZ;
                din_GripPickR.Value = _para.GripPickR;
                din_GripOpenPos.Value = _para.GripOpenPos;
                din_GripClosePos.Value = _para.GripClosePos;
                din_GripPutR.Value = _para.GripPutR;
                din_PutX.Value = _para.PutX;
                din_PutY.Value = _para.PutY;
                din_PutZ.Value = _para.PutZ;
            }
            catch (Exception ex)
            {
                _mainForm?.ShowMessage($"B8翻转工位 参数显示出错：{ex.Message}", 0);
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
            RecordParamChange("B8翻转工位—等待Z", _para.WaitZ, (double)din_WaitZ.Value,
                val => _para.WaitZ = val);
            RecordParamChange("B8翻转工位—取料X", _para.PickX, (double)din_PickX.Value,
                val => _para.PickX = val);
            RecordParamChange("B8翻转工位—取料Y", _para.PickY, (double)din_PickY.Value,
                val => _para.PickY = val);
            RecordParamChange("B8翻转工位—取料Z", _para.PickZ, (double)din_PickZ.Value,
                val => _para.PickZ = val);
            RecordParamChange("B8翻转工位—取料R", _para.GripPickR, (double)din_GripPickR.Value,
                val => _para.GripPickR = val);
            RecordParamChange("B8翻转工位—打开位", _para.GripOpenPos, (double)din_GripOpenPos.Value,
                val => _para.GripOpenPos = val);
            RecordParamChange("B8翻转工位—闭合位", _para.GripClosePos, (double)din_GripClosePos.Value,
                val => _para.GripClosePos = val);
            RecordParamChange("B8翻转工位—放料R(旋转)", _para.GripPutR, (double)din_GripPutR.Value,
                val => _para.GripPutR = val);
            RecordParamChange("B8翻转工位—放料X", _para.PutX, (double)din_PutX.Value,
                val => _para.PutX = val);
            RecordParamChange("B8翻转工位—放料Y", _para.PutY, (double)din_PutY.Value,
                val => _para.PutY = val);
            RecordParamChange("B8翻转工位—放料Z", _para.PutZ, (double)din_PutZ.Value,
                val => _para.PutZ = val);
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

        private void lbl_Header_WaitZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightSemiFlipZ, din_WaitZ, "等待Z");
        }

        private void lbl_Header_PickX_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightSemiFlipX, din_PickX, "取料X");
        }

        private void lbl_Header_PickY_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightSemiFlipY, din_PickY, "取料Y");
        }

        private void lbl_Header_PickZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightSemiFlipZ, din_PickZ, "取料Z");
        }

        private void lbl_Header_GripPickR_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightSemiFlipGripperR, din_GripPickR, "取料R");
        }

        private void lbl_Header_GripOpenPos_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightSemiFlipGripper, din_GripOpenPos, "打开位");
        }

        private void lbl_Header_GripClosePos_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightSemiFlipGripper, din_GripClosePos, "闭合位");
        }

        private void lbl_Header_GripPutR_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightSemiFlipGripperR, din_GripPutR, "放料R(旋转)");
        }

        private void lbl_Header_PutX_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightSemiFlipX, din_PutX, "放料X");
        }

        private void lbl_Header_PutY_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightSemiFlipY, din_PutY, "放料Y");
        }

        private void lbl_Header_PutZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightSemiFlipZ, din_PutZ, "放料Z");
        }

        #endregion

        #region 获取当前位置（写入）

        private void bt_UpDate_WaitZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_WaitZ, MainData.RightSemiFlipZ, "等待Z");
        }

        private void bt_UpDate_PickX_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PickX, MainData.RightSemiFlipX, "取料X");
        }

        private void bt_UpDate_PickY_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PickY, MainData.RightSemiFlipY, "取料Y");
        }

        private void bt_UpDate_PickZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PickZ, MainData.RightSemiFlipZ, "取料Z");
        }

        private void bt_UpDate_GripPickR_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_GripPickR, MainData.RightSemiFlipGripperR, "取料R");
        }

        private void bt_UpDate_GripOpenPos_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_GripOpenPos, MainData.RightSemiFlipGripper, "打开位");
        }

        private void bt_UpDate_GripClosePos_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_GripClosePos, MainData.RightSemiFlipGripper, "闭合位");
        }

        private void bt_UpDate_GripPutR_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_GripPutR, MainData.RightSemiFlipGripperR, "放料R(旋转)");
        }

        private void bt_UpDate_PutX_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PutX, MainData.RightSemiFlipX, "放料X");
        }

        private void bt_UpDate_PutY_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PutY, MainData.RightSemiFlipY, "放料Y");
        }

        private void bt_UpDate_PutZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PutZ, MainData.RightSemiFlipZ, "放料Z");
        }

        #endregion

        #region 状态刷新 / 保存

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (!MainData.MotionCard0.m_bInitOK) return;
                form_B8FilpClampCylinder.ShowStatue();

                lbl_Header_WaitZ.BackColor = IsPositionMatched(MainData.RightSemiFlipZ, (double)din_WaitZ.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PickX.BackColor = IsPositionMatched(MainData.RightSemiFlipX, (double)din_PickX.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PickY.BackColor = IsPositionMatched(MainData.RightSemiFlipY, (double)din_PickY.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PickZ.BackColor = IsPositionMatched(MainData.RightSemiFlipZ, (double)din_PickZ.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_GripPickR.BackColor = IsPositionMatched(MainData.RightSemiFlipGripperR, (double)din_GripPickR.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_GripOpenPos.BackColor = IsPositionMatched(MainData.RightSemiFlipGripper, (double)din_GripOpenPos.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_GripClosePos.BackColor = IsPositionMatched(MainData.RightSemiFlipGripper, (double)din_GripClosePos.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_GripPutR.BackColor = IsPositionMatched(MainData.RightSemiFlipGripperR, (double)din_GripPutR.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PutX.BackColor = IsPositionMatched(MainData.RightSemiFlipX, (double)din_PutX.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PutY.BackColor = IsPositionMatched(MainData.RightSemiFlipY, (double)din_PutY.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PutZ.BackColor = IsPositionMatched(MainData.RightSemiFlipZ, (double)din_PutZ.Value) ? Color.LightGreen : Color.Transparent;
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
