
using HalconDotNet;
using MotionCardDll.YK;
using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ViewWindow.Model;

namespace AttachMachine
{
  
    public partial class Form_AutoCheckPhoto : DevComponents.DotNetBar.Metro.MetroForm
    {

        public delegate void UpdateBtnColorDelegate();  //修改按钮颜色
        public delegate void UpdateDataDelegate();
        public delegate void UpdateImageShowDelegate();

        public delegate void UpdateGridView( int index,double ImageX, double ImageY);

        
        public Form_AutoCheckPhoto()
        {
            InitializeComponent();

            //MainData.DownCheck_HW = hWd_BarryTray;
            //MainData.LensUpCheck_HW = hWd_LensTray;
            MainData.UserLogSetForm += UseLevelSetForm;
        }

        public void UseLevelSetForm(int UserLevel)
        {
            // MainData.UserLogSetForm += UseLevelSetForm;
            if (UserLevel == (int)User.UserLevelEnum.Manager || UserLevel == (int)User.UserLevelEnum.EquipEngineer || UserLevel == (int)User.UserLevelEnum.ProcessEngineer)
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
           
        }
        public Thread Thread_BarryTrayPhoto;
        public bool OneKeyBarryTrayPhotoFlag = false;
        private void bt_OneKeyPhotoResult_Click(object sender, EventArgs e)
        {
            try
            {
                if (!OneKeyBarryTrayPhotoFlag && Thread_BarryTrayPhoto == null)
                {
                    OneKeyBarryTrayPhotoFlag = true;
                    //设置起始步骤
                    PhotoProcess.g_AutoBarryTrayFeedStep = PhotoProcess.AutoBarryTrayFeedStep.Step0;
                    //MotPara.BarryTrayPara.WrokingMatCount = 0;

                    Thread_BarryTrayPhoto = new Thread(OneKeyBarryTrayPhoto);
                    Thread_BarryTrayPhoto.Priority = ThreadPriority.Normal;
                    Thread_BarryTrayPhoto.IsBackground = true;
                    Thread_BarryTrayPhoto.Start();
                }
                else if (OneKeyBarryTrayPhotoFlag || Thread_BarryTrayPhoto != null)
                {
                    if (MessageBox.Show($"确定结束一键拍照吗", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    {
                        //确定结束运动
                        return;
                    }
                    OneKeyBarryTrayPhotoFlag = false;
                    if (Thread_BarryTrayPhoto != null)
                    {
                        Thread_BarryTrayPhoto.Abort();
                        Thread_BarryTrayPhoto = null;
                    }
                }
            }
            catch
            {
                Form_Main.Instance().ShowMessage("程序出错catch!");
            }
        }
        public void OneKeyBarryTrayPhoto()
        {
            while (OneKeyBarryTrayPhotoFlag)
            {
                //PhotoProcess.Logic_AutoBarryTrayPhotoCheck();
                bool BarryPhotoDone = PhotoProcess.g_AutoBarryTrayFeedStep == PhotoProcess.AutoBarryTrayFeedStep.PhotoCheckStepDone;
                if (BarryPhotoDone )
                {
                    OneKeyBarryTrayPhotoFlag = false;
                    Form_Main.Instance().ShowMessage("一键拍照镜筒Tray盘结束!");
                    System.Threading.Thread.Sleep(20);
                }
                System.Threading.Thread.Sleep(5);
            }


        }
        private void Bt_FinishOnekeyPhotoMove_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"确定结束一键拍照吗", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                //确定结束运动
                return;
            }
            OneKeyBarryTrayPhotoFlag = false;
            if (Thread_BarryTrayPhoto != null)
            {
                Thread_BarryTrayPhoto.Abort();
                Thread_BarryTrayPhoto = null;
            }
        }

        public Thread Thread_LensTrayPhoto;
        public bool OneKeyLensTrayPhotoFlag = false;
        private void bt_OneKeyLensTrayPhotoResult_Click(object sender, EventArgs e)
        {
            try
            {
                if (!OneKeyLensTrayPhotoFlag && Thread_LensTrayPhoto == null)
                {
                    OneKeyLensTrayPhotoFlag = true;
                    //设置起始步骤
                    //MotPara.LensSilo.WorkPro.WrokingMatCount = 0;
                    PhotoProcess.g_AutoLensTrayFeedStep = PhotoProcess.AutoLensTrayFeedStep.Step0;
                    Thread_LensTrayPhoto = new Thread(OneKeyLensTrayPhoto);
                    Thread_LensTrayPhoto.Priority = ThreadPriority.Normal;
                    Thread_LensTrayPhoto.IsBackground = true;
                    Thread_LensTrayPhoto.Start();
                }
                else if (OneKeyLensTrayPhotoFlag || Thread_LensTrayPhoto != null)
                {
                    if (MessageBox.Show($"确定结束一键拍照吗", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    {
                        //确定结束运动
                        return;
                    }
                    OneKeyLensTrayPhotoFlag = false;
                    if (Thread_LensTrayPhoto != null)
                    {
                        Thread_LensTrayPhoto.Abort();
                        Thread_LensTrayPhoto = null;
                    }
                }
            }
            catch
            {
                Form_Main.Instance().ShowMessage("程序出错catch!");
            }
        }

        public void OneKeyLensTrayPhoto()
        {
            while (OneKeyLensTrayPhotoFlag)
            {
                //PhotoProcess.Logic_AutoLensTrayCheck();
                bool LensPhotoDone = PhotoProcess.g_AutoLensTrayFeedStep == PhotoProcess.AutoLensTrayFeedStep.PhotoCheckStepDone;
                if (LensPhotoDone)
                {
                    OneKeyLensTrayPhotoFlag = false;
                    Form_Main.Instance().ShowMessage("一键LensTray盘拍照结束!");
                    System.Threading.Thread.Sleep(20);
                }
                System.Threading.Thread.Sleep(5);
            }


        }

        private void Bt_FinishLensTrayPhotoMove_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"确定结束LensTray盘一键拍照吗", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                //确定结束运动
                return;
            }
            OneKeyLensTrayPhotoFlag = false;
            if (Thread_LensTrayPhoto != null)
            {
                Thread_LensTrayPhoto.Abort();
                Thread_LensTrayPhoto = null;
            }
        }

 

        private void Bt_Pause_Click(object sender, EventArgs e)
        {
            if (PhotoProcess.MachinePauseFlag)
            {
                if (MessageBox.Show($"确定取消暂停吗?", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                PhotoProcess.MachinePauseFlag = false;
            }
            else
            {
                PhotoProcess.MachinePauseFlag = true;
            }
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            if (PhotoProcess.MachinePauseFlag == true)
            {
                Bt_Pause.BackColor = Color.Yellow;
            }
            else
            {
                Bt_Pause.BackColor = Color.White;
            }
            if (OneKeyBarryTrayPhotoFlag || Thread_BarryTrayPhoto != null)
            {
                bt_OneKeyPhotoResult.BackColor = Color.Red;
            }
            else
            {
                bt_OneKeyPhotoResult.BackColor = Color.DarkGray;
            }
            if (OneKeyLensTrayPhotoFlag || Thread_LensTrayPhoto != null)
            {
                bt_OneKeyLensTrayPhotoResult.BackColor = Color.Red;
            }
            else
            {
                bt_OneKeyLensTrayPhotoResult.BackColor = Color.DarkGray;
            }
        }

        public void StopOneKeyMoveThread()
        {
            try
            {
                OneKeyBarryTrayPhotoFlag = false;
                if (Thread_BarryTrayPhoto != null)
                {
                    Thread_BarryTrayPhoto.Abort();
                    Thread_BarryTrayPhoto = null;
                }

                OneKeyLensTrayPhotoFlag = false;
                if (Thread_LensTrayPhoto != null)
                {
                    Thread_LensTrayPhoto.Abort();
                    Thread_LensTrayPhoto = null;
                }

            }
            catch (Exception ex)
            {
            }
        }

        private void cbUseCheckLenstray2_CheckedChanged(object sender, EventArgs e)
        {
            if (cbUseCheckLenstray2.Checked)
            {
                PhotoProcess.Lens2Check = true;
            }
            else 
            {
                PhotoProcess.Lens2Check = false;
            }
        }
    }
}