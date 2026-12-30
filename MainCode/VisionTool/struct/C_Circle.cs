using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;

namespace VisionTool
{
    //2类矩形 数据


    public struct C_Circle
    {
        public double Row;
        public double Col;
        public double Radius;

        public C_Circle(double row, double col, double radius)
        {
            Row = row;
            Col = col;
            Radius = radius;
        }

        public void Clear()
        {
            Row = 0;
            Col = 0;
            Radius = 0;
        }
    }



}
