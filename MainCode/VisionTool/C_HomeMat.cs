using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;

namespace AttachMachine.VisionTool
{
    //放射变换矩阵;
    class C_HomeMat
    {
        /// <summary>
        /// 获取图像经过仿射变换后得到的新的坐标
        /// </summary>
        /// <param name="ImageX"></param>
        /// <param name="ImageY"></param>
        /// <param name="HomaMat"></param>
        /// <param name="Length"></param>
        /// <param name="TransX"></param>
        /// <param name="TransY"></param>
        public static void CoodTransForm(double ImageX, double ImageY, double[] HomaMat, int Length, out double TransX, out double TransY)
        {

            HTuple hv_Mat = new HTuple();
            HTuple Qx = 0;
            HTuple Qy = 0;
            for (int i = 0; i < Length; i++)
            {
                hv_Mat = hv_Mat.TupleConcat(HomaMat[i]);
            }
            HOperatorSet.AffineTransPoint2d(hv_Mat, ImageX, ImageY, out Qx, out Qy);
            TransX = Qx;
            TransY = Qy;

        }
        /// <summary>
        /// 获取仿射变换矩阵
        /// </summary>
        /// <param name="Imagex"></param>
        /// <param name="Imagey"></param>
        /// <param name="WorldX"></param>
        /// <param name="WorldY"></param>
        /// <param name="length"></param>
        /// <param name="HomeMat"></param>
        public static void GetHomeMat(double[] Imagex, double[] Imagey, double[] WorldX, double[] WorldY, int length, out double[] HomeMat)
        {
            HTuple hv_Mat = new HTuple();
            HOperatorSet.VectorToHomMat2d(Imagex, Imagey, WorldX, WorldY, out hv_Mat);
            HomeMat = hv_Mat;
        }


    }
}
