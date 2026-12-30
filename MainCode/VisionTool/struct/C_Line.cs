using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;

namespace VisionTool
{
    public struct C_Line
    {
        public double dStartX;    //对应column (测量线段)
        public double dStartY;    //对应row
        public double dEndX;
        public double dEndY;

        public C_Line(double X1, double Y1, double X2, double Y2)
        {
            dStartX = X1;
            dStartY = Y1;
            dEndX = X2;
            dEndY = Y2;
        }

        public void Clear()
        {
            dStartX = 0;
            dStartY = 0;
            dEndX = 0;
            dEndY = 0;
        }

        public bool AlgoAngle(ref double AngleDeg)
        {
            if (dStartX != 0 && dStartY != 0 && dEndX != 0 && dEndY != 0)
            {
                HTuple AngleRad = 0;

                HOperatorSet.AngleLx(dStartY, dStartX, dEndY, dEndX, out AngleRad);
                AngleDeg = AngleRad[0].D * 180 / Math.PI;
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool AlgoAngleRad(ref double AngleRad)
        {
            if (dStartX != 0 && dStartY != 0 && dEndX != 0 && dEndY != 0)
            {
                HTuple ht_AngleRad = 0;
                HOperatorSet.AngleLx(dStartY, dStartX, dEndY, dEndX, out ht_AngleRad);
                AngleRad = ht_AngleRad[0].D;
                return true;
            }
            else
            {
                return false;
            }
        }

    }
}
