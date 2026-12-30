using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionTool
{
    class C_Rectangle
    {
        public double Row;
        public double Col;
        public double Len1;
        public double Len2;

        public C_Rectangle(double row, double col, double len1, double len2)
        {
            Row = row;
            Col = col;
            Len1 = len1;
            Len2 = len2;
        }

        public void Clear()
        {
            Row = 0;
            Col = 0;
            Len1 = 0;
            Len2 = 0;
        }
    }
}
