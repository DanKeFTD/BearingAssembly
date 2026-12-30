using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevComponents.DotNetBar;
//using ViewROI;
using HalconDotNet;
using System.Threading;
using System.Diagnostics;
using System.IO;
using MotionCardDll.YK;
using Tool;
using AttachMachine.HardWare;
using VisionTool;
using System.Threading.Tasks;
using ViewWindow.Model;
using YKCat2;

namespace AttachMachine
{
    /// <summary>
    /// 贴料关系 ，取料关系（上下视对位关系）
    /// </summary>
    public partial class Form_TestMeasureHigh : DevComponents.DotNetBar.Metro.MetroForm
    {

        Thread Thread_PutAndCheck;
        public bool OneKeyPutCheckFlag = false;

        public delegate void UpdateDataDelegate();
        public delegate void UpdateImageShowDelegate();


        private DisPenseTeachPara _para ;
        public List<ROILine> ROI_LineCheckList = new List<ROILine>();


        public YKAxis RotateAxis = null;

  
        public YKAxis AxisX = null;
        public YKAxis AxisY = null;      
        public YKAxis AxisZ = null;

        //全局变量
        public HImage CameraImg = new HImage();

        VisionAbstract InspectGlue = null;


        public Form_TestMeasureHigh(DisPenseTeachPara DispePara, CamImageDeal camImageDeal)
        {
            InitializeComponent();
            _para = DispePara;
            InspectGlue =camImageDeal.ToolList[0];

        }

        public Form_TestMeasureHigh()  
        {
        }
   
        public void UseLevelSetForm(int UserLevel)
        {
            if (UserLevel == (int)User.UserLevelEnum.Manager)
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

        public void GetParaFromUI()
        {
            //if (!this.CollectTeachParaFromGrid(true)) return;
            //Form_Main.Instance().AddModifyRecord(_para.SecHead + "轨迹示教-Mark基准ImageX", _para.MarkImageX.ToString(), dIn_StandCol.Value.ToString());
            //Form_Main.Instance().AddModifyRecord(_para.SecHead + "轨迹示教-Mark基准ImageY", _para.MarkImageY.ToString(), dIn_StandRow.Value.ToString());

            //Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-示教ImageX", _para.TeachPar.TeachImageX.ToString(), dinTeachUpImageX.Value.ToString());
            //Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-示教ImageY", _para.TeachPar.TeachImageY.ToString(), dinTeachUpImageY.Value.ToString());

            //Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-示教PhotoX", _para.TeachPar.TeachPhotoX.ToString(), dinTeachPhotoX.Value.ToString());
            //Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-示教PhotoY", _para.TeachPar.TeachPhotoY.ToString(), dinTeachPhotoY.Value.ToString());

            //Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-示教TeachX", _para.TeachPar.TeachDispensX.ToString(), dinTeachX.Value.ToString());
            //Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-示教TeachY", _para.TeachPar.TeachDispensY.ToString(), dinTeachY.Value.ToString());

            ////===== 2026-12-06 新增：点胶 Z 的修改记录（和其它 6 个值同一个套路）=====
            //Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-点胶Z", _para.TeachPar.TeachDispensZ.ToString(), dinTeachZ.Value.ToString());


        }
        public void ShowParaToUI()
        {
            try
            {
                //===== 2026-11-27 修改：本页显示的是点胶轨迹示教数据（上下相机那套控件已不在本页）=====
                //this.ReadTeachPara();
                //this.ShowTeachParaToGrid();
            }
            catch (Exception ex)
            {
                Form_Main.Instance().ShowMessage("上下相机示教显示出错");
            }
        }



        private void btn_SavePara_Click(object sender, EventArgs e)
        {
            //this.SaveTeachPara();
        }

        private void doubleInput1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void BtnHoleMeasure_Click(object sender, EventArgs e)
        {

        }


        private void ToggleOneKeyFlow(DevComponents.DotNetBar.ButtonX btn, string startConfirm, string stepName, string stopConfirm, Action initBeforeStart, ThreadStart worker)
        {
            try
            {
                if (!OneKeyPutCheckFlag && Thread_PutAndCheck == null)
                {
                    if (MessageBox.Show(startConfirm, "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                    {
                        return;
                    }
                    btn.ColorTable = DevComponents.DotNetBar.eButtonColor.Office2007WithBackground;
                    OneKeyPutCheckFlag = true;
                    //设置起始步骤
                    OneKeyMoveProcess.StepStr = stepName;
                    OneKeyMoveProcess.ResultStr = "";
                    if (initBeforeStart != null)
                    {
                        initBeforeStart();
                    }
                    Thread_PutAndCheck = new Thread(worker);
                    Thread_PutAndCheck.Priority = ThreadPriority.Normal;
                    Thread_PutAndCheck.IsBackground = true;
                    Thread_PutAndCheck.Start();
                }
                else if (OneKeyPutCheckFlag || Thread_PutAndCheck != null)
                {
                    if (MessageBox.Show(stopConfirm, "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    {
                        //确定结束运动
                        return;
                    }
                    StopOneKeyFlow();
                }
            }
            catch
            {
                Form_Main.Instance().ShowMessage("程序出错catch!");
            }
        }

        private void StopOneKeyFlow()
        {
            OneKeyPutCheckFlag = false;
            if (Thread_PutAndCheck != null)
            {
                Thread_PutAndCheck.Abort();
                Thread_PutAndCheck = null;
            }
            DevComponents.DotNetBar.eButtonColor Blue = DevComponents.DotNetBar.eButtonColor.Blue;
            //----- 上下料 -----
            BtnHoleMeasure.ColorTable = Blue;
        }












    }
}