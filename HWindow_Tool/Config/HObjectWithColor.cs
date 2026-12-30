using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ViewROI.Config
{
    /// <summary>
    /// 显示xld和region 带有颜色
    /// </summary>
    public class HObjectWithColor
    {
        private HObject hObject;
        private string color;
        /// <summary>
        /// 是否显示透明色
        /// </summary>
        public bool isPaintObj { get; set; }

        public int R { get; set; } = 255;
        public int G { get; set; } = 0;
        public int B { get; set; } = 0;

        public int Alaph { get; set; } = 75;
        public HObjectWithColor()
        {

        }

        public HObjectWithColor(HObject _hbj, string _color)
        {
            hObject = _hbj;
            color = _color;
        }

        public HObject HObject
        {
            get { return hObject; }
            set { hObject = value; }
        }

        public string Color
        {
            get { return color; }
            set { color = value; }
        }
    }
}
