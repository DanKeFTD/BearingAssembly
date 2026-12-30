using Modbus.Device;
using Modbus.Data;
using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Text;
using System.IO;
using Tool;
using System.Collections.Generic;

namespace AttachMachine
{
    // ===================== 1. 基础配置类 =====================
    public class FeederModbusConfig
    {
        public string SlaveIp { get; set; } = "0.0.0.0";//192.168.10.3
        public int TcpPort { get; set; } = 502;//886
        public byte SlaveId { get; set; } = 1;
        public ushort RegisterTotalCount { get; set; } = 100;
        public ushort HeartbeatTimeoutMs { get; set; } = 3000;
        public ushort HeartbeatIntervalMs { get; set; } = 1000;

        public string Name { get; set; } = "";
        public FeederModbusConfig(string name)
        {
            Name = name;
        }
        public bool WritePara(string strpath2)
        {
            try
            {
                string strpath = strpath2 + "\\" + "ConfigPara" + ".ini";
                if (File.Exists(strpath) == false)
                {
                    File.Create(strpath).Dispose();
                }
                IniOperate.Write(Name, "SlaveIp", SlaveIp.ToString(), strpath);
                IniOperate.Write(Name, "TcpPort", TcpPort.ToString(), strpath);
                IniOperate.Write(Name, "SlaveId", SlaveId.ToString(), strpath);
   
                return true;
            }
            catch (Exception err)
            {
                return false;
            }
        }

        public bool ReadPara(string strpath2)
        {
            try
            {
                string strpath = strpath2 + "\\" + "ConfigPara" + ".ini";
                TcpPort = IniOperate.Read_int(Name, "TcpPort", strpath);
                SlaveIp = IniOperate.Read_string(Name, "SlaveIp", strpath);
                SlaveId = (byte)IniOperate.Read_int(Name, "SlaveId", strpath);
                return true;
            }
            catch (Exception err)
            {
                return false;
            }
        }




    }

    // ===================== 2. 寄存器地址枚举 =====================

    public enum RegisterAddresses : ushort
    {
        // 输入寄存器（上料→AA）
        FeederHeartbeat = 5,                 //上料设备心跳   NModubus4 库的限制只能从0开始
        AaRequestReceivedFlag = 1,           //收到AA设备上料请求
        FeedingCompletedFlag = 2,            //通知AA设备上料完成
        LensCodeStart = 10,                  //镜头码地址
        LensCodeEnd = 39,
        ChipCodeStart = 50,                 //芯片码地址
        ChipCodeEnd = 79,

        // 保持寄存器（AA→上料）
        AaHeartbeat = 5,                   //AA设备形态哦地址
        AaFeedingRequest = 1,              //AA设备上料请求
        AaBusySignal = 2,                  //AA设备Busy信号
        AaTrayStatus = 3                   //AATray盘状态
    }
    // ===================== 3. 心跳状态枚举 =====================
    //public enum HeartbeatStatus
    //{
    //    Normal,     // 心跳正常
    //    Timeout,    // 心跳超时
    //    Disconnected// 通讯断开
    //}

    // ===================== 3. 核心通讯工具类（AaModbusHelper） =====================
    //在 Modbus-TCP 通讯架构中，【ModbusTcpSlave 】类的核心角色是 “被动响应的服务端”，具体作用包括：
    //监听指定 IP 和端口，等待主站（如 AA 设备、PLC）的 TCP 连接请求；
    //接收主站发送的 Modbus 指令（如读取寄存器、写入参数），并验证指令合法性（如功能码是否支持、寄存器地址是否有效）；
    //基于指令类型，读取或修改自身维护的寄存器数据（输入寄存器、保持寄存器等）；
    //按照 Modbus 协议格式封装响应数据，回传给主站；
    //维护通讯连接状态，处理连接断开、超时重连等异常场景。
    public class AaModbusHelper : IDisposable
    {
        #region 基础配置&字段
        private readonly FeederModbusConfig _config;  //Modubus通讯配置配置类

        private ModbusTcpSlave _modbusSlave;
        private TcpListener _tcpListener;              //监听主站的请求

        private Thread _commThread;
        private Thread _heartbeatThread;               // 独立的心跳线程
        private bool _isCommRunning;
        private readonly object _lockObj = new object(); // 线程安全锁


        // 心跳相关字段
        private bool _isHeartbeatRunning;
        private ushort _localHeartbeatValue = 0;                       // 本地发送的心跳值（递增）
        private ushort _remoteHeartbeatLastValue = 0;                  // 远端心跳上一次值
        private DateTime _remoteHeartbeatLastTime = DateTime.MinValue; // 远端心跳最后更新时间
        private HeartbeatStatus _heartbeatStatus = HeartbeatStatus.Disconnected;
        /// <summary>通讯状态变更事件（供外部监听）</summary>
        public event Action<bool, string> OnCommStatusChanged;
        /// <summary>心跳状态变更事件（状态+描述）</summary>
        public event Action<HeartbeatStatus, string> OnHeartbeatStatusChanged;

        // 手动连接状态
        private bool _isConnected;

        #region 手动连接新增属性
        /// <summary>
        /// 是否已连接（手动/自动）
        /// </summary>
        public bool IsConnected
        {
            get
            {
                lock (_lockObj)
                    return _isConnected;
            }
            private set
            {
                if (_isConnected != value)
                {
                    _isConnected = value;
                }
            }
        }

        public bool IsRunning => _isCommRunning;//用于标记「通讯循环线程是否在运行」
        #endregion


        #endregion

        #region 构造函数
        public AaModbusHelper(FeederModbusConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }
        #endregion

        #region 启动/停止通讯
        public void StartComm(int timeOut = 3000)
        {
            lock (_lockObj)
            {
                if (_isCommRunning) return;

                _isCommRunning = true;
                _commThread = new Thread(RunCommLoop)
                {
                    Name = "AaModbusComm",
                    IsBackground = true
                };
                _commThread.Start();
                // 等待通讯启动完成
                if (!SpinWait.SpinUntil(() => _tcpListener != null && _tcpListener.Server.IsBound, timeOut))
                {
                    StopComm();
                    throw new TimeoutException("Modbus通讯启动超时，请检查IP/端口配置");
                }

                System.Threading.Thread.Sleep(500);
                // 启动心跳线程
                StartHeartbeat();

                OnCommStatusChanged?.Invoke(true, "通讯启动成功，心跳线程已启动");
            }
        }


        public void StopComm()
        {
            lock (_lockObj)
            {
                try
                {
                    if (!_isCommRunning)
                        return;

                    _isCommRunning = false;
                    StopHeartbeat();

                    // 先拿引用
                    var slave = _modbusSlave;
                    _modbusSlave = null;
                    _tcpListener = null;

                    // ==============================================
                    // 【终极根治】直接关闭 Modbus 内部的监听 Socket
                    // ==============================================
                    if (slave != null)
                    {
                        try
                        {
                            // 反射拿到 ModbusTcpSlave 内部的 listener socket
                            var listenerField = slave.GetType().GetField("listener",
                                System.Reflection.BindingFlags.Instance |
                                System.Reflection.BindingFlags.NonPublic);

                            if (listenerField != null)
                            {
                                var socket = listenerField.GetValue(slave) as Socket;
                                if (socket != null)
                                {
                                    // 关闭 + 释放 → 让 BeginAccept 彻底死亡
                                    socket.Close();
                                    socket.Dispose();
                                }
                            }
                        }
                        catch { }
                    }

                    // 再释放从机
                    try { slave?.Dispose(); } catch { }

                    // 等待系统清理异步操作
                    Thread.Sleep(200);

                    // 等待线程退出
                    try
                    {
                        if (_commThread != null && _commThread.IsAlive)
                            _commThread.Join(2000);
                    }
                    catch { }
                }
                catch
                {
                    // 静默
                }
            }
        }
        /// <summary>启动心跳线程</summary>
        private void StartHeartbeat()
        {
            if (_isHeartbeatRunning) return;

            _isHeartbeatRunning = true;
            _heartbeatThread = new Thread(RunHeartbeatLoop)
            {
                Name = "AaModbusHeartbeat",
                IsBackground = true,
                Priority = ThreadPriority.Normal
            };
            _heartbeatThread.Start();
        }

        /// <summary>停止心跳线程</summary>
        private void StopHeartbeat()
        {
            if (!_isHeartbeatRunning) return;

            _isCommRunning = false;
            _isHeartbeatRunning = false;
            _heartbeatThread?.Join(2000);
            _heartbeatStatus = HeartbeatStatus.Disconnected;
            //OnHeartbeatStatusChanged?.Invoke(_heartbeatStatus, "心跳线程已停止");
        }
        #endregion

        #region 心跳线程
        /// <summary>心跳循环：发送本地心跳 + 检测远端心跳</summary>
        private void RunHeartbeatLoop()
        {
            while (_isHeartbeatRunning && _isCommRunning)
            {
                try
                {

                    // 1. 发送本地心跳（上料设备→AA）
                    _localHeartbeatValue = (ushort)((_localHeartbeatValue + 1) % 65535);
                    WriteFeederInputRegister((ushort)RegisterAddresses.FeederHeartbeat, _localHeartbeatValue);
                    // 2. 读取远端心跳（AA→上料设备）
                    var remoteHeartbeat = ReadAaHoldingRegister((ushort)RegisterAddresses.AaHeartbeat);
                    // 3. 检测远端心跳是否变化
                    if (remoteHeartbeat != _remoteHeartbeatLastValue)
                    {
                        _remoteHeartbeatLastValue = remoteHeartbeat;
                        _remoteHeartbeatLastTime = DateTime.Now;
                        // 更新心跳状态为正常
                        if (_heartbeatStatus != HeartbeatStatus.Normal)
                        {
                            _heartbeatStatus = HeartbeatStatus.Normal;
                            OnHeartbeatStatusChanged?.Invoke(_heartbeatStatus, $"AA设备心跳正常，当前值：{remoteHeartbeat}");
                        }
                        else if (_heartbeatStatus == HeartbeatStatus.Normal)
                        {
                            _heartbeatStatus = HeartbeatStatus.Normal;
                            OnHeartbeatStatusChanged?.Invoke(_heartbeatStatus, $"AA设备心跳正常，当前值：{remoteHeartbeat}");
                        }
                    }
                    else
                    {
                        // 心跳值未变化，检测是否超时
                        var timeSpan = DateTime.Now - _remoteHeartbeatLastTime;
                        if (timeSpan.TotalMilliseconds > _config.HeartbeatTimeoutMs)
                        {
                            if (_heartbeatStatus != HeartbeatStatus.Timeout)
                            {
                                _heartbeatStatus = HeartbeatStatus.Timeout;
                                OnHeartbeatStatusChanged?.Invoke(_heartbeatStatus, $"AA设备心跳超时（{_config.HeartbeatTimeoutMs}ms），最后值：{_remoteHeartbeatLastValue}");
                            }
                        }
                    }

                    // 按配置的间隔休眠
                    Thread.Sleep(_config.HeartbeatIntervalMs);
                }
                catch (Exception ex)
                {
                    OnHeartbeatStatusChanged?.Invoke(HeartbeatStatus.Disconnected, $"心跳检测异常：{ex.Message}");
                    Thread.Sleep(_config.HeartbeatIntervalMs);
                }
            }
        }

        /// <summary>获取当前心跳状态（对外只读）</summary>
        public HeartbeatStatus GetHeartbeatStatus()
        {
            return _heartbeatStatus;
        }
        #endregion

        #region 通讯线程
        private void RunCommLoop()
        {
            try
            {
                IPAddress slaveIp = IPAddress.Parse(_config.SlaveIp);
                _tcpListener = new TcpListener(slaveIp, _config.TcpPort);
                _tcpListener.Start();

                _modbusSlave = ModbusTcpSlave.CreateTcp(_config.SlaveId, _tcpListener);  //让从站既具备 “通过 TCP 接收主站连接” 的能力，又具备“解析 Modbus 指令、处理寄存器数据” 的能力：
                while (_isCommRunning)
                {
                    try
                    {
                        if (_tcpListener.Pending())  //避免主线程被阻塞  检测是否有连接请求（“看”）
                        {
                            _modbusSlave.Listen();//_modbusSlave.Listen(); 和 _tcpListener.Start(); 搞混，但二者有本质区别 —— 前者是 “完整的 Modbus 从站监听”，后者只是 “单纯的 TCP 端口监听”，
                        }
                        else
                        {
                            Thread.Sleep(50);
                        }
                        
                    }
                    catch (Exception ex)
                    {
                        Thread.Sleep(1000);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Modbus通讯线程启动失败：{ex.Message}");
                OnCommStatusChanged?.Invoke(_isCommRunning, $"Modbus监听异常：{ex.Message}");
            }
            finally
            {
                _tcpListener?.Stop();
                _modbusSlave?.Dispose();
            }
        }
        #endregion

        #region 寄存器读写（线程安全）
        public ushort ReadAaHoldingRegister(ushort address)
        {
            lock (_lockObj)
            {
                if (!_isCommRunning) throw new InvalidOperationException("Modbus通讯未启动");
                var internalAddr = address+1;
                if (internalAddr <= 0) return (ushort)65535;

                return _modbusSlave.DataStore.HoldingRegisters.Count > internalAddr
                    ? _modbusSlave.DataStore.HoldingRegisters[internalAddr]
                    : (ushort)65535;                                                   //安全地读取 Modbus 保持寄存器的值，避免数组越界异常。
            }
        }

        public void WriteFeederInputRegister(ushort address, ushort value)
        {
            lock (_lockObj)
            {
                if (!_isCommRunning) throw new InvalidOperationException("Modbus通讯未启动");
                var inputRegs = _modbusSlave.DataStore.InputRegisters;

                // 确保寄存器数量足够
                while (inputRegs.Count <= address) inputRegs.Add(0);

                address = (ushort)(address + 1);

                if (address <= 0) return;
                inputRegs[address] = value;
            }
        }

        public void EmptyCodeRegister(ushort startAddr, ushort endAddr)
        {
            lock (_lockObj)
            {
                startAddr = (ushort)(startAddr + 1);
                endAddr = (ushort)(endAddr + 1);
                var inputRegs = _modbusSlave.DataStore.InputRegisters;
                for (int i = startAddr; i < endAddr; i += 2)
                {
                    inputRegs[i] = 0;
                }
              
            }
        }

        public void WriteAsciiStringToRegisters(string value, ushort startAddr, ushort endAddr)
        {
            lock (_lockObj)
            {
                startAddr= (ushort)(startAddr+1);
                endAddr = (ushort)(endAddr + 1);

                if (startAddr <= 0|| endAddr <= 0) return;

                //首先清空旧的二维码寄存器

                if (!_isCommRunning) throw new InvalidOperationException("Modbus通讯未启动");

                int maxLen = (endAddr - startAddr + 1) * 2; //1 个寄存器可存 2 个 ASCII 字符
                byte[] asciiBytes = string.IsNullOrEmpty(value) ? new byte[0] : Encoding.ASCII.GetBytes(value); //字符串转 ASCII 字节数组
                if (asciiBytes.Length > maxLen) Array.Resize(ref asciiBytes, maxLen);//长度截断

                var inputRegs = _modbusSlave.DataStore.InputRegisters;               //输入寄存器对象
                for (int i = 0; i < asciiBytes.Length; i += 2)
                {
                    // ① 计算当前要写入的寄存器地址
                    ushort regAddr = (ushort)(startAddr + i / 2);
                    if (regAddr > endAddr) break;
                     //② 确保寄存器集合长度足够（避免索引越界）
                    while (inputRegs.Count <= regAddr) inputRegs.Add(0);
                    // ③ 取当前字节和下一个字节（不足补0）
                    byte high = i < asciiBytes.Length ? asciiBytes[i] : (byte)0;
                    byte low = (i + 1) < asciiBytes.Length ? asciiBytes[i + 1] : (byte)0;
                    // ④ 2个字节打包成1个16位寄存器值（ushort）
                    inputRegs[regAddr] = (ushort)((high << 8) | low);
                }
            }
        }
        #endregion

        #region 资源释放
        public void Dispose()
        {
            StopComm();
        }
        #endregion

    }

    /// <summary>
    /// AA设备Modbus通讯工具初始化封装类（单例+一键初始化）
    /// </summary>
    public class AaModbusInitializer : IDisposable
    {
        #region 单例核心字段
        private static readonly Lazy<AaModbusInitializer> _instance = new Lazy<AaModbusInitializer>(() => new AaModbusInitializer(), LazyThreadSafetyMode.ExecutionAndPublication);

        private AaModbusHelper _modbusHelper;
        private FeederModbusConfig _modbusConfig;
        private Action<bool, string> _commStatusCallback;
        private Action<HeartbeatStatus, string> _heartbeatStatusCallback;
        private bool _isInitialized;
        private bool _isDisposed;
        #endregion

        #region 单例访问
        public static AaModbusInitializer Instance => _instance.Value;
        #endregion

        #region 私有构造函数（禁止外部new）
        private AaModbusInitializer() { }
        #endregion

        #region 对外初始化方法
        /// <summary>
        /// 初始化Modbus通讯（含心跳）
        /// </summary>
        /// <param name="config">自定义配置</param>
        /// <param name="commStatusCallback">通讯状态回调</param>
        /// <param name="heartbeatStatusCallback">心跳状态回调</param>
        public void Init(FeederModbusConfig config = null,
                        Action<bool, string> commStatusCallback = null,
                        Action<HeartbeatStatus, string> heartbeatStatusCallback = null)
        {
            if (_isDisposed)
                throw new ObjectDisposedException(nameof(AaModbusInitializer));
            if (_isInitialized)
            {
                DisposeCurrent();
            }

            _modbusConfig = config ;
            //_modbusConfig = config ?? GetDefaultConfig();
            _commStatusCallback = commStatusCallback;
            _heartbeatStatusCallback = heartbeatStatusCallback;

            _modbusHelper = new AaModbusHelper(_modbusConfig);
            _modbusHelper.OnCommStatusChanged += _commStatusCallback;
            _modbusHelper.OnHeartbeatStatusChanged += _heartbeatStatusCallback;

            _modbusHelper.StartComm();
            _isInitialized = true;

            Console.WriteLine("Modbus通讯工具初始化完成（含心跳功能）");
        }

        /// <summary>获取通讯工具实例</summary>
        public AaModbusHelper GetModbusHelper()
        {
            if (!_isInitialized || _modbusHelper == null)
                throw new InvalidOperationException("请先调用Init()初始化通讯工具");
            return _modbusHelper;
        }

        /// <summary>销毁当前实例</summary>
        private void DisposeCurrent()
        {
            _modbusHelper?.Dispose();
            _modbusHelper = null;
            _isInitialized = false;
        }
        #endregion

        #region 资源释放
        public void Dispose()
        {
            if (_isDisposed) return;
            _modbusHelper?.Dispose();
            _modbusHelper = null;
            _modbusConfig = null;
            _commStatusCallback = null;
            _heartbeatStatusCallback = null;
            _isInitialized = false;
            _isDisposed = true;

            Console.WriteLine("Modbus通讯初始化工具已销毁");
        }

        public void CloseCallback()
        {

            _modbusHelper.OnCommStatusChanged -= _commStatusCallback;
            _modbusHelper.OnHeartbeatStatusChanged -= _heartbeatStatusCallback;
        }

        #endregion

    }
}

