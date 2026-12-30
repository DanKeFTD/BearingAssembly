//===== 2026-12-19 修改：A3/A6/B6 三个工位页已从 Form_DispensePara 删除（只留“坐标系测试”页），本文件整文件注释保留，不再参与编译 =====
//using MotionCardDll.YK;
//using System;
//using System.Drawing;
//using System.Windows.Forms;

//namespace AttachMachine
//{
//    /// <summary>
//    /// 点胶 —— 单个工位的参数 / 手动调试页（A3、A6、B6 三页共用这一份逻辑）。
//    ///
//    /// 【版面全部在窗体设计器里】三个工位页的控件都在 Form_DispensePara.Designer.cs 的三个页签中
//    /// （控件名只在末尾差一个 _A3 / _A6 / _B6 后缀），打开 Form_DispensePara 的设计视图就能看到完整三页，
//    /// 可以直接拖控件、改文字、双击按钮生成事件——和"针头清洗参数"窗口同一套做法。
//    ///
//    /// 【逻辑为什么还能共用】本类不再是 UserControl，只是一个"一页的逻辑"：
//    /// 构造时传入「宿主页签 + 名字后缀」，LoadControls() 按“控件名+后缀”把控件取过来，
//    /// 所以三个工位仍然只维护一份代码，加一个参数只改这里 + 设计器里三页各加一遍控件。
//    ///
//    /// 页面内容（四块）：
//    ///   1) 点胶线表格：10 条线的 启用 / 起点XY / 终点XY / 点胶Z / 速度，直接改、直接存；
//    ///   2) 工艺参数：默认速度、默认点胶Z、到位偏差 / 等待、单步超时、安全Z、未示教保护；
//    ///   3) 手动一键运动：【单线点胶】【全部点胶】走 Logic_Dispense 状态机（非阻塞），
//    ///      【停止】关胶 + 停坐标系 + 抬 Z，另有示教用的【移动到起点】【取当前→起点】；
//    ///   4) 状态区：坐标系 Inited / Active / Done / Warning、三轴位置、出胶输出、步骤与进度，
//    ///      右侧内嵌 Form_AxisControlDefine（本工位 4 支轴的使能 / Jog / 绝对定位）。
//    ///
//    /// 表格列定义见 LinePosGridBinder（列名同样带后缀，见 Col()）。
//    /// </summary>
//    public class DispensePage
//    {
//        #region ================= 字段 =================

//        private DispenseStation _station = DispenseStation.A3;
//        private DispensePara _para;
//        private DispenseStepObj _step;

//        private bool _manualRunning = false;
//        private DateTime _manualStartTime = DateTime.MinValue;

//        private Form_AxisControlDefine _axisForm;
//        private Timer timer1;

//        /// <summary>宿主页签（窗体设计器创建的 TabPage）</summary>
//        private readonly Control _root;

//        /// <summary>本页控件名后缀，如 "_A3"</summary>
//        private readonly string _suf;

//        // ==== 以下控件由 LoadControls() 按“名字+后缀”从页签里取（不在本类创建）====
//        private Label lblTitle, lblHint;
//        private DataGridView dgv;
//        private GroupBox grpLine, grpCraft, grpRun, grpStat;
//        private NumericUpDown numDefaultSpeed, numDefaultZ, numPosDev, numInPosWait, numStepTimeout, numSafeZ;
//        private CheckBox chkCheckTaught;
//        private Button btnSave, btnReload, btnRefresh;
//        private NumericUpDown numLineNo;
//        private Button btnRunOne, btnRunAll, btnStop, btnMoveStart, btnTakeStart, btnMoveZ, btnTakeZ;
//        private Label lblResult, lblMsg, lblStep, lblProgress;
//        private Label lblGroupInited, lblGroupActive, lblGroupDone, lblGroupWarn;
//        private Label lblPosX, lblPosY, lblPosZ, lblOutGlue;
//        private Panel pnlAxis;
//        private Label lblAxisPlaceholder;

//        #endregion

//        #region ================= 构造 =================

//        /// <summary>
//        /// 运行时用：接管某个页签里已经由窗体设计器摆好的控件，并绑定到指定工位。
//        /// </summary>
//        /// <param name="station">本页对应的工位</param>
//        /// <param name="root">宿主页签（窗体设计器创建的 TabPage）</param>
//        /// <param name="suffix">本页控件名后缀，如 "_A3"</param>
//        public DispensePage(DispenseStation station, Control root, string suffix)
//        {
//            _station = station;
//            _root = root;
//            _suf = suffix == null ? string.Empty : suffix;

//            LoadControls();

//            timer1 = new Timer();
//            timer1.Interval = 120;
//            timer1.Tick += timer1_Tick;
//            timer1.Start();

//            Bind(station);
//        }

//        /// <summary>绑定工位：取参数/步骤对象、刷新标题与轴名、内嵌轴操作窗</summary>
//        public void Bind(DispenseStation station)
//        {
//            _station = station;

//            try
//            {
//                DispenseParaStore.EnsureLoaded();

//                _para = DispenseParaStore.Para(station);
//                _step = DispenseParaStore.Step(station);

//                if (lblTitle != null) lblTitle.Text = DispenseParaStore.StationTitle((int)station) + " —— 点胶参数";
//                if (lblHint != null)
//                {
//                    lblHint.Text = "坐标系：" + GroupTitle(station) + "　|　出胶输出：" + OutTitle(station) +
//                                   "　|　表格里的值改完点【保存】才会写进 StationPara.ini";
//                }

//                YKAxis[] axes = BuildAxisArray();
//                if (axes.Length > 0)
//                {
//                    _axisForm = new Form_AxisControlDefine(axes);
//                    EmbedForm(pnlAxis, _axisForm, lblAxisPlaceholder);
//                }

//                ShowParaToUi();
//            }
//            catch (Exception ex)
//            {
//                Logger.GetInstance().Error("点胶参数页绑定工位失败", ex);
//                NeedleUiKit.ShowBuildError(_root, ex);
//            }
//        }

//        /// <summary>
//        /// 把本页需要的控件从宿主页签里取出来（名字 + 后缀）。
//        /// </summary>
//        private void LoadControls()
//        {
//            lblTitle = C<Label>("lblTitle");
//            lblHint = C<Label>("lblHint");

//            dgv = C<DataGridView>("dgv");

//            grpLine = C<GroupBox>("grpLine");
//            grpCraft = C<GroupBox>("grpCraft");
//            grpRun = C<GroupBox>("grpRun");
//            grpStat = C<GroupBox>("grpStat");

//            numDefaultSpeed = C<NumericUpDown>("numDefaultSpeed");
//            numDefaultZ = C<NumericUpDown>("numDefaultZ");
//            numPosDev = C<NumericUpDown>("numPosDev");
//            numInPosWait = C<NumericUpDown>("numInPosWait");
//            numStepTimeout = C<NumericUpDown>("numStepTimeout");
//            numSafeZ = C<NumericUpDown>("numSafeZ");
//            chkCheckTaught = C<CheckBox>("chkCheckTaught");

//            numLineNo = C<NumericUpDown>("numLineNo");
//            btnRunOne = C<Button>("btnRunOne");
//            btnRunAll = C<Button>("btnRunAll");
//            btnStop = C<Button>("btnStop");
//            btnMoveStart = C<Button>("btnMoveStart");
//            btnTakeStart = C<Button>("btnTakeStart");
//            btnMoveZ = C<Button>("btnMoveZ");
//            btnTakeZ = C<Button>("btnTakeZ");
//            btnSave = C<Button>("btnSave");
//            btnReload = C<Button>("btnReload");
//            btnRefresh = C<Button>("btnRefresh");

//            lblGroupInited = C<Label>("lblGroupInited");
//            lblGroupActive = C<Label>("lblGroupActive");
//            lblGroupDone = C<Label>("lblGroupDone");
//            lblGroupWarn = C<Label>("lblGroupWarn");
//            lblPosX = C<Label>("lblPosX");
//            lblPosY = C<Label>("lblPosY");
//            lblPosZ = C<Label>("lblPosZ");
//            lblOutGlue = C<Label>("lblOutGlue");
//            lblStep = C<Label>("lblStep");
//            lblProgress = C<Label>("lblProgress");
//            lblResult = C<Label>("lblResult");
//            lblMsg = C<Label>("lblMsg");

//            pnlAxis = C<Panel>("pnlAxis");
//            lblAxisPlaceholder = C<Label>("lblAxisPlaceholder");
//        }

//        private T C<T>(string name) where T : class
//        {
//            if (_root == null) return null;
//            Control[] a = _root.Controls.Find(name + _suf, true);
//            return a.Length > 0 ? a[0] as T : null;
//        }

//        /// <summary>表格列名也带后缀（三个工位页的表格列互不重名，设计器才不会撞名）</summary>
//        private string Col(string baseName)
//        {
//            return baseName + _suf;
//        }

//        private static string GroupTitle(DispenseStation st)
//        {
//            switch (st)
//            {
//                case DispenseStation.A3: return "YKGroupA3（索引 1）";
//                case DispenseStation.A6: return "YKGroupA6（索引 2）";
//                case DispenseStation.B6: return "YKGroupB6（索引 3）";
//            }
//            return "—";
//        }

//        private static string OutTitle(DispenseStation st)
//        {
//            switch (st)
//            {
//                case DispenseStation.A3: return "左下层涂脂开始";
//                case DispenseStation.A6: return "左上层涂脂开始";
//                case DispenseStation.B6: return "右点胶开始";
//            }
//            return "—";
//        }

//        private YKAxis[] BuildAxisArray()
//        {
//            switch (_station)
//            {
//                case DispenseStation.A3: return MainData.A3AxisArry;
//                case DispenseStation.A6: return MainData.A6AxisArry;
//                case DispenseStation.B6: return MainData.B6AxisArry;
//            }
//            return new YKAxis[0];
//        }

//        private void EmbedForm(Control host, Form child, Control placeholder)
//        {
//            try
//            {
//                if (placeholder != null && host.Controls.Contains(placeholder))
//                {
//                    host.Controls.Remove(placeholder);
//                    placeholder.Dispose();
//                }

//                child.TopLevel = false;
//                child.FormBorderStyle = FormBorderStyle.None;
//                child.Parent = _root;
//                host.Controls.Add(child);
//                child.Location = new Point(
//                    Math.Max(0, (host.Width - child.Width) / 2),
//                    Math.Max(0, (host.Height - child.Height) / 2));
//                child.Show();
//            }
//            catch (Exception ex)
//            {
//                Logger.GetInstance().Error("点胶页嵌入轴操作窗口失败", ex);
//            }
//        }

//        #endregion

//        /// <summary>在表格里点某一行 → 线号框跟着变，示教按钮就作用于这一行</summary>
//        public void SyncLineNoToSelection()
//        {
//            try
//            {
//                if (dgv == null || dgv.CurrentRow == null || numLineNo == null) return;
//                int row = dgv.CurrentRow.Index;
//                if (row < 0) return;

//                decimal v = row + 1;
//                if (v < numLineNo.Minimum) v = numLineNo.Minimum;
//                if (v > numLineNo.Maximum) v = numLineNo.Maximum;
//                numLineNo.Value = v;
//            }
//            catch
//            {
//            }
//        }

//        #region ================= 参数 ↔ 界面 =================

//        public void ShowParaToUi()
//        {
//            if (_para == null) return;

//            try
//            {
//                _para.RefreshPos();
//                DispenseParaStore.Load(_station);

//                numDefaultSpeed.Value = ToDecimal(_para.DefaultSpeed);
//                numDefaultZ.Value = ToDecimal(_para.DefaultDispenseZ);
//                numPosDev.Value = ToDecimal(_para.PosDeviation);
//                numInPosWait.Value = ToDecimal(_para.InPosWaitS);
//                numStepTimeout.Value = ToDecimal(_para.StepTimeoutS);
//                numSafeZ.Value = ToDecimal(_para.SafeZ);
//                chkCheckTaught.Checked = _para.CheckPosTaught;

//                // 表格
//                dgv.RowCount = _para.Lines == null ? 0 : _para.Lines.Count;
//                for (int i = 0; i < dgv.RowCount; i++)
//                {
//                    dgv.Rows[i].Cells[Col("col_LineNo")].Value = (i + 1).ToString();
//                }
//                LinePosGridBinder.Show(dgv, _para.Lines, _suf);
//            }
//            catch (Exception ex)
//            {
//                Logger.GetInstance().Error("点胶参数显示失败", ex);
//            }
//        }

//        public void GetParaFromUi()
//        {
//            if (_para == null) return;

//            _para.DefaultSpeed = (double)numDefaultSpeed.Value;
//            _para.DefaultDispenseZ = (double)numDefaultZ.Value;
//            _para.PosDeviation = (double)numPosDev.Value;
//            _para.InPosWaitS = (double)numInPosWait.Value;
//            _para.StepTimeoutS = (double)numStepTimeout.Value;
//            _para.CheckPosTaught = chkCheckTaught.Checked;

//            // 安全 Z 是工位参数（WaitZ），改的时候要同步到工位，保存才不会只写了一半
//            double safeZ = (double)numSafeZ.Value;
//            switch (_station)
//            {
//                case DispenseStation.A3: AStaionPos.A3Glue.WaitZ = safeZ; break;
//                case DispenseStation.A6: AStaionPos.A6Grease.WaitZ = safeZ; break;
//                case DispenseStation.B6: BStaionPos.B6Grease.WaitZ = safeZ; break;
//            }
//            _para.SafeZ = safeZ;

//            // 表格 → 参数（含点胶Z / 速度 / 开关胶位置）
//            LinePosGridBinder.Collect(dgv, _para.Lines, "点胶",
//                (name, oldVal, newVal) =>
//                {
//                    try
//                    {
//                        Form_Main.Instance().AddModifyRecord(name, oldVal.ToString("0.000"), newVal.ToString("0.000"));
//                    }
//                    catch
//                    {
//                    }
//                }, _suf);
//        }

//        /// <summary>NumericUpDown 用 decimal，参数都是 double，这里统一夹一次范围防止越界异常</summary>
//        private static decimal ToDecimal(double v)
//        {
//            if (double.IsNaN(v) || double.IsInfinity(v)) return 0;
//            if (v > 100000) return 100000;
//            if (v < -100000) return -100000;
//            return (decimal)v;
//        }

//        #endregion

//        #region ================= 保存 / 重载 =================

//        public void SavePara()
//        {
//            if (_para == null) return;

//            try
//            {
//                GetParaFromUi();

//                bool posOk = NeedlePara.WriteStationPos((int)_station);     // 线表 + 安全Z → StationPara.ini
//                bool craftOk = DispenseParaStore.Save(_station);            // 工艺参数 → DispensePara.ini

//                if (posOk && craftOk)
//                {
//                    Logger.GetInstance().Info($"{_para.Name} 参数已保存");
//                    C_MessageBoxTimeOut.Show("参数保存成功", "提示", 700);
//                }
//                else
//                {
//                    Form_Main.Instance().ShowMessage($"参数保存失败：位置={posOk}，工艺={craftOk}");
//                }
//            }
//            catch (Exception ex)
//            {
//                Form_Main.Instance().ShowMessage("参数保存失败：" + ex.Message);
//            }
//        }

//        public void ReloadPara()
//        {
//            try
//            {
//                NeedlePara.ReadStationPos((int)_station);
//                DispenseParaStore.Load(_station);
//                ShowParaToUi();
//                C_MessageBoxTimeOut.Show("已从文件重新加载", "提示", 700);
//            }
//            catch (Exception ex)
//            {
//                Form_Main.Instance().ShowMessage("重新加载失败：" + ex.Message);
//            }
//        }

//        #endregion

//        #region ================= 示教辅助：移动 / 取当前 =================

//        private int SelectedLineIndex
//        {
//            get
//            {
//                int idx = (int)numLineNo.Value - 1;
//                if (_para == null || _para.Lines == null) return -1;
//                if (idx < 0 || idx >= _para.Lines.Count) return -1;
//                return idx;
//            }
//        }

//        public void MoveToStart()
//        {
//            if (_para == null || !CheckManualReady()) return;

//            int idx = SelectedLineIndex;
//            if (idx < 0) return;

//            LinePos line = _para.Lines[idx];
//            if (MessageBox.Show(_root, $"把 X/Y 移到线 {idx + 1} 的起点（{line.StartX:F3}, {line.StartY:F3}）吗？\r\n先抬 Z 到安全高度。",
//                    "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
//            {
//                return;
//            }

//            _para.AxisZ.MoveAbsPosBaseManual(_para.SafeZ);
//            _para.AxisX.MoveAbsPosBaseManual(line.StartX);
//            _para.AxisY.MoveAbsPosBaseManual(line.StartY);
//            if (lblMsg != null) lblMsg.Text = $"已发送：线 {idx + 1} 起点";
//        }

//        public void TakeStart()
//        {
//            if (_para == null) return;

//            int idx = SelectedLineIndex;
//            if (idx < 0) return;

//            if (MessageBox.Show(_root, $"把线 {idx + 1} 的起点更新为当前 X/Y（{_para.AxisX.m_NowPosMm:F3}, {_para.AxisY.m_NowPosMm:F3}）吗？",
//                    "位置更新", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
//            {
//                return;
//            }

//            dgv.Rows[idx].Cells[Col("col_StartX")].Value = _para.AxisX.m_NowPosMm;
//            dgv.Rows[idx].Cells[Col("col_StartY")].Value = _para.AxisY.m_NowPosMm;
//            if (lblMsg != null) lblMsg.Text = $"已取当前为线 {idx + 1} 起点（记得保存）";
//        }

//        public void MoveToDispenseZ()
//        {
//            if (_para == null || !CheckManualReady()) return;

//            int idx = SelectedLineIndex;
//            if (idx < 0) return;

//            double z = _para.DispenseZOf(_para.Lines[idx]);
//            if (MessageBox.Show(_root, $"把 Z 移到线 {idx + 1} 的点胶高度 {z:F3} 吗？", "确认",
//                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
//            {
//                return;
//            }

//            _para.AxisZ.MoveAbsPosBaseManual(z);
//            if (lblMsg != null) lblMsg.Text = $"已发送：Z → {z:F3}";
//        }

//        public void TakeDispenseZ()
//        {
//            if (_para == null) return;

//            int idx = SelectedLineIndex;
//            if (idx < 0) return;

//            if (MessageBox.Show(_root, $"把线 {idx + 1} 的点胶 Z 更新为当前 Z（{_para.AxisZ.m_NowPosMm:F3}）吗？",
//                    "位置更新", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
//            {
//                return;
//            }

//            dgv.Rows[idx].Cells[Col("col_DispenseZ")].Value = _para.AxisZ.m_NowPosMm;
//            if (lblMsg != null) lblMsg.Text = $"已取当前为线 {idx + 1} 点胶Z（记得保存）";
//        }

//        #endregion

//        #region ================= 一键点胶 / 停止 =================

//        /// <summary>【单线点胶】</summary>
//        public void RunOne()
//        {
//            RunDispense(false);
//        }

//        /// <summary>【全部点胶】</summary>
//        public void RunAll()
//        {
//            RunDispense(true);
//        }

//        private void RunDispense(bool allLines)
//        {
//            if (_para == null || _step == null) return;
//            if (!CheckManualReady()) return;

//            GetParaFromUi();
//            _para.RefreshPos();

//            if (allLines)
//            {
//                bool any = false;
//                foreach (LinePos line in _para.Lines)
//                {
//                    if (line != null && line.UsePos && line.IsTaught) { any = true; break; }
//                }
//                if (!any)
//                {
//                    Form_Main.Instance().ShowMessage("没有【启用且已示教】的点胶线，无法执行。");
//                    return;
//                }
//            }
//            else
//            {
//                int idx = SelectedLineIndex;
//                if (idx < 0) return;

//                LinePos line = _para.Lines[idx];
//                if (_para.CheckPosTaught && !line.IsTaught)
//                {
//                    Form_Main.Instance().ShowMessage($"线 {idx + 1} 起点/终点全为 0（未示教），流程不会执行。");
//                    return;
//                }
//            }

//            string what = allLines ? "全部启用线" : ("线 " + ((int)numLineNo.Value));
//            if (MessageBox.Show(_root,
//                    $"即将执行【{_para.Name}】（{what}）：\r\n" +
//                    $"安全Z={_para.SafeZ:F3}　默认点胶Z={_para.DefaultDispenseZ:F3}　默认速度={_para.DefaultSpeed:F1}\r\n" +
//                    $"坐标系：{GroupTitle(_station)}（未初始化会自动初始化）\r\n\r\n" +
//                    "请确认针头下方无障碍物、出胶量正常，然后点【是】开始。",
//                    "点胶确认", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
//            {
//                return;
//            }

//            _step.Reset();
//            _step.ManualMode = true;
//            _step.RunAll = allLines;
//            _step.LineIndex = allLines ? 0 : SelectedLineIndex;
//            _step.Start();

//            _manualRunning = true;
//            _manualStartTime = DateTime.Now;
//            if (lblResult != null)
//            {
//                lblResult.Text = "运行中";
//                lblResult.ForeColor = Color.DarkOrange;
//            }
//            if (lblMsg != null) lblMsg.Text = "已启动，判定坐标系…";
//            Logger.GetInstance().Info($"{_para.Name} 手动点胶启动（{what}）");
//        }

//        public void StopDispense()
//        {
//            if (_step == null) return;

//            if (_step.Busy)
//            {
//                if (MessageBox.Show(_root, "停止后立即关胶、停坐标系并抬 Z，继续吗？", "停止确认",
//                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
//                {
//                    return;
//                }
//                _step.Enter(DispenseStep.Step50);
//                if (lblMsg != null) lblMsg.Text = "已请求停止，正在关胶 / 抬 Z…";
//                Logger.GetInstance().Warning($"{_para.Name} 手动点胶被停止");
//                return;
//            }

//            // 空闲时【停止】当"急停 + 抬 Z"用
//            if (!CheckManualReady(true)) return;
//            if (_para.OutDispenseStart != null) Logic.SetOutPutOff(_para.OutDispenseStart);
//            if (_para.GroupInited) _para.Group.Stop();
//            _para.AxisZ.MoveAbsPosBaseManual(_para.SafeZ);
//            if (lblMsg != null) lblMsg.Text = "已关胶并抬 Z";
//        }

//        private bool CheckManualReady(bool ignoreBusy = false)
//        {
//            if (MainData.MotionCard0 == null || !MainData.MotionCard0.m_bInitOK)
//            {
//                Form_Main.Instance().ShowMessage("运动控制卡未连接！");
//                return false;
//            }
//            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
//            {
//                Form_Main.Instance().ShowMessage("设备正在自动运行，禁止手动操作！");
//                return false;
//            }
//            if (!ignoreBusy && _step != null && _step.Busy)
//            {
//                Form_Main.Instance().ShowMessage("点胶流程正在执行，请先【停止】再操作！");
//                return false;
//            }
//            return true;
//        }

//        #endregion

//        #region ================= 定时器 =================

//        private void timer1_Tick(object sender, EventArgs e)
//        {
//            try
//            {
//                TickManualFlow();
//                RefreshStatus();
//            }
//            catch (Exception ex)
//            {
//                Logger.GetInstance().Error("点胶参数页定时刷新异常", ex);
//            }
//        }

//        private void TickManualFlow()
//        {
//            if (!_manualRunning || _step == null || _para == null) return;

//            // 保护：万一有人切到自动运行，立即停止，避免手动流程和自动流程抢轴
//            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
//            {
//                _step.Enter(DispenseStep.Step50);
//                if (lblMsg != null) lblMsg.Text = "检测到自动运行，已强制停止手动点胶！";
//                Logger.GetInstance().Error($"{_para.Name} 手动点胶因整机转自动运行被停止");
//            }

//            DispenseResult r = MainProcess.Logic_Dispense(_step, _para);

//            if (r == DispenseResult.Running || r == DispenseResult.Wait) return;

//            _manualRunning = false;

//            if (r == DispenseResult.DoneOK || r == DispenseResult.Skip)
//            {
//                if (lblResult != null)
//                {
//                    lblResult.Text = r == DispenseResult.Skip ? "跳过" : "OK";
//                    lblResult.ForeColor = r == DispenseResult.Skip ? Color.DimGray : Color.Green;
//                }
//                if (lblMsg != null)
//                {
//                    lblMsg.Text = r == DispenseResult.Skip
//                        ? "没有需要点胶的线"
//                        : $"点胶完成，共 {_step.LineDone} 条线，用时 {(DateTime.Now - _manualStartTime).TotalSeconds:0.0}s";
//                }
//                Logger.GetInstance().Info($"{_para.Name} 手动点胶完成：{_step.LineDone} 条线");
//            }
//            else
//            {
//                if (lblResult != null)
//                {
//                    lblResult.Text = "NG";
//                    lblResult.ForeColor = Color.Red;
//                }
//                if (lblMsg != null)
//                {
//                    lblMsg.Text = string.IsNullOrEmpty(_step.ErrorMsg) ? $"结束：{r}" : _step.ErrorMsg;
//                }
//                Logger.GetInstance().Error($"{_para.Name} 手动点胶失败：{r} {_step.ErrorMsg}");
//            }

//            _step.ManualMode = false;
//        }

//        private void RefreshStatus()
//        {
//            if (_para == null) return;

//            // 坐标系状态
//            bool hasGroup = _para.Group != null;
//            bool inited = false, active = false, done = false, warn = false;

//            if (hasGroup && MainData.MotionCard0 != null && MainData.MotionCard0.m_bInitOK)
//            {
//                if (_para.Group.GetStatus())
//                {
//                    inited = _para.Group.点胶Status.Inited != 0;
//                    active = _para.Group.点胶Status.Active != 0;
//                    done = _para.Group.点胶Status.Done != 0;
//                    warn = _para.Group.点胶Status.Warnning != 0;
//                }
//            }

//            if (lblGroupInited != null)
//            {
//                lblGroupInited.Text = inited ? "已初始化" : "未初始化";
//                lblGroupInited.ForeColor = inited ? Color.Green : Color.Gray;
//            }
//            if (lblGroupActive != null)
//            {
//                lblGroupActive.Text = active ? "运动中" : "静止";
//                lblGroupActive.ForeColor = active ? Color.DarkOrange : Color.Gray;
//            }
//            if (lblGroupDone != null) lblGroupDone.Text = done ? "已完成" : "—";
//            if (lblGroupWarn != null)
//            {
//                lblGroupWarn.Text = warn ? "有报警" : "正常";
//                lblGroupWarn.ForeColor = warn ? Color.Red : Color.Green;
//            }

//            if (_para.AxisX != null && lblPosX != null) lblPosX.Text = _para.AxisX.m_NowPosMm.ToString("0.000");
//            if (_para.AxisY != null && lblPosY != null) lblPosY.Text = _para.AxisY.m_NowPosMm.ToString("0.000");
//            if (_para.AxisZ != null && lblPosZ != null) lblPosZ.Text = _para.AxisZ.m_NowPosMm.ToString("0.000");

//            if (_para.OutDispenseStart != null && lblOutGlue != null)
//            {
//                bool on = _para.OutDispenseStart.Value;
//                lblOutGlue.Text = on ? "ON（出胶中）" : "OFF";
//                lblOutGlue.ForeColor = on ? Color.Red : Color.Gray;
//            }

//            // 步骤 / 进度
//            if (_step != null)
//            {
//                if (lblStep != null) lblStep.Text = _step.Busy ? $"{(int)_step.Step}  {_step.Step}" : "空闲";
//                if (lblProgress != null)
//                {
//                    lblProgress.Text = _step.LineTotal <= 0
//                        ? "—"
//                        : $"{_step.LineDone} / {_step.LineTotal} 条线（当前第 {_step.LineIndex + 1} 条）";
//                }
//            }

//            // 轴操作窗（Form_AxisControlDefine）内部自带定时刷新，这里不用重复驱动

//            bool running = _step != null && _step.Busy;
//            if (btnRunOne != null) btnRunOne.Enabled = !running;
//            if (btnRunAll != null) btnRunAll.Enabled = !running;
//        }

//        #endregion
//    }
//}
