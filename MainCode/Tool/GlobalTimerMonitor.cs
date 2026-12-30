using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace AttachMachine
{
   public static  class GlobalTimerMonitor
    {
        // 存储所有任务的计时器
        private static readonly Dictionary<string, Stopwatch> _watchers = new Dictionary<string, Stopwatch>();

        /// <summary>
        /// 开始监控一个任务（全局唯一标识）
        /// </summary>
        /// <param name="taskKey">任务唯一标识（建议使用有意义的字符串）</param>
        public static void Start(string taskKey)
        {
            if (string.IsNullOrEmpty(taskKey))
                return;
                //throw new ArgumentNullException(nameof(taskKey), "任务标识不能为空");

            if (_watchers.ContainsKey(taskKey))
            {
                // 已存在的任务重新开始计时
                _watchers[taskKey].Restart();
            }
            else
            {
                // 新任务创建计时器并开始
                var watch = Stopwatch.StartNew();
                _watchers.Add(taskKey, watch);
            }
        }

        /// <summary>
        /// 停止监控并获取任务耗时（毫秒）
        /// </summary>
        /// <param name="taskKey">任务唯一标识</param>
        /// <returns>耗时（毫秒），任务不存在时返回-1</returns>
        public static long Stop(string taskKey)
        {
            if (!_watchers.TryGetValue(taskKey, out var watch))
                return -1;

            watch.Stop();
            var elapsed = watch.ElapsedMilliseconds;
            _watchers.Remove(taskKey); // 移除已完成的任务
            return elapsed;
        }

        /// <summary>
        /// 停止监控并获取格式化的耗时信息
        /// </summary>
        /// <param name="taskKey">任务唯一标识</param>
        /// <returns>格式化字符串，如"[数据加载] 耗时：123毫秒"</returns>
        public static string StopWithInfo(string taskKey)
        {
            var elapsed = Stop(taskKey);
            return elapsed < 0
                ? $"[任务不存在] {taskKey}"
                : $"[{taskKey}] 耗时：{elapsed}毫秒";
        }

        /// <summary>
        /// 清除所有监控任务（用于重置）
        /// </summary>
        public static void ClearAll()
        {
            _watchers.Clear();
        }
    }
}

//==============================================调用案例===========================
//// 1. 监控单个任务
//GlobalTimeMonitor.Start("用户登录");
//// 执行登录逻辑
//LoginUser();
//// 停止并获取结果
//var time = GlobalTimeMonitor.Stop("用户登录");
//Console.WriteLine($"登录耗时：{time}毫秒");

//// 2. 带信息格式化输出
//GlobalTimeMonitor.Start("数据加载");
//LoadBigData();
//Console.WriteLine(GlobalTimeMonitor.StopWithInfo("数据加载"));
//// 输出：[数据加载] 耗时：456毫秒

//// 3. 多任务同时监控（通过唯一Key区分）
//GlobalTimeMonitor.Start("缓存查询");
//GlobalTimeMonitor.Start("数据库查询");