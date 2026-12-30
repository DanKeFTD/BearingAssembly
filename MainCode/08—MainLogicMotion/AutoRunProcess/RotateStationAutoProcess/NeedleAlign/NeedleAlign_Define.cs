using System;
using System.Collections.Generic;

namespace AttachMachine
{
    // ============================================================================================
    //  针头自动对针（XY 对中 + Z 找针尖）—— 定义部分
    // ============================================================================================
    //  【2026-11-26 修改】按现场要求，把原来的"一套通用 Logic_NeedleAlign(s, p)"拆成
    //  与自动流程同一种写法：**一个工位一个 Logic 函数**，各自 switch 自己的步骤变量：
    //
    //      Logic_AutoA3NeedleAlign()  →  switch (g_AutoA3NeedleAlignStep)
    //      Logic_AutoA6NeedleAlign()  →  switch (g_AutoA6NeedleAlignStep)
    //      Logic_AutoB6NeedleAlign()  →  switch (g_AutoB6NeedleAlignStep)
    //
    //  与 Logic_AutoA3Glue / HomeA3 / Logic_AutoB6Grease 这些已有自动流程一致：
    //    · 步骤变量 g_AutoXxNeedleAlignStep 是"全局静态字段"，一眼能看到工位走到哪一步；
    //    · 轴 / 光纤 / 示教位置在流程里直接写 MainData.LeftDownGreaseX、AStaionPos.A3Glue.CalbNeedleX，
    //      不再经过"参数对象"转一手；
    //    · 流程函数是 void，按节拍调用，调用方看步骤变量和结果字段判断进度。
    //
    //  原来那套"步骤对象 NeedleAlignStepObj + 参数对象 NeedleAlignPara（含轴/光纤/位置）"已不再使用，
    //  完整旧代码备份在 .workbuddy/backup-20261126-对针改自动流程写法/（需要对照时去那里看）。
    //
    //  现在两个类各管一件事，边界清楚：
    //    1) NeedleAlignState —— 运行状态：扫描缓存 / 本次结果 / 基准值 / 两个计时器（每个工位一份）
    //    2) NeedleAlignPara  —— 工艺参数：搜索范围、步距、超时、阈值……（只存参数，不含任何轴对象）
    //===== 2026-12-28 修改：对针位置 X/Y/下降 Z 已迁回 NeedleAlignPara 自己保存（NeedlePara.ini 的 [Align_x]），
    //      工位类 A3GluePos / A6GreasePos / B6GreasePos 里的 CalbNeedleX/Y/Z 已删除；SafeZ 仍取工位 WaitZ（旧说明保留在下面注释里）=====
    //  旧说明：位置参数（SafeZ / 对针X / 对针Y / 对针下降Z）不在这两个类里，
    //  流程直接用 AStaionPos.A3Glue / AStaionPos.A6Grease / BStaionPos.B6Grease 的示教值，保持单一数据源。
    // ============================================================================================

    #region ================= 工位标识（决定流程里用哪组轴 / 光纤 / 示教位置） =================

    /// <summary>对针机构所属工位。</summary>
    public enum NeedleAlignStation
    {
        None = 0,
        A3 = 3,     // A3 左下层涂脂针（左下层涂脂 X/Y/Z + 左下层擦脂 X/Y 对针光纤）
        A6 = 6,     // A6 左上层涂脂针（左上层涂脂 X/Y/Z + 左上层擦脂 X/Y 对针光纤）
        B6 = 16,    // B6 右点胶针  （右点胶 X/Y/Z + 右点胶 X/Y 对针光纤）
    }

    #endregion

    #region ================= 步骤枚举 =================

    /// <summary>
    /// 对针步骤机（三个工位共用这一套步骤号，但各有自己的步骤变量）。
    /// StepWait = 空闲；Step0~6 = 入口 / 抬 Z / XY 到对针位 / 降 Z；
    /// Step10~19 = X 方向找中心；Step25~34 = Y 方向找中心；
    /// Step35~37 = 向上抬 Z 找针尖；Step40~41 = 抬 Z 收尾；
    /// Step50 = 正常结束（算基准与偏差）；Step60/61 = 异常收尾。
    /// </summary>
    public enum NeedleAlignStep
    {
        StepWait = -1,  // 空闲（未启动 / 已完成）

        //---------- 公共入口：先 XY，再降 Z ----------
        Step0 = 0,      // 入口：未示教 / 机械合理性检查
        Step1,          // Z 抬到安全高度
        Step2,          // 等 Z 抬起到位
        Step3,          // X/Y 先走到对针位置（CalbNeedleX/Y）
        Step4,          // 等 X/Y 到位
        Step5,          // Z 降到对针下降位（CalbNeedleZ）
        Step6,          // 等 Z 到位 + 检查两路光纤是否都压住针

        //---------- X 方向：粗扫 + 二分精化 + 找中心 ----------
        Step10,         // X 粗扫初始化（ScanLo/ScanHi/ScanPos）
        Step11,         // X 移到当前采样点
        Step12,         // 等到位，记录采样（位置 + 是否遮挡）
        Step13,         // 粗扫未完 → 下一点；完 → Step14
        Step14,         // 分析遮挡区间：取离标称值最近的一段；无遮挡 → NG
        //===== 2026-12-29 修改：Step14 无遮挡时不再直接 NG，改为转 Step24（X 回标称位）→ Step25 搜 Y；Y 归中后再回 Step10 重扫 X（上面这行是【2026-12-29 修改前原文】）=====
        //===== 2026-12-27 修改：恢复二分法精化（Step15/16/17）；12-24 ~ 12-27 的小步精化说明注释保留在下方 =====
        // Step15,         // 小步：向边界外走一个 FineStep（FinePos += FineDir * FineStep）
        // Step16,         // 小步：等到位读 X 光纤；还挡继续走，不挡 → 取挡/不挡中点当边界，左完切右
        // Step17,         // 已停用（原二分法收敛判断，步骤号保留以免历史日志对不上）
        Step15,         // 二分：移动到当前边界区间中点
        Step16,         // 等到位读 X 光纤，缩小边界
        Step17,         // 边界精度够 → 记录边界 / 切换左右边界；否则回 Step15
        Step18,         // X 移动到针尖中心
        Step19,         // 等 X 到位，记录 NeedleX → 进 Y 方向
        //===== 2026-12-29 新增：X 搜索无结果时回标称位再转 Y 搜索（入口不再按有无信号判 NG，X/Y 互为兜底）=====
        Step24 = 24,    // X 搜索无结果 → X 回标称位（StartX），停稳后转 Y 搜索（数值显式写 24，不改后面步骤号）

        //---------- Y 方向：粗扫 + 二分精化 + 找中心 ----------
        Step25,         // Y 粗扫初始化
        Step26,         // Y 移到当前采样点
        Step27,         // 等到位，记录采样
        Step28,         // 粗扫未完 → 下一点；完 → Step29
        Step29,         // 分析遮挡区间
        //===== 2026-12-29 修改：Step29 无遮挡：X 已归中 → NG（Y 方向无遮挡）；X 未归中 → NG（X、Y 搜索范围内均无信号）（上面这行是【2026-12-29 修改前原文】）=====
        //===== 2026-12-27 修改：恢复二分法精化（Step30/31/32）；12-24 ~ 12-27 的小步精化说明注释保留在下方 =====
        // Step30,         // 小步：向边界外走一个 FineStep
        // Step31,         // 小步：等到位读 Y 光纤；还挡继续走，不挡 → 取挡/不挡中点当边界，左完切右
        // Step32,         // 已停用（原二分法边界判断，步骤号保留以免历史日志对不上）
        Step30,         // 二分：移动到边界区间中点
        Step31,         // 等到位读 Y 光纤，缩小边界
        Step32,         // 边界精度判断 / 切换边界
        Step33,         // Y 移动到针尖中心
        Step34,         // 等 Y 到位，记录 NeedleY

        //---------- 中心之后：向上抬 Z 找针尖 ----------
        Step35,         // 抬 Z 初始化（起点 = 当前 Z，上限 = MaxProbeDistance）
        Step36,         // 发下一步上抬（两路光纤都已脱离则直接判针尖）
        Step37,         // 等上抬到位读光纤：都脱离 → 记录 NeedleZ；还挡着 → 继续抬 / 到上限 NG

        //---------- 收尾 ----------
        Step40,         // Z 抬回安全高度
        Step41,         // 等 Z 到位 → 正常结束
        Step50,         // 正常结束：算基准/偏差 + 落盘，回 StepWait
        Step60,         // 异常收尾：Z 抬起
        Step61,         // 等 Z 抬起（有上限），回 StepWait 并返回 DoneNG
    }

    /// <summary>
    /// 流程结束码。自动流程里用它区分"跑完了"和"还在跑"，测试页用它显示 OK / NG。
    /// 注意：流程函数本身是 void（与 Logic_AutoA3Glue 一致），结束码写在 g_A3/A6/B6NeedleAlignResult 里。
    /// </summary>
    public enum NeedleAlignResult
    {
        Wait = 0,   // 未启动（步骤变量在 StepWait）
        Running,    // 执行中，本拍不要做别的动作
        DoneOK,     // 对针完成且成功 → 调用方读 NeedleX/Y/Z、BaselineX/Y/Z、OffsetX/Y/Z
        DoneNG,     // 对针失败（报警已发）
    }

    #endregion

    #region ================= 运行状态（每个工位一份，只装状态不装参数） =================

    /// <summary>
    /// 针头对针的运行状态。装"本次扫描缓存 + 本次结果 + 基准值 + 计时器"，不装任何 IO / 位置参数。
    ///
    /// 【2026-11-26 修改】原 NeedleAlignStepObj 里还带着 Step（步骤号），现在步骤号移到
    /// g_AutoA3/A6/B6NeedleAlignStep（和自动流程一样用静态字段），本类只留纯数据。
    /// </summary>
    public class NeedleAlignState
    {
        public string Name = "";                                        // 用于日志/调试，如 "A3对针"

        //---------- 本次对针的标称值（Step0 从示教参数拷贝，供扫描分析用） ----------
        public double StartX = 0;                                       // 标称对针位 X
        public double StartY = 0;                                       // 标称对针位 Y
        public double DropZTarget = 0;                                  // 对针下降位 Z

        //---------- Z 找针尖状态（Step35~37） ----------
        public double ZProbeStart = 0;                                  // 上抬起点 Z
        public double ZProbeTarget = 0;                                 // 本拍上抬目标 Z
        public double ZProbeLastBlocked = 0;                            // 最后一个"光纤仍被挡"的 Z
        public int ZProbeCount = 0;                                     // 已上抬次数

        //---------- 粗扫状态（X/Y 方向共用一套缓存，按 ScanAxis 区分） ----------
        public int ScanAxis = 0;                                        // 0 = X 方向，1 = Y 方向
        public int ScanIndex = 0;                                       // 已采样点数
        public double ScanLo = 0;                                       // 扫描下限
        public double ScanHi = 0;                                       // 扫描上限
        public double ScanStep = 0.1;                                   // 粗扫步距（Step10/25 从工艺参数拷贝）
        public double ScanPos = 0;                                      // 当前采样点
        public List<double> Poses = new List<double>();                 // 采样位置
        public List<bool> Trigs = new List<bool>();                     // 采样遮挡状态

        //---------- 边界精化状态 ----------
        //===== 2026-12-27 修改：恢复二分法精化的状态字段（RefineEdge/RefineIter/RefA/RefB/RefMid）；
        //      12-24 ~ 12-27 用过的“小步精化”字段（FineDir/FinePos/FineLastOn/FineIter）注释保留，不再使用 =====
        public int RunStart = -1;                                       // 遮挡区间起点索引
        public int RunEnd = -1;                                         // 遮挡区间终点索引
        public int RefineEdge = 0;                                      // 0 = 左边界，1 = 右边界
        public int RefineIter = 0;                                      // 当前边界二分次数
        public double RefA = 0;                                         // 边界区间下界
        public double RefB = 0;                                         // 边界区间上界
        public double RefMid = 0;                                       // 当前二分中点
        // 小步精化字段（2026-12-24 ~ 2026-12-27 使用，已停用，原文注释保留）：
        // public int FineDir = 0;                                         // 小步精化方向：-1 = 向左找左边界，+1 = 向右找右边界
        // public double FinePos = 0;                                      // 当前小步精化的采样位置
        // public double FineLastOn = 0;                                   // 上一个仍挡住的位置（与第一个不挡位置取中点=边界）
        // public int FineIter = 0;                                        // 当前边界已连续走的步数（防一直挡着死循环）
        public double NegEdge = 0;                                      // 精化后的左边界
        public double PosEdge = 0;                                      // 精化后的右边界
        public double Center = 0;                                       // 针尖中心
        public double Width = 0;                                        // 遮挡宽度
        //===== 2026-12-29 修改：新增 X/Y 是否已归中标志（支持“先搜 X，搜不到转 Y，归中后回扫另一方向”）=====
        public bool XCentered = false;                                  // X 方向是否已归中（NeedleX 已记录）
        public bool YCentered = false;                                  // Y 方向是否已归中（NeedleY 已记录）

        //---------- 本次对针结果 ----------
        public NeedleAlignResult ResultCode = NeedleAlignResult.Wait;   // 结束码（Wait/Running/DoneOK/DoneNG）
        public bool Result = false;                                     // 上一次对针结果
        public string ErrorMsg = "";                                    // 上一次异常原因
        public double NeedleX = 0;                                      // 本次针尖 X（X 方向光纤中心）
        public double NeedleY = 0;                                      // 本次针尖 Y（Y 方向光纤中心）
        public double NeedleZ = 0;                                      // 本次针尖 Z（向上抬 Z 找出的针尖高度）
        public double NeedleWidthX = 0;                                 // X 方向遮挡宽度(mm)
        public double NeedleWidthY = 0;                                 // Y 方向遮挡宽度(mm)

        //---------- 基准值（第一次对针自动保存；之后只跟它做差） ----------
        public bool HasBaseline = false;                                // 是否已经保存过基准
        public double BaselineX = 0;
        public double BaselineY = 0;
        public double BaselineZ = 0;

        //---------- 偏差（Step50 统一算好放在这里，界面/调用方直接读） ----------
        public double OffsetX = 0;                                      // 本次 - 基准
        public double OffsetY = 0;
        public double OffsetZ = 0;
        public bool OutOfTolerance = false;                             // 偏差是否超出阈值（只提示，不中断流程）

        /// <summary>本次是否已经测出过结果（界面判断显示 — 还是数字用）</summary>
        public bool HasResult
        {
            get { return NeedleX != 0 || NeedleY != 0 || NeedleZ != 0; }
        }

        /// <summary>
        /// 手动调试模式：由"针头对针参数"界面的【一键对针】置 true，结束时自动清 false。
        /// 该模式下不因整机停止标志（Logic.MachineStopFlag，清料后可能残留 true）中断流程。
        /// </summary>
        public bool ManualMode = false;

        // 两个定时器：StepTimer = 单步超时；ActionTimer = 动作间小延时（到位稳定）
        public TimeDelay StepTimer = new TimeDelay();
        public TimeDelay ActionTimer = new TimeDelay();

        public NeedleAlignState()
        {
        }

        public NeedleAlignState(string name)
        {
            Name = name;
        }

        /// <summary>复位（急停 / 回零 / 清料时调用）。基准值不清，基准是标定数据不是运行状态。</summary>
        public void Reset()
        {
            Result = false;
            ErrorMsg = "";
            ManualMode = false;
            ClearResult();
            ClearScan();
        }

        /// <summary>清本次结果（入口时调用；不动基准值）</summary>
        public void ClearResult()
        {
            NeedleX = 0;
            NeedleY = 0;
            NeedleZ = 0;
            NeedleWidthX = 0;
            NeedleWidthY = 0;
            OffsetX = 0;
            OffsetY = 0;
            OffsetZ = 0;
            OutOfTolerance = false;
            ZProbeStart = 0;
            ZProbeTarget = 0;
            ZProbeLastBlocked = 0;
            ZProbeCount = 0;
            //===== 2026-12-29 修改：清本次结果时一并清 X/Y 归中标志（每次对针从 Step0 重新开始判定）=====
            XCentered = false;
            YCentered = false;
        }

        /// <summary>清空扫描缓存（入口 / 复位时调用）。</summary>
        public void ClearScan()
        {
            ScanIndex = 0;
            Poses.Clear();
            Trigs.Clear();
            RunStart = -1;
            RunEnd = -1;
            //===== 2026-12-27 修改：恢复清二分法字段（RefineEdge/RefineIter）；12-24 ~ 12-27 的小步字段清理注释保留 =====
            RefineEdge = 0;
            RefineIter = 0;
            // FineDir = 0;
            // FinePos = 0;
            // FineLastOn = 0;
            // FineIter = 0;
        }
    }

    #endregion

    #region ================= 工艺参数（只有参数，没有轴 / 光纤 / 位置） =================

    /// <summary>
    /// 针头对针的工艺参数：扫多远、走多快、判多准、超时多久、偏差报警阈值。
    /// 三个工位各一份，由 CreateA3() / CreateA6() / CreateB6() 生成，存 MachineParameter/NeedlePara.ini 的 [Align_x] 段。
    ///
    /// 【2026-11-26 修改】原来的 AxisX/Y/Z、InSensorX/Y、SafeZ/StartX/StartY/DropZ、RefreshPos()
    /// 全部去掉：轴与光纤在流程里直接写 MainData.*，位置直接读 AStaionPos / BStaionPos 的示教值。
    /// </summary>
    public class NeedleAlignPara
    {
        //-----------------------------------------------------------------------------------
        // 1. 标识
        //-----------------------------------------------------------------------------------
        public string Name = "针头对针";
        public NeedleAlignStation Station = NeedleAlignStation.None;

        //-----------------------------------------------------------------------------------
        // 1.1 位置参数（2026-12-28 新增：从工位类 A3GluePos / A6GreasePos / B6GreasePos 迁入，
        //     存在 NeedlePara.ini 的 [Align_x] 段，由“针头对针参数”设置页读写）
        //-----------------------------------------------------------------------------------
        public double CalbNeedleX = 0;   // 对针位置 X
        public double CalbNeedleY = 0;   // 对针位置 Y
        public double CalbNeedleZ = 0;   // 对针下降位 Z（Z 向上增大、向下为负）

        //-----------------------------------------------------------------------------------
        // 2. Z 轴方向约定（2026-12-28 固定死）
        //    全项目统一：向上 Z 轴增大（+），向下 Z 轴为负值（减小）。
        //    原可配置方向符号 ZDownSign / ZUpSign 已删除（旧定义保留在下面注释里），
        //    对针流程里的上抬 / 下降判断一律按“向上增大、向下为负”写死。
        //-----------------------------------------------------------------------------------
        //===== 2026-12-28 修改：删除 ZDownSign / ZUpSign（项目已固定 Z 向上增大、向下为负，不再需要可配置方向）；旧代码保留在下面注释里 =====
        //    旧说明：本机三工位的 Z 都是"0 = 最高位、数值越大越低"（回零见 HomeA3/HomeA6/HomeB6），
        //    所以 ZDownSign = +1：Z 值增大 = 下降，Z 值减小 = 上升。
        //    万一现场某支 Z 是反的（数值越小越低），把它改成 -1 即可，流程里全部按符号算。
        //public double ZDownSign = 1.0;

        ///// <summary>Z 上升方向符号（本机 = +1：Z 值减小是上升；与 ZUpTarget 一起用）</summary>
        //public double ZUpSign { get { return ZDownSign >= 0 ? 1.0 : -1.0; } }

        //-----------------------------------------------------------------------------------
        // 3. 工艺参数
        //-----------------------------------------------------------------------------------
        public double MaxProbeDistance = 10;    // 找针尖时最大上抬行程(mm)，超过仍未脱离报 NG
        public double ProbeStep = 0.05;         // 找针尖时抬 Z 的步距(mm)
        public double XSearchRange = 2;         // X 粗扫半范围(mm)
        public double YSearchRange = 2;         // Y 粗扫半范围(mm)
        public double CoarseStep = 0.1;         // 粗扫步距(mm)
        public double FineStep = 0.01;          // 边界二分精度(mm)
        public int RefineMaxIter = 24;          // 单边界二分最大次数（0.1 → 0.01 约需 4 次，24 是兜底）
        public double PosDeviation = 0.02;      // 到位判定允许偏差(mm)
        public double InPosWaitS = 0.1;         // 轴到位后等待稳定时间(秒)
        public double StepTimeoutS = 15;        // 单步超时(秒)
        public bool CheckPosTaught = true;      // true = 对针位置/下降 Z 没示教就拒绝动作（防撞针）
        public bool SensorReverse = false;      // 光纤信号取反（常闭型光纤置 true）

        public double OffsetTolerance = 0.05;   // 基准偏差报警阈值(mm)：超出只提示，不中断
        public bool CheckOffsetTolerance = true; // 是否做偏差阈值判断

        //-----------------------------------------------------------------------------------
        // 4. Z 方向小工具：往上走 dist 之后的目标位置 / 已走行程
        //    2026-12-28 起方向固定：向上 Z 增大，向下 Z 减小（负值）
        //-----------------------------------------------------------------------------------
        public double ZUpTarget(double from, double dist)
        {
            //===== 2026-12-28 修改：删除方向符号 ZUpSign，固定向上 = Z 增大（旧行保留在下面注释里）=====
            //return from + ZUpSign * Math.Abs(dist);
            return from + Math.Abs(dist);
        }

        /// <summary>从起点往上升了多远（永远为正）</summary>
        public double ZUpTravel(double from, double now)
        {
            //===== 2026-12-28 修改：方向固定向上增大，上升行程 = now - from（旧行保留在下面注释里）=====
            //return (now - from) * ZUpSign;
            return now - from;
        }

        //-----------------------------------------------------------------------------------
        // 5. 三个工位的参数对象工厂
        //-----------------------------------------------------------------------------------
        public static NeedleAlignPara CreateA3()
        {
            NeedleAlignPara p = new NeedleAlignPara();
            p.Name = "A3下层涂脂针对针";
            p.Station = NeedleAlignStation.A3;
            return p;
        }

        public static NeedleAlignPara CreateA6()
        {
            NeedleAlignPara p = new NeedleAlignPara();
            p.Name = "A6上层涂脂针对针";
            p.Station = NeedleAlignStation.A6;
            return p;
        }

        public static NeedleAlignPara CreateB6()
        {
            NeedleAlignPara p = new NeedleAlignPara();
            p.Name = "B6点胶针对针";
            p.Station = NeedleAlignStation.B6;
            return p;
        }
    }

    #endregion
}
