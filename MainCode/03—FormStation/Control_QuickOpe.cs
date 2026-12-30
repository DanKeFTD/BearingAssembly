using MotionCardDll.YK;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// 「快捷操作」页（与“气缸操作”同级的页签）：把常用手动动作封装成卡片按钮，按工位区分：
    ///   左工位（A 转盘 · 上料）：上料三个吸嘴的下相机拍照位 + 各工位等待位/安全高度
    ///   右工位（B 转盘 · 下料）：下料三个吸嘴的下相机拍照位 + 各工位等待位/安全高度
    ///
    /// 一、上下料吸嘴 · 下相机拍照位（每侧 3 个吸头各一个按钮）：
    ///   弹窗确认后按自动流程顺序运动（手动速度）：
    ///     ① 先把该吸头 Z 抬到示教等待高度（已高于等待高度就不动）
    ///     ② 与自动流程同一个放行条件：三个吸头 Z 都高于各自安全高度（MainProcess.CanLeftCarryAutoRun / CanRightCarryAutoRun）
    ///     ③ X / Y / R 到拍照位（下料 G3 按自动流程分两步：先 X，再 Y + R；其余同时下发）
    ///     ④ Z 下到拍照高度
    ///   位置来源：X/Y = 旋转中心页 C_RotateCenter.RPhototX/Y（每吸头一份，运行期现读）；
    ///             Z/R = PickPutPara.ini：上料 [APickPutPara] FeedDownPhotoZ/R[1..3]，
    ///                                    下料 [BPickPutPara] UnFeedDownPhotoZ/R[1..3]。
    ///   下标 0~2：上料 = 1号夹爪(外壳) / 2号G2吸头 / 3号G3吸头；下料 = 1号G3吸头 / 2号成品夹爪 / 3号底盖吸嘴。
    ///
    /// 二、各工位等待位 / 安全高度（Z 轴一键回位）：
    ///   A1/B1 搬运三个吸头分别回示教等待高度、安全高度（A/B 转盘公共参数页）；
    ///   A3/A4/A5/A6、B2/B4/B5/B6/B8 各工位 Z 轴回本工位 WaitZ。
    ///
    /// 三、各工位相机拍照位（2026-12-28 新增，A/B 两侧各 6 张卡）：
    ///   A 转盘：A3 下层涂脂 · 涂脂检测上相机（AEndCapDispenCam，LeftDownGreaseX/Y/Z → A3Glue.UpPhotoX/Y/Z，Z 先到 WaitZ）
    ///           A4 装珠 · 供料/取料复检相机（ABallFeedCheckCam，LeftBallX → A4Ball.FeedPhotoAvoidX，Z=WaitZ）
    ///           A4 装珠 · 装后检测相机（ABallPutCheckCam，LeftBallX → A4Ball.CheckPhotoX，Z=WaitZ；A4 无 CheckPhotoZ）
    ///           A5 组装镜头 · 上相机 / 下相机（AG2PutUpCam / AG2PutDownCam，LeftAssembleX/Y/Z → A5Lens.UpPhotoX/Y/Z、DownPhotoX/Y/Z）
    ///           A6 上层涂脂 · 涂脂上相机（AG2DispenseCam，LeftUpGreaseX → UpPhotoX、Y → 0、Z → UpPhotoZ）
    ///   B 转盘：B4 装珠 · 供料/取料复检相机（BBallFeedCheckCam，RightBallX → B4Ball.FeedPhotoAvoidX，Z=WaitZ）
    ///           B4 装珠 · 引导拍照相机（BBallPutCheckCam 引导，RightBallX/Z → B4Ball.GuidPhotoX/GuidPhotoZ）
    ///           B4 装珠 · 装后检测相机（BBallPutCheckCam 装后检测，RightBallX/Z → B4Ball.CheckPhotoX/CheckPhotoZ）
    ///           B5 组装底盖 · 上相机 / 下相机（BTopCapUpCam / BTopCapDownCam，RightAssembleX/Y/Z[/R] → B5Assembly.UpPhotoX/Y/Z、DownPhotoX/Y/R/Z）
    ///           B6 组装涂胶 · 涂胶上相机（BDispenseCam，RightGlueX → UpPhotoX、Y → 0、Z → UpPhotoZ）
    ///   说明：B7 固化检测（BCrueInspectCam）是固定相机、无运动轴，不做按钮；Tray 相机仍由现有「拍照 Tray 盘」卡覆盖。
    ///   动作顺序与各工位自动流程一致：Z 先到 WaitZ（已高于就不动）→ X(/Y/R) 到拍照位 → Z 下到拍照高度。
    ///
    /// 安全约定：
    ///   · 全部用「手动速度」MoveAbsPosBaseManual（电爪旋转没有手动速度，内部等于 Auto）；
    ///   · 点击先弹窗确认，默认按钮在「否」，防误触；
    ///   · 控制卡未连接 / 设备自动运行中 / 轴未回原点 / 电爪未初始化 / 轴报警 时拒绝执行；
    ///   · 同一条动作在后台线程执行，执行期间禁用全部快捷按钮，避免重叠下发。
    ///
    /// 界面骨架（页签/分组标题/卡片容器）在 Control_QuickOpe.Designer.cs；
    ///   2026-12-28 二次改版：页签拆成 3 个 —— 左工位页 / 右工位页（各工位相机拍照位 + 工位 Z 回等待位），
    ///   以及新增的「左右 Tray 盘上料」页（A1 上料 / B1 下料 三吸嘴下相机拍照位 + Tray 盘拍照 + 搬运三吸头等待/安全高度）。
    ///   2026-12-28 三次改版：按工位把「拍照 + 回待料位」合成一张工位卡 —— A3/A4/A5/A6、B2/B4/B5/B6/B8 每工位一张卡，
    ///   卡内按钮 = 该工位全部拍照位 + 一个「回待料位」（Z→该工位 WaitZ）；Tray 页每个吸嘴卡 = 到拍照位 + 回待料高度。
    //===== 2026-12-25 修改：每张卡片（Panel+标题+说明+按钮+Tray下拉+穴位数字框）都改为在设计器里静态摆好，
    //      运行时只按按钮名把快捷项定义绑上去（RegisterShortcuts），不再用代码生成控件（旧说明保留在下面注释里）=====
    //【修改前原文】卡片（标题+说明+按钮）在运行时按 BuildLeftShortcuts()/BuildRightShortcuts() 的表生成，
    //【修改前原文】以后加快捷项只需在对应表里补一行。
    /// </summary>
    public partial class Control_QuickOpe : UserControl
    {
        #region 字段 / 常量

        /// <summary>卡片固定尺寸（标题 + 说明 + 按钮三行，宽度与 Control_Cyl 卡片一致）</summary>
        private const int CardWidth = 300;
        private const int CardHeight = 92;

        /// <summary>单步绝对运动等待超时(ms)：一个行程 + 伺服停稳，给 15s</summary>
        private const int MoveTimeoutMs = 15000;

        /// <summary>到位判定容差下限：轴/电爪自带的 m_AllowDeviation 更大时用自带的</summary>
        private const double MinTol = 0.01;

        /// <summary>全部卡片按钮：执行期间统一禁用，防止连点 / 重叠下发</summary>
        private readonly List<Button> _shortcutButtons = new List<Button>();

        /// <summary>按钮控件名 → 快捷项定义（RegisterShortcuts 一次性建立；按钮/标题/Tray下拉/穴位数字框都在设计器里）</summary>
        private readonly Dictionary<string, Shortcut> _map = new Dictionary<string, Shortcut>();

        /// <summary>正在执行快捷动作（同一时间只允许一条，只在 UI 线程读写）</summary>
        private bool _busy = false;

        #endregion

        #region 构造 / 权限

        public Control_QuickOpe()
        {
            InitializeComponent();

            // 设计器里不建卡片（DesignTime 无 MainData 参数）
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;

            //===== 2026-12-25 修改：卡片控件已在设计器里静态摆好，这里只把按钮 ↔ 快捷项定义对上（旧行保留在下面注释里）=====
            //BuildShortcutCards();
            RegisterShortcuts();
            MainData.UserLogSetForm += UseLevelSetForm;
        }

        /// <summary>与「气缸操作」页同一套权限：只有设备工程师 / 管理员可操作</summary>
        public void UseLevelSetForm(int UserLevel)
        {
            this.Enabled = (UserLevel == (int)User.UserLevelEnum.EquipEngineer
                         || UserLevel == (int)User.UserLevelEnum.Manager);
        }

        private void Control_QuickOpe_Load(object sender, EventArgs e)
        {
            SetStatus("就绪（点击卡片按钮 → 弹窗确认 → 按流程顺序运动）");
        }

        #endregion

        #region 快捷项定义

        /// <summary>一条快捷动作 = 一张卡片：点击 → 前置检查 → 确认框 → 后台线程执行 Run</summary>
        private sealed class Shortcut
        {
            /// <summary>卡片标题 / 状态栏与日志里的名字</summary>
            public string Title;
            /// <summary>卡片第二行说明（做什么 / 位置来源）</summary>
            public string Desc;
            /// <summary>按钮文字</summary>
            public string ButtonText;
            /// <summary>前置检查：返回 "" 表示可以做，否则返回拒绝原因（确认框之前弹）</summary>
            public Func<string> Precheck;
            /// <summary>点击时现算确认框文字（带当前值 / 目标值，参数随时可能被示教页改，不能提前算）</summary>
            public Func<string> GetConfirm;
            /// <summary>确认通过后执行；log 用于把进度刷回状态栏。失败抛异常（消息直接给操作员看）</summary>
            public Action<Action<string>> Run;
        }

        /// <summary>动作失败/被拒绝（消息直接弹窗 + 写日志，不用堆栈）</summary>
        private sealed class ShortcutFailException : Exception
        {
            public ShortcutFailException(string message) : base(message) { }
        }

        /// <summary>
        /// R 执行器统一封装：G2/G3、下料 G3/底盖的 R 是真正的旋转轴（YKAxis）；
        /// 上料外壳夹爪、下料成品夹爪的 R 是电爪旋转（YKGripperRot，不是轴）。
        /// 两者字段/方法名一致，这里包一层，调用处不用分支。
        /// </summary>
        private sealed class RActor
        {
            private readonly YKAxis _axis;
            private readonly YKGripperRot _grip;

            private RActor(YKAxis axis, YKGripperRot grip) { _axis = axis; _grip = grip; }

            public static RActor Axis(YKAxis axis) { return new RActor(axis, null); }
            public static RActor Grip(YKGripperRot grip) { return new RActor(null, grip); }

            public bool IsGripper { get { return _grip != null; } }
            public string Name { get { return _axis != null ? _axis.m_strName : _grip.m_strName; } }
            public int Id { get { return _axis != null ? _axis.m_AxisID : _grip.m_AxisID; } }
            public double Now { get { return _axis != null ? _axis.m_NowPosMm : _grip.m_NowPosMm; } }
            public double Tol { get { return Math.Max(_axis != null ? _axis.m_AllowDeviation : _grip.m_AllowDeviation, MinTol); } }
            public bool NormalStop { get { return _axis != null ? _axis.m_bNormalStop : _grip.m_bNormalStop; } }
            public bool HasAlarm { get { return Alarm.Axis报警[Id]; } }

            /// <summary>没准备好就返回原因：轴未回原点 / 电爪未初始化</summary>
            public string NotReadyReason()
            {
                if (_axis != null)
                    return _axis.m_bHomeDone ? "" : $"【{_axis.m_strName}】还没有回原点，不能绝对运动到目标位置";
                return _grip.InitState == 1 ? "" : $"【{_grip.m_strName}】还没有初始化（状态 {_grip.InitState}），请先到电爪页做安全初始化";
            }

            public bool MoveAbs(double pos)
            {
                // 电爪旋转没有单独的“手动速度”，MoveAbsPosBaseManual 在基类里直接转 MoveAbsPosBaseAuto
                return _axis != null ? _axis.MoveAbsPosBaseManual(pos) : _grip.MoveAbsPosBaseManual(pos);
            }

            public void Stop()
            {
                if (_axis != null) _axis.StopMove();
                else _grip.StopMove();
            }
        }

        #endregion

        #region 按钮绑定（控件全部在设计器里静态摆放，这里只把 按钮 ↔ 快捷项定义 对上）

        //===== 2026-12-25 修改：卡片/标题/说明/按钮/Tray下拉/穴位数字框全部在 Control_QuickOpe.Designer.cs 里静态摆放，
        //      运行时不再用代码生成卡片；原 BuildShortcutCards()/BuildCards() 停用（旧代码保留在本区域末尾注释里）=====
        private void RegisterShortcuts()
        {
            List<Shortcut> photoLeft, waitLeft, photoRight, waitRight;
            //===== 2026-12-28 修改：新增左右各 6 张「各工位相机拍照位」卡片（A3/A4/A5/A6、B4/B5/B6）=====
            List<Shortcut> camLeft, camRight;
            BuildLeftShortcuts(out photoLeft, out waitLeft);
            BuildRightShortcuts(out photoRight, out waitRight);
            BuildLeftCameraShortcuts(out camLeft);
            BuildRightCameraShortcuts(out camRight);
            //===== 2026-12-28 三次改版：Tray 页每个吸嘴各自的「回待料高度」（左 3 / 右 3，对应 nozzleWait*[0..2]）=====
            List<Shortcut> nozzleWaitLeft, nozzleWaitRight;
            BuildNozzleWaitShortcuts(out nozzleWaitLeft, out nozzleWaitRight);

            // 两侧「拍照 Tray 盘」卡片：下拉选 Tray 基准拍照点 + 数字框输穴位号（下拉没选过就默认第 0 项）
            if (cmbLTray.SelectedIndex < 0) cmbLTray.SelectedIndex = 0;
            if (cmbRTray.SelectedIndex < 0) cmbRTray.SelectedIndex = 0;
            photoLeft.Add(BuildTrayPhotoShortcut(true, cmbLTray, numLTray, lblLTrayPhotoT.Text));
            photoRight.Add(BuildTrayPhotoShortcut(false, cmbRTray, numRTray, lblRTrayPhotoT.Text));

            // 按钮与上面 Build*Shortcuts 列表顺序一一对应（照片组最后一项 = Tray 拍照卡）
            //===== 2026-12-28 二次改版：绑定按 3 个页签重排 —— 左/右工位页只留各工位相机 + 工位 Z 等待位；
            //      三吸嘴下相机拍照位、Tray 盘拍照、搬运三吸头等待/安全高度挪到新页「左右 Tray 盘上料」。
            //      旧绑定（三吸嘴+Tray 绑在左/右工位页、三吸头等待/安全在 wait[0]/wait[1]）保留在下面注释里 =====
            //【修改前原文】Bind(btnLPhoto1, photoLeft[0]);
            //【修改前原文】Bind(btnLPhoto2, photoLeft[1]);
            //【修改前原文】Bind(btnLPhoto3, photoLeft[2]);
            //【修改前原文】Bind(btnLTrayPhoto, photoLeft[3]);
            //【修改前原文】Bind(btnLA3Cam, camLeft[0]);
            //【修改前原文】Bind(btnLA4FeedCam, camLeft[1]);
            //【修改前原文】Bind(btnLA4CheckCam, camLeft[2]);
            //【修改前原文】Bind(btnLA5UpCam, camLeft[3]);
            //【修改前原文】Bind(btnLA5DownCam, camLeft[4]);
            //【修改前原文】Bind(btnLA6Cam, camLeft[5]);
            //【修改前原文】Bind(btnLWait1, waitLeft[0]);
            //【修改前原文】Bind(btnLWait2, waitLeft[1]);
            //【修改前原文】Bind(btnLWait3, waitLeft[2]);
            //【修改前原文】Bind(btnLWait4, waitLeft[3]);
            //【修改前原文】Bind(btnLWait5, waitLeft[4]);
            //【修改前原文】Bind(btnLWait6, waitLeft[5]);
            //【修改前原文】Bind(btnRPhoto1, photoRight[0]);
            //【修改前原文】Bind(btnRPhoto2, photoRight[1]);
            //【修改前原文】Bind(btnRPhoto3, photoRight[2]);
            //【修改前原文】Bind(btnRTrayPhoto, photoRight[3]);
            //【修改前原文】Bind(btnRB4FeedCam, camRight[0]);
            //【修改前原文】Bind(btnRB4GuidCam, camRight[1]);
            //【修改前原文】Bind(btnRB4CheckCam, camRight[2]);
            //【修改前原文】Bind(btnRB5UpCam, camRight[3]);
            //【修改前原文】Bind(btnRB5DownCam, camRight[4]);
            //【修改前原文】Bind(btnRB6Cam, camRight[5]);
            //【修改前原文】Bind(btnRWait1, waitRight[0]);
            //【修改前原文】Bind(btnRWait2, waitRight[1]);
            //【修改前原文】Bind(btnRWait3, waitRight[2]);
            //【修改前原文】Bind(btnRWait4, waitRight[3]);
            //【修改前原文】Bind(btnRWait5, waitRight[4]);
            //【修改前原文】Bind(btnRWait6, waitRight[5]);
            //【修改前原文】Bind(btnRWait7, waitRight[6]);

            //===== 2026-12-28 三次改版：按工位卡重排 —— 新增 12 个「回待料位」按钮（每工位一个）和 6 个「回待料高度」按钮（每吸嘴一个），
            //      二改的 33 行绑定保留在下面注释里；waitLeft/waitRight 去掉三吸头回等待高度后下标顺延 =====
            //【修改前原文】Bind(btnLA3Cam, camLeft[0]);
            //【修改前原文】Bind(btnLA4FeedCam, camLeft[1]);
            //【修改前原文】Bind(btnLA4CheckCam, camLeft[2]);
            //【修改前原文】Bind(btnLA5UpCam, camLeft[3]);
            //【修改前原文】Bind(btnLA5DownCam, camLeft[4]);
            //【修改前原文】Bind(btnLA6Cam, camLeft[5]);
            //【修改前原文】Bind(btnLWait1, waitLeft[2]);
            //【修改前原文】Bind(btnLWait2, waitLeft[3]);
            //【修改前原文】Bind(btnLWait3, waitLeft[4]);
            //【修改前原文】Bind(btnLWait4, waitLeft[5]);
            //【修改前原文】Bind(btnRB4FeedCam, camRight[0]);
            //【修改前原文】Bind(btnRB4GuidCam, camRight[1]);
            //【修改前原文】Bind(btnRB4CheckCam, camRight[2]);
            //【修改前原文】Bind(btnRB5UpCam, camRight[3]);
            //【修改前原文】Bind(btnRB5DownCam, camRight[4]);
            //【修改前原文】Bind(btnRB6Cam, camRight[5]);
            //【修改前原文】Bind(btnRWait1, waitRight[2]);
            //【修改前原文】Bind(btnRWait2, waitRight[3]);
            //【修改前原文】Bind(btnRWait3, waitRight[4]);
            //【修改前原文】Bind(btnRWait4, waitRight[5]);
            //【修改前原文】Bind(btnRWait5, waitRight[6]);
            //【修改前原文】Bind(btnLTray1, photoLeft[0]);
            //【修改前原文】Bind(btnLTray2, photoLeft[1]);
            //【修改前原文】Bind(btnLTray3, photoLeft[2]);
            //【修改前原文】Bind(btnLTrayPhoto, photoLeft[3]);
            //【修改前原文】Bind(btnLTrayW1, waitLeft[0]);
            //【修改前原文】Bind(btnLTrayW2, waitLeft[1]);
            //【修改前原文】Bind(btnRTray1, photoRight[0]);
            //【修改前原文】Bind(btnRTray2, photoRight[1]);
            //【修改前原文】Bind(btnRTray3, photoRight[2]);
            //【修改前原文】Bind(btnRTrayPhoto, photoRight[3]);
            //【修改前原文】Bind(btnRTrayW1, waitRight[0]);
            //【修改前原文】Bind(btnRTrayW2, waitRight[1]);

            // ---- 左工位页（A 转盘）：A3/A4/A5/A6 每工位一张卡 = 拍照位按钮 + 回待料位（waitLeft[1..4]）----
            Bind(btnLA3Cam, camLeft[0]);
            Bind(btnLA3Wait, waitLeft[1]);
            Bind(btnLA4FeedCam, camLeft[1]);
            Bind(btnLA4CheckCam, camLeft[2]);
            Bind(btnLA4Wait, waitLeft[2]);
            Bind(btnLA5UpCam, camLeft[3]);
            Bind(btnLA5DownCam, camLeft[4]);
            Bind(btnLA5Wait, waitLeft[3]);
            Bind(btnLA6Cam, camLeft[5]);
            Bind(btnLA6Wait, waitLeft[4]);

            // ---- 右工位页（B 转盘）：B2/B4/B5/B6/B8 每工位一张卡 = 拍照位按钮 + 回待料位（waitRight[1..5]）----
            Bind(btnRB2Wait, waitRight[1]);
            Bind(btnRB4FeedCam, camRight[0]);
            Bind(btnRB4GuidCam, camRight[1]);
            Bind(btnRB4CheckCam, camRight[2]);
            Bind(btnRB4Wait, waitRight[2]);
            Bind(btnRB5UpCam, camRight[3]);
            Bind(btnRB5DownCam, camRight[4]);
            Bind(btnRB5Wait, waitRight[3]);
            Bind(btnRB6Cam, camRight[5]);
            Bind(btnRB6Wait, waitRight[4]);
            Bind(btnRB8Wait, waitRight[5]);

            // ---- 左右 Tray 盘上料页：三吸嘴卡 = 到拍照位 + 各吸头回待料高度（nozzleWait*[0..2]）；Tray 卡单拍照；安全高度 = wait*[0] ----
            Bind(btnLTray1, photoLeft[0]);
            Bind(btnLTray1Wait, nozzleWaitLeft[0]);
            Bind(btnLTray2, photoLeft[1]);
            Bind(btnLTray2Wait, nozzleWaitLeft[1]);
            Bind(btnLTray3, photoLeft[2]);
            Bind(btnLTray3Wait, nozzleWaitLeft[2]);
            Bind(btnLTrayPhoto, photoLeft[3]);
            Bind(btnLTraySafe, waitLeft[0]);
            Bind(btnRTray1, photoRight[0]);
            Bind(btnRTray1Wait, nozzleWaitRight[0]);
            Bind(btnRTray2, photoRight[1]);
            Bind(btnRTray2Wait, nozzleWaitRight[1]);
            Bind(btnRTray3, photoRight[2]);
            Bind(btnRTray3Wait, nozzleWaitRight[2]);
            Bind(btnRTrayPhoto, photoRight[3]);
            Bind(btnRTraySafe, waitRight[0]);
        }

        /// <summary>把设计器里的按钮登记到映射表，并加入「执行期间统一禁用」的按钮清单</summary>
        private void Bind(Button btn, Shortcut sc)
        {
            if (btn == null || sc == null) return;
            _map[btn.Name] = sc;
            _shortcutButtons.Add(btn);
        }

        /// <summary>所有卡片按钮共用这一个 Click（设计器里每颗按钮都挂到它），按按钮控件名查快捷项定义</summary>
        private void ShortcutButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;
            Shortcut sc;
            if (!_map.TryGetValue(btn.Name, out sc))
            {
                SetStatus($"按钮【{btn.Name}】还没有绑定快捷动作");
                return;
            }
            ExecuteShortcut(sc);
        }


        #endregion

        #region 左工位（A 转盘 · 上料）快捷项

        private static void BuildLeftShortcuts(out List<Shortcut> photo, out List<Shortcut> wait)
        {
            photo = new List<Shortcut>();
            wait = new List<Shortcut>();

            // 与自动流程同一个放行条件：左搬运三个吸头 Z 都高于各自安全高度才允许 X/Y 移动
            Func<string> leftCarrySafe = () =>
            {
                string reason;
                return MainProcess.CanLeftCarryAutoRun(out reason) ? "" : reason;
            };

            // ---------- 一、上料吸嘴 · 下相机拍照位 ----------
            // 下标 0~2 = 1号外壳夹爪 / 2号G2吸头 / 3号G3吸头（ini 键从 1 起，即 [1]/[2]/[3]）
            photo.Add(BuildPhotoShortcut(
                "A1 上料 · 1号外壳夹爪（左搬运Z2）",
                "X/Y→LShellR，Z/R→FeedDownPhoto[1]",
                MainData.LeftCarryX, MainData.LeftCarryY, MainData.LeftCarryZ2,
                RActor.Grip(MainData.LeftCarryGripperR),
                MainData.PickShell,
                () => APickPutPara.FeedDownPhotoZ[0], () => APickPutPara.FeedDownPhotoR[0],
                () => AStaionPos.GripLeftWaitZ,
                "AStaionPos.GripLeftWaitZ",
                "X/Y：旋转中心 LShellR.RPhototX/Y；Z/R：PickPutPara.ini FeedDownPhotoZ/R[1]",
                () => (APickPutPara.FeedDownPhotoZ == null || APickPutPara.FeedDownPhotoZ.Length < APickPutPara.NozzleCount
                    || APickPutPara.FeedDownPhotoR == null || APickPutPara.FeedDownPhotoR.Length < APickPutPara.NozzleCount)
                    ? "PickPutPara.ini 的上料下相机拍照位 FeedDownPhotoZ/R 数组没读全" : "",
                false, leftCarrySafe));

            photo.Add(BuildPhotoShortcut(
                "A1 上料 · 2号G2吸头（左搬运Z3）",
                "X/Y→LG2R，Z/R→FeedDownPhoto[2]",
                MainData.LeftCarryX, MainData.LeftCarryY, MainData.LeftCarryZ3,
                RActor.Axis(MainData.LeftCarryR3),
                MainData.PickG2,
                () => APickPutPara.FeedDownPhotoZ[1], () => APickPutPara.FeedDownPhotoR[1],
                () => AStaionPos.G2TipWaitZ,
                "AStaionPos.G2TipWaitZ",
                "X/Y：旋转中心 LG2R.RPhototX/Y；Z/R：PickPutPara.ini FeedDownPhotoZ/R[2]",
                () => (APickPutPara.FeedDownPhotoZ == null || APickPutPara.FeedDownPhotoZ.Length < APickPutPara.NozzleCount
                    || APickPutPara.FeedDownPhotoR == null || APickPutPara.FeedDownPhotoR.Length < APickPutPara.NozzleCount)
                    ? "PickPutPara.ini 的上料下相机拍照位 FeedDownPhotoZ/R 数组没读全" : "",
                false, leftCarrySafe));

            photo.Add(BuildPhotoShortcut(
                "A1 上料 · 3号G3吸头（左搬运Z4）",
                "X/Y→LG3R，Z/R→FeedDownPhoto[3]",
                MainData.LeftCarryX, MainData.LeftCarryY, MainData.LeftCarryZ4,
                RActor.Axis(MainData.LeftCarryR4),
                MainData.PickG3,
                () => APickPutPara.FeedDownPhotoZ[2], () => APickPutPara.FeedDownPhotoR[2],
                () => AStaionPos.LensTipWaitZ,
                "AStaionPos.LensTipWaitZ",
                "X/Y：旋转中心 LG3R.RPhototX/Y；Z/R：PickPutPara.ini FeedDownPhotoZ/R[3]",
                () => (APickPutPara.FeedDownPhotoZ == null || APickPutPara.FeedDownPhotoZ.Length < APickPutPara.NozzleCount
                    || APickPutPara.FeedDownPhotoR == null || APickPutPara.FeedDownPhotoR.Length < APickPutPara.NozzleCount)
                    ? "PickPutPara.ini 的上料下相机拍照位 FeedDownPhotoZ/R 数组没读全" : "",
                false, leftCarrySafe));

            //===== 2026-12-28 三次改版：三吸头「回等待高度」已拆到「左右 Tray 盘上料」页每个吸嘴卡的
            //      「回待料高度」按钮上（见 BuildNozzleWaitShortcuts），原来这张三吸头一起回的卡停用；
            //      旧的 wait.Add 保留在下面注释里。waitLeft 下标顺延：[0]=三吸头回安全高度、[1]=A3、[2]=A4、[3]=A5、[4]=A6 =====
            // ---------- 二、各工位等待位 / 安全高度 ----------
            //// ---------- 二、各工位等待位 / 安全高度 ----------
            //wait.Add(BuildZGroupShortcut(
            //    "A1 上料搬运 · 三吸头回等待高度",
            //    "Z2/Z3/Z4→等待高度(GripLeftWaitZ等)",
            //    "回等待高度",
            //    new YKAxis[] { MainData.LeftCarryZ2, MainData.LeftCarryZ3, MainData.LeftCarryZ4 },
            //    new string[] { "外壳夹爪", "G2吸头", "G3吸头" },
            //    () => new double[] { AStaionPos.GripLeftWaitZ, AStaionPos.G2TipWaitZ, AStaionPos.LensTipWaitZ },
            //    "AStaionPos.GripLeftWaitZ / G2TipWaitZ / LensTipWaitZ"));

            wait.Add(BuildZGroupShortcut(
                "A1 上料搬运 · 三吸头回安全高度",
                "Z2/Z3/Z4→安全高度(GripLeftSafeZ等)",
                "回安全高度",
                new YKAxis[] { MainData.LeftCarryZ2, MainData.LeftCarryZ3, MainData.LeftCarryZ4 },
                new string[] { "外壳夹爪", "G2吸头", "G3吸头" },
                () => new double[] { AStaionPos.GripLeftSafeZ, AStaionPos.G2TipSafeZ, AStaionPos.LensTipSafeZ },
                "AStaionPos.GripLeftSafeZ / G2TipSafeZ / LensTipSafeZ（XY 允许动作的最低高度）"));

            wait.Add(BuildStationWaitShortcut(
                "A3 下层擦脂 · Z 回等待位", "左下层擦脂Z→A3Glue.WaitZ",
                MainData.LeftDownGreaseZ, () => AStaionPos.A3Glue.WaitZ, "AStaionPos.A3Glue.WaitZ"));

            wait.Add(BuildStationWaitShortcut(
                "A4 装珠 · Z 回等待位", "左装珠Z→A4Ball.WaitZ",
                MainData.LeftBallZ, () => AStaionPos.A4Ball.WaitZ, "AStaionPos.A4Ball.WaitZ"));

            wait.Add(BuildStationWaitShortcut(
                "A5 组装镜头 · Z 回等待位", "左组装Z→A5Lens.WaitZ",
                MainData.LeftAssembleZ, () => AStaionPos.A5Lens.WaitZ, "AStaionPos.A5Lens.WaitZ"));

            wait.Add(BuildStationWaitShortcut(
                "A6 上层涂脂 · Z 回等待位", "左上层涂脂Z→A6Grease.WaitZ",
                MainData.LeftUpGreaseZ, () => AStaionPos.A6Grease.WaitZ, "AStaionPos.A6Grease.WaitZ"));
        }

        /// <summary>
        /// 左工位（A 转盘）各工位相机拍照位（2026-12-28 新增）：
        ///   A3 涂脂检测上相机、A4 供料/取料复检相机、A4 装后检测相机、A5 组装上/下相机、A6 涂脂上相机。
        /// 目标值与顺序全部照对应工位自动流程（Logic_AutoA3Glue/A4Ball/A5Lens/A6Grease），点击时现读参数。
        /// </summary>
        private static void BuildLeftCameraShortcuts(out List<Shortcut> cams)
        {
            cams = new List<Shortcut>();

            // ---------- A3 下层涂脂 · 涂脂检测上相机（AEndCapDispenCam） ----------
            // 自动流程：Z 在 WaitZ 平移 → X/Y 到 UpPhotoX/Y → Z 下到 UpPhotoZ（Logic_AutoA3Glue Step20~22）
            cams.Add(BuildStationPhotoShortcut(
                "A3 下层涂脂 · 涂脂检测上相机",
                "X/Y/Z→A3Glue.UpPhotoX/Y/Z",
                MainData.LeftDownGreaseX, MainData.LeftDownGreaseY, MainData.LeftDownGreaseZ, null,
                () => AStaionPos.A3Glue.UpPhotoX, () => AStaionPos.A3Glue.UpPhotoY, () => AStaionPos.A3Glue.UpPhotoZ, null,
                () => AStaionPos.A3Glue.WaitZ,
                "AStaionPos.A3Glue.WaitZ",
                "AStaionPos.A3Glue.UpPhotoX / UpPhotoY / UpPhotoZ；相机 AEndCapDispenCam（涂脂引导+检测）"));

            // ---------- A4 装珠 · 供料/取料复检相机（ABallFeedCheckCam） ----------
            // 自动流程：Z 在 WaitZ → LeftBallX 到 FeedPhotoAvoidX → 触发 ABallFeedCheckCam（Logic_AutoA4Ball Step6~7）
            cams.Add(BuildStationPhotoShortcut(
                "A4 装珠 · 供料/取料复检相机",
                "X→FeedPhotoAvoidX，Z→WaitZ",
                MainData.LeftBallX, null, MainData.LeftBallZ, null,
                () => AStaionPos.A4Ball.FeedPhotoAvoidX, null, () => AStaionPos.A4Ball.WaitZ, null,
                () => AStaionPos.A4Ball.WaitZ,
                "AStaionPos.A4Ball.WaitZ",
                "AStaionPos.A4Ball.FeedPhotoAvoidX（拍照避让X，自动流程供料复检就停在这里触发拍照）；相机 ABallFeedCheckCam（供料检测/取料后复检）"));

            // ---------- A4 装珠 · 装后检测相机（ABallPutCheckCam） ----------
            // 自动流程：Z 在 WaitZ → LeftBallX 到 CheckPhotoX → 触发 ABallPutCheckCam（Logic_AutoA4Ball Step15~16）
            cams.Add(BuildStationPhotoShortcut(
                "A4 装珠 · 装后检测相机",
                "X→CheckPhotoX，Z→WaitZ",
                MainData.LeftBallX, null, MainData.LeftBallZ, null,
                () => AStaionPos.A4Ball.CheckPhotoX, null, () => AStaionPos.A4Ball.WaitZ, null,
                () => AStaionPos.A4Ball.WaitZ,
                "AStaionPos.A4Ball.WaitZ",
                "AStaionPos.A4Ball.CheckPhotoX + WaitZ（A4BallPos 无 CheckPhotoZ，自动流程 Z 停在 WaitZ）；相机 ABallPutCheckCam（装珠后检测）"));

            // ---------- A5 组装镜头 · 上相机（AG2PutUpCam） ----------
            // 自动流程：LeftAssembleX/Y 到 UpPhotoX/Y → LeftAssembleZ 到 UpPhotoZ（Logic_AutoA5Lens Step9~11）
            cams.Add(BuildStationPhotoShortcut(
                "A5 组装镜头 · 上相机（G2）",
                "X/Y/Z→A5Lens.UpPhotoX/Y/Z",
                MainData.LeftAssembleX, MainData.LeftAssembleY, MainData.LeftAssembleZ, null,
                () => AStaionPos.A5Lens.UpPhotoX, () => AStaionPos.A5Lens.UpPhotoY, () => AStaionPos.A5Lens.UpPhotoZ, null,
                () => AStaionPos.A5Lens.WaitZ,
                "AStaionPos.A5Lens.WaitZ",
                "AStaionPos.A5Lens.UpPhotoX / UpPhotoY / UpPhotoZ；相机 AG2PutUpCam（G2组装上相机）"));

            // ---------- A5 组装镜头 · 下相机（AG2PutDownCam） ----------
            // 自动流程：LeftAssembleX/Y 到 DownPhotoX/Y → LeftAssembleZ 到 DownPhotoZ（Logic_AutoA5Lens Step20~22）
            cams.Add(BuildStationPhotoShortcut(
                "A5 组装镜头 · 下相机（G2）",
                "X/Y/Z→A5Lens.DownPhotoX/Y/Z",
                MainData.LeftAssembleX, MainData.LeftAssembleY, MainData.LeftAssembleZ, null,
                () => AStaionPos.A5Lens.DownPhotoX, () => AStaionPos.A5Lens.DownPhotoY, () => AStaionPos.A5Lens.DownPhotoZ, null,
                () => AStaionPos.A5Lens.WaitZ,
                "AStaionPos.A5Lens.WaitZ",
                "AStaionPos.A5Lens.DownPhotoX / DownPhotoY / DownPhotoZ；相机 AG2PutDownCam（G2组装下相机）"));

            // ---------- A6 上层涂脂 · 涂脂上相机（AG2DispenseCam） ----------
            // 自动流程：检测段（Logic_AutoA6Grease Step20）X→UpPhotoX、Y→0、Z 先在 WaitZ 再下到 UpPhotoZ；A6GreasePos 没有 UpPhotoY
            cams.Add(BuildStationPhotoShortcut(
                "A6 上层涂脂 · 涂脂上相机",
                "X→UpPhotoX，Y→0，Z→UpPhotoZ",
                MainData.LeftUpGreaseX, MainData.LeftUpGreaseY, MainData.LeftUpGreaseZ, null,
                () => AStaionPos.A6Grease.UpPhotoX, () => 0.0, () => AStaionPos.A6Grease.UpPhotoZ, null,
                () => AStaionPos.A6Grease.WaitZ,
                "AStaionPos.A6Grease.WaitZ",
                "AStaionPos.A6Grease.UpPhotoX / UpPhotoZ（A6GreasePos 无 UpPhotoY，照自动流程检测段 Step20 把 Y 回 0）；相机 AG2DispenseCam（涂脂上相机）"));
        }

        #endregion

        #region 右工位（B 转盘 · 下料）快捷项

        private static void BuildRightShortcuts(out List<Shortcut> photo, out List<Shortcut> wait)
        {
            photo = new List<Shortcut>();
            wait = new List<Shortcut>();

            // 与自动流程同一个放行条件：右搬运三个吸头 Z 都高于各自安全高度才允许 X/Y 移动
            Func<string> rightCarrySafe = () =>
            {
                string reason;
                return MainProcess.CanRightCarryAutoRun(out reason) ? "" : reason;
            };

            // ---------- 一、下料吸嘴 · 下相机拍照位 ----------
            // 下标 0~2 = 1号G3吸头 / 2号成品夹爪 / 3号底盖吸嘴（ini 键从 1 起，即 [1]/[2]/[3]）
            photo.Add(BuildPhotoShortcut(
                "B1 下料 · 1号G3吸头（右搬运Z1）",
                "X/Y→RG3R，Z/R→UnFeedDownPhoto[1]",
                MainData.RightCarryX, MainData.RightCarryY, MainData.RightCarryZ1,
                RActor.Axis(MainData.RightCarryR1),
                MainData.PutG3ToTray,
                () => BPickPutPara.UnFeedDownPhotoZ[0], () => BPickPutPara.UnFeedDownPhotoR[0],
                () => BStaionPos.LensTipWaitZ,
                "BStaionPos.LensTipWaitZ",
                "X/Y：旋转中心 RG3R.RPhototX/Y；Z/R：PickPutPara.ini UnFeedDownPhotoZ/R[1]",
                () => (BPickPutPara.UnFeedDownPhotoZ == null || BPickPutPara.UnFeedDownPhotoZ.Length < BPickPutPara.NozzleCount
                    || BPickPutPara.UnFeedDownPhotoR == null || BPickPutPara.UnFeedDownPhotoR.Length < BPickPutPara.NozzleCount)
                    ? "PickPutPara.ini 的下料下相机拍照位 UnFeedDownPhotoZ/R 数组没读全" : "",
                true, rightCarrySafe));    // 下料 G3 按自动流程分两步：先 X，再 Y + R

            photo.Add(BuildPhotoShortcut(
                "B1 下料 · 2号成品夹爪（右搬运Z2）",
                "X/Y→RProR，Z/R→UnFeedDownPhoto[2]",
                MainData.RightCarryX, MainData.RightCarryY, MainData.RightCarryZ2,
                RActor.Grip(MainData.RightCarryGripperR),
                MainData.PutProToTray,
                () => BPickPutPara.UnFeedDownPhotoZ[1], () => BPickPutPara.UnFeedDownPhotoR[1],
                () => BStaionPos.GripWaitZ,
                "BStaionPos.GripWaitZ",
                "X/Y：旋转中心 RProR.RPhototX/Y；Z/R：PickPutPara.ini UnFeedDownPhotoZ/R[2]",
                () => (BPickPutPara.UnFeedDownPhotoZ == null || BPickPutPara.UnFeedDownPhotoZ.Length < BPickPutPara.NozzleCount
                    || BPickPutPara.UnFeedDownPhotoR == null || BPickPutPara.UnFeedDownPhotoR.Length < BPickPutPara.NozzleCount)
                    ? "PickPutPara.ini 的下料下相机拍照位 UnFeedDownPhotoZ/R 数组没读全" : "",
                false, rightCarrySafe));

            photo.Add(BuildPhotoShortcut(
                "B1 下料 · 3号底盖吸嘴（右搬运Z3）",
                "X/Y→RCapR，Z/R→UnFeedDownPhoto[3]",
                MainData.RightCarryX, MainData.RightCarryY, MainData.RightCarryZ3,
                RActor.Axis(MainData.RightCarryR3),
                MainData.PickCapPro,
                () => BPickPutPara.UnFeedDownPhotoZ[2], () => BPickPutPara.UnFeedDownPhotoR[2],
                () => BStaionPos.CapTipWaitZ,
                "BStaionPos.CapTipWaitZ",
                "X/Y：旋转中心 RCapR.RPhototX/Y；Z/R：PickPutPara.ini UnFeedDownPhotoZ/R[3]",
                () => (BPickPutPara.UnFeedDownPhotoZ == null || BPickPutPara.UnFeedDownPhotoZ.Length < BPickPutPara.NozzleCount
                    || BPickPutPara.UnFeedDownPhotoR == null || BPickPutPara.UnFeedDownPhotoR.Length < BPickPutPara.NozzleCount)
                    ? "PickPutPara.ini 的下料下相机拍照位 UnFeedDownPhotoZ/R 数组没读全" : "",
                false, rightCarrySafe));

            //===== 2026-12-28 三次改版：同左侧，三吸头「回等待高度」拆到 Tray 页每个吸嘴卡的「回待料高度」按钮，
            //      旧 wait.Add 保留在下面注释里。waitRight 下标顺延：[0]=三吸头回安全高度、[1]=B2、[2]=B4、[3]=B5、[4]=B6、[5]=B8 =====
            // ---------- 二、各工位等待位 / 安全高度 ----------
            //// ---------- 二、各工位等待位 / 安全高度 ----------
            //wait.Add(BuildZGroupShortcut(
            //    "B1 下料搬运 · 三吸头回等待高度",
            //    "Z1/Z2/Z3→等待高度(LensTipWaitZ等)",
            //    "回等待高度",
            //    new YKAxis[] { MainData.RightCarryZ1, MainData.RightCarryZ2, MainData.RightCarryZ3 },
            //    new string[] { "G3吸头", "成品夹爪", "底盖吸嘴" },
            //    () => new double[] { BStaionPos.LensTipWaitZ, BStaionPos.GripWaitZ, BStaionPos.CapTipWaitZ },
            //    "BStaionPos.LensTipWaitZ / GripWaitZ / CapTipWaitZ"));

            wait.Add(BuildZGroupShortcut(
                "B1 下料搬运 · 三吸头回安全高度",
                "Z1/Z2/Z3→安全高度(LensTipSafeZ等)",
                "回安全高度",
                new YKAxis[] { MainData.RightCarryZ1, MainData.RightCarryZ2, MainData.RightCarryZ3 },
                new string[] { "G3吸头", "成品夹爪", "底盖吸嘴" },
                () => new double[] { BStaionPos.LensTipSafeZ, BStaionPos.GripSafeZ, BStaionPos.CapTipSafeZ },
                "BStaionPos.LensTipSafeZ / GripSafeZ / CapTipSafeZ（XY 允许动作的最低高度）"));

            wait.Add(BuildStationWaitShortcut(
                "B2 后盖翻转 · Z 回等待位", "右后盖翻转Z→B2Filp.WaitZ",
                MainData.RightBackCoverFlipZ, () => BStaionPos.B2Filp.WaitZ, "BStaionPos.B2Filp.WaitZ"));

            wait.Add(BuildStationWaitShortcut(
                "B4 装珠 · Z 回等待位", "右装珠Z→B4Ball.WaitZ",
                MainData.RightBallZ, () => BStaionPos.B4Ball.WaitZ, "BStaionPos.B4Ball.WaitZ"));

            wait.Add(BuildStationWaitShortcut(
                "B5 组装底盖 · Z 回等待位", "右组装Z→B5Assembly.WaitZ",
                MainData.RightAssembleZ, () => BStaionPos.B5Assembly.WaitZ, "BStaionPos.B5Assembly.WaitZ"));

            wait.Add(BuildStationWaitShortcut(
                "B6 组成涂胶 · Z 回等待位", "右点胶Z→B6Grease.WaitZ",
                MainData.RightGlueZ, () => BStaionPos.B6Grease.WaitZ, "BStaionPos.B6Grease.WaitZ"));

            wait.Add(BuildStationWaitShortcut(
                "B8 半成品翻转 · Z 回等待位", "右半成品翻转Z→B8Filp.WaitZ",
                MainData.RightSemiFlipZ, () => BStaionPos.B8Filp.WaitZ, "BStaionPos.B8Filp.WaitZ"));
        }

        /// <summary>
        /// 右工位（B 转盘）各工位相机拍照位（2026-12-28 新增）：
        ///   B4 供料/取料复检相机、B4 引导拍照相机、B4 装后检测相机、B5 组装上/下相机、B6 涂胶上相机。
        /// 目标值与顺序全部照对应工位自动流程（Logic_AutoB4Ball/B5Assembly/B6Grease），点击时现读参数。
        /// </summary>
        private static void BuildRightCameraShortcuts(out List<Shortcut> cams)
        {
            cams = new List<Shortcut>();

            // ---------- B4 装珠 · 供料/取料复检相机（BBallFeedCheckCam） ----------
            // 自动流程：Z 在 WaitZ → RightBallX 到 FeedPhotoAvoidX → 触发 BBallFeedCheckCam（Logic_AutoB4Ball Step6~7）
            cams.Add(BuildStationPhotoShortcut(
                "B4 装珠 · 供料/取料复检相机",
                "X→FeedPhotoAvoidX，Z→WaitZ",
                MainData.RightBallX, null, MainData.RightBallZ, null,
                () => BStaionPos.B4Ball.FeedPhotoAvoidX, null, () => BStaionPos.B4Ball.WaitZ, null,
                () => BStaionPos.B4Ball.WaitZ,
                "BStaionPos.B4Ball.WaitZ",
                "BStaionPos.B4Ball.FeedPhotoAvoidX（拍照避让X，自动流程供料复检就停在这里触发拍照）+ WaitZ；相机 BBallFeedCheckCam（供料检测/取料后复检）"));

            // ---------- B4 装珠 · 引导拍照相机（BBallPutCheckCam 引导） ----------
            // 自动流程：RightBallX 到 GuidPhotoX（Z 在 WaitZ）→ RightBallZ 下到 GuidPhotoZ → 触发 BBallPutCheckCam 引导（Logic_AutoB4Ball Step10~12）
            cams.Add(BuildStationPhotoShortcut(
                "B4 装珠 · 引导拍照相机",
                "X→GuidPhotoX，Z→GuidPhotoZ",
                MainData.RightBallX, null, MainData.RightBallZ, null,
                () => BStaionPos.B4Ball.GuidPhotoX, null, () => BStaionPos.B4Ball.GuidPhotoZ, null,
                () => BStaionPos.B4Ball.WaitZ,
                "BStaionPos.B4Ball.WaitZ",
                "BStaionPos.B4Ball.GuidPhotoX / GuidPhotoZ；相机 BBallPutCheckCam（装珠子检引导）"));

            // ---------- B4 装珠 · 装后检测相机（BBallPutCheckCam 装后检测） ----------
            // 自动流程 Step30 只动 RightBallX→CheckPhotoX（Z 停在 WaitZ）；B4BallPos 另有 CheckPhotoZ 示教值（现场≈WaitZ），这里一并送过去
            cams.Add(BuildStationPhotoShortcut(
                "B4 装珠 · 装后检测相机",
                "X→CheckPhotoX，Z→CheckPhotoZ",
                MainData.RightBallX, null, MainData.RightBallZ, null,
                () => BStaionPos.B4Ball.CheckPhotoX, null, () => BStaionPos.B4Ball.CheckPhotoZ, null,
                () => BStaionPos.B4Ball.WaitZ,
                "BStaionPos.B4Ball.WaitZ",
                "BStaionPos.B4Ball.CheckPhotoX / CheckPhotoZ（自动流程装后检测只动X、Z停在WaitZ；这里按参数表把Z送到CheckPhotoZ，现场两者同值）；相机 BBallPutCheckCam（装珠后检测）"));

            // ---------- B5 组装底盖 · 上相机（BTopCapUpCam） ----------
            // 自动流程：RightAssembleX/Y 到 UpPhotoX/Y → RightAssembleZ 到 UpPhotoZ（Logic_AutoB5Assembly Step1~3）
            cams.Add(BuildStationPhotoShortcut(
                "B5 组装底盖 · 上相机",
                "X/Y/Z→B5Assembly.UpPhotoX/Y/Z",
                MainData.RightAssembleX, MainData.RightAssembleY, MainData.RightAssembleZ, null,
                () => BStaionPos.B5Assembly.UpPhotoX, () => BStaionPos.B5Assembly.UpPhotoY, () => BStaionPos.B5Assembly.UpPhotoZ, null,
                () => BStaionPos.B5Assembly.WaitZ,
                "BStaionPos.B5Assembly.WaitZ",
                "BStaionPos.B5Assembly.UpPhotoX / UpPhotoY / UpPhotoZ；相机 BTopCapUpCam（组装上相机）"));

            // ---------- B5 组装底盖 · 下相机（BTopCapDownCam，X/Y/R 与 Z） ----------
            // 自动流程：RightAssembleX/Y/R 到 DownPhotoX/Y/R → RightAssembleZ 到 DownPhotoZ（Logic_AutoB5Assembly Step30~31）
            cams.Add(BuildStationPhotoShortcut(
                "B5 组装底盖 · 下相机（含R）",
                "X/Y/R/Z→DownPhotoX/Y/R/Z",
                MainData.RightAssembleX, MainData.RightAssembleY, MainData.RightAssembleZ,
                RActor.Axis(MainData.RightAssembleR),
                () => BStaionPos.B5Assembly.DownPhotoX, () => BStaionPos.B5Assembly.DownPhotoY, () => BStaionPos.B5Assembly.DownPhotoZ,
                () => BStaionPos.B5Assembly.DownPhotoR,
                () => BStaionPos.B5Assembly.WaitZ,
                "BStaionPos.B5Assembly.WaitZ",
                "BStaionPos.B5Assembly.DownPhotoX / DownPhotoY / DownPhotoR / DownPhotoZ；相机 BTopCapDownCam（组装下相机）"));

            // ---------- B6 组装涂胶 · 涂胶上相机（BDispenseCam） ----------
            // 自动流程：Step6 引导 X→UpPhotoX、Z 先到 WaitZ 再下到 UpPhotoZ；Step17 收尾把 Y 回 0；B6GreasePos 没有 UpPhotoY
            cams.Add(BuildStationPhotoShortcut(
                "B6 组装涂胶 · 涂胶上相机",
                "X→UpPhotoX，Y→0，Z→UpPhotoZ",
                MainData.RightGlueX, MainData.RightGlueY, MainData.RightGlueZ, null,
                () => BStaionPos.B6Grease.UpPhotoX, () => 0.0, () => BStaionPos.B6Grease.UpPhotoZ, null,
                () => BStaionPos.B6Grease.WaitZ,
                "BStaionPos.B6Grease.WaitZ",
                "BStaionPos.B6Grease.UpPhotoX / UpPhotoZ（B6GreasePos 无 UpPhotoY，照自动流程 Step17 把 Y 回 0）；相机 BDispenseCam（点胶上引导）"));
        }

        #endregion

        /// <summary>
        /// Tray 页每个吸嘴的「回待料高度」快捷项（2026-12-28 三次改版新增，左 3 个 + 右 3 个）：
        /// 各自只管自己那一支 Z，目标高度 = 原「三吸头回等待高度」卡里对应吸头的等待高度
        /// （A 侧 Z2/Z3/Z4：GripLeftWaitZ / G2TipWaitZ / LensTipWaitZ；B 侧 Z1/Z2/Z3：LensTipWaitZ / GripWaitZ / CapTipWaitZ）。
        /// 每个按钮单独确认一次，比原来三支一起回来更适合单吸头微调；原三吸头一起回的卡已注释停用。
        /// </summary>
        private static void BuildNozzleWaitShortcuts(out List<Shortcut> left, out List<Shortcut> right)
        {
            left = new List<Shortcut>();
            right = new List<Shortcut>();

            // ---------- A 侧（左搬运三吸头）----------
            left.Add(BuildStationWaitShortcut(
                "A1 上料 · 1号外壳夹爪 回待料高度", "左搬运Z2→AStaionPos.GripLeftWaitZ",
                MainData.LeftCarryZ2, () => AStaionPos.GripLeftWaitZ, "AStaionPos.GripLeftWaitZ"));
            left.Add(BuildStationWaitShortcut(
                "A1 上料 · 2号G2吸头 回待料高度", "左搬运Z3→AStaionPos.G2TipWaitZ",
                MainData.LeftCarryZ3, () => AStaionPos.G2TipWaitZ, "AStaionPos.G2TipWaitZ"));
            left.Add(BuildStationWaitShortcut(
                "A1 上料 · 3号G3吸头 回待料高度", "左搬运Z4→AStaionPos.LensTipWaitZ",
                MainData.LeftCarryZ4, () => AStaionPos.LensTipWaitZ, "AStaionPos.LensTipWaitZ"));

            // ---------- B 侧（右搬运三吸头）----------
            right.Add(BuildStationWaitShortcut(
                "B1 下料 · 1号G3吸头 回待料高度", "右搬运Z1→BStaionPos.LensTipWaitZ",
                MainData.RightCarryZ1, () => BStaionPos.LensTipWaitZ, "BStaionPos.LensTipWaitZ"));
            right.Add(BuildStationWaitShortcut(
                "B1 下料 · 2号成品夹爪 回待料高度", "右搬运Z2→BStaionPos.GripWaitZ",
                MainData.RightCarryZ2, () => BStaionPos.GripWaitZ, "BStaionPos.GripWaitZ"));
            right.Add(BuildStationWaitShortcut(
                "B1 下料 · 3号底盖吸嘴 回待料高度", "右搬运Z3→BStaionPos.CapTipWaitZ",
                MainData.RightCarryZ3, () => BStaionPos.CapTipWaitZ, "BStaionPos.CapTipWaitZ"));
        }

        #region 快捷项构造（三种模板）

        /// <summary>
        /// 「下相机拍照位」快捷项：先抬 Z →（检查三吸头安全高度）→ X/Y/R 到拍照位 → Z 下到拍照高度。
        /// 目标值全部在点击时现读（示教页改了参数不用重启），不在构建卡片时固化。
        /// </summary>
        private static Shortcut BuildPhotoShortcut(
            string title, string desc,
            YKAxis axisX, YKAxis axisY, YKAxis axisZ, RActor actorR,
            PickPutPos pos,
            Func<double> getPhotoZ, Func<double> getPhotoR,
            Func<double> getWaitZ,
            string waitZSource, string photoSource,
            Func<string> photoParaCheck,    // 拍照位数组是否齐全（"" = 齐全）
            bool splitXThenYR,              // 下料 G3 按自动流程先 X、再 Y+R；其余 XY R 同时下发
            Func<string> carrierSafeCheck)  // 三吸头都在安全高度以上吗（"" = 满足）
        {
            Shortcut sc = new Shortcut();
            sc.Title = title;
            sc.Desc = desc;
            sc.ButtonText = "一键到拍照位";

            // 点击时现读：下标 0/1=拍照X/Y，2=拍照Z，3=拍照R，4=等待高度
            Func<double[]> read = () =>
            {
                double[] v = new double[5];
                if (pos != null && pos.RotatePara != null)
                {
                    v[0] = pos.RotatePara.RPhototX;
                    v[1] = pos.RotatePara.RPhototY;
                }
                v[2] = getPhotoZ();
                v[3] = getPhotoR();
                v[4] = getWaitZ();
                return v;
            };

            sc.Precheck = () =>
            {
                if (pos == null || pos.RotatePara == null) return "旋转中心拍照位参数还没加载（RPhototX/Y 为空）";
                YKAxis[] axes = new YKAxis[] { axisX, axisY, axisZ };
                for (int i = 0; i < axes.Length; i++)
                {
                    if (axes[i] == null) return "拍照位需要的轴没有配置";
                    if (!axes[i].m_bHomeDone) return $"【{axes[i].m_strName}】还没有回原点，不能绝对运动到目标位置";
                    if (Alarm.Axis报警[axes[i].m_AxisID]) return $"【{axes[i].m_strName}】处于报警状态，不能运动";
                }
                if (actorR == null) return "拍照位需要的 R 执行器没有配置";
                string rErr = actorR.NotReadyReason();
                if (rErr != "") return rErr;
                if (actorR.HasAlarm) return $"【{actorR.Name}】处于报警状态，不能运动";
                if (photoParaCheck != null)
                {
                    string pErr = photoParaCheck();
                    if (pErr != "") return pErr;
                }
                return "";
            };

            sc.GetConfirm = () =>
            {
                double[] v = read();
                double px = v[0], py = v[1], pz = v[2], pr = v[3], wz = v[4];

                string s = $"确认执行【{title}】？\r\n\r\n";
                s += "将按自动流程顺序运动（手动速度）：\r\n";
                s += $"  1) 先抬 Z：{axisZ.m_strName} {F3(axisZ.m_NowPosMm)} → 等待高度 {F3(wz)}（{waitZSource}；当前已高于它就不动）\r\n";
                if (splitXThenYR)
                {
                    s += $"  2) 先走 X：{axisX.m_strName} {F3(axisX.m_NowPosMm)} → {F3(px)}\r\n";
                    s += $"  3) 再走 Y / R：{axisY.m_strName} {F3(axisY.m_NowPosMm)} → {F3(py)}；{actorR.Name} {F3(actorR.Now)} → {F3(pr)}\r\n";
                    s += $"  4) 最后下 Z：{axisZ.m_strName} → 拍照高度 {F3(pz)}\r\n";
                }
                else
                {
                    s += $"  2) X / Y / R 同时走：{axisX.m_strName} {F3(axisX.m_NowPosMm)} → {F3(px)}；{axisY.m_strName} {F3(axisY.m_NowPosMm)} → {F3(py)}；{actorR.Name} {F3(actorR.Now)} → {F3(pr)}\r\n";
                    s += $"  3) 最后下 Z：{axisZ.m_strName} → 拍照高度 {F3(pz)}\r\n";
                }
                s += $"\r\n拍照位来源：{photoSource}\r\n";
                s += "（X/Y/R 移动前会再检查：三个吸头 Z 是否都高于各自安全高度，不满足就中止）\r\n\r\n";
                s += "请确认机构范围内无人、无干涉后点「是」继续。";
                return s;
            };

            sc.Run = log =>
            {
                double[] v = read();
                double px = v[0], py = v[1], pz = v[2], pr = v[3], wz = v[4];

                Logger.GetInstance().Info(
                    $"[快捷操作] {title} 开始：X={F3(px)} Y={F3(py)} Z={F3(pz)} R={F3(pr)}（{photoSource}；等待高度={F3(wz)} {waitZSource}）");

                // 第 1 步：目标吸头 Z 先抬到等待高度（已高于等待高度就保持不动，避免反过来往下走）
                if (axisZ.m_NowPosMm < wz - MinTol)
                {
                    MoveWaitStep($"第1步：{axisZ.m_strName} 抬到等待高度 {F3(wz)}", log,
                        new YKAxis[] { axisZ }, new double[] { wz }, null, 0);
                }
                else
                {
                    log($"第1步：{axisZ.m_strName} 已在等待高度以上（当前 {F3(axisZ.m_NowPosMm)} ≥ {F3(wz)}），保持不动");
                }

                // 第 2 步：与自动流程同一个放行条件 —— 三个吸头 Z 都高于各自安全高度，才允许 X/Y 移动
                string unsafeReason = carrierSafeCheck == null ? "" : carrierSafeCheck();
                if (unsafeReason != "")
                    throw new ShortcutFailException("搬运机构不满足「三个吸头都高于安全高度」，已中止 X/Y 移动：\r\n" + unsafeReason);

                // 第 3 步：X / Y / R 到拍照位
                if (splitXThenYR)
                {
                    MoveWaitStep($"第2步：{axisX.m_strName} → 拍照 X {F3(px)}", log,
                        new YKAxis[] { axisX }, new double[] { px }, null, 0);
                    MoveWaitStep($"第3步：{axisY.m_strName} → 拍照 Y {F3(py)}，{actorR.Name} → 拍照 R {F3(pr)}", log,
                        new YKAxis[] { axisY }, new double[] { py }, actorR, pr);
                }
                else
                {
                    MoveWaitStep($"第2步：{axisX.m_strName} → 拍照 X {F3(px)}，{axisY.m_strName} → 拍照 Y {F3(py)}，{actorR.Name} → 拍照 R {F3(pr)}", log,
                        new YKAxis[] { axisX, axisY }, new double[] { px, py }, actorR, pr);
                }

                // 最后：Z 下到拍照高度
                MoveWaitStep($"最后一步：{axisZ.m_strName} 下到拍照高度 {F3(pz)}", log,
                    new YKAxis[] { axisZ }, new double[] { pz }, null, 0);

                Logger.GetInstance().Info($"[快捷操作] {title} 完成：{axisX.m_strName}={F3(axisX.m_NowPosMm)} {axisY.m_strName}={F3(axisY.m_NowPosMm)} "
                    + $"{axisZ.m_strName}={F3(axisZ.m_NowPosMm)} {actorR.Name}={F3(actorR.Now)}");
            };
            return sc;
        }

        /// <summary>「多支 Z 轴同时回到同一类示教高度」快捷项（A1/B1 三吸头回等待高度、安全高度）</summary>
        private static Shortcut BuildZGroupShortcut(
            string title, string desc, string buttonText,
            YKAxis[] axes, string[] roles,
            Func<double[]> getTargets, string targetSource)
        {
            Shortcut sc = new Shortcut();
            sc.Title = title;
            sc.Desc = desc;
            sc.ButtonText = buttonText;

            sc.Precheck = () =>
            {
                if (axes == null || axes.Length == 0) return "该快捷项没有配置轴";
                for (int i = 0; i < axes.Length; i++)
                {
                    if (axes[i] == null) return "该快捷项有轴没有配置";
                    if (!axes[i].m_bHomeDone) return $"【{axes[i].m_strName}】还没有回原点，不能绝对运动到目标位置";
                    if (Alarm.Axis报警[axes[i].m_AxisID]) return $"【{axes[i].m_strName}】处于报警状态，不能运动";
                }
                return "";
            };

            sc.GetConfirm = () =>
            {
                double[] targets = getTargets();
                string s = $"确认执行【{title}】？\r\n\r\n将同时下发（手动速度）：\r\n";
                for (int i = 0; i < axes.Length; i++)
                {
                    string role = (roles != null && i < roles.Length && !string.IsNullOrEmpty(roles[i])) ? $"（{roles[i]}）" : "";
                    s += $"  · {axes[i].m_strName}{role} ： {F3(axes[i].m_NowPosMm)} → {F3(targets[i])}\r\n";
                }
                s += $"目标来源：{targetSource}\r\n\r\n";
                s += "请确认上方无干涉、吸头上没有会碰到避让物的工件后点「是」继续。";
                return s;
            };

            sc.Run = log =>
            {
                double[] targets = getTargets();
                string detail = "";
                for (int i = 0; i < axes.Length; i++)
                    detail += $" {axes[i].m_strName}→{F3(targets[i])};";
                Logger.GetInstance().Info($"[快捷操作] {title} 目标：{detail}  来源：{targetSource}");

                MoveWaitStep($"{title}：{axes.Length} 支 Z 轴同时到目标高度", log, axes, targets, null, 0);
            };
            return sc;
        }

        /// <summary>「单支工位 Z 轴回本工位等待位」快捷项（A3/A4/A5/A6、B2/B4/B5/B6/B8）</summary>
        private static Shortcut BuildStationWaitShortcut(
            string title, string desc, YKAxis axisZ, Func<double> getWaitZ, string sourceName)
        {
            Shortcut sc = new Shortcut();
            sc.Title = title;
            sc.Desc = desc;
            sc.ButtonText = "回等待位";

            sc.Precheck = () =>
            {
                if (axisZ == null) return "该工位 Z 轴没有配置";
                if (!axisZ.m_bHomeDone) return $"【{axisZ.m_strName}】还没有回原点，不能绝对运动到目标位置";
                if (Alarm.Axis报警[axisZ.m_AxisID]) return $"【{axisZ.m_strName}】处于报警状态，不能运动";
                return "";
            };

            sc.GetConfirm = () =>
            {
                double z = getWaitZ();
                return $"确认把【{title}】的 Z 轴回到等待位？\r\n\r\n" +
                       $"  · {axisZ.m_strName} ： {F3(axisZ.m_NowPosMm)} → {F3(z)}\r\n" +
                       $"    （目标来源：{sourceName}）\r\n\r\n" +
                       "请确认 Z 轴上方无干涉后点「是」继续。";
            };

            sc.Run = log =>
            {
                double z = getWaitZ();
                Logger.GetInstance().Info($"[快捷操作] {title}：{axisZ.m_strName} → {F3(z)}（{sourceName}）");
                MoveWaitStep($"{axisZ.m_strName} 回等待位 {F3(z)}", log, new YKAxis[] { axisZ }, new double[] { z }, null, 0);
            };
            return sc;
        }

        /// <summary>
        /// 「各工位相机拍照位」快捷项（2026-12-28 新增）：顺序与各工位自动流程一致（手动速度）——
        ///   ① Z 先到 WaitZ（当前已高于它就不动，避免抬 Z 轴时把 Z 往下压）
        ///   ② X（/Y/R，按工位传 null 表示该轴没有/不动）到拍照 X/Y/R
        ///   ③ Z 下到拍照高度。
        /// 与 BuildPhotoShortcut 的区别：不带「搬运三吸头安全高度」放行条件（这些是各工位自己的轴，不是搬运轴），
        /// 且 Y / R 都可以缺省（A4 只有 X/Z、B4 只有 X/Z、B5 下相机带 R）。
        /// getPhotoX/getPhotoY/getPhotoZ/getPhotoR 传 null 表示对应轴不参与（axisY 为 null 时 getPhotoY 不用传）；
        /// actorR 为 null 时 getPhotoR 不用传。
        /// </summary>
        private static Shortcut BuildStationPhotoShortcut(
            string title, string desc,
            YKAxis axisX, YKAxis axisY, YKAxis axisZ, RActor actorR,
            Func<double> getPhotoX, Func<double> getPhotoY, Func<double> getPhotoZ, Func<double> getPhotoR,
            Func<double> getWaitZ,
            string waitZSource, string photoSource)
        {
            Shortcut sc = new Shortcut();
            sc.Title = title;
            sc.Desc = desc;
            sc.ButtonText = "一键到拍照位";

            bool hasY = axisY != null;
            bool hasR = actorR != null;

            sc.Precheck = () =>
            {
                YKAxis[] axes = hasY ? new YKAxis[] { axisX, axisY, axisZ } : new YKAxis[] { axisX, axisZ };
                for (int i = 0; i < axes.Length; i++)
                {
                    if (axes[i] == null) return "拍照位需要的轴没有配置";
                    if (!axes[i].m_bHomeDone) return $"【{axes[i].m_strName}】还没有回原点，不能绝对运动到目标位置";
                    if (Alarm.Axis报警[axes[i].m_AxisID]) return $"【{axes[i].m_strName}】处于报警状态，不能运动";
                }
                if (hasR)
                {
                    string rErr = actorR.NotReadyReason();
                    if (rErr != "") return rErr;
                    if (actorR.HasAlarm) return $"【{actorR.Name}】处于报警状态，不能运动";
                }
                if (getPhotoX == null || getPhotoZ == null || getWaitZ == null)
                    return "拍照位参数读取器没有配置（快捷项定义不完整）";
                return "";
            };

            sc.GetConfirm = () =>
            {
                double px = getPhotoX();
                double py = hasY ? getPhotoY() : 0;
                double pz = getPhotoZ();
                double pr = hasR ? getPhotoR() : 0;
                double wz = getWaitZ();

                string s = $"确认执行【{title}】？\r\n\r\n";
                s += "将按该工位自动流程顺序运动（手动速度）：\r\n";
                s += $"  1) 先抬 Z：{axisZ.m_strName} {F3(axisZ.m_NowPosMm)} → 等待高度 {F3(wz)}（{waitZSource}；当前已高于它就不动）\r\n";
                string xy = $"  2) X / Y 到拍照位：{axisX.m_strName} {F3(axisX.m_NowPosMm)} → {F3(px)}";
                if (hasY) xy += $"；{axisY.m_strName} {F3(axisY.m_NowPosMm)} → {F3(py)}";
                if (hasR) xy += $"；{actorR.Name} {F3(actorR.Now)} → {F3(pr)}";
                s += xy + "\r\n";
                s += $"  3) 最后下 Z：{axisZ.m_strName} {F3(axisZ.m_NowPosMm)} → 拍照高度 {F3(pz)}\r\n";
                s += $"\r\n拍照位来源：{photoSource}\r\n";
                s += "请确认机构范围内无人、无干涉后点「是」继续。";
                return s;
            };

            sc.Run = log =>
            {
                double px = getPhotoX();
                double py = hasY ? getPhotoY() : 0;
                double pz = getPhotoZ();
                double pr = hasR ? getPhotoR() : 0;
                double wz = getWaitZ();

                string targetText = $"X={F3(px)}" + (hasY ? $" Y={F3(py)}" : " Y=不动") + $" Z={F3(pz)}" + (hasR ? $" R={F3(pr)}" : "");
                Logger.GetInstance().Info(
                    $"[快捷操作] {title} 开始：{targetText}（{photoSource}；等待高度={F3(wz)} {waitZSource}）");

                // 第 1 步：Z 先到等待高度（已高于等待高度就保持不动，避免反过来往下走）
                if (axisZ.m_NowPosMm < wz - MinTol)
                {
                    MoveWaitStep($"第1步：{axisZ.m_strName} 抬到等待高度 {F3(wz)}", log,
                        new YKAxis[] { axisZ }, new double[] { wz }, null, 0);
                }
                else
                {
                    log($"第1步：{axisZ.m_strName} 已在等待高度以上（当前 {F3(axisZ.m_NowPosMm)} ≥ {F3(wz)}），保持不动");
                }

                // 第 2 步：X（/Y/R）到拍照位（Z 在等待高度平移，与自动流程一致）
                List<YKAxis> xyAxes = new List<YKAxis>();
                List<double> xyTargets = new List<double>();
                xyAxes.Add(axisX); xyTargets.Add(px);
                string xyDesc = $"第2步：{axisX.m_strName} → 拍照 X {F3(px)}";
                if (hasY)
                {
                    xyAxes.Add(axisY); xyTargets.Add(py);
                    xyDesc += $"，{axisY.m_strName} → 拍照 Y {F3(py)}";
                }
                if (hasR) xyDesc += $"，{actorR.Name} → 拍照 R {F3(pr)}";
                MoveWaitStep(xyDesc, log, xyAxes.ToArray(), xyTargets.ToArray(), hasR ? actorR : null, pr);

                // 第 3 步：Z 下到拍照高度
                MoveWaitStep($"第3步：{axisZ.m_strName} 下到拍照高度 {F3(pz)}", log,
                    new YKAxis[] { axisZ }, new double[] { pz }, null, 0);

                string done = $"[快捷操作] {title} 完成：{axisX.m_strName}={F3(axisX.m_NowPosMm)}";
                if (hasY) done += $" {axisY.m_strName}={F3(axisY.m_NowPosMm)}";
                done += $" {axisZ.m_strName}={F3(axisZ.m_NowPosMm)}";
                if (hasR) done += $" {actorR.Name}={F3(actorR.Now)}";
                Logger.GetInstance().Info(done);
            };
            return sc;
        }

        #endregion

        /// <summary>「拍照 Tray 盘」下拉框里的一个选项 = 某个 Tray 的某个基准拍照点</summary>
        private sealed class TrayOption
        {
            public string Name;          // 下拉框显示文字
            public Func<TrayPara> GetTray;
            public int BasePhotoIndex;   // 对应 TrayPara.BasePosList 的下标（基准拍照点）

            public TrayOption(string name, Func<TrayPara> getTray, int basePhotoIndex)
            {
                Name = name;
                GetTray = getTray;
                BasePhotoIndex = basePhotoIndex;
            }
        }

        /// <summary>
        /// 「拍照 Tray 盘」快捷项（左/右各一张）：下拉框选 Tray 的基准拍照点，数字框输穴位号。
        /// 位置算法与自动流程 Tray 拍照完全相同：TrayPara.FindTrayTargetPos(穴位, 基准点下标) 算出 X/Y，
        /// Z = BasePosList[基准点下标].PosZ；运动顺序也照自动流程：先 X/Y 到穴位拍照位，再 Z 下到拍照高度。
        /// 轴：左 = LeftCarryX/Y + LeftCarryZ1；右 = RightCarryX/Y + RightCarryZ4（见 TrayParaNeedConfig / Logic_SubTrayPhoto）。
        /// X/Y 移动前与自动流程同一个放行条件：三个吸头 Z 都高于各自安全高度（CanLeft/RightCarryAutoRun）。
        /// </summary>
        private static Shortcut BuildTrayPhotoShortcut(bool isLeft, ComboBox cmbTray, NumericUpDown numCell, string title)
        {
            // 选项顺序与设计器里 cmbLTray / cmbRTray 的 Items 顺序一致
            TrayOption[] options = isLeft
                ? new TrayOption[]
                {
                    new TrayOption("外壳Tray（A1 上料 · 外壳）", () => MotPara.AShellTray, 0),
                    new TrayOption("镜头Tray（G2 拍照基准点）", () => MotPara.ALensTray, 0),
                    new TrayOption("镜头Tray（G3 拍照基准点）", () => MotPara.ALensTray, 1),
                }
                : new TrayOption[]
                {
                    new TrayOption("成品Tray（G3 下料基准点）", () => MotPara.BProTray, 0),
                    new TrayOption("成品Tray（成品下料拍照基准点）", () => MotPara.BProTray, 1),
                    new TrayOption("底盖Tray（拍照基准点）", () => MotPara.BCapTray, 0),
                };

            YKAxis axisX = isLeft ? MainData.LeftCarryX : MainData.RightCarryX;
            YKAxis axisY = isLeft ? MainData.LeftCarryY : MainData.RightCarryY;
            YKAxis axisZ = isLeft ? MainData.LeftCarryZ1 : MainData.RightCarryZ4;

            // 与自动流程同一个放行条件：三个吸头 Z 都高于各自安全高度才允许 X/Y 移动
            Func<string> carrySafe = () =>
            {
                string reason;
                return isLeft
                    ? (MainProcess.CanLeftCarryAutoRun(out reason) ? "" : reason)
                    : (MainProcess.CanRightCarryAutoRun(out reason) ? "" : reason);
            };
            Func<TrayOption> curOption = () =>
            {
                //int idx = cmbTray == null ? 0 : cmbTray.SelectedIndex;
                int idx = cmbTray == null ? 0 : 0;
                if (idx < 0 || idx >= options.Length) return null;
                return options[idx];
            };
            Func<int> curCell = () => numCell == null ? 1 : (int)numCell.Value;

            Shortcut sc = new Shortcut();
            sc.Title = title;
            sc.Desc = "选 Tray + 输穴位 → 先 X/Y 到穴位拍照位，再 Z 下到拍照 Z";
            sc.ButtonText = "一键到Tray拍照位";

            sc.Precheck = () =>
            {
                TrayOption opt = curOption();
                if (opt == null) return "请先在下拉框里选择要拍照的 Tray 盘";
                TrayPara tray = opt.GetTray();
                if (tray == null || tray.FeedTray == null) return $"【{opt.Name}】的 Tray 参数没有加载";
                if (tray.BasePosList == null || opt.BasePhotoIndex < 0 || opt.BasePhotoIndex >= tray.BasePosList.Count)
                    return $"【{opt.Name}】的基准拍照点 {opt.BasePhotoIndex} 没配置（BasePosList 越界）";
                int total = tray.FeedTray.RowNo * tray.FeedTray.ColNo;
                if (total <= 0)
                    return $"【{opt.Name}】的行数/列数没配（RowNo={tray.FeedTray.RowNo}, ColNo={tray.FeedTray.ColNo}）";
                int cell = curCell();
                if (cell < 1 || cell > total)
                    return $"穴位号 {cell} 超出范围：【{opt.Name}】共 {tray.FeedTray.RowNo} 行 × {tray.FeedTray.ColNo} 列 = {total} 个穴位（穴位号从 1 起）";

                YKAxis[] axes = new YKAxis[] { axisX, axisY, axisZ };
                for (int i = 0; i < axes.Length; i++)
                {
                    if (axes[i] == null) return "Tray 拍照位需要的轴没有配置";
                    if (!axes[i].m_bHomeDone) return $"【{axes[i].m_strName}】还没有回原点，不能绝对运动到目标位置";
                    if (Alarm.Axis报警[axes[i].m_AxisID]) return $"【{axes[i].m_strName}】处于报警状态，不能运动";
                }

                // 自动流程里 Tray 拍照的 X/Y 用 Left/RightCarryX/Y，放行前要求三个吸头都在安全高度以上
                string safeErr = carrySafe();
                if (safeErr != "") return "搬运机构不满足「三个吸头都高于安全高度」，不能 X/Y 移动：\r\n" + safeErr;
                return "";
            };

            sc.GetConfirm = () =>
            {
                TrayOption opt = curOption();
                if (opt == null) throw new ShortcutFailException("请先在下拉框里选择要拍照的 Tray 盘");
                TrayPara tray = opt.GetTray();
                int cell = curCell();
                int total = tray.FeedTray.RowNo * tray.FeedTray.ColNo;
                double x, y, z;
                string posErr;
                if (!TryGetTrayPhotoPos(tray, opt.BasePhotoIndex, cell, out x, out y, out z, out posErr))
                    throw new ShortcutFailException(posErr);

                string baseName = tray.BasePosList[opt.BasePhotoIndex].MatName;
                string s = $"确认执行【{title}】？\r\n\r\n";
                s += $"Tray：{opt.Name}（基准拍照点 {opt.BasePhotoIndex}：{baseName}）\r\n";
                s += $"穴位：{cell} / {total}（{tray.FeedTray.RowNo} 行 × {tray.FeedTray.ColNo} 列，穴位号从 1 起）\r\n\r\n";
                s += "将按自动流程 Tray 拍照顺序运动（手动速度）：\r\n";
                s += $"  1) X / Y 到穴位拍照位：{axisX.m_strName} {F3(axisX.m_NowPosMm)} → {F3(x)}；{axisY.m_strName} {F3(axisY.m_NowPosMm)} → {F3(y)}\r\n";
                s += $"  2) 最后 Z 下到拍照高度：{axisZ.m_strName} {F3(axisZ.m_NowPosMm)} → {F3(z)}（BasePosList[{opt.BasePhotoIndex}].PosZ）\r\n";
                s += $"\r\n位置算法：TrayPara.FindTrayTargetPos(穴位 {cell}, 基准点 {opt.BasePhotoIndex})，与自动流程 Tray 拍照完全相同\r\n";
                s += "（X/Y 移动前会再检查：三个吸头 Z 是否都高于各自安全高度，不满足就中止）\r\n\r\n";
                s += "请确认机构范围内无人、无干涉后点「是」继续。";
                return s;
            };

            sc.Run = log =>
            {
                TrayOption opt = curOption();
                if (opt == null) throw new ShortcutFailException("请先在下拉框里选择要拍照的 Tray 盘");
                TrayPara tray = opt.GetTray();
                int cell = curCell();
                double x, y, z;
                string posErr;
                if (!TryGetTrayPhotoPos(tray, opt.BasePhotoIndex, cell, out x, out y, out z, out posErr))
                    throw new ShortcutFailException(posErr);

                // 与自动流程同一个放行条件：三个吸头 Z 都高于各自安全高度才允许 X/Y 移动
                string unsafeReason = carrySafe();
                if (unsafeReason != "")
                    throw new ShortcutFailException("搬运机构不满足「三个吸头都高于安全高度」，已中止 X/Y 移动：\r\n" + unsafeReason);

                string baseName = tray.BasePosList[opt.BasePhotoIndex].MatName;
                int total = tray.FeedTray.RowNo * tray.FeedTray.ColNo;
                Logger.GetInstance().Info(
                    $"[快捷操作] {title} 开始：Tray={tray.FeedTray.MatName} 基准点={opt.BasePhotoIndex}({baseName}) 穴位={cell}/{total} "
                    + $"目标 X={F3(x)} Y={F3(y)} Z={F3(z)}（X/Y: FindTrayTargetPos(穴位,基准点)；Z: BasePosList[{opt.BasePhotoIndex}].PosZ）");

                MoveWaitStep($"第1步：{axisX.m_strName} → {F3(x)}，{axisY.m_strName} → {F3(y)}（Tray 穴位 {cell} 拍照位）", log,
                    new YKAxis[] { axisX, axisY }, new double[] { x, y }, null, 0);
                MoveWaitStep($"第2步：{axisZ.m_strName} 下到 Tray 拍照高度 {F3(z)}（{baseName}）", log,
                    new YKAxis[] { axisZ }, new double[] { z }, null, 0);

                Logger.GetInstance().Info(
                    $"[快捷操作] {title} 完成：{axisX.m_strName}={F3(axisX.m_NowPosMm)} {axisY.m_strName}={F3(axisY.m_NowPosMm)} {axisZ.m_strName}={F3(axisZ.m_NowPosMm)}");
            };
            return sc;
        }

        /// <summary>
        /// Tray 穴位拍照位计算（与自动流程一致）：TrayPara.FindTrayTargetPos(穴位号, 基准点下标) 算出
        /// FeedTray.TargetXArry/TargetYArry[基准点下标]，Z 取 BasePosList[基准点下标].PosZ。
        /// 注意：FindTrayTargetPos 会改写 TrayPara.FeedTray 的 FirstPhotoX/Y 等中间量，自动流程每个周期也是这么调用的。
        /// </summary>
        private static bool TryGetTrayPhotoPos(TrayPara tray, int baseIdx, int cell, out double x, out double y, out double z, out string err)
        {
            x = 0; y = 0; z = 0; err = "";
            if (tray == null || tray.FeedTray == null) { err = "Tray 参数没有加载"; return false; }
            if (tray.BasePosList == null || baseIdx < 0 || baseIdx >= tray.BasePosList.Count)
            {
                err = $"基准拍照点 {baseIdx} 没配置（BasePosList 越界）";
                return false;
            }
            int total = tray.FeedTray.RowNo * tray.FeedTray.ColNo;
            if (total <= 0)
            {
                err = $"Tray 行数/列数没配（RowNo={tray.FeedTray.RowNo}, ColNo={tray.FeedTray.ColNo}）";
                return false;
            }
            if (cell < 1 || cell > total)
            {
                err = $"穴位号 {cell} 超出范围（1~{total}）";
                return false;
            }
            if (!tray.FindTrayTargetPos(cell, baseIdx))
            {
                err = $"【{tray.FeedTray.MatName}】穴位 {cell} 拍照位置计算失败";
                return false;
            }
            if (tray.FeedTray.TargetXArry == null || tray.FeedTray.TargetYArry == null
                || baseIdx >= tray.FeedTray.TargetXArry.Length || baseIdx >= tray.FeedTray.TargetYArry.Length)
            {
                err = "TargetXArry / TargetYArry 数组越界";
                return false;
            }
            x = tray.FeedTray.TargetXArry[baseIdx];
            y = tray.FeedTray.TargetYArry[baseIdx];
            z = tray.BasePosList[baseIdx].PosZ;
            return true;
        }

        #region 点击 → 确认 → 后台线程执行

        private void ExecuteShortcut(Shortcut sc)
        {
            if (sc == null) return;
            if (_busy)
            {
                SetStatus("正在执行上一条快捷操作，请等它完成后再点");
                return;
            }

            // 公共前置条件：控制卡在线、设备不在自动运行
            string err = CheckMotionReady();
            if (err != "")
            {
                MessageBox.Show(this, err, "快捷操作", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 本条动作自己的前置检查（回原点 / 电爪初始化 / 报警 / 参数是否加载）
            try
            {
                err = sc.Precheck == null ? "" : sc.Precheck();
            }
            catch (Exception ex)
            {
                err = "前置检查出错：" + ex.Message;
            }
            if (err != "")
            {
                MessageBox.Show(this, err, "快捷操作", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 弹窗确认：默认按钮放「否」，防误触
            string confirm;
            try
            {
                confirm = sc.GetConfirm == null ? $"确认执行【{sc.Title}】？" : sc.GetConfirm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "生成确认信息失败：" + ex.Message, "快捷操作", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MessageBox.Show(this, confirm, "快捷操作确认", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            _busy = true;
            foreach (Button b in _shortcutButtons) b.Enabled = false;
            SetStatus($"正在执行：{sc.Title} ...");

            Thread worker = new Thread(() =>
            {
                try
                {
                    sc.Run(msg => PostUi(() => SetStatus($"执行中：{sc.Title} —— {msg}")));
                    PostUi(() => SetStatus($"完成：{sc.Title}"));
                }
                catch (Exception ex)
                {
                    Logger.GetInstance().Error($"[快捷操作] {sc.Title} 失败：{ex.Message}");
                    string failMsg = ex.Message;
                    PostUi(() =>
                    {
                        SetStatus($"失败：{sc.Title} —— {failMsg}");
                        MessageBox.Show(this, $"【{sc.Title}】执行失败：\r\n{failMsg}", "快捷操作", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    });
                }
                finally
                {
                    PostUi(() =>
                    {
                        _busy = false;
                        foreach (Button b in _shortcutButtons) b.Enabled = true;
                    });
                }
            });
            worker.IsBackground = true;
            worker.Name = "QuickOpeWorker";
            worker.Start();
        }

        /// <summary>子线程 → UI 线程（控件已销毁就忽略）</summary>
        private void PostUi(Action act)
        {
            try
            {
                if (act == null || IsDisposed || !IsHandleCreated) return;
                if (InvokeRequired) BeginInvoke(act);
                else act();
            }
            catch
            {
                //窗体正在关闭时 BeginInvoke 会抛，忽略
            }
        }

        private void SetStatus(string text)
        {
            lblStatusLeft.Text = "状态：" + text;
            lblStatusRight.Text = "状态：" + text;
            //===== 2026-12-28 二次改版：新增「左右 Tray 盘上料」页，状态栏同步刷新（上面两行不动）=====
            lblStatusTray.Text = "状态：" + text;
        }

        /// <summary>公共前置条件：控制卡在线、设备不在自动运行（与示教页 BaseConditon 一致）</summary>
        private static string CheckMotionReady()
        {
            if (!MainData.MotionCard0.m_bInitOK) return "运动控制卡未连接，无法执行快捷操作！";
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
                return "设备正在自动运行中，无法执行快捷操作！请先暂停或停止设备。";
            return "";
        }

        #endregion

        #region 运动小工具（下发 + 等停稳）

        /// <summary>
        /// 一条运动步骤：把本步涉及的 X/Y/Z 轴和（可选的）R 执行器同时下发到各自目标（手动速度），
        /// 全部停到位才算完成；任一下发失败 / 报警 / 超时 → 停掉本步涉及的轴并抛异常。
        /// axes 传 null 或空数组表示本步不动轴；r 传 null 表示本步不动 R。
        /// </summary>
        private static void MoveWaitStep(string stepDesc, Action<string> log,
            YKAxis[] axes, double[] targets, RActor r, double rTarget)
        {
            if (log != null) log(stepDesc);

            // ---- 下发前检查 ----
            if (r != null)
            {
                string rErr = r.NotReadyReason();
                if (rErr != "") throw new ShortcutFailException(rErr);
                if (r.HasAlarm) throw new ShortcutFailException($"【{r.Name}】处于报警状态，不能运动");
            }
            if (axes != null)
            {
                if (targets == null || targets.Length != axes.Length)
                    throw new ShortcutFailException("快捷动作配置错误（轴与目标数量不一致）");
                for (int i = 0; i < axes.Length; i++)
                {
                    if (axes[i] == null) continue;
                    if (!axes[i].m_bHomeDone)
                        throw new ShortcutFailException($"【{axes[i].m_strName}】还没有回原点，不能绝对运动到目标位置");
                    if (Alarm.Axis报警[axes[i].m_AxisID])
                        throw new ShortcutFailException($"【{axes[i].m_strName}】处于报警状态，不能运动");
                }
            }

            // ---- 下发（全部同时发，先不等待） ----
            bool issuedAny = false;
            if (axes != null)
            {
                for (int i = 0; i < axes.Length; i++)
                {
                    if (axes[i] == null) continue;
                    issuedAny = true;
                    if (!axes[i].MoveAbsPosBaseManual(targets[i]))
                    {
                        StopAxes(axes);
                        if (r != null) r.Stop();
                        throw new ShortcutFailException($"【{axes[i].m_strName}】下发运动指令失败（轴正忙或未使能）");
                    }
                }
            }
            if (r != null)
            {
                issuedAny = true;
                if (!r.MoveAbs(rTarget))
                {
                    StopAxes(axes);
                    r.Stop();
                    throw new ShortcutFailException($"【{r.Name}】下发旋转指令失败");
                }
            }
            if (!issuedAny) return;

            // ---- 等全部停到位 ----
            string err = "";
            if (axes != null)
            {
                for (int i = 0; i < axes.Length && err == ""; i++)
                {
                    if (axes[i] == null) continue;
                    err = WaitAxisAt(axes[i], targets[i], MoveTimeoutMs);
                }
            }
            if (err == "" && r != null)
                err = WaitRActorAt(r, rTarget, MoveTimeoutMs);

            if (err != "")
            {
                StopAxes(axes);
                if (r != null) r.Stop();
                throw new ShortcutFailException(err);
            }
        }

        private static void StopAxes(YKAxis[] axes)
        {
            if (axes == null) return;
            for (int i = 0; i < axes.Length; i++)
            {
                if (axes[i] == null) continue;
                try { axes[i].StopMove(); } catch { }
            }
        }

        /// <summary>等轴停到位：到目标容差内且正常停止才算成功；报警/超时返回原因</summary>
        private static string WaitAxisAt(YKAxis axis, double target, int timeoutMs)
        {
            int tick = Environment.TickCount;
            double tol = Math.Max(axis.m_AllowDeviation, MinTol);
            while ((uint)(Environment.TickCount - tick) < (uint)timeoutMs)
            {
                if (Alarm.Axis报警[axis.m_AxisID])
                    return $"【{axis.m_strName}】运动中出现报警，已中止";
                if (axis.m_bNormalStop && Math.Abs(axis.m_NowPosMm - target) <= tol)
                    return "";
                Thread.Sleep(10);
            }
            return $"【{axis.m_strName}】{timeoutMs / 1000.0:0.#}s 内没到目标位置 {F3(target)}（当前 {F3(axis.m_NowPosMm)}）";
        }

        /// <summary>等 R 执行器停到位（普通 R 轴 / 电爪旋转同一套判断）</summary>
        private static string WaitRActorAt(RActor r, double target, int timeoutMs)
        {
            int tick = Environment.TickCount;
            while ((uint)(Environment.TickCount - tick) < (uint)timeoutMs)
            {
                if (r.HasAlarm)
                    return $"【{r.Name}】运动中出现报警，已中止";
                if (r.NormalStop && Math.Abs(r.Now - target) <= r.Tol)
                    return "";
                Thread.Sleep(10);
            }
            return $"【{r.Name}】{timeoutMs / 1000.0:0.#}s 内没到目标位置 {F3(target)}（当前 {F3(r.Now)}）";
        }

        /// <summary>统一 3 位小数显示（弹窗/日志/状态栏）</summary>
        private static string F3(double v)
        {
            return v.ToString("F3");
        }

        #endregion
    }
}
