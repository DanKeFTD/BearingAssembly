using DevComponents.DotNetBar;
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
    /// <summary>
    /// 气缸手动操作页：把机器上全部 30 个双头气缸（DoubleOutPutCylOpe）按物理左右分成两个页签，
    /// 每个页签里每个气缸一个卡片（内嵌一个 Form_DoublyCylOpe），可单独手动动作并实时显示到位状态。
    ///
    /// 左工位（A 转盘，蓝色页签，12 个）：
    ///     A1 左上料松夹、A3 左下层擦脂、A4 左供珠上下、A5 左组装松夹/左组装旋转、A6 左上层擦脂、
    ///     A到B 左搬右上下/左搬右松夹（交接搬运）、载板 左外壳/左镜头上下、搬运 G1前 / G1后
    /// 右工位（B 转盘，橙色页签，18 个）：
    ///     B1 右上下料松夹、B2 后盖翻转松夹/进退/上下/旋转、B3 右接左松夹、
    ///     B4 右供珠上下、B5 右组装松夹/顶升/后盖松夹、B6 右擦胶、B7 右固化松夹/顶升/检验进退、
    ///     B8 右半成品翻转松夹、载板 右半成品/右后盖上下、搬运 NG
    ///
    /// 布局：两个页签都没有 TableLayoutPanel，卡片是固定 237x136 的 Panel 直接摆在页面上，
    ///       位置由 LayoutCards() 按页面宽度算列数（左 12 个 6 列 x 2 行，右 18 个 6 列 x 3 行）并整块居中。
    /// </summary>
    public partial class Control_Cyl : UserControl
    {
        #region 字段

        /// <summary>卡片（气缸外壳 Panel）固定尺寸：气缸窗体 221x120，四边各留 8</summary>
        private const int CardWidth = 237;
        private const int CardHeight = 136;
        /// <summary>卡片间距（两个工位页都直接摆在页面上，没有 TableLayoutPanel）</summary>
        private const int CardGapX = 16;
        private const int CardGapY = 16;

        /// <summary>左工位气缸操作窗口（与设计器 tabPage_Left 上的 panel_xxx 一一对应）</summary>
        private readonly List<Form_DoublyCylOpe> _cylFormsLeft = new List<Form_DoublyCylOpe>();

        /// <summary>右工位气缸操作窗口（与设计器 tabPage_Right 上的 panel_xxx 一一对应）</summary>
        private readonly List<Form_DoublyCylOpe> _cylFormsRight = new List<Form_DoublyCylOpe>();

        #endregion

        #region 构造

        public Control_Cyl()
        {
            InitializeComponent();

            // 设计器里不实例化气缸窗口：MainData.DCyl_xxx 在 DesignTime 不可用
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;

            InitLeftStationCylinders();
            InitRightStationCylinders();

            // 两页都是代码排布：页面尺寸变化时重排卡片
            tabPage_Left.Resize += (s, e) => LayoutLeftCards();
            tabPage_Right.Resize += (s, e) => LayoutRightCards();
            LayoutLeftCards();
            LayoutRightCards();

            // 切页后重新排布 + 居中（页签事件在运行时再挂，避免设计器依赖 DevComponents 的事件参数类型）
            tabControl_Cyl.SelectedTabChanged += (s, e) => { LayoutAllCards(); RecenterAllCylForms(); };

            MainData.UserLogSetForm += UseLevelSetForm;
        }

        /// <summary>左工位（A 转盘侧）气缸：按顺序填 6 列 x 2 行（12 个）</summary>
        private void InitLeftStationCylinders()
        {
            // 第 1 行（6 个）：A1 → A6
            AddCyl(panel_A1左上料松夹, MainData.DCyl_左上料松夹, "A1 左上料松夹", _cylFormsLeft);
            AddCyl(panel_A3左下层擦脂, MainData.DCyl_左下层擦脂, "A3 左下层擦脂", _cylFormsLeft);
            AddCyl(panel_A4左供珠上下, MainData.DCyl_左供珠上下, "A4 左供珠上下", _cylFormsLeft);
            AddCyl(panel_A5左组装松夹, MainData.DCyl_左组装松夹, "A5 左组装松夹", _cylFormsLeft);
            AddCyl(panel_A5左组装旋转, MainData.DCyl_左组装旋转, "A5 左组装旋转", _cylFormsLeft);
            AddCyl(panel_A6左上层擦脂, MainData.DCyl_左上层擦脂, "A6 左上层擦脂", _cylFormsLeft);
            // 第 2 行（6 个）：A到B 交接 + 左侧载板 + 搬运（G1 前/后）
            AddCyl(panel_AtoB左搬右上下, MainData.DCyl_左搬右上下, "A到B 左搬右上下", _cylFormsLeft);
            AddCyl(panel_AtoB左搬右松夹, MainData.DCyl_左搬右松夹, "A到B 左搬右松夹", _cylFormsLeft);
            AddCyl(panel_载板左外壳上下, MainData.DCyl_左外壳载板上下, "载板 左外壳载板上下", _cylFormsLeft);
            AddCyl(panel_载板左镜头上下, MainData.DCyl_左镜头载板上下, "载板 左镜头载板上下", _cylFormsLeft);
            AddCyl(panel_搬运G1前, MainData.DCyl_G1前搬运, "搬运 G1前搬运", _cylFormsLeft);
            AddCyl(panel_搬运G1后, MainData.DCyl_G1后搬运, "搬运 G1后搬运", _cylFormsLeft);
        }

        /// <summary>右工位（B 转盘侧）气缸：按顺序填 6 列 x 3 行（18 个）</summary>
        private void InitRightStationCylinders()
        {
            // 第 1 行：B1 → B2 后盖翻转
            AddCyl(panel_B1右上下料松夹, MainData.DCyl_右上下料松夹, "B1 右上下料松夹", _cylFormsRight);
            AddCyl(panel_B2右后盖翻转松夹, MainData.DCyl_右后盖翻转松夹, "B2 右后盖翻转松夹", _cylFormsRight);
            AddCyl(panel_B2右后盖翻转进退, MainData.DCyl_右后盖翻转进退, "B2 右后盖翻转进退", _cylFormsRight);
            AddCyl(panel_B2右后盖翻转上下, MainData.DCyl_右后盖翻转上下, "B2 右后盖翻转上下", _cylFormsRight);
            AddCyl(panel_B2右后盖翻转旋转, MainData.DCyl_右后盖翻转旋转, "B2 右后盖翻转旋转", _cylFormsRight);
            // 第 2 行：B3 接 A7 交接 → B5 组装
            AddCyl(panel_转盘右接左松夹, MainData.DCyl_右接左松夹, "转盘 右接左松夹(B3)", _cylFormsRight);
            AddCyl(panel_B4右供珠上下, MainData.DCyl_右供珠上下, "B4 右供珠上下", _cylFormsRight);
            AddCyl(panel_B5右组装松夹, MainData.DCyl_右组装松夹, "B5 右组装松夹", _cylFormsRight);
            AddCyl(panel_B5右组装顶升, MainData.DCyl_右组装顶升, "B5 右组装顶升", _cylFormsRight);
            AddCyl(panel_B5右组装后盖松夹, MainData.DCyl_右组装后盖松夹, "B5 右组装后盖松夹", _cylFormsRight);
            // 第 3 行：B6 擦胶 → B8 成品翻转
            AddCyl(panel_B6右擦胶, MainData.DCyl_右擦胶, "B6 右擦胶", _cylFormsRight);
            AddCyl(panel_B7右固化松夹, MainData.DCyl_右固化松夹, "B7 右固化松夹", _cylFormsRight);
            AddCyl(panel_B7右固化顶升, MainData.DCyl_右固化顶升, "B7 右固化顶升", _cylFormsRight);
            AddCyl(panel_B7右固化检验进退, MainData.DCyl_右固化检验进退, "B7 右固化检验进退", _cylFormsRight);
            AddCyl(panel_B8右半成品翻转松夹, MainData.DCyl_右半成品翻转松夹, "B8 右半成品翻转松夹", _cylFormsRight);
            // 第 3 行：右侧载板 + 抛料搬运（G1后 已移到左页）
            AddCyl(panel_载板右半成品上下, MainData.DCyl_右半成品载板上下, "载板 右半成品载板上下", _cylFormsRight);
            AddCyl(panel_载板右后盖上下, MainData.DCyl_右后盖载板上下, "载板 右后盖载板上下", _cylFormsRight);
            AddCyl(panel_搬运NG, MainData.DCyl_NG搬运, "搬运 NG搬运", _cylFormsRight);
        }

        private void AddCyl(Panel panel, DoubleOutPutCylOpe cyl, string name, List<Form_DoublyCylOpe> list)
        {
            Form_DoublyCylOpe form = new Form_DoublyCylOpe(cyl, name);
            InitialCylForm(panel, form);
            // 网格拉伸时窗体在卡片里居中
            panel.Resize += (s, e) => CenterCylForm(panel, form);
            CenterCylForm(panel, form);
            list.Add(form);
        }

        private void CenterCylForm(Panel panel, Form form)
        {
            int x = (panel.ClientSize.Width - form.Width) / 2;
            int y = (panel.ClientSize.Height - form.Height) / 2;
            form.Location = new Point(x > 0 ? x : 0, y > 0 ? y : 0);
        }

        /// <summary>左工位页重排（12 张卡片，6 列 x 2 行）</summary>
        private void LayoutLeftCards()
        {
            LayoutCards(tabPage_Left, _cylFormsLeft);
        }

        /// <summary>右工位页重排（18 张卡片，6 列 x 3 行）</summary>
        private void LayoutRightCards()
        {
            LayoutCards(tabPage_Right, _cylFormsRight);
        }

        private void LayoutAllCards()
        {
            LayoutLeftCards();
            LayoutRightCards();
        }

        /// <summary>
        /// 把一页的卡片按网格摆好：卡片固定 237x136、间距 16，整块在页内居中。
        /// 两个工位页都没有 TableLayoutPanel，卡片位置全部由这里算。
        /// </summary>
        private void LayoutCards(Control page, List<Form_DoublyCylOpe> forms)
        {
            if (page == null || forms.Count == 0) return;

            int pageW = page.ClientSize.Width;
            int pageH = page.ClientSize.Height;
            if (pageW <= CardWidth || pageH <= CardHeight) return;

            int cols = PickColumns(forms.Count, pageW);
            int rows = (forms.Count + cols - 1) / cols;
            int totalW = cols * CardWidth + (cols - 1) * CardGapX;
            int totalH = rows * CardHeight + (rows - 1) * CardGapY;
            int startX = (pageW - totalW) / 2;
            int startY = (pageH - totalH) / 2;
            if (startX < CardGapX) startX = CardGapX;
            if (startY < CardGapY) startY = CardGapY;

            for (int i = 0; i < forms.Count; i++)
            {
                Panel card = forms[i].Parent as Panel;
                if (card == null) continue;
                card.Size = new Size(CardWidth, CardHeight);
                card.Location = new Point(startX + (i % cols) * (CardWidth + CardGapX),
                                          startY + (i / cols) * (CardHeight + CardGapY));
            }
        }

        /// <summary>列数：先用满宽度能放的最多列；若末行只剩 1 个就减一列，避免孤零零一张卡片</summary>
        private int PickColumns(int count, int pageWidth)
        {
            int maxCols = (pageWidth - CardGapX) / (CardWidth + CardGapX);
            if (maxCols < 1) maxCols = 1;
            if (maxCols > count) maxCols = count;

            int cols = maxCols;
            while (cols > 2 && count % cols == 1)
            {
                cols--;
            }
            return cols;
        }

        #endregion

        #region 控件嵌入

        private void InitialCylForm(Panel panel, Form_DoublyCylOpe FormCyl)
        {
            panel.Controls.Clear();
            FormCyl.TopLevel = false;
            FormCyl.Parent = this;
            panel.Controls.Add(FormCyl);
            FormCyl.Location = new Point(0, 0);
            FormCyl.Show();
        }

        #endregion

        private void Control_Cyl_Load(object sender, EventArgs e)
        {
            // 首次显示时页面已经完成布局：重排两页卡片、把气缸窗体居中
            LayoutAllCards();
            RecenterAllCylForms();
        }

        /// <summary>页签切换/尺寸变化后，把当前页的气缸窗体重新居中</summary>
        private void RecenterAllCylForms()
        {
            CenterList(_cylFormsLeft);
            CenterList(_cylFormsRight);
        }

        private void CenterList(List<Form_DoublyCylOpe> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                Control parent = list[i].Parent;
                if (parent is Panel) CenterCylForm((Panel)parent, list[i]);
            }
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

        private void timer1_Tick(object sender, EventArgs e)
        {
            // 30 个气缸逐个刷新到位状态（两个工位都刷新，切页后不会漏刷新）
            for (int i = 0; i < _cylFormsLeft.Count; i++)
            {
                _cylFormsLeft[i].ShowStatue();
            }
            for (int i = 0; i < _cylFormsRight.Count; i++)
            {
                _cylFormsRight[i].ShowStatue();
            }
        }
    }
}
