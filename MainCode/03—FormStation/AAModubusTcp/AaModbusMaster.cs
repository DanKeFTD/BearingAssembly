using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Modbus.Device;

namespace AttachMachine
{
    /// <summary>
    /// AA设备Modbus TCP主站
    /// 用于与上料设备Modbus从站进行通讯
    /// 实现心跳发送、状态读写、镜头码/芯片码读取等功能
    /// </summary>
    public class AaModbusMaster : IDisposable
    {
        /// <summary>TCP客户端连接对象</summary>
        private TcpClient _tcpClient;
        /// <summary>NModbus4主站对象</summary>
        private IModbusMaster _modbusMaster;
        /// <summary>Modbus通讯配置</summary>
        private readonly FeederModbusConfig _config;
        /// <summary>心跳任务取消令牌源</summary>
        private CancellationTokenSource _heartbeatCts;
        /// <summary>当前连接状态</summary>
        private bool _isConnected;

        /// <summary>连接状态变化事件</summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="isConnected">当前连接状态</param>
        public event EventHandler<bool> ConnectionStatusChanged;
        /// <summary>通讯错误事件</summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="ex">异常信息</param>
        public event EventHandler<Exception> CommunicationError;

        /// <summary>
        /// 获取当前连接状态
        /// </summary>
        public bool IsConnected => _isConnected;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="config">Modbus通讯配置</param>
        public AaModbusMaster(FeederModbusConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }

        /// <summary>
        /// 异步连接到从站设备
        /// </summary>
        public async Task ConnectAsync()
        {
            if (_isConnected) return;

            try
            {
                _tcpClient = new TcpClient();
                await _tcpClient.ConnectAsync(_config.SlaveIp, _config.TcpPort);
                _modbusMaster = ModbusIpMaster.CreateIp(_tcpClient);
                _isConnected = true;
                ConnectionStatusChanged?.Invoke(this, true);
            }
            catch (Exception ex)
            {
                _isConnected = false;
                ConnectionStatusChanged?.Invoke(this, false);
                throw new Exception($"连接到从站失败: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// 断开与从站设备的连接
        /// </summary>
        public void Disconnect()
        {
            _heartbeatCts?.Cancel();
            _modbusMaster?.Dispose();
            _tcpClient?.Close();
            _isConnected = false;
            ConnectionStatusChanged?.Invoke(this, false);
        }

        /// <summary>
        /// 启动心跳发送任务
        /// 每隔1秒向从站发送心跳信号，用于让从站检测主站存活状态
        /// </summary>
        /// <param name="initialHeartbeat">初始心跳值，默认为1</param>
        public async Task StartHeartbeatAsync(ushort initialHeartbeat = 1)
        {
            if (!_isConnected) throw new InvalidOperationException("未连接从站");

            _heartbeatCts = new CancellationTokenSource();
            ushort heartbeat = initialHeartbeat;

            _ = Task.Run(async () =>
            {
                while (!_heartbeatCts.Token.IsCancellationRequested)
                {
                    try
                    {
                        await WriteHoldingRegisterAsync((ushort)RegisterAddresses.AaHeartbeat, heartbeat);
                        heartbeat = heartbeat == 65535 ? (ushort)1 : (ushort)(heartbeat + 1);
                        await Task.Delay(1000, _heartbeatCts.Token);
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        CommunicationError?.Invoke(this, ex);
                    }
                }
            }, _heartbeatCts.Token);
        }

        /// <summary>
        /// 停止心跳发送任务
        /// </summary>
        public void StopHeartbeat()
        {
            _heartbeatCts?.Cancel();
        }

        /// <summary>
        /// 写入单个保持寄存器
        /// </summary>
        /// <param name="address">寄存器地址</param>
        /// <param name="value">要写入的值</param>
        public async Task WriteHoldingRegisterAsync(ushort address, ushort value)
        {
            if (!_isConnected) throw new InvalidOperationException("未连接从站");
            await _modbusMaster.WriteSingleRegisterAsync(_config.SlaveId, address, value);
        }

        /// <summary>
        /// 写入多个保持寄存器
        /// </summary>
        /// <param name="startAddress">起始寄存器地址</param>
        /// <param name="values">要写入的值数组</param>
        public async Task WriteHoldingRegistersAsync(ushort startAddress, ushort[] values)
        {
            if (!_isConnected) throw new InvalidOperationException("未连接从站");
            await _modbusMaster.WriteMultipleRegistersAsync(_config.SlaveId, startAddress, values);
        }

        /// <summary>
        /// 读取单个保持寄存器
        /// </summary>
        /// <param name="address">寄存器地址</param>
        /// <returns>寄存器值</returns>
        public async Task<ushort> ReadHoldingRegisterAsync(ushort address)
        {
            if (!_isConnected) throw new InvalidOperationException("未连接从站");
            var result = await _modbusMaster.ReadHoldingRegistersAsync(_config.SlaveId, address, 1);
            return result[0];
        }

        /// <summary>
        /// 读取多个保持寄存器
        /// </summary>
        /// <param name="startAddress">起始寄存器地址</param>
        /// <param name="count">要读取的寄存器数量</param>
        /// <returns>寄存器值数组</returns>
        public async Task<ushort[]> ReadHoldingRegistersAsync(ushort startAddress, ushort count)
        {
            if (!_isConnected) throw new InvalidOperationException("未连接从站");
            return await _modbusMaster.ReadHoldingRegistersAsync(_config.SlaveId, startAddress, count);
        }

        /// <summary>
        /// 读取单个输入寄存器
        /// </summary>
        /// <param name="address">寄存器地址</param>
        /// <returns>寄存器值</returns>
        public async Task<ushort> ReadInputRegisterAsync(ushort address)
        {
            if (!_isConnected) throw new InvalidOperationException("未连接从站");
            var result = await _modbusMaster.ReadInputRegistersAsync(_config.SlaveId, address, 1);
            return result[0];
        }

        /// <summary>
        /// 读取多个输入寄存器
        /// </summary>
        /// <param name="startAddress">起始寄存器地址</param>
        /// <param name="count">要读取的寄存器数量</param>
        /// <returns>寄存器值数组</returns>
        public async Task<ushort[]> ReadInputRegistersAsync(ushort startAddress, ushort count)
        {
            if (!_isConnected) throw new InvalidOperationException("未连接从站");
            return await _modbusMaster.ReadInputRegistersAsync(_config.SlaveId, startAddress, count);
        }

        /// <summary>
        /// 设置上料请求信号
        /// 向从站发送上料请求，通知上料设备准备上料
        /// </summary>
        /// <param name="request">true-请求上料，false-取消请求</param>
        public async Task SetFeedingRequest(bool request)
        {
            await WriteHoldingRegisterAsync((ushort)RegisterAddresses.AaFeedingRequest, request ? (ushort)1 : (ushort)0);
        }

        /// <summary>
        /// 设置AA设备忙碌信号
        /// 通知从站AA设备当前是否处于忙碌状态
        /// </summary>
        /// <param name="busy">true-忙碌，false-空闲</param>
        public async Task SetBusySignal(bool busy)
        {
            await WriteHoldingRegisterAsync((ushort)RegisterAddresses.AaBusySignal, busy ? (ushort)1 : (ushort)0);
        }

        /// <summary>
        /// 设置托盘状态
        /// 通知从站托盘是否就绪
        /// </summary>
        /// <param name="ready">true-就绪，false-未就绪</param>
        public async Task SetTrayStatus(bool ready)
        {
            await WriteHoldingRegisterAsync((ushort)RegisterAddresses.AaTrayStatus, ready ? (ushort)1 : (ushort)0);
        }

        /// <summary>
        /// 获取请求接收标记
        /// 查询从站是否已接收上料请求
        /// </summary>
        /// <returns>true-已接收，false-未接收</returns>
        public async Task<bool> GetRequestReceivedFlag()
        {
            var flag = await ReadInputRegisterAsync((ushort)RegisterAddresses.AaRequestReceivedFlag);
            return flag == 1;
        }

        /// <summary>
        /// 获取上料完成标记
        /// 查询从站是否已完成上料操作
        /// </summary>
        /// <returns>true-已完成，false-未完成</returns>
        public async Task<bool> GetFeedingCompletedFlag()
        {
            var flag = await ReadInputRegisterAsync((ushort)RegisterAddresses.FeedingCompletedFlag);
            return flag == 1;
        }

        /// <summary>
        /// 清除上料完成标记
        /// 清除从站的完成标记，以便下次上料流程
        /// </summary>
        public async Task ClearFeedingCompletedFlag()
        {
            await WriteHoldingRegisterAsync((ushort)RegisterAddresses.FeedingCompletedFlag, 0);
        }

        /// <summary>
        /// 获取镜头码
        /// 从从站读取镜头码信息
        /// </summary>
        /// <returns>镜头码字符串</returns>
        public async Task<string> GetLensCode()
        {
            return await ReadStringFromInputRegistersAsync(
                (ushort)RegisterAddresses.LensCodeStart,
                (ushort)(RegisterAddresses.LensCodeEnd - RegisterAddresses.LensCodeStart + 1));
        }

        /// <summary>
        /// 获取芯片码
        /// 从从站读取芯片码信息
        /// </summary>
        /// <returns>芯片码字符串</returns>
        public async Task<string> GetChipCode()
        {
            return await ReadStringFromInputRegistersAsync(
                (ushort)RegisterAddresses.ChipCodeStart,
                (ushort)(RegisterAddresses.ChipCodeEnd - RegisterAddresses.ChipCodeStart + 1));
        }

        /// <summary>
        /// 从输入寄存器读取ASCII字符串
        /// 将连续的寄存器数据转换为ASCII字符串
        /// </summary>
        /// <param name="startAddress">起始地址</param>
        /// <param name="registerCount">寄存器数量</param>
        /// <returns>解析后的字符串</returns>
        private async Task<string> ReadStringFromInputRegistersAsync(ushort startAddress, ushort registerCount)
        {
            var registers = await ReadInputRegistersAsync(startAddress, registerCount);
            var bytes = new List<byte>();

            foreach (var reg in registers)
            {
                bytes.Add((byte)(reg >> 8));
                bytes.Add((byte)(reg & 0xFF));
            }

            var trimmed = bytes.TakeWhile(b => b != 0).ToArray();
            return Encoding.ASCII.GetString(trimmed).TrimEnd('\0');
        }

        /// <summary>
        /// 获取AA设备完整状态
        /// 一次性读取心跳、请求、忙碌、托盘状态
        /// </summary>
        /// <returns>AA设备状态元组</returns>
        public async Task<(ushort heartbeat, bool hasRequest, bool isBusy, bool trayReady)> GetAaStatusAsync()
        {
            var regs = await ReadHoldingRegistersAsync((ushort)RegisterAddresses.AaHeartbeat, 4);
            return (
                heartbeat: regs[0],
                hasRequest: regs[1] == 1,
                isBusy: regs[2] == 1,
                trayReady: regs[3] == 1
            );
        }

        /// <summary>
        /// 释放资源
        /// 断开连接并释放心跳任务
        /// </summary>
        public void Dispose()
        {
            Disconnect();
            _heartbeatCts?.Dispose();
        }
    }
}