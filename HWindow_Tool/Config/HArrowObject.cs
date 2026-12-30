using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;

namespace ViewROI.Config
{
    public class HArrowObject : HObjectWithColor
    {
        public int Row1 { get; set; }
        public int Col1 { get; set; }
        public int Row2 { get; set; }
        public int Col2 { get; set; }

        public int Size { get; set; }

        public HArrowObject()
        {
            this.HObject = new HObject();
        }
    }
}
