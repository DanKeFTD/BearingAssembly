using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tool;

namespace AttachMachine
{
    public partial class Form_SystemPara : DevComponents.DotNetBar.Metro.MetroForm
    {

        public Form_SystemPara()
        {
            InitializeComponent();
            //初始化表格
            InitDataGrid();
            MainData.UserLogSetForm += UseLevelSetForm;
        }
        public void UseLevelSetForm(int UserLevel)
        {
             //MainData.UserLogSetForm += UseLevelSetForm;
            if (UserLevel == (int)User.UserLevelEnum.ProcessEngineer || UserLevel == (int)User.UserLevelEnum.Manager)
            {
                this.Enabled = true;
            }
            else
            {
                this.Enabled = false;
            }
        }
        private void Form_工艺参数_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.WhiteSmoke;
            //如果没有加载产品，显示默认值
            ShowParaToUI();
        }

        public void InitDataGrid()
        {
            dgv_SystemPara.Rows.Add(30);
            for (int i = 0; i < 20; i++)
            {
                dgv_SystemPara.Rows[i].Cells[0].Value = i + 1;
            }
            dgv_SystemPara.Rows[0].Cells[1].Value = "气缸到位检测报警超时（秒）";
            dgv_SystemPara.Rows[1].Cells[1].Value = "真空检测报警超时（秒）";
            dgv_SystemPara.Rows[2].Cells[1].Value = "料仓安全门自动关闭时间（秒）";
            for (int i = 0; i <= 2; i++)
            {
                dgv_SystemPara.Rows[0].Cells[i].Style.BackColor = Color.Orange;
                dgv_SystemPara.Rows[1].Cells[i].Style.BackColor = Color.Orange;
                dgv_SystemPara.Rows[2].Cells[i].Style.BackColor = Color.Orange;

            }
            for (int i = 0; i <= 2; i++)
            {
                dgv_SystemPara.Rows[3].Cells[i].Style.BackColor = Color.AliceBlue;
                dgv_SystemPara.Rows[4].Cells[i].Style.BackColor = Color.AliceBlue;
                dgv_SystemPara.Rows[5].Cells[i].Style.BackColor = Color.AliceBlue;
            }
       
            
            for (int i = 0; i <= 2; i++)
            {
                dgv_SystemPara.Rows[6].Cells[i].Style.BackColor = Color.Orange;
            }
            dgv_SystemPara.Rows[3].Cells[1].Value = "自动运行报警超时延时(秒)";
            dgv_SystemPara.Rows[4].Cells[1].Value = "抛料时间（秒）";
            dgv_SystemPara.Rows[5].Cells[1].Value = "连续拍照NG上限次数";
            dgv_SystemPara.Rows[6].Cells[1].Value = "上方相机拍照前延时(秒)";
            dgv_SystemPara.Rows[7].Cells[1].Value = "Z轴到位延时(秒)";
            dgv_SystemPara.Rows[8].Cells[1].Value = "气缸到位延时(秒)";
            dgv_SystemPara.Rows[9].Cells[1].Value = "吸真空真空延时(秒)";
            dgv_SystemPara.Rows[10].Cells[1].Value = "上方相机定位NG次数";
            dgv_SystemPara.Rows[11].Cells[1].Value = "下方相机定位NG次数";
            dgv_SystemPara.Rows[12].Cells[1].Value = "下方相机拍照前延时 (秒)";


        }
        public void GetParaFromUI()
        {
            GetParaFromDataGrid();

            if (Para_System.b屏蔽蜂鸣器 != cbx_屏蔽蜂鸣器.Checked)
            {
                Form_Main.Instance().AddModifyRecord("工艺参数—b屏蔽蜂鸣器", Para_System.b屏蔽蜂鸣器.ToString(), cbx_屏蔽蜂鸣器.Checked.ToString());
            }
            if (Para_System.b屏蔽安全门 != cbx_屏蔽安全门.Checked)
            {
                Form_Main.Instance().AddModifyRecord("工艺参数—b屏蔽安全门", Para_System.b屏蔽安全门.ToString(), cbx_屏蔽安全门.Checked.ToString());
            }
            if (Para_System.b启用数据记录 != cbx_启用数据记录.Checked)
            {
                Form_Main.Instance().AddModifyRecord("工艺参数—b启用数据记录", Para_System.b启用数据记录.ToString(), cbx_启用数据记录.Checked.ToString());
            }

            Para_System.b屏蔽蜂鸣器 = cbx_屏蔽蜂鸣器.Checked;
            Para_System.b屏蔽安全门 = cbx_屏蔽安全门.Checked;
            Para_System.b启用数据记录 = cbx_启用数据记录.Checked;


            if (Para_System.n数据保存时间 != iin_数据保存时间.Value)
            {
                Form_Main.Instance().AddModifyRecord("工艺参数—n数据保存时间", Para_System.n数据保存时间.ToString(), iin_数据保存时间.Value.ToString());
            }
            if (Para_System.n图片保存时间 != iin_图片保存时间.Value)
            {
                Form_Main.Instance().AddModifyRecord("工艺参数—n图片保存时间", Para_System.n图片保存时间.ToString(), iin_图片保存时间.Value.ToString());
            }
            if (Para_System.strPath_保存日志路径 != txt_生产日志保存Path.Text)
            {
                Form_Main.Instance().AddModifyRecord("工艺参数—保存日志路径", Para_System.strPath_保存日志路径.ToString(), txt_生产日志保存Path.Text);
            }
            string str图像保存根路径 = Para_System.NormalizeImageSaveRootPath(txt_NG图像保存Path.Text);
            if (Para_System.strPath_保存NG图像路径 != str图像保存根路径)
            {
                Form_Main.Instance().AddModifyRecord("工艺参数—图像保存路径", Para_System.strPath_保存NG图像路径.ToString(), str图像保存根路径);
            }
            if (Para_System.n早班开始时间 != iin_早班开始时间.Value)
            {
                Form_Main.Instance().AddModifyRecord("工艺参数—n早班开始时间", Para_System.n早班开始时间.ToString(), iin_早班开始时间.Value.ToString());
            }
            if (Para_System.n晚班开始时间 != iin_晚班开始时间.Value)
            {
                Form_Main.Instance().AddModifyRecord("工艺参数—n晚班开始时间", Para_System.n晚班开始时间.ToString(), iin_晚班开始时间.Value.ToString());
            }
        
            Para_System.n图片保存时间 = iin_图片保存时间.Value;
            Para_System.n数据保存时间 = iin_数据保存时间.Value;
            Para_System.strPath_保存日志路径 = txt_生产日志保存Path.Text;
            Para_System.strPath_保存NG图像路径 = str图像保存根路径;

            Para_System.n早班开始时间 = iin_早班开始时间.Value;
            Para_System.n晚班开始时间 = iin_晚班开始时间.Value;
            Logger.GetInstance().UpdateBaseDirectory(Para_System.strPath_保存日志路径);



        }
        public void ShowParaToUI()
        {
            try
            {
                ShowParaToDataGrid();

                cbx_屏蔽蜂鸣器.Checked = Para_System.b屏蔽蜂鸣器;
                cbx_屏蔽安全门.Checked = Para_System.b屏蔽安全门;
                cbx_启用数据记录.Checked = Para_System.b启用数据记录;

                iin_图片保存时间.Value = Para_System.n图片保存时间;
                iin_数据保存时间.Value = Para_System.n数据保存时间;
                txt_生产日志保存Path.Text = Para_System.strPath_保存日志路径;
                //===== 2026-12-27 修改：显示时也按根路径规范化（旧行保留在下面注释里）=====
                txt_NG图像保存Path.Text = Para_System.NormalizeImageSaveRootPath(Para_System.strPath_保存NG图像路径);

                iin_早班开始时间.Value = Para_System.n早班开始时间;
                iin_晚班开始时间.Value = Para_System.n晚班开始时间;


                cbx_启用扫码枪功能.Checked = Para_System.bUseScaneCheck;

                cbx_屏蔽上相机检测结果.Checked = Para_System.b屏蔽上相机;
                cbx_屏蔽下相机检测结果.Checked = Para_System.b屏蔽下相机;

                cbx_A3涂脂视觉引导.Checked = Para_System.bUseA3ImagAlign;

                cbx_启用测高.Checked = Para_System.bUseMeasureHigh;

                cbx_启用下方二次拍照.Checked = Para_System.bUseSencondPhoto;
            }
            catch
            {

            }
        }
        public void GetParaFromDataGrid()
        {

            Form_Main.Instance().AddModifyRecord("工艺参数—气缸到位检测报警超时", Para_DelayTime.CylInposCheckAlarmOverTime, dgv_SystemPara.Rows[0].Cells[2].Value);
            Form_Main.Instance().AddModifyRecord("工艺参数—真空检测报警超时", Para_DelayTime.AirCheckAlarmOverTime, dgv_SystemPara.Rows[1].Cells[2].Value);
            Form_Main.Instance().AddModifyRecord("工艺参数—料仓安全门打开时间超时", Para_DelayTime.SiloSafeDooOpenAlarmOverTime, dgv_SystemPara.Rows[2].Cells[2].Value);
            Form_Main.Instance().AddModifyRecord("工艺参数—自动运行异常停止超时报警", Para_DelayTime.AutoRunStopAbnormalOverTime, dgv_SystemPara.Rows[3].Cells[2].Value);
            Form_Main.Instance().AddModifyRecord("工艺参数—抛料时间", Para_DelayTime.ThrowMatDelayTime, dgv_SystemPara.Rows[4].Cells[2].Value);
            Form_Main.Instance().AddModifyRecord("工艺参数—拍照连续NG上限", Para_System.PhotoContinueNGLimit, dgv_SystemPara.Rows[5].Cells[2].Value);

            Form_Main.Instance().AddModifyRecord("工艺参数—上方相机拍照前延时", Para_DelayTime.TipUpPhotoDelayTime, dgv_SystemPara.Rows[6].Cells[2].Value);
            Form_Main.Instance().AddModifyRecord("工艺参数—气缸动作延时", Para_DelayTime.CylDelayTime, dgv_SystemPara.Rows[8].Cells[2].Value);
            Form_Main.Instance().AddModifyRecord("工艺参数—i上方相机定位NG次数", Para_System.i上方相机定位NG次数,Convert.ToInt32(dgv_SystemPara.Rows[10].Cells[2].Value));
            Form_Main.Instance().AddModifyRecord("工艺参数—i下方相机定位NG次数", Para_System.i下方相机定位NG次数, Convert.ToInt32(dgv_SystemPara.Rows[11].Cells[2].Value));



            Para_DelayTime.CylInposCheckAlarmOverTime = (double)dgv_SystemPara.Rows[0].Cells[2].Value;
            Para_DelayTime.AirCheckAlarmOverTime = (double)dgv_SystemPara.Rows[1].Cells[2].Value;
            Para_DelayTime.SiloSafeDooOpenAlarmOverTime = (double)dgv_SystemPara.Rows[2].Cells[2].Value;
            Para_DelayTime.AutoRunStopAbnormalOverTime = (double)dgv_SystemPara.Rows[3].Cells[2].Value;


            Para_DelayTime.ThrowMatDelayTime = (double)dgv_SystemPara.Rows[4].Cells[2].Value;
            Para_System.PhotoContinueNGLimit = Convert.ToInt32(dgv_SystemPara.Rows[5].Cells[2].Value);
           
            Para_DelayTime.TipUpPhotoDelayTime = (double)dgv_SystemPara.Rows[6].Cells[2].Value;
            Para_DelayTime.AxisZInTarPosDelayTime = (double)dgv_SystemPara.Rows[7].Cells[2].Value;
            Para_DelayTime.CylDelayTime = (double)dgv_SystemPara.Rows[8].Cells[2].Value;
            Para_DelayTime.吸真空DelayTime= (double)dgv_SystemPara.Rows[9].Cells[2].Value;
            Para_System.i上方相机定位NG次数 = Convert.ToInt32(dgv_SystemPara.Rows[10].Cells[2].Value);
            Para_System.i下方相机定位NG次数 = Convert.ToInt32(dgv_SystemPara.Rows[11].Cells[2].Value);
            Para_DelayTime.TipDownPhotoDelayTime = (double)dgv_SystemPara.Rows[12].Cells[2].Value;

        }
        public bool ShowParaToDataGrid()
        {
            try
            {
                dgv_SystemPara.Rows[0].Cells[2].Value = Para_DelayTime.CylInposCheckAlarmOverTime;
                dgv_SystemPara.Rows[1].Cells[2].Value = Para_DelayTime.AirCheckAlarmOverTime;
                dgv_SystemPara.Rows[2].Cells[2].Value = Para_DelayTime.SiloSafeDooOpenAlarmOverTime;

         

                dgv_SystemPara.Rows[3].Cells[2].Value = Para_DelayTime.AutoRunStopAbnormalOverTime;

                dgv_SystemPara.Rows[4].Cells[2].Value = Para_DelayTime.ThrowMatDelayTime;

                dgv_SystemPara.Rows[5].Cells[2].Value = Para_System.PhotoContinueNGLimit;

                dgv_SystemPara.Rows[6].Cells[2].Value = Para_DelayTime.TipUpPhotoDelayTime;

                dgv_SystemPara.Rows[7].Cells[2].Value = Para_DelayTime.AxisZInTarPosDelayTime;

                dgv_SystemPara.Rows[8].Cells[2].Value = Para_DelayTime.CylDelayTime;

                dgv_SystemPara.Rows[9].Cells[2].Value = Para_DelayTime.吸真空DelayTime;

                dgv_SystemPara.Rows[10].Cells[2].Value = Para_System.i上方相机定位NG次数;

                dgv_SystemPara.Rows[11].Cells[2].Value = Para_System.i下方相机定位NG次数;

                dgv_SystemPara.Rows[12].Cells[2].Value = Para_DelayTime.TipDownPhotoDelayTime;
                

            }
            catch (Exception err)
            {
                return false;
            }
            return true;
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
                this.GetParaFromUI();
                Para_DelayTime.WritePara(CPath.StationParaFilePath);
                Para_System.WritePara(CPath.StationParaFilePath);
                C_MessageBoxTimeOut.Show("参数保存成功", "提示", 700);
            }
            catch(Exception ex)
            {
                Form_Main.Instance().ShowMessage("参数保存失败catch！");
            }
        }

        private void cbx_空运行_CheckedChanged(object sender, EventArgs e)
        {
            Para_System.bSimulaiton = cbx_空运行.Checked;
        }
  

     
        private void cbx_启用报警日志保存_CheckedChanged(object sender, EventArgs e)
        {
            //Para_System.b启用报警日志保存 = cbx_启用报警日志保存.Checked;
        }

        private void cbx_启用数据记录_CheckedChanged(object sender, EventArgs e)
        {
            //Para_System.b屏蔽吸嘴真空判断 = cbx_屏蔽吸嘴真空检测.Checked;
        }

        private void cbx_屏蔽吸嘴真空检测_CheckedChanged(object sender, EventArgs e)
        {
            //Para_System.b屏蔽吸嘴真空判断 = cbx_屏蔽吸嘴真空检测.Checked;
        }
        private void cbx_屏蔽安全门_CheckedChanged(object sender, EventArgs e)
        {
            Para_System.b屏蔽安全门 = cbx_屏蔽安全门.Checked;
        }
        private void cbx_屏蔽蜂鸣器_CheckedChanged(object sender, EventArgs e)
        {
            Para_System.b屏蔽蜂鸣器 = cbx_屏蔽蜂鸣器.Checked;
        }

        private void btn_生产日志保存路径_Click(object sender, EventArgs e)
        {
            string strPath = "";
            if (OpenFolder(out strPath))
            {
                txt_生产日志保存Path.Text = strPath;
            }
        }
        private void btn_选择NG图像保存路径_Click(object sender, EventArgs e)
        {
            string strPath = "";
            if (OpenFolder(out strPath))
            {
                txt_NG图像保存Path.Text = strPath;
             }
        }
        public bool OpenFolder(out string strPath)
        {
            string sPath = "";
            FolderBrowserDialog folder = new FolderBrowserDialog();
            folder.Description = "选择文件所在文件夹目录";     //定义在对话框上显示的文本

            if (folder.ShowDialog() == DialogResult.OK)
            {
                strPath = folder.SelectedPath;
                return true;
            }
            else
            {
                strPath = "";
                return false;
            }
        }
    

        private void cbx_启用OK图像保存_CheckedChanged(object sender, EventArgs e)
        {
            Para_System.bOkImageSaveFlag = cbx_启用OK图像保存.Checked;
        }

        private void cbx_启用NG图像保存_CheckedChanged(object sender, EventArgs e)
        {
            Para_System.bNgImageSaveFlag = cbx_启用NG图像保存.Checked;
        }

        private void cbx_屏蔽上相机检测结果_CheckedChanged(object sender, EventArgs e)
        {
            Para_System.b屏蔽上相机 = cbx_屏蔽上相机检测结果.Checked;
        }

        private void cbx_屏蔽下相机检测结果_CheckedChanged(object sender, EventArgs e)
        {
            Para_System.b屏蔽下相机 = cbx_屏蔽下相机检测结果.Checked;
        }

        private void cbx_UseManualFeed_CheckedChanged(object sender, EventArgs e)
        {
            if (cbx_UseManualFeed.Checked == false)
            {
                Memory.SingleMatFeedDone = false;
            }

            Para_System.bManualSingleFeed = cbx_UseManualFeed.Checked;
            if (Para_System.bManualSingleFeed)
            {

                Memory.UpPlateHaveMat[0] = true;
                Memory.UpPlateHaveMat[1] = true;
                Memory.UpPlateHaveMat[2] = true;
                Memory.UpPlateHaveMat[3] = true;

                Memory.UpPlateHaveWorkDone[0] = false;
                Memory.UpPlateHaveWorkDone[1] = false;
                Memory.UpPlateHaveWorkDone[2] = false;
                Memory.UpPlateHaveWorkDone[3] = false;
            }


        }

     

        private void cbx_启用扫码枪功能_CheckedChanged(object sender, EventArgs e)
        {
            Para_System.bUseScaneCheck = cbx_启用扫码枪功能.Checked;
        }

        private void cbx_A3涂脂视觉引导_CheckedChanged(object sender, EventArgs e)
        {
            Para_System.bUseA3ImagAlign = cbx_A3涂脂视觉引导.Checked;
        }

        private void cbx_启用测高_CheckedChanged(object sender, EventArgs e)
        {
            Para_System.bUseMeasureHigh = cbx_启用测高.Checked;
        }

        private void cbx_启用下方二次拍照_CheckedChanged(object sender, EventArgs e)
        {
            Para_System.bUseSencondPhoto = cbx_启用下方二次拍照.Checked;
        }
    }
}
