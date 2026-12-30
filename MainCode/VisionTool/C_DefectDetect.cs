using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using Tool;

namespace VisionTool
{
    [Serializable]
    public class C_DefectDetect
    {
        public string m_Section = "";

        //搜索区域
        public HRegion m_SearchROI = new HRegion();
        public HTuple m_SearchRec2 = new HTuple();  //查找模板时的搜索区域，需要保存

        public double m_GrayMin = 200.0;  //最小灰度

        public double m_AreaMin = 20.0;
        public double m_AreaMax = 50.0;

        public double m_CircularityMin = 0.7;

        //平滑
        public int m_MaskWidth = 10;
        public int m_MaskHeight = 10;

        //腐蚀 圆半径
        public double m_EroRadius = 4;

        //动态阈值分割
        public double m_Offset = 5.0;

        //
        public double m_AllowDefectArea = 200; //允许面积

        //输出结果
        public HRegion m_OutSearchReg = new HRegion();
        public HRegion m_DetectReg = new HRegion();
        public HRegion m_ResultReg = new HRegion();
        public double  m_DefectArea = 200; //允许面积

        public C_DefectDetect()
        {

        }

        public C_DefectDetect(string Name)
        {
            m_Section = Name;
        }

        public bool ReadPara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\DefectDetectPara.ini";

            try
            {
                m_GrayMin = IniOperate.Read_double(m_Section, "m_GrayMin", strParaPath);
                m_AreaMin = IniOperate.Read_double(m_Section, "m_AreaMin", strParaPath);
                m_AreaMax = IniOperate.Read_double(m_Section, "m_AreaMax", strParaPath);
                m_CircularityMin = IniOperate.Read_double(m_Section, "m_CircularityMin", strParaPath);
                m_MaskWidth = IniOperate.Read_int(m_Section, "m_MaskWidth", strParaPath);
                m_MaskHeight = IniOperate.Read_int(m_Section, "m_MaskHeight", strParaPath);
                m_EroRadius = IniOperate.Read_double(m_Section, "m_EroRadius", strParaPath);
                m_Offset = IniOperate.Read_double(m_Section, "m_Offset", strParaPath);
                m_AllowDefectArea = IniOperate.Read_double(m_Section, "m_AllowDefectArea", strParaPath);

                m_SearchRec2[0] = new HTuple(IniOperate.Read_double(m_Section, "m_SearchRec2_0", strParaPath));
                m_SearchRec2[1] = new HTuple(IniOperate.Read_double(m_Section, "m_SearchRec2_1", strParaPath));
                m_SearchRec2[2] = new HTuple(IniOperate.Read_double(m_Section, "m_SearchRec2_2", strParaPath));
                m_SearchRec2[3] = new HTuple(IniOperate.Read_double(m_Section, "m_SearchRec2_3", strParaPath));

                return true;   //不使用
            }
            catch
            {
                return false;
            }
        }

        public bool WritePara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\DefectDetectPara.ini";
            try
            {
                if (m_Section != "")
                {
                    IniOperate.Write(m_Section, "m_GrayMin", m_GrayMin.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "m_AreaMin", m_AreaMin.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "m_AreaMax", m_AreaMax.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "m_CircularityMin", m_CircularityMin.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "m_MaskWidth", m_MaskWidth.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "m_MaskHeight", m_MaskHeight.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "m_EroRadius", m_EroRadius.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "m_Offset", m_Offset.ToString(), strParaPath);
                    IniOperate.Write(m_Section, "m_AllowDefectArea", m_AllowDefectArea.ToString(), strParaPath);


                    IniOperate.Write(m_Section, "m_SearchRec2_0", m_SearchRec2[0].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(m_Section, "m_SearchRec2_1", m_SearchRec2[1].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(m_Section, "m_SearchRec2_2", m_SearchRec2[2].D.ToString("0.000"), strParaPath);
                    IniOperate.Write(m_Section, "m_SearchRec2_3", m_SearchRec2[3].D.ToString("0.000"), strParaPath);
                }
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
        /// <param name="Img_input">图像</param>
        /// <param name="DetectReg">检测区域</param>
        /// <param name="ResultReg">检测结果</param>
        /// <param name=""></param>
        public bool DetectFun(HImage m_ScrImg,HHomMat2D hom_mat,ref double ROI_Row,ref double ROI_Col,ref HRegion outROI, ref HRegion DetectReg, ref HRegion ResultReg,ref int Area,ref double TimeMs)
        {
            try
            {
                HTuple ht = 0;
                HTuple ht2 = 0;
                double startTime = HSystem.CountSeconds();

                HTuple height, width;
                m_ScrImg.GetImageSize(out width, out height);

                HImage hImg_Reduce = new HImage();
                if (hom_mat[0].D == 0 && hom_mat[1].D == 0 && hom_mat[2].D == 0)
                {
                    ROI_Row = m_SearchRec2[0].D;
                    ROI_Col = m_SearchRec2[1].D;
                    HRegion ROI = new HRegion();
                    ROI.GenRectangle1(m_SearchRec2[0].D, m_SearchRec2[1].D, m_SearchRec2[2].D, m_SearchRec2[3].D);
                    m_OutSearchReg = ROI;
                    hImg_Reduce = m_ScrImg.ReduceDomain(m_OutSearchReg);

                    outROI = m_OutSearchReg;
                }
                else   //模板定位的结果，使得 仿射矩阵不为0，所以 裁剪ROI需要通过仿射变换 得到新的区域
                {
                    hom_mat.AffineTransPixel(m_SearchRec2[0].D, m_SearchRec2[1].D, out ROI_Row, out ROI_Col);
                    //原始SearchROI
                    HRegion ROI = new HRegion();
                    ROI.GenRectangle1(m_SearchRec2[0].D, m_SearchRec2[1].D, m_SearchRec2[2].D, m_SearchRec2[3].D);
                    //仿射变换以后的SearchROI
                    m_OutSearchReg = hom_mat.AffineTransRegion(ROI, "nearest_neighbor");
                    hImg_Reduce = m_ScrImg.ReduceDomain(m_OutSearchReg);
                    outROI = m_OutSearchReg;
                }
             
                //裁剪图像，图像变小
                HImage hImg_Crop = hImg_Reduce.CropDomain();
                hImg_Crop.WriteImage("bmp", 0, "D:\\hImg_Crop.bmp");

                HRegion hReg_Thresh = hImg_Crop.Threshold(m_GrayMin, 255);
                HRegion hReg_Conn1 = hReg_Thresh.Connection();
                HRegion hReg_Select1 = hReg_Conn1.SelectShape("area", "and", m_AreaMin, m_AreaMax);
                HRegion hReg_Select2 = hReg_Conn1.SelectShape("circularity", "and", m_CircularityMin, 1);
                HRegion hReg_Union = hReg_Select2.Union1();
                HRegion hReg_Closing = hReg_Union.ClosingCircle(20.0);
                HRegion hReg_Fillup = hReg_Closing.FillUp();
                HRegion hReg_Erosion = hReg_Fillup.ErosionCircle(5.0);
                HRegion hReg_Opening = hReg_Erosion.OpeningCircle(3.5);
                HImage hImg_Reduce2 = hImg_Crop.ReduceDomain(hReg_Opening);
                hImg_Reduce2.WriteImage("bmp", 0, "D:\\hImg_Reduce2.bmp");
                ////求补集，并将其填充,得到新的图像
                //HRegion hReg_Complement = hReg_Erosion.Complement();
                //HImage hImg_Paint= hImg_Crop.PaintRegion(hReg_Complement,30.0, "fill");
                //图像尺寸
                int ImgWidth, ImgHeight;
                hImg_Reduce2.GetImageSize(out ImgWidth, out ImgHeight);
                //生成高斯滤波器
                HImage hImg_Gauss = new HImage();
                hImg_Gauss.GenGaussFilter(5, 5, 0, "n", "dc_center", ImgWidth, ImgHeight);
                //时域图像 到 频率图像 的转化，
                HImage hImg_FFT = hImg_Reduce2.FftGeneric("to_freq", -1, "none", "dc_center", "complex");
                //频率图像  进行卷积
                HImage hImg_Convol = hImg_FFT.ConvolFft(hImg_Gauss);
                //频域图像 到 时域图像 的转化，
                HImage hImg_FFT1 = hImg_Convol.FftGeneric("from_freq", 1, "none", "dc_center", "byte");

                //此处平滑的掩膜参数，决定了 动态阈值分割出来 区域的大小
                HImage hImg_Mean = hImg_FFT1.MeanImage(m_MaskWidth, m_MaskHeight);
                HRegion hReg_Erosion1 = hReg_Opening.ErosionCircle(m_EroRadius);
                HImage hImg_Reduce3 = hImg_Mean.ReduceDomain(hReg_Erosion1);

                //动态阈值分割
                HRegion hReg_DynThresh = hImg_FFT1.DynThreshold(hImg_Reduce3, m_Offset, "dark");
                hImg_Gauss.Dispose();

                //图像裁剪以后，通过仿射变换 还原
                HHomMat2D hHomMat2D = new HHomMat2D();
                hHomMat2D.VectorAngleToRigid(0.0, 0.0, 0.0, ROI_Row, ROI_Col, 0);
                m_DetectReg = hReg_Erosion1.AffineTransRegion(hHomMat2D, "nearest_neighbor");
                m_ResultReg = hReg_DynThresh.AffineTransRegion(hHomMat2D, "nearest_neighbor");
                DetectReg = m_DetectReg;
                ResultReg = m_ResultReg;

                //if(hReg_DynThresh != null)
                //{
                double Row, Col;
                m_DefectArea = hReg_DynThresh.AreaCenter(out Row, out Col);
                double endTime = HSystem.CountSeconds();
                TimeMs = (endTime - startTime) * 1000.0;

                if (m_DefectArea >= m_AllowDefectArea)
                {
                    return false;  //检测结果 不合格
                }
                else
                {
                    return true;  //检测结果 合格
                }
                //}
                //else
                //{
                //    Area = 0;
                //    return true;
                //}
            }
            catch
            {
                DetectReg.GenEmptyRegion();
                ResultReg.GenEmptyRegion();
                Area = 0;
                return false;
            }

        }




    }
}
