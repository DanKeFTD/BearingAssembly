using System;
using HalconDotNet;


namespace ViewROI
{
	
	public class ROIRectangle1 : ROI
	{
		private double row1, col1;   // upper left
		private double row2, col2;   // lower right 
		private double midR, midC;   // midpoint 


		/// <summary>Constructor</summary>
		public ROIRectangle1()
		{

			NumHandles = 5; // 4 corner points + midpoint
			activeHandleIdx = 4;
		}

		
        //public override void createROI(double midX, double midY)
        //{
        //    midR = midY;
        //    midC = midX;

        //    row1 = midR - 50;
        //    col1 = midC - 50;
        //    row2 = midR + 50;
        //    col2 = midC + 50;
        //}

        public override void createRectangle1(double midX, double midY,double lenght1,double lenght2)
        {
            midR = midY;
            midC = midX;

            row1 = midR - lenght1/2.0;
            col1 = midC - lenght2/2.0;
            row2 = midR + lenght1/2.0;
            col2 = midC + lenght2/2.0;
		}
		/// <summary>Paints the ROI into the supplied window</summary>
		/// <param name="window">HALCON window</param>
		public override void draw(HalconDotNet.HWindow window)
		{
			window.DispRectangle1(row1, col1, row2, col2);

            double L = 5 * RESIZE_SCALE;
            window.DispRectangle2(row1, col1, 0, L, L);
            window.DispRectangle2(row1, col2, 0, L, L);
            window.DispRectangle2(row2, col2, 0, L, L);
            window.DispRectangle2(row2, col1, 0, L, L);
            window.DispRectangle2(midR, midC, 0, L, L);
		}

	
		public override double distToClosestHandle(double x, double y)
		{
            double max = 10000 * RESIZE_SCALE;
			double [] val = new double[NumHandles];

			midR = ((row2 - row1) / 2) + row1;
			midC = ((col2 - col1) / 2) + col1;

			val[0] = HMisc.DistancePp(y, x, row1, col1); // upper left 
			val[1] = HMisc.DistancePp(y, x, row1, col2); // upper right 
			val[2] = HMisc.DistancePp(y, x, row2, col2); // lower right 
			val[3] = HMisc.DistancePp(y, x, row2, col1); // lower left 
			val[4] = HMisc.DistancePp(y, x, midR, midC); // midpoint 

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

		
		public override void displayActive(HalconDotNet.HWindow window)
		{
            double L = 5 * RESIZE_SCALE;
			switch (activeHandleIdx)
			{
				case 0:
                    window.DispRectangle2(row1, col1, 0, L, L);
					break;
				case 1:
                    window.DispRectangle2(row1, col2, 0, L, L);
					break;
				case 2:
                    window.DispRectangle2(row2, col2, 0, L, L);
					break;
				case 3:
                    window.DispRectangle2(row2, col1, 0, L, L);
					break;
				case 4:
                    window.DispRectangle2(midR, midC, 0, L, L);
					break;
			}
		}

		/// <summary>Gets the HALCON region described by the ROI</summary>
		public override HRegion getRegion()
		{
			HRegion region = new HRegion();
			region.GenRectangle1(row1, col1, row2, col2);
			return region;
		}

		/// <summary>
		/// Gets the model information described by 
		/// the interactive ROI
		/// </summary> 
		public override HTuple getModelData()
		{
			return new HTuple(new double[] { row1, col1, row2, col2 });
		}

		public override void moveByHandle(double newX, double newY)
		{
			double len1, len2;
			double tmp;

			switch (activeHandleIdx)
			{
				case 0: // upper left 
					row1 = newY;
					col1 = newX;
					break;
				case 1: // upper right 
					row1 = newY;
					col2 = newX;
					break;
				case 2: // lower right 
					row2 = newY;
					col2 = newX;
					break;
				case 3: // lower left
					row2 = newY;
					col1 = newX;
					break;
				case 4: // midpoint 
					len1 = ((row2 - row1) / 2);
					len2 = ((col2 - col1) / 2);

					row1 = newY - len1;
					row2 = newY + len1;

					col1 = newX - len2;
					col2 = newX + len2;

					break;
			}

			if (row2 <= row1)
			{
				tmp = row1;
				row1 = row2;
				row2 = tmp;
			}

			if (col2 <= col1)
			{
				tmp = col1;
				col1 = col2;
				col2 = tmp;
			}

			midR = ((row2 - row1) / 2) + row1;
			midC = ((col2 - col1) / 2) + col1;

		}//end of method
	}//end of class
}//end of namespace
