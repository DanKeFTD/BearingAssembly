# -*- coding: utf-8 -*-
# 2026-12-19 点胶示教窗体：tabControl1 页签加鼠标悬停高亮（未选中页签悬停变浅蓝底 + 底部蓝条 + 蓝字 + 手型）
import io

p = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1219删除点胶流程/MainCode/05—FormCalibration/DispenseTeach/Form_DispensTeach.cs"
s = io.open(p, "r", encoding="utf-8-sig", newline="").read()

def rep(old, new):
    global s
    assert s.count(old) == 1, (old[:60], s.count(old))
    s = s.replace(old, new)

# 0) 补丁内新旧片段统一 CRLF
def crlf(t):
    return t.replace("\r\n", "\n").replace("\n", "\r\n")

# 1) 类级字段：记录当前鼠标悬停的页签下标
rep(
"        //===== 2026-12-19 新增：页签栏 + 表格美化（只改外观，不动任何示教/保存逻辑） =====\r\n",
crlf(r'''        //===== 2026-12-19 新增：页签悬停高亮状态——鼠标当前压着的页签下标，-1 = 不在任何页签上 =====
        private int m_nHoverTabIdx = -1;

        //===== 2026-12-19 新增：页签栏 + 表格美化（只改外观，不动任何示教/保存逻辑） =====
''')
)

# 2) InitTeachTabStyle 里补绑 MouseMove / MouseLeave
rep(
crlf(r'''            this.tabControl1.DrawItem -= this.tabControl1_DrawItem;
            this.tabControl1.DrawItem += this.tabControl1_DrawItem;
            this.tabControl1.Invalidate();
'''),
crlf(r'''            this.tabControl1.DrawItem -= this.tabControl1_DrawItem;
            this.tabControl1.DrawItem += this.tabControl1_DrawItem;
            this.tabControl1.Invalidate();

            //===== 2026-12-19 新增：悬停高亮要自己记鼠标在哪个页签上（TabControl 不自带 Hover 事件，只能 GetTabRect 命中）=====
            this.m_nHoverTabIdx = -1;
            this.tabControl1.MouseMove -= this.tabControl1_MouseMove;
            this.tabControl1.MouseMove += this.tabControl1_MouseMove;
            this.tabControl1.MouseLeave -= this.tabControl1_MouseLeave;
            this.tabControl1.MouseLeave += this.tabControl1_MouseLeave;
''')
)

# 3) DrawItem：铺底加悬停色
rep(
crlf(r'''            // 铺底：选中=白，未选中=浅灰蓝（比页面底色 #F5F7FA 略深，能分出页签卡片）
            Rectangle rect = new Rectangle(tab.X, tab.Y, tab.Width, tab.Height + 1);
            using (SolidBrush bg = new SolidBrush(bSelected ? Color.White : Color.FromArgb(228, 235, 244)))
            {
                g.FillRectangle(bg, rect);
            }
'''),
crlf(r'''            //===== 2026-12-19 修改：铺底增加悬停态——未选中页签悬停变浅蓝 #D6E6F7（旧代码保留在下面注释里）=====
            //// 铺底：选中=白，未选中=浅灰蓝（比页面底色 #F5F7FA 略深，能分出页签卡片）
            //Rectangle rect = new Rectangle(tab.X, tab.Y, tab.Width, tab.Height + 1);
            //using (SolidBrush bg = new SolidBrush(bSelected ? Color.White : Color.FromArgb(228, 235, 244)))
            //{
            //    g.FillRectangle(bg, rect);
            //}
            // 悬停只作用于未选中页签：选中页本来就是白底+蓝条，不再叠高亮
            bool bHover = (!bSelected && e.Index == m_nHoverTabIdx);
            // 铺底：选中=白，未选中=浅灰蓝，悬停=浅蓝（与表格选中行 #D6E6F7 同色，视觉成一套）
            Rectangle rect = new Rectangle(tab.X, tab.Y, tab.Width, tab.Height + 1);
            Color backColor = bSelected ? Color.White : (bHover ? Color.FromArgb(214, 230, 247) : Color.FromArgb(228, 235, 244));
            using (SolidBrush bg = new SolidBrush(backColor))
            {
                g.FillRectangle(bg, rect);
            }
''')
)

# 4) 未选中分支：悬停时画底部蓝条 + 上/左细描边
rep(
crlf(r'''            else
            {
                // 未选中页签右侧细分隔线
                using (Pen line = new Pen(Color.FromArgb(203, 214, 226)))
                {
                    g.DrawLine(line, tab.Right - 1, tab.Top + 8, tab.Right - 1, tab.Bottom - 8);
                }
            }
'''),
crlf(r'''            //===== 2026-12-19 修改：未选中页签拆出悬停分支（底部 3px 浅蓝条 + 顶部/左侧细描边），旧分支保留在下面注释里 =====
            //else
            //{
            //    // 未选中页签右侧细分隔线
            //    using (Pen line = new Pen(Color.FromArgb(203, 214, 226)))
            //    {
            //        g.DrawLine(line, tab.Right - 1, tab.Top + 8, tab.Right - 1, tab.Bottom - 8);
            //    }
            //}
            else if (bHover)
            {
                // 悬停：底部 3px 浅蓝条 + 上/左细描边，和选中页的顶部蓝条区分开
                using (SolidBrush hoverBar = new SolidBrush(Color.FromArgb(110, 156, 208)))
                {
                    g.FillRectangle(hoverBar, new Rectangle(rect.X, rect.Bottom - 3, rect.Width, 3));
                }
                using (Pen border = new Pen(Color.FromArgb(183, 208, 234)))
                {
                    g.DrawLine(border, tab.Left, tab.Top, tab.Right - 1, tab.Top);
                    g.DrawLine(border, tab.Left, tab.Top, tab.Left, tab.Bottom - 3);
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
''')
)

# 5) 文字颜色：悬停变蓝字
rep(
crlf(r'''            using (Font font = new Font("微软雅黑", 9.5F, bSelected ? FontStyle.Bold : FontStyle.Regular))
            {
                Color textColor = bSelected ? Color.FromArgb(47, 111, 176) : Color.FromArgb(74, 90, 106);
'''),
crlf(r'''            using (Font font = new Font("微软雅黑", 9.5F, bSelected ? FontStyle.Bold : FontStyle.Regular))
            {
                //===== 2026-12-19 修改：悬停文字改深蓝加粗（旧：未选中一律灰字；旧行保留在下面注释里）=====
                //Color textColor = bSelected ? Color.FromArgb(47, 111, 176) : Color.FromArgb(74, 90, 106);
                Color textColor = bSelected ? Color.FromArgb(47, 111, 176)
                                : (bHover ? Color.FromArgb(31, 78, 130) : Color.FromArgb(74, 90, 106));
''')
)

# 6) 在 DrawItem 方法后面追加 MouseMove / MouseLeave 两个事件（Look at anchor：DrawItem 结尾 + InitTeachGridStyle 注释头）
anchor = crlf(r'''        /// <summary>
        /// dgv_A3 外观美化：蓝底白字表头（32 高、微软雅黑加粗居中）、单元格只留浅灰横线、
''')
assert s.count(anchor) == 1

HANDLERS = crlf(r'''        /// <summary>
        /// 鼠标在页签栏上移动：用 GetTabRect 命中判断压着哪个页签，变了就只重画旧/新两个页签（不刷整条栏，少闪）。
        /// 悬停在未选中页签上变手型光标，提示可点。
        /// </summary>
        private void tabControl1_MouseMove(object sender, MouseEventArgs e)
        {
            TabControl tc = sender as TabControl;
            if (tc == null) return;

            int nNew = -1;
            for (int i = 0; i < tc.TabPages.Count; i++)
            {
                if (tc.GetTabRect(i).Contains(e.Location))
                {
                    nNew = i;
                    break;
                }
            }

            if (nNew == m_nHoverTabIdx) return;

            int nOld = m_nHoverTabIdx;
            m_nHoverTabIdx = nNew;
            if (nOld >= 0 && nOld < tc.TabPages.Count) tc.Invalidate(tc.GetTabRect(nOld));
            if (nNew >= 0) tc.Invalidate(tc.GetTabRect(nNew));

            tc.Cursor = (nNew >= 0 && nNew != tc.SelectedIndex) ? Cursors.Hand : Cursors.Default;
        }

        /// <summary>鼠标离开页签栏（进了页面内容区或窗体）：取消悬停高亮并恢复默认光标</summary>
        private void tabControl1_MouseLeave(object sender, EventArgs e)
        {
            TabControl tc = sender as TabControl;
            if (tc == null || m_nHoverTabIdx < 0) return;

            int nOld = m_nHoverTabIdx;
            m_nHoverTabIdx = -1;
            if (nOld < tc.TabPages.Count) tc.Invalidate(tc.GetTabRect(nOld));
            tc.Cursor = Cursors.Default;
        }

''')

s = s.replace(anchor, HANDLERS + anchor)

io.open(p, "w", encoding="utf-8-sig", newline="").write(s)
print("hover patched OK")
