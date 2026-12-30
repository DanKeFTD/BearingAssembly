using System;
using HalconDotNet;
using ViewROI;
using System.Collections;



namespace ViewROI
{

	public delegate void FuncROIDelegate();

	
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
		public const int EVENT_UPDATE_ROI       = 50;     //更新ROI

		public const int EVENT_CHANGED_ROI_SIGN = 51;     //改变ROI的模式

		/// <summary>Constant describing an update of the model region</summary>
		public const int EVENT_MOVING_ROI       = 52;     //移动ROI

		public const int EVENT_DELETED_ACTROI  	= 53;     //删除激活的ROI

		public const int EVENT_DELETED_ALL_ROIS = 54;     //删除全部ROI

		public const int EVENT_ACTIVATED_ROI   	= 55;     //激活ROI

		public const int EVENT_CREATED_ROI      = 56;     //创建ROI

		private ROI     newROI;
		private int     m_ROIMode;      //ROIController中的ROI模式
		private double  currX, currY;

		/// <summary>Index of the active ROI object</summary>
		public int      activeROIidx;
		public int      deletedIdx;

		/// <summary>List containing all created ROI objects so far</summary>
		public ArrayList ROIList;     //模板Create区域list

		public HRegion ModelROI;   //模板Create区域 

		private string activeCol    = "green";      //激活的ROI颜色
		private string activeHdlCol = "red";        //激活的手柄（handle）颜色（上下左右中）
		private string inactiveCol  = "yellow";     //非激活的ROI颜色

		public HWndCtrl viewController;

		public IconicDelegate  NotifyRCObserver;    //

		/// <summary>Constructor</summary>
		public ROIController()
		{
			m_ROIMode = MODE_ROI_NONE;
			ROIList = new ArrayList();
			activeROIidx = -1;
			ModelROI = new HRegion();
			NotifyRCObserver = new IconicDelegate(dummyI);
			deletedIdx = -1;
			currX = currY = -1;
		}

		/// <summary>Registers the HWndCtrl to this ROIController instance</summary>
		public void setViewController(HWndCtrl view)
		{
			viewController = view;
		}

		/// <summary>Gets the ModelROI object</summary>
		public HRegion getModelRegion()
		{
			return ModelROI;
		}

		/// <summary>Gets the List of ROIs created so far</summary>
		public ArrayList getROIList()
		{
			return ROIList;
		}

		/// <summary>Get the active ROI</summary>
		public ROI getActiveROI()
		{
			if (activeROIidx != -1)
				return ((ROI)ROIList[activeROIidx]);

			return null;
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

		
		public void setROIShape(ROI r)
		{
			newROI = r;
			//newROI.setROIMode(m_ROIMode);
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
                ((ROI)ROIList[activeROIidx]).setROIMode(m_ROIMode);
                viewController.repaint();
                NotifyRCObserver(ROIController.EVENT_CHANGED_ROI_SIGN);
            }
        }

		/// <summary>
		/// Removes the ROI object that is marked as active. 
		/// If no ROI object is active, then nothing happens. 
		/// </summary>
		public void removeActiveROI()
		{
			if (activeROIidx != -1)
			{
				ROIList.RemoveAt(activeROIidx);
				deletedIdx = activeROIidx;
				activeROIidx = -1;
				viewController.repaint();
				NotifyRCObserver(EVENT_DELETED_ACTROI);
			}
		}

		public bool defineModelROI()
		{
			HRegion tmpAdd, tmpDiff, tmp;
			double row, col;

			if (m_ROIMode == MODE_ROI_NONE)   //肯定定义过ROI，所以m_ROIMode 必定不为 MODE_ROI_NONE
				return false;

			tmpAdd = new HRegion();
			tmpDiff = new HRegion();
            tmpAdd.GenEmptyRegion();
            tmpDiff.GenEmptyRegion();

			for (int i=0; i < ROIList.Count; i++)
			{
				switch (((ROI)ROIList[i]).getROIMode())
				{
					case MODE_ROI_POS:
						tmp = ((ROI)ROIList[i]).getRegion();
						tmpAdd = tmp.Union2(tmpAdd);
						break;
					case MODE_ROI_NEG:
						tmp = ((ROI)ROIList[i]).getRegion();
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
			if (ModelROI == null || ROIList.Count == 0)
				return false;

			return true;
		}


		/// <summary>
		/// Clears all variables managing ROI objects
		/// </summary>
		public void reset()
		{
			ROIList.Clear();
			activeROIidx = -1;
			ModelROI = null;
			newROI = null;
			NotifyRCObserver(EVENT_DELETED_ALL_ROIS);
		}

		
		public void resetROI()
		{
			activeROIidx = -1;
			newROI = null;
		}

		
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


		
		public void paintData(HalconDotNet.HWindow window)
		{
			window.SetDraw("margin");
			window.SetLineWidth(1);

			if (ROIList.Count > 0)
			{
				window.SetColor(inactiveCol);
				window.SetDraw("margin");
				for (int i=0; i < ROIList.Count; i++)
				{
					window.SetLineStyle(((ROI)ROIList[i]).flagLineStyle);
					((ROI)ROIList[i]).draw(window);
				}

				if (activeROIidx != -1)
				{
					window.SetColor(activeCol);
					window.SetLineStyle(((ROI)ROIList[activeROIidx]).flagLineStyle);
					((ROI)ROIList[activeROIidx]).draw(window);

					window.SetColor(activeHdlCol);
					((ROI)ROIList[activeROIidx]).displayActive(window);
				}
			}
		}

		
		public int mouseDownAction(double imgX, double imgY)
		{
			int idxROI= -1;
			double max = 10000, dist = 0;
			double epsilon = 35.0;			//maximal shortest distance to one of
			//the handles

			if (newROI != null)			 //either a new ROI object is created
			{
				newROI.createROI(imgX, imgY);
				ROIList.Add(newROI);
				newROI = null;
				activeROIidx = ROIList.Count - 1;
				viewController.repaint();

				NotifyRCObserver(ROIController.EVENT_CREATED_ROI);    //创建ROI
			}
			else if (ROIList.Count > 0)		// ... or an existing one is manipulated
			{
				activeROIidx = -1;

				for (int i =0; i < ROIList.Count; i++)
				{
					dist = ((ROI)ROIList[i]).distToClosestHandle(imgX, imgY);
					if ((dist < max) && (dist < epsilon))
					{
						max = dist;
						idxROI = i;
					}
				}//end of for

				if (idxROI >= 0)
				{
					activeROIidx = idxROI;
					NotifyRCObserver(ROIController.EVENT_ACTIVATED_ROI);   //激活ROI
				}

				viewController.repaint();
			}
			return activeROIidx;
		}

		
		public void mouseMoveAction(double newX, double newY)
		{
			if ((newX == currX) && (newY == currY))
				return;

			((ROI)ROIList[activeROIidx]).moveByHandle(newX, newY);
			viewController.repaint();
			currX = newX;
			currY = newY;
			NotifyRCObserver(ROIController.EVENT_MOVING_ROI);
		}


		/***********************************************************/
		public void dummyI(int v)
		{
			if(v == EVENT_CHANGED_ROI_SIGN)
            {

            }
            else if (v == EVENT_MOVING_ROI)
			{

            }
			else if (v == EVENT_DELETED_ACTROI)
			{

			}
			else if (v == EVENT_DELETED_ALL_ROIS)
			{

			}
			else if (v == EVENT_ACTIVATED_ROI)
			{

			}
			else if (v == EVENT_CREATED_ROI)
			{

			}
		}

	}//end of class
}//end of namespace
