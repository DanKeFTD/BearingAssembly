using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MotionCardDll.YK;
//注意：这里不要 using DevComponents.DotNetBar —— 它里面有 Padding 等同名类型，
//会和 System.Windows.Forms.Padding 冲突（CS0104）。用到 ButtonX 时写全限定名。

namespace AttachMachine
{
    public partial class Control_AxisPara : UserControl
    {
        int NumberIndex = 0;
        int IntrodutionIndex = 1;
        int UsedIndex = 2;
        int AllowDevIndex = 3;
        int StartVIndex = 4;
        int StopVindex = 5;
        int AccTimeIndex = 6;
        int DecTimeIndex = 7;
        int ManualSpeedIndex = 8;
        int AutoSpeedIndex = 9;
        int MaxSpeedIndex = 10;
        int HomeModeIndex = 11;
        int HomeHighSpeedIndex = 12;
        int HomeLowSpeedIndex = 13;
        int HomeOffsetIndex = 14;
        int SoftPELIndex = 15;
        int SoftNELIndex = 16;
        int CurvesIndex = 17;
        int JerkIndex = 18;
        int PELIndex = 19;     //正极限感应器
        int ORGIndex = 20;     //原点感应器
        int NELIndex = 21;     //负极限感应器
        int ArmIndex = 22;     //报警
        int HomeDoneIndex = 23;     //回零完成
        int FlagSvOnIndex = 24;   //励磁标志位

        //轴参数页按 A / B / 左右供料 分三个页签：每页一个表格 + 对应轴数组（与 Control_AxisShow 分组口径一致）
        System.Windows.Forms.DataGridView[] gridArr;
        YKAxis[][] axisGroupArr;

        public Control_AxisPara()
        {
            InitializeComponent();

            gridArr = new System.Windows.Forms.DataGridView[] { dataGridViewX1, dataGridViewX2, dataGridViewX3 };
            axisGroupArr = new YKAxis[][]
            {
                MainData.AStationAxisArry,     //A 转盘工位 (26)
                MainData.BStationAxisArry,     //B 转盘工位 (25)
                MainData.SiloAxisArry          //左右供料 / 载板 (12)
            };

            InitialGrid();
            InitialGripPara();
            InitialGripControl();

            superTabControl1.SelectedTab = tabItem_轴参数;


                //构造复选框对象
            SelectMotorCob.Items.Clear();
            for (int i = 0; i < MainData.vAxis.Length; i++)
            {
                SelectMotorCob.Items.Add($"[{MainData.vAxis[i].m_AxisID}]");
            }

        }

        /// <summary>由事件触发源表格反查该页对应的轴对象</summary>
        private YKAxis GetAxisFromCell(object sender, DataGridViewCellEventArgs e)
        {
            System.Windows.Forms.DataGridView grid = sender as System.Windows.Forms.DataGridView;
            if (grid == null || e.RowIndex < 0) return null;
            int g = Array.IndexOf(gridArr, grid);
            if (g < 0 || e.RowIndex >= axisGroupArr[g].Length) return null;
            return axisGroupArr[g][e.RowIndex];
        }

        public void InitialGrid()
        {
            try
            {
                for (int g = 0; g < gridArr.Length; g++)
                {
                    YKAxis[] arr = axisGroupArr[g];
                    System.Windows.Forms.DataGridView grid = gridArr[g];
                    grid.Rows.Add(arr.Length);
                    for (int i = 0; i <= arr.Length - 1; i++)
                    {
                        grid.Rows[i].Cells[NumberIndex].Value = i + 1;
                        grid.Rows[i].Cells[IntrodutionIndex].Value = arr[i].m_strName + $"[{arr[i].m_AxisID}]";
                        grid.Rows[i].Cells[AllowDevIndex].Value = arr[i].m_AllowDeviation;

                        grid.Rows[i].Cells[StartVIndex].Value = arr[i].start_velocity;
                        grid.Rows[i].Cells[StopVindex].Value = arr[i].stop_velocity;
                        grid.Rows[i].Cells[AccTimeIndex].Value = arr[i].m_AccTime;
                        grid.Rows[i].Cells[DecTimeIndex].Value = arr[i].m_DecTime;
                        grid.Rows[i].Cells[ManualSpeedIndex].Value = arr[i].m_ManualRunSpeed;
                        grid.Rows[i].Cells[AutoSpeedIndex].Value = arr[i].m_AutoRunSpeed;
                        grid.Rows[i].Cells[MaxSpeedIndex].Value = arr[i].max_velocity;

                        grid.Rows[i].Cells[HomeModeIndex].Value = arr[i].m_HomeMode;
                        grid.Rows[i].Cells[HomeHighSpeedIndex].Value = arr[i].m_HomeHighSpeed;
                        grid.Rows[i].Cells[HomeLowSpeedIndex].Value = arr[i].m_HomeLowSpeed;
                        grid.Rows[i].Cells[HomeOffsetIndex].Value = arr[i].m_HomeOffset;

                        grid.Rows[i].Cells[SoftPELIndex].Value = arr[i].m_SPELPos;
                        grid.Rows[i].Cells[SoftNELIndex].Value = arr[i].m_SNELPos;

                        grid.Rows[i].Cells[CurvesIndex].Value = arr[i].MotionCureType;
                        grid.Rows[i].Cells[JerkIndex].Value = arr[i].max_jerk;

                        grid.Rows[i].Cells[PELIndex].Style.BackColor = Color.Red;
                        grid.Rows[i].Cells[ORGIndex].Style.BackColor = Color.LightGreen;
                        grid.Rows[i].Cells[NELIndex].Style.BackColor = Color.Red;
                        grid.Rows[i].Cells[ArmIndex].Style.BackColor = Color.LightGreen;
                        grid.Rows[i].Cells[HomeDoneIndex].Style.BackColor = Color.Red;
                        grid.Rows[i].Cells[FlagSvOnIndex].Value = arr[i].m_AxisID;   //方便调试使用
                    }
                    //不允许用户调整列的排列顺序
                    grid.AllowUserToOrderColumns = false;
                }
            }
            catch (Exception err)
            {
                ShowException(err);
            }
        }

        public void GetParaFromUI()
        {
            for (int g = 0; g < gridArr.Length; g++)
            {
                YKAxis[] arr = axisGroupArr[g];
                System.Windows.Forms.DataGridView grid = gridArr[g];
                for (int i = 0; i <= arr.Length - 1; i++)
                {
                    arr[i].m_AllowDeviation = Convert.ToDouble(grid.Rows[i].Cells[AllowDevIndex].Value);

                    arr[i].start_velocity = Convert.ToUInt16(grid.Rows[i].Cells[StartVIndex].Value);
                    arr[i].stop_velocity = Convert.ToUInt16(grid.Rows[i].Cells[StopVindex].Value);
                    arr[i].max_jerk = Convert.ToDouble(grid.Rows[i].Cells[JerkIndex].Value);
                    arr[i].m_ManualRunSpeed = Convert.ToDouble(grid.Rows[i].Cells[ManualSpeedIndex].Value);
                    arr[i].m_AutoRunSpeed = Convert.ToDouble(grid.Rows[i].Cells[AutoSpeedIndex].Value);
                    arr[i].max_velocity = Convert.ToDouble(grid.Rows[i].Cells[MaxSpeedIndex].Value);
                    arr[i].MotionCureType = Convert.ToUInt16(grid.Rows[i].Cells[CurvesIndex].Value);

                    arr[i].m_HomeMode = Convert.ToUInt16(grid.Rows[i].Cells[HomeModeIndex].Value);
                    arr[i].m_HomeHighSpeed = Convert.ToDouble(grid.Rows[i].Cells[HomeHighSpeedIndex].Value);
                    arr[i].m_HomeLowSpeed = Convert.ToDouble(grid.Rows[i].Cells[HomeLowSpeedIndex].Value);
                    arr[i].m_HomeOffset = Convert.ToDouble(grid.Rows[i].Cells[HomeOffsetIndex].Value);

                    arr[i].m_SPELPos = Convert.ToDouble(grid.Rows[i].Cells[SoftPELIndex].Value);
                    arr[i].m_SNELPos = Convert.ToDouble(grid.Rows[i].Cells[SoftNELIndex].Value);
                    arr[i].m_AccTime = Convert.ToDouble(grid.Rows[i].Cells[AccTimeIndex].Value);
                    arr[i].m_DecTime = Convert.ToDouble(grid.Rows[i].Cells[DecTimeIndex].Value);

                    arr[i].m_SpeedScale = din_AxisSpeedScale.Value;
                }
            }
        }
        public void ShowParaToUI()
        {
            for (int g = 0; g < gridArr.Length; g++)
            {
                YKAxis[] arr = axisGroupArr[g];
                System.Windows.Forms.DataGridView grid = gridArr[g];
                for (int i = 0; i <= arr.Length - 1; i++)
                {
                    grid.Rows[i].Cells[AllowDevIndex].Value = arr[i].m_AllowDeviation;

                    grid.Rows[i].Cells[StartVIndex].Value = arr[i].start_velocity;
                    grid.Rows[i].Cells[StopVindex].Value = arr[i].stop_velocity;
                    grid.Rows[i].Cells[ManualSpeedIndex].Value = arr[i].m_ManualRunSpeed;
                    grid.Rows[i].Cells[AutoSpeedIndex].Value = arr[i].m_AutoRunSpeed;
                    grid.Rows[i].Cells[MaxSpeedIndex].Value = arr[i].max_velocity;
                    grid.Rows[i].Cells[JerkIndex].Value = arr[i].max_jerk;
                    grid.Rows[i].Cells[CurvesIndex].Value = arr[i].MotionCureType;

                    grid.Rows[i].Cells[HomeModeIndex].Value = arr[i].m_HomeMode;
                    grid.Rows[i].Cells[HomeHighSpeedIndex].Value = arr[i].m_HomeHighSpeed;
                    grid.Rows[i].Cells[HomeLowSpeedIndex].Value = arr[i].m_HomeLowSpeed;
                    grid.Rows[i].Cells[HomeOffsetIndex].Value = arr[i].m_HomeOffset;

                    grid.Rows[i].Cells[SoftPELIndex].Value = arr[i].m_SPELPos;
                    grid.Rows[i].Cells[SoftNELIndex].Value = arr[i].m_SNELPos;
                    grid.Rows[i].Cells[AccTimeIndex].Value = arr[i].m_AccTime;
                    grid.Rows[i].Cells[DecTimeIndex].Value = arr[i].m_DecTime;

                    din_AxisSpeedScale.Value = arr[i].m_SpeedScale;
                }
            }
            //电爪参数页由 InitialGripPara() 自己读文件填表，这里不用再刷
        }
        public void ShowAxisIOStatus()
        {
            if (MainData.MotionCard0.m_bInitOK)
            {
                bool bSvOnFlag = true;
                for (int i = 0; i <= MainData.vAxis.Length - 1; i++)
                {
                    if (!MainData.vAxis[i].SVON)
                    {
                        bSvOnFlag = false;
                        break;
                    }
                }
                if (bSvOnFlag == false)
                {
                    btn_全部轴励磁.BackColor = Color.Gray;
                }
                else
                {
                    btn_全部轴励磁.BackColor = Color.LightGreen;
                }

                for (int g = 0; g < gridArr.Length; g++)
                {
                    YKAxis[] arr = axisGroupArr[g];
                    System.Windows.Forms.DataGridView grid = gridArr[g];
                    for (int i = 0; i <= arr.Length - 1; i++)
                    {
                        grid.Rows[i].Cells[PELIndex].Style.BackColor = (arr[i].PEL || arr[i].SPEL) ? Color.Red : Color.Gray;
                        grid.Rows[i].Cells[ORGIndex].Style.BackColor = arr[i].ORG ? Color.Green : Color.Gray;
                        grid.Rows[i].Cells[NELIndex].Style.BackColor = (arr[i].NEL || arr[i].SNEL) ? Color.Red : Color.Gray;
                        grid.Rows[i].Cells[ArmIndex].Style.BackColor = arr[i].ALM ? Color.Red : Color.Gray;
                        grid.Rows[i].Cells[HomeDoneIndex].Style.BackColor = arr[i].m_bHomeDone ? Color.Green : Color.Red;
                        grid.Rows[i].Cells[FlagSvOnIndex].Style.BackColor = arr[i].SVON ? Color.Green : Color.Red;
                        grid.Rows[i].Cells[HomeDoneIndex].Value = arr[i].m_SpeedScale;
                    }
                }
            }
            else
            {
                for (int g = 0; g < gridArr.Length; g++)
                {
                    YKAxis[] arr = axisGroupArr[g];
                    System.Windows.Forms.DataGridView grid = gridArr[g];
                    for (int i = 0; i <= arr.Length - 1; i++)
                    {
                        grid.Rows[i].Cells[PELIndex].Style.BackColor = Color.Gray;
                        grid.Rows[i].Cells[ORGIndex].Style.BackColor = Color.Gray;
                        grid.Rows[i].Cells[NELIndex].Style.BackColor = Color.Gray;
                        grid.Rows[i].Cells[ArmIndex].Style.BackColor = Color.Red;
                        grid.Rows[i].Cells[HomeDoneIndex].Style.BackColor = Color.Red;
                        grid.Rows[i].Cells[FlagSvOnIndex].Style.BackColor = Color.Gray;
                        grid.Rows[i].Cells[HomeDoneIndex].Value = arr[i].m_SpeedScale;
                    }
                }
            }
        }


        public void ShowException(Exception exception)
        {
            MessageBox.Show("Exception caught:\n" + exception.Message, "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
        }

        #region ============ 电爪参数页（整页是设计器画的 Form_GripPara，这里只管嵌进去） ============
        private Form_GripPara m_formGripPara;         //「电爪参数」页签里嵌的那个设计器窗体
        private bool m_bGripInitRunning = false;      //初始化正在跑，防止连点
        private string m_strGripInitReason = "";      //后台线程带回来的失败原因

        /// <summary>
        /// 初始化 / 回原要干的活：参数页和嵌入的控制页都把它交给 RunGripInitAsync，
        /// 由那边统一做加锁、二次确认、后台执行和失败提示；返回 false 时 strReason 带失败原因。
        /// </summary>
        public delegate bool GripInitWorker(out string strReason);

        /// <summary>
        /// 建「电爪参数」页：界面是设计器画的 Form_GripPara（放在 Form_Grip\ 目录），
        /// 这里只把它当子窗体塞进 panel_GripPara，不再用代码一个个 new 控件。
        /// 只在构造函数里调一次，之后定时器调 ShowGripStatus 让它刷状态。
        /// </summary>
        private void InitialGripPara()
        {
            if (panel_GripPara == null) return;
            if (panel_GripPara.Controls.Count > 0) return;      //已经嵌过一次了

            try
            {
                m_formGripPara = new Form_GripPara();
                m_formGripPara.RunInit = RunGripInitAsync;      //初始化流程还走本页的公共方法

                m_formGripPara.TopLevel = false;                //Form 默认是顶级窗口，关掉才能嵌进面板
                m_formGripPara.FormBorderStyle = FormBorderStyle.None;
                m_formGripPara.Dock = DockStyle.Fill;
                panel_GripPara.Controls.Add(m_formGripPara);
                m_formGripPara.Show();

                //启动时读一次：电爪参数是设备参数，不依赖“打开产品”
                m_formGripPara.LoadFromFile();
            }
            catch (Exception err)
            {
                ShowException(err);
            }
        }

        /// <summary>定时刷新参数页的只读状态（真正填值在 Form_GripPara.RefreshStatus 里）</summary>
        public void ShowGripStatus()
        {
            if (m_formGripPara == null || m_formGripPara.IsDisposed) return;
            m_formGripPara.RefreshStatus();
        }

        internal static string GripStateText(ushort stateCode)
        {
            switch (stateCode)
            {
                case 0: return "运动中";
                case 1: return "到位置";
                case 2: return "夹住物体";
                case 3: return "物体掉落";
                default: return "未知(" + stateCode + ")";
            }
        }

        /// <summary>
        /// 初始化公共流程：自动运行拒绝 → 二次确认（默认“否”）→ 后台跑（抬 Z 要几秒，同步跑会卡界面）
        /// → 回来刷新表格 / 弹出失败原因。
        /// 真正的活在 work 里做（电爪参数页、电爪控制页共用这一套），失败原因由 work 的 out 参数带回，
        /// 存进 m_strGripInitReason 后再显示（后台线程写、await 之后才读，没有并发问题）。
        /// </summary>
        private async Task RunGripInitAsync(string strTitle, string strAsk, GripInitWorker work)
        {
            if (m_bGripInitRunning)
            {
                C_MessageBoxTimeOut.Show("上一次初始化还没结束，请稍等", "提示", 900);
                return;
            }
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && Logic.MachinePauseFlag == false)
            {
                MessageBox.Show("设备在自动运行中，不允许操作!");
                return;
            }
            if (MessageBox.Show(strAsk, strTitle, MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            m_bGripInitRunning = true;
            Cursor = Cursors.WaitCursor;
            if (m_formGripPara != null) m_formGripPara.SetBusy(true);     //参数页整页锁住，防止初始化中途再点别的行
            if (panel_GripCtrl != null) panel_GripCtrl.Enabled = false;   //控制页的按钮也一起锁住

            try
            {
                m_strGripInitReason = "";
                bool bOk = await Task.Run(new Func<bool>(delegate
                {
                    string strReason;
                    bool b = work(out strReason);
                    m_strGripInitReason = strReason;
                    return b;
                }));

                if (IsDisposed) return;                                  //等的时候界面被关了就别再碰控件

                ShowGripStatus();

                if (bOk)
                {
                    C_MessageBoxTimeOut.Show("电爪初始化完成", "提示", 1200);
                }
                else
                {
                    MessageBox.Show(this, "电爪初始化未完成：\r\n\r\n" + m_strGripInitReason, "提示",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception err)
            {
                ShowException(err);
            }
            finally
            {
                m_bGripInitRunning = false;
                if (!IsDisposed)
                {
                    if (m_formGripPara != null) m_formGripPara.SetBusy(false);
                    if (panel_GripCtrl != null) panel_GripCtrl.Enabled = true;
                    Cursor = Cursors.Default;
                }
            }
        }

        #endregion

        #region ============ 电爪控制页（整页是设计器画的 Form_GripControl，这里只管嵌进去） ============
        private Form_GripControl m_formGripCtrl;      //「电爪控制」页签里嵌的那个设计器窗体

        /// <summary>
        /// 建「电爪控制」页：界面是设计器画的 Form_GripControl（放在 Form_Grip\ 目录），
        /// 这里只把它当子窗体塞进 panel_GripCtrl，不再用代码一个个 new 控件。
        /// 只在构造函数里调一次，之后定时器调 ShowGripCtrlStatus 让它刷状态。
        /// </summary>
        private void InitialGripControl()
        {
            if (panel_GripCtrl == null) return;
            if (panel_GripCtrl.Controls.Count > 0) return;      //已经嵌过一次了

            try
            {
                m_formGripCtrl = new Form_GripControl();
                m_formGripCtrl.RunInit = RunGripInitAsync;     //初始化流程还走本页的公共方法

                m_formGripCtrl.TopLevel = false;               //Form 默认是顶级窗口，关掉才能嵌进面板
                m_formGripCtrl.FormBorderStyle = FormBorderStyle.None;
                m_formGripCtrl.Dock = DockStyle.Fill;
                panel_GripCtrl.Controls.Add(m_formGripCtrl);
                m_formGripCtrl.Show();
            }
            catch (Exception err)
            {
                ShowException(err);
            }
        }

        /// <summary>定时刷新控制页的只读状态（真正填值在 Form_GripControl.RefreshStatus 里）</summary>
        public void ShowGripCtrlStatus()
        {
            if (m_formGripCtrl == null || m_formGripCtrl.IsDisposed) return;
            m_formGripCtrl.RefreshStatus();
        }
        #endregion

        /// <summary>
        /// 一键把默认轴参数（允许偏差0.015，加速/减速0.05s，手动30，自动100，最大300，变加速度10000）应用到全部轴，填入表格后点“保存”才写入ini并下发给卡
        /// </summary>
        private void btn_默认参数_Click(object sender, EventArgs e)
        {
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
            {
                MessageBox.Show("设备在自动运行中，不允许操作!");
                return;
            }
            if (MessageBox.Show($"确定把默认参数应用到全部 {MainData.vAxis.Length} 个轴吗?\n" +
                                $"允许偏差={YKAxis.DEF_AllowDeviation} 加速/减速={YKAxis.DEF_AccTime}s 手动={YKAxis.DEF_ManualRunSpeed} 自动={YKAxis.DEF_AutoRunSpeed} 最大={YKAxis.DEF_MaxSpeed} 变加速度={YKAxis.DEF_MaxJerk}",
                "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            try
            {
                for (int g = 0; g < gridArr.Length; g++)
                {
                    YKAxis[] arr = axisGroupArr[g];
                    System.Windows.Forms.DataGridView grid = gridArr[g];
                    for (int i = 0; i < arr.Length; i++)
                    {
                        arr[i].m_AllowDeviation = YKAxis.DEF_AllowDeviation;
                        arr[i].m_AccTime = YKAxis.DEF_AccTime;
                        arr[i].m_DecTime = YKAxis.DEF_DecTime;
                        arr[i].m_ManualRunSpeed = YKAxis.DEF_ManualRunSpeed;
                        arr[i].m_AutoRunSpeed = YKAxis.DEF_AutoRunSpeed;
                        arr[i].max_velocity = YKAxis.DEF_MaxSpeed;
                        arr[i].max_jerk = YKAxis.DEF_MaxJerk;

                        grid.Rows[i].Cells[AllowDevIndex].Value = arr[i].m_AllowDeviation;
                        grid.Rows[i].Cells[AccTimeIndex].Value = arr[i].m_AccTime;
                        grid.Rows[i].Cells[DecTimeIndex].Value = arr[i].m_DecTime;
                        grid.Rows[i].Cells[ManualSpeedIndex].Value = arr[i].m_ManualRunSpeed;
                        grid.Rows[i].Cells[AutoSpeedIndex].Value = arr[i].m_AutoRunSpeed;
                        grid.Rows[i].Cells[MaxSpeedIndex].Value = arr[i].max_velocity;
                        grid.Rows[i].Cells[JerkIndex].Value = arr[i].max_jerk;
                    }
                }
                C_MessageBoxTimeOut.Show("默认参数已应用到全部轴，请点击保存生效", "提示", 1200);
            }
            catch (Exception err)
            {
                ShowException(err);
            }
        }

        private void btn_SavePara_Click(object sender, EventArgs e)
        {
            try
            {
                if (CPath.ProductName == "")
                {
                    Form_Main.Instance().ShowMessage("产品为空，无法保存");
                    return;
                }

                GetParaFromUI();
                // 启动异步任务
                var task = Task.Run(() =>
                {
                    try
                    {

                        MainData.Write_AxisMacPara(CPath.AxisParaFilePath);

                        for (int i = 0; i < MainData.vAxis.Length; i++)
                        {
                            MainData.vAxis[i].SetAxisPara();
                        }
                        //设置各轴的软限位参数
                        MainData.EnableSoftLimit();
                    }
                    catch (Exception ex)
                    {
                        // 在异步任务中捕获异常并处理
                        Form_Main.Instance()?.ShowMessage($"轴参数保存失败: {ex.Message}");
                    }
                   
                });

                C_MessageBoxTimeOut.Show("参数保存成功", "提示", 700);
                // 等待异步任务完成
               
            }
            catch
            {
                Form_Main.Instance().ShowMessage("轴参数保存失败catch!");
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (this.Visible == true)
            {
               ShowAxisIOStatus();
               ShowGripStatus();
               ShowGripCtrlStatus();
            }
        }

        private void btn_全部轴励磁_Click(object sender, EventArgs e)
        {
            bool bAllAxisSvOnFlag = true;
            for (int i = 0; i <= MainData.vAxis.Length - 1; i++)
            {
                if (!MainData.vAxis[i].SVON)
                {
                    bAllAxisSvOnFlag = false;
                    break;
                }
            }
            if (bAllAxisSvOnFlag == false)
            {
                for (int i = 0; i <= MainData.vAxis.Length - 1; i++)
                {
                    MainData.vAxis[i].ServoOn();
                }    
            }
            else
            {
                for (int i = 0; i <= MainData.vAxis.Length - 1; i++)
                {
                    MainData.vAxis[i].ServoOff();
                }
            }
        }

        private void dataGridViewX1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            YKAxis axis = GetAxisFromCell(sender, e);
            if (axis == null)
            {
                return;
            }
            if (e.ColumnIndex != FlagSvOnIndex)// 点击的是"轴励磁"列 
            {
                return;
            }
            if (axis.SVON)
            {
                axis.ServoOff();
            }
            else
            {
                axis.ServoOn();
            }
        }

        private void btn_清除轴状态_Click(object sender, EventArgs e)
        {
            int index = SelectMotorCob.SelectedIndex;
            if(index == -1)
            {
                MessageBox.Show("请选择轴！");
                return;
            }
            MainData.vAxis[index].ResetAxisStopReason();
        }

        private void btn_清除驱动器报警_Click(object sender, EventArgs e)
        {
            int index = SelectMotorCob.SelectedIndex;
            if (index == -1)
            {
                MessageBox.Show("请选择轴！");
                return;
            }
            MainData.vAxis[index].ResetDriveWarn();

            
        }

        private void dataGridViewX1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex != ArmIndex)// 清除轴报警状态 
            {
                return;
            }
            YKAxis axis = GetAxisFromCell(sender, e);
            if (axis == null)
            {
                return;
            }
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
            {
                MessageBox.Show("设备在自动运行中，不允许操作!");
                return;
            }
            if (MessageBox.Show($"确定清除轴[{axis.m_AxisID}]状态吗?", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }
            if (true)
            {
                axis.ResetAxisStopReason();
                axis.ResetDriveWarn();
            }

        }
    }
}
