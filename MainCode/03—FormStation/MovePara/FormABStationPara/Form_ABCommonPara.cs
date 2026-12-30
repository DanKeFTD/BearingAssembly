﻿using DevComponents.DotNetBar;
using DevComponents.Editors;
using MotionCardDll.YK;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// A/B 转盘公共参数窗口（AStaionPos / BStaionPos 里那几个"只有代码、没有界面"的公共参数）。
    ///
    /// 版式与 A1~B8 各工位页一致：每组一张小表格，
    ///   第 0 行 = 列名（参数名，点击可让关联轴移动到该位置）
    ///   第 1 行 = "数据：" + 参数输入框
    ///   第 2 行 = "获取当前位置" + 写入按钮（把轴当前坐标填进输入框）
    /// 右下角"保存"写回产品参数文件。
    ///
    /// 参数清单（与 ABStationPara.cs 里 AStaionPos/BStaionPos 的 WritePara / ReadPara 一一对应）：
    ///   A：GripLeftWaitZ（左搬运Z2 外壳夹爪等待位Z）、G2TipWaitZ（左搬运Z3 G2吸头等待位Z）、
    ///      LensTipWaitZ（左搬运Z4 镜片吸头等待位Z）、LensTipPutTempZ（镜片吸头临时放料Z，无关联轴）
    ///   B：GripWaitZ（右搬运Z2 成品夹爪等待位Z）、LensTipWaitZ（右搬运Z1 镜片吸头等待位Z）、
    ///      CapTipWaitZ（右搬运Z3 底盖吸头等待位Z）、LensTipPutTempZ（镜片吸头临时放料Z，无关联轴）、
    ///      CurTime（B7 固化工位固化时间 s，无关联轴）
    ///   Z 安全高度（2026-12-18 新增，第三张表 tbl_SafeZ，左右搬运各 3 个吸头）：
    ///      A：GripLeftSafeZ / G2TipSafeZ / LensTipSafeZ（左搬运 Z2 外壳夹爪 / Z3 G2吸头 / Z4 镜片吸头）
    ///      B：GripSafeZ / LensTipSafeZ / CapTipSafeZ（右搬运 Z2 成品夹爪 / Z1 镜片吸头 / Z3 底盖吸头）
    ///      供 MainProcess.CanLeftCarryAutoRun / CanRightCarryAutoRun 判断搬运机构能不能自动运行。
    ///
    /// 控件都在设计器 Form_ABCommonPara.Designer.cs 里排好；BuildRows() 只负责把控件和参数对象、轴配对起来，
    /// 加参数时设计器里加一列 + 这里加一行 AddRow。
    /// </summary>
    public partial class Form_ABCommonPara : Form
    {
        #region 字段

        /// <summary>一列参数：表头 + 输入框 + 写入按钮，各自绑定的参数和轴</summary>
        private sealed class ParaRow
        {
            public string RecordName;       // 修改记录里显示的名字
            public Func<double> Get;        // 取参数值
            public Action<double> Set;      // 写参数值
            public YKAxis Axis;             // 关联轴（null = 暂无关联轴，只能手输）
            public string AxisName;
            public LabelX Header;
            public DoubleInput Input;
            public ButtonX UpdateBtn;
        }

        private readonly List<ParaRow> _rows = new List<ParaRow>();

        /// <summary>当前显示的是哪个产品的参数（产品切换后 ReadPara 会覆盖静态字段，靠它触发界面刷新）</summary>
        private string _paraProduct = "";

        #endregion

        #region 构造

        public Form_ABCommonPara()
        {
            InitializeComponent();
            BuildRows();
            MainData.UserLogSetForm += UseLevelSetForm;
        }

        public Form_ABCommonPara(Form_Main mainForm) : this()
        {
            // 保留重载：以后若需要主界面提示可直接传入
        }

        /// <summary>用户等级切换：只有设备工程师/管理员/未初始化可以操作（与其它工位页一致）</summary>
        public void UseLevelSetForm(int userLevel)
        {
            this.Enabled = userLevel == (int)User.UserLevelEnum.NotInit
                        || userLevel == (int)User.UserLevelEnum.EquipEngineer
                        || userLevel == (int)User.UserLevelEnum.Manager;
        }

        #endregion

        #region 参数绑定

        private void BuildRows()
        {
            _rows.Clear();

            //---------------- A 转盘公共参数 ----------------
            AddRow(lbl_A_1, din_A_1, bt_A_1, "A公共参数—外壳夹爪等待位Z(左搬运Z2)",
                () => AStaionPos.GripLeftWaitZ, v => AStaionPos.GripLeftWaitZ = v,
                MainData.LeftCarryZ2, "左搬运Z2");

            AddRow(lbl_A_2, din_A_2, bt_A_2, "A公共参数—G2吸头等待位Z(左搬运Z3)",
                () => AStaionPos.G2TipWaitZ, v => AStaionPos.G2TipWaitZ = v,
                MainData.LeftCarryZ3, "左搬运Z3");

            AddRow(lbl_A_3, din_A_3, bt_A_3, "A公共参数—镜片吸头等待位Z(左搬运Z4)",
                () => AStaionPos.LensTipWaitZ, v => AStaionPos.LensTipWaitZ = v,
                MainData.LeftCarryZ4, "左搬运Z4");

            AddRow(lbl_A_4, din_A_4, bt_A_4, "A公共参数—镜片吸头临时放料Z",
                () => AStaionPos.LensTipPutTempZ, v => AStaionPos.LensTipPutTempZ = v,
                null, "");

            //---------------- B 转盘公共参数 ----------------
            AddRow(lbl_B_1, din_B_1, bt_B_1, "B公共参数—成品夹爪等待位Z(右搬运Z2)",
                () => BStaionPos.GripWaitZ, v => BStaionPos.GripWaitZ = v,
                MainData.RightCarryZ2, "右搬运Z2");

            AddRow(lbl_B_2, din_B_2, bt_B_2, "B公共参数—镜片吸头等待位Z(右搬运Z1)",
                () => BStaionPos.LensTipWaitZ, v => BStaionPos.LensTipWaitZ = v,
                MainData.RightCarryZ1, "右搬运Z1");

            AddRow(lbl_B_3, din_B_3, bt_B_3, "B公共参数—底盖吸头等待位Z(右搬运Z3)",
                () => BStaionPos.CapTipWaitZ, v => BStaionPos.CapTipWaitZ = v,
                MainData.RightCarryZ3, "右搬运Z3");

            AddRow(lbl_B_4, din_B_4, bt_B_4, "B公共参数—镜片吸头临时放料Z",
                () => BStaionPos.LensTipPutTempZ, v => BStaionPos.LensTipPutTempZ = v,
                null, "");

            AddRow(lbl_B_5, din_B_5, bt_B_5, "B公共参数—固化时间S",
                () => BStaionPos.CurTime, v => BStaionPos.CurTime = v,
                null, "");

            //---------------- Z 安全高度（2026-12-18 新增）：左右搬运各 3 个吸头 ----------------
            //  搬运机构自动运行前要求：三个吸头的 Z 都必须高于各自的安全高度（见 MainProcess.CanLeftCarryAutoRun /
            //  CanRightCarryAutoRun）。绑定的是各自吸头的 Z 轴：点表头让 Z 走到安全高度，「写入」取当前轴位置。
            AddRow(lbl_S_1, din_S_1, bt_S_1, "Z安全高度—左外壳爪(左搬运Z2)",
                () => AStaionPos.GripLeftSafeZ, v => AStaionPos.GripLeftSafeZ = v,
                MainData.LeftCarryZ2, "左搬运Z2");

            AddRow(lbl_S_2, din_S_2, bt_S_2, "Z安全高度—左G2吸头(左搬运Z3)",
                () => AStaionPos.G2TipSafeZ, v => AStaionPos.G2TipSafeZ = v,
                MainData.LeftCarryZ3, "左搬运Z3");

            AddRow(lbl_S_3, din_S_3, bt_S_3, "Z安全高度—左镜片吸头(左搬运Z4)",
                () => AStaionPos.LensTipSafeZ, v => AStaionPos.LensTipSafeZ = v,
                MainData.LeftCarryZ4, "左搬运Z4");

            AddRow(lbl_S_4, din_S_4, bt_S_4, "Z安全高度—右成品爪(右搬运Z2)",
                () => BStaionPos.GripSafeZ, v => BStaionPos.GripSafeZ = v,
                MainData.RightCarryZ2, "右搬运Z2");

            AddRow(lbl_S_5, din_S_5, bt_S_5, "Z安全高度—右镜片吸头(右搬运Z1)",
                () => BStaionPos.LensTipSafeZ, v => BStaionPos.LensTipSafeZ = v,
                MainData.RightCarryZ1, "右搬运Z1");

            AddRow(lbl_S_6, din_S_6, bt_S_6, "Z安全高度—右底盖吸头(右搬运Z3)",
                () => BStaionPos.CapTipSafeZ, v => BStaionPos.CapTipSafeZ = v,
                MainData.RightCarryZ3, "右搬运Z3");

            ShowParaToUI();
            _paraProduct = CPath.ProductName;
        }

        /// <summary>把一列控件和参数对象/轴配起来（无关联轴的列：表头不可点、按钮显示"无轴"并置灰）</summary>
        private void AddRow(LabelX header, DoubleInput input, ButtonX updateBtn,
                            string recordName, Func<double> get, Action<double> set,
                            YKAxis axis, string axisName)
        {
            ParaRow row = new ParaRow
            {
                RecordName = recordName,
                Get = get,
                Set = set,
                Axis = axis,
                AxisName = axisName,
                Header = header,
                Input = input,
                UpdateBtn = updateBtn
            };

            if (axis != null)
            {
                header.Cursor = Cursors.Hand;
                header.Click += (s, e) => MoveTo(row);
                updateBtn.Text = "写入";
                updateBtn.Enabled = true;
                updateBtn.Click += (s, e) => UpdateFromAxis(row);
            }
            else
            {
                header.Cursor = Cursors.Default;
                updateBtn.Text = "无轴";
                updateBtn.Enabled = false;
            }

            _rows.Add(row);
        }

        #endregion

        #region 基础校验

        /// <summary>操作前校验（与其它工位页 BaseConditon 一致）</summary>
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

        private static bool IsPositionMatched(YKAxis axis, double targetPos)
        {
            return axis != null && Math.Abs(axis.m_NowPosMm - targetPos) <= axis.m_AllowDeviation;
        }

        #endregion

        #region UI 数据同步

        /// <summary>把参数对象的当前值刷到输入框</summary>
        public void ShowParaToUI()
        {
            try
            {
                foreach (ParaRow row in _rows)
                {
                    row.Input.Value = row.Get();
                }
            }
            catch (Exception ex)
            {
                ShowTip($"A/B公共参数 显示出错：{ex.Message}");
            }
        }

        /// <summary>把输入框的值写回参数对象（有变化才记修改记录，与其它工位页一致）</summary>
        public void GetParaFromUI()
        {
            foreach (ParaRow row in _rows)
            {
                double oldVal = row.Get();
                double newVal = (double)row.Input.Value;
                if (Math.Abs(oldVal - newVal) > 0.000001)
                {
                    try
                    {
                        Form_Main.Instance().AddModifyRecord(row.RecordName,
                            oldVal.ToString("0.000"), newVal.ToString("0.000"));
                    }
                    catch
                    {
                        // 修改记录写失败不影响参数保存
                    }
                    row.Set(newVal);
                }
            }
        }

        private void ShowTip(string message)
        {
            try
            {
                Form_Main.Instance().ShowMessage(message, 0);
            }
            catch
            {
                MessageBox.Show(this, message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        #endregion

        #region 移动轴 / 取当前位置

        /// <summary>点表头：关联轴移动到该参数位置</summary>
        private void MoveTo(ParaRow row)
        {
            if (row.Axis == null)
            {
                MessageBox.Show(this, $"【{row.Header.Text}】暂无关联轴，请手工输入。", "提示");
                return;
            }
            if (!BaseConditon())
            {
                return;
            }

            double tarPos = (double)row.Input.Value;
            if (MessageBox.Show($"确定{row.Axis.m_strName}要移动到{tarPos:F3}？", "提示",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            row.Axis.MoveAbsPosBaseManual(tarPos);
        }

        /// <summary>点"写入"：把轴当前坐标填进输入框</summary>
        private void UpdateFromAxis(ParaRow row)
        {
            if (row.Axis == null)
            {
                MessageBox.Show(this, $"【{row.Header.Text}】暂无关联轴，请手工输入。", "提示");
                return;
            }

            double nowPos = row.Axis.m_NowPosMm;
            if (MessageBox.Show($"确认将【{row.AxisName}】更新为当前轴位置（{nowPos:F3} mm）吗？\r\n轴：{row.Axis.m_strName}",
                    "位置更新确认", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
            {
                return;
            }
            row.Input.Value = nowPos;
        }

        #endregion

        #region 状态刷新 / 保存

        /// <summary>到位后表头变绿（与其它工位页同一套判定）</summary>
        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                // 产品切换后 AStaionPos/BStaionPos 的静态字段已被 ReadPara 重新覆盖，这里把界面跟上
                // （只在产品名变化时刷，避免把正在输入的内容冲掉）
                if (_paraProduct != CPath.ProductName)
                {
                    _paraProduct = CPath.ProductName;
                    ShowParaToUI();
                }

                if (!MainData.MotionCard0.m_bInitOK)
                {
                    return;
                }
                foreach (ParaRow row in _rows)
                {
                    if (row.Axis == null) continue;
                    row.Header.BackColor = IsPositionMatched(row.Axis, (double)row.Input.Value)
                        ? Color.LightGreen
                        : Color.Transparent;
                }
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
                string strPath = CPath.StationParaFilePath;
                if (string.IsNullOrWhiteSpace(CPath.ProductName) || string.IsNullOrWhiteSpace(strPath))
                {
                    ShowTip("未打开产品，参数文件路径无效，无法保存");
                    return;
                }

                GetParaFromUI();

                // 只写 A/B 的公共参数小节，不动各工位参数（避免把别的页面上"改了没保存"的值一起落盘）
                bool okA = AStaionPos.WriteCommonPara(strPath);
                bool okB = BStaionPos.WriteCommonPara(strPath);

                if (okA && okB)
                {
                    C_MessageBoxTimeOut.Show("公共参数保存成功", "提示", 700);
                    return;
                }

                string which = okA ? "B 转盘" : (okB ? "A 转盘" : "A / B 转盘");
                MessageBox.Show(this,
                    $"{which}公共参数写入失败，请检查参数文件是否可写：\r\n{strPath}",
                    "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                ShowTip($"公共参数保存失败：{ex.Message}");
            }
        }

        #endregion

        #region 窗体事件

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            // 切到本页签时重新从参数对象取值（别的页面可能刚改过）
            if (Visible && _rows.Count > 0)
            {
                ShowParaToUI();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            timer1.Stop();
            base.OnFormClosing(e);
        }

        #endregion
    }
}
