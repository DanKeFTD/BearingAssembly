# -*- coding: utf-8 -*-
# 2026-12-19 测高点参数表：列名改「基准高度/偏差高度」+ 右侧加【更新测高数据到列表】按钮（实时读本工位测头，写入选中行基准高度）
import io, os

root = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1219删除点胶流程"
base = os.path.join(root, r"MainCode\03—FormStation\MovePara\FormABStationPara")

def read(p):
    s = io.open(p, "r", encoding="utf-8-sig", newline="").read()
    return s.replace("\r\n", "\n")

def write(p, s):
    s = s.replace("\r\n", "\n").replace("\n", "\r\n")
    io.open(p, "w", encoding="utf-8-sig", newline="").write(s)

def rep(s, old, new, count=1):
    assert s.count(old) == count, (old[:70], s.count(old))
    return s.replace(old, new)

# ============================================================
# 1) MeasurePointGridBinder.cs
# ============================================================
p = os.path.join(base, "MeasurePointGridBinder.cs")
s = read(p)

s = rep(s,
'            AddTextColumn(dgv, ColBaseZ, "基准值Z", 105, false);\n'
'            AddTextColumn(dgv, ColZLimit, "偏差值Z", 105, false);\n',
'            //===== 2026-12-19 修改：列名改成「基准高度 / 偏差高度」（旧列名「基准值Z / 偏差值Z」保留在下面注释里）=====\n'
'            //AddTextColumn(dgv, ColBaseZ, "基准值Z", 105, false);\n'
'            //AddTextColumn(dgv, ColZLimit, "偏差值Z", 105, false);\n'
'            AddTextColumn(dgv, ColBaseZ, "基准高度", 105, false);\n'
'            AddTextColumn(dgv, ColZLimit, "偏差高度", 105, false);\n')

s = rep(s,
'        #region ================= 内部读写小工具 =================\n',
'''        /// <summary>
        /// 把实测高度写入表格某一行的【基准高度】格（只改表格，保存时由 Collect 写回参数对象）。
        /// 2026-12-19 新增：供 A3/A6/B6 窗口的【更新测高数据到列表】按钮用（实时读测头 → 填选中行基准高度）。
        /// </summary>
        public static void SetBaseHeight(DataGridView dgv, int row, double baseZ)
        {
            if (dgv == null || row < 0 || row >= dgv.RowCount) return;

            Set(dgv, row, ColBaseZ, baseZ);
        }

        #region ================= 内部读写小工具 =================
''')

write(p, s)
print("binder ok")

# ============================================================
# 2) 三个工位窗体
# ============================================================
FORMS = [
    ("Form_A3GluePos.cs", 0, "A3", "A3HighMeasure"),
    ("Form_A6GreasePos.cs", 1, "A6", "A6HighMeasure"),
    ("Form_B6GreasePos.cs", 2, "B6", "B6HighMeasure"),
]

for fname, idx, tag, devname in FORMS:
    p = os.path.join(base, fname)
    s = read(p)

    # --- using ---
    s = rep(s,
        'using System;\nusing System.Drawing;\n',
        'using System;\n'
        '//===== 2026-12-19 新增：按钮里用 Task.Run 后台读测高（读指令阻塞最长约 1s），避免卡住界面（新增 using）=====\n'
        'using System.Threading.Tasks;\n'
        'using System.Drawing;\n')

    # --- fields ---
    s = rep(s,
        '        private bool _measurePanelBuilt = false;\n',
        '        private bool _measurePanelBuilt = false;\n'
        '        //===== 2026-12-19 新增：【更新测高数据到列表】按钮 + 右侧实测高度显示 =====\n'
        '        private Button _btnUpdateMeasure;\n'
        '        private Label _lblCurrentMeasure;\n')

    # --- layout: lblTip down ---
    s = rep(s,
        '            lblTip.Location = new Point(514, 78);\n'
        '            lblTip.Size = new Size(128, 146);\n',
        '            //===== 2026-12-19 修改：右侧新增【更新测高数据到列表】按钮 + 实测高度显示，提示文字顺延下移并缩短高度（旧位置/尺寸保留在下面注释里）=====\n'
        '            //lblTip.Location = new Point(514, 78);\n'
        '            //lblTip.Size = new Size(128, 146);\n'
        '            lblTip.Location = new Point(514, 146);\n'
        '            lblTip.Size = new Size(128, 84);\n')

    # --- new button + label ---
    s = rep(s,
        '            _grpMeasure.Controls.Add(_dgvMeasure);\n'
        '            _grpMeasure.Controls.Add(btnTakeCur);\n'
        '            _grpMeasure.Controls.Add(lblTip);\n'
        '            this.Controls.Add(_grpMeasure);\n',
        '''            //===== 2026-12-19 新增：【更新测高数据到列表】按钮（实时读本工位测头 → 填到选中行的基准高度）=====
            _btnUpdateMeasure = new Button();
            _btnUpdateMeasure.Text = "更新测高数据到列表";
            _btnUpdateMeasure.Location = new Point(514, 72);
            _btnUpdateMeasure.Size = new Size(128, 36);
            _btnUpdateMeasure.FlatStyle = FlatStyle.Flat;
            _btnUpdateMeasure.FlatAppearance.BorderSize = 0;
            _btnUpdateMeasure.BackColor = Color.FromArgb(47, 111, 176);
            _btnUpdateMeasure.ForeColor = Color.White;
            _btnUpdateMeasure.Font = new Font("微软雅黑", 8.25F);
            _btnUpdateMeasure.Cursor = Cursors.Hand;
            _btnUpdateMeasure.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 132, 202);
            _btnUpdateMeasure.FlatAppearance.MouseDownBackColor = Color.FromArgb(36, 92, 150);
            _btnUpdateMeasure.Click += btnMeasureUpdateBase_Click;

            //===== 2026-12-19 新增：右侧显示本工位测头最近一次实测高度（点按钮读到后刷新）=====
            _lblCurrentMeasure = new Label();
            _lblCurrentMeasure.Text = "实测高度：--";
            _lblCurrentMeasure.Location = new Point(514, 114);
            _lblCurrentMeasure.Size = new Size(128, 26);
            _lblCurrentMeasure.Font = new Font("微软雅黑", 8.25F, FontStyle.Bold);
            _lblCurrentMeasure.ForeColor = Color.FromArgb(90, 100, 112);
            _lblCurrentMeasure.TextAlign = ContentAlignment.MiddleCenter;
            _lblCurrentMeasure.BackColor = Color.White;
            _lblCurrentMeasure.BorderStyle = BorderStyle.FixedSingle;

            _grpMeasure.Controls.Add(_dgvMeasure);
            _grpMeasure.Controls.Add(btnTakeCur);
            _grpMeasure.Controls.Add(_btnUpdateMeasure);
            _grpMeasure.Controls.Add(_lblCurrentMeasure);
            _grpMeasure.Controls.Add(lblTip);
            this.Controls.Add(_grpMeasure);
''')

    # --- handler ---
    handler = '''        /// <summary>
        /// 【更新测高数据到列表】：读本工位测头（基恩士 %(tag)s 工位）当前实测高度 → 显示在右侧 →
        /// 确认后写入选中行的【基准高度】格（只改表格，点【保存】时由 MeasurePointGridBinder.Collect 写回参数并落盘）。
        /// 2026-12-19 新增。读指令阻塞，放后台线程，读完再回 UI 线程刷新。
        /// </summary>
        private async void btnMeasureUpdateBase_Click(object sender, EventArgs e)
        {
            try
            {
                if (_dgvMeasure == null) return;

                int row = _dgvMeasure.CurrentCell != null ? _dgvMeasure.CurrentCell.RowIndex : -1;
                if (row < 0 || row >= _dgvMeasure.RowCount)
                {
                    MessageBox.Show(this, "请先选中要更新的测高点行！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (_btnUpdateMeasure != null) _btnUpdateMeasure.Enabled = false;
                if (_lblCurrentMeasure != null)
                {
                    _lblCurrentMeasure.Text = "实测高度：读取中...";
                    _lblCurrentMeasure.ForeColor = Color.FromArgb(90, 100, 112);
                }

                double dHigh = 0;
                bool bOk = await Task.Run(() =>
                {
                    double tmp;
                    bool ok = MainData.ReadHigh(%(idx)d, out tmp);      // 下标 %(idx)d = %(tag)s工位
                    dHigh = tmp;
                    return ok;
                });
                if (IsDisposed || Disposing) return;      // 读的过程中窗口被关掉了

                if (!bOk)
                {
                    if (_lblCurrentMeasure != null)
                    {
                        _lblCurrentMeasure.Text = "实测高度：读取失败";
                        _lblCurrentMeasure.ForeColor = Color.Red;
                    }
                    MessageBox.Show(this, "读取测高值失败：" + (MainData.%(dev)s.m_LastError ?? "未知原因"),
                            "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double zHigh = Math.Round(dHigh, 3);
                if (_lblCurrentMeasure != null)
                {
                    _lblCurrentMeasure.Text = $"实测高度：{zHigh:F3} mm";
                    _lblCurrentMeasure.ForeColor = Color.FromArgb(47, 111, 176);
                }

                if (MessageBox.Show(this, $"确认把第 {row + 1} 个测高点的【基准高度】更新为当前实测高度？\\r\\n实测高度={zHigh:F3} mm",
                        "基准高度更新确认", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
                {
                    return;
                }

                MeasurePointGridBinder.SetBaseHeight(_dgvMeasure, row, zHigh);
            }
            catch (Exception ex)
            {
                _mainForm?.ShowMessage($"更新测高数据失败：{ex.Message}", 0);
            }
            finally
            {
                if (!IsDisposed && !Disposing && _btnUpdateMeasure != null) _btnUpdateMeasure.Enabled = true;
            }
        }

''' % {"idx": idx, "tag": tag, "dev": devname}

    anchor = '        /// <summary>参数 → 界面</summary>\n        private void ShowMeasureToUI()\n'
    s = rep(s, anchor, handler + anchor)

    write(p, s)
    print(fname, "ok")
