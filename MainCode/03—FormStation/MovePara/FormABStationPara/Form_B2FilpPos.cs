using MotionCardDll.YK;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// B2翻转工位 位置参数窗口（参数对象：BStaionPos.B2Filp）
    /// 轴对应关系取自自动流程代码中的 MoveAbsPosBaseAuto 调用：
    ///   待料Z(WaitZ) → RightBackCoverFlipZ
    ///   接料Z(GetMatZ) → RightBackCoverFlipZ
    ///   放料Z(PutZ) → RightBackCoverFlipZ
    ///   气缸延时S(CylDelay) → 无（仅可编辑）
    /// 用法：点击列标题移动轴 / 点击写入获取当前位置 / 点击保存写回参数并保存ini / 到位标题变绿
    /// </summary>
    public partial class Form_B2FilpPos : Form
    {
        #region 字段

        private readonly B2FilpPos _para = BStaionPos.B2Filp;
        private readonly Form_Main _mainForm;

        // 轴手动操作窗口（右上角 panel2）
        Form_AxisControlDefine form_AxisControlDefine;

        // 双头气缸操作窗口
        Form_DoublyCylOpe form_B2FilpClampCylinder;
        Form_DoublyCylOpe form_B2FilpAdvanceCylinder;
        Form_DoublyCylOpe form_B2FilpUpDownCylinder;
        Form_DoublyCylOpe form_B2FilpRotateCylinder;

        #endregion

        #region 构造

        public Form_B2FilpPos(Form_Main mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;
            MainData.UserLogSetForm += UseLevelSetForm;
        }

        public Form_B2FilpPos()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;

            form_B2FilpClampCylinder = new Form_DoublyCylOpe(MainData.DCyl_右后盖翻转松夹, "B2右后盖翻转松夹");
            InitialCylForm(tabPage_Cyl_B2_1, form_B2FilpClampCylinder);
            form_B2FilpAdvanceCylinder = new Form_DoublyCylOpe(MainData.DCyl_右后盖翻转进退, "B2右后盖翻转进退");
            InitialCylForm(tabPage_Cyl_B2_2, form_B2FilpAdvanceCylinder);
            form_B2FilpUpDownCylinder = new Form_DoublyCylOpe(MainData.DCyl_右后盖翻转上下, "B2右后盖翻转上下");
            InitialCylForm(tabPage_Cyl_B2_3, form_B2FilpUpDownCylinder);
            form_B2FilpRotateCylinder = new Form_DoublyCylOpe(MainData.DCyl_右后盖翻转旋转, "B2右后盖翻转旋转");
            InitialCylForm(tabPage_Cyl_B2_4, form_B2FilpRotateCylinder);
            form_AxisControlDefine = new Form_AxisControlDefine(MainData.B2AxisArry);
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

        private void Form_B2FilpPos_Load(object sender, EventArgs e)
        {
            ShowParaToUI();
        }

        public void ShowParaToUI()
        {
            try
            {
                din_WaitZ.Value = _para.WaitZ;
                din_GetMatZ.Value = _para.GetMatZ;
                din_PutZ.Value = _para.PutZ;
                din_CylDelay.Value = _para.CylDelay;
            }
            catch (Exception ex)
            {
                _mainForm?.ShowMessage($"B2翻转工位 参数显示出错：{ex.Message}", 0);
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
            RecordParamChange("B2翻转工位—待料Z", _para.WaitZ, (double)din_WaitZ.Value,
                val => _para.WaitZ = val);
            RecordParamChange("B2翻转工位—接料Z", _para.GetMatZ, (double)din_GetMatZ.Value,
                val => _para.GetMatZ = val);
            RecordParamChange("B2翻转工位—放料Z", _para.PutZ, (double)din_PutZ.Value,
                val => _para.PutZ = val);
            RecordParamChange("B2翻转工位—气缸延时S", _para.CylDelay, (double)din_CylDelay.Value,
                val => _para.CylDelay = val);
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

        private void lbl_Header_WaitZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightBackCoverFlipZ, din_WaitZ, "待料Z");
        }

        private void lbl_Header_GetMatZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightBackCoverFlipZ, din_GetMatZ, "接料Z");
        }

        private void lbl_Header_PutZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightBackCoverFlipZ, din_PutZ, "放料Z");
        }

        private void lbl_Header_CylDelay_Click(object sender, EventArgs e)
        {
            MoveTo(null, din_CylDelay, "气缸延时S");
        }

        #endregion

        #region 获取当前位置（写入）

        private void bt_UpDate_WaitZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_WaitZ, MainData.RightBackCoverFlipZ, "待料Z");
        }

        private void bt_UpDate_GetMatZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_GetMatZ, MainData.RightBackCoverFlipZ, "接料Z");
        }

        private void bt_UpDate_PutZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PutZ, MainData.RightBackCoverFlipZ, "放料Z");
        }

        #endregion

        #region 状态刷新 / 保存

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (!MainData.MotionCard0.m_bInitOK) return;
                form_B2FilpClampCylinder.ShowStatue();
                form_B2FilpAdvanceCylinder.ShowStatue();
                form_B2FilpUpDownCylinder.ShowStatue();
                form_B2FilpRotateCylinder.ShowStatue();

                lbl_Header_WaitZ.BackColor = IsPositionMatched(MainData.RightBackCoverFlipZ, (double)din_WaitZ.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_GetMatZ.BackColor = IsPositionMatched(MainData.RightBackCoverFlipZ, (double)din_GetMatZ.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PutZ.BackColor = IsPositionMatched(MainData.RightBackCoverFlipZ, (double)din_PutZ.Value) ? Color.LightGreen : Color.Transparent;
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
