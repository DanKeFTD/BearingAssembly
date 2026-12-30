using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using AttachMachine.HardWare;
using MotionCardDll.YK;
using MotionCardDll;
using csLTDMC;

namespace AttachMachine
{
    public partial class Form_AxisControlDefine : DevComponents.DotNetBar.Metro.MetroForm
    {
        public double Relate_Distance;
        public double ABS_Position;
        public double MotorHandleSpeed = 5;
        public double MotorHandlePos = 0;

        public YKAxis m_Axis = null;
        /// <summary>外部传入的轴数组（下拉框显示与取值均以此为准，避免与全局 AxisDic 顺序不一致导致操作错误的轴）</summary>
        private readonly YKAxis[] _axisArray;
        bool bHomingFlag = false;
        TimeDelay AxisHomeDelay = new TimeDelay();


        public delegate void BtnDelegate(bool OnOff);


        public Form_AxisControlDefine(YKAxis[] AxisArry)
        {
            InitializeComponent();
            // 保存传入轴数组：下拉框显示与后续取值必须基于同一数组
            _axisArray = AxisArry;
            //构造复选框对象
            SelectMotorCob.Items.Clear();
            for (int i = 0; i < AxisArry.Length; i++)
            {
                SelectMotorCob.Items.Add($"{AxisArry[i].m_strName}-[{AxisArry[i].m_AxisID}]");
            }
          
        }

        private void Form_AxisControl_Load(object sender, EventArgs e)
        {
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            panel1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;

            label_title.BackColor = Color.DarkOrange;
        }

        #region ======================电机操作 ===========================

        //=================电机 选择==============


        //相对移动按钮 显示状态
        public void HandleMoveEnableBtn(bool bLeft, bool bRight, bool bFront, bool bBlack, bool bAnticlock, bool bClock)
        {
            //X轴
            btn_MoveLeftDirect.Enabled = bLeft;
            btn_MoveRightDirect.Enabled = bRight;
            //Y轴，Z轴
            btn_MoveFrontOrUpDirect.Enabled = bFront;
            btn_MoveBackOrDownDirect.Enabled = bBlack;
            //旋转轴
            MoveAnticlockwiseDirect.Enabled = bAnticlock;
            MoveClockwiseDirect.Enabled = bClock;
        }

        //================== 相对运动==============
    
        #region 相对移动距离1
        public void update_relate_pos_show()
        {
            dInRelateDis.Value = this.Relate_Distance;
        }
        private void CB001_Click(object sender, EventArgs e)
        {
            if (CB001.Checked == true)
            {
                this.Relate_Distance = 0.01;
            }
            update_relate_pos_show();
        }

        private void CB002_Click(object sender, EventArgs e)
        {
            if (CB002.Checked == true)
            {
                this.Relate_Distance = 0.02;
            }
            update_relate_pos_show();
        }

        private void CB005_Click(object sender, EventArgs e)
        {
            if (CB005.Checked == true)
            {
                this.Relate_Distance = 0.05;
            }
            update_relate_pos_show();
        }

        private void CB01_Click(object sender, EventArgs e)
        {
            if (CB01.Checked == true)
            {
                this.Relate_Distance = 0.1;
            }
            update_relate_pos_show();
        }

        private void CB02_Click(object sender, EventArgs e)
        {
            if (CB02.Checked == true)
            {
                this.Relate_Distance = 0.2;
            }
            update_relate_pos_show();
        }

        private void CB05_Click(object sender, EventArgs e)
        {
            if (CB05.Checked == true)
            {
                this.Relate_Distance = 0.5;
            }
            update_relate_pos_show();
        }

        private void CB1_Click(object sender, EventArgs e)
        {
            if (CB1.Checked == true)
            {
                this.Relate_Distance = 1;
            }
            update_relate_pos_show();
        }

        private void CB2_Click(object sender, EventArgs e)
        {
            if (CB2.Checked == true)
            {
                this.Relate_Distance = 2;
            }
            update_relate_pos_show();
        }

        private void CB5_Click(object sender, EventArgs e)
        {
            if (CB5.Checked == true)
            {
                this.Relate_Distance = 5;
            }
            update_relate_pos_show();
        }

        private void CB10_Click(object sender, EventArgs e)
        {
            if (CB10.Checked == true)
            {
                this.Relate_Distance = 10;
            }
            update_relate_pos_show();
        }

        private void CB20_Click(object sender, EventArgs e)
        {
            if (CB20.Checked == true)
            {
                this.Relate_Distance = 20;
            }
            update_relate_pos_show();
        }

        private void CB50_Click(object sender, EventArgs e)
        {
            if (CB50.Checked == true)
            {
                this.Relate_Distance = 50;
            }
            update_relate_pos_show();
        }
        #endregion

        #region 相对移动距离2
        private void CB001_CheckedChanged(object sender, EventArgs e)
        {
            if (CB001.Checked == true)
            {
                this.Relate_Distance = 0.01;
            }
            update_relate_pos_show();
        }
        private void CB002_CheckedChanged(object sender, EventArgs e)
        {
            if (CB002.Checked == true)
            {
                this.Relate_Distance = 0.02;
            }
            update_relate_pos_show();
        }
        private void CB005_CheckedChanged(object sender, EventArgs e)
        {
            if (CB005.Checked == true)
            {
                this.Relate_Distance = 0.05;
            }
            update_relate_pos_show();
        }
        private void CB01_CheckedChanged(object sender, EventArgs e)
        {
            if (CB01.Checked == true)
            {
                this.Relate_Distance = 0.1;
            }
            update_relate_pos_show();
        }
        private void CB02_CheckedChanged(object sender, EventArgs e)
        {
            if (CB02.Checked == true)
            {
                this.Relate_Distance = 0.2;
            }
            update_relate_pos_show();
        }
        private void CB05_CheckedChanged(object sender, EventArgs e)
        {
            if (CB05.Checked == true)
            {
                this.Relate_Distance = 0.5;
            }
            update_relate_pos_show();
        }
        private void CB1_CheckedChanged(object sender, EventArgs e)
        {
            if (CB1.Checked == true)
            {
                this.Relate_Distance = 1;
            }
            update_relate_pos_show();
        }
        private void CB2_CheckedChanged(object sender, EventArgs e)
        {
            if (CB2.Checked == true)
            {
                this.Relate_Distance = 2;
            }
            update_relate_pos_show();
        }
        private void CB5_CheckedChanged(object sender, EventArgs e)
        {
            if (CB5.Checked == true)
            {
                this.Relate_Distance = 5;
            }
            update_relate_pos_show();
        }
        private void CB10_CheckedChanged(object sender, EventArgs e)
        {
            if (CB10.Checked == true)
            {
                this.Relate_Distance = 10;
            }
            update_relate_pos_show();
        }
        private void CB20_CheckedChanged(object sender, EventArgs e)
        {
            if (CB20.Checked == true)
            {
                this.Relate_Distance = 20;
            }
            update_relate_pos_show();
        }
        private void CB50_CheckedChanged(object sender, EventArgs e)
        {
            if (CB50.Checked == true)
            {
                this.Relate_Distance = 50;
            }
            update_relate_pos_show();
        }
        #endregion

        public bool CheckXYJogSafeMove()
        {
            //1、确保组装Z轴提起来之后XY才可以移动
            //if (m_Axis == MainData.AttachX1 || m_Axis == MainData.AttachY1 || m_Axis == MainData.TrayPickX || m_Axis == MainData.TrayPickY)
            //{
            //    if (!CheckZSafe(MainData.AttachZ1, 0))
            //    {
            //        Form_Main.Instance().ShowMessage("组装吸嘴Z轴不在安全位置,不允许Jog移动！");
            //        return false;
            //    }
            //}
            ////2、确保气缸起来保压XY才可以移动
            //if (m_Axis == MainData.PressHoldX2 || m_Axis == MainData.PressHoldY2)
            //{
            //    if (!MainData.Input_保压上下气缸原点.Value)
            //    {
            //        Form_Main.Instance().ShowMessage("报压气缸不在原点(上方)，不容许移动");
            //        return false;
            //    }
            //}
            return true;



        }
        public bool CheckXYSafeMove()
        {
           //1、确保组装Z轴提起来之后XY才可以移动
            //if (m_Axis == MainData.AttachX1 || m_Axis == MainData.AttachY1 || m_Axis == MainData.TrayPickX|| m_Axis == MainData.TrayPickY)
            //{
            //    if (!Logic.CheckZforXYSafeMove())//CheckZSafe(MainData.AttachZ1, 0)
            //    {
            //        if (dInRelateDis.Value > 0.5)
            //        {
            //            Form_Main.Instance().ShowMessage("组装吸嘴Z轴不在安全位置,不允许移动大于0.5mm的距离！");
            //            return false;
            //        }
            //    }
            //}
            //2、确保气缸起来保压XY才可以移动
            //if (m_Axis == MainData.PressHoldX2 || m_Axis == MainData.PressHoldY2)
            //{
            //    if (!MainData.Input_保压上下气缸原点.Value)
            //    {
            //        Form_Main.Instance().ShowMessage("报压气缸不在原点(上方)，不容许移动");
            //        return false;
            //    }
            //}
            return true;
        }

        public bool CheckZSafe(YKAxis AxisZ, double dPos)
        {
            if (AxisZ.m_NowPosMm >= dPos - 0.1)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool CheckCylSafe()
        {
            //if (m_Axis == MainData.PressHoldX2 || m_Axis == MainData.PressHoldY2)
            //{

            //    bool conditon3 = MainData.Input_保压上下气缸原点.Value && !MainData.Input_保压上下气缸动点.Value;
            //    if (!conditon3)
            //    {
            //        Form_Main.Instance().ShowMessage("保压气缸不在原点不容许移动", 0);
            //        return false;
            //    }


            //}
            return true;
        }

        public bool CheckSafeHomeMove()
        {
            //组装Z不在原位不容许回原
            //if (m_Axis == MainData.AttachX1 || m_Axis == MainData.AttachY1 )
            //{
            //    if (!CheckZSafe(MainData.AttachZ1, 0))
            //    {
            //        Form_Main.Instance().ShowMessage("组装吸嘴Z轴不在安全位置,不允许回原！");
            //        return false;
            //    }
            //}
            //入线体气缸气缸没有抬起
            //if (m_Axis == MainData.AttachX1)
            //{
            //    if (!MainData.Input_入料顶升气缸动点.Value)
            //    {
            //        Form_Main.Instance().ShowMessage("入料顶升气缸不在动点(抬起)，不允许回原！");
            //        return false;
            //    }
            //    if (MainData.Input_组立位载盘检测1.Value || MainData.Input_组立位载盘检测2.Value)
            //    {
            //        Form_Main.Instance().ShowMessage($"组立平台上有料{MainData.Input_组立位载盘检测1.Value}、{MainData.Input_组立位载盘检测2.Value}，不允许回原！");
            //        return false;
            //    }

            //}

            return true;
        }

        #region 移动按钮移动轴运动
        private void MoveLeftDirect_Click(object sender, EventArgs e)
        {
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
            {
                this.ShowMessage("设备在自动运行中，不允许移动!");
                return;
            }
            if (m_Axis == null)
            {
                this.ShowMessage("请选择要移动的轴!");
                return;
            }
            if (dInRelateDis.Value == 0)
            {
                this.ShowMessage("请选择相对位移数据!");
                return;
            }
           
            if (m_Axis.SVON == false)
            {
                Form_Main.Instance().ShowMessage("轴未使能！");
                return;
            }
            if (!CheckXYSafeMove())
            {
                return;
            }
            if (!CheckCylSafe())
            {
                return;
            }

            this.Relate_Distance = -Math.Abs(dInRelateDis.Value);
            MotorHandleMove(m_Axis, Relate_Distance);
        }
        private void MoveRightDirect_Click(object sender, EventArgs e)
        {
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
            {
                this.ShowMessage("设备在自动运行中，不允许移动!");
                return;
            }
            if (m_Axis == null)
            {
                this.ShowMessage("请选择要移动的轴!");
                return;
            }
            if (dInRelateDis.Value == 0)
            {
                this.ShowMessage("请选择相对位移数据!");
                return;
            }
            
            if (!m_Axis.SVON)
            {
                Form_Main.Instance().ShowMessage("轴未使能！");
                return;
            }
            if (!CheckXYSafeMove())
            {
                return;
            }
            if (!CheckCylSafe())
            {
                return;
            }
            this.Relate_Distance = Math.Abs(dInRelateDis.Value);
            MotorHandleMove(m_Axis, Relate_Distance);
        }
        private void MoveFrontOrUpDirect_Click(object sender, EventArgs e)
        {
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
            {
                this.ShowMessage("设备在自动运行中，不允许移动!");
                return;
            }
            if (m_Axis == null)
            {
                this.ShowMessage("请选择要移动的轴!");
                return;
            }
            if (dInRelateDis.Value == 0)
            {
                this.ShowMessage("请选择相对位移数据!");
                return;
            }
            
            if (m_Axis.SVON == false)
            {
                Form_Main.Instance().ShowMessage("轴未使能！");
                return;
            }
            if (!CheckXYSafeMove())
            {
                return;
            }
            if (!CheckCylSafe())
            {
                return;
            }
            this.Relate_Distance = Math.Abs(dInRelateDis.Value);
            MotorHandleMove(m_Axis, Relate_Distance);

        }

        private void MoveBackOrDownDirect_Click(object sender, EventArgs e)
        {
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
            {
                this.ShowMessage("设备在自动运行中，不允许移动!");
                return;
            }
            if (m_Axis == null)
            {
                this.ShowMessage("请选择要移动的轴!");
                return;
            }
            if (dInRelateDis.Value == 0)
            {
                this.ShowMessage("请选择相对位移数据!");
                return;
            }
            if (!m_Axis.SVON)
            {
                Form_Main.Instance().ShowMessage("轴未使能！");
                return;
            }
            if (!CheckXYSafeMove())
            {
                return;
            }
            if (!CheckCylSafe())
            {
                return;
            }
            this.Relate_Distance = -Math.Abs(dInRelateDis.Value);
            MotorHandleMove(m_Axis, Relate_Distance);
        }
        private void MoveAnticlockwiseDirect_Click(object sender, EventArgs e)
        {
            if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
            {
                this.ShowMessage("设备在自动运行中，不允许移动!");
                return;
            }
            if (m_Axis == null)
            {
                this.ShowMessage("请选择要移动的轴!");
                return;
            }
            if (dInRelateDis.Value == 0)
            {
                this.ShowMessage("请选择相对位移数据!");
                return;
            }
            if (!m_Axis.SVON)
            {
                Form_Main.Instance().ShowMessage("轴未使能！");
                return;
            }
            //if (!CheckSafe())
            //{
            //    return;
            //}
            this.Relate_Distance = - Math.Abs(dInRelateDis.Value);
            MotorHandleMove(m_Axis, Relate_Distance);
        }
        private void MoveClockwiseDirect_Click(object sender, EventArgs e)
        {
            if(Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
            {
                this.ShowMessage("设备在自动运行中，不允许移动!");
                return;
            }
            if (m_Axis == null)
            {
                this.ShowMessage("请选择要移动的轴!");
                return;
            }
            if (dInRelateDis.Value == 0)
            {
                this.ShowMessage("请选择相对位移数据!");
                return;
            }
            if (!m_Axis.SVON)
            {
                Form_Main.Instance().ShowMessage("轴未使能！");
                return;
            }
            //if (!CheckSafe())
            //{
            //    return;
            //}
            this.Relate_Distance = Math.Abs(dInRelateDis.Value);
            MotorHandleMove(m_Axis, Relate_Distance);
        }

        public void MotorHandleMove(YKAxis Axis, double Distance)
        {
            Axis.MoveRelPosBaseManual(Distance);
        }
        // ============== 绝对运动==============
    
        #endregion

        #endregion   电机操作


        private void btn_StopMove_Click(object sender, EventArgs e)
        {
            //if (m_Axis == null)
            //{
            //    this.ShowMessage("请选择要移动的轴!");
            //    return;
            //}
            if(Logic.MachineRunStep == Logic.MachineStatus.AutoRun)
            {
                this.ShowMessage("设备在自动运行中，不能进行此操作!");
                return;
            }
            bHomingFlag = false;
            for (int i = 0; i < MainData.vAxis.Length; i++)
            {
                MainData.vAxis[i].StopMove();
            }
        }

   
        public void ShowMessage(string strMessage)
        {
            MessageBox.Show(strMessage, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
        }

        private void btn_JogMoveP_MouseDown(object sender, MouseEventArgs e)
        {
            if (m_Axis == null)
            {
                this.ShowMessage("请选择要移动的轴!");
                return;
            }
            if (!CheckXYJogSafeMove())
            {
                return;
            }

            m_Axis.MoveJog(1);
        }

        private void btn_JogMoveP_MouseUp(object sender, MouseEventArgs e)
        {
            if (m_Axis == null)
            {
                this.ShowMessage("请选择要移动的轴!");
                return;
            }

            m_Axis.StopMove();
            System.Threading.Thread.Sleep(300);
            m_Axis.m_TarPosMm = m_Axis.GetCurrentPos();
        }

        private void btn_JogMoveN_MouseDown(object sender, MouseEventArgs e)
        {
            if (m_Axis == null)
            {
                this.ShowMessage("请选择要移动的轴!");
                return;
            }
            if (!CheckXYJogSafeMove())
            {
                return;
            }
            m_Axis.MoveJog(0);
        }

        private void btn_JogMoveN_MouseUp(object sender, MouseEventArgs e)
        {
            if (m_Axis == null)
            {
                this.ShowMessage("请选择要移动的轴!");
                return;
            }
            m_Axis.StopMove();
            System.Threading.Thread.Sleep(100);
            m_Axis.m_TarPosMm = m_Axis.GetCurrentPos();
        }

        private void dInRelateDis_ValueChanged_1(object sender, EventArgs e)
        {

        }

        private void btn_MoveZeroPos_Click(object sender, EventArgs e)
        {
            if (m_Axis == null)
            {
                this.ShowMessage("请选择要移动的轴!");
                return;
            }

            //if (m_Axis != MainData.LensGripR1 && m_Axis != MainData.ChipTipR2 && m_Axis != MainData.ChipTipR2 &&
            //    m_Axis != MainData.LensGripZ1 && m_Axis != MainData.ChipTipZ2 && m_Axis != MainData.ProGripZ3 && m_Axis != MainData.ClampAxis)
            //{
            //    this.ShowMessage("移动失败:只容许Z轴和R轴、可以直接走到零位");
            //    return;
            //}

            if (MessageBox.Show(Form_Main.Instance(), "确定要移动到0位么？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            m_Axis.MoveAbsPosBaseManual(0);
        }


        /// <summary>
        /// 外部（参数页）把控制台切到指定轴：下拉框同步选中，之后的点动 / 回零 / 相对移动都作用在这支轴上。
        /// 轴不在本控制台传入的数组里就返回 false 并保持原样 —— 宁可不动，也不去操作别的轴。
        /// </summary>
        public bool SelectAxis(YKAxis axis)
        {
            if (axis == null || _axisArray == null) return false;

            for (int i = 0; i < _axisArray.Length; i++)
            {
                if (!object.ReferenceEquals(_axisArray[i], axis)) continue;

                //SelectedIndex 变化会走 SelectedIndexChanged（里面会设 m_Axis / 按运动方式启用按钮）
                if (SelectMotorCob.SelectedIndex != i)
                {
                    SelectMotorCob.SelectedIndex = i;
                }

                //索引恰好已经是这支轴时不会触发事件，这里补齐
                m_Axis = axis;
                HandleMoveEnable(axis);
                return true;
            }
            return false;
        }

        private void SelectMotorCob_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (SelectMotorCob.SelectedIndex >= 0)
            {
                int index = SelectMotorCob.SelectedIndex;
                // 优先从外部传入的轴数组按索引取轴，保证下拉显示与实际操作的轴一致；
                // 仅当没有传入数组（兼容旧调用）时才回退到全局 AxisDic。
                if (_axisArray != null && index >= 0 && index < _axisArray.Length)
                {
                    m_Axis = _axisArray[index];
                    HandleMoveEnable(m_Axis);
                }
                else if (_axisArray == null && MainData.AxisDic.ContainsKey(index))
                {
                    m_Axis = MainData.AxisDic[index];
                    HandleMoveEnable(m_Axis);
                }
            }
        }
        public void HandleMoveEnable(YKAxis yKAxis)
        {
            btn_HomeMove.Enabled = yKAxis.NeedHome;
            if (yKAxis.movStyle == YKAxis.MovStyle.LeftOrRight)
            {
                HandleMoveEnableBtn(true, true, false, false, false, false);
            }
            else if (yKAxis.movStyle == YKAxis.MovStyle.UpOrDown)
            {
                HandleMoveEnableBtn(false, false, true, true, false, false);
            }
            else if (yKAxis.movStyle == YKAxis.MovStyle.Rotate)
            {
                HandleMoveEnableBtn(false, false, false, false, true, true);
            }
            

        }
        private void btn_HomeMove_Click_1(object sender, EventArgs e)
        {
            if (m_Axis == null)
            {
                this.ShowMessage("请选择要移动的轴!");
                return;
            }
            if (m_Axis.SVON == false)
            {
                Form_Main.Instance().ShowMessage("轴未使能！");
                return;
            }

            if (!CheckSafeHomeMove())
            {
                return;
            }

            if (MessageBox.Show(Form_Main.Instance(), "确定要回原么？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }


            if (bHomingFlag == true)
            {
                bHomingFlag = false;
                return;
            }
            else
            {
                bHomingFlag = true;
                //回零执行
                m_Axis.HomeMove();
                Thread.Sleep(100);
                short res1;
                short res2;
                ushort state = 0;
                Thread th = new Thread(Action =>
                {
                    while (bHomingFlag)
                    {

                        if (m_Axis.m_bStop == true)
                        {
                            bHomingFlag = false;
                            break;
                        }
                    }
                    m_Axis.CheckHomeDone();
                    if (m_Axis.m_bHomeDone)
                    {
                        if (m_Axis.m_AxisID != 11 )
                        {
                            Thread.Sleep(500);
                            m_Axis.SetPosition(0);
                            
                        }
                        m_Axis.m_bHomeDone = true;
                        Form_Main.Instance().ShowMessage("回零完成！");
                    }
                    else
                    {
                        Form_Main.Instance().ShowMessage("回零失败！");
                    }
                });
                th.IsBackground = true;   //设置为后台线程
                th.Priority = ThreadPriority.Highest;   //设置 优先级 最高
                th.Start();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (m_Axis != null)
            {
                label_AxisPos.Text = $"坐标：C/T：{m_Axis.m_NowPosMm.ToString("#0.000")}/ {m_Axis.m_TarPosMm.ToString("#0.000")}";
            }

        }
    }
}
