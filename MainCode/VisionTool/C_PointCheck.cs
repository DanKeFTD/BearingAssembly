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
    public class C_PointCheck
    {
        public string SecName = "";
        //图像裁剪区域
        public HRegion[] m_ReduceReg = new HRegion[2];

        //4条直线搜索区域 
        public HTuple[] m_LineRec2 = new HTuple[4];

        //直线检测 ：检测参数
        public bool bUseOrNot = true;   //是否使用
        public double dMeasureRectCnt;    //juxi
        public double dThrdVal;           //
        public double dSigmaVal;

        //输出 线
        public C_Line[] m_Line = new C_Line[4];
        //输出交点
        public double[] row = new double[2];
        public double[] col = new double[2];

        //学习时：输出 
        public double StandRow = 0;   //模板中心的位置Row
        public double StandCol = 0;   //模板中心的位置Col

        public HRegion m_SearchROI1 = new HRegion();   //寻找线条时，变换以后的ROI
        public HRegion m_SearchROI2 = new HRegion();   //
        public HRegion m_SearchROI3 = new HRegion();   //
        public HRegion m_SearchROI4 = new HRegion();   //

        public C_PointCheck()
        {
            for (int index = 0; index <= 3; index++)
            {
                m_Line[index] = new C_Line();

                m_Line[index].dStartX = 0;
                m_Line[index].dStartY = 0;
                m_Line[index].dEndX = 0;
                m_Line[index].dEndY = 0;
            }
            for (int index = 0; index <= 3; index++)
            {
                m_LineRec2[index] = new HTuple();
            }
            for (int index = 0; index <= 1; index++)
            {
                m_ReduceReg[index] = new HRegion();
                m_ReduceReg[index].GenEmptyRegion();
            }
        }

        public C_PointCheck(string strName)
        {
            SecName = strName;

            for (int index = 0; index <= 3; index++)
            {
                m_Line[index].dStartX = 0;
                m_Line[index].dStartY = 0;
                m_Line[index].dEndX = 0;
                m_Line[index].dEndY = 0;
            }
            for (int index = 0; index <= 3; index++)
            {
                m_LineRec2[index] = new HTuple();
            }
            for (int index = 0; index <= 1; index++)
            {
                m_ReduceReg[index] = new HRegion();
                m_ReduceReg[index].GenEmptyRegion();
            }
        }

        /// <summary>
        /// 2条线求交点
        /// </summary>
        /// <param name="index1">线条1</param>
        /// <param name="index2">线条2</param>
        /// <param name="Row"></param>
        /// <param name="Col"></param>
        /// <returns></returns>
        public bool MeasureCrossPoint(int index1, int index2, out double Row, out double Col)
        {
            C_Line line1 = m_Line[index1];
            C_Line line2 = m_Line[index2];
            try
            {
                HTuple IsOverLapping = 0;
                HTuple ht_Row, ht_Col;
                HOperatorSet.IntersectionLines(line1.dStartY, line1.dStartX, line1.dEndY, line1.dEndX, line2.dStartY, line2.dStartX, line2.dEndY, line2.dEndX, out ht_Row, out ht_Col, out IsOverLapping);
                if (index1 == 0 && index2 == 1)
                {
                    row[0] = ht_Row[0].D;
                    col[0] = ht_Col[0].D;
                }
                else if (index1 == 2 && index2 == 3)
                {
                    row[1] = ht_Row[0].D;
                    col[1] = ht_Col[0].D;
                }
                Row = ht_Row[0].D;
                Col = ht_Col[0].D;
                return true;
            }
            catch
            {
                Row = 0;
                Col = 0;
                return false;
            }
        }


        public bool MeasureMidPoint(ref double Row, ref double Col,ref double Ang)
        {
            try
            {
                HTuple ht_Ang;
                Row = (row[0] + row[1]) / 2;
                Col = (col[0] + col[1]) / 2;
                HOperatorSet.AngleLx(new HTuple(row[0]), new HTuple(col[0]), new HTuple(row[1]), new HTuple(col[1]), out ht_Ang);
                Ang = ht_Ang[0].D;
                return true;
            }
            catch
            {
                return false;
            }
        }


        /// <summary>
        /// 测量指定索引的线
        /// </summary>
        /// <param name="ho_InputImage">图像</param>
        /// <param name="lineIndex">线的索引</param>
        /// <param name="Line1">输出线</param>
        /// <returns></returns>
        public bool MeasureLine(HObject ho_InputImage, int lineIndex, HHomMat2D hom_Mat, ref C_Line Line1)
        {

            HObject ho_Contour111 = new HObject();
            HObject ho_Contour222 = new HObject();

            // Local control variables
            HTuple hv_Width, hv_Height;
            HTuple hv_Phi1, hv_Length1, hv_Length2, hv_Row1, hv_Column1;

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
                if ((hom_Mat[0].D != 0 || hom_Mat[1].D != 0 || hom_Mat[2].D != 0) && hom_Mat != null)
                {
                    hom_Mat.AffineTransPixel(m_LineRec2[lineIndex][0], m_LineRec2[lineIndex][1], out hv_Row1, out hv_Column1);
                    hv_Phi1 = m_LineRec2[lineIndex][2] - hom_Mat[1];
                    hv_Length1 = m_LineRec2[lineIndex][3];
                    hv_Length2 = m_LineRec2[lineIndex][4];
                }
                else
                {
                    hv_Row1 = m_LineRec2[lineIndex][0];
                    hv_Column1 = m_LineRec2[lineIndex][1];
                    hv_Phi1 = m_LineRec2[lineIndex][2];
                    hv_Length1 = m_LineRec2[lineIndex][3];
                    hv_Length2 = m_LineRec2[lineIndex][4];
                }
                if(lineIndex ==0 )
                {
                   m_SearchROI1.GenRectangle2(hv_Row1, hv_Column1, hv_Phi1, hv_Length1, hv_Length2);
                }
                else if (lineIndex == 1)
                {
                    m_SearchROI2.GenRectangle2(hv_Row1, hv_Column1, hv_Phi1, hv_Length1, hv_Length2);
                }
                else if (lineIndex == 2)
                {
                    m_SearchROI3.GenRectangle2(hv_Row1, hv_Column1, hv_Phi1, hv_Length1, hv_Length2);
                }
                else if (lineIndex == 3)
                {
                    m_SearchROI4.GenRectangle2(hv_Row1, hv_Column1, hv_Phi1, hv_Length1, hv_Length2);
                }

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
                                    m_Line[lineIndex].dStartX = hv_ColBegin1[0].D;
                                    m_Line[lineIndex].dStartY = (double)hv_RowBegin1[0].D;
                                    m_Line[lineIndex].dEndX = (double)hv_ColEnd1[0].D;
                                    m_Line[lineIndex].dEndY = (double)hv_RowEnd1[0].D;
                                    Line1 = m_Line[lineIndex];
                                    return true;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception err)
            {
                return false;
            }
            m_Line[lineIndex].Clear();
            Line1 = m_Line[lineIndex];
            return false;
        }

        public bool MeasurePoint(HObject ho_InputImage,HHomMat2D hom_Mat, ref double RowCheck, ref double ColumnCheck, ref double AngleCheck, ref C_Line[] Line,  ref double TimeMs)
        {
            try
            {
                double startTime;
                double endTime;

                startTime = HSystem.CountSeconds();
                bool bRet0 = MeasureLine(ho_InputImage, 0, hom_Mat,ref m_Line[0]);
                bool bRet1 = MeasureLine(ho_InputImage, 1, hom_Mat,ref m_Line[1]);
                bool bRet2 = MeasureLine(ho_InputImage, 2, hom_Mat,ref m_Line[2]);
                bool bRet3 = MeasureLine(ho_InputImage, 3, hom_Mat,ref m_Line[3]);
                if(bRet0 == false || bRet1 == false || bRet2== false || bRet3==false)
                {
                    return false;
                }
                double Row1, Col1, Row2, Col2;
                MeasureCrossPoint(0, 1, out Row1, out Col1);
                MeasureCrossPoint(2, 3, out Row2, out Col2);
                double Row = 0,Col= 0,Ang= 0;
                MeasureMidPoint(ref Row, ref Col,ref Ang);
                endTime = HSystem.CountSeconds(); 

                RowCheck = Row;
                ColumnCheck = Col;
                AngleCheck = Ang;

                Line[0] = m_Line[0];
                Line[1] = m_Line[1];
                Line[2] = m_Line[2];
                Line[3] = m_Line[3];

                TimeMs = (endTime - startTime) * 1000.0;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool WritePara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\PointCheckPara.ini";
            if (File.Exists(strParaPath) == false)//如果不存在就创建ini文件
            {
                File.Create(strParaPath).Dispose();
            }
            //string[] SerachRegPath = new string[4];
            //string[] ReduceRegPath = new string[4];
            //for (int i = 0; i <= 3; i++)
            //{
            //    SerachRegPath[i] = "SerachReg_" + i.ToString();
            //    ReduceRegPath[i] = "ReduceReg_" + i.ToString();
            //}
            try
            {
                IniOperate.Write(SecName, "bUseOrNot", bUseOrNot.ToString(), strParaPath);

                IniOperate.Write(SecName, "dMeasureRectCnt", dMeasureRectCnt.ToString(), strParaPath);
                IniOperate.Write(SecName, "dThrdVal", dThrdVal.ToString(), strParaPath);
                IniOperate.Write(SecName, "dSigmaVal", dSigmaVal.ToString(), strParaPath);

                IniOperate.Write(SecName, "StandRow", StandRow.ToString(), strParaPath);
                IniOperate.Write(SecName, "StandCol", StandCol.ToString(), strParaPath);

                for (int i = 0; i <= 3; i++)
                {
                    IniOperate.Write(SecName, "m_LineRec2_" + i.ToString() + "_0", m_LineRec2[i][0].D.ToString(), strParaPath);
                    IniOperate.Write(SecName, "m_LineRec2_" + i.ToString() + "_1", m_LineRec2[i][1].D.ToString(), strParaPath);
                    IniOperate.Write(SecName, "m_LineRec2_" + i.ToString() + "_2", m_LineRec2[i][2].D.ToString(), strParaPath);
                    IniOperate.Write(SecName, "m_LineRec2_" + i.ToString() + "_3", m_LineRec2[i][3].D.ToString(), strParaPath);
                    IniOperate.Write(SecName, "m_LineRec2_" + i.ToString() + "_4", m_LineRec2[i][4].D.ToString(), strParaPath);
                }
                //for (int i = 0; i <= 1; i++)
                //{
                //    m_ReduceReg[i].WriteRegion(ReduceRegPath[i]);
                //}

                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool ReadPara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\PointCheckPara.ini";
            //string[] SerachRegPath = new string[4];
            //string[] ReduceRegPath = new string[4];
            //for (int i = 0; i <= 3; i++)
            //{
            //    SerachRegPath[i] = "SerachReg_" + i.ToString();
            //    ReduceRegPath[i] = "ReduceReg_" + i.ToString();
            //}
            try
            {
                dMeasureRectCnt = IniOperate.Read_double(SecName, "dMeasureRectCnt", strParaPath);
                dThrdVal = IniOperate.Read_double(SecName, "dThrdVal", strParaPath);
                dSigmaVal = IniOperate.Read_double(SecName, "dSigmaVal", strParaPath);

                StandRow = IniOperate.Read_double(SecName, "StandRow", strParaPath);
                StandCol = IniOperate.Read_double(SecName, "StandCol", strParaPath);

                for (int i = 0; i <= 3; i++)
                {
                    m_LineRec2[i][0] = new HTuple(IniOperate.Read_double(SecName, "m_LineRec2_" + i.ToString() + "_0", strParaPath));
                    m_LineRec2[i][1] = new HTuple(IniOperate.Read_double(SecName, "m_LineRec2_" + i.ToString() + "_1", strParaPath));
                    m_LineRec2[i][2] = new HTuple(IniOperate.Read_double(SecName, "m_LineRec2_" + i.ToString() + "_2", strParaPath));
                    m_LineRec2[i][3] = new HTuple(IniOperate.Read_double(SecName, "m_LineRec2_" + i.ToString() + "_3", strParaPath));
                    m_LineRec2[i][4] = new HTuple(IniOperate.Read_double(SecName, "m_LineRec2_" + i.ToString() + "_4", strParaPath));
                }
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
