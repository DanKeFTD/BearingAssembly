using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HalconDotNet;
//using ViewWindow.Model;
using System.IO;
using Tool;

namespace VisionTool
{
    public class C_DistanceCheck
    {
        string SecName = "";

        //直线搜索区域 
        public HTuple[] m_LineRec2 = new HTuple[2];

        //直线检测 ：检测参数
        public bool bUseOrNot = false;   //是否使用
        public double dMeasureRectCnt;    //juxi
        public double dThrdVal;           //
        public double dSigmaVal;

        //输出 线
        public C_Line[] m_Line = new C_Line[2];
        public double Dis = 0;      //间距
        //输出 搜索区域
        public HRegion m_SearchROI1 = new HRegion();
        public HRegion m_SearchROI2 = new HRegion();

        public C_DistanceCheck(string name)
        {
            SecName = name;
            for (int index = 0; index <= 1; index++)
            {
                m_Line[index] = new C_Line();
                m_Line[index].dStartX = 0;
                m_Line[index].dStartY = 0;
                m_Line[index].dEndX = 0;
                m_Line[index].dEndY = 0;

                m_LineRec2[index] = new HTuple();
                m_LineRec2[index][0] = new HTuple(0);
                m_LineRec2[index][1] = new HTuple(0);
                m_LineRec2[index][2] = new HTuple(0);
                m_LineRec2[index][3] = new HTuple(0);
                m_LineRec2[index][4] = new HTuple(0);
            }
        }

        public bool MeasureLine(HObject ho_InputImage,HHomMat2D hom_mat, int lineIndex, ref C_Line Line1)
        {
            HObject ho_Contour111 = new HObject();
            HObject ho_Contour222 = new HObject();

            // Local control variables
            HTuple hv_Width, hv_Height;
            HTuple hv_Phi1, hv_Length1, hv_Length2, hv_Row1, hv_Column1;
            HTuple hv_RowMeasureEdge = new HTuple(), hv_ColumnMeasureEdge = new HTuple();

            HTuple hv_i, hv_RowY1, hv_ColumnX1;
            HTuple hv_MeasureHandle, hv_RowEdge, hv_ColumnEdge, hv_Amplitude;
            HTuple hv_Distance, hv_RowBegin1, hv_ColBegin1, hv_RowEnd1, hv_ColEnd1;
            HTuple hv_Nr, hv_Nc, hv_Dist, ht_Number, ht_XldLen;


            HOperatorSet.GetImageSize(ho_InputImage, out hv_Width, out hv_Height);
            ////裁剪图像
            //HObject ho_ImageReduced = new HObject();
            //ho_ImageReduced.Dispose();
            //HOperatorSet.ReduceDomain(ho_InputImage, m_ReduceReg[0], out ho_ImageReduced);
            HTuple hv_Cnt = new HTuple(dMeasureRectCnt);
            HTuple hv_ThrdVal = new HTuple(dThrdVal);
            HTuple hv_SigmaVal = new HTuple(dSigmaVal);

            try
            {
                if ((hom_mat[0].D != 0 || hom_mat[1].D != 0 || hom_mat[2].D != 0) && hom_mat != null)
                {
                    hom_mat.AffineTransPixel(m_LineRec2[lineIndex][0], m_LineRec2[lineIndex][1], out hv_Row1, out hv_Column1);
                    hv_Phi1 = m_LineRec2[lineIndex][2] - hom_mat[1];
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
                if (lineIndex == 0)
                {
                    m_SearchROI1.GenRectangle2(hv_Row1, hv_Column1, hv_Phi1, hv_Length1, hv_Length2);
                }
                else if (lineIndex == 1)
                {
                    m_SearchROI2.GenRectangle2(hv_Row1, hv_Column1, hv_Phi1, hv_Length1, hv_Length2);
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
                                    m_Line[lineIndex].dStartY = hv_RowBegin1[0].D;
                                    m_Line[lineIndex].dEndX = hv_ColEnd1[0].D;
                                    m_Line[lineIndex].dEndY = hv_RowEnd1[0].D;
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="line1Index">线条1</param>
        /// <param name="line2Index">线条2</param>
        /// <param name="TimeSecond">算法时间(单位：毫秒) </param>
        /// <returns></returns>
        public bool MeasureDis(HObject ho_InputImage, HHomMat2D hom_mat ,ref C_Line Line0,ref C_Line Line1, ref double distance, ref double TimeMillisecond)
        {
            try
            {
                double startTime = HSystem.CountSeconds();
                bool bRet1 = MeasureLine(ho_InputImage, hom_mat, 0, ref Line0);
                bool bRet2 = MeasureLine(ho_InputImage, hom_mat, 1, ref Line1);
                if(bRet1 == false || bRet2 ==false)
                {
                    Line0.Clear();
                    Line1.Clear();
                    distance = 0;
                    return false;
                }
                double line1MidRow, line1MidCol;
                line1MidRow = (m_Line[0].dStartY + m_Line[0].dEndY) / 2;
                line1MidCol = (m_Line[0].dStartX + m_Line[0].dEndX) / 2;
                HTuple ht_dis,ht_disMax;
                HOperatorSet.DistancePl(line1MidRow, line1MidCol, m_Line[1].dStartY, m_Line[1].dStartX, m_Line[1].dEndY, m_Line[1].dEndX, out ht_dis);
                HOperatorSet.DistanceSl(m_Line[0].dStartY, m_Line[0].dStartX, m_Line[0].dEndY, m_Line[0].dEndX, m_Line[1].dStartY, m_Line[1].dStartX, m_Line[1].dEndY, m_Line[1].dEndX, out ht_dis,out ht_disMax);

                Dis = (ht_dis[0].D + ht_disMax[0].D)/2;
                distance = Dis;

                double endTime = HSystem.CountSeconds();
                TimeMillisecond = (endTime - startTime) * 1000.0;

                return true;
            }
            catch
            {
                Line0.Clear();
                Line1.Clear();
                distance = 0;
                return false;
            }
        }


        public bool WritePara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\DisCheckPara.ini";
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

                for (int i = 0; i <= 1; i++)
                {
                    IniOperate.Write(SecName, "m_LineRec2_" + i.ToString() + "_0", m_LineRec2[i][0].D.ToString(), strParaPath);
                    IniOperate.Write(SecName, "m_LineRec2_" + i.ToString() + "_1", m_LineRec2[i][1].D.ToString(), strParaPath);
                    IniOperate.Write(SecName, "m_LineRec2_" + i.ToString() + "_2", m_LineRec2[i][2].D.ToString(), strParaPath);
                    IniOperate.Write(SecName, "m_LineRec2_" + i.ToString() + "_3", m_LineRec2[i][3].D.ToString(), strParaPath);
                    IniOperate.Write(SecName, "m_LineRec2_" + i.ToString() + "_4", m_LineRec2[i][4].D.ToString(), strParaPath);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool ReadPara(string strFolderPath)
        {
            string strParaPath = strFolderPath + "\\DisCheckPara.Ini";

            try
            {
                bUseOrNot = IniOperate.Read_bool(SecName, "bUseOrNot", strParaPath);

                dMeasureRectCnt = IniOperate.Read_double(SecName, "dMeasureRectCnt", strParaPath);
                dThrdVal = IniOperate.Read_double(SecName, "dThrdVal", strParaPath);
                dSigmaVal = IniOperate.Read_double(SecName, "dSigmaVal", strParaPath);

                for (int i = 0; i <= 1; i++)
                {
                    m_LineRec2[i][0] = new HTuple(IniOperate.Read_double(SecName, "m_LineRec2_" + i.ToString() + "_0", strParaPath));
                    m_LineRec2[i][1] = new HTuple(IniOperate.Read_double(SecName, "m_LineRec2_" + i.ToString() + "_1", strParaPath));
                    m_LineRec2[i][2] = new HTuple(IniOperate.Read_double(SecName, "m_LineRec2_" + i.ToString() + "_2", strParaPath));
                    m_LineRec2[i][3] = new HTuple(IniOperate.Read_double(SecName, "m_LineRec2_" + i.ToString() + "_3", strParaPath));
                    m_LineRec2[i][4] = new HTuple(IniOperate.Read_double(SecName, "m_LineRec2_" + i.ToString() + "_4", strParaPath));
                }

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
