//using DevComponents.DotNetBar.Controls;
//using System;
//using System.Collections.Concurrent;
//using System.Collections.Generic;
//using System.IO;
//using System.Text;
//using System.Threading;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//namespace AttachMachine
//{
//    // 日志级别枚举
//    public enum LogLevel
//    {
//        Debug,
//        Info,
//        Warning,
//        Error,
//        Fatal
//    }

//    // 日志配置类
//    public class LogConfig
//    {
//        //public string BaseDirectory { get; set; } = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
//        public bool ShowInUI { get; set; } = true;
//        public bool SeparateByLevel { get; set; } = true;
//        public int MaxFileSizeMB { get; set; } = 5;

//        private string _baseDirectory;
//        public string BaseDirectory
//        {
//            get => _baseDirectory;
//            set
//            {
//                _baseDirectory = value;
//                EnsureDirectoryExists(); // 确保新路径存在
//            }
//        }

//        // 确保目录存在的方法
//        public void EnsureDirectoryExists()
//        {
//            if (!Directory.Exists(BaseDirectory))
//            {
//                Directory.CreateDirectory(BaseDirectory);
//            }
//        }



//    }

//    // 日志单例类（优化后）
//    public sealed class Logger : IDisposable
//    {
//        private static volatile Logger _instance;
//        private static readonly object _lock = new object();
//        private readonly LogConfig _config;
//        private RichTextBoxEx _outputControl;
//        private readonly object _writeLock = new object();

//        // 异步队列与任务
//        private readonly BlockingCollection<(LogLevel Level, string Message, DateTime Timestamp, System.Drawing.Color Color)> _logQueue =
//            new BlockingCollection<(LogLevel, string, DateTime, System.Drawing.Color)>(boundedCapacity: 10000);
//        private readonly Task _logProcessorTask;
//        private readonly CancellationTokenSource _cts = new CancellationTokenSource();
//       // private readonly List<string> _uiLogBuffer = new List<string>(capacity: 50);

//        private readonly List<(string LogText, System.Drawing.Color Color)> _uiLogBuffer = new List<(string, System.Drawing.Color)>(capacity: 50);
//        private readonly object _uiBufferLock = new object();
//        public void UpdateBaseDirectory(string newDir)
//        {
//            _config.BaseDirectory = newDir;
//            _config.EnsureDirectoryExists();
//        }
//        // 私有构造函数
//        private Logger(LogConfig config)
//        {
//            _config = config;
//            EnsureDirectoryExists();
//            // 启动后台日志处理任务
//            _logProcessorTask = Task.Factory.StartNew(
//                ProcessLogQueue,
//                _cts.Token,
//                TaskCreationOptions.LongRunning,
//                TaskScheduler.Default
//            );

//            UpdateBaseDirectory(Para_System.strPath_保存日志路径);
//        }

//        // 获取单例实例
//        public static Logger GetInstance(LogConfig config = null)
//        {
//            if (_instance == null)
//            {
//                lock (_lock)
//                {
//                    if (_instance == null)
//                    {
//                        _instance = new Logger(config ?? new LogConfig());
//                    }
//                }
//            }
//            return _instance;
//        }

//        // 设置UI输出控件
//        public void SetOutputControl(RichTextBoxEx control)
//        {
//            _outputControl = control;
//        }

//        // 各种日志级别的写入方法（仅入队，不阻塞主线程）
//        public void Debug(string message) => EnqueueLog(LogLevel.Debug, message);
//        public void Info(string message) => EnqueueLog(LogLevel.Info, message);
//        public void Warning(string message) => EnqueueLog(LogLevel.Warning, message);
//        public void Error(string message) => EnqueueLog(LogLevel.Error, message);
//        public void Fatal(string message) => EnqueueLog(LogLevel.Fatal, message);
//        public void Error(string message, Exception ex) => EnqueueLog(LogLevel.Error, $"[{message}]异常: {ex.Message}\n堆栈跟踪: {ex.StackTrace}");

//        // 入队日志（非阻塞操作）
//        private void EnqueueLog(LogLevel level, string message)
//        {
//            if (string.IsNullOrEmpty(message)) return;

//            try
//            {
//                DateTime timestamp = DateTime.Now;
//                var color = GetLogColor(level);
//                if (!_logQueue.IsAddingCompleted)
//                {
//                    _logQueue.TryAdd((level, message, timestamp, color), timeout: TimeSpan.FromMilliseconds(100));
//                }
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"日志入队失败: {ex.Message}");
//            }
//        }

//        // 后台处理队列：批量写入文件+更新UI
//        private void ProcessLogQueue()
//        {
//            var token = _cts.Token;
//            var fileLogBuffer = new List<string>(capacity: 100);

//            while (!token.IsCancellationRequested)
//            {
//                try
//                {
//                    var logEntry = _logQueue.Take(token);
//                    string fullLog = $"[{logEntry.Timestamp:HH:mm:ss.fff}] [{logEntry.Level}] {logEntry.Message}{Environment.NewLine}";

//                    // 批量写入文件
//                    fileLogBuffer.Add(fullLog);
//                    if (fileLogBuffer.Count >= 100 || _logQueue.Count == 0)
//                    {
//                        WriteToFileBatch(fileLogBuffer);
//                        fileLogBuffer.Clear();
//                    }

//                    // 批量更新UI
//                    if (_config.ShowInUI && _outputControl != null && !_outputControl.IsDisposed)
//                    {
//                        lock (_uiBufferLock)
//                        {
//                            //_uiLogBuffer.Add(fullLog);
//                            _uiLogBuffer.Add((fullLog, logEntry.Color));
//                            if (_uiLogBuffer.Count >= 50 || _logQueue.Count == 0)
//                            {
//                                //UpdateUIBatch(_uiLogBuffer, logEntry.Color);

//                                UpdateUIBatch2(_uiLogBuffer);
//                                _uiLogBuffer.Clear();
//                            }
//                        }
//                    }
//                }
//                catch (OperationCanceledException)
//                {
//                    break;
//                }
//                catch (Exception ex)
//                {
//                    Console.WriteLine($"日志处理异常: {ex.Message}");
//                }
//            }

//            // 退出前处理剩余缓冲区
//            if (fileLogBuffer.Count > 0) WriteToFileBatch(fileLogBuffer);
//            if (_uiLogBuffer.Count > 0 && _config.ShowInUI && _outputControl != null && !_outputControl.IsDisposed)
//            {
//                lock (_uiBufferLock)
//                {
//                    //UpdateUIBatch(_uiLogBuffer, System.Drawing.Color.Black);
//                    UpdateUIBatch2(_uiLogBuffer);
//                    _uiLogBuffer.Clear();
//                }
//            }
//        }









//        // 批量写入文件（优化I/O）
//        private void WriteToFileBatch(List<string> logEntries)
//        {
//            if (logEntries == null || logEntries.Count == 0) return;

//            DateTime firstLogTime = logEntries[0].Contains("[")
//                ? DateTime.ParseExact(logEntries[0].Substring(1, 12), "HH:mm:ss.fff", null)
//                : DateTime.Now;
//            //string yearDir = firstLogTime.ToString("yyyy");
//            //string monthDayDir = firstLogTime.ToString("MMdd");
//            //string fullDir = Path.Combine(_config.BaseDirectory, yearDir, monthDayDir);

//            string SecondDir = "运行日志";
//            string LogDateTime = firstLogTime.ToString("yyyyMMdd");
//            string fullDir = Path.Combine(_config.BaseDirectory, SecondDir, LogDateTime);
//            string fileName;




//            if (!Directory.Exists(fullDir))
//            {
//                Directory.CreateDirectory(fullDir);
//            }

//            if (_config.SeparateByLevel)
//            {
//                fileName = $"{firstLogTime:MMddHH}_{logEntries[0].Split('[')[2].Split(']')[0]}.log";
//            }
//            else
//            {
//                fileName = $"{firstLogTime:MMddHH}_Log.log";
//            }

//            string filePath = Path.Combine(fullDir, fileName);

//            if (File.Exists(filePath) && new FileInfo(filePath).Length > _config.MaxFileSizeMB * 1024 * 1024)
//            {
//                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
//                string ext = Path.GetExtension(fileName);
//                filePath = Path.Combine(fullDir, $"{fileNameWithoutExt}_{Guid.NewGuid().ToString("N").Substring(0, 4)}{ext}");
//            }

//            lock (_writeLock)
//            {
//                using (var sw = new StreamWriter(filePath, true, Encoding.UTF8))
//                {
//                    foreach (var log in logEntries)
//                    {
//                        sw.Write(log);
//                    }
//                }
//            }
//        }

//        // 批量更新UI（减少重绘）
//        private void UpdateUIBatch(List<string> logEntries, System.Drawing.Color color)
//        {
//            if (logEntries == null || logEntries.Count == 0 || _outputControl.IsDisposed) return;

//            string batchLog = string.Join(string.Empty, logEntries);
//            _outputControl.Invoke(new Action(() =>
//            {
//                if (_outputControl.IsDisposed) return;

//                bool isAtBottom = _outputControl.SelectionStart >= _outputControl.TextLength - 1;
//                _outputControl.SelectionStart = _outputControl.TextLength;
//                _outputControl.SelectionColor = color;
//                _outputControl.AppendText(batchLog);

//                if (_outputControl.Lines.Length > 500)
//                {
//                    var newLines = new string[500];
//                    Array.Copy(_outputControl.Lines, _outputControl.Lines.Length - 500, newLines, 0, 500);
//                    _outputControl.Lines = newLines;
//                    _outputControl.SelectionStart = _outputControl.TextLength;
//                }

//                if (isAtBottom)
//                {
//                    _outputControl.SelectionStart = _outputControl.TextLength;
//                    _outputControl.ScrollToCaret();
//                }
//            }));
//        }
//        // 批量更新UI（核心修复：每条日志单独设置颜色）
//        private void UpdateUIBatch2(List<(string LogText, System.Drawing.Color Color)> logEntries)
//        {
//            if (logEntries == null || logEntries.Count == 0 || _outputControl.IsDisposed) return;

//            _outputControl.Invoke(new Action(() =>
//            {
//                if (_outputControl.IsDisposed) return;

//                // 暂停重绘，提升性能
//                _outputControl.SuspendLayout();
//                bool isAtBottom = _outputControl.SelectionStart >= _outputControl.TextLength - 1;

//                foreach (var entry in logEntries)
//                {
//                    _outputControl.SelectionStart = _outputControl.TextLength;
//                    _outputControl.SelectionColor = entry.Color;
//                    _outputControl.AppendText(entry.LogText);
//                }

//                // 限制日志行数，防止内存溢出
//                if (_outputControl.Lines.Length > 500)
//                {
//                    var newLines = new string[500];
//                    Array.Copy(_outputControl.Lines, _outputControl.Lines.Length - 500, newLines, 0, 500);
//                    _outputControl.Lines = newLines;
//                    _outputControl.SelectionStart = _outputControl.TextLength;
//                }

//                // 保持滚动到底部
//                if (isAtBottom)
//                {
//                    _outputControl.SelectionStart = _outputControl.TextLength;
//                    _outputControl.ScrollToCaret();
//                }

//                // 恢复重绘
//                _outputControl.ResumeLayout();
//            }));
//        }

//        // 获取日志颜色
//        private System.Drawing.Color GetLogColor(LogLevel level)
//        {
//            switch (level)
//            {
//                case LogLevel.Debug: return System.Drawing.Color.Blue;
//                case LogLevel.Info: return System.Drawing.Color.Green;
//                case LogLevel.Warning: return System.Drawing.Color.Orange;
//                case LogLevel.Error: return System.Drawing.Color.Red;
//                case LogLevel.Fatal: return System.Drawing.Color.Purple;
//                default: return System.Drawing.Color.Black;
//            }
//        }

//        // 确保目录存在
//        private void EnsureDirectoryExists()
//        {
//            if (!Directory.Exists(_config.BaseDirectory))
//            {
//                Directory.CreateDirectory(_config.BaseDirectory);
//            }
//        }

//        // 资源释放
//        public void Dispose()
//        {
//            _cts.Cancel();
//            _logProcessorTask.Wait(1000);
//            _logQueue.CompleteAdding();
//            _logQueue.Dispose();
//            _cts.Dispose();
//        }

//        ~Logger()
//        {
//            Dispose();
//        }
//    }
//}