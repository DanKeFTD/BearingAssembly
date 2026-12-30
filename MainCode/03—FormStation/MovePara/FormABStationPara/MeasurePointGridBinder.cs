using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// 测高点参数表格（Form_A3GluePos 里代码生成的 dgv）与 List&lt;MeasurePointPara&gt; 的双向绑定。
    /// 写法与 LinePosGridBinder 一致：列由代码补齐（不动设计器），Show 负责"参数→表格"，
    /// Collect 负责"表格→参数"并回调修改记录（由窗口决定写不写审计记录）。
    ///
    ///     MeasurePointGridBinder.Show(dgv, _para.HighMeasureList);
    ///     MeasurePointGridBinder.Collect(dgv, _para.HighMeasureList, "A3涂脂工位", RecordGridChange);
    /// </summary>
    public static class MeasurePointGridBinder
    {
        #region ================= 列名常量 =================

        public const string ColNo = "col_Measure_No";
        public const string ColUse = "col_Measure_Use";
        public const string ColX = "col_Measure_X";
        public const string ColY = "col_Measure_Y";
        public const string ColZ = "col_Measure_Z";
        public const string ColBaseZ = "col_Measure_BaseZ";
        public const string ColZLimit = "col_Measure_ZLimit";

        #endregion

        /// <summary>补齐测高点表格的全部列（缺哪列补哪列，重复调用安全）</summary>
        public static void EnsureColumns(DataGridView dgv)
        {
            if (dgv == null) return;

            AddTextColumn(dgv, ColNo, "点号", 45, true);
            AddCheckColumn(dgv, ColUse, "启用", 50);
            AddTextColumn(dgv, ColX, "测高X", 105, false);
            AddTextColumn(dgv, ColY, "测高Y", 105, false);
            AddTextColumn(dgv, ColZ, "测高Z", 105, false);

            AddTextColumn(dgv, ColBaseZ, "基准高度", 105, false);
            AddTextColumn(dgv, ColZLimit, "偏差高度", 105, false);
        }

        private static void AddTextColumn(DataGridView dgv, string name, string header, int width, bool readOnly)
        {
            if (dgv.Columns.Contains(name)) return;

            DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn();
            col.Name = name;
            col.HeaderText = header;
            col.Width = width;
            col.ReadOnly = readOnly;
            col.SortMode = DataGridViewColumnSortMode.NotSortable;
            col.DefaultCellStyle.Alignment = readOnly
                ? DataGridViewContentAlignment.MiddleCenter
                : DataGridViewContentAlignment.MiddleRight;
            dgv.Columns.Add(col);
        }

        private static void AddCheckColumn(DataGridView dgv, string name, string header, int width)
        {
            if (dgv.Columns.Contains(name)) return;

            DataGridViewCheckBoxColumn col = new DataGridViewCheckBoxColumn();
            col.Name = name;
            col.HeaderText = header;
            col.Width = width;
            col.SortMode = DataGridViewColumnSortMode.NotSortable;
            col.FalseValue = false;
            col.TrueValue = true;
            dgv.Columns.Add(col);
        }

        /// <summary>参数 → 表格</summary>
        public static void Show(DataGridView dgv, IList<MeasurePointPara> points)
        {
            if (dgv == null || points == null) return;

            EnsureColumns(dgv);
            if (dgv.RowCount != points.Count) dgv.RowCount = points.Count;

            for (int i = 0; i < points.Count; i++)
            {
                MeasurePointPara p = points[i];
                if (p == null) continue;

                Set(dgv, i, ColNo, i + 1);
                Set(dgv, i, ColUse, p.UseMeasure);
                Set(dgv, i, ColX, p.MeasureX);
                Set(dgv, i, ColY, p.MeasureY);
                Set(dgv, i, ColZ, p.MeasureZ);
                Set(dgv, i, ColBaseZ, p.BaseMeasureZ);
                Set(dgv, i, ColZLimit, p.MeasureZLimit);
            }
        }

        /// <summary>
        /// 表格 → 参数。每个真正变化的参数都会回调一次 record(参数名, 旧值, 新值)，
        /// 由调用方决定写不写"数据修改记录"。
        /// </summary>
        public static void Collect(DataGridView dgv, IList<MeasurePointPara> points,
                                   string namePrefix, Action<string, double, double> record)
        {
            if (dgv == null || points == null) return;

            try { dgv.EndEdit(); } catch { }   // 正在编辑的单元格先提交，避免"改了最后一格没保存"

            int count = Math.Min(dgv.RowCount, points.Count);
            for (int i = 0; i < count; i++)
            {
                MeasurePointPara p = points[i];
                if (p == null) continue;

                string pre = namePrefix + "—测高点" + (i + 1) + "—";

                SetValue(pre + "测高X", () => p.MeasureX, v => p.MeasureX = v, Get(dgv, i, ColX), record);
                SetValue(pre + "测高Y", () => p.MeasureY, v => p.MeasureY = v, Get(dgv, i, ColY), record);
                SetValue(pre + "测高Z", () => p.MeasureZ, v => p.MeasureZ = v, Get(dgv, i, ColZ), record);
                SetValue(pre + "基准值Z", () => p.BaseMeasureZ, v => p.BaseMeasureZ = v, Get(dgv, i, ColBaseZ), record);
                SetValue(pre + "偏差值Z", () => p.MeasureZLimit, v => p.MeasureZLimit = v, Get(dgv, i, ColZLimit), record);

                bool use = GetBool(dgv, i, ColUse);
                if (p.UseMeasure != use)
                {
                    if (record != null) record(pre + "启用", p.UseMeasure ? 1 : 0, use ? 1 : 0);
                    p.UseMeasure = use;
                }
            }
        }

        /// <summary>
        /// 把当前轴位置写入表格某一行的 X/Y/Z 三格（只改表格，保存时由 Collect 写回参数对象）。
        /// 供窗口的"取当前位到选中行"按钮用。
        /// </summary>
        public static void SetPointXyz(DataGridView dgv, int row, double x, double y, double z)
        {
            if (dgv == null || row < 0 || row >= dgv.RowCount) return;

            Set(dgv, row, ColX, x);
            Set(dgv, row, ColY, y);
            Set(dgv, row, ColZ, z);
        }

        /// <summary>
        /// 把实测高度写入表格某一行的【基准高度】格（只改表格，保存时由 Collect 写回参数对象）。
        /// 2026-12-19 新增：供 A3/A6/B6 窗口的【更新测高数据到列表】按钮用（实时读测头 → 填选中行基准高度）。
        /// </summary>
        public static void SetBaseHeight(DataGridView dgv, int row, double baseZ)
        {
            if (dgv == null || row < 0 || row >= dgv.RowCount) return;

            Set(dgv, row, ColBaseZ, baseZ);
        }

        #region ================= 内部读写小工具 =================

        private static void Set(DataGridView dgv, int row, string colName, object value)
        {
            if (!dgv.Columns.Contains(colName)) return;
            dgv.Rows[row].Cells[colName].Value = value;
        }

        private static double Get(DataGridView dgv, int row, string colName)
        {
            if (!dgv.Columns.Contains(colName)) return 0;

            object v = dgv.Rows[row].Cells[colName].Value;
            double d;
            return v != null && double.TryParse(v.ToString(), out d) ? d : 0;
        }

        private static bool GetBool(DataGridView dgv, int row, string colName)
        {
            if (!dgv.Columns.Contains(colName)) return false;

            object v = dgv.Rows[row].Cells[colName].Value;
            if (v is bool) return (bool)v;
            if (v == null) return false;

            bool b;
            return bool.TryParse(v.ToString(), out b) && b;
        }

        private static void SetValue(string name, Func<double> get, Action<double> set, double newVal,
                                     Action<string, double, double> record)
        {
            double oldVal = get();
            if (Math.Abs(oldVal - newVal) < 1e-6) return;

            if (record != null) record(name, oldVal, newVal);
            set(newVal);
        }

        #endregion
    }
}
