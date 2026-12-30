using MotionCardDll.YK;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// A1 上料工位位置参数窗口（参数对象：AStaionPos.A1Feed）
    /// 轴对应关系取自自动流程 MainProcess_RotaryStation_LogicA1.Logic_AutoA1Load()：
    ///   ShellPutX/Y → 左搬运X/Y   ShellPutZ → 左搬运Z2   ShellPutR → 左搬运电爪R
    ///   ShellOpen → 左搬运电爪   G2PutX/Y → 左搬运X/Y   G2PutZ → 左搬运Z3   G2PutR → 左搬运R3
    /// 用法：
    ///   · 点击列标题   → 对应轴移动到该参数位置（需确认）
    ///   · 点击"写入"  → 把轴当前位置填入该参数（需确认）
    ///   · 点击"保存"  → 全部数据写回参数对象并保存 ini
    ///   · 轴已到位时，对应列标题变绿
    /// </summary>
    public partial class Form_A1FeedPos : Form
    {
        #region 字段

        private readonly A1FeedPos _para = AStaionPos.A1Feed;
        private readonly Form_Main _mainForm;
       
        Form_DoublyCylOpe form_A1OpenCylinder;
        Form_AxisControlDefine form_AxisControlDefine;
        #endregion

        #region 构造

        public Form_A1FeedPos(Form_Main mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;
            MainData.UserLogSetForm += UseLevelSetForm;
        }

        public Form_A1FeedPos()
        {
            InitializeComponent();

            form_A1OpenCylinder = new Form_DoublyCylOpe(MainData.DCyl_左上料松夹,"A1左上料松夹");
            InitialCylForm(panel1, form_A1OpenCylinder);
            form_AxisControlDefine = new Form_AxisControlDefine(MainData.A1AxisArry);
            InitialAxisForm(panel2, form_AxisControlDefine);
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            MainData.UserLogSetForm += UseLevelSetForm;
        }

        private void InitialCylForm(Panel panel, Form_DoublyCylOpe FormCyl)
        {
            panel.Controls.Clear();
            FormCyl.TopLevel = false;
            FormCyl.Parent = this;
            panel.Controls.Add(FormCyl);
            FormCyl.Location = new Point(0, 0);
            FormCyl.Show();
        }

        private void InitialAxisForm(Panel panel, Form_AxisControlDefine FormCyl)
        {
            panel.Controls.Clear();
            FormCyl.TopLevel = false;
            FormCyl.Parent = this;
            panel.Controls.Add(FormCyl);
            FormCyl.Location = new Point(0, 0);
            FormCyl.Show();
        }

        public void UseLevelSetForm(int userLevel)
        {
            this.Enabled = userLevel == (int)User.UserLevelEnum.NotInit
                        || userLevel == (int)User.UserLevelEnum.EquipEngineer
                        || userLevel == (int)User.UserLevelEnum.Manager;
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

        #endregion

        #region UI 数据同步

        private void Form_A1FeedPos_Load(object sender, EventArgs e)
        {
            ShowParaToUI();
        }

        public void ShowParaToUI()
        {
            try
            {
                din_ShellPutX.Value = _para.ShellPutX;
                din_ShellPutY.Value = _para.ShellPutY;
                din_ShellPutZ.Value = _para.ShellPutZ;
                din_ShellPutR.Value = _para.ShellPutR;
                din_ShellOpen.Value = _para.ShellOpenPos;
                din_ShellClose.Value = _para.ShellClosePos;
                din_G2PutX.Value = _para.G2PutX;
                din_G2PutY.Value = _para.G2PutY;
                din_G2PutZ.Value = _para.G2PutZ;
                din_G2PutR.Value = _para.G2PutR;
            }
            catch (Exception ex)
            {
                _mainForm?.ShowMessage($"A1上料工位 参数显示出错：{ex.Message}", 0);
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
            RecordParamChange("A1上料工位—外壳放料X", _para.ShellPutX, (double)din_ShellPutX.Value,
                val => _para.ShellPutX = val);
            RecordParamChange("A1上料工位—外壳放料Y", _para.ShellPutY, (double)din_ShellPutY.Value,
                val => _para.ShellPutY = val);
            RecordParamChange("A1上料工位—外壳放料Z", _para.ShellPutZ, (double)din_ShellPutZ.Value,
                val => _para.ShellPutZ = val);
            RecordParamChange("A1上料工位—外壳放料R", _para.ShellPutR, (double)din_ShellPutR.Value,
                val => _para.ShellPutR = val);
            RecordParamChange("A1上料工位—夹爪打开", _para.ShellOpenPos, (double)din_ShellOpen.Value,
                val => _para.ShellOpenPos = val);
            RecordParamChange("A1上料工位—夹爪闭合", _para.ShellClosePos, (double)din_ShellClose.Value,
             val => _para.ShellClosePos = val);
            RecordParamChange("A1上料工位—G2上料X", _para.G2PutX, (double)din_G2PutX.Value,
                val => _para.G2PutX = val);
            RecordParamChange("A1上料工位—G2上料Y", _para.G2PutY, (double)din_G2PutY.Value,
                val => _para.G2PutY = val);
            RecordParamChange("A1上料工位—G2上料Z", _para.G2PutZ, (double)din_G2PutZ.Value,
                val => _para.G2PutZ = val);
            RecordParamChange("A1上料工位—G2上料R", _para.G2PutR, (double)din_G2PutR.Value,
                val => _para.G2PutR = val);
        }

        #endregion

        #region 通用移动 / 写入

        /// <summary>点击列标题：对应轴移动到该参数位置</summary>
        private void MoveTo(YKAxis axis, DevComponents.Editors.DoubleInput input, string desc)
        {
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

        #region 点击列标题移动轴（外壳上料）

        private void lbl_Header_ShellPutX_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftCarryX, din_ShellPutX, "外壳放料X");
        }

        private void lbl_Header_ShellPutY_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftCarryY, din_ShellPutY, "外壳放料Y");
        }

        private void lbl_Header_ShellPutZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftCarryZ2, din_ShellPutZ, "外壳放料Z");
        }

        private void lbl_Header_ShellPutR_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftCarryGripperR, din_ShellPutR, "外壳放料R");
        }

        private void lbl_Header_ShellOpen_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftCarryGripper, din_ShellOpen, "夹爪打开");
        }
        private void lbl_Header_ShellClose_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftCarryGripper, din_ShellClose, "夹爪闭合");
        }
        #endregion

        #region 点击列标题移动轴（G2镜头上料）

        private void lbl_Header_G2PutX_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftCarryX, din_G2PutX, "G2上料X");
        }

        private void lbl_Header_G2PutY_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftCarryY, din_G2PutY, "G2上料Y");
        }

        private void lbl_Header_G2PutZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftCarryZ3, din_G2PutZ, "G2上料Z");
        }

        private void lbl_Header_G2PutR_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftCarryR3, din_G2PutR, "G2上料R");
        }

        #endregion

        #region 获取当前位置（写入）

        private void bt_UpDate_ShellPutX_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_ShellPutX, MainData.LeftCarryX, "外壳放料X");
        }

        private void bt_UpDate_ShellPutY_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_ShellPutY, MainData.LeftCarryY, "外壳放料Y");
        }

        private void bt_UpDate_ShellPutZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_ShellPutZ, MainData.LeftCarryZ2, "外壳放料Z");
        }

        private void bt_UpDate_ShellPutR_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_ShellPutR, MainData.LeftCarryGripperR, "外壳放料R");
        }

        private void bt_UpDate_ShellOpen_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_ShellOpen, MainData.LeftCarryGripper, "夹爪打开");
        }
        private void bt_UpDate_ShellClose_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_ShellClose, MainData.LeftCarryGripper, "夹爪闭合");
        }
        private void bt_UpDate_G2PutX_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_G2PutX, MainData.LeftCarryX, "G2上料X");
        }

        private void bt_UpDate_G2PutY_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_G2PutY, MainData.LeftCarryY, "G2上料Y");
        }

        private void bt_UpDate_G2PutZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_G2PutZ, MainData.LeftCarryZ3, "G2上料Z");
        }

        private void bt_UpDate_G2PutR_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_G2PutR, MainData.LeftCarryR3, "G2上料R");
        }

        #endregion

        #region 状态刷新 / 保存

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {

                if (!MainData.MotionCard0.m_bInitOK) return;

                form_A1OpenCylinder.ShowStatue();

                lbl_Header_ShellPutX.BackColor = IsPositionMatched(MainData.LeftCarryX, (double)din_ShellPutX.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_ShellPutY.BackColor = IsPositionMatched(MainData.LeftCarryY, (double)din_ShellPutY.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_ShellPutZ.BackColor = IsPositionMatched(MainData.LeftCarryZ2, (double)din_ShellPutZ.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_ShellPutR.BackColor = IsPositionMatched(MainData.LeftCarryGripperR, (double)din_ShellPutR.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_ShellOpen.BackColor = IsPositionMatched(MainData.LeftCarryGripper, (double)din_ShellOpen.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_G2PutX.BackColor = IsPositionMatched(MainData.LeftCarryX, (double)din_G2PutX.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_G2PutY.BackColor = IsPositionMatched(MainData.LeftCarryY, (double)din_G2PutY.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_G2PutZ.BackColor = IsPositionMatched(MainData.LeftCarryZ3, (double)din_G2PutZ.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_G2PutR.BackColor = IsPositionMatched(MainData.LeftCarryR3, (double)din_G2PutR.Value) ? Color.LightGreen : Color.Transparent;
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
