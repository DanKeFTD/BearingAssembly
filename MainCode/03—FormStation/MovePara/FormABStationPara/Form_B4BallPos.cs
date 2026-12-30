using MotionCardDll.YK;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// B4装珠子工位 位置参数窗口（参数对象：BStaionPos.B4Ball）
    /// 轴对应关系取自自动流程代码中的 MoveAbsPosBaseAuto 调用：
    ///   珠子取料X(PickX) → RightBallX
    ///   珠子取料Z(PickZ) → RightBallZ
    ///   取料等待Z(WaitZ) → RightBallZ
    ///   珠子放料X(PutX) → RightBallX
    ///   珠子放料Z(PutZ) → RightBallZ
    ///   拍照避让X(FeedPhotoAvoidX) → RightBallX
    ///   组装检测X(CheckPhotoX) → RightBallX
    ///   组装检测Z(CheckPhotoZ) → RightBallZ
    ///   引导拍照X(GuidPhotoX) → RightBallX
    ///   引导拍照Z(GuidPhotoZ) → RightBallZ
    /// 用法：点击列标题移动轴 / 点击写入获取当前位置 / 点击保存写回参数并保存ini / 到位标题变绿
    /// </summary>
    public partial class Form_B4BallPos : Form
    {
        #region 字段

        private readonly B4BallPos _para = BStaionPos.B4Ball;
        private readonly Form_Main _mainForm;

        // 轴手动操作窗口（右上角 panel2）
        Form_AxisControlDefine form_AxisControlDefine;

        // 双头气缸操作窗口
        Form_DoublyCylOpe form_B4BallUpDownCylinder;

        #endregion

        #region 构造

        public Form_B4BallPos(Form_Main mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;
            MainData.UserLogSetForm += UseLevelSetForm;
        }

        public Form_B4BallPos()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;

            form_B4BallUpDownCylinder = new Form_DoublyCylOpe(MainData.DCyl_右供珠上下, "B4右供珠上下");
            InitialCylForm(tabPage_Cyl_B4, form_B4BallUpDownCylinder);
            form_AxisControlDefine = new Form_AxisControlDefine(MainData.B4AxisArry);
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

        private static double ToD(object cellValue)
        {
            double d;
            return cellValue != null && double.TryParse(cellValue.ToString(), out d) ? d : 0;
        }

        #endregion

        #region UI 数据同步

        private void Form_B4BallPos_Load(object sender, EventArgs e)
        {
            ShowParaToUI();
        }

        public void ShowParaToUI()
        {
            try
            {
                din_PickX.Value = _para.PickX;
                din_PickZ.Value = _para.PickZ;
                din_WaitZ.Value = _para.WaitZ;
                din_PutX.Value = _para.PutX;
                din_PutZ.Value = _para.PutZ;
                din_FeedPhotoAvoidX.Value = _para.FeedPhotoAvoidX;
                din_CheckPhotoX.Value = _para.CheckPhotoX;
                din_CheckPhotoZ.Value = _para.CheckPhotoZ;
                din_GuidPhotoX.Value = _para.GuidPhotoX;
                din_GuidPhotoZ.Value = _para.GuidPhotoZ;
            }
            catch (Exception ex)
            {
                _mainForm?.ShowMessage($"B4装珠子工位 参数显示出错：{ex.Message}", 0);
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
            RecordParamChange("B4装珠子工位—珠子取料X", _para.PickX, (double)din_PickX.Value,
                val => _para.PickX = val);
            RecordParamChange("B4装珠子工位—珠子取料Z", _para.PickZ, (double)din_PickZ.Value,
                val => _para.PickZ = val);
            RecordParamChange("B4装珠子工位—取料等待Z", _para.WaitZ, (double)din_WaitZ.Value,
                val => _para.WaitZ = val);
            RecordParamChange("B4装珠子工位—珠子放料X", _para.PutX, (double)din_PutX.Value,
                val => _para.PutX = val);
            RecordParamChange("B4装珠子工位—珠子放料Z", _para.PutZ, (double)din_PutZ.Value,
                val => _para.PutZ = val);
            RecordParamChange("B4装珠子工位—拍照避让X", _para.FeedPhotoAvoidX, (double)din_FeedPhotoAvoidX.Value,
                val => _para.FeedPhotoAvoidX = val);
            RecordParamChange("B4装珠子工位—组装检测X", _para.CheckPhotoX, (double)din_CheckPhotoX.Value,
                val => _para.CheckPhotoX = val);
            RecordParamChange("B4装珠子工位—组装检测Z", _para.CheckPhotoZ, (double)din_CheckPhotoZ.Value,
                val => _para.CheckPhotoZ = val);
            RecordParamChange("B4装珠子工位—引导拍照X", _para.GuidPhotoX, (double)din_GuidPhotoX.Value,
                val => _para.GuidPhotoX = val);
            RecordParamChange("B4装珠子工位—引导拍照Z", _para.GuidPhotoZ, (double)din_GuidPhotoZ.Value,
                val => _para.GuidPhotoZ = val);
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

        private void lbl_Header_PickX_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightBallX, din_PickX, "珠子取料X");
        }

        private void lbl_Header_PickZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightBallZ, din_PickZ, "珠子取料Z");
        }

        private void lbl_Header_WaitZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightBallZ, din_WaitZ, "取料等待Z");
        }

        private void lbl_Header_PutX_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightBallX, din_PutX, "珠子放料X");
        }

        private void lbl_Header_PutZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightBallZ, din_PutZ, "珠子放料Z");
        }

        private void lbl_Header_FeedPhotoAvoidX_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightBallX, din_FeedPhotoAvoidX, "拍照避让X");
        }

        private void lbl_Header_CheckPhotoX_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightBallX, din_CheckPhotoX, "组装检测X");
        }

        private void lbl_Header_CheckPhotoZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightBallZ, din_CheckPhotoZ, "组装检测Z");
        }

        private void lbl_Header_GuidPhotoX_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightBallX, din_GuidPhotoX, "引导拍照X");
        }

        private void lbl_Header_GuidPhotoZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightBallZ, din_GuidPhotoZ, "引导拍照Z");
        }

        #endregion

        #region 获取当前位置（写入）

        private void bt_UpDate_PickX_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PickX, MainData.RightBallX, "珠子取料X");
        }

        private void bt_UpDate_PickZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PickZ, MainData.RightBallZ, "珠子取料Z");
        }

        private void bt_UpDate_WaitZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_WaitZ, MainData.RightBallZ, "取料等待Z");
        }

        private void bt_UpDate_PutX_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PutX, MainData.RightBallX, "珠子放料X");
        }

        private void bt_UpDate_PutZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PutZ, MainData.RightBallZ, "珠子放料Z");
        }

        private void bt_UpDate_FeedPhotoAvoidX_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_FeedPhotoAvoidX, MainData.RightBallX, "拍照避让X");
        }

        private void bt_UpDate_CheckPhotoX_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_CheckPhotoX, MainData.RightBallX, "组装检测X");
        }

        private void bt_UpDate_CheckPhotoZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_CheckPhotoZ, MainData.RightBallZ, "组装检测Z");
        }

        private void bt_UpDate_GuidPhotoX_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_GuidPhotoX, MainData.RightBallX, "引导拍照X");
        }

        private void bt_UpDate_GuidPhotoZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_GuidPhotoZ, MainData.RightBallZ, "引导拍照Z");
        }

        #endregion

        #region 状态刷新 / 保存

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (!MainData.MotionCard0.m_bInitOK) return;
                form_B4BallUpDownCylinder.ShowStatue();

                lbl_Header_PickX.BackColor = IsPositionMatched(MainData.RightBallX, (double)din_PickX.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PickZ.BackColor = IsPositionMatched(MainData.RightBallZ, (double)din_PickZ.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_WaitZ.BackColor = IsPositionMatched(MainData.RightBallZ, (double)din_WaitZ.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PutX.BackColor = IsPositionMatched(MainData.RightBallX, (double)din_PutX.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PutZ.BackColor = IsPositionMatched(MainData.RightBallZ, (double)din_PutZ.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_FeedPhotoAvoidX.BackColor = IsPositionMatched(MainData.RightBallX, (double)din_FeedPhotoAvoidX.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_CheckPhotoX.BackColor = IsPositionMatched(MainData.RightBallX, (double)din_CheckPhotoX.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_CheckPhotoZ.BackColor = IsPositionMatched(MainData.RightBallZ, (double)din_CheckPhotoZ.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_GuidPhotoX.BackColor = IsPositionMatched(MainData.RightBallX, (double)din_GuidPhotoX.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_GuidPhotoZ.BackColor = IsPositionMatched(MainData.RightBallZ, (double)din_GuidPhotoZ.Value) ? Color.LightGreen : Color.Transparent;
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
