# -*- coding: utf-8 -*-
# 给 Form_DispensTeach.cs 打补丁（该文件是 GBK 无 BOM，必须按 GBK 读写，否则中文全乱）
import sys

path = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1127/MainCode/05—FormCalibration/DispenseTeach/Form_DispensTeach.cs"
raw = open(path, 'rb').read()
src = raw.decode('gbk').replace('\r\n', '\n')

def must_replace(text, old, new, tag):
    if text.count(old) != 1:
        print('FAIL', tag, 'count=', text.count(old))
        sys.exit(1)
    return text.replace(old, new)

# ---------- R1 字段 ----------
src = must_replace(src,
"""        public delegate void UpdateImageShowDelegate();

        double ImgX_上方 = 0;""",
"""        public delegate void UpdateImageShowDelegate();

        //===== 2026-11-27 修改：本页改为"点胶轨迹示教"，示教数据用 DisPenseTeachPara 单独存 =====
        //  m_CaliPara（上下相机对位参数）字段保留不动，只是不再由本页的【保存】按钮写入。
        private DisPenseTeachPara _para = new DisPenseTeachPara();

        double ImgX_上方 = 0;""", 'R1')

# ---------- R2 Load ----------
src = must_replace(src,
"""        private void Form_UpDownRelation_Load(object sender, EventArgs e)
        {
            this.ShowParaToUI();
        }""",
"""        private void Form_UpDownRelation_Load(object sender, EventArgs e)
        {
            //===== 2026-11-27 修改：打开窗口先初始化表格，再把示教数据读到表格里 =====
            this.InitTeachGrid();
            this.ShowParaToUI();
        }""", 'R2')

# ---------- R3 ShowParaToUI ----------
src = must_replace(src,
"""            try
            {
                //dinTeachPhotoX.Value = m_CaliPara.TeachUpPhotoX;""",
"""            try
            {
                //===== 2026-11-27 修改：本页显示的是点胶轨迹示教数据（上下相机那套控件已不在本页）=====
                this.LoadTeachPara();
                this.ShowTeachParaToGrid();

                //dinTeachPhotoX.Value = m_CaliPara.TeachUpPhotoX;""", 'R3')

# ---------- R4 GetParaFromUI ----------
src = must_replace(src,
"""        public void GetParaFromUI()
        {
            string strCalbStyle = m_CaliPara.m_strType;""",
"""        public void GetParaFromUI()
        {
            //===== 2026-11-27 修改：本页的"取数据"改为从示教表格取（严格模式：有非法数字就中止）=====
            this.CollectTeachParaFromGrid(true);

            string strCalbStyle = m_CaliPara.m_strType;""", 'R4')

# ---------- R5 保存按钮整块替换（按行定位，避免空白字符对不上） ----------
lines = src.split('\n')

i = None
for n, l in enumerate(lines):
    if l.strip() == 'private void btn_SavePara_Click(object sender, EventArgs e)':
        i = n
        break
if i is None:
    print('FAIL R5 未找到保存按钮')
    sys.exit(1)

j = i + 1
depth = 0
k = j
while k < len(lines):
    depth += lines[k].count('{') - lines[k].count('}')
    if depth == 0 and k > j:
        break
    k += 1
old_block = lines[i:k + 1]

new_block = [
    "        //===== 2026-11-27 修改：本页保存的是点胶轨迹示教数据（DisPenseTeachPara → DispenseTeach.ini）=====",
    "        //  原来这里存的是 m_CaliPara（上下相机对位关系），与点胶示教无关；旧代码整段注释保留在下面。",
    "        private void btn_SavePara_Click(object sender, EventArgs e)",
    "        {",
    "            this.SaveTeachPara();",
    "",
]
for l in old_block:
    if l.strip() == '':
        new_block.append('')
    elif l.startswith('            '):
        new_block.append('            //' + l[12:])
    else:
        new_block.append('        //' + l[8:])

lines[i:k + 1] = new_block
src = '\n'.join(lines)

# ---------- R6 追加示教相关方法（放在 BaseConditon 之前） ----------
anchor = """        //========================
        public bool BaseConditon()"""

methods = """        //====================================================================================
        //  点胶轨迹示教 —— 本页自己的数据通路（2026-11-27 新增）
        //  只在「表格 → DisPenseTeachPara → DispenseTeach.ini」之间流动；
        //  不读写 LinePos / StationPara.ini，也不影响点胶运行流程（流程那边本次不动）。
        //  表格列与字段的对应：起点X/Y = StartImgex/StartImgeY，终点X/Y = EndImgex/EndImgeY，
        //  起点/终点动作 = StartStation/EndStation（0 无动作 / 1 开胶 / 2 关胶）。
        //  行号（表格第 i 行）就是 DispenMovePara 的 key（1 基），不要靠遍历字典取值。
        //====================================================================================

        /// <summary>动作下拉框的显示文本，下标 = StartStation / EndStation 的值</summary>
        private static readonly string[] ActTexts = new string[] { "无动作", "开胶", "关胶" };

        /// <summary>示教数据文件：跟其它机器参数一起放 MachineParameter 目录</summary>
        private string TeachIniPath
        {
            get { return Path.Combine(Machine.MachineParaFolder, "DispenseTeach.ini"); }
        }

        /// <summary>表格初始化：挂 DataError（把下拉列的默认报错框吞掉）+ 数字列统一 3 位小数</summary>
        private void InitTeachGrid()
        {
            try
            {
                this.dgv_A3.DataError -= dgv_A3_DataError;      // 先解绑，防止重复进窗口挂两次
                this.dgv_A3.DataError += dgv_A3_DataError;

                SetColFormat("col_StartX_A3");
                SetColFormat("col_StartY_A3");
                SetColFormat("col_EndX_A3");
                SetColFormat("col_EndY_A3");
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("点胶示教表格初始化失败", ex);
            }
        }

        private void SetColFormat(string strColName)
        {
            if (this.dgv_A3 == null || !this.dgv_A3.Columns.Contains(strColName)) return;
            this.dgv_A3.Columns[strColName].DefaultCellStyle.Format = "0.000";
        }

        private void dgv_A3_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            // 单元格值不在下拉项里时，DataGridView 默认会弹一个英文错误框，现场会吓人；
            // 这里吞掉，真正的问题交给保存前的数字校验去提示。
            e.ThrowException = false;
        }

        /// <summary>读 ini → 参数对象（读不到就按类里的默认 IndexNum 生成空轨迹）</summary>
        private void LoadTeachPara()
        {
            _para.Load(TeachIniPath);
            _para.EnsureLines();        // 兜底：条数和字典对不上时补齐，表格里不会出现 null
        }

        /// <summary>参数对象 → 表格</summary>
        private void ShowTeachParaToGrid()
        {
            if (this.dgv_A3 == null) return;

            this.dgv_A3.Rows.Clear();

            for (int i = 1; i <= _para.IndexNum; i++)
            {
                LinePara lp;
                if (!_para.DispenMovePara.TryGetValue(i, out lp) || lp == null)
                {
                    lp = new LinePara();
                }

                int nRow = this.dgv_A3.Rows.Add();
                DataGridViewRow row = this.dgv_A3.Rows[nRow];

                row.Cells["col_LineNo_A3"].Value = i;
                row.Cells["col_StartX_A3"].Value = lp.StartImgex;
                row.Cells["col_StartY_A3"].Value = lp.StartImgeY;
                row.Cells["col_StartAct_A3"].Value = ActTextOf(lp.StartStation);
                row.Cells["col_EndX_A3"].Value = lp.EndImgex;
                row.Cells["col_EndY_A3"].Value = lp.EndImgeY;
                row.Cells["col_EndAct_A3"].Value = ActTextOf(lp.EndStation);
            }
        }

        /// <summary>
        /// 表格 → 参数对象。
        /// bStrict = true：遇到非数字就提示并返回 false（保存用，避免把脏数据静默变成 0）；
        /// bStrict = false：非数字按 0 处理（留给以后批量操作时用）。
        /// </summary>
        private bool CollectTeachParaFromGrid(bool bStrict)
        {
            if (this.dgv_A3 == null) return false;

            this.dgv_A3.EndEdit();          // 正在编辑的单元格先提交，否则取到的是旧值

            int nRow = this.dgv_A3.Rows.Count;
            _para.IndexNum = nRow;
            _para.DispenMovePara.Clear();

            for (int i = 0; i < nRow; i++)
            {
                DataGridViewRow row = this.dgv_A3.Rows[i];
                LinePara lp = new LinePara();

                double d = 0;
                bool ok = true;

                ok = TryGetCell(row, "col_StartX_A3", out d);
                if (!ok && bStrict) { ShowCellError(i, "col_StartX_A3", "起点X"); return false; }
                lp.StartImgex = ok ? d : 0;

                ok = TryGetCell(row, "col_StartY_A3", out d);
                if (!ok && bStrict) { ShowCellError(i, "col_StartY_A3", "起点Y"); return false; }
                lp.StartImgeY = ok ? d : 0;

                lp.StartStation = ActValueOf(row.Cells["col_StartAct_A3"].Value);

                ok = TryGetCell(row, "col_EndX_A3", out d);
                if (!ok && bStrict) { ShowCellError(i, "col_EndX_A3", "终点X"); return false; }
                lp.EndImgex = ok ? d : 0;

                ok = TryGetCell(row, "col_EndY_A3", out d);
                if (!ok && bStrict) { ShowCellError(i, "col_EndY_A3", "终点Y"); return false; }
                lp.EndImgeY = ok ? d : 0;

                lp.EndStation = ActValueOf(row.Cells["col_EndAct_A3"].Value);

                _para.DispenMovePara[i + 1] = lp;      // 行号即 key（1 基）
            }
            return true;
        }

        /// <summary>取单元格的数值：空单元格按 0 算（新增行还没填），非数字返回 false</summary>
        private bool TryGetCell(DataGridViewRow row, string strColName, out double d)
        {
            d = 0;
            if (row == null || !this.dgv_A3.Columns.Contains(strColName)) return true;

            object v = row.Cells[strColName].Value;
            if (v == null) return true;

            string str = v.ToString().Trim();
            if (str.Length == 0) return true;

            return double.TryParse(str, out d);
        }

        private void ShowCellError(int nRow, string strColName, string strTitle)
        {
            Form_Main.Instance().ShowMessage("第 " + (nRow + 1) + " 条的「" + strTitle + "」不是有效数字，请改好再保存。");
            if (this.dgv_A3.Columns.Contains(strColName))
            {
                this.dgv_A3.CurrentCell = this.dgv_A3.Rows[nRow].Cells[strColName];
            }
        }

        /// <summary>动作值 → 下拉文本（越界按"无动作"）</summary>
        private static string ActTextOf(int n)
        {
            if (n < 0 || n >= ActTexts.Length) return ActTexts[0];
            return ActTexts[n];
        }

        /// <summary>下拉文本 → 动作值（认不出按 0）</summary>
        private static int ActValueOf(object cellValue)
        {
            if (cellValue == null) return 0;

            string str = cellValue.ToString().Trim();
            for (int i = 0; i < ActTexts.Length; i++)
            {
                if (ActTexts[i] == str) return i;
            }

            int v = 0;
            if (int.TryParse(str, out v) && v >= 0 && v < ActTexts.Length) return v;
            return 0;
        }

        /// <summary>4 个坐标全 0 视为"还没示教"，保存前统计一下给个提醒</summary>
        private int CountUnTaughtLines()
        {
            int n = 0;
            for (int i = 1; i <= _para.IndexNum; i++)
            {
                LinePara lp;
                if (!_para.DispenMovePara.TryGetValue(i, out lp) || lp == null)
                {
                    n++;
                    continue;
                }
                if (Math.Abs(lp.StartImgex) < 1e-6 && Math.Abs(lp.StartImgeY) < 1e-6
                    && Math.Abs(lp.EndImgex) < 1e-6 && Math.Abs(lp.EndImgeY) < 1e-6)
                {
                    n++;
                }
            }
            return n;
        }

        /// <summary>保存示教数据：取表格 → 检查未示教 → 写 ini</summary>
        public bool SaveTeachPara()
        {
            if (!CollectTeachParaFromGrid(true)) return false;

            int nUnTaught = CountUnTaughtLines();
            if (nUnTaught > 0)
            {
                DialogResult dr = MessageBox.Show(
                    "有 " + nUnTaught + " 条轨迹的起点/终点坐标都是 0（看起来还没示教）。\\r\\n仍然保存吗？",
                    "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2, MessageBoxOptions.ServiceNotification);
                if (dr != DialogResult.Yes) return false;
            }

            bool bOk = _para.Save(TeachIniPath);
            if (bOk)
            {
                C_MessageBoxTimeOut.Show("点胶轨迹示教参数保存成功!", "提示", 900);
            }
            else
            {
                Form_Main.Instance().ShowMessage("点胶轨迹示教参数保存失败! 文件：" + TeachIniPath);
            }
            return bOk;
        }

        /// <summary>【增加轨迹】：先收表格 → 条数+1 → 重建表格并定位到新行</summary>
        private void btn_AddLine_Click(object sender, EventArgs e)
        {
            try
            {
                if (!CollectTeachParaFromGrid(true)) return;

                if (_para.IndexNum >= DisPenseTeachPara.MaxLine)
                {
                    Form_Main.Instance().ShowMessage("轨迹条数已达上限 " + DisPenseTeachPara.MaxLine + " 条。");
                    return;
                }

                _para.IndexNum++;
                _para.DispenMovePara[_para.IndexNum] = new LinePara();

                this.ShowTeachParaToGrid();

                int nRow = this.dgv_A3.Rows.Count - 1;
                if (nRow >= 0)
                {
                    this.dgv_A3.ClearSelection();
                    this.dgv_A3.CurrentCell = this.dgv_A3.Rows[nRow].Cells["col_StartX_A3"];
                    this.dgv_A3.Rows[nRow].Selected = true;
                }
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("增加轨迹失败", ex);
            }
        }

        /// <summary>【删除轨迹】：删掉选中行，后面各条自动前移，线号重排（key 保持 1..N 连续）</summary>
        private void btn_DelLine_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgv_A3.Rows.Count <= 0)
                {
                    Form_Main.Instance().ShowMessage("表格里没有可删除的轨迹。");
                    return;
                }

                if (!CollectTeachParaFromGrid(true)) return;

                int nRow = this.dgv_A3.CurrentRow == null ? -1 : this.dgv_A3.CurrentRow.Index;
                if (nRow < 0 || nRow >= _para.IndexNum)
                {
                    Form_Main.Instance().ShowMessage("请先选中要删除的那一行。");
                    return;
                }

                DialogResult dr = MessageBox.Show("确定删除第 " + (nRow + 1) + " 条轨迹吗？",
                    "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2, MessageBoxOptions.ServiceNotification);
                if (dr != DialogResult.Yes) return;

                Dictionary<int, LinePara> dicNew = new Dictionary<int, LinePara>();
                int nNew = 0;
                for (int i = 1; i <= _para.IndexNum; i++)
                {
                    if (i == nRow + 1) continue;        // 跳过被删的那条

                    LinePara lp;
                    if (!_para.DispenMovePara.TryGetValue(i, out lp)) lp = new LinePara();

                    nNew++;
                    dicNew[nNew] = lp;
                }

                _para.DispenMovePara.Clear();
                foreach (KeyValuePair<int, LinePara> kv in dicNew)
                {
                    _para.DispenMovePara[kv.Key] = kv.Value;
                }
                _para.IndexNum = nNew;

                this.ShowTeachParaToGrid();

                if (this.dgv_A3.Rows.Count > 0)
                {
                    int nSel = Math.Min(nRow, this.dgv_A3.Rows.Count - 1);
                    this.dgv_A3.ClearSelection();
                    this.dgv_A3.CurrentCell = this.dgv_A3.Rows[nSel].Cells["col_StartX_A3"];
                    this.dgv_A3.Rows[nSel].Selected = true;
                }
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("删除轨迹失败", ex);
            }
        }

""" + anchor

src = must_replace(src, anchor, methods, 'R6')

out = src.replace('\n', '\r\n').encode('gbk')
open(path, 'wb').write(out)
print('OK bytes=', len(out))
