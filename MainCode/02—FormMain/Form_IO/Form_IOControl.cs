using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using MyControl;
using csLTDMC;
using MotionCardDll.YK;
using System.IO;

namespace AttachMachine
{
    public partial class Form_IOControl : DevComponents.DotNetBar.Metro.MetroForm
    {
        public Dictionary<uint, LabelX> InputLabelXDic = new Dictionary<uint, LabelX>();
        public Dictionary<uint, CheckBoxX> OutputCheckDic = new Dictionary<uint, CheckBoxX>();


        public Form_IOControl()
        {
            InitializeComponent();
            InitialGrid();
            MainData.UserLogSetForm += UseLevelSetForm;

        }

        public void UseLevelSetForm(int UserLevel)
        {
           // MainData.UserLogSetForm += UseLevelSetForm;
            if (UserLevel <= (int)User.UserLevelEnum.Operator)
            {
                tabItem2.Visible = false;
            }
            else
            {
                tabItem2.Visible = true;
            }
        }

        private void Form_IOControl_Load(object sender, EventArgs e)
        {

            InitialInput();
            InitialOutput();
            Panel_Output_t.BackColor = Color.LightSteelBlue;
            panel_input_t.BackColor = Color.LightSteelBlue;
            timer1.Interval = 100;
            timer1.Start();
           
        }
        private void Form_IOControl_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Stop();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (this.Visible == true)
            {
                if (MainData.MotionCard0.m_bInitOK)
                {
                    ShowDigitalInput();
                    ShowDigitalOutput();
                }
               
            }
        }
        private void tabControl1_TabMoved(object sender, TabStripTabMovedEventArgs e)
        {
            e.Cancel = true;
        }
        public void InitialInput()
        {
            InputLabelXDic.Clear();

            IOControPara LabelPare = new IOControPara();
            LabelPare.Col = 8;
            LabelPare.ControlWidth  = 200;
            LabelPare.ControlHeight = 23;
            LabelPare.DisUPDowRowDis = 100;
            LabelPare.ColCap = 5;
            LabelPare.RowGap = 5;
            LabelPare.startX = 5; //初始位置
            LabelPare.startY =20;
            LabelPare.PanelWidth = this.panel_input_t.Width;

            for (int PortNo = 0; PortNo <= Logic.Card0DiBit.Length - 1; PortNo++)
            {
                for (int IoBit = 0; IoBit <= 7; IoBit++)
                {
                    uint keyindex = (uint)(PortNo * 10 + IoBit);
                    if (YKInput.InputDic.ContainsKey(keyindex))
                    {
                        int X = 0;
                        int Y = 0;
                        DevComponents.DotNetBar.LabelX labelX = new LabelX();
                        labelX.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
                        //labelX.Font = new System.Drawing.Font("微软雅黑", 10F);
                        labelX.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold);
                        labelX.ForeColor = System.Drawing.Color.Black;

                        LabelPare.indexCol = (int)YKInput.InputDic[keyindex].m_byteIndex;
                        LabelPare.indexRow = (int)YKInput.InputDic[keyindex].m_bitOffset;
                        LabelPare.PortNo = PortNo;
                        LabelPare.GetLocatePos(ref X, ref Y);

                        labelX.Size = new System.Drawing.Size(LabelPare.ControlWidth, LabelPare.ControlHeight);
                        labelX.Location = new System.Drawing.Point(X, Y);
                        labelX.Symbol = "";
                        labelX.Visible = true;
                        labelX.SymbolSize = 14;
                        labelX.Text = YKInput.InputDic[keyindex].name;

                        this.panel_input_t.Controls.Add(labelX);
                        InputLabelXDic.Add(keyindex, labelX);
                    }

                }
            }
            this.panel_input_t.ForeColor = System.Drawing.Color.Black;
            this.panel_input_t.Location = new System.Drawing.Point(4, 4);
        }
        public void InitialOutput()
        {

            OutputCheckDic.Clear();
            IOControPara CheckPare = new IOControPara();
            CheckPare.Col = 8;
            CheckPare.ControlWidth = 205;
            CheckPare.ControlHeight = 22;
            CheckPare.DisUPDowRowDis = 100;
            CheckPare.ColCap = 5;
            CheckPare.RowGap =10;
            CheckPare.startX = 10; //初始位置
            CheckPare.startY = 20;
            CheckPare.PanelWidth = this.Panel_Output_t.Width;

            for (int PortNo = 0; PortNo <= Logic.Card0DoBit.Length - 1; PortNo++)
            {
                for (int IoBit = 0; IoBit <= 7; IoBit++)
                {
                    uint keyindex = (uint)(PortNo * 10 + IoBit);
                    if (YKOutput.OutputDic.ContainsKey(keyindex))
                    {
                        int X = 0;
                        int Y = 0;
                        CheckBoxX check = new CheckBoxX();
                        check.BackColor = System.Drawing.Color.White;
                        check.BackgroundStyle.CornerType = DevComponents.DotNetBar.eCornerType.Square;
                       // check.Font = new System.Drawing.Font("微软雅黑", 10F);
                        check.Font = new System.Drawing.Font("微软雅黑", 9.5F, System.Drawing.FontStyle.Bold);
                        check.ForeColor = System.Drawing.Color.Black;
                        check.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
                        check.Name = $"{keyindex}";
                        check.Style = DevComponents.DotNetBar.eDotNetBarStyle.StyleManagerControlled;
                        check.Click += new System.EventHandler(this.cbx_Output_Click2);

                        CheckPare.indexCol = (int)YKOutput.OutputDic[keyindex].m_byteIndex;
                        CheckPare.indexRow = (int)YKOutput.OutputDic[keyindex].m_bitOffset;
                        CheckPare.PortNo = PortNo;
                        CheckPare.GetLocatePos(ref X, ref Y);

                        check.Size = new System.Drawing.Size(CheckPare.ControlWidth, CheckPare.ControlHeight);
                        check.Location = new System.Drawing.Point(X, Y);
                        check.Visible = true;
                        check.Text = YKOutput.OutputDic[keyindex].name;

                        this.Panel_Output_t.Controls.Add(check);
                        OutputCheckDic.Add(keyindex, check);
                    }

                }
            }
            this.Panel_Output_t.ForeColor = System.Drawing.Color.Black;
            this.Panel_Output_t.Location = new System.Drawing.Point(4, 4);
        }

        private void ShowDigitalInput()
        {

            for (int PortNo = 0; PortNo <= Logic.Card0DiBit.Length - 1; PortNo++)
            {
                for (int IoBit = 0; IoBit <= 7; IoBit++)
                {
                    uint keyindex = (uint)(PortNo * 10 + IoBit);
                    if (YKInput.InputDic.ContainsKey(keyindex))
                    {
                        InputLabelXDic[keyindex].SymbolColor = YKInput.InputDic[keyindex].Value ? Color.LightGreen : Color.Transparent;
                    }

                }
            }

        }

        private void ShowDigitalOutput()
        {

            //2个输出模块
            for (int PortNo = 0; PortNo <= Logic.Card0DoBit.Length - 1; PortNo++)
            {
                for (int IoBit = 0; IoBit <= 7; IoBit++)
                {
                    uint keyindex = (uint)(PortNo * 10 + IoBit);
                    if (YKOutput.OutputDic.ContainsKey(keyindex))
                    {
                        OutputCheckDic[keyindex].BackColor = Logic.Card0DoBit[PortNo, IoBit] == Constant.IoOn ? Color.LightGreen : Color.Transparent;
                        OutputCheckDic[keyindex].Checked = Logic.Card0DoBit[PortNo, IoBit] == Constant.IoOn ? true : false;
                    }
                }
            }



        }



        private void cbx_Output_Click2(object sender, EventArgs e)
        {
            int nPort = -1;
            int nIObit = -1;
            uint keyIndex = 0;
            try
            {
                if (User.UserLevel <= 0)
                {
                    MessageBox.Show("操作权限不够");
                    return;
                }
                if (!MainData.MotionCard0.m_bInitOK)
                {
                    MessageBox.Show("控制卡未初始化成功");
                    return;
                }
                if (sender is CheckBoxX cbx_outPut)
                {
                    string name = cbx_outPut.Name;
                    keyIndex = Convert.ToUInt32(name);
                }
                if (!YKOutput.OutputDic.ContainsKey(keyIndex))
                {
                    MessageBox.Show("未找到key值");
                    return;
                }

                nPort =  (int)YKOutput.OutputDic[keyIndex].m_byteIndex;
                nIObit = (int)YKOutput.OutputDic[keyIndex].m_bitOffset;

                //目标状态：以硬件回读值为基准取反
                bool bTurnOn = Logic.Card0DoBit[nPort, nIObit] == Constant.IoOff;

                //同步缓存，主线程的整字节写不会把它改回去
                Logic.OutputBit[nPort, nIObit] = bTurnOn ? Constant.IoOn : Constant.IoOff;

                //只有被 WriteAllOutput 掩码屏蔽的位才按位直写硬件：
                //这些位整字节写不碰，不直写就永远点不动；其余位仍走整字节写，避免同字节内其它位被单点改写
                if (IsDoBitShielded(nPort, nIObit))
                {
                    if (bTurnOn)
                    {
                        YKOutput.OutputDic[keyIndex].WriteOutputOn();
                    }
                    else
                    {
                        YKOutput.OutputDic[keyIndex].WriteOutputOff();
                    }
                    //回读位同步，连点两次不会因为等定时器刷新而判反
                    Logic.Card0DoBit[nPort, nIObit] = bTurnOn ? (int)Constant.IoOn : (int)Constant.IoOff;
                }

            }
            catch (Exception ex)
            {


            }


        }





        /// <summary>
        /// 该输出位是否被 MainData.WriteAllOutput 的整字节写掩码屏蔽（掩码位=1 才参与整字节写）。
        /// 被屏蔽的位整字节写碰不到，只能按位直写，否则 IO 页面点了也不会动作。
        /// 注意：MainData.WriteAllOutput 里的掩码改了，这里要同步改。
        /// </summary>
        private static bool IsDoBitShielded(int port, int bit)
        {
            switch (port)
            {
                case 13:
                    //31 = 00011111：bit5/6/7（左下层涂脂开始、左上层涂脂开始、右点胶开始）不参与整字节写
                    return bit >= 5;
                default:
                    return false;
            }
        }

        public void InitialGrid()
        {
            try
            {
                dgvInputPara.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
                dgvInputPara.Columns[1].SortMode = DataGridViewColumnSortMode.NotSortable;
                dgvInputPara.Columns[2].SortMode = DataGridViewColumnSortMode.NotSortable;
                dgvInputPara.Columns[3].SortMode = DataGridViewColumnSortMode.NotSortable;
                int i = 0;
                for (int PortNo = 0; PortNo <= Logic.Card0DiBit.Length - 1; PortNo++)
                {
                    for (int IoBit = 0; IoBit <= 7; IoBit++)
                    {
                        uint keyindex = (uint)(PortNo * 10 + IoBit);
                        if (YKInput.InputDic.ContainsKey(keyindex)&& YKInput.InputDic[keyindex].name!="")
                        {
                            dgvInputPara.Rows.Add(1);
                            dgvInputPara.Rows[i].Cells[0].Value = i+1;
                            dgvInputPara.Rows[i].Cells[1].Value = YKInput.InputDic[keyindex].name;
                            dgvInputPara.Rows[i].Cells[2].Value = YKInput.InputDic[keyindex].SignalShield;
                            dgvInputPara.Rows[i].Cells[3].Value = YKInput.InputDic[keyindex].SignalOverTime;
                            i++;
                        }

                    }
                }
            }
            catch (Exception err)
            {

            }
        }
        public void GetParaFromUI()
        {
            bool FindOK = false;
            for (int i = 0; i < dgvInputPara.Rows.Count; i++)
            {
                FindOK = false;
                for (int PortNo = 0; PortNo <= Logic.Card0DiBit.Length - 1; PortNo++)
                {   
                    for (int IoBit = 0; IoBit <= 7; IoBit++)
                    {
                        uint keyindex = (uint)(PortNo * 10 + IoBit);
                        if (YKInput.InputDic.ContainsKey(keyindex))
                        {
                            if (YKInput.InputDic[keyindex].name == dgvInputPara.Rows[i].Cells[1].Value.ToString())
                            {
                                YKInput.InputDic[keyindex].SignalShield= Convert.ToBoolean(dgvInputPara.Rows[i].Cells[2].Value) ;
                                YKInput.InputDic[keyindex].SignalOverTime = Convert.ToUInt16(dgvInputPara.Rows[i].Cells[3].Value) ;
                                FindOK = true;
                                break;
                            }
                        }
                        
                    }
                    if (FindOK) break;
                }

            }



        }

        private void btn_SaveInputPara_Click(object sender, EventArgs e)
        {
            try
            {
                if (CPath.ProductName == "")
                {
                    Form_Main.Instance().ShowMessage("产品为空，无法保存");
                    return;
                }
                GetParaFromUI();
                //2---输入IOInput参数文件路径
                if (!File.Exists(Machine.InputParaFilePath))
                {
                    File.Create(Machine.InputParaFilePath).Dispose();
                }
                YKInput.WritePara(Machine.InputParaFilePath);
                C_MessageBoxTimeOut.Show("参数保存成功", "提示", 700);
            }
            catch
            {
                Form_Main.Instance().ShowMessage("轴参数保存失败catch!");
            }

        }
    }
}
