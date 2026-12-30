using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace ViewWindow.Model
{
    [Serializable]
    public class ROIText: ROI
    {
		[XmlElement(ElementName = "Row")]
		public double Row1
		{
			get { return this.midR; }
			set { this.midR = value; }
		}

		[XmlElement(ElementName = "Column")]
		public double Column1
		{
			get { return this.midC; }
			set { this.midC = value; }
		}
		private string color = "yellow";

		private double row1, col1;   // upper left
		private double row2, col2;   // lower right 
		private double midR, midC;   // midpoint 
		/// <summary>
		/// 需要显示的文字
		/// </summary>
		public string DspText { get; set; } = "world";

		/// <summary>Constructor</summary>
		public ROIText()
		{
			NumHandles = 5; // midpoint
			activeHandleIdx = 4;
		}

		public ROIText(double row1, double col1, double row2, double col2)
		{
			createRectangle1(row1, col1, row2, col2);
			this.row1 = row1;
			this.col1 = col1;
			this.row2 = row2;
			this.col2 = col2;
		}

		public override void createRectangle1(string txt,double row1, double col1, double row2, double col2)
		{
			base.createRectangle1(row1, col1, row2, col2);
			this.row1 = row1;
			this.col1 = col1;
			this.row2 = row2;
			this.col2 = col2;
			midR = (row1 + row2) / 2.0;
			midC = (col1 + col2) / 2.0;
			this.DspText = txt;
		}
		/// <summary>Creates a new ROI instance at the mouse position</summary>
		/// <param name="midX">
		/// x (=column) coordinate for interactive ROI
		/// </param>
		/// <param name="midY">
		/// y (=row) coordinate for interactive ROI
		/// </param>
		public override void createROI(double midX, double midY)
		{
			midR = midY;
			midC = midX;
		}

		/// <summary>Paints the ROI into the supplied window</summary>
		/// <param name="window">HALCON window</param>
		public override void draw(HalconDotNet.HWindow window)
		{
			window.DispRectangle1(row1, col1, row2, col2);
			//window.DispRectangle2(row1, col1, 0, 1, 1);
			//window.DispRectangle2(row1, col2, 0, 1, 1);
			//window.DispRectangle2(row2, col2, 0, 1, 1);
			//window.DispRectangle2(row2, col1, 0, 1, 1);
			//window.DispRectangle2(midR, midC, 0, 1, 1);
			window.SetTposition((int)row1, (int)col1);
			window.WriteString(this.DspText);
		}

		/// <summary> 
		/// Returns the distance of the ROI handle being
		/// closest to the image point(x,y)
		/// </summary>
		/// <param name="x">x (=column) coordinate</param>
		/// <param name="y">y (=row) coordinate</param>
		/// <returns> 
		/// Distance of the closest ROI handle.
		/// </returns>
		public override double distToClosestHandle(double x, double y)
		{
			//return base.distToClosestHandle(x, y);
            double max = 10000;
            double[] val = new double[NumHandles];

            midR = ((row2 - row1) / 2) + row1;
            midC = ((col2 - col1) / 2) + col1;

            val[0] = HMisc.DistancePp(y, x, row1, col1); // upper left 
            val[1] = HMisc.DistancePp(y, x, row1, col2); // upper right 
            val[2] = HMisc.DistancePp(y, x, row2, col2); // lower right 
            val[3] = HMisc.DistancePp(y, x, row2, col1); // lower left 
            val[4] = HMisc.DistancePp(y, x, midR, midC); // midpoint 

            for (int i = 0; i < NumHandles; i++)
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
		/// <param name="window">HALCON window</param>
		public override void displayActive(HalconDotNet.HWindow window)
		{
			switch (activeHandleIdx)
            {
                case 4:
                    window.DispRectangle2(midR, midC, 0, 5, 5);
                    break;
            }
        }

		/// <summary>Gets the HALCON region described by the ROI</summary>
		

		/// <summary>
		/// Gets the model information described by 
		/// the interactive ROI
		/// </summary> 
		public override HTuple getROIData()
		{
			return new HTuple(new double[] { row1,col1 });
		}


		/// <summary> 
		/// Recalculates the shape of the ROI instance. Translation is 
		/// performed at the active handle of the ROI object 
		/// for the image coordinate (x,y)
		/// </summary>
		/// <param name="newX">x mouse coordinate</param>
		/// <param name="newY">y mouse coordinate</param>
		public override void moveByHandle(double newX, double newY)
		{
			switch (activeHandleIdx)
			{

				case 4:
					double tmp;
					var len1 = ((row2 - row1) / 2);
					var len2 = ((col2 - col1) / 2);

					row1 = newY - len1;
					row2 = newY + len1;

					col1 = newX - len2;
					col2 = newX + len2;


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
					break;
			}
			midR = ((row2 - row1) / 2) + row1;
			midC = ((col2 - col1) / 2) + col1;
		}//end of method

		//===== 2026-12-17 修改：新增整体平移，供方向键按像素微调ROI（新增方法，旧代码未改动） =====
		/// <summary>平移整个文本框（矩形框和中心一起移动）</summary>
		public override void translate(double dRow, double dCol)
		{
			row1 += dRow;
			col1 += dCol;
			row2 += dRow;
			col2 += dCol;
			midR += dRow;
			midC += dCol;
		}
	}
}
