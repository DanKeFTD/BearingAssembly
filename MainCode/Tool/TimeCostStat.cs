using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace AttachMachine
{
    /// <summary>
    /// 通用耗时统计的一次快照 —— 给界面 / 日志 / CSV 用。
    /// 取完即与内部状态脱钩，UI 线程可以随便读，不会拖住逻辑线程。
    /// </summary>
    public struct TimeCostSnapshot
    {
        public string Key;          // 统计名
        public bool Running;        // 当前是否正在计时
        public long Count;          // 有效样本数
        public long DiscardCount;   // 因小于 MinSampleMs 被丢弃的样本数（如"空拍"）
        public double LastMs;       // 最近一次耗时
        public double AvgMs;        // 平均耗时
        public double MinMs;        // 最小耗时
        public double MaxMs;        // 最大耗时
        public double TotalMs;      // 累计耗时
        public double CurrentMs;    // 正在计时则返回已用时，否则 0
        public double RecentAvgMs;  // 最近 N 次平均（N = 构造时的 recentCapacity）
    }

    /// <summary>
    /// 单个统计项：Begin/End 成对计时，内部累计 次数 / 最近 / 平均 / 最大 / 最小 / 总计。
    ///
    /// 计时源与 TimeDelay 一致（Stopwatch 时间戳换算成 ms），不受系统时间被改影响。
    /// 线程安全：逻辑线程 Begin/End，UI 线程取 Snapshot，互不干扰。
    ///
    /// 用法一（手工配对）：
    ///     TimeCostStat st = new TimeCostStat("点胶");
    ///     st.Begin();  ...  st.End();
    ///
    /// 用法二（走全局注册表，按名字取）：
    ///     TimeCostMonitor.Begin("扫码");  ...  TimeCostMonitor.End("扫码");
    /// </summary>
    public sealed class TimeCostStat
    {
        public readonly string Key;

        /// <summary>
        /// 小于该值的样本直接丢弃（默认 0 = 全部保留）。
        /// 主要用来过滤"空穴位 Step0 当拍就回 StepWait"这种只停留一个扫描周期的假样本。
        /// </summary>
        public double MinSampleMs = 0;

        private readonly object _lock = new object();
        private readonly double[] _recent;          // 最近样本环形缓冲，用于"最近 N 次平均"
        private int _recentIndex;
        private int _recentCount;

        private double _startMs;
        private bool _running;
        private long _count;
        private long _discard;
        private double _lastMs;
        private double _totalMs;
        private double _minMs;
        private double _maxMs;

        public TimeCostStat(string key, int recentCapacity = 60)
        {
            Key = string.IsNullOrEmpty(key) ? string.Empty : key;
            if (recentCapacity < 1) recentCapacity = 1;
            _recent = new double[recentCapacity];
        }

        public bool IsRunning
        {
            get { lock (_lock) { return _running; } }
        }

        /// <summary>开始计时。已在计时则重新开始（上一拍没结束就再来一次的兜底）。</summary>
        public void Begin()
        {
            lock (_lock)
            {
                _startMs = TimeDelay.GetCurrentTimeMsStatic();
                _running = true;
            }
        }

        /// <summary>
        /// 结束计时并记一次样本。
        /// </summary>
        /// <returns>本次耗时(ms)；没在计时返回 -1；样本被 MinSampleMs 过滤也返回 -1。</returns>
        public double End()
        {
            lock (_lock)
            {
                if (!_running) return -1;

                double elapsed = TimeDelay.GetCurrentTimeMsStatic() - _startMs;
                _running = false;

                if (elapsed < MinSampleMs)
                {
                    _discard++;
                    return -1;
                }

                AddLocked(elapsed);
                return elapsed;
            }
        }

        /// <summary>直接记一次已经算好耗时的样本（外部自己计时时用）。</summary>
        public void AddSample(double ms)
        {
            if (ms < 0) return;
            lock (_lock)
            {
                if (ms < MinSampleMs) { _discard++; return; }
                AddLocked(ms);
            }
        }

        /// <summary>放弃当前这次计时，不产生样本（如中途报警、工序被取消）。</summary>
        public void Cancel()
        {
            lock (_lock) { _running = false; }
        }

        /// <summary>清空全部统计（正在计时的也一起停掉）。</summary>
        public void Reset()
        {
            lock (_lock)
            {
                _running = false;
                _startMs = 0;
                _count = 0;
                _discard = 0;
                _lastMs = 0;
                _totalMs = 0;
                _minMs = 0;
                _maxMs = 0;
                _recentIndex = 0;
                _recentCount = 0;
                Array.Clear(_recent, 0, _recent.Length);
            }
        }

        /// <summary>取一份快照（界面刷新 / 写日志 / 存 CSV 都用它）。</summary>
        public TimeCostSnapshot Snapshot()
        {
            lock (_lock)
            {
                TimeCostSnapshot s = new TimeCostSnapshot();
                s.Key = Key;
                s.Running = _running;
                s.Count = _count;
                s.DiscardCount = _discard;
                s.LastMs = _lastMs;
                s.TotalMs = _totalMs;
                s.MinMs = _count > 0 ? _minMs : 0;
                s.MaxMs = _count > 0 ? _maxMs : 0;
                s.AvgMs = _count > 0 ? _totalMs / _count : 0;
                s.CurrentMs = _running ? TimeDelay.GetCurrentTimeMsStatic() - _startMs : 0;

                double sum = 0;
                for (int i = 0; i < _recentCount; i++) sum += _recent[i];
                s.RecentAvgMs = _recentCount > 0 ? sum / _recentCount : 0;
                return s;
            }
        }

        private void AddLocked(double ms)
        {
            _count++;
            _lastMs = ms;
            _totalMs += ms;

            if (_count == 1 || ms < _minMs) _minMs = ms;
            if (_count == 1 || ms > _maxMs) _maxMs = ms;

            _recent[_recentIndex] = ms;
            _recentIndex++;
            if (_recentIndex >= _recent.Length) _recentIndex = 0;
            if (_recentCount < _recent.Length) _recentCount++;
        }
    }

    /// <summary>
    /// 全局耗时统计注册表 —— 按名字取统计项，不需要自己持有对象。
    ///
    ///     TimeCostMonitor.Begin("扫码");
    ///     ...
    ///     double ms = TimeCostMonitor.End("扫码");
    ///
    ///     string txt = TimeCostMonitor.Report();      // 文本表格，直接打日志/显示
    ///     TimeCostMonitor.SaveCsv(path);              // 存档
    ///
    /// 和工程里已有的 GlobalTimerMonitor 的区别：那边只返回一次耗时；
    /// 这边会把每次耗时累计成 次数/平均/最大/最小/总计，且带总开关。
    /// </summary>
    public static class TimeCostMonitor
    {
        private static bool _enabled = true;
        private static readonly object _lock = new object();
        private static readonly Dictionary<string, TimeCostStat> _stats =
            new Dictionary<string, TimeCostStat>(StringComparer.Ordinal);

        /// <summary>
        /// 统计总开关。关闭后 Begin/End 直接返回，不建对象、不计时，逻辑线程零额外负担。
        /// 关闭时顺手清空统计，避免"关掉之后还在计时的项永远停在运行中"。
        /// </summary>
        public static bool Enabled
        {
            get { return _enabled; }
            set
            {
                if (_enabled && !value) ResetAll();
                _enabled = value;
            }
        }

        /// <summary>取统计项，不存在则创建。key 为空返回 null。</summary>
        public static TimeCostStat GetOrCreate(string key, double minSampleMs = 0)
        {
            if (string.IsNullOrEmpty(key)) return null;

            lock (_lock)
            {
                TimeCostStat stat;
                if (!_stats.TryGetValue(key, out stat))
                {
                    stat = new TimeCostStat(key);
                    stat.MinSampleMs = minSampleMs;
                    _stats.Add(key, stat);
                }
                else if (minSampleMs > 0)
                {
                    stat.MinSampleMs = minSampleMs;
                }
                return stat;
            }
        }

        /// <summary>取统计项，不存在返回 null（读的时候用，不会创建）。</summary>
        public static TimeCostStat Get(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            lock (_lock)
            {
                TimeCostStat stat;
                return _stats.TryGetValue(key, out stat) ? stat : null;
            }
        }

        public static void Begin(string key)
        {
            if (!_enabled) return;
            TimeCostStat stat = GetOrCreate(key);
            if (stat != null) stat.Begin();
        }

        /// <returns>本次耗时(ms)；未开启 / 没在计时返回 -1。</returns>
        public static double End(string key)
        {
            if (!_enabled) return -1;
            TimeCostStat stat = Get(key);
            return stat == null ? -1 : stat.End();
        }

        /// <summary>正在计时的项已用时(ms)，没在计时返回 -1。</summary>
        public static double CurrentMs(string key)
        {
            TimeCostStat stat = Get(key);
            if (stat == null || !stat.IsRunning) return -1;
            return stat.Snapshot().CurrentMs;
        }

        /// <summary>放弃某次计时，不产生样本。</summary>
        public static void Cancel(string key)
        {
            TimeCostStat stat = Get(key);
            if (stat != null) stat.Cancel();
        }

        public static void Reset(string key)
        {
            TimeCostStat stat = Get(key);
            if (stat != null) stat.Reset();
        }

        public static void ResetAll()
        {
            lock (_lock)
            {
                foreach (KeyValuePair<string, TimeCostStat> kv in _stats)
                {
                    kv.Value.Reset();
                }
            }
        }

        /// <summary>
        /// 计时一段代码，异常也会正常收尾。
        ///     TimeCostMonitor.Measure("读参数", () => ReadPara());
        /// </summary>
        public static void Measure(string key, Action action)
        {
            if (action == null) return;
            Begin(key);
            try
            {
                action();
            }
            finally
            {
                End(key);
            }
        }

        public static T Measure<T>(string key, Func<T> func)
        {
            if (func == null) return default(T);
            Begin(key);
            try
            {
                return func();
            }
            finally
            {
                End(key);
            }
        }

        /// <summary>全部统计的快照，按累计耗时降序（先看谁最占时间）。</summary>
        public static List<TimeCostSnapshot> Snapshot()
        {
            List<TimeCostSnapshot> list = new List<TimeCostSnapshot>();
            lock (_lock)
            {
                foreach (KeyValuePair<string, TimeCostStat> kv in _stats)
                {
                    list.Add(kv.Value.Snapshot());
                }
            }
            list.Sort(delegate (TimeCostSnapshot a, TimeCostSnapshot b)
            {
                return b.TotalMs.CompareTo(a.TotalMs);
            });
            return list;
        }

        /// <summary>
        /// 生成文本表格，直接可写日志或显示到文本框。
        /// </summary>
        /// <param name="topN">只输出前 N 条（0=全部）</param>
        /// <param name="title">标题，默认"耗时统计"</param>
        public static string Report(int topN = 0, string title = null)
        {
            List<TimeCostSnapshot> list = Snapshot();
            if (topN > 0 && list.Count > topN) list = list.GetRange(0, topN);

            StringBuilder sb = new StringBuilder();
            sb.AppendLine();
            sb.AppendLine("==== " + (string.IsNullOrEmpty(title) ? "耗时统计" : title)
                          + "  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ====");
            sb.AppendLine(TextAlign.PadRight("名称", 30)
                          + TextAlign.PadLeft("次数", 8)
                          + TextAlign.PadLeft("过滤", 6)
                          + TextAlign.PadLeft("最近ms", 12)
                          + TextAlign.PadLeft("平均ms", 12)
                          + TextAlign.PadLeft("最大ms", 12)
                          + TextAlign.PadLeft("最小ms", 12)
                          + TextAlign.PadLeft("总计ms", 14));

            foreach (TimeCostSnapshot s in list)
            {
                sb.AppendLine(TextAlign.PadRight(s.Key, 30)
                              + s.Count.ToString().PadLeft(8)
                              + s.DiscardCount.ToString().PadLeft(6)
                              + s.LastMs.ToString("0.0").PadLeft(12)
                              + s.AvgMs.ToString("0.0").PadLeft(12)
                              + s.MaxMs.ToString("0.0").PadLeft(12)
                              + s.MinMs.ToString("0.0").PadLeft(12)
                              + s.TotalMs.ToString("0").PadLeft(14));
            }
            return sb.ToString();
        }

        /// <summary>把统计表写进日志（Info 级）。</summary>
        public static void LogReport(string title = null, int topN = 0)
        {
            try
            {
                Logger.GetInstance().Info(Report(topN, title));
            }
            catch
            {
                // 统计不能影响主流程，写日志失败就算了
            }
        }

        /// <summary>
        /// 存成 CSV（UTF-8 带 BOM，Excel 直接双击打开不乱码）。
        /// </summary>
        /// <param name="path">csv 路径，目录不存在会自动建</param>
        /// <param name="append">true=追加到已有文件（只写数据行，不重复表头）</param>
        /// <returns>实际写入的路径；path 为空返回 null</returns>
        public static string SaveCsv(string path, bool append = false)
        {
            if (string.IsNullOrEmpty(path)) return null;

            StringBuilder sb = new StringBuilder();
            if (!append)
            {
                sb.AppendLine("名称,次数,过滤,最近(ms),平均(ms),最大(ms),最小(ms),总计(ms)");
            }
            foreach (TimeCostSnapshot s in Snapshot())
            {
                sb.AppendLine(string.Format("{0},{1},{2},{3:0.0},{4:0.0},{5:0.0},{6:0.0},{7:0}",
                    s.Key, s.Count, s.DiscardCount, s.LastMs, s.AvgMs, s.MaxMs, s.MinMs, s.TotalMs));
            }

            try
            {
                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

                // append=true 且文件已存在时，StreamWriter 不会重复写 BOM
                using (StreamWriter sw = new StreamWriter(path, append, new UTF8Encoding(true)))
                {
                    sw.Write(sb.ToString());
                }
                return path;
            }
            catch
            {
                return null;
            }
        }
    }

    /// <summary>
    /// 文本对齐helper：中文/全角字符按 2 个宽度计算，保证日志里的表格是齐的。
    /// </summary>
    internal static class TextAlign
    {
        /// <summary>字符串的显示宽度（ASCII=1，中文/全角=2）。</summary>
        public static int DisplayWidth(string text)
        {
            if (string.IsNullOrEmpty(text)) return 0;

            int width = 0;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                width += (c > 0x7F) ? 2 : 1;
            }
            return width;
        }

        /// <summary>按显示宽度右补空格。</summary>
        public static string PadRight(string text, int width)
        {
            if (text == null) text = string.Empty;
            int pad = width - DisplayWidth(text);
            return pad > 0 ? text + new string(' ', pad) : text;
        }

        /// <summary>按显示宽度左补空格（数字列用）。</summary>
        public static string PadLeft(string text, int width)
        {
            if (text == null) text = string.Empty;
            int pad = width - DisplayWidth(text);
            return pad > 0 ? new string(' ', pad) + text : text;
        }
    }
}
