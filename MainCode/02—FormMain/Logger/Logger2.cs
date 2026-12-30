using DevComponents.DotNetBar.Controls;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AttachMachine
{
    public enum LogLevel
    {
        Debug,
        Info,
        Warning,
        Error,
        Fatal
    }

    public class LogConfig
    {
        public bool ShowInUI { get; set; } = true;
        public bool SeparateByLevel { get; set; } = true;
        public int MaxFileSizeMB { get; set; } = 5;

        private string _baseDirectory;
        public string BaseDirectory
        {
            get => _baseDirectory;
            set
            {
                _baseDirectory = value;
                EnsureDirectoryExists();
            }
        }

        public void EnsureDirectoryExists()
        {
            if (!Directory.Exists(BaseDirectory))
            {
                Directory.CreateDirectory(BaseDirectory);
            }
        }
    }

    public sealed class Logger : IDisposable
    {
        private static volatile Logger _instance;
        private static readonly object _lock = new object();
        private readonly LogConfig _config;
        private readonly object _writeLock = new object();

        private readonly BlockingCollection<(LogLevel Level, string Message, DateTime Timestamp, System.Drawing.Color Color)> _logQueue =
            new BlockingCollection<(LogLevel, string, DateTime, System.Drawing.Color)>(10000);

        private readonly Task _logProcessorTask;
        private readonly CancellationTokenSource _cts = new CancellationTokenSource();

        // 支持多个 UI 控件
        private readonly Dictionary<RichTextBoxEx, Func<LogLevel, bool>> _outputControls = new Dictionary<RichTextBoxEx, Func<LogLevel, bool>>();
        private readonly object _uiControlsLock = new object();
        private readonly List<(LogLevel Level, string LogText, System.Drawing.Color Color)> _uiLogBuffer = new List<(LogLevel, string, System.Drawing.Color)>(50);
        private readonly object _uiBufferLock = new object();

        public void UpdateBaseDirectory(string newDir)
        {
            _config.BaseDirectory = newDir;
            _config.EnsureDirectoryExists();
        }

        private Logger(LogConfig config)
        {
            _config = config;
            EnsureDirectoryExists();
            _logProcessorTask = Task.Factory.StartNew(ProcessLogQueue, _cts.Token, TaskCreationOptions.LongRunning, TaskScheduler.Default);
        }

        public static Logger GetInstance(LogConfig config = null)
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new Logger(config ?? new LogConfig());
                    }
                }
            }
            return _instance;
        }

        // 注册 UI 控件，filter 可选
        public void RegisterOutputControl(RichTextBoxEx control, Func<LogLevel, bool> filter = null)
        {
            if (control == null) return;
            lock (_uiControlsLock)
            {
                if (!_outputControls.ContainsKey(control))
                {
                    _outputControls.Add(control, filter ?? (_ => true));
                }
            }
        }

        public void UnregisterOutputControl(RichTextBoxEx control)
        {
            if (control == null) return;
            lock (_uiControlsLock)
            {
                _outputControls.Remove(control);
            }
        }

        // 日志入队
        public void Debug(string message) => EnqueueLog(LogLevel.Debug, message);
        public void Info(string message) => EnqueueLog(LogLevel.Info, message);
        public void Warning(string message) => EnqueueLog(LogLevel.Warning, message);
        public void Error(string message) => EnqueueLog(LogLevel.Error, message);
        public void Fatal(string message) => EnqueueLog(LogLevel.Fatal, message);
        public void Error(string message, Exception ex) => EnqueueLog(LogLevel.Error, $"[{message}]异常: {ex.Message}\n堆栈跟踪: {ex.StackTrace}");

        private void EnqueueLog(LogLevel level, string message)
        {
            if (string.IsNullOrEmpty(message)) return;

            try
            {
                DateTime timestamp = DateTime.Now;
                var color = GetLogColor(level);
                if (!_logQueue.IsAddingCompleted)
                {
                    _logQueue.TryAdd((level, message, timestamp, color), TimeSpan.FromMilliseconds(100));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"日志入队失败: {ex.Message}");
            }
        }

        private void ProcessLogQueue()
        {
            var token = _cts.Token;
            var fileLogBuffer = new List<string>(100);

            while (!token.IsCancellationRequested)
            {
                try
                {
                    var logEntry = _logQueue.Take(token);
                    string fullLog = $"[{logEntry.Timestamp:HH:mm:ss.fff}] [{logEntry.Level}] {logEntry.Message}{Environment.NewLine}";

                    // 批量写文件
                    fileLogBuffer.Add(fullLog);
                    if (fileLogBuffer.Count >= 100 || _logQueue.Count == 0)
                    {
                        WriteToFileBatch(fileLogBuffer);
                        fileLogBuffer.Clear();
                    }

                    // 批量更新 UI
                    if (_config.ShowInUI)
                    {
                        lock (_uiBufferLock)
                        {
                            _uiLogBuffer.Add((logEntry.Level, fullLog, logEntry.Color));
                            if (_uiLogBuffer.Count >= 50 || _logQueue.Count == 0)
                            {
                                UpdateUIBatchForAllControls(_uiLogBuffer);
                                _uiLogBuffer.Clear();
                            }
                        }
                    }
                }
                catch (OperationCanceledException) { break; }
                catch (Exception ex) { Console.WriteLine($"日志处理异常: {ex.Message}"); }
            }

            // 处理剩余缓冲区
            if (fileLogBuffer.Count > 0) WriteToFileBatch(fileLogBuffer);
            if (_uiLogBuffer.Count > 0 && _config.ShowInUI)
            {
                lock (_uiBufferLock)
                {
                    UpdateUIBatchForAllControls(_uiLogBuffer);
                    _uiLogBuffer.Clear();
                }
            }
        }

        private void WriteToFileBatch(List<string> logEntries)
        {
            if (logEntries == null || logEntries.Count == 0) return;

            DateTime firstLogTime = logEntries[0].Contains("[")
                ? DateTime.ParseExact(logEntries[0].Substring(1, 12), "HH:mm:ss.fff", null)
                : DateTime.Now;

            string SecondDir = "运行日志";
            string LogDateTime = firstLogTime.ToString("yyyyMMdd");
            string fullDir = Path.Combine(_config.BaseDirectory, SecondDir, LogDateTime);

            if (!Directory.Exists(fullDir)) Directory.CreateDirectory(fullDir);

            string fileName = _config.SeparateByLevel
                ? $"{firstLogTime:MMddHH}_{logEntries[0].Split('[')[2].Split(']')[0]}.log"
                : $"{firstLogTime:MMddHH}_Log.log";

            string filePath = Path.Combine(fullDir, fileName);

            if (File.Exists(filePath) && new FileInfo(filePath).Length > _config.MaxFileSizeMB * 1024 * 1024)
            {
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                string ext = Path.GetExtension(fileName);
                filePath = Path.Combine(fullDir, $"{fileNameWithoutExt}_{Guid.NewGuid().ToString("N").Substring(0, 4)}{ext}");
            }

            lock (_writeLock)
            {
                using (var sw = new StreamWriter(filePath, true, Encoding.UTF8))
                {
                    foreach (var log in logEntries) sw.Write(log);
                }
            }
        }

        private void UpdateUIBatchForAllControls(List<(LogLevel Level, string LogText, System.Drawing.Color Color)> logEntries)
        {
            lock (_uiControlsLock)
            {
                foreach (var kvp in _outputControls)
                {
                    var control = kvp.Key;
                    var filter = kvp.Value;

                    if (control.IsDisposed) continue;

                    var filteredLogs = logEntries.Where(e => filter(e.Level)).ToList();
                    if (filteredLogs.Count == 0) continue;

                    control.Invoke(new Action(() =>
                    {
                        control.SuspendLayout();
                        bool isAtBottom = control.SelectionStart >= control.TextLength - 1;

                        foreach (var entry in filteredLogs)
                        {
                            control.SelectionStart = control.TextLength;
                            control.SelectionColor = entry.Color;
                            control.AppendText(entry.LogText);
                        }

                        if (control.Lines.Length > 500)
                        {
                            var newLines = new string[500];
                            Array.Copy(control.Lines, control.Lines.Length - 500, newLines, 0, 500);
                            control.Lines = newLines;
                            control.SelectionStart = control.TextLength;
                        }

                        if (isAtBottom)
                        {
                            control.SelectionStart = control.TextLength;
                            control.ScrollToCaret();
                        }

                        control.ResumeLayout();
                    }));
                }
            }
        }

        private System.Drawing.Color GetLogColor(LogLevel level)
        {
            switch (level)
            {
                case LogLevel.Debug:
                    return System.Drawing.Color.Blue;
                case LogLevel.Info:
                    return System.Drawing.Color.Green;
                case LogLevel.Warning:
                    return System.Drawing.Color.Orange;
                case LogLevel.Error:
                    return System.Drawing.Color.Red;
                case LogLevel.Fatal:
                    return System.Drawing.Color.Purple;
                default:
                    return System.Drawing.Color.Black;
            }
        }

        private void EnsureDirectoryExists()
        {
            if (!Directory.Exists(_config.BaseDirectory))
                Directory.CreateDirectory(_config.BaseDirectory);
        }

        public void Dispose()
        {
            _cts.Cancel();
            _logProcessorTask.Wait(1000);
            _logQueue.CompleteAdding();
            _logQueue.Dispose();
            _cts.Dispose();
        }

        ~Logger()
        {
            Dispose();
        }
    }
}