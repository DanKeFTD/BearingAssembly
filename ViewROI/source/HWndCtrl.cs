using System;
using ViewROI;
using System.Collections;
using HalconDotNet;



namespace ViewROI
{
	public delegate void IconicDelegate(int val);
	public delegate void FuncDelegate();

	
	public class HWndCtrl
	{
		/// <summary>No action is performed on mouse events</summary>   //恢复
		public const int MODE_VIEW_NONE       = 10;

		/// <summary>Zoom is performed on mouse events</summary>     //缩放
		public const int MODE_VIEW_ZOOM       = 11;

		/// <summary>Move is performed on mouse events</summary>         //移动
		public const int MODE_VIEW_MOVE       = 12;

		/// <summary>Magnification is performed on mouse events</summary>   //局部放大
		public const int MODE_VIEW_ZOOMWINDOW	= 13;

		/// <summary>
		/// 包含ROI
		/// </summary>
		public const int MODE_INCLUDE_ROI     = 1;

		/// <summary>
		/// 排除ROI
		/// </summary>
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


		private const int MAXNUMOBJLIST       = 50;   //2024.5.16 lxh修改
		//private const int MAXNUMOBJLIST       = 1;   //2023.8.14 lxh修改

		private int    stateView;
		private bool   mousePressed = false;
		private double startX,startY;

		/// <summary>HALCON window</summary>
		private HWindowControl viewPort;

		/// <summary>
		/// Instance of ROIController, which manages ROI interaction
		/// </summary>
		private ROIController roiManager;

		/* dispROI is a flag to know when to add the ROI models to the 
		   paint routine and whether or not to respond to mouse events for 
		   ROI objects */
		private int           dispROI;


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
		/// <summary>
		/// 缩放系数
		/// </summary>
		private double  zoomWndFactor;
		/// <summary>
		/// 
		/// </summary>
		private double  zoomAddOn;
		/// <summary>
		/// 
		/// </summary>
		private int     zoomWndSize;


	
		private ArrayList HObjList;

		
		private GraphicsContext	mGC;

		public HWndCtrl()
        {

        }

		/// <summary> 
		/// Initializes the image dimension, mouse delegation, and the 
		/// graphical context setup of the instance.
		/// </summary>
		/// <param name="view"> HALCON window </param>
		public HWndCtrl(HWindowControl view)
		{
			viewPort = view;

			stateView = MODE_VIEW_NONE;
			windowWidth = viewPort.Size.Width;
			windowHeight = viewPort.Size.Height;

			zoomWndFactor = (double)imageWidth / viewPort.Width;
			zoomAddOn = Math.Pow(0.9, 5);
			zoomWndSize = 150;

			/*default*/
			CompRangeX = new int[] { 0, 100 };
			CompRangeY = new int[] { 0, 100 };

			prevCompX = prevCompY = 0;

			dispROI = MODE_INCLUDE_ROI;//1;

			viewPort.HMouseUp += new HalconDotNet.HMouseEventHandler(this.mouseUp);
			viewPort.HMouseDown += new HalconDotNet.HMouseEventHandler(this.mouseDown);
			viewPort.HMouseMove += new HalconDotNet.HMouseEventHandler(this.mouseMoved);
			viewPort.HMouseWheel += new HalconDotNet.HMouseEventHandler(this.mouseWheel);


			addInfoDelegate = new FuncDelegate(dummyV);
			NotifyIconObserver = new IconicDelegate(dummy);

			// graphical stack 
			HObjList = new ArrayList(20);
			mGC = new GraphicsContext();
			mGC.gcNotification = new GCDelegate(exceptionGC);
		}


		public void useROIController(ROIController rC)
		{
			roiManager = rC;
			rC.setViewController(this);
		}

		public ROIController GetROICont()
        {
		    return roiManager;
		}

		public HWindowControl GetHWC()
        {
			return viewPort;
		}

		/// <summary>
		/// Read dimensions of the image to adjust own window settings
		/// </summary>
		/// <param name="image">HALCON image</param>
		public void setImagePart(HImage image)
		{
			string s;
			int w,h;

			image.GetImagePointer1(out s, out w, out h);
			setImagePart(0, 0, h, w);
		}

		public void setImagePart(int r1, int c1, int r2, int c2)
		{
			ImgRow1 = r1;
			ImgCol1 = c1;
			//ImgRow2 = imageHeight = r2;
			//ImgCol2 = imageWidth = c2;
			ImgRow2 =  r2;
			ImgCol2 =  c2;

			System.Drawing.Rectangle rect = viewPort.ImagePart;
			rect.X = (int)ImgCol1;
			rect.Y = (int)ImgRow1;
            //rect.Height = (int)imageHeight;
            //rect.Width = (int)imageWidth;
            rect.Height = (int)r2;    //高度
            rect.Width = (int)c2;     //宽度
            viewPort.ImagePart = rect;
		}


		/// <summary>
		/// Sets the view mode for mouse events in the HALCON window
		/// (zoom, move, magnify or none).
		/// </summary>
		/// <param name="mode">One of the MODE_VIEW_* constants</param>
		public void setViewState(int mode)
		{
			stateView = mode;

			if (roiManager != null)
				roiManager.resetROI();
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
			double lengthC, lengthR;
			double percentC, percentR;
			int    lenC, lenR;

			percentC = (x - ImgCol1) / (ImgCol2 - ImgCol1);
			percentR = (y - ImgRow1) / (ImgRow2 - ImgRow1);

			lengthC = (ImgCol2 - ImgCol1) * scale;
			lengthR = (ImgRow2 - ImgRow1) * scale;

			ImgCol1 = x - lengthC * percentC;
			ImgCol2 = x + lengthC * (1 - percentC);

			ImgRow1 = y - lengthR * percentR;
			ImgRow2 = y + lengthR * (1 - percentR);

			lenC = (int)Math.Round(lengthC);
			lenR = (int)Math.Round(lengthR);

			System.Drawing.Rectangle rect = viewPort.ImagePart;
			rect.X = (int)Math.Round(ImgCol1);
			rect.Y = (int)Math.Round(ImgRow1);
			rect.Width = (lenC > 0) ? lenC : 1;
			rect.Height = (lenR > 0) ? lenR : 1;
			viewPort.ImagePart = rect;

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

			zoomWndFactor = (double)imageWidth / viewPort.Width;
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

			viewPort.Width = (int)(ImgCol2 * scale);
			viewPort.Height = (int)(ImgRow2 * scale);

			zoomWndFactor = ((double)imageWidth / viewPort.Width);
		}

		
		public void setZoomWndFactor()
		{
			zoomWndFactor = ((double)imageWidth / viewPort.Width);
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

			System.Drawing.Rectangle rect = viewPort.ImagePart;
			rect.X = (int)Math.Round(ImgCol1);
			rect.Y = (int)Math.Round(ImgRow1);
			viewPort.ImagePart = rect;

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

			if (roiManager != null)
				roiManager.reset();
		}

		public void resetROI()
		{
			if (roiManager != null)
				roiManager.reset();
		}

	    public void resetWindow()
		{
            //lxh 20230220 修改
            if (true)
            {
                //imageHeight = h;
                //imageWidth = w;
                zoomWndFactor = (double)imageWidth / viewPort.Width;

                //让图像按照原始的长宽比，居中显示
                int partWidth, partHeight;
                double scale1 = (double)imageWidth / (double)imageHeight;
                double scale2 = (double)viewPort.Width / (double)viewPort.Height;
                if (scale1 > scale2)
                {
                    partWidth = (int)imageWidth;
					double partH = imageWidth * viewPort.Height / viewPort.Width;
					partHeight = (int)Math.Round(partH);
                    int Row1 = (partHeight - imageHeight) / 2;
                    setImagePart(- Row1, 0, partHeight - 1, partWidth - 1);
                    //setImagePart(0, 0, partHeight - 1, partWidth - 1);
                }
                else
                {
					int a = viewPort.Size.Width;
					int b = viewPort.Size.Height;
					int winRow, winCol, winWidth, winHeight;
					viewPort.HalconWindow.GetWindowExtents(out winRow, out winCol, out winWidth, out winHeight);

					double partW = imageHeight * viewPort.Width / viewPort.Height;
					partWidth = (int)Math.Round(partW);
                    partHeight = (int)imageHeight;
                    int Col1 = (partWidth - imageWidth) / 2;
                    setImagePart(0, - Col1, partHeight - 1, partWidth - 1);
                    //setImagePart(0, 0, partHeight - 1, partWidth - 1);
                }
            }

            //ImgRow1 = 0;
            //ImgCol1 = 0;
            //ImgRow2 = imageHeight;
            //ImgCol2 = imageWidth;

            //zoomWndFactor = (double)imageWidth / viewPort.Width;

            //System.Drawing.Rectangle rect = viewPort.ImagePart;
            //rect.X = (int)ImgCol1;
            //rect.Y = (int)ImgRow1;
            //rect.Width = (int)imageWidth;
            //rect.Height = (int)imageHeight;
            //viewPort.ImagePart = rect;
        }


		/*************************************************************************/
		/*      			 Event handling for mouse	   	                     */
		/*************************************************************************/
		private void mouseDown(object sender, HalconDotNet.HMouseEventArgs e)
		{
			if (e.Button == System.Windows.Forms.MouseButtons.Left)
			{
				mousePressed = true;    //按下左键，才将此标志位 设置为true ；右键不设置
			}
			try
			{
				int activeROIidx = -1;
				double scale; 

				if (roiManager != null && (dispROI == MODE_INCLUDE_ROI))
				{
					activeROIidx = roiManager.mouseDownAction(e.X, e.Y);
				}

				if (activeROIidx == -1)     //没有激活的ROI，表示对图像进行处理
				{
					switch (stateView)
					{
						case MODE_VIEW_MOVE:
							startX = e.X;
							startY = e.Y;
							break;
						case MODE_VIEW_ZOOM:
							break;
						case MODE_VIEW_NONE:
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

			posX = ((X - ImgCol1) / (ImgCol2 - ImgCol1)) * viewPort.Width;
			posY = ((Y - ImgRow1) / (ImgRow2 - ImgRow1)) * viewPort.Height;

			zoomZone = (int)((zoomWndSize / 2) * zoomWndFactor * zoomAddOn);
			ZoomWindow.OpenWindow((int)posY - (zoomWndSize / 2), (int)posX - (zoomWndSize / 2),
								   zoomWndSize, zoomWndSize,
								   viewPort.HalconID, "visible", "");
			ZoomWindow.SetPart(Y - zoomZone, X - zoomZone, Y + zoomZone, X + zoomZone);
			repaint(ZoomWindow);
			ZoomWindow.SetColor("black");
		}

		/*******************************************************************/
		public void raiseMouseup()
		{
			mousePressed = false;

			if (roiManager != null
				&& (roiManager.activeROIidx != -1)
				&& (dispROI == MODE_INCLUDE_ROI))
			{
				roiManager.NotifyRCObserver(ROIController.EVENT_UPDATE_ROI);
			}
			else if (stateView == MODE_VIEW_ZOOMWINDOW)
			{
				ZoomWindow.Dispose();
			}
		}

		private void mouseUp(object sender, HalconDotNet.HMouseEventArgs e)
		{
			mousePressed = false;

			if (roiManager != null
				&& (roiManager.activeROIidx != -1)
				&& (dispROI == MODE_INCLUDE_ROI))
			{
				roiManager.NotifyRCObserver(ROIController.EVENT_UPDATE_ROI);
			}
			else if (stateView == MODE_VIEW_ZOOMWINDOW)
			{
				ZoomWindow.Dispose();
			}
		}

		/*******************************************************************/
		private void mouseMoved(object sender, HalconDotNet.HMouseEventArgs e)
		{
			double motionX, motionY;
			double posX, posY;
			double zoomZone;

			if (!mousePressed)
				return;

			if (roiManager != null && (roiManager.activeROIidx != -1) && (dispROI == MODE_INCLUDE_ROI))    //移动ROI
			{
				roiManager.mouseMoveAction(e.X, e.Y);    
			}
			else if (roiManager == null || roiManager.activeROIidx == -1)   //移动图像
			{
				//if (stateView == MODE_VIEW_MOVE)    //20230612修改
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
			}
			else if (stateView == MODE_VIEW_ZOOMWINDOW)   //放大镜
			{
				HSystem.SetSystem("flush_graphic", "false");
				ZoomWindow.ClearWindow();


				posX = ((e.X - ImgCol1) / (ImgCol2 - ImgCol1)) * viewPort.Width;
				posY = ((e.Y - ImgRow1) / (ImgRow2 - ImgRow1)) * viewPort.Height;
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

		private void mouseWheel(object sender, HalconDotNet.HMouseEventArgs e)
        {
			//if(stateView!= MODE_VIEW_ZOOM)
			//	return;
			try
			{
				//mousePressed = true;
				int activeROIidx = -1;
				double scale;

				//if (roiManager != null && (dispROI == MODE_INCLUDE_ROI))
				//{
				//	activeROIidx = roiManager.mouseDownAction(e.X, e.Y);
				//}

				//if (activeROIidx == -1)
				{
					switch (stateView)
					{
						case MODE_VIEW_ZOOM:
							if (e.Delta > 0)
								scale = 0.9;
							else
								scale = 1 / 0.9;
							zoomImage(e.X, e.Y, scale);
							break;
						case MODE_VIEW_NONE:
							if (e.Delta > 0)
								scale = 0.9;
							else
								scale = 1 / 0.9;
							zoomImage(e.X, e.Y, scale);
							break;

						default:
							break;
					}
				}
			}
            catch
            {

            }
		}

		public void setGUICompRangeX(int[] xRange, int Init)
		{
			int cRangeX;

			CompRangeX = xRange;
			cRangeX = xRange[1] - xRange[0];
			prevCompX = Init;
			stepSizeX = ((double)imageWidth / cRangeX) * (imageWidth / windowWidth);

		}

		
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
			repaint(viewPort.HalconWindow);
		}

		/// <summary>
		/// Repaints the HALCON window 'window'
		/// </summary>
		public void repaint(HalconDotNet.HWindow window)
		{
			try
			{
				int count = HObjList.Count;
				HObjectEntry entry;

				HSystem.SetSystem("flush_graphic", "false");
				window.ClearWindow();
				mGC.stateOfSettings.Clear();

				//设置颜色和线型，用于显示结果  lxh 20240516 增加
				window.SetColor("green");
				window.SetLineStyle(new HTuple());
				for (int i = 0; i < count; i++)
				{
					entry = ((HObjectEntry)HObjList[i]);
					mGC.applyContext(window, entry.gContext);
					window.DispObj(entry.HObj);
				}

				addInfoDelegate();

				if (roiManager != null && (dispROI == MODE_INCLUDE_ROI))
					roiManager.paintData(window);

				HSystem.SetSystem("flush_graphic", "true");
				window.SetColor("black");
				window.DispLine(-100.0, -100.0, -101.0, -101.0);
			}
            catch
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
			HObjectEntry entry;

			if (obj == null)
				return;

			if (obj is HImage)
			{
				double r, c;
				int h, w, area;
				string s;

				area = ((HImage)obj).GetDomain().AreaCenter(out r, out c);
				((HImage)obj).GetImagePointer1(out s, out w, out h);

				if (area == (w * h))
				{
					//如果是图像，就清除整个 HObjList
					clearHObjList();

					//if ((h != imageHeight) || (w != imageWidth))
					//{
					//	imageHeight = h;
					//	imageWidth = w;
				    //  zoomWndFactor = (double)imageWidth / viewPort.Width;
					//	setImagePart(0, 0, h, w);
					//}

					//20230221 lxh修改
					if ((h != imageHeight) || (w != imageWidth))   //如果是新的尺寸不一样的图像，就得重新setImagePart
					{
                        imageHeight = h;
                        imageWidth = w;
                       // zoomWndFactor = (double)imageWidth / viewPort.Width;

                        //让图像不变形，居中显示
                        int partWidth, partHeight;
						double scale1 = (double)imageWidth / (double)imageHeight;
						double scale2 = (double)viewPort.Width / (double)viewPort.Height;
						if (scale1 > scale2)
						{
							zoomWndFactor = (double)imageWidth / viewPort.Width;

							partWidth = imageWidth;
							partHeight = imageWidth * viewPort.Height / viewPort.Width;
							int Row1 = (partHeight - imageHeight) / 2;
							setImagePart(- Row1, 0, partHeight - 1, partWidth - 1);
						}
						else
						{
							zoomWndFactor = (double)imageHeight / viewPort.Height;

							partWidth = imageHeight * viewPort.Width / viewPort.Height;
							partHeight = imageHeight;
							int Col1 = (partWidth - imageWidth) / 2;
							setImagePart(0, - Col1, partHeight - 1, partWidth - 1);
						}
					}
                }//if
			}//if

			entry = new HObjectEntry(obj, mGC.copyContextList());

			HObjList.Add(entry);

			if (HObjList.Count > MAXNUMOBJLIST)
				HObjList.RemoveAt(1);
		}


		/// <summary>
		/// Clears all entries from the graphics stack 
		/// </summary>
		public void clearHObjList()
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

	}//end of class
}//end of namespace
