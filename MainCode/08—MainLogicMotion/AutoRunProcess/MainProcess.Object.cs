using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    public static partial class MainProcess
    {
        //||Para_System.bSimulaiton

        //===================延时控制==============
        public static TimeDelay Timer_复位按钮长按3秒 = new TimeDelay();
        public static TimeDelay Timer_ThrowTimeDelay = new TimeDelay();
        public static TimeDelay SileCheckTime1 { get; set; } = new TimeDelay();
        public static TimeDelay SileCheckTime2 { get; set; } = new TimeDelay();
        public static TimeDelay SileCheckTime3 { get; set; } = new TimeDelay();
        public static TimeDelay SileCheckTime4 { get; set; } = new TimeDelay();

        public static TimeDelay[] SileTimeArry = new TimeDelay[] { SileCheckTime1, SileCheckTime2, SileCheckTime3, SileCheckTime4 };
        public static TimeDelay FeedTime1 { get; set; } = new TimeDelay();
        public static TimeDelay FeedTime2 { get; set; } = new TimeDelay();
        public static TimeDelay FeedTime3 { get; set; } = new TimeDelay();
        public static TimeDelay FeedTime4 { get; set; } = new TimeDelay();

        public static TimeDelay[] FeedTimeArry = new TimeDelay[] { FeedTime1, FeedTime2, FeedTime3, FeedTime4 };
        public static TimeDelay UnFeedTime1 { get; set; } = new TimeDelay();
        public static TimeDelay UnFeedTime2 { get; set; } = new TimeDelay();
        public static TimeDelay UnFeedTime3 { get; set; } = new TimeDelay();
        public static TimeDelay UnFeedTime4 { get; set; } = new TimeDelay();

        public static TimeDelay[] UnFeedTimeArry = new TimeDelay[] { UnFeedTime1, UnFeedTime2, UnFeedTime3, UnFeedTime4 };




        //A转盘延时

        public static TimeDelay A4FeedBallTime { get; set; } = new TimeDelay();
        public static TimeDelay A4BallAttachTime { get; set; } = new TimeDelay();
        public static TimeDelay A5LensAttachTime { get; set; } = new TimeDelay();
        public static TimeDelay A5GressTime { get; set; } = new TimeDelay();
        public static TimeDelay AToBMoveTime { get; set; } = new TimeDelay();

        /// <summary>A3 涂脂工位动作间小延时（测高停稳 / 拍照稳定 / 视觉超时）</summary>
        public static TimeDelay A3GlueAttachTime { get; set; } = new TimeDelay();

        //===== 2026-12-19 修改：A6 涂脂工位改为按 A3 规格重写，需要独立计时器（测高停稳/拍照/点胶延时/视觉超时）。
        // 旧代码借用 A5GressTime，若 A5 同时还在用会互相 ReSet 打断延时，故新增 A6GressTime 独立实例 =====
        /// <summary>A6 涂脂工位动作间小延时（测高停稳 / 拍照稳定 / 视觉超时 / 点胶节拍）</summary>
        public static TimeDelay A6GressTime { get; set; } = new TimeDelay();



        public static TimeDelay B1LoadTimer { get; set; } = new TimeDelay();
        public static TimeDelay B2FilpTimer{ get; set; } = new TimeDelay();
        public static TimeDelay B4FeedBallTimer { get; set; } = new TimeDelay();
        public static TimeDelay B4BallAttachTimer { get; set; } = new TimeDelay();
        public static TimeDelay B5AssmblyTimer { get; set; } = new TimeDelay();
        public static TimeDelay B6GriseTimer { get; set; } = new TimeDelay();
        public static TimeDelay B6BankTimer { get; set; } = new TimeDelay();
        /// <summary>B7 固化工位专用延时（含固化保温计时）。【审查修正 2026-11-23】B7 原来借用 B6BankTimer，
        /// 两个工位共用同一个 TimeDelay 实例会互相把 m_bFlag 清掉，导致固化时间被提前打断/永不到点。</summary>
        public static TimeDelay B7BankTimer { get; set; } = new TimeDelay();
        public static TimeDelay B8FillpTimer { get; set; } = new TimeDelay();







        #region ================= 穴位状态常量（具名，消灭魔法数字） =================

        public const int PocketEmpty = 0;   // 0 = 空载具（该穴位无产品），A/B 通用
        /// <summary>
        /// A 转盘状态常量。约定"值 = 已完成的最大工位号"，
        /// 所以每个常量的数值必须等于对应工位号（StationGate 依赖这一点）。
        /// </summary>
        public static class AStat
        {
            public const int BaseLoaded = 1;   // A1 上料完成（底座在穴位里，码号已绑定）
            public const int GlueDone = 3;  // A3 点胶完成
            public const int BallDone = 4;  // A4 装珠完成  ← B1 上盖相位条件引用此值
            public const int LensDone = 5;  // A5 装镜头完成
            public const int GreaseDone = 6;  // A6 涂脂完成（== 在 A7 等待交接）
            // 2、8 为过渡空位，不产生状态值
        }

        /// <summary>B 转盘状态常量，约定同上。</summary>
        public static class BStat
        {
            public const int CoverLoaded = 1;  // B1 盖子已上料
            public const int CoverFlipped = 2;  // B2 盖子已翻转（== 在 B3 等待接收底座）
            public const int BaseReceived = 3;  // 交接完成，B3 已接收底座
            public const int BallDone = 4;  // B4 装珠完成
            public const int AssemblyDone = 5;  // B5 底盖压装完成
            public const int GreaseDone = 6;  // B6 涂胶完成
            public const int BakingDone = 7;  // B7 烘烤完成
            public const int FlipDone = 8;  // B8 最终翻转完成（== 成品，回 B1 下料）
        }

        #endregion

        #region ================= 穴位数据类 =================

        /// <summary>
        /// 一个转盘上一个穴位的全部数据 —— 即当前落在该穴位里的产品的完整档案
        /// （无产品时是空档案）。
        ///
        /// 实例生命周期：在 RotaryTable 构造函数里创建一次，之后永不替换。
        /// 数据只在两种情况下"移动"：Rotate()（引用交换）和交接转移（字段拷贝），
        /// 因此外部代码持有的 PocketData 引用永远指向活跃的穴位内容。
        /// </summary>
        public class PocketData
        {
            //---------- 身份与状态（跟着产品走完全程） ----------
            public int Status;          // 已完成的最大工位号（含义见上方常量注释）
            public bool NG;             // 缺陷标志；一旦置位直到下料才清除
            public string Code = "";    // 产品追溯码（A1 上料绑定，一路跟到 B1/MES 上传）

            //---------- A 侧工艺结果（在 A 盘上产生，归档供 MES 上传） ----------
            public bool A_GlueOK;       // A3 点胶
            public bool A_BallOK;       // A4 装珠
            public bool A_LensOK;       // A5 装镜头
            public bool A_GreaseOK;     // A6 涂脂

            //---------- B 侧工艺结果（在 B 盘上产生） ----------
            public bool B_BallOK;           // B4 装珠
            public bool B_AssemblyOK;       // B5 压装是否合格
            public double B_AssemblyForce;  // B5 压装压力回读
            public bool B_GreaseOK;         // B6 涂胶

            /// <summary>
            /// 清空该穴位（无产品）。复位和 B1 下料后调用。
            /// </summary>
            public void Clear()
            {
                Status = PocketEmpty;
                NG = false;
                Code = "";
                A_GlueOK = false;
                A_BallOK = false;
                A_LensOK = false;
                A_GreaseOK = false;
                B_BallOK = false;
                B_AssemblyOK = false;
                B_AssemblyForce = 0;
                B_GreaseOK = false;
            }

            /// <summary>
            /// 把另一个穴位的产品档案拷贝到本穴位（T3 交接转移）。
            /// 拷贝内容：身份 + NG + 全部工艺结果。Status 不拷 —— 由调用方决定新状态
            /// （B3 交接后置 Status = 3，即"已接收底座"）。
            /// </summary>
            public void CopyProductFrom(PocketData src)
            {
                Code = src.Code;
                NG = src.NG;
                A_GlueOK = src.A_GlueOK;
                A_BallOK = src.A_BallOK;
                A_LensOK = src.A_LensOK;
                A_GreaseOK = src.A_GreaseOK;
                // B_* 字段不拷贝：目标穴位是盖子载具，不可能已有 B 侧结果。
            }
        }

        #endregion

        #region ================= 转盘类 =================

        /// <summary>
        /// 一个转盘 = 8 个穴位 + 对穴位集合仅有两种操作：
        /// Rotate()（转盘转过一格）和 Reset()（整机重新回零）。
        ///
        /// 工位代码中的用法：
        ///     MainData.TableA[3].Status      // A 盘 3 号工位穴位的状态
        ///     MainData.TableB[1].NG          // B 盘 1 号工位穴位的 NG 标志
        /// 索引器屏蔽了废弃的下标 0，外部代码不可能误访问。
        /// </summary>
        public class RotaryTable
        {
            // 物理存储；下标 1..8 = 工位号，下标 0 有意不用。
            private readonly PocketData[] _pocket = new PocketData[9];

            public RotaryTable()
            {
                for (int k = 1; k <= 8; k++)
                    _pocket[k] = new PocketData();
            }

            /// <summary>访问当前位于某物理工位（1..8）的穴位。</summary>
            public PocketData this[int station]            // C# 的索引器（Indexer）​语法——让一个对象能像数组一样用方括号 [] 访问。我拆开讲：
            {
                get { return _pocket[station]; }
            }

            /// <summary>
            /// 数据轮转（设计约定 2）。双转盘物理转过 45° 之后每拍调用一次。
            /// 轮转的是对象"引用"，所以每个穴位的所有字段自动一起移动 ——
            /// 以后给 PocketData 新增字段，这里永远不需要改。
            /// 物理含义：转盘顺时针转一格，原 k-1 号工位上的穴位现在到了 k 号工位。
            /// </summary>
            public void Rotate()
            {
                PocketData t = _pocket[8];                  // 离开 8 号工位的穴位绕回 1 号
                for (int k = 8; k >= 2; k--)                // 从后往前移，避免覆盖未读数据
                {
                    _pocket[k] = _pocket[k - 1];
                }
                _pocket[1] = t;
            }

            /// <summary>清空全部穴位（回零完成 / 清料运行时调用）。</summary>
            public void Reset()
            {
                for (int k = 1; k <= 8; k++)
                    _pocket[k].Clear();
            }

            /// <summary>所有穴位都无产品时为 true（对接整机"结束生产"条件）。</summary>
            public bool AllEmpty()
            {
                for (int k = 1; k <= 8; k++)
                {
                    if (_pocket[k].Status != PocketEmpty)
                        return false;
                }
                return true;
            }
        }

        #endregion

        #region ================= 转盘实例 =================

        // 两个转盘。逻辑代码中统一用 MainData.TableA[工位号] / TableB[工位号] 访问。
        public static RotaryTable TableA = new RotaryTable();   // 底座流

        public static RotaryTable TableB = new RotaryTable();   // 盖子流 + 组装成品

        #endregion

        #region ================= 工位门控帮助函数（消灭 Step0 样板代码） =================

        /// <summary>
        /// 每拍开头（Step0）一个工位的判断结果。
        /// </summary>
        public enum StationGateResult
        {
            Idle,       // 空穴位，或产品已做完本站 → 工位保持 StepWait
            NgSkip,     // NG 标志已置位 → 跳过工艺、推进状态，工位回 StepWait
            Work,       // 需要加工 → 调用方推进到 Step1
        }

        /// <summary>
        /// 所有工艺工位统一的"拍首门控"（把设计约定 3 和 4 收敛到一处）。
        /// 取代了 v1 中复制粘贴进 12 个工位的判断树，调用方式：
        ///
        ///     var gate = StationGate(TableA[3], 3, ref g_AutoA3GlueStep);
        ///     if (gate != StationGateResult.Work) break;   // Idle / NgSkip 已处理完
        ///     g_AutoA3GlueStep = AutoStationStep.Step1;    // 正常执行工艺
        ///
        /// 副作用（返回前已生效）：
        ///   - NgSkip：pocket.Status = station（"跳站"被记录，状态照常推进）
        ///   - Idle / NgSkip：step 变量已置为 StepWait
        /// </summary>
        public static StationGateResult StationGate(PocketData p, int station, ref AutoStationStep step)
        {
            if (p.Status <= PocketEmpty || p.Status >= station)
            {
                // 空载具（0），或产品已完成本站及之后的工位。
                step = AutoStationStep.StepWait;
                return StationGateResult.Idle;
            }
            if (p.NG)
            {
                // 缺陷品：跳过工艺但推进状态，让下游工位看到一致的进度。
                // NG 标志继续随行，直到 B1 下料统一抛料。
                p.Status = station;
                step = AutoStationStep.StepWait;
                return StationGateResult.NgSkip;
            }
            return StationGateResult.Work;      // step 不动 → 调用方自行推进到 Step1
        }

        #endregion












    }
}
