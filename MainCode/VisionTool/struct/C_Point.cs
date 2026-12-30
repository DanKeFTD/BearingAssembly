using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionTool
{
    public struct C_Point
    {
        public double Row;
        public double Col;

        public C_Point(double row, double col)
        {
            Row = row;
            Col = col;
        }

        public void Clear()
        {
            Row = 0;
            Col = 0;
        }
    }
}
