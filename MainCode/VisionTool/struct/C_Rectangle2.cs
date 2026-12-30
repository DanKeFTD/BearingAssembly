using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionTool
{
    public struct C_Rectangle2
    {
        public double Row;
        public double Col;
        public double Phi;
        public double Len1;
        public double Len2;

        public C_Rectangle2(double row, double col, double phi, double len1, double len2)
        {
            Row = row;
            Col = col;
            Phi = phi;
            Len1 = len1;
            Len2 = len2;
        }

        public void Clear()
        {
            Row = 0;
            Col = 0;
            Phi = 0;
            Len1 = 0;
            Len2 = 0;
        }

        public bool AlgoAngle(ref double AngleDeg)
        {
            return true;
        }
    }
}
