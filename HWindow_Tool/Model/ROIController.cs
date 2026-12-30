using System;
using HalconDotNet;
using ViewWindow;
using System.Collections;

namespace ViewWindow.Model
{

	public delegate void FuncROIDelegate();

	/// <summary>
	/// This class creates and manages ROI objects. It responds 
	/// to  mouse device inputs using the methods mouseDownAction and 
	/// mouseMoveAction. You don't have to know this class in detail when you 
	/// build your own C# project. But you must consider a few things if 
	/// you want to use interactive ROIs in your application: There is a
	/// quite close connection between the ROIController and the HWndCtrl 
	/// class, which means that you must 'register' the ROIController
	/// with the HWndCtrl, so the HWndCtrl knows it has to forward user input
	/// (like mouse events) to the ROIController class.  
	/// The visualization and manipulation of the ROI objects is done 
	/// by the ROIController.
	/// This class provides special support for the matching
	/// applications by calculating a model region from the list of ROIs. For
	/// this, ROIs are added and subtracted according to their sign.
	/// </summary>
	public class ROIController
	{

		/// <summary>
		/// Constant for setting the ROI mode: positive ROI sign.
		/// </summary>
		public const int MODE_ROI_POS           = 21;

		/// <summary>
		/// Constant for setting the ROI mode: negative ROI sign.
		/// </summary>
		public const int MODE_ROI_NEG           = 22;

		/// <summary>
		/// Constant for setting the ROI mode: no model region is computed as
		/// the sum of all ROI objects.
		/// </summary>
		public const int MODE_ROI_NONE          = 23;

		/// <summary>Constant describing an update of the model region</summary>
		public const int EVENT_UPDATE_ROI       = 50;

		public const int EVENT_CHANGED_ROI_SIGN = 51;

		/// <summary>Constant describing an update of the model region</summary>
		public const int EVENT_MOVING_ROI       = 52;

		public const int EVENT_DELETED_ACTROI  	= 53;

		public const int EVENT_DELETED_ALL_ROIS = 54;

		public const int EVENT_ACTIVATED_ROI   	= 55;

		public const int EVENT_CREATED_ROI   	  = 56;


		private ROI     newROI;
		private int     m_ROIMode;
		private double  currX, currY;


		/// <summary>Index of the active ROI object</summary>
		public int      activeROIidx;
		public int      deletedIdx;


		public ArrayList ModelROIList;    //
		public HRegion ModelROI;     //创建模板区域

		private string activeCol    = "green";
		private string activeHdlCol = "red";
		private string inactiveCol  = "blue";

		/// <summary>
		/// Reference to the HWndCtrl, the ROI Controller is registered to
		/// </summary>
		public HWndCtrl _HWndCtrl;

		/// <summary>
		/// Delegate that notifies about changes made in the model region
		/// </summary>
		public IconicDelegate  NotifyRCObserver;



		/// <summary>Constructor</summary>
        public ROIController()
		{
			m_ROIMode = MODE_ROI_NONE;
			ModelROIList = new ArrayList();
			activeROIidx = -1;
			ModelROI = new HRegion();
			NotifyRCObserver = new IconicDelegate(dummyI);
			deletedIdx = -1;
			currX = currY = -1;
		}

		/// <summary>Registers the HWndCtrl to this ROIController instance</summary>
		public void setViewController(HWndCtrl view)
		{
			_HWndCtrl = view;
		}

		/// <summary>Gets the ModelROI object</summary>
		public HRegion getModelRegion()
		{
			return ModelROI;
		}

		/// <summary>Gets the List of ROIs created so far</summary>
		public ArrayList getROIList()
		{
			return ModelROIList;
		}

		/// <summary>Get the active ROI</summary>
		public ROI getActiveROI()
		{
            try
            {
                if (activeROIidx != -1)
                    return ((ROI)ModelROIList[activeROIidx]);
                return null;
            }
            catch (Exception)
            {
                return null;
            }
		}

		public int getActiveROIIdx()
		{
			return activeROIidx;
		}

		public void setActiveROIIdx(int active)
		{
			activeROIidx = active;
		}

		public int getDelROIIdx()
		{
			return deletedIdx;
		}

		/// <summary>
		/// To create a new ROI object the application class initializes a 
		/// 'seed' ROI instance and passes it to the ROIController.
		/// The ROIController now responds by manipulating this new ROI
		/// instance.
		/// </summary>
		/// <param name="r">
		/// 'Seed' ROI object forwarded by the application forms class.
		/// </param>
		public void setROIShape(ROI r)
		{
			newROI = r;
			//roiMode.setOperatorFlag(stateROI);
		}


		/// <summary>
		/// Sets the sign of a ROI object to the value 'mode' (MODE_ROI_NONE,
		/// MODE_ROI_POS,MODE_ROI_NEG)
		/// </summary>
		public void setROIMode(int mode)
		{
			m_ROIMode = mode;

			if (activeROIidx != -1)
			{
				((ROI)ModelROIList[activeROIidx]).setOperatorFlag(m_ROIMode);
				_HWndCtrl.repaint();
				NotifyRCObserver(ROIController.EVENT_CHANGED_ROI_SIGN);
			}
		}

		/// <summary>
		/// Removes the ROI object that is marked as active. 
		/// If no ROI object is active, then nothing happens. 
		/// </summary>
		public void removeActive()
		{
			if (activeROIidx != -1)
			{
				ModelROIList.RemoveAt(activeROIidx);
				deletedIdx = activeROIidx;
				activeROIidx = -1;
				_HWndCtrl.repaint();
				NotifyRCObserver(EVENT_DELETED_ACTROI);
			}
		}


		/// <summary>
		/// Calculates the ModelROI region for all objects contained 
		/// in ROIList, by adding and subtracting the positive and 
		/// negative ROI objects.
		/// </summary>
		public bool defineModelROI()
		{
			HRegion tmpAdd, tmpDiff, tmp;
			double row, col;

			if (m_ROIMode == MODE_ROI_NONE)
				return true;

			tmpAdd = new HRegion();
			tmpDiff = new HRegion();
            tmpAdd.GenEmptyRegion();
            tmpDiff.GenEmptyRegion();

			for (int i=0; i < ModelROIList.Count; i++)
			{
				switch (((ROI)ModelROIList[i]).getOperatorFlag())
				{
					case ROI.POSITIVE_FLAG:
						tmp = ((ROI)ModelROIList[i]).getROIRegion();
						tmpAdd = tmp.Union2(tmpAdd);
						break;
					case ROI.NEGATIVE_FLAG:
						tmp = ((ROI)ModelROIList[i]).getROIRegion();
						tmpDiff = tmp.Union2(tmpDiff);
						break;
					default:
						break;
				}//end of switch
			}//end of for

			ModelROI = null;

			if (tmpAdd.AreaCenter(out row, out col) > 0)
			{
				tmp = tmpAdd.Difference(tmpDiff);
				if (tmp.AreaCenter(out row, out col) > 0)
					ModelROI = tmp;
			}

			//in case the set of positiv and negative ROIs dissolve 
			if (ModelROI == null || ModelROIList.Count == 0)
				return false;

			return true;
		}




		/// <summary>Defines the colors for the ROI objects</summary>
		/// <param name="aColor">Color for the active ROI object</param>
		/// <param name="inaColor">Color for the inactive ROI objects</param>
		/// <param name="aHdlColor">
		/// Color for the active handle of the active ROI object
		/// </param>
		public void setDrawColor(string aColor,
								   string aHdlColor,
								   string inaColor)
		{
			if (aColor != "")
				activeCol = aColor;
			if (aHdlColor != "")
				activeHdlCol = aHdlColor;
			if (inaColor != "")
				inactiveCol = inaColor;
		}


		/// <summary>
		/// Paints all objects from the ROIList into the HALCON window
		/// </summary>
		/// <param name="window">HALCON window</param>
		public void paintData(HalconDotNet.HWindow window)
		{
			window.SetDraw("margin");
			window.SetLineWidth(1);

			if (ModelROIList.Count > 0)
			{
                window.SetColor(inactiveCol);
                window.SetDraw("margin");

                for (int i = 0; i < ModelROIList.Count; i++)
				{
                    //window.SetColor(((ROI)ROIList[i]).Color);
					window.SetLineStyle(((ROI)ModelROIList[i]).flagLineStyle);
					((ROI)ModelROIList[i]).draw(window);
				}

				if (activeROIidx != -1)
				{
					window.SetColor(activeCol);
					window.SetLineStyle(((ROI)ModelROIList[activeROIidx]).flagLineStyle);
					((ROI)ModelROIList[activeROIidx]).draw(window);

					window.SetColor(activeHdlCol);
					((ROI)ModelROIList[activeROIidx]).displayActive(window);
				}
			}
		}

		/// <summary>
		/// Reaction of ROI objects to the 'mouse button down' event: changing
		/// the shape of the ROI and adding it to the ROIList if it is a 'seed'
		/// ROI.
		/// </summary>
		/// <param name="imgX">x coordinate of mouse event</param>
		/// <param name="imgY">y coordinate of mouse event</param>
		/// <returns></returns>
		public int mouseDownAction(double imgX, double imgY)
		{
			int idxROI= -1;
			double max = 10000, dist = 0;
			double epsilon = 35.0;			//maximal shortest distance to one of
			//the handles

			if (newROI != null)			 //either a new ROI object is created
			{
				//newROI.createROI(imgX, imgY);
				ModelROIList.Add(newROI);
				newROI = null;
				activeROIidx = ModelROIList.Count - 1;
				_HWndCtrl.repaint();

				NotifyRCObserver(ROIController.EVENT_CREATED_ROI);
			}
			else if (ModelROIList.Count > 0)		// ... or an existing one is manipulated
			{
				activeROIidx = -1;

				for (int i =0; i < ModelROIList.Count; i++)
				{
					dist = ((ROI)ModelROIList[i]).distToClosestHandle(imgX, imgY);
					if ((dist < max) && (dist < epsilon))
					{
						max = dist;
						idxROI = i;
					}
				}//end of for

				if (idxROI >= 0)
				{
					activeROIidx = idxROI;
					NotifyRCObserver(ROIController.EVENT_ACTIVATED_ROI);
				}

				_HWndCtrl.repaint();
			}
			return activeROIidx;
		}

		/// <summary>
		/// Reaction of ROI objects to the 'mouse button move' event: moving
		/// the active ROI.
		/// </summary>
		/// <param name="newX">x coordinate of mouse event</param>
		/// <param name="newY">y coordinate of mouse event</param>
		public void mouseMoveAction(double newX, double newY)
		{
            try
            {
                if ((newX == currX) && (newY == currY))
                    return;

                ((ROI)ModelROIList[activeROIidx]).moveByHandle(newX, newY);
                _HWndCtrl.repaint();
                currX = newX;
                currY = newY;
                NotifyRCObserver(ROIController.EVENT_MOVING_ROI);
            }
            catch (Exception)
            {
               //没有显示roi的时候 移动鼠标会报错
            }

		}

		//===== 2026-12-17 修改：新增方向键按像素平移当前选中ROI（新增方法，旧代码未改动） =====
		/// <summary>
		/// 将当前选中的ROI整体平移(dRow,dCol)个图像像素，用于鼠标选中后用方向键精确微调。
		/// 平移后保持ROI形状/大小/角度不变，并触发重绘，界面上的ROI与卡尺计算读取的坐标同步更新。
		/// </summary>
		/// <param name="dRow">行方向偏移（图像像素，向下为正）</param>
		/// <param name="dCol">列方向偏移（图像像素，向右为正）</param>
		/// <returns>true=已移动；false=当前没有选中的ROI</returns>
		public bool moveActiveROIByOffset(double dRow, double dCol)
		{
			try
			{
				if (activeROIidx < 0 || activeROIidx >= ModelROIList.Count)
					return false;

				ROI activeRoi = ModelROIList[activeROIidx] as ROI;
				if (activeRoi == null)
					return false;

				activeRoi.translate(dRow, dCol);

				//键盘移动后，把鼠标上次的位置缓存清掉，否则紧接着用鼠标拖动时首帧可能被当作“坐标未变”而跳过
				currX = -1;
				currY = -1;

				if (_HWndCtrl != null)
				{
					_HWndCtrl.repaint();
				}
				NotifyRCObserver(ROIController.EVENT_UPDATE_ROI);
				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}


		/***********************************************************/
		public void dummyI(int v)
		{

		}

        /*****************************/
        /// <summary>
        /// 在指定位置显示ROI--Rectangle1
        /// </summary>
        /// <param name="row1"></param>
        /// <param name="col1"></param>
        /// <param name="row2"></param>
        /// <param name="col2"></param>
        /// <param name="rois"></param>
        public void displayRect1(string color, double row1, double col1, double row2, double col2)
        {
            setROIShape(new ROIRectangle1());
            
            if (newROI != null)			 //either a new ROI object is created
            {
                newROI.createRectangle1(row1, col1, row2, col2);
                newROI.Type = newROI.GetType().Name;
                newROI.Color = color;
                ModelROIList.Add(newROI);
                newROI = null;
                activeROIidx = ModelROIList.Count - 1;
                _HWndCtrl.repaint();

                NotifyRCObserver(ROIController.EVENT_CREATED_ROI);
            }
        }
        public void displayTextRect1(string color, double row1, double col1, double row2, double col2)
        {
            setROIShape(new ROIText());

            if (newROI != null)			 //either a new ROI object is created
            {
                newROI.createRectangle1(row1, col1, row2, col2);
                newROI.Type = newROI.GetType().Name;
                newROI.Color = color;
                ModelROIList.Add(newROI);
                newROI = null;
                activeROIidx = ModelROIList.Count - 1;
                _HWndCtrl.repaint();

                NotifyRCObserver(ROIController.EVENT_CREATED_ROI);
            }
        }
        /// <summary>
        /// 在指定位置显示ROI--Rectangle2
        /// </summary>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <param name="phi"></param>
        /// <param name="length1"></param>
        /// <param name="length2"></param>
        /// <param name="rois"></param>
        public void displayRect2(string color,double row, double col, double phi, double length1, double length2)
        {
            setROIShape(new ROIRectangle2());

            if (newROI != null)			 //either a new ROI object is created
            {
                newROI.createRectangle2(col, row, phi, length1, length2);
                newROI.Type = newROI.GetType().Name;
                newROI.Color = color;
                ModelROIList.Add(newROI);
                newROI = null;
                activeROIidx = ModelROIList.Count - 1;
                _HWndCtrl.repaint();

                NotifyRCObserver(ROIController.EVENT_CREATED_ROI);
            }
        }
        /// <summary>
        /// 在指定位置生成ROI--Circle
        /// </summary>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <param name="radius"></param>
        /// <param name="rois"></param>
        public void displayCircle(string color, double row, double col, double radius)
        {
            setROIShape(new ROICircle());
            
            if (newROI != null)			 //either a new ROI object is created
            {
                newROI.createCircle(row, col, radius);
                newROI.Type = newROI.GetType().Name;
                newROI.Color = color;
                ModelROIList.Add(newROI);
                newROI = null;
                activeROIidx = ModelROIList.Count - 1;
                _HWndCtrl.repaint();

                NotifyRCObserver(ROIController.EVENT_CREATED_ROI);
            }
        }
        /// <summary>
        /// 在指定位置显示ROI--Line
        /// </summary>
        /// <param name="beginRow"></param>
        /// <param name="beginCol"></param>
        /// <param name="endRow"></param>
        /// <param name="endCol"></param>
        /// <param name="rois"></param>
        public void displayLine(string color, double beginRow, double beginCol, double endRow, double endCol)
        {
            this.setROIShape(new ROILine());

            if (newROI != null)			 //either a new ROI object is created
            {
                newROI.createLine(beginRow, beginCol, endRow, endCol);
                newROI.Type = newROI.GetType().Name;
                newROI.Color = color;
                ModelROIList.Add(newROI);
                newROI = null;
                activeROIidx = ModelROIList.Count - 1;
                _HWndCtrl.repaint();

                NotifyRCObserver(ROIController.EVENT_CREATED_ROI);
            }
        }
        /// <summary>
        /// 在指定位置生成ROI--Rectangle1
        /// </summary>
        /// <param name="row1"></param>
        /// <param name="col1"></param>
        /// <param name="row2"></param>
        /// <param name="col2"></param>
        /// <param name="rois"></param>
        protected internal void genRect1(double row1, double col1, double row2, double col2, ref System.Collections.Generic.List<ROI> rois)
        {
            setROIShape(new ROIRectangle1());

            if (rois == null)
            {
                rois = new System.Collections.Generic.List<ROI>();
            }

            if (newROI != null)			 //either a new ROI object is created
            {
                newROI.createRectangle1(row1, col1, row2, col2);
                newROI.Type = newROI.GetType().Name;
                rois.Add(newROI);
                ModelROIList.Add(newROI);
                newROI = null;
                activeROIidx = ModelROIList.Count - 1;
                _HWndCtrl.repaint();

                NotifyRCObserver(ROIController.EVENT_CREATED_ROI);
            }
        }

        /// <summary>
        /// 在指定位置生成ROI--TXT
        /// </summary>
        /// <param name="row1"></param>
        /// <param name="col1"></param>
        /// <param name="row2"></param>
        /// <param name="col2"></param>
        /// <param name="rois"></param>
        protected internal void genTxtRect1(string txt,double row1, double col1, double row2, double col2, ref System.Collections.Generic.List<ROI> rois)
        {
            setROIShape(new ROIText());

            if (rois == null)
            {
                rois = new System.Collections.Generic.List<ROI>();
            }

            if (newROI != null)			 //either a new ROI object is created
            {
                newROI.createRectangle1(txt,row1, col1, row2, col2);                
                newROI.Type = newROI.GetType().Name;
                rois.Add(newROI);
                ModelROIList.Add(newROI);
                newROI = null;
                activeROIidx = ModelROIList.Count - 1;
                _HWndCtrl.repaint();

                NotifyRCObserver(ROIController.EVENT_CREATED_ROI);
            }
        }


        /// <summary>
        /// 在指定位置生成ROI--Rectangle2
        /// </summary>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <param name="phi"></param>
        /// <param name="length1"></param>
        /// <param name="length2"></param>
        /// <param name="rois"></param>
        protected internal void genRect2(double row, double col, double phi, double length1, double length2, ref System.Collections.Generic.List<ROI> rois)
        {
            setROIShape(new ROIRectangle2());

            if (rois == null)
            {
                rois = new System.Collections.Generic.List<ROI>();
            }

            if (newROI != null)			 //either a new ROI object is created
            {
                newROI.createRectangle2(row, col, phi, length1, length2);
                newROI.Type = newROI.GetType().Name;
                rois.Add(newROI);
                ModelROIList.Add(newROI);
                newROI = null;
                activeROIidx = ModelROIList.Count - 1;
                _HWndCtrl.repaint();

                NotifyRCObserver(ROIController.EVENT_CREATED_ROI);
            }
        }
        /// <summary>
        /// 在指定位置生成ROI--Circle
        /// </summary>
        /// <param name="row"></param>
        /// <param name="col"></param>
        /// <param name="radius"></param>
        /// <param name="rois"></param>
        protected internal void genCircle(double row, double col, double radius, ref System.Collections.Generic.List<ROI> rois)
        {
            setROIShape(new ROICircle());

            if (rois == null)
            {
                rois = new System.Collections.Generic.List<ROI>();
            }

            if (newROI != null)			 //either a new ROI object is created
            {
                newROI.createCircle(row, col, radius);
                newROI.Type = newROI.GetType().Name;
                rois.Add(newROI);
                ModelROIList.Add(newROI);
                newROI = null;
                activeROIidx = ModelROIList.Count - 1;
                _HWndCtrl.repaint();

                NotifyRCObserver(ROIController.EVENT_CREATED_ROI);
            }
        }
        /// <summary>
        /// 在指定位置生成ROI--Line
        /// </summary>
        /// <param name="beginRow"></param>
        /// <param name="beginCol"></param>
        /// <param name="endRow"></param>
        /// <param name="endCol"></param>
        /// <param name="rois"></param>
        protected internal void genLine(double beginRow, double beginCol, double endRow, double endCol, ref System.Collections.Generic.List<ROI> rois)
        {
            this.setROIShape(new ROILine());

            if (rois == null)
            {
                rois = new System.Collections.Generic.List<ROI>();
            }

            if (newROI != null)			 //either a new ROI object is created
            {
                newROI.createLine(beginRow, beginCol, endRow, endCol);
                newROI.Type = newROI.GetType().Name;
                rois.Add(newROI);
                ModelROIList.Add(newROI);
                newROI = null;
                activeROIidx = ModelROIList.Count - 1;
                _HWndCtrl.repaint();

                NotifyRCObserver(ROIController.EVENT_CREATED_ROI);
            }
        }
        /// <summary>
        /// 获取当前选中ROI的信息
        /// </summary>
        /// <returns></returns>
        protected internal System.Collections.Generic.List<double> smallestActiveROI(out string name, out int index)
        {
            name = "";
            int activeROIIdx = this.getActiveROIIdx();
            index = activeROIIdx;
            if (activeROIIdx > -1)
            {
                ROI region = this.getActiveROI();
                Type type = region.GetType();
                name = type.Name;

                HTuple smallest = region.getROIData();
                System.Collections.Generic.List<double> resual = new System.Collections.Generic.List<double>();
                for (int i = 0; i < smallest.Length; i++)
                {
                    resual.Add(smallest[i].D);
                }

                return resual;
            }
            else
            {
                return null;
            }
        }

        protected internal ROI smallestActiveROI(out System.Collections.Generic.List<double> data, out int index)
        {
            try
            {
                int activeROIIdx = this.getActiveROIIdx();
                index = activeROIIdx;
                data = new System.Collections.Generic.List<double>();

                if (activeROIIdx > -1)
                {
                    ROI region = this.getActiveROI();
                    Type type = region.GetType();

                    HTuple smallest = region.getROIData();

                    for (int i = 0; i < smallest.Length; i++)
                    {
                        data.Add(smallest[i].D);
                    }

                    return region;
                }
                else
                {
                    return null;
                }

            }
            catch (Exception)
            {
                data = null;
                index = 0;
                return null;
            }
        }

        /// <summary>
        /// 删除当前选中ROI
        /// </summary>
        /// <param name="roi"></param>
        protected internal void removeActiveROI(ref System.Collections.Generic.List<ROI> roi)
        {
            int activeROIIdx = this.getActiveROIIdx();
            if (activeROIIdx > -1)
            {
                this.removeActive();
                roi.RemoveAt(activeROIIdx);
            }
        }
        /// <summary>
        /// 选中激活ROI
        /// </summary>
        /// <param name="index"></param>
        protected internal void selectROI(int index)
        {
            this.activeROIidx = index;
            this.NotifyRCObserver(ROIController.EVENT_ACTIVATED_ROI);
            this._HWndCtrl.repaint();
        }
        /// <summary>
        /// 复位窗口显示
        /// </summary>
        protected internal void resetWindowImage()
        {

            // 这个注释掉就不会每次拍照都重置图片
            //this._HWndCtrl.resetWindow();
            this._HWndCtrl.repaint();
        }

        protected internal void zoomWindowImage()
        {
            this._HWndCtrl.setViewState(HWndCtrl.MODE_VIEW_ZOOM);
        }

        protected internal void moveWindowImage()
        {
            this._HWndCtrl.setViewState(HWndCtrl.MODE_VIEW_MOVE);	
        }

        protected internal void noneWindowImage()
        {
            this._HWndCtrl.setViewState(HWndCtrl.MODE_VIEW_NONE);
        }


        /// <summary>
        /// Clears all variables managing ROI objects
        /// </summary>
        public void reset()
        {
            ModelROIList.Clear();
            activeROIidx = -1;
            ModelROI = null;
            newROI = null;
            NotifyRCObserver(EVENT_DELETED_ALL_ROIS);
        }

        /// <summary>
        /// Deletes this ROI instance if a 'seed' ROI object has been passed
        /// to the ROIController by the application class.
        /// 
        /// </summary>
        public void resetROI()
        {
            activeROIidx = -1;
            newROI = null;
        }
    }//end of class
}//end of namespace
