# -*- coding: utf-8 -*-
# 2026-12-28 Form_TestMeasureHigh.cs：增加 6 个测量位置 XYZ 的编辑/取当前位置/移动到该位置/保存，
#            一键测量前自动移动到所选位置 XYZ，测完把 Z 抬回等待位并复位安全屏蔽
import io

path = r"E:/1.项目/1、轴承组装机/BeraringAssmblyMathine1228/MainCode/05—FormCalibration/MeasureHighTest/Form_TestMeasureHigh.cs"
with io.open(path, "r", encoding="utf-8-sig", newline="") as f:
    s = f.read().replace("\r\n", "\n")

def rep(old, new, cnt=1):
    global s
    assert s.count(old) == cnt, ("not found or multiple: " + old[:90].replace("\n", "|") + " count=" + str(s.count(old)))
    s = s.replace(old, new, cnt)

# 1) 字段
rep(
r"""        private int _runStartHole = 1;    // 初始穴位 1~8
""",
r"""        private int _runStartHole = 1;    // 初始穴位 1~8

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
""")

# 2) 保存按钮：写盘前先收 XYZ 表格
rep(
r"""                bool okLeft = _paraLeft.WriteToFile(Machine.MeasureHighDataPath);
                bool okRight = _paraRight.WriteToFile(Machine.MeasureHighDataPath);
""",
r"""                //===== 2026-12-28 新增：保存前先把 XYZ 表格里未提交的坐标收回当前转盘参数，避免改了没保存 =====
                CollectPosGridToPara(cmbTurntable.SelectedIndex == 1 ? 1 : 0);
                bool okLeft = _paraLeft.WriteToFile(Machine.MeasureHighDataPath);
                bool okRight = _paraRight.WriteToFile(Machine.MeasureHighDataPath);
""")

# 3) 一键测量：手动移动中禁止启动 + 检查失败复位安全屏蔽
rep(
r"""            //【修改前原文】private void BtnHoleMeasure_Click(...) { }

            if (!IsMeasureRunning())
            {
                Memory.TempMeasureHeigh = true;
                string strErr = CheckMeasureCondition();
                if (strErr != "")
                {
                    MessageBox.Show(this, strErr, "转盘测高", MessageBoxButtons.OK, MessageBoxIcon.Warning);
""",
r"""            //【修改前原文】private void BtnHoleMeasure_Click(...) { }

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
""")

# 4) 一键测量确认框：显示测量位置 XYZ
rep(
r"""            string strSensor = MainData.MeasureHighNames[GetTurntableSensorIndex(tableIndex)];
            string strConfirm =
""",
r"""            string strSensor = MainData.MeasureHighNames[GetTurntableSensorIndex(tableIndex)];
            //===== 2026-12-28 新增：确认框显示所选测量位置的 XYZ 坐标（全 0 = 未示教，测量时不移动轴）=====
            MachineHighMeasPara paraCfm = GetPara(tableIndex);
            double cfmX = paraCfm.GetPosX(posNo), cfmY = paraCfm.GetPosY(posNo), cfmZ = paraCfm.GetPosZ(posNo);
            string strPosXyz = (cfmX == 0 && cfmY == 0 && cfmZ == 0)
                ? "未设置（X/Y/Z 全 0，测量前不移动轴）"
                : $"X={cfmX:0.000}  Y={cfmY:0.000}  Z={cfmZ:0.000}（测量前先移动到该点）";
            string strConfirm =
""")

rep(
r"""                + $"测头：{strSensor}\r\n"
                + $"流程：每测一个穴位读一次测高 → {strTable}转 {TurntableStepDeg:0}°（共 {MachineHighMeasPara.HoleCount} 个穴位，最后一个测完不再转）\r\n"
""",
r"""                + $"测头：{strSensor}\r\n"
                + $"测量位置{posNo}坐标：{strPosXyz}\r\n"
                + $"流程：每测一个穴位读一次测高 → {strTable}转 {TurntableStepDeg:0}°（共 {MachineHighMeasPara.HoleCount} 个穴位，最后一个测完不再转）\r\n"
""")

# 5) RefreshGridFromPara 末尾联动刷新 XYZ 表格
rep(
r"""                    dataGridViewX1.Rows[row].Cells[col].Value = (dVal == 0) ? "" : dVal.ToString("0.0000");
                }
            }
        }
""",
r"""                    dataGridViewX1.Rows[row].Cells[col].Value = (dVal == 0) ? "" : dVal.ToString("0.0000");
                }
            }
            //===== 2026-12-28 新增：顺带把当前转盘的 6 个位置 XYZ 刷到下方表格 =====
            RefreshPosGridFromPara();
        }
""")

# 6) 切换转盘：先收回旧转盘的 XYZ 编辑；手动移动中禁止切换
rep(
r"""            if (!_formInited || IsMeasureRunning()) return;
            try
            {
                RefreshGridFromPara();
""",
r"""            //===== 2026-12-28 修改：手动移动中也禁止切换转盘（旧行保留在下面注释里）=====
            //if (!_formInited || IsMeasureRunning()) return;
            if (!_formInited || IsMeasureRunning() || _moveXyzBusy) return;
            try
            {
                //===== 2026-12-28 新增：切换转盘前，先把上一个转盘在 XYZ 表格里未提交的编辑收回它自己的参数 =====
                if (_posGridTableIndex >= 0 && _posGridTableIndex != cmbTurntable.SelectedIndex)
                    CollectPosGridToPara(_posGridTableIndex);
                RefreshGridFromPara();
""")

# 7) MeasureHoleWorker：测量前移动到位置 XYZ + 循环条件 + finally 抬 Z
rep(
r"""            Logger.GetInstance().Info($"[转盘测高] {strTable} 开始穴位自动测量：位置{posNo}，初始穴位{startHole}，测头={strSensor}");

            try
            {
                for (int i = 0; i < MachineHighMeasPara.HoleCount; i++)
                {
""",
r"""            Logger.GetInstance().Info($"[转盘测高] {strTable} 开始穴位自动测量：位置{posNo}，初始穴位{startHole}，测头={strSensor}");

            //===== 2026-12-28 新增：测量前先移动到所选测量位置的 XYZ（X/Y/Z 全 0 = 未示教，跳过移动、按当前轴位置测）=====
            bool bMovedToPos = false;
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
                    string strMoveErr = MoveToMeasureXyz(tableIndex, posNo, posX, posY, posZ, false);
                    if (strMoveErr != "")
                    {
                        if (!OneKeyPutCheckFlag) bStopped = true;
                        else failMsg = "移动到测量位置失败：" + strMoveErr;
                    }
                    else
                    {
                        bMovedToPos = true;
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
                //===== 2026-12-28 修改：移动到位置失败/被停止时不再进测穴循环（旧行保留在下面注释里）=====
                //for (int i = 0; i < MachineHighMeasPara.HoleCount; i++)
                for (int i = 0; i < MachineHighMeasPara.HoleCount && failMsg == "" && !bStopped; i++)
                {
""")

rep(
r"""            finally
            {
                //---- 4、写盘（完成 / 停止 / 失败都把已测到的数据保存到 MachineParameter\MeasureHighData.ini）----
""",
r"""            finally
            {
                //===== 2026-12-28 新增：测量结束（完成/停止/失败）把测高工位 Z 轴抬回等待位，并复位测高安全屏蔽 =====
                if (bMovedToPos)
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
""")

# 8) SetMeasureUiEnabled：同步禁用 XYZ 表格与三个按钮
rep(
r"""            if (btn_SavePara != null) btn_SavePara.Enabled = bEnabled;
        }
""",
r"""            if (btn_SavePara != null) btn_SavePara.Enabled = bEnabled;
            //===== 2026-12-28 新增：测量/移动中同步禁用 XYZ 表格和三个按钮 =====
            if (dgvPosXyz != null) dgvPosXyz.ReadOnly = !bEnabled;
            if (btnMoveToPos != null) btnMoveToPos.Enabled = bEnabled;
            if (btnTakeCurPos != null) btnTakeCurPos.Enabled = bEnabled;
            if (btnSavePosPara != null) btnSavePosPara.Enabled = bEnabled;
        }
""")

# 9) timer1_Tick：刷新当前位置 X/Y/Z
rep(
r"""                lblAxisPos.Text = $"转盘角度：左转盘 {strLeft}°    右转盘 {strRight}°";
            }
""",
r"""                lblAxisPos.Text = $"转盘角度：左转盘 {strLeft}°    右转盘 {strRight}°";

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
""")

# 10) FormClosing：关窗取消手动移动 + 复位安全屏蔽
rep(
r"""            try
            {
                if (!IsMeasureRunning()) return;
                OneKeyPutCheckFlag = false;
                YKAxis axis = GetTurntableAxis(_runTableIndex);
                if (axis != null && !axis.m_bStop) axis.StopMove();
                if (Thread_PutAndCheck != null && Thread_PutAndCheck.IsAlive)
                    Thread_PutAndCheck.Join(2000);   // 最多等 2s 让线程收尾写盘
            }
""",
r"""            try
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
""")

# 11) 新增 XYZ 方法区域（插在类末尾的 #endregion 之后）
new_region = r"""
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
            if (!WaitAxisAtTarget(axisX, x, XyzMoveTimeoutMs, isCancelled, out err)) return err;
            if (!WaitAxisAtTarget(axisY, y, XyzMoveTimeoutMs, isCancelled, out err)) return err;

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
"""

rep(
r"""            catch (Exception ex)
            {
                Logger.GetInstance().Error($"[转盘测高] 关闭窗口停止测量线程异常：{ex.Message}");
            }
        }

        #endregion
    }
}
""",
r"""            catch (Exception ex)
            {
                Logger.GetInstance().Error($"[转盘测高] 关闭窗口停止测量线程异常：{ex.Message}");
            }
        }

        #endregion
""" + new_region + r"""    }
}
""")

out = s.replace("\n", "\r\n")
with io.open(path, "w", encoding="utf-8-sig", newline="") as f:
    f.write(out)
print("Form_TestMeasureHigh.cs patched, lines:", out.count("\n"))
