using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using System.Diagnostics;
using System.IO;

namespace AttachMachine
{
    /// <summary>
    /// 全局变量，用于自动过程中的数据传递
    /// </summary>
    public static partial class Global
    {
        public static int[] CheckNum = new int[4];//当前层检层数

        public static double B4BallFeedOffsetX = 0;  //视觉引导偏差矫正

    }
}
