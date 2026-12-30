using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

/// <summary>
/// 最近NG图像路径管理器
/// 自动维护最多10条记录，超过时覆盖最早的一条
/// 支持断电自动保存和开机自动加载
/// 线程安全实现
/// </summary>
namespace AttachMachine
{
    public class NgImagePathManager
    {
        // 最大保存数量
        private const int MaxCapacity = 10;

        // 默认配置文件路径（程序运行目录下的Config文件夹）
        private readonly string _configFilePath;

        // 内部存储集合
        private readonly List<string> _imagePaths = new List<string>(MaxCapacity);

        // 线程同步锁
        private readonly object _lockObj = new object();

        /// <summary>
        /// 获取当前保存的NG图像路径数量
        /// </summary>
        public int Count
        {
            get
            {
                lock (_lockObj)
                {
                    return _imagePaths.Count;
                }
            }
        }

        /// <summary>
        /// 获取最大容量（固定为10）
        /// </summary>
        public int Capacity => MaxCapacity;

        /// <summary>
        /// 构造函数
        /// 使用默认配置文件路径：程序运行目录\Config\NgImageHistory.json
        /// 自动加载历史记录
        /// </summary>
        public NgImagePathManager()
        {
            // 构建默认配置文件路径
            string configDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config");
            _configFilePath = Path.Combine(configDir, "NgImageHistory.json");

            // 初始化并加载历史数据
            InitializeAndLoad();
        }

        /// <summary>
        /// 构造函数
        /// 使用指定的配置文件路径
        /// 自动加载历史记录
        /// </summary>
        /// <param name="configFilePath">配置文件完整路径</param>
        public NgImagePathManager(string configDirPath,string FileName)
        {
            string configDir = configDirPath;

            _configFilePath = Path.Combine(configDir, $"{FileName}.json");

            // 初始化并加载历史数据
            InitializeAndLoad();
        }

        /// <summary>
        /// 初始化并加载历史数据
        /// </summary>
        private void InitializeAndLoad()
        {
            lock (_lockObj)
            {
                try
                {
                    // 确保配置目录存在
                    string configDir = Path.GetDirectoryName(_configFilePath);
                    if (!Directory.Exists(configDir))
                    {
                        Directory.CreateDirectory(configDir);
                    }

                    // 如果配置文件存在，加载历史记录
                    if (File.Exists(_configFilePath))
                    {
                        string jsonContent = File.ReadAllText(_configFilePath);
                        var loadedPaths = JsonConvert.DeserializeObject<List<string>>(jsonContent);

                        if (loadedPaths != null)
                        {
                            // 只保留最多MaxCapacity条记录，防止配置文件被手动修改导致容量超标
                            _imagePaths.AddRange(loadedPaths.Take(MaxCapacity));
                        }
                    }
                }
                catch (Exception ex)
                {
                    // 记录异常（建议替换为你项目中的日志组件）
                    System.Diagnostics.Debug.WriteLine($"加载NG图像历史记录失败: {ex.Message}");

                    // 加载失败时清空集合，确保程序正常运行
                    _imagePaths.Clear();

                    // 尝试创建新的空配置文件
                    SaveInternal();
                }
            }
        }

        /// <summary>
        /// 添加一条新的NG图像路径
        /// 如果已达到最大容量，自动移除最早的一条
        /// 添加成功后自动保存到文件
        /// </summary>
        /// <param name="imagePath">NG图像的完整路径</param>
        /// <exception cref="ArgumentNullException">路径为空时抛出</exception>
        public void Add(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                throw new ArgumentNullException(nameof(imagePath), "图像路径不能为空");

            lock (_lockObj)
            {
                // 如果已达到最大容量，移除最早的一条（索引0）
                if (_imagePaths.Count >= MaxCapacity)
                {
                    _imagePaths.RemoveAt(0);
                }

                // 添加新路径到末尾（最新的记录）
                _imagePaths.Add(imagePath);

                // 自动保存到文件
                SaveInternal();
            }
        }

        /// <summary>
        /// 获取所有NG图像路径（按时间顺序，最早的在前，最新的在后）
        /// </summary>
        /// <returns>路径数组的副本</returns>
        public string[] GetAllPaths()
        {
            lock (_lockObj)
            {
                // 返回副本，防止外部修改内部集合
                return _imagePaths.ToArray();
            }
        }

        /// <summary>
        /// 获取最新的NG图像路径
        /// </summary>
        /// <returns>最新路径，如果没有则返回null</returns>
        public string GetLatestPath()
        {
            lock (_lockObj)
            {
                return _imagePaths.Count == 0 ? null : _imagePaths.Last();
            }
        }

        /// <summary>
        /// 获取最早的NG图像路径
        /// </summary>
        /// <returns>最早路径，如果没有则返回null</returns>
        public string GetEarliestPath()
        {
            lock (_lockObj)
            {
                return _imagePaths.Count == 0 ? null : _imagePaths.First();
            }
        }

        /// <summary>
        /// 清空所有NG图像路径记录
        /// 清空后自动保存到文件
        /// </summary>
        public void Clear()
        {
            lock (_lockObj)
            {
                _imagePaths.Clear();
                SaveInternal();
            }
        }

        /// <summary>
        /// 手动强制保存当前状态到文件
        /// 一般情况下不需要调用，Add和Clear会自动保存
        /// </summary>
        public void ForceSave()
        {
            lock (_lockObj)
            {
                SaveInternal();
            }
        }

        /// <summary>
        /// 手动重新从文件加载历史记录
        /// 会覆盖当前内存中的数据
        /// </summary>
        public void ReloadFromFile()
        {
            lock (_lockObj)
            {
                _imagePaths.Clear();
                InitializeAndLoad();
            }
        }

        /// <summary>
        /// 内部保存方法（必须在lock保护下调用）
        /// 使用原子写入方式防止断电导致文件损坏
        /// </summary>
        private void SaveInternal()
        {
            try
            {
                // 先写入临时文件，成功后再替换原文件
                // 这是防止写入过程中断电导致文件损坏的标准做法
                string tempFilePath = _configFilePath + ".tmp";

                // 序列化并写入临时文件
                string jsonContent = JsonConvert.SerializeObject(_imagePaths, Formatting.Indented);
                File.WriteAllText(tempFilePath, jsonContent);

                // 如果原文件存在，先删除
                if (File.Exists(_configFilePath))
                {
                    File.Delete(_configFilePath);
                }

                // 将临时文件重命名为正式文件
                File.Move(tempFilePath, _configFilePath);
            }
            catch (Exception ex)
            {
                // 记录异常（建议替换为你项目中的日志组件）
                System.Diagnostics.Debug.WriteLine($"保存NG图像历史记录失败: {ex.Message}");
            }
        }
    }
}