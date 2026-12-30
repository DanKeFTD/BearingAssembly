using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AttachMachine
{
    public partial class LFMapUserControl : UserControl
    {
        Graphics gph = null;
        Bitmap bmp = null;

        //标志位：能手动编辑
        public bool m_CanEdit = false;
   
        //排列方式
        public StartPointType m_StartPointType = StartPointType.LeftTop;
        //循环方式
        public CirlceType m_CircleType = CirlceType.LeftToRight;
        //错位方式
        public DislocationType m_DisLocationType = DislocationType.None;

        //单元 行列数
        //public int RowNo_Unit = 1;
        //public int ColNo_Unit = 1;
        //单元的中心间距
        //public int RowPlace_Unit = 10;   //根据 “画布尺寸” 和 “单元数量” 计算得出
        //public int ColPlace_Unit = 10;
        //单元的方块尺寸
        //int RowSize_Unit = 0;  //单元之间的间距为0 ，只有一个单元
        //int ColSize_Unit = 0;
        //第一个单元的位置
        //public int FirstX = 0;
        //public int FirstY = 0;


        //产品的行列数（一个单元内部）
        public int RowNo = 1;
        public int ColNo = 1;
        //产品的中心间距（一个单元内部）
        public int RowPlace = 1;
        public int ColPlace = 1;
        //产品的方块尺寸（一个单元内部）
        int RowSize = 1;
        int ColSize = 1;
        //第一个产品的左上角位置
        int FirstXPos= 10;    //
        int FirstYPos = 10;   //留出间距

        int Cord0Xpos = 1;
        int Cord0Ypos = 1;

        int CordEndXpos = 1;
        int CordEndYpos = 1;

        //画布
        int DrawWidth = 250;     //画布宽度
        int DrawHeight = 420;     //画布高度

        //右键选择跳过区域
        public bool bSelectRoi = false;    //第一次右键点击，置位bSelectRoi ；第二次右键点击，复位bSelectRoi
        public bool RepainRoi = false;
        public int StartIndex = 0;   //起始点
        public int EndIndex = 0;     //结束点


        //标志位：重绘选择区域
        bool RePaintPro = false;
        //鼠标点击起始坐标
        Point StartPoint;
        Point TempEndPoint;

        //选取的行列
        public bool ShowSingleColor = false;
        //选取区域的行列起始点坐标
        public int StartRow;
        public int StartCol;
        public int EndRow;
        public int EndCol;
 

        const int MaxRow = 100;
        const int MaxCol = 100;

        //矩形的位置
        Rectangle[] m_Rec = new Rectangle[100 * 100];
        Point[] m_Pos = new Point[100 * 100];


        /// <summary>
        /// 起始点位置类型  为"左上角"  ： 1，2，3，4
        /// </summary>
        public enum StartPointType : int
        {
            [Description("左上角")]
            LeftTop = 1,
            [Description("右上角")]
            RightTop = 2,
            [Description("左下角")]
            LeftBottom = 3,
            [Description("右下角")]
            RightBottom = 4,
        }

        /// <summary>
        /// 循环方式 ： 1，2，3，4
        /// </summary>
        public enum CirlceType : int
        {
            [Description("左右")]
            LeftToRight = 1,
            [Description("左右循环")]
            LeftToRightCircle = 2,
            [Description("上下")]
            UpToDown = 3,
            [Description("上下循环")]
            UpToDownCircle = 4,
        }


        /// <summary>
        /// 错位方式  ：0，1，2，3，4
        /// </summary>
        public enum DislocationType :int
        {
            [Description("不错位")]
            None = 0,
            [Description("第二行相对于第一行往左边错位")]
            Left = 1,
            [Description("第二行相对于第一行往右边错位")]
            Right = 2,
            [Description("第二列相对于第一列往上面错位")]
            Up = 3,
            [Description("第二列相对于第一列往下面错位")]
            Down = 4,
        }

        public enum LFStatus :byte
        {
            [Description("初始状态")]
            Init = 0,
            [Description("初始状态（整个穴位被屏蔽，料柄上面此穴位无料）")]
            Init2 = 1,
            [Description("标记：人工标记无料")]
            ManualNoMat = 2,
            [Description("相机拍照NG")]
            PhotoNg = 3,
            [Description("上方相机检测OK")]
            PhotoOK = 4,
            [Description("完成")]
            Done = 5,
            [Description("检测无料")]
            CheckNoMat = 6,
            [Description("人工局部屏蔽")]
            ManualNoMat2 = 7,
            [Description("真空NG")]
            VacuumNG = 8,

            [Description("前段屏蔽")]
            Statues1 = 20,

            [Description("前段OK")]
            Statues2 = 21,

            [Description("前段MG")]
            Statues3 = 22,





        };

        //[Description("和Status 相对应的颜色")]
        public static System.Drawing.Color[] vLFStatusColor = new System.Drawing.Color[]
        {
            System.Drawing.Color.Yellow,        //初始状态
            System.Drawing.Color.YellowGreen,   //初始状态（屏蔽的情况）
            System.Drawing.Color.Gray,     //人工标记无料
            System.Drawing.Color.DarkRed,     //上方相机检测NG
            System.Drawing.Color.LightGreen,      //相机检测OK
            System.Drawing.Color.Green,    //料已经被放回
            System.Drawing.Color.DarkGray,    //料已经被放回（屏蔽的情况）
            System.Drawing.Color.SandyBrown,    //人工屏蔽(测试使用)
            System.Drawing.Color.LightCoral   //真空NG
        };

        //[Description("和Status 相对应的画刷")]
        public static System.Drawing.Brush[] vBrush = new System.Drawing.Brush[]
        {
            new System.Drawing.SolidBrush(Color.Yellow),       //初始状态
            new System.Drawing.SolidBrush(Color.YellowGreen),  //初始状态（屏蔽的情况）
            new System.Drawing.SolidBrush(Color.Gray),          //人工标记无料

            new System.Drawing.SolidBrush(Color.DarkRed),    //上方相机检测NG
            new System.Drawing.SolidBrush(Color.LightGreen),         //相机检测OK

            new System.Drawing.SolidBrush(Color.Green),   //料已经被放回
            new System.Drawing.SolidBrush(Color.DarkGray),   //料已经被放回（屏蔽的情况）
            new System.Drawing.SolidBrush(Color.SandyBrown),   //人工屏蔽
            new System.Drawing.SolidBrush(Color.LightCoral),   //人工屏蔽

        };



        public LFMapUserControl()
        {
            InitializeComponent();

            //将控件绘制到缓冲区域
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            //由控件绘制控件自身
            this.SetStyle(ControlStyles.UserPaint, true);
            //设为true,控件会在调整大小时重绘
            this.SetStyle(ControlStyles.ResizeRedraw, false);
            //设置数组大小

            Array.Resize(ref vLFStatusColor, 25);

            vLFStatusColor[20] = System.Drawing.Color.Peru;
            vLFStatusColor[21] = System.Drawing.Color.GreenYellow;
            vLFStatusColor[22] = System.Drawing.Color.DarkRed;
            Array.Resize(ref vBrush, 25);
            for (int i = 9; i < 25; i++)
            {
                vBrush[i] = new SolidBrush(Color.Gray);  // 索引9-20的默认画刷
            }
            vBrush[20] = new SolidBrush(Color.Peru);   
            vBrush[21] = new SolidBrush(Color.GreenYellow);   
            vBrush[22] = new SolidBrush(Color.DarkRed);   
         
            //建立一个绘制控件的 bitmap，以及 Graphics
            // Graphics g = this.CreateGraphics();
            if (bmp == null)
            {
                bmp = new Bitmap(this.Size.Width, this.Size.Height);
            }
            gph = Graphics.FromImage(bmp);
            //设置初始背景颜色
            gph.Clear(Color.LightCyan);
        }

        private void LFMapUserControl_Load(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// 事件方法：绘制Map图
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LFMapUserControl_Paint(object sender, PaintEventArgs e)
        {
            //Graphics g = e.Graphics;
            if (bmp == null)
            {
                return;
            }
            //Graphics gph = Graphics.FromImage(bmp);

            int Width = TempEndPoint.X - StartPoint.X;
            int Hight = TempEndPoint.Y - StartPoint.Y;

            if (RepainRoi)
            {
                RepainRoi = false;
                PaintLFMap刷新控件显示();
                gph.DrawRectangle(new Pen(Color.Red, 1), StartPoint.X, StartPoint.Y, Width, Hight);//重新绘制颜色为红色
                Rectangle rec = new Rectangle(StartPoint.X, StartPoint.Y, Width, Hight);
                gph.FillRectangle(Brushes.Transparent, rec);
            }
            if (RePaintPro)
            {
                RePaintPro = false;
                FindAreaPro(StartPoint, TempEndPoint, out StartRow, out StartCol, out  EndRow, out  EndCol);
                PaintLFMap刷新控件显示();
                //CreatAreaPro(gph, StartRow, StartCol, EndRow, EndCol);
            }

            e.Graphics.DrawImage(bmp, 0, 0);
        }

        //private void LFMapUserControl_MouseDown(object sender, MouseEventArgs e)
        //{
        //    if (m_CanEdit == false)
        //    {
        //        return;
        //    }

        //    if (e.Button == MouseButtons.Left)   //起始点
        //    {
        //        StartCol = e.Location.X;
        //        StartRow = e.Location.Y;
        //    }

        //    if (bmp == null)
        //    {
        //        return;
        //    }
        //    Graphics gph = Graphics.FromImage(bmp);
        //    Pen PenRec = new Pen(Color.Red, 2);
        //    Rectangle rec;
        //    if (e.Button == MouseButtons.Left)
        //    {
        //        //SelectRoi = true;  //激活选择Roi功能

        //        Point SelectPoint = e.Location;
        //        FindSingleMat(SelectPoint, out SelectRow, out SelectCol, out rec);
        //        if (SelectRow != -1 && SelectCol != -1)
        //        {
        //            //ShowSingleColor = true;
        //            //gph.DrawRectangle(PenRec, rec);
        //            //gph.FillRectangle(Brushes.Blue, rec);
        //            int Index = SelectCol + SelectRow * ColNo_Unit * ColNo_SingleMat;
        //            //int Index = SelectRow + SelectCol * RowNo_Unit * RowNo_SingleMat;
        //            if (m_ProStatus[Index] == (int)LFStatus.Init)
        //            {
        //                //改变产品状态(显示颜色 和 实际状态)
        //                SetSingleMatStatus(SelectRow, SelectCol, LFStatus.ManualNoMat);
        //                ////设置产品状态
        //                //m_ProStatus[Index] = (byte)LFStatus.ManualNoMat;
        //            }
        //            else if (m_ProStatus[Index] == (int)LFStatus.ManualNoMat)
        //            {
        //                //改变产品状态(显示颜色 和 实际状态)
        //                SetSingleMatStatus(SelectRow, SelectCol, LFStatus.Init);
        //                ////设置产品状态
        //                //m_ProStatus[Index] = (byte)LFStatus.Init;
        //            }

        //            this.Invalidate();
        //        }
        //    }
        //    else if (e.Button == MouseButtons.Right)
        //    {
        //        CreateLFMap(gph, RowNo_Unit, ColNo_Unit, RowNo_SingleMat, ColNo_SingleMat); //重新绘制，消除 矩形选择框
        //    }
        //}
        //private void LFMapUserControl_MouseMove(object sender, MouseEventArgs e)
        //{
        //    if (SelectRoi)
        //    {
        //        if (StartPoint.X > FirstXPos || StartPoint.Y < FirstYPos || StartPoint.Y > FirstYPos + DrawHeight)
        //            return;
        //        if (e.Button != MouseButtons.Left)
        //            return;
        //        if (e.Location.X > FirstXPos)
        //        {
        //            TempEndPoint.X = FirstXPos;
        //        }
        //        else
        //        {
        //            TempEndPoint.X = e.Location.X;
        //        }
        //        if (e.Location.Y > FirstYPos + DrawHeight)
        //        {
        //            TempEndPoint.Y = FirstYPos + DrawHeight;
        //        }
        //        else
        //        {
        //            TempEndPoint.Y = e.Location.Y;
        //        }
        //        RepainRoi = true;
        //        this.Invalidate();
        //    }
        //}

        //private void LFMapUserControl_MouseUp(object sender, MouseEventArgs e)
        //{
        //    if (e.Button == MouseButtons.Left)   //终止点
        //    {
        //        EndCol = e.Location.X;
        //        EndRow = e.Location.Y;
        //    }

        //    if (SelectRoi == true)
        //    {
        //        SelectRoi = false;
        //        //RePaintPro = true;
        //        this.Invalidate();
        //    }
        //}





        /// <summary>
        /// 设置LFMap参数并创建Map图
        /// </summary>
        /// <param name="UnitRow">行单元数</param>
        /// <param name="UnitCol">列单元数</param>
        /// <param name="RowNo">单元内行数</param>
        /// <param name="SingleCol">单元内列数</param>
        public void CreateLFMap(int rowNo, int colNo, bool CanEdit, StartPointType sortType , CirlceType cirlceType, DislocationType type)
        {
            if (rowNo <= 0 || colNo <= 0) return;



            //设置初始背景颜色
            gph.Clear(Color.LightGray);
            //勾画坐标轴

            //设置类型
            m_CanEdit = CanEdit;
            m_StartPointType = sortType;
            m_CircleType = cirlceType;
            m_DisLocationType = type;

            //设置尺寸参数
            RowNo = rowNo;
            ColNo = colNo;

            //起始点， 画布宽度和高度
            FirstXPos = Convert.ToInt32(Size.Width  * (0.5 / (ColNo + 1)));
            FirstYPos = Convert.ToInt32(Size.Height * (0.5 / (RowNo + 1)));


            DrawWidth = Size.Width - FirstXPos;
            DrawHeight = Size.Height - FirstYPos;
            //设置尺寸大小

            RowPlace = (DrawHeight - FirstYPos) / (this.RowNo);
            ColPlace = (DrawWidth  - FirstXPos) / (this.ColNo);

            //RowPlace = (Size.Height - FirstYPos) / (this.RowNo);
            //ColPlace = (Size.Width - FirstXPos) / (this.ColNo);
            RowSize = (int)(RowPlace * 0.9);    //单个Mat的尺寸为中心距离的7/10
            ColSize = (int)(ColPlace * 0.9);

            //设置绘制边框的颜色
            Pen PenSingle = new Pen(Color.Red, 2);      //绘制产品的外部框线
            Pen PenUnits = new Pen(Color.Pink, 3);      //绘制单元的外部框线

            //绘制界面
            CreateLFMap首次();

            //Graphics g = this.CreateGraphics();
            //g.DrawImage(bmp, 0, 0);
        }

        public void CreateLFMap2(int rowNo, int colNo, bool CanEdit, StartPointType sortType, CirlceType cirlceType, DislocationType type)
        {
            //设置初始背景颜色
            gph.Clear(Color.LightGray);
            //勾画坐标轴


            //设置类型
            m_CanEdit = CanEdit;
            m_StartPointType = sortType;
            m_CircleType = cirlceType;
            m_DisLocationType = type;

            //设置尺寸参数
            RowNo = rowNo;
            ColNo = colNo;


            Cord0Xpos = 2;
            Cord0Ypos = 2;

            CordEndXpos = Size.Width - 5;
            CordEndYpos = Size.Height - 5;

            //起始点， 画布宽度和高度
            FirstXPos = Convert.ToInt32(Size.Width * (0.5 / (ColNo + 1)));
            FirstYPos = Convert.ToInt32(Size.Height * (0.7 / (RowNo + 1)));
            DrawWidth = Size.Width - FirstXPos;
            DrawHeight = Size.Height - FirstYPos;
            //设置尺寸大小
            RowPlace = (Size.Height - FirstYPos) / (this.RowNo);
            ColPlace = (Size.Width - FirstXPos) / (this.ColNo);
            RowSize = (int)(RowPlace * 0.9);    //单个Mat的尺寸为中心距离的7/10
            ColSize = (int)(ColPlace * 0.9);

            //设置绘制边框的颜色
            Pen PenSingle = new Pen(Color.Red, 2);      //绘制产品的外部框线
            Pen PenUnits = new Pen(Color.Pink, 3);      //绘制单元的外部框线

            //绘制界面
            CreateLFMap2首次();

            //Graphics g = this.CreateGraphics();
            //g.DrawImage(bmp, 0, 0);
        }
        private void CreateLFMap首次()
        {
            //每一个位置的左上角的位置
            int PosIndex = 0;
            if (m_StartPointType == StartPointType.LeftTop)  //起始点位置为“左上”
            {
                for (int colIndex = 0; colIndex < ColNo; colIndex++)   //行，列索引从0开始, 整体索引从1开始
                {
                    for (int rowIndex = 0; rowIndex < RowNo; rowIndex++)
                    {
                        if (m_CircleType == CirlceType.LeftToRight || m_CircleType == CirlceType.LeftToRightCircle)  //========从左往右
                        {
                            if (m_CircleType == CirlceType.LeftToRight)
                            {
                                PosIndex = colIndex + rowIndex * ColNo + 1;
                            }
                            else if (m_CircleType == CirlceType.LeftToRightCircle)
                            {
                                if (rowIndex % 2 == 0) //奇数行，计算PosIndex的方式不同
                                {
                                    PosIndex = colIndex + rowIndex * ColNo + 1;
                                }
                                else
                                {
                                    PosIndex = ((ColNo - 1) - colIndex) + rowIndex * ColNo + 1;
                                }
                            }

                            if (m_DisLocationType == DislocationType.None) //不错位
                            {
                                m_Pos[PosIndex].X = FirstXPos + ColPlace * (colIndex % ColNo);
                                m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                            }
                            else if (m_DisLocationType == DislocationType.Left)  //左错位
                            {
                                if (rowIndex % 2 == 0)   //奇数行
                                {
                                    m_Pos[PosIndex].X = FirstXPos + ColPlace * (colIndex % ColNo);
                                }
                                else   //偶数行
                                {
                                    m_Pos[PosIndex].X = FirstXPos + ColPlace * (colIndex % ColNo) - ColPlace * 1 / 2;
                                }
                                m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                            }
                            else if (m_DisLocationType == DislocationType.Right)  //右错位
                            {
                                if (rowIndex % 2 == 0)   //奇数行
                                {
                                    m_Pos[PosIndex].X = FirstXPos + ColPlace * (colIndex % ColNo);
                                }
                                else  //偶数行
                                {
                                    m_Pos[PosIndex].X = FirstXPos + ColPlace * (colIndex % ColNo) + ColPlace * 1 / 2;
                                }
                                m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                            }
                        }
                        else if (m_CircleType == CirlceType.UpToDown || m_CircleType == CirlceType.UpToDownCircle)
                        {
                            if (m_CircleType == CirlceType.UpToDown)
                            {
                                PosIndex = rowIndex + colIndex * RowNo + 1;
                            }
                            else if (m_CircleType == CirlceType.UpToDownCircle)
                            {
                                if (colIndex % 2 == 0) //奇数列 
                                {
                                    PosIndex = rowIndex + colIndex * RowNo + 1;
                                }
                                else   //偶数列
                                {
                                    PosIndex = ((RowNo - 1) - rowIndex) + colIndex * RowNo + 1;
                                }
                            }

                            if (m_DisLocationType == DislocationType.None) //不错位
                            {
                                m_Pos[PosIndex].X = FirstXPos + ColPlace * (colIndex % ColNo);
                                m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                            }
                            else if (m_DisLocationType == DislocationType.Up)  //上错位
                            {
                                m_Pos[PosIndex].X = FirstXPos + ColPlace * (colIndex % ColNo);
                                if (colIndex % 2 == 0) //奇数行
                                {
                                    m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                                }
                                else
                                {
                                    m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo) - RowPlace * 1 / 2;
                                }
                            }
                            else if (m_DisLocationType == DislocationType.Down)  //下错位
                            {
                                m_Pos[PosIndex].X = FirstXPos + ColPlace * (colIndex % ColNo);
                                if (colIndex % 2 == 0)   //奇数行
                                {
                                    m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                                }
                                else  //偶数行
                                {
                                    m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo) + RowPlace * 1 / 2;
                                }
                            }
                        }

                        m_Rec[PosIndex] = new Rectangle(m_Pos[PosIndex].X, m_Pos[PosIndex].Y, ColSize, RowSize);
                        //gph.DrawRectangle(PenRec, rec);    //不需要框线
                        gph.FillRectangle(vBrush[0], m_Rec[PosIndex]);

                        //gph.FillEllipse(vBrush[0], m_Rec[PosIndex]);
                    }
                }
            }
            else if (m_StartPointType == StartPointType.RightTop)   //起始点位置：： “右上”
            {
                for (int colIndex = 0; colIndex < ColNo; colIndex++)   //索引从0开始
                {
                    for (int rowIndex = 0; rowIndex < RowNo; rowIndex++)
                    {
                        if (m_CircleType == CirlceType.LeftToRight || m_CircleType == CirlceType.LeftToRightCircle)  //循环方式: 左右不循环
                        {
                            if (m_CircleType == CirlceType.LeftToRight)
                            {
                                PosIndex = colIndex + rowIndex * ColNo + 1;
                            }
                            else if (m_CircleType == CirlceType.LeftToRightCircle)
                            {
                                if (rowIndex % 2 == 0)
                                {
                                    PosIndex = colIndex + rowIndex * ColNo + 1;
                                }
                                else
                                {
                                    PosIndex = ((ColNo - 1) - colIndex) + rowIndex * ColNo + 1;
                                }
                            }

                            if (m_DisLocationType == DislocationType.None)
                            {
                                m_Pos[PosIndex].X = FirstXPos + ColPlace * (((ColNo - 1) - colIndex) % ColNo);   //注明：从右往左
                                m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                            }
                            else if (m_DisLocationType == DislocationType.Left)   //左错位
                            {
                                if (rowIndex % 2 == 0)   //奇数行
                                {
                                    m_Pos[PosIndex].X = FirstXPos + ColPlace * (((ColNo - 1) - colIndex) % ColNo);
                                }
                                else   //偶数行
                                {
                                    m_Pos[PosIndex].X = FirstXPos + ColPlace * (((ColNo - 1) - colIndex) % ColNo) - ColPlace * 1 / 2;
                                }
                                m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                            }
                            else if (m_DisLocationType == DislocationType.Right)  //右错位
                            {
                                if (rowIndex % 2 == 0)   //奇数行
                                {
                                    m_Pos[PosIndex].X = FirstXPos + ColPlace * (((ColNo - 1) - colIndex) % ColNo);
                                }
                                else  //偶数行
                                {
                                    m_Pos[PosIndex].X = FirstXPos + ColPlace * (((ColNo - 1) - colIndex) % ColNo) + ColPlace * 1 / 2;
                                }
                                m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                            }
                        }
                        else if (m_CircleType == CirlceType.UpToDown || m_CircleType == CirlceType.UpToDownCircle)  //循环方式 ：上下不循环
                        {
                            if (m_CircleType == CirlceType.UpToDown)
                            {
                                PosIndex = rowIndex + colIndex * RowNo + 1;
                            }
                            else if (m_CircleType == CirlceType.UpToDownCircle)
                            {
                                if (colIndex % 2 == 0)
                                {
                                    PosIndex = rowIndex + colIndex * RowNo + 1;
                                }
                                else
                                {
                                    PosIndex = ((RowNo - 1) - rowIndex) + colIndex * RowNo + 1;
                                }
                            }

                            if (m_DisLocationType == DislocationType.None)
                            {
                                m_Pos[PosIndex].X = FirstXPos + ColPlace * (((ColNo - 1) - colIndex) % ColNo);   //注明：从右往左
                                m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                            }
                            else if (m_DisLocationType == DislocationType.Up)  //上错位
                            {
                                m_Pos[PosIndex].X = FirstXPos + ColPlace * (((ColNo - 1) - colIndex) % ColNo);
                                if (colIndex % 2 == 0)   //奇数列
                                {
                                    m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                                }
                                else  //偶数列
                                {
                                    m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo) - RowPlace * 1 / 2;
                                }
                            }
                            else if (m_DisLocationType == DislocationType.Down)  //下错位
                            {
                                m_Pos[PosIndex].X = FirstXPos + ColPlace * (((ColNo - 1) - colIndex) % ColNo);
                                if (colIndex % 2 == 0)   //奇数列
                                {
                                    m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                                }
                                else  //偶数列
                                {
                                    m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo) + RowPlace * 1 / 2;
                                }
                            }
                        }

                        m_Rec[PosIndex] = new Rectangle(m_Pos[PosIndex].X, m_Pos[PosIndex].Y, ColSize, RowSize);
                       // gph.DrawRectangle(PenRec, rec);    //不需要框线
                        gph.FillRectangle(vBrush[0], m_Rec[PosIndex]);
                        //gph.FillEllipse(vBrush[0], m_Rec[PosIndex]);

                    }
                }
            }
            else if (m_StartPointType == StartPointType.LeftBottom)   //起始点位置：： “左下”
            {
                for (int colIndex = 0; colIndex < ColNo; colIndex++)   //索引从0开始
                {
                    for (int rowIndex = 0; rowIndex < RowNo; rowIndex++)
                    {
                        if (m_CircleType == CirlceType.LeftToRight || m_CircleType == CirlceType.LeftToRightCircle)  //循环方式: 左右不循环
                        {
                            if (m_CircleType == CirlceType.LeftToRight)
                            {
                                PosIndex = colIndex + rowIndex * ColNo + 1;
                            }
                            else if (m_CircleType == CirlceType.LeftToRightCircle)
                            {
                                if (rowIndex % 2 == 0)
                                {
                                    PosIndex = colIndex + rowIndex * ColNo + 1;
                                }
                                else
                                {
                                    PosIndex = ((ColNo - 1) - colIndex) + rowIndex * ColNo + 1;
                                }
                            }

                            if (m_DisLocationType == DislocationType.None)
                            {
                                m_Pos[PosIndex].X = FirstXPos + ColPlace * (((ColNo - 1) - colIndex) % ColNo);   //注明：从右往左
                                m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                            }
                            else if (m_DisLocationType == DislocationType.Left)   //左错位
                            {
                                if (rowIndex % 2 == 0)   //奇数行
                                {
                                    m_Pos[PosIndex].X = FirstXPos + ColPlace * (((ColNo - 1) - colIndex) % ColNo);
                                }
                                else   //偶数行
                                {
                                    m_Pos[PosIndex].X = FirstXPos + ColPlace * (((ColNo - 1) - colIndex) % ColNo) - ColPlace * 1 / 2;
                                }
                                m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                            }
                            else if (m_DisLocationType == DislocationType.Right)  //右错位
                            {
                                if (rowIndex % 2 == 0)   //奇数行
                                {
                                    m_Pos[PosIndex].X = FirstXPos + ColPlace * (((ColNo - 1) - colIndex) % ColNo);
                                }
                                else  //偶数行
                                {
                                    m_Pos[PosIndex].X = FirstXPos + ColPlace * (((ColNo - 1) - colIndex) % ColNo) + ColPlace * 1 / 2;
                                }
                                m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                            }
                        }
                        else if (m_CircleType == CirlceType.UpToDown || m_CircleType == CirlceType.UpToDownCircle)  //循环方式 ：上下不循环
                        {
                            if (m_CircleType == CirlceType.UpToDown)
                            {
                                PosIndex = rowIndex + colIndex * RowNo + 1;
                            }
                            else if (m_CircleType == CirlceType.UpToDownCircle)
                            {
                                if (colIndex % 2 == 0)
                                {
                                    PosIndex = rowIndex + colIndex * RowNo + 1;
                                }
                                else
                                {
                                    PosIndex = ((RowNo - 1) - rowIndex) + colIndex * RowNo + 1;
                                }
                            }

                            if (m_DisLocationType == DislocationType.None)
                            {
                                m_Pos[PosIndex].X = FirstXPos + ColPlace * (colIndex % ColNo);
                                m_Pos[PosIndex].Y = Size.Height - (FirstYPos + RowPlace * (rowIndex % RowNo)) - (int)(RowPlace / 2) - (int)(RowSize / 4);     //注明：从下往上
                            }
                            else if (m_DisLocationType == DislocationType.Up)  //上错位
                            {
                                m_Pos[PosIndex].X = FirstXPos + ColPlace * (colIndex % ColNo);
                                if (colIndex % 2 == 0)   //奇数列
                                {
                                    m_Pos[PosIndex].Y = Size.Height - (FirstYPos + RowPlace * (rowIndex % RowNo)) - (int)(RowPlace / 2) - (int)(RowSize / 4);
                                }
                                else  //偶数列
                                {
                                    m_Pos[PosIndex].Y = Size.Height - (FirstYPos + RowPlace * (rowIndex % RowNo)) - (int)(RowPlace * 2 / 5) - (int)(RowPlace / 2) - (int)(RowSize / 4);
                                }
                            }
                            else if (m_DisLocationType == DislocationType.Down)  //下错位
                            {
                                m_Pos[PosIndex].X = FirstXPos + ColPlace * (colIndex % ColNo);
                                if (colIndex % 2 == 0)   //奇数列
                                {
                                    m_Pos[PosIndex].Y = Size.Height - (FirstYPos + RowPlace * (rowIndex % RowNo)) - (int)(RowPlace / 2) - (int)(RowSize / 4);
                                }
                                else  //偶数列
                                {
                                    m_Pos[PosIndex].Y = Size.Height - (FirstYPos + RowPlace * (rowIndex % RowNo)) + (int)(RowPlace * 2 / 5) - (int)(RowPlace / 2) - (int)(RowSize / 4);
                                }
                            }
                        }
                        m_Rec[PosIndex] = new Rectangle(m_Pos[PosIndex].X, m_Pos[PosIndex].Y, ColSize, RowSize);
                        //gph.DrawRectangle(PenRec, rec);    //不需要框线
                        gph.FillRectangle(vBrush[0], m_Rec[PosIndex]);

                        //gph.FillEllipse(vBrush[3], m_Rec[PosIndex]);
                    }
                }
            }

        }

        private void CreateLFMap首次circle()
        {
            //每一个位置的左上角的位置
            int PosIndex = 0;
            if (m_StartPointType == StartPointType.LeftTop)  //起始点位置为“左上”
            {
                for (int colIndex = 0; colIndex < ColNo; colIndex++)   //行，列索引从0开始, 整体索引从1开始
                {
                    for (int rowIndex = 0; rowIndex < RowNo; rowIndex++)
                    {
                       
                        if (m_CircleType == CirlceType.UpToDown || m_CircleType == CirlceType.UpToDownCircle)
                        {
                            if (m_CircleType == CirlceType.UpToDown)
                            {
                                PosIndex = rowIndex + colIndex * RowNo + 1;
                            }
                            else if (m_CircleType == CirlceType.UpToDownCircle)
                            {
                                if (colIndex % 2 == 0) //奇数列 
                                {
                                    PosIndex = rowIndex + colIndex * RowNo + 1;
                                }
                                else   //偶数列
                                {
                                    PosIndex = ((RowNo - 1) - rowIndex) + colIndex * RowNo + 1;
                                }
                            }

                            if (m_DisLocationType == DislocationType.None) //不错位
                            {
                                m_Pos[PosIndex].X = FirstXPos + ColPlace * (colIndex % ColNo);
                                m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                            }
                           
                        }

                        if (ColSize < RowSize)
                        {
                            RowSize = ColSize;

                        }
                        else
                        {
                            ColSize = RowSize;
                        }
                        

                        m_Rec[PosIndex] = new Rectangle(m_Pos[PosIndex].X, m_Pos[PosIndex].Y, ColSize, RowSize);
                        gph.FillEllipse(vBrush[0], m_Rec[PosIndex]);
                    }
                }
            }
            else if (m_StartPointType == StartPointType.RightTop)   //起始点位置：： “右上”
            {
                for (int colIndex = 0; colIndex < ColNo; colIndex++)   //索引从0开始
                {
                    for (int rowIndex = 0; rowIndex < RowNo; rowIndex++)
                    {
                        if (m_CircleType == CirlceType.LeftToRight || m_CircleType == CirlceType.LeftToRightCircle)  //循环方式: 左右不循环
                        {
                            if (m_CircleType == CirlceType.LeftToRight)
                            {
                                PosIndex = colIndex + rowIndex * ColNo + 1;
                            }
                            else if (m_CircleType == CirlceType.LeftToRightCircle)
                            {
                                if (rowIndex % 2 == 0)
                                {
                                    PosIndex = colIndex + rowIndex * ColNo + 1;
                                }
                                else
                                {
                                    PosIndex = ((ColNo - 1) - colIndex) + rowIndex * ColNo + 1;
                                }
                            }

                            if (m_DisLocationType == DislocationType.None)
                            {
                                m_Pos[PosIndex].X = FirstXPos + ColPlace * (((ColNo - 1) - colIndex) % ColNo);   //注明：从右往左
                                m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                            }
                            else if (m_DisLocationType == DislocationType.Left)   //左错位
                            {
                                if (rowIndex % 2 == 0)   //奇数行
                                {
                                    m_Pos[PosIndex].X = FirstXPos + ColPlace * (((ColNo - 1) - colIndex) % ColNo);
                                }
                                else   //偶数行
                                {
                                    m_Pos[PosIndex].X = FirstXPos + ColPlace * (((ColNo - 1) - colIndex) % ColNo) - ColPlace * 1 / 2;
                                }
                                m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                            }
                            else if (m_DisLocationType == DislocationType.Right)  //右错位
                            {
                                if (rowIndex % 2 == 0)   //奇数行
                                {
                                    m_Pos[PosIndex].X = FirstXPos + ColPlace * (((ColNo - 1) - colIndex) % ColNo);
                                }
                                else  //偶数行
                                {
                                    m_Pos[PosIndex].X = FirstXPos + ColPlace * (((ColNo - 1) - colIndex) % ColNo) + ColPlace * 1 / 2;
                                }
                                m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                            }
                        }
                        else if (m_CircleType == CirlceType.UpToDown || m_CircleType == CirlceType.UpToDownCircle)  //循环方式 ：上下不循环
                        {
                            if (m_CircleType == CirlceType.UpToDown)
                            {
                                PosIndex = rowIndex + colIndex * RowNo + 1;
                            }
                            else if (m_CircleType == CirlceType.UpToDownCircle)
                            {
                                if (colIndex % 2 == 0)
                                {
                                    PosIndex = rowIndex + colIndex * RowNo + 1;
                                }
                                else
                                {
                                    PosIndex = ((RowNo - 1) - rowIndex) + colIndex * RowNo + 1;
                                }
                            }

                            if (m_DisLocationType == DislocationType.None)
                            {
                                m_Pos[PosIndex].X = FirstXPos + ColPlace * (((ColNo - 1) - colIndex) % ColNo);   //注明：从右往左
                                m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                            }
                            else if (m_DisLocationType == DislocationType.Up)  //上错位
                            {
                                m_Pos[PosIndex].X = FirstXPos + ColPlace * (((ColNo - 1) - colIndex) % ColNo);
                                if (colIndex % 2 == 0)   //奇数列
                                {
                                    m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                                }
                                else  //偶数列
                                {
                                    m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo) - RowPlace * 1 / 2;
                                }
                            }
                            else if (m_DisLocationType == DislocationType.Down)  //下错位
                            {
                                m_Pos[PosIndex].X = FirstXPos + ColPlace * (((ColNo - 1) - colIndex) % ColNo);
                                if (colIndex % 2 == 0)   //奇数列
                                {
                                    m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                                }
                                else  //偶数列
                                {
                                    m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo) + RowPlace * 1 / 2;
                                }
                            }
                        }

                        //m_Rec[PosIndex] = new Rectangle(m_Pos[PosIndex].X, m_Pos[PosIndex].Y, ColSize, RowSize);
                        ////gph.DrawRectangle(PenRec, rec);    //不需要框线
                        ////gph.FillRectangle(vBrush[0], m_Rec[PosIndex]);
                        //gph.FillEllipse(vBrush[0], m_Rec[PosIndex]);
                        m_Rec[PosIndex] = new Rectangle(m_Pos[PosIndex].X, m_Pos[PosIndex].Y, ColSize, RowSize);
                        gph.FillEllipse(vBrush[0], m_Rec[PosIndex]);


                    }
                }
            }

        }


        private void CreateLFMap2首次()
        {
            //每一个位置的左上角的位置
            int PosIndex = 0;
            Pen PenCordX = new Pen(Color.Red, 2);      
            Pen PenCordY = new Pen(Color.Red, 2);

            Pen PenGap= new Pen(Color.Red, 1);
         
            gph.DrawLine(PenCordX, Cord0Xpos, Cord0Ypos, CordEndXpos, Cord0Ypos);
            gph.DrawLine(PenCordY, Cord0Xpos, Cord0Ypos, Cord0Xpos, CordEndYpos);
            float GapDis = 5;

            if (m_StartPointType == StartPointType.LeftTop)  //起始点位置为“左上”
            {
                for (int colIndex = 0; colIndex < ColNo; colIndex++)   //行，列索引从0开始, 整体索引从1开始
                {
                    for (int rowIndex = 0; rowIndex < RowNo; rowIndex++)
                    {

                        if (m_CircleType == CirlceType.UpToDown || m_CircleType == CirlceType.UpToDownCircle)
                        {
                            if (m_CircleType == CirlceType.UpToDown)
                            {
                                PosIndex = rowIndex + colIndex * RowNo + 1;
                            }
                            else if (m_CircleType == CirlceType.UpToDownCircle)
                            {
                                if (colIndex % 2 == 0) //奇数列 
                                {
                                    PosIndex = rowIndex + colIndex * RowNo + 1;
                                }
                                else   //偶数列
                                {
                                    PosIndex = ((RowNo - 1) - rowIndex) + colIndex * RowNo + 1;
                                }
                            }

                            if (m_DisLocationType == DislocationType.None) //不错位
                            {
                                m_Pos[PosIndex].X = FirstXPos + ColPlace * (colIndex % ColNo);
                                m_Pos[PosIndex].Y = FirstYPos + RowPlace * (rowIndex % RowNo);
                            }

                        }
                        if (colIndex == 0)  //Y坐标
                        {
                            gph.DrawLine(PenGap, Cord0Xpos, m_Pos[PosIndex].Y, Cord0Xpos+ GapDis, m_Pos[PosIndex].Y);
                            string s = $"{rowIndex + 1}";
                            Font boldArial = new Font("Arial",7, FontStyle.Bold);
                            System.Drawing.Brush vBrush = new System.Drawing.SolidBrush(Color.Black);
                            gph.DrawString(s, boldArial, vBrush, Cord0Xpos+2, m_Pos[PosIndex].Y+5);
                        }
                        if (rowIndex == 0) //X坐标
                        {
                            gph.DrawLine(PenGap, m_Pos[PosIndex].X, Cord0Ypos, m_Pos[PosIndex].X, Cord0Ypos+ GapDis);
                            string s = $"{colIndex + 1}";
                            Font boldArial = new Font("Arial", 7, FontStyle.Bold);
                            System.Drawing.Brush vBrush = new System.Drawing.SolidBrush(Color.Black);
                            gph.DrawString(s, boldArial, vBrush, m_Pos[PosIndex].X + 5, Cord0Ypos+2);
                        }

                        if (ColSize < RowSize)
                        {
                            RowSize = ColSize;
                        }
                        else
                        {
                            ColSize = RowSize;
                        }

                        m_Rec[PosIndex] = new Rectangle(m_Pos[PosIndex].X, m_Pos[PosIndex].Y, ColSize, RowSize);
                        gph.FillEllipse(vBrush[0], m_Rec[PosIndex]);
                    }
                }
            }


        }

        /// <summary>
        /// 创建Map图，与"循环方式"无关
        /// </summary>
        /// <param name="ph"></param>
        /// <param name="RowUnits">行单元</param>
        /// <param name="ColUnits">列单元</param>
        /// <param name="RowSingleUnit">单元内行</param>
        /// <param name="ColSingleUnit">单元内列</param>
        private void PaintLFMap刷新控件显示()
        {
            //每一个位置的左上角的位置
            int PosIndex = 0;
            for (int colIndex = 0; colIndex < ColNo; colIndex++)   //行，列索引从0开始, 整体索引从1开始
            {
                for (int rowIndex = 0; rowIndex < RowNo; rowIndex++)
                {
                    //gph.DrawRectangle(PenRec, rec);    //不需要框线
                    gph.FillRectangle(vBrush[0], m_Rec[PosIndex]);
                }
            }
        }

        /// <summary>
        /// 计算鼠标点击选中Map坐标
        /// </summary>
        /// <param name="SelectPoint">鼠标点击的坐标</param>
        /// <param name="CurRow">当前的行</param>
        /// <param name="CurCol">当前的列</param>
        /// <param name="rec">当前的方块</param>
        public void FindSingleMat(Point SelectPoint, out int CurRowIndex, out int CurColIndex, out int Index, out Rectangle rec)
        {
            CurRowIndex = -1;
            CurColIndex = -1;
            Index = -1;
            rec = new Rectangle(0, 0, 10, 10);

            bool bFlag = false;   //标志位：比对结果
            for (int PosIndex = 1; PosIndex <= ColNo * RowNo ; PosIndex++)   //索引从0开始
            {
                if (SelectPoint.X > m_Rec[PosIndex].Left && SelectPoint.X < m_Rec[PosIndex].Right &&
                           SelectPoint.Y > m_Rec[PosIndex].Top && SelectPoint.Y <= m_Rec[PosIndex].Bottom)
                {
                    rec = m_Rec[PosIndex];
                    Index = PosIndex;
                    bFlag = true;
                }
                if (bFlag)
                {
                    break;    //跳出循环
                }
            }
        }



        /// <summary>
        /// 设置单个料的颜色（根据index）
        /// </summary>
        /// <param name="index"></param>
        /// <param name="status"></param>
        public void SetSingleMatColor(int Index, LFStatus status)
        {
            if (RowNo == 1&&ColNo == 1)
            {
                return;
            }
            if( Index < 1)
            {
                return;
            }

            gph.FillRectangle(vBrush[(int)status], m_Rec[Index]);


            //gph.FillEllipse(vBrush[(int)status], m_Rec[Index]);


            // 要显示的字符
            string text = Index.ToString();
            // 设置字体和格式
            StringFormat format = new StringFormat();
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            // 计算椭圆的中心点
            PointF center = new PointF(m_Rec[Index].Left + m_Rec[Index].Width / 2, m_Rec[Index].Top + m_Rec[Index].Height / 2);

            SetFontSize(text, center, format);
            //int FontLSize = 5;
            //int FontXLSize = 7;
            //int FontXLLSize = 12;


            //if (ColSize > 15)
            //{
            //    Font font = new Font("微软雅黑", FontXLLSize);
            //    gph.DrawString(text, font, Brushes.Black, center, format);
            //}
            //else if (ColSize <= 15 && ColSize > 10)
            //{
            //    Font font = new Font("微软雅黑", FontXLSize);
            //    gph.DrawString(text, font, Brushes.Black, center, format);
            //    //写序号标记
            //}
            //else if (ColSize <= 10)
            //{
            //    Font font = new Font("微软雅黑", FontLSize);
            //    gph.DrawString(text, font, Brushes.Black, center, format);
            //}


            //if (ColSize > 15)
            //{
            //    Font font = new Font("微软雅黑", 7);
            //    gph.DrawString(text, font, Brushes.Black, center, format);
            //}
            //else if (ColSize <= 15 && ColSize > 10)
            //{
            //    Font font = new Font("微软雅黑", 5);
            //    gph.DrawString(text, font, Brushes.Black, center, format);
            //    //写序号标记
            //}
            //else if (ColSize <= 10)
            //{
            //    Font font = new Font("微软雅黑", 2);
            //    gph.DrawString(text, font, Brushes.Black, center, format);
            //}


            //if (ColSize > 15)
            //{
            //    //写序号标记
            //    gph.DrawString((Index).ToString(), new Font("微软雅黑", 7), Brushes.Black, new PointF(m_Rec[Index].X, m_Rec[Index].Y));//序号
            //}
            //else if (ColSize <= 15 && ColSize > 10)
            //{
            //    //写序号标记
            //    gph.DrawString((Index).ToString(), new Font("微软雅黑", 5), Brushes.Black, new PointF(m_Rec[Index].X, m_Rec[Index].Y));//序号
            //}
            //else if (ColSize <= 10)
            //{
            //    //写序号标记
            //    gph.DrawString((Index).ToString(), new Font("微软雅黑", 2), Brushes.Black, new PointF(m_Rec[Index].X, m_Rec[Index].Y));//序号
            //}
            this.Invalidate();
        }

        /// <summary>
        /// 设置单个料的颜色（根据Row，Col）
        /// </summary>
        /// <param name="CurRow">设定行</param>
        /// <param name="CurCol">设定列</param>
        /// <param name="MatColor">颜色</param>
        public void SetSingleMatColor(int rowIndex, int colIndex, LFStatus status)
        {
            int XCol = 0;
            int YRow = 0;
            //if (bmp == null)
            //{
            //    return;
            //}
            //Graphics gph = Graphics.FromImage(bmp);
            if (m_DisLocationType == DislocationType.None)
            {
                XCol = FirstXPos + ColPlace * (colIndex % ColNo);
                YRow = FirstYPos + RowPlace * (rowIndex % RowNo);
            }
            else if (m_DisLocationType == DislocationType.Left)
            {
                if (rowIndex % 2 == 0)   //奇数行
                {
                    XCol = FirstXPos + ColPlace * (colIndex % ColNo);
                }
                else   //偶数行
                {
                    XCol = FirstXPos + ColPlace * (colIndex % ColNo) + ColPlace * 1 / 2;
                }
                YRow = FirstYPos + RowPlace * (rowIndex % RowNo);
            }
            else if (m_DisLocationType == DislocationType.Right)
            {
                if (rowIndex % 2 == 0)   //奇数行
                {
                    XCol = FirstXPos + ColPlace * (colIndex % ColNo) - ColPlace * 1 / 2;
                }
                else  //偶数行
                {
                    XCol = FirstXPos + ColPlace * (colIndex % ColNo);
                }
                YRow = FirstYPos + RowPlace * (rowIndex % RowNo);
            }
            else
            {
                XCol = FirstXPos + ColPlace * (colIndex % ColNo);
                YRow = FirstYPos + RowPlace * (rowIndex % RowNo);
            }
            Rectangle rec = new Rectangle(XCol, YRow, ColSize, RowSize);


            gph.FillRectangle(vBrush[(int)status], rec);
            //写序号标记
            int Index = -1;
            if (m_StartPointType == StartPointType.LeftTop)
            {
                if (m_CircleType == CirlceType.LeftToRight)
                {
                    Index = colIndex + rowIndex * ColNo + 1;   //序号从1开始
                }
            }
            else if (m_StartPointType == StartPointType.RightTop)
            {


            }
            gph.DrawString(Index.ToString(), new Font("微软雅黑", 8), Brushes.Black, new PointF(XCol, YRow));//序号
            this.Invalidate();
        }

        /// <summary>
        /// 根据整体状态 显示整个Map图的颜色（与“错位方式”无关）
        /// </summary>
        /// <param name="status"></param>
        /// <param name="vBrush"></param>
        public void ShowAllMatColor(int[] status)
        {
            if(RowNo == 1 && ColNo ==1)
            {
                return;
            }
            //计算新的位置
            int[] n新的顺序 = new int[100 * 100];
            for (int Index = 1; Index <= RowNo * ColNo; Index++)
            {
                if(status[Index] == (int)LFStatus.ManualNoMat)
                {
                    n新的顺序[Index] = 0;
                }
                else
                {
                    //计算当前穴位号前面的穴位号有多少被屏蔽
                    int nCount = 0;
                    for (int i = 1;i<= Index;i++)
                    {
                        if (status[i] == (int)LFStatus.ManualNoMat)
                        {
                            nCount++;
                        }
                    }
                    n新的顺序[Index] = Index - nCount;
                }
            }
            //
            for (int Index = 1; Index <= RowNo * ColNo; Index++)   //Index从1开始（因为外部Tray盘的index是从1开始）
            {
                if (status[Index] != (int)LFStatus.ManualNoMat)
                {
                    //显示颜色
                    gph.FillRectangle(vBrush[status[Index]], m_Rec[Index]);
                    //gph.FillEllipse(vBrush[status[Index]], m_Rec[Index]);


                    // 要显示的字符
                    string text = Index.ToString();
                    // 设置字体和格式
                    StringFormat format = new StringFormat();
                    format.Alignment = StringAlignment.Center;
                    format.LineAlignment = StringAlignment.Center;
                    // 计算椭圆的中心点
                    PointF center = new PointF(m_Rec[Index].Left + m_Rec[Index].Width / 2, m_Rec[Index].Top + m_Rec[Index].Height / 2);


                    SetFontSize(text, center, format);
                    //int FontLSize = 5;
                    //int FontXLSize = 7;
                    //int FontXLLSize = 12;


                    //if (ColSize > 15)
                    //{
                    //    Font font = new Font("微软雅黑", FontXLLSize);
                    //    gph.DrawString(text, font, Brushes.Black, center, format);
                    //}
                    //else if (ColSize <= 15 && ColSize > 10)
                    //{
                    //    Font font = new Font("微软雅黑", FontXLSize);
                    //    gph.DrawString(text, font, Brushes.Black, center, format);
                    //    //写序号标记
                    //}
                    //else if (ColSize <= 10)
                    //{
                    //    Font font = new Font("微软雅黑", FontLSize);
                    //    gph.DrawString(text, font, Brushes.Black, center, format);
                    //}

                    //if (ColSize > 15)
                    //{
                    //    Font font = new Font("微软雅黑", 5);
                    //    gph.DrawString(text, font, Brushes.Black, center, format);
                    //}
                    //else if (ColSize <= 15 && ColSize > 10)
                    //{
                    //    Font font = new Font("微软雅黑", 5);
                    //    gph.DrawString(text, font, Brushes.Black, center, format);
                    //    //写序号标记
                    //}
                    //else if (ColSize <= 10)
                    //{
                    //    Font font = new Font("微软雅黑",5);
                    //    gph.DrawString(text, font, Brushes.Black, center, format);
                    //}




                    ////显示序号
                    //if (ColSize > 15)
                    //{
                    //    //写序号标记
                    //    gph.DrawString(Index.ToString(), new Font("微软雅黑", 7), Brushes.Black, new PointF(m_Rec[Index].X, m_Rec[Index].Y));//序号，从1开始
                    //    //gph.DrawString(n新的顺序[Index].ToString(), new Font("微软雅黑", 7), Brushes.Black, new PointF(m_Rec[Index].X, m_Rec[Index].Y));//序号，从1开始
                    //}
                    //else if (ColSize <= 15 && ColSize > 10)
                    //{
                    //    //写序号标记
                    //    gph.DrawString(Index.ToString(), new Font("微软雅黑", 5), Brushes.Black, new PointF(m_Rec[Index].X, m_Rec[Index].Y));//序号，从1开始
                    //    //gph.DrawString(n新的顺序[Index].ToString(), new Font("微软雅黑", 5), Brushes.Black, new PointF(m_Rec[Index].X, m_Rec[Index].Y));//序号
                    //}
                    //else if (ColSize <= 10)
                    //{
                    //    //写序号标记
                    //    gph.DrawString(Index.ToString(), new Font("微软雅黑", 5), Brushes.Black, new PointF(m_Rec[Index].X, m_Rec[Index].Y));//序号，从1开始
                    //    //gph.DrawString(n新的顺序[Index].ToString(), new Font("微软雅黑", 5), Brushes.Black, new PointF(m_Rec[Index].X, m_Rec[Index].Y));//序号
                    //}


                    ////显示序号
                    //if (ColSize > 15)
                    //{
                    //    //写序号标记
                    //    gph.DrawString(Index.ToString(), new Font("微软雅黑", 7), Brushes.Black, new PointF(m_Rec[Index].X + ColSize / 5, m_Rec[Index].Y + RowSize / 4));//序号，从1开始
                    //                                                                                                                                                 //gph.DrawString(Index.ToString(), new Font("微软雅黑", 7), Brushes.Black, new PointF(m_Rec[Index].X, m_Rec[Index].Y));//序号，从1开始
                    //                                                                                                                                                 //gph.DrawString(n新的顺序[Index].ToString(), new Font("微软雅黑", 7), Brushes.Black, new PointF(m_Rec[Index].X, m_Rec[Index].Y));//序号，从1开始
                    //}
                    //else if (ColSize <= 15 && ColSize > 10)
                    //{
                    //    //写序号标记
                    //    gph.DrawString(Index.ToString(), new Font("微软雅黑", 5), Brushes.Black, new PointF(m_Rec[Index].X + ColSize / 4, m_Rec[Index].Y + RowSize / 4));//序号，从1开始
                    //                                                                                                                                                 // gph.DrawString(Index.ToString(), new Font("微软雅黑", 5), Brushes.Black, new PointF(m_Rec[Index].X, m_Rec[Index].Y));//序号，从1开始
                    //                                                                                                                                                 //gph.DrawString(n新的顺序[Index].ToString(), new Font("微软雅黑", 5), Brushes.Black, new PointF(m_Rec[Index].X, m_Rec[Index].Y));//序号
                    //}
                    //else if (ColSize <= 10)
                    //{
                    //    //写序号标记
                    //    gph.DrawString(Index.ToString(), new Font("微软雅黑", 5), Brushes.Black, new PointF(m_Rec[Index].X + ColSize / 4, m_Rec[Index].Y + RowSize / 4));//序号，从1开始
                    //    //gph.DrawString(n新的顺序[Index].ToString(), new Font("微软雅黑", 5), Brushes.Black, new PointF(m_Rec[Index].X, m_Rec[Index].Y));//序号
                    //}



                }
                else
                {
                    //刷成背景色
                    gph.FillRectangle(new System.Drawing.SolidBrush(Color.LightCyan), m_Rec[Index]);
                }
            }
            this.Invalidate();
        }

        public void Show设置盘Color(int[] status)
        {
            if (RowNo == 1 && ColNo == 1)
            {
                return;
            }
            //计算新的位置
            int[] n新的顺序 = new int[100 * 100];
            for (int Index = 1; Index <= RowNo * ColNo; Index++)
            {
                if (status[Index] == (int)LFStatus.ManualNoMat)
                {
                    n新的顺序[Index] = 0;
                }
                else
                {
                    //计算当前穴位号前面的穴位号有多少被屏蔽
                    int nCount = 0;
                    for (int i = 1; i <= Index; i++)
                    {
                        if (status[i] == (int)LFStatus.ManualNoMat)
                        {
                            nCount++;
                        }
                    }
                    n新的顺序[Index] = Index - nCount;
                }
            }
            //
            for (int Index = 1; Index <= RowNo * ColNo; Index++)   //Index从1开始（因为外部Tray盘的index是从1开始）
            {
                //if (status[Index] != (int)LFStatus.ManualNoMat)
                //{
                //显示颜色
               gph.FillRectangle(vBrush[status[Index]], m_Rec[Index]);


                //Rectangle m_Rectemp=new Rectangle() ;
                //if (m_Rec[Index].Width != m_Rec[Index].Height)
                //{

                //    m_Rectemp = m_Rec[Index];

                //    m_Rectemp.Width = m_Rectemp.Width < m_Rectemp.Height ? m_Rectemp.Width : m_Rectemp.Height;

                //    m_Rectemp.Height = m_Rectemp.Width;

                //}
                //gph.FillEllipse(vBrush[status[Index]], m_Rectemp);


                //gph.FillEllipse(vBrush[status[Index]], m_Rec[Index]);


                // 要显示的字符
                string text = Index.ToString();
                // 设置字体和格式
                StringFormat format = new StringFormat();
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                // 计算椭圆的中心点
                PointF center = new PointF(m_Rec[Index].Left + m_Rec[Index].Width / 2, m_Rec[Index].Top + m_Rec[Index].Height / 2);

                SetFontSize(text, center, format);

                //int FontLSize = 5;
                //int FontXLSize = 7;
                //int FontXLLSize = 12;


                //if (ColSize > 15)
                //{
                //    Font font = new Font("微软雅黑", FontXLLSize);
                //    gph.DrawString(text, font, Brushes.Black, center, format);
                //}
                //else if (ColSize <= 15 && ColSize > 10)
                //{
                //    Font font = new Font("微软雅黑", FontXLSize);
                //    gph.DrawString(text, font, Brushes.Black, center, format);
                //    //写序号标记
                //}
                //else if (ColSize <= 10)
                //{
                //    Font font = new Font("微软雅黑", FontLSize);
                //    gph.DrawString(text, font, Brushes.Black, center, format);
                //}
                




                ////显示序号
                //if (ColSize > 15)
                //{
                //    //写序号标记
                //    gph.DrawString(Index.ToString(), new Font("微软雅黑", 7), Brushes.Black, new PointF(m_Rec[Index].X + ColSize / 5, m_Rec[Index].Y + RowSize / 4));//序号，从1开始
                //                                                                                                                                                 //gph.DrawString(Index.ToString(), new Font("微软雅黑", 7), Brushes.Black, new PointF(m_Rec[Index].X, m_Rec[Index].Y));//序号，从1开始
                //                                                                                                                                                 //gph.DrawString(n新的顺序[Index].ToString(), new Font("微软雅黑", 7), Brushes.Black, new PointF(m_Rec[Index].X, m_Rec[Index].Y));//序号，从1开始
                //}
                //else if (ColSize <= 15 && ColSize > 10)
                //{
                //    //写序号标记
                //    gph.DrawString(Index.ToString(), new Font("微软雅黑", 5), Brushes.Black, new PointF(m_Rec[Index].X + ColSize / 4, m_Rec[Index].Y + RowSize / 4));//序号，从1开始
                //                                                                                                                                                 // gph.DrawString(Index.ToString(), new Font("微软雅黑", 5), Brushes.Black, new PointF(m_Rec[Index].X, m_Rec[Index].Y));//序号，从1开始
                //                                                                                                                                                 //gph.DrawString(n新的顺序[Index].ToString(), new Font("微软雅黑", 5), Brushes.Black, new PointF(m_Rec[Index].X, m_Rec[Index].Y));//序号
                //}
                //else if (ColSize <= 10)
                //{
                //    //写序号标记
                //    gph.DrawString(Index.ToString(), new Font("微软雅黑", 5), Brushes.Black, new PointF(m_Rec[Index].X + ColSize / 4, m_Rec[Index].Y + RowSize / 4));//序号，从1开始
                //                                                                                                                                                 //gph.DrawString(n新的顺序[Index].ToString(), new Font("微软雅黑", 5), Brushes.Black, new PointF(m_Rec[Index].X, m_Rec[Index].Y));//序号
                //}
                ////}
                //else
                //{
                //    //刷成背景色
                //    gph.FillRectangle(new System.Drawing.SolidBrush(Color.LightCyan), m_Rec[Index]);
                //}
            }
            this.Invalidate();
        }

        /// <summary>
        /// 通过拖选的区域获取生产起始截止坐标
        /// </summary>
        /// <param name="StartPoint">拖选的起始点</param>
        /// <param name="EndPoint">拖选的结束点</param>
        /// <param name="StartRow">起始点行</param>
        /// <param name="StartCol">起始点列</param>
        /// <param name="EndRow">结束点行</param>
        /// <param name="EndCol">结束点列</param>
        public void FindAreaPro(Point StartPoint, Point EndPoint, out int StartRow, out int StartCol, out int EndRow, out int EndCol)
        {
            StartRow = -1;
            StartCol = -1;
            EndRow = -1;
            EndCol = -1;
         
            ////计算起始坐标
            //int TemColUnint = (EndPoint.X - FirstColPos) / ColPlace_Unit;
            //int TemRowUnint = (StartPoint.Y - FirstRowPos) / RowPlace_Unit;
            //int TemCol = TemColUnint * ColNo;
            //for (int i = TemCol; i < TemCol + ColNo; i++)
            //{
            //    for (int j = 0; j < RowNo; j++)
            //    {
            //        int XCol = FirstX - ColPlace * (i % ColNo) - ColPlace_Unit * (i / ColNo);
            //        int YRow = FirstY + RowPlace * (j % RowNo) + RowPlace_Unit * (j / RowNo);

            //        if (XCol <= EndPoint.X && (YRow + ColSize) >= StartPoint.Y && StartRow == -1)
            //        {
            //            StartRow = j;
            //            StartCol = i;
            //            break;
            //        }
            //    }
            //}
            ////计算结束坐标
            //int TemColUnint2 = (StartPoint.X - DrawCol) / ColPlace_Unit;
            //int TemRowUnint2 = (EndPoint.Y - FirstRowPos) / RowPlace_Unit;

            //int TemCol2 = TemColUnint2 * ColNo;
            //int TempxSearch = -1;
            //for (int i = TemCol2; i < TemCol2 + ColNo; i++)
            //{
            //    int XCol = FirstX - ColPlace * (i % ColNo) - ColPlace_Unit * (i / ColNo);
            //    if ((XCol + ColSize) >= StartPoint.X)
            //    {
            //        continue;
            //    }
            //    else if (EndCol == -1)
            //    {
            //        TempxSearch = 0;
            //        EndCol = i - 1;
            //        break;
            //    }
            //}

            //if (EndCol == -1 && TempxSearch == -1)
            //{
            //    EndCol = TemCol2 + ColNo - 1;
            //}
            //int TempySearch = -1;
            //for (int y = 0; y < RowNo; y++)
            //{
            //    int YRow = FirstY + RowPlace * (y % RowNo) + RowPlace_Unit * (y / RowNo);
            //    if (YRow <= EndPoint.Y)
            //    {
            //        continue;
            //    }
            //    else
            //    {
            //        TempySearch = 0;
            //        EndRow = y - 1;
            //        break;
            //    }

            //}
            //if (EndRow == -1 && TempySearch == -1)
            //{
            //    EndRow = RowNo - 1;
            //}
        }

        /// <summary>
        /// 显示勾选区域
        /// </summary>
        /// <param name="ph"></param>
        /// <param name="StartRow">起始点行</param>
        /// <param name="StartCol">起始点列</param>
        /// <param name="EndRow">结束点行</param>
        /// <param name="EndCol">结束点列</param>
        public void CreatAreaPro(Graphics ph, int StartRow, int StartCol, int EndRow, int EndCol)
        {
            //if (StartRow == -1 || StartCol == -1 || EndRow == -1 || EndCol == -1)
            //    return;

            //Graphics gph = ph;
            //Pen PenRec = new Pen(Color.Red, 2);
            //int XCol = 0;
            //int YRow = 0;
            //for (int m = StartCol; m <= EndCol; m++)
            //{
            //    for (int n = StartRow; n <= EndRow; n++)
            //    {
            //        XCol = FirstX - ColPlace * (m % ColNo) - ColPlace_Unit * (m / ColNo);
            //        YRow = FirstY + RowPlace * (n % RowNo) + RowPlace_Unit * (n / RowNo);
            //        Rectangle rec = new Rectangle(XCol, YRow, ColSize, RowSize);
            //        gph.DrawRectangle(PenRec, rec);
            //        gph.FillRectangle(Brushes.Green, rec);
            //    }
            //}
        }

        /// <summary>
        /// 设置标题
        /// </summary>
        /// <param name="StrType"></param>
        /// <param name="MatColor"></param>
        public void SetTitle(ref string[] StrType,ref Brush[]MatColor)
        {
            int XDis = 0;

            int XCol = XDis / 2;
            int YRow = 5;
           
            //if (bmp == null)
            //{
            //    return;
            //}
            //Graphics gph = Graphics.FromImage(bmp);
            Pen PenRec = new Pen(Color.Red, 2);
          
            for (int i = 0; i < StrType.Length; i++)
            {
                if (StrType[i] !=null)
                {

                    Rectangle rec = new Rectangle(XCol + i * XCol, YRow, 25, 25);
                    gph.DrawRectangle(PenRec, rec);
                    gph.FillRectangle(MatColor[i], rec);
                    gph.DrawString(StrType[i], new Font("宋体", 10), Brushes.Black,
                    new PointF(XCol + i * XCol + 50, YRow));//Y轴坐标
                }
               
            }
             this.Invalidate();
        }

        public void SetFontSize(string text, PointF center, StringFormat format)
        {
            int FontLSize = 5;
            int FontXLSize = 7;
            int FontXLLSize = 12;

            if (ColSize > 15)
            {
                Font font = new Font("微软雅黑", FontXLLSize);
                gph.DrawString(text, font, Brushes.Black, center, format);
            }
            else if (ColSize <= 15 && ColSize > 10)
            {
                Font font = new Font("微软雅黑", FontXLSize);
                gph.DrawString(text, font, Brushes.Black, center, format);
                //写序号标记
            }
            else if (ColSize <= 10)
            {
                Font font = new Font("微软雅黑", FontLSize);
                gph.DrawString(text, font, Brushes.Black, center, format);
            }

        }


    }
}
