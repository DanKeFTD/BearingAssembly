using MotionCardDll.YK;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AttachMachine
{


    // 定义无参数的委托
    public partial class Form_SiloParAll : DevComponents.DotNetBar.Metro.MetroForm
    {

        // 4 个料仓参数子页面（每个对应一个标签页）
        public Form_2SiloPara formShellSilo = null;   // 外壳料仓
        public Form_2SiloPara formLensSilo = null;    // 镜头料仓
        public Form_2SiloPara formOkProSilo = null;   // 成品料仓
        public Form_2SiloPara formCapSilo = null;     // 盖子料仓

        // 第 5 页：料盘取放料 Z 参数（PickPutPara.cs 的 A/B 两侧参数，保存/读取 PickPutPara.ini）
        public Form_PickPutPara formPickPutPara = null;

        #region 常量定义（替代，便于统一维护）
        /// <summary>参数保存成功提示时间（毫秒）</summary>
        private const int SaveSuccessDelay = 700;
        #endregion
        #region 依赖注入（解耦主窗体依赖）
        // 通过属性注入主窗体实例，避免直接访问静态类
        private readonly Form_Main MainForm;

        // 位置更新委托（替代原注释的 GetSiloPos）
        public Action UpdateSiloPosition { get; set; }
        #endregion
        public Form_SiloParAll(Form_Main mainForm)
        {
            InitializeComponent();
            MainForm = mainForm ?? throw new ArgumentNullException(nameof(mainForm), "主窗体实例不可为 null");

            // 4 个料仓各自实例化一个参数子页面，嵌入对应标签页
            formShellSilo = new Form_2SiloPara(mainForm, new ShellSiloPara());
            InitialSiloForm(tabPage_Shell, formShellSilo);

            formLensSilo = new Form_2SiloPara(mainForm, new LensSiloPara());
            InitialSiloForm(tabPage_Lens, formLensSilo);

            formOkProSilo = new Form_2SiloPara(mainForm, new OKProSiloPara());
            InitialSiloForm(tabPage_OKPro, formOkProSilo);

            formCapSilo = new Form_2SiloPara(mainForm, new CapSiloPara());
            InitialSiloForm(tabPage_Cap, formCapSilo);

            //===== 2026-12-29 修改：取放料Z参数页签已删除（三张表搬到 A1 / B1 工位参数页），
            //      这里不再创建 Form_PickPutPara；旧代码保留在下面注释里，恢复时取消注释即可 =====
            //// 取放料Z参数页（料盘上下料的 A/B 两侧 Z 参数，独立 ini，不走料仓参数）
            //formPickPutPara = new Form_PickPutPara(mainForm);
            //InitialSiloForm(tabPage_PickPut, formPickPutPara);

            MainData.UserLogSetForm += UseLevelSetForm;

        }
        private void InitialSiloForm(Control panel, Form siloForm)
        {
            panel.Controls.Clear();
            siloForm.TopLevel = false;
            siloForm.Parent = this;
            // 子页面内部为绝对坐标布局（固定约 1361×735），保持固定尺寸定位，避免拉伸错位
            panel.Controls.Add(siloForm);
            siloForm.Location = new Point(2, 8);
            siloForm.Show();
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
        public Form_SiloParAll() { }

        public void ShowALlParaToUI()
        {
            formShellSilo?.ShowParaToUI();
            formLensSilo?.ShowParaToUI();
            formOkProSilo?.ShowParaToUI();
            formCapSilo?.ShowParaToUI();
            //formPickPutPara?.ShowParaToUI();   //===== 2026-12-29 修改：取放料Z参数页签已删除 =====
        }

        private void Form_AllSIlo_Load(object sender, EventArgs e)
        {
            ShowALlParaToUI();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            
        }


    }
}
