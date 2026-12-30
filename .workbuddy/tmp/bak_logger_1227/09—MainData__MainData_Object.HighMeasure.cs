using System;
using System.IO;
using AttachMachine.HardWare;
using MotionCardDll;

namespace AttachMachine
{
    /// <summary>
    /// 测高传感器（基恩士 IL-030 位移测量系统 + DL-EN1 以太网模块）数据管理
    /// 一台 DL-EN1 通过 D-bus 链路带三个测头，按传感器放大器 ID 区分：ID01 = A3工位，ID02 = A6工位，ID03 = B6工位
    /// （ID 编号规则见《03.IL-TCPIP通讯连接SOP》参考资料 5：01、02 … 14、15，一台 DL-EN1 最多 15 台放大器；
    ///   现场务必用 Tera Term 发 M0 确认三个测头到底是哪几个 ID，再填这里）
    /// 三个对象指向同一 IP:端口，内部自动共享一条 TCP 连接、指令串行收发，三个工位同时读也不会串包
    /// 通讯参数（IP / 端口 / 传感器ID）保存在 MachineParameter\MeasureHigh.ini，由"通讯设置"页配置
    /// </summary>
    public static partial class MainData
    {
        /// <summary>DL-EN1 的默认地址：SOP 示例为 192.168.0.15（电脑 192.168.0.5），端口出厂初始值 64000</summary>
        public const string MeasureHighDefaultIp = "192.168.0.15";

        //三个对象指向同一台 DL-EN1，内部自动共享一条 TCP 连接，指令串行收发
        public static KeyenceIL030 A3HighMeasure = new KeyenceIL030(MeasureHighDefaultIp, 64000, 1);   // ID01 - A3工位
        public static KeyenceIL030 A6HighMeasure = new KeyenceIL030(MeasureHighDefaultIp, 64000, 2);   // ID02 - A6工位
        public static KeyenceIL030 B6HighMeasure = new KeyenceIL030(MeasureHighDefaultIp, 64000, 3);   // ID03 - B6工位

        /// <summary>
        /// 三个测高工位，下标 0/1/2 = A3/A6/B6。
        /// 顺序必须与 MeasureHighNames、MeasureHighSections 以及界面表格行序保持一致。
        /// </summary>
        public static readonly KeyenceIL030[] MeasureHighArry = new KeyenceIL030[]
        {
            A3HighMeasure, A6HighMeasure, B6HighMeasure
        };

        /// <summary>工位显示名（界面、日志统一用这个）</summary>
        public static readonly string[] MeasureHighNames = new string[] { "A3工位", "A6工位", "B6工位" };

        /// <summary>INI 段落名</summary>
        private static readonly string[] MeasureHighSections = new string[] { "A3", "A6", "B6" };

        /// <summary>传感器放大器 ID 的合法范围（DL-EN1 最多接 15 台）</summary>
        public const int MeasureHighIdMax = KeyenceIL030.SensorIdMax;

        /// <summary>
        /// 初始化测高传感器：先从 INI 加载通讯参数，再逐个连接。
        /// </summary>
        /// <returns>三个测头是否都连接成功</returns>
        public static bool InitialMeasureHighScanner()
        {
            bool result = true;
            try
            {
                ReadMeasureHighPara();      //先拿到 IP/端口/ID，再用它连

                for (int i = 0; i < MeasureHighArry.Length; i++)
                {
                    if (!MeasureHighArry[i].Connect())
                    {
                        result = false;
                        string strMsg = $"{MeasureHighNames[i]}测高传感器连接失败：{MeasureHighArry[i].m_LastError}";
                        Form_Main.Instance().UpdateProductLog(strMsg);
                        Logger.GetInstance().Error(strMsg);
                    }
                }
            }
            catch (Exception ex)
            {
                Form_Main.Instance().UpdateProductLog("测高传感器初始化失败catch！");
                Logger.GetInstance().Error($"测高传感器初始化失败catch：{ex.Message}\r\n{ex.StackTrace}");
                return false;
            }
            return result;
        }

        /// <summary>
        /// 读取指定工位的测高值（只发 SR,ID,037，不触碰其它测头），掉线时自动重连一次。
        /// </summary>
        /// <param name="index">工位下标：0=A3、1=A6、2=B6</param>
        /// <param name="value">测量值，单位 mm</param>
        /// <returns>是否读取成功</returns>
        public static bool ReadHigh(int index, out double value)
        {
            value = 0;
            if (index < 0 || index >= MeasureHighArry.Length)
            {
                return false;
            }
            KeyenceIL030 dev = MeasureHighArry[index];
            if (!dev.m_Connected && !dev.Connect())
            {
                return false;
            }
            return dev.Read(out value);
        }

        /// <summary>
        /// 一次性读取全部测头（发 M0，保证同一时刻采样）。
        /// </summary>
        /// <param name="values">按 ID01、ID02 … 顺序排列的测量值，单位 mm</param>
        /// <returns>是否读取并解析成功</returns>
        public static bool ReadAllHigh(out double[] values)
        {
            values = null;
            KeyenceIL030 dev = A3HighMeasure;           //共享连接，用哪个实例发都一样
            if (!dev.m_Connected && !dev.Connect())
            {
                return false;
            }
            return dev.ReadAll(out values);
        }

        /// <summary>
        /// 指定工位清零（零点重置，按 SOP 发 SW,ID,001,+000000000 与 SW,ID,001,+000000001）。
        /// </summary>
        /// <param name="index">工位下标：0=A3、1=A6、2=B6</param>
        public static bool ZeroHigh(int index)
        {
            if (index < 0 || index >= MeasureHighArry.Length)
            {
                return false;
            }
            KeyenceIL030 dev = MeasureHighArry[index];
            if (!dev.m_Connected && !dev.Connect())
            {
                return false;
            }
            return dev.Zero();
        }

        /// <summary>
        /// 从 INI 读取三个工位的通讯参数。文件不存在时保留构造函数里的默认值。
        /// </summary>
        public static void ReadMeasureHighPara()
        {
            try
            {
                string strPath = Machine.MeasureHighParaPath;
                if (!File.Exists(strPath))
                {
                    return;
                }

                for (int i = 0; i < MeasureHighArry.Length; i++)
                {
                    KeyenceIL030 dev = MeasureHighArry[i];
                    string strSec = MeasureHighSections[i];

                    string strIp = IniOperate.Read_string(strSec, "Ip", strPath);
                    if (!string.IsNullOrEmpty(strIp))
                    {
                        dev.m_IpAddress = strIp.Trim();
                    }

                    //端口 64000 超出 short 范围，不能用 IniOperate.Read_int（内部 Convert.ToInt16 会溢出），自己转
                    string strPort = IniOperate.Read_string(strSec, "Port", strPath);
                    int nPort;
                    if (int.TryParse(strPort, out nPort) && nPort > 0 && nPort <= 65535)
                    {
                        dev.m_Port = nPort;
                    }

                    //传感器放大器 ID（01~15）
                    string strId = IniOperate.Read_string(strSec, "Id", strPath);
                    int nId;
                    if (int.TryParse(strId, out nId) && nId >= KeyenceIL030.SensorIdMin && nId <= MeasureHighIdMax)
                    {
                        dev.m_SensorId = nId;
                    }
                    else if (!string.IsNullOrEmpty(strId))
                    {
                        Logger.GetInstance().Error($"{MeasureHighNames[i]} 传感器ID不合法（{strId}），已保留默认 ID{dev.m_SensorId:00}");
                    }
                    else
                    {
                        //旧版本 INI 里叫 Channel（0~2 的“通道”），含义与现在的 ID 不同，不自动换算，只提示重新确认
                        string strOld = IniOperate.Read_string(strSec, "Channel", strPath);
                        if (!string.IsNullOrEmpty(strOld))
                        {
                            Logger.GetInstance().Error($"{MeasureHighNames[i]} INI 还是旧字段 Channel={strOld}，已改用默认 ID{dev.m_SensorId:00}；请在【通讯设置】页确认传感器ID后重新保存");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"读测高通讯参数失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 把三个工位当前的通讯参数写回 INI（改完 UI 后调用）。
        /// </summary>
        /// <returns>是否保存成功</returns>
        public static bool SaveMeasureHighPara()
        {
            try
            {
                string strPath = Machine.MeasureHighParaPath;
                string strDir = Path.GetDirectoryName(strPath);
                if (!string.IsNullOrEmpty(strDir) && !Directory.Exists(strDir))
                {
                    Directory.CreateDirectory(strDir);
                }

                for (int i = 0; i < MeasureHighArry.Length; i++)
                {
                    KeyenceIL030 dev = MeasureHighArry[i];
                    string strSec = MeasureHighSections[i];
                    IniOperate.Write(strSec, "Ip", dev.m_IpAddress, strPath);
                    IniOperate.Write(strSec, "Port", dev.m_Port.ToString(), strPath);
                    IniOperate.Write(strSec, "Id", dev.m_SensorId.ToString(), strPath);
                }
                return true;
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"保存测高通讯参数失败：{ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 关闭测高传感器连接（三个对象共享连接，逐个 Close 才会真正断开）
        /// </summary>
        public static void DisposeHighMeasure()
        {
            for (int i = 0; i < MeasureHighArry.Length; i++)
            {
                MeasureHighArry[i].Close();
            }
        }
    }
}
