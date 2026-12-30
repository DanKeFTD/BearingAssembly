using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using MotionCardDll.YK;

namespace AttachMachine
{
    /// <summary>
    /// 电爪参数页：一表看全部电爪的 力 / 速度 / 到位容差 / 角度单位，外加实时状态和单爪初始化。
    /// 界面全部在设计器里画（Form_GripPara.Designer.cs），
    /// 由 Control_AxisPara.InitialGripPara 用 TopLevel=false 嵌进「电爪参数」页签的 panel_GripPara。
    /// 这里只放取值、刷新和按钮响应，不再用代码 new 控件。
    /// </summary>
    public partial class Form_GripPara : Form
    {
        /// <summary>
        /// 初始化流程交给宿主（Control_AxisPara）跑：
        /// 锁、自动运行检查、二次确认、后台执行、失败原因都那边统一做，和「电爪控制」页共用同一把锁。
        /// </summary>
        public Func<string, string, Control_AxisPara.GripInitWorker, Task> RunInit;

        public Form_GripPara()
        {
            InitializeComponent();
        }

        /// <summary>表格行数跟 MainData.vGripper 走（数据行，不是控件），宿主嵌好之后调一次</summary>
        public void InitRows()
        {
            if (MainData.vGripper == null) return;
            if (gridGrip.Rows.Count == MainData.vGripper.Length) return;

            gridGrip.Rows.Clear();
            gridGrip.Rows.Add(MainData.vGripper.Length);
        }

        /// <summary>从 ini 读一次再填表（启动时、点「重新读取」时用）</summary>
        public void LoadFromFile()
        {
            MainData.Read_GripperPara(MainData.GripperParaFilePath);
            InitRows();
            ShowParaToUI();
        }

        /// <summary>把电爪对象的值填到表格（读 ini 后、保存后都调一次）</summary>
        public void ShowParaToUI()
        {
            if (MainData.vGripper == null) return;
            if (gridGrip.Rows.Count != MainData.vGripper.Length) return;

            for (int i = 0; i < MainData.vGripper.Length; i++)
            {
                YKGripperBase g = MainData.vGripper[i];
                if (g == null) continue;

                DataGridViewRow row = gridGrip.Rows[i];
                YKGripperRot rot = g as YKGripperRot;
                bool isRot = (rot != null);

                row.Cells[colNo.Index].Value = i + 1;
                row.Cells[colName.Index].Value = g.m_strName;
                row.Cells[colType.Index].Value = g.TypeName;
                row.Cells[colStation.Index].Value = g.StationIndex;
                row.Cells[colForce.Index].Value = g.Force;
                row.Cells[colSpeed.Index].Value = g.Speed;
                row.Cells[colDev.Index].Value = g.m_AllowDeviation;
                row.Cells[colAngleUnit.Index].Value = isRot ? rot.AngleUnit.ToString("0.###") : "-";

                //站号：只显示（取代码常量），整列灰底只读
                row.Cells[colStation.Index].Style.BackColor = Color.Gainsboro;

                //角度单位：只有旋转行可改
                row.Cells[colAngleUnit.Index].ReadOnly = !isRot;
                row.Cells[colAngleUnit.Index].Style.BackColor = isRot ? Color.White : Color.Gainsboro;

                //单爪初始化按钮：只给开合行（旋转和它同一个站号，G0 整站生效，不必也不该分两次下发）
                row.Cells[colOneInit.Index].Value = isRot ? "-" : "初始化";
                row.Cells[colOneInit.Index].ReadOnly = isRot;
                row.Cells[colOneInit.Index].Style.BackColor = isRot ? Color.Gainsboro : Color.White;
                row.Cells[colOneInit.Index].ToolTipText = isRot
                    ? "和上面那行是同一支电爪（同一个站号），请点上面那行的初始化"
                    : "只初始化这一支电爪：先把它抬到安全高度，再写 G0";
            }
        }

        /// <summary>表格 → 电爪对象（保存前调，带限幅）</summary>
        public void GetParaFromUI()
        {
            if (MainData.vGripper == null) return;
            if (gridGrip.Rows.Count != MainData.vGripper.Length) return;

            for (int i = 0; i < MainData.vGripper.Length; i++)
            {
                YKGripperBase g = MainData.vGripper[i];
                if (g == null) continue;

                DataGridViewRow row = gridGrip.Rows[i];

                double force = ToDouble(row.Cells[colForce.Index].Value, g.Force);
                g.Force = (ushort)ClampValue(force, 0, 100);

                double speed = ToDouble(row.Cells[colSpeed.Index].Value, g.Speed);
                g.Speed = (ushort)ClampValue(speed, 0, 100);

                g.m_AllowDeviation = ToDouble(row.Cells[colDev.Index].Value, g.m_AllowDeviation);

                YKGripperRot rot = g as YKGripperRot;
                if (rot != null)
                {
                    double unit = ToDouble(row.Cells[colAngleUnit.Index].Value, rot.AngleUnit);
                    if (unit <= 0) unit = 0.01;
                    rot.AngleUnit = unit;
                }
            }
        }

        /// <summary>定时刷新电爪的初始化 / 运行状态 / 错误码（只写只读列，不碰正在编辑的参数）</summary>
        public void RefreshStatus()
        {
            if (IsDisposed) return;
            if (MainData.vGripper == null) return;
            if (gridGrip.Rows.Count != MainData.vGripper.Length) return;

            for (int i = 0; i < MainData.vGripper.Length; i++)
            {
                YKGripperBase g = MainData.vGripper[i];
                if (g == null) continue;

                DataGridViewRow row = gridGrip.Rows[i];

                string initText = g.IsInitOK ? "已初始化" : (g.InitState == 2 ? "初始化中" : "未初始化");
                row.Cells[colInit.Index].Value = initText;
                row.Cells[colInit.Index].Style.BackColor = g.IsInitOK ? Color.LightGreen : Color.Red;

                row.Cells[colState.Index].Value = Control_AxisPara.GripStateText(g.StateCode);
                row.Cells[colError.Index].Value = g.ErrorCode;
                row.Cells[colError.Index].Style.BackColor = (g.ErrorCode == 0) ? Color.Gainsboro : Color.Red;
            }
        }

        /// <summary>初始化跑起来的时候整页锁住（表格 + 底部按钮），跑完由宿主放开</summary>
        public void SetBusy(bool busy)
        {
            if (IsDisposed) return;
            if (panelBar != null) panelBar.Enabled = !busy;
            if (gridGrip != null) gridGrip.Enabled = !busy;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                gridGrip.EndEdit();
                GetParaFromUI();

                //电爪参数是设备参数（不跟产品走），所以不检查 CPath.ProductName
                if (!MainData.Write_GripperPara(MainData.GripperParaFilePath))
                {
                    MessageBox.Show(this, "电爪参数保存失败", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ShowParaToUI();
                C_MessageBoxTimeOut.Show("电爪参数保存成功", "提示", 900);
            }
            catch (Exception err)
            {
                ShowException(err);
            }
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show(this, "重新从文件读取电爪参数？界面上未保存的修改会丢失。", "提示",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                MainData.Read_GripperPara(MainData.GripperParaFilePath);
                ShowParaToUI();
                C_MessageBoxTimeOut.Show("已重新读取电爪参数", "提示", 900);
            }
            catch (Exception err)
            {
                ShowException(err);
            }
        }

        /// <summary>
        /// 全部电爪初始化：走 MainData.InitAllGripperSafe —— 先把三支 Z 轴和左搬右上下气缸抬到安全高度，
        /// 确认爪上没工件，才写 G0=1；中间任何一步超时/报警都会中止并把原因显示出来。
        /// </summary>
        private async void btnInitAll_Click(object sender, EventArgs e)
        {
            if (RunInit == null) return;

            string strAsk = "全部初始化会先自动把「左搬运Z2 / 右搬运Z2 / 右半成品翻转Z / 左搬右上下气缸」抬到安全高度，" + "\r\n"
                          + "再让每支电爪自己走一趟参考位找零。" + "\r\n\r\n"
                          + "请先确认：气源正常、机构行程内没有人、夹爪上没有工件。" + "\r\n\r\n"
                          + "确定开始？";

            await RunInit("电爪初始化（全部）", strAsk, delegate (out string strReason)
            {
                return MainData.InitAllGripperSafe(out strReason);
            });
        }

        /// <summary>
        /// 表格最右列的「初始化」按钮：只做这一行那一支电爪（旋转行被设成 ReadOnly，点不动）。
        /// 下标先用局部变量接住，避免 await 回来后 e 被复用。
        /// </summary>
        private async void gridGrip_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (RunInit == null) return;
            if (e.RowIndex < 0 || e.ColumnIndex != colOneInit.Index) return;
            if (gridGrip.Rows[e.RowIndex].Cells[colOneInit.Index].ReadOnly) return;   //旋转行同站，走开合行

            int idx = e.RowIndex;
            if (MainData.vGripper == null || idx >= MainData.vGripper.Length) return;

            YKGripperBase g = MainData.vGripper[idx];
            if (g == null) return;

            string strName = g.m_strName;
            string strAsk = "只初始化「" + strName + "」这一支：" + "\r\n"
                          + "程序会先把托着它的 Z 轴（或上下气缸）抬到安全高度，再让它自己走一趟参考位找零。" + "\r\n\r\n"
                          + "请先确认：气源正常、机构行程内没有人、该夹爪上没有工件。" + "\r\n\r\n"
                          + "确定开始？";

            await RunInit("单支电爪初始化", strAsk, delegate (out string strReason)
            {
                return MainData.InitOneGripperSafe(idx, out strReason);
            });
        }

        /// <summary>本页的异常提示：嵌在页签里，用自己当 owner 弹在中间</summary>
        private void ShowException(Exception exception)
        {
            MessageBox.Show(this, "Exception caught:\r\n" + exception.Message, "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static double ToDouble(object v, double def)
        {
            if (v == null) return def;
            double d;
            if (double.TryParse(Convert.ToString(v), out d)) return d;
            return def;
        }

        private static double ClampValue(double v, double min, double max)
        {
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }
    }
}
