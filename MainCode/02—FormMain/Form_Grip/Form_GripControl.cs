using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using MotionCardDll.YK;

namespace AttachMachine
{
    /// <summary>
    /// 电爪控制页：选支 → 看状态 → 初始化 / 回原 / 停止 / 绝对位置移动。
    /// 界面全部在设计器里画（Form_GripControl.Designer.cs），
    /// 由 Control_AxisPara.InitialGripControl 用 TopLevel=false 嵌进「电爪控制」页签的 panel_GripCtrl。
    /// 这里只放取值、刷新和按钮响应，不再用代码 new 控件。
    /// </summary>
    public partial class Form_GripControl : Form
    {
        /// <summary>
        /// 初始化 / 回原的公共流程交给宿主（Control_AxisPara）跑：
        /// 锁、自动运行检查、二次确认、后台执行、失败原因都那边统一做，和「电爪参数」页共用同一把锁。
        /// </summary>
        public Func<string, string, Control_AxisPara.GripInitWorker, Task> RunInit;

        private int m_CurIndex = 0;      //当前选中的电爪在 MainData.vGripper 里的下标

        public Form_GripControl()
        {
            InitializeComponent();
            LoadGripList();
        }

        private YKGripperBase CurGrip
        {
            get
            {
                if (MainData.vGripper == null) return null;
                if (m_CurIndex < 0 || m_CurIndex >= MainData.vGripper.Length) return null;
                return MainData.vGripper[m_CurIndex];
            }
        }

        /// <summary>下拉框里放上所有电爪：名称（类型）站号</summary>
        private void LoadGripList()
        {
            cobGripSel.Items.Clear();
            if (MainData.vGripper == null) return;

            for (int i = 0; i < MainData.vGripper.Length; i++)
            {
                YKGripperBase g = MainData.vGripper[i];
                if (g == null) { cobGripSel.Items.Add("-"); continue; }
                cobGripSel.Items.Add($"{g.m_strName}（{g.TypeName}）站号 {g.StationIndex}");
            }

            if (cobGripSel.Items.Count > 0) cobGripSel.SelectedIndex = 0;

            ApplyCtlRange();
            RefreshStatus();
        }

        private void cobGripSel_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_CurIndex = cobGripSel.SelectedIndex;
            ApplyCtlRange();
            RefreshStatus();
        }

        /// <summary>按当前选中的是开合还是旋转，换输入范围和快捷按钮文字</summary>
        private void ApplyCtlRange()
        {
            YKGripperBase g = CurGrip;
            if (g == null || numTarget == null) return;

            bool isRot = (g is YKGripperRot);
            decimal min = isRot ? -360m : 0m;
            decimal max = isRot ? 360m : 1000m;

            //先把当前值收进新范围，再改 Min / Max，避免越界报错
            if (numTarget.Value < min) numTarget.Value = min;
            if (numTarget.Value > max) numTarget.Value = max;

            numTarget.Minimum = min;
            numTarget.Maximum = max;

            double v = ClampValue(g.m_TarPosMm, (double)min, (double)max);
            numTarget.Value = (decimal)v;

            btnQ0.Text = isRot ? "0°" : "全闭 0";
            btnQ1.Text = isRot ? "90°" : "半开 500";
            btnQ2.Text = isRot ? "180°" : "全张 1000";
        }

        /// <summary>定时刷新只读状态（值来自 MainProcess 周期刷新的反馈），由宿主定时器调用</summary>
        public void RefreshStatus()
        {
            if (IsDisposed) return;

            YKGripperBase g = CurGrip;
            if (g == null)
            {
                lblValName.Text = "-";
                lblValPos.Text = "-";
                lblValTar.Text = "-";
                lblValState.Text = "-";
                lblValInit.Text = "-";
                lblValErr.Text = "-";
                return;
            }

            string strUnit = g.UnitName;
            lblValName.Text = $"{g.m_strName} / {g.TypeName} / 站号 {g.StationIndex}";

            lblValPos.Text = g.Position.ToString("0.###") + " " + strUnit;
            lblValTar.Text = g.m_TarPosMm.ToString("0.###") + " " + strUnit;

            lblValState.Text = Control_AxisPara.GripStateText(g.StateCode);
            lblValState.ForeColor = (g.StateCode == 1 || g.StateCode == 2) ? Color.ForestGreen : Color.Black;

            lblValInit.Text = g.IsInitOK ? "已初始化" : (g.InitState == 2 ? "初始化中" : "未初始化");
            lblValInit.ForeColor = g.IsInitOK ? Color.ForestGreen : Color.Red;

            lblValErr.Text = g.ErrorCode.ToString();
            lblValErr.ForeColor = (g.ErrorCode == 0) ? Color.Black : Color.Red;
        }

        private async void btnInit_Click(object sender, EventArgs e)
        {
            if (RunInit == null) return;

            YKGripperBase g = CurGrip;
            if (g == null) { MessageBox.Show(this, "请先选择电爪", "提示"); return; }

            string strAsk = "初始化「" + g.m_strName + "」：" + "\r\n\r\n"
                          + "程序会先把托着它的 Z 轴（或上下气缸）抬到安全高度，再写 G0 让它自己走一趟参考位。" + "\r\n"
                          + "开合与旋转是同一个站号，会一起归零。" + "\r\n\r\n"
                          + "请确认：气源正常、行程内没有人、夹爪上没有工件。确定开始？";

            await RequestInitAsync("电爪初始化", strAsk);
        }

        private async void btnHome_Click(object sender, EventArgs e)
        {
            if (RunInit == null) return;

            YKGripperBase g = CurGrip;
            if (g == null) { MessageBox.Show(this, "请先选择电爪", "提示"); return; }

            //电爪没有独立原点开关，“回原”就是重新走参考位；没初始化过就先初始化
            if (!g.IsInitOK)
            {
                MessageBox.Show(this, "这支电爪还没初始化，请先点「初始化」。\r\n\r\n"
                                    + "电爪没有独立的原点感应器，回原＝重新走一趟参考位（写 G0），前提是已经初始化成功过。",
                        "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string strAsk = "回原「" + g.m_strName + "」：" + "\r\n\r\n"
                          + "会把托着它的 Z 轴（或上下气缸）抬到安全高度，再重新写 G0 走一趟参考位。" + "\r\n"
                          + "开合与旋转是同一个站号，会一起归零。" + "\r\n\r\n"
                          + "请确认：气源正常、行程内没有人、夹爪上没有工件。确定开始？";

            await RequestInitAsync("电爪回原", strAsk);
        }

        /// <summary>下标先用局部变量接住，避免 await 回来后选中项已经变了</summary>
        private Task RequestInitAsync(string strTitle, string strAsk)
        {
            int idx = m_CurIndex;
            return RunInit(strTitle, strAsk, delegate (out string strReason)
            {
                return MainData.InitOneGripperSafe(idx, out strReason);
            });
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            YKGripperBase g = CurGrip;
            if (g == null) return;

            g.StopMove();       //开合：把当前位写回 G2；旋转：写 G9=1
            RefreshStatus();
        }

        private void btnMove_Click(object sender, EventArgs e)
        {
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
            {
                MessageBox.Show(this, "设备在自动运行中，不允许移动!", "提示");
                return;
            }

            YKGripperBase g = CurGrip;
            if (g == null) { MessageBox.Show(this, "请先选择电爪", "提示"); return; }

            if (!g.IsInitOK)
            {
                MessageBox.Show(this, "这支电爪还没初始化（G100≠1），不能动作，请先点「初始化」。", "提示");
                return;
            }
            if (g.ErrorCode != 0)
            {
                MessageBox.Show(this, "电爪有错误码 " + g.ErrorCode + "，请先处理报警再动作。", "提示");
                return;
            }

            double tar = (double)numTarget.Value;
            if (!g.MoveAbsPosBaseAuto(tar))
            {
                MessageBox.Show(this, "指令下发失败：检查站号 " + g.StationIndex + " 与通讯。", "提示");
                return;
            }
            RefreshStatus();
        }

        /// <summary>快捷位置：只把数值填进输入框，动作仍要点「移动到该位置」</summary>
        private void btnQ_Click(object sender, EventArgs e)
        {
            if (numTarget == null) return;

            YKGripperBase g = CurGrip;
            bool isRot = (g is YKGripperRot);

            if (sender == btnQ0) numTarget.Value = 0;
            else if (sender == btnQ1) numTarget.Value = isRot ? 90 : 500;
            else if (sender == btnQ2) numTarget.Value = isRot ? 180 : 1000;
        }

        private static double ClampValue(double v, double min, double max)
        {
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }
    }
}
