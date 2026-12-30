using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ViewROI.Config
{
    public class HLineObject : HObjectWithColor
    {
        public int Row1 { get; set; }
        public int Col1 { get; set; }
        public int Row2 { get; set; }
        public int Col2 { get; set; }
        public HLineObject()
        {
            this.HObject = new HObject();
        }
    }
}
