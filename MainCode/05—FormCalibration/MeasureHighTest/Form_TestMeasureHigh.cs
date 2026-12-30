using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevComponents.DotNetBar;
//using ViewROI;
using HalconDotNet;
using System.Threading;
using System.Diagnostics;
using System.IO;
using MotionCardDll.YK;
using Tool;
using AttachMachine.HardWare;
using VisionTool;
using System.Threading.Tasks;
using ViewWindow.Model;
using YKCat2;

namespace AttachMachine
{
    /// <summary>
    /// 转盘测高测试窗口（2026-12-27 完善）：
    ///   选转盘（左转盘 / 右转盘）→ 测量位置（表格哪一列 位置1~6）→ 初始穴位（第一行的穴号 1~8）→
    ///   点【穴位一键测量】起后台线程逐穴测高，循环 8 个穴位：
    ///     读一次测高（左转盘读 A3 测头 ID01，右转盘读 B6 测头 ID03）
    ///     → 写入表格该穴位的「位置N」列 + 写入 MachineHighMeasPara.HighTable
    ///     → 转盘 R 轴按手动速度转 45°（下一穴）→ 停稳后继续；测完第 8 个穴位不再转。
    ///   测完（含中途停止 / 失败）自动保存到 MachineParameter\MeasureHighData.ini：
    ///     左转盘 [Left_Base] + [Left_Hole1]..[Left_Hole8]；右转盘 [Right_Base] + [Right_Hole1]..[Right_Hole8]。
    ///   点【保存】可手动把左/右两份一起写盘。
    ///
    /// 线程安全：测头读取（阻塞 TCP）与转盘转动等待都在后台线程；表格/状态标签通过 BeginInvoke 回 UI 线程；
    /// 停止采用协作式（OneKeyPutCheckFlag = false，转动等待循环里 StopMove 后退出），不 Thread.Abort。
    /// </summary>
    public partial class Form_TestMeasureHigh : DevComponents.DotNetBar.Metro.MetroForm
    {

        Thread Thread_PutAndCheck;
        //===== 2026-12-27 修改：加 volatile（测量线程轮询停止标志，避免 JIT 缓存读值；旧行保留在下面注释里）=====
        //public bool OneKeyPutCheckFlag = false;
        public volatile bool OneKeyPutCheckFlag = false;

        public delegate void UpdateDataDelegate();
        public delegate void UpdateImageShowDelegate();


        //private DisPenseTeachPara _para ;
        //public List<ROILine> ROI_LineCheckList = new List<ROILine>();


        public YKAxis RotateAxis = null;

  
        public YKAxis AxisX = null;
        public YKAxis AxisY = null;      
        public YKAxis AxisZ = null;

        //全局变量
        public HImage CameraImg = new HImage();

        VisionAbstract InspectGlue = null;

        //===== 2026-12-27 新增：转盘测高字段 =====
        /// <summary>转盘每格角度：8 个穴位均布 = 360/8 = 45°</summary>
        private const double TurntableStepDeg = 360.0 / MachineHighMeasPara.HoleCount;
        /// <summary>转盘相对转一格（45°）到位等待超时(ms)</summary>
        private const int TurntableMoveTimeoutMs = 10000;
        /// <summary>转盘停稳后到读下一个穴位测高之间的稳定延时(ms)，避开停稳瞬间的抖动</summary>
        private const int TurntableSettleDelayMs = 400;
        //===== 2026-12-28 新增：转过 360° 重设位置后等卡刷新实际位置再读，避免下一条相对移动拿到旧位置算出错目标（旧代码见下方注释）=====
        //private const int TurntablePosResetDelayMs = 0;
        private const int TurntablePosResetDelayMs = 300;

        /// <summary>左 / 右转盘测高数据（共用 Machine.MeasureHighDataPath 一个 ini，按节名前缀 Left_/Right_ 区分）</summary>
        private readonly MachineHighMeasPara _paraLeft = new MachineHighMeasPara(MachineHighMeasPara.LeftTableName);
        private readonly MachineHighMeasPara _paraRight = new MachineHighMeasPara(MachineHighMeasPara.RightTableName);

        /// <summary>窗口数据是否已初始化完（Load 完成前下拉框事件不刷表）</summary>
        private bool _formInited = false;

        // 本次测量启动时在 UI 线程取好的参数快照（测量线程只读，避免跨线程读控件）
        private int _runTableIndex = 0;   // 0=左转盘 1=右转盘
        private int _runPosNo = 1;        // 测量位置 1~6（写入表格哪一列）
        private int _runStartHole = 1;    // 初始穴位 1~8

        //===== 2026-12-28 新增：测量位置 XYZ（6 个位置 × X/Y/Z）编辑 / 移动到点位 / 保存 =====
        /// <summary>移动到测量位置时单轴等待超时(ms)</summary>
        private const int XyzMoveTimeoutMs = 15000;
        /// <summary>Z 下到测量位停稳后延时(ms)，等激光读数稳定</summary>
        private const int XyzSettleDelayMs = 200;
        /// <summary>手动「移动到该位置」后台任务是否在跑</summary>
        private volatile bool _moveXyzBusy = false;
        /// <summary>窗口正在关闭（手动移动任务据此取消，不再下发后续轴动作）</summary>
        private volatile bool _formClosing = false;
        /// <summary>XYZ 表格当前显示的是哪个转盘（0=左 1=右）</summary>
        private int _posGridTableIndex = -1;
        /// <summary>程序刷新/联动选中时置 true，屏蔽表格与「测量位置选择」的互相触发</summary>
        private bool _syncingPosSel = false;


     

        public Form_TestMeasureHigh()  
        {
            //===== 2026-12-27 修改：无参构造原来什么都没做，直接 new 这个构造会得到空窗体；补 InitializeComponent（旧代码保留在下面注释里）=====
            //【修改前原文】public Form_TestMeasureHigh()  {  }
            InitializeComponent();
        }
   
        public void UseLevelSetForm(int UserLevel)
        {
            if (UserLevel == (int)User.UserLevelEnum.Manager)
            {
                this.Enabled = true;
            }
            else
            {
                this.Enabled = false;
            }
        }
        private void Form_UpDownRelation_Load(object sender, EventArgs e)
        {
            //===== 2026-12-27 修改：Load 原来空着；现在初始化转盘下拉、读测高数据、建 8 行表格（旧行为：什么都不做）=====
            if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
            try
            {
                LoadMeasureData();
                if (cmbTurntable.Items.Count > 0) cmbTurntable.SelectedIndex = 0;   // 默认左转盘
                BuildGridRows();
                RefreshGridFromPara();
                _formInited = true;
                timer1_Tick(null, EventArgs.Empty);
                SetStatus("就绪：选好转盘 / 测量位置 / 初始穴位后点【穴位一键测量】", false);
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"[转盘测高] 窗口初始化失败：{ex.Message}");
                SetStatus("初始化失败：" + ex.Message, true);
            }
        }


        private void btn_SavePara_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsMeasureRunning())
                {
                    MessageBox.Show(this, "正在测量中，请先停止测量再保存！", "转盘测高", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                //===== 2026-12-28 新增：保存前先把 XYZ 表格里未提交的坐标收回当前转盘参数，避免改了没保存 =====
                CollectPosGridToPara(cmbTurntable.SelectedIndex == 1 ? 1 : 0);
                bool okLeft = _paraLeft.WriteToFile(Machine.MeasureHighDataPath);
                bool okRight = _paraRight.WriteToFile(Machine.MeasureHighDataPath);
                if (okLeft && okRight)
                {
                    Logger.GetInstance().Info($"[转盘测高] 保存成功：{Machine.MeasureHighDataPath}（左/右转盘各 8 穴位 × 6 位置）");
                    C_MessageBoxTimeOut.Show("参数保存成功", "提示", 700);
                    SetStatus($"已保存：{Machine.MeasureHighDataPath}", false);
                }
                else
                {
                    string strMsg = $"保存失败：左转盘={(okLeft ? "成功" : "失败")}，右转盘={(okRight ? "成功" : "失败")}\r\n文件：{Machine.MeasureHighDataPath}";
                    Logger.GetInstance().Error("[转盘测高] " + strMsg);
                    MessageBox.Show(this, strMsg, "转盘测高", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    SetStatus(strMsg, true);
                }
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"[转盘测高] 保存异常：{ex.Message}");
                MessageBox.Show(this, "保存异常：" + ex.Message, "转盘测高", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetStatus("保存异常：" + ex.Message, true);
            }
        }

        private void doubleInput1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void BtnHoleMeasure_Click(object sender, EventArgs e)
        {
            //===== 2026-12-27 修改：按钮原来空着；现在实现「穴位一键测量」：前置检查 → 确认 → 后台线程测 8 个穴位
            //      （旧代码保留在下面注释里）=====
            //【修改前原文】private void BtnHoleMeasure_Click(...) { }

            //===== 2026-12-28 新增：手动「移动到该位置」过程中不允许启动穴位测量 =====
            if (_moveXyzBusy)
            {
                MessageBox.Show(this, "正在移动到测量位置，请等移动完成后再测量！", "转盘测高", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!IsMeasureRunning())
            {
                Memory.TempMeasureHeigh = true;
                string strErr = CheckMeasureCondition();
                if (strErr != "")
                {
                    //===== 2026-12-28 新增：前置检查没通过就撤销测高安全屏蔽，避免 Z 轴安全高度判断一直被屏蔽 =====
                    Memory.TempMeasureHeigh = false;
                    MessageBox.Show(this, strErr, "转盘测高", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    SetStatus("不能开始：" + strErr, true);
                    return;
                }
            }

            int tableIndex = cmbTurntable.SelectedIndex < 0 ? 0 : cmbTurntable.SelectedIndex;
            string strTable = TurntableDisplayName(tableIndex);
            int posNo = (int)intPosindex.Value;
            int startHole = (int)intStartIndex.Value;
            string strSensor = MainData.MeasureHighNames[GetTurntableSensorIndex(tableIndex)];
            //===== 2026-12-28 新增：确认框显示所选测量位置的 XYZ 坐标（全 0 = 未示教，测量时不移动轴）=====
            MachineHighMeasPara paraCfm = GetPara(tableIndex);
            double cfmX = paraCfm.GetPosX(posNo), cfmY = paraCfm.GetPosY(posNo), cfmZ = paraCfm.GetPosZ(posNo);
            string strPosXyz = (cfmX == 0 && cfmY == 0 && cfmZ == 0)
                ? "未设置（X/Y/Z 全 0，测量前不移动轴）"
                : $"X={cfmX:0.000}  Y={cfmY:0.000}  Z={cfmZ:0.000}（测量前先移动到该点）";
            string strConfirm =
                $"确认对【{strTable}】开始穴位自动测量？\r\n"
                + $"测量位置：位置{posNo}（写入表格「位置{posNo}」列）    初始穴位：{startHole}\r\n"
                + $"测头：{strSensor}\r\n"
                + $"测量位置{posNo}坐标：{strPosXyz}\r\n"
                + $"流程：每测一个穴位读一次测高 → {strTable}转 {TurntableStepDeg:0}°（共 {MachineHighMeasPara.HoleCount} 个穴位，最后一个测完不再转）\r\n"
                + $"测完自动保存到：{Machine.MeasureHighDataPath}";

            ToggleOneKeyFlow(BtnHoleMeasure,
                strConfirm,
                "穴位自动测量",
                "正在测量中，确定停止？\r\n（已测到的数据会保留并自动保存）",
                () =>
                {
                    // 启动前在 UI 线程把参数取好，测量线程只读这些快照
                    _runTableIndex = cmbTurntable.SelectedIndex < 0 ? 0 : cmbTurntable.SelectedIndex;
                    _runPosNo = (int)intPosindex.Value;
                    _runStartHole = (int)intStartIndex.Value;
                    SetMeasureUiEnabled(false);
                },
                MeasureHoleWorker);

            //===== 2026-12-28 新增：在确认框点了「否」没真正开始测量时，撤销测高安全屏蔽 =====
            if (!IsMeasureRunning())
                Memory.TempMeasureHeigh = false;
        }


        private void ToggleOneKeyFlow(DevComponents.DotNetBar.ButtonX btn, string startConfirm, string stepName, string stopConfirm, Action initBeforeStart, ThreadStart worker)
        {
            try
            {
                if (!OneKeyPutCheckFlag && Thread_PutAndCheck == null)
                {
                    //===== 2026-12-27 修改：确认框指定 owner=this（弹出在本窗体上，旧代码保留在下面注释里）=====
                    if (MessageBox.Show(this, startConfirm, "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                    {
                        return;
                    }
                    btn.ColorTable = DevComponents.DotNetBar.eButtonColor.Office2007WithBackground;
                    OneKeyPutCheckFlag = true;
                    //设置起始步骤
                    OneKeyMoveProcess.StepStr = stepName;
                    OneKeyMoveProcess.ResultStr = "";
                    if (initBeforeStart != null)
                    {
                        initBeforeStart();
                    }
                    Thread_PutAndCheck = new Thread(worker);
                    //===== 2026-12-27 新增：给线程起名（调试/日志里能认出是穴位测高线程）=====
                    Thread_PutAndCheck.Name = "MeasureHoleWorker";
                    Thread_PutAndCheck.Priority = ThreadPriority.Normal;
                    Thread_PutAndCheck.IsBackground = true;
                    Thread_PutAndCheck.Start();
                }
                else if (OneKeyPutCheckFlag || Thread_PutAndCheck != null)
                {
                    //===== 2026-12-27 修改：确认框指定 owner=this（旧代码保留在下面注释里）=====
                    if (MessageBox.Show(this, stopConfirm, "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    {
                        //确定结束运动
                        return;
                    }
                    StopOneKeyFlow();
                }
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"[转盘测高] 启动/停止测量流程异常：{ex}");
                Form_Main.Instance()?.ShowMessage("程序出错catch!");
            }
        }

        private void StopOneKeyFlow()
        {
            Memory.TempMeasureHeigh = false;
            OneKeyPutCheckFlag = false;
            SetStatus("正在停止测量（等当前动作收尾、保存数据）…", false);
            // 按钮颜色/控件/表格/状态在测量线程 finally 的 PostUi 里统一复位（见 MeasureHoleWorker）
        }


        #region ===== 2026-12-27 新增：转盘测高（数据 / 表格 / 线程 / 运动）=====

        private static string TurntableDisplayName(int tableIndex)
        {
            return tableIndex == 0 ? MachineHighMeasPara.LeftTableName : MachineHighMeasPara.RightTableName;
        }

        /// <summary>转盘下拉序号 → 转盘 R 轴（0=左转盘 LeftTurntableR，1=右转盘 RightTurntableR）</summary>
        private static YKAxis GetTurntableAxis(int tableIndex)
        {
            return tableIndex == 0 ? MainData.LeftTurntableR : MainData.RightTurntableR;
        }

        /// <summary>转盘 → 测头下标：左转盘=A3（下标0/ID01），右转盘=B6（下标2/ID03）（2026-12-27 用户确认）</summary>
        private static int GetTurntableSensorIndex(int tableIndex)
        {
            return tableIndex == 0 ? 0 : 2;
        }

        private MachineHighMeasPara GetPara(int tableIndex)
        {
            return tableIndex == 0 ? _paraLeft : _paraRight;
        }

        /// <summary>当前下拉所选转盘的测高表</summary>
        private MachineHighMeasPara CurrentPara
        {
            get { return GetPara(cmbTurntable.SelectedIndex == 1 ? 1 : 0); }
        }

        private bool IsMeasureRunning()
        {
            return OneKeyPutCheckFlag || Thread_PutAndCheck != null;
        }

        /// <summary>读盘：MachineParameter\MeasureHighData.ini → 左/右转盘两张表（文件不存在保持全 0）</summary>
        private void LoadMeasureData()
        {
            string strPath = Machine.MeasureHighDataPath;
            bool bFile = File.Exists(strPath);
            bool okLeft = _paraLeft.ReadFromFile(strPath);
            bool okRight = _paraRight.ReadFromFile(strPath);
            Logger.GetInstance().Info($"[转盘测高] 读取 {strPath}：文件{(bFile ? "存在" : "不存在")}，左转盘{(okLeft ? "读取成功" : "无数据/读取失败")}，右转盘{(okRight ? "读取成功" : "无数据/读取失败")}");
        }

        /// <summary>表格固定 8 行：穴号 1~8，数据列先清空</summary>
        private void BuildGridRows()
        {
            dataGridViewX1.Rows.Clear();
            for (int holeNo = 1; holeNo <= MachineHighMeasPara.HoleCount; holeNo++)
            {
                int idx = dataGridViewX1.Rows.Add();
                dataGridViewX1.Rows[idx].Cells[0].Value = holeNo.ToString();
                for (int col = 1; col < dataGridViewX1.Columns.Count; col++)
                    dataGridViewX1.Rows[idx].Cells[col].Value = "";
            }
        }

        /// <summary>把当前转盘（下拉所选）的参数表刷到表格：没测过的 0 显示空白，有值的显示 4 位小数</summary>
        private void RefreshGridFromPara()
        {
            if (cmbTurntable.SelectedIndex < 0) return;
            if (dataGridViewX1.Rows.Count != MachineHighMeasPara.HoleCount) BuildGridRows();

            MachineHighMeasPara para = CurrentPara;
            for (int holeNo = 1; holeNo <= MachineHighMeasPara.HoleCount; holeNo++)
            {
                int row = holeNo - 1;
                if (row >= dataGridViewX1.Rows.Count) break;
                for (int posNo = 1; posNo <= MachineHighMeasPara.PosCount; posNo++)
                {
                    int col = posNo;   // 列 0 = 穴号；列 1~6 = 位置1~位置6
                    if (col >= dataGridViewX1.Columns.Count) continue;
                    double dVal = para.GetHigh(holeNo, posNo);
                    dataGridViewX1.Rows[row].Cells[col].Value = (dVal == 0) ? "" : dVal.ToString("0.0000");
                }
            }
            //===== 2026-12-28 新增：顺带把当前转盘的 6 个位置 XYZ 刷到下方表格 =====
            RefreshPosGridFromPara();
        }

        /// <summary>切换转盘：把该转盘的表刷到表格（测量中下拉框已禁用，不会进来）</summary>
        private void cmbTurntable_SelectedIndexChanged(object sender, EventArgs e)
        {
            //===== 2026-12-28 修改：手动移动中也禁止切换转盘（旧行保留在下面注释里）=====
            //if (!_formInited || IsMeasureRunning()) return;
            if (!_formInited || IsMeasureRunning() || _moveXyzBusy) return;
            try
            {
                //===== 2026-12-28 新增：切换转盘前，先把上一个转盘在 XYZ 表格里未提交的编辑收回它自己的参数 =====
                if (_posGridTableIndex >= 0 && _posGridTableIndex != cmbTurntable.SelectedIndex)
                    CollectPosGridToPara(_posGridTableIndex);
                RefreshGridFromPara();
                int idx = cmbTurntable.SelectedIndex;
                string strSensor = idx >= 0 ? MainData.MeasureHighNames[GetTurntableSensorIndex(idx)] : "--";
                SetStatus($"就绪：当前【{TurntableDisplayName(idx)}】，测头={strSensor}；选好测量位置/初始穴位后点【穴位一键测量】", false);
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"[转盘测高] 切换转盘失败：{ex.Message}");
            }
        }

        /// <summary>开始前检查：返回空串 = 可以测，否则返回不能测的原因</summary>
        private string CheckMeasureCondition()
        {
            if (!MainData.MotionCard0.m_bInitOK) return "运动控制卡未连接，无法测量！";
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
                return "设备正在自动运行中，无法测量！请先暂停或停止设备。";
            if (cmbTurntable.SelectedIndex < 0) return "请先选择转盘（左转盘 / 右转盘）！";

            int tableIndex = cmbTurntable.SelectedIndex;
            YKAxis axis = GetTurntableAxis(tableIndex);
            if (axis == null) return "未找到所选转盘的 R 轴！";
            if (!axis.m_bHomeDone) return $"【{axis.m_strName}】还没有回原点，不能转动测量！";
            if (Alarm.Axis报警[axis.m_AxisID]) return $"【{axis.m_strName}】处于报警状态，不能转动测量！";
            if (!IsTableRotateSafe(tableIndex))
                return $"转盘转动安全联锁未通过，请确认该转盘各工位气缸已回原位、Z 轴已抬到等待位、主气压正常：\r\n{GetTableUnsafeStations(tableIndex)}";
            return "";
        }

        /// <summary>转盘安全联锁：A 盘查 A1~A6（TableACanRotate），B 盘查 B1~B8（TableBCanRotate），与自动流程转盘前同一套判断</summary>
        private static bool IsTableRotateSafe(int tableIndex)
        {
            return tableIndex == 0 ? MainProcess.TableACanRotate() : MainProcess.TableBCanRotate();
        }

        /// <summary>列出所选转盘当前不在安全位的对象（只用于提示；判据与自动流程转盘联锁一致，自己拼清单不走共享明细缓冲）</summary>
        private static string GetTableUnsafeStations(int tableIndex)
        {
            List<string> items = new List<string>();
            if (tableIndex == 0)
            {
                if (!MainProcess.CanRotate_TableAHardware()) items.Add("A转盘本体(未停稳/主气压NG)");
                if (!MainProcess.CanRotate_A1Load()) items.Add("A1上料");
                if (!MainProcess.CanRotate_A3Glue()) items.Add("A3涂脂");
                if (!MainProcess.CanRotate_A4Ball()) items.Add("A4装珠");
                if (!MainProcess.CanRotate_A5Lens()) items.Add("A5组装");
                if (!MainProcess.CanRotate_A6Grease()) items.Add("A6涂脂");
            }
            else
            {
                if (!MainProcess.CanRotate_TableBHardware()) items.Add("B转盘本体(未停稳/主气压NG)");
                if (!MainProcess.CanRotate_B1LoadUnload()) items.Add("B1上下料");
                if (!MainProcess.CanRotate_B2Flip()) items.Add("B2翻转");
                if (!MainProcess.CanRotate_B4Ball()) items.Add("B4装珠");
                if (!MainProcess.CanRotate_B5Assembly()) items.Add("B5组装");
                if (!MainProcess.CanRotate_B6Grease()) items.Add("B6涂胶");
                if (!MainProcess.CanRotate_B7Baking()) items.Add("B7固化");
                if (!MainProcess.CanRotate_B8Flip()) items.Add("B8翻转");
            }
            return items.Count == 0 ? "（明细未列出，请检查气缸原点/Z轴等待位/主气压）" : string.Join("、", items);
        }

        /// <summary>
        /// 穴位自动测量线程体：循环 8 个穴位 —— 读测高 → 写参数表 + 刷表格 → 转盘转 45°（最后一个不转）。
        /// 结束（完成 / 停止 / 失败）后统一把当前转盘数据写盘，并回 UI 线程复位按钮/控件/表格/状态。
        /// </summary>
        private void MeasureHoleWorker()
        {
            int tableIndex = _runTableIndex;
            int posNo = _runPosNo;
            int startHole = _runStartHole;
            string strTable = TurntableDisplayName(tableIndex);
            YKAxis axis = GetTurntableAxis(tableIndex);
            MachineHighMeasPara para = GetPara(tableIndex);
            int sensorIndex = GetTurntableSensorIndex(tableIndex);
            string strSensor = MainData.MeasureHighNames[sensorIndex];

            int doneCount = 0;
            string failMsg = "";
            bool bStopped = false;

            Logger.GetInstance().Info($"[转盘测高] {strTable} 开始穴位自动测量：位置{posNo}，初始穴位{startHole}，测头={strSensor}");

            //===== 2026-12-28 新增：测量前先移动到所选测量位置的 XYZ（X/Y/Z 全 0 = 未示教，跳过移动、按当前轴位置测）=====
            bool bMoveTried = false;
            try
            {
                double posX = para.GetPosX(posNo), posY = para.GetPosY(posNo), posZ = para.GetPosZ(posNo);
                if (posX == 0 && posY == 0 && posZ == 0)
                {
                    Logger.GetInstance().Warning($"[转盘测高] {strTable} 位置{posNo} 未设置 XYZ 坐标（全0），不移动测高工位轴，按当前轴位置测量");
                    PostStatus($"正在测量：{strTable} 位置{posNo} 未设置坐标，按当前轴位置测高…", false);
                }
                else
                {
                    PostStatus($"正在测量：{strTable} 位置{posNo}，先移动到 X={posX:0.000} Y={posY:0.000} Z={posZ:0.000}…", false);
                    bMoveTried = true;   //只要下发过移动，finally 里就把 Z 抬回等待位（中途停止/失败也抬）
                    string strMoveErr = MoveToMeasureXyz(tableIndex, posNo, posX, posY, posZ, false);
                    if (strMoveErr != "")
                    {
                        if (!OneKeyPutCheckFlag) bStopped = true;
                        else failMsg = "移动到测量位置失败：" + strMoveErr;
                    }
                }
            }
            catch (Exception ex)
            {
                failMsg = "移动到测量位置异常：" + ex.Message;
                Logger.GetInstance().Error($"[转盘测高] {strTable} 移动到测量位置异常：{ex}");
            }

            try
            {
                for (int i = 0; i < MachineHighMeasPara.HoleCount && failMsg == "" && !bStopped; i++)
                {
                    if (!OneKeyPutCheckFlag) { bStopped = true; break; }
                    int holeNo = ((startHole - 1 + i) % MachineHighMeasPara.HoleCount) + 1;
                    PostStatus($"正在测量：{strTable} 穴位{holeNo}（{i + 1}/{MachineHighMeasPara.HoleCount}）读测高中…", false);

                    //---- 1、读该穴位测高值 ----
                    double dHigh;
                    bool bReadOk = MainData.ReadHigh(sensorIndex, out dHigh);
                    if (!bReadOk)
                    {
                        failMsg = $"穴位{holeNo} 测高读取失败：{MainData.MeasureHighArry[sensorIndex].m_LastError}";
                        Logger.GetInstance().Error($"[转盘测高] {strTable} {failMsg}");
                        break;
                    }

                    double dValue = Math.Round(dHigh, 4);
                    para.SetHigh(holeNo, posNo, dValue);
                    doneCount++;

                    //---- 2、写表格（回 UI 线程；先存局部副本，避免循环里后续改动影响闭包）----
                    int rowIndex = holeNo - 1;
                    int colIndex = posNo;
                    string strValue = dValue.ToString("0.000");
                    PostUi(() =>
                    {
                        if (rowIndex >= 0 && rowIndex < dataGridViewX1.Rows.Count
                            && colIndex >= 0 && colIndex < dataGridViewX1.Columns.Count)
                        {
                            dataGridViewX1.Rows[rowIndex].Cells[colIndex].Value = strValue;
                        }
                    });
                    Logger.GetInstance().Info($"[转盘测高] {strTable} 位置{posNo} 穴位{holeNo} 测高={strValue} mm");

                    //---- 3、还有下一个穴位才转盘（第 8 个穴位测完不再转）----
                    if (i < MachineHighMeasPara.HoleCount - 1)
                    {
                        if (!OneKeyPutCheckFlag) { bStopped = true; break; }

                        PostStatus($"正在测量：{strTable} 穴位{holeNo} 完成，转盘转 {TurntableStepDeg:0}°…", false);
                        string strRotErr = RotateTurntableOneStep(axis, tableIndex);
                        if (strRotErr != "")
                        {
                            if (!OneKeyPutCheckFlag) { bStopped = true; break; }   // 停止请求导致的中断
                            failMsg = strRotErr;
                            Logger.GetInstance().Error($"[转盘测高] {strTable} 转盘失败：{strRotErr}");
                            break;
                        }
                        // 停稳后稍等再读下一个穴位
                        if (TurntableSettleDelayMs > 0) Thread.Sleep(TurntableSettleDelayMs);
                    }
                }
            }
            catch (Exception ex)
            {
                failMsg = "测量线程异常：" + ex.Message;
                Logger.GetInstance().Error($"[转盘测高] {strTable} 测量线程异常：{ex}");
            }
            finally
            {
                if (bMoveTried)
                {
                    try
                    {
                        YKAxis axisZ = GetMeasureAxis(tableIndex, 2);
                        if (axisZ != null)
                        {
                            double waitZ = GetMeasureWaitZ(tableIndex);
                            PostStatus($"测量结束：{strTable} Z 轴抬回等待位…", false);
                            if (axisZ.MoveAbsPosBaseManual(waitZ))
                            {
                                string strLiftErr;
                                WaitAxisAtTarget(axisZ, waitZ, XyzMoveTimeoutMs, null, out strLiftErr);
                                if (strLiftErr != "")
                                    Logger.GetInstance().Warning($"[转盘测高] {strTable} 测完抬 Z 回等待位失败：{strLiftErr}");
                            }
                            else
                            {
                                Logger.GetInstance().Warning($"[转盘测高] {strTable} 测完抬 Z 回等待位指令下发失败（轴正忙或未使能）");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.GetInstance().Error($"[转盘测高] {strTable} 测完抬 Z 回等待位异常：{ex.Message}");
                    }
                }
                Memory.TempMeasureHeigh = false;

                //---- 4、写盘（完成 / 停止 / 失败都把已测到的数据保存到 MachineParameter\MeasureHighData.ini）----
                bool bSaved = false;
                try { bSaved = para.WriteToFile(Machine.MeasureHighDataPath); }
                catch (Exception ex) { Logger.GetInstance().Error($"[转盘测高] {strTable} 保存异常：{ex.Message}"); }

                string finishMsg;
                if (failMsg != "")
                    finishMsg = $"失败（已测 {doneCount}/{MachineHighMeasPara.HoleCount}，保存{(bSaved ? "成功" : "失败")}）：{failMsg}";
                else if (bStopped)
                    finishMsg = $"已停止（已测 {doneCount}/{MachineHighMeasPara.HoleCount}，保存{(bSaved ? "成功" : "失败")}）";
                else
                    finishMsg = $"完成：{strTable} 位置{posNo} 已测 {doneCount}/{MachineHighMeasPara.HoleCount} 个穴位，保存{(bSaved ? "成功" : "失败")}";

                Logger.GetInstance().Info($"[转盘测高] {strTable} 测量结束：{finishMsg}");

                PostUi(() =>
                {
                    OneKeyPutCheckFlag = false;
                    Thread_PutAndCheck = null;
                    BtnHoleMeasure.ColorTable = DevComponents.DotNetBar.eButtonColor.Blue;
                    SetMeasureUiEnabled(true);
                    RefreshGridFromPara();
                    SetStatus(finishMsg, failMsg != "" || !bSaved);
                    if (failMsg != "")
                        MessageBox.Show(this, finishMsg, "转盘测高", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                });
            }
        }

        /// <summary>
        /// 转盘相对当前位转一格（45°，手动速度）并等停稳。
        /// 返回 "" = 已到位；否则返回失败原因（若是用户停止请求导致，由调用方看 OneKeyPutCheckFlag 区分）。
        /// </summary>
        private string RotateTurntableOneStep(YKAxis axis, int tableIndex)
        {
            if (axis == null) return "未找到所选转盘的 R 轴！";
            if (!axis.m_bHomeDone) return $"【{axis.m_strName}】还没有回原点，不能转动！";
            if (Alarm.Axis报警[axis.m_AxisID]) return $"【{axis.m_strName}】处于报警状态，不能转动！";

            // 安全联锁：各工位气缸回原位、Z 轴在等待位、主气压正常才允许转（与自动流程转盘前同一套判断）
            if (!IsTableRotateSafe(tableIndex))
                return $"转盘转动安全联锁未通过：{GetTableUnsafeStations(tableIndex)}";

            // 转过 360° 后把当前位置归到 0~360（照自动流程 Step3_IndexTables 的写法，避免位置一直累加）
            if (axis.m_NowPosMm >= 360.0)
            {
                double dCmdPos = axis.GetCommandPos();
                axis.SetPosition(dCmdPos % 360.0);

                if (TurntablePosResetDelayMs > 0) Thread.Sleep(TurntablePosResetDelayMs);
                axis.GetCurrentPos();
            }

            // 手动速度相对转一格
            if (!axis.MoveRelPosBaseManual(TurntableStepDeg))
                return $"【{axis.m_strName}】下发 {TurntableStepDeg:0}° 转动指令失败（轴正忙或未使能）";

            double dTarget = axis.m_TarPosMm;
            double dTol = Math.Max(axis.m_AllowDeviation, 0.1);   //0.1° 只用来防“刚下发还没动时 m_bNormalStop 还是 true”，远小于 45°
            int nTick = Environment.TickCount;
            while ((uint)(Environment.TickCount - nTick) < (uint)TurntableMoveTimeoutMs)
            {
                if (!OneKeyPutCheckFlag)
                {
                    try { axis.StopMove(); } catch { }
                    return "已停止";
                }
                if (Alarm.Axis报警[axis.m_AxisID])
                {
                    try { axis.StopMove(); } catch { }
                    return $"【{axis.m_strName}】转动中出现报警，已中止";
                }
                if (axis.m_bNormalStop && Math.Abs(axis.m_NowPosMm - dTarget) <= dTol)
                    return "";
                Thread.Sleep(10);
            }
            try { axis.StopMove(); } catch { }
            return $"【{axis.m_strName}】{TurntableMoveTimeoutMs / 1000.0:0.#}s 内未完成 {TurntableStepDeg:0}° 转动（当前 {axis.m_NowPosMm:0.###}°，目标 {dTarget:0.###}°）";
        }

        /// <summary>测量中禁用会影响过程的控件（转盘下拉 / 位置 / 初始穴位 / 保存），结束恢复</summary>
        private void SetMeasureUiEnabled(bool bEnabled)
        {
            if (cmbTurntable != null) cmbTurntable.Enabled = bEnabled;
            if (intPosindex != null) intPosindex.Enabled = bEnabled;
            if (intStartIndex != null) intStartIndex.Enabled = bEnabled;
            if (btn_SavePara != null) btn_SavePara.Enabled = bEnabled;
            //===== 2026-12-28 新增：测量/移动中同步禁用 XYZ 表格和三个按钮 =====
            if (dgvPosXyz != null) dgvPosXyz.ReadOnly = !bEnabled;
            if (btnMoveToPos != null) btnMoveToPos.Enabled = bEnabled;
            if (btnTakeCurPos != null) btnTakeCurPos.Enabled = bEnabled;
            if (btnSavePosPara != null) btnSavePosPara.Enabled = bEnabled;
        }

        /// <summary>子线程 → UI 线程（控件已销毁/窗体正在关闭就忽略）</summary>
        private void PostUi(Action act)
        {
            try
            {
                if (act == null || IsDisposed || Disposing || !IsHandleCreated) return;
                if (InvokeRequired) BeginInvoke(act);
                else act();
            }
            catch
            {
                //窗体正在关闭时 BeginInvoke 会抛，忽略
            }
        }

        private void PostStatus(string strText, bool bError)
        {
            PostUi(() => SetStatus(strText, bError));
        }

        private void SetStatus(string strText, bool bError)
        {
            if (lblStatus == null || lblStatus.IsDisposed) return;
            lblStatus.Text = "状态：" + strText;
            lblStatus.ForeColor = bError
                ? Color.Firebrick
                : Color.FromArgb(30, 60, 100);
        }

        /// <summary>timer1（200ms）：刷新左右转盘 R 轴当前角度（只读 m_NowPosMm 缓存值，不调 SDK）</summary>
        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (lblAxisPos == null || lblAxisPos.IsDisposed) return;
                string strLeft = "--";
                string strRight = "--";
                if (MainData.LeftTurntableR != null) strLeft = MainData.LeftTurntableR.m_NowPosMm.ToString("0.00");
                if (MainData.RightTurntableR != null) strRight = MainData.RightTurntableR.m_NowPosMm.ToString("0.00");
                lblAxisPos.Text = $"转盘角度：左转盘 {strLeft}°    右转盘 {strRight}°";

                //===== 2026-12-28 新增：刷新当前转盘测高工位 X/Y/Z 轴当前位置（取当前位置 / 对点位用）=====
                if (lblAxisXyz != null && !lblAxisXyz.IsDisposed)
                {
                    int idx = (cmbTurntable != null && cmbTurntable.SelectedIndex == 1) ? 1 : 0;
                    YKAxis axX = GetMeasureAxis(idx, 0);
                    YKAxis axY = GetMeasureAxis(idx, 1);
                    YKAxis axZ = GetMeasureAxis(idx, 2);
                    string sx = axX != null ? axX.m_NowPosMm.ToString("0.000") : "--";
                    string sy = axY != null ? axY.m_NowPosMm.ToString("0.000") : "--";
                    string sz = axZ != null ? axZ.m_NowPosMm.ToString("0.000") : "--";
                    lblAxisXyz.Text = $"当前位置（{TurntableDisplayName(idx)}）：X={sx}  Y={sy}  Z={sz}";
                }
            }
            catch
            {
                //轴未就绪时忽略
            }
        }

        /// <summary>关闭窗口时如果测量线程还在跑：置停止标志 + 停转盘，等线程收尾（协作式，不 Abort）</summary>
        private void Form_TestMeasureHigh_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                //===== 2026-12-28 修改：关窗时也要停掉手动「移动到该位置」的轴移动（旧行保留在下面注释里）=====
                //if (!IsMeasureRunning()) return;
                _formClosing = true;
                if (!IsMeasureRunning())
                {
                    if (_moveXyzBusy)
                    {
                        int idx = (cmbTurntable != null && cmbTurntable.SelectedIndex == 1) ? 1 : 0;
                        for (int xyz = 0; xyz < 3; xyz++)
                        {
                            YKAxis ax = GetMeasureAxis(idx, xyz);
                            if (ax != null && !ax.m_bStop) { try { ax.StopMove(); } catch { } }
                        }
                    }
                    return;
                }
                OneKeyPutCheckFlag = false;
                YKAxis axis = GetTurntableAxis(_runTableIndex);
                if (axis != null && !axis.m_bStop) axis.StopMove();
                if (Thread_PutAndCheck != null && Thread_PutAndCheck.IsAlive)
                    Thread_PutAndCheck.Join(2000);   // 最多等 2s 让线程收尾写盘
                Memory.TempMeasureHeigh = false;
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"[转盘测高] 关闭窗口停止测量线程异常：{ex.Message}");
            }
        }

        #endregion

        #region ===== 2026-12-28 新增：测量位置 XYZ（6 个位置 × X/Y/Z）编辑 / 移动到点位 / 保存 =====

        /// <summary>转盘 → 测高工位轴：左转盘=A3 涂脂工位(LeftDownGreaseX/Y/Z)，右转盘=B6 涂胶工位(RightGlueX/Y/Z)；xyz：0=X 1=Y 2=Z</summary>
        private static YKAxis GetMeasureAxis(int tableIndex, int xyz)
        {
            if (tableIndex == 0)
            {
                if (xyz == 0) return MainData.LeftDownGreaseX;
                if (xyz == 1) return MainData.LeftDownGreaseY;
                return MainData.LeftDownGreaseZ;
            }
            if (xyz == 0) return MainData.RightGlueX;
            if (xyz == 1) return MainData.RightGlueY;
            return MainData.RightGlueZ;
        }

        /// <summary>测高工位 Z 轴等待（安全）高度：A3=AStaionPos.A3Glue.WaitZ，B6=BStaionPos.B6Grease.WaitZ</summary>
        private static double GetMeasureWaitZ(int tableIndex)
        {
            return tableIndex == 0 ? AStaionPos.A3Glue.WaitZ : BStaionPos.B6Grease.WaitZ;
        }

        /// <summary>XYZ 表格固定 6 行：位置1~位置6，X/Y/Z 列先清空</summary>
        private void BuildPosGridRows()
        {
            if (dgvPosXyz == null) return;
            _syncingPosSel = true;
            try
            {
                dgvPosXyz.Rows.Clear();
                for (int posNo = 1; posNo <= MachineHighMeasPara.PosCount; posNo++)
                {
                    int idx = dgvPosXyz.Rows.Add();
                    dgvPosXyz.Rows[idx].Cells[0].Value = "位置" + posNo;
                    dgvPosXyz.Rows[idx].Cells[1].Value = "";
                    dgvPosXyz.Rows[idx].Cells[2].Value = "";
                    dgvPosXyz.Rows[idx].Cells[3].Value = "";
                }
            }
            finally
            {
                _syncingPosSel = false;
            }
        }

        /// <summary>把当前转盘（下拉所选）的 6 个位置 XYZ 刷到下方表格，并高亮当前「测量位置选择」那一行</summary>
        private void RefreshPosGridFromPara()
        {
            if (dgvPosXyz == null || cmbTurntable.SelectedIndex < 0) return;
            _posGridTableIndex = cmbTurntable.SelectedIndex == 1 ? 1 : 0;
            if (dgvPosXyz.Rows.Count != MachineHighMeasPara.PosCount) BuildPosGridRows();

            MachineHighMeasPara para = GetPara(_posGridTableIndex);
            _syncingPosSel = true;
            try
            {
                for (int posNo = 1; posNo <= MachineHighMeasPara.PosCount && posNo <= dgvPosXyz.Rows.Count; posNo++)
                {
                    int row = posNo - 1;
                    dgvPosXyz.Rows[row].Cells[0].Value = "位置" + posNo;
                    dgvPosXyz.Rows[row].Cells[1].Value = para.GetPosX(posNo).ToString("0.0000");
                    dgvPosXyz.Rows[row].Cells[2].Value = para.GetPosY(posNo).ToString("0.0000");
                    dgvPosXyz.Rows[row].Cells[3].Value = para.GetPosZ(posNo).ToString("0.0000");
                }
            }
            finally
            {
                _syncingPosSel = false;
            }
            HighlightPosRow((int)intPosindex.Value - 1);
        }

        /// <summary>选中 XYZ 表格里指定行（0 基），当前格落在 X 列</summary>
        private void HighlightPosRow(int row)
        {
            if (dgvPosXyz == null || row < 0 || row >= dgvPosXyz.Rows.Count) return;
            bool oldSync = _syncingPosSel;
            _syncingPosSel = true;
            try
            {
                dgvPosXyz.ClearSelection();
                dgvPosXyz.Rows[row].Selected = true;
                if (dgvPosXyz.Rows[row].Cells.Count > 1)
                    dgvPosXyz.CurrentCell = dgvPosXyz.Rows[row].Cells[1];
            }
            catch
            {
                //表格还没显示时设置 CurrentCell 可能抛，忽略
            }
            finally
            {
                _syncingPosSel = oldSync;
            }
        }

        /// <summary>表格 → 指定转盘的参数：空串当 0；不是数字的单元格保留参数原值</summary>
        private void CollectPosGridToPara(int tableIndex)
        {
            if (!_formInited || dgvPosXyz == null || tableIndex < 0 || tableIndex > 1) return;
            try { dgvPosXyz.EndEdit(); } catch { }
            MachineHighMeasPara para = GetPara(tableIndex);
            for (int row = 0; row < MachineHighMeasPara.PosCount && row < dgvPosXyz.Rows.Count; row++)
            {
                int posNo = row + 1;
                double x = ParsePosCell(row, 1, para.GetPosX(posNo));
                double y = ParsePosCell(row, 2, para.GetPosY(posNo));
                double z = ParsePosCell(row, 3, para.GetPosZ(posNo));
                para.SetPosXyz(posNo, Math.Round(x, 4), Math.Round(y, 4), Math.Round(z, 4));
            }
        }

        private double ParsePosCell(int row, int col, double oldValue)
        {
            object v = dgvPosXyz.Rows[row].Cells[col].Value;
            string s = v == null ? "" : v.ToString().Trim();
            if (s == "") return 0;
            double d;
            if (!double.TryParse(s, out d)) return oldValue;
            return d;
        }

        /// <summary>单元格编辑结束：校验数字 → 收进当前转盘参数；非数字恢复原值</summary>
        private void dgvPosXyz_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (!_formInited || _syncingPosSel) return;
            if (e.RowIndex < 0 || e.RowIndex >= MachineHighMeasPara.PosCount) return;
            if (e.ColumnIndex < 1 || e.ColumnIndex > 3) return;
            try
            {
                object v = dgvPosXyz.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                string s = v == null ? "" : v.ToString().Trim();
                double d;
                if (s != "" && !double.TryParse(s, out d))
                {
                    int tableIndex = cmbTurntable.SelectedIndex == 1 ? 1 : 0;
                    MachineHighMeasPara para = GetPara(tableIndex);
                    int posNo = e.RowIndex + 1;
                    double oldVal = e.ColumnIndex == 1 ? para.GetPosX(posNo)
                        : (e.ColumnIndex == 2 ? para.GetPosY(posNo) : para.GetPosZ(posNo));
                    _syncingPosSel = true;
                    try { dgvPosXyz.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = oldVal.ToString("0.0000"); }
                    finally { _syncingPosSel = false; }
                    string strAxis = e.ColumnIndex == 1 ? "X" : (e.ColumnIndex == 2 ? "Y" : "Z");
                    SetStatus($"位置{posNo} 的 {strAxis} 输入不是数字，已恢复原值", true);
                    return;
                }
                CollectPosGridToPara(cmbTurntable.SelectedIndex == 1 ? 1 : 0);
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"[转盘测高] XYZ 表格编辑处理异常：{ex.Message}");
            }
        }

        /// <summary>点 XYZ 表格某一行 → 同步「测量位置选择」为对应位置号</summary>
        private void dgvPosXyz_SelectionChanged(object sender, EventArgs e)
        {
            if (!_formInited || _syncingPosSel || intPosindex == null) return;
            if (dgvPosXyz.CurrentRow == null) return;
            int row = dgvPosXyz.CurrentRow.Index;
            if (row < 0 || row >= MachineHighMeasPara.PosCount) return;
            if ((int)intPosindex.Value != row + 1)
            {
                _syncingPosSel = true;
                try { intPosindex.Value = row + 1; }
                catch { }
                finally { _syncingPosSel = false; }
            }
        }

        /// <summary>「测量位置选择」变化 → 高亮 XYZ 表格对应行</summary>
        private void intPosindex_ValueChanged(object sender, EventArgs e)
        {
            if (!_formInited || _syncingPosSel) return;
            HighlightPosRow((int)intPosindex.Value - 1);
        }

        /// <summary>开始移动前的检查：返回空串 = 可以移动，否则返回原因</summary>
        private string CheckXyzMoveCondition(int tableIndex)
        {
            if (!MainData.MotionCard0.m_bInitOK) return "运动控制卡未连接，无法移动！";
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
                return "设备正在自动运行中，无法移动！请先暂停或停止设备。";
            YKAxis axisX = GetMeasureAxis(tableIndex, 0);
            YKAxis axisY = GetMeasureAxis(tableIndex, 1);
            YKAxis axisZ = GetMeasureAxis(tableIndex, 2);
            if (axisX == null || axisY == null || axisZ == null) return "未找到测高工位的 X/Y/Z 轴！";
            YKAxis[] axes = new YKAxis[] { axisX, axisY, axisZ };
            for (int i = 0; i < axes.Length; i++)
            {
                if (!axes[i].m_bHomeDone) return $"【{axes[i].m_strName}】还没有回原点，不能移动！";
                if (Alarm.Axis报警[axes[i].m_AxisID]) return $"【{axes[i].m_strName}】处于报警状态，不能移动！";
            }
            return "";
        }

        /// <summary>等单轴走到目标位并停稳；报警/超时/取消都 StopMove 并返回 false</summary>
        private static bool WaitAxisAtTarget(YKAxis axis, double target, int timeoutMs, Func<bool> isCancelled, out string err)
        {
            err = "";
            if (axis == null) { err = "轴为空"; return false; }
            double tol = Math.Max(axis.m_AllowDeviation, 0.01);
            int tick = Environment.TickCount;
            while ((uint)(Environment.TickCount - tick) < (uint)timeoutMs)
            {
                if (isCancelled != null && isCancelled())
                {
                    try { axis.StopMove(); } catch { }
                    err = "已停止";
                    return false;
                }
                if (Alarm.Axis报警[axis.m_AxisID])
                {
                    try { axis.StopMove(); } catch { }
                    err = $"【{axis.m_strName}】移动中出现报警，已停止（当前 {axis.m_NowPosMm:0.###}，目标 {target:0.###}）";
                    return false;
                }
                if (axis.m_bNormalStop && Math.Abs(axis.m_NowPosMm - target) <= tol) return true;
                Thread.Sleep(10);
            }
            try { axis.StopMove(); } catch { }
            err = $"【{axis.m_strName}】{timeoutMs / 1000.0:0.#}s 内未到达目标（当前 {axis.m_NowPosMm:0.###}，目标 {target:0.###}）";
            return false;
        }

        /// <summary>
        /// 把指定转盘的测高工位 X/Y/Z 轴移动到测量位置：Z 先回等待位 → X/Y 到位 → Z 下到测量位。
        /// 阻塞执行（调用方在后台线程）；返回 "" = 到位，否则返回失败/停止原因。
        /// manualMove=true 手动按钮（窗口关闭时取消）；false 一键测量（看 OneKeyPutCheckFlag 停止）。
        /// </summary>
        private string MoveToMeasureXyz(int tableIndex, int posNo, double x, double y, double z, bool manualMove)
        {
            YKAxis axisX = GetMeasureAxis(tableIndex, 0);
            YKAxis axisY = GetMeasureAxis(tableIndex, 1);
            YKAxis axisZ = GetMeasureAxis(tableIndex, 2);
            string strTable = TurntableDisplayName(tableIndex);
            if (axisX == null || axisY == null || axisZ == null) return "未找到测高工位的 X/Y/Z 轴！";

            double waitZ = GetMeasureWaitZ(tableIndex);
            Func<bool> isCancelled = manualMove
                ? new Func<bool>(() => _formClosing)
                : new Func<bool>(() => !OneKeyPutCheckFlag);
            string err = "";

            // 1) Z 先抬到等待位（安全高度），避免 X/Y 平移时刮碰工件/转盘
            PostStatus($"【{strTable}】位置{posNo}：Z 抬到等待位({waitZ:0.000})…", false);
            if (!axisZ.MoveAbsPosBaseManual(waitZ))
                return $"【{axisZ.m_strName}】下发等待位({waitZ:0.000})指令失败（轴正忙或未使能）";
            if (!WaitAxisAtTarget(axisZ, waitZ, XyzMoveTimeoutMs, isCancelled, out err)) return err;

            // 2) X/Y 到测量位
            PostStatus($"【{strTable}】位置{posNo}：X/Y 移动到 X={x:0.000} Y={y:0.000}…", false);
            if (!axisX.MoveAbsPosBaseManual(x))
                return $"【{axisX.m_strName}】下发目标({x:0.000})指令失败（轴正忙或未使能）";
            if (!axisY.MoveAbsPosBaseManual(y))
            {
                try { axisX.StopMove(); } catch { }
                return $"【{axisY.m_strName}】下发目标({y:0.000})指令失败（轴正忙或未使能）";
            }
            //===== 2026-12-28 新增：X/Y 任一失败/超时，把另一支也停掉，避免单轴还在走 =====
            if (!WaitAxisAtTarget(axisX, x, XyzMoveTimeoutMs, isCancelled, out err))
            {
                try { axisY.StopMove(); } catch { }
                return err;
            }
            if (!WaitAxisAtTarget(axisY, y, XyzMoveTimeoutMs, isCancelled, out err))
            {
                try { axisX.StopMove(); } catch { }
                return err;
            }

            // 3) Z 下到测量位
            PostStatus($"【{strTable}】位置{posNo}：Z 下到测量位 Z={z:0.000}…", false);
            if (!axisZ.MoveAbsPosBaseManual(z))
                return $"【{axisZ.m_strName}】下发目标({z:0.000})指令失败（轴正忙或未使能）";
            if (!WaitAxisAtTarget(axisZ, z, XyzMoveTimeoutMs, isCancelled, out err)) return err;

            // 4) 停稳后再读测高（避开停稳瞬间抖动）
            if (XyzSettleDelayMs > 0) Thread.Sleep(XyzSettleDelayMs);

            Logger.GetInstance().Info($"[转盘测高] {strTable} 已移动到 位置{posNo}：X={x:0.0000} Y={y:0.0000} Z={z:0.0000}（等待位Z={waitZ:0.0000}）");
            return "";
        }

        /// <summary>【移动到该位置】：按当前测量位置把测高工位 X/Y/Z 轴移动到参数里的坐标</summary>
        private void btnMoveToPos_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsMeasureRunning() || _moveXyzBusy)
                {
                    MessageBox.Show(this, "正在测量或移动中，请稍候！", "转盘测高", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (cmbTurntable.SelectedIndex < 0)
                {
                    MessageBox.Show(this, "请先选择转盘（左转盘 / 右转盘）！", "转盘测高", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int tableIndex = cmbTurntable.SelectedIndex == 1 ? 1 : 0;
                int posNo = (int)intPosindex.Value;
                CollectPosGridToPara(tableIndex);
                MachineHighMeasPara para = GetPara(tableIndex);
                double x = para.GetPosX(posNo), y = para.GetPosY(posNo), z = para.GetPosZ(posNo);
                string strTable = TurntableDisplayName(tableIndex);

                if (x == 0 && y == 0 && z == 0)
                {
                    MessageBox.Show(this,
                        $"【{strTable}】位置{posNo} 还没有设置坐标（X/Y/Z 全是 0）！\r\n请先在表格里输入坐标，或手动移动轴到位后点【取当前位置】。",
                        "转盘测高", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string strErr = CheckXyzMoveCondition(tableIndex);
                if (strErr != "")
                {
                    MessageBox.Show(this, strErr, "转盘测高", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    SetStatus("不能移动：" + strErr, true);
                    return;
                }

                double waitZ = GetMeasureWaitZ(tableIndex);
                string strConfirm =
                    $"确认把【{strTable}】测量位置{posNo} 移动到：\r\n"
                    + $"X={x:0.000}  Y={y:0.000}  Z={z:0.000}\r\n"
                    + $"动作顺序：Z 先抬到等待位({waitZ:0.000}) → X/Y 到位 → Z 下到测量位";
                if (MessageBox.Show(this, strConfirm, "移动到测量位置", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                _moveXyzBusy = true;
                SetMeasureUiEnabled(false);
                SetStatus($"正在移动：【{strTable}】位置{posNo} → X={x:0.000} Y={y:0.000} Z={z:0.000}…", false);
                Logger.GetInstance().Info($"[转盘测高] 手动移动到 {strTable} 位置{posNo}：X={x:0.0000} Y={y:0.0000} Z={z:0.0000}（等待位Z={waitZ:0.0000}）");

                Task.Run(() =>
                {
                    string err = "";
                    try { err = MoveToMeasureXyz(tableIndex, posNo, x, y, z, true); }
                    catch (Exception ex) { err = "移动异常：" + ex.Message; }

                    PostUi(() =>
                    {
                        _moveXyzBusy = false;
                        SetMeasureUiEnabled(true);
                        if (err == "")
                        {
                            SetStatus($"已移动到【{strTable}】位置{posNo}：X={x:0.000} Y={y:0.000} Z={z:0.000}", false);
                        }
                        else if (!_formClosing)
                        {
                            Logger.GetInstance().Error($"[转盘测高] 手动移动到 {strTable} 位置{posNo} 失败：{err}");
                            SetStatus("移动失败：" + err, true);
                            MessageBox.Show(this, "移动失败：" + err, "转盘测高", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    });
                });
            }
            catch (Exception ex)
            {
                _moveXyzBusy = false;
                SetMeasureUiEnabled(true);
                Logger.GetInstance().Error($"[转盘测高] 移动到位置按钮异常：{ex.Message}");
                MessageBox.Show(this, "移动到位置异常：" + ex.Message, "转盘测高", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>【取当前位置】：把当前转盘测高工位 X/Y/Z 轴当前位置写入选中的测量位置</summary>
        private void btnTakeCurPos_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsMeasureRunning() || _moveXyzBusy)
                {
                    MessageBox.Show(this, "正在测量或移动中，请稍候！", "转盘测高", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (cmbTurntable.SelectedIndex < 0) return;

                int tableIndex = cmbTurntable.SelectedIndex == 1 ? 1 : 0;
                int posNo = (int)intPosindex.Value;
                YKAxis axisX = GetMeasureAxis(tableIndex, 0);
                YKAxis axisY = GetMeasureAxis(tableIndex, 1);
                YKAxis axisZ = GetMeasureAxis(tableIndex, 2);
                if (axisX == null || axisY == null || axisZ == null)
                {
                    MessageBox.Show(this, "未找到测高工位的 X/Y/Z 轴！", "转盘测高", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double x = Math.Round(axisX.m_NowPosMm, 3);
                double y = Math.Round(axisY.m_NowPosMm, 3);
                double z = Math.Round(axisZ.m_NowPosMm, 3);
                string strTable = TurntableDisplayName(tableIndex);
                if (MessageBox.Show(this,
                        $"确认把【{strTable}】位置{posNo} 的坐标更新为当前轴位置？\r\nX={x:0.000}  Y={y:0.000}  Z={z:0.000}",
                        "位置更新确认", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
                    return;

                CollectPosGridToPara(tableIndex);
                GetPara(tableIndex).SetPosXyz(posNo, x, y, z);
                RefreshPosGridFromPara();
                Logger.GetInstance().Info($"[转盘测高] {strTable} 位置{posNo} 取当前轴位置：X={x:0.0000} Y={y:0.0000} Z={z:0.0000}");
                SetStatus($"已取当前位置到【{strTable}】位置{posNo}：X={x:0.000} Y={y:0.000} Z={z:0.000}（点【保存到参数】写盘）", false);
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"[转盘测高] 取当前位置异常：{ex.Message}");
                MessageBox.Show(this, "取当前位置异常：" + ex.Message, "转盘测高", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>【保存到参数】：把 XYZ 表格收进参数后，左/右转盘数据一起写盘</summary>
        private void btnSavePosPara_Click(object sender, EventArgs e)
        {
            try
            {
                if (IsMeasureRunning() || _moveXyzBusy)
                {
                    MessageBox.Show(this, "正在测量或移动中，请先停止再保存！", "转盘测高", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                CollectPosGridToPara(cmbTurntable.SelectedIndex == 1 ? 1 : 0);

                bool okLeft = _paraLeft.WriteToFile(Machine.MeasureHighDataPath);
                bool okRight = _paraRight.WriteToFile(Machine.MeasureHighDataPath);
                if (okLeft && okRight)
                {
                    Logger.GetInstance().Info($"[转盘测高] 保存成功：{Machine.MeasureHighDataPath}（左/右转盘各 8 穴位 × 6 位置高度 + 6 个位置 XYZ）");
                    C_MessageBoxTimeOut.Show("参数保存成功", "提示", 700);
                    SetStatus($"已保存：{Machine.MeasureHighDataPath}（8穴位×6位置高度 + 6位置XYZ）", false);
                }
                else
                {
                    string strMsg = $"保存失败：左转盘={(okLeft ? "成功" : "失败")}，右转盘={(okRight ? "成功" : "失败")}\r\n文件：{Machine.MeasureHighDataPath}";
                    Logger.GetInstance().Error("[转盘测高] " + strMsg);
                    MessageBox.Show(this, strMsg, "转盘测高", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    SetStatus(strMsg, true);
                }
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"[转盘测高] 保存位置参数异常：{ex.Message}");
                MessageBox.Show(this, "保存异常：" + ex.Message, "转盘测高", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SetStatus("保存异常：" + ex.Message, true);
            }
        }

        #endregion
    }
}
