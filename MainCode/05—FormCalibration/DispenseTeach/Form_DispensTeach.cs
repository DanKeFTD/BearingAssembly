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
    public partial class Form_DispensTeach : DevComponents.DotNetBar.Metro.MetroForm
    {
        public delegate void UpdateDataDelegate();
        public delegate void UpdateImageShowDelegate();


        private DisPenseTeachPara _para ;
        public List<ROILine> ROI_LineCheckList = new List<ROILine>();


        public CameraHK Camera = null;
        public HWndCtrl TrayCamHWC = null;
        public HWindow TrayCamHW = null;
        public ROIController ROICont = null;
        public ROICircle UpCamCircle = new ROICircle();                          //只有一个圆形
        private C_MetrologyCircle MetroCircle_Up = new C_MetrologyCircle("");    //用于计算吸嘴中心


        public YKAxis AxisX = null;
        public YKAxis AxisY = null;      
        public YKAxis AxisZ = null;

        //全局变量
        public HImage CameraImg = new HImage();

        VisionAbstract InspectGlue = null;


        public Form_DispensTeach(DisPenseTeachPara DispePara, CamImageDeal camImageDeal)
        {
            InitializeComponent();
            _para = DispePara;

            TrayCamHWC = this.hWindow_Final1.viewWindow._hWndCtrl;
            TrayCamHW = this.hWindow_Final1.hWindowControl.HalconWindow;
            ROICont = this.hWindow_Final1.viewWindow._roiController;

            Camera = camImageDeal.Cam;
            InspectGlue =camImageDeal.ToolList[0];

        }

        public Form_DispensTeach()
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
            this.InitTeachButtons();

            this.InitTeachTabStyle();

            this.InitTeachGrid();

            this.ShowParaToUI();

            //===== 2026-11-28 新增：进来默认选中第一行，表格选哪行、左边窗口就画哪条轨迹 =====
            if (this.dgv_A3.CurrentRow == null && this.dgv_A3.Rows.Count > 0)
            {
                this.dgv_A3.CurrentCell = this.dgv_A3.Rows[0].Cells["col_StartX_A3"];
            }
            this.ShowSelectRowLine();
        }

        public void GetParaFromUI()
        {

            if (!this.CollectTeachParaFromGrid(true)) return;



            Form_Main.Instance().AddModifyRecord(_para.SecHead + "轨迹示教-Mark基准ImageX", _para.MarkImageX.ToString(), dIn_StandCol.Value.ToString());
            Form_Main.Instance().AddModifyRecord(_para.SecHead + "轨迹示教-Mark基准ImageY", _para.MarkImageY.ToString(), dIn_StandRow.Value.ToString());

            _para.MarkImageX = dIn_StandCol.Value;
            _para.MarkImageY = dIn_StandRow.Value;


            Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-示教ImageX", _para.TeachPar.TeachImageX.ToString(), dinTeachUpImageX.Value.ToString());
            Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-示教ImageY", _para.TeachPar.TeachImageY.ToString(), dinTeachUpImageY.Value.ToString());

            Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-示教PhotoX", _para.TeachPar.TeachPhotoX.ToString(), dinTeachPhotoX.Value.ToString());
            Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-示教PhotoY", _para.TeachPar.TeachPhotoY.ToString(), dinTeachPhotoY.Value.ToString());

            Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-示教TeachX", _para.TeachPar.TeachDispensX.ToString(), dinTeachX.Value.ToString());
            Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-示教TeachY", _para.TeachPar.TeachDispensY.ToString(), dinTeachY.Value.ToString());

            //===== 2026-12-06 新增：点胶 Z 的修改记录（和其它 6 个值同一个套路）=====
            Form_Main.Instance().AddModifyRecord(_para.SecHead + "针头示教-点胶Z", _para.TeachPar.TeachDispensZ.ToString(), dinTeachZ.Value.ToString());



            _para.TeachPar.TeachImageX = dinTeachUpImageX.Value;

            _para.TeachPar.TeachImageY = dinTeachUpImageY.Value;



            _para.TeachPar.TeachPhotoX = dinTeachPhotoX.Value;

            _para.TeachPar.TeachPhotoY = dinTeachPhotoY.Value;



            _para.TeachPar.TeachDispensX = dinTeachX.Value;

            _para.TeachPar.TeachDispensY = dinTeachY.Value;

            //===== 2026-12-06 新增：点胶 Z 写回参数（保存时由 WriteToFile 落 ini）=====
            _para.TeachPar.TeachDispensZ = dinTeachZ.Value;
          



        }
        public void ShowParaToUI()
        {
            try
            {
                //===== 2026-11-27 修改：本页显示的是点胶轨迹示教数据（上下相机那套控件已不在本页）=====
                this.ShowTeachParaToGrid();

                if (_para.TeachPar != null)
                {
                    dinTeachUpImageX.Value = _para.TeachPar.TeachImageX;
                    dinTeachUpImageY.Value = _para.TeachPar.TeachImageY;

                    dinTeachPhotoX.Value = _para.TeachPar.TeachPhotoX;
                    dinTeachPhotoY.Value = _para.TeachPar.TeachPhotoY;

                    dinTeachX.Value = _para.TeachPar.TeachDispensX;
                    dinTeachY.Value = _para.TeachPar.TeachDispensY;

                    //===== 2026-12-06 新增：点胶 Z 回填（不回填的话，一按保存就把真实 Z 写成输入框初值）=====
                    dinTeachZ.Value = _para.TeachPar.TeachDispensZ;
                }
                
            }
            catch (Exception ex)
            {
                Form_Main.Instance().ShowMessage("上下相机示教显示出错");
            }
        }



        private void btn_SavePara_Click(object sender, EventArgs e)
        {
            this.SaveTeachPara();
        }

    

    


        #region ====================== 轴操作窗 + 更新当前位置（2026-12-06 新增）======================
        // 【为什么要新加这一块】
        //  Designer 里「上方示教拍照位 X/Y」「针头示教位 X/Y」这 4 个「更新」按钮，以及「更新图像坐标」，
        //  一直都没有绑 Click 事件（Form_DispensTeach.Designer.cs 里找不到 += new EventHandler），点了没反应。
        //  这里统一在代码里绑（和 dgv_A3 的 DataError / SelectionChanged 一个套路），不去改 Designer.cs。
        //
        // 【轴从哪来】
        //  public AxisX / AxisY 以前声明了但从来没赋过值（Form_Main 建窗体时没传），
        //  现在由 Form_Main.initCallbForm() 调 BindAxis(...) 传进来：
        //    A3 涂脂示教 → MainData.A3AxisArry（左下层涂脂 X/Y）
        //    A6 涂脂示教 → MainData.A6AxisArry（左上层涂脂 X/Y）
        //    B6 点胶示教 → MainData.B6AxisArry（右点胶 X/Y）
        //  同一批轴数组还用来在右侧 panel2 里嵌一个轴操作窗（使能 / Jog / 相对绝对定位），
        //  现场不用来回切页面就能一边 Jog 一边示教。

        /// <summary>嵌在 panel2 里的轴操作窗（本工位 4 支轴）</summary>
        private Form_AxisControlDefine _axisForm = null;

        /// <summary>最近一次「测试」量到的吸嘴中心（图像坐标）</summary>
        private double m_dLastNozzleImgX = 0;
        private double m_dLastNozzleImgY = 0;
        private bool m_bHasLastNozzle = false;

        /// <summary>
        /// 由 Form_Main 创建本页时调用：
        /// axisArry = 本工位全部轴（给右侧轴操作窗用）；axisX / axisY / axisZ = 取「当前位置」用的三支轴。
        /// </summary>
        //===== 2026-12-06 修改：加 Z 轴（点胶 Z 示教要用）=====
        //【为什么改】以前只传 X/Y，AxisZ 声明了却永远是 null，所以「取当前点胶 Z」不可能实现。
        //  三个点胶工位各有自己的 Z：A3 = LeftDownGreaseZ、A6 = LeftUpGreaseZ、B6 = RightGlueZ。
        //  旧的三参版本保留在下面，内部转调新四参（z 传 null），防止还有别的调用点编译不过。
        public void BindAxis(YKAxis[] axisArry, YKAxis axisX, YKAxis axisY, YKAxis axisZ)
        {
            AxisX = axisX;
            AxisY = axisY;
            //===== 2026-12-06 新增：点胶 Z 轴 =====
            AxisZ = axisZ;

            if (axisArry == null || axisArry.Length == 0) return;
            if (_axisForm != null) return;

            try
            {
                _axisForm = new Form_AxisControlDefine(axisArry);
                _axisForm.TopLevel = false;
                _axisForm.FormBorderStyle = FormBorderStyle.None;
                this.panel2.Controls.Add(_axisForm);
                _axisForm.Location = new Point(
                    Math.Max(0, (this.panel2.Width - _axisForm.Width) / 2),
                    Math.Max(0, (this.panel2.Height - _axisForm.Height) / 2));
                _axisForm.Show();
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("点胶示教-轴操作窗嵌入失败", ex);
            }
        }

        //===== 2026-12-06 保留：旧的三参调用（不传 Z）。内部转调四参，Z 传 null =====
        public void BindAxis(YKAxis[] axisArry, YKAxis axisX, YKAxis axisY)
        {
            BindAxis(axisArry, axisX, axisY, null);
        }

        /// <summary>5 个「更新」按钮绑事件（先解绑再绑，防止重复进窗口挂两次）</summary>
        private void InitTeachButtons()
        {
            this.btSetPhotoX.Click -= btSetPhotoX_Click;
            this.btSetPhotoX.Click += btSetPhotoX_Click;

            this.btSetPhotoY.Click -= btSetPhotoY_Click;
            this.btSetPhotoY.Click += btSetPhotoY_Click;

            this.btSetTeachX.Click -= btSetTeachX_Click;
            this.btSetTeachX.Click += btSetTeachX_Click;

            this.btSetTeachY.Click -= btSetTeachY_Click;
            this.btSetTeachY.Click += btSetTeachY_Click;

            this.btn_UpdateUpImagex.Click -= btn_UpdateUpImagex_Click;
            this.btn_UpdateUpImagex.Click += btn_UpdateUpImagex_Click;

            //===== 2026-12-06 新增：点胶 Z 的「更新」按钮（Designer 里新加的 btSetTeachZ）=====
            this.btSetTeachZ.Click -= btSetTeachZ_Click;
            this.btSetTeachZ.Click += btSetTeachZ_Click;

            //===== 2026-12-19 新增：示教图像加载/保存按钮（Designer 里新增按钮，Click 统一在这里绑，避免 Designer 再绑一次）=====
            this.btn_LoadTeachImage.Click -= btn_LoadTeachImage_Click;
            this.btn_LoadTeachImage.Click += btn_LoadTeachImage_Click;

            this.btn_SaveTeachImage.Click -= btn_SaveTeachImage_Click;
            this.btn_SaveTeachImage.Click += btn_SaveTeachImage_Click;

            //===== 2026-12-19 新增：轨迹示教页两个「更新当前Z→表格」调试按钮（Designer 里只摆位置，Click 在这里绑）=====
            this.btn_SetRowZpos.Click -= btn_SetRowZpos_Click;
            this.btn_SetRowZpos.Click += btn_SetRowZpos_Click;

            this.btn_SetRowTempZpos.Click -= btn_SetRowTempZpos_Click;
            this.btn_SetRowTempZpos.Click += btn_SetRowTempZpos_Click;
        }

        /// <summary>
        /// 取 X/Y 轴当前坐标（mm）。
        /// 控制卡没连上 / 设备自动运行中 / 本页没绑轴 都返回 false，并已经弹过提示。
        /// </summary>
        private bool TryGetAxisNowPos(out double dX, out double dY)
        {
            dX = 0;
            dY = 0;

            if (!BaseConditon()) return false;              // 里面已提示：控制卡未连 / 自动运行中

            if (AxisX == null || AxisY == null)
            {
                Form_Main.Instance().ShowMessage("本页没有绑定「" + _para.SecHead + "」的 X/Y 轴，取不到当前位置。");
                return false;
            }
   
      


            dX = AxisX.m_NowPosMm;
            dY = AxisY.m_NowPosMm;
            return true;
        }

        /// <summary>「上方示教拍照位X」的更新：把 X 轴现在的位置填进去</summary>
        private void btSetPhotoX_Click(object sender, EventArgs e)
        {
            double dX, dY;
            if (!TryGetAxisNowPos(out dX, out dY)) return;
            if (MessageBox.Show($"确认{AxisX.m_strName}更新当前位置（{AxisX.m_NowPosMm}）吗？\r\n",
             "位置更新确认", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
            {
                return;
            }
            dinTeachPhotoX.Value = dX;
        }

        /// <summary>「上方示教拍照位Y」的更新</summary>
        private void btSetPhotoY_Click(object sender, EventArgs e)
        {
            double dX, dY;
            if (!TryGetAxisNowPos(out dX, out dY)) return;
            if (MessageBox.Show($"确认{AxisY.m_strName}更新当前位置（{AxisY.m_NowPosMm}）吗？\r\n",
            "位置更新确认", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
            {
                return;
            }
            dinTeachPhotoY.Value = dY;
        }

        /// <summary>「针头示教位X」的更新</summary>
        private void btSetTeachX_Click(object sender, EventArgs e)
        {
            double dX, dY;
            if (!TryGetAxisNowPos(out dX, out dY)) return;

            if (MessageBox.Show($"确认{AxisX.m_strName}更新当前位置（{AxisX.m_NowPosMm}）吗？\r\n",
             "位置更新确认", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
            {
                return ;
            }
            dinTeachX.Value = dX;
        }

        /// <summary>「针头示教位Y」的更新</summary>
        private void btSetTeachY_Click(object sender, EventArgs e)
        {
            double dX, dY;
            if (!TryGetAxisNowPos(out dX, out dY)) return;
            if (MessageBox.Show($"确认{AxisY.m_strName}更新当前位置（{AxisY.m_NowPosMm}）吗？\r\n",
         "位置更新确认", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
            {
                return;
            }
            dinTeachY.Value = dY;
        }

        /// <summary>「更新图像坐标」：取最近一次「测试」量到的吸嘴中心（图像 Row/Col）</summary>
        private void btn_UpdateUpImagex_Click(object sender, EventArgs e)
        {
            if (!m_bHasLastNozzle)
            {
                Form_Main.Instance().ShowMessage("还没有量吸嘴中心，请先点「测试」，再点「更新图像坐标」。");
                return;
            }

            dinTeachUpImageX.Value = m_dLastNozzleImgX;     // 图像 X = 列(Col)
            dinTeachUpImageY.Value = m_dLastNozzleImgY;     // 图像 Y = 行(Row)
        }

        //===== 2026-12-06 新增：点胶 Z 轴的取当前值 =====
        /// <summary>
        /// 取 Z 轴当前坐标（mm）。控制卡未连 / 自动运行中 / 本页没绑 Z 都返回 false，并已经提示过。
        /// </summary>
        private bool TryGetAxisNowPosZ(out double dZ)
        {
            dZ = 0;

            if (!BaseConditon()) return false;              // 里面已提示：控制卡未连 / 自动运行中

            if (AxisZ == null)
            {
                Form_Main.Instance().ShowMessage("本页没有绑定「" + _para.SecHead + "」的点胶 Z 轴，取不到当前位置。");
                return false;
            }
            if (MessageBox.Show( $"确认{AxisZ.m_strName}更新当前位置（{AxisZ.m_NowPosMm}）吗？\r\n",
                "位置更新确认", MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
            {
                return false;
            }
            dZ = AxisZ.m_NowPosMm;
            return true;
        }

        /// <summary>「针头点胶Z」的更新：把本工位点胶 Z 轴现在的位置填进去</summary>
        private void btSetTeachZ_Click(object sender, EventArgs e)
        {
            double dZ;
            if (!TryGetAxisNowPosZ(out dZ)) return;
            dinTeachZ.Value = dZ;
        }

        //===== 2026-12-19 新增：轨迹示教页「更新当前Z→点胶高度 / 过渡高度」两个调试按钮 =====
        // 【为什么加】调试点胶高度 / 过渡高度时，现场先把 Z 轴 Jog 到想要的位置，再把这个位置直接写进表格对应列，
        //   省得手抄 Z 轴坐标再回车。只改 dgv_A3 当前选中行的单元格，点「保存」时才通过 CollectTeachParaFromGrid 落 ini。
        // 【取哪个 Z】和「针头示教-更新当前Z」同一支轴（AxisZ：A3=LeftDownGreaseZ / A6=LeftUpGreaseZ / B6=RightGlueZ），
        //   复用 TryGetAxisNowPosZ()，控制卡未连 / 自动运行中 / 未绑轴 的检查与确认框都在里面。

        /// <summary>「更新当前Z→点胶高度」：Z 轴当前位置 → 选中行的 col_DispenseZ_A3（LinePara.Zpos）</summary>
        private void btn_SetRowZpos_Click(object sender, EventArgs e)
        {
            SetSelectRowZ("col_DispenseZ_A3", "点胶高度");
        }

        /// <summary>「更新当前Z→过渡高度」：Z 轴当前位置 → 选中行的 col_TempZ_A3（LinePara.TempZpos）</summary>
        private void btn_SetRowTempZpos_Click(object sender, EventArgs e)
        {
            SetSelectRowZ("col_TempZ_A3", "过渡高度");
        }

        /// <summary>
        /// 取 Z 轴当前坐标 → 写入 dgv_A3 当前选中行的指定列。
        /// 先确认有选中行（表格为空/没选行时给提示），再取 Z（含确认框），避免取完 Z 才发现没行可写。
        /// </summary>
        private void SetSelectRowZ(string strColName, string strColTitle)
        {
            if (this.dgv_A3 == null || !this.dgv_A3.Columns.Contains(strColName)) return;

            this.dgv_A3.EndEdit();      // 正在编辑的单元格先提交，否则后面改的是另起一行的值
            int nRow = this.dgv_A3.CurrentRow == null ? -1 : this.dgv_A3.CurrentRow.Index;
            if (nRow < 0 || nRow >= this.dgv_A3.Rows.Count)
            {
                Form_Main.Instance().ShowMessage("请先在表格里选中要更新「" + strColTitle + "」的那一行。");
                return;
            }

            double dZ;
            if (!TryGetAxisNowPosZ(out dZ)) return;      // 里面已提示并让现场确认

            this.dgv_A3.Rows[nRow].Cells[strColName].Value = dZ;
        }
        #endregion

        #region 上方相机操作
        private void btn_OpenImageUP_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog OpenImgDialog = new OpenFileDialog();
                OpenImgDialog.Filter = "*.bmp|*.BMP|*.PNG|*.png";
                OpenImgDialog.InitialDirectory = Application.StartupPath + "\\Image\\";
                OpenImgDialog.ShowHelp = true;
                OpenImgDialog.Multiselect = false;

                if (OpenImgDialog.ShowDialog() == DialogResult.OK)
                {
                    if (OpenImgDialog.FileName != null)
                    {
                        Task.Run(() =>
                        {
                            CameraImg = new HImage(OpenImgDialog.FileName);
                            HTuple imgWidth, imgHeight;
                            CameraImg.GetImageSize(out imgWidth, out imgHeight);
                            this.hWindow_Final1.HobjectToHimage(CameraImg);

                        });
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
        private void btn_NoneImage_Click(object sender, EventArgs e)
        {
            if (CameraImg.Key == IntPtr.Zero)
            {
                return;
            }
            try
            {
                TrayCamHWC.addIconicVar(CameraImg);
                TrayCamHWC.resetAll();
                TrayCamHWC.repaint();


            }
            catch { }
        }
        private void btn_上方相机拍照_Click(object sender, EventArgs e)
        {
            try
            {
                Camera.m_bGetImgFinish = false;
                Camera.SoftTrigger();
                Thread.Sleep(500);
                if (Camera.m_bGetImgFinish)
                {
                    
                    CameraImg = Camera.m_BeforeImg.CopyImage();
                    this.hWindow_Final1.HobjectToHimage(CameraImg);

                    this.hWindow_Final1.hWindowControl.HalconWindow.SetColor("red");
                    if (Camera.ImgWidth >= Camera.ImgHeight)
                    {
                        this.hWindow_Final1.hWindowControl.HalconWindow.DispCross(Camera.ImgHeight / 2, Camera.ImgWidth / 2, Camera.ImgWidth, 0);
                    }
                    else if (Camera.ImgWidth < Camera.ImgHeight)
                    {
                        this.hWindow_Final1.hWindowControl.HalconWindow.DispCross(Camera.ImgHeight / 2, Camera.ImgWidth / 2, Camera.ImgHeight, 0);
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
        private void btn_绘制圆_圆定位_上方_Click(object sender, EventArgs e)
        {
            try
            {
                if (CameraImg.Key == IntPtr.Zero || CameraImg.IsInitialized() == false)
                {
                    Form_Main.Instance().ShowMessage("图像未加载！");
                    return;
                }

                TrayCamHWC.addIconicVar(CameraImg);
                TrayCamHWC.repaint();

                HTuple ht = UpCamCircle.getROIData();
                if (ht[0].D != 0.0 && ht[1].D != 0.0 && ht[2].D != 0.0)
                {
                    ROICont.setDrawColor("red", "green", "blue");
                    ROICont.setROIShape(UpCamCircle);
                    ROICont.mouseDownAction(ht[1].D, ht[0].D);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                }
                else
                {
                    UpCamCircle.createCircle(Camera.ImgWidth / 2, Camera.ImgHeight / 2, 100);
                    ROICont.setDrawColor("red", "green", "blue");
                    ROICont.setROIShape(UpCamCircle);
                    ROICont.mouseDownAction(Camera.ImgWidth / 2, Camera.ImgHeight / 2);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                }
            }
            catch (Exception err)
            {
                Form_Main.Instance().ShowMessage("绘制错误catch！");
            }
        }

        private void btn_测试_圆定位_上方_Click(object sender, EventArgs e)
        {
            try
            {
                if (CameraImg.Key == IntPtr.Zero || CameraImg.IsInitialized() == false)
                {
                    Form_Main.Instance().ShowMessage("图像未加载！");
                    return;
                }

                //通过卡尺 求模板形心
                HObject ho_CountourCircle = new HObject();
                HObject ho_CountourMetro = new HObject();
                HTuple hv_Parameter = new HTuple();
                HHomMat2D hom_Mat = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));

                ho_CountourCircle.GenEmptyObj();
                ho_CountourMetro.GenEmptyObj();

                bool bRst = MetroCircle_Up.FindPosBaseCircleMetro(CameraImg, hom_Mat, out ho_CountourCircle, out ho_CountourMetro, out hv_Parameter);
                //清除窗口
                //HW.ClearWindow();
                TrayCamHW.SetLineStyle(new HTuple());
                TrayCamHWC.addIconicVar(CameraImg);
                TrayCamHWC.resetAll();
                TrayCamHWC.repaint();

                if (bRst)
                {
                    //先显示 测得结果，需要用到 repaint
                    TrayCamHW.SetColor("green");
                    TrayCamHW.SetDraw("margin");
                    //显示 圆形轮廓
                    TrayCamHWC.addIconicVar(ho_CountourCircle);
                    TrayCamHWC.repaint();

                    //再显示 圆形卡尺
                    TrayCamHW.SetColor("red");
                    TrayCamHW.DispObj(ho_CountourMetro);
                    //显示中心的十字标记
                    TrayCamHW.DispCross(hv_Parameter[0].D, hv_Parameter[1].D, 50, 0);       //显示测试的圆形中心
                    TrayCamHW.SetColor("red");
                    TrayCamHW.SetTposition(0, 10);
                    TrayCamHW.WriteString("吸嘴中心：" + "   ImgX:" + hv_Parameter[1].D.ToString("0.000") + "   ImgY:" + hv_Parameter[0].D.ToString("0.000"));

                    //===== 2026-12-06 新增：把这次量到的吸嘴中心存下来，「更新图像坐标」按钮直接取用 =====
                    //      hv_Parameter[1] = 列(Col) = 图像 X，hv_Parameter[0] = 行(Row) = 图像 Y
                    m_dLastNozzleImgX = hv_Parameter[1].D;
                    m_dLastNozzleImgY = hv_Parameter[0].D;
                    m_bHasLastNozzle = true;
                }
                else
                {
                    Form_Main.Instance().ShowMessage("测试失败！");
                }
            }
            catch
            {
                Form_Main.Instance().ShowMessage("测试出错catch");
            }
        }
    
        #endregion

        #region 示教图像保存/读取（2026-12-19 新增）
        // 目的：示教轨迹需要调整时，可加载该产品保存的示教基准图对照调整。
        // 保存路径：<产品目录 CPath.ProductFolderPath>\DispenseTeachImage\<点胶示教名字>.bmp
        //   「点胶示教名字」= _para.SecHead，和同工位示教 ini 同名，天然区分三个工位：
        //   A3DispensePara.bmp / A6DispensePara.bmp / B6DispenseTeach.bmp
        // 目录不存在时自动创建；随产品目录走，切换产品不会串图。
        // 保存的是原始 CameraImg（像素坐标与示教坐标同源），不是带轨迹线/十字的窗口截图。
        private const string TeachImageFolderName = "DispenseTeachImage";

        /// <summary>取当前工位的示教图像目录；产品目录为空时弹提示并返回空串</summary>
        private string GetTeachImageFolder()
        {
            string strProductFolder = CPath.ProductFolderPath;
            if (string.IsNullOrWhiteSpace(strProductFolder))
            {
                Form_Main.Instance().ShowMessage("请先选择/加载产品，再保存或加载示教图像。");
                return "";
            }
            return Path.Combine(strProductFolder, TeachImageFolderName);
        }

        /// <summary>当前工位示教图像完整路径：<产品目录>\DispenseTeachImage\<SecHead>.bmp</summary>
        private string GetTeachImagePath()
        {
            string strFolder = GetTeachImageFolder();
            if (string.IsNullOrWhiteSpace(strFolder)) return "";

            string strName = (_para == null || string.IsNullOrWhiteSpace(_para.SecHead)) ? "DispenseTeach" : _para.SecHead;
            return Path.Combine(strFolder, strName + ".bmp");
        }

        /// <summary>「保存示教图像」：把当前显示的原图存到当前产品目录下（同名已存在先确认覆盖）</summary>
        private void btn_SaveTeachImage_Click(object sender, EventArgs e)
        {
            try
            {
                string strPath = GetTeachImagePath();
                if (string.IsNullOrWhiteSpace(strPath)) return;

                if (CameraImg == null || CameraImg.Key == IntPtr.Zero || CameraImg.IsInitialized() == false)
                {
                    Form_Main.Instance().ShowMessage("当前没有图像！请先点「拍照」或「加载示教图像」。");
                    return;
                }

                if (File.Exists(strPath))
                {
                    if (MessageBox.Show("示教图像已存在，是否覆盖？\r\n" + strPath, "保存确认",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    {
                        return;
                    }
                }

                string strFolder = Path.GetDirectoryName(strPath);
                if (!string.IsNullOrWhiteSpace(strFolder) && !Directory.Exists(strFolder))
                {
                    Directory.CreateDirectory(strFolder);
                }

                CameraImg.WriteImage("bmp", 0, strPath);
                C_MessageBoxTimeOut.Show("示教图像保存成功！", "提示", 900);
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("保存示教图像失败", ex);
                Form_Main.Instance().ShowMessage("示教图像保存失败！");
            }
        }

        /// <summary>「加载示教图像」：读取当前产品目录下的示教图并显示，加载后把当前选中行轨迹重新画上</summary>
        private void btn_LoadTeachImage_Click(object sender, EventArgs e)
        {
            try
            {
                string strPath = GetTeachImagePath();
                if (string.IsNullOrWhiteSpace(strPath)) return;

                if (!File.Exists(strPath))
                {
                    Form_Main.Instance().ShowMessage("当前产品还没有保存过示教图像：\r\n" + strPath);
                    return;
                }

                // 同步读图并显示（不在 Task.Run 里碰界面控件，避免跨线程访问窗口）
                HImage imgNew = new HImage(strPath);
                CameraImg = imgNew;
                this.hWindow_Final1.HobjectToHimage(CameraImg);
                this.ShowSelectRowLine();          // 换图后重新画当前选中行的轨迹，便于对照调整
                //===== 2026-12-19 修改：加载成功改用自定义延时关闭弹窗，不再阻塞等待点确定（旧代码保留在下面注释里）=====
                //Form_Main.Instance().ShowMessage("示教图像加载成功！");
                C_MessageBoxTimeOut.Show("示教图像加载成功！", "提示", 900);
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("加载示教图像失败", ex);
                Form_Main.Instance().ShowMessage("示教图像加载失败！");
            }
        }
        #endregion




        //====================================================================================
        //  点胶轨迹示教 —— 本页自己的数据通路（2026-11-27 新增）
        //  只在「表格 → DisPenseTeachPara → DispenseTeach.ini」之间流动；
        //  不读写 LinePos / StationPara.ini，也不影响点胶运行流程（流程那边本次不动）。
        //  表格列与字段的对应：起点X/Y = StartImgex/StartImgeY，终点X/Y = EndImgex/EndImgeY，
        //  起点/终点动作 = StartStation/EndStation（0 无动作 / 1 开胶 / 2 关胶）。
        //  行号（表格第 i 行）就是 DispenMovePara 的 key（1 基），不要靠遍历字典取值。
        //====================================================================================

        /// <summary>动作下拉框的显示文本，下标 = StartStation / EndStation 的值</summary>
        private static readonly string[] ActTexts = new string[] { "无动作", "开胶", "关胶" };

        /// <summary>示教数据文件：跟其它机器参数一起放 MachineParameter 目录</summary>
        //private string TeachIniPath { get { return Path.Combine(Machine.MachineParaFolder, "DispenseTeach.ini"); }}

        /// <summary>表格初始化：挂 DataError（把下拉列的默认报错框吞掉）+ 数字列统一 3 位小数</summary>
        //===== 2026-12-19 新增：页签悬停高亮状态——鼠标当前压着的页签下标，-1 = 不在任何页签上 =====
        private int m_nHoverTabIdx = -1;

        //===== 2026-12-19 新增：页签栏 + 表格美化（只改外观，不动任何示教/保存逻辑） =====
        //  主色沿用项目测高面板那套：蓝 #2F6FB0 / 浅蓝斑马纹 #F6F9FC / 选中浅蓝 #D6E6F7 / 微软雅黑
        //  注意：旧外观参数都在 Designer 里（tabControl1 未设 DrawMode；dgv_A3 是黑/白默认样式、
        //  BorderStyle=None、ColumnHeadersHeight=30、RowTemplate.Height=23、各列固定宽度合计 800），
        //  Designer 没动，下面在运行期整体覆盖，原值记在注释里备查。

        /// <summary>
        /// tabControl1 页签改自绘扁平风：选中页白底 + 顶部 3px 蓝条 + 蓝字加粗；未选中浅灰蓝底 + 灰字。
        /// 三页的页面底色统一成 #F5F7FA，跟页签、白表格拉开一点层次。
        /// </summary>
        private void InitTeachTabStyle()
        {
            this.tabControl1.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.tabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            // 旧版走系统默认页签（约 24px 高、宋体）；改成触摸屏好点的 124x34
            this.tabControl1.ItemSize = new Size(124, 34);
            this.tabControl1.Padding = new Point(12, 4);
            this.tabControl1.BackColor = Color.FromArgb(245, 247, 250);

            for (int i = 0; i < this.tabControl1.TabPages.Count; i++)
            {
                this.tabControl1.TabPages[i].BackColor = Color.FromArgb(245, 247, 250);
                this.tabControl1.TabPages[i].UseVisualStyleBackColor = false;
            }

            // 轨迹示教页里垫表格的 panel1 改白底：配合表格固定细边框，四周不再露出一圈灰边
            if (this.panel1 != null) this.panel1.BackColor = Color.White;

            this.tabControl1.DrawItem -= this.tabControl1_DrawItem;
            this.tabControl1.DrawItem += this.tabControl1_DrawItem;
            this.tabControl1.Invalidate();

            //===== 2026-12-19 新增：悬停高亮要自己记鼠标在哪个页签上（TabControl 不自带 Hover 事件，只能 GetTabRect 命中）=====
            this.m_nHoverTabIdx = -1;
            this.tabControl1.MouseMove -= this.tabControl1_MouseMove;
            this.tabControl1.MouseMove += this.tabControl1_MouseMove;
            this.tabControl1.MouseLeave -= this.tabControl1_MouseLeave;
            this.tabControl1.MouseLeave += this.tabControl1_MouseLeave;
        }

        /// <summary>页签自绘：整块铺底不内缩，页签之间无缝拼接；选中页顶部画蓝色强调条</summary>
        private void tabControl1_DrawItem(object sender, DrawItemEventArgs e)
        {
            //===== 2026-12-19 修改：本窗体同时 using DevComponents.DotNetBar 和 System.Windows.Forms，
            //      两者都有 TabControl / Padding 等同名类型，CS0104 不明确引用 → 新加的代码里统一写全名 =====
            System.Windows.Forms.TabControl tc = sender as System.Windows.Forms.TabControl;
            if (tc == null || e.Index < 0 || e.Index >= tc.TabPages.Count) return;

            Graphics g = e.Graphics;
            Rectangle tab = tc.GetTabRect(e.Index);
            bool bSelected = (e.Index == tc.SelectedIndex);

            //===== 2026-12-19 修改：铺底增加悬停态——未选中页签悬停变浅蓝 #D6E6F7（旧代码保留在下面注释里）=====
            //// 铺底：选中=白，未选中=浅灰蓝（比页面底色 #F5F7FA 略深，能分出页签卡片）
            //Rectangle rect = new Rectangle(tab.X, tab.Y, tab.Width, tab.Height + 1);
            //using (SolidBrush bg = new SolidBrush(bSelected ? Color.White : Color.FromArgb(228, 235, 244)))
            //{
            //    g.FillRectangle(bg, rect);
            //}
            // 悬停只作用于未选中页签：选中页本来就是白底+蓝条，不再叠高亮
            bool bHover = (!bSelected && e.Index == m_nHoverTabIdx);
            // 铺底：选中=白，未选中=浅灰蓝，悬停=浅蓝（与表格选中行 #D6E6F7 同色，视觉成一套）
            Rectangle rect = new Rectangle(tab.X, tab.Y, tab.Width, tab.Height + 1);
            Color backColor = bSelected ? Color.White : (bHover ? Color.FromArgb(214, 230, 247) : Color.FromArgb(228, 235, 244));
            using (SolidBrush bg = new SolidBrush(backColor))
            {
                g.FillRectangle(bg, rect);
            }

            if (bSelected)
            {
                using (SolidBrush accent = new SolidBrush(Color.FromArgb(47, 111, 176)))
                {
                    g.FillRectangle(accent, new Rectangle(rect.X, rect.Y, rect.Width, 3));
                }
            }
            //===== 2026-12-19 修改：未选中页签拆出悬停分支（底部 3px 浅蓝条 + 顶部/左侧细描边），旧分支保留在下面注释里 =====
            //else
            //{
            //    // 未选中页签右侧细分隔线
            //    using (Pen line = new Pen(Color.FromArgb(203, 214, 226)))
            //    {
            //        g.DrawLine(line, tab.Right - 1, tab.Top + 8, tab.Right - 1, tab.Bottom - 8);
            //    }
            //}
            else if (bHover)
            {
                // 悬停：底部 3px 浅蓝条 + 上/左细描边，和选中页的顶部蓝条区分开
                using (SolidBrush hoverBar = new SolidBrush(Color.FromArgb(110, 156, 208)))
                {
                    g.FillRectangle(hoverBar, new Rectangle(rect.X, rect.Bottom - 3, rect.Width, 3));
                }
                using (Pen border = new Pen(Color.FromArgb(183, 208, 234)))
                {
                    g.DrawLine(border, tab.Left, tab.Top, tab.Right - 1, tab.Top);
                    g.DrawLine(border, tab.Left, tab.Top, tab.Left, tab.Bottom - 3);
                }
            }
            else
            {
                // 未选中页签右侧细分隔线
                using (Pen line = new Pen(Color.FromArgb(203, 214, 226)))
                {
                    g.DrawLine(line, tab.Right - 1, tab.Top + 8, tab.Right - 1, tab.Bottom - 8);
                }
            }

            using (Font font = new Font("微软雅黑", 9.5F, bSelected ? FontStyle.Bold : FontStyle.Regular))
            {
                //===== 2026-12-19 修改：悬停文字改深蓝（不改字重，避免悬停时字宽跳动；旧：未选中一律灰字，旧行保留在下面注释里）=====
                //Color textColor = bSelected ? Color.FromArgb(47, 111, 176) : Color.FromArgb(74, 90, 106);
                Color textColor = bSelected ? Color.FromArgb(47, 111, 176)
                                : (bHover ? Color.FromArgb(31, 78, 130) : Color.FromArgb(74, 90, 106));
                TextRenderer.DrawText(g, tc.TabPages[e.Index].Text, font, tab, textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            }
        }

        /// <summary>
        /// 鼠标在页签栏上移动：用 GetTabRect 命中判断压着哪个页签，变了就只重画旧/新两个页签（不刷整条栏，少闪）。
        /// 悬停在未选中页签上变手型光标，提示可点。
        /// </summary>
        private void tabControl1_MouseMove(object sender, MouseEventArgs e)
        {
            //===== 2026-12-19 修改：本窗体同时 using DevComponents.DotNetBar 和 System.Windows.Forms，
            //      两者都有 TabControl / Padding 等同名类型，CS0104 不明确引用 → 新加的代码里统一写全名 =====
            System.Windows.Forms.TabControl tc = sender as System.Windows.Forms.TabControl;
            if (tc == null) return;

            int nNew = -1;
            for (int i = 0; i < tc.TabPages.Count; i++)
            {
                if (tc.GetTabRect(i).Contains(e.Location))
                {
                    nNew = i;
                    break;
                }
            }

            if (nNew == m_nHoverTabIdx) return;

            int nOld = m_nHoverTabIdx;
            m_nHoverTabIdx = nNew;
            if (nOld >= 0 && nOld < tc.TabPages.Count) tc.Invalidate(tc.GetTabRect(nOld));
            if (nNew >= 0) tc.Invalidate(tc.GetTabRect(nNew));

            tc.Cursor = (nNew >= 0 && nNew != tc.SelectedIndex) ? Cursors.Hand : Cursors.Default;
        }

        /// <summary>鼠标离开页签栏（进了页面内容区或窗体）：取消悬停高亮并恢复默认光标</summary>
        private void tabControl1_MouseLeave(object sender, EventArgs e)
        {
            //===== 2026-12-19 修改：本窗体同时 using DevComponents.DotNetBar 和 System.Windows.Forms，
            //      两者都有 TabControl / Padding 等同名类型，CS0104 不明确引用 → 新加的代码里统一写全名 =====
            System.Windows.Forms.TabControl tc = sender as System.Windows.Forms.TabControl;
            if (tc == null || m_nHoverTabIdx < 0) return;

            int nOld = m_nHoverTabIdx;
            m_nHoverTabIdx = -1;
            if (nOld < tc.TabPages.Count) tc.Invalidate(tc.GetTabRect(nOld));
            tc.Cursor = Cursors.Default;
        }

        /// <summary>
        /// dgv_A3 外观美化：蓝底白字表头（32 高、微软雅黑加粗居中）、单元格只留浅灰横线、
        /// 白底 + 浅蓝斑马纹、选中浅蓝底黑字、行高 23→28、列宽按原比例铺满、开双缓冲防闪。
        /// 不改列格式/列宽比例/编辑行为，示教逻辑完全不变。
        /// </summary>
        private void InitTeachGridStyle()
        {
            if (this.dgv_A3 == null) return;

            // 边框：旧 BorderStyle=None（四周靠 panel1 灰底当边框，显得脏）；改固定细边框
            this.dgv_A3.BorderStyle = BorderStyle.FixedSingle;
            this.dgv_A3.BackgroundColor = Color.White;
            this.dgv_A3.GridColor = Color.FromArgb(220, 226, 234);
            this.dgv_A3.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgv_A3.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            this.dgv_A3.EnableHeadersVisualStyles = false;

            // 表头：旧 ColumnHeadersHeight=30、系统默认灰底黑字；改蓝底白字
            this.dgv_A3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_A3.ColumnHeadersHeight = 32;
            DataGridViewCellStyle header = this.dgv_A3.ColumnHeadersDefaultCellStyle;
            header.BackColor = Color.FromArgb(47, 111, 176);
            header.ForeColor = Color.White;
            header.SelectionBackColor = Color.FromArgb(47, 111, 176);
            header.SelectionForeColor = Color.White;
            header.Alignment = DataGridViewContentAlignment.MiddleCenter;
            header.Font = new Font("微软雅黑", 9F, FontStyle.Bold);
            header.Padding = new System.Windows.Forms.Padding(0);

            // 数据区：旧版无字体/底色设置（系统默认 宋体9 灰白）；改微软雅黑 9 + 斑马纹 + 浅蓝选中
            DataGridViewCellStyle cell = this.dgv_A3.DefaultCellStyle;
            cell.Font = new Font("微软雅黑", 9F);
            cell.BackColor = Color.White;
            cell.ForeColor = Color.FromArgb(37, 48, 59);
            cell.SelectionBackColor = Color.FromArgb(214, 230, 247);
            cell.SelectionForeColor = Color.Black;
            cell.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.dgv_A3.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 249, 252);
            this.dgv_A3.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 230, 247);
            this.dgv_A3.RowTemplate.Height = 28;
            for (int i = 0; i < this.dgv_A3.Rows.Count; i++) this.dgv_A3.Rows[i].Height = 28;

            // 列宽：旧版各列固定宽合计 800（表格宽 831，右侧空一条）；按原宽度比例设置 FillWeight 后铺满
            foreach (DataGridViewColumn col in this.dgv_A3.Columns)
            {
                if (col.Width > 0) col.FillWeight = col.Width;
            }
            this.dgv_A3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // 双缓冲：刷新/重绘表格时不闪
            System.Reflection.PropertyInfo pi = typeof(DataGridView).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (pi != null) pi.SetValue(this.dgv_A3, true, null);
        }

        private void InitTeachGrid()
        {
            try
            {
                //===== 2026-12-19 新增：先把表格样式刷成统一蓝头/斑马纹风格，再绑事件、设格式 =====
                this.InitTeachGridStyle();

                this.dgv_A3.DataError -= dgv_A3_DataError;      // 先解绑，防止重复进窗口挂两次
                this.dgv_A3.DataError += dgv_A3_DataError;

                //===== 2026-11-28 新增：选中行 -> 在左边 Halcon 窗口画出该行的点胶轨迹直线 =====
                this.dgv_A3.SelectionChanged -= dgv_A3_SelectionChanged;
                this.dgv_A3.SelectionChanged += dgv_A3_SelectionChanged;

                // 单元格改完也重画一次，示教时能边改数字边看线跑到哪
                this.dgv_A3.CellEndEdit -= dgv_A3_CellEndEdit;
                this.dgv_A3.CellEndEdit += dgv_A3_CellEndEdit;

                SetColFormat("col_StartX_A3");
                SetColFormat("col_StartY_A3");
                SetColFormat("col_EndX_A3");
                SetColFormat("col_EndY_A3");
                //===== 2026-12-18 新增：4 个轨迹参数列也按 3 位小数显示 =====
                SetColFormat("col_Speed_A3");
                SetColFormat("col_DispenseZ_A3");
                SetColFormat("col_TempSpeed_A3");
                SetColFormat("col_TempZ_A3");
                //===== 2026-12-19 新增：开胶距离 / 关胶距离两列也按 3 位小数显示 =====
                SetColFormat("col_OpenDis_A3");
                SetColFormat("col_CloseDis_A3");
                //===== 2026-12-21 新增：X/Y 补偿两列也按 3 位小数显示 =====
                SetColFormat("col_XOffset_A3");
                SetColFormat("col_YOffset_A3");
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("点胶示教表格初始化失败", ex);
            }
        }

        private void SetColFormat(string strColName)
        {
            if (this.dgv_A3 == null || !this.dgv_A3.Columns.Contains(strColName)) return;
            this.dgv_A3.Columns[strColName].DefaultCellStyle.Format = "0.000";
        }

        private void dgv_A3_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            // 单元格值不在下拉项里时，DataGridView 默认会弹一个英文错误框，现场会吓人；
            // 这里吞掉，真正的问题交给保存前的数字校验去提示。
            e.ThrowException = false;
        }

        //===== 2026-11-28 新增：选中 dgv_A3 某一行 -> 在左侧 Halcon 窗口画出这一行的点胶轨迹 =====
        //  表格里的 X 是图像列(col)、Y 是图像行(row)，Halcon 的 Line/Cross 参数顺序都是 (Row,Column)，别写反。
        //  线走 hObjectWithColorList，窗口缩放/拖动后 repaint 还会重画出来；
        //  换行时先 clear 再画，保证窗口里同时只有当前这一条，不会几条线叠在一起分不清。

        /// <summary>当前窗口上显示的是第几行（0 基），-1 表示没显示</summary>
        private int m_nShowLineRowIdx = -1;

        private void dgv_A3_SelectionChanged(object sender, EventArgs e)
        {
            ShowSelectRowLine();
        }

        /// <summary>单元格编辑结束：如果改的就是当前显示的那一行，线跟着动</summary>
        private void dgv_A3_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (this.dgv_A3.CurrentRow != null && this.dgv_A3.CurrentRow.Index == m_nShowLineRowIdx)
            {
                ShowSelectRowLine();
            }
        }

        /// <summary>
        /// 取 dgv_A3 当前行的 起点X/Y -> 终点X/Y，在 Halcon 窗口画直线，
        /// 起点画黄十字、终点画红十字（十字斜一点好分清哪头是终点）。
        /// 四个坐标全是 0（这行还没示教）就不画，只把窗口恢复干净。
        /// </summary>
        private void ShowSelectRowLine()
        {
            if (TrayCamHWC == null || TrayCamHW == null || this.dgv_A3 == null) return;

            try
            {
                m_nShowLineRowIdx = -1;
                int nRow = this.dgv_A3.CurrentRow == null ? -1 : this.dgv_A3.CurrentRow.Index;
                if (nRow >= 0 && nRow < this.dgv_A3.Rows.Count)
                {
                    DataGridViewRow row = this.dgv_A3.Rows[nRow];


                    //===== 2026-12-06 修改：原来直接 ROI_LineCheckList[nRow] 取，列表比行数短时一样会抛异常，
                    //                      统一走 GetOrCreateRoiLine 兜底（不够就补）。
                    //                      旧代码：HTuple ht = ROI_LineCheckList[nRow].getROIData();
                    //=====
                    ROILine roiCur = GetOrCreateRoiLine(nRow);
                    HTuple ht = roiCur.getROIData();
                    if (ht[0].D != 0.0 && ht[1].D != 0.0 && ht[2].D != 0.0)
                    {
                        //===== 2026-12-06 修改：改用当前行对应的那条 ROI（旧行见上面注释）=====
                        //ROICont.setROIShape(ROI_LineCheckList[nRow]);
                        ROICont.setROIShape(roiCur);
                        ROICont.setDrawColor("red", "green", "blue");
                        ROICont.mouseDownAction(ht[1].D, ht[0].D);
                        ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                    }
                    else
                    {

                        //ROI_LineCheckList[_para.IndexNum].createLine(Camera.ImgWidth / 2, Camera.ImgHeight / 2, Camera.ImgWidth / 2 + 100, Camera.ImgHeight / 2);
                        roiCur.createLine(Camera.ImgWidth / 2, Camera.ImgHeight / 2, Camera.ImgWidth / 2 + 100, Camera.ImgHeight / 2);
                        ROICont.setDrawColor("red", "green", "blue");
                        //===== 2026-12-06 修改：改用当前行对应的那条 ROI（旧行见上面注释）=====
                        //ROICont.setROIShape(ROI_LineCheckList[_para.IndexNum]);
                        ROICont.setROIShape(roiCur);
                        ROICont.mouseDownAction(Camera.ImgWidth / 2, Camera.ImgHeight / 2);
                        ROICont.setROIMode(ROIController.MODE_ROI_NONE);

                    }
                    
                }
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("显示选中行点胶轨迹失败", ex);
            }
        }

        /// <summary>
        /// 2026-12-06 新增：取 ROI_LineCheckList 第 nIdx 条（0 基），不够长就先补到 nIdx + 1 条。
        /// List 对超出 Count 的下标赋值会抛 ArgumentOutOfRangeException，
        /// 「增加轨迹」以前就是在这里失败、又被 catch 吞掉的。
        /// </summary>
        private ROILine GetOrCreateRoiLine(int nIdx)
        {
            if (nIdx < 0) nIdx = 0;

            while (ROI_LineCheckList.Count <= nIdx)
            {
                ROI_LineCheckList.Add(new ROILine());
            }

            if (ROI_LineCheckList[nIdx] == null)
            {
                ROI_LineCheckList[nIdx] = new ROILine();
            }
            return ROI_LineCheckList[nIdx];
        }

        /// <summary>读 ini → 参数对象（读不到就按类里的默认 IndexNum 生成空轨迹）</summary>
        private void ReadTeachPara()
        {
            //_para.ReadFromFile(Machine.MachineParaFolder);
            _para.EnsureLines();                          // 兜底：条数和字典对不上时补齐，表格里不会出现 null

            double row, col, row2, col2;
            for (int i = 0; i < _para.DispenMovePara.Count; i++)
            {
                ROILine RoiLine= new ROILine();

                row = _para.DispenMovePara[i + 1].StartImgeY;
                col = _para.DispenMovePara[i + 1].StartImgeX;
                row2 = _para.DispenMovePara[i + 1].EndImgeY;
                col2 = _para.DispenMovePara[i + 1].EndImgex;

                if (row == 0 && col == 0 && row2 == 0 && col2 == 0)
                {
                    RoiLine.createLine(Camera.ImgWidth / 2, Camera.ImgHeight / 2, Camera.ImgWidth / 2 + 100, Camera.ImgHeight / 2);
                }
                else
                {
                    RoiLine.createLine(row, col, row2, col2);
                }

                ROI_LineCheckList.Add(RoiLine);

            }
        }

        /// <summary>参数对象 → 表格</summary>
        private void ShowTeachParaToGrid()
        {
            dIn_StandCol.Value=_para.MarkImageX ;
            dIn_StandRow.Value=_para.MarkImageY ;
            ReadTeachPara();

            if (this.dgv_A3 == null) return;

            this.dgv_A3.Rows.Clear();

            for (int i = 1; i <= _para.IndexNum; i++)
            {
                LinePara lp;
                if (!_para.DispenMovePara.TryGetValue(i, out lp) || lp == null)
                {
                    lp = new LinePara();
                }

                int nRow = this.dgv_A3.Rows.Add();
                DataGridViewRow row = this.dgv_A3.Rows[nRow];

                row.Cells["col_LineNo_A3"].Value = i;
                row.Cells["col_StartX_A3"].Value = lp.StartImgeX;
                row.Cells["col_StartY_A3"].Value = lp.StartImgeY;
                row.Cells["col_StartAct_A3"].Value = ActTextOf(lp.StartStation);
                row.Cells["col_EndX_A3"].Value = lp.EndImgex;
                row.Cells["col_EndY_A3"].Value = lp.EndImgeY;
                row.Cells["col_EndAct_A3"].Value = ActTextOf(lp.EndStation);
                //===== 2026-12-18 新增：4 个轨迹参数回填到表格（空/旧数据由 LinePara 默认值兜底：速度2/高度0/过渡速度2/过渡高度0）=====
                row.Cells["col_Speed_A3"].Value = lp.Speed;
                row.Cells["col_DispenseZ_A3"].Value = lp.Zpos;
                row.Cells["col_TempSpeed_A3"].Value = lp.TempSpeed;
                row.Cells["col_TempZ_A3"].Value = lp.TempZpos;
                //===== 2026-12-19 新增：开胶距离 / 关胶距离回填到表格（老 ini 没这键时是 0）=====
                row.Cells["col_OpenDis_A3"].Value = lp.DispensOpenDis;
                row.Cells["col_CloseDis_A3"].Value = lp.DispensCloseDis;
                //===== 2026-12-21 新增：X/Y 补偿回填到表格（老 ini 没这键时是 0）=====
                row.Cells["col_XOffset_A3"].Value = lp.XOffset;
                row.Cells["col_YOffset_A3"].Value = lp.YOffset;
                row.Cells["col_LineEnd_Z"].Value = lp.TempEndZpos;
            }
        }

        /// <summary>
        /// 表格 → 参数对象。
        /// bStrict = true：遇到非数字就提示并返回 false（保存用，避免把脏数据静默变成 0）；
        /// bStrict = false：非数字按 0 处理（留给以后批量操作时用）。
        /// </summary>
        private bool CollectTeachParaFromGrid(bool bStrict)
        {
            if (this.dgv_A3 == null) return false;

            this.dgv_A3.EndEdit();          // 正在编辑的单元格先提交，否则取到的是旧值

            int nRow = this.dgv_A3.Rows.Count;
            _para.IndexNum = nRow;
            _para.DispenMovePara.Clear();

            for (int i = 0; i < nRow; i++)
            {
                DataGridViewRow row = this.dgv_A3.Rows[i];
                LinePara lp = new LinePara();

                double d = 0;
                bool ok = true;

                ok = TryGetCell(row, "col_StartX_A3", out d);
                if (!ok && bStrict) { ShowCellError(i, "col_StartX_A3", "起点X"); return false; }
                lp.StartImgeX = ok ? d : 0;

                ok = TryGetCell(row, "col_StartY_A3", out d);
                if (!ok && bStrict) { ShowCellError(i, "col_StartY_A3", "起点Y"); return false; }
                lp.StartImgeY = ok ? d : 0;

                lp.StartStation = ActValueOf(row.Cells["col_StartAct_A3"].Value);

                ok = TryGetCell(row, "col_EndX_A3", out d);
                if (!ok && bStrict) { ShowCellError(i, "col_EndX_A3", "终点X"); return false; }
                lp.EndImgex = ok ? d : 0;

                ok = TryGetCell(row, "col_EndY_A3", out d);
                if (!ok && bStrict) { ShowCellError(i, "col_EndY_A3", "终点Y"); return false; }
                lp.EndImgeY = ok ? d : 0;

                lp.EndStation = ActValueOf(row.Cells["col_EndAct_A3"].Value);

                //===== 2026-12-18 新增：从表格取 4 个轨迹参数（非数字提示并返回 false；空单元格按 0 算，与坐标列一致）=====
                ok = TryGetCell(row, "col_Speed_A3", out d);
                if (!ok && bStrict) { ShowCellError(i, "col_Speed_A3", "点胶速度"); return false; }
                lp.Speed = ok ? d : lp.Speed;

                ok = TryGetCell(row, "col_DispenseZ_A3", out d);
                if (!ok && bStrict) { ShowCellError(i, "col_DispenseZ_A3", "点胶高度"); return false; }
                lp.Zpos = ok ? d : lp.Zpos;

                ok = TryGetCell(row, "col_TempSpeed_A3", out d);
                if (!ok && bStrict) { ShowCellError(i, "col_TempSpeed_A3", "过渡速度"); return false; }
                lp.TempSpeed = ok ? d : lp.TempSpeed;

                ok = TryGetCell(row, "col_TempZ_A3", out d);
                if (!ok && bStrict) { ShowCellError(i, "col_TempZ_A3", "起始高度"); return false; }
                lp.TempZpos = ok ? d : lp.TempZpos;

                //===== 2026-12-19 新增：从表格取开胶距离 / 关胶距离（空单元格按 0，非数字提示并返回 false）=====
                ok = TryGetCell(row, "col_OpenDis_A3", out d);
                if (!ok && bStrict) { ShowCellError(i, "col_OpenDis_A3", "开胶距离"); return false; }
                lp.DispensOpenDis = ok ? d : lp.DispensOpenDis;

                ok = TryGetCell(row, "col_CloseDis_A3", out d);
                if (!ok && bStrict) { ShowCellError(i, "col_CloseDis_A3", "关胶距离"); return false; }
                lp.DispensCloseDis = ok ? d : lp.DispensCloseDis;

                //===== 2026-12-21 新增：从表格取 X/Y 补偿（空单元格按 0，非数字提示并返回 false）=====
                ok = TryGetCell(row, "col_XOffset_A3", out d);
                if (!ok && bStrict) { ShowCellError(i, "col_XOffset_A3", "X补偿"); return false; }
                lp.XOffset = ok ? d : lp.XOffset;

                ok = TryGetCell(row, "col_YOffset_A3", out d);
                if (!ok && bStrict) { ShowCellError(i, "col_YOffset_A3", "Y补偿"); return false; }
                lp.YOffset = ok ? d : lp.YOffset;

                ok = TryGetCell(row, "col_LineEnd_Z", out d);
                if (!ok && bStrict) { ShowCellError(i, "col_LineEnd_Z", "终点高度"); return false; }
                lp.TempEndZpos = ok ? d : lp.TempEndZpos;

                _para.DispenMovePara[i + 1] = lp;      // 行号即 key（1 基）
            }
            return true;
        }

        /// <summary>取单元格的数值：空单元格按 0 算（新增行还没填），非数字返回 false</summary>
        private bool TryGetCell(DataGridViewRow row, string strColName, out double d)
        {
            d = 0;
            if (row == null || !this.dgv_A3.Columns.Contains(strColName)) return true;

            object v = row.Cells[strColName].Value;
            if (v == null) return true;

            string str = v.ToString().Trim();
            if (str.Length == 0) return true;

            return double.TryParse(str, out d);
        }

        private void ShowCellError(int nRow, string strColName, string strTitle)
        {
            Form_Main.Instance().ShowMessage("第 " + (nRow + 1) + " 条的「" + strTitle + "」不是有效数字，请改好再保存。");
            if (this.dgv_A3.Columns.Contains(strColName))
            {
                this.dgv_A3.CurrentCell = this.dgv_A3.Rows[nRow].Cells[strColName];
            }
        }

        /// <summary>动作值 → 下拉文本（越界按"无动作"）</summary>
        private static string ActTextOf(int n)
        {
            if (n < 0 || n >= ActTexts.Length) return ActTexts[0];
            return ActTexts[n];
        }

        /// <summary>下拉文本 → 动作值（认不出按 0）</summary>
        private static int ActValueOf(object cellValue)
        {
            if (cellValue == null) return 0;

            string str = cellValue.ToString().Trim();
            for (int i = 0; i < ActTexts.Length; i++)
            {
                if (ActTexts[i] == str) return i;
            }

            int v = 0;
            if (int.TryParse(str, out v) && v >= 0 && v < ActTexts.Length) return v;
            return 0;
        }

        /// <summary>4 个坐标全 0 视为"还没示教"，保存前统计一下给个提醒</summary>
        private int CountUnTaughtLines()
        {
            int n = 0;
            for (int i = 1; i <= _para.IndexNum; i++)
            {
                LinePara lp;
                if (!_para.DispenMovePara.TryGetValue(i, out lp) || lp == null)
                {
                    n++;
                    continue;
                }
                if (Math.Abs(lp.StartImgeX) < 1e-6 && Math.Abs(lp.StartImgeY) < 1e-6
                    && Math.Abs(lp.EndImgex) < 1e-6 && Math.Abs(lp.EndImgeY) < 1e-6)
                {
                    n++;
                }
            }
            return n;
        }

        /// <summary>保存示教数据：取表格 → 检查未示教 → 写 ini</summary>
        public bool SaveTeachPara()
        {
            if (!CollectTeachParaFromGrid(true)) return false;

            GetParaFromUI();

            int nUnTaught = CountUnTaughtLines();
            if (nUnTaught > 0)
            {
                DialogResult dr = MessageBox.Show(
                    "有 " + nUnTaught + " 条轨迹的起点/终点坐标都是 0（看起来还没示教）。\r\n仍然保存吗？",
                    "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2, MessageBoxOptions.ServiceNotification);
                if (dr != DialogResult.Yes) return false;
            }

         


            bool bOk = _para.WriteToFile(CPath.ProductFolderPath);
            if (bOk)
            {
                C_MessageBoxTimeOut.Show($"【{_para.SecHead}】点胶示教参数保存成功!", "提示", 900);
            }
            else
            {
                Form_Main.Instance().ShowMessage($"【{_para.SecHead}】点胶示教参数保存失败!" );
            }
            return bOk;
        }

        /// <summary>【增加轨迹】：先收表格 → 条数+1 → 重建表格并定位到新行</summary>
        private void btn_AddLine_Click(object sender, EventArgs e)
        {
            try
            {
                if (!CollectTeachParaFromGrid(true)) return;

                if (_para.IndexNum >= DisPenseTeachPara.MaxLine)
                {
                    Form_Main.Instance().ShowMessage("轨迹条数已达上限 " + DisPenseTeachPara.MaxLine + " 条。");
                    return;
                }

                _para.IndexNum++;
                _para.DispenMovePara[_para.IndexNum] = new LinePara();
                //===== 2026-12-06 修改：原代码给 List<ROILine> 直接用下标赋值，Count 只有 6 时下标 6/7 必然越界，
                //                      异常被下面的 catch 吞掉，表现就是「增加轨迹」一直加不上、只看得到一条日志。
                //                      另外列表是 0 基、线号是 1 基，新行对应的下标应为 IndexNum - 1。
                //                      旧代码：ROI_LineCheckList[_para.IndexNum] = new ROILine();
                //=====
                ROILine roiNew = GetOrCreateRoiLine(_para.IndexNum - 1);

                //===== 2026-12-06 修改：改用本次新建的那条 ROI（旧行见上面注释）=====
                //HTuple ht = ROI_LineCheckList[_para.IndexNum].getROIData();
                HTuple ht = roiNew.getROIData();

                if (ht[0].D != 0.0 && ht[1].D != 0.0 && ht[2].D != 0.0)
                {
                    //===== 2026-12-06 修改：同上，改用本次新建的那条 ROI（旧行见上面注释）=====
                    //ROICont.setROIShape(ROI_LineCheckList[_para.IndexNum]);
                    ROICont.setROIShape(roiNew);
                    ROICont.setDrawColor("red", "green", "blue");
                    ROICont.mouseDownAction(ht[1].D, ht[0].D);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);
                }
                else
                {

                    //===== 2026-12-06 修改：改用本次新建的那条 ROI（旧行见上面注释）=====
                    //ROI_LineCheckList[_para.IndexNum].createLine(Camera.ImgWidth / 2, Camera.ImgHeight / 2, Camera.ImgWidth / 2 + 100, Camera.ImgHeight / 2);
                    roiNew.createLine(Camera.ImgWidth / 2, Camera.ImgHeight / 2, Camera.ImgWidth / 2 + 100, Camera.ImgHeight / 2);
                    ROICont.setDrawColor("red", "green", "blue");
                    //===== 2026-12-06 修改：同上，改用本次新建的那条 ROI（旧行见上面注释）=====
                    //ROICont.setROIShape(ROI_LineCheckList[_para.IndexNum]);
                    ROICont.setROIShape(roiNew);
                    ROICont.mouseDownAction(Camera.ImgWidth / 2, Camera.ImgHeight / 2);
                    ROICont.setROIMode(ROIController.MODE_ROI_NONE);

                }

                this.ShowTeachParaToGrid();

                int nRow = this.dgv_A3.Rows.Count - 1;
                if (nRow >= 0)
                {
                    this.dgv_A3.ClearSelection();
                    this.dgv_A3.CurrentCell = this.dgv_A3.Rows[nRow].Cells["col_StartX_A3"];
                    this.dgv_A3.Rows[nRow].Selected = true;
                }
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("增加轨迹失败", ex);
            }
        }

        /// <summary>【删除轨迹】：删掉选中行，后面各条自动前移，线号重排（key 保持 1..N 连续）</summary>
        private void btn_DelLine_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgv_A3.Rows.Count <= 0)
                {
                    Form_Main.Instance().ShowMessage("表格里没有可删除的轨迹。");
                    return;
                }

                if (!CollectTeachParaFromGrid(true)) return;

                int nRow = this.dgv_A3.CurrentRow == null ? -1 : this.dgv_A3.CurrentRow.Index;
                if (nRow < 0 || nRow >= _para.IndexNum)
                {
                    Form_Main.Instance().ShowMessage("请先选中要删除的那一行。");
                    return;
                }

                DialogResult dr = MessageBox.Show("确定删除第 " + (nRow + 1) + " 条轨迹吗？",
                    "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2, MessageBoxOptions.ServiceNotification);
                if (dr != DialogResult.Yes) return;

                Dictionary<int, LinePara> dicNew = new Dictionary<int, LinePara>();
                int nNew = 0;
                for (int i = 1; i <= _para.IndexNum; i++)
                {
                    if (i == nRow + 1) continue;        // 跳过被删的那条

                    LinePara lp;
                    if (!_para.DispenMovePara.TryGetValue(i, out lp)) lp = new LinePara();

                    nNew++;
                    dicNew[nNew] = lp;
                }

                _para.DispenMovePara.Clear();
                foreach (KeyValuePair<int, LinePara> kv in dicNew)
                {
                    _para.DispenMovePara[kv.Key] = kv.Value;
                }
                _para.IndexNum = nNew;

                this.ShowTeachParaToGrid();

                if (this.dgv_A3.Rows.Count > 0)
                {
                    int nSel = Math.Min(nRow, this.dgv_A3.Rows.Count - 1);
                    this.dgv_A3.ClearSelection();
                    this.dgv_A3.CurrentCell = this.dgv_A3.Rows[nSel].Cells["col_StartX_A3"];
                    this.dgv_A3.Rows[nSel].Selected = true;
                }
            }
            catch (Exception ex)
            {
                Logger.GetInstance().Error("删除轨迹失败", ex);
            }
        }

        //========================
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
            }
            catch (Exception ex)
            {
                return false;
            }



        }

        private void btn_UpdateLine_Click(object sender, EventArgs e)
        {
            int nRow = this.dgv_A3.CurrentRow == null ? -1 : this.dgv_A3.CurrentRow.Index;
            if (nRow >= 0 && nRow < this.dgv_A3.Rows.Count)
            {
                DataGridViewRow row = this.dgv_A3.Rows[nRow];

                HTuple ht = ROI_LineCheckList[nRow].getROIData();

                dgv_A3.Rows[nRow].Cells[1].Value = ht[1].D;
                dgv_A3.Rows[nRow].Cells[2].Value = ht[0].D;

                dgv_A3.Rows[nRow].Cells[4].Value = ht[3].D;
                dgv_A3.Rows[nRow].Cells[5].Value = ht[2].D;

            }
        }

        private void BtGetBaseMark_Click(object sender, EventArgs e)
        {
            dIn_StandCol.Value = InspectGlue.AlgoReasult.Col[0];
            dIn_StandRow.Value = InspectGlue.AlgoReasult.Row[0];
        }

        private void buttonX1_Click(object sender, EventArgs e)
        {
            Camera.m_BeforeImg = CameraImg;
            InspectGlue.AlgoProcess(Camera, 0);
            InspectGlue.AutoWindowDisplay(this.hWindow_Final1, Camera, 12, 0);
        }

        private void Bt_Refresh_Click(object sender, EventArgs e)
        {
            HHomMat2D hHomMat2D = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));
            hHomMat2D.VectorAngleToRigid(_para.MarkImageY, _para.MarkImageX, 0, InspectGlue.AlgoReasult.Row[0], InspectGlue.AlgoReasult.Col[0], InspectGlue.AlgoReasult.Rad[0]);
            _para.GetNewDispensPos(hHomMat2D);

            for (int j = 0; j < _para.NewDispenMovePara.Count; j++)
            {
                int i = j + 1;
                double row, col, row2, col2;
                row = _para.NewDispenMovePara[i].StartImgeY;
                col = _para.NewDispenMovePara[i].StartImgeX;
                row2 = _para.NewDispenMovePara[i].EndImgeY;
                col2 = _para.NewDispenMovePara[i].EndImgex;
                ROI_LineCheckList[j].createLine(row, col, row2, col2);

                ROICont.setROIShape(ROI_LineCheckList[j]);
                ROICont.setDrawColor("red", "green", "blue");
                ROICont.mouseDownAction(0, 0);
                ROICont.setROIMode(ROIController.MODE_ROI_NONE);
            }
        }


        private void BtImageToWorld_Click(object sender, EventArgs e)
        {
            HHomMat2D hHomMat2D = new HHomMat2D(new HTuple(1, 0, 0, 0, 1, 0));
            hHomMat2D.VectorAngleToRigid(_para.MarkImageY, _para.MarkImageX, 0,721,536, 0);
            _para.GetNewDispensPos(hHomMat2D);
            _para.GetNewWroldPos(0.02);
        }

        public bool StartDispenseMove = false;
        private void StartMove_Click(object sender, EventArgs e)
        {
            //初始换
            MainData.YKGroupA3.Init(MainData.LeftDownGreaseX.m_AxisID, MainData.LeftDownGreaseY.m_AxisID, MainData.LeftDownGreaseZ.m_AxisID);

            System.Threading.Thread.Sleep(200);
            //设置参数
            _para.SetGlobalPos(MainData.YKGroupA3,MainData.Output_左下层涂脂开始);
            System.Threading.Thread.Sleep(200);

            MainData.YKGroupA3.Start();
            StartDispenseMove = true;
        }



        private void timer1_Tick(object sender, EventArgs e)
        {
            if (StartDispenseMove)
            {
                MainData.YKGroupA3.GetStatus();
                if (MainData.YKGroupA3.点胶Status.Done != 0)
                {
                    MainData.YKGroupA3.DeInit();
                    StartDispenseMove = false;
                }

            }




        }
        #region 示教参数优化
        private void btn_UpdateUpImagex_Click_1(object sender, EventArgs e)
        {
            dinTeachUpImageX.Value = InspectGlue.AlgoReasult.Col[0];
            dinTeachUpImageY.Value = InspectGlue.AlgoReasult.Row[0];
        }







        #endregion
    }
}