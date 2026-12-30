using System;

namespace MotionCardDll.YK
{
    /// <summary>
    /// 电爪的**旋转**部分：只碰 G4-G5（绝对角度）、G6（旋转速度）、G7（旋转力）、G9（停转）；
    /// 读 G109 旋转状态、G106-G107 当前角度。
    ///
    /// 对应的 PDO 地址（ProEn 映射地址 U&lt;站&gt;\G 号）：
    ///   写 G4/G5 = 05/06 Angle        目标角度，G4 低字、G5 高字，1 字 = AngleUnit(现场实测 0.1)
    ///   ↑【2026-11-25 修改前原文】“目标角度，32 位有符号，低字在 G4、高字在 G5，1 字 = AngleUnit(0.01°)”
    ///     手册口径两处都不对：单位实测是 0.1°/字，且不是标准 32 位补码（见下面这段）。
    ///   写 G6    = 07 Rotation Speed 旋转速度 1~100 (%)
    ///   写 G7    = 08 Rotation Force 旋转力 1~100 (%)
    ///   写 G9    = 0A Rotation Stop  1 规划性停转 / 2 恢复到运动前位置
    ///   读 G106/G107 = 07/08 当前角度（同上，低字在前）
    ///   读 G109  = 0A Rotation State 同 Grip State：0 运动中 / 1 到位置 / 2 夹住 / 3 掉落
    ///
    /// 【角度不是标准 32 位补码】G4/G5 在字典里是两块独立 INT16，驱动器按
    /// "G5 × 65536 + 有符号 G4" 组值，所以负角度的写法是 G4 带符号、G5 = 0，
    /// 不能写 0xFFFF 高字（详见 YKGripperBase.WriteG32 的注释）。
    ///
    /// 用法：
    ///   r.MoveAbsPosBaseAuto(90);     // 转到 90°
    ///   r.MoveAbsPosBaseAuto(-90);    // 转到 -90°（G4=-900、G5=0）
    ///   ↑【2026-11-25 修改前原文】“r.WriteG32(YKGripperRot.G_ANGLE, 9000);  // 或直接写 G4/G5（9000 × 0.01° = 90°）”
    ///     示例值已按实测单位改为 900 / -900，旧的 9000 是 0.01° 口径，会转 2.5 圈。
    /// 开合用 YKGripper，站号可以填同一个（同一支电爪的两套字，互不干扰）。
    /// </summary>
    public class YKGripperRot : YKGripperBase
    {
        #region G 号（旋转专用）
        /// <summary>G4 = 05 Angle Low：目标角度低字（G5 是高字，一次写 2 字）</summary>
        public const int G_ANGLE = 4;
        /// <summary>G6 = 07 Rotation Speed：旋转速度 1~100(%)</summary>
        public const int G_ROT_SPEED = 6;
        /// <summary>G7 = 08 Rotation Force：旋转力 1~100(%)</summary>
        public const int G_ROT_FORCE = 7;
        /// <summary>G9 = 0A Rotation Stop：1 规划性停转 / 2 恢复运动前位置</summary>
        public const int G_ROT_STOP = 9;
        /// <summary>G106 = 07 Rotation Angle Lo：当前角度低字（G107 高字，一次读 2 字）</summary>
        public const int G_ANGLE_FB = 106;
        /// <summary>G109 = 0A Rotation State：同 Grip State</summary>
        public const int G_ROT_STATE = 109;
        #endregion

        /// <summary>角度单位兜底值：1 个字 = 0.1°（现场实测，360° = 3600 字）</summary>
        public const double DEFAULT_ANGLE_UNIT = 0.1;

        //===== 2026-11-25 修改：兜底值提成常量，Move/Refresh 两处共用求一致；旧字段定义保留在下面注释里 =====
        // /// <summary>1 个字 = 多少度（手册给的量纲，默认 0.01°；换成 0.1° 改这里）</summary>
        // public double AngleUnit = 0.1;
        /// <summary>1 个字 = 多少度（现场实测 0.1°；ini 里 AngleUnit 有值时以 ini 为准）</summary>
        public double AngleUnit = DEFAULT_ANGLE_UNIT;

        /// <summary>旋转电爪（与开合共用同一个站号时，站号填同一个）</summary>
        /// <param name="stationIndex">从站站号（映射地址 U54 → 54）</param>
        /// <param name="axisID">轴号（沿用原编号，vAxis 下标 / 报警下标）</param>
        /// <param name="strName">名称（ini 节点名、界面显示）</param>
        public YKGripperRot(uint stationIndex, int axisID, string strName)
            : base(stationIndex, axisID, strName)
        {
            m_AllowDeviation = 1;      //单位是度，容差 1°
        }

        /// <summary>当前角度（deg）</summary>
        public double AngleDeg
        {
            get { return Position; }
        }

        /// <summary>界面显示用：这是电爪的旋转部分</summary>
        public override string TypeName
        {
            get { return "旋转"; }
        }

        /// <summary>界面显示用：旋转位置单位是度</summary>
        public override string UnitName
        {
            get { return "deg"; }
        }

        /// <summary>绝对动作（旋转）：写 G6 速度、G7 力、G4/G5 目标角度</summary>
        public override bool MoveAbsPosBaseAuto(double TargetPosMm)
        {
            m_bStop = false;
            m_bNormalStop = false;
            m_TarPosMm = TargetPosMm;

            //===== 2026-11-25 修改：兜底单位改用常量，避免与 Refresh 的兜底值不一致（旧行保留在下面注释里）=====
            //double unit = (AngleUnit <= 0 ? 0.1 : AngleUnit);
            double unit = (AngleUnit <= 0 ? DEFAULT_ANGLE_UNIT : AngleUnit);
            int cnt = (int)Math.Round(TargetPosMm / unit);

            bool ok = WriteG(G_ROT_SPEED, Speed)
                      && WriteG(G_ROT_FORCE, Force)
                      && WriteG32(G_ANGLE, cnt);

            if (ok)
            {
                m_CmdTick = Environment.TickCount;
                StateCode = 0;      //先按“运动中”，下一拍由反馈改正
            }
            return ok;
        }

        /// <summary>停止旋转：写 G9 = 1（规划性停转）</summary>
        public override bool StopMove()
        {
            m_bStop = true;
            return WriteG(G_ROT_STOP, 1);
        }

        /// <summary>读反馈：G100 初始化状态、G109 旋转状态、G106-107 角度、G105 错误码</summary>
        public override bool Refresh() //读取位置
        {
            bool ok = ReadCommon();     //G100 / G105

            ushort v;
            if (ReadG(G_ROT_STATE, out v)) StateCode = v;
            else ok = false;

            int cnt;
            //===== 2026-11-25 修改：此处的兜底原为 0.01，与 MoveAbsPosBaseAuto 的 0.1 不一致，改为同一常量 =====
            //if (ReadG32(G_ANGLE_FB, out cnt)) Position = cnt * (AngleUnit <= 0 ? 0.01 : AngleUnit);  //读取当前角度
            if (ReadG32(G_ANGLE_FB, out cnt)) Position = cnt * (AngleUnit <= 0 ? DEFAULT_ANGLE_UNIT : AngleUnit);  //读取当前角度
            else ok = false;

            return ok;
        }

        public override bool ReadPara(string strpath)
        {
            if (!base.ReadPara(strpath)) return false;
            AngleUnit = ReadIniDouble("AngleUnit", strpath, AngleUnit);
            return true;
        }

        public override bool WritePara(string strpath)
        {
            if (!base.WritePara(strpath)) return false;
            IniOperate.Write(m_strName, "AngleUnit", AngleUnit.ToString(), strpath);
            return true;
        }
    }
}
