using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tool
{
    public class ImageRotate
    {
        /// <summary>
        /// 计算点绕旋转中心顺时针旋转指定角度后的坐标
        /// </summary>
        /// <param name="originalPoint">原始点坐标（0°时的坐标）</param>
        /// <param name="rotationCenter">旋转中心坐标</param>
        /// <param name="angleDegrees">旋转角度（度，顺时针为正）和机械旋转保持一致 </param>
        /// <returns>旋转后的坐标</returns>
        public static CImagePoint  RotatePoint( CImagePoint originalPoint,CImagePoint rotationCenter,double angleDegrees)
        {
            CImagePoint ResPoint = new CImagePoint();
            // 1. 将角度转换为弧度
            double angleRadians = angleDegrees * Math.PI / 180.0;

            // 2. 计算原始点相对旋转中心的偏移量（平移至旋转中心坐标系）
            double dx = originalPoint.X - rotationCenter.X;
            double dy = originalPoint.Y - rotationCenter.Y;

            // 3. 计算旋转后的偏移量（顺时针旋转矩阵，适配Y轴向下）
            double cosTheta = Math.Cos(angleRadians);
            double sinTheta = Math.Sin(angleRadians);
            double rotatedDx = dx * cosTheta + dy * sinTheta;  // 顺时针旋转：正弦项为正
            double rotatedDy = -dx * sinTheta + dy * cosTheta; // 顺时针旋转：X偏移的正弦项为负

            // 4. 平移回原坐标系
            double rotatedX = rotatedDx + rotationCenter.X;
            double rotatedY = rotatedDy + rotationCenter.Y;

            ResPoint.X = rotatedX;
            ResPoint.Y = rotatedY;

            return ResPoint;
        }
    }

    public class CImagePoint
    {
       public  double X;
       public  double Y;
    }


}
