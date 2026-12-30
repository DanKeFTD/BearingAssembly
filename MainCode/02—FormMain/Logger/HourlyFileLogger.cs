using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AttachMachine
{
    /// <summary>
    /// 按"月日+小时"保存的日志实现（不含年份）
    /// </summary>
    public class HourlyFileLogger : ILogger
    {
        private readonly string _logDirectory;
        private readonly object _lockObj = new object();
        private string _currentFilePath;

        /// <summary>
        /// 初始化日志器
        /// </summary>
        /// <param name="logDirectory">日志保存根目录</param>
        public HourlyFileLogger(string logDirectory)
        {
            _logDirectory = logDirectory ?? throw new ArgumentNullException(nameof(logDirectory));
            EnsureDirectoryExists();
            UpdateCurrentFilePath();
        }

        /// <summary>
        /// 记录信息日志
        /// </summary>
        public void Info(string message) => WriteLog("Info", message);

        /// <summary>
        /// 记录警告日志
        /// </summary>
        public void Warning(string message) => WriteLog("Warning", message);

        /// <summary>
        /// 记录错误日志
        /// </summary>
        public void Error(string message) => WriteLog("Error", message);

        /// <summary>
        /// 记录异常日志
        /// </summary>
        public void Error(Exception ex)
        {
            string message = $"Exception: {ex.Message}{Environment.NewLine}Stack Trace: {ex.StackTrace}";
            WriteLog("Error", message);
        }

        /// <summary>
        /// 记录致命错误日志
        /// </summary>
        public void Fatal(string message) => WriteLog("Fatal", message);

        /// <summary>
        /// 写入日志到文件
        /// </summary>
        private void WriteLog(string level, string message)
        {
            lock (_lockObj)
            {
                // 检查是否需要切换到新的日志文件（小时变化时）
                if (!IsCurrentFileValid())
                {
                    UpdateCurrentFilePath();
                }
                // 日志内容格式（包含完整时间用于追溯）
                string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}{Environment.NewLine}";

                try
                {
                    // 追加到文件
                    File.AppendAllText(_currentFilePath, logEntry, Encoding.UTF8);
                }
                catch (IOException ex)
                {
                    // 处理文件占用等异常
                    if (ex.HResult == -2147024864) // 文件被占用
                    {
                        // 简单重试机制
                        Thread.Sleep(100);
                        File.AppendAllText(_currentFilePath, logEntry, Encoding.UTF8);
                    }
                    else
                    {
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// 检查当前文件是否仍有效（是否还是当前小时）
        /// </summary>
        private bool IsCurrentFileValid()
        {
            if (string.IsNullOrEmpty(_currentFilePath))
                return false;

            // 解析当前文件名的时间部分
            string fileName = Path.GetFileNameWithoutExtension(_currentFilePath);
            if (DateTime.TryParseExact(fileName, "MMdd_HH", null, System.Globalization.DateTimeStyles.None, out DateTime fileTime))
            {
                // 比较月份、日期和小时是否与当前时间一致
                DateTime now = DateTime.Now;
                return fileTime.Month == now.Month &&
                       fileTime.Day == now.Day &&
                       fileTime.Hour == now.Hour;
            }

            return false;
        }

        /// <summary>
        /// 更新当前日志文件路径（按当前月日+小时）
        /// </summary>
        private void UpdateCurrentFilePath()
        {
            // 文件名格式：MMdd_HH.log（不含年份）
            string fileName = $"{DateTime.Now:MMdd_HH}.log";
            _currentFilePath = Path.Combine(_logDirectory, fileName);
        }

        /// <summary>
        /// 确保日志目录存在
        /// </summary>
        private void EnsureDirectoryExists()
        {
            if (!Directory.Exists(_logDirectory))
            {
                Directory.CreateDirectory(_logDirectory);
            }
        }
    }
}
