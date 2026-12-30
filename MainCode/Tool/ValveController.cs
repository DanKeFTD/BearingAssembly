using System;
using System.Diagnostics;
using System.IO.Ports;
using System.Threading;

namespace Tool
{
    /// <summary>
    /// Maxair 电气比例阀 Modbus RTU 控制器（匹配图片参数）
    /// </summary>
    public class ValveController : IDisposable
    {
        private SerialPort _serialPort;
        private bool _disposed = false;

        private const int BaudRate = 115200;  // 24 * 4800
        private const int DataBits = 8;
        private const StopBits StopBits = System.IO.Ports.StopBits.One;
        private const Parity Parity = System.IO.Ports.Parity.None;
        private const int CommTimeout = 1000;
        private const int FrameDelay = 50;

        public bool IsConnnected = false;

        /// <summary>
        /// 初始化控制器
        /// </summary>
        /// <param name="comPort">串口号（如 "COM3"）</param>
        public ValveController(string comPort)
        {
            _serialPort = new SerialPort
            {
                PortName = comPort,
                BaudRate = BaudRate,
                DataBits = DataBits,
                StopBits = StopBits,
                Parity = Parity,
                ReadTimeout = CommTimeout,
                WriteTimeout = CommTimeout,
                DtrEnable = true,
                RtsEnable = true
            };
        }

        /// <summary>
        /// 连接到 RS485 总线
        /// </summary>
        public bool Connect()
        {
            try
            {
                if (_serialPort.IsOpen) return true;

                _serialPort.Open();
                _serialPort.DiscardInBuffer();
                _serialPort.DiscardOutBuffer();
                Debug.WriteLine($"成功连接到串口 {_serialPort.PortName}（波特率 {BaudRate}）");
                IsConnnected = true;
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"连接失败：{ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 断开连接
        /// </summary>
        public void Disconnect()
        {
            if (_serialPort.IsOpen)
            {
                _serialPort.Close();
                Debug.WriteLine($"已断开串口 {_serialPort.PortName}");
            }
        }

       




        /// <summary>
        /// 设置阀门压力（单位：kPa）
        /// </summary>
        /// <param name="stationNo">设备地址（1 - 247）</param>
        /// <param name="pressureKpa">目标压力（kPa）</param>
        public bool SetPressure(byte stationNo, ushort pressureKpa)
        {
            if (!_serialPort.IsOpen)
            {
                Debug.WriteLine("错误：未连接到 RS485 总线");
                return false;
            }

            if (stationNo < 1 || stationNo > 247)
            {
                Debug.WriteLine($"错误：设备地址 {stationNo} 无效（范围 1 - 247）");
                return false;
            }

            try
            {
                // 构建写单个寄存器指令（功能码 0x06） 大端模式
                // 帧格式：[站号][功能码][寄存器地址高][寄存器地址低][数据高][数据低][CRC 低][CRC 高]
                byte[] cmd = new byte[8];
                cmd[0] = stationNo;
                cmd[1] = 0x06;  // 写单个寄存器功能码
                cmd[2] = 0x00;  // 寄存器地址高字节
                cmd[3] = 0x00;  // 寄存器地址低字节
                cmd[4] = (byte)(pressureKpa >> 8);  // 数据高字节
                cmd[5] = (byte)(pressureKpa & 0xFF); // 数据低字节

                // 计算 CRC16 校验
                ushort crc = CalculateCrc16(cmd, 0, 6);
                cmd[6] = (byte)(crc & 0xFF);
                cmd[7] = (byte)(crc >> 8);

                // 发送指令
                _serialPort.Write(cmd, 0, cmd.Length);
                Thread.Sleep(FrameDelay);

                // 读取响应（与指令帧格式相同，共 8 字节）
                byte[] response = new byte[8];
                int readLen = _serialPort.Read(response, 0, response.Length);

                // 校验响应
                if (readLen != 8)
                {
                    Debug.WriteLine($"设置失败：响应长度错误（实际 {readLen} 字节，预期 8 字节）");
                    return false;
                }
                if (response[0] != stationNo || response[1] != 0x06)
                {
                    Debug.WriteLine($"设置失败：响应头错误（站号/功能码不匹配）");
                    return false;
                }
                if (CalculateCrc16(response, 0, 6) != (ushort)((response[7] << 8) | response[6]))
                {
                    Debug.WriteLine($"设置失败：CRC 校验错误");
                    return false;
                }

                // 验证数据一致
                ushort respPressure = (ushort)((response[4] << 8) | response[5]);
                if (respPressure != pressureKpa)
                {
                    Debug.WriteLine($"设置失败：数据不匹配（发送 {pressureKpa}，接收 {respPressure}）");
                    return false;
                }

                Debug.WriteLine($"✅ 设备 {stationNo}：成功设置压力为 {pressureKpa} kPa");
                return true;
            }
            catch (TimeoutException)
            {
                Debug.WriteLine($"设置失败：设备 {stationNo} 无响应（超时 {CommTimeout} ms）");
                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"设置失败：{ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 读取阀门当前压力（单位：kPa）
        /// </summary>
        /// <param name="stationNo">设备地址（1 - 247）</param>
        /// <returns>当前压力（kPa），失败返回 null</returns>
        public ushort? ReadPressure(byte stationNo)
        {
            if (!_serialPort.IsOpen)
            {
                Debug.WriteLine("错误：未连接到 RS485 总线");
                return null;
            }

            if (stationNo < 1 || stationNo > 247)
            {
                Debug.WriteLine($"错误：设备地址 {stationNo} 无效（范围 1 - 247）");
                return null;
            }

            try
            {
                // 构建读保持寄存器指令（功能码 0x03）
                // 帧格式：[站号][功能码][起始地址高][起始地址低][数量高][数量低][CRC 低][CRC 高]
                byte[] cmd = new byte[8];
                cmd[0] = stationNo;
                cmd[1] = 0x03;  // 读保持寄存器功能码
                cmd[2] = 0x00;  // 起始地址高字节
                cmd[3] = 0x00;  // 起始地址低字节
                cmd[4] = 0x00;  // 读取数量高字节
                cmd[5] = 0x01;  // 读取数量低字节（读 1 个寄存器）

                // 计算 CRC16 校验
                ushort crc = CalculateCrc16(cmd, 0, 6);
                cmd[6] = (byte)(crc & 0xFF);
                cmd[7] = (byte)(crc >> 8);

                // 发送指令
                _serialPort.Write(cmd, 0, cmd.Length);
                Thread.Sleep(FrameDelay);

                // 读取响应（格式：[站号][功能码][字节数][数据高][数据低][CRC 低][CRC 高]，共 7 字节）
                byte[] response = new byte[7];
                int readLen = _serialPort.Read(response, 0, response.Length);

                // 校验响应
                if (readLen != 7)
                {
                    Console.WriteLine($"读取失败：响应长度错误（实际 {readLen} 字节，预期 7 字节）");
                    return null;
                }
                if (response[0] != stationNo || response[1] != 0x03 || response[2] != 0x02)
                {
                    Console.WriteLine($"读取失败：响应头错误（站号/功能码/字节数不匹配）");
                    return null;
                }
                if (CalculateCrc16(response, 0, 5) != (ushort)((response[6] << 8) | response[5]))
                {
                    Console.WriteLine($"读取失败：CRC 校验错误");
                    return null;
                }

                // 解析压力值
                ushort pressureKpa = (ushort)((response[3] << 8) | response[4]);
                Console.WriteLine($"✅ 设备 {stationNo}：当前压力为 {pressureKpa} kPa");
                return pressureKpa;
            }
            catch (TimeoutException)
            {
                Console.WriteLine($"读取失败：设备 {stationNo} 无响应（超时 {CommTimeout} ms）");
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"读取失败：{ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 计算 Modbus CRC16 校验
        /// </summary>
        private ushort CalculateCrc16(byte[] data, int startIndex, int length)
        {
            ushort crc = 0xFFFF;
            for (int i = startIndex; i < startIndex + length; i++)
            {
                crc ^= data[i];
                for (int j = 0; j < 8; j++)
                {
                    if ((crc & 0x0001) != 0)
                    {
                        crc >>= 1;
                        crc ^= 0xA001;
                    }
                    else
                    {
                        crc >>= 1;
                    }
                }
            }
            return crc;
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    Disconnect();
                    _serialPort?.Dispose();
                }
                _disposed = true;
            }
        }

        ~ValveController()
        {
            Dispose(false);
        }
    }

    //class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        // 示例：控制地址为 5 的阀门
    //        using (var controller = new ValveController("COM3"))
    //        {
    //            if (controller.Connect())
    //            {
    //                Console.WriteLine("\n===== 开始测试 =====");

    //                // 设置压力为 250 kPa（匹配图片示例）
    //                controller.SetPressure(5, 250);

    //                // 读取当前压力
    //                ushort? pressure = controller.ReadPressure(5);
    //                if (pressure.HasValue)
    //                {
    //                    Console.WriteLine($"当前压力：{pressure.Value} kPa");
    //                }

    //                Console.WriteLine("\n===== 测试结束 =====");
    //            }
    //        }

    //        Console.WriteLine("按任意键退出...");
    //        Console.ReadKey();
    //    }
    //}
}