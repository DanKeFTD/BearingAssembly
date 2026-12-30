using System;

namespace AttachMachine
{
    public static partial class MainProcess
    {
        // =====================================================================
        //  中转盘上下料分配（对应 Version.cs 里的 G3FeedTip / G3UnFeedTip）
        // ---------------------------------------------------------------------
        //  两个中转盘：TempATray / TempBTray，各 16 穴位，各带一张 G3 码表。
        //  硬约束：任一时刻一个盘只做一件事 —— 要么接料（A1 经 Z4 放入），
        //          要么下料（B 侧 Z1 取出）。绝不出现一边进一边出。
        //
        //  所以本文件只做一件事：算出"谁上料、谁下料"这一对指针，
        //  写进 Memory.G3FeedTip / Memory.G3UnFeedTip，两者恒为反值。
        //
        //  物理机构：左右各一个气缸，各绑定一个盘。
        //      TempATray  <- DCyl_G1前搬运    缩回=接料侧 / 伸出=下料侧
        //      TempBTray  <- DCyl_G1后搬运    同上
        //  两盘 Y 向错开，可独立左右移动，所以"一伸一缩"就是"一上料一下料"。
        // =====================================================================

        public const int TempTrayA = 0;   // TempATray，对应 G1前搬运
        public const int TempTrayB = 1;   // TempBTray，对应 G1后搬运

        /// <summary>分配结果状态</summary>
        public enum G3AllocState
        {
            None = 0,             // 还没算过
            OK = 1,               // 正常：码就在当前下料盘上
            CodeInFeedTray = 2,   // 码在上料盘上（顺序错位），已把该盘改成下料盘
            CodeNotFound = 3,     // 两个盘都没有这个码
        }

        /// <summary>最近一次分配的结果状态</summary>
        public static G3AllocState g_G3AllocState = G3AllocState.None;

        //------------------------------------------------------------------
        //  取盘对象
        //------------------------------------------------------------------
        public static TrayPara TempTrayByIndex(int index)
        {
            return index == TempTrayB ? MotPara.TempBTray : MotPara.TempATray;
        }

        /// <summary>当前上料盘（A1 往这里放）</summary>
        public static TrayPara CurTempFeedTray
        {
            get { return TempTrayByIndex(Memory.G3FeedTip); }
        }

        /// <summary>当前下料盘（B 侧 Z1 从这里取）</summary>
        public static TrayPara CurTempUnFeedTray
        {
            get { return TempTrayByIndex(Memory.G3UnFeedTip); }
        }



       


        //------------------------------------------------------------------
        //  物理侧位（一律以气缸到位信号为准，不缓存状态）
        //------------------------------------------------------------------
        /// <summary>盘索引 -> 对应的搬运气缸</summary>
        public static DoubleOutPutCylOpe TempTrayCyl(int index)
        {
            return index == TempTrayB ? MainData.DCyl_G1后搬运 : MainData.DCyl_G1前搬运;
        }


   

        /// <summary>换位前置条件：分配合法、A1 与 B 侧都不在动、盘状态不冲突</summary>
        public static bool TempTrayShiftReady()
        {
            if (Memory.G3FeedTip == Memory.G3UnFeedTip) return false;   // 分配本身非法

            if (!MainData.LeftCarryZ4.m_bNormalStop) return false;      // A1 的 Z4 没停稳
            if (!MainData.LeftCarryX.m_bNormalStop) return false;
            if (!MainData.LeftCarryY.m_bNormalStop) return false;

            // 两个盘都停在动点 = 都挤在下料侧，状态非法
            if (TempTrayCyl(TempTrayA).CheckCylinderStsM() &&
                TempTrayCyl(TempTrayB).CheckCylinderStsM()) return false;

            return true;
        }

    }
}
