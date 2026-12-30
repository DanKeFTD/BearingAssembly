using Modbus.Device;
using Modbus.Data;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AttachMachine
{
    /// <summary>上料设备Modbus从站核心服务（NModbus4适配版）</summary>
    public class FeederModbusSlave : IDisposable
    {
        #region 私有字段
        private readonly FeederModbusConfig _config;
        private ModbusTcpSlave _modbusSlave;
        private TcpListener _tcpListener;
        private CancellationTokenSource _heartbeatCts;
        private Task _heartbeatTask;
        private ushort _feederHeartbeatValue;
        private DateTime _lastAaHeartbeatTime;
        private bool _isDisposed;
        #endregion

        #region 公共事件
        /// <summary>通讯状态变化（true=正常）</summary>
        public event Action<bool> CommunicationStatusChanged;
        /// <summary>AA上料请求触发</summary>
        public event Action AaFeedingRequestTriggered;
        #endregion

        #region 公共属性
        /// <summary>是否处于通讯中</summary>
        public bool IsCommunicating { get; private set; }
        /// <summary>当前AA设备状态</summary>
        public AaDeviceStatus CurrentAaStatus { get; private set; } = new AaDeviceStatus();
        #endregion

        #region 构造函数
        public FeederModbusSlave(FeederModbusConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            InitializeRegisters();
        }
        #endregion

        #region 核心方法
        /// <summary>启动从站服务</summary>
        public async Task StartSlaveAsync()
        {
            if (IsCommunicating)
            {
                Console.WriteLine("从站服务已运行");
                return;
            }

            try
            {
                // 1. 创建TCP监听
                var slaveIp = IPAddress.Parse(_config.SlaveIp);
                _tcpListener = new TcpListener(slaveIp, _config.TcpPort);
                _tcpListener.Start();
                Console.WriteLine($"TCP监听启动：{_config.SlaveIp}:{_config.TcpPort}");

                // 2. 创建NModbus4从站实例
                _modbusSlave = ModbusTcpSlave.CreateTcp(_config.SlaveId, _tcpListener);
                _modbusSlave.ModbusSlaveRequestReceived += OnAaRequestReceived; // 绑定主站请求事件

                // 3. 启动心跳监测
                _heartbeatCts = new CancellationTokenSource();
                _heartbeatTask = Task.Run(HeartbeatMonitorAsync, _heartbeatCts.Token);

                // 4. 启动从站监听
                _ = Task.Run(() => _modbusSlave.Listen());
                IsCommunicating = true;
                CommunicationStatusChanged?.Invoke(true);
                Console.WriteLine("上料设备从站服务启动成功");
            }
            catch (Exception ex)
            {
                IsCommunicating = false;
                CommunicationStatusChanged?.Invoke(false);
                Console.WriteLine($"启动失败：{ex.Message}");
                throw;
            }
        }

        /// <summary>停止从站服务</summary>
        public void StopSlave()
        {
            if (!IsCommunicating) return;

            _heartbeatCts?.Cancel();
            _heartbeatTask?.Wait(1000);
            _modbusSlave?.Dispose();
            _tcpListener?.Stop();

            IsCommunicating = false;
            CommunicationStatusChanged?.Invoke(false);
            Console.WriteLine("从站服务已停止");
        }

        /// <summary>设置镜头码（ASCII写入输入寄存器）</summary>
        public void SetLensCode(string lensCode)
        {
            WriteAsciiToRegisters(
                lensCode,
                (ushort)RegisterAddresses.LensCodeStart,
                (ushort)RegisterAddresses.LensCodeEnd,
                _modbusSlave.DataStore.InputRegisters
            );
        }

        /// <summary>设置芯片码（ASCII写入输入寄存器）</summary>
        public void SetChipCode(string chipCode)
        {
            WriteAsciiToRegisters(
                chipCode,
                (ushort)RegisterAddresses.ChipCodeStart,
                (ushort)RegisterAddresses.ChipCodeEnd,
                _modbusSlave.DataStore.InputRegisters
            );
        }

        /// <summary>标记上料完成</summary>
        public void MarkFeedingCompleted()
        {
            if (!IsCommunicating)
                throw new InvalidOperationException("通讯中断，无法标记上料完成");

            // 拉高完成标记
            _modbusSlave.DataStore.InputRegisters[(ushort)RegisterAddresses.FeedingCompletedFlag] = 1;
            Console.WriteLine("已向AA设备发送上料完成信号");

            // 等待AA请求复位
            WaitForAaRequestReset();
        }
        #endregion

        #region 辅助方法
        /// <summary>扩容寄存器+设置初始值</summary>
        private void InitializeRegisters()
        {
            // 1. 输入寄存器扩容+初始化（显式转换类型）
            ModbusDataCollection<ushort> inputRegs = _modbusSlave.DataStore.InputRegisters;
            while (inputRegs.Count < _config.RegisterTotalCount)
            {
                inputRegs.Add(0);
            }
            // 设置初始值
            inputRegs[(ushort)RegisterAddresses.FeederHeartbeat] = 0;
            inputRegs[(ushort)RegisterAddresses.AaRequestReceivedFlag] = 0;
            inputRegs[(ushort)RegisterAddresses.FeedingCompletedFlag] = 0;

            // 2. 保持寄存器扩容（统一用ModbusDataCollection<ushort>）
            ModbusDataCollection<ushort> holdingRegs = _modbusSlave.DataStore.HoldingRegisters;
            while (holdingRegs.Count < _config.RegisterTotalCount)
            {
                holdingRegs.Add(0);
            }
        }

        /// <summary>心跳监测（双向校验）</summary>
        private async Task HeartbeatMonitorAsync()
        {
            while (!_heartbeatCts.Token.IsCancellationRequested)
            {
                if (IsCommunicating)
                {
                    try
                    {
                        // 1. 上料设备心跳（1秒递增）
                        _feederHeartbeatValue = _feederHeartbeatValue >= ushort.MaxValue
                            ? (ushort)0
                            : (ushort)(_feederHeartbeatValue + 1);
                        _modbusSlave.DataStore.InputRegisters[(ushort)RegisterAddresses.FeederHeartbeat] = _feederHeartbeatValue;

                        // 2. 校验AA设备心跳
                        var aaHeartbeat = _modbusSlave.DataStore.HoldingRegisters[(ushort)RegisterAddresses.AaHeartbeat];
                        if (aaHeartbeat != 0)
                            _lastAaHeartbeatTime = DateTime.Now;
                        else if ((DateTime.Now - _lastAaHeartbeatTime).TotalMilliseconds > _config.HeartbeatTimeoutMs)
                        {
                            IsCommunicating = false;
                            CommunicationStatusChanged?.Invoke(false);
                            Console.WriteLine("AA设备心跳超时，通讯异常");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"心跳监测异常：{ex.Message}");
                    }
                }
                await Task.Delay(1000, _heartbeatCts.Token);
            }
        }

        /// <summary>处理AA主站请求</summary>
        private void OnAaRequestReceived(object sender, ModbusSlaveRequestEventArgs e)
        {
            if (!IsCommunicating) return;

            // 读取AA设备保持寄存器状态
            var aaReq = _modbusSlave.DataStore.HoldingRegisters[(ushort)RegisterAddresses.AaFeedingRequest];
            var aaBusy = _modbusSlave.DataStore.HoldingRegisters[(ushort)RegisterAddresses.AaBusySignal];
            var aaTray = _modbusSlave.DataStore.HoldingRegisters[(ushort)RegisterAddresses.AaTrayStatus];

            // 更新AA状态
            CurrentAaStatus = new AaDeviceStatus()
            {
                HasFeedingRequest = aaReq == 1,
                IsBusy = aaBusy == 1,
                TrayIsReady = aaTray == 1
            };

            // 首次收到请求时触发事件
            if (aaReq == 1 && _modbusSlave.DataStore.InputRegisters[(ushort)RegisterAddresses.AaRequestReceivedFlag] == 0)
            {
                _modbusSlave.DataStore.InputRegisters[(ushort)RegisterAddresses.AaRequestReceivedFlag] = 1;
                AaFeedingRequestTriggered?.Invoke();
                Console.WriteLine("收到AA上料请求，已标记接收状态");
            }
        }

        /// <summary>等待AA请求复位</summary>
        private void WaitForAaRequestReset()
        {
            var timeout = DateTime.Now.AddSeconds(30);
            while (DateTime.Now < timeout &&
                   _modbusSlave.DataStore.HoldingRegisters[(ushort)RegisterAddresses.AaFeedingRequest] == 1)
            {
                Thread.Sleep(100);
            }

            // 复位标记
            _modbusSlave.DataStore.InputRegisters[(ushort)RegisterAddresses.FeedingCompletedFlag] = 0;
            _modbusSlave.DataStore.InputRegisters[(ushort)RegisterAddresses.AaRequestReceivedFlag] = 0;
            Console.WriteLine("AA请求已复位，清除完成标记");
        }

        /// <summary>字符串转ASCII写入寄存器</summary>
        private void WriteAsciiToRegisters(string value, ushort startAddr, ushort endAddr, ModbusDataCollection<ushort> targetRegs)
        {
            var maxCharLen = (endAddr - startAddr + 1) * 2;
            var asciiBytes = string.IsNullOrEmpty(value) ? Array.Empty<byte>() : Encoding.ASCII.GetBytes(value);

            // 截断超长字符
            if (asciiBytes.Length > maxCharLen)
            {
                Array.Resize(ref asciiBytes, maxCharLen);
                Console.WriteLine($"字符串超长，已截断为{maxCharLen}个ASCII字符");
            }

            // 写入寄存器（1寄存器=2字节，高位在前）
            for (var i = 0; i < asciiBytes.Length; i += 2)
            {
                var regAddr = startAddr + (ushort)(i / 2);
                if (regAddr > endAddr) break;

                var highByte = i < asciiBytes.Length ? asciiBytes[i] : (byte)0;
                var lowByte = (i + 1) < asciiBytes.Length ? asciiBytes[i + 1] : (byte)0;
                targetRegs[regAddr] = (ushort)((highByte << 8) | lowByte);
            }
            Console.WriteLine($"已写入寄存器：{startAddr}-{endAddr}，内容：{value}");
        }
        #endregion

        #region 资源释放
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_isDisposed) return;
            if (disposing)
            {
                _heartbeatCts?.Dispose();
                _modbusSlave?.Dispose();
                _tcpListener?.Stop();
            }
            _isDisposed = true;
        }

        ~FeederModbusSlave() => Dispose(false);
        #endregion

        /// <summary>AA设备状态模型</summary>
        public class AaDeviceStatus
        {
            public bool HasFeedingRequest { get; set; }
            public bool IsBusy { get; set; }
            public bool TrayIsReady { get; set; }
            public DateTime LastHeartbeatTime { get; set; }
        }
    }



}