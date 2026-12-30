using MotionCardDll.YK;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AttachMachine
{


    // 定义无参数的委托
   // public delegate void GetSiloPos();
    public partial class Form_2SiloPara : DevComponents.DotNetBar.Metro.MetroForm
    {
        // 核心字段：料仓配置接口（统一适配不同料仓）
        private readonly ISioParaConfig _siloConfig;
        YKAxis MoveZ;
        YKAxis MoveUpY;
        YKAxis MoveDownY;
        SiloMovePara SiloPara;

        // 嵌入UI：双头气缸操作卡 + 自定义轴操作面板（对象由 ISioParaConfig 从外部传入，4 个料仓共用本窗口）
        private Form_DoublyCylOpe form_SiloCyl;
        private Form_AxisControlDefine form_AxisControlDefine;
        //FeedPosPara FeedPos;
        #region 常量定义（替代魔法值，便于统一维护）
        /// <summary>参数保存成功提示时间（毫秒）</summary>
        private const int SaveSuccessDelay = 700;
        #endregion
        #region 依赖注入（解耦主窗体依赖）
        // 通过属性注入主窗体实例，避免直接访问静态类
        private readonly Form_Main MainForm;
        #endregion
        public Form_2SiloPara(Form_Main mainForm, ISioParaConfig siloConfig)
        {
            InitializeComponent();
            MainForm = mainForm ;
            _siloConfig = siloConfig;
            InitSiloParams();
            InitEmbeddedUI();
            MainData.UserLogSetForm += UseLevelSetForm;

        }

        /// <summary>
        /// 嵌入双头气缸操作UI与自定义轴操作UI（参照 A 工位参数页 Form_A1FeedPos）。
        /// 气缸与轴数组均由配置对象传入，使本窗口可被多个料仓复用。
        /// </summary>
        private void InitEmbeddedUI()
        {
            // 双头气缸：显示名取料仓物料名，便于区分不同料仓
            var cyl = _siloConfig.FeedCyl;
            if (cyl != null && panel_Cyl != null)
            {
                form_SiloCyl = new Form_DoublyCylOpe(cyl, $"{SiloPara.MatName}载板上下");
                EmbedForm(panel_Cyl, form_SiloCyl);
            }

            // 自定义轴操作UI：仅显示该料仓相关轴
            var axes = _siloConfig.FeedAxes;
            if (axes != null && axes.Length > 0 && panel_Axis != null)
            {
                form_AxisControlDefine = new Form_AxisControlDefine(axes);
                EmbedForm(panel_Axis, form_AxisControlDefine);
            }
        }

        /// <summary>
        /// 将子窗体以非顶级方式嵌入到指定 Panel（与 A 工位参数页逻辑一致）
        /// </summary>
        private void EmbedForm(Panel panel, Form child)
        {
            panel.Controls.Clear();
            child.TopLevel = false;
            child.Parent = this;
            panel.Controls.Add(child);
            child.Location = new Point(0, 0);
            child.Show();
        }
        /// <summary>
        /// 初始化料仓参数（从接口赋值到本地字段）
        /// </summary>
        private void InitSiloParams()
        {
            SiloPara = _siloConfig.SiloPara;
            MoveZ = _siloConfig.SiloZ;
            MoveUpY = _siloConfig.UpFeedY;
            MoveDownY = _siloConfig.DownFeedY;
        }
        public void UseLevelSetForm(int UserLevel)
        {
            if (UserLevel == (int)User.UserLevelEnum.EquipEngineer || UserLevel == (int)User.UserLevelEnum.Manager)
            {
                this.Enabled = true;
            }
            else
            {
                this.Enabled = false;
            }
        }

        public Form_2SiloPara() { }
        private void Form_1仓储_Load(object sender, EventArgs e)
        {

        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (!MainData.MotionCard0.m_bInitOK) return;

                // 刷新双头气缸到位/输出状态
                form_SiloCyl?.ShowStatue();

                ShowStatus();
            }
            catch
            {
                // 控制卡/轴未就绪时忽略，等待下个周期
            }
        }
        /// <summary>
        /// 获取轴是否到位
        /// </summary>
        /// <param name="Axis"></param>
        /// <param name="targetPos"></param>
        /// <returns></returns>
        private bool IsPositionMatched(YKAxis Axis, double targetPos)
        {
            return Math.Abs(Axis.m_NowPosMm - targetPos) <= Axis.m_AllowDeviation;
        }
        public void ShowStatus()
        {
            //料仓Z轴位置到位提示
            label_上板接料Z.BackColor = IsPositionMatched(MoveZ, SiloPara.SiloUpFirstZ) ? Color.LightGreen : Color.Transparent;
            label_检层首层Z.BackColor = IsPositionMatched(MoveZ, SiloPara.SiloCheckFirstZ) ? Color.LightGreen : Color.Transparent;
            label_待料Z.BackColor = IsPositionMatched(MoveZ, SiloPara.SiloWaitZ) ? Color.LightGreen : Color.Transparent;
            label_下板接料Z.BackColor = IsPositionMatched(MoveZ, SiloPara.SiloDownFirstZ) ? Color.LightGreen : Color.Transparent;

            //上板Y轴位置到位提示
            label_上取料Y.BackColor = IsPositionMatched(MoveUpY, SiloPara.TrayPickUpY) ? Color.LightGreen : Color.Transparent;
            label_上等待Y.BackColor = IsPositionMatched(MoveUpY, SiloPara.TrayPickWaitUpY) ? Color.LightGreen : Color.Transparent;
            label_上工作Y.BackColor = IsPositionMatched(MoveUpY, SiloPara.TrayPickWorkUpY) ? Color.LightGreen : Color.Transparent;

            //下板Y轴位置到位提示
            label_下取料Y.BackColor = IsPositionMatched(MoveDownY, SiloPara.TrayPickDownY) ? Color.LightGreen : Color.Transparent;
            label_下等待Y.BackColor = IsPositionMatched(MoveDownY, SiloPara.TrayPickWaitDownY) ? Color.LightGreen : Color.Transparent;
            label_下工作Y.BackColor = IsPositionMatched(MoveDownY, SiloPara.TrayPickWorkDownY) ? Color.LightGreen : Color.Transparent;
        }
        /// <summary>
        /// 记录参数变更并更新配置
        /// </summary>
        /// <typeparam name="T">参数类型</typeparam>
        /// <param name="paramName">参数名称</param>
        /// <param name="oldVal">旧值</param>
        /// <param name="newVal">新值</param>
        /// <param name="updateAction">更新配置的委托</param>
        private void RecordParamChange<T>(string paramName, T oldVal, T newVal, Action<T> updateAction)
        {
            if (!Equals(oldVal, newVal))
            {
                MainForm?.AddModifyRecord(paramName, oldVal.ToString(), newVal.ToString());
                updateAction?.Invoke(newVal);
            }
        }
        public void GetParaFromUI()
        {
            RecordParamChange($"料仓[{SiloPara.MatName}]—料仓层数", SiloPara.SiloNum, (int)iin_料仓层数.Value, val => SiloPara.SiloNum = val);
            RecordParamChange($"料仓[{SiloPara.MatName}]—层间距", SiloPara.SiloDis, (double)din_料仓间距.Value, val => SiloPara.SiloDis = val);
            RecordParamChange($"料仓[{SiloPara.MatName}]—供料偏移Z", SiloPara.SiloFeedOffsetZ, (double)din_供料偏移Z.Value, val => SiloPara.SiloFeedOffsetZ = val);

            RecordParamChange($"料仓[{SiloPara.MatName}]—上板接料位置Z", SiloPara.SiloUpFirstZ, (double)din_上板接料Z.Value, val => SiloPara.SiloUpFirstZ = val);
            RecordParamChange($"料仓[{SiloPara.MatName}]—检层首层位置Z", SiloPara.SiloCheckFirstZ, (double)din_检层首层Z.Value, val => SiloPara.SiloCheckFirstZ = val);
            RecordParamChange($"料仓[{SiloPara.MatName}]—料仓待料位置Z", SiloPara.SiloWaitZ, (double)din_待料Z.Value, val => SiloPara.SiloWaitZ = val);
            RecordParamChange($"料仓[{SiloPara.MatName}]—下板接料位置Z", SiloPara.SiloDownFirstZ, (double)din_下板接料Z.Value, val => SiloPara.SiloDownFirstZ = val);

            RecordParamChange($"料仓[{SiloPara.MatName}]—上板取料位置Y", SiloPara.TrayPickUpY, (double)din_上取料Y.Value, val => SiloPara.TrayPickUpY = val);
            RecordParamChange($"料仓[{SiloPara.MatName}]—上板等待位置Y", SiloPara.TrayPickWaitUpY, (double)din_上等待Y.Value, val => SiloPara.TrayPickWaitUpY = val);
            RecordParamChange($"料仓[{SiloPara.MatName}]—上板工作位置Y", SiloPara.TrayPickWorkUpY, (double)din_上工作Y.Value, val => SiloPara.TrayPickWorkUpY = val);

            RecordParamChange($"料仓[{SiloPara.MatName}]—下板取料位置Y", SiloPara.TrayPickDownY, (double)din_下取料Y.Value, val => SiloPara.TrayPickDownY = val);
            RecordParamChange($"料仓[{SiloPara.MatName}]—下板等待位置Y", SiloPara.TrayPickWaitDownY, (double)din_下等待Y.Value, val => SiloPara.TrayPickWaitDownY = val);
            RecordParamChange($"料仓[{SiloPara.MatName}]—下板工作位置Y", SiloPara.TrayPickWorkDownY, (double)din_下工作Y.Value, val => SiloPara.TrayPickWorkDownY = val);
        }
        public void ShowParaToUI()
        {
            try
            {
                iin_料仓层数.Value = SiloPara.SiloNum;
                din_料仓间距.Value = SiloPara.SiloDis;
                din_供料偏移Z.Value = SiloPara.SiloFeedOffsetZ;

                din_上板接料Z.Value = SiloPara.SiloUpFirstZ;
                din_检层首层Z.Value = SiloPara.SiloCheckFirstZ;
                din_待料Z.Value = SiloPara.SiloWaitZ;
                din_下板接料Z.Value = SiloPara.SiloDownFirstZ;

                din_上取料Y.Value = SiloPara.TrayPickUpY;
                din_上等待Y.Value = SiloPara.TrayPickWaitUpY;
                din_上工作Y.Value = SiloPara.TrayPickWorkUpY;

                din_下取料Y.Value = SiloPara.TrayPickDownY;
                din_下等待Y.Value = SiloPara.TrayPickWaitDownY;
                din_下工作Y.Value = SiloPara.TrayPickWorkDownY;
            }
            catch (Exception ex)
            {
                Form_Main.Instance().ShowMessage("料仓搬运参数显示出错catch!");
            }
        }
        private void btn_SavePara_Click(object sender, EventArgs e)
        {
            try
            {
                if (CPath.ProductName == "")
                {
                    Form_Main.Instance().ShowMessage("产品为空，无法保存", 0);
                    return;
                }
                // 1. 校验产品名称是否为空
                if (string.IsNullOrWhiteSpace(CPath.ProductName))
                {
                    MainForm?.ShowMessage("产品为空，无法保存", 0);
                    return;
                }

                this.GetParaFromUI();
                SiloPara.WritePara(CPath.TrayParaFolderPath);
                //FeedPos.WritePara(CPath.StationParaFilePath);
                C_MessageBoxTimeOut.Show("参数保存成功", "提示", SaveSuccessDelay);
            }
            catch
            {
                Form_Main.Instance().ShowMessage("参数保存失败catch！");
            }
        }

        public bool BaseConditon()
        {
            try
            {
                if (!MainData.MotionCard0.m_bInitOK)
                {
                    MessageBox.Show("控制卡未连上！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                    return false;
                }
                if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
                {
                    MessageBox.Show("设备正在自动运行中，无法进行此操作！", "提示");
                    return false; ;
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// 通用方法：点击标签后控制轴移动到目标位置
        /// </summary>
        /// <param name="Axis">目标轴</param>
        /// <param name="tarPos">目标位置</param>
        /// <param name="posDesc">位置描述（用于确认框提示）</param>
        private void MoveAxisToPos(YKAxis Axis, double tarPos, string posDesc)
        {
            if (!BaseConditon()) return;

            if (MessageBox.Show(Form_Main.Instance(), $"确定{Axis.m_strName}要移动到{posDesc}({tarPos:F3})？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            Axis.MoveAbsPosBaseManual(tarPos);
        }

        #region 料仓Z轴位置（点击标签移动轴，写入按钮获取当前位置）
        private void label_上板接料Z_Click(object sender, EventArgs e)
        {
            MoveAxisToPos(MoveZ, din_上板接料Z.Value, "上板接料位置Z");
        }

        private void label_检层首层Z_Click(object sender, EventArgs e)
        {
            MoveAxisToPos(MoveZ, din_检层首层Z.Value, "检层首层位置Z");
        }

        private void label_待料Z_Click(object sender, EventArgs e)
        {
            MoveAxisToPos(MoveZ, din_待料Z.Value, "料仓待料位置Z");
        }

        private void label_下板接料Z_Click(object sender, EventArgs e)
        {
            MoveAxisToPos(MoveZ, din_下板接料Z.Value, "下板接料位置Z");
        }

        private void bt_Up_上板接料Z_Click(object sender, EventArgs e)
        {
            UpdatePositionFromAxis(ref din_上板接料Z, MoveZ.m_NowPosMm, "上板接料位置Z");
        }

        private void bt_Up_检层首层Z_Click(object sender, EventArgs e)
        {
            UpdatePositionFromAxis(ref din_检层首层Z, MoveZ.m_NowPosMm, "检层首层位置Z");
        }

        private void bt_Up_待料Z_Click(object sender, EventArgs e)
        {
            UpdatePositionFromAxis(ref din_待料Z, MoveZ.m_NowPosMm, "料仓待料位置Z");
        }

        private void bt_Up_下板接料Z_Click(object sender, EventArgs e)
        {
            UpdatePositionFromAxis(ref din_下板接料Z, MoveZ.m_NowPosMm, "下板接料位置Z");
        }
        #endregion

        #region 上板Y轴位置（点击标签移动轴，写入按钮获取当前位置）
        private void label_上取料Y_Click(object sender, EventArgs e)
        {
            MoveAxisToPos(MoveUpY, din_上取料Y.Value, "上板取料位置Y");
        }

        private void label_上等待Y_Click(object sender, EventArgs e)
        {
            MoveAxisToPos(MoveUpY, din_上等待Y.Value, "上板等待位置Y");
        }

        private void label_上工作Y_Click(object sender, EventArgs e)
        {
            MoveAxisToPos(MoveUpY, din_上工作Y.Value, "上板工作位置Y");
        }

        private void bt_Up_上取料Y_Click(object sender, EventArgs e)
        {
            UpdatePositionFromAxis(ref din_上取料Y, MoveUpY.m_NowPosMm, "上板取料位置Y");
        }

        private void bt_Up_上等待Y_Click(object sender, EventArgs e)
        {
            UpdatePositionFromAxis(ref din_上等待Y, MoveUpY.m_NowPosMm, "上板等待位置Y");
        }

        private void bt_Up_上工作Y_Click(object sender, EventArgs e)
        {
            UpdatePositionFromAxis(ref din_上工作Y, MoveUpY.m_NowPosMm, "上板工作位置Y");
        }
        #endregion

        #region 下板Y轴位置（点击标签移动轴，写入按钮获取当前位置）
        private void label_下取料Y_Click(object sender, EventArgs e)
        {
            MoveAxisToPos(MoveDownY, din_下取料Y.Value, "下板取料位置Y");
        }

        private void label_下等待Y_Click(object sender, EventArgs e)
        {
            MoveAxisToPos(MoveDownY, din_下等待Y.Value, "下板等待位置Y");
        }

        private void label_下工作Y_Click(object sender, EventArgs e)
        {
            MoveAxisToPos(MoveDownY, din_下工作Y.Value, "下板工作位置Y");
        }

        private void bt_Up_下取料Y_Click(object sender, EventArgs e)
        {
            UpdatePositionFromAxis(ref din_下取料Y, MoveDownY.m_NowPosMm, "下板取料位置Y");
        }

        private void bt_Up_下等待Y_Click(object sender, EventArgs e)
        {
            UpdatePositionFromAxis(ref din_下等待Y, MoveDownY.m_NowPosMm, "下板等待位置Y");
        }

        private void bt_Up_下工作Y_Click(object sender, EventArgs e)
        {
            UpdatePositionFromAxis(ref din_下工作Y, MoveDownY.m_NowPosMm, "下板工作位置Y");
        }
        #endregion

        /// <summary>
        /// 通用方法：从轴当前位置更新UI数值控件
        /// </summary>
        /// <param name="numericUpDown">目标UI控件（显示位置的NumericUpDown）</param>
        /// <param name="currentAxisPos">轴的当前位置（毫米）</param>
        /// <param name="positionDesc">位置描述（用于确认框提示，如"料仓首层位"）</param>
        private void UpdatePositionFromAxis(ref DevComponents.Editors.DoubleInput numericUpDown, double currentAxisPos, string positionDesc)
        {
            // 1. 校验参数合法性（避免空引用或无效控件）
            if (numericUpDown == null)
            {
                MainForm?.ShowMessage($"更新失败：目标UI控件未初始化", 0);
                return;
            }

            // 2. 弹出确认框，询问用户是否更新
            var confirmResult = MessageBox.Show(
                MainForm,
                $"确认将【{positionDesc}】更新为当前轴位置（{currentAxisPos:F3} mm）吗？",
                "位置更新确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            // 3. 若用户确认，则更新UI控件值
            if (confirmResult == DialogResult.Yes)
            {
                try
                {

                    numericUpDown.Value = currentAxisPos;
                }
                catch (Exception ex)
                {
                    MainForm?.ShowMessage($"更新【{positionDesc}】失败：{ex.Message}", 0);
                }
            }
        }
    }
}
