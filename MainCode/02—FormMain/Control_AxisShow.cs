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
    public partial class Control_AxisShow : UserControl
    {
        public delegate void AxisMotStuDispDelegate();
        public Dictionary<YKAxis, LabelX> AxisLabelXDic = new Dictionary<YKAxis, LabelX>();
        /// <summary>电爪标签（电爪不是轴，单独一张表；键是电爪对象）</summary>
        public Dictionary<YKGripperBase, LabelX> GripLabelXDic = new Dictionary<YKGripperBase, LabelX>();
        public Control_AxisShow()
        {
            InitializeComponent();
            InitialAxisPosPara();
        }
        /// <summary>每页「[编号]名称」文本，只用于量最长的那个来挑字号</summary>
        private readonly Dictionary<Panel, string[]> _pageKeys = new Dictionary<Panel, string[]>();
        private readonly Dictionary<Panel, List<LabelX>> _pageLabels = new Dictionary<Panel, List<LabelX>>();

        /// <summary>字号：行高够就用 9F（与原界面一致），被压缩时才降字号</summary>
        private readonly Font _fontAxis9 = new Font("微软雅黑", 9F, FontStyle.Bold);
        private readonly Font _fontAxis85 = new Font("微软雅黑", 8.5F, FontStyle.Bold);
        private readonly Font _fontAxis8 = new Font("微软雅黑", 8F, FontStyle.Bold);

        private void Control_AxisShow_Load(object sender, EventArgs e)
        {
            // 到这里页面尺寸才真正定下来（窗体缩放 / 页签布局完成后），按实际宽高重排一次
            LayoutAllPages();
        }

        /// <summary>页签 → 它承载的 Panel</summary>
        private Panel GetPanelOfTab(TabItem tab)
        {
            if (tab == null) return null;
            if (tab.AttachedControl == tabPage_A) return panel_A;
            if (tab.AttachedControl == tabPage_B) return panel_B;
            if (tab.AttachedControl == tabPage_Silo) return panel_Silo;
            if (tab.AttachedControl == tabPage_Grip) return panel_Grip;
            return null;
        }

        /// <summary>
        /// 生成四个页签的标签：A 转盘 26 支、B 转盘 25 支、左右供料/载板 12 支、电爪 8 个。
        /// 页签上的数字由 SetTabText 按实际标签数写，数组增减时不用改设计器。
        /// 标签只创建一次；位置和大小由 LayoutAxisPage() 按「页面实际宽高」算，
        /// 算法仍是原来的 IOControPara.GetAxisLocatePos，只是 Col / 控件宽高改成按实际空间推出来。
        /// </summary>
        public void InitialAxisPosPara()
        {
            AxisLabelXDic.Clear();
            GripLabelXDic.Clear();
            _pageKeys.Clear();
            _pageLabels.Clear();

            BuildAxisPage(panel_A, MainData.AStationAxisArry);
            BuildAxisPage(panel_B, MainData.BStationAxisArry);
            BuildAxisPage(panel_Silo, MainData.SiloAxisArry);
            BuildGripPage(panel_Grip, MainData.vGripper);

            //页签上的支数一律按「实际生成了几个标签」刷新，不写死在设计器里。
            //A/B 两组原来硬写 30 / 29，实际是 26 / 25（A1+3+4+5+6+A到B、B1+2+4+5+6+8+右转盘R），
            //页签数字和里面显示的标签数对不上。
            SetTabText(tabItem_A, "A 转盘工位", panel_A);
            SetTabText(tabItem_B, "B 转盘工位", panel_B);
            SetTabText(tabItem_Silo, "左右供料 / 载板", panel_Silo);
            SetTabText(tabItem_Grip, "电爪", panel_Grip);

            // 页签尺寸变化（窗体缩放、最大化、拖动）时按新尺寸重排
            panel_A.Resize += (s, e) => LayoutAxisPage(panel_A);
            panel_B.Resize += (s, e) => LayoutAxisPage(panel_B);
            panel_Silo.Resize += (s, e) => LayoutAxisPage(panel_Silo);
            panel_Grip.Resize += (s, e) => LayoutAxisPage(panel_Grip);
            // 控件自身尺寸变化也要重排（控件没 Dock 时，Panel 不一定收到 Resize）
            this.Resize += (s, e) => LayoutAllPages();
            // 切页再排一次：非当前页签里的 Panel 在切页前拿到的不是真实可用尺寸，
            // 只挂 Panel.Resize 容易"一次算错就一直错"（右边永远空一块）
            tabControl_AxisShow.SelectedTabChanged += (s, e) =>
            {
                Panel cur = GetPanelOfTab(tabControl_AxisShow.SelectedTab);
                if (cur != null) LayoutAxisPage(cur);
            };

            LayoutAllPages();
        }

        /// <summary>把页签文字刷成「名称 (实际标签数)」，标签数取自本页真正建出来的标签</summary>
        private void SetTabText(TabItem tab, string name, Panel panel)
        {
            if (tab == null) return;
            List<LabelX> labels;
            int n = 0;
            if (_pageLabels.TryGetValue(panel, out labels) && labels != null) n = labels.Count;
            tab.Text = $"{name} ({n})";
        }

        /// <summary>建一个统一风格的标签（轴和电爪共用）</summary>
        private LabelX CreatePosLabel(string text)
        {
            LabelX labelX = new LabelX();
            labelX.BackColor = System.Drawing.Color.White;
            labelX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
            labelX.Font = _fontAxis9;
            labelX.ForeColor = System.Drawing.Color.Black;
            labelX.Margin = new System.Windows.Forms.Padding(0);
            labelX.AutoSize = false;            // 不让 LabelX 自己按文字撑开，尺寸由布局统一给
            labelX.Visible = true;
            labelX.Text = text;
            return labelX;
        }

        /// <summary>建一页的轴标签（只建不排，位置交给 LayoutAxisPage）</summary>
        private void BuildAxisPage(Panel panel, YKAxis[] axes)
        {
            if (panel == null || axes == null) return;

            panel.SuspendLayout();
            panel.Controls.Clear();

            List<LabelX> labels = new List<LabelX>();
            List<string> keys = new List<string>();
            for (int i = 0; i < axes.Length; i++)
            {
                if (axes[i] == null) continue;

                LabelX labelX = CreatePosLabel(axes[i].m_strName);
                panel.Controls.Add(labelX);
                labels.Add(labelX);

                string unit = axes[i].movStyle == YKAxis.MovStyle.Rotate ? "deg" : "mm";
                keys.Add($"[{axes[i].m_AxisID}]{axes[i].m_strName}][C:-000.000/T:-000.000{unit}]");

                if (!AxisLabelXDic.ContainsKey(axes[i]))
                {
                    AxisLabelXDic.Add(axes[i], labelX);
                }
            }
            panel.ForeColor = System.Drawing.Color.Black;

            _pageKeys[panel] = keys.ToArray();
            _pageLabels[panel] = labels;

            panel.ResumeLayout();
        }

        /// <summary>
        /// 建电爪页的标签（电爪不是轴，走自己的字典）。
        /// 开合显示 0~1000 千分比，旋转显示角度，单位由 YKGripperBase.UnitName 给出。
        /// </summary>
        private void BuildGripPage(Panel panel, YKGripperBase[] grips)
        {
            if (panel == null || grips == null) return;

            panel.SuspendLayout();
            panel.Controls.Clear();

            List<LabelX> labels = new List<LabelX>();
            List<string> keys = new List<string>();
            for (int i = 0; i < grips.Length; i++)
            {
                if (grips[i] == null) continue;

                LabelX labelX = CreatePosLabel(grips[i].m_strName);
                panel.Controls.Add(labelX);
                labels.Add(labelX);

                keys.Add($"[{grips[i].m_AxisID}]{grips[i].m_strName}][C:-000.000/T:-000.000{grips[i].UnitName}]");

                if (!GripLabelXDic.ContainsKey(grips[i]))
                {
                    GripLabelXDic.Add(grips[i], labelX);
                }
            }
            panel.ForeColor = System.Drawing.Color.Black;

            _pageKeys[panel] = keys.ToArray();
            _pageLabels[panel] = labels;

            panel.ResumeLayout();
        }

        private void LayoutAllPages()
        {
            LayoutAxisPage(panel_A);
            LayoutAxisPage(panel_B);
            LayoutAxisPage(panel_Silo);
            LayoutAxisPage(panel_Grip);
        }

        /// <summary>
        /// 挑一个「行高放得下 + 文字宽度也放得下」的字号。
        /// 原来只看行高：行高够就用 9F，结果像"[11]右半成品翻转电导][C:0.000/T:0.000mm]"这种
        /// 长文字会被标签右边界切掉（看着也是"显示不完全"，但不是 Panel 的问题）。
        /// 量宽度用的是 _pageKeys 里预置的「最长形态」文本（含 -000.000 与单位）。
        /// </summary>
        private Font PickFont(Panel panel, int cellW, int cellH)
        {
            Font[] fonts = new Font[] { _fontAxis9, _fontAxis85, _fontAxis8 };
            int start = cellH >= 19 ? 0 : (cellH >= 17 ? 1 : 2);

            string sample = null;
            int sampleW = 0;
            string[] keys;
            if (_pageKeys.TryGetValue(panel, out keys) && keys != null)
            {
                for (int i = 0; i < keys.Length; i++)
                {
                    int w = TextRenderer.MeasureText(keys[i], _fontAxis9).Width;
                    if (w > sampleW)
                    {
                        sampleW = w;
                        sample = keys[i];
                    }
                }
            }

            for (int f = start; f < fonts.Length; f++)
            {
                if (sample == null) return fonts[f];
                if (TextRenderer.MeasureText(sample, fonts[f]).Width <= cellW - 8) return fonts[f];
            }
            return fonts[fonts.Length - 1];
        }

        /// <summary>
        /// 按页面「实际可用宽高」排一页标签。
        ///
        /// 之前右边一直空一块（三页都空、只是支数不同空得不一样）的原因有两个：
        ///   1、单元格宽度被 PreferW = 250 死卡住：30 支时列数取"能整除 30"的 6 列，
        ///      6×250 + 5×15 = 1575，而面板实际有 1800~1900 宽 → 多出来的 300 多像素
        ///      被 GetAxisLocatePos 居中摊到左右两边，看着就是右边一大片空白；
        ///   2、布局只在 Panel.Resize 里算，非当前页签 / 控件没 Dock 时拿到的是中间尺寸，
        ///      算一次就不再更新，白边就永久留在原地。
        ///
        /// 现在改成：列数按 PreferW 附近挑（保证文字宽度可读），单元格宽度用「面板实际宽度均分」
        /// 铺满，不再被 250 卡死；行放不下时先压行距、再压标签高度（最小 14）。
        /// X / Y 仍由 IOControPara.GetAxisLocatePos 计算（只有单元格宽超上限时才需要居中）。
        /// </summary>
        private void LayoutAxisPage(Panel panel)
        {
            if (panel == null) return;

            List<LabelX> labels;
            if (!_pageLabels.TryGetValue(panel, out labels) || labels.Count == 0) return;

            int n = labels.Count;
            int W = panel.ClientSize.Width;
            int H = panel.ClientSize.Height;
            if (W < 120 || H < 40) return;

            const int GapX = 15;        // 列间距（与原参数一致）
            const int PreferW = 250;    // 标签首选宽度（决定挑几列，不再限制实际宽度）
            const int PreferH = 21;     // 标签首选高度（与原参数一致）
            const int Pad = 2;          // 四周留白（原 startX/startY = 2）
            const int MinW = 90;        // 单元格最窄宽度：再窄就放不下文字了
            const int MaxW = 380;       // 单元格最宽宽度：大屏上不让它拉得过宽

            // 1、目标列数：让单元格宽度接近 PreferW（之后按实际宽度均分铺满）
            int colsTarget = (W - Pad * 2 + GapX) / (PreferW + GapX);
            if (colsTarget < 1) colsTarget = 1;
            if (colsTarget > n) colsTarget = n;

            // 2、行数下限由高度决定：标签最小 14 高、行距最小 1
            int maxRows = (H - Pad * 2 + 1) / 15;
            if (maxRows < 1) maxRows = 1;

            // 3、在目标列数附近（±2）挑最合适的列数：
            //    必须「高度放得下」且「单元格宽度在 [MinW, MaxW] 之间」；
            //    优先能整除（末行不留半截），其次离目标列数近
            int cols = 0;
            int bestScore = int.MaxValue;
            for (int c = Math.Max(1, colsTarget - 2); c <= Math.Min(n, colsTarget + 2); c++)
            {
                int rowsC = (n + c - 1) / c;
                if (rowsC > maxRows) continue;
                int wC = (W - Pad * 2 - (c - 1) * GapX) / c;
                if (wC < MinW || wC > MaxW) continue;

                int score = (n % c == 0 ? 0 : 10) + Math.Abs(c - colsTarget);
                if (score < bestScore)
                {
                    bestScore = score;
                    cols = c;
                }
            }
            if (cols <= 0) cols = colsTarget;           // 附近都不合适，退回目标列数
            // 末行只剩 1 个时，少一列让最后一行排得匀一些（但少一列后不能把高度撑爆）
            if (cols > 2 && n % cols == 1 && (n + (cols - 1) - 1) / (cols - 1) <= maxRows) cols--;
            if (cols < 1) cols = 1;
            if (cols > n) cols = n;

            int rows = (n + cols - 1) / cols;

            // 4、单元格宽度：均分页面宽度铺满（原来这里被 250 卡住，是右边空白的直接原因）
            int cellW = (W - Pad * 2 - (cols - 1) * GapX) / cols;
            if (cellW > MaxW) cellW = MaxW;             // 超上限才居中显示
            if (cellW < MinW) cellW = MinW;

            // 5、单元格高度：先 21，装不下就压行距、再压高度
            int cellH = PreferH;
            int gapY = 2;
            if (rows * cellH + (rows - 1) * gapY > H - Pad * 2)
            {
                gapY = 1;
                cellH = (H - Pad * 2 - (rows - 1) * gapY) / rows;
                if (cellH < 14) cellH = 14;
            }
            int totalH = rows * cellH + (rows - 1) * gapY;
            int startY = Pad + (H - totalH) / 2;
            if (startY < Pad) startY = Pad;

            Font font = PickFont(panel, cellW, cellH);

            IOControPara LabelPare = new IOControPara();   //这里利用了IO界面，Input标签自动生成处理对象
            LabelPare.Col = cols;
            LabelPare.ControlWidth = cellW;
            LabelPare.ControlHeight = cellH;
            LabelPare.ColCap = GapX;
            LabelPare.RowGap = gapY;
            LabelPare.DisUPDowRowDis = 0;
            LabelPare.startX = 0;
            LabelPare.startY = startY;
            LabelPare.PanelWidth = W;

            panel.SuspendLayout();
            for (int i = 0; i < n; i++)
            {
                LabelX labelX = labels[i];

                int X = 0;
                int Y = 0;
                LabelPare.indexCol = i;
                LabelPare.indexRow = 0;
                LabelPare.PortNo = i;
                LabelPare.GetAxisLocatePos(ref X, ref Y);

                labelX.Font = font;
                labelX.Size = new System.Drawing.Size(cellW, cellH);
                labelX.Location = new System.Drawing.Point(X, Y);
            }
            panel.ResumeLayout();
        }

        //轴位置显示
        public void AxisMotionStuDispFun()
        {
            if (InvokeRequired)
            {
                AxisMotStuDispDelegate d = new AxisMotStuDispDelegate(AxisMotionStuDispFun);
                BeginInvoke(d, new Object[] {});
                return;
            }

            for (int i = 0; i < MainData.vAxis.Length; i++)
            {
                if (AxisLabelXDic.ContainsKey(MainData.vAxis[i]))
                {
                    string unit = "mm";
                    if (MainData.vAxis[i].movStyle == YKAxis.MovStyle.Rotate)
                    {
                        unit = "deg";
                    }
                    AxisLabelXDic[MainData.vAxis[i]].Text = $"[{MainData.vAxis[i].m_AxisID}]{MainData.vAxis[i].m_strName}][C:" + MainData.vAxis[i].m_NowPosMm.ToString("0.000") + "/T:" + MainData.vAxis[i].m_TarPosMm.ToString("0.000") + unit+"]";
                }
            }

            //电爪（开合 0~1000 千分比 / 旋转 角度）
            for (int i = 0; i < MainData.vGripper.Length; i++)
            {
                YKGripperBase g = MainData.vGripper[i];
                if (g == null) continue;
                if (GripLabelXDic.ContainsKey(g))
                {
                    GripLabelXDic[g].Text = $"[{g.m_AxisID}]{g.m_strName}][C:" + g.m_NowPosMm.ToString("0.000") + "/T:" + g.m_TarPosMm.ToString("0.000") + g.UnitName + "]";
                }
            }
            
            //if (Para_System.bRobotCurPos||true)
            //{
            //    //MainData.RobotComm.GetRobotCurPos(MainData.CurRobotPos);
            //    label_Robot.Text = $"Robot(x-y-z-a-b-c-cs):{MainData.CurRobotPos.X.ToString("#0.00")}/{MainData.CurRobotPos.Y.ToString("#0.00")}/{MainData.CurRobotPos.Z.ToString("#0.00")}/{MainData.CurRobotPos.A.ToString("#0.00")}/{MainData.CurRobotPos.B.ToString("#0.00")}/{MainData.CurRobotPos.C.ToString("#0.00")}/{MainData.CurRobotPos.CS.ToString("#0.00")}";
            //}
            //else 
            //{

            //    label_Robot.Text = "未启用实时获取机械臂坐标";
            //}
       
                //背景颜色显示
                ShowBackColor();     
        }
        //轴标签背景颜色显示
        private void ShowBackColor()
        {
            for (int i = 0; i < MainData.vAxis.Length; i++)
            {
                if (AxisLabelXDic.ContainsKey(MainData.vAxis[i]))
                {
                    if (!MainData.vAxis[i].SVON || MainData.vAxis[i].ALM || MainData.vAxis[i].PEL || MainData.vAxis[i].NEL || MainData.vAxis[i].SPEL || MainData.vAxis[i].SNEL)
                    {
                        AxisLabelXDic[MainData.vAxis[i]].BackColor = Color.Red;
                    }
                    else
                    {
                        if (!MainData.vAxis[i].m_bHomeDone && MainData.vAxis[i].m_HomeNeedHm)
                        {
                            //if (MainData.vAxis[i].CheckAxisHomeModeIsHm())
                            //{
                            //    AxisLabelXDic[MainData.vAxis[i]].BackColor = Color.Yellow;
                            //}
                            AxisLabelXDic[MainData.vAxis[i]].BackColor = MainData.vAxis[i].m_bInTarPos ? Color.LightGreen : Color.Silver;
                        }
                        else 
                        {
                            AxisLabelXDic[MainData.vAxis[i]].BackColor = MainData.vAxis[i].m_bInTarPos ? Color.LightGreen : Color.Silver;
                        }
                       
                    }
                    
                }
            }

            //电爪背景：未初始化 / 有错误码 → 红；到位或夹住 → 绿；其它（运动中）→ 灰
            for (int i = 0; i < MainData.vGripper.Length; i++)
            {
                YKGripperBase g = MainData.vGripper[i];
                if (g == null) continue;
                if (!GripLabelXDic.ContainsKey(g)) continue;

                if (!g.IsInitOK || g.ErrorCode != 0)
                {
                    GripLabelXDic[g].BackColor = Color.Red;
                }
                else
                {
                    GripLabelXDic[g].BackColor = (g.m_bNormalStop || g.IsObjectGripped) ? Color.LightGreen : Color.Silver;
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.AxisMotionStuDispFun();
        }
    }
}
