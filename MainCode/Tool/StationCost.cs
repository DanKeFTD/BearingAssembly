using System;
using System.Collections.Generic;
using System.Text;

namespace AttachMachine
{
    /// <summary>
    /// 工位耗时统计 —— 专门给"每拍调用一次"的状态机用（双转盘 12 个工位）。
    ///
    /// 用法：只在该工位逻辑方法的最开头加一行，把当前步号传进来：
    ///
    ///     public static void Logic_AutoA3Glue()
    ///     {
    ///         StationCost.Tick("A3涂脂", g_AutoA3GlueStep);     // ← 只加这一行
    ///         switch (g_AutoA3GlueStep) { ...原有的 switch 不动... }
    ///     }
    ///
    /// 判定规则（对应各工位的 StepWait/Step0 约定）：
    ///     step == -1（StepWait）   → 本拍空闲：上一拍在计时就收一次样本
    ///     step >=  0（Step0 及各步）→ 本拍在工作：不在计时就开始计时
    ///
    /// 为什么 Step0 也算"在工作"：个别工位在 Step0 里就开始动作（如 A→B 交接的移动）。
    /// 而"空穴位"会在同一拍内 Step0 → StepWait（只停留一个扫描周期），
    /// 这种假样本用 MinSampleMs 过滤掉，并单独计入"过滤"列，不会污染平均/最大/最小。
    ///
    /// 前提：被统计的方法必须**每拍都调用一次**（当前 Logic_RotaryStationEntry 里的 12 个工位满足）。
    /// 只被偶尔调用的子流程（例如已注释掉的 Logic_AToBFeedSubStep）不要用，
    /// 否则两次调用之间的空闲会被算成"工作时间"。
    ///
    /// 结果查看：
    ///     string txt = StationCost.Report();      // 工位表 + 步耗时 Top N
    ///     StationCost.LogReport();                // 直接写日志
    ///     StationCost.SaveCsv(path);              // 存 CSV 慢慢分析
    /// </summary>
    public static class StationCost
    {
        /// <summary>与 AutoStationStep.StepWait / AutoAtoBFeedStep.StepWait 一致的空闲步值。</summary>
        public const int StepWait = -1;

        /// <summary>
        /// 工位样本低于该值当"空拍"丢弃(ms)。默认 30ms（约几个扫描周期）。
        /// 只影响工位整体耗时，不影响步耗时统计。
        /// </summary>
        public static double MinSampleMs = 30;

        /// <summary>
        /// 是否按步累计（用来找"工位里哪一步最费时"）。
        /// 关掉后只统计工位整体耗时，逻辑线程开销更小（每拍一次比较 + 一次字典查找）。
        /// </summary>
        public static bool EnableStepDetail = true;

        /// <summary>每个工位的内部状态。</summary>
        private sealed class Entry
        {
            public TimeCostStat Total;                      // 工位整体
            public Dictionary<int, TimeCostStat> Steps;     // 按步号累计
            public int LastStep = StepWait;                 // 上一拍看到的步号
            public double LastStepStartMs;                  // 上一步开始时刻
        }

        private static readonly object _lock = new object();
        private static readonly Dictionary<string, Entry> _stations =
            new Dictionary<string, Entry>(StringComparer.Ordinal);

        /// <summary>工位登记顺序（= Tick 的首次调用顺序，即 A1→A3→…→B8），界面按这个顺序排表，不跳动。</summary>
        private static readonly List<string> _order = new List<string>();

        private static int _cycleVersion;

        /// <summary>
        /// 已完成"完整一拍"的次数。节拍机转位完成、给所有工位发 Step0 时 +1。
        /// 界面据此判断"这一拍跑完了，可以刷新表格了"，不用每 50ms 刷一次。
        /// </summary>
        public static int CycleVersion
        {
            get { return _cycleVersion; }
        }

        /// <summary>
        /// 标记一次完整节拍结束（由节拍机 Logic_AutoTakt 的转位完成处调用）。
        /// 只累加版本号，不改任何统计值 —— 各工位的样本在它自己回到 StepWait 时就已经记好了。
        /// </summary>
        public static void CommitCycle()
        {
            _cycleVersion++;
        }

        /// <summary>
        /// 每拍调用一次的入口。
        /// </summary>
        /// <param name="station">工位名，如 "A1上料"、"B7固化"，作为统计项唯一标识</param>
        /// <param name="stepValue">该工位当前步号（枚举可直接传，会自动转 int）</param>
        public static void Tick(string station, int stepValue)
        {
            if (!TimeCostMonitor.Enabled || string.IsNullOrEmpty(station)) return;

            Entry e = GetEntry(station);

            //---------------- 工位级：离开 StepWait 开始，回到 StepWait 结束 ----------------
            if (stepValue == StepWait)
            {
                if (e.Total.IsRunning) e.Total.End();
            }
            else if (!e.Total.IsRunning)
            {
                e.Total.Begin();
            }

            //---------------- 步级：步号变化才结算上一步 ----------------
            if (!EnableStepDetail)
            {
                e.LastStep = -2;        // 关着时置成非法步号，重新打开后不会再算出一个超长样本
                return;
            }
            if (stepValue == e.LastStep) return;

            double now = TimeDelay.GetCurrentTimeMsStatic();

            // 上一步是工作步（>=0）才结算；StepWait(-1) 不产生样本
            if (e.LastStep >= 0)
            {
                GetStepStat(e, station, e.LastStep).AddSample(now - e.LastStepStartMs);
            }

            e.LastStep = stepValue;
            e.LastStepStartMs = now;
        }

        /// <summary>重载：直接传 AutoStationStep 枚举（双转盘工位用的就是这个）。</summary>
        public static void Tick(string station, MainProcess.AutoStationStep step)
        {
            Tick(station, (int)step);
        }

        /// <summary>重载：A→B 交接工位的步进枚举。</summary>
        public static void Tick(string station, MainProcess.AutoAtoBFeedStep step)
        {
            Tick(station, (int)step);
        }

        private static Entry GetEntry(string station)
        {
            lock (_lock)
            {
                Entry e;
                if (!_stations.TryGetValue(station, out e))
                {
                    e = new Entry();
                    e.Total = new TimeCostStat(station);
                    e.Total.MinSampleMs = MinSampleMs;
                    _stations.Add(station, e);
                    _order.Add(station);            // 记住登记顺序，界面按它排表
                }
                return e;
            }
        }

        private static TimeCostStat GetStepStat(Entry e, string station, int step)
        {
            if (e.Steps == null) e.Steps = new Dictionary<int, TimeCostStat>();

            TimeCostStat stat;
            if (!e.Steps.TryGetValue(step, out stat))
            {
                stat = new TimeCostStat(station + "/" + StepName(step));
                e.Steps.Add(step, stat);
            }
            return stat;
        }

        /// <summary>
        /// 步号转名字（StepWait / Step0 / Step1 …），只为显示好看。
        /// 两个枚举里都找不到就退化成 "StepN"。
        /// </summary>
        public static string StepName(int stepValue)
        {
            if (stepValue == StepWait) return "StepWait";

            string name = Enum.GetName(typeof(MainProcess.AutoStationStep), stepValue);
            if (name == null) name = Enum.GetName(typeof(MainProcess.AutoAtoBFeedStep), stepValue);
            return name ?? ("Step" + stepValue);
        }

        /// <summary>各工位的快照，按平均耗时降序（最费时的排最前）。日志/CSV 用这个。</summary>
        public static List<TimeCostSnapshot> Snapshot()
        {
            List<TimeCostSnapshot> list = new List<TimeCostSnapshot>();
            lock (_lock)
            {
                foreach (KeyValuePair<string, Entry> kv in _stations)
                {
                    list.Add(kv.Value.Total.Snapshot());
                }
            }
            list.Sort(delegate (TimeCostSnapshot a, TimeCostSnapshot b)
            {
                return b.AvgMs.CompareTo(a.AvgMs);
            });
            return list;
        }

        /// <summary>
        /// 各工位的快照，按"登记顺序"（A1→A3→…→B8）排列，界面表格用这个 —— 顺序固定，不会每次刷新跳来跳去。
        /// </summary>
        public static List<TimeCostSnapshot> SnapshotInOrder()
        {
            List<TimeCostSnapshot> list = new List<TimeCostSnapshot>();
            lock (_lock)
            {
                for (int i = 0; i < _order.Count; i++)
                {
                    Entry e;
                    if (_stations.TryGetValue(_order[i], out e)) list.Add(e.Total.Snapshot());
                }
            }
            return list;
        }

        /// <summary>
        /// 生成文本报告：工位耗时表 + 步耗时 Top N。
        /// </summary>
        /// <param name="topStep">步耗时只列前 N 条（0=全部）</param>
        public static string Report(int topStep = 20)
        {
            List<TimeCostSnapshot> stations = new List<TimeCostSnapshot>();
            List<TimeCostSnapshot> steps = new List<TimeCostSnapshot>();

            lock (_lock)
            {
                foreach (KeyValuePair<string, Entry> kv in _stations)
                {
                    stations.Add(kv.Value.Total.Snapshot());
                    if (kv.Value.Steps == null) continue;
                    foreach (KeyValuePair<int, TimeCostStat> sv in kv.Value.Steps)
                    {
                        steps.Add(sv.Value.Snapshot());
                    }
                }
            }

            stations.Sort(delegate (TimeCostSnapshot a, TimeCostSnapshot b) { return b.AvgMs.CompareTo(a.AvgMs); });
            steps.Sort(delegate (TimeCostSnapshot a, TimeCostSnapshot b) { return b.TotalMs.CompareTo(a.TotalMs); });

            StringBuilder sb = new StringBuilder();
            sb.AppendLine();
            sb.AppendLine("==== 工位耗时统计  " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ====");

            if (stations.Count == 0)
            {
                sb.AppendLine("（暂无样本）");
                return sb.ToString();
            }

            sb.AppendLine(TextAlign.PadRight("工位", 22)
                          + TextAlign.PadLeft("次数", 8)
                          + TextAlign.PadLeft("过滤", 6)
                          + TextAlign.PadLeft("本次s", 10)
                          + TextAlign.PadLeft("平均s", 10)
                          + TextAlign.PadLeft("最大s", 10)
                          + TextAlign.PadLeft("最小s", 10)
                          + TextAlign.PadLeft("总计s", 10)
                          + "  运行");

            foreach (TimeCostSnapshot s in stations)
            {
                sb.AppendLine(TextAlign.PadRight(s.Key, 22)
                              + s.Count.ToString().PadLeft(8)
                              + s.DiscardCount.ToString().PadLeft(6)
                              + ToSec(s.LastMs).PadLeft(10)
                              + ToSec(s.AvgMs).PadLeft(10)
                              + ToSec(s.MaxMs).PadLeft(10)
                              + ToSec(s.MinMs).PadLeft(10)
                              + (s.TotalMs / 1000.0).ToString("0.0").PadLeft(10)
                              + (s.Running ? "  ●" : "   "));
            }

            if (steps.Count > 0)
            {
                if (topStep > 0 && steps.Count > topStep) steps = steps.GetRange(0, topStep);

                sb.AppendLine();
                sb.AppendLine("---- 步耗时 Top " + steps.Count + "（按累计耗时排序，可看出瓶颈在哪一步）----");
                sb.AppendLine(TextAlign.PadRight("工位/步", 30)
                              + TextAlign.PadLeft("次数", 8)
                              + TextAlign.PadLeft("本次s", 10)
                              + TextAlign.PadLeft("平均s", 10)
                              + TextAlign.PadLeft("最大s", 10)
                              + TextAlign.PadLeft("总计s", 10));

                foreach (TimeCostSnapshot s in steps)
                {
                    sb.AppendLine(TextAlign.PadRight(s.Key, 30)
                                  + s.Count.ToString().PadLeft(8)
                                  + ToSec(s.LastMs).PadLeft(10)
                                  + ToSec(s.AvgMs).PadLeft(10)
                                  + ToSec(s.MaxMs).PadLeft(10)
                                  + (s.TotalMs / 1000.0).ToString("0.0").PadLeft(10));
                }
            }

            return sb.ToString();
        }

        /// <summary>毫秒转"秒"字符串（3 位小数 = 毫秒精度）；0 显示 "-"。</summary>
        public static string ToSec(double ms)
        {
            return ms <= 0 ? "-" : (ms / 1000.0).ToString("0.000");
        }

        /// <summary>把工位统计写进日志（Info 级）。</summary>
        public static void LogReport(int topStep = 20)
        {
            try
            {
                Logger.GetInstance().Info(Report(topStep));
            }
            catch
            {
                // 统计不能影响主流程
            }
        }

        /// <summary>存 CSV（两个文件：工位、步），UTF-8 带 BOM，Excel 直接开。</summary>
        /// <param name="folder">目录，如 Application.StartupPath + "\\Log\\Cost"</param>
        /// <param name="filePrefix">文件名前缀，默认"工位耗时_"</param>
        public static string SaveCsv(string folder, string filePrefix = "工位耗时_")
        {
            if (string.IsNullOrEmpty(folder)) return null;

            string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string stationPath = System.IO.Path.Combine(folder, filePrefix + "工位_" + stamp + ".csv");
            string stepPath = System.IO.Path.Combine(folder, filePrefix + "步_" + stamp + ".csv");

            // 工位表：直接复用 TimeCostMonitor 的写法（键名/列一致，便于合并分析）
            List<TimeCostSnapshot> stations = Snapshot();
            List<TimeCostSnapshot> steps = new List<TimeCostSnapshot>();

            lock (_lock)
            {
                foreach (KeyValuePair<string, Entry> kv in _stations)
                {
                    if (kv.Value.Steps == null) continue;
                    foreach (KeyValuePair<int, TimeCostStat> sv in kv.Value.Steps)
                    {
                        steps.Add(sv.Value.Snapshot());
                    }
                }
            }
            steps.Sort(delegate (TimeCostSnapshot a, TimeCostSnapshot b) { return b.TotalMs.CompareTo(a.TotalMs); });

            try
            {
                if (!System.IO.Directory.Exists(folder)) System.IO.Directory.CreateDirectory(folder);

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("工位,次数,过滤,本次(s),平均(s),最大(s),最小(s),总计(s)");
                foreach (TimeCostSnapshot s in stations)
                {
                    sb.AppendLine(string.Format("{0},{1},{2},{3:0.000},{4:0.000},{5:0.000},{6:0.000},{7:0.000}",
                        s.Key, s.Count, s.DiscardCount, s.LastMs / 1000.0, s.AvgMs / 1000.0, s.MaxMs / 1000.0, s.MinMs / 1000.0, s.TotalMs / 1000.0));
                }
                System.IO.File.WriteAllText(stationPath, sb.ToString(), new UTF8Encoding(true));

                sb.Length = 0;
                sb.AppendLine("工位/步,次数,本次(s),平均(s),最大(s),最小(s),总计(s)");
                foreach (TimeCostSnapshot s in steps)
                {
                    sb.AppendLine(string.Format("{0},{1},{2:0.000},{3:0.000},{4:0.000},{5:0.000},{6:0.000}",
                        s.Key, s.Count, s.LastMs / 1000.0, s.AvgMs / 1000.0, s.MaxMs / 1000.0, s.MinMs / 1000.0, s.TotalMs / 1000.0));
                }
                System.IO.File.WriteAllText(stepPath, sb.ToString(), new UTF8Encoding(true));

                return folder;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>清空全部工位统计（重新开始测量时调用）。</summary>
        public static void Reset()
        {
            lock (_lock)
            {
                foreach (KeyValuePair<string, Entry> kv in _stations)
                {
                    kv.Value.Total.Reset();
                    kv.Value.LastStep = StepWait;
                    kv.Value.LastStepStartMs = 0;
                    if (kv.Value.Steps != null)
                    {
                        foreach (KeyValuePair<int, TimeCostStat> sv in kv.Value.Steps) sv.Value.Reset();
                    }
                }
            }

            _cycleVersion++;        // 让界面无条件刷新一次，否则清空后表格还停在旧数字上
        }
    }
}
