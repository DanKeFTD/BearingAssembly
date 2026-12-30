using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MotionCardDll.YK;
using MyControl;
using ViewWindow.Model;
using HalconDotNet;
using AttachMachine.HardWare;
using VisionTool;
using DevComponents.DotNetBar.Controls;

namespace AttachMachine
{
    public partial class Form_Tray盘参数 : DevComponents.DotNetBar.Metro.MetroForm
    {

        //单元内部行列数
        private int RowSingleUnit = 4;
        private int ColSingleUnit = 3;
        //Map类型
        private LFMapUserControl.StartPointType StartPointType = new LFMapUserControl.StartPointType();
        private LFMapUserControl.CirlceType CirlceType = new LFMapUserControl.CirlceType();
        private LFMapUserControl.DislocationType DislocationType = new LFMapUserControl.DislocationType();

        private short NumberIndex = 0;   //序号
        private short ParaIndex = 1;     //参数名称
        private short ValueIndex = 2;    //参数值


        private const int NumberIndex1= 0;
        private const int RemarkIndex = 1;  // 备注

        private const int RowIndex = 2;
        private const int ColIndex = 3;

        private const int XIndex = 4;
        private const int YIndex = 5;
        private const int ZIndex = 6;


        public int WorkStation = -1;   //工位选择
        public static TrayPara LocalTray;

        public TraySetPara TrayPara;
        private CameraHK Cam;
        public YKAxis AxisX;
        public YKAxis AxisY;
        public YKAxis AxisZ;

        public HWndCtrl HWC;
        public HWindow HW;


        public YKAxis AxisX2;
        public YKAxis AxisY2;
        public YKAxis AxisZ2;


        // 注入的配置提供器（依赖抽象而非具体实现）
        private readonly IWorkstationConfigProvider _configProvider;
        // ========== 关键修改1：新增有参构造函数（实现DI注入） ==========
        public Form_Tray盘参数(IWorkstationConfigProvider configProvider)
        {
            InitializeComponent();
            // 接收注入的配置提供器
            _configProvider = configProvider;
            // 初始化表格
            InitGrid();

            cob_TrayListSelect.Items.Clear();
            for (int i = 0; i < MotPara.TrayParaArry.Length; i++)
            {
                cob_TrayListSelect.Items.Add($"{MotPara.TrayParaArry[i].MatName}");
            }


            //InitialGridUpPhoto();
            HWC = this.hWindow_Final1.viewWindow._hWndCtrl;
            HW = this.hWindow_Final1.hWindowControl.HalconWindow;
            MainData.UserLogSetForm += UseLevelSetForm;
        }
        // ========== 兼容WinForm无参构造（静态工厂方法推荐） ==========
        // 方式1：无参构造（默认使用默认配置提供器，兼容原有调用方式）
        public Form_Tray盘参数() : this(new DefaultWorkstationConfigProvider())
        {
        }

        // 方式2：静态工厂方法（推荐，明确注入依赖）
        //public static Form_Tray盘参数 Create()
        //{
        //    return new Form_Tray盘参数(new DefaultWorkstationConfigProvider());
        //}

        public void UseLevelSetForm(int UserLevel)
        {
             if (UserLevel == (int)User.UserLevelEnum.EquipEngineer || UserLevel == (int)User.UserLevelEnum.Manager)
            {
                this.Enabled = true;
            }
            else
            {
                this.Enabled = false;
            }
        }
        private void cob_TrayListSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cob_TrayListSelect.SelectedIndex >= 0)
            {
                WorkStation = cob_TrayListSelect.SelectedIndex;
            }
            // ========== 关键修改2：替换硬编码switch-case ==========
            // 从配置提供器获取当前工位的配置
            IWorkstationConfig config = _configProvider.GetConfig(WorkStation);
            if (config != null)
            {
                // 赋值（原switch-case的逻辑全部移到配置类中）
                LocalTray = config._TrayPara;
                TrayPara = config._TrayPara.FeedTray;
                Cam = config.Cam;
                AxisX = config.AxisX;
                AxisY = config.AxisY;
                AxisZ = config.AxisZ;

                if (WorkStation == 2 || WorkStation == 3)
                {
                    AxisX2= MainData.RightCarryX;
                    AxisY2 =MainData.RightCarryY;
                    AxisZ2 = MainData.RightCarryZ1;
                }
            }
            if (cob_TrayListSelect.SelectedIndex >= 0)
            {
         
                ShowParaToUI();
                ShowCameraIsConnect();
            }

        }

        private void Form_Tray盘参数_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.WhiteSmoke;
        }

        private void cbx_排列方式可编辑_CheckedChanged(object sender, EventArgs e)
        {
            groupPanel2.Enabled = cbx_排列方式可编辑.Checked;
        }

        private void cbx_循环方式可编辑_CheckedChanged(object sender, EventArgs e)
        {
            groupPanel3.Enabled = cbx_循环方式可编辑.Checked;
        }

        private void btn_Confirm_Click(object sender, EventArgs e)
        {

            if (WorkStation == -1)
            {
                Form_Main.Instance().ShowMessage("请选择工位", 0);
                return;
            }
            RowSingleUnit = iin_MatRowNo.Value;
            ColSingleUnit = iin_MatColNo.Value;

            if (rbtn_左上角.Checked)
            {
                StartPointType = LFMapUserControl.StartPointType.LeftTop;
            }
            else if (rbtn_右上角.Checked)
            {
                StartPointType = LFMapUserControl.StartPointType.RightTop;
            }
            else if (rbtn_左下角.Checked)
            {
                StartPointType = LFMapUserControl.StartPointType.LeftBottom;
            }
            else if (rbtn_右下角.Checked)
            {
                StartPointType = LFMapUserControl.StartPointType.RightBottom;
            }
            if (rbtn_左右不循环.Checked)
            {
                CirlceType = LFMapUserControl.CirlceType.LeftToRight;
            }
            else if (rbtn_左右循环.Checked)
            {
                CirlceType = LFMapUserControl.CirlceType.LeftToRightCircle;
            }
            else if (rbtn_上下不循环.Checked)
            {
                CirlceType = LFMapUserControl.CirlceType.UpToDown;
            }
            else if (rbtn_上下循环.Checked)
            {
                CirlceType = LFMapUserControl.CirlceType.UpToDownCircle;
            }

            if (rbtn_None.Checked)
            {
                DislocationType = LFMapUserControl.DislocationType.None;
            }
            else if (rbtn_Left.Checked)
            {
                DislocationType = LFMapUserControl.DislocationType.Left;
            }
            else if (rbtn_Right.Checked)
            {
                DislocationType = LFMapUserControl.DislocationType.Right;
            }
            else if (rbtn_上错位.Checked)
            {
                DislocationType = LFMapUserControl.DislocationType.Up;
            }
            else if (rbtn_下错位.Checked)
            {
                DislocationType = LFMapUserControl.DislocationType.Down;
            }
            if (TrayPara == null)
            {
                return;
            }
            //传递全局变量
            TrayPara.RowNo = RowSingleUnit;
            TrayPara.ColNo = ColSingleUnit;
            TrayPara.m_StartPointType = (int)StartPointType;
            TrayPara.m_CirlceType = (int)CirlceType;
            TrayPara.m_DislocationType = (int)DislocationType;
            dwg_Tray盘参数.Rows[0].Cells[ValueIndex].Value = TrayPara.RowNo;
            dwg_Tray盘参数.Rows[1].Cells[ValueIndex].Value = TrayPara.ColNo;
            dwg_Tray盘参数.Rows[2].Cells[ValueIndex].Value = TrayPara.m_StartPointType;
            dwg_Tray盘参数.Rows[3].Cells[ValueIndex].Value = TrayPara.m_CirlceType;
            dwg_Tray盘参数.Rows[4].Cells[ValueIndex].Value = TrayPara.m_DislocationType;

            //创建设置盘，并显示
            lfMapUserControl1.CreateLFMap(RowSingleUnit, ColSingleUnit, true, StartPointType, CirlceType, DislocationType);
            lfMapUserControl1.Show设置盘Color(TrayPara.Status设置盘);
            MainData.UpdateTrayStatue(WorkStation);
        }

        private void lfMapUserControl1_MouseClick(object sender, MouseEventArgs e)
        {
            if (CPath.ProductName == "")
            {
                Form_Main.Instance().ShowMessage("产品项目 未加载！");
                return;
            }
            RowSingleUnit = iin_MatRowNo.Value;
            ColSingleUnit = iin_MatColNo.Value;

            int SelectRow = -1;
            int SelectCol = -1;
            int Index = -1;
            Point SelectPoint = e.Location;
            Rectangle rec;
            lfMapUserControl1.FindSingleMat(SelectPoint, out SelectRow, out SelectCol, out Index, out rec);
            if (Index != -1)
            {
                if (TrayPara.Status设置盘[Index] == (int)LFMapUserControl.LFStatus.Init)
                {
                    //设置产品状态
                    TrayPara.Status设置盘[Index] = (int)LFMapUserControl.LFStatus.ManualNoMat;
                    //同时改变产品显示颜色
                    lfMapUserControl1.SetSingleMatColor(Index, LFMapUserControl.LFStatus.ManualNoMat);
                }
                else if (TrayPara.Status设置盘[Index] == (int)LFMapUserControl.LFStatus.ManualNoMat)
                {
                    //设置产品状态
                    TrayPara.Status设置盘[Index] = (int)LFMapUserControl.LFStatus.Init;
                    //同时改变产品显示颜色
                    lfMapUserControl1.SetSingleMatColor(Index, LFMapUserControl.LFStatus.Init);
                }
                this.Invalidate();
            }
        }

        public void ShowParaToUI()
        {
            try
            {

                ShowParaToDataGrid();

                InitialGridBaseCount();
                ShowPhotoParaDataGrid();
            
                lfMapUserControl1.CreateLFMap(TrayPara.RowNo, TrayPara.ColNo, true,
                                              (LFMapUserControl.StartPointType)TrayPara.m_StartPointType,
                                              (LFMapUserControl.CirlceType)TrayPara.m_CirlceType,
                                              (LFMapUserControl.DislocationType)TrayPara.m_DislocationType);

                lfMapUserControl1.Show设置盘Color(TrayPara.Status设置盘);

                iin_MatRowNo.Value = TrayPara.RowNo;
                iin_MatColNo.Value = TrayPara.ColNo;

                if (TrayPara.m_StartPointType == 1)
                {
                    rbtn_左上角.Checked = true;
                }
                else if (TrayPara.m_StartPointType == 2)
                {
                    rbtn_右上角.Checked = true;
                }
                else if (TrayPara.m_StartPointType == 3)
                {
                    rbtn_左下角.Checked = true;
                }
                else if (TrayPara.m_StartPointType == 4)
                {
                    rbtn_右下角.Checked = true;
                }


                if (TrayPara.m_CirlceType == 1)
                {
                    rbtn_左右不循环.Checked = true;
                }
                else if (TrayPara.m_CirlceType == 2)
                {
                    rbtn_左右循环.Checked = true;
                }
                else if (TrayPara.m_CirlceType == 3)
                {
                    rbtn_上下不循环.Checked = true;
                }
                else if (TrayPara.m_CirlceType == 4)
                {
                    rbtn_上下循环.Checked = true;
                }

                if (TrayPara.m_DislocationType == 0)
                {
                    rbtn_None.Checked = true;
                }
                else if (TrayPara.m_DislocationType == 1)
                {
                    rbtn_Left.Checked = true;
                }
                else if (TrayPara.m_DislocationType == 2)
                {
                    rbtn_Right.Checked = true;
                }
                else if (TrayPara.m_DislocationType == 3)
                {
                    rbtn_上错位.Checked = true;
                }
                else if (TrayPara.m_DislocationType == 4)
                {
                    rbtn_下错位.Checked = true;
                }
            }
            catch (Exception ex)
            {

            }
        }

        public void GetParaFromUI()
        {
            GetParaFromDataGrid();
            GetPhotoParaDataGrid();
        }

        public void InitGrid()
        {
            try
            {
                //新增一行
                dwg_Tray盘参数.Rows.Add(16);
                for (int i = 0; i <= dwg_Tray盘参数.Rows.Count-1; i++)
                {
                    dwg_Tray盘参数.Rows[i].Cells[NumberIndex].Value = i + 1;
                }
                for (int i = 0; i <= 4; i++)
                {
                    for (int j = 0; j <= 2; j++)
                    {
                        dwg_Tray盘参数.Rows[i].Cells[j].Style.BackColor = Color.Orange;
                    }
                }
                //行列，排列方式等数据不可在表格中直接修改
                dwg_Tray盘参数.Rows[0].Cells[2].ReadOnly = true;
                dwg_Tray盘参数.Rows[1].Cells[2].ReadOnly = true;
                dwg_Tray盘参数.Rows[2].Cells[2].ReadOnly = true; 
                dwg_Tray盘参数.Rows[3].Cells[2].ReadOnly = true;
                dwg_Tray盘参数.Rows[4].Cells[2].ReadOnly = true;

                dwg_Tray盘参数.Rows[0].Cells[ParaIndex].Value = "Tray盘内料的行数";
                dwg_Tray盘参数.Rows[1].Cells[ParaIndex].Value = "Tray盘内料的列数";
                dwg_Tray盘参数.Rows[2].Cells[ParaIndex].Value = "Tray盘内料的排列方式";
                dwg_Tray盘参数.Rows[3].Cells[ParaIndex].Value = "Tray盘内料的循环方式";
                dwg_Tray盘参数.Rows[4].Cells[ParaIndex].Value = "Tray盘内料的错位方式";

                dwg_Tray盘参数.Rows[5].Cells[ParaIndex].Value = "穴位行(Y方向)间距(mm)";
                dwg_Tray盘参数.Rows[6].Cells[ParaIndex].Value = "穴位列(X方向)间距(mm)";


                //dwg_Tray盘参数.Rows[7].Cells[ParaIndex].Value = "参考点的行坐标";
                //dwg_Tray盘参数.Rows[8].Cells[ParaIndex].Value = "参考点的列坐标";
                //dwg_Tray盘参数.Rows[9].Cells[ParaIndex].Value  = "Robot参考坐标X";
                //dwg_Tray盘参数.Rows[10].Cells[ParaIndex].Value = "Robot参考坐标Y";
                //dwg_Tray盘参数.Rows[11].Cells[ParaIndex].Value = "Robot参考坐标Z";
                //dwg_Tray盘参数.Rows[12].Cells[ParaIndex].Value = "单元行数(取料有效)";
                //dwg_Tray盘参数.Rows[13].Cells[ParaIndex].Value = "单元行间距(取料有效)";
                //dwg_Tray盘参数.Rows[14].Cells[ParaIndex].Value = "单元列数(取料有效)";
                //dwg_Tray盘参数.Rows[15].Cells[ParaIndex].Value = "单元列间距(取料有效)";

                //初始化完成以后，不向用户显示添加行的选项
                dwg_Tray盘参数.AllowUserToAddRows = false;
                //不允许用户调整列的排列顺序
                this.dwg_Tray盘参数.AllowUserToOrderColumns = false;
                //不允许用户调整列的大小
                this.dwg_Tray盘参数.AllowUserToResizeColumns = false;
                //不允许用户调整行的大小
                this.dwg_Tray盘参数.AllowUserToResizeRows = false;
            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }
        public void GetParaFromDataGrid()
        {
            try
            {

                TrayPara.RowNo = Convert.ToInt32(dwg_Tray盘参数.Rows[0].Cells[ValueIndex].Value);
                TrayPara.ColNo = Convert.ToInt32(dwg_Tray盘参数.Rows[1].Cells[ValueIndex].Value);
                TrayPara.m_StartPointType = Convert.ToInt32(dwg_Tray盘参数.Rows[2].Cells[ValueIndex].Value);
                TrayPara.m_CirlceType = Convert.ToInt32(dwg_Tray盘参数.Rows[3].Cells[ValueIndex].Value);
                TrayPara.m_DislocationType = Convert.ToInt32(dwg_Tray盘参数.Rows[4].Cells[ValueIndex].Value);

                TrayPara.RowSpace = Convert.ToDouble(dwg_Tray盘参数.Rows[5].Cells[ValueIndex].Value);
                TrayPara.ColSpace = Convert.ToDouble(dwg_Tray盘参数.Rows[6].Cells[ValueIndex].Value);
                //TrayPara.RefProRowCoor = Convert.ToInt32(dwg_Tray盘参数.Rows[7].Cells[ValueIndex].Value);
                //TrayPara.RefProColCoor = Convert.ToInt32(dwg_Tray盘参数.Rows[8].Cells[ValueIndex].Value);

                //TrayPara.FirstPhotoX = Convert.ToDouble(dwg_Tray盘参数.Rows[9].Cells[ValueIndex].Value);
                //TrayPara.FirstPhotoY = Convert.ToDouble(dwg_Tray盘参数.Rows[10].Cells[ValueIndex].Value);
                //TrayPara.FirstPhotoZ = Convert.ToDouble(dwg_Tray盘参数.Rows[11].Cells[ValueIndex].Value);

                //TrayPara.UnintRowCount = Convert.ToInt32(dwg_Tray盘参数.Rows[12].Cells[ValueIndex].Value);
                //TrayPara.UintRowDis = Convert.ToDouble(dwg_Tray盘参数.Rows[13].Cells[ValueIndex].Value);
                //TrayPara.UnintColCount = Convert.ToInt32(dwg_Tray盘参数.Rows[14].Cells[ValueIndex].Value);
                //TrayPara.UnintColDis = Convert.ToDouble(dwg_Tray盘参数.Rows[15].Cells[ValueIndex].Value);

            }
            catch (Exception err)
            {
                MessageBox.Show(err.Message);
            }
        }
        public void ShowParaToDataGrid()
        {
            try
            {
                dwg_Tray盘参数.Rows[0].Cells[ValueIndex].Value = TrayPara.RowNo;
                dwg_Tray盘参数.Rows[1].Cells[ValueIndex].Value = TrayPara.ColNo;
                dwg_Tray盘参数.Rows[2].Cells[ValueIndex].Value = TrayPara.m_StartPointType;
                dwg_Tray盘参数.Rows[3].Cells[ValueIndex].Value = TrayPara.m_CirlceType;
                dwg_Tray盘参数.Rows[4].Cells[ValueIndex].Value = TrayPara.m_DislocationType;

                dwg_Tray盘参数.Rows[5].Cells[ValueIndex].Value = TrayPara.RowSpace;
                dwg_Tray盘参数.Rows[6].Cells[ValueIndex].Value = TrayPara.ColSpace;
                //dwg_Tray盘参数.Rows[7].Cells[ValueIndex].Value = TrayPara.RefProRowCoor;
                //dwg_Tray盘参数.Rows[8].Cells[ValueIndex].Value = TrayPara.RefProColCoor;

                //dwg_Tray盘参数.Rows[9].Cells[ValueIndex].Value = TrayPara.FirstPhotoX;
                //dwg_Tray盘参数.Rows[10].Cells[ValueIndex].Value = TrayPara.FirstPhotoY;
                //dwg_Tray盘参数.Rows[11].Cells[ValueIndex].Value = TrayPara.FirstPhotoZ;

                //dwg_Tray盘参数.Rows[12].Cells[ValueIndex].Value = TrayPara.UnintRowCount;
                //dwg_Tray盘参数.Rows[13].Cells[ValueIndex].Value = TrayPara.UintRowDis;
                //dwg_Tray盘参数.Rows[14].Cells[ValueIndex].Value = TrayPara.UnintColCount;
                //dwg_Tray盘参数.Rows[15].Cells[ValueIndex].Value = TrayPara.UnintColDis;
            }
            catch (Exception ex)
            {
            }
        }


        public void InitialGridBaseCount()
        {
            try
            {
                dgw_UpPhotoPos.Rows.Clear();
                //取料参数
                dgw_UpPhotoPos.Rows.Add(LocalTray.BasePosList.Count);
                for (int i = 0; i < LocalTray.BasePosList.Count; i++)
                {
                    dgw_UpPhotoPos.Rows[i].Cells[NumberIndex].Value = i + 1;
                    dgw_UpPhotoPos.Rows[i].Cells[RemarkIndex].Value = LocalTray.BasePosList[i].MatName;

                    dgw_UpPhotoPos.Rows[i].Cells[RowIndex].Value = LocalTray.BasePosList[i].TempRow;
                    dgw_UpPhotoPos.Rows[i].Cells[ColIndex].Value = LocalTray.BasePosList[i].TempCol;

                    dgw_UpPhotoPos.Rows[i].Cells[XIndex].Value = LocalTray.BasePosList[i].PosX;
                    dgw_UpPhotoPos.Rows[i].Cells[YIndex].Value = LocalTray.BasePosList[i].PosY;
                    dgw_UpPhotoPos.Rows[i].Cells[ZIndex].Value = LocalTray.BasePosList[i].PosZ;
                }
                dgw_UpPhotoPos.AllowUserToResizeColumns = false;
                dgw_UpPhotoPos.AllowUserToResizeRows = false;
                dgw_UpPhotoPos.AllowUserToOrderColumns = false;
                foreach (DataGridViewColumn col in dgw_UpPhotoPos.Columns)
                {
                    col.SortMode = DataGridViewColumnSortMode.NotSortable;
                }
            }
            catch (Exception ex)
            {


            }

        }


        public void GetPhotoParaDataGrid()
        {
            try
            {
                for (int i = 0; i <= LocalTray.BasePosList.Count; i++)
                {
                    LocalTray.BasePosList[i].TempRow = Convert.ToInt32(dgw_UpPhotoPos.Rows[i].Cells[RowIndex].Value);
                    LocalTray.BasePosList[i].TempCol = Convert.ToInt32(dgw_UpPhotoPos.Rows[i].Cells[ColIndex].Value);

                    LocalTray.BasePosList[i].PosX = Convert.ToDouble(dgw_UpPhotoPos.Rows[i].Cells[XIndex].Value);
                    LocalTray.BasePosList[i].PosY = Convert.ToDouble(dgw_UpPhotoPos.Rows[i].Cells[YIndex].Value);
                    LocalTray.BasePosList[i].PosZ = Convert.ToDouble(dgw_UpPhotoPos.Rows[i].Cells[ZIndex].Value);
                }
            }
            catch (Exception EX)
            {

            }
        }
        public void ShowPhotoParaDataGrid()
        {
            for (int i = 0; i < LocalTray.BasePosList.Count; i++)
            {
                dgw_UpPhotoPos.Rows[i].Cells[NumberIndex].Value = i + 1;
                dgw_UpPhotoPos.Rows[i].Cells[RemarkIndex].Value = LocalTray.BasePosList[i].MatName;

                dgw_UpPhotoPos.Rows[i].Cells[RowIndex].Value = LocalTray.BasePosList[i].TempRow;
                dgw_UpPhotoPos.Rows[i].Cells[ColIndex].Value = LocalTray.BasePosList[i].TempCol;
                dgw_UpPhotoPos.Rows[i].Cells[XIndex].Value = LocalTray.BasePosList[i].PosX;
                dgw_UpPhotoPos.Rows[i].Cells[YIndex].Value = LocalTray.BasePosList[i].PosY;
                dgw_UpPhotoPos.Rows[i].Cells[ZIndex].Value = LocalTray.BasePosList[i].PosZ;
            }
        }



        public void ShowException(Exception exception)
        {
            MessageBox.Show("Exception caught:\n" + exception.Message, "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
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
                if (WorkStation == -1)
                {
                    Form_Main.Instance().ShowMessage("请选择料仓再保存", 0);
                    return;
                }
                this.GetParaFromUI();

                if (Directory.Exists(CPath.TrayParaFolderPath) == false)//如果不存在就创建file文件夹
                {
                    Directory.CreateDirectory(CPath.TrayParaFolderPath);
                }
                //TrayPara.WritePara(CPath.TrayParaFolderPath);
                LocalTray.WritePara(CPath.TrayParaFolderPath);
                
                C_MessageBoxTimeOut.Show("参数保存成功", "提示", 600);
            }
            catch
            {
                Form_Main.Instance().ShowMessage("参数保存失败catch！");
            }
        }

        #region 相机操作
        private static readonly object CamDispLoc = new object();
        private void btn_OneShot_Click(object sender, EventArgs e)
        {
            if (Cam == null || !Cam.m_IsOpen)
            {
                return;
            }
            try
            {
                Cam.采图开始时间 = TimeDelay.GetCurrentTimeMsStatic();
                Cam.m_bGetImgFinish = false;
                Cam.StopGrab();
                Cam.SetTrigerMode(1);   //软件触发模式
                Cam.StartGrab();
                Cam.SoftTrigger();
                btn_ContinueGrap.Checked = false;
                bool bFlag = true;
                Task.Run(() =>
                {
                    while (bFlag)
                    {
                        if (Cam.m_bGetImgFinish)
                        {

                            bFlag = false;
                            Cam.m_bGetImgFinish = false;
                            lock (CamDispLoc)
                            {
                                this.hWindow_Final1.HobjectToHimage(Cam.m_BeforeImg);
                                HW.SetColor("red");
                                if (Cam.ImgWidth >= Cam.ImgHeight)
                                {
                                    HW.DispCross(Cam.ImgHeight / 2, Cam.ImgWidth / 2, Cam.ImgWidth, 0);
                                }
                                else if (Cam.ImgWidth < Cam.ImgHeight)
                                {
                                    HW.DispCross(Cam.ImgHeight / 2, Cam.ImgWidth / 2, Cam.ImgHeight, 0);
                                }

                            }


                        }
                    }
                });
            }
            catch
            {
                btn_OneShot.Enabled = true ;
                Form_Main.Instance().ShowMessage("相机控制错误catch！");
            }
        }

        private void btn_ContinueGrap_Click(object sender, EventArgs e)
        {
            if (Cam == null || !Cam.m_IsOpen)
            {
                return;
            }

            try
            {
                if (Cam.GetTrigerMode() != (int)TriggerModeEnum.Continuous)
                {
                    Cam.StopGrab();
                    Cam.SetTrigerMode(0);  //连续模式
                    Cam.StartGrab();
                    btn_ContinueGrap.Checked = true;

                    timer1.Interval = 10;
                    timer1.Start();
                }
                else
                {
                    Cam.StopGrab();
                    Cam.SetTrigerMode(1);  //触发模式
                    Cam.StartGrab();
                    btn_ContinueGrap.Checked = false;

                    timer1.Stop();
                }
            }
            catch
            {
                Form_Main.Instance().ShowMessage("相机控制错误catch！");
            }
        }

        private void btn_NoneImage_Click(object sender, EventArgs e)
        {
            if (Cam == null)
            {
                return;
            }
            if (Cam.m_CamImg.Key == IntPtr.Zero)
            {
                return;
            }
            try
            {
                HWC.addIconicVar(Cam.m_CamImg);
                //HWC.setViewState(HWndCtrl.MODE_VIEW_NONE);

                HWC.resetAll();
                HWC.repaint();

                //HWC.GetHWC().HalconWindow.SetLineStyle(new HTuple());   //恢复显示线型 
                ////HW.SetLineStyle(new HTuple());   //恢复显示线型 

                //btn_MoveImage.Checked = false;
                //btn_ScaleImage.Checked = false;
            }
            catch { }
        }

        private void btn_MoveImage_Click(object sender, EventArgs e)
        {
            //if (Cam.m_CamImg.Key == IntPtr.Zero)
            //{
            //    return;
            //}
            //try
            //{
            //    HWC.addIconicVar(Cam.m_CamImg);
            //    //HWC.setViewState(HWndCtrl.MODE_VIEW_MOVE);

            //    btn_MoveImage.Checked = true;
            //    btn_ScaleImage.Checked = false;
            //}
            //catch { }
        }

        private void btn_ScaleImage_Click(object sender, EventArgs e)
        {
            //if (Cam.m_CamImg.Key == IntPtr.Zero)
            //{
            //    return;
            //}
            //try
            //{
            //    HWC.addIconicVar(Cam.m_CamImg);
            //    //HWC.setViewState(HWndCtrl.MODE_VIEW_ZOOM);

            //    //HWC.setViewState(HWndCtrl.MODE_VIEW_ZOOMWINDOW);

            //    btn_ScaleImage.Checked = true;
            //    btn_MoveImage.Checked = false;
            //}
            //catch { }
        }

        public void ShowCameraIsConnect()
        {
            if (Cam == null) return;
            //Cam
            if (ParaIndex < 0)
                return;
            //显示相机是否连上
            if (Cam.m_nCamID >= 0)
            {
                btn_OneShot.Enabled = true;
                btn_ContinueGrap.Enabled = true;
                sld_ExpTime.Enabled = true;
                iIn_ExpTime.Enabled = true;
                sld_Gain.Enabled = true;
                iIn_Gain.Enabled = true;

                //double ExpMax = 0, ExpMin = 0;
                //int nRet = Cam.GetExpourseTimeRange(out ExpMin, out ExpMax);
                //sld_ExpTime.Maximum = (int)ExpMax;
                //sld_ExpTime.Minimum = (int)ExpMin;
                //iIn_ExpTime.MaxValue = (int)ExpMax;
                //iIn_ExpTime.MinValue = (int)ExpMin;

                //double GainMax = 0, GainMin = 0;
                //nRet = Cam.GetGainRange(out GainMin, out GainMax);
                //sld_Gain.Maximum = (int)GainMax;
                //sld_Gain.Minimum = (int)GainMin;
                //iIn_Gain.MaxValue = (int)GainMax;
                //iIn_Gain.MinValue = (int)GainMin;

                sld_ExpTime.Maximum = 80000;
                sld_ExpTime.Minimum = 15;
                iIn_ExpTime.MaxValue = 80000;
                iIn_ExpTime.MinValue = 15;

                sld_Gain.Maximum = 30;
                sld_Gain.Minimum = 1;
                iIn_Gain.MaxValue = 30;
                iIn_Gain.MinValue = 1;

                double ExpTime;
                Cam.GetExpourseTime(out ExpTime);
                sld_ExpTime.Value = (int)ExpTime;
                iIn_ExpTime.Value = (int)ExpTime;

                double Gain;
                Cam.GetGain(out Gain);
                sld_Gain.Value = (int)Gain;
                iIn_Gain.Value = (int)Gain;

                lab_注释.Text = "相机已经连接!";
            }
            else
            {
                btn_OneShot.Enabled = false;
                btn_ContinueGrap.Enabled = false;

                sld_ExpTime.Enabled = false;
                iIn_ExpTime.Enabled = false;
                sld_Gain.Enabled = false;
                iIn_Gain.Enabled = false;

                lab_注释.Text = "相机未连接上!";
            }
        }

        #endregion

        #region 相机参数设置
        private void sld_ExpTime_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (Cam == null) return;

                Cam.SetExpourseTime(sld_ExpTime.Value);
                iIn_ExpTime.Value = sld_ExpTime.Value;
            }
            catch
            {
                Form_Main.Instance().ShowMessage("曝光调整 错误");
            }
        }
        private void iIn_ExpTime_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (Cam == null) return;
                Cam.SetExpourseTime((float)iIn_ExpTime.Value);
                sld_ExpTime.Value = iIn_ExpTime.Value;
            }
            catch
            {
                Form_Main.Instance().ShowMessage("曝光调整 错误");
            }
        }
        private void sld_Gain_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (Cam == null) return;
                Cam.SetGain((float)sld_Gain.Value);
                iIn_Gain.Value = sld_Gain.Value;
            }
            catch
            {
                Form_Main.Instance().ShowMessage("增益调整 错误！");
            }
        }
        private void iIn_Gain_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (Cam == null) return;
                Cam.SetGain((float)iIn_Gain.Value);
                sld_Gain.Value = iIn_Gain.Value;
            }
            catch
            {
                Form_Main.Instance().ShowMessage("增益调整 错误！");
            }
        }

        #endregion  =================相机参数设置========


        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Bt_MoveTarget_Click(object sender, EventArgs e)
        {
            try
            {
                //============================ =========================
                if (WorkStation == -1)
                {
                    Form_Main.Instance().ShowMessage("请选择料仓", 0);
                    return;
                }

                int PhotoNum = Int_PhotoNum.Value;
                int CheckNum = Int_CheckNum.Value-1;
                if (PhotoNum > TrayPara.RowNo * TrayPara.ColNo || PhotoNum <= 0)
                {
                    Form_Main.Instance().ShowMessage("目标位置超出范围", 0);
                    return;
                }
                if (CheckNum > 1|| CheckNum < 0)
                {
                    Form_Main.Instance().ShowMessage("检测项超过范围", 0);
                    return;
                }
                double CheckFirstPhotoX = LocalTray.BasePosList[CheckNum].PosX;
                double CheckFirstPhotoY = LocalTray.BasePosList[CheckNum].PosY;
                ////计算位置
                LocalTray.FindTrayTargetPos(PhotoNum, CheckNum);

                if (MessageBox.Show($"轴_{AxisX.m_strName}:移动到目标：{TrayPara.TargetXArry[CheckNum]} ;  轴_{AxisY.m_strName}:移动到目标：{TrayPara.TargetYArry[CheckNum]} ", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                AxisX.MoveAbsPosBaseManual(TrayPara.TargetXArry[CheckNum]);
                AxisY.MoveAbsPosBaseManual(TrayPara.TargetYArry[CheckNum]);
            }
            catch (Exception ex)
            {


            }
        }


        private void btn_UpdateBasPos_Click(object sender, EventArgs e)
        {
            try
            {
                double PosX = Math.Round(AxisX.m_NowPosMm, 3);
                double PosY = Math.Round(AxisY.m_NowPosMm, 3);
                double PosZ = Math.Round(AxisZ.m_NowPosMm, 3);

                if (MessageBox.Show($"写入轴_{AxisX.m_strName}:当前位置：{PosX} ;  写入轴_{AxisY.m_strName}:当前位置：{PosY};写入轴_{AxisZ.m_strName}:当前位置：{PosZ}  ", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                dwg_Tray盘参数.Rows[9].Cells[ValueIndex].Value = PosX;
                dwg_Tray盘参数.Rows[10].Cells[ValueIndex].Value = PosY;
                dwg_Tray盘参数.Rows[11].Cells[ValueIndex].Value = PosZ;
            }
            catch (Exception ex)
            {

            }
        }

        private void BtZMovePhotoPos_Click(object sender, EventArgs e)
        {
            try
            {
                //============================ =========================
                if (WorkStation == -1)
                {
                    Form_Main.Instance().ShowMessage("请选择料盘", 0);
                    return;
                }
                double PosZ = LocalTray.BasePosList[0].PosZ;
                if (MessageBox.Show($"轴_{AxisZ.m_strName}:移动到目标：{PosZ} ", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                AxisZ.MoveAbsPosBaseManual(PosZ);
            }
            catch (Exception ex)
            {
            }
        }

        private void BtZMoveZeroPos_Click(object sender, EventArgs e)
        {
            try
            {
                //============================ =========================
                if (WorkStation == -1)
                {
                    Form_Main.Instance().ShowMessage("请选择料盘", 0);
                    return;
                }
                //计算检测位置
                double PosZ = 0;
                if (MessageBox.Show($"轴_{AxisZ.m_strName}:移动到目标：{PosZ} ", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                AxisZ.MoveAbsPosBaseManual(PosZ);
            }
            catch (Exception ex)
            {
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                if (Logic.MachineRunStep == Logic.MachineStatus.AutoRun)
                {
                    return;
                }
                //获取预处理参数
                if (Cam.m_bGetImgFinish)
                {
                    Cam.m_bGetImgFinish = false;
                    lock (CamDispLoc)
                    {
                        this.hWindow_Final1.HobjectToHimage(Cam.m_BeforeImg);
                        HW.SetColor("red");
                        if (Cam.ImgWidth >= Cam.ImgHeight)
                        {
                            HW.DispCross(Cam.ImgHeight / 2, Cam.ImgWidth / 2, Cam.ImgWidth, 0);
                        }
                        else if (Cam.ImgWidth < Cam.ImgHeight)
                        {
                            HW.DispCross(Cam.ImgHeight / 2, Cam.ImgWidth / 2, Cam.ImgHeight, 0);
                        }
                    }
                }
            }
            catch
            {

            }
        }

        private void bt_UpRobotPickPutPos_Click(object sender, EventArgs e)
        {
            try
            {
                UpdateSelectPos(dgw_UpPhotoPos);
            }
            catch (Exception ex)
            {
                Form_Main.Instance().ShowMessage("出错Catch！");
            }
        }
        /// <summary>
        /// 更新当前坐标到UI
        /// </summary>
        /// <param name="TempGrid"></param>
        /// <param name="TemAxisDic"></param>
        public void UpdateSelectPos(DataGridViewX TempGrid)
        {
            try
            {
                Int32 selectedRowCount = TempGrid.Rows.GetRowCount(DataGridViewElementStates.Selected);
                if (selectedRowCount != 1)
                {
                    Form_Main.Instance().ShowMessage("请选中要更新的1行数据行！");
                    return;
                }
                int index = TempGrid.SelectedRows[0].Index;

                double PosX = 0;
                double PosY = 0;
                double PosZ = 0 ;
                string RobotCurPosStr = "";
                if ((WorkStation == 2 || WorkStation == 3)&& index == 1)
                {
                    PosX = Math.Round(AxisX2.m_NowPosMm);
                    PosY = Math.Round(AxisY2.m_NowPosMm);
                    PosZ = Math.Round(AxisZ2.m_NowPosMm);
                    RobotCurPosStr = $":{AxisX2.m_strName}:[{PosX}];{AxisY2.m_strName}:[{PosY}]:{AxisZ2.m_strName}:[{PosZ}]:";

                }
                else 
                {
                    PosX = Math.Round(AxisX.m_NowPosMm);
                    PosY = Math.Round(AxisY.m_NowPosMm);
                    PosZ = Math.Round(AxisZ.m_NowPosMm);
                    RobotCurPosStr = $":{AxisX.m_strName}:[{PosX}];{AxisY.m_strName}:[{PosY}]:{AxisZ.m_strName}:[{PosZ}]:";

                }
               
                if (MessageBox.Show($"需要当前坐标【{RobotCurPosStr}】？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                TempGrid.Rows[index].Cells[XIndex].Value = PosX;
                TempGrid.Rows[index].Cells[YIndex].Value = PosY;
                TempGrid.Rows[index].Cells[ZIndex].Value = PosZ;
            }
            catch (Exception ex)
            {
                Form_Main.Instance().ShowMessage("Catch！");
            }


        }
        private void bt_MoveRobotPickPutPos_Click(object sender, EventArgs e)
        {
            try
            {
      
                Int32 selectedRowCount = dgw_UpPhotoPos.Rows.GetRowCount(DataGridViewElementStates.Selected);
                if (selectedRowCount != 1)
                {
                    Form_Main.Instance().ShowMessage("请选中要更新的1行数据行！");
                    return;
                }
                int index = dgw_UpPhotoPos.SelectedRows[0].Index;


                double PosX = Convert.ToDouble(dgw_UpPhotoPos.Rows[index].Cells[XIndex].Value);
                double PosY = Convert.ToDouble(dgw_UpPhotoPos.Rows[index].Cells[YIndex].Value);
                string RobotCurPosStr = "";
                if ((WorkStation == 2 || WorkStation == 3) && index == 1)
                {
                    RobotCurPosStr = $":{AxisX2.m_strName}:[{PosX}];{AxisY2.m_strName}:[{PosY}]:";
                    if (MessageBox.Show($"需要移动坐标【{RobotCurPosStr}】？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    {
                        return;
                    }
                    AxisX2.MoveAbsPosBaseManual(PosX);
                    AxisY2.MoveAbsPosBaseManual(PosY);
                }
                else
                {
                     RobotCurPosStr = $":{AxisX.m_strName}:[{PosX}];{AxisY.m_strName}:[{PosY}]:";
                    if (MessageBox.Show($"需要移动坐标【{RobotCurPosStr}】？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    {
                        return;
                    }
                    AxisX.MoveAbsPosBaseManual(PosX);
                    AxisY.MoveAbsPosBaseManual(PosY);

                }


            }
            catch (Exception ex)
            {
                Form_Main.Instance().ShowMessage("更新机器人位置！");
            }
        }


    }
}
