using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;

namespace AttachMachine.VisionTool
{
   public  class C_LenCalb
    {
        string CamString;
        public C_LenCalb(string camstr)
        {
            CamString = camstr;
        }

        public HTuple hv_CameraParam;
        public HTuple hv_CameraParamOut;
        public HObject ho_Map;

        public bool GetMapPara()
        {
            try
            {
                HOperatorSet.GenRadialDistortionMap(out ho_Map, hv_CameraParam, hv_CameraParamOut, "bilinear");
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }
        
   
        }

        public bool ReadCamPara(string path)
        {
            try
            {
                string Path1 = path + "//" + CamString + "Para.dat";
                string Path2=  path + "//" + CamString + "ParaOut.dat";
 
                HOperatorSet.ReadCamPar(Path1, out hv_CameraParam);
                HOperatorSet.ReadCamPar(Path2, out hv_CameraParamOut);
                GetMapPara();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool WriteCamPara(string path)
        {
            try
            {
                string Path1 = path + "//" + CamString + "Para.dat";
                string Path2 = path + "//" + CamString + "ParaOut.dat";
                HOperatorSet.WriteCamPar(hv_CameraParam, Path1);
                HOperatorSet.WriteCamPar(hv_CameraParamOut, Path2);

                return true;
            }
            catch (Exception ex)
            {

                return false;
            }
        
        
        
        
        }
        public bool MapImag(HObject image,out HImage ho_ImageMapped)
        {
            try
            {
 
                ho_ImageMapped = new HImage();
                HObject imageout;
                HTuple type, width, height, pointer;

                HOperatorSet.MapImage(image, ho_Map, out imageout);
                HOperatorSet.GetImagePointer1(imageout, out pointer, out type, out width, out height);
                ho_ImageMapped.GenImage1(type, width, height, pointer);
                return true;
            }
            catch (Exception ex)
            {
                ho_ImageMapped = null;
                return false;
            }
        }
        
        public  bool get_distortion_campara(HObject ho_ImageReduced, out HObject ho_SelectedEdges,  out HObject ho_SelectedContours, HTuple hv_Width, HTuple hv_Height, out HTuple hv_CameraParam, out HTuple hv_CamParamOut)
        {

            try
            {
                HObject ho_Edges, ho_SplitEdges, ho_UnionContours;
                HOperatorSet.GenEmptyObj(out ho_SelectedEdges);
                HOperatorSet.GenEmptyObj(out ho_SelectedContours);
                HOperatorSet.GenEmptyObj(out ho_Edges);
                HOperatorSet.GenEmptyObj(out ho_SplitEdges);
                HOperatorSet.GenEmptyObj(out ho_UnionContours);
                hv_CameraParam = new HTuple();
                hv_CamParamOut = new HTuple();
                ho_Edges.Dispose();
                HOperatorSet.EdgesSubPix(ho_ImageReduced, out ho_Edges, "canny", 1, 20, 40);
                ho_SplitEdges.Dispose();
                HOperatorSet.SegmentContoursXld(ho_Edges, out ho_SplitEdges, "lines_circles", 5, 10, 8);
                ho_UnionContours.Dispose();
                HOperatorSet.UnionCollinearContoursXld(ho_SplitEdges, out ho_UnionContours, 10, 1, 2, 0.1, "attr_keep");
                ho_SelectedEdges.Dispose();
                HOperatorSet.SelectShapeXld(ho_UnionContours, out ho_SelectedEdges, "area", "and", 30, 1000000);
                //名字：径向畸变自标定
                //描述：此算子通过XLD轮廓数据来估算镜头的畸变参数和畸变中心。其获得的即便参数通过相机内参数CameraParam返回。
                //此算子不能矫正焦距和比例因子，因此不能用于3D测量中。
                //若相机模型为area(division)，则相机参数为7个，若area(多项式)，则相机参数12个。
                //InlierThreshold值在0.01到0.5之间。值越小，精度越高，但是运算耗时长；值越大，越能容忍偏差。默认值0.05。

                //*DistortionCenter：畸变中心的估算模式，决定使用何种方式估计失真中心。
                //*有 ‘variable’（默认，适用于图像边缘轮廓线很多或者失真应该很高。否则，在寻找畸变中心时可能会出现不适定性，从而导致不稳定性。）
                //*‘adaptive’（如果可以假定畸变中心位于图像中心附近，并且只有很少的等值线可用或其他等值线的位置不好(例如等值线方向相同)，则应使用这种方法）,
                //**‘fixed’（该方法适用于失真很弱或轮廓线少的情况下，在不好的位置。）
               // ho_SelectedContours.Dispose();

                HOperatorSet.RadialDistortionSelfCalibration(ho_SelectedEdges, out ho_SelectedContours,
                    hv_Width, hv_Height, 0.03, 42, "division", "adaptive", 0.05, out hv_CameraParam);

               // HOperatorSet.RadialDistortionSelfCalibration(ho_SelectedEdges, out ho_SelectedContours, 5472, 3648, 0.03, 42, "division", "adaptive", 0.05, out hv_CameraParam);
                //名字：校正畸变参数
                //描述：根据指定的径向畸变系数，求取理想无畸变的相机内参。
                HOperatorSet.ChangeRadialDistortionCamPar("fixed", hv_CameraParam, 0, out hv_CamParamOut);
                ho_Edges.Dispose();
                ho_SplitEdges.Dispose();
                ho_UnionContours.Dispose();


            }
            catch (Exception ex)
            {
                hv_CameraParam = null;
                hv_CamParamOut = null;
                ho_SelectedEdges = null;
                ho_SelectedContours = null;

                return false;
            }

            

            return true;
        }
    }
}
