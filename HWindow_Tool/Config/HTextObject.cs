using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ViewROI.Config
{
   public class HTextObject : HObjectWithColor
    {
        public string DspText { get; set; }
        public int Row { get; set; }
        public int Col { get; set; }
        public int FontSize { get; set; } = 10;
        public HTextObject()
        {
            this.HObject = new HObject();
        }
    }
}
