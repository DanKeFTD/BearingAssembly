using MotionCardDll.YK;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AttachMachine._03_FormStation.MovePara
{
    public partial class Form_Picking : DevComponents.DotNetBar.Metro.MetroForm
    {
        public Form_Picking(Form_Main mainForm, bool needLsen)
        {
            InitializeComponent();
            MainForm = mainForm;
            MainData.UserLogSetForm += UseLevelSetForm;
            AxisX = MainData.TransferX;
            AxisY = MainData.TransferY;
            if (needLsen)
            {
                AxisZ = MainData.TransferZ1;
                AxisR = MainData.TransferR1;
                Pickpara = MotPara.LenPickPara;
            } 
            else
            {
                AxisZ = MainData.TransferZ2;
                AxisR = MainData.TransferR2;
                Pickpara = MotPara.ChipPickPara;
            }
            
        }
        private readonly Form_Main MainForm;
        private const int SaveSuccessDelay = 700;
        YKAxis AxisX { get; set; }
        YKAxis AxisY { get; set; }
        YKAxis AxisZ { get; set; }
        YKAxis AxisR { get; set; }
        PickPara Pickpara { get; set; }

        public void UseLevelSetForm(int UserLevel)
        {
            // MainData.UserLogSetForm += UseLevelSetForm;
            if (UserLevel == (int)User.UserLevelEnum.EquipEngineer || UserLevel == (int)User.UserLevelEnum.Manager)
            {
                this.Enabled = true;
            } else
            {
                this.Enabled = false;
            }
        }

        #region
        private void label_取料高度Z_Click(object sender, EventArgs e)
        {
            if (!BaseConditon()) return;

            double tarPos = din_取料高度Z.Value;
            if (MessageBox.Show(Form_Main.Instance(), $"确定{AxisZ}要移动到{tarPos}？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            AxisZ.MoveAbsPosBaseManual(tarPos);
        }

        private void label_取料角度R_Click(object sender, EventArgs e)
        {
            if (!BaseConditon()) return;

            double tarPos = din_取料角度R.Value;
            if (MessageBox.Show(Form_Main.Instance(), $"确定{AxisR}要移动到{tarPos}？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            AxisR.MoveAbsPosBaseManual(tarPos);
        }

        private void label_安全高度Z_Click(object sender, EventArgs e)
        {
            if (!BaseConditon()) return;

            double tarPos = din_取料高度Z.Value;
            if (MessageBox.Show(Form_Main.Instance(), $"确定{AxisZ}要移动到{tarPos}？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            AxisZ.MoveAbsPosBaseManual(tarPos);
        }

        private void label_放料高度Z_Click(object sender, EventArgs e)
        {
            if (!BaseConditon()) return;

            double tarPos = din_放料高度Z.Value;
            if (MessageBox.Show(Form_Main.Instance(), $"确定{AxisZ}要移动到{tarPos}？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            AxisZ.MoveAbsPosBaseManual(tarPos);
        }

        private void label_下方相机定位X_Click(object sender, EventArgs e)
        {
            if (!BaseConditon()) return;

            double tarPos = din_下方相机定位X.Value;
            if (MessageBox.Show(Form_Main.Instance(), $"确定{AxisX}要移动到{tarPos}？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            AxisX.MoveAbsPosBaseManual(tarPos);
        }

        private void label_下方相机定位Y_Click(object sender, EventArgs e)
        {
            if (!BaseConditon()) return;

            double tarPos = din_下方相机定位Y.Value;
            if (MessageBox.Show(Form_Main.Instance(), $"确定{AxisY}要移动到{tarPos}？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            AxisY.MoveAbsPosBaseManual(tarPos);
        }

        private void label_下方相机定位Z_Click(object sender, EventArgs e)
        {
            if (!BaseConditon()) return;

            double tarPos = din_下方相机定位Z.Value;
            if (MessageBox.Show(Form_Main.Instance(), $"确定{AxisZ}要移动到{tarPos}？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            AxisZ.MoveAbsPosBaseManual(tarPos);
        }

        private void label_下方相机定位R_Click(object sender, EventArgs e)
        {
            if (!BaseConditon()) return;

            double tarPos = din_下方相机定位R.Value;
            if (MessageBox.Show(Form_Main.Instance(), $"确定{AxisR}要移动到{tarPos}？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) != DialogResult.Yes)
            {
                return;
            }
            AxisR.MoveAbsPosBaseManual(tarPos);
        }
        #endregion
        #region 更新位置
        private void bt_UpDate取料高度Z_Click(object sender, EventArgs e)
        {
            UpdatePositionFromAxis(ref din_取料高度Z, AxisZ.m_NowPosMm, "取料高度Z");
        }
        private void bt_UpDate取料角度R_Click(object sender, EventArgs e)
        {
            UpdatePositionFromAxis(ref din_取料角度R, AxisR.m_NowPosMm, "取料角度R");
        }

        private void bt_UpDate安全高度Z_Click(object sender, EventArgs e)
        {
            UpdatePositionFromAxis(ref din_安全高度Z, AxisZ.m_NowPosMm, "安全高度Z");
        }

        private void bt_UpDate放料高度Z_Click(object sender, EventArgs e)
        {
            UpdatePositionFromAxis(ref din_放料高度Z, AxisZ.m_NowPosMm, "放料高度Z");
        }
        private void bt_UpDate下方相机定位X_Click(object sender, EventArgs e)
        {
            UpdatePositionFromAxis(ref din_下方相机定位X, AxisX.m_NowPosMm, "下方相机定位X");
        }
        private void bt_UpDate下方相机定位Y_Click(object sender, EventArgs e)
        {
            UpdatePositionFromAxis(ref din_下方相机定位Y, AxisY.m_NowPosMm, "下方相机定位Y");
        }
        private void bt_UpDate下方相机定位Z_Click(object sender, EventArgs e)
        {
            UpdatePositionFromAxis(ref din_下方相机定位Z, AxisZ.m_NowPosMm, "下方相机定位Z");
        }
        private void bt_UpDate下方相机定位R_Click(object sender, EventArgs e)
        {
            UpdatePositionFromAxis(ref din_下方相机定位R, AxisR.m_NowPosMm, "下方相机定位R");
        }

        #endregion

        public bool BaseConditon()
        {
            try
            {
                if (!MainData.MotionCard0.m_bInitOK)
                {
                    MessageBox.Show("控制卡未连上！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                    return false;
                }
                if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun && !Logic.MachinePauseFlag)
                {
                    MessageBox.Show("设备正在自动运行中，无法进行此操作！", "提示");
                    return false; ;
                }
                return true;
            } catch (Exception ex)
            {
                return false;
            }
        }


        private void btn_SavePara_Click(object sender, EventArgs e)
        {
            try
            {
                if (CPath.ProductName == "")
                {
                    Form_Main.Instance().ShowMessage("产品为空，无法保存", 0);
                    return;
                }
                // 1. 校验产品名称是否为空
                if (string.IsNullOrWhiteSpace(CPath.ProductName))
                {
                    MainForm?.ShowMessage("产品为空，无法保存", 0);
                    return;
                }
                this.GetParaFromUI();
                Pickpara.WritePara(CPath.StationParaFilePath); //保存文件
                //FeedMovePara.WritePara(CPath.StationParaFilePath);
                C_MessageBoxTimeOut.Show("参数保存成功", "提示", SaveSuccessDelay);
            } catch
            {
                Form_Main.Instance().ShowMessage("参数保存失败catch！");
            }
        }

        /// <summary>
        /// 通用方法：从轴当前位置更新UI数值控件
        /// </summary>
        /// <param name="numericUpDown">目标UI控件（显示位置的NumericUpDown）</param>
        /// <param name="currentAxisPos">轴的当前位置（毫米）</param>
        /// <param name="positionDesc">位置描述（用于确认框提示，如"料仓首层位"）</param>
        private void UpdatePositionFromAxis(ref DevComponents.Editors.DoubleInput numericUpDown, double currentAxisPos, string positionDesc)
        {
            // 1. 校验参数合法性（避免空引用或无效控件）
            if (numericUpDown == null)
            {
                MainForm?.ShowMessage($"更新失败：目标UI控件未初始化", 0);
                return;
            }

            // 2. 弹出确认框，询问用户是否更新
            var confirmResult = MessageBox.Show(
                MainForm,
                $"确认将【{positionDesc}】更新为当前轴位置（{currentAxisPos:F3} mm）吗？",
                "位置更新确认",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            // 3. 若用户确认，则更新UI控件值
            if (confirmResult == DialogResult.Yes)
            {
                try
                {

                    numericUpDown.Value = currentAxisPos;
                } catch (Exception ex)
                {
                    MainForm?.ShowMessage($"更新【{positionDesc}】失败：{ex.Message}", 0);
                }
            }
        }

        private void InitialCylForm(Panel panel, Form_DoublyCylOpe FormCyl)
        {
            panel.Controls.Clear();
            FormCyl.TopLevel = false;
            FormCyl.Parent = this;
            panel.Controls.Add(FormCyl);
            FormCyl.Location = new Point(0, 0);
            FormCyl.Show();
        }

        public void GetParaFromUI()
        {
            //MotPara.ChipPickPara.ThrowX = din_镜头取料偏移Y.Value;
            //MotPara.ChipPickPara.ThrowX

            Pickpara.PickZpos = din_取料高度Z.Value;
            Pickpara.PickRdeg = din_取料角度R.Value;
            Pickpara.PicPutZ = din_放料高度Z.Value;
            Pickpara.ZSafePos = din_安全高度Z.Value;
            Pickpara.DownPhotoX = din_下方相机定位X.Value;
            Pickpara.DownPhotoY = din_下方相机定位Y.Value;
            Pickpara.DownPhotoZ = din_下方相机定位Z.Value;
            Pickpara.DownPhotoR = din_下方相机定位R.Value;

            Pickpara.PickXoffset = din_取料补偿X.Value;
            Pickpara.PickYoffset = din_取料补偿Y.Value;

            Pickpara.PickInposDelayTime = din_取料到位延时.Value;
            Pickpara.PickDelayTime = din_取料延时.Value;
        }


        public void ShowParaToUI()
        {
            try
            {
                din_取料高度Z.Value = Pickpara.PickZpos;
                din_取料角度R.Value = Pickpara.PickRdeg;
                din_放料高度Z.Value = Pickpara.PicPutZ;
                din_安全高度Z.Value = Pickpara.ZSafePos;
                din_下方相机定位X.Value = Pickpara.DownPhotoX;
                din_下方相机定位Y.Value = Pickpara.DownPhotoY;
                din_下方相机定位Z.Value = Pickpara.DownPhotoZ;
                din_下方相机定位R.Value = Pickpara.DownPhotoR;
                din_取料补偿X.Value = Pickpara.PickXoffset;
                din_取料补偿Y.Value = Pickpara.PickYoffset;

                din_取料到位延时.Value = Pickpara.PickInposDelayTime;
                din_取料延时.Value = Pickpara.PickDelayTime;

            } catch (Exception ex)
            {
                Form_Main.Instance().ShowMessage("AA上料参数显示出错catch!");
            }
        }

        public void ShowStatus()
        {
            label_取料高度Z.BackColor = IsPositionMatched(AxisZ, Pickpara.PickZpos) ? Color.LightGreen : Color.Transparent;
            label_取料角度R.BackColor = IsPositionMatched(AxisR, Pickpara.PickRdeg) ? Color.LightGreen : Color.Transparent;
            label_放料高度Z.BackColor = IsPositionMatched(AxisZ, Pickpara.PicPutZ) ? Color.LightGreen : Color.Transparent;
            label_安全高度Z.BackColor = IsPositionMatched(AxisZ, Pickpara.ZSafePos) ? Color.LightGreen : Color.Transparent;
            label_下方相机定位X.BackColor = IsPositionMatched(AxisX, Pickpara.DownPhotoX) ? Color.LightGreen : Color.Transparent;
            label_下方相机定位Y.BackColor = IsPositionMatched(AxisY, Pickpara.DownPhotoY) ? Color.LightGreen : Color.Transparent;
            label_下方相机定位Z.BackColor = IsPositionMatched(AxisZ, Pickpara.DownPhotoZ) ? Color.LightGreen : Color.Transparent;
            label_下方相机定位R.BackColor = IsPositionMatched(AxisR, Pickpara.DownPhotoR) ? Color.LightGreen : Color.Transparent;
        }
        private bool IsPositionMatched(YKAxis Axis, double targetPos)
        {
            return Math.Abs(Axis.m_NowPosMm - targetPos) <= Axis.m_AllowDeviation;
        }
        public void ShowAllCylStatus() 
        {
        
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            ShowStatus();
            ShowAllCylStatus();
        }

        private void Form_Picking_Load(object sender, EventArgs e)
        {
            ShowParaToUI();
        }
    }
}
