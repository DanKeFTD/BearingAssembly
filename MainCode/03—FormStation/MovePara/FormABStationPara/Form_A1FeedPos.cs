using MotionCardDll.YK;
using System;
using System.Collections.Generic;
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
            InitAxisBinding();   //===== 2026-12-29 新增：取放料 A 侧参数表绑定 =====
            MainData.UserLogSetForm += UseLevelSetForm;
        }

        public Form_A1FeedPos()
        {
            InitializeComponent();
            InitAxisBinding();   //===== 2026-12-29 新增：取放料 A 侧参数表绑定 =====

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

                //===== 2026-12-29 新增：取放料 A 侧参数（PickPutPara.ini [APickPutPara]，原 Form_PickPutPara 页 A 侧三张表）=====
                APickPutPara.EnsureArrays();
                dinA_外壳取料Z.Value = APickPutPara.PickShellZ;
                dinA_G2取料Z.Value = APickPutPara.PickG2Z;
                dinA_G3取料Z.Value = APickPutPara.PickG3Z;
                dinA_外壳取料R.Value = APickPutPara.PickShellR;
                dinA_G2取料R.Value = APickPutPara.PickG2R;
                dinA_G3取料R.Value = APickPutPara.PickG3R;
                //上料三吸头的下相机拍照位（下标 0~2 = 夹爪 / G2吸头 / G3吸头），X/Y 取自旋转中心页，这里只设 Z/R
                dinFeed1Z.Value = APickPutPara.FeedDownPhotoZ[0];
                dinFeed1R.Value = APickPutPara.FeedDownPhotoR[0];
                dinFeed2Z.Value = APickPutPara.FeedDownPhotoZ[1];
                dinFeed2R.Value = APickPutPara.FeedDownPhotoR[1];
                dinFeed3Z.Value = APickPutPara.FeedDownPhotoZ[2];
                dinFeed3R.Value = APickPutPara.FeedDownPhotoR[2];
                //上料扫码位（下标 0~2 = 夹爪 / G2吸头 / G3吸头）
                dinFeedScan1X.Value = APickPutPara.FeedScanX[0];
                dinFeedScan1Y.Value = APickPutPara.FeedScanY[0];
                dinFeedScan1Z.Value = APickPutPara.FeedScanZ[0];
                dinFeedScan2X.Value = APickPutPara.FeedScanX[1];
                dinFeedScan2Y.Value = APickPutPara.FeedScanY[1];
                dinFeedScan2Z.Value = APickPutPara.FeedScanZ[1];
                dinFeedScan3X.Value = APickPutPara.FeedScanX[2];
                dinFeedScan3Y.Value = APickPutPara.FeedScanY[2];
                dinFeedScan3Z.Value = APickPutPara.FeedScanZ[2];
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

            //===== 2026-12-29 新增：取放料 A 侧参数（PickPutPara.ini [APickPutPara]）写回静态参数（有变化才记修改记录）=====
            APickPutPara.EnsureArrays();
            RecordParamChange("取放料—外壳取料Z", APickPutPara.PickShellZ, (double)dinA_外壳取料Z.Value,
                val => APickPutPara.PickShellZ = val);
            RecordParamChange("取放料—G2取料Z", APickPutPara.PickG2Z, (double)dinA_G2取料Z.Value,
                val => APickPutPara.PickG2Z = val);
            RecordParamChange("取放料—G3取料Z", APickPutPara.PickG3Z, (double)dinA_G3取料Z.Value,
                val => APickPutPara.PickG3Z = val);
            RecordParamChange("取放料—外壳取料R", APickPutPara.PickShellR, (double)dinA_外壳取料R.Value,
                val => APickPutPara.PickShellR = val);
            RecordParamChange("取放料—G2取料R", APickPutPara.PickG2R, (double)dinA_G2取料R.Value,
                val => APickPutPara.PickG2R = val);
            RecordParamChange("取放料—G3取料R", APickPutPara.PickG3R, (double)dinA_G3取料R.Value,
                val => APickPutPara.PickG3R = val);

            //上料三吸头下相机拍照位（拍照Z / 拍照R）
            RecordArrayChange("取放料—上料夹爪拍照Z", APickPutPara.FeedDownPhotoZ, 0, (double)dinFeed1Z.Value);
            RecordArrayChange("取放料—上料夹爪拍照R", APickPutPara.FeedDownPhotoR, 0, (double)dinFeed1R.Value);
            RecordArrayChange("取放料—上料G2吸头拍照Z", APickPutPara.FeedDownPhotoZ, 1, (double)dinFeed2Z.Value);
            RecordArrayChange("取放料—上料G2吸头拍照R", APickPutPara.FeedDownPhotoR, 1, (double)dinFeed2R.Value);
            RecordArrayChange("取放料—上料G3吸头拍照Z", APickPutPara.FeedDownPhotoZ, 2, (double)dinFeed3Z.Value);
            RecordArrayChange("取放料—上料G3吸头拍照R", APickPutPara.FeedDownPhotoR, 2, (double)dinFeed3R.Value);

            //上料扫码位（X / Y / Z）
            RecordArrayChange("取放料—上料夹爪扫码X", APickPutPara.FeedScanX, 0, (double)dinFeedScan1X.Value);
            RecordArrayChange("取放料—上料夹爪扫码Y", APickPutPara.FeedScanY, 0, (double)dinFeedScan1Y.Value);
            RecordArrayChange("取放料—上料夹爪扫码Z", APickPutPara.FeedScanZ, 0, (double)dinFeedScan1Z.Value);
            RecordArrayChange("取放料—上料G2吸头扫码X", APickPutPara.FeedScanX, 1, (double)dinFeedScan2X.Value);
            RecordArrayChange("取放料—上料G2吸头扫码Y", APickPutPara.FeedScanY, 1, (double)dinFeedScan2Y.Value);
            RecordArrayChange("取放料—上料G2吸头扫码Z", APickPutPara.FeedScanZ, 1, (double)dinFeedScan2Z.Value);
            RecordArrayChange("取放料—上料G3吸头扫码X", APickPutPara.FeedScanX, 2, (double)dinFeedScan3X.Value);
            RecordArrayChange("取放料—上料G3吸头扫码Y", APickPutPara.FeedScanY, 2, (double)dinFeedScan3Y.Value);
            RecordArrayChange("取放料—上料G3吸头扫码Z", APickPutPara.FeedScanZ, 2, (double)dinFeedScan3Z.Value);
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

                //===== 2026-12-29 新增：取放料 A 侧参数表头到位高亮 =====
                ShowInPosState();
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

                //===== 2026-12-29 新增：取放料 A 侧参数（PickPutPara.ini）随本页「保存」一起写盘 =====
                if (!string.IsNullOrEmpty(CPath.TrayParaFolderPath))
                {
                    if (!PickPutParaFile.Write(CPath.TrayParaFolderPath))
                    {
                        Form_Main.Instance().ShowMessage("取放料参数保存失败，详见日志！", 0);
                        return;
                    }
                }
                ShowParaToUI();   //===== 2026-12-29 新增：保存后回显一次（与原取放料页一致）=====
                C_MessageBoxTimeOut.Show("参数保存成功", "提示", 700);
            }
            catch (Exception ex)
            {
                _mainForm?.ShowMessage($"参数保存失败：{ex.Message}", 0);
            }
        }


        #endregion

      
        #region 取放料参数（A 侧，PickPutPara.ini）——2026-12-29 从 Form_PickPutPara 迁移到 A1 页

        //===== 2026-12-29 新增：本 region 由 Form_PickPutPara.cs 搬来（只留 A 侧），
        //      取放料参数页签已删除，A 侧 3 张表（左侧取放料Z/R、左侧下相机拍照位、左侧上料扫码位）
        //      放到 A1 参数页，调试时 A1 参数与取放料参数一屏可见；
        //      参数对象仍是 APickPutPara（PickPutPara.ini [APickPutPara] 段），经本页「保存」写盘 =====

        /// <summary>轴对象没给容差时的默认到位容差（mm）</summary>
        private const double DefaultPosToleranceMm = 0.05;
        /// <summary>R 轴/电爪旋转没给容差时的默认到位容差（°）</summary>
        private const double DefaultPosToleranceDeg = 1.0;

        /// <summary>一个参数框的绑定：执行器（轴 YKAxis / 电爪旋转 YKGripperRot）+ 名称 + 表头 + 是否角度</summary>
        private sealed class AxisBind
        {
            public YKAxis Axis;
            public YKGripperRot Grip;
            public string Desc;
            public DevComponents.DotNetBar.LabelX Header;
            public bool IsRotate;

            public bool Valid { get { return Axis != null || Grip != null; } }

            public double NowPos
            {
                get { return Axis != null ? Axis.m_NowPosMm : (Grip != null ? Grip.m_NowPosMm : 0); }
            }

            public double AllowDeviation
            {
                get
                {
                    double d = Axis != null ? Axis.m_AllowDeviation : (Grip != null ? Grip.m_AllowDeviation : 0);
                    if (d > 0) return d;
                    return IsRotate ? DefaultPosToleranceDeg : DefaultPosToleranceMm;
                }
            }

            public string AxisText
            {
                get
                {
                    if (Axis != null) return $"{Axis.m_strName}[{Axis.m_AxisID}]";
                    if (Grip != null) return $"{Grip.m_strName}[{Grip.m_AxisID}]";
                    return "（未绑定）";
                }
            }

            public string UnitText { get { return IsRotate ? "°" : "mm"; } }

            public void MoveAbs(double pos)
            {
                if (Axis != null) Axis.MoveAbsPosBaseManual(pos);
                else if (Grip != null) Grip.MoveAbsPosBaseManual(pos);
            }
        }

        private Dictionary<DevComponents.Editors.DoubleInput, AxisBind> _bind;

        private void InitAxisBinding()
        {
            APickPutPara.EnsureArrays();
            _bind = new Dictionary<DevComponents.Editors.DoubleInput, AxisBind>();

            //==================== 左侧取放料 Z（左搬运 Z2~Z4）====================
            //流程 GetHeadZ：外壳→Z2、G2→Z3、G3→Z4
            Bind(dinA_外壳取料Z, lblA_外壳取料Z, MainData.LeftCarryZ2, "外壳取料Z");
            Bind(dinA_G2取料Z, lblA_G2取料Z, MainData.LeftCarryZ3, "G2取料Z");
            Bind(dinA_G3取料Z, lblA_G3取料Z, MainData.LeftCarryZ4, "G3取料Z");

            //==================== 左侧取料 R ====================
            //流程 GetHeadR：外壳=左搬运电爪R（电爪旋转）、G2=R3、G3=R4
            BindGripR(dinA_外壳取料R, lblA_外壳取料R, MainData.LeftCarryGripperR, "外壳取料R");
            BindRot(dinA_G2取料R, lblA_G2取料R, MainData.LeftCarryR3, "G2取料R");
            BindRot(dinA_G3取料R, lblA_G3取料R, MainData.LeftCarryR4, "G3取料R");

            //==================== 上料吸嘴拍照位（Z + 拍照R）====================
            //流程 TrayDownPhotoStep：X/Y = 旋转中心页 RPhototX/Y（本页不设），Z = 该吸头的搬运 Z
            Bind(dinFeed1Z, lblFeed1Z, MainData.LeftCarryZ2, "上料夹爪拍照Z");
            BindGripR(dinFeed1R, lblFeed1R, MainData.LeftCarryGripperR, "上料夹爪拍照R");
            Bind(dinFeed2Z, lblFeed2Z, MainData.LeftCarryZ3, "上料G2吸头拍照Z");
            BindRot(dinFeed2R, lblFeed2R, MainData.LeftCarryR3, "上料G2吸头拍照R");
            Bind(dinFeed3Z, lblFeed3Z, MainData.LeftCarryZ4, "上料G3吸头拍照Z");
            BindRot(dinFeed3R, lblFeed3R, MainData.LeftCarryR4, "上料G3吸头拍照R");

            //==================== 上料吸嘴扫码位（左扫码枪 X/Y + 吸头 Z）====================
            //流程 TrayPickScan：X/Y = LeftScanX/LeftScanY，Z = 该吸头下探的扫码高度
            Bind(dinFeedScan1X, lblFeedScan1X, MainData.LeftScanX, "上料夹爪扫码X");
            Bind(dinFeedScan1Y, lblFeedScan1Y, MainData.LeftScanY, "上料夹爪扫码Y");
            Bind(dinFeedScan1Z, lblFeedScan1Z, MainData.LeftCarryZ2, "上料夹爪扫码Z");
            Bind(dinFeedScan2X, lblFeedScan2X, MainData.LeftScanX, "上料G2吸头扫码X");
            Bind(dinFeedScan2Y, lblFeedScan2Y, MainData.LeftScanY, "上料G2吸头扫码Y");
            Bind(dinFeedScan2Z, lblFeedScan2Z, MainData.LeftCarryZ3, "上料G2吸头扫码Z");
            Bind(dinFeedScan3X, lblFeedScan3X, MainData.LeftScanX, "上料G3吸头扫码X");
            Bind(dinFeedScan3Y, lblFeedScan3Y, MainData.LeftScanY, "上料G3吸头扫码Y");
            Bind(dinFeedScan3Z, lblFeedScan3Z, MainData.LeftCarryZ4, "上料G3吸头扫码Z");

            ApplyAxisBindToUi();
        }

        private void Bind(DevComponents.Editors.DoubleInput din, DevComponents.DotNetBar.LabelX lbl, YKAxis axis, string desc)
        {
            _bind[din] = new AxisBind { Axis = axis, Desc = desc, Header = lbl };
        }

        /// <summary>绑定到 R 旋转轴（R3/R4），单位 °</summary>
        private void BindRot(DevComponents.Editors.DoubleInput din, DevComponents.DotNetBar.LabelX lbl, YKAxis axis, string desc)
        {
            _bind[din] = new AxisBind { Axis = axis, Desc = desc, Header = lbl, IsRotate = true };
        }

        /// <summary>绑定到电爪旋转（外壳夹爪），单位 °</summary>
        private void BindGripR(DevComponents.Editors.DoubleInput din, DevComponents.DotNetBar.LabelX lbl, YKGripperRot grip, string desc)
        {
            _bind[din] = new AxisBind { Grip = grip, Desc = desc, Header = lbl, IsRotate = true };
        }

        private bool TryGetBind(DevComponents.Editors.DoubleInput din, out AxisBind bind)
        {
            bind = null;
            return _bind != null && din != null && _bind.TryGetValue(din, out bind);
        }

        /// <summary>把绑定关系写到界面上：表头悬停提示 + 表头字体颜色</summary>
        private void ApplyAxisBindToUi()
        {
            if (_bind == null) return;

            foreach (KeyValuePair<DevComponents.Editors.DoubleInput, AxisBind> kv in _bind)
            {
                AxisBind bind = kv.Value;
                if (bind.Header == null) continue;

                if (!bind.Valid)
                {
                    bind.Header.ForeColor = Color.DimGray;
                    continue;
                }

                bind.Header.ForeColor = Color.FromArgb(0, 51, 102);
                if (toolTip1 != null)
                {
                    toolTip1.SetToolTip(bind.Header,
                        $"{bind.Desc} → 执行器：{bind.AxisText}（{bind.UnitText}）\r\n" +
                        "点标题：该轴走到此值\r\n点「写入」：取该轴当前位置");
                }
            }
        }

        /// <summary>点表头：把该参数框数值对应的绑定执行器走到该位置（弹确认框）</summary>
        private void MoveAxisTo(DevComponents.Editors.DoubleInput din)
        {
            AxisBind bind;
            if (!TryGetBind(din, out bind) || !bind.Valid)
            {
                MessageBox.Show(this, "该参数还没有绑定轴，无法移动！", "提示");
                return;
            }
            if (!BaseConditon()) return;

            double dTar = (double)din.Value;
            if (MessageBox.Show(this, $"确定让【{bind.AxisText}】移动到【{bind.Desc}】（{dTar:F3} {bind.UnitText}）？",
                    "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            bind.MoveAbs(dTar);
        }

        /// <summary>点「写入」：把该参数框更新为绑定执行器的当前位置（只改界面，点「保存」才写文件）</summary>
        private void WriteAxisPosTo(DevComponents.Editors.DoubleInput din)
        {
            AxisBind bind;
            if (!TryGetBind(din, out bind) || !bind.Valid)
            {
                MessageBox.Show(this, "该参数还没有绑定轴，取不到位置！", "提示");
                return;
            }
            if (!MainData.MotionCard0.m_bInitOK)
            {
                MessageBox.Show(this, "控制卡未连上，取不到轴当前位置！", "提示");
                return;
            }

            double dNow = bind.NowPos;
            if (MessageBox.Show(this, $"确认把【{bind.Desc}】更新为【{bind.AxisText}】的当前位置（{dNow:F3} {bind.UnitText}）吗？\r\n（只改界面，点“保存”才写文件）",
                    "位置更新确认", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
            {
                return;
            }

            din.Value = dNow;
        }

        /// <summary>数组参数按下标写回，值没变不记变更</summary>
        private void RecordArrayChange(string paramName, double[] arValue, int index, double newVal)
        {
            if (Math.Abs(arValue[index] - newVal) > 0.000001)
            {
                Form_Main.Instance().AddModifyRecord(paramName, arValue[index].ToString("0.000"), newVal.ToString("0.000"));
                arValue[index] = newVal;
            }
        }

        //==================== 表头点击（执行器走到该参数位置）====================
        private void lblA_外壳取料Z_Click(object sender, EventArgs e) { MoveAxisTo(dinA_外壳取料Z); }
        private void lblA_G2放料Z_Click(object sender, EventArgs e) { MoveAxisTo(dinA_G2取料Z); }
        private void lblA_G3放料Z_Click(object sender, EventArgs e) { MoveAxisTo(dinA_G3取料Z); }
        private void lblA_外壳取料R_Click(object sender, EventArgs e) { MoveAxisTo(dinA_外壳取料R); }
        private void lblA_G2取料R_Click(object sender, EventArgs e) { MoveAxisTo(dinA_G2取料R); }
        private void lblA_G3取料R_Click(object sender, EventArgs e) { MoveAxisTo(dinA_G3取料R); }

        private void lblFeed1Z_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed1Z); }
        private void lblFeed1R_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed1R); }
        private void lblFeed2Z_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed2Z); }
        private void lblFeed2R_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed2R); }
        private void lblFeed3Z_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed3Z); }
        private void lblFeed3R_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed3R); }

        private void lblFeedScan1X_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan1X); }
        private void lblFeedScan1Y_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan1Y); }
        private void lblFeedScan1Z_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan1Z); }
        private void lblFeedScan2X_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan2X); }
        private void lblFeedScan2Y_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan2Y); }
        private void lblFeedScan2Z_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan2Z); }
        private void lblFeedScan3X_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan3X); }
        private void lblFeedScan3Y_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan3Y); }
        private void lblFeedScan3Z_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan3Z); }

        //==================== 写入按钮（取执行器当前位置填入参数框）====================
        private void btA_外壳取料Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinA_外壳取料Z); }
        private void btA_G2放料Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinA_G2取料Z); }
        private void btA_G3放料Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinA_G3取料Z); }
        private void btA_外壳取料R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinA_外壳取料R); }
        private void btA_G2取料R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinA_G2取料R); }
        private void btA_G3取料R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinA_G3取料R); }

        private void btFeed1Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed1Z); }
        private void btFeed1R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed1R); }
        private void btFeed2Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed2Z); }
        private void btFeed2R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed2R); }
        private void btFeed3Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed3Z); }
        private void btFeed3R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed3R); }

        private void btFeedScan1X_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan1X); }
        private void btFeedScan1Y_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan1Y); }
        private void btFeedScan1Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan1Z); }
        private void btFeedScan2X_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan2X); }
        private void btFeedScan2Y_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan2Y); }
        private void btFeedScan2Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan2Z); }
        private void btFeedScan3X_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan3X); }
        private void btFeedScan3Y_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan3Y); }
        private void btFeedScan3Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan3Z); }

        //==================== 到位高亮（执行器停在该参数位置上，表头变绿）====================
        private void ShowInPosState()
        {
            if (_bind == null) return;

            foreach (KeyValuePair<DevComponents.Editors.DoubleInput, AxisBind> kv in _bind)
            {
                AxisBind bind = kv.Value;
                if (bind.Header == null) continue;
                SetLabelInPos(bind.Header, bind.Valid && IsAxisAt(bind, (double)kv.Key.Value));
            }
        }

        private static bool IsAxisAt(AxisBind bind, double tarPos)
        {
            if (bind == null || !bind.Valid) return false;
            return Math.Abs(bind.NowPos - tarPos) <= bind.AllowDeviation;
        }

        private static void SetLabelInPos(DevComponents.DotNetBar.LabelX lbl, bool bInPos)
        {
            if (lbl == null) return;
            Color back = bInPos ? Color.LightGreen : Color.Transparent;
            if (lbl.BackColor != back)
            {
                lbl.BackColor = back;
            }
        }
        #endregion

    }
}
