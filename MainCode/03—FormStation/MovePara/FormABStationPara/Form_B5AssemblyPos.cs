using MotionCardDll.YK;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// B5组装底盖工位 位置参数窗口（参数对象：BStaionPos.B5Assembly）
    /// 轴对应关系取自自动流程代码中的 MoveAbsPosBaseAuto 调用：
    ///   等待Z(WaitZ) → RightAssembleZ
    ///   底盖取料X(CapPickX) → RightAssembleX
    ///   底盖取料Y(CapPickY) → RightAssembleY
    ///   底盖取料R(CapPickR) → RightAssembleR
    ///   底盖取料Z(CapPickZ) → RightAssembleZ
    ///   上方拍照X(UpPhotoX) → RightAssembleX
    ///   上方拍照Y(UpPhotoY) → RightAssembleY
    ///   上方拍照Z(UpPhotoZ) → RightAssembleZ
    ///   下方拍照X(DownPhotoX) → RightAssembleX
    ///   下方拍照Y(DownPhotoY) → RightAssembleY
    ///   下方拍照R(DownPhotoR) → RightAssembleR
    ///   下方拍照Z(DownPhotoZ) → RightAssembleZ
    ///   放料X(PutX) → RightAssembleX
    ///   放料Y(PutY) → RightAssembleY
    ///   放料Z(PutZ) → RightAssembleZ
    ///   放料R(PutR) → RightAssembleR
    /// 用法：点击列标题移动轴 / 点击写入获取当前位置 / 点击保存写回参数并保存ini / 到位标题变绿
    /// </summary>
    public partial class Form_B5AssemblyPos : Form
    {
        #region 字段

        private readonly B5AssemblyPos _para = BStaionPos.B5Assembly;
        private readonly Form_Main _mainForm;

        // 轴手动操作窗口（右上角 panel2）
        Form_AxisControlDefine form_AxisControlDefine;

        // 双头气缸操作窗口
        Form_DoublyCylOpe form_B5AsmClampCylinder;
        Form_DoublyCylOpe form_B5AsmLiftCylinder;
        Form_DoublyCylOpe form_B5AsmCoverClampCylinder;

        #endregion

        #region 构造

        public Form_B5AssemblyPos(Form_Main mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;

            MainData.UserLogSetForm += UseLevelSetForm;
        }

        public Form_B5AssemblyPos()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;

            form_B5AsmClampCylinder = new Form_DoublyCylOpe(MainData.DCyl_右组装松夹, "B5右组装松夹");
            InitialCylForm(tabPage_Cyl_B5_1, form_B5AsmClampCylinder);
            form_B5AsmLiftCylinder = new Form_DoublyCylOpe(MainData.DCyl_右组装顶升, "B5右组装顶升");
            InitialCylForm(tabPage_Cyl_B5_2, form_B5AsmLiftCylinder);
            form_B5AsmCoverClampCylinder = new Form_DoublyCylOpe(MainData.DCyl_右组装后盖松夹, "B5右组装后盖松夹");
            InitialCylForm(tabPage_Cyl_B5_3, form_B5AsmCoverClampCylinder);
            form_AxisControlDefine = new Form_AxisControlDefine(MainData.B5AxisArry);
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

        private void Form_B5AssemblyPos_Load(object sender, EventArgs e)
        {
            ShowParaToUI();
        }

        public void ShowParaToUI()
        {
            try
            {
                din_WaitZ.Value = _para.WaitZ;
                din_CapPickX.Value = _para.CapPickX;
                din_CapPickY.Value = _para.CapPickY;
                din_CapPickR.Value = _para.CapPickR;
                din_CapPickZ.Value = _para.CapPickZ;
                din_UpPhotoX.Value = _para.UpPhotoX;
                din_UpPhotoY.Value = _para.UpPhotoY;
                din_UpPhotoZ.Value = _para.UpPhotoZ;
                din_DownPhotoX.Value = _para.DownPhotoX;
                din_DownPhotoY.Value = _para.DownPhotoY;
                din_DownPhotoR.Value = _para.DownPhotoR;
                din_DownPhotoZ.Value = _para.DownPhotoZ;
                din_PutX.Value = _para.PutOffsetX;
                din_PutY.Value = _para.PutOffsetY;
                din_PutZ.Value = _para.PutZ;
                din_PutR.Value = _para.PutOffsetR;
            }
            catch (Exception ex)
            {
                _mainForm?.ShowMessage($"B5组装底盖工位 参数显示出错：{ex.Message}", 0);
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
            RecordParamChange("B5组装底盖工位—等待Z", _para.WaitZ, (double)din_WaitZ.Value,
                val => _para.WaitZ = val);
            RecordParamChange("B5组装底盖工位—底盖取料X", _para.CapPickX, (double)din_CapPickX.Value,
                val => _para.CapPickX = val);
            RecordParamChange("B5组装底盖工位—底盖取料Y", _para.CapPickY, (double)din_CapPickY.Value,
                val => _para.CapPickY = val);
            RecordParamChange("B5组装底盖工位—底盖取料R", _para.CapPickR, (double)din_CapPickR.Value,
                val => _para.CapPickR = val);
            RecordParamChange("B5组装底盖工位—底盖取料Z", _para.CapPickZ, (double)din_CapPickZ.Value,
                val => _para.CapPickZ = val);
            RecordParamChange("B5组装底盖工位—上方拍照X", _para.UpPhotoX, (double)din_UpPhotoX.Value,
                val => _para.UpPhotoX = val);
            RecordParamChange("B5组装底盖工位—上方拍照Y", _para.UpPhotoY, (double)din_UpPhotoY.Value,
                val => _para.UpPhotoY = val);
            RecordParamChange("B5组装底盖工位—上方拍照Z", _para.UpPhotoZ, (double)din_UpPhotoZ.Value,
                val => _para.UpPhotoZ = val);
            RecordParamChange("B5组装底盖工位—下方拍照X", _para.DownPhotoX, (double)din_DownPhotoX.Value,
                val => _para.DownPhotoX = val);
            RecordParamChange("B5组装底盖工位—下方拍照Y", _para.DownPhotoY, (double)din_DownPhotoY.Value,
                val => _para.DownPhotoY = val);
            RecordParamChange("B5组装底盖工位—下方拍照R", _para.DownPhotoR, (double)din_DownPhotoR.Value,
                val => _para.DownPhotoR = val);
            RecordParamChange("B5组装底盖工位—下方拍照Z", _para.DownPhotoZ, (double)din_DownPhotoZ.Value,
                val => _para.DownPhotoZ = val);
            RecordParamChange("B5组装底盖工位—放料补偿X", _para.PutOffsetX, (double)din_PutX.Value,
                val => _para.PutOffsetX = val);
            RecordParamChange("B5组装底盖工位—放料补偿Y", _para.PutOffsetY, (double)din_PutY.Value,
                val => _para.PutOffsetY = val);
            RecordParamChange("B5组装底盖工位—放料Z", _para.PutZ, (double)din_PutZ.Value,
                val => _para.PutZ = val);
            RecordParamChange("B5组装底盖工位—放料补偿R", _para.PutOffsetR, (double)din_PutR.Value,
                val => _para.PutOffsetR = val);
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
            MoveTo(MainData.RightAssembleZ, din_WaitZ, "等待Z");
        }

        private void lbl_Header_CapPickX_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightAssembleX, din_CapPickX, "底盖取料X");
        }

        private void lbl_Header_CapPickY_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightAssembleY, din_CapPickY, "底盖取料Y");
        }

        private void lbl_Header_CapPickR_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightAssembleR, din_CapPickR, "底盖取料R");
        }

        private void lbl_Header_CapPickZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightAssembleZ, din_CapPickZ, "底盖取料Z");
        }

        private void lbl_Header_UpPhotoX_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightAssembleX, din_UpPhotoX, "上方拍照X");
        }

        private void lbl_Header_UpPhotoY_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightAssembleY, din_UpPhotoY, "上方拍照Y");
        }

        private void lbl_Header_UpPhotoZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightAssembleZ, din_UpPhotoZ, "上方拍照Z");
        }

        private void lbl_Header_DownPhotoX_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightAssembleX, din_DownPhotoX, "下方拍照X");
        }

        private void lbl_Header_DownPhotoY_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightAssembleY, din_DownPhotoY, "下方拍照Y");
        }

        private void lbl_Header_DownPhotoR_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightAssembleR, din_DownPhotoR, "下方拍照R");
        }

        private void lbl_Header_DownPhotoZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightAssembleZ, din_DownPhotoZ, "下方拍照Z");
        }

        private void lbl_Header_PutX_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightAssembleX, din_PutX, "放料X");
        }

        private void lbl_Header_PutY_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightAssembleY, din_PutY, "放料Y");
        }

        private void lbl_Header_PutZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightAssembleZ, din_PutZ, "放料Z");
        }

        private void lbl_Header_PutR_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.RightAssembleR, din_PutR, "放料R");
        }

        #endregion

        #region 获取当前位置（写入）

        private void bt_UpDate_WaitZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_WaitZ, MainData.RightAssembleZ, "等待Z");
        }

        private void bt_UpDate_CapPickX_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_CapPickX, MainData.RightAssembleX, "底盖取料X");
        }

        private void bt_UpDate_CapPickY_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_CapPickY, MainData.RightAssembleY, "底盖取料Y");
        }

        private void bt_UpDate_CapPickR_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_CapPickR, MainData.RightAssembleR, "底盖取料R");
        }

        private void bt_UpDate_CapPickZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_CapPickZ, MainData.RightAssembleZ, "底盖取料Z");
        }

        private void bt_UpDate_UpPhotoX_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_UpPhotoX, MainData.RightAssembleX, "上方拍照X");
        }

        private void bt_UpDate_UpPhotoY_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_UpPhotoY, MainData.RightAssembleY, "上方拍照Y");
        }

        private void bt_UpDate_UpPhotoZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_UpPhotoZ, MainData.RightAssembleZ, "上方拍照Z");
        }

        private void bt_UpDate_DownPhotoX_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_DownPhotoX, MainData.RightAssembleX, "下方拍照X");
        }

        private void bt_UpDate_DownPhotoY_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_DownPhotoY, MainData.RightAssembleY, "下方拍照Y");
        }

        private void bt_UpDate_DownPhotoR_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_DownPhotoR, MainData.RightAssembleR, "下方拍照R");
        }

        private void bt_UpDate_DownPhotoZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_DownPhotoZ, MainData.RightAssembleZ, "下方拍照Z");
        }

        private void bt_UpDate_PutX_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PutX, MainData.RightAssembleX, "放料X");
        }

        private void bt_UpDate_PutY_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PutY, MainData.RightAssembleY, "放料Y");
        }

        private void bt_UpDate_PutZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PutZ, MainData.RightAssembleZ, "放料Z");
        }

        private void bt_UpDate_PutR_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PutR, MainData.RightAssembleR, "放料R");
        }

        #endregion

        #region 状态刷新 / 保存

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (!MainData.MotionCard0.m_bInitOK) return;
                form_B5AsmClampCylinder.ShowStatue();
                form_B5AsmLiftCylinder.ShowStatue();
                form_B5AsmCoverClampCylinder.ShowStatue();

                lbl_Header_WaitZ.BackColor = IsPositionMatched(MainData.RightAssembleZ, (double)din_WaitZ.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_CapPickX.BackColor = IsPositionMatched(MainData.RightAssembleX, (double)din_CapPickX.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_CapPickY.BackColor = IsPositionMatched(MainData.RightAssembleY, (double)din_CapPickY.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_CapPickR.BackColor = IsPositionMatched(MainData.RightAssembleR, (double)din_CapPickR.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_CapPickZ.BackColor = IsPositionMatched(MainData.RightAssembleZ, (double)din_CapPickZ.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_UpPhotoX.BackColor = IsPositionMatched(MainData.RightAssembleX, (double)din_UpPhotoX.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_UpPhotoY.BackColor = IsPositionMatched(MainData.RightAssembleY, (double)din_UpPhotoY.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_UpPhotoZ.BackColor = IsPositionMatched(MainData.RightAssembleZ, (double)din_UpPhotoZ.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_DownPhotoX.BackColor = IsPositionMatched(MainData.RightAssembleX, (double)din_DownPhotoX.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_DownPhotoY.BackColor = IsPositionMatched(MainData.RightAssembleY, (double)din_DownPhotoY.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_DownPhotoR.BackColor = IsPositionMatched(MainData.RightAssembleR, (double)din_DownPhotoR.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_DownPhotoZ.BackColor = IsPositionMatched(MainData.RightAssembleZ, (double)din_DownPhotoZ.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PutX.BackColor = IsPositionMatched(MainData.RightAssembleX, (double)din_PutX.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PutY.BackColor = IsPositionMatched(MainData.RightAssembleY, (double)din_PutY.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PutZ.BackColor = IsPositionMatched(MainData.RightAssembleZ, (double)din_PutZ.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PutR.BackColor = IsPositionMatched(MainData.RightAssembleR, (double)din_PutR.Value) ? Color.LightGreen : Color.Transparent;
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
