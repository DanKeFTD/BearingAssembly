using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{

    public class AlarmInfo
    {
        //public DateTime Time { get; set; }
        //public string FormattedTime => Time.ToString("HH:mm:ss.fff");

        private DateTime _time;
        public DateTime Time
        {
            get => _time;
            set => _time = value;
        }

        // 直接返回格式化后的字符串
        public string FormattedTime => Time.ToString("HH:mm:ss.fff",
            System.Globalization.CultureInfo.InvariantCulture);


        public string Message { get; set; }
        public int Level { get; set; }
        public string Source { get; set; } // 报警来源（如具体设备模块）
    }
    public class AlarmManager
    {

        // 线程安全的报警队列
        private readonly ConcurrentQueue<AlarmInfo> _alarmQueue = new ConcurrentQueue<AlarmInfo>();

        // 单例实例（可选，根据实际需求）
        private static readonly Lazy<AlarmManager> _instance = new Lazy<AlarmManager>(() => new AlarmManager());
        public static AlarmManager Instance => _instance.Value;

        // 私有构造函数，防止外部实例化（如果使用单例模式）
        private AlarmManager() { }

        public static bool LowAlarmSoftAlarm = false;

        public static bool WarnSoft = false;
        // 核心：静态快捷方法，直接调用AddAlarm
        public static void AddAlarm(string message, int level = 2, string source = "未知")
        {
            // 内部转发到实例方法
            Instance.AddAlarmInternal(message, level, source);
        }
        /// <summary>
        /// 添加报警信息到队列
        /// </summary>
        /// <param name="message">报警内容</param>
        /// <param name="level">报警级别（1-严重，2-警告，3-提示等）</param>
        /// <param name="source">报警来源（如设备模块名称）</param>
        private void AddAlarmInternal(string message, int level = 2, string source = "未知")
        {
            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("报警信息不能为空", nameof(message));

            // 创建报警信息对象
            var alarm = new AlarmInfo
            {
                Time = DateTime.Now,
                Message = message,
                Level = level,
                Source = source
            };
            if (level==1)
            {
                LowAlarmSoftAlarm = true;
            }
            if (level == 2)
            {
                WarnSoft = true;
            }
            
            // 添加到线程安全队列
            _alarmQueue.Enqueue(alarm);

            // 可选：同时记录到日志文件
            LogAlarm(alarm);
        }

        // 核心：静态快捷方法，直接调用AddAlarm
        public static bool TryGetAlarm(out AlarmInfo alarm)
        {
            // 内部转发到实例方法
           return Instance.TryGetAlarmInternal(out alarm);
        }
        /// <summary>
        /// 尝试从队列中获取一个报警信息
        /// </summary>
        /// <param name="alarm">输出的报警信息</param>
        /// <returns>是否成功获取</returns>
        public bool TryGetAlarmInternal(out AlarmInfo alarm)
        {
            return _alarmQueue.TryDequeue(out alarm);
        }

        /// <summary>
        /// 记录报警到日志（可选）
        /// </summary>
        private void LogAlarm(AlarmInfo alarm)
        {
            // 实际项目中可以写入日志文件
            // 这里简化处理，仅作示例
            string logEntry = $"[{alarm.Time:yyyy-MM-dd HH:mm:ss}] [{alarm.Source}] 级别{alarm.Level}: {alarm.Message}";
            Console.WriteLine(logEntry); // 实际使用中替换为日志组件
        }






    }
}
