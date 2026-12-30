# -*- coding: utf-8 -*-
# 2026-12-19 点胶示教窗体：tabControl1 页签自绘扁平化 + dgv_A3 表格美化（运行期设置，不改 Designer）
import io

p = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1219删除点胶流程/MainCode/05—FormCalibration/DispenseTeach/Form_DispensTeach.cs"
s = io.open(p, "r", encoding="utf-8-sig", newline="").read()

def rep(old, new):
    global s
    assert s.count(old) == 1, (old[:50], s.count(old))
    s = s.replace(old, new)

# 1) Load 里调一次页签美化（放在 InitTeachButtons 之后、InitTeachGrid 之前）
rep(
"            this.InitTeachButtons();\r\n"
"            this.InitTeachGrid();\r\n",
"            this.InitTeachButtons();\r\n"
"            //===== 2026-12-19 新增：页签栏改自绘扁平样式（不进 Designer，加载时统一刷一次）=====\r\n"
"            this.InitTeachTabStyle();\r\n"
"            this.InitTeachGrid();\r\n"
)

# 2) InitTeachGrid 顶部调表格美化
rep(
"        private void InitTeachGrid()\r\n"
"        {\r\n"
"            try\r\n"
"            {\r\n"
"                this.dgv_A3.DataError -= dgv_A3_DataError;      // 先解绑，防止重复进窗口挂两次\r\n",
"        private void InitTeachGrid()\r\n"
"        {\r\n"
"            try\r\n"
"            {\r\n"
"                //===== 2026-12-19 新增：先把表格样式刷成统一蓝头/斑马纹风格，再绑事件、设格式 =====\r\n"
"                this.InitTeachGridStyle();\r\n"
"\r\n"
"                this.dgv_A3.DataError -= dgv_A3_DataError;      // 先解绑，防止重复进窗口挂两次\r\n"
)

# 3) 在 InitTeachGrid 之前插入两个美化的方法
anchor = "        private void InitTeachGrid()\r\n"
assert s.count(anchor) == 1

NEW = r'''        //===== 2026-12-19 新增：页签栏 + 表格美化（只改外观，不动任何示教/保存逻辑） =====
        //  主色沿用项目测高面板那套：蓝 #2F6FB0 / 浅蓝斑马纹 #F6F9FC / 选中浅蓝 #D6E6F7 / 微软雅黑
        //  注意：旧外观参数都在 Designer 里（tabControl1 未设 DrawMode；dgv_A3 是黑/白默认样式、
        //  BorderStyle=None、ColumnHeadersHeight=30、RowTemplate.Height=23、各列固定宽度合计 800），
        //  Designer 没动，下面在运行期整体覆盖，原值记在注释里备查。

        /// <summary>
        /// tabControl1 页签改自绘扁平风：选中页白底 + 顶部 3px 蓝条 + 蓝字加粗；未选中浅灰蓝底 + 灰字。
        /// 三页的页面底色统一成 #F5F7FA，跟页签、白表格拉开一点层次。
        /// </summary>
        private void InitTeachTabStyle()
        {
            this.tabControl1.DrawMode = TabDrawMode.OwnerDrawFixed;
            this.tabControl1.SizeMode = TabSizeMode.Fixed;
            // 旧版走系统默认页签（约 24px 高、宋体）；改成触摸屏好点的 124x34
            this.tabControl1.ItemSize = new Size(124, 34);
            this.tabControl1.Padding = new Point(12, 4);
            this.tabControl1.BackColor = Color.FromArgb(245, 247, 250);

            for (int i = 0; i < this.tabControl1.TabPages.Count; i++)
            {
                this.tabControl1.TabPages[i].BackColor = Color.FromArgb(245, 247, 250);
                this.tabControl1.TabPages[i].UseVisualStyleBackColor = false;
            }

            // 轨迹示教页里垫表格的 panel1 改白底：配合表格固定细边框，四周不再露出一圈灰边
            if (this.panel1 != null) this.panel1.BackColor = Color.White;

            this.tabControl1.DrawItem -= this.tabControl1_DrawItem;
            this.tabControl1.DrawItem += this.tabControl1_DrawItem;
            this.tabControl1.Invalidate();
        }

        /// <summary>页签自绘：整块铺底不内缩，页签之间无缝拼接；选中页顶部画蓝色强调条</summary>
        private void tabControl1_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl tc = sender as TabControl;
            if (tc == null || e.Index < 0 || e.Index >= tc.TabPages.Count) return;

            Graphics g = e.Graphics;
            Rectangle tab = tc.GetTabRect(e.Index);
            bool bSelected = (e.Index == tc.SelectedIndex);

            // 铺底：选中=白，未选中=浅灰蓝（比页面底色 #F5F7FA 略深，能分出页签卡片）
            Rectangle rect = new Rectangle(tab.X, tab.Y, tab.Width, tab.Height + 1);
            using (SolidBrush bg = new SolidBrush(bSelected ? Color.White : Color.FromArgb(228, 235, 244)))
            {
                g.FillRectangle(bg, rect);
            }

            if (bSelected)
            {
                using (SolidBrush accent = new SolidBrush(Color.FromArgb(47, 111, 176)))
                {
                    g.FillRectangle(accent, new Rectangle(rect.X, rect.Y, rect.Width, 3));
                }
            }
            else
            {
                // 未选中页签右侧细分隔线
                using (Pen line = new Pen(Color.FromArgb(203, 214, 226)))
                {
                    g.DrawLine(line, tab.Right - 1, tab.Top + 8, tab.Right - 1, tab.Bottom - 8);
                }
            }

            using (Font font = new Font("微软雅黑", 9.5F, bSelected ? FontStyle.Bold : FontStyle.Regular))
            {
                Color textColor = bSelected ? Color.FromArgb(47, 111, 176) : Color.FromArgb(74, 90, 106);
                TextRenderer.DrawText(g, tc.TabPages[e.Index].Text, font, tab, textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            }
        }

        /// <summary>
        /// dgv_A3 外观美化：蓝底白字表头（32 高、微软雅黑加粗居中）、单元格只留浅灰横线、
        /// 白底 + 浅蓝斑马纹、选中浅蓝底黑字、行高 23→28、列宽按原比例铺满、开双缓冲防闪。
        /// 不改列格式/列宽比例/编辑行为，示教逻辑完全不变。
        /// </summary>
        private void InitTeachGridStyle()
        {
            if (this.dgv_A3 == null) return;

            // 边框：旧 BorderStyle=None（四周靠 panel1 灰底当边框，显得脏）；改固定细边框
            this.dgv_A3.BorderStyle = BorderStyle.FixedSingle;
            this.dgv_A3.BackgroundColor = Color.White;
            this.dgv_A3.GridColor = Color.FromArgb(220, 226, 234);
            this.dgv_A3.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_A3.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.dgv_A3.EnableHeadersVisualStyles = false;

            // 表头：旧 ColumnHeadersHeight=30、系统默认灰底黑字；改蓝底白字
            this.dgv_A3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_A3.ColumnHeadersHeight = 32;
            DataGridViewCellStyle header = this.dgv_A3.ColumnHeadersDefaultCellStyle;
            header.BackColor = Color.FromArgb(47, 111, 176);
            header.ForeColor = Color.White;
            header.SelectionBackColor = Color.FromArgb(47, 111, 176);
            header.SelectionForeColor = Color.White;
            header.Alignment = DataGridViewContentAlignment.MiddleCenter;
            header.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            header.Padding = new Padding(0);

            // 数据区：旧版无字体/底色设置（系统默认 宋体9 灰白）；改微软雅黑 9 + 斑马纹 + 浅蓝选中
            DataGridViewCellStyle cell = this.dgv_A3.DefaultCellStyle;
            cell.Font = new Font("微软雅黑", 9F);
            cell.BackColor = Color.White;
            cell.ForeColor = Color.FromArgb(37, 48, 59);
            cell.SelectionBackColor = Color.FromArgb(214, 230, 247);
            cell.SelectionForeColor = Color.Black;
            cell.Padding = new Padding(4, 0, 4, 0);
            this.dgv_A3.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 249, 252);
            this.dgv_A3.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 230, 247);
            this.dgv_A3.RowTemplate.Height = 28;
            for (int i = 0; i < this.dgv_A3.Rows.Count; i++) this.dgv_A3.Rows[i].Height = 28;

            // 列宽：旧版各列固定宽合计 800（表格宽 831，右侧空一条）；按原宽度比例设置 FillWeight 后铺满
            foreach (DataGridViewColumn col in this.dgv_A3.Columns)
            {
                if (col.Width > 0) col.FillWeight = col.Width;
            }
            this.dgv_A3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // 双缓冲：刷新/重绘表格时不闪
            System.Reflection.PropertyInfo pi = typeof(DataGridView).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (pi != null) pi.SetValue(this.dgv_A3, true, null);
        }

'''

NEW = NEW.replace("\r\n", "\n").replace("\n", "\r\n")
s = s.replace(anchor, NEW + anchor)
io.open(p, "w", encoding="utf-8-sig", newline="").write(s)
print("patched OK")
