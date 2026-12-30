using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
using System.IO;
using Tool;

namespace VisionTool
{
    public class C_MetrologyRec2
    {
        private string m_Name = "";



        public HRegion m_ModelSearchROI = new HRegion();

        //测量工具 参数
        //圆形：[0]:Row [1]:Col [2]:radius
        //一类矩形：[0]:Row [1]:Col [2]:len1  [3]:len2
        //二类矩形：[0]:Row [1]:Col [2]:phi [3]:len1  [4]:len2
        //直线：[0]:StartRow  [1]:StartRow  [2]:EndRow  [3]:EndCol 
        public HTuple ht_InRec2Para = new HTuple(0.0, 0.0, 0.0, 0.0, 0.0);     //输入参数
        public HTuple ht_InCirclePara = new HTuple(0.0, 0.0, 0.0);             //输入参数
        public HTuple ht_InLinePara = new HTuple(0.0, 0.0, 0.0, 0.0);          //输入参数

        public int nCheckType = 0;     //0：None   1：圆形   2：二类矩形   3：直线
                                    
        //参数
        public double m_Height = 10;          //半高,垂直于边界的测量区域的一半长度
        public double m_Width = 5;            //半宽,相切于边界的测量区域的一半长度
        public double m_dThrdVal = 20;        //阈值
        public int m_MeasureNum = 10;                      //测量数量
        public double m_MeasureSigma = 1.0;                //用于平滑的高斯函数的 
        public string m_MeasureSelect ="last";             //边缘端点的选择('last'、'first')
        public string m_MeasureTransition = "all";    //测量方式   all : 不分方向  negative ：由内到外  positive：由外到内
        public string m_MeasureInterpolation = "nearest_neighbor";       //测量插值类型 ：uniform， nearest_neighbor ，bilinear，bicubic
        public double m_MinScore = 0.7;                   //最小分数（默认参数 0.7）

        public bool m_ShowMetrology = false;             //显示测量工具


        //输出变量：测试点，拟合中心点，轮廓，测量
        public HTuple hv_OutMetrologyRow = null, hv_OutMetrologyColumn = null;    //黑白分界点坐标

        public HObject ho_OutCountourRegion = new HObject();     //输出测量结果
        public HObject ho_OutCountourMetro = new HObject();      //输出卡尺模型

        public double m_RowCheck ;
        public double m_ColCheck ;

        public C_MetrologyRec2()
        {
            m_Name = "";

            ho_OutCountourRegion.GenEmptyObj();
            ho_OutCountourMetro.GenEmptyObj();
        }

        public C_MetrologyRec2(string strName)
        {
            m_Name = strName;

            ho_OutCountourRegion.GenEmptyObj();
            ho_OutCountourMetro.GenEmptyObj();
        }

        //public bool FindPosBaseCircleMetro1(HObject ho_Image, HHomMat2D hom_Mat,out HObject ho_CircleContour, out HObject ho_MetroContour, out HTuple hv_Parameter)
        //{
        //    HTuple hv_Index1;
        //    try
        //    {
        //        HOperatorSet.GenEmptyObj(out ho_CircleContour);
        //        HOperatorSet.GenEmptyObj(out ho_MetroContour);

        //        //仿射变换
        //        HTuple htRow, htCol;
        //        if ((hom_Mat[0].D != 0 || hom_Mat[1].D != 0 || hom_Mat[2].D != 0) && hom_Mat != null)
        //        {
        //            hom_Mat.AffineTransPixel(ht_InCirclePara[0], ht_InCirclePara[1], out htRow, out htCol);
        //        }
        //        else
        //        {
        //            htRow = ht_InCirclePara[0];
        //            htCol = ht_InCirclePara[1];
        //        }

        //        HTuple hv_MetrologyHandle = null;
        //        //**创建测量几何形状所需的计量模型
        //        HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
        //        //**将测量对象（圆形，矩形）添加到“计量模型”中
        //        HOperatorSet.AddMetrologyObjectCircleMeasure(hv_MetrologyHandle, htRow, htCol, ht_InCirclePara[2], m_Height, m_Width, 1, m_dThrdVal,
        //           (new HTuple("num_measures")).TupleConcat(new HTuple("min_score")),
        //           (new HTuple(m_MeasureNum)).TupleConcat(new HTuple(m_MinScore)), out hv_Index1);
        //        // **将“计量模型”应用于“图像”中
        //        HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);

        //        //**获取测量区域和计量模型的计量对象的边缘位置结果（圆环的形状）
        //        HOperatorSet.GetMetrologyObjectMeasures(out ho_OutCountourMetro, hv_MetrologyHandle, "all", "all", out hv_OutMetrologyRow, out hv_OutMetrologyColumn);
        //        //**获取计量模型的测量结果
        //        HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, "all", "all", "result_type", "all_param", out hv_Parameter);
        //        //**获取测量结果的轮廓(ho_OutCountourRegion是一个集合)
        //        HOperatorSet.GetMetrologyObjectResultContour(out ho_OutCountourRegion, hv_MetrologyHandle, "all", "all", 1.5);
        //        //清除卡尺
        //        HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
        //        hv_MetrologyHandle = null;

        //        ho_MetroContour = ho_OutCountourMetro;
        //        ho_CircleContour = ho_OutCountourRegion.SelectObj(0);
        //        m_RowCheck = hv_Parameter[0].D;
        //        m_ColCheck = hv_Parameter[1].D;

        //        return true;
        //    }
        //    catch (Exception err)
        //    {
        //        HOperatorSet.GenEmptyObj(out ho_CircleContour);
        //        HOperatorSet.GenEmptyObj(out ho_MetroContour);
        //        hv_Parameter = new HTuple(0);
        //        m_RowCheck = 0;
        //        m_ColCheck = 0;

        //        return false;
        //    }

        //}


        public bool FindPosBaseRectangle2Metro(HObject ho_Image, HHomMat2D hom_Mat, out HObject ho_RectangleContour, out HObject ho_MetroContour, out HTuple hv_Parameter)
        {
            HTuple  hv_Index1 = null;
            try
            {
                HTuple htRow, htCol, htPhi, htlen1, htlen2;
                if ((hom_Mat[0].D != 0 || hom_Mat[1].D != 0 || hom_Mat[2].D != 0) && hom_Mat != null)
                {
                    hom_Mat.AffineTransPixel(ht_InRec2Para[0], ht_InRec2Para[1], out htRow, out htCol);
                    htPhi = hom_Mat[2];
                    htlen1 = ht_InRec2Para[3];
                    htlen2 = ht_InRec2Para[4];
                }
                else
                {
                    htRow = ht_InRec2Para[0];
                    htCol = ht_InRec2Para[1];
                    htPhi = ht_InRec2Para[2];
                    htlen1 = ht_InRec2Para[3];
                    htlen2 = ht_InRec2Para[4];
                }

                HTuple hv_MetrologyHandle = null;
                //**创建测量几何形状所需的计量模型
                HOperatorSet.CreateMetrologyModel(out hv_MetrologyHandle);
                //**将测量对象（圆形，矩形）添加到“计量模型”中
                HOperatorSet.AddMetrologyObjectRectangle2Measure(hv_MetrologyHandle, htRow, htCol, htPhi, htlen1, htlen2, m_Height, m_Width, 1,
                    m_dThrdVal, (new HTuple("num_measures")).TupleConcat(new HTuple("measure_transition")).TupleConcat(new HTuple("measure_select")).TupleConcat(new HTuple("min_score")),
                   (new HTuple(m_MeasureNum)).TupleConcat(new HTuple(m_MeasureTransition)).TupleConcat(new HTuple(m_MeasureSelect)).TupleConcat(new HTuple(m_MinScore)), out hv_Index1);
                // **将“计量模型”应用于“图像”中
                HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);

                //**获取测量区域和计量模型的计量对象的边缘位置结果（圆环轮廓,以及各个点的位置）
                HOperatorSet.GetMetrologyObjectMeasures(out ho_OutCountourMetro, hv_MetrologyHandle, "all", "all", out hv_OutMetrologyRow, out hv_OutMetrologyColumn);
                //**获取计量模型的测量结果
                HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, "all", "all", "result_type", "all_param", out hv_Parameter);
                //**获取测量结果的轮廓
                HOperatorSet.GetMetrologyObjectResultContour(out ho_OutCountourRegion, hv_MetrologyHandle, "all", "all", 1.5);   //应该只查询第一条，Index=0
                //清除卡尺
                HOperatorSet.ClearMetrologyModel(hv_MetrologyHandle);
                hv_MetrologyHandle = null;

                ho_MetroContour = ho_OutCountourMetro;
                ho_RectangleContour = ho_OutCountourRegion;

                if (hv_Parameter.Length == 0)
                {
                    return false;
                }
                m_RowCheck = hv_Parameter[0].D;
                m_ColCheck = hv_Parameter[1].D;

                return true;
            }
            catch (Exception err)
            {
                HOperatorSet.GenEmptyObj(out ho_RectangleContour);
                HOperatorSet.GenEmptyObj(out ho_MetroContour);
                hv_Parameter = new HTuple(0);
                m_RowCheck = 0;
                m_ColCheck = 0;

                return false;
            }
        }


        //public bool FindLineBaseLineMetro(HObject ho_Image, HHomMat2D hom_Mat, out HObject ho_LineContour, out HObject ho_MetroContour, out HTuple hv_Parameter, out HTuple ht_Row, out HTuple ht_Col)
        //{
        //    HTuple hv_Index1;

        //    if (hv_MetrologyHandle == null)
        //    {
        //        HOperatorSet.GenEmptyObj(out ho_LineContour);
        //        HOperatorSet.GenEmptyObj(out ho_MetroContour);
        //        hv_Parameter = new HTuple();
        //        ht_Row = new HTuple();
        //        ht_Col = new HTuple();

        //        return false;
        //    }
        //    try
        //    {
        //        //仿射变换
        //        HTuple htStartRow, htStartCol;
        //        HTuple htEndRow, htEndCol;

        //        if ((hom_Mat[0].D != 0 || hom_Mat[1].D != 0 || hom_Mat[2].D != 0) && hom_Mat != null)
        //        {
        //            hom_Mat.AffineTransPixel(ht_InLinePara[0], ht_InLinePara[1], out htStartRow, out htStartCol);
        //            hom_Mat.AffineTransPixel(ht_InLinePara[2], ht_InLinePara[3], out htEndRow, out htEndCol);
        //        }
        //        else
        //        {
        //            htStartRow = ht_InCirclePara[0];
        //            htStartCol = ht_InCirclePara[1];
        //            htEndRow = ht_InCirclePara[2];
        //            htEndCol = ht_InCirclePara[3];
        //        }

        //        //**将测量对象（圆形，矩形）添加到“计量模型”中
        //        HOperatorSet.AddMetrologyObjectLineMeasure(hv_MetrologyHandle, htStartRow, htStartCol, htEndRow, htEndCol, m_Height, m_Width, 1, m_dThrdVal,
        //           (new HTuple("num_measures")).TupleConcat(new HTuple("min_score")),
        //           (new HTuple(m_MeasureNum)).TupleConcat(new HTuple(m_MinScore)), out hv_Index1);
        //        // **将“计量模型”应用于“图像”中
        //        HOperatorSet.ApplyMetrologyModel(ho_Image, hv_MetrologyHandle);

        //        //**获取测量区域和计量模型的计量对象的边缘位置结果（圆环的形状）
        //        HOperatorSet.GetMetrologyObjectMeasures(out ho_OutCountourMetro, hv_MetrologyHandle, "all", "all", out hv_OutMetrologyRow, out hv_OutMetrologyColumn);
        //        //**获取计量模型的测量结果
        //        HOperatorSet.GetMetrologyObjectResult(hv_MetrologyHandle, "all", "all", "result_type", "all_param", out hv_OutParameter);
        //        //**获取测量结果的轮廓
        //        HOperatorSet.GetMetrologyObjectResultContour(out ho_OutCountourRegion, hv_MetrologyHandle, "all", "all", 1.5);

        //        ho_MetroContour = ho_OutCountourMetro;
        //        ho_LineContour = ho_OutCountourRegion;
        //        hv_Parameter = hv_OutParameter;
        //        ht_Row = hv_OutMetrologyRow;
        //        ht_Col = hv_OutMetrologyColumn;

        //        return true;
        //    }
        //    catch (Exception err)
        //    {
        //        HOperatorSet.GenEmptyObj(out ho_LineContour);
        //        HOperatorSet.GenEmptyObj(out ho_MetroContour);
        //        hv_Parameter = new HTuple();
        //        ht_Row = new HTuple();
        //        ht_Col = new HTuple();

        //        return false;
        //    }

        //}


        public bool WritePara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini";
            if (File.Exists(strParaPath) == false)//如果不存在就创建ini文件
            {
                File.Create(strParaPath).Dispose();
            }

            string Section = "MetrologyModel";
            try
            {
                IniOperate.Write(Section, "nCheckType", nCheckType.ToString(), strParaPath);

                IniOperate.Write(Section, "m_dThrdVal", m_dThrdVal.ToString(), strParaPath);
                IniOperate.Write(Section, "m_Width", m_Width.ToString(), strParaPath);
                IniOperate.Write(Section, "m_Height", m_Height.ToString(), strParaPath);
                IniOperate.Write(Section, "m_MeasureNum", m_MeasureNum.ToString(), strParaPath);
                IniOperate.Write(Section, "m_MeasureSelect", m_MeasureSelect.ToString(), strParaPath);
                IniOperate.Write(Section, "m_MinScore", m_MinScore.ToString(), strParaPath);

                IniOperate.Write(Section, "m_ShowMetrology", m_ShowMetrology.ToString(), strParaPath);

                IniOperate.Write(Section, "ht_InRec2Para_0", ht_InRec2Para[0].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InRec2Para_1", ht_InRec2Para[1].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InRec2Para_2", ht_InRec2Para[2].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InRec2Para_3", ht_InRec2Para[3].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InRec2Para_4", ht_InRec2Para[4].D.ToString(), strParaPath);

                IniOperate.Write(Section, "ht_InCirclePara_0", ht_InCirclePara[0].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InCirclePara_1", ht_InCirclePara[1].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InCirclePara_2", ht_InCirclePara[2].D.ToString(), strParaPath);

                IniOperate.Write(Section, "ht_InLinePara_0", ht_InRec2Para[0].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InLinePara_2", ht_InRec2Para[1].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InLinePara_2", ht_InRec2Para[2].D.ToString(), strParaPath);
                IniOperate.Write(Section, "ht_InLinePara_3", ht_InRec2Para[3].D.ToString(), strParaPath);

                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool ReadPara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\" + m_Name + ".ini";

            string strSection = "MetrologyModel";
            try
            {
                nCheckType = IniOperate.Read_int(strSection, "nCheckType", strParaPath);

                m_dThrdVal = IniOperate.Read_double(strSection, "m_dThrdVal", strParaPath);
                m_Width = IniOperate.Read_double(strSection, "m_Width", strParaPath);
                m_Height = IniOperate.Read_double(strSection, "m_Height", strParaPath);
                m_MeasureNum = IniOperate.Read_int(strSection, "m_MeasureNum", strParaPath);
                m_MeasureSelect = IniOperate.Read_string(strSection, "m_MeasureSelect", strParaPath);
                m_MeasureTransition = IniOperate.Read_string(strSection, "m_MeasureTransition", strParaPath);
                m_MinScore = IniOperate.Read_double(strSection, "m_MinScore", strParaPath);

                ht_InRec2Para[0] = new HTuple(IniOperate.Read_double(strSection, "ht_InRec2Para_0" , strParaPath));
                ht_InRec2Para[1] = new HTuple(IniOperate.Read_double(strSection, "ht_InRec2Para_1" , strParaPath));
                ht_InRec2Para[2] = new HTuple(IniOperate.Read_double(strSection, "ht_InRec2Para_2" , strParaPath));
                ht_InRec2Para[3] = new HTuple(IniOperate.Read_double(strSection, "ht_InRec2Para_3" , strParaPath));
                ht_InRec2Para[4] = new HTuple(IniOperate.Read_double(strSection, "ht_InRec2Para_4" , strParaPath));

                ht_InCirclePara[0] = new HTuple(IniOperate.Read_double(strSection, "ht_InCirclePara_0", strParaPath));
                ht_InCirclePara[1] = new HTuple(IniOperate.Read_double(strSection, "ht_InCirclePara_1", strParaPath));
                ht_InCirclePara[2] = new HTuple(IniOperate.Read_double(strSection, "ht_InCirclePara_2", strParaPath));

                ht_InLinePara[0] = new HTuple(IniOperate.Read_double(strSection, "ht_InLinePara_0", strParaPath));
                ht_InLinePara[1] = new HTuple(IniOperate.Read_double(strSection, "ht_InLinePara_1", strParaPath));
                ht_InLinePara[2] = new HTuple(IniOperate.Read_double(strSection, "ht_InLinePara_2", strParaPath));
                ht_InLinePara[3] = new HTuple(IniOperate.Read_double(strSection, "ht_InLinePara_3", strParaPath));

                return true;
            }
            catch
            {
                return false;
            }
        }

    }
}
