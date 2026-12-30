﻿using System;

namespace MotionCardDll.YK
{
    /// <summary>
    /// 电爪的**开合**部分：只碰 G2（目标位置）、G1（力）、G3（速度）；读 G101 状态、G102 位置。
    ///
    /// 对应的 PDO 地址（ProEn 映射地址 U&lt;站&gt;\G 号）：
    ///   写 G1   = 02 Force            夹持力 20~100 (%)
    ///   写 G2   = 03 Target Position  目标位置 0~1000（0 全闭合，1000 全张开）
    ///   写 G3   = 04 Speed            速度 1~100 (%)
    ///   读 G101 = 02 Grip State       0 运动中 / 1 到位置 / 2 夹住物体 / 3 物体掉落
    ///   读 G102 = 03 Position         当前开合位置 0~1000
    ///
    /// 用法：
    ///   g.MoveAbsPosBaseAuto(800);        // 张开到 800
    ///   g.WriteG(YKGripper.G_TARGET, 0);  // 或直接写 G2
    /// 旋转用另一个类 YKGripperRot，站号可以填同一个。
    /// </summary>
    public class YKGripper : YKGripperBase
    {
        #region G 号（开合专用）
        /// <summary>G1 = 02 Force：夹持力 20~100(%)</summary>
        public const int G_FORCE = 1;
        /// <summary>G2 = 03 Target Position：目标开合位置 0~1000</summary>
        public const int G_TARGET = 2;
        /// <summary>G3 = 04 Speed：开合速度 1~100(%)</summary>
        public const int G_SPEED = 3;
        /// <summary>G101 = 02 Grip State：0 运动中 / 1 到位置 / 2 夹住 / 3 掉落</summary>
        public const int G_GRIP_STATE = 101;
        /// <summary>G102 = 03 Position：当前开合位置 0~1000</summary>
        public const int G_POSITION = 102;
        #endregion

        /// <summary>开合电爪（一支电爪 = 一个从站）</summary>
        /// <param name="stationIndex">从站站号（映射地址 U54 → 54）</param>
        /// <param name="axisID">轴号（沿用原编号，vAxis 下标 / 报警下标）</param>
        /// <param name="strName">名称（ini 节点名、界面显示）</param>
        public YKGripper(uint stationIndex, int axisID, string strName)
            : base(stationIndex, axisID, strName)
        {
            m_AllowDeviation = 5;      //单位是千分比，容差比 mm 轴大
        }

        /// <summary>绝对动作（开合）：写 G3 速度、G1 力、G2 目标位置（限幅 0~1000）</summary>
        public override bool MoveAbsPosBaseAuto(double TargetPosMm)
        {
            m_bStop = false;
            m_bNormalStop = false;
            m_TarPosMm = TargetPosMm;

            bool ok = WriteG(G_SPEED, Speed) && WriteG(G_FORCE, Force)&& WriteG(G_TARGET, (ushort)Math.Round(Clamp(TargetPosMm, 0, 1000)));

            if (ok)
            {
                m_CmdTick = Environment.TickCount;
                StateCode = 0;      //先按“运动中”，下一拍由反馈改正
            }
            return ok;
        }

        /// <summary>停止（开合没有独立的停止字）：把当前位置写回 G2</summary>
        public override bool StopMove()
        {
            m_bStop = true;
            Refresh();
            return WriteG(G_TARGET, (ushort)Math.Round(Clamp(Position, 0, 1000)));
        }

        /// <summary>读反馈：G100 初始化状态、G101 状态、G102 位置、G105 错误码</summary>
        public override bool Refresh()
        {
            bool ok = ReadCommon();     //G100 / G105
            ushort v;
            if (ReadG(G_GRIP_STATE, out v)) StateCode = v;
            else ok = false;

            if (ReadG(G_POSITION, out v)) Position = v;
            else ok = false;

            return ok;
        }
    }
}
