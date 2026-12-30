using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;

namespace ViewROI.Config
{
    public class HCrossObject: HObjectWithColor
    {
        public int Row { get; set; }
        public int Col { get; set; }
        public int Size { get; set; }
        public int Angle { get; set; }

        public HCrossObject()
        {
            this.HObject = new HObject();
        }
    }
}
