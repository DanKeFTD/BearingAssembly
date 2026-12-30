using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using System.IO;
using Tool;

namespace AttachMachine
{
    public partial class Form_Product : DevComponents.DotNetBar.Metro.MetroForm
    {
        public int ProjectSelectIndex = 0;
        public Form_Product()
        {
            InitializeComponent();
        }

        //窗口加载
        private void Form_Product_Load(object sender, EventArgs e)
        {
            if (Directory.Exists(Application.StartupPath + "\\ProductParameter") == false)
            {
                Directory.CreateDirectory(Application.StartupPath + "\\ProductParameter");
            }
            ProjectLB.Items.Clear();

            DirectoryInfo folder = new DirectoryInfo(Application.StartupPath + "\\ProductParameter");
            foreach (DirectoryInfo productfolder in folder.GetDirectories())
            {
                string productName = productfolder.Name;
                ProjectLB.Items.Add(productName);
            }


            if (User.UserLevel == (int)User.UserLevelEnum.Operator)
            {
          
                NewBT.Enabled = false;
                DeleBT.Enabled = false;
            }
            else if (User.UserLevel == (int)User.UserLevelEnum.EquipEngineer || User.UserLevel == (int)User.UserLevelEnum.Manager)
            {
                if (CPath.ProductFolderPath != null && CPath.ProductFolderPath != "")
                {
                    NewBT.Enabled = true;
                    DeleBT.Enabled = true;
                    //SaveBT.Enabled = true;
                }
                else
                {
                    NewBT.Enabled = false;
                    DeleBT.Enabled = false;
                    //SaveBT.Enabled = false;
                }
            }
            ProjectLB.SelectedIndex = -1;
            this.ResumeLayout();
            this.Refresh();
        }
  
        //打开/加载
        private void OpenBT_Click(object sender, EventArgs e)
        {
            if (ProjectLB.SelectedIndex<0)
            {
                this.ShowMessage("请选择要加载的产品参数！");
                return;
            }
            try
            {
                CPath.ProductName = ProjectLB.SelectedItem.ToString();
                CPath.ProductFolderPath = Application.StartupPath + "\\ProductParameter\\" + CPath.ProductName;
                if (Directory.Exists(CPath.ProductFolderPath) == true)
                {
                    //2---轴参数文件路径
                    CPath.AxisParaFilePath = CPath.ProductFolderPath + "\\AxisPara.ini";
                    //2---运动参数文件路径
                    CPath.StationParaFilePath = CPath.ProductFolderPath + "\\StationPara.ini";
                    //2---生产数据路径
                    CPath.ProductionDataPath = CPath.ProductFolderPath + "\\ProductionData.ini";
                 
                    //2--旋转中心路径
                    CPath.RoateParaFilePath = CPath.ProductFolderPath + "\\RotatePara\\";

                    CPath.TrayParaFolderPath = Path.Combine(CPath.ProductFolderPath, "SiloTraySetPara");

                   // CPath.RobotMovePara = Path.Combine(CPath.ProductFolderPath, "RobotPara.ini");

                    CPath.VisionParaFolderPath = Path.Combine(CPath.ProductFolderPath, "VisionPara");

                    bool bRet = MainData.ReadProductParamFromFile();
                    Form_Main.Instance().ShowProductParameter();
                    if (bRet == false)
                    {
                        //===== 2026-12-27 修改：已有 Logger.GetInstance().Error 输出同一日志，旧 UpdateProductLog 调用注释停用（旧代码保留在下面注释里）=====
                        //Form_Main.Instance().UpdateProductLog("产品参数读取失败！");
                        Logger.GetInstance().Error("产品(项目)参数读取失败！");
                        CPath.LastProductName = CPath.ProductName;
                        IniOperate.Write("LastProduct", "LastProductName", CPath.LastProductName.ToString(), Application.StartupPath + "\\MachineParameter" + "\\LastProduct.ini");
                        this.ShowMessage("产品参数打开失败！");
                        this.Close();
                    }
                    else
                    {
                        //打开项目文件成功，才能整机自动运行
                        Form_Main.Instance().EnableOpeButton(start: false, pause: false, stop: false, home: true);
                        //===== 2026-12-27 修改：已有 Logger.GetInstance().Info 输出同一日志，旧 UpdateProductLog 调用注释停用（旧代码保留在下面注释里）=====
                        //Form_Main.Instance().UpdateProductLog("产品参数读取成功！");
                        Logger.GetInstance().Info("产品(项目)参数读取成功！");
                        CPath.LastProductName = CPath.ProductName;
                        IniOperate.Write("LastProduct", "LastProductName", CPath.LastProductName.ToString(), Application.StartupPath + "\\MachineParameter"+"\\LastProduct.ini");
                        this.ShowMessage("产品参数打开成功！");
                        this.Close();
                    }     
                }
                else
                {
                    this.ShowMessage("产品参数文件夹 不存在，无法打开！");
                    this.Close();
                }
            }
            catch
            {
                this.ShowMessage("产品参数文件打开出错catch！");
                this.Close();
            }
        }

        //新建项目文件
        private void NewBT_Click(object sender, EventArgs e)
        {
            //如果没有文件夹，就创建ProgramPrameter文件夹
            if (Directory.Exists(Application.StartupPath + "\\ProductParameter") == false)
            {
                this.ShowMessage("产品文件夹丢失，请联系管理员处理！");
                return;
            }
            if (NewFileNameTB.Text == "")
            {
                this.ShowMessage("产品名称为空，无法创建新产品！");
                return;
            }
            //确保当前已经有加载好的文件
            if (CPath.ProductName == "")
            {
                this.ShowMessage("请先加载一个有效的项目文件，然后在此基础上进行新建！");
                return;
            }
            //临时文件名称
            string strSelectProductName = NewFileNameTB.Text;
            string strSelectProductFolderPath = Application.StartupPath + "\\ProductParameter\\" + strSelectProductName;
            if (Directory.Exists(strSelectProductFolderPath))
            {
                this.ShowMessage("此产品已经存在，请更改新产品名称！");
                return;
            }
            try
            {
                //Copy当前已经加载的产品文件
                string strSourceFolderPath = Application.StartupPath + "\\ProductParameter\\" + CPath.ProductName;
                bool bRet = CopyFolder(strSourceFolderPath, strSelectProductFolderPath);

                if(bRet == true)
                {
                    //赋值给全局变量
                    CPath.ProductName = strSelectProductName;
                    CPath.ProductFolderPath = strSelectProductFolderPath;
                    //记录最近打开的项目
                    CPath.LastProductName = CPath.ProductName;
                    IniOperate.Write("LastProduct", "LastProductName", CPath.LastProductName.ToString(), Application.StartupPath + "\\MachineParameter" + "\\LastProduct.ini");
                    //更新列表框
                    ProjectLB.Items.Clear();
                    DirectoryInfo folder = new DirectoryInfo(Application.StartupPath + "\\ProductParameter");
                    foreach (DirectoryInfo productfolder in folder.GetDirectories())
                    {
                        string productName = productfolder.Name;
                        ProjectLB.Items.Add(productName);
                    }
                    ////2---轴参数文件路径
                    CPath.AxisParaFilePath = CPath.ProductFolderPath + "\\AxisPara.ini";    
                    ////2---运动参数文件路径
                    CPath.StationParaFilePath = CPath.ProductFolderPath + "\\StationPara.ini";
                    ////2---生产数据路径
                    CPath.ProductionDataPath = CPath.ProductFolderPath + "\\ProductionData.ini";
                    //2--旋转中心路径
                    CPath.RoateParaFilePath = CPath.ProductFolderPath + "\\RotatePara\\";

                    CPath.TrayParaFolderPath = Path.Combine(CPath.ProductFolderPath, "SiloTraySetPara");

                    //CPath.RobotMovePara = Path.Combine(CPath.ProductFolderPath, "RobotPara.ini");

                    CPath.VisionParaFolderPath = Path.Combine(CPath.ProductFolderPath, "VisionPara");
                    //不要读取模板数据，应该保存现有的数据（正确性更好）
                    //bool bRet1 = MainData.ReadProductParamFromFile();
                    //Form_Main.Instance().ShowProductParameter();
                    this.ShowMessage("新建产品成功!");
                }
                else
                {
                    this.ShowMessage("新建产品失败!");
                }
            }
            catch 
            {
                this.ShowMessage("新建产品失败catch!");
            }
        }

        //删除
        private void DeleBT_Click(object sender, EventArgs e)
        {
            string strSelectProductName = ProjectLB.SelectedItem.ToString();
            if (strSelectProductName == "")
            {
                ShowMessage("请选择需要删除的产品！");
                return;
            }
            if (strSelectProductName == CPath.ProductName)
            {
                ShowMessage("不允许删除当前加载的产品！");
                return;
            }
            if (strSelectProductName == "产品模板")
            {
                ShowMessage("不允许删除产品模板！");
                return;
            }
            try
            {
                //删除选中product文件夹
                string strProjectModelFolderPath = Application.StartupPath + "\\ProductParameter\\" + strSelectProductName;
                if (Directory.Exists(strProjectModelFolderPath))
                {
                    Directory.Delete(strProjectModelFolderPath,true);
                }

                //更新列表框
                ProjectLB.Items.Clear();
                DirectoryInfo folder = new DirectoryInfo(Application.StartupPath + "\\ProductParameter");
                foreach (DirectoryInfo productfolder in folder.GetDirectories())
                {
                    string productName = productfolder.Name;
                    ProjectLB.Items.Add(productName);
                }
                ShowMessage("已成功删除选中的产品文件！");
            }
            catch
            {
                ShowMessage("删除产品文件失败catch！");
            }
        }

        public bool CopyFolder(string srcFolderPath,string destFolderPath)
        {
            try
            {
                if(System.IO.Directory.Exists(destFolderPath) ==false)
                {
                    System.IO.Directory.CreateDirectory(destFolderPath);
                }
                //得到原根目录下的所有文件
                string[] Files = System.IO.Directory.GetFiles(srcFolderPath);
                foreach(string file in Files)
                {
                    string name = System.IO.Path.GetFileName(file);
                    string dest = System.IO.Path.Combine(destFolderPath, name);
                    File.Copy(file, dest);
                }
                //得到原根目录下的所有文件夹
                string[] Folders = System.IO.Directory.GetDirectories(srcFolderPath);
                foreach (string folder in Folders)
                {
                    string name = System.IO.Path.GetFileName(folder);
                    string dest = System.IO.Path.Combine(destFolderPath, name);
                    CopyFolder(folder, dest);   //构建目标路径，递归复制文件
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void ShowMessage(string strMessage)
        {
            try
            {
                MessageBox.Show(strMessage, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1/*, MessageBoxOptions.ServiceNotification*/);
            }
            catch
            { 

            }
        }
    }
}