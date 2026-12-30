# -*- coding: utf-8 -*-
"""2026-12-27 转盘测高 UI/线程：
重写 Form_TestMeasureHigh.cs（保留原有旧代码/注释，新增：转盘测高表格/参数读写/一键测量线程/
转盘 45° 转动等待/保存到 MachineParameter\\MeasureHighData.ini）。写入 UTF-8 带 BOM + CRLF。
"""
import io, os

ROOT = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1227"
P = os.path.join(ROOT, "MainCode", "05—FormCalibration", "MeasureHighTest", "Form_TestMeasureHigh.cs")

content = u'''using System;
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
    ///   测完（含中途停止 / 失败）自动保存到 MachineParameter\\MeasureHighData.ini：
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


        private DisPenseTeachPara _para ;
        public List<ROILine> ROI_LineCheckList = new List<ROILine>();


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
        private const int TurntableSettleDelayMs = 200;

        /// <summary>左 / 右转盘测高数据（共用 Machine.MeasureHighDataPath 一个 ini，按节名前缀 Left_/Right_ 区分）</summary>
        private readonly MachineHighMeasPara _paraLeft = new MachineHighMeasPara(MachineHighMeasPara.LeftTableName);
        private readonly MachineHighMeasPara _paraRight = new MachineHighMeasPara(MachineHighMeasPara.RightTableName);

        /// <summary>窗口数据是否已初始化完（Load 完成前下拉框事件不刷表）</summary>
        private bool _formInited = false;

        // 本次测量启动时在 UI 线程取好的参数快照（测量线程只读，避免跨线程读控件）
        private int _runTableIndex = 0;   // 0=左转盘 1=右转盘
        private int _runPosNo = 1;        // 测量位置 1~6（写入表格哪一列）
        private int _runStartHole = 1;    // 初始穴位 1~8


        public Form_TestMeasureHigh(DisPenseTeachPara DispePara, CamImageDeal camImageDeal)
        {
            InitializeComponent();
            _para = DispePara;
            InspectGlue =camImageDeal.ToolList[0];

        }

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

        public void GetParaFromUI()
        {
            //if (!this.CollectTeachParaFromGrid(true)) return;
            //Form_Main.Instance().AddModifyRecord(_para.SecHead + "轨迹示教-Mark基准ImageX", _para.MarkImageX.ToString(), dIn_StandCol.Value.ToString());
            //Form_Main.Instance().AddModifyRecord(_para.SecHead + "轨迹示教-Mark基准ImageY", _para.MarkImageY.ToString(), dIn_StandRow.Value.ToString());

            //Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-示教ImageX", _para.TeachPar.TeachImageX.ToString(), dinTeachUpImageX.Value.ToString());
            //Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-示教ImageY", _para.TeachPar.TeachImageY.ToString(), dinTeachUpImageY.Value.ToString());

            //Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-示教PhotoX", _para.TeachPar.TeachPhotoX.ToString(), dinTeachPhotoX.Value.ToString());
            //Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-示教PhotoY", _para.TeachPar.TeachPhotoY.ToString(), dinTeachPhotoY.Value.ToString());

            //Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-示教TeachX", _para.TeachPar.TeachDispensX.ToString(), dinTeachX.Value.ToString());
            //Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-示教TeachY", _para.TeachPar.TeachDispensY.ToString(), dinTeachY.Value.ToString());

            ////===== 2026-12-06 新增：点胶 Z 的修改记录（和其它 6 个值同一个套路）=====
            //Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-点胶Z", _para.TeachPar.TeachDispensZ.ToString(), dinTeachZ.Value.ToString());


        }
        public void ShowParaToUI()
        {
            try
            {
                //===== 2026-11-27 修改：本页显示的是点胶轨迹示教数据（上下相机那套控件已不在本页）=====
                //this.ReadTeachPara();
                //this.ShowTeachParaToGrid();
            }
            catch (Exception ex)
            {
                Form_Main.Instance().ShowMessage("上下相机示教显示出错");
            }
        }



        private void btn_SavePara_Click(object sender, EventArgs e)
        {
            //===== 2026-12-27 修改：保存按钮原来空着；现在把左/右转盘测高表一起写盘到 MachineParameter\\MeasureHighData.ini
            //      （旧代码保留在下面注释里）=====
            //【修改前原文】private void btn_SavePara_Click(...) { //this.SaveTeachPara(); }

            try
            {
                if (IsMeasureRunning())
                {
                    MessageBox.Show(this, "正在测量中，请先停止测量再保存！", "转盘测高", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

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
                    string strMsg = $"保存失败：左转盘={(okLeft ? "成功" : "失败")}，右转盘={(okRight ? "成功" : "失败")}\\r\\n文件：{Machine.MeasureHighDataPath}";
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

            if (!IsMeasureRunning())
            {
                string strErr = CheckMeasureCondition();
                if (strErr != "")
                {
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
            string strConfirm =
                $"确认对【{strTable}】开始穴位自动测量？\\r\\n"
                + $"测量位置：位置{posNo}（写入表格「位置{posNo}」列）    初始穴位：{startHole}\\r\\n"
                + $"测头：{strSensor}\\r\\n"
                + $"流程：每测一个穴位读一次测高 → {strTable}转 {TurntableStepDeg:0}°（共 {MachineHighMeasPara.HoleCount} 个穴位，最后一个测完不再转）\\r\\n"
                + $"测完自动保存到：{Machine.MeasureHighDataPath}";

            ToggleOneKeyFlow(BtnHoleMeasure,
                strConfirm,
                "穴位自动测量",
                "正在测量中，确定停止？\\r\\n（已测到的数据会保留并自动保存）",
                () =>
                {
                    // 启动前在 UI 线程把参数取好，测量线程只读这些快照
                    _runTableIndex = cmbTurntable.SelectedIndex < 0 ? 0 : cmbTurntable.SelectedIndex;
                    _runPosNo = (int)intPosindex.Value;
                    _runStartHole = (int)intStartIndex.Value;
                    SetMeasureUiEnabled(false);
                },
                MeasureHoleWorker);
        }


        private void ToggleOneKeyFlow(DevComponents.DotNetBar.ButtonX btn, string startConfirm, string stepName, string stopConfirm, Action initBeforeStart, ThreadStart worker)
        {
            try
            {
                if (!OneKeyPutCheckFlag && Thread_PutAndCheck == null)
                {
                    //===== 2026-12-27 修改：确认框指定 owner=this（弹出在本窗体上，旧代码保留在下面注释里）=====
                    //if (MessageBox.Show(startConfirm, "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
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
                    //if (MessageBox.Show(stopConfirm, "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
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
                //===== 2026-12-27 修改：catch 带上异常信息并落日志（旧：catch { Form_Main.Instance().ShowMessage("程序出错catch!"); }，旧代码保留在下面注释里）=====
                //catch
                //{
                //    Form_Main.Instance().ShowMessage("程序出错catch!");
                //}
                Logger.GetInstance().Error($"[转盘测高] 启动/停止测量流程异常：{ex}");
                Form_Main.Instance()?.ShowMessage("程序出错catch!");
            }
        }

        private void StopOneKeyFlow()
        {
            //===== 2026-12-27 修改：改为协作式停止：只置停止标志；转盘由测量线程的转动等待循环里 StopMove 并退出
            //      （旧：直接 Thread.Abort，可能把转盘停在半路且不保存数据；旧代码保留在下面注释里）=====
            //OneKeyPutCheckFlag = false;
            //if (Thread_PutAndCheck != null)
            //{
            //    Thread_PutAndCheck.Abort();
            //    Thread_PutAndCheck = null;
            //}
            //DevComponents.DotNetBar.eButtonColor Blue = DevComponents.DotNetBar.eButtonColor.Blue;
            ////----- 上下料 -----
            //BtnHoleMeasure.ColorTable = Blue;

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

        /// <summary>读盘：MachineParameter\\MeasureHighData.ini → 左/右转盘两张表（文件不存在保持全 0）</summary>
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
        }

        /// <summary>切换转盘：把该转盘的表刷到表格（测量中下拉框已禁用，不会进来）</summary>
        private void cmbTurntable_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!_formInited || IsMeasureRunning()) return;
            try
            {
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
                return $"转盘转动安全联锁未通过，请确认该转盘各工位气缸已回原位、Z 轴已抬到等待位、主气压正常：\\r\\n{GetTableUnsafeStations(tableIndex)}";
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

            try
            {
                for (int i = 0; i < MachineHighMeasPara.HoleCount; i++)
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
                    string strValue = dValue.ToString("0.0000");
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
                //---- 4、写盘（完成 / 停止 / 失败都把已测到的数据保存到 MachineParameter\\MeasureHighData.ini）----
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
                axis.GetCurrentPos();
            }

            // 手动速度相对转一格
            if (!axis.MoveRelPosBaseManual(TurntableStepDeg))
                return $"【{axis.m_strName}】下发 {TurntableStepDeg:0}° 转动指令失败（轴正忙或未使能）";

            // 等停稳：m_bNormalStop 且当前位置到目标位置（m_TarPosMm：MoveRelPosBaseManual 里 = m_NowPosMm + Distance）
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
                if (!IsMeasureRunning()) return;
                OneKeyPutCheckFlag = false;
                YKAxis axis = GetTurntableAxis(_runTableIndex);
                if (axis != null && !axis.m_bStop) axis.StopMove();
                if (Thread_PutAndCheck != null && Thread_PutAndCheck.IsAlive)
                    Thread_PutAndCheck.Join(2000);   // 最多等 2s 让线程收尾写盘
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error($"[转盘测高] 关闭窗口停止测量线程异常：{ex.Message}");
            }
        }

        #endregion
    }
}
'''

content = content.replace("\r\n", "\n").replace("\n", "\r\n")
with io.open(P, "wb") as f:
    f.write(b"\xef\xbb\xbf" + content.encode("utf-8"))
print("written", P, "lines", content.count("\n"))
