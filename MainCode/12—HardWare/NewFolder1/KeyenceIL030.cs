using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Net.Sockets;
using System.Text;

namespace AttachMachine.HardWare
{
    /// <summary>
    /// 基恩士 IL 系列位移测量系统（IL-030 探头 + IL-1000 主放大器 / IL-1050 扩展放大器 + DL-EN1 以太网模块）
    ///
    /// 协议依据：《03.IL-TCPIP通讯连接SOP.pdf》+ DL-EN1 使用说明书
    ///   ・通讯方式：TCP Socket，无协议 ASCII 命令（非 Modbus TCP）。
    ///     上位机作客户端连接 DL-EN1（服务端），端口出厂初始值 64000（SOP 第 5 页 / DL-EN1 手册性能规格）。
    ///   ・结束符：发送 CR+LF，应答 CR+LF（SOP 第 5 页 Tera Term 终端设置：发送/接收都为 CR+LF）。
    ///   ・应答会把指令头原样回显，数值用逗号分隔：
    ///       M0            → "M0,+000016937,+000011234,..."   全部放大器当前值（按 ID 顺序，位置对应）
    ///       FR,01,037     → "FR,01,037,+000000002"           当前值的小数位数（本例 2 位）
    ///       SR,01,037     → "SR,01,037,+000016937"           指定 ID 的当前值
    ///       SW,01,001,+000000000 / SW,01,001,+000000001     清零（两条必须分开发送）
    ///       SW,01,067,+000002000                           写 SHIFT（+2.000）
    ///       SW,01,065,+000002000 / SW,01,066,+000002000    写 HI / LO
    ///   ・数值格式：符号 + 9 位数字，**不带小数点**。真实值 = 数值 / 10^小数位。
    ///      例：M0 得到 +000016937，FR 得到 2 → 实际 169.37
    ///   ・特殊值：传感器错误 +10000000 / 超范围 +99999999 / 欠范围 -99999999 / 无有效值 -09999998
    ///      （SOP 第 10 页、IL 手册指令说明），这些不作为测量值返回。
    ///   ・ID 编号：01、02 … 14、15（DL-EN1 最多带 15 台放大器，SOP 参考资料 5）。
    ///      指令里的 ID 必须是两位，如 01；数据编号必须三位，如 037。
    ///   ・SHIFT / HI / LO 固定按 3 位小数（0.001mm）读写（SOP 第 12、13 页示例 +000002000 = +2.000），
    ///      与当前值的小数位（由放大器显示设定决定，靠 FR 查询）无关。
    ///
    /// 使用示例（三个工位各绑定一个 ID）：
    ///   KeyenceIL030 a3 = new KeyenceIL030("192.168.0.15", 64000, 1);   // ID 01
    ///   KeyenceIL030 a6 = new KeyenceIL030("192.168.0.15", 64000, 2);   // ID 02
    ///   if (a3.Connect() && a6.Connect())
    ///   {
    ///       double h;
    ///       if (a3.Read(out h)) { /* A3 工位高度值 mm */ }
    ///       a3.Zero();      // 只清 ID 01
    ///   }
    ///   a3.Close(); a6.Close();
    ///
    /// 说明：同一 IP:端口 的多个对象共用一条 TCP 连接（DL-EN1 只有一个无协议套接字端口），
    ///       所有指令在该连接的锁内串行收发，多个工位同时触发也不会串包。
    ///
    /// 注意：读指令阻塞（默认接收超时 1s），请放在采集线程 / 定时器里调用，不要直接放界面线程。
    /// </summary>
    public class KeyenceIL030
    {
        #region ================= 常量（SOP 指令表） =================

        /// <summary>数据编号：当前值（GT/GT2/IL/IG/IB/SK 均为 037）</summary>
        public const int DataNoMeasuredValue = 37;

        /// <summary>数据编号：零点写入（清零用，写 0 再写 1）</summary>
        public const int DataNoZeroClear = 1;

        /// <summary>数据编号：HI 上限值</summary>
        public const int DataNoHighLimit = 65;

        /// <summary>数据编号：LO 下限值</summary>
        public const int DataNoLowLimit = 66;

        /// <summary>数据编号：SHIFT 值</summary>
        public const int DataNoShift = 67;

        /// <summary>传感器放大器 ID 最小值</summary>
        public const int SensorIdMin = 1;

        /// <summary>传感器放大器 ID 最大值（DL-EN1 最多接 15 台，SOP 参考资料 5）</summary>
        public const int SensorIdMax = 15;

        /// <summary>SHIFT / HI / LO 固定 3 位小数（SOP 第 12、13 页：+000002000 = +2.000）</summary>
        public const int SettingDecimalPlaces = 3;

        #endregion

        #region ================= 通讯参数 =================

        [Description("DL-EN1 通讯模块的IP地址（SOP 示例 192.168.0.15）")]
        public string m_IpAddress = "";

        [Description("DL-EN1 的 TCP 端口号，出厂初始值 64000")]
        public int m_Port = 64000;

        [Description("建立连接的超时时间(ms)")]
        public int m_ConnectTimeOut = 1000;

        [Description("发送超时时间(ms)")]
        public int m_SendTimeOut = 1000;

        [Description("接收超时时间(ms)")]
        public int m_ReceiveTimeOut = 1000;

        [Description("该工位绑定的传感器放大器 ID：01~15（指令里写成两位，如 01）")]
        public int m_SensorId = 1;

        [Description("允许的最大绝对值(mm)。超范围/无有效值等异常数据会被过滤，超过该值也当异常处理")]
        public double m_MaxAbsValue = 2000.0;

        /// <summary>是否已连接（同 IP:端口 的其它对象共享该状态）</summary>
        public bool m_Connected
        {
            get { return m_Conn != null && m_Conn.Connected; }
        }

        /// <summary>最近一次通讯的原始应答（调试用）</summary>
        public string m_LastResponse = "";

        /// <summary>最近一次错误信息</summary>
        public string m_LastError = "";

        #endregion

        #region ================= 连接池 =================

        /// <summary>
        /// 同 IP:端口 共享的一条连接。
        /// DL-EN1 只有一个无协议套接字端口，多个测头对象（不同工位）必须复用同一条连接，
        /// 所有指令都在该连接的锁内串行执行，因此两个工位同时触发读指令也不会抢占或串包。
        /// </summary>
        private sealed class SharedConnection
        {
            public string Key;
            public TcpClient Client;
            public NetworkStream Stream;
            public bool Connected;
            public int RefCount;
            /// <summary>各 ID 的小数位缓存（FR 指令查询结果），建链/刷新时清空</summary>
            public readonly Dictionary<int, int> DecimalPlaces = new Dictionary<int, int>();
            public readonly object Lock = new object();
        }

        private static readonly Dictionary<string, SharedConnection> s_Connections = new Dictionary<string, SharedConnection>();
        private static readonly object s_PoolLock = new object();

        private SharedConnection m_Conn = null;

        public KeyenceIL030()
        {
        }

        public KeyenceIL030(string ipAddress, int port = 64000, int sensorId = 1)
        {
            m_IpAddress = ipAddress;
            m_Port = port;
            m_SensorId = sensorId;
        }

        /// <summary>
        /// 连接 DL-EN1（服务端）。同 IP:端口 的多个实例共享同一条连接，重复调用不会重复建链。
        /// </summary>
        public bool Connect()
        {
            if (string.IsNullOrEmpty(m_IpAddress))
            {
                m_LastError = "未设置IP地址";
                return false;
            }
            if (m_Port <= 0 || m_Port > 65535)
            {
                m_LastError = "端口号不合法：" + m_Port;
                return false;
            }

            string key = m_IpAddress + ":" + m_Port;

            //本对象已持有同一设备的连接，直接复用（断开时自动重连）
            if (m_Conn != null && m_Conn.Key == key)
            {
                lock (m_Conn.Lock)
                {
                    return EnsureConnected(m_Conn);
                }
            }

            lock (s_PoolLock)
            {
                SharedConnection conn;
                if (!s_Connections.TryGetValue(key, out conn))
                {
                    conn = new SharedConnection();
                    conn.Key = key;
                    s_Connections[key] = conn;
                }

                lock (conn.Lock)
                {
                    if (!EnsureConnected(conn))
                    {
                        //连接失败且没有其它对象在引用，回收占位
                        if (conn.RefCount <= 0)
                        {
                            s_Connections.Remove(key);
                        }
                        return false;
                    }
                    conn.RefCount++;
                    m_Conn = conn;
                    return true;
                }
            }
        }

        /// <summary>
        /// 断开连接（可重复调用）。共享该连接的对象都调用过 Close 后，底层连接才真正关闭。
        /// </summary>
        public void Close()
        {
            SharedConnection conn = m_Conn;
            if (conn == null)
            {
                return;
            }
            m_Conn = null;

            lock (s_PoolLock)
            {
                conn.RefCount--;
                if (conn.RefCount <= 0)
                {
                    lock (conn.Lock)
                    {
                        CloseConnection(conn);
                    }
                    SharedConnection removed;
                    if (s_Connections.TryGetValue(conn.Key, out removed) && removed == conn)
                    {
                        s_Connections.Remove(conn.Key);
                    }
                }
            }
        }

        /// <summary>确保共享连接可用，不可用则重新建链（调用方需持有 conn.Lock）</summary>
        private bool EnsureConnected(SharedConnection conn)
        {
            if (conn.Connected && conn.Stream != null)
            {
                return true;
            }

            CloseConnection(conn);
            try
            {
                TcpClient client = new TcpClient();
                client.NoDelay = true;

                //带超时的连接
                IAsyncResult result = client.BeginConnect(m_IpAddress, m_Port, null, null);
                if (!result.AsyncWaitHandle.WaitOne(m_ConnectTimeOut))
                {
                    client.Close();
                    m_LastError = "连接超时：" + m_IpAddress + ":" + m_Port;
                    return false;
                }
                client.EndConnect(result);

                client.SendTimeout = m_SendTimeOut;
                client.ReceiveTimeout = m_ReceiveTimeOut;

                conn.Client = client;
                conn.Stream = client.GetStream();
                conn.Connected = true;
                conn.DecimalPlaces.Clear();         //换了链路，小数位重新问一次
                m_LastError = "";
                return true;
            }
            catch (Exception ex)
            {
                CloseConnection(conn);
                m_LastError = "连接失败：" + ex.Message;
                return false;
            }
        }

        /// <summary>关闭底层连接（调用方需持有 conn.Lock）</summary>
        private static void CloseConnection(SharedConnection conn)
        {
            conn.Connected = false;
            try
            {
                if (conn.Stream != null)
                {
                    conn.Stream.Close();
                }
            }
            catch { }
            try
            {
                if (conn.Client != null)
                {
                    conn.Client.Close();
                }
            }
            catch { }
            conn.Stream = null;
            conn.Client = null;
            conn.DecimalPlaces.Clear();
        }

        #endregion

        #region ================= 读取测量值 =================

        /// <summary>
        /// 读取本对象绑定 ID(m_SensorId) 的测量值（SR,ID,037）
        /// </summary>
        /// <param name="value">测量值，单位 mm（小数位按放大器显示设定自动换算）</param>
        public bool Read(out double value)
        {
            return ReadSensor(m_SensorId, out value);
        }

        /// <summary>
        /// 读取指定 ID 的测量值：SR,01,037 → SR,01,037,+000016937
        /// </summary>
        /// <param name="nSensorId">传感器放大器 ID：01~15</param>
        /// <param name="value">测量值，单位 mm</param>
        public bool ReadSensor(int nSensorId, out double value)
        {
            value = 0;
            if (!CheckSensorId(nSensorId))
            {
                return false;
            }

            string strResponse = SendAndReceive("SR," + FormatId(nSensorId) + "," + FormatDataNo(DataNoMeasuredValue));
            if (string.IsNullOrEmpty(strResponse))
            {
                return false;
            }

            int nDecimalPlaces;
            if (!GetDecimalPlaces(nSensorId, out nDecimalPlaces))
            {
                return false;
            }

            //应答形如 "SR,01,037,+000016937"，取值列（最后一个字段）
            string[] parts = strResponse.Split(',');
            if (parts.Length < 4 || !IsCommandEcho(parts[0], "SR")
                || parts[1].Trim() != FormatId(nSensorId))
            {
                m_LastError = "应答格式错误：" + strResponse;
                return false;
            }

            string strErr;
            if (!TryDecodeValue(parts[parts.Length - 1], nDecimalPlaces, out value, out strErr))
            {
                m_LastError = "ID " + FormatId(nSensorId) + " " + strErr + "（原始应答：" + strResponse + "）";
                return false;
            }
            return true;
        }

        /// <summary>
        /// 一次性读取全部 ID 的测量值（M0，保证同一时刻采样）。
        /// 应答 M0,+000016937,+000011234,... 是“位置对应”：第 1 个值 = ID 01，第 2 个 = ID 02，依此类推。
        /// </summary>
        /// <param name="values">按 ID 01、02 … 顺序排列的测量值，单位 mm；个数以设备返回为准</param>
        public bool ReadAll(out double[] values)
        {
            values = null;
            string strResponse = SendAndReceive("M0");
            if (string.IsNullOrEmpty(strResponse))
            {
                return false;
            }

            string[] parts = strResponse.Split(',');
            if (parts.Length < 2 || !IsCommandEcho(parts[0], "M0"))
            {
                m_LastError = "应答格式错误：" + strResponse;
                return false;
            }

            int nCount = parts.Length - 1;
            double[] result = new double[nCount];
            for (int i = 0; i < nCount; i++)
            {
                int nSensorId = i + 1;
                int nDecimalPlaces;
                if (!GetDecimalPlaces(nSensorId, out nDecimalPlaces))
                {
                    return false;
                }

                string strErr;
                if (!TryDecodeValue(parts[i + 1], nDecimalPlaces, out result[i], out strErr))
                {
                    m_LastError = "ID " + FormatId(nSensorId) + " " + strErr + "（原始应答：" + strResponse + "）";
                    return false;
                }
            }

            values = result;
            return true;
        }

        /// <summary>一次性读取全部 ID（三工位版本，值不足三个返回 false）</summary>
        public bool ReadAll(out double ch0, out double ch1, out double ch2)
        {
            ch0 = 0;
            ch1 = 0;
            ch2 = 0;
            double[] values;
            if (!ReadAll(out values) || values.Length < 3)
            {
                return false;
            }
            ch0 = values[0];
            ch1 = values[1];
            ch2 = values[2];
            return true;
        }

        /// <summary>一次性读取全部 ID（两工位版本，值不足两个返回 false）</summary>
        public bool ReadAll(out double ch0, out double ch1)
        {
            ch0 = 0;
            ch1 = 0;
            double[] values;
            if (!ReadAll(out values) || values.Length < 2)
            {
                return false;
            }
            ch0 = values[0];
            ch1 = values[1];
            return true;
        }

        #endregion

        #region ================= 小数位（FR） =================

        /// <summary>
        /// 读取指定 ID 当前值的小数位数（FR,01,037 → FR,01,037,+000000002 → 2）。
        /// 结果按连接缓存，避免每次读值都多发一条指令；清缓存用 RefreshDecimalPlaces()。
        /// </summary>
        public bool GetDecimalPlaces(int nSensorId, out int nDecimalPlaces)
        {
            nDecimalPlaces = 0;
            SharedConnection conn = m_Conn;
            if (conn == null)
            {
                m_LastError = "设备未连接";
                return false;
            }
            if (!CheckSensorId(nSensorId))
            {
                return false;
            }

            lock (conn.Lock)
            {
                int nCached;
                if (conn.DecimalPlaces.TryGetValue(nSensorId, out nCached))
                {
                    nDecimalPlaces = nCached;
                    return true;
                }
            }

            string strResponse = SendAndReceive("FR," + FormatId(nSensorId) + "," + FormatDataNo(DataNoMeasuredValue));
            if (string.IsNullOrEmpty(strResponse))
            {
                return false;
            }

            string[] parts = strResponse.Split(',');
            if (parts.Length < 4 || !IsCommandEcho(parts[0], "FR"))
            {
                m_LastError = "小数位应答格式错误：" + strResponse;
                return false;
            }

            string strData = parts[parts.Length - 1].Trim().TrimStart('+', '-');
            int nValue;
            if (!int.TryParse(strData, NumberStyles.None, CultureInfo.InvariantCulture, out nValue)
                || nValue < 0 || nValue > 6)
            {
                m_LastError = "小数位数据不合法：" + strResponse;
                return false;
            }

            lock (conn.Lock)
            {
                conn.DecimalPlaces[nSensorId] = nValue;
            }
            nDecimalPlaces = nValue;
            return true;
        }

        /// <summary>清空小数位缓存，下次读值时重新用 FR 查询（放大器显示设定改过之后调用）</summary>
        public void RefreshDecimalPlaces()
        {
            SharedConnection conn = m_Conn;
            if (conn == null)
            {
                return;
            }
            lock (conn.Lock)
            {
                conn.DecimalPlaces.Clear();
            }
        }

        #endregion

        #region ================= 清零 / 写设定值 =================

        /// <summary>本对象绑定 ID(m_SensorId) 清零（零点重置）</summary>
        public bool Zero()
        {
            return Zero(m_SensorId);
        }

        /// <summary>
        /// 指定 ID 清零。按 SOP 第 11 页，必须分两条发送：
        ///   SW,01,001,+000000000
        ///   SW,01,001,+000000001
        /// 设备只回显 "SW,01,001"（没有 OK 字样，所以不能用 Contains("OK") 判定）。
        /// </summary>
        public bool Zero(int nSensorId)
        {
            if (!CheckSensorId(nSensorId))
            {
                return false;
            }

            string strDataNo = FormatDataNo(DataNoZeroClear);
            if (!SendWrite(nSensorId, strDataNo, "+000000000"))
            {
                m_LastError = "清零第 1 条指令失败：" + m_LastError;
                return false;
            }
            if (!SendWrite(nSensorId, strDataNo, "+000000001"))
            {
                m_LastError = "清零第 2 条指令失败：" + m_LastError;
                return false;
            }
            return true;
        }

        /// <summary>读取 SHIFT 值（SR,ID,067，3 位小数）</summary>
        public bool ReadShift(int nSensorId, out double value)
        {
            return ReadSetting(nSensorId, DataNoShift, out value);
        }

        /// <summary>写 SHIFT 值（SW,ID,067，单位 mm，按 3 位小数下发）</summary>
        public bool WriteShift(int nSensorId, double value)
        {
            return WriteSetting(nSensorId, DataNoShift, value);
        }

        /// <summary>读 HI 上限值（SR,ID,065）</summary>
        public bool ReadHighLimit(int nSensorId, out double value)
        {
            return ReadSetting(nSensorId, DataNoHighLimit, out value);
        }

        /// <summary>写 HI 上限值（SW,ID,065）</summary>
        public bool WriteHighLimit(int nSensorId, double value)
        {
            return WriteSetting(nSensorId, DataNoHighLimit, value);
        }

        /// <summary>读 LO 下限值（SR,ID,066）</summary>
        public bool ReadLowLimit(int nSensorId, out double value)
        {
            return ReadSetting(nSensorId, DataNoLowLimit, out value);
        }

        /// <summary>写 LO 下限值（SW,ID,066）</summary>
        public bool WriteLowLimit(int nSensorId, double value)
        {
            return WriteSetting(nSensorId, DataNoLowLimit, value);
        }

        /// <summary>读指定数据编号的设定值（3 位小数）</summary>
        public bool ReadSetting(int nSensorId, int nDataNo, out double value)
        {
            value = 0;
            if (!CheckSensorId(nSensorId))
            {
                return false;
            }

            string strDataNo = FormatDataNo(nDataNo);
            string strResponse = SendAndReceive("SR," + FormatId(nSensorId) + "," + strDataNo);
            if (string.IsNullOrEmpty(strResponse))
            {
                return false;
            }

            string[] parts = strResponse.Split(',');
            if (parts.Length < 4 || !IsCommandEcho(parts[0], "SR"))
            {
                m_LastError = "应答格式错误：" + strResponse;
                return false;
            }

            string strErr;
            if (!TryDecodeValue(parts[parts.Length - 1], SettingDecimalPlaces, out value, out strErr))
            {
                m_LastError = "数据编号 " + strDataNo + " " + strErr;
                return false;
            }
            return true;
        }

        /// <summary>写指定数据编号的设定值（按 3 位小数下发）</summary>
        public bool WriteSetting(int nSensorId, int nDataNo, double value)
        {
            if (!CheckSensorId(nSensorId))
            {
                return false;
            }

            string strRaw;
            string strErr;
            if (!FormatRawValue(value, SettingDecimalPlaces, out strRaw, out strErr))
            {
                m_LastError = strErr;
                return false;
            }
            return SendWrite(nSensorId, FormatDataNo(nDataNo), strRaw);
        }

        /// <summary>发送 SW 写指令并校验回显（回显形如 "SW,01,001"）</summary>
        private bool SendWrite(int nSensorId, string strDataNo, string strRawValue)
        {
            string strCommand = "SW," + FormatId(nSensorId) + "," + strDataNo + "," + strRawValue;
            string strResponse = SendAndReceive(strCommand);
            if (strResponse == null)
            {
                return false;
            }

            string[] parts = strResponse.Split(',');
            if (parts.Length < 3 || !IsCommandEcho(parts[0], "SW")
                || parts[1].Trim() != FormatId(nSensorId))
            {
                m_LastError = "写入回显不符：" + strResponse + "（指令 " + strCommand + "）";
                return false;
            }
            return true;
        }

        #endregion

        #region ================= 原始指令（调试用） =================

        /// <summary>发送原始指令（手动调试用），指令无需带 \r\n</summary>
        /// <returns>设备应答；失败返回 null</returns>
        public string SendCommand(string command)
        {
            return SendAndReceive(command);
        }

        /// <summary>发送指令并读取一行应答（内部串行化）</summary>
        private string SendAndReceive(string command)
        {
            SharedConnection conn = m_Conn;
            m_LastResponse = "";
            if (conn == null)
            {
                m_LastError = "设备未连接";
                return null;
            }

            //同一条共享连接上的指令必须串行，两个工位同时调用也不会串包
            lock (conn.Lock)
            {
                if (!conn.Connected || conn.Stream == null)
                {
                    m_LastError = "设备未连接";
                    return null;
                }

                try
                {
                    //按调用方的超时设置（同一连接可能被不同对象使用）
                    conn.Client.SendTimeout = m_SendTimeOut;
                    conn.Client.ReceiveTimeout = m_ReceiveTimeOut;

                    //SOP 第 5 页：发送结束符 CR+LF
                    byte[] sendBuffer = Encoding.ASCII.GetBytes(command + "\r\n");
                    conn.Stream.Write(sendBuffer, 0, sendBuffer.Length);
                    conn.Stream.Flush();

                    string response = ReadLine(conn);
                    if (response == null)
                    {
                        //接收异常时链路状态不可信，主动断开，由上层重新 Connect
                        CloseConnection(conn);
                        return null;
                    }
                    m_LastResponse = response;
                    m_LastError = "";
                    return response;
                }
                catch (Exception ex)
                {
                    m_LastError = "通讯异常：" + ex.Message;
                    CloseConnection(conn);
                    return null;
                }
            }
        }

        /// <summary>读取到 \n 为止的一行应答（去掉 \r）</summary>
        private string ReadLine(SharedConnection conn)
        {
            StringBuilder sb = new StringBuilder();
            while (true)
            {
                int data;
                try
                {
                    data = conn.Stream.ReadByte();
                }
                catch (Exception ex)
                {
                    m_LastError = "接收超时/失败：" + ex.Message;
                    return null;
                }

                if (data < 0)
                {
                    m_LastError = "连接已被对端关闭";
                    return null;
                }
                if (data == '\n')
                {
                    break;
                }
                if (data != '\r')
                {
                    sb.Append((char)data);
                }
            }
            return sb.ToString().Trim();
        }

        #endregion

        #region ================= 解析 / 格式辅助 =================

        /// <summary>ID 校验：01~15</summary>
        private bool CheckSensorId(int nSensorId)
        {
            if (nSensorId < SensorIdMin || nSensorId > SensorIdMax)
            {
                m_LastError = "传感器 ID 超出范围(" + SensorIdMin + "~" + SensorIdMax + ")：" + nSensorId;
                return false;
            }
            return true;
        }

        /// <summary>ID 两位，如 01</summary>
        private static string FormatId(int nSensorId)
        {
            return nSensorId.ToString("00", CultureInfo.InvariantCulture);
        }

        /// <summary>数据编号三位，如 037</summary>
        private static string FormatDataNo(int nDataNo)
        {
            return nDataNo.ToString("000", CultureInfo.InvariantCulture);
        }

        /// <summary>判断应答首字段是否为本指令的回显头（设备会把指令头原样回显）</summary>
        private static bool IsCommandEcho(string strField, string strCommand)
        {
            return strField != null && strField.Trim().Equals(strCommand, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// 把设备返回的 "±9位数字" 解码成实际值。
        /// 特殊值不计入测量值：错误 +10000000 / 超范围 +99999999 / 欠范围 -99999999 / 无有效值 -09999998；
        /// 另外超过 m_MaxAbsValue 的数值也当异常（现场见过无效状态回 -000999999 这类值）。
        /// </summary>
        private bool TryDecodeValue(string strToken, int nDecimalPlaces, out double value, out string strErr)
        {
            value = 0;
            strErr = "";

            string strText = (strToken ?? "").Trim();
            if (strText.Length == 0)
            {
                strErr = "数据为空";
                return false;
            }

            bool bNegative = false;
            if (strText[0] == '+' || strText[0] == '-')
            {
                bNegative = strText[0] == '-';
                strText = strText.Substring(1);
            }
            if (strText.Length == 0)
            {
                strErr = "数据格式错误";
                return false;
            }

            //全 9 → 超范围 / 欠范围（IL 手册：FFFFF 输出 +99999999，-FFFFF 输出 -99999999）
            bool bAllNine = true;
            for (int i = 0; i < strText.Length; i++)
            {
                if (strText[i] != '9')
                {
                    bAllNine = false;
                    break;
                }
            }
            if (bAllNine)
            {
                strErr = bNegative ? "测量值欠范围(-FFFFF)" : "测量值超范围(FFFFF)";
                return false;
            }

            //传感器错误状态
            if (strText == "10000000" || strText == "100000000")
            {
                strErr = "传感器错误状态";
                return false;
            }

            //无有效值（放大器显示 "----"）
            if (strText.StartsWith("09999", StringComparison.Ordinal))
            {
                strErr = "无有效测量值(显示 ----，请检查激光是否对准/受光量)";
                return false;
            }

            long nRaw;
            if (!long.TryParse(strText, NumberStyles.None, CultureInfo.InvariantCulture, out nRaw))
            {
                strErr = "数据格式错误：" + strToken;
                return false;
            }

            double dValue = nRaw / Math.Pow(10, nDecimalPlaces);
            value = bNegative ? -dValue : dValue;

            if (m_MaxAbsValue > 0 && Math.Abs(value) > m_MaxAbsValue)
            {
                value = 0;
                strErr = "测量值异常（" + strToken + "，超出 ±" + m_MaxAbsValue.ToString(CultureInfo.InvariantCulture) + " mm）";
                return false;
            }
            return true;
        }

        /// <summary>把实际值格式化成设备要的 "±9位数字"（用于 SW 写指令）</summary>
        private static bool FormatRawValue(double dValue, int nDecimalPlaces, out string strRaw, out string strErr)
        {
            strRaw = "";
            strErr = "";

            double dScaled = dValue * Math.Pow(10, nDecimalPlaces);
            long nRaw = (long)Math.Round(dScaled, MidpointRounding.AwayFromZero);
            if (Math.Abs(nRaw) > 999999999L)
            {
                strErr = "设定值超出可写入范围：" + dValue.ToString(CultureInfo.InvariantCulture);
                return false;
            }

            string strDigits = Math.Abs(nRaw).ToString("D9", CultureInfo.InvariantCulture);
            strRaw = (nRaw < 0 ? "-" : "+") + strDigits;
            return true;
        }

        #endregion
    }
}
