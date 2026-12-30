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
    //直线
    public class C_LineCheck
    {
        public string SecName = "";

        //图像裁剪区域
        public HRegion m_ReduceReg = new HRegion();

        //直线搜索区域 
        public HRegion m_SearchReg = new HRegion();
        //直线搜索区域 
        public HTuple m_LineRec2 = new HTuple();
        ////直线搜索区域
        //public double m_dPosY = 0;
        //public double m_dPosX = 0;
        //public double m_dSita = 0;
        //public double m_dLength = 0;
        //public double m_dWidth = 0;


        //直线检测 ：检测参数
        public bool bUseOrNot = false;   //是否使用
        public double dMeasureRectCnt = 8;    //juxi
        public double dThrdVal = 30;           //
        public double dSigmaVal = 1.5;

        public double m_distance;   //基准距离

        public bool bRet = false;   // 返回结果

        //输出 线
        public C_Line m_LineCheck = new C_Line();
  


        public C_LineCheck()
        {
            m_LineCheck.dStartX = 0;
            m_LineCheck.dStartY = 0;
            m_LineCheck.dEndX = 0;
            m_LineCheck.dEndY = 0;
        }

        public C_LineCheck(string strName)
        {
            SecName = strName;

            m_LineCheck.dStartX = 0;
            m_LineCheck.dStartY = 0;
            m_LineCheck.dEndX = 0;
            m_LineCheck.dEndY = 0;

            m_ReduceReg.GenEmptyRegion();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ho_InputImage"></param>
        /// <param name="strType">"左"，"右"，"上"，“下”</param>
        /// <param name="Line1"></param>
        /// <returns></returns>
        public bool MeasureLine(HObject ho_InputImage, HHomMat2D hom_Mat, ref C_Line Line1)
        {
            bool bLine1Ret = false;

            HObject ho_Contour111 = new HObject();
            HObject ho_Contour222 = new HObject();

            // Local control variables
            HTuple hv_Width, hv_Height;
            HTuple hv_Phi1, hv_Length1, hv_Length2, hv_Row1, hv_Column1;
            HTuple hv_Phi21, hv_Length21, hv_Length22, hv_Row2, hv_Column2;

            HTuple hv_RowMeasureEdge = new HTuple(), hv_ColumnMeasureEdge = new HTuple();
            HTuple hv_Cnt, hv_i, hv_RowY1, hv_ColumnX1;
            HTuple hv_MeasureHandle, hv_RowEdge, hv_ColumnEdge, hv_Amplitude;
            HTuple hv_Distance, hv_RowBegin1, hv_ColBegin1, hv_RowEnd1;
            HTuple hv_ColEnd1, hv_Nr, hv_Nc, hv_Dist, ht_Number, ht_XldLen;

            HTuple hv_ThrdVal, hv_SigmaVal;

            HOperatorSet.GetImageSize(ho_InputImage, out hv_Width, out hv_Height);

            ////裁剪图像
            //HObject ho_ImageReduced = new HObject();
            //ho_ImageReduced.Dispose();
            //HOperatorSet.ReduceDomain(ho_InputImage, m_ReduceReg[0], out ho_ImageReduced);

            hv_Cnt = new HTuple(dMeasureRectCnt);
            hv_ThrdVal = new HTuple(dThrdVal);
            hv_SigmaVal = new HTuple(dSigmaVal);
   
            try
            {
                //hv_Row1 = new HTuple(m_dPosY);
                //hv_Column1 = new HTuple(m_dPosX);
                //hv_Phi1 = (new HTuple(m_dSita)).TupleRad();
                //hv_Length1 = new HTuple(m_dLength);
                //hv_Length2 = new HTuple(m_dWidth);

                if ((hom_Mat[0].D != 0 || hom_Mat[1].D != 0 || hom_Mat[2].D != 0) && hom_Mat != null)
                {
                    hom_Mat.AffineTransPixel(m_LineRec2[0], m_LineRec2[1], out hv_Row1, out hv_Column1);
                    hv_Phi1 = m_LineRec2[2] - hom_Mat[1];
                    hv_Length1 = m_LineRec2[3];
                    hv_Length2 = m_LineRec2[4];
                }
                else
                {
                    hv_Row1 = m_LineRec2[0];
                    hv_Column1 = m_LineRec2[1];
                    hv_Phi1 = m_LineRec2[2];
                    hv_Length1 = m_LineRec2[3];
                    hv_Length2 = m_LineRec2[4];
                }
                m_SearchReg.GenRectangle2(hv_Row1, hv_Column1, hv_Phi1, hv_Length1, hv_Length2);

                if (true)
                {
                    HTuple end_val14 = hv_Cnt / 2;
                    HTuple step_val14 = 1;
                    for (hv_i = -(hv_Cnt / 2); hv_i.Continue(end_val14, step_val14); hv_i += step_val14)
                    {
                        hv_RowY1 = hv_Row1 + ((hv_Length2 / hv_Cnt) * (((hv_Phi1.TupleCos()) * 2) * hv_i));
                        hv_ColumnX1 = hv_Column1 + ((hv_Length2 / hv_Cnt) * (((hv_Phi1.TupleSin()) * 2) * hv_i));
                        //GenRectangle2(&ho_Rectangle2, hv_RowY1, hv_ColumnX1, hv_Phi1, hv_Length1, hv_Length2 / hv_Cnt);
                        HOperatorSet.GenMeasureRectangle2(hv_RowY1, hv_ColumnX1, hv_Phi1, hv_Length1, hv_Length2 / hv_Cnt,
                            hv_Width, hv_Height, "nearest_neighbor", out hv_MeasureHandle);
                        if (hv_MeasureHandle.Length > 0)
                        {
                            //输入图像 用ho_InputImage 或者 ho_ImageReduced ，观察是否有区别
                            HOperatorSet.MeasurePos(ho_InputImage, hv_MeasureHandle, hv_SigmaVal, hv_ThrdVal, "all", "all", out hv_RowEdge,
                                out hv_ColumnEdge, out hv_Amplitude, out hv_Distance);

                            if ((hv_RowEdge.Length > 0) && (hv_ColumnEdge.Length > 0))
                            {
                                hv_RowMeasureEdge.Append(hv_RowEdge);
                                hv_ColumnMeasureEdge.Append(hv_ColumnEdge);
                            }
                        }
                        HOperatorSet.CloseMeasure(hv_MeasureHandle);
                    }
                    if ((hv_RowMeasureEdge.Length > 0) && (hv_RowMeasureEdge.Length >= 3))//3点拟合一条直线
                    {
                        //测量ok
                        HOperatorSet.GenContourPolygonXld(out ho_Contour111, hv_RowMeasureEdge, hv_ColumnMeasureEdge);
                        HOperatorSet.CountObj(ho_Contour111, out ht_Number);
                        if ((ht_Number.Length > 0) && (ht_Number > 0))
                        {
                            HOperatorSet.LengthXld(ho_Contour111, out ht_XldLen);
                            if ((ht_XldLen.Length > 0) && (ht_XldLen > 5))
                            {
                                HOperatorSet.FitLineContourXld(ho_Contour111, "tukey", -1, 0, 5, 2, out hv_RowBegin1, out hv_ColBegin1,
                                    out hv_RowEnd1, out hv_ColEnd1, out hv_Nr, out hv_Nc, out hv_Dist);
                                if (hv_RowBegin1.Length > 0)
                                {
                                    m_LineCheck.dStartX = hv_ColBegin1[0].D;
                                    m_LineCheck.dStartY = (double)hv_RowBegin1[0].D;
                                    m_LineCheck.dEndX = (double)hv_ColEnd1[0].D;
                                    m_LineCheck.dEndY = (double)hv_RowEnd1[0].D;
                                    Line1 = m_LineCheck;
                                    bLine1Ret = true;//测量ok
                                    return true;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception err)
            {
                bLine1Ret = false;
                return false;
            }
            //Para1.m_RaiseRectInfo[nIndex].nInpsectRlt = bLine1Ret;
            return false;
        }

        public bool MeasureLine_1(HObject ho_InputImage, HHomMat2D hom_Mat, ref C_Line Line1)
        {
            bool bLine1Ret = false;

            HObject ho_Contour111 = new HObject();
            HObject ho_Contour222 = new HObject();

            // Local control variables
            HTuple hv_Width, hv_Height;
            HTuple hv_Phi1, hv_Length1, hv_Length2, hv_Row1, hv_Column1;
            HTuple hv_Phi21, hv_Length21, hv_Length22, hv_Row2, hv_Column2;

            HTuple hv_RowMeasureEdge = new HTuple(), hv_ColumnMeasureEdge = new HTuple();
            HTuple hv_Cnt, hv_i, hv_RowY1, hv_ColumnX1;
            HTuple hv_MeasureHandle, hv_RowEdge, hv_ColumnEdge, hv_Amplitude;
            HTuple hv_Distance, hv_RowBegin1, hv_ColBegin1, hv_RowEnd1;
            HTuple hv_ColEnd1, hv_Nr, hv_Nc, hv_Dist, ht_Number, ht_XldLen;

            HTuple hv_ThrdVal, hv_SigmaVal;

            HOperatorSet.GetImageSize(ho_InputImage, out hv_Width, out hv_Height);

            ////裁剪图像
            //HObject ho_ImageReduced = new HObject();
            //ho_ImageReduced.Dispose();
            //HOperatorSet.ReduceDomain(ho_InputImage, m_ReduceReg[0], out ho_ImageReduced);

            hv_Cnt = new HTuple(dMeasureRectCnt);
            hv_ThrdVal = new HTuple(dThrdVal);
            hv_SigmaVal = new HTuple(dSigmaVal);

            try
            {
                //hv_Row1 = new HTuple(m_dPosY);
                //hv_Column1 = new HTuple(m_dPosX);
                //hv_Phi1 = (new HTuple(m_dSita)).TupleRad();
                //hv_Length1 = new HTuple(m_dLength);
                //hv_Length2 = new HTuple(m_dWidth);

                if ((hom_Mat[0].D != 0 || hom_Mat[1].D != 0 || hom_Mat[2].D != 0) && hom_Mat != null)
                {
                    hom_Mat.AffineTransPixel(m_LineRec2[0], m_LineRec2[1], out hv_Row1, out hv_Column1);
                    hv_Phi1 = m_LineRec2[2] - hom_Mat[1];
                    hv_Length1 = m_LineRec2[3];
                    hv_Length2 = m_LineRec2[4];
                }
                else
                {
                    hv_Row1 = m_LineRec2[0];
                    hv_Column1 = m_LineRec2[1];
                    hv_Phi1 = m_LineRec2[2];
                    hv_Length1 = m_LineRec2[3];
                    hv_Length2 = m_LineRec2[4];
                }
                m_SearchReg.GenRectangle2(hv_Row1, hv_Column1, hv_Phi1, hv_Length1, hv_Length2);

                if (true)
                {
                    HTuple end_val14 = hv_Cnt / 2;
                    HTuple step_val14 = 1;
                    for (hv_i = -(hv_Cnt / 2); hv_i.Continue(end_val14, step_val14); hv_i += step_val14)
                    {
                        hv_RowY1 = hv_Row1 + ((hv_Length2 / hv_Cnt) * (((hv_Phi1.TupleCos()) * 2) * hv_i));
                        hv_ColumnX1 = hv_Column1 + ((hv_Length2 / hv_Cnt) * (((hv_Phi1.TupleSin()) * 2) * hv_i));
                        //GenRectangle2(&ho_Rectangle2, hv_RowY1, hv_ColumnX1, hv_Phi1, hv_Length1, hv_Length2 / hv_Cnt);
                        HOperatorSet.GenMeasureRectangle2(hv_RowY1, hv_ColumnX1, hv_Phi1, hv_Length1, hv_Length2 / hv_Cnt,
                            hv_Width, hv_Height, "nearest_neighbor", out hv_MeasureHandle);
                        if (hv_MeasureHandle.Length > 0)
                        {
                            //输入图像 用ho_InputImage 或者 ho_ImageReduced ，观察是否有区别
                            HOperatorSet.MeasurePos(ho_InputImage, hv_MeasureHandle, hv_SigmaVal, hv_ThrdVal, "all", "all", out hv_RowEdge,
                                out hv_ColumnEdge, out hv_Amplitude, out hv_Distance);

                            if ((hv_RowEdge.Length > 0) && (hv_ColumnEdge.Length > 0))
                            {
                                hv_RowMeasureEdge.Append(hv_RowEdge);
                                hv_ColumnMeasureEdge.Append(hv_ColumnEdge);
                            }
                        }
                        HOperatorSet.CloseMeasure(hv_MeasureHandle);
                    }
                    if ((hv_RowMeasureEdge.Length > 0) && (hv_RowMeasureEdge.Length >= 3))//3点拟合一条直线
                    {
                        //测量ok
                        HOperatorSet.GenContourPolygonXld(out ho_Contour111, hv_RowMeasureEdge, hv_ColumnMeasureEdge);
                        HOperatorSet.CountObj(ho_Contour111, out ht_Number);
                        if ((ht_Number.Length > 0) && (ht_Number > 0))
                        {
                            HOperatorSet.LengthXld(ho_Contour111, out ht_XldLen);
                            if ((ht_XldLen.Length > 0) && (ht_XldLen > 5))
                            {
                                HOperatorSet.FitLineContourXld(ho_Contour111, "tukey", -1, 0, 5, 2, out hv_RowBegin1, out hv_ColBegin1,
                                    out hv_RowEnd1, out hv_ColEnd1, out hv_Nr, out hv_Nc, out hv_Dist);
                                if (hv_RowBegin1.Length > 0)
                                {
                                    m_LineCheck.dStartX = hv_ColBegin1[0].D;
                                    m_LineCheck.dStartY = (double)hv_RowBegin1[0].D;
                                    m_LineCheck.dEndX = (double)hv_ColEnd1[0].D;
                                    m_LineCheck.dEndY = (double)hv_RowEnd1[0].D;
                                    Line1 = m_LineCheck;
                                    bLine1Ret = true;//测量ok
                                    return true;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception err)
            {
                bLine1Ret = false;
                return false;
            }
            //Para1.m_RaiseRectInfo[nIndex].nInpsectRlt = bLine1Ret;
            return false;
        }

        public bool MeasureLine_2(HObject ho_InputImage, HHomMat2D hom_Mat, ref C_Line Line1)
        {
            bool bLine1Ret = false;

            HObject ho_Contour111 = new HObject();
            HObject ho_Contour222 = new HObject();

            // Local control variables
            HTuple hv_Width, hv_Height;
            HTuple hv_Phi1, hv_Length1, hv_Length2, hv_Row1, hv_Column1;
            HTuple hv_Phi21, hv_Length21, hv_Length22, hv_Row2, hv_Column2;

            HTuple hv_RowMeasureEdge = new HTuple(), hv_ColumnMeasureEdge = new HTuple();
            HTuple hv_Cnt, hv_i, hv_RowY1, hv_ColumnX1;
            HTuple hv_MeasureHandle, hv_RowEdge, hv_ColumnEdge, hv_Amplitude;
            HTuple hv_Distance, hv_RowBegin1, hv_ColBegin1, hv_RowEnd1;
            HTuple hv_ColEnd1, hv_Nr, hv_Nc, hv_Dist, ht_Number, ht_XldLen;

            HTuple hv_ThrdVal, hv_SigmaVal;

            HOperatorSet.GetImageSize(ho_InputImage, out hv_Width, out hv_Height);

            ////裁剪图像
            //HObject ho_ImageReduced = new HObject();
            //ho_ImageReduced.Dispose();
            //HOperatorSet.ReduceDomain(ho_InputImage, m_ReduceReg[0], out ho_ImageReduced);

            hv_Cnt = new HTuple(dMeasureRectCnt);
            hv_ThrdVal = new HTuple(dThrdVal);
            hv_SigmaVal = new HTuple(dSigmaVal);

            try
            {
                //hv_Row1 = new HTuple(m_dPosY);
                //hv_Column1 = new HTuple(m_dPosX);
                //hv_Phi1 = (new HTuple(m_dSita)).TupleRad();
                //hv_Length1 = new HTuple(m_dLength);
                //hv_Length2 = new HTuple(m_dWidth);

                if ((hom_Mat[0].D != 0 || hom_Mat[1].D != 0 || hom_Mat[2].D != 0) && hom_Mat != null)
                {
                    hom_Mat.AffineTransPixel(m_LineRec2[0], m_LineRec2[1], out hv_Row1, out hv_Column1);
                    hv_Phi1 = m_LineRec2[2] - hom_Mat[1];
                    hv_Length1 = m_LineRec2[3];
                    hv_Length2 = m_LineRec2[4];
                }
                else
                {
                    hv_Row1 = m_LineRec2[0];
                    hv_Column1 = m_LineRec2[1];
                    hv_Phi1 = m_LineRec2[2];
                    hv_Length1 = m_LineRec2[3];
                    hv_Length2 = m_LineRec2[4];
                }
                m_SearchReg.GenRectangle2(hv_Row1, hv_Column1, hv_Phi1, hv_Length1, hv_Length2);

                if (true)
                {
                    HTuple end_val14 = hv_Cnt / 2;
                    HTuple step_val14 = 1;
                    for (hv_i = -(hv_Cnt / 2); hv_i.Continue(end_val14, step_val14); hv_i += step_val14)
                    {
                        hv_RowY1 = hv_Row1 + ((hv_Length2 / hv_Cnt) * (((hv_Phi1.TupleCos()) * 2) * hv_i));
                        hv_ColumnX1 = hv_Column1 + ((hv_Length2 / hv_Cnt) * (((hv_Phi1.TupleSin()) * 2) * hv_i));
                        //GenRectangle2(&ho_Rectangle2, hv_RowY1, hv_ColumnX1, hv_Phi1, hv_Length1, hv_Length2 / hv_Cnt);
                        HOperatorSet.GenMeasureRectangle2(hv_RowY1, hv_ColumnX1, hv_Phi1, hv_Length1, hv_Length2 / hv_Cnt,
                            hv_Width, hv_Height, "nearest_neighbor", out hv_MeasureHandle);
                        if (hv_MeasureHandle.Length > 0)
                        {
                            //输入图像 用ho_InputImage 或者 ho_ImageReduced ，观察是否有区别
                            HOperatorSet.MeasurePos(ho_InputImage, hv_MeasureHandle, hv_SigmaVal, hv_ThrdVal, "all", "all", out hv_RowEdge,
                                out hv_ColumnEdge, out hv_Amplitude, out hv_Distance);

                            if ((hv_RowEdge.Length > 0) && (hv_ColumnEdge.Length > 0))
                            {
                                hv_RowMeasureEdge.Append(hv_RowEdge);
                                hv_ColumnMeasureEdge.Append(hv_ColumnEdge);
                            }
                        }
                        HOperatorSet.CloseMeasure(hv_MeasureHandle);
                    }
                    if ((hv_RowMeasureEdge.Length > 0) && (hv_RowMeasureEdge.Length >= 3))//3点拟合一条直线
                    {
                        //测量ok
                        HOperatorSet.GenContourPolygonXld(out ho_Contour111, hv_RowMeasureEdge, hv_ColumnMeasureEdge);
                        HOperatorSet.CountObj(ho_Contour111, out ht_Number);
                        if ((ht_Number.Length > 0) && (ht_Number > 0))
                        {
                            HOperatorSet.LengthXld(ho_Contour111, out ht_XldLen);
                            if ((ht_XldLen.Length > 0) && (ht_XldLen > 5))
                            {
                                HOperatorSet.FitLineContourXld(ho_Contour111, "tukey", -1, 0, 5, 2, out hv_RowBegin1, out hv_ColBegin1,
                                    out hv_RowEnd1, out hv_ColEnd1, out hv_Nr, out hv_Nc, out hv_Dist);
                                if (hv_RowBegin1.Length > 0)
                                {
                                    m_LineCheck.dStartX = hv_ColBegin1[0].D;
                                    m_LineCheck.dStartY = (double)hv_RowBegin1[0].D;
                                    m_LineCheck.dEndX = (double)hv_ColEnd1[0].D;
                                    m_LineCheck.dEndY = (double)hv_RowEnd1[0].D;
                                    Line1 = m_LineCheck;
                                    bLine1Ret = true;//测量ok
                                    return true;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception err)
            {
                bLine1Ret = false;
                return false;
            }
            //Para1.m_RaiseRectInfo[nIndex].nInpsectRlt = bLine1Ret;
            return false;
        }

        public bool MeasureLine_3(HObject ho_InputImage, HHomMat2D hom_Mat, ref C_Line Line1)
        {
            bool bLine1Ret = false;

            HObject ho_Contour111 = new HObject();
            HObject ho_Contour222 = new HObject();

            // Local control variables
            HTuple hv_Width, hv_Height;
            HTuple hv_Phi1, hv_Length1, hv_Length2, hv_Row1, hv_Column1;
            HTuple hv_Phi21, hv_Length21, hv_Length22, hv_Row2, hv_Column2;

            HTuple hv_RowMeasureEdge = new HTuple(), hv_ColumnMeasureEdge = new HTuple();
            HTuple hv_Cnt, hv_i, hv_RowY1, hv_ColumnX1;
            HTuple hv_MeasureHandle, hv_RowEdge, hv_ColumnEdge, hv_Amplitude;
            HTuple hv_Distance, hv_RowBegin1, hv_ColBegin1, hv_RowEnd1;
            HTuple hv_ColEnd1, hv_Nr, hv_Nc, hv_Dist, ht_Number, ht_XldLen;

            HTuple hv_ThrdVal, hv_SigmaVal;

            HOperatorSet.GetImageSize(ho_InputImage, out hv_Width, out hv_Height);

            ////裁剪图像
            //HObject ho_ImageReduced = new HObject();
            //ho_ImageReduced.Dispose();
            //HOperatorSet.ReduceDomain(ho_InputImage, m_ReduceReg[0], out ho_ImageReduced);

            hv_Cnt = new HTuple(dMeasureRectCnt);
            hv_ThrdVal = new HTuple(dThrdVal);
            hv_SigmaVal = new HTuple(dSigmaVal);

            try
            {
                //hv_Row1 = new HTuple(m_dPosY);
                //hv_Column1 = new HTuple(m_dPosX);
                //hv_Phi1 = (new HTuple(m_dSita)).TupleRad();
                //hv_Length1 = new HTuple(m_dLength);
                //hv_Length2 = new HTuple(m_dWidth);

                if ((hom_Mat[0].D != 0 || hom_Mat[1].D != 0 || hom_Mat[2].D != 0) && hom_Mat != null)
                {
                    hom_Mat.AffineTransPixel(m_LineRec2[0], m_LineRec2[1], out hv_Row1, out hv_Column1);
                    hv_Phi1 = m_LineRec2[2] - hom_Mat[1];
                    hv_Length1 = m_LineRec2[3];
                    hv_Length2 = m_LineRec2[4];
                }
                else
                {
                    hv_Row1 = m_LineRec2[0];
                    hv_Column1 = m_LineRec2[1];
                    hv_Phi1 = m_LineRec2[2];
                    hv_Length1 = m_LineRec2[3];
                    hv_Length2 = m_LineRec2[4];
                }
                m_SearchReg.GenRectangle2(hv_Row1, hv_Column1, hv_Phi1, hv_Length1, hv_Length2);

                if (true)
                {
                    HTuple end_val14 = hv_Cnt / 2;
                    HTuple step_val14 = 1;
                    for (hv_i = -(hv_Cnt / 2); hv_i.Continue(end_val14, step_val14); hv_i += step_val14)
                    {
                        hv_RowY1 = hv_Row1 + ((hv_Length2 / hv_Cnt) * (((hv_Phi1.TupleCos()) * 2) * hv_i));
                        hv_ColumnX1 = hv_Column1 + ((hv_Length2 / hv_Cnt) * (((hv_Phi1.TupleSin()) * 2) * hv_i));
                        //GenRectangle2(&ho_Rectangle2, hv_RowY1, hv_ColumnX1, hv_Phi1, hv_Length1, hv_Length2 / hv_Cnt);
                        HOperatorSet.GenMeasureRectangle2(hv_RowY1, hv_ColumnX1, hv_Phi1, hv_Length1, hv_Length2 / hv_Cnt,
                            hv_Width, hv_Height, "nearest_neighbor", out hv_MeasureHandle);
                        if (hv_MeasureHandle.Length > 0)
                        {
                            //输入图像 用ho_InputImage 或者 ho_ImageReduced ，观察是否有区别
                            HOperatorSet.MeasurePos(ho_InputImage, hv_MeasureHandle, hv_SigmaVal, hv_ThrdVal, "all", "all", out hv_RowEdge,
                                out hv_ColumnEdge, out hv_Amplitude, out hv_Distance);

                            if ((hv_RowEdge.Length > 0) && (hv_ColumnEdge.Length > 0))
                            {
                                hv_RowMeasureEdge.Append(hv_RowEdge);
                                hv_ColumnMeasureEdge.Append(hv_ColumnEdge);
                            }
                        }
                        HOperatorSet.CloseMeasure(hv_MeasureHandle);
                    }
                    if ((hv_RowMeasureEdge.Length > 0) && (hv_RowMeasureEdge.Length >= 3))//3点拟合一条直线
                    {
                        //测量ok
                        HOperatorSet.GenContourPolygonXld(out ho_Contour111, hv_RowMeasureEdge, hv_ColumnMeasureEdge);
                        HOperatorSet.CountObj(ho_Contour111, out ht_Number);
                        if ((ht_Number.Length > 0) && (ht_Number > 0))
                        {
                            HOperatorSet.LengthXld(ho_Contour111, out ht_XldLen);
                            if ((ht_XldLen.Length > 0) && (ht_XldLen > 5))
                            {
                                HOperatorSet.FitLineContourXld(ho_Contour111, "tukey", -1, 0, 5, 2, out hv_RowBegin1, out hv_ColBegin1,
                                    out hv_RowEnd1, out hv_ColEnd1, out hv_Nr, out hv_Nc, out hv_Dist);
                                if (hv_RowBegin1.Length > 0)
                                {
                                    m_LineCheck.dStartX = hv_ColBegin1[0].D;
                                    m_LineCheck.dStartY = (double)hv_RowBegin1[0].D;
                                    m_LineCheck.dEndX = (double)hv_ColEnd1[0].D;
                                    m_LineCheck.dEndY = (double)hv_RowEnd1[0].D;
                                    Line1 = m_LineCheck;
                                    bLine1Ret = true;//测量ok
                                    return true;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception err)
            {
                bLine1Ret = false;
                return false;
            }
            //Para1.m_RaiseRectInfo[nIndex].nInpsectRlt = bLine1Ret;
            return false;
        }


        public bool WritePara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\" + SecName + ".ini";
            if (File.Exists(strParaPath) == false)//如果不存在就创建ini文件
            {
                File.Create(strParaPath).Dispose();
            }
            try
            {
                IniOperate.Write(SecName, "bUseOrNot", bUseOrNot.ToString(), strParaPath);

                IniOperate.Write(SecName, "dMeasureRectCnt", dMeasureRectCnt.ToString(), strParaPath);
                IniOperate.Write(SecName, "dThrdVal", dThrdVal.ToString(), strParaPath);
                IniOperate.Write(SecName, "dSigmaVal", dSigmaVal.ToString(), strParaPath);

                IniOperate.Write(SecName, "m_distance", m_distance.ToString(), strParaPath);

                IniOperate.Write(SecName, "m_LineRec2_0" , m_LineRec2[0].D.ToString(), strParaPath);
                IniOperate.Write(SecName, "m_LineRec2_1" , m_LineRec2[1].D.ToString(), strParaPath);
                IniOperate.Write(SecName, "m_LineRec2_2" , m_LineRec2[2].D.ToString(), strParaPath);
                IniOperate.Write(SecName, "m_LineRec2_3" , m_LineRec2[3].D.ToString(), strParaPath);
                IniOperate.Write(SecName, "m_LineRec2_4" , m_LineRec2[4].D.ToString(), strParaPath);

                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool ReadPara(string strFolderPath)
        {
            string strParaPath = strFolderPath +"\\"+ SecName + ".ini";
            try
            {
                dMeasureRectCnt = IniOperate.Read_double(SecName, "dMeasureRectCnt", strParaPath);
                dThrdVal = IniOperate.Read_double(SecName, "dThrdVal", strParaPath);
                dSigmaVal = IniOperate.Read_double(SecName, "dSigmaVal", strParaPath);

                m_distance = IniOperate.Read_double(SecName, "m_distance", strParaPath);

                m_LineRec2[0] = new HTuple(IniOperate.Read_double(SecName, "m_LineRec2_0", strParaPath));
                m_LineRec2[1] = new HTuple(IniOperate.Read_double(SecName, "m_LineRec2_1", strParaPath));
                m_LineRec2[2] = new HTuple(IniOperate.Read_double(SecName, "m_LineRec2_2", strParaPath));
                m_LineRec2[3] = new HTuple(IniOperate.Read_double(SecName, "m_LineRec2_3", strParaPath));
                m_LineRec2[4] = new HTuple(IniOperate.Read_double(SecName, "m_LineRec2_4", strParaPath));

                //for (int i = 0; i <= 1; i++)
                //{
                //    m_ReduceReg[i].ReadRegion(ReduceRegPath[i]);
                //}

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
