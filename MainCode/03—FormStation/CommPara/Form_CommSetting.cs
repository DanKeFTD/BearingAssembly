using System;
using System.Drawing;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using AttachMachine.HardWare;

namespace AttachMachine
{
    /// <summary>
    /// 通讯设置页 —— 配置测高传感器（基恩士 IL-030 探头 + DL-EN1 以太网模块），并带手动测试。
    ///
    /// 设备拓扑：一台 DL-EN1 通过 D-bus 串联三个测头，共用一个 IP:端口（SOP 示例 192.168.0.15:64000），
    ///          三个工位各自绑定一个传感器放大器 ID：ID01=A3、ID02=A6、ID03=B6
    ///          （ID 规则见 SOP 参考资料 5，现场用 M0 指令确认实际 ID 后再填）。
    ///          上位机是 TCP 客户端，指令以 \r\n 结尾、一问一答（非 Modbus）。
    ///
    /// 参数保存：写到 MachineParameter\MeasureHigh.ini（机器固定参数，换产品不变）。
    ///          点【保存参数】只落盘，点【连接】才把界面上的值应用到运行对象并重新建链。
    ///
    /// 注意：读指令是阻塞的（接收超时 1s），所以所有读操作都放在后台线程，避免界面卡住。
    /// </summary>
    public partial class Form_CommSetting : DevComponents.DotNetBar.Metro.MetroForm
    {
        private const string ColStation = "col_Station";
        private const string ColChannel = "col_Channel";
        private const string ColIp = "col_Ip";
        private const string ColPort = "col_Port";
        private const string ColValue = "col_Value";
        private const string ColState = "col_State";

        public Form_CommSetting()
        {
            InitializeComponent();
            InitGrid();
            InitStationCombo();
        }

        #region ================= 初始化 =================

        /// <summary>建表：三个工位各一行，行序与 MainData.MeasureHighArry 一一对应</summary>
        private void InitGrid()
        {
            dgv_MeasureHigh.Rows.Clear();
            for (int i = 0; i < MainData.MeasureHighArry.Length; i++)
            {
                int nRow = dgv_MeasureHigh.Rows.Add();
                DataGridViewRow row = dgv_MeasureHigh.Rows[nRow];
                row.Cells[ColStation].Value = MainData.MeasureHighNames[i];
                row.Cells[ColChannel].Value = MainData.MeasureHighArry[i].m_SensorId;
                row.Cells[ColIp].Value = MainData.MeasureHighArry[i].m_IpAddress;
                row.Cells[ColPort].Value = MainData.MeasureHighArry[i].m_Port;
                row.Cells[ColValue].Value = "-";
                row.Cells[ColState].Value = "未连接";
                row.Cells[ColState].Style.ForeColor = Color.Gray;
            }
        }

        /// <summary>手动测试区的工位下拉</summary>
        private void InitStationCombo()
        {
            cmb_Station.Items.Clear();
            cmb_Station.Items.AddRange(MainData.MeasureHighNames);
            if (cmb_Station.Items.Count > 0)
            {
                cmb_Station.SelectedIndex = 0;
            }
        }

        private void Form_CommSetting_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.LightSteelBlue;
            ShowParaToUI();
        }

        #endregion

        #region ================= 界面 <-> 参数 =================

        /// <summary>把运行对象上的通讯参数刷到界面（加载页、重新加载、外部改参数后调用）</summary>
        public void ShowParaToUI()
        {
            try
            {
                dgv_MeasureHigh.EndEdit();
                for (int i = 0; i < MainData.MeasureHighArry.Length && i < dgv_MeasureHigh.Rows.Count; i++)
                {
                    KeyenceIL030 dev = MainData.MeasureHighArry[i];
                    DataGridViewRow row = dgv_MeasureHigh.Rows[i];
                    row.Cells[ColChannel].Value = dev.m_SensorId;
                    row.Cells[ColIp].Value = dev.m_IpAddress;
                    row.Cells[ColPort].Value = dev.m_Port;
                    RefreshRowState(i);
                }
            }
            catch (Exception ex)
            {
                SetStatus("刷新通讯参数失败：" + ex.Message, true);
            }
        }

        /// <summary>
        /// 把界面上的 IP / 端口 / 传感器ID 校验后写回运行对象。校验不通过返回 false 并给出原因。
        /// </summary>
        private bool ApplyUIToPara(out string strErr)
        {
            strErr = "";
            dgv_MeasureHigh.EndEdit();          //正在编辑的单元格先提交，否则最后输入的那格读不到

            for (int i = 0; i < MainData.MeasureHighArry.Length && i < dgv_MeasureHigh.Rows.Count; i++)
            {
                DataGridViewRow row = dgv_MeasureHigh.Rows[i];
                string strName = MainData.MeasureHighNames[i];

                string strIp = Convert.ToString(row.Cells[ColIp].Value).Trim();
                if (string.IsNullOrEmpty(strIp))
                {
                    strErr = $"{strName}：IP地址不能为空";
                    return false;
                }
                IPAddress ip;
                if (!IPAddress.TryParse(strIp, out ip))
                {
                    strErr = $"{strName}：IP地址格式不对（{strIp}）";
                    return false;
                }

                int nPort;
                if (!int.TryParse(Convert.ToString(row.Cells[ColPort].Value).Trim(), out nPort)
                    || nPort <= 0 || nPort > 65535)
                {
                    strErr = $"{strName}：端口必须是 1~65535 的整数";
                    return false;
                }

                int nId;
                if (!int.TryParse(Convert.ToString(row.Cells[ColChannel].Value).Trim(), out nId)
                    || nId < KeyenceIL030.SensorIdMin || nId > MainData.MeasureHighIdMax)
                {
                    strErr = $"{strName}：传感器ID必须是 {KeyenceIL030.SensorIdMin}~{MainData.MeasureHighIdMax} 的整数（见 SOP 参考资料5）";
                    return false;
                }

                //三个工位 ID 重复时，两个工位会读同一个测头（同值），基本可以肯定是填错了
                for (int j = 0; j < i; j++)
                {
                    int nOther;
                    if (int.TryParse(Convert.ToString(dgv_MeasureHigh.Rows[j].Cells[ColChannel].Value).Trim(), out nOther)
                        && nOther == nId)
                    {
                        strErr = $"{strName} 与 {MainData.MeasureHighNames[j]} 的传感器ID重复（都是 ID{nId:00}），请改成不同ID";
                        return false;
                    }
                }

                KeyenceIL030 dev = MainData.MeasureHighArry[i];
                dev.m_IpAddress = strIp;
                dev.m_Port = nPort;
                dev.m_SensorId = nId;
            }
            return true;
        }

        /// <summary>刷新某一行的连接状态显示</summary>
        private void RefreshRowState(int index)
        {
            if (index < 0 || index >= MainData.MeasureHighArry.Length || index >= dgv_MeasureHigh.Rows.Count)
            {
                return;
            }
            KeyenceIL030 dev = MainData.MeasureHighArry[index];
            DataGridViewCell cell = dgv_MeasureHigh.Rows[index].Cells[ColState];

            if (dev.m_Connected)
            {
                cell.Value = "已连接";
                cell.Style.ForeColor = Color.Green;
            }
            else
            {
                cell.Value = string.IsNullOrEmpty(dev.m_LastError) ? "未连接" : "未连接：" + dev.m_LastError;
                cell.Style.ForeColor = Color.Red;
            }
        }

        private void RefreshAllRowState()
        {
            for (int i = 0; i < MainData.MeasureHighArry.Length; i++)
            {
                RefreshRowState(i);
            }
        }

        /// <summary>状态栏文本（红色 = 出错）</summary>
        private void SetStatus(string strText, bool bError = false)
        {
            lbl_Status.Text = strText;
            lbl_Status.ForeColor = bError ? Color.Red : Color.Black;
        }

        /// <summary>操作期间禁按钮，避免连点导致重复建链</summary>
        private void SetBusy(bool bBusy)
        {
            btn_Connect.Enabled = !bBusy;
            btn_Disconnect.Enabled = !bBusy;
            btn_ReadAll.Enabled = !bBusy;
            btn_ZeroSel.Enabled = !bBusy;
            btn_ZeroAll.Enabled = !bBusy;
            btn_Save.Enabled = !bBusy;
            btn_Reload.Enabled = !bBusy;
            btn_Send.Enabled = !bBusy;
            btn_ReadSel.Enabled = !bBusy;
            btn_ZeroSel2.Enabled = !bBusy;
            Cursor = bBusy ? Cursors.WaitCursor : Cursors.Default;
        }

        /// <summary>追加一行应答到调试框（带时间戳，只留最近 200 行）</summary>
        private void AppendResponse(string strText)
        {
            if (txt_Response.Lines.Length > 200)
            {
                txt_Response.Clear();
            }
            txt_Response.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] {strText}{Environment.NewLine}");
        }

        /// <summary>当前选中的工位下标（没选中返回 -1）</summary>
        private int GetSelectedIndex()
        {
            if (dgv_MeasureHigh.CurrentRow == null)
            {
                return -1;
            }
            return dgv_MeasureHigh.CurrentRow.Index;
        }

        /// <summary>手动测试区选中的工位下标</summary>
        private int GetComboIndex()
        {
            return cmb_Station.SelectedIndex;
        }

        private bool IsIndexValid(int index)
        {
            return index >= 0 && index < MainData.MeasureHighArry.Length;
        }

        #endregion

        #region ================= 连接 / 断开 =================

        private async void btn_Connect_Click(object sender, EventArgs e)
        {
            string strErr;
            if (!ApplyUIToPara(out strErr))
            {
                SetStatus(strErr, true);
                return;
            }

            SetBusy(true);
            try
            {
                SetStatus("正在连接...");
                //IP/端口可能已经改了，先全部断开，再按新参数重建
                await Task.Run(() => MainData.DisposeHighMeasure());

                for (int i = 0; i < MainData.MeasureHighArry.Length; i++)
                {
                    int nIndex = i;
                    string strName = MainData.MeasureHighNames[nIndex];
                    bool bOk = await Task.Run(() => MainData.MeasureHighArry[nIndex].Connect());

                    RefreshRowState(nIndex);
                    if (bOk)
                    {
                        //放大器显示的小数位可能被现场改过，重连后重新用 FR 查询
                        MainData.MeasureHighArry[nIndex].RefreshDecimalPlaces();
                        AppendResponse($"{strName} 连接成功  {MainData.MeasureHighArry[nIndex].m_IpAddress}:{MainData.MeasureHighArry[nIndex].m_Port}  ID{MainData.MeasureHighArry[nIndex].m_SensorId:00}");
                    }
                    else
                    {
                        AppendResponse($"{strName} 连接失败：{MainData.MeasureHighArry[nIndex].m_LastError}");
                    }
                }

                bool bAllOk = true;
                for (int i = 0; i < MainData.MeasureHighArry.Length; i++)
                {
                    if (!MainData.MeasureHighArry[i].m_Connected)
                    {
                        bAllOk = false;
                    }
                }
                SetStatus(bAllOk ? "三个工位全部连接成功" : "有工位连接失败，请看下方应答和工作状态列", !bAllOk);
            }
            catch (Exception ex)
            {
                SetStatus("连接异常：" + ex.Message, true);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void btn_Disconnect_Click(object sender, EventArgs e)
        {
            SetBusy(true);
            try
            {
                await Task.Run(() => MainData.DisposeHighMeasure());
                RefreshAllRowState();
                SetStatus("已断开（三个工位共享一条连接，全部关闭后才真正断开）");
                AppendResponse("已断开");
            }
            catch (Exception ex)
            {
                SetStatus("断开异常：" + ex.Message, true);
            }
            finally
            {
                SetBusy(false);
            }
        }

        #endregion

        #region ================= 读取 / 清零 =================

        private async void btn_ReadAll_Click(object sender, EventArgs e)
        {
            SetBusy(true);
            try
            {
                SetStatus("正在读取全部测头(M0)...");
                double[] values = null;
                bool bOk = await Task.Run(() =>
                {
                    double[] tmp;
                    bool ok = MainData.ReadAllHigh(out tmp);
                    values = tmp;
                    return ok;
                });

                RefreshAllRowState();
                if (bOk && values != null)
                {
                    //M0 的值是按 ID 顺序返回的：第 i 个值 = ID(i+1)。按 ID 对到工位行，改过 ID 也不会显示错行
                    for (int i = 0; i < dgv_MeasureHigh.Rows.Count; i++)
                    {
                        dgv_MeasureHigh.Rows[i].Cells[ColValue].Value = "-";
                    }
                    for (int i = 0; i < values.Length; i++)
                    {
                        int nId = i + 1;
                        for (int r = 0; r < MainData.MeasureHighArry.Length && r < dgv_MeasureHigh.Rows.Count; r++)
                        {
                            if (MainData.MeasureHighArry[r].m_SensorId == nId)
                            {
                                dgv_MeasureHigh.Rows[r].Cells[ColValue].Value = values[i].ToString("0.000");
                                break;
                            }
                        }
                    }

                    string[] strPairs = new string[values.Length];
                    for (int i = 0; i < values.Length; i++)
                    {
                        strPairs[i] = "ID" + (i + 1).ToString("00") + "=" + values[i].ToString("0.000");
                    }
                    SetStatus("读取成功：" + string.Join(" / ", strPairs) + " mm");
                    AppendResponse("M0 → " + MainData.A3HighMeasure.m_LastResponse);
                }
                else
                {
                    SetStatus("读取失败：" + (MainData.A3HighMeasure.m_LastError ?? "未知原因"), true);
                    AppendResponse("M0 读取失败：" + MainData.A3HighMeasure.m_LastError);
                }
            }
            catch (Exception ex)
            {
                SetStatus("读取异常：" + ex.Message, true);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void btn_ZeroSel_Click(object sender, EventArgs e)
        {
            int nIndex = GetSelectedIndex();
            if (!IsIndexValid(nIndex))
            {
                SetStatus("请先在表格里选中一个工位", true);
                return;
            }

            SetBusy(true);
            try
            {
                string strName = MainData.MeasureHighNames[nIndex];
                int nIndexCopy = nIndex;
                SetStatus($"正在清零 {strName} ...");
                bool bOk = await Task.Run(() => MainData.ZeroHigh(nIndexCopy));
                SetStatus(bOk ? $"{strName} 清零成功" : $"{strName} 清零失败：{MainData.MeasureHighArry[nIndexCopy].m_LastError}", !bOk);
                AppendResponse($"{strName} SW,{MainData.MeasureHighArry[nIndexCopy].m_SensorId:00},001 → {MainData.MeasureHighArry[nIndexCopy].m_LastResponse}");
            }
            catch (Exception ex)
            {
                SetStatus("清零异常：" + ex.Message, true);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void btn_ZeroAll_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要把三个工位全部清零吗？\r\n（零点会被重置，之后测到的都是相对新零点的值）",
                    "清零确认", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) != DialogResult.OK)
            {
                return;
            }

            SetBusy(true);
            try
            {
                int nOkCount = 0;
                for (int i = 0; i < MainData.MeasureHighArry.Length; i++)
                {
                    int nIndex = i;
                    bool bOk = await Task.Run(() => MainData.ZeroHigh(nIndex));
                    if (bOk)
                    {
                        nOkCount++;
                    }
                    AppendResponse($"{MainData.MeasureHighNames[nIndex]} SW,{MainData.MeasureHighArry[nIndex].m_SensorId:00},001 → {MainData.MeasureHighArry[nIndex].m_LastResponse}");
                }
                SetStatus($"清零完成：{nOkCount}/{MainData.MeasureHighArry.Length} 个工位成功", nOkCount != MainData.MeasureHighArry.Length);
            }
            catch (Exception ex)
            {
                SetStatus("清零异常：" + ex.Message, true);
            }
            finally
            {
                SetBusy(false);
            }
        }

        #endregion

        #region ================= 参数保存 / 加载 =================

        private void btn_Save_Click(object sender, EventArgs e)
        {
            string strErr;
            if (!ApplyUIToPara(out strErr))
            {
                SetStatus(strErr, true);
                return;
            }

            if (MainData.SaveMeasureHighPara())
            {
                SetStatus("参数已保存：" + Machine.MeasureHighParaPath + "（点【连接】后生效）");
                AppendResponse("参数已保存到 " + Machine.MeasureHighParaPath);
            }
            else
            {
                SetStatus("参数保存失败，详见日志", true);
            }
        }

        private void btn_Reload_Click(object sender, EventArgs e)
        {
            MainData.ReadMeasureHighPara();
            ShowParaToUI();
            SetStatus("已从 " + Machine.MeasureHighParaPath + " 重新加载（点【连接】后生效）");
        }

        #endregion

        #region ================= 手动测试 =================

        private void cmb_Station_SelectedIndexChanged(object sender, EventArgs e)
        {
            //切换工位时把默认指令换成该工位的读数指令，省得手改
            int nIndex = GetComboIndex();
            if (IsIndexValid(nIndex))
            {
                txt_Command.Text = "SR," + MainData.MeasureHighArry[nIndex].m_SensorId.ToString("00") + ",037";
            }
        }

        private async void btn_Send_Click(object sender, EventArgs e)
        {
            int nIndex = GetComboIndex();
            if (!IsIndexValid(nIndex))
            {
                SetStatus("请先选择工位", true);
                return;
            }

            string strCmd = txt_Command.Text.Trim();
            if (string.IsNullOrEmpty(strCmd))
            {
                SetStatus("指令不能为空", true);
                return;
            }

            SetBusy(true);
            try
            {
                SetStatus($"正在发送 {strCmd} ...");
                string strResponse = await Task.Run(() =>
                {
                    KeyenceIL030 dev = MainData.MeasureHighArry[nIndex];
                    if (!dev.m_Connected && !dev.Connect())
                    {
                        return null;
                    }
                    return dev.SendCommand(strCmd);      //内部自动补 \r\n
                });

                AppendResponse($"{MainData.MeasureHighNames[nIndex]} {strCmd} → {(strResponse ?? "<无应答>")}");
                RefreshRowState(nIndex);
                SetStatus(strResponse == null
                    ? $"发送失败：{MainData.MeasureHighArry[nIndex].m_LastError}"
                    : $"{MainData.MeasureHighNames[nIndex]} 应答：{strResponse}", strResponse == null);
            }
            catch (Exception ex)
            {
                SetStatus("发送异常：" + ex.Message, true);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void btn_ReadSel_Click(object sender, EventArgs e)
        {
            int nIndex = GetComboIndex();
            if (!IsIndexValid(nIndex))
            {
                SetStatus("请先选择工位", true);
                return;
            }

            SetBusy(true);
            try
            {
                double dValue = 0;
                bool bOk = await Task.Run(() =>
                {
                    double tmp;
                    bool ok = MainData.ReadHigh(nIndex, out tmp);
                    dValue = tmp;
                    return ok;
                });

                RefreshRowState(nIndex);
                if (bOk)
                {
                    dgv_MeasureHigh.Rows[nIndex].Cells[ColValue].Value = dValue.ToString("0.000");
                    AppendResponse($"{MainData.MeasureHighNames[nIndex]} SR,{MainData.MeasureHighArry[nIndex].m_SensorId:00},037 → {MainData.MeasureHighArry[nIndex].m_LastResponse}");
                    SetStatus($"{MainData.MeasureHighNames[nIndex]} 当前值：{dValue:0.000} mm");
                }
                else
                {
                    SetStatus($"读取失败：{MainData.MeasureHighArry[nIndex].m_LastError}", true);
                    AppendResponse($"{MainData.MeasureHighNames[nIndex]} 读取失败：{MainData.MeasureHighArry[nIndex].m_LastError}");
                }
            }
            catch (Exception ex)
            {
                SetStatus("读取异常：" + ex.Message, true);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void btn_ZeroSel2_Click(object sender, EventArgs e)
        {
            int nIndex = GetComboIndex();
            if (!IsIndexValid(nIndex))
            {
                SetStatus("请先选择工位", true);
                return;
            }

            SetBusy(true);
            try
            {
                bool bOk = await Task.Run(() => MainData.ZeroHigh(nIndex));
                AppendResponse($"{MainData.MeasureHighNames[nIndex]} SW,{MainData.MeasureHighArry[nIndex].m_SensorId:00},001 → {MainData.MeasureHighArry[nIndex].m_LastResponse}");
                SetStatus(bOk
                    ? $"{MainData.MeasureHighNames[nIndex]} 清零成功"
                    : $"{MainData.MeasureHighNames[nIndex]} 清零失败：{MainData.MeasureHighArry[nIndex].m_LastError}", !bOk);
            }
            catch (Exception ex)
            {
                SetStatus("清零异常：" + ex.Message, true);
            }
            finally
            {
                SetBusy(false);
            }
        }

        #endregion
    }
}
