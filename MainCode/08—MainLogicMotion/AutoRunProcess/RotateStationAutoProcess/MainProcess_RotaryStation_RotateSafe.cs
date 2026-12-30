using System;
using System.Text;
using MotionCardDll.YK;
using Tool;

namespace AttachMachine
{
    public static partial class MainProcess
    {
        // ============================================================================================
        //  转盘转动安全联锁（每个工位一个"能不能让转盘转"的判断 + 一个总判断）
        // ============================================================================================
        //  背景：A/B 两个转盘下面，每个穴位都有"打开穴位"的气缸；工位上方还有 Z 轴（取放 / 压装 / 点胶）。
        //        转盘转动时，只要有一个穴位气缸没退回、或某根 Z 轴没抬到安全位，就会撞机构。
        //
        //  判定分两层，职责不要混：
        //      ① 12 个工位状态机全部空闲        —— AllStationsIdle()，已有，不改
        //      ② 每个工位的穴位气缸 / Z 轴在安全位 —— 本文件，新增
        //
        //  调用点：Logic_AutoTakt() → case AutoTaktStep.Step3_IndexTables，
        //          在发 MoveRelPosBaseAuto(45) 之前判断；不安全就原地等待、不发转动指令，
        //          超过 TD_RotateSafeTimeout(默认 3s) 写日志 + 低等级报警，避免设备静默干等。
        //
        //  ★ 判据统一为两条（现场标定后自动生效，不用改代码）：
        //      ① 气缸：CheckCylinderStsO() —— 原点感应 ON 且动点感应 OFF，也就是"原位/退回"。
        //              图上各工位凡是画了气缸的部位，都必须停在原点，DD 马达才允许转。
        //      ② Z 轴：m_bNormalStop 且当前位置 ≈ 本工位参数里的 WaitZ（抬起等待位），
        //              偏差允许 RotateSafeZTol(默认 0.5mm)。Z 轴停在别处=可能压在转盘扫掠面内。
        //
        //  ★ 只写"物理安全位"，不要写"本工位做完了没"—— 那是 AllStationsIdle() 的事。
        //    两件事混在一起，会出现"某工位跳步导致转盘永远不转"的死锁，很难查。
        //
        //  ★ 下面每个函数里的气缸名字，就是图上的标签；括号里标了代码中的对象名，方便对照。
        // ============================================================================================

        #region ================= 联锁用的定时器 / 诊断信息 =================

        /// <summary>
        /// 安全联锁超时：某工位一直回不到安全位时用来报警，避免设备静默停住。
        /// 在 Step3 判断安全通过后 ReSet()，累计到 3s 仍未通过就报。
        /// </summary>
        public static TimeDelay TD_RotateSafeTimeout = new TimeDelay();

        /// <summary>
        /// 上一次判断中"尚未回到安全位"的工位清单（空串 = 全部安全）。
        /// 只用于日志 / 界面显示，不参与逻辑判断。
        /// </summary>
        public static string RotateUnsafeStations = "";

        /// <summary>
        /// 上一次判断中"具体哪个气缸 / 哪根 Z 轴没回安全位"的明细（空串 = 全部安全）。
        /// 只用于日志 / 界面显示，不参与逻辑判断。
        /// 例："左组装松夹气缸 左组装Z"——现场一眼能看出该去捅哪个阀、抬哪根轴。
        /// </summary>
        public static string RotateUnsafeDetail { get { return DetailBuf.ToString().Trim(); } }

        /// <summary>
        /// Z 轴"在安全位"的允许偏差(mm)。编码器读数与示教值不可能完全相同，必须留窗口，
        /// 否则转盘永远等不到"到位"。太大则失去保护意义，0.5mm 对 100W 伺服步距够用。
        /// </summary>
        public static double RotateSafeZTol = 0.5;

        /// <summary>
        /// Z 轴安全位检查开关。现场首次示教 WaitZ 参数时可临时置 false 让设备先能转，
        /// 标定完成后必须置回 true（否则 Z 轴压在转盘上也会放行 —— 这是会撞机的）。
        /// 气缸的原点判断不受此开关影响，始终生效。
        /// </summary>
        public static bool RotateSafeZCheck = true;

        /// <summary>
        /// 明细缓冲。只在"不安全"时才写入，全部安全时零分配。
        /// <para>★ 必须是 [ThreadStatic]：逻辑线程（Step3 联锁）和界面线程（底部工位状态条）
        /// 都会调用同一批 CanRotate_*，共用一个 StringBuilder 会互相清空/写乱（StringBuilder 非线程安全）。</para>
        /// </summary>
        [ThreadStatic]
        private static StringBuilder _sbRotateUnsafeDetail;

        /// <summary>取本线程的明细缓冲（懒建，避免静态构造期分配）。</summary>
        private static StringBuilder DetailBuf
        {
            get
            {
                if (_sbRotateUnsafeDetail == null) _sbRotateUnsafeDetail = new StringBuilder(128);
                return _sbRotateUnsafeDetail;
            }
        }

        /// <summary>记一个没回安全位的对象名（限长，防止异常工况下无限拼接）。</summary>
        private static void MarkUnsafe(string strObjectName)
        {
            StringBuilder sb = DetailBuf;
            if (sb.Length < 200) sb.Append(strObjectName).Append(' ');
        }

        /// <summary>
        /// 双作用气缸是否在原点（原位）。
        /// <para>原点/动点两个感应都要看：只有"原点 ON 且动点 OFF"才算真的退到位，
        /// 动作过程中两个都灭也算不安全（半途卡住正是在这里暴露）。</para>
        /// <para>UseInputO=false 的气缸（没装原点感应）退化为"动点未吸合即视为安全"。</para>
        /// </summary>
        public static bool CylSafe(DoubleOutPutCylOpe cyl, string strShowName)
        {
            if (cyl == null) return true;                      
            //bool bHome = cyl.UseInputO
            //           ? (cyl.InputO.Value && !cyl.InputM.Value)
            //           : !cyl.InputM.Value;

            bool IsSafe = cyl.InputO.Value && !cyl.InputM.Value;
            if (!IsSafe) MarkUnsafe(strShowName);
            return IsSafe;
        }

        /// <summary>
        /// Z 轴是否已抬到安全（等待）位：已停稳 且 当前位置在 WaitZ 附近。
        /// <para>不判"轴动过没有" —— 那是状态机的事；这里只判"此刻是否压着转盘"。</para>
        /// <para>位置取 <see cref="YKAxis.m_NowPosMm"/>（每个扫描周期 AxisIOStatusCheck 刷新的缓存值），
        /// 不调 GetCurrentPos() 直读卡 —— 底部状态条也在界面线程调本函数，直读卡会和逻辑线程抢 SDK。</para>
        /// </summary>
        public static bool ZAxisSafe(YKAxis axis, double dWaitZ, string strShowName)
        {
            if (axis == null) return true;
            if (!RotateSafeZCheck) return true;                 //标定期临时放行
            bool bSafe = axis.m_bNormalStop
                      && Math.Abs(axis.m_NowPosMm - dWaitZ) <= RotateSafeZTol;
            if (!bSafe) MarkUnsafe(strShowName);
            return bSafe;
        }

        /// <summary>
        /// 上一次已经报过警的工位清单 —— 只为去抖：同一批工位一直卡着时只报一条日志、只挂一次报警，
        /// 不会每 3 秒刷一遍。恢复安全后自动清空，下次再卡会重新报。
        /// </summary>
        private static string _strRotateAlarmedStations = "";

        #endregion

        #region ================= A 转盘：5 个工位 =================

        /// <summary>
        /// A1 上料工位（图上：左上料松夹气缸 / 左搬运Z1~Z4）。
        /// <para>本工位涉及的轴：LeftCarryX / LeftCarryY / LeftCarryZ1~Z4 / LeftCarryGripper / LeftCarryGripperR / LeftCarryR3 / LeftCarryR4 / LeftScanX / LeftScanY</para>
        /// <returns>true = 不妨碍转盘转动</returns>
        /// </summary>
        public static bool CanRotate_A1Load()
        {
            bool bSafe = true;

            // 上料松夹气缸（左组装夹紧）——必须回到"松开"原点，爪子才不伸在穴位上方
            bSafe &= CylSafe(MainData.DCyl_左上料松夹, "左上料松夹气缸");
            //// 搬运 Z1~Z4 必须停在各自的等待位（抬起）
            //bSafe &= ZAxisSafe(MainData.LeftCarryZ1, 0, "左搬运Z1");                       //外壳吸头：原位 0
            //bSafe &= ZAxisSafe(MainData.LeftCarryZ2, AStaionPos.GripLeftWaitZ, "左搬运Z2"); //夹爪
            //bSafe &= ZAxisSafe(MainData.LeftCarryZ3, AStaionPos.G2TipWaitZ, "左搬运Z3");    //G2 镜头吸头
            //bSafe &= ZAxisSafe(MainData.LeftCarryZ4, AStaionPos.LensTipWaitZ, "左搬运Z4");  //镜片吸头

            return bSafe;
        }

        /// <summary>
        /// A3 涂脂工位（图上：左下层擦脂气缸 / 左下层涂脂Z轴33）。
        /// <para>本工位涉及的轴：LeftDownGreaseX / LeftDownGreaseY / LeftDownGreaseZ / LeftDownWipeR</para>
        /// </summary>
        public static bool CanRotate_A3Glue()
        {
            bool bSafe = true;
            // 左下层擦脂气缸（缩回/伸出）——必须缩回原点，擦脂块才退离穴位
            bSafe &= CylSafe(MainData.DCyl_左下层擦脂, "左下层擦脂气缸");
            // 涂脂 Z 轴必须抬到等待位，针头才不在转盘扫掠面内
            bSafe &= ZAxisSafe(MainData.LeftDownGreaseZ, AStaionPos.A3Glue.WaitZ, "左下层涂脂Z")||Memory.TempMeasureHeigh;

            return bSafe;
        }

        /// <summary>
        /// A4 装珠工位（图上：左供珠上气缸3 / 左供珠下气缸3 / 左装珠Z轴原点）。
        /// <para>本工位涉及的轴：LeftBallX / LeftBallZ</para>
        /// </summary>
        public static bool CanRotate_A4Ball()
        {
            bool bSafe = true;
            // 左供珠上下气缸（下降/上升）——必须回到"下降"原点，供珠嘴才不伸进穴位
            //bSafe &= CylSafe(MainData.DCyl_左供珠上下, "左供珠上下气缸");
            // 装珠 Z 轴必须抬到等待位
            bSafe &= ZAxisSafe(MainData.LeftBallZ, AStaionPos.A4Ball.WaitZ, "左装珠Z");

            return bSafe;
        }

        /// <summary>
        /// A5 组装工位（G2 镜头组装；图上：左组装松夹气缸 / 左组装旋转气缸 / 左组装Z轴36）。
        /// <para>本工位涉及的轴：LeftAssembleX / LeftAssembleY / LeftAssembleZ</para>
        /// </summary>
        public static bool CanRotate_A5Lens()
        {
            bool bSafe = true;

            // 左组装松夹气缸（松开/夹紧）与左组装旋转气缸（正转/反转）都必须回原点
            bSafe &= CylSafe(MainData.DCyl_左组装松夹, "左组装松夹气缸");

            bSafe &= CylSafe(MainData.DCyl_左组装旋转, "左组装旋转气缸");
           // bSafe &= MainData.DCyl_左组装旋转.CheckCylinderStsM();

            // 压装 Z 轴必须抬到等待位
            bSafe &= ZAxisSafe(MainData.LeftAssembleZ, AStaionPos.A5Lens.WaitZ, "左组装Z");

            return bSafe;
        }

        /// <summary>
        /// A6 涂脂工位（图上：左上层擦脂气缸 / 左上层涂脂Z轴）。
        /// <para>本工位涉及的轴：LeftUpGreaseX / LeftUpGreaseY / LeftUpGreaseZ / LeftUpWipeR</para>
        /// </summary>
        public static bool CanRotate_A6Grease()
        {
            bool bSafe = true;
            // 左上层擦脂气缸（缩回/伸出）——必须缩回原点
            bSafe &= CylSafe(MainData.DCyl_左上层擦脂, "左上层擦脂气缸");
            // 涂脂 Z 轴必须抬到等待位，针头才不在转盘扫掠面内
            bSafe &= ZAxisSafe(MainData.LeftUpGreaseZ, AStaionPos.A6Grease.WaitZ, "左上层涂脂Z");

            return bSafe;
        }

        #endregion

        #region ================= B 转盘：7 个工位 =================

        /// <summary>
        /// B1 上下料工位（图上：右上下料松夹气缸5 / 右搬运Z1~Z4）。
        /// <para>本工位涉及的轴：RightCarryX / RightCarryY / RightCarryZ1~Z4 / RightCarryGripper / RightCarryGripperR / RightCarryR1 / RightCarryR3 / RightScanX / RightScanY</para>
        /// </summary>
        public static bool CanRotate_B1LoadUnload()
        {
            bool bSafe = true;

            // 右上下料松夹气缸（松开/夹紧）——必须回到"松开"原点
            bSafe &= CylSafe(MainData.DCyl_右上下料松夹, "右上下料松夹气缸");

            //// 搬运 Z1~Z4 必须停在各自的等待位（抬起）
            //bSafe &= ZAxisSafe(MainData.RightCarryZ1, 0, "右搬运Z1");                        //正面吸头：原位 0
            //bSafe &= ZAxisSafe(MainData.RightCarryZ2, BStaionPos.GripWaitZ, "右搬运Z2");      //夹爪
            //bSafe &= ZAxisSafe(MainData.RightCarryZ3, BStaionPos.CapTipWaitZ, "右搬运Z3");    //后盖吸头
            //bSafe &= ZAxisSafe(MainData.RightCarryZ4, 0, "右搬运Z4");                         //B1 流程里不动，驻留原位 0

            return bSafe;
        }

        /// <summary>
        /// B2 翻转工位（图上：右后盖翻转松夹 / 进退 / 上下 / 旋转气缸 / 右后盖翻转Z轴）。
        /// <para>本工位涉及的轴：RightBackCoverFlipZ</para>
        /// </summary>
        public static bool CanRotate_B2Flip()
        {
            bool bSafe = true;

            // 翻转头的四个气缸全部回原点：松夹=松开、进退回缩、上下=下降、旋转=正转
            bSafe &= CylSafe(MainData.DCyl_右后盖翻转松夹, "右后盖翻转松夹气缸");
            bSafe &= CylSafe(MainData.DCyl_右后盖翻转进退, "右后盖翻转进退气缸");
            bSafe &= CylSafe(MainData.DCyl_右后盖翻转上下, "右后盖翻转上下气缸");
            bSafe &= CylSafe(MainData.DCyl_右后盖翻转旋转, "右后盖翻转旋转气缸");

            // 翻转 Z 轴必须抬到等待位
            bSafe &= ZAxisSafe(MainData.RightBackCoverFlipZ, BStaionPos.B2Filp.WaitZ, "右后盖翻转Z");

            return bSafe;
        }

        /// <summary>
        /// B4 装珠工位（图上：右取珠散珠气缸2 / 52、右装珠Z轴）。
        /// <para>本工位涉及的轴：RightBallX / RightBallZ</para>
        /// </summary>
        public static bool CanRotate_B4Ball()
        {
            bool bSafe = true;

            // 右供珠上下气缸（下降/上升）——必须回到"下降"原点
            // bSafe &= CylSafe(MainData.DCyl_右供珠上下, "右供珠上下气缸");
            // 装珠 Z 轴必须抬到等待位
            bSafe &= ZAxisSafe(MainData.RightBallZ, BStaionPos.B4Ball.WaitZ, "右装珠Z");

            return bSafe;
        }

        /// <summary>
        /// B5 组装工位（底盖组装；图上：右组装松夹气缸22 / 右组装后盖松夹气缸 / 右组装升降(顶升)气缸24）。
        /// <para>本工位涉及的轴：RightAssembleX / RightAssembleY / RightAssembleZ / RightAssembleR</para>
        /// </summary>
        public static bool CanRotate_B5Assembly()
        {
            bool bSafe = true;

            // 压紧、后盖夹紧、顶升三个气缸全部回原点（顶升原点=下降，夹具才脱离穴位）
            bSafe &= CylSafe(MainData.DCyl_右组装松夹, "右组装松夹气缸");
            bSafe &= CylSafe(MainData.DCyl_右组装顶升, "右组装顶升气缸");
            bSafe &= CylSafe(MainData.DCyl_右组装后盖松夹, "右组装后盖松夹气缸");

            // 压装 Z 轴必须抬到等待位
            bSafe &= ZAxisSafe(MainData.RightAssembleZ, BStaionPos.B5Assembly.WaitZ, "右组装Z");

            return bSafe;
        }

        /// <summary>
        /// B6 点胶工位（图上：右擦珠(擦胶)气缸29 / 右点胶Z轴）。
        /// <para>本工位涉及的轴：RightGlueX / RightGlueY / RightGlueZ / RightWipeR</para>
        /// </summary>
        public static bool CanRotate_B6Grease()
        {
            bool bSafe = true;

            // 右擦胶气缸（缩回/伸出）——必须缩回原点，擦胶块才退离穴位
            bSafe &= CylSafe(MainData.DCyl_右擦胶, "右擦胶气缸");

            // 点胶 Z 轴必须抬到等待位，针头才不在转盘扫掠面内
            bSafe &= ZAxisSafe(MainData.RightGlueZ, BStaionPos.B6Grease.WaitZ, "右点胶Z") || Memory.TempMeasureHeigh;

            return bSafe;
        }

        /// <summary>
        /// B7 固化工位（图上：右固化松夹气缸 / 右固化下降(顶升)气缸23 / 右固化检验进退气缸28）。
        /// <para>本工位无运动轴（只做驻留计时 + UV），全部靠气缸退出转盘扫掠面。</para>
        /// </summary>
        public static bool CanRotate_B7Baking()
        {
            bool bSafe = true;

            // 固化夹具松开、顶升下降、检验头缩回 —— 三处都必须回原点
            bSafe &= CylSafe(MainData.DCyl_右固化松夹, "右固化松夹气缸");
            bSafe &= CylSafe(MainData.DCyl_右固化顶升, "右固化顶升气缸");
            bSafe &= CylSafe(MainData.DCyl_右固化检验进退, "右固化检验进退气缸");

            return bSafe;
        }

        /// <summary>
        /// B8 翻转工位（图上：右半成品翻转松夹气缸 / 右半成品翻转Z轴54）。
        /// <para>本工位涉及的轴：RightSemiFlipX / RightSemiFlipY / RightSemiFlipZ / RightSemiFlipGripper / RightSemiFlipGripperR</para>
        /// </summary>
        public static bool CanRotate_B8Flip()
        {
            bool bSafe = true;

            // 半成品翻转松夹气缸（松开/夹紧）——必须回到"松开"原点
            bSafe &= CylSafe(MainData.DCyl_右半成品翻转松夹, "右半成品翻转松夹气缸");
            // 翻转 Z 轴必须抬到等待位
            bSafe &= ZAxisSafe(MainData.RightSemiFlipZ, BStaionPos.B8Filp.WaitZ, "右半成品翻转Z");

            return bSafe;
        }

        #endregion

        #region ================= 交接机（A7 ↔ B3 之间）=================

        /// <summary>
        /// A7 → B3 交接机（图上：左搬右上下气缸 / 左搬右松夹气缸 / 右接左松夹气缸）。
        /// <para>夹着产品时转盘绝对不能动。</para>
        /// <para>第一步是流程闸门（正常流程在 Step2 已经等到交接机回 StepWait 才进 Step3，
        /// 这里只是防止异常分支下交接机还没退就转盘）；第二步才是物理安全位。</para>
        /// </summary>
        public static bool CanRotate_AToBHandOff()
        {
            bool bSafe = (g_AutoAtoBFeedStep == AutoAtoBFeedStep.StepWait);

            // 交接臂上下（下降/上升）与两端夹爪都必须回原点：夹爪松开、手臂下降退出
            bSafe &= CylSafe(MainData.DCyl_左搬右上下, "左搬右上下气缸");
            bSafe &= CylSafe(MainData.DCyl_左搬右松夹, "左搬右松夹气缸");
            bSafe &= CylSafe(MainData.DCyl_右接左松夹, "右接左松夹气缸");

            return bSafe;
        }

        #endregion

        #region ================= 转盘本体（穴位气缸总控 / 气压 / 锁定）=================

        /// <summary>
        /// A 转盘本体：转盘下面"打开穴位"的气缸总控是否安全、气压是否正常。
        /// <para>8 个穴位气缸若由转盘集中控制（一个阀管全部 / 有总到位信号），判在这里；
        /// 若每个工位各管自己那一个，就判在对应的 CanRotate_Ax 里（当前实现就是这种）。</para>
        /// </summary>
        public static bool CanRotate_TableAHardware()
        {
            // 主气压必须正常：气压掉了，气缸"退回"可能只是没气，感应会骗人。
            bool bSafe = MainData.Input_主压力OK检知.Value;
            if (!bSafe) MarkUnsafe("主气压NG");

            // 转盘 DD 轴自身必须已停稳（否则两拍指令叠加会丢步/报警）
            bSafe &= MainData.LeftTurntableR.m_bStop;
            if (!MainData.LeftTurntableR.m_bStop) MarkUnsafe("左转盘未停止");

            return bSafe;
        }

        /// <summary>
        /// B 转盘本体：转盘下面"打开穴位"的气缸总控是否安全、气压是否正常。
        /// </summary>
        public static bool CanRotate_TableBHardware()
        {
            bool bSafe = MainData.Input_主压力OK检知.Value;
            if (!bSafe) MarkUnsafe("主气压NG");

            bSafe &= MainData.RightTurntableR.m_bStop;
            if (!MainData.RightTurntableR.m_bStop) MarkUnsafe("右转盘未停止");

            return bSafe;
        }

        #endregion

        #region ================= 总判断（任务分配流程里调用这一个）=================

        /// <summary>A 转盘是否可以转动（转盘本体 + A1/A3/A4/A5/A6 五个工位全部安全）。</summary>
        public static bool TableACanRotate()
        {
            return CanRotate_TableAHardware()
                && CanRotate_A1Load()
                && CanRotate_A3Glue()
                && CanRotate_A4Ball()
                && CanRotate_A5Lens()
                && CanRotate_A6Grease();
        }

        /// <summary>B 转盘是否可以转动（转盘本体 + B1/B2/B4/B5/B6/B7/B8 七个工位全部安全）。</summary>
        public static bool TableBCanRotate()
        {
            return CanRotate_TableBHardware()
                && CanRotate_B1LoadUnload()
                && CanRotate_B2Flip()
                && CanRotate_B4Ball()
                && CanRotate_B5Assembly()
                && CanRotate_B6Grease()
                && CanRotate_B7Baking()
                && CanRotate_B8Flip();
        }

        /// <summary>
        /// 转盘转动总联锁：12 个工位 + 交接机全部安全才返回 true。
        /// <para>不安全时把责任工位写进 RotateUnsafeStations、把具体气缸/轴写进 RotateUnsafeDetail，
        /// 日志里能直接看到是哪台卡着、该去动哪个气缸。</para>
        /// <para>本方法不修改任何设备状态，可安全地在每个扫描周期调用。</para>
        /// </summary>
        public static bool TablesCanRotate()
        {
            DetailBuf.Length = 0;                      // 每个周期重新收集明细

            // 全部安全时这里一次字符串分配都不会发生，开销可忽略
            string strUnsafe = "";
            if (!CanRotate_TableAHardware()) strUnsafe += "A转盘本体 ";
            if (!CanRotate_TableBHardware()) strUnsafe += "B转盘本体 ";

            if (!CanRotate_A1Load()) strUnsafe += "A1上料 ";
            if (!CanRotate_A3Glue()) strUnsafe += "A3涂脂 ";
            if (!CanRotate_A4Ball()) strUnsafe += "A4装珠 ";
            if (!CanRotate_A5Lens()) strUnsafe += "A5组装 ";
            if (!CanRotate_A6Grease()) strUnsafe += "A6涂脂 ";

            if (!CanRotate_B1LoadUnload()) strUnsafe += "B1上下料 ";
            if (!CanRotate_B2Flip()) strUnsafe += "B2翻转 ";
            if (!CanRotate_B4Ball()) strUnsafe += "B4装珠 ";
            if (!CanRotate_B5Assembly()) strUnsafe += "B5组装 ";
            if (!CanRotate_B6Grease()) strUnsafe += "B6涂胶 ";
            if (!CanRotate_B7Baking()) strUnsafe += "B7固化 ";
            if (!CanRotate_B8Flip()) strUnsafe += "B8翻转 ";

            if (!CanRotate_AToBHandOff()) strUnsafe += "A→B交接 ";

            RotateUnsafeStations = strUnsafe.Trim();
            return RotateUnsafeStations.Length == 0;
        }

        #endregion

        #region ================= 界面用：底部状态条的工位安全灯 =================

        /// <summary>底部状态条上显示的工位数量（与 StationSafeNames、界面上的标签一一对应，勿单独改顺序）。</summary>
        public const int StationSafeCount = 13;

        /// <summary>工位简称：顺序与 GetStationSafeFlags() 的返回值严格对应。</summary>
        public static readonly string[] StationSafeNames = new string[]
        {
            "A1", "A3", "A4", "A5", "A6",
            "B1", "B2", "B4", "B5", "B6", "B7", "B8",
            "交接"
        };

        /// <summary>
        /// 取 13 个工位"此刻是否在安全位"的数组，仅供界面显示（主定时器 200ms 调一次）。
        /// <para>判据与转盘联锁完全同一套（就是调用这些 CanRotate_*），所以界面全绿 ⇔ 允许转动。</para>
        /// <para>★ 只读：不改设备状态、不写 RotateUnsafeStations；明细写进本线程缓冲（[ThreadStatic]），
        /// 逻辑线程的报警明细不会被界面刷新冲掉。</para>
        /// <para>★ 界面线程调用时不要改成 TablesCanRotate()：那个会覆盖逻辑线程的 RotateUnsafeStations 诊断信息。</para>
        /// </summary>
        public static bool[] GetStationSafeFlags()
        {
            bool[] arrSafe = new bool[StationSafeCount];

            arrSafe[0] = CanRotate_A1Load();
            arrSafe[1] = CanRotate_A3Glue();
            arrSafe[2] = CanRotate_A4Ball();
            arrSafe[3] = CanRotate_A5Lens();
            arrSafe[4] = CanRotate_A6Grease();

            arrSafe[5] = CanRotate_B1LoadUnload();
            arrSafe[6] = CanRotate_B2Flip();
            arrSafe[7] = CanRotate_B4Ball();
            arrSafe[8] = CanRotate_B5Assembly();
            arrSafe[9] = CanRotate_B6Grease();
            arrSafe[10] = CanRotate_B7Baking();
            arrSafe[11] = CanRotate_B8Flip();

            arrSafe[12] = CanRotate_AToBHandOff();

            return arrSafe;
        }

        #endregion



    }







}
