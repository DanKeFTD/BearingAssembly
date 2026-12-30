using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    /// <summary>寄存器地址（与通讯表完全对齐）</summary>
    public enum RegisterAddresses
    {
        #region 输入寄存器（InputRegisters：上料设备→AA设备）
        FeederHeartbeat = 0,          // 上料设备心跳
        AaRequestReceivedFlag = 1,    // AA请求接收标记
        FeedingCompletedFlag = 2,     // 上料完成标记
        LensCodeStart = 10,           // 镜头码起始（10-39）
        LensCodeEnd = 39,
        ChipCodeStart = 50,           // 芯片码起始（50-79）
        ChipCodeEnd = 79,
        #endregion

        #region 保持寄存器（HoldingRegisters：AA设备→上料设备）
        AaHeartbeat = 0,              // AA设备心跳
        AaFeedingRequest = 1,         // AA上料请求
        AaBusySignal = 2,             // AA Busy信号
        AaTrayStatus = 3              // AA托盘状态
        #endregion
    }
    /// <summary>上料设备Modbus从站通讯配置</summary>
    public class FeederModbusConfig
    {
        /// <summary>从站IP地址（与AA设备主站同网段）</summary>
        public string SlaveIp { get; set; } = "192.168.10.3";

        /// <summary>Modbus TCP端口（默认886，与AA设备主站一致）</summary>
        public int TcpPort { get; set; } = 886;

        /// <summary>从站地址（通讯表定义为1）</summary>
        public byte SlaveId { get; set; } = 1;

        /// <summary>心跳超时时间（单位：毫秒）</summary>
        public int HeartbeatTimeoutMs { get; set; } = 5000;

        /// <summary>寄存器总长度（覆盖所有使用地址）</summary>
        public ushort RegisterTotalCount { get; set; } = 100;
        
    }





}
