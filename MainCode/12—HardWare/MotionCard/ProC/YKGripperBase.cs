using System;
using YKCat2;

namespace MotionCardDll.YK
{
    /// <summary>
    /// 电动夹爪公共部分（**不是轴**：不继承 YKAxis，也不进 vAxis）。
    ///
    /// 只做一件事：按 G 号读写 PDO。所有动作/反馈都是截图上那几个 UG 地址：
    ///   写  G0 回零、G1 力、G2 目标位、G3 速度、（旋转 G4-G7、G9）
    ///   读  G100 初始化状态、G101 开合状态、G102 开合位置、G105 错误码
    ///       （旋转 G109 状态、G106-G107 角度）
    ///
    /// 子类只实现三件事：
    ///   MoveAbsPosBaseAuto() —— 动作写哪个字
    ///   Refresh()            —— 反馈读哪几个字
    ///   StopMove()           —— 怎么停
    ///
    /// 字段名（m_strName / m_NowPosMm / m_bNormalStop / m_bStop ...）刻意与 YKAxis 保持一致，
    /// 这样流程和示教界面里原来的写法一行都不用改。
    /// </summary>
    public abstract class YKGripperBase
    {
        #region 一、公共 G 号（G 号 = 子索引 - 1，就是 ProEn 映射地址里的 G 数字）
        /// <summary>G0 = 01 Initialization：写 1 回零</summary>
        public const int G_INIT = 0;
        /// <summary>G100 = 01 Initialization State：0 未初始化 / 1 成功 / 2 初始化中</summary>
        public const int G_INIT_STATE = 100;
        /// <summary>G105 = 06 Error Code：0 正常</summary>
        public const int G_ERROR = 105;
        #endregion

        #region 二、身份与配置
        /// <summary>名称（ini 节点名、界面显示）</summary>
        public string m_strName = "";

        /// <summary>编号（沿用原轴号 63~70，只用于显示与报警数组下标）</summary>
        public int m_AxisID = 0;

        /// <summary>从站站号 = YKM_WritePDO 的 uIndex（映射地址 U54 → 54，上机核对）</summary>
        public uint StationIndex = 0;

        /// <summary>夹持力 20~100(%)，动作前写下去</summary>
        public ushort Force = 50;

        /// <summary>速度 1~100(%)，动作前写下去</summary>
        public ushort Speed = 100;

        /// <summary>界面显示用：开合 / 旋转（子类可改）</summary>
        public virtual string TypeName
        {
            get { return "开合"; }
        }

        /// <summary>界面显示用：位置单位（开合是 0~1000 千分比，旋转是度）</summary>
        public virtual string UnitName
        {
            get { return "‰"; }
        }
        #endregion

        #region 三、反馈（Refresh 读回来放这里）
        /// <summary>G100 初始化状态</summary>
        public ushort InitState = 0;
        /// <summary>状态字：0 运动中 / 1 到位置 / 2 夹住 / 3 掉落（开合读 G101，旋转读 G109）</summary>
        public ushort StateCode = 0;
        /// <summary>当前值（开合 0~1000；旋转为角度 deg）</summary>
        public double Position = 0;
        /// <summary>G105 错误码，0 = 正常</summary>
        public ushort ErrorCode = 0;
        #endregion

        #region 四、状态（流程/界面直接读这些，名字与 YKAxis 一致）
        /// <summary>当前位置（开合千分比 / 旋转角度）</summary>
        public double m_NowPosMm = 0;
        /// <summary>目标位置</summary>
        public double m_TarPosMm = 0;
        /// <summary>到位容差（开合千分比 / 旋转度）</summary>
        public double m_AllowDeviation = 5;
        /// <summary>已停止（不在动作中）</summary>
        public bool m_bStop = true;
        /// <summary>正常停止 = 到达位置 或 夹住物体（流程判“动作完成”就靠它）</summary>
        public bool m_bNormalStop = false;
        #endregion

        #region 五、内部
        private static readonly object m_Lock = new object();   //所有电爪共用一张卡，PDO 读写串行
        private readonly ushort[] m_Buf1 = new ushort[1];
        private readonly ushort[] m_Buf2 = new ushort[2];
        /// <summary>最近一次下发指令的时刻</summary>
        protected int m_CmdTick = 0;
        /// <summary>下发后屏蔽期：刚写完目标位，下一拍反馈还是上一次的“到位置”，不能认完成</summary>
        protected const int SETTLE_MS = 60;
        #endregion

        #region 六、构造
        protected YKGripperBase(uint stationIndex, int axisID, string strName)
        {
            StationIndex = stationIndex;
            m_AxisID = axisID;
            m_strName = strName;
        }
        #endregion

        #region 七、读写 PDO（唯一的底层出口）
        /// <summary>按 G 号写 1 个字。g 就是截图里的 G 数字：WriteG(2, 800) = 写 U54\G2</summary>
        public bool WriteG(int g, ushort value)
        {
            if (g < 0) return false;
            lock (m_Lock)
            {
                m_Buf1[0] = value;
                return ProCon.YKM_WritePDO(StationIndex, (uint)g, m_Buf1, 1) == RetCode.RET_OK;
            }
        }

        /// <summary>按 G 号读 1 个字：ReadG(101, out st)</summary>
        public bool ReadG(int g, out ushort value)
        {
            value = 0;
            if (g < 0) return false;
            lock (m_Lock)
            {
                if (ProCon.YKM_ReadPDO(StationIndex, (uint)g, m_Buf1, 1) != RetCode.RET_OK) return false;
                value = m_Buf1[0];
                return true;
            }
        }

        /// <summary>
        /// 按 G 号写 2 个字（角度用）。
        ///
        /// 【2026-11-25 修改】原注释为：“按 G 号写 2 个字：低字在 g、高字在 g+1（32 位角度用）”，
        /// 原实现按标准 32 位补码拆字。现场实测该驱动不是这个算法，故改写，旧代码以注释形式保留在方法内。
        ///
        /// 【现场实测，别改回标准 32 位写法】
        /// 过程数据字典里 0x7000:05/06 是**两个独立的 INT16**（偏移 8 / 10，各 2 字节），
        /// 不是一块真正的 INT32。驱动器组值的算法是：
        ///     角度 = G5 × 65536 + (G4 当作有符号 16 位)
        /// 所以低字必须落在 -32768~32767，高字是 65536 的整数倍：
        ///     写 -90° → cnt = -900 → G4 = -900(0xFC7C)、G5 = 0        ✔ 正常走 -90°
        ///     标准补码写法 G4 = 64636、G5 = 0xFFFF                    ✘ 驱动算成 -65536-900 = -66436
        ///                                                             → -6643.6°，约 18 圈
        /// 正数的高字本来就是 0，所以这个坑只有负角度会踩（“+90 对、-90 转好多圈”就是这么来的）。
        /// 本机角度范围只有 ±360°（±3600 字），高字恒为 0，低字直接带符号。
        /// </summary>
        public bool WriteG32(int g, int value)
        {
            if (g < 0) return false;
            lock (m_Lock)
            {
                //===== 2026-11-25 修改：角度改按“G5 × 65536 + 有符号 G4”下发（旧写法保留在下面注释里）=====
                // 旧写法（标准 32 位补码）：-900 → G4=64636(0xFC7C)、G5=0xFFFF，驱动算成 -66436，转约 18 圈。
                //m_Buf2[0] = (ushort)(value & 0xFFFF);
                //m_Buf2[1] = (ushort)((value >> 16) & 0xFFFF);
                //return ProCon.YKM_WritePDO(StationIndex, (uint)g, m_Buf2, 2) == RetCode.RET_OK;

                //----- 新写法：低字落 -32768~32767，高字是 65536 的整数倍（±360° 时高字恒为 0）-----
                long v = value;
                long hi = (long)Math.Floor((v + 32768) / 65536.0);   // 65536 的倍数
                int lo = (int)(v - hi * 65536);                      // 落在 -32768 ~ 32767
                m_Buf2[0] = (ushort)(short)lo;
                m_Buf2[1] = (ushort)(short)hi;
                return ProCon.YKM_WritePDO(StationIndex, (uint)g, m_Buf2, 2) == RetCode.RET_OK;
            }
        }

        /// <summary>
        /// 按 G 号读 2 个字拼角度。必须与 WriteG32 的算法互为逆运算：
        ///     value = G5 × 65536 + (G4 当作有符号 16 位)
        /// 用标准 32 位拼法 (hi&lt;&lt;16 | lo) 会把 -900 读成 +64636，界面显示 +6463.6°，到位判断永远不成立。
        ///
        /// 【2026-11-25 修改】原注释为“按 G 号读 2 个字拼 32 位（低字在 g、高字在 g+1）”，
        /// 原实现用位或拼装；现改为与 WriteG32 对称的加权拼装，旧代码以注释形式保留在方法内。
        /// </summary>
        public bool ReadG32(int g, out int value)
        {
            value = 0;
            if (g < 0) return false;
            lock (m_Lock)
            {
                if (ProCon.YKM_ReadPDO(StationIndex, (uint)g, m_Buf2, 2) != RetCode.RET_OK) return false;

                //===== 2026-11-25 修改：改加权拼装，与 WriteG32 互逆（旧写法保留在下面注释里）=====
                // 旧写法（标准 32 位）：-900 存成 (lo=-900, hi=0) 时会被读成 0x0000FC7C = +64636。
                //value = (int)(((uint)m_Buf2[1] << 16) | m_Buf2[0]);
                value = (short)m_Buf2[1] * 65536 + (short)m_Buf2[0];

                return true;
            }
        }
        #endregion

        #region 八、动作与反馈（子类实现）
        /// <summary>绝对动作：写哪个字</summary>
        public abstract bool MoveAbsPosBaseAuto(double TargetPosMm);

        /// <summary>读反馈：读哪几个字</summary>
        public abstract bool Refresh();

        /// <summary>停止：怎么写</summary>
        public abstract bool StopMove();

        /// <summary>手动入口：电爪只有一个速度，直接走绝对动作</summary>
        public virtual bool MoveAbsPosBaseManual(double TargetPosMm)
        {
            return MoveAbsPosBaseAuto(TargetPosMm);
        }

        /// <summary>回零 = 写 G0 = 1</summary>
        public bool HomeMove()
        {
            return Initialize();
        }

        /// <summary>初始化 / 回零：写 G0 = 1。整站生效（开合+旋转一起），上电后做一次即可</summary>
        public bool Initialize()
        {
            m_bStop = false;
            m_bNormalStop = false;
            if (!WriteG(G_INIT, 1)) return false;
            m_CmdTick = Environment.TickCount;
            return true;
        }

        /// <summary>急停：电爪没有独立急停字，等同停止</summary>
        public bool EMGStop()
        {
            return StopMove();
        }

        /// <summary>掉使能：电爪没有使能位，按停止处理（掉使能流程会调到）</summary>
        public bool ServoOff()
        {
            StopMove();
            return true;
        }
        #endregion

        #region 九、周期刷新（MainProcess 每个周期调一次，替代原 vAxis 循环）
        /// <summary>
        /// 刷新反馈并把状态映射成与轴一致的标志位。
        /// 原先是靠 MainData.vAxis 的循环调 GetIOStatus/GetStatus 刷新的，
        /// 电爪移出 vAxis 后由 MainProcess 单独遍历 MainData.vGripper 调用本方法。
        /// </summary>
        public bool Update()
        {
            if (!Refresh()) return false;

            bool settling = Settling;
            bool done = (StateCode == 1 || StateCode == 2);      //1 到位置 / 2 夹住物体
            m_bNormalStop = !settling && done;
            m_bStop = !settling && (StateCode != 0);
            m_NowPosMm = Position;
            return true;
        }

        /// <summary>初始化是否成功（G100 == 1）</summary>
        public bool IsInitOK
        {
            get { return InitState == 1; }
        }

        /// <summary>是否夹住物体（状态字 == 2）</summary>
        public bool IsObjectGripped
        {
            get { return StateCode == 2; }
        }

        /// <summary>是否在动作中</summary>
        public bool IsMoving
        {
            get { return StateCode == 0 && !Settling; }
        }

        /// <summary>错误码上升沿（对应轴的报警上升沿）</summary>
        public bool GetAlarmRise()
        {
            bool alm = (ErrorCode != 0);
            if (alm != m_OldAlarm)
            {
                m_OldAlarm = alm;
                if (alm) return true;
            }
            return false;
        }

        private bool m_OldAlarm = false;

        /// <summary>是否在指令下发后的屏蔽期内</summary>
        protected bool Settling
        {
            get { return (uint)(Environment.TickCount - m_CmdTick) < (uint)SETTLE_MS; }
        }

        /// <summary>读两个子类都要的：G100 初始化状态、G105 错误码</summary>
        protected bool ReadCommon()
        {
            ushort v;
            bool ok = true;

            if (ReadG(G_INIT_STATE, out v)) InitState = v;
            else ok = false;

            if (ReadG(G_ERROR, out v)) ErrorCode = v;
            else ok = false;

            return ok;
        }
        #endregion

        #region 十、参数（ini：Force / Speed / AllowDeviation；站号不落盘，取代码常量）
        /// <summary>
        /// 从 ini 读参数（节点名 = m_strName）。
        /// 站号 StationIndex 只由构造函数（即 MainData 里的常量）决定，不从 ini 读，
        /// 避免 ini 里一个旧值把 PDO 写到别的从站去。
        /// 键不存在时保留代码里的默认值；ini 里有值时以 ini 为准。
        /// </summary>
        public virtual bool ReadPara(string strpath)
        {
            try
            {
                Force = (ushort)Clamp(ReadIniDouble("Force", strpath, Force), 0, 100);
                Speed = (ushort)Clamp(ReadIniDouble("Speed", strpath, Speed), 0, 100);
                m_AllowDeviation = ReadIniDouble("AllowDeviation", strpath, m_AllowDeviation);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public virtual bool WritePara(string strpath)
        {
            try
            {
                IniOperate.Write(m_strName, "Force", Force.ToString(), strpath);
                IniOperate.Write(m_strName, "Speed", Speed.ToString(), strpath);
                IniOperate.Write(m_strName, "AllowDeviation", m_AllowDeviation.ToString("0.###"), strpath);
                return true;
            }
            catch
            {
                return false;
            }
        }

        protected static double Clamp(double v, double min, double max)
        {
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }

        protected double ReadIniDouble(string key, string path, double def)
        {
            try
            {
                string s = IniOperate.Read_string(m_strName, key, path);
                if (string.IsNullOrWhiteSpace(s)) return def;
                double v;
                if (double.TryParse(s, out v)) return v;
                return def;
            }
            catch
            {
                return def;
            }
        }
        #endregion
    }
}
