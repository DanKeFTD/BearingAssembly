using System;
using ViewWindow;
using System.Collections;
using HalconDotNet;
using ViewROI.Config;
using System.Collections.Generic;

namespace ViewWindow.Model
{
	public delegate void IconicDelegate(int val);
	public delegate void FuncDelegate();

	/// <summary>
	/// This class works as a wrapper class for the HALCON window
	/// HWindow. HWndCtrl is in charge of the visualization.
	/// You can move and zoom the visible image part by using GUI component 
	/// inputs or with the mouse. The class HWndCtrl uses a graphics stack 
	/// to manage the iconic objects for the display. Each object is linked 
	/// to a graphical context, which determines how the object is to be drawn.
	/// The context can be changed by calling changeGraphicSettings().
	/// The graphical "modes" are defined by the class GraphicsContext and 
	/// map most of the dev_set_* operators provided in HDevelop.
	/// </summary>
	public class HWndCtrl
	{
		/// <summary>No action is performed on mouse events</summary>  //取消
		public const int MODE_VIEW_NONE       = 10;

		/// <summary>Zoom is performed on mouse events</summary>  //缩放
		public const int MODE_VIEW_ZOOM       = 11;

		/// <summary>Move is performed on mouse events</summary>   //移动
		public const int MODE_VIEW_MOVE       = 12;

		/// <summary>Magnification is performed on mouse events</summary>   //利用小窗口进行放大
		public const int MODE_VIEW_ZOOMWINDOW	= 13;   


		public const int MODE_INCLUDE_ROI     = 1;

		public const int MODE_EXCLUDE_ROI     = 2;


		/// <summary>
		/// Constant describes delegate message to signal new image
		/// </summary>
		public const int EVENT_UPDATE_IMAGE   = 31;
		/// <summary>
		/// Constant describes delegate message to signal error
		/// when reading an image from file
		/// </summary>
		public const int ERR_READING_IMG      = 32;
		/// <summary> 
		/// Constant describes delegate message to signal error
		/// when defining a graphical context
		/// </summary>
		public const int ERR_DEFINING_GC      = 33;

		/// <summary> 
		/// Maximum number of HALCON objects that can be put on the graphics 
		/// stack without loss. For each additional object, the first entry 
		/// is removed from the stack again.
		/// </summary>
		private const int MAXNUMOBJLIST       = 50;//原始值为50 实际上2都可以,因这里只是存储背景图片


		private int    stateView;
		private bool   mousePressed = false;
		private double startX,startY;

		/// <summary>HALCON window</summary>
		private HWindowControl hWindowControl;

		/// <summary>
		/// Instance of ROIController, which manages ROI interaction
		/// </summary>
		private ROIController roiController;

		/* dispROI is a flag to know when to add the ROI models to the 
		   paint routine and whether or not to respond to mouse events for 
		   ROI objects */
		private int           dispROI;

        /// <summary>
        /// 缩放事件开关
        /// </summary>
        public bool drawModel = false;

		/* Basic parameters, like dimension of window and displayed image part */
		private int   windowWidth;
		private int   windowHeight;
		private int   imageWidth;
		private int   imageHeight;

		private int[] CompRangeX;
		private int[] CompRangeY;


		private int    prevCompX, prevCompY;
		private double stepSizeX, stepSizeY;


		/* Image coordinates, which describe the image part that is displayed  
		   in the HALCON window */
		private double ImgRow1, ImgCol1, ImgRow2, ImgCol2;

		/// <summary>Error message when an exception is thrown</summary>
		public string  exceptionText = "";


		/* Delegates to send notification messages to other classes */
		/// <summary>
		/// Delegate to add information to the HALCON window after 
		/// the paint routine has finished
		/// </summary>
		public FuncDelegate   addInfoDelegate;

		/// <summary>
		/// Delegate to notify about failed tasks of the HWndCtrl instance
		/// </summary>
		public IconicDelegate NotifyIconObserver;


		private HWindow ZoomWindow;
		private double  zoomWndFactor;
		private double  zoomAddOn;
		private int     zoomWndSize;


		/// <summary> 
		/// List of HALCON objects to be drawn into the HALCON window. 
		/// The list shouldn't contain more than MAXNUMOBJLIST objects, 
		/// otherwise the first entry is removed from the list.
		/// </summary>
        private ArrayList HObjList;

		/// <summary>
		/// Instance that describes the graphical context for the
		/// HALCON window. According on the graphical settings
		/// attached to each HALCON object, this graphical context list 
		/// is updated constantly.
		/// </summary>
		private GraphicsContext	mGC;

		public HWndCtrl()
		{ }

		/// <summary> 
		/// Initializes the image dimension, mouse delegation, and the 
		/// graphical context setup of the instance.
		/// </summary>
		/// <param name="view"> HALCON window </param>
	    public  HWndCtrl(HWindowControl view)
		{
			hWindowControl = view;
			stateView = MODE_VIEW_NONE;
			windowWidth = hWindowControl.Size.Width;
			windowHeight = hWindowControl.Size.Height;

			zoomWndFactor = (double)imageWidth / hWindowControl.Width;
			zoomAddOn = Math.Pow(0.9, 5);
			zoomWndSize = 150;

			/*default*/
			CompRangeX = new int[] { 0, 100 };
			CompRangeY = new int[] { 0, 100 };

			prevCompX = prevCompY = 0;

			dispROI = MODE_INCLUDE_ROI;//1;

			hWindowControl.HMouseUp += new HalconDotNet.HMouseEventHandler(this.mouseUp);
			hWindowControl.HMouseDown += new HalconDotNet.HMouseEventHandler(this.mouseDown);
            hWindowControl.HMouseWheel += new HalconDotNet.HMouseEventHandler(this.HMouseWheel);
			hWindowControl.HMouseMove += new HalconDotNet.HMouseEventHandler(this.mouseMoved);

			addInfoDelegate = new FuncDelegate(dummyV);
			NotifyIconObserver = new IconicDelegate(dummy);

			// graphical stack 
			HObjList = new ArrayList(20);
			mGC = new GraphicsContext();
			mGC.gcNotification = new GCDelegate(exceptionGC);
		}

        private void HMouseWheel(object sender, HMouseEventArgs e)
        {
            ////关闭缩放事件
            //if (drawModel)
            //{
            //    return;
            //}

            double scale;
            if (e.Delta > 0)
                scale = 0.9;
            else
                scale = 1 / 0.9;

            zoomImage(e.X, e.Y, scale);

        }

		/// <summary>
		/// Read dimensions of the image to adjust own window settings
		/// </summary>
		/// <param name="image">HALCON image</param>
		private void setImagePart(HImage image)
		{
			string s;
			int w,h;

			image.GetImagePointer1(out s, out w, out h);
			setImagePart(0, 0, h, w);
		}

		/// <summary>
		/// Adjust window settings by the values supplied for the left 
		/// upper corner and the right lower corner
		/// </summary>
		/// <param name="r1">左上角的Y坐标</param>
		/// <param name="c1">左上角的X坐标</param>
		/// <param name="r2">右下角的Y坐标</param>
		/// <param name="c2">右下角的X坐标</param>
		private void setImagePart(int r1, int c1, int r2, int c2)
		{
			ImgRow1 = r1;
			ImgCol1 = c1;
			ImgRow2 = r2;
			ImgCol2 = c2;

			System.Drawing.Rectangle rect = hWindowControl.ImagePart;
			rect.X = (int)ImgCol1;
			rect.Y = (int)ImgRow1;
			//rect.Height = (int)imageHeight;
			//rect.Width = (int)imageWidth;
			rect.Height = (int)r2;    //高度
			rect.Width = (int)c2;     //宽度
			hWindowControl.ImagePart = rect;
		}

		/// <summary>
		/// Sets the view mode for mouse events in the HALCON window
		/// (zoom, move, magnify or none).
		/// </summary>
		/// <param name="mode">One of the MODE_VIEW_* constants</param>
        protected internal void setViewState(int mode)
		{
			stateView = mode;

			if (roiController != null)
				roiController.resetROI();
		}

		/********************************************************************/
		private void dummy(int val)
		{
		}

		private void dummyV()
		{
		}

		/*******************************************************************/
		private void exceptionGC(string message)
		{
			exceptionText = message;
			NotifyIconObserver(ERR_DEFINING_GC);
		}

		/// <summary>
		/// Paint or don't paint the ROIs into the HALCON window by 
		/// defining the parameter to be equal to 1 or not equal to 1.
		/// </summary>
		public void setDispLevel(int mode)
		{
			dispROI = mode;
		}





		/****************************************************************************/
		/*                          graphical element                               */
		/****************************************************************************/
		private void zoomImage(double x, double y, double scale)
		{
            ////关闭缩放事件
            //if (drawModel)
            //{
            //    return;
            //}

			double lengthC, lengthR;
			double percentC, percentR;
			int    lenC, lenR;

            percentC = (x - ImgCol1) / (ImgCol2 - ImgCol1);
            percentR = (y - ImgRow1) / (ImgRow2 - ImgRow1);

            lengthC = (ImgCol2 - ImgCol1) * scale;
            lengthR = (ImgRow2 - ImgRow1) * scale;

            //percentC = (x - 0) / (ImgCol2 - 0);
            //percentR = (y - 0) / (ImgRow2 - 0);

            //lengthC = (ImgCol2 - 0) * scale;
            //lengthR = (ImgRow2 - 0) * scale;

            ImgCol1 = x - lengthC * percentC;
			ImgCol2 = x + lengthC * (1 - percentC);

			ImgRow1 = y - lengthR * percentR;
			ImgRow2 = y + lengthR * (1 - percentR);

			lenC = (int)Math.Round(lengthC);
			lenR = (int)Math.Round(lengthR);

			System.Drawing.Rectangle rect = hWindowControl.ImagePart;
			rect.X = (int)Math.Round(ImgCol1);
			rect.Y = (int)Math.Round(ImgRow1);
			rect.Width = (lenC > 0) ? lenC : 1;
			rect.Height = (lenR > 0) ? lenR : 1;
			hWindowControl.ImagePart = rect;

            double _zoomWndFactor = 1;
            _zoomWndFactor = scale * zoomWndFactor;

            if (zoomWndFactor < 0.001 && _zoomWndFactor < zoomWndFactor)
            {
                //超过一定缩放比例就不再缩放
                resetWindow();
                return;
            }
            if (zoomWndFactor > 1000 && _zoomWndFactor > zoomWndFactor)
            {
                //超过一定缩放比例就不在缩放
                resetWindow();
                return;
            }
			//zoomWndFactor = _zoomWndFactor;
			zoomWndFactor *= scale;

            repaint();
		}

		/// <summary>
		/// Scales the image in the HALCON window according to the 
		/// value scaleFactor
		/// </summary>
		public void zoomImage(double scaleFactor)
		{

			double midPointX, midPointY;

			if (((ImgRow2 - ImgRow1) == scaleFactor * imageHeight) &&
				((ImgCol2 - ImgCol1) == scaleFactor * imageWidth))
			{
				repaint();
				return;
			}

			ImgRow2 = ImgRow1 + imageHeight;
			ImgCol2 = ImgCol1 + imageWidth;

			midPointX = ImgCol1;
			midPointY = ImgRow1;

			zoomWndFactor = (double)imageWidth / hWindowControl.Width;
			zoomImage(midPointX, midPointY, scaleFactor);
		}


		/// <summary>
		/// Scales the HALCON window according to the value scale
		/// </summary>
		public void scaleWindow(double scale)
		{
			ImgRow1 = 0;
			ImgCol1 = 0;

			ImgRow2 = imageHeight;
			ImgCol2 = imageWidth;

			hWindowControl.Width = (int)(ImgCol2 * scale);
			hWindowControl.Height = (int)(ImgRow2 * scale);

			zoomWndFactor = ((double)imageWidth / hWindowControl.Width);
		}

		/// <summary>
		/// Recalculates the image-window-factor, which needs to be added to 
		/// the scale factor for zooming an image. This way the zoom gets 
		/// adjusted to the window-image relation, expressed by the equation 
		/// imageWidth/viewPort.Width.
		/// </summary>
		public void setZoomWndFactor()
		{
			zoomWndFactor = ((double)imageWidth / hWindowControl.Width);
		}

		/// <summary>
		/// Sets the image-window-factor to the value zoomF
		/// </summary>
		public void setZoomWndFactor(double zoomF)
		{
			zoomWndFactor = zoomF;
		}

		/*******************************************************************/
		private void moveImage(double motionX, double motionY)
		{
			ImgRow1 += -motionY;
			ImgRow2 += -motionY;

			ImgCol1 += -motionX;
			ImgCol2 += -motionX;

			System.Drawing.Rectangle rect = hWindowControl.ImagePart;
			rect.X = (int)Math.Round(ImgCol1);
			rect.Y = (int)Math.Round(ImgRow1);
			hWindowControl.ImagePart = rect;

			repaint();
		}


		/// <summary>
		/// Resets all parameters that concern the HALCON window display 
		/// setup to their initial values and clears the ROI list.
		/// </summary>
		public void resetAll()
		{
            //lxh 20230220 修改  resetAll包含resetWindow
            resetWindow();

			if (roiController != null)
				roiController.reset();
		}

		public void resetROI()
		{
			if (roiController != null)
				roiController.reset();
		}

		/// <summary>
		/// 将窗口初始化，取消缩放
		/// </summary>
		public void resetWindow()
		{
			zoomWndFactor = (double)imageWidth / hWindowControl.Width;

			//让图像按照原始的长宽比，居中显示
			int partWidth, partHeight;
			double scale1 = (double)imageWidth / (double)imageHeight;
			double scale2 = (double)hWindowControl.Width / (double)hWindowControl.Height;
			if (scale1 > scale2)
			{
				partWidth = (int)imageWidth;
				double partH = imageWidth * hWindowControl.Height / hWindowControl.Width;
				partHeight = (int)Math.Round(partH);
				int Row1 = (partHeight - imageHeight) / 2;
				setImagePart(- Row1, 0, partHeight - 1, partWidth - 1); // -Row1
			}
			else
			{
				int a = hWindowControl.Size.Width;
				int b = hWindowControl.Size.Height;
				int winRow, winCol, winWidth, winHeight;
				hWindowControl.HalconWindow.GetWindowExtents(out winRow, out winCol, out winWidth, out winHeight);

				double partW = imageHeight * hWindowControl.Width / hWindowControl.Height;
				partWidth = (int)Math.Round(partW);
				partHeight = (int)imageHeight;
				int Col1 = (partWidth - imageWidth) / 2;
				setImagePart(0, - Col1, partHeight - 1, partWidth - 1);
			}
		}


		/*************************************************************************/
		/*      			 Event handling for mouse	   	                     */
		/*************************************************************************/
		private void mouseDown(object sender, HalconDotNet.HMouseEventArgs e)
		{
			//在绘制模式下，右键可以结束绘制,所以return ；不在绘制模式下，可以恢复原图显示
			if (drawModel)
				return;
			//stateView = MODE_VIEW_MOVE;
			if (e.Button == System.Windows.Forms.MouseButtons.Left)   //按下左键，才将此标志位 设置为true ；右键不设置
			{
				mousePressed = true;
				stateView = MODE_VIEW_MOVE;
			}
            else if (e.Button == System.Windows.Forms.MouseButtons.Right)   //按下右键键，恢复图像原图显示
			{
				stateView = MODE_VIEW_NONE;
			}
			try
			{
				int activeROIidx = -1;
				if (roiController != null && (dispROI == MODE_INCLUDE_ROI))
				{
					activeROIidx = roiController.mouseDownAction(e.X, e.Y);
				}
				if (activeROIidx == -1)
				{
					switch (stateView)
					{
						case MODE_VIEW_MOVE:
							startX = e.X;
							startY = e.Y;
							break;
						case MODE_VIEW_ZOOM:
							break;
						case MODE_VIEW_NONE:    //右键单击，恢复原图
							if (e.Button == System.Windows.Forms.MouseButtons.Right)
								resetWindow();
							repaint();
							if (e.Button == System.Windows.Forms.MouseButtons.Left)
								startX = e.X;
							startY = e.Y;
							break;
						case MODE_VIEW_ZOOMWINDOW:
							activateZoomWindow((int)e.X, (int)e.Y);
							break;
						default:
							break;
					}
				}
			}
            catch
            {

            }
			//end of if
		}

		/*******************************************************************/
		private void activateZoomWindow(int X, int Y)
		{
			double posX, posY;
			int zoomZone;

			if (ZoomWindow != null)
				ZoomWindow.Dispose();

			HOperatorSet.SetSystem("border_width", 10);
			ZoomWindow = new HWindow();

			posX = ((X - ImgCol1) / (ImgCol2 - ImgCol1)) * hWindowControl.Width;
			posY = ((Y - ImgRow1) / (ImgRow2 - ImgRow1)) * hWindowControl.Height;

			zoomZone = (int)((zoomWndSize / 2) * zoomWndFactor * zoomAddOn);
			ZoomWindow.OpenWindow((int)posY - (zoomWndSize / 2), (int)posX - (zoomWndSize / 2),
								   zoomWndSize, zoomWndSize,
								   hWindowControl.HalconID, "visible", "");
			ZoomWindow.SetPart(Y - zoomZone, X - zoomZone, Y + zoomZone, X + zoomZone);
			repaint(ZoomWindow);
			ZoomWindow.SetColor("black");
		}

        public void raiseMouseup()
        {
            mousePressed = false;

            if (roiController != null
                && (roiController.activeROIidx != -1)
                && (dispROI == MODE_INCLUDE_ROI))
            {
                roiController.NotifyRCObserver(ROIController.EVENT_UPDATE_ROI);
            }
            else if (stateView == MODE_VIEW_ZOOMWINDOW)
            {
                ZoomWindow.Dispose();
            }
        }
		/*******************************************************************/
		private void mouseUp(object sender, HalconDotNet.HMouseEventArgs e)
		{
			mousePressed = false;

			//在绘制模式下，return
			if (drawModel)
                return;

			if (roiController != null
				&& (roiController.activeROIidx != -1)
				&& (dispROI == MODE_INCLUDE_ROI))
			{
				roiController.NotifyRCObserver(ROIController.EVENT_UPDATE_ROI);
			}
			else if (stateView == MODE_VIEW_ZOOMWINDOW)
			{
				ZoomWindow.Dispose();
			}
		}

		/*******************************************************************/
		private void mouseMoved(object sender, HalconDotNet.HMouseEventArgs e)
		{
			//在“绘制模式”下，右键结束绘制,所以return
			if (drawModel)
                return;
			//不在“图像移动模式”下，移动没有作用
			if (!mousePressed)
				return;

			double motionX, motionY;
			double posX, posY;
			double zoomZone;

			if (roiController != null && (roiController.activeROIidx != -1) && (dispROI == MODE_INCLUDE_ROI))
			{
				roiController.mouseMoveAction(e.X, e.Y);
			}
			else if (stateView == MODE_VIEW_MOVE)
			{
				motionX = ((e.X - startX));
				motionY = ((e.Y - startY));

				if (((int)motionX != 0) || ((int)motionY != 0))
				{
					moveImage(motionX, motionY);
					startX = e.X - motionX;
					startY = e.Y - motionY;
				}
			}
			else if (stateView == MODE_VIEW_ZOOMWINDOW)
			{
				HSystem.SetSystem("flush_graphic", "false");
				ZoomWindow.ClearWindow();


				posX = ((e.X - ImgCol1) / (ImgCol2 - ImgCol1)) * hWindowControl.Width;
				posY = ((e.Y - ImgRow1) / (ImgRow2 - ImgRow1)) * hWindowControl.Height;
				zoomZone = (zoomWndSize / 2) * zoomWndFactor * zoomAddOn;

				ZoomWindow.SetWindowExtents((int)posY - (zoomWndSize / 2),
											(int)posX - (zoomWndSize / 2),
											zoomWndSize, zoomWndSize);
				ZoomWindow.SetPart((int)(e.Y - zoomZone), (int)(e.X - zoomZone),
								   (int)(e.Y + zoomZone), (int)(e.X + zoomZone));
				repaint(ZoomWindow);

				HSystem.SetSystem("flush_graphic", "true");
				ZoomWindow.DispLine(-100.0, -100.0, -100.0, -100.0);
			}
		}

		/// <summary>
		/// To initialize the move function using a GUI component, the HWndCtrl
		/// first needs to know the range supplied by the GUI component. 
		/// For the x direction it is specified by xRange, which is 
		/// calculated as follows: GuiComponentX.Max()-GuiComponentX.Min().
		/// The starting value of the GUI component has to be supplied 
		/// by the parameter Init
		/// </summary>
		public void setGUICompRangeX(int[] xRange, int Init)
		{
			int cRangeX;

			CompRangeX = xRange;
			cRangeX = xRange[1] - xRange[0];
			prevCompX = Init;
			stepSizeX = ((double)imageWidth / cRangeX) * (imageWidth / windowWidth);

		}

		/// <summary>
		/// To initialize the move function using a GUI component, the HWndCtrl
		/// first needs to know the range supplied by the GUI component. 
		/// For the y direction it is specified by yRange, which is 
		/// calculated as follows: GuiComponentY.Max()-GuiComponentY.Min().
		/// The starting value of the GUI component has to be supplied 
		/// by the parameter Init
		/// </summary>
		public void setGUICompRangeY(int[] yRange, int Init)
		{
			int cRangeY;

			CompRangeY = yRange;
			cRangeY = yRange[1] - yRange[0];
			prevCompY = Init;
			stepSizeY = ((double)imageHeight / cRangeY) * (imageHeight / windowHeight);
		}


		/// <summary>
		/// Resets to the starting value of the GUI component.
		/// </summary>
		public void resetGUIInitValues(int xVal, int yVal)
		{
			prevCompX = xVal;
			prevCompY = yVal;
		}

		/// <summary>
		/// Moves the image by the value valX supplied by the GUI component
		/// </summary>
		public void moveXByGUIHandle(int valX)
		{
			double motionX;

			motionX = (valX - prevCompX) * stepSizeX;

			if (motionX == 0)
				return;

			moveImage(motionX, 0.0);
			prevCompX = valX;
		}


		/// <summary>
		/// Moves the image by the value valY supplied by the GUI component
		/// </summary>
		public void moveYByGUIHandle(int valY)
		{
			double motionY;

			motionY = (valY - prevCompY) * stepSizeY;

			if (motionY == 0)
				return;

			moveImage(0.0, motionY);
			prevCompY = valY;
		}

		/// <summary>
		/// Zooms the image by the value valF supplied by the GUI component
		/// </summary>
		public void zoomByGUIHandle(double valF)
		{
			double x, y, scale;
			double prevScaleC;



			x = (ImgCol1 + (ImgCol2 - ImgCol1) / 2);
			y = (ImgRow1 + (ImgRow2 - ImgRow1) / 2);

			prevScaleC = (double)((ImgCol2 - ImgCol1) / imageWidth);
			scale = ((double)1.0 / prevScaleC * (100.0 / valF));

			zoomImage(x, y, scale);
		}

		/// <summary>
		/// Triggers a repaint of the HALCON window
		/// </summary>
		public void repaint()
		{
			repaint(hWindowControl.HalconWindow);
		}

		/// <summary>
		/// Repaints the HALCON window 'window'
		/// </summary>
		public void repaint(HalconDotNet.HWindow window)
		{
            try
            {
				//显示图像和轮廓
			    int count = HObjList.Count;
			    HObjectEntry entry;

				HSystem.SetSystem("flush_graphic", "false");
			    window.ClearWindow();
			    mGC.stateOfSettings.Clear();
				//设置颜色和线型，用于显示结果  lxh 20240615 增加
				window.SetColor("green");
				window.SetLineStyle(new HTuple());
				for (int i=0; i < count; i++)
			    {
				    entry = ((HObjectEntry)HObjList[i]);
					if (entry != null)
					{
				    mGC.applyContext(window, entry.gContext);
				    window.DispObj(entry.HObj);
			    }

			    }

                //显示带颜色的ROI
                showHObjectWithColorList();
				//
			    addInfoDelegate();
				//显示ROI
			    if (roiController != null && (dispROI == MODE_INCLUDE_ROI))
				    roiController.paintData(window);

			    HSystem.SetSystem("flush_graphic", "true");

                //注释了下面语句,会导致窗口无法实现缩放和拖动
                window.SetColor("black");
                window.DispLine(-100.0, -100.0, -101.0, -101.0);

            }
            catch (Exception)
            {

            }
		}



		/********************************************************************/
		/*                      GRAPHICSSTACK                               */
		/********************************************************************/

		/// <summary>
		/// Adds an iconic object to the graphics stack similar to the way
		/// it is defined for the HDevelop graphics stack.
		/// </summary>
		/// <param name="obj">Iconic object</param>
		public void addIconicVar(HObject obj)
		{
            //////先把HObjImageList给全部释放了,源代码 会出现内存泄漏问题
            //for (int i = 0; i < HObjImageList.Count; i++)
            //{
            //    ((HObjectEntry)HObjImageList[i]).clear();
            //}

            HObjectEntry entry;

			if (obj == null)
				return;
            
            //HTuple classValue=null;
            //HOperatorSet.GetObjClass(img, out classValue);
            //if (!classValue.S.Equals("image"))
            //{
            //    return;
            //}
            

			if (obj is HImage)
            {
				double r, c;
				int h, w, area;
				string s;

				area = ((HImage)obj).GetDomain().AreaCenter(out r, out c);
				((HImage)obj).GetImagePointer1(out s, out w, out h);

				if (area == (w * h))
				{
					//清空ROI
					cleaHObjList();
					//每当传入背景图的时候 ,清空HObjectWithColorList
					clearHObjectWithColorList();

					//if ((h != imageHeight) || (w != imageWidth))
					//{
					//	imageHeight = h;
					//	imageWidth = w;
					//	zoomWndFactor = (double)imageWidth / viewPort.Width;
					//	setImagePart(0, 0, h, w);
					//}

					//20230618-1513 lxh修改
					if ((h != imageHeight) || (w != imageWidth))   //如果是新的尺寸不一样的图像，就得重新setImagePart
					{
						imageHeight = h;
						imageWidth = w;
						// zoomWndFactor = (double)imageWidth / viewPort.Width;

						//让图像不变形，居中显示
						int partWidth, partHeight;
						double scale1 = (double)imageWidth / (double)imageHeight;
						double scale2 = (double)hWindowControl.Width / (double)hWindowControl.Height;
						if (scale1 > scale2)
						{
							zoomWndFactor = (double)imageWidth / hWindowControl.Width;

							partWidth = imageWidth;
							partHeight = imageWidth * hWindowControl.Height / hWindowControl.Width;
							int Row1 = (partHeight - imageHeight) / 2;
							setImagePart(-Row1, 0, partHeight - 1, partWidth - 1);
						}
						else
						{
							zoomWndFactor = (double)imageHeight / hWindowControl.Height;

							partWidth = imageHeight * hWindowControl.Width / hWindowControl.Height;
							partHeight = imageHeight;
							int Col1 = (partWidth - imageWidth) / 2;
							setImagePart(0, -Col1, partHeight - 1, partWidth - 1);
						}
					}
				}
			}

			entry = new HObjectEntry(obj, mGC.copyContextList());

			HObjList.Add(entry);

            if (HObjList.Count > MAXNUMOBJLIST)
            {
                //需要自己手动释放
                ((HObjectEntry)HObjList[0]).clear();
                HObjList.RemoveAt(1);
            }		
		}


		/// <summary>
		/// Clears all entries from the graphics stack 
		/// </summary>
		public void cleaHObjList()
		{
			HObjList.Clear();
		}

		/// <summary>
		/// Returns the number of items on the graphics stack
		/// </summary>
		public int getListCount()
		{
			return HObjList.Count;
		}

		/// <summary>
		/// Changes the current graphical context by setting the specified mode
		/// (constant starting by GC_*) to the specified value.
		/// </summary>
		/// <param name="mode">
		/// Constant that is provided by the class GraphicsContext
		/// and describes the mode that has to be changed, 
		/// e.g., GraphicsContext.GC_COLOR
		/// </param>
		/// <param name="val">
		/// Value, provided as a string, 
		/// the mode is to be changed to, e.g., "blue" 
		/// </param>
		public void changeGraphicSettings(string mode, string val)
		{
			switch (mode)
			{
				case GraphicsContext.GC_COLOR:
					mGC.setColorAttribute(val);
					break;
				case GraphicsContext.GC_DRAWMODE:
					mGC.setDrawModeAttribute(val);
					break;
				case GraphicsContext.GC_LUT:
					mGC.setLutAttribute(val);
					break;
				case GraphicsContext.GC_PAINT:
					mGC.setPaintAttribute(val);
					break;
				case GraphicsContext.GC_SHAPE:
					mGC.setShapeAttribute(val);
					break;
				default:
					break;
			}
		}

		/// <summary>
		/// Changes the current graphical context by setting the specified mode
		/// (constant starting by GC_*) to the specified value.
		/// </summary>
		/// <param name="mode">
		/// Constant that is provided by the class GraphicsContext
		/// and describes the mode that has to be changed, 
		/// e.g., GraphicsContext.GC_LINEWIDTH
		/// </param>
		/// <param name="val">
		/// Value, provided as an integer, the mode is to be changed to, 
		/// e.g., 5 
		/// </param>
		public void changeGraphicSettings(string mode, int val)
		{
			switch (mode)
			{
				case GraphicsContext.GC_COLORED:
					mGC.setColoredAttribute(val);
					break;
				case GraphicsContext.GC_LINEWIDTH:
					mGC.setLineWidthAttribute(val);
					break;
				default:
					break;
			}
		}

		/// <summary>
		/// Changes the current graphical context by setting the specified mode
		/// (constant starting by GC_*) to the specified value.
		/// </summary>
		/// <param name="mode">
		/// Constant that is provided by the class GraphicsContext
		/// and describes the mode that has to be changed, 
		/// e.g.,  GraphicsContext.GC_LINESTYLE
		/// </param>
		/// <param name="val">
		/// Value, provided as an HTuple instance, the mode is 
		/// to be changed to, e.g., new HTuple(new int[]{2,2})
		/// </param>
		public void changeGraphicSettings(string mode, HTuple val)
		{
			switch (mode)
			{
				case GraphicsContext.GC_LINESTYLE:
					mGC.setLineStyleAttribute(val);
					break;
				default:
					break;
			}
		}

		/// <summary>
		/// Clears all entries from the graphical context list
		/// </summary>
		public void clearGraphicContext()
		{
			mGC.clear();
		}

		/// <summary>
		/// Returns a clone of the graphical context list (hashtable)
		/// </summary>
		public Hashtable getGraphicContext()
		{
			return mGC.copyContextList();
		}

        /// <summary>
        /// Registers an instance of an ROIController with this window 
        /// controller (and vice versa).
        /// </summary>
        /// <param name="rC"> 
        /// Controller that manages interactive ROIs for the HALCON window 
        /// </param>
        protected internal void setROIController(ROIController rC)
        {
            roiController = rC;
            rC.setViewController(this);
            this.setViewState(HWndCtrl.MODE_VIEW_NONE);
        }
        /// <summary>
        /// 添加设定显示的图像
        /// </summary>
        /// <param name="image"></param>
        protected internal void addImageShow(HObject image)
        {
            addIconicVar(image);
        }


        #region 再次显示region和 xld

        /// <summary>
        /// hObjectList用来存储存入的HObject
        /// </summary>
        public List<HObjectWithColor> hObjectWithColorList = new List<HObjectWithColor>();


		/// <summary>
		/// 重新开辟内存保存 防止被传入的HObject在其他地方dispose后,不能重现
		/// </summary>
		/// <param name="hObj">传入的region.xld,image</param>
		/// <param name="color">颜色</param>
		/// 

		public void DispObj(HObject hObj, string color, bool isPaint)
        {
            lock (this)
            {
                //判断是否透明
                if (!isPaint)
                {
                    if (color != null)
                    {
						HOperatorSet.SetDraw(hWindowControl.HalconWindow, "margin");
						HOperatorSet.SetColor(hWindowControl.HalconWindow, color);
                    }
                    else
                    {
						HOperatorSet.SetDraw(hWindowControl.HalconWindow, "margin");
						HOperatorSet.SetColor(hWindowControl.HalconWindow, "green");
                    } 
                }
				else
				{
					HOperatorSet.SetDraw(hWindowControl.HalconWindow, "fill");
					HOperatorSet.SetColor(hWindowControl.HalconWindow, color);
					//if (color == "red")
					//{
					//hWindowControl.HalconWindow.SetRgba(255, 0, 0, 175);
					//}
     //               else
     //               {
					//	hWindowControl.HalconWindow.SetRgba(255, 175 , 0, 0);
					//}
				}

				if (hObj != null && hObj.IsInitialized())
                {
                    HObject temp = new HObject(hObj);
                    hObjectWithColorList.Add(new HObjectWithColor(temp, color) { isPaintObj=isPaint});
					//
                    hWindowControl.HalconWindow.DispObj(temp);
                }

                //恢复默认的绿色（不透明，不填充）
                HOperatorSet.SetColor(hWindowControl.HalconWindow, "green");
				//恢复默认的模式
				HOperatorSet.SetDraw(hWindowControl.HalconWindow, "margin");
			}
        }


		public void DispText(string conten,string color,int row,int col,int size=10)
        {
			lock (this)
			{
				//显示指定的颜色
				if (color != null)
				{
					HOperatorSet.SetColor(hWindowControl.HalconWindow, color);
				}
				else
				{
					HOperatorSet.SetColor(hWindowControl.HalconWindow, "red");
				}
                if (!string.IsNullOrEmpty(conten))
                {
					var hobj = new HTextObject();
					hobj.DspText = conten;
					hobj.Row = row;
					hobj.Col = col;
					hobj.Color = color;
					hobj.FontSize = size;
					hObjectWithColorList.Add(hobj);

                    var font = hWindowControl.HalconWindow.QueryFont();
                    var fontsize = $"{font.SArr[0]}-{size}";
                    hWindowControl.HalconWindow.SetFont(fontsize);
					hWindowControl.HalconWindow.SetTposition(row, col);
					hWindowControl.HalconWindow.WriteString(hobj.DspText);
				}

				//恢复默认的红色
				HOperatorSet.SetColor(hWindowControl.HalconWindow, "red");
			}
		}


		        //===== 2026-12-20 修改：P0-2 新增临时文字显示方法：只把文字画到窗口，不写入 hObjectWithColorList（原 DispText 每帧会追加 HTextObject，长期涂抹导致列表无限膨胀、缩放重绘越来越卡）=====
        public void DispTextTemp(string conten, string color, int row, int col, int size = 10)
        {
            lock (this)
            {
                try
                {
                    if (color != null)
                    {
                        HOperatorSet.SetColor(hWindowControl.HalconWindow, color);
                    }
                    else
                    {
                        HOperatorSet.SetColor(hWindowControl.HalconWindow, "red");
                    }
                    if (!string.IsNullOrEmpty(conten))
                    {
                        var font = hWindowControl.HalconWindow.QueryFont();
                        var fontsize = $"{font.SArr[0]}-{size}";
                        hWindowControl.HalconWindow.SetFont(fontsize);
                        hWindowControl.HalconWindow.SetTposition(row, col);
                        hWindowControl.HalconWindow.WriteString(conten);
                    }
                    //恢复默认的红色
                    HOperatorSet.SetColor(hWindowControl.HalconWindow, "red");
                }
                catch (Exception)
                {
                    //临时提示文字显示失败不影响绘制流程
                }
            }
        }

        //===== 2026-12-20 修改：P1-1 新增窗口像素坐标→图像坐标换算（供掩膜编辑鼠标事件用，和 repaint 共用 ImgRow1..ImgCol2 同一套缩放参数）=====
        //===== 2026-12-20 修改：实测修正（测试时掩膜被画到图像右下方外面）：HWindowControl 的 HMouseEventArgs.X/Y 本身就是图像坐标（列/行），
        //       同文件 zoomImage(e.X, e.Y)、ZoomWindow.SetPart(e.Y±.., e.X±..)、roiController.mouseDownAction(e.X, e.Y) 都直接把 e.X/e.Y 当图像坐标使用；
        //       P1 初版把它们当窗口像素，又按 ImgRow1..ImgCol2 和控件宽高换算了一次，等于坐标被放大，故此处改为直接透传、不再做任何换算 =====
        public void WindowToImage(double x, double y, out double row, out double col)
        {
            //row = 0;
            //col = 0;
            //int w = hWindowControl.Width;
            //int h = hWindowControl.Height;
            //if (w <= 0 || h <= 0)
            //    return;
            //row = ImgRow1 + y * (ImgRow2 - ImgRow1) / h;
            //col = ImgCol1 + x * (ImgCol2 - ImgCol1) / w;
            row = y;
            col = x;
        }

        //===== 2026-12-20 修改：P1-2/P1-8 掩膜叠加层统一入口：替换上一份掩膜叠加项（旧实现每次退出编辑都往 hObjectWithColorList 追加一份，反复进出会越积越多）=====
        private HObjectWithColor _maskOverlayEntry = null;

        public void SetMaskOverlay(HObject region, string color = "red")
        {
            lock (this)
            {
                try
                {
                    if (_maskOverlayEntry != null)
                    {
                        hObjectWithColorList.Remove(_maskOverlayEntry);
                        if (_maskOverlayEntry.HObject != null)
                            _maskOverlayEntry.HObject.Dispose();
                        _maskOverlayEntry = null;
                    }
                    if (region != null && region.IsInitialized())
                    {
                        HObject temp = new HObject(region);
                        HObjectWithColor entry = new HObjectWithColor(temp, color);
                        entry.isPaintObj = true;
                        hObjectWithColorList.Add(entry);
                        _maskOverlayEntry = entry;
                    }
                }
                catch (Exception)
                {
                    //叠加层设置失败不影响主流程
                }
            }
        }

        public void DispLine(string color, int row1, int col1, int row2, int col2)
		{
			lock (this)
			{
				//显示指定的颜色
				if (color != null)
				{
					HOperatorSet.SetColor(hWindowControl.HalconWindow, color);
				}
				else
				{
					HOperatorSet.SetColor(hWindowControl.HalconWindow, "red");
				}
				var hobj = new HLineObject();
				hobj.Row1 = row1;
				hobj.Col1 = col1;
				hobj.Row2 = row2;
				hobj.Col2 = col2;
				hobj.Color = color;
				hObjectWithColorList.Add(hobj);
				hWindowControl.HalconWindow.DispLine((double)row1,col1,row2,col2);
				//恢复默认的红色
				HOperatorSet.SetColor(hWindowControl.HalconWindow, "red");
			}
		}

		public void DispArrow(string color, int row1, int col1, int row2, int col2,int Size)
		{
			lock (this)
			{
				//显示指定的颜色
				if (color != null)
				{
					HOperatorSet.SetColor(hWindowControl.HalconWindow, color);
				}
				else
				{
					HOperatorSet.SetColor(hWindowControl.HalconWindow, "red");
				}
				var hobj = new HArrowObject();
				hobj.Row1 = row1;
				hobj.Col1 = col1;
				hobj.Row2 = row2;
				hobj.Col2 = col2;
				hobj.Color = color;
				hobj.Size = Size;
				hObjectWithColorList.Add(hobj);
				hWindowControl.HalconWindow.DispArrow((double)row1, col1, row2, col2, Size);
				//恢复默认的红色
				HOperatorSet.SetColor(hWindowControl.HalconWindow, "red");
			}
		}

		public void DispCorss(string color, int row, int col, int Size,int Angle)
		{
			lock (this)
			{
				//显示指定的颜色
				if (color != null)
				{
					HOperatorSet.SetColor(hWindowControl.HalconWindow, color);
				}
				else
				{
					//默认颜色
					HOperatorSet.SetColor(hWindowControl.HalconWindow, "red");
				}
				var hobj = new HCrossObject();
				hobj.Row = row;
				hobj.Col = col;
				hobj.Color = color;
				hobj.Size = Size;
				hobj.Angle = Angle;
				hObjectWithColorList.Add(hobj);
				hWindowControl.HalconWindow.DispCross((double)row, col, Size, Angle);
				//恢复默认的红色
				HOperatorSet.SetColor(hWindowControl.HalconWindow, "red");
			}
		}



		/// <summary>
		/// 每次传入新的背景Image时,清空hObjectList,避免内存没有被释放
		/// </summary>
		public void clearHObjectWithColorList()
        {
            foreach (HObjectWithColor hObjectWithColor in hObjectWithColorList)
            {
                hObjectWithColor.HObject.Dispose();
            }

            hObjectWithColorList.Clear();
            //===== 2026-12-20 修改：P1-8 列表清空后掩膜叠加项引用同步置空，避免悬空引用 =====
            _maskOverlayEntry = null;
        }

        /// <summary>
        /// 将hObjectList中的HObject,按照先后顺序显示出来
        /// </summary>
        private void showHObjectWithColorList()
        {
            try
            {
                foreach (HObjectWithColor item in hObjectWithColorList)
                {
                    if (item.Color != null)
                    {
						if (item.isPaintObj)
						{
							//hWindowControl.HalconWindow.SetRgba(item.R, item.G, item.B, 175 /*item.Alaph*/);

							HOperatorSet.SetColor(hWindowControl.HalconWindow, item.Color);
							hWindowControl.HalconWindow.SetDraw("fill");
						}
						else
						{
							HOperatorSet.SetColor(hWindowControl.HalconWindow, item.Color);
							hWindowControl.HalconWindow.SetDraw("margin");
						}
                    }
                    else
                    {
                        HOperatorSet.SetColor(hWindowControl.HalconWindow, "green");
						hWindowControl.HalconWindow.SetDraw("margin");
					}

					if (item is HTextObject)
					{
						var textObj = (HTextObject)item;
						var fontsize = $"微软雅黑-{textObj.FontSize}";
						hWindowControl.HalconWindow.SetFont(fontsize);
						hWindowControl.HalconWindow.SetTposition(textObj.Row, textObj.Col);
						hWindowControl.HalconWindow.WriteString(textObj.DspText);
					}
					else if(item is HLineObject)
                    {
						var obj = (HLineObject)item;
						hWindowControl.HalconWindow.DispLine((double)obj.Row1,obj.Col1,obj.Row2,obj.Col2);
					}
					else if (item is HArrowObject)
					{
						var obj = (HArrowObject)item;
						hWindowControl.HalconWindow.DispArrow((double)obj.Row1, obj.Col1, obj.Row2, obj.Col2, obj.Size);
					}
					else if (item is HCrossObject)
					{
						var obj = (HCrossObject)item;
						hWindowControl.HalconWindow.DispCross((double)obj.Row, obj.Col, obj.Size, obj.Angle);
					}
					else if(item != null && item.HObject.IsInitialized())
                    {
                        hWindowControl.HalconWindow.DispObj(item.HObject);
                        //恢复默认的红色
                    }
					hWindowControl.HalconWindow.SetDraw("margin");
					HOperatorSet.SetColor(hWindowControl.HalconWindow, "green");
				}
            }
            catch (Exception e)
            {
                //有时候hobj被dispose了,但是其本身不为null,此时则报错. 已经使用IsInitialized解决了 
            }
        }

        #endregion



    }//end of class
}//end of namespace
