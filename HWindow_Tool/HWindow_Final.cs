// 版权所有(C) ChoiceTech Corporation。保留所有权利。
// 此代码的发布遵从
// ChoiceTech 公共许可(HY-PL，http://choicetech.cn/hy-pl.html)的条款。
//
//版权所有(C) ChoiceTech Corporation。保留所有权利。

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using HalconDotNet;
using System.Diagnostics;

namespace ChoiceTech.Halcon.Control
{
    /// <summary>
    /// halcon鼠标缩放控件
    /// 
    /// 描述:
    ///      1, 必须首先通过this.HobjectToHimage(HObject hobject)传入图片,此图片称为"背景图"
    ///      2, 有了背景图,就可以通过本控件自定义的 this.DispObj(HObject hObj)显示HObject,类似原方法
    ///      3,默认显示红色,DispObj(HObject hObj,string color)可显示其他颜色
    /// </summary>
    public partial class HWindow_Final : UserControl
    {
        #region 私有变量定义.
        private ContextMenuStrip /**/        hv_MenuStrip;                                    //右键菜单控件
        // 窗体控件右键菜单内容
        ToolStripMenuItem fit_strip;
        ToolStripMenuItem saveImg_strip;
        ToolStripMenuItem saveWindow_strip;
        ToolStripMenuItem barVisible_strip;
        ToolStripMenuItem histogram_strip;
        ToolStripMenuItem crosscurve_strip;
        //ToolStripMenuItem ctrFloat_strip;//显示窗体浮动

        private bool dsp_crosscurve;//

        private HImage  /**/                 hv_image;                                        //缩放时操作的图片  此处千万不要使用hv_image = new HImage(),不然在生成控件dll的时候,会导致无法序列化
        private int /**/                     hv_imageWidth, hv_imageHeight;                   //图片宽,高
        private string /**/                  str_imgSize;                                     //图片尺寸大小 5120X3840
        private bool    /**/                 drawModel = false;                                //绘制模式下,不允许缩放和鼠标右键菜单

        public ViewWindow.ViewWindow         viewWindow;                                  //ViewWindow
        public HWindowControl                hWindowControl;                              //当前halcon窗体控件(全局化)
        public HWindow /**/                  hv_window;                                   //当前halcon窗体控件的句柄(全局化)

        #endregion

        public bool IsOnceShow = false;

        public static bool IsDesignMode()
        {
            bool returnFlag = false;

#if DEBUG
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            {
                returnFlag = true;
            }
            else if (Process.GetCurrentProcess().ProcessName == "devenv")
            {
                returnFlag = true;
            }
#endif

            return returnFlag;
        }

        public HWindow_Final()
        {
            InitializeComponent();
            //
            viewWindow = new ViewWindow.ViewWindow(mCtrl_HWindow);
            hWindowControl = this.mCtrl_HWindow;

            if (!IsDesignMode())
            {
                hv_window = this.mCtrl_HWindow.HalconWindow;
            }

            //              设定鼠标按下时图标的形状
            //              'arrow'  'default' 'crosshair' 'text I-beam' 'Slashed circle' 'Size All'
            //              'Size NESW' 'Size S' 'Size NWSE' 'Size WE' 'Vertical Arrow' 'Hourglass'
            //
            // hv_window.SetMshape("Hourglass");

            fit_strip = new ToolStripMenuItem("适应窗口");
            fit_strip.Click += new EventHandler((s, e) => DispImageFit(mCtrl_HWindow));

            barVisible_strip = new ToolStripMenuItem("显示StatusBar");
            barVisible_strip.CheckOnClick = true;
            barVisible_strip.CheckedChanged += new EventHandler(barVisible_strip_CheckedChanged);
            m_CtrlHStatusLabelCtrl.Visible = true;
            mCtrl_HWindow.Height = this.Height;

            saveImg_strip = new ToolStripMenuItem("保存原始图像");
            saveImg_strip.Click += new EventHandler((s, e) => SaveImage());

            saveWindow_strip = new ToolStripMenuItem("保存窗口缩略图");
            saveWindow_strip.Click += new EventHandler((s, e) => SaveWindowDump());

            histogram_strip = new ToolStripMenuItem("显示直方图(H)");
            histogram_strip.CheckOnClick = true;
            histogram_strip.Checked = false;

            crosscurve_strip= new ToolStripMenuItem("显示十字");
            crosscurve_strip.CheckOnClick = true;
            crosscurve_strip.Checked = false;
            crosscurve_strip.Click += new EventHandler((s, e) => DisplayCrossCurve());

            

            hv_MenuStrip = new ContextMenuStrip();
            hv_MenuStrip.Items.Add(fit_strip);
            hv_MenuStrip.Items.Add(barVisible_strip);
            hv_MenuStrip.Items.Add(new ToolStripSeparator());
            hv_MenuStrip.Items.Add(saveImg_strip);
            hv_MenuStrip.Items.Add(saveWindow_strip);
            hv_MenuStrip.Items.Add(crosscurve_strip);


            barVisible_strip.Enabled = true;
            fit_strip.Enabled = false;
            histogram_strip.Enabled = false;
            saveImg_strip.Enabled = false;
            saveWindow_strip.Enabled = false;

            ///mCtrl_HWindow.ContextMenuStrip = hv_MenuStrip;
            mCtrl_HWindow.ContextMenuStrip = null;
            mCtrl_HWindow.SizeChanged += new EventHandler((s, e) => DispImageFit(mCtrl_HWindow));

            //
            //this.MouseMove += new HMouseEventArgs((s, e) => HWindowControl_HMouseMove());

            //===== 2026-12-17 修改：新增“鼠标选中ROI后方向键按像素微调”（旧代码无此功能，以下均为新增） =====
            // 让本控件自身可获得焦点：点击画面选中ROI后焦点落在本控件上，方向键交给 ProcessCmdKey 处理；
            // 焦点在按钮/输入框时（未点画面）不抢方向键，避免影响 NumericUpDown 等控件的上下键。
            this.SetStyle(ControlStyles.Selectable, true);
            this.TabStop = true;
            mCtrl_HWindow.HMouseDown += new HMouseEventHandler(mCtrl_HWindow_HMouseDown_GetKeyFocus);

            //===== 2026-12-20 修改：P1-1/P1-2 掩膜编辑改为鼠标事件驱动（旧 DrawRegion/WipeRegion 阻塞循环已停用），并挂 30ms 节流补帧定时器 =====
            mCtrl_HWindow.HMouseDown += new HMouseEventHandler(mCtrl_HWindow_PaintMouseDown);
            mCtrl_HWindow.HMouseMove += new HMouseEventHandler(mCtrl_HWindow_PaintMouseMove);
            mCtrl_HWindow.HMouseUp += new HMouseEventHandler(mCtrl_HWindow_PaintMouseUp);
            _paintRenderTimer = new Timer();
            _paintRenderTimer.Interval = 30;
            _paintRenderTimer.Tick += PaintRenderTimer_Tick;

        }

        //===== 2026-12-17 修改：方向键按像素微调当前选中ROI（新增方法） =====
        /// <summary>
        /// 鼠标在图像上按下（选中ROI/拖动ROI）时，把键盘焦点切到本控件，
        /// 这样松开鼠标后直接按方向键就能微调当前选中的ROI。
        /// </summary>
        private void mCtrl_HWindow_HMouseDown_GetKeyFocus(object sender, HMouseEventArgs e)
        {
            if (!this.Focused)
            {
                //优先让本控件获得焦点；若本控件因平台原因无法聚焦，则退而让内部Halcon控件获得焦点（按键会冒泡到本控件的ProcessCmdKey）
                if (!this.Focus())
                {
                    mCtrl_HWindow.Focus();
                }
            }
        }

        //===== 2026-12-17 修改：方向键微调当前选中ROI（新增重写） =====
        /// <summary>
        /// 仅当键盘焦点在本控件（即刚点过图像选中ROI）时处理方向键：
        ///   左右键 = 列方向(Column) 平移；上下键 = 行方向(Row) 平移；
        ///   普通方向键每次 1 个图像像素，Shift+方向键每次 10 个图像像素（快速粗调），按住可连续触发。
        /// 返回 true 表示按键已被消费，交给 ROI 平移；返回 false 走系统默认处理。
        /// </summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            try
            {
                //===== 2026-12-20 修改：P1-5 掩膜编辑中快捷键：Ctrl+Z 撤销、Ctrl+Y/Ctrl+Shift+Z 重做、Esc 取消退出、[ ] 调笔刷大小（新增）=====
                if (_paintEditMode)
                {
                    Keys paintKey = keyData & Keys.KeyCode;
                    bool ctrlDown = (keyData & Keys.Control) == Keys.Control;
                    bool shiftDown = (keyData & Keys.Shift) == Keys.Shift;
                    if (ctrlDown && paintKey == Keys.Z && !shiftDown) { PaintUndo(); return true; }
                    if (ctrlDown && (paintKey == Keys.Y || (paintKey == Keys.Z && shiftDown))) { PaintRedo(); return true; }
                    if (paintKey == Keys.Escape && !ctrlDown) { PaintCancel(); return true; }
                    if (paintKey == Keys.OemOpenBrackets && !ctrlDown) { SetBrushDiameter(_brushDiameter - 1); return true; }
                    if (paintKey == Keys.OemCloseBrackets && !ctrlDown) { SetBrushDiameter(_brushDiameter + 1); return true; }
                }
                Keys key = keyData & Keys.KeyCode;
                // 涂抹/擦除（DrawModel=true）时图像循环在跑，此时不抢方向键
                if (!drawModel && (key == Keys.Left || key == Keys.Right || key == Keys.Up || key == Keys.Down))
                {
                    double step = ((keyData & Keys.Shift) == Keys.Shift) ? 10.0 : 1.0;
                    double dRow = 0.0, dCol = 0.0;

                    switch (key)
                    {
                        case Keys.Left:
                            dCol = -step;
                            break;
                        case Keys.Right:
                            dCol = step;
                            break;
                        case Keys.Up:
                            dRow = -step;
                            break;
                        case Keys.Down:
                            dRow = step;
                            break;
                    }

                    // 只有存在选中的ROI时 nudgeActiveROI 才返回 true；没有选中ROI时按键不消费
                    if (viewWindow != null && viewWindow.nudgeActiveROI(dRow, dCol))
                    {
                        return true;
                    }
                }
            }
            catch (Exception)
            {
                // 按键处理异常不影响正常界面操作
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        void GetGray()
        {

        }

        /// <summary>
        /// "绘制PaintRegion"模式的标志位：  true:表示正在绘制 ,false:表示不在绘制
        /// </summary>
        public bool DrawModel
        {
            get { return drawModel; }
            set
            {
                //缩放控制
                viewWindow.setDrawModel(value);
                //绘制模式 不再试右键
                if (value == true)
                {
                    mCtrl_HWindow.ContextMenuStrip = null;
                }
                else
                {
                    mCtrl_HWindow.ContextMenuStrip = null;
                    //恢复
                    //mCtrl_HWindow.ContextMenuStrip = hv_MenuStrip;
                }
                drawModel = value;
            }
        }

        /// <summary>
        /// 设置image,初始化控件参数
        /// </summary>
        public HImage Image
        {
            get {
                return this.hv_image;
            }
            set
            {
                //===== 2026-12-20 修改：P1-8 编辑掩膜期间被换图（切换图像/工具），先取消编辑退出，避免笔刷坐标与掩膜错位 =====
                if (_paintEditMode)
                    EndPaintEdit(false);
                if (value != null)
                {
                    if (this.hv_image != null)
                    {
                        this.hv_image.Dispose();
                    }

                    this.hv_image = value;
                    hv_image.GetImageSize(out hv_imageWidth, out hv_imageHeight);
                    str_imgSize = String.Format("{0}X{1}", hv_imageWidth, hv_imageHeight);
                    //DispImageFit(mCtrl_HWindow);
                    try
                    {
                        barVisible_strip.Enabled = true;
                        fit_strip.Enabled = true;
                        histogram_strip.Enabled = true;
                        saveImg_strip.Enabled = true;
                        saveWindow_strip.Enabled = true;
                    }
                    catch (Exception)
                    {
                    }
                    // 重置图像显示
                    viewWindow.displayImage(hv_image);
                }
            }
        }

        /// <summary>
        /// 获得halcon窗体控件的句柄
        /// </summary>
        public IntPtr HWindowHalconID
        {
            get { return this.mCtrl_HWindow.HalconID; }
        }

        public HWindowControl getHWindowControl()
        {
            return this.mCtrl_HWindow;
        }

        /// <summary>
        /// 状态条 显示/隐藏 CheckedChanged事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void barVisible_strip_CheckedChanged(object sender, EventArgs e)
        {
            ToolStripMenuItem strip = sender as ToolStripMenuItem;

            this.SuspendLayout();

            if (strip.Checked)
            {
                m_CtrlHStatusLabelCtrl.Visible = true;
                //mCtrl_HWindow.Height = this.Height - m_CtrlHStatusLabelCtrl.Height - m_CtrlHStatusLabelCtrl.Margin.Top - m_CtrlHStatusLabelCtrl.Margin.Bottom;
                mCtrl_HWindow.HMouseMove += HWindowControl_HMouseMove;
            }
            else
            {
                m_CtrlHStatusLabelCtrl.Visible = false;
                //mCtrl_HWindow.Height = this.Height;
                mCtrl_HWindow.HMouseMove -= HWindowControl_HMouseMove;
            }

            //DispImageFit(mCtrl_HWindow);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        void DisplayCrossCurve()
        {
            HTuple row1, col1, row2, col2;
            //生成十字线
            if (this.Image == null)
            {
                var ctrWidth = this.hWindowControl.Width;
                var ctrHeight = this.hWindowControl.Height;
                row1 = new HTuple();
                row1[0] = 0;
                row1[1] = ctrHeight / 2;
                row2 = new HTuple();
                row2[0] = ctrHeight;
                row2[1] = ctrHeight / 2;
                col1 = new HTuple();
                col1[0] = ctrWidth / 2;
                col1[1] = 0;
                col2 = new HTuple();
                col2[0] = ctrWidth / 2;
                col2[1] = ctrWidth;

            }
            else
            {
                this.Image.GetImageSize(out HTuple width, out HTuple height);
                row1 = new HTuple();
                row1[0] = 0;
                row1[1] = height / 2;
                row2 = new HTuple();
                row2[0] = height;
                row2[1] = height / 2;
                col1 = new HTuple();
                col1[0] = width / 2;
                col1[1] = 0;
                col2 = new HTuple();
                col2[0] = width / 2;
                col2[1] = width;
            }
            if (this.crosscurve_strip.Text.Contains("显示十字"))
            {
                this.crosscurve_strip.Text = "取消十字";
                this.crosscurve_strip.Checked = true;
                DispLine("blue", row1[0], col1[0], row2[0], col2[0]);
                DispLine("blue", row1[1], col1[1], row2[1], col2[1]);
            }
            else
            {
                var lineObjs = this.viewWindow._hWndCtrl.hObjectWithColorList.FindAll(prop => prop.GetType() == typeof(ViewROI.Config.HLineObject)) ;
                
                foreach (var item in lineObjs)
                {
                    var line=item as ViewROI.Config.HLineObject;
                    if ((line.Row1 == row1[0]&& line.Row2 == row2[0])|| (line.Row1 == row1[1] && line.Row2 == row2[1]))
                    {
                        this.viewWindow._hWndCtrl.hObjectWithColorList.Remove(line);
                    }
                }
                this.crosscurve_strip.Checked = false;
                this.crosscurve_strip.Text = "显示十字";
                this.viewWindow.resetWindowImage();
            }
        }

        public void showStatusBar()
        {
            barVisible_strip.Checked = true;
        }

        /// <summary>
        /// 保存窗体截图到本地
        /// </summary>
        private void SaveWindowDump()
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PNG图像|*.png|所有文件|*.*";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                if (String.IsNullOrEmpty(sfd.FileName))
                    return;

                //截取窗口图
                HOperatorSet.DumpWindow(this.hWindowControl.HalconWindow, "png best", sfd.FileName);
            }
        }

        /// <summary>
        /// 保存原始图片到本地
        /// </summary>
        private void SaveImage()
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "BMP图像|*.bmp|所有文件|*.*";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                if (String.IsNullOrEmpty(sfd.FileName))
                {
                    return;
                }

                HOperatorSet.WriteImage(hv_image, "bmp", 0, sfd.FileName);
            }
        }

        /// <summary>
        /// 图片适应大小显示在窗体
        /// </summary>
        /// <param name="hw_Ctrl">halcon窗体控件</param>
        public void DispImageFit(HWindowControl hw_Ctrl)
        {
            try
            {
                this.viewWindow.resetWindowImage();
            }
            catch (Exception)
            {

            }
        }


        /// <summary>
        /// 鼠标在空间窗体里滑动,显示鼠标所在位置的灰度值
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HWindowControl_HMouseMove(object sender, HMouseEventArgs e)
        {
            if (hv_image != null)
            {
                try
                {
                    int button_state;
                    double positionX, positionY;
                    string str_value;
                    string str_position;
                    bool _isXOut = true, _isYOut = true;
                    HTuple channel_count;

                    HOperatorSet.CountChannels(hv_image, out channel_count);
                    hv_window.GetMpositionSubPix(out positionY, out positionX, out button_state);
                    str_position = String.Format("Row: {0:0000.0}   Column: {1:0000.0}", positionY, positionX);

                    _isXOut = (positionX < 0 || positionX >= hv_imageWidth);
                    _isYOut = (positionY < 0 || positionY >= hv_imageHeight);

                    if (!_isXOut && !_isYOut)
                    {
                        if ((int)channel_count == 1)
                        {
                            double grayVal;
                            grayVal = hv_image.GetGrayval((int)positionY, (int)positionX);
                            str_value = String.Format("Gray: {0:000}", grayVal);
                        }
                        else if ((int)channel_count == 3)
                        {
                            double grayValRed, grayValGreen, grayValBlue;

                            HImage _RedChannel, _GreenChannel, _BlueChannel;

                            _RedChannel = hv_image.AccessChannel(1);
                            _GreenChannel = hv_image.AccessChannel(2);
                            _BlueChannel = hv_image.AccessChannel(3);

                            grayValRed = _RedChannel.GetGrayval((int)positionY, (int)positionX);
                            grayValGreen = _GreenChannel.GetGrayval((int)positionY, (int)positionX);
                            grayValBlue = _BlueChannel.GetGrayval((int)positionY, (int)positionX);

                            _RedChannel.Dispose();
                            _GreenChannel.Dispose();
                            _BlueChannel.Dispose();

                            str_value = String.Format("R: ({0:000.0}, G:{1:000.0}, B: {2:000.0})", grayValRed, grayValGreen, grayValBlue);
                        }
                        else
                        {
                            str_value = "";
                        }
                        m_CtrlHStatusLabelCtrl.Items[0].Text = str_imgSize + "    " + str_position + "    " + str_value;
                    }
                }
                catch (Exception ex)
                {
                    //不处理
                }
            }

        }
        public void ClearWindow()
        {
            try
            {
                this.Invoke(new Action(
                        () =>
                        {
                            //this.hv_image = null;
                            m_CtrlHStatusLabelCtrl.Visible = true;
                            barVisible_strip.Enabled = false;
                            fit_strip.Enabled = false;
                            histogram_strip.Enabled = false;
                            saveImg_strip.Enabled = false;
                            saveWindow_strip.Enabled = false;

                            mCtrl_HWindow.HalconWindow.ClearWindow();
                            viewWindow.ClearWindow();

                        }
                    ));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }


        public void resetAll()
        {
            viewWindow._hWndCtrl.resetAll();
        }

        public void addIconicVar(HObject img)
        {
            if (img == null || !img.IsInitialized())
            {
                ClearWindow();
                return;
            }

            viewWindow.addIconicVar(img);
        }


        /// <summary>
        /// Hobject转换为的临时Himage,显示背景图
        /// </summary>
        /// <param name="hobject">传递Hobject,必须为图像</param>
        public void HobjectToHimage(HObject hobject)
        {
            if (hobject == null || !hobject.IsInitialized())
            {
                ClearWindow();
                return;
            }

            if (hobject is HImage)
            {
                this.Image = new HImage(hobject);
            }

            // 初次加载图片就按比例显示
            if(IsOnceShow)
            {
                // 第一次加载图像时按比例显示，不加这个判断，画掩膜时无法缩放
                DispImageFit(mCtrl_HWindow);
                IsOnceShow = false;
            }
        }

        #region 缩放后,再次显示传入的HObject


        /// <summary>
        /// 默认红颜色显示
        /// </summary>
        /// <param name="hObj">传入的region.xld,image</param>
        public void DispObj(HObject hObj)
        {
            lock (this)
            {
                viewWindow.displayHobject(hObj, null, false);
            }
        }

        /// <summary>
        /// 重新开辟内存保存 防止被传入的HObject在其他地方dispose后,不能重现
        /// </summary>
        /// <param name="hObj">传入的region.xld,image</param>
        /// <param name="color">颜色</param>
        public void DispObj(HObject hObj, string color,bool isPaint = false)
        {
            lock (this)
            {
                viewWindow.displayHobject(hObj, color, isPaint);
            }
        }

        //public void DispObj(HObject hObj, string color, string strShowMode,bool isPaint = false)
        //{
        //    lock (this)
        //    {
        //        viewWindow.displayHobject(hObj, color, strShowMode, isPaint);
        //    }
        //}


        public void DispTxt(string txt, string color,int row,int col,int size=10)
        {
            lock (this)
            {
               
                viewWindow.DspText(txt, color,row,col,size);
            }

        }

        public void DispLine(string color,int row1,int col1,int row2,int col2)
        {
            lock (this)
            {
                viewWindow.displayLineObj(color, row1, col1,row2,col2);
            }
        }

        public void DispArrow(string color, int row1, int col1, int row2, int col2,int Size)
        {
            lock (this)
            {
                viewWindow.displayArrowObj(color, row1, col1, row2, col2, Size);
            }
        }

        public void DispCross(string color, double row, double col, double Size, double Angle)
        {
            lock (this)
            {
                viewWindow.displayCrossObj(color, (int)row, (int)col, (int)Size, (int)Angle);
            }
        }
        #endregion

        /// <summary>
        /// 鼠标离开事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void mCtrl_HWindow_MouseLeave(object sender, EventArgs e)
        {
            //避免鼠标离开窗口,再返回的时候,图表随着鼠标移动
            viewWindow.mouseleave();
            //===== 2026-12-20 修改：P1-1 掩膜编辑中鼠标移出窗口：未结束的一笔按已画部分收笔，并隐藏笔刷光标 =====
            if (_paintEditMode)
            {
                if (_paintStrokeActive)
                    FinishPaintStroke();
                _paintHoverRow = -1;
                _paintHoverCol = -1;
                RenderPaintScene();
            }
        }

        //===== 2026-12-20 修改：P1-1/P1-2/P1-3/P1-4 原涂抹/擦除阻塞循环实现整段停用，以下逐行注释保留备查；新实现在后面的 #region 掩膜编辑（事件驱动）=====
//        #region 涂抹工具
//        public HObject brush_region { get; set; }//笔刷
//        public HObject final_region { get; set; }//涂抹后的区域
//        //===== 2026-12-20 修改：P0-6 记录涂抹/擦除时的异常信息（原为空 catch 静默吞掉，出错无从查看）=====
//        public string LastPaintError = "";
//
//
//
//
//        public bool SetBrushSize(int w,int h)
//        {
//            try
//            {
//                //===== 2026-12-20 修改：P0-5 非法尺寸（0/负数）直接返回，避免构造无效笔刷 =====
//                if (w <= 0 || h <= 0)
//                    return false;
//                if(final_region==null)
//                    final_region = new HObject();
//                if (this.Image == null)
//                    return false;
//                //获取当前图像的大小
//                this.Image.GetImageSize(out int width, out int height);
//                var imgMidRow = width / 2;
//                var imgMidCol = height / 2;
//                HOperatorSet.GenRectangle1(out HObject rec, imgMidRow, imgMidCol, imgMidRow + w, imgMidCol + h);
//                if (this.brush_region != null && this.brush_region.IsInitialized())
//                    this.brush_region.Dispose();
//                this.brush_region = rec;
//                return true;
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(ex.Message);
//            }
//            return false;
//        }
//        /// <summary>
//        /// 涂抹区域
//        /// </summary>
//        public void DrawRegion()
//        {
//            //===== 2026-12-20 修改：P0-1 防重入，正在绘制时忽略再次触发（避免嵌套循环 Dispose 外层正在使用的笔刷）=====
//            if (this.DrawModel)
//                return;
//            this.DrawModel = true;      //开始绘制
//            this.Focus();
//            HTuple hv_Button ;
//            HTuple hv_Row , hv_Column ;
//            HTuple areaBrush, rowBrush, columnBrush, homMat2D;
//            HTuple window = hv_window;
//
//            HObject brush_region_affine = new HObject();
//            HObject ho_Image = new HObject(this.Image);
//            try
//            {
//                if (!brush_region.IsInitialized())
//                {
//                    MessageBox.Show("请先设置笔刷");
//                    return;
//                }
//                else
//                {
//                    HOperatorSet.AreaCenter(brush_region, out areaBrush, out rowBrush, out columnBrush);
//                }
//                //显示图像
//                this.viewWindow._hWndCtrl.addIconicVar(this.Image);
//                //this.HobjectToHimage(this.Image);
//
//                //HOperatorSet.SetRgba(hv_window, 255, 0, 0, 75);
//                //hv_window.SetDraw("fill");
//                //===== 2026-12-20 修改：P0-4 初始显示颜色统一为 red（原为空字符串，涂抹/擦除前后颜色不一致；旧行保留在下面注释里）=====
//                //this.DispObj(final_region, "", true);
//                this.DispObj(final_region, "red", true);
//
//                #region "循环,等待涂抹"
//                //鼠标状态
//                hv_Button = 0;
//                // 4为鼠标右键
//                while (hv_Button != 4)
//                {
//                    //一直在循环,需要让halcon控件也响应事件,不然到时候跳出循环,之前的事件会一起爆发触发,
//                    Application.DoEvents();
//
//                    hv_Row = -1;
//                    hv_Column = -1;
//
//                    //获取鼠标坐标
//                    try
//                    {
//                        HOperatorSet.GetMposition(window, out hv_Row, out hv_Column, out hv_Button);                        
//                    }
//                    catch (HalconException ex)
//                    {
//                        hv_Button = 0;
//                    }
//                    HOperatorSet.SetSystem("flush_graphic", "false");   //希望绘制的图形能一次性显示，先设置false，再设置true
//                    HOperatorSet.DispObj(ho_Image, window);
//                    if (final_region.IsInitialized())
//                    {
//                        HOperatorSet.DispObj(final_region, window);
//                    }
//                    //check if mouse cursor is over window
//                    if (hv_Row >= 0 && hv_Column >= 0)
//                    {
//                        //仿射变换
//                        HOperatorSet.VectorAngleToRigid(rowBrush, columnBrush, 0, hv_Row, hv_Column, 0, out homMat2D);
//                        brush_region_affine.Dispose();
//                        HOperatorSet.AffineTransRegion(brush_region, out brush_region_affine, homMat2D, "nearest_neighbor");
//                        HOperatorSet.DispObj(brush_region_affine, window);
//
//                        //===== 2026-12-20 修改：P0-3 flush_graphic 恢复移到 if/else 之外，鼠标移出窗口时也提交图形；P0-2 原 DispTxt 每帧向列表追加 HTextObject，改为每帧画临时文字不累积（旧行保留在下面注释里）=====
//                        //HOperatorSet.SetSystem("flush_graphic", "true");
//
//
//                        //this.DispTxt("按下鼠标左键开始作业，右键结束绘画", "red", 200, 200, 20);
//                        this.viewWindow._hWndCtrl.DispTextTemp("按下鼠标左键开始作业，右键结束绘画", "red", 200, 200, 20);
//                        //1为鼠标左键
//                        if (hv_Button == 1)
//                        {
//                            if (final_region.IsInitialized())
//                            {
//                                HObject ExpTmpOutVar_0;
//                                HOperatorSet.Union2(final_region, brush_region_affine, out ExpTmpOutVar_0);
//                                final_region.Dispose();
//                                final_region = ExpTmpOutVar_0;
//                            }
//                            else
//                            {
//                                final_region = new HObject(brush_region_affine);
//                            }
//
//                        }//end if
//                        hv_window.SetDraw("fill");
//                        HOperatorSet.SetRgba(hv_window, 255, 0, 0, 75);
//                    }
//                    else
//                    {
//                        //this.DispTxt("请将鼠标移动到窗口内部","red",300,300,10);
//                    }
//                    //===== 2026-12-20 修改：P0-3 每轮循环末尾统一提交图形（原 true 只在鼠标位于窗口内时才执行，移出后 flush_graphic 一直为 false）=====
//                    HOperatorSet.SetSystem("flush_graphic", "true");
//                    System.Threading.Thread.Sleep(10);
//                }//end while
//                #endregion
//            }
//            catch (Exception ex)
//            {
//                //===== 2026-12-20 修改：P0-6 不再静默吞异常，记录到 LastPaintError（原为空 catch）=====
//                LastPaintError = ex.Message;
//            }
//            finally
//            {
//                //this.HobjectToHimage(this.Image);
//
//                this.viewWindow._hWndCtrl.addIconicVar(this.Image);
//                //hv_window.SetDraw("fill");
//                //HOperatorSet.SetRgba(hv_window, 255, 0, 0, 75);
//                //===== 2026-12-20 修改：P0-4 涂抹结束后与擦除统一用红色显示（原为空字符串，旧行保留在下面注释里）=====
//                //this.DispObj(final_region, "", true);
//                this.DispObj(final_region, "red", true);
//                this.DrawModel = false;     //结束绘制
//            }
//
//        }
//        /// <summary>
//        /// 擦除区域
//        /// </summary>
//        public void WipeRegion()
//        {
//            //===== 2026-12-20 修改：P0-1 防重入，正在绘制时忽略再次触发（避免嵌套循环 Dispose 外层正在使用的笔刷）=====
//            if (this.DrawModel)
//                return;
//            this.DrawModel = true;
//            this.Focus();
//            HTuple hv_Button = null;
//            HTuple hv_Row = null, hv_Column = null;
//            HTuple areaBrush, rowBrush, columnBrush, homMat2D;
//
//
//            HObject brush_region_affine = new HObject();
//            HObject ho_Image = new HObject(this.Image);
//            try
//            {
//                if (!brush_region.IsInitialized())
//                {
//                    MessageBox.Show("请先设置笔刷");
//                    return;
//                }
//                else
//                {
//                    HOperatorSet.AreaCenter(brush_region, out areaBrush, out rowBrush, out columnBrush);
//                }
//                //显示
//                //this.HobjectToHimage(this.Image);
//                //显示图像
//                this.viewWindow._hWndCtrl.addIconicVar(this.Image);
//                //HOperatorSet.SetRgba(hv_window, 255, 0, 0, 75);
//                //hv_window.SetDraw("fill");
//                //===== 2026-12-20 修改：P0-4 初始显示颜色统一为 red（原为空字符串，旧行保留在下面注释里）=====
//                //this.DispObj(final_region, "", true);
//                this.DispObj(final_region, "red", true);
//                //检查final_region是否有效
//                if (!final_region.IsInitialized())
//                {
//                    MessageBox.Show("请先使用画出合适区域,在使用擦除功能");
//                    return;
//                }
//                #region "循环,等待涂抹"
//
//                //鼠标状态
//                hv_Button = 0;
//                // 4为鼠标右键
//                while (hv_Button != 4)
//                {
//                    //一直在循环,需要让halcon控件也响应事件,不然到时候跳出循环,之前的事件会一起爆发触发,
//                    Application.DoEvents();
//                    hv_Row = -1;
//                    hv_Column = -1;
//
//                    //获取鼠标坐标
//                    try
//                    {
//                        HOperatorSet.GetMposition(this.hWindowControl.HalconWindow, out hv_Row, out hv_Column, out hv_Button);
//                    }
//                    catch (HalconException ex)
//                    {
//                        hv_Button = 0;
//                    }
//                    HOperatorSet.SetSystem("flush_graphic", "false");
//                    HOperatorSet.DispObj(ho_Image, this.hWindowControl.HalconWindow);
//                    if (final_region.IsInitialized())
//                    {
//                        HOperatorSet.DispObj(final_region, this.hWindowControl.HalconWindow);
//                    }
//                    //check if mouse cursor is over window
//                    if (hv_Row >= 0 && hv_Column >= 0)
//                    {
//                        //放射变换
//                        HOperatorSet.VectorAngleToRigid(rowBrush, columnBrush, 0, hv_Row, hv_Column, 0, out homMat2D);
//                        brush_region_affine.Dispose();
//                        HOperatorSet.AffineTransRegion(brush_region, out brush_region_affine, homMat2D, "nearest_neighbor");
//                        HOperatorSet.DispObj(brush_region_affine, this.hWindowControl.HalconWindow);
//
//                        //===== 2026-12-20 修改：P0-3 flush_graphic 恢复移到 if/else 之外；P0-2 原 DispTxt 每帧向列表追加 HTextObject，改为每帧画临时文字不累积（旧行保留在下面注释里）=====
//                        //HOperatorSet.SetSystem("flush_graphic", "true");
//
//                        //this.DispTxt("按下鼠标左键开始作业，右键结束绘画", "red", 200, 200, 20);
//                        this.viewWindow._hWndCtrl.DispTextTemp("按下鼠标左键开始作业，右键结束绘画", "red", 200, 200, 20);
//                        //1为鼠标左键
//                        if (hv_Button == 1)
//                        {
//                            if (final_region.IsInitialized())
//                            {
//                                HObject ExpTmpOutVar_0;
//                                HOperatorSet.Difference(final_region, brush_region_affine, out ExpTmpOutVar_0);
//                                final_region.Dispose();
//                                final_region = ExpTmpOutVar_0;
//                            }
//                            else
//                            {
//                                final_region = new HObject(brush_region_affine);
//                            }
//
//                        }//end if
//                        hv_window.SetDraw("fill");
//                        HOperatorSet.SetRgba(hv_window, 255, 0, 0, 75);
//                    }
//                    //===== 2026-12-20 修改：P0-3 循环末尾恢复 flush_graphic 并补 Sleep(10)；原擦除循环无任何延时，DoEvents 空转占满单核，且鼠标移出窗口时 flush 不恢复 =====
//                    HOperatorSet.SetSystem("flush_graphic", "true");
//                    System.Threading.Thread.Sleep(10);
//                }//end while
//                #endregion
//
//            }
//            catch (Exception ex)
//            {
//                //===== 2026-12-20 修改：P0-6 不再静默吞异常，记录到 LastPaintError（原为空 catch）=====
//                LastPaintError = ex.Message;
//            }
//            finally
//            {
//                //this.HobjectToHimage(this.Image);
//                this.viewWindow._hWndCtrl.addIconicVar(this.Image);
//                //hv_window.SetDraw("fill");
//                //HOperatorSet.SetRgba(hv_window, 255, 0, 0, 75);
//                //===== 2026-12-20 修改：P0-4 擦除结束后与涂抹统一用红色显示（原为 "blue"，旧行保留在下面注释里）=====
//                //this.DispObj(final_region, "blue",true);
//                this.DispObj(final_region, "red",true);
//                this.DrawModel = false;
//            }
//
//        }
//        /// <summary>
//        /// 获取当前涂抹区域
//        /// </summary>
//        /// <returns></returns>
//        public HRegion GetPaintRegion()
//        {
//            if(this.final_region != null && this.final_region.IsInitialized())
//            {
//                var region = new HRegion(final_region);
//                return region;
//            }
//            return null;
//        }
//
//        public void SetPaintRegion(HRegion reg)
//        {
//            final_region = reg;
//        }
//        #endregion
        #region 掩膜编辑（P1 事件驱动，2026-12-20 新增）
        //===== 2026-12-20 修改：P1-1 用常驻编辑模式 + 鼠标事件状态机替代原 DrawRegion/WipeRegion 的 while+DoEvents 阻塞循环（旧实现已整段注释保留在上面）=====
        //===== 2026-12-20 修改：P1-2 渲染改为按帧一次性绘制（底图+掩膜+当前笔画预览+笔刷光标），不再往 hObjectWithColorList 塞临时对象 =====
        //===== 2026-12-20 修改：P1-3 笔刷由方形改为圆形（直径=尺寸，单位图像像素），尺寸框改动实时生效 =====
        //===== 2026-12-20 修改：P1-4 新增按笔撤销/重做/清空/取消（撤销栈 20 步）=====

        // 旧字段保留：其它窗体设计器里仍有 this.hWindow_Final1.brush_region = null; / final_region = null; 的赋值，不能删
        public HObject brush_region { get; set; }//笔刷（旧方形笔刷，P1 起不再使用，仅保留兼容设计器赋值）
        public HObject final_region { get; set; }//涂抹后的区域
        public string LastPaintError = "";

        private bool _paintEditMode = false;        //是否处于掩膜编辑模式
        private bool _paintErase = false;           //当前工具：false=涂抹，true=擦除
        private int _brushDiameter = 30;            //笔刷直径（图像像素）
        private bool _paintStrokeActive = false;    //是否正在画一笔
        private double _paintLastRow = -1, _paintLastCol = -1;   //本笔上一个点（图像坐标）
        private double _paintHoverRow = -1, _paintHoverCol = -1; //当前鼠标位置（笔刷光标预览）
        private HObject _paintStrokeRegion = null;  //当前这一笔累计覆盖的区域
        private HObject _paintEntrySnapshot = null; //进入编辑前的掩膜快照（Esc 取消回滚用）
        private List<HObject> _paintUndoStack = new List<HObject>();
        private List<HObject> _paintRedoStack = new List<HObject>();
        private const int PaintUndoMax = 20;
        private DateTime _paintLastRender = DateTime.MinValue;
        private Timer _paintRenderTimer = null;

        public event Action PaintStateChanged;          //编辑状态/工具/撤销可用性变化（窗体据此同步按钮）
        public event Action<int> BrushDiameterChanged;  //笔刷直径变化（键盘 [ ] 调整时通知窗体同步尺寸框）

        public bool InPaintEditMode { get { return _paintEditMode; } }
        public bool PaintEraseMode { get { return _paintErase; } }
        public bool PaintCanUndo { get { return _paintEditMode && _paintUndoStack.Count > 0; } }
        public bool PaintCanRedo { get { return _paintEditMode && _paintRedoStack.Count > 0; } }
        public int BrushDiameter { get { return _brushDiameter; } }

        /// <summary>
        /// 进入掩膜编辑模式；已在编辑中时仅切换工具（涂抹/擦除），不重置快照与撤销栈。
        /// </summary>
        public bool BeginPaintEdit(bool erase)
        {
            try
            {
                if (this.Image == null)
                {
                    LastPaintError = "图像未加载";
                    return false;
                }
                if (final_region == null)
                    final_region = new HObject();
                int w, h;
                this.Image.GetImageSize(out w, out h);
                //旧版在窗体按钮处理器里设置 width/height，P1 统一在这里按当前图像设置
                HSystem.SetSystem((HTuple)"width", w);
                HSystem.SetSystem((HTuple)"height", h);
                if (!_paintEditMode)
                {
                    //真正进入编辑：记录进入前快照（Esc 取消用），清空撤销/重做栈
                    _paintEntrySnapshot = ClonePaintRegion(final_region);
                    ClearPaintStacks();
                    DisposePaintStroke();
                    _paintStrokeActive = false;
                    _paintHoverRow = -1;
                    _paintHoverCol = -1;
                    _paintEditMode = true;
                    this.DrawModel = true;
                }
                else if (_paintStrokeActive)
                {
                    FinishPaintStroke();
                }
                _paintErase = erase;
                this.Focus();
                RenderPaintScene();
                RaisePaintStateChanged();
                return true;
            }
            catch (Exception ex)
            {
                LastPaintError = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// 结束掩膜编辑模式；commit=true 保留本次改动，false 回滚到进入编辑前。
        /// </summary>
        public void EndPaintEdit(bool commit)
        {
            if (!_paintEditMode)
                return;
            try
            {
                if (_paintStrokeActive)
                    FinishPaintStroke();
                if (!commit)
                {
                    if (final_region != null)
                        //final_region.Dispose();
                        DisposePaintObj(final_region);
                    final_region = _paintEntrySnapshot != null ? _paintEntrySnapshot : new HObject();
                    _paintEntrySnapshot = null;
                }
                else if (_paintEntrySnapshot != null)
                {
                    //===== 2026-12-20 修改：P1-4 快照释放加保护 =====
                    //_paintEntrySnapshot.Dispose();
                    DisposePaintObj(_paintEntrySnapshot);
                    _paintEntrySnapshot = null;
                }
                DisposePaintStroke();
                _paintStrokeActive = false;
                _paintHoverRow = -1;
                _paintHoverCol = -1;
                ClearPaintStacks();
                _paintEditMode = false;
                if (_paintRenderTimer != null)
                    _paintRenderTimer.Stop();
                this.DrawModel = false;
                //退出后用统一的掩膜叠加项显示（替换上一份），并整窗重绘恢复其它叠加层和 ROI
                if (this.viewWindow != null && this.viewWindow._hWndCtrl != null)
                {
                    this.viewWindow._hWndCtrl.SetMaskOverlay(final_region, "red");
                    this.viewWindow._hWndCtrl.repaint();
                }
            }
            catch (Exception ex)
            {
                LastPaintError = ex.Message;
            }
            RaisePaintStateChanged();
        }

        /// <summary>
        /// 切换当前工具（涂抹/擦除），不退出编辑模式。
        /// </summary>
        public void SetPaintTool(bool erase)
        {
            if (!_paintEditMode)
                return;
            if (_paintStrokeActive)
                FinishPaintStroke();
            _paintErase = erase;
            RaisePaintStateChanged();
            RenderPaintScene();
        }

        /// <summary>
        /// 设置笔刷直径（图像像素，1~500），编辑中立即生效。
        /// </summary>
        public void SetBrushDiameter(int d)
        {
            if (d < 1) d = 1;
            if (d > 500) d = 500;
            if (d == _brushDiameter)
                return;
            _brushDiameter = d;
            if (_paintEditMode)
            {
                //拖到一半改尺寸：先结束当前笔，避免同一笔前后粗细不一致
                if (_paintStrokeActive)
                    FinishPaintStroke();
                RenderPaintScene();
            }
            Action<int> handler = BrushDiameterChanged;
            if (handler != null)
            {
                try { handler(_brushDiameter); }
                catch (Exception) { }
            }
        }

        /// <summary>
        /// 撤销上一笔。
        /// </summary>
        public void PaintUndo()
        {
            if (!_paintEditMode || _paintStrokeActive)
                return;
            if (_paintUndoStack.Count == 0)
                return;
            try
            {
                _paintRedoStack.Add(ClonePaintRegion(final_region));
                int last = _paintUndoStack.Count - 1;
                HObject prev = _paintUndoStack[last];
                _paintUndoStack.RemoveAt(last);
                if (final_region != null)
                    //final_region.Dispose();
                    DisposePaintObj(final_region);
                final_region = prev;
            }
            catch (Exception ex)
            {
                LastPaintError = ex.Message;
            }
            RenderPaintScene();
            RaisePaintStateChanged();
        }

        /// <summary>
        /// 重做上一次撤销的笔画。
        /// </summary>
        public void PaintRedo()
        {
            if (!_paintEditMode || _paintStrokeActive)
                return;
            if (_paintRedoStack.Count == 0)
                return;
            try
            {
                _paintUndoStack.Add(ClonePaintRegion(final_region));
                if (_paintUndoStack.Count > PaintUndoMax)
                {
                    //===== 2026-12-20 修改：P1-4 撤销栈溢出释放加保护 =====
                    //_paintUndoStack[0].Dispose();
                    DisposePaintObj(_paintUndoStack[0]);
                    _paintUndoStack.RemoveAt(0);
                }
                int last = _paintRedoStack.Count - 1;
                HObject next = _paintRedoStack[last];
                _paintRedoStack.RemoveAt(last);
                if (final_region != null)
                    //final_region.Dispose();
                    DisposePaintObj(final_region);
                final_region = next;
            }
            catch (Exception ex)
            {
                LastPaintError = ex.Message;
            }
            RenderPaintScene();
            RaisePaintStateChanged();
        }

        /// <summary>
        /// 清空整个掩膜（可撤销）；清空后保持“未初始化=无掩膜”的语义，避免保存空 region 影响算法。
        /// </summary>
        public void PaintClear()
        {
            if (!_paintEditMode || _paintStrokeActive)
                return;
            try
            {
                PushPaintUndoSnapshot();
                if (final_region != null)
                    //final_region.Dispose();
                    DisposePaintObj(final_region);
                final_region = new HObject();
            }
            catch (Exception ex)
            {
                LastPaintError = ex.Message;
            }
            RenderPaintScene();
            RaisePaintStateChanged();
        }

        /// <summary>
        /// 取消本次编辑：回滚到进入编辑前的掩膜并退出（Esc）。
        /// </summary>
        public void PaintCancel()
        {
            if (!_paintEditMode)
                return;
            EndPaintEdit(false);
        }

        private HObject ClonePaintRegion(HObject src)
        {
            if (src == null || !src.IsInitialized())
                return new HObject();
            return new HObject(src);
        }

        private void PushPaintUndoSnapshot()
        {
            _paintUndoStack.Add(ClonePaintRegion(final_region));
            if (_paintUndoStack.Count > PaintUndoMax)
            {
                //_paintUndoStack[0].Dispose();
                DisposePaintObj(_paintUndoStack[0]);
                _paintUndoStack.RemoveAt(0);
            }
            //新的一笔开始后重做链失效
            for (int i = 0; i < _paintRedoStack.Count; i++)
                DisposePaintObj(_paintRedoStack[i]);
            _paintRedoStack.Clear();
        }

        private void ClearPaintStacks()
        {
            for (int i = 0; i < _paintUndoStack.Count; i++)
                DisposePaintObj(_paintUndoStack[i]);
            _paintUndoStack.Clear();
            for (int i = 0; i < _paintRedoStack.Count; i++)
                DisposePaintObj(_paintRedoStack[i]);
            _paintRedoStack.Clear();
        }

        //===== 2026-12-20 修改：P1-4 统一释放掩膜对象：撤销栈/快照里可能是未初始化的空 HObject，释放前先判 IsInitialized 避免异常 =====
        private void DisposePaintObj(HObject obj)
        {
            try
            {
                if (obj != null && obj.IsInitialized())
                    obj.Dispose();
            }
            catch (Exception)
            {
            }
        }

        private void DisposePaintStroke()
        {
            if (_paintStrokeRegion != null)
            {
                //===== 2026-12-20 修改：P1-4 统一用带保护的对象释放 =====
                //_paintStrokeRegion.Dispose();
                DisposePaintObj(_paintStrokeRegion);
                _paintStrokeRegion = null;
            }
        }

        /// <summary>
        /// 生成以 (row,col) 为圆心、直径=_brushDiameter 的圆形笔刷。
        /// </summary>
        private HObject GenPaintBrush(double row, double col)
        {
            double rad = _brushDiameter / 2.0;
            if (rad < 0.5) rad = 0.5;
            HObject circle;
            HOperatorSet.GenCircle(out circle, row, col, rad);
            return circle;
        }

        /// <summary>
        /// 把上一坐标到当前坐标之间的轨迹按笔刷半径插值成连续圆点，合并进当前笔画区域，避免快速拖动断点。
        /// </summary>
        private void AddPaintSegment(double r0, double c0, double r1, double c1)
        {
            try
            {
                double rad = _brushDiameter / 2.0;
                if (rad < 0.5) rad = 0.5;
                double dr = r1 - r0;
                double dc = c1 - c0;
                double len = Math.Sqrt(dr * dr + dc * dc);
                int n = 0;
                if (len > 0.0001)
                {
                    //步长不超过 0.7*半径，保证相邻圆点重叠；一次移动过长时上限 300 个点防止卡顿
                    double step = rad * 0.7;
                    n = (int)Math.Ceiling(len / step);
                    if (n > 300) n = 300;
                }
                HObject acc = null;
                try
                {
                    for (int i = 0; i <= n; i++)
                    {
                        double t = n == 0 ? 1.0 : (double)i / n;
                        double r = r0 + dr * t;
                        double c = c0 + dc * t;
                        HObject circle = GenPaintBrush(r, c);
                        if (acc == null)
                        {
                            acc = circle;
                        }
                        else
                        {
                            HObject tmp;
                            HOperatorSet.Union2(acc, circle, out tmp);
                            acc.Dispose();
                            circle.Dispose();
                            acc = tmp;
                        }
                    }
                    if (acc != null)
                    {
                        if (_paintStrokeRegion == null || !_paintStrokeRegion.IsInitialized())
                        {
                            _paintStrokeRegion = acc;
                        }
                        else
                        {
                            HObject tmp;
                            HOperatorSet.Union2(_paintStrokeRegion, acc, out tmp);
                            _paintStrokeRegion.Dispose();
                            _paintStrokeRegion = tmp;
                            acc.Dispose();
                        }
                    }
                }
                catch (Exception ex)
                {
                    LastPaintError = ex.Message;
                    if (acc != null)
                        acc.Dispose();
                }
            }
            catch (Exception ex)
            {
                LastPaintError = ex.Message;
            }
        }

        /// <summary>
        /// 结束当前这一笔并把这一笔合并进 final_region（涂抹=并集，擦除=差集）。
        /// </summary>
        private void FinishPaintStroke()
        {
            if (!_paintStrokeActive)
                return;
            _paintStrokeActive = false;
            try
            {
                if (_paintStrokeRegion != null && _paintStrokeRegion.IsInitialized())
                {
                    if (final_region == null || !final_region.IsInitialized())
                    {
                        //原来没有掩膜：涂抹直接以本笔为掩膜；擦除不会凭空生成掩膜（旧代码此时会把笔刷当掩膜，已修正）
                        if (!_paintErase)
                            final_region = new HObject(_paintStrokeRegion);
                    }
                    else
                    {
                        HObject result;
                        if (_paintErase)
                            HOperatorSet.Difference(final_region, _paintStrokeRegion, out result);
                        else
                            HOperatorSet.Union2(final_region, _paintStrokeRegion, out result);
                        //final_region.Dispose();
                        DisposePaintObj(final_region);
                        final_region = result;
                    }
                }
            }
            catch (Exception ex)
            {
                LastPaintError = ex.Message;
            }
            DisposePaintStroke();
            _paintLastRow = -1;
            _paintLastCol = -1;
            RenderPaintScene();
            RaisePaintStateChanged();
        }

        private void RaisePaintStateChanged()
        {
            Action handler = PaintStateChanged;
            if (handler != null)
            {
                try { handler(); }
                catch (Exception ex) { LastPaintError = ex.Message; }
            }
        }

        private void RequestPaintRender()
        {
            if (!_paintEditMode)
                return;
            DateTime now = DateTime.Now;
            if ((now - _paintLastRender).TotalMilliseconds >= 33)
            {
                if (_paintRenderTimer != null)
                    _paintRenderTimer.Stop();
                RenderPaintScene();
            }
            else if (_paintRenderTimer != null && !_paintRenderTimer.Enabled)
            {
                _paintRenderTimer.Start();
            }
        }

        private void PaintRenderTimer_Tick(object sender, EventArgs e)
        {
            if (_paintRenderTimer != null)
                _paintRenderTimer.Stop();
            if (_paintEditMode)
                RenderPaintScene();
        }

        /// <summary>
        /// 编辑模式下的整帧绘制：底图 → 已提交掩膜(半透明红) → 当前笔画预览(涂抹并集/擦除差集) → 笔刷光标轮廓。
        /// </summary>
        private void RenderPaintScene()
        {
            if (!_paintEditMode || this.Image == null)
                return;
            if (this.viewWindow == null || this.viewWindow._hWndCtrl == null)
                return;
            HTuple window = hv_window;
            _paintLastRender = DateTime.Now;
            try
            {
                HOperatorSet.SetSystem("flush_graphic", "false");
                //1) 底图
                HOperatorSet.DispObj(this.Image, window);
                //2) 掩膜（含当前笔画实时预览）
                bool hasFinal = final_region != null && final_region.IsInitialized();
                bool hasStroke = _paintStrokeRegion != null && _paintStrokeRegion.IsInitialized();
                HObject shown = null;
                try
                {
                    if (hasFinal && hasStroke)
                    {
                        if (_paintErase)
                            HOperatorSet.Difference(final_region, _paintStrokeRegion, out shown);
                        else
                            HOperatorSet.Union2(final_region, _paintStrokeRegion, out shown);
                    }
                    else if (hasFinal)
                    {
                        shown = new HObject(final_region);
                    }
                    else if (hasStroke && !_paintErase)
                    {
                        shown = new HObject(_paintStrokeRegion);
                    }
                    if (shown != null && shown.IsInitialized())
                    {
                        HOperatorSet.SetDraw(window, "fill");
                        HOperatorSet.SetColor(window, "red");
                        HOperatorSet.SetRgba(window, 255, 0, 0, 75);
                        HOperatorSet.DispObj(shown, window);
                    }
                }
                finally
                {
                    if (shown != null)
                        shown.Dispose();
                }
                //3) 笔刷光标（实际落笔范围）
                if (_paintHoverRow >= 0 && _paintHoverCol >= 0)
                {
                    double rad = _brushDiameter / 2.0;
                    if (rad < 0.5) rad = 0.5;
                    HObject cursor;
                    HOperatorSet.GenCircle(out cursor, _paintHoverRow, _paintHoverCol, rad);
                    try
                    {
                        HOperatorSet.SetDraw(window, "margin");
                        HOperatorSet.SetColor(window, "white");
                        HOperatorSet.DispObj(cursor, window);
                    }
                    finally
                    {
                        cursor.Dispose();
                    }
                }
                //恢复默认绘制状态
                HOperatorSet.SetDraw(window, "margin");
                HOperatorSet.SetColor(window, "green");
                HOperatorSet.SetSystem("flush_graphic", "true");
            }
            catch (Exception ex)
            {
                LastPaintError = ex.Message;
                try { HOperatorSet.SetSystem("flush_graphic", "true"); }
                catch (Exception) { }
            }
        }

        private void mCtrl_HWindow_PaintMouseDown(object sender, HMouseEventArgs e)
        {
            if (!_paintEditMode)
                return;
            try
            {
                double row, col;
                this.viewWindow._hWndCtrl.WindowToImage(e.X, e.Y, out row, out col);
                if (e.Button == MouseButtons.Right)
                {
                    //沿用旧习惯：右键=完成并退出编辑
                    if (_paintStrokeActive)
                        FinishPaintStroke();
                    EndPaintEdit(true);
                    return;
                }
                if (e.Button == MouseButtons.Left)
                {
                    if (_paintStrokeActive)
                        FinishPaintStroke();
                    PushPaintUndoSnapshot();
                    _paintStrokeActive = true;
                    _paintLastRow = row;
                    _paintLastCol = col;
                    _paintHoverRow = row;
                    _paintHoverCol = col;
                    DisposePaintStroke();
                    _paintStrokeRegion = GenPaintBrush(row, col);
                    RenderPaintScene();
                    RaisePaintStateChanged();
                }
            }
            catch (Exception ex)
            {
                LastPaintError = ex.Message;
            }
        }

        private void mCtrl_HWindow_PaintMouseMove(object sender, HMouseEventArgs e)
        {
            if (!_paintEditMode)
                return;
            try
            {
                double row, col;
                this.viewWindow._hWndCtrl.WindowToImage(e.X, e.Y, out row, out col);
                _paintHoverRow = row;
                _paintHoverCol = col;
                if (_paintStrokeActive)
                {
                    AddPaintSegment(_paintLastRow, _paintLastCol, row, col);
                    _paintLastRow = row;
                    _paintLastCol = col;
                }
                RequestPaintRender();
            }
            catch (Exception ex)
            {
                LastPaintError = ex.Message;
            }
        }

        private void mCtrl_HWindow_PaintMouseUp(object sender, HMouseEventArgs e)
        {
            if (!_paintEditMode)
                return;
            try
            {
                if (!_paintStrokeActive)
                    return;
                FinishPaintStroke();
                double row, col;
                this.viewWindow._hWndCtrl.WindowToImage(e.X, e.Y, out row, out col);
                _paintHoverRow = row;
                _paintHoverCol = col;
                RenderPaintScene();
            }
            catch (Exception ex)
            {
                LastPaintError = ex.Message;
            }
        }

        /// <summary>
        /// 获取当前涂抹区域
        /// </summary>
        /// <returns></returns>
        public HRegion GetPaintRegion()
        {
            if (this.final_region != null && this.final_region.IsInitialized())
            {
                var region = new HRegion(final_region);
                return region;
            }
            return null;
        }

        public void SetPaintRegion(HRegion reg)
        {
            //===== 2026-12-20 修改：P1-8 正在编辑掩膜时被外部设置掩膜（切换工具/加载参数），先结束编辑避免状态错位 =====
            if (_paintEditMode)
                EndPaintEdit(false);
            final_region = reg;
        }
        #endregion
    }


}
