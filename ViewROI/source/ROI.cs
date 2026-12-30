using System;
using HalconDotNet;


namespace ViewROI
{
	public class ROI
	{

		// class members of inheriting ROI classes
		protected int   NumHandles;
		protected int	activeHandleIdx;

		/// <summary>
		/// Flag to define the ROI to be 'positive' or 'negative'.
		/// </summary>
		protected int     m_ROIMode;   //ROI中的ROI模式

		/// <summary>Parameter to define the line style of the ROI.</summary>
		public HTuple     flagLineStyle;

        /// <summary>Constant for a positive ROI flag.</summary>
        public const int POSITIVE_FLAG = ROIController.MODE_ROI_POS;

        /// <summary>Constant for a negative ROI flag.</summary>
        public const int NEGATIVE_FLAG = ROIController.MODE_ROI_NEG;

        public const int  ROI_TYPE_LINE       = 10;
		public const int  ROI_TYPE_CIRCLE     = 11;
		public const int  ROI_TYPE_CIRCLEARC  = 12;
		public const int  ROI_TYPE_RECTANCLE1 = 13;
		public const int  ROI_TYPE_RECTANGLE2 = 14;
        public double  RESIZE_SCALE = 1;

		protected HTuple  lineStyle_posOperation = new HTuple();
		protected HTuple  lineStyle_negOperation = new HTuple(new int[] { 2, 2 });

		/// <summary>Constructor of abstract ROI class.</summary>
		public ROI() { }

		
		public virtual void createROI(double midX, double midY) { }
        public virtual void createLine(double Row1, double Col1, double Row2, double Col2) { }
        public virtual void createCircularArc(double RowC, double ColC, double R, double SPhi, double EPhi) { }
        public virtual void createRectangle1(double midX, double midY, double lenght1, double lenght2) { }
        public virtual void createRectangle2(double midX, double midY, double lenght1, double lenght2,double angle) { }
        public virtual void createCircle(double midX, double midY, double radius) { }
		public virtual void createPoint(double row, double col, double phi, double lineWidth, double lineLength) { }
		public virtual void createCoordinate(double row1, double col1, double phi) { }


		/// <summary>Paints the ROI into the supplied window.</summary>
		/// <param name="window">HALCON window</param>
		public virtual void draw(HalconDotNet.HWindow window) { }

		
		public virtual double distToClosestHandle(double x, double y)
		{
			return 0.0;
		}

		/// <summary> 
		/// Paints the active handle of the ROI object into the supplied window. 
		/// </summary>
		/// <param name="window">HALCON window</param>
		public virtual void displayActive(HalconDotNet.HWindow window) { }

		
		public virtual void moveByHandle(double x, double y) { }
      
       

		/// <summary>Gets the HALCON region described by the ROI.</summary>
		public virtual HRegion getRegion()
		{
			return null;
		}

		public virtual double getDistanceFromStartPoint(double row, double col)
		{
			return 0.0;
		}
		/// <summary>
		/// Gets the model information described by 
		/// the ROI.
		/// </summary> 
		public virtual HTuple getModelData()
		{
			return null;
		}

		/// <summary>Number of handles defined for the ROI.</summary>
		/// <returns>Number of handles</returns>
		public int getNumHandles()
		{
			return NumHandles;
		}

		/// <summary>Gets the active handle of the ROI.</summary>
		/// <returns>Index of the active handle (from the handle list)</returns>
		public int getActHandleIdx()
		{
			return activeHandleIdx;
		}

		
		public int getROIMode()
		{
			return m_ROIMode;
		}

		
		public void setROIMode(int mode)
		{
			m_ROIMode = mode;

			switch (m_ROIMode)
			{
				case ROIController.MODE_ROI_POS:
					flagLineStyle = lineStyle_posOperation;
					break;
				case ROIController.MODE_ROI_NEG:
					flagLineStyle = lineStyle_negOperation;
					break;
				default:
					flagLineStyle = lineStyle_posOperation;
					break;
			}
		}

        public void SetScale(double Scale)
        {
            RESIZE_SCALE = Scale;
        }
	}//end of class
}//end of namespace
