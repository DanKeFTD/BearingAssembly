using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tool
{
    /// <summary>
    /// 图像坐标点
    /// </summary>
    public struct ImagePoint
    {
        public double X;
        public double Y;

        public ImagePoint(double x, double y)
        {
            X = x;
            Y = y;
        }
    }
    /// <summary>
    /// 旋转中心求解器（基于多帧特征点拟合圆）
    /// </summary>
    public class RotationCenterCalibrator
    {

        List<double> weights = new List<double>();
        /// <summary>
        /// 基于单个特征点的多帧轨迹求解旋转中心（圆拟合）
        /// 原理：特征点绕旋转轴旋转时，轨迹为圆，圆心即为旋转中心
        /// </summary>
        /// <param name="points">同一特征点在不同旋转角度下的图像坐标（至少3个点）</param>
        /// <returns>旋转中心坐标</returns>
        public ImagePoint SolveSingleFeature(List<ImagePoint> points)
        {
            try
            {
                // 输入校验：至少需要3个点才能确定一个圆
                if (points == null || points.Count < 3)
                    throw new ArgumentException("错误：至少需要3个特征点坐标（3点确定一个圆）");

                int n = points.Count; // 点的数量

                // 定义求和变量（用于构建方程组）
                double sumX = 0;       // 所有点X坐标之和：Σx
                double sumY = 0;       // 所有点Y坐标之和：Σy
                double sumXY = 0;      // 所有点X*Y之和：Σxy
                double sumX2 = 0;      // 所有点X²之和：Σx²
                double sumY2 = 0;      // 所有点Y²之和：Σy²
                double sumX3y = 0;     // 所有点x*(x²+y²)之和：Σx(x²+y²)
                double sumY3x = 0;     // 所有点y*(x²+y²)之和：Σy(x²+y²)
                double sumS = 0;       // 所有点(x²+y²)之和：Σ(x²+y²)，记为Σs

                // 遍历所有点，计算上述求和项
                foreach (var p in points)
                {
                    double x = p.X;
                    double y = p.Y;
                    double x2 = x * x;       // 当前点的X²
                    double y2 = y * y;       // 当前点的Y²
                    double s = x2 + y2;      // 当前点的x² + y²（记为s）

                    sumX += x;
                    sumY += y;
                    sumXY += x * y;
                    sumX2 += x2;
                    sumY2 += y2;
                    sumX3y += x * s;   // 累加x*(x²+y²)
                    sumY3x += y * s;   // 累加y*(x²+y²)
                    sumS += s;         // 累加x²+y²
                }

                // 构建圆拟合的最小二乘方程组：A*a + B*b = C；D*a + E*b = F
                // 其中(a,b)为旋转中心（待求），推导基于"残差平方和最小"原则
                double A = sumX2 - (sumX * sumX) / n;  // Σx² - (Σx)²/n（中心化处理，消除均值影响）
                double B = sumXY - (sumX * sumY) / n;  // Σxy - (Σx)(Σy)/n（同上）
                double C = 0.5 * (sumX3y - (sumX * sumS) / n);  // 0.5*[Σx s - (Σx)(Σs)/n]
                double D = B;  // 方程组对称性：D = B
                double E = sumY2 - (sumY * sumY) / n;  // Σy² - (Σy)²/n（同A的处理）
                double F = 0.5 * (sumY3x - (sumY * sumS) / n);  // 0.5*[Σy s - (Σy)(Σs)/n]

                // 计算方程组行列式（用于求解a和b）
                double det = A * E - B * D;

                // 处理行列式接近0的情况（点集近似共线，无法拟合圆）
                if (Math.Abs(det) < 1e-10)
                {
                    // 尝试添加微小扰动避免行列式为0（鲁棒性处理）
                    det = A * (E + 1e-8) - (B + 1e-8) * D;
                    if (Math.Abs(det) < 1e-10)
                        throw new InvalidOperationException("错误：特征点轨迹近似共线，无法确定旋转中心");
                }

                // 求解方程组得到旋转中心(a,b)
                double centerX = (C * E - B * F) / det;  // 旋转中心X坐标
                double centerY = (A * F - C * D) / det;  // 旋转中心Y坐标

                // 计算该特征点的拟合误差（方差越小，拟合效果越好）
                ImagePoint center = new ImagePoint(centerX, centerY);
                double error = CalculateCircleFitError(center, points);


                return new ImagePoint(centerX, centerY);

            }
            catch (Exception ex)
            {
                return new ImagePoint(0, 0);
            }
          
        }

        /// <summary>
        /// 多个特征点的多帧坐标求解旋转中心（更高精度）
        /// </summary>
        /// <param name="featurePoints">键：特征点ID，值：该特征点在不同角度下的坐标</param>
        /// <returns>旋转中心（所有特征点求解结果的加权平均）</returns>
        public ImagePoint SolveMultiFeatures(Dictionary<int, List<ImagePoint>> featurePoints)
        {
            if (featurePoints == null || featurePoints.Count == 0)
                throw new ArgumentException("至少需要1个特征点");

            List<ImagePoint> centers = new List<ImagePoint>();
            List<double> weights = new List<double>();

            foreach (var kvp in featurePoints)
            {
                var points = kvp.Value;
                if (points.Count < 3) continue; // 过滤掉帧数不足的特征点

                try
                {
                    // 单个特征点求解旋转中心
                    var center = SolveSingleFeature(points);
                    // 计算该特征点的拟合误差（误差越小，权重越高）
                    double error = CalculateCircleFitError(center, points);
                    centers.Add(center);
                    weights.Add(1 / error); // 误差倒数作为权重
                }
                catch { /* 忽略异常的特征点 */ }
            }

            if (centers.Count == 0)
                throw new InvalidOperationException("所有特征点均无法求解有效旋转中心");

            // 加权平均计算最终旋转中心
            double totalWeight = weights.Sum();
            double avgX = centers.Zip(weights, (c, w) => c.X * w).Sum() / totalWeight;
            double avgY = centers.Zip(weights, (c, w) => c.Y * w).Sum() / totalWeight;

            return new ImagePoint(avgX, avgY);
        }

        /// <summary>
        /// 计算圆拟合误差（评估旋转中心精度）
        /// </summary>
        public double CalculateCircleFitError(ImagePoint center, List<ImagePoint> points)
        {
            try
            {
                // 计算所有点到中心的距离方差（方差越小，拟合越好）
                double[] distances = points.Select(p => Math.Sqrt(Math.Pow(p.X - center.X, 2) + Math.Pow(p.Y - center.Y, 2))).ToArray();
                double meanDist = distances.Average();
                return distances.Sum(d => Math.Pow(d - meanDist, 2)) / distances.Length;
            }
            catch (Exception ex)
            {
                return -99;
            }

        }
    }


    // 示例用法
    class Program
    {
        static void Main(string[] args)
        {
            // 示例1：单个特征点的多帧坐标（模拟绕(50,50)旋转的轨迹）
            var singleFeature = new List<ImagePoint>
            {
                new ImagePoint(50 + 30, 50),       // 0°
                new ImagePoint(50, 50 + 30),       // 90°
                new ImagePoint(50 - 30, 50),       // 180°
                new ImagePoint(50, 50 - 30),       // 270°
                new ImagePoint(50 + 30 * Math.Cos(Math.PI/4), 50 + 30 * Math.Sin(Math.PI/4))  // 45°
            };

            // 示例2：多个特征点（每个特征点有5帧坐标）
            var multiFeatures = new Dictionary<int, List<ImagePoint>>
            {
                { 1, singleFeature }, // 特征点1
                { 2, new List<ImagePoint>  // 特征点2（绕同一中心旋转）
                    {
                        new ImagePoint(50 + 20, 50),
                        new ImagePoint(50, 50 + 20),
                        new ImagePoint(50 - 20, 50),
                        new ImagePoint(50, 50 - 20),
                        new ImagePoint(50 + 20 * Math.Cos(Math.PI/6), 50 + 20 * Math.Sin(Math.PI/6))
                    }
                }
            };

            var calibrator = new RotationCenterCalibrator();

            // 单个特征点求解
            var center1 = calibrator.SolveSingleFeature(singleFeature);
            Console.WriteLine($"单个特征点求解旋转中心：({center1.X:F2}, {center1.Y:F2})");

            // 多个特征点求解（精度更高）
            var center2 = calibrator.SolveMultiFeatures(multiFeatures);
            Console.WriteLine($"多个特征点求解旋转中心：({center2.X:F2}, {center2.Y:F2})");
        }
    }
}















