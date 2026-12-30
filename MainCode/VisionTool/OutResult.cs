using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VisionTool
{
    public class ResutAlgo
    {
        public const int CutNum = 10;
        private readonly object _sync = new object();
        private bool _algoOK;
        public bool AlgoOK  //算法一次性同时更新多个结果（标志 + Row/Col 坐标），要保证读取拿到一组一致的快照
        {
            get
            {
                lock (_sync) return _algoOK;
            }
            set
            {
                lock (_sync) _algoOK = value;
            }
        }

        private bool _algoDone;
        public bool AlgoDone
        {
            get
            {
                lock (_sync) return _algoDone;
            }
            set
            {
                lock (_sync) _algoDone = value;
            }
        }

        //算法定位数据
        public double[] Row = new double[CutNum];
        public double[] Col = new double[CutNum];
        public double[] Rad = new double[CutNum];
        public double[] Score = new double[CutNum];
        public string[] ResultString = new string[CutNum]; //

        //偏差管控数据
        public double[] ResultDX { get; set; } = new double[CutNum];
        public double[] ResultDY { get; set; } = new double[CutNum];
        public double[] ResultDR { get; set; } = new double[CutNum];


        //mark角度定位数据
        public double[] RowMark = new double[CutNum];
        public double[] ColMark = new double[CutNum];

        //角度数据
        public double[] ResultDeg = new double[CutNum];

        //public string ReadResult = "";
    }

}
