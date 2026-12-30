using MotionCardDll.YK;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// A5组装镜头工位 位置参数窗口（参数对象：AStaionPos.A5Lens）
    /// 轴对应关系取自自动流程代码中的 MoveAbsPosBaseAuto 调用：
    /// 用法：点击列标题移动轴 / 点击写入获取当前位置 / 点击保存写回参数并保存ini / 到位标题变绿
    /// </summary>
    public partial class Form_A5LensPos : Form
    {
        #region 字段

        private readonly A5LensPos _para = AStaionPos.A5Lens;
        private readonly Form_Main _mainForm;

        // 轴手动操作窗口（右上角 panel2）
        Form_AxisControlDefine form_AxisControlDefine;

        // 双头气缸操作窗口
        Form_DoublyCylOpe form_A5AsmRotateCylinder;
        Form_DoublyCylOpe form_A5AsmClampCylinder;

        #endregion

        #region 构造

        public Form_A5LensPos(Form_Main mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;

            MainData.UserLogSetForm += UseLevelSetForm;
        }

        public Form_A5LensPos()
        {
            InitializeComponent();
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;

            form_A5AsmRotateCylinder = new Form_DoublyCylOpe(MainData.DCyl_左组装旋转, "A5左组装旋转");
            InitialCylForm(tabPage_Cyl_A5_1, form_A5AsmRotateCylinder);
            form_A5AsmClampCylinder = new Form_DoublyCylOpe(MainData.DCyl_左组装松夹, "A5左组装松夹");
            InitialCylForm(tabPage_Cyl_A5_2, form_A5AsmClampCylinder);
            form_AxisControlDefine = new Form_AxisControlDefine(MainData.A5AxisArry);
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

        private static double ToD(object cellValue)
        {
            double d;
            return cellValue != null && double.TryParse(cellValue.ToString(), out d) ? d : 0;
        }

        #endregion

        #region UI 数据同步

        private void Form_A5LensPos_Load(object sender, EventArgs e)
        {
            ShowParaToUI();
        }

        public void ShowParaToUI()
        {
            try
            {
                din_PickX.Value = _para.PickX;
                din_PickWaitY.Value = _para.PickWaitY;
                din_PickY.Value = _para.PickY;
                din_PickZ.Value = _para.PickZ;
                din_WaitZ.Value = _para.WaitZ;
                din_UpPhotoX.Value = _para.UpPhotoX;
                din_UpPhotoY.Value = _para.UpPhotoY;
                din_UpPhotoZ.Value = _para.UpPhotoZ;
                din_DownPhotoX.Value = _para.DownPhotoX;
                din_DownPhotoY.Value = _para.DownPhotoY;
                din_DownPhotoZ.Value = _para.DownPhotoZ;
                din_PutX.Value = _para.PutOffsetX;
                din_PutY.Value = _para.PutOffsetY;
                din_PutZ.Value = _para.PutZ;
            }
            catch (Exception ex)
            {
                _mainForm?.ShowMessage($"A5组装镜头工位 参数显示出错：{ex.Message}", 0);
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
            RecordParamChange("A5组装镜头工位—取料X", _para.PickX, (double)din_PickX.Value,
                val => _para.PickX = val);
            RecordParamChange("A5组装镜头工位—取料等待Y", _para.PickWaitY, (double)din_PickWaitY.Value,
                val => _para.PickWaitY = val);
            RecordParamChange("A5组装镜头工位—取料Y", _para.PickY, (double)din_PickY.Value,
                val => _para.PickY = val);
            RecordParamChange("A5组装镜头工位—取料Z", _para.PickZ, (double)din_PickZ.Value,
                val => _para.PickZ = val);
            RecordParamChange("A5组装镜头工位—取料等待Z", _para.WaitZ, (double)din_WaitZ.Value,
                val => _para.WaitZ = val);
            RecordParamChange("A5组装镜头工位—上方拍照X", _para.UpPhotoX, (double)din_UpPhotoX.Value,
                val => _para.UpPhotoX = val);
            RecordParamChange("A5组装镜头工位—上方拍照Y", _para.UpPhotoY, (double)din_UpPhotoY.Value,
                val => _para.UpPhotoY = val);
            RecordParamChange("A5组装镜头工位—上方拍照Z", _para.UpPhotoZ, (double)din_UpPhotoZ.Value,
                val => _para.UpPhotoZ = val);
            RecordParamChange("A5组装镜头工位—下方拍照X", _para.DownPhotoX, (double)din_DownPhotoX.Value,
                val => _para.DownPhotoX = val);
            RecordParamChange("A5组装镜头工位—下方拍照Y", _para.DownPhotoY, (double)din_DownPhotoY.Value,
                val => _para.DownPhotoY = val);
            RecordParamChange("A5组装镜头工位—下方拍照Z", _para.DownPhotoZ, (double)din_DownPhotoZ.Value,
                val => _para.DownPhotoZ = val);
            RecordParamChange("A5组装镜头工位—放料补偿X", _para.PutOffsetX, (double)din_PutX.Value,
                val => _para.PutOffsetX = val);
            RecordParamChange("A5组装镜头工位—放料补偿Y", _para.PutOffsetY, (double)din_PutY.Value,
                val => _para.PutOffsetY = val);
            RecordParamChange("A5组装镜头工位—放料Z", _para.PutZ, (double)din_PutZ.Value,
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
            MoveTo(MainData.LeftAssembleX, din_PickX, "取料X");
        }

        private void lbl_Header_PickWaitY_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftAssembleY, din_PickWaitY, "取料等待Y");
        }

        private void lbl_Header_PickY_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftAssembleY, din_PickY, "取料Y");
        }

        private void lbl_Header_PickZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftAssembleZ, din_PickZ, "取料Z");
        }

        private void lbl_Header_WaitZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftAssembleZ, din_WaitZ, "取料等待Z");
        }

        private void lbl_Header_UpPhotoX_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftAssembleX, din_UpPhotoX, "上方拍照X");
        }

        private void lbl_Header_UpPhotoY_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftAssembleY, din_UpPhotoY, "上方拍照Y");
        }

        private void lbl_Header_UpPhotoZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftAssembleZ, din_UpPhotoZ, "上方拍照Z");
        }

        private void lbl_Header_DownPhotoX_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftAssembleX, din_DownPhotoX, "下方拍照X");
        }

        private void lbl_Header_DownPhotoY_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftAssembleY, din_DownPhotoY, "下方拍照Y");
        }

        private void lbl_Header_DownPhotoZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftAssembleZ, din_DownPhotoZ, "下方拍照Z");
        }

        private void lbl_Header_PutX_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftAssembleX, din_PutX, "放料X");
        }

        private void lbl_Header_PutY_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftAssembleY, din_PutY, "放料Y");
        }

        private void lbl_Header_PutZ_Click(object sender, EventArgs e)
        {
            MoveTo(MainData.LeftAssembleZ, din_PutZ, "放料Z");
        }

        #endregion

        #region 获取当前位置（写入）

        private void bt_UpDate_PickX_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PickX, MainData.LeftAssembleX, "取料X");
        }

        private void bt_UpDate_PickWaitY_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PickWaitY, MainData.LeftAssembleY, "取料等待Y");
        }

        private void bt_UpDate_PickY_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PickY, MainData.LeftAssembleY, "取料Y");
        }

        private void bt_UpDate_PickZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PickZ, MainData.LeftAssembleZ, "取料Z");
        }

        private void bt_UpDate_WaitZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_WaitZ, MainData.LeftAssembleZ, "取料等待Z");
        }

        private void bt_UpDate_UpPhotoX_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_UpPhotoX, MainData.LeftAssembleX, "上方拍照X");
        }

        private void bt_UpDate_UpPhotoY_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_UpPhotoY, MainData.LeftAssembleY, "上方拍照Y");
        }

        private void bt_UpDate_UpPhotoZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_UpPhotoZ, MainData.LeftAssembleZ, "上方拍照Z");
        }

        private void bt_UpDate_DownPhotoX_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_DownPhotoX, MainData.LeftAssembleX, "下方拍照X");
        }

        private void bt_UpDate_DownPhotoY_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_DownPhotoY, MainData.LeftAssembleY, "下方拍照Y");
        }

        private void bt_UpDate_DownPhotoZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_DownPhotoZ, MainData.LeftAssembleZ, "下方拍照Z");
        }

        private void bt_UpDate_PutX_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PutX, MainData.LeftAssembleX, "放料X");
        }

        private void bt_UpDate_PutY_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PutY, MainData.LeftAssembleY, "放料Y");
        }

        private void bt_UpDate_PutZ_Click(object sender, EventArgs e)
        {
            UpdateFromAxis(din_PutZ, MainData.LeftAssembleZ, "放料Z");
        }

        #endregion

        #region 状态刷新 / 保存

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (!MainData.MotionCard0.m_bInitOK) return;
                form_A5AsmRotateCylinder.ShowStatue();
                form_A5AsmClampCylinder.ShowStatue();

                lbl_Header_PickX.BackColor = IsPositionMatched(MainData.LeftAssembleX, (double)din_PickX.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PickWaitY.BackColor = IsPositionMatched(MainData.LeftAssembleY, (double)din_PickWaitY.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PickY.BackColor = IsPositionMatched(MainData.LeftAssembleY, (double)din_PickY.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PickZ.BackColor = IsPositionMatched(MainData.LeftAssembleZ, (double)din_PickZ.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_WaitZ.BackColor = IsPositionMatched(MainData.LeftAssembleZ, (double)din_WaitZ.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_UpPhotoX.BackColor = IsPositionMatched(MainData.LeftAssembleX, (double)din_UpPhotoX.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_UpPhotoY.BackColor = IsPositionMatched(MainData.LeftAssembleY, (double)din_UpPhotoY.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_UpPhotoZ.BackColor = IsPositionMatched(MainData.LeftAssembleZ, (double)din_UpPhotoZ.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_DownPhotoX.BackColor = IsPositionMatched(MainData.LeftAssembleX, (double)din_DownPhotoX.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_DownPhotoY.BackColor = IsPositionMatched(MainData.LeftAssembleY, (double)din_DownPhotoY.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_DownPhotoZ.BackColor = IsPositionMatched(MainData.LeftAssembleZ, (double)din_DownPhotoZ.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PutX.BackColor = IsPositionMatched(MainData.LeftAssembleX, (double)din_PutX.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PutY.BackColor = IsPositionMatched(MainData.LeftAssembleY, (double)din_PutY.Value) ? Color.LightGreen : Color.Transparent;
                lbl_Header_PutZ.BackColor = IsPositionMatched(MainData.LeftAssembleZ, (double)din_PutZ.Value) ? Color.LightGreen : Color.Transparent;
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
