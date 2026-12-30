//===== 2026-12-19 修改：工位点胶线数据 / 通用点胶状态机已整套注释停用，坐标系测试页逻辑一并停用，本文件不再参与编译（旧代码保留在下面注释里）=====
//using MotionCardDll.YK;
//using System;
//using System.Drawing;
//using System.Windows.Forms;

//namespace AttachMachine
//{
//    /// <summary>
//    /// 点胶坐标系 —— 临时测试页（A3 / A6 / B6 三个工位共用一页，顶部切换工位）。
//    ///
//    /// 【版面在窗体设计器里】本页的控件在 Form_DispensePara.Designer.cs 的"坐标系测试"页签里
//    /// （控件名带 _T 后缀），打开窗体设计视图就能直接改版面；本文件只放逻辑。
//    ///
//    /// 目的：新加的"三个三轴坐标系"（MainData.YKGroupA3 / A6 / B6，索引 1 / 2 / 3）
//    /// 在接入自动流程之前，先能单独验证：
//    ///   1) 坐标系能不能按工位轴号绑定成功（Inited 是否变 1）；
//    ///   2) 坐标系走一个点 / 走一条线是否正常（Active / Done 是否按预期变化）；
//    ///   3) 点胶流程图（Logic_Dispense）能不能完整跑完一条线（含开胶 / 关胶）。
//    ///
//    /// 这页是"临时调试用"：参数就在正式的点胶参数页里改，这里只负责动和看状态。
//    /// </summary>
//    public class DispenseTestPage
//    {
//        #region ================= 字段 =================

//        private DispenseStation _station = DispenseStation.A3;
//        private DispensePara _para;
//        private DispenseStepObj _step;

//        private Timer timer1;
//        private bool _manualRunning = false;

//        /// <summary>宿主页签（窗体设计器创建的 TabPage）</summary>
//        private readonly Control _root;

//        /// <summary>本页控件名后缀，如 "_T"</summary>
//        private readonly string _suf;

//        // ==== 以下控件由 LoadControls() 按“名字+后缀”从页签里取（不在本类创建）====
//        private Label lblInited, lblActive, lblDone, lblWarn, lblAxisBind;
//        private Label lblPosX, lblPosY, lblPosZ, lblOut;
//        private Button btnInit, btnDeInit, btnStopGroup;
//        private NumericUpDown numX, numY, numZ;
//        private Button btnMovePoint, btnSafeZ;
//        private NumericUpDown numLineNo;
//        private Button btnRunOne, btnStopRun;
//        private Label lblStep;
//        private TextBox txtLog;

//        #endregion

//        /// <summary>
//        /// 运行时用：接管"坐标系测试"页签里已经由窗体设计器摆好的控件。
//        /// </summary>
//        /// <param name="root">宿主页签（窗体设计器创建的 TabPage）</param>
//        /// <param name="suffix">本页控件名后缀，如 "_T"</param>
//        public DispenseTestPage(Control root, string suffix)
//        {
//            _root = root;
//            _suf = suffix == null ? string.Empty : suffix;

//            LoadControls();

//            timer1 = new Timer();
//            timer1.Interval = 120;
//            timer1.Tick += timer1_Tick;
//            timer1.Start();

//            BindStation(DispenseStation.A3);
//        }

//        private void LoadControls()
//        {
//            lblInited = C<Label>("lblInited");
//            lblActive = C<Label>("lblActive");
//            lblDone = C<Label>("lblDone");
//            lblWarn = C<Label>("lblWarn");
//            lblAxisBind = C<Label>("lblAxisBind");

//            lblPosX = C<Label>("lblPosX");
//            lblPosY = C<Label>("lblPosY");
//            lblPosZ = C<Label>("lblPosZ");
//            lblOut = C<Label>("lblOut");

//            btnInit = C<Button>("btnInit");
//            btnDeInit = C<Button>("btnDeInit");
//            btnStopGroup = C<Button>("btnStopGroup");

//            numX = C<NumericUpDown>("numX");
//            numY = C<NumericUpDown>("numY");
//            numZ = C<NumericUpDown>("numZ");
//            btnMovePoint = C<Button>("btnMovePoint");
//            btnSafeZ = C<Button>("btnSafeZ");

//            numLineNo = C<NumericUpDown>("numLineNo");
//            btnRunOne = C<Button>("btnRunOne");
//            btnStopRun = C<Button>("btnStopRun");
//            lblStep = C<Label>("lblStep");

//            txtLog = C<TextBox>("txtLog");
//        }

//        private T C<T>(string name) where T : class
//        {
//            if (_root == null) return null;
//            Control[] a = _root.Controls.Find(name + _suf, true);
//            return a.Length > 0 ? a[0] as T : null;
//        }

//        #region ================= 绑定工位 =================

//        public void BindStation(DispenseStation st)
//        {
//            try
//            {
//                _station = st;
//                _para = DispenseParaStore.Para(st);
//                _step = DispenseParaStore.Step(st);

//                if (lblAxisBind != null) lblAxisBind.Text = AxisBindText(_para);
//                Log($"切换到 {DispenseParaStore.StationTitle((int)st)}");
//                RefreshStatus();
//            }
//            catch (Exception ex)
//            {
//                Logger.GetInstance().Error("点胶测试页绑定工位失败", ex);
//                Log("绑定工位失败：" + ex.Message);
//            }
//        }

//        private static string AxisBindText(DispensePara p)
//        {
//            if (p == null || p.AxisX == null || p.AxisY == null || p.AxisZ == null) return "—";

//            return $"X={p.AxisX.m_AxisID}（{p.AxisX.m_strName}）  " +
//                   $"Y={p.AxisY.m_AxisID}（{p.AxisY.m_strName}）  " +
//                   $"Z={p.AxisZ.m_AxisID}（{p.AxisZ.m_strName}）";
//        }

//        #endregion

//        #region ================= 坐标系操作 =================

//        private bool CheckReady(bool ignoreBusy = false)
//        {
//            if (MainData.MotionCard0 == null || !MainData.MotionCard0.m_bInitOK)
//            {
//                MessageBox.Show(_root, "运动控制卡未连接！", "提示");
//                return false;
//            }
//            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
//            {
//                MessageBox.Show(_root, "设备正在自动运行，禁止手动操作！", "提示");
//                return false;
//            }
//            if (!ignoreBusy && _step != null && _step.Busy)
//            {
//                MessageBox.Show(_root, "点胶流程正在执行，请先【停止】。", "提示");
//                return false;
//            }
//            return true;
//        }

//        public void InitGroup()
//        {
//            if (_para == null || !CheckReady(true)) return;

//            try
//            {
//                bool ok = _para.EnsureGroupInited();
//                Log(ok ? "坐标系初始化成功" : "坐标系初始化失败（检查轴号绑定 / 运动卡）");
//                if (!ok) MessageBox.Show(_root, "坐标系初始化失败，详见日志。", "提示");
//                RefreshStatus();
//            }
//            catch (Exception ex)
//            {
//                Log("初始化异常：" + ex.Message);
//            }
//        }

//        public void DeInitGroup()
//        {
//            if (_para == null || !CheckReady(true)) return;
//            if (_para.Group == null) return;

//            if (MessageBox.Show(_root, "释放坐标系后该工位三轴不能再用坐标系联动，继续吗？", "确认",
//                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
//            {
//                return;
//            }

//            try
//            {
//                bool ok = _para.Group.DeInit();
//                Log(ok ? "坐标系已释放" : "坐标系释放失败（可能本来就没初始化）");
//                RefreshStatus();
//            }
//            catch (Exception ex)
//            {
//                Log("释放异常：" + ex.Message);
//            }
//        }

//        public void StopGroup()
//        {
//            if (_para == null || _para.Group == null) return;

//            try
//            {
//                if (_para.OutDispenseStart != null) Logic.SetOutPutOff(_para.OutDispenseStart);
//                _para.Group.Stop();
//                Log("已停止坐标系运动并关胶");
//            }
//            catch (Exception ex)
//            {
//                Log("停止异常：" + ex.Message);
//            }
//        }

//        public void MoveToPoint()
//        {
//            if (_para == null || !CheckReady()) return;

//            if (!_para.EnsureGroupInited())
//            {
//                MessageBox.Show(_root, "坐标系未初始化，无法走点。", "提示");
//                return;
//            }

//            double x = (double)numX.Value;
//            double y = (double)numY.Value;
//            double z = (double)numZ.Value;

//            if (MessageBox.Show(_root, $"坐标系三轴联动走到 X={x:F3} Y={y:F3} Z={z:F3}？", "确认",
//                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
//            {
//                return;
//            }

//            YKGroup g = _para.Group;
//            g.Velocity = _para.DefaultSpeed;
//            g.transMode = 0;
//            g.transParaX = 0;
//            g.transParaY = 0;
//            g.transParaZ = 0;
//            g.bufferMode = 0;
//            g.PosX = x;
//            g.PosY = y;
//            g.PosZ = z;

//            bool ok = g.SetAbsMoveBase3轴() && g.Start();
//            Log(ok ? $"已下发定位：{x:F3}, {y:F3}, {z:F3}" : "定位下发失败");
//        }

//        public void RaiseZ()
//        {
//            if (_para == null || !CheckReady()) return;

//            try
//            {
//                _para.RefreshPos();
//                _para.AxisZ.MoveAbsPosBaseManual(_para.SafeZ);
//                Log($"Z 抬到安全高度 {_para.SafeZ:F3}");
//            }
//            catch (Exception ex)
//            {
//                Log("抬 Z 异常：" + ex.Message);
//            }
//        }

//        #endregion

//        #region ================= 点胶流程测试 =================

//        public void RunOneLine()
//        {
//            if (_para == null || _step == null || !CheckReady()) return;

//            DispenseParaStore.Load(_station);
//            _para.RefreshPos();

//            int idx = (int)numLineNo.Value - 1;
//            if (_para.Lines == null || idx < 0 || idx >= _para.Lines.Count)
//            {
//                MessageBox.Show(_root, "线号超出范围。", "提示");
//                return;
//            }
//            if (!_para.Lines[idx].IsTaught)
//            {
//                MessageBox.Show(_root, $"线 {idx + 1} 起点/终点全为 0（未示教），不会执行。", "提示");
//                return;
//            }

//            if (MessageBox.Show(_root,
//                    $"即将点胶：{_para.Name} 线 {idx + 1}\r\n" +
//                    $"起点（{_para.Lines[idx].StartX:F3}, {_para.Lines[idx].StartY:F3}）→ 终点（{_para.Lines[idx].EndX:F3}, {_para.Lines[idx].EndY:F3}）\r\n" +
//                    $"点胶Z={_para.DispenseZOf(_para.Lines[idx]):F3}　速度={_para.SpeedOf(_para.Lines[idx]):F1}\r\n\r\n" +
//                    "确认针头下方就位后点【是】。",
//                    "点胶确认", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
//            {
//                return;
//            }

//            _step.Reset();
//            _step.ManualMode = true;
//            _step.RunAll = false;
//            _step.LineIndex = idx;
//            _step.Start();

//            _manualRunning = true;
//            Log($"启动点胶：线 {idx + 1}");
//        }

//        public void StopRun()
//        {
//            if (_step == null) return;

//            if (_step.Busy)
//            {
//                _step.Enter(DispenseStep.Step50);
//                Log("已请求停止（关胶 + 抬 Z）");
//                return;
//            }

//            if (_para == null || !CheckReady(true)) return;
//            if (_para.OutDispenseStart != null) Logic.SetOutPutOff(_para.OutDispenseStart);
//            if (_para.GroupInited) _para.Group.Stop();
//            _para.AxisZ.MoveAbsPosBaseManual(_para.SafeZ);
//            Log("已关胶、停坐标系并抬 Z");
//        }

//        #endregion

//        #region ================= 定时器 =================

//        private void timer1_Tick(object sender, EventArgs e)
//        {
//            try
//            {
//                if (_manualRunning && _step != null && _para != null)
//                {
//                    DispenseResult r = MainProcess.Logic_Dispense(_step, _para);

//                    if (r != DispenseResult.Running && r != DispenseResult.Wait)
//                    {
//                        _manualRunning = false;
//                        _step.ManualMode = false;

//                        if (r == DispenseResult.DoneOK || r == DispenseResult.Skip)
//                            Log($"点胶结束：{r}，完成 {_step.LineDone} 条");
//                        else
//                            Log($"点胶失败：{_step.ErrorMsg}");
//                    }
//                }

//                RefreshStatus();
//            }
//            catch (Exception ex)
//            {
//                Logger.GetInstance().Error("点胶测试页定时刷新异常", ex);
//            }
//        }

//        private void RefreshStatus()
//        {
//            if (_para == null) return;

//            bool inited = false, active = false, done = false, warn = false;
//            if (_para.Group != null && MainData.MotionCard0 != null && MainData.MotionCard0.m_bInitOK)
//            {
//                if (_para.Group.GetStatus())
//                {
//                    inited = _para.Group.点胶Status.Inited != 0;
//                    active = _para.Group.点胶Status.Active != 0;
//                    done = _para.Group.点胶Status.Done != 0;
//                    warn = _para.Group.点胶Status.Warnning != 0;
//                }
//            }

//            if (lblInited != null)
//            {
//                lblInited.Text = inited ? "已初始化" : "未初始化";
//                lblInited.ForeColor = inited ? Color.Green : Color.Gray;
//            }
//            if (lblActive != null)
//            {
//                lblActive.Text = active ? "运动中" : "静止";
//                lblActive.ForeColor = active ? Color.DarkOrange : Color.Gray;
//            }
//            if (lblDone != null) lblDone.Text = done ? "已完成" : "—";
//            if (lblWarn != null)
//            {
//                lblWarn.Text = warn ? $"有报警（{(int)_para.Group.点胶Status.WarnID}）" : "正常";
//                lblWarn.ForeColor = warn ? Color.Red : Color.Green;
//            }

//            if (_para.AxisX != null && lblPosX != null) lblPosX.Text = _para.AxisX.m_NowPosMm.ToString("0.000");
//            if (_para.AxisY != null && lblPosY != null) lblPosY.Text = _para.AxisY.m_NowPosMm.ToString("0.000");
//            if (_para.AxisZ != null && lblPosZ != null) lblPosZ.Text = _para.AxisZ.m_NowPosMm.ToString("0.000");

//            if (_para.OutDispenseStart != null && lblOut != null)
//            {
//                bool on = _para.OutDispenseStart.Value;
//                lblOut.Text = on ? "ON（出胶中）" : "OFF";
//                lblOut.ForeColor = on ? Color.Red : Color.Gray;
//            }

//            if (_step != null && lblStep != null)
//            {
//                lblStep.Text = _step.Busy
//                    ? $"步骤：{(int)_step.Step}  {_step.Step}　线 {_step.LineIndex + 1}（{_step.LineDone}/{_step.LineTotal}）"
//                    : "步骤：空闲";
//            }

//            if (btnRunOne != null) btnRunOne.Enabled = !(_step != null && _step.Busy);
//        }

//        private void Log(string msg)
//        {
//            try
//            {
//                if (txtLog == null) return;
//                txtLog.AppendText($"{DateTime.Now:HH:mm:ss}  {msg}\r\n");
//            }
//            catch
//            {
//            }
//        }

//        #endregion
//    }
//}
