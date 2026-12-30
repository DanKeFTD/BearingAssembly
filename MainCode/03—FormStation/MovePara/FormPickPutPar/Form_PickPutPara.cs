using MotionCardDll.YK;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace AttachMachine
{
    /// <summary>
    /// 料盘取放料参数页（PickPutPara.ini 的 A/B 两侧 Z/R 参数 + 上下料拍照位 / 扫码位）。
    ///
    /// 【轴绑定】本页每个参数框都绑定了一支具体的轴（见 InitAxisBinding 里的对照表）：
    ///   · 点列标题 → 该参数绑定的轴走到这个值，同时右侧运动控制台自动切到同一支轴，方便继续点动微调；
    ///   · 点「写入」 → 把该轴当前位置填进参数框（只改界面，点「保存」才写文件）；
    ///   · 标题变绿   → 该轴已经停在这个参数位置（容差用轴自己的 允许偏差）。
    /// 绑定关系来自自动流程的实际调用（MainProcess.AutoRun.3.LoadMat / .4.UnloadMat），
    /// 改绑定只需要改 InitAxisBinding 一个地方。
    ///
    /// ===== 2026-12-18 修改：下相机拍照 X/Y 统一取旋转中心页、本页补 R 列 =====
    ///   ①「左侧/右侧下相机拍照位」：删掉 X/Y 输入（X/Y 取旋转中心页 C_RotateCenter.RPhototX/Y，
    ///     与流程 PickPosWork.DownPhotoX/Y 同一份数据，不再两处各设一套），只留 拍照Z + 拍照R；
    ///   ② A 侧取放料表补 3 个 R：外壳取料R / G2取料R / G3取料R（取料时 R 走到这个固定值）；
    ///   ③ B 侧取放料表补 3 个 R：盖子取料R（可写，取料固定 R）；G3放料R / 成品放料R
    ///      = 只读镜像该吸头的下拍照R（放料前 R 自动走到下拍照R，不单独设）；
    ///   ④ R 列的执行器：外壳 / 成品夹爪是电爪旋转（YKGripperRot），G2/G3/G3头/盖子吸嘴是 YKAxis（R 轴），
    ///      AxisBind 同时支持两种。
    /// </summary>
    public partial class Form_PickPutPara : Form
    {
        #region 常量定义（替代魔法值，便于统一维护）
        /// <summary>参数保存/读取成功提示时间（毫秒）</summary>
        private const int SaveSuccessDelay = 700;
        /// <summary>轴对象没给容差时的默认到位容差（mm）</summary>
        private const double DefaultPosToleranceMm = 0.05;
        //===== 2026-12-18 新增：R 轴/电爪旋转没给容差时的默认到位容差（°），与 YKGripperRot 构造里 1° 一致 =====
        private const double DefaultPosToleranceDeg = 1.0;
        #endregion

        #region 依赖注入（解耦主窗体依赖）
        private readonly Form_Main _mainForm;

        /// <summary>嵌入的「运动控制台」（选轴/点动/当前坐标都由它负责）</summary>
        private Form_AxisControlDefine _axisConsole;
        #endregion

        #region 构造
        public Form_PickPutPara(Form_Main mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;
            InitAxisConsole();
            InitAxisBinding();
            MainData.UserLogSetForm += UseLevelSetForm;
        }

        /// <summary>设计器/通用嵌入用（与其它参数页保持一致）</summary>
        public Form_PickPutPara()
        {
            InitializeComponent();
            InitAxisConsole();
            InitAxisBinding();
        }
        #endregion

        #region 运动控制台
        /// <summary>
        /// 交给运动控制台的轴：A/B 两侧搬运的 X / Y / Z1~Z4 / R，加两侧扫码枪的 X / Y（共 20 支）。
        /// 本页参数的 X/Y 落在搬运轴或扫码枪上，Z 落在各吸头的搬运 Z 上，
        /// 所以这几支必须都在控制台里，否则"点标题移动 / 点动"找不到对应的轴。
        /// </summary>
        private static YKAxis[] PickPutAxisArry
        {
            get
            {
                return new YKAxis[]
                {
                    //A 侧：左搬运 + 左扫码枪
                    MainData.LeftCarryX, MainData.LeftCarryY,
                    MainData.LeftCarryZ1, MainData.LeftCarryZ2, MainData.LeftCarryZ3, MainData.LeftCarryZ4,
                    MainData.LeftCarryR3, MainData.LeftCarryR4,
                    MainData.LeftScanX, MainData.LeftScanY,

                    //B 侧：右搬运 + 右扫码枪
                    MainData.RightCarryX, MainData.RightCarryY,
                    MainData.RightCarryZ1, MainData.RightCarryZ2, MainData.RightCarryZ3, MainData.RightCarryZ4,
                    MainData.RightCarryR1, MainData.RightCarryR3,
                    MainData.RightScanX, MainData.RightScanY,
                };
            }
        }

        private void InitAxisConsole()
        {
            try
            {
                _axisConsole = new Form_AxisControlDefine(PickPutAxisArry);
                _axisConsole.TopLevel = false;
                _axisConsole.Parent = this;

                panel_Axis.Controls.Clear();
                panel_Axis.Controls.Add(_axisConsole);
                _axisConsole.Location = new Point(0, 0);
                _axisConsole.Show();
            }
            catch (Exception ex)
            {
                _mainForm?.ShowMessage($"运动控制台初始化失败：{ex.Message}", 0);
            }
        }

        /// <summary>把控制台切到指定轴（不在控制台的轴表里就保持原样），失败不抛异常</summary>
        private void SelectConsoleAxis(YKAxis axis)
        {
            try
            {
                if (_axisConsole != null) _axisConsole.SelectAxis(axis);
            }
            catch
            {
                //控制台还没建好/正在重建时忽略，不影响取位置和移动本身
            }
        }
        #endregion

        #region 参数 → 轴 绑定表
        /// <summary>
        /// 一个参数框的绑定：轴（YKAxis，或电爪旋转 YKGripperRot）+ 参数中文名 + 对应的表头 label（悬停提示与到位变色用）。
        /// ===== 2026-12-18 修改：新增 Grip（电爪旋转）与 IsRotate（R 列，单位度）=====
        /// </summary>
        private sealed class AxisBind
        {
            public YKAxis Axis;
            /// <summary>电爪旋转（外壳 / 成品夹爪的 R 是电爪，不是轴）</summary>
            public YKGripperRot Grip;
            public string Desc;
            public DevComponents.DotNetBar.LabelX Header;
            /// <summary>true=R（单位 °）；false=Z/X/Y（单位 mm）</summary>
            public bool IsRotate;

            /// <summary>是否绑了执行器（轴或电爪）</summary>
            public bool Valid { get { return Axis != null || Grip != null; } }

            /// <summary>当前位置（轴用 m_NowPosMm，电爪旋转用 m_NowPosMm，后者由 Update 把角度同步进去）</summary>
            public double NowPos
            {
                get { return Axis != null ? Axis.m_NowPosMm : (Grip != null ? Grip.m_NowPosMm : 0); }
            }

            /// <summary>到位容差：优先用执行器自己的 允许偏差，没有就给默认值（mm / °）</summary>
            public double AllowDeviation
            {
                get
                {
                    double d = Axis != null ? Axis.m_AllowDeviation : (Grip != null ? Grip.m_AllowDeviation : 0);
                    if (d > 0) return d;
                    return IsRotate ? DefaultPosToleranceDeg : DefaultPosToleranceMm;
                }
            }

            /// <summary>对话框里统一写成「轴名[轴号]」/「电爪名[轴号]」</summary>
            public string AxisText
            {
                get
                {
                    if (Axis != null) return $"{Axis.m_strName}[{Axis.m_AxisID}]";
                    if (Grip != null) return $"{Grip.m_strName}[{Grip.m_AxisID}]";
                    return "（未绑定）";
                }
            }

            /// <summary>R 列是度，其余是毫米</summary>
            public string UnitText { get { return IsRotate ? "°" : "mm"; } }

            /// <summary>手动绝对移动到目标位置（电爪旋转没有单独的 Manual 实现，内部直接走 Auto 那套）</summary>
            public void MoveAbs(double pos)
            {
                if (Axis != null) Axis.MoveAbsPosBaseManual(pos);
                else if (Grip != null) Grip.MoveAbsPosBaseManual(pos);
            }
        }

        /// <summary>参数框 → 绑定。界面上的每个数值框都必须在这里有一行，否则"写入/移动"会提示未绑定。</summary>
        private Dictionary<DevComponents.Editors.DoubleInput, AxisBind> _bind;

        private void InitAxisBinding()
        {
            APickPutPara.EnsureArrays();
            //===== 2026-12-18 新增：B 侧数组也要先补齐（UnFeedDownPhotoR / UnFeedScan* 挪到 BPickPutPara 了）=====
            BPickPutPara.EnsureArrays();
            _bind = new Dictionary<DevComponents.Editors.DoubleInput, AxisBind>();

            //==================== A 侧取放料 Z（左搬运 Z1~Z4）====================
            //流程 GetHeadZ：外壳→Z2、G2→Z3、G3→Z4；Z1 是第四支（中转头），流程暂未挂上，先按"中转放料"给它。
            Bind(dinA_外壳取料Z, lblA_外壳取料Z, MainData.LeftCarryZ2, "外壳取料Z");
            Bind(dinA_G2取料Z, lblA_G2取料Z, MainData.LeftCarryZ3, "G2取料Z");
            Bind(dinA_G3取料Z, lblA_G3取料Z, MainData.LeftCarryZ4, "G3取料Z");

            //==================== A 侧取料 R（2026-12-18 新增）====================
            //流程 GetHeadR：外壳=左搬运电爪R（电爪旋转）、G2=R3、G3=R4
            BindGripR(dinA_外壳取料R, lblA_外壳取料R, MainData.LeftCarryGripperR, "外壳取料R");
            BindRot(dinA_G2取料R, lblA_G2取料R, MainData.LeftCarryR3, "G2取料R");
            BindRot(dinA_G3取料R, lblA_G3取料R, MainData.LeftCarryR4, "G3取料R");

            //==================== B 侧取放料 Z（右搬运 Z1~Z4）====================
            //流程：Z1=G3吸头（从中转盘取 / 往成品盘放）、Z2=夹爪（成品下料）、Z3=盖子吸嘴（底盖上料）。
            Bind(dinB_G3放料Z, lblB_G3放料Z, MainData.RightCarryZ1, "G3放料Z");
            Bind(dinB_成品放料Z, lblB_成品放料Z, MainData.RightCarryZ2, "成品放料Z");
            Bind(dinB_盖子取料Z, lblB_盖子取料Z, MainData.RightCarryZ3, "盖子取料Z");

            //==================== B 侧 R（2026-12-18 新增）====================
            //盖子取料R = 右搬运R3（流程里盖子取料时 R3 走到这个固定值）；
            //G3放料R / 成品放料R 是只读镜像（= 该头下拍照R），没有独立执行器，这里不 Bind，
            //表头保持灰色、不参与移动/写入。
            BindRot(dinB_盖子取料R, lblB_盖子取料R, MainData.RightCarryR3, "盖子取料R");

            //==================== 上料吸嘴拍照位（Z + 拍照R）====================
            //===== 2026-12-18 修改：X/Y 改由旋转中心页 RPhototX/Y 统一提供，本页不再设 X/Y（旧绑定保留在下面注释里）=====
            //流程 TrayDownPhotoStep：X/Y = LeftCarryX/LeftCarryY，Z = 该吸头的搬运 Z
            //Bind(dinFeed1X, lblFeed1X, MainData.LeftCarryX, "上料夹爪拍照X");
            //Bind(dinFeed1Y, lblFeed1Y, MainData.LeftCarryY, "上料夹爪拍照Y");
            Bind(dinFeed1Z, lblFeed1Z, MainData.LeftCarryZ2, "上料夹爪拍照Z");
            BindGripR(dinFeed1R, lblFeed1R, MainData.LeftCarryGripperR, "上料夹爪拍照R");
            //Bind(dinFeed2X, lblFeed2X, MainData.LeftCarryX, "上料G2吸头拍照X");
            //Bind(dinFeed2Y, lblFeed2Y, MainData.LeftCarryY, "上料G2吸头拍照Y");
            Bind(dinFeed2Z, lblFeed2Z, MainData.LeftCarryZ3, "上料G2吸头拍照Z");
            BindRot(dinFeed2R, lblFeed2R, MainData.LeftCarryR3, "上料G2吸头拍照R");
            //Bind(dinFeed3X, lblFeed3X, MainData.LeftCarryX, "上料G3吸头拍照X");
            //Bind(dinFeed3Y, lblFeed3Y, MainData.LeftCarryY, "上料G3吸头拍照Y");
            Bind(dinFeed3Z, lblFeed3Z, MainData.LeftCarryZ4, "上料G3吸头拍照Z");
            BindRot(dinFeed3R, lblFeed3R, MainData.LeftCarryR4, "上料G3吸头拍照R");

            //==================== 上料吸嘴扫码位（左扫码枪 X/Y + 吸头 Z）====================
            //流程 TrayPickScan：X/Y = LeftScanX/LeftScanY（枪的绝对坐标），Z = 该吸头下探的扫码高度
            Bind(dinFeedScan1X, lblFeedScan1X, MainData.LeftScanX, "上料夹爪扫码X");
            Bind(dinFeedScan1Y, lblFeedScan1Y, MainData.LeftScanY, "上料夹爪扫码Y");
            Bind(dinFeedScan1Z, lblFeedScan1Z, MainData.LeftCarryZ2, "上料夹爪扫码Z");
            Bind(dinFeedScan2X, lblFeedScan2X, MainData.LeftScanX, "上料G2吸头扫码X");
            Bind(dinFeedScan2Y, lblFeedScan2Y, MainData.LeftScanY, "上料G2吸头扫码Y");
            Bind(dinFeedScan2Z, lblFeedScan2Z, MainData.LeftCarryZ3, "上料G2吸头扫码Z");
            Bind(dinFeedScan3X, lblFeedScan3X, MainData.LeftScanX, "上料G3吸头扫码X");
            Bind(dinFeedScan3Y, lblFeedScan3Y, MainData.LeftScanY, "上料G3吸头扫码Y");
            Bind(dinFeedScan3Z, lblFeedScan3Z, MainData.LeftCarryZ4, "上料G3吸头扫码Z");

            //==================== 下料吸嘴拍照位（Z + 拍照R）====================
            //===== 2026-12-18 修改：X/Y 改由旋转中心页 RPhototX/Y 统一提供，本页不再设 X/Y（旧绑定保留在下面注释里）=====
            //流程：X/Y = RightCarryX/RightCarryY；Z1=G3吸头、Z2=夹爪、Z3=盖子吸嘴
            //Bind(dinUnFeed1X, lblUnFeed1X, MainData.RightCarryX, "下料G3吸头拍照X");
            //Bind(dinUnFeed1Y, lblUnFeed1Y, MainData.RightCarryY, "下料G3吸头拍照Y");
            Bind(dinUnFeed1Z, lblUnFeed1Z, MainData.RightCarryZ1, "下料G3吸头拍照Z");
            BindRot(dinUnFeed1R, lblUnFeed1R, MainData.RightCarryR1, "下料G3吸头拍照R");
            //Bind(dinUnFeed2X, lblUnFeed2X, MainData.RightCarryX, "下料夹爪拍照X");
            //Bind(dinUnFeed2Y, lblUnFeed2Y, MainData.RightCarryY, "下料夹爪拍照Y");
            Bind(dinUnFeed2Z, lblUnFeed2Z, MainData.RightCarryZ2, "下料夹爪拍照Z");
            BindGripR(dinUnFeed2R, lblUnFeed2R, MainData.RightCarryGripperR, "下料夹爪拍照R");
            //Bind(dinUnFeed3X, lblUnFeed3X, MainData.RightCarryX, "下料盖子吸嘴拍照X");
            //Bind(dinUnFeed3Y, lblUnFeed3Y, MainData.RightCarryY, "下料盖子吸嘴拍照Y");
            Bind(dinUnFeed3Z, lblUnFeed3Z, MainData.RightCarryZ3, "下料盖子吸嘴拍照Z");
            BindRot(dinUnFeed3R, lblUnFeed3R, MainData.RightCarryR3, "下料盖子吸嘴拍照R");

            //==================== 下料吸嘴扫码位（右扫码枪 X/Y + 吸头 Z）====================
            //流程：X/Y = RightScanX/RightScanY；Z1=G3吸头、Z2=夹爪（盖子吸嘴不扫码）
            Bind(dinUnFeedScan1X, lblUnFeedScan1X, MainData.RightScanX, "下料G3吸头扫码X");
            Bind(dinUnFeedScan1Y, lblUnFeedScan1Y, MainData.RightScanY, "下料G3吸头扫码Y");
            Bind(dinUnFeedScan1Z, lblUnFeedScan1Z, MainData.RightCarryZ1, "下料G3吸头扫码Z");
            Bind(dinUnFeedScan2X, lblUnFeedScan2X, MainData.RightScanX, "下料夹爪扫码X");
            Bind(dinUnFeedScan2Y, lblUnFeedScan2Y, MainData.RightScanY, "下料夹爪扫码Y");
            Bind(dinUnFeedScan2Z, lblUnFeedScan2Z, MainData.RightCarryZ2, "下料夹爪扫码Z");

            ApplyAxisBindToUi();
        }

        private void Bind(DevComponents.Editors.DoubleInput din, DevComponents.DotNetBar.LabelX lbl, YKAxis axis, string desc)
        {
            _bind[din] = new AxisBind { Axis = axis, Desc = desc, Header = lbl };
        }

        //===== 2026-12-18 新增：R（旋转轴）绑定与 电爪旋转（YKGripperRot）绑定 =====
        /// <summary>绑定到 R 旋转轴（R3/R4/R1），单位 °</summary>
        private void BindRot(DevComponents.Editors.DoubleInput din, DevComponents.DotNetBar.LabelX lbl, YKAxis axis, string desc)
        {
            _bind[din] = new AxisBind { Axis = axis, Desc = desc, Header = lbl, IsRotate = true };
        }

        /// <summary>绑定到电爪旋转（外壳 / 成品夹爪），单位 °</summary>
        private void BindGripR(DevComponents.Editors.DoubleInput din, DevComponents.DotNetBar.LabelX lbl, YKGripperRot grip, string desc)
        {
            _bind[din] = new AxisBind { Grip = grip, Desc = desc, Header = lbl, IsRotate = true };
        }

        private bool TryGetBind(DevComponents.Editors.DoubleInput din, out AxisBind bind)
        {
            bind = null;
            return _bind != null && din != null && _bind.TryGetValue(din, out bind);
        }

        /// <summary>把绑定关系写到界面上：表头悬停提示 + 表头字体颜色（未绑定轴的显示成灰色）</summary>
        private void ApplyAxisBindToUi()
        {
            if (_bind == null) return;

            foreach (KeyValuePair<DevComponents.Editors.DoubleInput, AxisBind> kv in _bind)
            {
                AxisBind bind = kv.Value;
                if (bind.Header == null) continue;

                //===== 2026-12-18 修改：轴可能是电爪旋转，判 Valid 而不是 Axis == null；提示里带单位 =====
                //if (bind.Axis == null)
                if (!bind.Valid)
                {
                    bind.Header.ForeColor = Color.DimGray;
                    continue;
                }

                bind.Header.ForeColor = Color.FromArgb(0, 51, 102);
                if (toolTip1 != null)
                {
                    //toolTip1.SetToolTip(bind.Header,
                    //    $"{bind.Desc} → 轴：{AxisText(bind.Axis)}\r\n" +
                    //    "点标题：该轴走到此值\r\n点「写入」：取该轴当前位置");
                    toolTip1.SetToolTip(bind.Header,
                        $"{bind.Desc} → 执行器：{bind.AxisText}（{bind.UnitText}）\r\n" +
                        "点标题：该轴走到此值\r\n点「写入」：取该轴当前位置");
                }
            }
        }

        /// <summary>对话框里统一写成「轴名[轴号]」，避免只看名字分不清是哪一支</summary>
        private static string AxisText(YKAxis axis)
        {
            return axis == null ? "（未绑定）" : $"{axis.m_strName}[{axis.m_AxisID}]";
        }
        #endregion

        #region 权限
        public void UseLevelSetForm(int userLevel)
        {
            this.Enabled = userLevel == (int)User.UserLevelEnum.EquipEngineer
                        || userLevel == (int)User.UserLevelEnum.Manager;
        }
        #endregion

        #region UI 数据同步
        private void Form_PickPutPara_Load(object sender, EventArgs e)
        {
            ShowParaToUI();
        }

        /// <summary>参数 → 界面</summary>
        public void ShowParaToUI()
        {
            try
            {
                APickPutPara.EnsureArrays();
                //===== 2026-12-18 新增：B 侧数组补齐 =====
                BPickPutPara.EnsureArrays();

                // A 侧
                dinA_外壳取料Z.Value = APickPutPara.PickShellZ;
                dinA_G2取料Z.Value = APickPutPara.PickG2Z;
                dinA_G3取料Z.Value = APickPutPara.PickG3Z;

                //===== 2026-12-18 新增：A 侧取料R（固定值，取料时 R 走到这里）=====
                dinA_外壳取料R.Value = APickPutPara.PickShellR;
                dinA_G2取料R.Value = APickPutPara.PickG2R;
                dinA_G3取料R.Value = APickPutPara.PickG3R;

                // B 侧
                dinB_G3放料Z.Value = BPickPutPara.G3PutZ;
                dinB_成品放料Z.Value = BPickPutPara.ProPutZ;
                dinB_盖子取料Z.Value = BPickPutPara.PickCapZ;

                //===== 2026-12-18 新增：B 侧 R =====
                // 放料R 不单独设：G3放料R = 下拍照位 G3吸头(0) 的拍照R；成品放料R = 下拍照位 夹爪(1) 的拍照R（只读镜像）
                dinB_G3放料R.Value = BPickPutPara.UnFeedDownPhotoR[0];
                dinB_成品放料R.Value = BPickPutPara.UnFeedDownPhotoR[1];
                dinB_盖子取料R.Value = BPickPutPara.PickCapR;

                // 上料三个吸头的下相机拍照位（下标 0~2 = 1夹爪 / 2G2吸头 / 3G3吸头）
                //===== 2026-12-18 修改：X/Y 不再显示（取自旋转中心页 RPhototX/Y），只显示 拍照Z / 拍照R =====
                //dinFeed1X.Value = APickPutPara.FeedDownPhotoX[0];
                //dinFeed1Y.Value = APickPutPara.FeedDownPhotoY[0];
                //dinFeed2X.Value = APickPutPara.FeedDownPhotoX[1];
                //dinFeed2Y.Value = APickPutPara.FeedDownPhotoY[1];
                //dinFeed3X.Value = APickPutPara.FeedDownPhotoX[2];
                //dinFeed3Y.Value = APickPutPara.FeedDownPhotoY[2];
                dinFeed1Z.Value = APickPutPara.FeedDownPhotoZ[0];
                dinFeed1R.Value = APickPutPara.FeedDownPhotoR[0];
                dinFeed2Z.Value = APickPutPara.FeedDownPhotoZ[1];
                dinFeed2R.Value = APickPutPara.FeedDownPhotoR[1];
                dinFeed3Z.Value = APickPutPara.FeedDownPhotoZ[2];
                dinFeed3R.Value = APickPutPara.FeedDownPhotoR[2];

                // 下料三个吸头的下相机拍照位（下标 0~2 = 1G3吸头 / 2夹爪 / 3盖子吸嘴）
                //===== 2026-12-18 修改：X/Y 不再显示；数据源从 APickPutPara 改为 BPickPutPara =====
                //dinUnFeed1X.Value = APickPutPara.UnFeedDownPhotoX[0];
                //dinUnFeed1Y.Value = APickPutPara.UnFeedDownPhotoY[0];
                //dinUnFeed2X.Value = APickPutPara.UnFeedDownPhotoX[1];
                //dinUnFeed2Y.Value = APickPutPara.UnFeedDownPhotoY[1];
                //dinUnFeed3X.Value = APickPutPara.UnFeedDownPhotoX[2];
                //dinUnFeed3Y.Value = APickPutPara.UnFeedDownPhotoY[2];
                //dinUnFeed1Z.Value = APickPutPara.UnFeedDownPhotoZ[0];
                //dinUnFeed2Z.Value = APickPutPara.UnFeedDownPhotoZ[1];
                //dinUnFeed3Z.Value = APickPutPara.UnFeedDownPhotoZ[2];
                dinUnFeed1Z.Value = BPickPutPara.UnFeedDownPhotoZ[0];
                dinUnFeed1R.Value = BPickPutPara.UnFeedDownPhotoR[0];
                dinUnFeed2Z.Value = BPickPutPara.UnFeedDownPhotoZ[1];
                dinUnFeed2R.Value = BPickPutPara.UnFeedDownPhotoR[1];
                dinUnFeed3Z.Value = BPickPutPara.UnFeedDownPhotoZ[2];
                dinUnFeed3R.Value = BPickPutPara.UnFeedDownPhotoR[2];

                // 上料扫码位（下标 0~2 = 1夹爪 / 2G2吸头 / 3G3吸头）
                dinFeedScan1X.Value = APickPutPara.FeedScanX[0];
                dinFeedScan1Y.Value = APickPutPara.FeedScanY[0];
                dinFeedScan1Z.Value = APickPutPara.FeedScanZ[0];
                dinFeedScan2X.Value = APickPutPara.FeedScanX[1];
                dinFeedScan2Y.Value = APickPutPara.FeedScanY[1];
                dinFeedScan2Z.Value = APickPutPara.FeedScanZ[1];
                dinFeedScan3X.Value = APickPutPara.FeedScanX[2];
                dinFeedScan3Y.Value = APickPutPara.FeedScanY[2];
                dinFeedScan3Z.Value = APickPutPara.FeedScanZ[2];

                // 下料扫码位（下标 0 = G3吸头 / 1 = 夹爪）
                //===== 2026-12-18 修改：数据源从 APickPutPara 改为 BPickPutPara（旧行保留在下面注释里）=====
                //dinUnFeedScan1X.Value = APickPutPara.UnFeedScanX[0];
                //dinUnFeedScan1Y.Value = APickPutPara.UnFeedScanY[0];
                //dinUnFeedScan1Z.Value = APickPutPara.UnFeedScanZ[0];
                //dinUnFeedScan2X.Value = APickPutPara.UnFeedScanX[1];
                //dinUnFeedScan2Y.Value = APickPutPara.UnFeedScanY[1];
                //dinUnFeedScan2Z.Value = APickPutPara.UnFeedScanZ[1];
                dinUnFeedScan1X.Value = BPickPutPara.UnFeedScanX[0];
                dinUnFeedScan1Y.Value = BPickPutPara.UnFeedScanY[0];
                dinUnFeedScan1Z.Value = BPickPutPara.UnFeedScanZ[0];
                dinUnFeedScan2X.Value = BPickPutPara.UnFeedScanX[1];
                dinUnFeedScan2Y.Value = BPickPutPara.UnFeedScanY[1];
                dinUnFeedScan2Z.Value = BPickPutPara.UnFeedScanZ[1];

                string strPath = PickPutParaFile.GetPath(CPath.TrayParaFolderPath);
                lblPath.Text = "参数文件：" + (string.IsNullOrEmpty(strPath) ? "（未加载产品）" : strPath);
            }
            catch (Exception ex)
            {
                _mainForm?.ShowMessage($"取放料Z参数显示出错：{ex.Message}", 0);
            }
        }

        /// <summary>界面 → 参数（变更写修改记录）</summary>
        public void GetParaFromUI()
        {
            APickPutPara.EnsureArrays();
            //===== 2026-12-18 新增：B 侧数组补齐（下面要读 UnFeedDownPhotoR 同步放料R）=====
            BPickPutPara.EnsureArrays();

            // A 侧
            RecordParamChange("取放料—外壳取料Z", APickPutPara.PickShellZ, (double)dinA_外壳取料Z.Value,
                val => APickPutPara.PickShellZ = val);
            RecordParamChange("取放料—G2放料Z", APickPutPara.PickG2Z, (double)dinA_G2取料Z.Value,
                val => APickPutPara.PickG2Z = val);
            RecordParamChange("取放料—G3放料Z(A侧)", APickPutPara.PickG3Z, (double)dinA_G3取料Z.Value,
                val => APickPutPara.PickG3Z = val);

            //===== 2026-12-18 新增：A 侧取料R（固定值）=====
            RecordParamChange("取放料—外壳取料R", APickPutPara.PickShellR, (double)dinA_外壳取料R.Value,
                val => APickPutPara.PickShellR = val);
            RecordParamChange("取放料—G2取料R", APickPutPara.PickG2R, (double)dinA_G2取料R.Value,
                val => APickPutPara.PickG2R = val);
            RecordParamChange("取放料—G3取料R", APickPutPara.PickG3R, (double)dinA_G3取料R.Value,
                val => APickPutPara.PickG3R = val);

            // B 侧
            RecordParamChange("取放料—G3放料Z(B侧)", BPickPutPara.G3PutZ, (double)dinB_G3放料Z.Value,
                val => BPickPutPara.G3PutZ = val);
            RecordParamChange("取放料—成品放料Z", BPickPutPara.ProPutZ, (double)dinB_成品放料Z.Value,
                val => BPickPutPara.ProPutZ = val);
            RecordParamChange("取放料—盖子取料Z", BPickPutPara.PickCapZ, (double)dinB_盖子取料Z.Value,
                val => BPickPutPara.PickCapZ = val);

            //===== 2026-12-18 新增：B 侧盖子取料R（固定值）；G3放料R/成品放料R 是只读镜像，不在这里写 =====
            RecordParamChange("取放料—盖子取料R", BPickPutPara.PickCapR, (double)dinB_盖子取料R.Value,
                val => BPickPutPara.PickCapR = val);

            // 上料/下料各三个吸头的下相机拍照位（数组参数）
            GetPhotoParaFromUI();

            //===== 2026-12-18 新增：放料R 运行期直接用该头下拍照R，这里把两个只读字段同步成同一个值，ini 里能对上 =====
            BPickPutPara.G3PutR = BPickPutPara.UnFeedDownPhotoR[0];
            BPickPutPara.ProPutR = BPickPutPara.UnFeedDownPhotoR[1];
        }

        /// <summary>
        /// 拍照位这类数组参数：按下标写回，值没变就不记变更（与标量参数同一套口径）。
        /// </summary>
        private void RecordArrayChange(string paramName, double[] arValue, int index, double newVal)
        {
            if (Math.Abs(arValue[index] - newVal) > 0.000001)
            {
                _mainForm?.AddModifyRecord(paramName, arValue[index].ToString("0.000"), newVal.ToString("0.000"));
                arValue[index] = newVal;
            }
        }

        /// <summary>界面 → 拍照位数组（上料/下料各 3 个吸头，每个 拍照Z / 拍照R）</summary>
        private void GetPhotoParaFromUI()
        {
            APickPutPara.EnsureArrays();
            //===== 2026-12-18 新增：B 侧拍照位改读 BPickPutPara，先补齐数组 =====
            BPickPutPara.EnsureArrays();

            // 上料
            //===== 2026-12-18 修改：X/Y 不再存本页（取旋转中心页），只写 Z / R；旧 X/Y 行保留在下面注释里 =====
            //RecordArrayChange("取放料—上料夹爪拍照X", APickPutPara.FeedDownPhotoX, 0, (double)dinFeed1X.Value);
            //RecordArrayChange("取放料—上料夹爪拍照Y", APickPutPara.FeedDownPhotoY, 0, (double)dinFeed1Y.Value);
            RecordArrayChange("取放料—上料夹爪拍照Z", APickPutPara.FeedDownPhotoZ, 0, (double)dinFeed1Z.Value);
            RecordArrayChange("取放料—上料夹爪拍照R", APickPutPara.FeedDownPhotoR, 0, (double)dinFeed1R.Value);
            //RecordArrayChange("取放料—上料G2吸头拍照X", APickPutPara.FeedDownPhotoX, 1, (double)dinFeed2X.Value);
            //RecordArrayChange("取放料—上料G2吸头拍照Y", APickPutPara.FeedDownPhotoY, 1, (double)dinFeed2Y.Value);
            RecordArrayChange("取放料—上料G2吸头拍照Z", APickPutPara.FeedDownPhotoZ, 1, (double)dinFeed2Z.Value);
            RecordArrayChange("取放料—上料G2吸头拍照R", APickPutPara.FeedDownPhotoR, 1, (double)dinFeed2R.Value);
            //RecordArrayChange("取放料—上料G3吸头拍照X", APickPutPara.FeedDownPhotoX, 2, (double)dinFeed3X.Value);
            //RecordArrayChange("取放料—上料G3吸头拍照Y", APickPutPara.FeedDownPhotoY, 2, (double)dinFeed3Y.Value);
            RecordArrayChange("取放料—上料G3吸头拍照Z", APickPutPara.FeedDownPhotoZ, 2, (double)dinFeed3Z.Value);
            RecordArrayChange("取放料—上料G3吸头拍照R", APickPutPara.FeedDownPhotoR, 2, (double)dinFeed3R.Value);

            // 下料
            //===== 2026-12-18 修改：X/Y 不再存本页；数据源从 APickPutPara 改为 BPickPutPara =====
            //RecordArrayChange("取放料—下料G3吸头拍照X", APickPutPara.UnFeedDownPhotoX, 0, (double)dinUnFeed1X.Value);
            //RecordArrayChange("取放料—下料G3吸头拍照Y", APickPutPara.UnFeedDownPhotoY, 0, (double)dinUnFeed1Y.Value);
            //RecordArrayChange("取放料—下料G3吸头拍照Z", APickPutPara.UnFeedDownPhotoZ, 0, (double)dinUnFeed1Z.Value);
            //RecordArrayChange("取放料—下料夹爪拍照X", APickPutPara.UnFeedDownPhotoX, 1, (double)dinUnFeed2X.Value);
            //RecordArrayChange("取放料—下料夹爪拍照Y", APickPutPara.UnFeedDownPhotoY, 1, (double)dinUnFeed2Y.Value);
            //RecordArrayChange("取放料—下料夹爪拍照Z", APickPutPara.UnFeedDownPhotoZ, 1, (double)dinUnFeed2Z.Value);
            //RecordArrayChange("取放料—下料盖子吸嘴拍照X", APickPutPara.UnFeedDownPhotoX, 2, (double)dinUnFeed3X.Value);
            //RecordArrayChange("取放料—下料盖子吸嘴拍照Y", APickPutPara.UnFeedDownPhotoY, 2, (double)dinUnFeed3Y.Value);
            //RecordArrayChange("取放料—下料盖子吸嘴拍照Z", APickPutPara.UnFeedDownPhotoZ, 2, (double)dinUnFeed3Z.Value);
            RecordArrayChange("取放料—下料G3吸头拍照Z", BPickPutPara.UnFeedDownPhotoZ, 0, (double)dinUnFeed1Z.Value);
            RecordArrayChange("取放料—下料G3吸头拍照R", BPickPutPara.UnFeedDownPhotoR, 0, (double)dinUnFeed1R.Value);
            RecordArrayChange("取放料—下料夹爪拍照Z", BPickPutPara.UnFeedDownPhotoZ, 1, (double)dinUnFeed2Z.Value);
            RecordArrayChange("取放料—下料夹爪拍照R", BPickPutPara.UnFeedDownPhotoR, 1, (double)dinUnFeed2R.Value);
            RecordArrayChange("取放料—下料盖子吸嘴拍照Z", BPickPutPara.UnFeedDownPhotoZ, 2, (double)dinUnFeed3Z.Value);
            RecordArrayChange("取放料—下料盖子吸嘴拍照R", BPickPutPara.UnFeedDownPhotoR, 2, (double)dinUnFeed3R.Value);

            // 上料/下料各吸头的扫码位置
            GetScanParaFromUI();
        }

        /// <summary>界面 → 扫码位数组（上料 3 支吸头、下料 2 支吸头，每个 X/Y/Z）</summary>
        private void GetScanParaFromUI()
        {
            APickPutPara.EnsureArrays();
            //===== 2026-12-18 新增：B 侧扫码位改读 BPickPutPara =====
            BPickPutPara.EnsureArrays();

            // 上料
            RecordArrayChange("取放料—上料夹爪扫码X", APickPutPara.FeedScanX, 0, (double)dinFeedScan1X.Value);
            RecordArrayChange("取放料—上料夹爪扫码Y", APickPutPara.FeedScanY, 0, (double)dinFeedScan1Y.Value);
            RecordArrayChange("取放料—上料夹爪扫码Z", APickPutPara.FeedScanZ, 0, (double)dinFeedScan1Z.Value);
            RecordArrayChange("取放料—上料G2吸头扫码X", APickPutPara.FeedScanX, 1, (double)dinFeedScan2X.Value);
            RecordArrayChange("取放料—上料G2吸头扫码Y", APickPutPara.FeedScanY, 1, (double)dinFeedScan2Y.Value);
            RecordArrayChange("取放料—上料G2吸头扫码Z", APickPutPara.FeedScanZ, 1, (double)dinFeedScan2Z.Value);
            RecordArrayChange("取放料—上料G3吸头扫码X", APickPutPara.FeedScanX, 2, (double)dinFeedScan3X.Value);
            RecordArrayChange("取放料—上料G3吸头扫码Y", APickPutPara.FeedScanY, 2, (double)dinFeedScan3Y.Value);
            RecordArrayChange("取放料—上料G3吸头扫码Z", APickPutPara.FeedScanZ, 2, (double)dinFeedScan3Z.Value);

            // 下料
            //===== 2026-12-18 修改：数据源从 APickPutPara 改为 BPickPutPara（旧行保留在下面注释里）=====
            //RecordArrayChange("取放料—下料G3吸头扫码X", APickPutPara.UnFeedScanX, 0, (double)dinUnFeedScan1X.Value);
            //RecordArrayChange("取放料—下料G3吸头扫码Y", APickPutPara.UnFeedScanY, 0, (double)dinUnFeedScan1Y.Value);
            //RecordArrayChange("取放料—下料G3吸头扫码Z", APickPutPara.UnFeedScanZ, 0, (double)dinUnFeedScan1Z.Value);
            //RecordArrayChange("取放料—下料夹爪扫码X", APickPutPara.UnFeedScanX, 1, (double)dinUnFeedScan2X.Value);
            //RecordArrayChange("取放料—下料夹爪扫码Y", APickPutPara.UnFeedScanY, 1, (double)dinUnFeedScan2Y.Value);
            //RecordArrayChange("取放料—下料夹爪扫码Z", APickPutPara.UnFeedScanZ, 1, (double)dinUnFeedScan2Z.Value);
            RecordArrayChange("取放料—下料G3吸头扫码X", BPickPutPara.UnFeedScanX, 0, (double)dinUnFeedScan1X.Value);
            RecordArrayChange("取放料—下料G3吸头扫码Y", BPickPutPara.UnFeedScanY, 0, (double)dinUnFeedScan1Y.Value);
            RecordArrayChange("取放料—下料G3吸头扫码Z", BPickPutPara.UnFeedScanZ, 0, (double)dinUnFeedScan1Z.Value);
            RecordArrayChange("取放料—下料夹爪扫码X", BPickPutPara.UnFeedScanX, 1, (double)dinUnFeedScan2X.Value);
            RecordArrayChange("取放料—下料夹爪扫码Y", BPickPutPara.UnFeedScanY, 1, (double)dinUnFeedScan2Y.Value);
            RecordArrayChange("取放料—下料夹爪扫码Z", BPickPutPara.UnFeedScanZ, 1, (double)dinUnFeedScan2Z.Value);
        }

        /// <summary>记录参数变更并更新静态参数（与其它参数页一致）</summary>
        private void RecordParamChange(string paramName, double oldVal, double newVal, Action<double> updateAction)
        {
            if (Math.Abs(oldVal - newVal) > 0.000001)
            {
                _mainForm?.AddModifyRecord(paramName, oldVal.ToString("0.000"), newVal.ToString("0.000"));
                updateAction?.Invoke(newVal);
            }
        }
        #endregion

        #region 写入当前位置 / 点表头移动轴（都走"该参数绑定的轴"）
        /// <summary>
        /// 点表头：把这个参数框里的数值对应的【绑定轴】走到该位置。
        /// 不再依赖"先在控制台里选一支轴"——选错了就是撞机，所以这里写死绑定；
        /// 同时把控制台切到这支轴，方便停下后直接用控制台点动微调。
        /// ===== 2026-12-18 修改：支持电爪旋转（Grip）与 R 列（单位 °）=====
        /// </summary>
        private void MoveAxisTo(DevComponents.Editors.DoubleInput din)
        {
            AxisBind bind;
            //if (!TryGetBind(din, out bind) || bind.Axis == null)
            if (!TryGetBind(din, out bind) || !bind.Valid)
            {
                _mainForm?.ShowMessage("该参数还没有绑定轴，无法移动！", 0);
                return;
            }
            if (!BaseCondition()) return;

            //===== 2026-12-18 修改：电爪旋转不在运动控制台里，只有 YKAxis 才切控制台 =====
            //YKAxis axis = bind.Axis;
            //SelectConsoleAxis(axis);
            if (bind.Axis != null) SelectConsoleAxis(bind.Axis);

            double dTar = (double)din.Value;
            //if (MessageBox.Show(OwnerWindow(),
            //        $"确定让【{AxisText(axis)}】移动到【{bind.Desc}】（{dTar:F3} mm）？",
            //        "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            if (MessageBox.Show(OwnerWindow(),
                    $"确定让【{bind.AxisText}】移动到【{bind.Desc}】（{dTar:F3} {bind.UnitText}）？",
                    "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            //axis.MoveAbsPosBaseManual(dTar);
            bind.MoveAbs(dTar);
        }

        /// <summary>
        /// 点「写入」：把这个参数框更新为该参数【绑定轴】的当前位置（只改界面，点保存才落盘）。
        /// ===== 2026-12-18 修改：支持电爪旋转（Grip）与 R 列（单位 °）=====
        /// </summary>
        private void WriteAxisPosTo(DevComponents.Editors.DoubleInput din)
        {
            AxisBind bind;
            //if (!TryGetBind(din, out bind) || bind.Axis == null)
            if (!TryGetBind(din, out bind) || !bind.Valid)
            {
                _mainForm?.ShowMessage("该参数还没有绑定轴，取不到位置！", 0);
                return;
            }
            if (!MainData.MotionCard0.m_bInitOK)
            {
                _mainForm?.ShowMessage("控制卡未连上，取不到轴当前位置！", 0);
                return;
            }

            //===== 2026-12-18 修改：电爪旋转不在运动控制台里，只有 YKAxis 才切控制台 =====
            //YKAxis axis = bind.Axis;
            //SelectConsoleAxis(axis);
            if (bind.Axis != null) SelectConsoleAxis(bind.Axis);

            //double dNow = axis.m_NowPosMm;
            double dNow = bind.NowPos;
            //if (MessageBox.Show(OwnerWindow(),
            //        $"确认把【{bind.Desc}】更新为【{AxisText(axis)}】的当前位置（{dNow:F3} mm）吗？\r\n（只改界面，点“保存”才写文件）",
            //        "位置更新确认", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
            if (MessageBox.Show(OwnerWindow(),
                    $"确认把【{bind.Desc}】更新为【{bind.AxisText}】的当前位置（{dNow:F3} {bind.UnitText}）吗？\r\n（只改界面，点“保存”才写文件）",
                    "位置更新确认", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
            {
                return;
            }

            din.Value = dNow;
        }

        /// <summary>弹确认框用的 Owner（页面可能被嵌入，没有主窗体时退回活动窗口）</summary>
        private IWin32Window OwnerWindow()
        {
            return (IWin32Window)_mainForm ?? Form.ActiveForm;
        }

        /// <summary>动轴前的安全条件（与料仓页一致：卡要连上、不能自动运行中）</summary>
        private bool BaseCondition()
        {
            try
            {
                if (!MainData.MotionCard0.m_bInitOK)
                {
                    MessageBox.Show("控制卡未连上！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information,
                        MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                    return false;
                }
                if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
                {
                    MessageBox.Show("设备正在自动运行中，无法进行此操作！", "提示");
                    return false;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #region 表头点击（绑定轴走到该参数位置）
        // A 侧取放料Z
        private void lblA_外壳取料Z_Click(object sender, EventArgs e) { MoveAxisTo(dinA_外壳取料Z); }
        private void lblA_G2放料Z_Click(object sender, EventArgs e) { MoveAxisTo(dinA_G2取料Z); }
        private void lblA_G3放料Z_Click(object sender, EventArgs e) { MoveAxisTo(dinA_G3取料Z); }

        //===== 2026-12-18 新增：A 侧取料R（点标题让 R 走到该值）=====
        private void lblA_外壳取料R_Click(object sender, EventArgs e) { MoveAxisTo(dinA_外壳取料R); }
        private void lblA_G2取料R_Click(object sender, EventArgs e) { MoveAxisTo(dinA_G2取料R); }
        private void lblA_G3取料R_Click(object sender, EventArgs e) { MoveAxisTo(dinA_G3取料R); }

        // B 侧取放料Z
        private void lblB_G3放料Z_Click(object sender, EventArgs e) { MoveAxisTo(dinB_G3放料Z); }
        private void lblB_成品放料Z_Click(object sender, EventArgs e) { MoveAxisTo(dinB_成品放料Z); }
        private void lblB_盖子取料Z_Click(object sender, EventArgs e) { MoveAxisTo(dinB_盖子取料Z); }

        //===== 2026-12-18 新增：B 侧盖子取料R（G3放料R / 成品放料R 是只读镜像，不响应点击）=====
        private void lblB_盖子取料R_Click(object sender, EventArgs e) { MoveAxisTo(dinB_盖子取料R); }

        // 上料拍照位
        //===== 2026-12-18 修改：X/Y 两列已删（取旋转中心页），旧事件保留在下面注释里 =====
        //private void lblFeed1X_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed1X); }
        //private void lblFeed1Y_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed1Y); }
        private void lblFeed1Z_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed1Z); }
        private void lblFeed1R_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed1R); }
        //private void lblFeed2X_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed2X); }
        //private void lblFeed2Y_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed2Y); }
        private void lblFeed2Z_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed2Z); }
        private void lblFeed2R_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed2R); }
        //private void lblFeed3X_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed3X); }
        //private void lblFeed3Y_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed3Y); }
        private void lblFeed3Z_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed3Z); }
        private void lblFeed3R_Click(object sender, EventArgs e) { MoveAxisTo(dinFeed3R); }

        // 下料拍照位
        //===== 2026-12-18 修改：X/Y 两列已删（取旋转中心页），旧事件保留在下面注释里 =====
        //private void lblUnFeed1X_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeed1X); }
        //private void lblUnFeed1Y_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeed1Y); }
        private void lblUnFeed1Z_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeed1Z); }
        private void lblUnFeed1R_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeed1R); }
        //private void lblUnFeed2X_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeed2X); }
        //private void lblUnFeed2Y_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeed2Y); }
        private void lblUnFeed2Z_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeed2Z); }
        private void lblUnFeed2R_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeed2R); }
        //private void lblUnFeed3X_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeed3X); }
        //private void lblUnFeed3Y_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeed3Y); }
        private void lblUnFeed3Z_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeed3Z); }
        private void lblUnFeed3R_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeed3R); }

        // 上料扫码位
        private void lblFeedScan1X_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan1X); }
        private void lblFeedScan1Y_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan1Y); }
        private void lblFeedScan1Z_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan1Z); }
        private void lblFeedScan2X_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan2X); }
        private void lblFeedScan2Y_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan2Y); }
        private void lblFeedScan2Z_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan2Z); }
        private void lblFeedScan3X_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan3X); }
        private void lblFeedScan3Y_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan3Y); }
        private void lblFeedScan3Z_Click(object sender, EventArgs e) { MoveAxisTo(dinFeedScan3Z); }

        // 下料扫码位
        private void lblUnFeedScan1X_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeedScan1X); }
        private void lblUnFeedScan1Y_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeedScan1Y); }
        private void lblUnFeedScan1Z_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeedScan1Z); }
        private void lblUnFeedScan2X_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeedScan2X); }
        private void lblUnFeedScan2Y_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeedScan2Y); }
        private void lblUnFeedScan2Z_Click(object sender, EventArgs e) { MoveAxisTo(dinUnFeedScan2Z); }
        #endregion

        #region 写入按钮（取绑定轴当前位置）
        // A 侧取放料Z
        private void btA_外壳取料Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinA_外壳取料Z); }
        private void btA_G2放料Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinA_G2取料Z); }
        private void btA_G3放料Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinA_G3取料Z); }

        //===== 2026-12-18 新增：A 侧取料R 写入 =====
        private void btA_外壳取料R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinA_外壳取料R); }
        private void btA_G2取料R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinA_G2取料R); }
        private void btA_G3取料R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinA_G3取料R); }

        // B 侧取放料Z
        private void btB_G3放料Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinB_G3放料Z); }
        private void btB_成品放料Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinB_成品放料Z); }
        private void btB_盖子取料Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinB_盖子取料Z); }

        //===== 2026-12-18 新增：B 侧盖子取料R 写入（G3放料R / 成品放料R 只读镜像，没有写入按钮）=====
        private void btB_盖子取料R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinB_盖子取料R); }

        // 上料拍照位
        //===== 2026-12-18 修改：X/Y 两列已删（取旋转中心页），旧事件保留在下面注释里 =====
        //private void btFeed1X_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed1X); }
        //private void btFeed1Y_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed1Y); }
        private void btFeed1Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed1Z); }
        private void btFeed1R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed1R); }
        //private void btFeed2X_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed2X); }
        //private void btFeed2Y_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed2Y); }
        private void btFeed2Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed2Z); }
        private void btFeed2R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed2R); }
        //private void btFeed3X_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed3X); }
        //private void btFeed3Y_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed3Y); }
        private void btFeed3Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed3Z); }
        private void btFeed3R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeed3R); }

        // 下料拍照位
        //===== 2026-12-18 修改：X/Y 两列已删（取旋转中心页），旧事件保留在下面注释里 =====
        //private void btUnFeed1X_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeed1X); }
        //private void btUnFeed1Y_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeed1Y); }
        private void btUnFeed1Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeed1Z); }
        private void btUnFeed1R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeed1R); }
        //private void btUnFeed2X_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeed2X); }
        //private void btUnFeed2Y_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeed2Y); }
        private void btUnFeed2Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeed2Z); }
        private void btUnFeed2R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeed2R); }
        //private void btUnFeed3X_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeed3X); }
        //private void btUnFeed3Y_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeed3Y); }
        private void btUnFeed3Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeed3Z); }
        private void btUnFeed3R_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeed3R); }

        // 上料扫码位
        private void btFeedScan1X_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan1X); }
        private void btFeedScan1Y_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan1Y); }
        private void btFeedScan1Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan1Z); }
        private void btFeedScan2X_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan2X); }
        private void btFeedScan2Y_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan2Y); }
        private void btFeedScan2Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan2Z); }
        private void btFeedScan3X_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan3X); }
        private void btFeedScan3Y_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan3Y); }
        private void btFeedScan3Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinFeedScan3Z); }

        // 下料扫码位
        private void btUnFeedScan1X_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeedScan1X); }
        private void btUnFeedScan1Y_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeedScan1Y); }
        private void btUnFeedScan1Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeedScan1Z); }
        private void btUnFeedScan2X_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeedScan2X); }
        private void btUnFeedScan2Y_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeedScan2Y); }
        private void btUnFeedScan2Z_Click(object sender, EventArgs e) { WriteAxisPosTo(dinUnFeedScan2Z); }
        #endregion

        #region 到位高亮（绑定轴停在该参数位置上就变绿）
        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (!MainData.MotionCard0.m_bInitOK) return;
                ShowInPosState();
            }
            catch
            {
                // 控制卡/轴未就绪时忽略，等下一个周期
            }
        }

        /// <summary>
        /// 每个参数只看它自己绑定的轴：到位就变绿。
        /// 以前是"只看控制台里选中的那支轴"，同页 20 支轴只有一个能判断，容易误判。
        /// </summary>
        private void ShowInPosState()
        {
            if (_bind == null) return;

            foreach (KeyValuePair<DevComponents.Editors.DoubleInput, AxisBind> kv in _bind)
            {
                AxisBind bind = kv.Value;
                if (bind.Header == null) continue;
                //===== 2026-12-18 修改：支持电爪旋转（bind.Valid），到位判断改用 AxisBind 统一读位置/容差 =====
                //SetLabelInPos(bind.Header, bind.Axis != null && IsAxisAt(bind.Axis, (double)kv.Key.Value));
                SetLabelInPos(bind.Header, bind.Valid && IsAxisAt(bind, (double)kv.Key.Value));
            }
        }

        //===== 2026-12-18 修改：旧版只认 YKAxis；新版按 AxisBind 统一判断（YKAxis / YKGripperRot 都能用）=====
        ///// <summary>轴是否停在该位置（容差优先用轴自己的 m_AllowDeviation）</summary>
        //private static bool IsAxisAt(YKAxis axis, double tarPos)
        //{
        //    if (axis == null) return false;
        //
        //    double tol = axis.m_AllowDeviation > 0 ? axis.m_AllowDeviation : DefaultPosToleranceMm;
        //    return Math.Abs(axis.m_NowPosMm - tarPos) <= tol;
        //}
        /// <summary>执行器（轴或电爪旋转）是否停在该位置（容差优先用执行器自己的 允许偏差，R 默认 1°、Z 默认 0.05mm）</summary>
        private static bool IsAxisAt(AxisBind bind, double tarPos)
        {
            if (bind == null || !bind.Valid) return false;
            return Math.Abs(bind.NowPos - tarPos) <= bind.AllowDeviation;
        }

        private static void SetLabelInPos(DevComponents.DotNetBar.LabelX lbl, bool bInPos)
        {
            if (lbl == null) return;

            Color back = bInPos ? Color.LightGreen : Color.Transparent;
            if (lbl.BackColor != back)
            {
                lbl.BackColor = back;
            }
        }
        #endregion

        #region 保存 / 读取 / 恢复默认
        /// <summary>这几个参数按产品存，没加载产品就无从读写</summary>
        private bool CheckProductLoaded()
        {
            if (string.IsNullOrWhiteSpace(CPath.TrayParaFolderPath))
            {
                _mainForm?.ShowMessage("未加载产品，无法读写料盘取放料参数！", 0);
                return false;
            }
            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!CheckProductLoaded()) return;

                GetParaFromUI();
                if (!PickPutParaFile.Write(CPath.TrayParaFolderPath))
                {
                    _mainForm?.ShowMessage("参数保存失败，详见日志！", 0);
                    return;
                }

                ShowParaToUI();
                C_MessageBoxTimeOut.Show("参数保存成功", "提示", SaveSuccessDelay);
            }
            catch (Exception ex)
            {
                _mainForm?.ShowMessage($"参数保存失败：{ex.Message}", 0);
            }
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            try
            {
                if (!CheckProductLoaded()) return;

                string strPath = PickPutParaFile.GetPath(CPath.TrayParaFolderPath);
                if (!File.Exists(strPath))
                {
                    _mainForm?.ShowMessage("参数文件不存在，当前产品还没有保存过取放料参数！", 0);
                    return;
                }

                if (!PickPutParaFile.Read(CPath.TrayParaFolderPath))
                {
                    _mainForm?.ShowMessage("参数读取失败，详见日志！", 0);
                    return;
                }

                ShowParaToUI();
                C_MessageBoxTimeOut.Show("参数读取成功", "提示", SaveSuccessDelay);
            }
            catch (Exception ex)
            {
                _mainForm?.ShowMessage($"参数读取失败：{ex.Message}", 0);
            }
        }

        private void btnDefault_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(OwnerWindow(),
                    "确定把界面上的取放料Z参数全部恢复为默认值(0)吗？\r\n（只改界面，点“保存”才会写文件）",
                    "恢复默认值", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            APickPutPara.SetDefault();
            BPickPutPara.SetDefault();
            ShowParaToUI();
        }
        #endregion
    }
}
