using System;
using HalconDotNet;

namespace ViewROI
{
	
	public class ROICircle : ROI
	{

		private double radius;
		private double row1, col1;  // first handle
		private double midR, midC;  // second handle


		public ROICircle()
		{
			NumHandles = 2; // one at corner of circle + midpoint
			activeHandleIdx = 1;
		}


		//虚方法 可以不实现
		/// <summary>Creates a new ROI instance at the mouse position</summary>
		//public override void createROI(double midX, double midY)
		//{
		//	midR = midY;
		//	midC = midX;

       //  radius = 100 * RESIZE_SCALE;

		//	row1 = midR;
		//	col1 = midC + radius;
		//}

		public override void createCircle(double midX, double midY, double r)
		{
			midR = midY;
			midC = midX;

			radius = r;

			row1 = midR;
			col1 = midC + radius;
		}

		/// <summary>Paints the ROI into the supplied window</summary>
		/// <param name="window">HALCON window</param>
		public override void draw(HalconDotNet.HWindow window)
		{
			window.DispCircle(midR, midC, radius);
            window.DispRectangle2(row1, col1, 0, 5 * RESIZE_SCALE, 5 * RESIZE_SCALE);
            window.DispRectangle2(midR, midC, 0, 5 * RESIZE_SCALE, 5 * RESIZE_SCALE);
		}

		/// <summary> 
		/// Returns the distance of the ROI handle being
		/// closest to the image point(x,y)
		/// </summary>
		public override double distToClosestHandle(double x, double y)
		{
            double max = 10000 * RESIZE_SCALE;
			double [] val = new double[NumHandles];

			val[0] = HMisc.DistancePp(y, x, row1, col1); // border handle 
			val[1] = HMisc.DistancePp(y, x, midR, midC); // midpoint 

			for (int i=0; i < NumHandles; i++)
			{
				if (val[i] < max)
				{
					max = val[i];
					activeHandleIdx = i;
				}
			}// end of for 
			return val[activeHandleIdx];
		}

		/// <summary> 
		/// Paints the active handle of the ROI object into the supplied window 
		/// </summary>
		public override void displayActive(HalconDotNet.HWindow window)
		{

			switch (activeHandleIdx)
			{
				case 0:
                    window.DispRectangle2(row1, col1, 0, 5 * RESIZE_SCALE, 5 * RESIZE_SCALE);
					break;
				case 1:
                    window.DispRectangle2(midR, midC, 0, 5 * RESIZE_SCALE, 5 * RESIZE_SCALE);
					break;
			}
		}

		/// <summary>Gets the HALCON region described by the ROI</summary>
		public override HRegion getRegion()
		{
			HRegion region = new HRegion();
			region.GenCircle(midR, midC, radius);
			return region;
		}

		public override double getDistanceFromStartPoint(double row, double col)
		{
			double sRow = midR; // assumption: we have an angle starting at 0.0
			double sCol = midC + 1 * radius;

			double angle = HMisc.AngleLl(midR, midC, sRow, sCol, midR, midC, row, col);

			if (angle < 0)
				angle += 2 * Math.PI;

			return (radius * angle);
		}

		/// <summary>
		/// Gets the model information described by 
		/// the  ROI
		/// </summary> 
		public override HTuple getModelData()
		{
			return new HTuple(new double[] { midR, midC, radius });
		}

		
		public override void moveByHandle(double newX, double newY)
		{
			HTuple distance;
			double shiftX,shiftY;

			switch (activeHandleIdx)
			{
				case 0: // handle at circle border

					row1 = newY;
					col1 = newX;
					HOperatorSet.DistancePp(new HTuple(row1), new HTuple(col1),
											new HTuple(midR), new HTuple(midC),
											out distance);

					radius = distance[0].D;
					break;
				case 1: // midpoint 

					shiftY = midR - newY;
					shiftX = midC - newX;

					midR = newY;
					midC = newX;

					row1 -= shiftY;
					col1 -= shiftX;
					break;
			}
		}
	}//end of class
}//end of namespace
