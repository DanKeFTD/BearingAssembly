using System;
using MotionCardDll.YK;

namespace AttachMachine
{
    // ============================================================================================
    //  针头自动清洗 —— 通用流程的"两个参数"定义
    //  ============================================================================================
    //  设计目的：A3（左下层涂脂）、A6（左上层涂脂）、B6（右点胶）三个工位的擦针机构
    //  机械结构完全相同（X/Y/Z + 擦洗块气缸 + 换面 R 轴 + 出胶输出），
    //  因此只写一个流程函数，三个工位各持有一份"步骤对象 + 参数对象"即可复用：
    //
    //      Logic_NeedleClean(g_A3NeedleCleanStep, A3NeedleCleanPara)
    //      Logic_NeedleClean(g_A6NeedleCleanStep, A6NeedleCleanPara)
    //      Logic_NeedleClean(g_B6NeedleCleanStep, B6NeedleCleanPara)
    //
    //  两个参数的分工（不要混用）：
    //    1) NeedleCleanStepObj —— 步骤对象：本工位这台状态机自己的运行状态（步骤号/计数/结果/定时器）
    //    2) NeedleCleanPara    —— 参数对象：这台工位的 IO 点位 + 机械位置 + 工艺参数（不含任何运行状态）
    //  同一份参数对象可以被多次调用复用；步骤对象必须每个工位一份，绝不能共用。
    //
    //  ===== 2026-11-26 修改：现场确认的真实清洗动作 =====
    //  原来是「Z 下去 + 气缸伸出 + Y 左右往复 + R 换布面」，现场实际动作要简单得多：
    //      ① 打开擦洗气缸（让开）→ ② XY 到清洗位 → ③ Z 下降到清洗位
    //      → ④ 气缸闭合夹住针头 → ⑤ 延时一会儿 → 拔起针头（胶被擦掉）
    //      → ⑥ 气缸打开 → ⑦ 擦洗电机转动，数「擦洗信号」，够 N 次停电机 → 清洗结束。
    //  所以参数从「往复次数 / 幅度 / 换面角度」换成「清洗延时 / 信号次数 / 擦洗电机速度」。
    //  旧的 WipeSpanY / SwapAngleR / WipeTimes / DropWaitS 字段保留但已停用（ini 里还读，不丢旧数据）。
    // ============================================================================================

    #region ================= 工位标识（决定位置参数取自哪个工位的示教值） =================

    /// <summary>擦针机构所属工位。</summary>
    public enum NeedleCleanStation
    {
        None = 0,
        A3 = 3,     // A3 左下层涂脂针（左下层涂脂 X/Y/Z + 左下层擦脂R）
        A6 = 6,     // A6 左上层涂脂针（左上层涂脂 X/Y/Z + 左上层擦脂R）
        B6 = 16,    // B6 右点胶针  （右点胶 X/Y/Z + 右擦胶R）
    }

    #endregion

    #region ================= 步骤枚举 =================

    /// <summary>
    /// 针头清洗步骤机。与工位步骤机同风格：StepWait = 空闲，Step0 = 入口，Step50+ = 异常收尾。
    ///
    /// ===== 2026-11-26 修改：步骤含义按现场真实动作顺序重排（原来那套是 Y 往复擦洗）=====
    /// 现场动作：①打开擦洗气缸 → ②XY 到清洗位 → ③Z 下降 → ④气缸闭合 → ⑤延时后拔针
    ///          → ⑥气缸打开 → ⑦擦洗电机转到 N 个「擦洗信号」→ 结束。
    /// 所以这里不再有「往复次数 / 换布面 R / 擦洗幅度 Y」，改成「清洗延时 + 信号次数」。
    /// 步骤号沿用原来的编号（不重新编号，避免自动流程里的注释和日志对不上），
    /// 只把 9~17 的旧含义换掉；16/17 这两个旧步骤保留但已停用（见下方标注）。
    /// </summary>
    public enum NeedleCleanStep
    {
        StepWait = -1,  // 空闲（未启动 / 已完成）
        Step0 = 0,      // 入口：刷新位置、未示教保护、节流判断、前置安全
        Step1,          // 擦洗气缸打开（让开，针头才能下降）
        Step2,          // 等气缸打开到位 → X/Y 去清洗位
        Step3,          // X/Y 到清洗位
        Step4,          // 等 X/Y 到位 → Z 下降
        Step5,          // Z 下降到清洗位（插入深度）
        Step6,          // 等 Z 到位 → 擦洗气缸闭合
        Step7,          // 擦洗气缸闭合（夹住针头）
        Step8,          // 等气缸闭合到位 → 开始「清洗延时」
        Step9,          // 清洗延时（HoldDelayS）
        Step10,         // 拔针：Z 抬到安全高度（擦掉针上的胶）
        Step11,         // 等 Z 抬到位（拔针完成）+ 稳定等待
        Step12,         // 擦洗气缸打开（松开针头）
        Step13,         // 等气缸打开到位 → 启动擦洗电机
        Step14,         // 擦洗电机转动，数「擦洗信号」，够 WipeSignalCount 次停电机
        Step15,         // 等电机停稳 → 完成
        Step16,         // 【2026-11-26 停用】旧流程：擦洗块气缸缩回
        Step17,         // 【2026-11-26 停用】旧流程：等气缸缩回到位
        Step20,         // 正常结束：写结果，回 StepWait
        Step50,         // 异常收尾：停电机 + 关出胶 + 气缸打开 + Z 抬起
        Step51,         // 等 Z 抬起（有上限），回 StepWait 并返回 DoneNG
    }

    /// <summary>流程函数的返回值 —— 调用方（工位状态机）靠它推进自己的步骤。</summary>
    public enum NeedleCleanResult
    {
        Wait = 0,   // 未启动（步骤对象在 StepWait）
        Running,    // 执行中，本拍不要做别的动作
        DoneOK,     // 本次清洗完成且正常 → 工位继续后续步骤
        DoneNG,     // 本次清洗异常结束（报警已发）→ 工位按 NG 处理
        Skip,       // 按"每 N 个产品洗一次"策略，本次不洗 → 工位直接继续
    }

    #endregion

    #region ================= 参数一：步骤对象（每个工位一份，保存运行状态） =================

    /// <summary>
    /// 针头清洗的步骤对象。只装"运行状态"，不装任何 IO / 位置参数。
    /// 用法：进入清洗前 Start() 一次，之后每拍把本对象传给 Logic_NeedleClean()。
    /// </summary>
    public class NeedleCleanStepObj
    {
        public string Name = "";                                        // 用于日志/调试，如 "A3擦针"

        public NeedleCleanStep Step = NeedleCleanStep.StepWait;         // 当前步骤
        //===== 2026-11-26 修改：WipeLoop / Dir 是「Y 往复擦洗」时代的计数与方向，
        //      新流程不再往复，界面也不再显示「往复计数」。字段保留（旧 ini / 旧日志还能对上），
        //      但流程里已不再使用；改由 SignalCount 记录「擦洗信号次数」。
        public int WipeLoop = 0;                                        // 【停用】已完成的往复次数（去+回算一次）
        public int Dir = 1;                                             // 【停用】Y 擦洗方向 +1 / -1

        public int SignalCount = 0;                                     // 本次已收到的「擦洗信号」次数（上升沿计数）
        public bool LastIndexOn = false;                                // 上一次扫描时擦洗信号的状态（用来找上升沿）
        public bool MotorRunning = false;                               // 擦洗电机（R 轴）是否在转（收尾时要停）

        public int RequestCount = 0;                                    // 累计"申请清洗"次数（配合 CleanEveryN）
        public bool Result = false;                                     // 上一次清洗结果
        public string ErrorMsg = "";                                    // 上一次异常原因

        /// <summary>
        /// 手动调试模式：由"针头清洗参数"界面的【一键清洗】置 true，结束时自动清 false。
        /// 该模式下：
        ///   1) 不因整机停止标志（Logic.MachineStopFlag，清料后可能残留为 true）中断流程；
        ///   2) 不受 CleanEveryN"每 N 次洗一次"策略限制，按一次就一定洗一次；
        ///   3) 自动运行中不允许启动（由界面负责拦截）。
        /// </summary>
        public bool ManualMode = false;

        // 两个定时器：StepTimer = 单步超时；ActionTimer = 动作间小延时（气缸/到位稳定/滴落）
        public TimeDelay StepTimer = new TimeDelay();
        public TimeDelay ActionTimer = new TimeDelay();

        public NeedleCleanStepObj()
        {
        }

        public NeedleCleanStepObj(string name)
        {
            Name = name;
        }

        /// <summary>空闲时启动一次（已在运行则忽略，可安全重复调用）。</summary>
        public void Start()
        {
            if (Step == NeedleCleanStep.StepWait)
                Enter(NeedleCleanStep.Step0);
        }

        /// <summary>切步骤：同时复位两个定时器（所有步骤跳转都必须走这里）。</summary>
        public void Enter(NeedleCleanStep next)
        {
            Step = next;
            StepTimer.ReSet();
            ActionTimer.ReSet();
        }

        /// <summary>复位（急停 / 回零 / 清料时调用）。</summary>
        public void Reset()
        {
            Enter(NeedleCleanStep.StepWait);
            WipeLoop = 0;
            Dir = 1;
            SignalCount = 0;            //===== 2026-11-26 新增：清「擦洗信号」计数 =====
            LastIndexOn = false;
            MotorRunning = false;
            Result = false;
            ErrorMsg = "";
            RequestCount = 0;
        }

        /// <summary>是否正在清洗中（工位状态机可据此判断"本拍是否被清洗占用"）。</summary>
        public bool Busy
        {
            get { return Step != NeedleCleanStep.StepWait; }
        }
    }

    #endregion

    #region ================= 参数二：参数对象（IO + 机械位置 + 工艺参数） =================

    /// <summary>
    /// 针头清洗参数对象：把一台擦针机构"是什么、在哪、怎么动"全部描述清楚。
    /// 三个工位各由 CreateA3() / CreateA6() / CreateB6() 生成，流程函数完全不关心是哪个工位。
    /// </summary>
    public class NeedleCleanPara
    {
        //-----------------------------------------------------------------------------------
        // 1. 标识
        //-----------------------------------------------------------------------------------
        public string Name = "针头清洗";
        public NeedleCleanStation Station = NeedleCleanStation.None;

        //-----------------------------------------------------------------------------------
        // 2. 机械轴（针头所在的三轴 + 擦洗换面 R 轴）
        //-----------------------------------------------------------------------------------
        public YKAxis AxisX;        // 针头横向定位轴
        public YKAxis AxisY;        // 针头纵向（擦洗往复）轴
        public YKAxis AxisZ;        // 针头升降轴（下降 = 插入擦洗块）
        public YKAxis AxisR;        // 擦洗电机 / 卷布轴：转起来把用过的擦洗布卷走（可为 null，没有这个机构）

        //-----------------------------------------------------------------------------------
        // 3. IO
        //-----------------------------------------------------------------------------------
        public DoubleOutPutCylOpe WipeCyl;      // 擦洗块气缸：伸出 = 擦洗块进到针头正下方；缩回 = 让开
        public YKOutput OutDispenseStart;       // 涂脂/点胶开始输出（清洗全过程强制关闭，防漏胶）
        public YKInput InWipeIndex;             // 擦洗计长/计数信号（可为 null，仅作提示与追溯）
        public bool UseCylSensor = true;        // 气缸是否带磁性开关；false = 只按 CylWaitS 延时判断

        //-----------------------------------------------------------------------------------
        // 4. 位置参数（mm；2026-12-28 起 CleanX/Y/Z 存 NeedlePara.ini 的 [Clean_x]，由设置页读写；SafeZ 仍同步工位 WaitZ）
        //-----------------------------------------------------------------------------------
        public double SafeZ = 0;        // 安全高度：针头完全离开擦洗块的 Z
        public double CleanX = 0;       // 清洗位 X（擦洗块中心）
        public double CleanY = 0;       // 清洗位 Y（擦洗块中心）
        public double CleanZ = 0;       // 清洗位 Z（针头插入擦洗块的深度）

        //===== 2026-11-26 修改：下面两个位置参数是「Y 往复擦洗」时代的，新流程不用了 =====
        //      现场擦洗块是固定的，靠气缸夹住针头、拔针时擦掉胶，不再左右往复，
        //      所以 WipeSpanY / SwapAngleR 界面已去掉；字段与 ini 键保留，只为兼容旧参数文件。
        public double WipeSpanY = 3;    // 【停用】擦洗往复幅度：Y 在 CleanY ± WipeSpanY 之间往返
        public double SwapAngleR = 0;   // 【停用】每次往复换布角度（度）；0 = 机构没有换面轴

        //-----------------------------------------------------------------------------------
        // 5. 工艺参数
        //-----------------------------------------------------------------------------------
        public int WipeTimes = 3;           // 【停用】往复次数（1 次 = 去 + 回）；新流程不再是往复
        public double CylWaitS = 0.3;       // 气缸动作后等待稳定时间（秒）
        public double InPosWaitS = 0.1;     // 轴到位后等待稳定时间（秒）
        public double DropWaitS = 0.2;      // 【停用】旧「抬针后残胶滴落等待」；新流程用 InPosWaitS
        public double StepTimeoutS = 15;    // 单步超时（秒）
        public int CleanEveryN = 1;         // 每 N 次申请清洗，实际洗 1 次（1 = 每次申请都洗）
        public bool CheckPosTaught = true;  // true = CleanX/Y/Z 全为 0 视为未示教，拒绝动作（防撞针）

        //===== 2026-11-26 新增：现场真实的三个工艺参数（详见文件顶部说明）=====
        /// <summary>清洗延时（秒）：气缸闭合夹住针头后停多久再拔针（停得久胶软化得多）。</summary>
        public double HoldDelayS = 1.0;

        /// <summary>
        /// 擦洗信号次数：擦洗电机（R 轴）转起来后，每来一个「擦洗计长信号」算 1 次，
        /// 够这个次数就停电机。次数越多，布卷走的距离越远 —— 目的就是把粘胶的那一段卷走。
        /// 0 = 不转电机（只做夹-拔的动作）。
        /// </summary>
        public int WipeSignalCount = 3;

        /// <summary>擦洗电机速度（R 轴速度运动的速度值，单位跟随轴：R 轴一般是 度/秒）。</summary>
        public double WipeMotorSpeed = 20;

        /// <summary>
        /// 擦洗电机反转。false（默认）= 速度运动走正向；true = 走负向。
        /// 现场电机接线 / 驱动器极性反了，布就会往反方向卷（越洗越脏、甚至把布扯断），
        /// 这种情况下勾上即可，不用改线、也不用把速度填成负数（负数会被当无效速度）。
        /// </summary>
        public bool WipeMotorReverse = false;

        /// <summary>
        /// 气缸开合取反。false（默认）= 动点(伸出) 是「闭合」、原点(缩回) 是「打开」；
        /// true = 反过来（动点是「打开」）。
        /// 气缸只有两个位置，现场接反了机器就会「该松的时候夹住」，所以做成可改的参数，
        /// 调试时先单点气缸确认方向，再跑一键清洗。
        /// </summary>
        public bool CylReverse = false;

        //-----------------------------------------------------------------------------------
        // 位置刷新：只同步工位的等待高度 WaitZ（安全高度）
        //===== 2026-12-28 修改：清洗坐标 CleanX/Y/Z 已存进本参数对象（NeedlePara.ini [Clean_x]），不再从工位类取
        //      （工位类 A3GluePos/A6GreasePos/B6GreasePos 里的 CleanNeedleX/Y/Z 已删除；旧说明保留在下面注释里）=====
        // 旧说明：位置刷新：把"工位示教参数"里的清洗坐标取过来；在参数界面改了清洗位置，流程立刻生效，不会用到旧值
        //-----------------------------------------------------------------------------------
        public void RefreshPos()
        {
            switch (Station)
            {
                case NeedleCleanStation.A3:
                    SafeZ = AStaionPos.A3Glue.WaitZ;          // A3 的 Z 以 0 为最高位（见 HomeA3）
                    //CleanX = AStaionPos.A3Glue.CleanNeedleX;
                    //CleanY = AStaionPos.A3Glue.CleanNeedleY;
                    //CleanZ = AStaionPos.A3Glue.CleanNeedleZ;
                    break;

                case NeedleCleanStation.A6:
                    SafeZ = AStaionPos.A6Grease.WaitZ;
                    //CleanX = AStaionPos.A6Grease.CleanNeedleX;
                    //CleanY = AStaionPos.A6Grease.CleanNeedleY;
                    //CleanZ = AStaionPos.A6Grease.CleanNeedleZ;
                    break;

                case NeedleCleanStation.B6:
                    SafeZ = BStaionPos.B6Grease.WaitZ;
                    //CleanX = BStaionPos.B6Grease.CleanNeedleX;
                    //CleanY = BStaionPos.B6Grease.CleanNeedleY;
                    //CleanZ = BStaionPos.B6Grease.CleanNeedleZ;
                    break;
            }
        }

        //-----------------------------------------------------------------------------------
        // 三个工位的参数对象工厂（轴 / 气缸 / IO 全部在这里绑定，流程函数里没有一处工位判断）
        //-----------------------------------------------------------------------------------
        public static NeedleCleanPara CreateA3()
        {
            NeedleCleanPara p = new NeedleCleanPara();
            p.Name = "A3下层涂脂针清洗";
            p.Station = NeedleCleanStation.A3;
            p.AxisX = MainData.LeftDownGreaseX;
            p.AxisY = MainData.LeftDownGreaseY;
            p.AxisZ = MainData.LeftDownGreaseZ;
            p.AxisR = MainData.LeftDownWipeR;
            p.WipeCyl = MainData.DCyl_左下层擦脂;
            p.OutDispenseStart = MainData.Output_左下层涂脂开始;
            p.InWipeIndex = MainData.Input_左下层擦脂计长;
            p.RefreshPos();
            return p;
        }

        public static NeedleCleanPara CreateA6()
        {
            NeedleCleanPara p = new NeedleCleanPara();
            p.Name = "A6上层涂脂针清洗";
            p.Station = NeedleCleanStation.A6;
            p.AxisX = MainData.LeftUpGreaseX;
            p.AxisY = MainData.LeftUpGreaseY;
            p.AxisZ = MainData.LeftUpGreaseZ;
            p.AxisR = MainData.LeftUpWipeR;
            p.WipeCyl = MainData.DCyl_左上层擦脂;
            p.OutDispenseStart = MainData.Output_左上层涂脂开始;
            p.InWipeIndex = MainData.Input_左上层擦脂计长;
            p.RefreshPos();
            return p;
        }

        public static NeedleCleanPara CreateB6()
        {
            NeedleCleanPara p = new NeedleCleanPara();
            p.Name = "B6点胶针清洗";
            p.Station = NeedleCleanStation.B6;
            p.AxisX = MainData.RightGlueX;
            p.AxisY = MainData.RightGlueY;
            p.AxisZ = MainData.RightGlueZ;
            p.AxisR = MainData.RightWipeR;
            p.WipeCyl = MainData.DCyl_右擦胶;
            p.OutDispenseStart = MainData.Output_右点胶开始;
            p.InWipeIndex = MainData.Input_右擦胶计长;
            p.RefreshPos();
            return p;
        }
    }

    #endregion
}
