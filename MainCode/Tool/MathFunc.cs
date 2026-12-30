using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AttachMachine
{
    public class MathFunc
    {
        /// <summary>
        ///在机械坐标系中绕着中心旋转,如果在图像坐标系中，MacX与Row对应，MacY与Col对应
        /// </summary>
        /// <param name="RotRad">旋转角度（单位：弧度）</param>
        /// <param name="CenX"></param>
        /// <param name="CenY"></param>
        /// <param name="OldX"></param>
        /// <param name="OldY"></param>
        /// <param name="NewX"></param>
        /// <param name="Y"></param>
        public static bool AlgoPosAfterRotate(double RotRad, double CenX, double CenY, double OldX, double OldY,ref double NewX, ref double NewY)
        {
            try
            {
                double DistanceX = (OldX - CenX) * Math.Cos(RotRad) - (OldY - CenY) * Math.Sin(RotRad);
                double DistanceY = (OldX - CenX) * Math.Sin(RotRad) + (OldY - CenY) * Math.Cos(RotRad);
                NewX = DistanceX + CenX;
                NewY = DistanceY + CenY;
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// 计算当前位置到基准位置的距离
        /// </summary>
        /// <param name="ReferenceX">基准位置X</param>
        /// <param name="ReferenceY">基准位置Y</param>
        /// <param name="NowX">当前位置X</param>
        /// <param name="NowY">当前位置X</param>
        /// <param name="Scale">比例</param>
        /// <param name="DisX">距离X</param>
        /// <param name="DisY">距离Y</param>
        public static bool AlgoDistance(double ReferenceX, double ReferenceY, double NowX, double NowY,ref double DisX, ref double DisY)
        {
            try
            {
                DisX = NowX - ReferenceX ;
                DisY = NowY - ReferenceY ;
                return true;
            }
            catch
            {
                return false;
            }
        }

        //图像距离转化为机械距离
        public static bool ImgDisToMacDis(double ImgDx, double ImgDy, double Scale, double XDir, double YDir, ref double MacDx, ref double MacDy)
        {
            try
            {
                MacDx = ImgDx * Scale * XDir;
                MacDy = ImgDy * Scale * YDir;
                return true;
            }
            catch
            {
                return false;
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="TipCaliPosX">仰拍相机示教数据</param>
        /// <param name="TipCaliPosY"></param>
        /// <param name="AttStdPosX">贴料示教数据</param>
        /// <param name="AttStdPosY"></param>
        /// <param name="ProStdPosX">产品识别数据</param>
        /// <param name="ProStdPosY"></param>
        /// <param name="PtMatPosX">仰拍相机示教数据</param>
        /// <param name="PtMatPosY"></param>
        /// <param name="DownOnePosX">产品识别数据</param>
        /// <param name="DownOnePosY"></param>
        /// <param name="AttX"></param>
        /// <param name="AttY"></param>
        /// <returns></returns>
        public static bool AlgoAttPos(double TipCaliPosX, double TipCaliPosY, double AttStdPosX, double AttStdPosY, double ProStdPosX, double ProStdPosY,
                                            double PtMatPosX, double PtMatPosY, double DownOnePosX, double DownOnePosY, ref double AttX, ref double AttY)
        {
            try
            {
                AttX = AttStdPosX + (DownOnePosX - ProStdPosX) - (PtMatPosX - TipCaliPosX);
                AttY = AttStdPosY + (DownOnePosY - ProStdPosY) - (PtMatPosY - TipCaliPosY);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dUpMacX">仰拍相机识别出来的偏差X</param>
        /// <param name="dUpMacY">仰拍相机识别出来的偏差Y</param>
        /// <param name="AttStdPosX">标定时的放料位置X</param>
        /// <param name="AttStdPosY">标定时的放料位置Y</param>
        /// <param name="dDownMacX">俯拍相机识别出来的偏差X</param>
        /// <param name="dDownMacY">俯拍相机识别出来的偏差Y</param>
        /// <param name="AttX">计算出来的取/放料位置X</param>
        /// <param name="AttY">计算出来的取/放料位置Y</param>
        /// <returns></returns>
        public static bool AlgoAttPosEx(double dUpMacX, double dUpMacY, double AttStdPosX, double AttStdPosY, double dDownMacX, double dDownMacY,
                                        ref double AttX, ref double AttY)
        {
            try
            {
                AttX = AttStdPosX + dDownMacX - dUpMacX;     
                AttY = AttStdPosY + dDownMacY - dUpMacY;
                return true;
            }
            catch
            {
                return false;
            }
        }


        public static bool AlgoPickPos(double TipCaliPosX, double TipCaliPosY, double AttStdPosX, double AttStdPosY, double ProStdPosX, double ProStdPosY,
                                    double PtMatPosX, double PtMatPosY, double DownOnePosX, double DownOnePosY, ref double PickX, ref double PickY)
        {
            try
            {
                PickX = AttStdPosX + (DownOnePosX - ProStdPosX) - (PtMatPosX - TipCaliPosX);
                PickY = AttStdPosY + (DownOnePosY - ProStdPosY) - (PtMatPosY - TipCaliPosY);
                return true;
            }
            catch
            {
                return false;
            }
        }



    }
}
