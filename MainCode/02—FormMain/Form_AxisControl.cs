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
    public partial class Form_AxisControl : DevComponents.DotNetBar.Metro.MetroForm
    {
        public double Relate_Distance;
        public double ABS_Position;
        public double MotorHandleSpeed = 5;
        public double MotorHandlePos = 0;

        public YKAxis m_Axis = null;
        bool bHomingFlag = false;
        TimeDelay AxisHomeDelay = new TimeDelay();


        public delegate void BtnDelegate(bool OnOff);

        /// <summary>当前下拉框里显示的轴列表（随 A / B / 左右 分组切换）</summary>
        private List<YKAxis> m_CurAxisList = new List<YKAxis>();


        public Form_AxisControl()
        {
            InitializeComponent();
            //默认选择 A 组，触发 CheckedChanged 填充 A 转盘工位的轴
            rb_AxisA.Checked = true;
        }

        /// <summary>
        /// 按 A / B / 左右 分组填充轴选择下拉框，并记录当前组的轴列表。
        /// 分组与轴显示页面 Control_AxisShow 的三个页签一致：
        /// A = AStationAxisArry、B = BStationAxisArry、左右 = SiloAxisArry。
        /// </summary>
        private void FillAxisCob(YKAxis[] axes)
        {
            m_Axis = null;
            SelectMotorCob.Items.Clear();
            m_CurAxisList.Clear();
            if (axes == null)
            {
                return;
            }
            for (int i = 0; i < axes.Length; i++)
            {
                if (axes[i] == null) continue;
                SelectMotorCob.Items.Add($"{axes[i].m_strName}-[{axes[i].m_AxisID}]");
                m_CurAxisList.Add(axes[i]);
            }
        }

        private void rb_AxisA_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_AxisA.Checked)
            {
                FillAxisCob(MainData.AStationAxisArry);
            }
        }

        private void rb_AxisB_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_AxisB.Checked)
            {
                FillAxisCob(MainData.BStationAxisArry);
            }
        }

        private void rb_AxisLR_CheckedChanged(object sender, EventArgs e)
        {
            if (rb_AxisLR.Checked)
            {
                FillAxisCob(MainData.SiloAxisArry);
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

        private void btn_绝对值伺服轴励磁_Click(object sender, EventArgs e)
        {
            if(!MainData.Input_急停按钮.Value)
            {
                Form_Main.Instance().ShowMessage("急停信号已拍下！");
                return;
            }
            if (MainData.MotionCard0.m_bInitOK == false)
            {
                Form_Main.Instance().ShowMessage("运动控制卡未连接上！");
                return;
            }
            if (btn_绝对值伺服轴励磁.BackColor == Color.LightGreen)
            {
                btn_绝对值伺服轴励磁.BackColor = Color.Gray;
                for (int i = 0; i < MainData.vAxis.Length; i++)
                {
                    if (!MainData.vAxis[i].NeedHome)
                    {
                        MainData.vAxis[i].ServoOff();
                    }
                }
               
            }
            else
            {
                btn_绝对值伺服轴励磁.BackColor = Color.LightGreen;
                for (int i = 0; i < MainData.vAxis.Length; i++)
                {
                    if (!MainData.vAxis[i].NeedHome)
                    {
                        MainData.vAxis[i].ServoOn();
                    }
                }
            }

        }

    

        private void SelectMotorCob_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (SelectMotorCob.SelectedIndex >= 0 && SelectMotorCob.SelectedIndex < m_CurAxisList.Count)
            {
                m_Axis = m_CurAxisList[SelectMotorCob.SelectedIndex];
                HandleMoveEnable(m_Axis);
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
                    //if (res2 == 0 && state == 1)
                    //{
                    //    m_Axis.m_bHomeDone = true;
                    //    Thread.Sleep(600);
                    //    //m_Axis.SetPosition(0);
                    //    Form_Main.Instance().ShowMessage("回零完成！");
                    //}
                    //else
                    //{
                    //    Form_Main.Instance().ShowMessage("回零失败！");
                    //}
                });
                th.IsBackground = true;   //设置为后台线程
                th.Priority = ThreadPriority.Highest;   //设置 优先级 最高
                th.Start();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }
    }
}
